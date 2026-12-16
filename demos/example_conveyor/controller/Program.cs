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

    // A pitch moves only after all occupied stations confirm the same piece IDs.
    // 사용 중인 모든 공정에서 해당 제품 번호를 확인한 후 한 피치 이동합니다.
    internal sealed class Sequence : Controller
    {
        private readonly string[] jobs = { "Feed", "Index", "Gauge", "Route", "Count" };
        private readonly int[] pieces = new int[5];
        private readonly bool[] confirmed = new bool[5];
        private readonly int[] lane = new int[Station.Total + 1];
        private int next;

        protected override void ResetProcess()
        {
            Array.Clear(pieces, 0, pieces.Length);
            Array.Clear(confirmed, 0, confirmed.Length);
            Array.Clear(lane, 0, lane.Length);
            next = 1;
            Status.Step = "Infeed ready";
            Status.Detail = "Accept width from 9.80 to 10.20 mm";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            if (pieces[0] == 0 && next <= Status.Total) pieces[0] = next++;
            bool canMove = true;
            Status.Step = "Transfer pitch " + (Status.Done + Math.Min(5, next - 1));
            for (int i = 0; i < pieces.Length; i++)
            {
                int part = pieces[i];
                Status.Labels[i] = part == 0 ? null : "P" + part.ToString("00");
                Status.Positions[i] = lane[part];
                if (part == 0 || confirmed[i]) continue;
                if (i == 1)
                {
                    // One 75 mm pitch per product.
                    // 제품마다 한 피치(75 mm)씩 전진합니다.
                    confirmed[i] = await Move(part * 75, token);
                    if (!confirmed[i]) canMove = false;
                    continue;
                }
                Reply reply = await Ask(Station.Devices[i], jobs[i], part, token, lane[part]);
                if (reply == null) { canMove = false; continue; }
                if (i == 2)
                {
                    lane[part] = reply.Value >= 980 && reply.Value <= 1020 ? 1 : 2;
                    Status.Detail = Status.Labels[i] + "   /   " + (reply.Value / 100.0).ToString("F2") + " mm";
                }
                else if ((i < 2 && reply.Value <= 0) || (i >= 3 && reply.Value != lane[part]))
                    throw new InvalidOperationException("E302 · Transfer not confirmed");
                confirmed[i] = true;
            }
            if (!canMove) return;
            if (pieces[4] != 0) Record(lane[pieces[4]]);
            for (int i = 4; i > 0; i--) pieces[i] = pieces[i - 1];
            pieces[0] = 0;
            Array.Clear(confirmed, 0, confirmed.Length);
            if (Status.Done == Status.Total) Array.Clear(Status.Labels, 0, Status.Labels.Length);
        }
    }
}
