# DL-1: katalog, paketleme, ön denetim, plan, kilit, korunan yol, maskeleme.

function New-Plan { param($Server, [string[]]$Services = @('crm'), $Package = $null) if (-not $Package) { $Package = New-TestPackage $Server }; return New-ReleasePlanCore (New-TestContext $Server) $Package $Services }

# ---------------------------------------------------------------- dosya biçimi

Test 'KODLAMA betiklerin hepsi UTF-8 (BOM) — Windows PowerShell 5.1 Türkçe harfi ancak böyle doğru okur' {
    foreach ($file in (Get-ChildItem -LiteralPath $script:ToolRoot -Recurse | Where-Object { $_.Extension -in '.ps1', '.psm1' })) {
        $bytes = [IO.File]::ReadAllBytes($file.FullName)
        Assert-True ($bytes.Length -gt 3 -and $bytes[0] -eq 0xEF -and $bytes[1] -eq 0xBB -and $bytes[2] -eq 0xBF) "BOM yok: $($file.Name)"
        $errors = $null; $tokens = $null
        [void][Management.Automation.Language.Parser]::ParseFile($file.FullName, [ref]$tokens, [ref]$errors)
        Assert-Equal 0 @($errors).Count "$($file.Name) sözdizimi:"
    }
}

Test 'KODLAMA Türkçe harf plan ve günlükten aynen geri okunur' {
    $server = New-TestServer
    $context = New-TestContext $server
    Write-ReleaseJournal $context 'x' 'Idle' 'deneme' -Result 'ığüşöç İĞÜŞÖÇ'
    Assert-Equal 'ığüşöç İĞÜŞÖÇ' (Read-ReleaseJournal $context)[0].result
    $plan = New-Plan $server
    Assert-True ((Read-JsonFile $plan.Path).steps[0].Contains('güncel olduğu')) 'plan dosyasında Türkçe bozuk'
}

# ---------------------------------------------------------------- AC-1 paket

Test 'AC-1 paket yalnız katalogdaki servisleri içerir; sunucunun dosyaları pakette yoktur' {
    $server = New-TestServer
    $published = New-TestFolder
    foreach ($service in (Read-ServiceCatalog).services) { New-TestApplication (Join-Path $published $service.name) (Get-ServiceAssembly $service) 'yeni' }
    foreach ($name in @('web.config', 'WEB.CONFIG.txt', 'appsettings.Production.json', 'appsettings.json', 'Data\uploads\a.txt', 'data\b.txt', 'logs\c.log', 'alt\web.config', 'wwwroot\logs\d.txt', 'wwwroot\Data\e.js')) { Write-TestFile (Join-Path $published "crm\$name") 'x' }
    $output = Join-Path $server.Root 'paketler\p1'
    $manifest = New-ReleasePackageCore (Read-ServiceCatalog) $published $output ('b' * 40) 7 $server.Clock
    Assert-Equal '20270105-7-bbbbbbbbb' $manifest.releaseId
    Assert-Equal ('b' * 40) $manifest.commit
    $zip = [IO.Compression.ZipFile]::OpenRead((Join-Path $output 'crm.zip'))
    try { $names = @($zip.Entries | ForEach-Object { $_.FullName }) } finally { $zip.Dispose() }
    Assert-Equal 'appsettings.json,Diten.CrmService.Api.dll,surum.txt,WEB.CONFIG.txt,wwwroot/Data/e.js,wwwroot/logs/d.txt' (($names | Sort-Object) -join ',')
    $listed = @($manifest.files | Where-Object { $_.service -eq 'crm' })
    Assert-Equal $names.Count $listed.Count 'bildirimdeki dosya sayısı'
    foreach ($file in $listed) { Assert-Equal (Get-FileSha256 (Join-Path $published "crm\$($file.path)")) $file.sha256 $file.path }
    Assert-Equal (Read-ServiceCatalog).services.Count $manifest.services.Count
    [void](Read-ReleaseManifest $output)
}

Test 'AC-1 yayımlanmaz yazılan proje pakete girmez: bir servisin derleme çıktısında bulunursa paket çıkmaz' {
    $catalog = Read-ServiceCatalog; $published = New-TestFolder; $output = New-TestFolder
    foreach ($service in $catalog.services) { New-TestApplication (Join-Path $published $service.name) (Get-ServiceAssembly $service) 'yeni' }
    $manifest = New-ReleasePackageCore $catalog $published "$output\p0" ('b' * 40) 7 ([DateTime]::UtcNow)
    Assert-True (@(Get-List $catalog 'notPublished').Count -gt 0) 'kayıt yok, deneme bir şey ölçmez'
    foreach ($item in $catalog.notPublished) {
        $name = [IO.Path]::GetFileNameWithoutExtension($item.project)
        Assert-Equal 0 @(@($manifest.services | ForEach-Object { $_.assembly }) + @($manifest.files | ForEach-Object { $_.path }) | Where-Object { $_ -match [regex]::Escape($name) }).Count $name
        foreach ($file in "platform\$name.dll", "web\ic\$name.exe") {
            Write-TestFile "$published\$file" 'x'
            Assert-Stops 'NOT_PUBLISHED_PROJECT' { New-ReleasePackageCore $catalog $published "$output\$([Guid]::NewGuid())" ('b' * 40) 7 ([DateTime]::UtcNow) } $name
            [IO.File]::Delete("$published\$file")
        }
    }
}

Test 'AC-1 katalogda olmayan klasör ve eksik derleme paketi durdurur' {
    $published = New-TestFolder
    foreach ($service in (Read-ServiceCatalog).services) { New-TestApplication (Join-Path $published $service.name) (Get-ServiceAssembly $service) 'yeni' }
    New-TestApplication (Join-Path $published 'yabanci') 'x.dll' 'yeni'
    Assert-Stops 'UNKNOWN_SERVICE' { New-ReleasePackageCore (Read-ServiceCatalog) $published (Join-Path $published '..\c1') ('b' * 40) 7 ([DateTime]::UtcNow) }
    [IO.Directory]::Delete((Join-Path $published 'yabanci'), $true)
    [IO.Directory]::Delete((Join-Path $published 'web'), $true)
    Assert-Stops 'PUBLISH_MISSING' { New-ReleasePackageCore (Read-ServiceCatalog) $published (Join-Path $published '..\c2') ('b' * 40) 7 ([DateTime]::UtcNow) }
}

# ---------------------------------------------------------------- AC-2 / AC-3 / AC-58 plan

Test 'AC-2 plan bütün adımları yazar; sunucuda plan ve günlük klasöründen başka hiçbir şey değişmez' {
    $server = New-TestServer
    $package = New-TestPackage $server
    $sites = ConvertTo-Json $server.Sites -Depth 6
    $before = Get-FolderSnapshot $server.Root @('durum')
    $result = New-Plan $server @('crm') $package
    Assert-Equal $before (Get-FolderSnapshot $server.Root @('durum')) 'sunucu klasörü değişti:'
    Assert-Equal $sites (ConvertTo-Json $server.Sites -Depth 6) 'site ayarı değişti:'
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -notlike 'GET *' }).Count 'siteye dokunuldu:'
    $plan = Read-JsonFile $result.Path
    foreach ($number in 1..8) { Assert-True (@($plan.steps | Where-Object { $_.StartsWith("$number ") }).Count -gt 0) "adım yok: $number" }
    Assert-Equal 'crm' $plan.services[0].name
    Assert-Equal 'unsafe' $plan.rollback 'notsuz sürüm:'
    Assert-Equal 'offline' $plan.backupMode
    Assert-Equal ([DateTime]::new(2027, 1, 6, 19, 10, 0).ToString('yyyy-MM-ddTHH:mm:ssZ')) $plan.expiresAt '24 saat:'
    Assert-True ($plan.inputSha256 -match '^[0-9a-f]{64}$')
}

Test 'AC-3 yer yetmiyorsa plan çıkmaz: açılmış paket + son yedek × 1,2 + yeni belgeler + ayrılan pay' {
    $server = New-TestServer; $server.DatabaseBytes = 5000
    $package = New-TestPackage $server
    $unpacked = [long]@((Read-ReleaseManifest $package).services | Where-Object { $_.name -eq 'crm' })[0].unpackedBytes
    Write-TestFile "$($server.Root)\yedekler\y__20270101000000\yedek.json" '{ "takenAt": "2027-01-01T00:00:00Z", "databaseBytes": 1000 }'
    Write-TestFile "$($server.Root)\yedekler\y__20270102000000\yedek.json" '{ "takenAt": "2027-01-02T00:00:00Z", "databaseBytes": 50000 }'
    $documents = (New-Object IO.FileInfo("$($server.Root)\kalici\crm\Data\uploads\yuklenen.txt")).Length
    $server.FreeBytes = 1GB + $unpacked + $documents + 60000 - 1
    Assert-Stops 'DISK_SPACE_LOW' { New-Plan $server @('crm') $package }
    $server.FreeBytes = 1GB + $unpacked + $documents + 60000
    [void](New-Plan $server @('crm') $package)
}

Test 'AC-3 yedek yeri yazılamıyorsa plan çıkmaz' {
    $server = New-TestServer
    [IO.Directory]::Delete("$($server.Root)\yedekler")
    Assert-Stops 'BACKUP_TARGET_NOT_WRITABLE' { New-Plan $server }
}

Test 'AC-3 çalışma zamanı eksikse plan çıkmaz' {
    $server = New-TestServer
    $server.Runtimes = @('Microsoft.AspNetCore.App 9.0.1 [C:\x]', 'Microsoft.NETCore.App 8.0.11 [C:\x]')
    Assert-Stops 'RUNTIME_MISSING' { New-Plan $server }
}

Test 'AC-3 kapsamdaki servis sağlıksızsa plan çıkmaz; gerçek HTTP yoklamasıyla' {
    $server = New-TestServer @('crm', 'mdm') -Real
    $package = New-TestPackage $server
    [void](New-Plan $server @('crm') $package)
    Write-TestFile "$($server.Root)\canli\crm\yol.txt" '/health 503'
    Assert-Stops 'SERVICE_UNHEALTHY' { New-Plan $server @('crm') $package } 'beklenen 200, dönen 503'
    $server.Sites['Ornek-crm'].process.Kill()
    [void]$server.Sites['Ornek-crm'].process.WaitForExit(5000)
    Assert-Stops 'SERVICE_UNHEALTHY' { New-Plan $server @('crm') $package } 'dönen 0'
}

Test 'AC-3 ayar alanı eksikse, boşsa ya da tanınmıyorsa plan çıkmaz' {
    $server = New-TestServer
    foreach ($case in @(
            { param($s) $s.Remove('diskReserve') }, { param($s) $s.paths.Remove('backups') }, { param($s) $s.paths.releases = '' }, { param($s) $s.services.Remove('mdm') },
            { param($s) $s.services.crm.Remove('knownDown') }, { param($s) $s.services.crm.persistentRoot = $null }, { param($s) $s.fazla = 1 }, { param($s) $s.window.gun = 'cuma' },
            { param($s) $s.services.yabanci = $s.services.crm }, { param($s) $s.mongoServers[0].Remove('writers') }, { param($s) $s.allowAuto = 'evet' }, { param($s) $s.services.crm.liveCommit = 'abc' },
            { param($s) $s.timeZone = 'Yok/Boyle' }, { param($s) $s.keepVersions = 1 }, { param($s) $s.mongoServers = @() })) {
        $fresh = New-TestServer
        & $case $fresh.SettingsObject
        Save-TestSettings $fresh
        Assert-Stops 'SETTINGS_INVALID' { New-TestContext $fresh }
    }
    Save-TestSettings $server
    [void](New-TestContext $server)
}

Test 'AC-58 sitesi olmayan ve knownDown servis kapsam dışı kalır, adıyla yazar; işaretsiz sağlıksız servis kapsam dışındaysa yalnız uyarır' {
    $server = New-TestServer @('crm', 'mdm', 'hcm')
    $server.SettingsObject.services.mdm.knownDown = $true
    Save-TestSettings $server
    $server.Health = @{ ':5059' = 500; ':5060' = 500 }
    $package = New-TestPackage $server
    $plan = (New-Plan $server @('crm', 'mdm', 'web') $package).Plan
    Assert-Equal 'crm' (@($plan.services | ForEach-Object { $_.name }) -join ',')
    $skips = @{}; foreach ($skip in $plan.skipped) { $skips[$skip.service] = $skip }
    Assert-True ($skips.mdm.reason -like '*knownDown*' -and $skips.mdm.selected) 'knownDown yazılmamış'
    Assert-True ($skips.web.reason -like '*sitesi yok*' -and $skips.web.selected) 'sitesi olmayan yazılmamış'
    $text = (Format-ReleasePlan $plan) -join "`n"
    Assert-True ($text.Contains('Kapsam dışı: mdm') -and $text.Contains('Kapsam dışı: web')) 'ekranda yok'
    Assert-True ($text.Contains('Kapsam dışı servis sağlıksız: hcm')) 'hcm uyarısı yok'
    Assert-Stops 'SERVICE_UNHEALTHY' { New-Plan $server @('hcm') $package }
    Assert-Stops 'NOTHING_TO_RELEASE' { New-Plan $server @('mdm') $package } 'knownDown'
}

Test 'PLAN tanınmayan ve yinelenen servis, bozuk zip ve kayan ayar dosyası planı durdurur' {
    $server = New-TestServer @('crm', 'mdm')
    $package = New-TestPackage $server
    Assert-Stops 'UNKNOWN_SERVICE' { New-Plan $server @('crmm') $package }
    Assert-Stops 'DUPLICATE_SERVICE' { New-Plan $server @('crm', 'crm') $package }
    Write-TestFile "$($server.Root)\canli\crm\web.config" '<configuration>elle değişti</configuration>'
    Assert-Stops 'CONFIG_DRIFT' { New-Plan $server @('crm') $package }
    Write-TestFile "$($server.Root)\canli\mdm\Data\uploads\yeni.txt" 'x'
    Assert-Stops 'PERSISTENT_DATA_ELSEWHERE' { New-Plan $server @('mdm') $package }
    [IO.Directory]::Delete("$($server.Root)\canli\mdm\Data", $true)
    [void](New-Plan $server @('mdm') $package)
    $bytes = [IO.File]::ReadAllBytes("$package\mdm.zip"); $bytes[100] = $bytes[100] -bxor 1; [IO.File]::WriteAllBytes("$package\mdm.zip", $bytes)
    Assert-Stops 'PACKAGE_INVALID' { New-Plan $server @('mdm') $package }
}

# ---------------------------------------------------------------- AC-4 korunan yol

Test 'AC-4 korunan yola yazma, taşıma ve silme reddedilir; dolaşma yolları da' {
    $server = New-TestServer
    $root = $server.Root
    $server.SettingsObject.protectedPaths = @("$root\surumler\korunan")
    Save-TestSettings $server
    [void][IO.Directory]::CreateDirectory("$root\surumler\korunan\Alt Klasor")
    Write-TestFile "$root\surumler\korunan\deger.txt" 'x'
    $context = New-TestContext $server
    New-Junction "$root\surumler\baglanti" "$root\surumler\korunan"
    New-Junction "$root\surumler\ust" "$root\surumler"
    $short = (New-Object -ComObject Scripting.FileSystemObject).GetFolder("$root\surumler\korunan\Alt Klasor").ShortPath
    $paths = @("$root\surumler\korunan\a.txt", "$root\surumler\korunan", "$root\surumler\KORUNAN\a.txt", "$root\surumler\x\..\korunan\a.txt", "$root\surumler\baglanti\a.txt", "$root\surumler\ust\korunan\yeni\a.txt", "$root/surumler/korunan/a.txt", "$short\a.txt",
        "$root\ayarlar\crm\web.config", "$root\ayarlar\crm\appsettings.Production.json", "$root\gizli\a", "$root\belgeler\a", "$root\kalici\crm\Data\uploads\a", "$root\kalici\crm\logs\a")
    foreach ($path in $paths) { Assert-Stops 'PROTECTED_PATH' { Assert-WriteAllowed $context $path }; Assert-Stops 'PROTECTED_PATH' { Assert-WriteAllowed $context $path -Remove } }
    # Korunan yolu içinde taşıyan üst klasör silinemez.
    Assert-Stops 'PROTECTED_PATH' { Remove-ToolFolder $context "$root\surumler" }
    foreach ($path in @("$root\canli\crm\a.txt", 'C:\Windows\a.txt', "\\?\$root\surumler\a.txt", "\\localhost\c$\a.txt", 'surumler\a.txt', "$root\surumler\a.txt:akis", "$root\surumler-baska\a.txt")) { Assert-Stops 'PATH_NOT_ALLOWED' { Assert-WriteAllowed $context $path } }
    Assert-WriteAllowed $context "$root\surumler\crm\yeni\a.txt"
    Assert-Equal 'x' (Read-Text "$root\surumler\korunan\deger.txt")
}

# ---------------------------------------------------------------- AC-5 kilit

Test 'AC-5 aynı anda ikinci komut RELEASE_ALREADY_RUNNING ile çıkar ve hiçbir şey yazmaz' {
    $server = New-TestServer
    $context = New-TestContext $server
    $package = New-TestPackage $server
    $lock = Enter-ReleaseLock $context
    try {
        $before = Get-FolderSnapshot $server.Root @('durum\yayin.kilit')
        Assert-Stops 'RELEASE_ALREADY_RUNNING' { New-ReleasePlanCore $context $package @('crm') }
        Assert-Equal $before (Get-FolderSnapshot $server.Root @('durum\yayin.kilit'))
    }
    finally { $lock.Dispose() }
    [void](New-ReleasePlanCore $context $package @('crm'))
}

Test 'GÜNLÜK yarım kalan son satır okumayı bozmaz ve yeni satıra yapışmaz' {
    $server = New-TestServer
    $context = New-TestContext $server
    Write-ReleaseJournal $context 'r1' 'Preparing' 'a' -Kind niyet
    [IO.File]::AppendAllText((Get-JournalPath $context), '{"at":"2027-01-05","state":"Swit')
    Assert-Equal 'Preparing' (Get-ReleaseState (Read-ReleaseJournal $context))
    Write-ReleaseJournal $context 'r1' 'Idle' 'b' -Kind sonuc
    $journal = Read-ReleaseJournal $context
    Assert-Equal 2 $journal.Count
    Assert-Equal 'Idle' (Get-ReleaseState $journal)
}

# ---------------------------------------------------------------- AC-6 maskeleme

Test 'AC-6 ayara ve hata iletisine konan gizli değer günlükte, planda, ekranda ve hatada geçmez' {
    $secret = 'Cok#Gizli7Deger'
    $server = New-TestServer
    $server.SettingsObject.mongoServers[0].uri = "mongodb://kisi:$([Uri]::EscapeDataString($secret))@127.0.0.1:1/?replicaSet=x"
    Save-TestSettings $server
    $context = New-TestContext $server
    $result = New-ReleasePlanCore $context (New-TestPackage $server) @('crm')
    Write-ReleaseJournal $context 'r' 'Idle' 'deneme' -Result "hata: $secret" -Data @{ ayrinti = "Password=$secret;x" }
    $all = (Read-Text $result.Path) + (Read-Text (Get-JournalPath $context)) + ((Format-ReleasePlan $result.Plan) -join "`n")
    $screen = (& { Write-Line "ekran $secret mongodb://a:$secret@b token=abcdef123 Bearer abcdefgh12345 ghp_abcdefghij0123456789" } 6>&1 | Out-String)
    try { Stop-Release 'X' "ileti $secret" } catch { $all += $_.Exception.Message }
    foreach ($text in @($all, $screen)) { foreach ($value in @($secret, [Uri]::EscapeDataString($secret), 'abcdef123', 'abcdefgh12345', 'ghp_abcdefghij0123456789')) { Assert-True (-not $text.Contains($value)) "gizli değer göründü: $value" } }
    Assert-True ($screen.Contains('***'))
    [void](Read-JsonFile $result.Path)
}

Test 'AC-6 paketleme betiğinin ekran çıktısında ve bildiriminde gizli değer geçmez' {
    $folder = New-TestFolder
    $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $script:ToolRoot 'New-ReleasePackage.ps1') -OutputRoot "$folder\token=abcdefgh123" -PublishedRoot "$folder\yok-ghp_abcdefghij0123456789" -RunNumber 1 2>&1 | Out-String
    Assert-Equal 1 $LASTEXITCODE
    Assert-True ($output.Contains('***') -and -not $output.Contains('ghp_abcdefghij') -and -not $output.Contains('abcdefgh123')) "çıktı: $output"
}

# ---------------------------------------------------------------- AC-7 katalog

function Get-CodeText { param([string]$Folder) return (@(Get-ChildItem -LiteralPath $Folder -Recurse -Filter *.cs | Where-Object { $_.FullName -notmatch '\\(bin|obj|tests)\\' } | ForEach-Object { [regex]::Replace((Read-Text $_.FullName), '(?m)^\s*//.*$', '') }) -join "`n") }

function Test-AnonymousGet {
    # Yol, servisin kodunda oturum istemeyen bir GET ucu mu?
    param([string]$Code, [string]$Program, [string]$Settings, [string]$Path)
    $needsMark = $Code -match 'options\.FallbackPolicy\s*='
    $rest = '(?s:(?<tail>.*?))(?=\.Map(?:Get|Post|HealthChecks|Controllers)\(|app\.Use\w+\(|$)'
    $open = { param($Tail) if ($Tail -match 'RequireAuthorization\(') { $false } elseif ($Tail -match '\.AllowAnonymous\(\)') { $true } else { -not $needsMark } }
    foreach ($m in [regex]::Matches($Code, '\.Map(?:Get|HealthChecks)\(\s*"' + [regex]::Escape($Path) + '"' + $rest)) { if (& $open $m.Groups['tail'].Value) { return $true } }
    foreach ($kind in @('LivePath', 'ReadyPath')) {
        $configured = [regex]::Match($Settings, """$kind""\s*:\s*""([^""]+)""").Groups[1].Value
        if (-not $configured) { $configured = [regex]::Match($Code, "string $kind \{ get; set; \} = ""([^""]+)""").Groups[1].Value }
        if ($configured -cne $Path) { continue }
        foreach ($m in [regex]::Matches($Program, 'app\.MapHealthChecks\(observabilityOptions\.Health\.' + $kind + $rest)) { if (& $open $m.Groups['tail'].Value) { return $true } }
        $at = $Program.IndexOf("app.UseHealthChecks(observabilityOptions.Health.$kind")
        if ($at -ge 0 -and $at -lt $Program.IndexOf('app.UseAuthentication()')) { return $true }
    }
    foreach ($m in [regex]::Matches($Code, '(?s)(?<attributes>(?:^[ \t]*\[[^\n]+\]\s*?\n)*)[ \t]*public (?:sealed |partial )*class \w+Controller\b(?<body>.*?)(?=^[ \t]*(?:\[[^\n]+\]\s*\n[ \t]*)*public (?:sealed |partial )*(?:class|record) |\z)', 'Multiline')) {
        $attributes = $m.Groups['attributes'].Value
        if ($attributes -match '\[Authorize') { continue }
        $route = [regex]::Match($attributes, '\[Route\("([^"]+)"\)\]').Groups[1].Value
        foreach ($get in [regex]::Matches($m.Groups['body'].Value, '\[HttpGet(?:\("(?<t>[^"]*)"\))?\](?<more>(?:\s*\[[^\n]+\])*)')) {
            $template = $get.Groups['t'].Value
            $full = if ($template.StartsWith('/')) { $template } else { '/' + (@($route, $template) | Where-Object { $_ }) -join '/' }
            if ($full -ceq $Path -and $get.Groups['more'].Value -notmatch '\[Authorize|HasPermission') { return $true }
        }
    }
    # Swagger sayfası: koşulsuz (satır başında) açılıyorsa vardır.
    return ($Path -ceq '/swagger/index.html' -and $Program -match '(?m)^app\.UseSwaggerUI\(')
}

function Get-WebProjects { return @(& git -C $script:RepositoryRoot ls-files '*.csproj' | Where-Object { $_ -notmatch '(?i)tests?/' -and (Read-Text (Join-Path $script:RepositoryRoot $_)) -match 'Microsoft\.NET\.Sdk\.Web"' }) }

function Test-CatalogProjects {
    # Her API projesi bir kez: ya yayımlanan servis ya da gerekçesiyle "yayımlanmaz". Projesi kalmayan kayıt da sorundur.
    param($Catalog, [string[]]$Projects)
    foreach ($project in $Projects) { $count = @(@($Catalog.services) + @(Get-List $Catalog 'notPublished') | Where-Object { $_.project -ceq $project }).Count; if ($count -ne 1) { "$project katalogda $count kez" } }
    foreach ($service in $Catalog.services) { if ($Projects -cnotcontains $service.project) { "proje yok: $($service.project)" } }
    foreach ($item in @(Get-List $Catalog 'notPublished')) { if ($Projects -cnotcontains $item.project) { "yayımlanmaz kaydı gereksiz, proje yok: $($item.project)" } }
}

function Test-CatalogAgainstCode {
    param($Catalog)
    $projects = @(Get-WebProjects)
    if ($projects.Count -lt 20) { return @("yalnız $($projects.Count) proje bulundu") }
    $problems = @(Test-CatalogProjects $Catalog $projects)
    $ports = @{}
    foreach ($m in [regex]::Matches((Read-Text (Join-Path $script:RepositoryRoot 'AGENTS.md')), '(?m)^\| [^|]+\| (\d{4}) \| `([^`]+)` \|')) { $ports[$m.Groups[2].Value] = [int]$m.Groups[1].Value }
    if ($ports.Count -lt 10) { return @('port tablosu okunamadı') }
    $shared = Get-CodeText (Join-Path $script:RepositoryRoot 'services\Diten.Platform.Common\src')
    foreach ($service in $Catalog.services) {
        $folder = ($service.project -replace '/[^/]+$', '')
        if ("$($ports[$folder])" -cne "$($service.port)") { $problems += "$($service.name): port tabloda <$($ports[$folder])>, katalogda <$($service.port)>" }
        $api = Join-Path $script:RepositoryRoot $folder
        $source = if ($folder -like 'services/*') { Join-Path $script:RepositoryRoot (($folder -split '/')[0..2] -join '/') } else { $api }
        $code = Get-CodeText $source
        $program = [regex]::Replace((Read-Text (Join-Path $api 'Program.cs')), '(?m)^\s*//.*$', '')
        $settings = if (Test-Path (Join-Path $api 'appsettings.json')) { Read-Text (Join-Path $api 'appsettings.json') } else { '' }
        $paths = @($service.readyPath, $service.livePath, $service.probePath | Where-Object { $_ })
        if ($paths.Count -eq 0) { $problems += "$($service.name): yoklama yolu yazılmamış" }
        foreach ($path in $paths) { if (-not (Test-AnonymousGet ($code + "`n" + $shared) $program $settings $path)) { $problems += "$($service.name): kodda oturumsuz GET yok: $path" } }
    }
    return $problems
}

Test 'AC-7 katalog koda uyar: her API projesi, Gateway ve Web bir kez; port tablodaki; yollar kodda oturumsuz GET' {
    $problems = @(Test-CatalogAgainstCode (Read-ServiceCatalog))
    Assert-Equal 0 $problems.Count (($problems -join '; ') + ' —')
}

Test 'AC-7 yayımlanmaz kaydı yalnız adı yazılan projeyi kapsar; başka yeni proje, gereksiz, gerekçesiz ya da çift kayıt kabul edilmez' {
    $server = New-TestServer; $path = "$($server.Root)\katalog.json"; $text = Read-Text (Join-Path $script:ToolRoot 'service-catalog.json'); $projects = @(Get-WebProjects)
    $mcp = 'services/Diten.Platform/src/Diten.Platform.McpServer/Diten.Platform.McpServer.csproj'; $catalog = Read-ServiceCatalog
    Assert-Equal $mcp (@($catalog.notPublished | ForEach-Object { $_.project }) -join ',')
    Assert-Equal 'yeni/Yeni.Api.csproj katalogda 0 kez' ((Test-CatalogProjects $catalog (@($projects) + 'yeni/Yeni.Api.csproj')) -join '; ')
    Assert-Equal "yayımlanmaz kaydı gereksiz, proje yok: $mcp" ((Test-CatalogProjects $catalog @($projects -cne $mcp)) -join '; ')
    $read = { param($Change) $copy = ConvertFrom-Json $text; & $Change $copy; Write-TestFile $path (ConvertTo-Json $copy -Depth 9); Read-ServiceCatalog $path }
    Assert-Equal "$mcp katalogda 0 kez" ((Test-CatalogProjects (& $read { param($c) $c.notPublished = @() }) $projects) -join '; ')
    Assert-Stops 'CATALOG_INVALID' { & $read { param($c) $c.notPublished[0].reason = ' ' } } $mcp
    Assert-Stops 'CATALOG_INVALID' { & $read { param($c) $c.notPublished[0].project = $c.services[0].project } } 'hem'
}

Test 'AC-6 özel karakterli gizli değer JSON dosyalarında da maskelenir; maske JSON''u bozmaz' {
    $server = New-TestServer; $context = New-TestContext $server
    $value = 'mavi"deniz\&<88>''ş'; Add-SecretValue $value
    $data = [ordered]@{ note = "önce $value sonra"; list = @("pwd=abc\", @{ parola = 'kisa' }); one = @('tek'); none = @(); empty = $null; n = 5; yes = $true; bos = '' }
    $path = "$($server.Root)\durum\deneme.json"
    Write-ToolJson $context $path $data
    Write-ReleaseJournal $context 'x' 'Idle' 'deneme' -Result "hata: $value" -Data $data
    $back = Read-JsonFile $path; $journal = @(Read-ReleaseJournal $context)[-1]
    foreach ($text in (Read-Text $path), (Read-Text "$($server.Root)\durum\yayin-gunlugu.jsonl")) { foreach ($part in 'mavi', 'deniz', 'kisa', 'abc') { Assert-True (-not $text.Contains($part)) "açık yazıldı: $part" } }
    foreach ($read in $back, $journal.data) {
        Assert-Equal 'önce *** sonra' $read.note; Assert-Equal 'pwd=***' $read.list[0]; Assert-Equal '***' $read.list[1].parola
        Assert-True ($read.one -is [array] -and $read.one.Count -eq 1 -and $read.none -is [array] -and $read.none.Count -eq 0) 'liste biçimi değişti'
        Assert-Equal 5 $read.n; Assert-Equal 'True' $read.yes; Assert-True ($null -eq $read.empty -and $read.bos -ceq '')
    }
    Assert-Equal 'hata: ***' $journal.result
}

Test 'PLAN kapsam dışı bir servisin yüklenen dosya klasörü ya da belge kökü yoksa plan çıkmaz' {
    $server = New-TestServer @('crm', 'mdm'); $package = New-TestPackage $server
    [Diten.Release.PathTools]::DeleteTree("$($server.Root)\kalici\mdm\Data\uploads")
    Assert-Stops 'PERSISTENT_FOLDER_MISSING' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') } 'mdm'
    $server = New-TestServer; $package = New-TestPackage $server; $server.SettingsObject.documentRoots += [ordered]@{ service = 'hcm'; path = "$($server.Root)\belge-yok" }; Save-TestSettings $server
    Assert-Stops 'PERSISTENT_FOLDER_MISSING' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') } 'hcm'
}

# ---------------------------------------------------------------- AC-28 / AC-50

Test 'AC-28 süresi bitmiş dış sertifika planı durdurur; 21 günden azı uyarır' {
    $server = New-TestServer @('crm', 'web')
    $package = New-TestPackage $server
    $server.CertificateEnd = $server.Clock.AddMinutes(-1)
    Assert-Stops 'CERTIFICATE_EXPIRED' { New-Plan $server @('crm') $package }
    $server.CertificateEnd = $server.Clock.AddDays(20.5)
    Assert-True (((New-Plan $server @('crm') $package).Plan.warnings -join "`n").Contains('bitmesine 20 gün kaldı')) 'uyarı yok'
    $server.CertificateEnd = $server.Clock.AddDays(21)
    Assert-Equal 0 @((New-Plan $server @('crm') $package).Plan.warnings).Count
}

Test 'AC-50 belge kökü yazılı, geçici klasör dışında ve yedeklenen kökle aynı değilse plan çıkmaz' {
    $server = New-TestServer @('platform')
    $root = $server.Root
    $package = New-TestPackage $server
    [void](New-Plan $server @('platform') $package)
    $write = { param($Web, $Json) foreach ($folder in @("$root\ayarlar\platform", "$root\canli\platform")) { Write-TestFile "$folder\web.config" $Web; Write-TestFile "$folder\appsettings.Production.json" $Json } }
    & $write '<configuration/>' "{`n  // açıklama satırı`n  ""DocumentManagement"": { ""ContentStorage"": { ""RootPath"": "" "" } } }"
    Assert-Stops 'DOCUMENT_ROOT_NOT_SET' { New-Plan $server @('platform') $package }
    & $write '<configuration/>' ('{ "DocumentManagement:ContentStorage:RootPath": "' + "$root\baska".Replace('\', '\\') + '" }')
    Assert-Stops 'DOCUMENT_ROOT_NOT_BACKED_UP' { New-Plan $server @('platform') $package }
    # Ortam değişkeni dosyadaki değeri ezer.
    & $write "<configuration><location><system.webServer><aspNetCore><environmentVariables><environmentVariable name=""DocumentManagement__ContentStorage__RootPath"" value=""$root\belgeler"" /></environmentVariables></aspNetCore></system.webServer></location></configuration>" '{ }'
    [void](New-Plan $server @('platform') $package)
    # Testin klasörü de geçici klasördedir: gerçek ölçü burada kırmızı demelidir.
    $context = New-TestContext $server
    $context.IsTemporaryPath = { param($Path) Test-TemporaryPath $Path }
    Assert-Stops 'DOCUMENT_ROOT_TEMPORARY' { New-ReleasePlanCore $context $package @('platform') }
    Assert-True (Test-TemporaryPath (Join-Path $env:windir 'Temp\x'))
    Assert-True (-not (Test-TemporaryPath 'C:\Temporary\x'))
}

Test 'ÖRNEK AYAR depodaki örnek dosya geçerlidir ve yalnız uydurma değer taşır' {
    $path = Join-Path $script:ToolRoot 'server-settings.example.json'
    $settings = Read-ReleaseSettings $path (Read-ServiceCatalog)
    Assert-Equal 'ornek/depo' $settings.repository
    Assert-Equal 0 @([regex]::Matches((Read-Text $path), '(?i)https?://(?![^/"]*ornek)|\b(?!127\.0\.0\.1)\d{1,3}(\.\d{1,3}){3}\b')).Count
}
