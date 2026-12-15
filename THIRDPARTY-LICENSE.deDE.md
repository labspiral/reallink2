# Drittlizenzen

[English](THIRDPARTY-LICENSE.md) · [한국어](THIRDPARTY-LICENSE.koKR.md) · [简体中文](THIRDPARTY-LICENSE.zhCN.md) · [日本語](THIRDPARTY-LICENSE.jaJP.md) · [Tiếng Việt](THIRDPARTY-LICENSE.viVN.md) · [Español](THIRDPARTY-LICENSE.esES.md)

[Überblick über RealLink2](README.deDE.md)

Diese Werkzeuge werden von RealLink2 verwendet.

Suchen Sie den Namen und öffnen Sie den Link zur Lizenz.

Die native DLL prüft JSON mit `nlohmann/json`.

Für C reichen der öffentliche Header und die passenden SDK-Dateien.

[![.NET · MQTTnet / C · libmosquitto / Broker · SQLite / Gateway · Secs4Net](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)

## Verwaltete Pakete

<details>
<summary>Weitere Einzelheiten</summary>

[Directory.Packages.props](Directory.Packages.props) enthält die direkten Versionen für Bibliothek, Server und Demos. Die aufgelösten Versionen stehen je Zielframework in `obj/project.assets.json` des Projekts.

</details>

| Komponente | Version | Lizenz |
| --- | --- | --- |
| MQTTnet | .NET Framework 4.8.1 → 4.3.7.1207 · .NET 8/9/10 → 5.2.0.1603 | [MIT](https://github.com/dotnet/MQTTnet/blob/master/LICENSE) |
| ModelContextProtocol · ModelContextProtocol.Core · ModelContextProtocol.AspNetCore | 2.2.0 | [Apache-2.0](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/LICENSE) |
| MQTTnet.Server | 5.2.0.1603 | [MIT](https://www.nuget.org/packages/MQTTnet.Server/5.2.0.1603) |
| Microsoft.Data.Sqlite | 10.0.16 | [MIT](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16) |
| SQLitePCLRaw (Anbieter und Bundle) | 2.1.14 | [Apache-2.0](https://github.com/ericsink/SQLitePCL.raw/blob/main/LICENSE.TXT) |
| `Microsoft.Extensions.*`, `Microsoft.Bcl.AsyncInterfaces`, `System.*` | `Microsoft.Extensions.*` 10.0.16 / 11.0.1 · Weitere Versionen je Zielframework | [MIT](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |
| Newtonsoft.Json | 13.0.4 | [MIT](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/LICENSE.md) |
| Newtonsoft.Json.Schema | [4.0.2](https://www.nuget.org/packages/Newtonsoft.Json.Schema/4.0.2) | [GNU AGPL 3.0 oder kommerzielle Lizenz von Newtonsoft](https://github.com/JamesNK/Newtonsoft.Json.Schema/blob/master/LICENSE.md) |
| CommunityToolkit.Mvvm | 8.4.2 | [MIT](https://github.com/CommunityToolkit/dotnet/blob/main/License.md) |
| Secs4Net · SECS/GEM-Gateway | .NET 8 / 9 / 10 · 3.1.0 | [MIT](https://www.nuget.org/packages/Secs4Net/3.1.0) |
| Secs4Net | .NET Framework 4.8.1 · 2.4.4 | [MIT](https://www.nuget.org/packages/Secs4Net/2.4.4) |
| Meziantou.Polyfill | .NET Framework 4.8.1 · 1.0.174 | [MIT](https://www.nuget.org/packages/Meziantou.Polyfill/1.0.174) |
| CommunityToolkit.HighPerformance | .NET Framework 4.8.1 · 8.4.0 | [MIT](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/8.4.0) |
| OPC Foundation .NET Standard · OPC UA Client / Server | 1.5.378.196 | [Client](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Client/1.5.378.196/License) · [Server](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Server/1.5.378.196/License) |

## Native Komponenten

Die native DLL verwendet MQTT über TCP und wird aus den mitgelieferten Quellen gebaut.

Das Importskript dokumentiert die Hashwerte und passt den Mosquitto-Header für statisches Linken an.

Den Ordner `licenses` neben der DLL mitliefern.

| Komponente | Version | Lizenz |
| --- | --- | --- |
| Eclipse Mosquitto | 2.1.4 | [EPL-2.0 oder Eclipse Distribution License 1.0 (BSD-3-Clause)](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/LICENSE.txt) · [Hinweise](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/NOTICE.md) |
| JSON for Modern C++ | 3.12.0 | [MIT](https://github.com/nlohmann/json/blob/v3.12.0/LICENSE.MIT) |
| cJSON | 1.7.19 | [MIT](https://github.com/DaveGamble/cJSON/blob/v1.7.19/LICENSE) |
| [Pthreads4W](https://sourceforge.net/projects/pthreads4w/) | 3.0.0 | Apache-2.0 · `licenses/pthreads4w` (LICENSE, NOTICE, CONTRIBUTORS) |
| SQLite (`SQLitePCLRaw.lib.e_sqlite3`) | 3.53.3 | [Gemeinfrei](https://sqlite.org/copyright.html) |
| Rockey4ND | Windows x64 | USB-Lizenzbibliothek nur für den Broker. |

Bei der Weitergabe die Originallizenzen, Urheberrechtsvermerke und zutreffenden Hinweise der enthaltenen Komponenten beilegen. Für `Newtonsoft.Json.Schema` die AGPL- oder kommerziellen Bedingungen in `LICENSE.md` des Pakets prüfen.

## Symbole in der Dokumentation

Das Entwicklerhandbuch und die Präsentation verwenden Material Icons von Google. [Apache-2.0](https://github.com/labspiral/reallink2/blob/main/docs/MATERIAL-ICONS-LICENSE.txt)
