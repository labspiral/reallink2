# RealLink2 MCP — Kiểm tra thiết bị bằng AI

[English](MCP.md) · [한국어](MCP.koKR.md) · [简体中文](MCP.zhCN.md) · [日本語](MCP.jaJP.md) · [Deutsch](MCP.deDE.md) · [Español](MCP.esES.md)

[README](README.viVN.md) · [Broker](BROKER.viVN.md) · [Launcher](LAUNCHER.viVN.md)

Model Context Protocol (MCP) cho phép công cụ AI trên máy này đối chiếu chủ đề của broker với nhật ký của launcher. Hãy bắt đầu với quyền chỉ đọc.

> Vision báo khung F01 chậm. Hãy đối chiếu thời gian nhận với lỗi của Vision và nêu những điều chưa thể xác minh. Giữ nguyên trạng thái các mô-đun.

## Ứng dụng và địa chỉ mặc định

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

Trong **Cài đặt → MCP** của dự án, bật dịch vụ, tạo token, sao chép ngay rồi lưu. Đặt tiêu đề `Authorization: Bearer <token>` trong máy khách Streamable HTTP. Mỗi ứng dụng có token riêng trong 30 ngày. Tạo lại khi đổi quyền. Lưu khi thu hồi. Dịch vụ AI có thể nhận kết quả. Thẻ MCP có thể tách cửa sổ và hiển thị 250 lượt truy cập gần nhất.

## 1. Broker

Nhập `equipment/eq01/` để xem `equipment/eq01/motion/X` và loại `equipment/eq02/motion/X`. Để trống để xem mọi chủ đề. Kết thúc tiền tố bằng `/` và không dùng `+` hoặc `#`. **Xem một phần nội dung** cho phép xem số, giá trị đúng/sai và các trường JSON như `frame` và `value` trong tin nhắn tối đa 4.096 byte. Thêm chủ đề vào danh sách theo dõi không làm thay đổi giá trị.

“Vision đã gửi khung F01 chưa?” Kiểm tra `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` và `broker_retained`. Tiền tố chủ đề ẩn danh sách máy khách và tổng số chung. Cho phép trường JSON để xem `frame`. Phê duyệt tại máy khi thêm theo dõi. Chỉ thử gửi hoặc yêu cầu JSON từng lần trong dự án `test-` cô lập dùng địa chỉ vòng lặp và tiền tố `test/`. Không tự gửi lại khi chưa rõ kết quả.

Dùng `broker_topology` với truy vấn sau để tìm bên đăng ký `test/axis/x`. Tiền tố chủ đề giới hạn sẽ ẩn ID bên đăng ký. So sánh mã băm tương quan trong `broker_traffic`. Bản ghi chỉ lưu trên máy.

`broker_topology` · `{"search":"test/axis/+"}`

[Sơ đồ thiết bị](BROKER.viVN.md#topology) · [Ghi theo điều kiện và phát lại ngoại tuyến](BROKER.viVN.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

Để tìm máy khách kết nối lại trước khi hết hạn, xem `broker_health` và `broker_client_timeline`. `broker_transactions` hiển thị phản hồi và `broker_topology` hiển thị khoảng cách giữa các lần nhận. Gọi `broker_explorer` với `{"path":"motion"}` để xem cấp tiếp theo.

Khi đặt tiền tố, trạng thái toàn cục và lịch sử máy khách bị ẩn. Cả hai chủ đề của giao dịch phải nằm trong phạm vi cho phép. `broker_topics` và `broker_retained` chỉ trả về các trường được phép khi có quyền đọc nội dung. Các truy vấn này không thể xóa hay phát lại.

[`broker_transactions`](BROKER.viVN.md#sessions) · `{"search":"motion/x/#","limit":10}`

Nếu máy khách mới nhận giá trị cũ, hãy thử [bài thực hành lưu giữ](BROKER.viVN.md#retained-example). Truyền `{"topics":["test/fields"]}` cho cả `broker_topics` và `broker_retained`. Công cụ đầu tìm giá trị gần nhất trong lịch sử liên lạc. Công cụ sau kiểm tra giá trị lưu cho người đăng ký mới. Lịch sử trống chưa đủ để kết luận giá trị đã bị xóa.

## 2. Launcher

Tìm chủ đề rồi kiểm tra nhật ký gần thời điểm nhận. Chỉ biết ID máy khách thì chưa thể xác nhận đã nhận tin. Cần cho phép đọc nội dung nhật ký để tìm tin nhắn.

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

“Vì sao F01 chậm?” Xem `launcher_modules`, `launcher_metrics` và `launcher_logs`. Bật chi tiết để đọc nội dung và ngăn xếp. `launcher_topics` và `launcher_gateway_check` đối chiếu quy tắc khi không kết nối thiết bị. Cho phép các ID, kiểm tra thứ tự trong `launcher_plan`, sau đó dùng mã một lần với `launcher_execute` trong 60 giây và duyệt tại máy.

Trong `launcher_gateway_check`, `expectsReply` cho biết có cần bộ điều khiển trả lời hay không. `elementCount` cho biết số giá trị đã đặt. Phép kiểm tra chỉ đọc ánh xạ và không gửi lệnh đến thiết bị.

Hỏi “Mô-đun GEM300 nào cần khôi phục?”. Dùng `launcher_gem300` với `ids` và `limit` để xem trạng thái và số tác vụ của mô-đun được phép. ID hộp, công thức và chi tiết tác vụ cần quyền đọc nội dung. Công cụ không gửi lệnh. `equipmentFresh` và `portFresh` cho biết báo cáo thiết bị và báo cáo cổng còn hiệu lực hay không. Nếu `equipmentFresh` không có giá trị thì cổng kết nối chưa cung cấp thông tin này. [GEM300](GATEWAY_GEM300.viVN.md)

`launcher_modules` trả về các mô-đun được phép theo thứ tự danh sách. `Order` là số thứ tự hàng, `scheduled` cho biết mô-đun có khởi động cùng thiết bị hay không và `Health` cho biết trạng thái vòng điều khiển. `launcher_plan` chỉ khởi động các ID đã chọn theo thứ tự danh sách, dừng và đặt lại theo thứ tự ngược lại.

Chỉ xuất ZIP và ký hiệu trên Launcher cục bộ. MCP không cho tải các tệp này.

[Thứ tự mô-đun · ZIP chẩn đoán](LAUNCHER.viVN.md#module-order) · [Tình trạng vòng điều khiển](LAUNCHER.viVN.md#health) · [Tô sáng nhật ký của nhiều mô-đun](LAUNCHER.viVN.md#log-filter)

Hãy hỏi “Vision đang có cảnh báo nào và trước đó đã xảy ra gì?” Dùng `launcher_alarms` để xem cảnh báo hiện tại cùng giờ xác nhận và `launcher_timeline` để xem thay đổi mới nhất trước. Cả hai chỉ đọc mô-đun được phép. Cần quyền xem chi tiết nhật ký để đọc nội dung. Dòng thời gian nhận tham số `since` theo ISO 8601. Chỉ có thể xác nhận, cập nhật hoặc khôi phục trong trình khởi chạy.

## Kiểm tra kết nối

Nếu gặp lỗi 401, hãy kiểm tra ứng dụng, dự án và thời hạn của mã truy cập. Nếu thiếu công cụ, kiểm tra quyền và tiền tố rồi kết nối lại. Không ghi mã thật trong câu hỏi hoặc mã nguồn.
