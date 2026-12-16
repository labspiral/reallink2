using System;
using System.Threading;
using System.Threading.Tasks;
using Secs4Net;
using SpiralLab.RealLink2.Gateway;
using static Secs4Net.Item;

namespace Equipment
{
    // Acknowledge an empty START request only in the equipment's remote authorization window.
    // 장비가 원격 시작을 허용한 짧은 시간 동안만 인자가 없는 START 요청을 승인합니다.
    internal sealed class EquipmentBehavior : GatewayBehavior
    {
        private long remoteUntil;

        public override string NormalizeInput(string topic, string text)
        {
            if (topic.EndsWith("/gem/remote", StringComparison.Ordinal))
                Interlocked.Exchange(ref remoteUntil, string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)
                    ? DateTime.UtcNow.AddSeconds(2).Ticks : 0);
            return text;
        }

        public override ValueTask<SecsMessage> HandleGemRequestAsync(SecsMessage request, CancellationToken token)
        {
            if (request.S != 2 || request.F != 41) return default;
            Item data = request.SecsItem;
            bool valid = data != null && data.Format == SecsFormat.List && data.Count == 2 &&
                data[0].Format == SecsFormat.ASCII && data[0].GetString() == "START" &&
                data[1].Format == SecsFormat.List && data[1].Count == 0;
            byte code = valid && Interlocked.Read(ref remoteUntil) > DateTime.UtcNow.Ticks ? (byte)0 : (byte)1;
            return new ValueTask<SecsMessage>(new SecsMessage(2, 42, false) { SecsItem = L(B(code), L()) });
        }
    }
}
