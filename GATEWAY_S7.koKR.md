# Siemens S7 게이트웨이 · S7GatewayApp

[English](GATEWAY_S7.md) · **한국어** · [简体中文](GATEWAY_S7.zhCN.md) · [日本語](GATEWAY_S7.jaJP.md) · [Deutsch](GATEWAY_S7.deDE.md) · [Tiếng Việt](GATEWAY_S7.viVN.md) · [Español](GATEWAY_S7.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

장치에서 숫자를 하나 읽어 화면에 표시해 봅니다. 게이트웨이는 장치와 MQTT 사이에서 데이터를 바꿔 전달합니다. CSV 파일 한 줄에 장치 주소와 토픽 이름을 짝지어 적습니다.

| 장치 주소 | MQTT 토픽 | 예시 |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. 위의 CSV 링크를 엽니다. 표의 주소를 찾고 토픽 이름이 같은지 확인하세요.
2. RealLink2 브로커에서 테스트 클라이언트를 연결하고 표에 있는 토픽을 구독합니다. 모의 장치나 시험 장치에 연결한 게이트웨이를 시작하세요.
3. `value`는 읽은 값이고 `quality`는 그 값을 믿어도 되는지 알려 줍니다. 품질이 나쁘면 측정값을 쓰지 마세요. 이 토픽에 값을 보내도 장치의 값은 바뀌지 않습니다.

## 프로젝트 설정

1. RealLink2 Launcher에서 프로젝트를 선택하고 **게이트웨이 → Siemens S7 → 매핑** 메뉴를 여세요. 매핑이 비어 있으면 **예제 매핑 넣기**를 누르세요. 주소와 토픽을 확인하고 인스턴스 폴더에 `s7.csv` 파일을 저장하세요.
2. [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json)에서 MQTT 브로커 설정과 `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType` 항목을 확인하세요.
3. 접근이 허용된 비최적화 DB를 절대 주소로 읽습니다. 1은 PG, 2는 OP, 3은 S7 기본 연결입니다. DB, I, Q, M의 오프셋은 바이트 단위입니다. 비트는 0~7이며 한 번에 최대 200바이트를 읽습니다. PLC 담당자와 CPU 접근 권한, 랙, 슬롯을 확인하세요. [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

`projects/RealLink1/gateways/S7/s7.json`

```json
{
  "ClientId": "S7",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 102,
  "Rack": 0,
  "Slot": 1,
  "ConnectionType": 1
}
```

## s7.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
S7,DB1.DBW0,Int16,equipment/eq01/state/s7/temperature,0.1,0,C
S7,DB1.DBD2,Float,equipment/eq01/state/s7/speed,,,mm/s
S7,DB1.DBX6.1,Bit,equipment/eq01/state/s7/ready,,,
S7,DB1.DBW8:3,UInt16,equipment/eq01/state/s7/counts,,,pcs
S7,M10.3,Bit,equipment/eq01/state/s7/active,,,
S7,IB0,Byte,equipment/eq01/state/s7/input,,,
S7,QW2,UInt16,equipment/eq01/state/s7/output,,,
```

모듈을 시작하기 전에 `equipment/eq01/state/s7/#` 필터를 구독하세요. 모의 장치에서 `DB1.DBD2` 값은 `equipment/eq01/state/s7/speed` 토픽에 12.5 mm/s로 발행됩니다. 수신한 JSON에서 다음 필드를 확인하세요.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

읽기에 실패하면 값은 null이고 quality에 원인이 표시됩니다. 연결이 끊기면 2초 간격으로 재시도합니다. quality가 Good이어도 collectedAt을 보고 최신 값인지 확인하세요.

## S7GatewayApp

`--check`로 파일을 먼저 검사하세요. 두 번째 명령은 시험 장치에 연결합니다. 런처에 등록한 모듈은 런처에서 시작하고 중지하세요.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

모의 장치로 검증했습니다. 배포 전 시험용 PLC에서 주소와 자료형, 수집 주기에 따른 부하를 확인하세요.

64비트 `Int64`, `UInt64`, `Double`에는 바이트 주소를 사용합니다. 아래 예는 8번 바이트부터 8바이트를 큰 자리부터 읽습니다.

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[값이 바뀌면 바로 알리기 · RepublishInterval](GATEWAY.koKR.md#republish)

## Visual Studio에서 데모 수정하기

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다.

먼저 접속 주소를 확인하세요.

연결 없이 설정만 검사하려면 `--check`를 지정합니다.

장비에 맞게 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)의 `EquipmentBehavior` 클래스를 수정하세요.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
