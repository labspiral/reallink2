# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 is a communication and module management platform for semiconductor and display manufacturing equipment.** Build motor and actuator control, the operator interface (HMI), vision inspection and laser control as separate programs. Modules written in .NET, C or C++ can run on different platforms and exchange data over MQTT 5.

Consider a machine that marks each display panel with an ID. One screen shows the panel position, marking time, inspection result and production count.

<a href="https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783"><img src="https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783" width="100%" alt="RealLink2 data packets following connections on a mesh globe"></a>

[Broker](BROKER.md) · [Launcher](LAUNCHER.md) · [Demos](DEMOS.md) · [History](HISTORY.md) · [Third-party licenses](THIRDPARTY-LICENSE.md) · [Create a .NET module](DEMOS.md#module-template) · [.NET / Native C API](API.md)

[Developer manual](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.docx) · [Product overview in English](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Product overview in Korean](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Highlights

- **Deploy and operate by project.** Import a module’s publish folder into Launcher, set the startup order and track connections, warnings and errors across modules in one log view.
- **[Gateways](GATEWAY.md)** — Extend RealLink2 with built-in or custom gateways for PLCs and factory hosts.
- **Broadcast by topic.** Connect multiple clients, subscribe in batches and add or remove filters at runtime.
- **Request and reply.** Await a response asynchronously or block a worker thread with a timeout.
- **Sampled** — Read and update the latest numeric value locally while a worker handles MQTT.
- **Delivery control.** Choose QoS 0, 1 or 2. Retain a value when new subscribers need it immediately.

[MQTT basics](#mqtt-for-developers) · [Quick start](#quick-start) · [Message flow](#mqtt-message-flow) · [Sampled](API.md#sampled-loop) · [Platform examples](#platform-examples)

## Five modules in a panel marking machine

The motion module positions the panel. The laser module marks the ID, and the vision module checks that the camera can read it. A gateway reads the production count from the PLC. Each module publishes its own data to the broker. The UI subscribes to the topics it needs.

```mermaid
flowchart LR
    M["Motion control"] -->|Position| B["RealLink2 Broker"]
    L["Laser control"] -->|Job result| B
    V["Vision inspection"] -->|Inspection result| B
    PLC["PLC"] -->|D101| G["Gateway"]
    G -->|Count| B
    B -->|Subscribed values| UI["Operator UI · HMI"]
```

All topics below start with `equipment/eq01/`.

| Module | Topic | Example |
| --- | --- | --- |
| Motion control | `motion/X/position` | Publishes the current X position in mm. |
| Laser control | `laser/process/result` | Reports that job `L01` took 125 ms. |
| Vision inspection | `vision/inspection/result` | Reports `PASS` and zero defects for image `F01`. |
| Gateway | `state/count` | Reads the count of 112 panels from PLC register `D101` and publishes it. |
| Operator UI (HMI) | `motion/+/position` | Shows X and Y positions with one subscription. |

Another display can subscribe to the same topics without changes to the publisher.

Keep time-critical motion and interlocks in the local controller. Before using a sampled position, check its age. A cached value may be old.

## Start with the demo solution

1. Download the Windows x64 installer for RealLink2 Broker and Launcher from [GitHub Releases](https://github.com/labspiral/reallink2/releases). Install .NET 10 Desktop Runtime and ASP.NET Core 10 Runtime (x64) first. Keep both components selected in the installer.
2. Build `reallink2.sln` in Debug with the .NET 9 SDK and Visual Studio 2022 17.12 or later. NuGet.org supplies the client SDK.
3. In Broker, click **Start broker**. Use an isolated test network. The default address is `127.0.0.1:1883`.
4. In Launcher, open **Settings → General → Projects folder** and choose the parent directory below. It contains all projects. Do not select `default` or `modules`. `bin\Debug\net9.0-windows\projects`
5. Select `default` → **Detect modules**. Check the paths and IDs, select `CSharpConsoleApp` and save. Start it with **Equipment Start**.
6. In Broker, search for `equipment/console/sequence/cycleHz`. A changing value shows that the console is publishing.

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

Each project keeps its own list and start order in `modules.json`. Launcher scans both folders. A program with a **Connect** button can be running before it connects to MQTT.

[MCP — Check equipment with an AI assistant](MCP.md)

[EXE and .NET DLL modules](LAUNCHER.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

## Send a test result

A camera checks a part at station A. The screen should show that it passed.

The **topic** is the name both apps agree on. Send to `demo/result` and listen on that same name.

The **payload** is what you send. JSON gives each value a name. `station` tells us where. `ok` is `true` for a pass and `false` for a failure.

```json
{"station":"A","ok":true}
```

1. Start the RealLink2 broker. It forwards messages between apps.
2. Open a test client and connect it. Subscribe to `demo/result`. This tells the broker which messages to send you.
3. Open a second client with a different ID. Connect, choose JSON and publish the value above to `demo/result`. Leave Retain off.
4. The first client should show `A` and `true`.
5. In the broker, drag `demo/result` to [Watch](BROKER.md#watch-list). Send the JSON again with `ok` set to `false`. The latest value updates even when you search for a different topic.

### Send from your app

Send from code after connecting. Use either example as the second client.

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[Try it without writing code](BROKER.md) · [.NET / Native C API](API.md) · [Try JSON in C and C++](DEMOS.md#native-json)

## MQTT for developers

[MQTT](https://mqtt.org/) is a lightweight publish/subscribe messaging protocol.

Each equipment module connects as a **client** to a **broker** such as [RealLink2 Broker](BROKER.md).

The broker routes messages by **topic**, so a publisher can reach multiple subscribers without knowing their addresses.

1. **Subscribe.** The HMI subscribes to `equipment/axis/+/speed` for the speed of any axis. The logger subscribes to `equipment/axis/#` for all axis data.
2. **Publish.** The controller sends the **payload** `12.5` to the topic `equipment/axis/0/speed`. Agree on the format and unit across modules, such as a JSON number in mm/s.
3. **Receive.** Both filters match, so the broker forwards the message to both clients. The HMI displays the speed and the logger records it.

The [MQTT 5 specification](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html) defines two useful delivery options.

- **QoS** controls delivery on each MQTT connection.
  - Level 0 means at most once, 1 means at least once (duplicates possible), and 2 means exactly once.
  - To confirm that equipment finished a task, have the module reply with the result.
- **Retain** lets the broker keep the last retained message per topic for new subscribers. Use it for state such as the active recipe. Leave it off for one-time commands such as `Start`.

The quick start uses one client as both publisher and subscriber so you can try the full flow in one process.

## Which features do you need?

Choose one configuration for the features you need. Every client can publish, subscribe, request a reply and write logs. The same choices apply with or without a window.

| Features | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT and logging | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + start, stop and reset callbacks | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · same callbacks and local numeric samples | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

To manage the connection yourself, call `ConnectAsync`. To handle start, stop and reset commands in an EXE, run it with `ModuleHost.RunAsync`.

**Client examples** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## License

The `SpiralLab.RealLink2` and `SpiralLab.RealLink2.Gateway` SDKs are free for commercial use. You may distribute the unmodified DLLs with a finished application at no charge. You may not resell either SDK on its own or modify it. (NuGet · `SDK-LICENSE.txt`)

- Commercial use of RealLink2 Broker requires a purchased license.
- If you already have a valid SpiralLab.Sirius3 license key, you can use RealLink2 Broker free of charge. No additional purchase is required.
- Email · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Without a license key, the broker runs in evaluation mode for 30 minutes.

[Full broker license agreement](LICENSE.md)

## Quick start

1. Start [RealLink2 Broker](BROKER.md) or another MQTT 5 broker on `127.0.0.1:1883`.
2. NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
3. Run this `Program.cs` on a test broker with an empty topic. The client subscribes, publishes `12.5` and prints the first value received. Give each running client a unique ID.

This example uses `RealLinkMqttConfig` to connect directly. Choose the configuration when calling `RealLinkFactory.Create(config)`.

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

**Why wait for delivery?** `PublishAsync` can finish before a subscriber receives the value.

`TryRead` checks only this client's cache.

It returns `false` if no sample is available.

A successful read may still be stale (a *dirty read*).

Check `ReceivedAt` or set an age limit.

[Working with many topics](API.md#topics) · [.NET / Native C API](API.md) · [Payload size](API.md#payload-size) · [Sampled](API.md#sampled-loop)

## MQTT message flow

### Subscribe, publish and read

```mermaid
sequenceDiagram
    participant A as Publisher
    participant M as MQTT broker
    participant B as Subscriber
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: Update cache, then call OnMessageReceivedAsync
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### Request and reply

Use a request when the receiving application must confirm a result. The requester matches each reply using the response topic and correlation data.

```mermaid
sequenceDiagram
    participant A as Requester
    participant M as MQTT broker
    participant B as Responder
    B->>M: Subscribe to request topic
    A->>M: Subscribe to reply topic if needed
    A->>M: RequestAsync / Request
    M->>B: Request + response topic + correlation data
    B->>M: ReplyAsync / Reply
    M-->>A: Reply with matching correlation data
```

[RequestAsync / ReplyAsync](API.md#request-example)

## Supported runtimes

| Client | Environment |
| --- | --- |
| .NET Framework 4.8.1+ | Windows, including WinForms and WPF |
| .NET 8, 9, 10 | Windows and Linux. WinForms and WPF require Windows. |
| MSVC C++ / MFC | Windows x86 and x64 with a matching DLL and import library |
| C++Builder | Windows Win32 and Win64x with a matching DLL |
| [Pure C](demos/CApp/main.c), [Python](demos/PythonApp/main.py), [Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86 and x64 via the [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) in the matching native DLL |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 console app using the same `RealLinkClient` as C# |
| Web | Browser → HTTP → ASP.NET Core gateway → MQTT broker |

[Choose a .NET target for the demos](DEMOS.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## Platform examples

- [C# · Console (.NET 8+)](DEMOS.md#platform-console) · [VB.NET · Console (.NET 8+)](DEMOS.md#platform-vb) · [WinForms · C#](DEMOS.md#platform-winforms)
- [WPF · C#](DEMOS.md#platform-wpf) · [Windows Service · .NET Worker](DEMOS.md#platform-service) · [MSVC C++ · Console](DEMOS.md#platform-cpp)
- [MFC · C++](DEMOS.md#platform-mfc) · [C++Builder · VCL](DEMOS.md#platform-builder) · [C17 · Windows](DEMOS.md#platform-c)
- [Python 3 · ctypes](DEMOS.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). All rights reserved.
