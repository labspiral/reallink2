#include <vcl.h>
#pragma hdrstop

#include "Unit1.h"
#include <System.SysUtils.hpp>
#include <string.h>

#pragma package(smart_init)
#pragma resource "*.dfm"

TForm1 *Form1;
static RealLinkApi api;
static const char ValueTopic[] = "a/test";
static const char Example[] = "{\"from\":\"CppBuilderApp\",\"value\":42}";

// Copy UTF-8 bytes while the callback or reply buffer is still valid.
// 콜백이나 응답 버퍼가 유효할 때 지정된 바이트 수만큼 읽습니다.
static UnicodeString Decode(const char *data, int length)
{
    if (!data || length <= 0)
        return UnicodeString();
    return UnicodeString(UTF8String(data, length));
}

static void __cdecl OnConnected(void *context)
{
    TForm1 *form = static_cast<TForm1 *>(context);
    form->QueueMessage(L"Connected");
    // no_local = 0 also delivers this form's own writes to Read value.
    // no_local을 0으로 지정하면 이 화면에서 쓴 값도 다시 수신해 읽을 수 있습니다.
    if (!api.subscribe(form->client, ValueTopic, 1, 0))
        form->QueueMessage(L"Unable to subscribe to a/test.");
}

static void __cdecl OnDisconnected(void *context)
{
    static_cast<TForm1 *>(context)->QueueMessage(L"Disconnected");
}

static void __cdecl OnMessage(const char *topic, const void *payload, int length, void *context)
{
    static_cast<TForm1 *>(context)->Receive(topic, payload, length);
}

static void __cdecl OnRequest(const char *topic, const void *payload, int length,
    const char *responseTopic, void *ticket, void *context)
{
    // Reply before returning. The ticket belongs to this callback.
    // 응답 식별자는 이 콜백 안에서만 유효하므로 바로 회신합니다.
    TForm1 *form = static_cast<TForm1 *>(context);
    if (api.reply(form->client, responseTopic, payload, length, ticket, 1, 0))
        form->QueueMessage(UnicodeString(L"Replied to ") + UnicodeString(UTF8String(topic)));
    else
        form->QueueMessage(L"Reply failed.");
}

// A request waits for up to three seconds. Keep the form responsive while waiting.
// 응답은 최대 3초간 기다립니다. 그동안 화면이 멈추지 않도록 작업 스레드를 사용합니다.
class TServiceRequest : public TThread
{
    TForm1 *form;
protected:
    void __fastcall Execute()
    {
        int bytes = 0;
        const char *reply = api.request_json(form->client, "serviceApp/request", Example,
            NULL, 3000, 1, 0, &bytes);
        if (reply)
            form->QueueMessage(UnicodeString(L"Service  ") + Decode(reply, bytes));
        else
            form->QueueMessage(L"No response received.");
    }
public:
    __fastcall TServiceRequest(TForm1 *owner) : TThread(true), form(owner)
    {
        FreeOnTerminate = false;
    }
};

__fastcall TForm1::TForm1(TComponent *owner)
    : TForm(owner), dll(NULL), timer(NULL), request(NULL), connectionRequested(false),
      messages(NULL), pending(NULL), hasValue(false), client(NULL)
{
    InitializeCriticalSection(&gate);
    messages = new TStringList();
    pending = new TStringList();

    // Load the matching DLL copied next to this EXE by the project.
    // 프로젝트가 실행 파일 옆에 복사한 동일 비트 수의 DLL을 불러옵니다.
    UnicodeString path = ExtractFilePath(Application->ExeName);
#if defined(_WIN64) || defined(__WIN64__)
    path += L"SpiralLab.RealLink2.CApi.dll";
#else
    path += L"SpiralLab.RealLink2.CApi32.dll";
#endif
    dll = LoadLibraryW(path.c_str());
    if (api.load(dll))
    {
        rl2_config config = { 0 };
        config.client_id = "CppBuilderApp";
        config.is_auto_reconnect = 1;
        // config.is_use_shared_memory = 1;
        client = api.create(&config);
        rl2_mqtt_callbacks events = { OnConnected, OnDisconnected, OnMessage, OnRequest, this, NULL };
        if (client && !api.set_handlers(client, &events))
        {
            api.destroy(client);
            client = NULL;
        }
        if (client)
            api.log(RL2_LOG_INFORMATION, 100, "Opening CppBuilderApp");
        else
            Memo1->Lines->Add(L"Could not initialize the MQTT client.");
    }
    else
        Memo1->Lines->Add(UnicodeString(L"Check the DLL and its exports: ") + path);

    timer = new TTimer(this);
    timer->Interval = 60;
    timer->OnTimer = RefreshMessages;
    RefreshMessages(NULL);
}

__fastcall TForm1::~TForm1()
{
    timer->Enabled = false;
    if (client)
        api.disconnect(client);
    if (request)
    {
        request->WaitFor();
        delete request;
    }
    // Stop all callbacks before releasing the form's queue or unloading the DLL.
    // 모든 콜백이 끝난 뒤 화면의 메시지 큐와 DLL을 해제합니다.
    if (client)
        api.destroy(client);
    if (dll)
        FreeLibrary(dll);
    delete pending;
    delete messages;
    DeleteCriticalSection(&gate);
}

void TForm1::QueueMessage(const UnicodeString &text)
{
    EnterCriticalSection(&gate);
    try
    {
        if (messages->Count >= 128)
            messages->Delete(0);
        messages->Add(text);
    }
    __finally
    {
        LeaveCriticalSection(&gate);
    }
}

void TForm1::Receive(const char *topic, const void *payload, int length)
{
    if (length > 16384)
    {
        QueueMessage(L"Message exceeds the 16,384 byte demo limit.");
        return;
    }
    UnicodeString text = Decode(static_cast<const char *>(payload), length);
    if (strcmp(topic, ValueTopic) == 0)
    {
        EnterCriticalSection(&gate);
        try
        {
            latest = text;
            hasValue = true;
        }
        __finally
        {
            LeaveCriticalSection(&gate);
        }
    }
    QueueMessage(UnicodeString(UTF8String(topic)) + L"  " + text);
}

void __fastcall TForm1::RefreshMessages(TObject *)
{
    // Swap queues quickly. Only this UI thread touches VCL controls.
    // 큐만 빠르게 바꾸고 VCL 컨트롤은 화면 스레드에서만 갱신합니다.
    EnterCriticalSection(&gate);
    TStringList *batch = messages;
    messages = pending;
    pending = batch;
    LeaveCriticalSection(&gate);

    if (pending->Count > 0)
    {
        Memo1->Lines->AddStrings(pending);
        pending->Clear();
    }
    while (Memo1->Lines->Count > 1000)
        Memo1->Lines->Delete(0);

    if (request && WaitForSingleObject((HANDLE)request->Handle, 0) == WAIT_OBJECT_0)
    {
        delete request;
        request = NULL;
    }
    bool connected = client && api.is_connected(client);
    btnConnect->Enabled = client && !connected && !connectionRequested;
    btnDisconnect->Enabled = connected || connectionRequested;
    btnPublish->Enabled = connected;
    btnPublishResponse->Enabled = connected && !request;
}

void __fastcall TForm1::btnConnectClick(TObject *)
{
    // Subscribe on connect and again after automatic reconnection.
    // 처음 연결하거나 자동 재연결할 때 구독할 토픽을 지정합니다.
    const char *topics[] = { "b/test", "cppBuilderApp/request" };
    connectionRequested = client && api.connect_with_topics(client, topics, 2);
    if (!connectionRequested)
        Memo1->Lines->Add(L"Unable to connect.");
}

void __fastcall TForm1::btnDisconnectClick(TObject *)
{
    connectionRequested = false;
    if (client)
        api.disconnect(client);
}

void __fastcall TForm1::btnPublishClick(TObject *)
{
    if (client && api.publish_json(client, ValueTopic, Example, 1, 0))
        Memo1->Lines->Add(L"Published a/test.");
    else
        Memo1->Lines->Add(L"Unable to publish.");
}

void __fastcall TForm1::btnReadValueClick(TObject *)
{
    // Read the last delivery, which may be older than the current broker value.
    // 마지막으로 받은 값을 읽습니다. 현재 브로커 값보다 오래됐을 수 있습니다.
    EnterCriticalSection(&gate);
    bool available = hasValue;
    UnicodeString text = latest;
    LeaveCriticalSection(&gate);
    if (available)
        Memo1->Lines->Add(UnicodeString(L"Latest a/test  ") + text);
    else
        Memo1->Lines->Add(L"No value received on a/test yet.");
}

void __fastcall TForm1::btnPublishResponseClick(TObject *)
{
    if (!client || request)
        return;
    request = new TServiceRequest(this);
    request->Start();
}
