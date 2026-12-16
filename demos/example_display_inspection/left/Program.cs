using System.Threading.Tasks;
using SpiralLab.RealLink2;

namespace Equipment
{
    internal static class Program
    {
        // This process owns only the left field of view.
        // 이 프로세스는 왼쪽 시야만 담당합니다.
        private static async Task Main()
        {
            using (var camera = new Camera("left"))
                await ModuleHost.RunAsync(camera);
        }
    }
}
