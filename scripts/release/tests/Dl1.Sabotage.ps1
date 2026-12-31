Sabotage 'AC-1 web.config dışlanmaz' 'AC-1 paket' 'lib\Package.ps1' "@('web.config', 'appsettings.Production.json')" "@('appsettings.Production.json')"
Sabotage 'AC-1 appsettings.Production.json dışlanmaz' 'AC-1 paket' 'lib\Package.ps1' "@('web.config', 'appsettings.Production.json')" "@('web.config')"
Sabotage 'AC-1 Data dışlanmaz' 'AC-1 paket' 'lib\Package.ps1' "@('Data', 'logs')" "@('logs')"
Sabotage 'AC-1 logs dışlanmaz' 'AC-1 paket' 'lib\Package.ps1' "@('Data', 'logs')" "@('Data')"
Sabotage 'AC-2 plan sürüm klasörü açar' 'AC-2' 'lib\Plan.ps1' '    $plan.steps = Get-PlanSteps $plan' "    `$plan.steps = Get-PlanSteps `$plan`n    New-ToolFolder `$Context (Join-Path `$Context.Settings.paths.releases 'crm\yeni')"
Sabotage 'AC-3 disk koşulu kapalı' 'AC-3 yer' 'lib\Plan.ps1' '    Test-DiskSpace $Context $unpacked $mongo.Bytes $problems' ''
Sabotage 'AC-3 yedek yeri koşulu kapalı' 'AC-3 yedek' 'lib\Plan.ps1' '    Test-BackupTarget $Context $problems' ''
Sabotage 'AC-3 çalışma zamanı koşulu kapalı' 'AC-3 çalışma' 'lib\Plan.ps1' '    Test-Runtime $Context $manifest.runtime $problems' ''
Sabotage 'AC-3 sağlık koşulu kapalı' 'AC-3 kapsamdaki' 'lib\Plan.ps1' 'if ($result.healthy -eq $false) {' 'if ($false) {'
Sabotage 'AC-3 eksik ayar alanı koşulu kapalı' 'AC-3 ayar' 'lib\Settings.ps1' "    Assert-Shape `$settings `$script:SettingsShape ''" ''
Sabotage 'AC-4 yol çözümleme düz metin olur' 'AC-4' 'lib\Common.ps1' '    $target = [Diten.Release.PathTools]::FinalPath($Path)' '    $target = $Path'
Sabotage 'AC-5 kilit kaldırılır' 'AC-5' 'lib\Journal.ps1' '[IO.FileShare]::None) }' '[IO.FileShare]::ReadWrite) }'
Sabotage 'AC-6 maskeleme kapalı' 'AC-6' 'lib\Common.ps1' '    if (-not $Text) { return $Text }' '    return $Text'
Sabotage 'AC-7 yayımlanmaz kaydı silinir' 'AC-7 katalog' 'service-catalog.json' '"notPublished"' '"eski"'
Sabotage 'AC-7 yayımlanmaz kaydında gerekçe aranmaz' 'AC-7 yayımlanmaz' 'lib\Catalog.ps1' ' -or -not "$(Get-Field $item ''reason'')".Trim()' ''
Sabotage 'AC-7 proje hem servis hem yayımlanmaz yazılır' 'AC-7 yayımlanmaz' 'lib\Catalog.ps1' 'if (@($catalog.services | Where-Object { $_.project -ceq $project }).Count -gt 0)' 'if ($false)'
Sabotage 'AC-1 yayımlanmaz proje pakete girer' 'AC-1 yayımlanmaz' 'lib\Package.ps1' 'if ($foreign.Count -gt 0)' 'if ($false)'
Sabotage 'AC-1 yayımlanmaz projenin yalnız tam adı aranır' 'AC-1 yayımlanmaz' 'lib\Package.ps1' '$notPublished -icontains [IO.Path]::GetFileNameWithoutExtension($_)' '$notPublished -icontains $_'
Sabotage 'AC-7 bir servis silinir' 'AC-7' 'service-catalog.json' '    { "name": "ppm", "project": "services/Diten.PpmService/src/Diten.PpmService.Api/Diten.PpmService.Api.csproj", "port": null, "readyPath": "/health", "livePath": null, "probePath": null, "expectedStatus": 200, "externalEntry": false, "documentRootSetting": null },' ''
Sabotage 'AC-7 bir port değişir' 'AC-7' 'service-catalog.json' '"port": 5061' '"port": 5062'
Sabotage 'AC-7 olmayan yol yazılır' 'AC-7' 'service-catalog.json' '"/account/login"' '"/account/saglik"'
Sabotage 'AC-7 oturum isteyen yol yazılır' 'AC-7' 'service-catalog.json' '"readyPath": "/health/ready", "livePath": "/health/live", "probePath": null, "expectedStatus": 200, "externalEntry": false, "documentRootSetting": null },
    { "name": "safety-stock"' '"readyPath": "/health/ready", "livePath": "/api/pvg/case-intake", "probePath": null, "expectedStatus": 200, "externalEntry": false, "documentRootSetting": null },
    { "name": "safety-stock"'
Sabotage 'AC-28 tarih karşılaştırması ters' 'AC-28' 'lib\Plan.ps1' 'if ($end -le $now)' 'if ($end -gt $now)'
Sabotage 'AC-50 yazılı kök koşulu kapalı' 'AC-50' 'lib\Plan.ps1' 'if (-not $configured -or -not "$configured".Trim()) { Add-Problem' 'if (-not $configured -or -not "$configured".Trim()) { continue; Add-Problem'
Sabotage 'AC-50 geçici klasör koşulu kapalı' 'AC-50' 'lib\Plan.ps1' 'if (& $Context.IsTemporaryPath $real)' 'if ($false)'
Sabotage 'AC-50 aynı kök koşulu kapalı' 'AC-50' 'lib\Plan.ps1' 'if (@($saved | Where-Object { $_ -ieq $real }).Count -eq 0)' 'if ($false)'
Sabotage 'AC-58 atlanan servis bildirilmez' 'AC-58' 'lib\Plan.ps1' 'skipped = $skipped;' 'skipped = @();'
Sabotage 'AC-58 işaretsiz sağlıksız servis de atlanır' 'AC-58' 'lib\Plan.ps1' "Add-Problem `$problems 'SERVICE_UNHEALTHY'" "Add-Problem (New-Object System.Collections.ArrayList) 'x'"
Sabotage 'AYAR çalışan ayar ile ayar klasörü karşılaştırılmaz' 'PLAN' 'lib\Plan.ps1' '-or (Get-FileSha256 $live) -cne (Get-FileSha256 $kept)' ''
Sabotage 'O-1 iç içe klasörler kabul edilir' 'KLASÖR dört' 'lib\Settings.ps1' 'if ($one -cne $other -and' 'if ($false -and'
Sabotage 'O-1 göreli kök yol kabul edilir' 'KLASÖR dört' 'lib\Settings.ps1' 'if ($settings.paths.$name -cnotmatch $script:FullPathPattern)' 'if ($false)'
Sabotage 'O-1 canlı siteyle çakışma görülmez' 'KLASÖR dört' 'lib\Common.ps1' "        Stop-Release 'SETTINGS_INVALID' `"Aracın klasörü canlı" "        Write-Verbose `"Aracın klasörü canlı"
Sabotage 'O-1 canlı site korunan yol sayılmaz' 'KLASÖR canlı' 'lib\Common.ps1' '$protectedPaths += @(Get-LiveSitePaths $Context)' '$null'
Sabotage 'O-2 yazan servis adı katalogla karşılaştırılmaz' 'YAZAN servis listesi' 'lib\Settings.ps1' 'if ($null -eq $entry -or @($Catalog.services | ForEach-Object { $_.name }) -cnotcontains $name)' 'if ($null -eq $entry) { continue }; if ($false)'
Sabotage 'O-2 boş yazan listesi kabul edilir' 'YAZAN servis listesi' 'lib\Settings.ps1' 'if ($server.writers.Count -eq 0)' 'if ($false)'
Sabotage 'O-2 sitesi yazılı olmayan yazan servis kabul edilir' 'YAZAN servis listesi' 'lib\Settings.ps1' 'if (-not $entry.site) { Stop' 'if ($false) { Stop'
Sabotage 'D-1 maske JSON''dan sonra uygulanır' 'AC-6 özel' 'lib\Common.ps1' '    return (ConvertTo-Json -InputObject (Protect-Value $Value) -Depth 30)' '    return (Protect-Text (ConvertTo-Json -InputObject $Value -Depth 30))'
Sabotage 'D-1 günlük satırı çevrildikten sonra maskelenir' 'AC-6 özel' 'lib\Journal.ps1' '(ConvertTo-Json -InputObject (Protect-Value $line) -Depth 20 -Compress)' '(Protect-Text (ConvertTo-Json -InputObject $line -Depth 20 -Compress))'
Sabotage 'D-2 kapsam dışı servisin klasörüne bakılmaz' 'PLAN kapsam dışı' 'lib\Plan.ps1' 'foreach ($source in (Get-DocumentSources $Context)) { if (@($scope' 'foreach ($source in @()) { if (@($scope'
