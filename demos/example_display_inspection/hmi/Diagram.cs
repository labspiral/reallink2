using System;
using System.Windows;
using System.Windows.Media;
using System.IO;
using System.Windows.Media.Imaging;
using Newtonsoft.Json.Linq;
using SpiralLab.RealLink2;
namespace Equipment
{
    public sealed partial class Diagram
    {

        private readonly BitmapImage[] frames = new BitmapImage[2];
        private readonly string[] ids = new string[2];

        partial void LoadImages(IMqtt client, Snapshot value)
        {
            for (int i = 0; i < 2; i++)
            {
                string id = value.Labels[i + 4];
                if (id == null || id == ids[i]) continue;
                TopicValue item;
                if (!client.TryRead(Station.Root + (i == 0 ? "left/image" : "right/image"), out item) || item.IsRetained)
                    continue;
                var frame = item.ReadJson<JObject>();
                if (frame == null || (string)frame["Id"] != id) continue;
                string data = (string)frame.SelectToken("image.data");
                if (string.IsNullOrEmpty(data)) continue;
                try
                {
                    using (var stream = new MemoryStream(Convert.FromBase64String(data)))
                    {
                        var image = new BitmapImage();
                        image.BeginInit();
                        image.CacheOption = BitmapCacheOption.OnLoad;
                        image.DecodePixelWidth = 360;
                        image.StreamSource = stream;
                        image.EndInit();
                        frames[i] = image;
                        ids[i] = id;
                    }
                    InvalidateVisual();
                }
                catch (Exception ex) when (ex is FormatException || ex is IOException || ex is NotSupportedException)
                {
                    frames[i] = null;
                }
            }
        }
        protected override void OnRender(DrawingContext dc)
        {
            Snapshot s = state;
            // Never pair a previous image with a later panel's defect coordinates.
            // 다른 패널의 결함 좌표와 이전 영상을 함께 그리지 않습니다.
            for (int i = 0; i < 2; i++)
            {
                int x = 12 + i * 345;
                Label(dc, x + 165, 22, (i == 0 ? "LEFT" : "RIGHT") + "    /    CAMERA 0" + (i + 1), Ink, 16);
                var area = new Rect(x, 48, 330, 198);
                Box(dc, x - 4, 44, 338, 206, Ink);
                bool match = frames[i] != null && ids[i] == s.Labels[4 + i];
                if (match) dc.DrawImage(frames[i], area);
                else Label(dc, x + 165, 147, "Waiting for frame", Sky);
                int pixel = (int)s.Positions[i] - 1;
                if (match && pixel >= 0)
                {
                    double px = x + (pixel % 360) * 330.0 / 360;
                    double py = 48 + (pixel / 360) * 198.0 / 216;
                    var defect = s.Labels[i] == "Dark line" ? new Rect(px - 7, 50, 14, 194)
                        : new Rect(px - 8, py - 8, 24, 24);
                    dc.DrawRectangle(null, new Pen(Brushes.OrangeRed, 3), defect);
                }
                Label(dc, x + 165, 272, s.Labels[i] ?? "No result", pixel >= 0 ? Red : Teal, 17);
            }
            Grades(dc);
        }
    }
}
