# Omron FINS/TCP 网关 · FinsGatewayApp

[English](GATEWAY_FINS.md) · [한국어](GATEWAY_FINS.koKR.md) · **简体中文** · [日本語](GATEWAY_FINS.jaJP.md) · [Deutsch](GATEWAY_FINS.deDE.md) · [Tiếng Việt](GATEWAY_FINS.viVN.md) · [Español](GATEWAY_FINS.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs)

Omron FINS/TCP → FinsGatewayApp → MQTT

[![D101 → equipment/eq01/state/fins/speed](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

从设备读一个值并显示在屏幕上。网关在设备和 MQTT 之间转换数据。CSV 文件的每一行把一个设备地址和一个主题配成一对。

| 设备地址 | MQTT 主题 | 示例 |
| --- | --- | --- |
| `D101` | `equipment/eq01/state/fins/speed` | `12.5 mm/s` |

1. 打开上方 CSV 链接。找到表中的地址，核对主题名称。
2. 在 RealLink2 代理服务器 中连接测试客户端，订阅表中的主题。用模拟器或测试设备启动网关。
3. `value` 是读到的值。看 `quality` 判断它是否可靠。质量差时不要用这个值。向该主题发送消息不会改变设备的值。

## 项目设置

1. 在 RealLink2 Launcher 中选择项目，打开 **网关 → Omron FINS/TCP → 映射**。
   - 如果映射为空，点击 **插入示例**。
   - 核对地址和主题后，将 `fins.csv` 保存到实例目录。
2. 在 [fins.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.json) 中配置 MQTT 代理和 `Interval`, `Host`, `Port`, `SourceNode`, `DestinationUnit`。
3. 节点 0 表示自动分配，单元 0 表示 CPU。
   - 仅支持本地 FINS/TCP 读取。 D、CIO、W、H 和 A 按字偏移，位号为 0 到 15。
   - FloatSwap 先读低位字。
   - 每次最多读取 500 个字，不支持 UDP。 [Omron W421](https://www.omron-ap.com/data_pdf/mnu/w421-e1-04_cs1w_cj1w-etn21.pdf?id=1992#page=199) · [W342](https://assets.omron.eu/downloads/manual/en/v6/w342_cs_cj_cp_nsj_communications_commands_reference_manual_en.pdf#page=198)

`projects/RealLink1/gateways/Fins/fins.json`

```json
{
  "ClientId": "Fins",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 9600,
  "SourceNode": 0,
  "DestinationUnit": 0
}
```

## fins.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Fins,D100,Int16,equipment/eq01/state/fins/temperature,0.1,0,C
Fins,D101,FloatSwap,equipment/eq01/state/fins/speed,,,mm/s
Fins,D103:3,UInt16,equipment/eq01/state/fins/counts,,,pcs
Fins,CIO10.1,Bit,equipment/eq01/state/fins/ready,,,
Fins,W20.15,Bit,equipment/eq01/state/fins/active,,,
Fins,H30,UInt16,equipment/eq01/state/fins/held,,,
Fins,A40,UInt16,equipment/eq01/state/fins/status,,,
```

启动前请订阅 `equipment/eq01/state/fins/#`。模拟设备的 `D101` 值通过 `equipment/eq01/state/fins/speed` 发布，速度为 12.5 mm/s。请检查以下 JSON 字段。

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

读取失败时值为 null，quality 表示原因。断开后每两秒重连一次。即使质量为 Good，也应检查 collectedAt 以确认时效。

## FinsGatewayApp

先用 `--check` 检查文件。第二条命令会连接测试设备。已注册的模块可在启动器中启动和停止。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Fins"
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project"
```

仅通过模拟设备验证。部署前请用测试 PLC 核对地址、类型和轮询负载。

[值变化时立即发布 · RepublishInterval](GATEWAY.zhCN.md#republish)

## 在 Visual Studio 中修改示例

按 F5 使用本地 JSON 和 CSV 启动网关模块。

请先检查连接地址。

使用 `--check` 仅进行离线检查。 根据设备需求修改 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) 中的 `EquipmentBehavior` 类。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
