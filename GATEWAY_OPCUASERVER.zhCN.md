# OPC UA Server 网关 · OpcUaServerGatewayApp

[English](GATEWAY_OPCUASERVER.md) · [한국어](GATEWAY_OPCUASERVER.koKR.md) · **简体中文** · [日本語](GATEWAY_OPCUASERVER.jaJP.md) · [Deutsch](GATEWAY_OPCUASERVER.deDE.md) · [Tiếng Việt](GATEWAY_OPCUASERVER.viVN.md) · [Español](GATEWAY_OPCUASERVER.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.zhCN.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

把 MQTT 温度显示在 OPC UA 客户端。

启动服务器网关。

关闭保留，向 `equipment/eq01/state/temperature` 发送下面的 JSON。

在 OPC UA 客户端读取 `Chamber.Temperature`，应显示 `25.3`。

```json
{"value":25.3,"quality":"Good"}
```

在启动器中添加 **OPC UA Server**，连接 `opc.tcp://HOST:4841/RealLink2`。

核实对方证书后再信任。

服务器证书位于 `server-pki`。

默认使用 SignAndEncrypt 和匿名用户，请限制网络访问。

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

关闭 Retain 后发布数值。

在 **Objects → RealLink2** 下读取或订阅节点。

未收到、格式错误或过期的数据标为质量异常，默认有效期为 30 秒。

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

发布不保留的 `[1,2,3]` 后，从 `Line.Speed` 读取包含三个双精度数的数组。长度不符会返回 `BadTypeMismatch`，下一组有效数据会恢复。`OpcCommand` 仅接受单个值。

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

默认禁止命令写入。启用加密和 `AllowCommands`，取消 CSV 行注释。写入会将命令放入 QoS 0 非保留队列。请通过设备的独立结果主题确认完成。

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
