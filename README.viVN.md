# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Español](README.esES.md)

**RealLink2 là nền tảng truyền thông và quản lý mô-đun dành cho thiết bị sản xuất bán dẫn và màn hình.** Bạn có thể phát triển riêng từng phần điều khiển động cơ và cơ cấu chấp hành, giao diện vận hành (HMI), kiểm tra bằng thị giác máy và điều khiển laser. Các mô-đun viết bằng .NET, C hoặc C++ trên những nền tảng khác nhau đều trao đổi dữ liệu qua MQTT 5.

Ví dụ, một máy khắc mã nhận dạng lên từng tấm nền màn hình. Người vận hành có thể xem vị trí tấm nền, thời gian khắc, kết quả kiểm tra và số lượng đã sản xuất trên cùng một màn hình.

[![RealLink2 · MQTT](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)

[Broker](BROKER.viVN.md) · [Trình khởi chạy](LAUNCHER.viVN.md) · [Ví dụ](DEMOS.viVN.md) · [Lịch sử thay đổi](HISTORY.viVN.md) · [Giấy phép bên thứ ba](THIRDPARTY-LICENSE.viVN.md) · [Tạo mô-đun .NET](DEMOS.viVN.md#module-template) · [.NET / Native C API](API.viVN.md)

[Sổ tay lập trình viên](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.viVN.docx) · [Giới thiệu sản phẩm bằng tiếng Anh](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Giới thiệu sản phẩm bằng tiếng Hàn](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Điểm nổi bật

- **Triển khai và vận hành theo dự án.** Nhập thư mục phát hành của từng mô-đun vào Launcher, đặt thứ tự khởi động và kiểm tra kết nối. Nhật ký chung hiển thị cảnh báo và lỗi của các mô-đun theo thời gian.
- **[Gateway](GATEWAY.viVN.md)** — Dùng gateway tích hợp hoặc tự mở rộng để kết nối PLC và máy chủ nhà máy.
- Gửi đến nhiều máy khách cùng lúc, thêm hoặc xóa hàng loạt đăng ký khi đang chạy.
- Yêu cầu bất đồng bộ hoặc chờ đồng bộ có thời hạn. **Sampled** — Đọc và ghi giá trị số mới nhất tại máy. Tác vụ nền xử lý MQTT.
- QoS 0 / 1 / 2 · Retain · TCP_NODELAY

[MQTT](#mqtt) · [Bắt đầu nhanh](#start) · [Luồng bản tin MQTT](#flow) · [Sampled](API.viVN.md#sampled-loop) · [Ví dụ theo nền tảng](#examples)

## Năm mô-đun trong máy khắc mã lên tấm nền

Mô-đun điều khiển chuyển động đưa tấm nền vào vị trí. Mô-đun laser khắc mã. Mô-đun thị giác dùng camera để kiểm tra xem mã có đọc được không. Gateway đọc số lượng sản phẩm từ PLC. Bốn mô-đun gửi dữ liệu đến broker. Giao diện người dùng đăng ký các chủ đề cần hiển thị.

```mermaid
flowchart LR
    M["Điều khiển chuyển động"] -->|Vị trí| B["RealLink2 Broker"]
    L["Điều khiển laser"] -->|Kết quả khắc| B
    V["Kiểm tra thị giác"] -->|Kết quả kiểm tra| B
    PLC["PLC"] -->|D101| G["Gateway"]
    G -->|Số lượng| B
    B -->|Dữ liệu đã đăng ký| UI["Giao diện vận hành · HMI"]
```

Các chủ đề trong bảng đều bắt đầu bằng `equipment/eq01/`.

| Mô-đun | Chủ đề | Ví dụ |
| --- | --- | --- |
| Điều khiển chuyển động | `motion/X/position` | Gửi vị trí hiện tại của trục X theo mm. |
| Điều khiển laser | `laser/process/result` | Báo thời gian thực hiện công việc `L01` là 125 ms. |
| Kiểm tra thị giác | `vision/inspection/result` | Gửi kết quả `PASS` và số lỗi bằng 0 cho ảnh `F01`. |
| Gateway | `state/count` | Đọc số lượng 112 tấm từ thanh ghi `D101` của PLC rồi gửi lên broker. |
| Giao diện vận hành (HMI) | `motion/+/position` | Hiển thị vị trí trục X và Y chỉ với một lần đăng ký. |

Màn hình mới chỉ cần đăng ký cùng chủ đề mà không cần thay đổi bên gửi.

Bộ điều khiển tại chỗ xử lý chuyển động chính xác và liên động. Giá trị lưu trong bộ nhớ có thể đã cũ. Hãy kiểm tra tuổi của mẫu trước khi dùng.

## Bắt đầu với dự án mẫu

1. Tải bộ cài chung cho RealLink2 Broker và Launcher trên Windows x64 từ [GitHub Releases](https://github.com/labspiral/reallink2/releases). Cài .NET 10 Desktop Runtime và ASP.NET Core 10 Runtime (x64) trước. Giữ cả hai ứng dụng được chọn trong bộ cài.
2. Dùng .NET 9 SDK và Visual Studio 2022 từ 17.12 để biên dịch `reallink2.sln` ở chế độ Debug. SDK máy khách được tải từ NuGet.org.
3. Trong Broker, nhấn **Chạy broker**. Dùng mạng thử nghiệm riêng. Địa chỉ mặc định là `127.0.0.1:1883`.
4. Trong Launcher, mở **Cài đặt → Chung → Thư mục dự án** và chọn thư mục cha bên dưới. Đây là nơi chứa các dự án. Đừng chọn `default` hay `modules`. `bin\Debug\net9.0-windows\projects`
5. Chọn `default` rồi nhấn **Phát hiện mô-đun**. Kiểm tra đường dẫn và ID, chọn `CSharpConsoleApp`, lưu và nhấn **Khởi động thiết bị**.
6. Tìm `equipment/console/sequence/cycleHz` trong Broker. Khi giá trị thay đổi, ứng dụng console đang gửi dữ liệu.

```text
projects/
├── default/
│   ├── modules/
│   │   └── CSharpConsoleApp/CSharpConsoleApp.exe
│   ├── ui/
│   │   └── WinFormsApp/WinFormsApp.exe
│   ├── modules.json
│   ├── mqtt.json
│   ├── gateways/
│   └── logs/
└── RealLink1/
    └── modules/
```

Mỗi dự án lưu danh sách mô-đun và thứ tự khởi động trong `modules.json`. Launcher quét cả hai thư mục. Với ứng dụng kết nối thủ công, nhấn **Kết nối** sau khi khởi động để kết nối MQTT.

[MCP — Kiểm tra thiết bị bằng AI](MCP.viVN.md)

[Mô-đun EXE và DLL .NET](LAUNCHER.viVN.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

## Gửi một kết quả kiểm tra

Camera ở trạm A vừa kiểm tra một linh kiện. Hãy hiển thị kết quả đạt lên màn hình.

**Topic** là tên mà hai ứng dụng dùng chung. Cả hai dùng `demo/result`.

**Payload** là nội dung cần gửi. JSON đặt tên cho từng giá trị. `station` cho biết trạm kiểm tra. `ok` là `true` nếu đạt và `false` nếu không đạt.

```json
{"station":"A","ok":true}
```

1. Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.
2. Mở một máy khách thử nghiệm và kết nối. Đăng ký `demo/result` để báo cho broker biết bạn muốn nhận tin nào.
3. Kết nối máy khách thứ hai với ID khác. Chọn JSON rồi gửi nội dung trên đến `demo/result`. Tắt Retain.
4. Máy khách đầu tiên sẽ hiện `A` và `true`.
5. Trong trình môi giới, kéo dòng `demo/result` vào [Theo dõi](BROKER.viVN.md#watch-list). Đổi `ok` thành `false` rồi gửi lại. Giá trị vẫn cập nhật khi bạn tìm chủ đề khác.

### Gửi từ ứng dụng của bạn

Sau khi kết nối, dùng một trong hai ví dụ dưới đây thay cho máy khách thứ hai.

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[Thử trước khi viết mã](BROKER.viVN.md) · [.NET / Native C API](API.viVN.md) · [Thử gửi nhận JSON với C và C++](DEMOS.viVN.md#native-json)

## MQTT

Mỗi máy khách kết nối với broker.

Broker chuyển bản tin theo chủ đề nên bên gửi không cần biết địa chỉ bên nhận.

HMI đăng ký `equipment/axis/+/speed` và bộ ghi đăng ký `equipment/axis/#`.

Cả hai nhận số JSON `12.5` khi bộ điều khiển gửi tới `equipment/axis/0/speed`.

Thống nhất trước định dạng và đơn vị như mm/s.

QoS áp dụng cho từng kết nối.

Mức 0 là tối đa một lần, 1 là ít nhất một lần và có thể trùng, 2 là đúng một lần.

Dùng phản hồi để xác nhận thiết bị đã hoàn tất.

Retain giữ bản tin lưu giữ gần nhất của từng chủ đề cho bên đăng ký mới.

Dùng cho trạng thái, tắt với lệnh chạy một lần.

[MQTT](https://mqtt.org/) · [MQTT 5.0](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)

<a id="start"></a>

## Bạn cần chức năng nào?

Chọn một cấu hình theo chức năng cần dùng. Mọi máy khách đều hỗ trợ gửi, đăng ký nhận, yêu cầu, trả lời và ghi nhật ký. Cách chọn giống nhau dù có giao diện hay không.

| Chức năng | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT và nhật ký | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + xử lý khởi động, dừng và đặt lại | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · thêm mẫu số mới nhất tại máy | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Gọi `ConnectAsync` khi muốn tự chọn thời điểm kết nối. Để EXE xử lý lệnh khởi động, dừng và đặt lại, hãy dùng `ModuleHost.RunAsync`.

**Ví dụ máy khách** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## Giấy phép

Bạn có thể dùng miễn phí `SpiralLab.RealLink2` và `SpiralLab.RealLink2.Gateway` cho mục đích thương mại và phân phối lại miễn phí các DLL nguyên bản kèm ứng dụng hoàn chỉnh. Không được bán lại riêng hoặc sửa đổi các SDK. (NuGet · `SDK-LICENSE.txt`)

- Bạn cần mua giấy phép để sử dụng RealLink2 Broker cho mục đích thương mại.
- Nếu đã có khóa cấp phép SpiralLab.Sirius3 hợp lệ, bạn có thể dùng RealLink2 Broker miễn phí mà không cần mua thêm giấy phép.
- Email · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Nếu không có khóa cấp phép, broker hoạt động ở chế độ dùng thử trong 30 phút.

[Toàn văn thỏa thuận cấp phép broker](LICENSE.viVN.md)

## Bắt đầu nhanh

Khởi động broker MQTT 5 thử nghiệm tại `127.0.0.1:1883`.

Trong ứng dụng console .NET 8 trở lên, tham chiếu gói NuGet hoặc dự án `SpiralLab.RealLink2` rồi đặt mã sau trong `Program.cs`.

Dùng chủ đề chưa có giá trị lưu giữ và ID riêng cho mỗi máy khách.

[RealLink2 Broker](BROKER.viVN.md) · NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`

Ví dụ này dùng `RealLinkMqttConfig` để kết nối trực tiếp. Chọn chức năng qua cấu hình truyền cho `RealLinkFactory.Create(config)`.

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

Khi `PublishAsync` hoàn tất, bên nhận có thể vẫn chưa có dữ liệu. `TryRead` đọc bộ nhớ đệm cục bộ, trả về `false` nếu chưa có mẫu. Mẫu có thể đã cũ (dirty read). Kiểm tra `ReceivedAt` hoặc đặt tuổi tối đa.

[Quản lý nhiều chủ đề](API.viVN.md#topics) · [.NET / Native C API](API.viVN.md) · [Kích thước dữ liệu](API.viVN.md#payload-size) · [Sampled](API.viVN.md#sampled-loop)

<a id="flow"></a>

## Luồng bản tin MQTT

### Đăng ký · Gửi · Đọc giá trị mới nhất

```mermaid
sequenceDiagram
    participant A as Bên gửi
    participant M as Máy chủ MQTT
    participant B as Bên nhận
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: Cập nhật bộ đệm rồi gọi OnMessageReceivedAsync
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### Yêu cầu và phản hồi

```mermaid
sequenceDiagram
    participant A as Bên yêu cầu
    participant M as Máy chủ MQTT
    participant B as Bên trả lời
    B->>M: Đăng ký chủ đề yêu cầu
    A->>M: Đăng ký chủ đề trả lời nếu cần
    A->>M: RequestAsync / Request
    M->>B: Yêu cầu, chủ đề trả lời và dữ liệu tương quan
    B->>M: ReplyAsync / Reply
    M-->>A: Phản hồi với cùng dữ liệu tương quan
```

[RequestAsync / ReplyAsync](API.viVN.md#request-example)

## Môi trường hỗ trợ

| Thành phần | Môi trường hỗ trợ |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder | Windows Win32 / Win64x · DLL |
| [C](demos/CApp/main.c) · [Python](demos/PythonApp/main.py) · [Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 · `RealLinkClient` |
| Web | HTTP → ASP.NET Core → MQTT |

[Chọn phiên bản .NET cho ví dụ](DEMOS.viVN.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

<a id="examples"></a>

## Ví dụ theo nền tảng

- [C# · Ứng dụng dòng lệnh (.NET 8+)](DEMOS.viVN.md#platform-console) · [VB.NET · Ứng dụng dòng lệnh (.NET 8+)](DEMOS.viVN.md#platform-vb) · [WinForms · C#](DEMOS.viVN.md#platform-winforms)
- [WPF · C#](DEMOS.viVN.md#platform-wpf) · [Dịch vụ Windows · .NET Worker](DEMOS.viVN.md#platform-service) · [MSVC C++ · Ứng dụng dòng lệnh](DEMOS.viVN.md#platform-cpp)
- [MFC · C++](DEMOS.viVN.md#platform-mfc) · [C++Builder · VCL](DEMOS.viVN.md#platform-builder) · [C17 · Windows](DEMOS.viVN.md#platform-c)
- [Python 3 · ctypes](DEMOS.viVN.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.viVN.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.viVN.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). Bảo lưu mọi quyền.
