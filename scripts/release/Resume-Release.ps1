<# Yarım kalan yayını toparlar. Sunucu açılışında yayın görevi bunu kendisi yapar; elle, yönetici penceresinde de koşabilir. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try {
    $result = Resume-ReleaseCore (New-ReleaseContext $SettingsPath)
    Write-Line "$($result.State): $($result.Message)"
    foreach ($line in $result.Lines) { Write-Line $line }
    exit 0
}
catch { Write-Line "TOPARLANAMADI $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
