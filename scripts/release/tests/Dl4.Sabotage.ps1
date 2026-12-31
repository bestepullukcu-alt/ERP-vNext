$release = 'lib\Release.ps1'
Sabotage 'AC-22 site çevrilmeden başarı yazılır' 'AC-22 gerçek' $release "Invoke-Step `$Run 'cevir' `$name { & `$context.Sites.SetPath `$Service.site `$Service.to }" ''
Sabotage 'AC-22 ayar kopyası atlanır' 'AC-22 gerçek' $release 'if (Test-Path -LiteralPath $source) { [IO.File]::Copy($source, (Join-Path $target $name)) }' ''
Sabotage 'AC-22 paketteki sunucu dosyası denetlenmez' 'AC-22 pakette' $release "(Test-PackageExcluded `$entry.FullName) -or `$entry.FullName -match '[:]' -or " ''
Sabotage 'AC-22 klasör dışına çıkan ad denetlenmez' 'AC-22 pakette' $release ' -or -not [Diten.Release.PathTools]::IsSameOrInside([IO.Path]::GetFullPath($path), $target)' ''
Sabotage 'AC-23 yalnız bozuk site döndürülür' 'AC-23 safe' $release '$services = @(Get-RunServices $Run); [Array]::Reverse($services)' '$services = @(Get-RunServices $Run | Select-Object -Last 1)'
Sabotage 'AC-23 yoklama sonucu okunmaz' 'AC-23 safe' 'lib\Services.ps1' 'if ((Test-ServiceHealth $Context $item).healthy)' 'if ($true)'
Sabotage 'AC-23 tek doğru yanıt yeter' 'AC-23 üç' 'lib\Services.ps1' '$script:HealthInARow = 3' '$script:HealthInARow = 1'
Sabotage 'AC-23 dönülen eski sürüm yoklanmaz' 'AC-23 safe' $release "{ if ((Wait-ServiceHealthy `$context `$name) -eq `$false) { Stop-Release 'SERVICE_UNHEALTHY' `"Eski" "{ if (`$false) { Stop-Release 'SERVICE_UNHEALTHY' `"Eski"
Sabotage 'AC-24 hazır yolu varken yaşıyor yolu kullanılır' 'AC-24' 'lib\Catalog.ps1' 'if ($Service.readyPath) {' 'if ($Service.readyPath -and -not $Service.livePath) {'
Sabotage 'AC-24 none sağlıklı yazılır' 'AC-24' $release "if (`$kind -ceq 'none')" 'if ($false)'
Sabotage 'AC-27 dönüş güvenliği okunmaz' 'AC-27 başlamış' $release "`$Run.Record.rollback -cne 'safe' -and `$Run.Started" '$false'
Sabotage 'AC-27 bildirim gönderilmez' 'AC-27 başlamış' $release "Send-ReleaseNotice `$context `$Run.ReleaseId 'müdahale gerekiyor' `$lines 'Dış giriş kapalı." "`$null = @(`$lines) + 'Dış giriş kapalı."
Sabotage 'AC-27 Undo-Release unsafe yayını da geri alır' 'AC-27 başarılı' $release "if (-not (Get-Field `$last[0].data 'undoable'))" 'if ($false)'
Sabotage 'AC-30 durdurma dosyası yayında okunmaz' 'AC-30' $release '        Assert-NotStopped $Context
        Assert-ToolVerified $Context
        $plan = Read-ReleasePlan' '        Assert-ToolVerified $Context
        $plan = Read-ReleasePlan'
Sabotage 'AC-30 dosya her adımda çıkış sayılır' 'AC-30' $release '    Assert-TimeLeft $Run
    Invoke-Step $Run ''durdur''' '    Assert-NotStopped $context
    Invoke-Step $Run ''durdur'''
Sabotage 'AC-34 kapı yalnız uyarıya çevrilir' 'AC-34' $release "Stop-Release 'MANUAL_STEP_PENDING' (" "Write-Line ("
Sabotage 'AC-45 plan özeti karşılaştırılmaz' 'AC-45 plansız' 'lib\Plan.ps1' 'if ($ExpectedInputSha -and ' 'if ($false -and '
Sabotage 'AC-45 değiştirilmiş plan dosyası kabul edilir' 'AC-45 plansız' $release "(Get-Field `$written[0].data 'sha256') -cne (Get-FileSha256 `$path)" '$false'
Sabotage 'AC-45 plan süresi okunmaz' 'AC-45 plansız' $release "-le (& `$Context.Now)) { Stop-Release 'PLAN_STALE' 'Planın" "-le [DateTime]::MinValue) { Stop-Release 'PLAN_STALE' 'Planın"
Sabotage 'AC-45 plansız çağrı kabul edilir' 'AC-45 plansız' $release "if (-not `$PlanId) { Stop-Release 'PLAN_REQUIRED' 'Önce plan çıkarılır.' }" 'if (-not $PlanId) { $PlanId = [IO.Path]::GetFileNameWithoutExtension(@([IO.Directory]::GetFiles((Join-Path $Context.Settings.paths.state ''planlar'')))[0]) }'
Sabotage 'AC-45 grup denetimi kaldırılır' 'AC-45 yalnız' 'lib\Requests.ps1' 'if (-not (& $Context.IsOperator $sid))' 'if ($false)'
Sabotage 'AC-45 kimlik istek dosyasından okunur' 'AC-45 yalnız' 'lib\Requests.ps1' '$Context.User = $request.User' '$Context.User = $request.Body.user'
Sabotage 'AC-45 tek onay sorulmaz' 'AC-45 kısayol' 'Invoke-Release.ps1' "if (-not (Read-Approval 'Bu plan yayınlansın mı?'))" 'if ($false)'
Sabotage 'AC-46 bakım uygulama kapatılarak yapılır' 'AC-46 bakımda' $release '{ & $context.Sites.MoveBindings $entry.site $context.Settings.maintenanceSite $entry.bindings }' '{ & $context.Sites.StopPool $entry.site }'
Sabotage 'AC-46 bağlantı geri konmaz' 'AC-46 bakımda' $release '& $context.Sites.MoveBindings $context.Settings.maintenanceSite $entry.site $entry.bindings' '$null'
Sabotage 'AC-46 geri konan bağlantı ölçülmez' 'AC-46 bakımda' $release 'if ($now -cnotcontains (Get-BindingText $binding))' 'if ($false)'
Sabotage 'AC-53 süreç ölçümü kaldırılır' 'AC-53' 'lib\Services.ps1' '-and @(& $Context.Processes $folder $service).Count -eq 0' ''
Sabotage 'AC-53 başlamış unsafe geri döner' 'AC-53 başlamış' $release "`$Run.Record.rollback -cne 'safe' -and `$Run.Started" '$false'
Sabotage 'AC-54 yedek bakımdan önceye alınır' 'AC-54 unsafe' $release '            Start-Outage $Run $Journal
            Stop-Writers $Run
            Invoke-Step $Run ''yedek'' '''' { [void](New-ReleaseBackup $context $Run.ReleaseId ''offline'') }' '            Stop-Writers $Run
            Invoke-Step $Run ''yedek'' '''' { [void](New-ReleaseBackup $context $Run.ReleaseId ''offline'') }
            Start-Outage $Run $Journal'
Sabotage 'AC-54 unsafe yayın online yedekle başlar' 'AC-54 unsafe' 'lib\Plan.ps1' "`$oplog -and `$analysis.Rollback -ceq 'safe'" '$oplog'
Sabotage 'AC-61 servisler yayın sonuna kadar kapalı kalır' 'AC-61 yedekten' $release '            Start-Writers $Run
        }' '        }'
Sabotage 'AC-61 yoklama sonucu okunmaz' 'AC-61 kapsam' $release '(Wait-ServiceHealthy $context $name) -eq $false) { Stop-Release ''SERVICE_NOT_REOPENED''' '$false) { Stop-Release ''SERVICE_NOT_REOPENED'''
Sabotage 'AC-64 saat denetimi kaldırılır' 'AC-64 yayın' $release ' else { Assert-ReleaseWindow $Context }' ''
Sabotage 'AC-64 saat dilimi UTC sayılır' 'AC-64 yayın' $release '[TimeZoneInfo]::ConvertTimeFromUtc((& $Context.Now), (Get-ReleaseTimeZone $Context.Settings))' '(& $Context.Now)'
Sabotage 'AC-64 bitişe kalan süre okunmaz' 'AC-64 yayın' $release '$end.AddMinutes(-$window.minimumLeftMinutes)' '$end'
Sabotage 'AC-64 süre sayacı okunmaz' 'AC-64 süre' $release '(& $Run.Context.Now) -ge $Run.Deadline' '$false'
Sabotage 'AC-64 yedek süreyi doldurur, yayın yine başlar' 'AC-64 yedek' $release '        Assert-TimeLeft $Run
        foreach ($stage' '        $Run.Deadline = $null
        foreach ($stage'
Sabotage 'AC-64 ölçülen dönüş süresi okunmaz' 'AC-64 yedek' $release "`$reserve = Get-LastMeasure `$Journal 'rollbackMinutes'" '$reserve = $null'
Sabotage 'AC-45 kökler ayar okunurken karşılaştırılır' 'AC-45 yedek klasörüne' 'lib\Settings.ps1' '    [void](Get-ReleaseTimeZone $settings)' '    Assert-RootsSeparate $settings; [void](Get-ReleaseTimeZone $settings)'
Sabotage 'AC-45 aracın komutu kökleri karşılaştırmaz' 'AC-45 yedek klasörüne' 'lib\Sites.ps1' '    Assert-RootsSeparate $settings' ''
Sabotage 'AC-61 önceden sağlıklı listesi eski plandan gelir' 'AC-61 plandan' 'lib\Release.ps1' '$fresh.health' '$plan.health'
Sabotage 'AC-61 siteyi kapatmadan önce sağlık yenilenmez' 'AC-61 plandan' 'lib\Release.ps1' '(Wait-ServiceHealthy $context $_) -ne $false' '$true'
Sabotage 'AC-61 geri açılırken ilk hatada durulur' 'AC-61 geri' 'lib\Release.ps1' '$($_.Exception.Message)" }) }
    }
    foreach ($name in @(Get-List $Run.Record ''writers'')) {' '$($_.Exception.Message)" }); break }
    }
    foreach ($name in @(Get-List $Run.Record ''writers'')) {'
Sabotage 'AC-61 yazan servis açılamayınca sonraki denenmez' 'AC-61 geri' 'lib\Release.ps1' '$($_.Exception.Message)" }) }
    }
    if ($failures.Count' '$($_.Exception.Message)" }); break }
    }
    if ($failures.Count'
Sabotage 'AC-61 geri açma hatası yutulur' 'AC-61 geri' 'lib\Release.ps1' 'if ($failures.Count -gt 0)' 'if ($false)'
Sabotage 'AC-61 kilit açılırken kapalı havuz açılmaz' 'AC-61 geri' 'lib\Recovery.ps1' 'if ($stopped -cnotcontains $item.Name)' 'if ($true)'
Sabotage 'AC-61 kişinin kapattığı havuz da açılır' 'AC-61 geri' 'lib\Recovery.ps1' 'if ($stopped -cnotcontains $item.Name)' 'if ($false)'
Sabotage 'AC-61 otomatik başlatması IIS''ten okunmaz' 'IIS durdurma' 'lib\Sites.ps1' 'autoStart = [bool]$pool.AutoStart' 'autoStart = $true'
Sabotage 'AC-64 siteyi kapatmadan önce saate bakılmaz' 'AC-64 siteyi' 'lib\Release.ps1' 'if (@(Get-List $Run.Record ''repair'').Count -eq 0) { Assert-ReleaseWindow $context }' ''
Sabotage 'AC-64 belge kopyası kesinti süresine bakmaz' 'AC-64 kesinti' 'lib\Backup.ps1' '        Assert-BackupTime $Context
        $files++' '        $files++'
Sabotage 'AC-6 açık klasöre bakılmaz' 'AC-6 ayar' 'lib\Plan.ps1' 'Assert-ToolFolders $Context' ''
Sabotage 'AC-6 alt klasöre bakılmaz' 'AC-6 ayar' 'lib\Secrets.ps1' '[IO.Directory]::GetDirectories($path)' '@()'
Sabotage 'AC-6 yalnız ayarın alt klasörüne bakılır' 'AC-6 ayar' 'lib\Secrets.ps1' "@('config', 'state') -ccontains" "@('config') -ccontains"
Sabotage 'AC-6 yalnız durumun alt klasörüne bakılır' 'AC-6 ayar' 'lib\Secrets.ps1' "@('config', 'state') -ccontains" "@('state') -ccontains"
Sabotage 'AC-6 yalnız okuma izni aranır' 'AC-6 ayar' 'lib\Secrets.ps1' '0xD00D0047' '0x90000001'
