using Secs4Net;
using SpiralLab.RealLink2.Gateway;
using static Secs4Net.Item;

internal static class Program
{
    private static async Task Main(string[] args)
    {
        // The host loads the mapping and manages start, stop and reset. Customize only the behavior below.
        // 매핑 로드와 시작, 중지, 리셋은 호스트가 처리합니다. 장비별 변환은 아래 클래스에서 작성하세요.
        await GatewayDemo.RunAsync(GatewayKind.SecsGem, new EquipmentBehavior(), args);
    }
}

sealed class EquipmentBehavior : GatewayBehavior
{
    /// <summary>
    /// Convert legacy state strings for SVID 103.<br/>
    /// SVID 103의 장비 상태 문자열을 변환합니다.
    /// </summary>
    public override string? NormalizeInput(string topic, string text)
    {
        if (topic == "equipment/eq01/state/ready")
        {
            if (text == "ON") return "true";
            if (text == "OFF") return "false";
        }
        return text;
    }

    /// <summary>
    /// Display host text or run the single local diagnostic command. Unknown commands are rejected.<br/>
    /// 호스트의 단말 메시지를 표시하고 예제 진단 명령만 실행합니다. 다른 명령은 거부됩니다.
    /// </summary>
    public override ValueTask<SecsMessage?> HandleGemRequestAsync(SecsMessage request, CancellationToken token)
    {
        token.ThrowIfCancellationRequested();
        var data = request.SecsItem;
        SecsMessage? reply = null;
        if (data != null && data.Format == SecsFormat.List && data.Count == 2)
        {
            if (request.S == 10 && request.F == 3 && data[0].Format == SecsFormat.Binary && data[0].Count == 1
                && data[1].Format == SecsFormat.ASCII && data[1].Count <= 160)
            {
                Console.WriteLine(data[1].GetString());
                reply = new SecsMessage(10, 4, false) { SecsItem = B(0) };
            }
            if (request.S == 2 && request.F == 41 && data[0].Format == SecsFormat.ASCII
                && data[0].GetString() == "DEMO_LOG" && data[1].Format == SecsFormat.List && data[1].Count == 0)
            {
                Console.WriteLine("Remote diagnostic");
                reply = new SecsMessage(2, 42, false) { SecsItem = L(B(0), L()) };
            }
        }
        return new ValueTask<SecsMessage?>(reply);
    }
}
