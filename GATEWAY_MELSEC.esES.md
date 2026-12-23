# Pasarela MELSEC · MelsecGatewayApp

[English](GATEWAY_MELSEC.md) · [한국어](GATEWAY_MELSEC.koKR.md) · [简体中文](GATEWAY_MELSEC.zhCN.md) · [日本語](GATEWAY_MELSEC.jaJP.md) · [Deutsch](GATEWAY_MELSEC.deDE.md) · [Tiếng Việt](GATEWAY_MELSEC.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs)

MELSEC → MelsecGatewayApp → MQTT

[![D100 × 0.1 → equipment/eq01/state/temperature](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)](https://github.com/user-attachments/assets/abcaf943-be08-4487-bbc8-8fb3125c6854)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

Lea un valor del equipo y muéstrelo en pantalla. La pasarela traduce los datos entre el equipo y MQTT. Cada fila del CSV asocia una dirección del equipo con un tema.

| Dirección del equipo | Tema MQTT | Ejemplo |
| --- | --- | --- |
| `D100` | `equipment/eq01/state/temperature` | `25.3 °C` |

1. Abra el CSV del enlace superior. Busque la dirección de la tabla y compare los nombres del tema.
2. Conecte un cliente de prueba en RealLink2 Broker y suscríbase al tema de la tabla. Inicie la pasarela con un simulador o un equipo de prueba.
3. Lea `value` y revise `quality`. Si la calidad es mala, descarte la lectura. Publicar en este tema no cambia el valor del equipo.

## Configuración del proyecto

1. Seleccione el proyecto en RealLink2 Launcher y abra **Pasarelas → MELSEC → Mapeo**. Si la tabla está vacía, elija **Insertar ejemplos**. Revise las direcciones y los temas y guarde `melsec.csv` en la carpeta de la instancia.
2. Configure el bróker MQTT y los campos `Plc`, `PlcPort`, `Interval` en [melsec.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/melsec.json).
3. Use el puerto SLMP 3E binario del PLC (por ejemplo, 5000). D admite Int16, UInt16, Int32, UInt32, Int64, UInt64, Float y Double en orden little-endian. M utiliza Bit. Cada solicitud lee hasta 480 puntos consecutivos. Un error como `SlmpC051` asigna null solo al bloque afectado. La lectura de los demás bloques continúa. Si se pierde la conexión, la pasarela vuelve a conectarse.

Comprueba los archivos con `--check`. El segundo comando conecta el equipo de prueba. Usa Launcher para iniciar y detener los módulos registrados.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Melsec"
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/MelsecGatewayApp -- "$project"
```

## Temas MQTT

En RealLink2 Broker, elija **Nuevo cliente → Conectar**.

Introduzca `equipment/eq01/state/temperature` y seleccione **Suscribirse**.

Use `equipment/eq01/state/+` para suscribirse a todos los temas del nivel siguiente a `state`.

La pasarela es de solo lectura.

Publicar en estos temas no modifica el equipo.

| Dirección | Tema de suscripción | Ejemplo o tipo |
| --- | --- | --- |
| D100 | `equipment/eq01/state/temperature` | 25.3 °C |
| D101 | `equipment/eq01/state/count` | 42 pcs |
| D102–D103 | `equipment/eq01/state/totalCount` | 65540 pcs |
| D104–D105 | `equipment/eq01/state/axisPosition` | 1.5 mm |
| M100 | `equipment/eq01/state/ready` | true |
| M101 | `equipment/eq01/state/busy` | false |

```json
{
  "value": 25.3,
  "unit": "°C",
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

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-melsec" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
const string topic = "equipment/eq01/state/temperature";
await client.ConnectAsync(timeout.Token);
await client.SubscribeAsync(topic, cancellationToken: timeout.Token);

TopicValue sample;
while (!client.TryRead(topic, out sample))
    await Task.Delay(50, timeout.Token);

using var json = JsonDocument.Parse(sample.Text);
var state = json.RootElement;
var value = state.GetProperty("value");
if (state.GetProperty("quality").GetString() == "Good" && value.ValueKind != JsonValueKind.Null)
    Console.WriteLine($"{value.GetDouble()} °C");
else
    Console.WriteLine(state.GetProperty("quality").GetString());
```

## melsec.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,D100,Int16,equipment/eq01/state/temperature,0.1,0,°C
Melsec,D101,UInt16,equipment/eq01/state/count,1,0,pcs
Melsec,D102,UInt32,equipment/eq01/state/totalCount,,,pcs
Melsec,D104,Float,equipment/eq01/state/axisPosition,,,mm
Melsec,M100,Bit,equipment/eq01/state/ready,,,
Melsec,M101,Bit,equipment/eq01/state/busy,,,
```

### ASCII · D150

```csv
Melsec,D150,Ascii8,equipment/eq01/state/partId,,,
```

ASCII → `"PART-1"` · 0xFF → BadEncoding / null

### X · Y · B · W (HEX) · D · SD · R · TN · CN

Los dos puntos indican la cantidad de valores. La escala y el desplazamiento se aplican a cada elemento. El punto selecciona un bit de la palabra.

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Melsec,X1A:8,Bit,equipment/eq01/state/inputs,,,
Melsec,D100.3,Bit,equipment/eq01/state/flag,,,
Melsec,W20:4,Int16,equipment/eq01/state/positions,0.01,0,mm
Melsec,TN1,UInt16,equipment/eq01/state/timer,,,
```

[Enviar los cambios al detectarlos · RepublishInterval](GATEWAY.esES.md#republish)

## Personalizar el ejemplo en Visual Studio

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión. Adapte la clase `EquipmentBehavior` de [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/MelsecGatewayApp/Program.cs) a su equipo.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
