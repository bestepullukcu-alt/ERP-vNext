# R3 yöntem yeniden değerlendirmesi — bağımsız salt okunur inceleme

Tarih: 2026-11-26. İnceleyen: `/root/pvg_s86_r2_review`; yazar ve CT operatöründen ayrı. İstenen model/effort: inherited/high; fiili model/effort: unknown. Bağlı ham kanıt: `R3-METHOD-REASSESSMENT.proof.json`, SHA256 `5fca8fc75ecc7371d4bc2e3a55037cdf890e7866136a73d5e1c7e80a3a3787e3`.

**Sonuç: aşağıdaki tek sınırlı R3 yöntem önerisi UYGUN. Bu bir kod GO, yeni P statik hükmü, runtime GREEN veya kabul değildir.** R2'nin ilk gerçek Collect denemesi SDK restore sırasında durdu; başarısız M1 ve ham kanıtlar korunmalıdır. R3'ün amacı ürün davranışını değiştirmek değil, aynı tek PS1 içindeki Windows SDK alt süreç ortam sözleşmesini doğru kurup SDK'dan önce gerçek yerel gözlemle doğrulamaktır.

## 1. Sabit kaynak ve gerçekleşen hata

Donmuş P `c77ddc0b14eacbdc6e97379d0bcea039aa7743a0`; tek PS1 SHA256 `83ad4614ee4f99fb9d825aa833441fae4a33a9310f83622e862a0a936b226345`, 95007 bayt/1642 LF. Kaynak kopyası `PRODUCER-CANDIDATE-R2-01/measure-native.ps1`. M1 commit `22d30cc75b75215c6efc3094cebe0ef9c0c470b6`, tree `4065b3e81dc01e8db8c4be608ad0c9fd5888aeb5`.

`RUNTIME-01.capture.json` runner exit2 ve tamamlanmış run-record bulunmadığını gösteriyor. Gerçek attempt-index ilk hata `16/TOOL_EXIT_restore_api`, aşama `tool-exit:restore_api`, cleanupError null. Yalnız `sdk` (--version, exit0) ve `restore_api` (exit1) süreçleri var; host/test/HTTP adımına gelinmemiş, samples/builds/authSentinels boş ve finalListeners `[]`. Restore ham stdout/stderr ve SDK ham streamlerinin byte/hash değerleri attempt-index ile bağımsız karşılaştırıldı; hepsi eşleşiyor. Restore stdout NuGet.targets(174,5) üzerinden `Value cannot be null. (Parameter 'path1')` bildiriyor; bu konum RestoreTask çağrı yeridir, tek başına kök neden satırı değildir.

M1'de restore zaman aralığında iki gerçek sıfır bayt `NuGet/Migrations/1` oluştu: repo kökü ve API proje cwd'si. İkisinin SHA256'sı `e3b0c44298fc1c149afbf4c8996fb92427ae41e4649b934ca495991b7852b855`. Run output ve bu iki dosya korunuyor; bu inceleme silmedi/taşımadı. Son salt okunur Git ölçümünde M1 tracked diff boş, ignored bin/obj boş; yalnız başarısız out ve iki migration marker untracked. P HEAD aynı ve P status boş. `RUNTIME-01-POST-FAILURE-PROCESSES.json` önceki süreçlerin bulunmadığını ve port örnekleminin boş olduğunu bildiriyor; bu sürekli port yokluğu iddiası değildir.

## 2. Kanıtlanan temel hata ve ikinci yolun sınırı

P satır310–338 `Start-Child` gerçek ortamı temizliyor (319), yalnız yedi OS değişkenini kopyalıyor (320–322), sonra USERPROFILE/LOCALAPPDATA/APPDATA/HOME/CLI/TEMP'i tek düz PrivateDir yapıyor (324). `PROGRAMFILES(X86)`, `PROGRAMFILES`, `PROGRAMDATA`, `ALLUSERSPROFILE` bu ortamda yok. Operatörün yalnız parent ortamına bunları eklemesi, aynı P tarafından tekrar silinir.

Yerel SDK8.0.428 NuGet.Common/Configuration/Build.Tasks DLL'leri ürün sürümü ve hash ile sabitlendi; NuGet commit `c754078ce0c9bba2fc03aa6fd45c1fd760c25a62`. NuGetEnvironment CoreCLR dalı ProgramFilesX86/ProgramFiles için ortam değişkenlerini okur; ikisi de yoksa machine-wide settings tabanı null olur ve `Path.Combine(...,"NuGet")` null path1 alır. Yerel NuGet.Common ikili dosyasında ilgili environment literal'i de gözlendi. [NuGetEnvironment sabit kaynak](https://raw.githubusercontent.com/NuGet/NuGet.Client/c754078ce0c9bba2fc03aa6fd45c1fd760c25a62/src/NuGet.Core/NuGet.Common/PathUtil/NuGetEnvironment.cs).

Explicit NuGet.Config bu başlatmayı kaldırmaz: RestoreAsync machine-wide settings nesnesini kurar; onun constructor'ı machine-wide config dizinini hemen hesaplar. Bu, kaynaktaki ortam temizleme ile gerçek null-path hatası arasındaki somut bağdır. R3'ün en az ProgramFiles girdilerini PS1 içinde doğru taşıması gerekir. [BuildTasksUtility](https://raw.githubusercontent.com/NuGet/NuGet.Client/c754078ce0c9bba2fc03aa6fd45c1fd760c25a62/src/NuGet.Core/NuGet.Build.Tasks/BuildTasksUtility.cs), [XPlatMachineWideSetting](https://raw.githubusercontent.com/NuGet/NuGet.Client/c754078ce0c9bba2fc03aa6fd45c1fd760c25a62/src/NuGet.Core/NuGet.Configuration/Settings/XPlatMachineWideSetting.cs).

Ayrı migration yolu Windows LocalApplicationData known-folder sonucunu kullanır; boş sonuç `NuGet/Migrations` göreli yoluna dönüşebilir. Kaynak, gözlenen cwd marker'larını açıklar. Ancak başarısız SDK çocuğunun o anki native HRESULT'u kaydedilmedi; rapor bu tam tarihsel değeri ölçülmüş saymaz. [MigrationRunner](https://raw.githubusercontent.com/NuGet/NuGet.Client/c754078ce0c9bba2fc03aa6fd45c1fd760c25a62/src/NuGet.Core/NuGet.Common/Migrations/MigrationRunner.cs).

Gerçekteki SDK CoreLib **8.0.34**, ürün commit `b455eab3a099cbec2bbd8e5b1b4703177c325284`, DLL SHA256 `fcadcc41a95cd1dfc9116b336ef83ca4e9545850a42860b32e010f360ee490ce`. Bu sürüm Windows GetFolderPathCore içinde flags0/token0 SHGetKnownFolderPath çağrısı başarısızsa boş sonuç döndürür. .NET10 PowerShell managed-folder sonucu, bu SDK8 davranışının kanıtı sayılamaz. [Gerçek CoreLib sürümünün Windows kaynağı](https://raw.githubusercontent.com/dotnet/runtime/b455eab3a099cbec2bbd8e5b1b4703177c325284/src/libraries/System.Private.CoreLib/src/System/Environment.Win32.cs).

Özel run yolu 215, config yolu 228 karakterdir; “run path >260, dolayısıyla yalnız kısaltma çözer” denemez. Bazı türetilmiş/native yollar daha uzun veya geçersiz olabilir. Yalnız yeni kısa parent ve aynı donmuş P ile tekrar deneme de ProgramFiles eksikliğini çözmez. Bu nedenle salt operatör yolu değişikliği yeterli değildir.

Önceki R2 statik incelemem yedi ölçüt/beş kanıt bağını kaynakta kapatmıştı; bu Windows SDK ortam bağımlılığını yakalamadı. O statik hüküm SDK çalışabilirliği kanıtı olarak genişletilemez. Bu yeni runtime bulgusu önceki R1'in aynı beş kanıt açığının yeniden gerçekleşmesi değildir.

## 3. Gerçek prototipler ve sürüm/bağlam sınırları

| Kanıt | Gözlem | Çıkarım sınırı |
|---|---|---|
| RUNTIME-01-ENV-PROBE / R3-WINDOWS-FOLDER-PROBE | PS7.6.9 / .NET10 managed Local/Roaming özel ortamda yol döndürebiliyor | SDK8 başarısını kanıtlamaz; managed fallback native başarısızlığı gizleyebilir |
| RUNTIME-01-KNOWNFOLDER-PROBE | Doğrudan flags0/token0 native çağrıda P benzeri düz/uzun profilde Local 800700CE, Roaming 80070003 | Başarısız tarihsel SDK çocuğunun HRESULT'u değildir |
| R3-SDK-LOCALS-PROBE | Mevcut SDK8, dört OS değişkeni ve hizalı AppData ile özel Local/Roaming altında gerçek migration/config üretti | Restore/build GREEN değil; bu komut first-use sentinel/config/marker yazdığı için salt yan etkisiz sorgu değildir |
| R3-PYTHON-KNOWNFOLDER-PROBE | İlk default bağlam + forward-slash profil: Local 80070003, Roaming0 | Başarısız prototip korunur, PASS diye sunulmaz |
| R3-PYTHON-KNOWNFOLDER-PROBE-02 | Yetkili native bağlam + canonical backslash kısa hizalı profil: pinned64-bit Python'dan Local/Roaming HRESULT00000000, tam beklenen mevcut özel yollar | Birleşik yöntemin uygulanabilirliğini gösterir; bağlam veya slash tek başına neden sayılmaz; gelecekteki P'nin kendi gözlemi yerine geçmez |

Son prototip09:41:05.3093161–09:41:05.4268913Z; gerçek argv `python -I -B -c` stdlib ctypes, Local GUID `F1B32785-6FBA-4FCF-9D55-7B8E7F157091`, Roaming GUID `3EB685DB-65F9-4CF6-A03A-E3EF65729F3D`, flags0/token0, Shell32 ve CoTaskMemFree. Ham çıktıda pointer_bits64 ve iki tam özel yol var. SHA256 `eb04f6aa584b6fb5564e4467de294573bc68ac6b535d1cf9ef74f5bbfdc9c280`. Bu adım SDK/producer/restore/build/test/host çalıştırmadı.

## 4. Tek önerilen en küçük R3 değişikliği

İzinli değişiklik aynı `measure-native.ps1` ile sınırlı kalmalı; ürün, guard, CI, ledger, pack/domain, yardımcı dosya, Ocelot veya SDK kurulumu eklenmemeli.

1. Start-Child ortamı temizleme yaklaşımını koruyup yalnız dört bilinen, gizli olmayan OS dizin girdisini taşı: `PROGRAMFILES(X86)`, `PROGRAMFILES`, `PROGRAMDATA`, `ALLUSERSPROFILE`. Kaynak değerler için nonempty, canonical absolute existing-directory denetimi yap; gerçek OS kaynağından gelmeli. Bütün parent ortamı veya remote credential/GIT_CONFIG/proxy değişkenleri geri alınmamalı. Kayıt yalnız seçilmiş güvenli girdileri kapsamalı.
2. Operatör yeni kısa private parent'ı V kökü altında atamalı. PS1 canonical private profile kökünde gerçek `AppData/Local` ve `AppData/Roaming` dizinlerini oluşturmalı; APPDATA/LOCALAPPDATA bu karşılıkları göstermeli. USERPROFILE/HOME/CLI/TEMP özel run alanında kalmalı; gerçek kullanıcı AppData'sına fallback kabul edilmemeli. Kısa yol, aşağıdaki gerçek önkoşulun yerine geçmez.
3. **Herhangi bir SDK çocuğundan önce** aynı Start-Child yolundan pinned Python `-I -B -c` ile tek stdlib ctypes known-folder önkoşulu çalıştırılmalı. Child env, architecture/token ve yetkili native bağlam SDK için kullanılacaklarla aynı olmalı. Shell32 GUID/flags0/token0 yukarıdaki gerçek SDK8 kod yoluyla eşleşmeli. İki gerçek HRESULT0 ve tam beklenen canonical absolute existing-private Local/Roaming yolları şart olmalı; boş, farklı, gerçek kullanıcı veya göreli yol fail-closed olmalı. OS değişkenleri ve private dizin hazırlığı da SDK'dan önce doğrulanmalı. Böylece koşul başarısızken SDK/NuGet cwd'de migration yazmaya hiç başlayamaz.
4. Gerçek probe process kimliği/cwd/exe/argv, started/finished, exit ve iki stream hash/length mevcut indeks düzenine bağlanmalı; gerçek HRESULT/path çıktısı saklanıp edinilen byte'lardan değerlendirilmelidir. Dıştan verilmiş bir boolean veya yalnız sayaç kabul edilmemeli. Offline doğrulama aynı raw/hash/process zamanını, GUID/flags/token/bits/path ilişkisini ve probe completion < ilk SDK start sırasını tekrar kontrol etmeli. Canonical expected-process setine tam bir probe tag eklenmeli. Ham acquisition → persist → offline bağının tamamı korunmalı.
5. API/Gateway/SDK cwd ve sabit restore/build/test argv değişmemeli. Mevcut explicit boş-feed/config/cache restore sınırları korunmalı. Ek SDK `nuget locals` ön adımı eklenmemeli: native Python burada yeterli ve daha küçük; SDK locals ayrıca first-use yazıları yapıyor. Yeni helper dosyası, paket, ağ engelleme sistemi veya sürekli izleme gerekmiyor.

Bu önkoşul mevcut gerçek WinAPI davranışını erken ölçer; Windows veya SDK'nın gelecekte her yan etkisini kriptografik olarak kanıtladığı, OS seviyesinde ağ kapandığı veya token/portların sürekli izlenmiş olduğu iddia edilmez. Runtime sınırı mevcut süreç/env + offline cache + loopback kapsamıdır. ACL inheritance gerçekte false/protected değilse protected=true yazılmaz; güncel gerçek principal/Allow denetimi korunur.

## 5. R3 yönetişim ve yeniden doğrulama sınırı

SOP28.2 satır1825–1838 aynı root cause iki ardışık rework turunda kapanmadığında default escalation öngörür. Burada o eşik kanıtlanmış değildir: R2 kaynakta eski yedi/beş bağları kapattı, ardından ilk gerçek SDK çalışması yeni ortam sözleşmesi kusurunu gösterdi. “İki başarısız teslim = iki aynı nedenli rework” denemez.

Bundan ayrı olarak gerçek `scripts/ct_queue.py` satır509–535 mekanik `n>=3` için karar kaydı ister. Satır1047–1056 varlığın yeterli olmadığını, tek resolved status gerektiğini;1251–1267 tek `work_packages` alanının exact retry ID'yi kapsamasını ve `@commit` verilmişse aynı kayıt byte'larının bağlanmasını zorunlu kılar. Dolayısıyla Root kendi gerçek çözüm kararını, `docs/records/decisions/...` altında tek `status: decided|approved` ve exact `work_packages: WP-0230-S86-PRODUCER-01-R3` bağını hazırlamalı; bu rapor o kararı veya kuyruk durumunu kendisi oluşturmaz. Çözümün yeterli olduğuna karar verme sorumluluğu CT'de kalır.

Yeni koddan önce normal DoR/discovery/kapsam/HIGH prompt/require/PQG ve CT GO bağları yeniden kurulmalı. Rutin aynı onaylı v3 kapsamına yeni bir insan onayı uydurulmamalı; önceki onayın kapsamı büyütülemez. Yazar tek PS1+Parser+tek yerel commit ile sınırlı kalmalı; native probe/SDK/runtime'ı yazar çalıştırmamalı.

Yeni P'de eski tüm yedi ölçüt, beş R2 kanıt bağı, W1 ilk gerçek normalStop'u retry'da ezmeme ve W2 gerçek ilk assertion/native-error aşaması ile ayrı cleanup kaydı korunmalı. Tam yeni P bağımsız statik incelenmeli; sonra yeni P hash'ine karşı altı gerçek hedefli RED yeniden üretilmeli. Eski altı R2 RED yalnız c77 P içindir. Bu altı offline olgu native SDK önkoşulunu çalıştırmaz; yeni gerçek Collect kendi probe kaydını edinmeden SDK çalışabilirliği kanıtlanamaz.

Başarısız M1/private/out/iki marker ve eski altı RED02 aynen korunmalı. Karar/gate/GO sonrasında aynı M commit/tree'den temiz yeni M2, yeni private parent/run ve yeni out kullanılmalı. M2 fiziksel kökü değişirse PID negatif JSON'un doğru baseline DLL/CIM argv/identity argv'si M2'ye yeniden bağlanmalı; yalnız owner15000→15001 tek farkı korunmalı ve yeni input manifest hash'i üretilmeli. Eski M1 DLL yolu aynen taşınırsa daha erken HOST_DLL hatası oluşabilir; bu geçerli PID RED sayılmaz. Yeni receipt/observation dizinleri ve yeni P'ye bağlı runtime talimatları bağımsız incelenmeli.

Runtime kapsamı onaylı v3'teki beş E3 ve yalnız read-only Options E4'tür. Önceki altı ACCEPTED/DL12 IN_PROGRESS ile operasyon kapalı sınırı değişmez. Yeni P'nin statik sonucu, yeni altı RED ve gerçek sınırlı runtime kanıtları olmadan GREEN veya kabul verilemez.

## 6. Bu incelemenin icra ve kanıt sınırı

İnceleyen repo/Git/queue/source düzenlemedi; producer, Parser, SDK restore/build/test veya host/HTTP çalıştırmadı. Salt okunur kaynak/DLL metadata/registry/native-folder tanısı ve dış E raporları kullanıldı. Önceki küçük platform probe'ları yalnız dış E çalışma alanında PowerShell/.NET folder/WinAPI sorgularıdır; SDK sorgusunu Root ayrı yürüttü ve onun first-use yazıları açıkça sınıflandırıldı. Tüm seçilmiş dosya hash'leri, iki marker kimliği, gerçek ilk hata/stream eşlikleri, yerel NuGet/CoreLib pinleri, prototip hash'leri ve son M/P salt okunur durumları bağlı proof içindedir.
