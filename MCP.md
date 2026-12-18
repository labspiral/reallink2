# RealLink2 MCP — Check equipment with an AI assistant

[한국어](MCP.koKR.md) · [简体中文](MCP.zhCN.md) · [日本語](MCP.jaJP.md) · [Deutsch](MCP.deDE.md) · [Tiếng Việt](MCP.viVN.md) · [Español](MCP.esES.md)

[README](README.md) · [Broker](BROKER.md) · [Launcher](LAUNCHER.md)

Model Context Protocol (MCP) lets an AI client on this PC compare Broker topics with Launcher logs. Start with read access only.

> Vision reported frame F01 late. Compare recent receive times with Vision errors. State what you cannot verify and leave the modules running as they are.

## Apps and default addresses

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

Open **Settings → MCP** in the current project. Enable it, issue a token, copy it once and save. In a Streamable HTTP client set `Authorization: Bearer <token>` in the header. Use a different token for each app. Tokens expire after 30 days. Reissue when permissions change and save to revoke. Results may leave this PC through your AI provider. Check the last 250 calls in the detachable MCP tab.

## 1. Broker

Enter `equipment/eq01/` to include `equipment/eq01/motion/X` and exclude `equipment/eq02/motion/X`. Leave the prefix blank for all topics. End each prefix with `/` and omit `+` and `#`. **Preview payload values** shows numbers, booleans and selected JSON fields such as `frame` and `value` in messages up to 4,096 bytes. Adding a topic to Watch leaves its value unchanged.

Ask “Did Vision publish frame F01?” Use `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` and `broker_retained`. A topic prefix hides the global client list and totals. Enable selected fields to read `frame`. Watch additions require local approval. Only on an isolated `test-` project bound to loopback, allow a `test/` prefix for one approved JSON publish or request. Never retry an uncertain command.

Ask which modules subscribe to `test/axis/x`. Use `broker_topology` with the search below. A topic prefix hides subscriber IDs. For request and reply pairs, compare correlation hashes in `broker_traffic`. Offline recordings remain local.

`broker_topology` · `{"search":"test/axis/+"}`

[Equipment topology](BROKER.md#topology) · [Trigger capture and offline playback](BROKER.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

## 2. Launcher

Find the topic first, then check logs around the receipt time. A client ID alone cannot prove delivery. Grant log text access before searching messages.

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

Ask “Why was F01 delayed?” Read `launcher_modules`, `launcher_metrics` and `launcher_logs`. Enable log details to see text and stacks. Compare `launcher_topics` and `launcher_gateway_check` without connecting to devices. To control selected modules, list their IDs, enable control, review `launcher_plan`, then use `launcher_execute` with the one-time ticket within 60 seconds. An operator must approve in Launcher.

Read `launcher_modules` in dependency order. Check `Health`, `scheduled` and `requires`. Only permitted prerequisites are listed. `launcher_plan` never adds other IDs.

Export diagnostic ZIPs and symbols locally in Launcher. MCP cannot download them.

[Dependencies and diagnostic ZIP](LAUNCHER.md#dependencies) · [Control loop health](LAUNCHER.md#health) · [Highlighting several modules in the log](LAUNCHER.md#log-filter)

## Connection checks

For HTTP 401 check the app, project and token expiry. For missing tools check permissions and prefix, then reconnect. Keep real tokens out of prompts and code.
