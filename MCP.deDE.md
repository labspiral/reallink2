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

Welcher Client hat sich vor dem Zeitablauf neu verbunden? `broker_health` zeigt den Zustand, `broker_client_timeline` den Verlauf, `broker_transactions` die Antworten und `broker_topology` die Empfangsintervalle. `broker_explorer` mit `{"path":"motion"}` zeigt die nächste Ebene.

Ein Präfix blendet globale Zustandsdaten und den Clientverlauf aus. Anfrage und Antwort müssen im erlaubten Bereich liegen. `broker_topics` und `broker_retained` geben freigegebene Felder nur mit Leserecht für Nutzdaten zurück. Abfragen können weder löschen noch wiedergeben.

[`broker_transactions`](BROKER.deDE.md#sessions) · `{"search":"motion/x/#","limit":10}`

Erhält ein neuer Client einen älteren Wert, folgen Sie dem [Retain-Beispiel](BROKER.deDE.md#retained-example). Übergeben Sie `{"topics":["test/fields"]}` an `broker_topics` und `broker_retained`. Die erste Abfrage zeigt die jüngste Beobachtung im Nachrichtenverlauf, die zweite den gespeicherten Wert für neue Abonnenten. Ein leerer Verlauf belegt keine Löschung.

## 2. Launcher

Suchen Sie zuerst das Thema und dann die Protokolle zur Empfangszeit. Eine Client-ID allein belegt keine Zustellung. Für die Textsuche müssen Sie Protokolltexte freigeben.

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

„Warum kam F01 zu spät?“ Prüfen Sie `launcher_modules`, `launcher_metrics` und `launcher_logs`. Für Text und Aufrufliste Protokolldetails freigeben. `launcher_topics` und `launcher_gateway_check` vergleichen Regeln und Zuordnungen offline. Nur freigegebene IDs steuern. Reihenfolge in `launcher_plan` prüfen und Einmalticket innerhalb von 60 Sekunden mit `launcher_execute` verwenden. Lokal bestätigen.

Bei `launcher_gateway_check` zeigt `expectsReply`, ob die Steuerung antworten soll. `elementCount` gibt die konfigurierte Anzahl von Werten an. Die Prüfung liest nur die Zuordnung und sendet keine Befehle.

Fragen Sie „Welches GEM300-Modul benötigt eine Wiederherstellung?“ `launcher_gem300` zeigt mit `ids` und `limit` Status und Anzahl der Aufträge für zugelassene Module. Träger-IDs, Rezepte und einzelne Aufträge erfordern Leserechte für Inhalte. Befehle sind ausgeschlossen. `equipmentFresh` und `portFresh` zeigen an, ob die Berichte von Gerät und Port noch gültig sind. Fehlt der Wert für `equipmentFresh`, liefert das Gateway diese Information nicht. [GEM300](GATEWAY_GEM300.deDE.md)

`launcher_modules` zeigt die erlaubten Module in Listenreihenfolge. `Order` ist die Zeilennummer, `scheduled` gibt die Teilnahme am Anlagenstart an und `Health` beschreibt den Regelkreis. `launcher_plan` startet nur die angegebenen IDs in Listenreihenfolge. Stopp und Reset erfolgen in umgekehrter Reihenfolge.

Diagnose-ZIP und Symbole sind nur lokal im Launcher verfügbar. MCP bietet keinen Download.

[Modulreihenfolge · Diagnose-ZIP](LAUNCHER.deDE.md#module-order) · [Zustand der Steuerschleife](LAUNCHER.deDE.md#health) · [Protokolle mehrerer Module hervorheben](LAUNCHER.deDE.md#log-filter)

Fragen Sie „Welche Alarme sind für Vision aktiv und was geschah kurz davor?“ `launcher_alarms` zeigt aktuelle Alarme mit Quittierungszeit und `launcher_timeline` die neuesten Änderungen zuerst. Beide lesen nur zugelassene Module. Texte erfordern die Berechtigung für Protokolldetails. Für die Zeitachse können Sie `since` in ISO 8601 angeben. Quittieren, Aktualisieren und Wiederherstellen sind nur im Launcher möglich.

## Verbindung prüfen

Bei HTTP 401 prüfen Sie App, Projekt und Tokenablauf. Fehlen Werkzeuge, prüfen Sie Rechte und Präfix und verbinden Sie sich erneut. Schreiben Sie echte Token nie in Anfragen oder Code.
