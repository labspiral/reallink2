#ifndef Unit1H
#define Unit1H

#include <System.Classes.hpp>
#include <Vcl.Controls.hpp>
#include <Vcl.StdCtrls.hpp>
#include <Vcl.Forms.hpp>
#include <Vcl.ExtCtrls.hpp>
#include "RealLinkApi.h"

class TForm1 : public TForm
{
__published:
    TLabel *lblTitle;
    TLabel *lblConnection;
    TButton *btnConnect;
    TButton *btnSubscribe;
    TButton *btnDisconnect;
    TButton *btnRequest;
    TGroupBox *commandPanel;
    TLabel *lblCommand;
    TLabel *lblMoveTo;
    TEdit *editTarget;
    TButton *btnPublish;
    TLabel *lblCommandId;
    TEdit *editCommandId;
    TGroupBox *valuesPanel;
    TCheckBox *autoRead;
    TButton *btnRead;
    TLabel *lblState;
    TEdit *editState;
    TLabel *lblPosition;
    TEdit *editPosition;
    TLabel *lblResult;
    TMemo *memoResult;
    TLabel *lblHint;
    TTimer *displayTimer;
    void __fastcall btnConnectClick(TObject *Sender);
    void __fastcall btnSubscribeClick(TObject *Sender);
    void __fastcall btnRequestClick(TObject *Sender);
    void __fastcall btnDisconnectClick(TObject *Sender);
    void __fastcall btnPublishClick(TObject *Sender);
    void __fastcall btnReadClick(TObject *Sender);
    void __fastcall displayTimerTimer(TObject *Sender);

private:
    struct Latest
    {
        char state[64];
        char result[512];
        bool hasPosition;
    };

    HMODULE dll;
    rl2_mqtt_client *client;
    bool connecting;
    bool subscribed;
    bool waitingForResult;
    CRITICAL_SECTION gate;
    Latest latest;
    static void __cdecl Received(const char *topic, const void *data, int bytes, void *context);
    static void __cdecl Reply(const char*, const void*, int, const char*, void*, void*);
    static void __cdecl Disconnected(void *context);
    void UpdateButtons();

public:
    __fastcall TForm1(TComponent *Owner);
    __fastcall ~TForm1();
};

extern PACKAGE TForm1 *Form1;
#endif
