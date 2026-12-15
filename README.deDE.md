# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 ist eine Plattform für Kommunikation und Modulverwaltung in Anlagen zur Halbleiter- und Displayfertigung.** Entwickeln Sie die Steuerung von Motoren und Aktoren, die Bedienoberfläche (HMI), die Bildprüfung und die Lasersteuerung als eigene Programme. Module in .NET, C und C++ tauschen auch auf unterschiedlichen Plattformen Daten über MQTT 5 aus.

Eine Anlage markiert jedes Display mit einer Kennung. Auf einem Bildschirm sieht das Bedienpersonal die Position, die Bearbeitungszeit, das Prüfergebnis und die Stückzahl.

[![RealLink2 · MQTT](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)

[Broker](BROKER.deDE.md) · [Launcher](LAUNCHER.deDE.md) · [Demos](DEMOS.deDE.md) · [Änderungsverlauf](HISTORY.deDE.md) · [Drittlizenzen](THIRDPARTY-LICENSE.deDE.md) · [Ein .NET-Modul erstellen](DEMOS.deDE.md#module-template) · [.NET / Native C API](API.deDE.md)

[Entwicklerhandbuch](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.deDE.docx) · [Produktpräsentation auf Englisch](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Produktpräsentation auf Koreanisch](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Vorteile

- **Bereitstellung und Betrieb je Projekt.** Importieren Sie die veröffentlichten Modulordner in den Launcher, legen Sie die Startreihenfolge fest und prüfen Sie die Verbindungen. Das gemeinsame Protokoll zeigt Warnungen und Fehler aller Module in zeitlicher Reihenfolge.
- **Externe Systeme anbinden.** Das [SECS/GEM-Gateway](GATEWAY_SECSGEM.deDE.md) verbindet die Anlage mit dem Fabrikhost. SPS-Gateways ordnen Geräteadressen den MQTT-Topics zu.
- Mehrere Clients gleichzeitig erreichen und Abonnements im Betrieb gesammelt ändern.
- Asynchrone Anfragen oder synchrones Warten mit Zeitlimit. **Sampled** — Aktuelle Messwerte lokal lesen und schreiben. MQTT läuft im Hintergrund.
- QoS 0 / 1 / 2 · Retain · TCP_NODELAY

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.deDE.md) · [Siemens S7](GATEWAY_S7.deDE.md) · [Omron FINS/TCP](GATEWAY_FINS.deDE.md)

[MQTT](#mqtt) · [Schnellstart](#start) · [MQTT-Nachrichtenfluss](#flow) · [Sampled](API.deDE.md#sampled-loop) · [Plattformbeispiele](#examples)

## Fünf Module für die Displaybeschriftung

Die Achssteuerung positioniert das Display. Die Lasersteuerung bringt die Kennung auf. Die Bildprüfung kontrolliert mit einer Kamera, ob die Kennung lesbar ist. Ein Gateway liest die Stückzahl aus der SPS. Alle vier Module senden ihre Daten an den Broker. Die Bedienoberfläche abonniert die benötigten Topics.

```mermaid
flowchart LR
    M["Achssteuerung"] -->|Position| B["RealLink2 Broker"]
    L["Lasersteuerung"] -->|Auftragsergebnis| B
    V["Bildprüfung"] -->|Prüfergebnis| B
    PLC["PLC"] -->|D101| G["Gateway"]
    G -->|Stückzahl| B
    B -->|Abonnierte Werte| UI["Bedienoberfläche · HMI"]
```

Alle folgenden Topics beginnen mit `equipment/eq01/`.

| Modul | Topic | Beispiel |
| --- | --- | --- |
| Achssteuerung | `motion/X/position` | Sendet die aktuelle X-Position in mm. |
| Lasersteuerung | `laser/process/result` | Meldet für Auftrag `L01` eine Bearbeitungszeit von 125 ms. |
| Bildprüfung | `vision/inspection/result` | Meldet für Bild `F01` das Ergebnis `PASS` und null Fehler. |
| [MELSEC](GATEWAY_MELSEC.deDE.md) · Gateway | `state/count` | Liest die Stückzahl 112 aus dem SPS-Register `D101` und sendet sie. |
| Bedienoberfläche (HMI) | `motion/+/position` | Zeigt mit einem Abonnement die Positionen der X- und Y-Achse an. |

Ein zweites Bedienpanel kann dieselben Topics abonnieren. Der Code für Achssteuerung und Bildprüfung bleibt unverändert. Damit der Fabrikhost dieselbe Stückzahl abfragen kann, ordnen Sie `state/count` im [SECS/GEM-Gateway](GATEWAY_SECSGEM.deDE.md) der `SVID 102` zu.

Zeitkritische Achsbewegungen und Verriegelungen gehören in die lokale Steuerung. Prüfen Sie das Alter der letzten Position, bevor Sie den gespeicherten Wert verwenden.

## Ein Prüfergebnis senden

Die Kamera an Station A hat ein Teil geprüft. Auf dem Bildschirm soll zu sehen sein, dass es die Prüfung bestanden hat.

Das **Topic** ist der gemeinsame Name. Beide Apps verwenden `demo/result`.

Die **Nutzdaten** sind der Inhalt. JSON gibt den Werten Namen. `station` nennt den Prüfplatz. `ok` ist bei Erfolg `true`, bei einem Fehler `false`.

```json
{"station":"A","ok":true}
```

1. Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.
2. Öffnen Sie einen Testclient und verbinden Sie ihn. Abonnieren Sie `demo/result`. So weiß der Broker, welche Nachrichten Sie empfangen möchten.
3. Verbinden Sie einen zweiten Client mit einer anderen ID. Wählen Sie JSON und senden Sie den Inhalt oben an `demo/result`. Lassen Sie Retain ausgeschaltet.
4. Im ersten Client erscheinen `A` und `true`.
5. Ziehen Sie im Broker die Zeile `demo/result` auf die [Beobachten](BROKER.deDE.md#watch-list). Setzen Sie `ok` auf `false` und senden Sie erneut. Der Wert wird auch während der Suche nach anderen Themen aktualisiert.

### Aus der eigenen App senden

Nach dem Verbinden kann eines dieser Beispiele den zweiten Client ersetzen.

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[Ohne Code ausprobieren](BROKER.deDE.md) · [.NET / Native C API](API.deDE.md) · [JSON mit C und C++ testen](DEMOS.deDE.md#native-json)

## MQTT

Jeder Client verbindet sich mit einem Broker.

Dieser verteilt Nachrichten nach Thema.

Der Sender braucht keine Empfängeradressen.

Abonniert das HMI `equipment/axis/+/speed` und der Logger `equipment/axis/#`, erhalten beide die JSON-Zahl `12.5` für `equipment/axis/0/speed`.

Format und Einheit wie mm/s vorher vereinbaren.

QoS gilt je Verbindung.

0 bedeutet höchstens einmal, 1 mindestens einmal mit möglichen Duplikaten, 2 genau einmal.

Die Ausführung eines Auftrags per Antwort bestätigen lassen.

Retain hält die letzte gespeicherte Nachricht pro Thema für neue Abonnenten vor.

Für Zustände verwenden, bei einmaligen Befehlen ausschalten.

[MQTT](https://mqtt.org/) · [MQTT 5.0](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)

<a id="start"></a>

## Welche Funktionen benötigen Sie?

Wählen Sie eine Konfiguration nach den benötigten Funktionen. Alle Clients können publizieren, abonnieren, Anfragen beantworten und protokollieren. Dies gilt für Programme mit und ohne Fenster.

| Funktionen | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT und Protokollierung | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + Start, Stopp und Reset | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · zusätzlich lokale Messwerte | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Zum direkten Verbinden rufen Sie `ConnectAsync` auf. Soll die EXE Start-, Stopp- und Reset-Befehle verarbeiten, verwenden Sie `ModuleHost.RunAsync`.

**Client-Beispiele** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## Einstieg mit der Beispiellösung

Öffnen Sie `reallink2.sln` mit dem .NET 9 SDK in Visual Studio 2022 ab Version 17.12. Die .NET-Beispiele in `reallink2.sln` beziehen `SpiralLab.RealLink2` von NuGet.org. Öffnen Sie für ein Gateway die passende `.csproj` separat im [Ordner gateway](https://github.com/labspiral/reallink2/tree/main/gateway). `SpiralLab.RealLink2.Gateway` installiert auch das Clientpaket. `Directory.Packages.props` · `1.*`

[MCP — Anlagenzustand mit KI prüfen](MCP.deDE.md)

[Module als EXE oder .NET-DLL](LAUNCHER.deDE.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

RealLink2 Broker und Launcher werden ausschließlich über ein gemeinsames Installationsprogramm für Windows x64 auf [GitHub Releases](https://github.com/labspiral/reallink2/releases) erhältlich sein.

Server und Launcher sind vorausgewählt.

Deaktivieren Sie bei Bedarf eine Komponente.

Installieren Sie zuerst die .NET 10 Desktop Runtime und ASP.NET Core 10 Runtime (x64).

Nutzen Sie für die anonymen, unverschlüsselten TCP-Verbindungen ein isoliertes Testnetz.

## Lizenz

`SpiralLab.RealLink2` und `SpiralLab.RealLink2.Gateway` sind auch für die gewerbliche Nutzung kostenlos. Sie dürfen die unveränderten DLLs mit einer fertigen Anwendung kostenlos weitergeben. Änderungen und der separate Weiterverkauf der SDKs sind untersagt. (NuGet · `SDK-LICENSE.txt`)

- Für die gewerbliche Nutzung des RealLink2-Brokers ist der Kauf einer Lizenz erforderlich.
- Mit einem gültigen Lizenzschlüssel für SpiralLab.Sirius3 nutzen Sie den RealLink2-Broker kostenlos. Ein zusätzlicher Kauf ist nicht erforderlich.
- E-Mail · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Ohne Lizenzschlüssel läuft der Broker 30 Minuten im Testmodus.

[Vollständige Lizenzvereinbarung für den Broker](LICENSE.deDE.md)

## Schnellstart

Einen MQTT-5-Testbroker auf `127.0.0.1:1883` starten.

In einer .NET-8+-Konsole das NuGet-Paket oder Projekt `SpiralLab.RealLink2` referenzieren und den Code in `Program.cs` einfügen.

Ein Thema ohne gespeicherte Nachricht und eindeutige Client-IDs verwenden.

[RealLink2 Broker](BROKER.deDE.md) · NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`

Dieses Beispiel verbindet sich direkt mit `RealLinkMqttConfig`. Die Konfiguration für `RealLinkFactory.Create(config)` legt die Funktionen fest.

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        var config = new RealLinkMqttConfig { ClientId = "axis-hmi", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        const string topic = "equipment/axis/0/speed";
        var received = new TaskCompletionSource<TopicValue>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic && client.TryRead(topic, out var value))
                received.TrySetResult(value);
            return Task.CompletedTask;
        };

        await client.ConnectAsync();
        await client.SubscribeAsync(new[] { "equipment/axis/+/speed", "equipment/vision/#" });
        await client.PublishAsync(topic, 12.5);
        var sample = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine($"{sample.ReceivedAt:u}  {sample.ReadJson<double>()}");
    }
}
```

Nach `PublishAsync` steht der Empfang möglicherweise noch aus. `TryRead` liest den lokalen Cache und liefert ohne Wert `false`. Auch ein Treffer kann veraltet sein (Dirty Read). `ReceivedAt` prüfen oder ein Höchstalter setzen.

[Viele Themen verwalten](API.deDE.md#topics) · [.NET / Native C API](API.deDE.md) · [Nutzdatengröße](API.deDE.md#payload-size) · [Sampled](API.deDE.md#sampled-loop)

<a id="flow"></a>

## MQTT-Nachrichtenfluss

### Abonnieren · Senden · Letzten Wert lesen

```mermaid
sequenceDiagram
    participant A as Sender
    participant M as MQTT-Broker
    participant B as Empfänger
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: Cache aktualisieren und OnMessageReceivedAsync aufrufen
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### Anfrage und Antwort

```mermaid
sequenceDiagram
    participant A as Anfragender Client
    participant M as MQTT-Broker
    participant B as Antwortender Client
    B->>M: Anfragethema abonnieren
    A->>M: Bei Bedarf Antwortthema abonnieren
    A->>M: RequestAsync / Request
    M->>B: Anfrage, Antwortthema und Korrelationsdaten
    B->>M: ReplyAsync / Reply
    M-->>A: Antwort mit passenden Korrelationsdaten
```

[RequestAsync / ReplyAsync](API.deDE.md#request-example)

## Unterstützte Laufzeiten

| Komponente | Unterstützte Laufzeiten |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder | Windows Win32 / Win64x · DLL |
| [C](demos/CApp/main.c) · [Python](demos/PythonApp/main.py) · [Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 · `RealLinkClient` |
| Web | HTTP → ASP.NET Core → MQTT |

[.NET-Version für die Beispiele wählen](DEMOS.deDE.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

<a id="examples"></a>

## Plattformbeispiele

- [C# · Konsole (.NET 8+)](DEMOS.deDE.md#platform-console) · [VB.NET · Konsole (.NET 8+)](DEMOS.deDE.md#platform-vb) · [WinForms · C#](DEMOS.deDE.md#platform-winforms)
- [WPF · C#](DEMOS.deDE.md#platform-wpf) · [Windows-Dienst · .NET Worker](DEMOS.deDE.md#platform-service) · [MSVC C++ · Konsole](DEMOS.deDE.md#platform-cpp)
- [MFC · C++](DEMOS.deDE.md#platform-mfc) · [C++Builder · VCL](DEMOS.deDE.md#platform-builder) · [C17 · Windows](DEMOS.deDE.md#platform-c)
- [Python 3 · ctypes](DEMOS.deDE.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.deDE.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.deDE.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). Alle Rechte vorbehalten.
