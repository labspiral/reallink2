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

    // Render a virtual pattern without sending hardware commands.
    // 하드웨어 명령을 보내지 않고 가상 패턴을 생성합니다.
    internal sealed class Simulator : Device
    {
        internal Simulator() : base("marker", "Render a virtual pattern without sending hardware commands.", 810) { }

        protected override Reply Measure(Command request)
        {
            if (request.Name != "Mark" || request.Value < -50 || request.Value > 50)
                return new Reply { Error = "Pattern outside fixture" };
            return new Reply { Value = request.Recipe == "Lot B" ? 32 : 24, Text = "Pattern complete" };
        }

    }
}
