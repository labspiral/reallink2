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
            // No direct commands to the devices. Observe the controller and the camera feeds.
            // 장치에 직접 명령하지 않습니다. 제어기 상태와 카메라 영상을 구독합니다.
            var config = new RealLinkMqttConfig
            {
                ClientId = Station.Project + "_hmi",
                IsAutoReconnect = true,
                SubscribeTopics = new[] { Link.Root + "state", Link.Root + "control/ack",
                    Link.Root + "alarm", Link.Root + "result", Link.Root + "+/image" }
            };
            using (IMqtt client = RealLinkFactory.Create(config))
            {
                client.Logger.LogInformation("Opening {Station} operator panel", Station.Title);
                new Application().Run(new OperatorWindow(client));
            }
        }
    }
}
