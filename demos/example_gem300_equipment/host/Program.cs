using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using Secs4Net;
using SpiralLab.RealLink2;
using static Secs4Net.Item;

namespace Equipment
{
    internal static class Program
    {
        private static async Task Main()
        {
            using (var host = new FactoryHost())
                await ModuleHost.RunAsync(host);
        }
    }

    // The operator simulates a factory request. Only the gateway may issue gem300/command.
    // 운전자는 호스트의 요청을 모의합니다. 장비 지령은 게이트웨이에서만 보냅니다.
    internal sealed class FactoryHost : RealLinkClient
    {
        private sealed class Log : ISecsGemLogger { }
        private TopicValue last;
        private SecsGem host;

        internal FactoryHost() : base(new RealLinkModuleConfig
        {
            ProjectName = Station.Project, ClientId = "gem300_equipment_host",
            Description = "Simulate a factory host over loopback HSMS.",
            IsAutoReconnect = true, SubscribeTopics = new[] { "gem300/host", "gem300/state" }
        }) { }

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var settings = Options.Create(new SecsGemOptions
            {
                IsActive = true, IpAddress = "127.0.0.1", Port = 5502, DeviceId = 0, T5 = 1000
            });
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using var cycle = CancellationTokenSource.CreateLinkedTokenSource(token);
                    var log = new Log();
                    await using var link = new HsmsConnection(settings, log);
                    using var session = new SecsGem(settings, link, log);
                    host = session;
                    link.Start(cycle.Token);
                    while (link.State != ConnectionState.Selected) await Task.Delay(100, token);
                    if (!await Send(1, 13, L(), token) || !await Send(1, 17, null, token))
                        throw new InvalidOperationException("GEM offline");
                    Logger.LogInformation("HSMS selected · GEM online");
                    TryRead("gem300/host", out last);
                    Task receive = Reports(cycle.Token);
                    try
                    {
                        while (link.State == ConnectionState.Selected && !receive.IsCompleted)
                        {
                            TopicValue value;
                            if (TryRead("gem300/host", out value) && last != value)
                            {
                                last = value;
                                if (!value.IsRetained && DateTimeOffset.UtcNow - value.ReceivedAt < TimeSpan.FromSeconds(2))
                                {
                                    bool ok = await Request(value.Text, token);
                                    await PublishAsync("gem300/reply", value.Text + (ok ? " · Accepted" : " · Rejected"));
                                }
                            }
                            await Task.Delay(80, token);
                        }
                    }
                    finally
                    {
                        cycle.Cancel();
                        try { await receive; } catch (OperationCanceledException) { }
                    }
                }
                catch (Exception ex) when (!token.IsCancellationRequested)
                {
                    Logger.LogWarning(ex, "HSMS disconnected");
                }
                await Task.Delay(1000, token);
            }
        }

        private async Task Reports(CancellationToken token)
        {
            await foreach (var request in host.GetPrimaryMessageAsync(token))
            {
                using var message = request.PrimaryMessage;
                if ((message.S == 5 && message.F == 1) || (message.S == 6 && message.F == 11))
                {
                    using var reply = new SecsMessage(message.S, (byte)(message.F + 1), false) { SecsItem = B(0) };
                    await request.TryReplyAsync(reply, token);
                    await PublishAsync("gem300/notice", "S" + message.S + "F" + message.F + " · " +
                        message.SecsItem[1].FirstValue<uint>(), cancellationToken: token);
                }
            }
        }

        private async Task<bool> Send(byte stream, byte function, Item body, CancellationToken token)
        {
            using var request = new SecsMessage(stream, function, true) { SecsItem = body };
            using var reply = await host.SendAsync(request, token);
            if (reply.S != stream || reply.F != function + 1) return false;
            Item result = reply.SecsItem;
            if (stream == 1 && function == 17) return result.FirstValue<byte>() == 0;
            if (stream == 14) return result[2][0].FirstValue<byte>() == 0;
            if (stream == 16 && function == 11) return result[1][0].FirstValue<bool>();
            if (stream == 16) return result[0].FirstValue<bool>();
            return result[0].FirstValue<byte>() == 0;
        }

        // Manual start separates carrier verification, job creation and execution.
        // 캐리어 확인, 작업 생성, 실행을 각각 별도 요청으로 처리합니다.
        private async Task<bool> Request(string action, CancellationToken token)
        {
            Logger.LogInformation("Host request {Action}", action);
            const string carrier = Station.Carrier;
            if (action == "Prepare")
            {
                TopicValue value;
                if (!TryRead("gem300/state", out value)) return false;
                var state = value.ReadJson<GatewayState>();
                if (state.bound == "" && !await Send(3, 17, L(U4(1), Item.A("Bind"), Item.A(carrier), U1(1), L()), token)) return false;
                if (!state.verified && !await Send(3, 17, L(U4(2), Item.A("ProceedWithCarrier"), Item.A(carrier), U1(1),
                    L(L(Item.A("SlotMap"), U1(1, 1, 1, 0, 0)))), token)) return false;
                if (state.jobs.Length == 0 && !await Send(16, 11, L(U4(3), Item.A("PJ01"), B(13),
                    L(L(Item.A(carrier), L(U1(1), U1(2), U1(3)))), L(U1(1), Item.A(Station.Recipe), L()), Item.Boolean(false), L()), token))
                    return false;
                return await Send(14, 9, L(Item.A(""), Item.A("ControlJob"),
                    L(L(Item.A("ObjID"), Item.A("CJ01")), L(Item.A("ProcessingCtrlSpec"), L(L(Item.A("PJ01"), L(), L()))))), token);
            }
            if (action == "Release")
                return await Send(3, 17, L(U4(4), Item.A("CancelCarrier"), Item.A(carrier), U1(1), L()), token);

            byte code;
            switch (action)
            {
                case "Start": code = 1; break;
                case "Pause": code = 2; break;
                case "Resume": code = 3; break;
                case "Cancel": code = 4; break;
                case "Stop": code = 6; break;
                case "Abort": code = 7; break;
                default: return false;
            }
            return await Send(16, 27, L(Item.A("CJ01"), U1(code), L()), token);
        }
    }
}
