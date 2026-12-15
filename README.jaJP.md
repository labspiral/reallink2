# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 は、半導体・ディスプレイ製造装置向けの通信・モジュール管理プラットフォームです。** モーターとアクチュエーターの制御、操作画面（HMI）、画像検査、レーザー制御を個別に開発できます。異なるプラットフォームで動く .NET、C、C++ のモジュールも、MQTT 5 で同じ手順でデータを交換できます。

例えば、ディスプレイパネルに識別番号を刻印する装置では、パネルの位置、加工時間、検査結果、生産枚数を一つの画面で確認できます。

[![RealLink2 · MQTT](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)

[ブローカー](BROKER.jaJP.md) · [ランチャー](LAUNCHER.jaJP.md) · [デモ](DEMOS.jaJP.md) · [変更履歴](HISTORY.jaJP.md) · [サードパーティライセンス](THIRDPARTY-LICENSE.jaJP.md) · [.NET モジュールの作成](DEMOS.jaJP.md#module-template) · [.NET / Native C API](API.jaJP.md)

[開発者マニュアル](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.jaJP.docx) · [製品紹介資料（英語）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [製品紹介資料（韓国語）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## 主な特長

- **装置ごとの配布と運用。** ランチャーでプロジェクトに配布フォルダーを取り込み、起動順を設定します。接続状態を確認し、各モジュールの警告やエラーを統合ログで時系列に追えます。
- **[ゲートウェイ](GATEWAY.jaJP.md)** — 標準または独自のゲートウェイで PLC や工場ホストと接続できます。
- 複数のクライアントに一括配信し、実行中に購読をまとめて追加・解除できます。
- 非同期要求とタイムアウト付き同期呼び出しに対応します。 **Sampled** — 最新の数値をローカルで読み書きし、MQTT 通信はバックグラウンドで処理します。
- QoS 0 / 1 / 2 · Retain · TCP_NODELAY

[MQTT](#mqtt) · [クイックスタート](#start) · [MQTT 通信の流れ](#flow) · [Sampled](API.jaJP.md#sampled-loop) · [環境別サンプル](#examples)

## パネル刻印装置を構成する5つのモジュール

モーション制御がパネルの位置を合わせ、レーザー制御が番号を刻印します。画像検査はカメラで番号を読み取れるかを確認し、ゲートウェイは PLC から生産枚数を読み取ります。各モジュールがブローカーに値を送信し、UI が必要なトピックを購読して表示します。

```mermaid
flowchart LR
    M["モーション制御"] -->|位置| B["RealLink2 ブローカー"]
    L["レーザー制御"] -->|加工結果| B
    V["画像検査"] -->|検査結果| B
    PLC["PLC"] -->|D101| G["ゲートウェイ"]
    G -->|生産枚数| B
    B -->|購読した値| UI["操作画面 · HMI"]
```

以下のトピックには共通の接頭辞 `equipment/eq01/` が付きます。

| モジュール | トピック | 動作例 |
| --- | --- | --- |
| モーション制御 | `motion/X/position` | X 軸の現在位置を mm 単位で送信します。 |
| レーザー制御 | `laser/process/result` | ジョブ `L01` の加工時間が 125 ms だったことを通知します。 |
| 画像検査 | `vision/inspection/result` | 画像 `F01` の判定 `PASS` と欠陥数 0 を送信します。 |
| ゲートウェイ | `state/count` | PLC の `D101` から生産枚数 112 枚を読み取って送信します。 |
| 操作画面 (HMI) | `motion/+/position` | 一つの購読で X 軸と Y 軸の位置を表示します。 |

同じトピックを購読するだけで、送信側を変えずに画面を増やせます。

精密な軸制御とインターロックは現場の制御器で処理します。保存された位置が古い場合があるため、使用前に測定時刻と有効期間を確認してください。

## サンプルから始める

1. [GitHub Releases](https://github.com/labspiral/reallink2/releases) から RealLink2 Broker と Launcher の Windows x64 用統合インストーラーをダウンロードします。 先に .NET 10 Desktop Runtime と ASP.NET Core 10 Runtime (x64) をインストールし、セットアップで両方のアプリを選択します。
2. .NET 9 SDK と Visual Studio 2022 17.12 以降で `reallink2.sln` を Debug ビルドします。クライアント SDK は NuGet.org から復元されます。
3. 隔離したテスト環境で Broker の **ブローカー開始** を押します。既定のアドレスは `127.0.0.1:1883` です。
4. Launcher の **設定 → 一般 → プロジェクトの親フォルダー** で下記の親フォルダーを選びます。複数のプロジェクトを格納する場所です。`default` や `modules` は選択しません。 `bin\Debug\net9.0-windows\projects`
5. `default` → **モジュール検出** の順に選び、パスと ID を確認します。`CSharpConsoleApp` を選んで保存し、**装置起動** を押します。
6. Broker で `equipment/console/sequence/cycleHz` を検索します。値が更新されればコンソールからデータが届いています。

```text
projects/
├── default/
│   ├── modules/
│   │   └── CSharpConsoleApp/CSharpConsoleApp.exe
│   ├── ui/
│   │   └── WinFormsApp/WinFormsApp.exe
│   ├── modules.json
│   ├── mqtt.json
│   ├── gateways/
│   └── logs/
└── RealLink1/
    └── modules/
```

一覧と起動順はプロジェクトごとの `modules.json` に保存されます。両フォルダーが検索対象です。手動接続のアプリは起動後に **接続** を押すと MQTT に接続します。

[MCP — AI で装置の状態を確認する](MCP.jaJP.md)

[EXE と .NET DLL のモジュール](LAUNCHER.jaJP.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

## 検査結果を 1 件送る

A 工程のカメラで部品が合格しました。この結果を画面に表示してみましょう。

**トピック**は両方のアプリで決めた名前です。送る側も受ける側も `demo/result` を使います。

**ペイロード**は送る中身です。JSON では値に名前を付けます。`station` は検査場所です。`ok` は合格なら `true`、不合格なら `false` です。

```json
{"station":"A","ok":true}
```

1. RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。
2. テストクライアントを開いて接続します。`demo/result` を購読し、この名前のメッセージを受け取りたいと伝えます。
3. 別の ID でもう一つのクライアントを接続します。JSON を選び、上の内容を `demo/result` に発行します。Retain はオフにします。
4. 最初のクライアントで `A` と `true` を確認します。
5. ブローカーで `demo/result` の行を[ウォッチ](BROKER.jaJP.md#watch-list)にドラッグします。`ok` を `false` に変えて再送すると、別のトピックを検索中でも最新値が更新されます。

### 自分のアプリから送る

接続後、2 台目の代わりに次のどちらかを使います。

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[コードを書かずに試す](BROKER.jaJP.md) · [.NET / Native C API](API.jaJP.md) · [C と C++ で JSON を送受信する](DEMOS.jaJP.md#native-json)

## MQTT

各クライアントはブローカーに接続します。

配信先はトピックで決まるため、発行側は相手のアドレスを知る必要がありません。

HMI が `equipment/axis/+/speed`、ロガーが `equipment/axis/#` を購読すると、制御部が `equipment/axis/0/speed` に発行した JSON 数値 `12.5` を両方で受信できます。

単位は mm/s などに統一します。

QoS は接続ごとの配信を定めます。

0 は最大 1 回、1 は最低 1 回（重複あり）、2 は正確に 1 回です。

動作完了はアプリの応答で確認します。

Retain は新規購読者のためにトピックごとの最後の保持値を残します。

状態に使い、単発の指令には使いません。

[MQTT](https://mqtt.org/) · [MQTT 5.0](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)

<a id="start"></a>

## 必要な機能を選ぶ

必要な機能に合わせて設定を一つ選びます。どのクライアントも配信、購読、要求と応答、ログ記録に対応します。画面の有無にかかわらず選び方は同じです。

| 必要な機能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信とログ | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 起動・停止・リセット処理 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 上記の処理と最新数値のローカル保存 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

接続のタイミングを自分で決める場合は `ConnectAsync` を呼びます。EXE で起動・停止・リセットを処理する場合は `ModuleHost.RunAsync` で実行します。

**クライアントの例** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## ライセンス

`SpiralLab.RealLink2` と `SpiralLab.RealLink2.Gateway` は商用でも無料で使用できます。完成したアプリに未変更の DLL を含めて無償で再配布できます。SDK 単体の再販売および改変は禁止されています。 (NuGet · `SDK-LICENSE.txt`)

- RealLink2 ブローカーを商用で利用するにはライセンスの購入が必要です。
- 有効な SpiralLab.Sirius3 ライセンスキーをお持ちの場合、追加購入なしで RealLink2 ブローカーを無料で利用できます。
- メール · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> ライセンスキーがない場合は、30 分間利用できる評価モードで起動します。

[ブローカーのライセンス契約全文](LICENSE.jaJP.md)

## クイックスタート

`127.0.0.1:1883` でテスト用 MQTT 5 ブローカーを起動します。

.NET 8 以降のコンソールから NuGet またはプロジェクト `SpiralLab.RealLink2` を参照し、次のコードを `Program.cs` に置きます。

保持値のないトピックと一意のクライアント ID を使います。

[RealLink2 ブローカー](BROKER.jaJP.md) · NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`

この例では `RealLinkMqttConfig` で直接接続します。`RealLinkFactory.Create(config)` に渡す設定で機能を選びます。

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        var config = new RealLinkMqttConfig { ClientId = "axis-hmi", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        const string topic = "equipment/axis/0/speed";
        var received = new TaskCompletionSource<TopicValue>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic && client.TryRead(topic, out var value))
                received.TrySetResult(value);
            return Task.CompletedTask;
        };

        await client.ConnectAsync();
        await client.SubscribeAsync(new[] { "equipment/axis/+/speed", "equipment/vision/#" });
        await client.PublishAsync(topic, 12.5);
        var sample = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine($"{sample.ReceivedAt:u}  {sample.ReadJson<double>()}");
    }
}
```

`PublishAsync` の完了時点では未受信の場合があります。

`TryRead` はローカルキャッシュを参照し、未受信なら `false` を返します。

古い値が読めるため（ダーティリード）、`ReceivedAt` または有効期限を確認します。

[複数トピックの管理](API.jaJP.md#topics) · [.NET / Native C API](API.jaJP.md) · [ペイロードサイズ](API.jaJP.md#payload-size) · [Sampled](API.jaJP.md#sampled-loop)

<a id="flow"></a>

## MQTT 通信の流れ

### 購読 · 発行 · 最新値の取得

```mermaid
sequenceDiagram
    participant A as 発行元
    participant M as MQTT ブローカー
    participant B as 購読者
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: キャッシュを更新して OnMessageReceivedAsync を呼び出す
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### 要求と応答

```mermaid
sequenceDiagram
    participant A as 要求側
    participant M as MQTT ブローカー
    participant B as 応答側
    B->>M: 要求トピックを購読
    A->>M: 必要に応じて応答トピックを購読
    A->>M: RequestAsync / Request
    M->>B: 要求・応答トピック・相関データ
    B->>M: ReplyAsync / Reply
    M-->>A: 同じ相関データで応答
```

[RequestAsync / ReplyAsync](API.jaJP.md#request-example)

## 対応ランタイム

| コンポーネント | 対応ランタイム |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder | Windows Win32 / Win64x · DLL |
| [C](demos/CApp/main.c) · [Python](demos/PythonApp/main.py) · [Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 · `RealLinkClient` |
| Web | HTTP → ASP.NET Core → MQTT |

[デモの .NET バージョンを選ぶ](DEMOS.jaJP.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

<a id="examples"></a>

## 環境別サンプル

- [C# · コンソール (.NET 8+)](DEMOS.jaJP.md#platform-console) · [VB.NET · コンソール (.NET 8+)](DEMOS.jaJP.md#platform-vb) · [WinForms · C#](DEMOS.jaJP.md#platform-winforms)
- [WPF · C#](DEMOS.jaJP.md#platform-wpf) · [Windows サービス · .NET Worker](DEMOS.jaJP.md#platform-service) · [MSVC C++ · コンソール](DEMOS.jaJP.md#platform-cpp)
- [MFC · C++](DEMOS.jaJP.md#platform-mfc) · [C++Builder · VCL](DEMOS.jaJP.md#platform-builder) · [C17 · Windows](DEMOS.jaJP.md#platform-c)
- [Python 3 · ctypes](DEMOS.jaJP.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.jaJP.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.jaJP.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). すべての権利を留保します。
