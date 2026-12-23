# RealLink2 · Gateways

[English](GATEWAY.md) · [한국어](GATEWAY.koKR.md) · [简体中文](GATEWAY.zhCN.md) · [日本語](GATEWAY.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY.viVN.md) · [Español](GATEWAY.esES.md)

[README](README.deDE.md) · [Launcher](LAUNCHER.deDE.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

Verbinden Sie SPS und Fabrikrechner über integrierte oder eigene Gateways.

## Welche Schnittstelle braucht der Fabrikrechner?

Mit [SECS/GEM](GATEWAY_SECSGEM.deDE.md) melden Sie Zustandswerte, Ereignisse und Alarme. Mit [GEM300](GATEWAY_GEM300.deDE.md) kann der Host zusätzlich die Belegung des Trägers prüfen, Aufträge einplanen und jeden Wafer bis zur Rückkehr in seinen Platz verfolgen.

Integriertes Gateway · [`GATEWAY_GEM300.deDE.md`](GATEWAY_GEM300.deDE.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## Temperatur einer SPS lesen

1. Starten Sie den Broker. Wählen Sie im Launcher **Gateways → Gateway hinzufügen**, MELSEC und **Integriert**. Geben Sie `PLC01` und die Adresse der Test-SPS ein.
2. Ordnen Sie in der CSV-Datei `D100` dem Topic `equipment/eq01/state/temperature` zu. Mit Faktor `0.1` ergibt der Rohwert `253` eine Temperatur von `25,3 °C`.
3. Abonnieren Sie das Topic im Testclient des Brokers und starten Sie `PLC01`. Prüfen Sie `value` und `quality`.

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

Die Einstellungen und Zuordnungen sind pro ID getrennt. Starten Sie nach dem Speichern das geänderte Modul neu.

## Adapter wählen

| Gateways | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.deDE.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.deDE.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.deDE.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.deDE.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.deDE.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.deDE.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.deDE.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.deDE.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.deDE.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## Änderungen sofort senden

Setzen Sie bei MELSEC, Modbus TCP, ADS, S7, FINS und dem OPC UA Client `Interval` auf `00:00:00.100` und `RepublishInterval` auf `00:00:05`. Der Adapter liest alle 100 ms und sendet Änderungen von Wert oder Qualität sofort. Gleiche Werte sendet er nach fünf Sekunden erneut. 0 sendet jeden Messwert. Wählen Sie mindestens das Leseintervall, höchstens einen Tag und weniger als die Gültigkeitsdauer beim Empfänger.

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## Eigenes Gateway entwickeln

Öffnen Sie das Gateway-Projekt separat. NuGet installiert auch das Clientpaket. Passen Sie im Beispiel `EquipmentBehavior.CreatePayload` an, veröffentlichen Sie die EXE und wählen Sie im Launcher **Eigene EXE**.

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
