<# Yayından bağımsız yedek alır ve doğrular. Oplog varsa siteler açıkken. Oplog yoksa -StopServices gerekir: dış giriş bakım
   sayfasına geçer, yazan servisler durur, yedekten sonra hepsi eski hâline döner. Yönetici penceresinde koşar. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath, [switch]$StopServices)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
if ($StopServices -and -not (Read-Approval 'Site yedek bitene kadar kapanacak. Devam edilsin mi?')) { Write-Line 'Vazgeçildi; hiçbir şey değişmedi.'; exit 1 }
try {
    $record = Backup-ReleaseCore (New-ReleaseContext $SettingsPath) ([bool]$StopServices)
    foreach ($server in $record.servers) { Write-Line "$($server.name): $(@($server.collections).Count) koleksiyon, $('{0:N0}' -f ($server.bytes / 1MB)) MB" }
    Write-Line "Yedek alındı ve sonuna kadar okundu: $($record.backupId)"
    Write-Line 'Sonraki adım: Protect-Backup.ps1 (sunucu dışı şifreli kopya).'
    exit 0
}
catch { Write-Line "YEDEK ALINAMADI $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
