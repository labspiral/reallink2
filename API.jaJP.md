# RealLink2 · .NET / Native C API

[English](API.md) · [한국어](API.koKR.md) · [简体中文](API.zhCN.md) · [Deutsch](API.deDE.md) · [Tiếng Việt](API.viVN.md) · [Español](API.esES.md)

[README](README.jaJP.md) · [Broker](BROKER.jaJP.md) · [Launcher](LAUNCHER.jaJP.md) · [Demos](DEMOS.jaJP.md)

<a id="motion-topics"></a>

## X 軸を動かして進み具合を確認する

進み具合は複数のトピックで受け取ります。状態を 1 回だけ確認する場合は、[短い問い合わせ](#request-example)を使います。

ブローカーとシミュレーター `CSharpServiceApp` を起動します。`WinFormsApp`、`WpfApp`、`VbApp` のいずれかで **Connect → Subscribe** を押し、目標位置を `100` のまま **Publish** を押します。**Read** で最後に受信した値を表示します。**Auto read** を有効にすると 100 ミリ秒ごとに更新します。 [モーションデモを試す](DEMOS.jaJP.md#motion-demo)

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

ウィンドウを閉じるまで 1 つの `IMqtt` を使います。最初に接続と購読を済ませ、ボタンを押すたびに新しい指令を送ります。

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

`SpiralLab.RealLink2` パッケージには MQTTnet が含まれます。クライアントの配布時に `MQTTnet.dll` を別途コピーする必要はありません。

`QualityOfServiceLevels` で配信レベルを選びます。`AtMostOnce`（0）は受信確認を省略し、`AtLeastOnce`（1）は重複する場合があります。`ExactlyOnce`（2）は MQTT の各通信区間で一度だけ配信します。

**Connect → Subscribe**

最初に状態、位置、結果の 3 トピックを購読します。移動ごとに新しい `id` を付けます。新しい購読者に古い指令が届かないように、指令の Retain は無効にします。

接続と切断を記録するには、`ConnectAsync` の前に両方のハンドラーを登録します。受信したトピックと本文は `RealLinkMessageReceivedEventArgs.ApplicationMessage` から読み取ります。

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
// このアプリのキャッシュから前回の結果だけを消します。
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

QoS 1 で送信が成功した時点でブローカーが指令を受け取っています。キャッシュには以前の結果が残ることがあるので、新しい指令の ID と照合します。

**Read**

ボタンを押したときや画面のタイマーが動いたときに、アプリが受信済みの最新値を読みます。

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

`TryRead` の間に途中の位置が抜けることがあります。受信したメッセージを 1 件ずつ処理するには `OnMessageReceivedAsync` を使います。C と C++ では JSON は受信コールバックで処理し、数値の最新値は `rl2_mqtt_try_read` で読みます。

### 結果の `id` と `status` を確認する

```json
{"id":"abc","status":"Completed","position":100}
```

図では ID を `abc` と略しています。**Matched** は最後の指令と結果の ID が一致したことを示します。移動が完了したかどうかは `status` が `Completed` かどうかで判断します。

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

## 検査結果を 1 件送る

A 工程のカメラで部品が合格しました。この結果を画面に表示してみましょう。

**トピック**は両方のアプリで決めた名前です。送る側も受ける側も `demo/result` を使います。

**ペイロード**は送る中身です。JSON では値に名前を付けます。`station` は検査場所です。`ok` は合格なら `true`、不合格なら `false` です。

```json
{"station":"A","ok":true}
```

### コードを書かずに試す

1. RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。
2. テストクライアントを開いて接続します。`demo/result` を購読し、この名前のメッセージを受け取りたいと伝えます。
3. 別の ID でもう一つのクライアントを接続します。JSON を選び、上の内容を `demo/result` に発行します。Retain はオフにします。
4. 最初のクライアントで `A` と `true` を確認します。`true` を `false` に変えて再送し、結果を見てください。

> 届かないときはアドレスとポート、トピックの大文字・小文字を確認します。Retain がオフだと購読前のメッセージは届きません。購読後にもう一度送ります。

## 必要な機能を選ぶ

必要な機能に合わせて設定を一つ選びます。どのクライアントも配信、購読、要求と応答、ログ記録に対応します。画面の有無にかかわらず選び方は同じです。

| 必要な機能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信とログ | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + 起動・停止・リセット処理 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · 上記の処理と最新数値のローカル保存 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled は登録したトピックの最新数値をローカルに保持し、バックグラウンドで配信します。一件ずつ届ける指令やイベントは直接配信します。

| ローカル出力 | t < 10 ms | 次の配信値 (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

接続のタイミングを自分で決める場合は `ConnectAsync` を呼びます。EXE で起動・停止・リセットを処理する場合は `ModuleHost.RunAsync` で実行します。

- .NET · 一意の `ClientId` を設定します。作成時点では未接続です。
- C / C++ · 設定をゼロ初期化し `NULL` を確認します。プロセスと DLL のビット数を合わせます。

<details>
<summary>詳しく見る</summary>

`RealLinkFactory.Create` は常に `IMqtt` を提供します。`RealLinkClient` と `RealLinkSampledClient` は `IRealLinkModule` も実装します。C の `rl2_module_create` と `rl2_module_sampled_create` は MQTT を含むため、`rl2_mqtt_create` を別に呼ばず、同じハンドルを使います。

同じ Windows PC で共有メモリを使うには `IsUseSharedMemory` または `is_use_shared_memory` を有効にします。既定名は `reallink2` です。応答待ちは制御周期の外で行います。

</details>

## 自分のアプリから送る

接続後、2 台目の代わりに次のどちらかを使います。

### .NET

オブジェクトは自動で JSON になります。JSON の文字列は `PayloadHelper.ParseJson(text)` で読みます。文字列のまま渡すと `text/plain` です。書式が不正なら送信前に `JsonException` が発生します。

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>コード全体を実行する · .NET 10</summary>

`127.0.0.1:1883` でテスト用ブローカーを起動します。先に購読し、自分で送った JSON を受け取って表示します。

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

末尾がゼロの UTF-8 文字列を渡します。DLL が JSON を確認し、末尾のゼロを除いて `application/json` で送ります。`0` は失敗、`1` は受付です。

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

末尾の 2 引数は QoS `1` と Retain オフの `0` です。C のコールバックはポインターと長さを受け取ります。その長さだけ読み、保存する場合は戻る前にコピーします。

`{"ok":true}` は正しい JSON です。`{ok:true}` は名前を二重引用符で囲んでいないため失敗します。C の `\"` は文字列中の二重引用符を表します。相手には引用符だけが届きます。

QoS 1 ではブローカーに受信確認を求めます。同じメッセージが 2 回届くことがあります。Retain をオフにすると、後から購読する人のためにこのメッセージを保存しません。

#### 構造体と JSON を相互変換する

各フィールドを一度登録すれば C と C++ で同じ対応表を使えます。固定長の UTF-8 文字配列、整数、浮動小数点数、真偽値を実際の型に合わせます。ポインター、入れ子のオブジェクトや数値配列には別の JSON パーサーを使います。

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

変換と整形は末尾のゼロを除いたバイト数を返します。出力に `NULL, 0` を指定して長さを調べ、1 バイト多く確保します。失敗は `0` です。復元には受信バイト数を渡します。登録したキーがそろい値が収まる場合に `1` を返します。ほかのキーは無視し、失敗時は構造体の値を保持します。

制御ループの外で呼び出します。以下の dump は表示用のコピーです。キーの順番や数値の表記が原文と異なる場合があります。

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>コード全体を実行する · C17 / Windows</summary>

`127.0.0.1:1883` でテスト用ブローカーを起動します。先に購読し、自分で送った JSON を受け取って表示します。

C と C++ は `reallink2_c.h` で同じ UTF-8 C API を使います。MSVC は対応するインポートライブラリをリンクし、C++Builder は `GetProcAddress` で関数を読み込みます。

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

Sampled で `demo/result` などの JSON トピックは `directPublishTopics` または `direct_publish_topics` に登録し、ループ外で送ります。`writeTopics` と `write_topics` は数値専用です。

<a id="request-example"></a>

## 応用 · 1 回の問い合わせで 1 件の応答を受け取る

応答が 1 件で済む問い合わせには `RequestAsync` を使います。`CSharpWebApp` から `serviceApp/request` に `{"operation":"GetStatus"}` を送ると、`CSharpServiceApp` が現在の状態を返します。SDK が要求と応答を対応付けます。

ここでは `service` と `client` は接続済みの別々のクライアントです。応答するアプリは 1 つだけ起動します。

`RequestAsync` は `RealLinkMessage` を返します。応答時に元の `e.ApplicationMessage` をそのまま `ReplyAsync` に渡すと、要求 ID が保持されます。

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

`await` で応答を待つ間も画面を操作できます。.NET の `Request` と C の `rl2_mqtt_request`、`rl2_mqtt_request_json` は呼び出し元のスレッドをブロックします。制御ループや受信コールバックでは応答を待たないでください。タイムアウトは期限内に応答が届かなかったことを示します。指令がすでに実行された可能性があるため、再送の前に結果を確認してください。

コンソールの例では、`cppApp/check` を購読する `CppApp` を先に起動します。

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

C の例では最長 2 秒待ちます。受信コールバックや制御ループの外で呼びます。`NULL` なら読める応答はありません。`bytes` バイトだけ読み、保存時は同じスレッドの次の要求までにコピーします。ポインターは解放しません。

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

要求のコールバック内で応答します。受け取った `response_topic` と `ticket` をそのまま使い、どの要求への返事かを示します。

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## `IMqtt.TryRead` は何を返しますか？

3 種類の .NET クライアントすべてで `TryRead` を使えます。ブローカーに問い合わせず、このアプリのメモリからすぐに値を読みます。

**`RealLinkClient` と `RealLinkMqttClient`** · `SubscribeAsync` で新しいトピックを購読しても、最初の発行または保持メッセージを受け取るまでは `false` です。`motion/x/position` で `25 → 60 → 100` の順に受信した後、正確なトピック名で読むと `true` が返り、`TopicValue.Text` は `"100"` になります。`ReceivedAt` はこのアプリの受信時刻（UTC）、`IsRetained` は受信メッセージの Retain フラグです。

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

切断や購読解除の後も古い値が残る場合があります。通常のキャッシュは最大 2,048 トピックを保持します。16 KiB を超えるペイロードは更新をスキップするため、前の値が返ることがあります。要求と応答はこのキャッシュに入りません。

**`RealLinkSampledClient`** · `readTopics` / `read_topics` の入力を自動購読します。現在の接続で受信した有限の数値だけを保存し、保持メッセージは無視します。有効なサンプルを受け取るまで、どちらの読み方でも `false` です。他のトピックでは通常のキャッシュを使います。 `TopicValue.Text` には数値が文字列で入り、`IsRetained` は `false` です。

`maxAge` で受信後の経過時間に上限を設けます。下の例では 250 ミリ秒以内に受信した、64 バイト以内の有限な JSON 数値を 1 つ読みます。古い値や JSON 文字列 `"100"`、JSON オブジェクトの場合は `false` が返ります。

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## Sampled で最新の数値を読み書きする

例では 10 ms ごとに出力を確認します。間に 1、2、3 を書くと 3 だけが対象です。150 ms を超えた未送信値は破棄します。制御周期とは独立しています。

- `writeTopics` / `write_topics` は有限の最新値だけを保存します。`true` または `1` はローカル保存成功を示します。Retain は無効にします。中間値は省略される場合があります。切断、競合、不正な値では `false` または `0` を返します。
- ループ外の通常発行は `directPublishTopics` / `direct_publish_topics` に登録します。未登録の出力は送信せず拒否します。要求と応答は別です。キャンセルと通信エラーを個別に処理します。

<details>
<summary>詳しく見る · .NET / C</summary>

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

## 関数を探す

| 目的 | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| 接続 | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| 購読 | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| 受信 | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| 数値の読み取り | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| 発行 | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| 数値の発行 | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| JSON を送る | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| 構造体と JSON を相互変換する | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| 表示用に整形する | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| JSON で要求 | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| JSON で応答 | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| 要求 | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| 応答 | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| 再接続 | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| 購読解除 | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| ランチャー | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [周期の完了報告](LAUNCHER.jaJP.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| ログ | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| 終了 | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

モジュール名、MQTT クライアント、ログに同じ ID を使います。単独起動用に .NET の `ClientId` または C の `client_id` を設定します。ランチャーに `Camera` として登録して起動すると、ブローカーとログにも `Camera` と表示されます。同時に接続するプログラムには別々の ID を指定してください。

<details>
<summary>詳しく見る</summary>

**接続**

- .NET · 接続完了後に購読します。
- C · 成功は非同期接続の受付です。接続コールバックを待ちます。初期購読は QoS 0 で自分の発行を除外します。

**購読**

- .NET · フィルターは単独または一覧で指定します。`+` は 1 階層、`#` は残りの階層に一致します。
- C · QoS は 0–2 です。件数を調べて配列と容量を渡し、増えたら再試行します。同じスレッドで次に照会する前に名前をコピーします。

**受信**

- .NET · 完全なトピック名で最新のキャッシュ値を読みます。古い場合があります。各メッセージはイベントで処理します。
- C · 接続前に登録します。要求や保留フラグには handlers を使います。データはコールバック内でコピーします。

**発行**

- .NET · 完全なトピック名で発行します。QoS だけでは機器の動作完了を確認できません。
- C · 末尾の NUL を除くバイト数を渡します。成功は送信受付を意味します。

**要求**

- .NET · 期限内に対応する応答を待ちます。同期版 `Request` は呼び出し元をブロックします。
- C · コールバック外で同期的に待ちます。期限は ms、失敗は `NULL` です。同じスレッドの次の要求前に返された長さだけコピーします。

**応答**

- .NET · 要求トピックを購読し、受信した元のメッセージを渡します。
- C · 応答トピックとチケットは要求コールバック内だけで使います。

**再接続**

- .NET · 接続前に有効にし、間隔を `TimeSpan` で指定します。
- C · 自動再接続を有効にするか、初回接続操作後に手動で再接続します。

**購読解除**

- .NET · 単独または複数のフィルターを解除します。
- C · 元のフィルターを指定します。ブローカーの確認は待ちません。

**ランチャー**

- .NET · ランチャーから ID を受け取った場合はその ID でモジュールを実行します。
- C · ライフサイクルには host_run を使います。run_callback は低レベルのバインディング用です。

**ログ**

- .NET · ロガーを注入するか、モジュールのロガーを使います。
- C · レベル、イベント ID、UTF-8 文字列を記録します。コールバックは任意です。

**終了**

- .NET · 切断して `using` で解放します。
- C · 他の呼び出しが終わってからコールバック外で一度だけ解放します。完了までコールバックのデータを保持します。

C の通常の数値キャッシュには最大 4,096 トピックが入ります。名前は合計 1,048,576 バイトまでです。

起動・停止のコールバックには `rl2_module_host_run`、直接接続には `rl2_mqtt_connect` を使います。すべての処理が終わったら `rl2_mqtt_destroy` でハンドルを解放します。

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## クライアントの使い方

### 複数トピックの管理

購読時の `+` は 1 階層、`#` は残りの全階層に一致します。読み書きには完全なトピック名を使います。購読解除後もキャッシュは残ります。

| 操作 | .NET |
| --- | --- |
| 購読 | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| 最新値の取得 (100 ms) | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| キャッシュ一覧 | `client.Topics.Snapshot(50, "equipment/axis/")` |
| 購読解除 | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| キャッシュから削除 | `client.Topics.Forget(topic);` |

<details>
<summary>詳しく見る</summary>

実行中の購読は既定で QoS 1、自分の発行も受信します。

除外には `isNoLocal: true` または C++ の `rl2_mqtt_subscribe(client, filter, 1, 1)` を使います。

接続時の初期フィルターは自身を除外します。

発行と応答は既定で QoS 0、要求は QoS 1 です。

`RealLinkModuleConfig` に `IsAutoReconnect = true` を設定します。

C では `config.is_auto_reconnect = 1` を使います。

再接続すると購読が復元されます。

切断中の非保持メッセージは欠落することがあるため受信時刻を確認してください。

</details>

<a id="payload-size"></a>

### ペイロードサイズ

MQTT の残り長の上限は 268,435,455 バイトです。

トピックなどの可変ヘッダーを差し引きます。

ブローカーやクライアントの制限が優先される場合があります。

.NET は文字列を UTF-8、`byte[]` をそのまま、その他を JSON で送ります。

通常の .NET キャッシュは 2,048 トピック、各 16 KiB までで、超過時は前の値が残ります。

大きなデータは受信時に読み、保持するバイナリは `Payload`からコピーします。

Sampled トピックは 1～64 ASCII バイトの有限 JSON 数値のみです。

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## Sampled と MQTT の直接配信を併用する

`RealLinkSampledClient` 一つで扱えます。数値出力は `writeTopics`、指令は `directPublishTopics` に登録し、指令はループ外で配信します。

独自のモジュールでは `RealLinkClient` に `RealLinkModuleConfig` を渡します。Sampled では `RealLinkSampledClient` に `RealLinkSampledModuleConfig` を渡します。どちらも起動時に接続します。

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

// 制御周期外のワーカースレッドで実行
await machine.PublishAsync("equipment/controller/state", "online");

// 制御周期内
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

ループ外の通常発行は `directPublishTopics` に登録します。未登録の出力は送信せず拒否します。要求と応答は別です。キャンセルと通信エラーを個別に処理します。

出力はローカル書き込みで完了します。

バックグラウンドで `publishInterval` ごとに最新の有効値を送るため、中間値は上書きされます。

トピックごとに書き手を 1 つとし、有限の `double` と Retain 無効を使います。

ループ終了後に切断します。

MQTT はハードリアルタイムを保証しません。

速度表示には最新値を使います。検査要求には一意の ID を付けて応答と照合し、応答待ちは制御ループの外で行います。
