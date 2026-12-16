using System;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace Equipment
{
    // Each device has one request in flight. A new ID supersedes any unfinished simulated operation.
    // 각 장치는 한 번에 한 작업을 처리합니다. 새 ID를 받으면 이전 모의 작업은 취소합니다.
    internal abstract class Device : RealLinkClient
    {
        private readonly string prefix;
        private readonly int duration;
        private TopicValue previous;
        private string lastId;

        protected Device(string role, string description, int milliseconds)
            : base(new RealLinkModuleConfig
            {
                ProjectName = Station.Project,
                ClientId = Station.Project + "_" + role,
                Description = description,
                IsAutoReconnect = true,
                SubscribeTopics = new[] { Station.Root + role + "/cmd" }
            })
        {
            prefix = Station.Root + role + "/";
            duration = milliseconds;
        }

        // Implement the device-specific observation here. Routing and grading belong to the controller.
        // 장치별 관측값만 구현합니다. 이송 순서와 최종 합불은 제어기가 결정합니다.
        protected virtual int Duration(Command request) { return duration; }
        protected abstract Reply Measure(Command request);
        protected virtual Task BeforeReplyAsync(Command request, Reply reply, CancellationToken token)
        {
            return Task.CompletedTask;
        }

        // The controller waits for a result before sending the next job to this device.
        // 제어기는 이 장치의 결과를 받은 다음에 새 작업을 보냅니다.
        private Command ReadCommand()
        {
            TopicValue sample;
            if (!TryRead(prefix + "cmd", out sample) || sample == previous) return null;
            previous = sample;
            if (sample.IsRetained || DateTimeOffset.UtcNow - sample.ReceivedAt >= TimeSpan.FromSeconds(2)) return null;

            var command = sample.ReadJson<Command>();
            if (command == null || string.IsNullOrWhiteSpace(command.Id) || command.Id == lastId) return null;
            lastId = command.Id;
            return command;
        }

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var clock = Stopwatch.StartNew();
            long next = 0;
            long finish = 0;
            Command work = null;
            Logger.LogInformation("Device ready on {Prefix}", prefix);
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (!IsConnected)
                    {
                        work = null;
                        await Task.Delay(100, token);
                        continue;
                    }

                    // Report availability even while waiting for a command.
                    // 명령 대기 중에도 제어기가 장치의 응답 여부를 알 수 있게 합니다.
                    if (clock.ElapsedMilliseconds >= next)
                    {
                        await PublishAsync(prefix + "ready", 1, cancellationToken: token);
                        next = clock.ElapsedMilliseconds + 600;
                    }

                    var command = ReadCommand();
                    if (command != null)
                    {
                        work = command.Name == "Cancel" ? null : command;
                        finish = clock.ElapsedMilliseconds + Duration(command);
                    }

                    // Echo the command ID so the controller can ignore late results.
                    // 늦게 도착한 결과를 구별할 수 있도록 명령 ID를 그대로 돌려줍니다.
                    if (work != null && clock.ElapsedMilliseconds >= finish)
                    {
                        var request = work;
                        work = null;
                        var reply = Measure(request);
                        reply.Id = request.Id;
                        reply.Number = request.Number;
                        if (reply.Error == null) await BeforeReplyAsync(request, reply, token);
                        await PublishAsync(prefix + "result", reply, MqttQualityOfServiceLevel.AtLeastOnce,
                            cancellationToken: token);
                    }
                }
                catch (Newtonsoft.Json.JsonException ex) { Logger.LogWarning(ex, "Invalid device command"); }
                catch (Exception ex) when (!token.IsCancellationRequested &&
                    (!IsConnected || ex is IOException || ex is OperationCanceledException))
                {
                    work = null;
                    Logger.LogWarning(ex, "Device connection interrupted");
                }
                await Task.Delay(25, token);
            }
        }
    }
}
