<# Yayın paketini üretir (GitHub'da koşar). -PublishedRoot verilmezse servisleri kendisi derler. #>
param(
    [Parameter(Mandatory = $true)][string]$OutputRoot,
    [Parameter(Mandatory = $true)][int]$RunNumber,
    [string]$Commit = '',
    [string]$PublishedRoot = '',
    [string]$SignedPath = ''
)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try {
    $catalog = Read-ServiceCatalog
    $repository = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    # Paketlenen, çalışma klasöründeki commit'tir; adı başka verilemez.
    $head = "$(Get-GitLines $repository @('rev-parse', 'HEAD'))"
    if (-not $Commit) { $Commit = $head }
    if ($Commit -cne $head) { Stop-Release 'COMMIT_INVALID' 'Verilen commit çalışma klasöründeki commit değil.' }
    if (-not $PublishedRoot) {
        $PublishedRoot = "$OutputRoot-derleme"
        foreach ($service in $catalog.services) {
            Write-Line "Derleniyor: $($service.name)"
            & dotnet publish (Join-Path $repository $service.project) -c Release -o (Join-Path $PublishedRoot $service.name) --nologo -v quiet
            if ($LASTEXITCODE -ne 0) { Stop-Release 'PUBLISH_FAILED' "Derleme başarısız: $($service.name)" }
        }
    }
    $manifest = New-ReleasePackageCore $catalog $PublishedRoot $OutputRoot $Commit $RunNumber ([DateTime]::UtcNow) -History (Get-ReleaseHistory $repository $Commit $catalog)
    if ($SignedPath) { [void][IO.Directory]::CreateDirectory((Split-Path $SignedPath -Parent)); New-SignedPackage $OutputRoot $SignedPath }
    Write-Line "Paket hazır: $($manifest.releaseId) · $($manifest.services.Count) servis · $($manifest.files.Count) dosya"
    exit 0
}
catch { Write-Line "DURDU $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
