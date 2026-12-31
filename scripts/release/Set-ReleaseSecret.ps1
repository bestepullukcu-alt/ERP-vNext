<# Gizli değeri (paket belirteci, posta ve veri tabanı parolası) bu sunucunun Windows korumalı dosyasına koyar.
   Değer ekranda görünmez; elle, yönetici penceresinde çalıştırılır. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath, [Parameter(Mandatory = $true)][string]$Name)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try {
    $context = New-ReleaseContext $SettingsPath
    Set-ReleaseSecretCore $context $Name (Read-Host -Prompt "Değer ($Name)" -AsSecureString)
    Write-Line "Kaydedildi: $Name"
    exit 0
}
catch { Write-Line "KAYDEDİLEMEDİ $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
