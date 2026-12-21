# Quản lý mô-đun trong RealLink2 Launcher

[English](LAUNCHER.md) · [한국어](LAUNCHER.koKR.md) · [简体中文](LAUNCHER.zhCN.md) · [日本語](LAUNCHER.jaJP.md) · [Deutsch](LAUNCHER.deDE.md) · [Español](LAUNCHER.esES.md)

[README](README.viVN.md) · [Broker](BROKER.viVN.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [Lược đồ chủ đề](#topic-schema) · [Cấu hình gateway](#gateway-settings) · [.NET / Native C API](API.viVN.md)

RealLink2 Launcher (`SpiralLab.RealLink2.Launcher`) khởi động và dừng các mô-đun của thiết bị, đồng thời hiển thị trạng thái và nhật ký của từng mô-đun.

Tải bộ cài chung cho RealLink2 Broker và Launcher trên Windows x64 từ [GitHub Releases](https://github.com/labspiral/reallink2/releases).

Server và Launcher đều được chọn mặc định.

Bỏ chọn thành phần không cần cài.

Cài .NET 10 Desktop Runtime và ASP.NET Core 10 Runtime (x64) trước.

Dùng mạng thử nghiệm cách ly vì broker cho phép kết nối TCP ẩn danh không mã hóa.

Mở **RealLink2 Launcher** từ màn hình nền hoặc menu Start của Windows. Nếu đã cài vào thư mục mặc định, bạn cũng có thể chạy lệnh sau.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## Bắt đầu tại đây

1. Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.
2. Chọn dự án `default`. Dùng chức năng dò mô-đun để thêm `CApp`. Nếu danh sách trống, hãy biên dịch ví dụ và kiểm tra thư mục dự án.
3. Chọn dòng `CApp` rồi nhấn nút khởi động bên dưới danh sách. Kiểm tra hai cột. Chương trình phải đang chạy và MQTT phải được kết nối.
4. Tìm `equipment/c/sequence/cycleHz` trong RealLink2 Broker. Đây là số vòng lặp mỗi giây. Dừng mô-đun đã chọn và xem giá trị ngừng cập nhật.

> Khi khởi động thiết bị, mọi mô-đun đã bật sẽ chạy. Để chạy một số mô-đun, hãy chọn chúng rồi nhấn Bắt đầu.

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="Biểu tượng trình khởi chạy RealLink2"></a>

[![Năm mô-đun đang chạy và đã kết nối MQTT](https://github.com/user-attachments/assets/536773d6-b316-4633-a172-3ca268731947)](https://github.com/user-attachments/assets/536773d6-b316-4633-a172-3ca268731947)

<details>
<summary>Giao diện sáng sau khi đặt lại và dừng</summary>

Trạng thái mô-đun và kết nối MQTT hiển thị riêng. Sau khi **Đặt lại**, QualityService trở về trạng thái sẵn sàng và giữ nguyên PID. Khi dừng Vision-B, tiến trình kết thúc và ô PID để trống.

[![Giao diện sáng sau khi đặt lại và dừng](https://github.com/user-attachments/assets/6e09f479-475c-42d3-9558-db231c4d4c68)](https://github.com/user-attachments/assets/6e09f479-475c-42d3-9558-db231c4d4c68)

</details>

## Chạy dự án thiết bị

1. Khởi động broker RealLink2. Chọn dự án trong Launcher hoặc nhấn **Tạo mới**. Lần sau, ứng dụng chọn lại dự án gần nhất và chờ bạn khởi động mô-đun. Hai ứng dụng có thể dùng tên dự án khác nhau.
2. Trong **Gateway**, chọn giao thức, lưu thông tin kết nối MQTT và thiết bị rồi kiểm tra các dòng mẫu trong **Ánh xạ**. Mỗi gateway có kết nối MQTT và cặp tệp JSON, CSV riêng. Sau khi chỉnh sửa chỉ cần khởi động lại mô-đun liên quan. Kiểm tra chất lượng và dấu thời gian của dữ liệu để biết thiết bị có đang liên lạc hay không.
3. Trong **Thêm mô-đun**, nhập ID duy nhất và đường dẫn tính từ thư mục gốc của dự án đã chọn, chẳng hạn `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe`. EXE / .NET DLL trong dự án chạy tại chỗ dù tên thư mục khác ID. Nếu chọn EXE / .NET DLL bên ngoài, toàn bộ thư mục phát hành được sao chép vào `modules/<ID>/`. Hãy dùng thư mục riêng đáng tin cậy. Xóa mục vẫn giữ lại các tệp. Dừng mô-đun trước khi thay tệp.
4. Kéo hàng ở cột đầu tiên hoặc dùng mũi tên lên và xuống. Khi khởi động thiết bị, các mô-đun đã bật sẽ chạy lần lượt từ trên xuống dưới.

   Dùng ↑ và ↓ để chuyển từng dòng, Page Up và Page Down để chuyển từng trang. Giữ Ctrl hoặc Shift để chọn nhiều hàng. Các nút bên dưới chỉ tác động đến những hàng đã chọn. Mô-đun khởi động theo thứ tự danh sách, dừng và đặt lại theo thứ tự ngược lại. Cần `ModuleHost` để đặt lại và gỡ lỗi. Khi chuyển sang dự án trống, Launcher hỏi bạn có muốn quét thư mục mô-đun hay không. Nếu hủy, danh sách vẫn trống. Ngay khi đổi dự án, giữ Shift và nhấp vào dòng cuối để chọn từ dòng đầu.

Dừng mọi tiến trình do Launcher khởi chạy trước khi bật, thêm, dò tìm, đổi thứ tự, xóa, cập nhật mô-đun hoặc sửa cổng kết nối. Bạn vẫn có thể tìm kiếm, xem trạng thái và dừng mô-đun.

Mở mũi tên cạnh **Dừng** để khởi động lại. Kiểm tra dự án, số lượng và ID trước khi xác nhận dừng hoặc khởi động lại. Hủy sẽ giữ nguyên trạng thái.


   Mỗi phiên người dùng Windows chỉ chạy một trình khởi chạy. Phiên bản mở sau sẽ hiển thị thông báo rồi đóng. Mở cửa sổ hiện có từ khay hệ thống. Tên bộ nhớ dùng chung mặc định là `reallink2`.

   Nút thiết bị hiển thị tiến trình. Màu xanh lá sáng cho biết tất cả mô-đun đã bật đang chạy, màu cam cho biết chỉ chạy một phần hoặc có sự cố, màu xám cho biết đã dừng. Chọn nhiều dòng và dùng nút xóa phía dưới hoặc phím `Delete`. Kiểm tra ID trước khi xác nhận. Dừng trước các tiến trình đã chọn do trình khởi chạy tạo. Các tệp được giữ nguyên.

5. Dừng các tiến trình do Launcher khởi động trước khi đổi dự án. Đóng cửa sổ sẽ ẩn ứng dụng xuống khay hệ thống. Xác nhận **Thoát** trên khay để kết thúc các tiến trình được quản lý theo thứ tự ngược. Các ứng dụng chạy độc lập vẫn mở.

Dừng các mô-đun đã khởi chạy.

Trong **Cài đặt → Chung → Thư mục dự án**, chọn thư mục chứa `RealLink1` và các dự án khác.

Đường dẫn được lưu trong `projects/launcher.json` tại thư mục cài đặt.

Các tệp giữ nguyên vị trí.

Dùng **Phát hiện mô-đun → Chọn tất cả / Bỏ chọn tất cả** trước khi đăng ký.

```text
projects/
  launcher.json
  RealLink1/
    modules.json
    mqtt.json
    logging.json
    logs/
    topics.csv
    gateways/
      PLC01/melsec.json     PLC01/melsec.csv
      Modbus/modbus.json    Modbus/modbus.csv
      OpcUa/opcua.json      OpcUa/opcua.csv
      OpcUaServer/opcuaserver.json    OpcUaServer/opcuaserver.csv
      SecsGem/secsgem.json  SecsGem/secsgem.csv
    modules/
      WinFormsApp/net9.0-windows/WinFormsApp.exe
      CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
      Sensor/EquipmentModule.dll
      Modbus/GatewayApp.exe
```

Chỉ cấp quyền ghi cho người vận hành đáng tin cậy. RealLink2 Broker lưu SQLite và nhật ký riêng tại `db/<dự án>/`.

## Xem sự cố nào xảy ra trước

1. Mở **Cảnh báo** để xem các lỗi và cảnh báo hiện tại. Ví dụ, khi Vision mất kết nối, bạn sẽ thấy cảnh báo. Việc chờ kết nối thủ công lần đầu không gây cảnh báo.
2. **Xác nhận** ghi lại thời điểm xác nhận và giữ nguyên trạng thái mô-đun. Khi sự cố được khắc phục, cảnh báo biến mất. Nếu sự cố lặp lại, số lần tăng lên và bạn cần xác nhận lại.
3. Trong **Dòng thời gian**, so sánh thanh trạng thái và các điểm thay đổi giữa các mô-đun. Dùng con lăn để thu phóng, kéo ngang để di chuyển. **Trực tiếp** hiển thị phút gần nhất. Chọn một điểm rồi nhấn **Nhật ký** để xem bản ghi của mô-đun gần thời điểm đó nhất trong bộ nhớ hoặc **Mô-đun** để đến dòng tương ứng. Con số dưới thanh trạng thái cho biết số sự kiện gần nhau. Nhấp vào số để tạm dừng và xem lần lượt theo thời gian. Chọn chế độ trực tiếp để tiếp tục.

Khi camera báo lỗi, hãy kiểm tra thời điểm kết nối lại của cùng mô-đun trong [lịch sử máy khách của Broker](BROKER.viVN.md#sessions). Nếu kết nối liên tục, hãy đối chiếu `CaptureId` trong yêu cầu chụp và kết quả.

Có thể mở hai thẻ thành hai cửa sổ riêng. Dòng thời gian lưu 5.000 sự kiện gần nhất quan sát được từ khi mở dự án. Hãy lưu tệp ZIP chẩn đoán trước khi chuyển dự án hoặc thoát nếu bạn muốn giữ lại lịch sử.

## Cập nhật hoặc khôi phục mô-đun

Dừng mọi mô-đun do Launcher khởi chạy trước khi cập nhật.

1. Dừng một mô-đun, ví dụ `modules/Vision/Vision.exe`. Chỉ chọn dòng này rồi nhấn biểu tượng **Cập nhật mô-đun** dưới danh sách. Mô-đun cần có thư mục riêng. Không áp dụng cho gateway tích hợp.
2. Chọn tệp ZIP đáng tin cậy có `Vision.exe` và các tệp cần thiết ở cấp gốc. Dùng ZIP cho trình khởi chạy ứng dụng .NET. Bạn cũng có thể thay một EXE độc lập hoặc DLL mô-đun bằng một tệp cùng tên.
3. Kiểm tra phiên bản và nền tảng trong **Xem trước**. Khi bạn xác nhận, thư mục hiện tại được sao lưu vào `backups/Vision/` trong dự án. ZIP cũng thay thế các tệp cấu hình trong thư mục. Mô-đun vẫn dừng.
4. Để quay lại, chọn bản sao trong **Khôi phục bản sao**, xem trước rồi xác nhận. Thư mục hiện tại cũng được sao lưu trước khi khôi phục.

## Kết nối và giám sát

Thanh tiêu đề hiển thị đường dẫn đầy đủ của dự án. Thanh trạng thái của broker hiển thị TCP và tên bộ nhớ dùng chung. QoS hiển thị cả số và cách chuyển tin.

Khi cuộn ngang, thứ tự, ID mô-đun, trạng thái chạy và kết nối MQTT vẫn hiển thị bên trái.

Sau phần thiết lập kết nối là số cảnh báo, số lỗi, thời gian hoạt động và mức sử dụng tài nguyên.

Cuộn sang phải để xem thông tin bản dựng và đường dẫn tệp.

Trong RealLink2 Broker và Launcher, chọn hoặc tạo dự án ở góc trên bên trái.

Mở cài đặt bằng biểu tượng bánh răng ở góc trên bên phải.

Đổi giao diện tại đó hoặc bằng công tắc giữa phiên bản và trạng thái ở thanh dưới cùng.

Mỗi ứng dụng lưu lựa chọn riêng.

Chọn một mô-đun để xem cảnh báo và lỗi gần nhất. Di chuột trên biểu đồ CPU, bộ nhớ hoặc mạng để xem giờ địa phương và giá trị đo. Khoảng không có dữ liệu sẽ để trống. Mở thẻ nhật ký để xem toàn bộ lịch sử.

Di chuột lên phiên bản để xem mẫu CPU, số lõi vật lý, bộ xử lý logic, xung nhịp danh định, tổng dung lượng và dung lượng còn trống của RAM và ổ đĩa dự án.

Nhấp trái biểu tượng khay để mở cửa sổ. Nhấp phải để xem trạng thái, mở cài đặt, thư mục dự án hoặc xác nhận thoát.

**Phát hiện mô-đun** liệt kê EXE và DLL mô-đun .NET chưa đăng ký trong thư mục `modules/` của dự án đã chọn. Kiểm tra đường dẫn, chỉ chọn chương trình đáng tin cậy và đặt ID riêng. Sau khi lưu, hãy khởi động riêng. [Mẫu](DEMOS.viVN.md#module-template)

Bạn có thể chọn trong khi quét.

Chọn hoặc bỏ chọn tất cả cũng áp dụng cho kết quả mới.

Hủy sẽ dừng quét mà không đăng ký.

Launcher tự nhận diện các lệnh được hỗ trợ. Mỗi thư mục ngay dưới `modules/` có một dòng. Ví dụ, nếu `Camera/` chứa `Debug/Camera.exe` và `Release/Sensor.dll`, hãy chọn một đường dẫn trên dòng đó. **Chọn tất cả** cũng chỉ đăng ký một tệp cho mỗi thư mục. Để chạy cả hai chương trình, hãy đặt chúng vào hai thư mục riêng ngay dưới `modules/`.

Launcher kiểm tra broker trước khi khởi động hoặc khởi động lại. Nếu không kết nối được, Launcher hoãn toàn bộ thao tác và giữ nguyên các mô-đun đang chạy. Bật broker tại địa chỉ hiển thị rồi nhấn lại **Khởi động** hoặc **Khởi động thiết bị**. Bạn vẫn có thể mở riêng các ứng dụng kết nối thủ công.

Khi dùng cấu hình của chương trình, các ví dụ console dùng tệp `mqtt.default.json` cạnh tệp thực thi để báo cho Launcher địa chỉ cần kiểm tra. Nếu đổi địa chỉ trong mã, hãy cập nhật cả tệp này. Chương trình không khai báo địa chỉ sẽ tự xử lý kết nối.

Chọn một mô-đun rồi nhấn **Mở thư mục mô-đun** ở thanh công cụ bên dưới để mở thư mục chứa tệp thực thi trong Explorer. Với mô-đun chạy độc lập, thư mục này là nơi chứa tệp đang chạy.

Xanh chanh là đang chạy, xanh lá là đã kết nối MQTT.

Màu đỏ báo mất kết nối hoặc không thể truy cập broker.

Thoát bình thường có màu xám.

Thời gian chạy tính cả lúc sẵn sàng sau đặt lại và dừng khi thoát.

Xem giờ bắt đầu và kết thúc ở phần chi tiết.

Xác nhận khi khởi động và dừng thiết bị. Trong lúc chờ, bạn có thể xem tiến độ và thời gian đã trôi qua, chọn dòng khác và đọc nhật ký.

<a id="module-order"></a>

### Thứ tự mô-đun · ZIP chẩn đoán

Đặt `Motion` trên `Vision` và bật cả hai. Motion khởi động trước, Vision dừng trước. Khi khởi động lại, trình khởi chạy dừng các mô-đun đã chọn từ dưới lên rồi khởi động từ trên xuống. Dự án lưu thứ tự trong `modules.json`. Mô-đun thực thi lệnh cần kiểm tra xem thiết bị đã sẵn sàng chưa.

Chọn **Xuất ZIP chẩn đoán** và lưu tệp. Xem trạng thái và mã thoát trong `report.json`, rồi tìm nội dung nhật ký, ngoại lệ và ngăn xếp lệnh gọi cùng thời điểm trong `events.jsonl`. Thư mục `logs/<ID>/` chứa nhật ký và bản kết xuất nhỏ. Giải nén `*.symbols.zip` bên cạnh bản kết xuất để lấy ký hiệu tại thời điểm lỗi.

`symbols/` chứa các PDB khớp với bản dựng khi xuất. `manifest.json` ghi mã băm và lý do thiếu tệp. Có thể thiếu dữ liệu nếu tắt kết xuất hoặc bản dựng không có ký hiệu. Kiểm tra dữ liệu nhạy cảm trong nhật ký và bộ nhớ trước khi chia sẻ.

<a id="health"></a>

### Theo dõi vòng điều khiển

Cột **Chu kỳ** hiển thị tiến độ độc lập với tiến trình và MQTT. Dùng đúng mô-đun đã giao cho host và báo một lần khi hoàn thành mỗi chu kỳ. Lần gọi đầu tiên bắt đầu giám sát. Dấu “—” nghĩa là chưa có báo cáo.

<a href="https://github.com/user-attachments/assets/68343573-2456-4660-a636-8713ca942c35"><img src="https://github.com/user-attachments/assets/68343573-2456-4660-a636-8713ca942c35" width="830" alt="Tình trạng vòng điều khiển · Vision"></a>

Vision trong hình có chu kỳ mục tiêu 50 ms. Thay 5 ms trong ví dụ bằng chu kỳ mục tiêu của bạn. `ReportCycle` báo tiến độ và không đặt chu kỳ.

Chọn mô-đun để xem lần hoàn thành gần nhất, chu kỳ mục tiêu, khoảng cách trung bình và lớn nhất, Hz và thông báo. Trạng thái chậm xuất hiện khi trung bình vượt gấp đôi mục tiêu hoặc khi thiếu tín hiệu ít nhất 3 chu kỳ và 1 giây. Quá hạn khi thiếu ít nhất 10 chu kỳ và 3 giây. Launcher kiểm tra khi làm mới và không tự khởi động lại thiết bị.

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### Khôi phục mô-đun gặp lỗi

Khi tiến trình do Launcher khởi động thoát bất thường hoặc tác vụ lỗi, Launcher tự chọn dòng đó một lần.

Tìm kiếm chỉ được xóa nếu che dòng.

Phần dưới hiển thị mã thoát, tên ngoại lệ và ngăn xếp lời gọi nếu có.

Có thể sao chép chẩn đoán, hãy kiểm tra dữ liệu nhạy cảm trước khi chia sẻ.

Thoát bình thường hoặc buộc dừng thủ công không đổi lựa chọn.

Launcher lưu tối đa 4.096 ký tự từ đầu và cuối luồng lỗi chuẩn. Nếu tiến trình không báo ngoại lệ, có thể chỉ có mã thoát.

[![Báo cáo lỗi](https://github.com/user-attachments/assets/cc23c71a-a918-4bbc-af27-b604fd20d783)](https://github.com/user-attachments/assets/cc23c71a-a918-4bbc-af27-b604fd20d783)

Hãy sao chép thông tin chẩn đoán trước.

Nếu tác vụ lỗi nhưng tiến trình vẫn có PID, khắc phục nguyên nhân rồi chọn **Đặt lại → Chạy**.

Nếu tiến trình đã thoát, chọn **Chạy**.

Chỉ ứng dụng đang chạy mới có thể tự kết nối lại.

### Kết nối broker và thứ tự ưu tiên

Trong **Cài đặt → Mạng → MQTT mặc định của trình khởi chạy**, chọn TCP/IP, bộ nhớ dùng chung hoặc cài đặt của chương trình.

`projects/launcher.json` lưu cả IP, cổng và tên bộ nhớ dùng chung.

Chỉ kiểu kết nối được chọn mới được sử dụng.

Trên cùng một máy, hãy dùng tên giống RealLink2 Broker, mặc định là `reallink2`.

Trong **Nguồn MQTT**, **Ứng dụng** dùng cấu hình của chương trình hoặc tệp JSON của cổng.

**Toàn cục**, **Dự án** và **Mô-đun** cho biết nơi Launcher ghi đè cấu hình.

Khi mô-đun chạy, bảng hiển thị nguồn hiện tại.

Khi dừng, bảng hiển thị nguồn cho lần khởi động tới.

Di chuột lên nhãn có dấu `*` để so sánh.

Dự án mới kế thừa cấu hình chung.

Với dự án hiện có, chọn **Broker → Mặc định của trình khởi chạy**.

Cài đặt riêng của mô-đun hoặc gateway được ưu tiên trước `mqtt.json` của dự án, sau đó mới đến cấu hình chung.

Chế độ chương trình dùng trực tiếp giá trị trong mã hoặc JSON của gateway.

Khởi động lại các mô-đun bị ảnh hưởng để áp dụng.

Chọn các mô-đun bằng Ctrl hoặc Shift rồi nhấn bánh răng phía dưới để đặt MQTT cho cả nhóm.

Nếu các thiết lập khác nhau, hãy chọn một chế độ chung trước khi lưu.

Phần chi tiết hiển thị nguồn cấu hình, kết nối hiện tại và thay đổi chờ khởi động lại.

Đặt công tắc tự kết nối lại ở giữa để dùng thiết lập của chương trình.

Trạng thái broker theo mô-đun đang chọn hoặc dự án.

Di chuột để xem đích.

Kiểm tra TCP cục bộ và bộ nhớ dùng chung không tạo máy khách.

Nhấp để thử TCP từ xa.

Chỉ mô-đun xác nhận MQTT.

Với cấu hình chương trình, cổng cục bộ 1883 chỉ để tham khảo.

Tạo dự án trống hoặc sao chép thư mục dự án gồm các mô-đun, cấu hình MQTT và tệp JSON, CSV của từng gateway.

Kiểm tra ID máy khách và địa chỉ thiết bị trước khi chạy bản sao.

Kéo hàng để đổi thứ tự khởi động.

Các mô-đun dừng theo thứ tự ngược lại.

Bánh răng trên cùng mở phần ngôn ngữ, giao diện và chu kỳ cập nhật.

Tìm theo ID mô-đun, mô tả hoặc đường dẫn.

Chọn hàng để xem CPU, bộ nhớ và tốc độ gửi nhận MQTT trong 60 giây.

TCP và SHM được đo riêng, không tính lưu lượng phía thiết bị.

Chỉ có thể buộc dừng tiến trình do Launcher mở sau khi xác nhận.

Chọn dòng có cảnh báo hoặc lỗi. Khung dưới giữ nguyên các chỗ xuống dòng và tự ngắt dòng dài. Cuộn xuống hoặc kéo thanh phân cách lên để xem thêm. **Sao chép** lấy toàn bộ thông báo đã nhận.

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### Lược đồ chủ đề

Chọn dự án rồi mở **Lược đồ chủ đề**.

Trình khởi chạy tạo `topics.csv` bên cạnh `modules.json`.

Tệp ban đầu của `default` có 58 ví dụ về điều khiển trục, I/O số, cảm biến, cơ cấu chấp hành, thị giác máy, gia công laser, trạng thái, lỗi, cảnh báo, công thức và thao tác HMI.

Các dự án mới khác bắt đầu với danh sách trống.

Bản sao dự án độc lập và tệp hiện có được giữ nguyên.

Hộp thoại nhập và xuất CSV mở tại thư mục dự án hiện tại.

1. Dùng `Ctrl+F` để tìm theo chủ đề, mô-đun, mô tả hoặc địa chỉ. Thêm hoặc nhân đôi dòng. Nhập đúng tên chủ đề phát, phân biệt chữ hoa và chữ thường. Dùng `;` để tách các bên nhận.
2. Mô tả chức năng và ghi trường, kiểu, giới hạn trong `PayloadSpec`. Chọn ví dụ dạng `JSON`, `Text`, `Number`, `Integer`, `Boolean` hoặc `Hex`. Dùng `true` hoặc `false` cho Boolean và cặp byte như `0A FF` cho Hex. Ghi đơn vị, QoS và Retain.
3. Lưu bằng `Ctrl+S`. Xuất toàn bộ danh sách sang CSV UTF-8. **Thêm CSV** nối dòng mới vào bản nháp. Giữ hàng tiêu đề và tên duy nhất. Nếu tệp bị sửa bên ngoài, hãy xuất bản nháp riêng rồi mở lại trình chỉnh sửa.
4. Tìm `D100` trong `default`. MELSEC phát `equipment/eq01/state/temperature` và SECS/GEM dùng giá trị này cho SVID 101. **Mở hoặc thêm** dùng lại chủ đề gateway. **Ánh xạ** cho phép chọn tên đã lưu. Đổi tên không sửa ánh xạ thiết bị.

Khi lưu, chương trình kiểm tra tên trùng và cú pháp ví dụ kể cả dòng bị ẩn. `PayloadSpec` ghi lại quy ước. Thao tác lưu không gửi tin nhắn và không buộc broker kiểm tra quy ước này.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

Trong `topics.csv` và CSV của cổng kết nối, đặt `;` hoặc `#` ở đầu dòng để bỏ qua dòng đó.

Có thể có khoảng trắng phía trước.

Ký hiệu trong trường dữ liệu hoặc trong dấu ngoặc kép được giữ nguyên.

Khi lưu tệp gốc, các dòng chú thích vẫn còn.

**Chạy ▾ → Visual Studio**

Chọn một mô-đun.

**Bắt đầu gỡ lỗi** tạo tiến trình mới và dừng trước khi khởi tạo trong `ModuleHost` mới.

**Gắn Visual Studio vào mô-đun đang chạy** giữ nguyên tiến trình.

Dùng tệp PDB phù hợp, đặt điểm dừng và nhấn F5 để tiếp tục.

Khi có sự cố, xem PID, mã thoát, đường dẫn và đầu ra lỗi ở dòng đã chọn và nhật ký.

Thanh trạng thái cộng CPU, bộ nhớ và lưu lượng TCP của các tiến trình mô-đun.

Di chuột lên TCP để xem lưu lượng bộ nhớ dùng chung.

<a id="module-logs"></a>

### Nhật ký

Nhật ký là thẻ cuối. Màu cấp độ giống màu trạng thái mô-đun. Thông tin có màu xanh lá, cảnh báo màu cam, lỗi và lỗi nghiêm trọng màu đỏ.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Nhấn **Mở trong cửa sổ riêng** (↗) trên thẻ nhật ký để xem nhật ký cùng danh sách mô-đun. Nhấn **Gắn lại thẻ** hoặc dấu × của cửa sổ để trở về thẻ cũ và giữ bộ lọc.

Lọc nhật ký theo ID phiên bản cổng đang chạy.

Cổng ghi lúc bắt đầu và dừng (2002, 2003), kết nối thiết bị (2004), lỗi chất lượng (2005) và phục hồi (2006).

Mỗi ánh xạ chỉ cảnh báo một lần khi cùng một lỗi kéo dài.

Danh sách và chi tiết hiển thị giờ địa phương.

Tệp giữ dấu thời gian UTC.

Trong **Cài đặt → Nhật ký**, đặt mức tối thiểu của dự án và mức riêng cho từng mô-đun.

Bật riêng hiển thị và lưu tệp.

Mặc định trong `logging.json` là Information, 10.000 dòng, 100 MB mỗi tệp và 90 ngày.

Khi dự án đang mở, Launcher nhận nhật ký của mô-đun cục bộ đã đăng ký qua đường ống có tên ngay cả khi MQTT ngắt kết nối và ghi vào `logs/<mô-đun>/*.jsonl`.

Có thể mất bản ghi khi hàng đợi đầy.

Nhật ký mới được thêm vào cuối danh sách. **Tự động cuộn** được bật mặc định. Tắt để giữ vị trí đang đọc khi có bản ghi mới. **Tạm dừng** ngừng cập nhật màn hình đến khi bạn tiếp tục.

<a id="log-filter"></a>

Trong **Nhật ký → Mọi mô-đun**, chọn Vision và Motion. **Chỉ hiện mục đã chọn** chỉ hiện nhật ký của hai mô-đun này. **Tô sáng trong danh sách** giữ các dòng khác và đánh dấu những dòng đã chọn bằng khung bo góc. Bỏ chọn tất cả để xem toàn bộ mà không tô sáng. Mức và từ khóa vẫn áp dụng ở cả hai chế độ.

<a href="https://github.com/user-attachments/assets/8618e15b-aebd-4e12-80f3-0a7e55e63ff6"><img src="https://github.com/user-attachments/assets/8618e15b-aebd-4e12-80f3-0a7e55e63ff6" width="830" alt="Tô sáng nhật ký của nhiều mô-đun · Vision + Motion"></a>

Nhấp đúp vào dòng để mở mô-đun. Xuất các dòng đang hiển thị ra CSV hoặc JSON.

Lọc và xóa lịch sử không ảnh hưởng đến tệp.

#### Tìm nguyên nhân ngoại lệ của mô-đun

Ví dụ camera A hết thời gian chờ ở khung hình 42. Trong .NET, nhập `Microsoft.Extensions.Logging` rồi truyền đối tượng ngoại lệ cùng các giá trị.

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "Hết thời gian chờ tại khung hình {Frame} của camera {CameraId}", 42, "A");
}
```

Tìm `CameraId` hoặc `Frame`. Phần chi tiết và JSON hiển thị loại ngoại lệ `ExceptionType`, ngăn xếp lời gọi `StackTrace`, mẫu tin `MessageTemplate` và giá trị `Properties`.

**Cài đặt → Nhật ký → Lưu minidump khi gặp sự cố** (`EnableDumps`) · Mặc định bật cho từng dự án. Không tạo tệp khi dừng bình thường, dùng lệnh Kill hoặc xử lý được ngoại lệ và tiếp tục chạy.

1. Tìm `AbnormalExit` rồi kiểm tra PID, mã thoát và `DumpPath` hoặc `DumpError`.
2. Chọn một mô-đun. **Chạy ▾ → Mở minidump trong Visual Studio…**
3. Chọn tệp theo giờ địa phương, PID và kích thước. Tệp mới nhất đứng đầu. Nhấn **Visual Studio** để mở tệp mà không khởi động lại mô-đun. Dùng tệp thực thi và PDB cùng bản dựng để tìm dòng mã.

> `logs/<ID>/crash-*.dmp` · Chỉ lưu được khi mô-đun do Launcher khởi chạy có thể báo trước khi thoát. Nếu lỗi xảy ra trước khi khởi tạo SDK hoặc bị buộc dừng, có thể chỉ còn mã thoát. Tệp có cùng thời hạn lưu với nhật ký và có thể chứa dữ liệu nhạy cảm. Hãy hạn chế quyền truy cập.

<a id="gateway-settings"></a>

### Cấu hình gateway

[GEM300](GATEWAY_GEM300.viVN.md) · Thêm GEM300 trong mục cổng kết nối. Đặt HSMS thụ động, danh sách công thức và thời gian chờ. Chọn mô-đun đang chạy rồi mở HSMS → Tác vụ.

**Gateway → Ánh xạ**

Trong **Gateway → Thêm gateway**, chọn loại, nhập ID mô-đun duy nhất và chọn **Tích hợp** hoặc **EXE tùy chỉnh**.

Chọn EXE đã phát hành đúng loại.

Launcher truyền thư mục của phiên bản chạy làm đối số đầu tiên.

Kiểm tra cài đặt và chủ đề trên cả hai thẻ rồi lưu.

Mỗi mô-đun sử dụng `projects/RealLink1/gateways/<ID>/`.

JSON và CSV ở thư mục gốc là tệp mẫu.

Hãy dùng ID MQTT, chủ đề phát và cổng lắng nghe riêng.

Chỉ khởi động lại mô-đun đã sửa.

Kiểm tra riêng PID, MQTT, nhật ký và chất lượng dữ liệu.

Cấu hình bộ định thời HSMS, Linktest và nhật ký SECS/GEM. Chọn mô-đun đang chạy và nhấn **HSMS** để xem biến, báo cáo, cảnh báo và lưu lượng.

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.viVN.md) · [Modbus TCP](GATEWAY_MODBUS.viVN.md) · [OPC UA Client](GATEWAY_OPCUA.viVN.md) · [OPC UA Server](GATEWAY_OPCUASERVER.viVN.md) · [SECS/GEM](GATEWAY_SECSGEM.viVN.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.viVN.md) · [Siemens S7](GATEWAY_S7.viVN.md) · [Omron FINS/TCP](GATEWAY_FINS.viVN.md)

<a id="native-modules"></a>

### Vòng đời mô-đun

Launcher quản lý các mô-đun đã đăng ký trong một danh sách. Kéo số thứ tự ở cột đầu tiên để thay đổi thứ tự khởi động.

Với ứng dụng .NET không có cửa sổ, truyền `client.ShutdownRequested` cho máy chủ web. Launcher yêu cầu ứng dụng máy tính đóng cửa sổ.

ID mô-đun hiển thị trước khi kết nối. Xem cột MQTT để biết trạng thái kết nối.

Mỗi kết nối đồng thời cần một ID riêng.

Các ví dụ WPF, WinForms, web và MFC dùng ID đăng ký khi chạy từ Launcher.

| Chức năng | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT và nhật ký | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + xử lý khởi động, dừng và đặt lại | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · thêm mẫu số mới nhất tại máy | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Dùng cùng máy khách cho MQTT và lệnh mô-đun.

C và C++ cùng dùng API C UTF-8 trong `reallink2_c.h`. MSVC liên kết thư viện nhập tương ứng. C++Builder tải hàm bằng `GetProcAddress`. Dùng `rl2_module_host_run` để nhận lệnh khởi động và dừng, hoặc `rl2_mqtt_connect` để kết nối trực tiếp. Khi mọi thao tác kết thúc, giải phóng handle bằng `rl2_mqtt_destroy`.

Ở trạng thái `Warning`, mô-đun vẫn hoạt động.

Chọn mô-đun để xem hoặc sao chép cảnh báo.

Trong .NET, gán nội dung cho `WarningMessage` và đặt lại thành `null` khi hết cảnh báo.

Với `Error`, hãy kiểm tra `ErrorMessage` và thông tin ngoại lệ trước khi đặt lại và khởi động lại mô-đun.

C++ và C trả về thông báo UTF-8 qua các hàm gọi lại dưới đây.

| [.NET](demos/default/CSharpConsoleApp/Program.cs) | [C](demos/default/CApp/main.c) / [C++](demos/default/CppApp/CppApp.cpp) |
| --- | --- |
| `RealLinkModuleConfig` | `rl2_config` |
| `RealLinkClient` | [`rl2_module`](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| `RealLinkFactory.Create` | `rl2_module_create` / `rl2_module_sampled_create` |
| `ConnectAsync` | `rl2_mqtt_connect` |
| `SubscribeAsync` | `rl2_mqtt_subscribe` |
| `PublishAsync` | `rl2_mqtt_publish` |
| `ModuleHost.LauncherModuleId` | `rl2_module_get_launcher_id` |
| `WarningMessage` | `warning_message` |
| `ErrorMessage` | `error_message` |
| `ModuleHost.RunAsync` | `rl2_module_host_run` |
| `OnInitializeAsync` | `on_initialize` |
| `OnStartingAsync` | `on_starting` |
| `OnStoppingAsync` | `on_stopping` |
| `OnResetAsync` | `on_reset` |
| `IsConnected` | `is_connected` |
| `Dispose` | `on_release` |

Mô-đun được khởi tạo trước lần chạy đầu tiên.

Khi đặt lại, mô-đun dừng, xóa trạng thái, khởi tạo lại rồi chờ ở trạng thái `Ready` cho đến lần chạy tiếp theo.

Các hàm gọi lại gốc chạy đồng bộ.

Hãy chạy trình quản lý trên luồng riêng ngoài luồng giao diện và giữ mô-đun cho đến khi hàm chạy trả về.

<a id="module-library"></a>

## Mô-đun EXE và DLL .NET

EXE gọi `ModuleHost.RunAsync` trong `Main`. DLL .NET không cần `Main`. Launcher mở một tiến trình `ModuleHost.exe` riêng cho mỗi phiên bản DLL đang chạy.

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

Biên dịch thư viện lớp .NET 10 cho AnyCPU hoặc x64. Chỉ công khai một lớp cụ thể kế thừa `RealLinkClient` với hàm tạo công khai nhận `RealLinkModuleConfig`. Tiến trình chủ truyền ID đã đăng ký và bật tự động kết nối lại theo mặc định.

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

Bạn cũng có thể tự tạo cấu hình trong hàm tạo công khai không tham số.

Với `RealLinkSampledClient`, dùng cách này để truyền chủ đề và `ClientId` qua `RealLinkSampledModuleConfig`.

Triển khai cả thư mục phát hành.

Với PDB tương ứng, bạn có thể dừng trước khi khởi tạo hoặc gắn trình gỡ lỗi vào tiến trình chủ đang chạy.

Mô-đun gốc dùng EXE.

## Kết nối mô-đun

Trên Windows với .NET 8–10, dùng chung điểm vào cho F5, dòng lệnh và Launcher.

Đăng ký đúng tên dự án và ID mô-đun.

Để trống đường dẫn EXE nếu chỉ quản lý tiến trình độc lập.

Mặc định mục này bị loại khỏi lần chạy hàng loạt.

Chỉ kết nối MQTT thì chưa thể điều khiển vòng đời mô-đun.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // Khi chạy trực tiếp, hãy đăng ký cùng dự án và ID mô-đun trong Launcher.
        var config = new RealLinkModuleConfig { ClientId = "vision", IsAutoReconnect = true };
        using var module = new VisionModule(config);
        await ModuleHost.RunAsync(module, "RealLink1", CancellationToken.None);
    }
}

internal sealed class VisionModule : RealLinkClient
{
    public VisionModule(RealLinkModuleConfig config) : base(config) { }

    protected override async Task OnStartingAsync(CancellationToken token)
    {
        await base.OnStartingAsync(token);
        await SubscribeAsync("vision/input", cancellationToken: token);
    }
}
```

Khi chạy trực tiếp, chương trình dùng cấu hình trong mã.

Launcher ưu tiên mô-đun, dự án rồi đến thiết lập chung.

Chế độ chương trình giữ cấu hình trong mã.

TCP và bộ nhớ dùng chung đều cho phép chọn tự kết nối lại.

Tên mô-đun, kết nối MQTT và nhật ký dùng chung một ID. Đặt `ClientId` trong .NET hoặc `client_id` trong C để chạy độc lập. Nếu đăng ký và chạy chương trình với ID `Camera` trong Launcher, broker và nhật ký cũng hiển thị `Camera`. Mỗi kết nối đồng thời cần một ID riêng.

SDK tự đọc cấu hình từ Launcher. Khi chạy trực tiếp, ứng dụng vẫn dùng cùng hàm Main. Dừng mô-đun trong Launcher.

Khởi động broker rồi chạy [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) bằng F5. Xem số vòng lặp thực tế mỗi giây tại `equipment/console/sequence/cycleHz`.

Chuẩn bị trong `OnInitializeAsync` và `OnStartingAsync`, chờ lớp cơ sở kết nối.

Xử lý yêu cầu hủy trong `ExecuteAsync` và giải phóng thiết bị trong khối `finally`.

`IRealLinkModule` cung cấp `InitializeAsync`, `StartAsync`, `StopAsync`, `ResetAsync`, `State` và `ErrorMessage`.

Lệnh điều khiển đi qua đường ống có tên cục bộ của cùng tài khoản.

Chỉ Launcher đã tạo tiến trình mới có thể yêu cầu tiến trình thoát.

Với mô-đun độc lập, thao tác khởi động lại đặt lại và chạy tác vụ trong cùng tiến trình.

Người vận hành cần kiểm tra tiến trình không phản hồi.

## Phát hành và kiểm tra

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

Trong Launcher, thêm `bin/publish/console/CSharpConsoleApp.exe` với ID `CSharpConsoleApp` vào dự án `default`. Thư mục phát hành bên ngoài sẽ được sao chép vào dự án. Mỗi ID chỉ chạy một phiên bản.

Dừng mô-đun trước khi thay các tệp gateway. Lưu cấu hình và ánh xạ trong thư mục dự án.

## MCP · Kết nối công cụ AI trên máy này

[MCP — Kiểm tra thiết bị bằng AI](MCP.viVN.md)

`http://127.0.0.1:18771/mcp`

Trong **Cài đặt → MCP** của dự án, bật dịch vụ, tạo token, sao chép ngay rồi lưu. Đặt tiêu đề `Authorization: Bearer <token>` trong máy khách Streamable HTTP. Mỗi ứng dụng có token riêng trong 30 ngày. Tạo lại khi đổi quyền. Lưu khi thu hồi. Dịch vụ AI có thể nhận kết quả. Thẻ MCP có thể tách cửa sổ và hiển thị 250 lượt truy cập gần nhất.

“Vì sao F01 chậm?” Xem `launcher_modules`, `launcher_metrics` và `launcher_logs`. Bật chi tiết để đọc nội dung và ngăn xếp. `launcher_topics` và `launcher_gateway_check` đối chiếu quy tắc khi không kết nối thiết bị. Cho phép các ID, kiểm tra thứ tự trong `launcher_plan`, sau đó dùng mã một lần với `launcher_execute` trong 60 giây và duyệt tại máy.

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
