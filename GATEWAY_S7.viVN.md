# Cổng kết nối Siemens S7 · S7GatewayApp

[English](GATEWAY_S7.md) · [한국어](GATEWAY_S7.koKR.md) · [简体中文](GATEWAY_S7.zhCN.md) · [日本語](GATEWAY_S7.jaJP.md) · [Deutsch](GATEWAY_S7.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_S7.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Đọc một giá trị từ thiết bị và hiển thị trên màn hình. Gateway chuyển đổi dữ liệu giữa thiết bị và MQTT. Mỗi dòng CSV ghép địa chỉ thiết bị với một topic.

| Địa chỉ thiết bị | Topic MQTT | Ví dụ |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. Mở liên kết CSV ở trên. Tìm địa chỉ trong bảng và đối chiếu tên topic.
2. Kết nối máy khách thử nghiệm trong RealLink2 Broker và đăng ký topic trong bảng. Khởi động gateway với thiết bị mô phỏng hoặc thiết bị thử.
3. Đọc `value` và kiểm tra `quality`. Nếu chất lượng kém, đừng dùng số đo đó. Gửi tin vào topic này không làm thay đổi thiết bị.

## Cấu hình dự án

1. Chọn dự án trong RealLink2 Launcher và mở **Gateway → Siemens S7 → Ánh xạ**. Nếu bảng ánh xạ trống, chọn **Chèn ví dụ**. Kiểm tra địa chỉ và chủ đề rồi lưu `s7.csv` vào thư mục riêng của mô-đun.
2. Cấu hình broker MQTT và các trường `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType` trong [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json).
3. Đọc DB được phép truy cập, không tối ưu hóa, theo địa chỉ tuyệt đối. 1 = PG, 2 = OP, 3 = S7 cơ bản. DB, I, Q và M dùng độ lệch theo byte và bit từ 0 đến 7. Mỗi lần đọc tối đa 200 byte. Kiểm tra quyền truy cập CPU, giá và khe cắm. [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

`projects/RealLink1/gateways/S7/s7.json`

```json
{
  "ClientId": "S7",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 102,
  "Rack": 0,
  "Slot": 1,
  "ConnectionType": 1
}
```

## s7.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
S7,DB1.DBW0,Int16,equipment/eq01/state/s7/temperature,0.1,0,C
S7,DB1.DBD2,Float,equipment/eq01/state/s7/speed,,,mm/s
S7,DB1.DBX6.1,Bit,equipment/eq01/state/s7/ready,,,
S7,DB1.DBW8:3,UInt16,equipment/eq01/state/s7/counts,,,pcs
S7,M10.3,Bit,equipment/eq01/state/s7/active,,,
S7,IB0,Byte,equipment/eq01/state/s7/input,,,
S7,QW2,UInt16,equipment/eq01/state/s7/output,,,
```

Đăng ký `equipment/eq01/state/s7/#` trước khi chạy. Trong mô phỏng, giá trị `DB1.DBD2` được phát lên `equipment/eq01/state/s7/speed` với tốc độ 12,5 mm/s. Kiểm tra các trường JSON sau.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Khi đọc lỗi, giá trị là null và quality cho biết nguyên nhân. Khi mất kết nối, gateway thử lại mỗi hai giây. Kiểm tra collectedAt ngay cả khi chất lượng là Good.

## S7GatewayApp

Kiểm tra các tệp bằng `--check` trước. Lệnh thứ hai kết nối với thiết bị thử nghiệm. Dùng Launcher để chạy và dừng các mô-đun đã đăng ký.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

Mới chỉ kiểm tra bằng mô phỏng. Hãy xác nhận địa chỉ, kiểu dữ liệu và tải truy vấn trên PLC thử nghiệm trước khi triển khai.

Dùng địa chỉ byte cho các kiểu 64 bit `Int64`, `UInt64` và `Double`. Dòng sau đọc tám byte từ byte số 8 theo thứ tự big-endian.

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[Gửi ngay khi có thay đổi · RepublishInterval](GATEWAY.viVN.md#republish)

## Tùy chỉnh ví dụ trong Visual Studio

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến. Chỉnh sửa lớp `EquipmentBehavior` trong [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) cho phù hợp với thiết bị.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
