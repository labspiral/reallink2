# Beckhoff TwinCAT ADS gateway · AdsGatewayApp

**English** · [한국어](GATEWAY_ADS.koKR.md) · [简体中文](GATEWAY_ADS.zhCN.md) · [日本語](GATEWAY_ADS.jaJP.md) · [Deutsch](GATEWAY_ADS.deDE.md) · [Tiếng Việt](GATEWAY_ADS.viVN.md) · [Español](GATEWAY_ADS.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs)

Beckhoff TwinCAT ADS → AdsGatewayApp → MQTT

[![MAIN.Speed → equipment/eq01/state/ads/speed](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

Read one number from a device and show it on a screen. A gateway translates between the device and MQTT. One row in the CSV file pairs a device address with a topic.

| Device address | MQTT topic | Example |
| --- | --- | --- |
| `MAIN.Speed` | `equipment/eq01/state/ads/speed` | `12.5 mm/s` |

1. Open the CSV file linked above. Find the address in the table and check that the topic names match.
2. In RealLink2 Broker connect a test client. Subscribe to the topic in the table. Start the gateway with a simulator or a test device.
3. Read `value` and check `quality`. If quality is bad, the reading is unreliable. Publishing to this topic does not change the device.

## Project setup

1. Select the project in RealLink2 Launcher and open **Gateways → Beckhoff TwinCAT ADS → Mapping**. For an empty mapping, choose **Insert examples**. Check addresses and topics, then save `ads.csv` in the instance folder.
2. Configure the MQTT broker and `Interval`, `Host`, `Port`, `TargetNetId`, `TargetPort`, `SourceNetId`, `SourcePort` in [ads.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.json).
3. Use the source Net ID registered in the PLC route. Choose a unique source port per instance. Use a published symbol with its exact PLC type. For an array, append the element count to the array name. This adapter uses classic AMS/TCP, not Secure ADS. [Beckhoff AMS](https://infosys.beckhoff.com/content/1033/tc3_ads_intro/115847307.html) · [ADS](https://infosys.beckhoff.com/content/1033/tcplclib_tc2_system/31084171.html)

`projects/RealLink1/gateways/Ads/ads.json`

```json
{
  "ClientId": "Ads",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 48898,
  "TargetNetId": "127.0.0.1.1.1",
  "TargetPort": 851,
  "SourceNetId": "127.0.0.2.1.1",
  "SourcePort": 32000
}
```

## ads.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Ads,MAIN.Speed,Float,equipment/eq01/state/ads/speed,,,mm/s
Ads,MAIN.Ready,Bool,equipment/eq01/state/ads/ready,,,
Ads,GVL.Count,UInt32,equipment/eq01/state/ads/count,,,pcs
Ads,GVL.Temp:3,Int16,equipment/eq01/state/ads/temperature,0.1,0,C
Ads,MAIN.Lot,Ascii8,equipment/eq01/state/ads/lot,,,
```

Subscribe to `equipment/eq01/state/ads/#` before starting the module. In the simulation, `MAIN.Speed` produces 12.5 mm/s on `equipment/eq01/state/ads/speed`. Check these JSON fields.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

If a read fails, reject the value. The gateway reports a null value and a quality code. After a connection loss it retries every two seconds. Check collectedAt for freshness even when quality is Good.

## AdsGatewayApp

Check the files with `--check` first. The second command connects to the test device. For registered modules, use Launcher to start and stop them.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Ads"
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project"
```

Only simulated peers have been tested. Confirm addresses, types and polling load on a test PLC before deployment.

[Send changes immediately · RepublishInterval](GATEWAY.md#republish)

## Customize the demo in Visual Studio

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only. Adapt the `EquipmentBehavior` class in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) to your equipment.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
