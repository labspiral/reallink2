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
            string[] names = { "Load", "Index", "Gauge", "Divert", "Unload" };
            Box(dc, 12, 114, 676, 93, Ink, 42);
            for (int i = 0; i < 21; i++) Box(dc, 41 + i * 30, 125, 14, 71, Muted);
            for (int i = 0; i < names.Length; i++)
            {
                int x = 78 + i * 136;
                Label(dc, x, 26, names[i], Ink, 17);
                Line(dc, x, 69, x, 110, Sky, 3);
                Box(dc, x - 35, 52, 70, 32, s.Labels[i] == null ? Soft : Mint);
                Label(dc, x, 68, "S0" + (i + 1), Teal, 13);
                if (s.Labels[i] == null) continue;
                Box(dc, x - 40, 133, 80, 55, s.Positions[i] == 2 ? Red : s.Positions[i] == 1 ? Teal : Blue);
                Label(dc, x, 160, s.Labels[i], White, 19);
            }
            Line(dc, 486, 207, 518, 255, Red, 4);
            Box(dc, 440, 243, 150, 38, Red);
            Label(dc, 515, 262, "REJECT    " + s.Rejected, White);
            Box(dc, 608, 229, 80, 52, Teal);
            Label(dc, 648, 255, "OK   " + (s.Done - s.Rejected), White);
            Label(dc, 152, 254, "Width   9.80 – 10.20 mm", Muted, 17);
            Grades(dc);
        }
    }
}
