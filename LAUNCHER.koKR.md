# RealLink2 런처에서 모듈 관리하기

[English](LAUNCHER.md) · [简体中文](LAUNCHER.zhCN.md) · [日本語](LAUNCHER.jaJP.md) · [Deutsch](LAUNCHER.deDE.md) · [Tiếng Việt](LAUNCHER.viVN.md) · [Español](LAUNCHER.esES.md)

[README](README.koKR.md) · [브로커](BROKER.koKR.md) · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [토픽 스키마](#topic-schema) · [게이트웨이 설정](#gateway-settings) · [.NET / Native C API](API.koKR.md)

RealLink2 런처(`SpiralLab.RealLink2.Launcher`)는 장비의 각 기능을 맡은 프로그램인 모듈을 시작하고 중지합니다. 모듈별 상태와 로그도 한곳에서 볼 수 있습니다.

[GitHub Releases](https://github.com/labspiral/reallink2/releases)에서 RealLink2 브로커와 런처가 함께 들어 있는 Windows x64용 통합 설치 파일을 내려받으세요.

기본으로 브로커와 런처가 모두 선택됩니다.

하나만 설치하려면 다른 항목의 선택을 해제하세요. .NET 10 Desktop Runtime과 ASP.NET Core 10 Runtime (x64)을 먼저 설치하세요.

브로커는 익명 평문 TCP 연결을 허용하므로 격리된 시험망에서 사용하세요.

바탕화면이나 Windows 시작 메뉴에서 **RealLink2 Launcher**를 엽니다. 기본 경로에 설치했다면 아래 명령으로도 실행할 수 있습니다.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\SpiralLab.RealLink2.Launcher.exe"
```

## 처음이라면 여기부터

1. RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.
2. `default` 프로젝트를 고릅니다. **모듈 탐색**으로 `CApp`을 찾아 추가하세요. 목록이 비어 있다면 데모를 빌드하고 프로젝트 폴더를 확인하세요.
3. `CApp` 행을 선택하고 목록 아래의 **시작**을 누릅니다. 두 칸을 확인하세요. 실행 상태는 **실행 중**, MQTT는 **연결됨**이어야 합니다.
4. RealLink2 브로커에서 `equipment/c/sequence/cycleHz`를 찾습니다. 이 숫자는 1초 동안 제어 루프가 돈 횟수입니다. 선택한 모듈을 중지하면 값이 더 이상 바뀌지 않습니다.

> 장비 시작은 활성 모듈 전체에 적용됩니다. 일부만 실행하려면 목록에서 선택한 뒤 시작하세요.

<a href="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132"><img src="https://github.com/user-attachments/assets/9755d09c-ced6-4d09-8f5e-ad2e6a226132" width="96" alt="RealLink2 런처 아이콘"></a>

[![모듈 5개가 실행 중이고 MQTT에 연결된 런처 화면](https://github.com/user-attachments/assets/a6988586-f203-48bf-afaa-24ecafc34358)](https://github.com/user-attachments/assets/a6988586-f203-48bf-afaa-24ecafc34358)

<details>
<summary>리셋 및 중지 후의 밝은 테마 화면</summary>

모듈 상태와 MQTT 연결은 별도로 표시됩니다.

**리셋**한 QualityService는 기존 PID를 유지한 채 준비 상태로 돌아갑니다.

**중지**한 Vision-B는 프로세스가 종료되어 PID가 비어 있습니다.

[![리셋 및 중지 후의 밝은 테마 화면](https://github.com/user-attachments/assets/e134d354-bb4a-40ba-b710-6db561c068a8)](https://github.com/user-attachments/assets/e134d354-bb4a-40ba-b710-6db561c068a8)

</details>

## 장비 프로젝트 실행

1. RealLink2 브로커를 시작하고 런처에서 프로젝트를 선택하거나 새로 만드세요. 런처를 다시 열면 마지막 프로젝트만 복원되며 모듈은 자동으로 시작하지 않습니다. 서버와 런처의 프로젝트 이름은 달라도 됩니다.
2. 표준 통신은 **게이트웨이**에서 종류를 선택하고 MQTT와 장치 접속 정보를 저장하세요. **매핑**에서 예제 행을 검토한 뒤 실행하세요. 각 게이트웨이는 자체 MQTT 연결과 JSON·CSV 한 쌍을 사용합니다. 변경한 모듈만 재시작하면 됩니다. 실행 상태와 MQTT 연결 표시는 장치 통신 성공을 보장하지 않습니다. 수신 데이터의 품질과 시각을 함께 확인하세요.
3. **모듈 추가**에서 고유 ID와 EXE 또는 .NET DLL을 지정하세요. `modules/CSharpConsoleApp/net9.0/CSharpConsoleApp.exe`처럼 선택한 프로젝트 루트 기준으로 경로를 입력할 수 있습니다. 프로젝트 안의 파일은 폴더명과 ID가 달라도 그 위치에서 실행합니다. 외부 파일을 선택하면 게시 폴더 전체를 `modules/<ID>/`로 복사하므로 신뢰할 수 있는 전용 폴더를 사용하세요. 목록에서 삭제해도 파일은 남습니다. 파일 교체 전에 모듈을 중지하세요.
4. 첫 열을 끌거나 위·아래 화살표로 순서를 바꾸세요. 장비 시작을 누르면 활성 모듈이 목록 위에서 아래로 시작됩니다.

   목록에서 ↑와 ↓로 한 행씩, Page Up과 Page Down으로 한 화면씩 이동합니다. Ctrl 또는 Shift로 여러 행을 선택하세요. 하단 버튼은 선택한 행에만 적용됩니다. 클릭한 순서와 관계없이 목록 순서대로 시작하고 역순으로 중지·리셋합니다. 리셋과 디버깅에는 `ModuleHost` 연동이 필요합니다. 빈 프로젝트로 전환하면 모듈 탐색 여부를 묻습니다. **모듈 탐색**을 누르면 프로젝트의 모듈 폴더를 검색합니다. 취소하면 빈 목록을 유지합니다. 프로젝트를 바꾼 직후 마지막 행을 Shift+클릭하면 첫 행부터 선택됩니다.

런처에서 시작한 프로세스를 모두 중지한 뒤 모듈 활성화, 추가·탐색, 순서 변경, 삭제, 업데이트 및 게이트웨이 설정을 변경하세요. 가동 중에도 검색과 상태 조회, 정지는 가능합니다.

**중지** 옆 화살표를 누르면 **재시작**이 나옵니다. 중지와 재시작 모두 프로젝트, 선택 개수와 모듈 ID를 확인한 뒤 실행하세요. 취소하면 모듈 상태가 유지됩니다.


   런처는 Windows 사용자 세션마다 하나만 실행합니다. 중복 실행 시 안내 후 새 인스턴스만 종료합니다. 트레이에서 기존 창을 열 수 있습니다. 공유메모리 기본 이름은 `reallink2`입니다.

   장비 버튼은 처리 중에 색과 문구가 바뀝니다. 활성 모듈 모두가 정상 가동하면 연두색, 일부 가동 또는 이상 상태면 주황색, 중지 상태면 회색으로 표시합니다. 여러 행을 선택하고 하단 **삭제** 또는 `Delete` 키를 누른 뒤 ID 목록을 확인하세요. 선택한 항목 중 런처에서 실행한 프로세스가 있다면 먼저 중지해야 합니다. 등록만 해제하고 파일은 유지합니다.

5. 프로젝트를 전환하기 전에 런처가 실행한 모듈을 중지하세요. 닫기 버튼은 창을 트레이에 숨깁니다. 트레이의 **종료**를 확인하면 런처가 실행한 프로세스를 역순으로 정리합니다. 외부에서 시작한 프로그램은 그대로 둡니다.

런처로 시작한 모듈을 중지하고 **설정 → 일반 → 프로젝트 모음 폴더**에서 `RealLink1` 등 각 프로젝트의 상위 폴더를 선택하세요.

설치 폴더의 `projects/launcher.json`에 경로를 기억하며 파일은 이동하지 않습니다.

**모듈 탐색 → 전체 선택 / 전체 해제**로 등록할 항목을 고르세요.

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

프로젝트 폴더는 신뢰할 수 있는 운영자에게만 쓰기를 허용하세요. 서버의 SQLite와 로그는 별도 `db/<프로젝트명>/`에 보관합니다.

## 장애가 발생한 순서 확인하기

1. **알람**에서 현재 오류와 경고를 확인합니다. 예를 들어 Vision의 연결이 끊기면 경고가 나타납니다. 수동 연결 앱이 처음 연결을 기다리는 동안에는 경고가 뜨지 않습니다.
2. **확인**을 누르면 확인 시각이 기록됩니다. 모듈의 상태는 그대로입니다. 복구되면 알람이 목록에서 사라지고, 재발하면 횟수가 늘고 다시 미확인 상태가 됩니다.
3. **타임라인**에서 모듈별 상태 막대와 전환 시점을 비교합니다. 휠로 확대하고 좌우로 끌어 이동하세요. **실시간**으로 최근 1분을 봅니다. 점을 선택하고 **로그**를 누르면 해당 모듈의 화면 이력 중 시각이 가장 가까운 로그로 이동합니다. **모듈**을 누르면 해당 행으로 이동합니다. 상태 막대 아래의 숫자는 가까운 시각에 발생한 이벤트 수입니다. 숫자를 누르면 화면이 멈추고, 다시 누를 때마다 다음 이벤트가 시간순으로 표시됩니다. **실시간**을 누르면 최신 시각을 따라갑니다.

카메라 경고가 발생했다면 [브로커의 접속 이력](BROKER.koKR.md#sessions)에서 같은 모듈의 재접속 시각을 비교하세요. 연결이 유지됐다면 촬영 요청과 결과의 `CaptureId`를 대조하세요.

두 탭 모두 별도 창으로 열 수 있습니다. 타임라인은 이 프로젝트를 연 뒤 런처가 관측한 최근 5,000건을 보관합니다. 프로젝트를 바꾸거나 런처를 종료하기 전에 이력을 남기려면 진단 ZIP을 저장하세요.

## 모듈 업데이트와 복원

업데이트 전에는 런처가 시작한 모듈을 모두 중지하세요.

1. 예를 들어 `modules/Vision/Vision.exe`를 중지하고 해당 행 하나를 선택합니다. 하단의 **모듈 업데이트** 아이콘을 누릅니다. 전용 폴더를 사용하는 모듈만 대상입니다. 내장 게이트웨이는 제외됩니다.
2. 신뢰할 수 있는 배포 ZIP을 선택합니다. ZIP을 열면 바로 `Vision.exe`와 필요한 파일이 보여야 합니다. .NET 실행 호스트에는 ZIP을 사용합니다. 단독 실행 파일이나 모듈 DLL은 같은 이름의 파일만 교체할 수도 있습니다.
3. **미리보기**에서 버전과 플랫폼을 확인하세요. 승인하면 기존 폴더가 프로젝트의 `backups/Vision/`에 저장됩니다. ZIP은 폴더 안의 설정 파일도 교체합니다. 모듈은 중지 상태로 남습니다.
4. 되돌릴 때는 같은 화면의 **백업 복원**에서 백업을 선택하고 미리보기 후 승인하세요. 복원 직전 폴더도 백업됩니다.

## 연결 설정과 성능 확인

제목 표시줄에 선택한 프로젝트의 전체 경로를 표시합니다. 브로커 하단에는 TCP와 공유메모리 이름을 표시합니다. QoS는 숫자와 전달 방식을 함께 보여줍니다.

가로로 스크롤해도 순서, 모듈 ID, 실행 상태, MQTT 연결 상태는 왼쪽에 고정됩니다.

접속 설정 옆에서 경고·오류 건수와 가동 시간, 자원 사용량을 확인하세요.

빌드 정보와 파일 경로는 오른쪽에 있습니다.

서버와 런처 모두 왼쪽 위에서 프로젝트를 선택하거나 새로 만들고, 오른쪽 위 톱니바퀴로 설정을 엽니다.

설정 또는 하단 버전과 실행 상태 사이의 스위치에서 테마를 변경합니다.

각 앱은 마지막 테마를 따로 기억합니다.

모듈 하나를 선택하면 최근 경고와 오류가 한 건씩 보입니다. CPU·메모리·네트워크 그래프에 마우스를 올리면 측정 시각과 값이 표시됩니다. 측정값이 없는 구간은 비워 둡니다. 전체 이력은 **로그** 탭에서 확인하세요.

하단 버전에 마우스를 올리면 CPU 모델·물리 코어·논리 프로세서·기준 주파수, 메모리와 프로젝트 드라이브의 전체 및 사용 가능 용량을 확인할 수 있습니다.

트레이 아이콘을 왼쪽 클릭하면 창이 열립니다. 오른쪽 클릭하면 현재 상태를 확인하고 설정·프로젝트 폴더 열기·종료 확인을 선택할 수 있습니다.

**모듈 탐색**을 누르면 선택한 프로젝트의 `modules/` 폴더에서 아직 등록하지 않은 EXE와 .NET 모듈 DLL이 표시됩니다. 경로를 확인한 뒤 신뢰할 프로그램만 선택하고 고유 ID를 지정하세요. 저장한 뒤 별도로 시작합니다. [첫 모듈 만들기](DEMOS.koKR.md#module-template)

탐색 중에도 항목을 선택할 수 있습니다.

전체 선택·해제는 이후에 발견되는 항목에도 적용됩니다.

취소하면 등록 없이 탐색을 중단합니다.

런처는 각 프로그램이 지원하는 명령을 자동으로 확인합니다. `modules/` 바로 아래의 폴더마다 한 행이 표시됩니다. 예를 들어 `Camera/` 안에 `Debug/Camera.exe`와 `Release/Sensor.dll`이 있으면 같은 행에서 경로 하나를 고르세요. **전체 선택**을 눌러도 폴더당 파일 하나만 등록됩니다. 두 프로그램을 모두 실행하려면 `modules/` 아래에 각각 별도 폴더를 만드세요.

런처는 시작·재시작 전에 브로커를 확인합니다. 연결할 수 없으면 전체 요청을 보류하고 실행 중인 모듈을 유지합니다. 표시된 주소에서 브로커를 켠 뒤 **시작** 또는 **장비 시작**을 다시 누르세요. 수동 **Connect** 화면은 따로 선택하면 언제든지 열 수 있습니다.

프로그램 자체 설정을 쓰는 콘솔 데모는 실행 파일 옆의 `mqtt.default.json`으로 런처에 확인할 주소를 알려 줍니다. 코드의 주소를 바꿀 때 이 파일도 맞춰 주세요. 주소를 알리지 않은 사용자 프로그램은 직접 연결을 처리합니다.

모듈 하나를 선택하고 하단의 **모듈 폴더 열기**를 누르면 탐색기에서 실행 파일이 있는 폴더가 열립니다. 독립 실행 중인 모듈은 현재 실행 중인 파일의 위치가 열립니다.

실행 중인 모듈은 연두색입니다.

MQTT 연결은 녹색, 연결 끊김과 브로커 접속 불가는 빨간색입니다.

정상 종료는 회색입니다.

가동 시간은 리셋 후 준비 시간까지 포함하며 종료 시 고정됩니다.

상세 화면에서 시작·종료 일시를 확인하세요.

장비 시작과 중지는 확인 창에서 승인해야 실행됩니다. 시작을 기다리는 동안 진행 표시와 경과 시간이 나타납니다. 다른 행을 선택하거나 로그를 확인할 수 있습니다.

<a id="module-order"></a>

### 모듈 순서 · 진단 ZIP

`Motion`을 `Vision` 위에 놓고 둘 다 활성화하세요. 시작할 때는 Motion이 먼저, 중지할 때는 Vision이 먼저입니다. 재시작은 선택한 모듈을 아래에서 위로 중지한 뒤 위에서 아래로 시작합니다. 순서는 프로젝트의 `modules.json`에 저장됩니다. 장비가 실제로 운전할 준비가 됐는지는 명령을 실행하는 모듈에서 확인하세요.

**진단 ZIP 내보내기**를 누르고 저장 위치를 선택하세요. `report.json`에서 모듈 상태와 종료 코드를 확인하고 `events.jsonl`에서 같은 시각의 로그 본문, 예외와 호출 스택을 찾으세요. `logs/<ID>/`에는 보관 중인 파일 로그와 미니덤프가 포함됩니다. 충돌 당시의 `*.symbols.zip`은 해당 덤프 옆에서 따로 풀어 사용하세요.

`symbols/`에는 내보낼 때 모듈 옆에서 빌드가 일치한 PDB가 들어갑니다. `manifest.json`에서 파일 해시와 누락 사유를 확인하세요. 덤프 수집을 끈 경우나 심벌이 없는 빌드에서는 해당 파일이 빠질 수 있습니다. 외부 전달 전에 로그와 메모리에 민감한 정보가 있는지 확인하세요.

<a id="health"></a>

### 제어 루프가 진행 중인지 확인하기

**루프 상태** 열에서 프로세스 실행과 MQTT 연결 상태에 관계없이 실제 진행 여부를 확인합니다. 호스트에 전달한 모듈로 제어 한 주기를 마칠 때마다 한 번 호출하세요. 첫 호출부터 감시하며 보고가 없는 모듈에는 ‘—’가 표시됩니다.

<a href="https://github.com/user-attachments/assets/bb33c6ff-fd69-47ca-9918-15b63186c46c"><img src="https://github.com/user-attachments/assets/bb33c6ff-fd69-47ca-9918-15b63186c46c" width="830" alt="제어 루프 상태 · Vision"></a>

화면의 `Vision`은 목표가 50 ms인 예입니다. 아래의 5 ms는 예시 값이므로 실제 모듈의 목표 주기를 넣으세요. `ReportCycle`은 실행 간격을 설정하지 않습니다.

모듈을 선택하면 최근 완료 시각, 목표 주기, 보고 간격의 평균·최대, Hz와 메시지가 보입니다. 평균 간격이 목표의 두 배를 초과하거나 신호가 목표 3주기 이상이면서 1초 이상 끊기면 지연입니다. 10주기 이상이면서 3초 이상 끊기면 응답 없음입니다. 런처는 새로 고칠 때 상태를 확인하며 이 신호로 장비를 재시작하지 않습니다.

```csharp
module.ReportCycle(TimeSpan.FromMilliseconds(5), "Inspecting");
```

```c
rl2_module_report_cycle(&module, 5.0, "Inspecting");
```

### 장애가 발생한 모듈 복구

런처가 시작한 프로세스가 비정상 종료되거나 작업 중 예외가 발생하면 해당 행을 한 번 자동 선택합니다.

검색이 그 행을 가릴 때만 검색을 해제합니다.

하단에서 종료 코드와 수집된 예외명·호출 스택을 확인하고 **복사**할 수 있습니다.

공유 전 민감한 정보가 있는지 확인하세요.

정상 종료하거나 사용자가 강제 종료한 경우에는 기존 선택을 유지합니다.

런처는 표준 오류의 처음과 끝을 합쳐 최대 4,096자까지 보관합니다. 예외 정보 없이 종료된 프로세스는 종료 코드만 확인할 수 있습니다.

[![비정상 종료 화면](https://github.com/user-attachments/assets/5d814707-3362-4977-9f4c-f086600131f5)](https://github.com/user-attachments/assets/5d814707-3362-4977-9f4c-f086600131f5)

먼저 진단 내용을 복사하세요.

PID가 남아 있는 작업 오류라면 원인을 해결한 뒤 **리셋 → 시작**을 누르세요.

프로세스가 종료됐다면 **시작**을 누르세요.

자동 재연결은 클라이언트가 실행 중일 때만 동작합니다.

### 브로커 연결과 적용 순서

**설정 → 네트워크 → 런처 전역 MQTT 설정**에서 TCP/IP, 공유메모리, 프로그램 설정 중 하나를 선택하세요.

브로커 IP·포트와 공유메모리 이름은 모두 `projects/launcher.json`에 저장되며 선택한 방식으로만 연결합니다.

같은 PC에서 공유메모리를 쓰려면 브로커와 이름을 맞추세요.

기본 이름은 `reallink2`입니다.

**접속 설정**에서 **자체**는 프로그램이나 게이트웨이 JSON의 설정을 뜻합니다.

**전역**, **프로젝트**, **모듈**은 런처에서 적용한 설정의 출처입니다.

실행 중에는 현재 값, 중지 후에는 다음 시작 값을 표시합니다.

`*`가 보이면 배지에 마우스를 올려 현재 값과 재시작 후 적용될 값을 비교하세요.

새 프로젝트는 전역 설정을 따릅니다.

기존 프로젝트는 상단 **Broker → 런처 전역 기본값**을 선택하세요.

설정은 **모듈·게이트웨이 개별 설정 → 프로젝트 `mqtt.json` → 런처 전역 설정** 순으로 적용합니다.

**프로그램 설정 사용**을 선택하면 코드 또는 게이트웨이 JSON의 값을 사용합니다.

실행 중인 모듈은 재시작해야 변경 사항이 적용됩니다.

Ctrl 또는 Shift로 모듈을 선택하고 하단 톱니바퀴에서 MQTT 설정을 한 번에 변경하세요.

기존 설정이 서로 다르면 공통으로 적용할 방식을 직접 선택해야 합니다.

상세 영역에서 설정 출처와 현재 연결 방식, 재시작 후 적용할 값을 확인할 수 있습니다.

자동 재연결 스위치의 가운데 위치는 프로그램 설정을 따릅니다.

하단 브로커 상태는 선택한 모듈을 따릅니다.

선택이 없으면 프로젝트 기준입니다.

마우스를 올리면 대상이 보입니다.

로컬 TCP 수신 대기와 공유메모리는 클라이언트 생성 없이 확인합니다.

원격 TCP는 클릭해서 확인하세요.

MQTT 연결 여부는 모듈이 보고합니다.

프로그램 설정일 때 로컬 1883은 참고용입니다.

**새로 만들기**에서 빈 프로젝트를 만들거나 기존 프로젝트 폴더를 복사합니다.

모듈 파일과 MQTT 설정, 게이트웨이별 JSON·CSV도 복사되므로 실행 전 클라이언트 ID와 장치 주소를 확인하세요.

행을 끌어 시작 순서를 변경하면 역순으로 종료합니다.

상단 톱니바퀴에서 언어, 테마와 갱신 주기를 바꿉니다.

모듈 ID, 설명, 경로로 검색하세요.

행을 선택하면 최근 60초의 CPU와 실제 메모리 사용량, MQTT 송수신 합계를 표시합니다.

TCP와 로컬 공유메모리(SHM)는 구분하며 장치 쪽 통신량은 제외합니다.

**프로세스 강제 종료**는 이 런처가 시작한 프로세스만 대상으로 하며 확인 절차를 거칩니다.

경고나 오류가 뜬 행을 선택하세요. 아래 상세 창에 줄바꿈이 그대로 보이고 긴 줄은 화면 폭에 맞춰 접힙니다. 스크롤하거나 구분선을 위로 끌어 더 넓게 보세요. **복사**를 누르면 받은 메시지 전체가 복사됩니다.

.NET · `IRealLinkModule.Name` = `IRealLinkModule.Config.ClientId` · `IRealLinkModule.Description` · [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)

<a id="topic-schema"></a>

### 토픽 스키마

프로젝트를 선택하고 **토픽 스키마**를 엽니다.

런처는 `modules.json` 옆에 `topics.csv`를 만듭니다.

`default`의 첫 파일에는 축별 모션, DIO, 센서, 액추에이터, 비전, 레이저 가공, 장비 상태·오류·경고, 레시피, HMI 조작 예제 58개가 들어 있습니다.

다른 신규 프로젝트는 빈 목록으로 시작합니다.

프로젝트를 복사하면 목록도 독립적으로 복사되며 기존 파일은 유지됩니다.

CSV 가져오기와 내보내기의 기본 경로는 현재 프로젝트 폴더입니다.

1. `Ctrl+F`로 토픽, 모듈, 설명 또는 주소를 검색하세요. 행을 추가하거나 복제한 뒤 대소문자를 구분해 정확한 발행 토픽을 적습니다. 여러 구독 모듈은 `;`로 구분하세요.
2. 기능 설명을 적고 `PayloadSpec`에 필드, 자료형, 허용 범위를 기록하세요. 예시 형식은 `JSON`, `Text`, `Number`, `Integer`, `Boolean`, `Hex` 중 선택합니다. Boolean은 `true` 또는 `false`, Hex는 `0A FF`처럼 두 자리씩 입력하세요. 단위와 QoS, Retain 정책도 함께 정합니다.
3. `Ctrl+S`로 저장합니다. CSV 내보내기는 전체 목록을 UTF-8로 저장하며 **CSV 추가**는 새 행을 편집본에 합칩니다. 헤더와 토픽의 고유성을 유지하세요. 외부에서 프로젝트 파일을 수정했다면 편집본을 다른 이름으로 내보낸 뒤 다시 여세요.
4. `default`에서 `D100`을 검색하세요. MELSEC이 `equipment/eq01/state/temperature`를 발행하고 SECS/GEM이 SVID 101로 사용합니다. **열기 또는 추가**로 매핑의 토픽을 가져오거나 **매핑**에서 저장한 스키마를 선택할 수 있습니다. 스키마 이름을 바꿔도 장치 매핑은 그대로 유지됩니다.

저장 시 검색으로 숨긴 행까지 중복과 예시 문법을 확인합니다. `PayloadSpec`은 개발자 간 합의 사항입니다. 저장해도 메시지를 전송하거나 브로커에서 규격을 강제하지 않습니다.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description
equipment/eq01/motion/X/position,Motion,Sequence;HMI,Number,mm,12.5,mm,0,false,X (mm)
```

`topics.csv`와 게이트웨이 CSV에서 행 앞에 `;` 또는 `#`를 쓰면 해당 행을 건너뜁니다. 앞쪽 공백은 허용합니다. 따옴표 안과 값 중간의 기호는 데이터로 읽습니다. 원본에 저장하면 주석 행도 유지합니다.

**시작 ▾ → Visual Studio**

모듈 하나를 선택하세요.

**Visual Studio로 시작**은 새 프로세스를 실행하고 최신 SDK의 `ModuleHost`에서 초기화 직전에 멈춥니다.

**실행 중인 프로세스에 Visual Studio 연결**은 재시작 없이 실행 중인 프로세스에 연결합니다.

일치하는 PDB를 준비하고 사용자 코드에 중단점을 설정한 뒤 F5로 계속하세요.

비정상 종료 시 선택된 행과 로그에서 PID, 종료 코드, 실행 파일 및 수집된 오류 출력을 확인합니다.

하단 CPU·메모리(작업 집합)·TCP 송수신량은 전체 모듈 프로세스의 합계입니다.

TCP 전송률에 마우스를 올리면 공유메모리 전송률도 표시됩니다.

<a id="module-logs"></a>

### 로그

**로그**는 마지막 탭입니다. 로그 레벨에는 모듈 상태와 같은 색을 씁니다. 정보는 녹색, 경고는 주황색, 오류와 치명적 오류는 빨간색입니다.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

**로그** 탭의 **새 창으로 분리**(↗)를 누르면 모듈 목록과 로그를 함께 볼 수 있습니다. **탭으로 복귀** 또는 분리 창의 **×**를 누르면 검색어와 필터를 유지한 채 원래 탭으로 돌아갑니다.

**로그**에서 인스턴스 ID로 필터링하세요.

게이트웨이는 시작·중지(2002·2003), 장치 연결(2004), 품질 이상(2005)과 복구(2006)를 기록합니다.

같은 품질 오류가 계속되면 처음 한 번만 경고합니다.

목록과 상세 화면은 로컬 시각을 표시하고 파일에는 UTC를 기록합니다.

**설정 → 로그**에서 프로젝트 최소 레벨과 모듈별 예외를 정하고 화면 표시와 파일 저장을 따로 켤 수 있습니다.

`logging.json`의 기본값은 Information, 10,000행, 파일당 100 MB, 90일입니다.

런처가 해당 프로젝트를 열고 있으면 브로커가 중지돼도 등록한 로컬 모듈의 로그를 명명된 파이프로 받아 프로젝트의 `logs/<모듈>/*.jsonl`에 기록합니다.

대기열이 가득 차면 일부 기록이 누락될 수 있습니다.

새 로그는 수신 순서대로 맨 아래에 추가됩니다. 기본으로 켜진 **자동 스크롤**을 끄면 새 로그가 들어와도 읽던 위치가 유지됩니다. **일시정지**를 켜면 목록 갱신을 멈추고, 해제하면 그동안 수집한 로그가 표시됩니다.

<a id="log-filter"></a>

**로그 → 전체 모듈**에서 Vision과 Motion을 체크하세요. **선택만 보기**는 두 모듈의 로그만 표시합니다. **전체에서 강조**는 다른 모듈의 로그도 함께 보여 주고 두 모듈의 행에 둥근 테두리를 표시합니다. 모두 해제하면 강조 없이 전체 목록이 보입니다. 두 방식 모두 레벨과 검색어를 함께 적용할 수 있습니다.

<a href="https://github.com/user-attachments/assets/a655b50b-4e30-43ce-b016-15d3e439aca3"><img src="https://github.com/user-attachments/assets/a655b50b-4e30-43ce-b016-15d3e439aca3" width="830" alt="여러 모듈의 로그 강조 · Vision + Motion"></a>

행을 더블클릭하면 해당 모듈로 이동합니다. **내보내기**는 화면에 표시한 목록을 CSV나 JSON으로 저장합니다.

필터와 이력 지우기는 기존 파일에 영향을 주지 않습니다.

#### 모듈 예외를 추적하려면

카메라 A의 42번째 프레임을 읽다 실패한 경우입니다. .NET에서는 `Microsoft.Extensions.Logging`을 가져오고 예외 객체와 값을 함께 넘기세요.

```csharp
try { await ReadFrameAsync("A", 42); }
catch (TimeoutException error)
{
    client.Logger.LogError(error, "프레임 {Frame} 읽기 실패 · 카메라 {CameraId}", 42, "A");
}
```

로그에서 `CameraId` 또는 `Frame`을 검색하세요. 상세 화면과 JSON에서 예외 형식(`ExceptionType`), 호출 스택(`StackTrace`), 메시지 원문(`MessageTemplate`)과 값(`Properties`)을 볼 수 있습니다.

**설정 → 로그 → 비정상 종료 시 미니덤프 저장** (`EnableDumps`) · 프로젝트마다 기본으로 켜져 있습니다. 정상 종료, 사용자가 누른 Kill, 처리하고 계속 실행한 예외에는 덤프를 남기지 않습니다.

1. 비정상 종료 후 로그에서 `AbnormalExit`를 검색해 PID와 종료 코드를 확인하세요. 저장에 성공하면 `DumpPath`, 실패하면 `DumpError`가 표시됩니다.
2. 모듈 하나를 선택하세요. **시작 ▾ → Visual Studio에서 미니덤프 열기…**
3. 현지 시각, PID, 크기를 보고 파일을 선택하세요. 최신 파일이 먼저 표시됩니다. **Visual Studio**를 누르면 모듈을 재실행하지 않고 덤프가 열립니다. 소스 위치를 보려면 해당 빌드와 일치하는 실행 파일과 PDB를 준비하세요.

> `logs/<ID>/crash-*.dmp` · 런처가 실행한 모듈에서 SDK가 종료 전에 알릴 수 있을 때만 저장됩니다. SDK 초기화 전 종료나 강제 종료 시에는 종료 코드만 남을 수 있습니다. 덤프에는 민감한 데이터가 들어갈 수 있습니다. 로그 보관 기간이 적용되며 폴더 접근을 제한하세요.

<a id="gateway-settings"></a>

### 게이트웨이 설정

[GEM300](GATEWAY_GEM300.koKR.md) · 게이트웨이에서 GEM300을 추가하고 Passive HSMS 주소, 레시피 목록, 응답 제한 시간을 지정하세요. 실행 중인 모듈을 선택한 뒤 **HSMS → 작업**을 여세요.

**게이트웨이 → 매핑**

**게이트웨이 → 게이트웨이 추가**에서 종류와 고유 모듈 ID를 지정하고 **기본 제공** 또는 **사용자 EXE**를 선택하세요.

사용자 지정 실행 파일은 해당 종류의 게시된 EXE를 선택합니다.

런처가 첫 번째 인자로 인스턴스 폴더를 전달합니다.

두 탭에서 설정과 토픽을 확인한 다음 저장하세요.

인스턴스마다 `projects/RealLink1/gateways/<ID>/`에 JSON과 CSV를 저장합니다.

프로젝트 루트의 파일은 초기 템플릿입니다.

MQTT 클라이언트 ID, 발행 토픽과 수신 대기 포트를 구분하세요.

수정한 모듈만 재시작하고 PID·MQTT 연결·로그와 실제 장비의 데이터 품질을 각각 확인하세요.

SECS/GEM의 HSMS 타이머, Linktest, 메시지 기록을 설정할 수 있습니다. 실행 중인 SECS/GEM 모듈을 선택해 **HSMS**에서 변수·보고서·알람과 통신 이력을 확인하세요.

**Visual Studio · F5** — [MELSEC](GATEWAY_MELSEC.koKR.md) · [Modbus TCP](GATEWAY_MODBUS.koKR.md) · [OPC UA Client](GATEWAY_OPCUA.koKR.md) · [OPC UA Server](GATEWAY_OPCUASERVER.koKR.md) · [SECS/GEM](GATEWAY_SECSGEM.koKR.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.koKR.md) · [Siemens S7](GATEWAY_S7.koKR.md) · [Omron FINS/TCP](GATEWAY_FINS.koKR.md)

<a id="native-modules"></a>

### 모듈 수명 주기

런처는 등록한 모듈을 한 목록에서 관리합니다. 첫 열의 순번을 끌어 실행 순서를 정하세요.

창이 없는 .NET 앱은 웹 호스트에 `client.ShutdownRequested`를 전달하세요. 데스크톱 앱에는 런처가 창 닫기를 요청합니다.

연결 전에도 모듈 ID는 보입니다. 연결됐는지는 MQTT 열에서 확인하세요.

동시에 연결하는 앱마다 고유한 ID를 사용하세요.

WPF, WinForms, 웹, MFC 데모는 런처에서 시작할 때 등록 ID를 사용합니다.

| 필요한 기능 | .NET · `RealLinkFactory.Create(config)` | C / C++ · `rl2_config` |
| --- | --- | --- |
| MQTT 통신과 로그 | `RealLinkMqttConfig` → `RealLinkMqttClient` | `rl2_mqtt_create` |
| MQTT + 시작·중지·리셋 처리 | `RealLinkModuleConfig` → `RealLinkClient` | `rl2_module_create` |
| Sampled · 위 기능과 로컬 최신 숫자값 | `RealLinkSampledModuleConfig` → `RealLinkSampledClient` | `rl2_module_sampled_create` |

클라이언트 하나로 MQTT 통신과 모듈 명령을 모두 처리합니다.

C와 C++은 `reallink2_c.h` 하나로 같은 UTF-8 C API를 사용합니다.

MSVC는 대상에 맞는 가져오기 라이브러리를 연결하고 C++Builder는 `GetProcAddress`로 함수를 불러옵니다.

시작·중지 콜백을 쓰려면 `rl2_module_host_run`을 호출하세요. 직접 연결할 때는 `rl2_mqtt_connect`를 사용합니다. 모든 작업이 끝나면 `rl2_mqtt_destroy`로 핸들을 해제합니다.

`Warning` 상태에서도 작업은 계속됩니다.

모듈을 선택하면 경고 원문을 읽거나 복사할 수 있습니다. .NET에서는 `WarningMessage`에 경고를 지정하고 원인이 사라지면 `null`로 지우세요.

`Error`는 복구가 필요한 상태입니다.

리셋 전에 `ErrorMessage`와 예외 정보를 확인한 뒤 리셋하고 다시 시작하세요.

C++과 C는 아래 콜백으로 UTF-8 메시지를 전달합니다.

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

처음 시작하기 전에 초기화합니다.

리셋하면 중지 후 상태를 지우고 다시 초기화합니다.

다음 시작까지 `Ready`로 대기합니다.

네이티브 함수는 동기식이므로 호스트는 UI와 별도 스레드에서 실행하고 반환될 때까지 모듈을 유지하세요.

<a id="module-library"></a>

## EXE와 .NET DLL 모듈

EXE는 `Main`에서 `ModuleHost.RunAsync`를 호출합니다. .NET DLL에는 `Main`이 필요 없습니다. 런처가 DLL 인스턴스마다 `ModuleHost.exe`를 하나씩 실행합니다.

[CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs) · [CSharpServiceApp](demos/default/CSharpServiceApp/ServiceModule.cs)

.NET 10 클래스 라이브러리를 AnyCPU 또는 x64로 빌드하세요.

`RealLinkClient`를 상속하는 구체 클래스를 하나만 public으로 공개하고 `RealLinkModuleConfig`를 받는 public 생성자를 작성합니다.

호스트가 등록 ID를 전달하며 자동 재연결은 기본으로 켜집니다.

```csharp
using SpiralLab.RealLink2;

public sealed class EquipmentModule : RealLinkClient
{
    public EquipmentModule(RealLinkModuleConfig config) : base(config) { }
}
```

인자 없는 public 생성자에서 설정을 직접 만들어도 됩니다.

`RealLinkSampledClient`는 이 방식으로 토픽과 `ClientId`를 지정한 `RealLinkSampledModuleConfig`를 전달하세요.

게시 폴더 전체를 배포하세요.

일치하는 PDB를 두고 디버그 시작을 누르면 초기화 전에 멈춥니다.

실행 중인 호스트에도 연결할 수 있습니다.

네이티브 모듈은 EXE로 등록하세요.

## 사용자 모듈 연결

Windows .NET 8~10 프로그램에서 F5, 콘솔, 런처가 같은 진입점을 사용합니다.

런처에 같은 프로젝트와 모듈 ID를 등록하세요.

독립 실행 모듈만 관리하려면 EXE 경로를 비워 두세요.

이 항목은 처음에 일괄 시작에서 제외됩니다.

MQTT 연결만 한 프로그램은 생명주기 제어에 참여하지 않습니다.

```csharp
using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

internal static class Program
{
    private static async Task Main()
    {
        // 직접 실행할 때는 런처에 같은 프로젝트와 모듈 ID를 등록하세요.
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

직접 실행하면 코드 설정을 사용합니다.

런처는 모듈, 프로젝트, 전역 설정 순으로 적용합니다.

프로그램 설정을 선택하면 코드 값을 유지합니다.

TCP와 공유메모리는 자동 재연결 여부도 지정할 수 있습니다.

모듈 이름, MQTT 클라이언트 ID, 로그에 같은 ID를 씁니다. 직접 실행할 때 쓸 ID는 .NET의 `ClientId` 또는 C의 `client_id`에 한 번만 지정하세요. 런처에 `Camera`로 등록하고 실행하면 브로커와 로그에도 `Camera`로 표시됩니다. 동시에 연결할 프로그램마다 서로 다른 ID를 쓰세요.

SDK가 런처 설정을 자동으로 읽습니다. 직접 실행할 때도 같은 Main을 씁니다. 런처에서 시작한 모듈은 중지 버튼으로 종료하세요.

브로커를 켜고 [CSharpConsoleApp](demos/default/CSharpConsoleApp/Program.cs)을 F5로 시작하세요. `equipment/console/sequence/cycleHz`에서 실측한 초당 반복 횟수를 확인할 수 있습니다.

`OnInitializeAsync`와 `OnStartingAsync`에서 시작 전 준비를 마치고 기본 연결 함수를 기다리세요.

반복 작업은 `ExecuteAsync`에서 취소 요청을 처리하고 `finally`에서 장치 자원을 해제하세요.

`IRealLinkModule`은 `InitializeAsync`, `StartAsync`, `StopAsync`, `ResetAsync`, `State`, `ErrorMessage`를 제공합니다.

관리 명령은 같은 사용자 계정의 로컬 명명된 파이프를 사용합니다.

프로세스 종료는 실행 주체인 런처만 요청할 수 있습니다.

독립 실행 모듈의 재시작은 기존 프로세스 안에서 작업을 초기화하고 다시 시작합니다.

응답이 없는 프로세스는 운영자가 확인해야 합니다.

## 게시와 검증

```powershell
dotnet publish demos/default/CSharpConsoleApp -c Release -f net9.0 -o bin/publish/console
```

런처의 `default` 프로젝트에서 `bin/publish/console/CSharpConsoleApp.exe`를 ID `CSharpConsoleApp`으로 추가하세요. 외부 게시 폴더는 프로젝트 안으로 복사됩니다. ID마다 한 개의 인스턴스만 실행하세요.

게이트웨이 파일을 교체하기 전에 모듈을 중지하세요. 설정과 매핑은 프로젝트 폴더에 보관하세요.

## MCP · 이 PC에서 AI 도구로 조회하기

[MCP — AI로 장비 상태 확인하기](MCP.koKR.md)

`http://127.0.0.1:18771/mcp`

현재 프로젝트의 **설정 → MCP**에서 사용을 켜고 토큰을 발급하세요. 지금 복사한 뒤 저장합니다. Streamable HTTP 클라이언트의 요청 헤더에 `Authorization: Bearer <token>`을 설정하세요. 앱마다 별도 토큰을 사용합니다. 30일 후 만료되며 권한을 바꾸면 다시 발급합니다. 폐기도 저장해야 적용됩니다. AI 서비스에 조회 결과가 전달될 수 있습니다. 분리할 수 있는 MCP 탭에서 최근 접근 250건을 확인하세요.

“F01이 왜 늦어졌어?”라고 물어보세요. `launcher_modules`로 실행 상태를, `launcher_metrics`로 자원 사용량을, `launcher_logs`로 관련 로그를 확인합니다. 본문 권한을 켜면 메시지와 호출 스택도 보입니다. `launcher_topics`와 `launcher_gateway_check`는 장치에 연결하지 않고 규약과 매핑을 비교합니다. 제어하려면 허용할 ID를 나열하고 권한을 켭니다. `launcher_plan`의 순서를 확인하고 60초 안에 일회용 번호로 `launcher_execute`를 요청하세요. 런처에서 작업자가 승인해야 실행됩니다.

`launcher_logs · {"ids":["Vision"],"level":"Error","search":"F01"}`
