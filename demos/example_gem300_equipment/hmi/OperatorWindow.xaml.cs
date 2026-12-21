using System;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using SpiralLab.RealLink2;

namespace Equipment
{
    public partial class OperatorWindow : Window
    {
        private readonly IMqtt client;
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private readonly TextBlock[] slots = new TextBlock[5];
        private TopicValue lastState;

        public OperatorWindow() : this(null) { }

        internal OperatorWindow(IMqtt client)
        {
            InitializeComponent();
            this.client = client;
            for (int i = 0; i < slots.Length; i++)
            {
                slots[i] = new TextBlock { Padding = new Thickness(12, 1, 0, 1), Margin = new Thickness(0, 1, 0, 1),
                    Text = "Slot 0" + (i + 1), FontWeight = FontWeights.SemiBold };
                Slots.Children.Add(slots[i]);
            }
            if (client == null) return;
            timer.Interval = TimeSpan.FromMilliseconds(200);
            timer.Tick += (s, e) => RefreshView();
            Actions.IsEnabled = false;
            Loaded += (s, e) => timer.Start();
            Closed += (s, e) => timer.Stop();
        }

        // The HMI may be closed or disconnected while equipment continues to run.
        // 장비의 운전과 별개로 화면을 닫거나 연결을 해제할 수 있습니다.
        private async void ToggleConnection(object sender, RoutedEventArgs e)
        {
            ConnectButton.IsEnabled = false;
            try
            {
                if (client.IsConnected) await client.DisconnectAsync();
                else await client.ConnectAsync();
                client.Logger.LogInformation("Operator link {Connected}", client.IsConnected);
            }
            catch (Exception ex) { client.Logger.LogWarning(ex, "Check RealLink2 broker"); }
            finally { ConnectButton.IsEnabled = true; }
        }

        // Send an operator intent or a host request. Never publish simulated acknowledgements here.
        // 운전자 요청과 호스트 요청만 보냅니다. 화면에서 장비의 완료 응답을 만들지 않습니다.
        private async void Action(object sender, RoutedEventArgs e)
        {
            Button button = e.Source as Button;
            if (button == null || client == null) return;
            string topic = button.Parent == Host ? "gem300/host" : "gem300/operator";
            try
            {
                await client.PublishAsync(topic, button.Content.ToString(), QualityOfServiceLevels.AtLeastOnce);
            }
            catch (Exception ex) { client.Logger.LogWarning(ex, "Request unavailable"); }
        }

        private string Read(string topic)
        {
            TopicValue value;
            return client.TryRead("gem300/" + topic, out value) ? value.Text : "—";
        }

        // Poll the SDK cache. Expired data must never look like a running machine.
        // SDK 캐시에서 읽습니다. 오래된 상태가 정상 운전처럼 보이지 않게 합니다.
        private void RefreshView()
        {
            bool connected = client.IsConnected;
            ConnectButton.Content = connected ? "Disconnect" : "Connect";
            Link.Text = connected ? "RealLink2 · Connected" : "RealLink2 · Disconnected";
            Badge.Background = connected ? Brushes.PaleTurquoise : Brushes.MistyRose;
            TopicValue sample;
            if (!connected || !client.TryRead("gem300/state", out sample) || sample.IsRetained ||
                DateTimeOffset.UtcNow - sample.ReceivedAt > TimeSpan.FromSeconds(3))
            {
                Actions.IsEnabled = false;
                Communication.Text = "Unavailable";
                ControlMode.Text = Processing.Text = Position.Text = "—";
                Hint.Text = "Waiting for gateway telemetry. Check RealLink2 and the gateway.";
                Red.Fill = Brushes.OrangeRed;
                Green.Fill = Yellow.Fill = Brushes.SlateGray;
                JobId.Text = Carrier.Text = Progress.Text = Reason.Text = Reply.Text = "—";
                Returned.Value = 0;
                for (int i = 0; i < slots.Length; i++)
                {
                    slots[i].Text = "Slot 0" + (i + 1);
                    slots[i].Background = Brushes.WhiteSmoke;
                }
                lastState = null;
                return;
            }
            double mm;
            Position.Text = client.TryRead("gem300/motion/position", TimeSpan.FromMilliseconds(650), out mm)
                ? mm.ToString("0.0") + " mm" : "—";
            Processing.Text = Read("processing");
            Reply.Text = Read("reply") + "     /     " + Read("notice");
            if (sample == lastState) return;
            lastState = sample;
            try
            {
                var status = sample.ReadJson<GatewayState>();
                Job job = status.jobs.Length == 0 ? null : status.jobs[0];
                Actions.IsEnabled = true;
                Host.IsEnabled = status.remote;
                Communication.Text = status.online ? "Communicating" : "Offline";
                ControlMode.Text = status.remote ? "Online Remote" : status.online ? "Online Local" : "—";
                bool error = status.alarm || status.recovery;
                Red.Fill = error ? Brushes.OrangeRed : Brushes.SlateGray;
                Green.Fill = !error && job != null && job.state == "Processing" ? Brushes.SpringGreen : Brushes.SlateGray;
                Yellow.Fill = !error && Green.Fill == Brushes.SlateGray ? Brushes.Gold : Brushes.SlateGray;
                Carrier.Text = status.carrier == "" ? "No carrier" : status.carrier + (status.verified ? "    ·    Verified" : "    ·    Loaded");
                JobId.Text = job == null ? "No job" : job.control + "    /    " + job.id + "    /    " + job.recipe;
                Returned.Value = job == null ? 0 : job.returned.Length;
                Progress.Text = job == null ? "Waiting" : job.state + "    ·    " + Returned.Value + " / 3 returned";
                Reason.Text = status.reason;
                for (int i = 0; i < slots.Length; i++)
                {
                    bool present = i < status.slotMap.Length && status.slotMap[i] == 1;
                    bool busy = job != null && job.chamber == i + 1;
                    bool done = job != null && Array.IndexOf(job.returned, i + 1) >= 0;
                    slots[i].Text = "Slot 0" + (i + 1) + "        " + (busy ? "In chamber" : done ? "Returned" : present ? "In FOUP" : "Empty");
                    slots[i].Background = busy ? Brushes.PaleGoldenrod : done ? Brushes.PaleTurquoise :
                        present ? Brushes.AliceBlue : Brushes.WhiteSmoke;
                }
                Hint.Text = status.recovery ? "Recovery   ·   Check the carrier, clear the alarm, select Remote and Abort. No automatic restart." :
                    "Simulation   ·   Home → Load → Remote → Prepare → Start → Completed → Release → Unload";
            }
            catch (Exception ex) { Actions.IsEnabled = false; Hint.Text = ex.Message; }
        }
    }
}
