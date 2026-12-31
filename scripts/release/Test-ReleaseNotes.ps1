<# Yayın notu denetimi (PR'da koşar): not isteyen değişiklik geçerli not taşıyor mu.
   -WarnOnly: sorunu da, denetimin kendi hatasını da uyarı olarak yazar, durdurmaz. Sahip denetimi zorunlu yapınca kaldırılır. #>
param([string]$Base = 'HEAD^1', [string]$Head = 'HEAD', [switch]$WarnOnly)
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
try {
    Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
    $repository = Split-Path (Split-Path $PSScriptRoot -Parent) -Parent
    $problems = @(Test-ReleaseNotesCore $repository $Base $Head (Read-ServiceCatalog))
}
catch {
    # Uyarı tek satırdır: GitHub ilk satırdan sonrasını uyarıya katmaz.
    $text = "Yayın notu denetimi koşamadı: $($_.Exception.Message)" -replace '\s*[\r\n]+\s*', ' '
    if ($WarnOnly) { Write-Host "::warning::$text"; exit 0 }
    Write-Host $text; exit 1
}
if ($problems.Count -eq 0) { Write-Line 'Yayın notu denetimi: sorun yok.'; exit 0 }
foreach ($problem in $problems) { Write-Line $(if ($WarnOnly) { "::warning::$problem" } else { $problem }) }
if ($WarnOnly) { Write-Line 'Denetim şu an yalnız uyarır.'; exit 0 }
exit 1
