# RealLink2 MCP — Consultar el equipo con IA

[English](MCP.md) · [한국어](MCP.koKR.md) · [简体中文](MCP.zhCN.md) · [日本語](MCP.jaJP.md) · [Deutsch](MCP.deDE.md) · [Tiếng Việt](MCP.viVN.md)

[README](README.esES.md) · [Broker](BROKER.esES.md) · [Launcher](LAUNCHER.esES.md)

Model Context Protocol (MCP) permite a un cliente de IA de este equipo comparar temas del bróker y registros del lanzador. Empiece con permisos de lectura.

> Vision informó tarde del fotograma F01. Compara las horas de recepción con los errores de Vision. Indica qué falta por verificar y no cambies el estado de los módulos.

## Aplicaciones y direcciones predeterminadas

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

En **Configuración → MCP** del proyecto actual, active el servicio, genere un token, cópielo y guarde. Configure la cabecera `Authorization: Bearer <token>` en el cliente Streamable HTTP. Cada aplicación usa un token propio de 30 días. Renueve al cambiar permisos. Guarde para revocar. La IA puede enviar datos al exterior. La pestaña MCP separable muestra los últimos 250 accesos.

## 1. Broker

Con `equipment/eq01/` se ve `equipment/eq01/motion/X` y se excluye `equipment/eq02/motion/X`. Deje el campo en blanco para ver todos los temas. Termine el prefijo con `/` y omita `+` y `#`. **Mostrar parte del contenido** permite ver números, valores lógicos y campos JSON como `frame` y `value` en mensajes de hasta 4096 bytes. Añadir un tema a la lista de vigilancia no cambia su valor.

«¿Envió Vision el fotograma F01?» Consulte `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` y `broker_retained`. Un prefijo oculta la lista global de clientes y los totales. Autorice campos JSON para ver `frame`. Confirme localmente las incorporaciones a vigilancia. Solo pruebe envíos y solicitudes JSON individuales en un proyecto aislado `test-` con bucle local y prefijo `test/`. No repita automáticamente órdenes inciertas.

Use `broker_topology` con la búsqueda siguiente para saber quién se suscribe a `test/axis/x`. Al limitar el prefijo se ocultan los ID de suscriptor. Compare los hashes de correlación en `broker_traffic`. Las grabaciones permanecen en el equipo.

`broker_topology` · `{"search":"test/axis/+"}`

[Topología del equipo](BROKER.esES.md#topology) · [Captura por condición y reproducción sin conexión](BROKER.esES.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

Para saber si un cliente se reconectó antes de vencer el plazo, consulte `broker_health` y `broker_client_timeline`. `broker_transactions` muestra respuestas y `broker_topology` los intervalos. `broker_explorer` con `{"path":"motion"}` muestra el nivel siguiente.

Un prefijo oculta el estado global y el historial de clientes. Ambos temas de cada transacción deben estar permitidos. `broker_topics` y `broker_retained` devuelven campos autorizados solo con permiso de lectura del contenido. Estas consultas no permiten borrar ni reproducir mensajes.

[`broker_transactions`](BROKER.esES.md#sessions) · `{"search":"motion/x/#","limit":10}`

Si un cliente nuevo recibe un valor anterior, siga el [ejercicio de retención](BROKER.esES.md#retained-example). Pase `{"topics":["test/fields"]}` a `broker_topics` y a `broker_retained`. La primera consulta busca la observación más reciente en el historial. La segunda comprueba el valor guardado para nuevos suscriptores. Un historial vacío no demuestra que se haya borrado el valor.

## 2. Launcher

Localice el tema y luego los registros de esa hora. El ID del cliente por sí solo no confirma la entrega. Permita leer el texto de los registros para buscar mensajes.

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

«¿Por qué se retrasó F01?» Consulte `launcher_modules`, `launcher_metrics` y `launcher_logs`. Autorice los detalles para ver texto y pila de llamadas. `launcher_topics` y `launcher_gateway_check` comparan reglas sin conectar dispositivos. Autorice los ID y revise el orden de `launcher_plan`. Use el ticket una vez en 60 segundos con `launcher_execute` y confirme en el equipo.

En `launcher_gateway_check`, `expectsReply` indica si se espera respuesta del controlador y `elementCount` el número de valores configurados. La consulta lee las asignaciones sin enviar órdenes al equipo.

Pregunte «¿Qué módulo GEM300 necesita recuperación?». Consulte el estado y el recuento con `launcher_gem300`, `ids` y `limit`. Solo aparecen los módulos autorizados. Los identificadores, recetas y tareas requieren permiso de lectura del contenido. No se envían órdenes. `equipmentFresh` y `portFresh` indican si los informes del equipo y del puerto siguen vigentes. Si `equipmentFresh` no tiene valor, la pasarela no ha proporcionado ese dato. [GEM300](GATEWAY_GEM300.esES.md)

`launcher_modules` muestra los módulos permitidos en el orden de la lista. `Order` indica la fila, `scheduled` indica si el módulo se inicia con el equipo y `Health` muestra el estado del bucle de control. `launcher_plan` solo inicia los ID solicitados en el orden de la lista e invierte el orden al detener o restablecer.

El ZIP y los símbolos se exportan localmente en el lanzador. MCP no permite descargarlos.

[Orden de los módulos · ZIP de diagnóstico](LAUNCHER.esES.md#module-order) · [Estado del ciclo de control](LAUNCHER.esES.md#health) · [Resaltar registros de varios módulos](LAUNCHER.esES.md#log-filter)

Pregunte «¿Qué alarmas tiene Vision y qué pasó justo antes?». Consulte las alarmas activas y la hora de confirmación con `launcher_alarms` y los cambios más recientes primero con `launcher_timeline`. Ambos solo leen los módulos permitidos. Los textos requieren permiso para ver detalles del registro. La cronología acepta `since` en formato ISO 8601. Solo el lanzador permite confirmar, actualizar o restaurar.

## Comprobar la conexión

Ante un 401, revise la aplicación, el proyecto y la caducidad del token. Si faltan herramientas, revise los permisos y el prefijo y vuelva a conectar. No incluya tokens reales en preguntas ni código.
