# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 は、半導体・ディスプレイ製造装置向けの通信・モジュール管理プラットフォームです。** モーターとアクチュエーターの制御、操作画面（HMI）、画像検査、レーザー制御を個別に開発できます。異なるプラットフォームで動く .NET、C、C++ のモジュールも、MQTT 5 で同じ手順でデータを交換できます。

[開発者マニュアル](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.jaJP.docx) · [製品紹介資料（英語）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [製品紹介資料（韓国語）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## MQTT の基本

MQTT は名前を使ってメッセージを届けます。名前を**トピック**、中身を**ペイロード**と呼びます。モーションが `motion/x/position` に `25.0` を送ると、購読中の操作画面と記録モジュールの両方に届きます。

## モジュールの開発と構成

モジュールごとに役割を決め、トピック名とデータ形式を合わせます。HMI が移動を要求し、制御部が運転条件を確認してモーションに指示します。ビジョンは検査結果を、レーザーは加工完了を通知します。

| 必要な機能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信とログ | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 起動・停止・リセット処理 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 上記の処理と最新数値のローカル保存 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.jaJP.md) · [デモ](DEMOS.jaJP.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## ブローカー

ブローカーはトピックに応じて購読先にメッセージを届けます。 [トポロジー](BROKER.jaJP.md#topology)で矢印を選ぶと、その経路のトピックを確認できます。 移動に時間がかかる場合は、[応答時間と再接続の履歴](BROKER.jaJP.md#sessions)を照合できます。 [ブローカー](BROKER.jaJP.md)

<a href="https://github.com/user-attachments/assets/861923db-8173-48a0-9909-28e831b2fb83"><img src="https://github.com/user-attachments/assets/861923db-8173-48a0-9909-28e831b2fb83" width="690" alt="トレンドとトピック診断"></a>

## ランチャー

ランチャーはプロジェクトの一覧順に有効なモジュールを起動し、逆順に停止します。 タイムラインの数字をクリックして連続イベントと付近のログを確認します。 [ランチャー](LAUNCHER.jaJP.md) · [MCP](MCP.jaJP.md)

<a href="https://github.com/user-attachments/assets/f17a197d-6b67-4c13-8182-c510a70aaadc"><img src="https://github.com/user-attachments/assets/f17a197d-6b67-4c13-8182-c510a70aaadc" width="690" alt="制御ループの状態"></a>

<a id="start"></a>

## デモソリューションで始める

1. [GitHub Releases](https://github.com/labspiral/reallink2/releases) から RealLink2 Broker と Launcher の Windows x64 用統合インストーラーをダウンロードします。 先に .NET 10 Desktop Runtime と ASP.NET Core 10 Runtime (x64) をインストールし、セットアップで両方のアプリを選択します。
2. .NET 9 SDK と Visual Studio 2022 17.12 以降で [reallink2.sln](reallink2.sln) を Debug ビルドします。クライアント SDK は NuGet.org から復元されます。
3. 隔離したテスト環境で Broker の **ブローカー開始** を押します。既定のアドレスは `127.0.0.1:1883` です。
4. Launcher の **設定 → 一般 → プロジェクトの親フォルダー** で下記の親フォルダーを選びます。複数のプロジェクトを格納する場所です。`default` や `modules` は選択しません。 `bin\Debug\projects`
5. `default` → **モジュール検出** の順に選び、パスと ID を確認します。`CSharpConsoleApp` を選んで保存し、**装置起動** を押します。
6. Broker で `equipment/console/sequence/cycleHz` を検索します。値が更新されればコンソールからデータが届いています。

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## 応用デモ

各フォルダーのソリューションをビルドし、ランチャーで対応するプロジェクトを選びます。各軸には C# 版か C++ 版のどちらか一つを登録します。 [DEMOS](DEMOS.jaJP.md#equipment-examples)

| 画面 | 装置の例 |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="ウェーハマップでダイの欠陥とビン別の個数を確認します。"></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>ウェーハマップでダイの欠陥とビン別の個数を確認します。 |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="ロボットがウェーハを位置合わせして別のポートへ搬送します。"></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>ロボットがウェーハを位置合わせして別のポートへ搬送します。 |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="レシピを選び、位置補正、刻印、検査を順に確認します。"></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>レシピを選び、位置補正、刻印、検査を順に確認します。 |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="ベルト上の製品を検査結果に応じて仕分けます。"></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>ベルト上の製品を検査結果に応じて仕分けます。 |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="ホストから起動し、GEM の通信、制御、処理状態を確認します。"></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>ホストから起動し、GEM の通信、制御、処理状態を確認します。 |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="1枚目がFOUP01に戻り、2枚目を検査中、3枚目が待機中のGEM300画面"></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>3 枚のウェーハが FOUP01 から検査室に移動し、元のスロットに戻る様子を確認できます。 [GEM300](GATEWAY_GEM300.jaJP.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="左右のカメラ画像からパネルの欠陥を探します。"></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>左右のカメラ画像からパネルの欠陥を探します。 |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="Modbus TCP レジスターと仮想圧力の変化を見比べます。"></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>Modbus TCP レジスターと仮想圧力の変化を見比べます。 |

## MQTT 通信の流れ

最初に結果を購読します。一つの指令で複数の更新を受けるときは `PublishAsync` と `TryRead`、一度だけ回答を受ける短い照会には `RequestAsync` と `ReplyAsync` を使います。

```mermaid
sequenceDiagram
    participant H as WpfApp
    participant B as Broker
    participant M as CSharpServiceApp
    H->>B: SubscribeAsync motion/x/state, motion/x/position, motion/x/result
    M->>B: SubscribeAsync motion/x/cmd
    H->>B: PublishAsync motion/x/cmd · Move 100
    B->>M: motion/x/cmd
    M->>B: motion/x/state · Moving
    B->>H: Moving
    M->>B: motion/x/position · 25 → 60 → 100
    B->>H: 25 → 60 → 100
    M->>B: motion/x/state · Ready
    B->>H: Ready
    M->>B: motion/x/result
    B->>H: motion/x/result · Completed
```

## 対応ランタイム

| コンポーネント | 対応ランタイム |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder XE4+ | Windows Win32 / Win64 · DLL |
| [C](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| Web | HTTP → ASP.NET Core → MQTT |

[デモの .NET バージョンを選ぶ](DEMOS.jaJP.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## 環境別サンプル

- [C# · コンソール (.NET 8+)](DEMOS.jaJP.md#platform-console) · [VB.NET · WinForms](DEMOS.jaJP.md#platform-vb) · [WinForms · C#](DEMOS.jaJP.md#platform-winforms)
- [WPF · C#](DEMOS.jaJP.md#platform-wpf) · [Windows サービス · .NET Worker](DEMOS.jaJP.md#platform-service) · [MSVC C++ · コンソール](DEMOS.jaJP.md#platform-cpp)
- [MFC · C++](DEMOS.jaJP.md#platform-mfc) · [C++Builder · VCL](DEMOS.jaJP.md#platform-builder) · [C17 · Windows](DEMOS.jaJP.md#platform-c)
- [Python 3 · ctypes](DEMOS.jaJP.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.jaJP.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.jaJP.md#platform-web)

## ゲートウェイの使い方

ランチャーのゲートウェイ画面で SECS/GEM · [GEM300](GATEWAY_GEM300.jaJP.md)、OPC UA、Modbus TCP などを選び、装置のアドレスとトピックを対応付けます。 [GATEWAY](GATEWAY.jaJP.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## ライセンス

`SpiralLab.RealLink2` と `SpiralLab.RealLink2.Gateway` は商用でも無料で使用できます。完成したアプリに未変更の DLL を含めて無償で再配布できます。SDK 単体の再販売および改変は禁止されています。 (NuGet · `SDK-LICENSE.txt`)

- RealLink2 ブローカーを商用で利用するにはライセンスの購入が必要です。
- 有効な SpiralLab.Sirius3 ライセンスキーをお持ちの場合、追加購入なしで RealLink2 ブローカーを無料で利用できます。
- メール · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> ライセンスキーがない場合は、30 分間利用できる評価モードで起動します。

[ブローカーのライセンス契約全文](LICENSE.jaJP.md)

[変更履歴](HISTORY.jaJP.md) · [サードパーティライセンス](THIRDPARTY-LICENSE.jaJP.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). すべての権利を留保します。
