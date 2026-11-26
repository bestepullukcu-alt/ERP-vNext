# RUNTIME-01 — exact SDK8 known-folder kaynak eki

Bu ek önceki AUTHOR-RUNTIME-01-DIAGNOSIS.md SHA0bbb75161f9620a0dbbeea783b6275b463639a4619acccf3d7dce65a265045b7 kaydını değiştirmez. Root'un yeni PS7.6.9/.NET10 çocuk path sorgusu SDK8 davranışı diye kullanılmaz.

Yerel exact runtime dosyası C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/shared/Microsoft.NETCore.App/8.0.34/System.Private.CoreLib.dll. Raw SHA256fcadcc41a95cd1dfc9116b336ef83ca4e9545850a42860b32e010f360ee490ce;FileVersion8.0.3426.52217;ProductVersion8.0.34+b455eab3a099cbec2bbd8e5b1b4703177c325284.

Saf PEReader metadata okuması:

- System.Environment.GetFolderPathCore RVA6819024,737 IL baytı.
- SpecialFolder.LocalApplicationData=28 switch hedefi IL282;GUID {F1B32785-6FBA-4FCF-9D55-7B8E7F157091}.
- Method tail IL720'de Shell32.SHGetKnownFolderPath wrapper'ını çağırır. Dönüş HRESULT nonzero dalı String.Empty döndürür; başarı dalı native path'i döndürür.
- Wrapper Shell32.SHGetKnownFolderPath,RVA6760352; metodun generated <SHGetKnownFolderPath>g____PInvoke|1_0 importu shell32.dll / SHGetKnownFolderPath. Bu importun metadata RVA0'ı normal PInvoke bildirimidir; yürütme yapılmadı.
- Bu SDK8 GetFolderPathCore yolunda LOCALAPPDATA getenv lookup yoktur. NuGet.Common'un NuGetEnvironment.GetFolderPath(SpecialFolder.LocalApplicationData) fonksiyonundaki doğrudan getenv ayrı yoldur. MigrationRunner, System.Environment.GetFolderPath çağırır.

Sonuç: APPDATA/LOCALAPPDATA atamalarının private path göstermesi, SDK8 MigrationRunner'ın bu native Windows API'den private path aldığına tek başına kanıt değildir. SDK8 native known-folder başarısızlığının özgül OS/token/profile nedeni bu salt metadata okumasıyla belirlenmedi. Yeni .NET10 çıktısı da bu boşluğu kapatmaz. PrivateRun215 uzunluğu nedeniyle mkdir veya kısa kök kesin çözüm diye sunulamaz.

Tek dar R3 önerisinin ortam doğrulama parçası: açık dört nonsecret Windows platform env girdisi tamamlanırken, SDK8'in gerçekten kullandığı aynı SHGetKnownFolderPath LocalAppData GUID/flags çağrısının aynı child ortamı/tokenında boş olmayan, var olan ve izinli private mutlak köke çözüldüğü doğrulanmalı. Mevcut pinned Python/native çağrı imkânı bu OS API sözleşmesini ölçmek için değerlendirilebilir; yeni yardımcı dosya, test projesi veya .NET10 sonucunu SDK8 diye sunmak gerekmez. Bu yalnız yöntem girdisidir; yeni probe/üretici çalıştırma izni verilmedi veya kullanılmadı.

SDK araçlarını özel cwd'de başlatmak göreli migration hasarını M'den uzak tutabilir, fakat tek başına missing ProgramFiles null değerini veya gerçek known-folder/private bağını çözmez. Böyle bir cwd değişikliği seçilirse API cwd=M kökü ve Gateway cwd=M/Gateway sözleşmesi korunmalı; SDK komutlarının göreli proje/araç argümanları ve offline canonical komut bağları ayrıca aynı P'de ele alınmalıdır. CT bu ayrıntıyı R3 yöntem ve kapsam kapılarında kararlaştırır; mevcut onaylı P sessizce değiştirilmez.

İlk iki metadata yardımcı çağrısının method-extension/import-name çözümleme hataları SDK veya üretici yürütmesi değildir; doğru PEReaderExtensions ve generated PInvoke metadata kaydı sonra okunmuştur. Hiçbir NuGet/.NET8 DLL yüklenip kodu yürütülmedi. Sadece bu dış Markdown yazıldı; kaynak/Git/M/SDK/registry/globalenv/failed private alan değişmedi. Restore/build/test/host/HTTP/üretici yeniden çalıştırılmadı.
