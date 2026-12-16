#include <afxwin.h>
#include <afxdialogex.h>
#include <afxmt.h>
#include "reallink2_c.h"
#include "resource.h"

#pragma comment(linker, "/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='*' publicKeyToken='6595b64144ccf1df' language='*'\"")

class MainDialog : public CDialogEx
{
public:
    MainDialog() : CDialogEx(IDD_MFCAPP) {}

protected:
    BOOL OnInitDialog() override
    {
        CDialogEx::OnInitDialog();
        // Create one MQTT client for the dialog. / 대화상자에서 MQTT 클라이언트 하나를 사용합니다.
        rl2_config config = {};
        config.client_id = "MFCApp";
        config.is_auto_reconnect = TRUE;
        // config.is_use_shared_memory = TRUE;
        client_ = rl2_mqtt_create(&config);
        rl2_mqtt_callbacks callbacks = { NULL, Disconnected, Received, Reply, this, NULL };
        if (!client_ || !rl2_mqtt_set_handlers(client_, &callbacks))
        {
            AfxMessageBox(L"Cannot create the MQTT client.");
            EndDialog(IDABORT);
            return FALSE;
        }
        rl2_log(RL2_LOG_INFORMATION, 100, "Opening MFCApp");
        SetDlgItemText(IDC_TARGET, L"100");
        CheckDlgButton(IDC_AUTO_READ, BST_CHECKED);
        SetTimer(1, 100, NULL);
        return TRUE;
    }

    void OnOK() override {} // Enter never sends a move. / Enter 키로는 이동 명령을 보내지 않습니다.

    void OnConnect()
    {
        connecting_ = rl2_mqtt_connect(client_) != 0;
        if (!connecting_) SetDlgItemText(IDC_HINT, L"Could not connect. Check the broker.");
        UpdateButtons();
    }

    void OnSubscribe()
    {
        // Subscribe before publishing. / 명령을 보내기 전에 응답 토픽을 구독합니다.
        subscribed_ = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
                   && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
                   && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0)
                   && rl2_mqtt_subscribe(client_, "MFCApp/request", 1, 0);
        SetDlgItemText(IDC_HINT, subscribed_ ? L"Enter the target position, then select Publish." : L"Subscribe failed.");
        UpdateButtons();
    }

    // A short local query blocks for up to 150 ms. Never call it in a callback or control loop.
    // 로컬 상태 조회는 최대 150ms 대기하므로 수신 콜백이나 제어 루프에서 호출하지 않습니다.
    void OnRequest()
    {
        int bytes = 0;
        const char* answer = rl2_mqtt_request_json(client_, "serviceApp/request",
            "{\"operation\":\"GetStatus\"}", NULL, 150, 1, 0, &bytes);
        if (answer) SetDlgItemText(IDC_HINT, CA2W(CStringA(answer, bytes), CP_UTF8));
        else SetDlgItemText(IDC_HINT, L"No reply. Check CSharpServiceApp.");
    }

    static void __cdecl Reply(const char* topic, const void*, int, const char* reply, void* ticket, void* context)
    {
        MainDialog* dialog = static_cast<MainDialog*>(context);
        if (!strcmp(topic, "MFCApp/request"))
            rl2_mqtt_reply_json(dialog->client_, reply, "{\"from\":\"MFCApp\",\"online\":true}", ticket, 1, 0);
    }

    void OnPublish()
    {
        CString input;
        GetDlgItemText(IDC_TARGET, input);
        input.Trim();
        wchar_t* end = NULL;
        double target = wcstod(input, &end);
        if (input.IsEmpty() || *end || !(target >= 0 && target <= 1000))
        {
            SetDlgItemText(IDC_HINT, L"Enter a number from 0 to 1000.");
            return;
        }

        // Encode a fresh ID with the target. Never retain a move command.
        // 명령마다 새 ID를 넣고 이동 명령은 보존하지 않습니다.
        struct Move { char id[33]; char command[5]; double position; };
        Move move = { "", "Move", target };
        const rl2_json_field fields[] = {
            RL2_JSON_FIELD(Move, id, RL2_JSON_STRING),
            RL2_JSON_FIELD(Move, command, RL2_JSON_STRING),
            RL2_JSON_FIELD(Move, position, RL2_JSON_DOUBLE)
        };
        GUID guid;
        if (FAILED(CoCreateGuid(&guid))) {
            SetDlgItemText(IDC_HINT, L"Cannot create a command ID.");
            return;
        }
        const BYTE* bytes = reinterpret_cast<const BYTE*>(&guid);
        for (int i = 0; i < 16; ++i)
            sprintf_s(move.id + i * 2, 3, "%02x", static_cast<unsigned>(bytes[i]));

        char json[160];
        if (!rl2_mqtt_json_encode(RL2_JSON_OBJECT(move, fields), json, sizeof(json))) {
            SetDlgItemText(IDC_HINT, L"Could not prepare the command.");
            return;
        }
        {
            CSingleLock lock(&gate_, TRUE);
            result_.Empty();
        }
        lastId_ = move.id;
        bool sent = rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0) != 0;
        if (sent) rl2_log(RL2_LOG_INFORMATION, 101, "Published motion/x/cmd");
        waitingForResult_ = sent;
        SetDlgItemText(IDC_COMMAND_ID, lastId_);
        ShowValue(IDC_RESULT, sent ? L"Waiting for result" : L"Outcome unknown");
        SetDlgItemText(IDC_HINT, sent ? L"Published. Compare the result ID with the command ID."
                                     : L"Publish failed. Check the connection.");
    }

    // Keep the user's text selection when the value has not changed.
    // 값이 같으면 사용자가 선택한 텍스트를 유지합니다.
    void ShowValue(int id, const CString& value)
    {
        CString current;
        GetDlgItemText(id, current);
        if (current != value) SetDlgItemText(id, value);
    }

    // MQTT owns the payload only during the callback. Keep the latest text, never touch the UI here.
    // 콜백에서 유효한 문자열을 복사합니다. 화면은 UI 스레드에서 갱신합니다.
    static void __cdecl Received(const char* topic, const void* data, int bytes, void* context)
    {
        MainDialog* dialog = static_cast<MainDialog*>(context);
        CSingleLock lock(&dialog->gate_, TRUE);
        if (strcmp(topic, "motion/x/position") == 0)
            dialog->hasPosition_ = true;
        else if (data && bytes > 0 && bytes <= 512 && !memchr(data, 0, bytes))
        {
            if (strcmp(topic, "motion/x/state") == 0)
                dialog->state_.SetString(static_cast<const char*>(data), bytes);
            else if (strcmp(topic, "motion/x/result") == 0)
                dialog->result_.SetString(static_cast<const char*>(data), bytes);
        }
    }

    static void __cdecl Disconnected(void* context)
    {
        MainDialog* dialog = static_cast<MainDialog*>(context);
        CSingleLock lock(&dialog->gate_, TRUE);
        dialog->state_.Empty();
        dialog->result_.Empty();
        dialog->hasPosition_ = false;
    }

    void OnRead()
    {
        CStringA state, result;
        bool hasPosition;
        {
            CSingleLock lock(&gate_, TRUE);
            state = state_;
            result = result_;
            hasPosition = hasPosition_;
        }
        state.Trim('"');
        ShowValue(IDC_STATE, CString(CA2W(state, CP_UTF8)));

        // TryRead reads the local numeric cache. / SDK에서 60초 이내에 수신한 위치를 읽습니다.
        double value;
        CString position = L"--";
        if (hasPosition && rl2_mqtt_try_read(client_, "motion/x/position", 60000, &value))
            position.Format(L"%.15g", value);
        ShowValue(IDC_POSITION, position);

        if (result.IsEmpty()) return;
        CString display(CA2W(result, CP_UTF8));
        struct Reply { char id[80]; };
        Reply reply = {};
        const rl2_json_field fields[] = { RL2_JSON_FIELD(Reply, id, RL2_JSON_STRING) };
        if (!lastId_.IsEmpty() &&
            rl2_mqtt_json_decode(RL2_JSON_OBJECT(reply, fields), result.GetString(), result.GetLength()))
        {
            bool matched = lastId_ == reply.id;
            if (matched) waitingForResult_ = false;
            display.Insert(0, matched ? L"Matched  " : L"Different ID  ");
        }
        ShowValue(IDC_RESULT, display);
    }

    void OnDisconnect()
    {
        connecting_ = subscribed_ = false;
        rl2_mqtt_disconnect(client_);
        ShowValue(IDC_STATE, L"");
        ShowValue(IDC_POSITION, L"");
        SetDlgItemText(IDC_HINT, L"Start CSharpServiceApp, then connect and subscribe.");
        UpdateButtons();
    }

    void UpdateButtons()
    {
        bool connected = rl2_mqtt_is_connected(client_) != 0;
        // Losing the connection cannot tell us whether the move ran. Never resend it.
        // 연결이 끊기면 이동 실행 여부를 알 수 없습니다. 명령을 재전송하지 않습니다.
        if (!connected && waitingForResult_)
        {
            waitingForResult_ = false;
            ShowValue(IDC_RESULT, L"Outcome unknown");
        }
        GetDlgItem(IDC_CONNECT)->EnableWindow(!connecting_ && !connected);
        GetDlgItem(IDC_DISCONNECT)->EnableWindow(connecting_ || connected);
        GetDlgItem(IDC_SUBSCRIBE)->EnableWindow(connected && !subscribed_);
        GetDlgItem(IDC_PUBLISH)->EnableWindow(connected && subscribed_);
        GetDlgItem(IDC_REQUEST)->EnableWindow(connected);
        GetDlgItem(IDC_READ)->EnableWindow(connected && subscribed_);
        ShowValue(IDC_CONNECTION, connected ? L"Connected" : connecting_ ? L"Connecting..." : L"Disconnected");
    }

    void OnTimer(UINT_PTR)
    {
        UpdateButtons();
        if (rl2_mqtt_is_connected(client_) != 0 && subscribed_ && IsDlgButtonChecked(IDC_AUTO_READ))
            OnRead();
    }

    void OnDestroy()
    {
        KillTimer(1);
        // Finish callbacks before releasing the dialog. / 창이 사라지기 전에 콜백을 종료합니다.
        if (client_) rl2_mqtt_destroy(client_);
        client_ = NULL;
        CDialogEx::OnDestroy();
    }

    DECLARE_MESSAGE_MAP()

private:
    rl2_mqtt_client* client_ = NULL;
    CCriticalSection gate_;
    CStringA state_, result_;
    CString lastId_;
    bool hasPosition_ = false;
    bool connecting_ = false;
    bool subscribed_ = false;
    bool waitingForResult_ = false;
};

BEGIN_MESSAGE_MAP(MainDialog, CDialogEx)
    ON_BN_CLICKED(IDC_CONNECT, &MainDialog::OnConnect)
    ON_BN_CLICKED(IDC_SUBSCRIBE, &MainDialog::OnSubscribe)
    ON_BN_CLICKED(IDC_PUBLISH, &MainDialog::OnPublish)
    ON_BN_CLICKED(IDC_REQUEST, &MainDialog::OnRequest)
    ON_BN_CLICKED(IDC_READ, &MainDialog::OnRead)
    ON_BN_CLICKED(IDC_DISCONNECT, &MainDialog::OnDisconnect)
    ON_WM_TIMER()
    ON_WM_DESTROY()
END_MESSAGE_MAP()

class MFCApp : public CWinApp
{
    int exitCode_ = 1;

    BOOL InitInstance() override
    {
        CWinApp::InitInstance();
        MainDialog dialog;
        m_pMainWnd = &dialog;
        INT_PTR result = dialog.DoModal();
        if (result == IDOK || result == IDCANCEL) exitCode_ = 0;
        m_pMainWnd = NULL;
        return FALSE;
    }

    // Report a normal close to Launcher. / 런처에 정상 종료 코드를 전달합니다.
    int ExitInstance() override
    {
        CWinApp::ExitInstance();
        return exitCode_;
    }
};

MFCApp app;
