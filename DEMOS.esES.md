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

Empiece por [CApp](demos/default/CApp/main.c) o [CppApp](demos/default/CppApp/CppApp.cpp). Consulte la guía de Launcher para comparar las funciones de inicio, parada y restablecimiento. [Ciclo de vida del módulo](LAUNCHER.esES.md#native-modules)

Launcher reúne los módulos registrados en una sola lista. Arrastra la primera columna para cambiar el orden de inicio.

Arrastra la primera columna para ordenar los módulos en una lista. Launcher inicia los módulos habilitados de arriba abajo y los detiene en orden inverso, también al seleccionar varios. El restablecimiento y la depuración requieren `ModuleHost`.

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## Ponga en marcha una máquina simulada

Consulta las suscripciones en `hmi/Program.cs` y sigue la publicación de `control/cmd` en `hmi/OperatorWindow.xaml.cs`. `Controller.cs` valida la solicitud y asigna el trabajo. `Device.cs` devuelve el resultado con el mismo ID. La HMI lee `state`.

No necesita dispositivos físicos. La HMI envía solicitudes. El controlador comprueba las respuestas y decide el siguiente paso. Empiece con **5 wafers** en el EFEM.

Cada ejemplo contiene su propio código fuente. Si solo copia el EFEM, conserve `demos/example_efem/` y `SpiralLab.RealLink2.CApi/` bajo la misma carpeta raíz. El proyecto de C++ usa los archivos de cabecera y las bibliotecas de la segunda carpeta.

1. Abra una solución de la tabla en Visual Studio. Compile **Debug / x64** con .NET 9 y las herramientas de C++ de MSVC v143. Cada máquina tiene su propio proyecto.
2. Inicie el bróker. En Launcher seleccione `bin/Debug/projects` como carpeta de proyectos. Elija el proyecto, pulse **Detect modules** y registre un ejecutable por carpeta.
3. Para el eje elija **C# o C++**, solo uno. En `efem/modules/efem_motion/`, los archivos `net9.0/motion.exe` y `x64/motion.exe` usan el mismo ID y los mismos temas. Elija .NET 9 para los demás módulos. Registre primero los dispositivos, luego el controlador y la HMI. Pulse **Equipment Start**.
4. En la HMI pulse **Connect → Home**. Cuando aparezca **Referenced**, seleccione una receta y pulse **Start**. **Stop** pausa el proceso y **Resume** lo reanuda. **Warning** muestra una advertencia y **Fault** detiene el proceso. Tras un fallo o al terminar el lote, pulse **Reset → Home**.

| Proyecto y solución | Eje | Qué observar |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | Transporte de obleas entre dos puertos de carga con alineación de la muesca. |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | Marcado virtual y lectura del número de serie. La pieza 4 tiene poco contraste. |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | Cinco estaciones separan tres piezas demasiado anchas. |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | Un host simulado se comunica con la pasarela local por HSMS. Compruebe SVID 101 y CEID 1001. |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | Siga tres obleas hasta la cámara de inspección y de vuelta a sus ranuras. [GEM300](GATEWAY_GEM300.esES.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | Observe la línea oscura del panel 3 y el punto brillante del panel 6 en las dos cámaras. |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | La pasarela Modbus TCP lee HR0–HR2 del PLC virtual. La pieza 4 tiene poca presión. |

<a id="gem-start"></a>

En el ejemplo GEM, seleccione **Home → Remote → Host start**. La HMI debe indicar **Online Remote**. Cuando la pasarela responde a `S2F41 START` con `S2F42 / HCACK 0`, el host simulado publica `{"Id":"d01","Name":"START","HCACK":0}` en `equipment/gem_equipment/01/gem/remote/start` sin Retain. El controlador comprueba el ID de la solicitud pendiente y las condiciones de arranque. Al reconectar el host, vuelve a **Online Local**.

El panel GEM distingue comunicación, autoridad de control y proceso. El host del ejemplo lee los SVID 105, 106 y 107 mediante `S1F3 → S1F4`. En marcha remota muestra `Communicating / Online Remote / Executing`.

Consulte `topics.csv` en el proyecto. Para EFEM suscríbase a `equipment/efem/01/#`. Use un Id nuevo por orden y desactive Retain. El eje se para si no recibe una consigna en 350 ms. La simulación no sustituye los sistemas de seguridad de la máquina.

GEM y PLC usan los puertos TCP locales 15501 y 15502. Copie también las subcarpetas de una compilación normal. Para distribuir un ejecutable con sus archivos JSON y CSV editables en Windows x64, publique como se indica abajo. Se requiere el entorno de ejecución de .NET 9.

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## Inspeccionar una oblea

Inspeccione una oblea simulada de 300 mm sin motores ni cámara. **Motion** mueve la mesa y decide si acepta cada chip. **Vision** clasifica los chips. La **HMI** envía las órdenes del operador y muestra los resultados confirmados por Motion.

1. Compile [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln) e inicie Broker. La solución crea un proyecto independiente llamado `wafer_inspection`.
2. En Launcher, seleccione `bin/Debug/projects` como carpeta de proyectos. Elija `wafer_inspection` y pulse **Detect modules**. Seleccione un ejecutable por carpeta. El ejemplo usa .NET 9.
3. Registre `vision` → `motion` → `hmi` en ese orden y pulse **Equipment Start**. En la HMI, pulse **Connect**. Cuando aparezca **CAM 01 / Online**, pulse **Start**.

Compile con **Debug / x64**. Registre solo una versión de `motion` en Launcher, [C#](demos/example_wafer_inspection/motion/Program.cs) o [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp). Ambas usan el mismo ID y los mismos comandos y generan el mismo mapa y recuento por bin. Use los mismos módulos `vision` y `hmi`.

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop** conserva el mapa. **Resume** continúa con el siguiente chip pendiente. Tras la parada, **Reset** devuelve la mesa al origen y borra el mapa y los contadores. En modo manual, active primero **Chuck vacuum** y luego **Clamp**. Desactívelos en orden inverso.

Active **Low light** para ver la luz amarilla y el aviso W201. La inspección continúa. Durante el barrido, pulse **Simulate camera fault** para omitir una respuesta. Pasados 1,5 segundos, se enciende la luz roja y aparece E201. Pulse **Reset** para recuperarse.

El número de cada chip indica su categoría o Bin. De los 221 chips, 199 son buenos (1), 10 tienen arañazos (2), 7 presentan partículas (3) y 5 tienen bordes astillados (4). Pase el puntero sobre un chip para ver la fila y la columna.

En Broker, suscríbase a `equipment/wafer_inspection/01/#`. Envíe `{"Id":"run01","Name":"Start"}` a `control/cmd` y consulte `control/ack` para saber si se aceptó la orden. Use un ID nuevo cada vez y desactive Retain. Motion coteja los ID de captura de `vision/trigger` y `vision/result`, actualiza `state` y envía el mapa y `BinCounts` en `inspection/result` al terminar.

Si la cámara no responde, busque el mensaje `vision/result` con el ID de captura de `vision/trigger`. Compare las horas de los registros de `motion` y `vision` en Launcher. [Captura por condición y reproducción sin conexión](BROKER.esES.md#trace) · [Resaltar registros de varios módulos](LAUNCHER.esES.md#log-filter)

La primera compilación copia [topics.csv](demos/example_wafer_inspection/topics.csv) para el editor de temas de Launcher. Cambie el formato de mensajes en [Inspection.cs](demos/example_wafer_inspection/Inspection.cs), las reglas de control en [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs) y la cámara simulada en [InspectAsync](demos/example_wafer_inspection/vision/Program.cs).

<a id="motion-demo"></a>

## Simular el movimiento del eje X

En los ejemplos de escritorio, pulsa Connect → Subscribe → Request para consultar el estado de CSharpServiceApp en serviceApp/request. Para mover el eje, pulsa Publish y comprueba el ID en motion/x/result. MFCApp.cpp llama directamente a la API de C.

1. Inicia el broker y ejecuta **CSharpServiceApp**. El movimiento simulado parte de cero cada vez y no requiere equipos físicos.

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. Abre **WinFormsApp**, **VbApp**, **WpfApp**, **MFCApp** o **CppBuilderApp**. Pulsa **Connect** y luego **Subscribe** para recibir el estado, la posición y el resultado antes de enviar la orden.
3. Deja el destino en 100 y pulsa **Publish** una vez. Usa un ID nuevo para cada orden y desactiva Retain. El ejemplo usa `m01`.

```json
{"id":"m01","command":"Move","position":100}
```

En [Transacciones](BROKER.esES.md#sessions) del broker, busque el ID real del comando. Una vez alcanzada la posición 100, `Completed` con el mismo ID en `motion/x/result` confirma el fin del movimiento. Si se agota el tiempo, compare las horas de reconexión con el registro del lanzador.

```mermaid
sequenceDiagram
    participant App as WinFormsApp
    participant Broker
    participant Service as CSharpServiceApp
    App->>Broker: motion/x/cmd · Move 100 (m01)
    Broker->>Service: Move 100 (m01)
    Service->>Broker: Moving
    Broker->>App: motion/x/state · Moving
    Service->>Broker: 25.0
    Broker->>App: motion/x/position · 25.0
    Service->>Broker: 60.0
    Broker->>App: motion/x/position · 60.0
    Service->>Broker: 100.0
    Broker->>App: motion/x/position · 100.0
    Service->>Broker: Ready
    Broker->>App: motion/x/state · Ready
    Service->>Broker: Completed (m01)
    Broker->>App: motion/x/result · Completed (m01)
```

Con **Auto read** la pantalla lee los últimos valores cada 100 ms. Pulsa **Read** para leerlos una vez. Comprueba que el resultado sea `Completed` y que el ID coincida con el enviado. El estado `Ready` por sí solo no identifica la orden.

```json
{"id":"m01","status":"Completed","position":100.0}
```

La pantalla muestra el último valor recibido y puede saltarse posiciones intermedias. Consulta el historial del broker para ver los mensajes. Otra orden durante el movimiento recibe `Busy`. Un destino fuera del intervalo de 0 a 1000 recibe `Rejected`. Si se corta la conexión, comprueba el estado del eje antes de enviar otra orden.

Puedes repetir la prueba con **CSharpWebApp** en `http://127.0.0.1:5080`. **Send request** consulta el estado del servicio en `serviceApp/request` y espera hasta tres segundos. Funciona incluso durante el movimiento. Comprueba el resultado del movimiento en `motion/x/result`.

[API · Para qué sirven los cuatro temas](API.esES.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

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
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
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
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**Configuración → General → Idioma → Guardar** · **Proyecto → Iniciar bróker**

- **Nuevo cliente A → Conectar** → `test/#` → **Suscribirse**
- **Nuevo cliente B → Conectar** → `test/value` → `{"value":12.5}` → **Publicar**
- **A → Recibidos** · **Monitor de temas → Datos**
- **Cerrar servidor** → Se detendrá el bróker y se desconectarán todos los clientes.

<a id="native-json"></a>

## Probar JSON con C y C++

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.esES.md)

1. Compile `CApp` y `CppApp` con la misma configuración. Inicie el broker en `127.0.0.1:1883`. En un cliente de prueba suscríbase a `cApp/ready` y `cppApp/ready`.
2. Inicia CppApp y luego CApp sin argumentos. En Launcher, coloca CppApp encima de CApp.

Antes del bucle, CApp envía {"id":7} a cppApp/check y espera hasta 500 ms. CppApp responde con {"ready":true}. El bucle comienza incluso sin respuesta.

**RealLink2 Broker**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

El aviso de inicio usa rl2_mqtt_json_encode y rl2_mqtt_json_decode. Puedes dar formato a una copia con rl2_mqtt_json_dump.

Con Sampled, registra los temas JSON como `cApp/ready` en `directPublishTopics` o `direct_publish_topics` y publica fuera del bucle. Reserva `writeTopics` y `write_topics` para números.

## [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/default/CppApp/CppApp.cpp)

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Inicia CppApp y después CSharpConsoleApp. C# publica `b/test` al inicio. C++ devuelve las solicitudes de `cppApp/request` y C# responde en `consoleApp/request`.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpConsoleApp
```

### Probar Sampled en C, C++ y C#

Envía 12.5 a la entrada y comprueba que la salida sea 25. El bucle lee el valor local y una tarea en segundo plano publica el último resultado.

| Ejemplo de Sampled | Leer un número | Publicar un número |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Inicia CApp, CppApp o CSharpConsoleApp. Suscríbete a `equipment/+/sequence/output`. Envía `12.5` una vez sin Retain a la entrada correspondiente. Recibirás `25` varias veces hasta que la muestra cumpla 250 ms.

Tras procesar cada ciclo se llama a `Sleep(1)` o `Thread.Sleep(1)`. Solo la tarea MQTT revisa las salidas cada 10 ms. Puede omitir valores intermedios.

La estación de inspección mide dos radios de la oblea en mm. Envía 75 a input y lee el diámetro 150 en output. El otro eje usa input2 y output2. Con 37 obleas inspeccionadas en count, remaining indica que quedan 63 de 100.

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

| Ejemplos | Acción |
| --- | --- |
| [CSharpServiceApp](#platform-service) | Suscríbete a `motion/x/cmd` y `serviceApp/request` al iniciar. Publica el progreso del movimiento y usa `ReplyAsync` solo para consultas breves independientes. |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · Después de recibir un mensaje, lee los valores locales con `TryRead`. El temporizador solo regula la actualización de la pantalla. |
| [MFCApp](#platform-mfc) | La función de recepción guarda los últimos textos del estado y del resultado. Lee la posición numérica con el SDK. El último 0 al publicar desactiva Retain. |
| [CppBuilderApp](#platform-builder) | Compila para Win32 o Win64 con C++Builder XE4 o posterior. El proyecto copia la DLL correspondiente. |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.esES.md#request-example) |

<a id="speed-demo"></a>

## Leer la velocidad de la cinta con Python y Delphi

Suscríbete a equipment/demo/+/speed en el broker. Cada aplicación publica 12.5 mm/s sin Retain y lee el valor recibido con rl2_mqtt_try_read. Cambia el puerto en Launcher.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Ejemplos | Componente |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/default/PythonApp/reallink.py) |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas) |

```powershell
python demos/default/PythonApp/main.py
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

[Módulos EXE y DLL de .NET](LAUNCHER.esES.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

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

`Program.cs` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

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

[Program.vb](demos/default/VbApp/Program.vb) · [Form1.vb](demos/default/VbApp/Form1.vb) · [Form1.Designer.vb](demos/default/VbApp/Form1.Designer.vb)

[Connect → Subscribe → Publish](#motion-demo)

```vbnet
Await client.ConnectAsync()
Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result"})

Dim id As String = Guid.NewGuid().ToString("N")
Dim move = New With {.id = id, .command = "Move", .position = 100}
client.Topics.Forget("motion/x/result")
Await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce)
```

Después de recibir un mensaje, lee los valores locales con `TryRead`. El temporizador solo regula la actualización de la pantalla.

```vbnet
Dim value As TopicValue = Nothing
If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[Program.cs](demos/default/WinFormsApp/Program.cs) · [Form1.cs](demos/default/WinFormsApp/Form1.cs) · [Form1.Designer.cs](demos/default/WinFormsApp/Form1.Designer.cs)

[Connect → Subscribe → Publish](#motion-demo)

```csharp
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });

string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

Después de recibir un mensaje, lee los valores locales con `TryRead`. El temporizador solo regula la actualización de la pantalla.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[Program.cs](demos/default/WpfApp/Program.cs) · [MainWindow.xaml](demos/default/WpfApp/MainWindow.xaml) · [MainWindow.xaml.cs](demos/default/WpfApp/MainWindow.xaml.cs)

[Connect → Subscribe → Publish](#platform-winforms) · Después de recibir un mensaje, lee los valores locales con `TryRead`. El temporizador solo regula la actualización de la pantalla.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

Con **Auto read** la pantalla lee los últimos valores cada 100 ms. Pulsa **Read** para leerlos una vez. Comprueba que el resultado sea `Completed` y que el ID coincida con el enviado. El estado `Ready` por sí solo no identifica la orden.

</details>

<a id="platform-service"></a>

<details>
<summary>Servicio de Windows · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

Suscríbete a `motion/x/cmd` y `serviceApp/request` al iniciar. Publica el progreso del movimiento y usa `ReplyAsync` solo para consultas breves independientes.

```csharp
await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
```

```csharp
await PublishAsync("motion/x/result", new { id, status = "Completed", position = target },
    Qos, cancellationToken: token);
```

[motion/x/cmd → motion/x/result](#motion-demo)

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · Consola</summary>

C y C++ comparten la API de C en UTF-8 de `reallink2_c.h`.

MSVC enlaza la biblioteca de importación correspondiente.

C++Builder carga las funciones con `GetProcAddress`.

Usa `rl2_module_host_run` para procesar el inicio y la parada o `rl2_mqtt_connect` para conectarte directamente. Al terminar todas las operaciones, libera el identificador con `rl2_mqtt_destroy`. [CppApp](demos/default/CppApp/CppApp.cpp)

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

[MFCApp.cpp](demos/default/MFCApp/MFCApp.cpp) · [MFCApp.vcxproj](demos/default/MFCApp/MFCApp.vcxproj)

La función de recepción guarda los últimos textos del estado y del resultado. Lee la posición numérica con el SDK. El último 0 al publicar desactiva Retain.

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

Deja el destino en 100 y pulsa **Publish** una vez. Usa un ID nuevo para cada orden y desactiva Retain. El ejemplo usa `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

Compila para Win32 o Win64 con C++Builder XE4 o posterior. El proyecto copia la DLL correspondiente. La función de recepción guarda los últimos textos del estado y del resultado. Lee la posición numérica con el SDK. El último 0 al publicar desactiva Retain.

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

Deja el destino en 100 y pulsa **Publish** una vez. Usa un ID nuevo para cada orden y desactiva Retain. El ejemplo usa `m01`. [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Espera a la confirmación de conexión para suscribirte.

Copia los datos al recibirlos y conserva las funciones hasta que termine `rl2_mqtt_destroy`.

Los ejemplos esperan cinco segundos y devuelven un código distinto de cero si fallan. [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c)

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

[main.py](demos/default/PythonApp/main.py) · [reallink.py](demos/default/PythonApp/reallink.py)

El fragmento empieza tras la conexión. El ejemplo comprueba cada llamada, espera hasta cinco segundos para recibir el mensaje y se desconecta al detenerse.

```python
speed = ct.c_double()
if api.rl2_mqtt_subscribe(client, topic, 1, 0):
    if api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        deadline = time.monotonic() + 5
        while time.monotonic() < deadline:
            if api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
                print(speed.value)
                break
            time.sleep(0.01)
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

[DelphiApp.dpr](demos/default/DelphiApp/DelphiApp.dpr) · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)

El fragmento empieza tras la conexión. El ejemplo comprueba cada llamada, espera hasta cinco segundos para recibir el mensaje y se desconecta al detenerse.

```pascal
if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
Deadline := GetTickCount64 + 5000;
while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
begin
  if GetTickCount64 >= Deadline then Exit;
  Sleep(10);
end;
Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
```

</details>

<a id="platform-web"></a>

<details>
<summary>Web · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

Puedes repetir la prueba con **CSharpWebApp** en `http://127.0.0.1:5080`. **Send request** consulta el estado del servicio en `serviceApp/request` y espera hasta tres segundos. Funciona incluso durante el movimiento. Comprueba el resultado del movimiento en `motion/x/result`.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
