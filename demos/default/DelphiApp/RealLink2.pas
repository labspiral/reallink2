unit RealLink2;

interface

uses Winapi.Windows;

// Match the Release DLL to the target, independent of the Delphi IDE's bitness.
// Delphi IDE와 관계없이 빌드 대상과 비트 수가 같은 Release DLL을 사용합니다.
const
{$IFDEF WIN64}
  ClientDll = 'SpiralLab.RealLink2.CApi.dll';
{$ELSE}
  ClientDll = 'SpiralLab.RealLink2.CApi32.dll';
{$ENDIF}

type
  TModuleInfo = record
    ProjectName: PAnsiChar;
    ReservedId: Pointer;
    Reserved: Pointer;
    Description, ClientId: PAnsiChar;
  end;
  TModuleAction = function(Action: Integer; Context: Pointer): Integer; cdecl;
  TRequest = procedure(Topic: PAnsiChar; Data: Pointer; Bytes: Integer;
    Reply: PAnsiChar; Ticket, Context: Pointer); cdecl;
  THandlers = record
    Connected, Disconnected, MessageReceived: Pointer;
    Request: TRequest;
    Context, MessageWithRetain: Pointer;
  end;

  TRealLinkModuleConfig = record
    ClientId, IpAddress: PAnsiChar;
    PortNo, IsUseSharedMemory: Integer;
    SharedMemoryName: PAnsiChar;
    IsAutoReconnect: Integer;
  end;

const
  RL2_START = 1;
  RL2_STOP = 2;
  RL2_CONNECTED = 4;

function rl2_module_run_callback(Info: Pointer; Callback: TModuleAction;
  Context: Pointer; StopEvent: THandle): Integer; cdecl; external ClientDll;
function rl2_mqtt_disconnect(Client: Pointer): Integer; cdecl; external ClientDll;
function rl2_mqtt_is_connected(Client: Pointer): Integer; cdecl; external ClientDll;
function rl2_log(Level, EventId: Integer; Text: PAnsiChar): Integer; cdecl; external ClientDll;
function rl2_module_create(Config: Pointer): Pointer; cdecl; external ClientDll;
function rl2_mqtt_set_handlers(Client, Handlers: Pointer): Integer; cdecl; external ClientDll;
function rl2_mqtt_connect(Client: Pointer): Integer; cdecl; external ClientDll;
function rl2_mqtt_subscribe(Client: Pointer; Filter: PAnsiChar; Qos, NoLocal: Integer): Integer;
  cdecl; external ClientDll;
function rl2_mqtt_publish_json(Client: Pointer; Topic, Json: PAnsiChar;
  Qos, Retain: Integer): Integer; cdecl; external ClientDll;
function rl2_mqtt_try_read(Client: Pointer; Topic: PAnsiChar; MaxAgeMs: Integer;
  out Value: Double): Integer; cdecl; external ClientDll;
function rl2_mqtt_request_json(Client: Pointer; Topic, Json, Reply: PAnsiChar;
  TimeoutMs, Qos, Retain: Integer; out Bytes: Integer): PAnsiChar; cdecl; external ClientDll;
function rl2_mqtt_reply_json(Client: Pointer; Reply, Json: PAnsiChar;
  Ticket: Pointer; Qos, Retain: Integer): Integer; cdecl; external ClientDll;
procedure rl2_mqtt_destroy(Client: Pointer); cdecl; external ClientDll;

implementation

end.
