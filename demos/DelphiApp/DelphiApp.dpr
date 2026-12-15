program DelphiApp;

{$APPTYPE CONSOLE}

uses
  Winapi.Windows, System.SysUtils, RealLink2 in 'RealLink2.pas';

type
  PInbox = ^TInbox;
  TInbox = record
    Connected, Received: THandle;
    Topic: PAnsiChar;
    Sample: array[0..63] of AnsiChar;
    Count: Integer;
  end;

var
  StopEvent: THandle;
  Client: Pointer;
  Inbox: TInbox;
  Once, Verified: Boolean;

function CancelConsole(Reason: DWORD): BOOL; stdcall;
begin
  Result := (Reason = CTRL_C_EVENT) or (Reason = CTRL_BREAK_EVENT);
  if Result then SetEvent(StopEvent);
end;

procedure OnConnected(Context: Pointer); cdecl;
begin
  SetEvent(PInbox(Context)^.Connected);
end;

procedure OnMessage(Topic: PAnsiChar; Data: Pointer; Bytes: Integer; Context: Pointer); cdecl;
var
  Inbox: PInbox;
begin
  Inbox := PInbox(Context);
  if (lstrcmpA(Topic, Inbox^.Topic) <> 0) or (Bytes <= 0) or
     (Bytes > SizeOf(Inbox^.Sample)) or (Inbox^.Count <> 0) then
    Exit;
  // Copy the first matching sample on the MQTT thread. Read it on the main thread.
  // MQTT 스레드에서 첫 샘플을 복사한 뒤 메인 스레드에서 읽습니다.
  Move(Data^, Inbox^.Sample[0], Bytes);
  Inbox^.Count := Bytes;
  SetEvent(Inbox^.Received);
end;

// Clear the inbox on every start so reset cannot reuse a previous sample.
// 시작할 때마다 수신 상태를 지워 리셋 전에 받은 값을 다시 읽지 않습니다.
procedure StartSample;
var
  Speed, Sample: UTF8String;
begin
  Speed := '12.5';
  ResetEvent(Inbox.Connected);
  ResetEvent(Inbox.Received);
  Inbox.Count := 0;
  if rl2_mqtt_connect(Client) = 0 then
    raise Exception.Create('Connect failed');
  if WaitForSingleObject(Inbox.Connected, 5000) <> WAIT_OBJECT_0 then
    raise Exception.Create('Connect timed out');
  rl2_log(2, 101, 'Delphi client connected');

  // Allow local delivery and wait for the broker to send the sample back.
  // 자신의 발행 메시지도 구독하고 브로커가 돌려줄 때까지 기다립니다.
  if rl2_mqtt_subscribe(Client, 'equipment/demo/+/speed', 1, 0) = 0 then
    raise Exception.Create('Subscribe failed');
  if rl2_mqtt_publish(Client, Inbox.Topic, PAnsiChar(Speed), Length(Speed), 1, 0) = 0 then
    raise Exception.Create('Publish failed');
  if WaitForSingleObject(Inbox.Received, 5000) <> WAIT_OBJECT_0 then
    raise Exception.Create('Receive timed out');
  SetString(Sample, PAnsiChar(@Inbox.Sample[0]), Inbox.Count);
  if Sample <> Speed then
    raise Exception.Create('Unexpected speed');
  rl2_log(2, 102, 'Verified speed sample');
  Writeln(Inbox.Topic, ' = ', Sample, ' mm/s');
end;

// All exceptions must be handled before returning to the native DLL.
// 시작 오류는 여기서 처리하고 DLL에 실패를 반환합니다.
function ModuleAction(Action: Integer; Context: Pointer): Integer; cdecl;
begin
  Result := 1;
  try
    case Action of
      RL2_START:
        begin
          Verified := False;
          StartSample;
          Verified := True;
        end;
      RL2_STOP: Result := rl2_mqtt_disconnect(Client);
      RL2_CONNECTED: Result := rl2_mqtt_is_connected(Client);
    end;
  except
    on E: Exception do
    begin
      Writeln(ErrOutput, E.Message);
      Result := 0;
    end;
  end;
  if Once and (Action = RL2_START) then SetEvent(StopEvent);
end;

procedure Run(Port: Integer);
var
  Info: TModuleInfo;
  Id, Topic: UTF8String;
  Config: TRealLinkModuleConfig;
begin
  Id := 'DelphiApp';
  Topic := 'equipment/demo/' + Id + '/speed';
  StopEvent := CreateEvent(nil, True, False, nil);
  FillChar(Inbox, SizeOf(Inbox), 0);
  Inbox.Topic := PAnsiChar(Topic);
  Inbox.Connected := CreateEvent(nil, True, False, nil);
  Inbox.Received := CreateEvent(nil, True, False, nil);
  Client := nil;
  try
    if (StopEvent = 0) or (Inbox.Connected = 0) or (Inbox.Received = 0) then
      raise Exception.Create('Cannot create events');
    Config := Default(TRealLinkModuleConfig);
    Config.ClientId := PAnsiChar(Id);
    Config.PortNo := Port;
    Config.IsAutoReconnect := 1;
    // Config.IsUseSharedMemory := 1;
    Client := rl2_module_create(@Config);
    if Client = nil then
      raise Exception.Create('Cannot create client');
    if rl2_mqtt_set_callbacks(Client, OnConnected, OnMessage, @Inbox) = 0 then
      raise Exception.Create('Cannot register callbacks');
    Info := Default(TModuleInfo);
    Info.ProjectName := 'default';
    Info.Description := 'Read a speed sample';
    Info.ClientId := Config.ClientId;
    SetConsoleCtrlHandler(@CancelConsole, True);
    try
      if rl2_module_run_callback(@Info, ModuleAction, nil, StopEvent) = 0 then
        raise Exception.Create('Module host failed');
      if Once and not Verified then ExitCode := 1;
    finally
      SetConsoleCtrlHandler(@CancelConsole, False);
    end;
  finally
    rl2_mqtt_destroy(Client);
    if StopEvent <> 0 then CloseHandle(StopEvent);
    if Inbox.Received <> 0 then CloseHandle(Inbox.Received);
    if Inbox.Connected <> 0 then CloseHandle(Inbox.Connected);
  end;
end;

procedure Main;
var
  Port, I: Integer;
begin
  Port := 1883;
  for I := 1 to ParamCount do
    if ParamStr(I) = '--once' then Once := True
    else Port := StrToIntDef(ParamStr(I), 0);
  if (Port < 1) or (Port > 65535) then
  begin
    Writeln(ErrOutput, 'Usage: DelphiApp [port 1-65535] [--once]');
    Halt(2);
  end;
  try
    Run(Port);
  except
    on E: Exception do
    begin
      Writeln(ErrOutput, '127.0.0.1:', Port, ' - ', E.Message);
      ExitCode := 1;
    end;
  end;
end;

begin
  Main;
end.
