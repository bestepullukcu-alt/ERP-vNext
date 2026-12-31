<# Geri yükleme denemesi: sunucu DIŞINDA, özel anahtarın durduğu bilgisayarda çalışır. Kendi boş veri tabanı sunucusunu
   açar, şifreli kopyayı yükler, sayar, sonucu yazar ve yüklenen veriyi siler. #>
param(
    [Parameter(Mandatory = $true)][string]$Folder,
    [Parameter(Mandatory = $true)][string]$KeyFile,
    [Parameter(Mandatory = $true)][string]$Mongod,
    [Parameter(Mandatory = $true)][string]$Mongorestore,
    [Parameter(Mandatory = $true)][string]$WorkFolder
)
$ErrorActionPreference = 'Stop'
Import-Module (Join-Path $PSScriptRoot 'DitenRelease.psm1') -Force -DisableNameChecking
try {
    # .NET ile PowerShell'in geçerli klasörü ayrı olabilir; dosyalar tam yola çevrilir.
    $Folder, $KeyFile, $Mongod, $Mongorestore = @($Folder, $KeyFile, $Mongod, $Mongorestore | ForEach-Object { (Resolve-Path -LiteralPath $_).ProviderPath })
    $certificate = New-Object Security.Cryptography.X509Certificates.X509Certificate2($KeyFile, (Read-Host -Prompt 'Anahtar dosyasının parolası' -AsSecureString))
    $result = Test-RestoreCore $Folder $certificate $Mongod $Mongorestore $WorkFolder
    foreach ($server in $result.servers) { Write-Line "$($server.name): $($server.collections) koleksiyon, $($server.documents) belge tuttu." }
    Write-Line "Geri yükleme denemesi BAŞARILI ($($result.minutes) dakika). Yüklenen veri silindi."
    exit 0
}
catch { Write-Line "GERİ YÜKLEME DENEMESİ BAŞARISIZ $(Get-ErrorCode $_): $($_.Exception.Message)"; exit 1 }
