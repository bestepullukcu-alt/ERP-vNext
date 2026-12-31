# Bildirim (AC-29). Gitmeyen bildirim sonucu değiştirmez: olay günlüğüne ve bir sonraki bildirime yazılır.

function Send-SmtpMessage {
    param($Context, [string]$Subject, [string]$Body)
    $notify = $Context.Settings.notify
    $message = New-Object Net.Mail.MailMessage
    $client = New-Object Net.Mail.SmtpClient($notify.smtpHost, [int]$notify.port)
    try {
        $message.From = $notify.from
        foreach ($address in $notify.to) { $message.To.Add($address) }
        $message.Subject = $Subject; $message.Body = $Body
        $message.SubjectEncoding = [Text.Encoding]::UTF8; $message.BodyEncoding = [Text.Encoding]::UTF8
        $client.EnableSsl = [bool]$notify.useTls; $client.Timeout = 30000
        if ($notify.passwordName) {
            $password = Get-ReleaseSecret $Context $notify.passwordName
            if (-not $password) { throw 'posta parolası okunamadı' }
            $client.Credentials = New-Object Net.NetworkCredential($notify.from, $password)
        }
        $client.Send($message)
    }
    finally { $client.Dispose(); $message.Dispose() }
}

function Write-ServerEvent {
    # Sunucunun olay günlüğü (Uygulama). Kaynak adı kurulumda bir kez açılır; açılmamışsa yazılamaz, yayın etkilenmez.
    param([string]$Text)
    [Diagnostics.EventLog]::WriteEntry('DitenYayin', $Text, [Diagnostics.EventLogEntryType]::Warning, 1)
}

function Send-ReleaseNotice {
    <# -Result: başarılı · durdu · geri döndü · müdahale gerekiyor · yedek alınamadı. -Todo: yapılacak tek iş. #>
    param($Context, [string]$ReleaseId, [string]$Result, [string[]]$Lines = @(), [string]$Todo = '')
    $waiting = Join-Path $Context.Settings.paths.state 'bekleyen-bildirim.txt'
    $local = [TimeZoneInfo]::ConvertTimeFromUtc((& $Context.Now), (Get-ReleaseTimeZone $Context.Settings)).ToString('yyyy-MM-dd HH:mm')
    $body = @("Sürüm: $ReleaseId", "Sonuç: $Result", "Saat: $local") + @($Lines | Where-Object { $_ })
    if ($Todo) { $body += "Yapılacak: $Todo" }
    $text = Protect-Text ($body -join "`r`n")
    $old = ''
    try { if (Test-Path -LiteralPath $waiting) { $old = Read-Text $waiting } } catch { $old = '' }
    try {
        $full = if ($old) { "$text`r`n`r`n--- Daha önce gönderilemeyen bildirimler ---`r`n$old" } else { $text }
        & $Context.Send (Protect-Text "Yayın: $Result · $ReleaseId") $full
        if ($old) { [IO.File]::Delete($waiting) }
    }
    catch {
        $reason = Protect-Text $_.Exception.Message
        try { Write-ToolFile $Context $waiting "$old$text`r`nGönderilemedi: $reason`r`n`r`n" } catch { }
        try { & $Context.ServerEvent "Bildirim gönderilemedi ($reason).`r`n$text" } catch { }
        Write-Line "Bildirim gönderilemedi: $reason"
    }
}
