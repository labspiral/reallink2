using System;
using System.Globalization;
using System.Windows;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;

namespace WpfApp
{
    /// <summary>
    /// Publish a simulated move and read the three feedback topics.<br/>
    /// 모의 이동 명령을 발행하고 세 토픽에서 처리 상태와 결과를 읽습니다.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IMqtt client;
        private readonly DispatcherTimer refreshTimer;
        private bool connectionRequested;
        private bool subscribed;
        private bool busy;
        private bool waitingForResult;
        private bool closed;

        /// <summary>
        /// Load just the controls in the designer.<br/>
        /// 디자이너에서는 컨트롤만 만듭니다.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
        }

        /// <summary>
        /// Main supplies the client and disposes it after the window closes.<br/>
        /// Main이 클라이언트를 전달하고 창이 닫히면 해제합니다.
        /// </summary>
        public MainWindow(IMqtt client) : this()
        {
            this.client = client;
            // Reply only on our own topic. / 이 앱의 조회 토픽에만 회신합니다.
            client.RequestReceivedAsync += async e =>
            {
                if (e.ApplicationMessage.Topic == "WpfApp/request")
                    await client.ReplyAsync(e.ApplicationMessage, new { from = "WpfApp", online = true });
            };
            refreshTimer = new DispatcherTimer();
            refreshTimer.Interval = TimeSpan.FromMilliseconds(100);
            refreshTimer.Tick += RefreshTick;
            refreshTimer.Start();
            UpdateButtons();
        }

        private async void ConnectClicked(object sender, RoutedEventArgs e)
        {
            connectionRequested = true;
            UpdateButtons();
            try { await client.ConnectAsync(); }
            catch (OperationCanceledException) when (!connectionRequested) { }
            catch (Exception ex)
            {
                connectionRequested = false;
                ShowError(ex);
            }
        }

        private async void SubscribeClicked(object sender, RoutedEventArgs e)
        {
            // Subscribe before sending a command so even the first update can arrive.
            // 첫 상태부터 받을 수 있도록 명령 발행 전에 구독합니다.
            busy = true;
            UpdateButtons();
            try
            {
                await client.SubscribeAsync(new[] { "motion/x/state", "motion/x/position", "motion/x/result", "WpfApp/request" });
                if (closed) return;
                subscribed = true;
                lblHint.Text = "Subscribed. Publish a move or read the latest values.";
            }
            catch (Exception ex) { ShowError(ex); }
            finally { busy = false; }
        }

        // A status query has a single reply. It does not wait for motion to finish.
        // 상태 조회는 이동 완료와 별개로 한 번만 회신을 받습니다.
        private async void RequestClicked(object sender, RoutedEventArgs e)
        {
            busy = true;
            UpdateButtons();
            try
            {
                var reply = await client.RequestAsync("serviceApp/request",
                    new { operation = "GetStatus" }, TimeSpan.FromSeconds(3));
                if (closed) return;
                lblHint.Text = PayloadHelper.FromString(reply);
            }
            catch (Exception ex) { ShowError(ex); }
            finally { busy = false; }
        }

        private async void PublishClicked(object sender, RoutedEventArgs e)
        {
            decimal position;
            if (!decimal.TryParse(txtTarget.Text, NumberStyles.AllowDecimalPoint, CultureInfo.InvariantCulture, out position)
                || position < 0 || position > 1000)
            {
                lblHint.Text = "Enter a target from 0 to 1000. Use a decimal point, e.g. 12.5.";
                return;
            }

            // Publish completion confirms delivery to the broker. Check the result ID separately.
            // 발행 완료는 브로커의 수신을 뜻합니다. 이동 결과는 별도로 ID를 비교합니다.
            string id = Guid.NewGuid().ToString("N");
            var move = new { id, command = "Move", position };
            // Clear only this client's cached result. A later result still needs an ID check.
            // 이 앱에 저장된 이전 결과만 지웁니다. 이후에 도착하는 결과는 ID를 확인합니다.
            client.Topics.Forget("motion/x/result");
            waitingForResult = true;
            txtCommandId.Text = id;
            lblMatch.Text = "Waiting for result";
            txtResult.Clear();
            busy = true;
            UpdateButtons();
            try
            {
                await client.PublishAsync("motion/x/cmd", move, MqttQualityOfServiceLevel.AtLeastOnce);
                if (closed) return;
                client.Logger.LogInformation("Published Move {Id} to {Position}", id, position);
                lblHint.Text = "Published. Compare the result ID with the command ID.";
            }
            catch (Exception ex)
            {
                if (closed) return;
                if (waitingForResult) lblMatch.Text = "Outcome unknown";
                ShowError(ex);
            }
            finally { busy = false; }
        }

        private void ReadClicked(object sender, RoutedEventArgs e)
        {
            ReadValues();
        }

        private void ReadValues()
        {
            // TryRead only sees the latest local value. Some updates may still be in transit.
            // TryRead는 수신된 최신값만 읽습니다. 아직 이전 값이 보일 수도 있습니다.
            TopicValue value;
            if (client.TryRead("motion/x/state", out value))
                txtState.Text = value.Text.Trim('"');
            if (client.TryRead("motion/x/position", out value))
                txtPosition.Text = value.Text;
            if (client.TryRead("motion/x/result", out value) && txtResult.Text != value.Text)
            {
                txtResult.Text = value.Text;
                try
                {
                    string id = JObject.Parse(value.Text)["id"]?.ToString();
                    bool matched = !string.IsNullOrEmpty(id) && id == txtCommandId.Text;
                    if (matched) waitingForResult = false;
                    lblMatch.Text = matched ? "Matched" : "Different ID";
                }
                catch (JsonException) { lblMatch.Text = "Invalid result"; }
            }
        }

        private async void DisconnectClicked(object sender, RoutedEventArgs e)
        {
            connectionRequested = false;
            subscribed = false;
            busy = true;
            UpdateButtons();
            try { await client.DisconnectAsync(); }
            catch (Exception ex) { ShowError(ex); }
            finally { busy = false; }
        }

        private void RefreshTick(object sender, EventArgs e)
        {
            UpdateButtons();
            if (client.IsConnected && subscribed && chkAutoRead.IsChecked == true)
                ReadValues();
        }

        private void UpdateButtons()
        {
            bool connected = client.IsConnected;
            if (waitingForResult && (!connected || !connectionRequested))
                lblMatch.Text = "Outcome unknown";
            lblStatus.Text = connected ? "Connected" : connectionRequested ? "Connecting…" : "Disconnected";
            btnConnect.IsEnabled = !busy && !connectionRequested && !connected;
            btnDisconnect.IsEnabled = !busy && (connectionRequested || connected);
            btnSubscribe.IsEnabled = !busy && connected && !subscribed;
            btnPublish.IsEnabled = !busy && connected && subscribed;
            btnRequest.IsEnabled = !busy && connected;
            btnRead.IsEnabled = connected && subscribed;
        }

        /// <inheritdoc/>
        protected override void OnClosed(EventArgs e)
        {
            closed = true;
            if (refreshTimer != null)
                refreshTimer.Stop();
            base.OnClosed(e);
        }

        private void ShowError(Exception ex)
        {
            if (closed) return;
            client.Logger.LogWarning(ex, "Demo MQTT operation failed");
            lblHint.Text = ex.GetBaseException().Message;
        }
    }
}
