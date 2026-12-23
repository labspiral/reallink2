# RealLink2 MCP — AI で装置の状態を確認する

[English](MCP.md) · [한국어](MCP.koKR.md) · [简体中文](MCP.zhCN.md) · [Deutsch](MCP.deDE.md) · [Tiếng Việt](MCP.viVN.md) · [Español](MCP.esES.md)

[README](README.jaJP.md) · [Broker](BROKER.jaJP.md) · [Launcher](LAUNCHER.jaJP.md)

Model Context Protocol (MCP) を使うと、この PC の AI ツールからブローカーのトピックとランチャーのログを照合できます。まずは読み取りのみ許可してください。

> Vision の F01 が遅れました。受信時刻と Vision のエラーを照合し、不明な点も教えてください。モジュールの状態は変えないでください。

## アプリと既定の接続先

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

現在のプロジェクトの **設定 → MCP** で有効にし、トークンを発行してコピーし、保存します。Streamable HTTP クライアントのヘッダーに `Authorization: Bearer <token>` を指定します。トークンはアプリごとに異なり、30 日間有効です。権限変更時は再発行し、失効時も保存します。結果が外部 AI に送られる場合があります。切り離せる MCP タブで直近 250 件を確認できます。

## 1. Broker

`equipment/eq01/` を指定すると `equipment/eq01/motion/X` が対象になり、`equipment/eq02/motion/X` は対象外です。空欄では全トピックが対象です。末尾に `/` を付け、`+` と `#` は使いません。**ペイロードの一部を表示**を有効にすると、4,096 バイト以下のメッセージの数値、真偽値、`frame` や `value` など一部の JSON 項目を読めます。ウォッチへの追加で値は変わりません。

「Vision は F01 を送信した？」と聞いてください。`broker_status`、`broker_clients`、`broker_topics`、`broker_traffic`、`broker_retained` を確認します。接頭辞を指定すると全体の接続一覧と集計は非表示です。`frame` は JSON 項目を許可すると表示されます。ウォッチへの追加は現場で承認します。ループバックで起動した独立した `test-` プロジェクトで `test/` 配下だけを許可し、JSON の送信・要求を毎回承認します。結果不明時は自動再送しません。

`test/axis/x` の購読者を次の条件で `broker_topology` に問い合わせます。接頭辞で制限すると購読者 ID は非表示です。要求と応答は `broker_traffic` の相関ハッシュで比較します。記録ファイルはローカル専用です。

`broker_topology` · `{"search":"test/axis/+"}`

[装置構成図](BROKER.jaJP.md#topology) · [条件キャプチャとオフライン再生](BROKER.jaJP.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

時間切れの直前に再接続した端末を調べます。`broker_health` で状態、`broker_client_timeline` で接続履歴、`broker_transactions` で応答、`broker_topology` で受信間隔を確認します。`broker_explorer` に `{"path":"motion"}` を渡すと直下の階層を表示します。

接頭辞の指定時は全体の通信状態と接続履歴を非表示にします。要求と応答の両方が範囲内の場合だけ表示します。`broker_topics` と `broker_retained` は本文の権限がある場合のみ許可項目を返します。削除と再生はできません。

[`broker_transactions`](BROKER.jaJP.md#sessions) · `{"search":"motion/x/#","limit":10}`

新しい購読者に古い値が届く場合は[保持値の実習](BROKER.jaJP.md#retained-example)を試します。`broker_topics` と `broker_retained` にそれぞれ `{"topics":["test/fields"]}` を渡します。前者は最近の通信履歴にある最新値、後者は新しい購読者に渡す保持値を確認します。履歴が空でも保持値が削除されたとは限りません。

## 2. Launcher

まずトピックを探し、受信時刻に近いログを確認します。ID だけでは配信を確認できません。メッセージの検索にはログ本文の許可が必要です。

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

「F01 が遅れた原因は？」と聞いてください。`launcher_modules`、`launcher_metrics`、`launcher_logs` で調べます。本文を許可するとスタックも確認できます。`launcher_topics` と `launcher_gateway_check` は機器に接続せず設定を比較します。対象 ID を許可し、`launcher_plan` で順序を確認します。60 秒以内に使い切り番号で `launcher_execute` を要求し、現場で承認します。

`launcher_gateway_check` の `expectsReply` は応答の要否、`elementCount` は設定した値の数です。マッピングを読むだけで装置に命令を送りません。

「復旧が必要な GEM300 はどれですか」と聞いてみましょう。`launcher_gem300` の `ids` と `limit` で許可されたモジュールの状態と件数を取得します。キャリア ID、レシピ、ジョブ詳細には本文の閲覧権限が必要です。指令は送信できません。 `equipmentFresh` と `portFresh` はそれぞれ装置とポートの報告が有効かどうかを示します。`equipmentFresh` に値がない場合、ゲートウェイはこの情報を提供していません。 [GEM300](GATEWAY_GEM300.jaJP.md)

`launcher_modules` は許可されたモジュールを一覧の順に返します。`Order` は行番号、`scheduled` は装置起動の対象かどうか、`Health` は制御ループの状態です。`launcher_plan` は指定した ID だけを一覧の順に起動し、停止とリセットは逆順で行います。

診断 ZIP とシンボルはランチャーで出力します。MCP からは取得できません。

[モジュールの順序 · 診断 ZIP](LAUNCHER.jaJP.md#module-order) · [制御ループの状態](LAUNCHER.jaJP.md#health) · [複数モジュールのログを強調表示](LAUNCHER.jaJP.md#log-filter)

「Vision の現在のアラームと直前の状態を教えて」と尋ねます。`launcher_alarms` で現在のアラームと確認時刻を、`launcher_timeline` で新しい順に状態変化を読み取ります。許可されたモジュールだけが対象です。本文にはログ詳細の権限が必要です。時間の絞り込みには ISO 8601 の `since` を指定します。アラームの確認、更新、復元はランチャーで操作します。

## 接続できない場合

401 の場合はアプリ、プロジェクト、トークンの有効期限を確認します。ツールがない場合は権限と接頭辞を確認して再接続します。実際のトークンを質問やコードに書かないでください。
