# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 ist eine Plattform für Kommunikation und Modulverwaltung in Anlagen zur Halbleiter- und Displayfertigung.** Entwickeln Sie die Steuerung von Motoren und Aktoren, die Bedienoberfläche (HMI), die Bildprüfung und die Lasersteuerung als eigene Programme. Module in .NET, C und C++ tauschen auch auf unterschiedlichen Plattformen Daten über MQTT 5 aus.

[Entwicklerhandbuch](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.deDE.docx) · [Produktpräsentation auf Englisch](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Produktpräsentation auf Koreanisch](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## MQTT im Überblick

MQTT verteilt Nachrichten nach Namen. Der Name heißt **Topic**, der Inhalt **Payload**. Sendet die Achse `25.0` an `motion/x/position`, erhalten das Bedienpanel und die Protokollierung den Wert, sofern beide dieses Topic abonniert haben.

## Module entwickeln und verbinden

Legen Sie für jedes Modul eine Aufgabe sowie die Topics und Datenformate fest. Das HMI fordert eine Bewegung an. Die Steuerung prüft die Anlage und beauftragt den Antrieb. Die Kamera meldet das Prüfergebnis, der Laser das Ende der Markierung.

| Funktionen | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT und Protokollierung | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + Start, Stopp und Reset | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · zusätzlich lokale Messwerte | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.deDE.md) · [Demos](DEMOS.deDE.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## Broker

Der Broker leitet Nachrichten an die Abonnenten des jeweiligen Topics weiter. Klicken Sie in der [Topologie](BROKER.deDE.md#topology) auf einen Pfeil, um seine Themen zu sehen. Dauert eine Bewegung länger als erwartet, vergleichen Sie [Antwortzeiten und erneute Verbindungen](BROKER.deDE.md#sessions). [Broker](BROKER.deDE.md)

<a href="https://github.com/user-attachments/assets/0d3283c3-0fe2-4cce-8cc6-212183cd6549"><img src="https://github.com/user-attachments/assets/0d3283c3-0fe2-4cce-8cc6-212183cd6549" width="690" alt="Trend und Themendiagnose"></a>

## Launcher

Der Launcher startet aktive Module in der Reihenfolge der Projektliste und stoppt sie in umgekehrter Reihenfolge. Klicken Sie auf eine Zahl in der Zeitachse, um Ereignisse einzeln zu prüfen und den nächsten Protokolleintrag zu öffnen. [Launcher](LAUNCHER.deDE.md) · [MCP](MCP.deDE.md)

<a href="https://github.com/user-attachments/assets/5ccb6811-2b82-4dd2-bce6-2abb33ccb08a"><img src="https://github.com/user-attachments/assets/5ccb6811-2b82-4dd2-bce6-2abb33ccb08a" width="690" alt="Zustand der Steuerschleife"></a>

<a id="start"></a>

## Schnellstart mit der Demo-Lösung

1. Laden Sie das gemeinsame Installationsprogramm für RealLink2 Broker und Launcher für Windows x64 von [GitHub Releases](https://github.com/labspiral/reallink2/releases) herunter. Installieren Sie zuerst .NET 10 Desktop Runtime und ASP.NET Core 10 Runtime (x64). Lassen Sie beide Anwendungen ausgewählt.
2. Erstellen Sie [reallink2.sln](reallink2.sln) im Debug-Modus mit dem .NET 9 SDK und Visual Studio 2022 ab 17.12. Das Client-SDK kommt von NuGet.org.
3. Klicken Sie im Broker auf **Broker starten**. Verwenden Sie ein getrenntes Testnetz. Die Standardadresse ist `127.0.0.1:1883`.
4. Wählen Sie im Launcher unter **Einstellungen → Allgemein → Projektverzeichnis** den unten angegebenen übergeordneten Ordner aller Projekte. Wählen Sie weder `default` noch `modules`. `bin\Debug\projects`
5. Wählen Sie `default` und **Module erkennen**. Prüfen Sie Pfade und IDs, markieren Sie `CSharpConsoleApp`, speichern Sie und klicken Sie auf **Anlage starten**.
6. Suchen Sie im Broker nach `equipment/console/sequence/cycleHz`. Wird der Wert aktualisiert, sendet die Konsole Daten.

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## Erweiterte Demos

Erstellen Sie die Lösung im Beispielordner und wählen Sie das zugehörige Projekt im Launcher. Registrieren Sie je Achse entweder die C#- oder die C++-Version. [DEMOS](DEMOS.deDE.md#equipment-examples)

| Ansicht | Anlagenbeispiel |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="Prüfen Sie Defekte und Stückzahlen je Bin auf der Waferkarte."></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>Prüfen Sie Defekte und Stückzahlen je Bin auf der Waferkarte. |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="Verfolgen Sie einen Wafer vom Ladeport über die Ausrichtung zum Zielport."></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>Verfolgen Sie einen Wafer vom Ladeport über die Ausrichtung zum Zielport. |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="Verfolgen Sie Ausrichtung, Markierung und Prüfung nach Rezept."></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>Verfolgen Sie Ausrichtung, Markierung und Prüfung nach Rezept. |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="Sortieren Sie geprüfte Teile auf einem Förderband."></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>Sortieren Sie geprüfte Teile auf einem Förderband. |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="Starten Sie vom Host und beobachten Sie Kommunikation, Steuerung und Prozess in GEM."></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>Starten Sie vom Host und beobachten Sie Kommunikation, Steuerung und Prozess in GEM. |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="GEM300 zeigt den ersten Wafer zurück in FOUP01, den zweiten in der Prüfkammer und den dritten in Warteposition."></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>Verfolgen Sie drei Wafer aus FOUP01 in die Prüfkammer und zurück auf ihre ursprünglichen Plätze. [GEM300](GATEWAY_GEM300.deDE.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="Vergleichen Sie zwei Kamerabilder auf Paneldefekte."></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>Vergleichen Sie zwei Kamerabilder auf Paneldefekte. |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="Vergleichen Sie Modbus-TCP-Register und simulierten Druck."></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>Vergleichen Sie Modbus-TCP-Register und simulierten Druck. |

## MQTT-Nachrichtenfluss

Abonnieren Sie zuerst die Rückmeldungen. Verwenden Sie `PublishAsync` und `TryRead` für mehrere Aktualisierungen je Befehl, `RequestAsync` und `ReplyAsync` für eine kurze Abfrage mit einer Antwort.

```mermaid
sequenceDiagram
    participant H as WpfApp
    participant B as Broker
    participant M as CSharpServiceApp
    H->>B: SubscribeAsync motion/x/state, motion/x/position, motion/x/result
    M->>B: SubscribeAsync motion/x/cmd
    H->>B: PublishAsync motion/x/cmd · Move 100
    B->>M: motion/x/cmd
    M->>B: motion/x/state · Moving
    B->>H: Moving
    M->>B: motion/x/position · 25 → 60 → 100
    B->>H: 25 → 60 → 100
    M->>B: motion/x/state · Ready
    B->>H: Ready
    M->>B: motion/x/result
    B->>H: motion/x/result · Completed
```

## Unterstützte Laufzeiten

| Komponente | Unterstützte Laufzeiten |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder XE4+ | Windows Win32 / Win64 · DLL |
| [C](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| Web | HTTP → ASP.NET Core → MQTT |

[.NET-Version für die Beispiele wählen](DEMOS.deDE.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## Plattformbeispiele

- [C# · Konsole (.NET 8+)](DEMOS.deDE.md#platform-console) · [VB.NET · WinForms](DEMOS.deDE.md#platform-vb) · [WinForms · C#](DEMOS.deDE.md#platform-winforms)
- [WPF · C#](DEMOS.deDE.md#platform-wpf) · [Windows-Dienst · .NET Worker](DEMOS.deDE.md#platform-service) · [MSVC C++ · Konsole](DEMOS.deDE.md#platform-cpp)
- [MFC · C++](DEMOS.deDE.md#platform-mfc) · [C++Builder · VCL](DEMOS.deDE.md#platform-builder) · [C17 · Windows](DEMOS.deDE.md#platform-c)
- [Python 3 · ctypes](DEMOS.deDE.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.deDE.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.deDE.md#platform-web)

## Gateway einrichten

Wählen Sie im Launcher unter **Gateways** ein Protokoll wie SECS/GEM · [GEM300](GATEWAY_GEM300.deDE.md), OPC UA oder Modbus TCP und ordnen Sie Geräteadressen den Topics zu. [GATEWAY](GATEWAY.deDE.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## Lizenz

`SpiralLab.RealLink2` und `SpiralLab.RealLink2.Gateway` sind auch für die gewerbliche Nutzung kostenlos. Sie dürfen die unveränderten DLLs mit einer fertigen Anwendung kostenlos weitergeben. Änderungen und der separate Weiterverkauf der SDKs sind untersagt. (NuGet · `SDK-LICENSE.txt`)

- Für die gewerbliche Nutzung des RealLink2-Brokers ist der Kauf einer Lizenz erforderlich.
- Mit einem gültigen Lizenzschlüssel für SpiralLab.Sirius3 nutzen Sie den RealLink2-Broker kostenlos. Ein zusätzlicher Kauf ist nicht erforderlich.
- E-Mail · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Ohne Lizenzschlüssel läuft der Broker 30 Minuten im Testmodus.

[Vollständige Lizenzvereinbarung für den Broker](LICENSE.deDE.md)

[Änderungsverlauf](HISTORY.deDE.md) · [Drittlizenzen](THIRDPARTY-LICENSE.deDE.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). Alle Rechte vorbehalten.
