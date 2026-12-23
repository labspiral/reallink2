# Pasarela Siemens S7 · S7GatewayApp

[English](GATEWAY_S7.md) · [한국어](GATEWAY_S7.koKR.md) · [简体中文](GATEWAY_S7.zhCN.md) · [日本語](GATEWAY_S7.jaJP.md) · [Deutsch](GATEWAY_S7.deDE.md) · [Tiếng Việt](GATEWAY_S7.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs)

Siemens S7 → S7GatewayApp → MQTT

[![DB1.DBD2 → equipment/eq01/state/s7/speed](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)](https://github.com/user-attachments/assets/6b7b8471-6037-44c4-b771-370981318846)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

Lea un valor del equipo y muéstrelo en pantalla. La pasarela traduce los datos entre el equipo y MQTT. Cada fila del CSV asocia una dirección del equipo con un tema.

| Dirección del equipo | Tema MQTT | Ejemplo |
| --- | --- | --- |
| `DB1.DBD2` | `equipment/eq01/state/s7/speed` | `12.5 mm/s` |

1. Abra el CSV del enlace superior. Busque la dirección de la tabla y compare los nombres del tema.
2. Conecte un cliente de prueba en RealLink2 Broker y suscríbase al tema de la tabla. Inicie la pasarela con un simulador o un equipo de prueba.
3. Lea `value` y revise `quality`. Si la calidad es mala, descarte la lectura. Publicar en este tema no cambia el valor del equipo.

## Configuración del proyecto

1. Seleccione el proyecto en RealLink2 Launcher y abra **Pasarelas → Siemens S7 → Mapeo**. Si la tabla está vacía, elija **Insertar ejemplos**. Revise las direcciones y los temas y guarde `s7.csv` en la carpeta de la instancia.
2. Configure el bróker MQTT y los campos `Interval`, `Host`, `Port`, `Rack`, `Slot`, `ConnectionType` en [s7.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/s7.json).
3. Lee los DB accesibles sin optimizar por dirección absoluta. 1 = PG, 2 = OP, 3 = S7 básica. DB, I, Q y M usan desplazamientos en bytes y bits de 0 a 7. Se leen hasta 200 bytes por petición. Verifique los permisos de la CPU, el bastidor y la ranura. [Siemens S7](https://docs.tia.siemens.cloud/r/simatic_s7_1200_manual_collection_enus_20/communication/s7-communication/get-and-put-read-and-write-from-a-remote-cpu)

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

Suscríbase a `equipment/eq01/state/s7/#` antes de iniciar el módulo. En la simulación, `DB1.DBD2` se publica en `equipment/eq01/state/s7/speed` con 12,5 mm/s. Compruebe estos campos JSON.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Si falla la lectura, el valor es null y quality indica la causa. Al perder la conexión se reintenta cada dos segundos. Compruebe collectedAt incluso si la calidad es Good.

## S7GatewayApp

Comprueba los archivos con `--check`. El segundo comando conecta el equipo de prueba. Usa Launcher para iniciar y detener los módulos registrados.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\S7"
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/S7GatewayApp -- "$project"
```

Solo se ha probado con simuladores. Verifique direcciones, tipos y carga de sondeo en un PLC de prueba antes del despliegue.

Use una dirección de byte para `Int64`, `UInt64` y `Double` de 64 bits. Esta fila lee ocho bytes a partir del byte 8 en orden big-endian.

```csv
S7,DB1.DBB8,Double,equipment/eq01/state/s7/power,,,W
```

[Enviar los cambios al detectarlos · RepublishInterval](GATEWAY.esES.md#republish)

## Personalizar el ejemplo en Visual Studio

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión. Adapte la clase `EquipmentBehavior` de [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/S7GatewayApp/Program.cs) a su equipo.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
