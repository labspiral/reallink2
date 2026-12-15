#include "DemoClient.h"

namespace
{
    constexpr char RequestTopic[] = "mfcApp/request";
    constexpr char ValuePayload[] = R"({"from":"MFCApp","value":42})";
    constexpr char RequestPayload[] = R"({"from":"MFCApp"})";
    constexpr char ReplyPayload[] = R"({"from":"MFCApp","received":true})";
    constexpr size_t PendingLimit = 128;
    constexpr int PreviewLimit = 4096;
}

DemoClient::DemoClient(const rl2_config& config) : client_(rl2_mqtt_create(&config))
{
    // No module host is needed for a view. Keep the context alive until destroy returns.
    // 화면에는 모듈 호스트가 필요 없습니다. 해제될 때까지 콜백의 컨텍스트를 유지하세요.
    rl2_mqtt_callbacks callbacks = { on_connected, on_disconnected, on_message, on_request, this, nullptr };
    if (client_) rl2_mqtt_set_handlers(client_, &callbacks);
    if (client_) rl2_log(RL2_LOG_INFORMATION, 100, "Opening MFCApp");
}

DemoClient::~DemoClient()
{
    rl2_mqtt_destroy(client_);
}

// Disable writes as soon as the user disconnects, even before the network callback.
// 연결 종료를 누르면 네트워크 콜백이 도착하기 전이라도 쓰기를 막습니다.
bool DemoClient::DisconnectDemo()
{
    subscribed_ = false;
    return rl2_mqtt_disconnect(client_) != 0;
}

bool DemoClient::is_connected() const
{
    return subscribed_ && rl2_mqtt_is_connected(client_);
}

bool DemoClient::WriteValue()
{
    return is_connected() && rl2_mqtt_publish(client_, reallink2demo::value_topic,
        ValuePayload, sizeof(ValuePayload) - 1, 1, 0);
}

bool DemoClient::TryReadValue(CStringA& value)
{
    reallink2demo::topic_text sample;
    if (!latestValue_.try_read(sample))
        return false;
    value.SetString(sample.bytes, sample.length);
    return true;
}

LogEntry DemoClient::RequestWinForms()
{
    // Copy the reply on the worker before its thread-local buffer is reused.
    // 작업 스레드의 회신 버퍼가 재사용되기 전에 결과를 복사합니다.
    const char* reply = is_connected() ? rl2_mqtt_request(client_, WinFormsRequestTopic, RequestPayload,
        sizeof(RequestPayload) - 1, nullptr, 3000, 1, 0, nullptr) : nullptr;
    return reply ? LogEntry{ "Reply", WinFormsRequestTopic, reply }
                 : LogEntry{ "Request", WinFormsRequestTopic, "No reply received." };
}

std::deque<LogEntry> DemoClient::Drain(size_t& skipped)
{
    std::deque<LogEntry> result;
    std::lock_guard lock(inboxMutex_);
    result.swap(inbox_);
    skipped = skipped_;
    skipped_ = 0;
    return result;
}

void DemoClient::on_connected(void* context)
{
    auto& self = *static_cast<DemoClient*>(context);
    // Allow the value published by this demo to populate its own read cache.
    // 이 데모가 발행한 값도 자기 읽기 캐시에 저장할 수 있게 합니다.
    self.subscribed_ = rl2_mqtt_subscribe(self.client_, reallink2demo::value_topic, 1, 0)
        && rl2_mqtt_subscribe(self.client_, RequestTopic, 1, 0);
    rl2_log(self.subscribed_ ? RL2_LOG_INFORMATION : RL2_LOG_WARNING, self.subscribed_ ? 102 : 104,
        self.subscribed_ ? "MFC subscriptions registered" : "MFC subscription failed");
    if (!self.subscribed_)
        self.Record("Error", "", "Could not register the demo subscriptions.");
}

void DemoClient::on_disconnected(void* context)
{
    static_cast<DemoClient*>(context)->subscribed_ = false;
}

void DemoClient::on_message(LPCSTR topic, const void* payload, int length, void* context)
{
    auto& self = *static_cast<DemoClient*>(context);
    self.latestValue_.capture(topic, payload, length);
    self.Record("Received", topic, payload, length);
}

void DemoClient::on_request(LPCSTR topic, const void* payload, int length,
    LPCSTR responseTopic, void* ticket, void* context)
{
    auto& self = *static_cast<DemoClient*>(context);
    self.Record("Request", topic, payload, length);
    // Use the reply topic and ticket while the native request callback is still active.
    // 네이티브 요청 콜백이 끝나기 전에 회신 토픽과 티켓을 사용합니다.
    if (!rl2_mqtt_reply(self.client_, responseTopic, ReplyPayload, sizeof(ReplyPayload) - 1, ticket, 0, 0))
        self.Record("Error", topic, "Could not send a reply.");
}

void DemoClient::Record(const char* operation, const char* topic, const void* payload, int length)
{
    const auto* bytes = static_cast<const char*>(payload);
    CStringA preview;
    if (length < 0)
        preview = bytes;
    else if (bytes && length > 0)
        preview.SetString(bytes, length > PreviewLimit ? PreviewLimit : length);
    if (length > PreviewLimit)
        preview += " (preview truncated)";

    std::lock_guard lock(inboxMutex_);
    if (inbox_.size() == PendingLimit)
    {
        inbox_.pop_front();
        ++skipped_;
    }
    inbox_.push_back({ operation, topic, preview });
}
