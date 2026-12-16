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

    // Confirm the diverter position.
    // 분기 실린더 위치를 확인합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("sorter", "Confirm the diverter position.", 360) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Route") return new Reply { Error = "Unknown operation" };
            return new Reply { Value = request.Value, Text = request.Value == 1 ? "Straight" : "Divert" };
        }

        protected override int Duration(Command request)
        {
            return request.Recipe == "Fast" ? 190 : base.Duration(request);
        }
    }
}
