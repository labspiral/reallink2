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

    // Only this sequence can approve alignment and accept a verified serial.
    // 이 시퀀스만 정렬값과 판독 결과를 확인하고 합불을 판정합니다.
    internal sealed class Sequence : Controller
    {
        private int step;

        protected override void ResetProcess()
        {
            step = 0;
            S.Step = "Waiting for carrier";
            S.Detail = "Load a pattern, align, mark and verify the code";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            int part = S.Done + 1;
            S.Positions[0] = step;
            Reply reply;
            switch (step)
            {
                case 0:
                    S.Step = "Load pattern";
                    reply = await Ask("recipe", "Load", part, token);
                    if (reply == null) return;
                    S.Labels[0] = reply.Text;
                    S.Labels[1] = null;
                    S.Positions[2] = 0;
                    S.Detail = "Pattern " + reply.Value + "   /   " + reply.Text;
                    break;
                case 1:
                    S.Step = "Index carrier";
                    if (!await Move(part * 30, token)) return;
                    S.Positions[1] = S.AxisMm;
                    break;
                case 2:
                    S.Step = "Align fiducials";
                    reply = await Ask("vision", "Align", part, token);
                    if (reply == null) return;
                    if (Math.Abs((long)reply.Value) > 50) throw new InvalidOperationException("E203 · Offset too large");
                    S.Positions[2] = reply.Value;
                    S.Detail = "Alignment   " + reply.Value + " µm";
                    break;
                case 3:
                    S.Step = "Simulate marking";
                    reply = await Ask("marker", "Mark", part, token, -(int)S.Positions[2]);
                    if (reply == null) return;
                    S.Detail = reply.Value + " virtual strokes";
                    break;
                default:
                    S.Step = "Read back code";
                    reply = await Ask("vision", "Verify", part, token);
                    if (reply == null) return;
                    bool pass = reply.Text == S.Labels[0] && reply.Value >= 90;
                    S.Labels[1] = reply.Value + "%  ·  " + (pass ? "PASS" : "LOW CONTRAST");
                    S.Detail = reply.Text + "   /   " + S.Labels[1];
                    Record(pass ? 1 : 2);
                    step = 0;
                    return;
            }
            step++;
        }
    }
}
