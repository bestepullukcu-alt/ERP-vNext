# PVG AC-45 R1 · Bağımsız kaynak incelemesi 02

**UYGUN DEĞİL.** Önceki beş bulgunun dördü kapandı. **0 kritik, 1 açık engelleyici** var. F5’in ilk traceback’i kaynak hashinden önce kalıcılaştırma kısmı düzeldi. Bir scratch yazımı hata verdiğinde aynı kaydın dosyalar hakkındaki beyanı yanlış olabiliyor.

İş paketi `WP-0230-DL12-ACL-NEG-01-R1`, kaynak G `c7d550e0d70c790dec042a941f66d596200f302c`, ürün F `c97efc9b3683f90dfa09650f9be875deb9b26cfc`. Ayrı yazar `/root/pvg_acl_neg_r1_preparation_recovery_01`, bağımsız inceleyen `/root/pvg_acl_neg_r1_source_recovery_review_01`. İstenen `gpt-6.2-astra/high`, fiilî ayar ölçülemedi (`unknown`).

## Açık neden

408–410 original_saved/mutant_saved=None ve durum=false ile başlar. Her iki özel RAW 432 ve 439’da başarıyla yazılmışken 441 scratch open/write hata verirse 442–443 güncellenmez. Daha sonra 529’daki core iki yolu None ve current_source_is_mutant=false olarak saklar. 543–544 koşullu testleri fiziksel dosyalara bakmadan iki preserved_*_exists alanını false yapar. Hata hedef açılıp truncation veya kısmi yazımdan sonra da gerçekleşebilir. 453’te başarısız restore ise 455’e erişmez ve belirsiz baytlar eski true durumuyla kayıtlı kalabilir. İlk hatanın traceback’i korunur, koşu durur ve yeni vaka başlamaz. Bir sonraki ek metadata okuması, hatalı ilk durum veya RAW varlığı kayıtlarını düzeltmez.

Dondurulan kaynak, gerçekten kaydedilen RAW yollarını ve başarılı/başlatılmış ama sonucu bilinmeyen kaynak yazımını ayırt etmeli. İlk olayı yazmadan önce ek dosya okuma veya hash beklememeli. İçerik ancak doğrulanmış RAW eşliğine dayandırılabilir. Bu karşı örnek statiktir. Gerçekte kısmi bir dosya yazılması veya herhangi bir R1 test koşusu gözlenmedi.

## Önceki bulguların durumu

| Bulgu | Sonuç | Kaynak ve gözlem |
|---|---|---|
| F1 | Kapandı | run_matrix.py:49–52,335–348 · observe-case.ps1:19–25. Her iki CLI özeti 64 küçük hex. Gerçek manifest02 ve karar eşleşmeden yürütücünün ilk runtime dizin yazımına, SDK ve scratch yazımına erişilemiyor. |
| F2 | Kapandı | run_matrix.py:316–341 · observe-case.ps1:22–43. Sabit Root yolu ve gerçek karar baytları. Aynı baytlardan SHA ve katı UTF-8. Yalnız baştaki sınırlı bloktan tam yedi tekil alan, kesin MEASUREMENT_GO, WP/faz/statü ve üç isimli pin. Bozuk, eksik, fazla, çifte veya sadece gövdede olan alanlar reddedilir. |
| F3 | Kapandı | observe-case.ps1:87–104,121–203,269–289,430–438,445–469,482–500,586–606. CIM/TCP çağrısı kendi sıra, gerçek UTC başlangıç/bitiş, tür, filtre ve aşamasıyla bağlanır. Hâlâ yaşayan final satırı, eksik ebeveyn, hedefli sorgu hatası ve kısmi query çıktısı için ilk hata dosyasında eldeki adaylar ve beklenen tuple bulunur. Gözlenmeyen aday null, önceki poll verisi ayrı etiketli. |
| F4 | Kapandı | observe-case.ps1:205–242,390–404,518–525,455–459,593–599. Kimliklerin tamamı PID başına gruplandırılır. Bilinen, başlatılan, observer ve transitive çocuk PID’lerinde çifte grup aday kabulünden önce tüm satırlarıyla durur. Tekil hedefli sorgu şartları da geçerli. |
| F5 | Kısmen açık | run_matrix.py:408–410,432,439–443,450–455,526–546,548–563. Create-new/flush/fsync sırası düzeldi. Mutation ve restore yazımlarında hata olursa fsync edilen durumun doğruluğu ve kaydedilmiş RAW dosyalarının varlık bilgisi hâlâ güvenilir değil. |

Üst düzey hata için `FIRST-UNEXPECTED-STOP-CORE.json` 531–535’te create-new açılır, yazılır, flush ve fsync yapılır. Ancak bundan sonra 541’de kaynak okunur. İlk yazımın kendisi başarısız olursa 548–563 ikinci bağımsız koruma kaydı veya stderr ve çıkış 98 yolunu izler. Bu doğru sıralama F5’te bildirilen yanlış alanları düzeltmez. Root’un 01 bulgularına itirazım yok. Yazarın mevcut mutation-state’in doğru saklandığı iddiasına yukarıdaki yazma-hatası yolunda itiraz ediyorum.

## Dondurulmuş kaynak

| Kaynak | Bayt | SHA-256 |
|---|---:|---|
| FROZEN-R1-PREPARATION-SOURCE-02.zip | 407509 | `01f9c65f0c15093c15231f253b498b9017547edc468b247731e3c51db7117736` |
| run_matrix.py | 44246 | `fc732049fe183b4b178636e84153fcede5e6d58a9a2efa7d809cb63217b3b069` |
| observe-case.ps1 | 50957 | `6dad6d32ff85147a7050ef1df4b04f892e6d06f5937397b5bfd8301d4215362a` |
| portable_metadata.py | 13339 | `f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634` |
| SOURCE02-TO-R1-FULL-02.diff | 75486 | `60f113e990187096d30120d3277eee623fc63e84c022803e1f60515a1cdcb3a3` |
| PREPARATION-01-TO-02-FULL.diff | 46820 | `303ada0517dec654a8c02df59218ba04a3a5a9b5d6852a94dac037d2d13169fb` |
| R1-SOURCE-AST-IMPORTS-02.json | 24745 | `8c3264b6a70b93b8a33b1df71763c5c1297aa343d121d98d51f2d66e24824d8c` |
| PREPARED-SOURCE-MANIFEST-R1-02.json | 16908 | `2bad76921e98575e0286549a617f2258df0fd0dac72bae6d9f74145266e8e239` |
| AUTHOR-HANDOFF-R1-PREPARATION-02.md | 1846 | `647a22e16e5027af7fc6e45ae03eaff1bad8d7fa3c0e869acd16c76117c769cc` |

20/20 arşiv üyesi fiziksel kaynağıyla bayt eş. `review-inputs/` altındaki üç arşiv üyesinin fiziksel karşılığı manifestteki Root kayıtlarıdır. Diğer 17 üye dış hazırlık dizinindedir. Kaynağı 01’e ve orijinal SOURCE02’ye karşı ayrı ayrı okuyup tam diffleri yeniden ürettim. İki diff de teslim edilen baytlarla eş. 01 arşivinin ve içindeki üç eski yürütülebilir metnin bağı korundu. Ayrıştırıcı üç sürümde aynı. Altı çalışma dosyası manifestle eş, üç çalışma girdisi JSON’u 01 ile aynı.

656 satırlık gözlemciyi, 597 satırlık yürütücüyü ve 283 satırlık ayrıştırıcıyı baştan sona okudum. Python AST’de yürütücüde `main`, `measurement_decision` ve `read_json` değişmiş. Proje içi tek Python içe aktarımı `portable_metadata.inspect_build`. İki Python AST’nin düğüm sayıları 7.681 ve 3.453. Yazarın PowerShell AST envanterindeki 9.988 token ve sıfır ayrıştırma hatası aynı observer özetiyle bağlı. Bu envanterdeki komut/işlevlerin kaynak yollarını izledim. PowerShell ayrıştırıcısını veya dosyalardaki kodu çalıştırmadım.

## Tam sözleşme incelemesi

- **Yetki.** Rev23 onaylı MOD-0230 pack ve domain-config, AGENTS/SOP çerçevesi, 200 satırlık v1.3, önceki normal HIGH02/CHECK02 ve hazırlık kararı aynı dar AC-45 işine bağlıdır. Kaynak44 `102ace4faf1530a62e65d70c4576b79179927f404f59d83f7ad9310cc19d8b30`; on faz girdisinin tamamı RAW pinleriyle eşleşti. Tarihsel binary ZIP RAW `439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5`. Kararın sabit yolu, gerçek baytların tek okuması, kesin UTF-8 ve yedi alan iki girişte somut. Karar özeti dışarıdan ayrı verilmelidir.
- **Süreç kimliği.** Gözlemci 259–347’de tam CIM tick, PID, ebeveyn, ad ve image ile aynı pinned native nesnenin canlılığını, PID/start/image karşılaştırmasını ve mevcut taramadaki ebeveyn zincirini denetler. Kabulden önce son HasExited=false kontrol edilir. Karşılaştırma mevcut CIM taramasını kullanır. MainModule’ün ayrı PID tabanlı sorgusu için doğrudan handle görüntü kanıtı iddia edilmez. Native-CIM mikrosaniye karşılaştırması ile CIM-CIM tam tick eşliği ayrı kaydedilir.
- **Kısmi satır ve yokluk.** Yalnız owned-refresh tek eksik ExecutablePath için, önceki tam canlı doğrulama, aynı açık handle, PID/tam stamp/ebeveyn/ad eşliği ve native HasExited/ExitTime/observation UTC ile çıkış olgusu tutabilir (349–364). Bu olgu final yokluk üretmez. Çıkmış ebeveyn ve listener reddedilir. Hedefli final CIM ve TCP ayrı okunur (587–606).
- **Kapsama ve temizlik.** Testten önce pasif CIM/TCP ile iki FSW ve sekiz abonelik kurulur. Testhost tekilliği, 5.000 ms, loopback, yasak 27017/5000/5001/5011, fixture sayısı ve Mongo0 denetlenir. STOP 482–500’de en derin tuple’dan başlayıp yalnız aynı tutulmuş nesnede Kill/Wait uygular. Birincil nesnenin tek sahibi launcher’dır. Registry ve DTO ayrıdır. 632–645’te son olgular sonrası tek dispose ve kapanmamış handle kaydedilir. İlk PowerShell ErrorRecord, ilk nedeni ezmeden ayrı koruma/temizlik hatalarıyla saklanır.
- **Sekiz çift.** Matris sekiz gerçek çalışma yolunda birer benzersiz kusur tanımlar. NEG01/02 platform argümanı, NEG03/04 binary ve port koruması, NEG05/06 gerçek directory/scanner denial, NEG07/08 restore edilen gerçek çiftin DACL/protected bit assertion’larını hedefler. İlk dört vakada fixture0, diğerlerinde create/delete/yokluk, tümünde Mongo0 beklenir. Gerçek çift ve dört AI vektörü aynı fiziksel assertion bloğundadır. Ek mutant, yeni test veya kopya comparator yoktur.
- **Sonuç bağı.** RUNNER 413–525, 44 RAW kaynak ve 546 etkili girdi, gerçek dal/HEAD, ortam ve offline cache kontrolleriyle çalışır. Her RED için yeni PE/portable PDB, gerçek belge RAW checksumları, gerçek named TRX stack’i, güncel statik IL aralığı, 1 Failed/0 Skipped ve aynı TRX için test1/classifier1 gerekir. Geri yüklemede exact RAW, yeni derleme, aynı target 1 Passed/0 Skipped, test0/classifier0 ve temiz durum istenir. GREEN’de dinamik stack üretilmez. Bir sonraki vaka iki aşama kapandığında ilerler. F5 bu ilerlemeyi açmaz, hatadan sonra kalacak kanıtın doğruluğunu etkiler.

## Sınırlar

Sekiz çiftin hiçbiri bu incelemede ölçülmedi. Pasif taramanın alt aralıkları, gerçek Windows getter/FSW/ACL davranışı ve yüklenen CLR için çalışma zamanı sonucu yoktur. Eski NEG01 hâlâ SUPERSEDED ve 0/8, ortak full456/exact35 GREEN yalnız F’ye aittir. Root’un 30 Kasım dosya/ortam ve sekiz scratch kanıtlarının özetlerini tekrar okudum. Kendi cache veya 8×546 fiziksel taramamı çalıştırmadım. Konu dışı tarihsel büyük belgelerde semantik okuma kısmidir.

01 kararı ve kanıtları korunmuştur. Yazılan dosyalar yalnız bu yeni rapor ve kanıt JSON’udur. Kaynak, repo, Git, runtime veya sınıflandırıcıya müdahale edilmedi. Bu kaynak sonucu MEASUREMENT GO, E2/E4 kabulü veya dağıtım kararı vermez.
