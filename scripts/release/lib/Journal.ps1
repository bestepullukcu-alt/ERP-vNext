# Yayın kilidi ve yayın günlüğü. Günlük yalnız eklenir; her satır diske zorlanarak yazılır.
# Satır: niyet adımdan önce, sonuç adımdan sonra. Yayının durumu günlüğün son satırındadır.

$script:RunningStates = @('Preparing', 'Switching', 'WaitingForStep', 'Verifying', 'RollingBack')

function Enter-ReleaseLock {
    param($Context)
    $path = Join-Path $Context.Settings.paths.state 'yayin.kilit'
    Assert-WriteAllowed $Context $path
    # Kilit açık dosya tutamacıdır: araç ölürse Windows bırakır, elle silinecek dosya kalmaz.
    try { $lock = [IO.File]::Open($path, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::None) }
    catch [IO.IOException] { Stop-Release 'RELEASE_ALREADY_RUNNING' 'Başka bir yayın ya da araç komutu sürüyor.' }
    # Yarıda ölen yedekten kalan silinemezse komut (özellikle toparlanma) yine koşar; kişiye olay günlüğünden haber gider.
    try { Remove-PartialBackups $Context } catch { try { & $Context.ServerEvent "Yarım yedek silinemedi: $($_.Exception.Message)" } catch { } }
    return $lock
}

function Get-JournalPath { param($Context) return (Join-Path $Context.Settings.paths.state 'yayin-gunlugu.jsonl') }

function Write-ReleaseJournal {
    param($Context, [string]$ReleaseId, [string]$State, [string]$Step, [string]$Site = '', [ValidateSet('niyet', 'sonuc', 'bilgi')][string]$Kind = 'bilgi', [string]$Result = '', $Data = $null)
    $path = Get-JournalPath $Context
    Assert-WriteAllowed $Context $path
    $line = [ordered]@{
        at = (& $Context.Now).ToString('yyyy-MM-ddTHH:mm:ss.fffZ'); releaseId = $ReleaseId; state = $State; step = $Step; site = $Site
        kind = $Kind; result = $Result; by = $Context.User; data = $Data
    }
    $bytes = $script:Utf8.GetBytes((ConvertTo-Json -InputObject (Protect-Value $line) -Depth 20 -Compress) + "`n")
    $stream = New-Object IO.FileStream($path, [IO.FileMode]::OpenOrCreate, [IO.FileAccess]::ReadWrite, [IO.FileShare]::Read, 4096, [IO.FileOptions]::WriteThrough)
    try {
        # Elektrik kesintisinde yarım kalan son satır yeni satıra yapışmasın.
        if ($stream.Length -gt 0) {
            [void]$stream.Seek(-1, [IO.SeekOrigin]::End)
            if ($stream.ReadByte() -ne 10) { $stream.WriteByte(10) }
        }
        [void]$stream.Seek(0, [IO.SeekOrigin]::End)
        $stream.Write($bytes, 0, $bytes.Length)
        $stream.Flush($true)
    }
    finally { $stream.Dispose() }
}

function Read-ReleaseJournal {
    param($Context)
    $path = Get-JournalPath $Context
    $entries = New-Object System.Collections.ArrayList
    if (Test-Path -LiteralPath $path) {
        $stream = [IO.File]::Open($path, [IO.FileMode]::Open, [IO.FileAccess]::Read, [IO.FileShare]::ReadWrite)
        $reader = New-Object IO.StreamReader($stream, $script:Utf8)
        try {
            while ($null -ne ($line = $reader.ReadLine())) {
                if (-not $line.Trim()) { continue }
                # Bozuk satır yalnız kesintide yarım kalan satırdır; ondan önceki niyet satırı durumu zaten söyler.
                try { [void]$entries.Add(($line | ConvertFrom-Json)) } catch { continue }
            }
        }
        finally { $reader.Dispose() }
    }
    return , $entries.ToArray()
}

function Get-ReleaseState {
    param($Journal)
    if ($Journal.Count -eq 0) { return 'Idle' }
    return $Journal[$Journal.Count - 1].state
}

function Get-LiveVersion {
    <# Servisin çalışan sürümü. Klasör sitenin kendisinden okunur; commit, günlükteki son kayıt bu klasörü söylüyorsa
       oradan, hiç kayıt yoksa ayardaki liveCommit'ten gelir. İkisi tutmuyorsa commit bilinmiyor sayılır. #>
    param($Context, $Journal, [string]$Service, [string]$SitePath)
    for ($i = $Journal.Count - 1; $i -ge 0; $i--) {
        $versions = Get-Field (Get-Field $Journal[$i] 'data') 'versions'
        $entry = Get-Field $versions $Service
        if ($null -eq $entry) { continue }
        if ($entry.path.TrimEnd('\') -ieq $SitePath.TrimEnd('\')) { return @{ Path = $SitePath; Commit = $entry.commit; ReleaseId = $entry.releaseId; RunNumber = [int]$entry.runNumber; Source = 'journal' } }
        return @{ Path = $SitePath; Commit = 'unknown'; ReleaseId = $null; RunNumber = [int]$entry.runNumber; Source = 'mismatch' }
    }
    return @{ Path = $SitePath; Commit = (Get-Field $Context.Settings.services $Service).liveCommit; ReleaseId = $null; RunNumber = 0; Source = 'settings' }
}
