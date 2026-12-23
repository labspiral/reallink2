# Beckhoff TwinCAT ADS 게이트웨이 · AdsGatewayApp

[English](GATEWAY_ADS.md) · **한국어** · [简体中文](GATEWAY_ADS.zhCN.md) · [日本語](GATEWAY_ADS.jaJP.md) · [Deutsch](GATEWAY_ADS.deDE.md) · [Tiếng Việt](GATEWAY_ADS.viVN.md) · [Español](GATEWAY_ADS.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs)

Beckhoff TwinCAT ADS → AdsGatewayApp → MQTT

[![MAIN.Speed → equipment/eq01/state/ads/speed](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

장치에서 숫자를 하나 읽어 화면에 표시해 봅니다. 게이트웨이는 장치와 MQTT 사이에서 데이터를 바꿔 전달합니다. CSV 파일 한 줄에 장치 주소와 토픽 이름을 짝지어 적습니다.

| 장치 주소 | MQTT 토픽 | 예시 |
| --- | --- | --- |
| `MAIN.Speed` | `equipment/eq01/state/ads/speed` | `12.5 mm/s` |

1. 위의 CSV 링크를 엽니다. 표의 주소를 찾고 토픽 이름이 같은지 확인하세요.
2. RealLink2 브로커에서 테스트 클라이언트를 연결하고 표에 있는 토픽을 구독합니다. 모의 장치나 시험 장치에 연결한 게이트웨이를 시작하세요.
3. `value`는 읽은 값이고 `quality`는 그 값을 믿어도 되는지 알려 줍니다. 품질이 나쁘면 측정값을 쓰지 마세요. 이 토픽에 값을 보내도 장치의 값은 바뀌지 않습니다.

## 프로젝트 설정

1. RealLink2 Launcher에서 프로젝트를 선택하고 **게이트웨이 → Beckhoff TwinCAT ADS → 매핑** 메뉴를 여세요. 매핑이 비어 있으면 **예제 매핑 넣기**를 누르세요. 주소와 토픽을 확인하고 인스턴스 폴더에 `ads.csv` 파일을 저장하세요.
2. [ads.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.json)에서 MQTT 브로커 설정과 `Interval`, `Host`, `Port`, `TargetNetId`, `TargetPort`, `SourceNetId`, `SourcePort` 항목을 확인하세요.
3. PLC 경로에 등록된 출발지 Net ID를 사용하세요. 인스턴스마다 출발지 포트를 다르게 지정하세요. PLC에서 공개한 심볼의 이름과 자료형을 맞추세요. 배열은 이름 뒤에 원소 수를 붙입니다. 일반 AMS/TCP만 지원하며 Secure ADS는 지원하지 않습니다. [Beckhoff AMS](https://infosys.beckhoff.com/content/1033/tc3_ads_intro/115847307.html) · [ADS](https://infosys.beckhoff.com/content/1033/tcplclib_tc2_system/31084171.html)

`projects/RealLink1/gateways/Ads/ads.json`

```json
{
  "ClientId": "Ads",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 48898,
  "TargetNetId": "127.0.0.1.1.1",
  "TargetPort": 851,
  "SourceNetId": "127.0.0.2.1.1",
  "SourcePort": 32000
}
```

## ads.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Ads,MAIN.Speed,Float,equipment/eq01/state/ads/speed,,,mm/s
Ads,MAIN.Ready,Bool,equipment/eq01/state/ads/ready,,,
Ads,GVL.Count,UInt32,equipment/eq01/state/ads/count,,,pcs
Ads,GVL.Temp:3,Int16,equipment/eq01/state/ads/temperature,0.1,0,C
Ads,MAIN.Lot,Ascii8,equipment/eq01/state/ads/lot,,,
```

모듈을 시작하기 전에 `equipment/eq01/state/ads/#` 필터를 구독하세요. 모의 장치에서 `MAIN.Speed` 값은 `equipment/eq01/state/ads/speed` 토픽에 12.5 mm/s로 발행됩니다. 수신한 JSON에서 다음 필드를 확인하세요.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

읽기에 실패하면 값은 null이고 quality에 원인이 표시됩니다. 연결이 끊기면 2초 간격으로 재시도합니다. quality가 Good이어도 collectedAt을 보고 최신 값인지 확인하세요.

## AdsGatewayApp

`--check`로 파일을 먼저 검사하세요. 두 번째 명령은 시험 장치에 연결합니다. 런처에 등록한 모듈은 런처에서 시작하고 중지하세요.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Ads"
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project"
```

모의 장치로 검증했습니다. 배포 전 시험용 PLC에서 주소와 자료형, 수집 주기에 따른 부하를 확인하세요.

[값이 바뀌면 바로 알리기 · RepublishInterval](GATEWAY.koKR.md#republish)

## Visual Studio에서 데모 수정하기

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다.

먼저 접속 주소를 확인하세요.

연결 없이 설정만 검사하려면 `--check`를 지정합니다.

장비에 맞게 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs)의 `EquipmentBehavior` 클래스를 수정하세요.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
