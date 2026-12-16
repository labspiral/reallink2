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

    // Join both camera results by trigger before grading a panel.
    // 두 카메라의 트리거별 결과를 모두 받은 후 패널을 판정합니다.
    internal sealed class Sequence : Controller
    {
        private bool seated;
        private Reply left, right;

        protected override void ResetProcess()
        {
            seated = false;
            left = right = null;
            S.Step = "Panel ready";
            S.Detail = "Two 360 × 216 views per panel";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            int panel = S.Done + 1;
            if (!seated)
            {
                S.Step = "Index panel " + panel;
                if (!await Move(panel * 80, token)) return;
                S.Positions[2] = S.AxisMm;
                S.Labels[0] = S.Labels[1] = S.Labels[4] = S.Labels[5] = null;
                S.Positions[0] = S.Positions[1] = 0;
                S.Positions[3] = panel;
                seated = true;
            }
            S.Step = "Inspect panel " + panel;
            if (left == null) left = await Ask("left", "Capture", panel, token);
            if (right == null) right = await Ask("right", "Capture", panel, token);
            if (left == null || right == null) return;
            S.Labels[0] = left.Text;
            S.Labels[1] = right.Text;
            S.Labels[4] = left.Id;
            S.Labels[5] = right.Id;
            S.Positions[0] = left.Value;
            S.Positions[1] = right.Value;
            S.Detail = "Panel " + panel + "   /   " + left.Text + "   /   " + right.Text;
            Record(left.Value != 0 ? 2 : right.Value != 0 ? 3 : 1);
            left = right = null;
            seated = false;
        }
    }
}
