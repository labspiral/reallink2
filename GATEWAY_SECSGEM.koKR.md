# SECS/GEM 게이트웨이 · SecsGemGatewayApp

[English](GATEWAY_SECSGEM.md) · **한국어** · [简体中文](GATEWAY_SECSGEM.zhCN.md) · [日本語](GATEWAY_SECSGEM.jaJP.md) · [Deutsch](GATEWAY_SECSGEM.deDE.md) · [Tiếng Việt](GATEWAY_SECSGEM.viVN.md) · [Español](GATEWAY_SECSGEM.esES.md)

[게이트웨이 개요](LAUNCHER.koKR.md#gateway-settings) · [CSV](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.csv) · [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

[GEM300](GATEWAY_GEM300.koKR.md) · 웨이퍼 세 장이 검사실에 들어가 원래 슬롯으로 돌아오는 과정을 확인합니다.

MQTT → SecsGemGatewayApp → HSMS-SS (수동 대기) → 호스트

[![equipment/eq01/state/temperature → SVID 101 → S1F3 / S1F4](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)](https://github.com/user-attachments/assets/76cdfc39-3dac-46c6-87b9-50147f099d77)

## 처음이라면 여기부터

RealLink2 브로커를 시작합니다. 브로커가 앱 사이에서 메시지를 전달합니다.

> 연결 없이 파일만 확인하려면 `--check`를 쓰세요. 실행 전 시험 장치 주소를 확인하세요.

게이트웨이는 호스트가 접속하기를 기다립니다. 시험 호스트를 연결하고 보존을 끈 뒤 `equipment/eq01/state/temperature`에 `25.3`을 발행하세요. 호스트에서 `S1F3`로 상태 번호 `101`을 물어보세요. `S1F4` 응답에서 `25.3`을 확인합니다.

SVID는 상태값 번호, CEID는 사건 번호입니다. RPTID는 사건과 함께 보낼 값 묶음의 번호입니다. ALID는 알람 번호입니다.

## 프로젝트 설정

1. RealLink2 Launcher에서 프로젝트를 선택하고 **게이트웨이 → SECS/GEM → 매핑** 메뉴를 여세요. 매핑이 비어 있으면 **예제 매핑 넣기**를 누르세요. 주소와 토픽을 확인하고 인스턴스 폴더에 `secsgem.csv` 파일을 저장하세요.
2. [secsgem.json](https://github.com/labspiral/reallink2/blob/main/gateway/GatewayApp/secsgem.json)에서 MQTT 브로커 설정과 `GemBind`, `GemPort`, `DeviceId`, `MaxAge` 항목을 확인하세요.
3. HSMS-SS 장비는 수동 모드로 `GemBind:GemPort`(예제 `127.0.0.1:5001`)에서 접속을 기다립니다. 양쪽 DeviceId를 맞추세요. MQTT 시험 전에 호스트가 먼저 접속해 S1F13과 S1F17을 순서대로 보냅니다.

`--check`로 파일을 먼저 검사하세요. 두 번째 명령은 시험 장치에 연결합니다. 런처에 등록한 모듈은 런처에서 시작하고 중지하세요.

```powershell
$project = "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\launcher\projects\RealLink1\gateways\SecsGem"
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project" --check
dotnet run -f net9.0 --project gateway/SecsGemGatewayApp -- "$project"
```

## HSMS 타이머와 모니터

런처의 **게이트웨이 → SECS/GEM**에서 밀리초로 입력하고 저장 후 모듈을 다시 시작하세요.

`secsgem.json`은 `TimeSpan` 형식입니다.

T5는 Active 호스트의 재접속 대기이므로 Passive 장비에서 설정하지 않습니다.

| secsgem.json | ms | HSMS-SS |
|---|---:|---|
| `T3` | 45000 | 장비가 보낸 보고의 응답 대기. 만료 시 다음 보고로 진행 |
| `T6` | 5000 | Linktest 응답 대기 |
| `T7` | 10000 | 접속 후 Select 대기 |
| `T8` | 5000 | 수신 중인 프레임의 바이트 간격 |
| `LinkTestInterval` | 60000 | 주기적 Linktest 전송 간격 |

`LinkTestEnabled`와 `TraceMessages`는 기본으로 꺼져 있습니다. T6·T7·T8 만료 시 해당 연결을 닫고 다음 호스트를 기다립니다. HSMS 프레임은 길이 필드를 제외하고 최대 2 MiB입니다.

런처에서 SECS/GEM 모듈 하나를 선택하고 **HSMS**를 누르세요.

SVID·ECID의 현재 값과 단위, ALID 상태, CEID와 RPTID 연결, 보고서의 VID와 값을 확인할 수 있습니다.

`—`는 값이 없거나 유효하지 않음을 뜻합니다.

DVID는 해당 이벤트의 S6F11에서만 확인하세요.

**HSMS / SECS-II 메시지 기록**을 켜면 송수신 방향, 시스템 바이트, SxFy, W 비트와 형식별 값을 출력합니다.

ID·토픽·SxFy로 검색하거나 표시를 일시정지할 수 있습니다.

최근 200건을 메모리에 보관하며 긴 항목은 축약하고 S7F3·S7F6의 본문은 숨깁니다.

다른 메시지에는 장비 데이터가 포함될 수 있습니다.

```text
RX D=0 0x00000003 S1F3 W <L[1] <U4[1] 101>>
TX D=0 0x00000003 S1F4 <L[1] <F8[1] 25.3>>
```

## MQTT 토픽

RealLink2 브로커에서 **새 클라이언트 → 연결**을 누르세요.

**발행 토픽**에 정확한 토픽을 입력하고 QoS 1을 선택한 뒤 **보존**을 끄고 **발행**을 누릅니다.

SVID 101에는 JSON 숫자 `25.3`, CEID 1001에는 따옴표 없는 텍스트 `PASS`를 사용하세요.

MELSEC가 이미 D100을 같은 토픽에 발행한다면 해당 상태 JSON을 그대로 읽으므로 온도 발행은 생략하세요.

| 발행 토픽 | 페이로드 | 호스트 응답 |
| --- | --- | --- |
| `equipment/eq01/state/temperature` | JSON `25.3` | S1F3 → S1F4 · SVID 101 = 25.3 |
| `equipment/eq01/event/inspection-completed` | 텍스트 `PASS` | S6F11 → S6F12 · CEID 1001 |
| `equipment/eq01/alarm/over-temperature` | JSON `true` → `false` | S5F1 → S5F2 · ALID 202 |
| `equipment/eq01/object/carrier/FOUP01` | JSON `{"SlotMap":[1,0,1]}` | S14F1 → S14F2 · Carrier / FOUP01 |
| `equipment/eq01/object/processjob/PJ01` | JSON `{"PRState":3}` | S16F19 → S16F20 · PJ01 |

MaxAge 이내에 SVID 101을 조회하세요. `equipment/eq01/#`에서 수신한 메시지로는 MQTT 전달만 확인할 수 있습니다. 호스트가 S6F12로 승인하면 게이트웨이 로그에 `CEID 1001: accepted`가 표시됩니다.

### C#에서 이벤트 발행하기 · PublishAsync

.NET 10 콘솔 앱에 `SpiralLab.RealLink2` NuGet 패키지를 추가하세요. 예제는 `127.0.0.1:1883`에 연결합니다.

```csharp
using System;
using System.Threading;
using SpiralLab.RealLink2;

using var client = RealLinkFactory.Create(new RealLinkModuleConfig { ClientId = "guide-secsgem" });
using var timeout = new CancellationTokenSource(TimeSpan.FromSeconds(10));
await client.ConnectAsync(timeout.Token);
const QualityOfServiceLevels qos = QualityOfServiceLevels.AtLeastOnce;
await client.PublishAsync("equipment/eq01/state/temperature", 25.3,
    qos, isRetain: false, cancellationToken: timeout.Token);
await client.PublishAsync("equipment/eq01/event/inspection-completed", "PASS",
    qos, isRetain: false, cancellationToken: timeout.Token);
```

## 보고와 제한 사항

| 메시지 | 동작 |
| --- | --- |
| S1F1/13/15/17 | 식별, 통신 수립, 오프라인·온라인 전환 |
| S1F3/11, S2F17 | 요청 순서대로 값 조회, SVID 이름·단위와 UTC 시각 조회 |
| S2F33/35/37 | 보고서 정의, CEID 연결, 통지 설정·해제 |
| S6F11/12 | 이벤트 도착 시점의 값을 보고하고 승인 대기 |
| S6F15/16, S6F19/20 | 통지가 꺼져 있어도 CEID 또는 RPTID로 조회 |
| S5F1/2, S5F3/5/7 | 알람 발생·해제, 통지 설정, 전체·활성화된 알람 목록 조회 |
| S14F1/2 | 범위와 필터를 비우고 ASCII 유형·ID·속성명으로 조회 |
| S16F19/20 | PRState가 0~255인 최신 ProcessJob 목록 조회 |

초기에는 이벤트 문자열을 보고합니다.

S2F33으로 보고서 41에 VID 101을 등록하고 S2F35로 CEID 1001에 연결한 뒤 S2F37로 통지를 켜세요.

다시 `PASS`를 발행하면 이벤트 도착 시점의 온도가 보고됩니다.

동적 설정에서 연결이 없는 이벤트는 보고서 목록이 비어 있습니다.

잘못된 일괄 요청은 기존 설정을 유지합니다.

아래 토픽 앞에 `equipment/eq01/`을 붙이세요.

메시지마다 객체 전체를 교체합니다.

ASCII 문자열, 유한한 숫자, Boolean, 1차원 배열을 사용하세요.

객체와 SVID는 MaxAge 안에 갱신합니다.

미수신·만료·불량 SVID는 빈 목록으로 응답합니다.

알람은 Boolean 상태가 바뀔 때만 보고합니다.

| 토픽 뒷부분 | JSON |
| --- | --- |
| state/temperature | `{"value":25.3,"quality":"Good"}` |
| alarm/over-temperature | `true` → `false` |
| object/carrier/FOUP01 | `{"CarrierID":"FOUP01","SlotMap":[1,0,1]}` |
| object/loadport/LP1 | `{"CarrierID":"FOUP01","Occupied":true}` |
| object/substrate/W01 | `{"Location":"LP1","Slot":1}` |
| object/processjob/PJ01 | `{"PRState":3,"Recipe":"R1"}` |
| object/controljob/CJ01 | `{"ProcessJobs":["PJ01"]}` |

ID는 0~4294967295 범위의 정수입니다.

보고서 정의는 총 256개, 이벤트별 보고서 32개와 값 128개, 전송 대기열은 256건까지 지원합니다.

재시작하면 정의가 초기화됩니다.

S2F43으로 전송 보류를 설정하면 오프라인 중 발생한 S5F1과 S6F11을 메모리에 최대 128건 보관합니다.

프로세스 종료 전에 S6F23으로 재전송을 요청하세요.

객체 속성은 프로젝트별 예시입니다.

캐리어 검증, 작업 생성, 웨이퍼 추적이 필요하면 [GEM300](GATEWAY_GEM300.koKR.md)을 선택하세요. 레시피 실행 여부는 장비 제어기가 결정합니다.

사용자 정의 데모에서 처리하는 원격 명령은 진단용 `DEMO_LOG`뿐입니다. `START`는 [GEM 장비 예제](DEMOS.koKR.md#gem-start)에서 시험하세요.

모의 호스트 · [SEMI E30](https://store-us.semi.org/products/e03000-semi-e30-specification-for-the-generic-model-for-communications-and-control-of-manufacturing-equipment-gem) · [GEM300](https://kontron-ais.com/en/resources/semi-standards/gem300) · [SECS-II](https://secsgem.readthedocs.io/en/latest/reference/secs/functions.html) · [PRGetAllJobs](https://www.secsgem.net/secs_gem_specification.php)

## secsgem.csv

```csv
Adapter,Address,Type,Topic,Scale,Offset,Unit
Svid,101,Double,equipment/eq01/state/temperature,,,C
Svid,102,UInt32,equipment/eq01/state/count,,,pcs
Svid,103,Boolean,equipment/eq01/state/ready,,,
Svid,104,Double,equipment/eq01/state/pressure,,,bar
Svid,105,Ascii,equipment/eq01/state/lotId,,,
Svid,106,Double,equipment/eq01/state/flow,,,L/min
Svid,107,Int32,equipment/eq01/state/encoder,,,pulse
Ecid,401,Double,equipment/eq01/constant/temperatureLimit,,,C
Dvid,301,Ascii,equipment/eq01/event/inspection-completed,,,
Dvid,302,UInt32,equipment/eq01/event/inspection-completed,,,pcs
Event,1001,Ascii,equipment/eq01/event/inspection-completed,,,
Event,1002,Ascii,equipment/eq01/event/carrier-arrived,,,
Event,1003,Ascii,equipment/eq01/event/substrate-moved,,,
Event,1004,Ascii,equipment/eq01/event/process-job-completed,,,
Event,1005,Ascii,equipment/eq01/event/control-job-completed,,,
Alarm,201,Boolean,equipment/eq01/alarm/vacuum,,,
Alarm,202,Boolean,equipment/eq01/alarm/over-temperature,,,
Object,Carrier:FOUP01,Json,equipment/eq01/object/carrier/FOUP01,,,
Object,LoadPort:LP1,Json,equipment/eq01/object/loadport/LP1,,,
Object,Substrate:W01,Json,equipment/eq01/object/substrate/W01,,,
Object,ProcessJob:PJ01,Json,equipment/eq01/object/processjob/PJ01,,,
Object,ControlJob:CJ01,Json,equipment/eq01/object/controljob/CJ01,,,
```

## SEMI E30

장비는 수동 모드로 호스트의 연결을 기다립니다.

호스트에서 S1F13으로 통신을 확립하고 S1F17로 온라인 상태로 전환하세요.

S2F23으로 SVID 101의 주기 수집을 시작하면 호스트는 S6F1에 S6F2로 응답합니다.

이벤트 보고 S6F11에는 S6F12로 응답합니다.

오프라인 보고는 메모리에만 보관합니다.

일부 모의 시험만 마쳤으며 E30 적합성은 확인되지 않았습니다.

이벤트 보고는 S2F33으로 보고서를 정의하고 S2F35로 CEID에 연결한 뒤 S2F37로 활성화합니다.

S6F11의 값을 이벤트 발생 시점의 값과 대조하세요.

프로세스 종료 시 오프라인 보고는 사라집니다.

[Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)

| SECS-II | RealLink2 |
| --- | --- |
| S2F23/24 → S6F1/2 | TRID · SVID · 100 ms … |
| S2F29/30 | ECID → ECNAME, UNITS |
| S2F31/32 | `AllowClockSet` · UTC |
| S2F45/46, S2F47/48 | Double · `LimitEventId` |
| S2F43/44 → S6F23/24 | S5F1, S6F11 · RAM × 128 |
| S7F1/3/5/17/19 | `AllowProgramTransfer` · RAM × 16 · 1 MiB |
| S2F41/42, S10F3/4 | `HandleGemRequestAsync` · DEMO_LOG |

## SECS/GEM · CEID 1001

이벤트 1001은 판정과 수량을 한 메시지로 받습니다.

VID 101, 301, 302, 401로 보고서 41을 정의하고 1001에 연결한 뒤 이벤트를 활성화하세요.

누락된 데이터는 빈 값으로 남습니다.

장비 상수는 기본적으로 읽기 전용입니다. Constants 경로를 추가하면 장비 제어기에 변경을 요청할 수 있습니다.

| ID | SECS-II | MQTT / JSON |
| --- | --- | --- |
| SVID 101 | S1F3 → S1F4 | `equipment/eq01/state/temperature` → 25.3 |
| ECID 401 | S2F13 → S2F14 | `equipment/eq01/constant/temperatureLimit` → ECVAL 38.5 |
| DVID 301, 302 | S1F21 → S1F22 | DVVAL `"PASS"`, 7 |
| CEID 1001 | S1F23 → S1F24 | `equipment/eq01/event/inspection-completed` |
| RPTID 41 | S2F33 → S2F35 → S2F37 | S6F11 → S6F12 |
| ALID 201 | S5F1 → S5F2 | `equipment/eq01/alarm/vacuum` → true / false |

```json
{"data":{"301":"PASS","302":7}}
```

## START 허용 여부를 제어기에서 판단하기

격리된 시험 프로젝트의 `secsgem.csv`에 아래 행을 추가하세요. 처음에는 위 세 줄만 사용해도 됩니다. Constants를 사용할 때는 ECID 401 행을 유지하세요. 요청 토픽마다 한 모듈만 응답하게 합니다. 명령을 하나라도 등록하면 목록에 없는 명령은 사용자 처리기로 넘기지 않고 거부합니다.

```csv
GemInput,Equipment,Json,cell/equipment,,,
GemOutput,State,Json,cell/gem,,,
GemCommand,START,Json,cell/start,,,
GemService,Constants,Json,cell/constants,,,
GemService,Terminal,Json,cell/terminal,,,
```

S1F13과 S1F17을 마친 뒤 `MaxAge`보다 짧은 간격으로 아래 상태를 `cell/equipment`에 보존 없이 발행하세요. `cell/gem`에서 `online`, `remote`, `equipmentFresh`를 확인하세요. 먼저 `remote=false`로 시험하면 START는 제어기에 전달되지 않고 HCACK 2로 거부됩니다.

```json
{"remote":true,"ready":true,"alarm":false,"processing":"Ready"}
```

원격 허용 후 S2F41로 START를 요청하세요. 제어기는 인터록을 검사하고 원래 요청에 `ReplyAsync`로 답합니다. 받은 `commandId`를 그대로 돌려주세요. HCACK 4는 접수됐다는 뜻입니다. 완료는 별도 이벤트로 보고합니다. ID가 다르거나 T3의 절반(최대 5초) 안에 답이 없으면 코드 2를 반환합니다. 자동 재전송하지 않으므로 다시 시도하기 전에 장비 상태를 확인하세요.

| HSMS | RealLink2 | `RequestAsync` | `ReplyAsync` |
| --- | --- | --- | --- |
| S2F41/42 | `cell/start` | `{"commandId":"abc","command":"START","parameters":{"X":42}}` | `{"commandId":"abc","hcack":4}` |
| S2F15/16 | `cell/constants` | `{"commandId":"abc","values":{"401":65}}` | `{"commandId":"abc","eac":0}` |
| S10F3/4, S10F5/6 | `cell/terminal` | `{"commandId":"abc","tid":3,"lines":["A","B"]}` | `{"commandId":"abc","ackc10":0}` |

Constants는 Remote에서만 허용합니다. 모든 변경을 한 번에 적용하고 실제 ECVAL을 원래 토픽에 발행하세요. Terminal은 Online에서 HMI로 한 줄 또는 여러 줄을 보냅니다. 실제로 적용하거나 표시한 뒤에만 0으로 답하세요. 예시의 `abc`는 받은 ID로 바꿉니다.

HSMS는 Passive로 유지됩니다. `InitiateCommunication`을 켜면 Select 후 장비가 S1F13을 보냅니다. `PersistReports`는 S2F33/35/37 설정을 `secsgem-reports.json`에 저장합니다. 장비 ID나 변수·이벤트 매핑이 바뀌면 기존 파일을 백업해 다른 곳으로 옮긴 뒤 다시 정의하세요. S6F17/21은 값과 ID를 함께 조회합니다. S9F1/3/5/7/9는 각각 장비 ID, 스트림, 함수, 데이터, 시간 초과 오류를 알립니다. 현장 적용 전에 대상 호스트에서 확인하세요.

[SECS-II](https://secsgem.net/secs_gem_specification.php) · [HCACK, EAC, ACKC10](https://secsgem.readthedocs.io/en/latest/reference/secs/data_items.html)

## Visual Studio에서 데모 수정하기

F5로 실행하면 로컬 JSON과 CSV를 사용해 게이트웨이 모듈이 시작됩니다.

먼저 접속 주소를 확인하세요.

연결 없이 설정만 검사하려면 `--check`를 지정합니다.

장비에 맞게 [Program.cs](https://github.com/labspiral/reallink2/blob/main/gateway/SecsGemGatewayApp/Program.cs)의 `EquipmentBehavior` 클래스를 수정하세요.

[reallink2.sln](https://github.com/labspiral/reallink2/blob/main/reallink2.sln) · NuGet `SpiralLab.RealLink2.Gateway` · `EquipmentBehavior.NormalizeInput`
