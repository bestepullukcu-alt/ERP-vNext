<# Sahip kısayolu (AC-45): kişi kendi oturumunda istek dosyası bırakır, yayın hesabının görevi onu işler. Dosyanın SAHİBİ
   Windows'un yazdığı kimliktir; içinde yazan ada bakılmaz. Yanıt ayrı dosyaya yazılır. #>

$script:TaskName = 'DitenYayin'
$script:RequestMinutes = 10

function Get-RequestOwner { param([string]$Path) return ([IO.File]::GetAccessControl($Path)).GetOwner([Security.Principal.SecurityIdentifier]).Value }

function Set-RequestOwner {
    <# Yönetici belirteciyle açılan oturumda Windows dosyanın sahibine kişiyi değil Administrators grubunu yazar; istek o zaman kişiye
       bağlanamaz. Kişi yalnız kendini sahip yazabilir. Yazamazsa istek işlenirken grup dışı sayılıp reddedilir. #>
    param([string]$Path)
    $me = [Security.Principal.WindowsIdentity]::GetCurrent().User
    if ((Get-RequestOwner $Path) -ceq $me.Value) { return }
    try { $access = New-Object Security.AccessControl.FileSecurity($Path, 'Owner'); $access.SetOwner($me); [IO.File]::SetAccessControl($Path, $access) } catch { }
}

function Test-GroupMember {
    # Yerel grup; içindeki etki alanı grupları açılmaz, kişi doğrudan üye olmalıdır.
    param([string]$Group, [string]$Sid)
    return (@(Get-LocalGroupMember -Name $Group -ErrorAction Stop | Where-Object { "$($_.SID)" -ceq $Sid }).Count -gt 0)
}

function Read-ReleaseRequest {
    <# İsteği okur ve dosyayı siler: aynı istek iki kez işlenmez. Grup dışı hesabın ya da bayat istek reddedilir. #>
    param($Context, [string]$Path)
    $id = [IO.Path]::GetFileNameWithoutExtension($Path)
    $request = $null; $failure = $null; $user = ''
    try {
        $sid = & $Context.RequestOwner $Path
        $user = & $Context.AccountName $sid
        if (-not (& $Context.IsOperator $sid)) { Stop-Release 'NOT_OPERATOR' "Bu hesap yayın başlatamaz: $user" }
        $request = Read-JsonFile $Path 'REQUEST_INVALID'
        if (((& $Context.Now) - [IO.File]::GetLastWriteTimeUtc($Path)).TotalMinutes -gt $script:RequestMinutes) { Stop-Release 'REQUEST_EXPIRED' 'İstek zamanında işlenmedi; yeniden gönderin.' }
    }
    catch { $failure = $_ }
    Assert-WriteAllowed $Context $Path
    [IO.File]::Delete($Path)
    return @{ Id = $id; User = $user; Body = $request; Failure = $failure }
}

function Get-RequestFiles { param($Context) $folder = Join-Path $Context.Settings.paths.state 'istekler'; if (-not [IO.Directory]::Exists($folder)) { return @() }; return @([IO.Directory]::GetFiles($folder, '*.json') | Sort-Object { [IO.File]::GetLastWriteTimeUtc($_) }) }

function Write-ReleaseAnswer {
    param($Context, [string]$Id, [string]$Code, [string[]]$Lines)
    $folder = Join-Path $Context.Settings.paths.state 'yanitlar'
    New-ToolFolder $Context $folder
    Write-ToolJson $Context (Join-Path $folder "$Id.json") ([ordered]@{ code = $Code; lines = @($Lines) })
}

function Invoke-ReleaseCommand {
    param($Context, $Body)
    switch -CaseSensitive ([string](Get-Field $Body 'command')) {
        'plan' {
            $result = New-ReleasePlanCore $Context (Get-LatestPackage $Context) @([string](Get-Field $Body 'service')) -Repair:([bool](Get-Field $Body 'repair'))
            return @{ Code = ''; Lines = @(Format-ReleasePlan $result.Plan) }
        }
        'release' { $result = Invoke-ReleaseCore $Context ([string](Get-Field $Body 'planId')) ([bool](Get-Field $Body 'second')) }
        'undo' { $result = Undo-ReleaseCore $Context ([bool](Get-Field $Body 'second')) }
        'clear' { $result = Clear-ReleaseHoldCore $Context ([bool](Get-Field $Body 'approved')) }
        'confirm' { $result = Confirm-ReleaseStepCore $Context ([string](Get-Field $Body 'key')) }
        default { Stop-Release 'REQUEST_INVALID' 'Tanınmayan istek.' }
    }
    return @{ Code = $result.Code; Lines = @("$($result.State): $($result.Message)") + @($result.Lines) }
}

function Get-LatestPackage {
    # İmzası doğrulanmış en yeni paket.
    param($Context)
    $folders = @([IO.Directory]::GetDirectories($Context.Settings.paths.packages) | Where-Object { Test-Path -LiteralPath (Join-Path $_ $script:ManifestName) } | Sort-Object { [int](Read-ReleaseManifest $_).runNumber } -Descending)
    if ($folders.Count -eq 0) { Stop-Release 'PACKAGE_INVALID' 'Sunucuda paket yok; önce Get-ReleasePackage.' }
    return $folders[0]
}

function Invoke-ReleaseRequests {
    # Yayın hesabının görevi: bekleyen istekleri sırayla işler.
    param($Context)
    $service = $Context.User
    while ($true) {
        $files = @(Get-RequestFiles $Context)
        if ($files.Count -eq 0) { return }
        $request = Read-ReleaseRequest $Context $files[0]
        try {
            if ($null -ne $request.Failure) { throw $request.Failure }
            $Context.User = $request.User; $Context.Operator = $request.User
            $answer = Invoke-ReleaseCommand $Context $request.Body
            Write-ReleaseAnswer $Context $request.Id $answer.Code $answer.Lines
        }
        catch { Write-ReleaseAnswer $Context $request.Id (Get-ErrorCode $_) @($_.Exception.Message) }
        finally { $Context.User = $service; $Context.Operator = $null }
    }
}

function Test-ResumeNeeded {
    <# Görev beş dakikada bir koşar; toparlanma yalnız yarım yayın varsa çağrılır. Müdahale hatırlatması beş dakikada bir değil,
       her sunucu açılışından sonra bir kez gider. #>
    param($Context)
    $journal = Read-ReleaseJournal $Context
    $state = Get-ReleaseState $journal
    if ($script:RunningStates -ccontains $state) { return $true }
    if ($state -cne 'NeedsOperator') { return $false }
    $mark = Join-Path $Context.Settings.paths.state 'son-hatirlatma.txt'
    $seen = @($journal[$journal.Count - 1].at) + @(if (Test-Path -LiteralPath $mark) { Read-Text $mark }) | ForEach-Object { [DateTime]::Parse($_, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]'AdjustToUniversal, AssumeUniversal') } | Sort-Object | Select-Object -Last 1
    if ($seen -ge (& $Context.ServerStart)) { return $false }
    Write-ToolFile $Context $mark (& $Context.Now).ToString('yyyy-MM-ddTHH:mm:ssZ')
    return $true
}

function Start-ReleaseTask {
    <# Yayın hesabının görevi: önce yarım kalan yayın toparlanır, sonra istekler işlenir. Görevi izleyen kimse yoktur; koşamazsa
       nedenini Windows olay günlüğüne yazar. Çıkış kodunu döndürür. #>
    param([string]$SettingsPath, [scriptblock]$NewContext = { New-ReleaseContext $SettingsPath -ServiceAccount }, [scriptblock]$ServerEvent = { param($Text) Write-ServerEvent $Text })
    $report = { param($Text, $Failure) try { & $ServerEvent (Protect-Text "$Text $(Get-ErrorCode $Failure): $($Failure.Exception.Message)") } catch { } }
    try { $context = & $NewContext } catch { & $report 'Yayın görevi çalışamadı' $_; return 1 }
    # Toparlanma koşamazsa istekler yine yanıtlanır; durum yarıda kaldığı için yeni yayın RESUME_REQUIRED ile durur.
    try { if (Test-ResumeNeeded $context) { [void](Resume-ReleaseCore $context) } }
    catch { if ((Get-ErrorCode $_) -cne 'RELEASE_ALREADY_RUNNING') { & $report 'Yayın toparlanamadı' $_ } }
    try { Invoke-ReleaseRequests $context } catch { & $report 'İstek işlenemedi' $_; return 1 }
    return 0
}

# ---------------------------------------------------------------- kişinin oturumunda koşan taraf

function Send-ReleaseRequest {
    <# İsteği bırakır, görevi başlatır, yanıtı bekler. #>
    param($Settings, $Body, [scriptblock]$StartTask = { & schtasks.exe /run /tn $script:TaskName | Out-Null; if ($LASTEXITCODE -ne 0) { Stop-Release 'TASK_NOT_STARTED' "Yayın görevi başlatılamadı: $($script:TaskName)" } }, [int]$WaitSeconds = 5400)
    $id = "$([DateTime]::UtcNow.ToString('yyyyMMddHHmmss'))-$([Guid]::NewGuid().ToString('N'))"
    $path = Join-Path (Join-Path $Settings.paths.state 'istekler') "$id.json"
    Write-DurableText $path (ConvertTo-StableJson $Body)
    Set-RequestOwner $path
    & $StartTask
    $answer = Join-Path (Join-Path $Settings.paths.state 'yanitlar') "$id.json"
    for ($i = 1; $i -le $WaitSeconds; $i++) {
        if (Test-Path -LiteralPath $answer) { return (Read-JsonFile $answer) }
        Start-Sleep -Seconds 1
        # Görev tam biterken bırakılan istek işlenmemiş olabilir; istek duruyorsa görev yeniden başlatılır.
        if ($i % 60 -eq 0 -and (Test-Path -LiteralPath $path)) { & $StartTask }
    }
    Stop-Release 'NO_ANSWER' 'Yayın görevi yanıt vermedi; günlüğe bakın.'
}

function Invoke-OperatorCommand {
    # Kısayol betiklerinin ortak gövdesi: isteği gönderir, yanıtı yazar, çıkış kodu döndürür.
    param([string]$SettingsPath, $Body)
    try {
        $settings = Read-ReleaseSettings $SettingsPath (Read-ServiceCatalog)
        $answer = Send-ReleaseRequest $settings $Body
        # Ayrı ikinci onay: saat aralığı dışında site kapanacaksa, ya da müdahale bitip dış giriş açılacaksa.
        $more = @{ SECOND_CONFIRMATION_REQUIRED = 'second'; APPROVAL_REQUIRED = 'approved' }[[string]$answer.code]
        if ($more) {
            foreach ($line in $answer.lines) { Write-Line $line }
            if (-not (Read-Approval 'Onaylıyor musunuz?')) { Write-Line 'Vazgeçildi; hiçbir şey değişmedi.'; return 1 }
            $Body[$more] = $true
            $answer = Send-ReleaseRequest $settings $Body
        }
        foreach ($line in $answer.lines) { Write-Line $line }
        if ($answer.code) { Write-Line "SONUÇ: $($answer.code)"; return 1 }
        return 0
    }
    catch { Write-Line "İSTEK GÖNDERİLEMEDİ $(Get-ErrorCode $_): $($_.Exception.Message)"; return 1 }
}

function Read-Approval { param([string]$Question) return ((Read-Host -Prompt "$Question (onay için EVET yazın)") -ceq 'EVET') }
