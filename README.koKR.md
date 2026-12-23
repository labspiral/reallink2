# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2는 반도체·디스플레이 제조 장비를 위한 통신·모듈 관리 플랫폼입니다.** 모터와 액추에이터 제어, 작업자 화면(HMI), 비전 검사, 레이저 제어를 각각 독립된 프로그램으로 개발할 수 있습니다. 서로 다른 플랫폼에서 .NET, C, C++로 만든 모듈도 MQTT 5로 같은 방식으로 데이터를 주고받습니다.

[개발자 매뉴얼](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.koKR.docx) · [영업용 소개 자료(한국어)](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx) · [영업용 소개 자료(영어)](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx)

## MQTT 소개

MQTT는 이름표가 붙은 메시지를 주고받는 방식입니다. 이름표를 **토픽**, 내용물을 **페이로드**라고 합니다. 모션 모듈이 `motion/x/position`에 `25.0`을 발행하면, 이 토픽을 구독한 HMI와 기록 모듈이 같은 값을 받습니다.

## 모듈 개발과 구성

모듈마다 한 가지 일을 맡기고 토픽 이름과 값의 형식을 먼저 정하세요. 예를 들어 HMI는 이동을 요청하고, 제어기는 운전 조건을 확인한 뒤 모션에 지시합니다. 비전은 검사 결과를 보내고 레이저는 가공 완료를 알립니다.

| 필요한 기능 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 통신과 로그 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 시작·중지·리셋 처리 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 위 기능과 로컬 최신 숫자값 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

[.NET / Native C API](API.koKR.md) · [데모](DEMOS.koKR.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2)

## 브로커

발행자와 구독자를 연결하고 토픽별 값을 전달합니다. [토폴로지](BROKER.koKR.md#topology)에서 화살표를 누르면 해당 경로의 토픽이 보입니다. 모션 명령이 늦어지면 [응답 시간과 재접속 이력](BROKER.koKR.md#sessions)을 같은 화면에서 비교해 보세요. [브로커](BROKER.koKR.md)

<a href="https://github.com/user-attachments/assets/db299cc9-0349-4d33-b27c-c2ce4fd474ce"><img src="https://github.com/user-attachments/assets/db299cc9-0349-4d33-b27c-c2ce4fd474ce" width="690" alt="차트와 토픽 진단"></a>

## 런처

프로젝트별 모듈을 목록 순서로 시작하고 역순으로 중지합니다. 타임라인에서 숫자를 눌러 연속 이벤트를 하나씩 보고 같은 시각대의 로그를 확인하세요. [런처](LAUNCHER.koKR.md) · [MCP](MCP.koKR.md)

<a href="https://github.com/user-attachments/assets/bb33c6ff-fd69-47ca-9918-15b63186c46c"><img src="https://github.com/user-attachments/assets/bb33c6ff-fd69-47ca-9918-15b63186c46c" width="690" alt="제어 루프 상태"></a>

<a id="빠른-시작"></a>

## 데모 솔루션으로 빠르게 시작하기

1. Windows x64에 .NET 10 Desktop Runtime과 ASP.NET Core 10 Runtime을 설치하세요. [GitHub Releases](https://github.com/labspiral/reallink2/releases)에서 통합 설치 파일을 받아 브로커와 런처를 설치하세요.
2. [데모 저장소](https://github.com/labspiral/reallink2)의 [reallink2.sln](reallink2.sln)을 Visual Studio 2022 17.12 이상에서 열고 .NET 9 SDK로 Debug 빌드하세요.
3. 브로커에서 **브로커 시작**을 누르세요. 기본 주소는 `127.0.0.1:1883`입니다. 격리된 시험망에서 시작하세요.
4. 런처의 **설정 → 일반 → 프로젝트 모음 폴더**에서 데모 저장소의 `bin\Debug\projects`를 지정하세요.
5. **default → 모듈 탐색(Detect modules)**에서 `CSharpConsoleApp`을 선택해 저장한 뒤 **장비 시작**을 누르세요.
6. 브로커에서 `equipment/console/sequence/cycleHz`를 검색하세요. 값이 갱신되면 콘솔 데모가 데이터를 보내고 있습니다.

```text
bin/Debug/projects/
├─ default/
│  ├─ modules.json
│  └─ modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
└─ wafer_inspection/
   └─ modules/   (motion, vision, hmi)
```

## 고급 데모

각 솔루션을 빌드한 뒤 런처에서 `example_`을 뺀 이름의 프로젝트를 선택하세요. 같은 축의 C#과 C++ 실행 파일 중 하나만 등록합니다. [DEMOS](DEMOS.koKR.md#equipment-examples)

| 화면 | 장비 예제 |
| --- | --- |
| <a href="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea"><img src="https://github.com/user-attachments/assets/90e3e08e-985b-4f68-bd7f-65ca943047ea" width="228" alt="웨이퍼 맵에서 다이별 결함과 빈 코드별 개수를 확인합니다."></a> | [`example_wafer_inspection`](demos/example_wafer_inspection/example_wafer_inspection.sln)<br>웨이퍼 맵에서 다이별 결함과 빈 코드별 개수를 확인합니다. |
| <a href="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b"><img src="https://github.com/user-attachments/assets/efbcd1e9-2978-4134-a208-55cf85d72d1b" width="228" alt="로봇이 웨이퍼를 꺼내 정렬하고 다른 포트에 놓습니다."></a> | [`example_efem`](demos/example_efem/example_efem.sln)<br>로봇이 웨이퍼를 꺼내 정렬하고 다른 포트에 놓습니다. |
| <a href="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6"><img src="https://github.com/user-attachments/assets/3ab83f30-b5de-48fd-9015-ed8e1062f0d6" width="228" alt="레시피를 선택해 위치 보정, 마킹, 판정 순서를 살펴봅니다."></a> | [`example_laser_marking`](demos/example_laser_marking/example_laser_marking.sln)<br>레시피를 선택해 위치 보정, 마킹, 판정 순서를 살펴봅니다. |
| <a href="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa"><img src="https://github.com/user-attachments/assets/4605d208-cc67-460a-a116-8743b8ba8efa" width="228" alt="벨트 위 제품을 검사해 합격품과 불량품으로 나눕니다."></a> | [`example_conveyor`](demos/example_conveyor/example_conveyor.sln)<br>벨트 위 제품을 검사해 합격품과 불량품으로 나눕니다. |
| <a href="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919"><img src="https://github.com/user-attachments/assets/22af9095-0482-42b0-b6f9-ab40f862d919" width="228" alt="호스트의 원격 시작과 GEM 통신·제어·공정 상태를 확인합니다."></a> | [`example_gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln)<br>호스트의 원격 시작과 GEM 통신·제어·공정 상태를 확인합니다. |
| <a href="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e"><img src="https://github.com/user-attachments/assets/5c0a09b3-984b-4ba5-8ab3-f506c1c61f2e" width="228" alt="첫 번째 웨이퍼는 FOUP01에 복귀하고 두 번째는 검사 중이며 세 번째는 대기 중인 GEM300 화면"></a> | [`example_gem300_equipment`](demos/example_gem300_equipment/example_gem300_equipment.sln)<br>웨이퍼 세 장이 캐리어 FOUP01에서 검사실로 이동한 뒤 원래 슬롯으로 돌아오는 과정을 확인합니다. [GEM300](GATEWAY_GEM300.koKR.md) |
| <a href="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f"><img src="https://github.com/user-attachments/assets/2ded919a-d5a4-4a10-889f-1926476ba66f" width="228" alt="좌우 카메라 영상을 비교하며 패널 결함을 찾습니다."></a> | [`example_display_inspection`](demos/example_display_inspection/example_display_inspection.sln)<br>좌우 카메라 영상을 비교하며 패널 결함을 찾습니다. |
| <a href="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6"><img src="https://github.com/user-attachments/assets/2f6957f6-7565-46e4-b036-67d4a4bcf8b6" width="228" alt="Modbus TCP 레지스터와 장비의 압력 변화를 비교합니다."></a> | [`example_plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln)<br>Modbus TCP 레지스터와 장비의 압력 변화를 비교합니다. |

## MQTT 통신 흐름

먼저 결과 토픽을 구독합니다. 한 번의 명령에 여러 상태가 오면 `PublishAsync`와 `TryRead`를 사용하세요. 짧은 질문에 답 하나만 필요하면 `RequestAsync`와 `ReplyAsync`를 사용합니다.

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

## 지원되는 런타임

| 클라이언트 | 실행 환경 |
| --- | --- |
| .NET Framework 4.8.1 이상 | Windows, WinForms·WPF 지원 |
| .NET 8·9·10 | Windows·Linux, WinForms·WPF는 Windows 전용 |
| MSVC C++ / MFC | Windows x86·x64, 대상에 맞는 DLL과 임포트 라이브러리 |
| C++Builder XE4+ | Windows Win32·Win64, 대상에 맞는 DLL |
| [순수 C](demos/default/CApp/main.c)·[Python](demos/default/PythonApp/main.py)·[Delphi](demos/default/DelphiApp/DelphiApp.dpr) | Windows x86·x64, 대상에 맞는 네이티브 DLL의 [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) 사용 |
| [VB.NET](demos/default/VbApp/Form1.vb) | WinForms · `IMqtt` · .NET Framework 4.8.1 / .NET 8, 9, 10 |
| 웹 | 브라우저 → HTTP → ASP.NET Core 게이트웨이 → MQTT 브로커 |

[데모의 .NET 버전 선택](DEMOS.koKR.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## 플랫폼별 예제

- [C# · 콘솔 (.NET 8+)](DEMOS.koKR.md#platform-console) · [VB.NET · WinForms](DEMOS.koKR.md#platform-vb) · [WinForms · C#](DEMOS.koKR.md#platform-winforms)
- [WPF · C#](DEMOS.koKR.md#platform-wpf) · [Windows 서비스 · .NET Worker](DEMOS.koKR.md#platform-service) · [MSVC C++ · 콘솔](DEMOS.koKR.md#platform-cpp)
- [MFC · C++](DEMOS.koKR.md#platform-mfc) · [C++Builder · VCL](DEMOS.koKR.md#platform-builder) · [C17 · Windows](DEMOS.koKR.md#platform-c)
- [Python 3 · ctypes](DEMOS.koKR.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.koKR.md#platform-delphi) · [웹 · ASP.NET Core + JavaScript](DEMOS.koKR.md#platform-web)

## 게이트웨이 사용법

런처의 **게이트웨이**에서 SECS/GEM · [GEM300](GATEWAY_GEM300.koKR.md), OPC UA, Modbus TCP 같은 통신 방식을 고르고 장치 주소와 토픽을 연결하세요. [GATEWAY](GATEWAY.koKR.md) · [NuGet](https://www.nuget.org/packages/SpiralLab.RealLink2.Gateway)

## 라이선스

`SpiralLab.RealLink2`와 `SpiralLab.RealLink2.Gateway`는 상업적으로도 무료로 사용할 수 있습니다. 완성된 앱에 원본 DLL을 포함해 무료로 재배포할 수 있습니다. SDK 단독 재판매와 변경은 금지됩니다. (NuGet · `SDK-LICENSE.txt`)

- 브로커 프로그램을 상업적으로 사용하려면 라이선스를 구매해야 합니다.
- 유효한 SpiralLab.Sirius3 라이선스 키를 보유하고 있다면 추가 구매 없이 브로커를 무료로 사용할 수 있습니다.
- 이메일 · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> 라이선스 키가 없으면 30분간 사용할 수 있는 평가 모드로 실행됩니다.

[브로커 라이선스 계약 전문](LICENSE.koKR.md)

[변경 이력](HISTORY.koKR.md) · [외부 구성 요소 라이선스](THIRDPARTY-LICENSE.koKR.md)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). 모든 권리 보유.
