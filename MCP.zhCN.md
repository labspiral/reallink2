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

## 2. Launcher

先找到主题，再检查接收时间附近的日志。仅凭客户端 ID 不能确定消息已送达。搜索消息前须允许读取日志正文。

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

询问“F01 为什么延迟？”查看 `launcher_modules`、`launcher_metrics` 和 `launcher_logs`。允许正文后可查看消息和调用堆栈。`launcher_topics` 和 `launcher_gateway_check` 可离线比较规则与映射。授权指定 ID 后，通过 `launcher_plan` 检查顺序，在 60 秒内用一次性编号调用 `launcher_execute`，并在本机确认。

`launcher_modules` 按依赖顺序列出模块。检查 `Health`、`scheduled` 和 `requires`。只显示允许查看的前置模块。`launcher_plan` 不会添加其他 ID。

诊断 ZIP 和符号只能在启动器中导出。MCP 无法下载这些文件。

[依赖关系和诊断 ZIP](LAUNCHER.zhCN.md#dependencies) · [控制循环状态](LAUNCHER.zhCN.md#health) · [突出显示多个模块的日志](LAUNCHER.zhCN.md#log-filter)

## 排查连接问题

遇到 401 时请检查应用、项目和令牌有效期。找不到工具时请检查权限和前缀后重新连接。请勿在提问或代码中使用真实令牌。
