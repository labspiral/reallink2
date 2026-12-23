# GEM300 Gateway

**English** · [한국어](GATEWAY_GEM300.koKR.md) · [简体中文](GATEWAY_GEM300.zhCN.md) · [日本語](GATEWAY_GEM300.jaJP.md) · [Deutsch](GATEWAY_GEM300.deDE.md) · [Tiếng Việt](GATEWAY_GEM300.viVN.md) · [Español](GATEWAY_GEM300.esES.md)

[Gateway](GATEWAY.md) · [Launcher](LAUNCHER.md#gateway-settings) · [MCP](MCP.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## Run a simulated carrier through three slots

Build the solution below with the 1.1.4 SDK and start a separate local broker. In Launcher choose the projects root, select `gem300_equipment`, detect modules and register them in this order.

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

Choose either C# or C++ for motion. The sample uses its own gateway on loopback port 5502. Do not add a second gateway. In the HMI press the buttons in order. Wait for Ready before starting.

The standalone demo exposes the same HSMS monitor and read-only MCP status when its executable has a single `gem300.json` and `gem300.csv` pair beside the Gateway DLL. Keep the `runtimes` folder with the application.

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare checks the carrier ID and slot map, creates process job PJ01 for the INSPECT recipe and assigns it to control job CJ01. Start is accepted first. Only equipment feedback can confirm completion.

To inspect messages, set `TraceMessages` to `true` in the demo gateway’s `gem300.json` and restart that module before testing. In Launcher, open the HSMS history and match Prepare and Start to these requests.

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

Try Pause and Resume while processing. For a failure test, press Alarm, then Clear. Check the physical carrier and wafer positions before selecting Remote and Abort. An interrupted command is never replayed automatically.

## Configure a built-in gateway

Add GEM300 under Gateways. Set Passive HSMS, the recipe list and the reply timeout. Select the running module and open HSMS → Jobs.

Search for `PJ01` to see its slots, the wafer in the chamber and returned wafers together. The equipment and port summary stays visible. Pause display freezes only the monitor. Before creating a control job, check that the latest port report matches the verified carrier and slot map.

Each instance uses the files below. Remote jobs are disabled by default. Enable them only on an isolated, trusted network with an equipment controller that checks interlocks. Restart the gateway after edits.

The included gateway uses port 5502. The built-in configuration below uses 5002. Keep the demo settings with the demo.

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

Set recipe IDs separated by commas. MaxAge limits the age of equipment and port reports. CommandTimeout limits the wait for equipment acknowledgement. Neither is the duration of the process.

Keep the six JSON routes distinct and disable Retain. The gateway receives the first four and publishes the last two. Echo the current commandId and processJobId. One slot moves from Chamber back to Carrier before the next transfer.

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (port), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

Ask “Which GEM300 gateway needs recovery?” Read status and job counts with `launcher_gem300` (`ids`, `limit`). Only permitted modules appear. Carrier IDs, recipes and jobs require details access. This tool cannot send commands.

Use S14F1 to read `CurrentProcessJob` and `CompletedCount` on ControlJob, or `ChamberSlot` and `ReturnedSlots` on ProcessJob. Stop and Abort clear the chamber record only after a matching carrier and `allReturned=true` are confirmed.

## Supported test profile

One bound carrier, port 1 or 2, up to 25 slots (1 present, 0 empty). Manual start only. For multiple process jobs, issue Start again after each job finishes. The equipment reports handoff status. Electrical E84 signals are outside this example.

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

A timeout, lost connection or alarm during work leads to Recovery. Restart restores jobs but requires fresh sensor reports. Abort needs confirmation that all wafers are back. Copying a project excludes live job state. `Stopped / Aborted → allReturned: true`

Public references and simulated host only. Full SEMI compliance, real handlers and customer host acceptance have not been verified. [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
