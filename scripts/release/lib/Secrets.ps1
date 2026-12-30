# Gizli değerler: her biri ayrı dosyada, bu sunucunun Windows korumasıyla şifreli. Ayar dosyası yalnız adını tutar.
# Dosyayı kimin okuyabildiğini gizli klasörün izinleri belirler (yöneticiler ve yayın hesabı).

$script:SecretEntropy = [Text.Encoding]::UTF8.GetBytes('diten-yayin')

function Get-SecretPath {
    param($Context, [string]$Name)
    if ($Name -cnotmatch '^[a-z0-9-]+$') { Stop-Release 'SECRET_NAME_INVALID' 'Gizli değer adı yalnız küçük harf, rakam ve tire olabilir.' }
    return (Join-Path $Context.Settings.paths.secrets "$Name.gizli")
}

function Test-FolderOpen {
    # Bu sunucuda oturum açan herkes klasörü okuyabiliyor, içine yazabiliyor ya da iznini değiştirebiliyor mu?
    param([string]$Path)
    $wide = @('S-1-1-0', 'S-1-5-11', 'S-1-5-4', 'S-1-5-7', 'S-1-5-32-545', 'S-1-5-32-546')
    foreach ($rule in [IO.Directory]::GetAccessControl($Path).GetAccessRules($true, $true, [Security.Principal.SecurityIdentifier])) {
        if ($rule.AccessControlType -eq 'Allow' -and $wide -ccontains $rule.IdentityReference.Value -and ([int]$rule.FileSystemRights -band 0xD00D0047)) { return $true }
    }
    return $false
}

function Assert-PrivateFolder {
    # Klasörü herkes okuyabiliyorsa değer yazılmaz: dosya bu sunucuda oturum açan herkesçe açılabilirdi.
    param([string]$Path)
    if (-not [IO.Directory]::Exists($Path)) { Stop-Release 'SECRETS_FOLDER_MISSING' "Gizli değer klasörü yok: $Path" }
    if (Test-FolderOpen $Path) { Stop-Release 'SECRETS_FOLDER_OPEN' "Gizli değer klasörü bütün kullanıcılara açık; önce izinleri daraltın: $Path" }
}

function Assert-ToolFolders {
    # Aracın öteki klasörleri de yalnız adı yazılı hesaplara açıktır; plan ve yayın buna bakar, toparlanma bakmaz.
    param($Context)
    foreach ($name in @('config', 'state', 'packages', 'releases', 'backups')) {
        $path = $Context.Settings.paths.$name
        # Yedek klasörünün yokluğunu ön denetim kendi koduyla söyler (BACKUP_TARGET_NOT_WRITABLE).
        if ($name -ceq 'backups' -and -not [IO.Directory]::Exists($path)) { continue }
        if (-not [IO.Directory]::Exists($path)) { Stop-Release 'FOLDER_MISSING' "Klasör yok; kılavuzdaki izinlerle açın: $path" }
        $folders = @($path) + @(if (@('config', 'state') -ccontains $name) { [IO.Directory]::GetDirectories($path) })
        foreach ($folder in $folders) { if (Test-FolderOpen $folder) { Stop-Release 'FOLDER_OPEN' "Klasör bütün kullanıcılara açık; önce kılavuzdaki izinleri verin: $folder" } }
    }
}

function Set-ReleaseSecretCore {
    # Yalnız kişi, sunucuda elle çağırır; yayın sırasında çağrılmaz.
    param($Context, [string]$Name, [Security.SecureString]$Value)
    $plain = (New-Object Net.NetworkCredential('', $Value)).Password
    if (-not $plain) { Stop-Release 'SECRET_EMPTY' 'Boş değer kaydedilmez.' }
    $bytes = [Security.Cryptography.ProtectedData]::Protect([Text.Encoding]::UTF8.GetBytes($plain), $script:SecretEntropy, [Security.Cryptography.DataProtectionScope]::LocalMachine)
    $path = Get-SecretPath $Context $Name
    Assert-PrivateFolder $Context.Settings.paths.secrets
    # Yarıda kesilirse eski değer yerinde kalır.
    $part = "$path.yarim"
    [IO.File]::WriteAllBytes($part, $bytes)
    if ([IO.File]::Exists($path)) { [IO.File]::Replace($part, $path, [NullString]::Value) } else { [IO.File]::Move($part, $path) }
}

function Get-ReleaseSecret {
    # Değer okunur okunmaz maskeleme listesine girer; yoksa ya da açılamıyorsa $null.
    param($Context, [string]$Name)
    if (-not $Name) { return $null }
    $path = Get-SecretPath $Context $Name
    if (-not (Test-Path -LiteralPath $path)) { return $null }
    try { $plain = [Text.Encoding]::UTF8.GetString([Security.Cryptography.ProtectedData]::Unprotect([IO.File]::ReadAllBytes($path), $script:SecretEntropy, [Security.Cryptography.DataProtectionScope]::LocalMachine)) }
    catch { return $null }
    Add-SecretValue $plain
    return $plain
}
