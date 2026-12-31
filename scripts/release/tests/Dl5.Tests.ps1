# DL-5: kesintiden toparlanma, müdahale kilidi, onarım, aşama arası elle adım, aracın bütünlüğü, ikinci onay.

function Get-Module0 { return (Get-Module DitenRelease) }

function Invoke-Killed {
    <# Yayını, günlüğe yazılan N'inci satırın hemen öncesinde ya da sonrasında öldürür: araç o noktadan sonra hiçbir şey yapmaz.
       Döner: öldü mü. Üretim işlevi değişmez; yalnız günlük yazımı araya alınır. #>
    param([int]$At, [bool]$After, [scriptblock]$Body)
    $module = Get-Module0
    & $module {
        param($At, $After)
        $script:KillAt = $At; $script:KillAfter = $After; $script:KillCount = 0; $script:RealJournal = ${function:Write-ReleaseJournal}
        Set-Item function:script:Write-ReleaseJournal {
            $script:KillCount++
            if ($script:KillCount -eq $script:KillAt -and -not $script:KillAfter) { break killed }
            & $script:RealJournal @args
            if ($script:KillCount -eq $script:KillAt) { break killed }
        }
    } $At $After
    $dead = $true
    try { :killed while ($true) { & $Body | Out-Null; $dead = $false; break killed } }
    finally { & $module { Set-Item function:script:Write-ReleaseJournal $script:RealJournal } }
    return $dead
}

function Restart-FakeServer {
    # Elektrik kesintisi: bütün süreçler gider; yalnız kendiliğinden başlayan havuzlar açılır.
    param($Server)
    foreach ($site in $Server.Sites.Values) { if ($site.autoStart) { $site.state = 'Started'; $site.runs = $site.path } else { $site.state = 'Stopped'; $site.runs = '' } }
}

function Save-Case {
    param($Server)
    $sites = @{}; foreach ($name in $Server.Sites.Keys) { $copy = $Server.Sites[$name].Clone(); $copy.bindings = @($copy.bindings); $sites[$name] = $copy }
    return @{ Sites = $sites; Journal = [IO.File]::ReadAllBytes("$($Server.Root)\durum\yayin-gunlugu.jsonl"); Clock = $Server.Clock }
}
function Restore-Case {
    param($Server, $Saved)
    foreach ($name in $Saved.Sites.Keys) { $copy = $Saved.Sites[$name].Clone(); $copy.bindings = @($copy.bindings); $Server.Sites[$name] = $copy }
    foreach ($folder in 'surumler', 'yedekler') { foreach ($path in [IO.Directory]::GetDirectories("$($Server.Root)\$folder")) { [Diten.Release.PathTools]::DeleteTree($path) } }
    [IO.File]::WriteAllBytes("$($Server.Root)\durum\yayin-gunlugu.jsonl", $Saved.Journal)
    $Server.Clock = $Saved.Clock; $Server.Mails.Clear(); $Server.Calls.Clear()
}

function Test-KillPoints {
    param([switch]$Unsafe, [string[]]$Broken = @(), [string]$Name)
    $case = New-Case -Services @('mdm', 'crm', 'inventory', 'web') -Scope @('mdm', 'crm') -Writers @('mdm', 'crm', 'inventory') -Unsafe:$Unsafe -Broken $Broken
    $server = $case.Server; $saved = Save-Case $server
    $count = @{ dead = 0; Succeeded = 0; RolledBack = 0; Idle = 0; NeedsOperator = 0 }
    for ($at = 1; ; $at++) {
        $finished = $false
        foreach ($after in $false, $true) {
            Restore-Case $server $saved
            if (-not (Invoke-Killed $at $after { Invoke-ReleaseCore $case.Context $case.PlanId })) { $finished = $true; break }
            $count.dead++
            $where = "$Name, $at. satırın $(if ($after) { 'ardından' } else { 'öncesinde' })"
            # Olgu: yeni sürüm gerçekten çalıştı mı; günlük bunu söylemiyorsa toparlanma eski sürüme dönerdi.
            $ran = @($server.Sites.Values | Where-Object { $_.runs -like '*\surumler\*' }).Count -gt 0
            # Her ikinci noktada sunucu da yeniden açılır.
            if (($at + [int]$after) % 2 -eq 0) { Restart-FakeServer $server; $where += ' (elektrik kesintisi)' }
            $journal = Read-ReleaseJournal $case.Context
            $started = @($journal | Where-Object { $_.step -ceq 'baslat' -and $_.kind -ceq 'niyet' }).Count -gt 0
            Assert-True ($started -or -not $ran) "${where}: yeni sürüm başlamış, günlükte niyeti yok"
            $done = (Get-ReleaseState $journal) -cin @('Succeeded', 'RolledBack', 'NeedsOperator')
            $paths = "$($server.Sites['Ornek-mdm'].path)|$($server.Sites['Ornek-crm'].path)"
            $state = (Resume-ReleaseCore $case.Context).State
            $count[$state]++
            $where += " → $state"
            $versions = "$(Get-Runs $server 'mdm') $(Get-Runs $server 'crm')"
            if ($Unsafe -and $started -and $state -cne 'Succeeded') {
                Assert-Equal 'NeedsOperator' $state $where
                Assert-Equal $paths "$($server.Sites['Ornek-mdm'].path)|$($server.Sites['Ornek-crm'].path)" "$where, site çevrildi:"
                Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test') "$where, dış giriş:"
                Assert-True ($server.Mails.Count -gt 0 -and $server.Mails[-1].Contains('mdm: ') -and $server.Mails[-1].Contains('crm: ')) "$where, sürümler listelenmedi"
            }
            else {
                if ($state -ceq 'Succeeded') { Assert-Equal 'yeni yeni' $versions $where }
                else { Assert-True ($state -cin @('RolledBack', 'Idle')) $where; Assert-Equal 'eski eski' $versions $where }
                Assert-Equal $case.Before (Get-Bindings $server) "$where, bağlantılar:"
            }
            Assert-Equal 'eski' (Get-Runs $server 'inventory') "$where, kapsam dışı servis:"
            $before = (ConvertTo-Json $server.Sites -Depth 6 -Compress); $length = (Read-ReleaseJournal $case.Context).Count
            Assert-Equal $state (Resume-ReleaseCore $case.Context).State "$where, ikinci koşu:"
            Assert-Equal $before (ConvertTo-Json $server.Sites -Depth 6 -Compress) "$where, ikinci koşu:"
            Assert-Equal $length (Read-ReleaseJournal $case.Context).Count "$where, ikinci koşu günlüğe yazdı:"
        }
        if ($finished) { break }
    }
    Assert-True ($count.dead -ge 40) "yalnız $($count.dead) noktada öldürüldü"
    Write-Host ("    {0}: {1} noktada öldürüldü; {2}" -f $Name, $count.dead, ((@('Succeeded', 'RolledBack', 'Idle', 'NeedsOperator') | ForEach-Object { "$_ $($count[$_])" }) -join ', '))
    return $count
}

# ---------------------------------------------------------------- AC-26

Test 'AC-26 safe yayın her günlük satırının öncesinde ve sonrasında öldürülür: karışık sürüm kalmaz' {
    $count = Test-KillPoints -Name 'safe'
    Assert-True ($count.NeedsOperator -eq 0 -and $count.RolledBack -gt 0 -and $count.Idle -gt 0)
}
Test 'AC-26 geri dönüşün kendisi de her adımda öldürülür: kaldığı yerden sürer' { $count = Test-KillPoints -Broken @('crm') -Name 'geri dönen'; Assert-True ($count.NeedsOperator -eq 0) }
Test 'AC-26 unsafe yayın her adımda öldürülür: başlamamışsa eskiye döner, başlamışsa hiçbiri dönmez' {
    $count = Test-KillPoints -Unsafe -Name 'unsafe'
    Assert-True ($count.NeedsOperator -gt 0 -and $count.RolledBack -gt 0)
}

Test 'AC-26 site kapanmadan bozulan kapsam dışı servis, öldürülen yayının toparlanmasını da müdahaleye çevirmez' {
    $case = New-Case -Services @('mdm', 'crm', 'web') -Scope @('crm') -Writers @('mdm', 'crm') -NoPlan; $server = $case.Server; $server.Oplog = $true
    $planId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    $server.OnDump = { $server.Health[':5059'] = 500 }.GetNewClosure()
    $setPath = $case.Context.Sites.SetPath; $case.Context.Sites.SetPath = { break killed }
    :killed while ($true) { [void](Invoke-ReleaseCore $case.Context $planId); throw 'yayın ölmedi' }
    $case.Context.Sites.SetPath = $setPath
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    Assert-Equal 'RolledBack' (Resume-ReleaseCore $case.Context).State; Assert-Equal $case.Before (Get-Bindings $server)
}

Test 'AC-26 araç kapsam dışı servisin otomatik başlatmasını kapatıp havuzu durduramadan ölürse toparlanma onu geri açar; kişinin kapattığına dokunulmaz' {
    $case = New-Case -Services @('mdm', 'crm', 'inventory', 'web') -Scope @('crm') -Writers @('mdm', 'crm', 'inventory'); $server = $case.Server
    $stop = $case.Context.Sites.StopPool; $person = @{}
    # İlk durdurulan kapsam dışı servistir; ötekini kişi kapatmıştır ve araç ona hiç uğramamıştır.
    $case.Context.Sites.StopPool = { param($Name) $server.Sites[$Name].autoStart = $false; $person.killed = $Name; break killed }.GetNewClosure()
    foreach ($name in 'mdm', 'inventory') { $server.Sites["Ornek-$name"].autoStart = $false }
    :killed while ($true) { [void](Invoke-ReleaseCore $case.Context $case.PlanId); throw 'yayın ölmedi' }
    $case.Context.Sites.StopPool = $stop
    $other = @('Ornek-mdm', 'Ornek-inventory') -cne $person.killed; Assert-Equal 1 $other.Count "ölünen yer: $($person.killed)"
    Assert-Equal 'Idle' (Resume-ReleaseCore $case.Context).State
    Assert-True $server.Sites[$person.killed].autoStart 'aracın kapattığı otomatik başlatma kapalı kaldı'
    Assert-True (-not $server.Sites[$other[0]].autoStart) 'kişinin kapattığı açıldı'
    foreach ($name in 'mdm', 'crm', 'inventory') { Assert-Equal 'eski' (Get-Runs $server $name) }
    Assert-Equal $case.Before (Get-Bindings $server)
}

Test 'AC-26 araç veri tabanına yazan komut bilmez' {
    $code = Read-Text (Join-Path $script:ToolRoot 'lib\Mongo.cs')
    $list = [regex]::Match($code, 'Allowed = new HashSet<string>\(StringComparer\.Ordinal\) \{([^}]+)\}').Groups[1].Value
    Assert-Equal 'count,hello,listCollections,listDatabases,saslContinue,saslStart' (@([regex]::Matches($list, '"(\w+)"') | ForEach-Object { $_.Groups[1].Value } | Sort-Object) -join ',')
    foreach ($file in (Get-ChildItem -LiteralPath $script:ToolRoot -Recurse -File | Where-Object { $_.Extension -in '.ps1', '.psm1', '.cs' -and $_.FullName -notlike '*\tests\*' })) {
        $text = [regex]::Replace((Read-Text $file.FullName), '(?m)^\s*(//|#).*$', '')
        $found = [regex]::Match($text, '(?i)\b(mongosh|mongoimport|bsondump|insertMany|insertOne|updateMany|updateOne|deleteMany|deleteOne|findAndModify|dropDatabase)\b|"(insert|update|delete|drop|create|createIndexes)"'); Assert-True (-not $found.Success) "$($file.Name): $($found.Value)"
        # Mongo ile konuşan tek yer okuyucudur; başka dosya soket açmaz.
        if ($file.Name -ne 'Mongo.cs') { Assert-True ($text -notmatch 'TcpClient') $file.Name }
    }
}

# ---------------------------------------------------------------- AC-25 / AC-60

function New-HeldCase {
    # Geri dönüşü de başarısız yayın: crm eski sürümüyle de yanıt vermiyor.
    $case = New-Case -Services @('crm', 'web') -Scope @('crm') -Broken @('crm'); $server = $case.Server
    $start = $case.Context.Sites.StartPool
    $case.Context.Sites.StartPool = { param($Name) & $start $Name; if ($Name -ceq 'Ornek-crm' -and $server.Sites[$Name].path -like '*\canli\*' -and -not $server.Healed) { $server.Health[':5061'] = 500 } }.GetNewClosure()
    $server.Oplog = $true; $server.Clock = $server.Clock.AddSeconds(1)
    $case.PlanId = (New-ReleasePlanCore $case.Context $case.Package @('crm')).Plan.planId
    $case.Result = Invoke-ReleaseCore $case.Context $case.PlanId
    return $case
}

Test 'AC-25 geri dönüş de başarısızsa müdahale: bakım kalır, yeni yayın kilitli, yalnız onarım planı çıkar' {
    $case = New-HeldCase; $server = $case.Server
    Assert-Equal 'NeedsOperator' $case.Result.State "$($case.Result.Code) $($case.Result.Message)"
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    Assert-True $server.Mails[0].Contains('Geri dönüş de başarısız') $server.Mails[0]
    Assert-Stops 'NEEDS_OPERATOR' { New-ReleasePlanCore $case.Context $case.Package @('web') }
    $server.Healed = $true; $server.Health.Clear()
    Assert-Stops 'NEEDS_OPERATOR' { New-ReleasePlanCore $case.Context $case.Package @('crm') }
    $package = New-TestPackage $server -RunNumber 101 -History (New-SafeHistory $server)
    $case.Context.Settings = (New-TestContext $server).Settings; $case.Context.Operator = 'ORNEK\sahip'
    $plan = (New-ReleasePlanCore $case.Context $package @('crm') -Repair).Plan
    $result = Invoke-ReleaseCore $case.Context $plan.planId
    # Müdahalede başlayan onarım, başarılı da olsa dış girişi açmaz.
    Assert-Equal 'NeedsOperator' $result.State $result.Message; Assert-Equal 'yeni' (Get-Runs $server 'crm')
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    Assert-Equal 'APPROVAL_REQUIRED' (Clear-ReleaseHoldCore $case.Context $false).Code
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    $result = Clear-ReleaseHoldCore $case.Context $true
    Assert-Equal 'Idle' $result.State; Assert-Equal $case.Before (Get-Bindings $server)
    Assert-Equal ('a' * 40) (Get-LiveVersion $case.Context (Read-ReleaseJournal $case.Context) 'crm' $server.Sites['Ornek-crm'].path).Commit
}

Test 'AC-60 kilit yalnız yoklama geçince ve kişi onaylayınca açılır; knownDown ve ölçülemeyen servis engel olmaz' {
    $case = New-Case; Assert-Stops 'NOT_ON_HOLD' { Clear-ReleaseHoldCore $case.Context $true }
    $case = New-HeldCase; $server = $case.Server
    $result = Clear-ReleaseHoldCore $case.Context $true
    Assert-Equal 'SERVICE_UNHEALTHY' $result.Code; Assert-Equal 'NeedsOperator' (Get-State $case.Context); Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
    # Aynı servis "bozuk" işaretlenirse ve web'in yoklama yolu yoksa engel kalmaz; ikisi de adıyla listelenir.
    $server.SettingsObject.services['crm'].knownDown = $true; Save-TestSettings $server
    $context = New-TestContext $server; $web = Get-CatalogService $context.Catalog 'web'; $web.probePath = $null
    $result = Clear-ReleaseHoldCore $context $false
    Assert-Equal 'APPROVAL_REQUIRED' $result.Code
    Assert-True (($result.Lines -join "`n") -match 'crm: bozuk işaretli' -and ($result.Lines -join "`n") -match 'web: ölçülemiyor') ($result.Lines -join '|')
    Assert-Equal 'Idle' (Clear-ReleaseHoldCore $context $true).State; Assert-Equal $case.Before (Get-Bindings $server)
}

# ---------------------------------------------------------------- AC-59

Test 'AC-59 onarım: seçilen bozuk servis düzelir; seçilmeyen bozuk servis planı durdurur; knownDown yalnız onarımla ele alınır' {
    $case = New-Case -Services @('crm', 'mdm') -Scope @('crm') -Writers @('crm') -NoPlan; $server = $case.Server; $context = $case.Context
    Write-TestFile "$($server.Root)\canli\crm\saglik.txt" '500'
    Assert-Stops 'SERVICE_UNHEALTHY' { New-ReleasePlanCore $context $case.Package @('crm') }
    Assert-Stops 'NOT_OPERATOR' { New-ReleasePlanCore $context $case.Package @('crm') -Repair }
    $context.Operator = 'ORNEK\sahip'
    $server.SettingsObject.services['crm'].knownDown = $true; Save-TestSettings $server; $context.Settings = (New-TestContext $server).Settings
    Assert-Stops 'NOTHING_TO_RELEASE' { New-ReleasePlanCore $context $case.Package @('crm') }
    $plan = (New-ReleasePlanCore $context $case.Package @('crm') -Repair).Plan
    Assert-Equal 'crm' ($plan.repair -join ','); Assert-Equal 'ORNEK\sahip' $plan.repairBy
    $result = Invoke-ReleaseCore $context $plan.planId
    Assert-Equal 'Succeeded' $result.State $result.Message; Assert-Equal 'yeni' (Get-Runs $server 'crm')
}

Test 'AC-59 onarılan servis bitişte sağlıksızsa safe onarım önceki klasöre döner, onun sağlığı aranmaz, "onarılamadı" der; unsafe müdahaledir' {
    foreach ($unsafe in $false, $true) {
        $case = New-Case -Services @('crm', 'web') -Scope @('crm') -Broken @('crm') -NoPlan -Unsafe:$unsafe; $server = $case.Server; $context = $case.Context; $context.Operator = 'ORNEK\sahip'
        Write-TestFile "$($server.Root)\canli\crm\saglik.txt" '500'
        $plan = (New-ReleasePlanCore $context $case.Package @('crm') -Repair).Plan
        $result = Invoke-ReleaseCore $context $plan.planId
        if ($unsafe) { Assert-Equal 'NeedsOperator' $result.State; Assert-Equal 'yeni' (Get-Runs $server 'crm'); continue }
        Assert-Equal 'RolledBack' $result.State $result.Message; Assert-Equal 'eski' (Get-Runs $server 'crm')
        Assert-Equal $case.Before (Get-Bindings $server); Assert-True $server.Mails[-1].Contains('onarılamadı') $server.Mails[-1]
    }
}

Test 'AC-59 müdahalede yalnız onarım planının elle adımı kaydedilir' {
    $stages = @(@{ services = @('crm'); before = @('Yetkiyi ekleyin'); after = @(); rollback = 'safe' })
    $case = New-NoteCase $stages; $server = $case.Server; $context = $case.Context; $key = @($case.Plan.stages)[0].before[0].key
    Write-ReleaseJournal $context 'x' 'NeedsOperator' 'mudahale' -Kind 'sonuc'
    Assert-Stops 'STEP_NOT_EXPECTED' { Confirm-ReleaseStepCore $context $key }
    $context.Operator = 'ORNEK\sahip'; $server.Clock = $server.Clock.AddMinutes(1)
    $planId = (New-ReleasePlanCore $context $case.Package @('crm') -Repair).Plan.planId
    Assert-Stops 'MANUAL_STEP_PENDING' { Invoke-ReleaseCore $context $planId }
    Assert-Equal 'NeedsOperator' (Confirm-ReleaseStepCore $context $key).State
    Assert-Equal 'NeedsOperator' (Invoke-ReleaseCore $context $planId).State; Assert-Equal 'yeni' (Get-Runs $server 'crm')
}

# ---------------------------------------------------------------- AC-57

Test 'AC-57 iki aşama arasındaki elle adımda bakımda beklenir; bildirilince sürer; bildirilmezse 10 dakikada safe döner, unsafe müdahale' {
    foreach ($row in @(@{ confirm = $true; second = 'safe'; state = 'Succeeded' }, @{ confirm = $false; second = 'safe'; state = 'RolledBack' }, @{ confirm = $false; second = 'unsafe'; state = 'NeedsOperator' })) {
        $stages = @(@{ services = @('mdm'); before = @(); after = @(); rollback = $row.second }, @{ services = @('crm'); before = @('Yetkiyi ekleyin'); after = @(); rollback = 'safe' })
        $case = New-NoteCase $stages @('mdm', 'crm', 'web') -Scope @('mdm', 'crm'); $server = $case.Server
        $key = @($case.Plan.stages | Where-Object { $_.services -ccontains 'crm' })[0].before[0].key
        $seen = @{ waits = 0; outside = ''; ids = @() }
        $server.OnWait = {
            if ((Get-State $case.Context) -cne 'WaitingForStep') { return }
            $seen.waits++; $seen.outside = Get-OutsideAnswer $server 'web.ornek.test'; if (-not $seen.start) { $seen.start = $server.Clock }; $seen.end = $server.Clock
            if ($seen.waits -eq 3) { $seen.ids += Add-Request $server @{ command = 'undo' } }
            if ($row.confirm -and $seen.waits -eq 5) { $seen.ids += Add-Request $server @{ command = 'confirm'; key = $key } }
        }.GetNewClosure()
        $result = Invoke-ReleaseCore $case.Context $case.PlanId
        Assert-Equal $row.state $result.State "$($row.confirm) $($row.second) $($result.Code) $($result.Message):"
        Assert-Equal 503 $seen.outside
        Assert-Equal 'RELEASE_ALREADY_RUNNING' (Get-Answer $server $seen.ids[0]).code
        if ($row.confirm) { Assert-Equal '' (Get-Answer $server $seen.ids[1]).code; Assert-Equal 5 $seen.waits; continue }
        Assert-Equal 'MANUAL_STEP_TIMEOUT' $result.Code; Assert-True ([Math]::Abs(($seen.end - $seen.start).TotalMinutes - 10) -lt 0.2) "bekleme: $(($seen.end - $seen.start).TotalMinutes)"
        Assert-Equal 'eski' (Get-SiteVersion $server 'crm')
    }
}

# ---------------------------------------------------------------- AC-52

Test 'AC-52 araç özetle tutmuyorsa ya da hesap araca yazabiliyorsa plan ve yayın durur; toparlanma ve geri alma sürer, bildirir' {
    $case = New-Case; $server = $case.Server; $context = $case.Context
    $copy = Join-Path (New-TestFolder) 'arac'; [void][IO.Directory]::CreateDirectory("$copy\lib")
    foreach ($name in (Get-RelativeFiles $script:ToolRoot | Where-Object { $_ -notlike 'tests/*' })) { [void][IO.Directory]::CreateDirectory((Split-Path "$copy\$name" -Parent)); [IO.File]::Copy("$($script:ToolRoot)\$name", "$copy\$name") }
    $settings = $context.Settings; $settings.toolSha256 = Get-ToolSha256
    $me = [Security.Principal.WindowsIdentity]::GetCurrent().Name
    Assert-Equal 'Yayın hesabı araç klasörüne yazabiliyor.' (Get-ToolProblem $settings $copy -CheckWrite)
    & icacls.exe $copy /inheritance:r /grant "${me}:(OI)(CI)RX" | Out-Null; Assert-Equal 0 $LASTEXITCODE 'izin verilemedi:'
    try {
        Assert-Equal '' "$(Get-ToolProblem $settings $copy -CheckWrite)"
        & icacls.exe "$copy\lib\Plan.ps1" /grant "${me}:W" | Out-Null
        Assert-Equal 'Yayın hesabı araç dosyasını değiştirebiliyor: lib/Plan.ps1' (Get-ToolProblem $settings $copy -CheckWrite)
    }
    finally { & icacls.exe $copy /reset /T | Out-Null; & icacls.exe $copy /grant "${me}:(OI)(CI)F" /T | Out-Null }
    Assert-Equal '' "$(Get-ToolProblem $settings $copy)"
    $bytes = [IO.File]::ReadAllBytes("$copy\lib\Plan.ps1"); $bytes[$bytes.Length - 2] = $bytes[$bytes.Length - 2] -bxor 1; [IO.File]::WriteAllBytes("$copy\lib\Plan.ps1", $bytes)
    $context.ToolProblem = { Get-ToolProblem $settings $copy }.GetNewClosure()
    Assert-Stops 'TOOL_NOT_VERIFIED' { New-ReleasePlanCore $context $case.Package @('crm') }
    Assert-Stops 'TOOL_NOT_VERIFIED' { Invoke-ReleaseCore $context $case.PlanId }
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -notlike 'GET *' }).Count
    $context.ToolProblem = { $null }; Assert-Equal 'Succeeded' (Invoke-ReleaseCore $context $case.PlanId).State
    $context.ToolProblem = { Get-ToolProblem $settings $copy }.GetNewClosure()
    Assert-Equal 'RolledBack' (Undo-ReleaseCore $context).State; Assert-True $server.Mails[-1].Contains('DİKKAT: Aracın dosyaları') $server.Mails[-1]
    # Yarım kalan yayın, araç uyuşmasa da toparlanır.
    $case = New-Case; $case.Context.ToolProblem = { $null }
    [void](Invoke-Killed 14 $true { Invoke-ReleaseCore $case.Context $case.PlanId })
    $case.Context.ToolProblem = { 'uyuşmuyor.' }
    Assert-True ((Resume-ReleaseCore $case.Context).State -cin @('Idle', 'RolledBack')); Assert-True $case.Server.Mails[-1].Contains('DİKKAT: uyuşmuyor.') $case.Server.Mails[-1]
    $settings.toolSha256 = ''; Assert-True ("$(Get-ToolProblem $settings)" -match 'toolSha256')
}

# ---------------------------------------------------------------- AC-67

Test 'AC-67 aralık dışında onarım ve geri alma beklenen kesintiyi yazar, ikinci onay ister; onay yoksa hiçbir şey değişmez' {
    $case = New-Case -Services @('crm', 'web') -Scope @('crm'); $server = $case.Server; $context = $case.Context; $context.Operator = 'ORNEK\sahip'
    $server.Clock = $server.Clock.Date.AddHours(9)
    $plan = (New-ReleasePlanCore $context $case.Package @('crm') -Repair).Plan; $server.Calls.Clear()
    Assert-Stops 'SECOND_CONFIRMATION_REQUIRED' { Invoke-ReleaseCore $context $plan.planId } 'ölçülmedi'
    Assert-Equal 0 @($server.Calls | Where-Object { $_ -notlike 'GET *' }).Count
    $server.OnDump = { $server.Clock = $server.Clock.AddMinutes(7) }.GetNewClosure()
    Assert-Equal 'Succeeded' (Invoke-ReleaseCore $context $plan.planId $true).State
    $server.Calls.Clear()
    Assert-Stops 'SECOND_CONFIRMATION_REQUIRED' { Undo-ReleaseCore $context } '7'
    Assert-Equal 0 $server.Calls.Count
    Assert-Equal 'RolledBack' (Undo-ReleaseCore $context $true).State
    # Olağan plan aralık dışında ikinci onayla da başlamaz.
    $server.Clock = $server.Clock.AddMinutes(1); $plan = (New-ReleasePlanCore $context $case.Package @('crm')).Plan
    Assert-Stops 'OUTSIDE_WINDOW' { Invoke-ReleaseCore $context $plan.planId $true }
}

# ---------------------------------------------------------------- yayın görevi

Test 'GÖREV ayar bozuksa olay günlüğüne nedenini yazar ve 1 ile biter; betik hata kutusu bırakmaz' {
    $server = New-TestServer; $server.SettingsObject.Remove('window'); Save-TestSettings $server; $events = New-Object System.Collections.ArrayList
    Assert-Equal 1 (Start-ReleaseTask $server.SettingsPath -ServerEvent { param($Text) [void]$events.Add($Text) })
    Assert-Equal 1 $events.Count; Assert-True ($events[0].Contains('SETTINGS_INVALID') -and $events[0].Contains('window')) $events[0]
    $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $script:ToolRoot 'Invoke-ReleaseTask.ps1') -SettingsPath $server.SettingsPath 2>&1 | Out-String
    Assert-Equal 1 $LASTEXITCODE $output; Assert-Equal '' $output.Trim()
}

Test 'GÖREV sunucu açılışını beklemeden öldürülen yayını toparlar; süren komuta karışmaz; müdahale hatırlatması açılışta bir kez gider' {
    $case = New-Case -Services @('crm', 'web') -Scope @('crm'); $server = $case.Server; $context = $case.Context
    [void](Invoke-Killed 14 $true { Invoke-ReleaseCore $context $case.PlanId })
    $run = { Assert-Equal 0 (Start-ReleaseTask $server.SettingsPath -NewContext { $context } -ServerEvent { param($Text) [void]$server.Events.Add($Text) }) }
    # Başka komut kilidi tutuyor: görev sessizce geçer.
    $lock = Enter-ReleaseLock $context; try { & $run } finally { $lock.Dispose() }
    Assert-Equal 0 $server.Events.Count "$($server.Events)"; Assert-True ((Get-State $context) -cnotin @('Idle', 'RolledBack'))
    & $run
    Assert-True ((Get-State $context) -cin @('Idle', 'RolledBack')) (Get-State $context); Assert-Equal $case.Before (Get-Bindings $server); Assert-Equal 'eski' (Get-Runs $server 'crm')

    $case = New-HeldCase; $server = $case.Server; $context = $case.Context; $server.Mails.Clear()
    foreach ($i in 1..3) { $server.Clock = $server.Clock.AddMinutes(5); & $run }
    Assert-Equal 0 $server.Mails.Count 'sunucu açılmadan hatırlatma gitti:'
    $server.Clock = $server.Clock.AddMinutes(5); $server.StartedAt = $server.Clock.AddMinutes(-2)
    foreach ($i in 1..3) { & $run; $server.Clock = $server.Clock.AddMinutes(5) }
    Assert-Equal 1 $server.Mails.Count 'açılıştan sonraki hatırlatma:'; Assert-True $server.Mails[0].Contains('müdahale gerekiyor') $server.Mails[0]
    Assert-Equal 503 (Get-OutsideAnswer $server 'web.ornek.test')
}

# ---------------------------------------------------------------- kılavuz

Test 'KILAVUZ araçla aynı şeyi söyler: imza denetimi, görevin süresi, plan ve yayın kodları' {
    $guide = Read-Text (Join-Path $script:ToolRoot '..\..\docs\guides\operations\live-release-guide.md')
    $verify = [regex]::Match((Read-Text (Join-Path $script:ToolRoot 'lib\Fetch.ps1')), 'attestation verify [^\r\n]+').Value
    foreach ($option in @([regex]::Matches($verify, '--[a-z-]+') | ForEach-Object { $_.Value } | Where-Object { @('--bundle', '--format') -cnotcontains $_ })) { Assert-True $guide.Contains($option) "imza denetiminde eksik: $option" }
    Assert-True $guide.Contains('--source-ref refs/heads/main')
    Assert-True ($guide -match 'RepetitionInterval \(New-TimeSpan -Minutes 5\)' -and $guide.Contains('-MultipleInstances IgnoreNew')) 'görev beş dakikada bir başlamıyor'
    $hours = [int][regex]::Match($guide, 'ExecutionTimeLimit \(New-TimeSpan -Hours (\d+)\)').Groups[1].Value
    $minutes = [int][regex]::Match((Read-Text (Join-Path $script:ToolRoot 'lib\Backup.ps1')), 'MongoToolMinutes = (\d+)').Groups[1].Value
    Assert-True ($hours * 60 -gt $minutes) "görev $hours saat, yedek aracı $minutes dakika"
    # Kişinin sunucuda görebileceği her kod tabloda olmalı.
    $missing = @(foreach ($file in 'Plan', 'Release', 'Recovery', 'Requests', 'Backup', 'Journal', 'Settings', 'Secrets', 'Fetch', 'Services', 'Notes', 'Sites') {
            foreach ($match in [regex]::Matches((Read-Text (Join-Path $script:ToolRoot "lib\$file.ps1")), "(?:Stop-Release|Add-Problem \`$[A-Za-z]+|ReleaseException\() ?'([A-Z_]+)'")) { if (-not $guide.Contains("``$($match.Groups[1].Value)``")) { $match.Groups[1].Value } }
        }) | Sort-Object -Unique
    Assert-Equal '' ($missing -join ' ') 'kılavuzda olmayan kod:'
}

Test 'BAKIM sayfası şablonu 503 veren modüle bağlıdır ve iki dildedir' {
    $folder = Join-Path $script:ToolRoot 'maintenance-site'
    $config = [xml](Read-Text "$folder\web.config")
    Assert-Equal 'AspNetCoreModuleV2' $config.configuration.'system.webServer'.handlers.add.modules
    $page = Read-Text "$folder\app_offline.htm"
    Assert-True ($page.Contains('Kısa bir bakım yapıyoruz') -and $page.Contains('We are doing a short maintenance'))
}
