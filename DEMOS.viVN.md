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

Hãy bắt đầu với [CApp](demos/default/CApp/main.c) hoặc [CppApp](demos/default/CppApp/CppApp.cpp). Xem hướng dẫn Launcher để so sánh các hàm khởi động, dừng và đặt lại. [Vòng đời mô-đun](LAUNCHER.viVN.md#native-modules)

Launcher quản lý các mô-đun đã đăng ký trong một danh sách. Kéo số thứ tự ở cột đầu tiên để thay đổi thứ tự khởi động.

Kéo cột đầu tiên để sắp xếp mô-đun trong một danh sách. Launcher khởi động các mục đã bật từ trên xuống và dừng theo thứ tự ngược lại, kể cả khi chọn nhiều mục. Đặt lại và gỡ lỗi cần `ModuleHost`.

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## Chạy máy mô phỏng

Xem danh sách đăng ký tại `hmi/Program.cs` và cách gửi `control/cmd` tại `hmi/OperatorWindow.xaml.cs`. `Controller.cs` kiểm tra yêu cầu và giao việc cho thiết bị. `Device.cs` trả kết quả cùng ID. HMI đọc `state` để cập nhật màn hình.

Không cần thiết bị thật. HMI gửi yêu cầu. Bộ điều khiển kiểm tra phản hồi của từng thiết bị rồi chọn bước tiếp theo. Hãy thử **5 wafers** trên EFEM trước.

Mỗi ví dụ có đầy đủ mã nguồn riêng. Nếu chỉ sao chép ví dụ EFEM, hãy giữ `demos/example_efem/` và `SpiralLab.RealLink2.CApi/` trong cùng một thư mục gốc. Dự án C++ dùng các tệp tiêu đề và thư viện trong thư mục thứ hai.

1. Mở một giải pháp trong bảng bằng Visual Studio. Biên dịch **Debug / x64** với .NET 9 và bộ công cụ C++ MSVC v143. Mỗi máy có một dự án riêng.
2. Khởi động broker. Trong Launcher, chọn `bin/Debug/projects` làm thư mục chứa các dự án. Chọn dự án, nhấn **Detect modules** và đăng ký một tệp thực thi trong mỗi thư mục.
3. Chỉ chọn **C# hoặc C++** cho trục. Trong `efem/modules/efem_motion/`, hai tệp `net9.0/motion.exe` và `x64/motion.exe` dùng chung ID và chủ đề. Chọn .NET 9 cho các mô-đun khác. Đăng ký thiết bị, bộ điều khiển rồi HMI. Nhấn **Equipment Start**.
4. Trên HMI, nhấn **Connect → Home**. Khi thấy **Referenced**, chọn công thức rồi nhấn **Start**. **Stop** tạm dừng và **Resume** tiếp tục. **Warning** hiển thị cảnh báo. **Fault** dừng quy trình. Sau khi có lỗi hoặc hoàn thành lô, nhấn **Reset → Home**.

| Dự án và giải pháp | Trục | Kết quả quan sát |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | Chuyển wafer giữa hai cổng nạp và căn chỉnh rãnh định vị. |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | Mô phỏng khắc và đọc lại số sê-ri. Sản phẩm 4 có độ tương phản thấp. |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | Năm trạm tách ba sản phẩm vượt giới hạn chiều rộng. |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | Máy chủ mô phỏng trao đổi qua HSMS với gateway cục bộ. Kiểm tra SVID 101 và CEID 1001. |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | Theo dõi ba wafer vào buồng kiểm tra và trở lại đúng khe ban đầu. [GEM300](GATEWAY_GEM300.viVN.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | Hai camera hiển thị vạch tối trên tấm số 3 và điểm sáng trên tấm số 6. |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | Gateway Modbus TCP đọc HR0–HR2 của PLC ảo. Sản phẩm 4 có áp suất thấp. |

<a id="gem-start"></a>

Trong ví dụ GEM, chọn **Home → Remote → Host start**. HMI phải hiển thị **Online Remote**. Khi gateway trả lời `S2F41 START` bằng `S2F42 / HCACK 0`, máy chủ mô phỏng gửi `{"Id":"d01","Name":"START","HCACK":0}` đến `equipment/gem_equipment/01/gem/remote/start` với Retain tắt. Bộ điều khiển kiểm tra ID yêu cầu đang chờ và điều kiện vận hành trước khi chạy. Khi máy chủ kết nối lại, trạng thái trở về **Online Local**.

Màn hình GEM tách riêng giao tiếp, quyền điều khiển và trạng thái xử lý. Máy chủ mẫu đọc SVID 105, 106 và 107 qua `S1F3 → S1F4`. Khi chạy từ xa, màn hình hiển thị `Communicating / Online Remote / Executing`.

Xem `topics.csv` trong dự án. Với EFEM, đăng ký `equipment/efem/01/#`. Dùng Id mới cho từng lệnh và tắt Retain. Trục dừng sau 350 ms nếu không nhận lệnh mới. Mô phỏng không thay thế hệ thống an toàn của máy.

GEM và PLC lần lượt dùng cổng TCP cục bộ 15501 và 15502. Hãy sao chép cả các thư mục con của bản dựng thông thường. Để đóng gói một tệp thực thi cùng JSON và CSV có thể chỉnh sửa trên Windows x64, hãy dùng các lệnh sau. Cần có môi trường chạy .NET 9.

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## Kiểm tra một tấm wafer

Bạn có thể kiểm tra tấm wafer 300 mm mô phỏng mà không cần camera hay động cơ. **Motion** điều khiển bàn trượt và quyết định đạt hay không đạt. **Vision** phân loại từng chip. **HMI** gửi yêu cầu thao tác và hiển thị kết quả mà Motion đã xác nhận.

1. Biên dịch [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln) và khởi động Broker. Giải pháp này tạo dự án riêng `wafer_inspection`.
2. Trong Launcher, đặt thư mục chứa các dự án là `bin/Debug/projects`. Chọn `wafer_inspection`, nhấn **Detect modules** rồi chọn một tệp thực thi cho mỗi thư mục. Ví dụ dưới đây dùng .NET 9.
3. Đăng ký theo thứ tự `vision` → `motion` → `hmi` rồi nhấn **Equipment Start**. Trong HMI, nhấn **Connect**. Khi thấy **CAM 01 / Online**, nhấn **Start**.

Biên dịch với **Debug / x64**. Trong Launcher, chỉ đăng ký một bản `motion` bằng [C#](demos/example_wafer_inspection/motion/Program.cs) hoặc [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp). Cả hai dùng cùng ID, lệnh, bản đồ wafer và số lượng theo bin. Giữ nguyên `vision` và `hmi`.

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop** giữ lại bản đồ. **Resume** tiếp tục từ chip chưa kiểm tra tiếp theo. Sau khi dừng, nhấn **Reset** để đưa bàn trượt về gốc và xóa bản đồ cùng các bộ đếm. Khi thao tác thủ công, bật **Chuck vacuum** rồi bật **Clamp**. Tắt theo thứ tự ngược lại.

Bật **Low light** để xem đèn vàng và cảnh báo W201. Quá trình kiểm tra vẫn tiếp tục. Khi đang quét, nhấn **Simulate camera fault** để bỏ qua một phản hồi. Sau 1,5 giây, đèn đỏ sáng và xuất hiện lỗi E201. Nhấn **Reset** để khôi phục.

Số trên mỗi chip là mã phân loại Bin. Trong 221 chip có 199 chip đạt (1), 10 chip bị xước (2), 7 chip có dị vật (3) và 5 chip sứt cạnh (4). Di chuột lên chip để xem hàng và cột.

Đăng ký `equipment/wafer_inspection/01/#` trong Broker. Gửi `{"Id":"run01","Name":"Start"}` đến `control/cmd` rồi xem `control/ack` để biết lệnh có được chấp nhận không. Mỗi lần dùng một ID mới và tắt Retain. Motion đối chiếu ID ảnh trong `vision/trigger` và `vision/result`, cập nhật `state` và gửi bản đồ cùng `BinCounts` qua `inspection/result` khi hoàn tất.

Nếu camera không phản hồi, hãy tìm `vision/result` có cùng ID chụp với `vision/trigger`. Đối chiếu thời gian trong nhật ký của `motion` và `vision` trên Launcher. [Ghi theo điều kiện và phát lại ngoại tuyến](BROKER.viVN.md#trace) · [Tô sáng nhật ký của nhiều mô-đun](LAUNCHER.viVN.md#log-filter)

Lần biên dịch đầu tiên sẽ sao chép [topics.csv](demos/example_wafer_inspection/topics.csv) cho trình chỉnh sửa chủ đề trong Launcher. Sửa định dạng thông điệp trong [Inspection.cs](demos/example_wafer_inspection/Inspection.cs), điều kiện điều khiển trong [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs) và camera mô phỏng trong [InspectAsync](demos/example_wafer_inspection/vision/Program.cs).

<a id="motion-demo"></a>

## Mô phỏng chuyển động của trục X

Trong ứng dụng máy tính, chọn Connect → Subscribe → Request để hỏi trạng thái CSharpServiceApp qua serviceApp/request. Chọn Publish để di chuyển rồi đối chiếu ID ở motion/x/result. MFCApp.cpp gọi trực tiếp C API.

1. Khởi động broker rồi chạy **CSharpServiceApp**. Mỗi lần mô phỏng đều bắt đầu từ 0 và không cần thiết bị thật.

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. Mở **WinFormsApp**, **VbApp**, **WpfApp**, **MFCApp** hoặc **CppBuilderApp**. Nhấn **Connect** rồi **Subscribe** để đăng ký nhận trạng thái, vị trí và kết quả trước khi gửi lệnh.
3. Giữ vị trí đích là 100 và nhấn **Publish** một lần. Dùng ID mới cho mỗi lệnh và tắt Retain. Ví dụ này dùng ID `m01`.

```json
{"id":"m01","command":"Move","position":100}
```

Trong [Giao dịch](BROKER.viVN.md#sessions) của Broker, tìm ID thực của lệnh. Khi vị trí đạt 100, thông báo `Completed` có cùng ID trên `motion/x/result` xác nhận chuyển động đã kết thúc. Nếu hết thời gian chờ, hãy đối chiếu thời điểm kết nối lại với nhật ký của trình khởi chạy.

```mermaid
sequenceDiagram
    participant App as WinFormsApp
    participant Broker
    participant Service as CSharpServiceApp
    App->>Broker: motion/x/cmd · Move 100 (m01)
    Broker->>Service: Move 100 (m01)
    Service->>Broker: Moving
    Broker->>App: motion/x/state · Moving
    Service->>Broker: 25.0
    Broker->>App: motion/x/position · 25.0
    Service->>Broker: 60.0
    Broker->>App: motion/x/position · 60.0
    Service->>Broker: 100.0
    Broker->>App: motion/x/position · 100.0
    Service->>Broker: Ready
    Broker->>App: motion/x/state · Ready
    Service->>Broker: Completed (m01)
    Broker->>App: motion/x/result · Completed (m01)
```

Khi bật **Auto read**, màn hình đọc giá trị mới nhất mỗi 100 ms. Nhấn **Read** để đọc một lần. Lệnh thành công khi kết quả là `Completed` và ID trùng với ID đã gửi. Chỉ nhìn `Ready` thì chưa biết lệnh nào đã hoàn tất.

```json
{"id":"m01","status":"Completed","position":100.0}
```

Màn hình chỉ đọc giá trị nhận gần nhất nên có thể bỏ qua các vị trí trung gian. Xem lịch sử của broker để theo dõi từng bản tin. Nếu gửi lệnh khác khi trục đang di chuyển, bạn sẽ nhận `Busy`. Vị trí đích ngoài khoảng 0 đến 1000 trả về `Rejected`. Nếu mất kết nối, hãy kiểm tra trục trước khi gửi lệnh mới.

Bạn cũng có thể thử **CSharpWebApp** tại `http://127.0.0.1:5080`. **Send request** hỏi trạng thái dịch vụ qua `serviceApp/request` và đợi tối đa ba giây. Bạn có thể hỏi ngay cả khi trục đang di chuyển. Xem kết quả chuyển động tại `motion/x/result`.

[API · Vai trò của bốn topic](API.viVN.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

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
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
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
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**Cài đặt → Chung → Ngôn ngữ → Lưu** · **Dự án → Chạy broker**

- **Máy khách mới A → Kết nối** → `test/#` → **Đăng ký**
- **Máy khách mới B → Kết nối** → `test/value` → `{"value":12.5}` → **Gửi**
- **A → Đã nhận** · **Theo dõi chủ đề → Dữ liệu**
- **Thoát máy chủ** → Broker sẽ dừng và tất cả máy khách sẽ bị ngắt kết nối.

<a id="native-json"></a>

## Thử gửi nhận JSON với C và C++

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.viVN.md)

1. Biên dịch `CApp` và `CppApp` với cùng cấu hình. Khởi động broker tại `127.0.0.1:1883`. Đăng ký `cApp/ready` và `cppApp/ready` trong máy khách thử nghiệm.
2. Chạy CppApp trước rồi chạy CApp, không cần tham số. Trong Launcher, đặt CppApp phía trên CApp.

Trước vòng lặp, CApp gửi {"id":7} đến cppApp/check và đợi tối đa 500 ms. CppApp trả lời {"ready":true}. Vòng lặp vẫn chạy nếu không có phản hồi.

**RealLink2 Broker**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

Thông báo khởi động dùng rl2_mqtt_json_encode và rl2_mqtt_json_decode. Dùng rl2_mqtt_json_dump để định dạng bản sao.

Với Sampled, đăng ký topic JSON như `cApp/ready` trong `directPublishTopics` hoặc `direct_publish_topics` và gửi ngoài vòng lặp. `writeTopics` và `write_topics` chỉ dùng cho số.

## [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/default/CppApp/CppApp.cpp)

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Chạy CppApp trước rồi chạy CSharpConsoleApp. C# gửi `b/test` khi bắt đầu. C++ trả nguyên yêu cầu trên `cppApp/request`, C# trả lời trên `consoleApp/request`.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpConsoleApp
```

### Thử Sampled với C, C++ và C#

Gửi 12.5 vào đầu vào và kiểm tra đầu ra là 25. Vòng lặp đọc giá trị tại máy, tác vụ nền gửi kết quả mới nhất.

| Ví dụ Sampled | Đọc số | Phát số |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Chạy CApp, CppApp hoặc CSharpConsoleApp. Đăng ký `equipment/+/sequence/output` rồi gửi `12.5` một lần đến đầu vào tương ứng, tắt Retain. Bạn sẽ nhận `25` nhiều lần cho đến khi mẫu cũ hơn 250 ms.

Sau mỗi lần xử lý mẫu, vòng lặp gọi `Sleep(1)` hoặc `Thread.Sleep(1)`. Chỉ luồng MQTT kiểm tra đầu ra mỗi 10 ms và có thể bỏ qua giá trị trung gian.

Trạm kiểm tra tấm wafer đo hai bán kính theo đơn vị mm. Gửi 75 đến input để nhận đường kính 150 ở output. Trục còn lại dùng input2 và output2. Khi count là 37, remaining cho biết còn 63 trong số 100 tấm.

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

| Ví dụ | Thao tác |
| --- | --- |
| [CSharpServiceApp](#platform-service) | Đăng ký `motion/x/cmd` và `serviceApp/request` khi khởi động. Phát tiến độ trong khi di chuyển và chỉ dùng `ReplyAsync` cho truy vấn ngắn riêng biệt. |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · Sau khi nhận bản tin, dùng `TryRead` để đọc giá trị cục bộ. Bộ hẹn giờ chỉ điều chỉnh tần suất cập nhật màn hình. |
| [MFCApp](#platform-mfc) | Hàm nhận lưu văn bản mới nhất của trạng thái và kết quả. Đọc vị trí dạng số qua SDK. Số 0 cuối cùng khi phát bản tin sẽ tắt Retain. |
| [CppBuilderApp](#platform-builder) | Biên dịch cho Win32 hoặc Win64 bằng C++Builder XE4 trở lên. Dự án sao chép đúng DLL. |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.viVN.md#request-example) |

<a id="speed-demo"></a>

## Đọc tốc độ băng tải bằng Python và Delphi

Đăng ký equipment/demo/+/speed trên broker. Mỗi ứng dụng gửi 12.5 mm/s không lưu Retain và đọc giá trị đã nhận bằng rl2_mqtt_try_read. Đổi cổng trong Launcher.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Ví dụ | Thành phần |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/default/PythonApp/reallink.py) |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas) |

```powershell
python demos/default/PythonApp/main.py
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

[Mô-đun EXE và DLL .NET](LAUNCHER.viVN.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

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

`Program.cs` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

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

[Program.vb](demos/default/VbApp/Program.vb) · [Form1.vb](demos/default/VbApp/Form1.vb) · [Form1.Designer.vb](demos/default/VbApp/Form1.Designer.vb)

[Connect → Subscribe → Publish](#motion-demo)

```vbnet
Await client.ConnectAsync()
Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result"})

Dim id As String = Guid.NewGuid().ToString("N")
Dim move = New With {.id = id, .command = "Move", .position = 100}
client.Topics.Forget("motion/x/result")
Await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce)
```

Sau khi nhận bản tin, dùng `TryRead` để đọc giá trị cục bộ. Bộ hẹn giờ chỉ điều chỉnh tần suất cập nhật màn hình.

```vbnet
Dim value As TopicValue = Nothing
If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[Program.cs](demos/default/WinFormsApp/Program.cs) · [Form1.cs](demos/default/WinFormsApp/Form1.cs) · [Form1.Designer.cs](demos/default/WinFormsApp/Form1.Designer.cs)

[Connect → Subscribe → Publish](#motion-demo)

```csharp
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });

string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Sau khi nhận bản tin, dùng `TryRead` để đọc giá trị cục bộ. Bộ hẹn giờ chỉ điều chỉnh tần suất cập nhật màn hình.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[Program.cs](demos/default/WpfApp/Program.cs) · [MainWindow.xaml](demos/default/WpfApp/MainWindow.xaml) · [MainWindow.xaml.cs](demos/default/WpfApp/MainWindow.xaml.cs)

[Connect → Subscribe → Publish](#platform-winforms) · Sau khi nhận bản tin, dùng `TryRead` để đọc giá trị cục bộ. Bộ hẹn giờ chỉ điều chỉnh tần suất cập nhật màn hình.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

Khi bật **Auto read**, màn hình đọc giá trị mới nhất mỗi 100 ms. Nhấn **Read** để đọc một lần. Lệnh thành công khi kết quả là `Completed` và ID trùng với ID đã gửi. Chỉ nhìn `Ready` thì chưa biết lệnh nào đã hoàn tất.

</details>

<a id="platform-service"></a>

<details>
<summary>Dịch vụ Windows · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

Đăng ký `motion/x/cmd` và `serviceApp/request` khi khởi động. Phát tiến độ trong khi di chuyển và chỉ dùng `ReplyAsync` cho truy vấn ngắn riêng biệt.

```csharp
await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
```

```csharp
await PublishAsync("motion/x/result", new { id, status = "Completed", position = target },
    Qos, cancellationToken: token);
```

[motion/x/cmd → motion/x/result](#motion-demo)

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · Ứng dụng dòng lệnh</summary>

C và C++ cùng dùng API C UTF-8 trong `reallink2_c.h`. MSVC liên kết thư viện nhập tương ứng. C++Builder tải hàm bằng `GetProcAddress`. Dùng `rl2_module_host_run` để nhận lệnh khởi động và dừng, hoặc `rl2_mqtt_connect` để kết nối trực tiếp. Khi mọi thao tác kết thúc, giải phóng handle bằng `rl2_mqtt_destroy`. [CppApp](demos/default/CppApp/CppApp.cpp)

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

[MFCApp.cpp](demos/default/MFCApp/MFCApp.cpp) · [MFCApp.vcxproj](demos/default/MFCApp/MFCApp.vcxproj)

Hàm nhận lưu văn bản mới nhất của trạng thái và kết quả. Đọc vị trí dạng số qua SDK. Số 0 cuối cùng khi phát bản tin sẽ tắt Retain.

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

Giữ vị trí đích là 100 và nhấn **Publish** một lần. Dùng ID mới cho mỗi lệnh và tắt Retain. Ví dụ này dùng ID `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

Biên dịch cho Win32 hoặc Win64 bằng C++Builder XE4 trở lên. Dự án sao chép đúng DLL. Hàm nhận lưu văn bản mới nhất của trạng thái và kết quả. Đọc vị trí dạng số qua SDK. Số 0 cuối cùng khi phát bản tin sẽ tắt Retain.

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

Giữ vị trí đích là 100 và nhấn **Publish** một lần. Dùng ID mới cho mỗi lệnh và tắt Retain. Ví dụ này dùng ID `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Đợi hàm gọi lại báo kết nối rồi đăng ký. Sao chép dữ liệu trong hàm nhận và giữ các hàm gọi lại đến khi `rl2_mqtt_destroy` trả về. Ví dụ chờ 5 giây và trả mã khác 0 nếu thất bại. [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c)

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

[main.py](demos/default/PythonApp/main.py) · [reallink.py](demos/default/PythonApp/reallink.py)

Đoạn mã sau chạy khi đã kết nối. Ví dụ đầy đủ kiểm tra từng lệnh, chờ nhận tối đa năm giây và ngắt kết nối khi dừng.

```python
speed = ct.c_double()
if api.rl2_mqtt_subscribe(client, topic, 1, 0):
    if api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        deadline = time.monotonic() + 5
        while time.monotonic() < deadline:
            if api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
                print(speed.value)
                break
            time.sleep(0.01)
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

[DelphiApp.dpr](demos/default/DelphiApp/DelphiApp.dpr) · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)

Đoạn mã sau chạy khi đã kết nối. Ví dụ đầy đủ kiểm tra từng lệnh, chờ nhận tối đa năm giây và ngắt kết nối khi dừng.

```pascal
if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
Deadline := GetTickCount64 + 5000;
while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
begin
  if GetTickCount64 >= Deadline then Exit;
  Sleep(10);
end;
Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

Bạn cũng có thể thử **CSharpWebApp** tại `http://127.0.0.1:5080`. **Send request** hỏi trạng thái dịch vụ qua `serviceApp/request` và đợi tối đa ba giây. Bạn có thể hỏi ngay cả khi trục đang di chuyển. Xem kết quả chuyển động tại `motion/x/result`.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
