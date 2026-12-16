using System;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        // Select either this program or the C++ build in Launcher. Both own the same axis.
        // 런처에서 이 프로그램 또는 C++ 빌드 하나를 선택합니다. 같은 축을 담당합니다.
        private static async Task Main()
        {
            const string axis = Station.Root + Station.Axis + "/";
            // Register one input and four outputs. The cycle uses local samples.
            // 입력 한 개와 출력 네 개를 등록합니다. 축 루프는 로컬 샘플을 사용합니다.
            var config = new RealLinkSampledModuleConfig(
                new[] { axis + "order" },
                new[] { axis + "position", axis + "done", axis + "homed", axis + "ready" },
                publishInterval: TimeSpan.FromMilliseconds(25), maxOutputAge: TimeSpan.FromMilliseconds(100))
            {
                ProjectName = Station.Project, ClientId = "laser_marking_motion",
                Description = "Laser marking · C# Sampled motion.", IsAutoReconnect = true
            };
            using (var module = RealLinkFactory.Create(config))
            {
                Task host = ModuleHost.RunAsync(module);
                await Axis.RunCycleAsync(module, host, 0, 90, new[] { 30, 60, 90, 120, 150, 180 });
                await host;
            }
        }
    }
}
