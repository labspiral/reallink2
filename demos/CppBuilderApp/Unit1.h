//---------------------------------------------------------------------------

#ifndef Unit1H
#define Unit1H
//---------------------------------------------------------------------------
#include <System.Classes.hpp>
#include <Vcl.Controls.hpp>
#include <Vcl.StdCtrls.hpp>
#include <Vcl.Forms.hpp>
#include <Vcl.ExtCtrls.hpp>
#include <deque>
#include <future>
#include <mutex>
#include "..\..\SpiralLab.RealLink2.CApi\include\reallink2_c.h"
#include "../Shared/LatestTopicValue.h"
//---------------------------------------------------------------------------

class TForm1 : public TForm
{
__published:	// IDE-managed Components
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
public:
	rl2_mqtt_client* pRealLink = nullptr;
	void QueueMessage(const UnicodeString& text);
	void OnPublish(const char* topic, const void* payload, int length);

private:	// User declarations

	HMODULE _hDLL;
	TTimer* refreshTimer;
	bool connectionRequested = false;
	std::mutex messageMutex;
	std::deque<UnicodeString> messages;
	std::future<UnicodeString> pendingReply;
	reallink2demo::latest_topic_value latestValue;
	void __fastcall Refresh(TObject* Sender);


public:		// User declarations
	__fastcall TForm1(TComponent* Owner);
	__fastcall ~TForm1(void);
};
//---------------------------------------------------------------------------
extern PACKAGE TForm1 *Form1;
//---------------------------------------------------------------------------
#endif
