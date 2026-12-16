using System;
using System.Windows;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // Connect restores these subscriptions. The controller sends the state and acknowledges each command.
            // 연결하면 아래 토픽을 구독합니다. 제어기가 현재 상태와 명령별 승인 결과를 보냅니다.
            var config = new RealLinkMqttConfig
            {
                ClientId = Station.Project + "_hmi",
                IsAutoReconnect = true,
                SubscribeTopics = new[] { Station.Root + "state", Station.Root + "control/ack", Station.Root + "+/image" }
            };
            using (IMqtt client = RealLinkFactory.Create(config))
            {
                client.Logger.LogInformation("Opening {Station} operator panel", Station.Title);
                new Application().Run(new OperatorWindow(client));
            }
        }
    }
}
