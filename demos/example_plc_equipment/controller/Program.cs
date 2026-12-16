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
            Status.Positions[0] = Status.Recipe == "85 kPa" ? 85 : 60;
            Status.Step = "Press ready";
            Status.Detail = "Read HR0–HR2 through the Modbus gateway";
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            if (!indexed)
            {
                Status.Step = "Position fixture";
                if (!await Move((Status.Done + 1) * 50, token)) return;
                indexed = true;
            }
            if (!acknowledged)
            {
                Status.Step = "Press cycle " + (Status.Done + 1);
                var reply = await Ask("plc", "Press", Status.Done + 1, token, ticket);
                if (reply == null) return;
                if (reply.Value != ticket) throw new InvalidOperationException("E602 · Cycle ID mismatch");
                acknowledged = true;
                age.Restart();
            }
            Status.Step = "Verify HR0 + HR1";
            // The high word identifies this operation. Never grade two independently cached words.
            // 상위 워드가 이번 작업의 번호입니다. 따로 캐시된 두 값을 조합해 판정하지 않습니다.
            uint sample;
            if (!Read("sample", out sample) || sample >> 16 != ticket)
            {
                if (age.ElapsedMilliseconds > 2000) throw new InvalidOperationException("E603 · Stale register");
                return;
            }
            int pressure = (int)(sample & 65535);
            Status.Positions[Status.Done + 1] = pressure;
            Status.Labels[0] = ticket.ToString();
            Status.Detail = "Cycle " + ticket + "   /   " + pressure + " kPa";
            Record(Math.Abs(pressure - Status.Positions[0]) <= 3 ? 1 : 2);
            indexed = acknowledged = false;
            ticket++;
        }
    }
}
