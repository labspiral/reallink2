using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.Collections.ObjectModel;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Threading;
using CommunityToolkit.Mvvm.ComponentModel;
using CommunityToolkit.Mvvm.Input;
using MQTTnet;
#if NETFRAMEWORK
using MQTTnet.Client;
#endif
using MQTTnet.Protocol;
using SpiralLab.RealLink2;
using SpiralLab.RealLink2.Demos;

namespace WpfApp
{
    /// <summary>
    /// Shows latest values and request replies in the message log.<br/>
    /// 최신 수신값과 요청에 대한 회신을 메시지 로그에 표시합니다.
    /// </summary>
    public partial class MainViewModel : ObservableObject, IDisposable
    {
        private readonly IMqtt client;
        private readonly Dispatcher dispatcher = Dispatcher.CurrentDispatcher;
        private readonly DispatcherTimer refreshTimer;
        private bool connectionRequested;
        private readonly DemoInbox inbox = new DemoInbox();
        private readonly List<DemoLogEntry> batch = new List<DemoLogEntry>(32);

        /// <summary>
        /// The bounded message history displayed by the view.<br/>
        /// 화면에 표시하는 크기 제한 메시지 이력입니다.
        /// </summary>
        public ObservableCollection<DemoLogEntry> MessageLog { get; } = new ObservableCollection<DemoLogEntry>();
        [ObservableProperty] private DemoLogEntry selectedEntry;
        [ObservableProperty] private string selectedMessage = DemoLogEntry.SelectMessage;

        private bool CanConnect => !CanDisconnect;
        private bool CanDisconnect => connectionRequested || client.IsConnected;
        private bool CanPublish => client.IsConnected;

        private void UpdateButtons()
        {
            ConnectCommand.NotifyCanExecuteChanged();
            DisconnectCommand.NotifyCanExecuteChanged();
            PublishCommand.NotifyCanExecuteChanged();
            RequestWinFormsCommand.NotifyCanExecuteChanged();
        }

        /// <summary>
        /// Attaches the message log and commands to the MQTT client.<br/>
        /// 메시지 로그와 명령을 MQTT 클라이언트에 연결합니다.
        /// </summary>
        /// <param name="client">The demo's MQTT connection.<br/>데모에서 사용할 MQTT 클라이언트입니다.</param>
        public MainViewModel(IMqtt client)
        {
            this.client = client;
            client.PropertyChanged += ConnectionStateChanged;
            client.OnMessageReceivedAsync += CaptureAsync;
            client.RequestReceivedAsync += CaptureRequestAsync;
            refreshTimer = new DispatcherTimer(DispatcherPriority.Background) { Interval = TimeSpan.FromMilliseconds(100) };
            refreshTimer.Tick += RefreshMessages;
            refreshTimer.Start();
        }

        private void ConnectionStateChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName != nameof(IMqtt.IsConnected))
                return;
            dispatcher.BeginInvoke(new Action(() =>
            {
                UpdateButtons();
                AppendLog(DemoLogEntry.Status(client.IsConnected ? "Connected" : connectionRequested ? "Reconnecting…" : "Disconnected"));
            }));
        }

        private Task CaptureAsync(MqttApplicationMessageReceivedEventArgs args)
        {
            inbox.Record(args.ApplicationMessage);
            return Task.CompletedTask;
        }

        private Task CaptureRequestAsync(MqttApplicationMessageReceivedEventArgs args)
        {
            // Reply to the original request so the caller can match it to the response.
            // 원본 요청으로 회신하면 요청자가 응답을 구분할 수 있습니다.
            inbox.Record(args.ApplicationMessage, "Request");
            return client.ReplyAsync(args.ApplicationMessage, new { from = "WpfApp", received = true });
        }

        partial void OnSelectedEntryChanged(DemoLogEntry value) =>
            SelectedMessage = value?.Details ?? DemoLogEntry.SelectMessage;

        private void RefreshMessages(object sender, EventArgs e)
        {
            long skipped = inbox.Drain(batch, 32);
            if (skipped > 0)
                AppendLog(DemoLogEntry.Status($"{skipped:N0} older messages skipped in this display."));
            foreach (var message in batch)
                AppendLog(message);
        }

        private void AppendLog(DemoLogEntry entry)
        {
            if (MessageLog.Count == DemoLogEntry.HistoryLimit)
                MessageLog.RemoveAt(MessageLog.Count - 1);
            MessageLog.Insert(0, entry);
        }

        // Connect and subscribe, then publish and read after delivery.
        // 연결하고 구독한 뒤 발행하세요. 수신 후 로컬 최신값을 읽을 수 있습니다.
        [RelayCommand(CanExecute = nameof(CanConnect))]
        private async Task ConnectAsync()
        {
            connectionRequested = true;
            UpdateButtons();
            try
            {
                await client.ConnectAsync();
                // Include our own publishes so Read can show the value echoed by the broker.
                // 직접 발행한 값도 브로커에서 돌려받아 읽을 수 있도록 구독합니다.
                await client.SubscribeAsync(DemoLogEntry.ValueTopic);
            }
            catch (OperationCanceledException) when (!connectionRequested) { }
            catch (Exception ex)
            {
                connectionRequested = client.IsConnected;
                ShowError(ex);
            }
            finally { UpdateButtons(); }
        }

        [RelayCommand(CanExecute = nameof(CanDisconnect))]
        private async Task DisconnectAsync()
        {
            connectionRequested = false;
            try { await client.DisconnectAsync(); }
            catch (Exception ex) { ShowError(ex); }
            UpdateButtons();
        }

        [RelayCommand(CanExecute = nameof(CanPublish))]
        private async Task PublishAsync()
        {
            try
            {
                await client.PublishAsync(DemoLogEntry.ValueTopic, new { from = "WpfApp", value = 42, at = DateTimeOffset.UtcNow }, MqttQualityOfServiceLevel.AtLeastOnce);
                client.Logger.LogInformation("Published {Topic}", DemoLogEntry.ValueTopic);
                AppendLog(DemoLogEntry.Status("Published value", "Sent", DemoLogEntry.ValueTopic));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        [RelayCommand]
        private void ReadValue() => AppendLog(DemoLogEntry.ReadValue(client));

        [RelayCommand(CanExecute = nameof(CanPublish))]
        private async Task RequestWinFormsAsync()
        {
            try
            {
                AppendLog(DemoLogEntry.Status("Waiting for reply", "Request", "winformApp/request"));
                var reply = await client.RequestAsync("winformApp/request", new { from = "WpfApp" }, TimeSpan.FromSeconds(5));
                inbox.Record(reply, "Reply");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private void ShowError(Exception ex)
        {
            client.Logger.LogWarning(ex, "Demo MQTT operation failed");
            AppendLog(DemoLogEntry.Status(ex.GetBaseException().Message, "Error"));
        }

        /// <inheritdoc />
        public void Dispose()
        {
            refreshTimer.Stop();
            refreshTimer.Tick -= RefreshMessages;
            client.PropertyChanged -= ConnectionStateChanged;
            client.OnMessageReceivedAsync -= CaptureAsync;
            client.RequestReceivedAsync -= CaptureRequestAsync;
        }
    }
}
