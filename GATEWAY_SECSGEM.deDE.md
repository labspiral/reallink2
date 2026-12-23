# SECS/GEM-Gateway · SecsGemGatewayApp

[English](GATEWAY_SECSGEM.md) · [한국어](GATEWAY_SECSGEM.koKR.md) · [简体中文](GATEWAY_SECSGEM.zhCN.md) · [日本語](GATEWAY_SECSGEM.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_SECSGEM.viVN.md) · [Español](GATEWAY_SECSGEM.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.deDE.md) · Verfolgen Sie drei Wafer in die Prüfkammer und zurück zum ursprünglichen Platz.

MQTT → SecsGemGatewayApp → HSMS-SS (passiv) → Host

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Das Gateway wartet auf den Host. Verbinden Sie den Testhost. Senden Sie `25.3` ohne Retain an `equipment/eq01/state/temperature`. Fragen Sie mit `S1F3` die Statusnummer `101` ab. Die Antwort `S1F4` sollte `25.3` enthalten.

SVID benennt einen Statuswert, CEID ein Ereignis. RPTID bestimmt die mitgesendeten Werte. ALID benennt einen Alarm.

## Projekt einrichten

1. Wählen Sie in RealLink2 Launcher das Projekt und öffnen Sie **Gateways → SECS/GEM → Zuordnung**. Bei leerer Zuordnung wählen Sie **Beispiele einfügen**. Prüfen Sie Adressen und Themen und speichern Sie `secsgem.csv` im Instanzordner.
2. Konfigurieren Sie in [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json) den MQTT-Broker und die Felder `GemBind`, `GemPort`, `DeviceId`, `MaxAge`.
3. Das passive HSMS-SS-Gerät wartet an `GemBind:GemPort` (Beispiel `127.0.0.1:5001`). Verwenden Sie dieselbe DeviceId auf beiden Seiten. Vor dem MQTT-Test verbindet sich der aktive Host und sendet zuerst S1F13 und dann S1F17.

Prüfen Sie die Dateien zuerst mit `--check`. Der zweite Befehl verbindet das Testgerät. Starten und stoppen Sie registrierte Module in Launcher.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## HSMS-Timer und Monitor

Geben Sie im Launcher unter **Gateways → SECS/GEM** Millisekunden ein.

Speichern Sie und starten Sie das Modul neu.

`secsgem.json` verwendet `TimeSpan`.

Der aktive Host legt die Wartezeit T5 für einen erneuten Verbindungsaufbau fest.

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | Antwort auf einen Bericht abwarten, bei Ablauf den nächsten Bericht senden |
| `T6` | 5000 | Antwort auf Linktest abwarten |
| `T7` | 10000 | Nach dem Verbindungsaufbau auf Select warten |
| `T8` | 5000 | Abstand zwischen Bytes eines Frames |
| `LinkTestInterval` | 60000 | Intervall für regelmäßige Linktests |

`LinkTestEnabled` und `TraceMessages` sind standardmäßig aus. Nach Ablauf von T6, T7 oder T8 wird die Verbindung geschlossen und der nächste Host kann sich verbinden. Die Größe ist ohne Längenfeld auf 2 MiB begrenzt.

Wählen Sie ein SECS/GEM-Modul und klicken Sie auf **HSMS**.

Der Monitor zeigt SVID- und ECID-Werte mit Einheiten, den ALID-Status, CEID-RPTID-Zuordnungen sowie die VIDs und Werte der Berichte.

`—` steht für fehlende oder ungültige Werte.

DVID-Werte stehen nur im zugehörigen S6F11-Ereignis.

Das **HSMS / SECS-II-Protokoll** zeigt Richtung, Systembytes, SxFy, W-Bit und typisierte Werte.

Filtern Sie nach ID, Topic oder SxFy oder pausieren Sie die Anzeige.

Die letzten 200 Einträge bleiben im Speicher.

Lange Elemente werden gekürzt und die Inhalte von S7F3 und S7F6 ausgeblendet.

Andere Nachrichten können Anlagendaten enthalten.

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## MQTT-Themen

Wählen Sie in RealLink2 Broker **Neuer Client → Verbinden**.

Geben Sie unter **Sendethema** das genaue Thema ein, wählen Sie QoS 1, deaktivieren Sie **Retain** und klicken Sie auf **Senden**.

Verwenden Sie die JSON-Zahl `25.3` für SVID 101 und den Klartext `PASS` für CEID 1001.

Falls MELSEC bereits D100 auf diesem Thema veröffentlicht, lassen Sie die erste Veröffentlichung aus.

Das Gateway übernimmt das Status-JSON direkt.

| Zielthema | Nutzdaten | Hostantwort |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | Text `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

Fragen Sie SVID 101 innerhalb von MaxAge ab. Eine Kopie auf `equipment/eq01/#` bestätigt nur die MQTT-Zustellung. Nach Bestätigung durch S6F12 erscheint `CEID 1001: accepted` im Gateway-Protokoll.

### Ereignis mit C# veröffentlichen · PublishAsync

Fügen Sie das NuGet-Paket `SpiralLab.RealLink2` zu einer .NET 10-Konsolenanwendung hinzu. Das Beispiel verbindet sich mit `127.0.0.1:1883`.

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

## Berichte und Grenzen

| Nachricht | Funktion |
| --- | --- |
| S1F1/13/15/17 | Identifikation, Kommunikationsaufbau, offline oder online gehen |
| S1F3/11, S2F17 | Werte in Anfragereihenfolge, SVID-Namen und Einheiten, UTC-Zeit |
| S2F33/35/37 | Berichte definieren, CEIDs verknüpfen, Meldungen ein- oder ausschalten |
| S6F11/12 | Werte beim Eintreffen des Ereignisses erfassen und Bestätigung abwarten |
| S6F15/16, S6F19/20 | Abfrage per CEID oder RPTID auch bei ausgeschalteten Meldungen |
| S5F1/2, S5F3/5/7 | Alarme setzen und zurücksetzen, Meldungen konfigurieren, alle oder freigeschaltete Alarme abfragen |
| S14F1/2 | Abfrage nach ASCII-Typ, ID und Attributnamen bei leerem Bereich und Filter |
| S16F19/20 | Aktuelle ProcessJob-Objekte mit PRState von 0 bis 255 |

Anfangs enthält der Bericht den Ereignistext.

Definieren Sie über S2F33 die RPTID 41 mit VID 101, verknüpfen Sie sie über S2F35 mit CEID 1001 und aktivieren Sie die Meldung über S2F37.

Senden Sie erneut `PASS`, um die Temperatur zum Ereigniszeitpunkt zu melden.

Im dynamischen Modus bleibt die Berichtsliste für unverknüpfte Ereignisse leer.

Ungültige Sammelanfragen lassen die Konfiguration unverändert.

Stellen Sie jedem Thema `equipment/eq01/` voran.

Jede Nachricht ersetzt das vollständige Objekt.

Verwenden Sie ASCII-Zeichenketten, endliche Zahlen, boolesche Werte oder eindimensionale Arrays.

Aktualisieren Sie Objekte und SVIDs innerhalb von MaxAge.

Fehlende, abgelaufene oder ungültige SVIDs liefern eine leere Liste.

Alarme melden nur Änderungen des booleschen Zustands.

| Themensuffix | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

IDs sind Ganzzahlen von 0 bis 4294967295.

Maximal 256 Berichtsdefinitionen insgesamt, 32 Berichte und 128 Werte pro Ereignis sowie 256 wartende Meldungen sind möglich.

Ein Neustart löscht die Definitionen.

Mit S2F43 können Sie bis zu 128 Offline-Meldungen (S5F1 und S6F11) im Arbeitsspeicher puffern.

Fordern Sie die erneute Übertragung vor dem Prozessende mit S6F23 an.

Die Attribute sind projektspezifische Beispiele.

Für die Trägerprüfung, das Anlegen von Aufträgen und die Waferverfolgung wählen Sie [GEM300](GATEWAY_GEM300.deDE.md). Die Anlagensteuerung entscheidet über die Ausführung des Rezepts.

Die angepasste Demo akzeptiert nur den Diagnosebefehl `DEMO_LOG` als Fernbefehl. Testen Sie `START` im [GEM-Anlagenbeispiel](DEMOS.deDE.md#gem-start).

Testhost · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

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

Das passive Gerät wartet auf den Host.

Stellen Sie mit S1F13 die Kommunikation her und wechseln Sie mit S1F17 in den Online-Zustand.

Erfassen Sie SVID 101 über S2F23.

Der Host bestätigt S6F1 mit S6F2 und S6F11 mit S6F12.

Offline-Berichte liegen nur im Arbeitsspeicher.

Geprüft wurden einzelne Szenarien.

Die E30-Konformität ist offen.

Definieren Sie den Bericht mit S2F33, verknüpfen Sie ihn über S2F35 mit einer CEID und aktivieren Sie ihn mit S2F37.

Vergleichen Sie S6F11 mit den Werten zum Ereigniszeitpunkt.

Beim Beenden gehen Offline-Berichte verloren.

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

Ereignis 1001 enthält Ergebnis und Stückzahl in einer Nachricht.

Definieren Sie Bericht 41 mit den VIDs 101, 301, 302 und 401, verknüpfen Sie ihn mit 1001 und aktivieren Sie das Ereignis.

Fehlende Werte bleiben leer.

Gerätekonstanten sind standardmäßig schreibgeschützt. Mit Constants kann die Steuerung eine Änderung bestätigen.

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

## Die Steuerung entscheidet über START

Ergänzen Sie `secsgem.csv` in einem isolierten Testprojekt. Beginnen Sie mit den ersten drei Zeilen. Für Constants muss ECID 401 erhalten bleiben. Je Anfragetopic darf nur ein Modul antworten. Sobald ein Befehl eingetragen ist, werden nicht gelistete Befehle auch bei vorhandenem Handler abgewiesen.

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

Senden Sie nach S1F13 und S1F17 diesen Zustand ohne Retain an `cell/equipment`. Wählen Sie einen Abstand unter `MaxAge`. Prüfen Sie `online`, `remote` und `equipmentFresh` auf `cell/gem`. Mit `remote=false` erhält der Host HCACK 2, ohne dass START die Steuerung erreicht.

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

Geben Sie die Fernsteuerung frei und fordern Sie START mit S2F41 an. Die Steuerung prüft die Verriegelungen und antwortet auf die Anfrage mit `ReplyAsync` und derselben `commandId`. HCACK 4 bestätigt die Annahme. Melden Sie den Abschluss separat. Eine falsche ID oder keine Antwort innerhalb der halben T3-Zeit (höchstens 5 s) ergibt Code 2. Es gibt keine automatische Wiederholung. Prüfen Sie die Anlage vor einem erneuten Versuch.

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants erfordert Remote. Übernehmen Sie alle Werte gemeinsam und senden Sie die tatsächlichen ECVAL auf den ursprünglichen Topics. Terminal sendet im Zustand Online eine oder mehrere Zeilen ans HMI. Bestätigen Sie erst nach erfolgreicher Änderung oder Anzeige mit 0. Ersetzen Sie `abc` durch die empfangene ID.

HSMS bleibt passiv. Mit `InitiateCommunication` sendet das Gerät S1F13 nach Select. `PersistReports` speichert S2F33/35/37 in `secsgem-reports.json`. Bei geänderter Geräte-ID oder Variablen- und Ereigniszuordnung sichern und verschieben Sie die Datei und definieren Sie die Berichte neu. S6F17/21 liefern ID und Wert. S9F1/3/5/7/9 melden Fehler bei Geräte-ID, Stream, Funktion, Daten oder Zeitüberschreitung. Prüfen Sie die Abläufe am Zielhost.

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## Demo in Visual Studio anpassen

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline. Passen Sie die Klasse `EquipmentBehavior` in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) an Ihr Gerät an.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
