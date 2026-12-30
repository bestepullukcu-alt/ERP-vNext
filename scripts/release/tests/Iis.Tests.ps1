# IIS katmanı, geçici bir yapılandırma dosyası üzerinde: site okuma, yol çevirme, bağlantı taşıma. Havuzu gerçekten
# durdurup başlatma yönetici yetkisi ister; o yalnız sunucuda ölçülür.

function New-IisFile {
    $path = Join-Path (New-TestFolder) 'applicationHost.config'
    Write-TestFile $path @'
<?xml version="1.0" encoding="UTF-8"?>
<configuration>
  <configSections><sectionGroup name="system.applicationHost">
    <section name="applicationPools" allowDefinition="AppHostOnly" /><section name="sites" allowDefinition="AppHostOnly" /><section name="log" allowDefinition="AppHostOnly" /><section name="configHistory" allowDefinition="AppHostOnly" /><section name="listenerAdapters" allowDefinition="AppHostOnly" /><section name="webLimits" allowDefinition="AppHostOnly" /><section name="customMetadata" allowDefinition="AppHostOnly" /><section name="serviceAutoStartProviders" allowDefinition="AppHostOnly" />
  </sectionGroup></configSections>
  <system.applicationHost>
    <applicationPools><add name="Ornek-web" autoStart="true" /><add name="Ornek-Bakim" /></applicationPools>
    <sites>
      <site name="Ornek-web" id="1"><application path="/" applicationPool="Ornek-web"><virtualDirectory path="/" physicalPath="C:\ornek\web" /></application>
        <bindings><binding protocol="http" bindingInformation="127.0.0.1:5001:" /><binding protocol="http" bindingInformation="*:80:ornek.test" /></bindings></site>
      <site name="Ornek-Bakim" id="2"><application path="/" applicationPool="Ornek-Bakim"><virtualDirectory path="/" physicalPath="C:\ornek\bakim" /></application>
        <bindings><binding protocol="http" bindingInformation="127.0.0.1:5998:" /></bindings></site>
      <site name="Ornek-ortak" id="3"><application path="/" applicationPool="Ornek-Bakim"><virtualDirectory path="/" physicalPath="C:\ornek\ortak" /></application>
        <bindings><binding protocol="http" bindingInformation="127.0.0.1:5997:" /></bindings></site>
    </sites>
  </system.applicationHost>
</configuration>
'@
    return $path
}

# IIS Express'in kitaplığı yönetici yetkisi istemez; o yoksa IIS'inki denenir.
$iisLibrary = @(Get-ChildItem (Join-Path $env:windir 'assembly\GAC_MSIL\Microsoft.Web.Administration\7.9*\*.dll') -ErrorAction SilentlyContinue | ForEach-Object { $_.FullName }) + (Join-Path $env:windir 'System32\inetsrv\Microsoft.Web.Administration.dll') | Select-Object -First 1
if (-not (Test-Path -LiteralPath $iisLibrary)) { Skip-Test 'IIS katmanı' 'bu makinede IIS yönetim kitaplığı yok' }
else {
    Test 'IIS site okunur: yol, havuz, iç ve dış bağlantı, ortak havuz' {
        $layer = New-IisSiteLayer (New-IisFile) $iisLibrary
        $site = & $layer.GetSite 'Ornek-web'
        Assert-Equal 'C:\ornek\web' $site.path; Assert-Equal $true $site.autoStart
        Assert-Equal '127.0.0.1:5001:=False,*:80:ornek.test=True' (@($site.bindings | ForEach-Object { "$($_.info)=$($_.external)" }) -join ',')
        Assert-Equal 'http://127.0.0.1:5001' (Get-InternalAddress $site $null).Url
        Assert-Equal 0 @($site.sharedWith).Count
        Assert-Equal 'Ornek-ortak' (@((& $layer.GetSite 'Ornek-Bakim').sharedWith) -join ',')
        Assert-True ($null -eq (& $layer.GetSite 'yok'))
    }
    Test 'IIS yol çevrilir, dış bağlantı bakım sitesine gider ve aynen geri gelir' {
        $file = New-IisFile
        $layer = New-IisSiteLayer $file $iisLibrary
        $before = & $layer.GetSite 'Ornek-web'
        & $layer.SetPath 'Ornek-web' 'C:\ornek\yeni'
        Assert-Equal 'C:\ornek\yeni' (& $layer.GetSite 'Ornek-web').path
        $external = @($before.bindings | Where-Object { $_.external })
        & $layer.MoveBindings 'Ornek-web' 'Ornek-Bakim' $external
        Assert-Equal '127.0.0.1:5001:' (@((& $layer.GetSite 'Ornek-web').bindings | ForEach-Object { $_.info }) -join ',')
        Assert-Equal '127.0.0.1:5998:,*:80:ornek.test' (@((& $layer.GetSite 'Ornek-Bakim').bindings | ForEach-Object { $_.info }) -join ',')
        & $layer.MoveBindings 'Ornek-web' 'Ornek-Bakim' $external
        & $layer.MoveBindings 'Ornek-Bakim' 'Ornek-web' $external
        & $layer.MoveBindings 'Ornek-Bakim' 'Ornek-web' $external
        Assert-Equal (ConvertTo-Json @($before.bindings)) (ConvertTo-Json @((& $layer.GetSite 'Ornek-web').bindings))
        Assert-Equal 1 @((& $layer.GetSite 'Ornek-Bakim').bindings).Count
    }
    Test 'IIS durdurma otomatik başlatmayı kapatır, başlatma açar' {
        $file = New-IisFile
        $layer = New-IisSiteLayer $file $iisLibrary
        & $layer.StopPool 'Ornek-web'; Assert-Equal $false (& $layer.GetSite 'Ornek-web').autoStart
        Assert-True ((Read-Text $file) -match '<add name="Ornek-web"[^>]*autoStart="false"') 'autoStart kapanmadı'
        & $layer.StartPool 'Ornek-web'
        Assert-True ((Read-Text $file) -notmatch 'autoStart="false"') 'autoStart açılmadı'
        Assert-Stops 'SITE_NOT_FOUND' { & $layer.SetPath 'yok' 'C:\x' }
    }
}
