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

    // Check destination placement and wafer presence.
    // 도착 슬롯의 안착과 웨이퍼 유무를 확인합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("loadport2", "Check destination placement and wafer presence.", 340) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Place" || request.Number < 1 || request.Number > 25)
                return new Reply { Error = "Invalid destination slot" };
            return new Reply { Value = 1, Text = "Presence confirmed" };
        }

    }
}
