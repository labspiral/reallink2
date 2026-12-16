using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

namespace WaferInspection.Motion
{
    internal static class Program
    {
        private static async Task Main()
        {
            // Motion owns the run sequence, interlocks, accepted map and lamp outputs.
            // 운전 순서와 인터록, 확정된 웨이퍼 맵과 램프 출력은 모션이 관리합니다.
            // Subscribe to operator commands and vision results. Only motion updates the wafer map.
            // 작업자 명령과 비전 결과를 구독합니다. 웨이퍼 맵은 모션만 갱신합니다.
            var config = new RealLinkModuleConfig
            {
                ClientId = "motion",
                ProjectName = "wafer_inspection",
                Description = "Move the XY stage, control the chuck and trigger one inspection per die.",
                IsAutoReconnect = true,
                SubscribeTopics = new[] { StationTopics.Control, StationTopics.Output, StationTopics.Simulate,
                    StationTopics.VisionReady, StationTopics.Result }
            };

            // Start the module once. Start on the HMI begins a scan, not another process.
            // 모듈은 한 번 실행합니다. HMI의 Start는 새 프로세스를 만들지 않고 검사를 시작합니다.
            Console.WriteLine("WI-01  |  XY stage  |  Start vision, then connect the HMI.");
            using (var motion = new MotionModule(config))
                await ModuleHost.RunAsync(motion);
        }
    }
}
