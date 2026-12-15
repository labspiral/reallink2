# RealLink2 · Demos

[English](DEMOS.md) · [한국어](DEMOS.koKR.md) · [简体中文](DEMOS.zhCN.md) · [日本語](DEMOS.jaJP.md) · [Tiếng Việt](DEMOS.viVN.md) · [Español](DEMOS.esES.md)

[README](README.deDE.md) · [.NET / Native C API](API.deDE.md)

Ein Modul ist ein Programm mit einer Aufgabe. Der Broker verteilt Nachrichten. Der Launcher startet und stoppt die Programme.

## Erste Schritte

Wählen Sie in Visual Studio das Startprojekt. C und C++ nutzen DLL und Importbibliothek aus `SpiralLab.RealLink2.CApi/lib/x64` oder `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp benötigt MFC für v143.

Laden Sie das gemeinsame Installationsprogramm für RealLink2 Broker und Launcher für Windows x64 von [GitHub Releases](https://github.com/labspiral/reallink2/releases) herunter.

Server und Launcher sind vorausgewählt.

Deaktivieren Sie bei Bedarf eine Komponente.

Installieren Sie zuerst die .NET 10 Desktop Runtime und ASP.NET Core 10 Runtime (x64).

Nutzen Sie für die anonymen, unverschlüsselten TCP-Verbindungen ein isoliertes Testnetz.

Erstellen Sie die Demos und wählen Sie `bin/<Debug|Release>/projects` als Projektstamm in den Launcher-Einstellungen. Öffnen Sie `default` und klicken Sie auf **Module erkennen**.

Wählen Sie die gewünschten Module aus und klicken Sie auf **Speichern**. Um die ausführbare Datei zu finden, wählen Sie das Modul in der Liste aus und klicken Sie auf **Modulordner öffnen**.

Prüfen Sie die Verbindung in der Spalte MQTT. Ein laufendes Programm kann noch offline sein.

<details>
<summary>Wo liegen die Programme?</summary>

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

Beginnen Sie mit [CApp](demos/CApp/main.c) oder [CppApp](demos/CppApp/CppApp.cpp). Die Launcher-Anleitung vergleicht die Funktionen für Start, Stopp und Zurücksetzen. [Lebenszyklus der Module](LAUNCHER.deDE.md#native-modules)

Der Launcher verwaltet alle registrierten Module in einer Liste. Ziehen Sie die Nummer in der ersten Spalte an die gewünschte Position, um die Startreihenfolge zu ändern.

Ordnen Sie die Module in einer Liste durch Ziehen der ersten Spalte. Der Launcher startet aktive Einträge von oben nach unten und stoppt sie in umgekehrter Reihenfolge. Dies gilt auch bei Mehrfachauswahl. Reset und Debugging erfordern `ModuleHost`.

[Delphi](demos/DelphiApp/build.ps1) · `./demos/DelphiApp/build.ps1 -Platform x64` (RAD Studio, Release)

<a id="demo-framework"></a>

## .NET-Version für die Beispiele wählen

Client und Gateway unterstützen alle vier Zielversionen. Die Beispiele verwenden standardmäßig .NET 9. Öffnen Sie PowerShell im Ordner mit `reallink2.sln`, um eine andere Version zu wählen.

Wählen Sie in Visual Studio neben der Startschaltfläche das Ziel aus. Verwenden Sie auf der Befehlszeile `-f`. Für WinForms, WPF und den Windows-Dienst unter .NET 9 geben Sie `-f net9.0-windows` an. Ab SDK 10 ist auch .NET 10 verfügbar.

| Ziel | `-f` | Beispiele |
| --- | --- | --- |
| .NET 8 / 9 / 10 | `net8.0` / `net9.0` / `net10.0` | Alle 14 |
| .NET Framework 4.8.1 | `net481` | 13 ohne CSharpWebApp |

### Konsolenbeispiel kompilieren

Installieren Sie unter Windows das Targeting Pack für .NET Framework 4.8.1. `CSharpWebApp` nutzt ASP.NET Core und benötigt .NET 8, 9 oder 10.

```powershell
dotnet build demos/CSharpConsoleApp -c Release -f net481
.\bin\Release\projects\default\modules\CSharpConsoleApp\net481\CSharpConsoleApp.exe
```

Starten Sie den Broker auf `127.0.0.1:1883` und dann `CSharpConsoleApp`. Senden Sie mit einem verbundenen Testclient die Zahl `12.5` an `equipment/console/sequence/input`. Unter `equipment/console/sequence/output` erscheint `25`.

### Gateway ohne SPS prüfen

```powershell
dotnet build gateway/ModbusGatewayApp -c Release -f net8.0
$modules = './bin/Release/projects/default/modules'
& "$modules/ModbusGatewayApp/net8.0/ModbusGatewayApp.exe" --check
```

`Offline check passed.` bestätigt die Prüfung der Einstellungen und Zuordnungen. Dabei wird keine Geräteverbindung aufgebaut.

Legen Sie im Launcher `bin/Release/projects` als Projektstamm fest. Wählen Sie bei der Modulsuche eine Version je Modul aus. Die Beispiele verwenden .NET 9.

```text
bin/Release/projects/default/modules/
  CSharpConsoleApp/net481/CSharpConsoleApp.exe
  CSharpConsoleApp/net9.0/CSharpConsoleApp.exe
  WinFormsApp/net9.0-windows/WinFormsApp.exe
  CppBuilderApp/Win32/CppBuilderApp.exe
```

## RealLink2 Broker · `127.0.0.1:1883`

Führen Sie die Befehle in der Developer PowerShell im Stammverzeichnis des Repositorys aus.

Bei gestopptem Broker über „Neu“ ein leeres Projekt `demo` anlegen oder eines kopieren, auswählen und starten.

Ab dem zweiten Start genügt der zweite Befehl.

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe"
```

```powershell
& "$env:LOCALAPPDATA\Programs\SpiralLAB\RealLink2\server\SpiralLab.RealLink2.Broker.exe" --project demo --start
```

**Einstellungen → Allgemein → Sprache → Speichern** · **Projekt → Broker starten**

- **Neuer Client A → Verbinden** → `test/#` → **Abonnieren**
- **Neuer Client B → Verbinden** → `test/value` → `{"value":12.5}` → **Senden**
- **A → Empfangen** · **Themenmonitor → Nutzdaten**
- **Server beenden** → Der Broker wird gestoppt und alle Clientverbindungen werden getrennt.

<a id="native-json"></a>

## JSON mit C und C++ testen

[CApp](demos/CApp/main.c) · [CppApp](demos/CppApp/CppApp.cpp) · [.NET / Native C API](API.deDE.md)

1. Erstellen Sie `CApp` und `CppApp` mit derselben Konfiguration. Starten Sie den Broker auf `127.0.0.1:1883`. Abonnieren Sie im Testclient `cApp/ready` und `cppApp/ready`.
2. Starten Sie zuerst `CppApp.exe`. Öffnen Sie in einem zweiten Terminal den Ausgabeordner von CApp und führen Sie diesen Befehl aus.

```powershell
.\CApp.exe --check-json
```

CApp sendet `{"id":7}` an `cppApp/check`. CppApp antwortet im Rückruf. CApp wartet vor Beginn der Schleife höchstens zwei Sekunden. Beenden Sie beide Programme jeweils mit Strg+C.

**RealLink2 Broker**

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

Öffnen Sie [main.c](demos/CApp/main.c). Beide Apps nutzen die Felder `from` und `value`. `rl2_mqtt_json_encode` wandelt sie in JSON um. `rl2_mqtt_json_decode` liest sie wieder ein. CApp zeigt zuerst die Originalantwort und dann mit `rl2_mqtt_json_dump` eine eingerückte Kopie.

Tragen Sie bei Sampled JSON-Topics wie `cApp/ready` in `directPublishTopics` oder `direct_publish_topics` ein und senden Sie außerhalb der Schleife. `writeTopics` und `write_topics` sind Zahlen vorbehalten.

## [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) ↔ [CppApp](demos/CppApp/CppApp.cpp)

```powershell
msbuild demos/CppApp/CppApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CppApp/x64/CppApp.exe
```

Starten Sie zuerst CppApp und dann CSharpConsoleApp. C# sendet beim Start `b/test`. C++ spiegelt Anfragen auf `cppApp/request`, C# antwortet auf `consoleApp/request`.

```powershell
dotnet run -f net9.0 --project demos/CSharpConsoleApp
```

### Sampled in C, C++ und C#

Senden Sie 12.5 an den Eingang und prüfen Sie den Ausgang auf 25. Die Schleife liest den lokalen Wert. Ein Hintergrundprozess publiziert das letzte Ergebnis.

| Sampled-Beispiel | Zahl lesen | Zahl senden |
| --- | --- | --- |
| CSharpConsoleApp · `RealLinkFactory.Create` + `RealLinkSampledModuleConfig` | `TryRead` | `PublishAsync` |
| CApp · CppApp · `rl2_module_sampled_create` | `rl2_mqtt_try_read` | `rl2_mqtt_publish_double` |

Starten Sie CApp ohne `--once`, CppApp oder CSharpConsoleApp. Abonnieren Sie `equipment/+/sequence/output` und senden Sie einmal `12.5` ohne Retain an den jeweiligen Eingang. Sie erhalten mehrmals `25`, bis der Eingang 250 ms alt ist.

Nach jedem Durchlauf wartet die Schleife mit `Sleep(1)` oder `Thread.Sleep(1)`. Nur der MQTT-Worker prüft die Ausgaben alle 10 ms. Zwischenwerte können entfallen.

| Demos | Eingang | Ausgang |
| --- | --- | --- |
| CSharpConsoleApp | `equipment/console/sequence/input` | `equipment/console/sequence/output` |
| CppApp | `equipment/cppApp/sequence/input` | `equipment/cppApp/sequence/output` |
| CApp | `equipment/c/sequence/input` | `equipment/c/sequence/output` |

[![equipment/c/sequence/input (12.5) → CApp → equipment/c/sequence/output (25)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)](https://github.com/user-attachments/assets/b8441064-df1c-4271-b63c-ddaf76c7f5d4)

Senden Sie `4.5` an `input2` und prüfen Sie `9` auf `output2`. Mit `equipment/+/sequence/+` sehen Sie beide Paare.

Verwenden Sie das Präfix der jeweiligen App.

`run_cycle` (C/C++) und `RunCycleAsync` (C#) lesen drei Zahlenwerte.

`count` akzeptiert nur ganze Zahlen von 0 bis 100.

Die MQTT-Callbacks verarbeiten JSON-Wahrheitswerte und UTF-8-Text.

| MQTT → | → MQTT |
| --- | --- |
| `input` = `12.5` | `output` = `25` |
| `input2` = `4.5` | `output2` = `9` |
| `count` = `37` | `remaining` = `63` |
| `enabled` = `true` / `false` | `mode` = `AUTO` / `MANUAL` |
| `recipe` = `검사-A` | `activeRecipe` = `검사-A` |

Abonnieren Sie `equipment/+/sequence/cycleHz`.

Jedes aktive Modul meldet etwa einmal pro Sekunde die Zyklen pro verstrichener Sekunde, auch ohne Eingang.

Wartezeiten beim Zurücksetzen zählen nicht.

Ausführungszeit und Zeitplanung beeinflussen die Frequenz.

Vergleichen Sie CApp, CppApp und CSharpConsoleApp. Sobald jede App einmal gesendet hat, suchen Sie im Broker nach `equipment/+/sequence/cycleHz` und klicken auf **+ Treffer**. Die [Beobachten](BROKER.deDE.md#watch-list) zeigt pro App die Schleifendurchläufe je Sekunde. Diese Zahl kann von der Anzahl der MQTT-Nachrichten pro Sekunde abweichen.

## Clients für Windows und das Web

Verbinden Sie beide Anwendungen. Schreiben Sie den Wert in einem Fenster mit **Write value** und lesen Sie ihn im anderen mit **Read value**. Wählen Sie eine Protokollzeile aus, um das JSON anzuzeigen.

| Demos | Aktion |
| --- | --- |
| [WinFormsApp](demos/WinFormsApp) ↔ [WpfApp](demos/WpfApp) | Tauschen Sie Werte über `a/test` aus. Prüfen Sie die Antwort mit **Request WPF** oder **Request WinForms**. |
| [MFCApp](demos/MFCApp/MFCApp.vcxproj) | Verbinden Sie MFCApp und WinFormsApp. Schreiben Sie in MFCApp einen Wert in `a/test` und lesen Sie ihn in WinFormsApp. Prüfen Sie die Antwort in MFCApp mit **Request WinForms**. |
| [CSharpWebApp](demos/CSharpWebApp) | `http://127.0.0.1:5080` · `equipment/#` abonnieren, JSON senden und mit dem genauen Themennamen lesen. Starten Sie CSharpConsoleApp und wählen Sie für `consoleApp/request` **Send request**. Die Web-App wartet drei Sekunden auf `ReplyAsync`. Prüfen Sie bei einer Zeitüberschreitung vor einem erneuten Versuch das Modulprotokoll, da das Ergebnis unklar ist. |
| [CSharpServiceApp](demos/CSharpServiceApp) | Antwortet als Konsolenanwendung oder Windows-Dienst auf `serviceApp/request`. |
| [CppBuilderApp](demos/CppBuilderApp) | Öffnen Sie `CppBuilderApp.cbproj` in C++Builder XE4 oder neuer. Beim Build für Win32 oder Win64 wird die passende DLL neben die EXE kopiert. Verbinden Sie sich und schreiben und lesen Sie `a/test`. Klicken Sie bei laufender CSharpServiceApp auf **Request Service**. |

```powershell
dotnet run -f net9.0 --project demos/CSharpWebApp --no-launch-profile
dotnet run -f net9.0-windows --project demos/CSharpServiceApp
```

## C · Python · VB.NET · Delphi

Im Testclient `equipment/demo/+/speed` abonnieren. Jedes Beispiel sendet die JSON-Zahl `12.5` mit QoS 1 ohne Retain und liest sie zurück. Das erste Argument ändert den Port.

`equipment/demo/PythonApp/speed = 12.5 mm/s`

| Demos | Komponente |
| --- | --- |
| [CApp](demos/CApp/main.c) | C17 · Visual Studio v143 · x64 / Win32 |
| [PythonApp](demos/PythonApp/main.py) | Windows · Python 3 · [ctypes](demos/PythonApp/reallink.py) |
| [VbApp](demos/VbApp/Form1.vb) | WinForms · Connect → Write value → Read value · 12.5 mm/s |
| [DelphiApp](demos/DelphiApp/DelphiApp.dpr) | RAD Studio · Win32 / Win64 · [RealLink2.pas](demos/DelphiApp/RealLink2.pas) |

```powershell
msbuild demos/CApp/CApp.vcxproj /p:Configuration=Release /p:Platform=x64
./bin/Release/projects/default/modules/CApp/x64/CApp.exe --once
python demos/PythonApp/main.py --once
dotnet run -f net9.0-windows --project demos/VbApp
```

- `/p:Platform=Win32` → `SpiralLab.RealLink2.CApi/lib/Win32/SpiralLab.RealLink2.CApi32.dll`
- `/p:Platform=x64` → `SpiralLab.RealLink2.CApi/lib/x64/SpiralLab.RealLink2.CApi.dll`

## Wann Sie Retain verwenden sollten

Senden Sie regelmäßige Messwerte mit `RETAIN=0`. Verwenden Sie `RETAIN=1` für Zustände, die neue Abonnenten sofort benötigen, etwa die aktuelle Betriebsart.

<a id="module-template"></a>

## Ein .NET-Modul erstellen

Öffnen Sie `reallink2.sln` mit dem .NET 9 SDK in Visual Studio 2022 ab Version 17.12. Die .NET-Beispiele in `reallink2.sln` beziehen `SpiralLab.RealLink2` von NuGet.org. Öffnen Sie für ein Gateway die passende `.csproj` separat im [Ordner gateway](https://github.com/labspiral/reallink2/tree/main/gateway). `SpiralLab.RealLink2.Gateway` installiert auch das Clientpaket. Jede `.csproj`- oder `.vbproj`-Datei legt Ausgabepfad und Paketversionen fest. `Version="1.*"` wählt die neueste stabile Version von RealLink2 1.x aus.

Führen Sie im Stammverzeichnis des Demo-Repositorys diese Befehle aus, um mit der NuGet-Vorlage Ihr eigenes Projekt `SensorApp` anzulegen.

```powershell
dotnet new install SpiralLab.RealLink2
dotnet new reallink2-module -n SensorApp --id vision
dotnet publish SensorApp -c Release -o bin/publish/vision
```

Registrieren Sie `bin/publish/vision/SensorApp.exe` als `vision` und starten Sie das Modul. Abonnieren Sie `inspection/vision/result` und senden Sie die Zahl `42.25` an `inspection/vision/input`. Prüfen Sie innerhalb von fünf Sekunden, ob `fresh` im JSON-Ergebnis `true` ist.

[Module als EXE oder .NET-DLL](LAUNCHER.deDE.md#module-library) · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs)

## Launcher · MQTT

[Protokolle](LAUNCHER.deDE.md#module-logs) — Verwenden Sie `Microsoft.Extensions.Logging` und `client.Logger.LogInformation("Ready {Topic}", topic)`.

Übergeben Sie bei eigenständigem Betrieb einen `ILogger` an `RealLinkFactory.Create(config, logger)`.

Verwenden Sie nativ `rl2_log`.

Protokollieren Sie außerhalb des Regelkreises.

Behandeln Sie `IOException` bei einem Brokerstopp während der Übertragung.

Die Zustellung ist ungewiss.

Nach dem Wiederverbinden werden Abonnements wiederhergestellt und Befehle nicht wiederholt.

`IMqtt.Logger` · `IMqtt.LogAsync` · `rl2_log`

Das Modul aus der Vorlage protokolliert das erste veröffentlichte Ergebnis und jedes Zurücksetzen. Übergeben Sie `logger: logger` an `GatewayHost.RunModuleAsync`, um dieselben Diagnosen in einem eigenständigen Gateway zu erhalten.

`SpiralLab.RealLink2.Gateway` · .NET 8 / 9 / 10 · .NET Framework 4.8.1

[GatewayApp · .NET 10](LAUNCHER.deDE.md#gateway-settings) — Ordnet TwinCAT ADS · Siemens S7 · Omron FINS/TCP · MELSEC-, Modbus-TCP- und OPC-UA-Daten MQTT-Themen zu und arbeitet als passiver SECS/GEM-Server. [CSV](https://github.com/labspiral/reallink2/tree/main/gateway/GatewayApp)

Unter **Gateways → Gateway hinzufügen** wählen Sie Typ, eindeutige Modul-ID und **Integriert** oder **Eigene EXE**.

Wählen Sie die veröffentlichte EXE für diesen Typ.

Launcher übergibt den Instanzordner als erstes Argument.

Prüfen Sie beide Registerkarten und speichern Sie die Einstellungen und Themen.

**Visual Studio · Debug · F5** — [MELSEC](GATEWAY_MELSEC.deDE.md) · [Modbus TCP](GATEWAY_MODBUS.deDE.md) · [OPC UA Client](GATEWAY_OPCUA.deDE.md) · [OPC UA Server](GATEWAY_OPCUASERVER.deDE.md) · [SECS/GEM](GATEWAY_SECSGEM.deDE.md)

PLC → MQTT · [Beckhoff TwinCAT ADS](GATEWAY_ADS.deDE.md) · [Siemens S7](GATEWAY_S7.deDE.md) · [Omron FINS/TCP](GATEWAY_FINS.deDE.md)

Wählen Sie im Launcher für lokale Tests gemeinsamen Speicher und denselben Namen wie im Broker, standardmäßig `reallink2`.

Beim Direktstart aktivieren Sie `IsUseSharedMemory`.

Zwischen Windows-Sitzungen verwenden Sie TCP.

C++ · `config.is_use_shared_memory = TRUE;`

[RealLink2 Broker](BROKER.deDE.md)

F5 startet das Gateway-Modul mit lokalen JSON- und CSV-Dateien. Prüfen Sie zuerst die Adressen. `--check` prüft nur offline.

## Plattformbeispiele

- MQTT 5 · `127.0.0.1:1883` · [Demos](DEMOS.deDE.md)
- NuGet `SpiralLab.RealLink2` → `using SpiralLab.RealLink2;`
- [C / C++](SpiralLab.RealLink2.CApi/include) · x64 → `SpiralLab.RealLink2.CApi.dll` · x86 → `SpiralLab.RealLink2.CApi32.dll`
- Wählen Sie in Visual Studio das Startprojekt. C und C++ nutzen DLL und Importbibliothek aus `SpiralLab.RealLink2.CApi/lib/x64` oder `SpiralLab.RealLink2.CApi/lib/Win32`. MFCApp benötigt MFC für v143.

<a id="platform-console"></a>

<details>
<summary>C# · Konsole (.NET 8+)</summary>

`Program.cs` · [CSharpConsoleApp](demos/CSharpConsoleApp/Program.cs) · `IMqtt` · `CancellationTokenSource(TimeSpan.FromSeconds(5))`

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

Öffnen Sie Form1.vb im Visual Studio-Designer. Klicken Sie auf Connect und dann auf Write value. Sobald bei Received der Wert 12.5 steht, zeigt Read value den Wert 12.5 mm/s an. Der MQTT-Callback legt Nachrichten in eine Warteschlange. Ein Timer aktualisiert die Liste alle 100 ms. Verbinden Sie für Request WinForms zuerst WinFormsApp.

[Program.vb](demos/VbApp/Program.vb) · [Form1.vb](demos/VbApp/Form1.vb) · [Form1.Designer.vb](demos/VbApp/Form1.Designer.vb)

```vb
Imports System.Windows.Forms
Imports Microsoft.Extensions.Logging
Imports SpiralLab.RealLink2

Module Program
    <STAThread>
    Public Sub Main()
        Application.EnableVisualStyles()
        Application.SetCompatibleTextRenderingDefault(False)

        Dim config As New RealLinkMqttConfig With {
            .ClientId = "VbApp",
            .IsAutoReconnect = True,
            .IsUseSharedMemory = False,
            .SubscribeTopics = New String() {"a/test", "vbApp/request"}
        }
        Using client As IMqtt = RealLinkFactory.Create(config)
            client.Logger.LogInformation("Opening VbApp")
            Using window As New Form1(client)
                Application.Run(window)
            End Using
        End Using
    End Sub
End Module
```

</details>

<a id="platform-winforms"></a>

<details>
<summary>WinForms · C#</summary>

Öffnen Sie [Form1.cs](demos/WinFormsApp/Form1.cs) im Visual Studio-Designer. Der parameterlose Konstruktor lädt die Oberfläche. Main übergibt IMqtt zur Laufzeit. Klicken Sie auf Connect und Write value. Nach Empfang von a/test zeigt Read value den Wert 42.

In Form1.cs legt der MQTT-Callback eine Vorschau in die Warteschlange des Fensters. Der Windows Forms Timer zeigt alle 100 ms bis zu 32 Einträge an. Anfragen werden sofort beantwortet. Der Auszug zeigt die zentralen Aufrufe.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public Form1()
{
    InitializeComponent();
}

public Form1(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, EventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

[Form1.Designer.cs](demos/WinFormsApp/Form1.Designer.cs) · [DemoLogEntry.cs](demos/Shared/DemoLogEntry.cs)

</details>

<a id="platform-wpf"></a>

<details>
<summary>WPF · C#</summary>

Öffnen Sie [MainWindow.xaml](demos/WpfApp/MainWindow.xaml) im Visual Studio-Designer. Der parameterlose Konstruktor lädt die Oberfläche. Main übergibt IMqtt zur Laufzeit. Klicken Sie auf Connect und Write value. Nach Empfang von a/test zeigt Read value den Wert 42.

In [MainWindow.xaml.cs](demos/WpfApp/MainWindow.xaml.cs) legt der MQTT-Callback eine Vorschau in die Warteschlange des Fensters. Der DispatcherTimer zeigt alle 100 ms bis zu 32 Einträge an. Anfragen werden sofort beantwortet. Der Auszug zeigt die zentralen Aufrufe.

```csharp
private readonly IMqtt client;
private const string ValueTopic = "a/test";

public MainWindow()
{
    InitializeComponent();
}

public MainWindow(IMqtt client) : this()
{
    this.client = client;
    client.OnMessageReceivedAsync += ReceivedAsync;
    client.RequestReceivedAsync += RequestReceivedAsync;
    // ...
}

private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
{
    QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
    return Task.CompletedTask;
}

private void ReadClicked(object sender, RoutedEventArgs e)
{
    TopicValue value;
    if (client.TryRead(ValueTopic, out value))
        QueueMessage(DemoLogEntry.Status(value.Text, "Read", ValueTopic));
}
```

</details>

<a id="platform-service"></a>

<details>
<summary>Windows-Dienst · .NET Worker</summary>

Zuerst den Dienst mit dem ersten Block starten, dann den zweiten in einer eigenen .NET-8-Konsole ausführen. [CSharpServiceApp.csproj](demos/CSharpServiceApp/CSharpServiceApp.csproj) · [ServiceModule](demos/CSharpServiceApp/ServiceModule.cs)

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
<summary>MSVC C++ · Konsole</summary>

C und C++ verwenden dieselbe UTF-8-C-API in `reallink2_c.h`.

MSVC bindet die passende Importbibliothek ein.

C++Builder lädt Funktionen über `GetProcAddress`.

Verwenden Sie für Start- und Stopp-Rückrufe `rl2_module_host_run`, für direkte Verbindungen `rl2_mqtt_connect`. Geben Sie das Handle nach Abschluss aller Vorgänge mit `rl2_mqtt_destroy` frei. [CppApp](demos/CppApp/CppApp.cpp)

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

Die Klasse vor `MFCApp` einfügen und in `InitInstance` statt `MainDialog` den `SpeedDialog` verwenden. [MFCApp](demos/MFCApp/MFCApp.vcxproj) · [resource.h](demos/MFCApp/resource.h) · [DemoClient](demos/MFCApp/DemoClient.cpp) · [MFC v143](DEMOS.deDE.md)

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

C und C++ verwenden dieselbe UTF-8-C-API in `reallink2_c.h`. MSVC bindet die passende Importbibliothek ein. C++Builder lädt Funktionen über `GetProcAddress`. [Unit1.cpp](demos/CppBuilderApp/Unit1.cpp)

```cpp
#include "RealLinkApi.h"

bool check_dll(HMODULE dll)
{
    RealLinkApi api;
    if (!api.load(dll)) return false;
    rl2_config config = { 0 };
    config.client_id = "vcl-view";
    rl2_mqtt_client *client = api.create(&config);
    if (!client) return false;
    api.destroy(client);
    return true;
}
```

</details>

<a id="platform-c"></a>

<details>
<summary>C17 · Windows</summary>

Erst nach dem Verbindungscallback abonnieren.

Daten im Empfangscallback kopieren und Callbacks bis zur Rückkehr von `rl2_mqtt_destroy` gültig halten.

Die Demos warten fünf Sekunden und liefern im Fehlerfall einen Wert ungleich null. [reallink2_c.h](SpiralLab.RealLink2.CApi/include/reallink2_c.h) · [CApp](demos/CApp/main.c)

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

Im selben Ordner ablegen · [main.py](demos/PythonApp/main.py) + [reallink.py](demos/PythonApp/reallink.py) · `SpiralLab.RealLink2.CApi/lib/x64` / `SpiralLab.RealLink2.CApi/lib/Win32`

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

Im selben Ordner ablegen · [DelphiApp.dpr](demos/DelphiApp/DelphiApp.dpr) + [RealLink2.pas](demos/DelphiApp/RealLink2.pas) + DLL.

Erst nach dem Verbindungscallback abonnieren.

Daten im Empfangscallback kopieren und Callbacks bis zur Rückkehr von `rl2_mqtt_destroy` gültig halten.

Die Demos warten fünf Sekunden und liefern im Fehlerfall einen Wert ungleich null.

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
<summary>Web · ASP.NET Core + JavaScript</summary>

Auf der vom Gateway bereitgestellten Seite ausführen. 404 bedeutet, dass noch kein Wert vorliegt. Trennen betrifft alle Tabs am selben Gateway. [ASP.NET Core](demos/CSharpWebApp/Program.cs) · [CSharpWebApp](demos/CSharpWebApp/wwwroot/app.js)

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
