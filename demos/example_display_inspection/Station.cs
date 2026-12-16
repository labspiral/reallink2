namespace Equipment
{
    // All roles in this solution share one station contract.
    // 이 솔루션의 모든 모듈은 같은 장비 규약을 사용합니다.
    internal static class Station
    {
        internal const string Project = "display_inspection";
        internal const string Root = "equipment/" + Project + "/01/";
        internal const string Title = "Display inspection";
        internal const string Subtitle = "Dual camera";
        internal const string Axis = "stage";
        internal const int Home = 0;
        internal const string Owner = "controller";
        internal const string Fault = "E501 · Camera sync lost";
        internal const string Warning = "W501 · Low illumination";
        internal const int Total = 8;
        internal static readonly string[] Recipes = { "RGB panel", "Fine pitch" };
        internal static readonly string[] Devices = { "stage", "left", "right" };
    }
}
