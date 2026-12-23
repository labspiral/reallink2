# SECS/GEM ゲートウェイ · SecsGemGatewayApp

[English](GATEWAY_SECSGEM.md) · [한국어](GATEWAY_SECSGEM.koKR.md) · [简体中文](GATEWAY_SECSGEM.zhCN.md) · **日本語** · [Deutsch](GATEWAY_SECSGEM.deDE.md) · [Tiếng Việt](GATEWAY_SECSGEM.viVN.md) · [Español](GATEWAY_SECSGEM.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.jaJP.md) · ウェーハ3枚が検査室に入り、元のスロットに戻る動きを確認します。

MQTT → SecsGemGatewayApp → HSMS-SS （パッシブ）→ ホスト

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

ゲートウェイはホストからの接続を待ちます。

テスト用ホストを接続し、Retain をオフにして `equipment/eq01/state/temperature` に `25.3` を送ります。

ホストから `S1F3` で状態番号 `101` を問い合わせ、`S1F4` の応答に `25.3` があることを確認します。

SVID は状態値、CEID はイベントの番号です。RPTID は一緒に送る値の組を示します。ALID はアラームの番号です。

## プロジェクト設定

1. RealLink2 Launcher でプロジェクトを選び、**ゲートウェイ → SECS/GEM → マッピング** を開きます。
   - マッピングが空の場合は **例を挿入** を選び、アドレスとトピックを確認してインスタンスのフォルダーに `secsgem.csv` を保存します。
2. [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json) で MQTT ブローカーと `GemBind`, `GemPort`, `DeviceId`, `MaxAge` を設定します。
3. パッシブ側の HSMS-SS 装置は `GemBind:GemPort`（例 `127.0.0.1:5001`）で待ち受けます。
   - 双方の DeviceId を合わせます。
   - MQTT 試験前にホストから接続し、S1F13、S1F17 の順に送信します。

まず `--check` でファイルを確認します。次のコマンドは試験装置に接続します。登録済みのモジュールはランチャーで起動、停止します。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## HSMS タイマーとモニター

ランチャーの **ゲートウェイ → SECS/GEM** でミリ秒を入力し、保存後にモジュールを再起動します。

`secsgem.json` は `TimeSpan` 形式です。

再接続の待ち時間 T5 はアクティブ側のホストで設定します。

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | 報告への応答待ち。期限を過ぎると次の報告へ移行 |
| `T6` | 5000 | Linktest 応答待ち |
| `T7` | 10000 | 接続後の Select 待ち |
| `T8` | 5000 | フレーム内のバイト受信間隔 |
| `LinkTestInterval` | 60000 | 定期 Linktest の送信間隔 |

`LinkTestEnabled` と `TraceMessages` の初期値はオフです。T6、T7、T8 のタイムアウト時は接続を閉じて次のホストを待ちます。長さフィールドを除く上限は 2 MiB です。

SECS/GEM モジュールを一つ選び **HSMS** をクリックします。

SVID・ECID の現在値と単位、ALID の状態、CEID と RPTID の関連、レポートの VID と値を確認できます。

`—` は未受信または無効です。

DVID は該当イベントの S6F11 で確認します。

**HSMS / SECS-II 通信記録** で方向、システムバイト、SxFy、W ビットと型付きの値を表示します。

ID、トピック、SxFy で検索し、表示を一時停止できます。

メモリに最新 200 件を保持し、長い項目は短縮し、S7F3 と S7F6 の本文は省略します。

他のメッセージには装置データが含まれる場合があります。

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## MQTT トピック

RealLink2 ブローカー で **新規クライアント → 接続** を選びます。

**発行トピック** に正確なトピックを入力し、QoS 1 を選んで **保持** をオフにし、**発行** を押します。

SVID 101 には JSON 数値 `25.3`、CEID 1001 にはテキスト `PASS` を使います。

MELSEC が同じトピックに D100 を発行している場合は、その状態 JSON を直接使うため温度の発行を省きます。

| 発行トピック | ペイロード | ホストの応答 |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | テキスト `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

MaxAge 以内に SVID 101 を照会します。

`equipment/eq01/#` で確認できるのは MQTT の配信までです。

ホストが S6F12 で承認すると、ログに `CEID 1001: accepted` が表示されます。

### C# でイベントを発行する · PublishAsync

.NET 10 コンソールアプリに NuGet パッケージ `SpiralLab.RealLink2` を追加します。接続先は `127.0.0.1:1883` です。

```csharp
using System;
using System.Threading;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-secsgem" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await client.ConnectAsync(timeout.Token);
const QualityOfServiceLevels qos = QualityOfServiceLevels.AtLeastOnce;
await client.PublishAsync("equipment/eq01/state/temperature", 25.3,
    qos, isRetain: false, cancellationToken: timeout.Token);
await client.PublishAsync("equipment/eq01/event/inspection-completed", "PASS",
    qos, isRetain: false, cancellationToken: timeout.Token);
```

## レポートと制限事項

| メッセージ | 動作 |
| --- | --- |
| S1F1/13/15/17 | 識別、通信確立、オフライン・オンライン切り替え |
| S1F3/11, S2F17 | 要求順の値、SVID 名と単位、UTC 時刻の照会 |
| S2F33/35/37 | レポート定義、CEID との関連付け、通知の有効化・無効化 |
| S6F11/12 | イベント受信時の値を記録し、確認応答を待機 |
| S6F15/16, S6F19/20 | 通知が無効でも CEID または RPTID で照会 |
| S5F1/2, S5F3/5/7 | アラームの発生・解除、通知設定、全件または有効なアラームの一覧 |
| S14F1/2 | 範囲とフィルターを空にし、ASCII の型・ID・属性名で照会 |
| S16F19/20 | PRState が 0～255 の最新 ProcessJob 一覧 |

初期状態ではイベント文字列を報告します。

S2F33 で VID 101 を含む RPTID 41 を定義し、S2F35 で CEID 1001 に関連付け、S2F37 で通知を有効にします。

再度 `PASS` を発行するとイベント受信時の温度を報告します。

動的設定では未関連のイベントのレポート一覧は空です。

不正な一括要求では以前の設定を維持します。

次のトピックには `equipment/eq01/` を付けます。

メッセージごとにオブジェクト全体が置き換わります。

ASCII 文字列、有限の数値、真偽値、一次元配列を使い、MaxAge 以内にオブジェクトと SVID を更新します。

未受信、期限切れ、無効な SVID は空のリストを返します。

アラームは真偽値の変化時のみ報告します。

| トピックの末尾 | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

ID は 0～4294967295 の整数です。

定義は最大 256 件、イベントごとにレポート 32 件と値 128 個まで、通知キューは 256 件までです。

再起動で定義が消去されます。

S2F43 で送信保留を有効にすると、オフライン中の S5F1 と S6F11 の通知をメモリに合計 128 件まで保持します。

プロセスが終了する前に S6F23 で再送を要求してください。

属性はプロジェクト固有の例です。

キャリアの照合、ジョブ作成、ウェーハ追跡には [GEM300](GATEWAY_GEM300.jaJP.md) を選択します。レシピの実行可否は装置コントローラーが判断します。

カスタムデモで受け付けるリモートコマンドは診断用の `DEMO_LOG` のみです。 `START` は [GEM 装置の例](DEMOS.jaJP.md#gem-start)で試せます。

模擬ホスト · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

## secsgem.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Svid,101,Double,equipment/eq01/state/temperature,,,C
Svid,102,UInt32,equipment/eq01/state/count,,,pcs
Svid,103,Boolean,equipment/eq01/state/ready,,,
Svid,104,Double,equipment/eq01/state/pressure,,,bar
Svid,105,Ascii,equipment/eq01/state/lotId,,,
Svid,106,Double,equipment/eq01/state/flow,,,L/min
Svid,107,Int32,equipment/eq01/state/encoder,,,pulse
Ecid,401,Double,equipment/eq01/constant/temperatureLimit,,,C
Dvid,301,Ascii,equipment/eq01/event/inspection-completed,,,
Dvid,302,UInt32,equipment/eq01/event/inspection-completed,,,pcs
Event,1001,Ascii,equipment/eq01/event/inspection-completed,,,
Event,1002,Ascii,equipment/eq01/event/carrier-arrived,,,
Event,1003,Ascii,equipment/eq01/event/substrate-moved,,,
Event,1004,Ascii,equipment/eq01/event/process-job-completed,,,
Event,1005,Ascii,equipment/eq01/event/control-job-completed,,,
Alarm,201,Boolean,equipment/eq01/alarm/vacuum,,,
Alarm,202,Boolean,equipment/eq01/alarm/over-temperature,,,
Object,Carrier:FOUP01,Json,equipment/eq01/object/carrier/FOUP01,,,
Object,LoadPort:LP1,Json,equipment/eq01/object/loadport/LP1,,,
Object,Substrate:W01,Json,equipment/eq01/object/substrate/W01,,,
Object,ProcessJob:PJ01,Json,equipment/eq01/object/processjob/PJ01,,,
Object,ControlJob:CJ01,Json,equipment/eq01/object/controljob/CJ01,,,
```

## SEMI E30

装置はパッシブでホストの接続を待ちます。

S1F13 で通信を確立し、S1F17 でオンラインにします。

S2F23 で SVID 101 を収集し、S6F1 に S6F2 で応答します。

イベント報告 S6F11 には S6F12 を返します。

オフライン報告はメモリにのみ保存します。

検証は一部のシナリオに限られ、E30 適合性は未確認です。

S2F33 でレポートを定義し、S2F35 で CEID に関連付け、S2F37 で有効にします。

S6F11 の値をイベント発生時の値と照合してください。

プロセス終了時にオフラインのレポートは失われます。

[Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

| SECS-II | RealLink2 |
| --- | --- |
| S2F23/24 → S6F1/2 | TRID · SVID · 100 ms … |
| S2F29/30 | ECID → ECNAME, UNITS |
| S2F31/32 | `AllowClockSet` · UTC |
| S2F45/46, S2F47/48 | Double · `LimitEventId` |
| S2F43/44 → S6F23/24 | S5F1, S6F11 · RAM × 128 |
| S7F1/3/5/17/19 | `AllowProgramTransfer` · RAM × 16 · 1 MiB |
| S2F41/42, S10F3/4 | `HandleGemRequestAsync` · DEMO_LOG |

## SECS/GEM · CEID 1001

イベント 1001 は判定と数量を同じメッセージで受け取ります。

VID 101、301、302、401 でレポート 41 を定義し、1001 に関連付けて有効にします。

欠損値は空になります。

装置定数は既定で読み取り専用です。Constants を追加すると制御モジュールに変更を依頼できます。

| ID | SECS-II | MQTT / JSON |
| --- | --- | --- |
| SVID 101 | S1F3 → S1F4 | `equipment/eq01/state/temperature` → 25.3 |
| ECID 401 | S2F13 → S2F14 | `equipment/eq01/constant/temperatureLimit` → ECVAL 38.5 |
| DVID 301, 302 | S1F21 → S1F22 | DVVAL `"PASS"`, 7 |
| CEID 1001 | S1F23 → S1F24 | `equipment/eq01/event/inspection-completed` |
| RPTID 41 | S2F33 → S2F35 → S2F37 | S6F11 → S6F12 |
| ALID 201 | S5F1 → S5F2 | `equipment/eq01/alarm/vacuum` → true / false |

```json
{"data":{"301":"PASS","302":7}}
```

## START の許可を制御モジュールで判断する

隔離した試験環境の `secsgem.csv` に次の行を追加します。最初は上の 3 行を使います。Constants を使うときは ECID 401 も残します。各トピックの応答元は 1 つにします。コマンドを登録すると、未登録のコマンドはカスタム処理にも渡されません。

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

S1F13 と S1F17 の後、`MaxAge` より短い間隔で次の状態を保持なしで `cell/equipment` に送ります。`cell/gem` で `online`、`remote`、`equipmentFresh` を確認します。最初に `remote=false` で試すと、START は転送されず HCACK 2 が返ります。

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

遠隔操作を許可して S2F41 で START を要求します。制御モジュールはインターロックを確認し、元の要求に `ReplyAsync` で同じ `commandId` を返します。HCACK 4 は受付を意味します。完了は別のイベントで報告します。ID 不一致や T3 の半分（最長 5 秒）以内に応答がない場合は 2 を返します。自動再送は行いません。再試行の前に装置を確認してください。

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants は Remote でのみ使えます。一括適用後に実際の ECVAL を元のトピックに送ります。Terminal は Online で HMI に 1 行以上を送ります。適用または表示に成功した場合のみ 0 を返します。`abc` は受信した ID に置き換えます。

HSMS は Passive のままです。`InitiateCommunication` を有効にすると Select 後に装置が S1F13 を送ります。`PersistReports` は S2F33/35/37 を `secsgem-reports.json` に保存します。装置 ID、変数またはイベントの対応が変わったらファイルを退避し、再定義します。S6F17/21 は値と ID を返します。S9F1/3/5/7/9 は順に装置 ID、ストリーム、機能、データ、タイムアウトの異常です。導入前に実際のホストで確認してください。

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## Visual Studio でデモを変更する

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。 装置に合わせて [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) の `EquipmentBehavior` クラスを変更します。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
