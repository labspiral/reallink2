# MELSEC gateway · MelsecGatewayApp

**English** · [한국어](GATEWAY_MELSEC.koKR.md) · [简体中文](GATEWAY_MELSEC.zhCN.md) · [日本語](GATEWAY_MELSEC.jaJP.md) · [Deutsch](GATEWAY_MELSEC.deDE.md) · [Tiếng Việt](GATEWAY_MELSEC.viVN.md) · [Español](GATEWAY_MELSEC.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs)

MELSEC → MelsecGatewayApp → MQTT

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

Read one number from a device and show it on a screen. A gateway translates between the device and MQTT. One row in the CSV file pairs a device address with a topic.

| Device address | MQTT topic | Example |
| --- | --- | --- |
| `D100` | `equipment/eq01/state/temperature` | `25.3 °C` |

1. Open the CSV file linked above. Find the address in the table and check that the topic names match.
2. In RealLink2 Broker connect a test client. Subscribe to the topic in the table. Start the gateway with a simulator or a test device.
3. Read `value` and check `quality`. If quality is bad, the reading is unreliable. Publishing to this topic does not change the device.

## Project setup

1. Select the project in RealLink2 Launcher and open **Gateways → MELSEC → Mapping**. For an empty mapping, choose **Insert examples**. Check addresses and topics, then save `melsec.csv` in the instance folder.
2. Configure the MQTT broker and `Plc`, `PlcPort`, `Interval` in [melsec.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.json).
3. Use the PLC's binary SLMP 3E port (example 5000). D words support little-endian Int16, UInt16, Int32, UInt32, Int64, UInt64, Float and Double. M uses Bit. One request reads up to 480 adjacent points. A code such as `SlmpC051` sets values in that block to null. Other blocks continue. The gateway reconnects on transport loss.

Check the files with `--check` first. The second command connects to the test device. For registered modules, use Launcher to start and stop them.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Melsec"
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project"
```

## MQTT topics

In RealLink2 Broker, choose **New client → Connect**.

Enter `equipment/eq01/state/temperature` and select **Subscribe**.

Use `equipment/eq01/state/+` for all direct state topics.

The gateway only reads the device.

Publishing to these topics cannot change device values.

| Address | Subscribe to | Example or type |
| --- | --- | --- |
| D100 | `equipment/eq01/state/temperature` | 25.3 °C |
| D101 | `equipment/eq01/state/count` | 42 pcs |
| D102–D103 | `equipment/eq01/state/totalCount` | 65540 pcs |
| D104–D105 | `equipment/eq01/state/axisPosition` | 1.5 mm |
| M100 | `equipment/eq01/state/ready` | true |
| M101 | `equipment/eq01/state/busy` | false |

```json
{
  "value": 25.3,
  "unit": "°C",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-melsec" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/temperature";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} °C");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## melsec.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
Melsec,D101,UInt16,equipment/eq01/state/count,1,0,pcs
Melsec,D102,UInt32,equipment/eq01/state/totalCount,,,pcs
Melsec,D104,Float,equipment/eq01/state/axisPosition,,,mm
Melsec,M100,Bit,equipment/eq01/state/ready,,,
Melsec,M101,Bit,equipment/eq01/state/busy,,,
```

### ASCII · D150

```csv
Melsec,D150,Ascii8,equipment/eq01/state/partId,,,
```

ASCII → `"PART-1"` · 0xFF → BadEncoding / null

### X · Y · B · W (HEX) · D · SD · R · TN · CN

A colon counts values. Scaling applies to each item. Use a dot to select a word bit.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,X1A:8,Bit,equipment/eq01/state/inputs,,,
Melsec,D100.3,Bit,equipment/eq01/state/flag,,,
Melsec,W20:4,Int16,equipment/eq01/state/positions,0.01,0,mm
Melsec,TN1,UInt16,equipment/eq01/state/timer,,,
```

[Send changes immediately · RepublishInterval](GATEWAY.md#republish)

## Customize the demo in Visual Studio

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only. Adapt the `EquipmentBehavior` class in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) to your equipment.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
