<# Elle adımın ya da yayından sonraki kontrolün yapıldığını bildirir. -Key: planda ya da bildirimde yazan adım kodu. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath, [Parameter(Mandatory = $true)][string]$Key)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
exit (Invoke-OperatorCommand $SettingsPath @{ command = 'confirm'; key = $Key })
