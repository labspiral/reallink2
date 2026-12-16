using System;
using SpiralLab.RealLink2;

namespace Equipment
{
    // A module ID belongs to one project. Its topics remain the same when Launcher changes the endpoint.
    // 모듈 ID는 프로젝트별로 구분합니다. 런처에서 접속 방식을 바꿔도 토픽은 같습니다.
    internal static class Link
    {
        internal const string Root = "equipment/" + Station.Project + "/01/";
        internal static RealLinkModuleConfig Configure(string role, string description, params string[] topics)
        {
            return new RealLinkModuleConfig
            {
                ProjectName = Station.Project, ClientId = Station.Project + "_" + role,
                Description = description, SubscribeTopics = topics, IsAutoReconnect = true
            };
        }
    }

    // Id identifies a single attempt. Number identifies the workpiece across multiple stations.
    // Id는 명령 한 건의 식별자이고 Number는 여러 공정을 거치는 제품의 번호입니다.
    internal sealed class Command
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int Number { get; set; }
        public string Recipe { get; set; }
        public int Value { get; set; }
    }

    internal sealed class Reply
    {
        public string Id { get; set; }
        public int Number { get; set; }
        public int Value { get; set; }
        public string Text { get; set; }
        public string Error { get; set; }
    }

    // Only a matching, accepted request can start the machine.
    // 승인된 원격 요청의 ID가 일치해야 장비를 시작합니다.
    internal sealed class RemoteStart
    {
        public string Id { get; set; }
        public string Name { get; set; }
        public int? HCACK { get; set; }
    }

    // The controller sends a snapshot for late subscribers. The HMI never advances the machine.
    // 뒤늦게 연결한 화면도 복원하도록 제어기가 전체 상태를 보냅니다. HMI는 공정을 진행하지 않습니다.
    internal sealed class Snapshot
    {
        public string Phase { get; set; } = "Ready";
        public string Lamp { get; set; } = "Amber";
        public string Step { get; set; } = "Idle";
        public string Recipe { get; set; } = "Local lot";
        public string GemControl { get; set; } = "Offline";
        public bool WaitingForStart { get; set; }
        public string Fault { get; set; }
        public string Warning { get; set; }
        public string[] Missing { get; set; } = Station.Devices;
        public double AxisMm { get; set; }
        public bool Initialized { get; set; }
        public bool CanHome { get; set; }
        public bool CanStart { get; set; }
        public bool CanReset { get; set; }
        public int Total { get; set; } = Station.Total;
        public int Done { get; set; }
        public int Rejected { get; set; }
        public string Detail { get; set; } = "Waiting for devices";
        public int[] Grades { get; set; } = new int[Station.Total];
        public double[] Positions { get; set; } = new double[6];
        public string[] Labels { get; set; } = new string[6];
    }
}
