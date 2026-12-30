# Tek servisi durdurma, başlatma ve yoklama; günlüğe niyet ve sonuç yazma. Yedek ve yayın aynı işlevleri kullanır.

$script:ProcessEndSeconds = 60
$script:HealthSeconds = 120
$script:HealthInARow = 3

function Invoke-JournalStep {
    # Niyet adımdan önce, sonuç adımdan sonra diske yazılır; araç arada ölürse niyet satırı neyin yarım kaldığını söyler.
    param($Run, [string]$State, [string]$Step, [string]$Site, [scriptblock]$Body, $Data = $null)
    Write-ReleaseJournal $Run.Context $Run.ReleaseId $State $Step $Site 'niyet' '' $Data
    & $Body
    Write-ReleaseJournal $Run.Context $Run.ReleaseId $State $Step $Site 'sonuc' 'tamam'
}

function Get-ProcessesOf { param([string]$Folder, $Service) $file = Join-Path $Folder (Get-ServiceAssembly $Service); if (-not (Test-Path -LiteralPath $file)) { return @() }; return @([Diten.Release.FileUsers]::Of($file)) }

function Stop-ReleaseService {
    <# Havuzu durdurur ve o klasörden çalışan sürecin BİTTİĞİNİ ölçer (AC-53). 60 saniyede bitmezse durur. #>
    param($Context, [string]$Name)
    $entry = Get-Field $Context.Settings.services $Name
    $service = Get-CatalogService $Context.Catalog $Name
    $folder = (& $Context.Sites.GetSite $entry.site).path
    & $Context.Sites.StopPool $entry.site
    for ($i = 0; ; $i++) {
        if ((& $Context.Sites.GetSite $entry.site).state -ne 'Stopping' -and @(& $Context.Processes $folder $service).Count -eq 0) { return }
        if ($i -ge $script:ProcessEndSeconds) { Stop-Release 'PROCESS_STILL_RUNNING' "Eski süreç $($script:ProcessEndSeconds) saniyede bitmedi: $Name" }
        & $Context.Wait 1
    }
}

function Start-ReleaseService { param($Context, [string]$Name) & $Context.Sites.StartPool (Get-Field $Context.Settings.services $Name).site }

function Get-ServiceItem {
    # Yoklama için servisin o anki hâli.
    param($Context, [string]$Name)
    $service = Get-CatalogService $Context.Catalog $Name
    $entry = Get-Field $Context.Settings.services $Name
    $site = & $Context.Sites.GetSite $entry.site
    $port = if ($null -ne $service.port) { $service.port } else { $entry.port }
    return @{ Name = $Name; Service = $service; Entry = $entry; Site = $site; Probe = Get-ServiceProbe $service; Address = $(if ($null -ne $site) { Get-InternalAddress $site $port } else { $null }) }
}

function Wait-ServiceHealthy {
    # 120 saniye içinde art arda üç doğru yanıt (AC-23). Yoklama yolu olmayan servis ölçülemez: $null.
    param($Context, [string]$Name, $Deadline = $null)
    $item = Get-ServiceItem $Context $Name
    if ($item.Probe.Kind -eq 'none') { return $null }
    $until = (& $Context.Now).AddSeconds($script:HealthSeconds)
    if ($null -ne $Deadline -and $Deadline -lt $until) { $until = $Deadline }
    $row = 0
    while ($true) {
        if ((Test-ServiceHealth $Context $item).healthy) { $row++; if ($row -ge $script:HealthInARow) { return $true } } else { $row = 0 }
        if ((& $Context.Now) -ge $until) { return $false }
        & $Context.Wait 1
    }
}
