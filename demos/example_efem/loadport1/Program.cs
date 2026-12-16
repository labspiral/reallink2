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

    // Check the source FOUP slot and confirm a pick.
    // 공급 FOUP의 슬롯과 픽업 센서를 확인합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("loadport1", "Check the source FOUP slot and confirm a pick.", 320) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Pick" || request.Number < 1 || request.Number > 25)
                return new Reply { Error = "Invalid source slot" };
            return new Reply { Value = 1, Text = "Vacuum confirmed" };
        }

    }
}
