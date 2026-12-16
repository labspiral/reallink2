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
            // Plot only completed samples. Missing measurements are never shown as zero pressure.
            // 확정된 값만 그립니다. 수신하지 못한 값을 압력 0으로 표시하지 않습니다.
            Box(dc, 12, 15, 435, 266, Soft);
            Label(dc, 116, 41, "Pressure   /   kPa", Ink, 17);
            for (int k = 0; k <= 100; k += 25)
            {
                Label(dc, 44, 248 - k * 1.78, k.ToString(), Muted, 13);
                Line(dc, 70, 248 - k * 1.78, 421, 248 - k * 1.78, Sky, 1);
            }
            if (s.Positions[0] > 0)
                Box(dc, 70, 248 - (s.Positions[0] + 3) * 1.78, 351, 11, Mint, 1);
            for (int i = 0; i < s.Done; i++)
            {
                double height = Math.Max(0, Math.Min(100, s.Positions[i + 1])) * 1.78;
                Box(dc, 90 + i * 70, 248 - height, 35, height, s.Grades[i] == 1 ? Teal : Red, 4);
                Label(dc, 108 + i * 70, 230 - height, s.Positions[i + 1].ToString(), Ink);
            }
            Box(dc, 467, 15, 221, 266, Ink);
            Label(dc, 577, 42, "HOLDING REGISTERS", Sky, 13);
            string[] names = { "HR0    Cycle", "HR1    Pressure", "HR2    Ready" };
            string[] values = { s.Labels[0] ?? "—", s.Done == 0 ? "—" : s.Positions[s.Done] + " kPa",
                Array.IndexOf(s.Missing, "modbus") < 0 ? "1" : "—" };
            for (int i = 0; i < 3; i++)
            {
                Label(dc, 577, 79 + i * 69, names[i], Sky);
                Label(dc, 577, 106 + i * 69, values[i], Mint, 22);
            }
            Grades(dc);
        }
    }
}
