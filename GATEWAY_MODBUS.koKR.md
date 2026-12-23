# Modbus TCP 게이트웨이 · ModbusGatewayApp

[English](GATEWAY_MODBUS.md) · **한국어** · [简体中文](GATEWAY_MODBUS.zhCN.md) · [日本語](GATEWAY_MODBUS.jaJP.md) · [Deutsch](GATEWAY_MODBUS.deDE.md) · [Tiếng Việt](GATEWAY_MODBUS.viVN.md) · [Español](GATEWAY_MODBUS.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)

Modbus TCP → ModbusGatewayApp → MQTT

[![HR0 × 0.01 → equipment/eq01/state/pressure](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

장치에서 숫자를 하나 읽어 화면에 표시해 봅니다. 게이트웨이는 장치와 MQTT 사이에서 데이터를 바꿔 전달합니다. CSV 파일 한 줄에 장치 주소와 토픽 이름을 짝지어 적습니다.

| 장치 주소 | MQTT 토픽 | 예시 |
| --- | --- | --- |
| `HR0` | `equipment/eq01/state/pressure` | `1.25 bar` |

1. 위의 CSV 링크를 엽니다. 표의 주소를 찾고 토픽 이름이 같은지 확인하세요.
2. RealLink2 브로커에서 테스트 클라이언트를 연결하고 표에 있는 토픽을 구독합니다. 모의 장치나 시험 장치에 연결한 게이트웨이를 시작하세요.
3. `value`는 읽은 값이고 `quality`는 그 값을 믿어도 되는지 알려 줍니다. 품질이 나쁘면 측정값을 쓰지 마세요. 이 토픽에 값을 보내도 장치의 값은 바뀌지 않습니다.

## 프로젝트 설정

1. RealLink2 Launcher에서 프로젝트를 선택하고 **게이트웨이 → Modbus TCP → 매핑** 메뉴를 여세요. 매핑이 비어 있으면 **예제 매핑 넣기**를 누르세요. 주소와 토픽을 확인하고 인스턴스 폴더에 `modbus.csv` 파일을 저장하세요.
2. [modbus.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.json)에서 MQTT 브로커 설정과 `Modbus`, `ModbusPort`, `UnitId`, `Interval` 항목을 확인하세요.
3. 주소는 0부터 시작합니다. 기본 포트는 502, UnitId는 1입니다. C와 DI는 FC01·FC02로 최대 2,000비트, HR과 IR은 FC03·FC04로 최대 125워드를 읽습니다. HR16과 HR16.0은 한 번에 읽으며 0번은 최하위 비트입니다. HR16.15는 `equipment/eq01/alarm/vacuum` 토픽을 별도로 구독하세요.

`--check`로 파일을 먼저 검사하세요. 두 번째 명령은 시험 장치에 연결합니다. 런처에 등록한 모듈은 런처에서 시작하고 중지하세요.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Modbus"
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project"
```

## MQTT 토픽

RealLink2 브로커에서 **새 클라이언트 → 연결**을 누르고 구독 필터에 `equipment/eq01/state/pressure` 토픽을 입력한 후 **구독**을 누르세요.

`state` 바로 아래의 토픽을 한꺼번에 보려면 `equipment/eq01/state/+`를 사용합니다.

게이트웨이는 읽기 전용이므로 이 토픽에 발행해도 장치 값은 바뀌지 않습니다.

| 주소 | 구독 토픽 | 예시 또는 형식 |
| --- | --- | --- |
| HR0 | `equipment/eq01/state/pressure` | 1.25 bar |
| HR12–HR15 | `equipment/eq01/state/lotId` | LOT-1001 |
| HR16 | `equipment/eq01/state/statusWord` | 1 |
| HR16.0 | `equipment/eq01/state/doorClosed` | true |
| HR16.15 | `equipment/eq01/alarm/vacuum` | false |
| IR20–IR21 | `equipment/eq01/state/flow` | 1.5 L/min |
| C0 | `equipment/eq01/state/running` | true |
| DI1 | `equipment/eq01/state/contact` | false |

```json
{
  "value": 1.25,
  "unit": "bar",
  "quality": "Good",
  "sourceTime": null,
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-modbus" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/pressure";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} bar");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## Modbus TCP · FC01–04

아래 바이트 순서는 4워드 값에도 적용됩니다.

16비트 정수는 ByteSwap만 지원합니다.

ASCII 길이는 문자 수이며 끝의 공백과 NUL은 제거합니다.

64비트 정수의 정밀도를 유지하려면 Scale과 Offset을 비우고 정수를 보존하는 JSON 파서를 사용하세요.

`ModbusException2` 등 예외는 해당 블록에만 표시합니다.

| 16비트 | 32비트 | 64비트 | ASCII |
| --- | --- | --- | --- |
| Int16, UInt16 | Int32, UInt32, Float | Int64, UInt64, Double | Ascii4, Ascii8, Ascii16, Ascii32 |

| Float | FloatSwap | FloatByteSwap | FloatReverse |
| --- | --- | --- | --- |
| ABCD | CDAB | BADC | DCBA |

[참고 자료 · Modbus](https://www.modbus.org/docs/Modbus_Application_Protocol_V1_1b3.pdf)

## modbus.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR0,UInt16,equipment/eq01/state/pressure,0.01,0,bar
Modbus,HR1,Int16,equipment/eq01/state/offset,0.1,-1,mm
Modbus,HR2,UInt32,equipment/eq01/state/goodCount,,,pcs
Modbus,HR4,UInt64,equipment/eq01/state/lifetime,,,cycles
Modbus,HR8,Double,equipment/eq01/state/power,,,kW
Modbus,HR12,Ascii8,equipment/eq01/state/lotId,,,
Modbus,HR16,UInt16,equipment/eq01/state/statusWord,,,
Modbus,HR16.0,Bit,equipment/eq01/state/doorClosed,,,
Modbus,HR16.15,Bit,equipment/eq01/alarm/vacuum,,,
Modbus,HR17,UInt16ByteSwap,equipment/eq01/state/station,,,
Modbus,IR20,FloatSwap,equipment/eq01/state/flow,,,L/min
Modbus,IR22,Int32,equipment/eq01/state/encoder,,,pulse
Modbus,IR24,UInt16,equipment/eq01/state/humidity,0.1,0,%
Modbus,IR24.1,Bit,equipment/eq01/state/inputFlag,,,
Modbus,C0,Bit,equipment/eq01/state/running,,,
Modbus,C1,Bit,equipment/eq01/state/paused,,,
Modbus,DI1,Bit,equipment/eq01/state/contact,,,
Modbus,DI2,Bit,equipment/eq01/state/carrierPresent,,,
```

### ASCII · HR400

```csv
Modbus,HR400,Ascii4,equipment/eq01/state/partId,,,
```

0xFF → BadEncoding / null

### C · DI · HR · IR

콜론 뒤에는 값 개수를 씁니다. 배율과 오프셋은 원소별로 적용합니다. 점 뒤에는 워드의 비트 번호를 씁니다.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR600:2,FloatSwap,equipment/eq01/state/flows,,,L/min
Modbus,C16:8,Bit,equipment/eq01/state/outputs,,,
Modbus,IR100:4,UInt16,equipment/eq01/state/levels,0.1,0,mm
```

[값이 바뀌면 바로 알리기 · RepublishInterval](GATEWAY.koKR.md#republish)

## Visual Studio에서 데모 수정하기

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다.

먼저 접속 주소를 확인하세요.

연결 없이 설정만 검사하려면 `--check`를 지정합니다.

장비에 맞게 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)의 `EquipmentBehavior` 클래스를 수정하세요.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
