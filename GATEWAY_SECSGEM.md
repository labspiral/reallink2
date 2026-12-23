# SECS/GEM gateway · SecsGemGatewayApp

**English** · [한국어](GATEWAY_SECSGEM.koKR.md) · [简体中文](GATEWAY_SECSGEM.zhCN.md) · [日本語](GATEWAY_SECSGEM.jaJP.md) · [Deutsch](GATEWAY_SECSGEM.deDE.md) · [Tiếng Việt](GATEWAY_SECSGEM.viVN.md) · [Español](GATEWAY_SECSGEM.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.md) · Watch three wafers enter the chamber and return to their original slots.

MQTT → SecsGemGatewayApp → HSMS-SS (passive) → Host

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

The gateway waits for a host to connect. With the test host connected, publish `25.3` to `equipment/eq01/state/temperature` with Retain off. Ask for status number `101` with `S1F3`. Look for `25.3` in the `S1F4` reply.

SVID identifies a value. CEID identifies an event. RPTID chooses which values travel with it. ALID identifies an alarm.

## Project setup

1. Select the project in RealLink2 Launcher and open **Gateways → SECS/GEM → Mapping**. For an empty mapping, choose **Insert examples**. Check addresses and topics, then save `secsgem.csv` in the instance folder.
2. Configure the MQTT broker and `GemBind`, `GemPort`, `DeviceId`, `MaxAge` in [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json).
3. The passive HSMS-SS equipment listens on `GemBind:GemPort` (example `127.0.0.1:5001`). Match DeviceId on both sides. The active host connects and sends S1F13 then S1F17 before the MQTT test.

Check the files with `--check` first. The second command connects to the test device. For registered modules, use Launcher to start and stop them.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## HSMS timers and monitor

Enter milliseconds under **Gateways → SECS/GEM** in Launcher, save and restart the module. `secsgem.json` uses `TimeSpan` values. The active host owns the T5 reconnect delay.

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | Wait for a report reply, then move to the next report on timeout |
| `T6` | 5000 | Wait for a Linktest reply |
| `T7` | 10000 | Wait for Select after connection |
| `T8` | 5000 | Gap between bytes within a frame |
| `LinkTestInterval` | 60000 | Interval between periodic Linktest requests |

`LinkTestEnabled` and `TraceMessages` default to off. T6, T7 or T8 expiry closes the session and returns to listening. The frame limit is 2 MiB excluding the length field.

Select one SECS/GEM module and click **HSMS**.

Inspect current SVID and ECID values and units, ALID state, CEID to RPTID links, and the VIDs and values of each report.

`—` means absent or invalid.

Read DVID values only in the corresponding S6F11 event.

Enable **HSMS / SECS-II trace** for direction, system bytes, SxFy, W bit and typed values.

Filter by ID, topic or SxFy, or pause the display.

The monitor keeps 200 entries in memory, shortens long items and omits S7F3 and S7F6 bodies.

Other messages can contain equipment data.

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## MQTT topics

In RealLink2 Broker choose **New client → Connect**.

Enter an exact topic in **Publish topic**, set QoS 1, turn off **Retain** and select **Publish**.

Use the JSON number `25.3` for SVID 101 and plain text `PASS` for CEID 1001.

If MELSEC already publishes D100 here, skip the temperature publish.

The gateway accepts its state JSON directly.

| Publish to | Payload | Host response |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | Text `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

Query SVID 101 within MaxAge. A copy received on `equipment/eq01/#` confirms MQTT delivery only. Check the gateway log for `CEID 1001: accepted` after the host returns S6F12.

### Publish an event in C# · PublishAsync

Add the `SpiralLab.RealLink2` NuGet package to a .NET 10 console app. The example connects to `127.0.0.1:1883`.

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

## Reports and limits

| Message | Behavior |
| --- | --- |
| S1F1/13/15/17 | Identify, establish communication, go offline or online |
| S1F3/11, S2F17 | Read values in order, SVID names and units, UTC time |
| S2F33/35/37 | Define reports, link CEIDs, enable or disable notifications |
| S6F11/12 | Capture linked values when the event arrives and await acknowledgement |
| S6F15/16, S6F19/20 | Query by CEID or RPTID even with notifications disabled |
| S5F1/2, S5F3/5/7 | Set or clear alarms, configure notifications, list all or enabled alarms |
| S14F1/2 | Read ASCII type, ID and attributes with empty scope and filter |
| S16F19/20 | List current ProcessJob objects with PRState from 0 to 255 |

By default the event carries its text.

Define RPTID 41 with VID 101 via S2F33, link CEID 1001 to 41 via S2F35 and enable the event via S2F37.

Publish `PASS` again to report the temperature at event time.

In dynamic mode unlinked events have an empty report list.

Invalid batches preserve the previous configuration.

Prefix each topic with `equipment/eq01/`.

Each message replaces the entire object.

Use ASCII strings, finite numbers, booleans or flat arrays.

Refresh objects and SVIDs within MaxAge.

Missing, expired or invalid SVIDs return an empty list.

Alarms report only Boolean transitions.

| Topic suffix | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

Use integer IDs from 0 to 4294967295.

Limits are 256 definitions, 32 reports and 128 values per event, and 256 queued notifications.

Restart clears the definitions.

Use S2F43 to buffer up to 128 offline notifications (S5F1 and S6F11) in memory.

Request replay with S6F23 before the process exits.

Object attributes are project-specific examples.

For carrier checks, job creation and wafer tracking select [GEM300](GATEWAY_GEM300.md). The equipment controller decides when to run a recipe.

The custom demo accepts only the diagnostic remote command `DEMO_LOG`. To try `START`, open the [GEM equipment example](DEMOS.md#gem-start).

Loopback host · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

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

The passive equipment accepts a host connection.

Establish communication with S1F13, then go online with S1F17.

Use S2F23 to sample SVID 101.

The host acknowledges S6F1 with S6F2.

For event reports, send S6F12 after processing S6F11.

The example stores offline reports in memory only.

This is a tested subset, not a declaration of E30 compliance.

For event reports, define the report with S2F33, link it to a CEID with S2F35 and enable it with S2F37. Check the S6F11 values against the triggering event. Offline reports are lost when the process exits.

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

Event 1001 carries the result and quantity in the same message.

Define report 41 with VIDs 101, 301, 302 and 401.

Link it to 1001 and enable the event.

A missing data value stays empty.

Equipment constants are read-only by default. The optional Constants route sends a change request to the controller.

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

## Let the controller decide whether to start

In an isolated test project, add these rows to `secsgem.csv`. Start with the first three. Keep ECID 401 in the file if you enable Constants. Use a single responder on each request topic. Mapping a command makes the command list exclusive. Other commands are rejected even if a custom handler exists.

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

After S1F13 and S1F17, send the following non-retained status to `cell/equipment` at intervals shorter than `MaxAge`. Check `online`, `remote` and `equipmentFresh` on `cell/gem`. Try `remote=false` first. START must return HCACK 2 without reaching the controller.

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

With permission enabled, request START using S2F41. The controller must check the interlocks and use `ReplyAsync` on the original request. Echo its `commandId`. HCACK 4 means accepted for later completion. Report completion separately. A mismatched ID or no reply within half of T3 (up to 5 s) returns code 2. No automatic resend occurs. Check equipment state before retrying.

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants requires Remote. Apply all values together, then publish the actual ECVAL on its original topic. Terminal needs Online and sends one or more lines to the HMI. Return 0 only after the change or display succeeds. The example ID `abc` stands for the received ID.

Keep HSMS passive. Turn on `InitiateCommunication` to send S1F13 after Select. `PersistReports` saves S2F33/35/37 in `secsgem-reports.json`. If device ID or variable and event mappings change, back up and move the old file before defining reports again. S6F17/21 return IDs with values. S9F1/3/5/7/9 identify device, stream, function, data and timeout errors. Test against the target host before use.

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## Customize the demo in Visual Studio

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only. Adapt the `EquipmentBehavior` class in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) to your equipment.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
