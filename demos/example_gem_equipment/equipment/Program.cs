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

    // The equipment owns processing. The host exercises remote start and checks the count over HSMS.
    // 장비가 공정을 결정합니다. 호스트는 HSMS를 통해 원격 시작과 수량 조회를 시험합니다.
    internal sealed class Sequence : Controller
    {
        private bool lastRemote;
        private bool lastWaiting;
        private bool sent;
        private bool indexed;
        private readonly System.Diagnostics.Stopwatch timer = new System.Diagnostics.Stopwatch();
        private readonly System.Diagnostics.Stopwatch heartbeat = new System.Diagnostics.Stopwatch();

        protected override bool Ready(string role)
        {
            double online;
            return role == "secsgem" ? TryRead(Root + "feedback/online", TimeSpan.FromSeconds(2), out online)
                && online == 1 : base.Ready(role);
        }

        protected override void ResetProcess()
        {
            sent = indexed = false;
            timer.Reset();
            heartbeat.Reset();
            S.Step = "Online standby";
            S.Detail = "S1F13 establish   /   S1F17 online";
        }

        protected override async Task MonitorAsync(CancellationToken token)
        {
            // Withdraw permission on a mode change or cancellation without waiting for the next heartbeat.
            // 모드 전환이나 취소 시 다음 주기까지 기다리지 않고 허가를 해제합니다.
            bool remote = S.GemControl == "Online Remote";
            if (lastRemote == remote && lastWaiting == S.WaitingForStart &&
                heartbeat.IsRunning && heartbeat.ElapsedMilliseconds < 300) return;
            lastRemote = remote;
            lastWaiting = S.WaitingForStart;
            heartbeat.Restart();
            double number;
            if (TryRead(Root + "feedback/event", TimeSpan.FromHours(1), out number)) S.Positions[1] = number;
            if (TryRead(Root + "feedback/alarm", TimeSpan.FromHours(1), out number)) S.Positions[2] = number;
            await PublishAsync(Root + "gem/count", sent ? S.Done + 1 : S.Done, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/state", S.Phase, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/remote", remote, Qos, cancellationToken: token);
            if (!S.WaitingForStart)
                await PublishAsync(Root + "gem/startEnabled", false, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/alarm", S.Fault != null, Qos, cancellationToken: token);
        }

        protected override Task HaltAsync(CancellationToken token)
        {
            heartbeat.Reset();
            timer.Reset();
            return Task.CompletedTask;
        }

        protected override async Task AdvanceAsync(CancellationToken token)
        {
            if (!timer.IsRunning) { timer.Start(); heartbeat.Reset(); return; }
            // Keep the displayed count tied to S1F4, not to the last value we published.
            // 화면의 호스트 수량은 마지막 발행값이 아니라 S1F4에서 읽은 값입니다.
            if (!indexed)
            {
                S.Step = "Index unit " + (S.Done + 1);
                if (!await Move((S.Done + 1) * 60, token)) return;
                indexed = true;
                timer.Restart();
            }
            if (!sent)
            {
                S.Step = "Process unit " + (S.Done + 1);
                if (timer.ElapsedMilliseconds < 840) return;
                await PublishAsync(Root + "gem/count", S.Done + 1, Qos, cancellationToken: token);
                await PublishAsync(Root + "gem/finished", "UNIT-" + (S.Done + 1), Qos, cancellationToken: token);
                sent = true;
                timer.Restart();
            }
            S.Step = "S1F3   /   Read SVID 101";
            if (timer.ElapsedMilliseconds < 260) return;
            var reply = await Ask("host", "Query", S.Done + 1, token);
            if (reply == null) return;
            S.Positions[0] = reply.Value;
            if (reply.Value != S.Done + 1) throw new InvalidOperationException("E402 · Host count mismatch");
            S.Detail = "S1F4   /   SVID 101 = " + reply.Value;
            Record(1);
            sent = indexed = false;
            timer.Restart();
        }
    }
}
