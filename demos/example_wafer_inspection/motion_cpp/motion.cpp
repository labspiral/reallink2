#include "ConsoleModuleHost.h"
#include "machine.h"

#define ROOT "equipment/wafer_inspection/01/"
static const char* filters[] = { ROOT "control/cmd", ROOT "io/cmd", ROOT "sim/cmd", ROOT "vision/result" };
static const char* ack_topic = ROOT "control/ack";
static const char* state_topic = ROOT "state";
static const char* alarm_topic = ROOT "alarm";
static const char* trigger_topic = ROOT "vision/trigger";
static const char* result_topic = ROOT "inspection/result";
static const char* outputs[] = { ack_topic, state_topic, alarm_topic, trigger_topic, result_topic };
static const rl2_json_field command_fields[] = {
    RL2_JSON_FIELD(message, Id, RL2_JSON_STRING), RL2_JSON_FIELD(message, Name, RL2_JSON_STRING),
    RL2_JSON_FIELD(message, Value, RL2_JSON_BOOL)
};
static const rl2_json_field frame_fields[] = {
    RL2_JSON_FIELD(frame, CaptureId, RL2_JSON_STRING), RL2_JSON_FIELD(frame, WaferId, RL2_JSON_STRING),
    RL2_JSON_FIELD(frame, Number, RL2_JSON_INT32), RL2_JSON_FIELD(frame, Row, RL2_JSON_INT32),
    RL2_JSON_FIELD(frame, Column, RL2_JSON_INT32), RL2_JSON_FIELD(frame, Xmm, RL2_JSON_INT32),
    RL2_JSON_FIELD(frame, Ymm, RL2_JSON_INT32), RL2_JSON_FIELD(frame, Bin, RL2_JSON_INT32)
};

// Callbacks copy inputs only. Never wait for the broker while holding this lock.
// 콜백은 입력만 복사합니다. 잠금을 잡은 채로 브로커를 기다리지 않습니다.
static SRWLOCK guard = SRWLOCK_INIT;
static message pending[32];
static int head, size;
static volatile LONG interrupted, reset_requested;
static PVOID volatile active_warning;

static void receive(const char* topic, const void* payload, int bytes, int retained, void*)
{
    if (retained) return;
    message item = {};
    if (same(topic, filters[camera])) {
        item.source = camera;
        if (!rl2_mqtt_json_decode(RL2_JSON_OBJECT(item.result, frame_fields), payload, bytes)) return;
    } else {
        if (same(topic, filters[control])) item.source = control;
        else if (same(topic, filters[output])) item.source = output;
        else if (same(topic, filters[simulate])) item.source = simulate;
        else return;
        item.has_value = rl2_mqtt_json_decode(RL2_JSON_OBJECT(item, command_fields), payload, bytes) != 0;
        if (!item.has_value && !rl2_mqtt_json_decode(&item, sizeof(item), command_fields, 2, payload, bytes)) return;
        if (!item.Id[0] || !item.Name[0]) return;
    }
    AcquireSRWLockExclusive(&guard);
    bool full = size == _countof(pending);
    if (!full) pending[(head + size++) % _countof(pending)] = item;
    ReleaseSRWLockExclusive(&guard);
    if (full) rl2_log(RL2_LOG_WARNING, 201, "Input queue full");
}

static bool take(message& item)
{
    AcquireSRWLockExclusive(&guard);
    bool found = size != 0;
    if (found) {
        item = pending[head];
        head = (head + 1) % _countof(pending);
        --size;
    }
    ReleaseSRWLockExclusive(&guard);
    return found;
}

static void disconnected(void*) { InterlockedExchange(&interrupted, 1); }
static int reset_module(void*) { InterlockedExchange(&reset_requested, 1); return 1; }
static const char* warning(void*) { return (const char*)InterlockedCompareExchangePointer(&active_warning, nullptr, nullptr); }

static int start(void* context)
{
    auto* client = (rl2_mqtt_client*)context;
    if (!rl2_mqtt_connect_with_topics(client, filters, _countof(filters)) || !wait_until_connected(client)) return 0;
    rl2_log(RL2_LOG_INFORMATION, 100, "WI-01 XY stage ready");
    InterlockedExchange(&running, 1);
    return 1;
}

static bool send_json(rl2_mqtt_client* client, const char* topic, const char* json)
{
    if (rl2_mqtt_publish_json(client, topic, json, 1, 0)) return true;
    disconnected(nullptr);
    return false;
}

// Acknowledgments include an external command ID. Encode it with the C API for correct escaping.
// 명령 ID는 외부 문자열이므로 C API로 이스케이프하여 응답합니다.
static bool acknowledge(rl2_mqtt_client* client, machine& stage, const message& cmd)
{
    static char recent[64][65];
    static int cursor;
    for (const auto& id : recent) if (same(id, cmd.Id)) return true;
    strcpy_s(recent[cursor], cmd.Id);
    cursor = (cursor + 1) % _countof(recent);
    struct notice { char Id[65], Level[16], Message[128]; };
    const rl2_json_field fields[] = {
        RL2_JSON_FIELD(notice, Id, RL2_JSON_STRING), RL2_JSON_FIELD(notice, Level, RL2_JSON_STRING),
        RL2_JSON_FIELD(notice, Message, RL2_JSON_STRING)
    };
    notice ack = {};
    const char* reason = stage.apply(cmd);
    strcpy_s(ack.Id, cmd.Id);
    strcpy_s(ack.Level, reason ? "Rejected" : "Info");
    if (reason) strcpy_s(ack.Message, reason);
    else sprintf_s(ack.Message, "%s %s", cmd.Name, cmd.has_value ? (cmd.Value ? "on" : "off") : "accepted");
    rl2_log(RL2_LOG_INFORMATION, 101, ack.Message);
    char json[1024];
    return rl2_mqtt_json_encode(RL2_JSON_OBJECT(ack, fields), json, sizeof(json)) && send_json(client, ack_topic, json);
}

static const char* bool_json(bool value) { return value ? "true" : "false"; }

// Only local identifiers and fixed labels go into these nested JSON objects.
// 중첩 JSON에는 장비에서 생성한 식별자와 고정 문구만 사용합니다.
static void frame_json(const frame& f, char (&json)[512])
{
    if (!f.Number) { strcpy_s(json, "null"); return; }
    const char* defects[] = { "Pending", "Good", "Scratch", "Particle", "Chip" };
    char result[128] = {};
    if (f.Bin) sprintf_s(result, ",\"Bin\":%d,\"Verdict\":\"%s\",\"Defect\":\"%s\"",
        f.Bin, f.Bin == 1 ? "PASS" : "FAIL", defects[f.Bin]);
    sprintf_s(json, R"({"CaptureId":"%s","WaferId":"%s","Number":%d,"Row":%d,"Column":%d,"Xmm":%d,"Ymm":%d,"DropFrame":%s%s})",
        f.CaptureId, f.WaferId, f.Number, f.Row, f.Column, f.Xmm, f.Ymm, bool_json(f.DropFrame), result);
}

static bool report(rl2_mqtt_client* client, const machine& s, bool finished)
{
    char summary[512], last[512], json[2048];
    sprintf_s(summary, R"("WaferId":"%s","Passed":%d,"Failed":%d,"BinCounts":{"1":%d,"2":%d,"3":%d,"4":%d},"Map":"%s")",
        s.wafer_id, s.bins[1], s.count - s.bins[1], s.bins[1], s.bins[2], s.bins[3], s.bins[4], s.map);
    if (finished) {
        sprintf_s(json, "{%s}", summary);
        rl2_log(RL2_LOG_INFORMATION, 102, "Wafer inspection complete");
        if (!send_json(client, result_topic, json)) return false;
    }
    char fault[160] = "null", warn[160] = "null";
    if (s.error) sprintf_s(fault, "\"%s\"", s.error);
    if (s.warning()) sprintf_s(warn, "\"%s\"", s.warning());
    const char* lamp = s.error ? "Red" : s.warning() || same(s.phase, "Paused") || same(s.phase, "Ready") ? "Amber" : "Green";
    frame_json(s.last, last);
    sprintf_s(json, R"({%s,"Last":%s,"Phase":"%s","Step":"%s","Xmm":%.2f,"Ymm":%.2f,)"
        R"("DoorClosed":%s,"WaferPresent":%s,"Vacuum":%s,"Clamp":%s,"Light":%s,"LowLight":%s,)"
        R"("VisionReady":%s,"CameraTimeout":%s,"CanStart":%s,"CanStop":%s,"CanReset":%s,)"
        R"("CanSetOutput":%s,"CanChangeWafer":%s,"CanDropFrame":%s,"Error":%s,"Warning":%s,"Lamp":"%s"})",
        summary, last, s.phase, s.step, s.x, s.y, bool_json(s.door), bool_json(s.wafer), bool_json(s.vacuum),
        bool_json(s.clamp), bool_json(s.light), bool_json(s.low_light), bool_json(s.ready), bool_json(s.timeout),
        bool_json(!s.start_block()), bool_json(s.moving()), bool_json(!s.moving() && s.door),
        bool_json(!s.moving() && !s.error), bool_json(s.can_change()), bool_json(s.can_drop()), fault, warn, lamp);
    return send_json(client, state_topic, json);
}

static void run_cycle(rl2_mqtt_client* client)
{
    machine stage;
    const char* previous = nullptr;
    ULONGLONG next_status = 0;
    for (;;) {
        if (WaitForSingleObject(host_thread, 0) != WAIT_TIMEOUT) break;
        Sleep(1);
        if (InterlockedExchange(&reset_requested, 0) && stage.door) stage.reset();
        if (InterlockedExchange(&interrupted, 0) || !module_running() || !connected(client)) {
            // Do not replay a command or resume travel after losing the broker.
            // 브로커가 복구되어도 이전 명령을 반복하거나 이동을 재개하지 않습니다.
            stage.pause();
            stage.ready = false;
            AcquireSRWLockExclusive(&guard);
            size = 0;
            ReleaseSRWLockExclusive(&guard);
            next_status = 0;
            Sleep(20);
            continue;
        }

        double ready = 0;
        bool online = rl2_mqtt_try_read(client, ROOT "vision/ready", 3000, &ready) && ready == 1;
        if (online != stage.ready) next_status = 0;
        stage.ready = online;
        bool finished = false;
        message item;
        if (take(item)) {
            if (item.source == camera) {
                if (stage.accept(item.result)) finished = stage.count == machine::total;
            } else if (!acknowledge(client, stage, item)) continue;
            next_status = 0;
        }
        if (stage.tick()) {
            char trigger[512];
            frame_json(stage.exposure, trigger);
            if (!send_json(client, trigger_topic, trigger)) continue;
        }

        const char* problem = stage.error ? stage.error : stage.warning();
        if (problem != previous) {
            InterlockedExchangePointer(&active_warning, stage.error ? nullptr : (void*)stage.warning());
            char alarm[256];
            sprintf_s(alarm, R"({"Level":"%s","Message":"%s"})", stage.error ? "Error" : problem ? "Warning" : "Clear",
                problem ? problem : "Alarm cleared.");
            if (!send_json(client, alarm_topic, alarm)) continue;
            if (stage.error) rl2_log(RL2_LOG_ERROR, 202, stage.error);
            previous = problem;
            next_status = 0;
        }
        if (GetTickCount64() >= next_status && report(client, stage, finished))
            next_status = GetTickCount64() + (stage.moving() ? 45 : 1000);
    }
}

int main()
{
    rl2_config config = {};
    config.client_id = "motion";
    config.is_auto_reconnect = 1;

    // Sample the numeric heartbeat. Commands, frames and the map are independent JSON messages.
    // 숫자 준비 신호만 Sampled로 읽고 명령, 촬영 결과, 맵은 각각 JSON으로 주고받습니다.
    const char* inputs[] = { ROOT "vision/ready" };
    rl2_module_sampled_config samples = {};
    samples.read_topics = inputs;
    samples.read_topic_count = _countof(inputs);
    samples.direct_publish_topics = outputs;
    samples.direct_publish_topic_count = _countof(outputs);
    samples.publish_interval_ms = 25;
    samples.max_output_age_ms = 100;
    rl2_mqtt_client* client = rl2_module_sampled_create(&config, &samples);
    if (!client) return 1;
    rl2_mqtt_callbacks events = {};
    events.message_with_retain = receive;
    events.disconnected = disconnected;
    if (!rl2_mqtt_set_handlers(client, &events)) {
        rl2_mqtt_destroy(client);
        return 1;
    }
    rl2_module module = {};
    module.context = client;
    module.on_starting = start;
    module.on_stopping = stop;
    module.on_reset = reset_module;
    module.is_connected = connected;
    module.warning_message = warning;
    rl2_module_info info = { "wafer_inspection", {0}, "Move the XY stage, control the chuck and trigger one inspection per die.", config.client_id };
    int result = 1;
    if (start_console_host(&module, &info)) {
        run_cycle(client);
        result = finish_console_host();
    }
    rl2_mqtt_destroy(client);
    return result;
}
