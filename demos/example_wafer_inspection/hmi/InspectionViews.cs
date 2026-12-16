using System;
using System.Globalization;
using System.Windows;
using System.Windows.Input;
using System.Windows.Media;

namespace WaferInspection.Hmi
{
    // One drawing surface keeps the visual tree small even when the map grows.
    // 다이마다 컨트롤을 만들지 않고 하나의 화면에 그립니다.
    internal sealed class WaferMap : FrameworkElement
    {
        internal static readonly Brush[] Colors =
        {
            new SolidColorBrush(Color.FromRgb(200, 215, 227)), // Pending / 미검사
            new SolidColorBrush(Color.FromRgb(0, 128, 110)),
            new SolidColorBrush(Color.FromRgb(198, 51, 80)),
            new SolidColorBrush(Color.FromRgb(168, 88, 0)),
            new SolidColorBrush(Color.FromRgb(105, 68, 190))
        };
        private string map = "";
        private double pitch;
        private Point center;
        private double x, y;
        private bool scanning;

        internal void Display(Station state)
        {
            map = state.Map;
            x = state.Xmm / Die.PitchMm;
            y = state.Ymm / Die.PitchMm;
            scanning = state.Phase == "Running" || state.Phase == "Homing";
            InvalidateVisual();
        }

        private Point Location(Die die)
        {
            return new Point(center.X + die.X * pitch, center.Y - die.Y * pitch);
        }

        /// <inheritdoc/>
        protected override void OnRender(DrawingContext dc)
        {
            double radius = Math.Min(ActualWidth, ActualHeight) / 2 - 7;
            if (radius <= 5) return;
            center = new Point(ActualWidth / 2, ActualHeight / 2);
            pitch = radius * Die.PitchMm / 150.0;
            double half = pitch * 0.455;
            var rim = new Pen(new SolidColorBrush(Color.FromRgb(146, 169, 189)), 1.5);
            dc.DrawEllipse(Brushes.WhiteSmoke, rim, center, radius, radius);
            dc.DrawEllipse(Brushes.White, new Pen(Colors[0], 1), center, radius - 4, radius - 4);
            // Reuse four labels across the whole map, including on high-DPI displays.
            // 고해상도에서도 맵 전체에 네 개의 숫자 레이블을 재사용합니다.
            var labels = new FormattedText[Colors.Length];
            var font = new Typeface("Segoe UI Semibold");
            for (int bin = 1; bin < labels.Length; bin++)
                labels[bin] = new FormattedText(bin.ToString(), CultureInfo.InvariantCulture,
                    FlowDirection.LeftToRight, font, Math.Min(15, pitch * 0.64), Brushes.White,
                    VisualTreeHelper.GetDpi(this).PixelsPerDip);
            for (int i = 0; i < Die.Path.Count; i++)
            {
                Point p = Location(Die.Path[i]);
                int bin = i < map.Length ? map[i] - '0' : 0;
                var rect = new Rect(p.X - half, p.Y - half, 2 * half, 2 * half);
                dc.DrawRoundedRectangle(Colors[bin], null, rect, 2, 2);
                if (bin > 0)
                {
                    FormattedText label = labels[bin];
                    dc.DrawText(label, new Point(p.X - label.Width / 2, p.Y - label.Height / 2));
                }
                if (i == map.Length - 1)
                {
                    dc.DrawRoundedRectangle(null, new Pen(Brushes.DarkGoldenrod, 3), rect, 2, 2);
                    rect.Inflate(-2, -2);
                    dc.DrawRectangle(null, new Pen(Brushes.White, 1), rect);
                }
            }

            if (scanning)
            {
                double cx = center.X + x * pitch;
                double cy = center.Y - y * pitch;
                var cursor = new Pen(Brushes.MidnightBlue, 2);
                dc.DrawEllipse(null, new Pen(Brushes.White, 4), new Point(cx, cy), half, half);
                dc.DrawEllipse(null, cursor, new Point(cx, cy), half, half);
                dc.DrawLine(cursor, new Point(cx - 5, cy), new Point(cx + 5, cy));
                dc.DrawLine(cursor, new Point(cx, cy - 5), new Point(cx, cy + 5));
            }
            // Bottom notch marks wafer orientation. / 아래쪽 노치가 웨이퍼 방향을 나타냅니다.
            double bottom = center.Y + radius;
            dc.DrawRectangle(Brushes.White, null, new Rect(center.X - 8, bottom - 6, 16, 9));
            dc.DrawLine(rim, new Point(center.X - 8, bottom), new Point(center.X, bottom - 7));
            dc.DrawLine(rim, new Point(center.X, bottom - 7), new Point(center.X + 8, bottom));
        }

        /// <inheritdoc/>
        protected override void OnMouseMove(MouseEventArgs e)
        {
            Point cursor = e.GetPosition(this);
            for (int i = 0; i < Die.Path.Count; i++)
            {
                Die die = Die.Path[i];
                Point p = Location(die);
                if (Math.Abs(cursor.X - p.X) >= pitch / 2 || Math.Abs(cursor.Y - p.Y) >= pitch / 2) continue;
                int bin = i < map.Length ? map[i] - '0' : 0;
                string grade = bin == 0 ? "Pending" : "Bin " + bin + " · " + Frame.Names[bin];
                ToolTip = string.Format("Die {0}   ·   Row {1}   Col {2}   ·   {3}",
                    i + 1, Die.Radius - die.Y + 1, Die.Radius + die.X + 1, grade);
                return;
            }
            ToolTip = null;
        }
    }

    // Synthetic camera view, drawn from the received inspection result. No image files or camera SDK.
    // 수신한 검사 결과로 가상 카메라 화면을 그립니다. 실제 촬영 영상은 아닙니다.
    internal sealed class CameraView : FrameworkElement
    {
        private Frame frame;

        internal void Display(Frame result)
        {
            frame = result;
            InvalidateVisual();
        }

        /// <inheritdoc/>
        protected override void OnRender(DrawingContext dc)
        {
            double w = ActualWidth, h = ActualHeight;
            if (w < 20 || h < 20) return;
            var lens = new RadialGradientBrush(Color.FromRgb(61, 89, 107), Color.FromRgb(12, 29, 44));
            dc.DrawRoundedRectangle(lens, null, new Rect(0, 0, w, h), 8, 8);
            var grid = new Pen(new SolidColorBrush(Color.FromArgb(42, 193, 223, 242)), 1);
            for (double x = 12; x < w - 4; x += 16) dc.DrawLine(grid, new Point(x, 3), new Point(x, h - 3));
            for (double y = 12; y < h - 4; y += 16) dc.DrawLine(grid, new Point(3, y), new Point(w - 3, y));

            // Use a fixed local coordinate system centred on the camera.
            // 카메라 중심을 원점으로 하는 고정 좌표를 사용합니다.
            double scale = Math.Min(w / 148, h / 116);
            dc.PushTransform(new TranslateTransform(w / 2, h / 2));
            dc.PushTransform(new ScaleTransform(scale, scale));
            if (frame != null)
            {
                var silver = new Pen(Brushes.LightSteelBlue, 1.3);
                dc.DrawRectangle(Brushes.DarkSlateGray, silver, new Rect(-43, -43, 86, 86));
                for (int i = -36; i <= 36; i += 6)
                {
                    dc.DrawRectangle(Brushes.Wheat, null, new Rect(i - 1, -40, 3, 6));
                    dc.DrawRectangle(Brushes.Wheat, null, new Rect(i - 1, 34, 3, 6));
                    dc.DrawRectangle(Brushes.Wheat, null, new Rect(-40, i - 1, 6, 3));
                    dc.DrawRectangle(Brushes.Wheat, null, new Rect(34, i - 1, 6, 3));
                }
                dc.DrawRectangle(Brushes.SlateGray, silver, new Rect(-30, -30, 60, 60));
                for (int i = -27; i < 27; i += 7)
                {
                    dc.DrawLine(silver, new Point(i, -26), new Point(i, -4));
                    dc.DrawLine(silver, new Point(-26, i), new Point(26, i));
                }
                if (frame.Verdict == "FAIL")
                {
                    if (frame.Bin == 2)
                        dc.DrawLine(new Pen(Brushes.Black, 3), new Point(-24, -8), new Point(19, 17));
                    else if (frame.Bin == 4)
                        dc.DrawRectangle(Brushes.Black, null, new Rect(30, -43, 13, 12));
                    else dc.DrawEllipse(Brushes.Black, null, new Point(-5, 4), 6, 6);
                    var region = frame.Bin == 4 ? new Rect(26, -46, 20, 19) : new Rect(-27, -12, 50, 34);
                    dc.DrawRectangle(null, new Pen(Brushes.OrangeRed, 2), region);
                }
            }
            var focus = new Pen(Brushes.Aquamarine, 2);
            foreach (int x in new[] { -1, 1 })
                foreach (int y in new[] { -1, 1 })
                {
                    Point corner = new Point(x * 54, y * 48);
                    dc.DrawLine(focus, corner, new Point(x * 43, y * 48));
                    dc.DrawLine(focus, corner, new Point(x * 54, y * 37));
                }
            dc.Pop();
            dc.Pop();
        }
    }
}
