using System;
using System.Diagnostics;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        private static async Task Main()
        {
            using (var equipment = new Controller())
                await ModuleHost.RunAsync(equipment);
        }
    }

    internal sealed class Command
    {
        public string command { get; set; }
        public string commandId { get; set; }
        public string processJobId { get; set; }
        public string carrierId { get; set; }
        public string recipeId { get; set; }
        public int[] slots { get; set; }
    }

    // Only the controller decides whether the axis may move.
    // 축을 움직여도 되는지는 장비 제어기만 판단합니다.
    internal sealed class Controller : RealLinkClient
    {
        private readonly Stopwatch clock = Stopwatch.StartNew();
        private bool loaded, remote, homing, alarm, paused, inChamber;
        private int index, order, serial;
        private long next, started;
        private Command active;
        private TopicValue lastButton, lastCommand;
        private string lastId;
        private const string Axis = "gem300/motion/";
        private const QualityOfServiceLevels Qos = QualityOfServiceLevels.AtLeastOnce;

        internal Controller() : base(new RealLinkModuleConfig
        {
            ProjectName = Station.Project, ClientId = "gem300_equipment_equipment",
            Description = "Verify FOUP and transfer wafers to the inspection chamber.",
            IsAutoReconnect = true,
            SubscribeTopics = new[] { "gem300/operator", "gem300/command", "gem300/state", Axis + "+" }
        }) { }

        private bool Feedback(string name, double expected)
        {
            double value;
            return TryRead(Axis + name, TimeSpan.FromMilliseconds(500), out value) && value == expected;
        }

        private void Move(int target)
        {
            order = ++serial * 1000 + target;
            started = clock.ElapsedMilliseconds;
        }

        private async Task Result(Command cmd, string state)
        {
            Logger.LogInformation("PJ {Job} · {State}", cmd.processJobId, state);
            await PublishAsync("gem300/result", new { cmd.commandId, cmd.processJobId, state, allReturned = !inChamber }, Qos);
            await PublishAsync("gem300/event", state, Qos);
        }

        // A positive HSMS response only accepts a request. Check local conditions again.
        // HSMS 승인은 요청 접수입니다. 동작 직전에 장비 조건을 다시 확인합니다.
        private async Task Accept(Command cmd)
        {
            if (cmd == null || string.IsNullOrEmpty(cmd.commandId) || lastId == cmd.commandId) return;
            lastId = cmd.commandId;
            bool same = active != null && active.processJobId == cmd.processJobId;
            if (!remote || alarm || !loaded || cmd.carrierId != Station.Carrier || cmd.recipeId != Station.Recipe)
            {
                await Result(cmd, "Error");
                return;
            }
            if (cmd.command == "START" && active == null && !homing && Feedback("homed", 1) &&
                cmd.slots != null && cmd.slots.Length > 0 && Array.TrueForAll(cmd.slots, n => n >= 1 && n <= 3))
            {
                active = cmd;
                index = 0;
                paused = false;
                Move(cmd.slots[0] * 60);
                await Result(cmd, "Processing");
            }
            else if (same && (cmd.command == "PAUSE" || cmd.command == "RESUME"))
            {
                active = cmd;
                paused = cmd.command == "PAUSE";
                started = clock.ElapsedMilliseconds;
                if (inChamber) next = started + 1400;
                await Result(cmd, paused ? "Paused" : "Processing");
            }
            else if ((same && cmd.command == "STOP") || ((same || active == null) && cmd.command == "ABORT"))
            {
                // A simulated return is confirmed before releasing the job.
                // 모의 장비에서 웨이퍼를 복귀시킨 뒤에만 중단을 보고합니다.
                await PublishAsync(Axis + "order", 0);
                order = 0;
                if (inChamber) await Task.Delay(350);
                paused = inChamber = false;
                active = null;
                await Result(cmd, cmd.command == "ABORT" ? "Aborted" : "Stopped");
            }
            else await Result(cmd, "Error");
        }

        private async Task Advance()
        {
            long now = clock.ElapsedMilliseconds;
            if (alarm || paused || (active != null && !remote)) return;
            if (order > 0)
            {
                await PublishAsync(Axis + "order", order);
                if (!Feedback("done", order))
                {
                    if (now - started > 4500) { alarm = true; homing = false; order = 0; }
                    return;
                }
                order = 0;
                if (homing) { homing = false; return; }
            }
            if (active == null || now < next) return;

            // Each physical movement has its own E90-style location report.
            // 웨이퍼가 이동할 때마다 출발 슬롯과 현재 위치를 보고합니다.
            inChamber = !inChamber;
            await PublishAsync("gem300/material", new { active.commandId, active.processJobId,
                slot = active.slots[index], location = inChamber ? "Chamber" : "Carrier" }, Qos);
            if (inChamber) { next = now + 1800; return; }
            index++;
            if (index == active.slots.Length)
            {
                await Result(active, "Completed");
                active = null;
            }
            else Move(active.slots[index] * 60);
        }

        private static bool Fresh(TopicValue value) =>
            !value.IsRetained && DateTimeOffset.UtcNow - value.ReceivedAt < TimeSpan.FromSeconds(2);

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            long reportAt = 0;
            Logger.LogInformation("Controller ready · Local");
            while (!token.IsCancellationRequested)
            {
                await Task.Delay(50, token);
                if (!IsConnected)
                {
                    remote = false;
                    paused = active != null;
                    homing = false;
                    order = 0;
                    continue;
                }
                try
                {
                    TopicValue value;
                    bool link = TryRead("gem300/state", out value) && Fresh(value);
                    var status = link ? value.ReadJson<GatewayState>() : null;
                    if (status == null || !status.online) remote = false;
                    if (active != null && (!remote || status == null || status.recovery)) paused = true;
                    if (TryRead("gem300/operator", out value) && lastButton != value && Fresh(value))
                    {
                        lastButton = value;
                        switch (value.Text)
                        {
                            case "Home": if (active == null && !alarm) { homing = true; Move(999); } break;
                            case "Load": if (active == null) loaded = true; break;
                            case "Unload": if (active == null && status != null && status.bound == "") loaded = false; break;
                            case "Remote": remote = status != null && status.online; break;
                            case "Local": remote = false; break;
                            case "Alarm": alarm = true; paused = active != null; homing = false; order = 0; break;
                            case "Clear": alarm = false; break;
                        }
                        reportAt = 0;
                    }
                    if (clock.ElapsedMilliseconds >= reportAt)
                    {
                        bool ready = !homing && Feedback("homed", 1) && loaded && active == null && !alarm;
                        string state = alarm ? "Alarm" : homing ? "Homing" : active != null ?
                            (paused ? "Hold" : "Executing") : ready ? "Ready" : "Idle";
                        await PublishAsync("gem300/equipment", new { remote, ready, alarm, state });
                        await PublishAsync("gem300/port", new { port = 1, carrierId = loaded ? Station.Carrier : "",
                            slotMap = loaded ? Station.Map : new int[5], handoff = loaded ? "Complete" : "Empty" });
                        await PublishAsync("gem300/processing", state);
                        await PublishAsync("gem300/alarm", alarm);
                        reportAt = clock.ElapsedMilliseconds + 500;
                    }
                    if (TryRead("gem300/command", out value) && lastCommand != value && Fresh(value))
                    {
                        lastCommand = value;
                        await Accept(value.ReadJson<Command>());
                    }
                    await Advance();
                }
                catch (Exception e) when (!token.IsCancellationRequested)
                {
                    remote = false;
                    alarm = true;
                    Logger.LogWarning(e, "Check equipment state before resuming");
                }
            }
        }
    }
}
