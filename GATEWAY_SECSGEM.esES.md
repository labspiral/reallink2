# Pasarela SECS/GEM · SecsGemGatewayApp

[English](GATEWAY_SECSGEM.md) · [한국어](GATEWAY_SECSGEM.koKR.md) · [简体中文](GATEWAY_SECSGEM.zhCN.md) · [日本語](GATEWAY_SECSGEM.jaJP.md) · [Deutsch](GATEWAY_SECSGEM.deDE.md) · [Tiếng Việt](GATEWAY_SECSGEM.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.esES.md) · Siga tres obleas hasta la cámara de inspección y de vuelta a sus ranuras.

MQTT → SecsGemGatewayApp → HSMS-SS (pasivo) → equipo anfitrión

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

La pasarela espera la conexión del host. Conecte el host de prueba. Publique `25.3` en `equipment/eq01/state/temperature` con Retain desactivado. Consulte el estado número `101` con `S1F3`. Busque `25.3` en la respuesta `S1F4`.

SVID identifica un valor de estado y CEID un evento. RPTID identifica el grupo de valores que lo acompaña. ALID identifica una alarma.

## Configuración del proyecto

1. Seleccione el proyecto en RealLink2 Launcher y abra **Pasarelas → SECS/GEM → Mapeo**. Si la tabla está vacía, elija **Insertar ejemplos**. Revise las direcciones y los temas y guarde `secsgem.csv` en la carpeta de la instancia.
2. Configure el bróker MQTT y los campos `GemBind`, `GemPort`, `DeviceId`, `MaxAge` en [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json).
3. El equipo HSMS-SS pasivo escucha en `GemBind:GemPort` (ejemplo `127.0.0.1:5001`). Use el mismo DeviceId en ambos extremos. Antes de probar MQTT, el host activo se conecta y envía S1F13 y después S1F17.

Comprueba los archivos con `--check`. El segundo comando conecta el equipo de prueba. Usa Launcher para iniciar y detener los módulos registrados.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## Temporizadores y monitor HSMS

En el lanzador, abra **Pasarelas → SECS/GEM**, introduzca milisegundos, guarde y reinicie el módulo. `secsgem.json` utiliza `TimeSpan`. El host activo configura T5 para la reconexión.

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | Espera de respuesta al informe. Al vencer, continúa con el siguiente |
| `T6` | 5000 | Espera de respuesta a Linktest |
| `T7` | 10000 | Espera de Select tras la conexión |
| `T8` | 5000 | Intervalo entre bytes de una trama |
| `LinkTestInterval` | 60000 | Intervalo de envío periódico de Linktest |

`LinkTestEnabled` y `TraceMessages` están desactivados por defecto. Si vence T6, T7 o T8, se cierra la sesión y se espera al siguiente host. El límite es de 2 MiB sin el campo de longitud.

Seleccione un módulo SECS/GEM y pulse **HSMS**.

Consulte los valores y unidades de SVID y ECID, el estado de ALID, los vínculos entre CEID y RPTID y los VID y valores de los informes.

`—` indica un valor ausente o no válido.

Consulte cada DVID solo en el S6F11 del evento correspondiente.

Active **Registro HSMS / SECS-II** para ver dirección, bytes del sistema, SxFy, bit W y valores con tipo.

Filtre por ID, tema o SxFy o pause la vista.

Se conservan las últimas 200 entradas en memoria.

Se acortan los elementos largos y se oculta el cuerpo de S7F3 y S7F6.

Otros mensajes pueden contener datos del equipo.

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## Temas MQTT

En RealLink2 Broker, seleccione **Nuevo cliente → Conectar**.

Introduzca el tema exacto en **Tema de publicación**, seleccione QoS 1, desactive **Retener** y pulse **Publicar**.

Use el número JSON `25.3` para SVID 101 y el texto sin comillas `PASS` para CEID 1001.

Si MELSEC ya publica D100 en ese tema, omita el envío de la temperatura.

La pasarela acepta directamente el JSON de estado.

| Tema de publicación | Carga útil | Respuesta del host |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | Texto `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

Consulte SVID 101 antes de que venza MaxAge. La copia recibida en `equipment/eq01/#` solo confirma la entrega MQTT. Tras la confirmación S6F12 del host, el registro muestra `CEID 1001: accepted`.

### Publicar un evento en C# · PublishAsync

Añada el paquete NuGet `SpiralLab.RealLink2` a una aplicación de consola .NET 10. El ejemplo se conecta a `127.0.0.1:1883`.

```csharp
using System;
using System.Threading;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-secsgem" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await client.ConnectAsync(timeout.Token);
const QualityOfServiceLevels qos = QualityOfServiceLevels.AtLeastOnce;
await client.PublishAsync("equipment/eq01/state/temperature", 25.3,
    qos, isRetain: false, cancellationToken: timeout.Token);
await client.PublishAsync("equipment/eq01/event/inspection-completed", "PASS",
    qos, isRetain: false, cancellationToken: timeout.Token);
```

## Informes y límites

| Mensaje | Función |
| --- | --- |
| S1F1/13/15/17 | Identificación, establecimiento de la comunicación y cambio de estado en línea o fuera de línea |
| S1F3/11, S2F17 | Valores en el orden solicitado, nombres y unidades de SVID, hora UTC |
| S2F33/35/37 | Definir informes, vincular CEID y activar o desactivar avisos |
| S6F11/12 | Capturar los valores al recibir el evento y esperar confirmación |
| S6F15/16, S6F19/20 | Consultar por CEID o RPTID incluso con avisos desactivados |
| S5F1/2, S5F3/5/7 | Activar y borrar alarmas, configurar avisos y listar todas las alarmas o las habilitadas |
| S14F1/2 | Leer por tipo, ID y nombre de atributo en ASCII con ámbito y filtro vacíos |
| S16F19/20 | Listar los ProcessJob vigentes con PRState de 0 a 255 |

Al principio se envía el texto del evento.

Defina RPTID 41 con VID 101 mediante S2F33, vincúlelo a CEID 1001 con S2F35 y active el aviso con S2F37.

Vuelva a publicar `PASS` para informar de la temperatura al recibir el evento.

En modo dinámico, los eventos sin enlaces tienen una lista de informes vacía.

Un lote inválido conserva la configuración anterior.

Anteponga `equipment/eq01/` a cada tema.

Cada mensaje sustituye el objeto completo.

Use cadenas ASCII, números finitos, valores booleanos o matrices unidimensionales.

Actualice los objetos y SVID antes de que venza MaxAge.

Los SVID ausentes, caducados o inválidos devuelven una lista vacía.

Solo se informa de los cambios de estado booleano de las alarmas.

| Sufijo del tema | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

Los ID son enteros entre 0 y 4294967295.

Se admiten 256 definiciones en total, 32 informes y 128 valores por evento y 256 avisos en cola.

Al reiniciar se borran las definiciones.

Con S2F43 puede conservar en memoria hasta 128 avisos S5F1 y S6F11 durante la desconexión.

Solicite el reenvío con S6F23 antes de que termine el proceso.

Los atributos son ejemplos propios del proyecto.

Elija [GEM300](GATEWAY_GEM300.esES.md) para verificar portadores, crear trabajos y seguir las obleas. El controlador del equipo decide si se ejecuta la receta.

El ejemplo personalizado solo acepta el comando remoto de diagnóstico `DEMO_LOG`. Pruebe `START` en el [ejemplo de equipo GEM](DEMOS.esES.md#gem-start).

Host de prueba · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

## secsgem.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Svid,101,Double,equipment/eq01/state/temperature,,,C
Svid,102,UInt32,equipment/eq01/state/count,,,pcs
Svid,103,Boolean,equipment/eq01/state/ready,,,
Svid,104,Double,equipment/eq01/state/pressure,,,bar
Svid,105,Ascii,equipment/eq01/state/lotId,,,
Svid,106,Double,equipment/eq01/state/flow,,,L/min
Svid,107,Int32,equipment/eq01/state/encoder,,,pulse
Ecid,401,Double,equipment/eq01/constant/temperatureLimit,,,C
Dvid,301,Ascii,equipment/eq01/event/inspection-completed,,,
Dvid,302,UInt32,equipment/eq01/event/inspection-completed,,,pcs
Event,1001,Ascii,equipment/eq01/event/inspection-completed,,,
Event,1002,Ascii,equipment/eq01/event/carrier-arrived,,,
Event,1003,Ascii,equipment/eq01/event/substrate-moved,,,
Event,1004,Ascii,equipment/eq01/event/process-job-completed,,,
Event,1005,Ascii,equipment/eq01/event/control-job-completed,,,
Alarm,201,Boolean,equipment/eq01/alarm/vacuum,,,
Alarm,202,Boolean,equipment/eq01/alarm/over-temperature,,,
Object,Carrier:FOUP01,Json,equipment/eq01/object/carrier/FOUP01,,,
Object,LoadPort:LP1,Json,equipment/eq01/object/loadport/LP1,,,
Object,Substrate:W01,Json,equipment/eq01/object/substrate/W01,,,
Object,ProcessJob:PJ01,Json,equipment/eq01/object/processjob/PJ01,,,
Object,ControlJob:CJ01,Json,equipment/eq01/object/controljob/CJ01,,,
```

## SEMI E30

El equipo pasivo espera la conexión del host.

Establezca la comunicación con S1F13 y pase al modo en línea con S1F17.

Use S2F23 para muestrear SVID 101.

El host confirma S6F1 con S6F2 y S6F11 con S6F12.

Los informes sin conexión solo se guardan en memoria.

Se han probado algunos casos y queda pendiente verificar la conformidad E30.

Define el informe con S2F33, asócialo a un CEID con S2F35 y actívalo con S2F37. Compara los valores de S6F11 con los del evento original. Los informes pendientes se pierden al cerrar el proceso.

[Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

| SECS-II | RealLink2 |
| --- | --- |
| S2F23/24 → S6F1/2 | TRID · SVID · 100 ms … |
| S2F29/30 | ECID → ECNAME, UNITS |
| S2F31/32 | `AllowClockSet` · UTC |
| S2F45/46, S2F47/48 | Double · `LimitEventId` |
| S2F43/44 → S6F23/24 | S5F1, S6F11 · RAM × 128 |
| S7F1/3/5/17/19 | `AllowProgramTransfer` · RAM × 16 · 1 MiB |
| S2F41/42, S10F3/4 | `HandleGemRequestAsync` · DEMO_LOG |

## SECS/GEM · CEID 1001

El evento 1001 contiene el resultado y la cantidad en un mensaje.

Defina el informe 41 con los VID 101, 301, 302 y 401, vincúlelo a 1001 y active el evento.

Los datos ausentes quedan vacíos.

Las constantes son de solo lectura por defecto. Con Constants se puede solicitar un cambio al controlador.

| ID | SECS-II | MQTT / JSON |
| --- | --- | --- |
| SVID 101 | S1F3 → S1F4 | `equipment/eq01/state/temperature` → 25.3 |
| ECID 401 | S2F13 → S2F14 | `equipment/eq01/constant/temperatureLimit` → ECVAL 38.5 |
| DVID 301, 302 | S1F21 → S1F22 | DVVAL `"PASS"`, 7 |
| CEID 1001 | S1F23 → S1F24 | `equipment/eq01/event/inspection-completed` |
| RPTID 41 | S2F33 → S2F35 → S2F37 | S6F11 → S6F12 |
| ALID 201 | S5F1 → S5F2 | `equipment/eq01/alarm/vacuum` → true / false |

```json
{"data":{"301":"PASS","302":7}}
```

## El controlador decide si acepta START

Añada estas filas a `secsgem.csv` en un proyecto de prueba aislado. Empiece con las tres primeras. Conserve el ECID 401 si usa Constants. Asigne un único módulo de respuesta a cada tema. Al registrar un comando, se rechazan todos los que no figuren en la lista, incluso si hay un controlador personalizado.

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

Después de S1F13 y S1F17, publique este estado sin retención en `cell/equipment` con un intervalo inferior a `MaxAge`. Compruebe `online`, `remote` y `equipmentFresh` en `cell/gem`. Con `remote=false`, START devuelve HCACK 2 sin llegar al controlador.

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

Active el permiso remoto y solicite START mediante S2F41. El controlador comprueba los enclavamientos y responde con `ReplyAsync` a la solicitud original con el mismo `commandId`. HCACK 4 confirma la aceptación. Informe del fin por separado. Una ID distinta o la falta de respuesta en la mitad de T3 (máximo 5 s) devuelve el código 2. No hay reenvío automático. Compruebe el estado antes de reintentar.

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants exige Remote. Aplique los cambios en conjunto y publique el ECVAL real en el tema original. Terminal envía una o varias líneas a la HMI en Online. Devuelva 0 solo si el cambio o la visualización se completó. Sustituya `abc` por la ID recibida.

HSMS sigue en modo pasivo. Con `InitiateCommunication`, el equipo envía S1F13 tras Select. `PersistReports` guarda S2F33/35/37 en `secsgem-reports.json`. Si cambia la ID del equipo o la asignación de variables o eventos, guarde y mueva el archivo antes de redefinir los informes. S6F17/21 devuelven ID y valores. S9F1/3/5/7/9 indican errores de ID, flujo, función, datos o tiempo de espera. Verifique el proceso con el host de destino.

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## Personalizar el ejemplo en Visual Studio

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión. Adapte la clase `EquipmentBehavior` de [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs) a su equipo.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
