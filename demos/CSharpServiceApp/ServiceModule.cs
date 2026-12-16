using System;
using System.Text.Json;
using System.Threading;
using System.Threading.Tasks;
using Microsoft.Extensions.Logging;
using MQTTnet;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace CSharpServiceApp
{
    /// <summary>
    /// Simulates X-axis feedback on separate MQTT topics. No hardware is used.<br/>
    /// 실제 장치 없이 X축의 상태, 위치, 결과를 서로 다른 MQTT 토픽으로 보냅니다.
    /// </summary>
    public class ServiceModule : RealLinkClient
    {
        private const string CommandTopic = "motion/x/cmd";
        private const string ResultTopic = "motion/x/result";
        private const MqttQualityOfServiceLevel Qos = MqttQualityOfServiceLevel.AtLeastOnce;
        private readonly object gate = new object();
        private Task movement = Task.CompletedTask;
        private CancellationTokenSource cancelMove;
        private string lastId;

        /// <inheritdoc />
        public ServiceModule(RealLinkModuleConfig config, ILogger<ServiceModule> logger = null) : base(config, logger)
        {
            OnMessageReceivedAsync += e => HandleCommand(e.ApplicationMessage);
            RequestReceivedAsync += e => ReplyToQuery(e.ApplicationMessage);
            OnDisconnectedAsync += e => CancelMove();
        }

        // A command is a normal publish. Don't run old commands delivered on subscription.
        // 명령은 일반 발행입니다. 구독할 때 받은 보존 명령은 실행하지 않습니다.
        private Task HandleCommand(MqttApplicationMessage message)
        {
            if (message.Topic != CommandTopic || message.Retain)
                return Task.CompletedTask;

            try
            {
                JsonElement input = PayloadHelper.ParseJson(PayloadHelper.FromString(message));
                string id = input.GetProperty("id").GetString();
                if (string.IsNullOrWhiteSpace(id) || id.Length > 64)
                    throw new FormatException("Use a string ID of 1 to 64 characters.");

                // Return a result for a malformed command if we can identify the sender's request.
                // ID를 확인할 수 있으면 잘못된 명령에도 거부 결과를 보냅니다.
                if (!input.TryGetProperty("command", out JsonElement command) || command.ValueKind != JsonValueKind.String ||
                    command.GetString() != "Move" || !input.TryGetProperty("position", out JsonElement position) ||
                    position.ValueKind != JsonValueKind.Number || !position.TryGetDouble(out double target) ||
                    target < 0 || target > 1000)
                    return PublishAsync(ResultTopic, new { id, status = "Rejected" }, Qos);

                // Let the MQTT callback return so that status queries can still be answered.
                // 이동 중에도 상태 조회에 회신할 수 있도록 수신 콜백은 바로 반환합니다.
                lock (gate)
                {
                    if (State == ModuleState.Stopping || !IsConnected || id == lastId)
                        return Task.CompletedTask;
                    if (!movement.IsCompleted)
                        return PublishAsync(ResultTopic, new { id, status = "Busy" }, Qos);

                    // Only the latest accepted ID is remembered in this simulator.
                    // 이 예제는 마지막으로 수락한 ID 하나만 기억합니다.
                    lastId = id;
                    cancelMove?.Dispose();
                    cancelMove = new CancellationTokenSource();
                    movement = SimulateMoveAsync(id, target, cancelMove.Token);
                }
            }
            catch (Exception ex) when (ex is JsonException || ex is InvalidOperationException ||
                ex is FormatException || ex is System.Collections.Generic.KeyNotFoundException)
            {
                Logger.LogWarning(ex, "Invalid command on {Topic}", CommandTopic);
            }
            return Task.CompletedTask;
        }

        // Each demonstration starts at zero. Delays only make the updates visible.
        // 매번 0에서 시작하는 모의 동작입니다. 화면에서 변화를 볼 수 있도록 잠시 기다립니다.
        private async Task SimulateMoveAsync(string id, double target, CancellationToken token)
        {
            try
            {
                Logger.LogInformation("Move {Id} to {Position}", id, target);
                await PublishAsync("motion/x/state", PayloadHelper.ParseJson("\"Moving\""), Qos, cancellationToken: token);
                foreach (double fraction in new[] { 0.25, 0.60, 1.0 })
                {
                    await Task.Delay(300, token);
                    await PublishAsync("motion/x/position", target * fraction, Qos, cancellationToken: token);
                }
                await PublishAsync("motion/x/state", PayloadHelper.ParseJson("\"Ready\""), Qos, cancellationToken: token);
                await PublishAsync(ResultTopic, new { id, status = "Completed", position = target }, Qos, cancellationToken: token);
            }
            catch (OperationCanceledException) when (token.IsCancellationRequested)
            {
                Logger.LogInformation("Cancelled simulation {Id}", id);
            }
            catch (Exception ex)
            {
                Logger.LogError(ex, "Could not publish feedback for {Id}", id);
            }
        }

        // A short question has one reply. The SDK copies the reply topic and correlation ID.
        // 짧은 조회는 한 번만 회신합니다. SDK가 응답 토픽과 요청 ID를 그대로 사용합니다.
        private Task ReplyToQuery(MqttApplicationMessage request)
        {
            if (request.Topic != "serviceApp/request" || request.Retain)
                return Task.CompletedTask;
            return ReplyAsync(request, new { module = Config.ClientId, online = IsConnected,
                time = DateTime.Now.ToString("HH:mm:ss") });
        }

        private Task CancelMove()
        {
            lock (gate)
            {
                cancelMove?.Cancel();
                return movement;
            }
        }

        /// <inheritdoc />
        protected override async Task OnStartingAsync(CancellationToken token)
        {
            await base.OnStartingAsync(token);
            Logger.LogInformation("Simulator {ClientId} connected", Config.ClientId);
        }

        /// <inheritdoc />
        protected override async Task OnStoppingAsync(CancellationToken token)
        {
            await CancelMove();
            lock (gate)
            {
                cancelMove?.Dispose();
                cancelMove = null;
            }
            Logger.LogInformation("Stopping simulator {ClientId}", Config.ClientId);
            await base.OnStoppingAsync(token);
        }
    }
}
