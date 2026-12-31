# Yedek: her Mongo sunucusu tek bir ana ait, sonuna kadar okunarak doğrulanır; belgeler yalnız eklenerek kopyalanır.
# Sunucu dışına çıkan kopya şifrelidir. Geri yükleme denemesi yalnız kendi açtığı boş sunucuda çalışır.

$script:BackupRecord = 'yedek.json'
$script:SealedFolder = 'sunucu-disi'
$script:SealedList = 'liste.json'
$script:ReceiptName = 'alindi.json'
$script:RestoreRecord = 'geri-yukleme.json'
$script:MongoConfig = 'mongo-ayar.yarim'
$script:OldFiles = 'eski'
# mongodump / mongorestore bu sürede bitmezse durdurulur; bakımdaki yedekte kesinti süresi daha önce durdurur.
$script:MongoToolMinutes = 180

function Get-MongoSource {
    # Kaynağın o anki hâli: oplog var mı, hangi veri tabanında hangi koleksiyon, diskte ne kadar yer tutuyor.
    param($Context, $Server)
    $password = Get-ReleaseSecret $Context $Server.passwordName
    if ($Server.passwordName -and -not $password) { Stop-Release 'MONGO_UNREACHABLE' "Veri tabanı parolası yok ya da okunamıyor: $($Server.passwordName)" }
    try {
        $reader = New-Object Diten.Release.MongoReader($Server.uri, $password)
        try {
            $names = @($reader.Databases())
            $collections = foreach ($database in $names) { if (@('local', 'config') -cnotcontains $database) { foreach ($collection in $reader.Collections($database)) { "$database.$collection" } } }
            return @{ HasOplog = $reader.HasOplog(); Databases = $names; Collections = @($collections); Bytes = $reader.DatabaseBytes() }
        }
        finally { $reader.Dispose() }
    }
    catch { if ((Get-ErrorCode $_) -ne 'UNEXPECTED_ERROR') { throw }; Stop-Release 'MONGO_UNREACHABLE' "Veri tabanı sunucusuna bağlanılamadı ($($Server.name)): $($_.Exception.Message)" }
}

function New-PrivateFile {
    # Yalnız yazan hesap, yöneticiler ve sistem okuyabilir; dosya daha açılırken bu izinle açılır.
    param([string]$Path, [string]$Text)
    $security = New-Object Security.AccessControl.FileSecurity
    $security.SetAccessRuleProtection($true, $false)
    foreach ($sid in @([Security.Principal.WindowsIdentity]::GetCurrent().User.Value, 'S-1-5-18', 'S-1-5-32-544')) { $security.AddAccessRule((New-Object Security.AccessControl.FileSystemAccessRule((New-Object Security.Principal.SecurityIdentifier($sid)), 'FullControl', 'Allow'))) }
    [IO.File]::Delete($Path)
    $bytes = $script:Utf8.GetBytes($Text)
    $stream = New-Object IO.FileStream($Path, [IO.FileMode]::CreateNew, [Security.AccessControl.FileSystemRights]'Write', [IO.FileShare]::None, 4096, [IO.FileOptions]::None, $security)
    try { $stream.Write($bytes, 0, $bytes.Length) } finally { $stream.Dispose() }
}

function Invoke-MongoTool {
    <# mongodump / mongorestore. Adres ve parola komut satırına yazılmaz (süreç listesinde görünürdü); geçici ayar
       dosyasıyla verilir ve hemen silinir. -Check araç çalıştıkça yarım saniyede bir koşar; hata atarsa araç durdurulur. #>
    param([string]$Tool, [string]$WorkFolder, [string]$Uri, [string]$Password, [string[]]$Arguments, [string]$LogFile, [scriptblock]$Check = { })
    $config = Join-Path $WorkFolder $script:MongoConfig
    $text = "uri: `"$($Uri.Replace('\', '\\').Replace('"', '\"'))`"`n"
    if ($Password) { $text += "password: `"$($Password.Replace('\', '\\').Replace('"', '\"'))`"`n" }
    $process = $null
    try {
        New-PrivateFile $config $text
        $info = New-Object Diagnostics.ProcessStartInfo($Tool, ((@("--config=$config") + $Arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '))
        $info.UseShellExecute = $false; $info.CreateNoWindow = $true; $info.RedirectStandardError = $true; $info.StandardErrorEncoding = $script:Utf8
        $process = [Diagnostics.Process]::Start($info)
        $reading = $process.StandardError.ReadToEndAsync()
        $watch = [Diagnostics.Stopwatch]::StartNew()
        while (-not $process.WaitForExit(500)) { if ($watch.Elapsed.TotalMinutes -ge $script:MongoToolMinutes) { throw "$([IO.Path]::GetFileNameWithoutExtension($Tool)) $($script:MongoToolMinutes) dakikada bitmedi, durduruldu" }; & $Check }
        $output = $reading.Result
        [IO.File]::WriteAllText($LogFile, (Protect-Text $output), $script:Utf8)
        if ($process.ExitCode -ne 0) { throw "$([IO.Path]::GetFileNameWithoutExtension($Tool)) $($process.ExitCode) koduyla bitti: $(($output.Trim() -split "`n")[-1])" }
    }
    finally {
        if ($null -ne $process -and -not $process.HasExited) { $process.Kill(); $process.WaitForExit() }
        [IO.File]::Delete($config)
    }
}

function Invoke-MongoDump {
    param($Context, $Server, [string]$File, [bool]$Oplog)
    $arguments = @("--archive=$File", '--gzip') + @(if ($Oplog) { '--oplog' })
    # Kesinti süresi dolarsa ya da boş yer ayrılan payın altına inerse durur; yarım yedek yedek sayılmaz.
    $check = { Assert-BackupTime $Context; Assert-BackupRoom $Context }
    Invoke-MongoTool $Context.Settings.paths.mongodump (Split-Path $File -Parent) $Server.uri (Get-ReleaseSecret $Context $Server.passwordName) $arguments ([IO.Path]::ChangeExtension($File, '.log')) $check
}

# ---------------------------------------------------------------- yer

# Site kapalıyken alınan yedek kesinti süresini aşamaz; döküm de belge kopyası da bu sayaca bakar.
function Assert-BackupTime { param($Context) if ($null -ne $Context.Deadline -and (& $Context.Now) -ge $Context.Deadline) { throw 'kesinti süresi doldu' } }

function Assert-BackupRoom {
    # Boş yer, gereken artı ayrılan payın altındaysa durur.
    param($Context, [long]$Need = 0)
    $free = [long](& $Context.FreeBytes $Context.Settings.paths.backups)
    if ($free -lt $Need + [long]$Context.Settings.diskReserve) { throw ('yedeğe yer yetmiyor: gereken {0:N0} MB, boş {1:N0} MB (ayrılan pay dahil)' -f (($Need + [long]$Context.Settings.diskReserve) / 1MB), ($free / 1MB)) }
}

function Get-BackupNeed {
    <# Yedeğin isteyeceği yer: veri tabanlarının ölçülen boyutu (son yedeğin 1,2 katı büyükse o) ve yedekte olmayan belgeler. #>
    param($Context, [long]$DatabaseBytes)
    $need = [long][Math]::Max([double]$DatabaseBytes, [double](Get-LastBackupBytes $Context) * 1.2)
    foreach ($source in (Get-DocumentSources $Context)) { if (Test-Path -LiteralPath $source.Path) { foreach ($file in (Get-SourceFiles $source.Path $source.Target)) { if ($file.Changed) { $need += $file.Bytes } } } }
    return $need
}

function Get-LastBackupBytes {
    # Son yedeğin veri tabanı arşivleri; belgeler eklenerek büyüdüğü için burada sayılmaz.
    param($Context)
    $last = @(Get-Backups $Context | Select-Object -First 1)
    if ($last.Count -eq 0) { return [long]0 }
    return [long]$last[0].Record.databaseBytes
}

function Remove-PartialBackups {
    # Yarıda ölen komuttan kalanlar: kaydı olmayan yedek klasörü ve içinde adres/parola olan geçici ayar dosyası. Kilit alınınca koşar.
    param($Context)
    $root = $Context.Settings.paths.backups
    if (-not [IO.Directory]::Exists($root)) { return }
    foreach ($folder in [IO.Directory]::GetDirectories($root)) {
        if ([IO.Path]::GetFileName($folder) -cnotmatch $script:BackupNamePattern) { continue }
        $config = Join-Path $folder $script:MongoConfig
        if ([IO.File]::Exists($config)) { Assert-WriteAllowed $Context $config; [IO.File]::Delete($config) }
        if (-not [IO.File]::Exists((Join-Path $folder $script:BackupRecord))) { Remove-ToolFolder $Context $folder }
    }
}

function Assert-WritersStopped {
    # Oplog'suz ya da çevrimdışı yedekte o sunucuya yazan bütün servisler durmuş olmalı; yoksa yedek tek ana ait olmaz.
    param($Context, $Server)
    foreach ($name in $Server.writers) {
        $entry = Get-Field $Context.Settings.services $name
        $site = & $Context.Sites.GetSite $entry.site
        if ($null -eq $site) { throw "yazan servisin sitesi sunucuda yok, durduğu ölçülemedi: $name" }
        if ($site.state -ne 'Stopped' -or @(& $Context.Processes $site.path (Get-CatalogService $Context.Catalog $name)).Count -gt 0) { throw "yazan servis duruyor olmalıydı: $name" }
    }
}

function Get-SourceFiles {
    <# Kaynaktaki dosyalar; Changed: yedekte yok ya da boyu / zamanı farklı. Liste kopyadan ÖNCE çıkar: kopya sürerken yüklenen
       dosya sonraki yedeğe kalır. #>
    param([string]$Source, [string]$Target)
    foreach ($name in (Get-RelativeFiles $Source)) {
        $from = New-Object IO.FileInfo((Join-Path $Source $name)); $to = New-Object IO.FileInfo((Join-Path $Target $name))
        if (-not $from.Exists) { continue }
        [pscustomobject]@{ Name = $name; Bytes = $from.Length; Kept = $to.Exists; Changed = (-not $to.Exists -or $to.Length -ne $from.Length -or $to.LastWriteTimeUtc -ne $from.LastWriteTimeUtc) }
    }
}

function Copy-Additive {
    <# Kaynaktaki dosyaları yedeğe EKLER (AC-16): kaynakta silinen yedekte kalır, değişenin eski hâli -OldFolder altında saklanır.
       Her yeni dosya özetiyle doğrulanır. Kaynağa yazılmaz. #>
    param($Context, [string]$Source, [string]$Target, [string]$OldFolder)
    if (-not (Test-Path -LiteralPath $Source -PathType Container)) { throw "yedeklenecek klasör yok: $Source" }
    New-ToolFolder $Context $Target
    $files = 0; $bytes = [long]0; $new = [long]0
    foreach ($file in @(Get-SourceFiles $Source $Target)) {
        Assert-BackupTime $Context
        $files++; $bytes += $file.Bytes
        if (-not $file.Changed) { continue }
        Assert-BackupRoom $Context $file.Bytes
        $from = Join-Path $Source $file.Name; $to = Join-Path $Target $file.Name; $part = "$to.yarim"
        New-ToolFolder $Context (Split-Path $to -Parent)
        for ($try = 1; ; $try++) {
            try { [IO.File]::Copy($from, $part, $true); [IO.File]::SetAttributes($part, 'Normal'); if ((Get-FileSha256 $part) -ceq (Get-FileSha256 $from)) { break }; throw "kopyanın özeti kaynakla tutmuyor: $($file.Name)" }
            catch { if ($try -ge 3) { throw }; & $Context.Wait 2 }
        }
        if ($file.Kept) {
            $old = Join-Path $OldFolder $file.Name
            New-ToolFolder $Context (Split-Path $old -Parent)
            [IO.File]::Move($to, $old)
        }
        [IO.File]::Move($part, $to)
        $new += $file.Bytes
    }
    return @{ Files = $files; Bytes = $bytes; New = $new }
}

function New-ReleaseBackup {
    <# Yedek alır ve doğrular; eksik ya da okunamayan yedek BACKUP_FAILED'dır ve klasörü silinir. Yer yetmiyorsa hiç başlamaz.
       Kaydını döndürür. #>
    param($Context, [string]$ReleaseId, [ValidateSet('online', 'offline')][string]$Mode)
    $now = & $Context.Now
    $id = "${ReleaseId}__$($now.ToString('yyyyMMddHHmmss'))"
    $folder = Join-Path $Context.Settings.paths.backups $id
    try {
        $sources = @{}; $measured = [long]0
        foreach ($server in $Context.Settings.mongoServers) {
            $source = & $Context.MongoSource $server
            foreach ($database in $server.databases) { if ($source.Databases -cnotcontains $database) { throw "veri tabanı bulunamadı: $database ($($server.name))" } }
            if ($Mode -eq 'online' -and -not $source.HasOplog) { throw "oplog yok, site açıkken yedek alınamaz: $($server.name)" }
            if ([long]$source.Bytes -le 0) { throw "veri tabanı boyutu ölçülemedi: $($server.name)" }
            $sources[$server.name] = $source; $measured += [long]$source.Bytes
        }
        Assert-BackupRoom $Context (Get-BackupNeed $Context $measured)
        New-ToolFolder $Context $folder
        $total = [long]0
        $servers = foreach ($server in $Context.Settings.mongoServers) {
            $before = $sources[$server.name]
            if ($Mode -eq 'offline') { Assert-WritersStopped $Context $server }
            $file = Join-Path $folder "$($server.name).arsiv.gz"
            & $Context.MongoDump $server $file ($Mode -eq 'online')
            # Döküm sürerken biri servisi açtıysa yedek tek ana ait değildir.
            if ($Mode -eq 'offline') { Assert-WritersStopped $Context $server }
            $after = & $Context.MongoSource $server
            $content = [Diten.Release.ArchiveContent]::Read($file)
            if ($Mode -eq 'online' -and -not $content.HasOplog) { throw "yedekte oplog yok: $($server.name)" }
            foreach ($name in $before.Collections) { if ($after.Collections -ccontains $name -and -not $content.Collections.ContainsKey($name)) { throw "koleksiyon yedekte yok: $name" } }
            $size = (New-Object IO.FileInfo($file)).Length
            $total += $size
            $address = [Diten.Release.MongoReader]::Address($server.uri)
            [ordered]@{
                name = $server.name; file = [IO.Path]::GetFileName($file); bytes = $size; sha256 = Get-FileSha256 $file; oplog = $content.HasOplog; address = "$($address.Key):$($address.Value)"
                collections = @($content.Collections.Keys | ForEach-Object { [ordered]@{ name = $_; documents = $content.Collections[$_]; inserted = $(if ($content.Inserted.ContainsKey($_)) { $content.Inserted[$_] } else { 0 }); deleted = $(if ($content.Deleted.ContainsKey($_)) { $content.Deleted[$_] } else { 0 }) } })
            }
        }
        $documents = @(foreach ($source in (Get-DocumentSources $Context)) {
                $copied = Copy-Additive $Context $source.Path $source.Target (Join-Path $Context.Settings.paths.backups "$($script:OldFiles)\$id\$($source.Kind)\$($source.Service)")
                [ordered]@{ kind = $source.Kind; service = $source.Service; files = $copied.Files; bytes = $copied.Bytes; newBytes = $copied.New }
            })
        $record = [ordered]@{
            schema = 1; backupId = $id; releaseId = $ReleaseId; mode = $Mode; takenAt = $now.ToString('yyyy-MM-ddTHH:mm:ssZ'); databaseBytes = $total
            bytes = $total + [long](($documents | ForEach-Object { $_.bytes } | Measure-Object -Sum).Sum); servers = @($servers); documents = $documents
            verified = $true; protection = $Context.Settings.backupProtection
        }
        # Kayıt en son yazılır: kaydı olmayan klasör yedek sayılmaz.
        Write-ToolJson $Context (Join-Path $folder $script:BackupRecord) $record
        return $record
    }
    catch {
        $message = $_.Exception.Message
        try { Remove-ToolFolder $Context $folder } catch { $message += " (yarım klasör silinemedi: $folder)" }
        Stop-Release 'BACKUP_FAILED' "Yedek alınamadı: $message"
    }
}

function Get-DocumentSources {
    # Belge depoları ve servislerin yüklenen dosyaları; hepsi yedek klasöründe tek, büyüyen kopyadadır.
    param($Context)
    $sources = @($Context.Settings.documentRoots | ForEach-Object { @{ Kind = 'belgeler'; Service = $_.service; Path = $_.path } })
    foreach ($name in (Get-FieldNames $Context.Settings.services)) {
        $entry = Get-Field $Context.Settings.services $name
        if ($entry.site -and $entry.persistentRoot) { $sources += @{ Kind = 'yuklenen'; Service = $name; Path = (Join-Path $entry.persistentRoot 'Data\uploads') } }
    }
    foreach ($source in $sources) { $source.Target = Join-Path $Context.Settings.paths.backups "$($source.Kind)\$($source.Service)"; $source }
}

function Get-Backups {
    # Kaydı olan yedekler, yeniden eskiye.
    param($Context)
    $root = $Context.Settings.paths.backups
    if (-not [IO.Directory]::Exists($root)) { return @() }
    return @([IO.Directory]::GetDirectories($root) | Where-Object { [IO.Path]::GetFileName($_) -cmatch $script:BackupNamePattern -and (Test-Path -LiteralPath (Join-Path $_ $script:BackupRecord)) } | ForEach-Object { [pscustomobject]@{ Folder = $_; Record = (Read-JsonFile (Join-Path $_ $script:BackupRecord) 'BACKUP_RECORD_INVALID') } } | Sort-Object { [string]$_.Record.takenAt } -Descending)
}

# ---------------------------------------------------------------- sunucu dışı kopya (AC-19)

function Protect-ReleaseBackup {
    <# Yedeği açık anahtarla şifreler; sunucu dışına yalnız bu klasör taşınır. #>
    param($Context, [string]$BackupId)
    $backup = @(Get-Backups $Context | Where-Object { $_.Record.backupId -ceq $BackupId })
    if ($backup.Count -ne 1) { Stop-Release 'BACKUP_NOT_FOUND' "Yedek yok: $BackupId" }
    $source = $backup[0].Folder
    $certificate = $Context.Settings.backupCertificate
    if (-not (Test-Path -LiteralPath $certificate)) { Stop-Release 'BACKUP_KEY_INVALID' "Yedek sertifikası yok: $certificate" }
    $roots = @(@('belgeler', 'yuklenen', $script:OldFiles) | ForEach-Object { Join-Path $Context.Settings.paths.backups $_ } | Where-Object { Test-Path -LiteralPath $_ })
    $need = [long]$backup[0].Record.databaseBytes
    foreach ($root in $roots) { foreach ($name in (Get-RelativeFiles $root)) { $need += (New-Object IO.FileInfo((Join-Path $root $name))).Length } }
    if ([long](& $Context.FreeBytes $source) -lt $need + [long]$Context.Settings.diskReserve) { Stop-Release 'DISK_SPACE_LOW' 'Şifreli kopyaya yer yetmiyor.' }
    $folder = Join-Path $source $script:SealedFolder
    Remove-ToolFolder $Context $folder
    New-ToolFolder $Context $folder
    foreach ($name in @($backup[0].Record.servers | ForEach-Object { $_.file }) + $script:BackupRecord) { [Diten.Release.SealedWriter]::SealFile((Join-Path $source $name), (Join-Path $folder "$name.sifreli"), $certificate) }
    $sealed = New-Object Diten.Release.SealedWriter((Join-Path $folder 'belgeler.zip.sifreli'), $certificate)
    try {
        $zip = New-Object IO.Compression.ZipArchive($sealed, [IO.Compression.ZipArchiveMode]::Create, $true)
        try {
            foreach ($root in $roots) { foreach ($name in (Get-RelativeFiles $root)) { [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $root $name), "$(Split-Path $root -Leaf)/$name", [IO.Compression.CompressionLevel]::Fastest) } }
        }
        finally { $zip.Dispose() }
        $sealed.Complete()
    }
    finally { $sealed.Dispose() }
    $files = @(Get-RelativeFiles $folder | ForEach-Object { [ordered]@{ name = $_; bytes = (New-Object IO.FileInfo((Join-Path $folder $_))).Length; sha256 = Get-FileSha256 (Join-Path $folder $_) } })
    Write-ToolJson $Context (Join-Path $folder $script:SealedList) ([ordered]@{ backupId = $BackupId; sealedAt = (& $Context.Now).ToString('yyyy-MM-ddTHH:mm:ssZ'); files = $files })
    Write-ToolFile $Context (Join-Path $source 'sunucu-disi.ozet') (Get-FileSha256 (Join-Path $folder $script:SealedList))
    return $folder
}

function Confirm-SealedCopy {
    <# Sunucu DIŞINDA koşar: kopyanın özetleri tutuyorsa alındı yazar, tutmuyorsa yazmaz. #>
    param([string]$Folder, [DateTime]$Now)
    $list = Read-JsonFile (Join-Path $Folder $script:SealedList) 'COPY_DAMAGED'
    if (@($list.files).Count -eq 0) { Stop-Release 'COPY_DAMAGED' 'Listede dosya yok.' }
    foreach ($file in $list.files) {
        $path = Join-Path $Folder $file.name
        if (-not (Test-Path -LiteralPath $path) -or (Get-FileSha256 $path) -cne $file.sha256) { Stop-Release 'COPY_DAMAGED' "Kopya eksik ya da bozuk: $($file.name). Alındı yazılmadı." }
    }
    $receipt = Join-Path $Folder $script:ReceiptName
    Write-DurableText $receipt (ConvertTo-StableJson ([ordered]@{ backupId = $list.backupId; sha256 = Get-FileSha256 (Join-Path $Folder $script:SealedList); copiedAt = $Now.ToString('yyyy-MM-ddTHH:mm:ssZ') }))
    return $receipt
}

function Test-BackupReceipt {
    # Alındı, bu yedeğin sunucuda hesaplanan özetiyle aynıysa geçerlidir.
    param($Backup)
    $receipt = Join-Path $Backup.Folder $script:ReceiptName; $own = Join-Path $Backup.Folder 'sunucu-disi.ozet'
    if (-not (Test-Path -LiteralPath $receipt) -or -not (Test-Path -LiteralPath $own)) { return $false }
    try { $read = Read-JsonFile $receipt } catch { return $false }
    return ((Get-Field $read 'backupId') -ceq $Backup.Record.backupId -and (Get-Field $read 'sha256') -ceq (Read-Text $own).Trim() -and [bool](Get-Field $read 'copiedAt'))
}

# ---------------------------------------------------------------- geri yükleme denemesi (AC-20, AC-21)

function Get-HostAddresses {
    # Aynı sunucunun bütün adları bir sayılır: localhost, 127.0.0.1, makine adı ve makinenin adresleri.
    param([string]$Name)
    $own = @('127.0.0.1', '::1') + @([Net.Dns]::GetHostAddresses([Net.Dns]::GetHostName()) | ForEach-Object { "$_" })
    try { $found = @([Net.Dns]::GetHostAddresses($Name) | ForEach-Object { "$_" }) } catch { $found = @($Name.ToLowerInvariant()) }
    if (@($found | Where-Object { $own -ccontains $_ }).Count -gt 0) { return $own }
    return $found
}

function Assert-RestoreTarget {
    <# Deneme yalnız canlı olmayan ve BOŞ bir sunucuya yapılır. #>
    param([string]$Uri, [string[]]$LiveAddresses)
    $target = [Diten.Release.MongoReader]::Address($Uri)
    $hosts = @(Get-HostAddresses $target.Key)
    foreach ($address in $LiveAddresses) {
        $at = $address.LastIndexOf(':')
        if ($address.Substring($at + 1) -eq "$($target.Value)" -and @(Get-HostAddresses $address.Substring(0, $at) | Where-Object { $hosts -ccontains $_ }).Count -gt 0) { Stop-Release 'RESTORE_TARGET_IS_LIVE' 'Hedef, canlı veri tabanının adresi; geri yükleme denemesi yapılmadı.' }
    }
    $reader = New-Object Diten.Release.MongoReader($Uri, '')
    try { if (@($reader.Databases() | Where-Object { @('admin', 'config', 'local') -cnotcontains $_ }).Count -gt 0) { Stop-Release 'RESTORE_TARGET_NOT_EMPTY' 'Hedef sunucu boş değil; geri yükleme denemesi yapılmadı.' } }
    finally { $reader.Dispose() }
}

function Compare-RestoredCounts {
    # Her koleksiyonun belge sayısı kayıttakiyle tutmalı; oplog'lu yedekte sayı, oplog'un ekleyip sildiği kadar oynayabilir.
    param([string]$Uri, $Server)
    $reader = New-Object Diten.Release.MongoReader($Uri, '')
    try {
        $compared = 0; $documents = [long]0
        foreach ($collection in $Server.collections) {
            $database = $collection.name.Split('.')[0]; $name = $collection.name.Substring($database.Length + 1)
            if ($database -ceq 'config' -or $name.StartsWith('system.', [StringComparison]::Ordinal)) { continue }
            if ($reader.Collections($database) -cnotcontains $name) { Stop-Release 'RESTORE_COUNT_MISMATCH' "Koleksiyon geri gelmedi: $($collection.name)" }
            $count = $reader.Count($database, $name)
            if ($count -lt [long]$collection.documents - [long]$collection.deleted -or $count -gt [long]$collection.documents + [long]$collection.inserted) { Stop-Release 'RESTORE_COUNT_MISMATCH' "Belge sayısı tutmuyor: $($collection.name) kayıtta $($collection.documents), gelen $count" }
            $compared++; $documents += $count
        }
        return [ordered]@{ name = $Server.name; collections = $compared; documents = $documents }
    }
    finally { $reader.Dispose() }
}

function Test-RestoreCore {
    <# Sunucu dışı şifreli kopyayı kendi açtığı boş sunucuya yükler, sayar, sonucu yazar ve yüklenen veriyi siler.
       Yayın, toparlanma ve geri alma yolları bunu ÇAĞIRMAZ. #>
    param([string]$Folder, $Certificate, [string]$Mongod, [string]$Mongorestore, [string]$WorkFolder, [scriptblock]$Clock = { [DateTime]::UtcNow })
    # Göreli yol, Windows'un ve PowerShell'in ayrı "geçerli klasör"leri yüzünden başka bir klasörü gösterebilir.
    if ($WorkFolder -cnotmatch $script:FullPathPattern) { Stop-Release 'RESTORE_FOLDER_INVALID' "Çalışma klasörü tam yol olmalı: $WorkFolder" }
    if (Test-Path -LiteralPath $WorkFolder) { Stop-Release 'RESTORE_TARGET_NOT_EMPTY' "Çalışma klasörü zaten var: $WorkFolder" }
    $started = & $Clock
    $process = $null
    # Yalnız bu koşunun kendi açtığı, adı tek klasör kullanılır ve silinir.
    $parent = $WorkFolder
    $WorkFolder = Join-Path $parent ('deneme-' + [Guid]::NewGuid().ToString('N'))
    [void][IO.Directory]::CreateDirectory($WorkFolder)
    try {
        [void](Confirm-SealedCopy $Folder $started)
        $recordPath = Join-Path $WorkFolder $script:BackupRecord
        [Diten.Release.SealedWriter]::OpenFile((Join-Path $Folder "$($script:BackupRecord).sifreli"), $recordPath, $Certificate)
        $record = Read-JsonFile $recordPath 'BACKUP_RECORD_INVALID'
        $results = foreach ($server in $record.servers) {
            $archive = Join-Path $WorkFolder $server.file
            [Diten.Release.SealedWriter]::OpenFile((Join-Path $Folder "$($server.file).sifreli"), $archive, $Certificate)
            if ((Get-FileSha256 $archive) -cne $server.sha256) { Stop-Release 'COPY_DAMAGED' "Yedek dosyasının özeti kayıtla tutmuyor: $($server.file)" }
            $data = Join-Path $WorkFolder "veri-$($server.name)"
            [void][IO.Directory]::CreateDirectory($data)
            $listener = New-Object Net.Sockets.TcpListener([Net.IPAddress]::Loopback, 0); $listener.Start(); $port = $listener.LocalEndpoint.Port; $listener.Stop()
            $info = New-Object Diagnostics.ProcessStartInfo($Mongod, "--dbpath `"$data`" --port $port --bind_ip 127.0.0.1 --logpath `"$WorkFolder\mongod.log`" --wiredTigerCacheSizeGB 0.25")
            $info.UseShellExecute = $false; $info.CreateNoWindow = $true
            $process = [Diagnostics.Process]::Start($info)
            $uri = "mongodb://127.0.0.1:$port"
            for ($i = 0; ; $i++) { try { (New-Object Diten.Release.MongoReader($uri, '')).Dispose(); break } catch { if ($i -ge 60 -or $process.HasExited) { Stop-Release 'RESTORE_FAILED' 'Deneme sunucusu açılmadı.' }; Start-Sleep -Seconds 1 } }
            Assert-RestoreTarget $uri @($record.servers | ForEach-Object { $_.address })
            try { Invoke-MongoTool $Mongorestore $WorkFolder $uri '' (@("--archive=$archive", '--gzip', '--stopOnError') + @(if ($server.oplog) { '--oplogReplay' })) (Join-Path $WorkFolder 'mongorestore.log') }
            catch { Stop-Release 'RESTORE_FAILED' "Geri yükleme başarısız: $($_.Exception.Message)" }
            Compare-RestoredCounts $uri $server
            $process.Kill(); $process.WaitForExit(); $process = $null
            [Diten.Release.PathTools]::DeleteTree($data)
            [IO.File]::Delete($archive)
        }
        $result = [ordered]@{ backupId = $record.backupId; result = 'başarılı'; at = $started.ToString('yyyy-MM-ddTHH:mm:ssZ'); minutes = [Math]::Round(((& $Clock) - $started).TotalMinutes, 1); servers = @($results) }
        Write-DurableText (Join-Path $Folder $script:RestoreRecord) (ConvertTo-StableJson $result)
        return $result
    }
    finally {
        # Yüklenen veri her sonuçta silinir (AC-21).
        if ($null -ne $process -and -not $process.HasExited) { $process.Kill(); $process.WaitForExit() }
        [Diten.Release.PathTools]::DeleteTree($WorkFolder)
        if (@([IO.Directory]::GetFileSystemEntries($parent)).Count -eq 0) { [IO.Directory]::Delete($parent) }
    }
}

# ---------------------------------------------------------------- kim bağlı (AC-62)

function Get-MongoConnections {
    # Bu sunucudan Mongo sunucularına açık bağlantılar: süreç no, ad, dosya, IIS havuzu.
    param([int[]]$Ports)
    $owners = @(Get-NetTCPConnection -State Established -ErrorAction SilentlyContinue | Where-Object { $Ports -contains $_.RemotePort } | ForEach-Object { [int]$_.OwningProcess } | Sort-Object -Unique)
    foreach ($id in $owners) {
        $process = Get-CimInstance Win32_Process -Filter "ProcessId = $id" -ErrorAction SilentlyContinue
        if ($null -eq $process -or $id -eq $PID) { continue }
        $pool = ''
        if ("$($process.CommandLine)" -cmatch '-ap "([^"]+)"') { $pool = $Matches[1] }
        [pscustomobject]@{ Id = $id; Name = [string]$process.Name; Path = [string]$process.ExecutablePath; Pool = $pool; Parent = [int]$process.ParentProcessId }
    }
}

function Get-UnknownMongoClients {
    # Bağlı olup katalogdaki bir servisin havuzuna ya da klasörüne ait olmayan uygulamaların adları.
    param($Context, $Inventory)
    $ports = @($Context.Settings.mongoServers | ForEach-Object { [Diten.Release.MongoReader]::Address($_.uri).Value } | Select-Object -Unique)
    $pools = @($Inventory | Where-Object { $null -ne $_.Site } | ForEach-Object { $_.Site.pool })
    $files = @($Inventory | Where-Object { $null -ne $_.Site } | ForEach-Object { & $Context.Processes $_.Site.path $_.Service })
    $names = foreach ($client in @(& $Context.MongoConnections $ports)) {
        if (($client.Pool -and $pools -icontains $client.Pool) -or $files -contains $client.Id -or @('mongod.exe', 'mongodump.exe') -contains $client.Name) { continue }
        if ($client.Pool) { "$($client.Pool) (IIS havuzu)" } elseif ($client.Path) { "$($client.Name) ($($client.Path))" } else { $client.Name }
    }
    return @($names | Sort-Object -Unique)
}
