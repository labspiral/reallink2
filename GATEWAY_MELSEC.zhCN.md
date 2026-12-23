# MELSEC 网关 · MelsecGatewayApp

[English](GATEWAY_MELSEC.md) · [한국어](GATEWAY_MELSEC.koKR.md) · **简体中文** · [日本語](GATEWAY_MELSEC.jaJP.md) · [Deutsch](GATEWAY_MELSEC.deDE.md) · [Tiếng Việt](GATEWAY_MELSEC.viVN.md) · [Español](GATEWAY_MELSEC.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs)

MELSEC → MelsecGatewayApp → MQTT

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

从设备读一个值并显示在屏幕上。网关在设备和 MQTT 之间转换数据。CSV 文件的每一行把一个设备地址和一个主题配成一对。

| 设备地址 | MQTT 主题 | 示例 |
| --- | --- | --- |
| `D100` | `equipment/eq01/state/temperature` | `25.3 °C` |

1. 打开上方 CSV 链接。找到表中的地址，核对主题名称。
2. 在 RealLink2 代理服务器 中连接测试客户端，订阅表中的主题。用模拟器或测试设备启动网关。
3. `value` 是读到的值。看 `quality` 判断它是否可靠。质量差时不要用这个值。向该主题发送消息不会改变设备的值。

## 项目设置

1. 在 RealLink2 Launcher 中选择项目，打开 **网关 → MELSEC → 映射**。
   - 如果映射为空，点击 **插入示例**。
   - 核对地址和主题后，将 `melsec.csv` 保存到实例目录。
2. 在 [melsec.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.json) 中配置 MQTT 代理和 `Plc`, `PlcPort`, `Interval`。
3. 指定 PLC 的二进制 SLMP 3E 端口（示例为 5000）。
   - D 寄存器支持小端序 Int16、UInt16、Int32、UInt32、Int64、UInt64、Float 和 Double。
   - M 使用 Bit。
   - 每次最多读取 480 个连续点。
   - 收到 `SlmpC051` 等错误码时，仅将该块的值设为 null，其他块继续采集。
   - 连接中断后自动重连。

先用 `--check` 检查文件。第二条命令会连接测试设备。已注册的模块可在启动器中启动和停止。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Melsec"
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project"
```

## MQTT 主题

在 RealLink2 代理服务器 中选择 **新建客户端 → 连接**，输入 `equipment/eq01/state/temperature` 并点击 **订阅**。

使用 `equipment/eq01/state/+` 订阅 `state` 下一级的所有主题。

网关仅读取设备，向这些主题发布消息不会修改设备值。

| 地址 | 订阅主题 | 示例或类型 |
| --- | --- | --- |
| D100 | `equipment/eq01/state/temperature` | 25.3 °C |
| D101 | `equipment/eq01/state/count` | 42 pcs |
| D102–D103 | `equipment/eq01/state/totalCount` | 65540 pcs |
| D104–D105 | `equipment/eq01/state/axisPosition` | 1.5 mm |
| M100 | `equipment/eq01/state/ready` | true |
| M101 | `equipment/eq01/state/busy` | false |

```json
{
  "value": 25.3,
  "unit": "°C",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-melsec" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/temperature";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} °C");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## melsec.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
Melsec,D101,UInt16,equipment/eq01/state/count,1,0,pcs
Melsec,D102,UInt32,equipment/eq01/state/totalCount,,,pcs
Melsec,D104,Float,equipment/eq01/state/axisPosition,,,mm
Melsec,M100,Bit,equipment/eq01/state/ready,,,
Melsec,M101,Bit,equipment/eq01/state/busy,,,
```

### ASCII · D150

```csv
Melsec,D150,Ascii8,equipment/eq01/state/partId,,,
```

ASCII → `"PART-1"` · 0xFF → BadEncoding / null

### X · Y · B · W (HEX) · D · SD · R · TN · CN

冒号后为数值个数，逐项应用缩放和偏移。点号后为字内位号。

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,X1A:8,Bit,equipment/eq01/state/inputs,,,
Melsec,D100.3,Bit,equipment/eq01/state/flag,,,
Melsec,W20:4,Int16,equipment/eq01/state/positions,0.01,0,mm
Melsec,TN1,UInt16,equipment/eq01/state/timer,,,
```

[值变化时立即发布 · RepublishInterval](GATEWAY.zhCN.md#republish)

## 在 Visual Studio 中修改示例

按 F5 使用本地 JSON 和 CSV 启动网关模块。

请先检查连接地址。

使用 `--check` 仅进行离线检查。 根据设备需求修改 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) 中的 `EquipmentBehavior` 类。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
