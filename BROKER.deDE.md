# RealLink2 als MQTT-Broker einsetzen

[English](BROKER.md) · [한국어](BROKER.koKR.md) · [简体中文](BROKER.zhCN.md) · [日本語](BROKER.jaJP.md) · [Tiếng Việt](BROKER.viVN.md) · [Español](BROKER.esES.md)

[README](README.deDE.md) · [Schnellstart](README.deDE.md#start) · [Launcher](LAUNCHER.deDE.md) · [Demos](DEMOS.deDE.md)

RealLink2 Broker (`SpiralLab.RealLink2.Broker`) verteilt MQTT-Nachrichten und speichert Retain-Werte. Module und Gateway-Zuordnungen verwalten Sie im [Launcher](LAUNCHER.deDE.md).

Der Tab **Themen** ist schon vor dem Anlegen eines Testclients sichtbar.

## Broker installieren und starten

Laden Sie das gemeinsame Installationsprogramm für RealLink2 Broker und Launcher für Windows x64 von [GitHub Releases](https://github.com/labspiral/reallink2/releases) herunter.

Server und Launcher sind vorausgewählt.

Deaktivieren Sie bei Bedarf eine Komponente.

Installieren Sie zuerst die .NET 10 Desktop Runtime und ASP.NET Core 10 Runtime (x64).

Nutzen Sie für die anonymen, unverschlüsselten TCP-Verbindungen ein isoliertes Testnetz.

Öffnen Sie **RealLink2 Broker** über den Desktop oder das Windows-Startmenü. Bei einer Installation im Standardordner funktioniert auch der folgende Befehl.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

1. **Projekt → Broker starten** · `127.0.0.1:1883`
2. Nach dem Schnellstart `equipment/axis/0/speed` auswählen und `12.5` prüfen. Ein Klick auf den Spaltenkopf sortiert, Ziehen am Rand ändert die Breite. Auswahl und Änderungen haben eigene Farben. Clientliste und Design in der Statusleiste umschalten.
3. Nach dem Schließen läuft der Broker im Infobereich weiter. Zeigen auf das Symbol zeigt Status und Clientzahl, Klicken öffnet das Fenster. Beenden im Kontextmenü bestätigen. Menü und Statusleiste zeigen die Version.

<a href="https://github.com/user-attachments/assets/0d3283c3-0fe2-4cce-8cc6-212183cd6549"><img src="https://github.com/user-attachments/assets/0d3283c3-0fe2-4cce-8cc6-212183cd6549" width="760" alt="Trend und Themendiagnose"></a>

## Broker-Lizenz und Testzeit

Mit einem gültigen Lizenzschlüssel für SpiralLab.Sirius3 nutzen Sie den RealLink2-Broker kostenlos. Ein zusätzlicher Kauf ist nicht erforderlich.

[Vollständige Lizenzvereinbarung für den Broker](LICENSE.deDE.md)

Nur der Broker prüft den USB-Lizenzschlüssel. Mit gültigem Schlüssel gibt es keine Zeitbegrenzung. Ohne Schlüssel weist ein Dialog auf den 30-minütigen Testbetrieb hin. Die Statusleiste zeigt die verbleibende Zeit. Ein Projektwechsel oder ein Neustart des Listeners setzt die Zeit nicht zurück. Nach Ablauf stoppt die Kommunikation. Der Broker zeigt eine Warnung und beendet sich nach 10 Sekunden, auch im Infobereich.

## Ohne Code ausprobieren

Die Kamera an Station A hat ein Teil geprüft. Auf dem Bildschirm soll zu sehen sein, dass es die Prüfung bestanden hat.

Das **Topic** ist der gemeinsame Name. Beide Apps verwenden `demo/result`.

Die **Nutzdaten** sind der Inhalt. JSON gibt den Werten Namen. `station` nennt den Prüfplatz. `ok` ist bei Erfolg `true`, bei einem Fehler `false`.

```json
{"station":"A","ok":true}
```

1. Öffnen Sie einen Testclient und verbinden Sie ihn. Abonnieren Sie `demo/result`. So weiß der Broker, welche Nachrichten Sie empfangen möchten.
2. Verbinden Sie einen zweiten Client mit einer anderen ID. Wählen Sie JSON und senden Sie den Inhalt oben an `demo/result`. Lassen Sie Retain ausgeschaltet.
3. Im ersten Client erscheinen `A` und `true`. Ändern Sie `true` in `false` und senden Sie erneut. Prüfen Sie das Ergebnis.

Bei QoS 1 bestätigt der Broker den Empfang. Eine Nachricht kann zweimal ankommen. Bei Retain 0 speichert der Broker diese Nachricht nicht für spätere Abonnenten.

> Nichts zu sehen? Prüfen Sie Adresse, Port und Schreibweise des Topics. Ohne Retain erhalten neue Abonnenten keine früheren Nachrichten. Erst abonnieren, dann erneut senden.

[.NET / Native C API](API.deDE.md)

## Was machen die Schaltflächen?

Zeigen Sie mit der Maus auf ein Symbol, um seine Funktion zu sehen.

Das Zahnrad öffnet die Einstellungen.

Im Nutzdateneditor speichert die Diskette die Eingabe und die Uhr lädt die zuletzt gesendeten Daten.

- **Themen suchen** · Nach Namen oder MQTT-Filtern suchen. + steht für eine Ebene, # für alle weiteren Ebenen. OR trennt Alternativen. `motor OR line/+/state OR vision/#`
- **Verlauf leeren** · Löscht den Verlauf. Beobachtungsliste und Retain-Werte bleiben erhalten.
- **Datenansicht** · Bis zu 8.192 Themen mit 1,024 Bytes Vorschau, in der Beobachtungsliste ab der nächsten Nachricht 4,096 Bytes.
  - Doppelklick im Verlauf zeigt bis zu 262,144 Bytes Rohdaten und JSON.
  - Alte Details verfallen bei vollem Puffer.
  - Pause hält nur die Anzeige an.
- **Vergrößern** · Momentaufnahme in einem skalierbaren Fenster öffnen · `Ctrl+F` → In Nutzdaten suchen · `F3` → Weiter · **Umbruch**

Neue Einträge erscheinen unter **Verkehr**, im Empfangsverlauf des Testclients und im MCP-Protokoll unten. Beim Hochscrollen bleibt die Leseposition erhalten. Am unteren Ende folgt die Liste wieder den neuen Einträgen.

<a id="watch-list"></a>

## Mehrere Werte beobachten

Auf dem unteren Tab **Beobachten** sehen Sie aktuelle Werte mehrerer Themen zusammen. Dazu brauchen Sie weder einen Testclient noch ein eigenes Abonnement.

1. Ziehen Sie `equipment/axis/0/speed` vom **Themen** auf die **Beobachten**. Alternativ wählen Sie per Rechtsklick **Zur Beobachtungsliste hinzufügen** oder markieren die Zeile und drücken `Insert`.
2. Senden Sie erst `12.5`, dann `13` an dasselbe Thema. Bei aktivierter Hervorhebung leuchtet die `13` unter **Letzter Wert** etwa zwei Sekunden lang auf. Senden Sie erneut `13`, leuchtet die Uhrzeit unter **Letzter Empfang** eine halbe Sekunde lang auf. Im Themenmonitor und in der Beobachtungsliste behält die ausgewählte Zeile ihre Farbe. Ein abgerundetes Feld kennzeichnet die Aktualisierung. In ausgewählten Zeilen wird nur der Rand hervorgehoben.

- Um ein Thema vor der ersten Nachricht hinzuzufügen, geben Sie den vollständigen Namen in die Suche ein und drücken bei leerer Trefferliste `Enter`. Bei ausschließlich teilweisen Treffern fügt `Enter` nichts hinzu.
- Suchen Sie nach `equipment/axis/+/speed` und klicken Sie auf **+ Treffer**. Nur aktuelle Treffer werden aufgenommen, jeder einmal. Für neue Achsen wiederholen Sie den Vorgang. Beim Leeren des Suchfelds bleibt die Liste erhalten.
- Ziehen Sie eine Zeile oder markieren Sie sie und drücken Sie `Alt+↑` oder `Alt+↓`. Mit **↗** öffnen Sie ein eigenes Fenster, in das Sie ebenfalls Themen ziehen können. Beim Schließen dockt es wieder an.
- Die Wertzelle zeigt eine Textzeile aus den ersten 256 Bytes. Ein Doppelklick zeigt die Nutzdaten zu diesem Zeitpunkt. Eine Pause im Monitor hält auch die Liste an. MQTT läuft weiter.
- Markieren Sie Zeilen mit `Strg` oder `Umschalt` und klicken Sie auf **Löschen** oder drücken Sie `Entf`. **Alle löschen** verlangt eine Bestätigung. Themen und Retain-Werte bleiben in beiden Fällen erhalten.

Liste und Reihenfolge werden pro Projekt gespeichert. Nach einem Neustart erscheinen gültige Retain-Werte sofort. Die übrigen Zeilen warten auf neue Nachrichten.

<a id="trend"></a>

## Verlauf und Diagnose eines Themas

**Beobachten** und **Verlauf** teilen sich einen Tab. Solange kein Signal hinzugefügt wurde, zeigt die Auswahl einer Zeile mit Zahl oder Wahrheitswert eine Vorschau. Mit ↗ öffnen Sie jeden Bereich separat.

Wählen Sie ein Thema oder ziehen Sie eine Zeile aus der Beobachtung auf **Verlauf**. Fügen Sie für `{"axis":{"x":25},"ready":true}` die Felder `axis.x` und `ready` einzeln hinzu. Für einzelne Zahlen oder Wahrheitswerte bleibt das Feld leer. Ab der nächsten Nachricht hat jedes Signal seine eigene Skala.

Fügen Sie die Signale hinzu und senden Sie die beiden Werte nacheinander. Die Position steigt und das Bereitschaftssignal fällt von 1 auf 0.

```json
{"axis":{"x":25},"ready":true}
```

```json
{"axis":{"x":60},"ready":false}
```

Klicken Sie zum Anhalten. Die Maus zeigt den Zeitabstand zum Klick. Mit Strg und Mausrad verschieben Sie die Zeitachse. Ändern Sie die Zeitspanne zum Zoomen und exportieren Sie den sichtbaren Bereich als CSV. Maximal 8 Signale mit je 8.192 Messwerten. Ausgelassene Anzeigewerte belegen keinen MQTT-Verlust.

Öffnen Sie unter **Diagnose** die Datei `topics.csv` des Launcher-Projekts. Prüfen Sie fehlende Meldungen, fehlende Abonnenten, mehrere Sender in 30 Sekunden und Abweichungen bei Format und Retain. Die Anzahl verbundener Abonnenten berücksichtigt `+` und `#`. Sie bestätigt keine Verarbeitung in der Anwendung. Geprüft werden neue vollständige Nachrichten bis 64 KiB, bei JSON nur der Typ des Wurzelelements.

Die Periode wird je Projekt gespeichert. Sie ändert den Sendetakt nicht. Wählen Sie eine Zeile und übernehmen Sie `100` ms. Nach mehr als 300 ms ohne neue Daten erscheint eine Warnung. Oberhalb der doppelten Sollfrequenz (mindestens 3 Meldungen) bleibt der Hinweis 3 Sekunden sichtbar. Für Ereignisse gilt `0`.

<a href="https://github.com/user-attachments/assets/d91f5d57-1b38-4445-af57-8942c73e7b66"><img src="https://github.com/user-attachments/assets/d91f5d57-1b38-4445-af57-8942c73e7b66" width="830" alt="Trend und Themendiagnose · test/axis/x"></a>

<a id="sessions"></a>

## Eine fehlende Antwort untersuchen

Wählen Sie ein Modul in **Topologie**. **Diagnose** zeigt das mittlere und längste Empfangsintervall. Jitter ist die Standardabweichung der Intervalle. Drei Neuverbindungen in einer Minute gelten als instabil. Inaktiv bedeutet, dass zuletzt kein Verkehr beobachtet wurde.

Wählen Sie unter **Clients** eine Zeile. Der Zeitstreifen zeigt Verbindungen, Ausfälle und Aboänderungen. Δt ist beim Trennen die Sitzungsdauer, beim Neuaufbau die Ausfallzeit. Die letzten 4.096 Ereignisse bleiben sichtbar.

**Vorgänge** ordnet MQTT-5-Antworten über Antworttopic und Korrelationsdaten zu. Senden Sie `{"id":"m7","command":"Move","position":100}` an `motion/x/cmd` und dieselbe `id` mit `motion/x/result` zurück. ≈ kennzeichnet vermutete Zwischenschritte. Bei Zeitablauf wurde keine rechtzeitige Antwort beobachtet. Prüfen Sie vor dem erneuten Senden die Maschine.

Laden Sie eigene Zuordnungen über **Diagnose → Topic-Schema**. Übernehmen Sie `CaptureId` in das Ergebnis. Trennen Sie Fortschrittstopics mit `|`.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description,ResultTopic,IdField,TimeoutMs,ProgressTopics
vision/trigger,motion,vision,JSON,CaptureId,"{""CaptureId"":42}",,1,false,Camera,vision/result,CaptureId,2000,vision/state
```

Intervall, Frist und Zuordnungen stehen je Projekt in `monitor.json`. Eine neue Sitzung beginnt mit leerem Verlauf. Bis zu 1.024 Vorgänge mit je 24 Schritten bleiben sichtbar. Retain-Befehle werden ignoriert. Vollständiges JSON wird bis 64 KiB geprüft.

<a id="retained-example"></a>

## Warum ein neuer Abonnent einen älteren Wert sieht

1. Senden Sie in einem separaten Testprojekt die erste Nachricht mit **Retain** an `test/fields`.

   `{"axis":{"x":12},"flags":[true,false]}`

2. Öffnen Sie unter **Themen → Erkunden** den Zweig `test` und wählen Sie `fields`. Aktivieren Sie in **Nutzdaten → Felder** den Vergleich mit **Vergleichen**. Bis zu 512 Felder erhalten einen Referenzwert. Andere Zweige bleiben geöffnet. Mit ← und → klappen Sie Zweige zu und auf. `#` zeigt alle Topics. Mit ↑ und ↓ wechseln Sie die Zeile, mit Page Up und Page Down die Seite.
3. Senden Sie die zweite Nachricht ohne Retain an dasselbe Topic. `/axis/x` wechselt von 12 auf 55. Beide Einträge unter `flags` entfallen.

   `{"axis":{"x":55}}`

4. Aktualisieren Sie **Retain** und abonnieren Sie das Topic mit einem neuen Client. Die letzte Nachricht enthält 55, der neue Client erhält den gespeicherten Wert 12.

Stoppen Sie zur Bereinigung den Broker. Wählen Sie in **Retain** nur `test/fields` und bestätigen Sie das Löschen. Topic und Beobachtungsliste bleiben erhalten.

<a id="topology"></a>

## Topologie · Nachrichtenverlauf

Verbinden Sie die Testclients Motion und HMI. Abonnieren Sie mit HMI `test/axis/+`. Senden Sie von Motion die Zahl `40` an `test/axis/x`.

Wählen Sie `Motion` in der Topologie, um nur die zugehörigen Verbindungen zu sehen. Zeigen Sie auf **Motion → HMI**, um Themen und Nachrichtenrate zu sehen. Ein Klick auf den Pfeil filtert die Themen nach Richtung. Ein weiterer zeigt wieder alle Verbindungen.

↑ zählt Veröffentlichungen pro Sekunde, ↓ die zu Abonnements passenden Nachrichten pro Sekunde. Dickere Linien bedeuten mehr Verkehr. Grau steht für Leerlauf, Rot für eine Störung und eine gestrichelte Linie für einen Sender ohne Verbindung. Prüfen Sie den Empfang beim Abonnenten.

Verschieben Sie eine Karte durch Ziehen. Zoomen Sie mit dem Mausrad am Zeiger und ziehen Sie mit gedrückter mittlerer Maustaste, um den Ausschnitt zu verschieben. **Einpassen** zeigt alle eingeblendeten Karten und behält ihre Anordnung bei.

Jedes Projekt speichert Positionen, Zoom und Bildmitte in `topology.json`. **Anordnen** setzt Anordnung und Ansicht zurück.

Öffnen Sie den ersten Tab **Topologie**. Wählen Sie rechts ein Thema, um unten im **Trace** nur dessen Nachrichten zu sehen. Wählen Sie eine Nachricht, um ihren Inhalt zu lesen. **Gleiche ID** verbindet Anfrage und Antwort. Blenden Sie **Details** aus oder öffnen Sie einen Bereich mit ↗ separat. Schließen Sie das Fenster zum Andocken.

Wählen Sie eine Zeile oder scrollen Sie nach oben. Die Ansicht bleibt stehen, die Erfassung läuft weiter. **Folgen** zeigt wieder die neueste passende Nachricht.

Wählen Sie eine Nachricht in Trace. Rohdaten zeigt die erfassten Daten, JSON rückt sie ein. Die Zahl 860 sieht in beiden Ansichten gleich aus. Details zeigt Sender, passende Abonnenten, QoS und Anfrage-ID. Kopieren übernimmt die aktuelle Ansicht. Binärdaten erscheinen als Hexadezimalwerte. Bei mehr als 16 KiB bleibt nur der Anfang erhalten. Unvollständige Daten werden nicht als JSON formatiert.

<a id="trace"></a>

### Aufzeichnung mit Auslöser und Offline-Wiedergabe

Aktivieren Sie **Auslöser**. Geben Sie in **Trace** `test/axis/x`, `>` und `80` ein. Stellen Sie davor und danach je 2 ein und klicken Sie auf **Trigger setzen**. Senden Sie 25, 60, 82, 76, 77. ◆ kennzeichnet 82. Auch andere Themen zählen. Alternativ starten und stoppen Sie die Aufnahme manuell.

<a href="https://github.com/user-attachments/assets/30bfb291-fb7e-4275-b426-24b3dd49f0f1"><img src="https://github.com/user-attachments/assets/30bfb291-fb7e-4275-b426-24b3dd49f0f1" width="830" alt="Aufzeichnung mit Auslöser und Offline-Wiedergabe · test/axis/x &gt; 80"></a>

#### Ausgewählte Themen abspielen

1. Stoppen Sie die Aufnahme oder öffnen Sie über **Importieren** eine `.rltrace`-Datei. Auch bei gestopptem Broker können Sie eine ganze Aufnahme oder einen Auszug öffnen. Der Import ersetzt die aktuelle Aufnahme. Sichern Sie sie bei Bedarf vorher mit **Alle speichern**.
2. Wählen Sie **Themen → Auswahl aufheben** und markieren Sie `motion/x/state` und `motion/x/position`. Mit `motion/x` wählen Sie auch alle Unterthemen. Die Zeile `= motion/x` steht nur für das gleichnamige Thema.
3. Wählen Sie **Anwenden → Abspielen**. Die Nachrichten beider Themen behalten ihre Reihenfolge und Zeitabstände. Sie können sie einzeln oder mit ¼- bis 4-facher Geschwindigkeit ansehen. Dabei werden keine MQTT-Nachrichten gesendet.

**Auswahl exportieren** speichert die nach Auswahl und Suche verbleibenden Nachrichten in einer eigenen Datei. **Alle speichern** sichert die gesamte Aufnahme. Für die vollständige Liste leeren Sie das Suchfeld und wählen **Themen → Alle auswählen → Anwenden**.

Bewahren Sie die Dateien geschützt auf, da sie Nutzdaten enthalten. Die Grenzen liegen bei 2.048 Nachrichten, insgesamt 8 MiB und 16.384 Bytes Nutzdaten je Nachricht. Prüfen Sie die Auslassungen und speichern Sie vor einer neuen Aufnahme oder einem Projektwechsel.

## Neuer Client

Über **In eigenem Fenster öffnen** (↗) können Sie mehrere Clients und den Datenverkehr gleichzeitig beobachten.

**Tab andocken** oder das × des Fensters holt die Ansicht mit Verbindung, Abonnements, Entwurf und Verlauf zurück.

Das × am Client-Tab trennt die Verbindung.

**Nutzdaten** (↗) · Wenn Sie alle fünf unteren Bereiche auskoppeln, füllt die Topic-Liste auch den unteren Bereich aus.

Die Nutzdaten folgen dem ausgewählten Topic.

Suchtext und Ansicht bleiben beim Andocken erhalten.

Zwei Tabs mit unterschiedlichen IDs verbinden. Im ersten `test/# OR line/+/state` abonnieren. Im zweiten `{"value":12.5}` an `test/value` senden und im ersten den Empfang prüfen. Der Editor erlaubt 65.536 Zeichen.

Gespeicherte Nutzdaten sind im Projekt gemeinsam verfügbar.

Tabs, Abos, Entwürfe und letzte Sendungen werden wiederhergestellt.

Beim Verbinden wird nichts automatisch gesendet.

× entfernt die Einstellungen des Tabs.

[![Gespeicherte Nutzdaten und zuletzt empfangene Nachrichten im Testclient von RealLink2 Broker](https://github.com/user-attachments/assets/ef49ead6-b0d0-47ab-8330-b4f1b348cd19)](https://github.com/user-attachments/assets/ef49ead6-b0d0-47ab-8330-b4f1b348cd19)

### Regelmäßig senden

**Senden** verschickt eine einzelne Nachricht. Lassen Sie im zweiten Tab `test/value` und `{"value":12.5}` stehen. Setzen Sie **Intervall** auf `1000` ms und klicken Sie auf **Wiederholen**. Die erste Nachricht wird sofort gesendet. Im ersten Tab sollte etwa jede Sekunde eine Nachricht eintreffen. **×n** zählt erfolgreiche Sendevorgänge.

Beim Tabwechsel läuft der Test weiter. Klicken Sie vor dem Bearbeiten auf **Stoppen**. Jeder Tab speichert sein Intervall (1–86.400.000 ms). Bei langsamer Übertragung können einzelne Takte ausfallen. Trennen der Verbindung, Schließen des Tabs oder Stoppen des Brokers beendet den Test. Beim erneuten Verbinden startet er nicht automatisch.

### JPEG · PNG

Ein Doppelklick im Verlauf zeigt JPEG oder PNG an.

Bevorzugen Sie Binärdaten.

Bei JSON geben Sie `image` am Anfang mit Base64-Daten an.

Die Vorschau kürzt diese Daten.

Senden Sie kleine Vorschaubilder mit niedriger Rate.

Unter Last können ältere Anzeigeaktualisierungen entfallen.

MQTT läuft weiter.

```json
{"frameId":123,"image":{"format":"jpeg","data":"..."}}
```

`image.format` = `jpeg` / `png` · `image.data` = Base64

- JPEG / PNG / JSON ≤ 2,097,152 Bytes · `"image"` [0…511] · ≤ 8192 × 8192 · ≤ 16,777,216 px
- `QoS 0` · `Retain = false` · `equipment/eq01/vision/preview`

```csharp
byte[] jpeg = await File.ReadAllBytesAsync("preview.jpg");
await client.PublishAsync("equipment/eq01/vision/preview", jpeg);
```

## Einstellungen

Unter **Allgemein** legen Sie Sprache, Design, Hervorhebung und Verlaufslimit fest.

Wählen Sie unter **Netzwerk** einen Adapter oder geben Sie die IP-Adresse ein.

Legen Sie dort auch Port und Namen des gemeinsamen Speichers fest.

**Protokolle** regelt die Aufzeichnung und Aufbewahrungsdauer.

Unter **Änderungen des Topic-Werts** können Sie die Hervorhebung, zweimaliges Blinken oder keine Farbänderung wählen.

Die Empfangszeit bleibt auch in der ausgewählten Zeile erkennbar.

Die Markierung endet zwei Sekunden nach der letzten Änderung.

Identische Werte aktualisieren nur die Uhrzeit.

**Einstellungen → Allgemein → Sprache → Speichern**

Die Oberfläche ist auf Englisch, Koreanisch, vereinfachtem Chinesisch, Japanisch, Deutsch, Vietnamesisch und Spanisch verfügbar.

Bindeadresse, Port und Name des gemeinsamen Speichers gelten ab dem nächsten Brokerstart.

Andere Einstellungen gelten sofort.

Alle Projekte teilen `db/server-settings.json`.

Standardmäßig werden 10.000 Einträge je Liste angezeigt.

- **Einträge je Liste** · Der Monitor und jeder Testclient behalten die letzten 1 bis 100.000 Nachrichten. Beim Senken des Limits werden ältere Einträge gelöscht.
- **MQTT-Verkehr in Dateien protokollieren** · Erfasst ein- und ausgehende Pakete mit allen Nutzdaten, auch bei pausierter Anzeige.
  - Bei 64 MB beginnt eine neue Datei.
  - Speicherplatz prüfen und sensible Daten schützen.

Protokollierung ist standardmäßig aus.

IN, OUT und SESSION werden in UTC unter `db/<Projektname>/logs/` gespeichert.

Binärdaten und Daten über 1,048,576 Bytes nutzen `PayloadBase64`, sonst `PayloadText`.

Abgelaufene Protokolle werden beim Start der Aufzeichnung und stündlich gelöscht.

Die Aufbewahrung ist einstellbar (Standard 90 Tage).

Langsame Laufwerke können den Verkehr verzögern.

<a id="shared-memory"></a>

Wählen Sie in den **Einstellungen** Netzwerkadapter, Bindeadresse, TCP-Port und Namen des gemeinsamen Speichers.

Windows startet beide Verbindungen zusammen.

Der Standardname lautet `reallink2`.

Die Statusleiste zeigt die aktuelle TCP-Adresse, den Port und den Namen des gemeinsamen Speichers.

Im Ruhezustand sehen Sie die Einstellungen für den nächsten Start.

Beim Neustart versucht der Broker kurzzeitig erneut, den gespeicherten Port zu öffnen.

Ein weiterer Broker öffnet sich nach einem Hinweis.

Verwenden Sie ein eigenes Projekt, einen freien TCP-Endpunkt und einen eindeutigen Speichernamen.

Prüfen Sie bei `10013` oder `10048` den Infobereich, belegte Ports und Windows-Portreservierungen.

Passen Sie bei Änderungen die Clients an.

Gemeinsamer Speicher setzt denselben Windows-PC, dasselbe Konto und dieselbe Sitzung voraus.

Setzen Sie `IsUseSharedMemory = true` und verwenden Sie für `SharedMemoryName` den Namen des Brokers.

Bei Fehlern erfolgt kein automatischer Wechsel zu TCP.

Nutzen Sie TCP zwischen PCs oder Sitzungen.

Die Titelleiste zeigt den vollständigen Projektpfad.

Die Statusleiste des Brokers zeigt TCP und den Namen des gemeinsamen Speichers.

QoS enthält Stufe und Zustellart.

Die Clientanzahl unten rechts öffnet und schließt die Liste.

Die Anzeige nutzt Ortszeit, die Dateien UTC.

<details>
<summary>Weitere Einzelheiten</summary>

In RealLink2 Broker und Launcher wählen oder erstellen Sie links oben ein Projekt.

Das Zahnrad rechts oben öffnet die Einstellungen.

Wechseln Sie das Design dort oder unten zwischen Version und Betriebsstatus.

Jede App speichert ihre Auswahl separat.

Der Modusname rechts vom Schalter ist anklickbar.

Die Oberfläche zeigt Ortszeit an.

Zeitstempel in Rohdaten bleiben unverändert.

Zeigen Sie auf die Versionsnummer, um CPU-Modell, physische Kerne, logische Prozessoren, Nenntakt sowie Gesamt- und freien Speicher für RAM und Projektlaufwerk anzuzeigen.

Linksklick auf das Infobereichssymbol öffnet das Fenster.

Rechtsklick zeigt Status, Einstellungen, Projektordner und Beenden mit Rückfrage.

Der Bestätigungsdialog verwendet das aktuelle Design.

Esc bricht ab.

Beim Beenden werden der Broker gestoppt und alle Clients getrennt.

Die Statusleiste zählt eingehende Nachrichten und Nutzdaten pro Sekunde für alle Topics, auch bei Pause oder Filterung. Header und weitergeleitete Kopien sind ausgeschlossen.

</details>

## SQLite · Projekt

Der Ordner `db/` neben der EXE benötigt Schreibrechte.

Bei gestopptem Broker Projekte wechseln, neu anlegen oder kopieren.

`db/<Projektname>/project.db` speichert Themen, Beobachtungsliste und gültige Retain-Werte.

Das zuletzt erfolgreich gestartete Projekt ist vorausgewählt.

`--project demo --start` überschreibt die Auswahl.

Normale Vorschauen bleiben im RAM.

Beim Absturz können Beobachtungen seit dem letzten 250-ms-Intervall fehlen.

Das zuletzt erfolgreich gestartete SQLite-Projekt wird wieder geöffnet. Gleichzeitig eintreffende Retain-Änderungen und Löschungen werden für bis zu 64 Themen zusammengefasst, einzelne sofort bestätigt.

## MCP · KI-Werkzeug auf diesem PC verbinden

[MCP — Anlagenzustand mit KI prüfen](MCP.deDE.md)

`http://127.0.0.1:18772/mcp`

Unter **Einstellungen → MCP** im aktuellen Projekt aktivieren, Token ausstellen, einmal kopieren und speichern. Im Streamable-HTTP-Client den Header `Authorization: Bearer <token>` setzen. Jede App hat ein eigenes Token für 30 Tage. Bei Rechteänderungen ein neues ausstellen. Widerruf speichern. Ergebnisse können an den KI-Dienst gehen. Die abtrennbare MCP-Registerkarte zeigt die letzten 250 Zugriffe.

Mit `equipment/eq01/` sehen Sie `equipment/eq01/motion/X`. `equipment/eq02/motion/X` bleibt ausgeblendet. Lassen Sie das Feld für alle Themen leer. Schließen Sie das Präfix mit `/` ab und lassen Sie `+` und `#` weg. **Nutzdaten in Auszügen anzeigen** gibt bei Nachrichten bis 4.096 Byte Zahlen, Wahrheitswerte und einzelne JSON-Felder wie `frame` und `value` frei. Das Beobachten ändert den Wert des Themas nicht.

„Hat Vision Bild F01 gesendet?“ Prüfen Sie `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` und `broker_retained`. Ein Themenpräfix verbirgt die globale Clientliste und Summen. Für `frame` JSON-Felder freigeben. Watch erfordert lokale Zustimmung. Einzelne JSON-Tests nur im isolierten Projekt mit Präfix `test-`, Loopback und Freigabe unter `test/` bestätigen. Bei unklarem Ergebnis nicht automatisch wiederholen.

`broker_traffic · {"search":"test/#","limit":10}`
