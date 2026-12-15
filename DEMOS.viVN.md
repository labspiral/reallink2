# RealLink2 · Ví dụ

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [简体中文](DEMOS.zhCN.md) · [日本語](DEMOS.jaJP.md) · [Deutsch](DEMOS.deDE.md) · [Español](DEMOS.esES.md)

[README](README.viVN.md) · [.NET / Native C API](API.viVN.md)

Mô-đun là chương trình phụ trách một việc. Broker chuyển tin. Launcher khởi động và dừng chương trình.

## Bắt đầu tại đây

Chọn dự án khởi động trong Visual Studio. C và C++ dùng DLL và thư viện nhập từ `SpiralLab.RealLink2.CApi/lib/x64` hoặc `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp cần MFC cho v143.

Tải bộ cài chung cho RealLink2 Broker và Launcher trên Windows x64 từ [GitHub Releases](https://github.com/labspiral/reallink2/releases).

Server và Launcher đều được chọn mặc định.

Bỏ chọn thành phần không cần cài.

Cài .NET 10 Desktop Runtime và ASP.NET Core 10 Runtime (x64) trước.

Dùng mạng thử nghiệm cách ly vì broker cho phép kết nối TCP ẩn danh không mã hóa.

Biên dịch các ví dụ, rồi chọn `bin/<Debug|Release>/projects` làm thư mục gốc của các dự án trong phần cài đặt Launcher. Chọn `default` và tìm mô-đun.

Chọn các mô-đun cần đăng ký rồi nhấn **Lưu**. Để tìm tệp thực thi, chọn mô-đun trong danh sách rồi nhấn **Mở thư mục mô-đun**.

Xem cột MQTT để kiểm tra kết nối. Một chương trình đang chạy có thể vẫn chưa kết nối.

<details>
<summary>Các chương trình nằm ở đâu?</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/net9.0/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/net9.0/ModbusGatewayApp.exe
  modules/AdsGatewayApp/net9.0/AdsGatewayApp.exe
  modules/S7GatewayApp/net9.0/S7GatewayApp.exe
  modules/FinsGatewayApp/net9.0/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/net9.0/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/net9.0/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/net9.0/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  modules/CSharpServiceApp/net9.0-windows/CSharpServiceApp.exe
  modules/VbApp/net9.0-windows/VbApp.exe
  modules/CSharpWebApp/net9.0/CSharpWebApp.exe
  modules/WinFormsApp/net9.0-windows/WinFormsApp.exe
  modules/WpfApp/net9.0-windows/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

Hãy bắt đầu với [CApp](demos/CApp/main.c) hoặc [CppApp](demos/CppApp/CppApp.cpp). Xem hướng dẫn Launcher để so sánh các hàm khởi động, dừng và đặt lại. [Vòng đời mô-đun](LAUNCHER.viVN.md#native-modules)

Launcher quản lý các mô-đun đã đăng ký trong một danh sách. Kéo số thứ tự ở cột đầu tiên để thay đổi thứ tự khởi động.

Kéo cột đầu tiên để sắp xếp mô-đun trong một danh sách. Launcher khởi động các mục đã bật từ trên xuống và dừng theo thứ tự ngược lại, kể cả khi chọn nhiều mục. Đặt lại và gỡ lỗi cần `ModuleHost`.

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="demo-framework"></a>

## Chọn phiên bản .NET cho ví dụ

Gói máy khách và gói cổng kết nối hỗ trợ cả bốn phiên bản. Các ví dụ mặc định dùng .NET 9. Để đổi phiên bản, hãy mở PowerShell tại thư mục chứa `reallink2.sln`.

Trong Visual Studio, chọn phiên bản bên cạnh nút khởi chạy. Trên dòng lệnh, chọn phiên bản bằng `-f`. Với WinForms, WPF và dịch vụ Windows trên .NET 9, dùng `-f net9.0-windows`. SDK 10 trở lên còn cho phép chọn .NET 10.

| Nền tảng | `-f` | Ví dụ |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | Cả 14 ví dụ |
| .NET Framework 4.8.1 | `net481` | 13 ví dụ trừ CSharpWebApp |

### Biên dịch ví dụ dòng lệnh

Cài gói nhắm mục tiêu .NET Framework 4.8.1 trên Windows. `CSharpWebApp` dùng ASP.NET Core nên cần .NET 8, 9 hoặc 10.

```powershell
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

Khởi động broker tại `127.0.0.1:1883` rồi chạy `CSharpConsoleApp`. Dùng máy khách thử nghiệm đã kết nối để gửi số `12.5` đến `equipment/console/sequence/input`. Bạn sẽ thấy giá trị `25` trên `equipment/console/sequence/output`.

### Kiểm tra cấu hình khi chưa có PLC

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.` cho biết các tệp cấu hình và ánh xạ đã qua kiểm tra. Lệnh này không kết nối với thiết bị.

Trong Launcher, chọn `bin/Release/projects` làm thư mục gốc. Khi dò mô-đun, chọn một phiên bản cho mỗi mô-đun. Các ví dụ dùng .NET 9.

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## RealLink2 Broker · `127.0.0.1:1883`

Chạy từ thư mục gốc kho mã trong Developer PowerShell. Khi broker dừng, chọn Tạo mới để tạo dự án trống `demo` hoặc sao chép dự án có sẵn. Chọn dự án rồi chạy broker. Lần sau dùng lệnh thứ hai.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**Cài đặt → Chung → Ngôn ngữ → Lưu** · **Dự án → Chạy broker**

- **Máy khách mới A → Kết nối** → `test/#` → **Đăng ký**
- **Máy khách mới B → Kết nối** → `test/value` → `{"value":12.5}` → **Gửi**
- **A → Đã nhận** · **Theo dõi chủ đề → Dữ liệu**
- **Thoát máy chủ** → Broker sẽ dừng và tất cả máy khách sẽ bị ngắt kết nối.

<a id="native-json"></a>

## Thử gửi nhận JSON với C và C++

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.viVN.md)

1. Biên dịch `CApp` và `CppApp` với cùng cấu hình. Khởi động broker tại `127.0.0.1:1883`. Đăng ký `cApp/ready` và `cppApp/ready` trong máy khách thử nghiệm.
2. Chạy `CppApp.exe` trước. Mở cửa sổ lệnh thứ hai, vào thư mục chứa CApp và chạy lệnh sau.

```powershell
.\CApp.exe --check-json
```

CApp gửi `{"id":7}` đến `cppApp/check`. CppApp trả lời trong hàm nhận. CApp đợi tối đa hai giây trước khi bắt đầu vòng lặp. Nhấn Ctrl+C trong từng cửa sổ để dừng.

**RealLink2 Broker**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
{
  "ready": true
}
```

Mở [main.c](demos/CApp/main.c). Hai ứng dụng cùng dùng hai trường `from` và `value`. Dùng `rl2_mqtt_json_encode` để chuyển chúng thành JSON và `rl2_mqtt_json_decode` để đọc lại. CApp in phản hồi gốc trước, sau đó dùng `rl2_mqtt_json_dump` để hiển thị bản sao có thụt lề.

Với Sampled, đăng ký topic JSON như `cApp/ready` trong `directPublishTopics` hoặc `direct_publish_topics` và gửi ngoài vòng lặp. `writeTopics` và `write_topics` chỉ dùng cho số.

## [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/CppApp/CppApp.cpp)

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Chạy CppApp trước rồi chạy CSharpConsoleApp. C# gửi `b/test` khi bắt đầu. C++ trả nguyên yêu cầu trên `cppApp/request`, C# trả lời trên `consoleApp/request`.

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
```

### Thử Sampled với C, C++ và C#

Gửi 12.5 vào đầu vào và kiểm tra đầu ra là 25. Vòng lặp đọc giá trị tại máy, tác vụ nền gửi kết quả mới nhất.

| Ví dụ Sampled | Đọc số | Phát số |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Chạy CApp không có `--once`, CppApp hoặc CSharpConsoleApp. Đăng ký `equipment/+/sequence/output` rồi gửi `12.5` một lần đến đầu vào tương ứng, tắt Retain. Bạn sẽ nhận `25` nhiều lần cho đến khi mẫu cũ hơn 250 ms.

Sau mỗi lần xử lý mẫu, vòng lặp gọi `Sleep(1)` hoặc `Thread.Sleep(1)`. Chỉ luồng MQTT kiểm tra đầu ra mỗi 10 ms và có thể bỏ qua giá trị trung gian.

| Ví dụ | Đầu vào | Đầu ra |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

Gửi `4.5` đến `input2` và kiểm tra `9` ở `output2`. Đăng ký `equipment/+/sequence/+` để xem cả hai cặp.

Dùng tiền tố của từng ứng dụng. `run_cycle` (C/C++) và `RunCycleAsync` (C#) đọc ba mẫu số. `count` chỉ nhận số nguyên từ 0 đến 100. Hàm nhận MQTT xử lý giá trị logic JSON và văn bản UTF-8.

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

Đăng ký `equipment/+/sequence/cycleHz`. Mỗi mô-đun đang chạy gửi số chu kỳ chia cho số giây thực tế khoảng mỗi giây, kể cả khi không có đầu vào. Thời gian chờ đặt lại được loại trừ. Tần số tùy thuộc thời gian xử lý và lập lịch.

Để so sánh CApp, CppApp và CSharpConsoleApp, hãy chờ mỗi ứng dụng gửi ít nhất một lần. Tìm `equipment/+/sequence/cycleHz` trong trình môi giới rồi nhấn **+ Kết quả**. [Theo dõi](BROKER.viVN.md#watch-list) hiển thị một dòng cho mỗi ứng dụng. Con số này cho biết số vòng lặp mỗi giây và có thể khác số tin MQTT gửi mỗi giây.

## Ứng dụng khách trên Windows và web

Kết nối cả hai ứng dụng. Chọn **Write value** để ghi ở một cửa sổ và **Read value** để đọc ở cửa sổ kia. Chọn dòng nhật ký để xem JSON.

| Ví dụ | Thao tác |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp) ↔ [WpfApp](demos/WpfApp) | Trao đổi giá trị qua `a/test`. Kiểm tra phản hồi bằng **Request WPF** hoặc **Request WinForms**. |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | Kết nối MFCApp và WinFormsApp. Ghi giá trị vào `a/test` trong MFCApp, đọc lại trong WinFormsApp rồi chọn **Request WinForms** trong MFCApp để kiểm tra phản hồi. |
| [CSharpWebApp](demos/CSharpWebApp) | `http://127.0.0.1:5080` · Đăng ký `equipment/#`, gửi JSON rồi đọc bằng tên chủ đề chính xác. Chạy CSharpConsoleApp rồi nhấn **Send request** cho `consoleApp/request`. Ứng dụng web chờ `ReplyAsync` trong ba giây. Nếu hết thời gian, hãy kiểm tra nhật ký mô-đun trước khi thử lại vì chưa rõ yêu cầu đã được xử lý hay chưa. |
| [CSharpServiceApp](demos/CSharpServiceApp) | Chạy ở bảng điều khiển hoặc dịch vụ Windows và trả lời `serviceApp/request`. |
| [CppBuilderApp](demos/CppBuilderApp) | Mở `CppBuilderApp.cbproj` bằng C++Builder XE4 trở lên. Khi biên dịch cho Win32 hoặc Win64, DLL tương ứng được chép cạnh EXE. Kết nối, ghi và đọc `a/test`. Nhấn **Request Service** khi CSharpServiceApp đang chạy. |

```powershell
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## C · Python · VB.NET · Delphi

Đăng ký `equipment/demo/+/speed` trong máy khách thử nghiệm. Mỗi ví dụ gửi số JSON `12.5` với QoS 1, không lưu giữ rồi đọc lại. Đối số đầu tiên đặt cổng.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Ví dụ | Thành phần |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/PythonApp/reallink.py) |
| [VbApp](demos/VbApp/Form1.vb) | WinForms · Connect → Write value → Read value · 12.5 mm/s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/DelphiApp/RealLink2.pas) |

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0-windows --project demos/VbApp
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## Khi nào nên dùng Retain

Dùng `RETAIN=0` khi gửi các giá trị đo định kỳ. Dùng `RETAIN=1` cho trạng thái mà người đăng ký mới cần biết ngay, chẳng hạn như chế độ vận hành hiện tại.

<a id="module-template"></a>

## Tạo mô-đun .NET

Mở `reallink2.sln` bằng .NET 9 SDK và Visual Studio 2022 từ 17.12. Các ví dụ .NET trong `reallink2.sln` khôi phục `SpiralLab.RealLink2` từ NuGet.org. Để chạy cổng kết nối, hãy mở riêng tệp `.csproj` trong [thư mục gateway](https://github.com/labspiral/reallink2/tree/main/gateway). `SpiralLab.RealLink2.Gateway` cũng cài đặt gói máy khách. Mỗi tệp `.csproj` hoặc `.vbproj` chỉ định đường dẫn đầu ra và phiên bản gói. `Version="1.*"` chọn bản ổn định mới nhất của RealLink2 1.x.

Chạy các lệnh sau tại thư mục gốc của kho ví dụ để tạo dự án `SensorApp` từ mẫu NuGet.

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

Đăng ký `bin/publish/vision/SensorApp.exe` với ID `vision` và khởi động. Đăng ký nhận `inspection/vision/result` rồi gửi số `42.25` đến `inspection/vision/input`. Trong vòng năm giây, kiểm tra xem `fresh` trong kết quả JSON có bằng `true` không.

[Mô-đun EXE và DLL .NET](LAUNCHER.viVN.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[Nhật ký](LAUNCHER.viVN.md#module-logs) — Dùng `Microsoft.Extensions.Logging` và `client.Logger.LogInformation("Ready {Topic}", topic)`.

Khi chạy độc lập, truyền `ILogger` cho `RealLinkFactory.Create(config, logger)`.

Với mã gốc, dùng `rl2_log`.

Ghi nhật ký ngoài vòng lặp điều khiển.

Xử lý `IOException` khi broker dừng trong lúc gửi.

Trạng thái nhận chưa xác định.

Khi kết nối lại, chỉ khôi phục đăng ký và không gửi lại lệnh.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Mô-đun tạo từ mẫu ghi lần gửi kết quả đầu tiên và mỗi lần đặt lại. Truyền `logger: logger` cho `GatewayHost.RunModuleAsync` để nhận thông tin chẩn đoán khi chạy cổng tùy chỉnh độc lập.

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.viVN.md#gateway-settings) — Ánh xạ dữ liệu TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC, Modbus TCP và OPC UA sang chủ đề MQTT và chạy máy chủ SECS/GEM thụ động. [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

Trong **Gateway → Thêm gateway**, chọn loại, nhập ID mô-đun duy nhất và chọn **Tích hợp** hoặc **EXE tùy chỉnh**.

Chọn EXE đã phát hành đúng loại.

Launcher truyền thư mục của phiên bản chạy làm đối số đầu tiên.

Kiểm tra cài đặt và chủ đề trên cả hai thẻ rồi lưu.

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.viVN.md) · [Modbus TCP](GATEWAY_MODBUS.viVN.md) · [OPC UA Client](GATEWAY_OPCUA.viVN.md) · [OPC UA Server](GATEWAY_OPCUASERVER.viVN.md) · [SECS/GEM](GATEWAY_SECSGEM.viVN.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.viVN.md) · [Siemens S7](GATEWAY_S7.viVN.md) · [Omron FINS/TCP](GATEWAY_FINS.viVN.md)

Để thử trên cùng máy, chọn bộ nhớ dùng chung trong Launcher và đặt tên trùng với broker, mặc định là `reallink2`. Khi chạy trực tiếp, bật `IsUseSharedMemory`. Dùng TCP giữa các phiên Windows. C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 Broker](BROKER.viVN.md)

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến.

## Ví dụ theo nền tảng

- MQTT 5 · `127.0.0.1:1883` · [Ví dụ](DEMOS.viVN.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- Chọn dự án khởi động trong Visual Studio. C và C++ dùng DLL và thư viện nhập từ `SpiralLab.RealLink2.CApi/lib/x64` hoặc `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp cần MFC cho v143.

<a id="platform-console"></a>

<details>
<summary>C# · Ứng dụng dòng lệnh (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "equipment/demo/csharp/speed";
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-csharp" });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        IMqtt mqtt = client;
        await client.StartAsync(timeout.Token);
        await mqtt.SubscribeAsync("equipment/demo/+/speed", cancellationToken: timeout.Token);
        await mqtt.PublishAsync(topic, 12.5, cancellationToken: timeout.Token);

        TopicValue sample;
        while (!mqtt.TryRead(topic, out sample))
            await Task.Delay(10, timeout.Token);

        Console.WriteLine(sample.Text);
        await client.StopAsync();
    }
}
```

</details>

<a id="platform-vb"></a>

<details>
<summary>VB.NET · WinForms</summary>

Mở Form1.vb trong trình thiết kế của Visual Studio. Nhấn Connect rồi nhấn Write value. Khi Received hiển thị 12.5, nhấn Read value để xem 12.5 mm/s. Hàm nhận MQTT đưa tin vào hàng đợi. Bộ hẹn giờ cập nhật danh sách mỗi 100 ms. Để thử Request WinForms, hãy kết nối WinFormsApp trước.

[Program.vb](demos/VbApp/Program.vb) · [Form1.vb](demos/VbApp/Form1.vb) · [Form1.Designer.vb](demos/VbApp/Form1.Designer.vb)

```vb
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports SpiralLab.RealLink2

Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim config As New RealLinkMqttConfig With {
            .ClientId = "VbApp",
            .IsAutoReconnect = True,
            .IsUseSharedMemory = False,
            .SubscribeTopics = New String() {"a/test", "vbApp/request"}
        }
        Using client As IMqtt = RealLinkFactory.Create(config)
            client.Logger.LogInformation("Opening VbApp")
            Using window As New Form1(client)
                Application.Run(window)
            End Using
        End Using
    End Sub
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

Mở [Form1.cs](demos/WinFormsApp/Form1.cs) trong trình thiết kế Visual Studio. Hàm khởi tạo không tham số chỉ tạo giao diện. Main truyền IMqtt khi chạy. Nhấn Connect rồi Write value. Khi nhận a/test, nhấn Read value để xem giá trị 42.

Trong Form1.cs, hàm gọi lại MQTT lưu bản xem trước vào hàng đợi riêng của cửa sổ. Windows Forms Timer hiển thị tối đa 32 mục mỗi 100 ms. Yêu cầu được trả lời ngay, không chờ màn hình cập nhật. Đoạn mã sau trích các lệnh chính.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public Form1()
{
    InitializeComponent();
}

public Form1(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, EventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

[Form1.Designer.cs](demos/WinFormsApp/Form1.Designer.cs) · [DemoLogEntry.cs](demos/Shared/DemoLogEntry.cs)

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

Mở [MainWindow.xaml](demos/WpfApp/MainWindow.xaml) trong trình thiết kế Visual Studio. Hàm khởi tạo không tham số chỉ tạo giao diện. Main truyền IMqtt khi chạy. Nhấn Connect rồi Write value. Khi nhận a/test, nhấn Read value để xem giá trị 42.

Trong [MainWindow.xaml.cs](demos/WpfApp/MainWindow.xaml.cs), hàm gọi lại MQTT lưu bản xem trước vào hàng đợi riêng của cửa sổ. DispatcherTimer hiển thị tối đa 32 mục mỗi 100 ms. Yêu cầu được trả lời ngay, không chờ màn hình cập nhật. Đoạn mã sau trích các lệnh chính.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public MainWindow()
{
    InitializeComponent();
}

public MainWindow(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, RoutedEventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Dịch vụ Windows · .NET Worker</summary>

Chạy khối đầu để khởi động dịch vụ, sau đó chạy khối thứ hai trong ứng dụng console .NET 9 khác. [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj) · [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

```csharp
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddWindowsService();
        builder.Services.AddHostedService<StatusWorker>();
        using var host = builder.Build();
        await host.RunAsync();
    }
}

public sealed class StatusWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-service", SubscribeTopics = new[] { "serviceApp/request" }, IsAutoReconnect = true });
        client.RequestReceivedAsync += e =>
            client.ReplyAsync(e.ApplicationMessage, new { ready = true });
        await ModuleHost.RunAsync(client, cancellationToken: stop);
    }
}
```

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        using var client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-hmi" });
        await client.ConnectAsync();
        var reply = await client.RequestAsync("serviceApp/request",
            new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
        Console.WriteLine(PayloadHelper.FromString(reply));
    }
}
```

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · Ứng dụng dòng lệnh</summary>

C và C++ cùng dùng API C UTF-8 trong `reallink2_c.h`. MSVC liên kết thư viện nhập tương ứng. C++Builder tải hàm bằng `GetProcAddress`. Dùng `rl2_module_host_run` để nhận lệnh khởi động và dừng, hoặc `rl2_mqtt_connect` để kết nối trực tiếp. Khi mọi thao tác kết thúc, giải phóng handle bằng `rl2_mqtt_destroy`. [CppApp](demos/CppApp/CppApp.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

static int start(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    return rl2_mqtt_connect(client);
}

static int stop(void *context)
{
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int online(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

int main()
{
    rl2_config config = {};
    config.client_id = "guide-cpp";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_module_create(&config);
    if (!client) return 1;
    rl2_module hooks = {};
    hooks.context = client;
    hooks.on_starting = start;
    hooks.on_stopping = stop;
    hooks.is_connected = online;
    rl2_module_info info = { "default", {0}, "Inspection", config.client_id };
    int ok = rl2_module_host_run(&hooks, &info, NULL);
    rl2_mqtt_destroy(client);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-mfc"></a>

<details>
<summary>MFC · C++</summary>

Đặt lớp sau trước `MFCApp` và thay `MainDialog` bằng `SpeedDialog` trong `InitInstance`. [MFCApp](demos/MFCApp/MFCApp.vcxproj) · [resource.h](demos/MFCApp/resource.h) · [DemoClient](demos/MFCApp/DemoClient.cpp) · [MFC v143](DEMOS.viVN.md)

```cpp
#include <afxwin.h>
#include <afxdialogex.h>
#include <atlconv.h>
#include "DemoClient.h"
#include "resource.h"

class SpeedDialog : public CDialogEx
{
    DemoClient client{ rl2_config{ "guide-mfc", "127.0.0.1", 1883, 0, nullptr, 1 } };
public:
    SpeedDialog() : CDialogEx(IDD_MFCAPP) {}

    BOOL OnInitDialog() override
    {
        CDialogEx::OnInitDialog();
        GetDlgItem(IDC_REQUEST_WINFORMS)->ShowWindow(SW_HIDE);
        SetTimer(1, 100, nullptr);
        return TRUE;
    }
    afx_msg void OnTimer(UINT_PTR)
    {
        const bool ready = client.is_connected();
        GetDlgItem(IDC_WRITE_VALUE)->EnableWindow(ready);
        GetDlgItem(IDC_DISCONNECT)->EnableWindow(ready);
        SetDlgItemText(IDC_CONNECTION, ready ? L"Connected" : L"Disconnected");
    }

    afx_msg void OnConnect()
    {
        if (!client.connect()) AfxMessageBox(L"connect failed");
    }

    afx_msg void OnWrite()
    {
        if (!client.WriteValue()) AfxMessageBox(L"Check connection");
    }

    afx_msg void OnRead()
    {
        CStringA value;
        if (client.TryReadValue(value))
            SetDlgItemText(IDC_PAYLOAD, CA2W(value, CP_UTF8));
        else
            SetDlgItemText(IDC_PAYLOAD, L"Waiting...");
    }

    afx_msg void OnDisconnect() { client.disconnect(); }
    DECLARE_MESSAGE_MAP()
};

BEGIN_MESSAGE_MAP(SpeedDialog, CDialogEx)
    ON_WM_TIMER()
    ON_BN_CLICKED(IDC_CONNECT, &SpeedDialog::OnConnect)
    ON_BN_CLICKED(IDC_WRITE_VALUE, &SpeedDialog::OnWrite)
    ON_BN_CLICKED(IDC_READ_VALUE, &SpeedDialog::OnRead)
    ON_BN_CLICKED(IDC_DISCONNECT, &SpeedDialog::OnDisconnect)
END_MESSAGE_MAP()
```

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

C và C++ cùng dùng API C UTF-8 trong `reallink2_c.h`. MSVC liên kết thư viện nhập tương ứng. C++Builder tải hàm bằng `GetProcAddress`. [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include "RealLinkApi.h"

bool check_dll(HMODULE dll)
{
    RealLinkApi api;
    if (!api.load(dll)) return false;
    rl2_config config = { 0 };
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = api.create(&config);
    if (!client) return false;
    api.destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Đợi hàm gọi lại báo kết nối rồi đăng ký. Sao chép dữ liệu trong hàm nhận và giữ các hàm gọi lại đến khi `rl2_mqtt_destroy` trả về. Ví dụ chờ 5 giây và trả mã khác 0 nếu thất bại. [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/CApp/main.c)

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "equipment/demo/c/speed";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "12.5", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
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

<a id="platform-python"></a>

<details>
<summary>Python 3 · ctypes</summary>

Đặt trong cùng thư mục · [main.py](demos/PythonApp/main.py) + [reallink.py](demos/PythonApp/reallink.py) · `SpiralLab.RealLink2.CApi/lib/x64` / `SpiralLab.RealLink2.CApi/lib/Win32`

```python
import json
import queue
from reallink import Client

topic = "equipment/demo/python/speed"
inbox = queue.Queue(maxsize=1)

def on_message(name, payload):
    if name == topic and not inbox.full():
        inbox.put_nowait(payload)

client = Client("guide-python", 1883, on_message)
try:
    client.connect()
    client.subscribe("equipment/demo/+/speed")
    client.publish(topic, json.dumps(12.5))
    print(json.loads(inbox.get(timeout=5)))
finally:
    client.close()
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

Đặt trong cùng thư mục · [DelphiApp.dpr](demos/DelphiApp/DelphiApp.dpr) + [RealLink2.pas](demos/DelphiApp/RealLink2.pas) + DLL.

Đợi hàm gọi lại báo kết nối rồi đăng ký.

Sao chép dữ liệu trong hàm nhận và giữ các hàm gọi lại đến khi `rl2_mqtt_destroy` trả về.

Ví dụ chờ 5 giây và trả mã khác 0 nếu thất bại.

```pascal
program SpeedDemo;
{$APPTYPE CONSOLE}
uses Winapi.Windows, System.SysUtils, RealLink2;

var
  Client: Pointer;
  Config: TRealLinkModuleConfig;
  Received: THandle;
  Topic, Speed: UTF8String;
  Sample: array[0..63] of AnsiChar;

procedure OnConnected(Context: Pointer); cdecl;
begin
  if rl2_mqtt_subscribe(Context, PAnsiChar(Topic), 1, 0) <> 0 then
    rl2_mqtt_publish(Context, PAnsiChar(Topic), PAnsiChar(Speed), Length(Speed), 1, 0);
end;

procedure OnMessage(Name: PAnsiChar; Data: Pointer; Bytes: Integer;
  Context: Pointer); cdecl;
begin
  if (Bytes <= 0) or (Bytes >= SizeOf(Sample)) then Exit;
  if WaitForSingleObject(Received, 0) = WAIT_OBJECT_0 then Exit;
  Move(Data^, Sample[0], Bytes);
  Sample[Bytes] := #0;
  SetEvent(Received);
end;

begin
  Topic := 'equipment/demo/delphi/speed';
  Speed := '12.5';
  Received := CreateEvent(nil, True, False, nil);
  if Received = 0 then RaiseLastOSError;
  try
    Config := Default(TRealLinkModuleConfig);
    Config.ClientId := 'guide-delphi';
    Config.IsAutoReconnect := 1;
    Client := rl2_module_create(@Config);
    if Client = nil then raise Exception.Create('Client unavailable');
    if rl2_mqtt_set_callbacks(Client, OnConnected, OnMessage, Client) = 0 then
      raise Exception.Create('Callback registration failed');
    if rl2_mqtt_connect(Client) = 0 then raise Exception.Create('Connect failed');
    if WaitForSingleObject(Received, 5000) <> WAIT_OBJECT_0 then
      raise Exception.Create('Receive timed out');
    Writeln(string(UTF8String(PAnsiChar(@Sample[0]))));
  finally
    if Client <> nil then rl2_mqtt_destroy(Client);
    CloseHandle(Received);
  end;
end.
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

Chạy trên trang do gateway cung cấp. Mã 404 nghĩa là chưa nhận giá trị. Ngắt kết nối ảnh hưởng mọi thẻ dùng chung gateway. [ASP.NET Core](demos/CSharpWebApp/Program.cs) · [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

```javascript
async function send(method, path, body) {
    const response = await fetch("/api/" + path, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error(await response.text());
}

async function readSpeed(topic) {
    const url = "/api/value?topic=" + encodeURIComponent(topic);
    for (let i = 0; i < 50; i++) {
        const response = await fetch(url, { cache: "no-store" });
        if (response.ok) return (await response.json()).text;
        if (response.status !== 404) throw new Error(await response.text());
        await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error("Receive timed out");
}

const topic = "equipment/demo/web/speed";
await send("POST", "connect");
try {
    await send("POST", "watch", { filters: [topic] });
    await send("POST", "publish", { topic, payload: 12.5 });
    console.log(await readSpeed(topic));
    await send("DELETE", "watch?filter=" + encodeURIComponent(topic));
} finally {
    await send("POST", "disconnect");
}
```

</details>
