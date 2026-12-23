# RealLink2 · Historial de cambios

[English](HISTORY.md) · [한국어](HISTORY.koKR.md) · [简体中文](HISTORY.zhCN.md) · [日本語](HISTORY.jaJP.md) · [Deutsch](HISTORY.deDE.md) · [Tiếng Việt](HISTORY.viVN.md)

[README](README.esES.md)

## v1.1.4 (2026.12.23)

- Se añadieron respuestas del controlador y recuperación de informes en SECS/GEM, publicación de cambios en PLC y OPC UA y matrices en el servidor OPC UA.
- GEM300 vuelve a comprobar el portador y el mapa de ranuras al crear un trabajo de control. La búsqueda de tareas en Launcher mantiene visibles las posiciones de las obleas y el estado de recuperación.

## v1.1.3 (2026.12.22)

- La pasarela GEM300 registra portadores, obleas y tareas. Launcher y MCP muestran el avance y la recuperación.

## v1.1.2 (2026.12.21)

- En la traza del bróker puede reproducir varios temas, exportar los mensajes seleccionados y volver a importarlos.

## v1.1.1 (2026.12.21)

- El broker permite explorar temas en un árbol y pausar el desplazamiento de la traza. Mejoró la navegación con teclado en Broker y Launcher.

## v1.1.0 (2026.12.21)

- El bróker muestra temas por flecha. El lanzador agrupa eventos cercanos y bloquea los cambios de configuración durante la operación.

## v1.0.11 (2026.12.18)

- El broker muestra el estado de la comunicación, el historial de clientes y las respuestas. Permite explorar temas, comparar campos y gestionar valores retenidos.

## v1.0.10 (2026.12.18)

- El lanzador muestra las alarmas activas y el historial de estados por módulo. Permite actualizar un módulo detenido y restaurar una copia.

## v1.0.9 (2026.12.18)

- El broker reúne topología y traza, y seguimiento y tendencia. Guarda la vista por proyecto y añade el tráfico nuevo al final.
- Launcher inicia los módulos en el orden de la lista y muestra los últimos avisos, errores y valores del módulo seleccionado.

## v1.0.8 (2026.12.18)

- El broker muestra las rutas en tiempo real, guarda el diseño por proyecto y permite separar la topología y el seguimiento en ventanas.
- El lanzador inicia todos los módulos habilitados según sus dependencias y exporta registros, minivolcados y símbolos en un ZIP de diagnóstico.
- El cliente .NET incluye MQTTnet. Vuelva a compilar la aplicación con los tipos de RealLink2 para QoS, mensajes y eventos.

## v1.0.7 (2026.12.17)

- Broker graba mensajes, captura eventos antes y después de un disparo y los reproduce sin conexión.

## v1.0.6 (2026.12.17)

- Broker muestra la topología del equipo y el recorrido de los mensajes.

## v1.0.5 (2026.12.17)

- Launcher admite dependencias entre módulos, perfiles de inicio e informes de diagnóstico.

## v1.0.4 (2026.12.17)

- El broker incorpora gráficas y diagnóstico de temas. Launcher supervisa el ciclo de control.
- Se eliminó la opción de ocultar temas. Al borrar la búsqueda vuelven a mostrarse todos los temas.
- Launcher permite desplazamiento automático y filtrar o resaltar registros de varios módulos.

## v1.0.3 (2026.12.16)

- Launcher comprueba el bróker antes del inicio y permite detener la aplicación de inmediato. Broker y Launcher muestran la misma selección de filas.
- Todos los ejemplos de equipos permiten elegir movimiento en C# o C++. El panel GEM muestra comunicación, control y proceso.

## v1.0.2 (2026.12.16)

- Las demos de escritorio usan temas separados para las órdenes de movimiento, el estado, la posición y el resultado.

## v1.0.1 (2026.12.15)

- Se corrigió el cierre inesperado de módulos al iniciarlos desde Launcher con el bróker detenido.
- Al detectar módulos, puede elegir un archivo por carpeta de módulo, incluidos los archivos de sus subcarpetas.

## v1.0.0 (2026.12.15)

- Primera versión
