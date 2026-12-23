# Modbus TCP gateway · ModbusGatewayApp

**English** · [한국어](GATEWAY_MODBUS.koKR.md) · [简体中文](GATEWAY_MODBUS.zhCN.md) · [日本語](GATEWAY_MODBUS.jaJP.md) · [Deutsch](GATEWAY_MODBUS.deDE.md) · [Tiếng Việt](GATEWAY_MODBUS.viVN.md) · [Español](GATEWAY_MODBUS.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)

Modbus TCP → ModbusGatewayApp → MQTT

[![HR0 × 0.01 → equipment/eq01/state/pressure](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

Read one number from a device and show it on a screen. A gateway translates between the device and MQTT. One row in the CSV file pairs a device address with a topic.

| Device address | MQTT topic | Example |
| --- | --- | --- |
| `HR0` | `equipment/eq01/state/pressure` | `1.25 bar` |

1. Open the CSV file linked above. Find the address in the table and check that the topic names match.
2. In RealLink2 Broker connect a test client. Subscribe to the topic in the table. Start the gateway with a simulator or a test device.
3. Read `value` and check `quality`. If quality is bad, the reading is unreliable. Publishing to this topic does not change the device.

## Project setup

1. Select the project in RealLink2 Launcher and open **Gateways → Modbus TCP → Mapping**. For an empty mapping, choose **Insert examples**. Check addresses and topics, then save `modbus.csv` in the instance folder.
2. Configure the MQTT broker and `Modbus`, `ModbusPort`, `UnitId`, `Interval` in [modbus.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.json).
3. Addresses start at zero. Default port 502, UnitId 1. C and DI use FC01 and FC02 (up to 2,000 bits). HR and IR use FC03 and FC04 (up to 125 words). HR16 and HR16.0 share one read. Bit 0 is the least significant bit. Subscribe separately to `equipment/eq01/alarm/vacuum` for HR16.15.

Check the files with `--check` first. The second command connects to the test device. For registered modules, use Launcher to start and stop them.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Modbus"
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project"
```

## MQTT topics

In RealLink2 Broker, choose **New client → Connect**.

Enter `equipment/eq01/state/pressure` and select **Subscribe**.

Use `equipment/eq01/state/+` for all direct state topics.

The gateway only reads the device.

Publishing to these topics cannot change device values.

| Address | Subscribe to | Example or type |
| --- | --- | --- |
| HR0 | `equipment/eq01/state/pressure` | 1.25 bar |
| HR12–HR15 | `equipment/eq01/state/lotId` | LOT-1001 |
| HR16 | `equipment/eq01/state/statusWord` | 1 |
| HR16.0 | `equipment/eq01/state/doorClosed` | true |
| HR16.15 | `equipment/eq01/alarm/vacuum` | false |
| IR20–IR21 | `equipment/eq01/state/flow` | 1.5 L/min |
| C0 | `equipment/eq01/state/running` | true |
| DI1 | `equipment/eq01/state/contact` | false |

```json
{
  "value": 1.25,
  "unit": "bar",
  "quality": "Good",
  "sourceTime": null,
  "collectedAt": "2026-12-12T01:00:00.050Z"
}
```

### Read a sample in C# · SubscribeAsync

Add the `SpiralLab.RealLink2` NuGet package to a .NET 10 console app. The example connects to `127.0.0.1:1883`. `TryRead` checks the local cache. Wait up to ten seconds for the first sample and use only non-null values with `quality` set to `Good`.

```csharp
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-modbus" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/pressure";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} bar");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## Modbus TCP · FC01–04

The byte order below also applies to four-word numbers.

For 16-bit integers only ByteSwap is available.

ASCII lengths count characters.

Trailing spaces and NULs are removed.

For exact 64-bit integers leave Scale and Offset empty and use a JSON reader that preserves integers.

An exception such as `ModbusException2` affects only the failing block.

| 16 bits | 32 bits | 64 bits | ASCII |
| --- | --- | --- | --- |
| Int16, UInt16 | Int32, UInt32, Float | Int64, UInt64, Double | Ascii4, Ascii8, Ascii16, Ascii32 |

| Float | FloatSwap | FloatByteSwap | FloatReverse |
| --- | --- | --- | --- |
| ABCD | CDAB | BADC | DCBA |

[References · Modbus](https://www.modbus.org/docs/Modbus_Application_Protocol_V1_1b3.pdf)

## modbus.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR0,UInt16,equipment/eq01/state/pressure,0.01,0,bar
Modbus,HR1,Int16,equipment/eq01/state/offset,0.1,-1,mm
Modbus,HR2,UInt32,equipment/eq01/state/goodCount,,,pcs
Modbus,HR4,UInt64,equipment/eq01/state/lifetime,,,cycles
Modbus,HR8,Double,equipment/eq01/state/power,,,kW
Modbus,HR12,Ascii8,equipment/eq01/state/lotId,,,
Modbus,HR16,UInt16,equipment/eq01/state/statusWord,,,
Modbus,HR16.0,Bit,equipment/eq01/state/doorClosed,,,
Modbus,HR16.15,Bit,equipment/eq01/alarm/vacuum,,,
Modbus,HR17,UInt16ByteSwap,equipment/eq01/state/station,,,
Modbus,IR20,FloatSwap,equipment/eq01/state/flow,,,L/min
Modbus,IR22,Int32,equipment/eq01/state/encoder,,,pulse
Modbus,IR24,UInt16,equipment/eq01/state/humidity,0.1,0,%
Modbus,IR24.1,Bit,equipment/eq01/state/inputFlag,,,
Modbus,C0,Bit,equipment/eq01/state/running,,,
Modbus,C1,Bit,equipment/eq01/state/paused,,,
Modbus,DI1,Bit,equipment/eq01/state/contact,,,
Modbus,DI2,Bit,equipment/eq01/state/carrierPresent,,,
```

### ASCII · HR400

```csv
Modbus,HR400,Ascii4,equipment/eq01/state/partId,,,
```

0xFF → BadEncoding / null

### C · DI · HR · IR

A colon counts values. Scaling applies to each item. Use a dot to select a word bit.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR600:2,FloatSwap,equipment/eq01/state/flows,,,L/min
Modbus,C16:8,Bit,equipment/eq01/state/outputs,,,
Modbus,IR100:4,UInt16,equipment/eq01/state/levels,0.1,0,mm
```

[Send changes immediately · RepublishInterval](GATEWAY.md#republish)

## Customize the demo in Visual Studio

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only. Adapt the `EquipmentBehavior` class in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) to your equipment.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
