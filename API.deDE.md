# RealLink2 · .NET / Native C API

[English](API.md) · [한국어](API.koKR.md) · [简体中文](API.zhCN.md) · [日本語](API.jaJP.md) · [Tiếng Việt](API.viVN.md) · [Español](API.esES.md)

[README](README.deDE.md) · [Broker](BROKER.deDE.md) · [Launcher](LAUNCHER.deDE.md) · [Demos](DEMOS.deDE.md)

<a id="motion-topics"></a>

## Die X-Achse bewegen und den Verlauf verfolgen

Verfolgen Sie den Fortschritt über getrennte Themen. Für einen einzelnen Statuswert genügt eine [kurze Abfrage](#request-example).

Starten Sie den Broker und den Simulator `CSharpServiceApp`. Wählen Sie in `WinFormsApp`, `WpfApp` oder `VbApp` **Connect → Subscribe**. Lassen Sie die Zielposition auf `100` und klicken Sie auf **Publish**. **Read** zeigt die zuletzt empfangenen Werte an. **Auto read** aktualisiert die Anzeige alle 100 ms. [Bewegungsdemo ausprobieren](DEMOS.deDE.md#motion-demo)

```text
HMI                        MQTT Broker                  CSharpServiceApp
 |---- motion/x/cmd ---------->|---- Move (id=abc, 100) ---->|
 |<--- motion/x/state ---------|<--- "Moving" ---------------|
 |<--- motion/x/position ------|<--- 25 ---------------------|
 |<--- motion/x/position ------|<--- 60 ---------------------|
 |<--- motion/x/position ------|<--- 100 --------------------|
 |<--- motion/x/state ---------|<--- "Ready" ----------------|
 |<--- motion/x/result --------|<--- Completed (id=abc) -----|
```

### ConnectAsync → SubscribeAsync → PublishAsync → TryRead

Verwenden Sie bis zum Schließen des Fensters denselben `IMqtt`-Client. Verbinden und abonnieren Sie einmal. Jeder Klick sendet einen neuen Befehl.

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

Das Paket `SpiralLab.RealLink2` enthält MQTTnet. Die Clientanwendung benötigt keine separate `MQTTnet.dll`.

Wählen Sie mit `QualityOfServiceLevels` die Zustellstufe. `AtMostOnce` (0) verzichtet auf Bestätigungen, `AtLeastOnce` (1) erlaubt doppelte Zustellungen und `ExactlyOnce` (2) stellt die Nachricht auf jeder MQTT-Verbindung genau einmal zu.

**Connect → Subscribe**

Abonnieren Sie zuerst die drei Themen für Zustand, Position und Ergebnis. Jede Bewegung erhält eine neue `id`. Deaktivieren Sie Retain für Befehle, damit neue Abonnenten keine alten Befehle erhalten.

Registrieren Sie beide Ereignisse vor `ConnectAsync`, um den Auf- und Abbau der Verbindung zu protokollieren. Lesen Sie Thema und Nutzdaten aus `RealLinkMessageReceivedEventArgs.ApplicationMessage`.

```csharp
var config = new RealLinkMqttConfig { ClientId = "motion-hmi", IsAutoReconnect = true };
IMqtt client = RealLinkFactory.Create(config);
client.OnConnectedAsync += (RealLinkConnectedEventArgs e) => client.LogAsync(e.ClientId);
client.OnDisconnectedAsync += (RealLinkDisconnectedEventArgs e) => client.LogAsync(e.Reason);
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });
```

**Publish**

```csharp
string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
// Nur das vorige Ergebnis aus dem lokalen Cache entfernen.
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Bei QoS 1 bestätigt der Broker den Empfang des Befehls. Im Cache kann noch ein älteres Ergebnis stehen. Vergleichen Sie daher die ID mit der des neuen Befehls.

**Read**

Lesen Sie den letzten lokal gespeicherten Wert per Klick oder über den Timer der Oberfläche.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

Zwischen zwei Aufrufen von `TryRead` können Zwischenpositionen fehlen. Mit `OnMessageReceivedAsync` verarbeiten Sie jede eingehende Nachricht. In C und C++ nutzen Sie für JSON den Empfangs-Callback und für den letzten Zahlenwert `rl2_mqtt_try_read`.

### Die Felder `id` und `status` prüfen

```json
{"id":"abc","status":"Completed","position":100}
```

Im Diagramm ist die ID als `abc` abgekürzt. **Matched** bedeutet, dass die ID zum letzten Befehl passt. Prüfen Sie zusätzlich, ob `status` den Wert `Completed` hat. Erst dann ist die Bewegung abgeschlossen.

```csharp
if (client.TryRead("motion/x/result", out TopicValue result))
{
    var data = result.ReadJson<JObject>();
    if ((string)data["id"] == id && (string)data["status"] == "Completed")
        Console.WriteLine(data["position"]);
}
```

**Disconnect**

```csharp
await client.DisconnectAsync();
client.Dispose();
```

[IMqtt.TryRead](#try-read) · [Native C · JSON](#native-json)

## Ein Prüfergebnis senden

Die Kamera an Station A hat ein Teil geprüft. Auf dem Bildschirm soll zu sehen sein, dass es die Prüfung bestanden hat.

Das **Topic** ist der gemeinsame Name. Beide Apps verwenden `demo/result`.

Die **Nutzdaten** sind der Inhalt. JSON gibt den Werten Namen. `station` nennt den Prüfplatz. `ok` ist bei Erfolg `true`, bei einem Fehler `false`.

```json
{"station":"A","ok":true}
```

### Ohne Code ausprobieren

1. Starten Sie den RealLink2-Broker. Er leitet Nachrichten zwischen den Apps weiter.
2. Öffnen Sie einen Testclient und verbinden Sie ihn. Abonnieren Sie `demo/result`. So weiß der Broker, welche Nachrichten Sie empfangen möchten.
3. Verbinden Sie einen zweiten Client mit einer anderen ID. Wählen Sie JSON und senden Sie den Inhalt oben an `demo/result`. Lassen Sie Retain ausgeschaltet.
4. Im ersten Client erscheinen `A` und `true`. Ändern Sie `true` in `false` und senden Sie erneut. Prüfen Sie das Ergebnis.

> Nichts zu sehen? Prüfen Sie Adresse, Port und Schreibweise des Topics. Ohne Retain erhalten neue Abonnenten keine früheren Nachrichten. Erst abonnieren, dann erneut senden.

## Welche Funktionen benötigen Sie?

Wählen Sie eine Konfiguration nach den benötigten Funktionen. Alle Clients können publizieren, abonnieren, Anfragen beantworten und protokollieren. Dies gilt für Programme mit und ohne Fenster.

| Funktionen | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT und Protokollierung | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + Start, Stopp und Reset | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · zusätzlich lokale Messwerte | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled hält je konfiguriertem Topic den letzten Zahlenwert lokal. Ein Hintergrundprozess publiziert ihn. Senden Sie einzelne Befehle und Ereignisse direkt.

| Lokaler Ausgang | t < 10 ms | Nächste Nachricht (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

Zum direkten Verbinden rufen Sie `ConnectAsync` auf. Soll die EXE Start-, Stopp- und Reset-Befehle verarbeiten, verwenden Sie `ModuleHost.RunAsync`.

- .NET · Wählen Sie eine eindeutige `ClientId`. Der Client ist zunächst offline.
- C / C++ · Konfiguration mit Nullen initialisieren und auf `NULL` prüfen. Die DLL muss zur Prozessarchitektur passen.

<details>
<summary>Weitere Einzelheiten</summary>

`RealLinkFactory.Create` liefert immer `IMqtt`. `RealLinkClient` und `RealLinkSampledClient` implementieren zusätzlich `IRealLinkModule`. In C enthalten `rl2_module_create` und `rl2_module_sampled_create` bereits MQTT. Verwenden Sie dasselbe Handle ohne weiteren Aufruf von `rl2_mqtt_create`.

Aktivieren Sie auf demselben Windows-PC `IsUseSharedMemory` oder `is_use_shared_memory`. Der Standardname ist `reallink2`. Warten Sie außerhalb des Steuerzyklus auf Antworten.

</details>

## Aus der eigenen App senden

Nach dem Verbinden kann eines dieser Beispiele den zweiten Client ersetzen.

### .NET

Objekte werden automatisch zu JSON. Lesen Sie vorhandenen JSON-Text mit `PayloadHelper.ParseJson(text)`. Eine einfache Zeichenfolge wird als `text/plain` gesendet. Ungültiges JSON löst vor dem Senden eine `JsonException` aus.

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>Vollständiges Beispiel ausführen · .NET 10</summary>

Starten Sie einen Testbroker auf `127.0.0.1:1883`. Das Programm abonniert zuerst das Topic, sendet dann und zeigt das empfangene JSON an.

NuGet · `SpiralLab.RealLink2`

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "demo/result";
        var config = new RealLinkMqttConfig { ClientId = "guide-dotnet", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        var received = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic)
                received.TrySetResult(PayloadHelper.FromString(e.ApplicationMessage));
            return Task.CompletedTask;
        };
        await client.ConnectAsync();
        await client.SubscribeAsync(topic);
        await client.PublishAsync(topic, new { station = "A", ok = true });
        string text = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine(text);
        var result = PayloadHelper.ParseJson(text);
        Console.WriteLine(result.GetProperty("ok").GetBoolean());
    }
}
```

</details>

<a id="native-json"></a>

### C / C++ · `reallink2_c.h`

Übergeben Sie eine UTF-8-Zeichenfolge mit abschließender Null. Die DLL prüft das JSON und sendet es ohne diese Null als `application/json`. `0` bedeutet Fehler, `1` bedeutet angenommen.

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

Die letzten beiden Argumente sind QoS `1` und Retain `0`. Der C-Rückruf erhält einen Zeiger und eine Länge. Lesen Sie nur so viele Bytes. Kopieren Sie die Daten vor der Rückkehr, wenn Sie sie später brauchen.

`{"ok":true}` funktioniert. Bei `{ok:true}` fehlen die Anführungszeichen um den Namen. In C schreibt man `\"` für ein Anführungszeichen in einer Zeichenfolge. Beim Empfänger kommt nur das Anführungszeichen an.

Bei QoS 1 bestätigt der Broker den Empfang. Eine Nachricht kann zweimal ankommen. Bei Retain 0 speichert der Broker diese Nachricht nicht für spätere Abonnenten.

#### Strukturen in JSON umwandeln und zurücklesen

Legen Sie die Feldnamen für C und C++ einmal fest. Ordnen Sie jedem Feld seinen tatsächlichen Typ zu. Möglich sind feste UTF-8-Zeichenfelder, Ganzzahlen, Gleitkommazahlen und Wahrheitswerte. Für Zeiger, verschachtelte Objekte und Zahlenlisten benötigen Sie einen eigenen Parser.

```c
typedef struct { char station[16]; int ok; } result;
static const rl2_json_field fields[] = {
    RL2_JSON_FIELD(result, station, RL2_JSON_STRING),
    RL2_JSON_FIELD(result, ok, RL2_JSON_BOOL)
};

result sent = { "A", 1 }, received = { 0 };
char json[128], view[256];
int bytes = rl2_mqtt_json_encode(RL2_JSON_OBJECT(sent, fields), json, sizeof(json));
if (bytes > 0) {
    if (rl2_mqtt_json_decode(RL2_JSON_OBJECT(received, fields), json, bytes))
        printf("%s %d\n", received.station, received.ok);
    if (rl2_mqtt_json_dump(json, bytes, view, sizeof(view)))
        puts(view);
}
```

Kodierung und Formatierung liefern die Byteanzahl ohne abschließende Null. Mit `NULL, 0` ermitteln Sie die Länge. Reservieren Sie ein Byte mehr. Fehler liefern `0`. Übergeben Sie beim Lesen die empfangene Byteanzahl. Nur wenn alle zugeordneten Felder passen, wird `1` zurückgegeben. Weitere Schlüssel werden ignoriert. Bei Fehlern bleibt die Struktur unverändert.

Rufen Sie diese Funktionen außerhalb der Regelschleife auf. Die formatierte Kopie kann Schlüssel anders anordnen oder Zahlen anders darstellen.

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>Vollständiges Beispiel ausführen · C17 / Windows</summary>

Starten Sie einen Testbroker auf `127.0.0.1:1883`. Das Programm abonniert zuerst das Topic, sendet dann und zeigt das empfangene JSON an.

C und C++ verwenden dieselbe UTF-8-C-API in `reallink2_c.h`. MSVC bindet die passende Importbibliothek ein. C++Builder lädt Funktionen über `GetProcAddress`.

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "demo/result";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "{\"station\":\"A\",\"ok\":true}", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
    (void)context;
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

Tragen Sie bei Sampled JSON-Topics wie `demo/result` in `directPublishTopics` oder `direct_publish_topics` ein und senden Sie außerhalb der Schleife. `writeTopics` und `write_topics` sind Zahlen vorbehalten.

<a id="request-example"></a>

## Für Fortgeschrittene · Eine kurze Abfrage mit einer Antwort

Verwenden Sie `RequestAsync`, wenn Sie eine einzelne Antwort erwarten. Senden Sie in `CSharpWebApp` die Anfrage `{"operation":"GetStatus"}` an `serviceApp/request`. `CSharpServiceApp` meldet den aktuellen Zustand. Das SDK ordnet die Antwort der Anfrage zu.

Im Beispiel sind `service` und `client` zwei verbundene Clients. Starten Sie nur eine Anwendung, die auf die Anfrage antwortet.

`RequestAsync` liefert eine `RealLinkMessage`. Übergeben Sie `e.ApplicationMessage` unverändert an `ReplyAsync`, damit die Antwort die Anfrage-ID behält.

```csharp
const string topic = "serviceApp/request";
service.RequestReceivedAsync += e =>
    service.ReplyAsync(e.ApplicationMessage, new { online = service.IsConnected });
await service.SubscribeAsync(topic);
```

```csharp
RealLinkMessage reply = await client.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
Console.WriteLine(PayloadHelper.FromString(reply));
```

Mit `await` bleibt die Oberfläche während der Wartezeit bedienbar. `Request` in .NET sowie `rl2_mqtt_request` und `rl2_mqtt_request_json` in C blockieren den aufrufenden Thread. Warten Sie in Regelschleifen und Empfangs-Callbacks nie auf eine Antwort. Ein Timeout bedeutet, dass die Antwort nicht rechtzeitig eingetroffen ist. Der Befehl kann bereits ausgeführt worden sein. Prüfen Sie das Ergebnis vor dem erneuten Senden.

Starten Sie für die Konsolenbeispiele zuerst `CppApp`. Diese Anwendung abonniert `cppApp/check`.

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

C wartet hier höchstens 2 Sekunden. Rufen Sie die Funktion außerhalb von Rückrufen und Regelschleifen auf. `NULL` bedeutet, dass keine Antwort vorliegt. Lesen Sie nur `bytes` Bytes. Kopieren Sie sie vor der nächsten Anfrage im selben Thread. Geben Sie den Zeiger nie frei.

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

Antworten Sie im Rückruf der Anfrage. Geben Sie `response_topic` und `ticket` unverändert zurück, damit die Antwort zur Anfrage passt.

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## Was gibt `IMqtt.TryRead` zurück?

Alle drei .NET-Clients unterstützen `TryRead`. Die Methode liest sofort aus dem Speicher des Clients, ohne den Broker abzufragen.

**`RealLinkClient` und `RealLinkMqttClient`** · Nach `SubscribeAsync` liefert ein neues Thema zunächst `false`, bis eine neue oder gespeicherte Nachricht eintrifft. Empfängt `motion/x/position` nacheinander `25 → 60 → 100`, liefert ein Aufruf mit diesem exakten Namen `true`. `TopicValue.Text` enthält `"100"`. `ReceivedAt` ist der Empfangszeitpunkt beim Client in UTC. `IsRetained` zeigt das Retain-Flag der empfangenen Nachricht.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

Nach dem Trennen oder Abbestellen können alte Werte verbleiben. Der normale Cache fasst 2.048 Themen. Bei einer Nutzlast über 16 KiB bleibt der alte Wert stehen. Anfragen und Antworten gelangen nicht in diesen Cache.

**`RealLinkSampledClient`** · Der Client abonniert die Eingänge aus `readTopics` / `read_topics` automatisch. Sie speichern nur endliche Zahlen aus der aktuellen Verbindung und ignorieren Nachrichten mit gesetztem Retain-Flag. Bis zur ersten gültigen Messung liefern beide Varianten `false`. Andere Themen verwenden den normalen Cache. `TopicValue.Text` enthält die Zahl als Text und `IsRetained` ist `false`.

`maxAge` begrenzt das Alter ab dem Empfang beim Client. Das Beispiel akzeptiert eine einzelne endliche JSON-Zahl mit höchstens 64 Byte aus den letzten 250 ms. Bei älteren Werten, einer JSON-Zeichenfolge `"100"` oder einem JSON-Objekt kommt `false` zurück.

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## Aktuelle Messwerte mit Sampled lesen und schreiben

Im Beispiel prüft der Worker alle 10 ms. Von 1, 2 und 3 zwischen zwei Prüfungen bleibt nur 3. Ungesendete Werte über 150 ms werden verworfen. Diese Zeiten bestimmen den Steuerzyklus nicht.

- `writeTopics` / `write_topics` speichert je Topic die letzte endliche Zahl. `true` oder `1` bestätigt nur die lokale Speicherung. Retain ausschalten. Zwischenwerte können entfallen. Bei Verbindungsverlust, Schreibkonflikt oder ungültigem Wert erhalten Sie `false` oder `0`.
- Registrieren Sie direkte MQTT-Ausgaben außerhalb des Zyklus unter `directPublishTopics` / `direct_publish_topics`. Unbekannte Ausgänge werden ohne Versand abgelehnt. Anfragen und Antworten sind unabhängig. Behandeln Sie Abbruch und Netzwerkfehler separat.

<details>
<summary>Weitere Einzelheiten · .NET / C</summary>

### .NET · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

```csharp
var config = new RealLinkSampledModuleConfig(
    readTopics: new[] { "stage/in" }, writeTopics: new[] { "stage/out" },
    publishInterval: TimeSpan.FromMilliseconds(10),
    maxOutputAge: TimeSpan.FromMilliseconds(150),
    directPublishTopics: new[] { "stage/status" })
{ ClientId = "stage-1", IsAutoReconnect = true };
using var module = RealLinkFactory.Create(config);
await module.StartAsync();
await module.PublishAsync("stage/status", "ready");
```

Sampled · `RunCycleAsync(module)`

```csharp
static async Task<bool> RunCycleAsync(IMqtt module)
{
    if (!module.TryRead("stage/in", TimeSpan.FromMilliseconds(250), out double value))
        return false;
    return await module.PublishAsync("stage/out", value * 2);
}
```

### C · [CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

```c
rl2_config config = { 0 };
config.client_id = "stage-1";
config.is_auto_reconnect = 1;
const char *inputs[] = { "stage/in" };
const char *outputs[] = { "stage/out" };
const char *direct[] = { "stage/status" };
rl2_module_sampled_config samples = { 0 };
samples.read_topics = inputs;
samples.read_topic_count = 1;
samples.write_topics = outputs;
samples.write_topic_count = 1;
samples.publish_interval_ms = 10;
samples.max_output_age_ms = 150;
samples.direct_publish_topics = direct;
samples.direct_publish_topic_count = 1;
rl2_mqtt_client *client = rl2_module_sampled_create(&config, &samples);
if (!client) return 1;
```

Sampled · `run_cycle(client)`

```c
static int run_cycle(rl2_mqtt_client *client)
{
    double value;
    if (!rl2_mqtt_try_read(client, "stage/in", 250, &value)) return 0;
    return rl2_mqtt_publish_double(client, "stage/out", value * 2, 0, 0);
}
```

</details>

## Funktion nachschlagen

| Aufgabe | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| Verbinden | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| Abonnieren | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| Empfangen | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| Zahl lesen | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| Senden | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| Zahl senden | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| JSON senden | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| Strukturen in JSON umwandeln und zurücklesen | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| Für die Anzeige formatieren | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| JSON-Anfrage | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| JSON-Antwort | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| Anfragen | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| Antworten | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| Wiederverbinden | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| Abmelden | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| Launcher | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [Zyklusabschluss melden](LAUNCHER.deDE.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| Protokoll | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| Beenden | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

Modulname, MQTT-Client und Protokolle verwenden dieselbe ID. Setzen Sie für den direkten Start `ClientId` in .NET oder `client_id` in C. Wenn Sie die Anwendung als `Camera` im Launcher registrieren und starten, erscheint `Camera` auch im Broker und in den Protokollen. Jede gleichzeitige Verbindung braucht eine eigene ID.

<details>
<summary>Weitere Einzelheiten</summary>

**Verbinden**

- .NET · Warten Sie mit dem Abonnieren bis zum Verbindungsaufbau.
- C · Die Verbindung startet asynchron. Warten Sie auf den Rückruf. Anfangsfilter verwenden QoS 0 und schließen eigene Nachrichten aus.

**Abonnieren**

- .NET · Ein Filter oder eine Liste ist möglich. `+` steht für eine Ebene, `#` für alle weiteren.
- C · QoS 0–2. Erst Anzahl abfragen, dann Array und Kapazität übergeben. Bei Wachstum erneut abfragen. Namen vor der nächsten Abfrage im selben Thread kopieren.

**Empfangen**

- .NET · Lesen Sie den letzten lokalen Wert über das genaue Topic. Er kann veraltet sein. Nutzen Sie für jede einzelne Nachricht das Ereignis.
- C · Vor dem Verbinden registrieren. Für Anfragen oder Retain-Flags handlers verwenden. Daten im Rückruf kopieren.

**Senden**

- .NET · Verwenden Sie das genaue Topic. QoS bestätigt keine Geräteaktion.
- C · Bytezahl ohne abschließendes NUL angeben. Erfolg bedeutet Aufnahme in die Warteschlange.

**Anfragen**

- .NET · Warten Sie mit Zeitlimit auf die zugehörige Antwort. `Request` blockiert den aufrufenden Thread.
- C · Wartet außerhalb des Rückrufs synchron. Zeitlimit in ms. Bei Fehler `NULL`. Kopieren Sie die gemeldete Bytezahl vor der nächsten Anfrage im selben Thread.

**Antworten**

- .NET · Abonnieren Sie das Anfrage-Topic und übergeben Sie die ursprüngliche Nachricht.
- C · Antwort-Topic und Ticket nur im zugehörigen Rückruf verwenden.

**Wiederverbinden**

- .NET · Vor dem Verbinden aktivieren. Das Intervall ist ein `TimeSpan`.
- C · Automatisch oder nach einem Verbindungsversuch manuell neu verbinden.

**Abmelden**

- .NET · Entfernen Sie einen oder mehrere Filter.
- C · Den ursprünglichen Filter übergeben. Wartet nicht auf die Broker-Bestätigung.

**Launcher**

- .NET · Verwenden Sie für den Modulbetrieb die vom Launcher gelieferte ID, falls vorhanden.
- C · Für den Lebenszyklus host_run verwenden. run_callback ist für direkte Sprachbindungen vorgesehen.

**Protokoll**

- .NET · Übergeben Sie einen Logger oder verwenden Sie den Modul-Logger.
- C · Stufe, Ereignis-ID und UTF-8-Text protokollieren. Der Rückruf ist optional.

**Beenden**

- .NET · Verbindung trennen und mit `using` freigeben.
- C · Nach Ende aller Aufrufe einmal außerhalb des Rückrufs freigeben. Rückrufdaten bis dahin behalten.

Der C-Zahlenspeicher fasst bis zu 4.096 Topics. Die Namen dürfen zusammen 1.048.576 Bytes umfassen.

Verwenden Sie für Start- und Stopp-Rückrufe `rl2_module_host_run`, für direkte Verbindungen `rl2_mqtt_connect`. Geben Sie das Handle nach Abschluss aller Vorgänge mit `rl2_mqtt_destroy` frei.

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## Client-Referenz

### Viele Themen verwalten

Beim Abonnieren steht `+` für eine Ebene und `#` für alle weiteren. Zum Lesen und Schreiben den genauen Namen verwenden. Abbestellen löscht den Cache nicht.

| Aktion | .NET |
| --- | --- |
| Abonnieren | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Letzten Wert lesen (100 ms) | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| Cache auflisten | `client.Topics.Snapshot(50, "equipment/axis/")` |
| Abbestellen | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Cachewert entfernen | `client.Topics.Forget(topic);` |

<details>
<summary>Weitere Einzelheiten</summary>

Abos zur Laufzeit verwenden standardmäßig QoS 1 und empfangen eigene Nachrichten.

Mit `isNoLocal: true` oder C++ `rl2_mqtt_subscribe(client, filter, 1, 1)` ausschließen.

Startfilter schließen eigene Nachrichten aus.

Senden und Antworten nutzen standardmäßig QoS 0, Anfragen QoS 1.

Setzen Sie `IsAutoReconnect = true` in `RealLinkModuleConfig` oder `config.is_auto_reconnect = 1` in C. Abonnements werden wiederhergestellt. Prüfen Sie das Alter der Werte, da Nachrichten ohne Retain fehlen können.

</details>

<a id="payload-size"></a>

### Nutzdatengröße

Die MQTT-Restlänge umfasst maximal 268.435.455 Bytes einschließlich variablem Header und Thema.

Broker und Clients können kleinere Grenzen festlegen. .NET sendet Zeichenfolgen als UTF-8, `byte[]` unverändert und andere Werte als JSON.

Der normale .NET-Cache hält 2.048 Themen mit je 16 KiB.

Größere Nachrichten lassen den alten Wert bestehen.

Große Daten im Callback lesen, Binärdaten bei Bedarf aus `Payload` kopieren.

Sampled-Topics akzeptieren eine endliche JSON-Zahl in 1–64 ASCII-Bytes.

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## Sampled und direkte MQTT-Nachrichten

Ein `RealLinkSampledClient` genügt. Tragen Sie Messwerte in `writeTopics` und Befehle in `directPublishTopics` ein. Senden Sie Befehle außerhalb der Schleife.

Übergeben Sie `RealLinkModuleConfig` an den Basiskonstruktor von `RealLinkClient`. Für Sampled verwenden Sie `RealLinkSampledClient` mit `RealLinkSampledModuleConfig`. Beide verbinden sich beim Start.

```csharp
const string input = "equipment/axis/0/speed";
const string output = "equipment/axis/0/current";
var config = new RealLinkSampledModuleConfig(new[] { input }, new[] { output },
    publishInterval: TimeSpan.FromMilliseconds(20),
    maxOutputAge: TimeSpan.FromMilliseconds(150),
    directPublishTopics: new[] { "equipment/controller/state" })
{ ClientId = "controller-0", IsAutoReconnect = true };

using var machine = RealLinkFactory.Create(config);
await machine.StartAsync();
await machine.SubscribeAsync("equipment/vision/+/result");

// Auf einem Arbeitsthread außerhalb des Regelzyklus
await machine.PublishAsync("equipment/controller/state", "online");

// Im Regelzyklus
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

Registrieren Sie direkte MQTT-Ausgaben außerhalb des Zyklus unter `directPublishTopics`.

Unbekannte Ausgänge werden ohne Versand abgelehnt.

Anfragen und Antworten sind unabhängig.

Behandeln Sie Abbruch und Netzwerkfehler separat.

Der Aufruf endet mit dem lokalen Schreiben.

Der Hintergrunddienst sendet im Abstand `publishInterval` den letzten gültigen Wert.

Zwischenwerte können entfallen.

Je Thema einen Produzenten, endliche `double`-Werte und kein Retain verwenden.

Erst nach dem Zyklusbetrieb trennen.

MQTT garantiert keine harte Echtzeit.

Nutzen Sie für die Geschwindigkeitsanzeige den letzten Messwert. Ordnen Sie Prüfaufträge und Antworten über eine eindeutige ID zu. Warten Sie außerhalb des Regelzyklus auf die Antwort.
