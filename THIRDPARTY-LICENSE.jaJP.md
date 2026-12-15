# サードパーティライセンス

[English](THIRDPARTY-LICENSE.md) · [한국어](THIRDPARTY-LICENSE.koKR.md) · [简体中文](THIRDPARTY-LICENSE.zhCN.md) · [Deutsch](THIRDPARTY-LICENSE.deDE.md) · [Tiếng Việt](THIRDPARTY-LICENSE.viVN.md) · [Español](THIRDPARTY-LICENSE.esES.md)

[RealLink2 の概要](README.jaJP.md)

RealLink2 で使うツールの一覧です。

名前を探し、リンクから利用条件を確認できます。

ネイティブ DLL が `nlohmann/json` で JSON を確認します。

C アプリには公開ヘッダーと対象環境の SDK ファイルを用意します。

[![.NET · MQTTnet / C · libmosquitto / Broker · SQLite / Gateway · Secs4Net](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)

## マネージドパッケージ

<details>
<summary>詳しく見る</summary>

ライブラリ、サーバー、デモの直接参照は [Directory.Packages.props](Directory.Packages.props)、対象フレームワークごとの解決結果は各プロジェクトの `obj/project.assets.json` で確認できます。

</details>

| コンポーネント | バージョン | ライセンス |
| --- | --- | --- |
| MQTTnet | .NET Framework 4.8.1 → 4.3.7.1207 · .NET 8/9/10 → 5.2.0.1603 | [MIT](https://github.com/dotnet/MQTTnet/blob/master/LICENSE) |
| ModelContextProtocol · ModelContextProtocol.Core · ModelContextProtocol.AspNetCore | 2.2.0 | [Apache-2.0](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/LICENSE) |
| MQTTnet.Server | 5.2.0.1603 | [MIT](https://www.nuget.org/packages/MQTTnet.Server/5.2.0.1603) |
| Microsoft.Data.Sqlite | 10.0.16 | [MIT](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16) |
| SQLitePCLRaw (プロバイダーとバンドル) | 2.1.14 | [Apache-2.0](https://github.com/ericsink/SQLitePCL.raw/blob/main/LICENSE.TXT) |
| `Microsoft.Extensions.*`, `Microsoft.Bcl.AsyncInterfaces`, `System.*` | `Microsoft.Extensions.*` 10.0.16 / 11.0.1 · その他は対象フレームワークに依存 | [MIT](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |
| Newtonsoft.Json | 13.0.4 | [MIT](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/LICENSE.md) |
| Newtonsoft.Json.Schema | [4.0.2](https://www.nuget.org/packages/Newtonsoft.Json.Schema/4.0.2) | [GNU AGPL 3.0 または Newtonsoft の商用ライセンス](https://github.com/JamesNK/Newtonsoft.Json.Schema/blob/master/LICENSE.md) |
| CommunityToolkit.Mvvm | 8.4.2 | [MIT](https://github.com/CommunityToolkit/dotnet/blob/main/License.md) |
| Secs4Net · SECS/GEM ゲートウェイ | .NET 8 / 9 / 10 · 3.1.0 | [MIT](https://www.nuget.org/packages/Secs4Net/3.1.0) |
| Secs4Net | .NET Framework 4.8.1 · 2.4.4 | [MIT](https://www.nuget.org/packages/Secs4Net/2.4.4) |
| Meziantou.Polyfill | .NET Framework 4.8.1 · 1.0.174 | [MIT](https://www.nuget.org/packages/Meziantou.Polyfill/1.0.174) |
| CommunityToolkit.HighPerformance | .NET Framework 4.8.1 · 8.4.0 | [MIT](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/8.4.0) |
| OPC Foundation .NET Standard · OPC UA Client / Server | 1.5.378.196 | [Client](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Client/1.5.378.196/License) · [Server](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Server/1.5.378.196/License) |

## ネイティブコンポーネント

ネイティブ DLL は同梱ソースからビルドし、TCP で MQTT を使用します。

取込スクリプトに元のハッシュと Mosquitto ヘッダーの静的リンク用変更があります。

配布時は DLL と同じ場所の `licenses` フォルダーを同梱してください。

| コンポーネント | バージョン | ライセンス |
| --- | --- | --- |
| Eclipse Mosquitto | 2.1.4 | [EPL-2.0 または Eclipse Distribution License 1.0 (BSD-3-Clause)](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/LICENSE.txt) · [通知](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/NOTICE.md) |
| JSON for Modern C++ | 3.12.0 | [MIT](https://github.com/nlohmann/json/blob/v3.12.0/LICENSE.MIT) |
| cJSON | 1.7.19 | [MIT](https://github.com/DaveGamble/cJSON/blob/v1.7.19/LICENSE) |
| [Pthreads4W](https://sourceforge.net/projects/pthreads4w/) | 3.0.0 | Apache-2.0 · `licenses/pthreads4w` (LICENSE, NOTICE, CONTRIBUTORS) |
| SQLite (`SQLitePCLRaw.lib.e_sqlite3`) | 3.53.3 | [パブリックドメイン](https://sqlite.org/copyright.html) |
| Rockey4ND | Windows x64 | ブローカーにのみ同梱される USB ライセンス確認用ライブラリ。 |

再配布するコンポーネントのライセンス原文、著作権表示、必要な第三者通知を同梱してください。

`Newtonsoft.Json.Schema` を使用する場合はパッケージの `LICENSE.md` で AGPL または商用条件を確認してください。

## ドキュメントのアイコン

開発者マニュアルと製品紹介資料には Google の Material Icons を使用しています。 [Apache-2.0](https://github.com/labspiral/reallink2/blob/main/docs/MATERIAL-ICONS-LICENSE.txt)
