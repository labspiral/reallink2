#include "../Shared/ConsoleModuleHost.h"
#include <stdio.h>
#include <string.h>

// One map for C and C++. Store UTF-8 text in an array, including space for the final NUL.
// C와 C++가 같은 매핑을 씁니다. UTF-8 문자열은 마지막 널을 포함할 크기의 배열에 보관합니다.
typedef struct ready_message {
    char from[32];
    int value;
} ready_message;

static const rl2_json_field ready_fields[] = {
    RL2_JSON_FIELD(ready_message, from, RL2_JSON_STRING),
    RL2_JSON_FIELD(ready_message, value, RL2_JSON_INT32)
};

#define TOPIC "equipment/c/sequence/"
// One short query before the cycle. A missing CppApp does not prevent startup.
// 제어 루프에 들어가기 전에 한 번만 조회합니다. CppApp이 없어도 시작합니다.
static void check_cpp_app(rl2_mqtt_client *client)
{
    // Wait here, before the cycle starts. Never wait in a message callback.
    // 제어 루프에 들어가기 전에만 기다립니다. 수신 콜백 안에서는 기다리지 마세요.
    int bytes = 0;
    const char *reply = rl2_mqtt_request_json(client, "cppApp/check", "{\"id\":7}", NULL, 500, 1, 0, &bytes);
    if (!reply) return;
    // The DLL owns the reply. Read it before the next request on this thread.
    // DLL이 응답을 보관합니다. 이 스레드의 다음 요청 전에 읽고 직접 해제하지 마세요.
    printf("cppApp/check -> ");
    fwrite(reply, 1, bytes, stdout);
    putchar('\n');
}

// Reply in the callback while the ticket is valid.
// ticket이 유효한 요청 콜백 안에서 회신합니다.
static void on_request(const char *topic, const void *data, int bytes, const char *reply, void *ticket, void *context)
{
    (void)data;
    (void)bytes;
    if (!strcmp(topic, "cApp/request"))
        rl2_mqtt_reply_json(context, reply, "{\"ready\":true}", ticket, 1, 0);
}

// JSON booleans and UTF-8 text use ordinary MQTT outside the numeric loop.
// JSON 불리언과 UTF-8 문자열은 숫자 제어 루프 밖에서 일반 MQTT로 처리합니다.
static void on_message(const char *topic, const void *data, int bytes, void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!strcmp(topic, "cppApp/ready")) {
        // Incoming JSON has a byte count. It may have no trailing NUL.
        // 받은 JSON은 끝에 널 문자가 없을 수 있으니 길이만큼만 읽습니다.
        ready_message message = { 0 };
        if (rl2_mqtt_json_decode(RL2_JSON_OBJECT(message, ready_fields), data, bytes))
            printf("cppApp/ready -> %s %d\n", message.from, message.value);
    } else if (!strcmp(topic, TOPIC "enabled")) {
        if (bytes == 4 && !memcmp(data, "true", 4))
            rl2_mqtt_publish(client, TOPIC "mode", "AUTO", 4, 0, 0);
        else if (bytes == 5 && !memcmp(data, "false", 5))
            rl2_mqtt_publish(client, TOPIC "mode", "MANUAL", 6, 0, 0);
    } else if (!strcmp(topic, TOPIC "recipe") && bytes > 0) {
        rl2_mqtt_publish(client, TOPIC "activeRecipe", data, bytes, 0, 0);
    }
}

// The host connects at startup and again after a reset. The input is subscribed automatically.
// 호스트가 시작과 리셋 후 재시작을 처리합니다. 주기 입력은 자동으로 구독합니다.
static int start(void *context)
{
    rl2_mqtt_client *client = context;
    rl2_log(RL2_LOG_INFORMATION, 101, "Starting C sampled module");
    const char *topics[] = { TOPIC "enabled", TOPIC "recipe", "cppApp/ready", "cApp/request" };
    if (!rl2_mqtt_connect_with_topics(client, topics, (int)_countof(topics))) return 0;
    if (!wait_until_connected(client)) return 0;

    // Map two C fields to JSON before the control loop starts.
    // 제어 루프에 들어가기 전에 C 구조체를 JSON으로 변환합니다.
    const ready_message ready = { "CApp", 42 };
    char json[128];
    if (!rl2_mqtt_json_encode(RL2_JSON_OBJECT(ready, ready_fields), json, sizeof(json)) ||
        !rl2_mqtt_publish_json(client, "cApp/ready", json, 1, 0))
        rl2_log(RL2_LOG_WARNING, 103, "Cannot publish cApp/ready");
    check_cpp_app(client);
    InterlockedExchange(&running, 1);
    return 1;
}

static void run_cycle(rl2_mqtt_client *client, const rl2_module_sampled_config *samples)
{
    // Run one control cycle per active iteration, then yield with Sleep(1).
    // 실행 중에는 반복마다 제어를 한 번 처리하고 Sleep(1)로 대기합니다.
    double window_start = elapsed_ms();
    int cycles = 0;
    for (;;) {
        if (WaitForSingleObject(host_thread, 0) != WAIT_TIMEOUT) break;
        double now = elapsed_ms();
        if (!module_running()) {
            // Exclude startup and reset time from the next measurement.
            // 시작 대기와 리셋 시간은 다음 측정에서 제외합니다.
            window_start = now;
            cycles = 0;
        } else {
            // Use a recent local sample only. The MQTT worker sends the latest result.
            // 250ms 이내의 로컬 입력만 사용합니다. 최신 출력은 MQTT 작업자가 전송합니다.
            for (int i = 0; module_running() && i < samples->read_topic_count; ++i) {
                double value;
                if (!rl2_mqtt_try_read(client, samples->read_topics[i], 250, &value)) continue;
                // input and input2 are radii in mm along X and Y. A radius of 75 mm gives a diameter of 150 mm.
                // input과 input2는 X·Y 방향의 반지름(mm)입니다. 반지름이 75 mm이면 지름은 150 mm입니다.
                // count is the number inspected so far. After 37 wafers, 63 of the 100 remain.
                // count는 검사를 마친 웨이퍼 수입니다. 100장 중 37장을 검사했다면 63장이 남습니다.
                double result = value * 2;
                if (!strcmp(samples->read_topics[i], TOPIC "count")) {
                    if (value < 0 || value > 100 || value != (int)value) continue;
                    int produced = (int)value;
                    result = 100 - produced;
                }
                rl2_mqtt_publish_double(client, samples->write_topics[i], result, 0, 0);
            }

            // Count control cycles even without input. The worker publishes the local Hz sample.
            // 입력이 없어도 제어 주기마다 한 번만 셉니다. Hz 값은 작업자가 발행합니다.
            ++cycles;
            double duration_ms = now - window_start;
            if (duration_ms >= 1000) {
                double hz = cycles * 1000.0 / duration_ms;
                rl2_mqtt_publish_double(client, TOPIC "cycleHz", hz, 0, 0);
                window_start = now;
                cycles = 0;
            }
        }
        Sleep(1);
    }
}

int main(void)
{
    rl2_config config = {0};
    // Launcher uses the registered ID for MQTT and logs. This is the standalone ID.
    // 런처에서 실행하면 등록한 ID가 MQTT와 로그에 적용됩니다. 이 값은 직접 실행할 때 씁니다.
    config.client_id = "CApp";
    config.is_auto_reconnect = 1;
    // config.is_use_shared_memory = 1;
    const char *inputs[] = { TOPIC "input", TOPIC "input2", TOPIC "count" };
    const char *outputs[] = { TOPIC "output", TOPIC "output2", TOPIC "remaining", TOPIC "cycleHz" };
    // Pair each input with the output at the same index. cycleHz is output only.
    // 입력마다 같은 인덱스의 출력을 사용합니다. cycleHz는 출력 전용입니다.
    rl2_module_sampled_config samples = {0};
    // List only ordinary publishes here. An unknown output cannot trigger network I/O.
    // 루프 밖에서 직접 발행할 토픽만 지정합니다. 출력 이름을 잘못 써도 네트워크로 전송되지 않습니다.
    const char *direct[] = { TOPIC "mode", TOPIC "activeRecipe", "cApp/ready" };
    samples.direct_publish_topics = direct;
    samples.direct_publish_topic_count = (int)_countof(direct);
    samples.read_topics = inputs;
    samples.read_topic_count = (int)_countof(inputs);
    samples.write_topics = outputs;
    samples.write_topic_count = (int)_countof(outputs);
    // Only the MQTT worker uses this interval. It sends the latest value per topic.
    // MQTT 작업자만 이 간격으로 토픽별 최신값을 전송합니다. 제어 주기와는 별개입니다.
    samples.publish_interval_ms = 10;
    // Skip unsent values older than 150 ms since the local write.
    // 마지막 로컬 쓰기 후 150ms가 지난 미전송 값은 건너뜁니다.
    samples.max_output_age_ms = 150;
    // One handle includes MQTT. Reuse it in the module host and the loop.
    // MQTT를 포함한 핸들 하나를 모듈 호스트와 루프에서 함께 사용합니다.
    rl2_mqtt_client *client = rl2_module_sampled_create(&config, &samples);
    if (!client) return 1;

    rl2_mqtt_callbacks callbacks = { NULL, NULL, on_message, on_request, client, NULL };
    rl2_module module = {0};
    module.context = client;
    module.on_starting = start;
    module.on_stopping = stop;
    module.is_connected = connected;
    rl2_module_info info = { "default", {0}, "Wafer inspection: calculate two diameters from measured radii and track wafers left in a 100-wafer batch.", config.client_id };
    int result = 1;
    if (rl2_mqtt_set_handlers(client, &callbacks) && start_console_host(&module, &info)) {
        run_cycle(client, &samples);
        result = finish_console_host();
    }
    rl2_mqtt_destroy(client);
    return result;
}
