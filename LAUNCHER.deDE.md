# Module im RealLink2 Launcher verwalten

[English](LAUNCHER.md) · [한국어](LAUNCHER.koKR.md) · [简体中文](LAUNCHER.zhCN.md) · [日本語](LAUNCHER.jaJP.md) · [Tiếng Việt](LAUNCHER.viVN.md) · [Español](LAUNCHER.esES.md)

[README](README.deDE.md) · [Broker](BROKER.deDE.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [Topic-Schema](#topic-schema) · [Gateway-Einstellungen](#gateway-settings) · [.NET / Native C API](API.deDE.md)

RealLink2 Launcher (`SpiralLab.RealLink2.Launcher`) startet und stoppt die Module der Anlage und zeigt ihren Status und ihre Protokolle an.

Laden Sie das gemeinsame Installationsprogramm für RealLink2 Broker und Launcher für Windows x64 von [GitHub Releases](https://github.com/labspiral/reallink2/releases) herunter.

Server und Launcher sind vorausgewählt.

Deaktivieren Sie bei Bedarf eine Komponente.

Installieren Sie zuerst die .NET 10 Desktop Runtime und ASP.NET Core 10 Runtime (x64).

Nutzen Sie für die anonymen, unverschlüsselten TCP-Verbindungen ein isoliertes Testnetz.

Öffnen Sie **RealLink2 Launcher** über den Desktop oder das Windows-Startmenü. Bei einer Installation im Standardordner funktioniert auch der folgende Befehl.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## Erste Schritte

1. Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.
2. Wählen Sie `default`. Suchen Sie mit der Modulerkennung nach `CApp` und fügen Sie es hinzu. Ist die Liste leer, erstellen Sie das Beispiel und prüfen Sie den Projektordner.
3. Markieren Sie `CApp` und starten Sie es mit der Schaltfläche unter der Liste. Prüfen Sie beide Spalten. Das Programm muss laufen und MQTT muss verbunden sein.
4. Suchen Sie in RealLink2 Broker nach `equipment/c/sequence/cycleHz`. Der Wert ist die Zahl der Schleifendurchläufe pro Sekunde. Stoppen Sie die gewählte Zeile. Die Aktualisierung endet.

> Beim Anlagenstart starten alle aktivierten Module. Für eine Teilmenge wählen Sie die Module aus und klicken auf Start.

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="Symbol von RealLink2 Launcher"></a>

[![Fünf laufende Module mit MQTT-Verbindung](https://github.com/user-attachments/assets/120ea00c-bb40-40e2-89cf-5aef54315394)](https://github.com/user-attachments/assets/120ea00c-bb40-40e2-89cf-5aef54315394)

<details>
<summary>Helles Design nach Zurücksetzen und Stoppen</summary>

Modulstatus und MQTT-Verbindung werden getrennt angezeigt. Nach **Zurücksetzen** ist QualityService mit derselben PID bereit. Nach dem Stoppen von Vision-B ist der Prozess beendet und das PID-Feld leer.

[![Helles Design nach Zurücksetzen und Stoppen](https://github.com/user-attachments/assets/a44e32c3-b848-40cc-bbd9-3b559b10431f)](https://github.com/user-attachments/assets/a44e32c3-b848-40cc-bbd9-3b559b10431f)

</details>

## Anlagenprojekt ausführen

1. Starten Sie den RealLink2-Broker. Wählen Sie im Launcher ein Projekt aus oder erstellen Sie über **Neu** ein Projekt. Beim nächsten Öffnen ist das letzte Projekt ausgewählt. Die Module starten Sie manuell. Die Projektnamen beider Anwendungen dürfen verschieden sein.
2. Wählen Sie unter **Gateways** den Adapter, speichern Sie die MQTT- und Geräteverbindungen und prüfen Sie die Beispielzeilen in der **Zuordnung**. Jedes Gateway hat eine eigene MQTT-Verbindung und ein eigenes Paar aus JSON und CSV. Starten Sie nach Änderungen das betroffene Modul neu. Prüfen Sie auch Qualität und Zeitstempel der Daten, um die Geräteverbindung zu beurteilen.
3. Geben Sie unter **Modul hinzufügen** eine eindeutige ID und einen Pfad wie `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe` relativ zum ausgewählten Projektordner an. Eine Moduldatei im Projekt bleibt an ihrem Ort, auch wenn der Ordner anders heißt als die ID. Bei einer externen Moduldatei wird der gesamte Veröffentlichungsordner nach `modules/<ID>/` kopiert. Verwenden Sie dafür einen eigenen, vertrauenswürdigen Ordner. Beim Entfernen des Eintrags bleiben die Dateien erhalten. Stoppen Sie das Modul vor dem Austausch.
4. Ziehen Sie eine Zeile an der ersten Spalte oder nutzen Sie die Pfeiltasten nach oben und unten. Beim Anlagenstart starten die aktivierten Module von oben nach unten.

   Mit ↑ und ↓ wechseln Sie die Zeile, mit Page Up und Page Down die Seite. Wählen Sie mit Strg oder Umschalt mehrere Zeilen. Die unteren Schaltflächen gelten nur für die Auswahl. Der Start folgt der Liste, Stopp und Reset erfolgen in umgekehrter Reihenfolge. Reset und Debugging erfordern `ModuleHost`. Beim Wechsel zu einem leeren Projekt fragt Launcher, ob er den Modulordner durchsuchen soll. Abbrechen lässt die Liste leer. Mit Umschalt und Klick auf die letzte Zeile markieren Sie nach dem Wechsel alle Zeilen ab der ersten.

Beenden Sie vor Änderungen an Modulen und Gateways alle von Launcher gestarteten Prozesse. Das gilt auch für Aktivieren, Hinzufügen, Erkennen, Verschieben, Löschen und Aktualisieren. Suche, Statusanzeige und Stopp bleiben verfügbar.

Der Pfeil neben **Stopp** öffnet den Neustart. Prüfen Sie vor dem Stoppen oder Neustarten Projekt, Anzahl und Modul-IDs. Abbrechen behält den Zustand bei.


   Pro Windows-Benutzersitzung läuft nur ein Launcher. Eine zweite Instanz meldet sich und endet. Öffnen Sie das vorhandene Fenster im Infobereich. Der gemeinsame Speicher heißt standardmäßig `reallink2`.

   Die Anlagenschaltflächen zeigen den Fortschritt. Hellgrün steht für alle aktiven Module im Betrieb, Orange für Teilbetrieb oder Störungen und Grau für Stillstand. Wählen Sie mehrere Zeilen und klicken Sie unten auf Löschen oder drücken Sie `Entf`. Prüfen Sie die IDs. Stoppen Sie zuvor alle ausgewählten Prozesse, die der Launcher gestartet hat. Die Dateien bleiben erhalten.

5. Stoppen Sie vor dem Projektwechsel die vom Launcher gestarteten Prozesse. Das Schließen des Fensters blendet es im Infobereich aus. Bestätigen Sie dort **Beenden**, um die verwalteten Prozesse in umgekehrter Reihenfolge zu beenden. Extern gestartete Anwendungen bleiben geöffnet.

Beenden Sie die gestarteten Module.

Wählen Sie unter **Einstellungen → Allgemein → Projektverzeichnis** den Ordner, der `RealLink1` und weitere Projekte enthält.

Der Pfad bleibt in `projects/launcher.json` im Installationsverzeichnis gespeichert.

Dateien werden nicht verschoben.

Unter **Module erkennen** stehen **Alle auswählen** und **Auswahl aufheben** bereit.

```text
projects/
  launcher.json
  RealLink1/
    modules.json
    mqtt.json
    logging.json
    logs/
    topics.csv
    gateways/
      PLC01/melsec.json     PLC01/melsec.csv
      Modbus/modbus.json    Modbus/modbus.csv
      OpcUa/opcua.json      OpcUa/opcua.csv
      OpcUaServer/opcuaserver.json    OpcUaServer/opcuaserver.csv
      SecsGem/secsgem.json  SecsGem/secsgem.csv
    modules/
      WinFormsApp/net9.0-windows/WinFormsApp.exe
      CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
      Sensor/EquipmentModule.dll
      Modbus/GatewayApp.exe
```

Beschränken Sie Schreibrechte auf vertrauenswürdige Bediener. RealLink2 Broker speichert SQLite und Protokolle separat unter `db/<Projekt>/`.

## Die Reihenfolge von Störungen prüfen

1. **Alarme** zeigt aktuelle Fehler und Warnungen. Wenn Vision die Verbindung verliert, erscheint eine Warnung. Beim Warten auf die erste manuelle Verbindung erscheint keine.
2. **Quittieren** vermerkt die Uhrzeit und lässt den Modulzustand unverändert. Nach der Behebung verschwindet der Alarm. Tritt er erneut auf, steigt der Zähler und Sie müssen erneut quittieren.
3. Vergleichen Sie in der **Zeitachse** die Zustandsbalken und Wechsel der Module. Zoomen Sie mit dem Mausrad und ziehen Sie die Ansicht seitlich. **Live** zeigt die letzte Minute. Wählen Sie einen Punkt und dann **Protokolle** für den zeitlich nächsten Eintrag des Moduls im Speicher oder **Module** für die zugehörige Zeile. Die Zahl unter dem Balken fasst zeitlich nahe Ereignisse zusammen. Ein Klick hält die Ansicht an. Weitere Klicks zeigen die Ereignisse der Reihe nach. Live setzt die Anzeige fort.

Prüfen Sie bei einer Kamerawarnung, ob sich das Modul laut [Clienthistorie des Brokers](BROKER.deDE.md#sessions) zu dieser Zeit neu verbunden hat. Bei stabiler Verbindung vergleichen Sie die `CaptureId` von Anforderung und Ergebnis.

Beide Registerkarten lassen sich als Fenster öffnen. Die Zeitachse hält die letzten 5.000 seit dem Öffnen des Projekts beobachteten Ereignisse vor. Speichern Sie vor dem Projektwechsel oder Beenden ein Diagnose-ZIP, um sie aufzubewahren.

## Modul aktualisieren oder wiederherstellen

Stoppen Sie vor einem Update alle vom Launcher gestarteten Module.

1. Stoppen Sie zum Beispiel `modules/Vision/Vision.exe`. Markieren Sie nur diese Zeile und wählen Sie das Symbol **Modul aktualisieren** unter der Liste. Ein eigener Modulordner ist erforderlich. Integrierte Gateways sind ausgeschlossen.
2. Öffnen Sie eine vertrauenswürdige ZIP-Datei, die direkt auf der obersten Ebene `Vision.exe` und alle benötigten Dateien enthält. Verwenden Sie ZIP für .NET-App-Hosts. Eine eigenständige EXE oder Modul-DLL können Sie auch durch eine gleichnamige Datei ersetzen.
3. Prüfen Sie Versionen und Plattform in der **Vorschau**. Nach Bestätigung sichert der Launcher den bisherigen Ordner im Projekt unter `backups/Vision/`. Das ZIP ersetzt auch die lokalen Einstellungen im Ordner. Das Modul bleibt gestoppt.
4. Wählen Sie unter **Sicherung wiederherstellen** eine Sicherung aus und bestätigen Sie die Vorschau. Auch der aktuelle Ordner wird vor der Wiederherstellung gesichert.

## Verbindung und Überwachung

Die Titelleiste zeigt den vollständigen Projektpfad. Die Statusleiste des Brokers zeigt TCP und den Namen des gemeinsamen Speichers. QoS enthält Stufe und Zustellart.

Beim horizontalen Scrollen bleiben Reihenfolge, Modul-ID, Status und MQTT-Verbindung sichtbar.

Neben der Verbindungsquelle stehen Warnungen, Fehler, Laufzeit und Ressourcennutzung.

Build-Details und Dateipfade finden Sie weiter rechts.

In RealLink2 Broker und Launcher wählen oder erstellen Sie links oben ein Projekt.

Das Zahnrad rechts oben öffnet die Einstellungen.

Wechseln Sie das Design dort oder unten zwischen Version und Betriebsstatus.

Jede App speichert ihre Auswahl separat.

Wählen Sie ein Modul aus. Darunter sehen Sie die letzte Warnung und den letzten Fehler. Zeigen Sie im CPU-, Speicher- oder Netzwerkdiagramm auf einen Messpunkt, um die Ortszeit und den Wert zu sehen. Lücken bleiben leer. Der gesamte Verlauf steht im Protokoll.

Zeigen Sie auf die Versionsnummer, um CPU-Modell, physische Kerne, logische Prozessoren, Nenntakt sowie Gesamt- und freien Speicher für RAM und Projektlaufwerk anzuzeigen.

Linksklick auf das Infobereichssymbol öffnet das Fenster. Rechtsklick zeigt Status, Einstellungen, Projektordner und Beenden mit Rückfrage.

**Module erkennen** zeigt nicht registrierte EXE-Dateien und .NET-Modul-DLLs im Ordner `modules/` des ausgewählten Projekts.

Prüfen Sie die Pfade, wählen Sie vertrauenswürdige Programme und vergeben Sie eindeutige IDs.

Starten Sie die Module nach dem Speichern separat. [Vorlage](DEMOS.deDE.md#module-template)

Treffer erscheinen während der Suche.

Die Gesamtauswahl gilt auch für spätere Treffer.

Abbrechen beendet die Suche ohne Registrierung.

Der Launcher erkennt die unterstützten Befehle automatisch. Jeder Ordner direkt unter `modules/` erhält eine Zeile. Enthält `Camera/` etwa `Debug/Camera.exe` und `Release/Sensor.dll`, wählen Sie in dieser Zeile einen Pfad. Auch **Alle auswählen** registriert nur eine Datei pro Ordner. Um beide Programme zu starten, legen Sie sie in getrennten Ordnern direkt unter `modules/` ab.

Der Launcher prüft den Broker vor dem Start oder Neustart. Ist er nicht erreichbar, wird der gesamte Auftrag zurückgestellt. Laufende Module bleiben aktiv. Starten Sie den Broker an der angezeigten Adresse und klicken Sie erneut auf **Start** oder **Anlage starten**. Apps mit manueller Verbindung können Sie separat öffnen.

Im Programmmodus gibt `mqtt.default.json` neben der ausführbaren Datei der Konsolenbeispiele die zu prüfende Adresse an. Ändern Sie die Adresse im Code, passen Sie auch diese Datei an. Eigene Programme ohne Adressangabe verwalten die Verbindung selbst.

Wählen Sie ein Modul und klicken Sie unten auf **Modulordner öffnen**.

Der Explorer öffnet den Ordner der ausführbaren Datei.

Bei separat gestarteten Modulen ist dies der tatsächliche Ordner des laufenden Prozesses.

Hellgrün bedeutet in Betrieb, Grün bedeutet mit MQTT verbunden.

Rot zeigt eine getrennte Verbindung oder einen nicht erreichbaren Broker an.

Ein reguläres Ende erscheint grau.

Die Laufzeit zählt auch Bereitschaft nach Reset und bleibt beim Prozessende stehen.

Details zeigen Start- und Endzeit.

Bestätigen Sie den Start und Stopp der Anlage. Während des Starts sehen Sie Fortschritt und Dauer und können Zeilen auswählen und Protokolle lesen.

<a id="module-order"></a>

### Modulreihenfolge · Diagnose-ZIP

Setzen Sie `Motion` über `Vision` und aktivieren Sie beide. Motion startet zuerst, Vision stoppt zuerst. Beim Neustart stoppt der Launcher die Auswahl von unten nach oben und startet sie von oben nach unten. Die Reihenfolge steht in `modules.json` im Projekt. Prüfen Sie die Betriebsbereitschaft der Anlage im ausführenden Modul.

Wählen Sie **Diagnose-ZIP** und speichern Sie die Datei. Prüfen Sie Zustand und Exitcode in `report.json` sowie Meldungen, Ausnahmen und Aufrufstapel zur gleichen Zeit in `events.jsonl`. Unter `logs/<ID>/` liegen aufbewahrte Protokolle und Minidumps. Entpacken Sie die zum Dump gehörende Datei `*.symbols.zip` für die Symbole vom Absturzzeitpunkt.

`symbols/` enthält PDBs passend zum Build beim Export. `manifest.json` enthält Hashwerte und Gründe für fehlende Dateien. Bei deaktivierten Dumps oder Builds ohne Symbole fehlen diese Daten. Prüfen Sie Protokolle und Speicher vor der Weitergabe auf vertrauliche Inhalte.

<a id="health"></a>

### Steuerungszyklus überwachen

**Zyklus** zeigt den Fortschritt unabhängig von Prozess und MQTT. Melden Sie jeden abgeschlossenen Zyklus einmal mit demselben Modul wie beim Host. Die Überwachung beginnt beim ersten Aufruf. „—“ bedeutet, dass keine Meldung vorliegt.

<a href="https://github.com/user-attachments/assets/5ccb6811-2b82-4dd2-bce6-2abb33ccb08a"><img src="https://github.com/user-attachments/assets/5ccb6811-2b82-4dd2-bce6-2abb33ccb08a" width="830" alt="Zustand der Steuerschleife · Vision"></a>

Vision hat im Bild ein Ziel von 50 ms. Ersetzen Sie die 5 ms im Beispiel durch Ihre Sollzeit. `ReportCycle` meldet den Fortschritt und stellt den Takt nicht ein.

Wählen Sie das Modul für letzte Meldung, Sollperiode, mittleren und höchsten Abstand, Hz und Text. Als verzögert gilt ein Mittelwert über dem doppelten Soll oder eine Pause von mindestens 3 Perioden und 1 Sekunde. Ab 10 Perioden und mindestens 3 Sekunden gilt das Zeitlimit. Launcher prüft beim Aktualisieren und startet die Anlage deshalb nicht neu.

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### Ein ausgefallenes Modul wieder starten

Bei einem Absturz oder Workerfehler eines gestarteten Moduls wählt Launcher die Zeile einmal aus.

Die Suche wird nur gelöscht, wenn sie die Zeile verdeckt.

Unten stehen Exitcode und, soweit verfügbar, Ausnahme und Aufrufliste zum Kopieren.

Prüfen Sie sensible Angaben vor der Weitergabe.

Normales Beenden oder manuelles Erzwingen ändert die Auswahl nicht.

Launcher behält bis zu 4.096 Zeichen der Standardfehlerausgabe. Ohne gemeldete Ausnahme liegt eventuell nur der Exitcode vor.

[![Absturzbericht](https://github.com/user-attachments/assets/9dc8aff2-d9a2-42af-9e7d-216cdfbd3048)](https://github.com/user-attachments/assets/9dc8aff2-d9a2-42af-9e7d-216cdfbd3048)

Kopieren Sie zuerst die Diagnose.

Hat der Prozess bei einem Workerfehler noch eine PID, beheben Sie die Ursache und wählen Sie **Zurücksetzen → Starten**.

Bei beendetem Prozess wählen Sie **Starten**.

Nur laufende Clients können sich automatisch neu verbinden.

### Broker-Verbindung und Priorität

Wählen Sie unter **Einstellungen → Netzwerk → Globale MQTT-Einstellungen** TCP/IP, gemeinsamen Speicher oder die Programmeinstellungen.

`projects/launcher.json` speichert IP-Adresse, Port und Speichernamen.

Nur die gewählte Verbindung wird verwendet.

Auf demselben PC muss der Speichername mit RealLink2 Broker übereinstimmen.

Der Standard ist `reallink2`.

Unter **MQTT-Quelle** steht **Programm** für die App oder die Gateway-JSON-Datei.

**Global**, **Projekt** und **Modul** zeigen, wo der Launcher die Verbindung vorgibt.

Im Betrieb gilt die aktuelle Quelle, im Stillstand die des nächsten Starts.

Bei `*` zeigt der Mauszeiger über der Markierung beide Einstellungen.

Neue Projekte übernehmen die globalen Werte.

Wählen Sie für bestehende Projekte **Broker → Launcher-Standard**.

Einstellungen für Module oder Gateways haben Vorrang vor der `mqtt.json` des Projekts und diese vor den globalen Werten.

Die Programmeinstellungen verwenden direkt den Code oder die Gateway-JSON.

Starten Sie betroffene Module neu.

Wählen Sie Module mit Strg oder Umschalt aus und öffnen Sie unten das Zahnrad für die gemeinsamen MQTT-Einstellungen.

Bei unterschiedlichen Werten wählen Sie zuerst einen gemeinsamen Modus.

Die Details zeigen die Quelle, die aktuelle Verbindung und Änderungen für den nächsten Start.

In Mittelstellung übernimmt der Schalter für die automatische Wiederverbindung die Programmvorgabe.

Der Brokerstatus gilt für das gewählte Modul oder Projekt.

Zeigen Sie darauf, um das Ziel zu sehen.

Lokale TCP-Listener und gemeinsamer Speicher werden ohne Client geprüft.

Klicken Sie für einen entfernten TCP-Test.

Nur das Modul bestätigt MQTT.

Bei Programmeinstellungen dient der lokale Port 1883 als Referenz.

Erstellen Sie ein leeres Projekt oder kopieren Sie einen Projektordner mit Modulen, MQTT-Einstellungen und JSON- und CSV-Dateien der Gateways.

Prüfen Sie vor dem Start die Client-IDs und Geräteadressen.

Ziehen Sie Zeilen in die gewünschte Startreihenfolge.

Der Stopp erfolgt umgekehrt.

Das obere Zahnrad öffnet Sprache, Design und Aktualisierung.

Suchen Sie nach Modul-ID, Beschreibung oder Pfad.

Die Auswahl zeigt CPU, Arbeitsspeicher und MQTT-Datenrate der letzten 60 Sekunden.

TCP und SHM werden getrennt gemessen, ohne Geräteverkehr.

Nur hier gestartete Prozesse lassen sich nach Bestätigung zwangsweise beenden.

Wählen Sie die Zeile mit der Warnung oder dem Fehler aus. Im unteren Bereich bleiben Zeilenumbrüche erhalten. Lange Zeilen werden umgebrochen. Scrollen Sie oder ziehen Sie die Trennlinie nach oben. **Kopieren** übernimmt die gesamte empfangene Meldung.

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### Topic-Schema

Öffnen Sie **Topic-Schema** im gewählten Projekt.

Der Launcher legt `topics.csv` neben `modules.json` an.

Die erste Datei in `default` enthält 58 Beispiele für Achsen, digitale Ein- und Ausgänge, Sensoren, Aktoren, Bildverarbeitung, Laserbearbeitung, Anlagenzustand, Fehler, Warnungen, Rezepte und HMI-Bedienung.

Andere neue Projekte beginnen leer.

Projektkopien sind unabhängig.

Vorhandene Dateien bleiben erhalten.

Beim CSV-Import und -Export öffnet sich der aktuelle Projektordner.

1. Suchen Sie mit `Ctrl+F` nach Topic, Modul, Beschreibung oder Adresse. Fügen Sie eine Zeile hinzu oder duplizieren Sie sie. Beachten Sie die Groß- und Kleinschreibung des Sendenamens und trennen Sie Empfänger mit `;`.
2. Beschreiben Sie den Zweck sowie Felder, Typen und Grenzen in `PayloadSpec`. Beispiele unterstützen `JSON`, `Text`, `Number`, `Integer`, `Boolean` und `Hex`. Verwenden Sie `true` oder `false` für Boolean und Bytepaare wie `0A FF` für Hex. Legen Sie Einheit, QoS und Retain fest.
3. Speichern Sie mit `Ctrl+S`. Der Export enthält alle Zeilen als UTF-8-CSV. **CSV anfügen** ergänzt den Entwurf um neue Zeilen. Behalten Sie die Kopfzeile und eindeutige Namen bei. Bei externen Änderungen exportieren Sie den Entwurf separat und öffnen den Editor erneut.
4. Suchen Sie in `default` nach `D100`. MELSEC sendet `equipment/eq01/state/temperature`, SECS/GEM nutzt es als SVID 101. Mit **Öffnen / hinzufügen** übernehmen Sie ein Topic. In der **Zuordnung** können Sie gespeicherte Namen wählen. Umbenennen ändert keine Gerätezuordnung.

Beim Speichern werden alle Zeilen auf Duplikate und die Syntax der Beispiele geprüft, einschließlich ausgeblendeter Zeilen.

`PayloadSpec` dokumentiert die Vereinbarung.

Das Speichern sendet keine Nachrichten und aktiviert keine Prüfung im Broker.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

In `topics.csv` und den Gateway-CSV-Dateien kennzeichnen `;` und `#` am Zeilenanfang einen Kommentar.

Führende Leerzeichen sind erlaubt.

Zeichen innerhalb eines Feldes oder in Anführungszeichen bleiben erhalten.

Beim Speichern der Originaldatei bleiben Kommentare bestehen.

**Starten ▾ → Visual Studio**

Wählen Sie ein Modul.

**Debuggen starten** startet einen neuen Prozess und hält vor der Initialisierung im aktuellen `ModuleHost` an.

**Visual Studio an laufendes Modul anfügen** verbindet sich ohne Neustart.

Verwenden Sie passende PDB-Dateien und eigene Haltepunkte.

F5 setzt die Ausführung fort.

Nach einem Absturz finden Sie PID, Exitcode, Pfad und Fehlerausgabe im ausgewählten Eintrag und im Protokoll.

Die Statusleiste summiert CPU, Arbeitsspeicher und TCP-Durchsatz aller Modulprozesse.

Der TCP-Tooltip zeigt zusätzlich den Durchsatz des gemeinsamen Speichers.

<a id="module-logs"></a>

### Protokolle

Protokolle stehen im letzten Tab. Die Farben entsprechen dem Modulstatus. Informationen sind grün, Warnungen orange und Fehler sowie kritische Fehler rot.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Mit **In eigenem Fenster öffnen** (↗) sehen Sie Protokolle neben der Modulliste. **Tab andocken** oder das × des Fensters stellt den Tab mit seinen Filtern wieder her.

Filtern Sie die Protokolle nach Instanz-ID.

Gateways melden Start und Stopp (2002, 2003), Geräteverbindung (2004), Qualitätsfehler (2005) und Wiederherstellung (2006).

Ein anhaltender Qualitätsfehler erzeugt nur eine Warnung pro Zuordnung.

Liste und Details zeigen Ortszeit, Dateien enthalten UTC-Zeitstempel.

Unter **Einstellungen → Protokolle** legen Sie die Mindeststufe je Projekt und Modul fest und schalten Anzeige und Dateiausgabe getrennt ein.

Vorgaben in `logging.json` sind Information, 10.000 Zeilen, 100 MB pro Datei und 90 Tage.

Bei geöffnetem Projekt empfängt der Launcher lokale Einträge registrierter Module über eine Named Pipe auch ohne MQTT und schreibt sie nach `logs/<Modul>/*.jsonl`.

Bei voller Warteschlange können Einträge verloren gehen.

Neue Einträge erscheinen unten. **Automatisch scrollen** ist anfangs aktiv. Schalten Sie es aus, um beim Lesen die Position zu halten. **Pause** friert die Anzeige ein, bis Sie sie fortsetzen.

<a id="log-filter"></a>

Markieren Sie unter **Protokolle → Alle Module** Vision und Motion. **Nur Auswahl** zeigt nur deren Einträge. **In Liste hervorheben** umrahmt diese Zeilen mit abgerundeten Ecken und lässt die übrigen Einträge sichtbar. Heben Sie die Auswahl auf, um alles ohne Hervorhebung zu sehen. Stufe und Suchbegriffe gelten in beiden Ansichten.

<a href="https://github.com/user-attachments/assets/d7c0b99f-7f79-43ad-bb3f-de6d7069ce68"><img src="https://github.com/user-attachments/assets/d7c0b99f-7f79-43ad-bb3f-de6d7069ce68" width="830" alt="Protokolle mehrerer Module hervorheben · Vision + Motion"></a>

Ein Doppelklick öffnet das Modul. Exportieren speichert die angezeigten Einträge als CSV oder JSON.

Filter und das Leeren der Anzeige ändern keine Protokolldateien.

#### Modulfehler untersuchen

Kamera A meldet bei Bild 42 eine Zeitüberschreitung. Importieren Sie in .NET `Microsoft.Extensions.Logging` und übergeben Sie die Ausnahme zusammen mit den Werten.

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "Zeitüberschreitung bei Bild {Frame} an Kamera {CameraId}", 42, "A");
}
```

Suchen Sie nach `CameraId` oder `Frame`. Die Detailansicht und JSON enthalten den Fehlertyp `ExceptionType`, die Aufrufliste `StackTrace`, die Vorlage `MessageTemplate` und die Werte `Properties`.

**Einstellungen → Protokolle → Minidumps bei Absturz speichern** (`EnableDumps`) · Die Option ist pro Projekt standardmäßig aktiv. Normales Beenden, manuelles Beenden per Kill und abgefangene Fehler bei fortgesetztem Betrieb erzeugen keinen Dump.

1. Suchen Sie nach `AbnormalExit`. Prüfen Sie PID, Exitcode und `DumpPath` oder `DumpError`.
2. Wählen Sie ein Modul. **Starten ▾ → Minidump in Visual Studio öffnen…**
3. Wählen Sie die Datei nach Ortszeit, PID und Größe. Die neueste steht oben. **Visual Studio** öffnet den Dump ohne Neustart des Moduls. Verwenden Sie die passende Programmdatei und die PDB desselben Builds.

> `logs/<ID>/crash-*.dmp` · Nur vom Launcher gestartete Module können den Fehler vor Prozessende melden. Bei frühem Abbruch vor der SDK-Initialisierung oder erzwungenem Ende bleibt eventuell nur der Exitcode. Dumps unterliegen der Aufbewahrungsfrist der Protokolle und können vertrauliche Daten enthalten. Beschränken Sie den Zugriff.

<a id="gateway-settings"></a>

### Gateway-Einstellungen

[GEM300](GATEWAY_GEM300.deDE.md) · Fügen Sie GEM300 unter Gateways hinzu. Stellen Sie passives HSMS, Rezepte und Antwortzeit ein. Öffnen Sie am laufenden Modul HSMS → Aufträge.

**Gateways → Zuordnung**

Unter **Gateways → Gateway hinzufügen** wählen Sie Typ, eindeutige Modul-ID und **Integriert** oder **Eigene EXE**.

Wählen Sie die veröffentlichte EXE für diesen Typ.

Launcher übergibt den Instanzordner als erstes Argument.

Prüfen Sie beide Registerkarten und speichern Sie die Einstellungen und Themen.

Jede Instanz verwendet `projects/RealLink1/gateways/<ID>/`.

JSON und CSV im Stammordner sind Vorlagen.

Verwenden Sie unterschiedliche MQTT-Client-IDs, Ausgabethemen und Listener-Ports.

Starten Sie nur die geänderte Instanz neu.

Prüfen Sie PID, MQTT, Protokolle und Datenqualität getrennt.

Konfigurieren Sie HSMS-Timer, Linktest und Protokollierung für SECS/GEM. Wählen Sie das laufende Modul und öffnen Sie **HSMS**, um Variablen, Berichte, Alarme und den Datenverkehr zu prüfen.

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.deDE.md) · [Modbus TCP](GATEWAY_MODBUS.deDE.md) · [OPC UA Client](GATEWAY_OPCUA.deDE.md) · [OPC UA Server](GATEWAY_OPCUASERVER.deDE.md) · [SECS/GEM](GATEWAY_SECSGEM.deDE.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.deDE.md) · [Siemens S7](GATEWAY_S7.deDE.md) · [Omron FINS/TCP](GATEWAY_FINS.deDE.md)

<a id="native-modules"></a>

### Lebenszyklus der Module

Der Launcher verwaltet alle registrierten Module in einer Liste. Ziehen Sie die Nummer in der ersten Spalte an die gewünschte Position, um die Startreihenfolge zu ändern.

Übergeben Sie `client.ShutdownRequested` bei fensterlosen .NET-Anwendungen an den Webhost. Bei Desktopanwendungen fordert Launcher das Schließen des Fensters an.

Die Modul-ID ist schon vor dem Verbinden sichtbar. Die Spalte MQTT zeigt den Verbindungsstatus.

Jede gleichzeitige Verbindung benötigt eine eigene ID.

Die WPF-, WinForms-, Web- und MFC-Beispiele verwenden beim Start über Launcher die registrierte ID.

| Funktionen | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT und Protokollierung | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + Start, Stopp und Reset | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · zusätzlich lokale Messwerte | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Ein Client übernimmt MQTT und Modulbefehle.

C und C++ verwenden dieselbe UTF-8-C-API in `reallink2_c.h`.

MSVC bindet die passende Importbibliothek ein.

C++Builder lädt Funktionen über `GetProcAddress`.

Verwenden Sie für Start- und Stopp-Rückrufe `rl2_module_host_run`, für direkte Verbindungen `rl2_mqtt_connect`. Geben Sie das Handle nach Abschluss aller Vorgänge mit `rl2_mqtt_destroy` frei.

Bei `Warning` läuft das Modul weiter.

Wählen Sie es aus, um die Warnung zu lesen oder zu kopieren.

Setzen Sie in .NET `WarningMessage` und löschen Sie die Meldung mit `null`.

Bei `Error` prüfen Sie zuerst `ErrorMessage` und die Ausnahmedetails.

Setzen Sie anschließend das Modul zurück und starten Sie es erneut.

C++ und C liefern UTF-8-Meldungen über die folgenden Rückruffunktionen.

| [.NET](demos/default/CSharpConsoleApp/Program.cs) | [C](demos/default/CApp/main.c) / [C++](demos/default/CppApp/CppApp.cpp) |
| --- | --- |
| `RealLinkModuleConfig` | `rl2_config` |
| `RealLinkClient` | [`rl2_module`](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| `RealLinkFactory.Create` | `rl2_module_create` / `rl2_module_sampled_create` |
| `ConnectAsync` | `rl2_mqtt_connect` |
| `SubscribeAsync` | `rl2_mqtt_subscribe` |
| `PublishAsync` | `rl2_mqtt_publish` |
| `ModuleHost.LauncherModuleId` | `rl2_module_get_launcher_id` |
| `WarningMessage` | `warning_message` |
| `ErrorMessage` | `error_message` |
| `ModuleHost.RunAsync` | `rl2_module_host_run` |
| `OnInitializeAsync` | `on_initialize` |
| `OnStartingAsync` | `on_starting` |
| `OnStoppingAsync` | `on_stopping` |
| `OnResetAsync` | `on_reset` |
| `IsConnected` | `is_connected` |
| `Dispose` | `on_release` |

Die Initialisierung erfolgt vor dem ersten Start.

Beim Zurücksetzen stoppt das Modul, löscht seinen Zustand und initialisiert sich erneut.

Es wartet in `Ready` auf den nächsten Start.

Native Rückrufe laufen synchron.

Führen Sie den Host außerhalb des UI-Threads aus und halten Sie das Modul bis zur Rückkehr des Hosts am Leben.

<a id="module-library"></a>

## Module als EXE oder .NET-DLL

Eine EXE ruft in `Main` die Methode `ModuleHost.RunAsync` auf. Eine .NET-DLL benötigt kein `Main`. Der Launcher startet für jede DLL-Instanz einen eigenen `ModuleHost.exe`-Prozess.

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

Erstellen Sie eine .NET 10-Klassenbibliothek für AnyCPU oder x64.

Stellen Sie genau eine öffentliche konkrete Unterklasse von `RealLinkClient` mit einem öffentlichen Konstruktor für `RealLinkModuleConfig` bereit.

Der Host übergibt die registrierte ID und aktiviert standardmäßig die automatische Wiederverbindung.

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

Ein öffentlicher parameterloser Konstruktor kann die Konfiguration auch selbst erstellen.

Übergeben Sie so bei `RealLinkSampledClient` die Topics und `ClientId` in `RealLinkSampledModuleConfig`.

Liefern Sie den gesamten Veröffentlichungsordner aus.

Mit passender PDB können Sie vor der Initialisierung anhalten oder den Debugger an den laufenden Host anfügen.

Native Module verwenden EXE-Dateien.

## Modul anbinden

Unter Windows mit .NET 8–10 verwenden F5, Kommandozeile und Launcher denselben Einstiegspunkt.

Registrieren Sie den gleichen Projektnamen und dieselbe Modul-ID.

Lassen Sie bei rein externer Ausführung den EXE-Pfad leer.

Dieser Eintrag ist anfangs vom Sammelstart ausgeschlossen.

Eine MQTT-Verbindung allein ermöglicht keine Prozesssteuerung.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // Tragen Sie für den Direktstart dasselbe Projekt und dieselbe Modul-ID im Launcher ein.
        var config = new RealLinkModuleConfig { ClientId = "vision", IsAutoReconnect = true };
        using var module = new VisionModule(config);
        await ModuleHost.RunAsync(module, "RealLink1", CancellationToken.None);
    }
}

internal sealed class VisionModule : RealLinkClient
{
    public VisionModule(RealLinkModuleConfig config) : base(config) { }

    protected override async Task OnStartingAsync(CancellationToken token)
    {
        await base.OnStartingAsync(token);
        await SubscribeAsync("vision/input", cancellationToken: token);
    }
}
```

Bei direktem Start gelten die Werte im Code.

Der Launcher prüft zuerst das Modul, dann das Projekt und zuletzt die globale Einstellung.

Der Programmmodus übernimmt die Werte im Code.

Bei TCP und gemeinsamem Speicher lässt sich die automatische Wiederverbindung einstellen.

Modulname, MQTT-Client und Protokolle verwenden dieselbe ID. Setzen Sie für den direkten Start `ClientId` in .NET oder `client_id` in C. Wenn Sie die Anwendung als `Camera` im Launcher registrieren und starten, erscheint `Camera` auch im Broker und in den Protokollen. Jede gleichzeitige Verbindung braucht eine eigene ID.

Das SDK liest die Einstellungen von Launcher automatisch. Der direkte Start verwendet dieselbe Main-Methode. Stoppen Sie die Module in Launcher.

Starten Sie den Broker und führen Sie [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) mit F5 aus. `equipment/console/sequence/cycleHz` zeigt die gemessenen Schleifendurchläufe pro Sekunde.

Bereiten Sie den Start in `OnInitializeAsync` und `OnStartingAsync` vor und warten Sie auf die Verbindung der Basisklasse.

Behandeln Sie den Abbruch in `ExecuteAsync` und geben Sie Geräte im `finally`-Block frei.

`IRealLinkModule` bietet `InitializeAsync`, `StartAsync`, `StopAsync`, `ResetAsync`, `State` und `ErrorMessage`.

Die Steuerung läuft über eine lokale Named Pipe desselben Benutzers.

Nur der startende Launcher kann den Prozess zum Beenden auffordern.

Bei externen Modulen startet die Arbeit nach dem Zurücksetzen im selben Prozess neu.

Prüfen Sie nicht reagierende Prozesse manuell.

## Veröffentlichen und prüfen

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

Fügen Sie in Launcher `bin/publish/console/CSharpConsoleApp.exe` mit der ID `CSharpConsoleApp` zu `default` hinzu. Der externe Ausgabeordner wird ins Projekt kopiert. Starten Sie nur eine Instanz pro ID.

Stoppen Sie das Modul vor dem Austausch der Gateway-Dateien. Speichern Sie Einstellungen und Zuordnungen im Projektordner.

## MCP · KI-Werkzeug auf diesem PC verbinden

[MCP — Anlagenzustand mit KI prüfen](MCP.deDE.md)

`http://127.0.0.1:18771/mcp`

Unter **Einstellungen → MCP** im aktuellen Projekt aktivieren, Token ausstellen, einmal kopieren und speichern. Im Streamable-HTTP-Client den Header `Authorization: Bearer <token>` setzen. Jede App hat ein eigenes Token für 30 Tage. Bei Rechteänderungen ein neues ausstellen. Widerruf speichern. Ergebnisse können an den KI-Dienst gehen. Die abtrennbare MCP-Registerkarte zeigt die letzten 250 Zugriffe.

„Warum kam F01 zu spät?“ Prüfen Sie `launcher_modules`, `launcher_metrics` und `launcher_logs`. Für Text und Aufrufliste Protokolldetails freigeben. `launcher_topics` und `launcher_gateway_check` vergleichen Regeln und Zuordnungen offline. Nur freigegebene IDs steuern. Reihenfolge in `launcher_plan` prüfen und Einmalticket innerhalb von 60 Sekunden mit `launcher_execute` verwenden. Lokal bestätigen.

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
