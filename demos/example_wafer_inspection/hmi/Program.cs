using System;
using System.Windows;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace WaferInspection.Hmi
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            // The HMI requests actions and displays feedback. It never drives the stage directly.
            // HMI는 조작을 요청하고 응답을 표시합니다. 스테이지를 직접 구동하지 않습니다.
            var config = new RealLinkMqttConfig
            {
                ClientId = "hmi",
                IsAutoReconnect = true,
                // Connect once. The SDK also restores these subscriptions after a reconnect.
                // 최초 연결과 재연결 시 SDK가 아래 토픽을 구독합니다.
                SubscribeTopics = new[] { StationTopics.State, StationTopics.Ack, StationTopics.Alarm, StationTopics.Finished }
            };
            using (IMqtt client = RealLinkFactory.Create(config))
            {
                client.Logger.LogInformation("Opening the WI-01 inspection panel.");
                var app = new Application();
                app.Run(new MainWindow(client));
            }
        }
    }
}
