# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 是面向半导体和显示面板制造设备的通信与模块管理平台。** 电机和执行器控制、人机界面（HMI）、视觉检测和激光控制可以分别开发。即使模块在不同平台上运行，使用 .NET、C 或 C++ 编写，也能通过 MQTT 5 以相同的方式交换数据。

以给显示面板刻印编号的设备为例。操作员可以在同一屏幕上查看面板位置、加工用时、检测结果和生产数量。

[![RealLink2 · MQTT](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)

[代理服务器](BROKER.zhCN.md) · [启动器](LAUNCHER.zhCN.md) · [演示](DEMOS.zhCN.md) · [更新记录](HISTORY.zhCN.md) · [第三方许可](THIRDPARTY-LICENSE.zhCN.md) · [创建 .NET 模块](DEMOS.zhCN.md#module-template) · [.NET / Native C API](API.zhCN.md)

[开发者手册](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.zhCN.docx) · [产品介绍（英语）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [产品介绍（韩语）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## 主要功能

- **按项目部署和管理。** 在启动器中导入各模块的发布文件夹，设置启动顺序，查看连接状态，并在统一日志中按时间查看各模块的警告和错误。
- **[网关](GATEWAY.zhCN.md)** — 使用内置网关或自行扩展，连接 PLC 和工厂主机。
- 按主题向多个客户端广播，运行时批量增删订阅。
- 支持异步请求和带超时的同步等待。 **Sampled** — 在本地读写最新数值，后台任务负责 MQTT 收发。
- QoS 0 / 1 / 2 · Retain · TCP_NODELAY

[MQTT](#mqtt) · [快速入门](#start) · [MQTT 通信流程](#flow) · [Sampled](API.zhCN.md#sampled-loop) · [各平台示例](#examples)

## 用五个模块组成面板打标设备

运动控制模块将面板移到指定位置，激光控制模块刻印编号。视觉检测模块通过相机检查编号是否清晰可读。网关从 PLC 读取生产数量。四个模块各自向 MQTT 代理发布数据，UI 模块订阅所需主题并显示数据。

```mermaid
flowchart LR
    M["运动控制"] -->|位置| B["RealLink2 MQTT 代理"]
    L["激光控制"] -->|加工结果| B
    V["视觉检测"] -->|检测结果| B
    PLC["PLC"] -->|D101| G["网关"]
    G -->|生产数量| B
    B -->|已订阅的数据| UI["操作界面 · HMI"]
```

下表中的主题都以 `equipment/eq01/` 开头。

| 模块 | 主题 | 示例 |
| --- | --- | --- |
| 运动控制 | `motion/X/position` | 发布 X 轴的当前位置，单位为 mm。 |
| 激光控制 | `laser/process/result` | 报告任务 `L01` 的加工用时为 125 ms。 |
| 视觉检测 | `vision/inspection/result` | 发布图像 `F01` 的检测结果 `PASS` 和缺陷数 0。 |
| 网关 | `state/count` | 从 PLC 的 `D101` 读取生产数量 112 片并发布。 |
| 操作界面 (HMI) | `motion/+/position` | 一次订阅即可显示 X 轴和 Y 轴的位置。 |

新界面订阅相同的主题即可，无需更改发送端。

精密运动控制和联锁由本地控制器处理。缓存的位置可能已经过时，使用前请检查采样时间和有效期。

## 从示例解决方案开始

1. 从 [GitHub Releases](https://github.com/labspiral/reallink2/releases) 下载适用于 Windows x64 的 RealLink2 Broker 和 Launcher 一体化安装程序。 先安装 .NET 10 Desktop Runtime 和 ASP.NET Core 10 Runtime (x64)，然后在安装程序中选中两个应用。
2. 使用 .NET 9 SDK 和 Visual Studio 2022 17.12 或更高版本以 Debug 配置生成 `reallink2.sln`。客户端 SDK 从 NuGet.org 自动还原。
3. 在隔离的测试网络中打开 Broker，点击 **启动代理**。默认地址为 `127.0.0.1:1883`。
4. 在 Launcher 的 **设置 → 常规 → 项目根文件夹** 中选择下方的父目录。它包含所有项目。请勿选择 `default` 或 `modules`。 `bin\Debug\net9.0-windows\projects`
5. 选择 `default` → **检测模块**，检查路径和 ID。勾选 `CSharpConsoleApp`，保存后点击 **启动设备**。
6. 在 Broker 中搜索 `equipment/console/sequence/cycleHz`。数值更新表示控制台正在发送数据。

```text
projects/
├── default/
│   ├── modules/
│   │   └── CSharpConsoleApp/CSharpConsoleApp.exe
│   ├── ui/
│   │   └── WinFormsApp/WinFormsApp.exe
│   ├── modules.json
│   ├── mqtt.json
│   ├── gateways/
│   └── logs/
└── RealLink1/
    └── modules/
```

每个项目的 `modules.json` 保存模块列表和启动顺序。Launcher 同时扫描两个目录。手动连接的应用启动后，点击 **连接** 才会连接 MQTT。

[MCP — 使用 AI 检查设备状态](MCP.zhCN.md)

[EXE 和 .NET DLL 模块](LAUNCHER.zhCN.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

## 发送一条检测结果

A 工位的相机检查了一个零件。我们把合格结果显示在屏幕上。

**主题**是两个程序约好的名字。发送和接收都用 `demo/result`。

**载荷**是要发送的内容。用 JSON 可以给每个值取名。`station` 表示工位。`ok` 为 `true` 表示合格，为 `false` 表示不合格。

```json
{"station":"A","ok":true}
```

1. 启动 RealLink2 代理。它负责在程序之间转发消息。
2. 打开测试客户端并连接。订阅 `demo/result`，告诉代理你要收这个主题的消息。
3. 用不同的 ID 连接第二个客户端。选 JSON，将上面的内容发布到 `demo/result`。关闭保留选项（Retain）。
4. 第一个客户端应显示 `A` 和 `true`。
5. 在代理中，将 `demo/result` 这一行拖到[监视](BROKER.zhCN.md#watch-list)。把 `ok` 改为 `false` 后再次发送。即使正在搜索其他主题，最新值也会更新。

### 从自己的程序发送

连接后，用下面任意一个例子代替第二个客户端。

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[不用编程，先试一次](BROKER.zhCN.md) · [.NET / Native C API](API.zhCN.md) · [用 C 和 C++ 收发 JSON](DEMOS.zhCN.md#native-json)

## MQTT

每个客户端都连接到代理。

代理根据主题转发消息，发布者无需知道订阅者的地址。

HMI 订阅 `equipment/axis/+/speed`，记录程序订阅 `equipment/axis/#`。

控制器将 JSON 数值 `12.5` 发布到 `equipment/axis/0/speed`，两者均可收到。

请约定好格式和单位，例如 mm/s。

QoS 0 最多一次，1 至少一次（可能重复），2 恰好一次。

这是每条连接的传递语义。

确认设备动作完成需由应用回复。

Retain 为新订阅者保存每个主题的最后一条保留消息。

用于状态，请勿用于一次性命令。

[MQTT](https://mqtt.org/) · [MQTT 5.0](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)

<a id="start"></a>

## 需要哪些功能？

按所需功能选择一种配置。所有客户端都支持发布、订阅、请求、应答和日志记录。有无界面均按相同标准选择。

| 所需功能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信与日志 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 启动、停止和重置回调 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 上述回调和本地最新数值 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

自行决定连接时机时调用 `ConnectAsync`。要在 EXE 中处理启动、停止和重置命令，请使用 `ModuleHost.RunAsync`。

**客户端示例** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## 许可证

`SpiralLab.RealLink2` 和 `SpiralLab.RealLink2.Gateway` 可免费商用。可以将未经修改的 DLL 随成品应用程序一起免费再分发。禁止单独转售或修改 SDK。 (NuGet · `SDK-LICENSE.txt`)

- 商业使用 RealLink2 代理服务器需要购买许可证。
- 如果您已有有效的 SpiralLab.Sirius3 许可证密钥，即可免费使用 RealLink2 代理服务器，无需额外购买。
- 电子邮件 · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> 未连接许可证密钥时，代理以试用模式运行 30 分钟。

[代理服务器许可协议全文](LICENSE.zhCN.md)

## 快速入门

在 `127.0.0.1:1883` 启动 MQTT 5 测试代理。

在 .NET 8+ 控制台项目中引用 NuGet 包或项目 `SpiralLab.RealLink2`，将下列代码放入 `Program.cs`。

请选择无保留值的主题，每个客户端使用唯一 ID。

[RealLink2 代理服务器](BROKER.zhCN.md) · NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`

本例使用 `RealLinkMqttConfig` 直接连接。传给 `RealLinkFactory.Create(config)` 的配置决定可用功能。

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        var config = new RealLinkMqttConfig { ClientId = "axis-hmi", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        const string topic = "equipment/axis/0/speed";
        var received = new TaskCompletionSource<TopicValue>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic && client.TryRead(topic, out var value))
                received.TrySetResult(value);
            return Task.CompletedTask;
        };

        await client.ConnectAsync();
        await client.SubscribeAsync(new[] { "equipment/axis/+/speed", "equipment/vision/#" });
        await client.PublishAsync(topic, 12.5);
        var sample = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine($"{sample.ReceivedAt:u}  {sample.ReadJson<double>()}");
    }
}
```

`PublishAsync` 完成时订阅者可能还未收到消息。`TryRead` 仅读取本地缓存，无数据时返回 `false`，有数据也可能过期（脏读）。请检查 `ReceivedAt` 或设置有效期。

[管理多个主题](API.zhCN.md#topics) · [.NET / Native C API](API.zhCN.md) · [载荷大小](API.zhCN.md#payload-size) · [Sampled](API.zhCN.md#sampled-loop)

<a id="flow"></a>

## MQTT 通信流程

### 订阅 · 发布 · 读取最新值

```mermaid
sequenceDiagram
    participant A as 发布者
    participant M as MQTT 代理
    participant B as 订阅者
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: 更新缓存后调用 OnMessageReceivedAsync
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### 请求与回复

```mermaid
sequenceDiagram
    participant A as 请求方
    participant M as MQTT 代理
    participant B as 响应方
    B->>M: 订阅请求主题
    A->>M: 按需订阅回复主题
    A->>M: RequestAsync / Request
    M->>B: 请求、回复主题和关联数据
    B->>M: ReplyAsync / Reply
    M-->>A: 回传相同的关联数据
```

[RequestAsync / ReplyAsync](API.zhCN.md#request-example)

## 支持的运行环境

| 组件 | 支持的运行环境 |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder | Windows Win32 / Win64x · DLL |
| [C](demos/CApp/main.c) · [Python](demos/PythonApp/main.py) · [Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 · `RealLinkClient` |
| Web | HTTP → ASP.NET Core → MQTT |

[选择示例使用的 .NET 版本](DEMOS.zhCN.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

<a id="examples"></a>

## 各平台示例

- [C# · 控制台 (.NET 8+)](DEMOS.zhCN.md#platform-console) · [VB.NET · 控制台 (.NET 8+)](DEMOS.zhCN.md#platform-vb) · [WinForms · C#](DEMOS.zhCN.md#platform-winforms)
- [WPF · C#](DEMOS.zhCN.md#platform-wpf) · [Windows 服务 · .NET Worker](DEMOS.zhCN.md#platform-service) · [MSVC C++ · 控制台](DEMOS.zhCN.md#platform-cpp)
- [MFC · C++](DEMOS.zhCN.md#platform-mfc) · [C++Builder · VCL](DEMOS.zhCN.md#platform-builder) · [C17 · Windows](DEMOS.zhCN.md#platform-c)
- [Python 3 · ctypes](DEMOS.zhCN.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.zhCN.md#platform-delphi) · [网页 · ASP.NET Core + JavaScript](DEMOS.zhCN.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). 保留所有权利。
