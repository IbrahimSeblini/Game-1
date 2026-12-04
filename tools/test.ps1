# Runs EditMode then PlayMode tests in the open Unity Editor. Exit code 1 if any test fails.
# Usage: .\tools\test.ps1 [-Mode EditMode|PlayMode|All] [-Filter <part of a test name>]
param([ValidateSet('EditMode', 'PlayMode', 'All')] [string]$Mode = 'All', [string]$Filter = '')
. "$PSScriptRoot\_common.ps1"
Assert-EditorConnected
unity recompile | Out-Null
if ($LASTEXITCODE -ne 0) { Write-Host "Compile errors - fix them first." -ForegroundColor Red; exit 1 }

$modes = if ($Mode -eq 'All') { 'EditMode', 'PlayMode' } else { @($Mode) }
$failed = 0
foreach ($m in $modes) {
    $run = @('test', 'run', '--mode', $m, '--async-tests', 'true', '--timeout', '3600')
    if ($Filter) { $run += @('--filter', $Filter) }
    Invoke-UnityJson $run | Out-Null
    Start-Sleep -Seconds 2
    $r = Wait-Until { Invoke-UnityJson @('test', 'status', '--detail', 'failures') } { param($x) $x.status -eq 'completed' } 3600
    $s = $r.summary
    $color = if ($s.failed -gt 0) { 'Red' } else { 'Green' }
    Write-Host ("{0}: {1} passed, {2} failed, {3} skipped (total {4})" -f $m, $s.passed, $s.failed, $s.skipped, $s.total) -ForegroundColor $color
    foreach ($f in @($r.results)) { if ($f.status -ne 'Passed') { Write-Host "  FAIL $($f.fullName): $($f.message)" -ForegroundColor Red } }
    $failed += $s.failed
}
if ($failed -gt 0) { exit 1 }
