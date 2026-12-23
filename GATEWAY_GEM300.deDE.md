# GEM300-Gateway

[English](GATEWAY_GEM300.md) · [한국어](GATEWAY_GEM300.koKR.md) · [简体中文](GATEWAY_GEM300.zhCN.md) · [日本語](GATEWAY_GEM300.jaJP.md) · **Deutsch** · [Tiếng Việt](GATEWAY_GEM300.viVN.md) · [Español](GATEWAY_GEM300.esES.md)

[Gateway](GATEWAY.deDE.md) · [Launcher](LAUNCHER.deDE.md#gateway-settings) · [MCP](MCP.deDE.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## Drei Wafer prüfen und zurücklegen

Erstellen Sie die folgende Lösung mit SDK 1.1.4 und starten Sie einen eigenen lokalen Broker. Wählen Sie in Launcher den Projektstamm und `gem300_equipment`. Suchen und registrieren Sie die Module in dieser Reihenfolge.

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

Wählen Sie für den Antrieb entweder C# oder C++. Das Beispiel enthält bereits ein Gateway auf dem lokalen Port 5502. Fügen Sie kein zweites hinzu. Folgen Sie den HMI-Tasten und warten Sie vor Start auf Ready.

Die eigenständige Demo bietet den gleichen HSMS-Monitor und lesenden MCP-Zugriff, wenn neben der Anwendung und der Gateway-DLL nur das Dateipaar `gem300.json` und `gem300.csv` liegt. Kopieren Sie auch den Ordner `runtimes`.

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare prüft Träger-ID und Belegungsplan, erstellt den Prozessauftrag PJ01 für das Rezept INSPECT und ordnet ihn dem Steuerauftrag CJ01 zu. Accepted bestätigt den Eingang. Erst die Anlage bestätigt den Abschluss.

Setzen Sie vor dem Test `TraceMessages` in der `gem300.json` des Demo-Gateways auf `true`. Starten Sie das Modul neu. Prüfen Sie im HSMS-Verlauf des Launchers die Anfragen zu Prepare und Start.

```text
Host             GEM300                   RealLink2
  ├─ S3F17 ──────► FOUP01 + SlotMap  ◄──── gem300/port
  ├─ S16F11 ─────► PJ01 · INSPECT
  ├─ S14F9 ──────► CJ01 · PJ01
  ├─ S16F27 ─────► START ─────────────────► gem300/command
  ◄─ S16F28 ─────┤                  ◄──── gem300/result · Processing
  │              │                  ◄──── gem300/material · Chamber → Carrier
  │              │                  ◄──── gem300/result · Completed
  ├─ S14F1 ──────► PJ01
  ◄─ S14F2 ──────┤ Completed
```

Testen Sie Pause und Resume. Drücken Sie für eine Störung Alarm und danach Clear. Prüfen Sie Träger und Waferpositionen vor Remote und Abort. Unterbrochene Befehle werden nicht erneut gesendet.

## Integriertes Gateway einrichten

Fügen Sie GEM300 unter Gateways hinzu. Stellen Sie passives HSMS, Rezepte und Antwortzeit ein. Öffnen Sie am laufenden Modul HSMS → Aufträge.

Suchen Sie nach `PJ01`, um Slots, Wafer in der Kammer und zurückgelegte Wafer zusammen zu sehen. Der Status von Gerät und Port bleibt sichtbar. **Anzeige anhalten** hält nur die Anzeige an. Prüfen Sie vor dem Anlegen eines Steuerauftrags, ob der aktuelle Portbericht zum geprüften Träger und zur Slotbelegung passt.

Jede Instanz verwendet die folgenden Dateien. Fernaufträge sind anfangs gesperrt. Aktivieren Sie sie nur in einem isolierten, vertrauenswürdigen Netz mit Verriegelungsprüfung an der Anlage. Starten Sie das Gateway nach Änderungen neu.

Im Beispiel lauscht das Gateway auf Port 5502. Die folgende Konfiguration des integrierten Gateways nutzt Port 5002. Behalten Sie für das Beispiel dessen eigene Einstellungen bei.

[gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

```text
projects/RealLink1/gateways/Gem300/
    gem300.json
    gem300.csv
    gem300-state.json
```

```json
{
  "ClientId": "Gem300", "Broker": "127.0.0.1", "BrokerPort": 1883,
  "GemBind": "127.0.0.1", "GemPort": 5002, "DeviceId": 0,
  "AllowRemote": false, "Recipes": "INSPECT",
  "MaxAge": "00:00:10", "CommandTimeout": "00:00:10"
}
```

Trennen Sie Rezept-IDs durch Kommas. MaxAge begrenzt das Alter der Anlagen- und Portdaten. CommandTimeout gilt für die Rückmeldung der Anlage, unabhängig von der Prozessdauer.

Verwenden Sie sechs getrennte JSON-Topics ohne Retain. Das Gateway empfängt die ersten vier und sendet die letzten beiden. Geben Sie commandId und processJobId unverändert zurück. Jeder Wafer kehrt von Chamber nach Carrier zurück, bevor der nächste bewegt wird.

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (Port), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

Fragen Sie „Welches GEM300-Modul benötigt eine Wiederherstellung?“ `launcher_gem300` zeigt mit `ids` und `limit` Status und Anzahl der Aufträge für zugelassene Module. Träger-IDs, Rezepte und einzelne Aufträge erfordern Leserechte für Inhalte. Befehle sind ausgeschlossen.

Lesen Sie mit S14F1 `CurrentProcessJob` und `CompletedCount` am ControlJob sowie `ChamberSlot` und `ReturnedSlots` am ProcessJob. Stop und Abort setzen die Kammerposition erst nach Bestätigung des passenden Carriers und `allReturned=true` zurück.

## Geprüfter Umfang

Ein Träger an Port 1 oder 2, maximal 25 Plätze (1 belegt, 0 leer). Manueller Start. Senden Sie Start nach jedem abgeschlossenen Prozessauftrag erneut. Die Anlage meldet die Übergabe. Elektrische E84-Signale sind ausgenommen.

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

Zeitüberschreitung, Verbindungsabbruch oder Alarm während eines Auftrags führen zu Recovery. Nach einem Neustart warten die gespeicherten Aufträge auf neue Sensordaten. Abort erfordert die bestätigte Rückkehr aller Wafer. Projektkopien enthalten keine laufenden Aufträge. `Stopped / Aborted → allReturned: true`

Öffentliche Quellen und simulierter Host. Vollständige SEMI-Konformität, reale Handhabung und Abnahme am Kundenhost sind ungeprüft. [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
