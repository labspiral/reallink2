using System;
using System.Windows;
using System.Windows.Media;

namespace Equipment
{
    public sealed partial class Diagram
    {

        protected override void OnRender(DrawingContext dc)
        {
            Snapshot s = state;
            // Preview the simulated serial after the marker reports completion.
            // 마킹 완료 응답을 받은 뒤 가상 인쇄 결과를 표시합니다.
            string[] steps = { "Pattern", "Index", "Align", "Mark", "Read back" };
            for (int i = 0; i < steps.Length; i++)
            {
                bool active = s.Phase == "Running" && s.Positions[0] == i;
                Box(dc, 14 + i * 136, 12, 128, 37, active ? Teal : Soft);
                Label(dc, 78 + i * 136, 30, steps[i], active ? White : Muted, 15);
            }
            Box(dc, 48, 71, 604, 188, Ink, 16);
            Box(dc, 66, 88, 568, 154, Sky);
            foreach (int x in new[] { 91, 609 })
                foreach (int y in new[] { 113, 217 })
                {
                    Disc(dc, x, y, 10, Muted);
                    Disc(dc, x, y, 5, White);
                }
            Box(dc, 160, 110, 380, 110, White);
            bool marked = s.Positions[0] >= 4 || s.Labels[1] != null;
            Label(dc, 350, 162, marked ? s.Labels[0] : s.Step, marked ? Ink : Muted, marked ? 38 : 21);
            if (s.Positions[0] == 3)
                for (int line = 0; line < 4; line++) Line(dc, 224, 189 + line * 4, 475, 189 + line * 4, Teal);
            Label(dc, 176, 280, "Offset    " + s.Positions[2] + " µm", Muted);
            Label(dc, 500, 280, s.Labels[1] ?? "Awaiting verification", s.Labels[1] == null ? Muted :
                s.Labels[1].Contains("PASS") ? Teal : Red);
            Grades(dc);
        }
    }
}
