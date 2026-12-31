# DL-4: tek serviste geçiş, geri dönüş, bakım, çevrimdışı yedek, süre, elle adım, kısayol.

# ---------------------------------------------------------------- AC-22

Test 'AC-22 gerçek süreçle geçiş: servis yeni klasörden çalışır; eski klasör ve ayar klasörü değişmez; ayarlar aynıdır' {
    $case = New-Case -Real; $server = $case.Server
    $old = Get-FolderSnapshot "$($server.Root)\canli\crm"; $config = Get-FolderSnapshot "$($server.Root)\ayarlar"; $kept = Get-FolderSnapshot "$($server.Root)\kalici"
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'Succeeded' $result.State "$($result.Code) $($result.Message)"
    $folder = $server.Sites['Ornek-crm'].path
    Assert-True $folder.StartsWith("$($server.Root)\surumler\crm\") $folder
    Assert-Equal 1 @(Get-ProcessesOf $folder (Get-CatalogService $case.Context.Catalog 'crm')).Count 'yeni klasörden çalışan süreç:'
    Assert-Equal 0 @(Get-ProcessesOf "$($server.Root)\canli\crm" (Get-CatalogService $case.Context.Catalog 'crm')).Count 'eski süreç:'
    Assert-Equal $old (Get-FolderSnapshot "$($server.Root)\canli\crm") 'eski klasör:'
    Assert-Equal $config (Get-FolderSnapshot "$($server.Root)\ayarlar") 'ayar klasörü:'
    Assert-Equal $kept (Get-FolderSnapshot "$($server.Root)\kalici") 'kalıcı klasör:'
    foreach ($name in 'web.config', 'appsettings.Production.json') { Assert-Equal (Read-Text "$($server.Root)\ayarlar\crm\$name") (Read-Text "$folder\$name") "$name :" }
    Assert-Equal 'kullanıcı dosyası' (Read-Text "$folder\Data\uploads\yuklenen.txt")
    [IO.File]::WriteAllText("$folder\logs\yeni.log", 'x'); Assert-True (Test-Path "$($server.Root)\kalici\crm\logs\yeni.log")
    $live = Get-LiveVersion $case.Context (Read-ReleaseJournal $case.Context) 'crm' $folder
    Assert-Equal ('a' * 40) $live.Commit
}

Test 'AC-22 pakette sunucunun dosyası ya da klasör dışına çıkan ad varsa açılmaz' {
    foreach ($bad in 'web.config', 'alt/appsettings.Production.json', 'Data/uploads/a.txt', '../kacak.txt') {
        $case = New-Case; $zip = "$($case.Package)\crm.zip"
        $archive = [IO.Compression.ZipFile]::Open($zip, 'Update'); try { $writer = New-Object IO.StreamWriter($archive.CreateEntry($bad).Open()); $writer.Write('x'); $writer.Dispose() } finally { $archive.Dispose() }
        $manifest = Read-ReleaseManifest $case.Package; @($manifest.services | Where-Object { $_.name -ceq 'crm' })[0].sha256 = Get-FileSha256 $zip
        $service = @{ name = 'crm'; to = "$($case.Server.Root)\surumler\crm\deneme" }
        Assert-Stops 'PACKAGE_INVALID' { New-VersionFolder $case.Context $manifest $case.Package $service } $bad
        Assert-True (-not (Test-Path "$($case.Server.Root)\surumler\crm\kacak.txt"))
    }
}

# ---------------------------------------------------------------- AC-23 / AC-24

Test 'AC-23 safe yayında sağlık geçmezse çevrilen bütün siteler eski sürüme döner ve yoklanır' {
    $case = New-Case -Services @('mdm', 'crm', 'web') -Broken @('web'); $server = $case.Server
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'RolledBack' $result.State; Assert-Equal 'SERVICE_UNHEALTHY' $result.Code
    foreach ($name in 'mdm', 'crm', 'web') { Assert-Equal 'eski' (Get-Runs $server $name) "$name :" }
    Assert-Equal $case.Before (Get-Bindings $server)
    $paths = @($server.Calls | Where-Object { $_ -like 'SetPath *' })
    Assert-Equal 'SetPath Ornek-mdm,SetPath Ornek-crm,SetPath Ornek-web,SetPath Ornek-web,SetPath Ornek-crm,SetPath Ornek-mdm' ($paths -join ',')
    foreach ($port in 5059, 5061, 5001) { Assert-True ((Get-CallIndex $server "GET .*:$port/" -Last) -gt (Get-CallIndex $server 'SetPath' -Last)) "geri dönüşten sonra yoklanmadı: $port" }
    Assert-True $server.Mails[0].Contains('geri döndü') $server.Mails[0]
}

Test 'AC-23 üç doğru yanıt art arda aranır; 120 saniye sonra vazgeçilir; geç açılan servis kabul edilir' {
    $case = New-Case; $server = $case.Server; $context = $case.Context
    $script:answers = @(200, 200, 500, 200, 200, 200); $script:asked = 0
    $context.Probe = { $answer = if ($script:asked -lt $script:answers.Count) { $script:answers[$script:asked] } else { 500 }; $script:asked++; $answer }
    Assert-Equal $true (Wait-ServiceHealthy $context 'crm'); Assert-Equal 6 $script:asked
    $start = $server.Clock; $context.Probe = { 500 }
    Assert-Equal $false (Wait-ServiceHealthy $context 'crm'); Assert-Equal 120 ($server.Clock - $start).TotalSeconds
    $start = $server.Clock; $context.Probe = { if (($server.Clock - $start).TotalSeconds -ge 100) { 200 } else { 0 } }
    Assert-Equal $true (Wait-ServiceHealthy $context 'crm')
}

Test 'AC-24 yoklama sırası hazır, yaşıyor, yoklama yoludur; bildirim neyin ölçülmediğini söyler' {
    $case = New-Case -Services @('auth', 'crm', 'web', 'platform'); $server = $case.Server
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    foreach ($expected in 'GET http://127.0.0.1:5056/health/ready', 'GET http://127.0.0.1:5061/health', 'GET http://127.0.0.1:5001/account/login') { Assert-True ($server.Calls -ccontains $expected) "yoklanmadı: $expected" }
    Assert-True ($server.Calls -cnotcontains 'GET http://127.0.0.1:5056/health/live')
    Assert-True $server.Mails[0].Contains('auth: hazır.') $server.Mails[0]
    foreach ($name in 'crm', 'web') { Assert-True $server.Mails[0].Contains("${name}: yalnız açıldı, bağımlılıkları ölçülmedi.") $name }
    $case = New-Case; $context = $case.Context
    foreach ($field in 'readyPath', 'livePath', 'probePath') { (Get-CatalogService $context.Catalog 'crm').$field = $null }
    $case.PlanId = (New-ReleasePlanCore $context $case.Package @('crm')).Plan.planId
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $context $case.PlanId).State
    Assert-True $case.Server.Mails[0].Contains('crm: sağlığı ölçülmedi') $case.Server.Mails[0]
}

# ---------------------------------------------------------------- AC-27

Test 'AC-27 başlamış unsafe yayında kod dönmez: bakım kalır, müdahale durumu ve bildirim; Undo-Release reddeder' {
    $case = New-Case -Services @('crm', 'web') -Scope @('crm') -Unsafe -Broken @('crm'); $server = $case.Server
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'NeedsOperator' $result.State; Assert-Equal 'NeedsOperator' (Get-State $case.Context)
    Assert-Equal 'yeni' (Get-SiteVersion $server 'crm')
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    Assert-Equal 1 $server.Mails.Count; Assert-True $server.Mails[0].Contains('müdahale gerekiyor'); Assert-True $server.Mails[0].Contains('crm: yeni sürüm')
    Assert-Stops 'NEEDS_OPERATOR' { Undo-ReleaseCore $case.Context }
    Assert-Equal 'yeni' (Get-SiteVersion $server 'crm')
}

Test 'AC-27 başarılı unsafe yayın geri alınmaz; safe yayın bir kez geri alınır, dış giriş yerine döner' {
    $case = New-Case -Unsafe
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    Assert-Stops 'UNDO_UNSAFE' { Undo-ReleaseCore $case.Context }
    $case = New-Case -Services @('crm', 'web'); $server = $case.Server
    Assert-Stops 'UNDO_NOT_POSSIBLE' { Undo-ReleaseCore $case.Context }
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    $server.Calls.Clear()
    Assert-Equal 'RolledBack' (Undo-ReleaseCore $case.Context).State
    foreach ($name in 'crm', 'web') { Assert-Equal 'eski' (Get-Runs $server $name) }
    Assert-Equal $case.Before (Get-Bindings $server)
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -like 'yedek*' }).Count 'geri alma veri tabanına dokundu:'
    Assert-Stops 'UNDO_NOT_POSSIBLE' { Undo-ReleaseCore $case.Context }
}

# ---------------------------------------------------------------- AC-30 / AC-34

Test 'AC-30 durdurma dosyası varken plan çıkmaz, yayın başlamaz; süren yayın yarıda kesilmez' {
    $case = New-Case; $server = $case.Server; $stop = "$($server.Root)\durum\DURDUR"
    Write-TestFile $stop ''
    Assert-Stops 'STOP_FILE_PRESENT' { New-ReleasePlanCore $case.Context $case.Package @('crm') }
    Assert-Stops 'STOP_FILE_PRESENT' { Invoke-ReleaseCore $case.Context $case.PlanId }
    Assert-Equal 0 $server.Calls.Count 'bir şey değişti:'
    [IO.File]::Delete($stop)
    $server.OnDump = { Write-TestFile $stop '' }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
}

Test 'AC-34 onaylanmayan ilk elle adım yayını durdurur; onaylanan kaydedilir, yeniden sorulmaz; after bildirimde listelenir' {
    $case = New-NoteCase @(@{ services = @('crm'); before = @('Yetkiyi ekleyin'); after = @('Listeyi açıp bakın'); rollback = 'safe' }); $server = $case.Server
    $key = @($case.Plan.stages)[0].before[0].key; $after = @($case.Plan.stages)[0].after[0].key
    Assert-Stops 'MANUAL_STEP_PENDING' { Invoke-ReleaseCore $case.Context $case.PlanId } $key
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -notlike 'GET *' }).Count 'bir şey değişti:'
    Assert-Stops 'STEP_NOT_EXPECTED' { Confirm-ReleaseStepCore $case.Context 'yok' }
    Assert-Stops 'STEP_NOT_EXPECTED' { Confirm-ReleaseStepCore $case.Context $after }
    [void](Confirm-ReleaseStepCore $case.Context $key)
    Assert-Stops 'STEP_NOT_EXPECTED' { Confirm-ReleaseStepCore $case.Context $key }
    # Yeni plan aynı adımı yeniden sormaz.
    $server.Clock = $server.Clock.AddMinutes(1)
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $planId).State
    Assert-True $server.Mails[0].Contains("($after): Listeyi açıp bakın") $server.Mails[0]
    [void](Confirm-ReleaseStepCore $case.Context $after)
    Assert-Equal 2 @((Read-ReleaseJournal $case.Context) | Where-Object { $_.step -ceq 'elle-adim' }).Count
}

# ---------------------------------------------------------------- AC-45

Test 'AC-45 plansız, süresi geçmiş, girdisi ya da dosyası değişmiş, kullanılmış planla yayın başlamaz' {
    $case = New-Case; $server = $case.Server; $context = $case.Context
    foreach ($id in '', 'yok', '..\yayin-gunlugu') { Assert-Stops 'PLAN_REQUIRED' { Invoke-ReleaseCore $context $id } }
    $file = "$($server.Root)\durum\planlar\$($case.PlanId).json"; $text = Read-Text $file
    Write-TestFile $file ($text -replace '"rollback":\s*"safe"', '"rollback": "unsafe"'); Assert-Stops 'PLAN_STALE' { Invoke-ReleaseCore $context $case.PlanId }; Write-TestFile $file $text
    Write-TestFile $file ($text -replace '"healthy":\s*true', '"healthy": false'); Assert-Stops 'PLAN_STALE' { Invoke-ReleaseCore $context $case.PlanId }; Write-TestFile $file $text
    $config = "$($server.Root)\ayarlar\crm\web.config"; $old = Read-Text $config
    Write-TestFile $config "$old "; Assert-Stops 'PLAN_STALE' { Invoke-ReleaseCore $context $case.PlanId }; Write-TestFile $config $old
    $manifest = "$($case.Package)\yayin-bildirimi.json"; $old = Read-Text $manifest
    Write-TestFile $manifest "$old "; Assert-Stops 'PACKAGE_NOT_VERIFIED' { Invoke-ReleaseCore $context $case.PlanId }; Write-TestFile $manifest $old
    $start = $server.Clock; $server.Clock = $start.AddHours(24); Assert-Stops 'PLAN_STALE' { Invoke-ReleaseCore $context $case.PlanId }; $server.Clock = $start
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -notlike 'GET *' }).Count 'bir şey değişti:'
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $context $case.PlanId).State
    Assert-Stops 'PLAN_STALE' { Invoke-ReleaseCore $context $case.PlanId }
}

Test 'AC-45 yalnız kısayol grubundaki hesap başlatır; günlük Windows''un yazdığı kimliği taşır; bayat ve tanınmayan istek reddedilir' {
    $case = New-Case; $server = $case.Server; $context = $case.Context; $me = [Security.Principal.WindowsIdentity]::GetCurrent().Name
    $context.User = 'ORNEK\yayin-hesabi'
    $server.Operator = $false
    $id = Add-Request $server @{ command = 'release'; planId = $case.PlanId; user = 'ORNEK\sahip' }; Invoke-ReleaseRequests $context
    Assert-Equal 'NOT_OPERATOR' (Get-Answer $server $id).code; Assert-Equal 'eski' (Get-Runs $server 'crm')
    $server.Operator = $true
    $id = Add-Request $server @{ command = 'sil' }; Invoke-ReleaseRequests $context; Assert-Equal 'REQUEST_INVALID' (Get-Answer $server $id).code
    $id = Add-Request $server @{ command = 'release'; planId = $case.PlanId }; $server.Clock = $server.Clock.AddMinutes(11); Invoke-ReleaseRequests $context
    Assert-Equal 'REQUEST_EXPIRED' (Get-Answer $server $id).code; Assert-Equal 'eski' (Get-Runs $server 'crm')
    $id = Add-Request $server @{ command = 'release'; planId = $case.PlanId; user = 'ORNEK\baskasi' }; Invoke-ReleaseRequests $context
    Assert-Equal '' (Get-Answer $server $id).code; Assert-Equal 'yeni' (Get-Runs $server 'crm')
    $by = @((Read-ReleaseJournal $context) | Where-Object { $_.step -ceq 'baslangic' })[0].by
    Assert-Equal $me $by; Assert-Equal 'ORNEK\yayin-hesabi' $context.User
    Assert-Equal 0 @([IO.Directory]::GetFiles("$($server.Root)\durum\istekler")).Count
}

Test 'AC-45 kısayol planı gösterir, EVET yazılmazsa istek bırakmaz' {
    $case = New-Case; $server = $case.Server; [void][IO.Directory]::CreateDirectory("$($server.Root)\durum\istekler")
    $output = 'hayır' | & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $script:ToolRoot 'Invoke-Release.ps1') -SettingsPath $server.SettingsPath 2>&1 | Out-String
    Assert-Equal 1 $LASTEXITCODE $output
    Assert-True ($output.Contains($case.PlanId) -and $output.Contains('hiçbir şey değişmedi')) $output
    Assert-Equal 0 @([IO.Directory]::GetFiles("$($server.Root)\durum\istekler")).Count
    # Yanıt yolu: görev yerine istekleri aynı süreçte işleyen başlatıcı.
    $context = $case.Context; $settings = $context.Settings
    $answer = Send-ReleaseRequest $settings @{ command = 'undo' } -WaitSeconds 5 -StartTask { foreach ($file in [IO.Directory]::GetFiles("$($server.Root)\durum\istekler")) { [IO.File]::SetLastWriteTimeUtc($file, $server.Clock) }; Invoke-ReleaseRequests $context }
    Assert-Equal 'UNDO_NOT_POSSIBLE' $answer.code
}

Test 'KİT test klasörünün altındaki klasör izni devralınmış işaretiyle taşır; icacls /inheritance:r onu boşaltır' {
    $folder = New-TestFolder; $old = Join-Path $folder 'eski'
    Assert-True ([TestAccess]::Read($folder) -cmatch 'D:AI(\(A;OICIID;[^)]*\)){3}$') (Get-AccessReport $folder)
    # Bilgi satırı: izni yalnız açılışta verilen klasörün altında aynı komut bu Windows'ta ne bırakıyor?
    [void][IO.Directory]::CreateDirectory($old, $access); [void][IO.Directory]::CreateDirectory("$old\alt")
    try {
        foreach ($path in $folder, "$old\alt") { & icacls.exe $path /inheritance:r | Out-Null; Assert-Equal 0 $LASTEXITCODE 'izin kaldırılamadı:' }
        Write-Host "      ölçüm: $(Get-AccessReport $folder, "$old\alt")"
        Assert-True ([TestAccess]::Read($folder) -cmatch 'D:PAI$') (Get-AccessReport $folder)
    }
    finally { & icacls.exe $folder /reset | Out-Null; & icacls.exe "$old\alt" /reset | Out-Null }
}

Test 'AC-45 yedek klasörüne izni olmayan kişi istek gönderebilir; kökleri aracın kendi komutları karşılaştırır' {
    $case = New-Case; $server = $case.Server; $context = $case.Context; $backups = "$($server.Root)\yedekler"
    [void][IO.Directory]::CreateDirectory("$($server.Root)\durum\istekler")
    # Gerçek ret: kimseye izin verilmemiş klasör.
    & icacls.exe $backups /inheritance:r | Out-Null; Assert-Equal 0 $LASTEXITCODE 'izin kaldırılamadı:'
    try {
        $denied = $false; try { [void][Diten.Release.PathTools]::FinalPath($backups) } catch { $denied = $true }
        Assert-True $denied "klasör açılabiliyor, deneme bir şey ölçmez · $(Get-AccessReport $backups)"
        $output = 'hayır' | & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $script:ToolRoot 'Invoke-Release.ps1') -SettingsPath $server.SettingsPath 2>&1 | Out-String
        Assert-True ($output.Contains($case.PlanId) -and $output.Contains('hiçbir şey değişmedi')) $output
        $answer = Send-ReleaseRequest (Read-ReleaseSettings $server.SettingsPath (Read-ServiceCatalog)) @{ command = 'undo' } -WaitSeconds 5 -StartTask {
            # İsteği işleyen yayın hesabının izni vardır.
            & icacls.exe $backups /reset | Out-Null
            foreach ($file in [IO.Directory]::GetFiles("$($server.Root)\durum\istekler")) { [IO.File]::SetLastWriteTimeUtc($file, $server.Clock) }; Invoke-ReleaseRequests $context
        }
        Assert-Equal 'UNDO_NOT_POSSIBLE' $answer.code
    }
    finally { & icacls.exe $backups /reset | Out-Null }
    $server.SettingsObject.paths.packages = "$($server.Root)\surumler"; Save-TestSettings $server
    Assert-Stops 'SETTINGS_INVALID' { New-ReleaseContext $server.SettingsPath } 'iç içe'
}

Test 'AC-6 ayar, durum, paket, sürüm ve yedek klasörünü ya da ayar ile durumun alt klasörünü bütün kullanıcılar okuyabiliyor ya da yazabiliyorsa plan ve yayın FOLDER_OPEN ile durur; toparlanma sürer' {
    $case = New-Case; $server = $case.Server; $context = $case.Context
    foreach ($row in @(@('ayarlar', '*S-1-5-32-545:(OI)(CI)RX'), @('durum', '*S-1-1-0:(CI)(WD,AD)'), @('paketler', '*S-1-5-11:(OI)(CI)M'), @('surumler', '*S-1-5-32-545:(CI)(AD)'), @('yedekler', '*S-1-5-32-545:R'))) {
        $folder = "$($server.Root)\$($row[0])"
        & icacls.exe $folder /grant $row[1] | Out-Null
        Assert-Stops 'FOLDER_OPEN' { New-ReleasePlanCore $context $case.Package @('crm') } $folder
        Assert-Stops 'FOLDER_OPEN' { Invoke-ReleaseCore $context $case.PlanId } $folder
        Assert-Equal 'Idle' (Resume-ReleaseCore $context).State
        & icacls.exe $folder /reset | Out-Null
    }
    foreach ($name in 'durum\istekler', 'ayarlar\crm') {
        $folder = "$($server.Root)\$name"; [void][IO.Directory]::CreateDirectory($folder)
        # Adı yazılı bir hesabın alt klasördeki izni geniş sayılmaz.
        & icacls.exe $folder /grant '*S-1-5-19:(OI)(CI)M' | Out-Null; [void](New-ReleasePlanCore $context $case.Package @('crm'))
        & icacls.exe $folder /grant '*S-1-5-32-545:(OI)(CI)M' | Out-Null
        Assert-Stops 'FOLDER_OPEN' { New-ReleasePlanCore $context $case.Package @('crm') } $folder
        Assert-Stops 'FOLDER_OPEN' { Invoke-ReleaseCore $context $case.PlanId } $folder
        Assert-Equal 'Idle' (Resume-ReleaseCore $context).State
        & icacls.exe $folder /reset | Out-Null
    }
    # Uygulama havuzları sürüm klasörünü okuyabilmelidir; bu izin geniş sayılmaz.
    & icacls.exe "$($server.Root)\surumler" /grant '*S-1-5-32-568:(OI)(CI)RX' | Out-Null
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $context $case.PlanId).State
}

# ---------------------------------------------------------------- AC-46

Test 'AC-46 bakımda yalnız dış giriş 503 verir, iç adresler çalışır; sonunda bağlantılar ve sertifika aynıdır' {
    $case = New-Case -Services @('crm', 'gateway', 'web') -Scope @('crm'); $server = $case.Server
    $seen = @{ inside = '' }
    $server.OnDump = { $seen.web = Get-OutsideAnswer $server 'web.ornek.test'; $seen.gateway = Get-OutsideAnswer $server 'gateway.ornek.test' }.GetNewClosure()
    $server.OnWait = { if ((Get-Runs $server 'crm') -ceq 'yeni' -and -not $seen.inside) { $seen.inside = @((Get-OutsideAnswer $server 'web.ornek.test'), (Get-FakeAnswer $server 5001), (Get-FakeAnswer $server 5000)) -join ',' } }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    Assert-Equal 503 $seen.web; Assert-Equal 503 $seen.gateway
    Assert-Equal '503,200,200' $seen.inside 'geçiş sırasında dış, web iç, gateway iç:'
    Assert-Equal $case.Before (Get-Bindings $server)
    Assert-Equal 200 (Get-OutsideAnswer $server 'web.ornek.test')
    # Sertifika bağı başka dönerse yayın başarılı sayılmaz.
    $case = New-Case -Services @('crm', 'web') -Scope @('crm'); $server = $case.Server; $move = $case.Context.Sites.MoveBindings
    $case.Context.Sites.MoveBindings = { param($From, $To, $Bindings) & $move $From $To $Bindings; if ($From -ceq 'Ornek-Bakim') { $server.Sites[$To].bindings = @($server.Sites[$To].bindings | ForEach-Object { $copy = $_ | Select-Object *; if ($copy.external) { $copy.certHash = 'BASKA' }; $copy }) } }.GetNewClosure()
    Assert-Equal 'NeedsOperator' (Invoke-ReleaseCore $case.Context $case.PlanId).State
}

Test 'AC-46 iç adresi olmayan dış site ya da 503 vermeyen bakım sitesi planı durdurur' {
    $case = New-Case -Services @('crm', 'web') -Scope @('crm') -NoPlan; $server = $case.Server
    $server.Sites['Ornek-web'].bindings = @(New-TestBinding 'http' '*' 5001 '')
    Assert-Stops 'INTERNAL_BINDING_MISSING' { New-ReleasePlanCore $case.Context $case.Package @('crm') }
    $server.Sites['Ornek-web'].bindings = @((New-TestBinding 'http' '127.0.0.1' 5001 '')); $server.Health[':5998'] = 200
    Assert-Stops 'MAINTENANCE_SITE_MISSING' { New-ReleasePlanCore $case.Context $case.Package @('crm') }
}

# ---------------------------------------------------------------- AC-53

Test 'AC-53 eski süreç 60 saniyede bitmezse site çevrilmez; başlamamış yayın eskiye döner' {
    $case = New-Case; $server = $case.Server; $server.Stubborn = @('Ornek-crm')
    $server.Oplog = $true; $case.PlanId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    $server.Calls.Clear()
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'PROCESS_STILL_RUNNING' $result.Code; Assert-Equal 'RolledBack' $result.State
    Assert-Equal -1 (Get-CallIndex $server 'SetPath') 'site çevrildi:'
    Assert-Equal 'eski' (Get-Runs $server 'crm')
}

Test 'AC-53 başlamış unsafe yayında süreç bitmezse geri dönülmez' {
    $case = New-Case -Services @('mdm', 'crm') -Writers @('mdm') -Unsafe; $server = $case.Server
    # crm yedekte durur; mdm geçtikten sonra crm'in süreci takılı kalır.
    $server.OnDump = { $server.Sites['Ornek-crm'].runs = $server.Sites['Ornek-crm'].path; $server.Stubborn = @('Ornek-crm') }.GetNewClosure()
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'PROCESS_STILL_RUNNING' $result.Code; Assert-Equal 'NeedsOperator' $result.State
    Assert-Equal 'yeni' (Get-SiteVersion $server 'mdm'); Assert-Equal 'eski' (Get-SiteVersion $server 'crm')
}

Test 'AC-53 gerçek süreç kapanmadan site yolu çevrilmez' {
    $case = New-Case -Real; $server = $case.Server; $service = Get-CatalogService $case.Context.Catalog 'crm'
    $seen = @{ alive = @(); waits = 0 }; $set = $case.Context.Sites.SetPath
    $case.Context.Sites.SetPath = { param($Name, $Path) $seen.alive += @(Get-ProcessesOf "$($server.Root)\canli\crm" $service).Count; & $set $Name $Path }.GetNewClosure()
    # Havuz durdu denir ama süreç birkaç ölçüm daha yaşar.
    $case.Context.Sites.StopPool = { param($Name) $server.Sites[$Name].state = 'Stopped' }.GetNewClosure()
    $server.OnWait = { $seen.waits++; $site = $server.Sites['Ornek-crm']; if ($seen.waits -eq 3 -and $site.state -eq 'Stopped') { $site.process.Kill(); [void]$site.process.WaitForExit(5000); $site.runs = '' } }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    Assert-Equal '0' ($seen.alive -join ',') 'çevrilirken yaşayan eski süreç:'
}

# ---------------------------------------------------------------- AC-54 / AC-61

Test 'AC-54 unsafe yayının yedeği dış giriş kapandıktan ve yazan servisler durduktan sonra başlar; arada yazılan kayıt yedektedir' {
    $case = New-Case -Services @('mdm', 'crm', 'web') -Scope @('crm') -Writers @('mdm', 'crm') -Unsafe; $server = $case.Server
    $server.Oplog = $true
    $case.PlanId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId; $server.Calls.Clear()
    $seen = @{}
    $server.OnDump = { $seen.atDump = "$(Get-OutsideAnswer $server 'web.ornek.test') $(Get-Runs $server 'mdm') $(Get-Runs $server 'crm')" }.GetNewClosure()
    # Site kapanana kadar yazma sürer: son yazma bakım anındadır.
    $move = $case.Context.Sites.MoveBindings; $case.Context.Sites.MoveBindings = { param($From, $To, $Bindings) if ($To -ceq 'Ornek-Bakim') { $server.Data['ornek.kayitlar'] = 4 }; & $move $From $To $Bindings }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    Assert-Equal '503 kapalı kapalı' $seen.atDump
    $backup = @(Get-Backups $case.Context)[0].Record
    Assert-Equal 'offline' $backup.mode; Assert-Equal 4 $backup.servers[0].collections[0].documents 'yedekteki kayıt:'
}

Test 'AC-54 oplog varken safe yayının yedeği site açıkken alınır' {
    $case = New-Case -Services @('crm', 'web') -Scope @('crm') -NoPlan; $server = $case.Server; $server.Oplog = $true
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    $seen = @{}; $server.OnDump = { $seen.atDump = "$(Get-OutsideAnswer $server 'web.ornek.test') $(Get-Runs $server 'crm')" }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $planId).State
    Assert-Equal '200 eski' $seen.atDump
}

Test 'AC-61 yedekten sonra kapsam dışı servisler geçiş başlamadan eski sürümle açılır ve yoklanır' {
    $case = New-Case -Services @('mdm', 'crm') -Scope @('crm'); $server = $case.Server
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
    Assert-Equal 'eski' (Get-Runs $server 'mdm')
    $switch = Get-CallIndex $server 'SetPath Ornek-crm'
    Assert-True ((Get-CallIndex $server 'StartPool Ornek-mdm') -gt (Get-CallIndex $server '^yedek')) 'yedekten önce açıldı'
    Assert-True ((Get-CallIndex $server 'StartPool Ornek-mdm') -lt $switch) 'geçişten sonra açıldı'
    Assert-Equal 3 @($server.Calls[(Get-CallIndex $server 'StartPool Ornek-mdm')..$switch] | Where-Object { $_ -like 'GET *:5059/*' }).Count 'geçişten önceki yoklama:'
}

Test 'AC-61 kapsam dışı servis açılmazsa geçiş başlamaz; kapsamdaki de eski sürümle açılır; dış giriş kapalı, müdahale' {
    $case = New-Case -Services @('mdm', 'crm', 'web') -Scope @('crm') -Writers @('mdm', 'crm'); $server = $case.Server
    $server.OnDump = { $server.Health[':5059'] = 500 }.GetNewClosure()
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'NeedsOperator' $result.State; Assert-Equal 'SERVICE_NOT_REOPENED' $result.Code
    Assert-Equal -1 (Get-CallIndex $server 'SetPath') 'geçiş başladı:'
    Assert-Equal 'eski' (Get-Runs $server 'crm'); Assert-Equal 'eski' (Get-Runs $server 'mdm')
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    # Önceden bozuk olan servis engel değildir.
    $case = New-Case -Services @('mdm', 'crm') -Scope @('crm') -NoPlan; $case.Server.Health[':5059'] = 500
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $planId).State
}

Test 'AC-61 plandan sonra bozulan kapsam dışı servis siteyi kapalı bırakmaz: "önceden sağlıklı" taze ölçümdür' {
    # Yayın başlamadan önce ve site açıkken alınan yedek sürerken bozulan servis.
    foreach ($during in $false, $true) {
        $case = New-Case -Services @('mdm', 'crm', 'web') -Scope @('crm') -Writers @('mdm', 'crm') -NoPlan; $server = $case.Server; $server.Oplog = $during
        $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
        if ($during) { $server.OnDump = { $server.Health[':5059'] = 500 }.GetNewClosure() } else { $server.Health[':5059'] = 500 }
        $result = Invoke-ReleaseCore $case.Context $planId
        Assert-Equal 'Succeeded' $result.State "yedek sürerken=$during $($result.Code) $($result.Message):"
        Assert-Equal 200 (Get-OutsideAnswer $server 'web.ornek.test'); Assert-Equal 'yeni' (Get-Runs $server 'crm')
    }
    # Planda bozuk, yayın başlarken sağlıklı olan servis artık "önceden sağlıklı"dır: yedekten sonra açılmazsa geçiş başlamaz.
    $case = New-Case -Services @('mdm', 'crm') -Scope @('crm') -NoPlan; $server = $case.Server; $server.Health[':5059'] = 500
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId; $server.Health.Clear()
    $server.OnDump = { $server.Health[':5059'] = 500 }.GetNewClosure()
    Assert-Equal 'SERVICE_NOT_REOPENED' (Invoke-ReleaseCore $case.Context $planId).Code
}

Test 'AC-61 geri açılırken bir servis açılamazsa ötekiler yine denenir; Clear-ReleaseHold kapalı kalanı açar, kişinin kapattığını adıyla söyler' {
    foreach ($name in 'mdm', 'crm', 'hcm', 'inventory') {
        $case = New-Case -Services @('mdm', 'crm', 'hcm', 'inventory', 'web') -Scope @('mdm', 'crm') -Writers @('mdm', 'crm', 'hcm', 'inventory'); $server = $case.Server
        $start = $case.Context.Sites.StartPool; $stuck = @{ site = "Ornek-$name" }
        $case.Context.Sites.StartPool = { param($Name) if ($Name -ceq $stuck.site) { throw "havuz açılmadı: $Name" }; & $start $Name }.GetNewClosure()
        $server.OnDump = { throw 'disk dolu' }
        $result = Invoke-ReleaseCore $case.Context $case.PlanId
        Assert-Equal 'NeedsOperator' $result.State; Assert-True $result.Message.Contains("havuz açılmadı: Ornek-$name") $result.Message
        foreach ($other in @('mdm', 'crm', 'hcm', 'inventory') -cne $name) { Assert-Equal 'eski' (Get-Runs $server $other) "$name açılamadı, $other denenmedi:" }
        $server.Sites['Ornek-web'].autoStart = $false
        $result = Clear-ReleaseHoldCore $case.Context $true
        Assert-Equal 'SERVICE_UNHEALTHY' $result.Code; Assert-True (($result.Lines -join "`n").Contains("${name}: havuzu açılamadı")) ($result.Lines -join '|')
        $stuck.site = ''
        $result = Clear-ReleaseHoldCore $case.Context $true
        Assert-Equal 'Idle' $result.State $result.Message; Assert-Equal 'eski' (Get-Runs $server $name); Assert-True $server.Sites["Ornek-$name"].autoStart
        Assert-True (($result.Lines -join "`n") -match 'web: .*otomatik başlatması kapalı') ($result.Lines -join '|'); Assert-True (-not $server.Sites['Ornek-web'].autoStart) 'kişinin kapattığı açıldı'
    }
}

Test 'AC-14 yedek alınamazsa geçiş başlamaz; siteler eski sürümle açılır, yarım klasör silinir, bildirim gider' {
    $case = New-Case -Services @('mdm', 'crm', 'web') -Scope @('crm') -Writers @('mdm', 'crm'); $server = $case.Server
    $server.OnDump = { throw 'disk dolu' }
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'Idle' $result.State; Assert-Equal 'BACKUP_FAILED' $result.Code
    foreach ($name in 'mdm', 'crm') { Assert-Equal 'eski' (Get-Runs $server $name) }
    Assert-Equal $case.Before (Get-Bindings $server)
    Assert-Equal 0 @([IO.Directory]::GetDirectories("$($server.Root)\surumler\crm")).Count
    Assert-Equal 'kullanıcı dosyası' (Read-Text "$($server.Root)\kalici\crm\Data\uploads\yuklenen.txt")
    Assert-True $server.Mails[0].Contains('yedek alınamadı') $server.Mails[0]
}

Test 'YARIDA hazırlıkta disk dolarsa ve geçişte dosya kilitliyse eski sürüm çalışır' {
    $case = New-Case; $server = $case.Server
    [IO.File]::Delete("$($server.Root)\ayarlar\crm\appsettings.Production.json"); [IO.File]::Delete("$($server.Root)\canli\crm\appsettings.Production.json")
    # Yeni sürüm klasörünün üstünde aynı adlı dosya: klasör açılamaz.
    Write-TestFile "$($server.Root)\surumler\crm" 'engel'
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    $result = Invoke-ReleaseCore $case.Context $planId
    Assert-Equal 'Idle' $result.State; Assert-Equal 'eski' (Get-Runs $server 'crm')
    $case = New-Case; $server = $case.Server
    $case.Context.Sites.SetPath = { param($Name, $Path) throw 'dosya başka biri tarafından kullanılıyor' }
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'RolledBack' $result.State; Assert-Equal 'eski' (Get-Runs $server 'crm')
}

Test 'YEDEK bağımsız yedek servisleri durdurup alır ve her şeyi eski hâline döndürür' {
    $case = New-Case -Services @('mdm', 'crm', 'web') -Writers @('mdm', 'crm'); $server = $case.Server
    Assert-Stops 'BACKUP_FAILED' { Backup-ReleaseCore $case.Context $false } 'oplog'
    $record = Backup-ReleaseCore $case.Context $true
    Assert-Equal 'offline' $record.mode; Assert-Equal 'Idle' (Get-State $case.Context)
    foreach ($name in 'mdm', 'crm', 'web') { Assert-Equal 'eski' (Get-Runs $server $name) }
    Assert-Equal $case.Before (Get-Bindings $server); Assert-Equal -1 (Get-CallIndex $server 'SetPath')
}

# ---------------------------------------------------------------- AC-64

Test 'AC-64 yayın yalnız 22.00–23.30 arasında ve bitişe 30 dakika kala başlar; saat İstanbul saatidir' {
    $case = New-Case; $server = $case.Server; $day = [DateTime]::new(2027, 1, 5, 0, 0, 0, [DateTimeKind]::Utc)
    $server.Clock = $day.AddHours(18.9); $case.PlanId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId; $server.Calls.Clear()
    foreach ($utc in '18:59', '20:01', '22:30', '10:00') { $server.Clock = $day + [TimeSpan]$utc; Assert-Stops 'OUTSIDE_WINDOW' { Invoke-ReleaseCore $case.Context $case.PlanId } }
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -notlike 'GET *' }).Count
    foreach ($utc in '19:00', '20:00') { $server.Clock = $day + [TimeSpan]$utc; Assert-ReleaseWindow $case.Context }
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
}

Test 'AC-64 yedek kesinti süresini doldurursa geçiş başlamaz; ölçüm yoksa 10 dakika ayrılır' {
    # Süre yedek sürerken dolarsa yedek yarıda durur; yedek bittikten sonra, servisler açılırken dolarsa geçişe girilmez.
    foreach ($row in @(@{ dump = 21; open = 0; state = 'Idle'; code = 'BACKUP_FAILED' }, @{ dump = 15; open = 6; state = 'RolledBack'; code = 'OUTAGE_LIMIT' }, @{ dump = 15; open = 0; state = 'Succeeded'; code = '' })) {
        $case = New-Case -Services @('mdm', 'crm') -Scope @('crm') -Unsafe; $server = $case.Server; $name = "yedek $($row.dump), açılış $($row.open) dakika:"
        $server.OnDump = { $server.Clock = $server.Clock.AddMinutes($row.dump) }.GetNewClosure()
        $start = $case.Context.Sites.StartPool; $case.Context.Sites.StartPool = { param($Name) & $start $Name; if ($Name -ceq 'Ornek-mdm') { $server.Clock = $server.Clock.AddMinutes($row.open) } }.GetNewClosure()
        $result = Invoke-ReleaseCore $case.Context $case.PlanId
        Assert-Equal $row.state $result.State $name; Assert-Equal $row.code $result.Code $name
        if ($row.code) { Assert-Equal -1 (Get-CallIndex $server 'SetPath') $name; Assert-Equal $case.Before (Get-Bindings $server) $name; Assert-Equal 'eski eski' "$(Get-Runs $server 'mdm') $(Get-Runs $server 'crm')" $name }
    }
    # Son ölçülen dönüş 2 dakika: 21 dakikalık yedekten sonra geçişe yer vardır.
    $case = New-Case; $server = $case.Server
    Write-ReleaseJournal $case.Context 'x' 'RolledBack' 'bitis' -Data @{ rollbackMinutes = 2 }
    $server.OnDump = { $server.Clock = $server.Clock.AddMinutes(21) }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $case.Context $case.PlanId).State
}

Test 'AC-64 siteyi kapatmadan hemen önce saat aralığına yeniden bakılır: uzun yedekten sonra geç kalındıysa site hiç kapanmaz' {
    $case = New-Case -Services @('crm', 'web') -Scope @('crm') -NoPlan; $server = $case.Server; $server.Oplog = $true
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId; $server.Calls.Clear()
    $server.OnDump = { $server.Clock = $server.Clock.AddMinutes(75) }.GetNewClosure()
    $result = Invoke-ReleaseCore $case.Context $planId
    Assert-Equal 'Idle' $result.State; Assert-Equal 'OUTSIDE_WINDOW' $result.Code
    Assert-Equal -1 (Get-CallIndex $server 'MoveBindings Ornek-web') 'site kapandı:'; Assert-Equal $case.Before (Get-Bindings $server); Assert-Equal 'eski' (Get-Runs $server 'crm')
}

Test 'AC-64 kesinti süresi belge kopyalanırken de işler: kopya yarıda durur, site eski sürümle açılır' {
    $case = New-Case; $server = $case.Server; $seen = @{ dumped = $false; copied = 0 }
    foreach ($i in 1..9) { Write-TestFile "$($server.Root)\belgeler\b$i.pdf" "belge $i" }
    $server.OnDump = { $seen.dumped = $true }.GetNewClosure()
    # Her belgenin kopyası 5 dakika sürer; sınır 20 dakikadır.
    $case.Context.FreeBytes = { param($Path) if ($seen.dumped) { $seen.copied++; $server.Clock = $server.Clock.AddMinutes(5) }; $server.FreeBytes }.GetNewClosure()
    $result = Invoke-ReleaseCore $case.Context $case.PlanId
    Assert-Equal 'BACKUP_FAILED' $result.Code $result.Message; Assert-True $result.Message.Contains('kesinti süresi doldu') $result.Message
    Assert-True ($seen.copied -le 4) "süre dolduktan sonra $($seen.copied) belge kopyalandı"
    Assert-Equal 'Idle' $result.State; Assert-Equal 'eski' (Get-Runs $server 'crm'); Assert-Equal $case.Before (Get-Bindings $server)
}

Test 'AC-64 süre geçiş sırasında dolarsa safe geri döner, başlamış unsafe müdahaleye geçer' {
    foreach ($row in @(@{ unsafe = $false; state = 'RolledBack' }, @{ unsafe = $true; state = 'NeedsOperator' })) {
        $case = New-Case -Services @('mdm', 'crm') -Unsafe:$row.unsafe; $server = $case.Server
        $start = $case.Context.Sites.StartPool; $seen = @{ late = $false }
        $case.Context.Sites.StartPool = { param($Name) & $start $Name; if ($Name -ceq 'Ornek-mdm' -and -not $seen.late) { $seen.late = $true; $server.Clock = $server.Clock.AddMinutes(20) } }.GetNewClosure()
        $result = Invoke-ReleaseCore $case.Context $case.PlanId
        Assert-Equal $row.state $result.State "unsafe=$($row.unsafe) $($result.Code):"; Assert-Equal 'OUTAGE_LIMIT' $result.Code
        Assert-Equal 'eski' (Get-SiteVersion $server 'crm')
    }
}
