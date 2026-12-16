using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;
using Secs4Net;
using static Secs4Net.Item;
using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
namespace Equipment
{
    internal static class Program
    {
        private static async Task Main()
        {
            using (var device = new Simulator())
                await ModuleHost.RunAsync(device);
        }
    }

    // Act as the local factory host and acknowledge equipment reports.
    // 공장 호스트를 모의하고 장비의 보고에 응답합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("host", "Act as the local factory host and acknowledge equipment reports.", 120) { }

        protected override Reply Measure(Command request)
        {
            return new Reply();
        }

        private sealed class Log : ISecsGemLogger { }
        private SecsGem host;
        private int reports;

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            // Active HSMS connects to the passive SECS/GEM gateway, never to a factory host.
            // 능동 HSMS 연결은 로컬 수동형 게이트웨이만 대상으로 합니다.
            var settings = Options.Create(new SecsGemOptions { IpAddress = "127.0.0.1",
                Port = 15501, DeviceId = 0, IsActive = true, T5 = 1000, T3 = 3000 });
            var log = new Log();
            while (!token.IsCancellationRequested)
            {
                try
                {
                    await using var connection = new HsmsConnection(settings, log);
                    using var session = new SecsGem(settings, connection, log);
                    using var cycle = CancellationTokenSource.CreateLinkedTokenSource(token);
                    host = session;
                    connection.Start(cycle.Token);
                    while (connection.State != ConnectionState.Selected) await Task.Delay(80, token);
                    using var establish = new SecsMessage(1, 13, true) { SecsItem = L() };
                    using var ack = await host.SendAsync(establish, token);
                    using var online = new SecsMessage(1, 17, true);
                    using var response = await host.SendAsync(online, token);
                    if (ack.F != 14 || response.F != 18) throw new InvalidOperationException("GEM offline");
                    Task listen = ReceiveAsync(cycle.Token);
                    Task commands = base.ExecuteAsync(cycle.Token);
                    try
                    {
                        while (connection.State == ConnectionState.Selected && !commands.IsCompleted && !listen.IsCompleted)
                        {
                            if (IsConnected)
                                await PublishAsync(Link.Root + "feedback/online", 1, cancellationToken: token);
                            await Task.Delay(450, token);
                        }
                    }
                    finally
                    {
                        cycle.Cancel();
                        try { await Task.WhenAll(commands, listen); }
                        catch (OperationCanceledException) when (cycle.IsCancellationRequested) { }
                    }
                }
                catch (Exception ex) when (!token.IsCancellationRequested)
                {
                    Logger.LogWarning(ex, "Host session lost");
                }
                await Task.Delay(600, token);
            }
        }

        private async Task ReceiveAsync(CancellationToken token)
        {
            await foreach (var request in host.GetPrimaryMessageAsync(token))
            {
                using var report = request.PrimaryMessage;
                if (report.S == 6 && report.F == 11)
                {
                    using var ack = new SecsMessage(6, 12, false) { SecsItem = B(0) };
                    await request.TryReplyAsync(ack, token);
                    if (report.SecsItem[1].FirstValue<uint>() == 1001)
                        await PublishAsync(Link.Root + "feedback/event", ++reports, cancellationToken: token);
                }
                else if (report.S == 5 && report.F == 1)
                {
                    using var ack = new SecsMessage(5, 2, false) { SecsItem = B(0) };
                    await request.TryReplyAsync(ack, token);
                    await PublishAsync(Link.Root + "feedback/alarm", report.SecsItem[1].FirstValue<uint>(),
                        cancellationToken: token);
                }
            }
        }

        protected override async Task BeforeReplyAsync(Command request, Reply reply, CancellationToken token)
        {
            if (request.Name == "Start")
            {
                using var start = new SecsMessage(2, 41, true) { SecsItem = L(Item.A("START"), L()) };
                using var result = await host.SendAsync(start, token);
                if (result.F != 42 || result.SecsItem[0].FirstValue<byte>() != 0) reply.Error = "START rejected";
                else reply.Text = "S2F42  ·  HCACK 0";
            }
            else if (request.Name == "Query")
            {
                using var query = new SecsMessage(1, 3, true) { SecsItem = L(U4(101)) };
                using var result = await host.SendAsync(query, token);
                if (result.F != 4 || result.SecsItem[0].Count == 0) reply.Error = "No SVID 101";
                else reply.Value = (int)result.SecsItem[0].FirstValue<uint>();
            }
            else reply.Error = "Unknown host task";
        }
    }
}
