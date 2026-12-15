# 제3자 소프트웨어 라이선스

[English](THIRDPARTY-LICENSE.md) · [简体中文](THIRDPARTY-LICENSE.zhCN.md) · [日本語](THIRDPARTY-LICENSE.jaJP.md) · [Deutsch](THIRDPARTY-LICENSE.deDE.md) · [Tiếng Việt](THIRDPARTY-LICENSE.viVN.md) · [Español](THIRDPARTY-LICENSE.esES.md)

[RealLink2 소개](README.koKR.md)

RealLink2를 만들 때 사용한 도구입니다.

표에서 도구 이름을 찾고 링크를 누르면 사용 조건을 읽을 수 있습니다.

C용 DLL은 `nlohmann/json`으로 JSON을 검사합니다.

C 앱은 공개 헤더와 플랫폼에 맞는 SDK 파일만 있으면 됩니다.

[![.NET · MQTTnet / C · libmosquitto / Broker · SQLite / Gateway · Secs4Net](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)](https://github.com/user-attachments/assets/96a4d1c2-929d-40bd-bfc9-f4ffc46d5c09)

## 관리형 패키지

<details>
<summary>자세히 알아보기</summary>

[중앙 패키지 관리 파일](Directory.Packages.props)에 직접 참조 버전을 기록합니다. 대상 프레임워크별 실제 참조 버전은 각 프로젝트의 `obj/project.assets.json`에서 확인할 수 있습니다. 아래 표는 라이브러리, 서버, 데모의 의존성을 다룹니다.

</details>

| 구성 요소 | 버전 | 라이선스 및 원문 고지 |
| --- | --- | --- |
| MQTTnet | .NET Framework용 4.3.7.1207, .NET 8·9·10용 5.2.0.1603 | MIT. [MQTTnet 라이선스](https://github.com/dotnet/MQTTnet/blob/master/LICENSE) |
| ModelContextProtocol · ModelContextProtocol.Core · ModelContextProtocol.AspNetCore | 2.2.0 | [Apache-2.0](https://github.com/modelcontextprotocol/csharp-sdk/blob/main/LICENSE) |
| MQTTnet.Server | 5.2.0.1603 | MIT. [패키지 정보와 라이선스](https://www.nuget.org/packages/MQTTnet.Server/5.2.0.1603) |
| Microsoft.Data.Sqlite | 10.0.16 | MIT. [패키지 정보와 라이선스](https://www.nuget.org/packages/Microsoft.Data.Sqlite/10.0.16) |
| SQLitePCLRaw 관리형 공급자 및 번들 | 2.1.14 | Apache-2.0. [SQLitePCLRaw 라이선스](https://github.com/ericsink/SQLitePCL.raw/blob/main/LICENSE.TXT) |
| Microsoft.Extensions 계열, Microsoft.Bcl.AsyncInterfaces, System 런타임 패키지 | Extensions 계열은 10.0.16 또는 11.0.1. 나머지는 대상 프레임워크별로 결정 | MIT. [Microsoft .NET 라이선스와 제3자 고지](https://github.com/dotnet/runtime/blob/main/LICENSE.TXT) |
| Newtonsoft.Json | 13.0.4 | MIT. [Json.NET 라이선스](https://github.com/JamesNK/Newtonsoft.Json/blob/13.0.4/LICENSE.md) |
| Newtonsoft.Json.Schema | 4.0.2 | GNU AGPL 3.0 또는 Newtonsoft의 상용 라이선스. 패키지에 `LICENSE.md`가 포함됩니다. [패키지 정보](https://www.nuget.org/packages/Newtonsoft.Json.Schema/4.0.2) · [Json.NET Schema 라이선스](https://github.com/JamesNK/Newtonsoft.Json.Schema/blob/master/LICENSE.md) |
| CommunityToolkit.Mvvm | 8.4.2 | MIT. [Community Toolkit 라이선스](https://github.com/CommunityToolkit/dotnet/blob/main/License.md) |
| Secs4Net · SECS/GEM 게이트웨이 | .NET 8 / 9 / 10 · 3.1.0 | [MIT](https://www.nuget.org/packages/Secs4Net/3.1.0) |
| Secs4Net | .NET Framework 4.8.1 · 2.4.4 | [MIT](https://www.nuget.org/packages/Secs4Net/2.4.4) |
| Meziantou.Polyfill | .NET Framework 4.8.1 · 1.0.174 | [MIT](https://www.nuget.org/packages/Meziantou.Polyfill/1.0.174) |
| CommunityToolkit.HighPerformance | .NET Framework 4.8.1 · 8.4.0 | [MIT](https://www.nuget.org/packages/CommunityToolkit.HighPerformance/8.4.0) |
| OPC Foundation .NET Standard · OPC UA Client / Server | 1.5.378.196 | [Client](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Client/1.5.378.196/License) · [Server](https://www.nuget.org/packages/OPCFoundation.NetStandard.Opc.Ua.Server/1.5.378.196/License) |

## 네이티브 구성 요소

네이티브 DLL은 저장소에 포함된 소스로 빌드합니다.

소스 준비 스크립트에 원본 해시와 Mosquitto 공용 헤더의 정적 링크 변경 사항을 기록했습니다.

이 빌드는 TCP를 통한 MQTT 통신을 지원합니다.

배포 시 DLL 옆에 생성된 `licenses` 폴더를 함께 포함하세요.

| 구성 요소 | 버전 | 라이선스 및 원문 고지 |
| --- | --- | --- |
| Eclipse Mosquitto | 2.1.4 | EPL-2.0 또는 Eclipse Distribution License 1.0(BSD-3-Clause). [라이선스](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/LICENSE.txt) · [고지](https://github.com/eclipse-mosquitto/mosquitto/blob/v2.1.4/NOTICE.md) |
| JSON for Modern C++ | 3.12.0 | MIT. [nlohmann/json 라이선스](https://github.com/nlohmann/json/blob/v3.12.0/LICENSE.MIT) |
| cJSON | 1.7.19 | MIT. [cJSON 라이선스](https://github.com/DaveGamble/cJSON/blob/v1.7.19/LICENSE) |
| Pthreads4W | 3.0.0 | Apache-2.0. `licenses/pthreads4w` 폴더의 LICENSE, NOTICE, CONTRIBUTORS를 확인하세요. [Pthreads4W 프로젝트](https://sourceforge.net/projects/pthreads4w/) |
| SQLite(`SQLitePCLRaw.lib.e_sqlite3`) | 3.53.3 | 퍼블릭 도메인. [SQLite 저작권 고지](https://sqlite.org/copyright.html) |
| Rockey4ND | Windows x64 | 브로커에만 설치되는 USB 라이선스 확인용 라이브러리입니다. |

빌드 결과물을 재배포할 때는 포함된 구성 요소의 원문 라이선스, 저작권 표시와 적용되는 제3자 고지를 함께 제공합니다. `Newtonsoft.Json.Schema`를 사용하는 배포에는 AGPL 또는 상용 라이선스 조건을 확인하세요.

## 문서용 아이콘

개발자 매뉴얼과 소개 자료에는 Google의 Material Icons를 사용했습니다. [Apache-2.0](https://github.com/labspiral/reallink2/blob/main/docs/MATERIAL-ICONS-LICENSE.txt)
