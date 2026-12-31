<# Yayın aracının testleri. Windows PowerShell 5.1; canlıya bağlanmaz, yönetici yetkisi istemez.
   -Only: test adına göre süzer. #>
param([string]$Only = '', [string]$File = '*')
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
Import-Module (Join-Path (Split-Path $PSScriptRoot -Parent) 'DitenRelease.psm1') -Force -DisableNameChecking
. (Join-Path $PSScriptRoot 'TestKit.ps1')
. (Join-Path $PSScriptRoot 'ReleaseKit.ps1')
try {
    foreach ($suite in (Get-ChildItem -LiteralPath $PSScriptRoot -Filter "$File.Tests.ps1" | Sort-Object Name)) { Write-Host $suite.Name; . $suite.FullName }
}
finally {
    Stop-TestProcesses
    if (Test-Path -LiteralPath $script:TestRoot) { [Diten.Release.PathTools]::DeleteTree($script:TestRoot) }
}
$skipped = @($script:Results | Where-Object { $_['Skipped'] })
$red = @($script:Results | Where-Object { $_.Failure })
Write-Host ("Toplam {0}, yeşil {1}, kırmızı {2}, ölçülmedi {3}" -f $script:Results.Count, ($script:Results.Count - $red.Count - $skipped.Count), $red.Count, $skipped.Count)
if ($script:Results.Count -eq 0) { Write-Host 'HİÇ TEST KOŞMADI'; exit 1 }
if ($red.Count -gt 0) { exit 1 }
# GitHub'da ölçülmeyen test kırmızıdır: gerçek Mongo ve IIS testleri sessizce atlanamaz.
if ($env:GITHUB_ACTIONS -and $skipped.Count -gt 0) { Write-Host 'GitHub koşusunda ölçülmeyen test var: kırmızı.'; exit 1 }
exit 0
