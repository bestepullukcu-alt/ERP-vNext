# Test yardımcıları: küçük koşucu, geçici sunucu klasörü, sahte siteler. Üretim işlevleri modülden çağrılır.
$ErrorActionPreference = 'Stop'
$script:Results = New-Object System.Collections.ArrayList
# GitHub koşucusu yöneticidir. Klasör iznini aşabilen ayrıcalıklar açık olsaydı izin testleri bir şey ölçmezdi: test süreci ve
# başlattığı süreçler onlarsız koşar. Bırakmadan önceki hâlleri izin özetinde yazar.
if (-not ('TestPrivileges' -as [type])) { Add-Type -Path (Join-Path $PSScriptRoot 'TestPrivileges.cs') }
$script:PrivilegesBefore = [TestPrivileges]::Remove(@('SeBackupPrivilege', 'SeRestorePrivilege', 'SeTakeOwnershipPrivilege'))
$script:TestRoot = Join-Path $env:TEMP ('diten-yayin-testi-' + $PID)
# Geçici klasörü bütün kullanıcılara açık olan makinede de (GitHub koşucusu) aynı sonuç çıksın diye izin açıkça verilir.
$access = New-Object Security.AccessControl.DirectorySecurity
$access.SetAccessRuleProtection($true, $false)
foreach ($sid in @([Security.Principal.WindowsIdentity]::GetCurrent().User.Value, 'S-1-5-18', 'S-1-5-32-544')) { $access.AddAccessRule((New-Object Security.AccessControl.FileSystemAccessRule((New-Object Security.Principal.SecurityIdentifier($sid)), 'FullControl', 'ContainerInherit, ObjectInherit', 'None', 'Allow'))) }
[void][IO.Directory]::CreateDirectory($script:TestRoot, $access)
# Yalnız açılışta verilen izin altındaki klasörlere "devralınmış" işareti olmadan geçer; icacls /inheritance:r o satırları ancak
# Windows devralındığını tahmin edebilirse kaldırır. Sonradan yazılan izin işareti taşıtır.
[IO.Directory]::SetAccessControl($script:TestRoot, $access)
$script:ToolRoot = Split-Path $PSScriptRoot -Parent
$script:RepositoryRoot = Split-Path (Split-Path $script:ToolRoot -Parent) -Parent
$script:Processes = New-Object System.Collections.ArrayList
$script:Counter = 0

# Sahte mongodump: gerçek arşiv biçiminde küçük dosya yazar.
if (-not ('TestArchive' -as [type])) { Add-Type -Path (Join-Path $PSScriptRoot 'TestArchive.cs') }

function Test {
    param([string]$Name, [scriptblock]$Body)
    if ($script:Only -and $Name -notmatch $script:Only) { return }
    $watch = [Diagnostics.Stopwatch]::StartNew()
    $failure = $null
    try { & $Body | Out-Null } catch { $failure = "$($_.Exception.Message)`n      $($_.ScriptStackTrace -replace "`r?`n", "`n      ")" }
    finally { Stop-TestProcesses }
    [void]$script:Results.Add(@{ Name = $Name; Failure = $failure })
    if ($failure) { Write-Host ('  KIRMIZI  {0} ({1} ms)' -f $Name, $watch.ElapsedMilliseconds); Write-Host "      $failure" }
    else { Write-Host ('  yeşil    {0} ({1} ms)' -f $Name, $watch.ElapsedMilliseconds) }
}

function Skip-Test {
    # Koşamayan test yeşil sayılmaz; adıyla "ölçülmedi" yazar.
    param([string]$Name, [string]$Reason)
    [void]$script:Results.Add(@{ Name = $Name; Failure = $null; Skipped = $true })
    Write-Host "  ÖLÇÜLMEDİ $Name — $Reason"
}

function Assert-True { param($Condition, [string]$Message = 'koşul tutmadı') if (-not $Condition) { throw $Message } }
function Assert-Equal { param($Expected, $Actual, [string]$Message = '') if ("$Expected" -cne "$Actual") { throw "$Message beklenen <$Expected>, gelen <$Actual>" } }
function Assert-Stops {
    # Üretim kodunun belli bir kodla durduğunu ölçer.
    param([string]$Code, [scriptblock]$Body, [string]$Contains = '')
    try { & $Body | Out-Null } catch {
        $actual = Get-ErrorCode $_
        if ($actual -cne $Code) { throw "beklenen kod $Code, gelen ${actual}: $($_.Exception.Message)" }
        if ($Contains -and -not $_.Exception.Message.Contains($Contains)) { throw "iletide <$Contains> yok: $($_.Exception.Message)" }
        return
    }
    throw "durmadı; beklenen kod $Code"
}

function Get-AccessReport {
    # Klasörün diskte yazan izni ve bu sürecin yetkisi; kırmızı izin testinin nedenini gösterir. Hesap numarası yazılmaz.
    param([string[]]$Path)
    $me = [Security.Principal.WindowsIdentity]::GetCurrent()
    $lines = foreach ($one in $Path) { "$([IO.Path]::GetFileName($one)): $(([TestAccess]::Read($one) -replace [regex]::Escape($me.User.Value), 'BEN') -replace 'S-1-5-21-[0-9-]+', 'HESAP')" }
    $admin = (New-Object Security.Principal.WindowsPrincipal($me)).IsInRole([Security.Principal.WindowsBuiltInRole]::Administrator)
    return "izin [$($lines -join ' | ')] · yönetici $admin, yazdığı sahip $(if ($me.Owner -eq $me.User) { 'BEN' } else { $me.Owner.Value -replace 'S-1-5-21-[0-9-]+', 'HESAP' }), bırakılan ayrıcalıklar $script:PrivilegesBefore · Windows $([Environment]::OSVersion.Version)"
}

function New-TestFolder {
    $script:Counter++
    $path = Join-Path $script:TestRoot ('t{0:000}' -f $script:Counter)
    [void][IO.Directory]::CreateDirectory($path)
    return [Diten.Release.PathTools]::FinalPath($path)
}

function Write-TestFile { param([string]$Path, [string]$Text) [void][IO.Directory]::CreateDirectory((Split-Path $Path -Parent)); [IO.File]::WriteAllText($Path, $Text, (New-Object Text.UTF8Encoding($false))) }

function New-Junction { param([string]$Path, [string]$Target) & cmd /c mklink /J "$Path" "$Target" | Out-Null; if ($LASTEXITCODE -ne 0) { throw 'bağlantı kurulamadı' } }

function Get-FreePort { $l = New-Object Net.Sockets.TcpListener([Net.IPAddress]::Loopback, 0); $l.Start(); $p = $l.LocalEndpoint.Port; $l.Stop(); return $p }

function Wait-Port {
    param([int]$Port)
    for ($i = 0; $i -lt 100; $i++) { $client = New-Object Net.Sockets.TcpClient; try { $client.Connect('127.0.0.1', $Port); return } catch { Start-Sleep -Milliseconds 50 } finally { $client.Dispose() } }
    throw "bağlantı noktası açılmadı: $Port"
}

function Get-FolderSnapshot {
    # Klasörün tam dosya ve klasör listesi, özetleriyle.
    param([string]$Root, [string[]]$Except = @())
    $lines = foreach ($item in (Get-ChildItem -LiteralPath $Root -Recurse -Force)) {
        $relative = $item.FullName.Substring($Root.Length + 1)
        if (@($Except | Where-Object { $relative -eq $_ -or $relative.StartsWith("$_\") }).Count -gt 0) { continue }
        if ($item.PSIsContainer) { "$relative\" } else { "$relative $(Get-FileSha256 $item.FullName)" }
    }
    return ((@($lines) | Sort-Object) -join "`n")
}

function Get-FakeSiteExe {
    $path = Join-Path $script:TestRoot 'FakeSite.exe'
    if (-not (Test-Path -LiteralPath $path)) {
        Add-Type -Path (Join-Path $PSScriptRoot 'FakeSite.cs') -OutputAssembly $path -OutputType ConsoleApplication -ReferencedAssemblies 'System'
    }
    return $path
}

function Start-TestProcess {
    param([string]$File, [string]$Arguments)
    $info = New-Object Diagnostics.ProcessStartInfo($File, $Arguments)
    $info.UseShellExecute = $false; $info.CreateNoWindow = $true
    $process = [Diagnostics.Process]::Start($info)
    [void]$script:Processes.Add($process)
    return $process
}
function Stop-TestProcesses {
    foreach ($process in @($script:Processes)) { try { if (-not $process.HasExited) { $process.Kill(); [void]$process.WaitForExit(5000) } } catch { } }
    $script:Processes.Clear()
}

# ---------------------------------------------------------------- sahte sunucu

function New-TestServer {
    <# Uydurma sunucu: -Services adlı servislerin sitesi vardır. Siteler bellekte durur; -Real verilirse gerçek süreç
       olarak çalışır (kendi klasöründen, kendi portunda). #>
    param([string[]]$Services = @('crm'), [switch]$Real, [string[]]$Writers = $Services)
    $root = New-TestFolder
    $catalog = Read-ServiceCatalog
    $server = @{ Root = $root; Real = [bool]$Real; Sites = @{}; Clock = [DateTime]::new(2027, 1, 5, 19, 10, 0, [DateTimeKind]::Utc); FreeBytes = [long]100GB; Calls = New-Object System.Collections.ArrayList; Runtimes = @('Microsoft.AspNetCore.App 8.0.11 [C:\x]'); Stubborn = @(); CertificateEnd = [DateTime]::new(2028, 1, 1, 0, 0, 0, [DateTimeKind]::Utc); Health = @{}; Oplog = $false; DatabaseBytes = [long]1MB; Clients = @(); Events = New-Object System.Collections.ArrayList; Mails = New-Object System.Collections.ArrayList; MailBroken = $false; OnDump = $null; OnWait = $null; Operator = $true; StartedAt = [DateTime]::MinValue; Data = (New-Object 'System.Collections.Generic.Dictionary[string,int]') }
    $server.Data['ornek.kayitlar'] = 3
    foreach ($name in @('surumler', 'paketler', 'yedekler', 'durum', 'ayarlar', 'gizli', 'belgeler', 'canli', 'kalici')) { [void][IO.Directory]::CreateDirectory((Join-Path $root $name)) }
    $settings = [ordered]@{
        repository = 'ornek/depo'; toolSha256 = ''; timeZone = 'Europe/Istanbul'; operatorsGroup = 'Ornek-Yayincilar'; maintenanceSite = 'Ornek-Bakim'; rolloutPackage = ''; allowAuto = $false
        diskReserve = [long]1GB; keepVersions = 2; keepBackups = 2; packageToken = 'paket-belirteci'; backupCertificate = (Join-Path $root 'ayarlar\yedek.cer'); protectedPaths = @()
        paths = [ordered]@{ releases = "$root\surumler"; packages = "$root\paketler"; backups = "$root\yedekler"; state = "$root\durum"; config = "$root\ayarlar"; secrets = "$root\gizli"; mongodump = 'mongodump.exe'; gh = 'gh.exe' }
        window = [ordered]@{ start = '22:00'; end = '23:30'; minimumLeftMinutes = 30; maxOutageMinutes = 30 }
        notify = [ordered]@{ smtpHost = 'posta.ornek.test'; port = 587; useTls = $true; from = 'yayin@ornek.test'; to = @('sahip@ornek.test'); passwordName = '' }
        backupProtection = [ordered]@{ employeeData = $false; localBackupEncrypted = $false; readers = @(); confirmedBy = ''; confirmedAt = '' }
        mongoServers = @([ordered]@{ name = 'ana'; uri = 'mongodb://127.0.0.1:1'; passwordName = ''; writers = @($Writers); databases = @('ornek') })
        documentRoots = @([ordered]@{ service = 'platform'; path = "$root\belgeler" })
        services = [ordered]@{}
    }
    foreach ($service in $catalog.services) {
        $entry = [ordered]@{ site = $null; liveCommit = 'unknown'; knownDown = $false; persistentRoot = $null; port = $null }
        if ($Services -ccontains $service.name) {
            $site = "Ornek-$($service.name)"
            $live = "$root\canli\$($service.name)"
            $kept = "$root\kalici\$($service.name)"
            New-TestApplication $live (Get-ServiceAssembly $service) 'eski' -Real:$Real
            Write-TestFile "$root\ayarlar\$($service.name)\web.config" "<configuration><!-- $($service.name) --></configuration>"
            Write-TestFile "$root\ayarlar\$($service.name)\appsettings.Production.json" '{ "DocumentManagement": { "ContentStorage": { "RootPath": "@" } } }'.Replace('@', "$root\belgeler".Replace('\', '\\'))
            foreach ($file in @('web.config', 'appsettings.Production.json')) { [IO.File]::Copy("$root\ayarlar\$($service.name)\$file", "$live\$file") }
            Write-TestFile "$kept\Data\uploads\yuklenen.txt" 'kullanıcı dosyası'
            Write-TestFile "$kept\logs\eski.log" 'eski günlük'
            $entry.site = $site; $entry.persistentRoot = $kept
            $port = if ($Real) { Get-FreePort } elseif ($service.port) { $service.port } else { 5999 }
            $bindings = @((New-TestBinding 'http' '127.0.0.1' $port ''))
            if ($service.externalEntry) { $bindings += New-TestBinding 'https' '*' 443 "$($service.name).ornek.test" }
            $server.Sites[$site] = @{ name = $site; path = $live; pool = $site; state = 'Started'; autoStart = $true; bindings = $bindings; assembly = (Get-ServiceAssembly $service); port = $port; process = $null; shared = @(); runs = $live }
        }
        $settings.services[$service.name] = $entry
    }
    $server.Sites['Ornek-Bakim'] = @{ name = 'Ornek-Bakim'; path = "$root\canli\bakim"; pool = 'Ornek-Bakim'; state = 'Started'; autoStart = $true; bindings = @((New-TestBinding 'http' '127.0.0.1' 5998 '')); assembly = ''; port = 5998; process = $null; shared = @(); runs = "$root\canli\bakim" }
    $server.SettingsObject = $settings
    $server.SettingsPath = Join-Path $root 'yayin-ayar.json'
    Save-TestSettings $server
    if ($Real) { foreach ($site in @($server.Sites.Keys)) { Start-FakeApplication $server $site } }
    return $server
}

function New-TestBinding { param($Protocol, $Ip, $Port, $HostName) return [pscustomobject]@{ protocol = $Protocol; info = "${Ip}:${Port}:${HostName}"; ip = $Ip; port = $Port; host = $HostName; certHash = $(if ($Protocol -eq 'https') { 'AB12' } else { '' }); certStore = $(if ($Protocol -eq 'https') { 'My' } else { '' }); sslFlags = $(if ($Protocol -eq 'https') { 1 } else { 0 }); external = ($Ip -ne '127.0.0.1') } }

function New-TestApplication {
    param([string]$Folder, [string]$Assembly, [string]$Version, [switch]$Real, [int]$Health = 200)
    [void][IO.Directory]::CreateDirectory($Folder)
    if ($Real) { [IO.File]::Copy((Get-FakeSiteExe), (Join-Path $Folder $Assembly), $true) } else { Write-TestFile (Join-Path $Folder $Assembly) "ikili $Version" }
    Write-TestFile (Join-Path $Folder 'surum.txt') $Version
    if ($Health -ne 200) { Write-TestFile (Join-Path $Folder 'saglik.txt') "$Health" }
}

function Save-TestSettings { param($Server) Write-TestFile $Server.SettingsPath (ConvertTo-Json $Server.SettingsObject -Depth 20) }

function Start-FakeApplication {
    param($Server, [string]$Name)
    $site = $Server.Sites[$Name]
    if (-not $Server.Real -or -not $site.assembly) { return }
    $site.process = Start-TestProcess (Join-Path $site.path $site.assembly) "app $($site.port)"
}

function Get-FakeAnswer {
    # Bellekteki site: çalışan klasördeki saglik.txt'nin kodu; süreç yoksa 503.
    param($Server, [int]$Port)
    if ($Port -eq 5998) { return 503 }
    $site = @($Server.Sites.Values | Where-Object { $_.port -eq $Port })
    if ($site.Count -eq 0) { return 200 }
    if (-not $site[0].runs) { return 503 }
    $file = Join-Path $site[0].runs 'saglik.txt'
    if (Test-Path -LiteralPath $file) { return [int](Read-Text $file) }
    return 200
}

function Get-OutsideAnswer {
    # Dışarıdan gelen istek: adresi taşıyan site bakım sitesiyse 503, değilse o sitenin yanıtı; hiçbiri değilse 0.
    param($Server, [string]$HostName)
    $site = @($Server.Sites.Values | Where-Object { @($_.bindings | Where-Object { $_.external -and $_.host -ceq $HostName }).Count -gt 0 })
    if ($site.Count -ne 1) { return 0 }
    return (Get-FakeAnswer $Server $site[0].port)
}

function New-FakeSiteLayer {
    param($Server)
    return @{
        GetSite        = {
            param($Name)
            $site = $Server.Sites[$Name]
            if ($null -eq $site) { return $null }
            [pscustomobject]@{ name = $site.name; path = $site.path; pool = $site.pool; state = $site.state; autoStart = $site.autoStart; sharedWith = @($site.shared); bindings = @($site.bindings) }
        }.GetNewClosure()
        StopPool       = {
            param($Name)
            [void]$Server.Calls.Add("StopPool $Name")
            $site = $Server.Sites[$Name]; $site.state = 'Stopped'; $site.autoStart = $false
            if ($Server.Stubborn -ccontains $Name) { return }
            $site.runs = ''
            if ($site.process) { $site.process.Kill(); [void]$site.process.WaitForExit(5000); $site.process = $null }
        }.GetNewClosure()
        StartPool      = {
            param($Name)
            [void]$Server.Calls.Add("StartPool $Name")
            $site = $Server.Sites[$Name]; $site.autoStart = $true
            if ($site.state -ne 'Started') { $site.state = 'Started'; if (-not $site.runs) { $site.runs = $site.path }; Start-FakeApplication $Server $Name }
        }.GetNewClosure()
        SetPath        = { param($Name, $Path) [void]$Server.Calls.Add("SetPath $Name"); $Server.Sites[$Name].path = $Path }.GetNewClosure()
        MoveBindings   = {
            param($From, $To, $Bindings)
            [void]$Server.Calls.Add("MoveBindings $From $To")
            $infos = @($Bindings | ForEach-Object { $_.info })
            $Server.Sites[$From].bindings = @($Server.Sites[$From].bindings | Where-Object { $infos -notcontains $_.info })
            $have = @($Server.Sites[$To].bindings | ForEach-Object { $_.info })
            $Server.Sites[$To].bindings = @($Server.Sites[$To].bindings) + @($Bindings | Where-Object { $have -notcontains $_.info })
        }.GetNewClosure()
        CertificateEnd = { param($Binding) $Server.CertificateEnd }.GetNewClosure()
    }
}

function New-TestContext {
    param($Server)
    $catalog = Read-ServiceCatalog
    $context = @{
        Catalog = $catalog; Settings = (Read-ReleaseSettings $Server.SettingsPath $catalog); SettingsPath = $Server.SettingsPath; Deadline = $null; Operator = $null; ToolProblem = { $null }; User = 'ORNEK\sahip'
        Now = { $Server.Clock }.GetNewClosure(); Sites = New-FakeSiteLayer $Server
        Probe = $(if ($Server.Real) { { param($Url, $HostHeader) if (([Uri]$Url).Port -eq 5998) { return 503 }; Invoke-HttpProbe $Url $HostHeader 5 } } else { { param($Url, $HostHeader) [void]$Server.Calls.Add("GET $Url"); foreach ($key in $Server.Health.Keys) { if ($Url -match $key) { return $Server.Health[$key] } }; Get-FakeAnswer $Server ([Uri]$Url).Port }.GetNewClosure() })
        Runtimes = { $Server.Runtimes }.GetNewClosure(); FreeBytes = { param($Path) $Server.FreeBytes }.GetNewClosure(); IsTemporaryPath = { param($Path) $false }
        Wait = { param($Seconds) [void]$Server.Calls.Add("wait $Seconds"); $Server.Clock = $Server.Clock.AddSeconds($Seconds); if ($Server.OnWait) { & $Server.OnWait }; if ($Server.Real) { Start-Sleep -Milliseconds 60 } }.GetNewClosure(); GitHubApi = 'http://127.0.0.1:1'; HttpTimeoutSeconds = 5
        RequestOwner = { param($Path) Get-RequestOwner $Path }; AccountName = { param($Sid) (New-Object Security.Principal.SecurityIdentifier($Sid)).Translate([Security.Principal.NTAccount]).Value }; IsOperator = { param($Sid) $Server.Operator }.GetNewClosure()
        ServerStart = { $Server.StartedAt }.GetNewClosure(); MongoConnections = { param($Ports) @($Server.Clients) }.GetNewClosure(); ServerEvent = { param($Text) [void]$Server.Events.Add($Text) }.GetNewClosure()
        Send = { param($Subject, $Body) if ($Server.MailBroken) { throw 'posta sunucusu yok' }; [void]$Server.Mails.Add("$Subject`n$Body") }.GetNewClosure()
        MongoSource = { param($Mongo) @{ HasOplog = $Server.Oplog; Databases = @($Server.Data.Keys | ForEach-Object { $_.Split('.')[0] } | Select-Object -Unique); Collections = @($Server.Data.Keys); Bytes = $Server.DatabaseBytes } }.GetNewClosure()
        MongoDump = { param($Mongo, $File, $Oplog) [void]$Server.Calls.Add("yedek oplog=$Oplog"); if ($Server.OnDump) { & $Server.OnDump $File }; [TestArchive]::Write($File, $Server.Data, $Oplog) }.GetNewClosure()
        Processes = $(if ($Server.Real) { { param($Folder, $Service) Get-ProcessesOf $Folder $Service } } else { { param($Folder, $Service) @($Server.Sites.Values | Where-Object { $_.runs -ieq $Folder } | ForEach-Object { 1 }) }.GetNewClosure() })
    }
    Assert-RootsSeparate $context.Settings
    Assert-RootsClear $context
    return $context
}

function New-TestPackage {
    # Üretim paketleyicisiyle, uydurma derleme çıktısından paket kurar.
    param($Server, [int]$RunNumber = 100, [string]$Commit = ('a' * 40), [string]$Version = 'yeni', [int]$Health = 200, [string[]]$Broken = @(), $History = $null)
    $published = New-TestFolder
    foreach ($service in (Read-ServiceCatalog).services) {
        $real = $Server.Real -and (Get-Field $Server.SettingsObject.services $service.name).site
        New-TestApplication (Join-Path $published $service.name) (Get-ServiceAssembly $service) $Version -Real:$real -Health $(if ($Broken -ccontains $service.name) { 500 } else { $Health })
        Write-TestFile (Join-Path $published "$($service.name)\web.config") '<configuration>derlemeden gelen</configuration>'
    }
    $output = Join-Path $Server.Root "paketler\p$RunNumber"
    $more = @{}; if ($History) { $more.History = $History }
    [void](New-ReleasePackageCore (Read-ServiceCatalog) $published $output $Commit $RunNumber $Server.Clock @more)
    Register-VerifiedPackage (New-TestContext $Server) $output 'test'
    return $output
}
