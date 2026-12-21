# Gestionar módulos en RealLink2 Launcher

[English](LAUNCHER.md) · [한국어](LAUNCHER.koKR.md) · [简体中文](LAUNCHER.zhCN.md) · [日本語](LAUNCHER.jaJP.md) · [Deutsch](LAUNCHER.deDE.md) · [Tiếng Việt](LAUNCHER.viVN.md)

[README](README.esES.md) · [Bróker](BROKER.esES.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [Esquema de temas](#topic-schema) · [Configuración de pasarelas](#gateway-settings) · [.NET / Native C API](API.esES.md)

RealLink2 Launcher (`SpiralLab.RealLink2.Launcher`) inicia y detiene los módulos del equipo y muestra su estado y sus registros.

Descargue de [GitHub Releases](https://github.com/labspiral/reallink2/releases) el instalador conjunto de RealLink2 Broker y Launcher para Windows x64.

Server y Launcher aparecen seleccionados por defecto.

Desmarca el componente que no necesites.

Instala primero .NET 10 Desktop Runtime y ASP.NET Core 10 Runtime (x64).

Usa una red de pruebas aislada porque el bróker admite conexiones TCP anónimas sin cifrar.

Abre **RealLink2 Launcher** desde el escritorio o el menú Inicio de Windows. Si usaste la ruta predeterminada, también puedes ejecutar el siguiente comando.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## Primeros pasos

1. Inicie el bróker de RealLink2. Este se encarga de pasar los mensajes de una aplicación a otra.
2. Elija `default`. Use la detección de módulos para añadir `CApp`. Si la lista está vacía, compile el ejemplo y revise la carpeta del proyecto.
3. Seleccione la fila `CApp` e iníciela con el botón inferior. Compruebe ambas columnas. El programa debe estar en marcha y MQTT conectado.
4. Busque `equipment/c/sequence/cycleHz` en RealLink2 Broker. Indica las vueltas del bucle por segundo. Al detener el módulo seleccionado, el valor deja de actualizarse.

> Al iniciar el equipo se ejecutan todos los módulos habilitados. Para iniciar solo algunos, selecciónelos en la lista y pulse Iniciar.

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="Icono del lanzador de RealLink2"></a>

[![Cinco módulos en ejecución y conectados a MQTT](https://github.com/user-attachments/assets/c090f837-af3b-4550-8da9-6ce0b39e1c9f)](https://github.com/user-attachments/assets/c090f837-af3b-4550-8da9-6ce0b39e1c9f)

<details>
<summary>Tema claro después de restablecer y detener</summary>

El estado del módulo y la conexión MQTT aparecen por separado. Tras **Restablecer**, QualityService queda listo con el mismo PID. Al detener Vision-B, el proceso finaliza y el campo PID queda vacío.

[![Tema claro después de restablecer y detener](https://github.com/user-attachments/assets/556f7f0c-9a68-41be-96ae-387de9be5f3c)](https://github.com/user-attachments/assets/556f7f0c-9a68-41be-96ae-387de9be5f3c)

</details>

## Ejecutar un proyecto de equipo

1. Inicia el bróker de RealLink2. Elige un proyecto en Launcher o crea uno con **Nuevo**. Al volver a abrir la aplicación se selecciona el último proyecto. Los módulos se inician manualmente. Los proyectos de ambas aplicaciones pueden tener nombres distintos.
2. En **Pasarelas**, elige el protocolo y guarda las conexiones MQTT y del dispositivo. Revisa las filas de ejemplo en **Mapeo** antes de iniciar. Cada pasarela usa su propia conexión MQTT y un par de archivos JSON y CSV. Reinicia solo el módulo afectado por los cambios. Comprueba también la calidad y las marcas de tiempo de los datos para verificar la comunicación con el dispositivo.
3. En **Añadir módulo**, indica un ID único y una ruta relativa a la raíz del proyecto seleccionado, por ejemplo `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe`. El archivo del proyecto se ejecuta en su ubicación aunque la carpeta tenga otro nombre. Si eliges un archivo externo, se copia toda la carpeta de publicación en `modules/<ID>/`. Usa una carpeta exclusiva de confianza. Al quitar la entrada se conservan los archivos. Detén el módulo antes de sustituirlos.
4. Arrastre una fila desde la primera columna o use las flechas arriba y abajo. Al iniciar el equipo, los módulos habilitados arrancan de arriba abajo.

   Use ↑ y ↓ para cambiar de fila y Page Up y Page Down para avanzar o retroceder una página. Seleccione varias filas con Ctrl o Mayús. Los botones inferiores actúan solo sobre esas filas. El inicio sigue el orden de la lista. La parada y el restablecimiento siguen el orden inverso. El restablecimiento y la depuración requieren `ModuleHost`. Al cambiar a un proyecto vacío, el lanzador pregunta si desea buscar módulos en su carpeta. Si cancela, la lista queda vacía. Justo después del cambio, pulse Mayús y haga clic en la última fila para seleccionar desde la primera.

Detenga todos los procesos iniciados por el lanzador antes de habilitar, añadir, detectar, reordenar, eliminar o actualizar módulos o configurar pasarelas. Puede seguir buscando, consultando estados y deteniendo módulos.

La flecha junto a **Detener** permite reiniciar. Revisa el proyecto, la cantidad y los ID antes de confirmar la parada o el reinicio. Cancelar mantiene el estado.


   Solo se admite un lanzador por sesión de usuario de Windows. Una segunda instancia muestra un aviso y se cierra. Abra la existente desde la bandeja. El nombre de memoria compartida predeterminado es `reallink2`.

   Los botones del equipo reflejan el progreso. El verde lima indica que todos los módulos habilitados funcionan, el naranja indica actividad parcial o incidencias y el gris indica parada. Seleccione varias filas y use el botón inferior de eliminación o la tecla `Supr`. Revise los ID antes de confirmar. Detenga primero los procesos seleccionados que inició el lanzador. Se conservan los archivos.

5. Antes de cambiar de proyecto, detén los procesos iniciados por Launcher. Al cerrar la ventana, la aplicación permanece en la bandeja. Confirma **Salir** en la bandeja para cerrar los procesos gestionados en orden inverso. Las aplicaciones independientes permanecen abiertas.

Detenga los módulos iniciados y elija la carpeta que contiene `RealLink1` y los demás proyectos en **Configuración → General → Carpeta de proyectos**.

La ruta se guarda en `projects/launcher.json` dentro de la instalación.

Los archivos quedan en su sitio.

En **Detectar módulos** use **Seleccionar todo** o **Deseleccionar todo** antes de registrar.

```text
projects/
  launcher.json
  RealLink1/
    modules.json
    mqtt.json
    logging.json
    logs/
    topics.csv
    gateways/
      PLC01/melsec.json     PLC01/melsec.csv
      Modbus/modbus.json    Modbus/modbus.csv
      OpcUa/opcua.json      OpcUa/opcua.csv
      OpcUaServer/opcuaserver.json    OpcUaServer/opcuaserver.csv
      SecsGem/secsgem.json  SecsGem/secsgem.csv
    modules/
      WinFormsApp/net9.0-windows/WinFormsApp.exe
      CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
      Sensor/EquipmentModule.dll
      Modbus/GatewayApp.exe
```

Limita la escritura a operadores de confianza. RealLink2 Broker guarda SQLite y los registros por separado en `db/<proyecto>/`.

## Averiguar qué ocurrió primero

1. Abra **Alarmas** para consultar errores y avisos activos. Por ejemplo, si Vision pierde la conexión, aparece un aviso. Esperar la primera conexión manual no genera avisos.
2. **Confirmar** registra la hora y mantiene el estado del módulo. La alarma desaparece al resolverse. Si se repite, aumenta el contador y se pide una nueva confirmación.
3. En **Cronología**, compare las barras de estado y los cambios de cada módulo. Use la rueda para ampliar y arrastre en horizontal para desplazarse. **En vivo** muestra el último minuto. Seleccione un punto y pulse **Registros** para ver la entrada en memoria más cercana de ese módulo o **Módulos** para ir a su fila. El número bajo la barra agrupa eventos cercanos. Púlselo para pausar la vista y avanzar por los eventos en orden cronológico. Vuelva al modo en directo para continuar.

Si aparece un aviso de cámara, busque una reconexión del módulo en el [historial de clientes del broker](BROKER.esES.md#sessions). Si la conexión se mantuvo, compare el `CaptureId` de la solicitud y del resultado.

Puede separar ambas pestañas. La cronología conserva los últimos 5000 eventos observados desde que abrió el proyecto. Guarde un ZIP de diagnóstico antes de cambiar de proyecto o cerrar el lanzador si desea conservarlos.

## Actualizar o restaurar un módulo

Antes de actualizar, detenga todos los módulos iniciados por el lanzador.

1. Detenga un módulo, por ejemplo `modules/Vision/Vision.exe`. Seleccione solo su fila y pulse el icono **Actualizar módulo** debajo de la lista. El módulo necesita una carpeta propia. Se excluyen las pasarelas integradas.
2. Elija un ZIP de confianza con `Vision.exe` y sus dependencias en la raíz. Use ZIP para los hosts de aplicaciones .NET. También puede sustituir un EXE autónomo o una DLL de módulo con un único archivo del mismo nombre.
3. Revise las versiones y la plataforma en **Vista previa**. Al confirmar, se guarda la carpeta anterior en `backups/Vision/` dentro del proyecto. El ZIP también reemplaza la configuración local de la carpeta. El módulo queda detenido.
4. Para volver atrás, elija una copia en **Restaurar copia**, revise la vista previa y confirme. También se guarda la carpeta que se sustituye al restaurar.

## Conexión y supervisión

La barra de título muestra la ruta completa del proyecto. La barra de estado del broker indica TCP y el nombre de la memoria compartida. QoS muestra el nivel y el modo de entrega.

Al desplazarse hacia la derecha, el orden, el ID del módulo, el estado y la conexión MQTT permanecen visibles.

Tras la configuración de conexión aparecen los recuentos de avisos y errores, el tiempo de actividad y el uso de recursos.

A la derecha se encuentran los datos de compilación y las rutas.

En RealLink2 Broker y Launcher, selecciona o crea un proyecto arriba a la izquierda.

El engranaje de la derecha abre los ajustes.

Cambia el tema allí o en la barra inferior, entre la versión y el estado.

Cada aplicación guarda su propio tema.

Seleccione un módulo para ver su último aviso y su último error. Pase el puntero sobre las gráficas de CPU, memoria o red para ver la hora local y el valor medido. Los intervalos sin datos quedan en blanco. Consulte el historial completo en la pestaña de registros.

Pasa el puntero sobre la versión para ver el modelo de CPU, los núcleos físicos, los procesadores lógicos, la frecuencia nominal y las capacidades totales y disponibles de RAM y de la unidad del proyecto.

Haz clic izquierdo en el icono de bandeja para abrir la ventana. El menú contextual muestra el estado, los ajustes, la carpeta del proyecto y la salida con confirmación.

**Detectar módulos** muestra los EXE y DLL de módulos .NET sin registrar en la carpeta `modules/` del proyecto seleccionado.

Revisa las rutas, selecciona solo programas de confianza y asigna IDs únicos.

Inícialos después de guardar. [Plantilla](DEMOS.esES.md#module-template)

Los resultados aparecen durante la búsqueda.

Seleccionar o desmarcar todo también afecta a los resultados posteriores.

Cancelar termina sin registrar.

El lanzador detecta los comandos disponibles. Cada carpeta situada directamente en `modules/` ocupa una fila. Si `Camera/` contiene `Debug/Camera.exe` y `Release/Sensor.dll`, elija una ruta en esa fila. **Seleccionar todo** también registra un solo archivo por carpeta. Para ejecutar ambos programas, coloque cada uno en una carpeta distinta dentro de `modules/`.

Launcher comprueba el bróker antes de iniciar o reiniciar módulos. Si no responde, se aplaza toda la operación y los módulos en marcha siguen activos. Inicie el bróker en la dirección indicada y vuelva a pulsar **Iniciar** o **Iniciar equipo**. Las aplicaciones con conexión manual se pueden abrir por separado.

En el modo de configuración del programa, `mqtt.default.json` junto al ejecutable de cada ejemplo de consola indica la dirección que Launcher debe comprobar. Actualice el archivo si cambia la dirección en el código. Los programas sin dirección declarada gestionan su propia conexión.

Selecciona un módulo y pulsa **Abrir carpeta del módulo** en la barra inferior para ver la carpeta del ejecutable en el Explorador.

Si el módulo se inició por separado, se abre la ubicación del proceso en ejecución.

El verde lima indica ejecución y el verde indica conexión MQTT.

El rojo indica desconexión o un broker inaccesible.

Una salida normal aparece en gris.

El tiempo incluye la espera tras restablecer y se congela al salir.

El detalle muestra la hora de inicio y fin.

Confirme el inicio y la parada del equipo. Durante el inicio puede ver el progreso y el tiempo transcurrido, seleccionar filas y consultar registros.

<a id="module-order"></a>

### Orden de los módulos · ZIP de diagnóstico

Coloque `Motion` encima de `Vision` y habilite ambos. Motion arranca primero y Vision se detiene primero. Al reiniciar, el lanzador detiene los módulos seleccionados de abajo arriba y los inicia de arriba abajo. El proyecto guarda el orden en `modules.json`. El módulo que ejecuta la orden debe comprobar que el equipo esté listo.

Guarde el **ZIP de diagnóstico**. Consulte los estados y códigos de salida en `report.json` y los mensajes, excepciones y pilas de llamadas del mismo momento en `events.jsonl`. En `logs/<ID>/` encontrará los registros conservados y los minivolcados. Extraiga el archivo `*.symbols.zip` que acompaña al volcado para obtener los símbolos del momento del fallo.

`symbols/` contiene los PDB que coinciden con las compilaciones instaladas al exportar. `manifest.json` indica los hashes y las causas de las ausencias. Si los volcados están desactivados o no hay símbolos, faltarán esos datos. Revise los registros y la memoria antes de compartirlos.

<a id="health"></a>

### Supervisar el ciclo de control

La columna **Ciclo** muestra el progreso independientemente del proceso y de MQTT. Al finalizar cada ciclo, informe una vez con el mismo módulo entregado al host. La supervisión empieza con la primera llamada. El signo «—» indica que no hay datos.

<a href="https://github.com/user-attachments/assets/545bd6df-ad87-4990-ade5-4146055ddb87"><img src="https://github.com/user-attachments/assets/545bd6df-ad87-4990-ade5-4146055ddb87" width="830" alt="Estado del ciclo de control · Vision"></a>

Vision usa un objetivo de 50 ms en la imagen. Sustituya los 5 ms del ejemplo por el periodo previsto. `ReportCycle` informa del progreso sin fijar el intervalo.

Seleccione el módulo para ver la última señal, el período objetivo, el intervalo medio y máximo, los Hz y el mensaje. Hay demora si la media supera el doble del objetivo o faltan señales durante al menos 3 períodos y 1 segundo. Aparece «Sin señal» tras al menos 10 períodos y 3 segundos. Launcher comprueba el estado en cada actualización y no reinicia el equipo por este motivo.

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### Recuperar un módulo con errores

Si un proceso iniciado por Launcher termina con error o falla su tarea, se selecciona su fila una sola vez.

Solo se borra la búsqueda si oculta esa fila.

Abajo puedes copiar el código de salida y, si están disponibles, la excepción y la pila de llamadas.

Revisa los datos sensibles antes de compartirlos.

La salida normal y el cierre forzado manual mantienen tu selección.

Launcher conserva hasta 4096 caracteres de la salida de error estándar. Si el proceso no comunica una excepción, puede que solo se muestre el código de salida.

[![Informe de fallo](https://github.com/user-attachments/assets/9aa393db-bba5-4fdb-b556-c7043ea3dc08)](https://github.com/user-attachments/assets/9aa393db-bba5-4fdb-b556-c7043ea3dc08)

Copia primero el diagnóstico.

Si falla la tarea y el proceso conserva su PID, corrige la causa y pulsa **Restablecer → Iniciar**.

Si el proceso terminó, pulsa **Iniciar**.

La reconexión automática solo funciona mientras el cliente está en ejecución.

### Conexión al bróker y prioridad

En **Configuración → Red → MQTT global del lanzador**, elige TCP/IP, memoria compartida o la configuración del programa.

`projects/launcher.json` guarda la IP, el puerto y el nombre de la memoria compartida.

Solo se usa el modo seleccionado.

En el mismo equipo, el nombre debe coincidir con el de RealLink2 Broker.

El predeterminado es `reallink2`.

En **Origen MQTT**, **Programa** indica la configuración de la aplicación o del JSON de la pasarela.

**Global**, **Proyecto** y **Módulo** identifican los ajustes que aplica el lanzador.

Se muestra el origen activo o, si el módulo está detenido, el del próximo inicio.

Pasa el cursor sobre la marca `*` para comparar ambos.

Los proyectos nuevos heredan los valores globales.

En proyectos existentes, selecciona **Broker → Predeterminado del lanzador**.

El ajuste del módulo o de la pasarela tiene prioridad sobre `mqtt.json` del proyecto y este sobre la configuración global.

El modo de programa usa directamente el código o el JSON de la pasarela.

Reinicia los módulos afectados para aplicar los cambios.

Selecciona módulos con Ctrl o Mayús y pulsa el engranaje inferior para configurar MQTT en grupo.

Si los ajustes son distintos, elige un modo común antes de guardar.

Los detalles muestran el origen, la conexión actual y los cambios pendientes de reinicio.

La posición central del interruptor de reconexión automática conserva el ajuste del programa.

El estado del bróker sigue al módulo seleccionado o al proyecto.

Pasa el puntero para ver el destino.

Los puertos TCP locales y la memoria compartida se comprueban sin crear clientes.

Pulsa para probar TCP remoto.

Solo el módulo confirma MQTT.

Con los ajustes del programa, el puerto local 1883 es orientativo.

Crea un proyecto vacío o copia la carpeta de otro proyecto con módulos, ajustes MQTT y archivos JSON y CSV de las pasarelas.

Comprueba los ID de cliente y las direcciones antes de ejecutar la copia.

Arrastra las filas para cambiar el orden de inicio.

La parada sigue el orden inverso.

El engranaje superior permite cambiar el idioma, el tema y el intervalo.

Busca por ID de módulo, descripción o ruta.

Selecciona una fila para ver CPU, memoria y tráfico MQTT de los últimos 60 segundos.

TCP y SHM se miden por separado y se excluye el tráfico del dispositivo.

Solo se pueden cerrar a la fuerza procesos del lanzador tras confirmar.

Selecciona la fila con el aviso o error. El panel inferior conserva los saltos de línea y ajusta las líneas largas. Desplázate o arrastra el separador hacia arriba. **Copiar** copia todo el mensaje recibido.

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### Esquema de temas

Abra **Esquema de temas** en el proyecto seleccionado.

El lanzador crea `topics.csv` junto a `modules.json`.

El archivo inicial de `default` contiene 58 ejemplos de ejes, E/S digitales, sensores, actuadores, visión, procesos láser, estado, errores, avisos, recetas y operaciones de HMI.

Los demás proyectos nuevos empiezan vacíos.

Las copias son independientes y se conservan los archivos existentes.

La importación y exportación de CSV se abre en la carpeta del proyecto actual.

1. Busque por tema, módulo, descripción o dirección con `Ctrl+F`. Añada o duplique una fila. Escriba el tema exacto respetando mayúsculas y separe los suscriptores con `;`.
2. Describa la función y anote campos, tipos y límites en `PayloadSpec`. Use ejemplos en `JSON`, `Text`, `Number`, `Integer`, `Boolean` o `Hex`. Para Boolean use `true` o `false` y para Hex pares como `0A FF`. Defina la unidad, QoS y Retain.
3. Guarde con `Ctrl+S`. Exporte la lista completa en CSV UTF-8. **Añadir CSV** incorpora filas nuevas al borrador. Conserve la cabecera y los nombres únicos. Si el archivo cambia externamente, exporte el borrador por separado y vuelva a abrir el editor.
4. Busque `D100` en `default`. MELSEC publica `equipment/eq01/state/temperature` y SECS/GEM lo utiliza como SVID 101. **Abrir o añadir** reutiliza el tema. **Mapeo** permite elegir temas guardados. Cambiar un nombre no modifica la asignación del dispositivo.

Al guardar se comprueban duplicados y la sintaxis de los ejemplos incluso en filas ocultas. `PayloadSpec` documenta el acuerdo. Guardar no envía mensajes ni impone reglas en el bróker.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

En `topics.csv` y en los CSV de las pasarelas, inicie una fila con `;` o `#` para comentarla.

Puede haber espacios delante.

Los símbolos dentro de un campo o entre comillas se conservan.

Al guardar el original se mantienen los comentarios.

**Iniciar ▾ → Visual Studio**

Seleccione un módulo.

**Iniciar depuración** crea un proceso y lo detiene antes de inicializar en el `ModuleHost` actualizado.

**Adjuntar Visual Studio al módulo en ejecución** conserva el proceso.

Use los PDB correspondientes, coloque puntos de interrupción y pulse F5 para continuar.

Si falla, consulte el PID, código de salida, ruta y salida de error en la fila y el registro.

La barra suma CPU, memoria y tráfico TCP de los módulos.

Pase el puntero sobre TCP para ver el tráfico de memoria compartida.

<a id="module-logs"></a>

### Registros

Registros es la última pestaña. Los niveles usan los colores de estado del módulo. Información aparece en verde, advertencia en naranja y error y crítico en rojo.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Use **Abrir en otra ventana** (↗) para consultar los registros junto a la lista de módulos. **Acoplar pestaña** o la × de la ventana devuelve la pestaña con sus filtros.

Filtra los registros por ID de instancia.

Las pasarelas registran inicio y parada (2002, 2003), conexión del dispositivo (2004), fallos de calidad (2005) y recuperación (2006).

Un fallo persistente genera un solo aviso por asignación.

La lista y los detalles muestran la hora local.

Los archivos conservan la hora UTC.

En **Configuración → Registros** elija el nivel mínimo del proyecto y las excepciones por módulo.

Active la vista y los archivos por separado.

Los valores iniciales de `logging.json` son Information, 10.000 filas, 100 MB por archivo y 90 días.

Con el proyecto abierto, Launcher recibe los registros de módulos locales registrados por una canalización con nombre aunque falle MQTT.

Se guardan en `logs/<módulo>/*.jsonl`.

Una cola llena puede perder entradas.

Las entradas nuevas aparecen abajo. **Desplazamiento automático** está activado al inicio. Desactívelo para mantener la posición de lectura mientras llegan registros. **Pausar** detiene la actualización de la lista hasta que la reanude.

<a id="log-filter"></a>

En **Registros → Todos los módulos**, marque Vision y Motion. **Solo seleccionados** muestra sus registros. **Resaltar en la lista** mantiene visibles los demás y enmarca las filas elegidas con bordes redondeados. Borre la selección para ver todo sin resaltar. Ambos modos respetan el nivel y la búsqueda.

<a href="https://github.com/user-attachments/assets/ea5864a2-2b0c-4ca2-bba4-3739f1859b67"><img src="https://github.com/user-attachments/assets/ea5864a2-2b0c-4ca2-bba4-3739f1859b67" width="830" alt="Resaltar registros de varios módulos · Vision + Motion"></a>

Haga doble clic en una fila para abrir el módulo. Exporte las filas mostradas a CSV o JSON.

Filtrar o borrar el historial deja intactos los archivos.

#### Investigar una excepción del módulo

La cámara A agotó el tiempo de espera en el fotograma 42. En .NET, importe `Microsoft.Extensions.Logging` y pase la excepción junto con los valores.

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "Tiempo agotado en el fotograma {Frame} de la cámara {CameraId}", 42, "A");
}
```

Busque `CameraId` o `Frame`. Los detalles y el JSON incluyen el tipo `ExceptionType`, la pila `StackTrace`, la plantilla `MessageTemplate` y los valores `Properties`.

**Configuración → Registros → Guardar minivolcados al fallar** (`EnableDumps`) · La opción está activa por defecto en cada proyecto. El cierre normal, la orden Kill y las excepciones controladas que permiten continuar no generan volcados.

1. Busque `AbnormalExit`. Compruebe el PID, el código de salida y `DumpPath` o `DumpError`.
2. Seleccione un módulo. **Iniciar ▾ → Abrir minivolcado en Visual Studio…**
3. Elija el archivo por hora local, PID y tamaño. El más reciente aparece primero. **Visual Studio** abre el volcado sin reiniciar el módulo. Para localizar el código use el ejecutable y el PDB de la misma compilación.

> `logs/<ID>/crash-*.dmp` · Solo se guarda si el módulo iniciado por Launcher puede avisar antes de salir. Si falla antes de inicializar el SDK o se fuerza el cierre, puede quedar solo el código de salida. Los volcados se conservan tanto tiempo como los registros y pueden contener información confidencial. Restrinja el acceso.

<a id="gateway-settings"></a>

### Configuración de pasarelas

[GEM300](GATEWAY_GEM300.esES.md) · Añada GEM300 en Pasarelas. Configure HSMS pasivo, las recetas y el tiempo de espera. Seleccione el módulo en ejecución y abra HSMS → Tareas.

**Pasarelas → Mapeo**

En **Pasarelas → Añadir pasarela**, seleccione el tipo, un ID de módulo único e **Integrada** o **EXE propio**.

Elija el ejecutable publicado para ese tipo.

Launcher pasa la carpeta de la instancia como primer argumento.

Revise ambas pestañas y guarde la configuración y los temas.

Cada instancia utiliza `projects/RealLink1/gateways/<ID>/`.

Los archivos JSON y CSV de la raíz son plantillas.

Use un ID MQTT, temas de salida y puertos de escucha distintos.

Reinicie solo la instancia modificada.

Verifique por separado PID, MQTT, registros y calidad de los datos.

Configure los temporizadores HSMS, Linktest y el registro de SECS/GEM. Seleccione el módulo en ejecución y pulse **HSMS** para consultar variables, informes, alarmas y tráfico.

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.esES.md) · [Modbus TCP](GATEWAY_MODBUS.esES.md) · [OPC UA Client](GATEWAY_OPCUA.esES.md) · [OPC UA Server](GATEWAY_OPCUASERVER.esES.md) · [SECS/GEM](GATEWAY_SECSGEM.esES.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.esES.md) · [Siemens S7](GATEWAY_S7.esES.md) · [Omron FINS/TCP](GATEWAY_FINS.esES.md)

<a id="native-modules"></a>

### Ciclo de vida del módulo

Launcher reúne los módulos registrados en una sola lista. Arrastra la primera columna para cambiar el orden de inicio.

En aplicaciones .NET sin ventana, pase `client.ShutdownRequested` al host web. Launcher solicita el cierre de la ventana en las aplicaciones de escritorio.

El ID del módulo aparece antes de conectar. Consulta la columna MQTT para comprobar la conexión.

Cada conexión simultánea necesita un ID único.

Los ejemplos de WPF, WinForms, web y MFC usan el ID de registro al iniciarse desde Launcher.

| Funciones | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT y registros | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + inicio, parada y reinicio de estado | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · añade la última muestra numérica local | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

Un solo cliente gestiona MQTT y las órdenes del módulo.

C y C++ comparten la API de C en UTF-8 de `reallink2_c.h`.

MSVC enlaza la biblioteca de importación correspondiente.

C++Builder carga las funciones con `GetProcAddress`.

Usa `rl2_module_host_run` para procesar el inicio y la parada o `rl2_mqtt_connect` para conectarte directamente. Al terminar todas las operaciones, libera el identificador con `rl2_mqtt_destroy`.

El módulo sigue funcionando en `Warning`.

Selecciónelo para leer o copiar el aviso.

En .NET, asigne el mensaje a `WarningMessage` y bórrelo con `null`.

En `Error`, revise `ErrorMessage` y los detalles de la excepción antes de restablecer el módulo y volver a iniciarlo.

En C++ y C, las funciones de la tabla devuelven mensajes en UTF-8.

| [.NET](demos/default/CSharpConsoleApp/Program.cs) | [C](demos/default/CApp/main.c) / [C++](demos/default/CppApp/CppApp.cpp) |
| --- | --- |
| `RealLinkModuleConfig` | `rl2_config` |
| `RealLinkClient` | [`rl2_module`](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| `RealLinkFactory.Create` | `rl2_module_create` / `rl2_module_sampled_create` |
| `ConnectAsync` | `rl2_mqtt_connect` |
| `SubscribeAsync` | `rl2_mqtt_subscribe` |
| `PublishAsync` | `rl2_mqtt_publish` |
| `ModuleHost.LauncherModuleId` | `rl2_module_get_launcher_id` |
| `WarningMessage` | `warning_message` |
| `ErrorMessage` | `error_message` |
| `ModuleHost.RunAsync` | `rl2_module_host_run` |
| `OnInitializeAsync` | `on_initialize` |
| `OnStartingAsync` | `on_starting` |
| `OnStoppingAsync` | `on_stopping` |
| `OnResetAsync` | `on_reset` |
| `IsConnected` | `is_connected` |
| `Dispose` | `on_release` |

El módulo se inicializa antes del primer inicio.

Al restablecerlo, se detiene, borra su estado, vuelve a inicializarse y espera en `Ready` hasta el siguiente inicio.

Las funciones nativas son síncronas.

Ejecute el host fuera del hilo de la interfaz y mantenga el módulo activo hasta que el host termine.

<a id="module-library"></a>

## Módulos EXE y DLL de .NET

Un EXE llama a `ModuleHost.RunAsync` desde `Main`. Una DLL de .NET no necesita `Main`. Launcher inicia un proceso `ModuleHost.exe` por cada instancia de la DLL.

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

Compila una biblioteca de clases de .NET 10 para AnyCPU o x64.

Expón una única clase pública concreta derivada de `RealLinkClient` con un constructor público que reciba `RealLinkModuleConfig`.

El proceso anfitrión proporciona el ID registrado y activa la reconexión automática de forma predeterminada.

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

También puedes crear la configuración en un constructor público sin parámetros.

Para `RealLinkSampledClient`, usa esta opción para pasar los temas y `ClientId` en `RealLinkSampledModuleConfig`.

Distribuye toda la carpeta de publicación.

Con el PDB correspondiente puedes detener la ejecución antes de inicializar o conectar el depurador al proceso en marcha.

Los módulos nativos usan EXE.

## Conectar un módulo

En Windows con .NET 8–10, usa el mismo punto de entrada para F5, la consola y Launcher.

Registra el mismo proyecto e ID.

Para gestionar solo un proceso independiente, deja vacía la ruta del EXE.

La entrada queda excluida inicialmente del inicio colectivo.

Una conexión MQTT por sí sola no permite controlar el ciclo de vida.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // Para el inicio directo, registra el mismo proyecto e ID de módulo en el lanzador.
        var config = new RealLinkModuleConfig { ClientId = "vision", IsAutoReconnect = true };
        using var module = new VisionModule(config);
        await ModuleHost.RunAsync(module, "RealLink1", CancellationToken.None);
    }
}

internal sealed class VisionModule : RealLinkClient
{
    public VisionModule(RealLinkModuleConfig config) : base(config) { }

    protected override async Task OnStartingAsync(CancellationToken token)
    {
        await base.OnStartingAsync(token);
        await SubscribeAsync("vision/input", cancellationToken: token);
    }
}
```

La ejecución directa usa los valores del código.

El lanzador da prioridad al módulo, luego al proyecto y por último a la configuración global.

El modo de programa conserva los valores del código.

TCP y la memoria compartida permiten elegir la reconexión automática.

El nombre del módulo, el cliente MQTT y los registros comparten un ID. Para la ejecución directa, configura `ClientId` en .NET o `client_id` en C. Si registras el programa como `Camera` y lo inicias desde Launcher, el bróker y los registros también mostrarán `Camera`. Cada conexión simultánea necesita un ID único.

El SDK lee los ajustes de Launcher automáticamente. El inicio directo usa el mismo Main. Detén los módulos desde Launcher.

Inicia el broker y ejecuta [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) con F5. Consulta las iteraciones reales por segundo en `equipment/console/sequence/cycleHz`.

Prepara el inicio en `OnInitializeAsync` y `OnStartingAsync` y espera la conexión de la clase base.

Gestiona la cancelación en `ExecuteAsync` y libera los recursos del dispositivo en `finally`.

`IRealLinkModule` ofrece `InitializeAsync`, `StartAsync`, `StopAsync`, `ResetAsync`, `State` y `ErrorMessage`.

Las órdenes usan una canalización local con nombre para el mismo usuario.

Solo el lanzador que creó el proceso puede solicitar su cierre.

Para módulos independientes, el reinicio restablece la tarea y la ejecuta dentro del mismo proceso.

El operador debe revisar los procesos que no responden.

## Publicar y verificar

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

En Launcher, agrega `bin/publish/console/CSharpConsoleApp.exe` al proyecto `default` con el ID `CSharpConsoleApp`. La carpeta de publicación externa se copia al proyecto. Ejecuta una sola instancia por ID.

Detén el módulo antes de sustituir los archivos de la pasarela. Guarda la configuración y las asignaciones en la carpeta del proyecto.

## MCP · Conectar una herramienta de IA en este equipo

[MCP — Consultar el equipo con IA](MCP.esES.md)

`http://127.0.0.1:18771/mcp`

En **Configuración → MCP** del proyecto actual, active el servicio, genere un token, cópielo y guarde. Configure la cabecera `Authorization: Bearer <token>` en el cliente Streamable HTTP. Cada aplicación usa un token propio de 30 días. Renueve al cambiar permisos. Guarde para revocar. La IA puede enviar datos al exterior. La pestaña MCP separable muestra los últimos 250 accesos.

«¿Por qué se retrasó F01?» Consulte `launcher_modules`, `launcher_metrics` y `launcher_logs`. Autorice los detalles para ver texto y pila de llamadas. `launcher_topics` y `launcher_gateway_check` comparan reglas sin conectar dispositivos. Autorice los ID y revise el orden de `launcher_plan`. Use el ticket una vez en 60 segundos con `launcher_execute` y confirme en el equipo.

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
