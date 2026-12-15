# Giấy phép bên thứ ba

[English](THIRDPARTY-LICENSE.md) · [한국어](THIRDPARTY-LICENSE.koKR.md) · [简体中文](THIRDPARTY-LICENSE.zhCN.md) · [日本語](THIRDPARTY-LICENSE.jaJP.md) · [Deutsch](THIRDPARTY-LICENSE.deDE.md) · [Español](THIRDPARTY-LICENSE.esES.md)

[Tổng quan về RealLink2](README.viVN.md)

Dưới đây là các công cụ RealLink2 sử dụng. Tìm tên công cụ rồi mở liên kết để đọc giấy phép. DLL dùng `nlohmann/json` để kiểm tra JSON. Ứng dụng C chỉ cần tệp tiêu đề công khai và các tệp SDK phù hợp.

[![.NET · MQTTnet / C · libmosquitto / Broker · SQLite / Gateway · Secs4Net](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)

## Gói .NET

<details>
<summary>Xem chi tiết</summary>

[Directory.Packages.props](Directory.Packages.props) liệt kê phiên bản tham chiếu trực tiếp. Xem `obj/project.assets.json` của thư viện, máy chủ hoặc ví dụ để biết phiên bản thực tế theo từng nền tảng .NET.

</details>

| Thành phần | Phiên bản | Giấy phép |
| --- | --- | --- |
| MQTTnet | .NET Framework 4.8.1 → 4.3.7.1207 · .NET 8/9/10 → 5.2.0.1603 | [MIT](https://github.com/dotnet/MQTTnet/blob/master/LICENSE) |
| ModelContextProtocol · ModelContextProtocol.Core · ModelContextProtocol.AspNetCore | 2.2.0 | [Apache-2.0](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/LICENSE) |
| MQTTnet.Server | 5.2.0.1603 | [MIT](https://www.nuget.org/packages/MQTTnet.Server/5.2.0.1603) |
| Microsoft.Data.Sqlite | 10.0.16 | [MIT](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16) |
| SQLitePCLRaw (trình cung cấp và gói tích hợp) | 2.1.14 | [Apache-2.0](https://github.com/ericsink/SQLitePCL.raw/blob/main/LICENSE.TXT) |
| `Microsoft.Extensions.*`, `Microsoft.Bcl.AsyncInterfaces`, `System.*` | `Microsoft.Extensions.*` 10.0.16 / 11.0.1 · Các phiên bản khác tùy nền tảng .NET | [MIT](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |
| Newtonsoft.Json | 13.0.4 | [MIT](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/LICENSE.md) |
| Newtonsoft.Json.Schema | [4.0.2](https://www.nuget.org/packages/Newtonsoft.Json.Schema/4.0.2) | [GNU AGPL 3.0 hoặc giấy phép thương mại của Newtonsoft](https://github.com/JamesNK/Newtonsoft.Json.Schema/blob/master/LICENSE.md) |
| CommunityToolkit.Mvvm | 8.4.2 | [MIT](https://github.com/CommunityToolkit/dotnet/blob/main/License.md) |
| Secs4Net · Cổng kết nối SECS/GEM | .NET 8 / 9 / 10 · 3.1.0 | [MIT](https://www.nuget.org/packages/Secs4Net/3.1.0) |
| Secs4Net | .NET Framework 4.8.1 · 2.4.4 | [MIT](https://www.nuget.org/packages/Secs4Net/2.4.4) |
| Meziantou.Polyfill | .NET Framework 4.8.1 · 1.0.174 | [MIT](https://www.nuget.org/packages/Meziantou.Polyfill/1.0.174) |
| CommunityToolkit.HighPerformance | .NET Framework 4.8.1 · 8.4.0 | [MIT](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/8.4.0) |
| OPC Foundation .NET Standard · OPC UA Client / Server | 1.5.378.196 | [Client](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Client/1.5.378.196/License) · [Server](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Server/1.5.378.196/License) |

## Thành phần gốc

DLL gốc dùng MQTT qua TCP và được biên dịch từ mã nguồn đi kèm. Tập lệnh nhập ghi mã băm gốc và điều chỉnh tệp tiêu đề Mosquitto để liên kết tĩnh. Phân phối kèm thư mục `licenses` bên cạnh DLL.

| Thành phần | Phiên bản | Giấy phép |
| --- | --- | --- |
| Eclipse Mosquitto | 2.1.4 | [EPL-2.0 hoặc Eclipse Distribution License 1.0 (BSD-3-Clause)](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/LICENSE.txt) · [Thông báo](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/NOTICE.md) |
| JSON for Modern C++ | 3.12.0 | [MIT](https://github.com/nlohmann/json/blob/v3.12.0/LICENSE.MIT) |
| cJSON | 1.7.19 | [MIT](https://github.com/DaveGamble/cJSON/blob/v1.7.19/LICENSE) |
| [Pthreads4W](https://sourceforge.net/projects/pthreads4w/) | 3.0.0 | Apache-2.0 · `licenses/pthreads4w` (LICENSE, NOTICE, CONTRIBUTORS) |
| SQLite (`SQLitePCLRaw.lib.e_sqlite3`) | 3.53.3 | [Phạm vi công cộng](https://sqlite.org/copyright.html) |
| Rockey4ND | Windows x64 | Thư viện kiểm tra khóa USB chỉ cài cùng broker. |

Khi phân phối lại, đính kèm bản gốc giấy phép, thông báo bản quyền và các thông báo bên thứ ba áp dụng cho từng thành phần. Với `Newtonsoft.Json.Schema`, xem điều khoản AGPL hoặc thương mại trong `LICENSE.md` của gói.

## Biểu tượng trong tài liệu

Sổ tay lập trình viên và bài giới thiệu sử dụng bộ Material Icons của Google. [Apache-2.0](https://github.com/labspiral/reallink2/blob/main/docs/MATERIAL-ICONS-LICENSE.txt)
