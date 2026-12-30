$release = 'lib\Release.ps1'; $recovery = 'lib\Recovery.ps1'
Sabotage 'AC-25 müdahale kilidi yazılmaz' 'AC-25' $release "Write-ReleaseJournal `$context `$Run.ReleaseId 'NeedsOperator' 'mudahale'" "Write-ReleaseJournal `$context `$Run.ReleaseId 'Idle' 'mudahale'"
Sabotage 'AC-25 müdahalede her plan kabul edilir' 'AC-25' 'lib\Plan.ps1' "`$state -ceq 'NeedsOperator' -and `$Repair.Count -eq 0" '$false'
Sabotage 'AC-26 niyet satırı işlemden sonra yazılır' 'AC-26 unsafe' 'lib\Services.ps1' '    Write-ReleaseJournal $Run.Context $Run.ReleaseId $State $Step $Site ''niyet'' '''' $Data
    & $Body' '    & $Body
    Write-ReleaseJournal $Run.Context $Run.ReleaseId $State $Step $Site ''niyet'' '''' $Data'
Sabotage 'AC-26 araca veri tabanı yazması eklenir' 'AC-26 araç' 'lib\Mongo.cs' '"listCollections", "count" }' '"listCollections", "count", "insert" }'
Sabotage 'AC-26 başlamış unsafe geri çevrilir' 'AC-26 unsafe' $recovery "`$_.step -ceq 'baslat' -and `$_.kind -ceq 'niyet'" '$false'
Sabotage 'AC-26 kapanan havuz açılışta kendiliğinden başlar' 'IIS' 'lib\Sites.ps1' '$pool.AutoStart = $false' '$pool.AutoStart = $true'
Sabotage 'AC-52 aracın özeti karşılaştırılmaz' 'AC-52' $recovery '(Get-ToolSha256 $Root) -cne $Settings.toolSha256' '$false'
Sabotage 'AC-52 klasöre yazma izni görülmez' 'AC-52' $recovery "return 'Yayın hesabı araç klasörüne yazabiliyor.'" ''
Sabotage 'AC-52 dosyaya yazma izni görülmez' 'AC-52' $recovery 'return "Yayın hesabı araç dosyasını değiştirebiliyor: $name"' ''
Sabotage 'AC-52 uyuşmazlık Resume-Release''i de durdurur' 'AC-52' $recovery '$extra = @(Get-ToolWarning $Context)' 'Assert-ToolVerified $Context; $extra = @()'
Sabotage 'AC-57 süre dolunca onay gelmiş sayılır' 'AC-57' $recovery "if ((& `$context.Now) -ge `$until) { Stop-Release" "if ((& `$context.Now) -ge `$until) { `$Run.State = 'Switching'; return; Stop-Release"
Sabotage 'AC-59 bitiş yoklaması da atlanır' 'AC-59 onarılan' $release @('if ((Wait-ServiceHealthy $context $name $Run.Deadline) -eq $false) { Assert-TimeLeft $Run; Stop-Release ''SERVICE_UNHEALTHY'' "Yeni', 'if ((Wait-ServiceHealthy $context $name $Run.Deadline) -eq $false) { Assert-TimeLeft $Run; Stop-Release ''SERVICE_UNHEALTHY'' "Son') @('if ($false) { Stop-Release ''SERVICE_UNHEALTHY'' "Yeni', 'if ($false) { Stop-Release ''SERVICE_UNHEALTHY'' "Son')
Sabotage 'AC-59 seçilmeyen sağlıksız servis de kabul edilir' 'AC-59 onarım:' 'lib\Plan.ps1' "Add-Problem `$problems 'SERVICE_UNHEALTHY'" 'Write-Verbose'
Sabotage 'AC-59 knownDown servis yine atlanır' 'AC-59 onarım:' 'lib\Plan.ps1' '$Repair -ccontains $item.Name) { $item.Skip = $null }' '$false) { $item.Skip = $null }'
Sabotage 'AC-59 müdahalede onarım dışı planın adımı da kaydedilir' 'AC-59 müdahalede' $release "if (-not `$hold -or @(Get-List `$plan 'repair').Count -gt 0)" 'if ($true)'
Sabotage 'AC-59 onarımı grup dışı hesap ister' 'AC-59 onarım:' 'lib\Plan.ps1' 'if ($Repair -and -not $Context.Operator)' 'if ($false)'
Sabotage 'AC-60 yoklama sonucu okunmaz' 'AC-60' $recovery 'if ($sick.Count -gt 0)' 'if ($false)'
Sabotage 'AC-60 onay sorulmadan açılır' 'AC-25' $recovery 'if (-not $Approved)' 'if ($false)'
Sabotage 'AC-60 onarım yayını dış girişi açar' 'AC-25' $release '        if (-not $Run.Record.hold) { Open-ExternalEntry $Run }
    }
    catch { return (Resolve-RunFailure' '        Open-ExternalEntry $Run
    }
    catch { return (Resolve-RunFailure'
Sabotage 'AC-67 ikinci onay sorulmaz' 'AC-67' $recovery 'if ($Confirmed) { return }' 'return'
Sabotage 'AC-67 beklenen kesinti yazılmaz' 'AC-67' $recovery "Beklenen kesinti: `$(if (`$null -eq `$minutes) { 'ölçülmedi' } else { `"`$minutes dakika`" }). " ''
Sabotage 'AC-26 kapalı kalan otomatik başlatma açılmaz' 'AC-26 araç kapsam' $release ' -or (-not $site.autoStart -and $stopped -ccontains $name)' ''
Sabotage 'AC-26 kişinin kapattığı otomatik başlatma da açılır' 'AC-26 araç kapsam' $release ' -and $stopped -ccontains $name' ''
Sabotage 'AC-26 toparlanma yenilenen sağlığı okumaz' 'AC-26 site' $release '-ceq ''saglik''' '-ceq ''yok'''
Sabotage 'GÖREV yarım yayını toparlamaz' 'GÖREV sunucu' 'lib\Requests.ps1' 'if (Test-ResumeNeeded $context)' 'if ($false)'
Sabotage 'GÖREV hatırlatmayı her koşuda gönderir' 'GÖREV sunucu' 'lib\Requests.ps1' 'if (Test-ResumeNeeded $context)' 'if ($true)'
Sabotage 'GÖREV açılıştan sonra hatırlatmaz' 'GÖREV sunucu' 'lib\Requests.ps1' 'if ($seen -ge (& $Context.ServerStart))' 'if ($true)'
Sabotage 'GÖREV süren komutu hata sayar' 'GÖREV sunucu' 'lib\Requests.ps1' 'if ((Get-ErrorCode $_) -cne ''RELEASE_ALREADY_RUNNING'')' 'if ($true)'
Sabotage 'GÖREV bozuk ayarı kimseye söylemez' 'GÖREV ayar' 'lib\Requests.ps1' '& $report ''Yayın görevi çalışamadı'' $_; return 1' 'return 1'
Sabotage 'KILAVUZ görevin sınırı yedek aracınınkinden kısa' 'KILAVUZ' 'lib\Backup.ps1' '$script:MongoToolMinutes = 180' '$script:MongoToolMinutes = 1800'
Sabotage 'KILAVUZ yeni kod tabloya yazılmaz' 'KILAVUZ' 'lib\Secrets.ps1' "Stop-Release 'FOLDER_OPEN'" "Stop-Release 'FOLDER_WIDE'"
