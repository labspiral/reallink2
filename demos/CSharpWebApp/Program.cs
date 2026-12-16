using System.Net;
using System.Text.Json;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace CSharpWebApp
{

    internal class Program
    {
        public static async Task Main(string[] args)
        {
            var builder = WebApplication.CreateBuilder(args);
            if (string.IsNullOrWhiteSpace(builder.Configuration["urls"]))
                builder.WebHost.UseUrls("http://127.0.0.1:5080");

            // The 32 KiB HTTP request limit includes the JSON envelope.
            // 웹 데모의 HTTP 요청 제한 32 KiB에는 JSON 요청 전체가 포함됩니다.
            builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestBodySize = 32 * 1024);
            var address = IPAddress.Parse(builder.Configuration["Mqtt:Address"] ?? "127.0.0.1");
            int port = builder.Configuration.GetValue("Mqtt:Port", 1883);

            var config = new RealLinkMqttConfig
            {
                ClientId = "CSharpWebApp",
                SubscribeTopics = new[] { "CSharpWebApp/request" },
                IpAddress = address,
                PortNo = port,
                IsAutoReconnect = true,
                // IsUseSharedMemory = true
            };
            // One MQTT connection and topic cache serve all HTTP requests. ASP.NET Core disposes it on shutdown.
            // 모든 HTTP 요청은 MQTT 연결과 토픽 캐시 하나를 공유합니다. 종료 시 ASP.NET Core가 해제합니다.
            builder.Services.AddSingleton(service => RealLinkFactory.Create(config, service.GetRequiredService<ILogger<Program>>()));

            var app = builder.Build();
            app.UseDefaultFiles();
            app.UseStaticFiles();
            app.Use(HandleErrors);
            app.MapPost("/api/connect", Connect);
            app.MapPost("/api/watch", Subscribe);
            app.MapPost("/api/publish", Publish);
            app.MapPost("/api/request", RequestReply);
            app.MapGet("/api/value", ReadValue);
            app.MapGet("/api/state", ReadState);
            app.MapDelete("/api/watch", Unsubscribe);
            app.MapPost("/api/disconnect", Disconnect);
            // Bind HTTP first. Creating the MQTT client signals readiness to Launcher.
            // HTTP 수신 준비가 끝난 후 MQTT 클라이언트를 만들어 런처에 준비 완료를 알립니다.
            try
            {
                await app.StartAsync();
                var client = app.Services.GetRequiredService<RealLinkMqttClient>();
                client.RequestReceivedAsync += async e =>
                {
                    if (e.ApplicationMessage.Topic == "CSharpWebApp/request")
                        await client.ReplyAsync(e.ApplicationMessage, new { from = "CSharpWebApp", online = true });
                };
                await client.LogAsync("Web client ready");
                await app.WaitForShutdownAsync(client.ShutdownRequested);
            }
            finally
            {
                await app.DisposeAsync();
            }
        }

        private static async Task<IResult> Connect(RealLinkMqttClient mqtt, CancellationToken token)
        {
            using (var timeout = CancellationTokenSource.CreateLinkedTokenSource(token))
            {
                timeout.CancelAfter(TimeSpan.FromSeconds(4));
                await mqtt.ConnectAsync(timeout.Token);
                mqtt.Logger.LogInformation("Web client connected");
            }
            return Results.NoContent();
        }

        private static async Task<IResult> Subscribe(WatchInput input, RealLinkMqttClient mqtt, CancellationToken token)
        {
            string[] filters = input.Filters;
            if (filters == null && input.Filter != null)
                filters = new string[] { input.Filter };
            if (filters == null || filters.Length == 0)
                return Results.BadRequest(new { error = "Enter one MQTT filter per line." });

            await mqtt.SubscribeAsync(filters, cancellationToken: token);
            mqtt.Logger.LogInformation("Subscribed to {FilterCount} filters", filters.Length);
            return Results.NoContent();
        }

        private static async Task<IResult> Publish(PublishInput input, RealLinkMqttClient mqtt, CancellationToken token)
        {
            if (input.Payload.ValueKind == JsonValueKind.Undefined)
                return Results.BadRequest(new { error = "Enter a JSON payload." });

            if (input.Topic == "motion/x/cmd" && input.Retain)
                return Results.BadRequest(new { error = "Turn off Retain for motion commands." });

            // Keep the JSON content type so Broker can format the live and restored value.
            // 브로커에서 실시간 값과 복원한 값이 모두 JSON으로 보이도록 형식을 유지합니다.
            await mqtt.PublishAsync(input.Topic, input.Payload, MqttQualityOfServiceLevel.AtLeastOnce, input.Retain, token);
            mqtt.Logger.LogInformation("Published JSON to {Topic}", input.Topic);
            return Results.NoContent();
        }

        // A publish confirms delivery to the broker at QoS 1. A request waits for the responding app.
        // QoS 1 발행은 브로커의 확인을 받고, 요청은 상대 앱의 회신까지 기다립니다.
        private static async Task<IResult> RequestReply(PublishInput input, RealLinkMqttClient mqtt, CancellationToken token)
        {
            if (input.Payload.ValueKind == JsonValueKind.Undefined || input.Retain)
                return Results.BadRequest(new { error = "Send a JSON request without Retain." });
            try
            {
                var reply = await mqtt.RequestAsync(input.Topic, input.Payload, TimeSpan.FromSeconds(3), token);
                if (reply.Payload.Length > 32768)
                    return Results.Problem("Reply exceeds the 32 KiB demo limit.", statusCode: 502);
                mqtt.Logger.LogInformation("Reply received for {Topic}", input.Topic);
                return Results.Ok(new { text = PayloadHelper.FromString(reply) });
            }
            catch (TimeoutException)
            {
                mqtt.Logger.LogWarning("No reply on {Topic} within 3 seconds", input.Topic);
                return Results.Json(new { error = "No reply in 3 seconds. Check the responding app and its subscription. The request may already have been processed." }, statusCode: 504);
            }
        }

        private static IResult ReadValue(string topic, RealLinkMqttClient mqtt)
        {
            if (mqtt.TryRead(topic, out TopicValue value))
                return Results.Ok(value);
            return Results.NotFound();
        }

        private static async Task<IResult> Unsubscribe(string filter, RealLinkMqttClient mqtt, CancellationToken token)
        {
            await mqtt.UnsubscribeAsync(filter, token);
            mqtt.Logger.LogInformation("Unsubscribed from {Filter}", filter);
            return Results.NoContent();
        }

        private static async Task<IResult> Disconnect(RealLinkMqttClient mqtt)
        {
            await mqtt.DisconnectAsync();
            mqtt.Logger.LogInformation("Web client disconnected");
            return Results.NoContent();
        }

        // The browser refreshes the list and selected value in one HTTP request.
        // 브라우저에서 한 번의 HTTP 요청으로 목록과 선택한 값을 갱신합니다.
        private static IResult ReadState(string search, string selected, RealLinkMqttClient mqtt)
        {
            TopicValue value = null;
            if (!string.IsNullOrEmpty(selected))
                mqtt.TryRead(selected, out value);

            var latest = mqtt.Topics.Snapshot(150, search?.Trim());
            return Results.Ok(new
            {
                mqtt.IsConnected,
                endpoint = mqtt.Endpoint,
                filters = mqtt.SubscribedItems.Select(item => item.topic).OrderBy(topic => topic, StringComparer.Ordinal),
                latest = latest.Select(sample => new { sample.topic, sample.value.ReceivedAt, sample.value.IsRetained }),
                value
            });
        }

        private static async Task HandleErrors(HttpContext context, RequestDelegate next)
        {
            try
            {
                await next(context);
            }
            catch (OperationCanceledException) when (context.RequestAborted.IsCancellationRequested)
            {
                // The browser has already closed the request.
                // 브라우저에서 이미 요청을 닫았습니다.
            }
            catch (OperationCanceledException) when (!context.Response.HasStarted)
            {
                context.Response.StatusCode = 408;
                await context.Response.WriteAsJsonAsync(new { error = "The MQTT operation expired or was canceled." });
            }
            catch (Exception ex) when (!context.Response.HasStarted)
            {
                context.RequestServices.GetRequiredService<RealLinkMqttClient>().Logger.LogWarning(
                    "Web operation {Path} failed ({Reason})", context.Request.Path, ex.GetType().Name);
                var badRequest = ex as BadHttpRequestException;
                context.Response.StatusCode = badRequest == null ? 400 : badRequest.StatusCode;
                await context.Response.WriteAsJsonAsync(new { error = ex.GetBaseException().Message });
            }
        }
    }

    internal class WatchInput
    {
        public string Filter { get; set; }
        public string[] Filters { get; set; }
    }

    internal class PublishInput
    {
        public string Topic { get; set; }
        public JsonElement Payload { get; set; }
        public bool Retain { get; set; }
    }
}
