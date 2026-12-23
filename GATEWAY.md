# RealLink2 · Gateways

**English** · [한국어](GATEWAY.koKR.md) · [简体中文](GATEWAY.zhCN.md) · [日本語](GATEWAY.jaJP.md) · [Deutsch](GATEWAY.deDE.md) · [Tiếng Việt](GATEWAY.viVN.md) · [Español](GATEWAY.esES.md)

[README](README.md) · [Launcher](LAUNCHER.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

Extend RealLink2 with built-in or custom gateways for PLCs and factory hosts.

## Which factory interface do I need?

Use [SECS/GEM](GATEWAY_SECSGEM.md) to report equipment values, events and alarms. Choose [GEM300](GATEWAY_GEM300.md) when the host also needs to verify carrier slots, schedule jobs and track each wafer back to its slot.

Built-in gateway · [`GATEWAY_GEM300.md`](GATEWAY_GEM300.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## Read a PLC value

1. Start Broker. In Launcher open **Gateways → New gateway**, choose MELSEC and **Built-in**, and enter `PLC01` and the test PLC address.
2. Map `D100` to `equipment/eq01/state/temperature` in the CSV. With a scale of `0.1`, a raw value of `253` means `25.3 °C`.
3. Subscribe to this topic in a Broker test client, then start `PLC01`. Check `value` and `quality` before using the reading.

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

Each instance has its own settings and mapping. Restart the changed module after saving.

## Choose an adapter

| Gateways | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## Send changes immediately

For MELSEC, Modbus TCP, ADS, S7, FINS and the OPC UA client, set `Interval` to `00:00:00.100` and `RepublishInterval` to `00:00:05`. Each poll checks the value and quality. A change sends a message on that poll. An unchanged sample is sent again after five seconds. Zero sends every sample. Choose a refresh interval from one poll to one day, shorter than the receiver’s expiry time.

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## Custom behavior

Open the gateway project separately from the demo solution. The gateway package includes the client dependency. Adapt `EquipmentBehavior.CreatePayload` in the example, publish your EXE and select **Custom EXE** in Launcher.

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
