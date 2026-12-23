# RealLink2 · 网关

[English](GATEWAY.md) · [한국어](GATEWAY.koKR.md) · **简体中文** · [日本語](GATEWAY.jaJP.md) · [Deutsch](GATEWAY.deDE.md) · [Tiếng Việt](GATEWAY.viVN.md) · [Español](GATEWAY.esES.md)

[README](README.zhCN.md) · [Launcher](LAUNCHER.zhCN.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

使用内置网关或自行扩展，连接 PLC 和工厂主机。

## 工厂主机需要管理哪些信息？

要上报设备状态值、事件和报警，请选择 [SECS/GEM](GATEWAY_SECSGEM.zhCN.md)。如果主机还要核对载具槽位、安排作业顺序并跟踪每片晶圆直至回到原槽位，请使用 [GEM300](GATEWAY_GEM300.zhCN.md)。

内置网关 · [`GATEWAY_GEM300.zhCN.md`](GATEWAY_GEM300.zhCN.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## 从 PLC 读取温度

1. 启动 Broker，在 Launcher 中打开 **网关 → 添加网关**，选择 MELSEC 和 **内置**，输入 ID `PLC01` 及测试 PLC 地址。
2. 在 CSV 中把 `D100` 映射到 `equipment/eq01/state/temperature`。倍率为 `0.1` 时，原始值 `253` 表示 `25.3 °C`。
3. 在 Broker 测试客户端中订阅该主题，然后启动 `PLC01`。使用读数前检查 `value` 和 `quality`。

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

各个 ID 的设置和映射单独保存。保存后重新启动修改的模块。

## 选择连接方式

| 网关 | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.zhCN.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.zhCN.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.zhCN.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.zhCN.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.zhCN.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.zhCN.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.zhCN.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.zhCN.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.zhCN.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## 值变化时立即发布

对 MELSEC、Modbus TCP、ADS、S7、FINS 和 OPC UA 客户端，将 `Interval` 设为 `00:00:00.100`，将 `RepublishInterval` 设为 `00:00:05`。每 100 毫秒读取一次，值或质量变化时立即发布。未变化时在 5 秒后重发。0 表示每次都发布。间隔应至少为读取周期，最长一天，且短于接收端的过期时间。

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## 自定义扩展

单独打开网关项目。NuGet 也会安装客户端包。修改示例的 `EquipmentBehavior.CreatePayload` 并发布 EXE，在 Launcher 中选择 **自定义 EXE**。

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
