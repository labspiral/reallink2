# RealLink2 · .NET / Native C API

[English](API.md) · [한국어](API.koKR.md) · [简体中文](API.zhCN.md) · [日本語](API.jaJP.md) · [Deutsch](API.deDE.md) · [Español](API.esES.md)

[README](README.viVN.md) · [Broker](BROKER.viVN.md) · [Launcher](LAUNCHER.viVN.md) · [Demos](DEMOS.viVN.md)

<a id="motion-topics"></a>

## Di chuyển trục X và theo dõi tiến độ

Dùng các chủ đề riêng để theo dõi tiến độ. Nếu chỉ cần xem trạng thái một lần, hãy dùng [truy vấn ngắn](#request-example).

Khởi động broker và trình mô phỏng `CSharpServiceApp`. Trong `WinFormsApp`, `WpfApp` hoặc `VbApp`, chọn **Connect → Subscribe**, giữ vị trí đích là `100` rồi chọn **Publish**. **Read** hiển thị các giá trị nhận gần nhất. **Auto read** cập nhật màn hình mỗi 100 ms. [Thử bản demo chuyển động](DEMOS.viVN.md#motion-demo)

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

Dùng cùng một đối tượng `IMqtt` cho đến khi đóng cửa sổ. Kết nối và đăng ký một lần, sau đó gửi một lệnh mới mỗi khi nhấn nút.

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

Gói `SpiralLab.RealLink2` đã tích hợp MQTTnet. Khi triển khai ứng dụng khách, bạn không cần sao chép riêng `MQTTnet.dll`.

Dùng `QualityOfServiceLevels` để chọn mức chuyển tin. `AtMostOnce` (0) bỏ qua xác nhận, `AtLeastOnce` (1) có thể chuyển tin trùng lặp và `ExactlyOnce` (2) chuyển tin đúng một lần trên mỗi chặng MQTT.

**Connect → Subscribe**

Đăng ký trước ba chủ đề nhận trạng thái, vị trí và kết quả. Mỗi lệnh di chuyển có một `id` mới. Tắt Retain khi gửi lệnh để ứng dụng mới đăng ký không nhận lại lệnh cũ.

Để ghi nhật ký kết nối và ngắt kết nối, hãy đăng ký cả hai hàm xử lý trước `ConnectAsync`. Đọc chủ đề và nội dung từ `RealLinkMessageReceivedEventArgs.ApplicationMessage`.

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
// Chỉ xóa kết quả trước trong bộ nhớ đệm của máy khách này.
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Với QoS 1, broker xác nhận đã nhận lệnh. Bộ nhớ đệm có thể vẫn chứa kết quả cũ. Hãy so sánh ID với lệnh mới.

**Read**

Khi nhấn nút hoặc khi bộ định giờ của giao diện chạy, hãy đọc giá trị mới nhất mà ứng dụng đã lưu.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

Giữa hai lần gọi `TryRead`, trục có thể đã đi qua nhiều vị trí. Dùng `OnMessageReceivedAsync` để xử lý từng tin nhắn nhận được. Trong C và C++, dùng hàm gọi lại khi nhận để xử lý JSON và `rl2_mqtt_try_read` để đọc số mới nhất.

### Kiểm tra `id` và `status` trong kết quả

```json
{"id":"abc","status":"Completed","position":100}
```

Sơ đồ viết tắt ID là `abc`. **Matched** cho biết ID của kết quả khớp với lệnh gần nhất. Kiểm tra thêm `status` có bằng `Completed` hay không để xác nhận trục đã di chuyển xong.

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

## Gửi một kết quả kiểm tra

Camera ở trạm A vừa kiểm tra một linh kiện. Hãy hiển thị kết quả đạt lên màn hình.

**Topic** là tên mà hai ứng dụng dùng chung. Cả hai dùng `demo/result`.

**Payload** là nội dung cần gửi. JSON đặt tên cho từng giá trị. `station` cho biết trạm kiểm tra. `ok` là `true` nếu đạt và `false` nếu không đạt.

```json
{"station":"A","ok":true}
```

### Thử trước khi viết mã

1. Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.
2. Mở một máy khách thử nghiệm và kết nối. Đăng ký `demo/result` để báo cho broker biết bạn muốn nhận tin nào.
3. Kết nối máy khách thứ hai với ID khác. Chọn JSON rồi gửi nội dung trên đến `demo/result`. Tắt Retain.
4. Máy khách đầu tiên sẽ hiện `A` và `true`. Đổi `true` thành `false` rồi gửi lại và xem kết quả.

> Chưa thấy tin? Kiểm tra địa chỉ, cổng và chữ hoa, chữ thường của topic. Khi tắt Retain, người đăng ký sau không nhận được tin cũ. Hãy đăng ký trước rồi gửi lại.

## Bạn cần chức năng nào?

Chọn một cấu hình theo chức năng cần dùng. Mọi máy khách đều hỗ trợ gửi, đăng ký nhận, yêu cầu, trả lời và ghi nhật ký. Cách chọn giống nhau dù có giao diện hay không.

| Chức năng | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT và nhật ký | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + xử lý khởi động, dừng và đặt lại | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · thêm mẫu số mới nhất tại máy | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled lưu số mới nhất của từng topic đã đăng ký tại máy. Tác vụ nền gửi giá trị đó. Hãy gửi trực tiếp các lệnh và sự kiện cần chuyển từng lần.

| Đầu ra cục bộ | t < 10 ms | Lần gửi tiếp theo (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

Gọi `ConnectAsync` khi muốn tự chọn thời điểm kết nối. Để EXE xử lý lệnh khởi động, dừng và đặt lại, hãy dùng `ModuleHost.RunAsync`.

- .NET · Đặt `ClientId` duy nhất. Máy khách chưa kết nối khi vừa tạo.
- C / C++ · Khởi tạo cấu hình bằng 0, kiểm tra kết quả `NULL`. DLL phải khớp kiến trúc tiến trình.

<details>
<summary>Xem chi tiết</summary>

`RealLinkFactory.Create` luôn cung cấp `IMqtt`. `RealLinkClient` và `RealLinkSampledClient` còn triển khai `IRealLinkModule`. Trong C, `rl2_module_create` và `rl2_module_sampled_create` đã có MQTT. Dùng lại cùng handle mà không gọi thêm `rl2_mqtt_create`.

Trên cùng máy Windows, bật `IsUseSharedMemory` hoặc `is_use_shared_memory`. Tên mặc định là `reallink2`. Chờ phản hồi bên ngoài chu kỳ điều khiển.

</details>

## Gửi từ ứng dụng của bạn

Sau khi kết nối, dùng một trong hai ví dụ dưới đây thay cho máy khách thứ hai.

### .NET

Đối tượng tự chuyển thành JSON. Nếu có sẵn văn bản JSON, dùng `PayloadHelper.ParseJson(text)`. Chuỗi thông thường được gửi dưới dạng `text/plain`. JSON sai cú pháp gây ra `JsonException` trước khi gửi.

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>Chạy ví dụ đầy đủ · .NET 10</summary>

Khởi động broker thử tại `127.0.0.1:1883`. Chương trình đăng ký trước rồi gửi và in JSON vừa nhận lại.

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

Truyền chuỗi UTF-8 kết thúc bằng byte 0. DLL kiểm tra JSON, bỏ byte cuối rồi gửi với kiểu `application/json`. `0` là thất bại, `1` là đã nhận để gửi.

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

Hai tham số cuối là QoS `1` và Retain `0`. Hàm nhận trong C có con trỏ và độ dài. Chỉ đọc đúng số byte đó. Sao chép trước khi hàm kết thúc nếu cần dùng sau.

`{"ok":true}` hợp lệ. `{ok:true}` sai vì tên thiếu dấu ngoặc kép. Trong C, `\"` cho phép đặt dấu ngoặc kép trong chuỗi. Bên nhận chỉ thấy dấu ngoặc kép.

Với QoS 1, broker xác nhận đã nhận tin. Một tin có thể đến hai lần. Khi tắt Retain, broker không giữ tin này cho người đăng ký sau.

#### Chuyển đổi giữa cấu trúc và JSON

Khai báo ánh xạ một lần cho cả C và C++. Dùng mảng ký tự UTF-8 có kích thước cố định, số nguyên, số thực hoặc giá trị logic. Chọn đúng kiểu của trường. Với con trỏ, đối tượng lồng nhau hay mảng số, hãy dùng bộ phân tích JSON riêng.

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

Hàm mã hóa và định dạng trả về số byte không tính ký tự kết thúc. Truyền `NULL, 0` để đo độ dài rồi cấp thêm một byte. Lỗi trả về `0`. Khi đọc, truyền đúng số byte đã nhận. Hàm trả về `1` khi đủ các khóa đã khai báo và giá trị phù hợp. Khóa khác bị bỏ qua. Nếu có lỗi, cấu trúc giữ nguyên giá trị.

Gọi các hàm này bên ngoài vòng điều khiển. Bản hiển thị có thể khác thứ tự khóa hoặc cách viết số.

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>Chạy ví dụ đầy đủ · C17 / Windows</summary>

Khởi động broker thử tại `127.0.0.1:1883`. Chương trình đăng ký trước rồi gửi và in JSON vừa nhận lại.

C và C++ cùng dùng API C UTF-8 trong `reallink2_c.h`. MSVC liên kết thư viện nhập tương ứng. C++Builder tải hàm bằng `GetProcAddress`.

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

Với Sampled, đăng ký topic JSON như `demo/result` trong `directPublishTopics` hoặc `direct_publish_topics` và gửi ngoài vòng lặp. `writeTopics` và `write_topics` chỉ dùng cho số.

<a id="request-example"></a>

## Nâng cao · Gửi một truy vấn ngắn và nhận một phản hồi

Dùng `RequestAsync` khi chỉ cần một phản hồi. Trong `CSharpWebApp`, gửi `{"operation":"GetStatus"}` đến `serviceApp/request`. `CSharpServiceApp` trả về trạng thái hiện tại. SDK ghép phản hồi với yêu cầu tương ứng.

Ở đây `service` và `client` là hai máy khách đã kết nối. Chỉ chạy một ứng dụng trả lời truy vấn.

`RequestAsync` trả về `RealLinkMessage`. Hãy chuyển nguyên `e.ApplicationMessage` cho `ReplyAsync` để giữ ID của yêu cầu.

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

Với `await`, giao diện vẫn hoạt động khi chờ phản hồi. `Request` trong .NET cùng với `rl2_mqtt_request` và `rl2_mqtt_request_json` trong C chặn luồng gọi. Không chờ phản hồi trong vòng lặp điều khiển hay hàm gọi lại khi nhận tin. Hết thời gian chờ nghĩa là phản hồi chưa đến đúng hạn. Lệnh có thể đã chạy nên hãy kiểm tra kết quả trước khi gửi lại.

Với các ví dụ chạy trong cửa sổ dòng lệnh, hãy khởi động `CppApp` trước để đăng ký `cppApp/check`.

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

Ví dụ C đợi tối đa 2 giây. Gọi bên ngoài hàm nhận tin và vòng điều khiển. `NULL` nghĩa là không có câu trả lời dùng được. Chỉ đọc `bytes` byte. Sao chép trước yêu cầu tiếp theo trên cùng luồng. Không giải phóng con trỏ.

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

Trả lời ngay trong hàm nhận yêu cầu. Dùng nguyên `response_topic` và `ticket` để khớp câu trả lời với yêu cầu.

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## `IMqtt.TryRead` trả về gì?

Cả ba máy khách .NET đều hỗ trợ `TryRead`. Hàm đọc ngay giá trị trong bộ nhớ của máy khách mà không gửi truy vấn đến broker.

**`RealLinkClient` và `RealLinkMqttClient`** · Sau khi đăng ký chủ đề mới bằng `SubscribeAsync`, hàm trả về `false` cho đến khi nhận được bản tin mới hoặc bản tin lưu giữ. Nếu `motion/x/position` lần lượt nhận `25 → 60 → 100`, khi đọc theo đúng tên chủ đề này, hàm trả về `true` và `TopicValue.Text` chứa `"100"`. `ReceivedAt` là thời điểm máy khách nhận tin theo UTC. `IsRetained` cho biết cờ Retain của bản tin nhận được.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

Sau khi ngắt kết nối hoặc hủy đăng ký, giá trị cũ có thể vẫn còn. Bộ nhớ đệm thông thường lưu tối đa 2.048 chủ đề. Dữ liệu lớn hơn 16 KiB không cập nhật bộ nhớ đệm, nên có thể bạn vẫn đọc được giá trị trước đó. Yêu cầu và phản hồi không được lưu ở đây.

**`RealLinkSampledClient`** · Máy khách tự đăng ký các đầu vào trong `readTopics` / `read_topics`. Các đầu vào này chỉ lưu số hữu hạn nhận qua kết nối hiện tại và bỏ qua bản tin lưu giữ. Cả hai cách đọc đều trả về `false` cho đến khi có mẫu hợp lệ. Các chủ đề khác dùng bộ nhớ đệm thông thường. `TopicValue.Text` chứa số dưới dạng văn bản và `IsRetained` là `false`.

`maxAge` giới hạn thời gian kể từ lúc nhận tại máy khách. Ví dụ chỉ nhận một số JSON hữu hạn dài tối đa 64 byte trong vòng 250 ms. Nếu dữ liệu quá cũ, là chuỗi JSON `"100"` hoặc đối tượng JSON, hàm trả về `false`.

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## Đọc và ghi giá trị mới nhất với Sampled

Ví dụ kiểm tra đầu ra mỗi 10 ms. Nếu ghi 1, 2 và 3 giữa hai lần kiểm tra thì chỉ giữ 3. Giá trị chưa gửi quá 150 ms bị loại bỏ. Các khoảng này không quy định chu kỳ điều khiển.

- `writeTopics` / `write_topics` lưu số hữu hạn mới nhất cho mỗi chủ đề. `true` hoặc `1` chỉ xác nhận đã lưu cục bộ. Tắt Retain. Giá trị trung gian có thể bị bỏ qua. Mất kết nối, ghi đồng thời hoặc mẫu không hợp lệ trả về `false` hoặc `0`.
- Đăng ký các chủ đề phát trực tiếp ngoài vòng lặp trong `directPublishTopics` / `direct_publish_topics`. Đầu ra chưa đăng ký bị từ chối mà không gửi. Yêu cầu và phản hồi độc lập với danh sách này. Xử lý riêng lỗi mạng và hủy thao tác.

<details>
<summary>Xem chi tiết · .NET / C</summary>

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

## Tìm hàm

| Tác vụ | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| Kết nối | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| Đăng ký | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| Nhận | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| Đọc số | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| Phát | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| Phát số | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| Gửi JSON | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| Chuyển đổi giữa cấu trúc và JSON | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| Định dạng để hiển thị | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| Hỏi bằng JSON | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| Trả lời bằng JSON | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| Yêu cầu | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| Phản hồi | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| Kết nối lại | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| Hủy đăng ký | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| Trình khởi chạy | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [Báo hoàn thành chu kỳ](LAUNCHER.viVN.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| Nhật ký | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| Đóng | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

Tên mô-đun, kết nối MQTT và nhật ký dùng chung một ID. Đặt `ClientId` trong .NET hoặc `client_id` trong C để chạy độc lập. Nếu đăng ký và chạy chương trình với ID `Camera` trong Launcher, broker và nhật ký cũng hiển thị `Camera`. Mỗi kết nối đồng thời cần một ID riêng.

<details>
<summary>Xem chi tiết</summary>

**Kết nối**

- .NET · Đợi kết nối thành công rồi đăng ký.
- C · Kết nối bất đồng bộ. Đợi hàm gọi lại báo kết nối. Bộ lọc ban đầu dùng QoS 0 và bỏ qua tin tự phát.

**Đăng ký**

- .NET · Truyền một bộ lọc hoặc danh sách. `+` khớp một cấp và `#` khớp các cấp còn lại.
- C · QoS 0–2. Đọc số lượng rồi truyền mảng và sức chứa. Thử lại nếu số lượng tăng. Sao chép tên trước lần truy vấn kế tiếp trên cùng luồng.

**Nhận**

- .NET · Dùng đúng tên chủ đề để đọc bộ nhớ đệm. Giá trị có thể đã cũ. Dùng sự kiện để xử lý từng tin.
- C · Đăng ký trước khi kết nối. Dùng handlers cho yêu cầu hoặc cờ lưu giữ. Sao chép dữ liệu trong hàm gọi lại.

**Phát**

- .NET · Phát đến chủ đề cụ thể. QoS không xác nhận thiết bị đã thực thi lệnh.
- C · Truyền số byte không tính NUL cuối chuỗi. Thành công nghĩa là đã xếp hàng gửi.

**Yêu cầu**

- .NET · Đợi phản hồi tương ứng trong thời hạn. `Request` chặn luồng gọi.
- C · Đợi đồng bộ bên ngoài hàm gọi lại. Thời hạn tính bằng ms. Lỗi trả về `NULL`. Sao chép đúng số byte trước yêu cầu tiếp theo trên cùng luồng.

**Phản hồi**

- .NET · Đăng ký chủ đề yêu cầu và truyền tin gốc khi trả lời.
- C · Chỉ dùng chủ đề phản hồi và vé trong hàm gọi lại của yêu cầu.

**Kết nối lại**

- .NET · Bật trước khi kết nối. Dùng `TimeSpan` cho khoảng thời gian.
- C · Bật tự động hoặc kết nối lại thủ công sau lần thử đầu tiên.

**Hủy đăng ký**

- .NET · Xóa một hoặc nhiều bộ lọc.
- C · Truyền bộ lọc ban đầu. Không đợi broker xác nhận.

**Trình khởi chạy**

- .NET · Dùng ID do trình khởi chạy cấp để quản lý vòng đời mô-đun nếu có.
- C · Dùng host_run cho vòng đời và run_callback cho liên kết cấp thấp.

**Nhật ký**

- .NET · Truyền bộ ghi hoặc dùng bộ ghi của mô-đun.
- C · Ghi mức, ID sự kiện và thông điệp UTF-8. Hàm gọi lại là tùy chọn.

**Đóng**

- .NET · Ngắt kết nối rồi giải phóng bằng `using`.
- C · Chờ các lệnh khác kết thúc rồi giải phóng một lần bên ngoài hàm gọi lại. Giữ dữ liệu đến khi hoàn tất.

Bộ nhớ đệm số của C lưu tối đa 4.096 topic. Tổng độ dài tên tối đa là 1.048.576 byte.

Dùng `rl2_module_host_run` để nhận lệnh khởi động và dừng, hoặc `rl2_mqtt_connect` để kết nối trực tiếp. Khi mọi thao tác kết thúc, giải phóng handle bằng `rl2_mqtt_destroy`.

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## Hướng dẫn sử dụng máy khách

### Quản lý nhiều chủ đề

Khi đăng ký, `+` khớp một cấp và `#` khớp mọi cấp còn lại. Đọc ghi bằng tên chính xác. Hủy đăng ký vẫn giữ dữ liệu đệm.

| Thao tác | .NET |
| --- | --- |
| Đăng ký | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Đọc giá trị mới nhất (100 ms) | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| Liệt kê bộ đệm | `client.Topics.Snapshot(50, "equipment/axis/")` |
| Hủy đăng ký | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Xóa giá trị đệm | `client.Topics.Forget(topic);` |

<details>
<summary>Xem chi tiết</summary>

Đăng ký lúc chạy mặc định QoS 1 và nhận cả bản tin của chính mình.

Để loại trừ, dùng `isNoLocal: true` hoặc `rl2_mqtt_subscribe(client, filter, 1, 1)` trong C++.

Bộ lọc lúc kết nối loại trừ bản tin của chính mình.

Gửi và trả lời mặc định QoS 0, yêu cầu QoS 1.

Đặt `IsAutoReconnect = true` trong `RealLinkModuleConfig` hoặc `config.is_auto_reconnect = 1` trong C. Đăng ký được khôi phục khi kết nối lại. Kiểm tra thời điểm nhận vì các tin không giữ lại có thể bị mất.

</details>

<a id="payload-size"></a>

### Kích thước dữ liệu

Độ dài còn lại của MQTT tối đa 268.435.455 byte, phải trừ phần đầu biến đổi gồm tên chủ đề.

Broker và máy khách có thể đặt giới hạn thấp hơn. .NET gửi chuỗi dạng UTF-8, giữ nguyên `byte[]` và chuyển giá trị khác sang JSON.

Bộ đệm .NET thường chứa tối đa 2.048 chủ đề, mỗi chủ đề 16 KiB.

Khi vượt giới hạn, giá trị cũ vẫn còn.

Đọc bản tin lớn trong hàm nhận, sao chép `Payload` nếu cần giữ dữ liệu nhị phân.

Topic Sampled nhận một số JSON hữu hạn dài 1–64 byte ASCII.

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## Kết hợp Sampled và gửi MQTT trực tiếp

Chỉ cần một `RealLinkSampledClient`. Đăng ký đầu ra số trong `writeTopics`, lệnh trong `directPublishTopics`. Gửi lệnh bên ngoài vòng lặp.

Truyền `RealLinkModuleConfig` cho hàm tạo của `RealLinkClient`. Với Sampled, dùng `RealLinkSampledClient` và `RealLinkSampledModuleConfig`. Cả hai kết nối khi khởi động.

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

// Trên luồng xử lý ngoài vòng lặp
await machine.PublishAsync("equipment/controller/state", "online");

// Trong vòng lặp điều khiển
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

Đăng ký các chủ đề phát trực tiếp ngoài vòng lặp trong `directPublishTopics`. Đầu ra chưa đăng ký bị từ chối mà không gửi. Yêu cầu và phản hồi độc lập với danh sách này. Xử lý riêng lỗi mạng và hủy thao tác.

Thao tác ghi hoàn tất tại bộ nhớ cục bộ.

Luồng nền gửi mẫu hợp lệ mới nhất theo `publishInterval` nên mẫu trung gian có thể bị ghi đè.

Dùng một bên ghi mỗi chủ đề, giá trị `double` hữu hạn và tắt Retain.

Chỉ ngắt sau khi vòng lặp dừng.

MQTT không bảo đảm thời gian thực cứng.

Dùng mẫu mới nhất để hiển thị tốc độ. Gán ID riêng cho mỗi yêu cầu kiểm tra để đối chiếu phản hồi. Chờ phản hồi bên ngoài vòng điều khiển.
