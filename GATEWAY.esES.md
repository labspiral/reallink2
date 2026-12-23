# RealLink2 · Pasarelas

[English](GATEWAY.md) · [한국어](GATEWAY.koKR.md) · [简体中文](GATEWAY.zhCN.md) · [日本語](GATEWAY.jaJP.md) · [Deutsch](GATEWAY.deDE.md) · [Tiếng Việt](GATEWAY.viVN.md) · **Español**

[README](README.esES.md) · [Launcher](LAUNCHER.esES.md#gateway-settings) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway/)

Conecte PLC y sistemas de fábrica mediante pasarelas integradas o personalizadas.

## ¿Qué necesita el host de fábrica?

Usa [SECS/GEM](GATEWAY_SECSGEM.esES.md) para enviar valores de estado, eventos y alarmas. Elige [GEM300](GATEWAY_GEM300.esES.md) si el host también debe verificar las ranuras del portador, ordenar trabajos y seguir cada oblea hasta su regreso.

Pasarela integrada · [`GATEWAY_GEM300.esES.md`](GATEWAY_GEM300.esES.md) · [gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

## Leer la temperatura de un PLC

1. Inicie Broker. En Launcher abra **Pasarelas → Añadir pasarela** y elija MELSEC y **Integrada**. Escriba `PLC01` y la dirección del PLC de prueba.
2. Asigne `D100` al tema `equipment/eq01/state/temperature` en el CSV. Con un factor de `0.1`, el valor `253` equivale a `25,3 °C`.
3. Suscríbase al tema en el cliente de prueba de Broker e inicie `PLC01`. Revise `value` y `quality`.

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
```

`projects/default/gateways/PLC01/melsec.json` · [melsec.csv](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv)

Cada ID tiene su propia configuración y asignación. Guarde y reinicie el módulo modificado.

## Elegir un adaptador

| Pasarelas | MQTT | .NET |
| --- | --- | --- |
| [Mitsubishi MELSEC](GATEWAY_MELSEC.esES.md) | D100 → MQTT | [MelsecGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) |
| [Modbus TCP](GATEWAY_MODBUS.esES.md) | HR → MQTT | [ModbusGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) |
| [Beckhoff TwinCAT ADS](GATEWAY_ADS.esES.md) | AMS/TCP → MQTT | [AdsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/AdsGatewayApp/Program.cs) |
| [Siemens S7](GATEWAY_S7.esES.md) | DB / I / Q / M → MQTT | [S7GatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) |
| [Omron FINS/TCP](GATEWAY_FINS.esES.md) | DM / CIO → MQTT | [FinsGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) |
| [OPC UA Client](GATEWAY_OPCUA.esES.md) | OPC UA → MQTT | [OpcUaGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) |
| [OPC UA Server](GATEWAY_OPCUASERVER.esES.md) | MQTT → OPC UA · OPC UA → MQTT | [OpcUaServerGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) |
| [SECS/GEM](GATEWAY_SECSGEM.esES.md) | MQTT ↔ HSMS (Passive) | [SecsGemGatewayApp](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) |
| [GEM300](GATEWAY_GEM300.esES.md) | FOUP · PJ · CJ ↔ HSMS | [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) |

<a id="republish"></a>

## Enviar los cambios al detectarlos

Para MELSEC, Modbus TCP, ADS, S7, FINS y el cliente OPC UA, configure `Interval` en `00:00:00.100` y `RepublishInterval` en `00:00:05`. Se lee cada 100 ms y se publican los cambios de valor o calidad en esa lectura. Si no hay cambios, se repite el valor tras cinco segundos. Con 0 se envía cada muestra. El intervalo debe estar entre el período de lectura y un día y ser menor que el plazo de caducidad del receptor.

```json
{"Interval":"00:00:00.100","RepublishInterval":"00:00:05"}
```

## Personalizar la pasarela

Abra el proyecto de la pasarela por separado. NuGet incluye el paquete del cliente. Adapte `EquipmentBehavior.CreatePayload` en el ejemplo, publique el EXE y seleccione **EXE propio** en Launcher.

```csharp
await GatewayDemo.RunAsync(GatewayKind.Melsec, new EquipmentBehavior(), args);
```
