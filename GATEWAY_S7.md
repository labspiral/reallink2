# Siemens S7 gateway · S7GatewayApp

**English** · [한국어](GATEWAY_S7.koKR.md) · [简体中文](GATEWAY_S7.zhCN.md) · [日本語](GATEWAY_S7.jaJP.md) · [Deutsch](GATEWAY_S7.deDE.md) · [Tiếng Việt](GATEWAY_S7.viVN.md) · [Español](GATEWAY_S7.esES.md)

[Gateway overview](LAUNCHER.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## Start here

Start the RealLink2 broker. It forwards messages between apps.

> Use `--check` to check the files without connecting. Before starting, verify the address of the test device.

Read one number from a device and show it on a screen. A gateway translates between the device and MQTT. One row in the CSV file pairs a device address with a topic.

| Device address | MQTT topic | Example |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. Open the CSV file linked above. Find the address in the table and check that the topic names match.
2. In RealLink2 Broker connect a test client. Subscribe to the topic in the table. Start the gateway with a simulator or a test device.
3. Read `value` and check `quality`. If quality is bad, the reading is unreliable. Publishing to this topic does not change the device.

## Project setup

1. Select the project in RealLink2 Launcher and open **Gateways → Siemens S7 → Mapping**. For an empty mapping, choose **Insert examples**. Check addresses and topics, then save `s7.csv` in the instance folder.
2. Configure the MQTT broker and `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType` in [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json).
3. Read accessible, non-optimized DBs by absolute address. 1 = PG, 2 = OP, 3 = S7 basic. DB, I, Q and M use byte offsets and bits 0–7. Each read covers at most 200 bytes. Check CPU permissions and the rack and slot with the PLC owner. [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

`projects/RealLink1/gateways/S7/s7.json`

```json
{
  "ClientId": "S7",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 102,
  "Rack": 0,
  "Slot": 1,
  "ConnectionType": 1
}
```

## s7.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
S7,DB1.DBW0,Int16,equipment/eq01/state/s7/temperature,0.1,0,C
S7,DB1.DBD2,Float,equipment/eq01/state/s7/speed,,,mm/s
S7,DB1.DBX6.1,Bit,equipment/eq01/state/s7/ready,,,
S7,DB1.DBW8:3,UInt16,equipment/eq01/state/s7/counts,,,pcs
S7,M10.3,Bit,equipment/eq01/state/s7/active,,,
S7,IB0,Byte,equipment/eq01/state/s7/input,,,
S7,QW2,UInt16,equipment/eq01/state/s7/output,,,
```

Subscribe to `equipment/eq01/state/s7/#` before starting the module. In the simulation, `DB1.DBD2` produces 12.5 mm/s on `equipment/eq01/state/s7/speed`. Check these JSON fields.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

If a read fails, reject the value. The gateway reports a null value and a quality code. After a connection loss it retries every two seconds. Check collectedAt for freshness even when quality is Good.

## S7GatewayApp

Check the files with `--check` first. The second command connects to the test device. For registered modules, use Launcher to start and stop them.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

Only simulated peers have been tested. Confirm addresses, types and polling load on a test PLC before deployment.

Use a byte address for 64-bit `Int64`, `UInt64` and `Double`. The following row reads eight bytes starting at byte 8 in big-endian order.

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[Send changes immediately · RepublishInterval](GATEWAY.md#republish)

## Customize the demo in Visual Studio

F5 starts the gateway module using local JSON and CSV. Check the endpoints first. Use `--check` for offline validation only. Adapt the `EquipmentBehavior` class in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) to your equipment.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
