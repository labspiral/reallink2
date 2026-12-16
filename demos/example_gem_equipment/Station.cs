namespace Equipment
{
    // All roles in this solution share one station contract.
    // 이 솔루션의 모든 모듈은 같은 장비 규약을 사용합니다.
    internal static class Station
    {
        internal const string Project = "gem_equipment";
        internal const string Title = "GEM equipment";
        internal const string Subtitle = "Host integration";
        internal const string Axis = "motion";
        internal const int Home = 0;
        internal const string Owner = "equipment";
        internal const string Fault = "E401 · Vacuum lost";
        internal const string Warning = "W401 · Chamber service due";
        internal const int Total = 5;
        internal static readonly string[] Recipes = { "Remote lot", "Local lot" };
        internal static readonly string[] Devices = { "secsgem", "host", "motion" };
    }
}
