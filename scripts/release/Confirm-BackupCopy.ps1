<# Sunucu DIŞINDA, güvenli yerde çalışır: kopyanın özetlerini denetler ve alındı yazar. #>
param([Parameter(Mandatory = $true)][string]$Folder)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try { Write-Line "Kopya sağlam. Alındı: $(Confirm-SealedCopy (Resolve-Path -LiteralPath $Folder).ProviderPath ([DateTime]::UtcNow))"; exit 0 }
catch { Write-Line "ALINDI YAZILMADI $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
