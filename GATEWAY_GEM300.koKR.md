# GEM300 게이트웨이

[English](GATEWAY_GEM300.md) · **한국어** · [简体中文](GATEWAY_GEM300.zhCN.md) · [日本語](GATEWAY_GEM300.jaJP.md) · [Deutsch](GATEWAY_GEM300.deDE.md) · [Tiếng Việt](GATEWAY_GEM300.viVN.md) · [Español](GATEWAY_GEM300.esES.md)

[Gateway](GATEWAY.koKR.md) · [Launcher](LAUNCHER.koKR.md#gateway-settings) · [MCP](MCP.koKR.md) · [example_gem300_equipment](demos/example_gem300_equipment/example_gem300_equipment.sln)

## 웨이퍼 세 장을 검사하고 제자리에 돌려놓기

1.1.4 SDK로 아래 솔루션을 빌드하고 별도 로컬 브로커를 실행하세요. 런처에서 프로젝트 모음 폴더를 지정하고 `gem300_equipment`를 선택하세요. 모듈을 탐색해서 아래 순서로 등록합니다.

- [gem300](demos/example_gem300_equipment/gem300/Program.cs) → [motion](demos/example_gem300_equipment/motion/Program.cs) / [motion_cpp](demos/example_gem300_equipment/motion_cpp/motion.cpp) → [equipment](demos/example_gem300_equipment/equipment/Program.cs) → [host](demos/example_gem300_equipment/host/Program.cs) → [hmi](demos/example_gem300_equipment/hmi/OperatorWindow.xaml)
- `bin/Debug/projects/` → `gem300_equipment/modules/`
- `127.0.0.1:1883` · HSMS `127.0.0.1:5502` · [topics.csv](demos/example_gem300_equipment/topics.csv)

모션은 C#과 C++ 중 하나만 선택합니다. 예제에는 로컬 5502 포트를 쓰는 게이트웨이가 포함되어 있으므로 추가 등록하지 마세요. HMI에서 아래 버튼을 순서대로 누릅니다. 시작 전 Ready 표시를 확인하세요.

독립 데모도 실행 파일과 Gateway DLL 옆에 `gem300.json`과 `gem300.csv` 한 쌍만 있으면 같은 HSMS 모니터와 읽기 전용 MCP 조회를 사용할 수 있습니다. 프로그램을 옮길 때는 `runtimes` 폴더도 함께 복사하세요.

**Connect → Home → Load → Remote → Prepare → Start → Completed → Release → Unload**

Prepare는 캐리어 ID와 슬롯맵을 대조합니다. INSPECT 레시피로 검사할 공정 작업 PJ01을 만들고 실행 순서를 관리하는 제어 작업 CJ01에 넣습니다. Start의 Accepted는 접수만 뜻합니다. 완료는 장비가 보고한 결과로 확인합니다.

메시지 본문까지 보려면 시험 전에 예제 게이트웨이의 `gem300.json`에서 `TraceMessages`를 `true`로 설정하고 모듈을 다시 시작하세요. 런처의 HSMS 이력에서 Prepare와 Start에 해당하는 요청을 순서대로 확인합니다.

```text
Host             GEM300                   RealLink2
  ├─ S3F17 ──────► FOUP01 + SlotMap  ◄──── gem300/port
  ├─ S16F11 ─────► PJ01 · INSPECT
  ├─ S14F9 ──────► CJ01 · PJ01
  ├─ S16F27 ─────► START ─────────────────► gem300/command
  ◄─ S16F28 ─────┤                  ◄──── gem300/result · Processing
  │              │                  ◄──── gem300/material · Chamber → Carrier
  │              │                  ◄──── gem300/result · Completed
  ├─ S14F1 ──────► PJ01
  ◄─ S14F2 ──────┤ Completed
```

검사 중 Pause와 Resume을 눌러 보세요. 장애를 시험하려면 Alarm을 누른 다음 Clear를 누릅니다. 캐리어와 웨이퍼의 실제 위치를 확인한 후 Remote와 Abort를 선택하세요. 중단된 명령은 자동으로 다시 보내지 않습니다.

## 런처의 내장 게이트웨이 설정

게이트웨이에서 GEM300을 추가하고 Passive HSMS 주소, 레시피 목록, 응답 제한 시간을 지정하세요. 실행 중인 모듈을 선택한 뒤 **HSMS → 작업**을 여세요.

`PJ01`을 검색하면 해당 작업의 슬롯, 챔버에 있는 웨이퍼와 복귀한 웨이퍼가 함께 표시됩니다. 장비와 포트 상태는 검색 중에도 보입니다. **화면 갱신 일시정지**는 모니터 표시만 멈춥니다. 제어 작업을 만들기 전에 최신 포트 보고의 캐리어 ID와 슬롯맵이 검증한 값과 일치하는지 확인하세요.

인스턴스별로 아래 파일을 사용합니다. 원격 작업은 기본적으로 꺼져 있습니다. 장비 제어기가 인터록을 검사하고 통신망이 신뢰할 수 있는 격리 환경일 때만 허용하세요. 설정을 저장한 뒤 해당 모듈을 다시 시작하세요.

예제에 포함된 게이트웨이는 포트 5502를 사용합니다. 아래 내장 게이트웨이 설정은 5002를 사용하므로 예제 설정과 구분하세요.

[gem300.json](gateway/GatewayApp/gem300.json) · [gem300.csv](gateway/GatewayApp/gem300.csv)

```text
projects/RealLink1/gateways/Gem300/
    gem300.json
    gem300.csv
    gem300-state.json
```

```json
{
  "ClientId": "Gem300", "Broker": "127.0.0.1", "BrokerPort": 1883,
  "GemBind": "127.0.0.1", "GemPort": 5002, "DeviceId": 0,
  "AllowRemote": false, "Recipes": "INSPECT",
  "MaxAge": "00:00:10", "CommandTimeout": "00:00:10"
}
```

레시피 ID는 쉼표로 구분합니다. MaxAge는 장비·포트 보고값의 유효 기간입니다. CommandTimeout은 장비가 지령에 응답할 때까지 기다리는 시간입니다. 실제 공정 소요 시간은 별도입니다.

JSON 토픽 여섯 개는 서로 다르게 지정하고 Retain을 끕니다. 위 네 개는 게이트웨이가 받고 아래 두 개는 보냅니다. 결과에는 현재 commandId와 processJobId를 그대로 넣으세요. 한 장씩 Chamber로 이동한 뒤 Carrier로 복귀합니다.

| CSV | MQTT | JSON |
| --- | --- | --- |
| GemInput · Equipment | → `gem300/equipment` | `{"remote":true,"ready":true,"alarm":false}` |
| GemInput · Port | → `gem300/port` | `{"port":1,"carrierId":"FOUP01","slotMap":[1,1,1,0,0],"handoff":"Complete"}` |
| GemInput · Material | → `gem300/material` | `{"commandId":"…","processJobId":"PJ01","slot":1,"location":"Chamber"}` |
| GemInput · Result | → `gem300/result` | `{"commandId":"…","processJobId":"PJ01","state":"Processing"}` |
| GemOutput · Command | ← `gem300/command` | `commandId`, `command`, `controlJobId`, `processJobId`, `recipeId`, `carrierId`, `port`, `slots` |
| GemOutput · State | ← `gem300/state` | `online`, `remote`, `equipmentFresh`, `fresh` (포트), `ready`, `alarm`, `verified`, `recovery`, `jobs`, `reason` |

“복구가 필요한 GEM300 모듈이 있어?”라고 물어보세요. `launcher_gem300`의 `ids`, `limit`으로 허용된 모듈의 상태와 작업 수를 조회합니다. 캐리어 ID, 레시피, 개별 작업은 본문 조회 권한이 필요합니다. 명령은 보낼 수 없습니다.

S14F1로 ControlJob의 `CurrentProcessJob`, `CompletedCount`를 읽으면 진행할 작업과 완료 건수를 알 수 있습니다. ProcessJob의 `ChamberSlot`, `ReturnedSlots`는 챔버에 있는 슬롯과 복귀한 슬롯입니다. Stop·Abort 시 캐리어가 일치하고 장비가 `allReturned=true`로 확인해야 챔버 기록이 비워집니다.

## 시험으로 확인한 범위

포트 1 또는 2에 캐리어 하나를 연결합니다. 슬롯은 최대 25개이며 1은 웨이퍼 있음, 0은 비어 있음을 뜻합니다. 작업은 수동으로 시작합니다. 공정 작업이 여러 개면 앞 작업이 끝난 뒤 Start를 다시 보냅니다. 인계 상태는 장비가 보고하며 E84 전기 신호는 처리하지 않습니다.

| SEMI | HSMS | RealLink2 |
| --- | --- | --- |
| E30 | S1F13, S1F17, S1F15 | Online + Remote · SVID 3003 · CEID 3001 · ALID 3002 |
| E87 | S3F17/18 | Bind → ProceedWithCarrier → CancelCarrier / CancelBind |
| E40 | S16F11/12, S16F5/6, S16F19/20, S16F21/22 | MF 13 · PJ · START / PAUSE / RESUME / STOP / ABORT / CANCEL |
| E94 | S14F9/10, S16F27/28 | CJ · 1 Start / 2 Pause / 3 Resume / 4 Cancel / 6 Stop / 7 Abort |
| E90 | `gem300/material` · S14F1/2 | FOUP01.1 · Carrier → Chamber → Carrier |
| E39 | S14F1/2, S14F11/12 | LoadPort, Carrier, Substrate, ProcessJob, ControlJob · DELETE ProcessJob / ControlJob |

작업 중 응답 지연, 연결 단절 또는 알람이 발생하면 Recovery로 전환됩니다. 재시작하면 저장된 작업을 복원하고 새 센서 보고를 기다립니다. Abort 완료에는 전체 복귀 확인이 필요합니다. 프로젝트를 복사할 때 진행 중인 작업은 복사하지 않습니다. `Stopped / Aborted → allReturned: true`

공개 자료와 모의 호스트로 확인했습니다. SEMI 표준 전체 적합성, 실제 이송 장치와 고객사 호스트 연동은 검증하지 않았습니다. [SEMI GEM300](https://www.semi.org/en/standards-watch-2021Dec/gem300-tutorial-overview) · [SECS-II](https://www.secsgem.net/secs_gem_specification.php)
