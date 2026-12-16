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

    // The equipment owns processing. The host exercises remote start and checks the count over HSMS.
    // 장비가 공정을 결정합니다. 호스트는 HSMS를 통해 원격 시작과 수량 조회를 시험합니다.
    internal sealed class Sequence : Controller
    {
        private string lastCommunication;
        private string lastControl;
        private string lastProcessing;
        private bool lastWaiting;
        private bool sent;
        private bool indexed;
        private readonly System.Diagnostics.Stopwatch timer = new System.Diagnostics.Stopwatch();
        private readonly System.Diagnostics.Stopwatch heartbeat = new System.Diagnostics.Stopwatch();

        protected override bool Ready(string role)
        {
            double online;
            return role == "secsgem" ? Status.GemCommunication == "Communicating" && TryRead(Root + "feedback/online", TimeSpan.FromSeconds(2), out online)
                && online == 1 : base.Ready(role);
        }

        protected override void ResetProcess()
        {
            sent = indexed = false;
            timer.Reset();
            heartbeat.Reset();
            Status.Step = "Online standby";
            Status.Detail = "S1F13 establish   /   S1F17 online";
        }

        protected override async Task MonitorAsync(CancellationToken token)
        {
            // Withdraw permission on a mode change or cancellation without waiting for the next heartbeat.
            // 모드 전환이나 취소 시 다음 주기까지 기다리지 않고 허가를 해제합니다.
            bool remote = Status.GemControl == "Online Remote";
            if (lastCommunication == Status.GemCommunication && lastControl == Status.GemControl &&
                lastProcessing == Status.EquipmentProcessingState && lastWaiting == Status.WaitingForStart &&
                heartbeat.IsRunning && heartbeat.ElapsedMilliseconds < 300) return;
            lastCommunication = Status.GemCommunication;
            lastControl = Status.GemControl;
            lastProcessing = Status.EquipmentProcessingState;
            lastWaiting = Status.WaitingForStart;
            heartbeat.Restart();
            double number;
            if (TryRead(Root + "feedback/event", TimeSpan.FromHours(1), out number)) Status.Positions[1] = number;
            if (TryRead(Root + "feedback/alarm", TimeSpan.FromHours(1), out number)) Status.Positions[2] = number;
            await PublishAsync(Root + "gem/count", sent ? Status.Done + 1 : Status.Done, Qos, cancellationToken: token);
            // The gateway reads the JSON value field for ASCII status variables.
            // 게이트웨이는 ASCII 상태 변수의 문자열을 JSON의 value 필드에서 읽습니다.
            await PublishAsync(Root + "gem/state", new { value = Status.Phase }, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/communication", new { value = Status.GemCommunication }, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/control", new { value = Status.GemControl }, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/processing", new { value = Status.EquipmentProcessingState }, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/remote", remote, Qos, cancellationToken: token);
            if (!Status.WaitingForStart)
                await PublishAsync(Root + "gem/startEnabled", false, Qos, cancellationToken: token);
            await PublishAsync(Root + "gem/alarm", Status.Fault != null, Qos, cancellationToken: token);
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
                Status.Step = "Index unit " + (Status.Done + 1);
                if (!await Move((Status.Done + 1) * 60, token)) return;
                indexed = true;
                timer.Restart();
            }
            if (!sent)
            {
                Status.Step = "Process unit " + (Status.Done + 1);
                if (timer.ElapsedMilliseconds < 840) return;
                await PublishAsync(Root + "gem/count", Status.Done + 1, Qos, cancellationToken: token);
                await PublishAsync(Root + "gem/finished", "UNIT-" + (Status.Done + 1), Qos, cancellationToken: token);
                sent = true;
                timer.Restart();
            }
            Status.Step = "S1F3   /   SVID 101, 105–107";
            if (timer.ElapsedMilliseconds < 260) return;
            var reply = await Ask("host", "Query", Status.Done + 1, token);
            if (reply == null) return;
            Status.Positions[0] = reply.Value;
            if (reply.Value != Status.Done + 1) throw new InvalidOperationException("E402 · Host count mismatch");
            Status.Detail = "S1F4   /   SVID 101 = " + reply.Value + "   ·   " + reply.Text;
            Record(1);
            sent = indexed = false;
            timer.Restart();
        }
    }
}
