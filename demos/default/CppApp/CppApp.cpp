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

#define TOPIC "equipment/cppApp/sequence/"

// JSON booleans and UTF-8 text use ordinary MQTT outside the numeric loop.
// JSON 불리언과 UTF-8 문자열은 숫자 제어 루프 밖에서 일반 MQTT로 처리합니다.
static void on_message(const char *topic, const void *data, int bytes, void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!strcmp(topic, TOPIC "enabled")) {
        if (bytes == 4 && !memcmp(data, "true", 4))
            rl2_mqtt_publish(client, TOPIC "mode", "AUTO", 4, 0, 0);
        else if (bytes == 5 && !memcmp(data, "false", 5))
            rl2_mqtt_publish(client, TOPIC "mode", "MANUAL", 6, 0, 0);
    } else if (!strcmp(topic, TOPIC "recipe") && bytes > 0) {
        rl2_mqtt_publish(client, TOPIC "activeRecipe", data, bytes, 0, 0);
    }
    else if (!strcmp(topic, "cApp/ready")) {
        ready_message message = {};
        if (rl2_mqtt_json_decode(RL2_JSON_OBJECT(message, ready_fields), data, bytes))
            printf("%s  %s %d\n", topic, message.from, message.value);
    }
    else if (!strcmp(topic, "a/test") || !strcmp(topic, "b/test")) {
        printf("%s  ", topic);
        if (bytes > 0) fwrite(data, 1, bytes, stdout);
        putchar('\n');
    }
}

// The host runs these hooks on its own thread. MQTT callbacks must never wait.
// 호스트에서 시작과 중지를 처리합니다. MQTT 수신 콜백에서는 대기하지 마세요.
static int start(void* context)
{
    rl2_mqtt_client* client = (rl2_mqtt_client*)context;
    const char* topics[] = { "a/test", "b/test", "cppApp/request", "cppApp/check", "cApp/ready", TOPIC "enabled", TOPIC "recipe" };
    rl2_log(RL2_LOG_INFORMATION, 101, "Starting sampled module");
    if (!rl2_mqtt_connect_with_topics(client, topics, (int)_countof(topics))) return 0;
    if (!wait_until_connected(client)) return 0;
    InterlockedExchange(&running, 1);
    return 1;
}

static void on_connected(void* context)
{
    // The same field map works with a standard-layout C++ object.
    // 표준 레이아웃 C++ 객체에도 같은 필드 매핑을 사용합니다.
    const ready_message message = { "CppApp", 42 };
    char payload[128];
    if (rl2_mqtt_json_encode(RL2_JSON_OBJECT(message, ready_fields), payload, sizeof(payload)) &&
        rl2_mqtt_publish_json((rl2_mqtt_client*)context, "cppApp/ready", payload, 1, 0))
        rl2_log(RL2_LOG_INFORMATION, 102, "Sampled module connected, ready message queued");
    else
        rl2_log(RL2_LOG_WARNING, 104, "Ready publish failed");
}

static void on_request(const char* topic, const void* data, int bytes, const char* reply, void* ticket, void* context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!strcmp(topic, "cppApp/check")) {
        // Answer CApp before returning. The ticket links this answer to its request.
        // 콜백 안에서 CApp에 답하세요. ticket이 이 답을 해당 요청과 연결합니다.
        if (!rl2_mqtt_reply_json(client, reply, "{\"ready\":true}", ticket, 1, 0))
            rl2_log(RL2_LOG_WARNING, 105, "JSON reply failed");
        return;
    }
    // Keep cppApp/request as a byte-for-byte echo, including binary payloads.
    // cppApp/request는 바이너리를 포함해 받은 바이트 그대로 답합니다.
    rl2_mqtt_reply(client, reply, data, bytes, ticket, 0, 0);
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

int main()
{
    // Select Sampled at creation. Both C and C++ use reallink2_c.h.
    // 생성할 때 Sampled를 선택합니다. C와 C++ 모두 reallink2_c.h를 사용합니다.
    rl2_config config = {};
    // Launcher uses the registered ID for MQTT and logs. This is the standalone ID.
    // 런처에서 실행하면 등록한 ID가 MQTT와 로그에 적용됩니다. 이 값은 직접 실행할 때 씁니다.
    config.client_id = "CppApp";
    config.is_auto_reconnect = 1;
    // config.is_use_shared_memory = 1;
    const char* inputs[] = { TOPIC "input", TOPIC "input2", TOPIC "count" };
    const char* outputs[] = { TOPIC "output", TOPIC "output2", TOPIC "remaining", TOPIC "cycleHz" };
    // Pair each input with the output at the same index. cycleHz is output only.
    // 입력마다 같은 인덱스의 출력을 사용합니다. cycleHz는 출력 전용입니다.
    rl2_module_sampled_config samples = {};
    // List only ordinary publishes here. An unknown output cannot trigger network I/O.
    // 루프 밖에서 직접 발행할 토픽만 지정합니다. 출력 이름을 잘못 써도 네트워크로 전송되지 않습니다.
    const char *direct[] = { TOPIC "mode", TOPIC "activeRecipe", "cppApp/ready" };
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
    rl2_mqtt_client* client = rl2_module_sampled_create(&config, &samples);
    if (!client) return 1;

    rl2_mqtt_callbacks callbacks = { on_connected, NULL, on_message, on_request, client, NULL };
    rl2_module module = {};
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
