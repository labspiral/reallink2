#pragma once

#include <afxwin.h>
#include "../Shared/LatestTopicValue.h"
#include "../../SpiralLab.RealLink2.CApi/include/reallink2_c.h"

#include <atomic>
#include <deque>

struct LogEntry
{
    CStringA operation;
    CStringA topic;
    CStringA payload;
};

// The MQTT worker only writes to a bounded inbox. The dialog reads it on its own thread.
// MQTT 워커는 크기가 제한된 수신함에만 기록합니다. 다이얼로그는 UI 스레드에서 수신함을 읽습니다.
class DemoClient final
{
public:
    static constexpr char WinFormsRequestTopic[] = "winformApp/request";

    explicit DemoClient(const rl2_config& config);
    ~DemoClient();
    bool connect() { return client_ && rl2_mqtt_connect(client_); }
    bool is_connected() const;
    bool DisconnectDemo();

    bool WriteValue();
    bool TryReadValue(CStringA& value);
    LogEntry RequestWinForms();
    std::deque<LogEntry> Drain(size_t& skipped);

private:
    rl2_mqtt_client* client_;
    DemoClient(const DemoClient&) = delete;
    DemoClient& operator=(const DemoClient&) = delete;
    static void on_connected(void* context);
    static void on_disconnected(void* context);
    static void on_message(LPCSTR topic, const void* payload, int length, void* context);
    static void on_request(LPCSTR topic, const void* payload, int length,
        LPCSTR responseTopic, void* ticket, void* context);

    void Record(const char* operation, const char* topic, const void* payload, int length = -1);

    std::atomic<bool> subscribed_{ false };
    reallink2demo::latest_topic_value latestValue_;
    std::mutex inboxMutex_;
    std::deque<LogEntry> inbox_;
    size_t skipped_ = 0;
};
