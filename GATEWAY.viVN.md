# RealLink2 · Gateway

[English](GATEWAY.md) · [한국어](GATEWAY.koKR.md) · [简体中文](GATEWAY.zhCN.md) · [日本語](GATEWAY.jaJP.md) · [Deutsch](GATEWAY.deDE.md) · **Tiếng Việt** · [Español](GATEWAY.esES.md)

[README](README.viVN.md) · [Launcher](LAUNCHER.viVN.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

Dùng gateway tích hợp hoặc tự mở rộng để kết nối PLC và máy chủ nhà máy.

## Máy chủ nhà máy cần quản lý những gì?

Dùng [SECS/GEM](GATEWAY_SECSGEM.viVN.md) để báo cáo trạng thái thiết bị, sự kiện và cảnh báo. Chọn [GEM300](GATEWAY_GEM300.viVN.md) nếu máy chủ còn cần kiểm tra các khe của hộp chứa, sắp xếp công việc và theo dõi từng tấm wafer cho đến khi về đúng khe.

Gateway tích hợp · [`GATEWAY_GEM300.viVN.md`](GATEWAY_GEM300.viVN.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## Đọc nhiệt độ từ PLC

1. Khởi động Broker. Trong Launcher, mở **Gateway → Thêm gateway**, chọn MELSEC và **Tích hợp**. Nhập `PLC01` và địa chỉ PLC thử nghiệm.
2. Trong CSV, ghép `D100` với chủ đề `equipment/eq01/state/temperature`. Với hệ số `0.1`, giá trị thô `253` tương ứng `25,3 °C`.
3. Đăng ký chủ đề này trong máy khách thử nghiệm của Broker rồi khởi động `PLC01`. Kiểm tra `value` và `quality`.

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

Mỗi ID có cấu hình và ánh xạ riêng. Sau khi lưu, khởi động lại mô-đun vừa sửa.

## Chọn bộ kết nối

| Gateway | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.viVN.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.viVN.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.viVN.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.viVN.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.viVN.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.viVN.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.viVN.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.viVN.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.viVN.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## Gửi ngay khi có thay đổi

Với MELSEC, Modbus TCP, ADS, S7, FINS và máy khách OPC UA, đặt `Interval` là `00:00:00.100` và `RepublishInterval` là `00:00:05`. Thiết bị được đọc mỗi 100 ms. Khi giá trị hoặc chất lượng thay đổi, mẫu được gửi ngay trong lần đọc đó. Giá trị không đổi được gửi lại sau 5 giây. Đặt 0 để gửi mọi mẫu. Chọn khoảng từ một chu kỳ đọc đến một ngày và ngắn hơn thời hạn của bên nhận.

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## Tùy chỉnh gateway

Mở riêng dự án gateway. NuGet cài cả gói máy khách. Chỉnh `EquipmentBehavior.CreatePayload` trong ví dụ, xuất tệp EXE rồi chọn **EXE tùy chỉnh** trong Launcher.

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
