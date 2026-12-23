# Cổng GEM300

[English](GATEWAY_GEM300.md) · [한국어](GATEWAY_GEM300.koKR.md) · [简体中文](GATEWAY_GEM300.zhCN.md) · [日本語](GATEWAY_GEM300.jaJP.md) · [Deutsch](GATEWAY_GEM300.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_GEM300.esES.md)

[Gateway](GATEWAY.viVN.md) · [Launcher](LAUNCHER.viVN.md#gateway-settings) · [MCP](MCP.viVN.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## Kiểm tra ba wafer và trả về đúng khe

Biên dịch giải pháp dưới đây bằng SDK 1.1.4 và chạy một broker cục bộ riêng. Chọn thư mục gốc dự án và `gem300_equipment` trong Launcher. Dò và đăng ký mô-đun theo thứ tự sau.

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

Chọn C# hoặc C++ cho chuyển động. Ví dụ đã có cổng kết nối tại cổng TCP 5502 trên máy, không đăng ký thêm. Bấm lần lượt các nút HMI và chờ Ready trước khi bắt đầu.

Bản demo độc lập cũng có màn hình HSMS và truy vấn MCP chỉ đọc khi cạnh tệp thực thi và DLL của Gateway chỉ có một cặp `gem300.json` và `gem300.csv`. Khi sao chép ứng dụng, hãy sao chép cả thư mục `runtimes`.

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare đối chiếu ID hộp và sơ đồ khe, tạo tác vụ xử lý PJ01 theo công thức INSPECT và đưa vào tác vụ điều khiển CJ01. Accepted cho biết lệnh đã được nhận. Thiết bị xác nhận khi hoàn tất.

Để xem bản tin, đặt `TraceMessages` thành `true` trong `gem300.json` của gateway mẫu rồi khởi động lại mô-đun trước khi thử. Mở lịch sử HSMS trong Launcher để xem yêu cầu của Prepare và Start.

```text
Host             GEM300                   RealLink2
  ├─ S3F17 ──────► FOUP01 + SlotMap  ◄──── gem300/port
  ├─ S16F11 ─────► PJ01 · INSPECT
  ├─ S14F9 ──────► CJ01 · PJ01
  ├─ S16F27 ─────► START ─────────────────► gem300/command
  ◄─ S16F28 ─────┤                  ◄──── gem300/result · Processing
  │              │                  ◄──── gem300/material · Chamber → Carrier
  │              │                  ◄──── gem300/result · Completed
  ├─ S14F1 ──────► PJ01
  ◄─ S14F2 ──────┤ Completed
```

Thử Pause và Resume. Để thử lỗi, bấm Alarm rồi Clear. Kiểm tra vị trí thực của hộp và wafer trước khi chọn Remote và Abort. Lệnh bị gián đoạn không tự gửi lại.

## Cấu hình cổng tích hợp

Thêm GEM300 trong mục cổng kết nối. Đặt HSMS thụ động, danh sách công thức và thời gian chờ. Chọn mô-đun đang chạy rồi mở HSMS → Tác vụ.

Tìm `PJ01` để xem các khe, wafer trong buồng và wafer đã trả về. Trạng thái thiết bị và cổng vẫn hiển thị. **Tạm dừng hiển thị** chỉ dừng cập nhật màn hình. Trước khi tạo lệnh điều khiển, hãy kiểm tra báo cáo cổng mới nhất có khớp với hộp wafer và sơ đồ khe đã xác minh hay không.

Mỗi phiên bản dùng các tệp dưới đây. Điều khiển từ xa mặc định tắt. Chỉ bật trên mạng cách ly đáng tin cậy khi bộ điều khiển có kiểm tra liên động. Khởi động lại cổng sau khi sửa.

Gateway của ví dụ dùng cổng 5502. Cấu hình gateway tích hợp bên dưới dùng cổng 5002. Hãy giữ nguyên tệp cấu hình riêng của ví dụ.

[gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

```text
projects/RealLink1/gateways/Gem300/
    gem300.json
    gem300.csv
    gem300-state.json
```

```json
{
  "ClientId": "Gem300", "Broker": "127.0.0.1", "BrokerPort": 1883,
  "GemBind": "127.0.0.1", "GemPort": 5002, "DeviceId": 0,
  "AllowRemote": false, "Recipes": "INSPECT",
  "MaxAge": "00:00:10", "CommandTimeout": "00:00:10"
}
```

Phân cách ID công thức bằng dấu phẩy. MaxAge giới hạn tuổi dữ liệu thiết bị và cổng nạp. CommandTimeout giới hạn thời gian chờ thiết bị xác nhận, độc lập với thời gian xử lý.

Dùng sáu chủ đề JSON riêng và tắt Retain. Cổng nhận bốn chủ đề đầu và gửi hai chủ đề cuối. Giữ nguyên commandId và processJobId khi trả kết quả. Đưa wafer từ Chamber về Carrier trước khi chuyển wafer kế tiếp.

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (cổng), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

Hỏi “Mô-đun GEM300 nào cần khôi phục?”. Dùng `launcher_gem300` với `ids` và `limit` để xem trạng thái và số tác vụ của mô-đun được phép. ID hộp, công thức và chi tiết tác vụ cần quyền đọc nội dung. Công cụ không gửi lệnh.

Dùng S14F1 để đọc `CurrentProcessJob` và `CompletedCount` của ControlJob, `ChamberSlot` và `ReturnedSlots` của ProcessJob. Stop và Abort chỉ xóa vị trí trong buồng khi khớp hộp chứa và xác nhận `allReturned=true`.

## Phạm vi kiểm thử

Một hộp ở cổng 1 hoặc 2, tối đa 25 khe (1 có wafer, 0 trống). Khởi động thủ công. Gửi Start lần nữa khi tác vụ trước đã xong. Thiết bị báo trạng thái bàn giao. Ví dụ không xử lý tín hiệu điện E84.

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

Quá thời gian chờ, mất kết nối hoặc báo động khi đang chạy sẽ chuyển sang Recovery. Khởi động lại sẽ khôi phục tác vụ rồi chờ dữ liệu cảm biến mới. Abort cần xác nhận mọi wafer đã trở về. Bản sao dự án không chứa trạng thái đang chạy. `Stopped / Aborted → allReturned: true`

Đã thử với tài liệu công khai và host mô phỏng. Chưa kiểm chứng toàn bộ tiêu chuẩn SEMI, bộ vận chuyển thật hay nghiệm thu với host khách hàng. [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
