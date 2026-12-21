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

Start with [CApp](demos/default/CApp/main.c) or [CppApp](demos/default/CppApp/CppApp.cpp). Compare the start, stop and reset hooks in the launcher guide. [Module lifecycle](LAUNCHER.md#native-modules)

Launcher manages all registered modules in one list. Drag the first column to set the start order.

Drag the first column to order modules in one list. Launcher starts enabled entries from top to bottom and stops them in reverse, even for a selection. Reset and debugging require `ModuleHost`.

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## Run a simulated machine

Start with the subscriptions in `hmi/Program.cs`. Follow `control/cmd` in `hmi/OperatorWindow.xaml.cs`. `Controller.cs` checks the request and assigns work. `Device.cs` returns a result with the same ID. The HMI reads `state` to refresh the screen.

No hardware is needed. The HMI sends requests. The controller checks the device replies and chooses the next step. Try **5 wafers** on the EFEM first.

Each example contains its own source code. To copy just the EFEM, keep `demos/example_efem/` and `SpiralLab.RealLink2.CApi/` under the same root. The C++ project uses the headers and libraries in the second folder.

1. Open one solution below in Visual Studio. Build **Debug / x64** with .NET 9 and MSVC v143 C++ tools. Each machine has its own project outside the default demos.
2. Start the broker. In Launcher select `bin/Debug/projects` as the projects folder. Choose the project in the table, click **Detect modules** and register one executable per folder.
3. Choose **either C# or C++** for the axis. For example, `net9.0/motion.exe` and `x64/motion.exe` under `efem/modules/efem_motion/` use the same ID and topics. Choose .NET 9 for the other modules. Register devices first, then the controller and HMI. Click **Equipment Start**.
4. On the HMI click **Connect → Home**. When the axis shows **Referenced**, select a recipe and click **Start**. Use **Stop** to pause and **Resume** to continue. **Warning** shows a warning. **Fault** stops the process. After a fault or completed batch, use **Reset → Home**.

| Project and solution | Axis | What to look for |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | Transfer wafers between two load ports via a notch aligner. |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | Align, virtually mark and read a serial. Part 4 has low contrast. |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | Follow five stations from loading to discharge. Three wide parts are diverted. |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | A simulated host talks to a local HSMS gateway. Check SVID 101 and CEID 1001. |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | Watch three wafers enter the chamber and return to their original slots. [GEM300](GATEWAY_GEM300.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | Both cameras send images. Find a dark line on panel 3 and a bright spot on panel 6. |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | A Modbus TCP gateway reads HR0–HR2 on a simulated PLC. Part 4 has low pressure. |

<a id="gem-start"></a>

For GEM, select **Home → Remote → Host start**. The HMI must show **Online Remote**. After the gateway accepts `S2F41 START` with `S2F42 / HCACK 0`, the simulated host publishes `{"Id":"d01","Name":"START","HCACK":0}` to `equipment/gem_equipment/01/gem/remote/start` without Retain. The controller checks the pending ID and machine conditions before moving. Reconnecting the host restores **Online Local**.

The GEM panel separates communication, control authority and processing. The sample host reads SVIDs 105, 106 and 107 through `S1F3 → S1F4`. During a remote run it shows `Communicating / Online Remote / Executing`.

See the project’s `topics.csv`. For EFEM, subscribe to `equipment/efem/01/#`. Use a fresh Id for each command and leave Retain off. The axis stops after 350 ms without a new setpoint. This simulator cannot replace machine safety controls.

GEM and PLC use local TCP ports 15501 and 15502 respectively. Copy all subfolders of a regular build. To deploy one executable plus editable JSON and CSV files on Windows x64, publish as shown below. The .NET 9 runtime is required.

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## Inspect a wafer

Inspect a simulated 300 mm wafer without hardware. **Motion** moves the stage and decides pass or fail. **Vision** classifies each die. The **HMI** sends operator requests and displays results accepted by Motion.

1. Build [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln) and start Broker. This solution creates a separate `wafer_inspection` project.
2. Set the Launcher projects folder to `bin/Debug/projects`. Choose `wafer_inspection` and **Detect modules**. Pick one executable per folder. The example below uses .NET 9.
3. Register `vision` → `motion` → `hmi` in this order and click **Equipment Start**. On the HMI, click **Connect**. When **CAM 01 / Online** appears, click **Start**.

Build with **Debug / x64**. Choose one `motion` executable in Launcher. [C#](demos/example_wafer_inspection/motion/Program.cs) and [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp) use the same ID, commands, inspection map and bin counts. Keep the same `vision` and `hmi` modules for either choice.

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop** keeps the map. **Resume** continues with the next unchecked die. After stopping, **Reset** returns the stage to the origin and clears the map and counters. For manual control, switch on **Chuck vacuum** before **Clamp**. Release them in reverse order.

Turn on **Low light** for an amber lamp and warning W201. Inspection continues. During a scan, click **Simulate camera fault** to skip one reply. After 1.5 seconds, check the red lamp and E201. Press **Reset** to recover.

The number on each die is its bin. The sample finishes with 221 dies. Bin 1 has 199 good dies, bin 2 has 10 scratches, bin 3 has 7 particles and bin 4 has 5 chipped dies. Hover over a die to see its row and column.

Subscribe to `equipment/wafer_inspection/01/#` in Broker. Send `{"Id":"run01","Name":"Start"}` to `control/cmd` and check `control/ack` for acceptance. Use a fresh ID each time and leave Retain off. Motion matches the capture IDs in `vision/trigger` and `vision/result`, updates `state` and publishes the final map and `BinCounts` on `inspection/result`.

If the camera times out, look for a `vision/result` with the same capture ID as `vision/trigger`. Compare timestamps in the `motion` and `vision` logs in Launcher. [Trigger capture and offline playback](BROKER.md#trace) · [Highlighting several modules in the log](LAUNCHER.md#log-filter)

The first build copies [topics.csv](demos/example_wafer_inspection/topics.csv) for the Launcher topic editor. Edit [Inspection.cs](demos/example_wafer_inspection/Inspection.cs) for the message format, [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs) for control rules and [InspectAsync](demos/example_wafer_inspection/vision/Program.cs) for the simulated camera.

<a id="motion-demo"></a>

## Move a simulated X axis

In the desktop demos, choose Connect → Subscribe → Request. CSharpServiceApp returns its status on serviceApp/request. For a move, choose Publish and match the command ID on motion/x/result. MFCApp.cpp calls the C API directly.

1. Start the broker, then run **CSharpServiceApp**. It simulates a move from zero without connecting to hardware.

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. Open **WinFormsApp**, **VbApp**, **WpfApp**, **MFCApp** or **CppBuilderApp**. Select **Connect** and **Subscribe** to receive state, position and result before sending anything.
3. Leave the target at 100 and press **Publish** once. Each move needs a new ID. Leave Retain off. The example below uses `m01`.

```json
{"id":"m01","command":"Move","position":100}
```

In Broker, find the actual command ID in [Transactions](BROKER.md#sessions). After the position reaches 100, look for `Completed` with that ID on `motion/x/result`. If the command times out, compare client reconnect times with the Launcher log before taking further action.

```mermaid
sequenceDiagram
    participant App as WinFormsApp
    participant Broker
    participant Service as CSharpServiceApp
    App->>Broker: motion/x/cmd · Move 100 (m01)
    Broker->>Service: Move 100 (m01)
    Service->>Broker: Moving
    Broker->>App: motion/x/state · Moving
    Service->>Broker: 25.0
    Broker->>App: motion/x/position · 25.0
    Service->>Broker: 60.0
    Broker->>App: motion/x/position · 60.0
    Service->>Broker: 100.0
    Broker->>App: motion/x/position · 100.0
    Service->>Broker: Ready
    Broker->>App: motion/x/state · Ready
    Service->>Broker: Completed (m01)
    Broker->>App: motion/x/result · Completed (m01)
```

With **Auto read** enabled, the screen checks the latest values every 100 ms. To check once, click **Read**. Look for `Completed` with the ID you sent. `Ready` alone does not identify a move.

```json
{"id":"m01","status":"Completed","position":100.0}
```

Each read returns the last locally received value and can skip intermediate positions. Use the broker’s traffic history to see every step of this example. A second command during motion returns `Busy`. An invalid target outside 0–1000 returns `Rejected`. If you lose the connection, check the axis before sending another command.

Use **CSharpWebApp** at `http://127.0.0.1:5080` for the same test. **Send request** on `serviceApp/request` asks for the service status with a three-second timeout. It works during a move. Follow `motion/x/result` separately for completion.

[API · How the four topics work](API.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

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
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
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
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

To keep a demo run separate from other projects, select **New…** while the broker is stopped and create an empty project named `demo`.

If you already have a project with useful sample topics and retained values, choose **Copy an existing project**.

On later runs you can select and start that project from PowerShell.

The name passed to `--project` is the project folder name. [Project setup](BROKER.md#project-databases)

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

Select a topic in **Topics** to inspect the latest raw and formatted JSON payload. Use **Traffic** for individual publishes. Both tables support sorting and column resizing.

<a id="native-json"></a>

## Try JSON in C and C++

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.md)

1. Build `CApp` and `CppApp` in the same configuration. Start the broker at `127.0.0.1:1883`. Subscribe to `cApp/ready` and `cppApp/ready` in a test client.
2. Start CppApp, then CApp. No arguments are required. In Launcher, place CppApp above CApp.

Before entering its loop, CApp sends {"id":7} to cppApp/check and waits up to 500 ms. CppApp replies with {"ready":true}. If it is absent, the loop still runs.

**RealLink2 Broker**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

The ready topics use rl2_mqtt_json_encode and rl2_mqtt_json_decode. Use rl2_mqtt_json_dump to format a copy when needed.

With Sampled, register JSON topics such as `cApp/ready` in `directPublishTopics` or `direct_publish_topics` and publish outside the loop. Reserve `writeTopics` and `write_topics` for numbers.

## Connect CSharpConsoleApp and CppApp

Use the two apps on one broker to check .NET and C++ delivery, local reads and request/reply. Start CppApp from Developer PowerShell at the repository root.

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Start CppApp first, then CSharpConsoleApp. The console publishes `b/test` on startup. CppApp echoes requests on `cppApp/request`. The .NET module replies on `consoleApp/request`.

## Client demos

| Demo | Try this |
| --- | --- |
| [CSharpServiceApp](#platform-service) | Subscribe to `motion/x/cmd` and `serviceApp/request` at startup. Publish progress as the move runs. Use `ReplyAsync` only for a separate short query. |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · Read local values with `TryRead` after receiving a message. The UI timer only changes how often the screen refreshes. |
| [MFCApp](#platform-mfc) | The receive callback keeps the latest state and result text. Read the numeric position with the SDK. The final zero in the publish call disables Retain. |
| [CppBuilderApp](#platform-builder) | Build for Win32 or Win64 in C++Builder XE4 or later. The project copies the matching DLL. |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.md#request-example) |

<a id="speed-demo"></a>

## Python and Delphi read the conveyor speed

Subscribe to equipment/demo/+/speed in the broker. Each app publishes 12.5 mm/s without Retain and reads its own local sample with rl2_mqtt_try_read. Change the port in Launcher.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Demo | How to run |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Use Python 3 on Windows. Standard-library `ctypes` loads the Release DLL for the Python process architecture. |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | Open the DPR in RAD Studio, target Win32 or Win64 and place the matching Release DLL beside the EXE. [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas) declares the C functions. |

Run from the repository root in Developer PowerShell. For 32-bit processes build with `/p:Platform=Win32` and use `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`. The x64 DLL is `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`.

```powershell
python demos/default/PythonApp/main.py
```

## Sampled in C, C++ and C#

Send 12.5 to the input. Check for 25 on the output. The loop reads a local value, and a worker publishes the latest result.

| Sampled example | Read a number | Publish a number |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Start CApp, CppApp or CSharpConsoleApp. Subscribe to `equipment/+/sequence/output`. Send `12.5` once without Retain to the matching input. Expect repeated `25` until the input is 250 ms old.

The loop processes local samples and calls `Sleep(1)` or `Thread.Sleep(1)` after each pass. Only the MQTT worker checks outputs every 10 ms. The worker may skip intermediate values.

A wafer inspection station measures two radii in mm. Send 75 to input and read a diameter of 150 on output. The second axis uses input2 and output2. Send 37 to count. The remaining topic shows 63 wafers left in the batch of 100.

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

[EXE and .NET DLL modules](LAUNCHER.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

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

[Compare .NET and C++](DEMOS.md#connect-csharpconsoleapp-and-cppapp) · [Compare C, Python and Delphi](#speed-demo)

<a id="platform-console"></a>

<details>
<summary>C# · Console (.NET 8+)</summary>

Use this as `Program.cs`. The client waits up to five seconds for the first delivery. [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) also uses `IMqtt` for Sampled I/O.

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

[Program.vb](demos/default/VbApp/Program.vb) · [Form1.vb](demos/default/VbApp/Form1.vb) · [Form1.Designer.vb](demos/default/VbApp/Form1.Designer.vb)

[Connect → Subscribe → Publish](#motion-demo)

```vbnet
Await client.ConnectAsync()
Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result"})

Dim id As String = Guid.NewGuid().ToString("N")
Dim move = New With {.id = id, .command = "Move", .position = 100}
client.Topics.Forget("motion/x/result")
Await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce)
```

Read local values with `TryRead` after receiving a message. The UI timer only changes how often the screen refreshes.

```vbnet
Dim value As TopicValue = Nothing
If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[Program.cs](demos/default/WinFormsApp/Program.cs) · [Form1.cs](demos/default/WinFormsApp/Form1.cs) · [Form1.Designer.cs](demos/default/WinFormsApp/Form1.Designer.cs)

[Connect → Subscribe → Publish](#motion-demo)

```csharp
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });

string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Read local values with `TryRead` after receiving a message. The UI timer only changes how often the screen refreshes.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[Program.cs](demos/default/WpfApp/Program.cs) · [MainWindow.xaml](demos/default/WpfApp/MainWindow.xaml) · [MainWindow.xaml.cs](demos/default/WpfApp/MainWindow.xaml.cs)

[Connect → Subscribe → Publish](#platform-winforms) · Read local values with `TryRead` after receiving a message. The UI timer only changes how often the screen refreshes.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

With **Auto read** enabled, the screen checks the latest values every 100 ms. To check once, click **Read**. Look for `Completed` with the ID you sent. `Ready` alone does not identify a move.

</details>

<a id="platform-service"></a>

<details>
<summary>Windows Service · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

Subscribe to `motion/x/cmd` and `serviceApp/request` at startup. Publish progress as the move runs. Use `ReplyAsync` only for a separate short query.

```csharp
await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
```

```csharp
await PublishAsync("motion/x/result", new { id, status = "Completed", position = target },
    Qos, cancellationToken: token);
```

[motion/x/cmd → motion/x/result](#motion-demo)

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · Console</summary>

C and C++ share `reallink2_c.h` and the same UTF-8 C API.

MSVC links the matching import library.

C++Builder resolves the functions with `GetProcAddress`.

For lifecycle callbacks use `rl2_module_host_run`. For a direct connection use `rl2_mqtt_connect`. Release the handle with `rl2_mqtt_destroy` when all operations finish. [CppApp](demos/default/CppApp/CppApp.cpp)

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

[MFCApp.cpp](demos/default/MFCApp/MFCApp.cpp) · [MFCApp.vcxproj](demos/default/MFCApp/MFCApp.vcxproj)

The receive callback keeps the latest state and result text. Read the numeric position with the SDK. The final zero in the publish call disables Retain.

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

Leave the target at 100 and press **Publish** once. Each move needs a new ID. Leave Retain off. The example below uses `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

Build for Win32 or Win64 in C++Builder XE4 or later. The project copies the matching DLL. The receive callback keeps the latest state and result text. Read the numeric position with the SDK. The final zero in the publish call disables Retain.

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

Leave the target at 100 and press **Publish** once. Each move needs a new ID. Leave Retain off. The example below uses `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Include [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) and link the matching import library. The connected callback queues a subscription and a publish. The main thread waits for a delivery before releasing the client. [CApp](demos/default/CApp/main.c)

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

[main.py](demos/default/PythonApp/main.py) · [reallink.py](demos/default/PythonApp/reallink.py)

The following lines run after connection. The full example connects, checks each return value, waits up to five seconds for delivery and disconnects on Stop.

```python
speed = ct.c_double()
if api.rl2_mqtt_subscribe(client, topic, 1, 0):
    if api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        deadline = time.monotonic() + 5
        while time.monotonic() < deadline:
            if api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
                print(speed.value)
                break
            time.sleep(0.01)
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

[DelphiApp.dpr](demos/default/DelphiApp/DelphiApp.dpr) · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)

The following lines run after connection. The full example connects, checks each return value, waits up to five seconds for delivery and disconnects on Stop.

```pascal
if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
Deadline := GetTickCount64 + 5000;
while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
begin
  if GetTickCount64 >= Deadline then Exit;
  Sleep(10);
end;
Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

Use **CSharpWebApp** at `http://127.0.0.1:5080` for the same test. **Send request** on `serviceApp/request` asks for the service status with a three-second timeout. It works during a move. Follow `motion/x/result` separately for completion.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
