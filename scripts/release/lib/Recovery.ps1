# Kesintiden toparlanma, müdahale kilidi, onarım, aşama arası elle adım ve aracın kendi bütünlüğü (DL-5).

$script:StepWaitMinutes = 10

function Resume-ReleaseCore {
    <# Açılışta koşar. Yarım kalan yayını günlükten okur: hazırlık geri alınır; safe ya da başlamamış unsafe eski sürüme döner;
       başlamış unsafe müdahaleye geçer. Yarım kalan bir şey yoksa hiçbir şeyi değiştirmez; ikinci kez koşması zararsızdır. #>
    param($Context)
    $lock = Enter-ReleaseLock $Context
    try {
        $journal = Read-ReleaseJournal $Context
        $state = Get-ReleaseState $journal
        $extra = @(Get-ToolWarning $Context)
        if ($state -ceq 'NeedsOperator') {
            $last = @($journal | Where-Object { $_.step -ceq 'mudahale' } | Select-Object -Last 1)
            $lines = @(if ($last.Count -gt 0) { Get-List $last[0].data 'lines' }) + $extra
            Send-ReleaseNotice $Context $journal[$journal.Count - 1].releaseId 'müdahale gerekiyor' $lines 'Dış giriş kapalı. Kılavuzun "Müdahale" bölümünü açın.'
            return @{ State = $state; Code = ''; Message = 'Müdahale bekleniyor; hiçbir şey değişmedi.'; Lines = $lines }
        }
        if ($script:RunningStates -cnotcontains $state) { return @{ State = $state; Code = ''; Message = 'Yarım kalan yayın yok.'; Lines = $extra } }
        $run = New-RunObject $Context (Get-RunRecord $journal)
        $run.State = $state
        $run.Extra = $extra
        $start = 0; for ($i = $journal.Count - 1; $i -ge 0; $i--) { if ($journal[$i].step -ceq 'baslangic') { $start = $i; break } }
        $mine = @($journal[$start..($journal.Count - 1)])
        # "Başladı" ölçüsü: yeni sürümü başlatma niyeti yazıldıysa.
        $run.Started = @($mine | Where-Object { $_.step -ceq 'baslat' -and $_.kind -ceq 'niyet' }).Count -gt 0
        $closed = @($mine | Where-Object { $_.step -ceq 'dis-giris-kapat' } | Select-Object -First 1)
        if ($closed.Count -gt 0) { $run.OutageStart = [DateTime]::Parse($closed[0].at, [Globalization.CultureInfo]::InvariantCulture, [Globalization.DateTimeStyles]'AdjustToUniversal, AssumeUniversal') }
        $message = "Yayın yarıda kalmış: $state, son adım $($journal[$journal.Count - 1].step) $($journal[$journal.Count - 1].site)."
        if ($state -ceq 'RollingBack') { return (Undo-Switch $run 'INTERRUPTED' $message) }
        return (Resolve-RunFailure $run 'INTERRUPTED' $message)
    }
    finally { $lock.Dispose() }
}

function Get-StoppedServices {
    # Site en son açıkken bu yana aracın durdurduğu servisler.
    param($Journal)
    $names = @()
    for ($i = $Journal.Count - 1; $i -ge 0 -and @('Idle', 'Succeeded', 'RolledBack') -cnotcontains $Journal[$i].state; $i--) { if (@('yazan-durdur', 'durdur', 'eskiye-durdur') -ccontains $Journal[$i].step) { $names += $Journal[$i].site } }
    return @($names | Select-Object -Unique)
}

function Clear-ReleaseHoldCore {
    <# Müdahale kilidi: bütün siteler iç adresten yoklanır, sürümler listelenir. Yoklama geçer VE kişi onaylarsa dış giriş açılır. #>
    param($Context, [bool]$Approved)
    $lock = Enter-ReleaseLock $Context
    try {
        $journal = Read-ReleaseJournal $Context
        if ((Get-ReleaseState $journal) -cne 'NeedsOperator') { Stop-Release 'NOT_ON_HOLD' 'Müdahale bekleyen bir durum yok.' }
        $releaseId = $journal[$journal.Count - 1].releaseId
        $run = New-RunObject $Context ([ordered]@{ releaseId = $releaseId; services = @(); external = @(Get-ExternalEntries $Context $journal) })
        $run.State = 'NeedsOperator'
        $stopped = @(Get-StoppedServices $journal)
        $lines = @(); $sick = @(); $versions = [ordered]@{}
        foreach ($item in @(Get-ServiceInventory $Context $journal | Where-Object { $null -ne $_.Site })) {
            $versions[$item.Name] = New-VersionEntry $item.Live.Path @{ commit = $item.Live.Commit; releaseId = $item.Live.ReleaseId; runNumber = $item.Live.RunNumber }
            # Aracın durdurup açamadığı havuz burada açılır. Kişinin kendi kapattığına dokunulmaz, adı yazılır.
            $failed = $false
            if (@('Started', 'Starting') -notcontains $item.Site.state -or -not $item.Site.autoStart) {
                if ($stopped -cnotcontains $item.Name) { $lines += "$($item.Name): havuz $($item.Site.state), otomatik başlatması $(if ($item.Site.autoStart) { 'açık' } else { 'kapalı' }); araç kapatmadı, dokunulmadı" }
                else {
                    try { Invoke-Step $run 'kapali-ac' $item.Name { Start-ReleaseService $Context $item.Name }; $lines += "$($item.Name): havuzu kapalı kalmıştı, açıldı" }
                    catch { $failed = $true; $lines += "$($item.Name): havuzu açılamadı: $($_.Exception.Message)" }
                }
            }
            $healthy = if ($item.KnownDown) { $null } elseif ($failed) { $false } else { Wait-ServiceHealthy $Context $item.Name }
            $text = if ($item.KnownDown) { 'bozuk işaretli (knownDown), engel değil' } elseif ($null -eq $healthy) { 'ölçülemiyor (yoklama yolu yok), engel değil' } elseif ($healthy) { 'sağlıklı' } else { 'SAĞLIKSIZ' }
            $lines += "$($item.Name): $text · sürüm $($item.Live.Commit)"
            if ($healthy -eq $false) { $sick += $item.Name }
        }
        if ($sick.Count -gt 0) { return @{ State = 'NeedsOperator'; Code = 'SERVICE_UNHEALTHY'; Message = "Dış giriş açılmadı; sağlıksız: $($sick -join ', '). Yol: onarım planı."; Lines = $lines } }
        if (-not $Approved) { return @{ State = 'NeedsOperator'; Code = 'APPROVAL_REQUIRED'; Message = 'Yoklama geçti; dış giriş onayınızı bekliyor.'; Lines = $lines } }
        try { Open-ExternalEntry $run } catch { $failure = $_; Close-ExternalEntry $run; throw $failure }
        Write-ReleaseJournal $Context $releaseId 'Idle' 'kilit-acildi' -Kind 'sonuc' -Result 'kişi onayladı' -Data @{ versions = $versions }
        Send-ReleaseNotice $Context $releaseId 'müdahale bitti' (@('Dış giriş açıldı.') + $lines)
        return @{ State = 'Idle'; Code = ''; Message = 'Dış giriş açıldı.'; Lines = $lines }
    }
    finally { $lock.Dispose() }
}

function Wait-ManualSteps {
    <# İki aşama arasındaki elle adım: yayın bakımda bekler. Onay Confirm-ReleaseStep isteğiyle gelir; 10 dakikada gelmezse durur. #>
    param($Run, $Steps)
    $context = $Run.Context
    $pending = @(Get-PendingSteps (Read-ReleaseJournal $context) $Steps)
    if ($pending.Count -eq 0) { return }
    $Run.State = 'WaitingForStep'
    Write-ReleaseJournal $context $Run.ReleaseId 'WaitingForStep' 'elle-adim-bekle' -Kind 'niyet' -Data @{ keys = @($pending | ForEach-Object { $_.key }) }
    Send-ReleaseNotice $context $Run.ReleaseId 'elle adım bekleniyor' @($pending | ForEach-Object { "$($_.key)  $($_.text)" }) "$($script:StepWaitMinutes) dakika içinde yapıp Confirm-ReleaseStep ile bildirin."
    $until = (& $context.Now).AddMinutes($script:StepWaitMinutes)
    while ($true) {
        foreach ($file in @(Get-RequestFiles $context)) {
            $request = Read-ReleaseRequest $context $file
            if ($null -ne $request.Failure) { Write-ReleaseAnswer $context $request.Id (Get-ErrorCode $request.Failure) @($request.Failure.Exception.Message); continue }
            $key = if ((Get-Field $request.Body 'command') -ceq 'confirm') { [string](Get-Field $request.Body 'key') } else { '' }
            $step = @($pending | Where-Object { $_.key -ceq $key })
            if ($step.Count -eq 0) { Write-ReleaseAnswer $context $request.Id 'RELEASE_ALREADY_RUNNING' @('Yayın elle adım bekliyor; yalnız o adım bildirilebilir.'); continue }
            $service = $context.User; $context.User = $request.User
            try { Write-ReleaseJournal $context $Run.ReleaseId 'WaitingForStep' 'elle-adim' -Result 'yapıldı' -Data @{ key = $key; note = $step[0].note; text = $step[0].text } } finally { $context.User = $service }
            Write-ReleaseAnswer $context $request.Id '' @("Kaydedildi: $($step[0].text)")
        }
        $pending = @(Get-PendingSteps (Read-ReleaseJournal $context) $pending)
        if ($pending.Count -eq 0) { $Run.State = 'Switching'; return }
        if ((& $context.Now) -ge $until) { Stop-Release 'MANUAL_STEP_TIMEOUT' "Elle adım $($script:StepWaitMinutes) dakikada bildirilmedi: $($pending[0].text)" }
        Assert-TimeLeft $Run
        & $context.Wait 2
    }
}

function Assert-SecondConfirmation {
    <# Onarım ve Undo-Release saat aralığını beklemez; ama site açıkken aralık dışında istenirse beklenen kesinti söylenir ve
       ikinci onay istenir (AC-67). #>
    param($Context, $Journal, [bool]$Confirmed)
    if ((Get-ReleaseState $Journal) -ceq 'NeedsOperator') { return }
    $window = $Context.Settings.window; $time = (Get-LocalTime $Context).TimeOfDay
    if ($time -ge [TimeSpan]$window.start -and $time -le [TimeSpan]$window.end) { return }
    if ($Confirmed) { return }
    $minutes = Get-LastMeasure $Journal 'outageMinutes'
    Stop-Release 'SECOND_CONFIRMATION_REQUIRED' "Saat aralığının dışındasınız ve site açık. Beklenen kesinti: $(if ($null -eq $minutes) { 'ölçülmedi' } else { "$minutes dakika" }). Yine de yapılsın mı?"
}

# ---------------------------------------------------------------- aracın bütünlüğü (AC-52)

function Get-ToolProblem {
    <# Araç, kişinin kurulumda kaydettiği özetle aynı mı; görevi koşturan hesap araç dosyalarını değiştirebiliyor mu? #>
    param($Settings, [string]$Root = $script:ToolRoot, [switch]$CheckWrite)
    if (-not $Settings.toolSha256) { return 'Aracın özeti ayara yazılmamış (toolSha256).' }
    if ((Get-ToolSha256 $Root) -cne $Settings.toolSha256) { return 'Aracın dosyaları kurulumda kaydedilen özetle tutmuyor.' }
    if (-not $CheckWrite) { return $null }
    $probe = Join-Path $Root 'yazma-denemesi.tmp'
    $folders = @($Root) + @([IO.Directory]::GetDirectories($Root, '*', [IO.SearchOption]::AllDirectories))
    foreach ($folder in $folders) {
        $probe = Join-Path $folder 'yazma-denemesi.tmp'
        try { [IO.File]::WriteAllText($probe, ''); [IO.File]::Delete($probe); return 'Yayın hesabı araç klasörüne yazabiliyor.' } catch [UnauthorizedAccessException] { }
    }
    foreach ($name in (Get-RelativeFiles $Root)) {
        try { [IO.File]::Open((Join-Path $Root $name), [IO.FileMode]::Open, [IO.FileAccess]::Write, [IO.FileShare]::ReadWrite).Dispose(); return "Yayın hesabı araç dosyasını değiştirebiliyor: $name" } catch [UnauthorizedAccessException] { }
    }
    return $null
}

function Assert-ToolVerified { param($Context) $problem = & $Context.ToolProblem; if ($problem) { Stop-Release 'TOOL_NOT_VERIFIED' $problem } }

# Toparlanma ve geri alma uyuşmazlıkta da sürer; uyuşmazlığı bildirir.
function Get-ToolWarning { param($Context) $problem = & $Context.ToolProblem; if ($problem) { "DİKKAT: $problem Yeni plan ve yayın durur." } }
