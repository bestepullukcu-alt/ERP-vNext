# Evdeki Windows bilgisayarını işe katma — hazırlık (25 Aralık 2026)

Amaç: uzun derleme ve testleri 8 GB'lık Mac yerine 32 GB'lık Windows bilgisayarında koşmak. Bu metin hiçbir şeyi
kendiliğinden kurmaz ve izin sayılmaz.

## Sahibin yapacağı

1. Bilgisayarı açık bırakmak; güç ayarında uykuyu kapatmak.
2. Claude masaüstü uygulamasını açıp aynı hesapla girmek, Code sekmesinde yeni bir sohbet başlatmak.
3. Aşağıdaki metni o sohbete yapıştırmak. Kurulum, GitHub girişi ve parola isteyen her adımda onay sahibindir.

## Windows'taki sohbete yapıştırılacak metin

```text
Bu bilgisayarı ERP vNext derleme ve testleri için hazırla. Önce yalnız ölç, sonra bana kurulacakların listesini
göster ve onayımı bekle. Türkçe, kısa ve sade yaz.

1) Ölç (hiçbir şey kurma): işlemci ve çekirdek sayısı, bellek, boş disk, Windows sürümü, WSL var mı; git, gh,
   .NET SDK, Node, Python sürümleri. Bilgisayar adı ve kullanıcı adı yazma.
2) Öner: testler GitHub'da Ubuntu 22.04 üzerinde koşuyor ve depo betikleri bash. Bu yüzden WSL2 + Ubuntu 22.04 öner;
   içinde git, gh, .NET 8 SDK, Node 22, Python 3 ve MongoDB 7.0.28 ikilisi. MongoDB'yi servis olarak çalıştırma:
   testler kendi geçici sunucusunu açar, yalnız DITEN_TEST_MONGOD ikilinin yolunu göstersin. Her indirmenin kaynağını
   ve boyutunu söyle, onayımı bekle.
3) Onaydan sonra kur. GitHub girişini ben yaparım. Depoyu WSL'in kendi diskine al (/mnt/c altına değil), main'de kal,
   yeni dal açma, push yapma.
4) Süre ölç, her satırı bir kez ve sırayla koş; `free -h` ve çekirdek yükünü de yaz:
   - dotnet build services/Diten.HcmService/Diten.HcmService.sln
   - dotnet test services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/Diten.HcmService.Application.Tests.csproj --no-build
   - dotnet build ve test: tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj
   - scripts/test-env/fast-local-tests.sh services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj
   Kırmızı test çıkarsa düzeltme; adını yaz.
5) Rapor: ölçülen özellikler, kurulanlar, süre tablosu, kırmızılar, aynı anda kaç iş kaldırır.

Yasak: canlı siteye ya da ortak veritabanına bağlanmak, sır dosyası (.env, appsettings.Development.local.json, ~/.ssh)
okumak, servis başlatmak, main'e commit ya da push, güvenlik ayarı değiştirmek.
```

## Ölçümden sonra verilecek karar

- Süreler Mac'ten belirgin kısaysa kod parçaları Windows'ta, belge ve inceleme Mac'te yürür.
- İki bilgisayar aynı dosya kümesine dokunmaz; her parça tek bilgisayarda ve kendi dalında kalır.
- **Taşıma:** Mac'teki `chore/ct/mg-ct-02` dalı GitHub'da değildir. Windows onu ancak dal gönderilince görür; bu, sahibin
  ayrı iznini ister.
- Mac'te çalışan işlerin karşılaştırma süresi henüz yok; ilk kod parçasında ölçülecek.

## Dayanak

`service-tests.yml` (Ubuntu 22.04, MongoDB 7.0.28), `web-js-tests.yml` (Node 22), 151 projenin tamamı `net8.0`,
`DisposableHcmMongo.cs` (`DITEN_TEST_MONGOD`). Windows üzerinde hiçbir şey henüz denenmedi.
