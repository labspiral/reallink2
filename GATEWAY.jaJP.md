# RealLink2 · ゲートウェイ

[English](GATEWAY.md) · [한국어](GATEWAY.koKR.md) · [简体中文](GATEWAY.zhCN.md) · **日本語** · [Deutsch](GATEWAY.deDE.md) · [Tiếng Việt](GATEWAY.viVN.md) · [Español](GATEWAY.esES.md)

[README](README.jaJP.md) · [Launcher](LAUNCHER.jaJP.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

標準または独自のゲートウェイで PLC や工場ホストと接続できます。

## 工場ホストで何を管理しますか？

装置の状態値、イベント、アラームを報告するときは [SECS/GEM](GATEWAY_SECSGEM.jaJP.md) を選びます。ホストでキャリアのスロットを照合し、ジョブの順序を決め、各ウェーハが元のスロットに戻るまで追跡する場合は [GEM300](GATEWAY_GEM300.jaJP.md) を使います。

内蔵ゲートウェイ · [`GATEWAY_GEM300.jaJP.md`](GATEWAY_GEM300.jaJP.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## PLC から温度を読む

1. Broker を起動し、Launcher の **ゲートウェイ → ゲートウェイを追加** で MELSEC と **組み込み** を選びます。ID を `PLC01` とし、テスト用 PLC のアドレスを入力します。
2. CSV で `D100` を `equipment/eq01/state/temperature` に割り当てます。倍率が `0.1` のとき、元の値 `253` は `25.3 °C` です。
3. Broker のテストクライアントでトピックを購読し、`PLC01` を起動します。`value` と `quality` を確認します。

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

設定とマッピングは ID ごとに保存されます。保存後に該当モジュールを再起動します。

## 接続方式を選ぶ

| ゲートウェイ | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.jaJP.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.jaJP.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.jaJP.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.jaJP.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.jaJP.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.jaJP.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.jaJP.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.jaJP.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.jaJP.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## 値が変わったときに送信する

MELSEC、Modbus TCP、ADS、S7、FINS、OPC UA クライアントで `Interval` を `00:00:00.100`、`RepublishInterval` を `00:00:05` にします。100 ms ごとに読み、値や品質が変わればその時点で送ります。同じ値は 5 秒経過後に再送します。0 は毎回送信します。読取間隔以上、1 日以内で受信側の有効期限より短く設定します。

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## 機能を拡張する

ゲートウェイのプロジェクトを個別に開きます。クライアント SDK も同時に復元されます。例の `EquipmentBehavior.CreatePayload` を変更して EXE を発行し、Launcher で **カスタム EXE** を選びます。

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
