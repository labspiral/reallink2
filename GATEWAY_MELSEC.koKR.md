# MELSEC 게이트웨이 · MelsecGatewayApp

[English](GATEWAY_MELSEC.md) · **한국어** · [简体中文](GATEWAY_MELSEC.zhCN.md) · [日本語](GATEWAY_MELSEC.jaJP.md) · [Deutsch](GATEWAY_MELSEC.deDE.md) · [Tiếng Việt](GATEWAY_MELSEC.viVN.md) · [Español](GATEWAY_MELSEC.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs)

MELSEC → MelsecGatewayApp → MQTT

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

장치에서 숫자를 하나 읽어 화면에 표시해 봅니다. 게이트웨이는 장치와 MQTT 사이에서 데이터를 바꿔 전달합니다. CSV 파일 한 줄에 장치 주소와 토픽 이름을 짝지어 적습니다.

| 장치 주소 | MQTT 토픽 | 예시 |
| --- | --- | --- |
| `D100` | `equipment/eq01/state/temperature` | `25.3 °C` |

1. 위의 CSV 링크를 엽니다. 표의 주소를 찾고 토픽 이름이 같은지 확인하세요.
2. RealLink2 브로커에서 테스트 클라이언트를 연결하고 표에 있는 토픽을 구독합니다. 모의 장치나 시험 장치에 연결한 게이트웨이를 시작하세요.
3. `value`는 읽은 값이고 `quality`는 그 값을 믿어도 되는지 알려 줍니다. 품질이 나쁘면 측정값을 쓰지 마세요. 이 토픽에 값을 보내도 장치의 값은 바뀌지 않습니다.

## 프로젝트 설정

1. RealLink2 Launcher에서 프로젝트를 선택하고 **게이트웨이 → MELSEC → 매핑** 메뉴를 여세요. 매핑이 비어 있으면 **예제 매핑 넣기**를 누르세요. 주소와 토픽을 확인하고 인스턴스 폴더에 `melsec.csv` 파일을 저장하세요.
2. [melsec.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.json)에서 MQTT 브로커 설정과 `Plc`, `PlcPort`, `Interval` 항목을 확인하세요.
3. PLC의 바이너리 SLMP 3E 포트(예제 5000)를 지정하세요. D는 리틀 엔디언 Int16, UInt16, Int32, UInt32, Int64, UInt64, Float, Double을 지원하고 M은 Bit를 사용합니다. 연속 주소는 한 번에 최대 480점씩 읽습니다. `SlmpC051`과 같은 오류가 발생하면 해당 블록의 값만 null로 처리하고 다른 블록은 계속 수집합니다. 연결이 끊기면 재접속합니다.

`--check`로 파일을 먼저 검사하세요. 두 번째 명령은 시험 장치에 연결합니다. 런처에 등록한 모듈은 런처에서 시작하고 중지하세요.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Melsec"
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project"
```

## MQTT 토픽

RealLink2 브로커에서 **새 클라이언트 → 연결**을 누르고 구독 필터에 `equipment/eq01/state/temperature` 토픽을 입력한 후 **구독**을 누르세요.

`state` 바로 아래의 토픽을 한꺼번에 보려면 `equipment/eq01/state/+`를 사용합니다.

게이트웨이는 읽기 전용이므로 이 토픽에 발행해도 장치 값은 바뀌지 않습니다.

| 주소 | 구독 토픽 | 예시 또는 형식 |
| --- | --- | --- |
| D100 | `equipment/eq01/state/temperature` | 25.3 °C |
| D101 | `equipment/eq01/state/count` | 42 pcs |
| D102–D103 | `equipment/eq01/state/totalCount` | 65540 pcs |
| D104–D105 | `equipment/eq01/state/axisPosition` | 1.5 mm |
| M100 | `equipment/eq01/state/ready` | true |
| M101 | `equipment/eq01/state/busy` | false |

```json
{
  "value": 25.3,
  "unit": "°C",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-melsec" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/temperature";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} °C");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## melsec.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
Melsec,D101,UInt16,equipment/eq01/state/count,1,0,pcs
Melsec,D102,UInt32,equipment/eq01/state/totalCount,,,pcs
Melsec,D104,Float,equipment/eq01/state/axisPosition,,,mm
Melsec,M100,Bit,equipment/eq01/state/ready,,,
Melsec,M101,Bit,equipment/eq01/state/busy,,,
```

### ASCII · D150

```csv
Melsec,D150,Ascii8,equipment/eq01/state/partId,,,
```

ASCII → `"PART-1"` · 0xFF → BadEncoding / null

### X · Y · B · W (HEX) · D · SD · R · TN · CN

콜론 뒤에는 값 개수를 씁니다. 배율과 오프셋은 원소별로 적용합니다. 점 뒤에는 워드의 비트 번호를 씁니다.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,X1A:8,Bit,equipment/eq01/state/inputs,,,
Melsec,D100.3,Bit,equipment/eq01/state/flag,,,
Melsec,W20:4,Int16,equipment/eq01/state/positions,0.01,0,mm
Melsec,TN1,UInt16,equipment/eq01/state/timer,,,
```

[값이 바뀌면 바로 알리기 · RepublishInterval](GATEWAY.koKR.md#republish)

## Visual Studio에서 데모 수정하기

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다.

먼저 접속 주소를 확인하세요.

연결 없이 설정만 검사하려면 `--check`를 지정합니다.

장비에 맞게 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs)의 `EquipmentBehavior` 클래스를 수정하세요.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
