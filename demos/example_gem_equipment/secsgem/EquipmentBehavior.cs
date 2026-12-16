using System;
using System.Diagnostics;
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
        private long startUntil;

        public override string NormalizeInput(string topic, string text)
        {
            // Control mode and permission to start are separate, short-lived signals.
            // 원격 제어 상태와 시작 허가는 별개입니다. 갱신이 끊긴 값은 사용하지 않습니다.
            long until = string.Equals(text, "true", StringComparison.OrdinalIgnoreCase)
                ? Stopwatch.GetTimestamp() + 2 * Stopwatch.Frequency : 0;
            if (topic.EndsWith("/gem/remote", StringComparison.Ordinal))
                Interlocked.Exchange(ref remoteUntil, until);
            if (topic.EndsWith("/gem/startEnabled", StringComparison.Ordinal))
                Interlocked.Exchange(ref startUntil, until);
            return text;
        }

        public override ValueTask<SecsMessage> HandleGemRequestAsync(SecsMessage request, CancellationToken token)
        {
            if (request.S != 2 || request.F != 41) return default;
            Item data = request.SecsItem;
            bool valid = data != null && data.Format == SecsFormat.List && data.Count == 2 &&
                data[0].Format == SecsFormat.ASCII && data[0].GetString() == "START" &&
                data[1].Format == SecsFormat.List && data[1].Count == 0;
            token.ThrowIfCancellationRequested();
            long now = Stopwatch.GetTimestamp();
            bool allowed = valid && Interlocked.Read(ref remoteUntil) > now &&
                Interlocked.Exchange(ref startUntil, 0) > now;
            byte code = allowed ? (byte)0 : valid ? (byte)2 : (byte)1;
            return new ValueTask<SecsMessage>(new SecsMessage(2, 42, false) { SecsItem = L(B(code), L()) });
        }
    }
}
