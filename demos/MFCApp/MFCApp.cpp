#include <afxwin.h>
#include <afxdialogex.h>

#include "DemoClient.h"
#include "resource.h"


#include <chrono>
#include <future>

#pragma comment(linker, "/manifestdependency:\"type='win32' name='Microsoft.Windows.Common-Controls' version='6.0.0.0' processorArchitecture='*' publicKeyToken='6595b64144ccf1df' language='*'\"")

namespace
{
    constexpr UINT_PTR RefreshTimer = 1;
    constexpr size_t HistoryLimit = 1000;

    CString DecodeUtf8(const char* bytes, int length)
    {
        if (length <= 0)
            return {};
        const int count = ::MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS, bytes, length, nullptr, 0);
        if (count > 0)
        {
            CString result;
            auto* buffer = result.GetBuffer(count);
            ::MultiByteToWideChar(CP_UTF8, MB_ERR_INVALID_CHARS, bytes, length, buffer, count);
            result.ReleaseBuffer(count);
            return result;
        }

        constexpr wchar_t hex[] = L"0123456789ABCDEF";
        CString result;
        for (int i = 0; i < length; ++i)
        {
            const auto byte = static_cast<unsigned char>(bytes[i]);
            result.AppendChar(hex[byte >> 4]);
            result.AppendChar(hex[byte & 0x0F]);
            result.AppendChar(L' ');
        }
        return result;
    }

    CString DecodeUtf8(const CStringA& text)
    {
        return DecodeUtf8(text.GetString(), text.GetLength());
    }

    rl2_config CreateConfig()
    {
        rl2_config config = {};
        config.client_id = "MFCApp";
        // config.is_use_shared_memory = TRUE;
        config.is_auto_reconnect = TRUE;
        return config;
    }

    class MainDialog final : public CDialogEx
    {
    public:
        MainDialog() : CDialogEx(IDD_MFCAPP), client_(CreateConfig()) {}

    protected:
        BOOL OnInitDialog() override
        {
            CDialogEx::OnInitDialog();
            log_.SubclassDlgItem(IDC_LOG, this);
            if (payloadFont_.CreatePointFont(90, L"Consolas"))
                GetDlgItem(IDC_PAYLOAD)->SetFont(&payloadFont_);
            SetDlgItemText(IDC_PAYLOAD, L"Select a log entry to inspect its payload.");
            SetTimer(RefreshTimer, 100, nullptr);
            return TRUE;
        }

        void OnOK() override {}

        DECLARE_MESSAGE_MAP()

    private:
        afx_msg void OnConnect()
        {
            if (client_.connect())
                connectionRequested_ = true;
            else
                Append({ "Error", "", "Could not connect to the local broker." });
            RefreshConnection();
        }

        afx_msg void OnDisconnect()
        {
            connectionRequested_ = false;
            client_.DisconnectDemo();
            RefreshConnection();
        }

        afx_msg void OnWriteValue()
        {
            if (client_.WriteValue())
                Append({ "Sent", reallink2demo::value_topic, "Published the sample value." });
            else
                Append({ "Error", reallink2demo::value_topic, "Could not publish the value." });
        }

        afx_msg void OnReadValue()
        {
            CStringA value;
            if (!client_.TryReadValue(value))
                value = "No value has arrived.";
            Append({ "Read", reallink2demo::value_topic, value });
            log_.SetCurSel(0);
            OnLogSelection();
        }

        afx_msg void OnRequestWinForms()
        {
            try
            {
                // Keep the window responsive while the worker waits for a reply.
                // 응답을 기다리는 동안에도 창을 조작할 수 있도록 작업 스레드에서 실행합니다.
                pendingReply_ = std::async(std::launch::async, &DemoClient::RequestWinForms, &client_);
                Append({ "Request", DemoClient::WinFormsRequestTopic, "Waiting for a reply from WinFormsApp." });
                RefreshConnection();
            }
            catch (const std::exception& error)
            {
                Append({ "Error", DemoClient::WinFormsRequestTopic, error.what() });
            }
        }

        afx_msg void OnLogSelection()
        {
            const int selected = log_.GetCurSel();
            if (selected == LB_ERR)
            {
                SetDlgItemText(IDC_PAYLOAD, L"Select a log entry to inspect its payload.");
                return;
            }
            const auto& entry = history_[selected];
            CString detail = DecodeUtf8(entry.payload);
            detail.Replace(L"\r\n", L"\n");
            detail.Replace(L"\n", L"\r\n");
            SetDlgItemText(IDC_PAYLOAD, detail);
        }

        afx_msg void OnTimer(UINT_PTR timer)
        {
            if (timer != RefreshTimer)
            {
                CDialogEx::OnTimer(timer);
                return;
            }

            RefreshConnection();
            FinishRequest();
            size_t skipped = 0;
            auto messages = client_.Drain(skipped);
            if (messages.empty() && skipped == 0)
                return;
            log_.SetRedraw(FALSE);
            if (skipped > 0)
            {
                CStringA notice;
                notice.Format("%zu older messages skipped.", skipped);
                Append({ "Display", "", notice });
            }
            for (auto& entry : messages)
                Append(std::move(entry));
            log_.SetRedraw(TRUE);
            log_.Invalidate();
        }

        afx_msg void OnDestroy()
        {
            KillTimer(RefreshTimer);
            // Disconnect wakes a pending request before the dialog members are destroyed.
            // 연결을 끊어 대기 중인 요청을 끝낸 뒤 다이얼로그 멤버를 정리합니다.
            client_.DisconnectDemo();
            CDialogEx::OnDestroy();
        }

        void RefreshConnection()
        {
            const bool ready = client_.is_connected();

            if (ready != wasReady_)
            {
                Append({ "Connection", "", ready ? "Connected and watching a/test." : "Disconnected." });
                wasReady_ = ready;
            }
            const bool connecting = connectionRequested_ && !ready;
            SetDlgItemText(IDC_CONNECTION, ready ? L"Connected" : connecting ? L"Connecting..." : L"Disconnected");
            GetDlgItem(IDC_CONNECT)->EnableWindow(!ready && !connecting && !pendingReply_.valid());
            GetDlgItem(IDC_DISCONNECT)->EnableWindow(ready || connecting);
            GetDlgItem(IDC_WRITE_VALUE)->EnableWindow(ready);
            GetDlgItem(IDC_REQUEST_WINFORMS)->EnableWindow(ready && !pendingReply_.valid());
        }

        void FinishRequest()
        {
            if (!pendingReply_.valid() ||
                pendingReply_.wait_for(std::chrono::milliseconds(0)) != std::future_status::ready)
                return;
            try
            {
                Append(pendingReply_.get());
            }
            catch (const std::exception& error)
            {
                Append({ "Error", DemoClient::WinFormsRequestTopic, error.what() });
            }
        }

        void Append(LogEntry entry)
        {
            SYSTEMTIME now{};
            ::GetLocalTime(&now);
            CString row;
            const auto operation = DecodeUtf8(entry.operation);
            const auto description = DecodeUtf8(entry.topic.IsEmpty() ? entry.payload : entry.topic);
            row.Format(L"%02u:%02u:%02u   %s   %s", static_cast<unsigned>(now.wHour),
                static_cast<unsigned>(now.wMinute), static_cast<unsigned>(now.wSecond),
                operation.GetString(), description.GetString());
            if (log_.InsertString(0, row) < 0)
                return;
            history_.push_front(std::move(entry));
            if (history_.size() > HistoryLimit)
            {
                log_.DeleteString(static_cast<UINT>(HistoryLimit));
                history_.pop_back();
                if (log_.GetCurSel() == LB_ERR)
                    OnLogSelection();
            }
        }

        DemoClient client_;
        std::future<LogEntry> pendingReply_;
        std::deque<LogEntry> history_;
        CListBox log_;
        CFont payloadFont_;
        bool connectionRequested_ = false;
        bool wasReady_ = false;
    };

    BEGIN_MESSAGE_MAP(MainDialog, CDialogEx)
        ON_BN_CLICKED(IDC_CONNECT, &MainDialog::OnConnect)
        ON_BN_CLICKED(IDC_DISCONNECT, &MainDialog::OnDisconnect)
        ON_BN_CLICKED(IDC_WRITE_VALUE, &MainDialog::OnWriteValue)
        ON_BN_CLICKED(IDC_READ_VALUE, &MainDialog::OnReadValue)
        ON_BN_CLICKED(IDC_REQUEST_WINFORMS, &MainDialog::OnRequestWinForms)
        ON_LBN_SELCHANGE(IDC_LOG, &MainDialog::OnLogSelection)
        ON_WM_TIMER()
        ON_WM_DESTROY()
    END_MESSAGE_MAP()

    class MFCApp final : public CWinApp
    {
        int exitCode_ = 1;

        BOOL InitInstance() override
        {
            CWinApp::InitInstance();
            MainDialog dialog;
            m_pMainWnd = &dialog;
            const INT_PTR result = dialog.DoModal();
            if (result == IDOK || result == IDCANCEL)
                exitCode_ = 0;
            m_pMainWnd = nullptr;
            return FALSE;
        }

        // The last window message can contain a timer ID. Return the dialog result instead.
        // 마지막 창 메시지에는 타이머 ID가 들어갈 수 있어 대화상자 종료 결과를 명시합니다.
        int ExitInstance() override
        {
            CWinApp::ExitInstance();
            return exitCode_;
        }
    };

    MFCApp app;
}
