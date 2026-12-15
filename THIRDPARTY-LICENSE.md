# Third-party licenses

[한국어](THIRDPARTY-LICENSE.koKR.md) · [简体中文](THIRDPARTY-LICENSE.zhCN.md) · [日本語](THIRDPARTY-LICENSE.jaJP.md) · [Deutsch](THIRDPARTY-LICENSE.deDE.md) · [Tiếng Việt](THIRDPARTY-LICENSE.viVN.md) · [Español](THIRDPARTY-LICENSE.esES.md)

[RealLink2 overview](README.md)

RealLink2 uses the tools listed below. Find a tool by name and follow its link to read the license. The native DLL uses `nlohmann/json` to check JSON. A C app needs only the public header and the matching SDK files.

[![.NET · MQTTnet / C · libmosquitto / Broker · SQLite / Gateway · Secs4Net](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)

## Managed packages

<details>
<summary>More details</summary>

The [central package manifest](Directory.Packages.props) records direct versions. Each project's `obj/project.assets.json` records the package versions resolved for its target framework. This inventory covers the library, server, and demo projects.

</details>

| Component | Version | License and original notices |
| --- | --- | --- |
| MQTTnet | 4.3.7.1207 for .NET Framework, 5.2.0.1603 for .NET 8, 9 and 10 | MIT. [MQTTnet license](https://github.com/dotnet/MQTTnet/blob/master/LICENSE) |
| ModelContextProtocol · ModelContextProtocol.Core · ModelContextProtocol.AspNetCore | 2.2.0 | [Apache-2.0](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/LICENSE) |
| MQTTnet.Server | 5.2.0.1603 | MIT. [Package metadata and license](https://www.nuget.org/packages/MQTTnet.Server/5.2.0.1603) |
| Microsoft.Data.Sqlite | 10.0.16 | MIT. [Package metadata and license](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16) |
| SQLitePCLRaw managed provider and bundle | 2.1.14 | Apache-2.0. [SQLitePCLRaw license](https://github.com/ericsink/SQLitePCL.raw/blob/main/LICENSE.TXT) |
| Microsoft.Extensions packages, Microsoft.Bcl.AsyncInterfaces and System runtime packages | 10.0.16 or 11.0.1 for the Extensions family, with other versions resolved per framework | MIT. [Microsoft .NET license and third-party notices](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |
| Newtonsoft.Json | 13.0.4 | MIT. [Json.NET license](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/LICENSE.md) |
| Newtonsoft.Json.Schema | 4.0.2 | GNU AGPL 3.0 or a commercial license from Newtonsoft. The package ships `LICENSE.md`. [Package metadata](https://www.nuget.org/packages/Newtonsoft.Json.Schema/4.0.2) · [Json.NET Schema licensing](https://github.com/JamesNK/Newtonsoft.Json.Schema/blob/master/LICENSE.md) |
| CommunityToolkit.Mvvm | 8.4.2 | MIT. [Community Toolkit license](https://github.com/CommunityToolkit/dotnet/blob/main/License.md) |
| Secs4Net · SECS/GEM gateway | .NET 8 / 9 / 10 · 3.1.0 | [MIT](https://www.nuget.org/packages/Secs4Net/3.1.0) |
| Secs4Net | .NET Framework 4.8.1 · 2.4.4 | [MIT](https://www.nuget.org/packages/Secs4Net/2.4.4) |
| Meziantou.Polyfill | .NET Framework 4.8.1 · 1.0.174 | [MIT](https://www.nuget.org/packages/Meziantou.Polyfill/1.0.174) |
| CommunityToolkit.HighPerformance | .NET Framework 4.8.1 · 8.4.0 | [MIT](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/8.4.0) |
| OPC Foundation .NET Standard · OPC UA Client / Server | 1.5.378.196 | [Client](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Client/1.5.378.196/License) · [Server](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Server/1.5.378.196/License) |

## Native components

The native DLL builds from the vendored sources.

The import script records the upstream hashes and adapts the Mosquitto common header for static linking.

This build uses MQTT over TCP.

Include the `licenses` directory generated beside the DLL when redistributing it.

| Component | Version | License and original notices |
| --- | --- | --- |
| Eclipse Mosquitto | 2.1.4 | EPL-2.0 or Eclipse Distribution License 1.0 (BSD-3-Clause). [License](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/LICENSE.txt) · [Notice](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/NOTICE.md) |
| JSON for Modern C++ | 3.12.0 | MIT. [nlohmann/json license](https://github.com/nlohmann/json/blob/v3.12.0/LICENSE.MIT) |
| cJSON | 1.7.19 | MIT. [cJSON license](https://github.com/DaveGamble/cJSON/blob/v1.7.19/LICENSE) |
| Pthreads4W | 3.0.0 | Apache-2.0. See `licenses/pthreads4w` for LICENSE, NOTICE and CONTRIBUTORS. [Pthreads4W project](https://sourceforge.net/projects/pthreads4w/) |
| SQLite (`SQLitePCLRaw.lib.e_sqlite3`) | 3.53.3 | Public domain. [SQLite copyright](https://sqlite.org/copyright.html) |
| Rockey4ND | Windows x64 | USB license runtime installed with the broker only. |

When redistributing build output, include the original license texts, copyright notices, and applicable third-party notices for the components in that output.

Review the AGPL or commercial terms for any deployment that uses `Newtonsoft.Json.Schema`.

## Documentation icons

The developer manuals and presentations use Material Icons by Google. [Apache-2.0](https://github.com/labspiral/reallink2/blob/main/docs/MATERIAL-ICONS-LICENSE.txt)
