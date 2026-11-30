# PVG AC-45 R1 · Bağımsız kaynak incelemesi 01

**UYGUN DEĞİL.** Dondurulmuş kaynakta **2 kritik ve 3 diğer engelleyici** olmak üzere **5 açık bulgu** var. İki kritik bulgu, sürüm sorgusu ve scratch yazımının yetki bağını etkiliyor. Eski NEG01 kaydında geçerli çift sayısı 0/8. R1 için sekiz çift henüz ölçülmedi.

İş paketi `WP-0230-DL12-ACL-NEG-01-R1`. İnceleyen `/root/pvg_acl_neg_r1_source_recovery_review_01`, ayrı yazar `/root/pvg_acl_neg_r1_preparation_recovery_01`. İstenen model/efor `gpt-6.2-astra/high`. Fiilî ayar için bağımsız ölçüm yok, `unknown`. Bulgular dondurulmuş dosyalardaki satırlara aittir.

## Açık bulgular

### F1 · Manifest özeti boşken yürütücü doğrulamayı atlıyor

**Kritik** · run_matrix.py · 49, 51, 322, 325, 326, 410, 423.

325. satırda boş dizge her karar metninde bulunur. 326. satırın çağırdığı read_json, 51. satırda özeti yalnız doluysa karşılaştırır. Diğer pinleri aynı, hazırlanmış manifest bağı farklı bir Root kararı ve boş manifest özeti birlikte yürütücünün karar kontrolünden geçebilir. Altı dosyanın yerel manifestle eşliği bunları Root kararına bağlamaz. Sürüm sorgusu ve ilk scratch kaynak yazımı, gözlemcinin kendi karar denetiminden önce gerçekleşir.

### F2 · Kararın olumlu mu olumsuz mu olduğu ayrıştırılmıyor

**Kritik** · run_matrix.py; observe-case.ps1 · run_matrix.py:319–326, observe-case.ps1:16–24.

İki giriş de sabit yolu, sağlanan karar özetini, statü/faz satırlarını ve metindeki bağımsız alt dizeleri arar. Aynı kimlik ve pinleri içeren kararda “MEASUREMENT GO withheld” yazması bu koşulları sağlar. Böyle bir kararı gözlemlemedim. Kaynak, verilmiş bir onayla açık bir ret arasındaki farkı zorlamıyor. Gözlemci ayrıca özeti 18. satırda alıp kararı 19. satırda ayrı okumada çözümlüyor. İki okuma arasında baytlar değişirse incelenen içerikle ölçülen özet de ayrışır.

### F3 · İlk kimlik olayında bilinen satır ve çağrı bağlamı kaybolabiliyor

**Engelleyici** · observe-case.ps1 · 49, 51, 68, 71, 78, 103, 250, 288, 291, 303, 332, 397, 427, 430, 433, 436, 446.

Son CIM satırı aynı sahipli sürecin hâlâ mevcut olduğunu gösterirse 433. satır absence=false yapar, 436 ise Gap fonksiyonuna yalnız metin verir. Başka hata yoksa ilk kalıcı ErrorRecord 51 ve 71–78 yoluyla context=null saklar. O sırada alınmış satır, tam anahtar, eksik alan listesi, aşama ve sorgu bilgisi vardır. 288/291 de edinilmiş sıraları bağlamsız bildirir. 303 ve 430 sorguları atarsa dış catch, eldeki beklenen kimliği/callsite bilgisini iletmez. Listener/STOP hedefli sorguları 303 ve 332 bağımsız sorgular olduğu halde Identity-Context önceki genel poll zamanını ve sıra numarasını kullanır. Ayrı olay satırları aynı kaydı tekil ve kalıcı olarak bağlamaz. STOP yine oluşur.

### F4 · Tek taramadaki çelişen PID satırı sessizce ezilebilir

**Engelleyici** · observe-case.ps1 · 251, 252, 258, 264, 267, 283, 284, 285.

252. satır aynı sayısal PID için son satırı saklar. Önce farklı CreationDate, sonra bilinen tuple ile eşleşen satır döndüğünde sahipli-tuple yenilemesi yalnız sonuncuyu okur. Alt süreç taraması zaten sahipli PID için iki ham satırı da geçer. Hiçbir gap veya ilk hata yazılmadan bilinen bir kimlik çelişkisi kaybolabilir. Bu, giriş dizisi için statik karşı örnektir. Tarihsel Windows sağlayıcısının böyle satırlar döndürdüğü iddia edilmiyor.

### F5 · Yürütücünün ilk üst düzey hatası kaynak hashinden sonra kalıcılaşıyor

**Engelleyici** · run_matrix.py · 507, 508, 510, 511, 512, 513, 516, 518.

Çalışma aşamasındaki bir doğrulama ilk kez hata verirse traceback 508. satırda bellekte tutulur. 511 önce dosyanın stat/RAW/LF hashlerini okur, 513 sonra FIRST-UNEXPECTED-STOP.json dosyasını açar. Normal bir okuma exception’ı yakalanır ve ilk metin korunur. Ancak hash okuması tamamlanmadan kesinti gerçekleşirse bu üst düzey hatanın kalıcı ilk kaydı yoktur. Bu sıra SOURCE02’den devralınmıştır. Komut yakalama fonksiyonunun ayrı erken kaydı ve PowerShell ErrorRecord akışı bu üst düzey doğrulama hatasını kapsamaz.

## Kaynak ve kanıt bağı

| İncelenen dosya | Bayt | SHA-256 |
|---|---:|---|
| FROZEN-R1-PREPARATION-SOURCE-01.zip | 187107 | `3747eb5fe61b9a8e0ef04651f34d46d45df22563f001ac4045f956a7aaa5460e` |
| run_matrix.py | 40763 | `f47c2baecd28d73c6f9bdf6d76caebd776d42b8a155796440c34e32682b69dbb` |
| observe-case.ps1 | 42074 | `2852a3e4e516cb270c16c8fe99dddf67228983125d986fb7a334e80568cf383c` |
| portable_metadata.py | 13339 | `f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634` |
| SOURCE02-TO-R1-FULL-01.diff | 51689 | `5d17bfeff7f75cbad2892e2a22afe8d3046e59506abfd5c2726e2473d801b703` |
| R1-SOURCE-AST-IMPORTS-01.json | 20217 | `a492f97a891a546e0061112f9d6c96bed5930b0e8622e0a5e6015be4df3a5d56` |
| PREPARED-SOURCE-MANIFEST-R1-01.json | 12821 | `113ad6ad279396ffae3aff5f8052c9b6afe9dbb571a94a87962c597f4de964ee` |
| AUTHOR-HANDOFF-R1-PREPARATION-01.md | 2278 | `ef865ab140fa8cbf00b2c2b11e6190c98690203173a646394fdcd690fe289ad9` |

Tüm 15 ZIP üyesini diskteki karşılığıyla bayt düzeyinde karşılaştırdım. SOURCE02’nin üç özgün dosyası önceki HIGH paketindeki kaynaklarla eş. İki sürümden yeniden üretilen tam diff 51.689 baytta eşleşti. Metadata ayrıştırıcısının bütün baytları aynı. Python AST karşılaştırmasında yürütücünün yalnız `main` ve `ancestors` işlevleri değişmiş. Modül düzeyindeki sabitler ayrıca incelendi. Yürütücünün proje içi tek Python içe aktarımı `portable_metadata.inspect_build`. AST komut ve tür envanteri, dosya listeleri, veri JSON’ları, kesinti arşivi, tam manifest ve devir notu birlikte okundu. Ek JSON her dosyanın bayt/özet bağını içerir.

Karar zincirinde rev23 hazır/onaylı MOD-0230 pack, PVG domain-config, AGENTS ve ilgili kurallar, SOP/kart, 200 satırlık v1.3, PREPARATION-GO, sürdürülen iş kaydı ve Root’un native API kaynak değerlendirmesi esas alındı. v1.3 `c8bb6b37bbcf9cb110f7d024db42f0f069165551` sürümünde 43.031 bayt ve `39126ed975baa417d249494922c6f2b8b1f158f4906662ec4970fe9c629dcd76`. Hazırlık kararı `84bb487053ce81b27f3f692231d9593682340806` sürümünde `c1a65926e3a90248090d9b2f16f0ece3d51f4bcd4af4a2dcfba70c9ef6945c7a`. Tarihli Root devam kaydı `275717460b78af1c20320a057de701f42b0561d2`. Kaynak G `c7d550e0d70c790dec042a941f66d596200f302c`, ürün F `c97efc9b3683f90dfa09650f9be875deb9b26cfc`. Eski HIGH02 prompt değerlendirmesini uygulama sonucu olarak kullanmadım.

Tarihsel ZIP’in 107 manifest girdisi, 44 canonical kaynak ve bunların blob kimlikleri, on hazırlık bağı ve matrisin sekiz case/ikişer stage yapısı doğrulandı. Binary ZIP için RAW `439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5` esas alındı. Kaynak44 bağı `102ace4faf1530a62e65d70c4576b79179927f404f59d83f7ad9310cc19d8b30`, matris `0be307caa613f0a3617590118400671f2971eeae0504d5a7b4dba84ba41a10d9`. Önceki CHECK02 actual0/integrity0 ve normal F hedef/full sonuçları kendi kapsamlarında kalır.

## Gözlemcinin incelenen yolları

489 satırın tamamını okudum. 86–120 satırları ham alanları, tam UTC tick değerini, isim/yol/PID/parent karşılaştırmasını ve seri hale getirilen tuple’ı tanımlar. 129–149 mevcut poll dizisinde ebeveyn zincirini, aynı-snapshot tam tuple’ı, başlangıç sırasını ve tutulmuş ebeveyn nesnesinin canlılığını denetler. 170–203 akışında nesnenin SafeHandle’ı alınır, başlangıç canlılığı kontrol edilir, aynı nesneden PID/start/image okunur, mevcut CIM satırı ve ebeveyn karşılaştırılır, son HasExited=false kontrolünden sonra kayıt kabul edilir. Ham CIM satırları poll başında alınır. Bu aralıkta CIM satırı yeniden karşılaştırılır. Yeni CIM sorgusu yapılmış sayılmaz. Native-CIM mikrosaniye karşılaştırması ile CIM-CIM tam tick karşılaştırması ayrıdır. MainModule için doğrudan tutulmuş handle ile image sorgu kanıtı ileri sürülmez.

207–223 ve 264–277 arasında eksik image istisnası yalnız owned-refresh yolunda kullanılır. Tek eksik alan, önceki tam canlı doğrulama, aynı açık handle, PID/ebeveyn/ad/tam CIM tick eşliği, HasExited, gerçek native exit UTC ve gözlem UTC’si denetlenir. Native exit, gözlenen yokluk veya son boş CIM sonucu üretmez. 285–289 ve 305–308 tarihsel/çıkmış parent veya listener kullanımını sınırlar. Son CIM ve TCP yokluğu 427–439’da ayrıca sorgulanır. Hedefli sorguların tanı bağları F3 kapsamındadır.

327–345 derinlik öncelikli temizliği doğrulanmış tuple, aynı registry nesnesi ve açık handle üzerinden yürütür. Sayısal PID ile yeni nesne açarak temizlik, adla veya tüm ağaçla sonlandırma bulunmadı. Registry birincil nesneyi ödünç alır. Kabul edilmeyen ikincil nesnenin edinim-hata temizliği 204–205’te, kabul edilenlerin son olgular sonrası dispose işlemleri 465–478’de izlenir. Birincil nesnenin tek sahibi launcher’dır. DTO ve native registry ayrıdır, SafeHandle’a ayrıca Dispose çağrısı yoktur. 68–85’te ilk ErrorRecord için FileMode.CreateNew ve Flush(true) kullanılmıştır. Kayıt/dispose hataları ayrıca ölümcül sayılır. Tanı bağlamındaki F3 ve yürütücüdeki F5 bu güvencenin sınırlarıdır.

Pasif CIM/TCP, testten önce iki watcher ve sekiz abonelik, 5.000 ms sınırı, tam bir testhost, yalnız loopback, yasak 27017/5000/5001/5011 portları, Mongo0 ve özel kök yaşam döngüsü korumaları kodda mevcut. 1–4 fixture0, 5–8 gerçek oluşturma/silme/nihai yokluk ister. Ölçülmüş bir durum veya alt-poll süreçlerin matematiksel yokluğu iddia edilemez.

## Yürütücü, ayrıştırıcı ve sekiz vaka

Yürütücünün 541 ve ayrıştırıcının 283 satırını okudum. Matris doğrudan argv dizileri, özel dosya yolları ve çalışma dizinleri taşır. Çocuk ortamındaki 21 Git değişkeni, gerçek profil, offline cache içerik özeti, gerçek scratch dal/HEAD/ağaç, 44 RAW kaynak ve 546 etkili girdi için kontroller bulunur. İki özgün izinli kaynakta CASE-SPEC’in tekil span’ı kullanılır. Özgün RAW saklanır ve RED tamamlanınca tam RAW geri yüklenir. Önceki 456 başarılı/35 tam alt küme kanıtı F’dedir. Yeni G tam süit çalışması yoktur.

| Vakalar | Hedeflenen assertion |
|---|---|
| NEG01–02 | Windows argümanında bulunmama, Unix argümanında bulunma |
| NEG03–04 | Göreli binary ret ve varsayılan 27017 portu ret |
| NEG05–06 | Gerçek dizin denial ve gerçek scanner denial |
| NEG07–08 | Gerçek re-read çiftinde sıralı DACL binary eşitliği ve protected-bit denetimi |

G kaynağında gerçek çift önce gelir. Dört bağımsız ikili AI vektörü aynı fiziksel DACL/ControlFlags bloğundan geçer. AI 1→0 için marker ve aynı assertion tanığı içeride kontrol edilir. Yeni kopya comparator, test veya dokuzuncu vaka bulunmadı. Parser PE CodeView GUID/stamp/age ve portable PDB kimliğini, gerçek ham kaynak belge checksumlarını, tek metodu ve geçerli statik IL/sequence-point aralığını bağlar. RED, güncel assertion ve gerçek TRX stack’i ile aynı test exit1 ve aynı TRX classifier1 ister. GREEN için yeni derleme, aynı hedefte 1 Passed/0 Failed/0 Skipped, test0/classifier0 ve temiz son durum gerekir. Başarılı testte dinamik stack uydurulmaz. Sonraki vakaya yalnız iki aşama bitince geçilir.

## Ölçüm sınırı

Bu inceleme yalnız dondurulmuş kaynak ve kayıtlar üzerinde yapıldı. Altı dosyalık çalışma girdisine, kesinti kopyasına, repoya veya Git’e yazılmadı. Dış E dizinine bu rapor ile eşlik eden kanıt JSON’u yeni oluşturuldu. SDK, uygulama, ayrıştırıcı, test, classifier, CIM/TCP/FSW gözlemcisi veya kapı çalıştırılmadı. İlgisiz tarihsel büyük belgelerin tüm satırlarına semantik denetim uygulanmadı. Yeni 8×546 fiziksel tarama veya cache ölçümü yapılmadı. Root’un önceki ölçüm tarihi yeni çalışma zamanı kanıtı oluşturmaz. Loaded CLR, Windows getter/erişim/temizlik davranışı, gerçek zamanlama ve yeni test sonuçları ölçülmedi. Kaynak kapanışı, MEASUREMENT GO, bağımsız E2 ve operasyonel E4 için bu kayıtla karar verilmedi.
