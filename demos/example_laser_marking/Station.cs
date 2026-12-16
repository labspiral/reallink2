namespace Equipment
{
    // All roles in this solution share one station contract.
    // 이 솔루션의 모든 모듈은 같은 장비 규약을 사용합니다.
    internal static class Station
    {
        internal const string Project = "laser_marking";
        internal const string Root = "equipment/" + Project + "/01/";
        internal const string Title = "Laser marking";
        internal const string Subtitle = "Serial marking";
        internal const string Axis = "motion";
        internal const int Home = 0;
        internal const string Owner = "controller";
        internal const string Fault = "E201 · Enclosure open";
        internal const string Warning = "W201 · Lens service due";
        internal const int Total = 6;
        internal static readonly string[] Recipes = { "Serial A", "Lot B" };
        internal static readonly string[] Devices = { "recipe", "motion", "vision", "marker" };
    }
}
