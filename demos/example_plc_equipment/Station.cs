namespace Equipment
{
    // All roles in this solution share one station contract.
    // 이 솔루션의 모든 모듈은 같은 장비 규약을 사용합니다.
    internal static class Station
    {
        internal const string Project = "plc_equipment";
        internal const string Root = "equipment/" + Project + "/01/";
        internal const string Title = "PLC equipment";
        internal const string Subtitle = "Modbus TCP";
        internal const string Axis = "motion";
        internal const int Home = 0;
        internal const string Owner = "controller";
        internal const string Fault = "E601 · Pressure trip";
        internal const string Warning = "W601 · Filter service due";
        internal const int Total = 5;
        internal static readonly string[] Recipes = { "60 kPa", "85 kPa" };
        internal static readonly string[] Devices = { "plc", "modbus", "motion" };
    }
}
