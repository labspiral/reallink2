using System;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MQTTnet;
using SpiralLab.RealLink2;

namespace CSharpServiceApp
{
    /// <summary>
    /// Receives MQTT messages and handles requests while hosted as a Windows service.<br/>
    /// Windows 서비스에서 MQTT 메시지를 받고 요청에 회신합니다.
    /// </summary>
    public class ServiceModule : RealLinkClient
    {
        /// <inheritdoc />
        public ServiceModule(RealLinkModuleConfig config, ILogger<ServiceModule> logger = null) : base(config, logger)
        {
            OnMessageReceivedAsync += args => ProcessReceiveMessage(args.ApplicationMessage);
            RequestReceivedAsync += args => ProcessReceiveResponseMessage(args.ApplicationMessage);
        }

        /// <summary>
        /// Records metadata for an ordinary publish.<br/>
        /// 일반 발행 메시지의 정보를 기록합니다.
        /// </summary>
        /// <param name="message">The received publish.<br/>구독으로 받은 메시지입니다.</param>
        protected virtual Task ProcessReceiveMessage(MqttApplicationMessage message)
        {
            LogReceivedMessage(message, "publish");
            return Task.CompletedTask;
        }

        /// <summary>
        /// Logs the request and sends its reply.<br/>
        /// 받은 요청을 기록하고 요청자에게 회신합니다.
        /// </summary>
        /// <param name="message">The original request message.<br/>받은 원본 요청 메시지입니다.</param>
        protected virtual Task ProcessReceiveResponseMessage(MqttApplicationMessage message)
        {
            LogReceivedMessage(message, "request");
            return ReplyAsync(message, new
            {
                message = "Reallink2 response message",
                time = DateTime.Now.ToString("HH:mm:ss"),
            });
        }

        private void LogReceivedMessage(MqttApplicationMessage message, string kind)
        {
            // Keep high-rate message diagnostics at Debug. Lifecycle events use Information.
            // 빈번한 메시지 진단은 Debug로 기록하고 서비스 상태는 Information으로 남깁니다.
            if (Logger.IsEnabled(LogLevel.Debug))
            {
#if NETFRAMEWORK
                int bytes = message.PayloadSegment.Count;
#else
                long bytes = message.Payload.Length;
#endif
                Logger.LogDebug("Received MQTT {Kind} on {Topic} ({PayloadBytes} bytes)", kind, message.Topic, bytes);
            }
        }

        /// <inheritdoc />
        protected override async Task OnStartingAsync(CancellationToken stoppingToken)
        {
            Logger.LogInformation(new EventId(100, "Starting"), "MQTT client {ClientId} is starting", Config.ClientId);
            await base.OnStartingAsync(stoppingToken);
            Logger.LogInformation(new EventId(101, "Connected"), "MQTT client {ClientId} connected", Config.ClientId);
        }

        /// <inheritdoc />
        protected override Task OnStoppingAsync(CancellationToken cancellationToken)
        {
            Logger.LogInformation(new EventId(102, "Stopping"), "MQTT client {ClientId} is stopping", Config.ClientId);
            return base.OnStoppingAsync(cancellationToken);
        }

        /// <inheritdoc />
        protected override Task OnResetAsync(CancellationToken token)
        {
            Logger.LogInformation(new EventId(103, "Reset"), "Reset service {ClientId}", Config.ClientId);
            return base.OnResetAsync(token);
        }
    }
}
