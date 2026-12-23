# Modbus TCP-Gateway · ModbusGatewayApp

[English](GATEWAY_MODBUS.md) · [한국어](GATEWAY_MODBUS.koKR.md) · [简体中文](GATEWAY_MODBUS.zhCN.md) · [日本語](GATEWAY_MODBUS.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_MODBUS.viVN.md) · [Español](GATEWAY_MODBUS.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)

Modbus TCP → ModbusGatewayApp → MQTT

[![HR0 × 0.01 → equipment/eq01/state/pressure](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Lesen Sie einen Wert vom Gerät und zeigen Sie ihn an. Das Gateway übersetzt zwischen Gerät und MQTT. Eine CSV-Zeile verbindet eine Geräteadresse mit einem Topic.

| Geräteadresse | MQTT-Topic | Beispiel |
| --- | --- | --- |
| `HR0` | `equipment/eq01/state/pressure` | `1.25 bar` |

1. Öffnen Sie die oben verlinkte CSV-Datei. Suchen Sie die Adresse aus der Tabelle und vergleichen Sie die Topic-Namen.
2. Verbinden Sie in RealLink2 Broker einen Testclient und abonnieren Sie das Topic. Starten Sie das Gateway mit einem Simulator oder Testgerät.
3. Lesen Sie `value` und prüfen Sie `quality`. Bei schlechter Qualität ist der Wert unzuverlässig. Senden an dieses Topic verändert das Gerät nicht.

## Projekt einrichten

1. Wählen Sie in RealLink2 Launcher das Projekt und öffnen Sie **Gateways → Modbus TCP → Zuordnung**. Bei leerer Zuordnung wählen Sie **Beispiele einfügen**. Prüfen Sie Adressen und Themen und speichern Sie `modbus.csv` im Instanzordner.
2. Konfigurieren Sie in [modbus.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.json) den MQTT-Broker und die Felder `Modbus`, `ModbusPort`, `UnitId`, `Interval`.
3. Adressen beginnen bei 0. Standardwerte sind Port 502 und UnitId 1. C und DI verwenden FC01 und FC02 für bis zu 2.000 Bits, HR und IR verwenden FC03 und FC04 für bis zu 125 Wörter. HR16 und HR16.0 stammen aus derselben Abfrage. Bit 0 ist das niederwertigste Bit. Abonnieren Sie für HR16.15 zusätzlich `equipment/eq01/alarm/vacuum`.

Prüfen Sie die Dateien zuerst mit `--check`. Der zweite Befehl verbindet das Testgerät. Starten und stoppen Sie registrierte Module in Launcher.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Modbus"
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project"
```

## MQTT-Themen

Wählen Sie in RealLink2 Broker **Neuer Client → Verbinden**.

Geben Sie `equipment/eq01/state/pressure` ein und wählen Sie **Abonnieren**.

Mit `equipment/eq01/state/+` abonnieren Sie alle Themen direkt unter `state`.

Das Gateway liest nur.

Nachrichten an diese Themen ändern keine Gerätewerte.

| Adresse | Thema abonnieren | Beispiel oder Typ |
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

### Messwerte mit C# lesen · SubscribeAsync

Fügen Sie das NuGet-Paket `SpiralLab.RealLink2` zu einer .NET 10-Konsolenanwendung hinzu.

Das Beispiel verbindet sich mit `127.0.0.1:1883`.

`TryRead` liest den lokalen Cache.

Warten Sie bis zu zehn Sekunden auf den ersten Wert.

Verwenden Sie ihn nur, wenn `quality` gleich `Good` und `value` ungleich null ist.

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

Die Bytefolge gilt auch für Zahlen mit vier Wörtern.

Für 16-Bit-Ganzzahlen ist nur ByteSwap verfügbar.

ASCII-Längen zählen Zeichen.

Leerzeichen und NUL am Ende werden entfernt.

Für exakte 64-Bit-Ganzzahlen lassen Sie Scale und Offset leer und verwenden einen JSON-Parser mit Ganzzahlunterstützung.

Ausnahmen wie `ModbusException2` betreffen nur den fehlerhaften Block.

| 16 Bit | 32 Bit | 64 Bit | ASCII |
| --- | --- | --- | --- |
| Int16, UInt16 | Int32, UInt32, Float | Int64, UInt64, Double | Ascii4, Ascii8, Ascii16, Ascii32 |

| Float | FloatSwap | FloatByteSwap | FloatReverse |
| --- | --- | --- | --- |
| ABCD | CDAB | BADC | DCBA |

[Quellen · Modbus](https://www.modbus.org/docs/Modbus_Application_Protocol_V1_1b3.pdf)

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

Nach dem Doppelpunkt steht die Anzahl der Werte. Skalierung und Offset gelten je Element. Der Punkt wählt ein Bit im Wort.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR600:2,FloatSwap,equipment/eq01/state/flows,,,L/min
Modbus,C16:8,Bit,equipment/eq01/state/outputs,,,
Modbus,IR100:4,UInt16,equipment/eq01/state/levels,0.1,0,mm
```

[Änderungen sofort senden · RepublishInterval](GATEWAY.deDE.md#republish)

## Demo in Visual Studio anpassen

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline. Passen Sie die Klasse `EquipmentBehavior` in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) an Ihr Gerät an.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
