# RealLink2 데모

[English](DEMOS.md) · [简体中文](DEMOS.zhCN.md) · [日本語](DEMOS.jaJP.md) · [Deutsch](DEMOS.deDE.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.koKR.md) · [브로커](BROKER.koKR.md) · [런처](LAUNCHER.koKR.md) · [.NET / Native C API](API.koKR.md)

모듈은 한 가지 일을 맡은 프로그램입니다. 브로커는 메시지를 전달합니다. 런처는 프로그램을 켜고 끕니다.

## 처음이라면 여기부터

Visual Studio에서 시작 프로젝트를 선택하세요. C와 C++은 `SpiralLab.RealLink2.CApi/lib/x64` 또는 `SpiralLab.RealLink2.CApi/lib/Win32`의 DLL과 가져오기 라이브러리를 사용합니다. MFCApp은 v143용 MFC가 필요합니다.

[GitHub Releases](https://github.com/labspiral/reallink2/releases)에서 RealLink2 브로커와 런처가 함께 들어 있는 Windows x64용 통합 설치 파일을 내려받으세요.

기본으로 브로커와 런처가 모두 선택됩니다.

하나만 설치하려면 다른 항목의 선택을 해제하세요. .NET 10 Desktop Runtime과 ASP.NET Core 10 Runtime (x64)을 먼저 설치하세요.

브로커는 익명 평문 TCP 연결을 허용하므로 격리된 시험망에서 사용하세요.

데모를 빌드하고 런처의 설정에서 프로젝트 모음 경로를 `bin/<Debug|Release>/projects`로 지정하세요. `default` 프로젝트를 선택하고 **모듈 탐색**을 누릅니다.

필요한 모듈을 선택하고 **저장**을 눌러 등록하세요. 실행 파일 위치는 목록에서 모듈을 선택한 뒤 **모듈 폴더 열기**로 확인할 수 있습니다.

실행 중인 모듈도 아직 연결되지 않았을 수 있습니다. 연결 상태는 MQTT 열에서 확인하세요.

<details>
<summary>실행 파일은 어디에 있나요?</summary>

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

[CApp](demos/default/CApp/main.c) 또는 [CppApp](demos/default/CppApp/CppApp.cpp)부터 살펴보세요. 시작·중지·리셋 함수는 런처 가이드에서 비교할 수 있습니다. [모듈 수명 주기](LAUNCHER.koKR.md#native-modules)

런처는 등록한 모듈을 한 목록에서 관리합니다. 첫 열의 순번을 끌어 실행 순서를 정하세요.

첫 열의 순번을 끌어 모듈의 실행 순서를 정하세요. 런처는 한 목록에서 활성화한 모듈을 위에서 아래로 시작하고 역순으로 중지합니다. 여러 항목을 선택해도 같은 순서를 따릅니다. 리셋과 디버깅에는 `ModuleHost` 연동이 필요합니다.

[Delphi](demos/default/DelphiApp/build.ps1) · `./demos/default/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="equipment-examples"></a>

## 가상 장비를 골라 운전하기

`hmi/Program.cs`에서 구독 목록을 확인하고 `hmi/OperatorWindow.xaml.cs`에서 `control/cmd` 발행을 따라가세요. `Controller.cs`는 명령을 확인해 장치에 작업을 보내고 `Device.cs`는 같은 ID로 결과를 돌려줍니다. HMI는 `state`를 읽어 표시합니다.

실제 장치 없이 실행합니다. HMI는 요청을 보내고 제어기는 장치의 응답을 확인해 다음 단계를 결정합니다. 먼저 EFEM에서 **5 wafers**를 골라 보세요.

장비별 예제는 각 폴더에 필요한 소스 코드를 모두 담고 있습니다. EFEM만 따로 복사할 때는 같은 루트 아래에 `demos/example_efem/`과 `SpiralLab.RealLink2.CApi/`를 두세요. C++ 프로젝트는 두 번째 폴더의 헤더와 라이브러리를 사용합니다.

1. Visual Studio에서 아래 솔루션 하나를 열고 **Debug / x64**로 빌드하세요. .NET 9와 MSVC v143 C++ 도구가 필요합니다. 기본 데모와 별개로 장비별 프로젝트가 생깁니다.
2. 브로커를 시작하세요. 런처의 프로젝트 모음 폴더로 `bin/Debug/projects`를 선택하세요. 표의 프로젝트에서 **모듈 탐색**을 누르고 각 폴더에서 실행 파일을 하나씩 등록하세요.
3. 모션은 **C# 또는 C++ 하나만** 선택하세요. 예를 들어 `efem/modules/efem_motion/`에 있는 `net9.0/motion.exe`와 `x64/motion.exe`는 같은 ID와 토픽을 씁니다. 나머지는 .NET 9를 선택하세요. 장치, 제어기, HMI 순서로 등록하고 **장비 시작**을 누르세요.
4. HMI에서 **Connect → Home**을 누르세요. 원점 복귀 후 **Referenced**가 표시되면 레시피를 선택하고 **Start**를 누르세요. **Stop**은 일시정지, **Resume**은 재개입니다. **Warning**은 경고를 표시하고 **Fault**는 공정을 멈춥니다. 오류 또는 배치 완료 후 **Reset → Home**으로 다시 준비하세요.

| 프로젝트와 솔루션 | 모션 | 확인할 동작 |
| --- | --- | --- |
| [`efem`](demos/example_efem/example_efem.sln) | [C# `motion`](demos/example_efem/motion/Program.cs) · [C++](demos/example_efem/motion_cpp/motion.cpp) | 두 로드포트 사이에서 웨이퍼를 꺼내 노치를 정렬하고 빈 슬롯에 넣습니다. |
| [`laser_marking`](demos/example_laser_marking/example_laser_marking.sln) | [C# `motion`](demos/example_laser_marking/motion/Program.cs) · [C++](demos/example_laser_marking/motion_cpp/motion.cpp) | 가상 시리얼을 정렬하고 마킹한 뒤 판독합니다. 4번은 대비가 낮습니다. |
| [`conveyor`](demos/example_conveyor/example_conveyor.sln) | [C# `belt`](demos/example_conveyor/belt/Program.cs) · [C++](demos/example_conveyor/belt_cpp/belt.cpp) | 투입부터 배출까지 다섯 공정을 거칩니다. 폭이 큰 제품 3개를 분리합니다. |
| [`gem_equipment`](demos/example_gem_equipment/example_gem_equipment.sln) | [C# `motion`](demos/example_gem_equipment/motion/Program.cs) · [C++](demos/example_gem_equipment/motion_cpp/motion.cpp) | 모의 호스트가 로컬 게이트웨이와 HSMS로 통신합니다. SVID 101과 CEID 1001을 확인하세요. |
| [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln) | [C#](demos/example_gem300_equipment/motion/Program.cs) · [C++](demos/example_gem300_equipment/motion_cpp/motion.cpp) | 웨이퍼 세 장이 검사실에 들어가 원래 슬롯으로 돌아오는 과정을 확인합니다. [GEM300](GATEWAY_GEM300.koKR.md) |
| [`display_inspection`](demos/example_display_inspection/example_display_inspection.sln) | [C# `stage`](demos/example_display_inspection/stage/Program.cs) · [C++](demos/example_display_inspection/stage_cpp/stage.cpp) | 좌우 카메라가 보낸 영상에서 3번 패널의 암선과 6번의 밝은 점을 확인하세요. |
| [`plc_equipment`](demos/example_plc_equipment/example_plc_equipment.sln) | [C# `motion`](demos/example_plc_equipment/motion/Program.cs) · [C++](demos/example_plc_equipment/motion_cpp/motion.cpp) | Modbus TCP 게이트웨이가 가상 PLC의 HR0~HR2를 읽습니다. 4번은 압력 미달입니다. |

<a id="gem-start"></a>

GEM 예제에서는 **Home → Remote → Host start**를 누르세요. HMI에 **Online Remote**가 표시되어야 합니다. 게이트웨이가 `S2F41 START`에 `S2F42 / HCACK 0`으로 응답하면 모의 호스트가 `equipment/gem_equipment/01/gem/remote/start`에 `{"Id":"d01","Name":"START","HCACK":0}`을 발행합니다. Retain은 꺼져 있습니다. 장비 제어기는 대기 중인 요청 ID와 운전 조건을 확인한 뒤 움직입니다. 호스트가 재접속하면 **Online Local**로 돌아갑니다.

GEM 화면에서 통신 수립, 제어 권한, 공정 진행을 따로 확인하세요. 이 예제의 호스트는 `S1F3 → S1F4`로 SVID 105, 106, 107을 읽습니다. 운전 중에는 `Communicating / Online Remote / Executing`이 표시됩니다.

통신은 프로젝트의 `topics.csv`에서 확인하세요. EFEM은 `equipment/efem/01/#`를 구독합니다. 매번 새 Id를 쓰고 Retain은 끄세요. 축은 350 ms 동안 새 지령이 없으면 멈춥니다. 실제 장비의 안전 회로를 대신할 수 없습니다.

모의 GEM과 PLC는 각각 로컬 TCP 15501과 15502를 씁니다. 일반 빌드는 하위 폴더까지 복사하세요. Windows x64에서 실행 파일 하나와 편집 가능한 JSON·CSV만 배포하려면 아래처럼 게시하세요. .NET 9 런타임이 필요합니다.

```powershell
dotnet publish demos/example_gem_equipment/secsgem/secsgem.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/secsgem
dotnet publish demos/example_plc_equipment/modbus/modbus.csproj -c Release -f net9.0 -r win-x64 --self-contained false -p:PublishSingleFile=true -p:DebugType=None -o bin/deploy/modbus
```

<a id="wafer-inspection"></a>

## 웨이퍼 한 장 검사하기

카메라와 모터가 없어도 가상의 300 mm 웨이퍼를 검사할 수 있습니다. **모션**이 이동과 최종 합불을 결정합니다. **비전**은 촬영한 다이를 분류합니다. **HMI**는 조작 요청을 보내고 모션이 확인한 결과를 보여 줍니다.

1. [example_wafer_inspection.sln](demos/example_wafer_inspection/example_wafer_inspection.sln)을 빌드하고 브로커를 시작하세요. 기본 데모와 다른 `wafer_inspection` 프로젝트가 생깁니다.
2. 런처의 프로젝트 모음 경로에 `bin/Debug/projects`를 지정하세요. `wafer_inspection`에서 **모듈 탐색**을 누르고 폴더마다 실행 파일 하나씩 선택하세요. 아래는 .NET 9 예시입니다.
3. `vision` → `motion` → `hmi` 순서로 등록하고 **장비 시작**을 누르세요. HMI에서 **Connect**를 누른 뒤 **CAM 01 / Online**이 보이면 **Start**를 누르세요.

**Debug / x64**로 빌드하세요. 런처에서 `motion`은 [C#](demos/example_wafer_inspection/motion/Program.cs)과 [C++](demos/example_wafer_inspection/motion_cpp/motion.cpp) 중 하나만 등록하세요. 두 모듈은 같은 ID와 명령을 사용하고 같은 검사 맵과 빈별 개수를 보냅니다. `vision`과 `hmi`는 그대로 씁니다.

```text
bin/Debug/projects/wafer_inspection/
  topics.csv
  modules/vision/net9.0/
  modules/motion/net9.0/
  modules/motion/x64/
  modules/hmi/net9.0-windows/
```

**Stop**은 검사한 위치를 기억합니다. **Resume**은 남은 다이부터 검사합니다. 정지 후 **Reset**을 누르면 원점으로 돌아가고 맵과 집계가 초기화됩니다. 수동 조작은 **Chuck vacuum**을 켜고 **Clamp**를 켜세요. 해제는 반대 순서입니다.

**Low light**를 켜면 황색등과 W201이 표시되고 검사는 계속됩니다. 검사 중 **Simulate camera fault**를 누르면 촬영 응답이 한 번 누락됩니다. 1.5초 후 적색등과 E201을 확인하고 **Reset**으로 복구하세요.

다이 한 칸의 숫자가 Bin입니다. 예제의 221개 다이를 모두 검사하면 1 정상 199개, 2 스크래치 10개, 3 이물 7개, 4 깨짐 5개입니다. 다이 위에 마우스를 올려 행과 열을 확인하세요.

브로커에서 `equipment/wafer_inspection/01/#`를 구독하세요. `control/cmd`에 `{"Id":"run01","Name":"Start"}`를 보내면 `control/ack`에서 수락 여부를 알 수 있습니다. 매번 새 ID를 쓰고 Retain은 끄세요. 모션은 `vision/trigger`와 `vision/result`의 촬영 ID를 대조해 `state`를 갱신하고 마지막에 `inspection/result`로 맵과 `BinCounts`를 알립니다.

카메라 응답이 끊기면 브로커에서 `vision/trigger`의 촬영 ID와 같은 `vision/result`가 있는지 확인하세요. 이어서 런처에서 `motion`과 `vision` 로그를 함께 보면 요청과 오류 시각을 대조할 수 있습니다. [조건 캡처와 오프라인 재생](BROKER.koKR.md#trace) · [여러 모듈의 로그 강조](LAUNCHER.koKR.md#log-filter)

런처의 토픽 스키마는 최초 빌드 때 [topics.csv](demos/example_wafer_inspection/topics.csv)로 준비합니다. 통신 규약은 [Inspection.cs](demos/example_wafer_inspection/Inspection.cs), 제어 조건은 [Machine.cs](demos/example_wafer_inspection/motion/Machine.cs), 모의 카메라는 [InspectAsync](demos/example_wafer_inspection/vision/Program.cs)에서 바꾸세요.

<a id="motion-demo"></a>

## X축 모의 이동 따라 하기

데스크톱 데모에서 Connect → Subscribe → Request를 누르면 serviceApp/request로 CSharpServiceApp의 상태를 조회합니다. 이동할 때는 Publish를 누르고 motion/x/result에서 같은 명령 ID를 확인하세요. MFCApp.cpp에서 C API를 직접 호출합니다.

1. 브로커를 시작하고 **CSharpServiceApp**을 실행하세요. 실제 장치 없이 매번 0에서 시작하는 X축 이동을 보여 줍니다.

   ```powershell
   dotnet run -f net9.0-windows --project demos/default/CSharpServiceApp
   ```

2. **WinFormsApp**, **VbApp**, **WpfApp**, **MFCApp**, **CppBuilderApp** 중 하나를 여세요. **Connect**를 누른 뒤 **Subscribe**로 상태·위치·결과를 먼저 구독하세요.
3. 목표 위치를 100으로 두고 **Publish**를 한 번 누르세요. 명령마다 새 ID를 쓰고 Retain은 끕니다. 아래에서는 ID를 `m01`로 표시했습니다.

```json
{"id":"m01","command":"Move","position":100}
```

브로커의 [트랜잭션](BROKER.koKR.md#sessions)에서 실제 명령 ID를 찾으세요. 위치가 100에 도달한 뒤 같은 ID의 `motion/x/result`에 `Completed`가 도착하면 이동이 끝난 것입니다. 시간 초과라면 클라이언트의 재접속 시각과 런처 로그를 먼저 대조하세요.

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

**Auto read**를 켜면 100ms마다 최신값을 확인합니다. 한 번만 보려면 **Read**를 누르세요. 보낸 ID와 같은 결과에 `Completed`가 표시되면 성공입니다. `Ready`만으로는 어떤 명령이 끝났는지 알 수 없습니다.

```json
{"id":"m01","status":"Completed","position":100.0}
```

화면은 마지막으로 수신한 값을 읽으므로 중간 위치를 건너뛸 수 있습니다. 각 메시지는 브로커의 통신 이력에서 확인하세요. 이동 중 다른 명령을 보내면 `Busy`, 목표 위치가 0~1000을 벗어나면 `Rejected`가 돌아옵니다. 연결이 끊겼다면 다음 명령을 보내기 전에 축 상태를 확인하세요.

**CSharpWebApp**에서도 `http://127.0.0.1:5080`을 열어 같은 순서로 실습할 수 있습니다. **Send request**는 `serviceApp/request`로 서비스 상태를 묻고 최대 3초간 답을 기다립니다. 이동 중에도 조회할 수 있습니다. 이동 완료는 `motion/x/result`에서 확인하세요.

[API · 네 가지 토픽의 역할](API.koKR.md#motion-topics) · [CSharpServiceApp](#platform-service) · [CSharpWebApp](#platform-web)

<a id="demo-framework"></a>

## 데모의 .NET 버전 선택

클라이언트와 게이트웨이 패키지는 네 환경을 모두 지원합니다. 데모의 기본값은 .NET 9입니다. 다른 버전을 사용하려면 `reallink2.sln`이 있는 폴더에서 PowerShell을 여세요.

Visual Studio에서는 시작 버튼 옆에서 실행할 버전을 고르세요. 명령줄에서는 `-f`로 대상을 지정합니다. WinForms, WPF, Windows 서비스를 .NET 9로 실행할 때는 `-f net9.0-windows`를 사용하세요. SDK 10 이상에서는 .NET 10도 선택할 수 있습니다.

| 대상 | `-f` | 데모 |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | 전체 14개 |
| .NET Framework 4.8.1 | `net481` | CSharpWebApp 제외 13개 |

### 콘솔 데모 빌드

Windows에 .NET Framework 4.8.1 대상 지정 팩을 설치하세요. `CSharpWebApp`은 ASP.NET Core를 사용하므로 .NET 8, 9, 10에서 실행합니다.

```powershell
dotnet build demos/default/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

`127.0.0.1:1883`에서 브로커를 시작하고 `CSharpConsoleApp`을 실행하세요. 연결된 테스트 클라이언트에서 `equipment/console/sequence/input에` 숫자 `12.5`를 보내면 `equipment/console/sequence/output에` `25`가 표시됩니다.

### PLC 없이 게이트웨이 설정 확인

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.`가 표시되면 설정 파일과 매핑 파일을 정상적으로 읽은 것입니다. 이 검사는 장치에 접속하지 않습니다.

런처의 프로젝트 모음 경로를 `bin/Release/projects`로 지정하세요. 모듈 탐색에서 각 모듈의 실행 버전을 하나씩 고르세요. 아래 예시는 .NET 9 기준입니다.

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## 브로커 시작

**설정 → 일반 → 언어**에서 표시 언어를 선택하고 저장하면 모든 프로젝트에 바로 적용됩니다.

별도 앱 없이 확인하려면 [테스트 클라이언트](BROKER.koKR.md#테스트-클라이언트) 탭 두 개를 열어 첫 탭에서 `test/#`를 구독하고 두 번째 탭에서 `test/value`로 발행하세요.

창을 닫으면 트레이로 이동합니다.

서버를 종료하려면 트레이에서 **종료 → 서버 종료**를 선택하세요.

서버를 실행하고 **프로젝트** 목록에서 사용할 프로젝트를 고른 뒤 **브로커 시작**을 누릅니다. 데모에서 접속 주소를 따로 변경하지 않으면 `127.0.0.1:1883`을 사용합니다.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

데모 데이터를 따로 관리하려면 브로커가 정지된 상태에서 **새로 만들기…**를 눌러 빈 `demo` 프로젝트를 만듭니다.

기존 토픽과 보존값을 재사용하려면 **기존 프로젝트 복사**를 선택합니다.

다음 실행부터는 PowerShell에서 프로젝트 선택과 브로커 시작을 함께 할 수 있습니다.

`--project`에는 프로젝트 폴더 이름을 지정합니다. [프로젝트 설정](BROKER.koKR.md#프로젝트-db)

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**토픽** 탭에서 행을 선택하면 최신 원본과 정렬된 JSON을 볼 수 있습니다. 개별 발행 기록은 **이력**에서 확인합니다. 두 목록 모두 열 정렬과 너비 조절을 지원합니다.

<a id="native-json"></a>

## C와 C++로 JSON 주고받기

[CApp](demos/default/CApp/main.c) · [CppApp](demos/default/CppApp/CppApp.cpp) · [.NET / Native C API](API.koKR.md)

1. `CApp`과 `CppApp`을 같은 구성으로 빌드합니다. `127.0.0.1:1883`에서 브로커를 시작합니다. 테스트 클라이언트로 `cApp/ready`와 `cppApp/ready`를 먼저 구독합니다.
2. CppApp을 먼저 실행한 뒤 CApp을 실행하세요. 인자는 필요 없습니다. 런처에서는 CppApp을 CApp 위에 놓으세요.

CApp은 루프 진입 전에 cppApp/check로 {"id":7}을 보내고 최대 500ms 기다립니다. CppApp은 {"ready":true}로 답합니다. 응답이 없어도 루프를 시작합니다.

**RealLink2 브로커**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
```

시작 알림에는 rl2_mqtt_json_encode와 rl2_mqtt_json_decode를 씁니다. 들여쓰기가 필요하면 rl2_mqtt_json_dump로 복사본을 만드세요.

Sampled에서 `cApp/ready`처럼 JSON을 보낼 토픽은 `directPublishTopics` 또는 `direct_publish_topics`에 등록하고 루프 밖에서 발행하세요. `writeTopics`와 `write_topics`에는 숫자만 씁니다.

## CSharpConsoleApp과 CppApp 연결

두 앱을 같은 브로커에 연결하면 .NET과 C++의 발행·수신, 최신값 읽기와 요청·회신을 한 번에 확인할 수 있습니다.

저장소 루트에서 Developer PowerShell을 열고 CppApp을 실행합니다.

```powershell
msbuild demos/default/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

CppApp을 먼저 실행한 뒤 CSharpConsoleApp을 시작하세요. 시작할 때 C#이 `b/test`를 발행합니다. `cppApp/request`에는 C++이 요청 내용을 그대로 회신하고 `consoleApp/request`에는 C#이 응답합니다.

## 클라이언트 데모

| 데모 | 확인 방법 |
| --- | --- |
| [CSharpServiceApp](#platform-service) | 시작할 때 `motion/x/cmd`와 `serviceApp/request`를 구독합니다. 이동 중에는 진행 상황을 발행하고 별도의 짧은 조회에만 `ReplyAsync`로 답합니다. |
| [WinFormsApp](#platform-winforms) · [WpfApp](#platform-wpf) · [VbApp](#platform-vb) | [Connect → Subscribe → Publish → Read](#motion-demo) · 수신한 값은 `TryRead`로 로컬에서 읽습니다. 화면 타이머는 표시를 갱신하는 간격만 정합니다. |
| [MFCApp](#platform-mfc) | 수신 콜백에서 상태와 결과의 최신 문자열을 보관합니다. 숫자 위치는 SDK에서 읽습니다. 발행 함수의 마지막 0은 Retain을 끕니다. |
| [CppBuilderApp](#platform-builder) | C++Builder XE4 이상에서 Win32 또는 Win64로 빌드하세요. 프로젝트가 해당 DLL을 복사합니다. |
| [CSharpWebApp](#platform-web) | [Publish](#motion-demo) → Read · [Send request](API.koKR.md#request-example) |

<a id="speed-demo"></a>

## Python과 Delphi로 컨베이어 속도 읽기

브로커에서 equipment/demo/+/speed를 구독하세요. 각 앱은 12.5 mm/s를 보존 없이 발행하고 rl2_mqtt_try_read로 수신한 값을 읽습니다. 포트는 런처에서 바꿀 수 있습니다.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| 데모 | 실행 방법 |
| --- | --- |
| [PythonApp](demos/default/PythonApp/main.py) | Windows에서 Python 3으로 실행합니다. 표준 라이브러리 `ctypes`가 Python 프로세스에 맞는 Release DLL을 불러옵니다. |
| [DelphiApp](demos/default/DelphiApp/DelphiApp.dpr) | RAD Studio에서 DPR을 열고 Win32 또는 Win64로 빌드한 뒤 해당 Release DLL을 EXE 옆에 둡니다. C 함수 선언은 [RealLink2.pas](demos/default/DelphiApp/RealLink2.pas)에 있습니다. |

저장소 루트에서 Visual Studio 개발자 PowerShell로 실행합니다. 32비트 프로세스는 `/p:Platform=Win32`로 빌드한 `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`을 사용합니다. x64 DLL은 `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`입니다.

```powershell
python demos/default/PythonApp/main.py
```

## C, C++, C#으로 Sampled 실습하기

입력에 12.5를 보내고 출력이 25인지 확인하세요. 루프는 로컬 값을 읽고 백그라운드 작업자가 최신 결과를 발행합니다.

| Sampled 예제 | 숫자 읽기 | 숫자 발행 |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

CApp, CppApp 또는 CSharpConsoleApp을 시작하세요.

`equipment/+/sequence/output`을 구독하고 해당 입력에 보존을 끈 채 `12.5`를 한 번 발행하세요.

입력이 250ms 이내일 때만 `25`가 반복 출력됩니다.

매 반복마다 로컬 샘플을 처리한 뒤 `Sleep(1)` 또는 `Thread.Sleep(1)`로 대기합니다. 10ms는 MQTT 작업자가 출력을 확인하는 간격입니다. 그 사이에 쓴 중간값은 생략될 수 있습니다.

웨이퍼 검사기가 X·Y 방향 반지름을 mm로 측정합니다. input에 75를 보내면 output에 지름 150이 표시됩니다. 다른 축은 input2와 output2를 씁니다. count에 검사 완료 수량 37을 보내면 remaining에 100장 중 남은 63장이 표시됩니다.

| 앱 | 입력 토픽 | 출력 토픽 |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

마지막 경로를 `input2`로 바꿔 `4.5`를 발행하면 `output2`에서 `9`를 확인할 수 있습니다. `equipment/+/sequence/+`를 구독하면 두 쌍 모두 보입니다.

아래 이름 앞에 각 앱의 공통 경로를 붙이세요.

`run_cycle`(C/C++)과 `RunCycleAsync`(C#)에서 숫자 입력 세 개를 읽습니다.

`count`는 0부터 100 사이의 정수만 받습니다.

JSON 불리언과 UTF-8 문자열은 일반 MQTT 콜백에서 처리합니다.

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

`equipment/+/sequence/cycleHz`를 구독하면 각 모듈이 실제 실행 횟수를 경과 초로 나눈 값을 약 1초마다 보냅니다. 입력이 없어도 실행 횟수를 세며 리셋 대기 시간은 제외합니다. 주파수는 처리 시간과 스케줄링에 따라 달라집니다.

CApp, CppApp, CSharpConsoleApp의 실행 속도를 비교해 보세요. 각 앱이 한 번씩 발행한 뒤 브로커에서 `equipment/+/sequence/cycleHz`를 검색하고 **+ 결과**를 누르면 [와치](BROKER.koKR.md#watch-list)에 앱별로 한 행씩 표시됩니다. 숫자는 각 앱이 1초에 루프를 실행한 횟수입니다. MQTT 메시지 수와는 다릅니다.

## Retain 사용 기준

주기적으로 보내는 측정값에는 `RETAIN=0`을 사용하세요. 현재 운전 모드처럼 새 구독자가 즉시 알아야 하는 상태에는 `RETAIN=1`을 사용하세요.

<a id="module-template"></a>

## .NET 모듈 만들기

.NET 9 SDK를 설치하고 Visual Studio 2022 17.12 이상에서 `reallink2.sln`을 엽니다. `reallink2.sln`의 .NET 예제는 NuGet.org에서 `SpiralLab.RealLink2`를 복원합니다. 게이트웨이는 [gateway](https://github.com/labspiral/reallink2/tree/main/gateway) 폴더에서 원하는 `.csproj`를 따로 여세요. `SpiralLab.RealLink2.Gateway`가 클라이언트 패키지도 함께 설치합니다. 각 `.csproj` 또는 `.vbproj`에서 출력 경로와 패키지 버전을 설정합니다. `Version="1.*"`은 RealLink2 1.x 중 최신 정식 버전을 선택합니다.

데모 저장소 루트에서 다음 명령을 실행하면 NuGet 템플릿으로 나만의 `SensorApp` 프로젝트가 만들어집니다.

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

`bin/publish/vision/SensorApp.exe`를 `vision`으로 등록하고 시작하세요. `inspection/vision/result`를 구독한 뒤 `inspection/vision/input`에 숫자 `42.25`를 보내세요. 5초 안에 받은 JSON에서 `fresh`가 `true`인지 확인하세요.

[EXE와 .NET DLL 모듈](LAUNCHER.koKR.md#module-library) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[로그](LAUNCHER.koKR.md#module-logs) — `Microsoft.Extensions.Logging`을 가져와 `client.Logger.LogInformation("Ready {Topic}", topic)`으로 기록하세요.

독립 실행 시 `RealLinkFactory.Create(config, logger)`에 직접 구성한 `ILogger`를 전달하세요.

네이티브에서는 `rl2_log`를 사용합니다.

로깅은 제어 루프 밖에서 처리하세요.

발행 도중 브로커가 중지되면 `IOException`을 처리하세요.

전달 여부가 불확실하므로 재연결 시 구독만 복원하고 명령은 재전송하지 않습니다.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

템플릿으로 만든 모듈은 첫 결과 발행과 리셋을 기록합니다. 사용자 게이트웨이를 독립 실행할 때는 `GatewayHost.RunModuleAsync`에 `logger: logger`를 전달하면 같은 진단을 받을 수 있습니다.

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.koKR.md#gateway-settings) — TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC·Modbus TCP·OPC UA 데이터를 MQTT 토픽에 매핑하고 SECS/GEM 수동 모드 서버로 동작합니다. [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

**게이트웨이 → 게이트웨이 추가**에서 종류와 고유 모듈 ID를 지정하고 **기본 제공** 또는 **사용자 EXE**를 선택하세요.

사용자 지정 실행 파일은 해당 종류의 게시된 EXE를 선택합니다.

런처가 첫 번째 인자로 인스턴스 폴더를 전달합니다.

두 탭에서 설정과 토픽을 확인한 다음 저장하세요.

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.koKR.md) · [Modbus TCP](GATEWAY_MODBUS.koKR.md) · [OPC UA Client](GATEWAY_OPCUA.koKR.md) · [OPC UA Server](GATEWAY_OPCUASERVER.koKR.md) · [SECS/GEM](GATEWAY_SECSGEM.koKR.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.koKR.md) · [Siemens S7](GATEWAY_S7.koKR.md) · [Omron FINS/TCP](GATEWAY_FINS.koKR.md)

같은 PC에서 시험하려면 런처에서 공유메모리를 선택하고 브로커와 같은 이름을 지정하세요.

기본값은 `reallink2`입니다.

직접 실행할 때는 설정 객체의 `IsUseSharedMemory`를 켭니다.

Windows 세션이 다르면 TCP를 사용하세요.

C++ · `config.is_use_shared_memory = TRUE;`

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다. 먼저 접속 주소를 확인하세요. 연결 없이 설정만 검사하려면 `--check`를 지정합니다.

## 플랫폼별 예제

테스트 브로커(`127.0.0.1:1883`)와 보존값이 없는 토픽을 사용하세요. 같은 예제를 여러 개 실행할 때는 클라이언트 ID를 각각 다르게 지정하세요.

- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- **Windows 네이티브** 예제는 [헤더](SpiralLab.RealLink2.CApi/include)와 프로세스에 맞는 Release DLL을 사용합니다. 64비트는 `SpiralLab.RealLink2.CApi.dll`, 32비트는 `SpiralLab.RealLink2.CApi32.dll`입니다. Python을 제외하고 실행 파일 옆에 DLL을 두세요.

[.NET과 C++ 통신 비교](DEMOS.koKR.md#csharpconsoleapp과-cppapp-연결) · [C·Python·Delphi 비교](#speed-demo)

<a id="platform-console"></a>

<details>
<summary>C# · 콘솔 (.NET 8+)</summary>

`Program.cs`에서 첫 수신값을 최대 5초 기다립니다. [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)은 같은 `IMqtt` 인터페이스로 Sampled 입출력도 처리합니다.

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

수신한 값은 `TryRead`로 로컬에서 읽습니다. 화면 타이머는 표시를 갱신하는 간격만 정합니다.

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

수신한 값은 `TryRead`로 로컬에서 읽습니다. 화면 타이머는 표시를 갱신하는 간격만 정합니다.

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

[Connect → Subscribe → Publish](#platform-winforms) · 수신한 값은 `TryRead`로 로컬에서 읽습니다. 화면 타이머는 표시를 갱신하는 간격만 정합니다.

```csharp
TopicValue value;
if (client.TryRead("motion/x/position", out value))
    txtPosition.Text = value.Text;
```

**Auto read**를 켜면 100ms마다 최신값을 확인합니다. 한 번만 보려면 **Read**를 누르세요. 보낸 ID와 같은 결과에 `Completed`가 표시되면 성공입니다. `Ready`만으로는 어떤 명령이 끝났는지 알 수 없습니다.

</details>

<a id="platform-service"></a>

<details>
<summary>Windows 서비스 · .NET Worker</summary>

[Program.cs](demos/default/CSharpServiceApp/Program.cs) · [ServiceModule.cs](demos/default/CSharpServiceApp/ServiceModule.cs)

시작할 때 `motion/x/cmd`와 `serviceApp/request`를 구독합니다. 이동 중에는 진행 상황을 발행하고 별도의 짧은 조회에만 `ReplyAsync`로 답합니다.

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
<summary>MSVC C++ · 콘솔</summary>

C와 C++은 `reallink2_c.h` 하나로 같은 UTF-8 C API를 사용합니다.

MSVC는 대상에 맞는 가져오기 라이브러리를 연결하고 C++Builder는 `GetProcAddress`로 함수를 불러옵니다.

시작·중지 콜백을 쓰려면 `rl2_module_host_run`을 호출하세요. 직접 연결할 때는 `rl2_mqtt_connect`를 사용합니다. 모든 작업이 끝나면 `rl2_mqtt_destroy`로 핸들을 해제합니다. [CppApp](demos/default/CppApp/CppApp.cpp)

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

수신 콜백에서 상태와 결과의 최신 문자열을 보관합니다. 숫자 위치는 SDK에서 읽습니다. 발행 함수의 마지막 0은 Retain을 끕니다.

```cpp
bool subscribed = rl2_mqtt_subscribe(client_, "motion/x/state", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/position", 1, 0)
    && rl2_mqtt_subscribe(client_, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && rl2_mqtt_publish_json(client_, "motion/x/cmd", json, 1, 0);
```

목표 위치를 100으로 두고 **Publish**를 한 번 누르세요. 명령마다 새 ID를 쓰고 Retain은 끕니다. 아래에서는 ID를 `m01`로 표시했습니다. [motion/x/result](#motion-demo)

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

[Unit1.cpp](demos/default/CppBuilderApp/Unit1.cpp) · [Unit1.dfm](demos/default/CppBuilderApp/Unit1.dfm) · [RealLinkApi.h](demos/default/CppBuilderApp/RealLinkApi.h) · [CppBuilderApp.cbproj](demos/default/CppBuilderApp/CppBuilderApp.cbproj)

C++Builder XE4 이상에서 Win32 또는 Win64로 빌드하세요. 프로젝트가 해당 DLL을 복사합니다. 수신 콜백에서 상태와 결과의 최신 문자열을 보관합니다. 숫자 위치는 SDK에서 읽습니다. 발행 함수의 마지막 0은 Retain을 끕니다.

```cpp
bool subscribed = api.subscribe(client, "motion/x/state", 1, 0)
    && api.subscribe(client, "motion/x/position", 1, 0)
    && api.subscribe(client, "motion/x/result", 1, 0);
```

```cpp
const char json[] = "{\"id\":\"m01\",\"command\":\"Move\",\"position\":100}";
bool sent = subscribed && api.publish_json(client, "motion/x/cmd", json, 1, 0);
```

목표 위치를 100으로 두고 **Publish**를 한 번 누르세요. 명령마다 새 ID를 쓰고 Retain은 끕니다. 아래에서는 ID를 `m01`로 표시했습니다. [motion/x/result](#motion-demo)

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h)를 포함하고 대상에 맞는 임포트 라이브러리를 연결하세요. 연결 콜백에서 구독과 발행을 요청하고 메인 스레드에서 수신을 확인한 뒤 클라이언트를 해제합니다. [CApp](demos/default/CApp/main.c)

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

아래 코드는 연결한 뒤 실행하는 부분입니다. 전체 예제는 연결과 각 호출의 성공 여부를 확인하고 수신을 최대 5초 기다립니다. 중지하면 연결을 해제합니다.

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

아래 코드는 연결한 뒤 실행하는 부분입니다. 전체 예제는 연결과 각 호출의 성공 여부를 확인하고 수신을 최대 5초 기다립니다. 중지하면 연결을 해제합니다.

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
<summary>웹 · ASP.NET Core + JavaScript</summary>

[Program.cs](demos/default/CSharpWebApp/Program.cs) · [app.js](demos/default/CSharpWebApp/wwwroot/app.js)

**CSharpWebApp**에서도 `http://127.0.0.1:5080`을 열어 같은 순서로 실습할 수 있습니다. **Send request**는 `serviceApp/request`로 서비스 상태를 묻고 최대 3초간 답을 기다립니다. 이동 중에도 조회할 수 있습니다. 이동 완료는 `motion/x/result`에서 확인하세요.

```powershell
dotnet run -f net9.0 --project demos/default/CSharpWebApp --no-launch-profile
```

```csharp
var reply = await mqtt.RequestAsync("serviceApp/request",
    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3), token);
```

</details>
