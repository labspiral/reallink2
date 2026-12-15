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
    TButton *btnConnect;
    TButton *btnDisconnect;
    TButton *btnPublish;
    TButton *btnReadValue;
    TButton *btnPublishResponse;
    TMemo *Memo1;
    void __fastcall btnConnectClick(TObject *Sender);
    void __fastcall btnDisconnectClick(TObject *Sender);
    void __fastcall btnPublishClick(TObject *Sender);
    void __fastcall btnReadValueClick(TObject *Sender);
    void __fastcall btnPublishResponseClick(TObject *Sender);

private:
    HMODULE dll;
    TTimer *timer;
    TThread *request;
    bool connectionRequested;
    CRITICAL_SECTION gate;
    TStringList *messages;
    TStringList *pending;
    UnicodeString latest;
    bool hasValue;
    void __fastcall RefreshMessages(TObject *Sender);

public:
    __fastcall TForm1(TComponent *Owner);
    __fastcall ~TForm1();
    rl2_mqtt_client *client;
    void QueueMessage(const UnicodeString &text);
    void Receive(const char *topic, const void *payload, int length);
};

extern PACKAGE TForm1 *Form1;
#endif
