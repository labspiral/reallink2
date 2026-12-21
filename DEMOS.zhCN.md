# RealLink2 · 演示

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [日本語](DEMOS.jaJP.md) · [Deutsch](DEMOS.deDE.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.zhCN.md) · [.NET / Native C API](API.zhCN.md)

模块是负责一项工作的程序。代理传递消息。启动器负责启动和停止程序。

## 从这里开始

在 Visual Studio 中选择启动项目。

C 和 C++ 使用 `SpiralLab.RealLink2.CApi/lib/x64` 或 `SpiralLab.RealLink2.CApi/lib/Win32` 中的 DLL 和导入库。

MFCApp 需要 v143 的 MFC 组件。

从 [GitHub Releases](https://github.com/labspiral/reallink2/releases) 下载适用于 Windows x64 的 RealLink2 Broker 和 Launcher 一体化安装程序。

默认同时选择 Server 和 Launcher，取消勾选其中一个即可单独安装另一个。

请先安装 .NET 10 Desktop Runtime 和 ASP.NET Core 10 Runtime (x64)。

代理允许匿名明文 TCP 连接，请使用隔离的测试网络。

生成示例后，在启动器设置中将项目根目录设为 `bin/<Debug|Release>/projects`，选择 `default` 并点击**检测模块**。

勾选需要的模块并点击**保存**。要查看可执行文件的位置，请在列表中选中模块，然后点击**打开模块文件夹**。

程序运行后也可能尚未连接，请查看 MQTT 列确认连接状态。

<details>
<summary>程序在哪里？</summary>

```text
bin/<Debug|Release>/projects/default/
  modules/MelsecGatewayApp/net9.0/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/net9.0/ModbusGatewayApp.exe
  modules/AdsGatewayApp/net9.0/AdsGatewayApp.exe
  modules/S7GatewayApp/net9.0/S7GatewayApp.exe
  modules/FinsGatewayApp/net9.0/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/net9.0/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/net9.0/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/net9.0/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  modules/CSharpServiceApp/net9.0-windows/CSharpServiceApp.exe
  modules/VbApp/net9.0-windows/VbApp.exe
  modules/CSharpWebApp/net9.0/CSharpWebApp.exe
  modules/WinFormsApp/net9.0-windows/WinFormsApp.exe
  modules/WpfApp/net9.0-windows/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

请先查看 [CApp](demos/default/CApp/main.c) 或 [CppApp](demos/default/CppApp/CppApp.cpp)。启动器指南列出了启动、停止和重置函数。 [模块生命周期](LAUNCHER.zhCN.md#native-modules)

启动器在同一列表中管理已注册的模块。拖动第一列的序号即可调整启动顺序。

拖动第一列，在同一列表中调整模块顺序。启动器从上到下启动已启用的模块，按相反顺序停止。多选时也遵循此顺序。重置和调试需要 `ModuleHost`。

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## 运行虚拟设备

在 `hmi/Program.cs` 查看订阅列表，在 `hmi/OperatorWindow.xaml.cs` 查看 `control/cmd` 的发布。`Controller.cs` 检查请求并向设备分配任务，`Device.cs` 返回带相同 ID 的结果。HMI 读取 `state` 刷新画面。

无需实际硬件。HMI 发送请求，控制器检查各模块的响应并决定下一步。建议先在 EFEM 上选择 **5 wafers**。

每个示例都包含自己的源代码。如果只复制 EFEM，请将 `demos/example_efem/` 和 `SpiralLab.RealLink2.CApi/` 放在同一根目录下。C++ 项目使用第二个文件夹中的头文件和库。

1. 在 Visual Studio 中打开下表中的一个解决方案，使用 .NET 9 和 MSVC v143 C++ 工具生成 **Debug / x64**。每台设备都有独立的项目。
2. 启动代理。在启动器中将项目集合目录设为 `bin/Debug/projects`，选择下表中的项目，点击 **Detect modules**，每个文件夹注册一个可执行文件。
3. 每个运动轴只能选 **C# 或 C++** 中的一个。例如 `efem/modules/efem_motion/` 下的 `net9.0/motion.exe` 和 `x64/motion.exe` 使用同一 ID 和主题。其余模块选 .NET 9。按设备、控制器、HMI 的顺序注册，然后点击 **Equipment Start**。
4. 在 HMI 点击 **Connect → Home**。显示 **Referenced** 后选择配方并点击 **Start**。**Stop** 暂停，**Resume** 继续。**Warning** 显示警告，**Fault** 停止流程。发生故障或批次完成后点击 **Reset → Home**。

| 项目与解决方案 | 运动轴 | 观察内容 |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | 在两个装载口之间搬运晶圆并对准缺口。 |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | 模拟定位、打标和读取序列号。第 4 件对比度低。 |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | 从上料到出料共五站，分出三件宽度超差的产品。 |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | 模拟主机通过 HSMS 与本地网关通信。查看 SVID 101 和 CEID 1001。 |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | 观察三片晶圆进入检测腔并返回原槽位。 [GEM300](GATEWAY_GEM300.zhCN.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | 两台相机发送图像。查看 3 号面板的暗线和 6 号的亮点。 |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | Modbus TCP 网关读取虚拟 PLC 的 HR0–HR2。第 4 件压力不足。 |

<a id="gem-start"></a>

在 GEM 示例中，依次选择 **Home → Remote → Host start**，确认 HMI 显示 **Online Remote**。网关收到 `S2F41 START` 并回复 `S2F42 / HCACK 0` 后，模拟主机向 `equipment/gem_equipment/01/gem/remote/start` 发布 `{"Id":"d01","Name":"START","HCACK":0}`，不设 Retain。控制器核对等待中的请求 ID 和运行条件后才启动。主机重新连接后恢复到 **Online Local**。

GEM 界面分别显示通信、控制权限和加工状态。示例主机通过 `S1F3 → S1F4` 读取 SVID 105、106、107。远程运行时显示 `Communicating / Online Remote / Executing`。

主题见项目的 `topics.csv`。EFEM 示例可订阅 `equipment/efem/01/#`。每次命令用新的 Id，关闭 Retain。350 ms 未收到新指令时轴停止。模拟器不能替代设备安全系统。

GEM 和 PLC 分别使用本地 TCP 端口 15501 和 15502。普通生成请连同子目录一起复制。如下发布可在 Windows x64 仅部署一个可执行文件和可编辑的 JSON、CSV。需要 .NET 9 运行时。

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## 检查一片晶圆

无需相机或电机，就能模拟检查一片 300 mm 晶圆。**运动模块**控制移动并决定是否合格。**视觉模块**为每个晶粒分类。**HMI** 发送操作请求，显示运动模块确认的结果。

1. 生成 [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln) 并启动 Broker。此解决方案会创建独立的 `wafer_inspection` 项目。
2. 将 Launcher 的项目集合目录设为 `bin/Debug/projects`。选择 `wafer_inspection`，点击 **Detect modules**，每个文件夹选一个可执行文件。下例使用 .NET 9。
3. 按 `vision` → `motion` → `hmi` 的顺序注册，点击 **Equipment Start**。在 HMI 上点击 **Connect**，看到 **CAM 01 / Online** 后点击 **Start**。

用 **Debug / x64** 构建。请在启动器中为 `motion` 选择 [C#](demos/example_wafer_inspection/motion/Program.cs) 或 [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp) 中的一个。两者使用相同的 ID 和命令，输出相同的晶圆图和各 Bin 数量。`vision` 和 `hmi` 无需更换。

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop** 会保留晶圆图。**Resume** 从下一个未检查的晶粒继续。停止后点击 **Reset**，平台回到原点，晶圆图和计数清零。手动操作时先打开 **Chuck vacuum**，再打开 **Clamp**。按相反顺序释放。

打开 **Low light**，黄灯亮起并显示 W201，检查继续。检查时点击 **Simulate camera fault** 可模拟丢失一次响应。1.5 秒后红灯亮起并显示 E201。点击 **Reset** 恢复。

每格的数字是分类码 Bin。示例共检查 221 个晶粒。1 良品 199 个、2 划痕 10 个、3 异物 7 个、4 崩边 5 个。将鼠标移到晶粒上可查看行列号。

在 Broker 中订阅 `equipment/wafer_inspection/01/#`。向 `control/cmd` 发送 `{"Id":"run01","Name":"Start"}`，在 `control/ack` 查看是否接受。每次使用新的 ID，并关闭 Retain。运动模块核对 `vision/trigger` 和 `vision/result` 的拍摄 ID，更新 `state`，最后通过 `inspection/result` 发布晶圆图与 `BinCounts`。

相机超时时，请在代理中查找与 `vision/trigger` 拍摄 ID 相同的 `vision/result`，并在启动器中核对 `motion` 与 `vision` 的日志时间。 [条件捕获与离线回放](BROKER.zhCN.md#trace) · [突出显示多个模块的日志](LAUNCHER.zhCN.md#log-filter)

首次生成时会复制 [topics.csv](demos/example_wafer_inspection/topics.csv)，供 Launcher 的主题编辑器使用。在 [Inspection.cs](demos/example_wafer_inspection/Inspection.cs) 中查看消息格式，在 [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs) 中修改控制条件，在 [InspectAsync](demos/example_wafer_inspection/vision/Program.cs) 中替换模拟相机。

<a id="motion-demo"></a>

## 模拟 X 轴移动

桌面示例中依次单击 Connect → Subscribe → Request，通过 serviceApp/request 查询 CSharpServiceApp 状态。单击 Publish 发送移动指令，在 motion/x/result 中核对指令 ID。MFCApp.cpp 直接调用 C API。

1. 启动代理，然后运行 **CSharpServiceApp**。每次都从 0 开始模拟移动，无需连接实际设备。

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. 打开 **WinFormsApp**、**VbApp**、**WpfApp**、**MFCApp** 或 **CppBuilderApp**。先单击 **Connect**，再单击 **Subscribe** 订阅状态、位置和结果。
3. 将目标位置设为 100，单击一次 **Publish**。关闭 Retain，每次使用新的命令 ID。下图使用 `m01`。

```json
{"id":"m01","command":"Move","position":100}
```

在代理服务器的[事务](BROKER.zhCN.md#sessions)中查找实际命令 ID。位置到达 100 后，若在 `motion/x/result` 上收到相同 ID 的 `Completed`，则表示移动完成。若超时，请先核对客户端的重连时间和启动器日志。

```mermaid
sequenceDiagram
    participant App as WinFormsApp
    participant Broker
    participant Service as CSharpServiceApp
    App->>Broker: motion/x/cmd · Move 100 (m01)
    Broker->>Service: Move 100 (m01)
    Service->>Broker: Moving
    Broker->>App: motion/x/state · Moving
    Service->>Broker: 25.0
    Broker->>App: motion/x/position · 25.0
    Service->>Broker: 60.0
    Broker->>App: motion/x/position · 60.0
    Service->>Broker: 100.0
    Broker->>App: motion/x/position · 100.0
    Service->>Broker: Ready
    Broker->>App: motion/x/state · Ready
    Service->>Broker: Completed (m01)
    Broker->>App: motion/x/result · Completed (m01)
```

启用 **Auto read** 后，界面每 100 毫秒读取一次最新值。也可以单击 **Read** 读取一次。结果 ID 与发送的 ID 相同且状态为 `Completed` 时才表示本次移动成功。仅凭 `Ready` 无法确认哪条命令已完成。

```json
{"id":"m01","status":"Completed","position":100.0}
```

界面只显示最近收到的值，可能跳过中间位置。可在代理的通信历史中查看每条消息。移动期间发送其他命令会返回 `Busy`，目标超出 0 到 1000 时返回 `Rejected`。如果连接中断，请先确认轴状态再发送下一条命令。

运行 **CSharpWebApp**，在 `http://127.0.0.1:5080` 可进行相同操作。**Send request** 通过 `serviceApp/request` 查询服务状态，最多等待 3 秒。移动期间也可以查询。请从 `motion/x/result` 确认移动结果。

[API · 四个主题的作用](API.zhCN.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

<a id="demo-framework"></a>

## 选择示例使用的 .NET 版本

客户端和网关包均支持以下四种环境。示例默认使用 .NET 9。如需切换版本，请在 `reallink2.sln` 所在的文件夹中打开 PowerShell。

在 Visual Studio 中，使用启动按钮旁的选项选择目标版本。在命令行中用 `-f` 指定版本。要用 .NET 9 运行 WinForms、WPF 和 Windows 服务，请使用 `-f net9.0-windows`。SDK 10 及以上版本还支持选择 .NET 10。

| 目标 | `-f` | 示例 |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | 全部 14 个 |
| .NET Framework 4.8.1 | `net481` | 除 CSharpWebApp 外的 13 个 |

### 编译控制台示例

在 Windows 上安装 .NET Framework 4.8.1 目标包。`CSharpWebApp` 使用 ASP.NET Core，请选择 .NET 8、9 或 10。

```powershell
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

在 `127.0.0.1:1883` 启动代理，再运行 `CSharpConsoleApp`。用已连接的测试客户端向 `equipment/console/sequence/input` 发送数字 `12.5`。查看 `equipment/console/sequence/output`，值应为 `25`。

### 不连接 PLC 即可检查网关配置

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

看到 `Offline check passed.` 表示配置文件和映射文件已通过检查。检查时不会连接设备。

在启动器中将项目根目录设为 `bin/Release/projects`。检测模块时，为每个模块选择一个运行版本。下例使用 .NET 9。

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## RealLink2 代理服务器 · `127.0.0.1:1883`

在仓库根目录的 Developer PowerShell 中执行。

代理停止时，点击“新建”创建空项目 `demo` 或复制现有项目，选择该项目后启动代理。

后续运行可用第二条命令直接启动。

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**设置 → 常规 → 语言 → 保存** · **项目 → 启动代理**

- **新建客户端 A → 连接** → `test/#` → **订阅**
- **新建客户端 B → 连接** → `test/value` → `{"value":12.5}` → **发布**
- **A → 已接收** · **主题监视器 → 载荷**
- **退出服务器** → 代理将停止，所有客户端的连接将断开。

<a id="native-json"></a>

## 用 C 和 C++ 收发 JSON

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.zhCN.md)

1. 用同一配置生成 `CApp` 和 `CppApp`。在 `127.0.0.1:1883` 启动代理。先用测试客户端订阅 `cApp/ready` 和 `cppApp/ready`。
2. 先启动 CppApp，再启动 CApp，无需参数。在启动器中将 CppApp 排在 CApp 前面。

CApp 在进入循环前向 cppApp/check 发送 {"id":7}，最多等待 500 毫秒。CppApp 回复 {"ready":true}。即使没有回复，循环也会启动。

**RealLink2 代理服务器**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

启动通知使用 rl2_mqtt_json_encode 和 rl2_mqtt_json_decode。可用 rl2_mqtt_json_dump 格式化副本。

使用 Sampled 时，将 `cApp/ready` 等 JSON 主题加入 `directPublishTopics` 或 `direct_publish_topics`，在循环外发布。`writeTopics` 和 `write_topics` 仅用于数值。

## [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/default/CppApp/CppApp.cpp)

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

先启动 CppApp，再启动 CSharpConsoleApp。C# 启动时发布 `b/test`。C++ 原样回复 `cppApp/request` 的请求，C# 响应 `consoleApp/request`。

```powershell
dotnet run -f net9.0 --project demos/default/CSharpConsoleApp
```

### 使用 C、C++ 和 C# 练习 Sampled

向输入发送 12.5，确认输出为 25。循环读取本地值，后台任务发布最新结果。

| Sampled 示例 | 读取数值 | 发布数值 |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

启动 CApp、CppApp 或 CSharpConsoleApp。

订阅 `equipment/+/sequence/output`，向对应输入发送一次不保留的 `12.5`。

输入值在 250 ms 内有效，其间会重复输出 `25`。

每轮处理本地采样后调用 `Sleep(1)` 或 `Thread.Sleep(1)`。仅 MQTT 工作线程每 10 ms 检查输出，中间值可能被跳过。

晶圆检测站测量 X、Y 方向的半径，单位为毫米。向 input 发送 75，output 显示直径 150。另一轴使用 input2 和 output2。向 count 发送已检数量 37，remaining 显示 100 片中还剩 63 片。

| 演示 | 输入 | 输出 |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

向 `input2` 发送 `4.5`，在 `output2` 查看 `9`。订阅 `equipment/+/sequence/+` 即可查看两组输入和输出。

各组使用相同的应用前缀。

`run_cycle` (C/C++) 和 `RunCycleAsync` (C#) 读取三个数值采样。

`count` 仅接受 0 到 100 的整数。

普通 MQTT 回调处理 JSON 布尔值和 UTF-8 文本。

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

订阅 `equipment/+/sequence/cycleHz`。每个运行中的模块约每秒发送一次实际循环次数除以经过秒数的结果。无输入时也计数，排除重置等待时间。实际频率受处理时间和调度影响。

要比较 CApp、CppApp 和 CSharpConsoleApp 的运行频率，请等每个应用至少发布一次。在代理中搜索 `equipment/+/sequence/cycleHz`，点击 **+ 结果**。[监视](BROKER.zhCN.md#watch-list) 中每个应用占一行。数字表示每秒执行的循环次数，与每秒发送的 MQTT 消息数不同。

## Windows 和 Web 客户端

| 演示 | 操作 |
| --- | --- |
| [CSharpServiceApp](#platform-service) | 启动时订阅 `motion/x/cmd` 和 `serviceApp/request`。移动时发布进度，仅对独立的简短查询使用 `ReplyAsync`。 |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · 收到消息后用 `TryRead` 读取本地值。界面定时器只控制显示刷新频率。 |
| [MFCApp](#platform-mfc) | 接收回调保存最新的状态和结果文本。通过 SDK 读取位置数值。发布函数的最后一个参数为 0 表示禁用 Retain。 |
| [CppBuilderApp](#platform-builder) | 使用 C++Builder XE4 或更高版本生成 Win32 或 Win64 应用。项目会自动复制对应的 DLL。 |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.zhCN.md#request-example) |

<a id="speed-demo"></a>

## 用 Python 和 Delphi 读取输送带速度

在代理中订阅 equipment/demo/+/speed。各应用发布 12.5 mm/s，不保留消息，然后用 rl2_mqtt_try_read 读取本地收到的值。可在启动器中修改端口。

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| 演示 | 组件 |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/default/PythonApp/reallink.py) |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas) |

```powershell
python demos/default/PythonApp/main.py
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## 何时保留消息

定期发送的测量值使用 `RETAIN=0`。对于新订阅者需要立即获取的状态（如当前运行模式），使用 `RETAIN=1`。

<a id="module-template"></a>

## 创建 .NET 模块

安装 .NET 9 SDK 并使用 Visual Studio 2022 17.12 或更高版本打开 `reallink2.sln`。`reallink2.sln` 中的 .NET 示例从 NuGet.org 还原 `SpiralLab.RealLink2`。如需网关，请单独打开 [gateway 文件夹](https://github.com/labspiral/reallink2/tree/main/gateway)中对应的 `.csproj`。安装 `SpiralLab.RealLink2.Gateway` 时会自动安装客户端包。 每个项目都在自己的 `.csproj` 或 `.vbproj` 中设置输出路径和包版本。`Version="1.*"` 会选择 RealLink2 1.x 的最新稳定版。

在示例仓库根目录执行以下命令，即可用 NuGet 模板创建自己的 `SensorApp` 项目。

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

将 `bin/publish/vision/SensorApp.exe` 注册为 `vision` 并启动。订阅 `inspection/vision/result`，向 `inspection/vision/input` 发送数字 `42.25`。检查五秒内收到的 JSON 中 `fresh` 是否为 `true`。

[EXE 和 .NET DLL 模块](LAUNCHER.zhCN.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[日志](LAUNCHER.zhCN.md#module-logs) — 引用 `Microsoft.Extensions.Logging`，调用 `client.Logger.LogInformation("Ready {Topic}", topic)` 记录日志。

独立运行时，向 `RealLinkFactory.Create(config, logger)` 传入 `ILogger`。

原生程序使用 `rl2_log`。

请在控制循环外记录。 发布时代理停止请处理 `IOException`。

消息是否送达无法确认，重连后只恢复订阅，不重发命令。

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

用模板创建的模块记录首次发布结果和每次复位。单独运行自定义网关时，向 `GatewayHost.RunModuleAsync` 传入 `logger: logger` 即可获取相同的诊断信息。

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.zhCN.md#gateway-settings) — 将 TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC、Modbus TCP 和 OPC UA 数据映射到 MQTT 主题，并作为 SECS/GEM 被动服务器运行。 [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

在**网关 → 添加网关**中选择类型，填写唯一模块 ID，选择**内置**或**自定义 EXE**。

请选择对应类型的已发布程序。

启动器将实例目录作为第一个参数传入。

检查两个选项卡中的设置和主题后保存。

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.zhCN.md) · [Modbus TCP](GATEWAY_MODBUS.zhCN.md) · [OPC UA Client](GATEWAY_OPCUA.zhCN.md) · [OPC UA Server](GATEWAY_OPCUASERVER.zhCN.md) · [SECS/GEM](GATEWAY_SECSGEM.zhCN.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.zhCN.md) · [Siemens S7](GATEWAY_S7.zhCN.md) · [Omron FINS/TCP](GATEWAY_FINS.zhCN.md)

本机测试时，在启动器中选择共享内存，名称与代理一致，默认为 `reallink2`。直接运行时启用 `IsUseSharedMemory`。不同 Windows 会话之间使用 TCP。 C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 代理服务器](BROKER.zhCN.md)

按 F5 使用本地 JSON 和 CSV 启动网关模块。请先检查连接地址。使用 `--check` 仅进行离线检查。

## 各平台示例

- MQTT 5 · `127.0.0.1:1883` · [演示](DEMOS.zhCN.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- 在 Visual Studio 中选择启动项目。
  - C 和 C++ 使用 `SpiralLab.RealLink2.CApi/lib/x64` 或 `SpiralLab.RealLink2.CApi/lib/Win32` 中的 DLL 和导入库。
  - MFCApp 需要 v143 的 MFC 组件。

<a id="platform-console"></a>

<details>
<summary>C# · 控制台 (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        const string topic = "equipment/demo/csharp/speed";
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-csharp" });
        using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(5));
        IMqtt mqtt = client;
        await client.StartAsync(timeout.Token);
        await mqtt.SubscribeAsync("equipment/demo/+/speed", cancellationToken: timeout.Token);
        await mqtt.PublishAsync(topic, 12.5, cancellationToken: timeout.Token);

        TopicValue sample;
        while (!mqtt.TryRead(topic, out sample))
            await Task.Delay(10, timeout.Token);

        Console.WriteLine(sample.Text);
        await client.StopAsync();
    }
}
```

</details>

<a id="platform-vb"></a>

<details>
<summary>VB.NET · WinForms</summary>

[Program.vb](demos/default/VbApp/Program.vb) · [Form1.vb](demos/default/VbApp/Form1.vb) · [Form1.Designer.vb](demos/default/VbApp/Form1.Designer.vb)

[Connect → Subscribe → Publish](#motion-demo)

```vbnet
Await client.ConnectAsync()
Await client.SubscribeAsync(New String() {"motion/x/state", "motion/x/position", "motion/x/result"})

Dim id As String = Guid.NewGuid().ToString("N")
Dim move = New With {.id = id, .command = "Move", .position = 100}
client.Topics.Forget("motion/x/result")
Await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce)
```

收到消息后用 `TryRead` 读取本地值。界面定时器只控制显示刷新频率。

```vbnet
Dim value As TopicValue = Nothing
If client.TryRead("motion/x/position", value) Then txtPosition.Text = value.Text
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

[Program.cs](demos/default/WinFormsApp/Program.cs) · [Form1.cs](demos/default/WinFormsApp/Form1.cs) · [Form1.Designer.cs](demos/default/WinFormsApp/Form1.Designer.cs)

[Connect → Subscribe → Publish](#motion-demo)

```csharp
await client.ConnectAsync();
await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result" });

string id = Guid.NewGuid().ToString("N");
var move = new { id, command = "Move", position = 100 };
client.Topics.Forget("motion/x/result");
await client.PublishAsync("motion/x/cmd", move, QualityOfServiceLevels.AtLeastOnce);
```

收到消息后用 `TryRead` 读取本地值。界面定时器只控制显示刷新频率。

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

[Program.cs](demos/default/WpfApp/Program.cs) · [MainWindow.xaml](demos/default/WpfApp/MainWindow.xaml) · [MainWindow.xaml.cs](demos/default/WpfApp/MainWindow.xaml.cs)

[Connect → Subscribe → Publish](#platform-winforms) · 收到消息后用 `TryRead` 读取本地值。界面定时器只控制显示刷新频率。

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

启用 **Auto read** 后，界面每 100 毫秒读取一次最新值。也可以单击 **Read** 读取一次。结果 ID 与发送的 ID 相同且状态为 `Completed` 时才表示本次移动成功。仅凭 `Ready` 无法确认哪条命令已完成。

</details>

<a id="platform-service"></a>

<details>
<summary>Windows 服务 · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

启动时订阅 `motion/x/cmd` 和 `serviceApp/request`。移动时发布进度，仅对独立的简短查询使用 `ReplyAsync`。

```csharp
await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
```

```csharp
await PublishAsync("motion/x/result", new { id, status = "Completed", position = target },
    Qos, cancellationToken: token);
```

[motion/x/cmd → motion/x/result](#motion-demo)

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · 控制台</summary>

C 和 C++ 通过 `reallink2_c.h` 使用同一套 UTF-8 C API。

MSVC 链接对应的导入库，C++Builder 通过 `GetProcAddress` 加载函数。 需要启动和停止回调时调用 `rl2_module_host_run`，直接连接时使用 `rl2_mqtt_connect`。所有操作结束后用 `rl2_mqtt_destroy` 释放句柄。 [CppApp](demos/default/CppApp/CppApp.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

static int start(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    return rl2_mqtt_connect(client);
}

static int stop(void *context)
{
    return rl2_mqtt_disconnect((rl2_mqtt_client *)context);
}

static int online(void *context)
{
    return rl2_mqtt_is_connected((rl2_mqtt_client *)context);
}

int main()
{
    rl2_config config = {};
    config.client_id = "guide-cpp";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_module_create(&config);
    if (!client) return 1;
    rl2_module hooks = {};
    hooks.context = client;
    hooks.on_starting = start;
    hooks.on_stopping = stop;
    hooks.is_connected = online;
    rl2_module_info info = { "default", {0}, "Inspection", config.client_id };
    int ok = rl2_module_host_run(&hooks, &info, NULL);
    rl2_mqtt_destroy(client);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-mfc"></a>

<details>
<summary>MFC · C++</summary>

[MFCApp.cpp](demos/default/MFCApp/MFCApp.cpp) · [MFCApp.vcxproj](demos/default/MFCApp/MFCApp.vcxproj)

接收回调保存最新的状态和结果文本。通过 SDK 读取位置数值。发布函数的最后一个参数为 0 表示禁用 Retain。

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

将目标位置设为 100，单击一次 **Publish**。关闭 Retain，每次使用新的命令 ID。下图使用 `m01`。 [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

使用 C++Builder XE4 或更高版本生成 Win32 或 Win64 应用。项目会自动复制对应的 DLL。 接收回调保存最新的状态和结果文本。通过 SDK 读取位置数值。发布函数的最后一个参数为 0 表示禁用 Retain。

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

将目标位置设为 100，单击一次 **Publish**。关闭 Retain，每次使用新的命令 ID。下图使用 `m01`。 [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

等待连接回调后再订阅。

在接收回调中复制数据，直到 `rl2_mqtt_destroy` 返回前都要保持回调有效。

演示等待 5 秒，失败时返回非零退出码。 [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/default/CApp/main.c)

```c
#include <windows.h>
#include <stdio.h>
#include "reallink2_c.h"

static const char topic[] = "equipment/demo/c/speed";
static HANDLE received;

static void __cdecl on_connected(void *context)
{
    rl2_mqtt_client *client = (rl2_mqtt_client *)context;
    if (!rl2_mqtt_subscribe(client, topic, 1, 0) ||
        !rl2_mqtt_publish_json(client, topic, "12.5", 1, 0))
        fputs("Subscribe or publish failed\n", stderr);
}

static void __cdecl on_message(const char *name, const void *data,
                               int bytes, void *context)
{
    if (bytes <= 0) return;
    printf("%s = ", name);
    fwrite(data, 1, (size_t)bytes, stdout);
    putchar('\n');
    SetEvent(received);
}

int main(void)
{
    received = CreateEventW(NULL, TRUE, FALSE, NULL);
    if (!received) return 1;
    rl2_config config = {0};
    config.client_id = "guide-c";
    config.is_auto_reconnect = 1;
    rl2_mqtt_client *client = rl2_mqtt_create(&config);
    int ok = client && rl2_mqtt_set_callbacks(client, on_connected, on_message, client)
        && rl2_mqtt_connect(client)
        && WaitForSingleObject(received, 5000) == WAIT_OBJECT_0;
    if (client) rl2_mqtt_destroy(client);
    CloseHandle(received);
    return ok ? 0 : 1;
}
```

</details>

<a id="platform-python"></a>

<details>
<summary>Python 3 · ctypes</summary>

[main.py](demos/default/PythonApp/main.py) · [reallink.py](demos/default/PythonApp/reallink.py)

以下为连接后的代码片段。完整示例会检查连接及各次调用结果，最多等待 5 秒接收消息，并在停止时断开连接。

```python
speed = ct.c_double()
if api.rl2_mqtt_subscribe(client, topic, 1, 0):
    if api.rl2_mqtt_publish_json(client, topic, b"12.5", 1, 0):
        deadline = time.monotonic() + 5
        while time.monotonic() < deadline:
            if api.rl2_mqtt_try_read(client, topic, 5000, ct.byref(speed)):
                print(speed.value)
                break
            time.sleep(0.01)
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

[DelphiApp.dpr](demos/default/DelphiApp/DelphiApp.dpr) · [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)

以下为连接后的代码片段。完整示例会检查连接及各次调用结果，最多等待 5 秒接收消息，并在停止时断开连接。

```pascal
if rl2_mqtt_subscribe(Client, SpeedTopic, 1, 0) = 0 then Exit;
if rl2_mqtt_publish_json(Client, SpeedTopic, '12.5', 1, 0) = 0 then Exit;
Deadline := GetTickCount64 + 5000;
while rl2_mqtt_try_read(Client, SpeedTopic, 5000, Speed) = 0 do
begin
  if GetTickCount64 >= Deadline then Exit;
  Sleep(10);
end;
Writeln(AnsiString(SpeedTopic), ' = ', Speed:0:1, ' mm/s');
```

</details>

<a id="platform-web"></a>

<details>
<summary>网页 · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

运行 **CSharpWebApp**，在 `http://127.0.0.1:5080` 可进行相同操作。**Send request** 通过 `serviceApp/request` 查询服务状态，最多等待 3 秒。移动期间也可以查询。请从 `motion/x/result` 确认移动结果。

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
