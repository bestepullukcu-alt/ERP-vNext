# Paketi GitHub'dan çekme, imzasını doğrulama ve paketlenecek commit'i seçme.

$script:PackageWorkflow = '.github/workflows/release-package.yml'
$script:PackageBranch = 'refs/heads/main'
$script:ArtifactName = 'yayin-paketi'
$script:SignedFile = 'yayin-paketi.zip'
$script:SignatureFile = 'yayin-paketi.imza.jsonl'
$script:RequiredChecks = @('phase1', 'service-tests result', 'web-js-tests')
$script:OptionalChecks = @('append-only')

function Invoke-GitHubRequest {
    <# GitHub'a GET: 30 saniye zaman aşımı, üç deneme. Yönlendirme elle izlenir ve belirteç yalnız ilk adrese gider.
       Her başarısızlık PACKAGE_SOURCE_UNAVAILABLE'dır; eldeki eski pakete geçilmez (AC-13). #>
    param($Context, [string]$Path, [string]$Token, [string]$OutFile = '')
    [Net.ServicePointManager]::SecurityProtocol = [Net.ServicePointManager]::SecurityProtocol -bor [Net.SecurityProtocolType]::Tls12
    $reason = ''
    for ($attempt = 1; $attempt -le 3; $attempt++) {
        if ($attempt -gt 1) { & $Context.Wait ($attempt * 2) }
        $url = $Context.GitHubApi + $Path; $send = $true; $response = $null
        try {
            for ($hop = 0; $hop -lt 5; $hop++) {
                $request = [Net.HttpWebRequest]::Create($url)
                $request.Method = 'GET'; $request.AllowAutoRedirect = $false; $request.UserAgent = 'diten-yayin'
                $request.Timeout = $Context.HttpTimeoutSeconds * 1000; $request.ReadWriteTimeout = $request.Timeout
                if ($send) { $request.Accept = 'application/vnd.github+json'; $request.Headers['Authorization'] = "Bearer $Token" }
                $response = $request.GetResponse()
                $status = [int]$response.StatusCode
                if ($status -lt 300 -or $status -ge 400) { break }
                $url = (New-Object Uri((New-Object Uri($url)), $response.Headers['Location'])).AbsoluteUri
                $response.Dispose(); $response = $null; $send = $false
            }
            if ($null -eq $response) { $reason = 'çok fazla yönlendirme'; break }
            $stream = $response.GetResponseStream()
            if ($OutFile) {
                $file = [IO.File]::Open($OutFile, [IO.FileMode]::Create, [IO.FileAccess]::Write, [IO.FileShare]::None)
                try { $stream.CopyTo($file); $file.Flush($true); $length = $file.Length } finally { $file.Dispose() }
                if ($response.ContentLength -ge 0 -and $length -ne $response.ContentLength) { $reason = 'dosya yarım indi'; continue }
                return
            }
            $reader = New-Object IO.StreamReader($stream, $script:Utf8)
            return ($reader.ReadToEnd() | ConvertFrom-Json)
        }
        catch [Net.WebException] {
            $status = 0
            if ($null -ne $_.Exception.Response) { $status = [int]$_.Exception.Response.StatusCode; $_.Exception.Response.Dispose() }
            $reason = if ($status) { "GitHub $status döndü" } else { "GitHub'a ulaşılamadı ($($_.Exception.Status))" }
            if ($status -ge 400 -and $status -lt 500) { break }
        }
        catch [IO.IOException] { $reason = 'bağlantı koptu' }
        finally { if ($null -ne $response) { $response.Dispose() } }
    }
    Stop-Release 'PACKAGE_SOURCE_UNAVAILABLE' "Paket alınamadı: $reason. Çalışan sürüm değişmedi."
}

function Test-PackageSignature {
    <# İmzayı GitHub'ın kendi aracı doğrular; hangi depo, akış ve dal için atıldığına burada ayrıca bakılır (AC-10). #>
    param($Context, [string]$File, [string]$Bundle, [string]$Token)
    $repository = $Context.Settings.repository
    $previous = $env:GH_TOKEN
    $output = @()
    try {
        $env:GH_TOKEN = $Token
        $ErrorActionPreference = 'Continue'
        $output = @(& $Context.Settings.paths.gh attestation verify $File --bundle $Bundle --repo $repository --signer-workflow "$repository/$($script:PackageWorkflow)" --source-ref $script:PackageBranch --deny-self-hosted-runners --format json 2>$null)
        $exit = $LASTEXITCODE
    }
    catch { $exit = -1 }
    finally { $env:GH_TOKEN = $previous; $ErrorActionPreference = 'Stop' }
    if ($exit -ne 0) { Stop-Release 'PACKAGE_SIGNATURE_INVALID' 'Paketin imzası doğrulanamadı; paket açılmadı.' }
    try { $results = @(($output -join "`n") | ConvertFrom-Json | ForEach-Object { $_ }) } catch { $results = @() }
    $digest = Get-FileSha256 $File
    foreach ($result in $results) {
        $verified = Get-Field $result 'verificationResult'
        $certificate = Get-Field (Get-Field $verified 'signature') 'certificate'
        $subjects = @(Get-List (Get-Field $verified 'statement') 'subject')
        if ((Get-Field $certificate 'sourceRepositoryURI') -cne "https://github.com/$repository") { continue }
        if ((Get-Field $certificate 'buildSignerURI') -cne "https://github.com/$repository/$($script:PackageWorkflow)@$($script:PackageBranch)") { continue }
        if ((Get-Field $certificate 'sourceRepositoryRef') -cne $script:PackageBranch) { continue }
        if (@($subjects | Where-Object { (Get-Field (Get-Field $_ 'digest') 'sha256') -ceq $digest }).Count -eq 0) { continue }
        return $digest
    }
    Stop-Release 'PACKAGE_SIGNATURE_INVALID' 'Paketin imzası bu deponun yayın akışına ve ana dala ait değil; paket açılmadı.'
}

function Get-VerifiedRecordPath { param($Context, [string]$ReleaseId) return (Join-Path $Context.Settings.paths.state "dogrulanan-paketler\$ReleaseId.json") }

function Register-VerifiedPackage {
    param($Context, [string]$PackageFolder, [string]$Digest)
    $manifest = Read-ReleaseManifest $PackageFolder
    $path = Get-VerifiedRecordPath $Context $manifest.releaseId
    New-ToolFolder $Context (Split-Path $path -Parent)
    Write-ToolJson $Context $path ([ordered]@{ releaseId = $manifest.releaseId; sha256 = $Digest; manifestSha256 = Get-FileSha256 (Join-Path $PackageFolder $script:ManifestName); verifiedAt = (& $Context.Now).ToString('yyyy-MM-ddTHH:mm:ssZ') })
}

function Assert-PackageVerified {
    # Plan yalnız imzası bu sunucuda doğrulanmış paketle çıkar; klasöre elle konan paket kabul edilmez.
    param($Context, [string]$PackageFolder)
    $manifest = Read-ReleaseManifest $PackageFolder
    $path = Get-VerifiedRecordPath $Context $manifest.releaseId
    if (-not (Test-Path -LiteralPath $path) -or (Read-JsonFile $path).manifestSha256 -cne (Get-FileSha256 (Join-Path $PackageFolder $script:ManifestName))) { Stop-Release 'PACKAGE_NOT_VERIFIED' "Paketin imzası bu sunucuda doğrulanmamış: $PackageFolder" }
    return $manifest
}

function Expand-ZipFile {
    # Yalnız bildirilen adları, klasörün içine çıkarır.
    param([string]$ZipPath, [string]$Folder, [string[]]$Names)
    $zip = [IO.Compression.ZipFile]::OpenRead($ZipPath)
    try {
        foreach ($name in $Names) {
            $entry = $zip.GetEntry($name)
            if ($null -eq $entry) { Stop-Release 'PACKAGE_INVALID' "Pakette dosya eksik: $name" }
            [IO.Compression.ZipFileExtensions]::ExtractToFile($entry, (Join-Path $Folder $name), $false)
        }
    }
    finally { $zip.Dispose() }
}

function Get-ReleasePackageCore {
    <# En yeni başarılı paketleme koşusunun paketini indirir. Geçici ada iner; imza tutunca açılır, özetler tutunca adını
       alır. Klasörünü döndürür. #>
    param($Context)
    $token = Get-ReleaseSecret $Context $Context.Settings.packageToken
    if (-not $token) { Stop-Release 'PACKAGE_SOURCE_UNAVAILABLE' "Paket okuma belirteci yok ya da okunamıyor ($($Context.Settings.packageToken)). Çalışan sürüm değişmedi." }
    $lock = Enter-ReleaseLock $Context
    try {
        $repository = $Context.Settings.repository
        $runs = Invoke-GitHubRequest $Context "/repos/$repository/actions/workflows/$(Split-Path $script:PackageWorkflow -Leaf)/runs?branch=main&status=success&per_page=20" $token
        $run = @(Get-List $runs 'workflow_runs') | Where-Object { $_.conclusion -ceq 'success' -and $_.head_branch -ceq 'main' } | Sort-Object { [int]$_.run_number } -Descending | Select-Object -First 1
        if ($null -eq $run) { Stop-Release 'PACKAGE_SOURCE_UNAVAILABLE' 'Başarılı paketleme koşusu bulunamadı.' }
        $artifacts = Invoke-GitHubRequest $Context "/repos/$repository/actions/runs/$($run.id)/artifacts" $token
        $artifact = @(Get-List $artifacts 'artifacts') | Where-Object { $_.name -ceq $script:ArtifactName -and -not $_.expired } | Select-Object -First 1
        if ($null -eq $artifact) { Stop-Release 'PACKAGE_SOURCE_UNAVAILABLE' "Koşunun paketi yok ya da süresi dolmuş: $($run.run_number)" }
        $free = [long](& $Context.FreeBytes $Context.Settings.paths.packages)
        # İndirilen dosya, içindeki imzalı paket ve açılmış hâli kısa süre birlikte durur.
        if ($free -lt [long]$artifact.size_in_bytes * 3 + [long]$Context.Settings.diskReserve) { Stop-Release 'DISK_SPACE_LOW' 'Paketi indirmeye yer yetmiyor.' }
        $temporary = Join-Path $Context.Settings.paths.packages 'inen.yarim'
        Remove-ToolFolder $Context $temporary
        New-ToolFolder $Context $temporary
        try {
            $download = Join-Path $temporary 'indirilen.zip'
            Invoke-GitHubRequest $Context "/repos/$repository/actions/artifacts/$($artifact.id)/zip" $token $download
            try { Expand-ZipFile $download $temporary @($script:SignedFile, $script:SignatureFile) } catch [IO.InvalidDataException] { Stop-Release 'PACKAGE_INVALID' 'İnen dosya zip değil.' }
            [IO.File]::Delete($download)
            $signed = Join-Path $temporary $script:SignedFile
            $digest = Test-PackageSignature $Context $signed (Join-Path $temporary $script:SignatureFile) $token
            $folder = Join-Path $temporary 'paket'
            New-ToolFolder $Context $folder
            Expand-ZipFile $signed $folder @($script:ManifestName)
            $manifest = Read-ReleaseManifest $folder
            $target = Join-Path $Context.Settings.paths.packages $manifest.releaseId
            Expand-ZipFile $signed $folder (@($manifest.services | ForEach-Object { $_.zip }) + $script:ToolPackageName)
            foreach ($service in $manifest.services) { if ((Get-FileSha256 (Join-Path $folder $service.zip)) -cne $service.sha256) { Stop-Release 'PACKAGE_INVALID' "Servis paketinin özeti tutmuyor: $($service.name)" } }
            # Aynı paket yeniden inerse yerine geçer: önceki indirme doğrulama kaydı yazılmadan kesilmiş olabilir.
            Remove-ToolFolder $Context $target
            [IO.Directory]::Move($folder, $target)
            Register-VerifiedPackage $Context $target $digest
            Write-ReleaseJournal $Context $manifest.releaseId (Get-ReleaseState (Read-ReleaseJournal $Context)) 'paket' -Result 'imza doğrulandı' -Data @{ sha256 = $digest }
            return $target
        }
        finally { Remove-ToolFolder $Context $temporary }
    }
    finally { $lock.Dispose() }
}

function New-SignedPackage {
    # GitHub'da: servis zip'leri, araç ve bildirim tek dosyada toplanır; imza bu dosyaya atılır.
    param([string]$PackageFolder, [string]$Path)
    New-ZipFromFolder $PackageFolder $Path @(Get-RelativeFiles $PackageFolder)
}

# ---------------------------------------------------------------- hangi commit paketlenir (AC-9)

function Test-CommitChecks {
    # Zorunlu denetimlerin hepsi yeşil; `append-only` koştuysa yeşil. Yalnız GitHub Actions'ın yazdığı sonuç sayılır.
    param([object[]]$CheckRuns)
    foreach ($name in $script:RequiredChecks + $script:OptionalChecks) {
        $runs = @($CheckRuns | Where-Object { $_.name -ceq $name -and (Get-Field (Get-Field $_ 'app') 'slug') -ceq 'github-actions' })
        if ($runs.Count -eq 0) { if ($script:RequiredChecks -ccontains $name) { return $false }; continue }
        if (@($runs | Where-Object { $_.status -cne 'completed' -or $_.conclusion -cne 'success' }).Count -gt 0) { return $false }
    }
    return $true
}

function Select-ReleaseCommit {
    # -Commits: ana dalın birleştirmeleri, yeniden eskiye.
    param([string[]]$Commits, [scriptblock]$GetCheckRuns)
    foreach ($commit in $Commits) { if (Test-CommitChecks @(& $GetCheckRuns $commit)) { return $commit } }
    Stop-Release 'NO_GREEN_COMMIT' "Son $($Commits.Count) birleştirmede bütün denetimleri yeşil olan yok; paket çıkmadı."
}

function Get-CommitCheckRuns {
    param($Context, [string]$Commit, [string]$Token)
    foreach ($name in $script:RequiredChecks + $script:OptionalChecks) {
        $answer = Invoke-GitHubRequest $Context "/repos/$($Context.Settings.repository)/commits/$Commit/check-runs?per_page=100&check_name=$([Uri]::EscapeDataString($name))" $Token
        Get-List $answer 'check_runs'
    }
}
