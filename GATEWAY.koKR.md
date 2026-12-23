# RealLink2 · 게이트웨이

[English](GATEWAY.md) · **한국어** · [简体中文](GATEWAY.zhCN.md) · [日本語](GATEWAY.jaJP.md) · [Deutsch](GATEWAY.deDE.md) · [Tiếng Việt](GATEWAY.viVN.md) · [Español](GATEWAY.esES.md)

[README](README.koKR.md) · [Launcher](LAUNCHER.koKR.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

기본 게이트웨이를 사용하거나 직접 확장해 PLC와 공장 호스트를 연결합니다.

## 공장 호스트에 무엇을 보고하나요?

장비 상태값과 이벤트, 알람을 보고할 때는 [SECS/GEM](GATEWAY_SECSGEM.koKR.md)을 선택하세요. 호스트에서 캐리어 슬롯을 확인하고 작업 순서를 정한 뒤 웨이퍼별 복귀까지 추적하려면 [GEM300](GATEWAY_GEM300.koKR.md)을 사용하세요.

내장 게이트웨이 · [`GATEWAY_GEM300.koKR.md`](GATEWAY_GEM300.koKR.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## PLC에서 온도 한 건 읽기

1. 브로커를 시작하세요. 런처에서 **게이트웨이 → 게이트웨이 추가**를 열고 MELSEC과 **기본 제공**을 선택합니다. ID에 `PLC01`을 입력하고 시험용 PLC 주소를 지정하세요.
2. CSV에서 장치 주소 `D100`을 `equipment/eq01/state/temperature` 토픽과 연결합니다. 배율이 `0.1`이면 원시값 `253`은 `25.3 °C`입니다.
3. 브로커의 테스트 클라이언트에서 이 토픽을 구독한 뒤 `PLC01`을 시작하세요. `value`에서 온도를 읽고 `quality`로 값을 사용해도 되는지 확인하세요.

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

모듈 ID마다 접속 설정과 토픽 매핑을 따로 보관합니다. 저장한 뒤 변경한 모듈만 재시작하세요.

## 장치에 맞는 연결 방식 고르기

| 게이트웨이 | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.koKR.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.koKR.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.koKR.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.koKR.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.koKR.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.koKR.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.koKR.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.koKR.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.koKR.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## 값이 바뀌면 바로 알리기

MELSEC, Modbus TCP, ADS, S7, FINS, OPC UA 클라이언트에서 `Interval`을 `00:00:00.100`, `RepublishInterval`을 `00:00:05`로 설정하세요. 100ms마다 값을 읽고 값이나 품질이 바뀐 경우 그때 발행합니다. 같으면 5초가 지난 뒤 다시 알립니다. 0이면 매번 발행합니다. 재발행 간격은 읽기 간격 이상, 하루 이하로 정하고 수신 측의 값 만료 시간보다 짧게 설정하세요.

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## 내 장비에 맞게 확장하기

데모 솔루션과 별도로 게이트웨이 프로젝트를 열면 NuGet이 클라이언트 패키지도 함께 설치합니다. 예제의 `EquipmentBehavior.CreatePayload`에서 보낼 값을 바꾼 뒤 EXE로 게시하고 런처에서 **사용자 EXE**를 선택하세요.

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
