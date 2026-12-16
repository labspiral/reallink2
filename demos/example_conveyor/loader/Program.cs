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

    // Confirm the infeed sensor.
    // 투입 센서를 확인합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("loader", "Confirm the infeed sensor.", 360) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Feed") return new Reply { Error = "Unknown operation" };
            return new Reply { Value = 1, Text = "Present" };
        }

        protected override int Duration(Command request)
        {
            return request.Recipe == "Fast" ? 190 : base.Duration(request);
        }
    }
}
