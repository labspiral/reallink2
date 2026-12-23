# GEM300 ゲートウェイ

[English](GATEWAY_GEM300.md) · [한국어](GATEWAY_GEM300.koKR.md) · [简体中文](GATEWAY_GEM300.zhCN.md) · **日本語** · [Deutsch](GATEWAY_GEM300.deDE.md) · [Tiếng Việt](GATEWAY_GEM300.viVN.md) · [Español](GATEWAY_GEM300.esES.md)

[Gateway](GATEWAY.jaJP.md) · [Launcher](LAUNCHER.jaJP.md#gateway-settings) · [MCP](MCP.jaJP.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## ウェーハ3枚を検査して元のスロットに戻す

1.1.4 SDK で下記のソリューションをビルドし、専用のローカルブローカーを起動します。ランチャーでプロジェクトの親フォルダーを指定し、`gem300_equipment` を選びます。検出したモジュールを次の順に登録します。

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

モーションは C# と C++ のどちらか一方を選びます。ローカルポート 5502 のゲートウェイが含まれるため、重複登録しないでください。HMI のボタンを順に押し、開始前に Ready を確認します。

単独デモも実行ファイルと Gateway DLL の横に `gem300.json` と `gem300.csv` が 1 組だけあれば、同じ HSMS モニターと読み取り専用の MCP 照会を利用できます。移動時は `runtimes` フォルダーもコピーしてください。

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare でキャリア ID とスロットマップを照合し、INSPECT レシピのプロセスジョブ PJ01 を作成して制御ジョブ CJ01 に登録します。Start の Accepted は受付を表します。完了は装置の報告で確認します。

電文を見るには、テスト前にデモ用ゲートウェイの `gem300.json` で `TraceMessages` を `true` にしてモジュールを再起動します。ランチャーの HSMS 履歴で Prepare と Start に対応する要求を確認します。

```text
Host             GEM300                   RealLink2
  ├─ S3F17 ──────► FOUP01 + SlotMap  ◄──── gem300/port
  ├─ S16F11 ─────► PJ01 · INSPECT
  ├─ S14F9 ──────► CJ01 · PJ01
  ├─ S16F27 ─────► START ─────────────────► gem300/command
  ◄─ S16F28 ─────┤                  ◄──── gem300/result · Processing
  │              │                  ◄──── gem300/material · Chamber → Carrier
  │              │                  ◄──── gem300/result · Completed
  ├─ S14F1 ──────► PJ01
  ◄─ S14F2 ──────┤ Completed
```

処理中に Pause と Resume を試します。障害試験では Alarm、Clear を押します。キャリアとウェーハの実位置を確認してから Remote と Abort を選びます。中断した指令は自動再送されません。

## 内蔵ゲートウェイの設定

ゲートウェイで GEM300 を追加し、パッシブ HSMS の接続先、レシピ一覧、応答期限を設定します。実行中のモジュールを選び、HSMS → ジョブを開きます。

`PJ01` を検索すると、対象スロット、チャンバー内のウェーハ、返却済みのウェーハがまとめて表示されます。検索中も装置とポートの状態を確認できます。**表示更新を一時停止** はモニターの更新だけを止めます。制御ジョブの作成前に、最新のポート報告が検証済みのキャリアとスロットマップに一致することを確認してください。

各インスタンスは次のファイルを使います。リモート操作は初期設定で無効です。信頼できる隔離ネットワークで、インターロックを確認する装置だけに許可してください。変更後に再起動します。

デモのゲートウェイはポート 5502 を使います。以下の内蔵ゲートウェイ設定はポート 5002 を使うため、デモには専用の設定ファイルを使ってください。

[gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

```text
projects/RealLink1/gateways/Gem300/
    gem300.json
    gem300.csv
    gem300-state.json
```

```json
{
  "ClientId": "Gem300", "Broker": "127.0.0.1", "BrokerPort": 1883,
  "GemBind": "127.0.0.1", "GemPort": 5002, "DeviceId": 0,
  "AllowRemote": false, "Recipes": "INSPECT",
  "MaxAge": "00:00:10", "CommandTimeout": "00:00:10"
}
```

レシピ ID はカンマで区切ります。MaxAge は装置とポートの報告の有効期間です。CommandTimeout は装置の応答期限です。処理時間とは異なります。

6つの JSON トピックを別々に指定し Retain をオフにします。ゲートウェイは先頭4件を受信し、最後の2件を送信します。結果には現在の commandId と processJobId を付けます。Chamber から Carrier に戻してから次の1枚を移します。

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (ポート), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

「復旧が必要な GEM300 はどれですか」と聞いてみましょう。`launcher_gem300` の `ids` と `limit` で許可されたモジュールの状態と件数を取得します。キャリア ID、レシピ、ジョブ詳細には本文の閲覧権限が必要です。指令は送信できません。

S14F1 で ControlJob の `CurrentProcessJob`、`CompletedCount` と ProcessJob の `ChamberSlot`、`ReturnedSlots` を参照できます。Stop と Abort ではキャリアが一致し `allReturned=true` が確認された後にチャンバー位置をクリアします。

## 試験範囲

ポート1または2にキャリア1個、最大25スロットです。1 は在荷、0 は空です。手動開始に対応し、複数のプロセスジョブは前の完了後に再度 Start を送ります。受け渡し状態は装置から取得し、E84 電気信号は扱いません。

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

処理中のタイムアウト、切断、アラームで Recovery に移行します。再起動後はジョブを復元し、新しいセンサー報告を待ちます。Abort 完了には全数の復帰確認が必要です。プロジェクトの複製には稼働中の状態を含めません。 `Stopped / Aborted → allReturned: true`

公開資料と模擬ホストで検証しました。SEMI 全項目への適合、実搬送装置、顧客ホストの受入試験は未確認です。 [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
