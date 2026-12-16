using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace Equipment
{
    // One loop owns the equipment state. Network callbacks never move the equipment.
    // 제어 루프 한 곳에서만 장비 상태를 바꿉니다. 통신 콜백에서는 장치를 움직이지 않습니다.
    internal abstract class Controller : RealLinkClient
    {
        private sealed class Pending
        {
            public Command Request;
            public Stopwatch Age = Stopwatch.StartNew();
        }

        private readonly Dictionary<string, Pending> waiting = new Dictionary<string, Pending>();
        private readonly ConcurrentQueue<Command> commands = new ConcurrentQueue<Command>();
        private readonly Queue<string> recent = new Queue<string>();
        private volatile bool disconnected;
        protected Snapshot S = new Snapshot();
        protected const string Root = Link.Root;
        protected const MqttQualityOfServiceLevel Qos = MqttQualityOfServiceLevel.AtLeastOnce;

        private const string Axis = Root + Station.Axis + "/";
        private readonly Stopwatch travel = new Stopwatch();
        private int ticket = new Random().Next(1, 500000);
        private int order;
        private string remoteId;
        private readonly Stopwatch remoteWait = new Stopwatch();

        protected Controller() : base(Link.Configure(Station.Owner, Station.Title + " sequence and interlocks",
            Root + "control/cmd", Root + "+/ready", Root + "+/result", Root + "feedback/#",
            Root + "gem/remote/start", Axis + "position", Axis + "done", Axis + "homed"))
        {
            OnDisconnectedAsync += e => { disconnected = true; return Task.CompletedTask; };
            OnMessageReceivedAsync += e =>
            {
                var message = e.ApplicationMessage;
                if (!message.Retain && message.Topic == Root + "control/cmd" && commands.Count < 32)
                {
                    try
                    {
                        var cmd = Newtonsoft.Json.JsonConvert.DeserializeObject<Command>(PayloadHelper.FromString(message));
                        if (cmd != null && !string.IsNullOrWhiteSpace(cmd.Id) && cmd.Id.Length <= 64)
                            commands.Enqueue(cmd);
                    }
                    catch (Newtonsoft.Json.JsonException ex) { Logger.LogWarning(ex, "Invalid control command"); }
                }
                return Task.CompletedTask;
            };
        }

        protected abstract void ResetProcess();
        protected abstract Task AdvanceAsync(CancellationToken token);
        protected virtual Task MonitorAsync(CancellationToken token) { return Task.CompletedTask; }
        protected virtual Task HaltAsync(CancellationToken token) { return Task.CompletedTask; }

        // Call once per tick until a matching reply arrives. Never wait for a device in the control loop.
        // 매 반복에서 한 번씩 확인합니다. 장치 응답을 기다리는 동안에도 정지 요청을 처리합니다.
        protected async Task<Reply> Ask(string device, string operation, int number, CancellationToken token, int value = 0)
        {
            Pending pending;
            if (!waiting.TryGetValue(device, out pending))
            {
                var command = new Command { Id = Guid.NewGuid().ToString("N"), Name = operation,
                    Number = number, Recipe = S.Recipe, Value = value };
                waiting[device] = new Pending { Request = command };
                await PublishAsync(Root + device + "/cmd", command, Qos, cancellationToken: token);
                return null;
            }
            if (pending.Age.Elapsed.TotalSeconds > 4) throw new InvalidOperationException(device + " response timeout");
            TopicValue item;
            if (!TryRead(Root + device + "/result", out item) || item.IsRetained) return null;
            var reply = item.ReadJson<Reply>();
            if (reply == null || reply.Id != pending.Request.Id || reply.Number != number) return null;
            waiting.Remove(device);
            if (!string.IsNullOrEmpty(reply.Error)) throw new InvalidOperationException(device + " · " + reply.Error);
            return reply;
        }

        protected void Record(int grade)
        {
            S.Grades[S.Done++] = grade;
            if (grade != 1) S.Rejected++;
            if (S.Done == S.Total) S.Phase = "Complete";
        }

        protected virtual bool Ready(string role)
        {
            double bit;
            return TryRead(Root + role + "/ready", TimeSpan.FromSeconds(3), out bit) && bit == 1;
        }

        // One numeric sample carries the ticket and destination. 999 requests the reference switch.
        // 숫자 하나로 이동 번호와 목표 위치를 함께 전달합니다. 999는 원점 복귀 요청입니다.
        protected async Task<bool> Move(int target, CancellationToken token)
        {
            if (order == 0)
            {
                if (++ticket > 2000000) ticket = 1;
                order = ticket * 1000 + target;
                travel.Restart();
            }
            if (travel.ElapsedMilliseconds > 4500) throw new InvalidOperationException("Axis timeout");
            await PublishAsync(Axis + "order", order, cancellationToken: token);
            double done, homed;
            var age = TimeSpan.FromMilliseconds(400);
            if (!TryRead(Axis + "done", age, out done) || done != order ||
                !TryRead(Axis + "homed", age, out homed) || homed != 1 ||
                Math.Abs(S.AxisMm - (target == 999 ? Station.Home : target)) > 0.1) return false;
            order = 0;
            return true;
        }

        private void RefreshStatus()
        {
            S.Missing = Array.FindAll(Station.Devices, role => !Ready(role));
            double mm, homed;
            if (TryRead(Axis + "position", TimeSpan.FromMilliseconds(500), out mm)) S.AxisMm = mm;
            if (!TryRead(Axis + "homed", TimeSpan.FromSeconds(2), out homed) || homed != 1)
                S.Initialized = false;
            // A new host session always starts in Local. Only the operator can enable Remote.
            // 새 호스트 연결은 항상 Local입니다. 운전자가 직접 Remote를 선택합니다.
            if (Array.IndexOf(S.Missing, "secsgem") >= 0) S.GemControl = "Offline";
            else if (S.GemControl == "Offline")
            {
                S.GemControl = "Online Local";
                if (S.Phase == "Ready") S.Recipe = "Local lot";
            }
            S.CanHome = !S.WaitingForStart && S.Missing.Length == 0 && S.Phase == "Ready";
            S.CanStart = !S.WaitingForStart && CanRun();
            S.CanReset = !S.WaitingForStart && S.Phase != "Running" && S.Phase != "Homing";
            S.Lamp = S.Fault != null ? "Red" : S.Warning != null || S.Missing.Length != 0 ||
                S.Phase == "Ready" || S.Phase == "Paused" ? "Amber" : "Green";
        }

        private bool CanRun()
        {
            return S.Initialized && S.Missing.Length == 0 && S.Fault == null &&
                (S.Phase == "Ready" || S.Phase == "Paused");
        }

        private void BeginBatch()
        {
            if (S.Phase == "Ready")
            {
                S.Recipe = S.GemControl == "Online Remote" ? "Remote lot" : "Local lot";
                ResetProcess();
            }
            S.Phase = "Running";
        }

        // Arm one simulated host request. Stay still until its own approval arrives.
        // 모의 호스트에 한 건만 요청합니다. 같은 ID의 승인이 도착하기 전에는 움직이지 않습니다.
        private async Task AskHostToStart(CancellationToken token)
        {
            remoteId = Guid.NewGuid().ToString("N");
            S.WaitingForStart = true;
            S.Step = "Waiting for S2F42";
            S.Labels[0] = "S2F41  ·  START";
            remoteWait.Restart();
            var command = new Command { Id = remoteId, Name = "Start", Recipe = "Remote lot", Number = 1 };
            if (!await PublishAsync(Root + "gem/remote", true, Qos, cancellationToken: token) ||
                !await PublishAsync(Root + "gem/startEnabled", true, Qos, cancellationToken: token) ||
                !await PublishAsync(Root + "host/cmd", command, Qos, cancellationToken: token))
                CancelStart("Host request not delivered");
        }

        private void CancelStart(string reason)
        {
            if (!S.WaitingForStart) return;
            S.WaitingForStart = false;
            S.Labels[0] = S.Step = reason;
            remoteId = null;
        }

        private void CheckHostStart()
        {
            if (!S.WaitingForStart) return;
            if (S.GemControl != "Online Remote" || !CanRun() || remoteWait.ElapsedMilliseconds > 4000)
            {
                CancelStart("Remote start expired");
                return;
            }

            // A host result can report rejection. Only the dedicated approval topic may start motion.
            // 호스트의 일반 응답에서는 거절만 확인합니다. 실제 시작은 승인 전용 토픽으로만 처리합니다.
            TopicValue value;
            if (TryRead(Root + "host/result", out value) && !value.IsRetained)
            {
                var reply = value.ReadJson<Reply>();
                if (reply != null && reply.Id == remoteId && reply.Error != null)
                {
                    CancelStart(reply.Error);
                    return;
                }
            }
            if (!TryRead(Root + "gem/remote/start", out value) || value.IsRetained) return;
            var start = value.ReadJson<RemoteStart>();
            if (start == null || start.Id != remoteId || start.Name != "START" || start.HCACK != 0) return;
            S.WaitingForStart = false;
            remoteId = null;
            S.Labels[0] = "S2F42  ·  HCACK 0";
            Logger.LogInformation("Remote START approved {Id}", start.Id);
            BeginBatch();
        }

        private async Task StopWork(CancellationToken token)
        {
            CancelStart("Remote start cancelled");
            order = 0;
            await PublishAsync(Axis + "order", 0, cancellationToken: token);
            await HaltAsync(token);
            foreach (string role in waiting.Keys)
                await PublishAsync(Root + role + "/cmd", new Command { Id = Guid.NewGuid().ToString("N"), Name = "Cancel" },
                    Qos, cancellationToken: token);
            waiting.Clear();
        }

        private async Task ProcessAsync(Command command, CancellationToken token)
        {
            // Retried QoS 1 commands must not increment counters or restart a stopped batch.
            // QoS 1 중복 명령이 수량을 늘리거나 멈춘 작업을 재개하지 않도록 합니다.
            if (recent.Contains(command.Id)) return;
            recent.Enqueue(command.Id);
            if (recent.Count > 64) recent.Dequeue();
            bool accepted = true;
            switch (command.Name)
            {
                case "Home":
                    if (!S.CanHome) { accepted = false; break; }
                    S.Phase = "Homing";
                    S.Initialized = false;
                    S.Step = "Return to reference";
                    order = 0;
                    break;
                case "Local":
                case "Remote":
                    if (S.GemControl == "Offline" || S.Phase != "Ready") { accepted = false; break; }
                    CancelStart("Mode changed");
                    S.GemControl = "Online " + command.Name;
                    S.Recipe = command.Name + " lot";
                    break;
                case "Start":
                    if (!S.CanStart || S.GemControl != "Online Local") { accepted = false; break; }
                    BeginBatch();
                    break;
                case "HostStart":
                    if (!S.CanStart || S.GemControl != "Online Remote") { accepted = false; break; }
                    await AskHostToStart(token);
                    accepted = S.WaitingForStart;
                    break;
                case "Stop":
                    if (S.WaitingForStart)
                    {
                        CancelStart("Remote start cancelled");
                        break;
                    }
                    if (S.Phase != "Running" && S.Phase != "Homing") { accepted = false; break; }
                    S.Phase = S.Phase == "Homing" ? "Ready" : "Paused";
                    if (S.Phase == "Ready") S.Step = "Home interrupted";
                    await StopWork(token);
                    break;
                case "Reset":
                    if (!S.CanReset) { accepted = false; break; }
                    S = new Snapshot();
                    ResetProcess();
                    break;
                case "Warning":
                    S.Warning = command.Value == 1 ? Station.Warning : null;
                    break;
                case "Fault":
                    S.Phase = "Fault";
                    S.Fault = Station.Fault;
                    await StopWork(token);
                    break;
                default: accepted = false; break;
            }
            Logger.LogInformation("{Action} accepted={Accepted} phase={Phase}", command.Name, accepted, S.Phase);
            await PublishAsync(Root + "control/ack", new { command.Id, command.Name, Accepted = accepted, S.Phase },
                Qos, cancellationToken: token);
        }

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var clock = Stopwatch.StartNew();
            long nextState = 0;
            string alarm = null;
            if (S.Phase == "Ready") ResetProcess();
            while (!token.IsCancellationRequested)
            {
                if (disconnected || !IsConnected)
                {
                    // Never replay a command on reconnect. An operator must explicitly resume.
                    // 재접속 후 명령을 재전송하지 않습니다. 운전자가 직접 재개합니다.
                    disconnected = false;
                    Pause();
                    nextState = 0;
                    await Task.Delay(100, token);
                    continue;
                }
                try
                {
                    RefreshStatus();
                    Command cmd;
                    if (commands.TryDequeue(out cmd))
                    {
                        await ProcessAsync(cmd, token);
                        nextState = 0;
                    }
                    // Clear the drive reference on reset or a trip. Keep the axis still while paused.
                    // 리셋 또는 오류 시 원점 확인을 해제합니다. 일시정지 중에는 축을 정지합니다.
                    if (S.Phase == "Fault" || (S.Phase == "Ready" && !S.Initialized))
                    {
                        S.Initialized = false;
                        if (clock.ElapsedMilliseconds >= nextState)
                            await PublishAsync(Axis + "order", -1, cancellationToken: token);
                    }
                    if (S.WaitingForStart)
                    {
                        CheckHostStart();
                        if (!S.WaitingForStart) nextState = 0;
                    }
                    await MonitorAsync(token);
                    if (S.Phase == "Homing")
                    {
                        if (S.Missing.Length != 0) throw new InvalidOperationException("Device lost during home");
                        if (await Move(999, token))
                        {
                            S.Initialized = true;
                            S.Phase = "Ready";
                            S.Step = "Reference reached";
                            nextState = 0;
                        }
                    }
                    else if (S.Phase == "Running")
                    {
                        if (!S.Initialized) throw new InvalidOperationException("Axis reference lost");
                        if (S.Missing.Length > 0)
                            throw new InvalidOperationException("Signal lost · " + string.Join(", ", S.Missing));
                        await AdvanceAsync(token);
                        if (S.Phase == "Complete")
                        {
                            RefreshStatus();
                            await PublishAsync(Root + "result", S, Qos, cancellationToken: token);
                            Logger.LogInformation("Batch complete: {Done} processed, {Reject} rejected", S.Done, S.Rejected);
                            nextState = 0;
                        }
                    }
                    if (alarm != (S.Fault ?? S.Warning))
                    {
                        alarm = S.Fault ?? S.Warning;
                        WarningMessage = alarm;
                        if (S.Fault != null) Logger.LogError("Equipment fault {Fault}", S.Fault);
                        await PublishAsync(Root + "alarm", new { S.Fault, S.Warning }, Qos, cancellationToken: token);
                        nextState = 0;
                    }
                    if (clock.ElapsedMilliseconds >= nextState)
                    {
                        RefreshStatus();
                        await PublishAsync(Root + "state", S, Qos, cancellationToken: token);
                        nextState = clock.ElapsedMilliseconds + (S.Phase == "Running" ? 75 : 400);
                    }
                }
                catch (Exception ex) when (!token.IsCancellationRequested &&
                    (!IsConnected || ex is IOException || ex is OperationCanceledException))
                {
                    disconnected = true;
                    Logger.LogWarning(ex, "Communication interrupted");
                }
                catch (Exception ex) when (ex is InvalidOperationException || ex is Newtonsoft.Json.JsonException)
                {
                    CancelStart("Remote start cancelled");
                    S.Fault = ex.Message;
                    S.Phase = "Fault";
                    order = 0;
                    waiting.Clear();
                    nextState = 0;
                    Logger.LogError(ex, "Stopped at {Step}", S.Step);
                }
                await Task.Delay(35, token);
            }
        }

        private void Pause()
        {
            S.GemControl = "Offline";
            CancelStart("Connection lost");
            order = 0;
            if (S.Phase == "Homing") { S.Phase = "Ready"; S.Step = "Home interrupted"; }
            if (S.Phase == "Running") S.Phase = "Paused";
            waiting.Clear();
            Command unused;
            while (commands.TryDequeue(out unused)) { }
        }

        protected override Task OnStoppingAsync(CancellationToken token)
        {
            Pause();
            return Task.CompletedTask;
        }

        protected override Task OnResetAsync(CancellationToken token)
        {
            Pause();
            S = new Snapshot();
            ResetProcess();
            return Task.CompletedTask;
        }
    }
}
