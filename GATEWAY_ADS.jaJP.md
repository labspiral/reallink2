# Beckhoff TwinCAT ADS ゲートウェイ · AdsGatewayApp

[English](GATEWAY_ADS.md) · [한국어](GATEWAY_ADS.koKR.md) · [简体中文](GATEWAY_ADS.zhCN.md) · **日本語** · [Deutsch](GATEWAY_ADS.deDE.md) · [Tiếng Việt](GATEWAY_ADS.viVN.md) · [Español](GATEWAY_ADS.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs)

Beckhoff TwinCAT ADS → AdsGatewayApp → MQTT

[![MAIN.Speed → equipment/eq01/state/ads/speed](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)](https://github.com/user-attachments/assets/c251876e-d9b8-4e14-b5e0-e84b6818dbac)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

装置の値を一つ読み、画面に表示します。ゲートウェイは装置と MQTT の間でデータを変換します。CSV の 1 行で装置のアドレスとトピックを組にします。

| 装置のアドレス | MQTT トピック | 例 |
| --- | --- | --- |
| `MAIN.Speed` | `equipment/eq01/state/ads/speed` | `12.5 mm/s` |

1. 上の CSV を開きます。表のアドレスを探してトピック名を確認します。
2. RealLink2 ブローカー のテストクライアントで表のトピックを購読します。シミュレーターか試験機でゲートウェイを起動します。
3. `value` が読み取った値です。`quality` が悪いときは値を使いません。このトピックに送信しても装置の値は変わりません。

## プロジェクト設定

1. RealLink2 Launcher でプロジェクトを選び、**ゲートウェイ → Beckhoff TwinCAT ADS → マッピング** を開きます。
   - マッピングが空の場合は **例を挿入** を選び、アドレスとトピックを確認してインスタンスのフォルダーに `ads.csv` を保存します。
2. [ads.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/ads.json) で MQTT ブローカーと `Interval`, `Host`, `Port`, `TargetNetId`, `TargetPort`, `SourceNetId`, `SourcePort` を設定します。
3. PLC の経路に登録した送信元 Net ID と、インスタンスごとに異なる送信元ポートを指定します。 PLC で公開したシンボルと型を合わせます。
   - 配列名の後に要素数を付けます。
   - 通常の AMS/TCP に対応し、Secure ADS は対象外です。 [Beckhoff AMS](https://infosys.beckhoff.com/content/1033/tc3_ads_intro/115847307.html) · [ADS](https://infosys.beckhoff.com/content/1033/tcplclib_tc2_system/31084171.html)

`projects/RealLink1/gateways/Ads/ads.json`

```json
{
  "ClientId": "Ads",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 48898,
  "TargetNetId": "127.0.0.1.1.1",
  "TargetPort": 851,
  "SourceNetId": "127.0.0.2.1.1",
  "SourcePort": 32000
}
```

## ads.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Ads,MAIN.Speed,Float,equipment/eq01/state/ads/speed,,,mm/s
Ads,MAIN.Ready,Bool,equipment/eq01/state/ads/ready,,,
Ads,GVL.Count,UInt32,equipment/eq01/state/ads/count,,,pcs
Ads,GVL.Temp:3,Int16,equipment/eq01/state/ads/temperature,0.1,0,C
Ads,MAIN.Lot,Ascii8,equipment/eq01/state/ads/lot,,,
```

起動前に `equipment/eq01/state/ads/#` を購読します。模擬機では `MAIN.Speed` の値が `equipment/eq01/state/ads/speed` に 12.5 mm/s として届きます。JSON の以下の項目を確認します。

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

読み取り失敗時は値が null になり、quality に原因が表示されます。

切断後は 2 秒ごとに再接続します。

Good でも collectedAt で鮮度を確認してください。

## AdsGatewayApp

まず `--check` でファイルを確認します。次のコマンドは試験装置に接続します。登録済みのモジュールはランチャーで起動、停止します。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Ads"
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/AdsGatewayApp -- "$project"
```

模擬機で検証しています。導入前に試験用 PLC でアドレス、型、通信負荷を確認してください。

[値が変わったときに送信する · RepublishInterval](GATEWAY.jaJP.md#republish)

## Visual Studio でデモを変更する

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。 装置に合わせて [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) の `EquipmentBehavior` クラスを変更します。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
