program DelphiApp;

{$APPTYPE CONSOLE}

uses
  Winapi.Windows, System.SysUtils, RealLink2 in 'RealLink2.pas';

const
  SpeedTopic: PAnsiChar = 'equipment/demo/DelphiApp/speed';

procedure OnRequest(Topic: PAnsiChar; Data: Pointer; Bytes: Integer;
  Reply: PAnsiChar; Ticket, Context: Pointer); cdecl;
begin
  if lstrcmpA(Topic, 'DelphiApp/request') = 0 then
    rl2_mqtt_reply_json(Context, Reply, '{"from":"DelphiApp","online":true}', Ticket, 1, 0);
end;

function StartSample(Client: Pointer): Integer;
var
  Speed: Double;
  Deadline: UInt64;
  Reply: PAnsiChar;
  Bytes: Integer;
  Text: UTF8String;
begin
  Result := 0;
  if rl2_mqtt_connect(Client) = 0 then Exit;
  Deadline := GetTickCount64 + 5000;
  while rl2_mqtt_is_connected(Client) = 0 do
  begin
    if GetTickCount64 >= Deadline then Exit;
    Sleep(10);
  end;

  // Receive our own speed publication through the broker.
  // 자신이 발행한 컨베이어 속도도 브로커를 통해 수신합니다.
  if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
  if rl2_mqtt_subscribe(Client, 'DelphiApp/request', 1, 0) = 0 then Exit;
  if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
  Deadline := GetTickCount64 + 5000;
  while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
  begin
    if GetTickCount64 >= Deadline then Exit;
    Sleep(10);
  end;
  Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
  rl2_log(2, 101, 'Conveyor speed received');

  // The service query is optional and waits up to 300 ms.
  // 서비스 조회는 최대 300 ms 기다리며 응답이 없어도 감시를 계속합니다.
  Reply := rl2_mqtt_request_json(Client, 'serviceApp/request', '{"operation":"GetStatus"}',
    nil, 300, 1, 0, Bytes);
  if Reply <> nil then
  begin
    SetString(Text, Reply, Bytes);
    Writeln(Text);
  end;
  Result := 1;
end;

function OnModule(Action: Integer; Context: Pointer): Integer; cdecl;
begin
  try
    case Action of
      RL2_START: Result := StartSample(Context);
      RL2_STOP: Result := rl2_mqtt_disconnect(Context);
      RL2_CONNECTED: Result := rl2_mqtt_is_connected(Context);
    else
      Result := 1;
    end;
  except
    Result := 0;
  end;
end;

var
  Config: TRealLinkModuleConfig;
  Info: TModuleInfo;
  Handlers: THandlers;
  Client: Pointer;
begin
  Config.ClientId := 'DelphiApp';
  Config.IpAddress := '127.0.0.1';
  Config.PortNo := 1883;
  Config.SharedMemoryName := 'reallink2';
  Config.IsAutoReconnect := 1;
  Info.ProjectName := 'default';
  Info.ClientId := Config.ClientId;
  Info.Description := 'Monitor conveyor speed in mm/s.';
  Client := rl2_module_create(@Config);
  if Client = nil then Halt(1);
  try
    Handlers.Request := OnRequest;
    Handlers.Context := Client;
    if (rl2_mqtt_set_handlers(Client, @Handlers) = 0) or
       (rl2_module_run_callback(@Info, OnModule, Client, 0) = 0) then
      ExitCode := 1;
  finally
    rl2_mqtt_destroy(Client);
  end;
end.
