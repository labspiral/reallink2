# OPC UA Server ゲートウェイ · OpcUaServerGatewayApp

[English](GATEWAY_OPCUASERVER.md) · [한국어](GATEWAY_OPCUASERVER.koKR.md) · [简体中文](GATEWAY_OPCUASERVER.zhCN.md) · **日本語** · [Deutsch](GATEWAY_OPCUASERVER.deDE.md) · [Tiếng Việt](GATEWAY_OPCUASERVER.viVN.md) · [Español](GATEWAY_OPCUASERVER.esES.md)

[ゲートウェイ概要](LAUNCHER.jaJP.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.jaJP.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## まずはここから

RealLink2 ブローカーを起動します。ブローカーがアプリ間でメッセージを届けます。

> 接続せずに設定を確認するには `--check` を使います。起動前に試験機のアドレスを確認してください。

MQTT の温度を OPC UA クライアントで表示します。

サーバーゲートウェイを起動します。

Retain をオフにし、下の JSON を `equipment/eq01/state/temperature` に送ります。

OPC UA で `Chamber.Temperature` を読むと `25.3` が表示されます。

```json
{"value":25.3,"quality":"Good"}
```

ランチャーで **OPC UA Server** を追加し、`opc.tcp://HOST:4841/RealLink2` に接続します。

相手の証明書を確認してから信頼します。

サーバーの証明書は `server-pki` にあります。

既定は SignAndEncrypt と匿名ユーザーです。

アクセスを制限したネットワークで使用します。

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

Retain を無効にして発行します。

**Objects → RealLink2** 配下のノードを読み取るか購読します。

未受信、形式不正、期限切れは品質エラーです。

有効期間は既定で 30 秒です。

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

保持なしで `[1,2,3]` を送ると、`Line.Speed` は倍精度の 3 要素の配列になります。長さが違うと `BadTypeMismatch` になり、正しい配列で復旧します。`OpcCommand` は単一の値のみです。

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

コマンド書き込みは既定で無効です。

暗号化と `AllowCommands` を有効にし、CSV のコメントを外します。

書き込みは QoS 0、Retain なしでキューに入ります。

装置の処理結果は別のトピックで確認します。

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
