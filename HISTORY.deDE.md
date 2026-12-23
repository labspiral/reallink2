# RealLink2 · Änderungsverlauf

[English](HISTORY.md) · [한국어](HISTORY.koKR.md) · [简体中文](HISTORY.zhCN.md) · [日本語](HISTORY.jaJP.md) · [Tiếng Việt](HISTORY.viVN.md) · [Español](HISTORY.esES.md)

[README](README.deDE.md)

## v1.1.4 (2026.12.23)

- SECS/GEM unterstützt Steuerungsantworten und die Wiederherstellung von Berichten. PLC und OPC UA senden bei Änderungen. Der OPC UA Server unterstützt Arrays.
- GEM300 prüft Träger und Slotbelegung vor dem Anlegen eines Steuerauftrags erneut. Bei der Auftragssuche im Launcher bleiben Waferpositionen und Wiederherstellungsstatus sichtbar.

## v1.1.3 (2026.12.22)

- Das GEM300-Gateway erfasst Träger, Wafer und Aufträge. Launcher und MCP zeigen Fortschritt und Wiederherstellungsbedarf.

## v1.1.2 (2026.12.21)

- In der Broker-Ansicht Trace können Sie mehrere Themen abspielen, die Auswahl exportieren und wieder importieren.

## v1.1.1 (2026.12.21)

- Im Broker lassen sich Topics im Baum durchsuchen und die Trace-Ansicht anhalten. Die Tastaturnavigation in Broker und Launcher wurde verbessert.

## v1.1.0 (2026.12.21)

- Broker zeigt die Themen je Pfeil. Launcher gruppiert zeitnahe Ereignisse und sperrt die Modulkonfiguration im Betrieb.

## v1.0.11 (2026.12.18)

- Der Broker zeigt Verbindungszustand, Sitzungsverlauf und Antworten. Topics lassen sich nach Ebenen durchsuchen, Felder vergleichen und gespeicherte Werte verwalten.

## v1.0.10 (2026.12.18)

- Der Launcher zeigt aktive Alarme und den Zustandsverlauf je Modul. Angehaltene Module lassen sich aktualisieren und aus einer Sicherung wiederherstellen.

## v1.0.9 (2026.12.18)

- Der Broker verbindet Topologie mit Trace und Beobachtung mit Verlauf. Er speichert den Bildausschnitt je Projekt und zeigt neue Nachrichten unten an.
- Der Launcher startet Module in Listenreihenfolge und zeigt aktuelle Warnungen, Fehler und Messwerte des gewählten Moduls.

## v1.0.8 (2026.12.18)

- Der Broker zeigt Live-Verbindungen, speichert das Layout je Projekt und kann Topologie und Nachrichtenverfolgung in eigenen Fenstern öffnen.
- Der Launcher startet alle aktivierten Module nach Abhängigkeit und exportiert Protokolle, Minidumps und Symbole als Diagnose-ZIP.
- Der .NET-Client enthält MQTTnet. Erstellen Sie Ihre Anwendung mit den RealLink2-Typen für QoS, Nachrichten und Ereignisse neu.

## v1.0.7 (2026.12.17)

- Broker zeichnet Nachrichten rund um einen Auslöser auf und spielt sie offline ab.

## v1.0.6 (2026.12.17)

- Broker zeigt die Anlagentopologie und den Nachrichtenverlauf zwischen Modulen.

## v1.0.5 (2026.12.17)

- Launcher berücksichtigt Modulabhängigkeiten, speichert Startprofile und exportiert Diagnoseberichte.

## v1.0.4 (2026.12.17)

- Der Broker bietet Verlauf und Themendiagnose. Launcher überwacht den Steuerungszyklus.
- Das Ausblenden einzelner Themen entfällt. Eine leere Suche zeigt alle Themen an.
- Launcher unterstützt automatisches Scrollen sowie das Filtern und Hervorheben mehrerer Module im Protokoll.

## v1.0.3 (2026.12.16)

- Der Launcher prüft den Broker vor dem Start und unterstützt sofortiges Stoppen. Broker und Launcher zeigen ausgewählte Zeilen einheitlich an.
- Alle Anlagenbeispiele bieten Achsmodule in C# und C++. Die GEM-Anzeige zeigt Kommunikation, Steuerung und Prozess.

## v1.0.2 (2026.12.16)

- Die Desktop-Demos nutzen separate Themen für Bewegungsbefehle, Zustand, Position und Ergebnis.

## v1.0.1 (2026.12.15)

- Ein Modul stürzt beim Start über den Launcher nicht mehr ab, wenn der Broker offline ist.
- Die Modulsuche zeigt pro Modulordner eine Zeile. Sie können eine Datei aus diesem Ordner oder seinen Unterordnern auswählen.

## v1.0.0 (2026.12.15)

- Erste Veröffentlichung
