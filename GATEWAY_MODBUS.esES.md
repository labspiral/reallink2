# Pasarela Modbus TCP · ModbusGatewayApp

[English](GATEWAY_MODBUS.md) · [한국어](GATEWAY_MODBUS.koKR.md) · [简体中文](GATEWAY_MODBUS.zhCN.md) · [日本語](GATEWAY_MODBUS.jaJP.md) · [Deutsch](GATEWAY_MODBUS.deDE.md) · [Tiếng Việt](GATEWAY_MODBUS.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs)

Modbus TCP → ModbusGatewayApp → MQTT

[![HR0 × 0.01 → equipment/eq01/state/pressure](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)](https://github.com/user-attachments/assets/5b8e98de-b26b-4da1-a5f2-e4fb446a7735)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

Lea un valor del equipo y muéstrelo en pantalla. La pasarela traduce los datos entre el equipo y MQTT. Cada fila del CSV asocia una dirección del equipo con un tema.

| Dirección del equipo | Tema MQTT | Ejemplo |
| --- | --- | --- |
| `HR0` | `equipment/eq01/state/pressure` | `1.25 bar` |

1. Abra el CSV del enlace superior. Busque la dirección de la tabla y compare los nombres del tema.
2. Conecte un cliente de prueba en RealLink2 Broker y suscríbase al tema de la tabla. Inicie la pasarela con un simulador o un equipo de prueba.
3. Lea `value` y revise `quality`. Si la calidad es mala, descarte la lectura. Publicar en este tema no cambia el valor del equipo.

## Configuración del proyecto

1. Seleccione el proyecto en RealLink2 Launcher y abra **Pasarelas → Modbus TCP → Mapeo**. Si la tabla está vacía, elija **Insertar ejemplos**. Revise las direcciones y los temas y guarde `modbus.csv` en la carpeta de la instancia.
2. Configure el bróker MQTT y los campos `Modbus`, `ModbusPort`, `UnitId`, `Interval` en [modbus.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/modbus.json).
3. Las direcciones empiezan en 0. El puerto predeterminado es 502 y UnitId es 1. C y DI usan FC01 y FC02 para leer hasta 2.000 bits. HR e IR usan FC03 y FC04 para leer hasta 125 palabras. HR16 y HR16.0 comparten una lectura. El bit 0 es el menos significativo. Suscríbase también a `equipment/eq01/alarm/vacuum` para recibir HR16.15.

Comprueba los archivos con `--check`. El segundo comando conecta el equipo de prueba. Usa Launcher para iniciar y detener los módulos registrados.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Modbus"
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/ModbusGatewayApp -- "$project"
```

## Temas MQTT

En RealLink2 Broker, elija **Nuevo cliente → Conectar**.

Introduzca `equipment/eq01/state/pressure` y seleccione **Suscribirse**.

Use `equipment/eq01/state/+` para suscribirse a todos los temas del nivel siguiente a `state`.

La pasarela es de solo lectura.

Publicar en estos temas no modifica el equipo.

| Dirección | Tema de suscripción | Ejemplo o tipo |
| --- | --- | --- |
| HR0 | `equipment/eq01/state/pressure` | 1.25 bar |
| HR12–HR15 | `equipment/eq01/state/lotId` | LOT-1001 |
| HR16 | `equipment/eq01/state/statusWord` | 1 |
| HR16.0 | `equipment/eq01/state/doorClosed` | true |
| HR16.15 | `equipment/eq01/alarm/vacuum` | false |
| IR20–IR21 | `equipment/eq01/state/flow` | 1.5 L/min |
| C0 | `equipment/eq01/state/running` | true |
| DI1 | `equipment/eq01/state/contact` | false |

```json
{
  "value": 1.25,
  "unit": "bar",
  "quality": "Good",
  "sourceTime": null,
  "collectedAt": "2026-12-12T01:00:00.050Z"
}
```

### Leer una muestra en C# · SubscribeAsync

Añada el paquete NuGet `SpiralLab.RealLink2` a una aplicación de consola .NET 10.

El ejemplo se conecta a `127.0.0.1:1883`.

`TryRead` lee la caché local.

Espere hasta diez segundos para recibir la primera muestra.

Use el valor solo si `quality` es `Good` y `value` es distinto de null.

```csharp
using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-modbus" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/pressure";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} bar");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## Modbus TCP · FC01–04

El orden de bytes también se aplica a números de cuatro palabras.

Los enteros de 16 bits solo admiten ByteSwap.

La longitud ASCII se mide en caracteres.

Se eliminan los espacios y NUL finales.

Para conservar los enteros de 64 bits, deje Scale y Offset vacíos y use un lector JSON que preserve los enteros.

Las excepciones como `ModbusException2` solo afectan al bloque con error.

| 16 bits | 32 bits | 64 bits | ASCII |
| --- | --- | --- | --- |
| Int16, UInt16 | Int32, UInt32, Float | Int64, UInt64, Double | Ascii4, Ascii8, Ascii16, Ascii32 |

| Float | FloatSwap | FloatByteSwap | FloatReverse |
| --- | --- | --- | --- |
| ABCD | CDAB | BADC | DCBA |

[Referencias · Modbus](https://www.modbus.org/docs/Modbus_Application_Protocol_V1_1b3.pdf)

## modbus.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR0,UInt16,equipment/eq01/state/pressure,0.01,0,bar
Modbus,HR1,Int16,equipment/eq01/state/offset,0.1,-1,mm
Modbus,HR2,UInt32,equipment/eq01/state/goodCount,,,pcs
Modbus,HR4,UInt64,equipment/eq01/state/lifetime,,,cycles
Modbus,HR8,Double,equipment/eq01/state/power,,,kW
Modbus,HR12,Ascii8,equipment/eq01/state/lotId,,,
Modbus,HR16,UInt16,equipment/eq01/state/statusWord,,,
Modbus,HR16.0,Bit,equipment/eq01/state/doorClosed,,,
Modbus,HR16.15,Bit,equipment/eq01/alarm/vacuum,,,
Modbus,HR17,UInt16ByteSwap,equipment/eq01/state/station,,,
Modbus,IR20,FloatSwap,equipment/eq01/state/flow,,,L/min
Modbus,IR22,Int32,equipment/eq01/state/encoder,,,pulse
Modbus,IR24,UInt16,equipment/eq01/state/humidity,0.1,0,%
Modbus,IR24.1,Bit,equipment/eq01/state/inputFlag,,,
Modbus,C0,Bit,equipment/eq01/state/running,,,
Modbus,C1,Bit,equipment/eq01/state/paused,,,
Modbus,DI1,Bit,equipment/eq01/state/contact,,,
Modbus,DI2,Bit,equipment/eq01/state/carrierPresent,,,
```

### ASCII · HR400

```csv
Modbus,HR400,Ascii4,equipment/eq01/state/partId,,,
```

0xFF → BadEncoding / null

### C · DI · HR · IR

Los dos puntos indican la cantidad de valores. La escala y el desplazamiento se aplican a cada elemento. El punto selecciona un bit de la palabra.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Modbus,HR600:2,FloatSwap,equipment/eq01/state/flows,,,L/min
Modbus,C16:8,Bit,equipment/eq01/state/outputs,,,
Modbus,IR100:4,UInt16,equipment/eq01/state/levels,0.1,0,mm
```

[Enviar los cambios al detectarlos · RepublishInterval](GATEWAY.esES.md#republish)

## Personalizar el ejemplo en Visual Studio

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión. Adapte la clase `EquipmentBehavior` de [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/ModbusGatewayApp/Program.cs) a su equipo.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
