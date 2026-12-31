# Eski sürüm, yedek ve paketlerin silinmesi (AC-17, AC-18). Yalnız başarılı yayından sonra çalışır; yer açmak için
# çağrılmaz: yer yetmiyorsa plan durur.

function Get-PreviousVersion {
    # Servisin çalışan sürümden önceki sürümü: günlükte son geçişin "from" kaydı.
    param($Journal, [string]$Service)
    for ($i = $Journal.Count - 1; $i -ge 0; $i--) {
        $entry = Get-Field (Get-Field (Get-Field $Journal[$i] 'data') 'previous') $Service
        if ($null -ne $entry) { return $entry }
    }
    return $null
}

function Test-ServerDataInside {
    # Klasörde bağlantı olmayan gerçek yüklenen dosya ya da günlük varsa o klasör silinmez.
    param([string]$Folder)
    foreach ($name in @('Data', 'Data\uploads', 'logs')) {
        $path = Join-Path $Folder $name
        if ([IO.Directory]::Exists($path) -and -not [Diten.Release.PathTools]::IsLink($path) -and @(Get-RelativeFiles $path).Count -gt 0) { return $true }
    }
    return $false
}

function Remove-OldFiles {
    param($Context)
    $removed = New-Object System.Collections.ArrayList
    $settings = $Context.Settings
    $journal = Read-ReleaseJournal $Context
    foreach ($service in $Context.Catalog.services) {
        $root = Join-Path $settings.paths.releases $service.name
        if (-not [IO.Directory]::Exists($root)) { continue }
        $keep = @()
        $entry = Get-Field $settings.services $service.name
        if ($entry.site) { $site = & $Context.Sites.GetSite $entry.site; if ($null -ne $site) { $keep += $site.path.TrimEnd('\') } }
        $previous = Get-PreviousVersion $journal $service.name
        if ($null -ne $previous) { $keep += $previous.path.TrimEnd('\') }
        # Yalnız aracın kendi verdiği adla duran klasör; başka ad kişinindir, silinmez.
        $folders = @([IO.Directory]::GetDirectories($root) | Where-Object { [IO.Path]::GetFileName($_) -cmatch $script:ReleaseNamePattern } | Sort-Object { [IO.Directory]::GetCreationTimeUtc($_) } -Descending)
        $keep += @($folders | Select-Object -First ([int]$settings.keepVersions))
        foreach ($folder in $folders) { if ($keep -inotcontains $folder -and -not (Test-ServerDataInside $folder)) { Remove-ToolFolder $Context $folder; [void]$removed.Add($folder) } }
    }
    $backups = @(Get-Backups $Context)
    $last = @($backups | Where-Object { Get-Field $_.Record 'verified' } | Select-Object -First 1)
    for ($i = [int]$settings.keepBackups; $i -lt $backups.Count; $i++) {
        if ($last.Count -gt 0 -and $backups[$i].Folder -ieq $last[0].Folder) { continue }
        if (-not (Test-BackupReceipt $backups[$i])) { continue }
        Remove-ToolFolder $Context $backups[$i].Folder; [void]$removed.Add($backups[$i].Folder)
    }
    # Değişen belgenin eski hâli yalnız ondan DAHA ESKİ bir yedeği geri kurarken gerekir; öyle bir yedek kalmadıysa silinir (AC-16).
    $kept = Join-Path $settings.paths.backups $script:OldFiles
    $stamps = @(Get-Backups $Context | ForEach-Object { [IO.Path]::GetFileName($_.Folder) } | Where-Object { $_ -cmatch $script:BackupNamePattern } | ForEach-Object { $_.Substring($_.Length - 14) } | Sort-Object)
    if ($stamps.Count -gt 0 -and [IO.Directory]::Exists($kept)) {
        foreach ($folder in [IO.Directory]::GetDirectories($kept)) { $name = [IO.Path]::GetFileName($folder); if ($name -cmatch $script:BackupNamePattern -and $name.Substring($name.Length - 14) -cle $stamps[0]) { Remove-ToolFolder $Context $folder; [void]$removed.Add($folder) } }
    }
    # Kopyası dışarıda doğrulanmış yedeğin sunucudaki şifreli ikizi gereksizdir.
    foreach ($backup in $backups) { $sealed = Join-Path $backup.Folder $script:SealedFolder; if ([IO.Directory]::Exists($sealed) -and (Test-BackupReceipt $backup)) { Remove-ToolFolder $Context $sealed; [void]$removed.Add($sealed) } }
    foreach ($folder in @([IO.Directory]::GetDirectories($settings.paths.packages) | Where-Object { [IO.Path]::GetFileName($_) -cmatch $script:ReleaseNamePattern } | Sort-Object { [IO.Directory]::GetCreationTimeUtc($_) } -Descending | Select-Object -Skip ([int]$settings.keepVersions))) { Remove-ToolFolder $Context $folder; [void]$removed.Add($folder) }
    return $removed.ToArray()
}
