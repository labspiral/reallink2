using System;
using Microsoft.Extensions.Logging;
using System.Windows.Forms;
using SpiralLab.RealLink2;

namespace WinFormsApp
{
    internal static class Program
    {
        [STAThread]
        private static void Main()
        {
#if NETFRAMEWORK
            Application.EnableVisualStyles();
            Application.SetCompatibleTextRenderingDefault(false);
#else
            ApplicationConfiguration.Initialize();
#endif

            // Connect is a UI action. The client restores these subscriptions after a reconnect.
            // 연결은 화면에서 요청합니다. 재연결되면 아래 구독도 자동으로 복원됩니다.
            var config = new RealLinkMqttConfig
            {
                ClientId = "WinFormsApp",
                IsAutoReconnect = true,
                IsUseSharedMemory = false,
                SubscribeTopics = new[] { "b/test", "winformApp/request" }
            };
            // The window only needs IMqtt. Main owns the client and disposes it after the window closes.
            // 화면은 IMqtt로 통신합니다. 클라이언트는 Main에서 만들고 창이 닫히면 해제합니다.
            using (IMqtt client = RealLinkFactory.Create(config))
            {
                client.Logger.LogInformation("Opening WinFormsApp");
                using (var form = new Form1(client))
                    Application.Run(form);
            }
        }
    }
}
