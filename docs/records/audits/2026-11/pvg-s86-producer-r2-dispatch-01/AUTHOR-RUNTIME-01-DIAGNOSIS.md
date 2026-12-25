# RUNTIME-01 — yazarın yalnız salt okunur teşhisi

Sonuç: P=c77ddc0b14eacbdc6e97379d0bcea039aa7743a0 içinde Windows SDK/NuGet için eksik child environment sözleşmesi var. Aynı P'yi farklı PrivateParent veya parent environment ile yeniden çağırmak bu eksikliği gidermez. Operatör düzeltmesi diye aynı üreticiyi yeniden denemeyi önermiyorum. Tek öneri, CT'nin gerçek R3 yöntem/DoR/normal kapılarıyla aynı PS1 içindeki Windows araç ortamını dar kapsamda düzeltmesidir. Bu rapor R3 kimliği, onayı veya GO değildir.

## İlk gerçek gözlem

E/RUNTIME-01.capture.json: gerçek run_record çağrısı2026-11-26T09:30:43.707484–09:30:53.721084Z; runner exit2 ve completed record yok. M'deki run-r2-20261126-01/attempt-index.json sdk --version exit0,restore_api exit1,ilk16/TOOL_EXIT_restore_api ve cleanupnull kaydını taşıyor. Private restore_api.out NuGet.targets174'te RestoreTask için Value cannot be null,parameter path1 bildiriyor. Bu ürün/host/HTTP davranışı veya GREEN değildir. Auth Session-Settings aşaması henüz başlamadığından incelenen özel SDK logları bu koşunun üretilmiş auth değerlerini taşımıyor. PrivateRun215 karakterdir; >260 uzun yol açıklaması kullanılmaz.

## Exact yerel DLL kanıtı

SDK8.0.428 NuGet.Common.dll raw SHA256280c339143bf998e8222e413c1f62dfab7475f33a5c480bad36122cc65faa99c. FileVersion6.11.2.1;ProductVersion6.11.2-rc.1+c754078ce0c9bba2fc03aa6fd45c1fd760c25a62.c754078ce0c9bba2fc03aa6fd45c1fd760c25a62.

Bu DLL çalıştırılmadı veya reflection ile yüklenmedi. System.Reflection.PortableExecutable.PEReader/System.Reflection.Metadata ile dosya metadatası, enum sabitleri ve IL byte'ları okundu. İnternetten veya paket kaynağından kod alınmadı.

NuGetFolderPath.MachineWideSettingsBaseDirectory=0. NuGetEnvironment.GetFolderPath(NuGetFolderPath),RVA134388,Windows dalında IL0032–0047 nested SpecialFolder.ProgramFilesX86=0'ı okur; boş/null ise ProgramFiles=1'e düşer. IL0051–0057 değeri ve NuGet sabitini System.IO.Path.Combine'a verir. Nested GetFolderPath(SpecialFolder),RVA134724,IL0023–002D PROGRAMFILES(X86),002E–0038 PROGRAMFILES için doğrudan System.Environment.GetEnvironmentVariable çağırır. İkisi yoksa Path.Combine'ın path1 girdisi null olur; bu ham hatanın tam parametresiyle eşleşir.

Aynı DLL'in CommonApplicationData=3 dalı PROGRAMDATA,boşsa ALLUSERSPROFILE okur. Bu iki değişken de eksiktir; mevcut ilk kusur giderilince aynı sınıfta başka null path üretmemek için aynı dar Windows nonsecret allowlist sözleşmesinde ele alınmalıdır.

P Start-Child319 Environment.Clear çağırır.320–322'deki yedi isimli allowlist bu dört değişkeni içermez.324 yalnız TEMP/TMP/USERPROFILE/LOCALAPPDATA/APPDATA/DOTNET_CLI_HOME/HOME'u PrivateRun'a yöneltir. Run-Tool restore için Extra={} verir. Dış operatörün bu dört parent değişkenini set etmesi veya PrivateParent'i kısaltması child'a taşınmadıklarından eksikliği kapatamaz. --configfile zaten özel açık config'tir; bu gözlem NuGet'in diğer machine-wide yol çözümleme gereğini ortadan kaldırmamıştır.

## LocalApplicationData ve cwd altında migration izi ayrı bağdır

NuGet.Common MigrationRunner.GetMigrationsDirectory Windows IL0007=SpecialFolder28(LocalApplicationData),0009=System.Environment.GetFolderPath,0018=Path.Combine(folder,NuGet,Migrations). Bu NuGetEnvironment'in doğrudan LOCALAPPDATA getenv dalı değildir. MigrationRunner.Run bu dizine1 ekleyip WriteAllText(empty) yapar. GetFolderPath boş dönerse Combine sonucu göreli NuGet/Migrations olur; iki farklı cwd altında sıfır bayt NuGet/Migrations/1 oluşması bu akışla tutarlıdır.

Exact yerel .NET8.0.34 System.Private.CoreLib Environment.GetFolderPathCore,RVA6819024,IL720 SHGetKnownFolderPath çağırır; başarısız HRESULT yolunda boş dize döndürür. Dolayısıyla LOCALAPPDATA=$PrivateDir environment ataması tek başına bu OS known-folder yolunun aynı özel köke çözüldüğünü kanıtlamaz. Boş dönüşün özgül Windows/token/profile nedeni mevcut logda yoktur. Dizin uzunluğu veya belirli bir registry davranışı kanıtlanmış sayılmaz.

Mevcut araç oturumunda yalnız standart path/env gerçekleri okundu: PROGRAMFILES=C:/Program Files,PROGRAMFILES(X86)=C:/Program Files (x86),PROGRAMDATA ve ALLUSERSPROFILE=C:/ProgramData vardır. Mevcut oturumun LocalApplicationData known-folder'ı broker sandbox özel köküdür. Bunlar başarısız SDK çocuğunun known-folder sonucu diye sunulmaz; onun boş sonucu göreli migration artefaktından çıkarımdır.

## Tek dar sonraki kapsam önerisi

Aynı tek PS1 için R3: yalnız Windows araç çocuğunun nonsecret platform dizin sözleşmesini tamamla. Dört açık isim PROGRAMFILES(X86),PROGRAMFILES,PROGRAMDATA,ALLUSERSPROFILE gerçek parent değerlerinden dar allowlist ile aktarılmalı; platform yol değerleri sıradan yerel mutlak dizinler olarak doğrulanmalı. Ortamın tamamını miras almak veya sırları içeren genel passthrough açmak gerekmez.

Aynı düzeltme diliminde private profile/AppData yerleşimi SDK başlamadan kurulmalı ve child'ın fiilî System.Environment.GetFolderPath(LocalApplicationData) sonucu boş olmayan, var olan, PrivateRun altındaki izinli mutlak yol olarak doğrulanmalı. APPDATA/LOCALAPPDATA getenv ile OS known-folder yolunun farklı API'ler olduğu korunmalı. Gerekli özel profil alt dizinlerinin kurulması tek başına başarı iddiası değildir; gerçek child known-folder bağı ölçülemiyorsa SDK başlamadan STOP. Güvenli private known-folder bağı mevcut native yöntemle sağlanamıyorsa CT yöntem kararına geri dönülür; gerçek kullanıcı profiline yazma veya kapsam genişletme sessizce kabul edilmez.

Bu, aynı üreticide operatör komutuna ekstra environment ekleme veya manual restore önerisi değildir. Üretici değişeceğinden kesin yeni P'nin tam bağımsız statik incelemesi ve bütün altı Faz0 yeni SHA'da gerekir. İlk başarısız M/run/private çıktı ve ilk migration izleri korunur; bu rapor hiçbir temizlik yapmadı ve temizlik komutu önermiyor. CT kaynakları/kanıtları koruduktan sonra yeni temiz M veya somut dosya listeli ayrı kontrollü hazırlığı yönetir.

## Bu incelemenin sınırı

P,SDK restore/build/test,host,HTTP veya üretici yeniden çalıştırılmadı. SDK DLL code yürütülmedi; metadata okunurken ilk PEReader method-extension çağrısı GetMethodBody adı çözümlemesinde hata verdi, ardından doğru PEReaderExtensions ile salt metadata okundu. Kaynak,commit,branch,queue,registry,global environment,SDK veya M'de dosya değiştirilmedi. Yalnız bu dış teşhis kaydı yazıldı. Fiilî model/effort unknown;istenen inherited/high. Son karar CT'nindir.
