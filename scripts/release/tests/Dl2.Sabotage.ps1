foreach ($name in @('phase1', 'service-tests result', 'web-js-tests')) { Sabotage "AC-9 $name okunmaz" 'AC-9' 'lib\Fetch.ps1' "@('phase1', 'service-tests result', 'web-js-tests')" ("@(" + ((@('phase1', 'service-tests result', 'web-js-tests') | Where-Object { $_ -ne $name } | ForEach-Object { "'$_'" }) -join ', ') + ')') }
Sabotage 'AC-9 kırmızı append-only yok sayılır' 'AC-9' 'lib\Fetch.ps1' "`$script:OptionalChecks = @('append-only')" "`$script:OptionalChecks = @()"
Sabotage 'AC-10 depo koşulu kalkar' 'AC-10 başka' 'lib\Fetch.ps1' "if ((Get-Field `$certificate 'sourceRepositoryURI') -cne `"https://github.com/`$repository`") { continue }" ''
Sabotage 'AC-10 akış koşulu kalkar' 'AC-10 başka' 'lib\Fetch.ps1' "if ((Get-Field `$certificate 'buildSignerURI') -cne `"https://github.com/`$repository/`$(`$script:PackageWorkflow)@`$(`$script:PackageBranch)`") { continue }" ''
Sabotage 'AC-10 dal koşulu kalkar' 'AC-10 başka' 'lib\Fetch.ps1' "if ((Get-Field `$certificate 'sourceRepositoryRef') -cne `$script:PackageBranch) { continue }" ''
Sabotage 'AC-10 özet koşulu kalkar' 'AC-10 başka' 'lib\Fetch.ps1' "if (@(`$subjects | Where-Object { (Get-Field (Get-Field `$_ 'digest') 'sha256') -ceq `$digest }).Count -eq 0) { continue }" ''
Sabotage 'AC-10 aracın reddi okunmaz' 'AC-10 başka' 'lib\Fetch.ps1' 'if ($exit -ne 0) {' 'if ($false) {'
Sabotage 'AC-10 plan doğrulama kaydına bakmaz' 'AC-10 imzası' 'lib\Plan.ps1' 'Assert-PackageVerified $Context $PackageFolder' 'Read-ReleaseManifest $PackageFolder'
Sabotage 'AC-10 belirteç yönlendirilen adrese de gider' 'AC-10 imzalı' 'lib\Fetch.ps1' '$response = $null; $send = $false' '$response = $null'
Sabotage 'AC-11 numara karşılaştırması kalkar' 'AC-11' 'lib\Plan.ps1' 'if ([int]$manifest.runNumber -lt $item.Live.RunNumber)' 'if ($false)'
Sabotage 'AC-13 hata yutulup eldeki pakete geçilir' 'AC-13' 'lib\Fetch.ps1' '    $lock = Enter-ReleaseLock $Context
    try {
        $repository' '    $lock = Enter-ReleaseLock $Context
    trap { $lock.Dispose(); return @([IO.Directory]::GetDirectories($Context.Settings.paths.packages))[0] }
    try {
        $repository'
Sabotage 'AC-35 hatalı not atlanır' 'AC-35' 'lib\Notes.ps1' '                    $covered = $true
                    if (-not $touches) { continue }' '                    $covered = $true; continue'
foreach ($rule in @("'veri modeli (Domain)'     = '^services/[^/]+/src/[^/]+\.Domain/'", "'kalıcılık (Persistence)'  = '^services/[^/]+/src/[^/]+\.Persistence/'", "'Platform.Infrastructure'  = '^services/Diten\.Platform/src/Diten\.Platform\.Infrastructure/'", "'Building.Blocks'          = '^services/Diten\.Building\.Blocks/'", "'Platform.Common'          = '^services/Diten\.Platform\.Common/'", "'Platform.Contracts'       = '^services/Diten\.Platform\.Contracts/'", "'appsettings.json'         = '(^|/)appsettings\.json$'", "'ocelot.json'              = '(^|/)ocelot\.json$'", "'izin bildirimi'           = '^services/[^/]+/src/.*(ManifestProvider|Permissions|PermissionCatalog)\.cs$'", "'scripts/golive'           = '^scripts/golive/'", "'post-deploy-steps.md'     = '(^|/)post-deploy-steps\.md$'")) { Sabotage "AC-40 kural silinir: $(($rule -split "'")[1])" 'AC-40 not isteyen her yol' 'lib\Notes.ps1' $rule '' }
Sabotage 'AC-40 kural silinir: katalog yükleyici' 'AC-40 not isteyen her yol' 'lib\Notes.ps1' "(/BusinessReferenceDataCatalogLoad[^/]*\.cs`$)|" ''
foreach ($folder in 'Controllers', 'Contracts?', 'Models', 'Features', 'InternalAccess') { Sabotage "AC-40 sözleşme klasörü silinir: $folder" 'AC-40 sözleşme' 'lib\Notes.ps1' '(Controllers|Contracts?|Models|Features|InternalAccess)' ('(' + ((@('Controllers', 'Contracts?', 'Models', 'Features', 'InternalAccess') | Where-Object { $_ -ne $folder }) -join '|') + ')') }
Sabotage 'AC-40 silinen satır ekleme sayılır' 'AC-40 sözleşme' 'lib\Notes.ps1' 'if ($change.Removed -gt 0)' 'if ($false)'
Sabotage 'AC-40 yalnız ekleme yapan PR kırmızı olur' 'AC-40 sözleşme' 'lib\Notes.ps1' 'if ($change.Removed -gt 0)' 'if ($true)'
Sabotage 'AC-40 başka servisle birlikte ekleme görülmez' 'AC-40 sözleşme' 'lib\Notes.ps1' "`$_.Path.Split('/')[1] -ne `$own }).Count -gt 0)" "`$_.Path.Split('/')[1] -ne `$own }).Count -gt 99)"
Sabotage 'AC-47 çelişkide ilk not kazanır' 'AC-47 iki' 'lib\Notes.ps1' "            Add-Problem `$Problems 'STAGE_CONFLICT'" "            [void]`$sorted.Add(`$left[0]); `$left.RemoveAt(0); continue; Add-Problem `$Problems 'STAGE_CONFLICT'"
Sabotage 'AC-48 yalnız hedef sürümün notu okunur' 'AC-48 canlı' 'lib\Notes.ps1' 'for ($i = [Math]::Max($position[$service], 0); $i' 'for ($i = $history.Count - 1; $i'
Sabotage 'AC-48 notsuz değişiklik safe sayılır' 'AC-48 notsuz' 'lib\Notes.ps1' 'if ($entry.noteRequired -and $touches -and -not $covered)' 'if ($false)'
Sabotage 'AC-48 kapsam dışı aşama da hesaba katılır' 'AC-48 kapsam' 'lib\Notes.ps1' "[void]`$information.Add(`"Kapsam dışı aşama" "[void]`$reasons.Add(`"Kapsam dışı aşama"
Sabotage 'AC-49 aynı aşamadaki kapsam dışı servis yok sayılır' 'AC-49' 'lib\Notes.ps1' '        for ($k = 0; $k -le $last; $k++) {' '        for ($k = 0; $k -lt $last; $k++) {'
Sabotage 'AC-49 önceki aşamadaki yok sayılır' 'AC-49' 'lib\Notes.ps1' '        for ($k = 0; $k -le $last; $k++) {' '        for ($k = $last; $k -le $last; $k++) {'
Sabotage 'AC-49 bilinmeyen sürüm içeriyor sayılır' 'AC-49' 'lib\Notes.ps1' '$Scope -cnotcontains $other -and $position[$other] -lt $item.At)' '$Scope -cnotcontains $other -and $position[$other] -ge 0 -and $position[$other] -lt $item.At)'
Sabotage 'AC-51 eksik ayar uyarıya çevrilir' 'AC-51' 'lib\Notes.ps1' "Add-Problem `$Problems 'SETTING_MISSING'" "Write-Line"
Sabotage 'AC-51 bulunan değer plana yazılır' 'AC-51' 'lib\Notes.ps1' "            if (`$null -eq `$value -or `"`$value`" -eq '')" "            `$note.Id = `"`$(`$note.Id) `$value`"`n            if (`$null -eq `$value -or `"`$value`" -eq '')"
Sabotage 'AC-63 aynı kişinin ikinci hesabı onaylar' 'AC-63 başlangıç' 'lib\Notes.ps1' '$author.Person -ceq $approver.Person' '$raw.author -ceq $raw.approver'
Sabotage 'AC-63 yüksek risk yetkisi okunmaz' 'AC-63 başlangıç' 'lib\Notes.ps1' '-or -not $approver.High' ''
Sabotage 'AC-63 bilinmeyen commit safe sayılır' 'AC-63 bilinmeyen' 'lib\Notes.ps1' 'if ($null -eq $row) {' 'if ($null -eq $row) { continue }; if ($null -eq $row) {'
Sabotage 'AC-63 bir servisin satırı ötekine uygulanır' 'AC-63 bilinmeyen' 'lib\Notes.ps1' 'Get-Field $startNote.Raw.services $service }' "Get-Field `$startNote.Raw.services 'inventory' }"
Sabotage 'AC-63 bitiş commit''i denetlenmez' 'AC-63' 'lib\Notes.ps1' 'if (-not $CheckMerge -or $raw.endCommit -cne $CheckMerge)' 'if ($false)'
Sabotage 'AC-63 bitiş commit''i en yeni değişiklikten okunur' 'AC-63 bitiş' 'lib\Notes.ps1' "    return `$found[`$found.Count - 1]`n}`n`nfunction Get-NoteId" "    return `$Commit`n}`n`nfunction Get-NoteId"
Sabotage 'AC-63 tanınmayan alan kabul edilir' 'AC-63 başlangıç' 'lib\Notes.ps1' '[void]$Errors.Add("tanınmayan alan: $At$name")' ''
Sabotage 'AC-65 kayıt bağı aranmaz' 'AC-65' 'lib\Notes.ps1' "[void]`$Errors.Add('trialRecord: deneme kaydının bağı yok')" ''
Sabotage 'AC-65 yazan kendi sözünü onaylar' 'AC-65' 'lib\Notes.ps1' "[void]`$Note.Errors.Add('notu yazan ile onaylayan aynı kişi')" ''
Sabotage 'AC-65 ilk aşamaya bakılmaz' 'AC-65' 'lib\Notes.ps1' "[void]`$Errors.Add('ilk aşama yalnız deneme servisini içermeli (trialService)')" ''
Sabotage 'AC-65 eksik alan (onay satırı) aranmaz' 'AC-65' 'lib\Notes.ps1' '[void]$Errors.Add("eksik alan: $At$name")' ''
Sabotage 'AC-66 interimOk okunmaz' 'AC-66 ara' 'lib\Notes.ps1' 'for ($k = $last; -not $stages[$k].InterimOk; $k++)' 'for ($k = $last; $false; $k++)'
Sabotage 'AC-66 MDM ile Web ayrı aşamada olabilir' 'AC-66 MDM' 'lib\Notes.ps1' "@(@('mdm', 'web'), @('platform', 'auth'))" "@(, @('platform', 'auth'))"
Sabotage 'AC-66 Platform ile Auth ayrı aşamada olabilir' 'AC-66 MDM' 'lib\Notes.ps1' "@(@('mdm', 'web'), @('platform', 'auth'))" "@(, @('mdm', 'web'))"
Sabotage 'D-3 eski commit yalnız koşu numarasıyla ölçülür' 'AC-11 koşu' 'lib\Plan.ps1' 'elseif ($item.Live.RunNumber -gt 0 -and' 'elseif ($false -and'
Sabotage 'D-5 gizli klasörün izni sorulmaz' 'GİZLİ değer herkese' 'lib\Secrets.ps1' '    Assert-PrivateFolder $Context.Settings.paths.secrets' ''
Sabotage 'D-5 değer doğrudan yerine yazılır' 'GİZLİ değer herkese' 'lib\Secrets.ps1' '    [IO.File]::WriteAllBytes($part, $bytes)
' '    [IO.File]::Delete($path); [IO.File]::WriteAllBytes($part, $bytes)
'
Sabotage 'AC-40 uyarı kipinde denetimin kendi hatası kızartır' 'AC-40 denetim' 'Test-ReleaseNotes.ps1' 'if ($WarnOnly) { Write-Host "::warning::$text"; exit 0 }' ''
