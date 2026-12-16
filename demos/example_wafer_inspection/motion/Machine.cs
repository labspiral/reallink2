using System;
using System.Diagnostics;

namespace WaferInspection.Motion
{
    // Simulated stage and I/O. Real safety interlocks belong in the equipment controller.
    // 가상 스테이지와 입출력입니다. 실제 장비의 안전 인터록은 제어기에서 처리하세요.
    internal sealed class Machine
    {
        private int waferNumber;
        private readonly Stopwatch stepTime = new Stopwatch();
        private double fromX, fromY;
        private int travelMs;
        private Trigger exposure;
        private bool dropNext;
        private const int CameraTimeoutMs = 1500;
        public Station State { get; private set; }
        public bool Moving => State.Phase == "Running" || State.Phase == "Homing";
        private bool CanChangeWafer => !Moving && !State.Clamp && !State.Vacuum &&
            State.Phase != "Paused" && State.Error == null;
        private bool CanDropFrame => State.Phase == "Running" && !dropNext &&
            (State.Map.Length < Die.Path.Count - 1 || exposure == null);

        public Machine()
        {
            State = new Station();
            Reset();
        }

        // Only the motion loop changes the stage and the map.
        // 모션 루프 한 곳에서만 스테이지와 맵을 변경합니다.
        public string Apply(string topic, Command command)
        {
            string error;
            if (topic == StationTopics.Control)
                error = Control(command.Name);
            else if (!command.Value.HasValue)
                return "A Boolean Value is required.";
            else if (topic == StationTopics.Output)
                error = SetOutput(command.Name, command.Value.Value);
            else if (topic == StationTopics.Simulate)
                error = Simulate(command.Name, command.Value.Value);
            else
                return "Unknown topic.";

            UpdateIndicators();
            return error;
        }

        // Check the latest inputs even if a command came from outside the HMI.
        // HMI 이외의 클라이언트가 보낸 명령에도 같은 인터록을 적용합니다.
        private string StartBlock()
        {
            if (State.Error != null) return "Clear the fault and reset first.";
            if (Moving) return "Already moving.";
            if (!State.VisionReady) return "Start the vision module first.";
            if (State.Phase == "Complete") return "Reset for a new wafer.";
            if (!State.DoorClosed || !State.WaferPresent) return "Check the door and wafer.";
            return null;
        }

        // The HMI renders the same permissions, without its own control logic.
        // HMI는 별도의 제어 판단 없이 모션이 결정한 조작 가능 여부를 표시합니다.
        public Station Snapshot()
        {
            State.CanStart = StartBlock() == null;
            State.CanStop = Moving;
            State.CanReset = !Moving && State.DoorClosed;
            State.CanSetOutput = !Moving && State.Error == null;
            State.CanChangeWafer = CanChangeWafer;
            State.CanDropFrame = CanDropFrame;
            return State;
        }

        private string Control(string name)
        {
            switch (name)
            {
                case "Start":
                    string block = StartBlock();
                    if (block != null) return block;
                    // Automatic mode secures the wafer before the first exposure.
                    // 자동 운전에서는 먼저 웨이퍼를 고정한 다음 검사를 시작합니다.
                    State.Vacuum = true;
                    State.Phase = "Running";
                    SetStep("Securing");
                    break;
                case "Stop":
                    Pause();
                    break;
                case "Reset":
                    if (Moving) return "Stop before resetting.";
                    if (!State.DoorClosed) return "Close the door before resetting.";
                    Reset();
                    break;
                default:
                    return "Unknown control command.";
            }
            return null;
        }

        public void Pause()
        {
            if (!Moving) return;
            exposure = null;
            dropNext = false;
            State.Phase = "Paused";
            State.Step = "Idle";
            State.Light = false;
            UpdateIndicators();
        }

        private void Reset()
        {
            // Keep the real input conditions. Reset never closes a door or loads a wafer.
            // 리셋해도 현재 입력 조건은 유지합니다. 도어를 닫거나 웨이퍼를 적재하지 않습니다.
            State = new Station
            {
                WaferId = "W-" + (++waferNumber).ToString("0000"),
                VisionReady = State.VisionReady,
                Xmm = State.Xmm,
                Ymm = State.Ymm,
                DoorClosed = State.DoorClosed,
                WaferPresent = State.WaferPresent,
                LowLight = State.LowLight
            };
            exposure = null;
            dropNext = false;
            if (State.Xmm != 0 || State.Ymm != 0)
            {
                State.Phase = "Homing";
                BeginMove();
            }
            UpdateIndicators();
        }

        // Lock manual outputs during motion. Apply vacuum before clamping, release in reverse.
        // 이송 중에는 수동 출력을 잠급니다. 진공 후 클램프를 체결하고 해제는 역순으로 합니다.
        private string SetOutput(string name, bool on)
        {
            if (Moving || State.Error != null)
                return "Manual outputs are locked.";
            if (on && !State.DoorClosed) return "Close the door first.";
            switch (name)
            {
                case "Vacuum":
                    if (on && !State.WaferPresent) return "Load a wafer first.";
                    if (!on && State.Clamp) return "Release the clamp first.";
                    State.Vacuum = on;
                    break;
                case "Clamp":
                    if (on && !State.Vacuum) return "Turn vacuum on first.";
                    State.Clamp = on;
                    break;
                case "Light":
                    State.Light = on;
                    break;
                default:
                    return "Unknown output.";
            }
            return null;
        }

        private string Simulate(string name, bool on)
        {
            switch (name)
            {
                case "DoorClosed":
                    State.DoorClosed = on;
                    if (!on)
                    {
                        State.Light = false;
                        if (Moving) Fault("E101 · Door opened during motion.");
                    }
                    break;
                case "WaferPresent":
                    if (!CanChangeWafer)
                        return "Reset and release the wafer first.";
                    State.WaferPresent = on;
                    break;
                case "LowLight":
                    State.LowLight = on;
                    break;
                case "CameraFault":
                    if (!on || !CanDropFrame)
                        return "Simulate a dropped frame before the last trigger.";
                    dropNext = true;
                    break;
                default:
                    return "Unknown simulated input.";
            }
            return null;
        }

        private void Fault(string reason)
        {
            exposure = null;
            dropNext = false;
            State.Error = reason;
            State.Phase = "Fault";
            State.Step = "Idle";
            State.Light = false;
        }

        // An alarm latches until reset. A warning clears when its input returns to normal.
        // 오류는 리셋 전까지 유지합니다. 경고는 입력이 정상으로 돌아오면 해제합니다.
        private void UpdateIndicators()
        {
            if (!State.DoorClosed) State.Warning = "W101 · Close the access door.";
            else if (!State.WaferPresent) State.Warning = "W102 · Load a wafer.";
            else if (State.LowLight) State.Warning = "W201 · Low illumination. Check the ring light.";
            else State.Warning = null;

            if (State.Error != null) State.Lamp = "Red";
            else if (State.Warning != null || State.Phase == "Paused" || State.Phase == "Ready")
                State.Lamp = "Amber";
            else State.Lamp = "Green";
        }

        private void SetStep(string step)
        {
            State.Step = step;
            stepTime.Restart();
        }

        // Advance by elapsed time, without blocking the next Stop or door signal.
        // 경과 시간만큼 움직입니다. 이동 중에도 정지 명령과 도어 신호를 처리합니다.
        public Trigger Tick()
        {
            if (!Moving) return null;
            bool homing = State.Phase == "Homing";
            Die die = Die.Path[State.Map.Length];
            int targetX = homing ? 0 : die.X * Die.PitchMm;
            int targetY = homing ? 0 : die.Y * Die.PitchMm;
            switch (State.Step)
            {
                case "Securing":
                    if (stepTime.ElapsedMilliseconds < 500) return null;
                    State.Clamp = true;
                    State.Light = true;
                    BeginMove();
                    return null;
                case "Moving":
                    // Smooth acceleration and deceleration. First approach 1.2 s, die step 0.2 s.
                    // 부드럽게 가감속합니다. 첫 진입은 1.2초, 다이 간 이동은 0.2초입니다.
                    double t = Math.Min(1.0, stepTime.ElapsedMilliseconds / (double)travelMs);
                    double fraction = t * t * (3 - 2 * t);
                    State.Xmm = Math.Round(fromX + (targetX - fromX) * fraction, 2);
                    State.Ymm = Math.Round(fromY + (targetY - fromY) * fraction, 2);
                    if (t < 1) return null;
                    if (homing)
                    {
                        State.Phase = "Ready";
                        State.Step = "Idle";
                        UpdateIndicators();
                        return null;
                    }
                    SetStep("Exposing");
                    exposure = new Trigger
                    {
                        CaptureId = Guid.NewGuid().ToString("N"),
                        WaferId = State.WaferId,
                        Number = State.Map.Length + 1,
                        Row = Die.Radius - die.Y + 1, Column = Die.Radius + die.X + 1,
                        Xmm = targetX, Ymm = targetY, DropFrame = dropNext
                    };
                    dropNext = false;
                    return exposure;
                case "Exposing":
                    if (stepTime.ElapsedMilliseconds >= CameraTimeoutMs)
                    {
                        State.CameraTimeout = true;
                        Fault("E201 · Camera timeout. Check vision and reset.");
                        UpdateIndicators();
                    }
                    return null;
            }
            return null;
        }

        // Stop, reset or a second delivery can invalidate a camera result.
        // 정지 및 리셋 전 촬영 결과나 중복 응답은 맵에 넣지 않습니다.
        public bool Accept(Frame frame)
        {
            if (exposure == null || frame == null || frame.CaptureId != exposure.CaptureId ||
                frame.WaferId != exposure.WaferId || frame.Number != exposure.Number ||
                frame.Row != exposure.Row || frame.Column != exposure.Column ||
                frame.Xmm != exposure.Xmm || frame.Ymm != exposure.Ymm ||
                !State.BinCounts.ContainsKey(frame.Bin) || stepTime.ElapsedMilliseconds >= CameraTimeoutMs)
                return false;

            exposure = null;
            // Change the acceptance rule here for a different inspection recipe.
            // 검사 레시피에 따라 합격 기준을 바꾸려면 이 규칙을 수정합니다.
            frame.Verdict = frame.Bin == 1 ? "PASS" : "FAIL";
            State.Last = frame;
            State.Map += frame.Bin.ToString();
            State.BinCounts[frame.Bin]++;
            if (frame.Verdict == "PASS") State.Passed++;
            else State.Failed++;
            if (State.Map.Length == Die.Path.Count)
            {
                State.Phase = "Complete";
                State.Step = "Idle";
                State.Light = false;
                UpdateIndicators();
            }
            else BeginMove();
            return true;
        }

        private void BeginMove()
        {
            fromX = State.Xmm;
            fromY = State.Ymm;
            travelMs = State.Phase == "Homing" ? 900 : State.Map.Length == 0 ? 1200 : 200;
            SetStep("Moving");
        }
    }
}
