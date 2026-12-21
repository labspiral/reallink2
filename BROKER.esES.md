# Usar el bróker MQTT de RealLink2

[English](BROKER.md) · [한국어](BROKER.koKR.md) · [简体中文](BROKER.zhCN.md) · [日本語](BROKER.jaJP.md) · [Deutsch](BROKER.deDE.md) · [Tiếng Việt](BROKER.viVN.md)

[README](README.esES.md) · [Inicio rápido](README.esES.md#start) · [Lanzador](LAUNCHER.esES.md) · [Ejemplos](DEMOS.esES.md)

RealLink2 Broker (`SpiralLab.RealLink2.Broker`) distribuye mensajes MQTT y almacena los valores retenidos. Gestiona los módulos y las asignaciones de las pasarelas en el [lanzador](LAUNCHER.esES.md).

La pestaña **Temas** está visible incluso antes de crear un cliente de prueba.

## Instalar e iniciar el bróker

Descargue de [GitHub Releases](https://github.com/labspiral/reallink2/releases) el instalador conjunto de RealLink2 Broker y Launcher para Windows x64.

Server y Launcher aparecen seleccionados por defecto.

Desmarca el componente que no necesites.

Instala primero .NET 10 Desktop Runtime y ASP.NET Core 10 Runtime (x64).

Usa una red de pruebas aislada porque el bróker admite conexiones TCP anónimas sin cifrar.

Abre **RealLink2 Broker** desde el escritorio o el menú Inicio de Windows. Si usaste la ruta predeterminada, también puedes ejecutar el siguiente comando.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

1. **Proyecto → Iniciar bróker** · `127.0.0.1:1883`
2. Tras el inicio rápido, selecciona `equipment/axis/0/speed` para ver `12.5`. Haz clic en la cabecera para ordenar o arrastra el borde para cambiar el ancho. La selección y los cambios usan colores distintos. Activa la lista de clientes o cambia el tema en la barra de estado.
3. Al cerrar la ventana, el bróker sigue en la bandeja. Pasa el cursor para ver el estado y los clientes, o haz clic para abrir. Confirma la salida en el menú contextual. La versión aparece en el menú y en la barra de estado.

<a href="https://github.com/user-attachments/assets/03136e9c-a9b0-4bdc-82e0-9ebfa8204e43"><img src="https://github.com/user-attachments/assets/03136e9c-a9b0-4bdc-82e0-9ebfa8204e43" width="760" alt="Gráfica y diagnóstico de temas"></a>

## Licencia y evaluación del bróker

Si ya tienes una llave de licencia válida de SpiralLab.Sirius3, puedes usar el bróker de RealLink2 gratis, sin compras adicionales.

[Acuerdo de licencia completo del bróker](LICENSE.esES.md)

Solo el bróker comprueba la llave USB. Una llave válida permite usarlo sin límite de tiempo. Sin la llave, un aviso indica que se inicia la evaluación de 30 minutos. La barra de estado muestra el tiempo restante. Cambiar de proyecto o reiniciar la escucha no reinicia el contador. Al terminar, el bróker interrumpe la comunicación, muestra un aviso y se cierra automáticamente a los 10 segundos, incluso en la bandeja del sistema.

## Prueba sin escribir código

La cámara de la estación A ha revisado una pieza. Vamos a mostrar en pantalla que ha pasado la inspección.

El **tema** es el nombre acordado entre las dos aplicaciones. Ambas usan `demo/result`.

La **carga útil** es el contenido. JSON pone nombre a cada valor. `station` identifica la estación. `ok` vale `true` si la pieza pasa la prueba y `false` si falla.

```json
{"station":"A","ok":true}
```

1. Abra un cliente de prueba y conéctelo. Suscríbase a `demo/result` para indicar al broker qué mensajes quiere recibir.
2. Conecte otro cliente con un ID diferente. Elija JSON y publique el contenido anterior en `demo/result`. Deje Retain desactivado.
3. En el primer cliente verá `A` y `true`. Cambie `true` por `false`, vuelva a enviar y compruebe el resultado.

Con QoS 1 el broker confirma la recepción. El mismo mensaje puede llegar dos veces. Con Retain desactivado, el broker no guarda este mensaje para futuros suscriptores.

> ¿No aparece nada? Revise la dirección, el puerto y las mayúsculas del tema. Con Retain desactivado, quien se suscribe después no recibe los mensajes anteriores. Suscríbase y vuelva a enviar.

[.NET / Native C API](API.esES.md)

## ¿Para qué sirven los botones?

Pasa el cursor sobre un icono para ver su función. El engranaje abre la configuración. En el editor de carga útil, el disquete guarda el contenido y el reloj recupera el último envío.

- **Buscar temas** · Busca por nombre o filtro MQTT. Usa + para un nivel, # para los niveles restantes y OR para separar alternativas. `motor OR line/+/state OR vision/#`
- **Borrar historial** · Borra el historial. Conserva la lista de seguimiento y los valores retenidos.
- **Vista de datos** · Hasta 8192 temas con vista previa de 1,024 Bytes o 4,096 Bytes desde el siguiente mensaje al añadir un tema al seguimiento.
  - Un doble clic en el historial muestra hasta 262,144 Bytes de datos y JSON.
  - Los detalles antiguos caducan al llenarse el búfer.
  - La pausa solo afecta a la pantalla.
- **Ampliar** · Abre una instantánea en una ventana de tamaño ajustable · `Ctrl+F` → Buscar en los datos · `F3` → Siguiente · **Ajustar líneas**

En **Tráfico**, en la lista de recepción del cliente de prueba y en la actividad de MCP, las entradas nuevas se añaden al final. Al subir se mantiene la posición de lectura. Vuelve al final para seguir las entradas nuevas.

<a id="watch-list"></a>

## Ver varios valores a la vez

La pestaña **Seguimiento** de la parte inferior muestra los últimos valores de varios temas. No necesitas crear un cliente de prueba ni suscribirte por separado.

1. Arrastra la fila `equipment/axis/0/speed` desde **Temas** hasta **Seguimiento**. También puedes hacer clic derecho y elegir **Añadir a seguimiento** o seleccionar la fila y pulsar `Insert`.
2. Envía `12.5` y luego `13` al mismo tema. Si el resaltado está activo, el `13` de **Último valor** se ilumina unos dos segundos. Al enviar de nuevo `13`, la hora de **Última recepción** se ilumina medio segundo. En el monitor y en la lista de vigilancia, la fila seleccionada conserva su color. Un recuadro redondeado indica la actualización. En la fila seleccionada solo se resalta el borde de la celda.

- Para añadir un tema antes del primer mensaje, escribe el nombre exacto en la búsqueda y pulsa `Enter` si no hay resultados. Si solo hay coincidencias parciales, `Enter` no añade nada.
- Busca `equipment/axis/+/speed` y pulsa **+ Resultados**. Solo se añaden las coincidencias actuales, sin duplicados. Repite la operación para añadir ejes nuevos. Borrar la búsqueda conserva la lista.
- Arrastra una fila o selecciónala y pulsa `Alt+↑` o `Alt+↓` para cambiar el orden. Pulsa **↗** para abrir una ventana independiente. También puedes arrastrar temas a esa ventana. Al cerrarla, la lista vuelve a su pestaña.
- La celda muestra una línea de texto de los primeros 256 bytes. Haz doble clic en una fila para ver el contenido de ese instante. Al pausar el monitor también se pausa la lista. MQTT sigue funcionando.
- Selecciona filas con `Ctrl` o `Mayús` y pulsa **Eliminar** o la tecla `Supr`. **Eliminar todo** pide confirmación. En ambos casos se conservan los temas y los valores retenidos.

Cada proyecto guarda la lista y su orden. Tras reiniciar, los valores retenidos vigentes aparecen enseguida. Las demás filas esperan nuevos mensajes.

<a id="trend"></a>

## Gráficas y diagnóstico de temas

**Seguimiento** y **Tendencia** comparten pestaña. Si no ha añadido señales, seleccione una fila numérica o booleana para ver su gráfica. Use ↗ para separar cualquiera de los dos paneles.

Seleccione un tema o arrastre una fila de seguimiento a **Tendencia**. Para `{"axis":{"x":25},"ready":true}`, añada `axis.x` y `ready` por separado. Deje vacío el campo para un número o booleano simple. Cada señal usa su propia escala desde el siguiente mensaje.

Añada las señales y envíe estos valores en orden. La posición sube y la señal de disponibilidad baja de 1 a 0.

```json
{"axis":{"x":25},"ready":true}
```

```json
{"axis":{"x":60},"ready":false}
```

Haga clic para pausar y mueva el ratón para medir el tiempo desde el punto elegido. Use Ctrl y la rueda para desplazarse, cambie el intervalo para ampliar y exporte el tramo visible a CSV. Se guardan hasta 8.192 muestras de cada una de las 8 señales. Una omisión en pantalla no demuestra una pérdida en MQTT.

En **Diagnóstico**, abra `topics.csv` del proyecto de Launcher. Revise temas sin publicaciones observadas, falta de suscriptores, varios emisores en 30 segundos y diferencias de formato o Retain. Los filtros coincidentes de clientes conectados incluyen `+` y `#`. No confirman que la aplicación procesara el mensaje. Se comprueban mensajes completos nuevos de hasta 64 KiB y solo el tipo raíz de JSON.

El período se guarda por proyecto y no modifica la frecuencia de publicación. Seleccione una fila y aplique `100` ms. Un intervalo superior a 300 ms indica retraso. Si la frecuencia supera el doble del objetivo (al menos 3 mensajes), el aviso dura 3 segundos. Para eventos use `0`.

<a href="https://github.com/user-attachments/assets/c07e7f0e-479a-475f-8e2e-158154e0c154"><img src="https://github.com/user-attachments/assets/c07e7f0e-479a-475f-8e2e-158154e0c154" width="830" alt="Gráfica y diagnóstico de temas · test/axis/x"></a>

<a id="sessions"></a>

## Buscar una respuesta que falta

Seleccione un módulo en **Topología**. **Diagnóstico** indica el intervalo medio y máximo entre mensajes. El jitter es la desviación estándar de los intervalos. Tres reconexiones en un minuto indican inestabilidad. Inactivo indica que no se ha observado tráfico reciente.

Seleccione una fila de **Clientes**. La barra muestra conexiones, cortes y cambios de suscripción. Al desconectar, Δt indica la duración de la sesión. Al reconectar indica el tiempo sin conexión. Se conservan los últimos 4.096 eventos.

**Transacciones** empareja mensajes MQTT 5 por tema de respuesta y datos de correlación. Para JSON, envíe `{"id":"m7","command":"Move","position":100}` a `motion/x/cmd` y devuelva el mismo `id` en `motion/x/result`. ≈ indica un avance inferido. Si vence el plazo sin observar una respuesta, compruebe la máquina antes de repetir el envío.

Para otros temas cargue este CSV en **Diagnóstico → Esquema de temas**. Devuelva el mismo `CaptureId` en el resultado. Separe los temas de progreso con `|`.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description,ResultTopic,IdField,TimeoutMs,ProgressTopics
vision/trigger,motion,vision,JSON,CaptureId,"{""CaptureId"":42}",,1,false,Camera,vision/result,CaptureId,2000,vision/state
```

El proyecto guarda los intervalos, el plazo y las asignaciones en `monitor.json`. Cada sesión comienza sin historial. Se guardan 1.024 transacciones de hasta 24 pasos. Se omiten los comandos retenidos y se analiza JSON completo de hasta 64 KiB.

<a id="retained-example"></a>

## Por qué el nuevo suscriptor recibe un valor anterior

1. En un proyecto de prueba aparte, active **Retener** y publique el primer mensaje en `test/fields`.

   `{"axis":{"x":12},"flags":[true,false]}`

2. En **Temas → Explorar**, abra `test` y seleccione `fields`. Active **Comparar** en **Datos → Campos** para tomar como referencia hasta 512 campos. Las demás ramas siguen abiertas. Use ← y → para contraer y expandir. Pulse `#` para ver todos los temas. Use ↑ y ↓ para cambiar de fila y Page Up y Page Down para avanzar o retroceder una página.
3. Desactive la retención y publique el segundo mensaje en el mismo tema. `/axis/x` pasa de 12 a 55. Desaparecen ambos elementos de `flags`.

   `{"axis":{"x":55}}`

4. Actualice **Retener** y suscríbase con un nuevo cliente. El último mensaje contiene 55, pero el cliente recibe el valor guardado de 12.

Para borrar la prueba, detenga el broker, seleccione solo `test/fields` en **Retener** y confirme la eliminación. Se conservan el nombre del tema y su seguimiento.

<a id="topology"></a>

## Topología · Traza de mensajes

Conecte dos clientes de prueba llamados Motion y HMI. Suscriba HMI a `test/axis/+` y publique el número `40` desde Motion en `test/axis/x`.

Seleccione `Motion` en la topología para aislar sus rutas. Pase el cursor por **Motion → HMI** para ver temas y frecuencia. Pulse la flecha para ver solo los temas de esa dirección. Pulse de nuevo para recuperar todas las rutas.

↑ indica publicaciones por segundo y ↓ mensajes por segundo que coinciden con la suscripción. El grosor refleja el tráfico. El gris indica inactividad, el rojo un problema y la línea discontinua un publicador desconectado. Confirme la recepción en la aplicación suscrita.

Arrastra una tarjeta para moverla. Gira la rueda para ampliar o reducir la vista en el puntero. Mantén pulsado el botón central y arrastra para desplazarte. **Ajustar a la ventana** muestra todas las tarjetas visibles sin cambiar su posición.

Cada proyecto guarda las posiciones, el zoom y el centro de la vista en `topology.json`. **Organizar** restablece la distribución y la vista.

Abra la primera pestaña, **Topología**. Seleccione un tema a la derecha para filtrar la **Traza** inferior. Seleccione un mensaje para ver su contenido. **Mismo ID** reúne la solicitud y la respuesta. Desactive **Detalles** para ampliar el mapa o abra un panel aparte con ↗. Cierre la ventana para volver a acoplarla.

Seleccione una fila o desplácese hacia arriba para pausar la vista sin detener la captura. Active **Seguir** para volver al último mensaje que coincida con la búsqueda.

Seleccione un mensaje en la traza. Original muestra el contenido capturado y JSON lo presenta con sangría. El número 860 se ve igual en ambos. Detalles muestra el emisor, los suscriptores coincidentes, QoS y el ID de solicitud. Copiar usa la vista actual. Los datos binarios se muestran en hexadecimal. De los mensajes mayores de 16 KiB solo se guardan los primeros 16 KiB. El contenido incompleto no se formatea como JSON.

<a id="trace"></a>

### Captura por condición y reproducción sin conexión

Active **Condiciones**. En **Traza** escriba `test/axis/x`, `>` y `80`. Elija 2 antes y después y pulse **Activar disparador**. Publique 25, 60, 82, 76 y 77. ◆ marca 82. Los mensajes anteriores y posteriores pueden incluir otros temas. También puede iniciar y detener la grabación manualmente.

<a href="https://github.com/user-attachments/assets/5535080d-7cf4-4a07-96e6-c95da0af1a03"><img src="https://github.com/user-attachments/assets/5535080d-7cf4-4a07-96e6-c95da0af1a03" width="830" alt="Captura por condición y reproducción sin conexión · test/axis/x &gt; 80"></a>

#### Reproducir solo los temas seleccionados

1. Detenga la grabación o abra un archivo `.rltrace` con **Importar**. Puede abrir grabaciones completas o parciales con el bróker detenido. La importación sustituye la grabación actual. Si desea conservarla, pulse antes **Guardar todo**.
2. Elija **Temas → Deseleccionar todo** y marque `motion/x/state` y `motion/x/position`. Al marcar `motion/x` se incluyen todos los subtemas. La fila `= motion/x` selecciona solo el tema con ese nombre exacto.
3. Pulse **Aplicar → Reproducir**. Los mensajes de ambos temas conservan el orden y los intervalos originales. Puede avanzar paso a paso o reproducir de ¼× a 4×. La reproducción no envía mensajes MQTT.

**Exportar selección** guarda en otro archivo los mensajes que quedan en la lista tras aplicar la selección y la búsqueda. **Guardar todo** guarda la grabación completa. Para recuperar la lista completa, borre la búsqueda y elija **Temas → Seleccionar todo → Aplicar**.

Proteja los archivos porque contienen el cuerpo de los mensajes. Los límites son 2048 mensajes, 8 MiB en total y 16 384 bytes por cuerpo. Revise las omisiones y guarde antes de grabar de nuevo o cambiar de proyecto.

## Nuevo cliente

Use **Abrir en otra ventana** (↗) para ver varios clientes y el historial de tráfico a la vez.

**Acoplar pestaña** o la × de la ventana restaura la vista con la conexión, las suscripciones, el borrador y el historial.

La × de la pestaña del cliente lo desconecta.

**Datos** (↗) · Al separar los cinco paneles inferiores, la lista de temas ocupa también la zona inferior.

La ventana de carga útil sigue al tema seleccionado y conserva la búsqueda y el modo de vista al acoplarse.

Abre dos pestañas y conéctalas con ID distintos. Suscribe la primera a `test/# OR line/+/state`. Publica `{"value":12.5}` en `test/value` desde la segunda y verifica la recepción en la primera. El editor admite 65 536 caracteres.

Los datos guardados con nombre se comparten en el proyecto.

Se restauran pestañas, suscripciones, borradores y últimos envíos.

Reconectar no publica nada automáticamente.

× elimina la configuración de la pestaña.

[![Datos guardados y mensajes recientes del cliente de prueba de RealLink2 Broker](https://github.com/user-attachments/assets/43964bc6-3b9a-4b21-85a0-2871f5bc8825)](https://github.com/user-attachments/assets/43964bc6-3b9a-4b21-85a0-2871f5bc8825)

### Publicar a intervalos regulares

**Publicar** envía un solo mensaje. En la segunda pestaña, deja `test/value` y `{"value":12.5}` sin cambios. Pon `1000` ms en **Intervalo** y pulsa **Repetir**. El primer mensaje se envía de inmediato. Comprueba que en la primera pestaña llegue un mensaje cada segundo aproximadamente. **×n** cuenta los envíos correctos.

El envío continúa al cambiar de pestaña. Pulsa **Detener** antes de editar. Cada pestaña recuerda su intervalo (1–86.400.000 ms). Si el envío tarda demasiado, se pueden omitir ciclos. La prueba termina al desconectar, cerrar la pestaña o detener el bróker. No se reanuda automáticamente al volver a conectar.

### JPEG · PNG

Haga doble clic en el historial para ver JPEG o PNG.

Priorice las imágenes binarias.

En JSON, sitúe `image` al principio con datos Base64.

El visor resume esos datos.

Envíe miniaturas a baja frecuencia.

Si hay sobrecarga, se pueden omitir actualizaciones antiguas de pantalla sin descartar la publicación MQTT.

```json
{"frameId":123,"image":{"format":"jpeg","data":"..."}}
```

`image.format` = `jpeg` / `png` · `image.data` = Base64

- JPEG / PNG / JSON ≤ 2,097,152 Bytes · `"image"` [0…511] · ≤ 8192 × 8192 · ≤ 16,777,216 px
- `QoS 0` · `Retain = false` · `equipment/eq01/vision/preview`

```csharp
byte[] jpeg = await File.ReadAllBytesAsync("preview.jpg");
await client.PublishAsync("equipment/eq01/vision/preview", jpeg);
```

## Configuración

En **General** ajuste el idioma, el tema, el resaltado y el límite del historial.

En **Red** seleccione un adaptador o introduzca la IP y especifique el puerto y el nombre de la memoria compartida.

**Registros** controla la grabación en archivos y su conservación.

En **Cambios de valor del tema** puedes resaltar la fila, hacer que parpadee dos veces o desactivar el color.

La hora también se resalta en la fila seleccionada.

El efecto termina dos segundos después del último cambio.

Si se repite el valor, solo se actualiza la hora.

**Configuración → General → Idioma → Guardar**

La interfaz está disponible en inglés, coreano, chino simplificado, japonés, alemán, vietnamita y español.

La dirección, el puerto y el nombre de memoria compartida se aplican al reiniciar el bróker.

Los demás cambios se aplican al guardar.

Todos los proyectos comparten `db/server-settings.json`.

El límite inicial es de 10 000 mensajes por lista.

- **Historial por lista** · El historial y cada cliente de prueba conservan entre 1 y 100 000 mensajes recientes. Al reducir el límite se eliminan las filas más antiguas.
- **Registrar tráfico MQTT en archivos** · Registra los paquetes entrantes y salientes con todos los datos aunque se pause la vista.
  - Se crea otro archivo cada 64 MB.
  - Comprueba el espacio libre y protege los datos sensibles.

El registro está desactivado inicialmente.

IN, OUT y SESSION se guardan en UTC en `db/<proyecto>/logs/`.

Los binarios o mensajes de más de 1,048,576 Bytes usan `PayloadBase64` y el resto del texto `PayloadText`.

Al iniciar el registro y cada hora se eliminan los archivos vencidos.

El plazo se configura en Configuración (90 días por defecto).

Un disco lento puede aumentar la latencia.

<a id="shared-memory"></a>

En **Configuración**, elija el adaptador de red, la dirección de enlace, el puerto TCP y el nombre de memoria compartida.

Windows abre ambos transportes juntos.

El nombre predeterminado es `reallink2`.

La barra de estado muestra la dirección TCP, el puerto y el nombre de la memoria compartida en uso.

Cuando el bróker está detenido, muestra los ajustes del próximo inicio.

Al reiniciar, el bróker vuelve a intentar abrir el puerto guardado durante un breve período.

Si ya hay un bróker abierto, la nueva ventana sigue abierta tras el aviso.

Use otro proyecto, un extremo TCP libre y un nombre de memoria compartida único.

Ante `10013` o `10048`, revise la bandeja, los puertos ocupados y las reservas de Windows.

Actualice los clientes si cambia la conexión.

La memoria compartida requiere el mismo equipo Windows, cuenta y sesión.

Configura `IsUseSharedMemory = true` y usa el nombre del bróker en `SharedMemoryName`.

Si falla la conexión, no hay cambio automático a TCP.

Usa TCP entre equipos o sesiones.

La barra de título muestra la ruta completa del proyecto.

La barra de estado del broker indica TCP y el nombre de la memoria compartida.

QoS muestra el nivel y el modo de entrega.

Pulse el número de clientes abajo a la derecha para mostrar u ocultar la lista.

La pantalla usa la hora local y los archivos UTC.

<details>
<summary>Más información</summary>

En RealLink2 Broker y Launcher, selecciona o crea un proyecto arriba a la izquierda.

El engranaje de la derecha abre los ajustes.

Cambia el tema allí o en la barra inferior, entre la versión y el estado.

Cada aplicación guarda su propio tema.

Pulsa el nombre del modo a la derecha del interruptor para cambiarlo.

La interfaz usa la hora local y conserva las marcas de tiempo del contenido original.

Pasa el puntero sobre la versión para ver el modelo de CPU, los núcleos físicos, los procesadores lógicos, la frecuencia nominal y las capacidades totales y disponibles de RAM y de la unidad del proyecto.

Haz clic izquierdo en el icono de bandeja para abrir la ventana.

El menú contextual muestra el estado, los ajustes, la carpeta del proyecto y la salida con confirmación.

El diálogo de confirmación utiliza el tema actual.

Pulsa Esc para cancelar.

Al confirmar la salida se detiene el bróker y se desconectan los clientes.

La barra de estado muestra mensajes y bytes de carga recibidos por segundo en todos los temas, incluso al pausar o filtrar. Se excluyen las cabeceras y copias reenviadas.

</details>

## SQLite · Proyecto

Permite la escritura en `db/` junto al ejecutable.

Detén el bróker para cambiar, crear o copiar proyectos.

`db/<proyecto>/project.db` guarda temas, la lista de seguimiento y valores retenidos vigentes.

Se selecciona el último proyecto iniciado con éxito salvo que indiques `--project demo --start`.

Las vistas previas normales quedan en memoria.

Un fallo puede perder observaciones pendientes del ciclo de escritura de 250 ms.

Se recuerda el último proyecto SQLite iniciado con éxito.

Se agrupan cambios y eliminaciones simultáneos de mensajes retenidos de hasta 64 temas por transacción.

Los cambios individuales se confirman de inmediato.

## MCP · Conectar una herramienta de IA en este equipo

[MCP — Consultar el equipo con IA](MCP.esES.md)

`http://127.0.0.1:18772/mcp`

En **Configuración → MCP** del proyecto actual, active el servicio, genere un token, cópielo y guarde. Configure la cabecera `Authorization: Bearer <token>` en el cliente Streamable HTTP. Cada aplicación usa un token propio de 30 días. Renueve al cambiar permisos. Guarde para revocar. La IA puede enviar datos al exterior. La pestaña MCP separable muestra los últimos 250 accesos.

Con `equipment/eq01/` se ve `equipment/eq01/motion/X` y se excluye `equipment/eq02/motion/X`. Deje el campo en blanco para ver todos los temas. Termine el prefijo con `/` y omita `+` y `#`. **Mostrar parte del contenido** permite ver números, valores lógicos y campos JSON como `frame` y `value` en mensajes de hasta 4096 bytes. Añadir un tema a la lista de vigilancia no cambia su valor.

«¿Envió Vision el fotograma F01?» Consulte `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` y `broker_retained`. Un prefijo oculta la lista global de clientes y los totales. Autorice campos JSON para ver `frame`. Confirme localmente las incorporaciones a vigilancia. Solo pruebe envíos y solicitudes JSON individuales en un proyecto aislado `test-` con bucle local y prefijo `test/`. No repita automáticamente órdenes inciertas.

`broker_traffic · {"search":"test/#","limit":10}`
