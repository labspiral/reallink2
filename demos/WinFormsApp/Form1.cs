using Microsoft.Extensions.Logging;
using System;
using System.Collections.Generic;
using System.ComponentModel;
using System.Threading.Tasks;
using System.Windows.Forms;
using MQTTnet;
#if NETFRAMEWORK
using MQTTnet.Client;
#endif
using MQTTnet.Protocol;
using SpiralLab.RealLink2;
using SpiralLab.RealLink2.Demos;

namespace WinFormsApp
{
    /// <summary>
    /// Shows the subscribe, publish and read flow alongside request and reply.<br/>
    /// 구독·발행·읽기와 요청·회신 흐름을 보여 줍니다.
    /// </summary>
    public partial class Form1 : Form
    {
        private readonly IMqtt client;
        private bool connectionRequested;
        private readonly DemoInbox inbox = new DemoInbox();
        private readonly List<DemoLogEntry> batch = new List<DemoLogEntry>(32);
        private readonly Timer refreshTimer = new Timer { Interval = 100 };

        /// <summary>
        /// Connects the form controls to the MQTT client.<br/>
        /// 화면 컨트롤을 MQTT 클라이언트에 연결합니다.
        /// </summary>
        /// <param name="client">The demo's MQTT connection.<br/>데모에서 사용할 MQTT 클라이언트입니다.</param>
        public Form1(IMqtt client)
        {
            InitializeComponent();
            this.client = client;
            client.PropertyChanged += ConnectionStateChanged;
            client.OnMessageReceivedAsync += ReceivedAsync;
            client.RequestReceivedAsync += RequestReceivedAsync;

            // Connect and subscribe, then publish and read after delivery.
            // 연결하고 구독한 뒤 발행하세요. 수신 후 로컬 최신값을 읽을 수 있습니다.
            btnConnect.Click += ConnectClicked;
            btnDisconnect.Click += DisconnectClicked;
            btnPublish.Click += PublishClicked;
            btnReadValue.Click += ReadClicked;
            btnPublishResponse.Click += RequestClicked;
            listBox1.SelectedIndexChanged += ShowSelectedMessage;
            refreshTimer.Tick += RefreshMessages;
            refreshTimer.Start();
            UpdateButtons();
        }

        private async void ConnectClicked(object sender, EventArgs e)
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

        private async void PublishClicked(object sender, EventArgs e)
        {
            try
            {
                await client.PublishAsync(DemoLogEntry.ValueTopic, new { from = "WinFormsApp", value = 42, at = DateTimeOffset.UtcNow }, MqttQualityOfServiceLevel.AtLeastOnce);
                client.Logger.LogInformation("Published {Topic}", DemoLogEntry.ValueTopic);
                Append(DemoLogEntry.Status("Published value", "Sent", DemoLogEntry.ValueTopic));
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private async void RequestClicked(object sender, EventArgs e)
        {
            try
            {
                Append(DemoLogEntry.Status("Waiting for reply", "Request", "wpfApp/request"));
                var reply = await client.RequestAsync("wpfApp/request", new { from = "WinFormsApp" }, TimeSpan.FromSeconds(5));
                inbox.Record(reply, "Reply");
            }
            catch (Exception ex)
            {
                ShowError(ex);
            }
        }

        private async void DisconnectClicked(object sender, EventArgs e)
        {
            connectionRequested = false;
            try { await client.DisconnectAsync(); }
            catch (Exception ex) { ShowError(ex); }
            UpdateButtons();
        }

        private void ReadClicked(object sender, EventArgs e)
        {
            Append(DemoLogEntry.ReadValue(client));
        }

        private void ShowSelectedMessage(object sender, EventArgs e)
        {
            var selected = listBox1.SelectedItem as DemoLogEntry;
            payloadText.Text = selected == null ? DemoLogEntry.SelectMessage : selected.Details;
        }

        /// <inheritdoc />
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            refreshTimer.Dispose();
            client.PropertyChanged -= ConnectionStateChanged;
            client.OnMessageReceivedAsync -= ReceivedAsync;
            client.RequestReceivedAsync -= RequestReceivedAsync;
            base.OnFormClosed(e);
        }

        private void ConnectionStateChanged(object sender, PropertyChangedEventArgs e)
        {
            if (e.PropertyName == nameof(IMqtt.IsConnected))
                Post(() =>
                {
                    UpdateButtons();
                    Append(DemoLogEntry.Status(client.IsConnected ? "Connected" : connectionRequested ? "Reconnecting…" : "Disconnected"));
                });
        }

        private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            inbox.Record(e.ApplicationMessage);
            return Task.CompletedTask;
        }

        private Task RequestReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            // Reply to the original request so the caller can match it to the response.
            // 원본 요청으로 회신하면 요청자가 응답을 구분할 수 있습니다.
            inbox.Record(e.ApplicationMessage, "Request");
            return client.ReplyAsync(e.ApplicationMessage, new { from = "WinFormsApp", received = true });
        }

        private void ShowError(Exception ex)
        {
            client.Logger.LogWarning(ex, "Demo MQTT operation failed");
            if (!IsDisposed)
                Append(DemoLogEntry.Status(ex.GetBaseException().Message, "Error"));
        }

        private void Post(Action action)
        {
            if (!IsHandleCreated || IsDisposed)
                return;
            try { BeginInvoke(action); }
            catch (InvalidOperationException) when (IsDisposed || !IsHandleCreated) { }
        }

        private void UpdateButtons()
        {
            btnConnect.Enabled = !connectionRequested && !client.IsConnected;
            btnDisconnect.Enabled = connectionRequested || client.IsConnected;
            btnPublish.Enabled = client.IsConnected;
            btnPublishResponse.Enabled = client.IsConnected;
        }

        private void RefreshMessages(object sender, EventArgs e)
        {
            long skipped = inbox.Drain(batch, 32);
            if (batch.Count == 0 && skipped == 0)
                return;
            listBox1.BeginUpdate();
            try
            {
                if (skipped > 0)
                    Append(DemoLogEntry.Status($"{skipped:N0} older messages skipped in this display."));
                foreach (var message in batch)
                    Append(message);
            }
            finally
            {
                listBox1.EndUpdate();
            }
        }

        private void Append(DemoLogEntry value)
        {
            if (listBox1.Items.Count == DemoLogEntry.HistoryLimit)
                listBox1.Items.RemoveAt(listBox1.Items.Count - 1);
            listBox1.Items.Insert(0, value);
        }
    }
}
