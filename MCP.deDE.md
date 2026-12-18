# RealLink2 MCP — Anlagenzustand mit KI prüfen

[English](MCP.md) · [한국어](MCP.koKR.md) · [简体中文](MCP.zhCN.md) · [日本語](MCP.jaJP.md) · [Tiếng Việt](MCP.viVN.md) · [Español](MCP.esES.md)

[README](README.deDE.md) · [Broker](BROKER.deDE.md) · [Launcher](LAUNCHER.deDE.md)

Über das Model Context Protocol (MCP) kann ein KI-Client auf diesem PC Broker-Themen mit Launcher-Protokollen vergleichen. Beginnen Sie mit Lesezugriff.

> Vision hat Bild F01 verspätet gemeldet. Vergleiche Empfangszeiten mit Vision-Fehlern. Nenne offene Fragen und ändere keinen Modulzustand.

## Apps und Standardadressen

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

Unter **Einstellungen → MCP** im aktuellen Projekt aktivieren, Token ausstellen, einmal kopieren und speichern. Im Streamable-HTTP-Client den Header `Authorization: Bearer <token>` setzen. Jede App hat ein eigenes Token für 30 Tage. Bei Rechteänderungen ein neues ausstellen. Widerruf speichern. Ergebnisse können an den KI-Dienst gehen. Die abtrennbare MCP-Registerkarte zeigt die letzten 250 Zugriffe.

## 1. Broker

Mit `equipment/eq01/` sehen Sie `equipment/eq01/motion/X`. `equipment/eq02/motion/X` bleibt ausgeblendet. Lassen Sie das Feld für alle Themen leer. Schließen Sie das Präfix mit `/` ab und lassen Sie `+` und `#` weg. **Nutzdaten in Auszügen anzeigen** gibt bei Nachrichten bis 4.096 Byte Zahlen, Wahrheitswerte und einzelne JSON-Felder wie `frame` und `value` frei. Das Beobachten ändert den Wert des Themas nicht.

„Hat Vision Bild F01 gesendet?“ Prüfen Sie `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` und `broker_retained`. Ein Themenpräfix verbirgt die globale Clientliste und Summen. Für `frame` JSON-Felder freigeben. Watch erfordert lokale Zustimmung. Einzelne JSON-Tests nur im isolierten Projekt mit Präfix `test-`, Loopback und Freigabe unter `test/` bestätigen. Bei unklarem Ergebnis nicht automatisch wiederholen.

Mit `broker_topology` und der folgenden Suche prüfen Sie die Abonnenten von `test/axis/x`. Ein Themenpräfix verbirgt Abonnenten-IDs. Vergleichen Sie die Korrelationshashes in `broker_traffic`. Aufzeichnungen bleiben lokal.

`broker_topology` · `{"search":"test/axis/+"}`

[Anlagentopologie](BROKER.deDE.md#topology) · [Aufzeichnung mit Auslöser und Offline-Wiedergabe](BROKER.deDE.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

## 2. Launcher

Suchen Sie zuerst das Thema und dann die Protokolle zur Empfangszeit. Eine Client-ID allein belegt keine Zustellung. Für die Textsuche müssen Sie Protokolltexte freigeben.

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

„Warum kam F01 zu spät?“ Prüfen Sie `launcher_modules`, `launcher_metrics` und `launcher_logs`. Für Text und Aufrufliste Protokolldetails freigeben. `launcher_topics` und `launcher_gateway_check` vergleichen Regeln und Zuordnungen offline. Nur freigegebene IDs steuern. Reihenfolge in `launcher_plan` prüfen und Einmalticket innerhalb von 60 Sekunden mit `launcher_execute` verwenden. Lokal bestätigen.

`launcher_modules` zeigt Module in Abhängigkeitsreihenfolge. Prüfen Sie `Health`, `scheduled` und `requires`. Nur erlaubte Voraussetzungen erscheinen. `launcher_plan` ergänzt keine IDs.

Diagnose-ZIP und Symbole sind nur lokal im Launcher verfügbar. MCP bietet keinen Download.

[Abhängigkeiten und Diagnose-ZIP](LAUNCHER.deDE.md#dependencies) · [Zustand der Steuerschleife](LAUNCHER.deDE.md#health) · [Protokolle mehrerer Module hervorheben](LAUNCHER.deDE.md#log-filter)

## Verbindung prüfen

Bei HTTP 401 prüfen Sie App, Projekt und Tokenablauf. Fehlen Werkzeuge, prüfen Sie Rechte und Präfix und verbinden Sie sich erneut. Schreiben Sie echte Token nie in Anfragen oder Code.
