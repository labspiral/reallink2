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
            // Show the HSMS host's own observations separately from the equipment values.
            // 호스트가 HSMS로 확인한 값을 장비 자체 수량과 분리해서 표시합니다.
            string[] systems = { "Factory host", "SECS/GEM", "Equipment" };
            string[] roles = { s.GemControl == "Offline" ? "Offline" : "HSMS active", s.GemControl, s.Recipe };
            for (int i = 0; i < 3; i++)
            {
                int x = 12 + i * 246;
                Box(dc, x, 24, 183, 106, i == 1 ? Ink : Soft);
                Label(dc, x + 91, 59, systems[i], i == 1 ? White : Ink, 20);
                Label(dc, x + 91, 96, roles[i], i == 1 ? Mint : Muted, 15);
                if (i != 2)
                {
                    Label(dc, x + 215, 56, i == 0 ? "HSMS" : "RL2", Muted, 13);
                    Label(dc, x + 215, 84, "⇄", Teal, 30);
                }
            }
            string[] ids = { "SVID 101", "CEID 1001", "Last ALID" };
            string[] hints = { "Host count", "Reports received", "Alarm ID" };
            for (int i = 0; i < 3; i++)
            {
                int x = 12 + i * 230;
                Box(dc, x, 154, 214, 107, Soft);
                Label(dc, x + 107, 176, ids[i], Muted, 13);
                Label(dc, x + 107, 207, i == 2 && s.Positions[i] == 0 ? "—" : s.Positions[i].ToString(),
                    i == 2 && s.Fault != null ? Red : Teal, 26);
                Label(dc, x + 107, 241, hints[i], Muted, 13);
            }
            Label(dc, 350, 281, s.Labels[0] ?? "S1F3  /  S1F4   ·   S6F11  /  S6F12", Ink);
            Grades(dc);
        }
    }
}
