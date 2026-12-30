# DL-2: yayın notu, geçmiş, aşama ve dönüş güvenliği, imzalı paketin çekilmesi, commit seçimi.

$script:C = @{}; foreach ($i in 0..9) { $script:C[$i] = ('{0:x}' -f $i) * 40 }

function New-Stage { param([string[]]$Services, [string]$Rollback = 'safe', [string[]]$Before = @(), [string[]]$After = @()) return [ordered]@{ services = @($Services); before = @($Before); after = @($After); rollback = $Rollback } }
function New-NoteText { param([string]$Id, [object[]]$Stages, $Settings = @(), [bool]$Writes = $false) return (ConvertTo-Json ([ordered]@{ id = $Id; stages = @($Stages); startupWrites = $Writes; requiredSettings = @($Settings) }) -Depth 8) }
function New-StartNote {
    # Geçerli başlangıç notu; -Edit onu bozar.
    param([scriptblock]$Edit = { })
    $note = [ordered]@{
        id = 'baslangic'; endCommit = $script:C[0]; author = 'K3'; approver = 'K1'; trialService = 'inventory'; trialRecord = 'https://ornek.test/deneme/1'
        services = [ordered]@{ inventory = 'safe'; platform = 'unsafe'; auth = 'unsafe'; mdm = 'safe'; web = 'safe'; crm = 'safe' }
        stages = @((New-Stage @('inventory')), (New-Stage @('platform', 'auth') 'unsafe'), (New-Stage @('mdm', 'web')), (New-Stage @('crm')))
        startupWrites = $false; requiredSettings = @()
    }
    foreach ($stage in $note.stages) { $stage.interimOk = $true }
    & $Edit $note
    return (ConvertTo-Json $note -Depth 8)
}
function New-History {
    # Her satır: @{ c = commit no; notes = @(); services = @(); required = $true }
    param([object[]]$Entries = @(), $Notes = @{}, $StartNote = $null)
    return @{
        historyStart = $script:C[0]; startNote = $StartNote
        history = @($Entries | ForEach-Object { $ids = @(Get-List $_ 'notes'); $required = [bool](Get-Field $_ 'required' $true); [ordered]@{ commit = $script:C[$_.c]; notes = $ids; services = @($_.services); noteRequired = $required; missingNote = ($required -and $ids.Count -eq 0) } })
        notes = @($Notes.Keys | ForEach-Object { [ordered]@{ id = $_; text = $Notes[$_] } })
    }
}
function Get-Analysis { param($History, [string[]]$Scope, $Live = @{}) $catalog = Read-ServiceCatalog; $all = @{}; foreach ($s in $catalog.services) { $all[$s.name] = 'unknown' }; foreach ($k in $Live.Keys) { $all[$k] = $Live[$k] }; return Get-NoteAnalysis $catalog ([pscustomobject](ConvertFrom-Json (ConvertTo-Json $History -Depth 9))) $Scope $all }
function Get-Codes { param($Analysis) return (@($Analysis.Problems | ForEach-Object { $_.Code } | Select-Object -Unique) -join ',') }

# ---------------------------------------------------------------- deneme deposu

function Invoke-TestGit { param([string]$Repository, [string[]]$Arguments) $ErrorActionPreference = 'Continue'; $output = & git -C $Repository -c user.name=ornek -c user.email=ornek@ornek.test -c commit.gpgsign=false -c core.autocrlf=false -c init.defaultBranch=main @Arguments 2>&1; if ($LASTEXITCODE -ne 0) { throw "git $($Arguments -join ' '): $output" }; return $output }
function New-TestRepository {
    $path = New-TestFolder
    [void](Invoke-TestGit $path @('init', '-q', '-b', 'main'))
    Write-TestFile "$path\execution\approvals\approvers.tsv" "login`tperson`trole`thigh`nsahip`tK1`tCEO`tevet`nbir-a`tK2`tgeliştirici`tevet`nbir-b`tK2`tgeliştirici`tevet`nuc`tK3`tgeliştirici`tevet`nbes`tK5`tgeliştirici`thayır`n"
    foreach ($project in @('services/Diten.CrmService/src/Diten.CrmService.Api/Diten.CrmService.Api.csproj', 'services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj')) { Write-TestFile "$path\$project" '<Project><ItemGroup><ProjectReference Include="..\..\..\Diten.Building.Blocks\Ortak\Ortak.csproj" /></ItemGroup></Project>' }
    Write-TestFile "$path\services\Diten.Building.Blocks\Ortak\Ortak.csproj" '<Project />'
    Write-TestFile "$path\services\Diten.CrmService\src\Diten.CrmService.Api\Controllers\Musteri.cs" "bir`niki`nüç`n"
    Save-Commit $path 'ilk' | Out-Null
    return $path
}
function Save-Commit { param([string]$Repository, [string]$Message) [void](Invoke-TestGit $Repository @('add', '-A')); [void](Invoke-TestGit $Repository @('commit', '-q', '--allow-empty', '-m', $Message)); return "$(Invoke-TestGit $Repository @('rev-parse', 'HEAD'))".Trim() }
function Save-Merge {
    # Dalda değiştirip main'e birleştirme commit'iyle alır.
    param([string]$Repository, [scriptblock]$Change, [string]$Name = 'is')
    [void](Invoke-TestGit $Repository @('checkout', '-q', '-b', $Name))
    & $Change $Repository | Out-Null
    [void](Save-Commit $Repository $Name)
    [void](Invoke-TestGit $Repository @('checkout', '-q', 'main'))
    [void](Invoke-TestGit $Repository @('merge', '-q', '--no-ff', '-m', "birlesti $Name", $Name))
    [void](Invoke-TestGit $Repository @('branch', '-q', '-D', $Name))
    return "$(Invoke-TestGit $Repository @('rev-parse', 'HEAD'))".Trim()
}
function Get-PullRequestProblems { param([string]$Repository, [scriptblock]$Change) $base = "$(Invoke-TestGit $Repository @('rev-parse', 'HEAD'))".Trim(); $head = Save-Merge $Repository $Change; $found = @(Test-ReleaseNotesCore $Repository $base $head (Read-ServiceCatalog)); [void](Invoke-TestGit $Repository @('reset', '-q', '--hard', $base)); return , $found }
$script:NotePath = 'execution\release\yayin-notlari'

# ---------------------------------------------------------------- AC-40

Test 'AC-40 not isteyen her yol, notsuz PR''ı kırmızı yapar; geçerli notla yeşildir' {
    $repository = New-TestRepository
    $paths = @(
        'services/Diten.CrmService/src/Diten.CrmService.Domain/Yeni.cs', 'services/Diten.CrmService/src/Diten.CrmService.Persistence/Yeni.cs', 'services/Diten.Platform/src/Diten.Platform.Infrastructure/Yeni.cs'
        'services/Diten.Building.Blocks/Ortak/Yeni.cs', 'services/Diten.Platform.Common/src/Yeni.cs', 'services/Diten.Platform.Contracts/Yeni.cs', 'services/Diten.CrmService/src/Diten.CrmService.Api/appsettings.json', 'gateway/Diten.ApiGateway/ocelot.json'
        'services/Diten.Platform/src/Diten.Platform.Application/Features/BusinessReferenceData/Services/BusinessReferenceDataCatalogLoaderService.cs', 'services/Diten.InventoryService/src/Diten.InventoryService.Api/ModuleRegistration/YeniManifestProvider.cs', 'scripts/golive/yeni.js', 'docs/guides/operations/post-deploy-steps.md'
    )
    foreach ($path in $paths) {
        $problems = Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$path" 'yeni' }
        Assert-True ($problems.Count -gt 0) "not istenmedi: $path"
        Assert-True (($problems -join ' ').Contains($path)) "neden yazılmadı: $path"
    }
    $problems = Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$($paths[0])" 'yeni'; Write-TestFile "$r\$script:NotePath\crm-1.json" (New-NoteText 'crm-1' @((New-Stage @('crm')))) }
    Assert-Equal '' ($problems -join '|') 'notlu PR:'
    $problems = Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$($paths[0])" 'yeni'; Write-TestFile "$r\$script:NotePath\crm-1.json" '{ "id": "crm-1" }' }
    Assert-True ($problems.Count -gt 1) 'bozuk not geçerli sayıldı'
}

Test 'AC-40 not istemeyen PR yeşildir' {
    $repository = New-TestRepository
    foreach ($path in @('services/Diten.CrmService/src/Diten.CrmService.Application/Yeni.cs', 'frontend/Diten.Web/Views/a.cshtml', 'services/Diten.CrmService/tests/X.Domain/a.cs', 'docs/a.md')) { Assert-Equal '' ((Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$path" 'yeni' }) -join '|') $path }
}

Test 'AC-40 sözleşme: var olan satır değişir ya da silinirse not istenir, yalnız ekleme istemez, başka servisle birlikte ekleme ister' {
    $repository = New-TestRepository
    $file = 'services\Diten.CrmService\src\Diten.CrmService.Api\Controllers\Musteri.cs'
    Assert-True ((Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$file" "bir`nüç`n" }).Count -gt 0) 'silinen satır'
    Assert-True ((Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$file" "bir`nİKİ`nüç`n" }).Count -gt 0) 'değişen satır'
    Assert-Equal '' ((Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$file" "bir`niki`nüç`ndört`n" }) -join '|') 'yalnız ekleme:'
    Assert-Equal '' ((Get-PullRequestProblems $repository { param($r) foreach ($f in 'Contract', 'Contracts', 'Models', 'Features\Alt', 'InternalAccess') { Write-TestFile "$r\services\Diten.CrmService\src\Diten.CrmService.Api\$f\Yeni.cs" 'x' } }) -join '|') 'yeni dosya:'
    Assert-True ((Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$file" "bir`niki`nüç`ndört`n"; Write-TestFile "$r\services\Diten.MdmService\src\Diten.MdmService.Application\a.cs" 'x' }).Count -gt 0) 'başka servisle birlikte ekleme'
    foreach ($folder in 'Controllers', 'Contract', 'Contracts', 'Models', 'Features', 'InternalAccess') { foreach ($api in 'Diten.CrmService.Api', 'Diten.CrmService.API') { Assert-True (@(Get-NoteReasons @([pscustomobject]@{ Path = "services/Diten.CrmService/src/$api/$folder/a.cs"; Status = 'M'; Removed = 1 })).Count -eq 1) "$api/$folder" } }
}

Test 'AC-40 denetim betiği: sorun varsa 1 ile çıkar, uyarı kipinde durdurmaz' {
    $repository = New-TestRepository
    [void](Invoke-TestGit $repository @('checkout', '-q', 'main'))
    $target = "$repository\scripts\release"
    foreach ($name in (Get-RelativeFiles $script:ToolRoot | Where-Object { $_ -notlike 'tests/*' })) { [void][IO.Directory]::CreateDirectory((Split-Path "$target\$name" -Parent)); [IO.File]::Copy("$script:ToolRoot\$name", "$target\$name") }
    [void](Save-Commit $repository 'araç')
    [void](Save-Merge $repository { param($r) Write-TestFile "$r\scripts\golive\a.js" 'x' })
    $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$target\Test-ReleaseNotes.ps1" | Out-String
    Assert-Equal 1 $LASTEXITCODE; Assert-True ($output.Contains('scripts/golive/a.js')) $output
    $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$target\Test-ReleaseNotes.ps1" -WarnOnly | Out-String
    Assert-Equal 0 $LASTEXITCODE; Assert-True ($output.Contains('::warning::')) $output
    # Denetimin kendisi koşamazsa da uyarı kipi PR'ı kızartmaz.
    foreach ($row in @(@('', 1), @('-WarnOnly', 0))) {
        $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -Command "& '$target\Test-ReleaseNotes.ps1' -Base yok $($row[0]); exit `$LASTEXITCODE" | Out-String
        Assert-Equal $row[1] $LASTEXITCODE "$($row[0]) $output"; Assert-Equal ($row[1] -eq 0) ($output.Contains('::warning::')) $output
    }
    [IO.File]::Delete("$target\service-catalog.json"); [IO.File]::Delete("$target\lib\Notes.ps1")
    $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File "$target\Test-ReleaseNotes.ps1" -WarnOnly | Out-String
    Assert-Equal 0 $LASTEXITCODE; Assert-True ($output.Contains('::warning::')) $output
}

# ---------------------------------------------------------------- AC-35

Test 'AC-35 okunamayan, alanı eksik ya da tanınmayan değerli not unsafe ve elle adımlı sayılır' {
    $good = New-NoteText 'n1' @((New-Stage @('crm')))
    Assert-True (Read-ReleaseNote 'n1' $good (Read-ServiceCatalog)).Valid 'geçerli not'
    $broken = @{
        'JSON değil' = '{ bozuk'; 'boş' = ''; 'eksik alan' = '{ "id": "n1", "stages": [], "startupWrites": false }'
        'rollback değeri' = $good.Replace('"safe"', '"belki"'); 'tanınmayan alan' = $good.Replace('"startupWrites"', '"fazla": 1, "startupWrites"'); 'kimlik' = $good.Replace('"n1"', '"n2"')
        'servis' = $good.Replace('"crm"', '"yok"'); 'yazma türü' = $good -replace '"startupWrites":\s*false', '"startupWrites": "hayır"'
        'aşama alanı' = New-NoteText 'n1' @([ordered]@{ services = @('crm'); after = @(); rollback = 'safe' }); 'iki kez' = New-NoteText 'n1' @((New-Stage @('crm')), (New-Stage @('crm')))
        'ayar değeri' = New-NoteText 'n1' @((New-Stage @('crm'))) @([ordered]@{ service = 'crm'; name = 'A:B=gizli' })
    }
    foreach ($name in $broken.Keys) {
        $analysis = Get-Analysis (New-History @(@{ c = 1; notes = @('n1'); services = @('crm') }) @{ n1 = $broken[$name] }) @('crm') @{ crm = $script:C[0] }
        Assert-Equal 'unsafe' $analysis.Rollback "${name}:"
        Assert-Equal 1 @($analysis.Stages[0].before).Count "$name elle adım:"
    }
}

# ---------------------------------------------------------------- AC-47 / 48 / 49

Test 'AC-47 notların aşamaları tek sırada birleşir' {
    $history = New-History @(@{ c = 1; notes = @('n1'); services = @('mdm', 'crm') }, @{ c = 2; notes = @('n2'); services = @('mdm', 'web') }) @{ n1 = (New-NoteText 'n1' @((New-Stage @('crm') 'safe' @('önce şunu yap')), (New-Stage @('mdm') 'safe' @() @('sonra bak')))); n2 = (New-NoteText 'n2' @((New-Stage @('mdm')), (New-Stage @('web')))) }
    $analysis = Get-Analysis $history @('web', 'mdm', 'crm', 'hcm') @{ web = $script:C[0]; mdm = $script:C[0]; crm = $script:C[0]; hcm = $script:C[0] }
    Assert-Equal '' (Get-Codes $analysis)
    Assert-Equal 'crm|mdm|hcm|web' (@($analysis.Stages | ForEach-Object { $_.services -join '+' }) -join '|')
    Assert-Equal 'önce şunu yap' $analysis.Stages[0].before[0].text
    Assert-Equal 'sonra bak' $analysis.Stages[1].after[0].text
    Assert-Equal 'safe' $analysis.Rollback
}

Test 'AC-47 iki not ters sıra ya da farklı grup isterse STAGE_CONFLICT; çelişen notlar yazılır' {
    $live = @{ mdm = $script:C[0]; crm = $script:C[0]; web = $script:C[0] }
    $entries = @(@{ c = 1; notes = @('n1'); services = @('mdm', 'crm') }, @{ c = 2; notes = @('n2'); services = @('mdm', 'crm') })
    $a = New-NoteText 'n1' @((New-Stage @('mdm')), (New-Stage @('crm')))
    foreach ($b in @((New-NoteText 'n2' @((New-Stage @('crm')), (New-Stage @('mdm')))), (New-NoteText 'n2' @((New-Stage @('mdm', 'crm')))))) {
        $analysis = Get-Analysis (New-History $entries @{ n1 = $a; n2 = $b }) @('mdm', 'crm') $live
        Assert-Equal 'STAGE_CONFLICT' (Get-Codes $analysis)
        Assert-True ($analysis.Problems[0].Message.Contains('n1, n2')) $analysis.Problems[0].Message
    }
    # Dolaylı ters sıra: mdm → crm, crm → web, web → mdm.
    $entries = @(@{ c = 1; notes = @('n1', 'n2', 'n3'); services = @('mdm', 'crm', 'web') })
    $analysis = Get-Analysis (New-History $entries @{ n1 = $a; n2 = (New-NoteText 'n2' @((New-Stage @('crm')), (New-Stage @('web')))); n3 = (New-NoteText 'n3' @((New-Stage @('web')), (New-Stage @('mdm')))) }) @('mdm', 'crm', 'web') $live
    Assert-Equal 'STAGE_CONFLICT' (Get-Codes $analysis)
    Assert-True ($analysis.Problems[0].Message.Contains('n1, n2, n3')) $analysis.Problems[0].Message
}

Test 'AC-48 canlı ile hedef arasındaki bütün notlar okunur; canlının içerdiği not okunmaz' {
    $history = New-History @(@{ c = 1; notes = @('n1'); services = @('crm') }, @{ c = 2; notes = @('n2'); services = @('crm') }) @{ n1 = (New-NoteText 'n1' @((New-Stage @('crm') 'unsafe'))); n2 = (New-NoteText 'n2' @((New-Stage @('crm')))) }
    Assert-Equal 'unsafe' (Get-Analysis $history @('crm') @{ crm = $script:C[0] }).Rollback 'aradaki unsafe not:'
    $after = Get-Analysis $history @('crm') @{ crm = $script:C[1] }
    Assert-Equal 'safe' $after.Rollback 'canlıda zaten var:'
    Assert-Equal 'n2' (@($after.Notes | ForEach-Object { $_.Id }) -join ',')
}

Test 'AC-48 notsuz değişiklik yalnız değdiği servisi unsafe yapar; not isteyip notta geçmeyen servis de unsafe' {
    $live = @{ crm = $script:C[0]; mdm = $script:C[0] }
    $history = New-History @(@{ c = 1; services = @('crm') }, @{ c = 2; services = @('mdm', 'crm'); required = $false })
    Assert-Equal 'unsafe' (Get-Analysis $history @('crm') $live).Rollback
    Assert-Equal 'safe' (Get-Analysis $history @('mdm') $live).Rollback 'değmediği servis:'
    $history = New-History @(@{ c = 1; notes = @('n1'); services = @('crm', 'mdm') }) @{ n1 = (New-NoteText 'n1' @((New-Stage @('crm')))) }
    Assert-Equal 'safe' (Get-Analysis $history @('crm') $live).Rollback
    Assert-Equal 'unsafe' (Get-Analysis $history @('mdm') $live).Rollback 'notta geçmeyen servis:'
}

Test 'AC-48 kapsam dışı unsafe aşama yayını unsafe yapmaz, bilgi olarak yazılır' {
    $history = New-History @(@{ c = 1; notes = @('n1'); services = @('crm', 'mdm') }) @{ n1 = (New-NoteText 'n1' @((New-Stage @('crm')), (New-Stage @('mdm') 'unsafe'))) }
    $analysis = Get-Analysis $history @('crm') @{ crm = $script:C[0]; mdm = $script:C[0] }
    Assert-Equal 'safe' $analysis.Rollback
    Assert-True (($analysis.Information -join ' ').Contains('mdm')) 'bilgi yazılmadı'
}

Test 'AC-49 önceki ya da aynı aşamadaki kapsam dışı servis notu canlıda içermiyorsa plan durur' {
    foreach ($stages in @(@((New-Stage @('mdm')), (New-Stage @('crm'))), @(, (New-Stage @('mdm', 'crm'))))) {
        $history = New-History @(@{ c = 1; notes = @('n1'); services = @('crm', 'mdm') }) @{ n1 = (New-NoteText 'n1' $stages) }
        foreach ($mdm in @($script:C[0], 'unknown', $script:C[9])) {
            $analysis = Get-Analysis $history @('crm') @{ crm = $script:C[0]; mdm = $mdm }
            Assert-Equal 'PREREQUISITE_NOT_LIVE' (Get-Codes $analysis) "mdm=${mdm}:"
            Assert-True ($analysis.Problems[0].Message.Contains('mdm'))
        }
        Assert-Equal '' (Get-Codes (Get-Analysis $history @('crm') @{ crm = $script:C[0]; mdm = $script:C[1] })) 'mdm canlıda:'
    }
    $later = New-History @(@{ c = 1; notes = @('n1'); services = @('crm', 'mdm') }) @{ n1 = (New-NoteText 'n1' @((New-Stage @('crm')), (New-Stage @('mdm')))) }
    Assert-Equal '' (Get-Codes (Get-Analysis $later @('crm') @{ crm = $script:C[0] })) 'sonraki aşama önkoşul değildir:'
}

# ---------------------------------------------------------------- AC-63 / 65 / 66 başlangıç notu

Test 'AC-63 bilinmeyen, geçmişte olmayan ya da eski canlı commit için servisin KENDİ satırı geçer, sonraki notlar da okunur' {
    $history = New-History @(@{ c = 1; notes = @('n1'); services = @('crm') }) @{ n1 = (New-NoteText 'n1' @((New-Stage @('crm') 'unsafe'))) } (New-StartNote)
    $live = @{ platform = $script:C[1]; auth = $script:C[1]; mdm = $script:C[1]; web = $script:C[1]; inventory = $script:C[1]; crm = $script:C[1] }
    foreach ($commit in @('unknown', $script:C[9])) {
        Assert-Equal 'safe' (Get-Analysis $history @('inventory') @{ inventory = $commit }).Rollback 'inventory satırı safe:'
        $live.platform = $commit
        Assert-Equal 'unsafe' (Get-Analysis $history @('platform') $live).Rollback 'platform satırı unsafe:'
    }
    $live.platform = $script:C[1]; $live.crm = 'unknown'
    $crm = Get-Analysis $history @('crm') $live
    Assert-Equal 'unsafe' $crm.Rollback 'bitişten sonraki not:'
    Assert-Equal 'baslangic,n1' (@($crm.Notes | ForEach-Object { $_.Id }) -join ',')
    $hcm = Get-Analysis $history @('hcm')
    Assert-Equal 'unsafe' $hcm.Rollback 'satırı olmayan servis:'
    Assert-Equal 'unsafe' (Get-Analysis (New-History) @('inventory')).Rollback 'başlangıç notu yok:'
    Assert-Equal 'safe' (Get-Analysis (New-History) @('hcm') @{ hcm = $script:C[0] }).Rollback 'bitiş commit''indeki servis:'
}

function Get-StartErrors {
    param([scriptblock]$Edit = { }, [string]$CheckMerge = $script:C[0])
    $note = Read-ReleaseNote 'baslangic' (New-StartNote $Edit) (Read-ServiceCatalog)
    if ($note.Valid) { Test-StartNoteRecord $note "login`tperson`trole`thigh`nsahip`tK1`tCEO`tevet`nbir-a`tK2`tg`tevet`nbir-b`tK2`tg`tevet`nuc`tK3`tg`tevet`nbes`tK5`tg`thayır`n" $CheckMerge }
    return ($note.Errors -join '|')
}

Test 'AC-63 başlangıç notu: bitiş commit''i, canlı commit yasağı, iki ayrı kişi' {
    Assert-Equal '' (Get-StartErrors)
    Assert-Equal '' (Get-StartErrors { param($n) $n.author = 'sahip'; $n.approver = 'bir-a' }) 'sahip yazdı, başka yetkili onayladı:'
    Assert-True ((Get-StartErrors { } $script:C[1]).Contains('endCommit')) 'yanlış bitiş commit''i'
    Assert-True ((Get-StartErrors { param($n) $n.endCommit = $script:C[1] }).Contains('endCommit')) 'kaydırılmış bitiş commit''i'
    Assert-True ((Get-StartErrors { param($n) $n.liveCommit = $script:C[2] }).Contains('liveCommit')) 'canlı commit alanı'
    Assert-True ((Get-StartErrors { param($n) $n.author = 'bir-a'; $n.approver = 'bir-b' }).Contains('aynı kişi')) 'aynı kişinin ikinci hesabı'
    Assert-True ((Get-StartErrors { param($n) $n.approver = 'bes' }).Contains('yüksek risk')) 'yüksek risk yetkilisi olmayan'
    Assert-True ((Get-StartErrors { param($n) $n.approver = 'yabanci' }).Contains('yüksek risk')) 'listede olmayan'
}

Test 'AC-63 bitiş commit''i, denetimi main''e getiren birleştirmedir; bir sonraki birleştirme değildir' {
    $repository = New-TestRepository
    $merge = Save-Merge $repository { param($r) Write-TestFile "$r\scripts\release\Test-ReleaseNotes.ps1" 'x'; [void](Save-Commit $r 'ara') }
    $next = Save-Merge $repository { param($r) Write-TestFile "$r\frontend\Diten.Web\a.cs" 'x' }
    Assert-Equal $merge (Get-NoteCheckMerge $repository 'HEAD')
    $problems = Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$script:NotePath\baslangic.json" (New-StartNote { param($n) $n.endCommit = $next }) }
    Assert-True (($problems -join '|').Contains('endCommit')) 'kaydırılmış commit kabul edildi'
    Assert-Equal '' ((Get-PullRequestProblems $repository { param($r) Write-TestFile "$r\$script:NotePath\baslangic.json" (New-StartNote { param($n) $n.endCommit = $merge }) }) -join '|')
}

Test 'AC-65 başlangıç notunun ilk aşaması yalnız deneme servisidir; kayıt bağı ve onay zorunludur' {
    foreach ($case in @(
            @{ n = 'kayıt bağı yok'; e = { param($n) $n.trialRecord = '' }; m = 'trialRecord' }, @{ n = 'yazan kendi onaylar'; e = { param($n) $n.approver = 'K3' }; m = 'aynı kişi' }
            @{ n = 'deneme ikinci aşamada'; e = { param($n) $n.stages = @($n.stages[3], $n.stages[0], $n.stages[1], $n.stages[2]) }; m = 'ilk aşama' }, @{ n = 'ilk aşamada başka servis'; e = { param($n) $n.stages[0].services = @('inventory', 'hcm'); $n.services.hcm = 'safe' }; m = 'ilk aşama' }
            @{ n = 'onay satırı yok'; e = { param($n) $n.Remove('approver') }; m = 'approver' }, @{ n = 'ilk aşama bağlı'; e = { param($n) $n.stages[0].interimOk = $false }; m = 'ilk aşama' })) {
        $errors = Get-StartErrors $case.e
        Assert-True ($errors.Contains($case.m)) "$($case.n): <$errors>"
    }
}

Test 'AC-66 MDM ile Web, Platform ile Auth aynı aşamadadır' {
    Assert-True ((Get-StartErrors { param($n) $n.stages[2].services = @('mdm'); $n.stages[3].services = @('crm', 'web') }).Contains('mdm ile web')) 'mdm ve web ayrı'
    Assert-True ((Get-StartErrors { param($n) $n.stages[1].services = @('platform'); $n.stages[3].services = @('crm', 'auth') }).Contains('platform ile auth')) 'platform ve auth ayrı'
}

Test 'AC-66 ara durumu uygun olmayan aşamada yayın bitemez; sonraki aşamayla tek geçiş yazılır' {
    $history = New-History @() @{} (New-StartNote { param($n) $n.stages[2].interimOk = $false })
    $live = @{ inventory = $script:C[0]; platform = $script:C[0]; auth = $script:C[0] }
    $alone = Get-Analysis $history @('mdm', 'web') $live
    Assert-Equal 'INTERIM_STATE_NOT_OK' (Get-Codes $alone)
    Assert-True ($alone.Problems[0].Message.Contains('crm'))
    $both = Get-Analysis $history @('mdm', 'web', 'crm') $live
    Assert-Equal '' (Get-Codes $both)
    Assert-Equal 'mdm+web=False|crm=True' (@($both.Stages | ForEach-Object { "$($_.services -join '+')=$($_.interimOk)" }) -join '|')
    $steps = Get-PlanSteps ([ordered]@{ services = @(); backupMode = 'offline'; rollback = 'safe'; stages = $both.Stages })
    Assert-True (@($steps | Where-Object { $_ -match 'tek geçiştir' }).Count -eq 1) 'tek geçiş yazılmadı'
}

# ---------------------------------------------------------------- AC-51 ve AC-11 plan üzerinde

Test 'AC-51 notun istediği ayar sunucuda yoksa plan adını yazar ve durur; bulunan değer hiçbir yere yazılmaz' {
    $server = New-TestServer
    $note = New-NoteText 'n1' @((New-Stage @('crm'))) @([ordered]@{ service = 'crm'; name = 'Ornek:YeniAyar' }, [ordered]@{ service = 'mdm'; name = 'Kapsam:Disi' })
    $server.SettingsObject.services.crm.liveCommit = $script:C[0]; Save-TestSettings $server
    $package = New-TestPackage $server -Commit $script:C[1] -History (New-History @(@{ c = 1; notes = @('n1'); services = @('crm') }) @{ n1 = $note })
    Assert-Stops 'SETTING_MISSING' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') } 'Ornek:YeniAyar'
    foreach ($root in @("$($server.Root)\ayarlar\crm", "$($server.Root)\canli\crm")) { Write-TestFile "$root\web.config" '<configuration><environmentVariables><environmentVariable name="Ornek__YeniAyar" value="mavi-kelebek-42" /></environmentVariables></configuration>' }
    $result = New-ReleasePlanCore (New-TestContext $server) $package @('crm')
    Assert-Equal 'safe' $result.Plan.rollback
    $everything = (Read-Text $result.Path) + (Read-Text "$($server.Root)\durum\yayin-gunlugu.jsonl") + ((Format-ReleasePlan $result.Plan) -join "`n")
    Assert-True (-not $everything.Contains('mavi-kelebek-42')) 'ayarın değeri yazıldı'
}

Test 'AC-11 çalışan sürümden eski numaralı paketle plan çıkmaz' {
    $server = New-TestServer
    $context = New-TestContext $server
    Write-ReleaseJournal $context 'x' 'Succeeded' 'bitis' -Data @{ versions = @{ crm = @{ path = "$($server.Root)\canli\crm"; commit = $script:C[2]; releaseId = 'x'; runNumber = 101 } } }
    Assert-Stops 'PACKAGE_OLDER' { New-ReleasePlanCore $context (New-TestPackage $server -RunNumber 100) @('crm') }
    [void](New-ReleasePlanCore $context (New-TestPackage $server -RunNumber 101) @('crm'))
    $server.Sites['Ornek-crm'].path = "$($server.Root)\canli\elle"; [void][IO.Directory]::CreateDirectory("$($server.Root)\canli\elle")
    Assert-Equal 101 (Get-LiveVersion $context (Read-ReleaseJournal $context) 'crm' "$($server.Root)\canli\elle").RunNumber 'elle değiştirilmiş sitede numara unutulmaz:'
}

Test 'AC-11 koşu numarası büyük ama commit''i eski paketle plan çıkmaz' {
    $server = New-TestServer; $context = New-TestContext $server
    $history = @{ historyStart = ('b' * 40); history = @(@{ commit = ('a' * 40); notes = @(); services = @(); noteRequired = $false }); notes = @(); startNote = $null }
    $package = New-TestPackage $server -RunNumber 102 -History $history
    foreach ($row in @(@{ commit = ('d' * 40); older = $true }, @{ commit = ('a' * 40); older = $false }, @{ commit = ('b' * 40); older = $false })) {
        Write-ReleaseJournal $context 'x' 'Succeeded' 'bitis' -Data @{ versions = @{ crm = @{ path = "$($server.Root)\canli\crm"; commit = $row.commit; releaseId = 'x'; runNumber = 101 } } }
        if ($row.older) { Assert-Stops 'PACKAGE_OLDER' { New-ReleasePlanCore $context $package @('crm') } 'geçmişinde yok' } else { [void](New-ReleasePlanCore $context $package @('crm')) }
    }
}

# ---------------------------------------------------------------- geçmiş üretimi

Test 'GEÇMİŞ paket, denetim birleştirmesinden bu yana her birleştirmeyi notu ve servisiyle taşır' {
    $repository = New-TestRepository
    $start = Save-Merge $repository { param($r) Write-TestFile "$r\scripts\release\Test-ReleaseNotes.ps1" 'x' }
    $one = Save-Merge $repository { param($r) Write-TestFile "$r\services\Diten.CrmService\src\Diten.CrmService.Domain\a.cs" 'x'; Write-TestFile "$r\$script:NotePath\crm-1.json" (New-NoteText 'crm-1' @((New-Stage @('crm') 'unsafe' @('Türkçe adım: ığüşöç')))) }
    $two = Save-Merge $repository { param($r) Write-TestFile "$r\services\Diten.Building.Blocks\Ortak\a.cs" 'x' }
    $three = Save-Merge $repository { param($r) Write-TestFile "$r\docs\a.md" 'x' }
    $four = Save-Merge $repository { param($r) Write-TestFile "$r\scripts\golive\a.js" 'x' }
    $found = Get-ReleaseHistory $repository $four (Read-ServiceCatalog)
    Assert-Equal $start $found.historyStart
    Assert-Equal "$one,$two,$three,$four" (@($found.history | ForEach-Object { $_.commit }) -join ',')
    Assert-Equal 'crm-1:crm:False' "$($found.history[0].notes -join ','):$($found.history[0].services -join ','):$($found.history[0].missingNote)"
    Assert-Equal 'platform,crm:True' "$($found.history[1].services -join ','):$($found.history[1].missingNote)" 'ortak kütüphane kullanan servisler:'
    Assert-Equal ':False' "$($found.history[2].services -join ','):$($found.history[2].missingNote)"
    Assert-Equal "$((Read-ServiceCatalog).services.Count):True" "$($found.history[3].services.Count):$($found.history[3].missingNote)" 'servisi belli olmayan:'
    Assert-True $found.notes[0].text.Contains('ığüşöç') 'not metni bozuldu'
}

# ---------------------------------------------------------------- AC-9

Test 'AC-9 üç denetim yeşil olmalı; append-only koştuysa yeşil olmalı; tutmazsa önceki commit seçilir' {
    $run = { param($Name, $Conclusion = 'success', $App = 'github-actions', $Status = 'completed') [pscustomobject]@{ name = $Name; status = $Status; conclusion = $Conclusion; app = [pscustomobject]@{ slug = $App } } }
    $three = @((& $run 'phase1'), (& $run 'service-tests result'), (& $run 'web-js-tests'))
    Assert-True (Test-CommitChecks $three) 'append-only koşmadıysa engel değildir'
    Assert-True (Test-CommitChecks ($three + (& $run 'append-only')))
    Assert-True (-not (Test-CommitChecks ($three + (& $run 'append-only' 'failure')))) 'kırmızı append-only'
    foreach ($name in 'phase1', 'service-tests result', 'web-js-tests') {
        $rest = @($three | Where-Object { $_.name -ne $name })
        Assert-True (-not (Test-CommitChecks $rest)) "$name yok"
        Assert-True (-not (Test-CommitChecks ($rest + (& $run $name 'failure')))) "$name kırmızı"
        Assert-True (-not (Test-CommitChecks ($rest + (& $run $name $null 'github-actions' 'in_progress')))) "$name sürüyor"
        Assert-True (-not (Test-CommitChecks ($rest + (& $run $name 'success' 'baska-uygulama')))) "$name başka uygulamadan"
    }
    $answers = @{ a = @($three[0], $three[1]); b = $three; c = $three }
    Assert-Equal 'b' (Select-ReleaseCommit @('a', 'b', 'c') { param($Commit) $answers[$Commit] })
    Assert-Stops 'NO_GREEN_COMMIT' { Select-ReleaseCommit @('a') { param($Commit) $answers[$Commit] } }
}

# ---------------------------------------------------------------- AC-10 / AC-13 paketin çekilmesi

function New-Hub {
    # Sahte GitHub ve sahte doğrulama aracı: gerçek indirme ve gerçek çağrı yolu ölçülür.
    param($Server, [string]$Package, $Certificate = @{})
    $hub = New-TestFolder
    $signed = Join-Path $hub 'yayin-paketi.zip'
    New-SignedPackage $Package $signed
    Write-TestFile "$hub\yayin-paketi.imza.jsonl" 'imza'
    New-ZipFromFolder $hub "$hub\artifact.zip" @('yayin-paketi.zip', 'yayin-paketi.imza.jsonl')
    $repository = 'https://github.com/ornek/depo'
    $fields = @{ sourceRepositoryURI = $repository; buildSignerURI = "$repository/.github/workflows/release-package.yml@refs/heads/main"; sourceRepositoryRef = 'refs/heads/main' }
    foreach ($name in $Certificate.Keys) { $fields[$name] = $Certificate[$name] }
    $digest = if ($fields.ContainsKey('digest')) { $fields.digest } else { Get-FileSha256 $signed }
    Write-TestFile "$hub\gh.json" (ConvertTo-Json @(@{ verificationResult = @{ signature = @{ certificate = $fields }; statement = @{ subject = @(@{ name = 'yayin-paketi.zip'; digest = @{ sha256 = $digest } }) } } }) -Depth 9)
    Write-TestFile "$hub\gh.cmd" "@echo off`r`necho %* > `"$hub\gh-cagri.txt`"`r`nif exist `"$hub\gh-red.txt`" (type `"$hub\gh.json`" & exit /b 1)`r`ntype `"$hub\gh.json`"`r`n"
    $api = '/repos/ornek/depo/actions'
    Write-TestFile "$hub\calisma.json" '{ "workflow_runs": [ { "id": 7, "run_number": 99, "conclusion": "success", "head_branch": "main" }, { "id": 8, "run_number": 100, "conclusion": "success", "head_branch": "main" } ] }'
    Write-TestFile "$hub\urun.json" '{ "artifacts": [ { "id": 5, "name": "yayin-paketi", "expired": false, "size_in_bytes": 1000 } ] }'
    Write-TestFile "$hub\rota.txt" "$api/workflows/release-package.yml/runs|200|calisma.json`n$api/runs/8/artifacts|200|urun.json`n$api/artifacts/5/zip|302|/depolama/x`n/depolama/x|200|artifact.zip`n"
    $port = Get-FreePort
    [void](Start-TestProcess (Get-FakeSiteExe) "hub $port `"$hub`"")
    Wait-Port $port
    $Server.SettingsObject.paths.gh = "$hub\gh.cmd"; Save-TestSettings $Server
    $context = New-TestContext $Server
    $context.GitHubApi = "http://127.0.0.1:$port"
    Set-ReleaseSecretCore $context 'paket-belirteci' (ConvertTo-SecureString 'ornek-belirtec-degeri' -AsPlainText -Force)
    return @{ Context = $context; Folder = $hub; Port = $port }
}
function New-HubCase { param($Certificate = @{}) $server = New-TestServer; $package = New-TestPackage $server; $outside = Join-Path (New-TestFolder) 'p'; [IO.Directory]::Move($package, $outside); [Diten.Release.PathTools]::DeleteTree("$($server.Root)\durum\dogrulanan-paketler"); $hub = New-Hub $server $outside $Certificate; $hub.Server = $server; return $hub }

Test 'AC-10 imzalı paket iner, doğrulanır, açılır ve plana girer; belirteç yalnız GitHub adresine gider' {
    $hub = New-HubCase
    $folder = Get-ReleasePackageCore $hub.Context
    Assert-Equal '20270105-100-aaaaaaaaa' (Split-Path $folder -Leaf)
    Assert-Equal 1 @([IO.Directory]::GetDirectories("$($hub.Server.Root)\paketler")).Count 'geçici klasör kaldı:'
    [void](New-ReleasePlanCore $hub.Context $folder @('crm'))
    $call = Read-Text "$($hub.Folder)\gh-cagri.txt"
    foreach ($part in 'attestation verify', '--repo ornek/depo', '--signer-workflow ornek/depo/.github/workflows/release-package.yml', '--source-ref refs/heads/main') { Assert-True $call.Contains($part) "gh çağrısında yok: $part" }
    $requests = Read-Text "$($hub.Folder)\istekler.log"
    Assert-Equal 3 ([regex]::Matches($requests, '(?m)^/repos/\S+ yetkili').Count) $requests
    Assert-True ($requests -match '(?m)^/depolama/x yetkisiz') $requests
    # Aynı paket yeniden indirilebilir.
    Assert-Equal $folder (Get-ReleasePackageCore $hub.Context)
}

Test 'AC-10 başka deponun, akışın, dalın ya da baytı değişmiş paketin imzası açılmadan reddedilir' {
    $repository = 'https://github.com/ornek/depo'
    foreach ($case in @(@{ sourceRepositoryURI = 'https://github.com/yabanci/depo' }, @{ buildSignerURI = "$repository/.github/workflows/baska.yml@refs/heads/main" }, @{ sourceRepositoryRef = 'refs/heads/deneme' }, @{ digest = 'f' * 64 })) {
        $hub = New-HubCase $case
        Assert-Stops 'PACKAGE_SIGNATURE_INVALID' { Get-ReleasePackageCore $hub.Context }
        Assert-Equal 0 @([IO.Directory]::GetFileSystemEntries("$($hub.Server.Root)\paketler")).Count 'paket açılmış:'
        Stop-TestProcesses
    }
    $hub = New-HubCase
    Write-TestFile "$($hub.Folder)\gh-red.txt" 'x'
    Assert-Stops 'PACKAGE_SIGNATURE_INVALID' { Get-ReleasePackageCore $hub.Context }
    $hub.Context.Settings.paths.gh = "$($hub.Folder)\yok.exe"
    Assert-Stops 'PACKAGE_SIGNATURE_INVALID' { Get-ReleasePackageCore $hub.Context }
}

Test 'AC-10 imzası bu sunucuda doğrulanmamış ya da sonradan değiştirilmiş paketle plan çıkmaz' {
    $server = New-TestServer
    $package = New-TestPackage $server
    $manifest = Join-Path $package 'yayin-bildirimi.json'
    Write-TestFile $manifest ((Read-Text $manifest) + ' ')
    Assert-Stops 'PACKAGE_NOT_VERIFIED' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') }
    [Diten.Release.PathTools]::DeleteTree("$($server.Root)\durum\dogrulanan-paketler")
    Assert-Stops 'PACKAGE_NOT_VERIFIED' { New-ReleasePlanCore (New-TestContext $server) $package @('crm') }
}

Test 'AC-13 belirteç yok ya da reddedilmiş, GitHub kapalı, dosya yarım: PACKAGE_SOURCE_UNAVAILABLE ve hiçbir şey değişmez' {
    $hub = New-HubCase
    [void](Get-ReleasePackageCore $hub.Context)
    $before = Get-FolderSnapshot $hub.Server.Root @('durum\yayin.kilit')
    $check = { param($Name, $Context) Assert-Stops 'PACKAGE_SOURCE_UNAVAILABLE' { Get-ReleasePackageCore $Context }; Assert-Equal $before (Get-FolderSnapshot $hub.Server.Root @('durum\yayin.kilit')) "$Name sunucu değişti:" }
    $routes = Read-Text "$($hub.Folder)\rota.txt"
    foreach ($status in 401, 403, 404, 500) { Write-TestFile "$($hub.Folder)\rota.txt" $routes.Replace('|200|calisma.json', "|$status|calisma.json"); & $check "$status" $hub.Context }
    Assert-Equal 2 @($hub.Server.Calls | Where-Object { $_ -like 'wait *' }).Count 'yalnız 5xx yeniden denenir:'
    Write-TestFile "$($hub.Folder)\rota.txt" $routes.Replace('|200|artifact.zip', '|yarim|artifact.zip'); & $check 'yarım dosya' $hub.Context
    Write-TestFile "$($hub.Folder)\rota.txt" $routes
    $closed = $hub.Context.Clone(); $closed.GitHubApi = "http://127.0.0.1:$(Get-FreePort)"; & $check 'kapalı' $closed
    $slow = $hub.Context.Clone(); $slow.HttpTimeoutSeconds = 1; Write-TestFile "$($hub.Folder)\rota.txt" $routes.Replace('|200|calisma.json', '|yavas|calisma.json'); & $check 'yavaş' $slow
    $secret = "$($hub.Server.Root)\gizli\paket-belirteci.gizli"; [IO.File]::Delete($secret)
    $before = Get-FolderSnapshot $hub.Server.Root @('durum\yayin.kilit')
    & $check 'belirteç yok' $hub.Context
}

Test 'AC-6 kaydedilen gizli değer dosyada açık durmaz, okununca maskelenir' {
    $server = New-TestServer
    $context = New-TestContext $server
    Set-ReleaseSecretCore $context 'deneme' (ConvertTo-SecureString 'kirmizi-balon-77' -AsPlainText -Force)
    Assert-True (-not [Text.Encoding]::UTF8.GetString([IO.File]::ReadAllBytes("$($server.Root)\gizli\deneme.gizli")).Contains('kirmizi-balon-77')) 'değer açık yazıldı'
    Assert-Equal 'kirmizi-balon-77' (Get-ReleaseSecret $context 'deneme')
    Assert-Equal 'x *** y' (Protect-Text 'x kirmizi-balon-77 y')
    Assert-True ($null -eq (Get-ReleaseSecret $context 'yok'))
}

Test 'KODLAMA büyük-küçük harf karşılaştırması Türkçe Windows''ta da tutar' {
    $before = [Threading.Thread]::CurrentThread.CurrentCulture
    try {
        [Threading.Thread]::CurrentThread.CurrentCulture = 'tr-TR'
        Assert-True (Test-Match 'services/x/src/A.API/b' '\.api/')
        Assert-Equal 'APIKEY=***' (Protect-Text 'APIKEY=abcdef')
        Assert-Equal 'SİFRE=***' (Protect-Text 'SİFRE=abcdef')
    }
    finally { [Threading.Thread]::CurrentThread.CurrentCulture = $before }
}

Test 'GİZLİ değer herkese açık klasöre yazılmaz; yazma yarıda kesilirse eski değer kalır' {
    $server = New-TestServer; $context = New-TestContext $server; $folder = "$($server.Root)\gizli"
    Set-ReleaseSecretCore $context 'deneme' (ConvertTo-SecureString 'birinci-deger' -AsPlainText -Force)
    # Yeni değer yerine geçemiyor (dosya açık): eski değer okunur kalmalı.
    $held = [IO.File]::Open("$folder\deneme.gizli", 'Open', 'Read', 'Read')
    try { Assert-Stops 'UNEXPECTED_ERROR' { Set-ReleaseSecretCore $context 'deneme' (ConvertTo-SecureString 'ikinci-deger' -AsPlainText -Force) } } finally { $held.Dispose() }
    Assert-Equal 'birinci-deger' (Get-ReleaseSecret $context 'deneme')
    # Yeni değer hiç yazılamıyor: eskisine dokunulmamış olmalı.
    [IO.File]::Delete("$folder\deneme.gizli.yarim"); [void][IO.Directory]::CreateDirectory("$folder\deneme.gizli.yarim")
    Assert-Stops 'UNEXPECTED_ERROR' { Set-ReleaseSecretCore $context 'deneme' (ConvertTo-SecureString 'ikinci-deger' -AsPlainText -Force) }
    [IO.Directory]::Delete("$folder\deneme.gizli.yarim"); Assert-Equal 'birinci-deger' (Get-ReleaseSecret $context 'deneme')
    Set-ReleaseSecretCore $context 'deneme' (ConvertTo-SecureString 'ikinci-deger' -AsPlainText -Force)
    Assert-Equal 'ikinci-deger' (Get-ReleaseSecret $context 'deneme'); Assert-Equal 'deneme.gizli' (@(Get-RelativeFiles $folder) -join ',')
    & icacls $folder /grant '*S-1-5-32-545:(OI)(CI)RX' | Out-Null
    Assert-Stops 'SECRETS_FOLDER_OPEN' { Set-ReleaseSecretCore $context 'baska' (ConvertTo-SecureString 'ucuncu-deger' -AsPlainText -Force) }
    Assert-True (-not (Test-Path "$folder\baska.gizli"))
}
