# RealLink2 · .NET / Native C API

[English](API.md) · [한국어](API.koKR.md) · [日本語](API.jaJP.md) · [Deutsch](API.deDE.md) · [Tiếng Việt](API.viVN.md) · [Español](API.esES.md)

[README](README.zhCN.md) · [Broker](BROKER.zhCN.md) · [Launcher](LAUNCHER.zhCN.md) · [Demos](DEMOS.zhCN.md)

<a id="motion-topics"></a>

## 发送 X 轴移动命令并查看进度

用不同的主题查看进度。如果只需查询一次状态，请用[请求与答复](#request-example)。

启动代理和模拟设备 `CSharpServiceApp`。在 `WinFormsApp`、`WpfApp` 或 `VbApp` 中依次单击 **Connect → Subscribe**，保持目标位置为 `100`，再单击 **Publish**。**Read** 显示最后收到的值。开启 **Auto read** 后每 100 毫秒刷新一次。 [试用运动控制示例](DEMOS.zhCN.md#motion-demo)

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

窗口关闭前始终使用同一个 `IMqtt` 对象。连接并订阅一次后，每次单击按钮都发布一条新命令。

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

`SpiralLab.RealLink2` 包已包含 MQTTnet。部署客户端时无需单独复制 `MQTTnet.dll`。

用 `QualityOfServiceLevels` 选择传递级别。`AtMostOnce`（0）无需确认，`AtLeastOnce`（1）可能重复传递，`ExactlyOnce`（2）在每段 MQTT 连接上只传递一次。

**Connect → Subscribe**

先订阅状态、位置和结果这三个主题。每次移动都生成新的 `id`。发送命令时关闭 Retain，以免新订阅者再次收到旧命令。

若要记录连接和断开，在调用 `ConnectAsync` 前注册这两个事件。收到消息时，从 `RealLinkMessageReceivedEventArgs.ApplicationMessage` 读取主题和内容。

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
// 仅清除本机缓存中的上一次结果。
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

QoS 1 发布成功表示代理已收到命令。缓存中可能仍有旧结果，请先核对新命令的 ID。

**Read**

单击按钮或界面定时器触发时，读取本地已收到的最新值。

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

两次 `TryRead` 之间可能错过中间位置。要逐条处理收到的消息，请用 `OnMessageReceivedAsync`。在 C 和 C++ 中，用接收回调处理 JSON，用 `rl2_mqtt_try_read` 读取最新数值。

### 检查结果中的 `id` 和 `status`

```json
{"id":"abc","status":"Completed","position":100}
```

图中将 ID 简写为 `abc`。**Matched** 表示结果的 ID 与上一条命令相同。还要检查 `status` 是否为 `Completed`，才能确认移动完成。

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

## 发送一条检测结果

A 工位的相机检查了一个零件。我们把合格结果显示在屏幕上。

**主题**是两个程序约好的名字。发送和接收都用 `demo/result`。

**载荷**是要发送的内容。用 JSON 可以给每个值取名。`station` 表示工位。`ok` 为 `true` 表示合格，为 `false` 表示不合格。

```json
{"station":"A","ok":true}
```

### 不用编程，先试一次

1. 启动 RealLink2 代理。它负责在程序之间转发消息。
2. 打开测试客户端并连接。订阅 `demo/result`，告诉代理你要收这个主题的消息。
3. 用不同的 ID 连接第二个客户端。选 JSON，将上面的内容发布到 `demo/result`。关闭保留选项（Retain）。
4. 第一个客户端应显示 `A` 和 `true`。把 `true` 改为 `false` 再发一次，观察结果。

> 没收到？检查地址、端口和主题的大小写。关闭保留后，新订阅者收不到之前的消息。先订阅，再发一次。

## 需要哪些功能？

按所需功能选择一种配置。所有客户端都支持发布、订阅、请求、应答和日志记录。有无界面均按相同标准选择。

| 所需功能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信与日志 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + 启动、停止和重置回调 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · 上述回调和本地最新数值 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled 在本地保存已配置主题的最新数值，由后台任务发布。需要逐条传送的命令和事件请直接发布。

| 本地输出 | t < 10 ms | 下次发布值 (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

自行决定连接时机时调用 `ConnectAsync`。要在 EXE 中处理启动、停止和重置命令，请使用 `ModuleHost.RunAsync`。

- .NET · 指定唯一的 `ClientId`。创建时尚未连接。
- C / C++ · 配置清零后填写，检查返回值是否为 `NULL`。DLL 位数须与进程一致。

<details>
<summary>查看细节</summary>

`RealLinkFactory.Create` 始终提供 `IMqtt`。`RealLinkClient` 和 `RealLinkSampledClient` 还实现 `IRealLinkModule`。C 的 `rl2_module_create` 和 `rl2_module_sampled_create` 已包含 MQTT 功能。请复用返回的句柄，无需再调用 `rl2_mqtt_create`。

在同一台 Windows 电脑上启用 `IsUseSharedMemory` 或 `is_use_shared_memory` 即可使用共享内存，默认名称为 `reallink2`。请在控制周期外等待应答。

</details>

## 从自己的程序发送

连接后，用下面任意一个例子代替第二个客户端。

### .NET

对象会自动转成 JSON。已有 JSON 文本时用 `PayloadHelper.ParseJson(text)`。直接传字符串会按 `text/plain` 发送。语法有误时，发送前会抛出 `JsonException`。

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>运行完整示例 · .NET 10</summary>

在 `127.0.0.1:1883` 启动测试代理。程序先订阅，再发送，最后打印自己发出的 JSON。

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

传入以零结尾的 UTF-8 字符串。DLL 检查 JSON，标明 `application/json`，发送时去掉末尾的零。返回 `0` 表示失败，`1` 表示已受理。

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

这里最后两个参数是 QoS `1` 和关闭保留 `0`。C 回调收到指针和长度。只读取指定长度。需要保存时，请在返回前复制。

`{"ok":true}` 正确。`{ok:true}` 的键名缺少双引号，会失败。在 C 中用 `\"` 在字符串里写双引号。接收方只看到双引号。

QoS 1 要求代理确认收到消息。消息可能重复到达。关闭保留后，代理不会为以后的订阅者保存这条消息。

#### 结构体与 JSON 互转

每个字段只需映射一次，C 和 C++ 就能共用。支持内嵌的定长 UTF-8 字符数组、整数、浮点数和布尔值。类型要与成员一致。指针、嵌套对象和数值数组请使用其他 JSON 解析器处理。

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

编码和格式化返回不含结尾零字节的长度。输出参数传 `NULL, 0` 可查询长度，再多分配一个字节。失败返回 `0`。解码时传入实际字节数。只有所有映射键都存在且值符合要求时才返回 `1`。多余的键会被忽略，失败时结构体保持原值。

请在控制循环外调用。下面的 dump 仅用于显示，键的顺序和数字格式可能与原文不同。

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>运行完整示例 · C17 / Windows</summary>

在 `127.0.0.1:1883` 启动测试代理。程序先订阅，再发送，最后打印自己发出的 JSON。

C 和 C++ 通过 `reallink2_c.h` 使用同一套 UTF-8 C API。MSVC 链接对应的导入库，C++Builder 通过 `GetProcAddress` 加载函数。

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

使用 Sampled 时，将 `demo/result` 等 JSON 主题加入 `directPublishTopics` 或 `direct_publish_topics`，在循环外发布。`writeTopics` 和 `write_topics` 仅用于数值。

<a id="request-example"></a>

## 进阶 · 发出一次查询并接收一个答复

只需一个答复时，用 `RequestAsync`。在 `CSharpWebApp` 中向 `serviceApp/request` 发送 `{"operation":"GetStatus"}`，`CSharpServiceApp` 会返回当前状态。SDK 自动匹配请求和答复。

下面的 `service` 和 `client` 是两个已连接的客户端。只运行一个应答程序。

`RequestAsync` 返回 `RealLinkMessage`。回复时将原始 `e.ApplicationMessage` 传给 `ReplyAsync`，以保留请求 ID。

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

使用 `await` 等待答复时，界面仍可操作。.NET 的 `Request` 以及 C 的 `rl2_mqtt_request`、`rl2_mqtt_request_json` 会阻塞调用线程。不要在控制循环和接收回调中等待答复。超时表示未在期限内收到答复。命令可能已经执行，重发前请先检查结果。

运行控制台示例时，先启动订阅 `cppApp/check` 的 `CppApp`。

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

这里 C 最多等 2 秒。请在回调和控制循环之外调用。`NULL` 表示没有可用的回复。只读 `bytes` 个字节，需要保存时在本线程下次请求前复制。不要释放指针。

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

在请求回调中回答。原样传回 `response_topic` 和 `ticket`，才能对应到正确的请求。

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## `IMqtt.TryRead` 会返回什么？

三种 .NET 客户端都支持 `TryRead`。它直接读取本机内存中的值，无需向代理发出查询。

**`RealLinkClient` 和 `RealLinkMqttClient`** · 用 `SubscribeAsync` 订阅新主题后，在收到首条发布消息或保留消息之前，读取会返回 `false`。假设 `motion/x/position` 依次收到 `25 → 60 → 100`，用完整主题名读取时会返回 `true`，`TopicValue.Text` 是 `"100"`。`ReceivedAt` 是本机的接收时间（UTC），`IsRetained` 表示收到的消息是否带有 Retain 标志。

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

断开连接或取消订阅后，旧值可能仍在。普通缓存最多保存 2,048 个主题。超过 16 KiB 的载荷不会更新缓存，所以可能读到上一个值。请求和答复都不进入此缓存。

**`RealLinkSampledClient`** · 自动订阅 `readTopics` / `read_topics` 中的输入。这些输入只保存本次连接收到的有限数值，并跳过保留消息。收到有效样本前，两种读取方式均返回 `false`。其他主题使用普通缓存。 `TopicValue.Text` 是数字对应的文本，`IsRetained` 为 `false`。

`maxAge` 限制接收后经过的时间。下面的例子只接受 250 毫秒内收到的单个有限 JSON 数字，且最多为 64 字节。值过期、JSON 字符串 `"100"` 或 JSON 对象都会返回 `false`。

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## 用 Sampled 读写最新数值

示例中工作线程每 10 ms 检查一次。期间写入 1、2、3 时仅发布 3。超过 150 ms 的未发送值会被丢弃。此设置不决定控制周期。

- `writeTopics` / `write_topics` 只保存每个主题最新的有限数值。`true` 或 `1` 表示本地保存成功。请关闭 Retain。中间值可能被跳过。断线、写入冲突或无效数据返回 `false` 或 `0`。
- 将循环外直接发布的主题列入 `directPublishTopics` / `direct_publish_topics`。未注册的输出会被拒绝，不发送消息。请求和应答不受此列表限制。请分别处理取消和通信异常。

<details>
<summary>查看细节 · .NET / C</summary>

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

## 查找函数

| 任务 | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| 连接 | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| 订阅 | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| 接收 | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| 读取数值 | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| 发布 | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| 发布数值 | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| 发送 JSON | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| 结构体与 JSON 互转 | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| 格式化显示 | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| 用 JSON 请求 | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| 用 JSON 回复 | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| 请求 | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| 应答 | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| 重连 | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| 取消订阅 | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| 启动器 | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [报告控制循环完成](LAUNCHER.zhCN.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| 日志 | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| 关闭 | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

模块名称、MQTT 客户端和日志共用一个 ID。直接运行时只需设置 .NET 的 `ClientId` 或 C 的 `client_id`。如果在启动器中注册为 `Camera`，从启动器运行时，代理和日志也会显示 `Camera`。每个并发连接都需要唯一的 ID。

<details>
<summary>查看细节</summary>

**连接**

- .NET · 等待连接成功后再订阅。
- C · 成功表示已受理异步连接。请等待连接回调。初始订阅使用 QoS 0 并排除自身发布。

**订阅**

- .NET · 可以传入一个或多个过滤器。`+` 匹配一层，`#` 匹配其余层级。
- C · QoS 取值 0–2。先查数量，再传数组和容量。数量增加时重试。在同一线程下次查询前复制名称。

**接收**

- .NET · 用完整主题名读取最新缓存值。值可能已过期。逐条处理时使用接收事件。
- C · 连接前注册。处理请求或保留标记时使用 handlers。在回调内复制数据。

**发布**

- .NET · 使用完整主题名发布。QoS 无法确认设备已执行指令。
- C · 字节数不含末尾的 NUL。成功表示发送请求已入队。

**请求**

- .NET · 在超时时间内等待对应的应答。同步方法 `Request` 会阻塞调用线程。
- C · 在回调外同步等待，超时以毫秒计，失败返回 `NULL`。同一线程下次请求前按返回的长度复制数据。

**应答**

- .NET · 订阅请求主题，将收到的原始消息传给应答方法。
- C · 仅在请求回调内使用传入的应答主题和票据。

**重连**

- .NET · 连接前启用，用 `TimeSpan` 设置间隔。
- C · 启用自动重连，或在首次尝试连接后手动重连。

**取消订阅**

- .NET · 取消一个或多个过滤器。
- C · 传入原过滤器，无需等待代理确认。

**启动器**

- .NET · 如果启动器提供了 ID，使用该 ID 管理模块生命周期。
- C · 用 host_run 管理生命周期。run_callback 用于底层绑定。

**日志**

- .NET · 注入日志记录器或使用模块自带的记录器。
- C · 记录级别、事件 ID 和 UTF-8 消息。回调可选。

**关闭**

- .NET · 断开连接并用 `using` 释放资源。
- C · 等待其他调用结束，在回调外释放一次。释放完成前保持回调数据有效。

C 的普通数字缓存最多保存 4,096 个主题。名称总长最多 1,048,576 字节。

需要启动和停止回调时调用 `rl2_module_host_run`，直接连接时使用 `rl2_mqtt_connect`。所有操作结束后用 `rl2_mqtt_destroy` 释放句柄。

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## 客户端使用说明

### 管理多个主题

订阅时 `+` 匹配一级，`#` 匹配剩余所有级别。读写使用完整主题名称。取消订阅不会清除缓存。

| 操作 | .NET |
| --- | --- |
| 订阅 | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| 读取最新值 (100 ms) | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| 列出缓存值 | `client.Topics.Snapshot(50, "equipment/axis/")` |
| 取消订阅 | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| 清除缓存值 | `client.Topics.Forget(topic);` |

<details>
<summary>查看细节</summary>

运行时订阅默认 QoS 1，并接收自己的消息。

可用 `isNoLocal: true` 或 C++ `rl2_mqtt_subscribe(client, filter, 1, 1)` 排除。

连接时的初始过滤器排除自身。

发布与回复默认 QoS 0，请求为 QoS 1。

在 `RealLinkModuleConfig` 中设置 `IsAutoReconnect = true`，C 中设置 `config.is_auto_reconnect = 1`。重连后会恢复订阅。断线期间可能丢失非保留消息，请检查采样时间。

</details>

<a id="payload-size"></a>

### 载荷大小

MQTT 剩余长度上限为 268,435,455 字节，需减去主题等可变报头。

代理或客户端可设置更小限制。

.NET 字符串用 UTF-8 编码，`byte[]` 原样传输，其余值序列化为 JSON。

普通 .NET 缓存最多 2,048 个主题，每个 16 KiB。

超限后旧值保持不变。

大消息请在回调中读取，若要保留二进制数据请复制 `Payload`。

Sampled 主题仅接受 1–64 个 ASCII 字节的有限 JSON 数值。

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## 同时使用 Sampled 和 MQTT 直接发布

只需一个 `RealLinkSampledClient`。将数值输出登记到 `writeTopics`，命令登记到 `directPublishTopics`。在循环外发布命令。

自定义模块时，向 `RealLinkClient` 的构造函数传入 `RealLinkModuleConfig`。使用 Sampled 时，向 `RealLinkSampledClient` 传入 `RealLinkSampledModuleConfig`。两者均在启动时连接。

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

// 在控制循环之外的工作线程上执行
await machine.PublishAsync("equipment/controller/state", "online");

// 在控制循环中
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

将循环外直接发布的主题列入 `directPublishTopics`。未注册的输出会被拒绝，不发送消息。请求和应答不受此列表限制。请分别处理取消和通信异常。

输出写入本地后即返回。

后台按 `publishInterval` 发送最新有效值，中间值可能被覆盖。

每个主题只用一个写入者，传入有限 `double` 且关闭 Retain。

循环结束后再断开。

MQTT 不保证硬实时。

速度显示使用最新读数。为每个检测请求分配唯一 ID，按 ID 匹配响应，并在控制循环外等待响应。
