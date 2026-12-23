# Cổng kết nối SECS/GEM · SecsGemGatewayApp

[English](GATEWAY_SECSGEM.md) · [한국어](GATEWAY_SECSGEM.koKR.md) · [简体中文](GATEWAY_SECSGEM.zhCN.md) · [日本語](GATEWAY_SECSGEM.jaJP.md) · [Deutsch](GATEWAY_SECSGEM.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_SECSGEM.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.viVN.md) · Theo dõi ba wafer vào buồng kiểm tra và trở lại đúng khe ban đầu.

MQTT → SecsGemGatewayApp → HSMS-SS (thụ động) → máy chủ

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Gateway đợi máy chủ điều khiển kết nối. Sau khi kết nối, tắt Retain rồi gửi `25.3` đến `equipment/eq01/state/temperature`. Dùng `S1F3` để hỏi trạng thái số `101`. Tìm `25.3` trong phản hồi `S1F4`.

SVID là mã giá trị trạng thái. CEID là mã sự kiện. RPTID cho biết nhóm giá trị gửi kèm. ALID là mã cảnh báo.

## Cấu hình dự án

1. Chọn dự án trong RealLink2 Launcher và mở **Gateway → SECS/GEM → Ánh xạ**. Nếu bảng ánh xạ trống, chọn **Chèn ví dụ**. Kiểm tra địa chỉ và chủ đề rồi lưu `secsgem.csv` vào thư mục riêng của mô-đun.
2. Cấu hình broker MQTT và các trường `GemBind`, `GemPort`, `DeviceId`, `MaxAge` trong [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json).
3. Thiết bị HSMS-SS thụ động lắng nghe tại `GemBind:GemPort` (ví dụ `127.0.0.1:5001`). Đặt DeviceId giống nhau ở hai phía. Trước khi thử MQTT, host chủ động kết nối rồi gửi lần lượt S1F13 và S1F17.

Kiểm tra các tệp bằng `--check` trước. Lệnh thứ hai kết nối với thiết bị thử nghiệm. Dùng Launcher để chạy và dừng các mô-đun đã đăng ký.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## Bộ định thời và màn hình HSMS

Trong trình khởi chạy, mở **Gateway → SECS/GEM**, nhập mili giây, lưu và khởi động lại mô-đun. `secsgem.json` dùng `TimeSpan`. Máy chủ chủ động đặt thời gian chờ kết nối lại T5.

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | Chờ phản hồi báo cáo, khi hết hạn chuyển sang báo cáo tiếp theo |
| `T6` | 5000 | Chờ phản hồi Linktest |
| `T7` | 10000 | Chờ Select sau khi kết nối |
| `T8` | 5000 | Khoảng cách giữa các byte trong khung |
| `LinkTestInterval` | 60000 | Chu kỳ gửi Linktest |

`LinkTestEnabled` và `TraceMessages` mặc định tắt. Khi T6, T7 hoặc T8 hết hạn, phiên kết thúc và cổng chờ máy chủ tiếp theo. Khung tối đa 2 MiB, không tính trường độ dài.

Chọn một mô-đun SECS/GEM rồi nhấn **HSMS**.

Xem giá trị và đơn vị của SVID và ECID, trạng thái ALID, liên kết CEID với RPTID, các VID và giá trị trong báo cáo.

`—` biểu thị giá trị thiếu hoặc không hợp lệ.

Chỉ xem DVID trong S6F11 của sự kiện tương ứng.

Bật **Nhật ký HSMS / SECS-II** để xem chiều truyền, byte hệ thống, SxFy, bit W và giá trị có kiểu.

Lọc theo ID, chủ đề hoặc SxFy hay tạm dừng hiển thị.

Bộ nhớ lưu 200 mục gần nhất, rút gọn mục dài và ẩn nội dung S7F3 và S7F6.

Các thông điệp khác có thể chứa dữ liệu thiết bị.

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## Chủ đề MQTT

Trong RealLink2 Broker, chọn **Máy khách mới → Kết nối**.

Nhập chính xác chủ đề vào **Chủ đề gửi**, chọn QoS 1, tắt **Lưu giữ** rồi chọn **Gửi**.

Dùng số JSON `25.3` cho SVID 101 và văn bản thuần `PASS` cho CEID 1001.

Nếu MELSEC đã gửi D100 cho cùng chủ đề, bỏ qua bước gửi nhiệt độ.

Gateway đọc trực tiếp JSON trạng thái đó.

| Chủ đề gửi | Dữ liệu | Phản hồi của host |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | Văn bản `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

Truy vấn SVID 101 trong thời hạn MaxAge. Tin nhận tại `equipment/eq01/#` chỉ xác nhận việc chuyển tin qua MQTT. Khi host xác nhận bằng S6F12, nhật ký gateway hiển thị `CEID 1001: accepted`.

### Gửi sự kiện bằng C# · PublishAsync

Thêm gói NuGet `SpiralLab.RealLink2` vào ứng dụng dòng lệnh .NET 10. Ví dụ kết nối tới `127.0.0.1:1883`.

```csharp
using System;
using System.Threading;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-secsgem" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await client.ConnectAsync(timeout.Token);
const QualityOfServiceLevels qos = QualityOfServiceLevels.AtLeastOnce;
await client.PublishAsync("equipment/eq01/state/temperature", 25.3,
    qos, isRetain: false, cancellationToken: timeout.Token);
await client.PublishAsync("equipment/eq01/event/inspection-completed", "PASS",
    qos, isRetain: false, cancellationToken: timeout.Token);
```

## Báo cáo và giới hạn

| Bản tin | Chức năng |
| --- | --- |
| S1F1/13/15/17 | Nhận dạng, thiết lập liên lạc, chuyển ngoại tuyến hoặc trực tuyến |
| S1F3/11, S2F17 | Đọc giá trị theo thứ tự yêu cầu, tên và đơn vị SVID, giờ UTC |
| S2F33/35/37 | Định nghĩa báo cáo, liên kết CEID, bật hoặc tắt thông báo |
| S6F11/12 | Ghi lại các giá trị khi nhận sự kiện và chờ xác nhận |
| S6F15/16, S6F19/20 | Truy vấn theo CEID hoặc RPTID ngay cả khi tắt thông báo |
| S5F1/2, S5F3/5/7 | Phát và xóa cảnh báo, cấu hình thông báo, liệt kê toàn bộ hoặc các cảnh báo được bật |
| S14F1/2 | Đọc theo kiểu, ID và tên thuộc tính ASCII khi để trống phạm vi và bộ lọc |
| S16F19/20 | Liệt kê ProcessJob hiện tại có PRState từ 0 đến 255 |

Ban đầu báo cáo chứa văn bản sự kiện.

Dùng S2F33 để khai báo RPTID 41 chứa VID 101, S2F35 để liên kết với CEID 1001 và S2F37 để bật thông báo.

Gửi lại `PASS` để báo nhiệt độ tại thời điểm nhận sự kiện. Ở chế độ động, sự kiện chưa liên kết có danh sách báo cáo trống.

Yêu cầu hàng loạt không hợp lệ giữ nguyên cấu hình cũ.

Thêm tiền tố `equipment/eq01/` vào từng chủ đề.

Mỗi bản tin thay thế toàn bộ đối tượng.

Dùng chuỗi ASCII, số hữu hạn, giá trị logic hoặc mảng một chiều.

Cập nhật đối tượng và SVID trong thời hạn MaxAge.

SVID thiếu, hết hạn hoặc không hợp lệ trả về danh sách trống.

Cảnh báo chỉ được gửi khi giá trị logic thay đổi.

| Hậu tố chủ đề | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

ID là số nguyên từ 0 đến 4294967295.

Hỗ trợ tổng cộng 256 định nghĩa báo cáo, tối đa 32 báo cáo và 128 giá trị cho mỗi sự kiện, cùng 256 thông báo trong hàng đợi.

Khởi động lại sẽ xóa các định nghĩa.

Dùng S2F43 để lưu tạm tối đa 128 thông báo S5F1 và S6F11 trong bộ nhớ khi ngoại tuyến.

Dùng S6F23 để yêu cầu gửi lại trước khi tiến trình kết thúc.

Các thuộc tính là ví dụ riêng cho từng dự án.

Chọn [GEM300](GATEWAY_GEM300.viVN.md) để xác minh hộp wafer, tạo lệnh và theo dõi wafer. Bộ điều khiển thiết bị quyết định có chạy công thức hay không.

Ví dụ tùy chỉnh chỉ chấp nhận lệnh chẩn đoán từ xa `DEMO_LOG`. Thử `START` trong [ví dụ thiết bị GEM](DEMOS.viVN.md#gem-start).

Host mô phỏng · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

## secsgem.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Svid,101,Double,equipment/eq01/state/temperature,,,C
Svid,102,UInt32,equipment/eq01/state/count,,,pcs
Svid,103,Boolean,equipment/eq01/state/ready,,,
Svid,104,Double,equipment/eq01/state/pressure,,,bar
Svid,105,Ascii,equipment/eq01/state/lotId,,,
Svid,106,Double,equipment/eq01/state/flow,,,L/min
Svid,107,Int32,equipment/eq01/state/encoder,,,pulse
Ecid,401,Double,equipment/eq01/constant/temperatureLimit,,,C
Dvid,301,Ascii,equipment/eq01/event/inspection-completed,,,
Dvid,302,UInt32,equipment/eq01/event/inspection-completed,,,pcs
Event,1001,Ascii,equipment/eq01/event/inspection-completed,,,
Event,1002,Ascii,equipment/eq01/event/carrier-arrived,,,
Event,1003,Ascii,equipment/eq01/event/substrate-moved,,,
Event,1004,Ascii,equipment/eq01/event/process-job-completed,,,
Event,1005,Ascii,equipment/eq01/event/control-job-completed,,,
Alarm,201,Boolean,equipment/eq01/alarm/vacuum,,,
Alarm,202,Boolean,equipment/eq01/alarm/over-temperature,,,
Object,Carrier:FOUP01,Json,equipment/eq01/object/carrier/FOUP01,,,
Object,LoadPort:LP1,Json,equipment/eq01/object/loadport/LP1,,,
Object,Substrate:W01,Json,equipment/eq01/object/substrate/W01,,,
Object,ProcessJob:PJ01,Json,equipment/eq01/object/processjob/PJ01,,,
Object,ControlJob:CJ01,Json,equipment/eq01/object/controljob/CJ01,,,
```

## SEMI E30

Thiết bị thụ động chờ host kết nối.

Dùng S1F13 để thiết lập liên lạc và S1F17 để chuyển sang trực tuyến.

Dùng S2F23 để lấy mẫu SVID 101.

Host phản hồi S6F1 bằng S6F2 và S6F11 bằng S6F12.

Báo cáo ngoại tuyến chỉ lưu trong bộ nhớ.

Mới kiểm tra một số tình huống, chưa xác nhận sự phù hợp E30.

Định nghĩa báo cáo bằng S2F33, liên kết với CEID bằng S2F35 rồi bật bằng S2F37. Đối chiếu giá trị S6F11 với giá trị khi sự kiện xảy ra. Các báo cáo ngoại tuyến sẽ mất khi tiến trình kết thúc.

[Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

| SECS-II | RealLink2 |
| --- | --- |
| S2F23/24 → S6F1/2 | TRID · SVID · 100 ms … |
| S2F29/30 | ECID → ECNAME, UNITS |
| S2F31/32 | `AllowClockSet` · UTC |
| S2F45/46, S2F47/48 | Double · `LimitEventId` |
| S2F43/44 → S6F23/24 | S5F1, S6F11 · RAM × 128 |
| S7F1/3/5/17/19 | `AllowProgramTransfer` · RAM × 16 · 1 MiB |
| S2F41/42, S10F3/4 | `HandleGemRequestAsync` · DEMO_LOG |

## SECS/GEM · CEID 1001

Sự kiện 1001 chứa kết quả và số lượng trong cùng một bản tin. Tạo báo cáo 41 với VID 101, 301, 302 và 401, liên kết với 1001 rồi bật sự kiện. Giá trị thiếu được để trống. Mặc định, hằng số thiết bị chỉ cho phép đọc. Dùng Constants để yêu cầu bộ điều khiển thay đổi giá trị.

| ID | SECS-II | MQTT / JSON |
| --- | --- | --- |
| SVID 101 | S1F3 → S1F4 | `equipment/eq01/state/temperature` → 25.3 |
| ECID 401 | S2F13 → S2F14 | `equipment/eq01/constant/temperatureLimit` → ECVAL 38.5 |
| DVID 301, 302 | S1F21 → S1F22 | DVVAL `"PASS"`, 7 |
| CEID 1001 | S1F23 → S1F24 | `equipment/eq01/event/inspection-completed` |
| RPTID 41 | S2F33 → S2F35 → S2F37 | S6F11 → S6F12 |
| ALID 201 | S5F1 → S5F2 | `equipment/eq01/alarm/vacuum` → true / false |

```json
{"data":{"301":"PASS","302":7}}
```

## Bộ điều khiển quyết định có chấp nhận START hay không

Thêm các dòng sau vào `secsgem.csv` trong dự án thử nghiệm cách ly. Bắt đầu với ba dòng đầu. Giữ ECID 401 nếu dùng Constants. Chỉ một mô-đun được trả lời trên mỗi chủ đề yêu cầu. Khi đã đăng ký lệnh, các lệnh ngoài danh sách bị từ chối kể cả khi có hàm xử lý riêng.

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

Sau S1F13 và S1F17, gửi trạng thái dưới đây đến `cell/equipment` mà không giữ lại tin nhắn. Chu kỳ phải ngắn hơn `MaxAge`. Kiểm tra `online`, `remote` và `equipmentFresh` trên `cell/gem`. Khi `remote=false`, START trả HCACK 2 và không đến bộ điều khiển.

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

Cho phép điều khiển từ xa rồi gửi START qua S2F41. Bộ điều khiển kiểm tra liên động và dùng `ReplyAsync` để trả lời yêu cầu gốc với cùng `commandId`. HCACK 4 cho biết đã nhận lệnh. Báo hoàn tất bằng sự kiện riêng. Nếu sai ID hoặc không có phản hồi trong nửa T3 (tối đa 5 giây), mã trả về là 2. Hệ thống không tự gửi lại. Hãy kiểm tra trạng thái trước khi thử lại.

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants cần Remote. Áp dụng toàn bộ thay đổi cùng lúc rồi gửi ECVAL thực về chủ đề gốc. Terminal gửi một hoặc nhiều dòng đến HMI ở trạng thái Online. Chỉ trả 0 khi đã áp dụng hoặc hiển thị thành công. Thay `abc` bằng ID nhận được.

HSMS vẫn ở chế độ thụ động. Bật `InitiateCommunication` để thiết bị gửi S1F13 sau Select. `PersistReports` lưu S2F33/35/37 vào `secsgem-reports.json`. Khi đổi ID thiết bị hoặc ánh xạ biến hay sự kiện, hãy sao lưu và di chuyển tệp cũ rồi định nghĩa lại báo cáo. S6F17/21 trả về cả ID và giá trị. S9F1/3/5/7/9 lần lượt báo lỗi ID, luồng, hàm, dữ liệu và quá thời gian. Kiểm tra với host thực tế trước khi sử dụng.

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## Tùy chỉnh ví dụ trong Visual Studio

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến. Chỉnh sửa lớp `EquipmentBehavior` trong [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) cho phù hợp với thiết bị.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
