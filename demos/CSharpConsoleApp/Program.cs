using System;
using System.Diagnostics;
using System.Runtime.InteropServices;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace CSharpConsoleApp
{
    internal static class Program
    {
        private const string Topic = "equipment/console/sequence/";

        // Pair each input with the output at the same index. cycleHz is output only.
        // 입력마다 같은 인덱스의 출력을 사용합니다. cycleHz는 출력 전용입니다.
        private static readonly string[] Inputs =
            { Topic + "input", Topic + "input2", Topic + "count" };
        private static readonly string[] Outputs =
            { Topic + "output", Topic + "output2", Topic + "remaining", Topic + "cycleHz" };

        // On Windows, request finer sleep timing only while the control loop runs.
        // Windows에서는 제어 루프 실행 중에만 타이머 해상도를 높이도록 요청합니다.
        [DllImport("winmm.dll")]
        private static extern uint timeBeginPeriod(uint period);

        [DllImport("winmm.dll")]
        private static extern uint timeEndPeriod(uint period);

        private static async Task Main()
        {
            // Sampled topics use local samples. The other topics carry ordinary MQTT messages.
            // 주기 입력과 출력은 로컬 샘플을 쓰고 나머지 토픽은 일반 MQTT 메시지를 주고받습니다.
            var config = new RealLinkSampledModuleConfig(Inputs, Outputs,
                // Only the MQTT worker uses this interval.
                // MQTT 작업자만 이 간격을 사용합니다.
                publishInterval: TimeSpan.FromMilliseconds(10),
                directPublishTopics: new[] { Topic + "mode", Topic + "activeRecipe", "b/test" })
            {
                // Use this ID when standalone. Launcher supplies the registered ID for MQTT and logs.
                // 직접 실행할 때 쓰는 ID입니다. 런처에서 실행하면 MQTT와 로그에 등록한 ID가 적용됩니다.
                ClientId = "CSharpConsoleApp",
                Description = "Scale measurements and report remaining pieces.",
                IsAutoReconnect = true,
                IsUseSharedMemory = false,
                SubscribeTopics = new[] { "a/test", "b/test", "consoleApp/request", Topic + "enabled", Topic + "recipe" }
            };

            // The host starts the module, handles Launcher commands and stops it on Ctrl+C.
            // 호스트가 모듈을 시작하고 런처 명령을 처리합니다. 직접 실행할 때는 Ctrl+C로 종료하세요.
            using (var stop = new CancellationTokenSource())
            using (var module = RealLinkFactory.Create(config))
            {
                // One module includes MQTT. Use the same instance for the host and every cycle.
                // MQTT를 포함한 모듈 하나를 호스트와 제어 루프에서 함께 사용합니다.
                RegisterHandlers(module);
                Console.CancelKeyPress += (sender, args) => { args.Cancel = true; stop.Cancel(); };
                Console.WriteLine("CSharpConsoleApp - Ctrl+C to stop");
                Task host = ModuleHost.RunAsync(module, cancellationToken: stop.Token);
                bool timerRequested = RuntimeInformation.IsOSPlatform(OSPlatform.Windows) && timeBeginPeriod(1) == 0;
                try
                {
                    await RunCycleAsync(module, host, stop.Token);
                }
                finally
                {
                    if (timerRequested) timeEndPeriod(1);
                    stop.Cancel();
                    await host;
                }
            }
        }

        private static async Task RunCycleAsync(IRealLinkModule module, Task host, CancellationToken token)
        {
            var clock = Stopwatch.StartNew();
            long windowStart = 0;
            int cycles = 0;
            var maxAge = TimeSpan.FromMilliseconds(250);
            // Run one control cycle per active iteration, then yield with Thread.Sleep(1).
            // 실행 중에는 반복마다 제어를 한 번 처리하고 Thread.Sleep(1)로 대기합니다.
            while (true)
            {
                if (host.IsCompleted || token.IsCancellationRequested) break;
                long now = clock.ElapsedMilliseconds;
                if (!IsActive(module))
                {
                    // Exclude startup and reset time from the next measurement.
                    // 시작 대기와 리셋 시간은 다음 측정에서 제외합니다.
                    windowStart = now;
                    cycles = 0;
                }
                else
                {
                    for (int i = 0; IsActive(module) && i < Inputs.Length; i++)
                    {
                        double value;
                        if (!module.TryRead(Inputs[i], maxAge, out value)) continue;
                        if (Math.Abs(value) > double.MaxValue / 2) continue;
                        double result = value * 2;
                        // Accept whole counts only. Never round an invalid count.
                        // 생산 수량은 정수만 받습니다. 소수는 반올림하지 않고 건너뜁니다.
                        if (Inputs[i] == Topic + "count")
                        {
                            if (value < 0 || value > 100 || value != (int)value) continue;
                            int produced = (int)value;
                            result = 100 - produced;
                        }
                        // A rejected write is skipped. The next cycle uses the latest sample.
                        // 쓰기에 실패하면 건너뛰고 다음 주기에 최신 샘플을 사용합니다.
                        if (!await module.PublishAsync(Outputs[i], result)) continue;
                    }

                    // Count control cycles even without input. The worker publishes the local Hz sample.
                    // 입력이 없어도 제어 주기마다 한 번만 셉니다. Hz 값은 작업자가 발행합니다.
                    cycles++;
                    long durationMs = now - windowStart;
                    if (durationMs >= 1000)
                    {
                        double hz = cycles * 1000.0 / durationMs;
                        windowStart = now;
                        cycles = 0;
                        await module.PublishAsync(Topic + "cycleHz", hz);
                    }
                }
                Thread.Sleep(1);
            }
        }

        private static bool IsActive(IRealLinkModule module)
        {
            return module.State == ModuleState.Running || module.State == ModuleState.Warning;
        }

        private static void RegisterHandlers(IMqtt module)
        {
            module.OnConnectedAsync += async e =>
            {
                // Objects become JSON. For JSON text, pass PayloadHelper.ParseJson(text).
                // 객체는 자동으로 JSON이 됩니다. 이미 JSON 문자열이면 PayloadHelper.ParseJson(text)를 넘기세요.
                await module.PublishAsync("b/test", new { from = "CSharpConsoleApp", value = 42 });
                module.Logger.LogInformation("Sampled module ready with {Count} inputs", Inputs.Length);
            };
            module.RequestReceivedAsync += e =>
                module.ReplyAsync(e.ApplicationMessage, new { from = "CSharpConsoleApp", received = true });
            // Text and JSON booleans use ordinary MQTT outside the numeric loop.
            // 문자열과 JSON 불리언은 숫자 제어 루프 밖에서 일반 MQTT로 처리합니다.
            module.OnMessageReceivedAsync += e =>
            {
                var message = e.ApplicationMessage;
                if (message.Topic == Topic + "enabled")
                {
                    string text = PayloadHelper.FromString(message);
                    if (text == "true" || text == "false")
                        return module.PublishAsync(Topic + "mode", text == "true" ? "AUTO" : "MANUAL");
                }
                else if (message.Topic == Topic + "recipe")
                {
                    string recipe = PayloadHelper.FromString(message);
                    if (!string.IsNullOrEmpty(recipe)) return module.PublishAsync(Topic + "activeRecipe", recipe);
                }
                else if (message.Topic == "a/test" || message.Topic == "b/test")
                    Console.WriteLine("{0}  {1}", message.Topic, PayloadHelper.FromString(message));
                return Task.CompletedTask;
            };
        }
    }
}
