# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Español](README.esES.md)

**RealLink2 là nền tảng truyền thông và quản lý mô-đun dành cho thiết bị sản xuất bán dẫn và màn hình.** Bạn có thể phát triển riêng từng phần điều khiển động cơ và cơ cấu chấp hành, giao diện vận hành (HMI), kiểm tra bằng thị giác máy và điều khiển laser. Các mô-đun viết bằng .NET, C hoặc C++ trên những nền tảng khác nhau đều trao đổi dữ liệu qua MQTT 5.

[Sổ tay lập trình viên](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.viVN.docx) · [Giới thiệu sản phẩm bằng tiếng Anh](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Giới thiệu sản phẩm bằng tiếng Hàn](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Giới thiệu MQTT

MQTT chuyển tin theo tên. Tên gọi là **chủ đề**, còn dữ liệu là **nội dung**. Khi mô-đun chuyển động gửi `25.0` lên `motion/x/position`, cả màn hình vận hành và mô-đun ghi dữ liệu đã đăng ký chủ đề đó đều nhận được giá trị.

## Phát triển và kết nối mô-đun

Giao một nhiệm vụ cho mỗi mô-đun và thống nhất tên chủ đề cùng định dạng dữ liệu. HMI yêu cầu di chuyển. Bộ điều khiển kiểm tra điều kiện rồi ra lệnh cho trục. Camera báo kết quả kiểm tra và laser báo khi khắc xong.

| Chức năng | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT và nhật ký | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + xử lý khởi động, dừng và đặt lại | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · thêm mẫu số mới nhất tại máy | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.viVN.md) · [Ví dụ](DEMOS.viVN.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## Broker

Broker chuyển từng bản tin đến các mô-đun đã đăng ký chủ đề đó. Nhấp vào mũi tên trên [sơ đồ](BROKER.viVN.md#topology) để xem các chủ đề trên tuyến đó. Khi trục di chuyển chậm, hãy đối chiếu [thời gian phản hồi và lịch sử kết nối lại](BROKER.viVN.md#sessions). [Broker](BROKER.viVN.md)

<a href="https://github.com/user-attachments/assets/8f5c627a-f6ee-4b88-9951-3a7b894b8b75"><img src="https://github.com/user-attachments/assets/8f5c627a-f6ee-4b88-9951-3a7b894b8b75" width="690" alt="Biểu đồ xu hướng và chẩn đoán chủ đề"></a>

## Launcher

Trình khởi chạy bật các mô-đun đã chọn theo thứ tự trong danh sách dự án và dừng theo thứ tự ngược lại. Nhấp vào số trên dòng thời gian để xem từng sự kiện và mở bản ghi gần nhất. [Trình khởi chạy](LAUNCHER.viVN.md) · [MCP](MCP.viVN.md)

<a href="https://github.com/user-attachments/assets/68343573-2456-4660-a636-8713ca942c35"><img src="https://github.com/user-attachments/assets/68343573-2456-4660-a636-8713ca942c35" width="690" alt="Tình trạng vòng điều khiển"></a>

<a id="start"></a>

## Bắt đầu với giải pháp mẫu

1. Tải bộ cài chung cho RealLink2 Broker và Launcher trên Windows x64 từ [GitHub Releases](https://github.com/labspiral/reallink2/releases). Cài .NET 10 Desktop Runtime và ASP.NET Core 10 Runtime (x64) trước. Giữ cả hai ứng dụng được chọn trong bộ cài.
2. Dùng .NET 9 SDK và Visual Studio 2022 từ 17.12 để biên dịch [reallink2.sln](reallink2.sln) ở chế độ Debug. SDK máy khách được tải từ NuGet.org.
3. Trong Broker, nhấn **Chạy broker**. Dùng mạng thử nghiệm riêng. Địa chỉ mặc định là `127.0.0.1:1883`.
4. Trong Launcher, mở **Cài đặt → Chung → Thư mục dự án** và chọn thư mục cha bên dưới. Đây là nơi chứa các dự án. Đừng chọn `default` hay `modules`. `bin\Debug\projects`
5. Chọn `default` rồi nhấn **Phát hiện mô-đun**. Kiểm tra đường dẫn và ID, chọn `CSharpConsoleApp`, lưu và nhấn **Khởi động thiết bị**.
6. Tìm `equipment/console/sequence/cycleHz` trong Broker. Khi giá trị thay đổi, ứng dụng console đang gửi dữ liệu.

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## Ví dụ nâng cao

Biên dịch giải pháp trong thư mục mẫu và chọn dự án tương ứng trong Launcher. Mỗi trục chỉ đăng ký một phiên bản C# hoặc C++. [DEMOS](DEMOS.viVN.md#equipment-examples)

| Màn hình | Thiết bị mẫu |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="Xem lỗi từng chip và số lượng theo mã phân loại trên bản đồ wafer."></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>Xem lỗi từng chip và số lượng theo mã phân loại trên bản đồ wafer. |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="Chuyển wafer qua bộ căn chỉnh giữa hai cổng nạp."></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>Chuyển wafer qua bộ căn chỉnh giữa hai cổng nạp. |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="Theo dõi căn chỉnh, khắc và kiểm tra theo công thức."></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>Theo dõi căn chỉnh, khắc và kiểm tra theo công thức. |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="Phân loại sản phẩm đã kiểm tra trên băng tải."></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>Phân loại sản phẩm đã kiểm tra trên băng tải. |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="Khởi động từ máy chủ và xem trạng thái giao tiếp, điều khiển và xử lý GEM."></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>Khởi động từ máy chủ và xem trạng thái giao tiếp, điều khiển và xử lý GEM. |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="Màn hình GEM300 cho thấy wafer thứ nhất đã về FOUP01, wafer thứ hai đang được kiểm tra và wafer thứ ba đang chờ."></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>Theo dõi ba tấm wafer từ FOUP01 vào buồng kiểm tra rồi trở về đúng khe ban đầu. [GEM300](GATEWAY_GEM300.viVN.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="So sánh ảnh từ hai camera để tìm lỗi trên tấm nền."></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>So sánh ảnh từ hai camera để tìm lỗi trên tấm nền. |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="Đối chiếu thanh ghi Modbus TCP với áp suất mô phỏng."></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>Đối chiếu thanh ghi Modbus TCP với áp suất mô phỏng. |

## Luồng bản tin MQTT

Đăng ký chủ đề phản hồi trước. Dùng `PublishAsync` và `TryRead` khi một lệnh có nhiều lần cập nhật. Dùng `RequestAsync` và `ReplyAsync` cho truy vấn ngắn chỉ cần một câu trả lời.

```mermaid
sequenceDiagram
    participant H as WpfApp
    participant B as Broker
    participant M as CSharpServiceApp
    H->>B: SubscribeAsync motion/x/state, motion/x/position, motion/x/result
    M->>B: SubscribeAsync motion/x/cmd
    H->>B: PublishAsync motion/x/cmd · Move 100
    B->>M: motion/x/cmd
    M->>B: motion/x/state · Moving
    B->>H: Moving
    M->>B: motion/x/position · 25 → 60 → 100
    B->>H: 25 → 60 → 100
    M->>B: motion/x/state · Ready
    B->>H: Ready
    M->>B: motion/x/result
    B->>H: motion/x/result · Completed
```

## Môi trường hỗ trợ

| Thành phần | Môi trường hỗ trợ |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder XE4+ | Windows Win32 / Win64 · DLL |
| [C](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| Web | HTTP → ASP.NET Core → MQTT |

[Chọn phiên bản .NET cho ví dụ](DEMOS.viVN.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## Ví dụ theo nền tảng

- [C# · Ứng dụng dòng lệnh (.NET 8+)](DEMOS.viVN.md#platform-console) · [VB.NET · WinForms](DEMOS.viVN.md#platform-vb) · [WinForms · C#](DEMOS.viVN.md#platform-winforms)
- [WPF · C#](DEMOS.viVN.md#platform-wpf) · [Dịch vụ Windows · .NET Worker](DEMOS.viVN.md#platform-service) · [MSVC C++ · Ứng dụng dòng lệnh](DEMOS.viVN.md#platform-cpp)
- [MFC · C++](DEMOS.viVN.md#platform-mfc) · [C++Builder · VCL](DEMOS.viVN.md#platform-builder) · [C17 · Windows](DEMOS.viVN.md#platform-c)
- [Python 3 · ctypes](DEMOS.viVN.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.viVN.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.viVN.md#platform-web)

## Sử dụng gateway

Trong Launcher, mở mục gateway, chọn giao thức như SECS/GEM · [GEM300](GATEWAY_GEM300.viVN.md), OPC UA hoặc Modbus TCP rồi ghép địa chỉ thiết bị với chủ đề. [GATEWAY](GATEWAY.viVN.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## Giấy phép

Bạn có thể dùng miễn phí `SpiralLab.RealLink2` và `SpiralLab.RealLink2.Gateway` cho mục đích thương mại và phân phối lại miễn phí các DLL nguyên bản kèm ứng dụng hoàn chỉnh. Không được bán lại riêng hoặc sửa đổi các SDK. (NuGet · `SDK-LICENSE.txt`)

- Bạn cần mua giấy phép để sử dụng RealLink2 Broker cho mục đích thương mại.
- Nếu đã có khóa cấp phép SpiralLab.Sirius3 hợp lệ, bạn có thể dùng RealLink2 Broker miễn phí mà không cần mua thêm giấy phép.
- Email · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Nếu không có khóa cấp phép, broker hoạt động ở chế độ dùng thử trong 30 phút.

[Toàn văn thỏa thuận cấp phép broker](LICENSE.viVN.md)

[Lịch sử thay đổi](HISTORY.viVN.md) · [Giấy phép bên thứ ba](THIRDPARTY-LICENSE.viVN.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). Bảo lưu mọi quyền.
