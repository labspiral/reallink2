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
            // The controller reports both equipment and GEM state.
            // 장비와 GEM 상태는 모두 제어기에서 받아 표시합니다.
            var config = new RealLinkMqttConfig
            {
                ClientId = Station.Project + "_hmi",
                IsAutoReconnect = true,
                SubscribeTopics = new[] { Station.Root + "state", Station.Root + "control/ack",
                    Station.Root + "alarm", Station.Root + "result" }
            };
            using (IMqtt client = RealLinkFactory.Create(config))
            {
                client.Logger.LogInformation("Opening {Station} operator panel", Station.Title);
                new Application().Run(new OperatorWindow(client));
            }
        }
    }
}
