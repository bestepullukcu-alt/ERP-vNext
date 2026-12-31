<# Müdahaleyi bitirir: bütün siteler yoklanır, sürümleri listelenir; yoklama geçer ve onaylarsanız dış giriş açılır. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
exit (Invoke-OperatorCommand $SettingsPath @{ command = 'clear' })
