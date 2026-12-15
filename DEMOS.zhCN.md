# RealLink2 · 演示

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [日本語](DEMOS.jaJP.md) · [Deutsch](DEMOS.deDE.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.zhCN.md) · [.NET / Native C API](API.zhCN.md)

模块是负责一项工作的程序。代理传递消息。启动器负责启动和停止程序。

## 从这里开始

在 Visual Studio 中选择启动项目。

C 和 C++ 使用 `SpiralLab.RealLink2.CApi/lib/x64` 或 `SpiralLab.RealLink2.CApi/lib/Win32` 中的 DLL 和导入库。

MFCApp 需要 v143 的 MFC 组件。

从 [GitHub Releases](https://github.com/labspiral/reallink2/releases) 下载适用于 Windows x64 的 RealLink2 Broker 和 Launcher 一体化安装程序。

默认同时选择 Server 和 Launcher，取消勾选其中一个即可单独安装另一个。

请先安装 .NET 10 Desktop Runtime 和 ASP.NET Core 10 Runtime (x64)。

代理允许匿名明文 TCP 连接，请使用隔离的测试网络。

生成示例后，在启动器设置中将项目根目录设为 `bin/<Debug|Release>/projects`，选择 `default` 并点击**检测模块**。

勾选需要的模块并点击**保存**。要查看可执行文件的位置，请在列表中选中模块，然后点击**打开模块文件夹**。

程序运行后也可能尚未连接，请查看 MQTT 列确认连接状态。

<details>
<summary>程序在哪里？</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/ModbusGatewayApp.exe
  modules/AdsGatewayApp/AdsGatewayApp.exe
  modules/S7GatewayApp/S7GatewayApp.exe
  modules/FinsGatewayApp/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/CSharpConsoleApp.exe
  modules/CSharpServiceApp/CSharpServiceApp.exe
  modules/VbApp/VbApp.exe
  modules/CSharpWebApp/CSharpWebApp.exe
  modules/WinFormsApp/WinFormsApp.exe
  modules/WpfApp/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

请先查看 [CApp](demos/CApp/main.c) 或 [CppApp](demos/CppApp/CppApp.cpp)。启动器指南列出了启动、停止和重置函数。 [模块生命周期](LAUNCHER.zhCN.md#native-modules)

启动器在同一列表中管理已注册的模块。拖动第一列的序号即可调整启动顺序。

拖动第一列，在同一列表中调整模块顺序。启动器从上到下启动已启用的模块，按相反顺序停止。多选时也遵循此顺序。重置和调试需要 `ModuleHost`。

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="demo-framework"></a>

## 选择示例使用的 .NET 版本

客户端和网关包均支持以下四种环境。示例默认使用 .NET 9。如需切换版本，请在 `reallink2.sln` 所在的文件夹中打开 PowerShell。

在 Visual Studio 中，使用启动按钮旁的选项选择目标版本。在命令行中用 `-f` 指定版本。要用 .NET 9 运行 WinForms、WPF 和 Windows 服务，请使用 `-f net9.0-windows`。SDK 10 及以上版本还支持选择 .NET 10。

| 目标 | `-f` | 示例 |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | 全部 14 个 |
| .NET Framework 4.8.1 | `net481` | 除 CSharpWebApp 外的 13 个 |

### 编译控制台示例

在 Windows 上安装 .NET Framework 4.8.1 目标包。`CSharpWebApp` 使用 ASP.NET Core，请选择 .NET 8、9 或 10。

```powershell
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\verify\net481\projects\default\modules\CSharpConsoleApp\CSharpConsoleApp.exe
```

在 `127.0.0.1:1883` 启动代理，再运行 `CSharpConsoleApp`。用已连接的测试客户端向 `equipment/console/sequence/input` 发送数字 `12.5`。查看 `equipment/console/sequence/output`，值应为 `25`。

### 不连接 PLC 即可检查网关配置

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/verify/net8.0/projects/default/modules'
& "$modules/ModbusGatewayApp/ModbusGatewayApp.exe" --check
```

看到 `Offline check passed.` 表示配置文件和映射文件已通过检查。检查时不会连接设备。

在 Launcher 中选择目标版本输出目录下的 `projects` 文件夹。下文路径以默认的 .NET 9 为例。

默认的 .NET 9 示例与原生示例使用同一项目。其他 .NET 版本的生成结果单独保存在 `verify` 下。

- `net8.0` → `bin/Release/verify/net8.0/projects`
- `net9.0` → `bin/Release/projects`
- `net10.0` → `bin/Release/verify/net10.0/projects`
- `net481` → `bin/Release/verify/net481/projects`

## RealLink2 代理服务器 · `127.0.0.1:1883`

在仓库根目录的 Developer PowerShell 中执行。

代理停止时，点击“新建”创建空项目 `demo` 或复制现有项目，选择该项目后启动代理。

后续运行可用第二条命令直接启动。

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**设置 → 常规 → 语言 → 保存** · **项目 → 启动代理**

- **新建客户端 A → 连接** → `test/#` → **订阅**
- **新建客户端 B → 连接** → `test/value` → `{"value":12.5}` → **发布**
- **A → 已接收** · **主题监视器 → 载荷**
- **退出服务器** → 代理将停止，所有客户端的连接将断开。

<a id="native-json"></a>

## 用 C 和 C++ 收发 JSON

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.zhCN.md)

1. 用同一配置生成 `CApp` 和 `CppApp`。在 `127.0.0.1:1883` 启动代理。先用测试客户端订阅 `cApp/ready` 和 `cppApp/ready`。
2. 先运行 `CppApp.exe`。另开一个终端，进入 CApp 输出文件夹，运行下面的命令。

```powershell
.\CApp.exe --check-json
```

CApp 向 `cppApp/check` 发送 `{"id":7}`。CppApp 在回调中回答。CApp 在启动循环前最多等两秒。按 Ctrl+C 停止各程序。

**RealLink2 代理服务器**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
{
  "ready": true
}
```

打开 [main.c](demos/CApp/main.c)。两个程序共用 `from` 和 `value` 字段。用 `rl2_mqtt_json_encode` 把这两个值转成 JSON，再用 `rl2_mqtt_json_decode` 读回来。CApp 先显示原始回复，再用 `rl2_mqtt_json_dump` 显示带缩进的副本。

使用 Sampled 时，将 `cApp/ready` 等 JSON 主题加入 `directPublishTopics` 或 `direct_publish_topics`，在循环外发布。`writeTopics` 和 `write_topics` 仅用于数值。

## [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/CppApp/CppApp.cpp)

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

先启动 CppApp，再启动 CSharpConsoleApp。C# 启动时发布 `b/test`。C++ 原样回复 `cppApp/request` 的请求，C# 响应 `consoleApp/request`。

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
```

### 使用 C、C++ 和 C# 练习 Sampled

向输入发送 12.5，确认输出为 25。循环读取本地值，后台任务发布最新结果。

| Sampled 示例 | 读取数值 | 发布数值 |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

启动 CApp（不带 `--once`）、CppApp 或 CSharpConsoleApp。

订阅 `equipment/+/sequence/output`，向对应输入发送一次不保留的 `12.5`。

输入值在 250 ms 内有效，其间会重复输出 `25`。

每轮处理本地采样后调用 `Sleep(1)` 或 `Thread.Sleep(1)`。仅 MQTT 工作线程每 10 ms 检查输出，中间值可能被跳过。

| 演示 | 输入 | 输出 |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

向 `input2` 发送 `4.5`，在 `output2` 查看 `9`。订阅 `equipment/+/sequence/+` 即可查看两组输入和输出。

各组使用相同的应用前缀。

`run_cycle` (C/C++) 和 `RunCycleAsync` (C#) 读取三个数值采样。

`count` 仅接受 0 到 100 的整数。

普通 MQTT 回调处理 JSON 布尔值和 UTF-8 文本。

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

订阅 `equipment/+/sequence/cycleHz`。每个运行中的模块约每秒发送一次实际循环次数除以经过秒数的结果。无输入时也计数，排除重置等待时间。实际频率受处理时间和调度影响。

要比较 CApp、CppApp 和 CSharpConsoleApp 的运行频率，请等每个应用至少发布一次。在代理中搜索 `equipment/+/sequence/cycleHz`，点击 **+ 结果**。[监视](BROKER.zhCN.md#watch-list) 中每个应用占一行。数字表示每秒执行的循环次数，与每秒发送的 MQTT 消息数不同。

## Windows 和 Web 客户端

连接两个客户端。在一个窗口中点击 **Write value** 写入，在另一个窗口中点击 **Read value** 读取。选择日志行即可查看 JSON。

| 演示 | 操作 |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp) ↔ [WpfApp](demos/WpfApp) | 在 `a/test` 上交换数据。点击 **Request WPF** 或 **Request WinForms** 验证请求和回复。 |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | 同时连接 MFCApp 和 WinFormsApp。在 MFCApp 中向 `a/test` 写入，在 WinFormsApp 中读取，再在 MFCApp 中点击 **Request WinForms** 查看回复。 |
| [CSharpWebApp](demos/CSharpWebApp) | `http://127.0.0.1:5080` · 订阅 `equipment/#`，发送 JSON 后按完整主题名读取。 启动 CSharpConsoleApp，向 `consoleApp/request` 发送请求（**Send request**）。网页等待 `ReplyAsync` 回复 3 秒。超时后无法确定是否已处理，请先查看模块日志再重试。 |
| [CSharpServiceApp](demos/CSharpServiceApp) | 作为控制台或 Windows 服务运行，响应 `serviceApp/request`。 |
| [CppBuilderApp](demos/CppBuilderApp) ↔ CSharpServiceApp | 在 RAD Studio 中打开 `CppBuilderApp.cbproj`，读写 `a/test`，再点击 **Request Service** 请求服务回复。 |

```powershell
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## C · Python · VB.NET · Delphi

在测试客户端中订阅 `equipment/demo/+/speed`。每个示例都以 QoS 1、非保留方式发布 JSON 数值 `12.5`，并读回自己的消息。第一个参数可指定端口。

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| 演示 | 组件 |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/PythonApp/reallink.py) |
| [VbApp](demos/VbApp/Program.vb) | .NET 9 · `TryRead` · 5 s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/DelphiApp/RealLink2.pas) |

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0 --project demos/VbApp -- --once
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## 何时保留消息

定期发送的测量值使用 `RETAIN=0`。对于新订阅者需要立即获取的状态（如当前运行模式），使用 `RETAIN=1`。

<a id="module-template"></a>

## 创建 .NET 模块

安装 .NET 9 SDK 并使用 Visual Studio 2022 17.12 或更高版本打开 `reallink2.sln`。`reallink2.sln` 中的 .NET 示例从 NuGet.org 还原 `SpiralLab.RealLink2`。如需网关，请单独打开 [gateway 文件夹](https://github.com/labspiral/reallink2/tree/main/gateway)中对应的 `.csproj`。安装 `SpiralLab.RealLink2.Gateway` 时会自动安装客户端包。 每个项目都在自己的 `.csproj` 或 `.vbproj` 中设置输出路径和包版本。`Version="1.*"` 会选择 RealLink2 1.x 的最新稳定版。

在示例仓库根目录执行以下命令，即可用 NuGet 模板创建自己的 `SensorApp` 项目。

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

将 `bin/publish/vision/SensorApp.exe` 注册为 `vision` 并启动。订阅 `inspection/vision/result`，向 `inspection/vision/input` 发送数字 `42.25`。检查五秒内收到的 JSON 中 `fresh` 是否为 `true`。

[EXE 和 .NET DLL 模块](LAUNCHER.zhCN.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[日志](LAUNCHER.zhCN.md#module-logs) — 引用 `Microsoft.Extensions.Logging`，调用 `client.Logger.LogInformation("Ready {Topic}", topic)` 记录日志。

独立运行时，向 `RealLinkFactory.Create(config, logger)` 传入 `ILogger`。

原生程序使用 `rl2_log`。

请在控制循环外记录。 发布时代理停止请处理 `IOException`。

消息是否送达无法确认，重连后只恢复订阅，不重发命令。

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

用模板创建的模块记录首次发布结果和每次复位。单独运行自定义网关时，向 `GatewayHost.RunModuleAsync` 传入 `logger: logger` 即可获取相同的诊断信息。

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.zhCN.md#gateway-settings) — 将 TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC、Modbus TCP 和 OPC UA 数据映射到 MQTT 主题，并作为 SECS/GEM 被动服务器运行。 [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

在**网关 → 添加网关**中选择类型，填写唯一模块 ID，选择**内置**或**自定义 EXE**。

请选择对应类型的已发布程序。

启动器将实例目录作为第一个参数传入。

检查两个选项卡中的设置和主题后保存。

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.zhCN.md) · [Modbus TCP](GATEWAY_MODBUS.zhCN.md) · [OPC UA Client](GATEWAY_OPCUA.zhCN.md) · [OPC UA Server](GATEWAY_OPCUASERVER.zhCN.md) · [SECS/GEM](GATEWAY_SECSGEM.zhCN.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.zhCN.md) · [Siemens S7](GATEWAY_S7.zhCN.md) · [Omron FINS/TCP](GATEWAY_FINS.zhCN.md)

本机测试时，在启动器中选择共享内存，名称与代理一致，默认为 `reallink2`。直接运行时启用 `IsUseSharedMemory`。不同 Windows 会话之间使用 TCP。 C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 代理服务器](BROKER.zhCN.md)

按 F5 使用本地 JSON 和 CSV 启动网关模块。请先检查连接地址。使用 `--check` 仅进行离线检查。

## 各平台示例

- MQTT 5 · `127.0.0.1:1883` · [演示](DEMOS.zhCN.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- 在 Visual Studio 中选择启动项目。
  - C 和 C++ 使用 `SpiralLab.RealLink2.CApi/lib/x64` 或 `SpiralLab.RealLink2.CApi/lib/Win32` 中的 DLL 和导入库。
  - MFCApp 需要 v143 的 MFC 组件。

<a id="platform-console"></a>

<details>
<summary>C# · 控制台 (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "equipment/demo/csharp/speed";
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-csharp" });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        IMqtt mqtt = client;
        await client.StartAsync(timeout.Token);
        await mqtt.SubscribeAsync("equipment/demo/+/speed", cancellationToken: timeout.Token);
        await mqtt.PublishAsync(topic, 12.5, cancellationToken: timeout.Token);

        TopicValue sample;
        while (!mqtt.TryRead(topic, out sample))
            await Task.Delay(10, timeout.Token);

        Console.WriteLine(sample.Text);
        await client.StopAsync();
    }
}
```

</details>

<a id="platform-vb"></a>

<details>
<summary>VB.NET · 控制台 (.NET 8+)</summary>

[VbApp](demos/VbApp/Program.vb) · `ReadJson(Of Double)` → `Double`

```vbnet
Imports System
Imports System.Threading
Imports System.Threading.Tasks
Imports SpiralLab.RealLink2

Module Program
    Sub Main()
        RunAsync().GetAwaiter().GetResult()
    End Sub

    Private Async Function RunAsync() As Task
        Const topic As String = "equipment/demo/vb/speed"
        Using client As RealLinkClient = RealLinkFactory.Create(New RealLinkModuleConfig With {.ClientId = "guide-vb"})
            Using timeout As New CancellationTokenSource(TimeSpan.FromSeconds(5))
                Await client.StartAsync(timeout.Token)
                Await client.SubscribeAsync(topic, cancellationToken:=timeout.Token)
                Await client.PublishAsync(topic, 12.5, cancellationToken:=timeout.Token)

                Dim sample As TopicValue = Nothing
                While Not client.TryRead(topic, sample)
                    Await Task.Delay(10, timeout.Token)
                End While
                Console.WriteLine(sample.ReadJson(Of Double)())
            End Using
            Await client.StopAsync()
        End Using
    End Function
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[WinForms](demos/WinFormsApp/Form1.cs) · `using System;` · `using SpiralLab.RealLink2;`

在类中加入以下成员和 `writeButton`、`readButton` 两个按钮。在 `InitializeComponent();` 后调用一次 `SetupMqtt();`，写入后等待接收再读取。

```csharp
private readonly IMqtt client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-winforms" });
private const string Topic = "equipment/axis/0/speed";

private void SetupMqtt()
{
    writeButton.Enabled = false;
    Shown += async (sender, e) =>
    {
        try
        {
            await client.ConnectAsync();
            await client.SubscribeAsync(Topic);
            writeButton.Enabled = true;
        }
        catch (Exception ex) { Text = ex.Message; }
    };
    writeButton.Click += async (sender, e) =>
    {
        try { await client.PublishAsync(Topic, 12.5); }
        catch (Exception ex) { Text = ex.Message; }
    };
    readButton.Click += (sender, e) =>
    {
        Text = client.TryRead(Topic, out var sample) ? sample.Text : "Waiting...";
    };
    FormClosed += (sender, e) => client.Dispose();
}
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[WPF](demos/WpfApp/MainViewModel.cs) · `using System;` · `using SpiralLab.RealLink2;`

在类中加入以下成员和 `writeButton`、`readButton` 两个按钮。在 `InitializeComponent();` 后调用一次 `SetupMqtt();`，写入后等待接收再读取。

```csharp
private readonly IMqtt client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-wpf" });
private const string Topic = "equipment/axis/0/speed";

private void SetupMqtt()
{
    writeButton.IsEnabled = false;
    Loaded += async (sender, e) =>
    {
        try
        {
            await client.ConnectAsync();
            await client.SubscribeAsync(Topic);
            writeButton.IsEnabled = true;
        }
        catch (Exception ex) { Title = ex.Message; }
    };
    writeButton.Click += async (sender, e) =>
    {
        try { await client.PublishAsync(Topic, 12.5); }
        catch (Exception ex) { Title = ex.Message; }
    };
    readButton.Click += (sender, e) =>
    {
        Title = client.TryRead(Topic, out var sample) ? sample.Text : "Waiting...";
    };
    Closed += (sender, e) => client.Dispose();
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Windows 服务 · .NET Worker</summary>

先用第一个代码块启动服务，再在另一个 .NET 9 控制台中运行第二个代码块。 [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj) · [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

```csharp
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddWindowsService();
        builder.Services.AddHostedService<StatusWorker>();
        using var host = builder.Build();
        await host.RunAsync();
    }
}

public sealed class StatusWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-service", SubscribeTopics = new[] { "serviceApp/request" }, IsAutoReconnect = true });
        client.RequestReceivedAsync += e =>
            client.ReplyAsync(e.ApplicationMessage, new { ready = true });
        await ModuleHost.RunAsync(client, cancellationToken: stop);
    }
}
```

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        using var client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-hmi" });
        await client.ConnectAsync();
        var reply = await client.RequestAsync("serviceApp/request",
            new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
        Console.WriteLine(PayloadHelper.FromString(reply));
    }
}
```

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · 控制台</summary>

C 和 C++ 通过 `reallink2_c.h` 使用同一套 UTF-8 C API。

MSVC 链接对应的导入库，C++Builder 通过 `GetProcAddress` 加载函数。 需要启动和停止回调时调用 `rl2_module_host_run`，直接连接时使用 `rl2_mqtt_connect`。所有操作结束后用 `rl2_mqtt_destroy` 释放句柄。 [CppApp](demos/CppApp/CppApp.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

static int start(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    return rl2_mqtt_connect(client);
}

static int stop(void *context)
{
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int online(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

int main()
{
    rl2_config config = {};
    config.client_id = "guide-cpp";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_module_create(&config);
    if (!client) return 1;
    rl2_module hooks = {};
    hooks.context = client;
    hooks.on_starting = start;
    hooks.on_stopping = stop;
    hooks.is_connected = online;
    rl2_module_info info = { "default", {0}, "Inspection", config.client_id };
    int ok = rl2_module_host_run(&hooks, &info, NULL);
    rl2_mqtt_destroy(client);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-mfc"></a>

<details>
<summary>MFC · C++</summary>

在 `MFCApp` 之前放置以下类，在 `InitInstance` 中用 `SpeedDialog` 替换 `MainDialog`。 [MFCApp](demos/MFCApp/MFCApp.vcxproj) · [resource.h](demos/MFCApp/resource.h) · [DemoClient](demos/MFCApp/DemoClient.cpp) · [MFC v143](DEMOS.zhCN.md)

```cpp
#include <afxwin.h>
#include <afxdialogex.h>
#include <atlconv.h>
#include "DemoClient.h"
#include "resource.h"

class SpeedDialog : public CDialogEx
{
    DemoClient client{ rl2_config{ "guide-mfc", "127.0.0.1", 1883, 0, nullptr, 1 } };
public:
    SpeedDialog() : CDialogEx(IDD_MFCAPP) {}

    BOOL OnInitDialog() override
    {
        CDialogEx::OnInitDialog();
        GetDlgItem(IDC_REQUEST_WINFORMS)->ShowWindow(SW_HIDE);
        SetTimer(1, 100, nullptr);
        return TRUE;
    }
    afx_msg void OnTimer(UINT_PTR)
    {
        const bool ready = client.is_connected();
        GetDlgItem(IDC_WRITE_VALUE)->EnableWindow(ready);
        GetDlgItem(IDC_DISCONNECT)->EnableWindow(ready);
        SetDlgItemText(IDC_CONNECTION, ready ? L"Connected" : L"Disconnected");
    }

    afx_msg void OnConnect()
    {
        if (!client.connect()) AfxMessageBox(L"connect failed");
    }

    afx_msg void OnWrite()
    {
        if (!client.WriteValue()) AfxMessageBox(L"Check connection");
    }

    afx_msg void OnRead()
    {
        CStringA value;
        if (client.TryReadValue(value))
            SetDlgItemText(IDC_PAYLOAD, CA2W(value, CP_UTF8));
        else
            SetDlgItemText(IDC_PAYLOAD, L"Waiting...");
    }

    afx_msg void OnDisconnect() { client.disconnect(); }
    DECLARE_MESSAGE_MAP()
};

BEGIN_MESSAGE_MAP(SpeedDialog, CDialogEx)
    ON_WM_TIMER()
    ON_BN_CLICKED(IDC_CONNECT, &SpeedDialog::OnConnect)
    ON_BN_CLICKED(IDC_WRITE_VALUE, &SpeedDialog::OnWrite)
    ON_BN_CLICKED(IDC_READ_VALUE, &SpeedDialog::OnRead)
    ON_BN_CLICKED(IDC_DISCONNECT, &SpeedDialog::OnDisconnect)
END_MESSAGE_MAP()
```

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

C 和 C++ 通过 `reallink2_c.h` 使用同一套 UTF-8 C API。

MSVC 链接对应的导入库，C++Builder 通过 `GetProcAddress` 加载函数。 [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

bool check_dll(HMODULE dll)
{
    if (!dll) return false;
    auto create = (decltype(&rl2_mqtt_create))GetProcAddress(dll, "rl2_mqtt_create");
    auto destroy = (decltype(&rl2_mqtt_destroy))GetProcAddress(dll, "rl2_mqtt_destroy");
    if (!create || !destroy) return false;
    rl2_config config = {};
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = create(&config);
    if (!client) return false;
    destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

等待连接回调后再订阅。

在接收回调中复制数据，直到 `rl2_mqtt_destroy` 返回前都要保持回调有效。

演示等待 5 秒，失败时返回非零退出码。 [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/CApp/main.c)

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "equipment/demo/c/speed";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "12.5", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
    if (bytes <= 0) return;
    printf("%s = ", name);
    fwrite(data, 1, (size_t)bytes, stdout);
    putchar('\n');
    SetEvent(received);
}

int main(void)
{
    received = CreateEventW(NULL, TRUE, FALSE, NULL);
    if (!received) return 1;
    rl2_config config = {0};
    config.client_id = "guide-c";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_mqtt_create(&config);
    int ok = client && rl2_mqtt_set_callbacks(client, on_connected, on_message, client)
        && rl2_mqtt_connect(client)
        && WaitForSingleObject(received, 5000) == WAIT_OBJECT_0;
    if (client) rl2_mqtt_destroy(client);
    CloseHandle(received);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-python"></a>

<details>
<summary>Python 3 · ctypes</summary>

请放在同一目录 · [main.py](demos/PythonApp/main.py) + [reallink.py](demos/PythonApp/reallink.py) · `SpiralLab.RealLink2.CApi/lib/x64` / `SpiralLab.RealLink2.CApi/lib/Win32`

```python
import json
import queue
from reallink import Client

topic = "equipment/demo/python/speed"
inbox = queue.Queue(maxsize=1)

def on_message(name, payload):
    if name == topic and not inbox.full():
        inbox.put_nowait(payload)

client = Client("guide-python", 1883, on_message)
try:
    client.connect()
    client.subscribe("equipment/demo/+/speed")
    client.publish(topic, json.dumps(12.5))
    print(json.loads(inbox.get(timeout=5)))
finally:
    client.close()
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

请放在同一目录 · [DelphiApp.dpr](demos/DelphiApp/DelphiApp.dpr) + [RealLink2.pas](demos/DelphiApp/RealLink2.pas) + DLL. 等待连接回调后再订阅。

在接收回调中复制数据，直到 `rl2_mqtt_destroy` 返回前都要保持回调有效。

演示等待 5 秒，失败时返回非零退出码。

```pascal
program SpeedDemo;
{$APPTYPE CONSOLE}
uses Winapi.Windows, System.SysUtils, RealLink2;

var
  Client: Pointer;
  Config: TRealLinkModuleConfig;
  Received: THandle;
  Topic, Speed: UTF8String;
  Sample: array[0..63] of AnsiChar;

procedure OnConnected(Context: Pointer); cdecl;
begin
  if rl2_mqtt_subscribe(Context, PAnsiChar(Topic), 1, 0) <> 0 then
    rl2_mqtt_publish(Context, PAnsiChar(Topic), PAnsiChar(Speed), Length(Speed), 1, 0);
end;

procedure OnMessage(Name: PAnsiChar; Data: Pointer; Bytes: Integer;
  Context: Pointer); cdecl;
begin
  if (Bytes <= 0) or (Bytes >= SizeOf(Sample)) then Exit;
  if WaitForSingleObject(Received, 0) = WAIT_OBJECT_0 then Exit;
  Move(Data^, Sample[0], Bytes);
  Sample[Bytes] := #0;
  SetEvent(Received);
end;

begin
  Topic := 'equipment/demo/delphi/speed';
  Speed := '12.5';
  Received := CreateEvent(nil, True, False, nil);
  if Received = 0 then RaiseLastOSError;
  try
    Config := Default(TRealLinkModuleConfig);
    Config.ClientId := 'guide-delphi';
    Config.IsAutoReconnect := 1;
    Client := rl2_module_create(@Config);
    if Client = nil then raise Exception.Create('Client unavailable');
    if rl2_mqtt_set_callbacks(Client, OnConnected, OnMessage, Client) = 0 then
      raise Exception.Create('Callback registration failed');
    if rl2_mqtt_connect(Client) = 0 then raise Exception.Create('Connect failed');
    if WaitForSingleObject(Received, 5000) <> WAIT_OBJECT_0 then
      raise Exception.Create('Receive timed out');
    Writeln(string(UTF8String(PAnsiChar(@Sample[0]))));
  finally
    if Client <> nil then rl2_mqtt_destroy(Client);
    CloseHandle(Received);
  end;
end.
```

</details>

<a id="platform-web"></a>

<details>
<summary>网页 · ASP.NET Core + JavaScript</summary>

在网关提供的页面中运行。404 表示值尚未到达。断开连接会影响共享网关的所有标签页。 [ASP.NET Core](demos/CSharpWebApp/Program.cs) · [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

```javascript
async function send(method, path, body) {
    const response = await fetch("/api/" + path, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error(await response.text());
}

async function readSpeed(topic) {
    const url = "/api/value?topic=" + encodeURIComponent(topic);
    for (let i = 0; i < 50; i++) {
        const response = await fetch(url, { cache: "no-store" });
        if (response.ok) return (await response.json()).text;
        if (response.status !== 404) throw new Error(await response.text());
        await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error("Receive timed out");
}

const topic = "equipment/demo/web/speed";
await send("POST", "connect");
try {
    await send("POST", "watch", { filters: [topic] });
    await send("POST", "publish", { topic, payload: 12.5 });
    console.log(await readSpeed(topic));
    await send("DELETE", "watch?filter=" + encodeURIComponent(topic));
} finally {
    await send("POST", "disconnect");
}
```

</details>
