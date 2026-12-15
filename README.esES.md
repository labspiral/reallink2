# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md)

**RealLink2 es una plataforma de comunicación y gestión de módulos para equipos de fabricación de semiconductores y pantallas.** Puedes desarrollar por separado el control de motores y actuadores, la interfaz de operador (HMI), la inspección por visión y el control del láser. Los módulos escritos en .NET, C o C++ intercambian datos mediante MQTT 5 aunque se ejecuten en plataformas distintas.

Imagina una máquina que graba un identificador en cada panel de pantalla. El operador ve en una sola pantalla la posición del panel, el tiempo de marcado, el resultado de la inspección y el número de paneles producidos.

[![RealLink2 · MQTT](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)](https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783)

[Broker](BROKER.esES.md) · [Lanzador](LAUNCHER.esES.md) · [Ejemplos](DEMOS.esES.md) · [Historial de cambios](HISTORY.esES.md) · [Licencias de terceros](THIRDPARTY-LICENSE.esES.md) · [Crear un módulo .NET](DEMOS.esES.md#module-template) · [.NET / Native C API](API.esES.md)

[Manual para desarrolladores](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.esES.docx) · [Presentación del producto en inglés](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Presentación del producto en coreano](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Características

- **Despliegue y operación por proyecto.** Importa las carpetas de publicación en Launcher, define el orden de arranque y comprueba las conexiones. El registro unificado muestra los avisos y errores de todos los módulos en orden cronológico.
- **[Pasarelas](GATEWAY.esES.md)** — Conecte PLC y sistemas de fábrica mediante pasarelas integradas o personalizadas.
- Difusión por tema a varios clientes y cambios de suscripción por lotes en ejecución.
- Peticiones asíncronas o espera síncrona con tiempo límite. **Sampled** — Lee y actualiza el último valor numérico de forma local. Una tarea en segundo plano gestiona MQTT.
- QoS 0 / 1 / 2 · Retain · TCP_NODELAY

[MQTT](#mqtt) · [Inicio rápido](#start) · [Flujo de mensajes MQTT](#flow) · [Sampled](API.esES.md#sampled-loop) · [Ejemplos por plataforma](#examples)

## Cinco módulos para marcar paneles

El módulo de movimiento coloca el panel y el láser graba el identificador. El módulo de visión comprueba con una cámara que se pueda leer. La pasarela lee el contador de producción del PLC. Los cuatro módulos publican sus datos en el broker. La interfaz de usuario se suscribe a los temas que necesita.

```mermaid
flowchart LR
    M["Control de movimiento"] -->|Posición| B["RealLink2 Broker"]
    L["Control láser"] -->|Resultado del trabajo| B
    V["Inspección visual"] -->|Inspección| B
    PLC["PLC"] -->|D101| G["Pasarela"]
    G -->|Cantidad| B
    B -->|Datos suscritos| UI["Interfaz de usuario · HMI"]
```

Todos los temas de la tabla empiezan por `equipment/eq01/`.

| Módulo | Tema | Ejemplo |
| --- | --- | --- |
| Control de movimiento | `motion/X/position` | Publica la posición actual del eje X en mm. |
| Control láser | `laser/process/result` | Indica que el trabajo `L01` duró 125 ms. |
| Inspección visual | `vision/inspection/result` | Publica `PASS` y cero defectos para la imagen `F01`. |
| Pasarela | `state/count` | Lee el recuento de 112 paneles del registro `D101` del PLC y lo publica. |
| Interfaz de usuario (HMI) | `motion/+/position` | Muestra las posiciones de los ejes X e Y con una sola suscripción. |

Otra pantalla puede suscribirse a los mismos temas sin cambiar el emisor.

El controlador local se ocupa del movimiento de precisión y los enclavamientos. Comprueba la antigüedad de la posición almacenada antes de usarla.

## Primeros pasos con los ejemplos

1. Descargue de [GitHub Releases](https://github.com/labspiral/reallink2/releases) el instalador conjunto de RealLink2 Broker y Launcher para Windows x64. Instale primero .NET 10 Desktop Runtime y ASP.NET Core 10 Runtime (x64). Mantenga seleccionadas ambas aplicaciones.
2. Compile `reallink2.sln` en Debug con el SDK de .NET 9 y Visual Studio 2022 17.12 o posterior. NuGet.org proporciona el SDK del cliente.
3. En Broker, pulse **Iniciar bróker**. Utilice una red de pruebas aislada. La dirección predeterminada es `127.0.0.1:1883`.
4. En Launcher, vaya a **Configuración → General → Carpeta de proyectos** y seleccione la carpeta principal indicada abajo. Contiene todos los proyectos. No elija `default` ni `modules`. `bin\Debug\net9.0-windows\projects`
5. Seleccione `default` y pulse **Detectar módulos**. Revise las rutas y los ID, marque `CSharpConsoleApp`, guarde y pulse **Iniciar equipo**.
6. Busque `equipment/console/sequence/cycleHz` en Broker. Si el valor cambia, la consola está enviando datos.

```text
projects/
├── default/
│   ├── modules/
│   │   └── CSharpConsoleApp/CSharpConsoleApp.exe
│   ├── ui/
│   │   └── WinFormsApp/WinFormsApp.exe
│   ├── modules.json
│   ├── mqtt.json
│   ├── gateways/
│   └── logs/
└── RealLink1/
    └── modules/
```

Cada proyecto guarda sus módulos y el orden de inicio en `modules.json`. Launcher busca en ambas carpetas. En aplicaciones de conexión manual, pulse **Conectar** tras arrancar para conectar con MQTT.

[MCP — Consultar el equipo con IA](MCP.esES.md)

[Módulos EXE y DLL de .NET](LAUNCHER.esES.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

## Enviar un resultado de inspección

La cámara de la estación A ha revisado una pieza. Vamos a mostrar en pantalla que ha pasado la inspección.

El **tema** es el nombre acordado entre las dos aplicaciones. Ambas usan `demo/result`.

La **carga útil** es el contenido. JSON pone nombre a cada valor. `station` identifica la estación. `ok` vale `true` si la pieza pasa la prueba y `false` si falla.

```json
{"station":"A","ok":true}
```

1. Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.
2. Abra un cliente de prueba y conéctelo. Suscríbase a `demo/result` para indicar al broker qué mensajes quiere recibir.
3. Conecte otro cliente con un ID diferente. Elija JSON y publique el contenido anterior en `demo/result`. Deje Retain desactivado.
4. En el primer cliente verá `A` y `true`.
5. En el broker, arrastre la fila `demo/result` a [Seguimiento](BROKER.esES.md#watch-list). Cambie `ok` a `false` y vuelva a enviar el mensaje. El valor se actualiza aunque busque otro tema.

### Enviar desde su aplicación

Después de conectar, use uno de estos ejemplos en lugar del segundo cliente.

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[Prueba sin escribir código](BROKER.esES.md) · [.NET / Native C API](API.esES.md) · [Probar JSON con C y C++](DEMOS.esES.md#native-json)

## MQTT

Cada cliente se conecta al bróker, que distribuye los mensajes por tema.

El publicador no necesita conocer las direcciones de destino.

Si la HMI se suscribe a `equipment/axis/+/speed` y el registro a `equipment/axis/#`, ambos reciben el número JSON `12.5` publicado en `equipment/axis/0/speed`.

Acuerda el formato y las unidades, por ejemplo mm/s.

La QoS se aplica a cada conexión.

El nivel 0 entrega como máximo una vez, el 1 al menos una vez con posibles duplicados y el 2 exactamente una vez.

Confirma la ejecución mediante una respuesta.

Retain guarda el último mensaje retenido de cada tema para nuevos suscriptores.

Úsalo para estados y desactívalo en órdenes puntuales.

[MQTT](https://mqtt.org/) · [MQTT 5.0](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)

<a id="start"></a>

## ¿Qué funciones necesitas?

Elige una configuración según las funciones que necesites. Todos los clientes permiten publicar, suscribirse, solicitar una respuesta y registrar mensajes, con o sin interfaz gráfica.

| Funciones | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT y registros | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + inicio, parada y reinicio de estado | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · añade la última muestra numérica local | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Llama a `ConnectAsync` para decidir cuándo conectarte. Para procesar órdenes de inicio, parada y restablecimiento en un EXE, usa `ModuleHost.RunAsync`.

**Ejemplos de clientes** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## Licencia

`SpiralLab.RealLink2` y `SpiralLab.RealLink2.Gateway` son gratuitos para uso comercial. Puedes redistribuir las DLL sin modificar dentro de una aplicación terminada sin coste adicional. No puedes revender los SDK por separado ni modificarlos. (NuGet · `SDK-LICENSE.txt`)

- El uso comercial del bróker de RealLink2 requiere comprar una licencia.
- Si ya tienes una llave de licencia válida de SpiralLab.Sirius3, puedes usar el bróker de RealLink2 gratis, sin compras adicionales.
- Correo electrónico · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Sin una llave de licencia, el bróker funciona en modo de evaluación durante 30 minutos.

[Acuerdo de licencia completo del bróker](LICENSE.esES.md)

## Inicio rápido

Inicia un bróker de prueba MQTT 5 en `127.0.0.1:1883`. En una consola .NET 8 o posterior, agrega el paquete NuGet o el proyecto `SpiralLab.RealLink2` y copia el código en `Program.cs`. Usa un tema sin valor retenido y un ID único por cliente.

[RealLink2 Broker](BROKER.esES.md) · NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`

Este ejemplo se conecta directamente con `RealLinkMqttConfig`. La configuración que pasas a `RealLinkFactory.Create(config)` determina las funciones.

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        var config = new RealLinkMqttConfig { ClientId = "axis-hmi", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        const string topic = "equipment/axis/0/speed";
        var received = new TaskCompletionSource<TopicValue>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic && client.TryRead(topic, out var value))
                received.TrySetResult(value);
            return Task.CompletedTask;
        };

        await client.ConnectAsync();
        await client.SubscribeAsync(new[] { "equipment/axis/+/speed", "equipment/vision/#" });
        await client.PublishAsync(topic, 12.5);
        var sample = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine($"{sample.ReceivedAt:u}  {sample.ReadJson<double>()}");
    }
}
```

Al terminar `PublishAsync` puede que el mensaje aún no haya llegado.

`TryRead` consulta la caché local y devuelve `false` si no hay muestra.

Puede leer un valor antiguo (lectura sucia).

Comprueba `ReceivedAt` o fija una antigüedad máxima.

[Gestión de varios temas](API.esES.md#topics) · [.NET / Native C API](API.esES.md) · [Tamaño de los datos](API.esES.md#payload-size) · [Sampled](API.esES.md#sampled-loop)

<a id="flow"></a>

## Flujo de mensajes MQTT

### Suscribirse · Publicar · Leer último valor

```mermaid
sequenceDiagram
    participant A as Publicador
    participant M as Bróker MQTT
    participant B as Suscriptor
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: Actualizar caché y llamar a OnMessageReceivedAsync
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### Solicitud y respuesta

```mermaid
sequenceDiagram
    participant A as Solicitante
    participant M as Bróker MQTT
    participant B as Servidor de respuesta
    B->>M: Suscribirse al tema de solicitud
    A->>M: Suscribirse al tema de respuesta si hace falta
    A->>M: RequestAsync / Request
    M->>B: Solicitud, tema de respuesta y datos de correlación
    B->>M: ReplyAsync / Reply
    M-->>A: Respuesta con los mismos datos de correlación
```

[RequestAsync / ReplyAsync](API.esES.md#request-example)

## Entornos compatibles

| Componente | Entornos compatibles |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder | Windows Win32 / Win64x · DLL |
| [C](demos/CApp/main.c) · [Python](demos/PythonApp/main.py) · [Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 · `RealLinkClient` |
| Web | HTTP → ASP.NET Core → MQTT |

[Elegir la versión de .NET para los ejemplos](DEMOS.esES.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

<a id="examples"></a>

## Ejemplos por plataforma

- [C# · Consola (.NET 8+)](DEMOS.esES.md#platform-console) · [VB.NET · Consola (.NET 8+)](DEMOS.esES.md#platform-vb) · [WinForms · C#](DEMOS.esES.md#platform-winforms)
- [WPF · C#](DEMOS.esES.md#platform-wpf) · [Servicio de Windows · .NET Worker](DEMOS.esES.md#platform-service) · [MSVC C++ · Consola](DEMOS.esES.md#platform-cpp)
- [MFC · C++](DEMOS.esES.md#platform-mfc) · [C++Builder · VCL](DEMOS.esES.md#platform-builder) · [C17 · Windows](DEMOS.esES.md#platform-c)
- [Python 3 · ctypes](DEMOS.esES.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.esES.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.esES.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). Todos los derechos reservados.
