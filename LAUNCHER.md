# Managing modules in RealLink2 Launcher

[한국어](LAUNCHER.koKR.md) · [简体中文](LAUNCHER.zhCN.md) · [日本語](LAUNCHER.jaJP.md) · [Deutsch](LAUNCHER.deDE.md) · [Tiếng Việt](LAUNCHER.viVN.md) · [Español](LAUNCHER.esES.md)

[README](README.md) · [Broker](BROKER.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [Topic schema](#topic-schema) · [Gateway settings](#gateway-settings) · [.NET / Native C API](API.md)

RealLink2 Launcher (`SpiralLab.RealLink2.Launcher`) starts and stops programs called modules. It also shows their status and logs.

Download the Windows x64 installer for RealLink2 Broker and Launcher from [GitHub Releases](https://github.com/labspiral/reallink2/releases).

Server and Launcher are both selected by default.

Clear either box to install only the other component.

Install the .NET 10 Desktop Runtime and ASP.NET Core 10 Runtime (x64) first.

Use an isolated test network because the broker allows anonymous, unencrypted TCP connections.

Open **RealLink2 Launcher** from the desktop or the Windows Start menu. For the default installation path, you can also run this command.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## Start here

1. Start the RealLink2 broker. It forwards messages between apps.
2. Select `default`. Use **Detect modules** and add the demo `CApp`. If the list is empty, build the demo and check the project folder.
3. Select the `CApp` row and start it with the button below the list. Check both columns. The program should be running and MQTT should be connected.
4. In RealLink2 Broker look for `equipment/c/sequence/cycleHz`. Its value shows how many times the loop runs per second. Stop the selected row and watch the updates stop.

> Equipment Start runs all enabled modules. To start just a few, select them in the list and click Start.

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="RealLink2 Launcher icon"></a>

[![Five modules running with MQTT connected](https://github.com/user-attachments/assets/643f8960-a112-45c3-a75c-009048c4541c)](https://github.com/user-attachments/assets/643f8960-a112-45c3-a75c-009048c4541c)

<details>
<summary>Light theme after reset and stop</summary>

Each row shows the worker state and MQTT connection separately. After **Reset**, QualityService is ready to start in its existing process. After **Stop**, Vision-B has no PID.

[![Light theme after reset and stop](https://github.com/user-attachments/assets/0cbfe999-9ffd-45f2-b05c-7f64ebba704a)](https://github.com/user-attachments/assets/0cbfe999-9ffd-45f2-b05c-7f64ebba704a)

</details>

## Run an equipment project

1. Start the RealLink2 broker. In Launcher choose **New** or select a project. The last selection is restored without starting any modules. Broker projects and launcher projects can have different names.
2. For standard data exchange, open **Gateways**, select the adapter, review the MQTT address and device settings and save. Check the sample rows in **Mapping** before starting. Each gateway has a separate connection, JSON file and CSV. Restart that module to apply changes. A running module and a connected MQTT client do not establish that the device is online. Check message quality and timestamps.
3. For custom logic use **Add module**. Enter a unique ID and a path such as `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe` relative to the selected project root. A module in the project stays in its original folder, even if its folder name differs from the ID. Selecting an external module copies its entire publish folder into `modules/<ID>/`. Use a dedicated folder and trusted files. Removing an entry keeps the files. Stop the module before replacing them.
4. Drag a row by its first column or use the up and down arrows. Equipment Start runs enabled modules from top to bottom.

   Use ↑ and ↓ to move one row or Page Up and Page Down to move one page. Use Ctrl or Shift to select several rows. The lower buttons act only on those rows, in list order. Stop and reset run in reverse order. Reset and debugging require `ModuleHost`. When you switch to an empty project, choose **Detect modules** to scan its modules folder or cancel to leave the list empty. After switching projects, Shift-click the last row to select from the first row.

Stop all processes started by Launcher before changing which modules are enabled, adding, detecting, moving, deleting or updating modules, or editing gateways. You can still search, inspect and stop modules.

Open the arrow beside **Stop** to restart. Check the project, count and selected IDs before confirming stop or restart. Cancel leaves every module running as before.


   Only one Launcher runs per Windows user session. A second launch shows a notice and exits. Open the existing window from the tray. The default shared memory name is `reallink2`.

   The equipment buttons show progress immediately. Lime means all enabled modules are running, amber indicates partial operation or a module issue, and gray marks a stopped set. To remove several registrations, select the rows and use **Delete** below the list or press `Delete`. Review the IDs and confirm. Stop any launcher-owned processes in the selection first. Files are kept.

5. Stop managed processes before changing projects. Closing the window hides it in the tray. Confirm **Exit** from the tray to release managed processes in reverse order. Independently started applications stay open.

Under **Settings → General → Projects folder**, choose the parent of `RealLink1` and your other projects after stopping launched modules.

Launcher remembers the folder in its original `projects/launcher.json`.

No files move.

**Detect modules → Select all / Deselect all** changes the selection before registration.

```text
projects/
  launcher.json
  RealLink1/
    modules.json
    mqtt.json
    logging.json
    logs/
    topics.csv
    gateways/
      PLC01/melsec.json     PLC01/melsec.csv
      Modbus/modbus.json    Modbus/modbus.csv
      OpcUa/opcua.json      OpcUa/opcua.csv
      OpcUaServer/opcuaserver.json    OpcUaServer/opcuaserver.csv
      SecsGem/secsgem.json  SecsGem/secsgem.csv
    modules/
      WinFormsApp/net9.0-windows/WinFormsApp.exe
      CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
      Sensor/EquipmentModule.dll
      Modbus/GatewayApp.exe
```

Use a writable, access-controlled installation directory. Limit write access to trusted operators. RealLink2 Broker keeps SQLite and its logs separately under `db/<project>/`.

## Find out what happened first

1. Open **Alarms** to see current errors and warnings. For example, Vision losing a connection raises a warning. Waiting for a first manual connection does not.
2. **Acknowledge** records the time and leaves the module state unchanged. Recovery removes the alarm. If it returns, the count increases and a new acknowledgement is needed.
3. Open **Timeline** to compare state bars and changes across modules. Zoom with the wheel, drag sideways to move and choose **Live** for the latest minute. Select a point and choose **Logs** for the nearest entry in that module’s in-memory log or **Modules** for its row. A number below a bar groups events close together. Click the number to pause the view and step through the group in time order. Choose **Live** to resume.

For a camera warning, check the same module in [Broker’s client timeline](BROKER.md#sessions) for a reconnect near the alarm. If the connection held, compare `CaptureId` in the trigger and result.

Both tabs can open in separate windows. The timeline keeps the last 5,000 changes observed since you opened this project. Save a diagnostic ZIP before switching projects or closing Launcher to keep a copy.

## Update or restore a module

Stop all modules started by Launcher before updating.

1. Stop a module, for example `modules/Vision/Vision.exe`. Select its row alone and click the **Update module** icon below the list. The module needs its own folder. Built-in gateways are excluded.
2. Select a trusted ZIP. You should see `Vision.exe` and its dependencies at the root. Use ZIP for .NET app hosts. A standalone executable or a module DLL can also be replaced by a single file of the same name.
3. Check the versions and platform in **Preview**. When you confirm, Launcher backs up the existing folder under `backups/Vision/` in this project. ZIP replaces local settings in the module folder too. The module remains stopped.
4. To go back, select a copy under **Restore backup**, preview it and confirm. Launcher also saves the folder it replaces during a restore.

## Connections and monitoring

The title bar shows the selected project folder. The status bar shows TCP and the shared memory name. QoS shows both level and delivery mode.

The first four columns stay visible as you scroll horizontally.

Check the order, module ID, state and MQTT connection first.

Warning and error counts, uptime and resource usage follow the connection settings.

Scroll right for build details and file paths.

RealLink2 Broker and Launcher place project selection and **New** at the upper left and settings at the upper right.

Switch themes in settings or on the status bar next to the version and running state.

Each app remembers its own theme.

Select one module to see its latest warning and error. Hover over the CPU, memory or network chart to see the local time and measured value. Gaps have no reading. Open **Logs** for the full history.

Hover over the version to check the CPU model, physical cores, logical processors, nominal frequency, and total and available RAM and project drive space.

Left-click the tray icon to restore the window. Right-click for live status, settings, the project folder or confirmed exit.

**Detect modules** lists unregistered EXEs and .NET module DLLs in the selected project’s `modules/` folder. Check the paths, select trusted programs and edit their unique IDs. Saving does not start them. See [the starter](DEMOS.md#module-template).

Results appear as the scan runs.

Select all also applies to later results.

Cancel closes the scan without registering anything.

Launcher detects the supported commands automatically. Each folder directly under `modules/` gets one row. For example, if `Camera/` contains `Debug/Camera.exe` and `Release/Sensor.dll`, choose one path in that row. **Select all** also registers just one file per folder. To run both programs, put them in separate folders under `modules/`.

Launcher checks the broker before starting or restarting modules. If the broker is unavailable, the whole batch waits and running processes stay open. Start the broker at the address shown and click **Start** or **Equipment Start** again. You can open a manual **Connect** app separately at any time.

In program mode, the console demos include `mqtt.default.json` next to the executable. The file tells Launcher which address to check. If you change the address in the code, update the file too. A custom program without a declared address handles its own connection.

Select one module and click **Open module folder** in the lower toolbar to open its executable folder in Explorer. For a standalone process, this opens its actual running location.

Lime marks a running module.

Green means MQTT is connected.

Red marks a disconnection or an unreachable broker.

A clean exit is neutral.

Process uptime freezes at exit and includes time spent ready after reset.

The detail panel shows both timestamps.

Confirm equipment start and stop in the dialog. During startup the progress bar and elapsed time stay visible. You can still select rows and read logs.

<a id="module-order"></a>

### Module order · Diagnostic ZIP

Place `Motion` above `Vision`. With both enabled, the launcher starts Motion first and stops Vision first. Restart stops the selected modules from bottom to top and starts them from top to bottom. The project saves the list in `modules.json`. Check equipment readiness inside the module before issuing a command.

Choose **Diagnostic ZIP** and save the file. Read module states and exit codes in `report.json`. Find the corresponding log messages, exceptions and call stacks in `events.jsonl`. The `logs/<ID>/` folder holds retained logs and minidumps. Extract the matching `*.symbols.zip` beside a dump for the symbols captured at the time of the crash.

`symbols/` contains PDBs matched to the installed builds at export. Check `manifest.json` for hashes and missing files. A disabled dump collector or a build without symbols can leave gaps. Review logs and memory for sensitive information before sharing.

<a id="health"></a>

### Monitor the control loop

The **Health** column shows progress separately from MQTT and process state. Call the SDK once at the end of each real cycle. Use the same module passed to the host. The first call starts monitoring. An em dash means no report is available.

<a href="https://github.com/user-attachments/assets/4ad248b5-56de-4dc1-b4da-8cfa33645fee"><img src="https://github.com/user-attachments/assets/4ad248b5-56de-4dc1-b4da-8cfa33645fee" width="830" alt="Control loop health · Vision"></a>

The Vision example targets 50 ms. Replace the 5 ms below with your loop's target. `ReportCycle` reports progress without setting the loop interval.

Select a module to see the last completion, target period, mean and maximum time between reports, Hz and message. Delayed means the mean exceeds twice the target or the last report is at least 3 periods and 1 second old. Timeout starts at 10 periods and at least 3 seconds. Launcher checks on refresh and never restarts equipment based on this signal.

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### Recover a module

If a launched process exits with a nonzero code or its worker faults, Launcher selects the row once and clears the search only if it hides the row.

The detail area shows the exit code, exception and stack when available.

Use **Copy** to share the diagnostic after checking for sensitive data.

A clean exit or an explicit kill does not change your selection.

Launcher keeps up to 4,096 characters from standard error. A process that exits without reporting an exception may provide only an exit code.

[![Crash report](https://github.com/user-attachments/assets/92e4c7ce-28a3-4647-801f-ba06b3379f04)](https://github.com/user-attachments/assets/92e4c7ce-28a3-4647-801f-ba06b3379f04)

Copy the diagnostic before restarting.

If the module still has a PID and reports a worker fault, fix the cause, then choose **Reset** and **Start**.

If the process exited, use **Start**.

Automatic reconnect only runs while the client is alive.

### Broker connection and precedence

Open **Settings → Network → Launcher MQTT defaults**.

Select TCP/IP, shared memory, or program settings.

Launcher remembers both the IP and port and the shared memory name in `projects/launcher.json`.

Only the selected transport is used.

For a local connection, match the name in RealLink2 Broker, for example `reallink2`.

**MQTT source** shows **Program** for settings supplied by the app or gateway JSON.

**Global**, **Project** and **Module** identify Launcher overrides.

Running rows show the active source.

Stopped rows show the next start.

Hover over a badge marked `*` to compare the current and pending settings.

New projects inherit the launcher default.

For an existing project, choose **Broker → Launcher default**.

An explicit choice in the project's `mqtt.json` takes priority over the launcher.

A module or gateway override takes priority over both.

**Program settings** uses the code or gateway JSON directly.

Restart affected processes to apply changes.

Select modules with Ctrl or Shift and use the lower gear button to set MQTT for the selection.

If settings differ, choose a common mode before saving.

The details show the source and current endpoint, plus any change pending a restart.

The middle position of the auto reconnect switch keeps the program setting.

The broker badge follows the selected module or the project.

Hover to see the endpoint.

The local TCP listener or shared memory is checked without creating a client.

Click to test remote TCP.

Only the module confirms MQTT.

With program settings, local port 1883 is a reference only.

**New** creates an empty project or copies the selected project folder, including module files, MQTT settings and gateway JSON/CSV pairs.

Check client IDs and equipment addresses before running a copy.

Drag rows to change startup order.

Shutdown runs in reverse.

The top gear changes language, theme and sampling interval.

Search by module ID, description or path.

Select a row to inspect the last 60 seconds of CPU, working set and MQTT bytes sent plus received.

TCP and local SHM are separate.

The graphs exclude equipment-side traffic.

**Kill process** requires confirmation and only targets a process launched here.

Select a warning or error to read all its lines in the lower panel. Long lines wrap. Scroll down or drag the divider up to see more. **Copy** includes the entire received message.

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### Topic schema

Open **Topic schema** in the selected project.

Launcher creates `topics.csv` alongside `modules.json`.

A new `default` file contains 58 examples covering axis motion, digital I/O, sensors, actuators, vision, laser jobs, equipment state, errors, warnings, recipes and HMI actions.

Other new projects start empty.

Copying a project creates an independent copy.

Existing files are preserved.

CSV import and export open in the current project folder.

1. Search by topic, module, description or address (`Ctrl+F`). Add or duplicate a row. Enter the exact, case-sensitive publish topic and separate subscribers with `;`.
2. Describe the purpose and list fields, types and ranges in `PayloadSpec`. Provide an example in `JSON`, `Text`, `Number`, `Integer`, `Boolean` or `Hex`. Use `true` or `false` for Boolean and pairs such as `0A FF` for Hex. Record the unit, QoS and Retain policy.
3. Save with `Ctrl+S`. Export the full CSV for offline editing in UTF-8. **Append CSV** adds new rows to the draft. Keep the header and use unique names. If the project file changes externally, export your draft separately and reopen the editor.
4. Search for `D100` in `default`. MELSEC publishes `equipment/eq01/state/temperature` and SECS/GEM consumes it as SVID 101. **Open or add** reuses a gateway topic. **Mapping** can select a saved topic. Renaming a schema entry leaves device mappings unchanged.

Save checks all rows, including hidden ones, for duplicate names and example syntax. `PayloadSpec` is a human-readable agreement. Saving neither sends messages nor enforces the agreement at the broker.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

In `topics.csv` and gateway CSV files, start a row with `;` or `#` to disable it. Leading spaces are allowed. Quoted fields and embedded markers remain data. Saving in place keeps comment lines.

**Start ▾ → Visual Studio**

Select one module.

**Start with Visual Studio** starts a new process and breaks in the updated `ModuleHost` before initialization.

**Attach Visual Studio** connects to the running process without restarting it.

Use matching PDB files and set breakpoints in your code.

Press F5 to continue.

Check the selected row and Logs for PID, exit code, executable and captured error output after a crash.

The status bar totals CPU, working sets and TCP throughput across module processes.

Hover over the TCP rate for shared memory throughput.

<a id="module-logs"></a>

### Logs

**Logs** is the last tab. Level badges use the module status colors. Information is green, Warning is amber, and Error and Critical are red.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Use **Open in a separate window** (↗) on **Logs** to follow messages alongside the module list. **Dock tab** or the window’s × returns to the same tab with the current filters.

Filter **Logs** by instance ID.

Gateways record worker start and stop (2002, 2003), device connection (2004), quality faults (2005) and recovery (2006).

A persistent quality fault produces one warning per mapping.

The list and details show local time.

Files keep UTC timestamps.

**Settings → Logs** sets the project minimum level, per-module overrides and independent screen and file output.

Defaults in `logging.json` are Information, 10,000 rows, 100 MB per file and 90 days.

While Launcher is listening, registered local modules send logs over a named pipe, even if MQTT is down.

Files are under `logs/<module>/*.jsonl` in the project.

A full queue can drop entries.

New entries appear at the bottom. **Auto-scroll** follows them by default. Turn it off to keep your place while new entries arrive. **Pause** freezes the list until you resume.

<a id="log-filter"></a>

In **Logs → All modules**, check Vision and Motion. **Show selected** displays just their entries. **Highlight matches** keeps the other modules visible and outlines matching rows with rounded corners. Clear the selection to show all rows without highlighting. Both modes respect the level and search filters.

<a href="https://github.com/user-attachments/assets/4b72e105-10b4-4b24-9bf2-508a0585fd07"><img src="https://github.com/user-attachments/assets/4b72e105-10b4-4b24-9bf2-508a0585fd07" width="830" alt="Highlighting several modules in the log · Vision + Motion"></a>

Double-click a row to open its module. Export saves the displayed rows as CSV or JSON.

Filtering and clearing history leave files untouched.

#### Trace a module exception

Suppose camera A times out on frame 42. In .NET, import `Microsoft.Extensions.Logging` and pass the exception and the values together.

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "Frame {Frame} timed out on camera {CameraId}", 42, "A");
}
```

Search for `CameraId` or `Frame`. Details and JSON include `ExceptionType`, `StackTrace`, `MessageTemplate` and the named values in `Properties`.

**Settings → Logs → Save crash minidumps** (`EnableDumps`) · Enabled by default per project. A normal stop, an explicit Kill or a handled error that lets the module keep running creates no dump.

1. After a crash, search for `AbnormalExit`. Check the PID, exit code and `DumpPath` or `DumpError`.
2. Select one module. **Start ▾ → Open minidump in Visual Studio…**
3. Choose a file by local time, PID and size. The newest comes first. **Visual Studio** opens the dump without restarting the module. Use the matching executable and PDB to locate the source.

> `logs/<ID>/crash-*.dmp` · Only modules started by Launcher can notify it before exit. Failure before SDK initialization or forced termination may leave only an exit code. Dumps follow log retention and can contain sensitive data. Restrict access to the folder.

<a id="gateway-settings"></a>

### Gateway settings

[GEM300](GATEWAY_GEM300.md) · Add GEM300 under Gateways. Set Passive HSMS, the recipe list and the reply timeout. Select the running module and open HSMS → Jobs.

**Gateways → Mapping**

In **Gateways → New gateway**, choose an adapter, assign a unique module ID and select **Built-in** or **Custom EXE**.

For a custom process select the matching published executable.

Launcher passes its instance folder as argument 1.

Review the topics and save both tabs.

Each instance uses `projects/RealLink1/gateways/<ID>/`.

Root JSON and CSV files are templates.

Use different MQTT client IDs, output topics and listening ports.

Restart only the edited instance.

Check the PID, MQTT connection and logs separately from device quality.

Configure HSMS timers, Linktest and message tracing for SECS/GEM. Select the running module and click **HSMS** to inspect variables, reports, alarms and traffic.

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.md) · [Modbus TCP](GATEWAY_MODBUS.md) · [OPC UA Client](GATEWAY_OPCUA.md) · [OPC UA Server](GATEWAY_OPCUASERVER.md) · [SECS/GEM](GATEWAY_SECSGEM.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.md) · [Siemens S7](GATEWAY_S7.md) · [Omron FINS/TCP](GATEWAY_FINS.md)

<a id="native-modules"></a>

### Module lifecycle

Launcher manages all registered modules in one list. Drag the first column to set the start order.

For a windowless .NET app pass `client.ShutdownRequested` to the web host. Launcher requests a normal window close for desktop apps.

The module ID is visible before connecting. Check the MQTT column to see whether the app is online.

Use a unique ID for each simultaneous connection.

The WPF, WinForms, web and MFC demos use the registration ID when launched.

| Features | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT and logging | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + start, stop and reset callbacks | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · same callbacks and local numeric samples | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Create one client and reuse it for MQTT and module commands.

C and C++ share `reallink2_c.h` and the same UTF-8 C API.

MSVC links the matching import library.

C++Builder resolves the functions with `GetProcAddress`.

For lifecycle callbacks use `rl2_module_host_run`. For a direct connection use `rl2_mqtt_connect`. Release the handle with `rl2_mqtt_destroy` when all operations finish.

`Warning` keeps the worker running.

Select the module to read or copy the warning.

In .NET set `WarningMessage` and clear it with `null`.

`Error` requires recovery.

Check `ErrorMessage` and the exception details before resetting, then start again.

C++ and C report UTF-8 diagnostics through the callbacks below.

| [.NET](demos/default/CSharpConsoleApp/Program.cs) | [C](demos/default/CApp/main.c) / [C++](demos/default/CppApp/CppApp.cpp) |
| --- | --- |
| `RealLinkModuleConfig` | `rl2_config` |
| `RealLinkClient` | [`rl2_module`](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| `RealLinkFactory.Create` | `rl2_module_create` / `rl2_module_sampled_create` |
| `ConnectAsync` | `rl2_mqtt_connect` |
| `SubscribeAsync` | `rl2_mqtt_subscribe` |
| `PublishAsync` | `rl2_mqtt_publish` |
| `ModuleHost.LauncherModuleId` | `rl2_module_get_launcher_id` |
| `WarningMessage` | `warning_message` |
| `ErrorMessage` | `error_message` |
| `ModuleHost.RunAsync` | `rl2_module_host_run` |
| `OnInitializeAsync` | `on_initialize` |
| `OnStartingAsync` | `on_starting` |
| `OnStoppingAsync` | `on_stopping` |
| `OnResetAsync` | `on_reset` |
| `IsConnected` | `is_connected` |
| `Dispose` | `on_release` |

Initialization runs before the first start.

Reset stops the module, clears its state and initializes it again.

It waits in `Ready` until the next start.

Native hooks run synchronously.

Keep the host off the UI thread and keep the module alive until the host returns.

<a id="module-library"></a>

## EXE and .NET DLL modules

An EXE starts in `Main` and calls `ModuleHost.RunAsync`. A .NET DLL needs no `Main`. Launcher starts a separate `ModuleHost.exe` for each instance.

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

Build a .NET 10 class library for AnyCPU or x64. Expose one public, concrete `RealLinkClient` subclass with a public constructor that takes `RealLinkModuleConfig`. The host supplies the ID and enables auto reconnect by default.

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

A public parameterless constructor can also create its own configuration.

For `RealLinkSampledClient`, use it to supply `RealLinkSampledModuleConfig` with the topics and `ClientId`.

Deploy the whole publish folder.

Use Debug Start with a matching PDB to pause before initialization, or attach to the running host.

Native modules still use EXE.

## Connect a module

For Windows modules on .NET 8–10, use the same entry point for F5, command-line and Launcher runs.

Register the matching project and ID.

To monitor a standalone process without importing files, leave the EXE path blank.

The entry starts disabled for batch operations.

An ordinary MQTT connection alone provides no lifecycle endpoint.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // Use the same project and module ID in Launcher when starting directly.
        var config = new RealLinkModuleConfig { ClientId = "vision", IsAutoReconnect = true };
        using var module = new VisionModule(config);
        await ModuleHost.RunAsync(module, "RealLink1", CancellationToken.None);
    }
}

internal sealed class VisionModule : RealLinkClient
{
    public VisionModule(RealLinkModuleConfig config) : base(config) { }

    protected override async Task OnStartingAsync(CancellationToken token)
    {
        await base.OnStartingAsync(token);
        await SubscribeAsync("vision/input", cancellationToken: token);
    }
}
```

Direct runs use code defaults.

Launcher applies module, project, then global settings.

Program mode keeps the code defaults.

TCP and shared memory can override automatic reconnect.

Use one ID for the module name, MQTT connection and logs. Set `ClientId` in .NET or `client_id` in C for standalone use. If you register the program as `Camera` in Launcher, the broker and logs also show `Camera`. Choose a unique ID for each active connection.

The SDK reads Launcher settings automatically. The demos use the same Main when started directly. Stop the modules from Launcher.

Start [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) with F5. With the broker running, check `equipment/console/sequence/cycleHz` for the measured loop rate.

Implement startup prerequisites in `OnInitializeAsync` and `OnStartingAsync` (await the base connection), and long-running work in `ExecuteAsync`.

Honor cancellation and release device handles in a `finally` block.

`IRealLinkModule` exposes `InitializeAsync`, `StartAsync`, `StopAsync`, `ResetAsync`, `State` and `ErrorMessage`.

A same-user local named pipe carries management requests independently of MQTT.

Only the owning Launcher can request process exit.

Standalone restart resets and starts the worker in the same process.

A nonresponsive application requires operator intervention.

## Publish and verify

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

In Launcher, add `bin/publish/console/CSharpConsoleApp.exe` to project `default` using ID `CSharpConsoleApp`. An external publish folder is copied into the project. Start one instance per ID.

Stop the module before replacing its gateway files. Keep project settings and mappings in the project folder.

## MCP · Connect an AI tool on this PC

[MCP — Check equipment with an AI assistant](MCP.md)

`http://127.0.0.1:18771/mcp`

Open **Settings → MCP** in the current project. Enable it, issue a token, copy it once and save. In a Streamable HTTP client set `Authorization: Bearer <token>` in the header. Use a different token for each app. Tokens expire after 30 days. Reissue when permissions change and save to revoke. Results may leave this PC through your AI provider. Check the last 250 calls in the detachable MCP tab.

Ask “Why was F01 delayed?” Read `launcher_modules`, `launcher_metrics` and `launcher_logs`. Enable log details to see text and stacks. Compare `launcher_topics` and `launcher_gateway_check` without connecting to devices. To control selected modules, list their IDs, enable control, review `launcher_plan`, then use `launcher_execute` with the one-time ticket within 60 seconds. An operator must approve in Launcher.

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
