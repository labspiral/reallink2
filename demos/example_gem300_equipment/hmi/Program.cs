using System;
using System.Windows;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            var config = new RealLinkMqttConfig
            {
                ClientId = "gem300_equipment_hmi", IsAutoReconnect = true,
                SubscribeTopics = new[] { "gem300/state", "gem300/processing", "gem300/reply",
                    "gem300/notice", "gem300/motion/position" }
            };
            using (IMqtt client = RealLinkFactory.Create(config))
                new Application().Run(new OperatorWindow(client));
        }
    }
}
