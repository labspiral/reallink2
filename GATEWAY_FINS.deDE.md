# Omron FINS/TCP-Gateway · FinsGatewayApp

[English](GATEWAY_FINS.md) · [한국어](GATEWAY_FINS.koKR.md) · [简体中文](GATEWAY_FINS.zhCN.md) · [日本語](GATEWAY_FINS.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_FINS.viVN.md) · [Español](GATEWAY_FINS.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs)

Omron FINS/TCP → FinsGatewayApp → MQTT

[![D101 → equipment/eq01/state/fins/speed](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Lesen Sie einen Wert vom Gerät und zeigen Sie ihn an. Das Gateway übersetzt zwischen Gerät und MQTT. Eine CSV-Zeile verbindet eine Geräteadresse mit einem Topic.

| Geräteadresse | MQTT-Topic | Beispiel |
| --- | --- | --- |
| `D101` | `equipment/eq01/state/fins/speed` | `12.5 mm/s` |

1. Öffnen Sie die oben verlinkte CSV-Datei. Suchen Sie die Adresse aus der Tabelle und vergleichen Sie die Topic-Namen.
2. Verbinden Sie in RealLink2 Broker einen Testclient und abonnieren Sie das Topic. Starten Sie das Gateway mit einem Simulator oder Testgerät.
3. Lesen Sie `value` und prüfen Sie `quality`. Bei schlechter Qualität ist der Wert unzuverlässig. Senden an dieses Topic verändert das Gerät nicht.

## Projekt einrichten

1. Wählen Sie in RealLink2 Launcher das Projekt und öffnen Sie **Gateways → Omron FINS/TCP → Zuordnung**. Bei leerer Zuordnung wählen Sie **Beispiele einfügen**. Prüfen Sie Adressen und Themen und speichern Sie `fins.csv` im Instanzordner.
2. Konfigurieren Sie in [fins.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.json) den MQTT-Broker und die Felder `Interval`, `Host`, `Port`, `SourceNode`, `DestinationUnit`.
3. Knoten 0 wählt die automatische Vergabe, Einheit 0 die CPU. Nur lokaler Lesezugriff per FINS/TCP. D, CIO, W, H und A verwenden Wort-Offsets und Bits 0–15. FloatSwap liest das niederwertige Wort zuerst. Pro Zugriff sind bis zu 500 Wörter möglich. UDP wird nicht unterstützt. [Omron W421](https://www.omron-ap.com/data_pdf/mnu/w421-e1-04_cs1w_cj1w-etn21.pdf?id=1992#page=199) · [W342](https://assets.omron.eu/downloads/manual/en/v6/w342_cs_cj_cp_nsj_communications_commands_reference_manual_en.pdf#page=198)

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

Abonnieren Sie vor dem Start `equipment/eq01/state/fins/#`. In der Simulation erscheint `D101` mit 12,5 mm/s unter `equipment/eq01/state/fins/speed`. Prüfen Sie diese JSON-Felder.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Bei Lesefehlern ist der Wert null und quality enthält die Ursache. Nach Verbindungsverlust erfolgt alle zwei Sekunden ein neuer Versuch. Prüfen Sie auch bei Good den Zeitstempel collectedAt.

## FinsGatewayApp

Prüfen Sie die Dateien zuerst mit `--check`. Der zweite Befehl verbindet das Testgerät. Starten und stoppen Sie registrierte Module in Launcher.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Fins"
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project"
```

Bisher nur simuliert. Prüfen Sie vor der Inbetriebnahme Adressen, Datentypen und Abfragelast an einer Test-SPS.

[Änderungen sofort senden · RepublishInterval](GATEWAY.deDE.md#republish)

## Demo in Visual Studio anpassen

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline. Passen Sie die Klasse `EquipmentBehavior` in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) an Ihr Gerät an.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
