using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        private static async Task Main()
        {
            using (var device = new Simulator())
                await ModuleHost.RunAsync(device);
        }
    }

    // Measure wafer notch rotation in hundredths of a degree.
    // 웨이퍼 노치 회전량을 0.01도 단위로 측정합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("aligner", "Measure wafer notch rotation in hundredths of a degree.", 520) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Align") return new Reply { Error = "Unknown aligner command" };
            return new Reply { Value = (request.Number * 37 % 61) - 30, Text = "Notch found" };
        }

    }
}
