#include <vcl.h>
#pragma hdrstop

#include "Unit1.h"
#include <chrono>

#pragma package(smart_init)
#pragma resource "*.dfm"

using reallink2demo::value_topic;

TForm1* Form1;

namespace
{
    // Resolve only the C functions used by this form. No compiler-specific import library.
    // 폼에서 사용하는 C 함수만 불러오므로 컴파일러 전용 LIB가 필요 없습니다.
    decltype(&rl2_log) api_log;
    decltype(&rl2_mqtt_create) api_create;
    decltype(&rl2_mqtt_set_handlers) api_set_handlers;
    decltype(&rl2_mqtt_connect_with_topics) api_connect_with_topics;
    decltype(&rl2_mqtt_disconnect) api_disconnect;
    decltype(&rl2_mqtt_destroy) api_destroy;
    decltype(&rl2_mqtt_is_connected) api_is_connected;
    decltype(&rl2_mqtt_subscribe) api_subscribe;
    decltype(&rl2_mqtt_publish) api_publish;
    decltype(&rl2_mqtt_request) api_request;
    decltype(&rl2_mqtt_reply) api_reply;

    bool load_api(HMODULE dll)
    {
        if (!dll) return false;
        api_log = (decltype(api_log))GetProcAddress(dll, "rl2_log");
        api_create = (decltype(api_create))GetProcAddress(dll, "rl2_mqtt_create");
        api_set_handlers = (decltype(api_set_handlers))GetProcAddress(dll, "rl2_mqtt_set_handlers");
        api_connect_with_topics = (decltype(api_connect_with_topics))GetProcAddress(dll, "rl2_mqtt_connect_with_topics");
        api_disconnect = (decltype(api_disconnect))GetProcAddress(dll, "rl2_mqtt_disconnect");
        api_destroy = (decltype(api_destroy))GetProcAddress(dll, "rl2_mqtt_destroy");
        api_is_connected = (decltype(api_is_connected))GetProcAddress(dll, "rl2_mqtt_is_connected");
        api_subscribe = (decltype(api_subscribe))GetProcAddress(dll, "rl2_mqtt_subscribe");
        api_publish = (decltype(api_publish))GetProcAddress(dll, "rl2_mqtt_publish");
        api_request = (decltype(api_request))GetProcAddress(dll, "rl2_mqtt_request");
        api_reply = (decltype(api_reply))GetProcAddress(dll, "rl2_mqtt_reply");
        return api_log && api_create &&
            api_set_handlers &&
            api_connect_with_topics &&
            api_disconnect &&
            api_destroy &&
            api_is_connected &&
            api_subscribe &&
            api_publish &&
            api_request &&
            api_reply;
    }

    // Convert the MQTT bytes before the callback returns. Keep VCL controls on the UI thread.
    // 콜백이 끝나기 전에 MQTT 바이트를 변환하고 VCL 컨트롤은 UI 스레드에서 갱신합니다.
    UnicodeString Decode(const char* bytes, int length)
    {
        return bytes && length > 0 ? UnicodeString(UTF8String(bytes, length)) : UnicodeString();
    }

    constexpr char Example[] = R"({"from":"CppBuilderApp","value":42})";

    UnicodeString RequestService(rl2_mqtt_client* client)
    {
        const char* response = api_request(client, "serviceApp/request", Example,
            sizeof(Example) - 1, nullptr, 3000, 1, 0, nullptr);
        if (!response)
            return UnicodeString(L"No response received.");
        return UnicodeString(UTF8String(response));
    }

    void on_connected(void* context)
    {
        // Connect and subscribe, then publish and read the copy made on delivery.
        // 연결하고 구독한 뒤 발행하세요. 수신 콜백에서 복사한 값을 읽습니다.
        TForm1* form = static_cast<TForm1*>(context);
        form->QueueMessage(L"Connected");
        if (!api_subscribe(form->pRealLink, value_topic, 1, 0))
            form->QueueMessage(L"Unable to subscribe to a/test.");
    }

    void on_disconnected(void* context)
    {
        static_cast<TForm1*>(context)->QueueMessage(L"Disconnected");
    }

    void on_message(LPCSTR topic, const void* payload, int length, void* context)
    {
        static_cast<TForm1*>(context)->OnPublish(topic, payload, length);
    }

    void on_request(LPCSTR topic, const void* payload, int length, LPCSTR reply, void* ticket, void* context)
    {
        TForm1* form = static_cast<TForm1*>(context);
        api_reply(form->pRealLink, reply, payload, length, ticket, 0, 0);
        form->QueueMessage(UnicodeString(L"Request ") + UnicodeString(UTF8String(topic)));
    }
}

__fastcall TForm1::TForm1(TComponent* owner)
    : TForm(owner), pRealLink(nullptr), _hDLL(nullptr)
{
#ifdef _WIN64
    _hDLL = LoadLibraryW(L"SpiralLab.RealLink2.CApi.dll");
    if (!_hDLL)
        _hDLL = LoadLibraryW(L"SpiralLab.RealLink2.CApiD.dll");
#else
    _hDLL = LoadLibraryW(L"SpiralLab.RealLink2.CApi32.dll");
    if (!_hDLL)
        _hDLL = LoadLibraryW(L"SpiralLab.RealLink2.CApi32D.dll");
#endif
    if (load_api(_hDLL))
    {
        rl2_config config = {};
        config.client_id = "CppBuilderApp";
        // config.is_use_shared_memory = TRUE;
        config.is_auto_reconnect = TRUE;
        pRealLink = api_create(&config);
    }

    if (pRealLink)
    {
        rl2_mqtt_callbacks handlers = { on_connected, on_disconnected, on_message, on_request, this, nullptr };
        api_set_handlers(pRealLink, &handlers);
        api_log(RL2_LOG_INFORMATION, 100, "Opening CppBuilderApp");
    }
    else
        Memo1->Lines->Add(L"Could not load the RealLink2 DLL or its dependencies.");

    refreshTimer = new TTimer(this);
    refreshTimer->Interval = 60;
    refreshTimer->OnTimer = Refresh;
    Refresh(nullptr);
}

__fastcall TForm1::~TForm1()
{
    refreshTimer->Enabled = false;
    if (pRealLink)
    {
        api_disconnect(pRealLink);
        if (pendingReply.valid())
            pendingReply.wait();
        api_destroy(pRealLink);
    }
    if (_hDLL)
        FreeLibrary(_hDLL);
}

void TForm1::QueueMessage(const UnicodeString& text)
{
    // MQTT callbacks enqueue text for the UI thread.
    // MQTT 콜백은 텍스트를 UI 스레드에 전달합니다.
    std::lock_guard<std::mutex> lock(messageMutex);
    if (messages.size() == 128)
        messages.pop_front();
    messages.push_back(text);
}

void TForm1::OnPublish(const char* topic, const void* payload, int length)
{
    latestValue.capture(topic, payload, length);
    QueueMessage(UnicodeString(UTF8String(topic)) + L"  " + Decode(static_cast<const char*>(payload), length));
}

void __fastcall TForm1::Refresh(TObject*)
{
    std::deque<UnicodeString> buffer;
    {
        std::lock_guard<std::mutex> lock(messageMutex);
        buffer.swap(messages);
    }
    for (const auto& message : buffer)
        Memo1->Lines->Add(message);

    if (pendingReply.valid() && pendingReply.wait_for(std::chrono::milliseconds(0)) == std::future_status::ready)
        Memo1->Lines->Add(pendingReply.get());
    while (Memo1->Lines->Count > 1000)
        Memo1->Lines->Delete(0);

    const bool connected = pRealLink && api_is_connected(pRealLink);
    btnConnect->Enabled = pRealLink && !connected && !connectionRequested;
    btnDisconnect->Enabled = connected || connectionRequested;
    btnPublish->Enabled = connected;
    btnPublishResponse->Enabled = connected && !pendingReply.valid();
}

void __fastcall TForm1::btnConnectClick(TObject*)
{
    // Request both subscriptions on connect. The callback updates the UI asynchronously.
    // 연결할 때 두 토픽을 함께 구독합니다. 연결 결과는 콜백에서 화면에 전달합니다.
    const char* topics[] = { "b/test", "cppBuilderApp/request" };
    connectionRequested = pRealLink && api_connect_with_topics(pRealLink, topics, 2);
    if (!connectionRequested)
        Memo1->Lines->Add(L"Unable to connect.");
}

void __fastcall TForm1::btnDisconnectClick(TObject*)
{
    connectionRequested = false;
    if (pRealLink)
        api_disconnect(pRealLink);
}

void __fastcall TForm1::btnPublishClick(TObject*)
{
    if (pRealLink && api_publish(pRealLink, value_topic, Example, sizeof(Example) - 1, 1, 0))
        Memo1->Lines->Add(L"Published a/test.");
    else
        Memo1->Lines->Add(L"Unable to publish.");
}

void __fastcall TForm1::btnReadValueClick(TObject*)
{
    reallink2demo::topic_text value;
    if (latestValue.try_read(value))
        Memo1->Lines->Add(UnicodeString(L"Latest a/test  ") + Decode(value.bytes, value.length));
    else
        Memo1->Lines->Add(L"No value received on a/test yet.");
}

void __fastcall TForm1::btnPublishResponseClick(TObject*)
{
    if (!pRealLink || pendingReply.valid())
        return;

    // Wait for the reply outside the UI thread.
    // UI 스레드 밖에서 응답을 기다립니다.
    pendingReply = std::async(std::launch::async, RequestService, pRealLink);
}
