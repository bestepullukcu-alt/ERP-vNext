# Sunucu ayar dosyası. Depoda yalnız uydurma değerli örneği durur. Eksik ya da tanınmayan alan planı durdurur.

$script:SettingsShape = [ordered]@{
    repository        = 'text'
    toolSha256        = 'text?'
    timeZone          = 'text'
    operatorsGroup    = 'text'
    maintenanceSite   = 'text'
    rolloutPackage    = 'text?'
    allowAuto         = 'bool'
    diskReserve       = 'int'
    keepVersions      = 'int'
    keepBackups       = 'int'
    packageToken      = 'text'
    backupCertificate = 'text'
    protectedPaths    = 'list'
    mongoServers      = 'list'
    documentRoots     = 'list'
    services          = 'object'
    paths             = @{ releases = 'text'; packages = 'text'; backups = 'text'; state = 'text'; config = 'text'; secrets = 'text'; mongodump = 'text'; gh = 'text' }
    window            = @{ start = 'text'; end = 'text'; minimumLeftMinutes = 'int'; maxOutageMinutes = 'int' }
    notify            = @{ smtpHost = 'text'; port = 'int'; useTls = 'bool'; from = 'text'; to = 'list'; passwordName = 'text?' }
    backupProtection  = @{ employeeData = 'bool'; localBackupEncrypted = 'bool'; readers = 'list'; confirmedBy = 'text?'; confirmedAt = 'text?' }
}
$script:ServiceShape = @{ site = 'text?'; liveCommit = 'text'; knownDown = 'bool'; persistentRoot = 'text?'; port = 'int?' }
$script:MongoShape = @{ name = 'text'; uri = 'text'; passwordName = 'text?'; writers = 'list'; databases = 'list' }
$script:DocumentRootShape = @{ service = 'text'; path = 'text' }

function Assert-Shape {
    param($Object, $Shape, [string]$At)
    if ($null -eq $Object -or $Object -is [string] -or $Object -is [array]) { Stop-Release 'SETTINGS_INVALID' "Ayar alanı eksik ya da biçimi yanlış: $At" }
    $names = Get-FieldNames $Object
    foreach ($name in $names) { if (@($Shape.Keys) -cnotcontains $name) { Stop-Release 'SETTINGS_INVALID' "Ayarda tanınmayan alan: $At$name" } }
    foreach ($name in @($Shape.Keys)) {
        if ($names -cnotcontains $name) { Stop-Release 'SETTINGS_INVALID' "Ayarda eksik alan: $At$name" }
        $value = Get-Field $Object $name
        $kind = $Shape[$name]
        if ($kind -is [System.Collections.IDictionary]) { Assert-Shape $value $kind "$At$name."; continue }
        if ($kind.EndsWith('?')) { if ($null -eq $value -or $value -eq '') { continue }; $kind = $kind.TrimEnd('?') }
        $valid = switch ($kind) {
            'text' { $value -is [string] -and $value.Trim() -ne '' }
            'bool' { $value -is [bool] }
            'int' { ($value -is [int] -or $value -is [long]) -and $value -ge 0 }
            'list' { $value -is [array] }
            'object' { $value -is [System.Management.Automation.PSCustomObject] }
        }
        if (-not $valid) { Stop-Release 'SETTINGS_INVALID' "Ayar alanı boş ya da türü yanlış: $At$name" }
    }
}

function Read-ReleaseSettings {
    param([string]$Path, $Catalog)
    $settings = Read-JsonFile $Path 'SETTINGS_INVALID'
    Register-SettingsSecrets $settings
    Assert-Shape $settings $script:SettingsShape ''
    foreach ($service in $Catalog.services) {
        if ((Get-FieldNames $settings.services) -cnotcontains $service.name) { Stop-Release 'SETTINGS_INVALID' "Ayarda eksik servis: services.$($service.name)" }
    }
    foreach ($name in (Get-FieldNames $settings.services)) {
        if (@($Catalog.services | ForEach-Object { $_.name }) -cnotcontains $name) { Stop-Release 'SETTINGS_INVALID' "Ayarda katalogda olmayan servis: services.$name" }
        $entry = Get-Field $settings.services $name
        Assert-Shape $entry $script:ServiceShape "services.$name."
        if ($entry.site -and -not $entry.persistentRoot) { Stop-Release 'SETTINGS_INVALID' "Sitesi olan serviste kalıcı klasör yazılı olmalı: services.$name.persistentRoot" }
        if ($entry.liveCommit -cne 'unknown' -and $entry.liveCommit -cnotmatch '^[0-9a-f]{40}$') { Stop-Release 'SETTINGS_INVALID' "liveCommit 40 haneli commit ya da unknown olmalı: services.$name" }
    }
    for ($i = 0; $i -lt $settings.mongoServers.Count; $i++) {
        $server = $settings.mongoServers[$i]
        Assert-Shape $server $script:MongoShape "mongoServers[$i]."
        if ($server.name -cnotmatch '^[a-z0-9-]+$') { Stop-Release 'SETTINGS_INVALID' "mongoServers[$i].name yalnız küçük harf, rakam ve tire olabilir" }
        # Yazan servis yanlış yazılırsa yedekten önce durdurulmaz ve kimse fark etmez.
        if ($server.writers.Count -eq 0) { Stop-Release 'SETTINGS_INVALID' "mongoServers[$i].writers boş: bu sunucuya yazan servisler yazılmamış" }
        foreach ($name in $server.writers) {
            $entry = if ($name -is [string]) { Get-Field $settings.services $name } else { $null }
            if ($null -eq $entry -or @($Catalog.services | ForEach-Object { $_.name }) -cnotcontains $name) { Stop-Release 'SETTINGS_INVALID' "mongoServers[$i].writers içinde katalogda olmayan servis: $name" }
            if (-not $entry.site) { Stop-Release 'SETTINGS_INVALID' "mongoServers[$i].writers içindeki servisin sitesi yazılı değil: $name" }
        }
    }
    if ($settings.mongoServers.Count -eq 0) { Stop-Release 'SETTINGS_INVALID' 'mongoServers boş: yedeklenecek veri tabanı sunucusu yazılmamış' }
    for ($i = 0; $i -lt $settings.documentRoots.Count; $i++) { Assert-Shape $settings.documentRoots[$i] $script:DocumentRootShape "documentRoots[$i]." }
    foreach ($name in $script:RootNames) { if ($settings.paths.$name -cnotmatch $script:FullPathPattern) { Stop-Release 'SETTINGS_INVALID' "paths.$name tam yol olmalı" } }
    [void](Get-ReleaseTimeZone $settings)
    foreach ($edge in @($settings.window.start, $settings.window.end)) { if ($edge -cnotmatch '^([01]\d|2[0-3]):[0-5]\d$') { Stop-Release 'SETTINGS_INVALID' 'window saatleri SS:DD biçiminde olmalı' } }
    if ([TimeSpan]$settings.window.start -ge [TimeSpan]$settings.window.end) { Stop-Release 'SETTINGS_INVALID' 'window.start, window.end saatinden önce olmalı' }
    if ($settings.keepVersions -lt 2) { Stop-Release 'SETTINGS_INVALID' 'keepVersions en az 2 olmalı (çalışan + önceki)' }
    if ($settings.keepBackups -lt 1) { Stop-Release 'SETTINGS_INVALID' 'keepBackups en az 1 olmalı' }
    return $settings
}

$script:RootNames = @('releases', 'packages', 'backups', 'state')

function Assert-RootsSeparate {
    <# Dört klasör ayrı ve iç içe olmamalı: birinin temizliği ötekinin içindekini silerdi. Klasörleri açar; bu yüzden ayar
       okunurken değil, aracın kendi komutlarında koşar: istek gönderen kişinin yedek klasörüne izni yoktur. #>
    param($Settings)
    foreach ($one in $script:RootNames) {
        foreach ($other in $script:RootNames) {
            if ($one -cne $other -and [Diten.Release.PathTools]::IsSameOrInside([Diten.Release.PathTools]::FinalPath($Settings.paths.$one), [Diten.Release.PathTools]::FinalPath($Settings.paths.$other))) { Stop-Release 'SETTINGS_INVALID' "paths.$one ile paths.$other aynı ya da iç içe olamaz" }
        }
    }
}

function Register-SettingsSecrets {
    # Ayara yanlışlıkla gizli değer yazılmışsa o değer hiçbir çıktıda görünmez.
    param($Node, [string]$Name = '')
    if ($null -eq $Node) { return }
    if ($Node -is [string]) {
        if ((Test-Match $Name $script:SecretNamePattern) -and $Name -cne 'packageToken') { Add-SecretValue $Node }
        foreach ($match in [regex]::Matches($Node, '[a-z][a-z0-9+.-]*://[^\s/@:"'']*:([^\s/@"'']+)@', $script:RegexOptions)) {
            Add-SecretValue $match.Groups[1].Value
            Add-SecretValue ([Uri]::UnescapeDataString($match.Groups[1].Value))
        }
        return
    }
    if ($Node -is [array]) { foreach ($item in $Node) { Register-SettingsSecrets $item $Name }; return }
    if ($Node -is [System.Management.Automation.PSCustomObject]) { foreach ($field in (Get-FieldNames $Node)) { Register-SettingsSecrets (Get-Field $Node $field) $field } }
}

function Get-ReleaseTimeZone {
    param($Settings)
    # .NET Framework yalnız Windows saat dilimi adlarını tanır.
    $id = if ($Settings.timeZone -eq 'Europe/Istanbul') { 'Turkey Standard Time' } else { $Settings.timeZone }
    try { return [TimeZoneInfo]::FindSystemTimeZoneById($id) }
    catch { Stop-Release 'SETTINGS_INVALID' "Saat dilimi bu sunucuda tanınmıyor: $($Settings.timeZone)" }
}

function Get-ConfigValue {
    <# Servisin ayar klasöründeki tek bir ayarı okur: web.config ortam değişkeni appsettings.Production.json'u ezer.
       Değer yalnız karşılaştırmada kullanılır, hiçbir çıktıya yazılmaz. #>
    param($Context, [string]$Service, [string]$Setting)
    $folder = Join-Path $Context.Settings.paths.config $Service
    $webConfig = Join-Path $folder 'web.config'
    if (Test-Path -LiteralPath $webConfig) {
        $document = New-Object System.Xml.XmlDocument
        try { $document.Load($webConfig) } catch { Stop-Release 'CONFIG_INVALID' "web.config okunamadı: $Service" }
        $variable = $Setting.Replace(':', '__')
        foreach ($node in $document.SelectNodes('//environmentVariable')) {
            if ($node.GetAttribute('name') -ieq $variable -or $node.GetAttribute('name') -ieq $Setting) { return $node.GetAttribute('value') }
        }
    }
    $json = Join-Path $folder 'appsettings.Production.json'
    if (Test-Path -LiteralPath $json) {
        # .NET ayar dosyasında açıklama satırına izin verir; PowerShell vermez.
        $text = [regex]::Replace((Read-Text $json), '(?m)^\s*//.*$', '')
        try { $node = $text | ConvertFrom-Json } catch { Stop-Release 'CONFIG_INVALID' "appsettings.Production.json okunamadı: $Service" }
        $flat = @($node.PSObject.Properties | Where-Object { $_.Name -ieq $Setting })
        if ($flat.Count -gt 0) { return $flat[0].Value }
        foreach ($part in $Setting.Split(':')) {
            if ($node -isnot [System.Management.Automation.PSCustomObject]) { return $null }
            $match = @($node.PSObject.Properties | Where-Object { $_.Name -ieq $part })
            if ($match.Count -eq 0) { return $null }
            $node = $match[0].Value
        }
        return $node
    }
    return $null
}
