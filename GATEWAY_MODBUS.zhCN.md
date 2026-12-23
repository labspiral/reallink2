# Modbus TCP 网关 · ModbusGatewayApp

[English](GATEWAY_MODBUS.md) · [한국어](GATEWAY_MODBUS.koKR.md) · **简体中文** · [日本語](GATEWAY_MODBUS.jaJP.md) · [Deutsch](GATEWAY_MODBUS.deDE.md) · [Tiếng Việt](GATEWAY_MODBUS.viVN.md) · [Español](GATEWAY_MODBUS.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)

Modbus TCP → ModbusGatewayApp → MQTT

[![HR0 × 0.01 → equipment/eq01/state/pressure](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

从设备读一个值并显示在屏幕上。网关在设备和 MQTT 之间转换数据。CSV 文件的每一行把一个设备地址和一个主题配成一对。

| 设备地址 | MQTT 主题 | 示例 |
| --- | --- | --- |
| `HR0` | `equipment/eq01/state/pressure` | `1.25 bar` |

1. 打开上方 CSV 链接。找到表中的地址，核对主题名称。
2. 在 RealLink2 代理服务器 中连接测试客户端，订阅表中的主题。用模拟器或测试设备启动网关。
3. `value` 是读到的值。看 `quality` 判断它是否可靠。质量差时不要用这个值。向该主题发送消息不会改变设备的值。

## 项目设置

1. 在 RealLink2 Launcher 中选择项目，打开 **网关 → Modbus TCP → 映射**。
   - 如果映射为空，点击 **插入示例**。
   - 核对地址和主题后，将 `modbus.csv` 保存到实例目录。
2. 在 [modbus.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.json) 中配置 MQTT 代理和 `Modbus`, `ModbusPort`, `UnitId`, `Interval`。
3. 地址从 0 开始。
   - 默认端口为 502，UnitId 为 1。
   - C 和 DI 分别使用 FC01、FC02，每次最多读取 2,000 位。
   - HR 和 IR 使用 FC03、FC04，每次最多读取 125 个字。
   - HR16 和 HR16.0 共用一次读取，位 0 是最低有效位。
   - 请单独订阅 `equipment/eq01/alarm/vacuum` 以查看 HR16.15。

先用 `--check` 检查文件。第二条命令会连接测试设备。已注册的模块可在启动器中启动和停止。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Modbus"
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project"
```

## MQTT 主题

在 RealLink2 代理服务器 中选择 **新建客户端 → 连接**，输入 `equipment/eq01/state/pressure` 并点击 **订阅**。

使用 `equipment/eq01/state/+` 订阅 `state` 下一级的所有主题。

网关仅读取设备，向这些主题发布消息不会修改设备值。

| 地址 | 订阅主题 | 示例或类型 |
| --- | --- | --- |
| HR0 | `equipment/eq01/state/pressure` | 1.25 bar |
| HR12–HR15 | `equipment/eq01/state/lotId` | LOT-1001 |
| HR16 | `equipment/eq01/state/statusWord` | 1 |
| HR16.0 | `equipment/eq01/state/doorClosed` | true |
| HR16.15 | `equipment/eq01/alarm/vacuum` | false |
| IR20–IR21 | `equipment/eq01/state/flow` | 1.5 L/min |
| C0 | `equipment/eq01/state/running` | true |
| DI1 | `equipment/eq01/state/contact` | false |

```json
{
  "value": 1.25,
  "unit": "bar",
  "quality": "Good",
  "sourceTime": null,
  "collectedAt": "2026-12-12T01:00:00.050Z"
}
```

### 在 C# 中读取样本 · SubscribeAsync

在 .NET 10 控制台应用中添加 NuGet 包 `SpiralLab.RealLink2`。

示例连接到 `127.0.0.1:1883`。 `TryRead` 读取本地缓存。

等待首个样本最多 10 秒。

仅在 `quality` 为 `Good` 且 `value` 不为 null 时使用该值。

```csharp
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-modbus" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/pressure";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} bar");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## Modbus TCP · FC01–04

下表的字节顺序也适用于四字数值。

16 位整数只支持 ByteSwap。

ASCII 长度按字符计算，末尾空格和 NUL 会被移除。

为保留 64 位整数精度，请将 Scale 和 Offset 留空并使用保留整数精度的 JSON 解析器。

`ModbusException2` 等异常仅影响出错的数据块。

| 16 位 | 32 位 | 64 位 | ASCII |
| --- | --- | --- | --- |
| Int16, UInt16 | Int32, UInt32, Float | Int64, UInt64, Double | Ascii4, Ascii8, Ascii16, Ascii32 |

| Float | FloatSwap | FloatByteSwap | FloatReverse |
| --- | --- | --- | --- |
| ABCD | CDAB | BADC | DCBA |

[参考资料 · Modbus](https://www.modbus.org/docs/Modbus_Application_Protocol_V1_1b3.pdf)

## modbus.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR0,UInt16,equipment/eq01/state/pressure,0.01,0,bar
Modbus,HR1,Int16,equipment/eq01/state/offset,0.1,-1,mm
Modbus,HR2,UInt32,equipment/eq01/state/goodCount,,,pcs
Modbus,HR4,UInt64,equipment/eq01/state/lifetime,,,cycles
Modbus,HR8,Double,equipment/eq01/state/power,,,kW
Modbus,HR12,Ascii8,equipment/eq01/state/lotId,,,
Modbus,HR16,UInt16,equipment/eq01/state/statusWord,,,
Modbus,HR16.0,Bit,equipment/eq01/state/doorClosed,,,
Modbus,HR16.15,Bit,equipment/eq01/alarm/vacuum,,,
Modbus,HR17,UInt16ByteSwap,equipment/eq01/state/station,,,
Modbus,IR20,FloatSwap,equipment/eq01/state/flow,,,L/min
Modbus,IR22,Int32,equipment/eq01/state/encoder,,,pulse
Modbus,IR24,UInt16,equipment/eq01/state/humidity,0.1,0,%
Modbus,IR24.1,Bit,equipment/eq01/state/inputFlag,,,
Modbus,C0,Bit,equipment/eq01/state/running,,,
Modbus,C1,Bit,equipment/eq01/state/paused,,,
Modbus,DI1,Bit,equipment/eq01/state/contact,,,
Modbus,DI2,Bit,equipment/eq01/state/carrierPresent,,,
```

### ASCII · HR400

```csv
Modbus,HR400,Ascii4,equipment/eq01/state/partId,,,
```

0xFF → BadEncoding / null

### C · DI · HR · IR

冒号后为数值个数，逐项应用缩放和偏移。点号后为字内位号。

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR600:2,FloatSwap,equipment/eq01/state/flows,,,L/min
Modbus,C16:8,Bit,equipment/eq01/state/outputs,,,
Modbus,IR100:4,UInt16,equipment/eq01/state/levels,0.1,0,mm
```

[值变化时立即发布 · RepublishInterval](GATEWAY.zhCN.md#republish)

## 在 Visual Studio 中修改示例

按 F5 使用本地 JSON 和 CSV 启动网关模块。

请先检查连接地址。

使用 `--check` 仅进行离线检查。 根据设备需求修改 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) 中的 `EquipmentBehavior` 类。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
