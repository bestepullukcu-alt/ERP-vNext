# SDK02 seçili DLL kökeni için yöntem teklifi 14

**Karar durumu: NOT_DECISION_READY.** SOURCE21’deki D20-F1 açık. Mevcut self handle üzerinden tek bir Kernel32 sorgusu, üç ad için yüklü kopyaları gözleme olanağı verir. İlk çalışabilecek DLL giriş kodunun doğrulanmış dosyaya ait olduğunu kanıtlamak için ayrıca yükleyicinin seçimi bağlanmalıdır. Eldeki kaynaklar bu önkoşulu kapatmıyor. Sahip onayına sunulacak bir değişiklik henüz yok.

## Üç dosya ve ilk seçim

Aşağıdaki yollar pinli Python313 kurulumuna göredir. Bu çalışmada her dosyanın baytları yeniden okunup doğrulandı. PE32+ AMD64 başlıkları, olağan importlar, delay-import dizini ve export forwarder tablosu diskten okundu.

| Dosya | Bayt | SHA-256 | İlk yükleme bakımından bulgu |
|---|---:|---|---|
| DLLs/libcrypto-3.dll | 6021880 | 75495fe0e079ab00d49be740d3c710a0b94e3f74f9648cb7cc9f768fc7f52319 | Giriş RVA 4801. _hashlib.pyd, _ssl.pyd ve libssl-3.dll bu ada başvuruyor. |
| DLLs/libssl-3.dll | 1308920 | 8957182a9c385bfd9f3f790921de2ddc614cf91f99edbed4e9e5446a46504e32 | Giriş RVA 4246. Olağan import tablosunda libcrypto-3.dll var. |
| python3.dll | 72416 | a45d898ba8b796f1883fc2fcd55e4736163dfb7cea825d52e3477f1957dfb45a | Beklenen shim’de giriş RVA, TLS dizini boyutu ve olağan import sayısı sıfır. python313’e 902 export forwarder var. Bu özellikler alternatif bir python3.dll’ye taşınamaz. |

dynload_win.c 155–198 ve 209–236 seçim sırasını gösteriyor. İlk shared extension girişinde CPython, python313.dll’nin yanındaki python3.dll’yi tam yolla dener. Bu dal dönmezse uygulama dizininde basename ve sonra prefix/DLLs tam yolu denenebilir. Deneme durumu cache’lenir. Dış çağıran sonucu kullanmaz. Pozitif bir .pyd importundan sibling dalının başarılı olduğu çıkarılamaz. Seçili .pyd dosyalarının tam yoluyla birlikte kullanılan iki arama bayrağı da önceden yüklü TLS bağımlılıklarının hangi kopyalar olduğunu bildirmez.

## Olası gözlem izninin gerçek kapsamı

| Konu | Owner06 kapsamında mevcut | Yalnız incelenmek üzere fark |
|---|---|---|
| Doğrudan semboller | 18 CPython, 10 CRT, 8 Kernel32 | Tek Kernel32 export'u K32EnumProcessModules eklenirse 18/10/9 olur. 9 CRT IAT eşlemesi korunur. |
| Süreç ve handle | Mevcut Owner.retainedSelfHandle | Aynı SafeProcessHandle doğrudan geçirilir. Ek PID açma, çoğaltma, hak edinme, başka süreç veya helper kapsam dışındadır. |
| Anlık okuma | Bilinen HMODULE için GetModuleFileNameW | Self süreçte API'nin döndürdüğü **tüm** yüklü yürütülebilir modül HMODULE’ları ve yolları her örnekte geçici okunur. Windows veri dosyası biçiminde yüklenen imajları kapsam dışında bırakır. |
| Kalıcı çıktı | Mevcut sınırlı alanlar | Yalnız üç sabit adın aşama başına sayısı, pozitifse beklenen tam yolu/boyutu/disk SHA-256'sı, sabit uzunluklu aşama/hata sınıfı. Diğer ad, yol, adres, liste veya exception mesajı tutulmaz. |
| İlk eşleme | Mevcut LoadPinned yalnız CRT ve python313.dll için çağrılıyor | Üç yeni tam-yol yüklemesi ve referanslarının süreç sonuna kadar saklanması, ayrı bir davranış değişikliğidir. Sembol sayısı büyümese de TLS giriş kodları normal import zamanından önce çalışabilir. Bu kullanımın yeterliliği gösterilmedi. |

**Handle’ın dayanağı.** START-21 satır 5 ve HOST-INTEROP-21 satır 116–122 aynı Process nesnesini ve SafeHandle’ı bağlıyor. Pimli .NET Process.cs 1117–1120, 121–128 ve 1190–1209 yeni local process nesnesini, ilk SafeHandle erişimini ve saklamayı gösteriyor. Process.Windows.cs 354–357 ve 761–797’de varsayılan maskeye PROCESS_ALL_ACCESS veriliyor. ProcessManager.Windows.cs 239–248 geçerli handle’ı bu istekten döndürüyor. Başarılı olağan ilk açılışta istenen haklar PROCESS_QUERY_INFORMATION ve PROCESS_VM_READ'i kapsar. Sonraki gözlem mevcut handle'ı kullanabilir. Bu bir kaynak çıkarımıdır. Gerçek bir süreç handle’ı veya hak maskesi ölçülmedi. Geçersiz handle, erişim reddi veya sorgu hatası STOP sonucunu gerektirir. Pimli .NET kaynağı önceden tam gövde olarak saklandığından ikinci kez indirilmedi.

**Önerilen sınırlar.** Yalnız native x64 self. K32 ABI’si Win32 BOOL, mevcut HANDLE, pointer genişliğinde HMODULE dizisi, DWORD bayt kapasitesi ve çıktı DWORD gerekli bayt sayısıdır. Örnek sabit üst sınır 1024 üye, dolayısıyla 8192 bayttır. Başarısız/boş sonuç, kapasite aşımı, sekize bölünmeyen boyut, null veya yinelenen HMODULE varsa STOP. Kapasite büyütme turu yoktur. Her üye için var olan GetModuleFileNameW yordamıyla yeniden kullanılan 32768 WCHAR tampon yeterli olmalı. Dönüş 0 veya kapasiteye eşitse STOP. Uzunluk, sonlandırma ve tam yol doğrulanmalı. Seçili üç dosya bakımından farklı, kısa adla çözülemeyen veya muğlak yol STOP üretir. Başka imajın yolunu ayırt etmek mümkün değilse eksik sayım kabul edilemez. Dönen HMODULE’lar ödünçtür. Kapatılmaz veya serbest bırakılmaz.

Her gerekli sınırda ardışık iki tam gözlem karşılaştırılabilir. HMODULE ve yol eşlemeleri sırasız ve aynı olmalı. Geçici saklama her üyenin adresi ve yol özetiyle sınırlandırılabilir. Beklenen boş başlangıçta üç sayı sıfır, erken yüklemeden sonra veya seçili doğal yüklemeden sonra üç sayı bir olmalıdır. Gözlemler değişirse STOP. Başlangıç, olası ön yükleme sonrası ve seçili olağan importlar sonrası toplam en çok altı enum çağrısı ve 6144 yol sorgusudur. Bunlar ek süre sağlamaz. İlgili mevcut deadline aşılırsa STOP. Bu sınırlar çalıştırılarak ölçülmedi. Microsoft, liste çağrı sırasında değişirse başarılı dönüşte dahi yanlış bilgi verilebileceğini belgeliyor. İki eşit sonuç kararlılık belirtisidir. Aradaki zamanı kilitlemez. [Microsoft EnumProcessModules sözleşmesi](https://learn.microsoft.com/en-us/windows/win32/api/psapi/nf-psapi-enumprocessmodules) · [Microsoft GetModuleFileNameW sözleşmesi](https://learn.microsoft.com/en-us/windows/win32/api/libloaderapi/nf-libloaderapi-getmodulefilenamew)

## İlk initializer öncesi çözülmeyen bağ

Olası erken yükleme sırası, mevcut python313.dll doğrulamasından sonra, Py_InitializeFromConfig dahil herhangi bir seçili extension girişinden önce, sibling shim ile libcrypto ve ardından libssl için üç pinli tam yolu kullanmaktır. Her disk pini ilk eylemden önce kontrol edilmeli. libssl, libcrypto kökeni bağlanmadan yüklenmemelidir. Her başarılı yüklemenin dönen handle'ı ve referansı süreç sonuna kadar tutulur. Yükleme veya kontrol hatasında olağan importa devam edilemez. Erken yükleme başlangıç durumunu ve yükleme zamanını değiştirir. Var olan LoadPinned, dosyayı okur, LoadLibraryExW çağrısını yapar, sonra handle yolunu alır (HOST 154–164). Kontrolün bu sırası, yükleyicinin yanlış bir ilk kopya seçmesini önlemez.

Eksik delil seçili PowerShell uygulamasında, ilk eşlemeden **önce**, doğrulanmış tam yolun ve libssl’nin basename bağımlılığının tam olarak beklenen imajı seçeceğini gösteren sınırlı yükleyici sözleşmesidir. Aynı bağ, elde tutulan sibling shim için CPython’ın ilk dalının başarıyla döneceğini veya iki alternatifinin başka bir imaj başlatamayacağını açıklamalıdır. Kurulum yolu + disk SHA, başarılı iki anlık sayım ve sonraki GetModuleFileNameW buna yetmiyor. Bir disk eşleşmesi, bellekteki bütün baytların disk ile aynı olduğunu da göstermez. Seçili ordinary host’ta yanlış DLL görüldüğüne dair bir gözlem yoktur.

Ek yerleşim sorunu da doğrudan kaynakta görülüyor. HOST 372–396 ve SUPERVISOR 47–51,330’da ilk Python başlatması, importlar ve payload var. Mevcut tek PyRun_StringFlags çağrısı importlarla payload arasında host'a kontrol vermiyor. İmportlar sonrasındaki gözlem ileride bir **ön** kapı olacaksa, kaynak incelemesi bu zaman sınırını aynı iş parçacığında açıkça kurmalıdır. Tek çağrıdan sonra alınan son fotoğraf önkoşul sayılamaz. Yeni callback, ayrı iş parçacığı veya genel modül listesini kalıcılaştırma bu teklifin parçası değildir.

**Sonraki tek adım.** İki bağımsız inceleyici, bu üç dosya için seçili host’un yönlendirme/aktivasyon bağlamı ve mevcut yükleyici semantiğinden ilk eşlemeyi önceden bağlayan bir kanıt çıkarılabiliyor mu sorusunu değerlendirsin. Özellikle sibling denemesi ve libssl → libcrypto bağını ayrı doğrulasınlar. Bu sağlanabilirse gözlem ve gerçekten gereken erken yükleme/retention farkı aynı dar karar metninde yeniden ölçülebilir. Şu anda tek API veya üç ön yükleme için onay istemek F1’i çözmez.

## Yetki ve ölçüm sınırı

Tek kullanılmamış SDK02 slotu, 900/840/960 saniye, preflight 45, çağrı 10, poll 45, raw/wire ayrı 16 MiB, caller 25000 UTF-16, açık I/O tepe 8, close sonrası 247 ve 958000/959000 ms koşulları devralınır. Source07 119 koruma mantığı ve payload AST’si SOURCE21'e aittir. Burada candidate yazımı veya yürütüm yapılmadı. A2 ve GO üretilmedi. Çalışma yalnız mevcut dosyalar, seçilen üç PE ve iki resmi HTTP gövdesiyle yapıldı. Talep edilen gpt-6.2-astra HIGH. Gerçek model, efor ve platform kimliği ölçülmedi.
