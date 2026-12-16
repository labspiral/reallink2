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
            Status.Step = "Panel ready";
            Status.Detail = "Two 360 × 216 views per panel";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            int panel = Status.Done + 1;
            if (!seated)
            {
                Status.Step = "Index panel " + panel;
                if (!await Move(panel * 80, token)) return;
                Status.Positions[2] = Status.AxisMm;
                Status.Labels[0] = Status.Labels[1] = Status.Labels[4] = Status.Labels[5] = null;
                Status.Positions[0] = Status.Positions[1] = 0;
                Status.Positions[3] = panel;
                seated = true;
            }
            Status.Step = "Inspect panel " + panel;
            if (left == null) left = await Ask("left", "Capture", panel, token);
            if (right == null) right = await Ask("right", "Capture", panel, token);
            if (left == null || right == null) return;
            Status.Labels[0] = left.Text;
            Status.Labels[1] = right.Text;
            Status.Labels[4] = left.Id;
            Status.Labels[5] = right.Id;
            Status.Positions[0] = left.Value;
            Status.Positions[1] = right.Value;
            Status.Detail = "Panel " + panel + "   /   " + left.Text + "   /   " + right.Text;
            Record(left.Value != 0 ? 2 : right.Value != 0 ? 3 : 1);
            left = right = null;
            seated = false;
        }
    }
}
