<# Yayın hesabının zamanlanmış görevi (DitenYayin): açılışta ve beş dakikada bir yarım kalan yayını toparlar, bekleyen
   istekleri işler. Kişi bunu elle çalıştırmaz. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath)
$ErrorActionPreference = 'Stop'
try {
    Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
    exit (Start-ReleaseTask $SettingsPath)
}
catch {
    try { [Diagnostics.EventLog]::WriteEntry('DitenYayin', "Yayın görevi çalışamadı: $($_.Exception.Message)", 'Warning', 1) } catch { }
    exit 1
}
