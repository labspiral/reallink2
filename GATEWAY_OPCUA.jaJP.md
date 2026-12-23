# OPC UA Client ゲートウェイ · OpcUaGatewayApp

[English](GATEWAY_OPCUA.md) · [한국어](GATEWAY_OPCUA.koKR.md) · [简体中文](GATEWAY_OPCUA.zhCN.md) · **日本語** · [Deutsch](GATEWAY_OPCUA.deDE.md) · [Tiếng Việt](GATEWAY_OPCUA.viVN.md) · [Español](GATEWAY_OPCUA.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)

OPC UA → OpcUaGatewayApp → MQTT

[![i=2258 → equipment/eq01/state/serverTime](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

装置の値を一つ読み、画面に表示します。ゲートウェイは装置と MQTT の間でデータを変換します。CSV の 1 行で装置のアドレスとトピックを組にします。

| 装置のアドレス | MQTT トピック | 例 |
| --- | --- | --- |
| `i=2258` | `equipment/eq01/state/serverTime` | `2026-12-12T01:00:00Z` |

1. 上の CSV を開きます。表のアドレスを探してトピック名を確認します。
2. RealLink2 ブローカー のテストクライアントで表のトピックを購読します。シミュレーターか試験機でゲートウェイを起動します。
3. `value` が読み取った値です。`quality` が悪いときは値を使いません。このトピックに送信しても装置の値は変わりません。

## プロジェクト設定

1. RealLink2 Launcher でプロジェクトを選び、**ゲートウェイ → OPC UA Client → マッピング** を開きます。
   - マッピングが空の場合は **例を挿入** を選び、アドレスとトピックを確認してインスタンスのフォルダーに `opcua.csv` を保存します。
2. [opcua.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.json) で MQTT ブローカーと `OpcEndpoint`, `OpcSecurity`, `Interval` を設定します。
3. NodeId または ExpandedNodeId の型は Auto にします。
   - 名前空間の番号が変わる場合は `nsu=urn:plant;s=Chamber.Temperature` を使います。
   - URI はセッション開始時に解決されます。
   - ローカルのサンプルは隔離試験用にセキュリティを無効にしています。
   - Launcher の新規プロジェクトでは署名と暗号化が既定です。
   - 証明書を確認し、プロジェクトの `pki` で信頼を設定します。

まず `--check` でファイルを確認します。次のコマンドは試験装置に接続します。登録済みのモジュールはランチャーで起動、停止します。

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\OpcUa"
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project"
```

## MQTT トピック

RealLink2 ブローカー で **新規クライアント → 接続** を選び、`equipment/eq01/state/serverTime` を入力して **購読** を押します。

`state` 直下の全トピックには `equipment/eq01/state/+` を使います。

読み取り専用のため、これらのトピックに発行しても機器の値は変わりません。

| アドレス | 購読トピック | 値の例または型 |
| --- | --- | --- |
| i=2258 | `equipment/eq01/state/serverTime` | UTC |
| i=2257 | `equipment/eq01/state/startTime` | UTC |
| i=2261 | `equipment/eq01/state/productName` | String |
| i=2264 | `equipment/eq01/state/softwareVersion` | String |
| i=2265 | `equipment/eq01/state/buildNumber` | String |

```json
{
  "value": "2026-12-12T01:00:00Z",
  "unit": "",
  "quality": "Good",
  "sourceTime": "2026-12-12T01:00:00Z",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-opcua" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/serverTime";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine(value.GetDateTime().ToString("O"));
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

### OPC UA · StatusCode

名前空間が見つからないノードには `BadNodeIdUnknown`、初回受信前には `BadWaitingForInitialData` が表示されます。

品質が不良または不確実な値と未対応の配列は null です。

購読が正常な間は Interval ごとに最新値を再発行します。

## opcua.csv

OPC UA ゲートウェイは読み取り専用クライアントです。

Address は装置アドレス、NodeId はサーバーの実際のノードです。

Length は 1 が単一値、10 が要素数 10 の配列、空欄が自動判定です。

DataType で型を確認し、DisplayName に表示名を指定します。

不一致の場合は null と BadLength または BadTypeMismatch を返します。

権限はサーバーが決定します。

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,i=2258,DateTime,equipment/eq01/state/serverTime,,,,i=2258,1,serverTime
OpcUa,i=2257,DateTime,equipment/eq01/state/startTime,,,,i=2257,1,startTime
OpcUa,i=2261,String,equipment/eq01/state/productName,,,,i=2261,1,productName
OpcUa,i=2264,String,equipment/eq01/state/softwareVersion,,,,i=2264,1,softwareVersion
OpcUa,i=2265,String,equipment/eq01/state/buildNumber,,,,i=2265,1,buildNumber
```

[opcua-nodes.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua-nodes.csv) · D, M, X, Y, L, B, F, T, TC, C, CC, S, Z, E, R

```csv
Adapter,Address,DataType,Topic,Scale,Offset,Unit,NodeId,Length,DisplayName
OpcUa,D100,Int16,equipment/eq01/state/LineSpeed,,,,ns=2;s=D100,10,LineSpeed
OpcUa,D110,UInt16,equipment/eq01/state/Status,,,,ns=2;s=D110,1,Status
OpcUa,M10,Bool,equipment/eq01/state/ManualMode,,,,ns=2;s=M10,1,ManualMode
OpcUa,X1A,Bool,equipment/eq01/state/Input1,,,,ns=2;s=X1A,1,Input1
```

`ns=2;s=D100` → `Int16[10]` → `equipment/eq01/state/LineSpeed`

`BadLength` / `BadTypeMismatch` → `{"value":null}`

元の時刻が `MaxAge` を超えると `BadOutOfDate` になります。0 は無効です。 · [OPC UA Server](GATEWAY_OPCUASERVER.jaJP.md)

[値が変わったときに送信する · RepublishInterval](GATEWAY.jaJP.md#republish)

## Visual Studio でデモを変更する

F5 でローカルの JSON と CSV を使用してゲートウェイモジュールを起動します。

接続先を先に確認してください。

オフライン検査には `--check` を指定します。 装置に合わせて [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) の `EquipmentBehavior` クラスを変更します。

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
