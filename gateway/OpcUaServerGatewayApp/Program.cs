using SpiralLab.RealLink2.Gateway;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        // The host loads the mapping and manages start, stop and reset. Customize only the behavior below.
        // 매핑 로드와 시작, 중지, 리셋은 호스트가 처리합니다. 장비별 변환은 아래 클래스에서 작성하세요.
        await GatewayDemo.RunAsync(GatewayKind.OpcUaServer, new EquipmentBehavior(), args);
    }
}

sealed class EquipmentBehavior : GatewayBehavior
{
    /// <summary>
    /// Convert the equipment's ON/OFF signal to a Boolean for the Line.Ready node.<br/>
    /// 장비의 ON/OFF 신호를 Line.Ready 노드의 논리값으로 변환합니다.
    /// <example><code>// equipment/eq01/state/ready → ON → true</code></example>
    /// </summary>
    public override string NormalizeInput(string topic, string text)
    {
        if (topic.EndsWith("/ready", StringComparison.Ordinal))
        {
            if (text == "ON") return "true";
            if (text == "OFF") return "false";
        }
        return text;
    }
}
