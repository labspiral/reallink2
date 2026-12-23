# Cổng kết nối OPC UA Server · OpcUaServerGatewayApp

[English](GATEWAY_OPCUASERVER.md) · [한국어](GATEWAY_OPCUASERVER.koKR.md) · [简体中文](GATEWAY_OPCUASERVER.zhCN.md) · [日本語](GATEWAY_OPCUASERVER.jaJP.md) · [Deutsch](GATEWAY_OPCUASERVER.deDE.md) · **Tiếng Việt** · [Español](GATEWAY_OPCUASERVER.esES.md)

[Tổng quan về gateway](LAUNCHER.viVN.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.viVN.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## Bắt đầu tại đây

Khởi động broker RealLink2. Broker chuyển tin giữa các ứng dụng.

> Dùng `--check` để kiểm tra tệp mà không kết nối. Kiểm tra địa chỉ thiết bị thử trước khi chạy.

Hiển thị nhiệt độ MQTT trong ứng dụng OPC UA. Khởi động gateway máy chủ. Tắt Retain và gửi JSON dưới đây đến `equipment/eq01/state/temperature`. Đọc `Chamber.Temperature` trong ứng dụng OPC UA. Kết quả là `25.3`.

```json
{"value":25.3,"quality":"Good"}
```

Thêm **OPC UA Server** trong Launcher và kết nối tới `opc.tcp://HOST:4841/RealLink2`.

Xác minh chứng chỉ hai bên trước khi tin cậy.

Máy chủ lưu chứng chỉ trong `server-pki`.

Mặc định dùng SignAndEncrypt và người dùng ẩn danh.

Hạn chế truy cập mạng.

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

Phát dữ liệu khi tắt Retain. Đọc hoặc đăng ký nút dưới **Objects → RealLink2**. Dữ liệu thiếu, sai hoặc hết hạn có trạng thái lỗi. Thời hạn mặc định là 30 giây.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

Gửi `[1,2,3]` không giữ lại. Đọc `Line.Speed` dưới dạng mảng ba số Double. Sai độ dài sẽ trả `BadTypeMismatch`. Mảng hợp lệ tiếp theo sẽ khôi phục giá trị. `OpcCommand` chỉ nhận một giá trị.

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

Mặc định tắt ghi lệnh. Bật mã hóa và `AllowCommands`, rồi bỏ dấu chú thích ở dòng CSV. Lệnh được xếp hàng với QoS 0 và không dùng Retain. Xác nhận kết quả qua chủ đề riêng của thiết bị.

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
