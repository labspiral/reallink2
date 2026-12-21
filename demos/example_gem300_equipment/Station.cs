namespace Equipment
{
    // Read the same gateway snapshot from the controller, host and HMI.
    // 제어기, 호스트, 화면에서 같은 게이트웨이 상태를 읽습니다.
    internal sealed class GatewayState
    {
        public bool online { get; set; }
        public bool remote { get; set; }
        public bool ready { get; set; }
        public bool verified { get; set; }
        public bool recovery { get; set; }
        public bool alarm { get; set; }
        public string bound { get; set; }
        public string carrier { get; set; }
        public string reason { get; set; }
        public int[] slotMap { get; set; }
        public Job[] jobs { get; set; }
    }

    internal sealed class Job
    {
        public string id { get; set; }
        public string state { get; set; }
        public string control { get; set; }
        public string recipe { get; set; }
        public int chamber { get; set; }
        public int[] returned { get; set; }
    }

    // Use a dedicated loopback broker for this simulation. All topics are non-retained.
    // 모의 장비 전용 로컬 브로커를 사용합니다. 모든 토픽은 보존하지 않습니다.
    internal static class Station
    {
        internal const string Project = "gem300_equipment";
        internal const string Root = "gem300/";
        internal const string Axis = "motion";
        internal const string Carrier = "FOUP01";
        internal const string Recipe = "INSPECT";
        internal static readonly int[] Map = { 1, 1, 1, 0, 0 };
    }
}
