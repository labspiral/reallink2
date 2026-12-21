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

まず [CApp](demos/default/CApp/main.c) または [CppApp](demos/default/CppApp/CppApp.cpp) をご覧ください。開始、停止、リセットの関数はランチャーガイドで比較できます。 [モジュールのライフサイクル](LAUNCHER.jaJP.md#native-modules)

登録したモジュールは一つの一覧で管理します。先頭列をドラッグして起動順を変更できます。

一覧の先頭列をドラッグしてモジュールの順序を決めます。有効な項目を上から順に起動し、逆順に停止します。複数選択でも同じ順序です。リセットとデバッグには `ModuleHost` が必要です。

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## 仮想装置を動かす

`hmi/Program.cs` で購読先を確認し、`hmi/OperatorWindow.xaml.cs` で `control/cmd` の発行を追います。`Controller.cs` が要求を確認して作業を指示し、`Device.cs` が同じ ID で結果を返します。HMI は `state` を読んで画面を更新します。

実機は不要です。HMI が要求を送り、制御モジュールが各装置の応答を確認して次の工程を決めます。まず EFEM の **5 wafers** を試してください。

各装置のサンプルには必要なソースコードがすべて含まれています。EFEM だけをコピーする場合は、同じルートに `demos/example_efem/` と `SpiralLab.RealLink2.CApi/` を配置してください。C++ プロジェクトは後者のヘッダーとライブラリを使います。

1. 下表からソリューションを一つ選び、Visual Studio で .NET 9 と MSVC v143 C++ ツールを使って **Debug / x64** をビルドします。装置ごとに専用のプロジェクトができます。
2. ブローカーを起動します。ランチャーのプロジェクト一覧のフォルダーに `bin/Debug/projects` を指定し、表のプロジェクトで **Detect modules** を押します。各フォルダーから実行ファイルを一つずつ登録します。
3. 軸は **C# と C++ のどちらか一方** を選びます。`efem/modules/efem_motion/` の `net9.0/motion.exe` と `x64/motion.exe` は同じ ID とトピックを使います。他は .NET 9 を選び、装置、制御、HMI の順で登録して **Equipment Start** を押します。
4. HMI で **Connect → Home** を押します。原点復帰後に **Referenced** と表示されたらレシピを選び **Start** を押します。**Stop** で一時停止、**Resume** で再開します。**Warning** で警告を表示し、**Fault** で工程を停止します。異常時やロット完了後は **Reset → Home** で準備します。

| プロジェクトとソリューション | 軸 | 確認する動作 |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | 二つのロードポートの間でウェーハを搬送し、ノッチを合わせます。 |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | 位置合わせ、仮想印字、シリアル照合を行います。4 番は低コントラストです。 |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | 投入から排出までの 5 工程を通し、幅が広すぎる 3 個を振り分けます。 |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | 模擬ホストとローカルゲートウェイが HSMS で通信します。SVID 101 と CEID 1001 を確認します。 |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | ウェーハ3枚が検査室に入り、元のスロットに戻る動きを確認します。 [GEM300](GATEWAY_GEM300.jaJP.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | 左右のカメラ画像でパネル 3 の暗線とパネル 6 の輝点を確認します。 |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | Modbus TCP ゲートウェイが仮想 PLC の HR0～HR2 を読みます。4 番は圧力不足です。 |

<a id="gem-start"></a>

GEM の例では **Home → Remote → Host start** を選び、HMI に **Online Remote** と表示されることを確認します。ゲートウェイが `S2F41 START` に `S2F42 / HCACK 0` を返すと、模擬ホストが `equipment/gem_equipment/01/gem/remote/start` に `{"Id":"d01","Name":"START","HCACK":0}` を Retain なしで送ります。制御モジュールは待機中の要求 ID と運転条件を確認してから動作を開始します。ホストの再接続後は **Online Local** に戻ります。

GEM 画面では通信、制御権、処理の状態を個別に表示します。サンプルホストは `S1F3 → S1F4` で SVID 105、106、107 を読みます。リモート運転中は `Communicating / Online Remote / Executing` と表示されます。

通信内容は各プロジェクトの `topics.csv` にあります。EFEM では `equipment/efem/01/#` を購読します。毎回新しい Id を使い、Retain はオフにします。指令が 350 ms 途切れると軸は停止します。実機の安全回路としては使用できません。

GEM と PLC はローカル TCP ポート 15501 と 15502 を使用します。通常のビルドはサブフォルダーごとコピーします。Windows x64 で実行ファイルと編集用 JSON、CSV だけを配布するには、次の手順で発行します。.NET 9 ランタイムが必要です。

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## ウェーハを1枚検査する

カメラやモーターがなくても、仮想の 300 mm ウェーハを検査できます。**モーション**がステージの移動と合否を決め、**ビジョン**が各ダイを分類します。**HMI** は操作を要求し、モーションが確定した結果を表示します。

1. [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln) をビルドして Broker を起動します。独立した `wafer_inspection` プロジェクトが作成されます。
2. Launcher のプロジェクト一覧のフォルダーを `bin/Debug/projects` に設定します。`wafer_inspection` を選び、**Detect modules** で各フォルダーから実行ファイルを1つずつ選びます。以下は .NET 9 の例です。
3. `vision` → `motion` → `hmi` の順に登録して **Equipment Start** を押します。HMI で **Connect** を押し、**CAM 01 / Online** が表示されたら **Start** を押します。

**Debug / x64** でビルドします。ランチャーで `motion` は [C#](demos/example_wafer_inspection/motion/Program.cs) か [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp) の一方だけを登録します。ID、コマンド、ウェーハマップ、ビン別の集計は共通です。`vision` と `hmi` はそのまま使えます。

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop** でマップを保持し、**Resume** で未検査のダイから再開します。停止後に **Reset** を押すと原点に戻り、マップと集計がクリアされます。手動では **Chuck vacuum**、**Clamp** の順にオンにし、逆順で解除します。

**Low light** をオンにすると黄灯が点灯し、警告 W201 が出ても検査を続けます。検査中に **Simulate camera fault** を押すと応答を1回省きます。1.5 秒後に赤灯と E201 を確認し、**Reset** で復帰します。

マップ上の数字は分類番号 Bin です。全 221 個の内訳は 1 良品 199 個、2 傷 10 個、3 異物 7 個、4 欠け 5 個です。ダイにマウスを合わせると行と列が分かります。

Broker で `equipment/wafer_inspection/01/#` を購読します。`control/cmd` に `{"Id":"run01","Name":"Start"}` を送り、`control/ack` で受付結果を確認します。毎回新しい ID を使い、Retain をオフにします。モーションは `vision/trigger` と `vision/result` の撮影 ID を照合して `state` を更新し、最後に `inspection/result` でマップと `BinCounts` を送ります。

カメラがタイムアウトしたら、`vision/trigger` の撮影 ID と一致する `vision/result` を探します。ランチャーで `motion` と `vision` のログの時刻を照合します。 [条件キャプチャとオフライン再生](BROKER.jaJP.md#trace) · [複数モジュールのログを強調表示](LAUNCHER.jaJP.md#log-filter)

初回ビルド時に Launcher のトピック編集用に [topics.csv](demos/example_wafer_inspection/topics.csv) がコピーされます。通信形式は [Inspection.cs](demos/example_wafer_inspection/Inspection.cs)、制御条件は [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs)、模擬カメラは [InspectAsync](demos/example_wafer_inspection/vision/Program.cs) で変更します。

<a id="motion-demo"></a>

## X 軸の移動をシミュレートする

デスクトップでは Connect → Subscribe → Request で serviceApp/request に CSharpServiceApp の状態を問い合わせます。移動は Publish で指示し、motion/x/result の ID を照合します。MFCApp.cpp は C API を直接呼びます。

1. ブローカーを起動し、**CSharpServiceApp** を実行します。実機は使いません。毎回 0 から移動します。

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. **WinFormsApp**、**VbApp**、**WpfApp**、**MFCApp**、**CppBuilderApp** のいずれかを開きます。**Connect** を押し、**Subscribe** で状態、位置、結果を先に購読します。
3. 目標位置を 100 にして **Publish** を 1 回押します。Retain はオフにし、毎回新しい ID を使います。図では `m01` を使います。

```json
{"id":"m01","command":"Move","position":100}
```

ブローカーの[トランザクション](BROKER.jaJP.md#sessions)で実際のコマンド ID を探します。位置が 100 に達した後、`motion/x/result` に同じ ID の `Completed` が届けば移動完了です。タイムアウト時は、再接続の時刻とランチャーのログを照合します。

```mermaid
sequenceDiagram
    participant App as WinFormsApp
    participant Broker
    participant Service as CSharpServiceApp
    App->>Broker: motion/x/cmd · Move 100 (m01)
    Broker->>Service: Move 100 (m01)
    Service->>Broker: Moving
    Broker->>App: motion/x/state · Moving
    Service->>Broker: 25.0
    Broker->>App: motion/x/position · 25.0
    Service->>Broker: 60.0
    Broker->>App: motion/x/position · 60.0
    Service->>Broker: 100.0
    Broker->>App: motion/x/position · 100.0
    Service->>Broker: Ready
    Broker->>App: motion/x/state · Ready
    Service->>Broker: Completed (m01)
    Broker->>App: motion/x/result · Completed (m01)
```

**Auto read** は 100 ms ごとに最新値を確認します。1 回だけ読み取るには **Read** を押します。送信した ID の結果が `Completed` なら成功です。`Ready` だけではどの指令が完了したか分かりません。

```json
{"id":"m01","status":"Completed","position":100.0}
```

画面には最後の受信値が表示されるため、途中の位置が省略される場合があります。各メッセージはブローカーの通信履歴で確認できます。移動中の別の指令には `Busy`、0～1000 の範囲外の目標には `Rejected` が返ります。切断時は次の指令を送る前に軸の状態を確認してください。

**CSharpWebApp** の `http://127.0.0.1:5080` でも同じ操作ができます。**Send request** は `serviceApp/request` にサービスの状態を問い合わせ、最大 3 秒待ちます。移動中も照会できます。移動の完了は `motion/x/result` で確認します。

[API · 4 つのトピックの役割](API.jaJP.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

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
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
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
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**設定 → 一般 → 言語 → 保存** · **プロジェクト → ブローカー開始**

- **新規クライアント A → 接続** → `test/#` → **購読**
- **新規クライアント B → 接続** → `test/value` → `{"value":12.5}` → **発行**
- **A → 受信** · **トピックモニター → ペイロード**
- **サーバーを終了** → ブローカーが停止し、すべてのクライアントが切断されます。

<a id="native-json"></a>

## C と C++ で JSON を送受信する

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.jaJP.md)

1. `CApp` と `CppApp` を同じ構成でビルドし、`127.0.0.1:1883` でブローカーを起動します。テストクライアントで先に `cApp/ready` と `cppApp/ready` を購読します。
2. CppApp、CApp の順に引数なしで起動します。ランチャーでは CppApp を CApp の上に置きます。

CApp はループの前に cppApp/check に {"id":7} を送り、最大 500 ms 待ちます。CppApp は {"ready":true} を返します。応答がなくてもループは始まります。

**RealLink2 ブローカー**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

起動通知には rl2_mqtt_json_encode と rl2_mqtt_json_decode を使います。整形には rl2_mqtt_json_dump を使えます。

Sampled で `cApp/ready` などの JSON トピックは `directPublishTopics` または `direct_publish_topics` に登録し、ループ外で送ります。`writeTopics` と `write_topics` は数値専用です。

`writeTopics` と `write_topics` は数値専用です。

## [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/default/CppApp/CppApp.cpp)

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

CppApp、CSharpConsoleApp の順に起動します。

C# は起動時に `b/test` を送信します。

C++ は `cppApp/request` の内容を返し、C# は `consoleApp/request` に応答します。

```powershell
dotnet run -f net9.0 --project demos/default/CSharpConsoleApp
```

### C、C++、C# で Sampled を試す

入力に 12.5 を送り、出力が 25 になることを確認します。ループはローカルの値を読み、バックグラウンドで最新の結果を配信します。

| Sampled の例 | 数値の読み取り | 数値の発行 |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

CApp、CppApp、CSharpConsoleApp のいずれかを起動します。

`equipment/+/sequence/output` を購読し、対応する入力に Retain なしで `12.5` を1回送ります。

入力から250ms以内は `25` が繰り返し出力されます。

毎回ローカル値を処理した後に `Sleep(1)` または `Thread.Sleep(1)` で待機します。10ms は MQTT ワーカーの出力確認間隔です。中間値は省略される場合があります。

ウェーハ検査では X・Y 方向の半径を mm 単位で測ります。input に 75 を送ると output の直径は 150 です。もう一方は input2 と output2 を使います。count が 37 なら、100 枚のうち残り 63 枚が remaining に表示されます。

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

| デモ | 操作 |
| --- | --- |
| [CSharpServiceApp](#platform-service) | 起動時に `motion/x/cmd` と `serviceApp/request` を購読します。移動中は進捗を発行し、短い照会だけに `ReplyAsync` で応答します。 |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · 受信後に `TryRead` でローカルの値を読みます。画面のタイマーで表示の更新間隔を決めます。 |
| [MFCApp](#platform-mfc) | 受信コールバックで最新の状態と結果の文字列を保持します。数値の位置は SDK から読みます。発行時の最後の 0 は Retain を無効にします。 |
| [CppBuilderApp](#platform-builder) | C++Builder XE4 以降で Win32 または Win64 向けにビルドします。対応する DLL は自動でコピーされます。 |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.jaJP.md#request-example) |

<a id="speed-demo"></a>

## Python と Delphi で搬送速度を読む

ブローカーで equipment/demo/+/speed を購読します。各アプリは 12.5 mm/s を保持なしで発行し、rl2_mqtt_try_read で受信値を読みます。ポートはランチャーで変更します。

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| デモ | コンポーネント |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/default/PythonApp/reallink.py) |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas) |

```powershell
python demos/default/PythonApp/main.py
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

[EXE と .NET DLL のモジュール](LAUNCHER.jaJP.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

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

`Program.cs` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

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

[Program.vb](demos/default/VbApp/Program.vb) · [Form1.vb](demos/default/VbApp/Form1.vb) · [Form1.Designer.vb](demos/default/VbApp/Form1.Designer.vb)

[Connect → Subscribe → Publish](#motion-demo)

```vbnet
Await client.ConnectAsync()
Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result"})

Dim id As String = Guid.NewGuid().ToString("N")
Dim move = New With {.id = id, .command = "Move", .position = 100}
client.Topics.Forget("motion/x/result")
Await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce)
```

受信後に `TryRead` でローカルの値を読みます。画面のタイマーで表示の更新間隔を決めます。

```vbnet
Dim value As TopicValue = Nothing
If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[Program.cs](demos/default/WinFormsApp/Program.cs) · [Form1.cs](demos/default/WinFormsApp/Form1.cs) · [Form1.Designer.cs](demos/default/WinFormsApp/Form1.Designer.cs)

[Connect → Subscribe → Publish](#motion-demo)

```csharp
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });

string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

受信後に `TryRead` でローカルの値を読みます。画面のタイマーで表示の更新間隔を決めます。

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[Program.cs](demos/default/WpfApp/Program.cs) · [MainWindow.xaml](demos/default/WpfApp/MainWindow.xaml) · [MainWindow.xaml.cs](demos/default/WpfApp/MainWindow.xaml.cs)

[Connect → Subscribe → Publish](#platform-winforms) · 受信後に `TryRead` でローカルの値を読みます。画面のタイマーで表示の更新間隔を決めます。

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

**Auto read** は 100 ms ごとに最新値を確認します。1 回だけ読み取るには **Read** を押します。送信した ID の結果が `Completed` なら成功です。`Ready` だけではどの指令が完了したか分かりません。

</details>

<a id="platform-service"></a>

<details>
<summary>Windows サービス · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

起動時に `motion/x/cmd` と `serviceApp/request` を購読します。移動中は進捗を発行し、短い照会だけに `ReplyAsync` で応答します。

```csharp
await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
```

```csharp
await PublishAsync("motion/x/result", new { id, status = "Completed", position = target },
    Qos, cancellationToken: token);
```

[motion/x/cmd → motion/x/result](#motion-demo)

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · コンソール</summary>

C と C++ は `reallink2_c.h` で同じ UTF-8 C API を使います。

MSVC は対応するインポートライブラリをリンクし、C++Builder は `GetProcAddress` で関数を読み込みます。 起動・停止のコールバックには `rl2_module_host_run`、直接接続には `rl2_mqtt_connect` を使います。すべての処理が終わったら `rl2_mqtt_destroy` でハンドルを解放します。 [CppApp](demos/default/CppApp/CppApp.cpp)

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

[MFCApp.cpp](demos/default/MFCApp/MFCApp.cpp) · [MFCApp.vcxproj](demos/default/MFCApp/MFCApp.vcxproj)

受信コールバックで最新の状態と結果の文字列を保持します。数値の位置は SDK から読みます。発行時の最後の 0 は Retain を無効にします。

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

目標位置を 100 にして **Publish** を 1 回押します。Retain はオフにし、毎回新しい ID を使います。図では `m01` を使います。 [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

C++Builder XE4 以降で Win32 または Win64 向けにビルドします。対応する DLL は自動でコピーされます。 受信コールバックで最新の状態と結果の文字列を保持します。数値の位置は SDK から読みます。発行時の最後の 0 は Retain を無効にします。

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

目標位置を 100 にして **Publish** を 1 回押します。Retain はオフにし、毎回新しい ID を使います。図では `m01` を使います。 [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

接続コールバック後に購読し、受信処理中にデータをコピーします。

`rl2_mqtt_destroy` が戻るまでコールバックを保持します。

デモは 5 秒待ち、失敗時は 0 以外を返します。 [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c)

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

[main.py](demos/default/PythonApp/main.py) · [reallink.py](demos/default/PythonApp/reallink.py)

以下は接続後の抜粋です。サンプル全体では接続と各処理の成功を確認し、受信を最大 5 秒待ち、停止時に切断します。

```python
speed = ct.c_double()
if api.rl2_mqtt_subscribe(client, topic, 1, 0):
    if api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        deadline = time.monotonic() + 5
        while time.monotonic() < deadline:
            if api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
                print(speed.value)
                break
            time.sleep(0.01)
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

[DelphiApp.dpr](demos/default/DelphiApp/DelphiApp.dpr) · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)

以下は接続後の抜粋です。サンプル全体では接続と各処理の成功を確認し、受信を最大 5 秒待ち、停止時に切断します。

```pascal
if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
Deadline := GetTickCount64 + 5000;
while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
begin
  if GetTickCount64 >= Deadline then Exit;
  Sleep(10);
end;
Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

**CSharpWebApp** の `http://127.0.0.1:5080` でも同じ操作ができます。**Send request** は `serviceApp/request` にサービスの状態を問い合わせ、最大 3 秒待ちます。移動中も照会できます。移動の完了は `motion/x/result` で確認します。

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
