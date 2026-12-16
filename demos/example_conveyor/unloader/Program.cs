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

    // Read the discharge lane sensor.
    // 배출 레인의 센서를 확인합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("unloader", "Read the discharge lane sensor.", 360) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Count") return new Reply { Error = "Unknown operation" };
            return new Reply { Value = request.Value, Text = "Discharged" };
        }

        protected override int Duration(Command request)
        {
            return request.Recipe == "Fast" ? 190 : base.Duration(request);
        }
    }
}
