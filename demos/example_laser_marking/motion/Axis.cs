using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace Equipment
{
    // The axis owns position and velocity. Batch sequencing belongs to the controller.
    // 위치와 이동 속도는 이 축에서 관리하고 공정 순서는 제어기가 결정합니다.
    internal static class Axis
    {
        private const string Prefix = Station.Root + Station.Axis + "/";

        internal static async Task RunCycleAsync(IRealLinkModule module, Task host, double home,
            double speed, int[] targets)
        {
            module.Logger.LogInformation("Sampled motion ready on {Axis}", Prefix);
            var clock = Stopwatch.StartNew();
            // Simulate a parked axis away from the reference switch.
            // 원점 센서에서 떨어진 대기 위치로 시작합니다.
            double position = home + speed * 0.7;
            bool homed = false;
            var maxAge = TimeSpan.FromMilliseconds(350);
            double previous = 0;
            for (;;)
            {
                if (host.IsCompleted) break;
                double now = clock.Elapsed.TotalSeconds;
                double elapsed = Math.Min(0.020, now - previous);
                previous = now;
                if (module.State == ModuleState.Running || module.State == ModuleState.Warning)
                {
                    // A stale command holds the axis. Publish only local samples from this loop.
                    // 지령이 만료되면 정지합니다. 루프에서는 로컬 샘플만 갱신합니다.
                    double order, completed = 0;
                    // Read the local sample. The last three digits give mm or 999 for Home. A new prefix means a new move.
                    // 로컬 샘플의 끝 세 자리는 위치(mm) 또는 원점 복귀(999)입니다. 앞자리는 이동마다 바뀌는 번호입니다.
                    bool fresh = module.TryRead(Prefix + "order", maxAge, out order);
                    if (fresh && order == -1) homed = false;
                    if (fresh && order >= 1000 && order <= int.MaxValue && Math.Floor(order) == order)
                    {
                        int target = (int)order % 1000;
                        bool seek = target == 999;
                        if (seek) target = (int)home;
                        if (seek || (homed && Array.IndexOf(targets, target) >= 0))
                        {
                            double distance = target - position;
                            double step = speed * elapsed;
                            if (Math.Abs(distance) <= step)
                            {
                                position = target;
                                completed = order;
                                if (seek) homed = true;
                            }
                            else position += Math.Sign(distance) * step;
                        }
                    }
                    await module.PublishAsync(Prefix + "position", position);
                    await module.PublishAsync(Prefix + "done", completed);
                    await module.PublishAsync(Prefix + "homed", homed ? 1.0 : 0.0);
                    await module.PublishAsync(Prefix + "ready", 1.0);
                }
                Thread.Sleep(1);
            }
        }
    }
}
