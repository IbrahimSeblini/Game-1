# Makes a Windows 64-bit build with the open Unity Editor.
# Usage: .\tools\build.ps1 [-Output Builds\Windows] [-Development]
param([string]$Output = 'Builds\Windows', [switch]$Development)
. "$PSScriptRoot\_common.ps1"
Assert-EditorConnected
unity recompile | Out-Null
if ($LASTEXITCODE -ne 0) { Write-Host "Compile errors - fix them first." -ForegroundColor Red; exit 1 }

$exe = Join-Path $ProjectRoot (Join-Path $Output 'Game.exe')
$cmd = @('build', 'run', '--target', 'StandaloneWindows64', '--output-path', $exe, '--confirm', 'true')
# A JSON list; PowerShell 5.1 drops unescaped inner quotes when it calls a program.
if ($Development) { $cmd += @('--options', '[\"Development\"]') }
Invoke-UnityJson $cmd | Out-Null
Write-Host "Build queued -> $exe"
Start-Sleep -Seconds 3
$r = Wait-Until { Invoke-UnityJson @('build', 'status') } { param($x) $x.status -notin @('queued', 'building', 'running', 'idle') } 1800
$result = if ($r.report.summary.result) { $r.report.summary.result } else { $r.result }
if ((Test-Path $exe) -and ($result -in @($null, 'Succeeded'))) {
    $size = (Get-ChildItem (Split-Path $exe) -Recurse | Measure-Object Length -Sum).Sum / 1MB
    Write-Host ("Build OK: {0} ({1:N1} MB folder)" -f $exe, $size) -ForegroundColor Green
} else {
    Write-Host "Build FAILED (status=$($r.status), result=$result)" -ForegroundColor Red
    $r | ConvertTo-Json -Depth 4 | Select-Object -First 60
    exit 1
}
