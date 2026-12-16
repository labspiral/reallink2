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
            : base(Link.Configure(role, description, Link.Root + role + "/cmd"))
        {
            prefix = Link.Root + role + "/";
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
                    if (!IsConnected) work = null;
                    else
                    {
                        if (clock.ElapsedMilliseconds >= next)
                        {
                            await PublishAsync(prefix + "ready", 1, cancellationToken: token);
                            next = clock.ElapsedMilliseconds + 600;
                        }
                        TopicValue sample;
                        if (TryRead(prefix + "cmd", out sample) && sample != previous)
                        {
                            previous = sample;
                            if (!sample.IsRetained && DateTimeOffset.UtcNow - sample.ReceivedAt < TimeSpan.FromSeconds(2))
                            {
                                var request = sample.ReadJson<Command>();
                                if (request != null && !string.IsNullOrWhiteSpace(request.Id) && request.Id != lastId)
                                {
                                    lastId = request.Id;
                                    work = request.Name == "Cancel" ? null : request;
                                    finish = clock.ElapsedMilliseconds + Duration(request);
                                }
                            }
                        }
                        if (work != null && clock.ElapsedMilliseconds >= finish)
                        {
                            Command request = work;
                            work = null;
                            Reply reply = Measure(request);
                            reply.Id = request.Id;
                            reply.Number = request.Number;
                            if (reply.Error == null) await BeforeReplyAsync(request, reply, token);
                            await PublishAsync(prefix + "result", reply, MqttQualityOfServiceLevel.AtLeastOnce,
                                cancellationToken: token);
                        }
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
