# Run the RealLink2 MQTT broker

[한국어](BROKER.koKR.md) · [简体中文](BROKER.zhCN.md) · [日本語](BROKER.jaJP.md) · [Deutsch](BROKER.deDE.md) · [Tiếng Việt](BROKER.viVN.md) · [Español](BROKER.esES.md)

[README](README.md) · [Quick start](README.md#quick-start) · [Launcher](LAUNCHER.md) · [Demos](DEMOS.md)

RealLink2 Broker (`SpiralLab.RealLink2.Broker`) routes MQTT messages and stores retained values. Manage modules and gateway mappings in [Launcher](LAUNCHER.md).

The **Topics** tab is visible even before you create a test client.

## Install and start the broker

Download the Windows x64 installer for RealLink2 Broker and Launcher from [GitHub Releases](https://github.com/labspiral/reallink2/releases).

Server and Launcher are both selected by default.

Clear either box to install only the other component.

Install the .NET 10 Desktop Runtime and ASP.NET Core 10 Runtime (x64) first.

Use an isolated test network because the broker allows anonymous, unencrypted TCP connections.

Open **RealLink2 Broker** from the desktop or the Windows Start menu. For the default installation path, you can also run this command.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\broker\SpiralLab.RealLink2.Broker.exe"
```

1. Select a **Project** and click **Start broker**. The default address is `127.0.0.1:1883`.
2. Run the quick start. Select `equipment/axis/0/speed` in **Topics** to see `12.5` in **Payload**.
3. Closing the window keeps the broker running in the tray. Hover for status and client count or click to reopen. To stop the server, right-click the tray icon, choose **Exit** and confirm **Exit server**. **Cancel** keeps clients connected.

<a href="https://github.com/user-attachments/assets/6dd1e302-1ea3-4aae-89a9-fee0dfa146ef"><img src="https://github.com/user-attachments/assets/6dd1e302-1ea3-4aae-89a9-fee0dfa146ef" width="760" alt="Trend chart and topic diagnostics"></a>

## Broker license and evaluation

If you already have a valid SpiralLab.Sirius3 license key, you can use RealLink2 Broker free of charge. No additional purchase is required.

[Full broker license agreement](LICENSE.md)

Only the broker checks the USB license key. With a valid key the broker runs without a time limit. Without a key, a dialog announces the 30-minute evaluation. The status bar shows the remaining time. Changing projects or restarting the listener does not reset the timer. When time runs out, the broker stops communication, shows a warning and exits within 10 seconds, even in the tray.

## Try it without writing code

A camera checks a part at station A. The screen should show that it passed.

The **topic** is the name both apps agree on. Send to `demo/result` and listen on that same name.

The **payload** is what you send. JSON gives each value a name. `station` tells us where. `ok` is `true` for a pass and `false` for a failure.

```json
{"station":"A","ok":true}
```

1. Open a test client and connect it. Subscribe to `demo/result`. This tells the broker which messages to send you.
2. Open a second client with a different ID. Connect, choose JSON and publish the value above to `demo/result`. Leave Retain off.
3. The first client should show `A` and `true`. Change `true` to `false` and send again. Check the new result.

QoS 1 asks the broker to acknowledge receipt. A message may arrive twice. Retain 0 tells the broker to skip saving this message for future subscribers.

> No message? Check the address, port and exact topic name. Subscribe first, then send again. With Retain off, a new subscriber misses earlier messages.

[.NET / Native C API](API.md)

## What do the buttons do?

Hover over an icon to see its action. The gear opens **Settings**. In the payload editor, the disk saves a payload and the clock recalls the last message sent.

| Control | What it does |
| --- | --- |
| **Search** | Combine name fragments and MQTT filters, such as `motor OR line/+/state OR vision/#`. Use `+` for one level, `#` for all remaining levels and `OR` or `\|` for alternatives. |
| **Topics** | Changed values are highlighted. Click a header to sort or drag its edge to resize. |
| **Clear history** | Clear the monitor history. Keep the watch list and retained values. |
| **Payload** · **Traffic** | Compare raw data with formatted JSON or search recent publishes. **Pause** freezes only the display. |
| **Status bar** | Toggle the client list or light/dark theme. Selection and recent changes have distinct colors. Check the server version here or in the tray menu. Drag the splitters to resize panels. |

**Inspect long payloads.** View the original text and formatted JSON side by side in a monospaced font, or select **Raw** or **JSON** alone.

**Expand** opens a stable snapshot.

Use **Ctrl+F** to search, **F3** for the next match and **Wrap** to toggle line wrapping.

Double-click a **Traffic** or **Received** row to inspect up to 262,144 Bytes of a recent message.

Older details expire as the memory buffer fills.

The monitor holds 8,192 topics with a 1,024 Bytes preview.

Adding a topic to the watch list increases its preview to 4,096 Bytes starting with the next message.

**Traffic**, the test client’s received messages and MCP activity show new entries at the bottom. Scroll up to read an earlier entry. Return to the bottom to follow new entries.

<a id="watch-list"></a>

## Watch a few values together

The **Watch** tab shows the latest value for each topic you choose. You can use it without creating a test client or subscribing.

1. Drag `equipment/axis/0/speed` from **Topics** to **Watch**. You can also right-click the row and choose **Add to watch list** or select it and press `Insert`.
2. Publish `12.5` to this topic, then `13`. With highlighting enabled, **Latest value** highlights `13` for about two seconds. Send `13` again and **Last received** lights up for half a second. A selected row in Topic monitor or Watch keeps its selection color. A rounded badge marks the updated cell. On a selected row, only the outline flashes so the selection stays visible.

- Before the first message, enter the full topic name and press `Enter` if the search returns no rows. If it finds only partial matches, pressing `Enter` adds nothing.
- Search for `equipment/axis/+/speed` and click **+ Results**. This adds the current matches once each. Repeat the search to add new axes. Clearing the search leaves the list intact.
- Drag a row or select it and press `Alt+↑` or `Alt+↓`. Click **↗** to monitor the list in a separate window. You can drop topics there too. Close the window to dock it again.
- The value cell shows one line of text from the first 256 bytes. Double-click a row to inspect a snapshot. Pausing the monitor also freezes the watch list. MQTT delivery continues.
- Select rows with `Ctrl` or `Shift` and click **Delete** or press `Delete`. **Clear all** asks for confirmation. Both actions keep the original topics and retained values.

Each project saves its list and order. After a restart, unexpired retained values appear immediately. Other rows wait for a new message.

<a id="trend"></a>

## Chart and diagnose a topic

**Watch** and **Trend** share a tab. If you have not added any signals, select one numeric or boolean row to preview it. Use ↗ to open either panel separately.

Select a topic or drag a row from Watch to **Trend**. For a JSON message such as `{"axis":{"x":25},"ready":true}`, add `axis.x` and `ready` separately. Leave the field blank for a single number or boolean. New messages draw two traces with independent scales.

Add the signals, then send these two values in order. The position rises while the ready signal drops from 1 to 0.

```json
{"axis":{"x":25},"ready":true}
```

```json
{"axis":{"x":60},"ready":false}
```

Click to freeze the display. Move the pointer to measure elapsed time from that point. Use Ctrl + wheel to move through time, change the time range to zoom and export the visible samples as CSV. Each of the 8 signals holds up to 8,192 samples. Missing display samples do not prove MQTT loss.

In **Diagnostics**, open the Launcher project's `topics.csv`. A missing publish, no matching connected subscriber, multiple publishers in 30 seconds, a format mismatch or a different Retain flag requires review. Matching includes `+` and `#`. It does not confirm application processing. Payload checks use the next complete message up to 64 KiB and check the JSON root type only.

The expected period is saved per project. It does not change how often the publisher sends messages. Select a row, enter `100` ms and apply. A gap over 300 ms flags a late update. A burst above twice the target rate (at least three messages) leaves a warning for 3 seconds. Use `0` for events.

<a href="https://github.com/user-attachments/assets/3fb314f4-4c3e-4a99-a2de-938f3576145e"><img src="https://github.com/user-attachments/assets/3fb314f4-4c3e-4a99-a2de-938f3576145e" width="830" alt="Trend chart and topic diagnostics · test/axis/x"></a>

<a id="sessions"></a>

## Find a missing reply

Open **Topology** and select a module. **Diagnostics** shows the average and longest gap between arrivals. Jitter is the standard deviation of these gaps. Three reconnects in a minute can flag an unstable connection. Idle means no recent traffic was observed.

Under **Clients**, select a row. The strip shows online and offline periods, subscription changes and the selected event. Read Δt as the length of a session on disconnect or the time offline on reconnect. The last 4,096 events are kept.

**Transactions** pairs MQTT 5 replies by response topic and correlation data. For JSON, send `{"id":"m7","command":"Move","position":100}` to `motion/x/cmd` and the same `id` to `motion/x/result`. A ≈ by a position means its ID was inferred. A timeout means the broker saw no matching reply in time. Check the machine before sending another command.

For custom topics, load this CSV from **Diagnostics → Topic schema**. Repeat the command’s `CaptureId` in the result. Separate progress topics with `|`.

```csv
Topic,Publisher,Subscribers,Format,PayloadSpec,Example,Unit,QoS,Retain,Description,ResultTopic,IdField,TimeoutMs,ProgressTopics
vision/trigger,motion,vision,JSON,CaptureId,"{""CaptureId"":42}",,1,false,Camera,vision/result,CaptureId,2000,vision/state
```

Each project saves interval targets, the timeout and transaction mappings in `monitor.json`. A new session starts with an empty history. The monitor keeps 1,024 transactions with up to 24 steps each. It ignores retained commands and checks complete JSON up to 64 KiB.

<a id="retained-example"></a>

## Why a new subscriber sees an older value

1. In a separate test project, turn on **Retain** and publish the first message to `test/fields`.

   `{"axis":{"x":12},"flags":[true,false]}`

2. Under **Topics → Explore**, open `test` and select `fields`. In **Payload → Fields**, turn on **Compare** to save the current values as a baseline for up to 512 fields. Other branches stay open. Use ← and → to collapse or expand a branch. Select `#` to see all topics. Use ↑ and ↓ to move one row or Page Up and Page Down to move one page.
3. Turn Retain off and publish the second message to the same topic. The value at `/axis/x` changes from 12 to 55. Both entries under `flags` disappear.

   `{"axis":{"x":55}}`

4. Refresh **Retain** and subscribe from a new client. The most recent message contains 55, but the new subscriber receives the stored value of 12.

To clean up, stop the broker, select only `test/fields` in **Retain** and confirm deletion. The topic name and Watch entry remain.

<a id="topology"></a>

## Topology · Message trace

Connect two test clients named Motion and HMI. Subscribe HMI to `test/axis/+` and publish the number `40` from Motion to `test/axis/x`.

Select `Motion` in **Topology** to isolate its routes. Hover over **Motion → HMI** to preview topics and rates. Click the arrow to list just those topics. Click it again to restore the map.

↑ counts publications per second and ↓ counts subscription matches. A thicker arrow means more traffic. Gray means idle, red signals an issue and a dashed line marks an offline publisher. Confirm receipt in the subscribing application.

Drag a card to move a module. Turn the wheel to zoom at the pointer. Hold the middle mouse button and drag to pan. **Fit all modules** shows every visible card without moving it.

Each project saves the card positions, zoom and center in `topology.json`. **Auto arrange** resets the layout and view.

Open the first tab, **Topology**. Select a topic on the right to filter **Trace** below. Pick a message to read its payload. Use **Match ID** for a request and its reply. Turn off **Details** for a larger map, or use ↗ to open a panel separately. Close the window to dock it.

Select a row or scroll up to hold the view while capture continues. Turn **Follow** back on to see the latest matching message.

Select one message in Trace. Raw shows the captured payload. JSON indents the same value. A number such as 860 looks the same in both. Open Details for the publisher, matching subscribers, QoS and request ID. Use the copy button to copy the current view. Raw shows binary data in hexadecimal. Trace keeps the first 16 KiB of a larger payload and skips JSON formatting for incomplete captures.

<a id="trace"></a>

### Trigger capture and offline playback

Turn on **Trigger settings**. In **Trace**, enter `test/axis/x`, choose `>`, enter `80`, set both counts to 2 and click **Arm trigger**. Publish 25, 60, 82, 76, 77. The diamond marks 82. The two messages on each side can come from any topic. Alternatively use **Record** and **Stop**.

<a href="https://github.com/user-attachments/assets/273d4a37-2019-4b1c-a8bd-a2bb1d8db69c"><img src="https://github.com/user-attachments/assets/273d4a37-2019-4b1c-a8bd-a2bb1d8db69c" width="830" alt="Trigger capture and offline playback · test/axis/x &gt; 80"></a>

#### Replay selected topics

1. Stop recording or use **Import** to open a `.rltrace` file. Full and partial recordings both open with the broker stopped. Import replaces the current recording, so use **Save all** first if you need to keep it.
2. Choose **Topics → Deselect all**, then check `motion/x/state` and `motion/x/position`. Checking `motion/x` includes all its children. The row `= motion/x` selects only the topic with that exact name.
3. Choose **Apply → Play**. The two topics keep their original order and time gaps. Step through the messages or play at ¼× to 4×. Playback sends no MQTT messages.

**Export selection** saves just the messages left in the list, including any search filter, to a separate file. **Save all** keeps the entire recording regardless of filters. To see everything again, clear the search and choose **Topics → Select all → Apply**.

Keep files private because they contain payloads. Limits are 2,048 messages, 8 MiB total and 16,384 bytes per payload. Check the skipped count and save before recording again or switching projects.

## Test client

Use **Open in a separate window** (↗) beside a client or the traffic history to watch multiple views at once.

**Dock tab** or the window’s × returns the view to its original tab with its connection, subscriptions, draft and history intact.

The × on a client tab disconnects it.

**Payload** (↗) · Detaching all five lower panels gives the topic list the full height. The payload window follows the selected topic and keeps the search text and view mode when docked.

1. Start the broker and click **New client** twice to open two tabs. Use a unique ID in each tab and click **Connect**. A green dot indicates a connected client.
2. In the first tab, enter `test/#` and click **Subscribe**. To add multiple filters, enter `test/# OR line/+/state`. Subscriptions without wildcards match exact names.
3. In the second tab, enter JSON such as `{"value":12.5}` or choose **Text**. Set the topic to `test/value`, choose QoS and Retain, then click **Publish**. Check **Received** in the first tab for recent deliveries. QoS 0 does not guarantee delivery.
4. Enter a **Name** and click **Save**. All tabs in the project can **Load** the saved payload. Reuse a name to update it. **Last sent** recalls the current tab's last successful publish.

Reopening a project restores its open tabs, IDs, subscriptions, drafts and last publishes.

**Connect** resumes subscriptions without sending anything automatically.

The tab's **×** disconnects that client and removes its settings.

Named payloads remain available.

[![RealLink2 Broker test client with saved payloads and recent deliveries](https://github.com/user-attachments/assets/d5427b9b-f3a1-4ceb-b2ef-3a4f9d4caa8e)](https://github.com/user-attachments/assets/d5427b9b-f3a1-4ceb-b2ef-3a4f9d4caa8e)

### Publish at regular intervals

**Publish** sends once. In the second tab, leave `test/value` and `{"value":12.5}` in place. Set **Interval** to `1000` ms and click **Repeat**. The first message goes out immediately. Check the first tab for a new message about once a second. **×n** counts successful sends.

Switching tabs keeps the test running. Click **Stop** before editing. Each tab remembers its interval (1–86,400,000 ms). Slow sends can skip ticks. Disconnecting, closing the tab or stopping the broker ends the test. Reconnecting does not restart it.

### JPEG · PNG

Double-click a traffic row to inspect a JPEG or PNG.

Prefer binary frames.

For JSON, put `image` near the start and supply Base64 data.

The viewer summarizes it.

Use low-rate thumbnails for monitoring.

The display queue can skip older updates under load without dropping the MQTT publish.

```json
{"frameId":123,"image":{"format":"jpeg","data":"..."}}
```

`image.format` = `jpeg` / `png` · `image.data` = Base64

- JPEG / PNG / JSON ≤ 2,097,152 Bytes · `"image"` [0…511] · ≤ 8192 × 8192 · ≤ 16,777,216 px
- `QoS 0` · `Retain = false` · `equipment/eq01/vision/preview`

```csharp
byte[] jpeg = await File.ReadAllBytesAsync("preview.jpg");
await client.PublishAsync("equipment/eq01/vision/preview", jpeg);
```

## Server settings

Use **General** for language, theme, topic highlighting and history limits.

In **Network**, select an adapter or enter an IP address, then set the port and shared memory name.

**Logs** controls file recording and retention.

Choose **Topic value changes** to highlight the row and its timestamp, blink twice, or disable the color effect.

Highlighting ends two seconds after the last change.

Repeating the same payload only updates the timestamp.

The server supports English, Korean, Simplified Chinese, Japanese, German, Vietnamese and Spanish.

The bind address, port and shared memory name take effect at the next broker start.

Other settings apply immediately.

All projects share `db/server-settings.json` under the executable directory.

- **History per list** applies separately to Traffic and each test client's Received list. The default is 10,000 rows, adjustable from 1 to 100,000. Reducing the limit removes the oldest rows first.
- **Log MQTT traffic to files** is off by default.
  - When enabled, UTC JSON Lines files under `db/<project>/logs/` record incoming packets (`IN`), outgoing packets per subscriber (`OUT`) and connection changes (`SESSION`), even when the display is paused or filtered.
- Complete UTF-8 text is stored in `PayloadText`.
  - Binary data and payloads over 1,048,576 Bytes use `PayloadBase64`.
  - Authentication passwords are excluded.
  - Protect the directory because published data may contain sensitive information.
- Files rotate at about 64 MB.
  - While logging, RealLink2 Broker removes expired logs on startup and hourly.
  - Set retention in Settings (default 90 days).
  - Slow storage can delay traffic.
  - If the status bar reports a write failure, resolve the issue and save settings again to retry.

RealLink2 Broker and RealLink2 TCP clients use `TCP_NODELAY` for short messages.

<a id="shared-memory"></a>

Open **Settings** to choose the network adapter, bind address, TCP port and shared memory name.

Windows starts both transports together.

The default name is `reallink2`.

The status bar shows the TCP address, port and shared memory name in use.

While stopped, it shows the settings for the next start.

A restart retries the saved endpoint briefly without switching ports.

If another broker is open, a notice appears and the new window stays open.

Use a separate project, a free TCP endpoint and a unique shared memory name.

For errors `10013` or `10048`, check the tray for another broker, port usage and Windows port reservations.

Update clients if you change the endpoint.

Use shared memory on the same Windows PC, account and sign-in session. Set `IsUseSharedMemory = true` and match `SharedMemoryName` to the broker. A failed connection does not switch to TCP. Use TCP across PCs or sessions.

The title bar shows the selected project folder.

The status bar shows TCP and the shared memory name.

QoS shows both level and delivery mode.

Click the bottom-right client count to open or close the client list.

Traffic uses local time on screen and UTC in files.

<details>
<summary>More details</summary>

RealLink2 Broker and Launcher place project selection and **New** at the upper left and settings at the upper right.

Switch themes in settings or on the status bar next to the version and running state.

Each app remembers its own theme.

Click the mode name to the right of the switch to toggle it.

The UI uses local time and preserves timestamps inside raw payloads.

Hover over the version to check the CPU model, physical cores, logical processors, nominal frequency, and total and available RAM and project drive space.

Left-click the tray icon to restore the window.

Right-click for live status, settings, the project folder or confirmed exit.

The confirmation dialog uses the current theme.

Press Esc to cancel.

Confirming exit stops the broker and disconnects clients.

The status bar shows incoming messages/s and payload bytes/s across all topics even when paused or filtered. Protocol headers and outbound copies are excluded.

</details>

## Project databases

RealLink2 Broker reopens the project that last started the broker successfully.

Selecting a project alone leaves this setting unchanged.

Use `--project` to override the selection and `--start` to start the broker automatically.

Stop the broker to switch projects.

Choose **New…** to start with an empty database or copy an existing one.

Give RealLink2 Broker write access to `db/` beside the executable.

Each `db/<project-name>/project.db` stores its own topics, watch list, and unexpired retained values.

Ordinary previews and traffic stay in memory. A crash can lose observations waiting for the next 250 ms flush. Concurrent retained changes share one SQLite transaction for up to 64 topics.

## MCP · Connect an AI tool on this PC

[MCP — Check equipment with an AI assistant](MCP.md)

`http://127.0.0.1:18772/mcp`

Open **Settings → MCP** in the current project. Enable it, issue a token, copy it once and save. In a Streamable HTTP client set `Authorization: Bearer <token>` in the header. Use a different token for each app. Tokens expire after 30 days. Reissue when permissions change and save to revoke. Results may leave this PC through your AI provider. Check the last 250 calls in the detachable MCP tab.

Enter `equipment/eq01/` to include `equipment/eq01/motion/X` and exclude `equipment/eq02/motion/X`. Leave the prefix blank for all topics. End each prefix with `/` and omit `+` and `#`. **Preview payload values** shows numbers, booleans and selected JSON fields such as `frame` and `value` in messages up to 4,096 bytes. Adding a topic to Watch leaves its value unchanged.

Ask “Did Vision publish frame F01?” Use `broker_status`, `broker_clients`, `broker_topics`, `broker_traffic` and `broker_retained`. A topic prefix hides the global client list and totals. Enable selected fields to read `frame`. Watch additions require local approval. Only on an isolated `test-` project bound to loopback, allow a `test/` prefix for one approved JSON publish or request. Never retry an uncertain command.

`broker_traffic · {"search":"test/#","limit":10}`
