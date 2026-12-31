<# GitHub'da: ana dalın bütün denetimleri yeşil olan en yeni birleştirmesine geçer (AC-9). #>
param([int]$Count = 50)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
[Console]::OutputEncoding = [Text.Encoding]::UTF8
try {
    $repository = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    $token = $env:GH_TOKEN
    Add-SecretValue $token
    $context = @{ Settings = @{ repository = $env:GITHUB_REPOSITORY }; GitHubApi = $env:GITHUB_API_URL; HttpTimeoutSeconds = 30; Wait = { param($Seconds) Start-Sleep -Seconds $Seconds } }
    $commits = @(Get-GitLines $repository @('rev-list', '--first-parent', "--max-count=$Count", 'origin/main'))
    $commit = Select-ReleaseCommit $commits { param($Commit) Get-CommitCheckRuns $context $Commit $token }
    [void](Invoke-Git $repository @('checkout', '--detach', $commit))
    Write-Line "Paketlenecek commit: $commit (en yeniden $([Array]::IndexOf($commits, $commit)) geride)"
    exit 0
}
catch { Write-Line "DURDU $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
