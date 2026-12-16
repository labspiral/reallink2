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

    // Measure fiducial offset and read back the simulated code.
    // 기준점의 편차를 측정하고 가상 마킹 문자를 판독합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("vision", "Measure fiducial offset and read back the simulated code.", 305) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name == "Align") return new Reply { Value = (request.Number * 23) % 75 - 37 };
            if (request.Name != "Verify") return new Reply { Error = "Unknown inspection" };
            string prefix = request.Recipe == "Lot B" ? "LOT-B-" : "SN-A-";
            return new Reply { Text = prefix + request.Number.ToString("0000"), Value = request.Number == 4 ? 63 : 97 };
        }

    }
}
