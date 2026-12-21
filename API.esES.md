# RealLink2 · .NET / Native C API

[English](API.md) · [한국어](API.koKR.md) · [简体中文](API.zhCN.md) · [日本語](API.jaJP.md) · [Deutsch](API.deDE.md) · [Tiếng Việt](API.viVN.md)

[README](README.esES.md) · [Broker](BROKER.esES.md) · [Launcher](LAUNCHER.esES.md) · [Demos](DEMOS.esES.md)

<a id="motion-topics"></a>

## Mover el eje X y seguir su avance

Use temas separados para seguir el avance. Para consultar el estado una sola vez, haga una [consulta breve](#request-example).

Inicie el bróker y el simulador `CSharpServiceApp`. En `WinFormsApp`, `WpfApp` o `VbApp`, pulse **Connect → Subscribe**, deje la posición de destino en `100` y pulse **Publish**. **Read** muestra los últimos valores recibidos. **Auto read** actualiza la pantalla cada 100 ms. [Probar la demo de movimiento](DEMOS.esES.md#motion-demo)

```text
HMI                        MQTT Broker                  CSharpServiceApp
 |---- motion/x/cmd ---------->|---- Move (id=abc, 100) ---->|
 |<--- motion/x/state ---------|<--- "Moving" ---------------|
 |<--- motion/x/position ------|<--- 25 ---------------------|
 |<--- motion/x/position ------|<--- 60 ---------------------|
 |<--- motion/x/position ------|<--- 100 --------------------|
 |<--- motion/x/state ---------|<--- "Ready" ----------------|
 |<--- motion/x/result --------|<--- Completed (id=abc) -----|
```

### ConnectAsync → SubscribeAsync → PublishAsync → TryRead

Mantenga un solo cliente `IMqtt` hasta cerrar la ventana. Conéctese y suscríbase una vez. Cada pulsación publica una orden nueva.

```csharp
using System;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
```

El paquete `SpiralLab.RealLink2` incluye MQTTnet. Al distribuir el cliente no hace falta copiar `MQTTnet.dll` por separado.

Elija el nivel de entrega con `QualityOfServiceLevels`. `AtMostOnce` (0) omite la confirmación, `AtLeastOnce` (1) admite duplicados y `ExactlyOnce` (2) entrega el mensaje una sola vez en cada tramo MQTT.

**Connect → Subscribe**

Suscríbase primero a los tres temas de estado, posición y resultado. Asigne un `id` nuevo a cada movimiento. Desactive Retain en las órdenes para evitar que los nuevos suscriptores reciban órdenes anteriores.

Para registrar las conexiones y desconexiones, suscríbase a ambos eventos antes de llamar a `ConnectAsync`. Lea el tema y el contenido en `RealLinkMessageReceivedEventArgs.ApplicationMessage`.

```csharp
var config = new RealLinkMqttConfig { ClientId = "motion-hmi", IsAutoReconnect = true };
IMqtt client = RealLinkFactory.Create(config);
client.OnConnectedAsync += (RealLinkConnectedEventArgs e) => client.LogAsync(e.ClientId);
client.OnDisconnectedAsync += (RealLinkDisconnectedEventArgs e) => client.LogAsync(e.Reason);
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });
```

**Publish**

```csharp
string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
// Borrar solo el resultado anterior de la caché local.
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Con QoS 1, el bróker confirma que recibió la orden. Puede quedar un resultado anterior en la caché. Compare su ID con el de la orden nueva.

**Read**

Al pulsar un botón o activarse el temporizador de la interfaz, lea el último valor guardado en el cliente.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    txtPosition.Text = value.Text;
```

Entre dos lecturas con `TryRead` pueden pasar varias posiciones. Para procesar cada mensaje recibido, use `OnMessageReceivedAsync`. En C y C++, use la función de recepción para JSON y `rl2_mqtt_try_read` para el último número.

### Comprobar el `id` y el `status` del resultado

```json
{"id":"abc","status":"Completed","position":100}
```

El diagrama abrevia el ID como `abc`. **Matched** indica que el ID del resultado coincide con el de la última orden. Compruebe también que `status` sea `Completed` para confirmar que el movimiento terminó.

```csharp
if (client.TryRead("motion/x/result", out TopicValue result))
{
    var data = result.ReadJson<JObject>();
    if ((string)data["id"] == id && (string)data["status"] == "Completed")
        Console.WriteLine(data["position"]);
}
```

**Disconnect**

```csharp
await client.DisconnectAsync();
client.Dispose();
```

[IMqtt.TryRead](#try-read) · [Native C · JSON](#native-json)

## Enviar un resultado de inspección

La cámara de la estación A ha revisado una pieza. Vamos a mostrar en pantalla que ha pasado la inspección.

El **tema** es el nombre acordado entre las dos aplicaciones. Ambas usan `demo/result`.

La **carga útil** es el contenido. JSON pone nombre a cada valor. `station` identifica la estación. `ok` vale `true` si la pieza pasa la prueba y `false` si falla.

```json
{"station":"A","ok":true}
```

### Prueba sin escribir código

1. Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.
2. Abra un cliente de prueba y conéctelo. Suscríbase a `demo/result` para indicar al broker qué mensajes quiere recibir.
3. Conecte otro cliente con un ID diferente. Elija JSON y publique el contenido anterior en `demo/result`. Deje Retain desactivado.
4. En el primer cliente verá `A` y `true`. Cambie `true` por `false`, vuelva a enviar y compruebe el resultado.

> ¿No aparece nada? Revise la dirección, el puerto y las mayúsculas del tema. Con Retain desactivado, quien se suscribe después no recibe los mensajes anteriores. Suscríbase y vuelva a enviar.

## ¿Qué funciones necesitas?

Elige una configuración según las funciones que necesites. Todos los clientes permiten publicar, suscribirse, solicitar una respuesta y registrar mensajes, con o sin interfaz gráfica.

| Funciones | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT y registros | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create(&config)` |
| MQTT + inicio, parada y reinicio de estado | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create(&config)` |
| Sampled · añade la última muestra numérica local | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create(&config, &samples)` |

Sampled guarda el último número de cada tema configurado y lo publica en segundo plano. Publica directamente las órdenes y los eventos que deban llegar de uno en uno.

| Salida local | t < 10 ms | Siguiente publicación (10 ms) |
| --- | --- | --- |
| 1 → 2 → 3 | 1 ms, 4 ms, 7 ms | 3 |
| 20 → 21 → 0 | 2 ms, 5 ms, 8 ms | 0 |

Llama a `ConnectAsync` para decidir cuándo conectarte. Para procesar órdenes de inicio, parada y restablecimiento en un EXE, usa `ModuleHost.RunAsync`.

- .NET · Asigne un `ClientId` único. El cliente se crea desconectado.
- C / C++ · Inicialice la configuración a cero y compruebe si el resultado es `NULL`. La DLL debe coincidir con la arquitectura del proceso.

<details>
<summary>Más información</summary>

`RealLinkFactory.Create` siempre ofrece `IMqtt`. `RealLinkClient` y `RealLinkSampledClient` también implementan `IRealLinkModule`. En C, `rl2_module_create` y `rl2_module_sampled_create` ya incluyen MQTT. Reutiliza el identificador devuelto sin llamar otra vez a `rl2_mqtt_create`.

En el mismo PC Windows, active `IsUseSharedMemory` o `is_use_shared_memory`. El nombre predeterminado es `reallink2`. Espere las respuestas fuera del ciclo de control.

</details>

## Enviar desde su aplicación

Después de conectar, use uno de estos ejemplos en lugar del segundo cliente.

### .NET

Los objetos se convierten en JSON. Para texto JSON use `PayloadHelper.ParseJson(text)`. Una cadena sin convertir se envía como `text/plain`. Si el JSON es incorrecto se produce `JsonException` antes del envío.

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

```csharp
string text = "{\"station\":\"A\",\"ok\":true}";
var result = PayloadHelper.ParseJson(text);
await client.PublishAsync("demo/result", result);
```

<details>
<summary>Ejecutar el ejemplo completo · .NET 10</summary>

Inicie un broker de prueba en `127.0.0.1:1883`. El programa primero se suscribe, luego envía y muestra el mismo JSON al recibirlo.

NuGet · `SpiralLab.RealLink2`

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "demo/result";
        var config = new RealLinkMqttConfig { ClientId = "guide-dotnet", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        var received = new TaskCompletionSource<string>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic)
                received.TrySetResult(PayloadHelper.FromString(e.ApplicationMessage));
            return Task.CompletedTask;
        };
        await client.ConnectAsync();
        await client.SubscribeAsync(topic);
        await client.PublishAsync(topic, new { station = "A", ok = true });
        string text = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine(text);
        var result = PayloadHelper.ParseJson(text);
        Console.WriteLine(result.GetProperty("ok").GetBoolean());
    }
}
```

</details>

<a id="native-json"></a>

### C / C++ · `reallink2_c.h`

Use una cadena UTF-8 terminada en cero. La DLL comprueba el JSON y lo envía como `application/json` sin el cero final. `0` indica un fallo y `1` indica que se aceptó el envío.

```c
const char *json = "{\"station\":\"A\",\"ok\":true}";
if (!rl2_mqtt_publish_json(client, "demo/result", json, 1, 0))
    puts("Check JSON, topic and connection.");
```

Los dos últimos argumentos indican QoS `1` y Retain `0`. La función de recepción en C recibe un puntero y una longitud. Lea solo esos bytes. Copie los datos antes de salir si desea conservarlos.

`{"ok":true}` es válido. En `{ok:true}` faltan las comillas del nombre. En C se usa `\"` para incluir comillas dentro de una cadena. El receptor solo ve las comillas.

Con QoS 1 el broker confirma la recepción. El mismo mensaje puede llegar dos veces. Con Retain desactivado, el broker no guarda este mensaje para futuros suscriptores.

#### Convertir una estructura a JSON y recuperarla

Define cada campo una vez para C y C++. Usa el tipo exacto de cada miembro. Puedes asignar cadenas UTF-8 de tamaño fijo, enteros, números en coma flotante y booleanos. Para punteros, objetos anidados y listas de números, utiliza otro analizador JSON.

```c
typedef struct { char station[16]; int ok; } result;
static const rl2_json_field fields[] = {
    RL2_JSON_FIELD(result, station, RL2_JSON_STRING),
    RL2_JSON_FIELD(result, ok, RL2_JSON_BOOL)
};

result sent = { "A", 1 }, received = { 0 };
char json[128], view[256];
int bytes = rl2_mqtt_json_encode(RL2_JSON_OBJECT(sent, fields), json, sizeof(json));
if (bytes > 0) {
    if (rl2_mqtt_json_decode(RL2_JSON_OBJECT(received, fields), json, bytes))
        printf("%s %d\n", received.station, received.ok);
    if (rl2_mqtt_json_dump(json, bytes, view, sizeof(view)))
        puts(view);
}
```

La codificación y el formato devuelven el número de bytes sin el cero final. Usa `NULL, 0` para medir y reserva un byte adicional. Un fallo devuelve `0`. Al leer, pasa la longitud exacta recibida. Solo obtendrás `1` si todas las claves asignadas están presentes y sus valores caben. Se ignoran las demás claves. Si falla, la estructura no cambia.

Llama a estas funciones fuera del bucle de control. El orden de las claves y el formato de los números pueden cambiar en la copia de visualización.

```json
{
  "ok": true,
  "station": "A"
}
```

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

<details>
<summary>Ejecutar el ejemplo completo · C17 / Windows</summary>

Inicie un broker de prueba en `127.0.0.1:1883`. El programa primero se suscribe, luego envía y muestra el mismo JSON al recibirlo.

C y C++ comparten la API de C en UTF-8 de `reallink2_c.h`. MSVC enlaza la biblioteca de importación correspondiente. C++Builder carga las funciones con `GetProcAddress`.

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "demo/result";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "{\"station\":\"A\",\"ok\":true}", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
    (void)context;
    if (bytes <= 0) return;
    printf("%s = ", name);
    fwrite(data, 1, (size_t)bytes, stdout);
    putchar('\n');
    SetEvent(received);
}

int main(void)
{
    received = CreateEventW(NULL, TRUE, FALSE, NULL);
    if (!received) return 1;
    rl2_config config = {0};
    config.client_id = "guide-c";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_mqtt_create(&config);
    int ok = client && rl2_mqtt_set_callbacks(client, on_connected, on_message, client)
        && rl2_mqtt_connect(client)
        && WaitForSingleObject(received, 5000) == WAIT_OBJECT_0;
    if (client) rl2_mqtt_destroy(client);
    CloseHandle(received);
    return ok ? 0 : 1;
}
```

</details>

Con Sampled, registra los temas JSON como `demo/result` en `directPublishTopics` o `direct_publish_topics` y publica fuera del bucle. Reserva `writeTopics` y `write_topics` para números.

<a id="request-example"></a>

## Uso avanzado · Una consulta breve con una sola respuesta

Use `RequestAsync` cuando espere una sola respuesta. En `CSharpWebApp`, envíe `{"operation":"GetStatus"}` a `serviceApp/request`. `CSharpServiceApp` responde con el estado actual. El SDK asocia la respuesta con su solicitud.

En este ejemplo, `service` y `client` son dos clientes conectados. Ejecute una sola aplicación que responda a la consulta.

`RequestAsync` devuelve un `RealLinkMessage`. Pase el `e.ApplicationMessage` original a `ReplyAsync` para conservar el ID de la solicitud.

```csharp
const string topic = "serviceApp/request";
service.RequestReceivedAsync += e =>
    service.ReplyAsync(e.ApplicationMessage, new { online = service.IsConnected });
await service.SubscribeAsync(topic);
```

```csharp
RealLinkMessage reply = await client.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
Console.WriteLine(PayloadHelper.FromString(reply));
```

Con `await`, la interfaz sigue disponible mientras llega la respuesta. `Request` en .NET y `rl2_mqtt_request` y `rl2_mqtt_request_json` en C bloquean el hilo que los llama. Evite esperar respuestas en el bucle de control o en la función de recepción. Si vence el plazo, la respuesta no llegó a tiempo. La orden podría haberse ejecutado. Compruebe el resultado antes de repetirla.

Para los ejemplos de consola, inicie primero `CppApp`, que se suscribe a `cppApp/check`.

### [CApp](demos/default/CApp/main.c) → [CppApp](demos/default/CppApp/CppApp.cpp)

C espera hasta 2 segundos. Haga la llamada fuera de la función de recepción y del bucle de control. `NULL` indica que no hay respuesta válida. Lea solo `bytes` bytes y cópielos antes de la siguiente petición en el mismo hilo. No libere el puntero.

```c
int bytes = 0;
const char *reply = rl2_mqtt_request_json(
    client, "cppApp/check", "{\"id\":7}", NULL, 2000, 1, 0, &bytes);
if (reply) fwrite(reply, 1, bytes, stdout);
else puts("No reply");
```

Responda dentro de la función que recibe la petición. Use los mismos `response_topic` y `ticket` para vincular la respuesta a la petición.

```c
rl2_mqtt_reply_json(client, response_topic, "{\"ready\":true}", ticket, 1, 0);
```

### .NET → [CppApp](demos/default/CppApp/CppApp.cpp)

```csharp
var answer = await client.RequestAsync("cppApp/check", new { id = 7 }, TimeSpan.FromSeconds(2));
Console.WriteLine(PayloadHelper.FromString(answer));
```

<a id="try-read"></a>

## ¿Qué devuelve `IMqtt.TryRead`?

Los tres clientes .NET admiten `TryRead`. La llamada lee la memoria del cliente de inmediato, sin consultar al bróker.

**`RealLinkClient` y `RealLinkMqttClient`** · Después de `SubscribeAsync`, la lectura de un tema nuevo devuelve `false` hasta que llegue una publicación o un mensaje retenido. Si `motion/x/position` recibe `25 → 60 → 100`, al leer ese nombre exacto se obtiene `true` con `"100"` en `TopicValue.Text`. `ReceivedAt` es la hora de recepción en el cliente, en UTC. `IsRetained` indica la marca Retain del mensaje recibido.

```csharp
if (client.TryRead("motion/x/position", out TopicValue value))
    Console.WriteLine(value.Text + "  " + value.ReceivedAt + "  " + value.IsRetained);
```

Al desconectarse o cancelar la suscripción puede quedar un valor antiguo. La caché normal admite 2048 temas. Una carga de más de 16 KiB no la actualiza, así que la lectura puede devolver el valor anterior. Las solicitudes y sus respuestas quedan fuera de esta caché.

**`RealLinkSampledClient`** · El cliente se suscribe automáticamente a las entradas de `readTopics` / `read_topics`. Solo guardan números finitos de la conexión actual e ignoran mensajes retenidos. Hasta que llega una muestra válida, ambas formas de lectura devuelven `false`. Los demás temas usan la caché normal. `TopicValue.Text` contiene el número como texto e `IsRetained` es `false`.

`maxAge` limita el tiempo desde la recepción local. El ejemplo acepta un solo número JSON finito de hasta 64 bytes recibido en los últimos 250 ms. Un valor antiguo, una cadena JSON `"100"` o un objeto JSON hacen que la lectura devuelva `false`.

```csharp
if (client.TryRead("motion/x/position", TimeSpan.FromMilliseconds(250), out double position))
    Console.WriteLine(position);
```

```c
double position;
if (rl2_mqtt_try_read(client, "motion/x/position", 250, &position))
    printf("%.1f\n", position);
```

## Leer y escribir la última muestra con Sampled

En el ejemplo se comprueban las salidas cada 10 ms. Si escribe 1, 2 y 3 entre comprobaciones, solo queda 3. Se descartan los valores no enviados de más de 150 ms. Estos tiempos no determinan el ciclo de control.

- `writeTopics` / `write_topics` guarda el último número finito de cada tema. `true` o `1` solo confirma el almacenamiento local. Desactive Retain. Pueden omitirse valores intermedios. Una desconexión, escritura simultánea o muestra inválida devuelve `false` o `0`.
- Registre en `directPublishTopics` / `direct_publish_topics` las publicaciones MQTT directas fuera del ciclo. Las salidas desconocidas se rechazan sin envío. Las solicitudes y respuestas son independientes. Gestione la cancelación y los errores de red por separado.

<details>
<summary>Más información · .NET / C</summary>

### .NET · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

```csharp
var config = new RealLinkSampledModuleConfig(
    readTopics: new[] { "stage/in" }, writeTopics: new[] { "stage/out" },
    publishInterval: TimeSpan.FromMilliseconds(10),
    maxOutputAge: TimeSpan.FromMilliseconds(150),
    directPublishTopics: new[] { "stage/status" })
{ ClientId = "stage-1", IsAutoReconnect = true };
using var module = RealLinkFactory.Create(config);
await module.StartAsync();
await module.PublishAsync("stage/status", "ready");
```

Sampled · `RunCycleAsync(module)`

```csharp
static async Task<bool> RunCycleAsync(IMqtt module)
{
    if (!module.TryRead("stage/in", TimeSpan.FromMilliseconds(250), out double value))
        return false;
    return await module.PublishAsync("stage/out", value * 2);
}
```

### C · [CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp)

```c
rl2_config config = { 0 };
config.client_id = "stage-1";
config.is_auto_reconnect = 1;
const char *inputs[] = { "stage/in" };
const char *outputs[] = { "stage/out" };
const char *direct[] = { "stage/status" };
rl2_module_sampled_config samples = { 0 };
samples.read_topics = inputs;
samples.read_topic_count = 1;
samples.write_topics = outputs;
samples.write_topic_count = 1;
samples.publish_interval_ms = 10;
samples.max_output_age_ms = 150;
samples.direct_publish_topics = direct;
samples.direct_publish_topic_count = 1;
rl2_mqtt_client *client = rl2_module_sampled_create(&config, &samples);
if (!client) return 1;
```

Sampled · `run_cycle(client)`

```c
static int run_cycle(rl2_mqtt_client *client)
{
    double value;
    if (!rl2_mqtt_try_read(client, "stage/in", 250, &value)) return 0;
    return rl2_mqtt_publish_double(client, "stage/out", value * 2, 0, 0);
}
```

</details>

## Buscar una función

| Tarea | .NET · `IMqtt` | C / C++ · `rl2_mqtt_client *` |
| --- | --- | --- |
| Conectar | `await client.ConnectAsync()`<br>`IsConnected` | `rl2_mqtt_connect`<br>`rl2_mqtt_connect_with_topics`<br>`rl2_mqtt_is_connected` |
| Suscribir | `await client.SubscribeAsync(filters)`<br>`SubscribedItems` | `rl2_mqtt_subscribe`<br>`rl2_mqtt_get_subscriptions` |
| Recibir | `client.TryRead(topic, out var value)`<br>`OnMessageReceivedAsync` | `rl2_mqtt_set_callbacks`<br>`rl2_mqtt_set_handlers` |
| Leer un número | `client.TryRead(topic, age, out double value)` | `rl2_mqtt_try_read(client, topic, age_ms, &value)` |
| Publicar | `await client.PublishAsync(topic, "ready")` | `rl2_mqtt_publish` |
| Publicar un número | `bool ok = await client.PublishAsync(topic, 12.5)` | `rl2_mqtt_publish_double(client, topic, 12.5, 0, 0)` |
| Enviar JSON | `PublishAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_publish_json` |
| Convertir una estructura a JSON y recuperarla | `PublishAsync` · `PayloadHelper.FromObject<T>` | `rl2_mqtt_json_encode` · `rl2_mqtt_json_decode` |
| Dar formato para la pantalla | `JsonSerializerOptions.WriteIndented` | `rl2_mqtt_json_dump` |
| Pedir con JSON | `RequestAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_request_json` |
| Responder con JSON | `ReplyAsync` · `PayloadHelper.ParseJson` | `rl2_mqtt_reply_json` |
| Solicitar | `await client.RequestAsync(topic, data, TimeSpan.FromSeconds(2))`<br>`Request` | `rl2_mqtt_request` |
| Responder | `RequestReceivedAsync`<br>`await client.ReplyAsync(request, data)` | `rl2_mqtt_reply` |
| Reconectar | `IsAutoReconnect`<br>`ReconnectInterval` | `is_auto_reconnect`<br>`rl2_mqtt_reconnect` |
| Cancelar suscripción | `await client.UnsubscribeAsync(filters)` | `rl2_mqtt_unsubscribe` |
| Lanzador | `ModuleHost.LauncherModuleId`<br>`ModuleHost.RunAsync`<br>`WarningMessage` · `ErrorMessage` | `rl2_module_get_launcher_id`<br>`rl2_module_host_run`<br>`rl2_module_run_callback` |
| [Informar de un ciclo completado](LAUNCHER.esES.md#health) | `module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting")` | `rl2_module_report_cycle(&module, 5.0, "Inspecting")` |
| Registro | `IMqtt.Logger`<br>`IMqtt.LogAsync`<br>`ILogger` | `rl2_log`<br>`rl2_module_set_log_callback` |
| Cerrar | `await client.DisconnectAsync()`<br>`Dispose` | `rl2_mqtt_disconnect`<br>`rl2_mqtt_destroy` |

El nombre del módulo, el cliente MQTT y los registros comparten un ID. Para la ejecución directa, configura `ClientId` en .NET o `client_id` en C. Si registras el programa como `Camera` y lo inicias desde Launcher, el bróker y los registros también mostrarán `Camera`. Cada conexión simultánea necesita un ID único.

<details>
<summary>Más información</summary>

**Conectar**

- .NET · Espere la conexión antes de suscribirse.
- C · La conexión es asíncrona. Espere el aviso de conexión. Los filtros iniciales usan QoS 0 y excluyen mensajes propios.

**Suscribir**

- .NET · Pase un filtro o una lista. `+` cubre un nivel y `#` los restantes.
- C · QoS 0–2. Consulte el total, pase un arreglo y su capacidad y repita si crece. Copie los nombres antes de la siguiente consulta en el mismo hilo.

**Recibir**

- .NET · Lea la caché con el tema exacto. El valor puede estar desactualizado. Use el evento para procesar cada mensaje.
- C · Registre antes de conectar. Use handlers para solicitudes o indicadores de retención. Copie los datos durante la llamada de retorno.

**Publicar**

- .NET · Publique en el tema exacto. QoS no confirma la ejecución en el equipo.
- C · Indique los bytes sin el NUL final. El éxito indica que el envío está en cola.

**Solicitar**

- .NET · Espere la respuesta correspondiente con un plazo límite. `Request` bloquea el hilo.
- C · Espera síncrona fuera de las llamadas de retorno. Plazo en ms. Si falla devuelve `NULL`. Copie los bytes indicados antes de la siguiente solicitud en el mismo hilo.

**Responder**

- .NET · Suscríbase al tema de solicitud y pase el mensaje original al responder.
- C · Use el tema de respuesta y el ticket solo durante la llamada de retorno de la solicitud.

**Reconectar**

- .NET · Active antes de conectar y use `TimeSpan` para el intervalo.
- C · Active la reconexión automática o vuelva a conectar tras el primer intento.

**Cancelar suscripción**

- .NET · Quite uno o varios filtros.
- C · Pase el filtro original. No espera confirmación del broker.

**Lanzador**

- .NET · Use el ID que proporciona el lanzador para ejecutar el módulo, si está disponible.
- C · Use host_run para el ciclo de vida y run_callback para enlaces de bajo nivel.

**Registro**

- .NET · Inyecte un registrador o use el del módulo.
- C · Registre nivel, ID de evento y mensaje UTF-8. La llamada de retorno es opcional.

**Cerrar**

- .NET · Desconecte y libere con `using`.
- C · Libere una sola vez fuera de las llamadas de retorno cuando terminen las demás operaciones. Conserve el contexto hasta entonces.

La caché numérica de C guarda hasta 4096 temas. Los nombres pueden ocupar hasta 1 048 576 bytes en total.

Usa `rl2_module_host_run` para procesar el inicio y la parada o `rl2_mqtt_connect` para conectarte directamente. Al terminar todas las operaciones, libera el identificador con `rl2_mqtt_destroy`.

</details>

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr)

[CppApp](demos/default/CppApp/CppApp.cpp) · [MFC](demos/default/MFCApp/MFCApp.cpp) · [C++Builder](demos/default/CppBuilderApp/Unit1.cpp)

<a id="topics"></a>

## Guía del cliente

### Gestión de varios temas

En las suscripciones, `+` coincide con un nivel y `#` con todos los restantes. Lee y escribe con el nombre exacto. Cancelar la suscripción conserva la caché.

| Acción | .NET |
| --- | --- |
| Suscribirse | `await client.SubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Leer último valor (100 ms) | `client.TryRead(topic, TimeSpan.FromMilliseconds(100), out double speed)` |
| Listar caché | `client.Topics.Snapshot(50, "equipment/axis/")` |
| Cancelar suscripción | `await client.UnsubscribeAsync(new[] { "line/+/state", "vision/#" });` |
| Eliminar valor de caché | `client.Topics.Forget(topic);` |

<details>
<summary>Más información</summary>

Las suscripciones en ejecución usan QoS 1 y reciben mensajes propios.

Para excluirlos usa `isNoLocal: true` o `rl2_mqtt_subscribe(client, filter, 1, 1)` en C++.

Los filtros iniciales los excluyen.

Publicaciones y respuestas usan QoS 0 de forma predeterminada y las solicitudes QoS 1.

Configura `IsAutoReconnect = true` en `RealLinkModuleConfig` o `config.is_auto_reconnect = 1` en C. Se recuperan las suscripciones al reconectar. Comprueba la antigüedad de la muestra porque pueden faltar mensajes sin retención.

</details>

<a id="payload-size"></a>

### Tamaño de los datos

La longitud restante de MQTT admite 268 435 455 bytes.

Resta la cabecera variable con el tema.

El bróker o el cliente pueden imponer límites menores. .NET envía texto UTF-8, `byte[]` sin cambios y otros valores en JSON.

La caché .NET admite 2048 temas de 16 KiB.

Los mensajes mayores dejan el valor anterior.

Lee los datos grandes al recibirlos y copia `Payload` para conservar binarios.

Los temas Sampled aceptan un número JSON finito de 1 a 64 bytes ASCII.

```csharp
client.OnMessageReceivedAsync += e =>
{
    Console.WriteLine(PayloadHelper.FromString(e.ApplicationMessage));
    return Task.CompletedTask;
};
```

<a id="sampled-loop"></a>

## Combinar Sampled con publicación MQTT directa

Basta un `RealLinkSampledClient`. Registra las salidas numéricas en `writeTopics` y las órdenes en `directPublishTopics`. Envía las órdenes fuera del bucle.

Pasa `RealLinkModuleConfig` al constructor de `RealLinkClient`. Para Sampled usa `RealLinkSampledClient` con `RealLinkSampledModuleConfig`. Ambos se conectan al iniciar.

```csharp
const string input = "equipment/axis/0/speed";
const string output = "equipment/axis/0/current";
var config = new RealLinkSampledModuleConfig(new[] { input }, new[] { output },
    publishInterval: TimeSpan.FromMilliseconds(20),
    maxOutputAge: TimeSpan.FromMilliseconds(150),
    directPublishTopics: new[] { "equipment/controller/state" })
{ ClientId = "controller-0", IsAutoReconnect = true };

using var machine = RealLinkFactory.Create(config);
await machine.StartAsync();
await machine.SubscribeAsync("equipment/vision/+/result");

// En un hilo de trabajo fuera del ciclo
await machine.PublishAsync("equipment/controller/state", "online");

// Dentro del ciclo de control
for (int i = 0; i < 200; i++)
{
    bool fresh = machine.TryRead(input, TimeSpan.FromMilliseconds(100), out double speed);
    if (fresh && speed >= 0)
        await machine.PublishAsync(output, 1.25);
    await Task.Delay(25);
}
await machine.StopAsync();
```

Registre en `directPublishTopics` las publicaciones MQTT directas fuera del ciclo.

Las salidas desconocidas se rechazan sin envío.

Las solicitudes y respuestas son independientes.

Gestione la cancelación y los errores de red por separado.

La escritura termina en memoria local.

El proceso en segundo plano envía la última muestra válida cada `publishInterval` y puede omitir valores intermedios.

Usa un productor por tema, un `double` finito y Retain desactivado.

Desconecta al acabar el ciclo.

MQTT no garantiza tiempo real estricto.

Usa la última lectura para mostrar la velocidad. Asigna un ID único a cada solicitud de inspección para identificar la respuesta. Espera la respuesta fuera del ciclo de control.
