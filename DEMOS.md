# RealLink2 demos

[한국어](DEMOS.koKR.md) · [简体中文](DEMOS.zhCN.md) · [日本語](DEMOS.jaJP.md) · [Deutsch](DEMOS.deDE.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.md) · [Broker](BROKER.md) · [Launcher](LAUNCHER.md) · [.NET / Native C API](API.md)

A module is one program that does one job. The broker carries messages. Launcher starts and stops the programs.

## Start here

Select a demo in Visual Studio. C and C++ use the matching DLL and import library under `SpiralLab.RealLink2.CApi/lib/x64` or `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp requires MFC for v143.

Download the Windows x64 installer for RealLink2 Broker and Launcher from [GitHub Releases](https://github.com/labspiral/reallink2/releases).

Server and Launcher are both selected by default.

Clear either box to install only the other component.

Install the .NET 10 Desktop Runtime and ASP.NET Core 10 Runtime (x64) first.

Use an isolated test network because the broker allows anonymous, unencrypted TCP connections.

Build the demos. In Launcher settings, set the projects root to `bin/<Debug|Release>/projects`, select `default` and use **Detect modules**.

Select the modules you want and click **Save**. To find an executable, select its entry and click **Open module folder**.

Check the MQTT column for the connection status. A running program may still be offline.

<details>
<summary>Where are the programs?</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/net9.0/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/net9.0/ModbusGatewayApp.exe
  modules/AdsGatewayApp/net9.0/AdsGatewayApp.exe
  modules/S7GatewayApp/net9.0/S7GatewayApp.exe
  modules/FinsGatewayApp/net9.0/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/net9.0/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/net9.0/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/net9.0/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  modules/CSharpServiceApp/net9.0-windows/CSharpServiceApp.exe
  modules/VbApp/net9.0-windows/VbApp.exe
  modules/CSharpWebApp/net9.0/CSharpWebApp.exe
  modules/WinFormsApp/net9.0-windows/WinFormsApp.exe
  modules/WpfApp/net9.0-windows/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

Start with [CApp](demos/CApp/main.c) or [CppApp](demos/CppApp/CppApp.cpp). Compare the start, stop and reset hooks in the launcher guide. [Module lifecycle](LAUNCHER.md#native-modules)

Launcher manages all registered modules in one list. Drag the first column to set the start order.

Drag the first column to order modules in one list. Launcher starts enabled entries from top to bottom and stops them in reverse, even for a selection. Reset and debugging require `ModuleHost`.

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="demo-framework"></a>

## Choose a .NET target for the demos

The client and gateway packages support all four targets. The demos use .NET 9 by default. To choose another version, run PowerShell from the folder containing `reallink2.sln`.

In Visual Studio, select the target next to the Start button. On the command line, use `-f` to select one target. For WinForms, WPF and the Windows service, use `-f net9.0-windows` for .NET 9. The .NET 10 target is available with SDK 10 or later.

| Target | `-f` | Demos |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | All 14 |
| .NET Framework 4.8.1 | `net481` | 13 without CSharpWebApp |

### Build the console demo

Install the .NET Framework 4.8.1 targeting pack on Windows. `CSharpWebApp` uses ASP.NET Core and requires .NET 8, 9 or 10.

```powershell
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

Start the broker on `127.0.0.1:1883` and run `CSharpConsoleApp`. From a connected test client, publish the number `12.5` to `equipment/console/sequence/input`. Look for `25` on `equipment/console/sequence/output`.

### Check a gateway without a PLC

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.` means the settings and mapping files are valid. This check does not connect to a device.

In Launcher, set the projects root to `bin/Release/projects`. In Detect modules, select one build per module. The examples use .NET 9.

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## Start the broker

Open **Settings → General → Language** and save to change the interface immediately.

All projects share the setting.

The instructions below use English labels.

To test without a separate app, open two [test client tabs](BROKER.md#test-client), subscribe to `test/#` in the first and publish to `test/value` in the second.

Closing the window sends it to the tray.

Use **Exit → Exit server** in the tray menu to stop the server.

Run the server, choose a **Project** beside **Start broker**, then start the broker. The demos use `127.0.0.1:1883` unless you set another endpoint in the demo.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

To keep a demo run separate from other projects, select **New…** while the broker is stopped and create an empty project named `demo`.

If you already have a project with useful sample topics and retained values, choose **Copy an existing project**.

On later runs you can select and start that project from PowerShell.

The name passed to `--project` is the project folder name. [Project setup](BROKER.md#project-databases)

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

Select a topic in **Topic monitor** to inspect the latest raw and formatted JSON payload. Use **Traffic** for individual publishes. Both tables support sorting and column resizing.

<a id="native-json"></a>

## Try JSON in C and C++

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.md)

1. Build `CApp` and `CppApp` in the same configuration. Start the broker at `127.0.0.1:1883`. Subscribe to `cApp/ready` and `cppApp/ready` in a test client.
2. Start `CppApp.exe` first. In a second terminal open the CApp output folder and run the command below.

```powershell
.\CApp.exe --check-json
```

CApp sends `{"id":7}` to `cppApp/check`. CppApp answers in its callback. CApp waits up to two seconds before starting the loop. Press Ctrl+C in each terminal to stop.

**RealLink2 Broker**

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

Open [main.c](demos/CApp/main.c). Both apps use the same `from` and `value` fields. `rl2_mqtt_json_encode` packs them into JSON. `rl2_mqtt_json_decode` reads them back. CApp prints the original reply first, then uses `rl2_mqtt_json_dump` to indent a copy for display.

With Sampled, register JSON topics such as `cApp/ready` in `directPublishTopics` or `direct_publish_topics` and publish outside the loop. Reserve `writeTopics` and `write_topics` for numbers.

## Connect CSharpConsoleApp and CppApp

Use the two apps on one broker to check .NET and C++ delivery, local reads and request/reply. Start CppApp from Developer PowerShell at the repository root.

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Start CppApp first, then CSharpConsoleApp. The console publishes `b/test` on startup. CppApp echoes requests on `cppApp/request`. The .NET module replies on `consoleApp/request`.

## Client demos

| Demo | Try this |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp) and [WpfApp](demos/WpfApp) | Connect both. Select **Write value** in one window and **Read value** in the other to inspect `a/test`. Use **Request WPF** or **Request WinForms** to exercise request and reply. Select a log row for its JSON detail. |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | Connect MFCApp and WinFormsApp. Write a value to `a/test` in MFCApp, read it in WinFormsApp, then select **Request WinForms** in MFCApp to check the reply. |
| [CSharpWebApp](demos/CSharpWebApp) | Open `http://127.0.0.1:5080`, connect and subscribe to `equipment/#`. Write the sample JSON, then use **Read value** to inspect the exact topic entered in the form. Start CSharpConsoleApp and choose **Send request** on `consoleApp/request`. The web demo waits up to three seconds for `ReplyAsync`. A timeout leaves the outcome unknown. Check the module log before retrying. |
| [CSharpServiceApp](demos/CSharpServiceApp) | Run as a console host or a Windows service. It responds on `serviceApp/request`. See the optional Windows Event Log setup in [Program.cs](demos/CSharpServiceApp/Program.cs). |
| [CppBuilderApp](demos/CppBuilderApp) | Open `CppBuilderApp.cbproj` in C++Builder XE4 or later. Build for Win32 or Win64. The project copies the matching DLL next to the EXE. Connect, write and read `a/test`, then use **Request Service** while CSharpServiceApp is running. |

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## One message in four languages

With the broker running, subscribe to `equipment/demo/+/speed` in RealLink2 Broker's test client.

Each demo publishes the JSON number `12.5` at QoS 1 without Retain and reads back its own topic.

Expect output such as `equipment/demo/PythonApp/speed = 12.5 mm/s`.

CApp, PythonApp and DelphiApp take the port as their first argument. For VbApp, set PortNo in Program.vb. The default port is 1883.

| Demo | How to run |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Use Python 3 on Windows. Standard-library `ctypes` loads the Release DLL for the Python process architecture. |
| [VbApp](demos/VbApp/Form1.vb) | WinForms · Connect → Write value → Read value · 12.5 mm/s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | Open the DPR in RAD Studio, target Win32 or Win64 and place the matching Release DLL beside the EXE. [RealLink2.pas](demos/DelphiApp/RealLink2.pas) declares the C functions. |

Run from the repository root in Developer PowerShell. For 32-bit processes build with `/p:Platform=Win32` and use `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`. The x64 DLL is `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`.

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0-windows --project demos/VbApp
```

## Sampled in C, C++ and C#

Send 12.5 to the input. Check for 25 on the output. The loop reads a local value, and a worker publishes the latest result.

| Sampled example | Read a number | Publish a number |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Start CApp without `--once`, CppApp or CSharpConsoleApp. Subscribe to `equipment/+/sequence/output`. Send `12.5` once without Retain to the matching input. Expect repeated `25` until the input is 250 ms old.

The loop processes local samples and calls `Sleep(1)` or `Thread.Sleep(1)` after each pass. Only the MQTT worker checks outputs every 10 ms. The worker may skip intermediate values.

| App | Input topic | Output topic |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

Send `4.5` to `input2` and watch `output2` for `9`. Subscribe to `equipment/+/sequence/+` to see both pairs.

Use the same prefix for each pair. `run_cycle` (C/C++) and `RunCycleAsync` (C#) read the three numeric samples. `count` accepts whole numbers from 0 to 100. Ordinary MQTT callbacks handle exact JSON booleans and UTF-8 text.

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

Subscribe to `equipment/+/sequence/cycleHz`. Each running module reports cycles divided by elapsed seconds about once a second, even without input. The value excludes reset waits and varies with processing and scheduling.

To compare CApp, CppApp and CSharpConsoleApp, wait for each to publish once. Search for `equipment/+/sequence/cycleHz` in the broker and click **+ Results**. The [Watch](BROKER.md#watch-list) shows one row per module. The numbers measure loop iterations per second, not MQTT messages per second.

## Choosing when to retain a value

Publish frequent samples with `RETAIN=0`. Use `RETAIN=1` for state that new subscribers need immediately, such as the current operating mode.

<a id="module-template"></a>

## Create a .NET module

Open `reallink2.sln` with the .NET 9 SDK and Visual Studio 2022 (17.12 or later). The .NET demos in `reallink2.sln` restore `SpiralLab.RealLink2` from NuGet.org. For a gateway, open its `.csproj` separately in the [gateway folder](https://github.com/labspiral/reallink2/tree/main/gateway). `SpiralLab.RealLink2.Gateway` also installs the client package. Each `.csproj` or `.vbproj` sets its own output path and package versions. `Version="1.*"` selects the latest stable RealLink2 1.x release.

Run these commands once in the demo repository to create your own `SensorApp` from the NuGet template.

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

Register `bin/publish/vision/SensorApp.exe` as `vision`. Start it, subscribe to `inspection/vision/result` and publish `42.25` to `inspection/vision/input`. Look for `fresh=true` in the JSON result within five seconds.

[EXE and .NET DLL modules](LAUNCHER.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[Logs](LAUNCHER.md#module-logs) — Use `client.Logger.LogInformation("Ready {Topic}", topic)` with `Microsoft.Extensions.Logging`.

Pass your own `ILogger` to `RealLinkFactory.Create(config, logger)` for standalone output.

Native clients use `rl2_log`.

Keep logging outside the control loop.

If the broker stops during a write, catch `IOException`.

Delivery is uncertain.

Reconnection restores subscriptions without replaying commands.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

A module created from the template logs the first published result and each reset. Pass `logger: logger` to `GatewayHost.RunModuleAsync` to collect the same diagnostics in a standalone custom gateway.

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.md#gateway-settings) — Map TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC, Modbus TCP and OPC UA data to MQTT topics and serve SECS/GEM requests in passive mode. [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

In **Gateways → New gateway**, choose an adapter, assign a unique module ID and select **Built-in** or **Custom EXE**.

For a custom process select the matching published executable.

Launcher passes its instance folder as argument 1.

Review the topics and save both tabs.

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.md) · [Modbus TCP](GATEWAY_MODBUS.md) · [OPC UA Client](GATEWAY_OPCUA.md) · [OPC UA Server](GATEWAY_OPCUASERVER.md) · [SECS/GEM](GATEWAY_SECSGEM.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.md) · [Siemens S7](GATEWAY_S7.md) · [Omron FINS/TCP](GATEWAY_FINS.md)

For a local demo choose shared memory in Launcher and use the same name as the broker, normally `reallink2`. For a direct run set `IsUseSharedMemory` in the configuration. Use TCP across Windows sessions. C++ · `config.is_use_shared_memory = TRUE;`

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only.

## Platform examples

Use a test broker at `127.0.0.1:1883` and topics with no retained values. Give each running copy of an example a distinct client ID.

- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- **Native Windows** examples use the [headers](SpiralLab.RealLink2.CApi/include) and the Release DLL matching the process. Use `SpiralLab.RealLink2.CApi.dll` for 64-bit and `SpiralLab.RealLink2.CApi32.dll` for 32-bit. Place it beside the executable, except for Python.

[Compare .NET and C++](DEMOS.md#connect-csharpconsoleapp-and-cppapp) · [Compare C, Python, VB.NET and Delphi](DEMOS.md#one-message-in-four-languages)

<a id="platform-console"></a>

<details>
<summary>C# · Console (.NET 8+)</summary>

Use this as `Program.cs`. The client waits up to five seconds for the first delivery. [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) also uses `IMqtt` for Sampled I/O.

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
<summary>VB.NET · WinForms</summary>

Open Form1.vb in the Visual Studio designer. Click Connect, then Write value. When Received shows 12.5, click Read value to see 12.5 mm/s. The MQTT callback queues messages and a timer updates the list every 100 ms. To try Request WinForms, connect WinFormsApp first.

[Program.vb](demos/VbApp/Program.vb) · [Form1.vb](demos/VbApp/Form1.vb) · [Form1.Designer.vb](demos/VbApp/Form1.Designer.vb)

```vb
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports SpiralLab.RealLink2

Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim config As New RealLinkMqttConfig With {
            .ClientId = "VbApp",
            .IsAutoReconnect = True,
            .IsUseSharedMemory = False,
            .SubscribeTopics = New String() {"a/test", "vbApp/request"}
        }
        Using client As IMqtt = RealLinkFactory.Create(config)
            client.Logger.LogInformation("Opening VbApp")
            Using window As New Form1(client)
                Application.Run(window)
            End Using
        End Using
    End Sub
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

Open [Form1.cs](demos/WinFormsApp/Form1.cs) in the Visual Studio designer to edit the controls. The parameterless constructor loads the layout. Main passes IMqtt at run time. Click Connect, then Write value. Once a/test arrives, click Read value to see 42.

In Form1.cs, the MQTT callback copies a preview into the window’s own queue. A Windows Forms Timer displays up to 32 entries every 100 ms. Requests are answered immediately, without waiting for the display. The excerpt shows the main calls.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public Form1()
{
    InitializeComponent();
}

public Form1(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, EventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

[Form1.Designer.cs](demos/WinFormsApp/Form1.Designer.cs) · [DemoLogEntry.cs](demos/Shared/DemoLogEntry.cs)

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

Open [MainWindow.xaml](demos/WpfApp/MainWindow.xaml) in the Visual Studio designer to edit the controls. The parameterless constructor loads the layout. Main passes IMqtt at run time. Click Connect, then Write value. Once a/test arrives, click Read value to see 42.

In [MainWindow.xaml.cs](demos/WpfApp/MainWindow.xaml.cs), the MQTT callback copies a preview into the window’s own queue. A DispatcherTimer displays up to 32 entries every 100 ms. Requests are answered immediately, without waiting for the display. The excerpt shows the main calls.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public MainWindow()
{
    InitializeComponent();
}

public MainWindow(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, RoutedEventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Windows Service · .NET Worker</summary>

Use the package references from [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj).

The first block is a standalone `Program.cs` for a console or Windows service host.

Start it first, then run the second block in another .NET 9 console app. [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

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
<summary>MSVC C++ · Console</summary>

C and C++ share `reallink2_c.h` and the same UTF-8 C API.

MSVC links the matching import library.

C++Builder resolves the functions with `GetProcAddress`.

For lifecycle callbacks use `rl2_module_host_run`. For a direct connection use `rl2_mqtt_connect`. Release the handle with `rl2_mqtt_destroy` when all operations finish. [CppApp](demos/CppApp/CppApp.cpp)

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

Use the [MFC project](demos/MFCApp/MFCApp.vcxproj) and its [dialog resource](demos/MFCApp/resource.h).

This minimal dialog uses [DemoClient](demos/MFCApp/DemoClient.cpp), which subscribes to `a/test` on connect, copies deliveries and releases the client on destruction.

Place this class before `MFCApp` and create `SpeedDialog` in `InitInstance` in place of `MainDialog`. [MFC v143](DEMOS.md)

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

C and C++ share `reallink2_c.h` and the same UTF-8 C API. MSVC links the matching import library. C++Builder resolves the functions with `GetProcAddress`. [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include "RealLinkApi.h"

bool check_dll(HMODULE dll)
{
    RealLinkApi api;
    if (!api.load(dll)) return false;
    rl2_config config = { 0 };
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = api.create(&config);
    if (!client) return false;
    api.destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Include [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) and link the matching import library. The connected callback queues a subscription and a publish. The main thread waits for a delivery before releasing the client. [CApp](demos/CApp/main.c)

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

Save the script beside [reallink.py](demos/PythonApp/reallink.py) in `demos/PythonApp`. This local wrapper loads the Release DLL from `SpiralLab.RealLink2.CApi/lib/x64` or `SpiralLab.RealLink2.CApi/lib/Win32` according to the Python process architecture. [PythonApp](demos/PythonApp/main.py)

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

Put [RealLink2.pas](demos/DelphiApp/RealLink2.pas) next to this console `.dpr`. It declares the C functions and selects the DLL for your target. Keep both callbacks alive until `rl2_mqtt_destroy` returns. [DelphiApp](demos/DelphiApp/DelphiApp.dpr)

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
<summary>Web · ASP.NET Core + JavaScript</summary>

Run this module on a page served by the [ASP.NET Core gateway](demos/CSharpWebApp/Program.cs).

The browser calls the gateway over HTTP.

A 404 means the value has not arrived yet.

This example uses a dedicated gateway instance because disconnecting affects every browser tab sharing it. [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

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
