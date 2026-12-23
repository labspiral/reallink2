# Omron FINS/TCP gateway · FinsGatewayApp

**English** · [한국어](GATEWAY_FINS.koKR.md) · [简体中文](GATEWAY_FINS.zhCN.md) · [日本語](GATEWAY_FINS.jaJP.md) · [Deutsch](GATEWAY_FINS.deDE.md) · [Tiếng Việt](GATEWAY_FINS.viVN.md) · [Español](GATEWAY_FINS.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs)

Omron FINS/TCP → FinsGatewayApp → MQTT

[![D101 → equipment/eq01/state/fins/speed](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

Read one number from a device and show it on a screen. A gateway translates between the device and MQTT. One row in the CSV file pairs a device address with a topic.

| Device address | MQTT topic | Example |
| --- | --- | --- |
| `D101` | `equipment/eq01/state/fins/speed` | `12.5 mm/s` |

1. Open the CSV file linked above. Find the address in the table and check that the topic names match.
2. In RealLink2 Broker connect a test client. Subscribe to the topic in the table. Start the gateway with a simulator or a test device.
3. Read `value` and check `quality`. If quality is bad, the reading is unreliable. Publishing to this topic does not change the device.

## Project setup

1. Select the project in RealLink2 Launcher and open **Gateways → Omron FINS/TCP → Mapping**. For an empty mapping, choose **Insert examples**. Check addresses and topics, then save `fins.csv` in the instance folder.
2. Configure the MQTT broker and `Interval`, `Host`, `Port`, `SourceNode`, `DestinationUnit` in [fins.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.json).
3. Node 0 requests automatic assignment. Unit 0 selects the CPU. Only local FINS/TCP reads are supported. D, CIO, W, H and A use word offsets and bits 0–15. FloatSwap reads the low word first. Each request reads at most 500 words. UDP is unsupported. [Omron W421](https://www.omron-ap.com/data_pdf/mnu/w421-e1-04_cs1w_cj1w-etn21.pdf?id=1992#page=199) · [W342](https://assets.omron.eu/downloads/manual/en/v6/w342_cs_cj_cp_nsj_communications_commands_reference_manual_en.pdf#page=198)

`projects/RealLink1/gateways/Fins/fins.json`

```json
{
  "ClientId": "Fins",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 9600,
  "SourceNode": 0,
  "DestinationUnit": 0
}
```

## fins.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Fins,D100,Int16,equipment/eq01/state/fins/temperature,0.1,0,C
Fins,D101,FloatSwap,equipment/eq01/state/fins/speed,,,mm/s
Fins,D103:3,UInt16,equipment/eq01/state/fins/counts,,,pcs
Fins,CIO10.1,Bit,equipment/eq01/state/fins/ready,,,
Fins,W20.15,Bit,equipment/eq01/state/fins/active,,,
Fins,H30,UInt16,equipment/eq01/state/fins/held,,,
Fins,A40,UInt16,equipment/eq01/state/fins/status,,,
```

Subscribe to `equipment/eq01/state/fins/#` before starting the module. In the simulation, `D101` produces 12.5 mm/s on `equipment/eq01/state/fins/speed`. Check these JSON fields.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

If a read fails, reject the value. The gateway reports a null value and a quality code. After a connection loss it retries every two seconds. Check collectedAt for freshness even when quality is Good.

## FinsGatewayApp

Check the files with `--check` first. The second command connects to the test device. For registered modules, use Launcher to start and stop them.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Fins"
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project"
```

Only simulated peers have been tested. Confirm addresses, types and polling load on a test PLC before deployment.

[Send changes immediately · RepublishInterval](GATEWAY.md#republish)

## Customize the demo in Visual Studio

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only. Adapt the `EquipmentBehavior` class in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) to your equipment.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
