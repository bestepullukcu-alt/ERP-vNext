<# Son yayını geri alır: kod bir önceki sürüme döner, veri tabanına dokunulmaz. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
if (-not (Read-Approval 'Son yayın geri alınsın mı?')) { Write-Line 'Vazgeçildi; hiçbir şey değişmedi.'; exit 1 }
exit (Invoke-OperatorCommand $SettingsPath @{ command = 'undo' })
