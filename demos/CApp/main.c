#include "../Shared/ConsoleModuleHost.h"
#include <stdio.h>
#include <stdlib.h>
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
static const char *input = TOPIC "input";
static const char output[] = TOPIC "output";
static int once;
static int check_json;

// Optional test. Start CppApp first, then run CApp --check-json.
// 선택 시험입니다. CppApp을 먼저 실행하고 CApp --check-json을 실행하세요.
static void check_cpp_app(rl2_mqtt_client *client)
{
    // Wait here, before the cycle starts. Never wait in a message callback.
    // 제어 루프에 들어가기 전에만 기다립니다. 수신 콜백 안에서는 기다리지 마세요.
    int bytes = 0;
    const char *reply = rl2_mqtt_request_json(client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
    if (!reply) {
        rl2_log(RL2_LOG_WARNING, 104, "No reply. Is CppApp connected?");
        return;
    }
    // The DLL owns the reply. Read it before the next request on this thread.
    // DLL이 응답을 보관합니다. 이 스레드의 다음 요청 전에 읽고 직접 해제하지 마세요.
    printf("cppApp/check -> ");
    fwrite(reply, 1, bytes, stdout);
    putchar('\n');
    // Pretty-print a copy for diagnostics. Keep the original bytes for the protocol.
    // 보기 좋게 들여쓴 복사본을 출력합니다. 통신 원문은 바뀌지 않습니다.
    char view[256];
    if (rl2_mqtt_json_dump(reply, bytes, view, sizeof(view))) puts(view);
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
    const char *topics[] = { TOPIC "enabled", TOPIC "recipe", "cppApp/ready" };
    if (!rl2_mqtt_connect_with_topics(client, topics, (int)_countof(topics))) return 0;
    if (!wait_until_connected(client)) return 0;

    // Map two C fields to JSON before the control loop starts.
    // 제어 루프에 들어가기 전에 C 구조체를 JSON으로 변환합니다.
    const ready_message ready = { "CApp", 42 };
    char json[128];
    if (!rl2_mqtt_json_encode(RL2_JSON_OBJECT(ready, ready_fields), json, sizeof(json)) ||
        !rl2_mqtt_publish_json(client, "cApp/ready", json, 1, 0))
        rl2_log(RL2_LOG_WARNING, 103, "Cannot publish cApp/ready");
    if (check_json) check_cpp_app(client);

    // Only --once injects a test value. Normal operation uses the broker's input topic.
    // --once 시험에서만 입력값을 직접 보냅니다. 평소에는 외부에서 입력을 발행하세요.
    if (once) {
        // Allow our own publication only for this loopback test.
        // 이 시험에 한해 자기 발행 메시지도 받도록 구독합니다.
        if (!rl2_mqtt_subscribe(client, input, 1, 0)) return 0;
        if (!rl2_mqtt_publish(client, input, "12.5", 4, 1, 0)) return 0;
    }
    InterlockedExchange(&running, 1);
    return 1;
}

static int run_cycle(rl2_mqtt_client *client, const rl2_module_sampled_config *samples)
{
    // Run one control cycle per active iteration, then yield with Sleep(1).
    // 실행 중에는 반복마다 제어를 한 번 처리하고 Sleep(1)로 대기합니다.
    double window_start = elapsed_ms();
    int cycles = 0;
    double timeout = window_start + 10000;
    for (;;) {
        if (WaitForSingleObject(host_thread, 0) != WAIT_TIMEOUT) break;
        double now = elapsed_ms();
        if (once && now > timeout) break;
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
                // Scale measurements. A batch count must be a whole number from 0 to 100.
                // 측정값은 두 배로 환산합니다. 생산 수량은 0~100 사이 정수만 받습니다.
                double result = value * 2;
                if (!strcmp(samples->read_topics[i], TOPIC "count")) {
                    if (value < 0 || value > 100 || value != (int)value) continue;
                    int produced = (int)value;
                    result = 100 - produced;
                }
                int stored = rl2_mqtt_publish_double(client, samples->write_topics[i], result, 0, 0);
                if (once) {
                    printf("%s = %.1f mm/s\n", input, value);
                    return stored && value == 12.5;
                }
            }

            // Count control cycles even without input. The worker publishes the local Hz sample.
            // 입력이 없어도 제어 주기마다 한 번만 셉니다. Hz 값은 작업자가 발행합니다.
            ++cycles;
            double duration_ms = now - window_start;
            if (!once && duration_ms >= 1000) {
                double hz = cycles * 1000.0 / duration_ms;
                rl2_mqtt_publish_double(client, TOPIC "cycleHz", hz, 0, 0);
                window_start = now;
                cycles = 0;
            }
        }
        Sleep(1);
    }
    return !once;
}

int main(int argc, char **argv)
{
    char test_topic[96];
    rl2_config config = {0};
    // Launcher uses the registered ID for MQTT and logs. This is the standalone ID.
    // 런처에서 실행하면 등록한 ID가 MQTT와 로그에 적용됩니다. 이 값은 직접 실행할 때 씁니다.
    config.client_id = "CApp";
    config.is_auto_reconnect = 1;
    // config.is_use_shared_memory = 1;
    // These arguments belong to CApp in both standalone and Launcher runs.
    // 직접 실행해도 런처로 실행해도 CApp에 지정한 인자만 읽습니다.
    for (int i = 1; i < argc; ++i) {
        if (!strcmp(argv[i], "--once")) once = 1;
        else if (!strcmp(argv[i], "--check-json")) check_json = 1;
        else {
            char *end;
            long port = strtol(argv[i], &end, 10);
            if (*end || port < 1 || port > 65535) return 2;
            config.port_no = (int)port;
        }
    }
    if (once) {
        snprintf(test_topic, sizeof test_topic, "equipment/demo/%s/speed", config.client_id);
        input = test_topic;
    }

    // Register both topics before starting. Keep the client alive until the host exits.
    // 입출력 토픽을 먼저 등록합니다. 호스트 종료 후 클라이언트를 해제합니다.
    const char *inputs[] = { input, TOPIC "input2", TOPIC "count" };
    const char *outputs[] = { output, TOPIC "output2", TOPIC "remaining", TOPIC "cycleHz" };
    // Pair each input with the output at the same index. cycleHz is output only.
    // 입력마다 같은 인덱스의 출력을 사용합니다. cycleHz는 출력 전용입니다.
    rl2_module_sampled_config samples = {0};
    // List only ordinary publishes here. An unknown output cannot trigger network I/O.
    // 루프 밖에서 직접 발행할 토픽만 지정합니다. 출력 이름을 잘못 써도 네트워크로 전송되지 않습니다.
    const char *direct[] = { TOPIC "mode", TOPIC "activeRecipe", "cApp/ready", input };
    samples.direct_publish_topics = direct;
    samples.direct_publish_topic_count = (int)_countof(direct) - (once ? 0 : 1);
    samples.read_topics = inputs;
    samples.read_topic_count = once ? 1 : (int)_countof(inputs);
    samples.write_topics = outputs;
    samples.write_topic_count = once ? 1 : (int)_countof(outputs);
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

    rl2_module module = {0};
    module.context = client;
    module.on_starting = start;
    module.on_stopping = stop;
    module.is_connected = connected;
    rl2_module_info info = { "default", {0}, "Scale measurements and report remaining pieces.", config.client_id };
    int result = 1;
    if (rl2_mqtt_set_callbacks(client, NULL, on_message, client) && start_console_host(&module, &info)) {
        int ok = run_cycle(client, &samples);
        result = finish_console_host();
        if (!ok) result = 1;
    }
    rl2_mqtt_destroy(client);
    return result;
}
