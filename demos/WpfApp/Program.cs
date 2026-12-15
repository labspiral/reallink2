using System;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace WpfApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
            var app = new App();

            // Connect is a UI action. The client restores these subscriptions after a reconnect.
            // 연결은 화면에서 요청합니다. 재연결되면 아래 구독도 자동으로 복원됩니다.
            var config = new RealLinkMqttConfig
            {
                ClientId = "WpfApp",
                IsAutoReconnect = true,
                IsUseSharedMemory = false,
                SubscribeTopics = new[] { "b/test", "wpfApp/request" }
            };
            // The window only needs IMqtt. Main owns the client and disposes it after the window closes.
            // 화면은 IMqtt로 통신합니다. 클라이언트는 Main에서 만들고 창이 닫히면 해제합니다.
            using (IMqtt client = RealLinkFactory.Create(config))
            {
                client.Logger.LogInformation("Opening WpfApp");
                using (var view = new MainViewModel(client))
                {
                    var window = new MainWindow();
                    window.DataContext = view;
                    app.Run(window);
                }
            }
        }
    }
}
