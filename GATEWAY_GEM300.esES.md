# Pasarela GEM300

[English](GATEWAY_GEM300.md) · [한국어](GATEWAY_GEM300.koKR.md) · [简体中文](GATEWAY_GEM300.zhCN.md) · [日本語](GATEWAY_GEM300.jaJP.md) · [Deutsch](GATEWAY_GEM300.deDE.md) · [Tiếng Việt](GATEWAY_GEM300.viVN.md) · **Español**

[Gateway](GATEWAY.esES.md) · [Launcher](LAUNCHER.esES.md#gateway-settings) · [MCP](MCP.esES.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## Inspeccionar y devolver tres obleas

Compile la solución indicada con el SDK 1.1.4 e inicie un bróker local independiente. Seleccione en Launcher la raíz de proyectos y `gem300_equipment`. Detecte y registre los módulos en este orden.

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

Elija C# o C++ para el movimiento. El ejemplo ya incluye una pasarela en el puerto local 5502. Evite duplicarla. Pulse los botones de la HMI en orden y espere a ver Ready antes de iniciar.

La demo independiente ofrece el mismo monitor HSMS y consultas MCP de solo lectura si el ejecutable y la DLL de Gateway tienen un único par de archivos `gem300.json` y `gem300.csv` en su carpeta. Copie también la carpeta `runtimes`.

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare comprueba el portador y sus ranuras, crea la tarea de proceso PJ01 con la receta INSPECT y la asigna a la tarea de control CJ01. Accepted confirma la recepción. El equipo confirma el fin del proceso.

Para ver los mensajes, activa `TraceMessages` con el valor `true` en `gem300.json` de la pasarela del ejemplo y reinicia el módulo antes de la prueba. Busca en el historial HSMS de Launcher las solicitudes de Prepare y Start.

```text
Host             GEM300                   RealLink2
  ├─ S3F17 ──────► FOUP01 + SlotMap  ◄──── gem300/port
  ├─ S16F11 ─────► PJ01 · INSPECT
  ├─ S14F9 ──────► CJ01 · PJ01
  ├─ S16F27 ─────► START ─────────────────► gem300/command
  ◄─ S16F28 ─────┤                  ◄──── gem300/result · Processing
  │              │                  ◄──── gem300/material · Chamber → Carrier
  │              │                  ◄──── gem300/result · Completed
  ├─ S14F1 ──────► PJ01
  ◄─ S14F2 ──────┤ Completed
```

Pruebe Pause y Resume. Para simular una avería, pulse Alarm y después Clear. Compruebe las posiciones reales del portador y las obleas antes de elegir Remote y Abort. Las órdenes interrumpidas no se reenvían automáticamente.

## Configurar la pasarela integrada

Añada GEM300 en Pasarelas. Configure HSMS pasivo, las recetas y el tiempo de espera. Seleccione el módulo en ejecución y abra HSMS → Tareas.

Busque `PJ01` para ver las ranuras, la oblea en la cámara y las obleas devueltas. El estado del equipo y del puerto sigue visible. **Pausar pantalla** solo detiene la actualización de la vista. Antes de crear un trabajo de control, compruebe que el último informe del puerto coincide con el portador y el mapa de ranuras verificados.

Cada instancia usa estos archivos. Las tareas remotas están desactivadas por defecto. Actívelas solo en una red aislada de confianza con comprobación de enclavamientos en el equipo. Reinicie la pasarela tras editarla.

La pasarela del ejemplo escucha en el puerto 5502. La pasarela integrada usa el puerto 5002 en la configuración siguiente. Conserva los archivos propios del ejemplo.

[gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

```text
projects/RealLink1/gateways/Gem300/
    gem300.json
    gem300.csv
    gem300-state.json
```

```json
{
  "ClientId": "Gem300", "Broker": "127.0.0.1", "BrokerPort": 1883,
  "GemBind": "127.0.0.1", "GemPort": 5002, "DeviceId": 0,
  "AllowRemote": false, "Recipes": "INSPECT",
  "MaxAge": "00:00:10", "CommandTimeout": "00:00:10"
}
```

Separe los identificadores de receta con comas. MaxAge limita la antigüedad de los datos de equipo y puerto. CommandTimeout limita la espera de confirmación del equipo, independientemente de la duración del proceso.

Use seis temas JSON distintos sin Retain. La pasarela recibe los cuatro primeros y publica los dos últimos. Devuelva los mismos commandId y processJobId. Cada oblea debe volver de Chamber a Carrier antes de mover la siguiente.

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (puerto), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

Pregunte «¿Qué módulo GEM300 necesita recuperación?». Consulte el estado y el recuento con `launcher_gem300`, `ids` y `limit`. Solo aparecen los módulos autorizados. Los identificadores, recetas y tareas requieren permiso de lectura del contenido. No se envían órdenes.

Consulte `CurrentProcessJob` y `CompletedCount` de ControlJob y `ChamberSlot` y `ReturnedSlots` de ProcessJob con S14F1. Stop y Abort borran la posición en cámara solo al confirmar que el portador coincide y que `allReturned=true`.

## Alcance de las pruebas

Un portador en el puerto 1 o 2 y hasta 25 ranuras (1 ocupada, 0 vacía). Inicio manual. Envíe Start después de cada tarea para iniciar la siguiente. El equipo informa de la entrega. Las señales eléctricas E84 quedan fuera del ejemplo.

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

Una desconexión, alarma o espera agotada durante el trabajo activa Recovery. Al reiniciar se restauran las tareas y se esperan datos nuevos. Abort exige confirmar la devolución de todas las obleas. Al copiar un proyecto se excluye el estado de ejecución. `Stopped / Aborted → allReturned: true`

Verificación con fuentes públicas y un host simulado. Quedan pendientes la conformidad SEMI completa, el transporte real y la aceptación del host del cliente. [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
