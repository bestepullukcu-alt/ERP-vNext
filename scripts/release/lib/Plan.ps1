# Ön denetim ve yayın planı. Canlıda hiçbir şeyi değiştirmez; yalnız plan ve günlük klasörüne yazar.

$script:ConfigFiles = @('web.config', 'appsettings.Production.json')
$script:CertificateWarningDays = 21

function Add-Problem { param($List, [string]$Code, [string]$Message) [void]$List.Add(@{ Code = $Code; Message = $Message }) }

function Get-ServiceInventory {
    # Katalogdaki her servisin sitesi, çalışan sürümü ve kapsam dışı kalma nedeni.
    param($Context, $Journal)
    foreach ($service in $Context.Catalog.services) {
        $entry = Get-Field $Context.Settings.services $service.name
        $site = $null
        if ($entry.site) { $site = & $Context.Sites.GetSite $entry.site }
        $item = @{
            Name = $service.name; Service = $service; Entry = $entry; Site = $site; KnownDown = [bool]$entry.knownDown; Skip = $null
            Probe = Get-ServiceProbe $service; Address = $null; Live = $null; Port = $(if ($null -ne $service.port) { $service.port } else { $entry.port })
        }
        if ($null -eq $site) { $item.Skip = 'sunucuda sitesi yok' }
        else {
            $item.Address = Get-InternalAddress $site $item.Port
            $item.Live = Get-LiveVersion $Context $Journal $service.name $site.path
            if ($entry.knownDown) { $item.Skip = 'ayarda bozuk işaretli (knownDown)' }
        }
        $item
    }
}

function Test-ServiceHealth {
    # Tek yoklama: beklenen ve dönen kod yan yana.
    param($Context, $Item)
    if ($Item.Probe.Kind -eq 'none') { return [ordered]@{ service = $Item.Name; path = 'none'; expected = $null; actual = $null; healthy = $null } }
    $actual = 0
    if ($null -ne $Item.Address) { $actual = [int](& $Context.Probe ($Item.Address.Url + $Item.Probe.Path) $Item.Address.Host) }
    return [ordered]@{ service = $Item.Name; path = $Item.Probe.Path; expected = $Item.Probe.Expected; actual = $actual; healthy = ($actual -eq $Item.Probe.Expected) }
}

function Test-DiskSpace {
    param($Context, [long]$PackageBytes, [long]$DatabaseBytes, $Problems)
    $needs = @{}
    $paths = $Context.Settings.paths
    foreach ($need in @(@{ Path = $paths.releases; Bytes = $PackageBytes }, @{ Path = $paths.backups; Bytes = (Get-BackupNeed $Context $DatabaseBytes) })) {
        $drive = [IO.Path]::GetPathRoot($need.Path).ToUpperInvariant()
        if (-not $needs.ContainsKey($drive)) { $needs[$drive] = [long]$Context.Settings.diskReserve }
        $needs[$drive] += $need.Bytes
    }
    foreach ($drive in $needs.Keys) {
        $free = [long](& $Context.FreeBytes $drive)
        if ($free -lt $needs[$drive]) { Add-Problem $Problems 'DISK_SPACE_LOW' ('{0} sürücüsünde yer yetmiyor: gereken {1:N0} MB, boş {2:N0} MB.' -f $drive, ($needs[$drive] / 1MB), ($free / 1MB)) }
    }
}

function Test-BackupTarget {
    param($Context, $Problems)
    $probe = Join-Path $Context.Settings.paths.backups ('yazma-denemesi-{0}.tmp' -f [Guid]::NewGuid().ToString('N'))
    try {
        Assert-WriteAllowed $Context $probe
        [IO.File]::WriteAllText($probe, 'deneme')
        [IO.File]::Delete($probe)
    }
    catch { Add-Problem $Problems 'BACKUP_TARGET_NOT_WRITABLE' "Yedek klasörüne yazılamıyor: $($Context.Settings.paths.backups)" }
}

function Test-MongoServers {
    # Yedeklenecek her sunucuya bağlanılır ve boyutu ölçülür; hepsinde oplog varsa site açıkken yedek alınabilir.
    param($Context, $Problems)
    $oplog = $true; $bytes = [long]0
    foreach ($server in $Context.Settings.mongoServers) {
        try { $source = & $Context.MongoSource $server } catch { Add-Problem $Problems 'MONGO_UNREACHABLE' $_.Exception.Message; $oplog = $false; continue }
        foreach ($database in $server.databases) { if ($source.Databases -cnotcontains $database) { Add-Problem $Problems 'DATABASE_MISSING' "Yedeklenecek veri tabanı sunucuda yok: $database ($($server.name))" } }
        if (-not $source.HasOplog) { $oplog = $false }
        if ([long]$source.Bytes -le 0) { Add-Problem $Problems 'DATABASE_SIZE_UNKNOWN' "Veri tabanı boyutu ölçülemedi, yedeğe yer yetip yetmeyeceği bilinmiyor: $($server.name)" }
        $bytes += [long]$source.Bytes
    }
    return @{ Oplog = $oplog; Bytes = $bytes }
}

function Test-BackupProtection {
    # Gerçek çalışan verisi olan ortamda: yerel yedek şifreli diskte mi, kim okuyabiliyor — kişi doğrulayıp yazmadan plan çıkmaz.
    param($Context, $Problems)
    $protection = $Context.Settings.backupProtection
    if ($protection.employeeData -and (-not $protection.localBackupEncrypted -or @($protection.readers).Count -eq 0 -or -not $protection.confirmedBy -or -not $protection.confirmedAt)) {
        Add-Problem $Problems 'BACKUP_PROTECTION_NOT_CONFIRMED' 'Bu ortamda çalışan verisi var: yerel yedeğin şifreli olduğu, kimlerin okuyabildiği ve kimin doğruladığı ayara (backupProtection) yazılmamış.'
    }
}

function Test-Runtime {
    param($Context, [string]$Runtime, $Problems)
    if (@(& $Context.Runtimes | Where-Object { "$_".StartsWith("$Runtime.", [StringComparison]::OrdinalIgnoreCase) }).Count -eq 0) { Add-Problem $Problems 'RUNTIME_MISSING' "Çalışma zamanı kurulu değil: $Runtime" }
}

function Test-ExternalCertificates {
    param($Context, $Inventory, $Problems, $Warnings)
    $now = & $Context.Now
    foreach ($item in $Inventory) {
        if ($null -eq $item.Site -or -not $item.Service.externalEntry) { continue }
        foreach ($binding in @($item.Site.bindings | Where-Object { $_.external -and $_.protocol -eq 'https' })) {
            $end = & $Context.Sites.CertificateEnd $binding
            if ($null -eq $end) { Add-Problem $Problems 'CERTIFICATE_UNREADABLE' "Dış sertifika okunamadı: $($item.Name)"; continue }
            if ($end -le $now) { Add-Problem $Problems 'CERTIFICATE_EXPIRED' ('Dış sertifikanın süresi {0:yyyy-MM-dd} tarihinde bitmiş: {1}' -f $end, $item.Name) }
            elseif (($end - $now).TotalDays -lt $script:CertificateWarningDays) { [void]$Warnings.Add(('Dış sertifikanın bitmesine {0} gün kaldı: {1}' -f [int][Math]::Floor(($end - $now).TotalDays), $item.Name)) }
        }
    }
}

function Test-TemporaryPath {
    param([string]$Path)
    foreach ($root in @([IO.Path]::GetTempPath(), (Join-Path $env:windir 'Temp'))) { if ([Diten.Release.PathTools]::IsSameOrInside($Path, [Diten.Release.PathTools]::FinalPath($root))) { return $true } }
    return (Test-Match $Path '\\AppData\\Local\\Temp(\\|$)')
}

function Test-DocumentRoots {
    # Belge kökü açıkça yazılı, geçici klasörün dışında ve yedeklenen kökle aynı olmalı (AC-50).
    param($Context, $Inventory, $Problems)
    foreach ($item in $Inventory) {
        $setting = $item.Service.documentRootSetting
        if (-not $setting -or $null -eq $item.Site) { continue }
        $configured = Get-ConfigValue $Context $item.Name $setting
        if (-not $configured -or -not "$configured".Trim()) { Add-Problem $Problems 'DOCUMENT_ROOT_NOT_SET' "Belge kökü ayarı yazılı değil: $($item.Name) · $setting"; continue }
        $real = [Diten.Release.PathTools]::FinalPath("$configured".Trim())
        if (& $Context.IsTemporaryPath $real) { Add-Problem $Problems 'DOCUMENT_ROOT_TEMPORARY' "Belge kökü geçici klasörde: $($item.Name)" }
        $saved = @($Context.Settings.documentRoots | Where-Object { $_.service -ceq $item.Name } | ForEach-Object { [Diten.Release.PathTools]::FinalPath($_.path) })
        if (@($saved | Where-Object { $_ -ieq $real }).Count -eq 0) { Add-Problem $Problems 'DOCUMENT_ROOT_NOT_BACKED_UP' "Belge kökü yedek ayarındaki kökle aynı değil: $($item.Name)" }
    }
}

function Test-ExternalEntry {
    <# Bakımda dış giriş bakım sitesine geçer; Web ve Gateway'in yalnız sunucuya açık bir adresi yoksa bakımda yoklanamaz.
       Bakım sitesi şimdiden 503 vermelidir. #>
    param($Context, $Inventory, $Problems)
    $outside = @($Inventory | Where-Object { $null -ne $_.Site -and $_.Service.externalEntry })
    if ($outside.Count -eq 0) { return }
    foreach ($item in $outside) { if (@($item.Site.bindings | Where-Object { $_.protocol -ceq 'http' -and -not $_.external }).Count -eq 0) { Add-Problem $Problems 'INTERNAL_BINDING_MISSING' "Sitenin 127.0.0.1 bağlantısı yok; bakımda yoklanamaz: $($item.Name)" } }
    $site = & $Context.Sites.GetSite $Context.Settings.maintenanceSite
    $address = if ($null -ne $site) { Get-InternalAddress $site 0 } else { $null }
    $code = if ($null -ne $address) { [int](& $Context.Probe "$($address.Url)/" $address.Host) } else { 0 }
    if ($code -ne 503) { Add-Problem $Problems 'MAINTENANCE_SITE_MISSING' "Bakım sitesi yok ya da 503 vermiyor (dönen $code): $($Context.Settings.maintenanceSite)" }
}

function Test-ServiceFolders {
    <# Sunucunun kendi dosyaları: ayar klasöründeki dosya, çalışan klasördekiyle aynı olmalı (aynı değilse yeni sürüm eski
       ayarla açılırdı); yüklenen dosyalar kalıcı klasörde olmalı (değilse yeni sürüm onları görmezdi). #>
    param($Context, $Item, $Problems, [switch]$Repair)
    $config = Join-Path $Context.Settings.paths.config $Item.Name
    if (-not (Test-Path -LiteralPath (Join-Path $config 'web.config'))) { Add-Problem $Problems 'CONFIG_MISSING' "Ayar klasöründe web.config yok: $($Item.Name)" }
    foreach ($name in $script:ConfigFiles) {
        $live = Join-Path $Item.Site.path $name
        $kept = Join-Path $config $name
        if (-not (Test-Path -LiteralPath $live)) { continue }
        if (-not (Test-Path -LiteralPath $kept) -or (Get-FileSha256 $live) -cne (Get-FileSha256 $kept)) { Add-Problem $Problems 'CONFIG_DRIFT' "Çalışan $name ile ayar klasöründeki aynı değil: $($Item.Name)" }
    }
    foreach ($name in @('Data\uploads', 'logs')) {
        $kept = Join-Path $Item.Entry.persistentRoot $name
        if (-not (Test-Path -LiteralPath $kept -PathType Container)) { Add-Problem $Problems 'PERSISTENT_FOLDER_MISSING' "Kalıcı klasör yok: $kept"; continue }
        $live = Join-Path $Item.Site.path $name
        if ($name -ne 'logs' -and (Test-Path -LiteralPath $live) -and [Diten.Release.PathTools]::FinalPath($live) -ine [Diten.Release.PathTools]::FinalPath($kept)) { Add-Problem $Problems 'PERSISTENT_DATA_ELSEWHERE' "Yüklenen dosyalar kalıcı klasörde değil: $live" }
    }
    if (-not $Repair -and -not (Test-Path -LiteralPath (Join-Path $Item.Site.path (Get-ServiceAssembly $Item.Service)))) { Add-Problem $Problems 'LIVE_ASSEMBLY_NOT_FOUND' "Çalışan klasörde $(Get-ServiceAssembly $Item.Service) yok: $($Item.Name)" }
    if (@($Item.Site.sharedWith).Count -gt 0) { Add-Problem $Problems 'POOL_SHARED' "Uygulama havuzu başka siteyle ortak: $($Item.Name) + $($Item.Site.sharedWith -join ', ')" }
}

function Get-PlanInputSha {
    # Planın dayandığı her şey: bildirim, ayar dosyası, servis ayar dosyaları ve çalışan sürümler.
    param($Context, [string]$PackageFolder, $Inventory)
    $lines = @((Get-FileSha256 (Join-Path $PackageFolder $script:ManifestName)), (Get-FileSha256 $Context.SettingsPath))
    foreach ($item in $Inventory) {
        if ($null -eq $item.Site) { $lines += "$($item.Name) yok"; continue }
        $lines += "$($item.Name) $($item.Live.Path.ToLowerInvariant()) $($item.Live.Commit)"
        foreach ($name in $script:ConfigFiles) {
            $path = Join-Path (Join-Path $Context.Settings.paths.config $item.Name) $name
            if (Test-Path -LiteralPath $path) { $lines += "$($item.Name) $name $(Get-FileSha256 $path)" }
        }
    }
    return (Get-TextSha256 ($lines -join "`n"))
}

function Get-ReleaseAssessment {
    <# Ön denetim. Plan çıkarken ve yayın başlarken AYNI denetim koşar; bir koşul tutmazsa kendi koduyla durur.
       -ExpectedInputSha: planın girdisi; değişmişse öteki denetimlere bakılmadan PLAN_STALE. #>
    param($Context, $Journal, [string]$PackageFolder, [string[]]$Services, [string]$ExpectedInputSha = '', [string[]]$Repair = @())
    $state = Get-ReleaseState $Journal
    if ($state -ceq 'NeedsOperator' -and $Repair.Count -eq 0) { Stop-Release 'NEEDS_OPERATOR' 'Müdahale bekleniyor: önce Clear-ReleaseHold ya da onarım planı.' }
    if ($script:RunningStates -contains $state) { Stop-Release 'RESUME_REQUIRED' "Önceki yayın yarıda kalmış ($state). Önce Resume-Release çalıştırılır." }
    Assert-ToolFolders $Context
    $manifest = Assert-PackageVerified $Context $PackageFolder
    $problems = New-Object System.Collections.ArrayList
    $warnings = New-Object System.Collections.ArrayList
    if (@($Services).Count -eq 0) { Stop-Release 'NOTHING_TO_RELEASE' 'Servis seçilmedi.' }
    foreach ($name in $Services) { [void](Get-CatalogService $Context.Catalog $name) }
    if (@($Services | Select-Object -Unique).Count -ne @($Services).Count) { Stop-Release 'DUPLICATE_SERVICE' 'Aynı servis iki kez seçildi.' }

    $inventory = @(Get-ServiceInventory $Context $Journal)
    # Onarımda seçilen servis, bozuk işaretli de olsa kapsamdadır (AC-59).
    foreach ($item in $inventory) { if ($item.KnownDown -and $null -ne $item.Site -and $Repair -ccontains $item.Name) { $item.Skip = $null } }
    if ($ExpectedInputSha -and (Get-PlanInputSha $Context $PackageFolder $inventory) -cne $ExpectedInputSha) { Stop-Release 'PLAN_STALE' 'Plan çıktıktan sonra paket, ayar ya da çalışan sürüm değişmiş; yeniden plan çıkarılır.' }
    $skipped = @($inventory | Where-Object { $_.Skip } | ForEach-Object { [ordered]@{ service = $_.Name; reason = $_.Skip; selected = ($Services -ccontains $_.Name) } })
    $scope = @($inventory | Where-Object { $Services -ccontains $_.Name -and -not $_.Skip })
    if ($scope.Count -eq 0) { Stop-Release 'NOTHING_TO_RELEASE' ('Seçilen servislerin hepsi kapsam dışı: ' + (@($skipped | Where-Object { $_.selected } | ForEach-Object { "$($_.service) ($($_.reason))" }) -join ', ')) }

    $unpacked = [long]0
    # Paketin içerdiği commit'ler; başlangıç notu yoksa geçmiş boştur ve karşılaştırılamaz.
    $known = @($manifest.commit) + @(if ($manifest.historyStart) { $manifest.historyStart }) + @(Get-List $manifest 'history' | ForEach-Object { $_.commit })
    foreach ($item in $scope) {
        $packed = @($manifest.services | Where-Object { $_.name -ceq $item.Name })
        if ($packed.Count -ne 1) { Stop-Release 'PACKAGE_INVALID' "Pakette servis yok: $($item.Name)" }
        $zip = Join-Path $PackageFolder $packed[0].zip
        if (-not (Test-Path -LiteralPath $zip) -or (Get-FileSha256 $zip) -cne $packed[0].sha256) { Stop-Release 'PACKAGE_INVALID' "Servis paketi eksik ya da özeti tutmuyor: $($packed[0].zip)" }
        $unpacked += [long]$packed[0].unpackedBytes
        # Eski sürüme paketle dönülmez; o yol Undo-Release'tir (AC-11).
        if ([int]$manifest.runNumber -lt $item.Live.RunNumber) { Add-Problem $problems 'PACKAGE_OLDER' "Paket çalışan sürümden eski: $($item.Name) çalışan $($item.Live.RunNumber), paket $($manifest.runNumber)" }
        # Koşu numarası büyük olsa da commit eski olabilir (yeni commit'in denetimleri sonradan kızarırsa paket öncekinden çıkar).
        elseif ($item.Live.RunNumber -gt 0 -and $item.Live.Commit -cne 'unknown' -and $known.Count -gt 1 -and $known -cnotcontains $item.Live.Commit) { Add-Problem $problems 'PACKAGE_OLDER' "Çalışan commit paketin geçmişinde yok; paket daha eski: $($item.Name) çalışan $($item.Live.Commit.Substring(0, 9)), paket $($manifest.commit.Substring(0, 9))" }
        Test-ServiceFolders $Context $item $problems -Repair:($Repair -ccontains $item.Name)
    }
    # Yedek bütün servislerin yüklenen dosyalarını alır; kapsam dışı birinin eksik klasörü de yedeği başarısız ederdi.
    foreach ($source in (Get-DocumentSources $Context)) { if (@($scope | Where-Object { $_.Name -ceq $source.Service }).Count -eq 0 -and -not (Test-Path -LiteralPath $source.Path -PathType Container)) { Add-Problem $problems 'PERSISTENT_FOLDER_MISSING' "Yedeklenecek klasör yok: $($source.Service) · $($source.Path)" } }
    $mongo = Test-MongoServers $Context $problems; $oplog = $mongo.Oplog
    Test-DiskSpace $Context $unpacked $mongo.Bytes $problems
    Test-BackupTarget $Context $problems
    Test-BackupProtection $Context $problems
    Test-Runtime $Context $manifest.runtime $problems
    Test-ExternalCertificates $Context $inventory $problems $warnings
    Test-DocumentRoots $Context $inventory $problems
    Test-ExternalEntry $Context $inventory $problems

    $health = foreach ($item in $inventory) {
        if ($null -eq $item.Site) { continue }
        $result = Test-ServiceHealth $Context $item
        $result
        if ($result.healthy -eq $false) {
            $text = "$($item.Name): $($result.path) beklenen $($result.expected), dönen $($result.actual)"
            if ($Repair -ccontains $item.Name) { [void]$warnings.Add("Onarılacak servis şu an sağlıksız: $text") }
            elseif (@($scope | Where-Object { $_.Name -ceq $item.Name }).Count -gt 0) { Add-Problem $problems 'SERVICE_UNHEALTHY' "Kapsamdaki servis sağlıksız: $text" }
            else { [void]$warnings.Add("Kapsam dışı servis sağlıksız: $text") }
        }
        if ($result.path -eq 'none') { [void]$warnings.Add("Sağlığı ölçülemiyor (yoklama yolu yok): $($item.Name)") }
    }
    $unknown = @(Get-UnknownMongoClients $Context $inventory)
    foreach ($name in $unknown) { [void]$warnings.Add("Veri tabanına katalogda olmayan bir uygulama bağlı: $name") }
    $live = @{}
    foreach ($item in $inventory) { $live[$item.Name] = if ($null -ne $item.Live) { $item.Live.Commit } else { 'unknown' } }
    $names = @($scope | ForEach-Object { $_.Name })
    $analysis = Get-NoteAnalysis $Context.Catalog $manifest $names $live
    foreach ($problem in $analysis.Problems) { [void]$problems.Add($problem) }
    Test-RequiredSettings $Context $analysis.Notes $names $problems
    foreach ($line in $analysis.Information) { [void]$warnings.Add($line) }
    if ($problems.Count -gt 0) { Stop-Release $problems[0].Code (@($problems | ForEach-Object { "[$($_.Code)] $($_.Message)" }) -join "`n") }

    $now = & $Context.Now
    $plan = [ordered]@{
        schema = 1; planId = ('{0}__{1}' -f $manifest.releaseId, $now.ToString('yyyyMMddHHmmss')); releaseId = $manifest.releaseId; commit = $manifest.commit
        services = @($scope | ForEach-Object { [ordered]@{ name = $_.Name; site = $_.Entry.site; from = $_.Live.Path; fromCommit = $_.Live.Commit } })
        stages = $analysis.Stages; rollback = $analysis.Rollback; rollbackReason = $analysis.Reasons; notes = @($analysis.Notes | ForEach-Object { $_.Id })
        # Oplog varsa ve yayın safe ise site açıkken; değilse yazan servisler durduktan sonra (AC-54).
        backupMode = $(if ($oplog -and $analysis.Rollback -ceq 'safe') { 'online' } else { 'offline' }); unknownClients = $unknown; backupProtection = $Context.Settings.backupProtection
        skipped = $skipped; repair = @($Repair); repairBy = $(if ($Repair.Count -gt 0) { $Context.Operator } else { $null }); health = @($health); warnings = @($warnings)
        package = $PackageFolder; inputSha256 = Get-PlanInputSha $Context $PackageFolder $inventory
        createdAt = $now.ToString('yyyy-MM-ddTHH:mm:ssZ'); expiresAt = $now.AddHours(24).ToString('yyyy-MM-ddTHH:mm:ssZ')
    }
    $plan.steps = Get-PlanSteps $plan
    return @{ Plan = $plan; Manifest = $manifest; Scope = $scope }
}

function New-ReleasePlanCore {
    param($Context, [string]$PackageFolder, [string[]]$Services, [switch]$Repair)
    $lock = Enter-ReleaseLock $Context
    try {
        Assert-NotStopped $Context
        Assert-ToolVerified $Context
        # Onarımı yalnız kısayol grubundaki kişi, kendi adıyla başlatır.
        if ($Repair -and -not $Context.Operator) { Stop-Release 'NOT_OPERATOR' 'Onarım planını kısayol grubundaki kişi ister.' }
        $journal = Read-ReleaseJournal $Context
        $plan = (Get-ReleaseAssessment $Context $journal $PackageFolder $Services -Repair @(if ($Repair) { $Services })).Plan
        $folder = Join-Path $Context.Settings.paths.state 'planlar'
        New-ToolFolder $Context $folder
        $path = Join-Path $folder "$($plan.planId).json"
        Write-ToolJson $Context $path $plan
        Write-ReleaseJournal $Context $plan.releaseId (Get-ReleaseState $journal) 'plan' -Result 'plan yazıldı' -Data @{ planId = $plan.planId; sha256 = Get-FileSha256 $path }
        return @{ Plan = $plan; Path = $path }
    }
    finally { $lock.Dispose() }
}

function Get-PlanSteps {
    param($Plan)
    $names = @($Plan.services | ForEach-Object { $_.name })
    $steps = @('1 Kilit alınır, planın güncel olduğu yeniden denetlenir.', '2 Ön denetim yeniden koşar.')
    $steps += "3 Hazırlık: yeni sürüm ayrı klasöre açılır, ayar dosyaları kopyalanır, yüklenen dosyalar ve logs bağlanır ($($names -join ', '))."
    $maintenance = '5 Bakım: dış giriş bakım sayfasına çevrilir.'
    if ($Plan.backupMode -eq 'online') { $steps += '4 Yedek: siteler açıkken alınır.', $maintenance }
    else { $steps += $maintenance, '4 Yedek: veri tabanına yazan bütün servisler durur, yedek alınır, kapsam dışı servisler eski sürümle açılır.' }
    foreach ($stage in $Plan.stages) {
        foreach ($before in @($stage.before)) { $steps += "6 Elle adım (aşama $($stage.no)), bildirme kodu $($before.key): $($before.text)" }
        foreach ($name in $stage.services) { $steps += "6 Geçiş (aşama $($stage.no)) ${name}: havuz durur, süreç biter, yol çevrilir, başlar, yoklanır." }
        if (-not $stage.interimOk) { $steps += "6 Aşama $($stage.no) ile sonraki aşama tek geçiştir; dış giriş arada açılmaz." }
    }
    foreach ($stage in $Plan.stages) { foreach ($after in @($stage.after)) { $steps += "7 Yayından sonra kontrol: $($after.text)" } }
    $steps += '7 Bitiş: hepsi son kez yoklanır, dış giriş geri konur, bildirim gider.'
    $steps += $(if ($Plan.rollback -eq 'safe') { '8 Sorun olursa: çevrilen bütün siteler ters sırayla eski sürüme döner.' } else { '8 Sorun olursa: yeni sürüm başlamadıysa eski sürüme dönülür; başladıysa dış giriş kapalı kalır ve müdahale istenir.' })
    return @($steps)
}

function Format-ReleasePlan {
    param($Plan)
    $lines = @("Yayın planı: $($Plan.planId)", "Commit: $($Plan.commit)")
    $lines += "Servisler: $(@($Plan.services | ForEach-Object { $_.name }) -join ', ')"
    if (@($Plan.repair).Count -gt 0) { $lines += "ONARIM: $(@($Plan.repair) -join ', ') · isteyen: $($Plan.repairBy)" }
    $lines += "Geri dönüş: $(if ($Plan.rollback -eq 'safe') { 'kendiliğinden (safe)' } else { 'yeni sürüm başladıktan sonra kendiliğinden dönmez (unsafe)' })"
    foreach ($reason in @($Plan.rollbackReason)) { $lines += "  - $reason" }
    $lines += "Yedek: $(if ($Plan.backupMode -eq 'online') { 'site açıkken' } else { 'servisler durdurulduktan sonra' })"
    foreach ($skip in @($Plan.skipped)) { $lines += "Kapsam dışı: $($skip.service) — $($skip.reason)" }
    foreach ($row in @($Plan.health)) { $lines += "Yoklama: $($row.service) $($row.path) beklenen $($row.expected) dönen $($row.actual)" }
    foreach ($warning in @($Plan.warnings)) { $lines += "UYARI: $warning" }
    $lines += @($Plan.steps)
    $lines += "Geçerlilik: $($Plan.expiresAt) (UTC)"
    return $lines
}
