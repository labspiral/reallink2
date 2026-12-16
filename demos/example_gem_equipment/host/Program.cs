using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;
using Secs4Net;
using static Secs4Net.Item;
using System;
using Microsoft.Extensions.Logging;
using Microsoft.Extensions.Options;
using MQTTnet.Protocol;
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

        // Give the operator time to cancel a pending host request in this simulation.
        // 모의 호스트가 응답하기 전에 운전자가 취소할 시간을 줍니다.
        protected override int Duration(Command request)
        {
            return request.Name == "Start" ? 650 : base.Duration(request);
        }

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
                    await PublishAsync(Station.Root + "feedback/communicating", 2, cancellationToken: token);
                    using var establish = new SecsMessage(1, 13, true) { SecsItem = L() };
                    using var ack = await host.SendAsync(establish, token);
                    // S1F14 establishes GEM communication. S1F18 confirms the separate online request.
                    // S1F14로 통신 수립을 확인하고 S1F18로 온라인 전환 승인을 따로 확인합니다.
                    if (ack.S != 1 || ack.F != 14 || ack.SecsItem[0].FirstValue<byte>() != 0)
                        throw new InvalidOperationException("S1F14 rejected");
                    await PublishAsync(Station.Root + "feedback/communicating", 1, cancellationToken: token);
                    using var online = new SecsMessage(1, 17, true);
                    using var response = await host.SendAsync(online, token);
                    if (response.S != 1 || response.F != 18 || response.SecsItem.FirstValue<byte>() != 0)
                        throw new InvalidOperationException("GEM offline");
                    Task listen = ReceiveAsync(cycle.Token);
                    Task commands = base.ExecuteAsync(cycle.Token);
                    try
                    {
                        while (connection.State == ConnectionState.Selected && !commands.IsCompleted && !listen.IsCompleted)
                        {
                            if (IsConnected)
                            {
                                await PublishAsync(Station.Root + "feedback/communicating", 1, cancellationToken: token);
                                await PublishAsync(Station.Root + "feedback/online", 1, cancellationToken: token);
                            }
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
                // Withdraw the heartbeat on a lost HSMS session. The controller also checks its age.
                // HSMS 연결을 잃으면 즉시 알립니다. 제어기에서도 신호 유효 시간을 확인합니다.
                if (!token.IsCancellationRequested) await ReportOfflineAsync(token);
                await Task.Delay(600, token);
            }
        }

        protected override Task OnStoppingAsync(CancellationToken token)
        {
            return ReportOfflineAsync(token);
        }

        private async Task ReportOfflineAsync(CancellationToken token)
        {
            // Report a normal shutdown before disconnecting. A lost process expires by heartbeat.
            // 정상 종료는 연결 해제 전에 알리고, 비정상 종료는 상태 신호 만료로 판단합니다.
            if (!IsConnected) return;
            await PublishAsync(Station.Root + "feedback/online", 0, cancellationToken: token);
            await PublishAsync(Station.Root + "feedback/communicating", 0, cancellationToken: token);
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
                        await PublishAsync(Station.Root + "feedback/event", ++reports, cancellationToken: token);
                }
                else if (report.S == 5 && report.F == 1)
                {
                    using var ack = new SecsMessage(5, 2, false) { SecsItem = B(0) };
                    await request.TryReplyAsync(ack, token);
                    await PublishAsync(Station.Root + "feedback/alarm", report.SecsItem[1].FirstValue<uint>(),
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
                Item data = result.SecsItem;
                if (result.S != 2 || result.F != 42 || data == null || data.Format != SecsFormat.List ||
                    data.Count != 2 || data[0].Format != SecsFormat.Binary || data[0].Count != 1 ||
                    data[1].Format != SecsFormat.List || data[1].Count != 0 || data[0].FirstValue<byte>() != 0)
                {
                    reply.Error = "START rejected";
                    return;
                }

                // The simulated host forwards S2F42 approval once. Never retain or retry a start.
                // 모의 호스트가 S2F42 승인 후 한 번만 전달합니다. 시작 명령은 보존하거나 재시도하지 않습니다.
                var command = new RemoteStart { Id = request.Id, Name = "START", HCACK = 0 };
                bool sent = await PublishAsync(Station.Root + "gem/remote/start", command,
                    MqttQualityOfServiceLevel.AtLeastOnce, isRetain: false, cancellationToken: token);
                if (sent) reply.Text = "S2F42  ·  HCACK 0";
                else reply.Error = "START delivery uncertain";
            }
            else if (request.Name == "Query")
            {
                // Read the actual gateway values back in the same order as the SVID list.
                // SVID 요청 순서대로 게이트웨이가 실제로 반환한 상태를 확인합니다.
                using var query = new SecsMessage(1, 3, true) { SecsItem = L(U4(101), U4(105), U4(106), U4(107)) };
                using var result = await host.SendAsync(query, token);
                Item values = result.SecsItem;
                if (result.S != 1 || result.F != 4 || values == null || values.Format != SecsFormat.List ||
                    values.Count != 4 || values[0].Format != SecsFormat.U4 || values[0].Count == 0 ||
                    values[1].Format != SecsFormat.ASCII || values[2].Format != SecsFormat.ASCII ||
                    values[3].Format != SecsFormat.ASCII)
                {
                    reply.Error = "Check SVID 101 and 105–107";
                    return;
                }
                reply.Value = (int)values[0].FirstValue<uint>();
                reply.Text = values[1].GetString() + " / " + values[2].GetString() + " / " + values[3].GetString();
            }
            else reply.Error = "Unknown host task";
        }
    }
}
