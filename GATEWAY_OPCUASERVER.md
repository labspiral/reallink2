# OPC UA Server gateway · OpcUaServerGatewayApp

**English** · [한국어](GATEWAY_OPCUASERVER.koKR.md) · [简体中文](GATEWAY_OPCUASERVER.zhCN.md) · [日本語](GATEWAY_OPCUASERVER.jaJP.md) · [Deutsch](GATEWAY_OPCUASERVER.deDE.md) · [Tiếng Việt](GATEWAY_OPCUASERVER.viVN.md) · [Español](GATEWAY_OPCUASERVER.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

Show a temperature from MQTT in an OPC UA client. First start the server gateway. Send the JSON below to `equipment/eq01/state/temperature` with Retain off. In the OPC UA client, read `Chamber.Temperature`. It should show `25.3`.

```json
{"value":25.3,"quality":"Good"}
```

Create an **OPC UA Server** instance in Launcher.

Connect to `opc.tcp://HOST:4841/RealLink2`.

Verify the peer certificates before trusting them.

The server stores certificates under `server-pki`.

The default is SignAndEncrypt with anonymous user identity.

Use a restricted network.

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

Publish a non-retained sample. Read or subscribe to the node under **Objects → RealLink2**. Missing, invalid or expired values have bad quality. The default expiry is 30 seconds.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

Publish `[1,2,3]` without retain. Read `Line.Speed` as an array of three doubles. A different length gives `BadTypeMismatch`. The next valid array restores the value. `OpcCommand` accepts scalars only.

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

Commands are off by default. Enable `AllowCommands` with encryption and uncomment the CSV row. A write queues a non-retained QoS 0 command. Confirm completion on a separate equipment topic.

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
