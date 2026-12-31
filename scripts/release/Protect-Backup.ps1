<# Yedeği sunucu dışına taşınmak üzere şifreler. -BackupId verilmezse en yeni yedek. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath, [string]$BackupId = '')
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try {
    $context = New-ReleaseContext $SettingsPath
    $lock = Enter-ReleaseLock $context
    try {
        if (-not $BackupId) { $latest = @(Get-Backups $context | Select-Object -First 1); if ($latest.Count -eq 0) { Stop-Release 'BACKUP_NOT_FOUND' 'Hiç yedek yok.' }; $BackupId = $latest[0].Record.backupId }
        $folder = Protect-ReleaseBackup $context $BackupId
    }
    finally { $lock.Dispose() }
    Write-Line "Şifreli kopya hazır: $folder"
    Write-Line 'Bu klasörü güvenli yere kopyalayın, orada Confirm-BackupCopy.ps1 çalıştırın, oluşan alindi.json dosyasını sunucudaki yedek klasörüne koyun.'
    exit 0
}
catch { Write-Line "ŞİFRELENEMEDİ $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
