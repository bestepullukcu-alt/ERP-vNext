# Yayın senaryosu yardımcıları: sunucu + paket + plan, notlu geçmiş, siteler ve istekler. DL-4 ve DL-5 testleri kullanır.

function New-SafeHistory {
    # Canlı sürümden sonra değişiklik yok: geri dönüş "safe".
    param($Server, [string]$Live = ('b' * 40))
    foreach ($name in @($Server.SettingsObject.services.Keys)) { $Server.SettingsObject.services[$name].liveCommit = $Live }
    Save-TestSettings $Server
    return @{ historyStart = $Live; history = @(@{ commit = ('a' * 40); notes = @(); services = @(); noteRequired = $false }); notes = @(); startNote = $null }
}

function New-Case {
    <# Sunucu + paket + plan. Rollback: safe (notsuz, geçmiş biliniyor) ya da unsafe (geçmiş bilinmiyor). #>
    param([string[]]$Services = @('crm'), [string[]]$Scope = $Services, [string[]]$Writers = $Services, [switch]$Real, [switch]$Unsafe, [string[]]$Broken = @(), $History = $null, [switch]$NoPlan)
    $server = New-TestServer $Services -Real:$Real -Writers $Writers
    if (-not $History -and -not $Unsafe) { $History = New-SafeHistory $server }
    $package = New-TestPackage $server -Broken $Broken -History $History
    $context = New-TestContext $server
    $case = @{ Server = $server; Context = $context; Package = $package; Scope = $Scope; Before = Get-Bindings $server }
    if (-not $NoPlan) { $case.PlanId = (New-ReleasePlanCore $context $package $Scope).Plan.planId }
    $server.Calls.Clear()
    return $case
}
function Get-Bindings { param($Server) return ((@($Server.Sites.Values | Sort-Object { $_.name } | ForEach-Object { "$($_.name): " + (@($_.bindings | ForEach-Object { Get-BindingText $_ } | Sort-Object) -join ' | ') })) -join "`n") }
function Get-SiteVersion { param($Server, [string]$Service) return (Read-Text (Join-Path $Server.Sites["Ornek-$Service"].path 'surum.txt')) }
function Get-Runs { param($Server, [string]$Service) $folder = $Server.Sites["Ornek-$Service"].runs; if (-not $folder) { return 'kapalı' }; return (Read-Text (Join-Path $folder 'surum.txt')) }
function Get-State { param($Context) return (Get-ReleaseState (Read-ReleaseJournal $Context)) }
function Get-CallIndex { param($Server, [string]$Pattern, [switch]$Last) $found = @(0..($Server.Calls.Count - 1) | Where-Object { $Server.Calls[$_] -match $Pattern }); if ($found.Count -eq 0) { return -1 }; return $(if ($Last) { $found[-1] } else { $found[0] }) }
function New-NoteHistory {
    # Tek not: verilen aşamalar.
    param($Stages, [string[]]$Touches = @('crm'), [bool]$StartupWrites = $false)
    $text = ConvertTo-Json ([ordered]@{ id = 'n1'; stages = @($Stages); startupWrites = $StartupWrites; requiredSettings = @() }) -Depth 10
    return @{ historyStart = ('b' * 40); history = @(@{ commit = ('a' * 40); notes = @('n1'); services = $Touches; noteRequired = $true }); notes = @(@{ id = 'n1'; text = $text }); startNote = $null }
}
function Set-LiveKnown { param($Server) foreach ($name in @($Server.SettingsObject.services.Keys)) { $Server.SettingsObject.services[$name].liveCommit = 'b' * 40 }; Save-TestSettings $Server }
function New-NoteCase {
    param($Stages, [string[]]$Services = @('crm'), [string[]]$Broken = @(), [string[]]$Scope = $Services)
    $server = New-TestServer $Services; Set-LiveKnown $server
    $package = New-TestPackage $server -Broken $Broken -History (New-NoteHistory $Stages $Scope)
    $context = New-TestContext $server
    $plan = (New-ReleasePlanCore $context $package $Scope).Plan
    $server.Calls.Clear()
    return @{ Server = $server; Context = $context; Package = $package; PlanId = $plan.planId; Plan = $plan; Scope = $Scope; Before = Get-Bindings $server }
}

function Add-Request { param($Server, $Body) $path = "$($Server.Root)\durum\istekler\$([Guid]::NewGuid().ToString('N')).json"; Write-TestFile $path (ConvertTo-Json $Body); Set-RequestOwner $path; [IO.File]::SetLastWriteTimeUtc($path, $Server.Clock); return [IO.Path]::GetFileNameWithoutExtension($path) }
function Get-Answer { param($Server, [string]$Id) return (Read-JsonFile "$($Server.Root)\durum\yanitlar\$Id.json") }
