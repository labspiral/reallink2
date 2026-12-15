# RealLink2 · Ejemplos

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [简体中文](DEMOS.zhCN.md) · [日本語](DEMOS.jaJP.md) · [Deutsch](DEMOS.deDE.md) · [Tiếng Việt](DEMOS.viVN.md)

[README](README.esES.md) · [.NET / Native C API](API.esES.md)

Un módulo es un programa que hace una tarea. El broker lleva los mensajes. Launcher inicia y detiene los programas.

## Primeros pasos

Selecciona el proyecto de inicio en Visual Studio. C y C++ usan la DLL y la biblioteca de importación de `SpiralLab.RealLink2.CApi/lib/x64` o `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp requiere MFC para v143.

Descargue de [GitHub Releases](https://github.com/labspiral/reallink2/releases) el instalador conjunto de RealLink2 Broker y Launcher para Windows x64.

Server y Launcher aparecen seleccionados por defecto.

Desmarca el componente que no necesites.

Instala primero .NET 10 Desktop Runtime y ASP.NET Core 10 Runtime (x64).

Usa una red de pruebas aislada porque el bróker admite conexiones TCP anónimas sin cifrar.

Compila los ejemplos y elige `bin/<Debug|Release>/projects` como raíz de proyectos en los ajustes de Launcher. Selecciona `default` y pulsa **Detectar módulos**.

Selecciona los módulos que necesites y pulsa **Guardar**. Para localizar un ejecutable, selecciona el módulo en la lista y pulsa **Abrir carpeta del módulo**.

Comprueba la conexión en la columna MQTT. Un programa en ejecución puede seguir desconectado.

<details>
<summary>¿Dónde están los programas?</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/net9.0/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/net9.0/ModbusGatewayApp.exe
  modules/AdsGatewayApp/net9.0/AdsGatewayApp.exe
  modules/S7GatewayApp/net9.0/S7GatewayApp.exe
  modules/FinsGatewayApp/net9.0/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/net9.0/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/net9.0/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/net9.0/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  modules/CSharpServiceApp/net9.0-windows/CSharpServiceApp.exe
  modules/VbApp/net9.0-windows/VbApp.exe
  modules/CSharpWebApp/net9.0/CSharpWebApp.exe
  modules/WinFormsApp/net9.0-windows/WinFormsApp.exe
  modules/WpfApp/net9.0-windows/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

Empiece por [CApp](demos/CApp/main.c) o [CppApp](demos/CppApp/CppApp.cpp). Consulte la guía de Launcher para comparar las funciones de inicio, parada y restablecimiento. [Ciclo de vida del módulo](LAUNCHER.esES.md#native-modules)

Launcher reúne los módulos registrados en una sola lista. Arrastra la primera columna para cambiar el orden de inicio.

Arrastra la primera columna para ordenar los módulos en una lista. Launcher inicia los módulos habilitados de arriba abajo y los detiene en orden inverso, también al seleccionar varios. El restablecimiento y la depuración requieren `ModuleHost`.

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="demo-framework"></a>

## Elegir la versión de .NET para los ejemplos

Los paquetes de cliente y de puerta de enlace admiten las cuatro versiones. Los ejemplos usan .NET 9 de forma predeterminada. Para cambiar de versión, abra PowerShell en la carpeta de `reallink2.sln`.

En Visual Studio, elige la versión junto al botón de inicio. En la línea de comandos, usa `-f`. Para WinForms, WPF y el servicio de Windows con .NET 9, usa `-f net9.0-windows`. El SDK 10 o posterior también permite elegir .NET 10.

| Destino | `-f` | Ejemplos |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | Los 14 |
| .NET Framework 4.8.1 | `net481` | 13 sin CSharpWebApp |

### Compilar el ejemplo de consola

Instale el paquete de destino de .NET Framework 4.8.1 en Windows. `CSharpWebApp` usa ASP.NET Core y requiere .NET 8, 9 o 10.

```powershell
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

Inicie el bróker en `127.0.0.1:1883` y ejecute `CSharpConsoleApp`. Con un cliente de prueba conectado, envíe el número `12.5` a `equipment/console/sequence/input`. Verá `25` en `equipment/console/sequence/output`.

### Comprobar la configuración sin PLC

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.` indica que los archivos de configuración y asignación pasaron la prueba. No se establece conexión con el dispositivo.

En Launcher, elija `bin/Release/projects` como carpeta raíz. En Detectar módulos, seleccione una versión por módulo. Los ejemplos usan .NET 9.

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## RealLink2 Broker · `127.0.0.1:1883`

Ejecuta desde la raíz del repositorio en Developer PowerShell.

Con el bróker detenido, crea el proyecto vacío `demo` o copia uno existente en «Nuevo».

Selecciónalo e inicia el bróker.

A partir de entonces puedes usar el segundo comando.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**Configuración → General → Idioma → Guardar** · **Proyecto → Iniciar bróker**

- **Nuevo cliente A → Conectar** → `test/#` → **Suscribirse**
- **Nuevo cliente B → Conectar** → `test/value` → `{"value":12.5}` → **Publicar**
- **A → Recibidos** · **Monitor de temas → Datos**
- **Cerrar servidor** → Se detendrá el bróker y se desconectarán todos los clientes.

<a id="native-json"></a>

## Probar JSON con C y C++

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.esES.md)

1. Compile `CApp` y `CppApp` con la misma configuración. Inicie el broker en `127.0.0.1:1883`. En un cliente de prueba suscríbase a `cApp/ready` y `cppApp/ready`.
2. Ejecute primero `CppApp.exe`. En otra terminal abra la carpeta de salida de CApp y ejecute este comando.

```powershell
.\CApp.exe --check-json
```

CApp envía `{"id":7}` a `cppApp/check`. CppApp responde en la función de recepción. CApp espera hasta dos segundos antes de iniciar el bucle. Pulse Ctrl+C en cada terminal para terminar.

**RealLink2 Broker**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
{
  "ready": true
}
```

Abre [main.c](demos/CApp/main.c). Las dos aplicaciones usan los campos `from` y `value`. `rl2_mqtt_json_encode` los convierte a JSON y `rl2_mqtt_json_decode` los vuelve a leer. CApp muestra primero la respuesta original y luego una copia con sangría mediante `rl2_mqtt_json_dump`.

Con Sampled, registra los temas JSON como `cApp/ready` en `directPublishTopics` o `direct_publish_topics` y publica fuera del bucle. Reserva `writeTopics` y `write_topics` para números.

## [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/CppApp/CppApp.cpp)

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Inicia CppApp y después CSharpConsoleApp. C# publica `b/test` al inicio. C++ devuelve las solicitudes de `cppApp/request` y C# responde en `consoleApp/request`.

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
```

### Probar Sampled en C, C++ y C#

Envía 12.5 a la entrada y comprueba que la salida sea 25. El bucle lee el valor local y una tarea en segundo plano publica el último resultado.

| Ejemplo de Sampled | Leer un número | Publicar un número |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Inicia CApp sin `--once`, CppApp o CSharpConsoleApp. Suscríbete a `equipment/+/sequence/output`. Envía `12.5` una vez sin Retain a la entrada correspondiente. Recibirás `25` varias veces hasta que la muestra cumpla 250 ms.

Tras procesar cada ciclo se llama a `Sleep(1)` o `Thread.Sleep(1)`. Solo la tarea MQTT revisa las salidas cada 10 ms. Puede omitir valores intermedios.

| Ejemplos | Entrada | Salida |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

Envía `4.5` a `input2` y comprueba `9` en `output2`. Con `equipment/+/sequence/+` verás ambos pares.

Usa el prefijo de cada aplicación. `run_cycle` (C/C++) y `RunCycleAsync` (C#) leen tres valores numéricos. `count` solo acepta enteros de 0 a 100. Las funciones de recepción MQTT procesan booleanos JSON y texto UTF-8.

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

Suscríbete a `equipment/+/sequence/cycleHz`.

Cada módulo activo envía aproximadamente una vez por segundo los ciclos por segundo transcurrido, incluso sin entrada.

Se excluye la espera de reinicio.

La frecuencia depende de la carga y la planificación.

Para comparar CApp, CppApp y CSharpConsoleApp, espera a que cada aplicación publique al menos una vez. Busca `equipment/+/sequence/cycleHz` en el broker y pulsa **+ Resultados**. [Seguimiento](BROKER.esES.md#watch-list) muestra una fila por aplicación. La cifra indica cuántas veces se ejecuta el bucle por segundo y puede diferir del número de mensajes MQTT por segundo.

## Clientes de Windows y web

Conecta ambas aplicaciones. Pulsa **Write value** para escribir en una ventana y **Read value** para leer en la otra. Selecciona una fila del registro para ver el JSON.

| Ejemplos | Acción |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp) ↔ [WpfApp](demos/WpfApp) | Intercambia datos en `a/test` y comprueba la respuesta con **Request WPF** o **Request WinForms**. |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | Conecta MFCApp y WinFormsApp. Escribe en `a/test` desde MFCApp y lee el valor en WinFormsApp. Pulsa **Request WinForms** en MFCApp para comprobar la respuesta. |
| [CSharpWebApp](demos/CSharpWebApp) | `http://127.0.0.1:5080` · Suscríbete a `equipment/#`, envía JSON y lee el valor usando el nombre exacto del tema. Inicie CSharpConsoleApp y pulse **Send request** para `consoleApp/request`. La aplicación web espera tres segundos a que llegue la respuesta de `ReplyAsync`. Si vence el plazo, el resultado es incierto. Revise el registro del módulo antes de reintentar. |
| [CSharpServiceApp](demos/CSharpServiceApp) | Responde a `serviceApp/request` como consola o servicio de Windows. |
| [CppBuilderApp](demos/CppBuilderApp) | Abre `CppBuilderApp.cbproj` con C++Builder XE4 o posterior. Al compilar para Win32 o Win64, se copia la DLL junto al EXE. Conéctate, escribe y lee `a/test`. Con CSharpServiceApp en ejecución, pulsa **Request Service**. |

```powershell
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## C · Python · VB.NET · Delphi

Suscríbete a `equipment/demo/+/speed` en el cliente de prueba. Cada ejemplo publica el número JSON `12.5` con QoS 1 sin retención y lo lee. El primer argumento cambia el puerto.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Ejemplos | Componente |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/PythonApp/reallink.py) |
| [VbApp](demos/VbApp/Form1.vb) | WinForms · Connect → Write value → Read value · 12.5 mm/s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/DelphiApp/RealLink2.pas) |

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0-windows --project demos/VbApp
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## Cuándo usar Retain

Publica las mediciones periódicas con `RETAIN=0`. Usa `RETAIN=1` para estados que los nuevos suscriptores necesitan conocer de inmediato, como el modo de funcionamiento actual.

<a id="module-template"></a>

## Crear un módulo .NET

Abra `reallink2.sln` con el SDK de .NET 9 y Visual Studio 2022 (17.12 o posterior). Los ejemplos de .NET de `reallink2.sln` restauran `SpiralLab.RealLink2` desde NuGet.org. Para una pasarela, abre su `.csproj` por separado en la [carpeta gateway](https://github.com/labspiral/reallink2/tree/main/gateway). `SpiralLab.RealLink2.Gateway` también instala el paquete cliente. Cada `.csproj` o `.vbproj` define su ruta de salida y las versiones de los paquetes. `Version="1.*"` selecciona la última versión estable de RealLink2 1.x.

Ejecuta estos comandos en la raíz del repositorio de ejemplos para crear tu propio proyecto `SensorApp` con la plantilla de NuGet.

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

Registra `bin/publish/vision/SensorApp.exe` como `vision` e inícialo. Suscríbete a `inspection/vision/result` y envía el número `42.25` a `inspection/vision/input`. Comprueba en los cinco segundos siguientes que `fresh` sea `true` en el resultado JSON.

[Módulos EXE y DLL de .NET](LAUNCHER.esES.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[Registros](LAUNCHER.esES.md#module-logs) — Use `Microsoft.Extensions.Logging` con `client.Logger.LogInformation("Ready {Topic}", topic)`.

Para ejecución independiente pase un `ILogger` a `RealLinkFactory.Create(config, logger)`.

En código nativo use `rl2_log`.

Registre fuera del ciclo de control.

Si el broker se detiene durante el envío, gestione `IOException`.

La entrega es incierta.

Al reconectar se restauran las suscripciones sin repetir comandos.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

El módulo creado con la plantilla registra el primer resultado publicado y cada reinicio del estado. Pasa `logger: logger` a `GatewayHost.RunModuleAsync` para recibir los mismos diagnósticos en una pasarela independiente.

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.esES.md#gateway-settings) — Asigna datos TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC, Modbus TCP y OPC UA a temas MQTT y funciona como servidor pasivo SECS/GEM. [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

En **Pasarelas → Añadir pasarela**, seleccione el tipo, un ID de módulo único e **Integrada** o **EXE propio**.

Elija el ejecutable publicado para ese tipo.

Launcher pasa la carpeta de la instancia como primer argumento.

Revise ambas pestañas y guarde la configuración y los temas.

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.esES.md) · [Modbus TCP](GATEWAY_MODBUS.esES.md) · [OPC UA Client](GATEWAY_OPCUA.esES.md) · [OPC UA Server](GATEWAY_OPCUASERVER.esES.md) · [SECS/GEM](GATEWAY_SECSGEM.esES.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.esES.md) · [Siemens S7](GATEWAY_S7.esES.md) · [Omron FINS/TCP](GATEWAY_FINS.esES.md)

Para una prueba local, selecciona memoria compartida en el lanzador y usa el nombre del bróker, por defecto `reallink2`. Para ejecutar directamente activa `IsUseSharedMemory`. Usa TCP entre sesiones de Windows. C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 Broker](BROKER.esES.md)

F5 inicia el módulo con los archivos JSON y CSV locales. Revisa las direcciones primero. Usa `--check` para validar sin conexión.

## Ejemplos por plataforma

- MQTT 5 · `127.0.0.1:1883` · [Ejemplos](DEMOS.esES.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- Seleccione el proyecto de inicio en Visual Studio. C y C++ usan la DLL y la biblioteca de importación de `SpiralLab.RealLink2.CApi/lib/x64` o `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp requiere MFC para v143.

<a id="platform-console"></a>

<details>
<summary>C# · Consola (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "equipment/demo/csharp/speed";
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-csharp" });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        IMqtt mqtt = client;
        await client.StartAsync(timeout.Token);
        await mqtt.SubscribeAsync("equipment/demo/+/speed", cancellationToken: timeout.Token);
        await mqtt.PublishAsync(topic, 12.5, cancellationToken: timeout.Token);

        TopicValue sample;
        while (!mqtt.TryRead(topic, out sample))
            await Task.Delay(10, timeout.Token);

        Console.WriteLine(sample.Text);
        await client.StopAsync();
    }
}
```

</details>

<a id="platform-vb"></a>

<details>
<summary>VB.NET · WinForms</summary>

Abra Form1.vb en el diseñador de Visual Studio. Pulse Connect y luego Write value. Cuando aparezca 12.5 en Received, pulse Read value para ver 12.5 mm/s. El controlador de MQTT pone los mensajes en una cola y un temporizador actualiza la lista cada 100 ms. Para probar Request WinForms, conecte primero WinFormsApp.

[Program.vb](demos/VbApp/Program.vb) · [Form1.vb](demos/VbApp/Form1.vb) · [Form1.Designer.vb](demos/VbApp/Form1.Designer.vb)

```vb
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports SpiralLab.RealLink2

Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim config As New RealLinkMqttConfig With {
            .ClientId = "VbApp",
            .IsAutoReconnect = True,
            .IsUseSharedMemory = False,
            .SubscribeTopics = New String() {"a/test", "vbApp/request"}
        }
        Using client As IMqtt = RealLinkFactory.Create(config)
            client.Logger.LogInformation("Opening VbApp")
            Using window As New Form1(client)
                Application.Run(window)
            End Using
        End Using
    End Sub
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

Abre [Form1.cs](demos/WinFormsApp/Form1.cs) en el diseñador de Visual Studio. El constructor sin parámetros crea la interfaz. Main pasa IMqtt en tiempo de ejecución. Pulsa Connect y Write value. Cuando llegue a/test, pulsa Read value para ver 42.

En Form1.cs, la devolución de llamada de MQTT guarda una vista previa en la cola de la ventana. El Windows Forms Timer muestra hasta 32 entradas cada 100 ms. Las solicitudes se responden sin esperar a la pantalla. El fragmento muestra las llamadas principales.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public Form1()
{
    InitializeComponent();
}

public Form1(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, EventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

[Form1.Designer.cs](demos/WinFormsApp/Form1.Designer.cs) · [DemoLogEntry.cs](demos/Shared/DemoLogEntry.cs)

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

Abre [MainWindow.xaml](demos/WpfApp/MainWindow.xaml) en el diseñador de Visual Studio. El constructor sin parámetros crea la interfaz. Main pasa IMqtt en tiempo de ejecución. Pulsa Connect y Write value. Cuando llegue a/test, pulsa Read value para ver 42.

En [MainWindow.xaml.cs](demos/WpfApp/MainWindow.xaml.cs), la devolución de llamada de MQTT guarda una vista previa en la cola de la ventana. El DispatcherTimer muestra hasta 32 entradas cada 100 ms. Las solicitudes se responden sin esperar a la pantalla. El fragmento muestra las llamadas principales.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public MainWindow()
{
    InitializeComponent();
}

public MainWindow(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, RoutedEventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Servicio de Windows · .NET Worker</summary>

Inicia el servicio con el primer bloque y ejecuta el segundo en otra consola .NET 9. [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj) · [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

```csharp
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddWindowsService();
        builder.Services.AddHostedService<StatusWorker>();
        using var host = builder.Build();
        await host.RunAsync();
    }
}

public sealed class StatusWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-service", SubscribeTopics = new[] { "serviceApp/request" }, IsAutoReconnect = true });
        client.RequestReceivedAsync += e =>
            client.ReplyAsync(e.ApplicationMessage, new { ready = true });
        await ModuleHost.RunAsync(client, cancellationToken: stop);
    }
}
```

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        using var client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-hmi" });
        await client.ConnectAsync();
        var reply = await client.RequestAsync("serviceApp/request",
            new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
        Console.WriteLine(PayloadHelper.FromString(reply));
    }
}
```

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · Consola</summary>

C y C++ comparten la API de C en UTF-8 de `reallink2_c.h`.

MSVC enlaza la biblioteca de importación correspondiente.

C++Builder carga las funciones con `GetProcAddress`.

Usa `rl2_module_host_run` para procesar el inicio y la parada o `rl2_mqtt_connect` para conectarte directamente. Al terminar todas las operaciones, libera el identificador con `rl2_mqtt_destroy`. [CppApp](demos/CppApp/CppApp.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

static int start(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    return rl2_mqtt_connect(client);
}

static int stop(void *context)
{
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int online(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

int main()
{
    rl2_config config = {};
    config.client_id = "guide-cpp";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_module_create(&config);
    if (!client) return 1;
    rl2_module hooks = {};
    hooks.context = client;
    hooks.on_starting = start;
    hooks.on_stopping = stop;
    hooks.is_connected = online;
    rl2_module_info info = { "default", {0}, "Inspection", config.client_id };
    int ok = rl2_module_host_run(&hooks, &info, NULL);
    rl2_mqtt_destroy(client);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-mfc"></a>

<details>
<summary>MFC · C++</summary>

Coloca la clase antes de `MFCApp` y sustituye `MainDialog` por `SpeedDialog` en `InitInstance`. [MFCApp](demos/MFCApp/MFCApp.vcxproj) · [resource.h](demos/MFCApp/resource.h) · [DemoClient](demos/MFCApp/DemoClient.cpp) · [MFC v143](DEMOS.esES.md)

```cpp
#include <afxwin.h>
#include <afxdialogex.h>
#include <atlconv.h>
#include "DemoClient.h"
#include "resource.h"

class SpeedDialog : public CDialogEx
{
    DemoClient client{ rl2_config{ "guide-mfc", "127.0.0.1", 1883, 0, nullptr, 1 } };
public:
    SpeedDialog() : CDialogEx(IDD_MFCAPP) {}

    BOOL OnInitDialog() override
    {
        CDialogEx::OnInitDialog();
        GetDlgItem(IDC_REQUEST_WINFORMS)->ShowWindow(SW_HIDE);
        SetTimer(1, 100, nullptr);
        return TRUE;
    }
    afx_msg void OnTimer(UINT_PTR)
    {
        const bool ready = client.is_connected();
        GetDlgItem(IDC_WRITE_VALUE)->EnableWindow(ready);
        GetDlgItem(IDC_DISCONNECT)->EnableWindow(ready);
        SetDlgItemText(IDC_CONNECTION, ready ? L"Connected" : L"Disconnected");
    }

    afx_msg void OnConnect()
    {
        if (!client.connect()) AfxMessageBox(L"connect failed");
    }

    afx_msg void OnWrite()
    {
        if (!client.WriteValue()) AfxMessageBox(L"Check connection");
    }

    afx_msg void OnRead()
    {
        CStringA value;
        if (client.TryReadValue(value))
            SetDlgItemText(IDC_PAYLOAD, CA2W(value, CP_UTF8));
        else
            SetDlgItemText(IDC_PAYLOAD, L"Waiting...");
    }

    afx_msg void OnDisconnect() { client.disconnect(); }
    DECLARE_MESSAGE_MAP()
};

BEGIN_MESSAGE_MAP(SpeedDialog, CDialogEx)
    ON_WM_TIMER()
    ON_BN_CLICKED(IDC_CONNECT, &SpeedDialog::OnConnect)
    ON_BN_CLICKED(IDC_WRITE_VALUE, &SpeedDialog::OnWrite)
    ON_BN_CLICKED(IDC_READ_VALUE, &SpeedDialog::OnRead)
    ON_BN_CLICKED(IDC_DISCONNECT, &SpeedDialog::OnDisconnect)
END_MESSAGE_MAP()
```

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

C y C++ comparten la API de C en UTF-8 de `reallink2_c.h`. MSVC enlaza la biblioteca de importación correspondiente. C++Builder carga las funciones con `GetProcAddress`. [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include "RealLinkApi.h"

bool check_dll(HMODULE dll)
{
    RealLinkApi api;
    if (!api.load(dll)) return false;
    rl2_config config = { 0 };
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = api.create(&config);
    if (!client) return false;
    api.destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Espera a la confirmación de conexión para suscribirte.

Copia los datos al recibirlos y conserva las funciones hasta que termine `rl2_mqtt_destroy`.

Los ejemplos esperan cinco segundos y devuelven un código distinto de cero si fallan. [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/CApp/main.c)

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "equipment/demo/c/speed";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "12.5", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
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

<a id="platform-python"></a>

<details>
<summary>Python 3 · ctypes</summary>

Coloca en la misma carpeta · [main.py](demos/PythonApp/main.py) + [reallink.py](demos/PythonApp/reallink.py) · `SpiralLab.RealLink2.CApi/lib/x64` / `SpiralLab.RealLink2.CApi/lib/Win32`

```python
import json
import queue
from reallink import Client

topic = "equipment/demo/python/speed"
inbox = queue.Queue(maxsize=1)

def on_message(name, payload):
    if name == topic and not inbox.full():
        inbox.put_nowait(payload)

client = Client("guide-python", 1883, on_message)
try:
    client.connect()
    client.subscribe("equipment/demo/+/speed")
    client.publish(topic, json.dumps(12.5))
    print(json.loads(inbox.get(timeout=5)))
finally:
    client.close()
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

Coloca en la misma carpeta · [DelphiApp.dpr](demos/DelphiApp/DelphiApp.dpr) + [RealLink2.pas](demos/DelphiApp/RealLink2.pas) + DLL.

Espera a la confirmación de conexión para suscribirte.

Copia los datos al recibirlos y conserva las funciones hasta que termine `rl2_mqtt_destroy`.

Los ejemplos esperan cinco segundos y devuelven un código distinto de cero si fallan.

```pascal
program SpeedDemo;
{$APPTYPE CONSOLE}
uses Winapi.Windows, System.SysUtils, RealLink2;

var
  Client: Pointer;
  Config: TRealLinkModuleConfig;
  Received: THandle;
  Topic, Speed: UTF8String;
  Sample: array[0..63] of AnsiChar;

procedure OnConnected(Context: Pointer); cdecl;
begin
  if rl2_mqtt_subscribe(Context, PAnsiChar(Topic), 1, 0) <> 0 then
    rl2_mqtt_publish(Context, PAnsiChar(Topic), PAnsiChar(Speed), Length(Speed), 1, 0);
end;

procedure OnMessage(Name: PAnsiChar; Data: Pointer; Bytes: Integer;
  Context: Pointer); cdecl;
begin
  if (Bytes <= 0) or (Bytes >= SizeOf(Sample)) then Exit;
  if WaitForSingleObject(Received, 0) = WAIT_OBJECT_0 then Exit;
  Move(Data^, Sample[0], Bytes);
  Sample[Bytes] := #0;
  SetEvent(Received);
end;

begin
  Topic := 'equipment/demo/delphi/speed';
  Speed := '12.5';
  Received := CreateEvent(nil, True, False, nil);
  if Received = 0 then RaiseLastOSError;
  try
    Config := Default(TRealLinkModuleConfig);
    Config.ClientId := 'guide-delphi';
    Config.IsAutoReconnect := 1;
    Client := rl2_module_create(@Config);
    if Client = nil then raise Exception.Create('Client unavailable');
    if rl2_mqtt_set_callbacks(Client, OnConnected, OnMessage, Client) = 0 then
      raise Exception.Create('Callback registration failed');
    if rl2_mqtt_connect(Client) = 0 then raise Exception.Create('Connect failed');
    if WaitForSingleObject(Received, 5000) <> WAIT_OBJECT_0 then
      raise Exception.Create('Receive timed out');
    Writeln(string(UTF8String(PAnsiChar(@Sample[0]))));
  finally
    if Client <> nil then rl2_mqtt_destroy(Client);
    CloseHandle(Received);
  end;
end.
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

Ejecuta en una página servida por la pasarela. Un 404 indica que aún no llegó el dato. La desconexión afecta a todas las pestañas que comparten la pasarela. [ASP.NET Core](demos/CSharpWebApp/Program.cs) · [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

```javascript
async function send(method, path, body) {
    const response = await fetch("/api/" + path, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error(await response.text());
}

async function readSpeed(topic) {
    const url = "/api/value?topic=" + encodeURIComponent(topic);
    for (let i = 0; i < 50; i++) {
        const response = await fetch(url, { cache: "no-store" });
        if (response.ok) return (await response.json()).text;
        if (response.status !== 404) throw new Error(await response.text());
        await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error("Receive timed out");
}

const topic = "equipment/demo/web/speed";
await send("POST", "connect");
try {
    await send("POST", "watch", { filters: [topic] });
    await send("POST", "publish", { topic, payload: 12.5 });
    console.log(await readSpeed(topic));
    await send("DELETE", "watch?filter=" + encodeURIComponent(topic));
} finally {
    await send("POST", "disconnect");
}
```

</details>
