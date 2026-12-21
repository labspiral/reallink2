# Vận hành broker MQTT RealLink2

[English](BROKER.md) · [한국어](BROKER.koKR.md) · [简体中文](BROKER.zhCN.md) · [日本語](BROKER.jaJP.md) · [Deutsch](BROKER.deDE.md) · [Español](BROKER.esES.md)

[README](README.viVN.md) · [Bắt đầu nhanh](README.viVN.md#start) · [Trình khởi chạy](LAUNCHER.viVN.md) · [Ví dụ](DEMOS.viVN.md)

RealLink2 Broker (`SpiralLab.RealLink2.Broker`) chuyển tiếp bản tin MQTT và lưu giá trị được giữ lại. Quản lý mô-đun và ánh xạ gateway trong [Trình khởi chạy](LAUNCHER.viVN.md).

Thẻ **Chủ đề** luôn hiển thị ngay cả khi bạn chưa tạo máy khách thử nghiệm.

## Cài đặt và khởi động broker

Tải bộ cài chung cho RealLink2 Broker và Launcher trên Windows x64 từ [GitHub Releases](https://github.com/labspiral/reallink2/releases).

Server và Launcher đều được chọn mặc định.

Bỏ chọn thành phần không cần cài.

Cài .NET 10 Desktop Runtime và ASP.NET Core 10 Runtime (x64) trước.

Dùng mạng thử nghiệm cách ly vì broker cho phép kết nối TCP ẩn danh không mã hóa.

Mở **RealLink2 Broker** từ màn hình nền hoặc menu Start của Windows. Nếu đã cài vào thư mục mặc định, bạn cũng có thể chạy lệnh sau.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

1. **Dự án → Chạy broker** · `127.0.0.1:1883`
2. Sau khi chạy ví dụ, chọn `equipment/axis/0/speed` để xem `12.5`. Nhấp tiêu đề cột để sắp xếp, kéo cạnh để đổi độ rộng. Hàng được chọn và hàng vừa cập nhật có màu khác nhau. Bật danh sách máy khách và đổi giao diện ở thanh trạng thái.
3. Đóng cửa sổ vẫn giữ broker chạy ở khay hệ thống. Di chuột để xem trạng thái và số kết nối, nhấp để mở lại. Nhấp chuột phải và xác nhận để thoát. Phiên bản hiện ở menu khay và thanh trạng thái.

<a href="https://github.com/user-attachments/assets/8f5c627a-f6ee-4b88-9951-3a7b894b8b75"><img src="https://github.com/user-attachments/assets/8f5c627a-f6ee-4b88-9951-3a7b894b8b75" width="760" alt="Biểu đồ xu hướng và chẩn đoán chủ đề"></a>

## Giấy phép và thời gian dùng thử broker

Nếu đã có khóa cấp phép SpiralLab.Sirius3 hợp lệ, bạn có thể dùng RealLink2 Broker miễn phí mà không cần mua thêm giấy phép.

[Toàn văn thỏa thuận cấp phép broker](LICENSE.viVN.md)

Chỉ broker kiểm tra khóa USB. Khóa hợp lệ cho phép chạy không giới hạn thời gian. Nếu không có khóa, hộp thoại thông báo broker đang chạy ở chế độ dùng thử 30 phút. Thanh trạng thái phía dưới hiển thị thời gian còn lại. Đổi dự án hoặc khởi động lại kết nối không đặt lại đồng hồ. Khi hết giờ, broker ngừng liên lạc, hiện cảnh báo và tự thoát sau 10 giây kể cả khi đang ẩn ở khay hệ thống.

## Thử trước khi viết mã

Camera ở trạm A vừa kiểm tra một linh kiện. Hãy hiển thị kết quả đạt lên màn hình.

**Topic** là tên mà hai ứng dụng dùng chung. Cả hai dùng `demo/result`.

**Payload** là nội dung cần gửi. JSON đặt tên cho từng giá trị. `station` cho biết trạm kiểm tra. `ok` là `true` nếu đạt và `false` nếu không đạt.

```json
{"station":"A","ok":true}
```

1. Mở một máy khách thử nghiệm và kết nối. Đăng ký `demo/result` để báo cho broker biết bạn muốn nhận tin nào.
2. Kết nối máy khách thứ hai với ID khác. Chọn JSON rồi gửi nội dung trên đến `demo/result`. Tắt Retain.
3. Máy khách đầu tiên sẽ hiện `A` và `true`. Đổi `true` thành `false` rồi gửi lại và xem kết quả.

Với QoS 1, broker xác nhận đã nhận tin. Một tin có thể đến hai lần. Khi tắt Retain, broker không giữ tin này cho người đăng ký sau.

> Chưa thấy tin? Kiểm tra địa chỉ, cổng và chữ hoa, chữ thường của topic. Khi tắt Retain, người đăng ký sau không nhận được tin cũ. Hãy đăng ký trước rồi gửi lại.

[.NET / Native C API](API.viVN.md)

## Các nút dùng để làm gì?

Di chuột lên biểu tượng để xem chức năng. Nhấn bánh răng để mở phần cài đặt. Trong trình soạn thảo, nhấn đĩa mềm để lưu hoặc đồng hồ để gọi lại nội dung vừa gửi.

- **Tìm chủ đề** · Tìm theo tên hoặc bộ lọc MQTT. Dùng + cho một cấp, # cho các cấp còn lại và OR để kết hợp các lựa chọn. `motor OR line/+/state OR vision/#`
- **Xóa lịch sử** · Xóa lịch sử theo dõi. Giữ danh sách theo dõi và giá trị lưu giữ.
- **Chế độ xem dữ liệu** · Tối đa 8.192 chủ đề, xem trước 1,024 Bytes hoặc 4,096 Bytes từ bản tin tiếp theo sau khi thêm vào danh sách theo dõi.
  - Nhấp đúp dòng lịch sử để xem dữ liệu gốc và JSON tới 262,144 Bytes.
  - Chi tiết cũ mất khi bộ đệm đầy.
  - Tạm dừng chỉ ngừng cập nhật màn hình.
- **Mở rộng** · Mở bản chụp trong cửa sổ có thể thay đổi kích thước · `Ctrl+F` → Tìm trong dữ liệu · `F3` → Tiếp · **Ngắt dòng**

Các mục mới xuất hiện ở cuối danh sách **Lưu lượng**, danh sách nhận của máy khách thử nghiệm và nhật ký MCP. Cuộn lên để giữ vị trí đang đọc. Quay lại cuối danh sách để tiếp tục theo dõi các mục mới.

<a id="watch-list"></a>

## Theo dõi nhiều giá trị cùng lúc

Thẻ **Theo dõi** phía dưới hiển thị giá trị mới nhất của nhiều chủ đề. Bạn không cần tạo máy khách thử nghiệm hay đăng ký nhận riêng.

1. Kéo dòng `equipment/axis/0/speed` từ **Chủ đề** vào **Theo dõi**. Bạn cũng có thể nhấp chuột phải và chọn **Thêm vào danh sách theo dõi** hoặc chọn dòng rồi nhấn `Insert`.
2. Gửi `12.5` rồi gửi `13` đến cùng chủ đề. Khi bật hiệu ứng, số `13` trong cột **Giá trị mới nhất** sẽ sáng lên khoảng 2 giây. Gửi lại `13`, thời gian ở cột **Nhận lần cuối** sẽ sáng lên 0,5 giây. Trong bảng chủ đề và danh sách theo dõi, hàng đã chọn giữ nguyên màu. Ô vừa cập nhật có nền bo góc. Trên hàng đã chọn, chỉ đường viền của ô được tô sáng.

- Để thêm chủ đề trước khi nhận tin đầu tiên, nhập tên chính xác vào ô tìm kiếm và nhấn `Enter` khi không có kết quả. Nếu chỉ có kết quả khớp một phần, `Enter` sẽ không thêm chủ đề.
- Tìm `equipment/axis/+/speed` rồi nhấn **+ Kết quả**. Chỉ các chủ đề hiện có được thêm, mỗi chủ đề một lần. Khi có trục mới, hãy lặp lại thao tác này. Xóa từ khóa không làm mất danh sách.
- Kéo dòng hoặc chọn một dòng rồi nhấn `Alt+↑` hay `Alt+↓` để đổi thứ tự. Nhấn **↗** để mở cửa sổ riêng. Bạn có thể kéo chủ đề vào đó. Đóng cửa sổ để trở về thẻ ban đầu.
- Ô giá trị hiển thị một dòng văn bản từ tối đa 256 byte đầu tiên. Nhấp đúp vào dòng để xem nội dung tại thời điểm đó. Khi tạm dừng màn hình theo dõi, danh sách cũng ngừng cập nhật. MQTT vẫn hoạt động.
- Chọn nhiều dòng bằng `Ctrl` hoặc `Shift` rồi nhấn **Xóa** hoặc phím `Delete`. **Xóa tất cả** yêu cầu xác nhận. Cả hai thao tác đều giữ nguyên chủ đề và giá trị lưu giữ.

Mỗi dự án lưu danh sách và thứ tự riêng. Sau khi khởi động lại, các giá trị lưu giữ còn hạn hiện ngay. Những dòng khác chờ tin mới.

<a id="trend"></a>

## Đồ thị và chẩn đoán chủ đề

**Theo dõi** và **Xu hướng** dùng chung một thẻ. Khi chưa thêm tín hiệu, hãy chọn một dòng có giá trị số hoặc đúng/sai để xem biểu đồ. Dùng ↗ để mở riêng từng bảng.

Chọn chủ đề hoặc kéo một dòng theo dõi vào **Xu hướng**. Với `{"axis":{"x":25},"ready":true}`, thêm riêng `axis.x` và `ready`. Để trống trường nếu chỉ có một số hoặc giá trị logic. Từ bản tin tiếp theo, mỗi tín hiệu có thang đo riêng.

Thêm tín hiệu rồi gửi lần lượt hai giá trị sau. Vị trí tăng lên trong khi tín hiệu sẵn sàng giảm từ 1 xuống 0.

```json
{"axis":{"x":25},"ready":true}
```

```json
{"axis":{"x":60},"ready":false}
```

Nhấp để tạm dừng và di chuột để đo chênh lệch thời gian. Giữ Ctrl và lăn chuột để dịch thời gian. Đổi khoảng thời gian để phóng to và xuất phần đang xem ra CSV. Tối đa 8 tín hiệu, mỗi tín hiệu lưu 8.192 mẫu gần nhất. Bỏ qua mẫu hiển thị không chứng minh mất bản tin MQTT.

Mở `topics.csv` của dự án Launcher trong **Chẩn đoán**. Kiểm tra chủ đề chưa thấy bản tin, không có bên nhận, nhiều bên gửi trong 30 giây, sai định dạng hoặc Retain. Số máy đang kết nối có bộ lọc khớp gồm cả `+` và `#`, không xác nhận ứng dụng đã xử lý. Hệ thống kiểm tra bản tin đầy đủ mới đến 64 KiB và chỉ so sánh kiểu gốc của JSON.

Chu kỳ dự kiến được lưu theo dự án và không làm thay đổi tần suất phát bản tin. Chọn dòng và áp dụng `100` ms. Sau hơn 300 ms không có dữ liệu mới, cảnh báo chậm sẽ hiện. Tần suất vượt hai lần mục tiêu (ít nhất 3 bản tin) sẽ hiện cảnh báo trong 3 giây. Đặt `0` cho sự kiện.

<a href="https://github.com/user-attachments/assets/742d54cb-d8c8-4468-94d6-b4af68508b94"><img src="https://github.com/user-attachments/assets/742d54cb-d8c8-4468-94d6-b4af68508b94" width="830" alt="Biểu đồ xu hướng và chẩn đoán chủ đề · test/axis/x"></a>

<a id="sessions"></a>

## Tìm nguyên nhân khi chưa thấy phản hồi

Chọn mô-đun trong **Tô pô**. **Chẩn đoán** cho biết khoảng cách trung bình và lớn nhất giữa các lần nhận. Độ dao động là độ lệch chuẩn của các khoảng này. Ba lần kết nối lại trong một phút được đánh dấu không ổn định. Nhàn rỗi nghĩa là gần đây chưa thấy lưu lượng.

Chọn một dòng trong **Máy khách**. Thanh thời gian hiển thị kết nối, gián đoạn và thay đổi đăng ký. Δt khi ngắt kết nối là thời lượng phiên, khi kết nối lại là thời gian gián đoạn. Lưu 4.096 sự kiện gần nhất.

**Giao dịch** ghép phản hồi MQTT 5 bằng chủ đề phản hồi và dữ liệu tương quan. Với JSON, gửi `{"id":"m7","command":"Move","position":100}` đến `motion/x/cmd` và trả về cùng `id` qua `motion/x/result`. ≈ là bước suy đoán. Nếu hết hạn mà chưa thấy phản hồi, hãy kiểm tra máy trước khi gửi lại.

Nạp CSV sau trong **Chẩn đoán → Lược đồ chủ đề** để dùng tên riêng. Trả về cùng `CaptureId` trong kết quả. Phân tách các chủ đề tiến trình bằng `|`.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description,ResultTopic,IdField,TimeoutMs,ProgressTopics
vision/trigger,motion,vision,JSON,CaptureId,"{""CaptureId"":42}",,1,false,Camera,vision/result,CaptureId,2000,vision/state
```

Tệp `monitor.json` của dự án lưu chu kỳ, thời hạn và quy tắc ghép. Mỗi phiên mới bắt đầu với lịch sử trống. Lưu tối đa 1.024 giao dịch, mỗi giao dịch tối đa 24 bước. Bỏ qua lệnh lưu giữ và chỉ phân tích JSON đầy đủ tối đa 64 KiB.

<a id="retained-example"></a>

## Vì sao máy khách mới nhận giá trị cũ

1. Trong dự án thử nghiệm riêng, bật **Lưu giữ** và gửi bản tin đầu đến `test/fields`.

   `{"axis":{"x":12},"flags":[true,false]}`

2. Trong **Chủ đề → Duyệt**, mở `test` và chọn `fields`. Bật **So sánh** trong **Dữ liệu → Trường** để lấy giá trị hiện tại của tối đa 512 trường làm mốc. Các nhánh khác vẫn mở. Dùng ← để thu gọn và → để mở rộng. Chọn `#` để xem mọi chủ đề. Dùng ↑ và ↓ để chuyển từng dòng, Page Up và Page Down để chuyển từng trang.
3. Tắt lưu giữ và gửi bản tin thứ hai đến cùng chủ đề. `/axis/x` đổi từ 12 thành 55. Cả hai phần tử của `flags` đều biến mất.

   `{"axis":{"x":55}}`

4. Làm mới **Lưu giữ** và đăng ký bằng máy khách mới. Bản tin mới nhất chứa 55 nhưng máy khách nhận giá trị đã lưu là 12.

Để dọn dữ liệu thử, hãy dừng Broker, chỉ chọn `test/fields` trong **Lưu giữ** và xác nhận xóa. Tên chủ đề và mục theo dõi vẫn còn.

<a id="topology"></a>

## Tô pô · Theo dõi bản tin

Kết nối hai máy khách thử nghiệm Motion và HMI. Cho HMI đăng ký `test/axis/+` rồi dùng Motion phát số `40` đến `test/axis/x`.

Chọn `Motion` trong sơ đồ để chỉ xem các tuyến liên quan. Di chuột lên mũi tên **Motion → HMI** để xem chủ đề và tốc độ. Nhấp vào mũi tên để lọc chủ đề theo hướng này. Nhấp lại để hiện mọi tuyến.

↑ là số tin phát mỗi giây, ↓ là số tin khớp đăng ký mỗi giây. Đường càng dày thì lưu lượng càng lớn. Màu xám chỉ trạng thái chờ, màu đỏ báo sự cố và nét đứt cho biết bên phát đang ngoại tuyến. Hãy kiểm tra việc nhận tin ở ứng dụng đăng ký.

Kéo thẻ để di chuyển mô-đun. Cuộn chuột để thu phóng tại con trỏ. Giữ nút chuột giữa và kéo để di chuyển khung nhìn. **Vừa cửa sổ** hiển thị đủ các thẻ đang xem và giữ nguyên vị trí của chúng.

Mỗi dự án lưu vị trí thẻ, mức thu phóng và tâm khung nhìn trong `topology.json`. **Tự sắp xếp** đặt lại bố cục và khung nhìn.

Mở thẻ đầu tiên **Tô pô**. Chọn chủ đề bên phải để lọc phần **Truy vết** bên dưới. Chọn bản tin để đọc nội dung. Dùng **Cùng ID** để ghép yêu cầu và phản hồi. Tắt **Chi tiết** để mở rộng sơ đồ hoặc tách một bảng bằng ↗. Đóng cửa sổ để gắn lại.

Chọn một dòng hoặc cuộn lên để giữ nguyên màn hình trong khi hệ thống vẫn ghi tin. Bật lại **Theo dõi** để xem tin mới nhất khớp với bộ lọc.

Chọn một bản tin trong phần truy vết. Gốc hiển thị nội dung lúc nhận, còn JSON thêm thụt lề. Số 860 giống nhau ở cả hai chế độ. Chi tiết cho biết bên gửi, bên đăng ký phù hợp, QoS và ID yêu cầu. Nút sao chép lấy nội dung đang hiển thị. Dữ liệu nhị phân hiển thị ở dạng thập lục phân. Với nội dung lớn hơn 16 KiB, chỉ 16 KiB đầu được lưu. Nội dung bị cắt sẽ không được định dạng JSON.

<a id="trace"></a>

### Ghi theo điều kiện và phát lại ngoại tuyến

Bật **Điều kiện chụp**. Trong **Truy vết**, nhập `test/axis/x`, `>`, `80`, đặt trước và sau là 2 rồi chọn **Đặt điều kiện**. Gửi 25, 60, 82, 76, 77. Dấu ◆ chỉ 82. Bản tin trước và sau có thể thuộc chủ đề khác. Bạn cũng có thể ghi và dừng thủ công.

<a href="https://github.com/user-attachments/assets/68811d9c-8cda-4743-a918-bfac3d6a39e0"><img src="https://github.com/user-attachments/assets/68811d9c-8cda-4743-a918-bfac3d6a39e0" width="830" alt="Ghi theo điều kiện và phát lại ngoại tuyến · test/axis/x &gt; 80"></a>

#### Chỉ phát lại các chủ đề đã chọn

1. Dừng ghi hoặc chọn **Nhập tệp** để mở tệp `.rltrace`. Bạn có thể mở cả bản ghi đầy đủ và bản ghi đã lọc khi Broker đang dừng. Thao tác nhập sẽ thay thế bản ghi hiện tại. Nếu cần giữ lại, hãy chọn **Lưu tất cả** trước.
2. Chọn **Chủ đề → Bỏ chọn tất cả** rồi đánh dấu `motion/x/state` và `motion/x/position`. Chọn `motion/x` sẽ bao gồm mọi chủ đề con. Dòng `= motion/x` chỉ chọn chủ đề có đúng tên đó.
3. Chọn **Áp dụng → Phát**. Bản tin của hai chủ đề giữ nguyên thứ tự và khoảng thời gian ban đầu. Bạn có thể xem từng bản tin hoặc phát ở tốc độ từ ¼ đến 4 lần. Khi phát lại, Broker không gửi bản tin MQTT.

**Xuất phần đã chọn** lưu các bản tin còn trong danh sách sau khi chọn chủ đề và tìm kiếm vào một tệp riêng. **Lưu tất cả** lưu toàn bộ bản ghi. Để xem lại tất cả, xóa nội dung tìm kiếm rồi chọn **Chủ đề → Chọn tất cả → Áp dụng**.

Hãy bảo vệ tệp vì tệp có chứa nội dung bản tin. Giới hạn là 2.048 bản tin, tổng cộng 8 MiB và tối đa 16.384 byte nội dung mỗi bản tin. Kiểm tra số bản tin bị bỏ qua và lưu trước khi ghi lại hoặc đổi dự án.

## Máy khách mới

Nhấn **Mở trong cửa sổ riêng** (↗) trên thẻ máy khách hoặc lịch sử lưu lượng để xem nhiều cửa sổ cùng lúc.

Nhấn **Gắn lại thẻ** hoặc dấu × của cửa sổ để trở về thẻ cũ mà vẫn giữ kết nối, đăng ký, bản nháp và lịch sử.

Dấu × trên thẻ máy khách sẽ ngắt kết nối.

**Dữ liệu** (↗) · Khi tách cả năm bảng phía dưới, danh sách chủ đề sẽ mở rộng xuống dưới. Cửa sổ dữ liệu cập nhật theo chủ đề đã chọn và giữ nội dung tìm kiếm cùng chế độ xem khi gắn lại.

Mở hai thẻ và kết nối bằng hai ID khác nhau. Thẻ đầu đăng ký `test/# OR line/+/state`. Thẻ sau gửi `{"value":12.5}` đến `test/value`. Kiểm tra bản tin ở thẻ đầu. Trình soạn thảo nhận tối đa 65.536 ký tự.

Dữ liệu lưu theo tên được chia sẻ trong dự án. Khi mở lại, các thẻ, đăng ký, bản nháp và lần gửi cuối được khôi phục. Kết nối lại không tự gửi. × xóa cài đặt của thẻ.

[![Nội dung đã lưu và các tin nhắn mới nhận trong máy khách thử nghiệm của RealLink2 Broker](https://github.com/user-attachments/assets/476f9a31-38e2-4306-898a-d0d95e409589)](https://github.com/user-attachments/assets/476f9a31-38e2-4306-898a-d0d95e409589)

### Gửi định kỳ

**Gửi** chỉ gửi một lần. Trên thẻ thứ hai, giữ nguyên chủ đề `test/value` và nội dung `{"value":12.5}`. Đặt **Chu kỳ** là `1000` ms rồi nhấn **Gửi lặp lại**. Tin đầu tiên được gửi ngay. Trên thẻ đầu tiên, kiểm tra xem mỗi giây có nhận được khoảng một tin không. **×n** đếm số lần gửi thành công.

Việc gửi vẫn tiếp tục khi bạn chuyển thẻ. Nhấn **Dừng** trước khi chỉnh sửa. Mỗi thẻ ghi nhớ chu kỳ riêng (1–86.400.000 ms). Nếu gửi chậm, một số chu kỳ có thể bị bỏ qua. Ngắt kết nối, đóng thẻ hoặc dừng broker sẽ kết thúc phép thử. Khi kết nối lại, ứng dụng không tự gửi tiếp.

### JPEG · PNG

Nhấp đúp vào lịch sử để xem JPEG hoặc PNG. Ưu tiên dữ liệu nhị phân.

Với JSON, đặt `image` ở đầu cùng dữ liệu Base64.

Màn hình rút gọn dữ liệu này.

Gửi ảnh thu nhỏ ở tần suất thấp.

Khi quá tải, hệ thống có thể bỏ qua cập nhật hiển thị cũ mà vẫn phát MQTT.

```json
{"frameId":123,"image":{"format":"jpeg","data":"..."}}
```

`image.format` = `jpeg` / `png` · `image.data` = Base64

- JPEG / PNG / JSON ≤ 2,097,152 Bytes · `"image"` [0…511] · ≤ 8192 × 8192 · ≤ 16,777,216 px
- `QoS 0` · `Retain = false` · `equipment/eq01/vision/preview`

```csharp
byte[] jpeg = await File.ReadAllBytesAsync("preview.jpg");
await client.PublishAsync("equipment/eq01/vision/preview", jpeg);
```

## Cài đặt

Trong **Chung**, chọn ngôn ngữ, giao diện, hiệu ứng khi giá trị thay đổi và giới hạn lịch sử.

Trong **Mạng**, chọn bộ điều hợp hoặc nhập địa chỉ IP, sau đó đặt cổng và tên bộ nhớ dùng chung.

**Nhật ký** quản lý việc ghi tệp và thời gian lưu.

Trong **Khi giá trị chủ đề thay đổi**, chọn tô sáng, nhấp nháy hai lần hoặc tắt hiệu ứng màu.

Thời gian nhận cũng được tô sáng trên hàng đã chọn.

Hiệu ứng kết thúc hai giây sau lần thay đổi cuối.

Nhận lại cùng một giá trị chỉ cập nhật thời gian.

**Cài đặt → Chung → Ngôn ngữ → Lưu**

Giao diện hỗ trợ tiếng Anh, tiếng Hàn, tiếng Trung giản thể, tiếng Nhật, tiếng Đức, tiếng Việt và tiếng Tây Ban Nha.

Địa chỉ, cổng và tên bộ nhớ dùng chung có hiệu lực khi khởi động lại broker. Các tùy chọn khác có hiệu lực ngay khi lưu. Mọi dự án dùng chung `db/server-settings.json`. Mỗi danh sách mặc định giữ 10.000 bản tin.

- **Số bản tin mỗi danh sách** · Lịch sử và mỗi máy khách thử nghiệm giữ lại từ 1 đến 100.000 bản tin mới nhất. Giảm giới hạn sẽ xóa các hàng cũ hơn.
- **Ghi lưu lượng MQTT vào tệp** · Ghi các gói gửi và nhận cùng toàn bộ dữ liệu ngay cả khi tạm dừng hiển thị. Tạo tệp mới sau mỗi 64 MB. Kiểm tra dung lượng trống và bảo vệ dữ liệu nhạy cảm.

Nhật ký mặc định tắt.

Khi bật, IN, OUT và SESSION được ghi theo UTC vào `db/<tên dự án>/logs/`.

Dữ liệu nhị phân hoặc lớn hơn 1,048,576 Bytes dùng `PayloadBase64`, văn bản còn lại dùng `PayloadText`.

Nhật ký hết hạn được xóa khi bắt đầu ghi và mỗi giờ.

Có thể đặt số ngày lưu trong cài đặt (mặc định 90 ngày). Ổ chậm có thể làm tăng độ trễ.

<a id="shared-memory"></a>

Trong **Cài đặt**, chọn bộ điều hợp mạng, địa chỉ liên kết, cổng TCP và tên bộ nhớ dùng chung.

Windows mở cả hai kết nối cùng lúc.

Tên mặc định là `reallink2`.

Thanh trạng thái hiển thị địa chỉ TCP, cổng và tên bộ nhớ dùng chung đang sử dụng.

Khi broker dừng, thanh này hiển thị cấu hình cho lần khởi động tiếp theo.

Khi khởi động lại, broker thử mở lại cổng đã lưu trong thời gian ngắn nếu cổng chưa được giải phóng.

Nếu broker khác đang chạy, cửa sổ mới vẫn mở sau thông báo.

Hãy dùng dự án riêng, địa chỉ và cổng TCP trống cùng tên bộ nhớ riêng.

Khi gặp `10013` hoặc `10048`, kiểm tra khay hệ thống, cổng đang dùng và cổng do Windows dành riêng.

Cập nhật các máy khách khi đổi kết nối.

Dùng bộ nhớ chung trên cùng máy Windows, tài khoản và phiên đăng nhập. Đặt `IsUseSharedMemory = true` và đặt `SharedMemoryName` trùng tên trên broker. Kết nối lỗi sẽ không tự chuyển sang TCP. Chọn TCP khi khác máy hoặc phiên.

Thanh tiêu đề hiển thị đường dẫn đầy đủ của dự án.

Thanh trạng thái của broker hiển thị TCP và tên bộ nhớ dùng chung.

QoS hiển thị cả số và cách chuyển tin.

Nhấn số máy khách ở góc dưới bên phải để mở hoặc đóng danh sách.

Màn hình dùng giờ địa phương, tệp dùng UTC.

<details>
<summary>Xem chi tiết</summary>

Trong RealLink2 Broker và Launcher, chọn hoặc tạo dự án ở góc trên bên trái.

Mở cài đặt bằng biểu tượng bánh răng ở góc trên bên phải.

Đổi giao diện tại đó hoặc bằng công tắc giữa phiên bản và trạng thái ở thanh dưới cùng.

Mỗi ứng dụng lưu lựa chọn riêng.

Bấm tên chế độ bên phải công tắc để chuyển đổi.

Giao diện dùng giờ địa phương và giữ nguyên dấu thời gian trong dữ liệu gốc.

Di chuột lên phiên bản để xem mẫu CPU, số lõi vật lý, bộ xử lý logic, xung nhịp danh định, tổng dung lượng và dung lượng còn trống của RAM và ổ đĩa dự án.

Nhấp trái biểu tượng khay để mở cửa sổ.

Nhấp phải để xem trạng thái, mở cài đặt, thư mục dự án hoặc xác nhận thoát.

Hộp thoại xác nhận dùng giao diện hiện tại.

Nhấn Esc để hủy.

Khi xác nhận thoát, broker dừng và ngắt kết nối tất cả máy khách.

Thanh trạng thái đếm tin nhắn và byte tải nhận mỗi giây trên mọi chủ đề, kể cả khi tạm dừng hay lọc. Không tính tiêu đề và bản chuyển tiếp.

</details>

## SQLite · Dự án

Cấp quyền ghi cho `db/` cạnh tệp chạy.

Dừng broker để chuyển, tạo hoặc sao chép dự án.

`db/<tên dự án>/project.db` lưu chủ đề, danh sách theo dõi và giá trị lưu giữ còn hạn.

Khi mở lại, máy chủ chọn dự án chạy thành công gần nhất.

Có thể chỉ định `--project demo --start`.

Bản xem trước thường chỉ ở RAM.

Khi gặp sự cố có thể mất các quan sát chưa ghi trong chu kỳ 250 ms.

Ghi nhớ dự án SQLite khởi động thành công gần nhất. Gộp cập nhật và xóa bản tin lưu giữ đồng thời cho tối đa 64 chủ đề mỗi giao dịch. Ghi ngay nếu chỉ có một thay đổi.

## MCP · Kết nối công cụ AI trên máy này

[MCP — Kiểm tra thiết bị bằng AI](MCP.viVN.md)

`http://127.0.0.1:18772/mcp`

Trong **Cài đặt → MCP** của dự án, bật dịch vụ, tạo token, sao chép ngay rồi lưu. Đặt tiêu đề `Authorization: Bearer <token>` trong máy khách Streamable HTTP. Mỗi ứng dụng có token riêng trong 30 ngày. Tạo lại khi đổi quyền. Lưu khi thu hồi. Dịch vụ AI có thể nhận kết quả. Thẻ MCP có thể tách cửa sổ và hiển thị 250 lượt truy cập gần nhất.

Nhập `equipment/eq01/` để xem `equipment/eq01/motion/X` và loại `equipment/eq02/motion/X`. Để trống để xem mọi chủ đề. Kết thúc tiền tố bằng `/` và không dùng `+` hoặc `#`. **Xem một phần nội dung** cho phép xem số, giá trị đúng/sai và các trường JSON như `frame` và `value` trong tin nhắn tối đa 4.096 byte. Thêm chủ đề vào danh sách theo dõi không làm thay đổi giá trị.

“Vision đã gửi khung F01 chưa?” Kiểm tra `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` và `broker_retained`. Tiền tố chủ đề ẩn danh sách máy khách và tổng số chung. Cho phép trường JSON để xem `frame`. Phê duyệt tại máy khi thêm theo dõi. Chỉ thử gửi hoặc yêu cầu JSON từng lần trong dự án `test-` cô lập dùng địa chỉ vòng lặp và tiền tố `test/`. Không tự gửi lại khi chưa rõ kết quả.

`broker_traffic · {"search":"test/#","limit":10}`
