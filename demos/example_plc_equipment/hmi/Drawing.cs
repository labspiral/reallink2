using System;
using System.Globalization;
using System.Windows;
using System.Windows.Media;
using SpiralLab.RealLink2;

namespace Equipment
{
    // Draw at a fixed design size. The Viewbox scales the entire station uniformly.
    // 기준 좌표로 그리면 Viewbox가 창 크기에 맞춰 모든 요소를 같은 비율로 조절합니다.
    public sealed partial class Diagram : FrameworkElement
    {
        private Snapshot state = new Snapshot();
        private static readonly Brush Ink = ColorOf("#17314F");
        private static readonly Brush Muted = ColorOf("#546D83");
        private static readonly Brush Sky = ColorOf("#D9E7F4");
        private static readonly Brush Soft = ColorOf("#F0F5F9");
        private static readonly Brush Teal = ColorOf("#007E73");
        private static readonly Brush Mint = ColorOf("#BCF3E5");
        private static readonly Brush Blue = ColorOf("#2963B6");
        private static readonly Brush Red = ColorOf("#C63C44");
        private static readonly Brush Gold = ColorOf("#FFBF47");
        private static readonly Brush White = Brushes.White;
        private static readonly Typeface Face = new Typeface("Segoe UI Semibold");

        internal void Update(Snapshot value)
        {
            state = value;
            InvalidateVisual();
        }

        internal void ReadFrames(IMqtt client, Snapshot value) { LoadImages(client, value); }
        partial void LoadImages(IMqtt client, Snapshot value);

        private static Brush ColorOf(string hex)
        {
            var brush = new SolidColorBrush((Color)ColorConverter.ConvertFromString(hex));
            brush.Freeze();
            return brush;
        }

        private static void Box(DrawingContext dc, double x, double y, double width, double height, Brush color, int corner = 8)
        {
            dc.DrawRoundedRectangle(color, null, new Rect(x, y, width, height), corner, corner);
        }

        private static void Line(DrawingContext dc, double x, double y, double endX, double endY, Brush color, double width = 2)
        {
            dc.DrawLine(new Pen(color, width), new Point(x, y), new Point(endX, endY));
        }

        private static void Disc(DrawingContext dc, double x, double y, double radius, Brush color)
        {
            dc.DrawEllipse(color, null, new Point(x, y), radius, radius);
        }

        private void Label(DrawingContext dc, double x, double y, string text, Brush color, double size = 15)
        {
            var label = new FormattedText(text ?? "", CultureInfo.CurrentCulture, FlowDirection.LeftToRight,
                Face, size, color, VisualTreeHelper.GetDpi(this).PixelsPerDip);
            dc.DrawText(label, new Point(x - label.Width / 2, y - label.Height / 2));
        }

        private void Grades(DrawingContext dc)
        {
            double pitch = 678.0 / state.Total;
            for (int i = 0; i < state.Total; i++)
            {
                int grade = state.Grades[i];
                Box(dc, 13 + i * pitch, 304, pitch - 5, 40, grade == 0 ? Soft : grade == 1 ? Teal : Red, 5);
                Label(dc, 10 + (i + 0.5) * pitch, 324, (i + 1).ToString("00"), grade == 0 ? Muted : White, 14);
            }
        }
    }
}
