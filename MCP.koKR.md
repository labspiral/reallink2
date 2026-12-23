# RealLink2 MCP — AI로 장비 상태 확인하기

[English](MCP.md) · [简体中文](MCP.zhCN.md) · [日本語](MCP.jaJP.md) · [Deutsch](MCP.deDE.md) · [Tiếng Việt](MCP.viVN.md) · [Español](MCP.esES.md)

[README](README.koKR.md) · [Broker](BROKER.koKR.md) · [Launcher](LAUNCHER.koKR.md)

MCP(Model Context Protocol)를 사용하면 같은 PC의 AI 도구에서 브로커의 토픽과 런처의 모듈 로그를 함께 확인할 수 있습니다. 처음에는 조회 권한만 켜세요.

> Vision이 보낸 F01이 늦었어. 최근 수신 시각과 Vision 오류 로그를 대조하고 확인할 수 없는 부분은 따로 알려줘. 모듈 상태는 바꾸지 마.

## 연결할 앱과 기본 주소

| RealLink2 | Streamable HTTP |
| --- | --- |
| Broker | `http://127.0.0.1:18772/mcp` |
| Launcher | `http://127.0.0.1:18771/mcp` |

현재 프로젝트의 **설정 → MCP**에서 사용을 켜고 토큰을 발급하세요. 지금 복사한 뒤 저장합니다. Streamable HTTP 클라이언트의 요청 헤더에 `Authorization: Bearer <token>`을 설정하세요. 앱마다 별도 토큰을 사용합니다. 30일 후 만료되며 권한을 바꾸면 다시 발급합니다. 폐기도 저장해야 적용됩니다. AI 서비스에 조회 결과가 전달될 수 있습니다. 분리할 수 있는 MCP 탭에서 최근 접근 250건을 확인하세요.

## 1. Broker

`equipment/eq01/`을 입력하면 `equipment/eq01/motion/X`가 보이고 `equipment/eq02/motion/X`는 제외됩니다. 비우면 모든 토픽을 조회합니다. 끝에 `/`를 붙이고 `+`와 `#`은 쓰지 마세요. **페이로드 일부 조회**를 켜면 4,096바이트 이하 메시지에서 숫자와 참·거짓 값, `frame`과 `value` 같은 일부 JSON 필드를 볼 수 있습니다. 와치에 추가해도 토픽 값은 바뀌지 않습니다.

“Vision이 F01을 보냈어?”라고 물어보세요. `broker_status`로 가동 상태를, `broker_clients`로 접속을, `broker_topics`와 `broker_traffic`으로 최신 관측값과 이력을, `broker_retained`로 보존값을 확인합니다. 토픽 접두어를 지정하면 전체 접속 목록과 집계를 숨깁니다. 와치 추가는 현장에서 승인합니다. 분리된 `test-` 프로젝트에서 루프백으로 시작하고 `test/` 아래 범위를 허용해야 한 번씩 승인해 JSON 발행·요청을 시험할 수 있습니다. 결과가 불확실하면 자동 재시도하지 마세요.

`test/axis/x`의 구독자를 물어보세요. 아래 검색 조건으로 `broker_topology`를 사용합니다. 토픽 접두어를 제한하면 구독자 ID는 숨겨집니다. 요청과 응답은 `broker_traffic`의 상관 해시로 비교합니다. 오프라인 기록 파일은 로컬에만 남습니다.

`broker_topology` · `{"search":"test/axis/+"}`

[장비 구성도](BROKER.koKR.md#topology) · [조건 캡처와 오프라인 재생](BROKER.koKR.md#trace)

`broker_traffic`

```json
{"search":"equipment/eq01/vision/#","limit":10}
```

“응답이 늦기 전에 재접속한 모듈이 있나요?”라고 물어보세요. `broker_health`로 통신 상태를, `broker_client_timeline`으로 접속 이력을, `broker_transactions`로 응답을, `broker_topology`로 수신 간격을 확인합니다. `broker_explorer`에 `{"path":"motion"}`을 전달하면 바로 아래 토픽 경로와 개수를 볼 수 있습니다.

접두어를 지정하면 전체 통신 상태와 클라이언트 이력 도구를 숨깁니다. 요청과 응답 토픽이 모두 허용 범위 안에 있어야 트랜잭션이 표시됩니다. `broker_topics`와 `broker_retained`는 본문 조회 권한이 있을 때만 허용된 필드를 반환합니다. 이 조회 도구로는 보존값을 지우거나 메시지를 재생할 수 없습니다.

[`broker_transactions`](BROKER.koKR.md#sessions) · `{"search":"motion/x/#","limit":10}`

새 클라이언트에 예전 값이 도착한다면 [보존값 실습](BROKER.koKR.md#retained-example)을 따라 하세요. 삭제하기 전에 `broker_topics`와 `broker_retained`에 각각 `{"topics":["test/fields"]}`를 전달합니다. 첫 번째는 최근 이력에서 관측한 값, 두 번째는 새 구독자에게 전달할 값입니다. 이력이 비어 있어도 보존값이 삭제됐다고 판단할 수 없습니다.

## 2. Launcher

토픽을 먼저 찾고 해당 시각의 로그를 대조하세요. 모듈 ID만으로 수신을 확정할 수 없습니다. 로그 본문 검색은 해당 권한을 켜야 합니다.

`launcher_logs`

```json
{"ids":["Vision"],"level":"Error","search":"F01","limit":10}
```

“F01이 왜 늦어졌어?”라고 물어보세요. `launcher_modules`로 실행 상태를, `launcher_metrics`로 자원 사용량을, `launcher_logs`로 관련 로그를 확인합니다. 본문 권한을 켜면 메시지와 호출 스택도 보입니다. `launcher_topics`와 `launcher_gateway_check`는 장치에 연결하지 않고 규약과 매핑을 비교합니다. 제어하려면 허용할 ID를 나열하고 권한을 켭니다. `launcher_plan`의 순서를 확인하고 60초 안에 일회용 번호로 `launcher_execute`를 요청하세요. 런처에서 작업자가 승인해야 실행됩니다.

`launcher_gateway_check`에서 `expectsReply`는 제어기 응답이 필요한 요청인지, `elementCount`는 설정된 값의 개수를 나타냅니다. 매핑만 읽으며 장비에 명령을 보내지 않습니다.

“복구가 필요한 GEM300 모듈이 있어?”라고 물어보세요. `launcher_gem300`의 `ids`, `limit`으로 허용된 모듈의 상태와 작업 수를 조회합니다. 캐리어 ID, 레시피, 개별 작업은 본문 조회 권한이 필요합니다. 명령은 보낼 수 없습니다. `equipmentFresh`와 `portFresh`는 각각 장비와 포트 보고의 유효 여부입니다. `equipmentFresh` 값이 없으면 게이트웨이에서 유효 여부를 제공하지 않은 것입니다. [GEM300](GATEWAY_GEM300.koKR.md)

`launcher_modules`는 허용된 모듈을 목록 순서대로 보여 줍니다. `Order`는 행 번호, `scheduled`는 장비 시작 대상 여부, `Health`는 제어 루프 상태입니다. `launcher_plan`은 지정한 ID만 목록 순서로 시작하고 역순으로 중지·리셋합니다.

진단 ZIP과 심벌은 런처에서만 내보냅니다. MCP로 내려받을 수 없습니다.

[모듈 순서 · 진단 ZIP](LAUNCHER.koKR.md#module-order) · [제어 루프 상태](LAUNCHER.koKR.md#health) · [여러 모듈의 로그 강조](LAUNCHER.koKR.md#log-filter)

“Vision의 현재 경고와 그 직전 상태를 보여 주세요.” `launcher_alarms`는 현재 알람과 확인 시각을, `launcher_timeline`은 최근 전환을 최신순으로 보여 줍니다. 두 도구 모두 허용한 모듈만 조회하며 메시지는 본문 권한이 있어야 보입니다. 타임라인은 `since`에 ISO 8601 시각을 지정할 수 있습니다. 알람 확인과 업데이트·복원은 런처에서만 합니다.

## 접속 문제 해결

401이면 앱·프로젝트와 토큰 만료 여부를 확인하세요. 도구가 보이지 않으면 권한과 접두어를 확인한 뒤 다시 연결하세요. 실제 토큰을 질문이나 소스 코드에 넣지 마세요.
