using System.Collections.Generic;

namespace WaferInspection
{
    // All three EXEs compile this file. Only MQTT messages cross the process boundary.
    // 세 EXE가 같은 규약을 컴파일합니다. 프로그램 간에는 MQTT 메시지만 오갑니다.
    internal static class StationTopics
    {
        private const string Root = "equipment/wafer_inspection/01/";
        public const string Control = Root + "control/cmd";
        public const string Output = Root + "io/cmd";
        public const string Simulate = Root + "sim/cmd";
        public const string Ack = Root + "control/ack";
        public const string State = Root + "state";
        public const string VisionReady = Root + "vision/ready";
        public const string Trigger = Root + "vision/trigger";
        public const string Result = Root + "vision/result";
        public const string Alarm = Root + "alarm";
        public const string Finished = Root + "inspection/result";
    }

    // Set outputs to an explicit value. A repeated message must not invert a switch.
    // 출력은 원하는 값을 명시합니다. 같은 메시지가 다시 와도 스위치가 뒤집히지 않습니다.
    internal sealed class Command
    {
        internal string Topic { get; set; }
        public string Id { get; set; }
        public string Name { get; set; }
        public bool? Value { get; set; }
    }

    internal sealed class Notice
    {
        public string Id { get; set; }
        public string Level { get; set; }
        public string Message { get; set; }
    }

    // The camera returns the trigger's identity and coordinates with the bin number.
    // 카메라는 촬영 요청의 식별자와 좌표에 빈 번호를 추가해 응답합니다.
    internal class Trigger
    {
        public string CaptureId { get; set; }
        public string WaferId { get; set; }
        public int Number { get; set; }
        public int Row { get; set; }
        public int Column { get; set; }
        public int Xmm { get; set; }
        public int Ymm { get; set; }
        public bool DropFrame { get; set; }
    }

    internal sealed class Frame : Trigger
    {
        public int Bin { get; set; }
        // Vision identifies a bin. Motion assigns the final grade when accepting the frame.
        // 비전이 빈을 분류하고 모션이 촬영 결과를 채택할 때 최종 합불을 결정합니다.
        public string Verdict { get; set; }
        public string Defect => Bin >= 1 && Bin <= 4 ? Names[Bin] : "Unknown";
        internal static readonly string[] Names = { "Pending", "Good", "Scratch", "Particle", "Chip" };
    }

    // Each state message includes the map so a late subscriber can draw the entire wafer.
    // 상태마다 맵을 함께 보내므로 검사 도중 접속한 화면도 전체 웨이퍼를 그릴 수 있습니다.
    internal sealed class Station
    {
        public string WaferId { get; set; }
        public string Phase { get; set; } = "Ready";
        public string Step { get; set; } = "Idle";
        public double Xmm { get; set; }
        public double Ymm { get; set; }
        public string Map { get; set; } = "";
        public Dictionary<int, int> BinCounts { get; set; } = new Dictionary<int, int>
        {
            { 1, 0 }, { 2, 0 }, { 3, 0 }, { 4, 0 }
        };
        public int Passed { get; set; }
        public int Failed { get; set; }
        public Frame Last { get; set; }
        public bool DoorClosed { get; set; } = true;
        public bool WaferPresent { get; set; } = true;
        public bool Vacuum { get; set; }
        public bool Clamp { get; set; }
        public bool Light { get; set; }
        public bool LowLight { get; set; }
        public bool VisionReady { get; set; }
        public bool CameraTimeout { get; set; }
        // These are display hints. Motion checks each command again when it arrives.
        // 버튼 표시용 정보입니다. 모션은 실제 명령을 받을 때 다시 검사합니다.
        public bool CanStart { get; set; }
        public bool CanStop { get; set; }
        public bool CanReset { get; set; }
        public bool CanSetOutput { get; set; }
        public bool CanChangeWafer { get; set; }
        public bool CanDropFrame { get; set; }
        public string Error { get; set; }
        public string Warning { get; set; }
        public string Lamp { get; set; } = "Amber";
    }

    // One bin digit per inspected die in scan order. Uninspected dies have no digit.
    // 왕복 스캔 순서대로 검사한 다이마다 빈 번호 한 자리를 기록합니다.
    internal sealed class Die
    {
        public const int Radius = 8;
        public const int PitchMm = 16;
        public static readonly List<Die> Path = BuildPath();
        public int X { get; private set; }
        public int Y { get; private set; }

        private static List<Die> BuildPath()
        {
            var dies = new List<Die>();
            for (int row = -Radius; row <= Radius; row++)
            {
                for (int col = -Radius; col <= Radius; col++)
                {
                    // Leave edge clearance on a virtual 300 mm wafer and reverse every other row.
                    // 가상 300 mm 웨이퍼의 가장자리를 비워 두고 줄마다 이송 방향을 바꿉니다.
                    if (row * row + col * col <= 68)
                        dies.Add(new Die { X = row % 2 == 0 ? col : -col, Y = -row });
                }
            }
            return dies;
        }
    }
}
