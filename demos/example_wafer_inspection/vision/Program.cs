using System;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace WaferInspection.Vision
{
    internal static class Program
    {
        private static async Task Main()
        {
            // Vision listens only for camera triggers. It never moves the stage or changes the lamp.
            // 비전은 촬영 요청만 구독합니다. 스테이지 이송이나 램프 출력에는 관여하지 않습니다.
            // Subscribe to one trigger. Return the same die ID with the measured bin code.
            // 촬영 요청을 구독하고 같은 다이 ID와 측정한 빈 코드를 돌려줍니다.
            var config = new RealLinkModuleConfig
            {
                ClientId = "vision",
                ProjectName = "wafer_inspection",
                Description = "Capture each die and classify scratches, particles and edge chips.",
                IsAutoReconnect = true,
                SubscribeTopics = new[] { StationTopics.Trigger }
            };
            Console.WriteLine("WI-01  |  CAM 01  |  Waiting for a stage trigger.");
            using (var camera = new VisionModule(config))
                await ModuleHost.RunAsync(camera);
        }
    }

    internal sealed class VisionModule : RealLinkClient
    {
        private TopicValue previous;
        private string lastId;

        public VisionModule(RealLinkModuleConfig config) : base(config) { }

        /// <summary>
        /// Announce camera availability and answer each new trigger once.<br/>
        /// 카메라가 준비되었음을 주기적으로 알리고 새 촬영 요청마다 한 번 응답합니다.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var clock = Stopwatch.StartNew();
            long nextHeartbeat = 0;
            while (!token.IsCancellationRequested)
            {
                try
                {
                    if (IsConnected && clock.ElapsedMilliseconds >= nextHeartbeat)
                    {
                        await PublishAsync(StationTopics.VisionReady, 1, MqttQualityOfServiceLevel.AtLeastOnce,
                            cancellationToken: token);
                        nextHeartbeat = clock.ElapsedMilliseconds + 750;
                    }

                    Frame frame = IsConnected ? ReadTrigger() : null;
                    if (frame != null) await InspectAsync(frame, token);
                }
                catch (JsonException ex) { Logger.LogWarning(ex, "Invalid camera trigger."); }
                catch (Exception ex) when (!token.IsCancellationRequested &&
                    (!IsConnected || ex is IOException || ex is OperationCanceledException))
                {
                    Logger.LogWarning(ex, "Camera connection interrupted.");
                    await Task.Delay(250, token);
                }
                await Task.Delay(15, token);
            }
        }

        // Motion waits for our answer before sending another trigger, so one cached value is enough.
        // 모션은 판정이 끝나야 다음 촬영을 요청합니다. 따라서 최신 요청 한 건만 읽으면 됩니다.
        private Frame ReadTrigger()
        {
            TopicValue item;
            if (!TryRead(StationTopics.Trigger, out item) || item == previous) return null;
            previous = item;
            if (item.IsRetained || DateTimeOffset.UtcNow - item.ReceivedAt >= TimeSpan.FromSeconds(1)) return null;

            Frame frame = JsonSerializer.Deserialize<Frame>(item.Text);
            if (frame == null || string.IsNullOrWhiteSpace(frame.CaptureId) || lastId == frame.CaptureId)
                return null;
            lastId = frame.CaptureId;
            return frame;
        }

        private async Task InspectAsync(Frame frame, CancellationToken token)
        {
            // Suppress one reply to test the motion controller's actual timeout.
            // 응답 한 건을 생략해 모션 모듈의 실제 타임아웃 처리를 시험합니다.
            if (frame.DropFrame)
            {
                Logger.LogWarning("Simulated missing frame {Number}", frame.Number);
                return;
            }

            // Replace this delay and grading rule with your camera and inspection algorithm.
            // 지연과 판정 규칙을 실제 카메라 촬영 및 검사 알고리즘으로 교체하세요.
            await Task.Delay(90, token);
            if (frame.Number % 23 == 4) frame.Bin = 2;       // Scratch / 스크래치
            else if (frame.Number % 31 == 12) frame.Bin = 3; // Particle / 이물
            else if (frame.Number % 47 == 17) frame.Bin = 4; // Edge chip / 깨짐
            else frame.Bin = 1;                              // Good / 정상

            // Keep CaptureId and the die coordinates unchanged. Motion decides pass or fail.
            // 촬영 ID와 다이 좌표는 그대로 반환합니다. 합불은 모션이 판정합니다.
            if (!IsConnected) return;
            frame.Verdict = null;
            await PublishAsync(StationTopics.Result, frame, MqttQualityOfServiceLevel.AtLeastOnce,
                cancellationToken: token);
            if (frame.Bin != 1)
                Console.WriteLine("{0}  die {1}  bin {2}  {3}", frame.WaferId, frame.Number, frame.Bin, frame.Defect);
        }
    }
}
