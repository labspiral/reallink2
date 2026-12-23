# Siemens S7-Gateway · S7GatewayApp

[English](GATEWAY_S7.md) · [한국어](GATEWAY_S7.koKR.md) · [简体中文](GATEWAY_S7.zhCN.md) · [日本語](GATEWAY_S7.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_S7.viVN.md) · [Español](GATEWAY_S7.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Lesen Sie einen Wert vom Gerät und zeigen Sie ihn an. Das Gateway übersetzt zwischen Gerät und MQTT. Eine CSV-Zeile verbindet eine Geräteadresse mit einem Topic.

| Geräteadresse | MQTT-Topic | Beispiel |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. Öffnen Sie die oben verlinkte CSV-Datei. Suchen Sie die Adresse aus der Tabelle und vergleichen Sie die Topic-Namen.
2. Verbinden Sie in RealLink2 Broker einen Testclient und abonnieren Sie das Topic. Starten Sie das Gateway mit einem Simulator oder Testgerät.
3. Lesen Sie `value` und prüfen Sie `quality`. Bei schlechter Qualität ist der Wert unzuverlässig. Senden an dieses Topic verändert das Gerät nicht.

## Projekt einrichten

1. Wählen Sie in RealLink2 Launcher das Projekt und öffnen Sie **Gateways → Siemens S7 → Zuordnung**. Bei leerer Zuordnung wählen Sie **Beispiele einfügen**. Prüfen Sie Adressen und Themen und speichern Sie `s7.csv` im Instanzordner.
2. Konfigurieren Sie in [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json) den MQTT-Broker und die Felder `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType`.
3. Freigegebene, nicht optimierte DBs über absolute Adressen lesen. 1 = PG, 2 = OP, 3 = S7-Basis. DB, I, Q und M verwenden Byte-Offsets und Bits 0–7. Pro Zugriff sind bis zu 200 Bytes möglich. Prüfen Sie CPU-Berechtigungen, Rack und Steckplatz. [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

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

Abonnieren Sie vor dem Start `equipment/eq01/state/s7/#`. In der Simulation erscheint `DB1.DBD2` mit 12,5 mm/s unter `equipment/eq01/state/s7/speed`. Prüfen Sie diese JSON-Felder.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Bei Lesefehlern ist der Wert null und quality enthält die Ursache. Nach Verbindungsverlust erfolgt alle zwei Sekunden ein neuer Versuch. Prüfen Sie auch bei Good den Zeitstempel collectedAt.

## S7GatewayApp

Prüfen Sie die Dateien zuerst mit `--check`. Der zweite Befehl verbindet das Testgerät. Starten und stoppen Sie registrierte Module in Launcher.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

Bisher nur simuliert. Prüfen Sie vor der Inbetriebnahme Adressen, Datentypen und Abfragelast an einer Test-SPS.

Nutzen Sie für die 64-Bit-Typen `Int64`, `UInt64` und `Double` Byteadressen. Diese Zeile liest acht Bytes ab Byte 8 im Big-Endian-Format.

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[Änderungen sofort senden · RepublishInterval](GATEWAY.deDE.md#republish)

## Demo in Visual Studio anpassen

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline. Passen Sie die Klasse `EquipmentBehavior` in [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) an Ihr Gerät an.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
