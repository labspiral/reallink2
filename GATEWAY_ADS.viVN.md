# Cổng kết nối Beckhoff TwinCAT ADS · AdsGatewayApp

[English](GATEWAY_ADS.md) · [한국어](GATEWAY_ADS.koKR.md) · [简体中文](GATEWAY_ADS.zhCN.md) · [日本語](GATEWAY_ADS.jaJP.md) · [Deutsch](GATEWAY_ADS.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_ADS.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs)

Beckhoff TwinCAT ADS → AdsGatewayApp → MQTT

[![MAIN.Speed → equipment/eq01/state/ads/speed](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Đọc một giá trị từ thiết bị và hiển thị trên màn hình. Gateway chuyển đổi dữ liệu giữa thiết bị và MQTT. Mỗi dòng CSV ghép địa chỉ thiết bị với một topic.

| Địa chỉ thiết bị | Topic MQTT | Ví dụ |
| --- | --- | --- |
| `MAIN.Speed` | `equipment/eq01/state/ads/speed` | `12.5 mm/s` |

1. Mở liên kết CSV ở trên. Tìm địa chỉ trong bảng và đối chiếu tên topic.
2. Kết nối máy khách thử nghiệm trong RealLink2 Broker và đăng ký topic trong bảng. Khởi động gateway với thiết bị mô phỏng hoặc thiết bị thử.
3. Đọc `value` và kiểm tra `quality`. Nếu chất lượng kém, đừng dùng số đo đó. Gửi tin vào topic này không làm thay đổi thiết bị.

## Cấu hình dự án

1. Chọn dự án trong RealLink2 Launcher và mở **Gateway → Beckhoff TwinCAT ADS → Ánh xạ**. Nếu bảng ánh xạ trống, chọn **Chèn ví dụ**. Kiểm tra địa chỉ và chủ đề rồi lưu `ads.csv` vào thư mục riêng của mô-đun.
2. Cấu hình broker MQTT và các trường `Interval`, `Host`, `Port`, `TargetNetId`, `TargetPort`, `SourceNetId`, `SourcePort` trong [ads.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.json).
3. Dùng Net ID nguồn đã đăng ký trên PLC và cổng nguồn riêng cho từng phiên bản. Dùng tên ký hiệu đã công bố và đúng kiểu dữ liệu PLC. Thêm số phần tử sau tên mảng. Chỉ hỗ trợ AMS/TCP thông thường, chưa hỗ trợ Secure ADS. [Beckhoff AMS](https://infosys.beckhoff.com/content/1033/tc3_ads_intro/115847307.html) · [ADS](https://infosys.beckhoff.com/content/1033/tcplclib_tc2_system/31084171.html)

`projects/RealLink1/gateways/Ads/ads.json`

```json
{
  "ClientId": "Ads",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 48898,
  "TargetNetId": "127.0.0.1.1.1",
  "TargetPort": 851,
  "SourceNetId": "127.0.0.2.1.1",
  "SourcePort": 32000
}
```

## ads.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Ads,MAIN.Speed,Float,equipment/eq01/state/ads/speed,,,mm/s
Ads,MAIN.Ready,Bool,equipment/eq01/state/ads/ready,,,
Ads,GVL.Count,UInt32,equipment/eq01/state/ads/count,,,pcs
Ads,GVL.Temp:3,Int16,equipment/eq01/state/ads/temperature,0.1,0,C
Ads,MAIN.Lot,Ascii8,equipment/eq01/state/ads/lot,,,
```

Đăng ký `equipment/eq01/state/ads/#` trước khi chạy. Trong mô phỏng, giá trị `MAIN.Speed` được phát lên `equipment/eq01/state/ads/speed` với tốc độ 12,5 mm/s. Kiểm tra các trường JSON sau.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Khi đọc lỗi, giá trị là null và quality cho biết nguyên nhân. Khi mất kết nối, gateway thử lại mỗi hai giây. Kiểm tra collectedAt ngay cả khi chất lượng là Good.

## AdsGatewayApp

Kiểm tra các tệp bằng `--check` trước. Lệnh thứ hai kết nối với thiết bị thử nghiệm. Dùng Launcher để chạy và dừng các mô-đun đã đăng ký.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Ads"
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project"
```

Mới chỉ kiểm tra bằng mô phỏng. Hãy xác nhận địa chỉ, kiểu dữ liệu và tải truy vấn trên PLC thử nghiệm trước khi triển khai.

[Gửi ngay khi có thay đổi · RepublishInterval](GATEWAY.viVN.md#republish)

## Tùy chỉnh ví dụ trong Visual Studio

F5 khởi chạy mô-đun với JSON và CSV cục bộ. Kiểm tra địa chỉ trước. Dùng `--check` để chỉ kiểm tra ngoại tuyến. Chỉnh sửa lớp `EquipmentBehavior` trong [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) cho phù hợp với thiết bị.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
