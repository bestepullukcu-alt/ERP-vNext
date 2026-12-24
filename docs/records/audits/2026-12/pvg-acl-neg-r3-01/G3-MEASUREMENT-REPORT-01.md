# MOD-0230 AC45 · R3 G3 ölçüm sonucu

**STOP · 0/8 geçerli çift.** NEG01 beklenen RED aşamasını tamamladı. Geri yükleme sırasında xUnit aynı testi geçirdi, fakat gözlemci taze süreç kimliğini doğrulayamadı. NEG02–NEG08 için derleme, mutasyon veya test başlamadı.

## İlk hata ve gerçek çıkışlar

1 Aralık 2026 saat 11.55.14.1117212 UTC’de normal gözlem sırasında TCP sorgusu 9, PID 36696 için 127.0.0.1 ve port 58071 bildirdi. Adres ve port denetimi geçti. Hemen sonraki hedef CIM sorgusu 10, süre sonu 11.55.14.0993982 UTC, sıfır satır döndürdü. Gözlemci 535. satırda `Listener CIM identity is not unique` hatasını üretti. Önceki gözlemde aynı endpoint görülmüştü. Bu örnekte Y3 için gereken tek taze satır kurulamadı. Sürecin iki sorgu arasında neden görünmez olduğu ölçülmedi. İlk hata dosyası 5.354 bayt, SHA-256 `40b3841f3e65a89ec6f753e9a5f5837fdde6ab29ead17a127e6caa83e87d1b93`.

Geri yükleme derlemesi 0, test alt süreci 0 ve TRX sonucu 1 Passed / 0 Failed / 0 Skipped. Gözlemci süreci 98 döndü. Koşucu, 523. satırdaki gözlem kapsamı koşulunda durdu ve 11.55.16.717720 UTC’de ilk traceback’i CORE kaydına yazdı. GREEN classifier aşamasına ulaşılamadı. Dış başlatıcı, koşucu PID 6504 için çıkış 98 ve bitiş 11.55.30.323953 UTC kaydetti. Dış stdout ve stderr ayrı ayrı 0 bayttı. İç test ve gözlemci akışları kendi dosyalarında bulunur.

| Vaka | Gerçekleşen işlem | Geçerli çift |
|---|---|---|
| NEG01 | Windows mongod argümanı için tekil test-harness mutasyonu. RED taze derleme 0, test 1, classifier 1. Tam RAW restore ve taze derleme 0. Gözlemci STOP. | 0 |
| NEG02 | Unix argümanı vakasında yalnız çıktı dizinleri hazırlandı. | 0 |
| NEG03 | Çalıştırılabilir dosya yolunu denetleyen vaka çalıştırılmadı. | 0 |
| NEG04 | Korunan port vakası çalıştırılmadı. | 0 |
| NEG05 | Gerçek dizin erişim engeli vakası çalıştırılmadı. | 0 |
| NEG06 | Tarayıcının erişilemeyen dizin davranışı çalıştırılmadı. | 0 |
| NEG07 | Geri okunan DACL karşılaştırması çalıştırılmadı. | 0 |
| NEG08 | Geri okunan kontrol bayrağı karşılaştırması çalıştırılmadı. | 0 |

NEG01 RED hedefi `PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation`. Gerçek hata çerçevesi 207. satır ve `Assert.DoesNotContain`; aynı derlemedeki PDB kaynak özeti `763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a`. Derleme içindeki statik IL aralığı 45–57. TRX tek başarısız test ve sıfır atlama gösterdi. RED test ve gözlemci çıkışı 1, üretim sınıflayıcısı çıkışı 1. Ham RED TRX SHA-256 `98a6d0891bc4af9779d1698d4e7814334d729b7a7a3b0f895a9a48a8b8d1ba43`, geri yükleme TRX SHA-256 `c3780cee4bdd22e75e46797a05b76b1375c8f2da09e86751ca5b794043868415`. İki güncel DLL/PDB, MVID, belge checksum’ları, mutlak argv/cwd, çıkışlar ve akışlar proof’taki stage ve dosya kayıtlarında yer alır.

## Kaynak ve temizlik

NEG01 kaynak dosyasının STOP sonrasındaki 15.302 baytı korunmuş original.raw ile eş. RAW SHA-256 `f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053`. LF biçimi gerçek G3 Git blobu `8a8c69ab0086dd5c0bb893422c5224d99fc7148c` ile bayt eş. Mutant 15.277 bayt, SHA-256 `eae1208c4dc15b6fbbeeafa6723eaeb4805ee7755de73642968d6201f25ffe03`. Diff 430 bayt, SHA-256 `509468f5eef5dafe65241dbc49d38f838114926f15869e701f6dfca53a6aaaf3`. Sekiz ağacın HEAD, tree ve dalı matrisle eş, izlenen dosyaların staged ve unstaged diff’leri boş. Derleme ve özel çıktı dizinleri yerinde korundu.

İki aşamada da altı sahipli süreç, bir loopback listener, sıfır mongod ve sıfır fixture kökü görüldü. Gözlemci her iki aşama sonunda altı sürecin ve ilişkili listener’ların yokluğunu kaydetti. Her retained handle bir kez bırakıldı. Her aşamada bekleyen olay ve çözümsüz native edinim 0, kapatılan watcher 2 ve kaldırılan abonelik 8. Akışlar flush edildi. Her iki capture’da cleanup_errors, diagnostic_errors ve coverage_gaps boş. Geri yükleme capture’ındaki ayrı first_observer_error dolu. Koşucu final cache denetimini tamamladı, 7.578 dosya ön ve son SHA-256 `c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8`. Ayrı secondary/final hata kaydı oluşmadı. Dört AI geçiş vektörünü içeren C testi bu koşuda çalışmadı.

## Yetki ve teslim

WP-0230-DL12-ACL-NEG-01-R3 · testing-agent / DEV / PVG-ACL-NEG-R3-01 · oturum /root/pvg_r3_g3_measurement_01. İstenen gpt-6.2-astra/high, fiilî model ve efor bilinmiyor. Root d4481af5, GO 145ed3b0…, dondurulmuş aday 02, manifest d4056843…, prompt v1.1 8ab7db50…, matris fcf0b507…. Asıl hostta 22 Git adı/10 KEY ve gerçek profiller doğrulandı. SDK sürüm komutu bir kez 8.0.428 döndürdü. Başlatıcı PID 3180. Tek subject başlatımı 11.54.04.942281 UTC’de başladı, Popen 11.54.05.042322 UTC’de PID 6504 döndürdü. İlk araç isteği Root mesajı geldiğinde dispatch öncesi iptal edildi. Sonraki salt okunur kontrolde dış ölçüm dosyası sayısı 0 ve runtime-01 yoktu. Bu iki gözlem sohbet aracı kaydında yer alır. Başlatma, PID ve bitiş kayıtları gerçek tek çağrıya aittir.

G3 c194df82, F c97efc9b. Ortak F tam 456/seçili 35 GREEN önceki sürümde ölçüldü. Önceki sonuçlar ilk SUPERSEDED 0/8, R1 REWORK 0/8 ve R2 REWORK 1/8. R3 için ayrı E2 değerlendirmesi, parent E4, Unix ve üretici kapanışları ile altı eski ACCEPTED sürüm bağı açık. Bu teknik teslimde ürün entegrasyonu yapılmadı.

Tam kanıt JSON’u **250848** bayt, SHA-256 `9c70c4398d866433f34fbe710d7e5db69776931a7cb0f241c6842684fce54744`. Özgün ilk hata, CORE, sonraki fiziksel gözlem, tüm çağrı/derleme/test kayıtları, sekiz vakanın hangi aşamaya ulaştığı ve mevcut O3 dosyalarının mutlak yolları JSON’da bulunur.
