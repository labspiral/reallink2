using SpiralLab.RealLink2;
using SpiralLab.RealLink2.Gateway;

internal static class GatewayDemo
{
    internal static async Task RunAsync(GatewayKind kind, GatewayBehavior behavior, string[] args)
    {
        // F5 starts the module with the CSV and JSON next to the executable.
        // F5로 시작하면 실행 파일 옆의 CSV와 JSON을 사용합니다. 첫 인자로 프로젝트 폴더를 지정할 수도 있습니다.
        string folder = AppContext.BaseDirectory;
        if (args.Length > 0 && !args[0].StartsWith("--"))
            folder = Path.GetFullPath(args[0]);
        // Check the CSV without opening a connection unless a live run was requested.
        // 통신을 요청하지 않은 경우 장치에 접속하지 않고 CSV의 매핑만 확인합니다.
        int count = GatewayHost.Validate(folder, kind);
        Console.WriteLine($"{ModuleHost.LauncherModuleId ?? kind.ToString()} / {count} mappings / {folder}");
        if (Array.IndexOf(args, "--check") >= 0)
        {
            Console.WriteLine("Offline check passed.");
            return;
        }
        // One module per device instance. Both F5 and Launcher use the same lifecycle.
        // 장치 인스턴스마다 모듈 하나를 만듭니다. F5와 런처 실행 모두 같은 수명 주기를 따릅니다.
        using (var stop = new CancellationTokenSource())
        {
            Console.CancelKeyPress += (sender, e) => { e.Cancel = true; stop.Cancel(); };
            await GatewayHost.RunModuleAsync(folder, kind, Console.WriteLine, stop.Token, behavior);
        }
    }
}
