# Ortak yardımcılar: hata kodu, JSON, özet, maskeleme, korunan yol denetimi, diske zorlanan yazma.

$script:Utf8 = New-Object System.Text.UTF8Encoding($false)
$script:SecretValues = New-Object 'System.Collections.Generic.HashSet[string]'
$script:SecretNamePattern = '(password|passwd|pwd|secret|token|api[_-]?key|parola|[sş][iıİ]fre)$'
$script:FullPathPattern = '^[A-Za-z]:\\'
# Aracın açtığı klasörlerin adları; temizlik yalnız bunlara uyanı siler.
$script:ReleaseNamePattern = '^\d{8}-\d+-[0-9a-f]{9}(-r\d+)?$'
$script:BackupNamePattern = '^[0-9a-z-]+__\d{14}$'

function Stop-Release {
    param([Parameter(Mandatory = $true)][string]$Code, [Parameter(Mandatory = $true)][string]$Message)
    throw (New-Object Diten.Release.ReleaseException($Code, (Protect-Text $Message)))
}

function Get-ErrorCode {
    # Beklenen duruşun kodu; beklenmeyen hata UNEXPECTED_ERROR olur.
    param($ErrorRecord)
    $e = $ErrorRecord.Exception
    while ($null -ne $e) {
        if ($e -is [Diten.Release.ReleaseException]) { return $e.Code }
        $e = $e.InnerException
    }
    return 'UNEXPECTED_ERROR'
}

# Türkçe Windows'ta büyük-küçük harf eşlemesi I ile i'yi ayrı sayar ("API" ile "api" tutmaz); bütün karşılaştırmalar
# kültürden bağımsızdır.
$script:RegexOptions = [Text.RegularExpressions.RegexOptions]'IgnoreCase, CultureInvariant'
function Test-Match { param([AllowEmptyString()][string]$Text, [string]$Pattern) return [regex]::IsMatch($Text, $Pattern, $script:RegexOptions) }

function Get-List {
    # Liste alanı; yoksa boş liste. Çağıran @( ) ile alır.
    param($Object, [string]$Name)
    $value = Get-Field $Object $Name
    if ($null -ne $value) { $value }
}

function Get-Field {
    param($Object, [string]$Name, $Default = $null)
    if ($null -eq $Object) { return $Default }
    if ($Object -is [System.Collections.IDictionary]) {
        if (-not $Object.Contains($Name)) { return $Default }
        $value = $Object[$Name]
    }
    else {
        $property = $Object.PSObject.Properties[$Name]
        if ($null -eq $property) { return $Default }
        $value = $property.Value
    }
    # Virgül: tek elemanlı ya da boş liste, dönerken açılıp listeliğini yitirmesin.
    if ($value -is [array]) { return , $value }
    return $value
}

function Get-FieldNames {
    param($Object)
    if ($null -eq $Object) { return @() }
    if ($Object -is [System.Collections.IDictionary]) { return @($Object.Keys) }
    return @($Object.PSObject.Properties | ForEach-Object { $_.Name })
}

# ---------------------------------------------------------------- gizli değer

function Add-SecretValue {
    param([string]$Value)
    if ($Value -and $Value.Length -ge 4) { [void]$script:SecretValues.Add($Value) }
}

function Protect-Text {
    # Bilinen gizli değerleri ve gizli değer biçimlerini yıldızlar. Günlük, plan, ekran ve bildirim buradan geçer.
    param([AllowNull()][AllowEmptyString()][string]$Text)
    if (-not $Text) { return $Text }
    foreach ($value in @($script:SecretValues | Sort-Object Length -Descending)) {
        $Text = $Text.Replace($value, '***')
        $Text = $Text.Replace([Uri]::EscapeDataString($value), '***')
    }
    $Text = [regex]::Replace($Text, '([a-z][a-z0-9+.-]*://)[^\s/@"'']+@', '$1***@', $script:RegexOptions)
    $Text = [regex]::Replace($Text, '\b(gh[pousr]_[A-Za-z0-9]{16,}|github_pat_[A-Za-z0-9_]{16,})', '***', $script:RegexOptions)
    $Text = [regex]::Replace($Text, '(bearer\s+)[A-Za-z0-9._~+/=-]{8,}', '$1***', $script:RegexOptions)
    $Text = [regex]::Replace($Text, '((?:password|passwd|pwd|parola|[sş][iıİ]fre|secret|token|apikey|api[_-]key)["'']?\s*[:=]\s*["'']?)[^\s"'';,&]+', '$1***', $script:RegexOptions)
    return $Text
}

function Protect-Value {
    <# Aynı maskeleme, nesnenin alanlarında tek tek. JSON'a çevrilmiş metin maskelenmez: çeviri, değerin içindeki " \ & < gibi
       karakterleri değiştirir; değer bulunamaz ya da maske JSON'u bozar. #>
    param($Value, [string]$Name = '')
    if ($null -eq $Value) { return $null }
    if ($Value -is [string]) { if ($Value -and (Test-Match $Name $script:SecretNamePattern)) { return '***' }; return (Protect-Text $Value) }
    if ($Value -is [System.Collections.IDictionary] -or $Value -is [System.Management.Automation.PSCustomObject]) {
        $copy = [ordered]@{}
        foreach ($field in (Get-FieldNames $Value)) { $copy["$field"] = Protect-Value (Get-Field $Value $field) $field }
        return $copy
    }
    if ($Value -is [System.Collections.IEnumerable]) { $list = New-Object System.Collections.ArrayList; foreach ($item in $Value) { [void]$list.Add((Protect-Value $item)) }; return , $list.ToArray() }
    return $Value
}

function Write-Line {
    # Ekrana yazılan her satır.
    param([AllowEmptyString()][string]$Text = '')
    Write-Host (Protect-Text $Text)
}

# ---------------------------------------------------------------- dosya ve JSON

function Read-Text {
    param([string]$Path)
    return [IO.File]::ReadAllText($Path, $script:Utf8)
}

function Read-JsonFile {
    param([string]$Path, [string]$Code = 'FILE_INVALID')
    if (-not (Test-Path -LiteralPath $Path -PathType Leaf)) { Stop-Release $Code "Dosya yok: $Path" }
    try { return (Read-Text $Path | ConvertFrom-Json) }
    catch { Stop-Release $Code "Dosya okunamadı (JSON bozuk): $Path" }
}

function ConvertTo-StableJson {
    # Dosyaya yazılan her JSON buradan geçer; gizli değer çevrilmeden önce maskelenir.
    param($Value)
    return (ConvertTo-Json -InputObject (Protect-Value $Value) -Depth 30)
}

function Write-DurableText {
    # Yarım dosya kalmaz: geçici ada yazılır, diske zorlanır, sonra adını alır.
    param([string]$Path, [string]$Text)
    $temporary = "$Path.yarim"
    $bytes = $script:Utf8.GetBytes($Text)
    $stream = New-Object IO.FileStream($temporary, [IO.FileMode]::Create, [IO.FileAccess]::Write, [IO.FileShare]::None)
    try { $stream.Write($bytes, 0, $bytes.Length); $stream.Flush($true) } finally { $stream.Dispose() }
    if (Test-Path -LiteralPath $Path) { [IO.File]::Replace($temporary, $Path, [NullString]::Value) } else { [IO.File]::Move($temporary, $Path) }
}

function Get-FileSha256 {
    param([string]$Path)
    $sha = [Security.Cryptography.SHA256]::Create()
    $stream = [IO.File]::Open($Path, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::ReadWrite)
    try { return ([BitConverter]::ToString($sha.ComputeHash($stream)) -replace '-', '').ToLowerInvariant() }
    finally { $stream.Dispose(); $sha.Dispose() }
}

function Get-TextSha256 {
    param([string]$Text)
    $sha = [Security.Cryptography.SHA256]::Create()
    try { return ([BitConverter]::ToString($sha.ComputeHash($script:Utf8.GetBytes($Text))) -replace '-', '').ToLowerInvariant() }
    finally { $sha.Dispose() }
}

function Get-RelativeFiles {
    # Klasördeki dosyalar, "/" ile ve sıralı. Bağlantının içine girmez.
    param([string]$Root)
    $base = [IO.Path]::GetFullPath($Root).TrimEnd('\')
    $found = New-Object 'System.Collections.Generic.List[string]'
    $pending = New-Object 'System.Collections.Generic.Stack[string]'
    $pending.Push($base)
    while ($pending.Count -gt 0) {
        $folder = $pending.Pop()
        foreach ($file in [IO.Directory]::GetFiles($folder)) { $found.Add($file.Substring($base.Length + 1).Replace('\', '/')) }
        foreach ($child in [IO.Directory]::GetDirectories($folder)) {
            if (-not [Diten.Release.PathTools]::IsLink($child)) { $pending.Push($child) }
        }
    }
    $names = $found.ToArray()
    [Array]::Sort($names, [StringComparer]::Ordinal)
    return $names
}

function Get-ToolSha256 {
    # Aracın kimliği: testler dışındaki her dosyanın adı ve özeti.
    param([string]$Root = $script:ToolRoot)
    $lines = foreach ($name in (Get-RelativeFiles $Root)) {
        if ($name -like 'tests/*') { continue }
        '{0}  {1}' -f (Get-FileSha256 (Join-Path $Root $name)), $name
    }
    return (Get-TextSha256 (@($lines) -join "`n"))
}

# ---------------------------------------------------------------- korunan yol (AC-4)

function Get-ProtectedPaths {
    param($Context)
    $settings = $Context.Settings
    $paths = @($settings.protectedPaths) + @($settings.paths.config, $settings.paths.secrets)
    $paths += @($settings.documentRoots | ForEach-Object { $_.path })
    foreach ($name in (Get-FieldNames $settings.services)) {
        $root = (Get-Field $settings.services $name).persistentRoot
        if ($root) { $paths += (Join-Path $root 'Data\uploads'), (Join-Path $root 'logs') }
    }
    return @($paths | Where-Object { $_ })
}

function Get-LiveSitePaths {
    # IIS'te kayıtlı her sitenin (bakım sitesi dahil) şu anki klasörü.
    param($Context)
    $names = @(foreach ($name in (Get-FieldNames $Context.Settings.services)) { $entry = Get-Field $Context.Settings.services $name; if ($entry.site) { $entry.site } }) + $Context.Settings.maintenanceSite
    foreach ($name in $names) { $site = & $Context.Sites.GetSite $name; if ($null -ne $site) { $site.path } }
}

function Assert-RootsClear {
    <# Aracın klasörleri canlı site klasörüyle çakışamaz. Tek istisna: siteyi araç yayınladıysa, sürümler\servis\sürüm. #>
    param($Context)
    $paths = $Context.Settings.paths
    $releases = [Diten.Release.PathTools]::FinalPath($paths.releases)
    foreach ($live in (Get-LiveSitePaths $Context)) {
        $site = [Diten.Release.PathTools]::FinalPath($live)
        foreach ($root in @($paths.releases, $paths.packages, $paths.backups, $paths.state)) {
            $real = [Diten.Release.PathTools]::FinalPath($root)
            if (-not [Diten.Release.PathTools]::IsSameOrInside($site, $real) -and -not [Diten.Release.PathTools]::IsSameOrInside($real, $site)) { continue }
            $parts = @(if ($real -ieq $releases -and $site.Length -gt $real.TrimEnd('\').Length) { $site.Substring($real.TrimEnd('\').Length).Trim('\').Split('\') })
            if ($parts.Count -eq 2 -and $parts[1] -cmatch $script:ReleaseNamePattern) { continue }
            Stop-Release 'SETTINGS_INVALID' "Aracın klasörü canlı site klasörüyle çakışıyor: $root"
        }
    }
}

function Assert-WriteAllowed {
    <# Araç yalnız kendi dört klasörüne yazar (sürümler, paketler, yedekler, durum) ve korunan yola hiç dokunmaz.
       -Remove: silinen ya da taşınan klasörün içinde korunan yol da olamaz. #>
    param($Context, [string]$Path, [switch]$Remove)
    $target = [Diten.Release.PathTools]::FinalPath($Path)
    $protectedPaths = @(Get-ProtectedPaths $Context)
    # Canlı siteler yalnız sürümler klasöründe olabilir (Assert-RootsClear); her günlük satırında IIS'e sorulmaz.
    if ($Remove -or [Diten.Release.PathTools]::IsSameOrInside($target, [Diten.Release.PathTools]::FinalPath($Context.Settings.paths.releases))) { $protectedPaths += @(Get-LiveSitePaths $Context) }
    foreach ($protected in $protectedPaths) {
        $real = [Diten.Release.PathTools]::FinalPath($protected)
        if ([Diten.Release.PathTools]::IsSameOrInside($target, $real)) { Stop-Release 'PROTECTED_PATH' "Korunan yola yazılamaz: $Path" }
        if ($Remove -and [Diten.Release.PathTools]::IsSameOrInside($real, $target)) { Stop-Release 'PROTECTED_PATH' "Bu klasörün içinde korunan yol var, silinemez: $Path" }
    }
    $paths = $Context.Settings.paths
    foreach ($root in @($paths.releases, $paths.packages, $paths.backups, $paths.state)) {
        $real = [Diten.Release.PathTools]::FinalPath($root)
        if ([Diten.Release.PathTools]::IsSameOrInside($target, $real)) {
            if ($Remove -and $target.TrimEnd('\') -ieq $real.TrimEnd('\')) { Stop-Release 'PROTECTED_PATH' "Kök klasör silinemez: $Path" }
            return
        }
    }
    Stop-Release 'PATH_NOT_ALLOWED' "Aracın klasörleri dışına yazılamaz: $Path"
}

function New-ToolFolder {
    param($Context, [string]$Path)
    Assert-WriteAllowed $Context $Path
    [void][IO.Directory]::CreateDirectory($Path)
}

function Remove-ToolFolder {
    param($Context, [string]$Path)
    if (-not [IO.Directory]::Exists($Path)) { return }
    Assert-WriteAllowed $Context $Path -Remove
    [Diten.Release.PathTools]::DeleteTree($Path)
}

function Write-ToolFile {
    param($Context, [string]$Path, [string]$Text)
    Assert-WriteAllowed $Context $Path
    Write-DurableText $Path (Protect-Text $Text)
}

function Write-ToolJson { param($Context, [string]$Path, $Value) Assert-WriteAllowed $Context $Path; Write-DurableText $Path (ConvertTo-StableJson $Value) }
