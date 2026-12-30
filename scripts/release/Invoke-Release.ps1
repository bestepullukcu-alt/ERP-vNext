<# Sahip kısayolu: son planı gösterir, tek onay ister, yayın görevini başlatır ve sonucu bekler. #>
param([Parameter(Mandatory = $true)][string]$SettingsPath)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
$plans = Join-Path (Read-ReleaseSettings $SettingsPath (Read-ServiceCatalog)).paths.state 'planlar'
$last = @(Get-ChildItem -LiteralPath $plans -Filter *.json -ErrorAction SilentlyContinue | Sort-Object LastWriteTimeUtc -Descending | Select-Object -First 1)
if ($last.Count -eq 0) { Write-Line 'Plan yok; önce New-ReleasePlan.ps1.'; exit 1 }
$plan = Read-JsonFile $last[0].FullName
Format-ReleasePlan $plan | ForEach-Object { Write-Line $_ }
if (-not (Read-Approval 'Bu plan yayınlansın mı?')) { Write-Line 'Vazgeçildi; hiçbir şey değişmedi.'; exit 1 }
exit (Invoke-OperatorCommand $SettingsPath @{ command = 'release'; planId = $plan.planId })
