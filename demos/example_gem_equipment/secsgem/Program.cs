using System;
using System.Threading;
using System.Threading.Tasks;
using SpiralLab.RealLink2.Gateway;

namespace Equipment
{
    internal static class Program
    {
        // Use only the mapping and loopback endpoint in this module folder.
        // 이 모듈 폴더에 있는 매핑과 로컬 통신 주소만 사용합니다.
        private static async Task Main()
        {
            await GatewayHost.RunModuleAsync(AppContext.BaseDirectory, GatewayKind.SecsGem,
                Console.WriteLine, CancellationToken.None, new EquipmentBehavior());
        }
    }
}
