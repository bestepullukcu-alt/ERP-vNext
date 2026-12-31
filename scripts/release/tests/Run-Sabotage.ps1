<# Sabotaj koşusu: üretim dosyasında tek bir yer bozulur, ilgili test KIRMIZI olmalıdır; dosya sonra geri konur.
   Elle koşar (CI'da değil). Yeşil kalan sabotaj, o testin kuralı ölçmediğini gösterir ve betik 1 ile çıkar. #>
param([string]$Only = '', [string]$Suite = '*')
$ErrorActionPreference = 'Stop'
[Console]::OutputEncoding = [Text.Encoding]::UTF8
$tool = Split-Path $PSScriptRoot -Parent
$utf8 = New-Object Text.UTF8Encoding($true)
$plain = New-Object Text.UTF8Encoding($false)
$script:Cases = New-Object System.Collections.ArrayList
function Sabotage { param([string]$Name, [string]$Test, [string]$File, [string[]]$Find, [string[]]$Replace) [void]$script:Cases.Add(@{ Name = $Name; Test = $Test; File = $File; Find = $Find; Replace = $Replace }) }
Get-ChildItem -LiteralPath $PSScriptRoot -Filter "$Suite.Sabotage.ps1" | Sort-Object Name | ForEach-Object { . $_.FullName }

$green = @()
foreach ($case in $script:Cases) {
    if ($Only -and $case.Name -notmatch $Only) { continue }
    $path = Join-Path $tool $case.File
    $original = [IO.File]::ReadAllBytes($path)
    $text = $plain.GetString($original).Replace("`r`n", "`n")
    $broken = $text; $count = 1
    # Kural iki yerde birden ölçülüyorsa sabotaj da ikisini bozar.
    for ($i = 0; $i -lt $case.Find.Count; $i++) {
        $find = $case.Find[$i].Replace("`r`n", "`n")
        $found = ($text.Length - $text.Replace($find, '').Length) / $find.Length
        if ($found -ne 1) { $count = $found }
        $broken = $broken.Replace($find, $case.Replace[$i])
    }
    if ($count -ne 1) { Write-Host "  BOZULAMADI $($case.Name): aranan metin $count kez var"; $green += $case.Name; continue }
    try {
        [IO.File]::WriteAllText($path, $broken, $plain)
        $ErrorActionPreference = 'Continue'
        $output = & powershell.exe -NoProfile -ExecutionPolicy Bypass -File (Join-Path $PSScriptRoot 'Run-Tests.ps1') -Only $case.Test 2>&1 | Out-String
        $code = $LASTEXITCODE
        $ErrorActionPreference = 'Stop'
    }
    finally { [IO.File]::WriteAllBytes($path, $original) }
    $red = [regex]::Matches($output, '(?m)^  KIRMIZI  (.{0,70})[^\r\n]*\r?\n\s+(.{0,110})')
    if ($code -eq 0 -or $red.Count -eq 0) { $green += $case.Name; Write-Host "  YEŞİL KALDI  $($case.Name)"; if ($code -ne 0) { Write-Host $output } }
    else { Write-Host "  kırmızı oldu $($case.Name)  →  $($red[0].Groups[2].Value.Trim())" }
}
if ($green.Count -gt 0) { Write-Host "Kırmızı olmayan sabotaj: $($green.Count)"; exit 1 }
Write-Host 'Bütün sabotajlar kırmızı oldu.'
exit 0
