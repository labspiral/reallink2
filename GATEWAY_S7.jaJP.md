# Siemens S7 ゲートウェイ · S7GatewayApp

[English](GATEWAY_S7.md) · [한국어](GATEWAY_S7.koKR.md) · [简体中文](GATEWAY_S7.zhCN.md) · **日本語** · [Deutsch](GATEWAY_S7.deDE.md) · [Tiếng Việt](GATEWAY_S7.viVN.md) · [Español](GATEWAY_S7.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

装置の値を一つ読み、画面に表示します。ゲートウェイは装置と MQTT の間でデータを変換します。CSV の 1 行で装置のアドレスとトピックを組にします。

| 装置のアドレス | MQTT トピック | 例 |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. 上の CSV を開きます。表のアドレスを探してトピック名を確認します。
2. RealLink2 ブローカー のテストクライアントで表のトピックを購読します。シミュレーターか試験機でゲートウェイを起動します。
3. `value` が読み取った値です。`quality` が悪いときは値を使いません。このトピックに送信しても装置の値は変わりません。

## プロジェクト設定

1. RealLink2 Launcher でプロジェクトを選び、**ゲートウェイ → Siemens S7 → マッピング** を開きます。
   - マッピングが空の場合は **例を挿入** を選び、アドレスとトピックを確認してインスタンスのフォルダーに `s7.csv` を保存します。
2. [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json) で MQTT ブローカーと `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType` を設定します。
3. アクセス可能な非最適化 DB を絶対アドレスで読みます。
   - 1 は PG、2 は OP、3 は S7 基本接続です。 DB、I、Q、M のオフセットはバイト単位で、ビットは 0～7 です。
   - 1 回で最大 200 バイトを読み取ります。
   - CPU のアクセス権、ラックとスロットを確認してください。 [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

`projects/RealLink1/gateways/S7/s7.json`

```json
{
  "ClientId": "S7",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 102,
  "Rack": 0,
  "Slot": 1,
  "ConnectionType": 1
}
```

## s7.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
S7,DB1.DBW0,Int16,equipment/eq01/state/s7/temperature,0.1,0,C
S7,DB1.DBD2,Float,equipment/eq01/state/s7/speed,,,mm/s
S7,DB1.DBX6.1,Bit,equipment/eq01/state/s7/ready,,,
S7,DB1.DBW8:3,UInt16,equipment/eq01/state/s7/counts,,,pcs
S7,M10.3,Bit,equipment/eq01/state/s7/active,,,
S7,IB0,Byte,equipment/eq01/state/s7/input,,,
S7,QW2,UInt16,equipment/eq01/state/s7/output,,,
```

起動前に `equipment/eq01/state/s7/#` を購読します。模擬機では `DB1.DBD2` の値が `equipment/eq01/state/s7/speed` に 12.5 mm/s として届きます。JSON の以下の項目を確認します。

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

読み取り失敗時は値が null になり、quality に原因が表示されます。

切断後は 2 秒ごとに再接続します。

Good でも collectedAt で鮮度を確認してください。

## S7GatewayApp

まず `--check` でファイルを確認します。次のコマンドは試験装置に接続します。登録済みのモジュールはランチャーで起動、停止します。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

模擬機で検証しています。導入前に試験用 PLC でアドレス、型、通信負荷を確認してください。

64 ビットの `Int64`、`UInt64`、`Double` にはバイトアドレスを使います。次の例はバイト 8 から 8 バイトをビッグエンディアンで読みます。

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[値が変わったときに送信する · RepublishInterval](GATEWAY.jaJP.md#republish)

## Visual Studio でデモを変更する

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。 装置に合わせて [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) の `EquipmentBehavior` クラスを変更します。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
