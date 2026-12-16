namespace Equipment
{
    // All roles in this solution share one station contract.
    // 이 솔루션의 모든 모듈은 같은 장비 규약을 사용합니다.
    internal static class Station
    {
        internal const string Project = "efem";
        internal const string Root = "equipment/" + Project + "/01/";
        internal const string Title = "EFEM";
        internal const string Subtitle = "Wafer transfer";
        internal const string Axis = "motion";
        internal const int Home = 100;
        internal const string Owner = "scheduler";
        internal const string Fault = "E101 · Access door opened";
        internal const string Warning = "W101 · Low nitrogen flow";
        internal const int Total = 25;
        internal static readonly string[] Recipes = { "Full carrier", "5 wafers" };
        internal static readonly string[] Devices = { "loadport1", "loadport2", "aligner", "motion" };
    }
}
