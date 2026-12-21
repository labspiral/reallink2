# RealLink2 ランチャーでモジュールを管理する

[English](LAUNCHER.md) · [한국어](LAUNCHER.koKR.md) · [简体中文](LAUNCHER.zhCN.md) · [Deutsch](LAUNCHER.deDE.md) · [Tiếng Việt](LAUNCHER.viVN.md) · [Español](LAUNCHER.esES.md)

[README](README.jaJP.md) · [ブローカー](BROKER.jaJP.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [トピックスキーマ](#topic-schema) · [ゲートウェイの設定](#gateway-settings) · [.NET / Native C API](API.jaJP.md)

RealLink2 ランチャー（`SpiralLab.RealLink2.Launcher`）は装置の各機能を担うモジュールを起動・停止し、状態やログを表示します。

[GitHub Releases](https://github.com/labspiral/reallink2/releases) から RealLink2 Broker と Launcher の Windows x64 用統合インストーラーをダウンロードします。

初期状態では Server と Launcher の両方が選択されます。

片方だけを導入する場合は不要な項目をオフにします。

先に .NET 10 Desktop Runtime と ASP.NET Core 10 Runtime (x64) を導入し、匿名の平文 TCP は隔離した試験ネットワークで使用してください。

デスクトップまたは Windows のスタートメニューから **RealLink2 Launcher** を開きます。既定の場所にインストールした場合は、次のコマンドでも起動できます。

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## まずはここから

1. RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。
2. `default` を選び、モジュールの検出で `CApp` を追加します。一覧が空ならサンプルをビルドし、プロジェクトフォルダーを確認します。
3. `CApp` の行を選び、一覧の下の開始ボタンを押します。実行状態と MQTT 接続の両方を確認します。
4. RealLink2 ブローカー で `equipment/c/sequence/cycleHz` を探します。1 秒間の繰り返し回数です。選んだモジュールを停止すると更新も止まります。

> 装置の起動では有効な全モジュールが対象です。一部だけ起動するには一覧で選択して起動します。

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="RealLink2 ランチャーのアイコン"></a>

[![5 個のモジュールが稼働し MQTT に接続した画面](https://github.com/user-attachments/assets/31f0d908-03d9-46ea-a8da-ae0d949885ba)](https://github.com/user-attachments/assets/31f0d908-03d9-46ea-a8da-ae0d949885ba)

<details>
<summary>リセットと停止後のライトテーマ画面</summary>

モジュールの状態と MQTT 接続は別々に表示されます。

**リセット**した QualityService は同じ PID で準備状態に戻ります。

**停止**した Vision-B はプロセスが終了し、PID が空欄になります。

[![リセットと停止後のライトテーマ画面](https://github.com/user-attachments/assets/9861bf42-c66e-4a0e-a042-7924f6c6164b)](https://github.com/user-attachments/assets/9861bf42-c66e-4a0e-a042-7924f6c6164b)

</details>

## 装置プロジェクトの実行

1. RealLink2 ブローカーを起動し、Launcher でプロジェクトを選ぶか**新規**で作成します。
   - 次回は前回のプロジェクトが選択され、モジュールは手動で起動します。
   - 両アプリで異なるプロジェクト名を使えます。
2. **ゲートウェイ**で種類を選び、MQTT と機器の接続先を保存します。
   - **マッピング**でサンプル行を確認してから起動してください。
   - 各ゲートウェイは個別の MQTT 接続と同名の JSON、CSV を使います。
   - 変更したモジュールのみ再起動します。
   - 機器の通信状態は値の品質とタイムスタンプも確認してください。
3. **モジュール追加**で一意の ID と、選択したプロジェクトのルートを基準にした相対パス（例 `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe`）を指定します。
   - プロジェクト内の EXE / .NET DLL はフォルダー名が ID と異なっても元の場所で実行されます。
   - 外部 EXE / .NET DLL の場合は発行フォルダー全体が `modules/<ID>/` にコピーされるため、信頼できる専用フォルダーを選びます。
   - 一覧から削除してもファイルは残ります。
   - 交換前にモジュールを停止してください。
4. 行の先頭列をドラッグするか、上下の矢印で順番を変えます。装置を起動すると、有効なモジュールが一覧の上から順に起動します。

   ↑ と ↓ で 1 行ずつ、Page Up と Page Down で 1 画面ずつ移動します。 Ctrl または Shift で複数の行を選びます。下部のボタンは選択した行だけに適用されます。起動は一覧の上から、停止とリセットは下から順に行います。リセットとデバッグには `ModuleHost` が必要です。 空のプロジェクトに切り替えると、モジュールを検索するか確認します。キャンセルすると一覧は空のままです。切り替え直後に Shift キーを押しながら最終行をクリックすると先頭行から選択できます。

モジュールの有効化、追加、検索、並べ替え、削除、更新やゲートウェイ設定の変更は、ランチャーから起動した全プロセスを停止してから行います。稼働中も一覧の検索、状態確認、停止は可能です。

**停止**の横の矢印から**再起動**を選びます。停止と再起動ではプロジェクト、件数、モジュール ID を確認します。キャンセルすると状態を維持します。


   Windows ユーザーセッションごとにランチャーを 1 つだけ起動します。重複起動時は通知後に新しい方だけ終了します。既存の画面はトレイから開けます。既定の共有メモリ名は `reallink2` です。

   装置ボタンは処理の進行に合わせて変化します。黄緑色は有効な全モジュールが稼働中、オレンジ色は一部稼働または異常、灰色は停止を示します。複数行を選び、下部の削除ボタンか `Delete` キーで ID を確認します。対象のうちランチャーが起動したプロセスは先に停止してください。ファイルを残して登録だけを削除します。

5. プロジェクトの切り替え前に Launcher が起動したプロセスを停止します。
   - ウィンドウを閉じるとトレイに格納されます。
   - トレイの**終了**を確認すると、管理対象プロセスが逆順に終了します。
   - 外部で起動したアプリはそのまま残ります。

起動したモジュールを停止し、**設定 → 一般 → プロジェクトの親フォルダー** で `RealLink1` などを含むフォルダーを選択します。

パスはインストール先の `projects/launcher.json` に保存されます。

ファイルは移動しません。

**モジュール検出 → すべて選択 / すべて解除** で登録対象を選びます。

```text
projects/
  launcher.json
  RealLink1/
    modules.json
    mqtt.json
    logging.json
    logs/
    topics.csv
    gateways/
      PLC01/melsec.json     PLC01/melsec.csv
      Modbus/modbus.json    Modbus/modbus.csv
      OpcUa/opcua.json      OpcUa/opcua.csv
      OpcUaServer/opcuaserver.json    OpcUaServer/opcuaserver.csv
      SecsGem/secsgem.json  SecsGem/secsgem.csv
    modules/
      WinFormsApp/net9.0-windows/WinFormsApp.exe
      CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
      Sensor/EquipmentModule.dll
      Modbus/GatewayApp.exe
```

プロジェクトへの書き込みは信頼できる担当者に限定します。RealLink2 ブローカー は SQLite とログを `db/<プロジェクト>/` に保存します。

## 障害が起きた順序を調べる

1. **アラーム**で現在のエラーと警告を確認します。例えば Vision の接続が切れると警告が出ます。初回の手動接続を待っている間は警告が出ません。
2. **確認**は確認時刻を記録します。モジュールの状態は変わりません。復旧すると一覧から消え、再発すると回数が増えて未確認に戻ります。
3. **タイムライン**で各モジュールの状態バーと変化点を比較します。ホイールで拡大し、左右にドラッグして移動します。**ライブ**で直近の 1 分に戻ります。点を選択し、**ログ**でメモリ内の該当モジュールの最も近い時刻のログ、**モジュール**で該当行を開きます。 状態バーの下の数字は短時間に発生したイベント数です。クリックすると表示が一時停止し、繰り返し押すと時刻順に確認できます。ライブ表示で追跡を再開します。

カメラの警告が出たら、[ブローカーの接続履歴](BROKER.jaJP.md#sessions)で同じモジュールが再接続した時刻を調べます。接続が続いていた場合は撮影要求と結果の `CaptureId` を照合します。

両タブは別ウィンドウでも開けます。タイムラインはプロジェクトを開いてから観測した最新 5,000 件を保持します。記録を残すにはプロジェクトの切り替えや終了の前に診断 ZIP を保存します。

## モジュールの更新と復元

更新前にランチャーから起動したモジュールをすべて停止します。

1. 例として `modules/Vision/Vision.exe` を停止し、その行だけを選択します。一覧下の**モジュール更新**アイコンを押します。専用フォルダーが必要です。内蔵ゲートウェイは対象外です。
2. 信頼できる ZIP を選択します。直下に `Vision.exe` と必要なファイルを置きます。.NET アプリホストには ZIP を使います。単独の EXE やモジュール DLL は同名ファイルでも置換できます。
3. **プレビュー**でバージョンとプラットフォームを確認します。承認すると元のフォルダーがプロジェクトの `backups/Vision/` に保存されます。ZIP はフォルダー内の設定も置換します。モジュールは停止したままです。
4. 戻すときは**バックアップ復元**から選んでプレビュー後に承認します。復元前のフォルダーも保存されます。

## 接続と監視

タイトルバーに選択したプロジェクトのフルパスを表示します。ブローカーの下部には TCP と共有メモリ名を表示します。QoS は数値と配信方式を併記します。

横にスクロールしても順序、モジュール ID、実行状態、MQTT 接続状態は左側に残ります。

接続設定の右側に警告数、エラー数、稼働時間、リソース使用量が並びます。

ビルド情報とファイルパスはさらに右にあります。

サーバーとランチャーでは左上でプロジェクトを選択・新規作成し、右上の歯車で設定を開きます。

テーマは設定画面または下部のバージョンと稼働状態の間にあるスイッチで切り替えます。

各アプリが個別に記憶します。

モジュールを一つ選ぶと、直近の警告とエラーが各一件表示されます。CPU、メモリ、ネットワークのグラフにポインターを合わせると、現地時刻と測定値が表示されます。欠測区間は空白です。履歴全体はログタブで確認できます。

バージョンにマウスを合わせると、CPU のモデル、物理コア数、論理プロセッサ数、基準周波数、メモリとプロジェクトドライブの総容量と空き容量を確認できます。

トレイアイコンを左クリックするとウィンドウが開きます。右クリックで状態確認、設定、プロジェクトフォルダー、終了確認を選べます。

**モジュール検出** では、選択したプロジェクトの `modules/` フォルダー内の未登録 EXE と .NET モジュール DLL を表示します。

パスを確認し、信頼できるものを選び固有の ID を指定します。

保存後に手動で開始します。

[作成手順](DEMOS.jaJP.md#module-template)

検索中でも選択できます。

全選択・全解除は後から見つかる項目にも適用されます。

キャンセルすると登録せず終了します。

ランチャーは使用できるコマンドを自動判定します。`modules/` 直下のフォルダーごとに 1 行表示されます。例えば `Camera/` に `Debug/Camera.exe` と `Release/Sensor.dll` がある場合は、その行でパスを 1 つ選びます。**すべて選択**でも登録されるのは各フォルダーにつき 1 ファイルです。両方を実行するには、`modules/` 直下の別々のフォルダーに配置してください。

ランチャーは起動・再起動の前にブローカーを確認します。接続できない場合は操作全体を保留し、実行中のモジュールを維持します。表示されたアドレスでブローカーを起動し、もう一度 **開始** または **装置開始** を押してください。手動で接続する画面は個別に開けます。

プログラム設定を使うコンソールデモでは、実行ファイルの隣にある `mqtt.default.json` で確認先をランチャーに知らせます。コードで接続先を変えたら、このファイルも更新します。接続先を宣言しない独自プログラムは自分で接続を処理します。

モジュールを 1 つ選び、下部の**モジュールのフォルダーを開く**を押すと、実行ファイルのあるフォルダーがエクスプローラーで開きます。

単独で起動した場合は実行中のファイルの場所が開きます。

実行中は黄緑、MQTT 接続中は緑、切断中とブローカーに接続できない場合は赤、正常終了は灰色です。

稼働時間にはリセット後の待機も含み、終了時に固定します。

詳細で開始と終了の日時を確認できます。

装置の起動と停止は確認後に実行します。起動を待つ間も経過時間を確認し、行を選択してログを読めます。

<a id="module-order"></a>

### モジュールの順序 · 診断 ZIP

`Motion` を `Vision` の上に移動し、両方を有効にします。起動時は Motion が先で、停止時は Vision が先です。再起動では選択したモジュールを下から順に停止し、上から順に起動します。順序はプロジェクトの `modules.json` に保存されます。装置の運転準備はコマンドを実行するモジュールで確認してください。

**診断 ZIP の出力**で保存先を選びます。`report.json` で状態と終了コードを確認し、`events.jsonl` で同じ時刻のログ本文、例外、スタックを探します。`logs/<ID>/` には保存中のログとミニダンプが入ります。クラッシュ時のシンボルはダンプと同名の `*.symbols.zip` を展開してください。

`symbols/` は出力時のビルドと一致した PDB です。`manifest.json` でハッシュと不足理由を確認します。ダンプが無効な場合やシンボルのないビルドでは一部が欠けます。共有前にログとメモリに機密情報がないか確認してください。

<a id="health"></a>

### 制御ループの進行を確認する

**周期監視**はプロセスや MQTT と独立しています。制御が 1 周期完了するごとに、ホストに渡したモジュールで 1 回呼びます。初回から監視し、未報告は「—」です。

<a href="https://github.com/user-attachments/assets/f17a197d-6b67-4c13-8182-c510a70aaadc"><img src="https://github.com/user-attachments/assets/f17a197d-6b67-4c13-8182-c510a70aaadc" width="830" alt="制御ループの状態 · Vision"></a>

図の Vision の目標周期は 50 ms です。下の 5 ms は実際の目標周期に置き換えます。`ReportCycle` は進行を報告するだけで周期を設定しません。

選択すると最終完了時刻、目標周期、報告間隔の平均と最大、Hz、メッセージを表示します。平均が目標の 2 倍を超えるか、報告が 3 周期以上かつ 1 秒以上途絶えると遅延、10 周期以上かつ 3 秒以上でタイムアウトです。更新時に確認し、装置を自動で再起動しません。

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### 障害が発生したモジュールの復旧

ランチャーから起動したプロセスの異常終了やワーカーの障害時は、その行を一度だけ選択します。

検索で非表示の場合のみ検索を解除します。

下部で終了コードと取得できた例外名、スタックを確認し、コピーできます。

共有前に機密情報をご確認ください。

正常終了や手動の強制終了で選択は変わりません。

標準エラーは先頭と末尾を合わせて最大 4,096 文字まで保持します。

例外を出力せずに終了すると、終了コードだけが表示される場合があります。

[![異常終了の詳細](https://github.com/user-attachments/assets/c2ad89e2-1e49-4643-b92b-2f85e62452d7)](https://github.com/user-attachments/assets/c2ad89e2-1e49-4643-b92b-2f85e62452d7)

まず診断情報をコピーしてください。

ワーカーで障害が発生し PID が残っている場合は、原因を解消してから **リセット → 開始** を選びます。

プロセスが終了した場合は **開始** を選びます。

自動再接続はクライアントの実行中のみ動作します。

### ブローカー接続と設定の優先順位

**設定 → ネットワーク → ランチャー共通の MQTT 設定** で TCP/IP、共有メモリ、プログラム設定のいずれかを選択します。

`projects/launcher.json` に IP アドレス、ポート、共有メモリ名を保存し、選択した方式で接続します。

同じ PC で共有メモリを使う場合は RealLink2 ブローカー と同じ名前にします。

既定値は `reallink2` です。

**接続設定**の**アプリ**はプログラムまたはゲートウェイの JSON の設定です。

**全体**、**プロジェクト**、**モジュール**はランチャーが上書きする設定元です。

実行中は現在の設定元、停止中は次回起動時の設定元を表示します。

`*` の付いたバッジにカーソルを合わせると両方を比較できます。

新規プロジェクトは共通設定を継承します。

既存のプロジェクトでは上部の **Broker → ランチャーの既定値** を選択します。

モジュールまたはゲートウェイの個別設定、プロジェクトの `mqtt.json`、共通設定の順に優先します。

プログラム設定を選ぶとコードまたはゲートウェイ JSON の値を使います。

変更は対象モジュールの再起動後に反映されます。

Ctrl または Shift で複数のモジュールを選び、下部の歯車から MQTT を一括設定します。

設定が異なる場合は共通の接続方式を選んでください。

詳細には設定元、現在の接続、再起動後の設定が表示されます。

自動再接続スイッチを中央にするとプログラムの設定が使われます。

下部に選択したモジュールまたはプロジェクトのブローカー状態を表示します。

マウスを合わせると接続先を確認できます。

ローカル TCP の待受と共有メモリは接続せずに確認します。

遠隔 TCP はクリックして確認します。

MQTT 接続はモジュールが報告します。

プログラム設定時のローカル 1883 は参考値です。

新規作成では空のプロジェクトを作成するか、モジュール、MQTT 設定、ゲートウェイの JSON と CSV を含むフォルダーをコピーします。

実行前にクライアント ID と機器のアドレスを確認してください。

行をドラッグして起動順を変更できます。

停止順は逆です。

上部の歯車で言語、テーマ、更新間隔を設定します。

モジュール ID、説明、パスで検索できます。

行を選ぶと直近 60 秒の CPU、メモリと MQTT 送受信量が表示されます。

TCP と SHM は別集計で、機器側の通信は含みません。

確認後にランチャーが起動したプロセスのみ強制終了できます。

警告やエラーの行を選ぶと、下のパネルに改行を保ったまま表示されます。長い行は自動的に折り返されます。スクロールするか、境界線を上にドラッグしてください。**コピー**で受信したメッセージ全体をコピーできます。

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### トピックスキーマ

プロジェクトを選び、**トピックスキーマ**を開きます。

`modules.json` と同じ場所に `topics.csv` が作成されます。

`default` の初回作成時には軸制御、デジタル I/O、センサー、アクチュエーター、画像検査、レーザー加工、装置状態、エラー、警告、レシピ、HMI 操作の例が 58 件入ります。

ほかの新規プロジェクトは空です。

コピー先は独立し、既存のファイルは保持されます。

CSV の読み込みと書き出しは現在のプロジェクトフォルダーから始まります。

1. `Ctrl+F` でトピック、モジュール、説明、アドレスを検索します。
   - 行を追加または複製し、大文字と小文字を区別して発行トピックを入力します。
   - 購読先は `;` で区切ります。
2. 用途と `PayloadSpec` の項目、型、範囲を記入します。
   - 例の形式は `JSON`、`Text`、`Number`、`Integer`、`Boolean`、`Hex` です。
   - 真偽値には `true` または `false`、16 進数には `0A FF` のようなバイト列を使います。
   - 単位、QoS、Retain も設定します。
3. `Ctrl+S` で保存します。
   - 全件を UTF-8 CSV に出力できます。
   - **CSV を追加**で新しい行を編集中の一覧に追加します。
   - ヘッダーを保持し、名前の重複を避けてください。
   - 外部で変更された場合は別名で出力してから開き直します。
4. `default` で `D100` を検索します。
   - MELSEC が `equipment/eq01/state/temperature` を発行し、SECS/GEM が SVID 101 として使用します。
   - **開く・追加**でトピックを再利用できます。
   - **マッピング**でも保存済みの名前を選べます。
   - 名前の変更は機器の割り当てに反映されません。

保存時に非表示行を含めて重複と例の構文を検査します。

`PayloadSpec` は開発者間の取り決めです。

保存してもメッセージは送信されず、ブローカーによる強制検証も行われません。

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

`topics.csv` とゲートウェイ CSV では行頭に `;` または `#` を付けるとその行を読み飛ばします。

先頭の空白は無視され、引用符内や値の途中の記号は保持されます。

上書き保存でもコメント行は残ります。

**開始 ▾ → Visual Studio**

モジュールを一つ選択します。

**デバッグ開始** は新しいプロセスを起動し、最新の `ModuleHost` で初期化直前に停止します。

**実行中のモジュールに Visual Studio をアタッチ** では再起動しません。

対応する PDB を用意し、コードにブレークポイントを設定して F5 で続行します。

異常終了時は選択行とログで PID、終了コード、実行ファイル、エラー出力を確認します。

下部には全モジュールの CPU、メモリ、TCP 転送量の合計が表示されます。

TCP にカーソルを合わせると共有メモリ転送量も確認できます。

<a id="module-logs"></a>

### ログ

最後のタブはログです。モジュール状態と同じ配色で、情報は緑、警告はオレンジ、エラーと重大なエラーは赤です。

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

ログタブの **別ウィンドウで開く**（↗）でモジュール一覧とログを並べて表示できます。

**タブに戻す** またはウィンドウの × で、フィルターを保ったまま元のタブに戻ります。

ログをインスタンス ID で絞り込みます。

ゲートウェイは開始と停止（2002、2003）、機器接続（2004）、品質異常（2005）と復旧（2006）を記録します。

同じ異常が続く間はマッピングごとに一度だけ警告します。

一覧と詳細は現地時刻、ファイルは UTC で記録します。 **設定 → ログ** でプロジェクトの最小レベル、モジュールごとの上書き、画面表示とファイル保存を設定します。

`logging.json` の既定値は Information、10,000 行、ファイルごとに 100 MB、90 日です。

ランチャーでプロジェクトを開いている間は MQTT が停止しても登録済みのローカルモジュールから名前付きパイプで受信し、`logs/<モジュール>/*.jsonl` に記録します。

キューが満杯になると一部の記録が失われます。

新しいログは下に追加されます。初期設定では **自動スクロール** が有効です。オフにすると受信中も読んでいる位置を保てます。**一時停止** は一覧の更新を止め、解除するとその間に受信したログを表示します。

<a id="log-filter"></a>

**ログ → すべてのモジュール** で Vision と Motion を選びます。**選択項目のみ表示** ではこの 2 つのログだけを表示します。**全体で強調表示** ではほかのモジュールも表示し、選択した行を角丸の枠で囲みます。選択をすべて解除すると全件を強調なしで表示します。どちらのモードでもレベルと検索語で絞り込めます。

<a href="https://github.com/user-attachments/assets/d6ee3f16-66ff-44e3-aa22-dd844603915d"><img src="https://github.com/user-attachments/assets/d6ee3f16-66ff-44e3-aa22-dd844603915d" width="830" alt="複数モジュールのログを強調表示 · Vision + Motion"></a>

行をダブルクリックするとモジュールに移動します。表示したログは CSV または JSON に出力できます。

履歴を消去してもファイルは残ります。

#### モジュールの例外を調べる

カメラ A の 42 フレーム目でタイムアウトした例です。.NET では `Microsoft.Extensions.Logging` をインポートし、例外と値を一緒に渡します。

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "フレーム {Frame} でタイムアウト、カメラ {CameraId}", 42, "A");
}
```

ログで `CameraId` または `Frame` を検索します。詳細と JSON には例外の型 `ExceptionType`、呼び出し履歴 `StackTrace`、書式 `MessageTemplate`、値 `Properties` が表示されます。

**設定 → ログ → 異常終了時にミニダンプを保存** (`EnableDumps`) · プロジェクトごとに既定で有効です。正常終了、手動の強制終了、処理後に実行を続ける例外では保存しません。

1. 異常終了したら `AbnormalExit` を検索し、PID、終了コード、`DumpPath` または `DumpError` を確認します。
2. モジュールを一つ選びます。 **開始 ▾ → Visual Studio でミニダンプを開く…**
3. 現地時刻、PID、サイズからファイルを選びます。新しい順に並びます。**Visual Studio** を押すとモジュールを再起動せずにダンプが開きます。ソースの位置を調べるには同じビルドの実行ファイルと PDB を用意します。

> `logs/<ID>/crash-*.dmp` · ランチャーから起動し、終了前に SDK が通知できる場合に保存します。SDK 初期化前の異常や強制終了では終了コードしか残らない場合があります。保持期間はログと同じです。機密情報が含まれる場合があるためフォルダーへのアクセスを制限してください。

<a id="gateway-settings"></a>

### ゲートウェイの設定

[GEM300](GATEWAY_GEM300.jaJP.md) · ゲートウェイで GEM300 を追加し、パッシブ HSMS の接続先、レシピ一覧、応答期限を設定します。実行中のモジュールを選び、HSMS → ジョブを開きます。

**ゲートウェイ → マッピング**

**ゲートウェイ → ゲートウェイを追加** で種類と一意のモジュール ID を指定し、**組み込み** または **カスタム EXE** を選びます。

対応する発行済み EXE を指定すると、ランチャーが第 1 引数にインスタンスのフォルダーを渡します。

両タブの設定とトピックを確認して保存します。

各インスタンスは `projects/RealLink1/gateways/<ID>/` を使います。

ルートの JSON と CSV はテンプレートです。

MQTT クライアント ID、発行トピック、待受ポートを分けてください。

変更したモジュールだけを再起動し、PID、MQTT 接続、ログとデータ品質を個別に確認します。

SECS/GEM の HSMS タイマー、Linktest、通信記録を設定できます。

実行中のモジュールを選び **HSMS** で変数、レポート、アラームと通信を確認します。

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.jaJP.md) · [Modbus TCP](GATEWAY_MODBUS.jaJP.md) · [OPC UA Client](GATEWAY_OPCUA.jaJP.md) · [OPC UA Server](GATEWAY_OPCUASERVER.jaJP.md) · [SECS/GEM](GATEWAY_SECSGEM.jaJP.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.jaJP.md) · [Siemens S7](GATEWAY_S7.jaJP.md) · [Omron FINS/TCP](GATEWAY_FINS.jaJP.md)

<a id="native-modules"></a>

### モジュールのライフサイクル

登録したモジュールは一つの一覧で管理します。先頭列をドラッグして起動順を変更できます。

ウィンドウのない .NET アプリでは `client.ShutdownRequested` を Web ホストに渡します。デスクトップアプリには Launcher がウィンドウを閉じるよう要求します。

接続前でもモジュール ID は表示されます。接続状態は MQTT 列で確認します。

同時接続ごとに固有の ID を使います。

WPF、WinForms、Web、MFC のデモは Launcher から起動すると登録 ID を使います。

| 必要な機能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信とログ | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 起動・停止・リセット処理 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 上記の処理と最新数値のローカル保存 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

一つのクライアントで MQTT 通信とモジュールの命令を処理します。

C と C++ は `reallink2_c.h` で同じ UTF-8 C API を使います。

MSVC は対応するインポートライブラリをリンクし、C++Builder は `GetProcAddress` で関数を読み込みます。 起動・停止のコールバックには `rl2_module_host_run`、直接接続には `rl2_mqtt_connect` を使います。すべての処理が終わったら `rl2_mqtt_destroy` でハンドルを解放します。

`Warning` でも処理は続きます。

モジュールを選択すると警告を確認してコピーできます。

.NET では `WarningMessage` を設定し、解消時に `null` を代入します。

`Error` では復旧が必要です。

`ErrorMessage` と例外の詳細を確認してからリセットし、再起動してください。

C++ と C は次のコールバックで UTF-8 のメッセージを返します。

| [.NET](demos/default/CSharpConsoleApp/Program.cs) | [C](demos/default/CApp/main.c) / [C++](demos/default/CppApp/CppApp.cpp) |
| --- | --- |
| `RealLinkModuleConfig` | `rl2_config` |
| `RealLinkClient` | [`rl2_module`](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| `RealLinkFactory.Create` | `rl2_module_create` / `rl2_module_sampled_create` |
| `ConnectAsync` | `rl2_mqtt_connect` |
| `SubscribeAsync` | `rl2_mqtt_subscribe` |
| `PublishAsync` | `rl2_mqtt_publish` |
| `ModuleHost.LauncherModuleId` | `rl2_module_get_launcher_id` |
| `WarningMessage` | `warning_message` |
| `ErrorMessage` | `error_message` |
| `ModuleHost.RunAsync` | `rl2_module_host_run` |
| `OnInitializeAsync` | `on_initialize` |
| `OnStartingAsync` | `on_starting` |
| `OnStoppingAsync` | `on_stopping` |
| `OnResetAsync` | `on_reset` |
| `IsConnected` | `is_connected` |
| `Dispose` | `on_release` |

初回の開始前に初期化します。

リセット時は停止して状態を消去し、再初期化して次の開始まで `Ready` で待機します。

ネイティブのコールバックは同期実行されます。

ホストは UI スレッド以外で実行し、戻るまでモジュールを保持してください。

<a id="module-library"></a>

## EXE と .NET DLL のモジュール

EXE は `Main` で `ModuleHost.RunAsync` を呼び出します。.NET DLL に `Main` は不要です。ランチャーは DLL のインスタンスごとに `ModuleHost.exe` を起動します。

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

.NET 10 クラスライブラリを AnyCPU または x64 でビルドします。

`RealLinkClient` を継承する具象クラスを 1 つだけ公開し、`RealLinkModuleConfig` を受け取る公開コンストラクターを用意します。

ホストは登録 ID を渡し、既定で自動再接続を有効にします。

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

引数のない公開コンストラクターで設定を作成することもできます。

`RealLinkSampledClient` では、この方法でトピックと `ClientId` を指定した `RealLinkSampledModuleConfig` を渡します。

発行フォルダー全体を配布してください。

対応する PDB があればデバッグ開始時に初期化前で停止でき、実行中のホストにも接続できます。

ネイティブモジュールは EXE を使います。

## モジュールの接続

Windows の .NET 8～10 では F5、コマンドライン、Launcher で同じエントリポイントを使えます。

同じプロジェクト名と ID を登録してください。

単独実行の管理だけなら EXE のパスを空欄にします。

初期状態では一括起動の対象外です。

通常の MQTT 接続だけではライフサイクルを制御できません。

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // 単独で起動するときは、ランチャーに同じプロジェクトとモジュール ID を登録します。
        var config = new RealLinkModuleConfig { ClientId = "vision", IsAutoReconnect = true };
        using var module = new VisionModule(config);
        await ModuleHost.RunAsync(module, "RealLink1", CancellationToken.None);
    }
}

internal sealed class VisionModule : RealLinkClient
{
    public VisionModule(RealLinkModuleConfig config) : base(config) { }

    protected override async Task OnStartingAsync(CancellationToken token)
    {
        await base.OnStartingAsync(token);
        await SubscribeAsync("vision/input", cancellationToken: token);
    }
}
```

直接起動時はコードの設定を使います。

ランチャーはモジュール、プロジェクト、全体の順に設定を選択します。

プログラム設定を選ぶとコードの値を維持します。

TCP と共有メモリでは自動再接続も指定できます。

モジュール名、MQTT クライアント、ログに同じ ID を使います。単独起動用に .NET の `ClientId` または C の `client_id` を設定します。ランチャーに `Camera` として登録して起動すると、ブローカーとログにも `Camera` と表示されます。同時に接続するプログラムには別々の ID を指定してください。

SDK はランチャーの設定を自動で読み取ります。直接起動時も同じ Main を使います。ランチャーからモジュールを停止します。

ブローカーを起動し、F5 で [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) を実行します。`equipment/console/sequence/cycleHz` に実測した毎秒のループ回数が届きます。

`OnInitializeAsync` と `OnStartingAsync` で準備し、基底クラスの接続完了を待ちます。

`ExecuteAsync` はキャンセルを処理し、`finally` で機器のリソースを解放します。

`IRealLinkModule` は `InitializeAsync`、`StartAsync`、`StopAsync`、`ResetAsync`、`State`、`ErrorMessage` を提供します。

制御には同一ユーザーのローカル名前付きパイプを使います。

プロセス終了を要求できるのは起動元の Launcher だけです。

単独実行時の再起動は同じプロセス内で処理をリセットして開始します。

無応答時は担当者が確認してください。

## 発行と検証

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

Launcher の `default` に `bin/publish/console/CSharpConsoleApp.exe` を ID `CSharpConsoleApp` で追加します。

外部の発行フォルダーはプロジェクト内にコピーされます。

同じ ID は一つだけ起動します。

ゲートウェイのファイルを交換する前にモジュールを停止します。設定とマッピングはプロジェクトフォルダーに保存します。

## MCP · この PC で AI ツールを接続する

[MCP — AI で装置の状態を確認する](MCP.jaJP.md)

`http://127.0.0.1:18771/mcp`

現在のプロジェクトの **設定 → MCP** で有効にし、トークンを発行してコピーし、保存します。Streamable HTTP クライアントのヘッダーに `Authorization: Bearer <token>` を指定します。トークンはアプリごとに異なり、30 日間有効です。権限変更時は再発行し、失効時も保存します。結果が外部 AI に送られる場合があります。切り離せる MCP タブで直近 250 件を確認できます。

「F01 が遅れた原因は？」と聞いてください。`launcher_modules`、`launcher_metrics`、`launcher_logs` で調べます。本文を許可するとスタックも確認できます。`launcher_topics` と `launcher_gateway_check` は機器に接続せず設定を比較します。対象 ID を許可し、`launcher_plan` で順序を確認します。60 秒以内に使い切り番号で `launcher_execute` を要求し、現場で承認します。

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
