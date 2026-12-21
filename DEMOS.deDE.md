# RealLink2 · Demos

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [简体中文](DEMOS.zhCN.md) · [日本語](DEMOS.jaJP.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.deDE.md) · [.NET / Native C API](API.deDE.md)

Ein Modul ist ein Programm mit einer Aufgabe. Der Broker verteilt Nachrichten. Der Launcher startet und stoppt die Programme.

## Erste Schritte

Wählen Sie in Visual Studio das Startprojekt. C und C++ nutzen DLL und Importbibliothek aus `SpiralLab.RealLink2.CApi/lib/x64` oder `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp benötigt MFC für v143.

Laden Sie das gemeinsame Installationsprogramm für RealLink2 Broker und Launcher für Windows x64 von [GitHub Releases](https://github.com/labspiral/reallink2/releases) herunter.

Server und Launcher sind vorausgewählt.

Deaktivieren Sie bei Bedarf eine Komponente.

Installieren Sie zuerst die .NET 10 Desktop Runtime und ASP.NET Core 10 Runtime (x64).

Nutzen Sie für die anonymen, unverschlüsselten TCP-Verbindungen ein isoliertes Testnetz.

Erstellen Sie die Demos und wählen Sie `bin/<Debug|Release>/projects` als Projektstamm in den Launcher-Einstellungen. Öffnen Sie `default` und klicken Sie auf **Module erkennen**.

Wählen Sie die gewünschten Module aus und klicken Sie auf **Speichern**. Um die ausführbare Datei zu finden, wählen Sie das Modul in der Liste aus und klicken Sie auf **Modulordner öffnen**.

Prüfen Sie die Verbindung in der Spalte MQTT. Ein laufendes Programm kann noch offline sein.

<details>
<summary>Wo liegen die Programme?</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/net9.0/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/net9.0/ModbusGatewayApp.exe
  modules/AdsGatewayApp/net9.0/AdsGatewayApp.exe
  modules/S7GatewayApp/net9.0/S7GatewayApp.exe
  modules/FinsGatewayApp/net9.0/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/net9.0/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/net9.0/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/net9.0/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  modules/CSharpServiceApp/net9.0-windows/CSharpServiceApp.exe
  modules/VbApp/net9.0-windows/VbApp.exe
  modules/CSharpWebApp/net9.0/CSharpWebApp.exe
  modules/WinFormsApp/net9.0-windows/WinFormsApp.exe
  modules/WpfApp/net9.0-windows/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

Beginnen Sie mit [CApp](demos/default/CApp/main.c) oder [CppApp](demos/default/CppApp/CppApp.cpp). Die Launcher-Anleitung vergleicht die Funktionen für Start, Stopp und Zurücksetzen. [Lebenszyklus der Module](LAUNCHER.deDE.md#native-modules)

Der Launcher verwaltet alle registrierten Module in einer Liste. Ziehen Sie die Nummer in der ersten Spalte an die gewünschte Position, um die Startreihenfolge zu ändern.

Ordnen Sie die Module in einer Liste durch Ziehen der ersten Spalte. Der Launcher startet aktive Einträge von oben nach unten und stoppt sie in umgekehrter Reihenfolge. Dies gilt auch bei Mehrfachauswahl. Reset und Debugging erfordern `ModuleHost`.

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## Eine simulierte Anlage starten

Beginnen Sie mit den Abonnements in `hmi/Program.cs`. Verfolgen Sie `control/cmd` in `hmi/OperatorWindow.xaml.cs`. `Controller.cs` prüft die Anfrage und beauftragt das Gerät. `Device.cs` liefert das Ergebnis mit derselben ID. Das HMI liest `state`.

Sie brauchen keine Hardware. Das HMI stellt Anfragen. Die Steuerung prüft die Antworten der Geräte und legt den nächsten Schritt fest. Beginnen Sie beim EFEM mit **5 wafers**.

Jedes Beispiel enthält seinen eigenen Quellcode. Wenn Sie nur das EFEM kopieren, legen Sie `demos/example_efem/` und `SpiralLab.RealLink2.CApi/` unter demselben Stammverzeichnis ab. Das C++-Projekt verwendet die Header und Bibliotheken aus dem zweiten Ordner.

1. Öffnen Sie eine Lösung aus der Tabelle in Visual Studio. Erstellen Sie **Debug / x64** mit .NET 9 und den MSVC-v143-Tools für C++. Jede Anlage erhält ein eigenes Projekt.
2. Starten Sie den Broker. Wählen Sie im Launcher `bin/Debug/projects` als Projektordner. Wählen Sie das Projekt und klicken Sie auf **Detect modules**. Registrieren Sie je Ordner eine ausführbare Datei.
3. Wählen Sie für die Achse **entweder C# oder C++**. Unter `efem/modules/efem_motion/` verwenden `net9.0/motion.exe` und `x64/motion.exe` dieselbe ID und dieselben Topics. Wählen Sie für die anderen Module .NET 9. Registrieren Sie zuerst die Geräte, dann die Steuerung und das HMI. Klicken Sie auf **Equipment Start**.
4. Klicken Sie im HMI auf **Connect → Home**. Sobald **Referenced** erscheint, wählen Sie ein Rezept und klicken auf **Start**. **Stop** pausiert den Ablauf, **Resume** setzt ihn fort. **Warning** zeigt eine Warnung und **Fault** hält den Prozess an. Nach einer Störung oder einem fertigen Los wählen Sie **Reset → Home**.

| Projekt und Lösung | Achse | Was Sie beobachten können |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | Wafer werden zwischen zwei Ladeports transportiert und an der Kerbe ausgerichtet. |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | Eine Seriennummer wird virtuell markiert und geprüft. Teil 4 hat zu wenig Kontrast. |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | Fünf Stationen schleusen drei zu breite Teile aus. |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | Ein simulierter Host kommuniziert über HSMS mit dem lokalen Gateway. Prüfen Sie SVID 101 und CEID 1001. |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | Verfolgen Sie drei Wafer in die Prüfkammer und zurück zum ursprünglichen Platz. [GEM300](GATEWAY_GEM300.deDE.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | Die Kameras zeigen einen dunklen Streifen auf Panel 3 und einen hellen Punkt auf Panel 6. |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | Das Modbus-TCP-Gateway liest HR0–HR2 der virtuellen SPS. Bei Teil 4 ist der Druck zu niedrig. |

<a id="gem-start"></a>

Wählen Sie im GEM-Beispiel **Home → Remote → Host start**. Das HMI muss **Online Remote** anzeigen. Antwortet das Gateway auf `S2F41 START` mit `S2F42 / HCACK 0`, veröffentlicht der simulierte Host `{"Id":"d01","Name":"START","HCACK":0}` auf `equipment/gem_equipment/01/gem/remote/start` ohne Retain. Die Steuerung prüft die ID der offenen Anfrage und die Startbedingungen. Nach einer erneuten Hostverbindung gilt wieder **Online Local**.

Die GEM-Anzeige trennt Kommunikation, Steuerberechtigung und Prozess. Der Beispielhost liest die SVIDs 105, 106 und 107 über `S1F3 → S1F4`. Im Fernbetrieb erscheint `Communicating / Online Remote / Executing`.

Die Topics stehen in `topics.csv`. Abonnieren Sie für das EFEM `equipment/efem/01/#`. Verwenden Sie pro Befehl eine neue Id und lassen Sie Retain aus. Ohne neuen Sollwert hält die Achse nach 350 ms an. Die Simulation ersetzt keine Sicherheitseinrichtungen.

GEM und SPS verwenden die lokalen TCP-Ports 15501 und 15502. Kopieren Sie bei einem normalen Build alle Unterordner mit. Mit den folgenden Befehlen erhalten Sie unter Windows x64 je eine EXE mit bearbeitbaren JSON- und CSV-Dateien. Die .NET-9-Laufzeit ist erforderlich.

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## Einen Wafer prüfen

Prüfen Sie einen simulierten 300-mm-Wafer ohne Kamera oder Motoren. **Motion** steuert den Tisch und entscheidet über Gut- und Ausschussteile. **Vision** klassifiziert jeden Chip. Das **HMI** sendet Bedienbefehle und zeigt die von Motion bestätigten Ergebnisse.

1. Erstellen Sie [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln) und starten Sie den Broker. Die Lösung erzeugt das separate Projekt `wafer_inspection`.
2. Wählen Sie in Launcher `bin/Debug/projects` als Projektordner und dann `wafer_inspection`. Klicken Sie auf **Detect modules** und wählen Sie pro Ordner eine EXE. Das Beispiel verwendet .NET 9.
3. Registrieren Sie `vision` → `motion` → `hmi` in dieser Reihenfolge und klicken Sie auf **Equipment Start**. Klicken Sie im HMI auf **Connect**. Sobald **CAM 01 / Online** erscheint, klicken Sie auf **Start**.

Erstellen Sie die Lösung mit **Debug / x64**. Wählen Sie im Launcher für `motion` entweder [C#](demos/example_wafer_inspection/motion/Program.cs) oder [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp). ID, Befehle, Waferkarte und Bin-Zähler sind gleich. Verwenden Sie dieselben Module `vision` und `hmi`.

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop** behält die Karte bei. **Resume** setzt die Prüfung am nächsten ungeprüften Chip fort. Nach dem Stopp fährt **Reset** zum Ursprung und löscht Karte und Zähler. Schalten Sie im Handbetrieb zuerst **Chuck vacuum** und dann **Clamp** ein. Lösen Sie beides in umgekehrter Reihenfolge.

Bei **Low light** leuchtet die gelbe Lampe und W201 erscheint. Die Prüfung läuft weiter. Klicken Sie während der Prüfung auf **Simulate camera fault**, um eine Antwort auszulassen. Nach 1,5 Sekunden leuchtet die rote Lampe und E201 erscheint. Mit **Reset** beheben Sie den Fehler.

Die Zahl in jedem Feld gibt die Klasse (Bin) an. Von 221 Chips sind 199 gut (1), 10 haben Kratzer (2), 7 zeigen Partikel (3) und 5 haben Kantenausbrüche (4). Zeigen Sie mit der Maus auf einen Chip, um Zeile und Spalte zu sehen.

Abonnieren Sie im Broker `equipment/wafer_inspection/01/#`. Senden Sie `{"Id":"run01","Name":"Start"}` an `control/cmd`. Prüfen Sie in `control/ack`, ob Motion den Befehl annimmt. Verwenden Sie jedes Mal eine neue ID und deaktivieren Sie Retain. Motion vergleicht die Aufnahme-IDs aus `vision/trigger` und `vision/result`, aktualisiert `state` und sendet die Karte mit `BinCounts` über `inspection/result`.

Bleibt die Kameraantwort aus, suchen Sie ein `vision/result` mit der Aufnahme-ID aus `vision/trigger`. Vergleichen Sie im Launcher die Zeiten der Protokolle von `motion` und `vision`. [Aufzeichnung mit Auslöser und Offline-Wiedergabe](BROKER.deDE.md#trace) · [Protokolle mehrerer Module hervorheben](LAUNCHER.deDE.md#log-filter)

Der erste Build kopiert [topics.csv](demos/example_wafer_inspection/topics.csv) für den Topic-Editor in Launcher. Die Nachrichtenformate stehen in [Inspection.cs](demos/example_wafer_inspection/Inspection.cs), die Steuerungsregeln in [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs) und die Kamerasimulation in [InspectAsync](demos/example_wafer_inspection/vision/Program.cs).

<a id="motion-demo"></a>

## Eine Bewegung der X-Achse simulieren

Mit Connect → Subscribe → Request fragen Sie über serviceApp/request den Status von CSharpServiceApp ab. Mit Publish starten Sie eine Bewegung. Vergleichen Sie die ID auf motion/x/result. MFCApp.cpp nutzt die C API direkt.

1. Starten Sie den Broker und dann **CSharpServiceApp**. Die Simulation beginnt jedes Mal bei null und benötigt keine Hardware.

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. Öffnen Sie **WinFormsApp**, **VbApp**, **WpfApp**, **MFCApp** oder **CppBuilderApp**. Klicken Sie auf **Connect** und dann auf **Subscribe**, um vor dem Senden Zustand, Position und Ergebnis zu abonnieren.
3. Lassen Sie das Ziel auf 100 und klicken Sie einmal auf **Publish**. Verwenden Sie für jeden Auftrag eine neue ID. Lassen Sie Retain ausgeschaltet. Im Beispiel lautet die ID `m01`.

```json
{"id":"m01","command":"Move","position":100}
```

Suchen Sie im Broker unter [Vorgänge](BROKER.deDE.md#sessions) die tatsächliche Befehls-ID. Nach Erreichen der Position 100 bestätigt `Completed` mit derselben ID auf `motion/x/result` das Ende der Bewegung. Vergleichen Sie bei einer Zeitüberschreitung die Zeitpunkte der Wiederverbindungen mit dem Launcher-Protokoll.

```mermaid
sequenceDiagram
    participant App as WinFormsApp
    participant Broker
    participant Service as CSharpServiceApp
    App->>Broker: motion/x/cmd · Move 100 (m01)
    Broker->>Service: Move 100 (m01)
    Service->>Broker: Moving
    Broker->>App: motion/x/state · Moving
    Service->>Broker: 25.0
    Broker->>App: motion/x/position · 25.0
    Service->>Broker: 60.0
    Broker->>App: motion/x/position · 60.0
    Service->>Broker: 100.0
    Broker->>App: motion/x/position · 100.0
    Service->>Broker: Ready
    Broker->>App: motion/x/state · Ready
    Service->>Broker: Completed (m01)
    Broker->>App: motion/x/result · Completed (m01)
```

Mit **Auto read** liest die Anzeige alle 100 ms die letzten Werte. Klicken Sie zum einmaligen Lesen auf **Read**. Nur `Completed` mit der gesendeten ID bestätigt den Erfolg dieses Auftrags. Aus `Ready` allein geht die ID nicht hervor.

```json
{"id":"m01","status":"Completed","position":100.0}
```

Die Anzeige liest den zuletzt empfangenen Wert und kann Zwischenpositionen überspringen. Die einzelnen Nachrichten finden Sie im Verlauf des Brokers. Ein weiterer Auftrag während der Fahrt erhält `Busy`, ein Ziel außerhalb von 0 bis 1000 erhält `Rejected`. Prüfen Sie nach einem Verbindungsabbruch die Achse vor dem nächsten Auftrag.

Mit **CSharpWebApp** können Sie denselben Ablauf unter `http://127.0.0.1:5080` testen. **Send request** fragt den Dienststatus über `serviceApp/request` ab und wartet bis zu drei Sekunden. Das geht auch während der Fahrt. Das Ergebnis der Fahrt steht in `motion/x/result`.

[API · Die vier Topics](API.deDE.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

<a id="demo-framework"></a>

## .NET-Version für die Beispiele wählen

Client und Gateway unterstützen alle vier Zielversionen. Die Beispiele verwenden standardmäßig .NET 9. Öffnen Sie PowerShell im Ordner mit `reallink2.sln`, um eine andere Version zu wählen.

Wählen Sie in Visual Studio neben der Startschaltfläche das Ziel aus. Verwenden Sie auf der Befehlszeile `-f`. Für WinForms, WPF und den Windows-Dienst unter .NET 9 geben Sie `-f net9.0-windows` an. Ab SDK 10 ist auch .NET 10 verfügbar.

| Ziel | `-f` | Beispiele |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | Alle 14 |
| .NET Framework 4.8.1 | `net481` | 13 ohne CSharpWebApp |

### Konsolenbeispiel kompilieren

Installieren Sie unter Windows das Targeting Pack für .NET Framework 4.8.1. `CSharpWebApp` nutzt ASP.NET Core und benötigt .NET 8, 9 oder 10.

```powershell
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

Starten Sie den Broker auf `127.0.0.1:1883` und dann `CSharpConsoleApp`. Senden Sie mit einem verbundenen Testclient die Zahl `12.5` an `equipment/console/sequence/input`. Unter `equipment/console/sequence/output` erscheint `25`.

### Gateway ohne SPS prüfen

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.` bestätigt die Prüfung der Einstellungen und Zuordnungen. Dabei wird keine Geräteverbindung aufgebaut.

Legen Sie im Launcher `bin/Release/projects` als Projektstamm fest. Wählen Sie bei der Modulsuche eine Version je Modul aus. Die Beispiele verwenden .NET 9.

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## RealLink2 Broker · `127.0.0.1:1883`

Führen Sie die Befehle in der Developer PowerShell im Stammverzeichnis des Repositorys aus.

Bei gestopptem Broker über „Neu“ ein leeres Projekt `demo` anlegen oder eines kopieren, auswählen und starten.

Ab dem zweiten Start genügt der zweite Befehl.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**Einstellungen → Allgemein → Sprache → Speichern** · **Projekt → Broker starten**

- **Neuer Client A → Verbinden** → `test/#` → **Abonnieren**
- **Neuer Client B → Verbinden** → `test/value` → `{"value":12.5}` → **Senden**
- **A → Empfangen** · **Themenmonitor → Nutzdaten**
- **Server beenden** → Der Broker wird gestoppt und alle Clientverbindungen werden getrennt.

<a id="native-json"></a>

## JSON mit C und C++ testen

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.deDE.md)

1. Erstellen Sie `CApp` und `CppApp` mit derselben Konfiguration. Starten Sie den Broker auf `127.0.0.1:1883`. Abonnieren Sie im Testclient `cApp/ready` und `cppApp/ready`.
2. Starten Sie zuerst CppApp und dann CApp ohne Argumente. In Launcher steht CppApp über CApp.

Vor der Schleife sendet CApp {"id":7} an cppApp/check und wartet höchstens 500 ms. CppApp antwortet mit {"ready":true}. Die Schleife startet auch ohne Antwort.

**RealLink2 Broker**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

Die Startmeldung nutzt rl2_mqtt_json_encode und rl2_mqtt_json_decode. Mit rl2_mqtt_json_dump formatieren Sie eine Kopie.

Tragen Sie bei Sampled JSON-Topics wie `cApp/ready` in `directPublishTopics` oder `direct_publish_topics` ein und senden Sie außerhalb der Schleife. `writeTopics` und `write_topics` sind Zahlen vorbehalten.

## [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/default/CppApp/CppApp.cpp)

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Starten Sie zuerst CppApp und dann CSharpConsoleApp. C# sendet beim Start `b/test`. C++ spiegelt Anfragen auf `cppApp/request`, C# antwortet auf `consoleApp/request`.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpConsoleApp
```

### Sampled in C, C++ und C#

Senden Sie 12.5 an den Eingang und prüfen Sie den Ausgang auf 25. Die Schleife liest den lokalen Wert. Ein Hintergrundprozess publiziert das letzte Ergebnis.

| Sampled-Beispiel | Zahl lesen | Zahl senden |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Starten Sie CApp, CppApp oder CSharpConsoleApp. Abonnieren Sie `equipment/+/sequence/output` und senden Sie einmal `12.5` ohne Retain an den jeweiligen Eingang. Sie erhalten mehrmals `25`, bis der Eingang 250 ms alt ist.

Nach jedem Durchlauf wartet die Schleife mit `Sleep(1)` oder `Thread.Sleep(1)`. Nur der MQTT-Worker prüft die Ausgaben alle 10 ms. Zwischenwerte können entfallen.

Die Waferprüfung misst zwei Radien in mm. Der Wert 75 auf input ergibt den Durchmesser 150 auf output. Die zweite Achse nutzt input2 und output2. Bei 37 geprüften Wafern auf count zeigt remaining noch 63 von 100 an.

| Demos | Eingang | Ausgang |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

Senden Sie `4.5` an `input2` und prüfen Sie `9` auf `output2`. Mit `equipment/+/sequence/+` sehen Sie beide Paare.

Verwenden Sie das Präfix der jeweiligen App.

`run_cycle` (C/C++) und `RunCycleAsync` (C#) lesen drei Zahlenwerte.

`count` akzeptiert nur ganze Zahlen von 0 bis 100.

Die MQTT-Callbacks verarbeiten JSON-Wahrheitswerte und UTF-8-Text.

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

Abonnieren Sie `equipment/+/sequence/cycleHz`.

Jedes aktive Modul meldet etwa einmal pro Sekunde die Zyklen pro verstrichener Sekunde, auch ohne Eingang.

Wartezeiten beim Zurücksetzen zählen nicht.

Ausführungszeit und Zeitplanung beeinflussen die Frequenz.

Vergleichen Sie CApp, CppApp und CSharpConsoleApp. Sobald jede App einmal gesendet hat, suchen Sie im Broker nach `equipment/+/sequence/cycleHz` und klicken auf **+ Treffer**. Die [Beobachten](BROKER.deDE.md#watch-list) zeigt pro App die Schleifendurchläufe je Sekunde. Diese Zahl kann von der Anzahl der MQTT-Nachrichten pro Sekunde abweichen.

## Clients für Windows und das Web

| Demos | Aktion |
| --- | --- |
| [CSharpServiceApp](#platform-service) | Abonnieren Sie beim Start `motion/x/cmd` und `serviceApp/request`. Senden Sie den Fortschritt während der Fahrt. Verwenden Sie `ReplyAsync` nur für kurze, getrennte Abfragen. |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · Nach dem Empfang liest `TryRead` die lokalen Werte. Der Timer bestimmt nur, wie oft die Anzeige aktualisiert wird. |
| [MFCApp](#platform-mfc) | Der Empfangs-Callback speichert die letzten Texte für Zustand und Ergebnis. Die numerische Position lesen Sie aus dem SDK. Die letzte 0 beim Senden deaktiviert Retain. |
| [CppBuilderApp](#platform-builder) | Erstellen Sie das Projekt mit C++Builder ab XE4 für Win32 oder Win64. Es kopiert die passende DLL. |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.deDE.md#request-example) |

<a id="speed-demo"></a>

## Bandgeschwindigkeit mit Python und Delphi lesen

Abonnieren Sie equipment/demo/+/speed im Broker. Jede App sendet 12.5 mm/s ohne Retain und liest den empfangenen Wert mit rl2_mqtt_try_read. Ändern Sie den Port in Launcher.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Demos | Komponente |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/default/PythonApp/reallink.py) |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas) |

```powershell
python demos/default/PythonApp/main.py
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## Wann Sie Retain verwenden sollten

Senden Sie regelmäßige Messwerte mit `RETAIN=0`. Verwenden Sie `RETAIN=1` für Zustände, die neue Abonnenten sofort benötigen, etwa die aktuelle Betriebsart.

<a id="module-template"></a>

## Ein .NET-Modul erstellen

Öffnen Sie `reallink2.sln` mit dem .NET 9 SDK in Visual Studio 2022 ab Version 17.12. Die .NET-Beispiele in `reallink2.sln` beziehen `SpiralLab.RealLink2` von NuGet.org. Öffnen Sie für ein Gateway die passende `.csproj` separat im [Ordner gateway](https://github.com/labspiral/reallink2/tree/main/gateway). `SpiralLab.RealLink2.Gateway` installiert auch das Clientpaket. Jede `.csproj`- oder `.vbproj`-Datei legt Ausgabepfad und Paketversionen fest. `Version="1.*"` wählt die neueste stabile Version von RealLink2 1.x aus.

Führen Sie im Stammverzeichnis des Demo-Repositorys diese Befehle aus, um mit der NuGet-Vorlage Ihr eigenes Projekt `SensorApp` anzulegen.

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

Registrieren Sie `bin/publish/vision/SensorApp.exe` als `vision` und starten Sie das Modul. Abonnieren Sie `inspection/vision/result` und senden Sie die Zahl `42.25` an `inspection/vision/input`. Prüfen Sie innerhalb von fünf Sekunden, ob `fresh` im JSON-Ergebnis `true` ist.

[Module als EXE oder .NET-DLL](LAUNCHER.deDE.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[Protokolle](LAUNCHER.deDE.md#module-logs) — Verwenden Sie `Microsoft.Extensions.Logging` und `client.Logger.LogInformation("Ready {Topic}", topic)`.

Übergeben Sie bei eigenständigem Betrieb einen `ILogger` an `RealLinkFactory.Create(config, logger)`.

Verwenden Sie nativ `rl2_log`.

Protokollieren Sie außerhalb des Regelkreises.

Behandeln Sie `IOException` bei einem Brokerstopp während der Übertragung.

Die Zustellung ist ungewiss.

Nach dem Wiederverbinden werden Abonnements wiederhergestellt und Befehle nicht wiederholt.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Das Modul aus der Vorlage protokolliert das erste veröffentlichte Ergebnis und jedes Zurücksetzen. Übergeben Sie `logger: logger` an `GatewayHost.RunModuleAsync`, um dieselben Diagnosen in einem eigenständigen Gateway zu erhalten.

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.deDE.md#gateway-settings) — Ordnet TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC-, Modbus-TCP- und OPC-UA-Daten MQTT-Themen zu und arbeitet als passiver SECS/GEM-Server. [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

Unter **Gateways → Gateway hinzufügen** wählen Sie Typ, eindeutige Modul-ID und **Integriert** oder **Eigene EXE**.

Wählen Sie die veröffentlichte EXE für diesen Typ.

Launcher übergibt den Instanzordner als erstes Argument.

Prüfen Sie beide Registerkarten und speichern Sie die Einstellungen und Themen.

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.deDE.md) · [Modbus TCP](GATEWAY_MODBUS.deDE.md) · [OPC UA Client](GATEWAY_OPCUA.deDE.md) · [OPC UA Server](GATEWAY_OPCUASERVER.deDE.md) · [SECS/GEM](GATEWAY_SECSGEM.deDE.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.deDE.md) · [Siemens S7](GATEWAY_S7.deDE.md) · [Omron FINS/TCP](GATEWAY_FINS.deDE.md)

Wählen Sie im Launcher für lokale Tests gemeinsamen Speicher und denselben Namen wie im Broker, standardmäßig `reallink2`.

Beim Direktstart aktivieren Sie `IsUseSharedMemory`.

Zwischen Windows-Sitzungen verwenden Sie TCP.

C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 Broker](BROKER.deDE.md)

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline.

## Plattformbeispiele

- MQTT 5 · `127.0.0.1:1883` · [Demos](DEMOS.deDE.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- Wählen Sie in Visual Studio das Startprojekt. C und C++ nutzen DLL und Importbibliothek aus `SpiralLab.RealLink2.CApi/lib/x64` oder `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp benötigt MFC für v143.

<a id="platform-console"></a>

<details>
<summary>C# · Konsole (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "equipment/demo/csharp/speed";
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-csharp" });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        IMqtt mqtt = client;
        await client.StartAsync(timeout.Token);
        await mqtt.SubscribeAsync("equipment/demo/+/speed", cancellationToken: timeout.Token);
        await mqtt.PublishAsync(topic, 12.5, cancellationToken: timeout.Token);

        TopicValue sample;
        while (!mqtt.TryRead(topic, out sample))
            await Task.Delay(10, timeout.Token);

        Console.WriteLine(sample.Text);
        await client.StopAsync();
    }
}
```

</details>

<a id="platform-vb"></a>

<details>
<summary>VB.NET · WinForms</summary>

[Program.vb](demos/default/VbApp/Program.vb) · [Form1.vb](demos/default/VbApp/Form1.vb) · [Form1.Designer.vb](demos/default/VbApp/Form1.Designer.vb)

[Connect → Subscribe → Publish](#motion-demo)

```vbnet
Await client.ConnectAsync()
Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result"})

Dim id As String = Guid.NewGuid().ToString("N")
Dim move = New With {.id = id, .command = "Move", .position = 100}
client.Topics.Forget("motion/x/result")
Await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce)
```

Nach dem Empfang liest `TryRead` die lokalen Werte. Der Timer bestimmt nur, wie oft die Anzeige aktualisiert wird.

```vbnet
Dim value As TopicValue = Nothing
If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[Program.cs](demos/default/WinFormsApp/Program.cs) · [Form1.cs](demos/default/WinFormsApp/Form1.cs) · [Form1.Designer.cs](demos/default/WinFormsApp/Form1.Designer.cs)

[Connect → Subscribe → Publish](#motion-demo)

```csharp
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });

string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Nach dem Empfang liest `TryRead` die lokalen Werte. Der Timer bestimmt nur, wie oft die Anzeige aktualisiert wird.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[Program.cs](demos/default/WpfApp/Program.cs) · [MainWindow.xaml](demos/default/WpfApp/MainWindow.xaml) · [MainWindow.xaml.cs](demos/default/WpfApp/MainWindow.xaml.cs)

[Connect → Subscribe → Publish](#platform-winforms) · Nach dem Empfang liest `TryRead` die lokalen Werte. Der Timer bestimmt nur, wie oft die Anzeige aktualisiert wird.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

Mit **Auto read** liest die Anzeige alle 100 ms die letzten Werte. Klicken Sie zum einmaligen Lesen auf **Read**. Nur `Completed` mit der gesendeten ID bestätigt den Erfolg dieses Auftrags. Aus `Ready` allein geht die ID nicht hervor.

</details>

<a id="platform-service"></a>

<details>
<summary>Windows-Dienst · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

Abonnieren Sie beim Start `motion/x/cmd` und `serviceApp/request`. Senden Sie den Fortschritt während der Fahrt. Verwenden Sie `ReplyAsync` nur für kurze, getrennte Abfragen.

```csharp
await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
```

```csharp
await PublishAsync("motion/x/result", new { id, status = "Completed", position = target },
    Qos, cancellationToken: token);
```

[motion/x/cmd → motion/x/result](#motion-demo)

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · Konsole</summary>

C und C++ verwenden dieselbe UTF-8-C-API in `reallink2_c.h`.

MSVC bindet die passende Importbibliothek ein.

C++Builder lädt Funktionen über `GetProcAddress`.

Verwenden Sie für Start- und Stopp-Rückrufe `rl2_module_host_run`, für direkte Verbindungen `rl2_mqtt_connect`. Geben Sie das Handle nach Abschluss aller Vorgänge mit `rl2_mqtt_destroy` frei. [CppApp](demos/default/CppApp/CppApp.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

static int start(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    return rl2_mqtt_connect(client);
}

static int stop(void *context)
{
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int online(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

int main()
{
    rl2_config config = {};
    config.client_id = "guide-cpp";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_module_create(&config);
    if (!client) return 1;
    rl2_module hooks = {};
    hooks.context = client;
    hooks.on_starting = start;
    hooks.on_stopping = stop;
    hooks.is_connected = online;
    rl2_module_info info = { "default", {0}, "Inspection", config.client_id };
    int ok = rl2_module_host_run(&hooks, &info, NULL);
    rl2_mqtt_destroy(client);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-mfc"></a>

<details>
<summary>MFC · C++</summary>

[MFCApp.cpp](demos/default/MFCApp/MFCApp.cpp) · [MFCApp.vcxproj](demos/default/MFCApp/MFCApp.vcxproj)

Der Empfangs-Callback speichert die letzten Texte für Zustand und Ergebnis. Die numerische Position lesen Sie aus dem SDK. Die letzte 0 beim Senden deaktiviert Retain.

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

Lassen Sie das Ziel auf 100 und klicken Sie einmal auf **Publish**. Verwenden Sie für jeden Auftrag eine neue ID. Lassen Sie Retain ausgeschaltet. Im Beispiel lautet die ID `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

Erstellen Sie das Projekt mit C++Builder ab XE4 für Win32 oder Win64. Es kopiert die passende DLL. Der Empfangs-Callback speichert die letzten Texte für Zustand und Ergebnis. Die numerische Position lesen Sie aus dem SDK. Die letzte 0 beim Senden deaktiviert Retain.

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

Lassen Sie das Ziel auf 100 und klicken Sie einmal auf **Publish**. Verwenden Sie für jeden Auftrag eine neue ID. Lassen Sie Retain ausgeschaltet. Im Beispiel lautet die ID `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Erst nach dem Verbindungscallback abonnieren.

Daten im Empfangscallback kopieren und Callbacks bis zur Rückkehr von `rl2_mqtt_destroy` gültig halten.

Die Demos warten fünf Sekunden und liefern im Fehlerfall einen Wert ungleich null. [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c)

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "equipment/demo/c/speed";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "12.5", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
    if (bytes <= 0) return;
    printf("%s = ", name);
    fwrite(data, 1, (size_t)bytes, stdout);
    putchar('\n');
    SetEvent(received);
}

int main(void)
{
    received = CreateEventW(NULL, TRUE, FALSE, NULL);
    if (!received) return 1;
    rl2_config config = {0};
    config.client_id = "guide-c";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_mqtt_create(&config);
    int ok = client && rl2_mqtt_set_callbacks(client, on_connected, on_message, client)
        && rl2_mqtt_connect(client)
        && WaitForSingleObject(received, 5000) == WAIT_OBJECT_0;
    if (client) rl2_mqtt_destroy(client);
    CloseHandle(received);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-python"></a>

<details>
<summary>Python 3 · ctypes</summary>

[main.py](demos/default/PythonApp/main.py) · [reallink.py](demos/default/PythonApp/reallink.py)

Der Ausschnitt beginnt nach dem Verbinden. Das Beispiel prüft die Aufrufe, wartet bis zu fünf Sekunden auf die Nachricht und trennt beim Stoppen die Verbindung.

```python
speed = ct.c_double()
if api.rl2_mqtt_subscribe(client, topic, 1, 0):
    if api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        deadline = time.monotonic() + 5
        while time.monotonic() < deadline:
            if api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
                print(speed.value)
                break
            time.sleep(0.01)
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

[DelphiApp.dpr](demos/default/DelphiApp/DelphiApp.dpr) · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)

Der Ausschnitt beginnt nach dem Verbinden. Das Beispiel prüft die Aufrufe, wartet bis zu fünf Sekunden auf die Nachricht und trennt beim Stoppen die Verbindung.

```pascal
if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
Deadline := GetTickCount64 + 5000;
while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
begin
  if GetTickCount64 >= Deadline then Exit;
  Sleep(10);
end;
Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

Mit **CSharpWebApp** können Sie denselben Ablauf unter `http://127.0.0.1:5080` testen. **Send request** fragt den Dienststatus über `serviceApp/request` ab und wartet bis zu drei Sekunden. Das geht auch während der Fahrt. Das Ergebnis der Fahrt steht in `motion/x/result`.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
