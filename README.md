# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 is a communication and module management platform for semiconductor and display manufacturing equipment.** Build motor and actuator control, the operator interface (HMI), vision inspection and laser control as separate programs. Modules written in .NET, C or C++ can run on different platforms and exchange data over MQTT 5.

[Developer manual](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.docx) · [Product overview in English](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Product overview in Korean](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Introducing MQTT

MQTT routes messages by name. The name is the **topic** and the data is the **payload**. When motion publishes `25.0` on `motion/x/position`, both the operator screen and a logger subscribed to that topic receive the value.

## Building and connecting modules

Give each module one job and agree on topic names and data formats. The HMI requests a move. The controller checks the machine and instructs motion. Vision reports the inspection result and the laser reports when marking finishes.

| Features | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT and logging | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + start, stop and reset callbacks | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · same callbacks and local numeric samples | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.md) · [Demos](DEMOS.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## Broker

The broker routes each message to subscribers of its topic. Select an arrow in [Topology](BROKER.md#topology) to see its topics. If a move takes longer than expected, compare [response times and reconnects](BROKER.md#sessions) in Broker. [Broker](BROKER.md)

<a href="https://github.com/user-attachments/assets/6dd1e302-1ea3-4aae-89a9-fee0dfa146ef"><img src="https://github.com/user-attachments/assets/6dd1e302-1ea3-4aae-89a9-fee0dfa146ef" width="690" alt="Trend chart and topic diagnostics"></a>

## Launcher

Launcher starts enabled modules in project list order and stops them in reverse. Click a count on the timeline to review rapid events and open the nearest log entry. [Launcher](LAUNCHER.md) · [MCP](MCP.md)

<a href="https://github.com/user-attachments/assets/4ad248b5-56de-4dc1-b4da-8cfa33645fee"><img src="https://github.com/user-attachments/assets/4ad248b5-56de-4dc1-b4da-8cfa33645fee" width="690" alt="Control loop health"></a>

<a id="quick-start"></a>

## Quick start with the demo solution

1. Download the Windows x64 installer for RealLink2 Broker and Launcher from [GitHub Releases](https://github.com/labspiral/reallink2/releases). Install .NET 10 Desktop Runtime and ASP.NET Core 10 Runtime (x64) first. Keep both components selected in the installer.
2. Build [reallink2.sln](reallink2.sln) in Debug with the .NET 9 SDK and Visual Studio 2022 17.12 or later. NuGet.org supplies the client SDK.
3. In Broker, click **Start broker**. Use an isolated test network. The default address is `127.0.0.1:1883`.
4. In Launcher, open **Settings → General → Projects folder** and choose the parent directory below. It contains all projects. Do not select `default` or `modules`. `bin\Debug\projects`
5. Select `default` → **Detect modules**. Check the paths and IDs, select `CSharpConsoleApp` and save. Start it with **Equipment Start**.
6. In Broker, search for `equipment/console/sequence/cycleHz`. A changing value shows that the console is publishing.

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## Advanced demos

Build the solution in each example folder and select its project in Launcher. For each axis, register either the C# or the C++ executable. [DEMOS](DEMOS.md#equipment-examples)

| Screen | Equipment demo |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="Inspect die defects and counts by bin code on a wafer map."></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>Inspect die defects and counts by bin code on a wafer map. |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="Move wafers between load ports through an aligner."></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>Move wafers between load ports through an aligner. |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="Follow a recipe through alignment, marking and inspection."></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>Follow a recipe through alignment, marking and inspection. |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="Sort inspected parts on a moving belt."></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>Sort inspected parts on a moving belt. |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="Start from a host and track GEM communication, control and processing states."></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>Start from a host and track GEM communication, control and processing states. |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="GEM300 HMI showing wafer 1 back in FOUP01, wafer 2 in the chamber and wafer 3 waiting."></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>Follow three wafers from carrier FOUP01 through the inspection chamber and back to their original slots. [GEM300](GATEWAY_GEM300.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="Compare two camera views to locate panel defects."></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>Compare two camera views to locate panel defects. |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="Compare Modbus TCP register values with simulated pressure."></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>Compare Modbus TCP register values with simulated pressure. |

## MQTT message flow

Subscribe to feedback first. Use `PublishAsync` and `TryRead` for a command followed by multiple updates. Use `RequestAsync` and `ReplyAsync` for a short query with one answer.

```mermaid
sequenceDiagram
    participant H as WpfApp
    participant B as Broker
    participant M as CSharpServiceApp
    H->>B: SubscribeAsync motion/x/state, motion/x/position, motion/x/result
    M->>B: SubscribeAsync motion/x/cmd
    H->>B: PublishAsync motion/x/cmd · Move 100
    B->>M: motion/x/cmd
    M->>B: motion/x/state · Moving
    B->>H: Moving
    M->>B: motion/x/position · 25 → 60 → 100
    B->>H: 25 → 60 → 100
    M->>B: motion/x/state · Ready
    B->>H: Ready
    M->>B: motion/x/result
    B->>H: motion/x/result · Completed
```

## Supported runtimes

| Client | Environment |
| --- | --- |
| .NET Framework 4.8.1+ | Windows, including WinForms and WPF |
| .NET 8, 9, 10 | Windows and Linux. WinForms and WPF require Windows. |
| MSVC C++ / MFC | Windows x86 and x64 with a matching DLL and import library |
| C++Builder XE4+ | Windows Win32 and Win64 with a matching DLL |
| [Pure C](demos/default/CApp/main.c), [Python](demos/default/PythonApp/main.py), [Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86 and x64 via the [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) in the matching native DLL |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| Web | Browser → HTTP → ASP.NET Core gateway → MQTT broker |

[Choose a .NET target for the demos](DEMOS.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## Platform examples

- [C# · Console (.NET 8+)](DEMOS.md#platform-console) · [VB.NET · WinForms](DEMOS.md#platform-vb) · [WinForms · C#](DEMOS.md#platform-winforms)
- [WPF · C#](DEMOS.md#platform-wpf) · [Windows Service · .NET Worker](DEMOS.md#platform-service) · [MSVC C++ · Console](DEMOS.md#platform-cpp)
- [MFC · C++](DEMOS.md#platform-mfc) · [C++Builder · VCL](DEMOS.md#platform-builder) · [C17 · Windows](DEMOS.md#platform-c)
- [Python 3 · ctypes](DEMOS.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.md#platform-web)

## Using a gateway

In Launcher, open **Gateways**, choose a protocol such as SECS/GEM · [GEM300](GATEWAY_GEM300.md), OPC UA or Modbus TCP and map device addresses to topics. [GATEWAY](GATEWAY.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## License

The `SpiralLab.RealLink2` and `SpiralLab.RealLink2.Gateway` SDKs are free for commercial use. You may distribute the unmodified DLLs with a finished application at no charge. You may not resell either SDK on its own or modify it. (NuGet · `SDK-LICENSE.txt`)

- Commercial use of RealLink2 Broker requires a purchased license.
- If you already have a valid SpiralLab.Sirius3 license key, you can use RealLink2 Broker free of charge. No additional purchase is required.
- Email · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Without a license key, the broker runs in evaluation mode for 30 minutes.

[Full broker license agreement](LICENSE.md)

[History](HISTORY.md) · [Third-party licenses](THIRDPARTY-LICENSE.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). All rights reserved.
