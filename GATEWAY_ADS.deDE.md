# Beckhoff TwinCAT ADS-Gateway · AdsGatewayApp

[English](GATEWAY_ADS.md) · [한국어](GATEWAY_ADS.koKR.md) · [简体中文](GATEWAY_ADS.zhCN.md) · [日本語](GATEWAY_ADS.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_ADS.viVN.md) · [Español](GATEWAY_ADS.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs)

Beckhoff TwinCAT ADS → AdsGatewayApp → MQTT

[![MAIN.Speed → equipment/eq01/state/ads/speed](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Lesen Sie einen Wert vom Gerät und zeigen Sie ihn an. Das Gateway übersetzt zwischen Gerät und MQTT. Eine CSV-Zeile verbindet eine Geräteadresse mit einem Topic.

| Geräteadresse | MQTT-Topic | Beispiel |
| --- | --- | --- |
| `MAIN.Speed` | `equipment/eq01/state/ads/speed` | `12.5 mm/s` |

1. Öffnen Sie die oben verlinkte CSV-Datei. Suchen Sie die Adresse aus der Tabelle und vergleichen Sie die Topic-Namen.
2. Verbinden Sie in RealLink2 Broker einen Testclient und abonnieren Sie das Topic. Starten Sie das Gateway mit einem Simulator oder Testgerät.
3. Lesen Sie `value` und prüfen Sie `quality`. Bei schlechter Qualität ist der Wert unzuverlässig. Senden an dieses Topic verändert das Gerät nicht.

## Projekt einrichten

1. Wählen Sie in RealLink2 Launcher das Projekt und öffnen Sie **Gateways → Beckhoff TwinCAT ADS → Zuordnung**. Bei leerer Zuordnung wählen Sie **Beispiele einfügen**. Prüfen Sie Adressen und Themen und speichern Sie `ads.csv` im Instanzordner.
2. Konfigurieren Sie in [ads.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.json) den MQTT-Broker und die Felder `Interval`, `Host`, `Port`, `TargetNetId`, `TargetPort`, `SourceNetId`, `SourcePort`.
3. Die Quell-ID muss zur SPS-Route passen. Pro Instanz einen eigenen Quellport wählen. Verwenden Sie das freigegebene SPS-Symbol mit passendem Datentyp. Hängen Sie die Elementanzahl an den Arraynamen an. Unterstützt wird klassisches AMS/TCP. Secure ADS ist nicht verfügbar. [Beckhoff AMS](https://infosys.beckhoff.com/content/1033/tc3_ads_intro/115847307.html) · [ADS](https://infosys.beckhoff.com/content/1033/tcplclib_tc2_system/31084171.html)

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

Abonnieren Sie vor dem Start `equipment/eq01/state/ads/#`. In der Simulation erscheint `MAIN.Speed` mit 12,5 mm/s unter `equipment/eq01/state/ads/speed`. Prüfen Sie diese JSON-Felder.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Bei Lesefehlern ist der Wert null und quality enthält die Ursache. Nach Verbindungsverlust erfolgt alle zwei Sekunden ein neuer Versuch. Prüfen Sie auch bei Good den Zeitstempel collectedAt.

## AdsGatewayApp

Prüfen Sie die Dateien zuerst mit `--check`. Der zweite Befehl verbindet das Testgerät. Starten und stoppen Sie registrierte Module in Launcher.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Ads"
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project"
```

Bisher nur simuliert. Prüfen Sie vor der Inbetriebnahme Adressen, Datentypen und Abfragelast an einer Test-SPS.

[Änderungen sofort senden · RepublishInterval](GATEWAY.deDE.md#republish)

## Demo in Visual Studio anpassen

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline. Passen Sie die Klasse `EquipmentBehavior` in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) an Ihr Gerät an.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
