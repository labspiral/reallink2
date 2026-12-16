using System;
using System.Collections.Concurrent;
using System.Collections.Generic;
using System.Diagnostics;
using System.IO;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace WaferInspection.Motion
{
    internal sealed class MotionModule : RealLinkClient
    {
        private const MqttQualityOfServiceLevel Qos = MqttQualityOfServiceLevel.AtLeastOnce;
        private readonly Machine machine = new Machine();
        private readonly ConcurrentQueue<Command> pending = new ConcurrentQueue<Command>();
        private readonly Queue<string> recentIds = new Queue<string>();
        private readonly ConcurrentQueue<Frame> results = new ConcurrentQueue<Frame>();
        private string previousAlarm;
        private volatile bool interrupted;

        public MotionModule(RealLinkModuleConfig config) : base(config)
        {
            // Callbacks only deliver commands and observations. One loop changes the equipment state.
            // 콜백은 명령과 관측값만 전달합니다. 장비 상태 변경은 한 루프에서 담당합니다.
            OnMessageReceivedAsync += e =>
            {
                if (!e.ApplicationMessage.Retain && e.ApplicationMessage.Topic != StationTopics.VisionReady)
                    Receive(e.ApplicationMessage.Topic, PayloadHelper.FromString(e.ApplicationMessage));
                return Task.CompletedTask;
            };
            OnDisconnectedAsync += e =>
            {
                interrupted = true;
                return Task.CompletedTask;
            };
        }

        private void Receive(string topic, string json)
        {
            try
            {
                if (topic == StationTopics.Result)
                {
                    // Keep a delayed reply from overwriting the current one.
                    // 늦게 도착한 응답이 현재 응답을 덮어쓰지 않도록 합니다.
                    Frame frame = JsonSerializer.Deserialize<Frame>(json);
                    if (frame != null && results.Count < 32) results.Enqueue(frame);
                    return;
                }
                Command item = JsonSerializer.Deserialize<Command>(json);
                if (item == null || string.IsNullOrWhiteSpace(item.Id) || item.Id.Length > 64 ||
                    string.IsNullOrWhiteSpace(item.Name) || item.Name.Length > 32)
                {
                    Logger.LogWarning("Invalid command on {Topic}", topic);
                    return;
                }
                item.Topic = topic;
                if (pending.Count < 32) pending.Enqueue(item);
                else Logger.LogWarning("Input queue full. Command {Id} not accepted.", item.Id);
            }
            catch (JsonException ex) { Logger.LogWarning(ex, "Invalid JSON on {Topic}", topic); }
        }

        /// <summary>
        /// A single worker applies commands between exposures and reports the complete map.<br/>
        /// 작업자 하나가 촬영 사이에 명령을 처리하고 전체 맵을 보냅니다.
        /// </summary>
        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var clock = Stopwatch.StartNew();
            long nextStatus = 0;
            while (!token.IsCancellationRequested)
            {
                if (interrupted || !IsConnected)
                {
                    // Never replay commands after losing the broker. Resume requires a new Start.
                    // 연결이 끊기면 보류 명령을 버립니다. 재개하려면 Start를 다시 눌러야 합니다.
                    interrupted = false;
                    machine.Pause();
                    machine.State.VisionReady = false;
                    Frame oldFrame;
                    while (results.TryDequeue(out oldFrame)) { }
                    Command discarded;
                    while (pending.TryDequeue(out discarded)) { }
                    nextStatus = 0;
                    await Task.Delay(100, token);
                    continue;
                }

                try
                {
                    // A heartbeat allows a start. A matching exposure is still required at each die.
                    // 준비 신호로 시작을 허용해도 각 다이에서 해당 촬영의 응답을 확인해야 합니다.
                    double ready;
                    bool online = TryRead(StationTopics.VisionReady, TimeSpan.FromSeconds(3), out ready) && ready == 1;
                    if (machine.State.VisionReady != online)
                    {
                        machine.State.VisionReady = online;
                        nextStatus = 0;
                    }
                    Command command;
                    if (pending.TryDequeue(out command))
                    {
                        await HandleCommandAsync(command, token);
                        nextStatus = 0;
                    }

                    // Keep processing Stop and door inputs while the camera is exposing.
                    // 카메라 촬영 대기 중에도 정지 명령과 도어 입력을 처리합니다.
                    Station state = machine.State;
                    Trigger trigger = machine.Tick();
                    if (trigger != null)
                        await PublishAsync(StationTopics.Trigger, trigger, Qos, cancellationToken: token);
                    Frame frame;
                    if (results.TryDequeue(out frame) && machine.Accept(frame))
                    {
                        nextStatus = 0;
                        if (state.Phase == "Complete")
                        {
                            await PublishAsync(StationTopics.Finished, new { state.WaferId, state.Passed, state.Failed, state.BinCounts, state.Map },
                                Qos, cancellationToken: token);
                            Logger.LogInformation("Completed {Wafer}: {Passed} pass, {Failed} fail",
                                state.WaferId, state.Passed, state.Failed);
                            Console.WriteLine("{0} complete | {1} pass | {2} fail", state.WaferId, state.Passed, state.Failed);
                        }
                    }
                    if ((state.Error ?? state.Warning) != previousAlarm)
                    {
                        await ReportAlarmAsync(state, token);
                        nextStatus = 0;
                    }

                    // Idle heartbeat also restores the screen after a late connection.
                    // 대기 중에도 1초마다 상태를 보내 나중에 연결한 화면을 복원합니다.
                    if (clock.ElapsedMilliseconds >= nextStatus)
                    {
                        await PublishAsync(StationTopics.State, machine.Snapshot(), Qos, cancellationToken: token);
                        nextStatus = clock.ElapsedMilliseconds + (machine.Moving ? 45 : 1000);
                    }
                }
                catch (Exception ex) when (!token.IsCancellationRequested &&
                    (!IsConnected || ex is IOException || ex is OperationCanceledException))
                {
                    interrupted = true;
                    Logger.LogWarning(ex, "Communication interrupted. Scan paused.");
                }
                await Task.Delay(25, token);
            }
        }

        private async Task HandleCommandAsync(Command cmd, CancellationToken token)
        {
            // MQTT QoS 1 can deliver a command more than once.
            // QoS 1에서 재전달된 명령을 중복 실행하지 않도록 최근 ID를 보관합니다.
            if (recentIds.Contains(cmd.Id)) return;
            recentIds.Enqueue(cmd.Id);
            if (recentIds.Count > 64) recentIds.Dequeue();

            // Ack only reports whether this command was accepted. The result comes at the last die.
            // Ack는 명령 수락 여부만 알립니다. 최종 결과는 마지막 다이에서 발행합니다.
            string rejection = machine.Apply(cmd.Topic, cmd);
            Station state = machine.State;
            var ack = new Notice
            {
                Id = cmd.Id,
                Level = rejection == null ? "Info" : "Rejected",
                Message = rejection ?? (cmd.Name + (cmd.Value.HasValue ? (cmd.Value.Value ? " on" : " off") : " accepted"))
            };
            Console.WriteLine("{0:HH:mm:ss}  {1}  {2}  {3}", DateTime.Now, state.WaferId, state.Phase, ack.Message);
            Logger.LogInformation("Command {Id} {Name}: {Result}", cmd.Id, cmd.Name, ack.Message);
            await PublishAsync(StationTopics.Ack, ack, Qos, cancellationToken: token);
        }

        private async Task ReportAlarmAsync(Station state, CancellationToken token)
        {
            string problem = state.Error ?? state.Warning;
            WarningMessage = state.Error == null ? state.Warning : null;
            if (state.Error != null) Logger.LogError("Station fault: {Error}", state.Error);
            var alarm = new Notice
            {
                Level = state.Error != null ? "Error" : state.Warning != null ? "Warning" : "Clear",
                Message = problem ?? "Alarm cleared."
            };
            await PublishAsync(StationTopics.Alarm, alarm, Qos, cancellationToken: token);
            previousAlarm = problem;
        }

        /// <summary>Prevent automatic motion on a module restart.<br/>모듈을 다시 시작할 때 자동 이송을 막습니다.</summary>
        protected override Task OnStoppingAsync(CancellationToken token)
        {
            machine.Pause();
            return Task.CompletedTask;
        }

        /// <summary>
        /// Launcher reset also prepares a clean wafer.<br/>
        /// 런처에서 모듈을 리셋해도 새 웨이퍼를 준비합니다.
        /// </summary>
        protected override Task OnResetAsync(CancellationToken token)
        {
            machine.Pause();
            machine.Apply(StationTopics.Control, new Command { Name = "Reset" });
            return Task.CompletedTask;
        }
    }
}
