# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [한국어](README.koKR.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2 是面向半导体和显示面板制造设备的通信与模块管理平台。** 电机和执行器控制、人机界面（HMI）、视觉检测和激光控制可以分别开发。即使模块在不同平台上运行，使用 .NET、C 或 C++ 编写，也能通过 MQTT 5 以相同的方式交换数据。

[开发者手册](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.zhCN.docx) · [产品介绍（英语）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx) · [产品介绍（韩语）](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx)

## MQTT 简介

MQTT 按名称转发消息。名称称为**主题**，内容称为**载荷**。运动模块向 `motion/x/position` 发布 `25.0` 后，订阅此主题的操作界面和记录模块都会收到该值。

## 开发与组合模块

让每个模块只负责一项工作，先约定主题名称和数据格式。HMI 请求移动，控制器检查设备条件后通知运动模块。视觉模块报告检测结果，激光模块通知打标完成。

| 所需功能 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 通信与日志 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 启动、停止和重置回调 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 上述回调和本地最新数值 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.zhCN.md) · [演示](DEMOS.zhCN.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## 消息代理

代理服务器按主题将消息转发给订阅者。 在[拓扑](BROKER.zhCN.md#topology)中单击箭头可查看该路径的主题。 轴移动较慢时，可以对照[响应时间与重连记录](BROKER.zhCN.md#sessions)。 [代理服务器](BROKER.zhCN.md)

<a href="https://github.com/user-attachments/assets/64e32a77-753d-4402-bfbf-242db60db4cb"><img src="https://github.com/user-attachments/assets/64e32a77-753d-4402-bfbf-242db60db4cb" width="690" alt="趋势图与主题诊断"></a>

## 启动器

启动器按项目列表顺序启动已启用的模块，并按相反顺序停止。 单击时间线上的数字，逐一查看密集事件和对应的日志。 [启动器](LAUNCHER.zhCN.md) · [MCP](MCP.zhCN.md)

<a href="https://github.com/user-attachments/assets/9c42b681-d129-4733-9da6-d7022831b126"><img src="https://github.com/user-attachments/assets/9c42b681-d129-4733-9da6-d7022831b126" width="690" alt="控制循环状态"></a>

<a id="start"></a>

## 通过示例解决方案快速上手

1. 从 [GitHub Releases](https://github.com/labspiral/reallink2/releases) 下载适用于 Windows x64 的 RealLink2 Broker 和 Launcher 一体化安装程序。 先安装 .NET 10 Desktop Runtime 和 ASP.NET Core 10 Runtime (x64)，然后在安装程序中选中两个应用。
2. 使用 .NET 9 SDK 和 Visual Studio 2022 17.12 或更高版本以 Debug 配置生成 [reallink2.sln](reallink2.sln)。客户端 SDK 从 NuGet.org 自动还原。
3. 在隔离的测试网络中打开 Broker，点击 **启动代理**。默认地址为 `127.0.0.1:1883`。
4. 在 Launcher 的 **设置 → 常规 → 项目根文件夹** 中选择下方的父目录。它包含所有项目。请勿选择 `default` 或 `modules`。 `bin\Debug\projects`
5. 选择 `default` → **检测模块**，检查路径和 ID。勾选 `CSharpConsoleApp`，保存后点击 **启动设备**。
6. 在 Broker 中搜索 `equipment/console/sequence/cycleHz`。数值更新表示控制台正在发送数据。

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## 进阶示例

构建示例目录中的解决方案，在启动器中选择相应项目。每根轴只注册 C# 或 C++ 中的一个程序。 [DEMOS](DEMOS.zhCN.md#equipment-examples)

| 界面 | 设备示例 |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="在晶圆图上查看每颗芯片的缺陷与各分档数量。"></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>在晶圆图上查看每颗芯片的缺陷与各分档数量。 |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="机械手通过对准器将晶圆送往另一装载口。"></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>机械手通过对准器将晶圆送往另一装载口。 |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="选择配方，观察定位、打标和检测过程。"></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>选择配方，观察定位、打标和检测过程。 |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="将传送带上的产品按检测结果分拣。"></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>将传送带上的产品按检测结果分拣。 |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="通过主机远程启动，观察 GEM 通信、控制与加工状态。"></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>通过主机远程启动，观察 GEM 通信、控制与加工状态。 |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="GEM300 界面显示第一片晶圆已返回 FOUP01，第二片正在检测，第三片正在等待。"></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>跟踪三片晶圆从载具 FOUP01 进入检测室再返回原槽位的过程。 [GEM300](GATEWAY_GEM300.zhCN.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="比较两台相机的图像，找出面板缺陷。"></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>比较两台相机的图像，找出面板缺陷。 |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="对照 Modbus TCP 寄存器值与模拟压力变化。"></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>对照 Modbus TCP 寄存器值与模拟压力变化。 |

## MQTT 通信流程

先订阅反馈主题。一个命令有多次更新时，使用 `PublishAsync` 和 `TryRead`。只需一次回答的简短查询使用 `RequestAsync` 和 `ReplyAsync`。

```mermaid
sequenceDiagram
    participant H as WpfApp
    participant B as Broker
    participant M as CSharpServiceApp
    H->>B: SubscribeAsync motion/x/state, motion/x/position, motion/x/result
    M->>B: SubscribeAsync motion/x/cmd
    H->>B: PublishAsync motion/x/cmd · Move 100
    B->>M: motion/x/cmd
    M->>B: motion/x/state · Moving
    B->>H: Moving
    M->>B: motion/x/position · 25 → 60 → 100
    B->>H: 25 → 60 → 100
    M->>B: motion/x/state · Ready
    B->>H: Ready
    M->>B: motion/x/result
    B->>H: motion/x/result · Completed
```

## 支持的运行环境

| 组件 | 支持的运行环境 |
| --- | --- |
| .NET Framework 4.8.1+ | Windows · WinForms / WPF |
| .NET 8 / 9 / 10 | Windows · Linux (WinForms / WPF → Windows) |
| MSVC C++ / MFC | Windows x86 / x64 · DLL + LIB |
| C++Builder XE4+ | Windows Win32 / Win64 · DLL |
| [C](demos/default/CApp/main.c) · [Python](demos/default/PythonApp/main.py) · [Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86 / x64 · [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| Web | HTTP → ASP.NET Core → MQTT |

[选择示例使用的 .NET 版本](DEMOS.zhCN.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## 各平台示例

- [C# · 控制台 (.NET 8+)](DEMOS.zhCN.md#platform-console) · [VB.NET · WinForms](DEMOS.zhCN.md#platform-vb) · [WinForms · C#](DEMOS.zhCN.md#platform-winforms)
- [WPF · C#](DEMOS.zhCN.md#platform-wpf) · [Windows 服务 · .NET Worker](DEMOS.zhCN.md#platform-service) · [MSVC C++ · 控制台](DEMOS.zhCN.md#platform-cpp)
- [MFC · C++](DEMOS.zhCN.md#platform-mfc) · [C++Builder · VCL](DEMOS.zhCN.md#platform-builder) · [C17 · Windows](DEMOS.zhCN.md#platform-c)
- [Python 3 · ctypes](DEMOS.zhCN.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.zhCN.md#platform-delphi) · [网页 · ASP.NET Core + JavaScript](DEMOS.zhCN.md#platform-web)

## 使用网关

在启动器的网关页面选择 SECS/GEM · [GEM300](GATEWAY_GEM300.zhCN.md)、OPC UA 或 Modbus TCP 等协议，并将设备地址映射到主题。 [GATEWAY](GATEWAY.zhCN.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## 许可证

`SpiralLab.RealLink2` 和 `SpiralLab.RealLink2.Gateway` 可免费商用。可以将未经修改的 DLL 随成品应用程序一起免费再分发。禁止单独转售或修改 SDK。 (NuGet · `SDK-LICENSE.txt`)

- 商业使用 RealLink2 代理服务器需要购买许可证。
- 如果您已有有效的 SpiralLab.Sirius3 许可证密钥，即可免费使用 RealLink2 代理服务器，无需额外购买。
- 电子邮件 · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> 未连接许可证密钥时，代理以试用模式运行 30 分钟。

[代理服务器许可协议全文](LICENSE.zhCN.md)

[更新记录](HISTORY.zhCN.md) · [第三方许可](THIRDPARTY-LICENSE.zhCN.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). 保留所有权利。
