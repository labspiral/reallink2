# <a href="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97"><img src="https://github.com/user-attachments/assets/641d1b42-a5e9-4bed-9551-0aa125ba9e97" width="36" height="36" align="middle" alt=""></a> RealLink2

[English](README.md) · [简体中文](README.zhCN.md) · [日本語](README.jaJP.md) · [Deutsch](README.deDE.md) · [Tiếng Việt](README.viVN.md) · [Español](README.esES.md)

**RealLink2는 반도체·디스플레이 제조 장비를 위한 통신·모듈 관리 플랫폼입니다.** 모터와 액추에이터 제어, 작업자 화면(HMI), 비전 검사, 레이저 제어를 각각 독립된 프로그램으로 개발할 수 있습니다. 서로 다른 플랫폼에서 .NET, C, C++로 만든 모듈도 MQTT 5로 같은 방식으로 데이터를 주고받습니다.

예를 들어 디스플레이 패널에 식별 번호를 새기는 장비를 생각해 보세요. 작업자는 한 화면에서 패널 위치, 레이저 가공 시간, 검사 결과, 생산 수량을 함께 확인할 수 있습니다.

<a href="https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783"><img src="https://github.com/user-attachments/assets/cb89980f-c78b-46bf-8590-99b46512e783" width="100%" alt="지구 모양의 메시 위에서 노드 간에 데이터 패킷을 주고받는 RealLink2 통신망"></a>

[브로커](BROKER.koKR.md) · [런처](LAUNCHER.koKR.md) · [데모](DEMOS.koKR.md) · [변경 이력](HISTORY.koKR.md) · [외부 구성 요소 라이선스](THIRDPARTY-LICENSE.koKR.md) · [.NET 모듈 만들기](DEMOS.koKR.md#module-template) · [.NET / Native C API](API.koKR.md)

[개발자 매뉴얼](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Developer_Manual.koKR.docx) · [영업용 소개 자료(한국어)](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.koKR.pptx) · [영업용 소개 자료(영어)](https://github.com/labspiral/reallink2/blob/main/docs/RealLink2_Overview.pptx)

## 주요 장점

- **프로젝트별 배포와 운영** — 런처에서 장비별로 모듈 배포 폴더를 가져와 실행 순서를 정합니다. 모듈별 연결 상태를 확인하고 통합 로그에서 여러 모듈의 경고와 오류를 시간순으로 살펴볼 수 있습니다.
- **[게이트웨이](GATEWAY.koKR.md)** — 기본 게이트웨이를 사용하거나 직접 확장해 PLC와 공장 호스트를 연결합니다.
- **토픽 기반 브로드캐스트** — 여러 클라이언트에 동시에 전달하고, 실행 중에도 구독할 토픽을 한꺼번에 추가하거나 해제합니다.
- **동기·비동기 통신** — 응답을 비동기로 기다리거나 작업 스레드에서 제한 시간을 정해 동기로 요청합니다.
- **Sampled** — 최신 숫자값을 로컬에서 읽고 씁니다. MQTT 송수신은 백그라운드 작업자가 맡습니다.
- **전달 방식 선택** — 토픽별로 QoS 0·1·2를 선택합니다. 새 구독자에게 마지막 값을 바로 보내려면 Retain을 사용합니다.

[MQTT 소개](#개발자를-위한-mqtt-소개) · [빠른 시작](#빠른-시작) · [통신 흐름](#mqtt-통신-흐름) · [Sampled](API.koKR.md#sampled-loop) · [플랫폼별 예제](#플랫폼별-예제)

## 패널 마킹 장비를 다섯 모듈로 구성하기

모션 제어 모듈이 패널을 옮기고 레이저 제어 모듈이 번호를 새깁니다. 비전 검사 모듈은 카메라로 번호가 잘 보이는지 확인합니다. 게이트웨이는 PLC에서 생산 수량을 읽습니다. 네 모듈이 각자 맡은 값을 브로커에 보내면 UI 모듈이 필요한 토픽을 구독해 화면에 표시합니다.

```mermaid
flowchart LR
    M["모션 제어"] -->|위치| B["RealLink2 브로커"]
    L["레이저 제어"] -->|가공 결과| B
    V["비전 검사"] -->|검사 결과| B
    PLC["PLC"] -->|D101| G["게이트웨이"]
    G -->|생산 수량| B
    B -->|구독한 값| UI["UI 모듈 · HMI"]
```

아래 토픽 앞에는 모두 `equipment/eq01/`이 붙습니다.

| 모듈 | 토픽 | 동작 예시 |
| --- | --- | --- |
| 모션 제어 | `motion/X/position` | X축의 현재 위치를 mm 단위로 보냅니다. |
| 레이저 제어 | `laser/process/result` | 작업 `L01`을 마치는 데 125 ms가 걸렸다고 알립니다. |
| 비전 검사 | `vision/inspection/result` | 사진 `F01`의 판정은 `PASS`, 결함 수는 0으로 보냅니다. |
| 게이트웨이 | `state/count` | PLC의 `D101`에서 읽은 생산 수량 112개를 보냅니다. |
| UI 모듈(HMI) | `motion/+/position` | `+` 하나로 여러 축의 위치를 구독해 X축과 Y축을 함께 표시합니다. |

화면을 한 대 더 붙일 때는 같은 토픽을 구독하세요. 데이터를 보내는 모듈의 코드는 그대로 쓸 수 있습니다.

정밀한 모터 제어와 인터록은 현장 제어기에서 처리하세요. 캐시에 남은 위치가 과거 값일 수 있으므로 측정 시각과 유효 기간을 확인하세요.

## 데모 솔루션으로 시작하기

1. [GitHub Releases](https://github.com/labspiral/reallink2/releases)에서 RealLink2 브로커와 런처가 함께 들어 있는 Windows x64용 통합 설치 파일을 내려받으세요. .NET 10 Desktop Runtime과 ASP.NET Core 10 Runtime(x64)을 먼저 설치하세요. 통합 설치 화면에서 두 프로그램을 모두 선택합니다.
2. .NET 9 SDK와 Visual Studio 2022 17.12 이상으로 `reallink2.sln`을 열고 Debug로 빌드하세요. 클라이언트 SDK는 NuGet.org에서 자동으로 받습니다.
3. 브로커에서 **브로커 시작**을 누르세요. 기본 주소는 `127.0.0.1:1883`입니다. 격리된 시험망에서 시작하세요.
4. 런처의 **설정 → 일반 → 프로젝트 모음 폴더**에서 데모 저장소의 `bin\Debug\net9.0-windows\projects`를 지정하세요. `default`와 `RealLink1` 같은 프로젝트를 담는 상위 폴더입니다.
5. `default`를 선택하고 **모듈 탐색(Detect modules)**을 누르세요. 경로와 ID를 확인한 뒤 `CSharpConsoleApp`을 선택해 저장하고 **장비 시작**을 누르세요.
6. 브로커에서 `equipment/console/sequence/cycleHz`를 검색하세요. 값이 갱신되면 콘솔 데모가 데이터를 보내고 있습니다.

```text
projects/
├── default/
│   ├── modules/
│   │   └── CSharpConsoleApp/CSharpConsoleApp.exe
│   ├── ui/
│   │   └── WinFormsApp/WinFormsApp.exe
│   ├── modules.json
│   ├── mqtt.json
│   ├── gateways/
│   └── logs/
└── RealLink1/
    └── modules/
```

모듈 목록과 실행 순서는 프로젝트마다 `modules.json`에 저장됩니다. 런처는 `modules/`와 `ui/`를 함께 탐색합니다. **연결** 버튼이 있는 앱은 실행 중에도 버튼을 누르기 전까지 MQTT 미연결로 표시될 수 있습니다.

[MCP — AI로 장비 상태 확인하기](MCP.koKR.md)

[EXE와 .NET DLL 모듈](LAUNCHER.koKR.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/CSharpServiceApp/ServiceModule.cs)

## 검사 결과 한 건 보내기

A 검사대에서 부품 한 개가 검사를 통과했습니다. 이 결과를 화면에 띄워 볼까요?

**토픽**은 두 앱이 약속한 이름입니다. 보내는 쪽과 받는 쪽 모두 `demo/result`를 씁니다.

**페이로드**는 보낼 내용입니다. JSON은 값에 이름을 붙여 적는 방법입니다. `station`은 검사대 이름이고 `ok`는 합격이면 `true`, 불합격이면 `false`입니다.

```json
{"station":"A","ok":true}
```

1. RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.
2. 테스트 클라이언트를 열고 연결합니다. `demo/result`를 구독합니다. 구독은 브로커에 이 이름의 메시지를 받겠다고 알리는 일입니다.
3. 다른 ID로 두 번째 클라이언트를 연결합니다. JSON을 고르고 위 내용을 `demo/result`에 발행합니다. 보존(Retain)은 꺼 둡니다.
4. 첫 번째 클라이언트에서 `A`와 `true`가 보이면 성공입니다.
5. 브로커에서 `demo/result` 행을 [와치](BROKER.koKR.md#watch-list)로 끌어 놓으세요. `ok`를 `false`로 바꿔 다시 보내면 다른 토픽을 검색하는 중에도 최신값이 갱신됩니다.

### 내 앱에서 보내기

연결을 마친 뒤 아래 두 예제 중 하나로 두 번째 클라이언트를 대신해 보세요.

**.NET**

```csharp
await client.PublishAsync("demo/result", new { station = "A", ok = true });
```

**C / C++**

```c
rl2_mqtt_publish_json(client, "demo/result", "{\"station\":\"A\",\"ok\":true}", 1, 0);
```

[코드 없이 먼저 해 보기](BROKER.koKR.md) · [.NET / Native C API](API.koKR.md) · [C와 C++로 JSON 주고받기](DEMOS.koKR.md#native-json)

## 개발자를 위한 MQTT 소개

[MQTT](https://mqtt.org/)는 발행과 구독 방식으로 메시지를 주고받는 경량 통신 프로토콜입니다.

각 장비 모듈은 **클라이언트**로서 [RealLink2 브로커](BROKER.koKR.md) 같은 **브로커**에 연결합니다.

브로커가 **토픽**을 기준으로 메시지를 전달하므로 발행자는 각 구독자의 주소를 몰라도 여러 모듈에 데이터를 보낼 수 있습니다.

1. **구독(Subscribe)** — HMI는 모든 축의 속도를 받기 위해 `equipment/axis/+/speed`를 구독합니다. 로거는 축 관련 데이터를 모두 기록하기 위해 `equipment/axis/#`를 구독합니다.
2. **발행(Publish)** — 제어기가 `equipment/axis/0/speed` 토픽에 `12.5`를 보냅니다. 이때 메시지에 담긴 값이 **페이로드**입니다. 모듈 간에 데이터 형식과 단위를 미리 정해 두세요. 여기서는 JSON 숫자 `12.5`가 12.5 mm/s를 뜻합니다.
3. **수신(Receive)** — 두 구독 필터가 모두 해당 토픽과 일치하므로 브로커가 양쪽에 메시지를 전달합니다. HMI는 속도를 화면에 표시하고 로거는 기록합니다.

메시지를 보낼 때는 [MQTT 5 표준](https://docs.oasis-open.org/mqtt/mqtt/v5.0/os/mqtt-v5.0-os.html)의 두 가지 전달 옵션을 알아두면 좋습니다.

- **QoS**는 MQTT 연결별로 메시지 전달을 보장하는 수준입니다.
  - 0은 최대 한 번, 1은 최소 한 번(중복 가능), 2는 정확히 한 번 전달합니다.
  - 장비가 작업을 완료했는지 확인하려면 해당 모듈에서 처리 결과를 응답으로 받아야 합니다.
- **Retain**을 켜고 발행하면 브로커가 토픽별로 해당 메시지를 보관했다가 새 구독자에게 최신 보관 값을 전달합니다.
  - 현재 적용 중인 레시피처럼 상태를 공유할 때 사용하세요.
  - `Start` 같은 일회성 명령에는 꺼 두세요.

아래 빠른 시작에서는 클라이언트 하나가 발행과 구독을 모두 담당하므로 한 프로그램에서 전체 흐름을 확인할 수 있습니다.

## 어떤 기능이 필요한가요?

필요한 기능에 맞춰 설정 하나를 고르세요. 모든 클라이언트가 발행, 구독, 요청·응답, 로그 기록을 지원합니다. 화면이 있어도 없어도 선택 기준은 같습니다.

| 필요한 기능 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 통신과 로그 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 시작·중지·리셋 처리 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 위 기능과 로컬 최신 숫자값 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

연결 시점을 직접 정할 때는 `ConnectAsync`를 호출합니다. EXE에서 시작·중지·리셋 명령을 처리하려면 `ModuleHost.RunAsync`로 실행합니다.

**클라이언트 예제** — [WinForms](demos/WinFormsApp/Program.cs) · [WPF](demos/WpfApp/Program.cs) · [C#](demos/CSharpConsoleApp/Program.cs) · [C++](demos/CppApp/CppApp.cpp) · [C](demos/CApp/main.c)

## 라이선스

`SpiralLab.RealLink2`와 `SpiralLab.RealLink2.Gateway`는 상업적으로도 무료로 사용할 수 있습니다. 완성된 앱에 원본 DLL을 포함해 무료로 재배포할 수 있습니다. SDK 단독 재판매와 변경은 금지됩니다. (NuGet · `SDK-LICENSE.txt`)

- 브로커 프로그램을 상업적으로 사용하려면 라이선스를 구매해야 합니다.
- 유효한 SpiralLab.Sirius3 라이선스 키를 보유하고 있다면 추가 구매 없이 브로커를 무료로 사용할 수 있습니다.
- 이메일 · [hcchoi@spirallab.co.kr](mailto:hcchoi@spirallab.co.kr) | [https://spirallab.co.kr](https://spirallab.co.kr)

> 라이선스 키가 없으면 30분간 사용할 수 있는 평가 모드로 실행됩니다.

[브로커 라이선스 계약 전문](LICENSE.koKR.md)

## 빠른 시작

1. [RealLink2 브로커](BROKER.koKR.md) 또는 다른 MQTT 5 브로커를 `127.0.0.1:1883`에서 시작합니다.
2. NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
3. 테스트용 브로커에서 아직 사용하지 않은 토픽으로 아래 `Program.cs`를 실행합니다. 토픽을 구독하고 `12.5`를 발행한 뒤 처음 받은 값을 출력합니다. 동시에 연결하는 클라이언트마다 다른 ID를 사용하세요.

이 예제는 `RealLinkMqttConfig`로 직접 연결합니다. 필요한 기능은 `RealLinkFactory.Create(config)`에 넘기는 설정으로 결정됩니다.

```csharp
using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal class Program
{
    public static async Task Main()
    {
        var config = new RealLinkMqttConfig { ClientId = "axis-hmi", IsAutoReconnect = true };
        using var client = RealLinkFactory.Create(config);
        const string topic = "equipment/axis/0/speed";
        var received = new TaskCompletionSource<TopicValue>(TaskCreationOptions.RunContinuationsAsynchronously);
        client.OnMessageReceivedAsync += e =>
        {
            if (e.ApplicationMessage.Topic == topic && client.TryRead(topic, out var value))
                received.TrySetResult(value);
            return Task.CompletedTask;
        };

        await client.ConnectAsync();
        await client.SubscribeAsync(new[] { "equipment/axis/+/speed", "equipment/vision/#" });
        await client.PublishAsync(topic, 12.5);
        var sample = await received.Task.WaitAsync(TimeSpan.FromSeconds(3));
        Console.WriteLine($"{sample.ReceivedAt:u}  {sample.ReadJson<double>()}");
    }
}
```

**왜 수신을 기다리나요?** `PublishAsync`가 끝나도 구독자에게 값이 도착하기 전일 수 있습니다.

`TryRead`는 이 클라이언트의 캐시만 조회합니다.

값이 없으면 `false`를 반환하고, 읽기에 성공해도 이전 값일 수 있습니다(더티 리드).

`ReceivedAt`으로 수신 시각을 확인하거나 허용 시간을 지정하세요.

[여러 토픽 관리](API.koKR.md#topics) · [.NET / Native C API](API.koKR.md) · [페이로드 크기](API.koKR.md#payload-size) · [Sampled](API.koKR.md#sampled-loop)

## MQTT 통신 흐름

### 구독·발행·읽기

```mermaid
sequenceDiagram
    participant A as 발행자
    participant M as MQTT 브로커
    participant B as 구독자
    B->>M: SubscribeAsync("equipment/axis/+/speed")
    M-->>B: SUBACK
    A->>M: PublishAsync("equipment/axis/0/speed", 12.5)
    M->>B: PUBLISH 12.5
    B->>B: 캐시 갱신 후 OnMessageReceivedAsync 호출
    B->>B: TryRead("equipment/axis/0/speed") → 12.5
```

### 요청·회신

상대 모듈의 처리 결과까지 확인하려면 요청·회신을 사용하세요. 요청자는 회신 토픽과 상관 데이터로 각 요청에 맞는 응답을 찾습니다.

```mermaid
sequenceDiagram
    participant A as 요청자
    participant M as MQTT 브로커
    participant B as 응답자
    B->>M: 요청 토픽 구독
    A->>M: 필요한 경우 회신 토픽 구독
    A->>M: RequestAsync / Request
    M->>B: 요청 + 회신 토픽 + 상관 데이터
    B->>M: ReplyAsync / Reply
    M-->>A: 같은 상관 데이터가 담긴 회신
```

[RequestAsync / ReplyAsync](API.koKR.md#request-example)

## 지원되는 런타임

| 클라이언트 | 실행 환경 |
| --- | --- |
| .NET Framework 4.8.1 이상 | Windows, WinForms·WPF 지원 |
| .NET 8·9·10 | Windows·Linux, WinForms·WPF는 Windows 전용 |
| MSVC C++ / MFC | Windows x86·x64, 대상에 맞는 DLL과 임포트 라이브러리 |
| C++Builder | Windows Win32·Win64x, 대상에 맞는 DLL |
| [순수 C](demos/CApp/main.c)·[Python](demos/PythonApp/main.py)·[Delphi](demos/DelphiApp/DelphiApp.dpr) | Windows x86·x64, 대상에 맞는 네이티브 DLL의 [C API](SpiralLab.RealLink2.CApi/include/reallink2_c.h) 사용 |
| [VB.NET](demos/VbApp/Program.vb) | .NET 9 콘솔 앱, C#과 같은 `RealLinkClient` 사용 |
| 웹 | 브라우저 → HTTP → ASP.NET Core 게이트웨이 → MQTT 브로커 |

[데모의 .NET 버전 선택](DEMOS.koKR.md#demo-framework) · `net8.0` / `net9.0` / `net10.0` / `net481`

## 플랫폼별 예제

- [C# · 콘솔 (.NET 8+)](DEMOS.koKR.md#platform-console) · [VB.NET · 콘솔 (.NET 8+)](DEMOS.koKR.md#platform-vb) · [WinForms · C#](DEMOS.koKR.md#platform-winforms)
- [WPF · C#](DEMOS.koKR.md#platform-wpf) · [Windows 서비스 · .NET Worker](DEMOS.koKR.md#platform-service) · [MSVC C++ · 콘솔](DEMOS.koKR.md#platform-cpp)
- [MFC · C++](DEMOS.koKR.md#platform-mfc) · [C++Builder · VCL](DEMOS.koKR.md#platform-builder) · [C17 · Windows](DEMOS.koKR.md#platform-c)
- [Python 3 · ctypes](DEMOS.koKR.md#platform-python) · [Delphi · Win32 / Win64](DEMOS.koKR.md#platform-delphi) · [웹 · ASP.NET Core + JavaScript](DEMOS.koKR.md#platform-web)

Copyright (c) [SpiralLAB](https://spirallab.co.kr). 모든 권리 보유.
