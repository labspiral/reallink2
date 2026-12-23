# OPC UA Client 게이트웨이 · OpcUaGatewayApp

[English](GATEWAY_OPCUA.md) · **한국어** · [简体中文](GATEWAY_OPCUA.zhCN.md) · [日本語](GATEWAY_OPCUA.jaJP.md) · [Deutsch](GATEWAY_OPCUA.deDE.md) · [Tiếng Việt](GATEWAY_OPCUA.viVN.md) · [Español](GATEWAY_OPCUA.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)

OPC UA → OpcUaGatewayApp → MQTT

[![i=2258 → equipment/eq01/state/serverTime](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

장치에서 숫자를 하나 읽어 화면에 표시해 봅니다. 게이트웨이는 장치와 MQTT 사이에서 데이터를 바꿔 전달합니다. CSV 파일 한 줄에 장치 주소와 토픽 이름을 짝지어 적습니다.

| 장치 주소 | MQTT 토픽 | 예시 |
| --- | --- | --- |
| `i=2258` | `equipment/eq01/state/serverTime` | `2026-12-12T01:00:00Z` |

1. 위의 CSV 링크를 엽니다. 표의 주소를 찾고 토픽 이름이 같은지 확인하세요.
2. RealLink2 브로커에서 테스트 클라이언트를 연결하고 표에 있는 토픽을 구독합니다. 모의 장치나 시험 장치에 연결한 게이트웨이를 시작하세요.
3. `value`는 읽은 값이고 `quality`는 그 값을 믿어도 되는지 알려 줍니다. 품질이 나쁘면 측정값을 쓰지 마세요. 이 토픽에 값을 보내도 장치의 값은 바뀌지 않습니다.

## 프로젝트 설정

1. RealLink2 Launcher에서 프로젝트를 선택하고 **게이트웨이 → OPC UA Client → 매핑** 메뉴를 여세요. 매핑이 비어 있으면 **예제 매핑 넣기**를 누르세요. 주소와 토픽을 확인하고 인스턴스 폴더에 `opcua.csv` 파일을 저장하세요.
2. [opcua.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.json)에서 MQTT 브로커 설정과 `OpcEndpoint`, `OpcSecurity`, `Interval` 항목을 확인하세요.
3. NodeId 또는 ExpandedNodeId의 자료형은 Auto로 설정합니다. 네임스페이스 번호가 달라지면 `nsu=urn:plant;s=Chamber.Temperature`처럼 세션 시작 시 해석할 URI를 지정하세요. 로컬 예제는 격리 시험용으로 보안을 끕니다. Launcher의 새 프로젝트는 기본적으로 서명과 암호화를 요구합니다. 인증서를 확인한 뒤 프로젝트의 `pki` 폴더에 신뢰를 설정하세요.

`--check`로 파일을 먼저 검사하세요. 두 번째 명령은 시험 장치에 연결합니다. 런처에 등록한 모듈은 런처에서 시작하고 중지하세요.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\OpcUa"
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project"
```

## MQTT 토픽

RealLink2 브로커에서 **새 클라이언트 → 연결**을 누르고 구독 필터에 `equipment/eq01/state/serverTime` 토픽을 입력한 후 **구독**을 누르세요.

`state` 바로 아래의 토픽을 한꺼번에 보려면 `equipment/eq01/state/+`를 사용합니다.

게이트웨이는 읽기 전용이므로 이 토픽에 발행해도 장치 값은 바뀌지 않습니다.

| 주소 | 구독 토픽 | 예시 또는 형식 |
| --- | --- | --- |
| i=2258 | `equipment/eq01/state/serverTime` | UTC |
| i=2257 | `equipment/eq01/state/startTime` | UTC |
| i=2261 | `equipment/eq01/state/productName` | String |
| i=2264 | `equipment/eq01/state/softwareVersion` | String |
| i=2265 | `equipment/eq01/state/buildNumber` | String |

```json
{
  "value": "2026-12-12T01:00:00Z",
  "unit": "",
  "quality": "Good",
  "sourceTime": "2026-12-12T01:00:00Z",
  "collectedAt": "2026-12-12T01:00:00.050Z"
}
```

### C#에서 수신값 읽기 · SubscribeAsync

.NET 10 콘솔 앱에 `SpiralLab.RealLink2` NuGet 패키지를 추가하세요.

예제는 `127.0.0.1:1883`에 연결합니다.

`TryRead`는 로컬 캐시를 읽습니다.

최대 10초 동안 첫 수신을 기다리고 `quality`가 `Good`이며 `value`가 null이 아닌 경우에만 사용합니다.

```csharp
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-opcua" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/serverTime";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine(value.GetDateTime().ToString("O"));
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

### OPC UA · StatusCode

없는 네임스페이스는 해당 노드에만 `BadNodeIdUnknown`, 첫 수신 전에는 `BadWaitingForInitialData`가 표시됩니다. 품질 불량·불확실 또는 미지원 배열은 null입니다. 정상 구독 중에는 Interval마다 최신값을 다시 발행합니다.

## opcua.csv

OPC UA 게이트웨이는 읽기 전용 클라이언트입니다.

Address에는 장비 주소를, NodeId에는 서버의 실제 노드를 넣으세요.

Length가 1이면 단일 값, 10이면 길이가 10인 배열 하나를 읽습니다.

비워 두면 두 형식을 모두 허용합니다.

DataType은 자료형을 검사하고 DisplayName은 항목을 표시합니다.

불일치 시 값은 null이고 품질은 BadLength 또는 BadTypeMismatch입니다.

접근 권한은 서버가 결정합니다.

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,i=2258,DateTime,equipment/eq01/state/serverTime,,,,i=2258,1,serverTime
OpcUa,i=2257,DateTime,equipment/eq01/state/startTime,,,,i=2257,1,startTime
OpcUa,i=2261,String,equipment/eq01/state/productName,,,,i=2261,1,productName
OpcUa,i=2264,String,equipment/eq01/state/softwareVersion,,,,i=2264,1,softwareVersion
OpcUa,i=2265,String,equipment/eq01/state/buildNumber,,,,i=2265,1,buildNumber
```

[opcua-nodes.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua-nodes.csv) · D, M, X, Y, L, B, F, T, TC, C, CC, S, Z, E, R

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,D100,Int16,equipment/eq01/state/LineSpeed,,,,ns=2;s=D100,10,LineSpeed
OpcUa,D110,UInt16,equipment/eq01/state/Status,,,,ns=2;s=D110,1,Status
OpcUa,M10,Bool,equipment/eq01/state/ManualMode,,,,ns=2;s=M10,1,ManualMode
OpcUa,X1A,Bool,equipment/eq01/state/Input1,,,,ns=2;s=X1A,1,Input1
```

`ns=2;s=D100` → `Int16[10]` → `equipment/eq01/state/LineSpeed`

`BadLength` / `BadTypeMismatch` → `{"value":null}`

`MaxAge`보다 오래된 원본 시각은 `BadOutOfDate`로 처리합니다. 0이면 검사를 끕니다. · [OPC UA Server](GATEWAY_OPCUASERVER.koKR.md)

[값이 바뀌면 바로 알리기 · RepublishInterval](GATEWAY.koKR.md#republish)

## Visual Studio에서 데모 수정하기

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다.

먼저 접속 주소를 확인하세요.

연결 없이 설정만 검사하려면 `--check`를 지정합니다.

장비에 맞게 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)의 `EquipmentBehavior` 클래스를 수정하세요.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
