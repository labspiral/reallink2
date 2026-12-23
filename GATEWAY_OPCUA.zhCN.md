# OPC UA Client 网关 · OpcUaGatewayApp

[English](GATEWAY_OPCUA.md) · [한국어](GATEWAY_OPCUA.koKR.md) · **简体中文** · [日本語](GATEWAY_OPCUA.jaJP.md) · [Deutsch](GATEWAY_OPCUA.deDE.md) · [Tiếng Việt](GATEWAY_OPCUA.viVN.md) · [Español](GATEWAY_OPCUA.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)

OPC UA → OpcUaGatewayApp → MQTT

[![i=2258 → equipment/eq01/state/serverTime](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

从设备读一个值并显示在屏幕上。网关在设备和 MQTT 之间转换数据。CSV 文件的每一行把一个设备地址和一个主题配成一对。

| 设备地址 | MQTT 主题 | 示例 |
| --- | --- | --- |
| `i=2258` | `equipment/eq01/state/serverTime` | `2026-12-12T01:00:00Z` |

1. 打开上方 CSV 链接。找到表中的地址，核对主题名称。
2. 在 RealLink2 代理服务器 中连接测试客户端，订阅表中的主题。用模拟器或测试设备启动网关。
3. `value` 是读到的值。看 `quality` 判断它是否可靠。质量差时不要用这个值。向该主题发送消息不会改变设备的值。

## 项目设置

1. 在 RealLink2 Launcher 中选择项目，打开 **网关 → OPC UA Client → 映射**。
   - 如果映射为空，点击 **插入示例**。
   - 核对地址和主题后，将 `opcua.csv` 保存到实例目录。
2. 在 [opcua.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.json) 中配置 MQTT 代理和 `OpcEndpoint`, `OpcSecurity`, `Interval`。
3. NodeId 或 ExpandedNodeId 的类型选 Auto。
   - 若命名空间索引会变化，请使用 `nsu=urn:plant;s=Chamber.Temperature`。
   - 会话开始时解析 URI。
   - 本机示例仅在隔离测试时关闭安全功能。
   - Launcher 新项目默认要求签名和加密。
   - 请先核验证书，再在项目的 `pki` 目录中设置信任。

先用 `--check` 检查文件。第二条命令会连接测试设备。已注册的模块可在启动器中启动和停止。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\OpcUa"
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project"
```

## MQTT 主题

在 RealLink2 代理服务器 中选择 **新建客户端 → 连接**，输入 `equipment/eq01/state/serverTime` 并点击 **订阅**。

使用 `equipment/eq01/state/+` 订阅 `state` 下一级的所有主题。

网关仅读取设备，向这些主题发布消息不会修改设备值。

| 地址 | 订阅主题 | 示例或类型 |
| --- | --- | --- |
| i=2258 | `equipment/eq01/state/serverTime` | UTC |
| i=2257 | `equipment/eq01/state/startTime` | UTC |
| i=2261 | `equipment/eq01/state/productName` | String |
| i=2264 | `equipment/eq01/state/softwareVersion` | String |
| i=2265 | `equipment/eq01/state/buildNumber` | String |

```json
{
  "value": "2026-12-12T01:00:00Z",
  "unit": "",
  "quality": "Good",
  "sourceTime": "2026-12-12T01:00:00Z",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-opcua" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/serverTime";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine(value.GetDateTime().ToString("O"));
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

### OPC UA · StatusCode

命名空间缺失时，仅对应节点返回 `BadNodeIdUnknown`。

首次接收前为 `BadWaitingForInitialData`。

质量不良、不确定或不支持的数组返回 null。

订阅正常时，每隔 Interval 重新发布最新样本。

## opcua.csv

OPC UA 网关是只读客户端。

Address 表示设备地址，NodeId 必须与服务器中的节点一致。

Length 为 1 表示标量，10 表示包含十个值的数组，留空则自动识别。

DataType 用于检查类型，DisplayName 是显示名称。

不匹配时值为 null，质量为 BadLength 或 BadTypeMismatch。

权限由服务器决定。

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,i=2258,DateTime,equipment/eq01/state/serverTime,,,,i=2258,1,serverTime
OpcUa,i=2257,DateTime,equipment/eq01/state/startTime,,,,i=2257,1,startTime
OpcUa,i=2261,String,equipment/eq01/state/productName,,,,i=2261,1,productName
OpcUa,i=2264,String,equipment/eq01/state/softwareVersion,,,,i=2264,1,softwareVersion
OpcUa,i=2265,String,equipment/eq01/state/buildNumber,,,,i=2265,1,buildNumber
```

[opcua-nodes.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua-nodes.csv) · D, M, X, Y, L, B, F, T, TC, C, CC, S, Z, E, R

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,D100,Int16,equipment/eq01/state/LineSpeed,,,,ns=2;s=D100,10,LineSpeed
OpcUa,D110,UInt16,equipment/eq01/state/Status,,,,ns=2;s=D110,1,Status
OpcUa,M10,Bool,equipment/eq01/state/ManualMode,,,,ns=2;s=M10,1,ManualMode
OpcUa,X1A,Bool,equipment/eq01/state/Input1,,,,ns=2;s=X1A,1,Input1
```

`ns=2;s=D100` → `Int16[10]` → `equipment/eq01/state/LineSpeed`

`BadLength` / `BadTypeMismatch` → `{"value":null}`

源时间超过 `MaxAge` 时返回 `BadOutOfDate`。设为零可关闭检查。 · [OPC UA Server](GATEWAY_OPCUASERVER.zhCN.md)

[值变化时立即发布 · RepublishInterval](GATEWAY.zhCN.md#republish)

## 在 Visual Studio 中修改示例

按 F5 使用本地 JSON 和 CSV 启动网关模块。

请先检查连接地址。

使用 `--check` 仅进行离线检查。 根据设备需求修改 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) 中的 `EquipmentBehavior` 类。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
