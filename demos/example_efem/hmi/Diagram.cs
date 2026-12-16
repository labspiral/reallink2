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
            // Both FOUP maps derive from confirmed placement, not from elapsed time.
            // 두 FOUP 맵은 경과 시간이 아닌 안착 확인 결과로 갱신합니다.
            bool carrying = s.Positions[1] >= 2;
            for (int port = 0; port < 2; port++)
            {
                int x = port == 0 ? 18 : 544;
                Box(dc, x, 12, 138, 235, Soft, 14);
                Label(dc, x + 69, 34, port == 0 ? "LP1   /   Source" : "LP2   /   Target", Ink);
                for (int slot = 0; slot < 25; slot++)
                {
                    int y = 56 + slot * 7;
                    bool filled = port == 0 ? slot >= s.Done + (carrying ? 1 : 0) && slot < s.Total : slot < s.Done;
                    Box(dc, x + 18, y, 102, 4, filled ? (port == 0 ? Blue : Teal) : Sky, 2);
                    if (slot == s.Done && slot < s.Total) Disc(dc, x + 9, y + 2, 3, Gold);
                }
            }
            Label(dc, 350, 26, "NOTCH ALIGNER", Muted, 13);
            Disc(dc, 350, 116, 71, Sky);
            Disc(dc, 350, 116, 59, Ink);
            Disc(dc, 350, 116, 37, Muted);
            Line(dc, 350, 44, 350, 72, Gold, 5);
            Label(dc, 350, 116, s.Positions[1] == 3 ? "SCAN" : "ALIGN", White);
            Box(dc, 228, 205, 244, 36, Soft);
            Label(dc, 350, 223, s.Labels[0] ?? "No wafer in transit", Ink, 16);
            Box(dc, 27, 268, 646, 18, Ink);
            Line(dc, 48, 277, 650, 277, Muted);
            double robot = 87 + Math.Max(0, Math.Min(760, s.AxisMm - 100)) * 526 / 760;
            Box(dc, robot - 36, 255, 72, 43, Teal);
            if (carrying)
            {
                Disc(dc, robot, 276, 21, Mint);
                Disc(dc, robot, 255, 3, Teal);
            }
            else Label(dc, robot, 276, "X", White);
            Label(dc, 100, 326, (s.Total - s.Done - (carrying ? 1 : 0)) + " remaining", Blue, 17);
            Label(dc, 350, 326, s.AxisMm.ToString("F1") + " mm", Ink, 18);
            Label(dc, 600, 326, s.Done + " placed", Teal, 17);
        }
    }
}
