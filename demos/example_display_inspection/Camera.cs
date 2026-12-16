using System;
using System.IO;
using System.Threading;
using System.Threading.Tasks;
using System.Windows.Media;
using System.Windows.Media.Imaging;

namespace Equipment
{
    internal sealed class Camera : Device
    {
        private const int Width = 360, Height = 216;
        private readonly string side;
        private string image;

        internal Camera(string name) : base(name, "Acquire and inspect one panel half.", name == "left" ? 370 : 510)
        {
            side = name;
        }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Capture") return new Reply { Error = "Invalid trigger" };
            int pitch = request.Recipe == "RGB panel" ? 12 : 8;
            var pixels = new byte[Width * Height];

            // Generate a test pattern and inject two repeatable defects per tray.
            // 테스트 패턴을 만들고 트레이마다 두 가지 결함을 재현합니다.
            for (int y = 0; y < Height; y++)
                for (int x = 0; x < Width; x++)
                    pixels[y * Width + x] = (byte)(x % pitch == 0 || y % pitch == 0 ? 104 : 140 + x % 3 * 22);
            if (side == "left" && request.Number == 3)
                for (int y = 0; y < Height; y++) pixels[y * Width + 215] = 14;
            if (side == "right" && request.Number == 6)
                for (int y = 73; y < 81; y++)
                    for (int x = 130; x < 138; x++) pixels[y * Width + x] = 255;

            // Measure actual pixels. Return the first failing coordinate in camera space.
            // 실제 화소를 검사하고 첫 불량 위치를 카메라 좌표로 반환합니다.
            var result = new Reply { Text = "Uniform" };
            for (int i = 0; i < pixels.Length; i++)
            {
                if (pixels[i] >= 70 && pixels[i] <= 225) continue;
                result.Value = i + 1;
                result.Text = pixels[i] < 70 ? "Dark line" : "Bright cluster";
                break;
            }
            var encoder = new PngBitmapEncoder();
            encoder.Frames.Add(BitmapFrame.Create(BitmapSource.Create(Width, Height, 96, 96,
                PixelFormats.Gray8, null, pixels, Width)));
            using (var stream = new MemoryStream())
            {
                encoder.Save(stream);
                image = Convert.ToBase64String(stream.ToArray());
            }
            return result;
        }

        protected override Task BeforeReplyAsync(Command request, Reply reply, CancellationToken token)
        {
            return PublishAsync(Station.Root + side + "/image",
                new { request.Id, request.Number, image = new { format = "png", data = image } }, cancellationToken: token);
        }
    }
}
