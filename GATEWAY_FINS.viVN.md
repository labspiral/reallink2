# Cổng kết nối Omron FINS/TCP · FinsGatewayApp

[English](GATEWAY_FINS.md) · [한국어](GATEWAY_FINS.koKR.md) · [简体中文](GATEWAY_FINS.zhCN.md) · [日本語](GATEWAY_FINS.jaJP.md) · [Deutsch](GATEWAY_FINS.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_FINS.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs)

Omron FINS/TCP → FinsGatewayApp → MQTT

[![D101 → equipment/eq01/state/fins/speed](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Đọc một giá trị từ thiết bị và hiển thị trên màn hình. Gateway chuyển đổi dữ liệu giữa thiết bị và MQTT. Mỗi dòng CSV ghép địa chỉ thiết bị với một topic.

| Địa chỉ thiết bị | Topic MQTT | Ví dụ |
| --- | --- | --- |
| `D101` | `equipment/eq01/state/fins/speed` | `12.5 mm/s` |

1. Mở liên kết CSV ở trên. Tìm địa chỉ trong bảng và đối chiếu tên topic.
2. Kết nối máy khách thử nghiệm trong RealLink2 Broker và đăng ký topic trong bảng. Khởi động gateway với thiết bị mô phỏng hoặc thiết bị thử.
3. Đọc `value` và kiểm tra `quality`. Nếu chất lượng kém, đừng dùng số đo đó. Gửi tin vào topic này không làm thay đổi thiết bị.

## Cấu hình dự án

1. Chọn dự án trong RealLink2 Launcher và mở **Gateway → Omron FINS/TCP → Ánh xạ**. Nếu bảng ánh xạ trống, chọn **Chèn ví dụ**. Kiểm tra địa chỉ và chủ đề rồi lưu `fins.csv` vào thư mục riêng của mô-đun.
2. Cấu hình broker MQTT và các trường `Interval`, `Host`, `Port`, `SourceNode`, `DestinationUnit` trong [fins.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.json).
3. Nút 0 yêu cầu cấp tự động. Đơn vị 0 là CPU. Chỉ đọc FINS/TCP trên mạng cục bộ. D, CIO, W, H và A dùng độ lệch theo từ và bit từ 0 đến 15. FloatSwap đọc từ thấp trước. Mỗi lần đọc tối đa 500 từ. Không hỗ trợ UDP. [Omron W421](https://www.omron-ap.com/data_pdf/mnu/w421-e1-04_cs1w_cj1w-etn21.pdf?id=1992#page=199) · [W342](https://assets.omron.eu/downloads/manual/en/v6/w342_cs_cj_cp_nsj_communications_commands_reference_manual_en.pdf#page=198)

`projects/RealLink1/gateways/Fins/fins.json`

```json
{
  "ClientId": "Fins",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 9600,
  "SourceNode": 0,
  "DestinationUnit": 0
}
```

## fins.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Fins,D100,Int16,equipment/eq01/state/fins/temperature,0.1,0,C
Fins,D101,FloatSwap,equipment/eq01/state/fins/speed,,,mm/s
Fins,D103:3,UInt16,equipment/eq01/state/fins/counts,,,pcs
Fins,CIO10.1,Bit,equipment/eq01/state/fins/ready,,,
Fins,W20.15,Bit,equipment/eq01/state/fins/active,,,
Fins,H30,UInt16,equipment/eq01/state/fins/held,,,
Fins,A40,UInt16,equipment/eq01/state/fins/status,,,
```

Đăng ký `equipment/eq01/state/fins/#` trước khi chạy. Trong mô phỏng, giá trị `D101` được phát lên `equipment/eq01/state/fins/speed` với tốc độ 12,5 mm/s. Kiểm tra các trường JSON sau.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Khi đọc lỗi, giá trị là null và quality cho biết nguyên nhân. Khi mất kết nối, gateway thử lại mỗi hai giây. Kiểm tra collectedAt ngay cả khi chất lượng là Good.

## FinsGatewayApp

Kiểm tra các tệp bằng `--check` trước. Lệnh thứ hai kết nối với thiết bị thử nghiệm. Dùng Launcher để chạy và dừng các mô-đun đã đăng ký.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Fins"
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project"
```

Mới chỉ kiểm tra bằng mô phỏng. Hãy xác nhận địa chỉ, kiểu dữ liệu và tải truy vấn trên PLC thử nghiệm trước khi triển khai.

[Gửi ngay khi có thay đổi · RepublishInterval](GATEWAY.viVN.md#republish)

## Tùy chỉnh ví dụ trong Visual Studio

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến. Chỉnh sửa lớp `EquipmentBehavior` trong [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) cho phù hợp với thiết bị.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
