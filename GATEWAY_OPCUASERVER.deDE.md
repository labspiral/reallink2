# OPC UA Server-Gateway · OpcUaServerGatewayApp

[English](GATEWAY_OPCUASERVER.md) · [한국어](GATEWAY_OPCUASERVER.koKR.md) · [简体中文](GATEWAY_OPCUASERVER.zhCN.md) · [日本語](GATEWAY_OPCUASERVER.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_OPCUASERVER.viVN.md) · [Español](GATEWAY_OPCUASERVER.esES.md)

[Gateway-Übersicht](LAUNCHER.deDE.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.deDE.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## Erste Schritte

Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.

> Prüfen Sie mit `--check` die Dateien ohne Verbindung. Kontrollieren Sie vor dem Start die Adresse des Testgeräts.

Zeigen Sie die MQTT-Temperatur im OPC-UA-Client an. Starten Sie das Server-Gateway. Senden Sie das JSON unten ohne Retain an `equipment/eq01/state/temperature`. Lesen Sie `Chamber.Temperature` im OPC-UA-Client. Der Wert sollte `25.3` sein.

```json
{"value":25.3,"quality":"Good"}
```

Erstellen Sie in Launcher einen **OPC UA Server** und verbinden Sie sich mit `opc.tcp://HOST:4841/RealLink2`.

Prüfen Sie beide Zertifikate, bevor Sie ihnen vertrauen.

Der Server verwendet `server-pki`.

Standard sind SignAndEncrypt und anonyme Benutzer.

Beschränken Sie den Netzwerkzugriff.

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

Veröffentlichen Sie ohne Retain.

Lesen oder abonnieren Sie den Knoten unter **Objects → RealLink2**.

Fehlende, ungültige oder abgelaufene Werte haben schlechte Qualität.

Die Standardfrist beträgt 30 Sekunden.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

Veröffentlichen Sie `[1,2,3]` ohne Retain. `Line.Speed` liefert drei Double-Werte als Array. Eine falsche Länge ergibt `BadTypeMismatch`. Das nächste gültige Array stellt den Wert wieder her. `OpcCommand` akzeptiert nur Einzelwerte.

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

Befehle sind anfangs gesperrt.

Aktivieren Sie Verschlüsselung und `AllowCommands` und entfernen Sie das Kommentarzeichen in der CSV.

Schreiben stellt einen Befehl mit QoS 0 ohne Retain in die Warteschlange.

Prüfen Sie die Ausführung über ein separates Ergebnisthema.

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
