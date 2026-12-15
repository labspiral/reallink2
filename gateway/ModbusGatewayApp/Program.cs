using SpiralLab.RealLink2;
using SpiralLab.RealLink2.Gateway;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        // The host loads the mapping and manages start, stop and reset. Customize only the behavior below.
        // 매핑 로드와 시작, 중지, 리셋은 호스트가 처리합니다. 장비별 변환은 아래 클래스에서 작성하세요.
        await GatewayDemo.RunAsync(GatewayKind.Modbus, new EquipmentBehavior(), args);
    }
}

sealed class EquipmentBehavior : GatewayBehavior
{
    /// <summary>
    /// Keep the measurement and add its equipment identity.<br/>
    /// 측정값과 장비 식별 정보를 함께 보냅니다.
    /// </summary>
    public override object CreatePayload(GatewayReading r)
    {
        var values = r.Value as Array;
        return new
        {
            instance = ModuleHost.LauncherModuleId ?? "Modbus",
            count = values == null ? 1 : values.Length,
            value = r.Value, quality = r.Quality, unit = r.Unit, collectedAt = r.CollectedAt,
            register = r.Address, station = "A"
        };
    }
}
