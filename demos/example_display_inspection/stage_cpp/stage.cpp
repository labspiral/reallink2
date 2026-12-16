// Controller sends a fresh destination every cycle. Valid travel is limited to this station.
// 제어기가 목표를 갱신하는 동안만 이 장비의 허용 위치로 이동합니다.
#define AXIS "equipment/display_inspection/01/stage/"
#define HOME_MM 0.0
#define SPEED_MM_S 190.0

static bool valid_target(int mm)
{
    return mm >= 80 && mm <= 640 && mm % 80 == 0;
}

#include "../../Equipment/axis.h"

int main()
{
    rl2_config config = {};
    config.client_id = "display_inspection_stage";
    config.is_auto_reconnect = 1;
    const char* inputs[] = { AXIS "order" };
    const char* outputs[] = { AXIS "position", AXIS "done", AXIS "homed", AXIS "ready" };
    rl2_module_sampled_config samples = {};
    samples.read_topics = inputs;
    samples.read_topic_count = (int)_countof(inputs);
    samples.write_topics = outputs;
    samples.write_topic_count = (int)_countof(outputs);
    samples.publish_interval_ms = 25;
    samples.max_output_age_ms = 100;

    rl2_mqtt_client* client = rl2_module_sampled_create(&config, &samples);
    if (!client) return 1;
    // The host processes Launcher commands while the main thread runs the axis.
    // 호스트가 런처 명령을 처리하고 메인 스레드가 축을 구동합니다.
    rl2_module module = {};
    module.context = client;
    module.on_starting = start;
    module.on_stopping = stop;
    module.is_connected = connected;
    rl2_module_info info = { "display_inspection", {0}, "Display inspection · C++ Sampled stage.", config.client_id };
    int result = 1;
    if (start_console_host(&module, &info)) {
        run_cycle(client);
        result = finish_console_host();
    }
    rl2_mqtt_destroy(client);
    return result;
}
