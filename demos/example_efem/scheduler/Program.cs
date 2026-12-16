using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        private static async Task Main()
        {
            using (var controller = new Sequence())
                await ModuleHost.RunAsync(controller);
        }
    }

    // The scheduler owns the slot map. Only the selected axis module moves the robot.
    // 스케줄러가 슬롯 맵을 관리합니다. 선택한 모션 모듈만 이송을 담당합니다.
    internal sealed class Sequence : Controller
    {
        private int step;

        protected override void ResetProcess()
        {
            step = 0;
            S.Total = S.Recipe == "5 wafers" ? 5 : 25;
            S.Step = "Source FOUP";
            S.Detail = "Pick from LP1, align the notch, place in LP2";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            int slot = S.Done + 1;
            S.Labels[0] = "W" + slot.ToString("000") + "   /   Slot " + slot.ToString("00");
            S.Positions[1] = step;
            Reply sensor;
            switch (step)
            {
                case 0:
                    S.Step = "Move to LP1";
                    if (await Move(100, token)) step++;
                    break;
                case 1:
                    S.Step = "Pick wafer";
                    sensor = await Ask("loadport1", "Pick", slot, token);
                    if (sensor == null) return;
                    if (sensor.Value != 1) throw new InvalidOperationException("E104 · Pick failed");
                    S.Detail = sensor.Text;
                    step++;
                    break;
                case 2:
                    S.Step = "Transfer to aligner";
                    if (await Move(480, token)) step++;
                    break;
                case 3:
                    S.Step = "Align notch";
                    sensor = await Ask("aligner", "Align", slot, token);
                    if (sensor == null) return;
                    S.Detail = "Notch offset   " + (sensor.Value / 100.0).ToString("F2") + "°";
                    if (Math.Abs(sensor.Value) > 50) throw new InvalidOperationException("E105 · Alignment limit");
                    step++;
                    break;
                case 4:
                    S.Step = "Move to LP2";
                    if (await Move(860, token)) step++;
                    break;
                case 5:
                    S.Step = "Place wafer";
                    sensor = await Ask("loadport2", "Place", slot, token);
                    if (sensor == null) return;
                    if (sensor.Value != 1) throw new InvalidOperationException("E106 · Placement not confirmed");
                    S.Detail = sensor.Text;
                    Record(1);
                    step = 0;
                    S.Positions[1] = 0;
                    break;
            }
        }
    }
}
