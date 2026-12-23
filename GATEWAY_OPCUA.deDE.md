# OPC UA Client-Gateway · OpcUaGatewayApp

[English](GATEWAY_OPCUA.md) · [한국어](GATEWAY_OPCUA.koKR.md) · [简体中文](GATEWAY_OPCUA.zhCN.md) · [日本語](GATEWAY_OPCUA.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_OPCUA.viVN.md) · [Español](GATEWAY_OPCUA.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)

OPC UA → OpcUaGatewayApp → MQTT

[![i=2258 → equipment/eq01/state/serverTime](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Lesen Sie einen Wert vom Gerät und zeigen Sie ihn an. Das Gateway übersetzt zwischen Gerät und MQTT. Eine CSV-Zeile verbindet eine Geräteadresse mit einem Topic.

| Geräteadresse | MQTT-Topic | Beispiel |
| --- | --- | --- |
| `i=2258` | `equipment/eq01/state/serverTime` | `2026-12-12T01:00:00Z` |

1. Öffnen Sie die oben verlinkte CSV-Datei. Suchen Sie die Adresse aus der Tabelle und vergleichen Sie die Topic-Namen.
2. Verbinden Sie in RealLink2 Broker einen Testclient und abonnieren Sie das Topic. Starten Sie das Gateway mit einem Simulator oder Testgerät.
3. Lesen Sie `value` und prüfen Sie `quality`. Bei schlechter Qualität ist der Wert unzuverlässig. Senden an dieses Topic verändert das Gerät nicht.

## Projekt einrichten

1. Wählen Sie in RealLink2 Launcher das Projekt und öffnen Sie **Gateways → OPC UA Client → Zuordnung**. Bei leerer Zuordnung wählen Sie **Beispiele einfügen**. Prüfen Sie Adressen und Themen und speichern Sie `opcua.csv` im Instanzordner.
2. Konfigurieren Sie in [opcua.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.json) den MQTT-Broker und die Felder `OpcEndpoint`, `OpcSecurity`, `Interval`.
3. Verwenden Sie Auto mit NodeId oder ExpandedNodeId. Bei wechselnden Namensraumindizes hilft `nsu=urn:plant;s=Chamber.Temperature`. Die URI wird beim Sitzungsstart aufgelöst. Das lokale Beispiel deaktiviert die Sicherheit für isolierte Tests. Neue Launcher-Projekte verlangen standardmäßig Signatur und Verschlüsselung. Prüfen Sie Zertifikate, bevor Sie ihnen im Projektordner `pki` vertrauen.

Prüfen Sie die Dateien zuerst mit `--check`. Der zweite Befehl verbindet das Testgerät. Starten und stoppen Sie registrierte Module in Launcher.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\OpcUa"
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project"
```

## MQTT-Themen

Wählen Sie in RealLink2 Broker **Neuer Client → Verbinden**.

Geben Sie `equipment/eq01/state/serverTime` ein und wählen Sie **Abonnieren**.

Mit `equipment/eq01/state/+` abonnieren Sie alle Themen direkt unter `state`.

Das Gateway liest nur.

Nachrichten an diese Themen ändern keine Gerätewerte.

| Adresse | Thema abonnieren | Beispiel oder Typ |
| --- | --- | --- |
| i=2258 | `equipment/eq01/state/serverTime` | UTC |
| i=2257 | `equipment/eq01/state/startTime` | UTC |
| i=2261 | `equipment/eq01/state/productName` | String |
| i=2264 | `equipment/eq01/state/softwareVersion` | String |
| i=2265 | `equipment/eq01/state/buildNumber` | String |

```json
{
  "value": "2026-12-12T01:00:00Z",
  "unit": "",
  "quality": "Good",
  "sourceTime": "2026-12-12T01:00:00Z",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-opcua" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/serverTime";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine(value.GetDateTime().ToString("O"));
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

### OPC UA · StatusCode

Bei fehlendem Namensraum meldet der betroffene Knoten `BadNodeIdUnknown`, vor dem ersten Wert `BadWaitingForInitialData`.

Bei schlechter oder unsicherer Qualität und bei nicht unterstützten Arrays ist der Wert null.

Solange das Abonnement aktiv ist, wird der letzte Wert im eingestellten Zeitabstand (`Interval`) erneut veröffentlicht.

## opcua.csv

Das OPC-UA-Gateway ist ein reiner Leseclient.

Address bezeichnet das Gerätetag, NodeId den tatsächlichen Serverknoten.

Length 1 steht für einen Einzelwert, 10 für ein Array mit zehn Werten.

Ein leeres Feld erlaubt beides.

DataType prüft den Typ, DisplayName benennt den Messwert.

Bei Abweichungen erscheint null mit BadLength oder BadTypeMismatch.

Der Server legt die Zugriffsrechte fest.

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,i=2258,DateTime,equipment/eq01/state/serverTime,,,,i=2258,1,serverTime
OpcUa,i=2257,DateTime,equipment/eq01/state/startTime,,,,i=2257,1,startTime
OpcUa,i=2261,String,equipment/eq01/state/productName,,,,i=2261,1,productName
OpcUa,i=2264,String,equipment/eq01/state/softwareVersion,,,,i=2264,1,softwareVersion
OpcUa,i=2265,String,equipment/eq01/state/buildNumber,,,,i=2265,1,buildNumber
```

[opcua-nodes.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua-nodes.csv) · D, M, X, Y, L, B, F, T, TC, C, CC, S, Z, E, R

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,D100,Int16,equipment/eq01/state/LineSpeed,,,,ns=2;s=D100,10,LineSpeed
OpcUa,D110,UInt16,equipment/eq01/state/Status,,,,ns=2;s=D110,1,Status
OpcUa,M10,Bool,equipment/eq01/state/ManualMode,,,,ns=2;s=M10,1,ManualMode
OpcUa,X1A,Bool,equipment/eq01/state/Input1,,,,ns=2;s=X1A,1,Input1
```

`ns=2;s=D100` → `Int16[10]` → `equipment/eq01/state/LineSpeed`

`BadLength` / `BadTypeMismatch` → `{"value":null}`

Quellzeitstempel älter als `MaxAge` ergeben `BadOutOfDate`. Null deaktiviert die Prüfung. · [OPC UA Server](GATEWAY_OPCUASERVER.deDE.md)

[Änderungen sofort senden · RepublishInterval](GATEWAY.deDE.md#republish)

## Demo in Visual Studio anpassen

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline. Passen Sie die Klasse `EquipmentBehavior` in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) an Ihr Gerät an.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
