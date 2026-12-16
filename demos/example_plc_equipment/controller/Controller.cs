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
        protected Snapshot Status = new Snapshot();
        protected const string Root = Station.Root;
        protected const MqttQualityOfServiceLevel Qos = MqttQualityOfServiceLevel.AtLeastOnce;

        private const string Axis = Root + Station.Axis + "/";
        private readonly Stopwatch travel = new Stopwatch();
        private int ticket = new Random().Next(1, 500000);
        private int order;

        // HMI commands arrive on control/cmd. Devices answer under their own topic names.
        // 화면 명령은 control/cmd로 들어오고 각 장치는 자기 토픽에 결과를 보냅니다.
        protected Controller() : base(new RealLinkModuleConfig
        {
            ProjectName = Station.Project,
            ClientId = Station.Project + "_" + Station.Owner,
            Description = Station.Title + " sequence and interlocks",
            IsAutoReconnect = true,
            SubscribeTopics = new[]
            {
                Root + "control/cmd", Root + "+/ready", Root + "+/result",
                Root + "feedback/#",
                Axis + "position", Axis + "done", Axis + "homed"
            }
        })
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

        // Call once per tick until a matching reply arrives. Never wait for a device in the control loop.
        // 매 반복에서 한 번씩 확인합니다. 장치 응답을 기다리는 동안에도 정지 요청을 처리합니다.
        protected async Task<Reply> Ask(string device, string operation, int number, CancellationToken token, int value = 0)
        {
            Pending pending;
            if (!waiting.TryGetValue(device, out pending))
            {
                var command = new Command { Id = Guid.NewGuid().ToString("N"), Name = operation,
                    Number = number, Recipe = Status.Recipe, Value = value };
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
            Status.Grades[Status.Done++] = grade;
            if (grade != 1) Status.Rejected++;
            if (Status.Done == Status.Total) Status.Phase = "Complete";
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
                Math.Abs(Status.AxisMm - (target == 999 ? Station.Home : target)) > 0.1) return false;
            order = 0;
            return true;
        }

        private void RefreshStatus()
        {
            Status.Missing = Array.FindAll(Station.Devices, role => !Ready(role));
            double mm, homed;
            if (TryRead(Axis + "position", TimeSpan.FromMilliseconds(500), out mm)) Status.AxisMm = mm;
            if (!TryRead(Axis + "homed", TimeSpan.FromSeconds(2), out homed) || homed != 1)
                Status.Initialized = false;
            Status.CanHome = Status.Missing.Length == 0 && Status.Phase == "Ready";
            Status.CanStart = Status.Initialized && Status.Missing.Length == 0 && (Status.Phase == "Ready" || Status.Phase == "Paused");
            Status.CanReset = Status.Phase != "Running" && Status.Phase != "Homing";
            Status.Lamp = Status.Fault != null ? "Red" : Status.Warning != null || Status.Missing.Length != 0 ||
                Status.Phase == "Ready" || Status.Phase == "Paused" ? "Amber" : "Green";
        }

        private async Task StopWork(CancellationToken token)
        {
            order = 0;
            await PublishAsync(Axis + "order", 0, cancellationToken: token);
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
                    if (!Status.CanHome) { accepted = false; break; }
                    Status.Phase = "Homing";
                    Status.Initialized = false;
                    Status.Step = "Return to reference";
                    order = 0;
                    break;
                case "Start":
                    if (!Status.CanStart) { accepted = false; break; }
                    if (Status.Phase == "Ready")
                    {
                        if (command.Recipe != null && !Array.Exists(Station.Recipes, r => r == command.Recipe))
                        { accepted = false; break; }
                        Status.Recipe = command.Recipe ?? Station.Recipes[0];
                        ResetProcess();
                    }
                    Status.Phase = "Running";
                    break;
                case "Stop":
                    if (Status.Phase != "Running" && Status.Phase != "Homing") { accepted = false; break; }
                    Status.Phase = Status.Phase == "Homing" ? "Ready" : "Paused";
                    if (Status.Phase == "Ready") Status.Step = "Home interrupted";
                    await StopWork(token);
                    break;
                case "Reset":
                    if (!Status.CanReset) { accepted = false; break; }
                    Status = new Snapshot();
                    ResetProcess();
                    break;
                case "Warning":
                    Status.Warning = command.Value == 1 ? Station.Warning : null;
                    break;
                case "Fault":
                    Status.Phase = "Fault";
                    Status.Fault = Station.Fault;
                    await StopWork(token);
                    break;
                default: accepted = false; break;
            }
            Logger.LogInformation("{Action} accepted={Accepted} phase={Phase}", command.Name, accepted, Status.Phase);
            await PublishAsync(Root + "control/ack", new { command.Id, command.Name, Accepted = accepted, Status.Phase },
                Qos, cancellationToken: token);
        }

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var clock = Stopwatch.StartNew();
            long nextState = 0;
            string alarm = null;
            if (Status.Phase == "Ready") ResetProcess();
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
                    if (Status.Phase == "Fault" || (Status.Phase == "Ready" && !Status.Initialized))
                    {
                        Status.Initialized = false;
                        if (clock.ElapsedMilliseconds >= nextState)
                            await PublishAsync(Axis + "order", -1, cancellationToken: token);
                    }
                    if (Status.Phase == "Homing")
                    {
                        if (Status.Missing.Length != 0) throw new InvalidOperationException("Device lost during home");
                        if (await Move(999, token))
                        {
                            Status.Initialized = true;
                            Status.Phase = "Ready";
                            Status.Step = "Reference reached";
                            nextState = 0;
                        }
                    }
                    else if (Status.Phase == "Running")
                    {
                        if (!Status.Initialized) throw new InvalidOperationException("Axis reference lost");
                        if (Status.Missing.Length > 0)
                            throw new InvalidOperationException("Signal lost · " + string.Join(", ", Status.Missing));
                        await AdvanceAsync(token);
                        if (Status.Phase == "Complete")
                        {
                            RefreshStatus();
                            await PublishAsync(Root + "result", Status, Qos, cancellationToken: token);
                            Logger.LogInformation("Batch complete: {Done} processed, {Reject} rejected", Status.Done, Status.Rejected);
                            nextState = 0;
                        }
                    }
                    if (alarm != (Status.Fault ?? Status.Warning))
                    {
                        alarm = Status.Fault ?? Status.Warning;
                        WarningMessage = alarm;
                        if (Status.Fault != null) Logger.LogError("Equipment fault {Fault}", Status.Fault);
                        await PublishAsync(Root + "alarm", new { Status.Fault, Status.Warning }, Qos, cancellationToken: token);
                        nextState = 0;
                    }
                    if (clock.ElapsedMilliseconds >= nextState)
                    {
                        RefreshStatus();
                        await PublishAsync(Root + "state", Status, Qos, cancellationToken: token);
                        nextState = clock.ElapsedMilliseconds + (Status.Phase == "Running" ? 75 : 400);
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
                    Status.Fault = ex.Message;
                    Status.Phase = "Fault";
                    order = 0;
                    waiting.Clear();
                    nextState = 0;
                    Logger.LogError(ex, "Stopped at {Step}", Status.Step);
                }
                await Task.Delay(35, token);
            }
        }

        private void Pause()
        {
            order = 0;
            if (Status.Phase == "Homing") { Status.Phase = "Ready"; Status.Step = "Home interrupted"; }
            if (Status.Phase == "Running") Status.Phase = "Paused";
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
            Status = new Snapshot();
            ResetProcess();
            return Task.CompletedTask;
        }
    }
}
