# SECS/GEM 网关 · SecsGemGatewayApp

[English](GATEWAY_SECSGEM.md) · [한국어](GATEWAY_SECSGEM.koKR.md) · **简体中文** · [日本語](GATEWAY_SECSGEM.jaJP.md) · [Deutsch](GATEWAY_SECSGEM.deDE.md) · [Tiếng Việt](GATEWAY_SECSGEM.viVN.md) · [Español](GATEWAY_SECSGEM.esES.md)

[网关概览](LAUNCHER.zhCN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.zhCN.md) · 观察三片晶圆进入检测腔并返回原槽位。

MQTT → SecsGemGatewayApp → HSMS-SS （被动模式）→ 主机

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## 从这里开始

启动 RealLink2 代理。它负责在程序之间转发消息。

> 用 `--check` 可以离线检查文件。运行前确认测试设备地址。

网关等待主机连接。测试主机连接后关闭保留，向 `equipment/eq01/state/temperature` 发布 `25.3`。让主机用 `S1F3` 查询状态编号 `101`。在 `S1F4` 回复中检查 `25.3`。

SVID 标识状态值，CEID 标识事件。RPTID 对应事件要带的一组值。ALID 标识报警。

## 项目设置

1. 在 RealLink2 Launcher 中选择项目，打开 **网关 → SECS/GEM → 映射**。
   - 如果映射为空，点击 **插入示例**。
   - 核对地址和主题后，将 `secsgem.csv` 保存到实例目录。
2. 在 [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json) 中配置 MQTT 代理和 `GemBind`, `GemPort`, `DeviceId`, `MaxAge`。
3. 被动 HSMS-SS 设备在 `GemBind:GemPort`（示例 `127.0.0.1:5001`）监听。
   - 两端 DeviceId 必须一致。
   - 测试 MQTT 前，主机主动连接并依次发送 S1F13 和 S1F17。

先用 `--check` 检查文件。第二条命令会连接测试设备。已注册的模块可在启动器中启动和停止。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## HSMS 定时器与监视器

在启动器的 **网关 → SECS/GEM** 中以毫秒为单位输入，保存并重启模块。`secsgem.json` 使用 `TimeSpan` 格式。重连等待时间 T5 由主动主机设置。

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | 报告应答等待，超时后继续下一条报告 |
| `T6` | 5000 | 等待 Linktest 应答 |
| `T7` | 10000 | 连接后等待 Select |
| `T8` | 5000 | 同一帧内的字节接收间隔 |
| `LinkTestInterval` | 60000 | 定期发送 Linktest 的间隔 |

`LinkTestEnabled` 和 `TraceMessages` 默认关闭。T6、T7 或 T8 超时会关闭会话，等待下一台主机。帧长上限为 2 MiB，不含长度字段。

选中一个 SECS/GEM 模块并单击 **HSMS**。

查看 SVID、ECID 的当前值和单位、ALID 状态、CEID 与 RPTID 的关联以及报告的 VID 和值。

`—` 表示缺失或无效。

DVID 的值仅在相应事件的 S6F11 中查看。

启用 **HSMS / SECS-II 消息跟踪** 后可查看收发方向、系统字节、SxFy、W 位和带类型的值。

可按 ID、主题或 SxFy 筛选并暂停显示。

内存中保留最近 200 条记录，长项目会缩略，S7F3 与 S7F6 的正文会隐藏。

其他消息可能包含设备数据。

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## MQTT 主题

在 RealLink2 代理服务器 中选择 **新建客户端 → 连接**。

在**发布主题**中输入完整主题，选择 QoS 1，关闭**保留**并点击**发布**。

SVID 101 使用 JSON 数字 `25.3`，CEID 1001 使用纯文本 `PASS`。

若 MELSEC 已将 D100 发布到该主题，请跳过温度发布。

网关可直接读取其状态 JSON。

| 发布主题 | 载荷 | 主机响应 |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | 文本 `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

请在 MaxAge 内查询 SVID 101。通过 `equipment/eq01/#` 收到消息只能确认 MQTT 投递。主机用 S6F12 确认后，网关日志会显示 `CEID 1001: accepted`。

### 在 C# 中发布事件 · PublishAsync

在 .NET 10 控制台应用中添加 NuGet 包 `SpiralLab.RealLink2`。示例连接到 `127.0.0.1:1883`。

```csharp
using System;
using System.Threading;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-secsgem" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await client.ConnectAsync(timeout.Token);
const QualityOfServiceLevels qos = QualityOfServiceLevels.AtLeastOnce;
await client.PublishAsync("equipment/eq01/state/temperature", 25.3,
    qos, isRetain: false, cancellationToken: timeout.Token);
await client.PublishAsync("equipment/eq01/event/inspection-completed", "PASS",
    qos, isRetain: false, cancellationToken: timeout.Token);
```

## 报告与限制

| 消息 | 功能 |
| --- | --- |
| S1F1/13/15/17 | 设备识别、建立通信、离线或上线 |
| S1F3/11, S2F17 | 按请求顺序读取值，查询 SVID 名称、单位和 UTC 时间 |
| S2F33/35/37 | 定义报告、关联 CEID、启用或禁用通知 |
| S6F11/12 | 在事件到达时采集关联值并等待确认 |
| S6F15/16, S6F19/20 | 即使通知已关闭也可按 CEID 或 RPTID 查询 |
| S5F1/2, S5F3/5/7 | 报警触发与解除、通知设置、全部或已启用报警列表 |
| S14F1/2 | 范围与过滤器留空，按 ASCII 类型、ID 和属性名读取 |
| S16F19/20 | 列出 PRState 为 0 至 255 的当前 ProcessJob |

默认报告包含事件文本。

用 S2F33 定义包含 VID 101 的 RPTID 41，用 S2F35 将其关联到 CEID 1001，再用 S2F37 启用通知。

再次发布 `PASS` 即可报告事件到达时的温度。

动态模式下，未关联的事件返回空报告列表。

无效批量请求不会更改现有配置。

以下主题均加前缀 `equipment/eq01/`。

每条消息替换整个对象，可使用 ASCII 字符串、有限数值、布尔值或一维数组。

在 MaxAge 内更新对象和 SVID。

缺失、过期或无效的 SVID 返回空列表。

仅在布尔状态变化时报告报警。

| 主题后缀 | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

ID 为 0 至 4294967295 的整数。

最多定义 256 个报告，每个事件最多 32 个报告、128 个值，队列最多容纳 256 条通知。

重启后清除定义。

用 S2F43 启用缓存后，离线期间最多可在内存中保存 128 条 S5F1 和 S6F11 通知。

请在进程退出前用 S6F23 请求重发。

对象属性为项目示例。

需要验证载具、创建作业和跟踪晶圆时，请选择 [GEM300](GATEWAY_GEM300.zhCN.md)。是否执行配方由设备控制器决定。

自定义示例只接受远程诊断命令 `DEMO_LOG`。 请在 [GEM 设备示例](DEMOS.zhCN.md#gem-start)中测试 `START`。

模拟主机 · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

## secsgem.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Svid,101,Double,equipment/eq01/state/temperature,,,C
Svid,102,UInt32,equipment/eq01/state/count,,,pcs
Svid,103,Boolean,equipment/eq01/state/ready,,,
Svid,104,Double,equipment/eq01/state/pressure,,,bar
Svid,105,Ascii,equipment/eq01/state/lotId,,,
Svid,106,Double,equipment/eq01/state/flow,,,L/min
Svid,107,Int32,equipment/eq01/state/encoder,,,pulse
Ecid,401,Double,equipment/eq01/constant/temperatureLimit,,,C
Dvid,301,Ascii,equipment/eq01/event/inspection-completed,,,
Dvid,302,UInt32,equipment/eq01/event/inspection-completed,,,pcs
Event,1001,Ascii,equipment/eq01/event/inspection-completed,,,
Event,1002,Ascii,equipment/eq01/event/carrier-arrived,,,
Event,1003,Ascii,equipment/eq01/event/substrate-moved,,,
Event,1004,Ascii,equipment/eq01/event/process-job-completed,,,
Event,1005,Ascii,equipment/eq01/event/control-job-completed,,,
Alarm,201,Boolean,equipment/eq01/alarm/vacuum,,,
Alarm,202,Boolean,equipment/eq01/alarm/over-temperature,,,
Object,Carrier:FOUP01,Json,equipment/eq01/object/carrier/FOUP01,,,
Object,LoadPort:LP1,Json,equipment/eq01/object/loadport/LP1,,,
Object,Substrate:W01,Json,equipment/eq01/object/substrate/W01,,,
Object,ProcessJob:PJ01,Json,equipment/eq01/object/processjob/PJ01,,,
Object,ControlJob:CJ01,Json,equipment/eq01/object/controljob/CJ01,,,
```

## SEMI E30

设备以被动方式等待主机连接。

先用 S1F13 建立通信，再用 S1F17 切换到在线状态。

用 S2F23 采集 SVID 101，主机收到 S6F1 后回复 S6F2，收到事件报告 S6F11 后回复 S6F12。

离线报告仅存于内存。

只验证了部分场景，尚未确认 E30 一致性。

通过 S2F33 定义报告，用 S2F35 将报告关联到 CEID，再用 S2F37 启用。

将 S6F11 中的值与事件发生时的值核对。

进程退出时会丢失离线报告。

[Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

| SECS-II | RealLink2 |
| --- | --- |
| S2F23/24 → S6F1/2 | TRID · SVID · 100 ms … |
| S2F29/30 | ECID → ECNAME, UNITS |
| S2F31/32 | `AllowClockSet` · UTC |
| S2F45/46, S2F47/48 | Double · `LimitEventId` |
| S2F43/44 → S6F23/24 | S5F1, S6F11 · RAM × 128 |
| S7F1/3/5/17/19 | `AllowProgramTransfer` · RAM × 16 · 1 MiB |
| S2F41/42, S10F3/4 | `HandleGemRequestAsync` · DEMO_LOG |

## SECS/GEM · CEID 1001

事件 1001 用同一条消息传递结果和数量。

用 VID 101、301、302 和 401 定义报告 41，将其关联到 1001 并启用事件。

缺失值留空。

设备常量默认为只读。添加 Constants 后可向控制器请求修改。

| ID | SECS-II | MQTT / JSON |
| --- | --- | --- |
| SVID 101 | S1F3 → S1F4 | `equipment/eq01/state/temperature` → 25.3 |
| ECID 401 | S2F13 → S2F14 | `equipment/eq01/constant/temperatureLimit` → ECVAL 38.5 |
| DVID 301, 302 | S1F21 → S1F22 | DVVAL `"PASS"`, 7 |
| CEID 1001 | S1F23 → S1F24 | `equipment/eq01/event/inspection-completed` |
| RPTID 41 | S2F33 → S2F35 → S2F37 | S6F11 → S6F12 |
| ALID 201 | S5F1 → S5F2 | `equipment/eq01/alarm/vacuum` → true / false |

```json
{"data":{"301":"PASS","302":7}}
```

## 由控制器决定是否允许 START

在隔离的测试项目中，将下列行添加到 `secsgem.csv`。先使用前三行。如需 Constants，请保留 ECID 401。每个请求主题只能有一个应答模块。注册命令后，未列出的命令将被拒绝，不会转交自定义处理程序。

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

完成 S1F13 和 S1F17 后，以短于 `MaxAge` 的间隔向 `cell/equipment` 发布以下状态，不保留消息。检查 `cell/gem` 中的 `online`、`remote` 和 `equipmentFresh`。先用 `remote=false` 测试，START 应返回 HCACK 2，控制器不会收到命令。

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

允许远程控制后，通过 S2F41 请求 START。控制器应检查联锁条件，再用 `ReplyAsync` 回复原请求并返回相同的 `commandId`。HCACK 4 表示已受理，完成时需另发事件。ID 不匹配或在 T3 的一半时间内（最多 5 秒）未收到回复时返回 2。系统不会自动重发，重试前请检查设备状态。

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants 仅限 Remote。整批修改成功后，将实际 ECVAL 发布到原主题。Terminal 在 Online 时向 HMI 发送一行或多行。仅在修改或显示成功后返回 0。将示例中的 `abc` 换成收到的 ID。

HSMS 仍为 Passive。开启 `InitiateCommunication` 后，设备在 Select 后发送 S1F13。`PersistReports` 将 S2F33/35/37 的设置保存到 `secsgem-reports.json`。设备 ID、变量或事件映射改变时，请备份并移走原文件后重新定义。S6F17/21 同时返回值和 ID。S9F1/3/5/7/9 分别表示设备 ID、流、功能、数据和超时错误。投产前请用现场主机验证。

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## 在 Visual Studio 中修改示例

按 F5 使用本地 JSON 和 CSV 启动网关模块。

请先检查连接地址。

使用 `--check` 仅进行离线检查。 根据设备需求修改 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) 中的 `EquipmentBehavior` 类。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
