# Shared helpers for tools/*.ps1. Dot-source it: . "$PSScriptRoot\_common.ps1"
$ErrorActionPreference = 'Stop'
$ProjectRoot = Split-Path -Parent $PSScriptRoot
Set-Location $ProjectRoot

function Assert-EditorConnected {
    $s = unity status --json 2>$null | ConvertFrom-Json
    $mine = @($s.data.instances) | Where-Object { $_.project -eq $ProjectRoot -and $_.state -eq 'ready' }
    if (-not $mine) { throw "Unity Editor is not open on $ProjectRoot (or not ready). Open the project in Unity, then retry." }
}

function Invoke-UnityJson([string[]]$CmdArgs) {
    # The CLI reports failed tests on stderr; with output redirected, 'Stop' would turn that line into an exception.
    $ErrorActionPreference = 'Continue'
    for ($attempt = 1; ; $attempt++) {
        $raw = & unity command @CmdArgs --json | Out-String
        $code = $LASTEXITCODE
        # The editor is briefly unreachable while it reloads scripts; nothing ran, so retrying is safe.
        if ($code -ne 0 -and $raw -match 'PIPELINE_UNREACHABLE' -and $attempt -lt 30) { Start-Sleep -Seconds 2; continue }
        break
    }
    $json = try { $raw | ConvertFrom-Json } catch { $null }
    # 'test status' exits non-zero when tests fail; that is a result, not a command failure.
    if ($code -ne 0 -and -not ($CmdArgs[0] -eq 'test' -and $json.status -eq 'completed')) {
        throw "unity command $($CmdArgs -join ' ') failed (exit $code): $raw"
    }
    return $json
}

function Wait-Until([scriptblock]$Poll, [scriptblock]$IsDone, [int]$TimeoutSec = 600) {
    $t = [Diagnostics.Stopwatch]::StartNew()
    while ($true) {
        # Entering Play Mode reloads the domain; the editor is briefly unreachable, so keep polling.
        try { $r = & $Poll; if (& $IsDone $r) { return $r } }
        catch { if ($t.Elapsed.TotalSeconds -gt $TimeoutSec) { throw } }
        if ($t.Elapsed.TotalSeconds -gt $TimeoutSec) { throw "Timed out after $TimeoutSec s" }
        Start-Sleep -Seconds 2
    }
}

function Get-ConsoleErrors {
    $c = Invoke-UnityJson @('console', 'get', '--level', 'error', '--tail', '50')
    return @($c.entries)
}
