# PVG AC-45 R1 · Bağımsız kaynak incelemesi 04

**UYGUN. Beş bulgu kapandı. Açık kritik ve diğer engelleyici sayısı 0/0.** Bu karar yalnız aşağıda özetleri verilen dondurulmuş 04 kaynakları için geçerlidir. R1’de sekiz ölçüm çiftinden hiçbiri çalıştırılmadı.

İş paketi `WP-0230-DL12-ACL-NEG-01-R1`. Ayrı yazar `/root/pvg_acl_neg_r1_preparation_recovery_01`; bağımsız inceleyen `/root/pvg_acl_neg_r1_source_recovery_review_01`. İstenen model/efor `gpt-6.2-astra/high`, fiilî ayar ölçülemedi (`unknown`). Girdi olarak önceki ham 03 rapor ve kanıtı ile Root’un `20ce1ea6f81c4d632665dbe43ec51dae42dc692d` sürümündeki 03 değerlendirmesi okundu.

## Son açık bulgunun kapanışı

Önceki karşı örnekte runner 488 veya 532 beklenen kaynak baytlarından sapmayı bizzat saptadığı halde ilk hata kaydına eski mutasyon bayrağını taşıyabiliyordu. 04’te ortak üst hata yakalayıcısının ilk üç komutu kaynak ve AST üzerinden ayrı ayrı doğrulandı.

| Satır | Gerçek işlem |
|---:|---|
| 556 | Asıl traceback alınır. |
| 557 | Güncel içerik sınıflaması koşulsuz `None` yapılır. |
| 558–559 | İlk kayda konacak durum kopyalanır. |

Bu noktada dosya yeniden okunmaz. 561–566 çekirdeği create-new, flush ve fsync ile kalıcılaştırır. Çekirdek yazımı başarısız olduğunda 593–608 yedek kayıt için aynı güncel durumu kullanır. Tarih ve özet taşıyan `last_verified_source` önceki gözlemdir. `source_write_status` son yazım işleminin durumudur. 570–589’daki kaynak hash’i ve hedef RAW yollarının ayrı stat gözlemleri ilk çekirdeğin ardından gelir. Erişim veya metadata hatası dosyanın yokluğu olarak yazılmaz. Böylece doğrudan kısmi yazım, başarısız restore ve sonradan tespit edilen kaynak uyuşmazlığı için önceki karşı örnekler kapanır.

## Bulguların sonucu

| Bulgu | Kaynak | Kapanış |
|---|---|---|
| F1 | runner 49–52, 335–348 · observer 19–25 | Her iki dış SHA zorunlu 64 küçük hex. Gerçek manifest04 ve karar baytları, yazım ve SDK işlemlerinden önce karşılaştırılıyor. |
| F2 | runner 316–342 · observer 22–43 | Aynı karar baytları hem hashleniyor hem kesin UTF-8 çözümleniyor. İlk sınırlı bloktaki yedi tekil isimli değer, açık MEASUREMENT_GO ve kaynak pinleri gerekiyor. |
| F3 | observer 87–104, 121–203, 269–289, 430–469, 482–500, 586–606 | İlk kimlik olayı gerçek query sıra/başlangıç/bitiş/aşama, ham aday ve varsa beklenen tuple ile bağlanıyor. Önceki genel poll ayrıca etiketleniyor. |
| F4 | observer 205–242, 390–404, 455–459, 518–525, 593–599 | İlgili PID’nin tüm satırları gruplanıyor. Çelişkili/çifte satır kimlik kabulünden önce durduruluyor. |
| F5 | runner 414–416, 436–465, 474–482, 488, 532, 555–590, 593–608 | Geçmiş doğrulanmış içerik ile olay anındaki içerik ayrılıyor. Her ortak üst STOP’ta traceback alındıktan hemen sonra current_source_is_mutant=None olur. Çekirdek ve yedek kopya bu durumu taşır. Kaynak hashleri ve RAW stat gözlemleri ayrı ve sonradır. |

## Bayt ve AST doğrulaması

| Dosya | Bayt | SHA-256 |
|---|---:|---|
| FROZEN-R1-PREPARATION-SOURCE-04.zip | 833892 | `7a6ec1a95d8eb3e80c9587ed561be07bc5021e53d3d51912ec74257413107029` |
| run_matrix.py | 47909 | `d97abd5d6cc67d153cf699b7c232e8298ffdfa520e23eab45555df4bc1c98bda` |
| observe-case.ps1 | 50957 | `5ee3fcdcbc8ba82f579af93d0c7aec1eb7d32183c788b705531a874bbfbe06f3` |
| portable_metadata.py | 13339 | `f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634` |
| SOURCE02-TO-R1-FULL-04.diff | 84584 | `2f0a9a00700ef5ac6ed76528f05ad5c9d2555aab3bc08b1c1c2c400ea452ae4c` |
| PREPARATION-03-TO-04-FULL.diff | 2119 | `ac25e45b07fcf9d3ebcc8c0dcd994f76e206e90fb50cd55b14dbd9f884e3296b` |
| R1-SOURCE-AST-IMPORTS-04.json | 24682 | `5291b9e5d8d5be39f1f2d56b0312c6048043b161adefb662c4de6307043e9614` |
| PREPARED-SOURCE-MANIFEST-R1-04.json | 16775 | `9fd707bb4849b8ece24663a71bb2cf611abb2e2c799c0b03f658d8d07ca2f0cb` |
| AUTHOR-HANDOFF-R1-PREPARATION-04.md | 1464 | `5a90af04dc1f08d293f10e580caceee62c25e33bf83c6a3a05d1ceb1ddf7c648` |

Arşivdeki 21 üyenin tamamı manifestte veya inceleme bağında tanımlanan fiziksel karşılığıyla bayt eş. Dört inceleme girdisi Root yollarından doğrulandı. Orijinal SOURCE02 → 04 ve 03 → 04 tam difflerini iki ayrı başlangıçtan yeniden ürettim. Sırasıyla 84.584 ve 2.119 bayt eksiksiz eşleşti. Aynı karşılaştırmada 03 yürütücüsüne yalnız manifest04 adı ve 557’deki tek atama, 03 gözlemcisine yalnız manifest04 adı uygulandığında 04 dosya baytlarının tamamı birebir oluştu. Dönüşüm yalnız bellekte karşılaştırıldı. Ayrıştırıcı SOURCE02, 03 ve 04’te bayt eş.

642 satırlık yürütücü, 656 satırlık gözlemci ve 283 satırlık ayrıştırıcının tam baytları incelendi. Semantik inceleme, aynı inceleyenin önceki tam kaynak okuması, kanıtlanmış bayt eşliği ve değişen yolun asıl/fallback hata kayıtlarına kadar doğrudan izlenmesine dayanır. Python AST’de 03’e göre yalnız runner `main` değişti. Doğrulanan düğüm sayıları 8.138 ve 3.453. Tek yerel Python içe aktarımı `portable_metadata.inspect_build`. Yazarın aynı observer SHA’sına bağlı PowerShell envanteri 9.988 token ve sıfır ayrıştırma hatası bildiriyor. Bu sayım bağımsız bir PowerShell çalıştırması olarak sunulmaz.

## Korunan ölçüm sözleşmesi

- **Kimlik.** Tam CIM UTC tick, PID, image, ad ve güncel ebeveyn zinciri ayrı scalar DTO’da. Aynı Process/SafeHandle önce pinleniyor. İlk canlılık, native getter ve tam parent/identity karşılaştırması, ardından aynı handle üzerinde son canlılık denetimi geliyor. Yalnız önceden doğrulanmış owned-refresh, sadece ExecutablePath eksikliği ve aynı açık handle üzerinde native çıkış zamanı ile sınırlı istisnayı kullanabilir. Native çıkış canlı parent, gözlenen CIM yokluğu veya son TCP yokluğu üretmez.
- **Gözlem ve temizleme.** Test öncesi pasif edinim, 5.000 ms sınırı, tek testhost, loopback ve yasak 27017/5000/5001/5011 portları korunuyor. İki FSW ve sekiz abonelik var. NEG01–04 fixture0, NEG05–08 gerçek oluşturma/silme/nihai yokluk, tümü Mongo0 istiyor. STOP’ta sadece önceden doğrulanmış aynı nesnede derinlik öncelikli bireysel Kill/Wait uygulanır. Birincil nesnenin tek sahibi launcher’dır. Son olgular, dispose kayıtları ve asıl child exit ayrı doğrulanır.
- **Sekiz çift.** İki platform argümanı, binary ve 27017 korumaları, gerçek directory/scanner denial, gerçek DACL ve protected-bit retleri aynı sekiz vakada kaldı. Gerçek çift ve dört AI vektörü tek fiziksel assertion bloğunu kullanır. Matris ve literal argv, her vaka için 44 kaynak ve 546 etkili girdi, tekil kusur ve exact RAW geri yükleme korunuyor. RED yeni derleme, bağlı PE/portable PDB/RAW belge checksum/güncel IL aralığı, gerçek named stack, aynı TRX için test1/known1 ister. GREEN yeni derleme, aynı hedefte 1 Passed/0 Failed/0 Skipped ve test0/known0 ister. Başarılı test için dinamik frame üretilmez. Sonraki vakaya yalnız tam çift ve temizleme sonrasında geçilir.

G `c7d550e0d70c790dec042a941f66d596200f302c`, F `c97efc9b3683f90dfa09650f9be875deb9b26cfc`, 44 kaynak bağı `102ace4faf1530a62e65d70c4576b79179927f404f59d83f7ad9310cc19d8b30`. Binary referans ZIP’inde RAW `439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5` kullanıldı. On faz girdisi, altı çalışma manifest girdisi ve önceki dış kanıtların dosya bağları korundu. Ortak full456/exact35 GREEN yalnız F’ye aittir.

## Sınırlar

SDK, test, classifier, native API, CIM/TCP/FSW/ACL, derleme veya paket içindeki kod çalıştırılmadı. Git ve scratch’a yazılmadı. Yalnız yeni rapor ve kanıt JSON’u E’de oluşturuldu. Gerçek loaded CLR, Windows getter/handle erişimi, alt-poll süreçler, disk dayanıklılığı ve gerçek çalışma zamanı temizliği ölçülmedi. Geniş cache ve 8×546 taraması tekrar edilmedi. Dış Root kayıtları dosya olarak doğrulandı. Konu dışı tarihsel büyük belgelerin semantik okuması kısmidir.

Eski NEG01 0/8 ve SUPERSEDED. Yeni R1 çalışma zamanı da 0/8. Bu bağımsız kaynak imzası ayrı Root MEASUREMENT GO, teknik çalışma sonucu, E2/E4 kabulü, entegrasyon veya dağıtım kararı vermez.
