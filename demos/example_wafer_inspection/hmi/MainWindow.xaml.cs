using System;
using System.Diagnostics;
using System.Text.Json;
using System.Threading.Tasks;
using System.Windows;
using System.Windows.Controls;
using System.Windows.Media;
using System.Windows.Threading;
using Microsoft.Extensions.Logging;
using MQTTnet.Protocol;
using SpiralLab.RealLink2;

namespace WaferInspection.Hmi
{
    /// <summary>
    /// Operator panel for one simulated inspection station.<br/>
    /// 가상 웨이퍼 검사기 한 대의 운전 화면입니다.
    /// </summary>
    public partial class MainWindow : Window
    {
        private readonly IMqtt client;
        private readonly Stopwatch age = new Stopwatch();
        private readonly DispatcherTimer timer = new DispatcherTimer();
        private Station station;
        private string lastCapture;
        private bool connecting;
        private bool closed;
        private string pendingId;
        private readonly Stopwatch sent = new Stopwatch();

        /// <summary>
        /// Open the layout in the WPF designer without connecting to MQTT.<br/>
        /// WPF 디자이너에서는 MQTT 연결 없이 레이아웃을 엽니다.
        /// </summary>
        public MainWindow()
        {
            InitializeComponent();
            Progress.Maximum = Die.Path.Count;
        }

        /// <summary>
        /// Main owns the MQTT client. Use Connect to subscribe to the station topics.<br/>
        /// Main에서 전달한 MQTT 클라이언트로 Connect를 누르면 장비 토픽을 구독합니다.
        /// </summary>
        public MainWindow(IMqtt client) : this()
        {
            this.client = client;
            client.OnMessageReceivedAsync += e =>
            {
                if (e.ApplicationMessage.Retain) return Task.CompletedTask;
                string topic = e.ApplicationMessage.Topic;
                string text = PayloadHelper.FromString(e.ApplicationMessage);
                // Keep all visual changes on the WPF thread.
                // 수신 콜백은 데이터를 넘기고 WPF 스레드에서 화면을 변경합니다.
                Dispatcher.InvokeAsync(() => Receive(topic, text));
                return Task.CompletedTask;
            };
            client.OnDisconnectedAsync += e =>
            {
                Dispatcher.InvokeAsync(() =>
                {
                    if (closed) return;
                    station = null;
                    pendingId = null;
                    AddEvent(connecting ? "Warning" : "Info", "RealLink2 disconnected.");
                    UpdateControls();
                });
                return Task.CompletedTask;
            };
            timer.Interval = TimeSpan.FromMilliseconds(250);
            timer.Tick += TimerTick;
            timer.Start();
            AddEvent("Info", "Start vision and motion, then press Connect.");
            UpdateControls();
        }

        private async void ConnectClicked(object sender, RoutedEventArgs e)
        {
            connecting = !connecting;
            UpdateControls();
            try
            {
                if (connecting)
                {
                    await client.ConnectAsync();
                    if (connecting) AddEvent("Info", "Subscribed to WI-01.");
                }
                else
                {
                    station = null;
                    await client.DisconnectAsync();
                }
            }
            catch (OperationCanceledException) when (!connecting || closed) { }
            catch (Exception ex)
            {
                connecting = false;
                ShowError(ex);
            }
            if (!closed) UpdateControls();
        }

        private void TimerTick(object sender, EventArgs e)
        {
            if (pendingId != null && sent.Elapsed.TotalSeconds >= 3)
            {
                pendingId = null;
                AddEvent("Warning", "No acknowledgement. Check state before retrying.");
            }
            if (station != null && age.Elapsed.TotalSeconds >= 3)
            {
                station = null;
                AddEvent("Warning", "Motion heartbeat lost. Last readings are stale.");
            }
            UpdateControls();
        }

        private async void ControlClicked(object sender, RoutedEventArgs e)
        {
            await SendAsync(StationTopics.Control, (string)((Button)sender).CommandParameter, null);
        }

        private async void InputClicked(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            await SendAsync(StationTopics.Simulate, (string)button.CommandParameter, !Equals(button.Tag, "on"));
        }

        private async void OutputClicked(object sender, RoutedEventArgs e)
        {
            var button = (Button)sender;
            await SendAsync(StationTopics.Output, (string)button.CommandParameter, !Equals(button.Tag, "on"));
        }

        private async void FaultClicked(object sender, RoutedEventArgs e)
        {
            await SendAsync(StationTopics.Simulate, "CameraFault", true);
        }

        private async Task SendAsync(string topic, string name, bool? value)
        {
            if (station == null || !client.IsConnected) return;
            var command = new Command { Id = Guid.NewGuid().ToString("N"), Name = name, Value = value };
            pendingId = command.Id;
            sent.Restart();
            UpdateControls();
            try
            {
                // A broker acknowledgement does not mean that the inspection has finished.
                // 브로커가 발행을 확인해도 검사가 끝난 것은 아닙니다.
                await client.PublishAsync(topic, command, MqttQualityOfServiceLevel.AtLeastOnce, isRetain: false);
                client.Logger.LogInformation("Sent {Command} ({Id})", name, command.Id);
            }
            catch (Exception ex)
            {
                if (pendingId == command.Id) pendingId = null;
                ShowError(ex);
            }
        }

        private void Receive(string topic, string text)
        {
            if (closed || !connecting || !client.IsConnected) return;
            try
            {
                if (topic == StationTopics.State)
                {
                    Station next = JsonSerializer.Deserialize<Station>(text);
                    if (!ValidMap(next)) return;
                    station = next;
                    age.Restart();
                    ShowState(next);
                }
                else if (topic == StationTopics.Alarm || topic == StationTopics.Ack)
                {
                    Notice note = JsonSerializer.Deserialize<Notice>(text);
                    if (note == null) return;
                    if (topic == StationTopics.Ack && note.Id == pendingId) pendingId = null;
                    AddEvent(note.Level, note.Message);
                }
                else if (topic == StationTopics.Finished)
                {
                    Station summary = JsonSerializer.Deserialize<Station>(text);
                    if (summary != null)
                        AddEvent("Info", summary.WaferId + " complete  ·  " + summary.Failed + " failed");
                }
            }
            catch (JsonException ex) { ShowError(ex); }
        }

        // Validate the map before using bin numbers to index colors.
        // 빈 번호로 색상을 찾기 전에 맵과 집계가 일치하는지 확인합니다.
        private static bool ValidMap(Station s)
        {
            if (s == null || s.Map == null || s.Map.Length > Die.Path.Count || s.BinCounts == null)
                return false;
            int[] counts = new int[5];
            foreach (char code in s.Map)
            {
                if (code < '1' || code > '4') return false;
                counts[code - '0']++;
            }
            for (int bin = 1; bin <= 4; bin++)
                if (!s.BinCounts.ContainsKey(bin) || s.BinCounts[bin] != counts[bin]) return false;
            return s.Passed >= 0 && s.Failed >= 0 && s.Failed == s.Map.Length - s.Passed &&
                (s.Last == null ? s.Map.Length == 0 : s.Map.Length > 0 && s.Last.Bin == s.Map[s.Map.Length - 1] - '0');
        }

        private void ShowState(Station s)
        {
            WaferId.Text = s.WaferId;
            Count.Text = s.Map.Length + " / " + Die.Path.Count;
            Passed.Text = s.Passed.ToString();
            Failed.Text = s.Failed.ToString();
            Good.Text = s.BinCounts[1].ToString();
            Scratch.Text = s.BinCounts[2].ToString();
            Particle.Text = s.BinCounts[3].ToString();
            Chip.Text = s.BinCounts[4].ToString();
            Pending.Text = "Pending   " + (Die.Path.Count - s.Map.Length);
            Yield.Text = s.Map.Length == 0 ? "—" : (100.0 * s.Passed / s.Map.Length).ToString("F1") + "%";
            Progress.Value = s.Map.Length;
            MapView.Display(s);
            Step.Text = s.Step;
            Coordinates.Text = string.Format("X {0,7:F2} mm    Y {1,7:F2} mm", s.Xmm, s.Ymm);
            // Only display frames accepted by motion. A delayed camera reply may be obsolete.
            // 모션이 확인한 결과만 표시합니다. 늦게 도착한 촬영 결과는 무효일 수 있습니다.
            if (lastCapture != s.Last?.CaptureId)
            {
                lastCapture = s.Last?.CaptureId;
                ShowFrame(s.Last);
                if (s.Last != null && s.Last.Verdict == "FAIL")
                    AddEvent("Fail", "Die " + s.Last.Number + "  ·  Bin " + s.Last.Bin + "  ·  " + s.Last.Defect);
            }
            Door.Tag = s.DoorClosed ? "on" : "off";
            Present.Tag = s.WaferPresent ? "on" : "off";
            LowLight.Tag = s.LowLight ? "on" : "off";
            Vacuum.Tag = s.Vacuum ? "on" : "off";
            Clamp.Tag = s.Clamp ? "on" : "off";
            Light.Tag = s.Light ? "on" : "off";
            UpdateControls();
        }

        private void ShowFrame(Frame frame)
        {
            Camera.Display(frame);
            bool failed = frame != null && frame.Verdict == "FAIL";
            Badge.Background = frame == null ? Brushes.AliceBlue : failed ? Brushes.MistyRose : Brushes.Honeydew;
            Verdict.Foreground = frame == null ? Brushes.SlateGray : WaferMap.Colors[frame.Bin];
            Verdict.Text = frame == null ? "NO FRAME" : frame.Verdict + "   ·   Bin " + frame.Bin;
            Defect.Text = frame == null ? "Waiting for scan" : failed ? frame.Defect : "No defect";
            FrameId.Text = frame == null ? "Frame —" : "Frame " + frame.Number.ToString("0000");
            DieName.Text = frame == null ? "Row —   Col —" :
                string.Format("Row {0:00}   Col {1:00}", frame.Row, frame.Column);
        }

        private void UpdateControls()
        {
            bool connected = client.IsConnected && connecting;
            bool live = connected && station != null;
            bool running = live && station.Phase == "Running";
            bool cameraReady = live && station.VisionReady;
            bool available = live && pendingId == null;
            bool timeout = live && station.CameraTimeout;
            VisionStatus.Text = "CAM 01   /   " + (timeout ? "Timeout" : cameraReady ? "Online" : "Offline");
            VisionStatus.Foreground = cameraReady && !timeout ? Brushes.Teal : Brushes.Firebrick;
            Connection.Text = connected ? "RealLink2 connected" : connecting ? "RealLink2 connecting…" : "RealLink2 offline";
            NetworkLed.Fill = connected ? Brushes.MediumSpringGreen : connecting ? Brushes.Gold : Brushes.Salmon;
            ConnectButton.Content = connected ? "Disconnect" : connecting ? "Cancel" : "Connect";
            StartLabel.Text = live && station.Phase == "Paused" ? "Resume" : "Start";
            // Only motion decides what the operator can do. Stop stays available during an acknowledgement.
            // 조작 허용 여부는 모션이 결정합니다. 응답 대기 중에도 정지할 수 있습니다.
            StartButton.IsEnabled = available && station.CanStart;
            StopButton.IsEnabled = live && station.CanStop;
            ResetButton.IsEnabled = available && station.CanReset;
            Door.IsEnabled = LowLight.IsEnabled = available;
            Present.IsEnabled = available && station.CanChangeWafer;
            FaultButton.IsEnabled = available && station.CanDropFrame;
            Light.IsEnabled = Vacuum.IsEnabled = Clamp.IsEnabled = available && station.CanSetOutput;
            Mode.Text = !live ? "Offline" : station.CanSetOutput ? "Manual outputs" : station.CanStop ? "Automatic" : "Locked";
            MapView.Opacity = Camera.Opacity = live ? 1 : 0.45;
            Red.Fill = live && station.Lamp == "Red" ? Brushes.Tomato : Brushes.SlateGray;
            Amber.Fill = live && station.Lamp == "Amber" ? Brushes.Gold : Brushes.SlateGray;
            Green.Fill = live && station.Lamp == "Green" ? Brushes.SpringGreen : Brushes.SlateGray;
            Phase.Text = live ? station.Phase : connected ? "Waiting" : "Offline";
            Message.Foreground = live && station.Error != null ? Brushes.Firebrick :
                live && station.Warning != null ? Brushes.DarkGoldenrod : Brushes.SlateGray;
            if (!live) Message.Text = connected ? "Waiting for motion status. Controls locked." : "No live data. Connect to the broker.";
            else if (station.Error != null || station.Warning != null) Message.Text = station.Error ?? station.Warning;
            else if (station.Phase == "Homing") Message.Text = "Returning to the origin";
            else if (!cameraReady) Message.Text = "Waiting for the vision module.";
            else if (running) Message.Text = "Scanning wafer";
            else if (station.Phase == "Complete") Message.Text = "Scan complete. Reset for a new wafer.";
            else if (station.Phase == "Paused") Message.Text = "Resume or reset for a new wafer.";
            else Message.Text = "Ready to inspect";
            if (!live)
            {
                Step.Text = "No live data";
                Coordinates.Text = "X  —   Y  —";
            }
        }

        private void ShowError(Exception ex)
        {
            if (closed) return;
            client.Logger.LogWarning(ex, "Inspection panel communication error");
            AddEvent("Error", ex.GetBaseException().Message);
        }

        private void AddEvent(string level, string message)
        {
            var line = new TextBlock
            {
                Text = DateTime.Now.ToString("HH:mm:ss") + "    " + level + "    " + message,
                Foreground = level == "Error" || level == "Fail" ? Brushes.Firebrick :
                    level == "Warning" || level == "Rejected" ? Brushes.DarkGoldenrod : Brushes.DarkSlateGray,
                TextWrapping = TextWrapping.Wrap,
                FontSize = 13,
                Margin = new Thickness(0, 2, 0, 2)
            };
            Events.Children.Insert(0, line);
            if (Events.Children.Count > 100) Events.Children.RemoveAt(100);
        }

        /// <inheritdoc/>
        protected override void OnClosed(EventArgs e)
        {
            closed = true;
            timer?.Stop();
            base.OnClosed(e);
        }
    }
}
