# Pasarela Omron FINS/TCP · FinsGatewayApp

[English](GATEWAY_FINS.md) · [한국어](GATEWAY_FINS.koKR.md) · [简体中文](GATEWAY_FINS.zhCN.md) · [日本語](GATEWAY_FINS.jaJP.md) · [Deutsch](GATEWAY_FINS.deDE.md) · [Tiếng Việt](GATEWAY_FINS.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs)

Omron FINS/TCP → FinsGatewayApp → MQTT

[![D101 → equipment/eq01/state/fins/speed](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)](https://github.com/user-attachments/assets/6e57dd75-712f-43aa-90a4-edda1b70077c)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

Lea un valor del equipo y muéstrelo en pantalla. La pasarela traduce los datos entre el equipo y MQTT. Cada fila del CSV asocia una dirección del equipo con un tema.

| Dirección del equipo | Tema MQTT | Ejemplo |
| --- | --- | --- |
| `D101` | `equipment/eq01/state/fins/speed` | `12.5 mm/s` |

1. Abra el CSV del enlace superior. Busque la dirección de la tabla y compare los nombres del tema.
2. Conecte un cliente de prueba en RealLink2 Broker y suscríbase al tema de la tabla. Inicie la pasarela con un simulador o un equipo de prueba.
3. Lea `value` y revise `quality`. Si la calidad es mala, descarte la lectura. Publicar en este tema no cambia el valor del equipo.

## Configuración del proyecto

1. Seleccione el proyecto en RealLink2 Launcher y abra **Pasarelas → Omron FINS/TCP → Mapeo**. Si la tabla está vacía, elija **Insertar ejemplos**. Revise las direcciones y los temas y guarde `fins.csv` en la carpeta de la instancia.
2. Configure el bróker MQTT y los campos `Interval`, `Host`, `Port`, `SourceNode`, `DestinationUnit` en [fins.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/fins.json).
3. El nodo 0 solicita asignación automática. La unidad 0 es la CPU. Solo lectura local FINS/TCP. D, CIO, W, H y A usan desplazamientos en palabras y bits de 0 a 15. FloatSwap lee primero la palabra baja. El máximo es de 500 palabras por petición. No se admite UDP. [Omron W421](https://www.omron-ap.com/data_pdf/mnu/w421-e1-04_cs1w_cj1w-etn21.pdf?id=1992#page=199) · [W342](https://assets.omron.eu/downloads/manual/en/v6/w342_cs_cj_cp_nsj_communications_commands_reference_manual_en.pdf#page=198)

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

Suscríbase a `equipment/eq01/state/fins/#` antes de iniciar el módulo. En la simulación, `D101` se publica en `equipment/eq01/state/fins/speed` con 12,5 mm/s. Compruebe estos campos JSON.

```json
{ "value": 12.5, "unit": "mm/s", "quality": "Good" }
```

Si falla la lectura, el valor es null y quality indica la causa. Al perder la conexión se reintenta cada dos segundos. Compruebe collectedAt incluso si la calidad es Good.

## FinsGatewayApp

Comprueba los archivos con `--check`. El segundo comando conecta el equipo de prueba. Usa Launcher para iniciar y detener los módulos registrados.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\Fins"
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/FinsGatewayApp -- "$project"
```

Solo se ha probado con simuladores. Verifique direcciones, tipos y carga de sondeo en un PLC de prueba antes del despliegue.

[Enviar los cambios al detectarlos · RepublishInterval](GATEWAY.esES.md#republish)

## Personalizar el ejemplo en Visual Studio

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión. Adapte la clase `EquipmentBehavior` de [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/FinsGatewayApp/Program.cs) a su equipo.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
