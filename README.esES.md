# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md)

**RealLink2 es una plataforma de comunicación y gestión de módulos para equipos de fabricación de semiconductores y pantallas.** Puedes desarrollar por separado el control de motores y actuadores, la interfaz de operador (HMI), la inspección por visión y el control del láser. Los módulos escritos en .NET, C o C++ intercambian datos mediante MQTT 5 aunque se ejecuten en plataformas distintas.

[Manual para desarrolladores](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.esES.docx) · [Presentación del producto en inglés](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [Presentación del producto en coreano](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## Introducción a MQTT

MQTT distribuye mensajes por nombre. El nombre es el **tema** y el contenido es la **carga útil**. Si el módulo de movimiento publica `25.0` en `motion/x/position`, tanto el panel del operador como el registro suscritos a ese tema reciben el valor.

## Desarrollo y organización de módulos

Asigna una tarea a cada módulo y acuerda los temas y formatos de datos. La HMI pide un movimiento. El controlador comprueba el equipo y da la orden al eje. Visión comunica el resultado de la inspección y el láser avisa al terminar el marcado.

| Funciones | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT y registros | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + inicio, parada y reinicio de estado | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · añade la última muestra numérica local | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.esES.md) · [Ejemplos](DEMOS.esES.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## Broker

El broker entrega cada mensaje a quienes se han suscrito al tema. Pulse una flecha en la [topología](BROKER.esES.md#topology) para ver los temas de esa ruta. Si un movimiento tarda más de lo previsto, compare los [tiempos de respuesta y las reconexiones](BROKER.esES.md#sessions). [Broker](BROKER.esES.md)

<a href="https://github.com/user-attachments/assets/03136e9c-a9b0-4bdc-82e0-9ebfa8204e43"><img src="https://github.com/user-attachments/assets/03136e9c-a9b0-4bdc-82e0-9ebfa8204e43" width="690" alt="Gráfica y diagnóstico de temas"></a>

## Launcher

El lanzador inicia los módulos activos en el orden de la lista del proyecto y los detiene en orden inverso. Pulse un número en la cronología para recorrer los eventos y abrir el registro más cercano. [Lanzador](LAUNCHER.esES.md) · [MCP](MCP.esES.md)

<a href="https://github.com/user-attachments/assets/545bd6df-ad87-4990-ade5-4146055ddb87"><img src="https://github.com/user-attachments/assets/545bd6df-ad87-4990-ade5-4146055ddb87" width="690" alt="Estado del ciclo de control"></a>

<a id="start"></a>

## Inicio rápido con la solución de ejemplo

1. Descargue de [GitHub Releases](https://github.com/labspiral/reallink2/releases) el instalador conjunto de RealLink2 Broker y Launcher para Windows x64. Instale primero .NET 10 Desktop Runtime y ASP.NET Core 10 Runtime (x64). Mantenga seleccionadas ambas aplicaciones.
2. Compile [reallink2.sln](reallink2.sln) en Debug con el SDK de .NET 9 y Visual Studio 2022 17.12 o posterior. NuGet.org proporciona el SDK del cliente.
3. En Broker, pulse **Iniciar bróker**. Utilice una red de pruebas aislada. La dirección predeterminada es `127.0.0.1:1883`.
4. En Launcher, vaya a **Configuración → General → Carpeta de proyectos** y seleccione la carpeta principal indicada abajo. Contiene todos los proyectos. No elija `default` ni `modules`. `bin\Debug\projects`
5. Seleccione `default` y pulse **Detectar módulos**. Revise las rutas y los ID, marque `CSharpConsoleApp`, guarde y pulse **Iniciar equipo**.
6. Busque `equipment/console/sequence/cycleHz` en Broker. Si el valor cambia, la consola está enviando datos.

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## Ejemplos avanzados

Compila la solución de cada carpeta y selecciona el proyecto correspondiente en Launcher. Registra una sola versión por eje, en C# o en C++. [DEMOS](DEMOS.esES.md#equipment-examples)

| Pantalla | Ejemplo de equipo |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="Consulta los defectos y los recuentos por categoría en el mapa de la oblea."></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>Consulta los defectos y los recuentos por categoría en el mapa de la oblea. |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="Traslada obleas entre puertos pasando por el alineador."></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>Traslada obleas entre puertos pasando por el alineador. |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="Sigue la alineación, el marcado y la inspección de una receta."></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>Sigue la alineación, el marcado y la inspección de una receta. |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="Clasifica las piezas inspeccionadas en la cinta."></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>Clasifica las piezas inspeccionadas en la cinta. |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="Inicia el proceso desde el host y observa los estados de comunicación, control y proceso de GEM."></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>Inicia el proceso desde el host y observa los estados de comunicación, control y proceso de GEM. |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="Pantalla GEM300 con la primera oblea de vuelta en FOUP01, la segunda en la cámara y la tercera en espera."></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>Sigue tres obleas desde el portador FOUP01 hasta la cámara y de vuelta a sus ranuras. [GEM300](GATEWAY_GEM300.esES.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="Compara las dos cámaras para localizar defectos del panel."></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>Compara las dos cámaras para localizar defectos del panel. |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="Compara los registros Modbus TCP con la presión simulada."></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>Compara los registros Modbus TCP con la presión simulada. |

## Flujo de mensajes MQTT

Suscríbete primero a los resultados. Usa `PublishAsync` y `TryRead` si una orden produce varias actualizaciones. Usa `RequestAsync` y `ReplyAsync` para una consulta breve con una sola respuesta.

```mermaid
sequenceDiagram
    participant H as WpfApp
    participant B as Broker
    participant M as CSharpServiceApp
    H->>B: SubscribeAsync motion/x/state, motion/x/position, motion/x/result
    M->>B: SubscribeAsync motion/x/cmd
    H->>B: PublishAsync motion/x/cmd · Move 100
    B->>M: motion/x/cmd
    M->>B: motion/x/state · Moving
    B->>H: Moving
    M->>B: motion/x/position · 25 → 60 → 100
    B->>H: 25 → 60 → 100
    M->>B: motion/x/state · Ready
    B->>H: Ready
    M->>B: motion/x/result
    B->>H: motion/x/result · Completed
```

## Entornos compatibles

| Componente | Entornos compatibles |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder XE4+ | Windows Win32 / Win64 · DLL |
| [C](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| Web | HTTP → ASP.NET Core → MQTT |

[Elegir la versión de .NET para los ejemplos](DEMOS.esES.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## Ejemplos por plataforma

- [C# · Consola (.NET 8+)](DEMOS.esES.md#platform-console) · [VB.NET · WinForms](DEMOS.esES.md#platform-vb) · [WinForms · C#](DEMOS.esES.md#platform-winforms)
- [WPF · C#](DEMOS.esES.md#platform-wpf) · [Servicio de Windows · .NET Worker](DEMOS.esES.md#platform-service) · [MSVC C++ · Consola](DEMOS.esES.md#platform-cpp)
- [MFC · C++](DEMOS.esES.md#platform-mfc) · [C++Builder · VCL](DEMOS.esES.md#platform-builder) · [C17 · Windows](DEMOS.esES.md#platform-c)
- [Python 3 · ctypes](DEMOS.esES.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.esES.md#platform-delphi) · [Web · ASP.NET Core + JavaScript](DEMOS.esES.md#platform-web)

## Uso de una pasarela

En Launcher, abre la sección de pasarelas, elige SECS/GEM · [GEM300](GATEWAY_GEM300.esES.md), OPC UA o Modbus TCP y asigna las direcciones del dispositivo a los temas. [GATEWAY](GATEWAY.esES.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## Licencia

`SpiralLab.RealLink2` y `SpiralLab.RealLink2.Gateway` son gratuitos para uso comercial. Puedes redistribuir las DLL sin modificar dentro de una aplicación terminada sin coste adicional. No puedes revender los SDK por separado ni modificarlos. (NuGet · `SDK-LICENSE.txt`)

- El uso comercial del bróker de RealLink2 requiere comprar una licencia.
- Si ya tienes una llave de licencia válida de SpiralLab.Sirius3, puedes usar el bróker de RealLink2 gratis, sin compras adicionales.
- Correo electrónico · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> Sin una llave de licencia, el bróker funciona en modo de evaluación durante 30 minutos.

[Acuerdo de licencia completo del bróker](LICENSE.esES.md)

[Historial de cambios](HISTORY.esES.md) · [Licencias de terceros](THIRDPARTY-LICENSE.esES.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). Todos los derechos reservados.
