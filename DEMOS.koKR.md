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
  modules/MelsecGatewayApp/MelsecGatewayApp.exe
  modules/ModbusGatewayApp/ModbusGatewayApp.exe
  modules/AdsGatewayApp/AdsGatewayApp.exe
  modules/S7GatewayApp/S7GatewayApp.exe
  modules/FinsGatewayApp/FinsGatewayApp.exe
  modules/OpcUaGatewayApp/OpcUaGatewayApp.exe
  modules/OpcUaServerGatewayApp/OpcUaServerGatewayApp.exe
  modules/SecsGemGatewayApp/SecsGemGatewayApp.exe
  modules/CSharpConsoleApp/CSharpConsoleApp.exe
  modules/CSharpServiceApp/CSharpServiceApp.exe
  modules/VbApp/VbApp.exe
  modules/CSharpWebApp/CSharpWebApp.exe
  modules/WinFormsApp/WinFormsApp.exe
  modules/WpfApp/WpfApp.exe
  modules/MFCApp/x64/MFCApp.exe
  modules/CApp/x64/CApp.exe
  modules/CppApp/Win32/CppApp.exe
  modules/PythonApp/x64/main.py
```

</details>

[CApp](demos/CApp/main.c) 또는 [CppApp](demos/CppApp/CppApp.cpp)부터 살펴보세요. 시작·중지·리셋 함수는 런처 가이드에서 비교할 수 있습니다. [모듈 수명 주기](LAUNCHER.koKR.md#native-modules)

런처는 등록한 모듈을 한 목록에서 관리합니다. 첫 열의 순번을 끌어 실행 순서를 정하세요.

첫 열의 순번을 끌어 모듈의 실행 순서를 정하세요. 런처는 한 목록에서 활성화한 모듈을 위에서 아래로 시작하고 역순으로 중지합니다. 여러 항목을 선택해도 같은 순서를 따릅니다. 리셋과 디버깅에는 `ModuleHost` 연동이 필요합니다.

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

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
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\verify\net481\projects\default\modules\CSharpConsoleApp\CSharpConsoleApp.exe
```

`127.0.0.1:1883`에서 브로커를 시작하고 `CSharpConsoleApp`을 실행하세요. 연결된 테스트 클라이언트에서 `equipment/console/sequence/input에` 숫자 `12.5`를 보내면 `equipment/console/sequence/output에` `25`가 표시됩니다.

### PLC 없이 게이트웨이 설정 확인

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/verify/net8.0/projects/default/modules'
& "$modules/ModbusGatewayApp/ModbusGatewayApp.exe" --check
```

`Offline check passed.`가 표시되면 설정 파일과 매핑 파일을 정상적으로 읽은 것입니다. 이 검사는 장치에 접속하지 않습니다.

런처에서 선택한 버전의 출력 폴더 아래에 있는 `projects` 폴더를 지정하세요. 이후 예시 경로는 기본값인 .NET 9를 기준으로 합니다.

기본 .NET 9 데모와 네이티브 데모는 같은 프로젝트에 모입니다. 다른 .NET 버전의 빌드는 `verify` 아래에 따로 저장됩니다.

- `net8.0` → `bin/Release/verify/net8.0/projects`
- `net9.0` → `bin/Release/projects`
- `net10.0` → `bin/Release/verify/net10.0/projects`
- `net481` → `bin/Release/verify/net481/projects`

## 브로커 시작

**설정 → 일반 → 언어**에서 표시 언어를 선택하고 저장하면 모든 프로젝트에 바로 적용됩니다.

별도 앱 없이 확인하려면 [테스트 클라이언트](BROKER.koKR.md#테스트-클라이언트) 탭 두 개를 열어 첫 탭에서 `test/#`를 구독하고 두 번째 탭에서 `test/value`로 발행하세요.

창을 닫으면 트레이로 이동합니다.

서버를 종료하려면 트레이에서 **종료 → 서버 종료**를 선택하세요.

서버를 실행하고 **프로젝트** 목록에서 사용할 프로젝트를 고른 뒤 **브로커 시작**을 누릅니다. 데모에서 접속 주소를 따로 변경하지 않으면 `127.0.0.1:1883`을 사용합니다.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

데모 데이터를 따로 관리하려면 브로커가 정지된 상태에서 **새로 만들기…**를 눌러 빈 `demo` 프로젝트를 만듭니다.

기존 토픽과 보존값을 재사용하려면 **기존 프로젝트 복사**를 선택합니다.

다음 실행부터는 PowerShell에서 프로젝트 선택과 브로커 시작을 함께 할 수 있습니다.

`--project`에는 프로젝트 폴더 이름을 지정합니다. [프로젝트 설정](BROKER.koKR.md#프로젝트-db)

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**토픽 모니터**에서 토픽을 선택하면 최신 원본과 정렬된 JSON을 볼 수 있습니다. 개별 발행 기록은 **통신 이력**에서 확인합니다. 두 목록 모두 열 정렬과 너비 조절을 지원합니다.

<a id="native-json"></a>

## C와 C++로 JSON 주고받기

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.koKR.md)

1. `CApp`과 `CppApp`을 같은 구성으로 빌드합니다. `127.0.0.1:1883`에서 브로커를 시작합니다. 테스트 클라이언트로 `cApp/ready`와 `cppApp/ready`를 먼저 구독합니다.
2. `CppApp.exe`를 먼저 실행합니다. 새 터미널에서 CApp 실행 파일이 있는 폴더로 이동해 아래 명령을 실행하세요.

```powershell
.\CApp.exe --check-json
```

CApp이 `cppApp/check`로 `{"id":7}`을 보냅니다. CppApp이 수신 콜백에서 답합니다. CApp은 루프를 시작하기 전에 최대 2초만 기다립니다. 종료하려면 각 창에서 Ctrl+C를 누르세요.

**RealLink2 브로커**

```text
cppApp/ready    {"from":"CppApp","value":42}
cApp/ready      {"from":"CApp","value":42}
```

**CApp**

```text
cppApp/check -> {"ready":true}
{
  "ready": true
}
```

[main.c](demos/CApp/main.c)를 열어 보세요. 두 앱이 `from`과 `value`를 함께 씁니다. `rl2_mqtt_json_encode`로 두 값을 JSON으로 만들고 `rl2_mqtt_json_decode`로 다시 읽습니다. CApp은 응답 원문을 먼저 출력한 뒤 `rl2_mqtt_json_dump`로 복사본에 들여쓰기를 넣어 보여 줍니다.

Sampled에서 `cApp/ready`처럼 JSON을 보낼 토픽은 `directPublishTopics` 또는 `direct_publish_topics`에 등록하고 루프 밖에서 발행하세요. `writeTopics`와 `write_topics`에는 숫자만 씁니다.

## CSharpConsoleApp과 CppApp 연결

두 앱을 같은 브로커에 연결하면 .NET과 C++의 발행·수신, 최신값 읽기와 요청·회신을 한 번에 확인할 수 있습니다.

저장소 루트에서 Developer PowerShell을 열고 CppApp을 실행합니다.

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

CppApp을 먼저 실행한 뒤 CSharpConsoleApp을 시작하세요. 시작할 때 C#이 `b/test`를 발행합니다. `cppApp/request`에는 C++이 요청 내용을 그대로 회신하고 `consoleApp/request`에는 C#이 응답합니다.

## 클라이언트 데모

| 데모 | 확인 방법 |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp), [WpfApp](demos/WpfApp) | 두 앱을 연결하고 한쪽에서 값 쓰기(**Write value**), 다른 쪽에서 값 읽기(**Read value**)를 눌러 `a/test`를 확인합니다. **Request WPF** 또는 **Request WinForms**로 상대 앱의 회신을 확인합니다. 로그를 선택하면 JSON이 표시됩니다. |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | WinFormsApp과 함께 연결합니다. MFCApp에서 `a/test`에 값을 쓰고 WinFormsApp에서 읽은 뒤, MFCApp에서 **Request WinForms**를 눌러 회신을 확인합니다. |
| [CSharpWebApp](demos/CSharpWebApp) | `http://127.0.0.1:5080`에서 연결하고 `equipment/#`를 구독합니다. 예제 JSON을 발행한 다음 **Read value**로 입력한 토픽의 값을 확인합니다. CSharpConsoleApp을 시작하고 `consoleApp/request`에 **Send request**를 누르세요. 웹 데모는 `ReplyAsync` 회신을 3초간 기다립니다. 시간 초과 시 처리 여부를 알 수 없으므로 재시도 전에 모듈 로그를 확인하세요. |
| [CSharpServiceApp](demos/CSharpServiceApp) | 콘솔 호스트 또는 Windows 서비스로 실행합니다. `serviceApp/request`로 들어온 요청에 회신합니다. Windows 이벤트 로그 설정은 [Program.cs](demos/CSharpServiceApp/Program.cs)의 주석을 참고하세요. |
| [CppBuilderApp](demos/CppBuilderApp) | RAD Studio에서 `CppBuilderApp.cbproj`를 열고, 아키텍처가 맞는 RealLink2 DLL을 실행 파일 옆에 둡니다. 연결한 뒤 `a/test`를 쓰고 읽습니다. CSharpServiceApp을 실행한 상태에서 **Request Service**를 사용합니다. |

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## 네 언어로 같은 메시지 주고받기

브로커를 시작한 뒤 RealLink2 브로커의 테스트 클라이언트에서 `equipment/demo/+/speed`를 구독하세요.

각 데모도 같은 필터를 구독한 뒤 JSON 숫자 `12.5`를 QoS 1, 보존 해제 상태로 발행하고 자기 토픽의 값을 읽습니다.

출력 예시는 `equipment/demo/PythonApp/speed = 12.5 mm/s`입니다.

기본 포트 `1883`을 바꾸려면 첫 번째 실행 인자로 포트 번호를 전달하세요.

| 데모 | 실행 방법 |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Windows에서 Python 3으로 실행합니다. 표준 라이브러리 `ctypes`가 Python 프로세스에 맞는 Release DLL을 불러옵니다. |
| [VbApp](demos/VbApp/Program.vb) | .NET 9 · `TryRead` · 5 s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | RAD Studio에서 DPR을 열고 Win32 또는 Win64로 빌드한 뒤 해당 Release DLL을 EXE 옆에 둡니다. C 함수 선언은 [RealLink2.pas](demos/DelphiApp/RealLink2.pas)에 있습니다. |

저장소 루트에서 Visual Studio 개발자 PowerShell로 실행합니다. 32비트 프로세스는 `/p:Platform=Win32`로 빌드한 `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`을 사용합니다. x64 DLL은 `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`입니다.

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0 --project demos/VbApp -- --once
```

## C, C++, C#으로 Sampled 실습하기

입력에 12.5를 보내고 출력이 25인지 확인하세요. 루프는 로컬 값을 읽고 백그라운드 작업자가 최신 결과를 발행합니다.

| Sampled 예제 | 숫자 읽기 | 숫자 발행 |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

CApp(`--once` 없이), CppApp 또는 CSharpConsoleApp을 시작하세요.

`equipment/+/sequence/output`을 구독하고 해당 입력에 보존을 끈 채 `12.5`를 한 번 발행하세요.

입력이 250ms 이내일 때만 `25`가 반복 출력됩니다.

매 반복마다 로컬 샘플을 처리한 뒤 `Sleep(1)` 또는 `Thread.Sleep(1)`로 대기합니다. 10ms는 MQTT 작업자가 출력을 확인하는 간격입니다. 그 사이에 쓴 중간값은 생략될 수 있습니다.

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

[EXE와 .NET DLL 모듈](LAUNCHER.koKR.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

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

[.NET과 C++ 통신 비교](DEMOS.koKR.md#csharpconsoleapp과-cppapp-연결) · [C·Python·VB.NET·Delphi 비교](DEMOS.koKR.md#네-언어로-같은-메시지-주고받기)

<a id="platform-console"></a>

<details>
<summary>C# · 콘솔 (.NET 8+)</summary>

`Program.cs`에서 첫 수신값을 최대 5초 기다립니다. [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)은 같은 `IMqtt` 인터페이스로 Sampled 입출력도 처리합니다.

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
<summary>VB.NET · 콘솔 (.NET 8+)</summary>

콘솔 프로젝트의 시작 모듈에 넣으세요. `ReadJson(Of Double)`은 수신한 JSON 숫자를 `Double`로 변환합니다. [VbApp](demos/VbApp/Program.vb)

```vbnet
Imports System
Imports System.Threading
Imports System.Threading.Tasks
Imports SpiralLab.RealLink2

Module Program
    Sub Main()
        RunAsync().GetAwaiter().GetResult()
    End Sub

    Private Async Function RunAsync() As Task
        Const topic As String = "equipment/demo/vb/speed"
        Using client As RealLinkClient = RealLinkFactory.Create(New RealLinkModuleConfig With {.ClientId = "guide-vb"})
            Using timeout As New CancellationTokenSource(TimeSpan.FromSeconds(5))
                Await client.StartAsync(timeout.Token)
                Await client.SubscribeAsync(topic, cancellationToken:=timeout.Token)
                Await client.PublishAsync(topic, 12.5, cancellationToken:=timeout.Token)

                Dim sample As TopicValue = Nothing
                While Not client.TryRead(topic, sample)
                    Await Task.Delay(10, timeout.Token)
                End While
                Console.WriteLine(sample.ReadJson(Of Double)())
            End Using
            Await client.StopAsync()
        End Using
    End Function
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

네임스페이스 위에 `using System;`과 `using SpiralLab.RealLink2;`를 추가하고 아래 코드를 폼 클래스 안에 넣으세요.

버튼 두 개의 이름을 `writeButton`, `readButton`으로 지정하고 생성자의 `InitializeComponent();` 뒤에서 `SetupMqtt();`를 한 번 호출하세요.

쓰기 버튼을 누른 뒤 메시지가 도착하면 읽기 버튼을 누릅니다. [WinForms 코드](demos/WinFormsApp/Form1.cs)

```csharp
private readonly IMqtt client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-winforms" });
private const string Topic = "equipment/axis/0/speed";

private void SetupMqtt()
{
    writeButton.Enabled = false;
    Shown += async (sender, e) =>
    {
        try
        {
            await client.ConnectAsync();
            await client.SubscribeAsync(Topic);
            writeButton.Enabled = true;
        }
        catch (Exception ex) { Text = ex.Message; }
    };
    writeButton.Click += async (sender, e) =>
    {
        try { await client.PublishAsync(Topic, 12.5); }
        catch (Exception ex) { Text = ex.Message; }
    };
    readButton.Click += (sender, e) =>
    {
        Text = client.TryRead(Topic, out var sample) ? sample.Text : "Waiting...";
    };
    FormClosed += (sender, e) => client.Dispose();
}
```

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

네임스페이스 위에 `using System;`과 `using SpiralLab.RealLink2;`를 추가하고 아래 코드를 창 클래스 안에 넣으세요.

버튼 두 개의 이름을 `writeButton`, `readButton`으로 지정하고 생성자의 `InitializeComponent();` 뒤에서 `SetupMqtt();`를 한 번 호출하세요.

쓰기 버튼을 누른 뒤 메시지가 도착하면 읽기 버튼을 누릅니다. [WPF 코드](demos/WpfApp/MainViewModel.cs)

```csharp
private readonly IMqtt client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-wpf" });
private const string Topic = "equipment/axis/0/speed";

private void SetupMqtt()
{
    writeButton.IsEnabled = false;
    Loaded += async (sender, e) =>
    {
        try
        {
            await client.ConnectAsync();
            await client.SubscribeAsync(Topic);
            writeButton.IsEnabled = true;
        }
        catch (Exception ex) { Title = ex.Message; }
    };
    writeButton.Click += async (sender, e) =>
    {
        try { await client.PublishAsync(Topic, 12.5); }
        catch (Exception ex) { Title = ex.Message; }
    };
    readButton.Click += (sender, e) =>
    {
        Title = client.TryRead(Topic, out var sample) ? sample.Text : "Waiting...";
    };
    Closed += (sender, e) => client.Dispose();
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Windows 서비스 · .NET Worker</summary>

패키지 참조는 [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj)를 참고하세요.

첫 코드는 콘솔 또는 Windows 서비스 호스트용 `Program.cs`입니다.

먼저 실행한 뒤 두 번째 코드를 별도의 .NET 9 콘솔 앱에서 실행하세요. [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

```csharp
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main(string[] args)
    {
        var builder = Host.CreateApplicationBuilder(args);
        builder.Services.AddWindowsService();
        builder.Services.AddHostedService<StatusWorker>();
        using var host = builder.Build();
        await host.RunAsync();
    }
}

public sealed class StatusWorker : BackgroundService
{
    protected override async Task ExecuteAsync(CancellationToken stop)
    {
        using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-service", SubscribeTopics = new[] { "serviceApp/request" }, IsAutoReconnect = true });
        client.RequestReceivedAsync += e =>
            client.ReplyAsync(e.ApplicationMessage, new { ready = true });
        await ModuleHost.RunAsync(client, cancellationToken: stop);
    }
}
```

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        using var client = RealLinkFactory.Create(new RealLinkMqttConfig { ClientId = "guide-hmi" });
        await client.ConnectAsync();
        var reply = await client.RequestAsync("serviceApp/request",
            new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
        Console.WriteLine(PayloadHelper.FromString(reply));
    }
}
```

</details>

<a id="platform-cpp"></a>

<details>
<summary>MSVC C++ · 콘솔</summary>

C와 C++은 `reallink2_c.h` 하나로 같은 UTF-8 C API를 사용합니다.

MSVC는 대상에 맞는 가져오기 라이브러리를 연결하고 C++Builder는 `GetProcAddress`로 함수를 불러옵니다.

시작·중지 콜백을 쓰려면 `rl2_module_host_run`을 호출하세요. 직접 연결할 때는 `rl2_mqtt_connect`를 사용합니다. 모든 작업이 끝나면 `rl2_mqtt_destroy`로 핸들을 해제합니다. [CppApp](demos/CppApp/CppApp.cpp)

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

[MFC 프로젝트](demos/MFCApp/MFCApp.vcxproj)의 [대화상자 리소스](demos/MFCApp/resource.h)를 사용합니다. [DemoClient](demos/MFCApp/DemoClient.cpp)가 연결 시 `a/test`를 구독하고 수신값을 복사하며 소멸 시 클라이언트를 해제합니다.

아래 클래스를 `MFCApp` 선언 앞에 넣고 `InitInstance`에서 `MainDialog` 대신 아래 `SpeedDialog`를 생성하세요. [MFC v143](DEMOS.koKR.md)

```cpp
#include <afxwin.h>
#include <afxdialogex.h>
#include <atlconv.h>
#include "DemoClient.h"
#include "resource.h"

class SpeedDialog : public CDialogEx
{
    DemoClient client{ rl2_config{ "guide-mfc", "127.0.0.1", 1883, 0, nullptr, 1 } };
public:
    SpeedDialog() : CDialogEx(IDD_MFCAPP) {}

    BOOL OnInitDialog() override
    {
        CDialogEx::OnInitDialog();
        GetDlgItem(IDC_REQUEST_WINFORMS)->ShowWindow(SW_HIDE);
        SetTimer(1, 100, nullptr);
        return TRUE;
    }
    afx_msg void OnTimer(UINT_PTR)
    {
        const bool ready = client.is_connected();
        GetDlgItem(IDC_WRITE_VALUE)->EnableWindow(ready);
        GetDlgItem(IDC_DISCONNECT)->EnableWindow(ready);
        SetDlgItemText(IDC_CONNECTION, ready ? L"Connected" : L"Disconnected");
    }

    afx_msg void OnConnect()
    {
        if (!client.connect()) AfxMessageBox(L"connect failed");
    }

    afx_msg void OnWrite()
    {
        if (!client.WriteValue()) AfxMessageBox(L"Check connection");
    }

    afx_msg void OnRead()
    {
        CStringA value;
        if (client.TryReadValue(value))
            SetDlgItemText(IDC_PAYLOAD, CA2W(value, CP_UTF8));
        else
            SetDlgItemText(IDC_PAYLOAD, L"Waiting...");
    }

    afx_msg void OnDisconnect() { client.disconnect(); }
    DECLARE_MESSAGE_MAP()
};

BEGIN_MESSAGE_MAP(SpeedDialog, CDialogEx)
    ON_WM_TIMER()
    ON_BN_CLICKED(IDC_CONNECT, &SpeedDialog::OnConnect)
    ON_BN_CLICKED(IDC_WRITE_VALUE, &SpeedDialog::OnWrite)
    ON_BN_CLICKED(IDC_READ_VALUE, &SpeedDialog::OnRead)
    ON_BN_CLICKED(IDC_DISCONNECT, &SpeedDialog::OnDisconnect)
END_MESSAGE_MAP()
```

</details>

<a id="platform-builder"></a>

<details>
<summary>C++Builder · VCL</summary>

C와 C++은 `reallink2_c.h` 하나로 같은 UTF-8 C API를 사용합니다. MSVC는 대상에 맞는 가져오기 라이브러리를 연결하고 C++Builder는 `GetProcAddress`로 함수를 불러옵니다. [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include <windows.h>
#include "reallink2_c.h"

bool check_dll(HMODULE dll)
{
    if (!dll) return false;
    auto create = (decltype(&rl2_mqtt_create))GetProcAddress(dll, "rl2_mqtt_create");
    auto destroy = (decltype(&rl2_mqtt_destroy))GetProcAddress(dll, "rl2_mqtt_destroy");
    if (!create || !destroy) return false;
    rl2_config config = {};
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = create(&config);
    if (!client) return false;
    destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

[reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h)를 포함하고 대상에 맞는 임포트 라이브러리를 연결하세요. 연결 콜백에서 구독과 발행을 요청하고 메인 스레드에서 수신을 확인한 뒤 클라이언트를 해제합니다. [CApp](demos/CApp/main.c)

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

`demos/PythonApp`의 [reallink.py](demos/PythonApp/reallink.py) 옆에 스크립트를 저장하세요. 이 데모 모듈은 Python 프로세스의 비트 수에 맞춰 `SpiralLab.RealLink2.CApi/lib/x64` 또는 `SpiralLab.RealLink2.CApi/lib/Win32`에서 DLL을 로드합니다. [PythonApp](demos/PythonApp/main.py)

```python
import json
import queue
from reallink import Client

topic = "equipment/demo/python/speed"
inbox = queue.Queue(maxsize=1)

def on_message(name, payload):
    if name == topic and not inbox.full():
        inbox.put_nowait(payload)

client = Client("guide-python", 1883, on_message)
try:
    client.connect()
    client.subscribe("equipment/demo/+/speed")
    client.publish(topic, json.dumps(12.5))
    print(json.loads(inbox.get(timeout=5)))
finally:
    client.close()
```

</details>

<a id="platform-delphi"></a>

<details>
<summary>Delphi · Win32 / Win64</summary>

콘솔 프로젝트의 `.dpr` 옆에 [RealLink2.pas](demos/DelphiApp/RealLink2.pas)를 두세요. 이 유닛이 C 함수를 선언하고 빌드 대상에 맞는 DLL을 선택합니다. `rl2_mqtt_destroy`가 끝날 때까지 콜백을 유지하세요. [DelphiApp](demos/DelphiApp/DelphiApp.dpr)

```pascal
program SpeedDemo;
{$APPTYPE CONSOLE}
uses Winapi.Windows, System.SysUtils, RealLink2;

var
  Client: Pointer;
  Config: TRealLinkModuleConfig;
  Received: THandle;
  Topic, Speed: UTF8String;
  Sample: array[0..63] of AnsiChar;

procedure OnConnected(Context: Pointer); cdecl;
begin
  if rl2_mqtt_subscribe(Context, PAnsiChar(Topic), 1, 0) <> 0 then
    rl2_mqtt_publish(Context, PAnsiChar(Topic), PAnsiChar(Speed), Length(Speed), 1, 0);
end;

procedure OnMessage(Name: PAnsiChar; Data: Pointer; Bytes: Integer;
  Context: Pointer); cdecl;
begin
  if (Bytes <= 0) or (Bytes >= SizeOf(Sample)) then Exit;
  if WaitForSingleObject(Received, 0) = WAIT_OBJECT_0 then Exit;
  Move(Data^, Sample[0], Bytes);
  Sample[Bytes] := #0;
  SetEvent(Received);
end;

begin
  Topic := 'equipment/demo/delphi/speed';
  Speed := '12.5';
  Received := CreateEvent(nil, True, False, nil);
  if Received = 0 then RaiseLastOSError;
  try
    Config := Default(TRealLinkModuleConfig);
    Config.ClientId := 'guide-delphi';
    Config.IsAutoReconnect := 1;
    Client := rl2_module_create(@Config);
    if Client = nil then raise Exception.Create('Client unavailable');
    if rl2_mqtt_set_callbacks(Client, OnConnected, OnMessage, Client) = 0 then
      raise Exception.Create('Callback registration failed');
    if rl2_mqtt_connect(Client) = 0 then raise Exception.Create('Connect failed');
    if WaitForSingleObject(Received, 5000) <> WAIT_OBJECT_0 then
      raise Exception.Create('Receive timed out');
    Writeln(string(UTF8String(PAnsiChar(@Sample[0]))));
  finally
    if Client <> nil then rl2_mqtt_destroy(Client);
    CloseHandle(Received);
  end;
end.
```

</details>

<a id="platform-web"></a>

<details>
<summary>웹 · ASP.NET Core + JavaScript</summary>

[ASP.NET Core 게이트웨이](demos/CSharpWebApp/Program.cs)가 제공하는 페이지에서 JavaScript 모듈로 실행하세요.

브라우저는 HTTP로 게이트웨이에 요청합니다.

404는 아직 수신값이 없다는 뜻입니다.

연결을 종료하면 같은 게이트웨이를 쓰는 모든 탭에 영향을 주므로 전용 테스트 인스턴스에서 실행하세요. [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

```javascript
async function send(method, path, body) {
    const response = await fetch("/api/" + path, {
        method,
        headers: { "Content-Type": "application/json" },
        body: JSON.stringify(body)
    });
    if (!response.ok) throw new Error(await response.text());
}

async function readSpeed(topic) {
    const url = "/api/value?topic=" + encodeURIComponent(topic);
    for (let i = 0; i < 50; i++) {
        const response = await fetch(url, { cache: "no-store" });
        if (response.ok) return (await response.json()).text;
        if (response.status !== 404) throw new Error(await response.text());
        await new Promise(resolve => setTimeout(resolve, 100));
    }
    throw new Error("Receive timed out");
}

const topic = "equipment/demo/web/speed";
await send("POST", "connect");
try {
    await send("POST", "watch", { filters: [topic] });
    await send("POST", "publish", { topic, payload: 12.5 });
    console.log(await readSpeed(topic));
    await send("DELETE", "watch?filter=" + encodeURIComponent(topic));
} finally {
    await send("POST", "disconnect");
}
```

</details>
