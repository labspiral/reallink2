# GEM300 网关

[English](GATEWAY_GEM300.md) · [한국어](GATEWAY_GEM300.koKR.md) · **简体中文** · [日本語](GATEWAY_GEM300.jaJP.md) · [Deutsch](GATEWAY_GEM300.deDE.md) · [Tiếng Việt](GATEWAY_GEM300.viVN.md) · [Español](GATEWAY_GEM300.esES.md)

[Gateway](GATEWAY.zhCN.md) · [Launcher](LAUNCHER.zhCN.md#gateway-settings) · [MCP](MCP.zhCN.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## 检查三片晶圆并送回原槽位

用 1.1.4 SDK 构建下列解决方案并启动独立的本地代理。在启动器中指定项目集合目录，选择 `gem300_equipment`，检测模块并按以下顺序注册。

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

运动模块仅选 C# 或 C++ 之一。示例自带本地 5502 端口网关，请勿重复添加。依次按下 HMI 按钮，启动前确认显示 Ready。

独立示例的可执行文件和 Gateway DLL 旁只有一组 `gem300.json` 和 `gem300.csv` 时，也能使用 HSMS 监视器和只读 MCP 查询。复制应用时请保留 `runtimes` 文件夹。

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare 核对载具 ID 及槽位图，创建使用 INSPECT 配方的工艺作业 PJ01，将其加入控制作业 CJ01。Start 返回 Accepted 表示已受理，实际完成由设备反馈确认。

要查看报文，请在测试前将示例网关 `gem300.json` 中的 `TraceMessages` 设为 `true`，然后重启该模块。在启动器的 HSMS 记录中按顺序查找 Prepare 和 Start 对应的请求。

```text
Host             GEM300                   RealLink2
  ├─ S3F17 ──────► FOUP01 + SlotMap  ◄──── gem300/port
  ├─ S16F11 ─────► PJ01 · INSPECT
  ├─ S14F9 ──────► CJ01 · PJ01
  ├─ S16F27 ─────► START ─────────────────► gem300/command
  ◄─ S16F28 ─────┤                  ◄──── gem300/result · Processing
  │              │                  ◄──── gem300/material · Chamber → Carrier
  │              │                  ◄──── gem300/result · Completed
  ├─ S14F1 ──────► PJ01
  ◄─ S14F2 ──────┤ Completed
```

运行中试用 Pause 和 Resume。模拟故障时按 Alarm 再按 Clear。检查载具及晶圆实际位置后选择 Remote 和 Abort。中断的命令不会自动重发。

## 配置内置网关

在网关中添加 GEM300，设置被动 HSMS 地址、配方列表及响应超时。选择运行中的模块，打开 HSMS → 作业。

搜索 `PJ01` 可同时查看槽位、腔室中的晶圆和已返回的晶圆。设备和端口状态始终可见。**暂停刷新显示**仅暂停监视器刷新。创建控制作业前，请确认最新端口报告与已验证的载具和槽位图一致。

每个实例使用下列文件。远程作业默认关闭。仅在受信任的隔离网络和具有联锁检查的设备上启用。修改后重启网关。

示例网关使用端口 5502。下方内置网关的配置使用端口 5002，运行示例时请保留示例自带的配置文件。

[gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

```text
projects/RealLink1/gateways/Gem300/
    gem300.json
    gem300.csv
    gem300-state.json
```

```json
{
  "ClientId": "Gem300", "Broker": "127.0.0.1", "BrokerPort": 1883,
  "GemBind": "127.0.0.1", "GemPort": 5002, "DeviceId": 0,
  "AllowRemote": false, "Recipes": "INSPECT",
  "MaxAge": "00:00:10", "CommandTimeout": "00:00:10"
}
```

配方 ID 用逗号分隔。MaxAge 限制设备和端口数据的有效时间。CommandTimeout 限制等待设备确认的时间。两者均不代表加工时长。

六个 JSON 主题各不相同，关闭 Retain。网关接收前四个并发布后两个。结果须带回当前 commandId 和 processJobId。每片晶圆从 Chamber 回到 Carrier 后再移动下一片。

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (端口), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

询问“哪些 GEM300 模块需要恢复？”使用 `launcher_gem300` 的 `ids` 和 `limit` 查询授权模块的状态及作业数量。载具 ID、配方及作业详情需要正文读取权限。该工具不能下发命令。

用 S14F1 查询 ControlJob 的 `CurrentProcessJob`、`CompletedCount` 以及 ProcessJob 的 `ChamberSlot`、`ReturnedSlots`。停止或中止时，只有载具匹配且设备确认 `allReturned=true` 后才清除腔室位置记录。

## 测试范围

端口 1 或 2 上绑定一个载具，最多 25 个槽位，1 表示有片，0 表示空。仅手动启动。多个工艺作业须在前一个结束后再次发送 Start。设备报告交接状态，不处理 E84 电气信号。

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

作业期间超时、掉线或报警将进入 Recovery。重启后恢复作业并等待新的传感器报告。Abort 完成前须确认全部晶圆已返回。复制项目时不复制运行状态。 `Stopped / Aborted → allReturned: true`

仅根据公开资料与模拟主机验证。未验证完整 SEMI 符合性、实际搬运设备或客户主机验收。 [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
