# Yayın notları: okuma, PR denetimi, geçmiş, aşama birleştirme ve dönüş güvenliği.

$script:NotesFolder = 'execution/release/yayin-notlari'
$script:StartNoteId = 'baslangic'
$script:NoteCheckScript = 'scripts/release/Test-ReleaseNotes.ps1'
$script:SharedFolders = @('services/Diten.Building.Blocks/', 'services/Diten.Platform.Common/', 'services/Diten.Platform.Contracts/')

# Bu yollardan biri değişirse not istenir (AC-40).
$script:NoteRules = [ordered]@{
    'veri modeli (Domain)'     = '^services/[^/]+/src/[^/]+\.Domain/'
    'kalıcılık (Persistence)'  = '^services/[^/]+/src/[^/]+\.Persistence/'
    'Platform.Infrastructure'  = '^services/Diten\.Platform/src/Diten\.Platform\.Infrastructure/'
    'Building.Blocks'          = '^services/Diten\.Building\.Blocks/'
    'Platform.Common'          = '^services/Diten\.Platform\.Common/'
    'Platform.Contracts'       = '^services/Diten\.Platform\.Contracts/'
    'appsettings.json'         = '(^|/)appsettings\.json$'
    'ocelot.json'              = '(^|/)ocelot\.json$'
    'katalog yükleyici'        = '(/BusinessReferenceDataCatalogLoad[^/]*\.cs$)|(^services/Diten\.Platform/src/Diten\.Platform\.API/Seed/)'
    'izin bildirimi'           = '^services/[^/]+/src/.*(ManifestProvider|Permissions|PermissionCatalog)\.cs$'
    'scripts/golive'           = '^scripts/golive/'
    'post-deploy-steps.md'     = '(^|/)post-deploy-steps\.md$'
}
$script:ContractPath = '^services/[^/]+/src/[^/]+\.api/(.+/)?(Controllers|Contracts?|Models|Features|InternalAccess)/'

# ---------------------------------------------------------------- git

function Invoke-Git {
    # Çıktı UTF-8 okunur (PowerShell 5.1 boru hattı dosya adı ve not metnindeki Türkçe harfi bozar).
    param([string]$Repository, [string[]]$Arguments, [switch]$AllowFailure)
    $info = New-Object Diagnostics.ProcessStartInfo('git', ((@('-c', 'core.quotepath=false') + $Arguments | ForEach-Object { '"' + $_ + '"' }) -join ' '))
    $info.WorkingDirectory = $Repository; $info.UseShellExecute = $false; $info.CreateNoWindow = $true
    $info.RedirectStandardOutput = $true; $info.RedirectStandardError = $true; $info.StandardOutputEncoding = $script:Utf8
    $process = [Diagnostics.Process]::Start($info)
    try {
        $errors = $process.StandardError.ReadToEndAsync()
        $text = $process.StandardOutput.ReadToEnd()
        $process.WaitForExit()
        if ($process.ExitCode -ne 0) {
            if ($AllowFailure) { return $null }
            Stop-Release 'GIT_FAILED' "git $($Arguments[0]) başarısız: $($errors.Result.Trim())"
        }
        return $text
    }
    finally { $process.Dispose() }
}

function Get-GitLines { param([string]$Repository, [string[]]$Arguments) return @((Invoke-Git $Repository $Arguments) -split "`r?`n" | Where-Object { $_ }) }

function Get-GitChanges {
    # İki commit arasındaki dosyalar: durum (A/M/D), silinen satır sayısı. Ad değişikliği silme + eklemedir.
    param([string]$Repository, [string]$Base, [string]$Head)
    $status = @{}
    foreach ($line in (Get-GitLines $Repository @('diff', '--name-status', '--no-renames', $Base, $Head))) { $parts = $line.Split("`t"); $status[$parts[1]] = $parts[0] }
    foreach ($line in (Get-GitLines $Repository @('diff', '--numstat', '--no-renames', $Base, $Head))) {
        $parts = $line.Split("`t")
        # İkili dosyada satır sayılmaz ("-"): var olan dosya değiştiyse silinmiş satır gibi sayılır.
        $removed = if ($parts[1] -eq '-') { if ($status[$parts[2]] -eq 'A') { 0 } else { 1 } } else { [int]$parts[1] }
        [pscustomobject]@{ Path = $parts[2]; Status = $status[$parts[2]]; Removed = $removed }
    }
}

# ---------------------------------------------------------------- hangi değişiklik not ister, hangi servise değer

function Get-ServiceFolder { param($Service) if ($Service.project -cmatch '^(services/[^/]+/)') { return $Matches[1] }; return ((Split-Path $Service.project -Parent).Replace('\', '/') + '/') }

function Get-ProjectClosure {
    # Servisin derlemesine giren bütün proje klasörleri (ProjectReference zinciri).
    param([string]$Repository, [string]$Project)
    $folders = New-Object 'System.Collections.Generic.HashSet[string]'
    $pending = New-Object 'System.Collections.Generic.Stack[string]'
    $root = [IO.Path]::GetFullPath($Repository).TrimEnd('\') + '\'
    $pending.Push([IO.Path]::GetFullPath((Join-Path $root $Project)))
    while ($pending.Count -gt 0) {
        $file = $pending.Pop()
        if (-not [IO.File]::Exists($file) -or -not $folders.Add([IO.Path]::GetDirectoryName($file).Substring($root.Length).Replace('\', '/') + '/')) { continue }
        foreach ($match in [regex]::Matches((Read-Text $file), '<ProjectReference[^>]*\sInclude\s*=\s*"([^"]+)"', $script:RegexOptions)) { $pending.Push([IO.Path]::GetFullPath((Join-Path (Split-Path $file -Parent) $match.Groups[1].Value))) }
    }
    return , @($folders)
}

function New-TouchIndex { param([string]$Repository, $Catalog) $index = [ordered]@{}; foreach ($service in $Catalog.services) { $index[$service.name] = @{ Folder = Get-ServiceFolder $service; Projects = Get-ProjectClosure $Repository $service.project } }; return $index }

function Get-TouchedServices {
    <# Değişen dosyanın girdiği servisler. Derleme zincirinde bulunmayan üretim dosyası kendi servisine, o da yoksa
       (ortak kütüphane, kök derleme ayarı) bütün servislere değer sayılır. Test ve belge hiçbirine değmez. #>
    param($Index, [string[]]$Paths)
    $touched = @{}
    foreach ($path in $Paths) {
        if (Test-Match $path '^services/[^/]+/tests/|\.md$|^gateway/Diten\.ApiGateway\.Tests/|^frontend/Diten\.Web/tests/') { continue }
        $found = @($Index.Keys | Where-Object { $name = $_; @($Index[$name].Projects | Where-Object { $path.StartsWith($_, [StringComparison]::OrdinalIgnoreCase) }).Count -gt 0 })
        if ($found.Count -eq 0) { $found = @($Index.Keys | Where-Object { $path.StartsWith($Index[$_].Folder, [StringComparison]::OrdinalIgnoreCase) }) }
        if ($found.Count -eq 0 -and ((Test-Match $path '(^|/)(Directory\.[^/]+\.(props|targets)|global\.json|nuget\.config)$') -or @($script:SharedFolders | Where-Object { $path.StartsWith($_, [StringComparison]::OrdinalIgnoreCase) }).Count -gt 0)) { $found = @($Index.Keys) }
        foreach ($name in $found) { $touched[$name] = $true }
    }
    return , @($Index.Keys | Where-Object { $touched.ContainsKey($_) })
}

function Get-NoteReasons {
    # Not gerektiren yollar ve nedenleri; boşsa not istenmez.
    param([object[]]$Changes)
    foreach ($change in $Changes) {
        foreach ($name in $script:NoteRules.Keys) {
            if (Test-Match $change.Path $script:NoteRules[$name]) { [pscustomobject]@{ Path = $change.Path; Reason = $name }; break }
        }
        if (-not (Test-Match $change.Path $script:ContractPath)) { continue }
        if ($change.Removed -gt 0) { [pscustomobject]@{ Path = $change.Path; Reason = 'servis sözleşmesinde var olan satır değişti' }; continue }
        $own = $change.Path.Split('/')[1]
        if (@($Changes | Where-Object { (Test-Match $_.Path '^services/[^/]+/src/') -and $_.Path.Split('/')[1] -ne $own }).Count -gt 0) { [pscustomobject]@{ Path = $change.Path; Reason = 'sözleşmeye ekleme, başka servisin koduyla birlikte' } }
    }
}

# ---------------------------------------------------------------- not dosyası

function Test-NoteFields {
    param($Errors, $Object, [string[]]$Expected, [string]$At)
    $names = @(Get-FieldNames $Object)
    foreach ($name in $names) { if ($Expected -cnotcontains $name) { [void]$Errors.Add("tanınmayan alan: $At$name") } }
    foreach ($name in $Expected) { if ($names -cnotcontains $name) { [void]$Errors.Add("eksik alan: $At$name") } }
}

function Read-ReleaseNote {
    <# Not metnini okur ve biçimini denetler. Hatalı not atılmaz: Valid = $false döner, plan onu `unsafe` ve elle
       adımlı sayar (AC-35). #>
    param([string]$Id, [AllowNull()][string]$Text, $Catalog)
    $errors = New-Object System.Collections.ArrayList
    $start = $Id -ceq $script:StartNoteId
    $note = @{ Id = $Id; Start = $start; Valid = $false; Errors = $errors; Stages = @(); StartupWrites = $null; RequiredSettings = @(); Raw = $null }
    try { $raw = $Text | ConvertFrom-Json } catch { $raw = $null }
    if ($raw -isnot [System.Management.Automation.PSCustomObject]) { [void]$errors.Add('dosya okunamadı (JSON değil)'); return $note }
    $note.Raw = $raw
    $fields = @('id', 'stages', 'startupWrites', 'requiredSettings')
    if ($start) { $fields += 'endCommit', 'services', 'author', 'approver', 'trialService', 'trialRecord' }
    Test-NoteFields $errors $raw $fields ''
    if ($errors.Count -gt 0) { return $note }
    if ($raw.id -cne $Id) { [void]$errors.Add("id dosya adıyla aynı değil: $($raw.id)") }
    if ($Id -cnotmatch '^[a-z0-9][a-z0-9-]{1,80}$') { [void]$errors.Add('kimlik yalnız küçük harf, rakam ve tire olabilir') }
    if ($raw.startupWrites -isnot [bool]) { [void]$errors.Add('startupWrites true ya da false olmalı') }
    $known = @($Catalog.services | ForEach-Object { $_.name })
    $stages = Get-Field $raw 'stages'
    if ($stages -isnot [array] -or $stages.Count -eq 0) { [void]$errors.Add('stages boş ya da liste değil'); return $note }
    $seen = @{}
    $list = New-Object System.Collections.ArrayList
    foreach ($stage in $stages) {
        $at = "stages[$($list.Count)]."
        $expected = @('services', 'before', 'after', 'rollback') + @(if ($start) { 'interimOk' })
        $count = $errors.Count
        Test-NoteFields $errors $stage $expected $at
        if ($errors.Count -gt $count) { return $note }
        foreach ($name in @('services', 'before', 'after')) {
            $value = Get-Field $stage $name
            if ($value -isnot [array] -or @($value | Where-Object { $_ -isnot [string] -or -not $_.Trim() }).Count -gt 0) { [void]$errors.Add("$at$name metin listesi olmalı"); return $note }
        }
        if ($stage.services.Count -eq 0) { [void]$errors.Add("${at}services boş") }
        foreach ($name in $stage.services) {
            if ($known -cnotcontains $name) { [void]$errors.Add("tanınmayan servis: $name") }
            if ($seen.ContainsKey($name)) { [void]$errors.Add("servis iki kez yazılmış: $name") }
            $seen[$name] = $true
        }
        if (@('safe', 'unsafe') -cnotcontains $stage.rollback) { [void]$errors.Add("${at}rollback safe ya da unsafe olmalı") }
        if ($start -and $stage.interimOk -isnot [bool]) { [void]$errors.Add("${at}interimOk true ya da false olmalı") }
        [void]$list.Add(@{ Services = @($stage.services); Before = @($stage.before); After = @($stage.after); Rollback = $stage.rollback; InterimOk = $(if ($start) { $stage.interimOk } else { $true }) })
    }
    $settings = Get-Field $raw 'requiredSettings'
    if ($settings -isnot [array]) { [void]$errors.Add('requiredSettings liste olmalı'); return $note }
    foreach ($setting in $settings) {
        $count = $errors.Count
        Test-NoteFields $errors $setting @('service', 'name') 'requiredSettings.'
        if ($errors.Count -gt $count) { return $note }
        if ($known -cnotcontains $setting.service) { [void]$errors.Add("tanınmayan servis: $($setting.service)") }
        # Yalnız ad: eşittir işareti ya da boşluk, yanına değer yazıldığını gösterir.
        if ($setting.name -cnotmatch '^[A-Za-z0-9_.:-]+$') { [void]$errors.Add('requiredSettings.name yalnız ayar adı olmalı') }
    }
    if ($start) {
        foreach ($name in (Get-FieldNames $raw.services)) {
            if ($known -cnotcontains $name) { [void]$errors.Add("tanınmayan servis: $name") }
            if (@('safe', 'unsafe') -cnotcontains (Get-Field $raw.services $name)) { [void]$errors.Add("services.$name safe ya da unsafe olmalı") }
        }
        foreach ($name in @($seen.Keys)) { if ((Get-FieldNames $raw.services) -cnotcontains $name) { [void]$errors.Add("aşamadaki servisin satırı yok: services.$name") } }
        Test-StartStages $errors $raw $list
    }
    $note.Stages = $list.ToArray(); $note.StartupWrites = $raw.startupWrites; $note.RequiredSettings = @($settings)
    $note.Valid = $errors.Count -eq 0
    return $note
}

function Test-StartStages {
    # Başlangıç notunun aşama kuralları (AC-65, AC-66).
    param($Errors, $Raw, $Stages)
    if (-not "$($Raw.trialService)".Trim() -or ($Stages[0].Services -join ',') -cne $Raw.trialService) { [void]$Errors.Add('ilk aşama yalnız deneme servisini içermeli (trialService)') }
    if (@('platform', 'auth') -ccontains $Raw.trialService) { [void]$Errors.Add('deneme servisi platform ya da auth olamaz') }
    if (-not $Stages[0].InterimOk) { [void]$Errors.Add('ilk aşama başka aşamaya bağlı olamaz (interimOk true olmalı)') }
    if (-not $Stages[$Stages.Count - 1].InterimOk) { [void]$Errors.Add('son aşamanın interimOk değeri true olmalı') }
    if ("$($Raw.trialRecord)" -cnotmatch '^https://\S+$|^[\w./-]+\.(json|md|txt)$') { [void]$Errors.Add('trialRecord: deneme kaydının bağı yok') }
    foreach ($pair in @(@('mdm', 'web'), @('platform', 'auth'))) {
        $at = foreach ($name in $pair) { for ($i = 0; $i -lt $Stages.Count; $i++) { if ($Stages[$i].Services -ccontains $name) { $i } } }
        if (@($at).Count -gt 0 -and (@($at).Count -ne 2 -or $at[0] -ne $at[1])) { [void]$Errors.Add("$($pair -join ' ile ') aynı aşamada olmalı") }
    }
}

function Test-StartNoteRecord {
    <# Başlangıç notunun depoya bakan kuralları (AC-63): bitiş commit'i ve iki ayrı kişi. Kişi, approvers.tsv'deki kişi
       kodudur; hesap adı yazılmışsa kişisine çevrilir, böylece aynı kişinin ikinci hesabı ikinci göz sayılmaz. #>
    param($Note, [string]$ApproversText, [AllowNull()][string]$CheckMerge)
    $raw = $Note.Raw
    if (-not $CheckMerge -or $raw.endCommit -cne $CheckMerge) { [void]$Note.Errors.Add('endCommit, not denetimini ana dala getiren birleştirme değil') }
    $people = @{}
    foreach ($line in ($ApproversText -split "`r?`n" | Where-Object { $_.Trim() } | Select-Object -Skip 1)) {
        $columns = $line.Split("`t")
        $person = @{ Person = $columns[1]; High = ($columns[3].Trim() -ceq 'evet') }
        $people[$columns[0].Trim().ToLowerInvariant()] = $person
        $people[$columns[1].Trim().ToLowerInvariant()] = $person
    }
    $author = $people["$($raw.author)".Trim().ToLowerInvariant()]
    $approver = $people["$($raw.approver)".Trim().ToLowerInvariant()]
    if ($null -eq $author) { [void]$Note.Errors.Add('author onaylayanlar listesinde yok') }
    if ($null -eq $approver -or -not $approver.High) { [void]$Note.Errors.Add('approver listede yüksek risk yetkilisi değil') }
    if ($null -ne $author -and $null -ne $approver -and $author.Person -ceq $approver.Person) { [void]$Note.Errors.Add('notu yazan ile onaylayan aynı kişi') }
    $Note.Valid = $Note.Errors.Count -eq 0
}

# ---------------------------------------------------------------- PR denetimi ve paket geçmişi

function Get-NoteCheckMerge {
    # Not denetimini bu dala getiren birleştirme: denetim betiğinin ilk ebeveyn çizgisinde ilk göründüğü commit.
    param([string]$Repository, [string]$Commit)
    $found = @(Get-GitLines $Repository @('log', '--first-parent', '-m', '--diff-filter=A', '--format=%H', $Commit, '--', $script:NoteCheckScript))
    if ($found.Count -eq 0) { return $null }
    return $found[$found.Count - 1]
}

function Get-NoteId { param([string]$Path) if ($Path -cmatch "^$([regex]::Escape($script:NotesFolder))/([^/]+)\.json$") { return $Matches[1] }; return $null }

function Read-NoteAt { param([string]$Repository, [string]$Commit, [string]$Id) return (Invoke-Git $Repository @('show', "${Commit}:$($script:NotesFolder)/$Id.json") -AllowFailure) }

function Test-ReleaseNotesCore {
    # PR'ın not denetimi: sorun listesi döner; boşsa denetim yeşildir.
    param([string]$Repository, [string]$Base, [string]$Head, $Catalog)
    $changes = @(Get-GitChanges $Repository $Base $Head)
    $valid = 0
    foreach ($change in $changes) {
        $id = Get-NoteId $change.Path
        if (-not $id) { continue }
        if ($change.Status -eq 'D') { "Yayın notu silinemez: $id"; continue }
        $note = Read-ReleaseNote $id (Read-NoteAt $Repository $Head $id) $Catalog
        if ($note.Start -and $note.Valid) { Test-StartNoteRecord $note (Invoke-Git $Repository @('show', "${Head}:execution/approvals/approvers.tsv")) (Get-NoteCheckMerge $Repository $Base) }
        foreach ($problem in $note.Errors) { "Yayın notu geçersiz: $id — $problem" }
        if ($change.Status -eq 'A' -and $note.Valid -and -not $note.Start) { $valid++ }
    }
    $reasons = @(Get-NoteReasons $changes)
    if ($reasons.Count -gt 0 -and $valid -eq 0) {
        "Bu PR yayın notu taşımalı ($($script:NotesFolder)/<kimlik>.json); not isteyen $($reasons.Count) değişiklik var."
        $reasons | Select-Object -First 10 | ForEach-Object { "  - $($_.Path) ($($_.Reason))" }
    }
}

function Get-ReleaseHistory {
    <# Paketin geçmişi: not denetimini getiren birleştirmeden paketin commit'ine kadar her ana dal birleştirmesi.
       Notların metni de pakete girer; sunucuda depo yoktur. #>
    param([string]$Repository, [string]$Commit, $Catalog)
    $result = @{ historyStart = ''; history = @(); notes = @(); startNote = $null }
    $start = Get-NoteCheckMerge $Repository $Commit
    if (-not $start) { return $result }
    $result.historyStart = $start
    $index = New-TouchIndex $Repository $Catalog
    $history = New-Object System.Collections.ArrayList
    $notes = New-Object System.Collections.ArrayList
    foreach ($merge in (Get-GitLines $Repository @('rev-list', '--first-parent', '--reverse', "$start..$Commit"))) {
        $changes = @(Get-GitChanges $Repository "$merge^1" $merge)
        $ids = @($changes | Where-Object { $_.Status -eq 'A' } | ForEach-Object { Get-NoteId $_.Path } | Where-Object { $_ -and $_ -cne $script:StartNoteId })
        $reasons = @(Get-NoteReasons $changes)
        $services = Get-TouchedServices $index @($changes | ForEach-Object { $_.Path })
        if ($reasons.Count -gt 0) {
            $asked = Get-TouchedServices $index @($reasons | ForEach-Object { $_.Path })
            # Not isteyen dosya hiçbir servise değmiyorsa (ör. canlı veri betiği) hangi servisi etkilediği bilinmez.
            $services = if ($asked.Count -gt 0) { $asked } else { @($Catalog.services | ForEach-Object { $_.name }) }
        }
        [void]$history.Add([ordered]@{ commit = $merge; notes = $ids; services = @($services); noteRequired = ($reasons.Count -gt 0); missingNote = ($reasons.Count -gt 0 -and $ids.Count -eq 0) })
        foreach ($id in $ids) { [void]$notes.Add([ordered]@{ id = $id; text = (Read-NoteAt $Repository $Commit $id) }) }
    }
    $result.history = $history.ToArray(); $result.notes = $notes.ToArray()
    $text = Read-NoteAt $Repository $Commit $script:StartNoteId
    if ($text) {
        $note = Read-ReleaseNote $script:StartNoteId $text $Catalog
        if ($note.Valid) { Test-StartNoteRecord $note (Invoke-Git $Repository @('show', "${Commit}:execution/approvals/approvers.tsv")) $start }
        if ($note.Valid) { $result.startNote = $text }
    }
    return $result
}

# ---------------------------------------------------------------- plan: aşamalar ve dönüş güvenliği

function Get-NoteAnalysis {
    <# Kapsamdaki servisler için: hangi notlar okunur, aşama sırası, dönüş güvenliği, önkoşul ve ara durum.
       -Live: servis adı → canlı commit. #>
    param($Catalog, $Manifest, [string[]]$Scope, $Live)
    $problems = New-Object System.Collections.ArrayList
    $reasons = New-Object System.Collections.ArrayList
    $information = New-Object System.Collections.ArrayList
    $history = @(Get-List $Manifest 'history')
    $positions = @{}
    if ($Manifest.historyStart) { $positions[$Manifest.historyStart] = 0; for ($i = 0; $i -lt $history.Count; $i++) { $positions[$history[$i].commit] = $i + 1 } }
    $position = @{}
    # Bilinmeyen, geçmişte olmayan ya da başlangıçtan eski sürüm: -1.
    foreach ($service in $Catalog.services) { $commit = "$($Live[$service.name])"; $position[$service.name] = if ($positions.ContainsKey($commit)) { $positions[$commit] } else { -1 } }
    $texts = @{}
    foreach ($item in @(Get-List $Manifest 'notes')) { $texts[$item.id] = $item.text }

    # Servis → o servisin canlı sürümü ile hedef arasındaki notlar.
    $used = [ordered]@{}
    $startNote = $null
    if (Get-Field $Manifest 'startNote') { $startNote = Read-ReleaseNote $script:StartNoteId $Manifest.startNote $Catalog; if (-not $startNote.Valid) { $startNote = $null } }
    $use = {
        param($Note, $At, $Service)
        if (-not $used.Contains($Note.Id)) { $used[$Note.Id] = @{ Note = $Note; At = $At; For = New-Object System.Collections.ArrayList } }
        [void]$used[$Note.Id].For.Add($Service)
    }
    $manual = New-Object System.Collections.ArrayList
    foreach ($service in $Scope) {
        if ($position[$service] -lt 0) {
            $row = if ($null -ne $startNote) { Get-Field $startNote.Raw.services $service } else { $null }
            if ($null -eq $row) { [void]$reasons.Add("${service}: canlı sürümü bilinmiyor ve başlangıç notunda satırı yok.") }
            elseif ($row -cne 'safe') { [void]$reasons.Add("${service}: başlangıç notunda unsafe.") }
            if ($null -ne $startNote -and @($startNote.Stages | Where-Object { $_.Services -ccontains $service }).Count -gt 0) { & $use $startNote 0 $service }
        }
        for ($i = [Math]::Max($position[$service], 0); $i -lt $history.Count; $i++) {
            $entry = $history[$i]
            $touches = @($entry.services) -ccontains $service
            $covered = $false
            foreach ($id in @($entry.notes)) {
                $note = Read-ReleaseNote $id $texts[$id] $Catalog
                if (-not $note.Valid) {
                    $covered = $true
                    if (-not $touches) { continue }
                    [void]$reasons.Add("${service}: yayın notu okunamadı ($id).")
                    [void]$manual.Add(@{ Service = $service; Note = $id; Text = "Yayın notu okunamadı: $id. Sahip, elle adım gerekip gerekmediğini denetler." })
                    continue
                }
                if (@($note.Stages | Where-Object { $_.Services -ccontains $service }).Count -gt 0) { $covered = $true; & $use $note ($i + 1) $service }
            }
            if ($entry.noteRequired -and $touches -and -not $covered) { [void]$reasons.Add("${service}: not isteyen değişiklik notsuz ($($entry.commit.Substring(0, 9))).") }
        }
    }

    foreach ($item in $used.Values) {
        $stages = $item.Note.Stages
        $last = -1
        for ($k = 0; $k -lt $stages.Count; $k++) {
            $mine = @($stages[$k].Services | Where-Object { $item.For -ccontains $_ })
            if ($mine.Count -gt 0) { $last = $k; if ($stages[$k].Rollback -cne 'safe') { [void]$reasons.Add("$($mine -join ', '): $($item.Note.Id) notunda unsafe.") } }
            elseif ($stages[$k].Rollback -cne 'safe') { [void]$information.Add("Kapsam dışı aşama unsafe ($($item.Note.Id)): $($stages[$k].Services -join ', ')") }
        }
        if ($item.Note.StartupWrites) { [void]$information.Add("Yeni sürüm açılışta veri yazıyor ($($item.Note.Id)).") }
        # Aynı ya da önceki aşamadaki kapsam dışı servis bu notu canlıda içermeli (AC-49).
        for ($k = 0; $k -le $last; $k++) {
            foreach ($other in $stages[$k].Services) { if ($Scope -cnotcontains $other -and $position[$other] -lt $item.At) { Add-Problem $problems 'PREREQUISITE_NOT_LIVE' "Önce canlıya çıkması gereken servis: $other ($($item.Note.Id))" } }
        }
        # Ara durumu uygun olmayan aşamada yayın bitemez (AC-66).
        for ($k = $last; -not $stages[$k].InterimOk; $k++) {
            $missing = @($stages[$k + 1].Services | Where-Object { $Scope -cnotcontains $_ -and $position[$_] -lt $item.At })
            if ($missing.Count -gt 0) { Add-Problem $problems 'INTERIM_STATE_NOT_OK' "Bu aşamadan sonra durulamaz ($($item.Note.Id)); plana şunlar da girmeli: $($missing -join ', ')"; break }
        }
    }
    $stages = @(Merge-NoteStages $Catalog $used $Scope $manual $problems)
    return @{
        Problems = $problems.ToArray(); Stages = $stages; Rollback = $(if ($reasons.Count -gt 0) { 'unsafe' } else { 'safe' })
        Reasons = @($reasons | Select-Object -Unique); Information = $information.ToArray(); Notes = @($used.Values | ForEach-Object { $_.Note })
    }
}

function Merge-NoteStages {
    <# Notların aşamaları tek sıraya birleşir (AC-47). İki not bir servis çiftini farklı grupta ya da ters sırada isterse
       plan çıkmaz; ilk not kazanmaz. Notta geçmeyen servis varsayılan sıradaki yerini alır. #>
    param($Catalog, $Used, [string[]]$Scope, $Manual, $Problems)
    $order = @{}; foreach ($service in $Catalog.services) { $order[$service.name] = $order.Count }
    $group = @{}; foreach ($name in $order.Keys) { $group[$name] = $name }
    $find = { param($Name) while ($group[$Name] -cne $Name) { $Name = $group[$Name] }; $Name }
    foreach ($item in $Used.Values) { foreach ($stage in $item.Note.Stages) { foreach ($name in $stage.Services) { $a = & $find $stage.Services[0]; $b = & $find $name; if ($a -cne $b) { $group[$b] = $a } } } }
    $edges = @{}
    foreach ($item in $Used.Values) {
        for ($k = 1; $k -lt $item.Note.Stages.Count; $k++) {
            $from = & $find $item.Note.Stages[$k - 1].Services[0]; $to = & $find $item.Note.Stages[$k].Services[0]
            if (-not $edges.ContainsKey("$from>$to")) { $edges["$from>$to"] = @{ From = $from; To = $to; Notes = @() } }
            $edges["$from>$to"].Notes += $item.Note.Id
        }
    }
    $left = New-Object System.Collections.ArrayList
    foreach ($name in $order.Keys) { if ((& $find $name) -ceq $name) { [void]$left.Add($name) } }
    $rank = @{}; foreach ($name in $order.Keys) { $root = & $find $name; if (-not $rank.ContainsKey($root) -or $order[$name] -lt $rank[$root]) { $rank[$root] = $order[$name] } }
    $sorted = New-Object System.Collections.ArrayList
    while ($left.Count -gt 0) {
        $ready = @($left | Where-Object { $name = $_; @($edges.Values | Where-Object { $_.To -ceq $name -and $left -ccontains $_.From }).Count -eq 0 } | Sort-Object { $rank[$_] })
        if ($ready.Count -eq 0) {
            $notes = @($edges.Values | Where-Object { $left -ccontains $_.From -and $left -ccontains $_.To } | ForEach-Object { $_.Notes })
            # Kendi içinde tutarlı bir notu çeviren, onunla servis paylaşan öteki nottur; ikisi de yazılır.
            $names = @($left)
            $notes += @($Used.Values | Where-Object { @($_.Note.Stages | Where-Object { $_.Services.Count -gt 1 -and @($_.Services | Where-Object { $names -ccontains (& $find $_) }).Count -gt 0 }).Count -gt 0 } | ForEach-Object { $_.Note.Id })
            Add-Problem $Problems 'STAGE_CONFLICT' "Yayın notları farklı sıra ya da grup istiyor: $(@($notes | Sort-Object -Unique) -join ', '). Sürüm bölünmeli."
            return @()
        }
        [void]$sorted.Add($ready[0]); $left.Remove($ready[0])
    }
    $no = 0
    foreach ($root in $sorted) {
        $services = @($order.Keys | Where-Object { $Scope -ccontains $_ -and (& $find $_) -ceq $root } | Sort-Object { $order[$_] })
        if ($services.Count -eq 0) { continue }
        $no++
        $before = New-Object System.Collections.ArrayList; $after = New-Object System.Collections.ArrayList; $interim = $true
        foreach ($item in $Used.Values) {
            foreach ($stage in @($item.Note.Stages | Where-Object { @($_.Services | Where-Object { $item.For -ccontains $_ -and $services -ccontains $_ }).Count -gt 0 })) {
                foreach ($text in $stage.Before) { [void]$before.Add((New-ManualStep $item.Note.Id 'before' $text)) }
                foreach ($text in $stage.After) { [void]$after.Add((New-ManualStep $item.Note.Id 'after' $text)) }
                if (-not $stage.InterimOk) { $interim = $false }
            }
        }
        foreach ($step in @($Manual | Where-Object { $services -ccontains $_.Service })) { if (@($before | Where-Object { $_.note -ceq $step.Note }).Count -eq 0) { [void]$before.Add((New-ManualStep $step.Note 'before' $step.Text)) } }
        [ordered]@{ no = $no; services = $services; before = $before.ToArray(); after = $after.ToArray(); interimOk = $interim }
    }
}

function New-ManualStep { param([string]$Note, [string]$Kind, [string]$Text) return [ordered]@{ key = (Get-TextSha256 "$Note|$Kind|$Text").Substring(0, 12); note = $Note; text = $Text } }

function Test-RequiredSettings {
    # Notların istediği ayarın yalnız ADI aranır; bulunan değer hiçbir yere yazılmaz (AC-51).
    param($Context, $Notes, [string[]]$Scope, $Problems)
    foreach ($note in $Notes) {
        foreach ($setting in $note.RequiredSettings) {
            if ($Scope -cnotcontains $setting.service) { continue }
            $value = Get-ConfigValue $Context $setting.service $setting.name
            if ($null -eq $value -or "$value" -eq '') { Add-Problem $Problems 'SETTING_MISSING' "Sunucuda ayar eksik: $($setting.service) · $($setting.name) ($($note.Id))" }
        }
    }
}
