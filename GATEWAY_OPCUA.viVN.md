# Cổng kết nối OPC UA Client · OpcUaGatewayApp

[English](GATEWAY_OPCUA.md) · [한국어](GATEWAY_OPCUA.koKR.md) · [简体中文](GATEWAY_OPCUA.zhCN.md) · [日本語](GATEWAY_OPCUA.jaJP.md) · [Deutsch](GATEWAY_OPCUA.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_OPCUA.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)

OPC UA → OpcUaGatewayApp → MQTT

[![i=2258 → equipment/eq01/state/serverTime](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Đọc một giá trị từ thiết bị và hiển thị trên màn hình. Gateway chuyển đổi dữ liệu giữa thiết bị và MQTT. Mỗi dòng CSV ghép địa chỉ thiết bị với một topic.

| Địa chỉ thiết bị | Topic MQTT | Ví dụ |
| --- | --- | --- |
| `i=2258` | `equipment/eq01/state/serverTime` | `2026-12-12T01:00:00Z` |

1. Mở liên kết CSV ở trên. Tìm địa chỉ trong bảng và đối chiếu tên topic.
2. Kết nối máy khách thử nghiệm trong RealLink2 Broker và đăng ký topic trong bảng. Khởi động gateway với thiết bị mô phỏng hoặc thiết bị thử.
3. Đọc `value` và kiểm tra `quality`. Nếu chất lượng kém, đừng dùng số đo đó. Gửi tin vào topic này không làm thay đổi thiết bị.

## Cấu hình dự án

1. Chọn dự án trong RealLink2 Launcher và mở **Gateway → OPC UA Client → Ánh xạ**. Nếu bảng ánh xạ trống, chọn **Chèn ví dụ**. Kiểm tra địa chỉ và chủ đề rồi lưu `opcua.csv` vào thư mục riêng của mô-đun.
2. Cấu hình broker MQTT và các trường `OpcEndpoint`, `OpcSecurity`, `Interval` trong [opcua.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.json).
3. Dùng Auto với NodeId hoặc ExpandedNodeId. Nếu chỉ số không gian tên thay đổi, dùng `nsu=urn:plant;s=Chamber.Temperature`. URI được phân giải khi bắt đầu phiên. Ví dụ cục bộ tắt bảo mật cho thử nghiệm cách ly. Dự án Launcher mới mặc định yêu cầu ký và mã hóa. Xác minh chứng chỉ trước khi thiết lập tin cậy trong thư mục `pki` của dự án.

Kiểm tra các tệp bằng `--check` trước. Lệnh thứ hai kết nối với thiết bị thử nghiệm. Dùng Launcher để chạy và dừng các mô-đun đã đăng ký.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\OpcUa"
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project"
```

## Chủ đề MQTT

Trong RealLink2 Broker, chọn **Máy khách mới → Kết nối**.

Nhập `equipment/eq01/state/serverTime` rồi chọn **Đăng ký**.

Dùng `equipment/eq01/state/+` để đăng ký mọi chủ đề ngay dưới `state`.

Gateway chỉ đọc dữ liệu.

Gửi tin đến các chủ đề này không thay đổi giá trị trên thiết bị.

| Địa chỉ | Chủ đề đăng ký | Ví dụ hoặc kiểu |
| --- | --- | --- |
| i=2258 | `equipment/eq01/state/serverTime` | UTC |
| i=2257 | `equipment/eq01/state/startTime` | UTC |
| i=2261 | `equipment/eq01/state/productName` | String |
| i=2264 | `equipment/eq01/state/softwareVersion` | String |
| i=2265 | `equipment/eq01/state/buildNumber` | String |

```json
{
  "value": "2026-12-12T01:00:00Z",
  "unit": "",
  "quality": "Good",
  "sourceTime": "2026-12-12T01:00:00Z",
  "collectedAt": "2026-12-12T01:00:00.050Z"
}
```

### Đọc mẫu bằng C# · SubscribeAsync

Thêm gói NuGet `SpiralLab.RealLink2` vào ứng dụng dòng lệnh .NET 10. Ví dụ kết nối tới `127.0.0.1:1883`. `TryRead` đọc bộ nhớ đệm cục bộ. Chờ tối đa 10 giây để nhận mẫu đầu tiên. Chỉ dùng giá trị khi `quality` là `Good` và `value` khác null.

```csharp
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-opcua" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/serverTime";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine(value.GetDateTime().ToString("O"));
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

### OPC UA · StatusCode

Khi thiếu không gian tên, nút tương ứng báo `BadNodeIdUnknown`.

Trước mẫu đầu tiên, trạng thái là `BadWaitingForInitialData`.

Giá trị có chất lượng kém hoặc không chắc chắn và mảng không được hỗ trợ đều trả về null.

Khi đăng ký hoạt động bình thường, mẫu mới nhất được gửi lại sau mỗi Interval.

## opcua.csv

Cổng kết nối OPC UA hoạt động như máy khách chỉ đọc.

Address là địa chỉ thiết bị, NodeId phải khớp nút trên máy chủ.

Length bằng 1 chỉ một giá trị, 10 chỉ một mảng mười phần tử.

Để trống để tự nhận dạng.

DataType kiểm tra kiểu còn DisplayName là tên hiển thị.

Sai kiểu hoặc độ dài sẽ trả về null với BadTypeMismatch hoặc BadLength.

Máy chủ quản lý quyền truy cập.

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,i=2258,DateTime,equipment/eq01/state/serverTime,,,,i=2258,1,serverTime
OpcUa,i=2257,DateTime,equipment/eq01/state/startTime,,,,i=2257,1,startTime
OpcUa,i=2261,String,equipment/eq01/state/productName,,,,i=2261,1,productName
OpcUa,i=2264,String,equipment/eq01/state/softwareVersion,,,,i=2264,1,softwareVersion
OpcUa,i=2265,String,equipment/eq01/state/buildNumber,,,,i=2265,1,buildNumber
```

[opcua-nodes.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua-nodes.csv) · D, M, X, Y, L, B, F, T, TC, C, CC, S, Z, E, R

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,D100,Int16,equipment/eq01/state/LineSpeed,,,,ns=2;s=D100,10,LineSpeed
OpcUa,D110,UInt16,equipment/eq01/state/Status,,,,ns=2;s=D110,1,Status
OpcUa,M10,Bool,equipment/eq01/state/ManualMode,,,,ns=2;s=M10,1,ManualMode
OpcUa,X1A,Bool,equipment/eq01/state/Input1,,,,ns=2;s=X1A,1,Input1
```

`ns=2;s=D100` → `Int16[10]` → `equipment/eq01/state/LineSpeed`

`BadLength` / `BadTypeMismatch` → `{"value":null}`

Dấu thời gian nguồn cũ hơn `MaxAge` sẽ trả về `BadOutOfDate`. Đặt 0 để tắt kiểm tra. · [OPC UA Server](GATEWAY_OPCUASERVER.viVN.md)

[Gửi ngay khi có thay đổi · RepublishInterval](GATEWAY.viVN.md#republish)

## Tùy chỉnh ví dụ trong Visual Studio

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến. Chỉnh sửa lớp `EquipmentBehavior` trong [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) cho phù hợp với thiết bị.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
