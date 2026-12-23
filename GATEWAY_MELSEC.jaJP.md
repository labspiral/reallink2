# MELSEC ゲートウェイ · MelsecGatewayApp

[English](GATEWAY_MELSEC.md) · [한국어](GATEWAY_MELSEC.koKR.md) · [简体中文](GATEWAY_MELSEC.zhCN.md) · **日本語** · [Deutsch](GATEWAY_MELSEC.deDE.md) · [Tiếng Việt](GATEWAY_MELSEC.viVN.md) · [Español](GATEWAY_MELSEC.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs)

MELSEC → MelsecGatewayApp → MQTT

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

装置の値を一つ読み、画面に表示します。ゲートウェイは装置と MQTT の間でデータを変換します。CSV の 1 行で装置のアドレスとトピックを組にします。

| 装置のアドレス | MQTT トピック | 例 |
| --- | --- | --- |
| `D100` | `equipment/eq01/state/temperature` | `25.3 °C` |

1. 上の CSV を開きます。表のアドレスを探してトピック名を確認します。
2. RealLink2 ブローカー のテストクライアントで表のトピックを購読します。シミュレーターか試験機でゲートウェイを起動します。
3. `value` が読み取った値です。`quality` が悪いときは値を使いません。このトピックに送信しても装置の値は変わりません。

## プロジェクト設定

1. RealLink2 Launcher でプロジェクトを選び、**ゲートウェイ → MELSEC → マッピング** を開きます。
   - マッピングが空の場合は **例を挿入** を選び、アドレスとトピックを確認してインスタンスのフォルダーに `melsec.csv` を保存します。
2. [melsec.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.json) で MQTT ブローカーと `Plc`, `PlcPort`, `Interval` を設定します。
3. PLC の SLMP 3E バイナリ用ポート（例 5000）を指定します。
   - D はリトルエンディアンの Int16、UInt16、Int32、UInt32、Int64、UInt64、Float、Double に対応し、M は Bit を使います。
   - 連続した最大 480 点を一括で読み取ります。
   - `SlmpC051` などのエラー時は該当ブロックの値だけが null になり、他のブロックの収集は続きます。
   - 通信断時は再接続します。

まず `--check` でファイルを確認します。次のコマンドは試験装置に接続します。登録済みのモジュールはランチャーで起動、停止します。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Melsec"
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project"
```

## MQTT トピック

RealLink2 ブローカー で **新規クライアント → 接続** を選び、`equipment/eq01/state/temperature` を入力して **購読** を押します。

`state` 直下の全トピックには `equipment/eq01/state/+` を使います。

読み取り専用のため、これらのトピックに発行しても機器の値は変わりません。

| アドレス | 購読トピック | 値の例または型 |
| --- | --- | --- |
| D100 | `equipment/eq01/state/temperature` | 25.3 °C |
| D101 | `equipment/eq01/state/count` | 42 pcs |
| D102–D103 | `equipment/eq01/state/totalCount` | 65540 pcs |
| D104–D105 | `equipment/eq01/state/axisPosition` | 1.5 mm |
| M100 | `equipment/eq01/state/ready` | true |
| M101 | `equipment/eq01/state/busy` | false |

```json
{
  "value": 25.3,
  "unit": "°C",
  "quality": "Good",
  "sourceTime": null,
  "collectedAt": "2026-12-12T01:00:00.050Z"
}
```

### C# で受信値を読み取る · SubscribeAsync

.NET 10 コンソールアプリに NuGet パッケージ `SpiralLab.RealLink2` を追加します。

接続先は `127.0.0.1:1883` です。 `TryRead` はローカルキャッシュを参照します。

初回受信を最大 10 秒待ち、`quality` が `Good` で `value` が null でない場合のみ値を使います。

```csharp
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-melsec" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/temperature";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} °C");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## melsec.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
Melsec,D101,UInt16,equipment/eq01/state/count,1,0,pcs
Melsec,D102,UInt32,equipment/eq01/state/totalCount,,,pcs
Melsec,D104,Float,equipment/eq01/state/axisPosition,,,mm
Melsec,M100,Bit,equipment/eq01/state/ready,,,
Melsec,M101,Bit,equipment/eq01/state/busy,,,
```

### ASCII · D150

```csv
Melsec,D150,Ascii8,equipment/eq01/state/partId,,,
```

ASCII → `"PART-1"` · 0xFF → BadEncoding / null

### X · Y · B · W (HEX) · D · SD · R · TN · CN

コロンの後は値の数です。倍率とオフセットは要素ごとに適用します。ドットの後はワードのビット番号です。

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,X1A:8,Bit,equipment/eq01/state/inputs,,,
Melsec,D100.3,Bit,equipment/eq01/state/flag,,,
Melsec,W20:4,Int16,equipment/eq01/state/positions,0.01,0,mm
Melsec,TN1,UInt16,equipment/eq01/state/timer,,,
```

[値が変わったときに送信する · RepublishInterval](GATEWAY.jaJP.md#republish)

## Visual Studio でデモを変更する

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。 装置に合わせて [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) の `EquipmentBehavior` クラスを変更します。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
