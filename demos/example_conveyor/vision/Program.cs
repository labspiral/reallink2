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

    // Measure part width in hundredths of a millimetre.
    // 제품 폭을 0.01mm 단위로 측정합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("vision", "Measure part width in hundredths of a millimetre.", 360) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Gauge") return new Reply { Error = "Unknown operation" };
            return new Reply { Value = request.Number % 4 == 0 ? 1056 : 996 + request.Number };
        }

        protected override int Duration(Command request)
        {
            return request.Recipe == "Fast" ? 190 : base.Duration(request);
        }
    }
}
