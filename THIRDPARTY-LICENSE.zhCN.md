# 第三方许可

[English](THIRDPARTY-LICENSE.md) · [한국어](THIRDPARTY-LICENSE.koKR.md) · [日本語](THIRDPARTY-LICENSE.jaJP.md) · [Deutsch](THIRDPARTY-LICENSE.deDE.md) · [Tiếng Việt](THIRDPARTY-LICENSE.viVN.md) · [Español](THIRDPARTY-LICENSE.esES.md)

[RealLink2 简介](README.zhCN.md)

下表列出 RealLink2 使用的工具。

找到名称，打开链接即可阅读许可条款。

原生 DLL 使用 `nlohmann/json` 检查 JSON。

C 程序只需公共头文件和对应的 SDK 文件。

[![.NET · MQTTnet / C · libmosquitto / Broker · SQLite / Gateway · Secs4Net](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)

## 托管包

<details>
<summary>查看细节</summary>

直接依赖的版本见 [Directory.Packages.props](Directory.Packages.props)。库、服务器和演示程序在各目标框架下实际解析的版本见各项目的 `obj/project.assets.json`。

</details>

| 组件 | 版本 | 许可证 |
| --- | --- | --- |
| MQTTnet | .NET Framework 4.8.1 → 4.3.7.1207 · .NET 8/9/10 → 5.2.0.1603 | [MIT](https://github.com/dotnet/MQTTnet/blob/master/LICENSE) |
| ModelContextProtocol · ModelContextProtocol.Core · ModelContextProtocol.AspNetCore | 2.2.0 | [Apache-2.0](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/LICENSE) |
| MQTTnet.Server | 5.2.0.1603 | [MIT](https://www.nuget.org/packages/MQTTnet.Server/5.2.0.1603) |
| Microsoft.Data.Sqlite | 10.0.16 | [MIT](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16) |
| SQLitePCLRaw (提供程序和捆绑包) | 2.1.14 | [Apache-2.0](https://github.com/ericsink/SQLitePCL.raw/blob/main/LICENSE.TXT) |
| `Microsoft.Extensions.*`, `Microsoft.Bcl.AsyncInterfaces`, `System.*` | `Microsoft.Extensions.*` 10.0.16 / 11.0.1 · 其余版本取决于目标框架 | [MIT](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |
| Newtonsoft.Json | 13.0.4 | [MIT](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/LICENSE.md) |
| Newtonsoft.Json.Schema | [4.0.2](https://www.nuget.org/packages/Newtonsoft.Json.Schema/4.0.2) | [GNU AGPL 3.0 或 Newtonsoft 商业许可](https://github.com/JamesNK/Newtonsoft.Json.Schema/blob/master/LICENSE.md) |
| CommunityToolkit.Mvvm | 8.4.2 | [MIT](https://github.com/CommunityToolkit/dotnet/blob/main/License.md) |
| Secs4Net · SECS/GEM 网关 | .NET 8 / 9 / 10 · 3.1.0 | [MIT](https://www.nuget.org/packages/Secs4Net/3.1.0) |
| Secs4Net | .NET Framework 4.8.1 · 2.4.4 | [MIT](https://www.nuget.org/packages/Secs4Net/2.4.4) |
| Meziantou.Polyfill | .NET Framework 4.8.1 · 1.0.174 | [MIT](https://www.nuget.org/packages/Meziantou.Polyfill/1.0.174) |
| CommunityToolkit.HighPerformance | .NET Framework 4.8.1 · 8.4.0 | [MIT](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/8.4.0) |
| OPC Foundation .NET Standard · OPC UA Client / Server | 1.5.378.196 | [Client](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Client/1.5.378.196/License) · [Server](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Server/1.5.378.196/License) |

## 原生组件

原生 DLL 使用随库提供的源码构建，通过 TCP 传输 MQTT。

导入脚本记录上游哈希并调整 Mosquitto 头文件以进行静态链接。

分发时请附带 DLL 旁的 `licenses` 目录。

| 组件 | 版本 | 许可证 |
| --- | --- | --- |
| Eclipse Mosquitto | 2.1.4 | [EPL-2.0 或 Eclipse Distribution License 1.0 (BSD-3-Clause)](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/LICENSE.txt) · [声明](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/NOTICE.md) |
| JSON for Modern C++ | 3.12.0 | [MIT](https://github.com/nlohmann/json/blob/v3.12.0/LICENSE.MIT) |
| cJSON | 1.7.19 | [MIT](https://github.com/DaveGamble/cJSON/blob/v1.7.19/LICENSE) |
| [Pthreads4W](https://sourceforge.net/projects/pthreads4w/) | 3.0.0 | Apache-2.0 · `licenses/pthreads4w` (LICENSE, NOTICE, CONTRIBUTORS) |
| SQLite (`SQLitePCLRaw.lib.e_sqlite3`) | 3.53.3 | [公有领域](https://sqlite.org/copyright.html) |
| Rockey4ND | Windows x64 | 仅随代理安装的 USB 许可验证库。 |

再分发时请保留各组件的原始许可文本、版权及适用的第三方声明。使用 `Newtonsoft.Json.Schema` 时请核对包内 `LICENSE.md` 的 AGPL 或商业许可条款。

## 文档图标

开发者手册和产品介绍演示文稿使用了 Google 的 Material Icons。 [Apache-2.0](https://github.com/labspiral/reallink2/blob/main/docs/MATERIAL-ICONS-LICENSE.txt)
