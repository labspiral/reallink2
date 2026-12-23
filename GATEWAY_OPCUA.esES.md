# Pasarela OPC UA Client · OpcUaGatewayApp

[English](GATEWAY_OPCUA.md) · [한국어](GATEWAY_OPCUA.koKR.md) · [简体中文](GATEWAY_OPCUA.zhCN.md) · [日本語](GATEWAY_OPCUA.jaJP.md) · [Deutsch](GATEWAY_OPCUA.deDE.md) · [Tiếng Việt](GATEWAY_OPCUA.viVN.md) · **Español**

[Guía de pasarelas](LAUNCHER.esES.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs)

OPC UA → OpcUaGatewayApp → MQTT

[![i=2258 → equipment/eq01/state/serverTime](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)](https://github.com/user-attachments/assets/8c046994-0019-437c-9ce1-6f4920d54b64)

## Primeros pasos

Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.

> Use `--check` para revisar los archivos sin conectarse. Compruebe la dirección del equipo de prueba antes de iniciar.

Lea un valor del equipo y muéstrelo en pantalla. La pasarela traduce los datos entre el equipo y MQTT. Cada fila del CSV asocia una dirección del equipo con un tema.

| Dirección del equipo | Tema MQTT | Ejemplo |
| --- | --- | --- |
| `i=2258` | `equipment/eq01/state/serverTime` | `2026-12-12T01:00:00Z` |

1. Abra el CSV del enlace superior. Busque la dirección de la tabla y compare los nombres del tema.
2. Conecte un cliente de prueba en RealLink2 Broker y suscríbase al tema de la tabla. Inicie la pasarela con un simulador o un equipo de prueba.
3. Lea `value` y revise `quality`. Si la calidad es mala, descarte la lectura. Publicar en este tema no cambia el valor del equipo.

## Configuración del proyecto

1. Seleccione el proyecto en RealLink2 Launcher y abra **Pasarelas → OPC UA Client → Mapeo**. Si la tabla está vacía, elija **Insertar ejemplos**. Revise las direcciones y los temas y guarde `opcua.csv` en la carpeta de la instancia.
2. Configure el bróker MQTT y los campos `OpcEndpoint`, `OpcSecurity`, `Interval` en [opcua.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/opcua.json).
3. Use Auto con NodeId o ExpandedNodeId. Si los índices de espacio de nombres cambian, use `nsu=urn:plant;s=Chamber.Temperature`. El URI se resuelve al iniciar la sesión. El ejemplo local desactiva la seguridad para pruebas aisladas. Los proyectos nuevos de Launcher requieren firma y cifrado de forma predeterminada. Verifique los certificados antes de confiar en ellos en la carpeta `pki` del proyecto.

Comprueba los archivos con `--check`. El segundo comando conecta el equipo de prueba. Usa Launcher para iniciar y detener los módulos registrados.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\OpcUa"
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/OpcUaGatewayApp -- "$project"
```

## Temas MQTT

En RealLink2 Broker, elija **Nuevo cliente → Conectar**.

Introduzca `equipment/eq01/state/serverTime` y seleccione **Suscribirse**.

Use `equipment/eq01/state/+` para suscribirse a todos los temas del nivel siguiente a `state`.

La pasarela es de solo lectura.

Publicar en estos temas no modifica el equipo.

| Dirección | Tema de suscripción | Ejemplo o tipo |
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

Si falta el espacio de nombres, el nodo afectado indica `BadNodeIdUnknown`.

Antes de la primera muestra se indica `BadWaitingForInitialData`.

Los valores de calidad mala o incierta y los arreglos no admitidos producen null.

Mientras la suscripción esté activa, la última muestra se vuelve a publicar con la frecuencia indicada en `Interval`.

## opcua.csv

La pasarela OPC UA es un cliente de solo lectura.

Address identifica la señal y NodeId corresponde al nodo del servidor.

Length 1 indica un escalar y 10 indica una matriz de diez valores.

Si se deja en blanco, se acepta cualquiera de los dos.

DataType valida el tipo y DisplayName indica el nombre.

Si hay discrepancias, se devuelve null con BadLength o BadTypeMismatch.

El servidor determina los permisos.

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

Las marcas de tiempo anteriores al límite `MaxAge` producen `BadOutOfDate`. El valor cero desactiva la comprobación. · [OPC UA Server](GATEWAY_OPCUASERVER.esES.md)

[Enviar los cambios al detectarlos · RepublishInterval](GATEWAY.esES.md#republish)

## Personalizar el ejemplo en Visual Studio

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión. Adapte la clase `EquipmentBehavior` de [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/OpcUaGatewayApp/Program.cs) a su equipo.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.CreatePayload`
