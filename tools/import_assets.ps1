# Imports files from tools\staging into the Unity project with our import settings.
#   staging\sprites\*.png  -> Assets/_Project/Art/Sprites   (pixel-art sprite settings)
#   staging\sfx\*.(wav|mp3|ogg)   -> Assets/_Project/Audio/SFX
#   staging\music\*.(wav|mp3|ogg) -> Assets/_Project/Audio/Music (streamed)
# Imported files are moved to staging\_done. Usage: .\tools\import_assets.ps1 [-PixelsPerUnit 32]
param([int]$PixelsPerUnit = 32)
. "$PSScriptRoot\_common.ps1"
Assert-EditorConnected

$staging = Join-Path $PSScriptRoot 'staging'
$map = @(
    @{ Dir = 'sprites'; Ext = '*.png'; Dest = 'Assets/_Project/Art/Sprites'; Kind = 'sprite' },
    @{ Dir = 'sfx'; Ext = '*.*'; Dest = 'Assets/_Project/Audio/SFX'; Kind = 'sfx' },
    @{ Dir = 'music'; Ext = '*.*'; Dest = 'Assets/_Project/Audio/Music'; Kind = 'music' }
)
$spriteSettings = @{ textureType = 8; spriteImportMode = 1; spritePixelsPerUnit = $PixelsPerUnit; filterMode = 0; mipmapEnabled = $false; textureCompression = 0; alphaIsTransparency = $true } | ConvertTo-Json -Compress
$musicSettings = @{ loadInBackground = $true } | ConvertTo-Json -Compress
$count = 0
foreach ($m in $map) {
    $dir = Join-Path $staging $m.Dir
    if (-not (Test-Path $dir)) { continue }
    $done = Join-Path $dir '_done'; New-Item -ItemType Directory -Force $done | Out-Null
    foreach ($f in Get-ChildItem $dir -File -Filter $m.Ext) {
        if ($m.Kind -ne 'sprite' -and $f.Extension -notin '.wav', '.mp3', '.ogg') { continue }
        $dest = "$($m.Dest)/$($f.Name)"
        Invoke-UnityJson @('asset', 'import', '--source', $f.FullName, '--path', $dest, '--confirm', 'true') | Out-Null
        if ($m.Kind -eq 'sprite') { Invoke-UnityJson @('asset', 'set_import_settings', '--asset', $dest, '--settings', $spriteSettings) | Out-Null }
        if ($m.Kind -eq 'music') { Invoke-UnityJson @('asset', 'set_import_settings', '--asset', $dest, '--settings', $musicSettings) | Out-Null }
        Move-Item $f.FullName $done -Force
        Write-Host "Imported $dest" -ForegroundColor Green
        $count++
    }
}
Write-Host "$count file(s) imported. Remember to log new assets in docs/ASSET_LOG.md."
