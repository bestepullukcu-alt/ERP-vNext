<# Ön denetimi koşar ve yayın planını yazar (kuru çalışma). Canlıda hiçbir şeyi değiştirmez.
   -Repair: bozuk servisi onarma planı; kısayol grubundaki kişinin adıyla, yayın görevi üzerinden çıkar. #>
param(
    [Parameter(Mandatory = $true)][string]$SettingsPath,
    [Parameter(Mandatory = $true)][string]$Service,
    [string]$PackageFolder = '',
    [switch]$Repair
)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
if ($Repair) { exit (Invoke-OperatorCommand $SettingsPath @{ command = 'plan'; service = $Service; repair = $true }) }
try {
    # Tek servis: birden çok siteye yayılma DL-6'dır.
    $context = New-ReleaseContext $SettingsPath
    if (-not $PackageFolder) { $PackageFolder = Get-LatestPackage $context }
    $result = New-ReleasePlanCore $context $PackageFolder @($Service)
    Format-ReleasePlan $result.Plan | ForEach-Object { Write-Line $_ }
    Write-Line "Plan dosyası: $($result.Path)"
    exit 0
}
catch { Write-Line "PLAN ÇIKMADI $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
