# RealLink2 history

[한국어](HISTORY.koKR.md) · [简体中文](HISTORY.zhCN.md) · [日本語](HISTORY.jaJP.md) · [Deutsch](HISTORY.deDE.md) · [Tiếng Việt](HISTORY.viVN.md) · [Español](HISTORY.esES.md)

[README](README.md)

## v1.0.8 (2026.12.18)

- Broker shows live module routes, saves layouts per project and opens topology and trace in separate windows.
- Launcher starts all enabled modules in dependency order and exports logs, minidumps and symbols in a diagnostic ZIP.
- The .NET client includes MQTTnet. Rebuild apps with the RealLink2 QoS, message and event types.

## v1.0.7 (2026.12.17)

- Broker records messages, captures trigger events and replays recordings offline.

## v1.0.6 (2026.12.17)

- Broker shows equipment topology and traces messages between modules.

## v1.0.5 (2026.12.17)

- Launcher starts modules in dependency order, saves startup profiles and exports diagnostic reports.

## v1.0.4 (2026.12.17)

- Broker adds trend charts and topic diagnostics. Launcher monitors control loop health.
- Removed Hide selected. Clear the search to see all topics again.
- Launcher appends new logs at the bottom. Choose auto-scroll, filter by multiple modules or highlight them in the full list.

## v1.0.3 (2026.12.16)

- Launcher checks the broker before startup and handles immediate stops. Broker and Launcher share a clearer row selection style.
- All equipment demos offer C# and C++ motion. The GEM screen shows communication, control and processing states.

## v1.0.2 (2026.12.16)

- The desktop demos now use separate topics for motion commands, state, position and results.

## v1.0.1 (2026.12.15)

- Fixed a crash when starting modules from Launcher while the broker is offline.
- Detect modules now lists one row per module folder. Choose one executable or .NET module DLL from that folder or its subfolders.

## v1.0.0 (2026.12.15)

- Initial release
