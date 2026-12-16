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

    // Resolve a serial and the marking pattern.
    // 모의 작업 번호와 패턴을 선택합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("recipe", "Resolve a serial and the marking pattern.", 160) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Load") return new Reply { Error = "Unknown recipe job" };
            bool lot = request.Recipe == "Lot B";
            return new Reply { Text = (lot ? "LOT-B-" : "SN-A-") + request.Number.ToString("0000"), Value = lot ? 2 : 1 };
        }

    }
}
