# RealLink2 · .NET / Native C API

[한국어](API.koKR.md) · [简体中文](API.zhCN.md) · [日本語](API.jaJP.md) · [Deutsch](API.deDE.md) · [Tiếng Việt](API.viVN.md) · [Español](API.esES.md)

[README](README.md) · [Broker](BROKER.md) · [Launcher](LAUNCHER.md) · [Demos](DEMOS.md)

<a id="motion-topics"></a>

## Move the X axis and watch its progress

Use separate topics for progress. For a single status check, use a [short request](#request-example).

Start the broker and the `CSharpServiceApp` simulator. In `WinFormsApp`, `WpfApp` or `VbApp`, choose **Connect → Subscribe**, leave the target at `100`, then choose **Publish**. **Read** shows the last values received. **Auto read** refreshes them every 100 ms. [Try the motion demo](DEMOS.md#motion-demo)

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

The app keeps one `IMqtt` client until the window closes. Connect and subscribe once, then publish a new command on each click.

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

The `SpiralLab.RealLink2` package includes MQTTnet. You can ship the client without a separate `MQTTnet.dll`.

Choose a delivery level with `QualityOfServiceLevels`. `AtMostOnce` (0) skips acknowledgements, `AtLeastOnce` (1) can deliver duplicates, and `ExactlyOnce` (2) delivers once per MQTT hop.

**Connect → Subscribe**

Subscribe to the three feedback topics before publishing. Each move gets a new `id`. Leave Retain off so a new subscriber will not replay an old command.

To log connections and disconnections, register both handlers before `ConnectAsync`. Read the topic and payload from `RealLinkMessageReceivedEventArgs.ApplicationMessage`.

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
// Discard only this client’s cached result from the previous move.
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

QoS 1 confirms that the broker received the command. A previous result may still be in the cache. Check the new ID before acting on it.

**Read**

On a button click or timer tick, read the latest value already stored on this client.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

`TryRead` can skip positions between refreshes. Use `OnMessageReceivedAsync` to handle each incoming message. In C or C++, use the receive callback for JSON and `rl2_mqtt_try_read` for the latest number.

### Compare the returned `id` and `status`

```json
{"id":"abc","status":"Completed","position":100}
```

The diagram shortens the ID to `abc`. **Matched** means the result belongs to the last command. Check `status` as well. Only `Completed` confirms the move finished.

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

## Send a test result

A camera checks a part at station A. The screen should show that it passed.

The **topic** is the name both apps agree on. Send to `demo/result` and listen on that same name.

The **payload** is what you send. JSON gives each value a name. `station` tells us where. `ok` is `true` for a pass and `false` for a failure.

```json
{"station":"A","ok":true}
```

### Try it without writing code

1. Start the RealLink2 broker. It forwards messages between apps.
2. Open a test client and connect it. Subscribe to `demo/result`. This tells the broker which messages to send you.
3. Open a second client with a different ID. Connect, choose JSON and publish the value above to `demo/result`. Leave Retain off.
4. The first client should show `A` and `true`. Change `true` to `false` and send again. Check the new result.

> No message? Check the address, port and exact topic name. Subscribe first, then send again. With Retain off, a new subscriber misses earlier messages.

## Which features do you need?

Choose one configuration for the features you need. Every client can publish, subscribe, request a reply and write logs. The same choices apply with or without a window.

| Features | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT and logging | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + start, stop and reset callbacks | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · same callbacks and local numeric samples | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled keeps the latest number locally. A worker publishes it in the background. Use a direct topic for each command or event that must arrive separately.

| Local output | t < 10 ms | Next publish (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

To manage the connection yourself, call `ConnectAsync`. To handle start, stop and reset commands in an EXE, run it with `ModuleHost.RunAsync`.

- .NET · Choose a unique `ClientId`. Creation leaves the client offline.
- C / C++ · Zero-initialize the config. Check for `NULL`. Pick the DLL matching the process.

<details>
<summary>More details</summary>

`RealLinkFactory.Create` always provides `IMqtt`. `RealLinkClient` and `RealLinkSampledClient` also implement `IRealLinkModule`. In C, `rl2_module_create` and `rl2_module_sampled_create` include all MQTT operations. Reuse the returned handle without calling `rl2_mqtt_create` again.

Windows shared memory defaults to `reallink2`. Enable `IsUseSharedMemory` or `is_use_shared_memory` on the same PC. Keep blocking calls outside the control loop.

</details>

## Send from your app

Send from code after connecting. Use either example as the second client.

### .NET

An object becomes JSON automatically. If you already have JSON text, use `PayloadHelper.ParseJson(text)`. A plain string is sent as `text/plain`. Invalid JSON raises `JsonException` before sending.

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>Run the full example · .NET 10</summary>

Use a local test broker at `127.0.0.1:1883`. This program listens first, then sends. You should see the same JSON come back.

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

Use a UTF-8 string ending in zero. The DLL checks the JSON and labels it `application/json`. It skips the final zero. A return of `0` means failure. `1` means accepted.

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

In C, the last two arguments here are QoS `1` and Retain `0`. A callback gets a pointer and a length. Read exactly that length. If you keep the message, copy it before returning.

`{"ok":true}` works. `{ok:true}` fails because the name needs double quotes. In C the backslash in `\"` lets you put a quote in the string. The receiver sees just the quote.

QoS 1 asks the broker to acknowledge receipt. A message may arrive twice. Retain 0 tells the broker to skip saving this message for future subscribers.

#### From a struct to JSON and back

Define each key once. Both C and C++ can use the same map for a flat record. Use fixed UTF-8 character arrays, integers, floating-point numbers or booleans. Match the field type exactly. Pointers, nested objects and arrays of values need a separate JSON parser.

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

Encoding and formatting return the UTF-8 byte count without the final zero. Pass `NULL, 0` for the output to measure it, then allocate one extra byte. `0` means failure. Decode reads the exact byte count. It returns `1` only if all mapped keys fit. Extra keys are ignored. Failure leaves the record unchanged.

Keep these calls outside the control loop. The dump below is for display. It may change key order and number formatting.

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>Run the full example · C17 / Windows</summary>

Use a local test broker at `127.0.0.1:1883`. This program listens first, then sends. You should see the same JSON come back.

C and C++ share `reallink2_c.h` and the same UTF-8 C API. MSVC links the matching import library. C++Builder resolves the functions with `GetProcAddress`.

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

With Sampled, register JSON topics such as `demo/result` in `directPublishTopics` or `direct_publish_topics` and publish outside the loop. Reserve `writeTopics` and `write_topics` for numbers.

<a id="request-example"></a>

## Advanced · Ask a short question

Use `RequestAsync` for a single reply. In `CSharpWebApp`, send `{"operation":"GetStatus"}` to `serviceApp/request`. `CSharpServiceApp` replies with its status. The SDK matches the reply to the request.

Here `service` and `client` are two connected clients. Register just one responder.

`RequestAsync` returns a `RealLinkMessage`. Pass the original `e.ApplicationMessage` to `ReplyAsync` so the reply keeps the request ID.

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

`await` lets the UI continue while the caller waits for a reply. `.NET Request`, `rl2_mqtt_request` and `rl2_mqtt_request_json` block the calling thread. Keep waits out of control loops and receive callbacks. A timeout means no reply arrived in time. The command may already have run, so check its result before sending it again.

For the console examples, start `CppApp` first. It subscribes to `cppApp/check`.

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

C waits up to 2 seconds here. Call it outside message callbacks and the control loop. `NULL` means no usable reply. Read only `bytes` bytes. Copy them before the next request on this thread. Never free the pointer.

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

Answer inside the request callback. Pass back the same `response_topic` and `ticket` so the reply reaches the right caller.

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## What does `IMqtt.TryRead` return?

All three .NET clients support `TryRead`. It checks this client’s memory immediately, without asking the broker.

**`RealLinkClient` and `RealLinkMqttClient`** · After `SubscribeAsync`, the first read on a new topic returns `false` until a publish or a retained delivery arrives. If `motion/x/position` receives `25 → 60 → 100`, a read by that exact name now returns `true` with `TopicValue.Text` equal to `"100"`. `ReceivedAt` is the UTC time this client received it. `IsRetained` is the received Retain flag.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

After a disconnect or unsubscribe, an old value can remain. The ordinary cache holds 2,048 topics. If a payload exceeds 16 KiB, the cache keeps the previous value. Requests and their replies bypass this cache.

**`RealLinkSampledClient`** · It subscribes to `readTopics` / `read_topics` automatically. These inputs accept only finite numbers delivered on the current connection. They ignore retained deliveries. Until a valid sample arrives, both overloads return `false`. Other topics use the ordinary cache. `TopicValue.Text` contains the number as text and `IsRetained` is `false`.

For a numeric read, `maxAge` limits time since local receipt. The following call accepts one finite JSON number of up to 64 bytes received in the last 250 ms. An older value, `"100"` as a JSON string or a JSON object returns `false`.

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## How Sampled handles numeric values

The worker checks every 10 ms in this example. If you publish 1, 2 and 3 between checks, only 3 is eligible. An unsent sample older than 150 ms is discarded. These settings do not set the control period.

- `writeTopics` / `write_topics` holds the latest finite number per topic. `true` or `1` confirms local storage only. Disable Retain. The worker can skip intermediate values. A disconnected client, busy output or invalid sample returns `false` or `0`.
- Use `directPublishTopics` / `direct_publish_topics` for ordinary MQTT traffic outside the loop. Other publish destinations are rejected without sending. Requests and replies are independent. Handle cancellation and network errors separately.

<details>
<summary>More details · .NET / C</summary>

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

## Find a function

| Task | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| Connect | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| Subscribe | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| Receive | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| Read a number | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| Publish | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| Publish a number | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| Send JSON | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| From a struct to JSON and back | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| Format a copy for display | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| Ask with JSON | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| Reply with JSON | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| Request | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| Reply | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| Reconnect | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| Unsubscribe | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| Launcher | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [Report a completed cycle](LAUNCHER.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| Logging | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| Shutdown | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

Use one ID for the module name, MQTT connection and logs. Set `ClientId` in .NET or `client_id` in C for standalone use. If you register the program as `Camera` in Launcher, the broker and logs also show `Camera`. Choose a unique ID for each active connection.

<details>
<summary>More details</summary>

**Connect**

- .NET · Wait for connection before subscribing.
- C · An accepted call starts an asynchronous connection. Wait for the connected callback. Initial filters use QoS 0 and exclude local sends.

**Subscribe**

- .NET · Pass one filter or a list. Use `+` for one level and `#` for the rest.
- C · Set QoS 0–2. Query the count first, then pass an array and capacity. Retry if it grew. Copy filter names before the next query on this thread.

**Receive**

- .NET · Read the latest cached value by exact topic. It may be stale. Use the event for individual messages.
- C · Register before connecting. Use handlers for requests or retain flags. Copy payload bytes inside the callback.

**Publish**

- .NET · Publish to an exact topic. QoS does not confirm that equipment acted.
- C · Supply the byte count without a text terminator. Success means queued.

**Request**

- .NET · Await a correlated reply with a timeout. `Request` blocks its calling thread.
- C · Blocks outside callbacks. Timeout is in ms. `NULL` means failure. Copy exactly the returned byte count before the next request on this thread.

**Reply**

- .NET · Subscribe to the request topic. Pass the original message to the reply method.
- C · Use the reply topic and ticket only inside the request callback.

**Reconnect**

- .NET · Enable before connecting. Use `TimeSpan` for the interval.
- C · Enable automatic recovery or request a reconnect after a connection attempt.

**Unsubscribe**

- .NET · Remove one filter or a list.
- C · Pass the original filter. Removal does not wait for broker acknowledgement.

**Launcher**

- .NET · Run the module lifecycle under the Launcher ID when present.
- C · Use host_run for lifecycle hooks. Reserve run_callback for low-level bindings.

**Logging**

- .NET · Inject a logger or use the module logger.
- C · Send a level, event ID and UTF-8 text. A callback is optional.

**Shutdown**

- .NET · Disconnect, then dispose with `using`.
- C · Destroy once outside callbacks after concurrent calls finish. Keep callback data alive until destroy returns.

The C number cache holds up to 4,096 topics. Their names can use 1,048,576 bytes in total.

For lifecycle callbacks use `rl2_module_host_run`. For a direct connection use `rl2_mqtt_connect`. Release the handle with `rl2_mqtt_destroy` when all operations finish.

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## Client reference

### Working with many topics

Use `+` for one topic level and `#` for all remaining levels when subscribing. Publish and read by **exact topic name**.

| Task | .NET example |
| --- | --- |
| Add filters at runtime | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Read a number received within 100 ms | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| List up to 50 cached matches | `client.Topics.Snapshot(50, "equipment/axis/")` |
| Remove filters | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Remove a cached value | `client.Topics.Forget(topic);` |

<details>
<summary>More details</summary>

Runtime subscriptions default to QoS 1 and include your own publishes.

To exclude them, use `isNoLocal: true` in .NET or `rl2_mqtt_subscribe(client, filter, 1, 1)` in C++.

Initial filters supplied at connection time exclude your own publishes.

Publishes and replies default to QoS 0, requests to QoS 1.

Omit the reply topic to generate one automatically.

Set `IsAutoReconnect = true` in `RealLinkModuleConfig` or `config.is_auto_reconnect = 1` in C. Subscriptions recover after reconnect. Check sample age because non-retained messages may be missed.

.NET sends strings as UTF-8, `byte[]` unchanged, and other values as JSON for publishes, requests and replies.

</details>

<a id="payload-size"></a>

### Payload size

The [MQTT 5 specification](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html) caps Remaining Length at **268,435,455 bytes**.

Subtract the variable header, including the topic, packet identifier when present and properties, to get the maximum PUBLISH payload.

A broker or client may enforce a smaller packet size.

Count bytes after UTF-8 encoding or JSON serialization.

| Scope | Limit and behavior |
| --- | --- |
| Ordinary .NET topic cache | Up to 16 KiB per topic. A larger publish leaves the old value intact. `TryRead` returns that value or `false` if none was cached. |
| Sampled (.NET, C, C++) | One finite JSON number encoded in 1–64 ASCII bytes. |
| RealLink2 Broker | 1 KiB preview, 4 KiB for watched topics, up to 256 KiB in details. The test payload editor accepts 65,536 characters. |

Read large text directly in the receive handler. For binary data use `e.ApplicationMessage.Payload` and copy the bytes if you need them after the callback.

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## Sampled and direct MQTT publishing

Use one `RealLinkSampledClient`. Register numeric outputs in `writeTopics` and commands in `directPublishTopics`. Publish commands outside the loop.

For a custom module, pass `RealLinkModuleConfig` to the `RealLinkClient` base constructor. For Sampled use `RealLinkSampledClient` with `RealLinkSampledModuleConfig`. Both connect on start.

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

// On a worker, outside the loop
await machine.PublishAsync("equipment/controller/state", "online");

// In the periodic loop
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

Use `directPublishTopics` for ordinary MQTT traffic outside the loop. Other publish destinations are rejected without sending. Requests and replies are independent. Handle cancellation and network errors separately.

- **Input.** `ConnectAsync` subscribes automatically. Use `speed` only when `fresh` is true. Retained inputs are ignored. Each topic has its own receive time.
- **Output.** On sampled outputs, `PublishAsync` returns `true` on local storage and `false` for an unknown output.
  - The worker sends the latest eligible sample.
  - Intermediate writes can be replaced.
  - Use one producer per topic, finite `double` values and no Retain.
- **Timing.** Keep the connection open until the loop stops.
  - The publish interval controls the background worker.
  - MQTT offers no hard real-time guarantees.
  - Use the latest reading for speed displays.
  - For an inspection command, include a unique ID in the request and match it to the reply.
  - Keep the wait outside the control loop.
