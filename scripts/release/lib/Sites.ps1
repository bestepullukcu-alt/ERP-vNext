# IIS katmanı ve sunucu ölçümleri. Yayın akışı yalnız buradaki beş işlemi çağırır; testler yerine sahte site koyar.

function New-IisSiteLayer {
    # -ConfigurationFile ve -Library yalnız testte verilir: havuza dokunmadan dosya üzerinde çalışır.
    param([string]$ConfigurationFile = '', [string]$Library = (Join-Path $env:windir 'System32\inetsrv\Microsoft.Web.Administration.dll'))
    if (-not (Test-Path -LiteralPath $Library)) { Stop-Release 'IIS_NOT_AVAILABLE' 'IIS yönetim kitaplığı bulunamadı.' }
    Add-Type -Path $Library
    $open = {
        # Her işlem yapılandırmayı yeniden okur; başka birinin değişikliği ezilmez.
        if ($ConfigurationFile) { New-Object Microsoft.Web.Administration.ServerManager($ConfigurationFile) } else { New-Object Microsoft.Web.Administration.ServerManager }
    }.GetNewClosure()
    $findPool = {
        param($Manager, $SiteName)
        $site = $Manager.Sites[$SiteName]
        if ($null -eq $site) { throw (New-Object Diten.Release.ReleaseException('SITE_NOT_FOUND', "IIS sitesi yok: $SiteName")) }
        $pool = $Manager.ApplicationPools[$site.Applications['/'].ApplicationPoolName]
        if ($null -eq $pool) { throw (New-Object Diten.Release.ReleaseException('SITE_NOT_FOUND', "Uygulama havuzu yok: $SiteName")) }
        $pool
    }
    return @{
        GetSite = {
            param($Name)
            $manager = & $open
            try {
                $site = $manager.Sites[$Name]
                if ($null -eq $site) { return $null }
                $root = $site.Applications['/']
                $pool = $manager.ApplicationPools[$root.ApplicationPoolName]
                $shared = @($manager.Sites | Where-Object { $_.Name -ne $Name } | Where-Object { @($_.Applications | Where-Object { $_.ApplicationPoolName -eq $root.ApplicationPoolName }).Count -gt 0 } | ForEach-Object { $_.Name })
                $state = 'Unknown'
                try { $state = [string]$pool.State } catch { $state = 'Unknown' }
                $bindings = foreach ($binding in $site.Bindings) {
                    [void]($binding.BindingInformation -match '^(?<ip>.*):(?<port>\d+):(?<host>[^:]*)$')
                    $ip = $Matches['ip']; $hostName = $Matches['host']; $port = [int]$Matches['port']
                    $hash = ''; $store = ''
                    if ($binding.Protocol -eq 'https') {
                        if ($binding.CertificateHash) { $hash = [BitConverter]::ToString($binding.CertificateHash) -replace '-', '' }
                        $store = [string]$binding.CertificateStoreName
                    }
                    [pscustomobject]@{
                        protocol = $binding.Protocol; info = $binding.BindingInformation; ip = $ip; port = $port; host = $hostName
                        certHash = $hash; certStore = $store; sslFlags = [int]$binding.GetAttributeValue('sslFlags')
                        external = -not (@('127.0.0.1', '[::1]') -contains $ip -or $hostName -ieq 'localhost')
                    }
                }
                return [pscustomobject]@{
                    name = $Name; path = [Environment]::ExpandEnvironmentVariables($root.VirtualDirectories['/'].PhysicalPath)
                    pool = $root.ApplicationPoolName; state = $state; autoStart = [bool]$pool.AutoStart; sharedWith = $shared; bindings = @($bindings)
                }
            }
            finally { $manager.Dispose() }
        }.GetNewClosure()
        StopPool = {
            param($Name)
            $manager = & $open
            try {
                # autoStart de kapanır: sunucu bu sırada yeniden açılırsa IIS havuzu kendiliğinden başlatmasın.
                $pool = & $findPool $manager $Name
                $pool.AutoStart = $false
                $manager.CommitChanges()
            }
            finally { $manager.Dispose() }
            if ($ConfigurationFile) { return }
            $manager = & $open
            try { $pool = & $findPool $manager $Name; if (@('Stopped', 'Stopping') -notcontains [string]$pool.State) { [void]$pool.Stop() } }
            finally { $manager.Dispose() }
        }.GetNewClosure()
        StartPool = {
            param($Name)
            $manager = & $open
            try {
                $pool = & $findPool $manager $Name
                $pool.AutoStart = $true
                $manager.CommitChanges()
            }
            finally { $manager.Dispose() }
            if ($ConfigurationFile) { return }
            # Durmakta olan havuz başlatılamaz; bitmesi beklenir.
            for ($i = 0; $i -lt 60; $i++) {
                $manager = & $open
                try {
                    $pool = & $findPool $manager $Name
                    if (@('Started', 'Starting') -contains [string]$pool.State) { return }
                    if ([string]$pool.State -eq 'Stopped') { [void]$pool.Start(); return }
                }
                finally { $manager.Dispose() }
                Start-Sleep -Seconds 1
            }
            throw (New-Object Diten.Release.ReleaseException('POOL_START_FAILED', "Havuz başlatılamadı: $Name"))
        }.GetNewClosure()
        SetPath = {
            param($Name, $Path)
            $manager = & $open
            try {
                [void](& $findPool $manager $Name)
                $manager.Sites[$Name].Applications['/'].VirtualDirectories['/'].PhysicalPath = $Path
                $manager.CommitChanges()
            }
            finally { $manager.Dispose() }
        }.GetNewClosure()
        MoveBindings = {
            # Bağlantılar tek kayıtla taşınır: ya eski sitede ya yeni sitededir, arada kalmaz.
            param($From, $To, $Bindings)
            $manager = & $open
            try {
                foreach ($name in @($From, $To)) { [void](& $findPool $manager $name) }
                $source = $manager.Sites[$From]; $target = $manager.Sites[$To]
                foreach ($binding in @($Bindings)) {
                    foreach ($old in @($source.Bindings | Where-Object { $_.Protocol -eq $binding.protocol -and $_.BindingInformation -eq $binding.info })) { $source.Bindings.Remove($old, $true) }
                    if (@($target.Bindings | Where-Object { $_.Protocol -eq $binding.protocol -and $_.BindingInformation -eq $binding.info }).Count -gt 0) { continue }
                    if ($binding.protocol -eq 'https' -and $binding.certHash) {
                        $hash = New-Object byte[] ($binding.certHash.Length / 2)
                        for ($i = 0; $i -lt $hash.Length; $i++) { $hash[$i] = [Convert]::ToByte($binding.certHash.Substring($i * 2, 2), 16) }
                        [void]$target.Bindings.Add($binding.info, $hash, $binding.certStore, [Microsoft.Web.Administration.SslFlags][int]$binding.sslFlags)
                    }
                    else { [void]$target.Bindings.Add($binding.info, $binding.protocol) }
                }
                $manager.CommitChanges()
            }
            finally { $manager.Dispose() }
        }.GetNewClosure()
        CertificateEnd = {
            # Dış bağlantının sertifikasının bitiş anı (UTC); sertifika bulunamazsa $null.
            param($Binding)
            if (-not $Binding.certHash) { return $null }
            $store = if ($Binding.certStore) { $Binding.certStore } else { 'My' }
            $certificate = Get-Item -LiteralPath "Cert:\LocalMachine\$store\$($Binding.certHash)" -ErrorAction SilentlyContinue
            if ($null -eq $certificate) { return $null }
            return $certificate.NotAfter.ToUniversalTime()
        }
    }
}

function Invoke-HttpProbe {
    # Yalnız GET, oturumsuz, yönlendirme izlenmez. Dönen kod; yanıt yoksa 0.
    param([string]$Url, [string]$HostHeader = '', [int]$TimeoutSeconds = 30)
    $request = [Net.HttpWebRequest]::Create($Url)
    $request.Method = 'GET'; $request.AllowAutoRedirect = $false; $request.KeepAlive = $false; $request.Proxy = $null
    $request.Timeout = $TimeoutSeconds * 1000; $request.ReadWriteTimeout = $TimeoutSeconds * 1000; $request.UserAgent = 'diten-yayin'
    if ($HostHeader) { $request.Host = $HostHeader }
    $response = $null
    try { $response = $request.GetResponse(); return [int]$response.StatusCode }
    catch [Net.WebException] {
        if ($null -ne $_.Exception.Response) { $response = $_.Exception.Response; return [int]$response.StatusCode }
        return 0
    }
    finally { if ($null -ne $response) { $response.Dispose() } }
}

function Get-InternalAddress {
    # Sitenin iç adresi: sunucunun kendisine açık http bağlantısı; birden çoksa ayardaki ya da katalogdaki port.
    param($Site, $Port)
    $open = @($Site.bindings | Where-Object { $_.protocol -eq 'http' -and (-not $_.external -or $_.ip -eq '*' -or $_.ip -eq '') })
    if ($open.Count -eq 0) { return $null }
    $chosen = @($open | Where-Object { $_.port -eq $Port }) + @($open | Where-Object { -not $_.external }) + $open | Select-Object -First 1
    return @{ Url = "http://127.0.0.1:$($chosen.port)"; Host = $chosen.host; Port = $chosen.port; Info = $chosen.info }
}

function New-ReleaseContext {
    param([string]$SettingsPath, [switch]$ServiceAccount)
    $catalog = Read-ServiceCatalog
    $settings = Read-ReleaseSettings $SettingsPath $catalog
    Assert-RootsSeparate $settings
    $context = @{
        Catalog      = $catalog
        Settings     = $settings
        SettingsPath = $SettingsPath
        Deadline     = $null
        # İsteği gönderen, grup üyeliği denetlenmiş kişi; onarım bunu ister.
        Operator     = $null
        User         = [Security.Principal.WindowsIdentity]::GetCurrent().Name
        Now          = { [DateTime]::UtcNow }
        Sites        = New-IisSiteLayer
        Probe        = { param($Url, $HostHeader) Invoke-HttpProbe $Url $HostHeader }
        Runtimes     = { try { @(& dotnet --list-runtimes) } catch { @() } }
        FreeBytes    = { param($Path) (New-Object IO.DriveInfo([IO.Path]::GetPathRoot($Path))).AvailableFreeSpace }
        Wait         = { param($Seconds) Start-Sleep -Seconds $Seconds }
        GitHubApi    = 'https://api.github.com'
        HttpTimeoutSeconds = 30
        IsTemporaryPath = { param($Path) Test-TemporaryPath $Path }
        Processes    = { param($Folder, $Service) Get-ProcessesOf $Folder $Service }
        MongoConnections = { param($Ports) Get-MongoConnections $Ports }
        ServerStart  = { (Get-CimInstance Win32_OperatingSystem).LastBootUpTime.ToUniversalTime() }
        RequestOwner = { param($Path) Get-RequestOwner $Path }
        AccountName  = { param($Sid) (New-Object Security.Principal.SecurityIdentifier($Sid)).Translate([Security.Principal.NTAccount]).Value }
        ServerEvent  = { param($Text) Write-ServerEvent $Text }
    }
    # Araç klasörüne yazabilme yalnız yayın hesabında aranır; yönetici zaten yazabilir.
    $checkWrite = [bool]$ServiceAccount
    $context.ToolProblem = { Get-ToolProblem $settings -CheckWrite:$checkWrite }.GetNewClosure()
    $context.IsOperator = { param($Sid) Test-GroupMember $settings.operatorsGroup $Sid }.GetNewClosure()
    $context.MongoSource = { param($Server) Get-MongoSource $context $Server }.GetNewClosure()
    $context.MongoDump = { param($Server, $File, $Oplog) Invoke-MongoDump $context $Server $File $Oplog }.GetNewClosure()
    $context.Send = { param($Subject, $Body) Send-SmtpMessage $context $Subject $Body }.GetNewClosure()
    Assert-RootsClear $context
    return $context
}
