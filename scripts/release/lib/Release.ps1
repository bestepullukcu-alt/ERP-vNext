# Yayın: hazırlık, yedek, bakım, geçiş, geri dönüş (AC-22 … AC-64). Her değişiklik önce günlüğe niyet olarak yazılır.
# Geri dönüş "ne yaptım" listesine değil, sitelerin o anki hâline bakar; bu yüzden yarıda kalan her yerden sürdürülebilir.

$script:DefaultRollbackMinutes = 10
$script:StopFileName = 'DURDUR'

# ---------------------------------------------------------------- başlama koşulları

function Assert-NotStopped { param($Context) if (Test-Path -LiteralPath (Join-Path $Context.Settings.paths.state $script:StopFileName)) { Stop-Release 'STOP_FILE_PRESENT' "Durdurma dosyası var ($($script:StopFileName)); plan çıkmaz ve yayın başlamaz." } }

function Get-LocalTime { param($Context) return [TimeZoneInfo]::ConvertTimeFromUtc((& $Context.Now), (Get-ReleaseTimeZone $Context.Settings)) }

function Assert-ReleaseWindow {
    # Sunucu ayarındaki saat diliminde, aralığın içinde ve bitişe yeterli süre kala (AC-64).
    param($Context)
    $window = $Context.Settings.window
    $local = Get-LocalTime $Context
    $end = $local.Date + [TimeSpan]$window.end
    if ($local -lt $local.Date + [TimeSpan]$window.start -or $local -gt $end.AddMinutes(-$window.minimumLeftMinutes)) {
        Stop-Release 'OUTSIDE_WINDOW' "Yayın $($window.start)–$($window.end) arasında ve bitişe en az $($window.minimumLeftMinutes) dakika kala başlar; şimdi $($local.ToString('HH:mm'))."
    }
}

function Read-ReleasePlan {
    <# Planı okur; planı yazan araç özetini günlüğe koymuştur, sonradan değişen dosya geçmez (AC-45). #>
    param($Context, $Journal, [string]$PlanId)
    if (-not $PlanId) { Stop-Release 'PLAN_REQUIRED' 'Önce plan çıkarılır.' }
    $path = Join-Path (Join-Path $Context.Settings.paths.state 'planlar') "$PlanId.json"
    if ($PlanId -cnotmatch '^[0-9a-z_-]+$' -or -not (Test-Path -LiteralPath $path)) { Stop-Release 'PLAN_REQUIRED' 'Böyle bir plan yok; önce plan çıkarılır.' }
    $written = @($Journal | Where-Object { $_.step -ceq 'plan' -and (Get-Field $_.data 'planId') -ceq $PlanId } | Select-Object -Last 1)
    if ($written.Count -eq 0 -or (Get-Field $written[0].data 'sha256') -cne (Get-FileSha256 $path)) { Stop-Release 'PLAN_STALE' 'Plan dosyası yazıldıktan sonra değişmiş; yeniden plan çıkarılır.' }
    $plan = Read-JsonFile $path 'PLAN_STALE'
    if ([DateTime]::Parse($plan.expiresAt, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]'AdjustToUniversal, AssumeUniversal') -le (& $Context.Now)) { Stop-Release 'PLAN_STALE' 'Planın 24 saatlik süresi dolmuş; yeniden plan çıkarılır.' }
    if (@($Journal | Where-Object { $_.step -ceq 'baslangic' -and (Get-Field (Get-Field $_.data 'run') 'planId') -ceq $PlanId }).Count -gt 0) { Stop-Release 'PLAN_STALE' 'Bu plan bir kez kullanılmış; yeniden plan çıkarılır.' }
    return $plan
}

function Test-StepConfirmed { param($Journal, [string]$Key) return (@($Journal | Where-Object { $_.step -ceq 'elle-adim' -and (Get-Field $_.data 'key') -ceq $Key }).Count -gt 0) }

function Get-PendingSteps { param($Journal, $Steps) return @($Steps | Where-Object { $null -ne $_ -and -not (Test-StepConfirmed $Journal $_.key) }) }

function Assert-StepsConfirmed {
    param($Journal, $Steps)
    $pending = @(Get-PendingSteps $Journal $Steps)
    if ($pending.Count -gt 0) { Stop-Release 'MANUAL_STEP_PENDING' ("Önce şu elle adımlar yapılıp bildirilir (Confirm-ReleaseStep):`n" + (@($pending | ForEach-Object { "  $($_.key)  $($_.text)" }) -join "`n")) }
}

# ---------------------------------------------------------------- yayın kaydı

function Get-RunRecord {
    # Son yayının başlangıç kaydı: kesintiden sonra bilinmesi gereken her şey burada. Sağlık sonradan yenilendiyse yenisi geçer.
    param($Journal)
    $newer = $null
    for ($i = $Journal.Count - 1; $i -ge 0; $i--) {
        if ($null -eq $newer -and $Journal[$i].step -ceq 'saglik') { $newer = $Journal[$i] }
        $run = Get-Field (Get-Field $Journal[$i] 'data') 'run'
        if ($null -eq $run) { continue }
        if ($null -ne $newer) { $run.healthy = @(Get-List $newer.data 'healthy') }
        return $run
    }
    return $null
}

function Get-ExternalEntries {
    # Dış girişi olan her sitenin özgün bağlantıları: şu an sitede olanlar ve son yayından bakım sitesinde kalanlar.
    param($Context, $Journal)
    $last = Get-RunRecord $Journal
    $parked = @((& $Context.Sites.GetSite $Context.Settings.maintenanceSite).bindings | ForEach-Object { "$($_.protocol) $($_.info)" })
    foreach ($service in @($Context.Catalog.services | Where-Object { $_.externalEntry })) {
        $entry = Get-Field $Context.Settings.services $service.name
        if (-not $entry.site) { continue }
        $site = & $Context.Sites.GetSite $entry.site
        if ($null -eq $site) { continue }
        $bindings = @($site.bindings | Where-Object { $_.external })
        foreach ($old in @(Get-List $last 'external' | Where-Object { $_.site -ceq $entry.site })) { $bindings += @($old.bindings | Where-Object { $parked -ccontains "$($_.protocol) $($_.info)" }) }
        [ordered]@{ site = $entry.site; bindings = $bindings }
    }
}

function New-VersionPath {
    param($Context, [string]$Service, [string]$ReleaseId)
    $base = Join-Path (Join-Path $Context.Settings.paths.releases $Service) $ReleaseId
    $path = $base
    for ($i = 2; [IO.Directory]::Exists($path); $i++) { $path = "$base-r$i" }
    return $path
}

function Start-ReleaseRun {
    <# Başlangıç kaydını yazar. -Kind: release · undo · backup. #>
    param($Context, $Journal, [string]$Kind, [string]$ReleaseId, $Plan, $Services, [string]$State, [string]$BackupMode = 'offline', [string[]]$Healthy = @())
    $scope = @($Services | ForEach-Object { $_.name })
    $running = foreach ($name in (Get-FieldNames $Context.Settings.services)) {
        $site = (Get-Field $Context.Settings.services $name).site
        if (-not $site -or $scope -ccontains $name -or @($Context.Settings.mongoServers | Where-Object { $_.writers -ccontains $name }).Count -eq 0) { continue }
        $found = & $Context.Sites.GetSite $site
        if ($null -ne $found -and @('Started', 'Starting') -contains $found.state) { $name }
    }
    $record = [ordered]@{
        kind = $Kind; planId = (Get-Field $Plan 'planId'); releaseId = $ReleaseId; rollback = $(if ($Kind -ceq 'release') { $Plan.rollback } else { 'safe' }); backupMode = $BackupMode
        repair = @(Get-List $Plan 'repair'); hold = ((Get-ReleaseState $Journal) -ceq 'NeedsOperator'); services = @($Services); writers = @($running); healthy = @($Healthy)
        external = @(Get-ExternalEntries $Context $Journal)
    }
    $run = New-RunObject $Context $record
    $run.Plan = $Plan; $run.State = $State
    Write-ReleaseJournal $Context $ReleaseId $State 'baslangic' -Kind 'niyet' -Data @{ run = $record }
    return $run
}

function New-RunObject { param($Context, $Record) return @{ Context = $Context; Record = $Record; ReleaseId = $Record.releaseId; Plan = $null; State = ''; Started = $false; Deadline = $null; OutageStart = $null; Extra = @() } }

function Invoke-Step { param($Run, [string]$Step, [string]$Site, [scriptblock]$Body, $Data = $null) Invoke-JournalStep $Run $Run.State $Step $Site $Body $Data }

function Get-RunServices { param($Run) return @(Get-List $Run.Record 'services') }

# ---------------------------------------------------------------- hazırlık (adım 3)

function New-VersionFolder {
    <# Yeni sürümü ayrı klasöre açar; ayar dosyaları ayar klasöründen gelir, yüklenen dosyalar ve logs kalıcı klasöre bağlanır. #>
    param($Context, $Manifest, [string]$PackageFolder, $Service)
    $packed = @($Manifest.services | Where-Object { $_.name -ceq $Service.name })[0]
    $target = $Service.to
    New-ToolFolder $Context $target
    $zipPath = Join-Path $PackageFolder $packed.zip
    if ((Get-FileSha256 $zipPath) -cne $packed.sha256) { Stop-Release 'PACKAGE_INVALID' "Servis paketinin özeti tutmuyor: $($packed.zip)" }
    $zip = [IO.Compression.ZipFile]::OpenRead($zipPath)
    try {
        foreach ($entry in $zip.Entries) {
            $path = Join-Path $target $entry.FullName
            if ((Test-PackageExcluded $entry.FullName) -or $entry.FullName -match '[:]' -or -not [Diten.Release.PathTools]::IsSameOrInside([IO.Path]::GetFullPath($path), $target)) { Stop-Release 'PACKAGE_INVALID' "Pakette olmaması gereken dosya: $($entry.FullName)" }
            [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($path))
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, $path, $false)
        }
    }
    finally { $zip.Dispose() }
    $expected = @($Manifest.files | Where-Object { $_.service -ceq $Service.name })
    foreach ($file in $expected) { if (-not (Test-Path -LiteralPath (Join-Path $target $file.path)) -or (Get-FileSha256 (Join-Path $target $file.path)) -cne $file.sha256) { Stop-Release 'PACKAGE_INVALID' "Açılan dosyanın özeti tutmuyor: $($Service.name) $($file.path)" } }
    foreach ($name in $script:ConfigFiles) {
        $source = Join-Path (Join-Path $Context.Settings.paths.config $Service.name) $name
        if (Test-Path -LiteralPath $source) { [IO.File]::Copy($source, (Join-Path $target $name)) }
    }
    $kept = (Get-Field $Context.Settings.services $Service.name).persistentRoot
    foreach ($name in @('Data\uploads', 'logs')) {
        $link = Join-Path $target $name
        [void][IO.Directory]::CreateDirectory([IO.Path]::GetDirectoryName($link))
        [void](New-Item -ItemType Junction -Path $link -Value (Join-Path $kept $name))
    }
}

# ---------------------------------------------------------------- bakım (adım 5)

function Close-ExternalEntry {
    param($Run)
    $context = $Run.Context
    foreach ($entry in @(Get-List $Run.Record 'external')) {
        if (@($entry.bindings).Count -eq 0) { continue }
        Invoke-Step $Run 'dis-giris-kapat' $entry.site { & $context.Sites.MoveBindings $entry.site $context.Settings.maintenanceSite $entry.bindings }
    }
    if ($null -eq $Run.OutageStart) { $Run.OutageStart = & $context.Now }
}

function Start-Outage {
    <# Siteyi kapatmadan hemen önce: hazırlık ve açık yedek uzun sürmüş olabilir. Saat aralığına yeniden bakılır; bu arada
       bozulan servis "önceden sağlıklı" sayılmaz, yoksa kendi bozukluğu siteyi kapalı bırakırdı. #>
    param($Run, $Journal)
    $context = $Run.Context
    if (@(Get-List $Run.Record 'repair').Count -eq 0) { Assert-ReleaseWindow $context }
    $before = @(Get-List $Run.Record 'healthy')
    $still = @($before | Where-Object { (Wait-ServiceHealthy $context $_) -ne $false })
    if ($still.Count -ne $before.Count) {
        $Run.Record.healthy = $still
        Write-ReleaseJournal $context $Run.ReleaseId $Run.State 'saglik' -Result "sağlıksız: $(@($before | Where-Object { $still -cnotcontains $_ }) -join ', ')" -Data @{ healthy = $still }
    }
    Close-ExternalEntry $Run
    Set-OutageLimit $Run $Journal
}

function Open-ExternalEntry {
    # Özgün bağlantıları geri koyar ve sertifika bağıyla birlikte aynısı olduğunu ölçer (AC-46).
    param($Run)
    $context = $Run.Context
    foreach ($entry in @(Get-List $Run.Record 'external')) {
        if (@($entry.bindings).Count -eq 0) { continue }
        Invoke-Step $Run 'dis-giris-ac' $entry.site {
            & $context.Sites.MoveBindings $context.Settings.maintenanceSite $entry.site $entry.bindings
            $now = @((& $context.Sites.GetSite $entry.site).bindings | ForEach-Object { Get-BindingText $_ })
            foreach ($binding in $entry.bindings) { if ($now -cnotcontains (Get-BindingText $binding)) { Stop-Release 'BINDING_NOT_RESTORED' "Dış giriş özgün hâline dönmedi: $($entry.site) $($binding.info)" } }
        }
    }
}

function Get-BindingText { param($Binding) return "$($Binding.protocol) $($Binding.info) $($Binding.certHash) $($Binding.certStore) $($Binding.sslFlags)" }

# ---------------------------------------------------------------- süre (AC-64)

function Get-LastMeasure { param($Journal, [string]$Name) for ($i = $Journal.Count - 1; $i -ge 0; $i--) { $value = Get-Field (Get-Field $Journal[$i] 'data') $Name; if ($null -ne $value) { return [double]$value } }; return $null }

function Set-OutageLimit {
    # Kesinti süresi dolmadan, geri dönüşe yetecek kadar önce durulur. Dış giriş zaten kapalıysa (onarım) sayaç yoktur.
    param($Run, $Journal)
    if ($Run.Record.hold) { return }
    $reserve = Get-LastMeasure $Journal 'rollbackMinutes'
    if ($null -eq $reserve) { $reserve = $script:DefaultRollbackMinutes }
    $Run.Deadline = $Run.OutageStart.AddMinutes([double]$Run.Context.Settings.window.maxOutageMinutes - $reserve)
    $Run.Context.Deadline = $Run.Deadline
}

function Assert-TimeLeft { param($Run) if ($null -ne $Run.Deadline -and (& $Run.Context.Now) -ge $Run.Deadline) { Stop-Release 'OUTAGE_LIMIT' 'Kesinti süresi dolmak üzere.' } }

# ---------------------------------------------------------------- çevrimdışı yedek (adım 4, AC-54, AC-61)

function Stop-Writers { param($Run) foreach ($name in @(Get-List $Run.Record 'writers') + @(Get-RunServices $Run | ForEach-Object { $_.name })) { $context = $Run.Context; Invoke-Step $Run 'yazan-durdur' $name { Stop-ReleaseService $context $name } } }

function Start-Writers {
    # Yedek biter bitmez kapsam dışı servisler eski sürümle açılır; önceden sağlıklı olan yeniden sağlıklı olmalı.
    param($Run)
    $context = $Run.Context
    foreach ($name in @(Get-List $Run.Record 'writers')) { Invoke-Step $Run 'yazan-baslat' $name { Start-ReleaseService $context $name } }
    foreach ($name in @(Get-List $Run.Record 'writers')) { if (@(Get-List $Run.Record 'healthy') -ccontains $name -and (Wait-ServiceHealthy $context $name) -eq $false) { Stop-Release 'SERVICE_NOT_REOPENED' "Yedekten sonra eski sürümüyle açılmadı: $name" } }
}

# ---------------------------------------------------------------- geçiş (adım 6)

function Switch-Service {
    param($Run, $Service)
    $context = $Run.Context; $name = $Service.name
    Assert-TimeLeft $Run
    Invoke-Step $Run 'durdur' $name { Stop-ReleaseService $context $name }
    Invoke-Step $Run 'cevir' $name { & $context.Sites.SetPath $Service.site $Service.to }
    $Run.Started = $true
    Invoke-Step $Run 'baslat' $name { Start-ReleaseService $context $name }
    Invoke-Step $Run 'yokla' $name {
        if ((Wait-ServiceHealthy $context $name $Run.Deadline) -eq $false) { Assert-TimeLeft $Run; Stop-Release 'SERVICE_UNHEALTHY' "Yeni sürüm sağlıklı yanıt vermedi: $name" }
        if (@(& $context.Processes $Service.to (Get-CatalogService $context.Catalog $name)).Count -eq 0) { Stop-Release 'NEW_VERSION_NOT_RUNNING' "Servis yeni klasörden çalışmıyor: $name" }
    }
}

function Invoke-ReleaseRun {
    param($Run, $Manifest, $Journal)
    $context = $Run.Context; $plan = $Run.Plan
    try {
        foreach ($service in (Get-RunServices $Run)) { Invoke-Step $Run 'hazirlik' $service.name { New-VersionFolder $context $Manifest $plan.package $service } }
        if ($plan.backupMode -ceq 'online') {
            Invoke-Step $Run 'yedek' '' { [void](New-ReleaseBackup $context $Run.ReleaseId 'online') }
            Start-Outage $Run $Journal
        }
        else {
            Start-Outage $Run $Journal
            Stop-Writers $Run
            Invoke-Step $Run 'yedek' '' { [void](New-ReleaseBackup $context $Run.ReleaseId 'offline') }
            Start-Writers $Run
        }
        $Run.State = 'Switching'
        Assert-TimeLeft $Run
        foreach ($stage in @($plan.stages)) {
            if ($stage.no -gt 1) { Wait-ManualSteps $Run @(Get-List $stage 'before') }
            foreach ($name in $stage.services) { Switch-Service $Run @(Get-RunServices $Run | Where-Object { $_.name -ceq $name })[0] }
        }
        $Run.State = 'Verifying'
        Invoke-Step $Run 'son-yoklama' '' {
            $names = @(Get-RunServices $Run | ForEach-Object { $_.name }) + @(Get-List $Run.Record 'healthy') | Select-Object -Unique
            foreach ($name in $names) { if ((Wait-ServiceHealthy $context $name $Run.Deadline) -eq $false) { Assert-TimeLeft $Run; Stop-Release 'SERVICE_UNHEALTHY' "Son yoklamada sağlıklı yanıt vermedi: $name" } }
        }
        Assert-TimeLeft $Run
        if (-not $Run.Record.hold) { Open-ExternalEntry $Run }
    }
    catch { return (Resolve-RunFailure $Run (Get-ErrorCode $_) $_.Exception.Message) }
    return (Complete-Run $Run)
}

function Complete-Run {
    param($Run)
    $context = $Run.Context
    $previous = [ordered]@{}; $versions = [ordered]@{}
    foreach ($service in (Get-RunServices $Run)) { $versions[$service.name] = New-VersionEntry $service.to $service.toVersion; $previous[$service.name] = New-VersionEntry $service.from $service.fromVersion }
    $state = if ($Run.Record.hold) { 'NeedsOperator' } else { 'Succeeded' }
    $data = @{ versions = $versions; previous = $previous; undoable = ($Run.Record.rollback -ceq 'safe'); planId = $Run.Record.planId }
    if (-not $Run.Record.hold) { $data.outageMinutes = Get-Minutes $context $Run.OutageStart }
    Write-ReleaseJournal $context $Run.ReleaseId $state 'bitis' -Kind 'sonuc' -Result 'başarılı' -Data $data
    $lines = @(Get-RunNoticeLines $Run)
    foreach ($stage in @($Run.Plan.stages)) { foreach ($after in @(Get-List $stage 'after')) { $lines += "Kontrol edin, sonra bildirin ($($after.key)): $($after.text)" } }
    try { [void](Remove-OldFiles $context) } catch { $lines += "Eski sürümler silinemedi: $($_.Exception.Message)" }
    if ($Run.Record.hold) { Send-ReleaseNotice $context $Run.ReleaseId 'müdahale gerekiyor' (@('Onarım bitti; dış giriş hâlâ kapalı.') + $lines) 'Clear-ReleaseHold ile siteleri yoklayıp dış girişi açın.' }
    else { Send-ReleaseNotice $context $Run.ReleaseId 'başarılı' $lines }
    return @{ State = $state; Code = ''; Message = 'Yayın bitti.'; Lines = $lines }
}

function New-VersionEntry { param([string]$Path, $Version) return [ordered]@{ path = $Path; commit = $Version.commit; releaseId = $Version.releaseId; runNumber = [int]$Version.runNumber } }
function Get-Minutes { param($Context, $From) return [Math]::Round(((& $Context.Now) - $From).TotalMinutes, 1) }

function Get-RunNoticeLines {
    # Atlanan servisler ve ölçülmeyen sağlık (AC-24, AC-58).
    param($Run)
    foreach ($service in (Get-RunServices $Run)) {
        $kind = (Get-ServiceProbe (Get-CatalogService $Run.Context.Catalog $service.name)).Kind
        if ($kind -ceq 'none') { "$($service.name): sağlığı ölçülmedi (yoklama yolu yok)." }
        elseif ($kind -cne 'ready') { "$($service.name): yalnız açıldı, bağımlılıkları ölçülmedi." }
        else { "$($service.name): hazır." }
    }
    foreach ($skip in @(Get-List $Run.Plan 'skipped')) { "Kapsam dışı: $($skip.service) — $($skip.reason)" }
}

# ---------------------------------------------------------------- başarısızlık, geri dönüş, müdahale (adım 8)

function Resolve-RunFailure {
    <# Preparing: hazırlık geri alınır. Başlamış unsafe: müdahale. Ötekiler: geri dönüş. #>
    param($Run, [string]$Code, [string]$Message)
    if ($Run.State -ceq 'Preparing') { return (Undo-Preparation $Run $Code $Message) }
    if ($Run.Record.rollback -cne 'safe' -and $Run.Started) { return (Enter-OperatorHold $Run $Code $Message) }
    return (Undo-Switch $Run $Code $Message)
}

function Start-OldServices {
    # Kapsamdaki siteler ters sırayla eski klasöre; durdurulan her servis açılır. Zaten yerinde olana dokunulmaz.
    # Biri açılamazsa ötekiler yine denenir; hatalar sonda birlikte atılır.
    param($Run)
    $context = $Run.Context
    $failures = New-Object System.Collections.ArrayList
    $stopped = @(Get-StoppedServices (Read-ReleaseJournal $context))
    $services = @(Get-RunServices $Run); [Array]::Reverse($services)
    foreach ($service in $services) {
        $name = $service.name
        try {
            if ((& $context.Sites.GetSite $service.site).path.TrimEnd('\') -ine $service.from.TrimEnd('\')) {
                Invoke-Step $Run 'eskiye-durdur' $name { Stop-ReleaseService $context $name }
                Invoke-Step $Run 'eskiye-cevir' $name { & $context.Sites.SetPath $service.site $service.from }
            }
            Invoke-Step $Run 'eskiye-baslat' $name { Start-ReleaseService $context $name }
        }
        catch { [void]$failures.Add(@{ Code = Get-ErrorCode $_; Text = "${name}: $($_.Exception.Message)" }) }
    }
    foreach ($name in @(Get-List $Run.Record 'writers')) {
        # Araç havuzu durduramadan öldüyse havuz çalışır ama otomatik başlatması kapalı kalır; o da açılır. Kişinin kapattığına dokunulmaz.
        try { $site = & $context.Sites.GetSite (Get-Field $context.Settings.services $name).site; if (@('Started', 'Starting') -notcontains $site.state -or (-not $site.autoStart -and $stopped -ccontains $name)) { Invoke-Step $Run 'yazan-baslat' $name { Start-ReleaseService $context $name } } }
        catch { [void]$failures.Add(@{ Code = Get-ErrorCode $_; Text = "${name}: $($_.Exception.Message)" }) }
    }
    if ($failures.Count -gt 0) { Stop-Release $failures[0].Code (@($failures | ForEach-Object { $_.Text }) -join "`n") }
}

function Assert-OldServicesHealthy {
    param($Run)
    $context = $Run.Context
    Invoke-Step $Run 'eskiyi-yokla' '' {
        foreach ($name in @(Get-List $Run.Record 'healthy')) { if ((Wait-ServiceHealthy $context $name) -eq $false) { Stop-Release 'SERVICE_UNHEALTHY' "Eski sürüm sağlıklı yanıt vermedi: $name" } }
    }
}

function Undo-Preparation {
    param($Run, [string]$Code, [string]$Message)
    $context = $Run.Context
    try {
        Start-OldServices $Run
        if ($Code -ceq 'SERVICE_NOT_REOPENED') { return (Enter-OperatorHold $Run $Code $Message) }
        Assert-OldServicesHealthy $Run
        if (-not $Run.Record.hold) { Open-ExternalEntry $Run }
        foreach ($service in (Get-RunServices $Run)) { Invoke-Step $Run 'yarim-sil' $service.name { Remove-ToolFolder $context $service.to } }
    }
    catch { return (Enter-OperatorHold $Run (Get-ErrorCode $_) "$Message`n$($_.Exception.Message)") }
    $state = if ($Run.Record.hold) { 'NeedsOperator' } else { 'Idle' }
    Write-ReleaseJournal $context $Run.ReleaseId $state 'bitis' -Kind 'sonuc' -Result "durdu $Code"
    $result = if ($Code -ceq 'BACKUP_FAILED') { 'yedek alınamadı' } else { 'durdu' }
    if ($Code) { Send-ReleaseNotice $context $Run.ReleaseId $result (@("Neden: [$Code] $Message", 'Çalışan sürüm değişmedi.') + @($Run.Extra)) 'Nedeni giderip yeniden plan çıkarın.' }
    return @{ State = $state; Code = $Code; Message = $Message; Lines = @('Çalışan sürüm değişmedi.') }
}

function Undo-Switch {
    param($Run, [string]$Code, [string]$Message)
    $context = $Run.Context
    $started = & $context.Now
    $Run.State = 'RollingBack'
    # Geri dönüş süre sayacına bakmaz; sayaç zaten buna yer bırakmak içindir.
    $Run.Deadline = $null; $context.Deadline = $null
    try {
        Write-ReleaseJournal $context $Run.ReleaseId 'RollingBack' 'geri-donus' -Kind 'niyet' -Result $Code
        Close-ExternalEntry $Run
        Start-OldServices $Run
        Assert-OldServicesHealthy $Run
        if (-not $Run.Record.hold) { Open-ExternalEntry $Run }
    }
    catch { return (Enter-OperatorHold $Run (Get-ErrorCode $_) "$Message`nGeri dönüş de başarısız: $($_.Exception.Message)") }
    $versions = [ordered]@{}
    foreach ($service in (Get-RunServices $Run)) { $versions[$service.name] = New-VersionEntry $service.from $service.fromVersion }
    $state = if ($Run.Record.hold) { 'NeedsOperator' } else { 'RolledBack' }
    $data = @{ versions = $versions; rollbackMinutes = Get-Minutes $context $started }
    if (-not $Run.Record.hold) { $data.outageMinutes = Get-Minutes $context $Run.OutageStart }
    Write-ReleaseJournal $context $Run.ReleaseId $state 'bitis' -Kind 'sonuc' -Result "geri döndü $Code" -Data $data
    $lines = @("Neden: [$Code] $Message", "Eski sürümde: $(@(Get-RunServices $Run | ForEach-Object { $_.name }) -join ', ')") + @($Run.Extra)
    if (@(Get-List $Run.Record 'repair').Count -gt 0) { $lines += "onarılamadı: $(@(Get-List $Run.Record 'repair') -join ', ')" }
    if ($Run.Record.hold) { Send-ReleaseNotice $context $Run.ReleaseId 'müdahale gerekiyor' $lines 'Dış giriş hâlâ kapalı: Clear-ReleaseHold ya da yeni onarım planı.' }
    else { Send-ReleaseNotice $context $Run.ReleaseId 'geri döndü' $lines 'Nedeni günlükten okuyun; düzelmeden yeniden yayınlamayın.' }
    return @{ State = $state; Code = $Code; Message = $Message; Lines = $lines }
}

function Enter-OperatorHold {
    <# Kod kendiliğinden dönmez: dış giriş kapalı kalır, sitelerin sürümleri listelenir, sahibe bildirim gider. #>
    param($Run, [string]$Code, [string]$Message)
    $context = $Run.Context
    $Run.State = 'NeedsOperator'
    $lines = @("Neden: [$Code] $Message") + @($Run.Extra)
    try { Close-ExternalEntry $Run } catch { $lines += "DİKKAT: dış giriş kapatılamadı: $($_.Exception.Message)" }
    $versions = [ordered]@{}
    foreach ($service in (Get-RunServices $Run)) {
        $site = & $context.Sites.GetSite $service.site
        $isNew = $site.path.TrimEnd('\') -ieq $service.to.TrimEnd('\')
        $versions[$service.name] = New-VersionEntry $site.path $(if ($isNew) { $service.toVersion } else { $service.fromVersion })
        $lines += "$($service.name): $(if ($isNew) { 'yeni' } else { 'eski' }) sürüm ($($versions[$service.name].commit)), havuz $($site.state)"
    }
    Write-ReleaseJournal $context $Run.ReleaseId 'NeedsOperator' 'mudahale' -Kind 'sonuc' -Result $Code -Data @{ versions = $versions; lines = $lines }
    Send-ReleaseNotice $context $Run.ReleaseId 'müdahale gerekiyor' $lines 'Dış giriş kapalı. Kılavuzun "Müdahale" bölümünü açın.'
    return @{ State = 'NeedsOperator'; Code = $Code; Message = $Message; Lines = $lines }
}

# ---------------------------------------------------------------- komutlar

function Invoke-ReleaseCore {
    <# Planı uygular. Sonucu döndürür: State, Code, Message, Lines. Başlamadan duruşlar hata kodudur. #>
    param($Context, [string]$PlanId, [bool]$SecondConfirmation = $false)
    $lock = Enter-ReleaseLock $Context
    try {
        $journal = Read-ReleaseJournal $Context
        Assert-NotStopped $Context
        Assert-ToolVerified $Context
        $plan = Read-ReleasePlan $Context $journal $PlanId
        $assessment = Get-ReleaseAssessment $Context $journal $plan.package @($plan.services | ForEach-Object { $_.name }) -ExpectedInputSha $plan.inputSha256 -Repair @(Get-List $plan 'repair')
        $fresh = $assessment.Plan
        foreach ($field in @('stages', 'rollback', 'backupMode', 'services')) { if ((ConvertTo-Json $plan.$field -Depth 10 -Compress) -cne (ConvertTo-Json (ConvertFrom-Json (ConvertTo-Json @{ v = $fresh[$field] } -Depth 10)).v -Depth 10 -Compress)) { Stop-Release 'PLAN_STALE' "Plan çıktıktan sonra durum değişmiş ($field); yeniden plan çıkarılır." } }
        if (@(Get-List $plan 'repair').Count -gt 0) { Assert-SecondConfirmation $Context $journal $SecondConfirmation } else { Assert-ReleaseWindow $Context }
        Assert-StepsConfirmed $journal @(Get-List @($plan.stages)[0] 'before')
        $manifest = $assessment.Manifest
        $new = @{ commit = $manifest.commit; releaseId = $manifest.releaseId; runNumber = [int]$manifest.runNumber }
        # Aşama sırasıyla; geri dönüş ters sıradadır.
        $services = foreach ($stage in @($plan.stages)) { foreach ($name in $stage.services) {
                $item = @($assessment.Scope | Where-Object { $_.Name -ceq $name })[0]
                [ordered]@{ name = $name; site = $item.Entry.site; from = $item.Site.path; fromVersion = @{ commit = $item.Live.Commit; releaseId = $item.Live.ReleaseId; runNumber = $item.Live.RunNumber }; to = (New-VersionPath $Context $name $manifest.releaseId); toVersion = $new }
            } }
        # Taze ölçüm: plandan sonra bozulan servis bu yayının suçu değildir. Onarılan servisin sağlığı ölçüt değildir (AC-59).
        $healthy = @($fresh.health | Where-Object { $_.healthy -and @(Get-List $plan 'repair') -cnotcontains $_.service } | ForEach-Object { $_.service })
        $run = Start-ReleaseRun $Context $journal 'release' $manifest.releaseId $plan $services 'Preparing' $plan.backupMode $healthy
        return (Invoke-ReleaseRun $run $manifest $journal)
    }
    finally { $Context.Deadline = $null; $lock.Dispose() }
}

function Undo-ReleaseCore {
    <# Son yayın safe ise bir önceki sürüme döner. Veri tabanına dokunmaz. #>
    param($Context, [bool]$SecondConfirmation = $false)
    $lock = Enter-ReleaseLock $Context
    try {
        $journal = Read-ReleaseJournal $Context
        $state = Get-ReleaseState $journal
        if ($state -ceq 'NeedsOperator') { Stop-Release 'NEEDS_OPERATOR' 'Müdahale bekleniyor; önce Clear-ReleaseHold.' }
        if ($script:RunningStates -ccontains $state) { Stop-Release 'RESUME_REQUIRED' "Önceki yayın yarıda kalmış ($state). Önce Resume-Release çalıştırılır." }
        $last = @($journal | Where-Object { $null -ne (Get-Field (Get-Field $_ 'data') 'versions') } | Select-Object -Last 1)
        if ($last.Count -eq 0 -or $null -eq (Get-Field $last[0].data 'previous')) { Stop-Release 'UNDO_NOT_POSSIBLE' 'Dönülecek önceki sürüm yok.' }
        if (-not (Get-Field $last[0].data 'undoable')) { Stop-Release 'UNDO_UNSAFE' 'Son yayın geri dönüşe uygun değil (unsafe); kod geri alınmaz.' }
        $services = foreach ($name in (Get-FieldNames $last[0].data.previous)) {
            $old = Get-Field $last[0].data.previous $name; $current = Get-Field $last[0].data.versions $name
            $entry = Get-Field $Context.Settings.services $name; $site = & $Context.Sites.GetSite $entry.site
            if ($null -eq $site -or $site.path.TrimEnd('\') -ine $current.path.TrimEnd('\')) { Stop-Release 'UNDO_NOT_POSSIBLE' "Site son yayının klasöründe değil: $name" }
            if (-not (Test-Path -LiteralPath (Join-Path $old.path (Get-ServiceAssembly (Get-CatalogService $Context.Catalog $name))))) { Stop-Release 'UNDO_NOT_POSSIBLE' "Önceki sürümün klasörü yok: $($old.path)" }
            [ordered]@{ name = $name; site = $entry.site; from = $old.path; fromVersion = $old; to = $site.path; toVersion = $current }
        }
        Assert-SecondConfirmation $Context $journal $SecondConfirmation
        $names = @($services | ForEach-Object { $_.name })
        $run = Start-ReleaseRun $Context $journal 'undo' $last[0].releaseId $null $services 'RollingBack' 'offline' $names
        $run.Extra = @(Get-ToolWarning $Context)
        return (Undo-Switch $run 'UNDO' 'Kişi önceki sürüme dönülmesini istedi.')
    }
    finally { $lock.Dispose() }
}

function Confirm-ReleaseStepCore {
    <# Elle adımın ya da yayından sonraki kontrolün yapıldığını kaydeder. #>
    param($Context, [string]$Key)
    $lock = Enter-ReleaseLock $Context
    try {
        $journal = Read-ReleaseJournal $Context
        $state = Get-ReleaseState $journal
        if ($script:RunningStates -ccontains $state) { Stop-Release 'STEP_NOT_EXPECTED' "Şu anda elle adım beklenmiyor ($state)." }
        $step = @(Get-ExpectedSteps $Context $journal | Where-Object { $_.key -ceq $Key })
        if ($step.Count -eq 0) { Stop-Release 'STEP_NOT_EXPECTED' "Beklenen böyle bir elle adım yok: $Key" }
        Write-ReleaseJournal $Context $step[0].releaseId $state 'elle-adim' -Result 'yapıldı' -Data @{ key = $Key; note = $step[0].note; text = $step[0].text }
        return @{ State = $state; Code = ''; Message = "Kaydedildi: $($step[0].text)"; Lines = @() }
    }
    finally { $lock.Dispose() }
}

function Get-ExpectedSteps {
    # Son planın ilk aşamasının bekleyen before adımları ve son yayının bekleyen after kontrolleri.
    param($Context, $Journal)
    $plans = Join-Path $Context.Settings.paths.state 'planlar'
    $last = @($Journal | Where-Object { $_.step -ceq 'plan' } | Select-Object -Last 1)
    $steps = @()
    $hold = (Get-ReleaseState $Journal) -ceq 'NeedsOperator'
    if ($last.Count -gt 0) { $plan = Read-JsonFile (Join-Path $plans "$($last[0].data.planId).json") 'PLAN_REQUIRED'; if (-not $hold -or @(Get-List $plan 'repair').Count -gt 0) { $steps += @(Get-List @($plan.stages)[0] 'before' | ForEach-Object { [pscustomobject]@{ key = $_.key; note = $_.note; text = $_.text; releaseId = $plan.releaseId } }) } }
    # Müdahalede yalnız onarım planının adımı beklenir; yayından sonraki kontroller son başarılı yayınındır.
    $done = @($Journal | Where-Object { $null -ne (Get-Field $_.data 'previous') } | Select-Object -Last 1)
    if (-not $hold -and $done.Count -gt 0 -and (Get-Field $done[0].data 'planId')) { $plan = Read-JsonFile (Join-Path $plans "$($done[0].data.planId).json") 'PLAN_REQUIRED'; foreach ($stage in @($plan.stages)) { $steps += @(Get-List $stage 'after' | ForEach-Object { [pscustomobject]@{ key = $_.key; note = $_.note; text = $_.text; releaseId = $plan.releaseId } }) } }
    return @(Get-PendingSteps $Journal $steps)
}

function Backup-ReleaseCore {
    <# Yayından bağımsız yedek. Site açıkken ya da servisler durdurularak; ikinci yolda her şey sonunda eski hâline döner. #>
    param($Context, [bool]$StopServices)
    $lock = Enter-ReleaseLock $Context
    try {
        $journal = Read-ReleaseJournal $Context
        $state = Get-ReleaseState $journal
        if ($script:RunningStates -ccontains $state) { Stop-Release 'RESUME_REQUIRED' "Önceki yayın yarıda kalmış ($state). Önce Resume-Release çalıştırılır." }
        $id = 'elle-yedek'
        try {
            if (-not $StopServices) { return (New-ReleaseBackup $Context $id 'online') }
            $inventory = @(Get-ServiceInventory $Context $journal)
            $healthy = @($inventory | Where-Object { $null -ne $_.Site } | Where-Object { (Test-ServiceHealth $Context $_).healthy } | ForEach-Object { $_.Name })
            $run = Start-ReleaseRun $Context $journal 'backup' $id $null @() 'Preparing' 'offline' $healthy
            $record = $null; $failure = ''; $message = ''
            try { Close-ExternalEntry $run; Stop-Writers $run; $record = New-ReleaseBackup $Context $id 'offline' }
            catch { $failure = Get-ErrorCode $_; $message = $_.Exception.Message }
            $end = Undo-Preparation $run $failure $message
        }
        catch { Send-ReleaseNotice $Context $id 'yedek alınamadı' @($_.Exception.Message); throw }
        if ($end.Code) { Stop-Release $end.Code $end.Message }
        return $record
    }
    finally { $lock.Dispose() }
}
