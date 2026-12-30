<# En yeni imzalı paketi indirir, imzasını ve özetlerini doğrular. Çalışan sürüme dokunmaz. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try { Write-Line "Paket hazır: $(Get-ReleasePackageCore (New-ReleaseContext $SettingsPath))"; exit 0 }
catch { Write-Line "PAKET ALINAMADI $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
