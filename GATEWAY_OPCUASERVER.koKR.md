# OPC UA Server 게이트웨이 · OpcUaServerGatewayApp

[English](GATEWAY_OPCUASERVER.md) · **한국어** · [简体中文](GATEWAY_OPCUASERVER.zhCN.md) · [日本語](GATEWAY_OPCUASERVER.jaJP.md) · [Deutsch](GATEWAY_OPCUASERVER.deDE.md) · [Tiếng Việt](GATEWAY_OPCUASERVER.viVN.md) · [Español](GATEWAY_OPCUASERVER.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.koKR.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

MQTT로 받은 온도를 OPC UA 화면에 띄워 봅니다. 서버 게이트웨이를 시작합니다. 보존을 끄고 아래 JSON을 `equipment/eq01/state/temperature`로 보냅니다. OPC UA 클라이언트에서 `Chamber.Temperature`를 읽으면 `25.3`이 보입니다.

```json
{"value":25.3,"quality":"Good"}
```

런처에서 **OPC UA Server** 인스턴스를 추가하고 `opc.tcp://HOST:4841/RealLink2`에 접속하세요.

상대 인증서를 확인한 뒤 신뢰 목록에 등록합니다.

서버 인증서 저장소는 `server-pki`입니다.

기본 보안 모드는 SignAndEncrypt이고 사용자 인증은 익명입니다.

접근이 제한된 망에서 사용하세요.

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

Retain을 끄고 값을 발행하세요. **Objects → RealLink2** 아래 노드를 읽거나 구독합니다. 미수신, 형식 오류, 만료는 품질 오류로 구분합니다. 기본 유효 시간은 30초입니다.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

보존 없이 `[1,2,3]`을 발행하세요. `Line.Speed`에서 실수 세 개를 배열로 읽습니다. 길이가 다르면 `BadTypeMismatch`가 표시되고 정상 배열이 오면 복구됩니다. `OpcCommand`에는 값 하나만 씁니다.

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

명령 쓰기는 기본적으로 꺼져 있습니다.

암호화를 켠 상태에서 `AllowCommands`를 활성화하고 CSV 행의 주석을 해제하세요.

쓰기 요청은 QoS 0, Retain 해제로 전송 대기열에 들어갑니다.

실제 처리 완료는 장비의 별도 결과 토픽으로 확인하세요.

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
