#include <vcl.h>
#pragma hdrstop

#include "Unit1.h"
#include <System.SysUtils.hpp>
#include <string.h>
#include <wchar.h>
#include <objbase.h>

#pragma package(smart_init)
#pragma resource "*.dfm"

TForm1 *Form1;
static RealLinkApi api;

__fastcall TForm1::TForm1(TComponent *owner)
    : TForm(owner), dll(NULL), client(NULL), connecting(false), subscribed(false), waitingForResult(false)
{
    InitializeCriticalSection(&gate);
    ZeroMemory(&latest, sizeof(latest));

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
        rl2_mqtt_callbacks events = { NULL, Disconnected, Received, Reply, this, NULL };
        if (client && !api.set_handlers(client, &events))
        {
            api.destroy(client);
            client = NULL;
        }
    }
    if (client)
        api.log(RL2_LOG_INFORMATION, 100, "Opening CppBuilderApp");
    else
        lblHint->Caption = UnicodeString(L"Cannot start the MQTT client. Check ") + path;
    UpdateButtons();
    displayTimer->Enabled = true;
}

__fastcall TForm1::~TForm1()
{
    // Stop callbacks before releasing their storage or unloading the DLL.
    // 수신 데이터와 DLL을 해제하기 전에 모든 콜백을 종료합니다.
    displayTimer->Enabled = false;
    if (client) api.destroy(client);
    if (dll) FreeLibrary(dll);
    DeleteCriticalSection(&gate);
}

void __fastcall TForm1::btnConnectClick(TObject *)
{
    connecting = api.connect(client) != 0;
    if (!connecting) lblHint->Caption = L"Could not connect. Check the broker.";
    UpdateButtons();
}

void __fastcall TForm1::btnSubscribeClick(TObject *)
{
    // Subscribe once. The SDK restores these filters after automatic reconnection.
    // 한 번 구독하면 자동 재연결 시 SDK가 구독을 복원합니다.
    subscribed = api.subscribe(client, "motion/x/state", 1, 0)
        && api.subscribe(client, "motion/x/position", 1, 0)
        && api.subscribe(client, "motion/x/result", 1, 0)
        && api.subscribe(client, "CppBuilderApp/request", 1, 0);
    lblHint->Caption = subscribed ? L"Enter the target position, then select Publish." : L"Subscribe failed.";
    UpdateButtons();
}

// This local query waits up to 150 ms. Keep it out of callbacks and control loops.
// 최대 150ms 대기하는 로컬 조회입니다. 콜백이나 제어 루프에서는 호출하지 않습니다.
void __fastcall TForm1::btnRequestClick(TObject *)
{
    int bytes = 0;
    const char* answer = api.request_json(client, "serviceApp/request",
        "{\"operation\":\"GetStatus\"}", NULL, 150, 1, 0, &bytes);
    if (answer) lblHint->Caption = UnicodeString(UTF8String(answer, bytes));
    else lblHint->Caption = L"No reply. Check CSharpServiceApp.";
}

void __cdecl TForm1::Reply(const char* topic, const void*, int, const char* reply, void* ticket, void* context)
{
    TForm1* form = static_cast<TForm1*>(context);
    if (!strcmp(topic, "CppBuilderApp/request"))
        api.reply_json(form->client, reply, "{\"from\":\"CppBuilderApp\",\"online\":true}", ticket, 1, 0);
}

void __fastcall TForm1::btnPublishClick(TObject *)
{
    UnicodeString input = editTarget->Text.Trim();
    wchar_t *end = NULL;
    double target = wcstod(input.c_str(), &end);
    if (input.IsEmpty() || *end || !(target >= 0 && target <= 1000))
    {
        lblHint->Caption = L"Enter a number from 0 to 1000.";
        return;
    }

    // The ID connects a later result to this command. Send only once and do not retain.
    // 나중에 받은 결과와 연결할 명령 ID를 만듭니다. 명령은 한 번만 보내고 보존하지 않습니다.
    struct MoveCommand { char id[33]; char command[5]; double position; };
    MoveCommand move = { "", "Move", target };
    const rl2_json_field fields[] = {
        RL2_JSON_FIELD(MoveCommand, id, RL2_JSON_STRING),
        RL2_JSON_FIELD(MoveCommand, command, RL2_JSON_STRING),
        RL2_JSON_FIELD(MoveCommand, position, RL2_JSON_DOUBLE)
    };
    GUID guid;
    if (FAILED(CoCreateGuid(&guid)))
    {
        lblHint->Caption = L"Could not create a command ID.";
        return;
    }
    const BYTE *bytes = reinterpret_cast<const BYTE *>(&guid);
    const char hex[] = "0123456789abcdef";
    for (int i = 0; i < 16; ++i)
    {
        move.id[2 * i] = hex[bytes[i] >> 4];
        move.id[2 * i + 1] = hex[bytes[i] & 15];
    }

    char json[160];
    if (!api.json_encode(RL2_JSON_OBJECT(move, fields), json, sizeof(json)))
    {
        lblHint->Caption = L"Could not prepare the command.";
        return;
    }
    editCommandId->Text = UnicodeString(UTF8String(move.id));
    // Discard the previous result before sending so a fast reply is never cleared.
    // 새 결과가 먼저 도착해 지워지지 않도록 발행 전에 이전 결과만 비웁니다.
    EnterCriticalSection(&gate);
    latest.result[0] = 0;
    LeaveCriticalSection(&gate);
    waitingForResult = api.publish_json(client, "motion/x/cmd", json, 1, 0) != 0;
    if (!waitingForResult)
    {
        memoResult->Text = L"Outcome unknown";
        lblHint->Caption = L"Publish failed. Check the connection.";
        return;
    }
    memoResult->Text = L"Waiting for result";
    lblHint->Caption = L"Published. Compare the result ID with the command ID.";
    api.log(RL2_LOG_INFORMATION, 101, "Published motion/x/cmd");
}

void __cdecl TForm1::Disconnected(void *context)
{
    TForm1 *form = static_cast<TForm1 *>(context);
    EnterCriticalSection(&form->gate);
    ZeroMemory(&form->latest, sizeof(form->latest));
    LeaveCriticalSection(&form->gate);
}

void __cdecl TForm1::Received(const char *topic, const void *data, int bytes, void *context)
{
    // Copy only the latest UTF-8 bytes. VCL controls belong to the UI thread.
    // 최신 UTF-8 데이터만 복사하고 VCL 컨트롤은 화면 스레드에서 갱신합니다.
    if (strcmp(topic, "motion/x/state") != 0 && strcmp(topic, "motion/x/position") != 0 &&
        strcmp(topic, "motion/x/result") != 0) return;
    TForm1 *form = static_cast<TForm1 *>(context);
    EnterCriticalSection(&form->gate);
    Latest &value = form->latest;
    if (strcmp(topic, "motion/x/position") == 0)
        value.hasPosition = true;
    else
    {
        bool state = strcmp(topic, "motion/x/state") == 0;
        char *text = state ? value.state : value.result;
        int capacity = state ? sizeof(value.state) : sizeof(value.result);
        text[0] = 0;
        if (data && bytes > 0 && bytes < capacity && !memchr(data, 0, bytes))
        {
            memcpy(text, data, bytes);
            text[bytes] = 0;
        }
    }
    LeaveCriticalSection(&form->gate);
}

void __fastcall TForm1::btnReadClick(TObject *)
{
    EnterCriticalSection(&gate);
    Latest copy = latest;
    LeaveCriticalSection(&gate);

    // Positions are cached by the DLL. Ignore numbers older than 60 seconds.
    // 위치는 DLL이 캐시합니다. 수신 후 60초가 지난 숫자는 표시하지 않습니다.
    double value;
    UnicodeString position = L"--";
    if (copy.hasPosition && api.try_read(client, "motion/x/position", 60000, &value))
        position = FloatToStr(value);
    UnicodeString state = UnicodeString(UTF8String(copy.state));
    if (state.Length() >= 2 && state[1] == L'"' && state[state.Length()] == L'"')
        state = state.SubString(2, state.Length() - 2);

    UnicodeString result = UnicodeString(UTF8String(copy.result));
    struct MoveResult { char id[80]; };
    MoveResult reply = { 0 };
    const rl2_json_field fields[] = { RL2_JSON_FIELD(MoveResult, id, RL2_JSON_STRING) };
    if (!result.IsEmpty() && !editCommandId->Text.IsEmpty() &&
        api.json_decode(RL2_JSON_OBJECT(reply, fields), copy.result, (int)strlen(copy.result)))
    {
        bool matched = editCommandId->Text == UnicodeString(UTF8String(reply.id));
        if (matched) waitingForResult = false;
        result = UnicodeString(matched ? L"Matched  " : L"Different ID  ") + result;
    }
    if (editState->Text != state) editState->Text = state;
    if (editPosition->Text != position) editPosition->Text = position;
    if (!result.IsEmpty() && memoResult->Text != result) memoResult->Text = result;
}

void __fastcall TForm1::btnDisconnectClick(TObject *)
{
    connecting = subscribed = false;
    api.disconnect(client);
    editState->Clear();
    editPosition->Clear();
    lblHint->Caption = L"Start CSharpServiceApp, then connect and subscribe.";
    UpdateButtons();
}

void TForm1::UpdateButtons()
{
    bool connected = client && api.is_connected(client);
    // Losing the connection cannot tell us whether the move ran. Never resend it.
    // 연결이 끊기면 이동 실행 여부를 알 수 없습니다. 명령을 재전송하지 않습니다.
    if (!connected && waitingForResult)
    {
        waitingForResult = false;
        memoResult->Text = L"Outcome unknown";
    }
    btnConnect->Enabled = client && !connecting && !connected;
    btnDisconnect->Enabled = connecting || connected;
    btnSubscribe->Enabled = connected && !subscribed;
    btnPublish->Enabled = connected && subscribed;
    btnRequest->Enabled = connected;
    btnRead->Enabled = connected && subscribed;
    lblConnection->Caption = connected ? L"Connected" : connecting ? L"Connecting..." : L"Disconnected";
}

void __fastcall TForm1::displayTimerTimer(TObject *)
{
    UpdateButtons();
    if (btnRead->Enabled && autoRead->Checked) btnReadClick(NULL);
}
