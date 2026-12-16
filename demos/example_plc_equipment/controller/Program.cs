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

    // Require both the cycle acknowledgment and its matching Modbus measurement.
    // 사이클 응답과 같은 번호의 Modbus 측정값을 모두 확인합니다.
    internal sealed class Sequence : Controller
    {
        private int ticket;
        private bool acknowledged;
        private bool indexed;
        private readonly System.Diagnostics.Stopwatch age = new System.Diagnostics.Stopwatch();

        private sealed class Reading
        {
            public string Quality { get; set; }
            public uint? Value { get; set; }
        }

        private bool Read(string tag, out uint value)
        {
            TopicValue sample;
            value = 0;
            if (!TryRead(Root + "feedback/" + tag, out sample) || sample.IsRetained ||
                DateTimeOffset.UtcNow - sample.ReceivedAt > TimeSpan.FromSeconds(2)) return false;
            var reading = sample.ReadJson<Reading>();
            if (reading == null || reading.Quality != "Good" || reading.Value == null) return false;
            value = reading.Value.Value;
            return true;
        }

        protected override bool Ready(string role)
        {
            uint ready, sample;
            if (role != "modbus") return base.Ready(role);
            return Read("status", out ready) && ready == 1 && Read("sample", out sample);
        }

        protected override void ResetProcess()
        {
            indexed = acknowledged = false;
            ticket = new Random().Next(1, 60000);
            S.Positions[0] = S.Recipe == "85 kPa" ? 85 : 60;
            S.Step = "Press ready";
            S.Detail = "Read HR0–HR2 through the Modbus gateway";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            if (!indexed)
            {
                S.Step = "Position fixture";
                if (!await Move((S.Done + 1) * 50, token)) return;
                indexed = true;
            }
            if (!acknowledged)
            {
                S.Step = "Press cycle " + (S.Done + 1);
                var reply = await Ask("plc", "Press", S.Done + 1, token, ticket);
                if (reply == null) return;
                if (reply.Value != ticket) throw new InvalidOperationException("E602 · Cycle ID mismatch");
                acknowledged = true;
                age.Restart();
            }
            S.Step = "Verify HR0 + HR1";
            // The high word identifies this operation. Never grade two independently cached words.
            // 상위 워드가 이번 작업의 번호입니다. 따로 캐시된 두 값을 조합해 판정하지 않습니다.
            uint sample;
            if (!Read("sample", out sample) || sample >> 16 != ticket)
            {
                if (age.ElapsedMilliseconds > 2000) throw new InvalidOperationException("E603 · Stale register");
                return;
            }
            int pressure = (int)(sample & 65535);
            S.Positions[S.Done + 1] = pressure;
            S.Labels[0] = ticket.ToString();
            S.Detail = "Cycle " + ticket + "   /   " + pressure + " kPa";
            Record(Math.Abs(pressure - S.Positions[0]) <= 3 ? 1 : 2);
            indexed = acknowledged = false;
            ticket++;
        }
    }
}
