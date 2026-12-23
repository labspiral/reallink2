# RealLink2 MCP — 使用 AI 检查设备状态

[English](MCP.md) · [한국어](MCP.koKR.md) · [日本語](MCP.jaJP.md) · [Deutsch](MCP.deDE.md) · [Tiếng Việt](MCP.viVN.md) · [Español](MCP.esES.md)

[README](README.zhCN.md) · [Broker](BROKER.zhCN.md) · [Launcher](LAUNCHER.zhCN.md)

通过模型上下文协议 (MCP)，本机的 AI 工具可以对照代理的主题和启动器的日志。请先只授予读取权限。

> Vision 上报的 F01 延迟了。请对照最近的接收时间和 Vision 错误日志，指出无法确认的内容。请勿更改模块状态。

## 应用和默认地址

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

在当前项目的 **设置 → MCP** 中启用服务，生成令牌，立即复制并保存。为 Streamable HTTP 客户端设置请求头 `Authorization: Bearer <token>`。每个应用使用独立令牌，有效期为 30 天。更改权限后请重新生成，撤销后也要保存。结果可能传给外部 AI 服务。可在能独立显示的 MCP 选项卡查看最近 250 条访问记录。

## 1. Broker

输入 `equipment/eq01/` 时可查看 `equipment/eq01/motion/X`，但看不到 `equipment/eq02/motion/X`。留空可查看所有主题。前缀须以 `/` 结尾，不能包含 `+` 或 `#`。开启**查看部分载荷内容**后，可读取不超过 4,096 字节的消息中的数字、布尔值和 `frame`、`value` 等部分 JSON 字段。添加监视不会更改主题的值。

询问“Vision 发送了 F01 吗？”查看 `broker_status`、`broker_clients`、`broker_topics`、`broker_traffic` 和 `broker_retained`。指定主题前缀后隐藏全局客户端列表和汇总。允许 JSON 字段后可查看 `frame`。添加监视需本机确认。仅在绑定回环地址的独立 `test-` 项目中允许 `test/` 范围，并逐次确认 JSON 测试发布或请求。结果不确定时请勿自动重试。

查询谁订阅了 `test/axis/x`。按下例调用 `broker_topology`。限定主题前缀时隐藏订阅者 ID。使用 `broker_traffic` 的关联哈希匹配请求和响应。离线记录仅保存在本机。

`broker_topology` · `{"search":"test/axis/+"}`

[设备拓扑](BROKER.zhCN.md#topology) · [条件捕获与离线回放](BROKER.zhCN.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

查找超时前重连的客户端。用 `broker_health` 查看通信状态，`broker_client_timeline` 查看连接历史，`broker_transactions` 查看响应，`broker_topology` 查看接收间隔。向 `broker_explorer` 传入 `{"path":"motion"}` 查看下一级。

设置主题前缀后，隐藏全局通信状态和客户端历史。事务两端都必须在范围内。`broker_topics` 和 `broker_retained` 仅在获得载荷权限后返回允许的字段。查询工具不能删除或重放消息。

[`broker_transactions`](BROKER.zhCN.md#sessions) · `{"search":"motion/x/#","limit":10}`

如果新订阅者收到旧值，请试做[保留值练习](BROKER.zhCN.md#retained-example)。分别向 `broker_topics` 和 `broker_retained` 传入 `{"topics":["test/fields"]}`。前者查询近期通信记录中的最新值，后者查询为新订阅者保存的值。通信记录为空并不能证明保留值已被删除。

## 2. Launcher

先找到主题，再检查接收时间附近的日志。仅凭客户端 ID 不能确定消息已送达。搜索消息前须允许读取日志正文。

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

询问“F01 为什么延迟？”查看 `launcher_modules`、`launcher_metrics` 和 `launcher_logs`。允许正文后可查看消息和调用堆栈。`launcher_topics` 和 `launcher_gateway_check` 可离线比较规则与映射。授权指定 ID 后，通过 `launcher_plan` 检查顺序，在 60 秒内用一次性编号调用 `launcher_execute`，并在本机确认。

`launcher_gateway_check` 中的 `expectsReply` 表示是否需要控制器回复，`elementCount` 表示配置的元素个数。查询只读取映射，不发送设备命令。

询问“哪些 GEM300 模块需要恢复？”使用 `launcher_gem300` 的 `ids` 和 `limit` 查询授权模块的状态及作业数量。载具 ID、配方及作业详情需要正文读取权限。该工具不能下发命令。 `equipmentFresh` 和 `portFresh` 分别表示设备和端口报告是否仍然有效。若 `equipmentFresh` 无值，表示网关未提供该信息。 [GEM300](GATEWAY_GEM300.zhCN.md)

`launcher_modules` 按列表顺序返回获准查看的模块。`Order` 表示行号，`scheduled` 表示是否随设备启动，`Health` 表示控制循环状态。`launcher_plan` 仅按列表顺序启动指定的 ID，并按相反顺序停止和复位。

诊断 ZIP 和符号只能在启动器中导出。MCP 无法下载这些文件。

[模块顺序 · 诊断 ZIP](LAUNCHER.zhCN.md#module-order) · [控制循环状态](LAUNCHER.zhCN.md#health) · [突出显示多个模块的日志](LAUNCHER.zhCN.md#log-filter)

可以问“Vision 现在有哪些报警？之前发生了什么？”用 `launcher_alarms` 查看当前报警和确认时间，用 `launcher_timeline` 按时间倒序查看变化。两者仅可读取获准模块，消息正文需要日志详情权限。时间线接受 ISO 8601 时间参数 `since`。确认报警、更新和恢复只能在启动器中执行。

## 排查连接问题

遇到 401 时请检查应用、项目和令牌有效期。找不到工具时请检查权限和前缀后重新连接。请勿在提问或代码中使用真实令牌。
