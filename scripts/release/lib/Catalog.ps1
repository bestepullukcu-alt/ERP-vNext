# Servis kataloğu: hangi servis nereden derlenir, nasıl yoklanır.

function Read-ServiceCatalog {
    param([string]$Path = (Join-Path $script:ToolRoot 'service-catalog.json'))
    $catalog = Read-JsonFile $Path 'CATALOG_INVALID'
    $names = @{}
    foreach ($service in @($catalog.services)) {
        if (-not $service.name -or $names.ContainsKey($service.name)) { Stop-Release 'CATALOG_INVALID' "Katalogda adı boş ya da yinelenen servis var: $($service.name)" }
        $names[$service.name] = $true
        foreach ($field in @('project', 'port', 'readyPath', 'livePath', 'probePath', 'expectedStatus', 'externalEntry', 'documentRootSetting')) {
            if ((Get-FieldNames $service) -notcontains $field) { Stop-Release 'CATALOG_INVALID' "Katalogda alan eksik: $($service.name).$field" }
        }
    }
    # Yayımlanmayan API projesi de adıyla ve gerekçesiyle yazılır; hiçbir servisin paketine giremez.
    foreach ($item in @(Get-List $catalog 'notPublished')) {
        $project = "$(Get-Field $item 'project')"
        if (-not $project -or -not "$(Get-Field $item 'reason')".Trim()) { Stop-Release 'CATALOG_INVALID' "Yayımlanmaz kaydında proje ya da gerekçe yok: $project" }
        if (@($catalog.services | Where-Object { $_.project -ceq $project }).Count -gt 0) { Stop-Release 'CATALOG_INVALID' "Proje hem servis hem yayımlanmaz yazılmış: $project" }
    }
    return $catalog
}

function Get-CatalogService {
    param($Catalog, [string]$Name)
    $found = @($Catalog.services | Where-Object { $_.name -ceq $Name })
    if ($found.Count -ne 1) { Stop-Release 'UNKNOWN_SERVICE' "Katalogda böyle bir servis yok: $Name" }
    return $found[0]
}

function Get-ServiceAssembly {
    # Servisin ana dosyası: proje adı + .dll. Hangi klasörden çalıştığı bu dosyayla ölçülür.
    param($Service)
    return ([IO.Path]::GetFileNameWithoutExtension($Service.project) + '.dll')
}

function Get-ServiceProbe {
    # Yoklama sırası: hazır yolu, yaşıyor yolu, yoklama yolu; hiçbiri yoksa "none" (AC-24).
    param($Service)
    if ($Service.readyPath) { return @{ Kind = 'ready'; Path = $Service.readyPath; Expected = [int]$Service.expectedStatus } }
    if ($Service.livePath) { return @{ Kind = 'live'; Path = $Service.livePath; Expected = [int]$Service.expectedStatus } }
    if ($Service.probePath) { return @{ Kind = 'probe'; Path = $Service.probePath; Expected = [int]$Service.expectedStatus } }
    return @{ Kind = 'none'; Path = $null; Expected = $null }
}
