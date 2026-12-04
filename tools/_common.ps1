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
    $raw = & unity command @CmdArgs --json
    if ($LASTEXITCODE -ne 0) { throw "unity command $($CmdArgs -join ' ') failed (exit $LASTEXITCODE): $raw" }
    return ($raw | ConvertFrom-Json)
}

function Wait-Until([scriptblock]$Poll, [scriptblock]$IsDone, [int]$TimeoutSec = 600) {
    $t = [Diagnostics.Stopwatch]::StartNew()
    while ($true) {
        $r = & $Poll
        if (& $IsDone $r) { return $r }
        if ($t.Elapsed.TotalSeconds -gt $TimeoutSec) { throw "Timed out after $TimeoutSec s" }
        Start-Sleep -Seconds 2
    }
}

function Get-ConsoleErrors {
    $c = Invoke-UnityJson @('console', 'get', '--level', 'error', '--tail', '50')
    return @($c.entries)
}
