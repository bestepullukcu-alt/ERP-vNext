# DL-3: yedek, sunucu dışı şifreli kopya, geri yükleme denemesi, temizlik, bildirim, bağlı uygulamalar.

function Stop-TestWriters { param($Server) foreach ($name in @($Server.Sites.Keys)) { $Server.Sites[$name].state = 'Stopped'; $Server.Sites[$name].runs = '' } }
function New-TestKey {
    # Yalnız testin anahtarı: açık anahtar dosyası sunucuya, özel anahtar bellekte.
    param($Server)
    $rsa = New-Object Security.Cryptography.RSACng(2048)
    $request = New-Object Security.Cryptography.X509Certificates.CertificateRequest('CN=ornek-yedek', $rsa, [Security.Cryptography.HashAlgorithmName]::SHA256, [Security.Cryptography.RSASignaturePadding]::Pkcs1)
    $certificate = $request.CreateSelfSigned([DateTimeOffset]::UtcNow.AddDays(-1), [DateTimeOffset]::UtcNow.AddDays(1))
    [IO.File]::WriteAllBytes("$($Server.Root)\ayarlar\yedek.cer", $certificate.Export([Security.Cryptography.X509Certificates.X509ContentType]::Cert))
    return $certificate
}
function New-OfflineBackup { param($Server, [string]$Id = '20270105-1-aaaaaaaaa') Stop-TestWriters $Server; return New-ReleaseBackup (New-TestContext $Server) $Id 'offline' }

# ---------------------------------------------------------------- AC-14 / AC-15

Test 'AC-14 çevrimdışı yedek alınır, sonuna kadar okunur, özeti ve belge sayıları yazılır' {
    $server = New-TestServer; $server.Data['ornek.bos'] = 0
    $record = New-OfflineBackup $server
    Assert-Equal '20270105-1-aaaaaaaaa__20270105191000' $record.backupId
    Assert-Equal 'ornek.bos=0,ornek.kayitlar=3' (@($record.servers[0].collections | ForEach-Object { "$($_.name)=$($_.documents)" }) -join ',')
    $folder = "$($server.Root)\yedekler\$($record.backupId)"
    Assert-Equal (Get-FileSha256 "$folder\ana.arsiv.gz") $record.servers[0].sha256
    Assert-Equal $record.databaseBytes (Get-LastBackupBytes (New-TestContext $server))
    # Toplam, belge kopyasını da sayar.
    $documents = [long](@($record.documents | ForEach-Object { $_.bytes }) | Measure-Object -Sum).Sum
    Assert-True ($documents -gt 0); Assert-Equal ($record.databaseBytes + $documents) $record.bytes
}

Test 'AC-14 yazan servis durmadan çevrimdışı yedek alınmaz; oplog yoksa çevrimiçi yedek alınmaz' {
    $server = New-TestServer
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup (New-TestContext $server) 'x' 'offline' } 'crm'
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -like 'yedek *' }).Count 'yedek yine de başladı:'
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup (New-TestContext $server) 'x' 'online' } 'oplog'
    $server.Oplog = $true
    $record = New-ReleaseBackup (New-TestContext $server) 'x' 'online'
    Assert-Equal $true $record.servers[0].oplog; Assert-Equal 0 @($record.servers[0].collections | Where-Object { $_.name -like '.*' }).Count 'oplog koleksiyon sayıldı:'
}

Test 'AC-14 veri tabanı eksikse BACKUP_FAILED; yarım yedek klasörü kalmaz' {
    $server = New-TestServer; Stop-TestWriters $server
    $server.SettingsObject.mongoServers[0].databases = @('ornek', 'ikinci'); Save-TestSettings $server
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup (New-TestContext $server) 'x' 'offline' } 'ikinci'
    $server.Data['ikinci.kayit'] = 1
    $context = New-TestContext $server
    $context.MongoDump = { param($Mongo, $File, $Oplog) $less = New-Object 'System.Collections.Generic.Dictionary[string,int]'; $less['ornek.kayitlar'] = 3; [TestArchive]::Write($File, $less, $false) }
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $context 'x' 'offline' } 'ikinci'
    $context.MongoDump = { param($Mongo, $File, $Oplog) [IO.File]::WriteAllText($File, 'yarım'); throw 'yer kalmadı' }
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $context 'x' 'offline' } 'yer kalmadı'
    Assert-Equal 0 @([IO.Directory]::GetDirectories("$($server.Root)\yedekler")).Count 'yarım klasör:'
}

Test 'AC-15 sonu kesik, bozuk ya da koleksiyonu eksik yedek kabul edilmez' {
    $server = New-TestServer; Stop-TestWriters $server
    $server.Data['ornek.ikinci'] = 40
    foreach ($case in @(
            @{ n = 'sonu kesik'; d = { param($File) $bytes = [IO.File]::ReadAllBytes($File); [IO.File]::WriteAllBytes($File, $bytes[0..($bytes.Length - 40)]) } }
            @{ n = 'yarısı'; d = { param($File) $bytes = [IO.File]::ReadAllBytes($File); [IO.File]::WriteAllBytes($File, $bytes[0..([int]($bytes.Length / 2))]) } }
            @{ n = 'boş'; d = { param($File) [IO.File]::WriteAllBytes($File, @()) } }
            @{ n = 'kapanmayan koleksiyon'; d = { param($File) [TestArchive]::Write($File, $server.Data, $false, 'ornek.ikinci') } }
            @{ n = 'içeriği bozuk'; d = { param($File) [TestArchive]::Write($File, $server.Data, $false, '!ornek.ikinci') } }
            @{ n = 'eksik koleksiyon'; d = { param($File) $less = New-Object 'System.Collections.Generic.Dictionary[string,int]'; $less['ornek.kayitlar'] = 3; [TestArchive]::Write($File, $less, $false) } })) {
        $context = New-TestContext $server
        $context.MongoDump = { param($Mongo, $File, $Oplog) [TestArchive]::Write($File, $server.Data, $false); & $case.d $File }
        try { New-ReleaseBackup $context 'x' 'offline' | Out-Null; throw "kabul edildi: $($case.n)" } catch { Assert-Equal 'BACKUP_FAILED' (Get-ErrorCode $_) "$($case.n): $($_.Exception.Message)" }
    }
}

# ---------------------------------------------------------------- AC-16 / 17 / 18

Test 'AC-16 belgeler ve yüklenen dosyalar yedeğe eklenir; kaynak değişmez, kaynakta silinen yedekte kalır' {
    $server = New-TestServer
    Write-TestFile "$($server.Root)\belgeler\2027\sözleşme ığüş.pdf" 'belge'
    Write-TestFile "$($server.Root)\belgeler\silinecek.pdf" 'silinecek'
    $before = Get-FolderSnapshot "$($server.Root)\belgeler"
    [void](New-OfflineBackup $server)
    Assert-Equal $before (Get-FolderSnapshot "$($server.Root)\belgeler") 'kaynak değişti:'
    Assert-Equal 'belge' (Read-Text "$($server.Root)\yedekler\belgeler\platform\2027\sözleşme ığüş.pdf")
    Assert-Equal 'kullanıcı dosyası' (Read-Text "$($server.Root)\yedekler\yuklenen\crm\yuklenen.txt")
    [IO.File]::Delete("$($server.Root)\belgeler\silinecek.pdf")
    $server.Clock = $server.Clock.AddDays(1)
    [void](New-OfflineBackup $server)
    Assert-Equal 'silinecek' (Read-Text "$($server.Root)\yedekler\belgeler\platform\silinecek.pdf") 'silinen dosya yedekte:'
    [Diten.Release.PathTools]::DeleteTree("$($server.Root)\belgeler")
    Assert-Stops 'BACKUP_FAILED' { New-OfflineBackup $server 'y' }
}

function New-OldVersion { param($Server, [string]$Name, [int]$Age) $path = "$($Server.Root)\surumler\crm\20270101-$Age-$((Get-TextSha256 $Name).Substring(0, 9))"; Write-TestFile "$path\uygulama.dll" $Name; [IO.Directory]::SetCreationTimeUtc($path, [DateTime]::UtcNow.AddDays(-$Age)); return $path }

Test 'AC-17 temizlik çalışan, önceki sürümü, son doğrulanmış ve alındısız yedeği silmez' {
    $server = New-TestServer
    $running = New-OldVersion $server 'calisan' 9; $previous = New-OldVersion $server 'onceki' 8; $old = New-OldVersion $server 'eski' 7
    $new = New-OldVersion $server 'yeni1' 2; [void](New-OldVersion $server 'yeni2' 1)
    $server.Sites['Ornek-crm'].path = $running
    $context = New-TestContext $server
    Write-ReleaseJournal $context 'x' 'Succeeded' 'bitis' -Data @{ previous = @{ crm = @{ path = $previous } } }
    $records = foreach ($i in 0..4) { $server.Clock = $server.Clock.AddHours(1); New-OfflineBackup $server "b$i" }
    [void](New-TestKey $server)
    foreach ($i in 0, 1) { $sealed = Protect-ReleaseBackup $context $records[$i].backupId; [IO.File]::Copy((Confirm-SealedCopy $sealed $server.Clock), "$($server.Root)\yedekler\$($records[$i].backupId)\alindi.json") }
    # 1 numaralı yedeğin alındısı başka yedeğindir: sayılmaz.
    [IO.File]::Copy("$($server.Root)\yedekler\$($records[0].backupId)\alindi.json", "$($server.Root)\yedekler\$($records[1].backupId)\alindi.json", $true)
    # En yeni iki yedek "doğrulanmamış": son doğrulanmış yedek 2 numaradır ve alındısı vardır.
    foreach ($i in 3, 4) { $path = "$($server.Root)\yedekler\$($records[$i].backupId)\yedek.json"; Write-TestFile $path ((Read-Text $path) -replace '"verified":\s*true', '"verified": false') }
    $sealed = Protect-ReleaseBackup $context $records[2].backupId; [IO.File]::Copy((Confirm-SealedCopy $sealed $server.Clock), "$($server.Root)\yedekler\$($records[2].backupId)\alindi.json")
    [void](Remove-OldFiles $context)
    foreach ($path in @($running, $previous, $new)) { Assert-True (Test-Path $path) "silindi: $path" }
    Assert-True (-not (Test-Path $old)) 'eski sürüm kaldı'
    Assert-True (-not (Test-Path "$($server.Root)\yedekler\$($records[0].backupId)")) 'alındısı olan eski yedek kaldı'
    Assert-True (Test-Path "$($server.Root)\yedekler\$($records[1].backupId)") 'alındısı geçersiz yedek silindi'
    Assert-True (Test-Path "$($server.Root)\yedekler\$($records[2].backupId)") 'son doğrulanmış yedek silindi'
}

Test 'AC-16 değişen belgenin eski hâli, ondan eski yedek kaldıkça durur; son eski yedek silinince o da silinir' {
    $server = New-TestServer; $context = New-TestContext $server; [void](New-TestKey $server); $file = "$($server.Root)\belgeler\a.pdf"
    $ids = foreach ($i in 0..4) { Write-TestFile $file ('x' * ($i + 1)); $server.Clock = $server.Clock.AddHours(1); (New-OfflineBackup $server "b$i").backupId }
    $old = { param($Id) [IO.Directory]::Exists("$($server.Root)\yedekler\eski\$Id") }
    foreach ($i in 1..4) { Assert-True (& $old $ids[$i]) "$i. yedek eski hâli saklamadı" }
    # 0 numaranın alındısı yok, silinmez; 1 ve 2 silinir. 1 ve 2'nin sakladıkları 0 numaraya hâlâ gerekir.
    foreach ($i in 1, 2) { $sealed = Protect-ReleaseBackup $context $ids[$i]; [IO.File]::Copy((Confirm-SealedCopy $sealed $server.Clock), "$($server.Root)\yedekler\$($ids[$i])\alindi.json") }
    [void](Remove-OldFiles $context)
    Assert-Equal "$($ids[0]),$($ids[3]),$($ids[4])" (@(Get-Backups $context | ForEach-Object { $_.Record.backupId } | Sort-Object) -join ',')
    foreach ($i in 1..4) { Assert-True (& $old $ids[$i]) "$i numaranın sakladığı erken silindi" }
    $sealed = Protect-ReleaseBackup $context $ids[0]; [IO.File]::Copy((Confirm-SealedCopy $sealed $server.Clock), "$($server.Root)\yedekler\$($ids[0])\alindi.json")
    [void](Remove-OldFiles $context)
    foreach ($i in 1, 2) { Assert-True (-not (& $old $ids[$i])) "$i numaranın sakladığı kaldı" }
    Assert-True (& $old $ids[4]) 'kalan yedeklerin arasındaki silindi'; Assert-Equal 'xxxxx' (Read-Text "$($server.Root)\yedekler\belgeler\platform\a.pdf")
}

Test 'AC-17 yer yetmiyorsa hiçbir şey silinmez, plan durur' {
    $server = New-TestServer; $package = New-TestPackage $server
    foreach ($i in 1..5) { [void](New-OldVersion $server "v$i" $i) }
    $server.FreeBytes = 10MB
    $before = Get-FolderSnapshot "$($server.Root)\surumler"
    Assert-Stops 'DISK_SPACE_LOW' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') }
    Assert-Equal $before (Get-FolderSnapshot "$($server.Root)\surumler")
}

Test 'AC-18 eski sürüm silinince bağlı yüklenen dosyalar ve günlükler yerinde kalır; gerçek dosyası olan klasör silinmez' {
    $server = New-TestServer
    $old = @(foreach ($i in 1..4) { New-OldVersion $server "v$i" $i })
    $linked = $old[3]; [void][IO.Directory]::CreateDirectory("$linked\Data")
    New-Junction "$linked\Data\uploads" "$($server.Root)\kalici\crm\Data\uploads"; New-Junction "$linked\logs" "$($server.Root)\kalici\crm\logs"
    Write-TestFile "$($old[2])\Data\uploads\unutulan.txt" 'gerçek dosya'
    $kept = Get-FolderSnapshot "$($server.Root)\kalici"
    [void](Remove-OldFiles (New-TestContext $server))
    Assert-True (-not (Test-Path $linked)) 'bağlantılı eski sürüm silinmedi'
    Assert-Equal $kept (Get-FolderSnapshot "$($server.Root)\kalici") 'kalıcı dosyalar gitti:'
    Assert-True (Test-Path "$($old[2])\Data\uploads\unutulan.txt") 'gerçek dosyası olan sürüm silindi'
}

# ---------------------------------------------------------------- AC-19 / 20

Test 'AC-19 sunucu dışı kopya şifrelidir; özet tutarsa alındı yazılır, tutmazsa yazılmaz' {
    $server = New-TestServer; $key = New-TestKey $server
    Write-TestFile "$($server.Root)\belgeler\a.txt" 'mavi-kelebek-42'
    $record = New-OfflineBackup $server
    $sealed = Protect-ReleaseBackup (New-TestContext $server) $record.backupId
    $names = @(Get-RelativeFiles $sealed)
    Assert-Equal 'ana.arsiv.gz.sifreli,belgeler.zip.sifreli,liste.json,yedek.json.sifreli' ($names -join ',')
    foreach ($name in $names | Where-Object { $_ -ne 'liste.json' }) {
        $bytes = [IO.File]::ReadAllBytes("$sealed\$name")
        Assert-Equal 'DITEN-YEDEK-1' ([Text.Encoding]::ASCII.GetString($bytes, 0, 13)) "$name şifresiz:"
        Assert-True (-not [Text.Encoding]::ASCII.GetString($bytes).Contains('mavi-kelebek-42')) "$name içinde açık veri"
    }
    $away = Join-Path (New-TestFolder) 'kopya'; Copy-Item $sealed $away -Recurse
    $receipt = Read-JsonFile (Confirm-SealedCopy $away $server.Clock)
    Assert-Equal $record.backupId $receipt.backupId
    $plain = Join-Path (New-TestFolder) 'a.gz'
    [Diten.Release.SealedWriter]::OpenFile("$away\ana.arsiv.gz.sifreli", $plain, $key)
    Assert-Equal $record.servers[0].sha256 (Get-FileSha256 $plain) 'açılan yedek:'
    [Diten.Release.SealedWriter]::OpenFile("$away\belgeler.zip.sifreli", "$plain.zip", $key)
    $zip = [IO.Compression.ZipFile]::OpenRead("$plain.zip"); try { Assert-Equal 'belgeler/platform/a.txt,yuklenen/crm/yuklenen.txt' (@($zip.Entries | ForEach-Object { $_.FullName } | Sort-Object) -join ',') } finally { $zip.Dispose() }
    [IO.File]::Delete("$away\alindi.json")
    $bytes = [IO.File]::ReadAllBytes("$away\ana.arsiv.gz.sifreli"); $bytes[$bytes.Length - 50] = $bytes[$bytes.Length - 50] -bxor 1; [IO.File]::WriteAllBytes("$away\ana.arsiv.gz.sifreli", $bytes)
    Assert-Stops 'COPY_DAMAGED' { Confirm-SealedCopy $away $server.Clock }
    Assert-True (-not (Test-Path "$away\alindi.json")) 'bozuk kopyaya alındı yazıldı'
    Assert-Stops 'UNEXPECTED_ERROR' { [Diten.Release.SealedWriter]::OpenFile("$away\ana.arsiv.gz.sifreli", "$plain.2", $key) }
    Assert-True (-not (Test-Path "$plain.2")) 'bozuk kopya açıldı'
}

Test 'AC-19 özel anahtar içeren sertifika sunucuda kabul edilmez' {
    $server = New-TestServer; $key = New-TestKey $server
    $record = New-OfflineBackup $server
    [IO.File]::WriteAllBytes("$($server.Root)\ayarlar\yedek.cer", $key.Export([Security.Cryptography.X509Certificates.X509ContentType]::Pfx))
    Assert-Stops 'BACKUP_KEY_ON_SERVER' { Protect-ReleaseBackup (New-TestContext $server) $record.backupId }
}

Test 'AC-20 geri yükleme denemesini yayın, toparlanma ve geri alma yollarının hiçbiri çağırmaz' {
    $restore = @('Test-RestoreCore', 'Compare-RestoredCounts', 'Assert-RestoreTarget')
    foreach ($file in (Get-ChildItem -LiteralPath $script:ToolRoot -Recurse | Where-Object { $_.Extension -in '.ps1', '.psm1' -and $_.FullName -notlike '*\tests\*' -and $_.Name -ne 'Test-Restore.ps1' })) {
        $tokens = $null; $errors = $null
        $tree = [Management.Automation.Language.Parser]::ParseFile($file.FullName, [ref]$tokens, [ref]$errors)
        foreach ($call in $tree.FindAll({ param($n) $n -is [Management.Automation.Language.CommandAst] }, $true)) {
            $owner = $call.Parent; while ($owner -and $owner -isnot [Management.Automation.Language.FunctionDefinitionAst]) { $owner = $owner.Parent }
            if ($owner -and $owner.Name -ceq 'Test-RestoreCore') { continue }
            Assert-True ($restore -cnotcontains $call.GetCommandName()) "$($file.Name): $($call.Extent.Text)"
            Assert-True ($call.Extent.Text -notmatch 'mongorestore|Test-Restore\.ps1') "$($file.Name): $($call.Extent.Text)"
        }
    }
}

# ---------------------------------------------------------------- gerçek Mongo ile (AC-14, 15, 20, 21)

# ---------------------------------------------------------------- yer, klasörler, yarım kalanlar

function Get-BackupFolders { param($Server) return @([IO.Directory]::GetDirectories("$($Server.Root)\yedekler") | Where-Object { [IO.Path]::GetFileName($_) -match '__' }) }

Test 'YER yedek, ölçülen veri tabanı + yeni belgeler + ayrılan pay sığmıyorsa hiç başlamaz; ilk yedekte ihtiyaç sıfır sayılmaz' {
    $server = New-TestServer; Stop-TestWriters $server; $server.DatabaseBytes = 3GB
    [IO.File]::WriteAllBytes("$($server.Root)\belgeler\buyuk.bin", (New-Object byte[] 5MB))
    $limit = 1GB + 3GB + 5MB + (New-Object IO.FileInfo("$($server.Root)\kalici\crm\Data\uploads\yuklenen.txt")).Length
    $server.FreeBytes = $limit - 1
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup (New-TestContext $server) 'x' 'offline' } 'yer yetmiyor'
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -like 'yedek *' }).Count 'yer yokken yedek başladı:'
    Assert-Stops 'DISK_SPACE_LOW' { New-ReleasePlanCore (New-TestContext $server) (New-TestPackage $server) @('crm') }
    $server.FreeBytes = $limit
    [void](New-ReleaseBackup (New-TestContext $server) 'x' 'offline')
    # Belgeler artık yedekte: yeniden yer istemez.
    $server.FreeBytes = 1GB + 3GB; $server.Clock = $server.Clock.AddHours(1)
    [void](New-ReleaseBackup (New-TestContext $server) 'x' 'offline')
}

Test 'YER veri tabanı boyutu ölçülemiyorsa yedek başlamaz, plan çıkmaz' {
    $server = New-TestServer; $server.DatabaseBytes = 0
    Assert-Stops 'DATABASE_SIZE_UNKNOWN' { New-ReleasePlanCore (New-TestContext $server) (New-TestPackage $server) @('crm') }
    Stop-TestWriters $server
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup (New-TestContext $server) 'x' 'offline' } 'ölçülemedi'
}

function New-SlowDumpCase {
    # Yedek aracı hiç bitmez; gerçek süreç, gerçek dosya.
    $server = New-TestServer; Stop-TestWriters $server
    $tool = Join-Path (New-TestFolder) 'mongodump.exe'; [IO.File]::Copy((Get-FakeSiteExe), $tool)
    $server.SettingsObject.paths.mongodump = $tool; Save-TestSettings $server
    $context = New-TestContext $server
    $context.MongoDump = { param($Mongo, $File, $Oplog) Invoke-MongoDump $context $Mongo $File $Oplog }.GetNewClosure()
    return @{ Server = $server; Context = $context; Tool = $tool }
}
function Assert-DumpGone { param($Case) Assert-Equal 0 @(Get-BackupFolders $Case.Server).Count 'yarım yedek kaldı:'; Assert-Equal 0 @([Diten.Release.FileUsers]::Of($Case.Tool)).Count 'yedek aracı çalışıyor:' }

Test 'YER döküm sürerken boş yer ayrılan payın altına inerse araç durdurulur, yarım yedek silinir' {
    $case = New-SlowDumpCase; $server = $case.Server
    $case.Context.FreeBytes = { param($Path) if (@(Get-BackupFolders $server | Where-Object { Test-Path "$_\ana.arsiv.gz" }).Count -gt 0) { [long]1GB - 1 } else { [long]100GB } }.GetNewClosure()
    $module = Get-Module DitenRelease; & $module { $script:MongoToolMinutes = 0.5 }
    try { Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $case.Context 'x' 'offline' } 'yer yetmiyor' } finally { & $module { $script:MongoToolMinutes = 180 } }
    Assert-DumpGone $case
}

Test 'SÜRE yedek aracı süresinde bitmezse durdurulur; ayar dosyasını yalnız yazan hesap, yöneticiler ve sistem okur' {
    $case = New-SlowDumpCase; $module = Get-Module DitenRelease
    & $module { $script:MongoToolMinutes = 0.03 }
    try { Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $case.Context 'x' 'offline' } 'dakikada bitmedi' } finally { & $module { $script:MongoToolMinutes = 180 } }
    Assert-DumpGone $case
    $security = New-Object Security.AccessControl.FileSecurity; $security.SetSecurityDescriptorSddlForm((Read-Text (Join-Path (Split-Path $case.Tool -Parent) 'izin.txt')))
    Assert-True $security.AreAccessRulesProtected 'izinler üst klasörden geliyor'
    $allowed = @([Security.Principal.WindowsIdentity]::GetCurrent().User.Value, 'S-1-5-18', 'S-1-5-32-544')
    foreach ($rule in $security.GetAccessRules($true, $true, [Security.Principal.SecurityIdentifier])) { Assert-True ($allowed -ccontains $rule.IdentityReference.Value) "okuyabiliyor: $($rule.IdentityReference.Value)" }
}

Test 'YARIM ölen yedekten kalan klasör ve ayar dosyası sonraki komutta silinir; tam yedek ve kişinin klasörü kalır' {
    $server = New-TestServer; $record = New-OfflineBackup $server; $root = "$($server.Root)\yedekler"
    Write-TestFile "$root\elle-yedek__20270104120000\ana.arsiv.gz" 'yarım'; Write-TestFile "$root\elle-yedek__20270104120000\mongo-ayar.yarim" 'uri'
    Write-TestFile "$root\$($record.backupId)\mongo-ayar.yarim" 'uri'; Write-TestFile "$root\kisinin-klasoru\not.txt" 'kalsın'
    (Enter-ReleaseLock (New-TestContext $server)).Dispose()
    Assert-True (-not (Test-Path "$root\elle-yedek__20270104120000")) 'yarım yedek kaldı'
    Assert-True (-not (Test-Path "$root\$($record.backupId)\mongo-ayar.yarim")) 'ayar dosyası kaldı'
    Assert-True ((Test-Path "$root\$($record.backupId)\yedek.json") -and (Test-Path "$root\kisinin-klasoru\not.txt") -and (Test-Path "$root\yuklenen\crm\yuklenen.txt"))
    # Silinemezse komut yine koşar, olay günlüğüne yazılır.
    Write-TestFile "$root\elle-yedek__20270104130000\ana.arsiv.gz" 'yarım'
    $held = [IO.File]::Open("$root\elle-yedek__20270104130000\ana.arsiv.gz", 'Open', 'Read', 'None')
    try { (Enter-ReleaseLock (New-TestContext $server)).Dispose() } finally { $held.Dispose() }
    Assert-Equal 1 $server.Events.Count
}

Test 'KLASÖR dört klasör aynı, iç içe ya da canlı siteyle çakışıksa SETTINGS_INVALID' {
    foreach ($case in @(@('packages', 'surumler'), @('backups', 'surumler\yedek'), @('state', 'yedekler'), @('releases', 'durum\..\paketler\x'), @('backups', 'canli'), @('backups', 'canli\crm'), @('state', 'canli\crm\durum'), @('releases', 'canli'), @('packages', 'canli\bakim'))) {
        $server = New-TestServer; $server.SettingsObject.paths.($case[0]) = "$($server.Root)\$($case[1])"; Save-TestSettings $server
        try { Assert-Stops 'SETTINGS_INVALID' { New-TestContext $server } } catch { throw "$($case -join ' = '): $_" }
    }
    $server = New-TestServer; $server.SettingsObject.paths.backups = 'yedekler'; Save-TestSettings $server
    Assert-Stops 'SETTINGS_INVALID' { New-TestContext $server } 'tam yol'
    # Aracın yayınladığı site sürümler klasöründedir; o kabul edilir.
    $server = New-TestServer; $server.Sites['Ornek-crm'].path = New-OldVersion $server 'yayindaki' 3; [void](New-TestContext $server)
}

Test 'KLASÖR canlı site klasörü korunur; temizlik kişinin klasörüne dokunmaz' {
    $server = New-TestServer; $live = New-OldVersion $server 'calisan' 9; $server.Sites['Ornek-crm'].path = $live
    $context = New-TestContext $server
    Assert-Stops 'PROTECTED_PATH' { Remove-ToolFolder $context $live }
    Assert-Stops 'PROTECTED_PATH' { Write-ToolFile $context "$live\x.txt" 'x' }
    Assert-Stops 'PROTECTED_PATH' { Remove-ToolFolder $context "$($server.Root)\surumler\crm" }
    foreach ($i in 1..4) { [void](New-OldVersion $server "v$i" $i) }
    $own = @(foreach ($name in 'surumler\crm\elle-kopya', 'paketler\elle-kopya') { $path = "$($server.Root)\$name"; Write-TestFile "$path\a.txt" 'a'; [IO.Directory]::SetCreationTimeUtc($path, [DateTime]::UtcNow.AddDays(-30)); $path })
    foreach ($i in 1..3) { $path = "$($server.Root)\paketler\20270101-$i-aaaaaaaaa"; Write-TestFile "$path\a.txt" 'a'; [IO.Directory]::SetCreationTimeUtc($path, [DateTime]::UtcNow.AddDays(-$i)) }
    [void](Remove-OldFiles $context)
    foreach ($path in $own + $live) { Assert-True (Test-Path $path) "silindi: $path" }
    Assert-Equal 3 @([IO.Directory]::GetDirectories("$($server.Root)\paketler")).Count 'eski paket silinmedi:'
}

Test 'YAZAN servis listesi boş, katalogda yok ya da sitesi yazılı değilse ayar okunmaz; sitesi sunucuda yoksa yedek alınmaz' {
    foreach ($case in @(@{ w = @(); t = 'boş' }, @{ w = @('crmm'); t = 'crmm' }, @{ w = @('crm', 'CRM'); t = 'CRM' }, @{ w = @('hcm'); t = 'sitesi' })) {
        $server = New-TestServer; $server.SettingsObject.mongoServers[0].writers = $case.w; Save-TestSettings $server
        Assert-Stops 'SETTINGS_INVALID' { New-TestContext $server } $case.t
    }
    $server = New-TestServer; $context = New-TestContext $server; $server.Sites.Remove('Ornek-crm')
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $context 'x' 'offline' } 'ölçülemedi: crm'
}

Test 'YAZAN servis döküm sürerken açılırsa yedek kabul edilmez' {
    $server = New-TestServer; Stop-TestWriters $server
    $server.OnDump = { $server.Sites['Ornek-crm'].state = 'Started' }
    Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup (New-TestContext $server) 'x' 'offline' } 'crm'
}

Test 'KOPYA değişen dosyanın eskisi saklanır; kopya özetle doğrulanır; kopya sürerken eklenen dosya yedeği bozmaz' {
    $server = New-TestServer; $path = "$($server.Root)\belgeler\a.txt"; Write-TestFile $path 'birinci'
    [void](New-OfflineBackup $server)
    # Aynı boy, yeni zaman: yine de kopyalanır.
    Write-TestFile $path 'ikinci.'; [IO.File]::SetLastWriteTimeUtc($path, [DateTime]::UtcNow.AddHours(1)); $server.Clock = $server.Clock.AddDays(1)
    $server.SettingsObject.documentRoots[0].path = "$($server.Root)\belgeler\"; Save-TestSettings $server
    $record = New-OfflineBackup $server
    Assert-Equal 'ikinci.' (Read-Text "$($server.Root)\yedekler\belgeler\platform\a.txt")
    Assert-Equal 'birinci' (Read-Text "$($server.Root)\yedekler\eski\$($record.backupId)\belgeler\platform\a.txt") 'eskisi:'
    # Dosya kopyalanırken biri sürekli yenisini ekler.
    Write-TestFile "$($server.Root)\belgeler\b.txt" 'yeni'; $server.Clock = $server.Clock.AddDays(1)
    $context = New-TestContext $server; $free = $context.FreeBytes; $seen = @{ n = 0 }
    $context.FreeBytes = { param($Path) $seen.n++; Write-TestFile "$($server.Root)\belgeler\eklenen-$($seen.n).txt" 'kopya sürerken'; & $free $Path }.GetNewClosure()
    [void](New-ReleaseBackup $context 'z' 'offline')
    Assert-Equal 'yeni' (Read-Text "$($server.Root)\yedekler\belgeler\platform\b.txt")
}

Test 'KOPYA kaynak okunurken hep değişiyorsa yedek kabul edilmez' {
    $server = New-TestServer; Stop-TestWriters $server; $path = "$($server.Root)\belgeler\a.txt"; Write-TestFile $path 'a'
    $context = New-TestContext $server; $module = Get-Module DitenRelease; $seen = @{ n = 0 }
    & $module { $script:RealSha = ${function:Get-FileSha256} }
    & $module { param($seen) $script:Seen = $seen; Set-Item function:script:Get-FileSha256 { param([string]$Path) if ($Path -like '*\yedekler\belgeler\*.yarim') { $script:Seen.n++; return 'baska' }; & $script:RealSha $Path } } $seen
    try { Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $context 'x' 'offline' } 'özeti kaynakla tutmuyor' } finally { & $module { Set-Item function:script:Get-FileSha256 $script:RealSha } }
    Assert-Equal 3 $seen.n 'deneme sayısı:'
    Assert-True (-not (Test-Path "$($server.Root)\yedekler\belgeler\platform\a.txt")) 'doğrulanmayan kopya adını aldı'
}

Test 'DENEME çalışma klasörü tam yol ister; kişinin klasörünü silmez' {
    $key = New-TestKey (New-TestServer); $old = [IO.Directory]::GetCurrentDirectory(); $home2 = New-TestFolder
    try {
        [IO.Directory]::SetCurrentDirectory($home2)
        foreach ($name in 'deneme', '.\deneme', '\deneme', 'C:deneme') { Assert-Stops 'RESTORE_FOLDER_INVALID' { Test-RestoreCore 'C:\yok' $key 'mongod.exe' 'mongorestore.exe' $name } }
        Assert-Equal 0 @([IO.Directory]::GetFileSystemEntries($home2)).Count
    }
    finally { [IO.Directory]::SetCurrentDirectory($old) }
    $folder = New-TestFolder; Write-TestFile "$folder\kisi.txt" 'kalsın'
    Assert-Stops 'RESTORE_TARGET_NOT_EMPTY' { Test-RestoreCore 'C:\yok' $key 'mongod.exe' 'mongorestore.exe' $folder }
    Assert-Equal 'kalsın' (Read-Text "$folder\kisi.txt")
    # Deneme sürerken aynı klasöre konan kişi dosyası da silinmez.
    $work = "$folder\is"; $context = @{ n = 0 }
    $clock = { if ($context.n++ -eq 0) { Write-TestFile "$work\kisi.txt" 'kalsın' }; [DateTime]::UtcNow }
    Remove-Item "$work" -Recurse -ErrorAction SilentlyContinue
    try { Test-RestoreCore 'C:\yok' $key 'mongod.exe' 'mongorestore.exe' $work $clock | Out-Null } catch { }
    Assert-Equal 'kalsın' (Read-Text "$work\kisi.txt") 'kişinin dosyası gitti:'
    Assert-Equal 1 @([IO.Directory]::GetFileSystemEntries($work)).Count 'aracın klasörü kaldı:'
}

# Aşağısı gerçek mongod ve Mongo araçları ister.
$mongod = $env:DITEN_TEST_MONGOD
$tools = if ($env:DITEN_TEST_MONGO_TOOLS) { $env:DITEN_TEST_MONGO_TOOLS } elseif (Test-Path 'C:\Program Files\MongoDB\Tools\100\bin') { 'C:\Program Files\MongoDB\Tools\100\bin' } else { $null }
if (-not $mongod -or -not $tools) { Skip-Test 'MONGO gerçek yedek ve geri yükleme' 'DITEN_TEST_MONGOD ya da mongodump yok' }
else {
    function Start-TestMongo { param([switch]$ReplicaSet, [switch]$Auth, [string]$Data = (New-TestFolder)) $port = Get-FreePort; [void](Start-TestProcess $mongod "--dbpath `"$Data`" --port $port --bind_ip 127.0.0.1 --logpath `"$Data\mongod.log`" --wiredTigerCacheSizeGB 0.25$(if ($ReplicaSet) { ' --replSet rs0' })$(if ($Auth) { ' --auth' })"); Wait-Port $port; if ($ReplicaSet) { [void](Send-Mongo $port 'admin' ([ordered]@{ replSetInitiate = [ordered]@{ _id = 'rs0'; members = @([ordered]@{ _id = 0; host = "127.0.0.1:$port" }) } })); for ($i = 0; $i -lt 60; $i++) { if ((Send-Mongo $port 'admin' ([ordered]@{ hello = 1 })).isWritablePrimary) { break }; Start-Sleep -Milliseconds 500 } }; return $port }
    function Send-Mongo { param([int]$Port, [string]$Database, $Command) $answer = [Diten.Release.Bson]::Read([TestArchive]::Command($Port, $Database, $Command)); if ($answer['ok'] -ne 1) { throw "mongo: $($answer['errmsg'])" }; return [pscustomobject]$answer }
    function Add-Documents { param([int]$Port, [string]$Database, [string]$Collection, [int]$Count, [int]$From = 0) if ($Count -eq 0) { [void](Send-Mongo $Port $Database ([ordered]@{ create = $Collection })); return }; [void](Send-Mongo $Port $Database ([ordered]@{ insert = $Collection; documents = @(0..($Count - 1) | ForEach-Object { [ordered]@{ _id = $From + $_; ad = "belge $_" } }) })) }
    function New-MongoCase {
        param($Port, [string]$User = '')
        $server = New-TestServer; $key = New-TestKey $server
        $server.SettingsObject.mongoServers = @([ordered]@{ name = 'ana'; uri = "mongodb://${User}127.0.0.1:$Port/"; passwordName = $(if ($User) { 'mongo-parolasi' } else { '' }); writers = @('crm'); databases = @('ornek', 'ikinci') })
        $server.SettingsObject.paths.mongodump = "$tools\mongodump.exe"; Save-TestSettings $server
        $context = New-TestContext $server
        $context.MongoSource = { param($Mongo) Get-MongoSource $context $Mongo }.GetNewClosure()
        $context.MongoDump = { param($Mongo, $File, $Oplog) [void]$server.Calls.Add("yedek oplog=$Oplog"); Invoke-MongoDump $context $Mongo $File $Oplog }.GetNewClosure()
        return @{ Server = $server; Context = $context; Key = $key }
    }

    Test 'MONGO oplogsuz sunucu: çevrimdışı yedek, şifreli kopya, ayrı boş sunucuya geri yükleme, sayılar tutar, veri silinir' {
        $port = Start-TestMongo
        Add-Documents $port 'ornek' 'kayitlar' 250; Add-Documents $port 'ornek' 'bos' 0; Add-Documents $port 'ikinci' 'ığüş' 7
        [void](Send-Mongo $port 'ornek' ([ordered]@{ create = 'gorunum'; viewOn = 'kayitlar'; pipeline = @() }))
        $case = New-MongoCase $port
        Assert-Stops 'BACKUP_FAILED' { New-ReleaseBackup $case.Context 'x' 'online' } 'oplog'
        Stop-TestWriters $case.Server
        $record = New-ReleaseBackup $case.Context 'x' 'offline'
        Assert-Equal 'ikinci.ığüş=7,ornek.bos=0,ornek.kayitlar=250' (@($record.servers[0].collections | Where-Object { $_.name -notlike 'admin.*' -and $_.name -notlike 'config.*' } | ForEach-Object { "$($_.name)=$($_.documents)" } | Sort-Object) -join ',')
        $sealed = Protect-ReleaseBackup $case.Context $record.backupId
        $work = Join-Path (New-TestFolder) 'deneme'
        $result = Test-RestoreCore $sealed $case.Key $mongod "$tools\mongorestore.exe" $work
        Assert-Equal 'başarılı' $result.result; Assert-True ($result.servers[0].documents -ge 257)
        Assert-True (-not (Test-Path $work)) 'yüklenen veri silinmedi'
        Assert-True ((Get-MongoSource $case.Context $case.Context.Settings.mongoServers[0]).Bytes -gt 4096) 'boyut ölçülmedi'
        # Kaynak değişmedi.
        $reader = New-Object Diten.Release.MongoReader("mongodb://127.0.0.1:$port", ''); try { Assert-Equal 250 $reader.Count('ornek', 'kayitlar') } finally { $reader.Dispose() }
        # Bir koleksiyonu eksik kopya: kayıt fazlasını söylüyor, deneme başarısız demeli.
        $path = "$($case.Server.Root)\yedekler\$($record.backupId)\yedek.json"
        $changed = Read-JsonFile $path; $changed.servers[0].collections += [pscustomobject]@{ name = 'ornek.kayip'; documents = 1; inserted = 0; deleted = 0 }; Write-TestFile $path (ConvertTo-StableJson $changed)
        $sealed = Protect-ReleaseBackup $case.Context $record.backupId
        Assert-Stops 'RESTORE_COUNT_MISMATCH' { Test-RestoreCore $sealed $case.Key $mongod "$tools\mongorestore.exe" $work } 'ornek.kayip'
        Assert-True (-not (Test-Path $work)) 'başarısız denemede veri kaldı'
    }

    Test 'MONGO oplog varsa site açıkken yedek alınır ve geri yüklenir' {
        $port = Start-TestMongo -ReplicaSet
        Add-Documents $port 'ornek' 'kayitlar' 20; Add-Documents $port 'ikinci' 'kayit' 3
        $case = New-MongoCase $port
        $record = New-ReleaseBackup $case.Context 'x' 'online'
        Assert-Equal $true $record.servers[0].oplog
        $sealed = Protect-ReleaseBackup $case.Context $record.backupId
        Assert-Equal 'başarılı' (Test-RestoreCore $sealed $case.Key $mongod "$tools\mongorestore.exe" (Join-Path (New-TestFolder) 'deneme')).result
    }

    Test 'MONGO parolalı sunucuda okuma ve yedek çalışır; parola günlükte ve komut satırında yoktur' {
        $data = New-TestFolder
        $port = Start-TestMongo -Data $data
        Add-Documents $port 'ornek' 'kayitlar' 5; Add-Documents $port 'ikinci' 'kayit' 1
        [void](Send-Mongo $port 'admin' ([ordered]@{ createUser = 'yedekci'; pwd = 'mor:deniz/88 "x"'; roles = @('backup', 'readAnyDatabase', 'clusterMonitor'); writeConcern = [ordered]@{ w = 1; j = $true } }))
        Stop-TestProcesses
        $port = Start-TestMongo -Auth -Data $data
        $case = New-MongoCase $port 'yedekci@'
        Assert-Stops 'MONGO_UNREACHABLE' { Get-MongoSource $case.Context $case.Context.Settings.mongoServers[0] }
        Set-ReleaseSecretCore $case.Context 'mongo-parolasi' (ConvertTo-SecureString 'mor:deniz/88 "x"' -AsPlainText -Force)
        Stop-TestWriters $case.Server
        $record = New-ReleaseBackup $case.Context 'x' 'offline'
        foreach ($name in (Get-RelativeFiles "$($case.Server.Root)\yedekler\$($record.backupId)")) { Assert-True (-not [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes("$($case.Server.Root)\yedekler\$($record.backupId)\$name")).Contains('mor:deniz')) "$name içinde parola" }
        Set-ReleaseSecretCore $case.Context 'mongo-parolasi' (ConvertTo-SecureString 'yanlis-parola' -AsPlainText -Force)
        Assert-Stops 'MONGO_UNREACHABLE' { Get-MongoSource $case.Context $case.Context.Settings.mongoServers[0] }
    }

    Test 'AC-20 geri yükleme hedefi canlı adres ya da dolu sunucu olamaz' {
        $port = Start-TestMongo
        Assert-RestoreTarget "mongodb://127.0.0.1:$port" @("127.0.0.1:$(Get-FreePort)")
        foreach ($live in "127.0.0.1:$port", "localhost:$port", "$([Net.Dns]::GetHostName()):$port") { Assert-Stops 'RESTORE_TARGET_IS_LIVE' { Assert-RestoreTarget "mongodb://127.0.0.1:$port" @($live) } }
        Assert-Stops 'RESTORE_TARGET_IS_LIVE' { Assert-RestoreTarget "mongodb://localhost:$port" @("127.0.0.1:$port") }
        Add-Documents $port 'ornek' 'kayitlar' 1
        Assert-Stops 'RESTORE_TARGET_NOT_EMPTY' { Assert-RestoreTarget "mongodb://127.0.0.1:$port" @('10.0.0.1:27017') }
    }
}

# ---------------------------------------------------------------- AC-29 bildirim

Test 'AC-29 bildirim sürümü, sonucu ve yapılacak işi yazar; gitmezse sonuç değişmez, sonraki bildirime eklenir' {
    $server = New-TestServer; $context = New-TestContext $server
    $server.MailBroken = $true
    Send-ReleaseNotice $context 'r1' 'geri döndü' @('Durduğu adım: x') 'Günlüğe bakın'
    Assert-Equal 1 $server.Events.Count 'olay günlüğü:'
    Assert-True $server.Events[0].Contains('geri döndü')
    $server.MailBroken = $false
    Send-ReleaseNotice $context 'r2' 'başarılı'
    Assert-Equal 1 $server.Mails.Count
    foreach ($part in 'r2', 'başarılı', '2027-01-05 22:10', 'r1', 'geri döndü', 'Yapılacak: Günlüğe bakın') { Assert-True $server.Mails[0].Contains($part) "bildirimde yok: $part" }
    Send-ReleaseNotice $context 'r3' 'başarılı'
    Assert-True (-not $server.Mails[1].Contains('r1')) 'eski bildirim yineleniyor'
    $context.ServerEvent = { throw 'olay kaynağı yok' }; $server.MailBroken = $true
    Send-ReleaseNotice $context 'r4' 'durdu'
}

Test 'AC-29 gerçek SMTP ile Türkçe bildirim gider' {
    $server = New-TestServer; $folder = New-TestFolder; $port = Get-FreePort
    [void](Start-TestProcess (Get-FakeSiteExe) "smtp $port `"$folder`""); Wait-Port $port
    $server.SettingsObject.notify.smtpHost = '127.0.0.1'; $server.SettingsObject.notify.port = $port; $server.SettingsObject.notify.useTls = $false; Save-TestSettings $server
    $context = New-TestContext $server
    $context.Send = { param($Subject, $Body) Send-SmtpMessage $context $Subject $Body }.GetNewClosure()
    Send-ReleaseNotice $context 'r1' 'müdahale gerekiyor' @('ığüşöç')
    Assert-Equal 0 $server.Events.Count "gönderilemedi: $($server.Events -join ' ')"
    for ($i = 0; $i -lt 50 -and -not (Test-Path "$folder\posta.txt"); $i++) { Start-Sleep -Milliseconds 100 }
    $mail = Read-Text "$folder\posta.txt"
    Assert-True ($mail -match 'sahip@ornek\.test') $mail
    $body = [regex]::Match($mail, "(?s)\r?\n\r?\n(.+?)\r?\n\.\r?\n").Groups[1].Value
    $text = if ($mail -match '(?i)Content-Transfer-Encoding: base64') { [Text.Encoding]::UTF8.GetString([Convert]::FromBase64String(($body -replace '\s', ''))) } else { $body }
    Assert-True $text.Contains('ığüşöç') $mail
}

# ---------------------------------------------------------------- AC-62 ve ön denetim

Test 'AC-62 yedeklenecek sunucuya bağlı olup katalogda olmayan uygulama planda adıyla yazar' {
    $server = New-TestServer; $port = Get-FreePort
    [void](Start-TestProcess (Get-FakeSiteExe) "app $port"); Wait-Port $port
    $stranger = Join-Path (New-TestFolder) 'YabanciUygulama.exe'; [IO.File]::Copy((Get-FakeSiteExe), $stranger)
    $own = "$($server.Root)\canli\crm\Diten.CrmService.Api.dll"; [IO.File]::Copy((Get-FakeSiteExe), $own, $true)
    [void](Start-TestProcess $stranger "client $port"); [void](Start-TestProcess $own "client $port")
    $server.SettingsObject.mongoServers[0].uri = "mongodb://127.0.0.1:$port"; Save-TestSettings $server
    $context = New-TestContext $server
    $context.MongoConnections = { param($Ports) Get-MongoConnections $Ports }; $context.Processes = { param($Folder, $Service) Get-ProcessesOf $Folder $Service }
    for ($i = 0; $i -lt 50 -and @(Get-MongoConnections @($port)).Count -lt 2; $i++) { Start-Sleep -Milliseconds 200 }
    $plan = (New-ReleasePlanCore $context (New-TestPackage $server) @('crm')).Plan
    Assert-Equal 1 @($plan.unknownClients).Count ($plan.unknownClients -join '|')
    Assert-True ($plan.unknownClients[0].Contains('YabanciUygulama.exe'))
    Assert-True (((Format-ReleasePlan $plan) -join "`n").Contains('YabanciUygulama.exe')) 'plan özetinde yok'
}

Test 'PLAN yedek kipi: oplog varsa ve sürüm safe ise açıkken, yoksa servisler durunca; Mongo''ya ulaşılamıyorsa plan çıkmaz' {
    $server = New-TestServer
    $server.SettingsObject.services.crm.liveCommit = ('b' * 40); Save-TestSettings $server
    $package = New-TestPackage $server -Commit ('b' * 40) -History @{ historyStart = ('b' * 40); history = @(); notes = @(); startNote = $null }
    Assert-Equal 'offline' (New-ReleasePlanCore (New-TestContext $server) $package @('crm')).Plan.backupMode 'oplog yok:'
    $server.Oplog = $true
    Assert-Equal 'online' (New-ReleasePlanCore (New-TestContext $server) $package @('crm')).Plan.backupMode 'oplog var, safe:'
    Assert-Equal 'offline' (New-ReleasePlanCore (New-TestContext $server) (New-TestPackage $server -RunNumber 101) @('crm')).Plan.backupMode 'unsafe:'
    $context = New-TestContext $server; $context.MongoSource = { throw 'bağlantı yok' }
    Assert-Stops 'MONGO_UNREACHABLE' { New-ReleasePlanCore $context $package @('crm') }
    $server.SettingsObject.mongoServers[0].databases = @('yok'); Save-TestSettings $server
    Assert-Stops 'DATABASE_MISSING' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') }
}

Test 'PLAN çalışan verisi olan ortamda yedeğin korunması doğrulanmadan plan çıkmaz; her planda yazılır' {
    $server = New-TestServer; $package = New-TestPackage $server
    $server.SettingsObject.backupProtection.employeeData = $true; Save-TestSettings $server
    Assert-Stops 'BACKUP_PROTECTION_NOT_CONFIRMED' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') }
    $server.SettingsObject.backupProtection = [ordered]@{ employeeData = $true; localBackupEncrypted = $true; readers = @('ORNEK\yonetici'); confirmedBy = 'ORNEK\sahip'; confirmedAt = '2027-01-04' }; Save-TestSettings $server
    Assert-Equal 'ORNEK\sahip' (Read-JsonFile (New-ReleasePlanCore (New-TestContext $server) $package @('crm')).Path).backupProtection.confirmedBy
}
