using System;
using System.Collections.Generic;
using System.Threading.Tasks;
using System.Windows.Forms;
using Microsoft.Extensions.Logging;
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
    /// Connect, publish and read the latest value, or request a reply from the other window.<br/>
    /// 연결 후 값을 쓰고 읽거나 상대 화면에 응답을 요청합니다.
    /// </summary>
    public partial class Form1 : Form
    {
        private const string ValueTopic = "a/test";
        private const string RequestTopic = "wpfApp/request";
        private readonly IMqtt client;
        private readonly Queue<DemoLogEntry> pending = new Queue<DemoLogEntry>();
        private readonly List<DemoLogEntry> batch = new List<DemoLogEntry>(32);
        private int skipped;
        private bool connectionRequested;
        private bool connected;
        private bool waitingForReply;
        private bool closed;

        /// <summary>
        /// The designer creates the controls without starting MQTT or a timer.<br/>
        /// 디자이너는 MQTT와 타이머를 시작하지 않고 컨트롤만 만듭니다.
        /// </summary>
        public Form1()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Main supplies the runtime client and disposes it when the window closes.<br/>
        /// Main이 실행할 때 클라이언트를 전달하고 창이 닫히면 해제합니다.
        /// </summary>
        public Form1(IMqtt client) : this()
        {
            this.client = client;
            client.OnMessageReceivedAsync += ReceivedAsync;
            client.RequestReceivedAsync += RequestReceivedAsync;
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
                // Subscribe to our own writes as well as messages from the other window.
                // 상대 화면과 이 화면에서 발행한 값을 모두 구독합니다.
                await client.SubscribeAsync(ValueTopic);
            }
            catch (OperationCanceledException) when (!connectionRequested) { }
            catch (Exception ex)
            {
                connectionRequested = client.IsConnected;
                ShowError(ex);
            }
            UpdateButtons();
        }

        private async void DisconnectClicked(object sender, EventArgs e)
        {
            connectionRequested = false;
            try { await client.DisconnectAsync(); }
            catch (Exception ex) { ShowError(ex); }
            UpdateButtons();
        }

        private async void PublishClicked(object sender, EventArgs e)
        {
            try
            {
                var data = new { from = "WinFormsApp", value = 42, at = DateTimeOffset.UtcNow };
                await client.PublishAsync(ValueTopic, data, MqttQualityOfServiceLevel.AtLeastOnce);
                client.Logger.LogInformation("Published {Topic}", ValueTopic);
                QueueMessage(DemoLogEntry.Status("Published value", "Sent", ValueTopic));
            }
            catch (Exception ex) { ShowError(ex); }
        }

        private void ReadClicked(object sender, EventArgs e)
        {
            // Read the most recent delivery. A publish can still be in transit.
            // 마지막 수신값을 읽습니다. 방금 발행한 값은 아직 도착하지 않았을 수 있습니다.
            TopicValue value;
            string text = client.TryRead(ValueTopic, out value) ? value.Text : "No value received yet.";
            QueueMessage(DemoLogEntry.Status(text, "Read", ValueTopic));
        }

        private async void RequestClicked(object sender, EventArgs e)
        {
            waitingForReply = true;
            UpdateButtons();
            try
            {
                QueueMessage(DemoLogEntry.Status("Waiting for reply", "Request", RequestTopic));
                var reply = await client.RequestAsync(RequestTopic, new { from = "WinFormsApp" }, TimeSpan.FromSeconds(5));
                QueueMessage(DemoLogEntry.Preview(reply, "Reply"));
            }
            catch (Exception ex) { ShowError(ex); }
            finally
            {
                waitingForReply = false;
                UpdateButtons();
            }
        }

        // MQTT callbacks run off the UI thread. Copy a short preview, then return promptly.
        // MQTT 콜백에서는 컨트롤에 접근하지 않고 짧은 미리보기만 복사합니다.
        private Task ReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Received"));
            return Task.CompletedTask;
        }

        private Task RequestReceivedAsync(MqttApplicationMessageReceivedEventArgs e)
        {
            QueueMessage(DemoLogEntry.Preview(e.ApplicationMessage, "Request"));
            return client.ReplyAsync(e.ApplicationMessage, new { from = "WinFormsApp", received = true });
        }

        private void ShowError(Exception ex)
        {
            client.Logger.LogWarning(ex, "Demo MQTT operation failed");
            QueueMessage(DemoLogEntry.Status(ex.GetBaseException().Message, "Error"));
        }

        private void QueueMessage(DemoLogEntry message)
        {
            lock (pending)
            {
                if (pending.Count == 256)
                {
                    pending.Dequeue();
                    skipped++;
                }
                pending.Enqueue(message);
            }
        }

        // Only this window's timer updates the log. Never hold the lock while drawing.
        // 이 창의 타이머만 로그를 갱신합니다. 잠금을 풀고 화면을 그립니다.
        private void RefreshMessages(object sender, EventArgs e)
        {
            if (connected != client.IsConnected)
                UpdateButtons();

            lock (pending)
            {
                if (pending.Count == 0)
                    return;
                if (skipped > 0)
                    batch.Add(DemoLogEntry.Status($"{skipped:N0} older messages skipped in this display."));
                skipped = 0;
                while (batch.Count < 32 && pending.Count > 0)
                    batch.Add(pending.Dequeue());
            }
            listBox1.BeginUpdate();
            try
            {
                foreach (var message in batch)
                {
                    if (listBox1.Items.Count == DemoLogEntry.HistoryLimit)
                        listBox1.Items.RemoveAt(listBox1.Items.Count - 1);
                    listBox1.Items.Insert(0, message);
                }
            }
            finally
            {
                batch.Clear();
                listBox1.EndUpdate();
            }
        }

        private void UpdateButtons()
        {
            if (closed) return;
            if (connected != client.IsConnected)
            {
                connected = client.IsConnected;
                string state = connected ? "Connected" : connectionRequested ? "Reconnecting…" : "Disconnected";
                QueueMessage(DemoLogEntry.Status(state));
            }
            btnConnect.Enabled = !connectionRequested && !connected;
            btnDisconnect.Enabled = connectionRequested || connected;
            btnPublish.Enabled = connected;
            btnPublishResponse.Enabled = connected && !waitingForReply;
        }

        private void ShowSelectedMessage(object sender, EventArgs e)
        {
            var selected = listBox1.SelectedItem as DemoLogEntry;
            payloadText.Text = selected == null ? DemoLogEntry.SelectMessage : selected.Details;
        }

        /// <inheritdoc />
        protected override void OnFormClosed(FormClosedEventArgs e)
        {
            if (client != null)
            {
                closed = true;
                refreshTimer.Stop();
                client.OnMessageReceivedAsync -= ReceivedAsync;
                client.RequestReceivedAsync -= RequestReceivedAsync;
            }
            base.OnFormClosed(e);
        }
    }
}
