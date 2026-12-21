# 在 RealLink2 启动器中管理模块

[English](LAUNCHER.md) · [한국어](LAUNCHER.koKR.md) · [日本語](LAUNCHER.jaJP.md) · [Deutsch](LAUNCHER.deDE.md) · [Tiếng Việt](LAUNCHER.viVN.md) · [Español](LAUNCHER.esES.md)

[README](README.zhCN.md) · [代理服务器](BROKER.zhCN.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [主题架构](#topic-schema) · [网关设置](#gateway-settings) · [.NET / Native C API](API.zhCN.md)

RealLink2 启动器（`SpiralLab.RealLink2.Launcher`）负责启动和停止各个设备模块，并显示模块的状态和日志。

从 [GitHub Releases](https://github.com/labspiral/reallink2/releases) 下载适用于 Windows x64 的 RealLink2 Broker 和 Launcher 一体化安装程序。

默认同时选择 Server 和 Launcher，取消勾选其中一个即可单独安装另一个。

请先安装 .NET 10 Desktop Runtime 和 ASP.NET Core 10 Runtime (x64)。

代理允许匿名明文 TCP 连接，请使用隔离的测试网络。

从桌面或 Windows 开始菜单打开 **RealLink2 Launcher**。如果使用默认安装路径，也可以运行以下命令。

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## 从这里开始

1. 启动 RealLink2 代理。它负责在程序之间转发消息。
2. 选择 `default` 项目。用**检测模块**找到 `CApp` 并添加。列表为空时，请先生成示例并检查项目文件夹。
3. 选中 `CApp` 行，点击列表下方的启动按钮。检查两列，程序应在运行，MQTT 应已连接。
4. 在 RealLink2 代理服务器 中查找 `equipment/c/sequence/cycleHz`。它表示循环每秒运行的次数。停止选中模块，数值就不再更新。

> 启动设备时运行所有已启用模块。只需运行其中几个时，请在列表中选择后启动。

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="RealLink2 启动器图标"></a>

[![五个模块正在运行且已连接 MQTT](https://github.com/user-attachments/assets/177a3240-7254-49ff-8d05-302a8577efc8)](https://github.com/user-attachments/assets/177a3240-7254-49ff-8d05-302a8577efc8)

<details>
<summary>重置和停止后的浅色主题界面</summary>

模块状态与 MQTT 连接分开显示。

**重置**后，QualityService 保留原 PID 并进入就绪状态。

**停止**后，Vision-B 的进程退出，PID 栏为空。

[![重置和停止后的浅色主题界面](https://github.com/user-attachments/assets/8ef12af7-b5c4-4826-a604-61466158e68c)](https://github.com/user-attachments/assets/8ef12af7-b5c4-4826-a604-61466158e68c)

</details>

## 运行设备项目

1. 启动 RealLink2 代理。
   - 在 Launcher 中选择项目或点击**新建**。
   - 再次打开时会选中上次使用的项目，模块需手动启动。
   - 代理与启动器可以使用不同的项目名称。
2. 在**网关**中选择协议，设置 MQTT 和设备连接参数并保存。
   - 在**映射**中核对示例行，再启动模块。
   - 每种网关使用独立的 MQTT 连接及同名 JSON 和 CSV 文件。
   - 更改后仅需重启对应模块。
   - 判断设备是否在线还要查看数据质量和时间戳。
3. 在**添加模块**中输入唯一 ID 和相对于所选项目根目录的路径，例如 `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe`。
   - 项目内的 EXE / .NET DLL 在原位置运行，目录名无需与 ID 一致。
   - 选择外部 EXE / .NET DLL 时会将整个发布目录复制到 `modules/<ID>/`，请使用可信的专用目录。
   - 移除条目会保留文件，替换文件前请停止模块。
4. 拖动行的第一列或使用上下箭头调整顺序。启动设备时，启动器从上到下依次启动已启用的模块。

   按 ↑ 和 ↓ 逐行移动，按 Page Up 和 Page Down 翻页。 按 Ctrl 或 Shift 选择多行。下方按钮只对所选行生效。模块按列表顺序启动，按相反顺序停止和复位。复位和调试需要 `ModuleHost`。 切换到空项目时，选择检测模块即可扫描项目的模块文件夹。取消后列表保持为空。切换项目后，按住 Shift 单击最后一行即可从第一行开始选择。

请先停止启动器启动的所有进程，再更改模块的启用状态、添加、检测、排序、删除或更新模块，或修改网关设置。运行时仍可搜索、查看状态和停止模块。

单击**停止**旁的箭头选择**重启**。停止或重启前，请确认项目、数量和模块 ID。取消后状态保持不变。


   每个 Windows 用户会话只运行一个启动器。重复启动时会显示提示并关闭新实例。请从托盘打开已有窗口。共享内存默认名称为 `reallink2`。

   设备按钮实时显示进度。亮绿色表示已启用模块全部运行，橙色表示部分运行或存在异常，灰色表示停止。选中多行，单击下方的删除按钮或按 `Delete`，核对 ID 后确认。请先停止选中项中由启动器启动的进程。移除注册后保留文件。

5. 切换项目前请停止由 Launcher 启动的进程。
   - 关闭窗口会将其隐藏到系统托盘。
   - 在托盘菜单中确认**退出**后，托管进程按逆序释放，独立启动的应用仍会运行。

停止启动器启动的模块后，在 **设置 → 常规 → 项目根文件夹** 中选择包含 `RealLink1` 等项目的上级文件夹。

路径保存在安装目录下的 `projects/launcher.json`，不会移动现有文件。

用 **检测模块 → 全选 / 取消全选** 选择要注册的模块。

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

仅允许可信操作员写入项目目录。RealLink2 代理服务器 的 SQLite 和日志单独保存在 `db/<项目>/`。

## 查看故障发生的先后顺序

1. 在**报警**中查看当前错误和警告。例如，Vision 断开连接时会出现警告。首次等待手动连接时不会报警。
2. 点击**确认**只记录确认时间，模块状态保持不变。恢复后报警会自动消失。若再次发生，次数会增加，需要重新确认。
3. 在**时间线**中比较各模块的状态条和变化点。滚动鼠标滚轮缩放，左右拖动平移，点击**实时**查看最近一分钟。选择一个点，点击**日志**查看内存中该模块时间最接近的日志，或点击**模块**跳转到对应行。 状态条下的数字表示短时间内发生的事件数。单击数字可暂停视图，重复单击可按时间顺序查看事件。选择实时模式即可继续跟踪。

出现相机警告时，请在[代理服务器的客户端历史记录](BROKER.zhCN.md#sessions)中核对该模块的重连时间。如果连接一直正常，请对照拍摄请求和结果中的 `CaptureId`。

两个选项卡都可独立显示。时间线保留打开当前项目后观察到的最近 5,000 条记录。切换项目或关闭启动器前，可导出诊断 ZIP 保存记录。

## 更新或恢复模块

更新前请先停止启动器启动的所有模块。

1. 停止模块，例如 `modules/Vision/Vision.exe`。只选中这一行，点击列表下方的**更新模块**图标。模块需要独立文件夹。内置网关不适用。
2. 选择可信的 ZIP，根目录应包含 `Vision.exe` 及其依赖文件。.NET 应用宿主使用 ZIP。独立 EXE 或模块 DLL 也可直接选择同名文件替换。
3. 在**预览**中核对版本和平台。确认后，启动器将原文件夹备份到项目的 `backups/Vision/`。ZIP 也会替换模块文件夹中的配置文件。模块保持停止。
4. 要回退，请在**恢复备份**下选择备份，预览并确认。恢复前的文件夹也会备份。

## 连接与监视

标题栏显示所选项目的完整路径。代理状态栏显示 TCP 和共享内存名称。QoS 同时显示数字和传递方式。

横向滚动时，顺序、模块 ID、运行状态和 MQTT 连接状态固定在左侧。

连接设置右侧依次显示警告数、错误数、运行时长和资源使用情况。

向右滚动可查看构建信息和文件路径。

服务器和启动器的左上角可选择或新建项目，右上角的齿轮可打开设置。在设置中或底部版本号与运行状态之间切换主题。两个应用分别记住各自的主题。

选择一个模块即可查看最近一条警告和错误。将鼠标悬停在 CPU、内存或网络图表上可查看本地时间和实测值。没有数据的时段留空。完整历史记录可在日志选项卡中查看。

将鼠标悬停在版本号上可查看 CPU 型号、物理核心数、逻辑处理器数、标称频率以及内存和项目驱动器的总容量与可用容量。

左键单击托盘图标恢复窗口。右键查看状态、打开设置或项目文件夹，或确认退出。

**检测模块**列出当前项目的 `modules/` 文件夹中未注册的 EXE 和 .NET 模块 DLL。

核对路径，选择可信程序并设置唯一 ID。

保存后需手动启动。

[创建模块](DEMOS.zhCN.md#module-template)

扫描过程中可选择项目。

全选和取消全选也适用于随后发现的项目。

取消将停止扫描且不注册。

启动器会自动识别程序支持的命令。`modules/` 下的每个一级文件夹占一行。例如，若 `Camera/` 中有 `Debug/Camera.exe` 和 `Release/Sensor.dll`，请在同一行选择一个路径。即使点击**全选**，每个文件夹也只能注册一个文件。若要同时运行这两个程序，请将它们放在 `modules/` 下的两个独立文件夹中。

启动或重启模块前，启动器会检查代理。如果无法连接，整批操作会暂缓，正在运行的模块保持原状。请在显示的地址启动代理，然后再次点击 **启动** 或 **启动设备**。需要手动连接的界面可单独打开。

使用程序设置时，控制台示例通过可执行文件旁的 `mqtt.default.json` 告知启动器要检查的地址。如果更改代码中的地址，请同步更新此文件。未声明地址的自定义程序自行处理连接。

选择一个模块，点击下方工具栏的**打开模块文件夹**，即可在资源管理器中打开可执行文件所在的文件夹。对于独立运行的模块，将打开当前进程的实际目录。

黄绿色表示运行，绿色表示 MQTT 已连接，红色表示已断开或代理不可达。

正常退出显示灰色。

运行时长包含重置后的就绪时间，退出时停止累计。

详情显示启动与退出时间。

设备启动和停止需要确认。等待启动时可查看进度和耗时、选择其他行并查看日志。

<a id="module-order"></a>

### 模块顺序 · 诊断 ZIP

将 `Motion` 移到 `Vision` 上方并启用这两个模块。启动时 Motion 在先，停止时 Vision 在先。重新启动时，启动器先从下到上停止所选模块，再从上到下启动。项目将顺序保存在 `modules.json` 中。执行命令的模块应先确认设备是否就绪。

选择**导出诊断 ZIP**并保存。在 `report.json` 查看状态和退出码，在 `events.jsonl` 查找同时段的日志正文、异常和调用堆栈。`logs/<ID>/` 包含保留的日志和小型转储。解压转储旁对应的 `*.symbols.zip` 即可获得崩溃时的符号。

`symbols/` 包含与导出时的模块匹配的 PDB。`manifest.json` 列出哈希值和缺失原因。如果禁用了转储或构建没有符号，部分文件可能缺失。共享前请检查日志和内存中的敏感信息。

<a id="health"></a>

### 监视控制循环

**循环状态**独立于进程和 MQTT 状态。每完成一次实际循环，用传给主机的同一模块报告一次。首次调用开始监视，无报告显示“—”。

<a href="https://github.com/user-attachments/assets/9c42b681-d129-4733-9da6-d7022831b126"><img src="https://github.com/user-attachments/assets/9c42b681-d129-4733-9da6-d7022831b126" width="830" alt="控制循环状态 · Vision"></a>

图中 Vision 的目标周期为 50 ms。请将下例的 5 ms 改为实际目标周期。`ReportCycle` 仅报告进度，不设置周期。

选择模块查看上次完成时间、目标周期、报告间隔的均值与最大值、Hz 和消息。平均间隔超过目标两倍，或中断至少 3 个周期且达到 1 秒，显示延迟。中断至少 10 个周期且达到 3 秒，显示超时。启动器刷新时检查，不会据此重启设备。

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### 恢复故障模块

由启动器启动的进程异常退出或任务失败时，启动器会自动选中该行一次。

仅当搜索隐藏该行时才清除搜索。

下方显示退出码、可用的异常名称和调用堆栈。

可复制诊断信息，分享前请检查敏感内容。

正常退出或手动强制终止不会更改选择。

启动器最多保留 4,096 个字符的标准错误输出。未报告异常的进程可能只提供退出码。

[![异常退出详情](https://github.com/user-attachments/assets/2bed0cab-28b9-4922-a77b-bdadd3087d5c)](https://github.com/user-attachments/assets/2bed0cab-28b9-4922-a77b-bdadd3087d5c)

先复制诊断信息。如果任务出错且进程仍有 PID，排除故障后选择**重置 → 启动**。如果进程已退出，请选择**启动**。自动重连仅在客户端运行时有效。

### 代理连接和设置优先级

在 **设置 → 网络 → 启动器全局 MQTT 设置** 中选择 TCP/IP、共享内存或程序设置。

`projects/launcher.json` 会同时保存代理 IP、端口和共享内存名称，仅使用所选的连接方式。

在同一台电脑上使用共享内存时，请与 RealLink2 代理服务器 使用相同的名称，默认为 `reallink2`。

**连接设置**中的**程序**表示使用程序或网关 JSON 的设置。

**全局**、**项目**和**模块**表示启动器应用的设置来源。

运行中显示当前来源，停止后显示下次启动时的来源。

将鼠标悬停在带 `*` 的标记上可比较两次设置。

新项目继承全局设置。

现有项目可在顶部选择 **Broker → 启动器默认值**。

模块或网关的单独设置优先于项目的 `mqtt.json`，项目设置又优先于全局设置。

选择程序设置时直接使用代码或网关 JSON 中的值。

重启受影响的模块后生效。

按 Ctrl 或 Shift 选择多个模块，点击下方的齿轮图标批量设置 MQTT。

如果原有设置不同，请先选择统一的连接方式。

详情区会显示配置来源、当前连接和重启后生效的设置。

自动重连开关的中间位置表示沿用程序设置。

底部显示所选模块或项目的代理状态。

悬停查看目标。

自动检查本机 TCP 监听或共享内存，不创建客户端。

单击检查远程 TCP。

MQTT 连接由模块确认。

使用程序设置时，本机 1883 仅供参考。

新建空项目或复制现有项目文件夹，包括模块文件、MQTT 设置及网关 JSON、CSV。

运行副本前请检查客户端 ID 和设备地址。

拖动行调整启动顺序，停止顺序相反。

顶部齿轮可设置语言、主题和刷新间隔。

按模块 ID、描述或路径搜索。

选择一行查看最近 60 秒的 CPU、内存工作集及 MQTT 收发速率。

TCP 和本地 SHM 分开统计，不包含设备侧流量。

确认后只能强制结束本启动器启动的进程。

选择带有警告或错误的行，在下方面板逐行查看消息。长行会自动换行。可向下滚动或向上拖动分隔条。点击**复制**可复制收到的整条消息。

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### 主题架构

选择项目并打开**主题架构**。

启动器在 `modules.json` 旁创建 `topics.csv`。

首次创建 `default` 文件时会写入 58 个示例，涵盖多轴运动、数字 I/O、传感器、执行器、视觉、激光加工、设备状态、错误、警告、配方和 HMI 操作。

其他新项目为空。

复制项目会生成独立副本，已有文件会保留。

导入和导出 CSV 默认打开当前项目文件夹。

1. 用 `Ctrl+F` 搜索主题、模块、说明或地址。添加或复制行，按大小写填写准确的发布主题。多个订阅模块用 `;` 分隔。
2. 写明用途，在 `PayloadSpec` 中列出字段、类型和范围。
   - 示例格式可选 `JSON`、`Text`、`Number`、`Integer`、`Boolean` 或 `Hex`。
   - 布尔值用 `true` 或 `false`，十六进制用 `0A FF` 这样的字节对。
   - 指定单位、QoS 和 Retain。
3. 按 `Ctrl+S` 保存。
   - 导出完整的 UTF-8 CSV 后可离线编辑。
   - **追加 CSV** 将新行添加到草稿。
   - 保留表头并确保主题唯一。
   - 若原文件已被外部修改，请另存草稿后重新打开。
4. 在 `default` 中搜索 `D100`。
   - MELSEC 发布 `equipment/eq01/state/temperature`，SECS/GEM 将其用作 SVID 101。
   - 通过**打开或添加**复用网关主题，也可在**映射**中选择已保存的主题。
   - 重命名不会更改设备映射。

保存时会检查所有行的重复主题和示例语法，包括隐藏行。`PayloadSpec` 用于记录开发约定。保存不会发送消息，代理服务器也不会强制校验此约定。

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

在 `topics.csv` 和网关 CSV 中，行首使用 `;` 或 `#` 可注释整行，允许前导空格。引号内及字段中的符号仍属于数据。保存原文件时保留注释行。

**启动 ▾ → Visual Studio**

选择一个模块。

**开始调试** 会启动新进程并在新版 `ModuleHost` 初始化前中断。

**将 Visual Studio 附加到正在运行的模块** 无需重启。

准备匹配的 PDB，设置断点后按 F5 继续。

崩溃时在选中行和日志中查看 PID、退出代码、程序路径和错误输出。

底部汇总所有模块的 CPU、内存和 TCP 吞吐量。

将鼠标悬停在 TCP 上可查看共享内存传输速率。

<a id="module-logs"></a>

### 日志

日志位于最后一个选项卡。级别颜色与模块状态一致。信息为绿色，警告为橙色，错误和严重错误为红色。

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

在日志标签页点击 **在独立窗口打开**（↗），即可同时查看模块列表和日志。点击 **停靠为标签页** 或窗口的 × 可保留筛选条件并返回原标签页。

按实例 ID 筛选日志。

网关记录启动和停止（2002、2003）、设备连接（2004）、质量异常（2005）和恢复（2006）。

同一异常持续期间，每个映射只警告一次。

列表和详情显示本地时间，文件保留 UTC 时间。 在 **设置 → 日志** 中设置项目最低级别和各模块的覆盖级别，单独控制显示和文件保存。

`logging.json` 默认值为 Information、10,000 行、每个文件 100 MB、保留 90 天。

启动器打开项目时，即使 MQTT 中断，仍可通过命名管道接收已注册本地模块的日志并保存到项目的 `logs/<模块>/*.jsonl`。

队列满时可能丢失部分记录。

新日志按接收顺序添加到列表底部。默认开启**自动滚动**。关闭后，接收新日志时会保留阅读位置。**暂停**会停止刷新列表，恢复后显示期间收到的日志。

<a id="log-filter"></a>

在**日志 → 全部模块**中勾选 Vision 和 Motion。**仅显示所选模块**只显示这两个模块的日志。**在全部日志中高亮**保留其他行，并用圆角边框标出所选模块的日志。取消全部选择可查看没有高亮的完整列表。两种模式都可按级别和关键词筛选。

<a href="https://github.com/user-attachments/assets/d3b416b2-c844-4ab7-8129-95fac0a68dfd"><img src="https://github.com/user-attachments/assets/d3b416b2-c844-4ab7-8129-95fac0a68dfd" width="830" alt="突出显示多个模块的日志 · Vision + Motion"></a>

双击行可定位模块。可将显示的日志导出为 CSV 或 JSON。

筛选和清空历史不影响文件。

#### 追踪模块异常

假设相机 A 读取第 42 帧超时。在 .NET 中导入 `Microsoft.Extensions.Logging`，同时传入异常对象和参数。

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "第 {Frame} 帧超时，相机 {CameraId}", 42, "A");
}
```

搜索 `CameraId` 或 `Frame`。详情和 JSON 中包含异常类型 `ExceptionType`、调用堆栈 `StackTrace`、模板 `MessageTemplate` 和参数 `Properties`。

**设置 → 日志 → 异常退出时保存小型转储** (`EnableDumps`) · 每个项目默认启用。正常退出、手动强制结束或处理后继续运行的异常不会产生转储。

1. 异常退出后搜索 `AbnormalExit`，查看 PID、退出码和 `DumpPath` 或 `DumpError`。
2. 选择一个模块。 **启动 ▾ → 在 Visual Studio 中打开小型转储…**
3. 按本地时间、PID 和大小选择文件，最新文件排在最前面。点击 **Visual Studio** 打开转储，模块不会重新启动。查看源代码位置需要同一次生成的可执行文件和 PDB。

> `logs/<ID>/crash-*.dmp` · 只有启动器启动的模块能在退出前发出通知。SDK 初始化之前发生错误或进程被强制终止时，可能仅留下退出码。转储沿用日志保留期限，可能含有敏感信息，请限制文件夹的访问权限。

<a id="gateway-settings"></a>

### 网关设置

[GEM300](GATEWAY_GEM300.zhCN.md) · 在网关中添加 GEM300，设置被动 HSMS 地址、配方列表及响应超时。选择运行中的模块，打开 HSMS → 作业。

**网关 → 映射**

在**网关 → 添加网关**中选择类型，填写唯一模块 ID，选择**内置**或**自定义 EXE**。

请选择对应类型的已发布程序。

启动器将实例目录作为第一个参数传入。

检查两个选项卡中的设置和主题后保存。

每个实例使用 `projects/RealLink1/gateways/<ID>/`。

根目录的 JSON 和 CSV 是模板。

请区分 MQTT 客户端 ID、发布主题及监听端口。

只需重启修改过的模块。

请分别确认 PID、MQTT 连接、日志及设备数据质量。

可配置 SECS/GEM 的 HSMS 定时器、Linktest 和消息跟踪。选中运行中的模块，单击 **HSMS** 查看变量、报告、报警和通信记录。

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.zhCN.md) · [Modbus TCP](GATEWAY_MODBUS.zhCN.md) · [OPC UA Client](GATEWAY_OPCUA.zhCN.md) · [OPC UA Server](GATEWAY_OPCUASERVER.zhCN.md) · [SECS/GEM](GATEWAY_SECSGEM.zhCN.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.zhCN.md) · [Siemens S7](GATEWAY_S7.zhCN.md) · [Omron FINS/TCP](GATEWAY_FINS.zhCN.md)

<a id="native-modules"></a>

### 模块生命周期

启动器在同一列表中管理已注册的模块。拖动第一列的序号即可调整启动顺序。

无窗口的 .NET 应用将 `client.ShutdownRequested` 传给 Web 主机。Launcher 会请求桌面应用关闭窗口。

连接前即可看到模块 ID。请在 MQTT 列确认连接状态。

每个并发连接须使用唯一 ID。

通过 Launcher 启动的 WPF、WinForms、Web 和 MFC 示例使用注册 ID。

| 所需功能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信与日志 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 启动、停止和重置回调 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 上述回调和本地最新数值 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

同一客户端即可处理 MQTT 通信和模块命令。

C 和 C++ 通过 `reallink2_c.h` 使用同一套 UTF-8 C API。

MSVC 链接对应的导入库，C++Builder 通过 `GetProcAddress` 加载函数。 需要启动和停止回调时调用 `rl2_module_host_run`，直接连接时使用 `rl2_mqtt_connect`。所有操作结束后用 `rl2_mqtt_destroy` 释放句柄。

处于 `Warning` 状态时模块继续运行。

选择模块即可查看或复制警告。

在 .NET 中设置 `WarningMessage`，问题解决后将其设为 `null`。

`Error` 表示需要恢复。

请先查看 `ErrorMessage` 和异常详情，再复位并重新启动。

C++ 和 C 通过下表中的回调返回 UTF-8 消息。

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

首次启动前执行初始化。

重置时先停止，再清除状态并重新初始化，进入 `Ready` 等待下次启动。

原生回调同步执行。

请在 UI 线程之外运行宿主，并在宿主返回之前保持模块有效。

<a id="module-library"></a>

## EXE 和 .NET DLL 模块

EXE 在 `Main` 中调用 `ModuleHost.RunAsync`。.NET DLL 无需 `Main`。启动器为每个 DLL 实例启动一个独立的 `ModuleHost.exe` 进程。

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

将 .NET 10 类库编译为 AnyCPU 或 x64。

只公开一个继承 `RealLinkClient` 的具体类，提供接受 `RealLinkModuleConfig` 的公共构造函数。

宿主传入注册 ID，默认启用自动重连。

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

也可以在公共无参构造函数中自行配置。

使用 `RealLinkSampledClient` 时，请以此方式将主题和 `ClientId` 写入 `RealLinkSampledModuleConfig`。

部署整个发布目录。

保留匹配的 PDB 即可在调试启动时暂停在初始化之前，也可以附加到运行中的宿主。

原生模块使用 EXE。

## 连接自定义模块

Windows 上的 .NET 8–10 模块可在 F5 调试、命令行和 Launcher 中使用同一入口。

注册相同的项目和模块 ID。

若仅管理独立进程，留空 EXE 路径，该条目默认不参与批量启动。

普通 MQTT 连接不提供生命周期控制。

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // 直接运行时，请在启动器中注册相同的项目和模块 ID。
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

直接运行时使用代码配置。

启动器按模块、项目、全局的顺序选择设置。

程序模式保留代码设置。

TCP 和共享内存均可指定是否自动重连。

模块名称、MQTT 客户端和日志共用一个 ID。直接运行时只需设置 .NET 的 `ClientId` 或 C 的 `client_id`。如果在启动器中注册为 `Camera`，从启动器运行时，代理和日志也会显示 `Camera`。每个并发连接都需要唯一的 ID。

SDK 自动读取启动器设置。直接运行时使用同一个 Main。在启动器中停止模块。

启动代理，按 F5 运行 [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)。在 `equipment/console/sequence/cycleHz` 查看每秒实际循环次数。

在 `OnInitializeAsync` 和 `OnStartingAsync` 中完成准备并等待基类连接。

`ExecuteAsync` 应响应取消，在 `finally` 中释放设备资源。

`IRealLinkModule` 提供 `InitializeAsync`、`StartAsync`、`StopAsync`、`ResetAsync`、`State` 和 `ErrorMessage`。

控制请求通过同一用户的本地命名管道传递。

只有启动进程的 Launcher 可请求该进程退出。

独立模块会在原进程内重置并重启任务。

无响应时需由操作员检查。

## 发布与验证

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

在 Launcher 的 `default` 项目中添加 `bin/publish/console/CSharpConsoleApp.exe`，ID 为 `CSharpConsoleApp`。外部发布目录会复制到项目中。每个 ID 只运行一个实例。

替换网关文件前请停止模块。请将设置和映射保存在项目目录中。

## MCP · 在本机连接 AI 工具

[MCP — 使用 AI 检查设备状态](MCP.zhCN.md)

`http://127.0.0.1:18771/mcp`

在当前项目的 **设置 → MCP** 中启用服务，生成令牌，立即复制并保存。为 Streamable HTTP 客户端设置请求头 `Authorization: Bearer <token>`。每个应用使用独立令牌，有效期为 30 天。更改权限后请重新生成，撤销后也要保存。结果可能传给外部 AI 服务。可在能独立显示的 MCP 选项卡查看最近 250 条访问记录。

询问“F01 为什么延迟？”查看 `launcher_modules`、`launcher_metrics` 和 `launcher_logs`。允许正文后可查看消息和调用堆栈。`launcher_topics` 和 `launcher_gateway_check` 可离线比较规则与映射。授权指定 ID 后，通过 `launcher_plan` 检查顺序，在 60 秒内用一次性编号调用 `launcher_execute`，并在本机确认。

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
