using System;
using System.Linq;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using Newtonsoft.Json;
using SpiralLab.RealLink2;

namespace Equipment
{
    public partial class OperatorWindow : Window
    {
        private readonly IMqtt client;
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly string[] names = new[] { Station.Owner }.Concat(Station.Devices).ToArray();
        private bool requested;
        private TopicValue previous;
        private Snapshot state;
        private string pending;
        private DateTimeOffset sent;
        private DateTimeOffset connectedSince;
        private bool showHostResult;
        private string message = "Start the modules and connect to RealLink2.";

        // The designer uses the empty constructor. Main owns the client.
        // 디자이너는 기본 생성자를 사용합니다. 통신 객체는 Main에서 관리합니다.
        public OperatorWindow()
        {
            InitializeComponent();
            Heading.Text = Station.Title;
            Title = "RealLink2   /   " + Station.Title + "   ·   Simulator";
            Subtitle.Text = Station.Subtitle.ToUpperInvariant() + "     /     01";
            foreach (string name in names)
                Modules.Children.Add(new TextBlock { Text = name, FontSize = 13, Padding = new Thickness(7, 3, 7, 3),
                    Margin = new Thickness(0, 0, 6, 5), Background = Brushes.AliceBlue });
            RenderState(null);
        }

        internal OperatorWindow(IMqtt client) : this()
        {
            this.client = client;
            timer.Interval = TimeSpan.FromMilliseconds(90);
            timer.Tick += Tick;
            timer.Start();
            Closed += (s, e) => timer.Stop();
        }

        private async void ConnectClick(object sender, RoutedEventArgs e)
        {
            Connect.IsEnabled = false;
            requested = !requested;
            try
            {
                if (requested)
                {
                    connectedSince = DateTimeOffset.UtcNow;
                    await client.ConnectAsync();
                    message = null;
                }
                else
                {
                    await client.DisconnectAsync();
                    message = "Disconnected. The controller runs independently.";
                }
            }
            catch (Exception ex)
            {
                requested = false;
                message = ex.Message;
                client.Logger.LogWarning(ex, "Connection change failed");
            }
            finally { Connect.IsEnabled = true; }
        }

        // Each click has one ID. A timeout is not permission to repeat the command.
        // 요청마다 고유 ID를 사용합니다. 응답이 늦어도 명령을 자동 반복하지 않습니다.
        private async void SendClick(object sender, RoutedEventArgs e)
        {
            if (state == null) return;
            var action = (string)((Button)sender).Tag;
            showHostResult = false;
            pending = Guid.NewGuid().ToString("N");
            sent = DateTimeOffset.UtcNow;
            var command = new Command { Id = pending, Name = action,
                Value = action == "Warning" && state.Warning == null ? 1 : 0 };
            RenderState(state);
            try
            {
                message = action + " requested";
                // Publish sends the request. Only a matching control/ack confirms acceptance.
                // 발행 후 같은 ID의 control/ack를 받아야 제어기가 요청을 수락했는지 알 수 있습니다.
                if (!await client.PublishAsync(Station.Root + "control/cmd", command, MqttQualityOfServiceLevel.AtLeastOnce))
                    message = "Delivery uncertain. Check equipment state.";
            }
            catch (Exception ex)
            {
                message = ex.Message;
                pending = null;
                client.Logger.LogWarning(ex, "Failed to send {Action}", action);
            }
        }

        private sealed class Ack
        {
            public string Id { get; set; }
            public string Name { get; set; }
            public bool Accepted { get; set; }
        }

        private void Tick(object sender, EventArgs e)
        {
            bool online = requested && client.IsConnected;
            Dot.Fill = online ? Brushes.MediumSpringGreen : Brushes.LightSlateGray;
            Connection.Text = "RealLink2 " + (online ? "connected" : requested ? "reconnecting" : "disconnected");
            Connect.Content = requested ? "Disconnect" : "Connect";
            var now = DateTimeOffset.UtcNow;
            TopicValue value;
            if (!online) { connectedSince = now; pending = null; }
            try
            {
                if (pending != null)
                {
                    if (client.TryRead(Station.Root + "control/ack", out value) && !value.IsRetained)
                    {
                        var ack = value.ReadJson<Ack>();
                        if (ack != null && ack.Id == pending)
                        {
                            showHostResult = ack.Name == "HostStart" && ack.Accepted;
                            message = showHostResult ? "Host request sent. Check S2F42." :
                                ack.Name + (ack.Accepted ? " accepted" : " declined");
                            pending = null;
                            previous = null;
                        }
                    }
                    if (pending != null && (now - sent).TotalSeconds > 3)
                    {
                        pending = null;
                        message = "No reply. Check equipment state.";
                        previous = null;
                    }
                }
                // A cached value may predate this connection. Disable controls if feedback is stale.
                // 이전 연결의 캐시와 오래된 상태로는 운전하지 않습니다.
                if (!online || !client.TryRead(Station.Root + "state", out value) || value.IsRetained ||
                    value.ReceivedAt < connectedSince || (now - value.ReceivedAt).TotalSeconds > 2)
                {
                    previous = null;
                    RenderState(null);
                    return;
                }
                if (previous != value)
                {
                    previous = value;
                    LastUpdate.Text = "Received   " + value.ReceivedAt.ToLocalTime().ToString("HH:mm:ss.fff");
                    RenderState(value.ReadJson<Snapshot>());
                }
            }
            catch (JsonException) { message = "Invalid station data"; RenderState(null); }
        }

        private void RenderState(Snapshot snapshot)
        {
            state = snapshot;
            bool live = state != null;
            // Do not show a plausible process image when the controller is offline.
            // 제어기 통신이 끊긴 동안 공정도를 실제 측정값으로 오인하지 않도록 흐리게 표시합니다.
            View.Opacity = live ? 1 : 0.42;
            var s = state ?? new Snapshot();
            bool enabled = live && pending == null;
            Home.IsEnabled = enabled && s.CanHome;
            Start.IsEnabled = enabled && s.CanStart;
            // Display the equipment's confirmed control state, never the last button clicked.
            // 버튼을 누른 결과를 예측하지 않고 제어기가 확인한 GEM 상태를 표시합니다.
            bool remote = s.GemControl == "Online Remote";
            bool local = s.GemControl == "Online Local";
            // All three fields come from the same state message. Clear stale values together.
            // 한 상태 메시지에서 세 값을 읽고 수신이 끊기면 모두 지웁니다.
            Communication.Text = live ? s.GemCommunication : "—";
            GemStatus.Text = live ? s.GemControl : "—";
            Processing.Text = live ? s.EquipmentProcessingState : "—";
            Communication.Foreground = !live ? Brushes.LightGray :
                s.GemCommunication == "Communicating" ? Brushes.Aquamarine : Brushes.Khaki;
            GemStatus.Foreground = remote ? Brushes.Aquamarine : local ? Brushes.LightSkyBlue : Brushes.LightGray;
            Processing.Foreground = s.Fault != null ? Brushes.LightSalmon :
                s.Phase == "Running" ? Brushes.Aquamarine : s.Phase == "Paused" ? Brushes.Khaki : Brushes.White;
            Local.IsEnabled = enabled && remote && s.Phase == "Ready";
            Remote.IsEnabled = enabled && local && s.Phase == "Ready";
            Start.Tag = remote ? "HostStart" : "Start";
            Start.Content = s.WaitingForStart ? "Waiting…" : remote ?
                (s.Phase == "Paused" ? "Host resume" : "Host start") : (s.Phase == "Paused" ? "Resume" : "Start");
            Stop.IsEnabled = live && (s.WaitingForStart || s.Phase == "Running" || s.Phase == "Homing");
            Reset.IsEnabled = enabled && s.CanReset;
            Fault.IsEnabled = enabled && s.Fault == null;
            Warning.IsEnabled = enabled;
            Warning.Content = s.Warning == null ? "Warning" : "Clear warning";
            Phase.Text = live ? s.Phase : "Offline";
            Step.Text = !live ? "Standby" : s.Phase == "Complete" ? "Batch complete" : s.Step;
            Signals.Text = !live ? "No live data" : s.AxisMm.ToString("F1") + " mm  ·  " +
                (s.Initialized ? "Referenced" : s.Phase == "Homing" ? "Seeking home" : "Home required");
            Detail.Text = live ? s.Detail : "Waiting for " + Station.Owner + " feedback";
            Red.Background = live && s.Lamp == "Red" ? Brushes.OrangeRed : Brushes.DarkSlateGray;
            Amber.Background = live && s.Lamp == "Amber" ? Brushes.Gold : Brushes.DarkSlateGray;
            Green.Background = live && s.Lamp == "Green" ? Brushes.SpringGreen : Brushes.DarkSlateGray;
            Progress.Maximum = s.Total;
            Progress.Value = s.Done;
            Count.Text = s.Done + " / " + s.Total;
            Good.Text = (s.Done - s.Rejected).ToString();
            Reject.Text = s.Rejected.ToString();
            for (int i = 0; i < names.Length; i++)
            {
                var badge = (TextBlock)Modules.Children[i];
                bool ready = live && Array.IndexOf(s.Missing, names[i]) < 0;
                badge.Foreground = !live ? Brushes.SlateGray : ready ? Brushes.Teal : Brushes.Firebrick;
                badge.Text = (ready ? "●  " : "○  ") + names[i];
            }
            if (!live) LastUpdate.Text = "";
            if (showHostResult && live && !s.WaitingForStart && s.Labels[0] != null)
                message = s.Labels[0];
            Notice.Text = s.Fault ?? s.Warning ?? (!live && requested && client != null && client.IsConnected ? "Waiting for a fresh controller update" : live && s.Missing.Length > 0
                ? "Waiting for " + string.Join(", ", s.Missing) : message ?? (s.CanHome ? "Press Home to reference the axis." : s.Step));
            Notice.Foreground = s.Fault != null ? Brushes.Firebrick : s.Warning != null ? Brushes.DarkGoldenrod : Brushes.DarkSlateGray;
            View.Update(s);
        }
    }
}
