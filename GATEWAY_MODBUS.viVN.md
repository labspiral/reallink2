# Cổng kết nối Modbus TCP · ModbusGatewayApp

[English](GATEWAY_MODBUS.md) · [한국어](GATEWAY_MODBUS.koKR.md) · [简体中文](GATEWAY_MODBUS.zhCN.md) · [日本語](GATEWAY_MODBUS.jaJP.md) · [Deutsch](GATEWAY_MODBUS.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_MODBUS.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)

Modbus TCP → ModbusGatewayApp → MQTT

[![HR0 × 0.01 → equipment/eq01/state/pressure](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Đọc một giá trị từ thiết bị và hiển thị trên màn hình. Gateway chuyển đổi dữ liệu giữa thiết bị và MQTT. Mỗi dòng CSV ghép địa chỉ thiết bị với một topic.

| Địa chỉ thiết bị | Topic MQTT | Ví dụ |
| --- | --- | --- |
| `HR0` | `equipment/eq01/state/pressure` | `1.25 bar` |

1. Mở liên kết CSV ở trên. Tìm địa chỉ trong bảng và đối chiếu tên topic.
2. Kết nối máy khách thử nghiệm trong RealLink2 Broker và đăng ký topic trong bảng. Khởi động gateway với thiết bị mô phỏng hoặc thiết bị thử.
3. Đọc `value` và kiểm tra `quality`. Nếu chất lượng kém, đừng dùng số đo đó. Gửi tin vào topic này không làm thay đổi thiết bị.

## Cấu hình dự án

1. Chọn dự án trong RealLink2 Launcher và mở **Gateway → Modbus TCP → Ánh xạ**. Nếu bảng ánh xạ trống, chọn **Chèn ví dụ**. Kiểm tra địa chỉ và chủ đề rồi lưu `modbus.csv` vào thư mục riêng của mô-đun.
2. Cấu hình broker MQTT và các trường `Modbus`, `ModbusPort`, `UnitId`, `Interval` trong [modbus.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.json).
3. Địa chỉ bắt đầu từ 0. Mặc định dùng cổng 502 và UnitId 1. C và DI dùng FC01 và FC02 để đọc tối đa 2.000 bit. HR và IR dùng FC03 và FC04 để đọc tối đa 125 từ. HR16 và HR16.0 được đọc cùng lúc. Bit 0 là bit thấp nhất. Đăng ký riêng `equipment/eq01/alarm/vacuum` để nhận HR16.15.

Kiểm tra các tệp bằng `--check` trước. Lệnh thứ hai kết nối với thiết bị thử nghiệm. Dùng Launcher để chạy và dừng các mô-đun đã đăng ký.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Modbus"
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project"
```

## Chủ đề MQTT

Trong RealLink2 Broker, chọn **Máy khách mới → Kết nối**.

Nhập `equipment/eq01/state/pressure` rồi chọn **Đăng ký**.

Dùng `equipment/eq01/state/+` để đăng ký mọi chủ đề ngay dưới `state`.

Gateway chỉ đọc dữ liệu.

Gửi tin đến các chủ đề này không thay đổi giá trị trên thiết bị.

| Địa chỉ | Chủ đề đăng ký | Ví dụ hoặc kiểu |
| --- | --- | --- |
| HR0 | `equipment/eq01/state/pressure` | 1.25 bar |
| HR12–HR15 | `equipment/eq01/state/lotId` | LOT-1001 |
| HR16 | `equipment/eq01/state/statusWord` | 1 |
| HR16.0 | `equipment/eq01/state/doorClosed` | true |
| HR16.15 | `equipment/eq01/alarm/vacuum` | false |
| IR20–IR21 | `equipment/eq01/state/flow` | 1.5 L/min |
| C0 | `equipment/eq01/state/running` | true |
| DI1 | `equipment/eq01/state/contact` | false |

```json
{
  "value": 1.25,
  "unit": "bar",
  "quality": "Good",
  "sourceTime": null,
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-modbus" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/pressure";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} bar");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## Modbus TCP · FC01–04

Thứ tự byte dưới đây cũng áp dụng cho số gồm bốn từ.

Số nguyên 16 bit chỉ hỗ trợ ByteSwap.

Độ dài ASCII tính theo ký tự.

Dấu cách và NUL ở cuối bị loại bỏ.

Để giữ độ chính xác của số nguyên 64 bit, hãy để trống Scale và Offset và dùng bộ đọc JSON hỗ trợ số nguyên 64 bit.

Ngoại lệ như `ModbusException2` chỉ ảnh hưởng đến khối lỗi.

| 16 bit | 32 bit | 64 bit | ASCII |
| --- | --- | --- | --- |
| Int16, UInt16 | Int32, UInt32, Float | Int64, UInt64, Double | Ascii4, Ascii8, Ascii16, Ascii32 |

| Float | FloatSwap | FloatByteSwap | FloatReverse |
| --- | --- | --- | --- |
| ABCD | CDAB | BADC | DCBA |

[Tài liệu tham khảo · Modbus](https://www.modbus.org/docs/Modbus_Application_Protocol_V1_1b3.pdf)

## modbus.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR0,UInt16,equipment/eq01/state/pressure,0.01,0,bar
Modbus,HR1,Int16,equipment/eq01/state/offset,0.1,-1,mm
Modbus,HR2,UInt32,equipment/eq01/state/goodCount,,,pcs
Modbus,HR4,UInt64,equipment/eq01/state/lifetime,,,cycles
Modbus,HR8,Double,equipment/eq01/state/power,,,kW
Modbus,HR12,Ascii8,equipment/eq01/state/lotId,,,
Modbus,HR16,UInt16,equipment/eq01/state/statusWord,,,
Modbus,HR16.0,Bit,equipment/eq01/state/doorClosed,,,
Modbus,HR16.15,Bit,equipment/eq01/alarm/vacuum,,,
Modbus,HR17,UInt16ByteSwap,equipment/eq01/state/station,,,
Modbus,IR20,FloatSwap,equipment/eq01/state/flow,,,L/min
Modbus,IR22,Int32,equipment/eq01/state/encoder,,,pulse
Modbus,IR24,UInt16,equipment/eq01/state/humidity,0.1,0,%
Modbus,IR24.1,Bit,equipment/eq01/state/inputFlag,,,
Modbus,C0,Bit,equipment/eq01/state/running,,,
Modbus,C1,Bit,equipment/eq01/state/paused,,,
Modbus,DI1,Bit,equipment/eq01/state/contact,,,
Modbus,DI2,Bit,equipment/eq01/state/carrierPresent,,,
```

### ASCII · HR400

```csv
Modbus,HR400,Ascii4,equipment/eq01/state/partId,,,
```

0xFF → BadEncoding / null

### C · DI · HR · IR

Số sau dấu hai chấm là số giá trị. Hệ số và độ lệch áp dụng cho từng phần tử. Dấu chấm chọn bit trong từ.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR600:2,FloatSwap,equipment/eq01/state/flows,,,L/min
Modbus,C16:8,Bit,equipment/eq01/state/outputs,,,
Modbus,IR100:4,UInt16,equipment/eq01/state/levels,0.1,0,mm
```

[Gửi ngay khi có thay đổi · RepublishInterval](GATEWAY.viVN.md#republish)

## Tùy chỉnh ví dụ trong Visual Studio

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến. Chỉnh sửa lớp `EquipmentBehavior` trong [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) cho phù hợp với thiết bị.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
