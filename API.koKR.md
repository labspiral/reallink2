# RealLink2 · .NET / Native C API

[English](API.md) · [简体中文](API.zhCN.md) · [日本語](API.jaJP.md) · [Deutsch](API.deDE.md) · [Tiếng Việt](API.viVN.md) · [Español](API.esES.md)

[README](README.koKR.md) · [Broker](BROKER.koKR.md) · [Launcher](LAUNCHER.koKR.md) · [Demos](DEMOS.koKR.md)

<a id="motion-topics"></a>

## X축 이동 명령을 보내고 진행 상황 확인하기

진행 상황은 여러 토픽으로 받으세요. 상태를 한 번만 물어볼 때는 [짧은 요청과 회신](#request-example)을 사용하세요.

브로커와 모의 장비 `CSharpServiceApp`을 실행하세요. `WinFormsApp`, `WpfApp`, `VbApp` 중 하나에서 **Connect → Subscribe**를 누르고 목표 위치를 `100`으로 둔 채 **Publish**를 누르세요. **Read**로 마지막 수신값을 확인할 수 있습니다. **Auto read**를 켜면 100ms마다 갱신됩니다. [모션 데모 따라 하기](DEMOS.koKR.md#motion-demo)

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

창을 닫을 때까지 `IMqtt` 객체 하나를 사용합니다. 한 번 연결하고 구독한 뒤, 버튼을 누를 때마다 새 명령을 발행합니다.

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

`SpiralLab.RealLink2` 패키지에 MQTTnet이 포함되어 있습니다. 클라이언트 앱을 배포할 때 `MQTTnet.dll`을 따로 복사할 필요가 없습니다.

`QualityOfServiceLevels`로 전달 수준을 고릅니다. `AtMostOnce`(0)는 수신 확인을 생략하고, `AtLeastOnce`(1)는 중복 전달될 수 있습니다. `ExactlyOnce`(2)는 각 MQTT 통신 구간에서 한 번만 전달합니다.

**Connect → Subscribe**

먼저 상태·위치·결과를 받을 세 토픽을 구독하세요. 이동할 때마다 새 `id`를 만듭니다. 새 구독자가 지난 명령을 다시 받지 않도록 명령에는 Retain을 끕니다.

연결과 해제를 로그로 남기려면 `ConnectAsync` 전에 두 이벤트를 등록하세요. 수신할 때는 `RealLinkMessageReceivedEventArgs`의 `ApplicationMessage`에서 토픽과 본문을 읽습니다.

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
// 이 앱에 저장된 이전 결과만 지웁니다.
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

QoS 1에서 발행이 성공하면 브로커가 명령을 받은 것입니다. 캐시에는 이전 결과가 남을 수 있으니 새 명령의 ID와 비교하세요.

**Read**

버튼을 누르거나 화면 타이머가 동작할 때 이 앱이 받아 둔 최신값을 읽습니다.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

`TryRead`로 화면을 갱신하는 사이에 중간 위치가 지나갈 수 있습니다. 도착한 메시지를 하나씩 처리하려면 `OnMessageReceivedAsync`를 사용하세요. C와 C++에서는 수신 콜백으로 JSON을 받고 `rl2_mqtt_try_read`로 최신 숫자를 읽습니다.

### 결과의 `id`와 `status` 확인하기

```json
{"id":"abc","status":"Completed","position":100}
```

그림에서는 ID를 `abc`로 줄였습니다. **Matched**는 마지막 명령과 결과의 ID가 같다는 뜻입니다. 이동 완료 여부는 `status`가 `Completed`인지 확인하세요.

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

## 검사 결과 한 건 보내기

A 검사대에서 부품 한 개가 검사를 통과했습니다. 이 결과를 화면에 띄워 볼까요?

**토픽**은 두 앱이 약속한 이름입니다. 보내는 쪽과 받는 쪽 모두 `demo/result`를 씁니다.

**페이로드**는 보낼 내용입니다. JSON은 값에 이름을 붙여 적는 방법입니다. `station`은 검사대 이름이고 `ok`는 합격이면 `true`, 불합격이면 `false`입니다.

```json
{"station":"A","ok":true}
```

### 코드 없이 먼저 해 보기

1. RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.
2. 테스트 클라이언트를 열고 연결합니다. `demo/result`를 구독합니다. 구독은 브로커에 이 이름의 메시지를 받겠다고 알리는 일입니다.
3. 다른 ID로 두 번째 클라이언트를 연결합니다. JSON을 고르고 위 내용을 `demo/result`에 발행합니다. 보존(Retain)은 꺼 둡니다.
4. 첫 번째 클라이언트에서 `A`와 `true`가 보이면 성공입니다. `true`를 `false`로 바꿔 다시 보내고 결과를 확인하세요.

> 아무것도 안 보이나요? 주소와 포트, 토픽의 대소문자를 확인하세요. 보존을 끄면 나중에 구독한 앱은 지난 메시지를 받지 못합니다. 먼저 구독하고 다시 보내세요.

## 어떤 기능이 필요한가요?

필요한 기능에 맞춰 설정 하나를 고르세요. 모든 클라이언트가 발행, 구독, 요청·응답, 로그 기록을 지원합니다. 화면이 있어도 없어도 선택 기준은 같습니다.

| 필요한 기능 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 통신과 로그 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + 시작·중지·리셋 처리 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · 위 기능과 로컬 최신 숫자값 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled는 등록한 토픽의 최신 숫자값을 로컬에 저장합니다. 백그라운드 작업자가 최신값을 발행합니다. 한 건씩 전달해야 하는 명령과 이벤트는 직접 발행하세요.

| 로컬 출력 | t < 10 ms | 다음 발행값 (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

연결 시점을 직접 정할 때는 `ConnectAsync`를 호출합니다. EXE에서 시작·중지·리셋 명령을 처리하려면 `ModuleHost.RunAsync`로 실행합니다.

- .NET · 고유한 `ClientId`를 지정합니다. 생성 시점에는 연결하지 않습니다.
- C / C++ · 설정을 0으로 초기화하고 반환값이 `NULL`인지 확인합니다. 프로세스와 DLL의 비트 수를 맞추세요.

<details>
<summary>자세히 알아보기</summary>

`RealLinkFactory.Create`로 만든 모든 클라이언트는 `IMqtt`를 제공합니다. `RealLinkClient`와 `RealLinkSampledClient`는 `IRealLinkModule`도 구현합니다. C에서도 `rl2_module_create`와 `rl2_module_sampled_create`에 MQTT가 포함됩니다. 반환된 핸들을 그대로 쓰면 되므로 `rl2_mqtt_create`를 따로 호출할 필요가 없습니다.

같은 Windows PC에서 공유메모리를 사용하려면 `IsUseSharedMemory` 또는 `is_use_shared_memory`를 켜세요. 기본 이름은 `reallink2`입니다. 응답 대기는 제어 주기 밖에서 처리하세요.

</details>

## 내 앱에서 보내기

연결을 마친 뒤 아래 두 예제 중 하나로 두 번째 클라이언트를 대신해 보세요.

### .NET

객체를 넘기면 자동으로 JSON이 됩니다. 이미 JSON 문자열이 있다면 `PayloadHelper.ParseJson(text)`로 읽으세요. 문자열만 넘기면 `text/plain`입니다. 문법이 틀리면 보내기 전에 `JsonException`이 발생합니다.

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>전체 코드로 실행하기 · .NET 10</summary>

시험용 브로커를 `127.0.0.1:1883`에서 시작하세요. 이 프로그램은 먼저 구독하고 직접 보낸 JSON을 다시 받아 출력합니다.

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

끝에 널 문자가 있는 UTF-8 문자열을 넘깁니다. DLL이 JSON을 검사한 뒤 끝의 널을 빼고 `application/json`으로 보냅니다. 반환값 `0`은 실패, `1`은 접수입니다.

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

이 예제의 끝 두 인수는 QoS `1`과 보존 끄기 `0`입니다. C 수신 함수에는 데이터 주소와 길이가 전달됩니다. 받은 길이만큼만 읽으세요. 나중에 쓸 데이터는 함수가 끝나기 전에 복사하세요.

`{"ok":true}`는 올바른 JSON입니다. `{ok:true}`는 이름에 큰따옴표가 빠져서 실패합니다. C 코드의 `\"`는 문자열 안에 큰따옴표를 넣는 방법입니다. 받는 쪽에는 큰따옴표만 보입니다.

QoS 1은 브로커에 수신 확인을 요청합니다. 같은 메시지가 두 번 도착할 수도 있습니다. 보존을 끄면 브로커는 나중에 구독할 사람을 위해 이 메시지를 저장하지 않습니다.

#### 구조체를 JSON으로 보내고 다시 읽기

필드 이름을 한 번만 등록하면 C와 C++에서 같은 표로 쓰고 읽을 수 있습니다. 구조체의 각 필드는 고정 크기 UTF-8 문자 배열, 정수, 실수, 불리언 중 하나로 지정하세요. 필드의 실제 형식과 맞아야 합니다. 포인터, 중첩 객체, 숫자 배열 등은 별도 JSON 파서로 처리하세요.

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

변환과 들여쓰기는 마지막 널을 제외한 바이트 수를 반환합니다. 출력에 `NULL, 0`을 넘겨 길이를 먼저 구한 뒤 한 바이트 더 준비하세요. 실패하면 `0`입니다. 읽을 때는 받은 바이트 수를 그대로 넘깁니다. 등록한 키가 모두 있고 값이 맞으면 `1`입니다. 그 밖의 키는 무시합니다. 실패하면 구조체의 기존 값이 유지됩니다.

이 함수들은 제어 루프 밖에서 호출하세요. 아래 dump는 화면에 보여 줄 복사본입니다. 키 순서와 숫자 표기가 원문과 달라질 수 있습니다.

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>전체 코드로 실행하기 · C17 / Windows</summary>

시험용 브로커를 `127.0.0.1:1883`에서 시작하세요. 이 프로그램은 먼저 구독하고 직접 보낸 JSON을 다시 받아 출력합니다.

C와 C++은 `reallink2_c.h` 하나로 같은 UTF-8 C API를 사용합니다. MSVC는 대상에 맞는 가져오기 라이브러리를 연결하고 C++Builder는 `GetProcAddress`로 함수를 불러옵니다.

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

Sampled에서 `demo/result`처럼 JSON을 보낼 토픽은 `directPublishTopics` 또는 `direct_publish_topics`에 등록하고 루프 밖에서 발행하세요. `writeTopics`와 `write_topics`에는 숫자만 씁니다.

<a id="request-example"></a>

## 고급 · 짧은 질문에 답 하나 받기

한 번만 답을 받으면 되는 조회에는 `RequestAsync`를 씁니다. `CSharpWebApp`에서 `serviceApp/request`로 `{"operation":"GetStatus"}`를 보내면 `CSharpServiceApp`이 현재 상태를 알려줍니다. SDK가 요청과 회신을 짝지어 줍니다.

아래 `service`와 `client`는 브로커에 연결된 두 클라이언트입니다. 응답할 앱은 하나만 실행하세요.

`RequestAsync`는 `RealLinkMessage`를 반환합니다. 회신할 때는 받은 `e.ApplicationMessage`를 그대로 `ReplyAsync`에 넘겨야 요청 ID가 유지됩니다.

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

`await`로 회신을 기다리는 동안 화면은 계속 반응합니다. .NET의 `Request`와 C의 `rl2_mqtt_request`, `rl2_mqtt_request_json`은 호출한 스레드를 멈춥니다. 제어 루프와 수신 콜백에서는 회신을 기다리지 마세요. 시간이 초과되면 기한 내에 답을 받지 못한 것입니다. 이미 실행됐을 수 있으니 다시 보내기 전에 결과를 확인하세요.

콘솔 예제에서는 `cppApp/check`를 구독하는 `CppApp`을 먼저 실행하세요.

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

이 C 예제는 최대 2초 동안 기다립니다. 수신 콜백이나 제어 루프 밖에서 호출하세요. `NULL`이면 읽을 응답이 없습니다. `bytes`만큼만 읽고, 보관하려면 같은 스레드의 다음 요청 전에 복사하세요. 포인터는 직접 해제하지 마세요.

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

요청을 받은 콜백 안에서 답하세요. 받은 `response_topic`과 `ticket`을 그대로 넘겨야 어느 질문에 대한 답인지 알 수 있습니다.

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## `IMqtt.TryRead`는 어떤 값을 돌려주나요?

세 가지 .NET 클라이언트 모두 `TryRead`를 지원합니다. 브로커에 묻지 않고 이 앱이 메모리에 저장한 값을 즉시 읽습니다.

**`RealLinkClient`와 `RealLinkMqttClient`** · `SubscribeAsync`로 새 토픽을 구독해도 첫 발행이나 보존 메시지를 받기 전에는 `false`입니다. `motion/x/position`에 `25 → 60 → 100`을 차례로 받았다면 그 토픽 이름으로 읽을 때 `true`를 반환하고 `TopicValue.Text`에는 `"100"`이 들어 있습니다. `ReceivedAt`은 이 앱이 받은 시각(UTC), `IsRetained`는 수신 메시지의 Retain 표시입니다.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

연결이 끊기거나 구독을 해제해도 이전 값이 남을 수 있습니다. 일반 캐시는 최대 2,048개 토픽을 저장합니다. 16 KiB를 넘는 페이로드는 건너뛰므로 직전 값이 보일 수 있습니다. 요청과 회신은 이 캐시에 저장하지 않습니다.

**`RealLinkSampledClient`** · `readTopics` / `read_topics`에 등록한 입력은 자동 구독합니다. 현재 연결에서 받은 유한한 숫자만 저장하며 보존 메시지는 건너뜁니다. 유효한 샘플을 받기 전에는 두 방식 모두 `false`입니다. 나머지 토픽은 일반 캐시에서 읽습니다. `TopicValue.Text`에는 숫자를 문자열로 담고 `IsRetained`는 `false`입니다.

숫자를 읽을 때는 `maxAge`로 받은 지 얼마나 지난 값까지 쓸지 정합니다. 아래 예제는 250ms 이내에 받은 64바이트 이하의 유한한 JSON 숫자 하나만 읽습니다. 더 오래된 값이나 JSON 문자열 `"100"`, JSON 객체라면 `false`입니다.

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## Sampled로 최신 숫자값 읽고 쓰기

예제의 작업자는 10ms마다 출력을 확인합니다. 그 사이에 1, 2, 3을 쓰면 3만 발행 대상입니다. 마지막으로 쓴 뒤 150ms가 지난 미전송 값은 버립니다. 두 설정은 제어 주기를 결정하지 않습니다.

- `writeTopics` / `write_topics`에는 토픽별로 유한한 숫자 하나를 저장합니다. `true` 또는 `1`은 로컬 저장 성공을 뜻합니다. Retain은 끄세요. 작업자가 발행하기 전에 값이 바뀌면 중간값은 생략될 수 있습니다. 연결 끊김·쓰기 경합·잘못된 샘플은 `false` 또는 `0`을 반환합니다.
- 루프 밖에서 일반 MQTT로 발행할 토픽은 `directPublishTopics` / `direct_publish_topics`에 지정하세요. 어느 출력 목록에도 없는 토픽은 전송 없이 거부합니다. 요청과 응답은 출력 목록과 무관합니다. 취소와 통신 오류는 예외로 처리하세요.

<details>
<summary>자세히 알아보기 · .NET / C</summary>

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

## 필요한 함수 찾기

| 목적 | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| 연결 | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| 구독 | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| 수신 | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| 숫자 읽기 | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| 발행 | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| 숫자 발행 | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| JSON 보내기 | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| 구조체를 JSON으로 보내고 다시 읽기 | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| 보기 좋게 들여쓰기 | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| JSON으로 묻기 | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| JSON으로 답하기 | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| 요청 | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| 응답 | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| 재연결 | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| 구독 해제 | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| 런처 | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [제어 주기 완료 보고](LAUNCHER.koKR.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| 로그 | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| 종료 | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

모듈 이름, MQTT 클라이언트 ID, 로그에 같은 ID를 씁니다. 직접 실행할 때 쓸 ID는 .NET의 `ClientId` 또는 C의 `client_id`에 한 번만 지정하세요. 런처에 `Camera`로 등록하고 실행하면 브로커와 로그에도 `Camera`로 표시됩니다. 동시에 연결할 프로그램마다 서로 다른 ID를 쓰세요.

<details>
<summary>자세히 알아보기</summary>

**연결**

- .NET · 연결이 완료되면 구독합니다.
- C · 성공은 비동기 연결 요청 접수를 뜻합니다. 연결 콜백을 기다리세요. 초기 필터는 QoS 0이며 자기 발행을 제외합니다.

**구독**

- .NET · 필터 하나 또는 목록을 전달합니다. `+`는 한 단계, `#`는 나머지 전체와 일치합니다.
- C · QoS는 0–2입니다. 먼저 개수를 조회한 뒤 배열과 용량을 전달합니다. 개수가 늘었으면 다시 조회하고 같은 스레드의 다음 조회 전까지 이름을 복사하세요.

**수신**

- .NET · 정확한 토픽으로 캐시의 최신값을 읽습니다. 이전 값일 수 있습니다. 개별 메시지는 수신 이벤트로 처리하세요.
- C · 연결 전에 등록합니다. 요청 수신이나 Retain 확인에는 handlers를 사용합니다. 데이터는 콜백 안에서 복사하세요.

**발행**

- .NET · 정확한 토픽으로 발행합니다. QoS만으로 장비 동작 완료를 확인할 수 없습니다.
- C · 문자열 끝의 널 문자를 제외한 바이트 수를 전달합니다. 성공은 전송 요청 접수를 뜻합니다.

**요청**

- .NET · 제한 시간 안에 해당 요청의 응답을 기다립니다. 동기 함수 `Request`는 호출 스레드를 차단합니다.
- C · 콜백 밖에서 동기로 대기합니다. 제한 시간은 ms, 실패는 `NULL`입니다. 같은 스레드의 다음 요청 전에 반환된 길이만큼 복사하세요.

**응답**

- .NET · 요청 토픽을 구독하고 수신한 원본 메시지를 응답 함수에 전달합니다.
- C · 요청 콜백 안에서만 전달받은 응답 토픽과 티켓을 사용합니다.

**재연결**

- .NET · 연결 전에 활성화하고 간격은 `TimeSpan`으로 지정합니다.
- C · 자동 재연결을 켜거나 최초 연결 시도 후 수동으로 재접속합니다.

**구독 해제**

- .NET · 필터 하나 또는 목록을 해제합니다.
- C · 구독할 때 사용한 필터를 전달합니다. 브로커 확인은 기다리지 않습니다.

**런처**

- .NET · 런처에서 받은 ID가 있으면 해당 ID로 모듈 수명 주기를 실행합니다.
- C · 모듈 수명 주기는 host_run을 사용합니다. run_callback은 저수준 바인딩용입니다.

**로그**

- .NET · 로거를 주입하거나 모듈의 기본 로거를 사용합니다.
- C · 레벨, 이벤트 ID, UTF-8 메시지를 기록합니다. 로그 콜백은 선택 사항입니다.

**종료**

- .NET · 연결을 끊고 `using`으로 자원을 해제합니다.
- C · 다른 호출이 끝난 뒤 콜백 밖에서 한 번 해제합니다. 해제가 끝날 때까지 콜백 데이터를 유지하세요.

C의 일반 숫자 저장 공간에는 최대 4,096개 토픽을 담습니다. 이름의 전체 길이는 1,048,576바이트까지입니다.

시작·중지 콜백을 쓰려면 `rl2_module_host_run`을 호출하세요. 직접 연결할 때는 `rl2_mqtt_connect`를 사용합니다. 모든 작업이 끝나면 `rl2_mqtt_destroy`로 핸들을 해제합니다.

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## 클라이언트 사용법

### 여러 토픽 관리

구독할 때 `+`는 한 단계, `#`는 그 아래 모든 단계를 뜻합니다. 발행과 읽기에는 **정확한 토픽 이름**을 사용합니다.

| 작업 | .NET 예시 |
| --- | --- |
| 실행 중 구독 추가 | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| 수신 후 100ms 이내인 숫자 읽기 | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| 이름이 일치하는 캐시 최대 50개 조회 | `client.Topics.Snapshot(50, "equipment/axis/")` |
| 구독 해제 | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| 캐시에서 값 삭제 | `client.Topics.Forget(topic);` |

<details>
<summary>자세히 알아보기</summary>

실행 중 구독은 기본 QoS 1이며 자기 메시지도 받습니다.

제외하려면 .NET은 `isNoLocal: true`, C++은 `rl2_mqtt_subscribe(client, filter, 1, 1)`를 사용하세요.

연결할 때 미리 지정한 필터는 자기 메시지를 제외합니다.

발행과 회신은 기본 QoS 0, 요청은 기본 QoS 1입니다.

회신 토픽은 생략하면 자동으로 만듭니다.

`RealLinkModuleConfig`에 `IsAutoReconnect = true`를, C에서는 `config.is_auto_reconnect = 1`을 지정하세요. 재연결하면 구독을 복원합니다. 중단 중 보존하지 않은 메시지는 누락될 수 있으므로 수신 시각을 확인하세요.

.NET에서 발행·요청·회신 모두 문자열은 UTF-8, `byte[]`는 원본 바이트, 그 외 값은 JSON으로 전송합니다.

</details>

<a id="payload-size"></a>

### 페이로드 크기

[MQTT 5 표준](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)의 Remaining Length 상한은 **268,435,455바이트**입니다.

이 값에서 토픽 이름, 패킷 식별자, 속성 등 가변 헤더 크기를 빼면 발행 가능한 페이로드 크기가 됩니다.

브로커나 클라이언트의 최대 패킷 설정에 따라 더 작을 수 있습니다.

텍스트는 UTF-8 인코딩 후, 객체는 JSON 직렬화 후의 바이트 수로 계산합니다.

| 구분 | 한도와 동작 |
| --- | --- |
| .NET 일반 토픽 캐시 | 토픽별 16 KiB까지 저장합니다. 초과하면 `TryRead`는 이전 값을 반환하거나 저장된 값이 없으면 `false`를 반환합니다. |
| Sampled 입출력 토픽 (.NET, C, C++) | 유한한 JSON 숫자 하나를 ASCII 1~64바이트로 표현합니다. |
| RealLink2 브로커 | 일반 미리보기 1 KiB, 관심 토픽 4 KiB, 상세 보기 최대 256 KiB입니다. 테스트 페이로드 입력란은 65,536자까지 받습니다. |

큰 텍스트 메시지는 수신 이벤트에서 원문을 읽으세요. 바이너리는 `e.ApplicationMessage.Payload`를 사용하고, 콜백이 끝난 뒤에도 필요하면 복사하세요.

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## Sampled와 MQTT 직접 발행 함께 사용하기

`RealLinkSampledClient` 하나로 처리할 수 있습니다. 숫자 출력은 `writeTopics`에, 명령은 `directPublishTopics`에 등록하세요. 명령은 루프 밖에서 발행합니다.

직접 모듈을 구현할 때는 `RealLinkClient`의 생성자에 `RealLinkModuleConfig`를 전달하세요. Sampled가 필요하면 `RealLinkSampledClient`에 `RealLinkSampledModuleConfig`를 전달합니다. 둘 다 시작할 때 연결합니다.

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

// 제어 주기 밖의 작업 스레드에서
await machine.PublishAsync("equipment/controller/state", "online");

// 제어 주기 안에서
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

루프 밖에서 일반 MQTT로 발행할 토픽은 `directPublishTopics`에 지정하세요. 어느 출력 목록에도 없는 토픽은 전송 없이 거부합니다. 요청과 응답은 출력 목록과 무관합니다. 취소와 통신 오류는 예외로 처리하세요.

- **입력** — `ConnectAsync`가 입력 토픽을 자동 구독합니다. `fresh`가 참일 때만 `speed`를 사용하세요. 보존 메시지는 건너뛰며 토픽마다 수신 시각이 다릅니다.
- **출력** — `PublishAsync`는 등록한 Sampled 출력의 경우 로컬 저장에 성공하면 `true`, 미등록 출력이면 `false`를 반환합니다.
  - 작업자가 유효한 최신값을 발행하므로 중간값은 생략될 수 있습니다.
  - 토픽마다 한 곳에서만 유한한 `double` 값을 쓰세요.
  - Sampled 출력은 보존하지 않습니다.
- **제어 루프** — 제어 루프가 끝날 때까지 연결을 유지하세요.
  - `publishInterval`은 백그라운드 발행 간격입니다.
  - MQTT는 제어 주기 준수를 보장하지 않습니다.
  - 속도 표시에는 최신값을 사용하세요.
  - 검사 명령은 요청마다 고유 ID를 넣어 응답과 대조하고, 응답 대기는 제어 루프 밖에서 처리하세요.
