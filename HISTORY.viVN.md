# RealLink2 · Lịch sử thay đổi

[English](HISTORY.md) · [한국어](HISTORY.koKR.md) · [简体中文](HISTORY.zhCN.md) · [日本語](HISTORY.jaJP.md) · [Deutsch](HISTORY.deDE.md) · [Español](HISTORY.esES.md)

[README](README.viVN.md)

## v1.1.4 (2026.12.23)

- Bổ sung phản hồi điều khiển và khôi phục cấu hình báo cáo SECS/GEM, gửi khi giá trị PLC và OPC UA thay đổi, hỗ trợ mảng trên máy chủ OPC UA.
- GEM300 kiểm tra lại hộp wafer và sơ đồ khe trước khi tạo lệnh điều khiển. Khi tìm lệnh trong Launcher, bạn vẫn thấy vị trí wafer và trạng thái khôi phục.

## v1.1.3 (2026.12.22)

- Cổng GEM300 theo dõi hộp wafer, từng wafer và tác vụ. Launcher và MCP hiển thị tiến độ và trạng thái khôi phục.

## v1.1.2 (2026.12.21)

- Trong phần truy vết của Broker, bạn có thể phát lại nhiều chủ đề, xuất các bản tin đã chọn rồi nhập lại.

## v1.1.1 (2026.12.21)

- Broker hỗ trợ duyệt cây chủ đề và tạm dừng cuộn khi truy vết. Cả Broker và Launcher đều cải thiện cách di chuyển bằng bàn phím.

## v1.1.0 (2026.12.21)

- Broker hiển thị chủ đề theo từng mũi tên. Launcher nhóm các sự kiện gần nhau và khóa cấu hình mô-đun khi máy chạy.

## v1.0.11 (2026.12.18)

- Broker hiển thị tình trạng liên lạc, lịch sử kết nối và phản hồi lệnh. Có thể duyệt chủ đề, so sánh các trường và quản lý giá trị lưu giữ.

## v1.0.10 (2026.12.18)

- Trình khởi chạy hiển thị cảnh báo đang có và diễn biến trạng thái của từng mô-đun. Bạn có thể cập nhật mô-đun đã dừng hoặc khôi phục bản sao lưu.

## v1.0.9 (2026.12.18)

- Broker ghép sơ đồ với truy vết và theo dõi với xu hướng. Khung nhìn được lưu theo dự án và bản tin mới xuất hiện ở cuối danh sách.
- Launcher khởi động theo thứ tự danh sách và hiển thị cảnh báo, lỗi gần nhất cùng số đo của mô-đun đã chọn.

## v1.0.8 (2026.12.18)

- Broker hiển thị tuyến truyền trực tiếp, lưu bố cục theo dự án và cho phép tách sơ đồ và trang theo dõi thành cửa sổ riêng.
- Launcher khởi động mọi mô-đun đã bật theo quan hệ phụ thuộc và xuất nhật ký, bản kết xuất nhỏ và ký hiệu vào ZIP chẩn đoán.
- Ứng dụng khách .NET đã tích hợp MQTTnet. Hãy biên dịch lại ứng dụng với các kiểu QoS, tin nhắn và sự kiện của RealLink2.

## v1.0.7 (2026.12.17)

- Broker ghi bản tin, lưu các sự kiện trước và sau điều kiện kích hoạt và phát lại ngoại tuyến.

## v1.0.6 (2026.12.17)

- Broker hiển thị sơ đồ thiết bị và theo dõi bản tin giữa các mô-đun.

## v1.0.5 (2026.12.17)

- Launcher hỗ trợ quan hệ phụ thuộc, hồ sơ khởi động và báo cáo chẩn đoán.

## v1.0.4 (2026.12.17)

- Broker có đồ thị xu hướng và chẩn đoán chủ đề. Launcher theo dõi vòng điều khiển.
- Đã bỏ chức năng ẩn chủ đề đã chọn. Xóa nội dung tìm kiếm để xem lại tất cả chủ đề.
- Nhật ký Launcher hỗ trợ tự động cuộn, lọc và tô sáng nhiều mô-đun.

## v1.0.3 (2026.12.16)

- Launcher kiểm tra broker trước khi khởi động và cho phép dừng ngay khi vừa mở. Broker và Launcher hiển thị hàng đã chọn theo cùng một cách.
- Mọi ví dụ thiết bị đều có mô-đun chuyển động C# và C++. HMI GEM hiển thị trạng thái giao tiếp, điều khiển và xử lý.

## v1.0.2 (2026.12.16)

- Các demo trên máy tính dùng chủ đề riêng cho lệnh di chuyển, trạng thái, vị trí và kết quả.

## v1.0.1 (2026.12.15)

- Đã sửa lỗi mô-đun thoát bất ngờ khi khởi động từ Launcher lúc Broker chưa chạy.
- Khi tìm mô-đun, bạn có thể chọn một tệp cho mỗi thư mục mô-đun, kể cả các tệp trong thư mục con.

## v1.0.0 (2026.12.15)

- Phiên bản đầu tiên
