# Omron FINS/TCP ゲートウェイ · FinsGatewayApp

[English](GATEWAY_FINS.md) · [한국어](GATEWAY_FINS.koKR.md) · [简体中文](GATEWAY_FINS.zhCN.md) · **日本語** · [Deutsch](GATEWAY_FINS.deDE.md) · [Tiếng Việt](GATEWAY_FINS.viVN.md) · [Español](GATEWAY_FINS.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs)

Omron FINS/TCP → FinsGatewayApp → MQTT

[![D101 → equipment/eq01/state/fins/speed](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

装置の値を一つ読み、画面に表示します。ゲートウェイは装置と MQTT の間でデータを変換します。CSV の 1 行で装置のアドレスとトピックを組にします。

| 装置のアドレス | MQTT トピック | 例 |
| --- | --- | --- |
| `D101` | `equipment/eq01/state/fins/speed` | `12.5 mm/s` |

1. 上の CSV を開きます。表のアドレスを探してトピック名を確認します。
2. RealLink2 ブローカー のテストクライアントで表のトピックを購読します。シミュレーターか試験機でゲートウェイを起動します。
3. `value` が読み取った値です。`quality` が悪いときは値を使いません。このトピックに送信しても装置の値は変わりません。

## プロジェクト設定

1. RealLink2 Launcher でプロジェクトを選び、**ゲートウェイ → Omron FINS/TCP → マッピング** を開きます。
   - マッピングが空の場合は **例を挿入** を選び、アドレスとトピックを確認してインスタンスのフォルダーに `fins.csv` を保存します。
2. [fins.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.json) で MQTT ブローカーと `Interval`, `Host`, `Port`, `SourceNode`, `DestinationUnit` を設定します。
3. ノード 0 は自動割り当て、ユニット 0 は CPU です。
   - ローカル FINS/TCP 読み取り専用です。 D、CIO、W、H、A のオフセットはワード単位で、ビットは 0～15 です。
   - FloatSwap は下位ワードから読みます。
   - 1 回の上限は 500 ワードで、UDP は対象外です。 [Omron W421](https://www.omron-ap.com/data_pdf/mnu/w421-e1-04_cs1w_cj1w-etn21.pdf?id=1992#page=199) · [W342](https://assets.omron.eu/downloads/manual/en/v6/w342_cs_cj_cp_nsj_communications_commands_reference_manual_en.pdf#page=198)

`projects/RealLink1/gateways/Fins/fins.json`

```json
{
  "ClientId": "Fins",
  "Broker": "127.0.0.1",
  "BrokerPort": 1883,
  "IsUseSharedMemory": false,
  "SharedMemoryName": "reallink2",
  "Interval": "00:00:00.500",
  "Host": "127.0.0.1",
  "Port": 9600,
  "SourceNode": 0,
  "DestinationUnit": 0
}
```

## fins.csv → MQTT

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Fins,D100,Int16,equipment/eq01/state/fins/temperature,0.1,0,C
Fins,D101,FloatSwap,equipment/eq01/state/fins/speed,,,mm/s
Fins,D103:3,UInt16,equipment/eq01/state/fins/counts,,,pcs
Fins,CIO10.1,Bit,equipment/eq01/state/fins/ready,,,
Fins,W20.15,Bit,equipment/eq01/state/fins/active,,,
Fins,H30,UInt16,equipment/eq01/state/fins/held,,,
Fins,A40,UInt16,equipment/eq01/state/fins/status,,,
```

起動前に `equipment/eq01/state/fins/#` を購読します。模擬機では `D101` の値が `equipment/eq01/state/fins/speed` に 12.5 mm/s として届きます。JSON の以下の項目を確認します。

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

読み取り失敗時は値が null になり、quality に原因が表示されます。

切断後は 2 秒ごとに再接続します。

Good でも collectedAt で鮮度を確認してください。

## FinsGatewayApp

まず `--check` でファイルを確認します。次のコマンドは試験装置に接続します。登録済みのモジュールはランチャーで起動、停止します。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Fins"
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project"
```

模擬機で検証しています。導入前に試験用 PLC でアドレス、型、通信負荷を確認してください。

[値が変わったときに送信する · RepublishInterval](GATEWAY.jaJP.md#republish)

## Visual Studio でデモを変更する

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。 装置に合わせて [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) の `EquipmentBehavior` クラスを変更します。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
