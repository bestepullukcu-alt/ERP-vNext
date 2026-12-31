# Paketleme (GitHub'da koşar): servis başına zip, yayın aracının kendisi ve yayın bildirimi.
# Sunucuya ait hiçbir dosya pakete girmez (AC-1).

$script:ExcludedFiles = @('web.config', 'appsettings.Production.json')
$script:ExcludedFolders = @('Data', 'logs')
$script:ManifestName = 'yayin-bildirimi.json'
$script:ToolPackageName = 'yayin-araci.zip'

function Test-PackageExcluded {
    param([string]$RelativePath)
    $parts = $RelativePath.Replace('\', '/').Split('/')
    if ($script:ExcludedFiles -icontains $parts[$parts.Length - 1]) { return $true }
    return ($parts.Length -gt 1 -and $script:ExcludedFolders -icontains $parts[0])
}

function New-ZipFromFolder {
    param([string]$Folder, [string]$ZipPath, [string[]]$Names)
    $stream = [IO.File]::Open($ZipPath, [IO.FileMode]::CreateNew)
    $zip = New-Object IO.Compression.ZipArchive($stream, [IO.Compression.ZipArchiveMode]::Create)
    try { foreach ($name in $Names) { [void][IO.Compression.ZipFileExtensions]::CreateEntryFromFile($zip, (Join-Path $Folder $name), $name, [IO.Compression.CompressionLevel]::Optimal) } }
    finally { $zip.Dispose(); $stream.Dispose() }
}

function New-ReleasePackageCore {
    param($Catalog, [string]$PublishedRoot, [string]$OutputRoot, [string]$Commit, [int]$RunNumber, [DateTime]$Now, [string]$Runtime = 'Microsoft.AspNetCore.App 8.0', $History = @{ historyStart = ''; history = @(); notes = @(); startNote = $null })
    if ($Commit -cnotmatch '^[0-9a-f]{40}$') { Stop-Release 'COMMIT_INVALID' 'Commit 40 haneli olmalı.' }
    foreach ($folder in [IO.Directory]::GetDirectories($PublishedRoot)) { [void](Get-CatalogService $Catalog ([IO.Path]::GetFileName($folder))) }
    [void][IO.Directory]::CreateDirectory($OutputRoot)
    if (@([IO.Directory]::GetFileSystemEntries($OutputRoot)).Count -gt 0) { Stop-Release 'OUTPUT_NOT_EMPTY' "Çıktı klasörü boş değil: $OutputRoot" }

    $services = New-Object System.Collections.ArrayList
    $files = New-Object System.Collections.ArrayList
    $notPublished = @(Get-List $Catalog 'notPublished' | ForEach-Object { [IO.Path]::GetFileNameWithoutExtension($_.project) })
    foreach ($service in $Catalog.services) {
        $folder = Join-Path $PublishedRoot $service.name
        if (-not (Test-Path -LiteralPath $folder)) { Stop-Release 'PUBLISH_MISSING' "Derleme çıktısı yok: $($service.name)" }
        $assembly = Get-ServiceAssembly $service
        if (-not (Test-Path -LiteralPath (Join-Path $folder $assembly))) { Stop-Release 'PUBLISH_MISSING' "Derleme çıktısında $assembly yok: $($service.name)" }
        $names = @(Get-RelativeFiles $folder | Where-Object { -not (Test-PackageExcluded $_) })
        $foreign = @($names | Where-Object { $notPublished -icontains [IO.Path]::GetFileNameWithoutExtension($_) })
        if ($foreign.Count -gt 0) { Stop-Release 'NOT_PUBLISHED_PROJECT' "Yayımlanmayan proje $($service.name) paketinde: $($foreign[0])" }
        $size = [long]0
        foreach ($name in $names) {
            $path = Join-Path $folder $name
            $size += (New-Object IO.FileInfo($path)).Length
            [void]$files.Add([ordered]@{ service = $service.name; path = $name; sha256 = Get-FileSha256 $path })
        }
        $zip = "$($service.name).zip"
        New-ZipFromFolder $folder (Join-Path $OutputRoot $zip) $names
        [void]$services.Add([ordered]@{ name = $service.name; zip = $zip; sha256 = Get-FileSha256 (Join-Path $OutputRoot $zip); assembly = $assembly; unpackedBytes = $size })
    }
    $toolNames = @(Get-RelativeFiles $script:ToolRoot | Where-Object { $_ -notlike 'tests/*' })
    New-ZipFromFolder $script:ToolRoot (Join-Path $OutputRoot $script:ToolPackageName) $toolNames
    $manifest = [ordered]@{
        schema = 1; releaseId = ('{0}-{1}-{2}' -f $Now.ToString('yyyyMMdd'), $RunNumber, $Commit.Substring(0, 9))
        commit = $Commit; runNumber = $RunNumber; createdAt = $Now.ToString('yyyy-MM-ddTHH:mm:ssZ'); runtime = $Runtime
        toolSha256 = Get-ToolSha256; historyStart = $History.historyStart; history = @($History.history); notes = @($History.notes); startNote = $History.startNote; services = $services.ToArray(); files = $files.ToArray()
    }
    Write-DurableText (Join-Path $OutputRoot $script:ManifestName) (ConvertTo-StableJson $manifest)
    return $manifest
}

function Read-ReleaseManifest {
    param([string]$PackageFolder)
    $manifest = Read-JsonFile (Join-Path $PackageFolder $script:ManifestName) 'PACKAGE_INVALID'
    foreach ($field in @('releaseId', 'commit', 'runNumber', 'historyStart', 'history', 'notes', 'services', 'files', 'runtime', 'toolSha256')) {
        if ($null -eq (Get-Field $manifest $field)) { Stop-Release 'PACKAGE_INVALID' "Yayın bildiriminde alan eksik: $field" }
    }
    if ($manifest.releaseId -cnotmatch '^\d{8}-\d+-[0-9a-f]{9}$' -or $manifest.commit -cnotmatch '^[0-9a-f]{40}$' -or $manifest.releaseId.Substring($manifest.releaseId.Length - 9) -cne $manifest.commit.Substring(0, 9)) { Stop-Release 'PACKAGE_INVALID' 'Yayın bildirimindeki sürüm adı ile commit tutmuyor.' }
    return $manifest
}
