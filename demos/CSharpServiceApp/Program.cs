using System.Net;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.DependencyInjection;
using Microsoft.Extensions.Hosting;
using Microsoft.Extensions.Hosting.WindowsServices;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace CSharpServiceApp
{
    public class Program
    {
        private const string ServiceName = "RealLink2.CSharpServiceApp";

        public static async Task Main(string[] args)
        {
            bool isWindowsService = WindowsServiceHelpers.IsWindowsService();
            var config = new RealLinkModuleConfig
            {
                RunMode = isWindowsService ? RunModes.Service : RunModes.Console,
                ClientId = "CSharpServiceApp",
                IpAddress = IPAddress.Loopback,
                // Use true for Windows shared memory.
                // 같은 PC에서 공유메모리를 쓰려면 true로 설정하세요.
                IsUseSharedMemory = false,
                SubscribeTopics = new[] { "a/test", "serviceApp/request", "b/test" },
                IsAutoReconnect = true
            };

            // The service manager and Ctrl+C both cancel the host's stopping token.
            // Windows 서비스 중지와 콘솔 Ctrl+C는 같은 종료 토큰을 사용합니다.
            var builder = Host.CreateDefaultBuilder();
            if (isWindowsService)
                builder.UseWindowsService(options => options.ServiceName = ServiceName);

            builder.ConfigureLogging(ConfigureLogging);
            builder.ConfigureServices(services =>
            {
                services.AddSingleton(config);
                services.AddSingleton<ServiceModule>();
                services.AddHostedService<Worker>();
            });
            await builder.Build().RunAsync();
        }

        // Register only the worker as a hosted service. ModuleHost starts the MQTT client once.
        // 작업자만 호스팅 서비스로 등록합니다. MQTT 클라이언트는 ModuleHost가 한 번만 시작합니다.
        private sealed class Worker : BackgroundService
        {
            private readonly ServiceModule module;
            private readonly IHostApplicationLifetime lifetime;

            public Worker(ServiceModule module, IHostApplicationLifetime lifetime)
            {
                this.module = module;
                this.lifetime = lifetime;
            }

            protected override async Task ExecuteAsync(CancellationToken stoppingToken)
            {
                await ModuleHost.RunAsync(module, cancellationToken: stoppingToken);
                lifetime.StopApplication();
            }
        }

        internal static void ConfigureLogging(ILoggingBuilder logging)
        {
            logging.ClearProviders();
            // Uncomment this block to record CSharpServiceApp events in Event Viewer under Windows Logs > Application.
            // Windows 이벤트 뷰어의 Windows 로그 > 응용 프로그램에 기록하려면 아래 주석을 해제하세요.
            // logging.AddEventLog(settings =>
            // {
            //     settings.LogName = "Application";
            //     settings.SourceName = ServiceName;
            // });
            // logging.AddFilter<Microsoft.Extensions.Logging.EventLog.EventLogLoggerProvider>(null, LogLevel.Information);
        }
    }
}
