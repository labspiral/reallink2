# RealLink2 · デモ

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [简体中文](DEMOS.zhCN.md) · [Deutsch](DEMOS.deDE.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.jaJP.md) · [.NET / Native C API](API.jaJP.md)

モジュールは一つの仕事を担当するプログラムです。ブローカーがメッセージを届け、ランチャーがプログラムを起動、停止します。

## まずはここから

Visual Studio で起動プロジェクトを選びます。

C と C++ は `SpiralLab.RealLink2.CApi/lib/x64` または `SpiralLab.RealLink2.CApi/lib/Win32` の DLL とインポートライブラリを使用します。

MFCApp には v143 用 MFC が必要です。

[GitHub Releases](https://github.com/labspiral/reallink2/releases) から RealLink2 Broker と Launcher の Windows x64 用統合インストーラーをダウンロードします。

初期状態では Server と Launcher の両方が選択されます。

片方だけを導入する場合は不要な項目をオフにします。

先に .NET 10 Desktop Runtime と ASP.NET Core 10 Runtime (x64) を導入し、匿名の平文 TCP は隔離した試験ネットワークで使用してください。

デモをビルドし、ランチャーの設定でプロジェクトのルートを `bin/<Debug|Release>/projects` に指定します。`default` を選んで**モジュール検出**します。

必要なモジュールを選んで **保存** を押します。実行ファイルの場所は、一覧でモジュールを選び、**モジュールのフォルダーを開く** を押すと確認できます。

実行中でも未接続の場合があります。接続状態は MQTT 列で確認してください。

<details>
<summary>実行ファイルはどこですか？</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/net9.0/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/net9.0/ModbusGatewayApp.exe
  modules/AdsGatewayApp/net9.0/AdsGatewayApp.exe
  modules/S7GatewayApp/net9.0/S7GatewayApp.exe
  modules/FinsGatewayApp/net9.0/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/net9.0/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/net9.0/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/net9.0/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  modules/CSharpServiceApp/net9.0-windows/CSharpServiceApp.exe
  modules/VbApp/net9.0-windows/VbApp.exe
  modules/CSharpWebApp/net9.0/CSharpWebApp.exe
  modules/WinFormsApp/net9.0-windows/WinFormsApp.exe
  modules/WpfApp/net9.0-windows/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

まず [CApp](demos/CApp/main.c) または [CppApp](demos/CppApp/CppApp.cpp) をご覧ください。開始、停止、リセットの関数はランチャーガイドで比較できます。 [モジュールのライフサイクル](LAUNCHER.jaJP.md#native-modules)

登録したモジュールは一つの一覧で管理します。先頭列をドラッグして起動順を変更できます。

一覧の先頭列をドラッグしてモジュールの順序を決めます。有効な項目を上から順に起動し、逆順に停止します。複数選択でも同じ順序です。リセットとデバッグには `ModuleHost` が必要です。

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="demo-framework"></a>

## デモの .NET バージョンを選ぶ

クライアントとゲートウェイのパッケージは次の 4 環境に対応します。デモの既定値は .NET 9 です。変更するには `reallink2.sln` があるフォルダーで PowerShell を開きます。

Visual Studio では開始ボタンの横で対象を選択します。コマンドラインでは `-f` で指定します。WinForms、WPF、Windows サービスを .NET 9 で実行する場合は `-f net9.0-windows` を使います。SDK 10 以降では .NET 10 も選択できます。

| 対象 | `-f` | デモ |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | 全 14 件 |
| .NET Framework 4.8.1 | `net481` | CSharpWebApp を除く 13 件 |

### コンソールのデモをビルドする

Windows に .NET Framework 4.8.1 ターゲットパックをインストールします。`CSharpWebApp` は ASP.NET Core を使うため .NET 8、9、10 で実行します。

```powershell
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

`127.0.0.1:1883` でブローカーを起動し、`CSharpConsoleApp` を実行します。接続したテストクライアントで `equipment/console/sequence/input` に数値 `12.5` を送ります。`equipment/console/sequence/output` に `25` が表示されます。

### PLC なしで設定を確認する

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.` と表示されれば、設定とマッピングを読み込めています。このテストでは機器に接続しません。

ランチャーでプロジェクトのルートを `bin/Release/projects` に設定します。モジュール検出で各モジュールの実行バージョンを 1 つ選びます。以下は .NET 9 の例です。

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## RealLink2 ブローカー · `127.0.0.1:1883`

リポジトリ直下の Developer PowerShell から実行します。

ブローカー停止中に「新規」で空の `demo` を作成するか既存プロジェクトをコピーし、選択して開始します。

次回からは 2 番目のコマンドで起動できます。

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**設定 → 一般 → 言語 → 保存** · **プロジェクト → ブローカー開始**

- **新規クライアント A → 接続** → `test/#` → **購読**
- **新規クライアント B → 接続** → `test/value` → `{"value":12.5}` → **発行**
- **A → 受信** · **トピックモニター → ペイロード**
- **サーバーを終了** → ブローカーが停止し、すべてのクライアントが切断されます。

<a id="native-json"></a>

## C と C++ で JSON を送受信する

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.jaJP.md)

1. `CApp` と `CppApp` を同じ構成でビルドし、`127.0.0.1:1883` でブローカーを起動します。テストクライアントで先に `cApp/ready` と `cppApp/ready` を購読します。
2. 先に `CppApp.exe` を起動します。別の端末で CApp の出力フォルダーに移動し、次のコマンドを実行します。

```powershell
.\CApp.exe --check-json
```

CApp が `cppApp/check` に `{"id":7}` を送り、CppApp がコールバック内で返答します。

CApp はループ開始前に最長 2 秒待ちます。

各端末で Ctrl+C を押すと停止します。

**RealLink2 ブローカー**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
{
  "ready": true
}
```

[main.c](demos/CApp/main.c) を開きます。両方のアプリが `from` と `value` を使います。`rl2_mqtt_json_encode` で 2 つの値を JSON に変換し、`rl2_mqtt_json_decode` で読み戻します。CApp は受け取った応答をそのまま表示した後、`rl2_mqtt_json_dump` で字下げしたコピーを表示します。

Sampled で `cApp/ready` などの JSON トピックは `directPublishTopics` または `direct_publish_topics` に登録し、ループ外で送ります。`writeTopics` と `write_topics` は数値専用です。

`writeTopics` と `write_topics` は数値専用です。

## [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/CppApp/CppApp.cpp)

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

CppApp、CSharpConsoleApp の順に起動します。

C# は起動時に `b/test` を送信します。

C++ は `cppApp/request` の内容を返し、C# は `consoleApp/request` に応答します。

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
```

### C、C++、C# で Sampled を試す

入力に 12.5 を送り、出力が 25 になることを確認します。ループはローカルの値を読み、バックグラウンドで最新の結果を配信します。

| Sampled の例 | 数値の読み取り | 数値の発行 |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

CApp（`--once` なし）、CppApp、CSharpConsoleApp のいずれかを起動します。

`equipment/+/sequence/output` を購読し、対応する入力に Retain なしで `12.5` を1回送ります。

入力から250ms以内は `25` が繰り返し出力されます。

毎回ローカル値を処理した後に `Sleep(1)` または `Thread.Sleep(1)` で待機します。10ms は MQTT ワーカーの出力確認間隔です。中間値は省略される場合があります。

| デモ | 入力 | 出力 |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

`input2` に `4.5` を送り、`output2` で `9` を確認します。`equipment/+/sequence/+` を購読すると両方の組が見えます。

各アプリの共通パスを先頭に付けます。

`run_cycle`（C/C++）と `RunCycleAsync`（C#）で3つの数値を読みます。

`count` は0から100の整数のみ受け付けます。

JSON の真偽値と UTF-8 文字列は通常の MQTT コールバックで扱います。

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

`equipment/+/sequence/cycleHz` を購読します。

各モジュールは入力がなくても実行回数を経過秒数で割った値を約1秒ごとに送ります。

リセット待ちは除外され、処理時間やスケジューリングで周波数は変わります。

CApp、CppApp、CSharpConsoleApp の実行頻度を比べてみましょう。各アプリが一度発行したら、ブローカーで `equipment/+/sequence/cycleHz` を検索し、**+ 検索結果** を押します。[ウォッチ](BROKER.jaJP.md#watch-list) にはアプリごとに 1 行ずつ表示されます。数値は 1 秒あたりのループ実行回数で、MQTT メッセージ数とは異なります。

## Windows と Web のクライアント

両方を接続し、一方で **Write value** を押して値を書き込み、もう一方で **Read value** を押して読み取ります。

ログ行を選ぶと JSON を確認できます。

| デモ | 操作 |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp) ↔ [WpfApp](demos/WpfApp) | `a/test` で値を交換し、**Request WPF** または **Request WinForms** で要求と応答を確認します。 |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | WinFormsApp と接続します。MFCApp から `a/test` に書き込み、WinFormsApp で読み取ります。MFCApp の **Request WinForms** で応答を確認します。 |
| [CSharpWebApp](demos/CSharpWebApp) | `http://127.0.0.1:5080` · `equipment/#` を購読し、JSON 送信後に完全なトピック名で読み取ります。 CSharpConsoleApp を起動し、`consoleApp/request` に対して **Send request** を押します。`ReplyAsync` の返信を 3 秒待ちます。タイムアウト時は処理結果が不明なため、再試行の前にモジュールログを確認してください。 |
| [CSharpServiceApp](demos/CSharpServiceApp) | コンソールまたは Windows サービスとして `serviceApp/request` に応答します。 |
| [CppBuilderApp](demos/CppBuilderApp) | C++Builder XE4 以降で `CppBuilderApp.cbproj` を開き、Win32 または Win64 でビルドします。対応する DLL が EXE と同じ場所にコピーされます。接続して `a/test` を読み書きし、CSharpServiceApp の実行中に **Request Service** を押します。 |

```powershell
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## C · Python · VB.NET · Delphi

テストクライアントで `equipment/demo/+/speed` を購読します。

各デモは JSON 数値 `12.5` を QoS 1、保持なしで発行し、自分の値を読み取ります。

第 1 引数でポートを変更できます。

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| デモ | コンポーネント |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/PythonApp/reallink.py) |
| [VbApp](demos/VbApp/Form1.vb) | WinForms · Connect → Write value → Read value · 12.5 mm/s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/DelphiApp/RealLink2.pas) |

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0-windows --project demos/VbApp
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## Retain の使い分け

定期的に送信する測定値には `RETAIN=0` を使います。現在の運転モードなど、新しい購読者にすぐに伝える状態には `RETAIN=1` を使います。

<a id="module-template"></a>

## .NET モジュールの作成

.NET 9 SDK と Visual Studio 2022 17.12 以降で `reallink2.sln` を開きます。`reallink2.sln` の .NET サンプルは NuGet.org から `SpiralLab.RealLink2` を復元します。ゲートウェイを使う場合は [gateway フォルダー](https://github.com/labspiral/reallink2/tree/main/gateway)で対象の `.csproj` を個別に開きます。`SpiralLab.RealLink2.Gateway` と一緒にクライアントもインストールされます。 出力先とパッケージのバージョンは各 `.csproj` または `.vbproj` で設定します。`Version="1.*"` は RealLink2 1.x の最新の安定版を選びます。

デモリポジトリのルートで次のコマンドを実行し、NuGet テンプレートから自分の `SensorApp` を作成します。

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

`bin/publish/vision/SensorApp.exe` を `vision` として登録し、起動します。`inspection/vision/result` を購読し、`inspection/vision/input` に数値 `42.25` を送ります。5 秒以内に受信した JSON で `fresh` が `true` になることを確認します。

[EXE と .NET DLL のモジュール](LAUNCHER.jaJP.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[ログ](LAUNCHER.jaJP.md#module-logs) — `Microsoft.Extensions.Logging` を読み込み、`client.Logger.LogInformation("Ready {Topic}", topic)` で記録します。

単独実行では `RealLinkFactory.Create(config, logger)` に `ILogger` を渡します。

ネイティブでは `rl2_log` を使います。

記録は制御ループの外で行います。 送信中にブローカーが停止したら `IOException` を処理します。

配信は未確認のため再接続時には購読のみ復元し、コマンドは再送しません。

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

テンプレートから作成したモジュールは最初の結果の発行とリセットを記録します。独自のゲートウェイを単独実行する場合も `GatewayHost.RunModuleAsync` に `logger: logger` を渡すと診断を取得できます。

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.jaJP.md#gateway-settings) — TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC・Modbus TCP・OPC UA の値を MQTT トピックに割り当て、SECS/GEM のパッシブサーバーとして動作します。 [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

**ゲートウェイ → ゲートウェイを追加** で種類と一意のモジュール ID を指定し、**組み込み** または **カスタム EXE** を選びます。

対応する発行済み EXE を指定すると、ランチャーが第 1 引数にインスタンスのフォルダーを渡します。

両タブの設定とトピックを確認して保存します。

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.jaJP.md) · [Modbus TCP](GATEWAY_MODBUS.jaJP.md) · [OPC UA Client](GATEWAY_OPCUA.jaJP.md) · [OPC UA Server](GATEWAY_OPCUASERVER.jaJP.md) · [SECS/GEM](GATEWAY_SECSGEM.jaJP.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.jaJP.md) · [Siemens S7](GATEWAY_S7.jaJP.md) · [Omron FINS/TCP](GATEWAY_FINS.jaJP.md)

同じ PC ではランチャーで共有メモリを選び、ブローカーと同じ名前を指定してください。

既定値は `reallink2` です。

直接起動時は `IsUseSharedMemory` を有効にします。

Windows セッションが異なる場合は TCP を使います。 C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 ブローカー](BROKER.jaJP.md)

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。

## 環境別サンプル

- MQTT 5 · `127.0.0.1:1883` · [デモ](DEMOS.jaJP.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- Visual Studio で起動プロジェクトを選びます。
  - C と C++ は `SpiralLab.RealLink2.CApi/lib/x64` または `SpiralLab.RealLink2.CApi/lib/Win32` の DLL とインポートライブラリを使用します。
  - MFCApp には v143 用 MFC が必要です。

<a id="platform-console"></a>

<details>
<summary>C# · コンソール (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "equipment/demo/csharp/speed";
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-csharp" });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        IMqtt mqtt = client;
        await client.StartAsync(timeout.Token);
        await mqtt.SubscribeAsync("equipment/demo/+/speed", cancellationToken: timeout.Token);
        await mqtt.PublishAsync(topic, 12.5, cancellationToken: timeout.Token);

        TopicValue sample;
        while (!mqtt.TryRead(topic, out sample))
            await Task.Delay(10, timeout.Token);

        Console.WriteLine(sample.Text);
        await client.StopAsync();
    }
}
```

</details>

<a id="platform-vb"></a>

<details>
<summary>VB.NET · WinForms</summary>

Visual Studio のデザイナーで Form1.vb を開きます。Connect、Write value の順に押します。Received に 12.5 が表示されたら、Read value を押して 12.5 mm/s を確認します。MQTT のコールバックはメッセージをキューに入れ、タイマーが 100 ms ごとに一覧を更新します。Request WinForms を試す前に WinFormsApp も接続します。

[Program.vb](demos/VbApp/Program.vb) · [Form1.vb](demos/VbApp/Form1.vb) · [Form1.Designer.vb](demos/VbApp/Form1.Designer.vb)

```vb
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports SpiralLab.RealLink2

Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim config As New RealLinkMqttConfig With {
            .ClientId = "VbApp",
            .IsAutoReconnect = True,
            .IsUseSharedMemory = False,
            .SubscribeTopics = New String() {"a/test", "vbApp/request"}
        }
        Using client As IMqtt = RealLinkFactory.Create(config)
            client.Logger.LogInformation("Opening VbApp")
            Using window As New Form1(client)
                Application.Run(window)
            End Using
        End Using
    End Sub
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

Visual Studio のデザイナーで [Form1.cs](demos/WinFormsApp/Form1.cs) を開きます。引数なしのコンストラクターは画面だけを作り、実行時に Main が IMqtt を渡します。Connect、Write value の順に押し、a/test の受信後に Read value を押すと 42 が表示されます。

Form1.cs の MQTT コールバックはプレビューをウィンドウ専用のキューに保存します。Windows Forms Timer は 100 ミリ秒ごとに最大 32 件を表示します。要求には画面の更新を待たずに応答します。以下は主な呼び出しの抜粋です。

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public Form1()
{
    InitializeComponent();
}

public Form1(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, EventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

[Form1.Designer.cs](demos/WinFormsApp/Form1.Designer.cs) · [DemoLogEntry.cs](demos/Shared/DemoLogEntry.cs)

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

Visual Studio のデザイナーで [MainWindow.xaml](demos/WpfApp/MainWindow.xaml) を開きます。引数なしのコンストラクターは画面だけを作り、実行時に Main が IMqtt を渡します。Connect、Write value の順に押し、a/test の受信後に Read value を押すと 42 が表示されます。

[MainWindow.xaml.cs](demos/WpfApp/MainWindow.xaml.cs) の MQTT コールバックはプレビューをウィンドウ専用のキューに保存します。DispatcherTimer は 100 ミリ秒ごとに最大 32 件を表示します。要求には画面の更新を待たずに応答します。以下は主な呼び出しの抜粋です。

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public MainWindow()
{
    InitializeComponent();
}

public MainWindow(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, RoutedEventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Windows サービス · .NET Worker</summary>

最初のコードでサービスを起動後、別の .NET 9 コンソールで 2 番目を実行します。 [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj) · [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

```csharp
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddWindowsService();
        builder.Services.AddHostedService<StatusWorker>();
        using var host = builder.Build();
        await host.RunAsync();
    }
}

public sealed class StatusWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-service", SubscribeTopics = new[] { "serviceApp/request" }, IsAutoReconnect = true });
        client.RequestReceivedAsync += e =>
            client.ReplyAsync(e.ApplicationMessage, new { ready = true });
        await ModuleHost.RunAsync(client, cancellationToken: stop);
    }
}
```

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        using var client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-hmi" });
        await client.ConnectAsync();
        var reply = await client.RequestAsync("serviceApp/request",
            new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
        Console.WriteLine(PayloadHelper.FromString(reply));
    }
}
```

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · コンソール</summary>

C と C++ は `reallink2_c.h` で同じ UTF-8 C API を使います。

MSVC は対応するインポートライブラリをリンクし、C++Builder は `GetProcAddress` で関数を読み込みます。 起動・停止のコールバックには `rl2_module_host_run`、直接接続には `rl2_mqtt_connect` を使います。すべての処理が終わったら `rl2_mqtt_destroy` でハンドルを解放します。 [CppApp](demos/CppApp/CppApp.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

static int start(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    return rl2_mqtt_connect(client);
}

static int stop(void *context)
{
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int online(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

int main()
{
    rl2_config config = {};
    config.client_id = "guide-cpp";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_module_create(&config);
    if (!client) return 1;
    rl2_module hooks = {};
    hooks.context = client;
    hooks.on_starting = start;
    hooks.on_stopping = stop;
    hooks.is_connected = online;
    rl2_module_info info = { "default", {0}, "Inspection", config.client_id };
    int ok = rl2_module_host_run(&hooks, &info, NULL);
    rl2_mqtt_destroy(client);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-mfc"></a>

<details>
<summary>MFC · C++</summary>

以下のクラスを `MFCApp` の前に置き、`InitInstance` で `MainDialog` を `SpeedDialog` に置き換えます。 [MFCApp](demos/MFCApp/MFCApp.vcxproj) · [resource.h](demos/MFCApp/resource.h) · [DemoClient](demos/MFCApp/DemoClient.cpp) · [MFC v143](DEMOS.jaJP.md)

```cpp
#include <afxwin.h>
#include <afxdialogex.h>
#include <atlconv.h>
#include "DemoClient.h"
#include "resource.h"

class SpeedDialog : public CDialogEx
{
    DemoClient client{ rl2_config{ "guide-mfc", "127.0.0.1", 1883, 0, nullptr, 1 } };
public:
    SpeedDialog() : CDialogEx(IDD_MFCAPP) {}

    BOOL OnInitDialog() override
    {
        CDialogEx::OnInitDialog();
        GetDlgItem(IDC_REQUEST_WINFORMS)->ShowWindow(SW_HIDE);
        SetTimer(1, 100, nullptr);
        return TRUE;
    }
    afx_msg void OnTimer(UINT_PTR)
    {
        const bool ready = client.is_connected();
        GetDlgItem(IDC_WRITE_VALUE)->EnableWindow(ready);
        GetDlgItem(IDC_DISCONNECT)->EnableWindow(ready);
        SetDlgItemText(IDC_CONNECTION, ready ? L"Connected" : L"Disconnected");
    }

    afx_msg void OnConnect()
    {
        if (!client.connect()) AfxMessageBox(L"connect failed");
    }

    afx_msg void OnWrite()
    {
        if (!client.WriteValue()) AfxMessageBox(L"Check connection");
    }

    afx_msg void OnRead()
    {
        CStringA value;
        if (client.TryReadValue(value))
            SetDlgItemText(IDC_PAYLOAD, CA2W(value, CP_UTF8));
        else
            SetDlgItemText(IDC_PAYLOAD, L"Waiting...");
    }

    afx_msg void OnDisconnect() { client.disconnect(); }
    DECLARE_MESSAGE_MAP()
};

BEGIN_MESSAGE_MAP(SpeedDialog, CDialogEx)
    ON_WM_TIMER()
    ON_BN_CLICKED(IDC_CONNECT, &SpeedDialog::OnConnect)
    ON_BN_CLICKED(IDC_WRITE_VALUE, &SpeedDialog::OnWrite)
    ON_BN_CLICKED(IDC_READ_VALUE, &SpeedDialog::OnRead)
    ON_BN_CLICKED(IDC_DISCONNECT, &SpeedDialog::OnDisconnect)
END_MESSAGE_MAP()
```

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

C と C++ は `reallink2_c.h` で同じ UTF-8 C API を使います。

MSVC は対応するインポートライブラリをリンクし、C++Builder は `GetProcAddress` で関数を読み込みます。 [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include "RealLinkApi.h"

bool check_dll(HMODULE dll)
{
    RealLinkApi api;
    if (!api.load(dll)) return false;
    rl2_config config = { 0 };
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = api.create(&config);
    if (!client) return false;
    api.destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

接続コールバック後に購読し、受信処理中にデータをコピーします。

`rl2_mqtt_destroy` が戻るまでコールバックを保持します。

デモは 5 秒待ち、失敗時は 0 以外を返します。 [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/CApp/main.c)

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "equipment/demo/c/speed";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "12.5", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
    if (bytes <= 0) return;
    printf("%s = ", name);
    fwrite(data, 1, (size_t)bytes, stdout);
    putchar('\n');
    SetEvent(received);
}

int main(void)
{
    received = CreateEventW(NULL, TRUE, FALSE, NULL);
    if (!received) return 1;
    rl2_config config = {0};
    config.client_id = "guide-c";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_mqtt_create(&config);
    int ok = client && rl2_mqtt_set_callbacks(client, on_connected, on_message, client)
        && rl2_mqtt_connect(client)
        && WaitForSingleObject(received, 5000) == WAIT_OBJECT_0;
    if (client) rl2_mqtt_destroy(client);
    CloseHandle(received);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-python"></a>

<details>
<summary>Python 3 · ctypes</summary>

同じフォルダーに配置 · [main.py](demos/PythonApp/main.py) + [reallink.py](demos/PythonApp/reallink.py) · `SpiralLab.RealLink2.CApi/lib/x64` / `SpiralLab.RealLink2.CApi/lib/Win32`

```python
import json
import queue
from reallink import Client

topic = "equipment/demo/python/speed"
inbox = queue.Queue(maxsize=1)

def on_message(name, payload):
    if name == topic and not inbox.full():
        inbox.put_nowait(payload)

client = Client("guide-python", 1883, on_message)
try:
    client.connect()
    client.subscribe("equipment/demo/+/speed")
    client.publish(topic, json.dumps(12.5))
    print(json.loads(inbox.get(timeout=5)))
finally:
    client.close()
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

同じフォルダーに配置 · [DelphiApp.dpr](demos/DelphiApp/DelphiApp.dpr) + [RealLink2.pas](demos/DelphiApp/RealLink2.pas) + DLL. 接続コールバック後に購読し、受信処理中にデータをコピーします。

`rl2_mqtt_destroy` が戻るまでコールバックを保持します。

デモは 5 秒待ち、失敗時は 0 以外を返します。

```pascal
program SpeedDemo;
{$APPTYPE CONSOLE}
uses Winapi.Windows, System.SysUtils, RealLink2;

var
  Client: Pointer;
  Config: TRealLinkModuleConfig;
  Received: THandle;
  Topic, Speed: UTF8String;
  Sample: array[0..63] of AnsiChar;

procedure OnConnected(Context: Pointer); cdecl;
begin
  if rl2_mqtt_subscribe(Context, PAnsiChar(Topic), 1, 0) <> 0 then
    rl2_mqtt_publish(Context, PAnsiChar(Topic), PAnsiChar(Speed), Length(Speed), 1, 0);
end;

procedure OnMessage(Name: PAnsiChar; Data: Pointer; Bytes: Integer;
  Context: Pointer); cdecl;
begin
  if (Bytes <= 0) or (Bytes >= SizeOf(Sample)) then Exit;
  if WaitForSingleObject(Received, 0) = WAIT_OBJECT_0 then Exit;
  Move(Data^, Sample[0], Bytes);
  Sample[Bytes] := #0;
  SetEvent(Received);
end;

begin
  Topic := 'equipment/demo/delphi/speed';
  Speed := '12.5';
  Received := CreateEvent(nil, True, False, nil);
  if Received = 0 then RaiseLastOSError;
  try
    Config := Default(TRealLinkModuleConfig);
    Config.ClientId := 'guide-delphi';
    Config.IsAutoReconnect := 1;
    Client := rl2_module_create(@Config);
    if Client = nil then raise Exception.Create('Client unavailable');
    if rl2_mqtt_set_callbacks(Client, OnConnected, OnMessage, Client) = 0 then
      raise Exception.Create('Callback registration failed');
    if rl2_mqtt_connect(Client) = 0 then raise Exception.Create('Connect failed');
    if WaitForSingleObject(Received, 5000) <> WAIT_OBJECT_0 then
      raise Exception.Create('Receive timed out');
    Writeln(string(UTF8String(PAnsiChar(@Sample[0]))));
  finally
    if Client <> nil then rl2_mqtt_destroy(Client);
    CloseHandle(Received);
  end;
end.
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

ゲートウェイが配信するページで実行します。

404 は未受信を示します。

切断は同じゲートウェイを共有する全タブに影響します。 [ASP.NET Core](demos/CSharpWebApp/Program.cs) · [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

```javascript
async function send(method, path, body) {
    const response = await fetch("/api/" + path, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error(await response.text());
}

async function readSpeed(topic) {
    const url = "/api/value?topic=" + encodeURIComponent(topic);
    for (let i = 0; i < 50; i++) {
        const response = await fetch(url, { cache: "no-store" });
        if (response.ok) return (await response.json()).text;
        if (response.status !== 404) throw new Error(await response.text());
        await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error("Receive timed out");
}

const topic = "equipment/demo/web/speed";
await send("POST", "connect");
try {
    await send("POST", "watch", { filters: [topic] });
    await send("POST", "publish", { topic, payload: 12.5 });
    console.log(await readSpeed(topic));
    await send("DELETE", "watch?filter=" + encodeURIComponent(topic));
} finally {
    await send("POST", "disconnect");
}
```

</details>
