param([ValidateSet('Win32','x64')][string]$Platform = 'x64', [ValidateSet('Debug','Release')][string]$Configuration = 'Release')
$ErrorActionPreference = 'Stop'
# Use RAD Studio's command prompt and the matching Release client.
# RAD Studio 명령 프롬프트에서 같은 플랫폼의 Release 클라이언트를 사용합니다.
$compiler = if ($Platform -eq 'x64') { 'dcc64.exe' } else { 'dcc32.exe' }
$library = if ($Platform -eq 'x64') { 'SpiralLab.RealLink2.CApi.dll' } else { 'SpiralLab.RealLink2.CApi32.dll' }
$bin = Join-Path $PSScriptRoot '..\..\bin'
$dll = Get-Item -LiteralPath (Join-Path $PSScriptRoot "..\..\SpiralLab.RealLink2.CApi\lib\$Platform\$library")
$output = Join-Path $bin "$Configuration\net9.0-windows\projects\default\modules\DelphiApp\$Platform"
$units = Join-Path $PSScriptRoot "obj\$Configuration\$Platform"
[void][IO.Directory]::CreateDirectory($output)
[void][IO.Directory]::CreateDirectory($units)
Push-Location $PSScriptRoot
try {
    $mode = if ($Configuration -eq 'Debug') { '-$D+' } else { '-$D-' }
    & $compiler $mode -B "-E$output" "-N0$units" DelphiApp.dpr
    if ($LASTEXITCODE) { throw "DelphiApp $Platform ($LASTEXITCODE)" }
    Copy-Item -LiteralPath $dll.FullName -Destination $output
} finally {
    Pop-Location
}
