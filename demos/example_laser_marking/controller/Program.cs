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
            // ModuleHost connects the client and runs Controller.ExecuteAsync. Follow AdvanceAsync for the steps.
            // ModuleHost가 연결과 Controller.ExecuteAsync 실행을 맡습니다. 공정 순서는 AdvanceAsync에서 확인하세요.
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
            Status.Step = "Waiting for carrier";
            Status.Detail = "Load a pattern, align, mark and verify the code";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            int part = Status.Done + 1;
            Status.Positions[0] = step;
            Reply reply;
            switch (step)
            {
                case 0:
                    Status.Step = "Load pattern";
                    reply = await Ask("recipe", "Load", part, token);
                    if (reply == null) return;
                    Status.Labels[0] = reply.Text;
                    Status.Labels[1] = null;
                    Status.Positions[2] = 0;
                    Status.Detail = "Pattern " + reply.Value + "   /   " + reply.Text;
                    break;
                case 1:
                    Status.Step = "Index carrier";
                    if (!await Move(part * 30, token)) return;
                    Status.Positions[1] = Status.AxisMm;
                    break;
                case 2:
                    Status.Step = "Align fiducials";
                    reply = await Ask("vision", "Align", part, token);
                    if (reply == null) return;
                    if (Math.Abs((long)reply.Value) > 50) throw new InvalidOperationException("E203 · Offset too large");
                    Status.Positions[2] = reply.Value;
                    Status.Detail = "Alignment   " + reply.Value + " µm";
                    break;
                case 3:
                    Status.Step = "Simulate marking";
                    reply = await Ask("marker", "Mark", part, token, -(int)Status.Positions[2]);
                    if (reply == null) return;
                    Status.Detail = reply.Value + " virtual strokes";
                    break;
                default:
                    Status.Step = "Read back code";
                    reply = await Ask("vision", "Verify", part, token);
                    if (reply == null) return;
                    bool pass = reply.Text == Status.Labels[0] && reply.Value >= 90;
                    Status.Labels[1] = reply.Value + "%  ·  " + (pass ? "PASS" : "LOW CONTRAST");
                    Status.Detail = reply.Text + "   /   " + Status.Labels[1];
                    Record(pass ? 1 : 2);
                    step = 0;
                    return;
            }
            step++;
        }
    }
}
