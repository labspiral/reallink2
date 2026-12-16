using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;
using System.IO;
using System.Net;
using System.Net.Sockets;
using System;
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

    // Simulate a pressure fixture and serve its read-only registers.
    // 가상 가압 지그와 읽기 전용 레지스터를 제공합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("plc", "Simulate a pressure fixture and serve its read-only registers.", 720) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Press" || request.Value < 1 || request.Value > 65535)
                return new Reply { Error = "Bad press command" };
            int target = request.Recipe == "85 kPa" ? 85 : 60;
            int pressure = target + (request.Number == 4 ? -8 : request.Number % 3 - 1);
            registers = (request.Value << 16) | pressure;
            return new Reply { Value = request.Value, Text = "Cycle latched" };
        }

        // HR0 and HR1 change together. The reply only acknowledges the cycle, not its measured pressure.
        // HR0과 HR1을 동시에 바꿉니다. 명령 응답에는 측정값 대신 사이클 번호만 넣습니다.
        private volatile int registers;

        protected override async Task ExecuteAsync(CancellationToken token)
        {
            var listener = new TcpListener(IPAddress.Loopback, 15502);
            listener.Start();
            using (var stop = CancellationTokenSource.CreateLinkedTokenSource(token))
            using (stop.Token.Register(listener.Stop))
            {
                Task server = ServeAsync(listener, stop.Token);
                try { await base.ExecuteAsync(token); }
                finally
                {
                    stop.Cancel();
                    try { await server; }
                    catch (Exception) when (stop.IsCancellationRequested && !server.IsFaulted) { }
                }
            }
        }

        private async Task ServeAsync(TcpListener listener, CancellationToken token)
        {
            while (!token.IsCancellationRequested)
            {
                try
                {
                    using (var socket = await listener.AcceptTcpClientAsync())
                    using (token.Register(socket.Close))
                    using (var stream = socket.GetStream())
                    {
                        // Only the gateway's FC03 read of HR0..HR2 is implemented.
                        // 게이트웨이에서 보내는 HR0~HR2 일괄 읽기(FC03)만 처리합니다.
                        var frame = new byte[12];
                        while (!token.IsCancellationRequested)
                        {
                            int n = 0;
                            while (n < frame.Length)
                            {
                                int read = await stream.ReadAsync(frame, n, frame.Length - n, token);
                                if (read == 0) throw new EndOfStreamException();
                                n += read;
                            }
                            if (frame[2] != 0 || frame[3] != 0 || frame[4] != 0 || frame[5] != 6 ||
                                frame[6] != 1 || frame[7] != 3 || frame[8] != 0 || frame[9] != 0 ||
                                frame[10] != 0 || frame[11] != 3) break;
                            int value = registers;
                            byte[] response = { frame[0], frame[1], 0, 0, 0, 9, 1, 3, 6, (byte)(value >> 24),
                                (byte)(value >> 16), (byte)(value >> 8), (byte)value, 0, 1 };
                            await stream.WriteAsync(response, 0, response.Length, token);
                        }
                    }
                }
                catch (Exception) when (token.IsCancellationRequested) { return; }
                catch (IOException) { /* Wait for a new gateway connection. / 다음 연결을 기다립니다. */ }
            }
        }
    }
}
