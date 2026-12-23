# Siemens S7 网关 · S7GatewayApp

[English](GATEWAY_S7.md) · [한국어](GATEWAY_S7.koKR.md) · **简体中文** · [日本語](GATEWAY_S7.jaJP.md) · [Deutsch](GATEWAY_S7.deDE.md) · [Tiếng Việt](GATEWAY_S7.viVN.md) · [Español](GATEWAY_S7.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

从设备读一个值并显示在屏幕上。网关在设备和 MQTT 之间转换数据。CSV 文件的每一行把一个设备地址和一个主题配成一对。

| 设备地址 | MQTT 主题 | 示例 |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. 打开上方 CSV 链接。找到表中的地址，核对主题名称。
2. 在 RealLink2 代理服务器 中连接测试客户端，订阅表中的主题。用模拟器或测试设备启动网关。
3. `value` 是读到的值。看 `quality` 判断它是否可靠。质量差时不要用这个值。向该主题发送消息不会改变设备的值。

## 项目设置

1. 在 RealLink2 Launcher 中选择项目，打开 **网关 → Siemens S7 → 映射**。
   - 如果映射为空，点击 **插入示例**。
   - 核对地址和主题后，将 `s7.csv` 保存到实例目录。
2. 在 [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json) 中配置 MQTT 代理和 `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType`。
3. 按绝对地址读取允许访问的非优化 DB。
   - 1 为 PG，2 为 OP，3 为 S7 基本连接。 DB、I、Q 和 M 按字节偏移，位号为 0 到 7。
   - 每次最多读取 200 字节。
   - 请与 PLC 管理员确认 CPU 访问权限、机架和插槽。 [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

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

启动前请订阅 `equipment/eq01/state/s7/#`。模拟设备的 `DB1.DBD2` 值通过 `equipment/eq01/state/s7/speed` 发布，速度为 12.5 mm/s。请检查以下 JSON 字段。

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

读取失败时值为 null，quality 表示原因。断开后每两秒重连一次。即使质量为 Good，也应检查 collectedAt 以确认时效。

## S7GatewayApp

先用 `--check` 检查文件。第二条命令会连接测试设备。已注册的模块可在启动器中启动和停止。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

仅通过模拟设备验证。部署前请用测试 PLC 核对地址、类型和轮询负载。

64 位 `Int64`、`UInt64` 和 `Double` 使用字节地址。下例从第 8 号字节开始按大端顺序读取 8 个字节。

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[值变化时立即发布 · RepublishInterval](GATEWAY.zhCN.md#republish)

## 在 Visual Studio 中修改示例

按 F5 使用本地 JSON 和 CSV 启动网关模块。

请先检查连接地址。

使用 `--check` 仅进行离线检查。 根据设备需求修改 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) 中的 `EquipmentBehavior` 类。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
