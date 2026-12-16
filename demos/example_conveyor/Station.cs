namespace Equipment
{
    // All roles in this solution share one station contract.
    // 이 솔루션의 모든 모듈은 같은 장비 규약을 사용합니다.
    internal static class Station
    {
        internal const string Project = "conveyor";
        internal const string Root = "equipment/" + Project + "/01/";
        internal const string Title = "Conveyor";
        internal const string Subtitle = "Inline sorting";
        internal const string Axis = "belt";
        internal const int Home = 0;
        internal const string Owner = "controller";
        internal const string Fault = "E301 · Transfer jam";
        internal const string Warning = "W301 · Bin nearly full";
        internal const int Total = 12;
        internal static readonly string[] Recipes = { "Standard", "Fast" };
        internal static readonly string[] Devices = { "loader", "belt", "vision", "sorter", "unloader" };
    }
}
