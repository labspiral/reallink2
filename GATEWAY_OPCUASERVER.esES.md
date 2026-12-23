# Pasarela OPC UA Server · OpcUaServerGatewayApp

[English](GATEWAY_OPCUASERVER.md) · [한국어](GATEWAY_OPCUASERVER.koKR.md) · [简体中文](GATEWAY_OPCUASERVER.zhCN.md) · [日本語](GATEWAY_OPCUASERVER.jaJP.md) · [Deutsch](GATEWAY_OPCUASERVER.deDE.md) · [Tiếng Việt](GATEWAY_OPCUASERVER.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaServerGatewayApp/Program.cs) · [JSON](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcuaserver.json) · [OPC UA Client](GATEWAY_OPCUA.esES.md)

MQTT → OpcValue → OPC UA · OpcCommand → MQTT

[![equipment/eq01/state/temperature → OpcValue → Chamber.Temperature](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)](https://github.com/user-attachments/assets/b8c31ed8-b47d-48d6-8232-5e3fe8ca119e)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

Muestre una temperatura de MQTT en un cliente OPC UA. Inicie la pasarela de servidor. Envíe el JSON siguiente a `equipment/eq01/state/temperature` con Retain desactivado. Lea `Chamber.Temperature` en el cliente OPC UA. Debería ver `25.3`.

```json
{"value":25.3,"quality":"Good"}
```

Cree una instancia de **OPC UA Server** en Launcher y conéctese a `opc.tcp://HOST:4841/RealLink2`.

Verifique ambos certificados antes de confiar en ellos.

El servidor usa `server-pki`.

Por defecto se usa SignAndEncrypt con usuarios anónimos.

Restrinja el acceso por red.

`projects/RealLink1/gateways/OpcUaServer/` · `opcuaserver.json` · `opcuaserver.csv`

```powershell
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- --check
dotnet run -f net9.0 --project gateway/OpcUaServerGatewayApp -- .\projects\RealLink1\gateways\OpcUaServer
```

## OpcValue

Publique sin Retain. Lea el nodo o suscríbase a él en **Objects → RealLink2**. Los valores ausentes, incorrectos o caducados indican mala calidad. El plazo predeterminado es de 30 segundos.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
OpcValue,Chamber.Temperature,Double,equipment/eq01/state/temperature,,,degC
```

`equipment/eq01/state/temperature` → `{"value":25.3,"quality":"Good"}` → `nsu=urn:spirallab:reallink2:equipment;s=Chamber.Temperature`

`EquipmentBehavior.NormalizeInput` · `equipment/eq01/state/ready` · `ON` → `true` · `OFF` → `false`

Publique `[1,2,3]` sin retención. Lea `Line.Speed` como una matriz de tres valores Double. Una longitud incorrecta devuelve `BadTypeMismatch`. La siguiente matriz válida recupera el valor. `OpcCommand` solo acepta escalares.

```csv
OpcValue,Line.Speed:3,Double,equipment/eq01/test/speed,,,mm/s
```

## OpcCommand

La escritura de comandos está desactivada inicialmente.

Active el cifrado y `AllowCommands` y quite el comentario de la fila CSV.

La escritura encola un comando con QoS 0 sin Retain.

Confirme la ejecución en un tema de resultado independiente.

```csv
OpcCommand,Recipe.Request,String,equipment/eq01/request/recipe,,,
```

`Recipe.Request` ← `R42` → `equipment/eq01/request/recipe` · `{"value":"R42"}`
