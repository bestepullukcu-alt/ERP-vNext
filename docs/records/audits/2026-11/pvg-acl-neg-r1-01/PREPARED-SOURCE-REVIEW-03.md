# PVG AC-45 R1 · Bağımsız kaynak incelemesi 03

**UYGUN DEĞİL. 0 kritik, 1 açık engelleyici.** F1–F4 kapalı. F5’te kesintiye uğrayan doğrudan yazımlar artık dürüstçe belirsiz gösteriliyor. Ancak kaynak uyuşmazlığını bizzat tespit eden başka bir STOP yolunda, ilk kalıcı kayıtta önceki doğrulanmış değer hâlâ güncel içerik diye yer alabiliyor.

İş paketi `WP-0230-DL12-ACL-NEG-01-R1`. Yazar `/root/pvg_acl_neg_r1_preparation_recovery_01`, bağımsız inceleyen `/root/pvg_acl_neg_r1_source_recovery_review_01`. İstenen model/efor `gpt-6.2-astra/high`, fiilî ayar ölçülemedi (`unknown`). Önceki ham rapor, kanıt ve Root’un `433ec8b4db31e28863df3463499b75d109303bfe` sürümündeki 02 değerlendirmesi incelendi.

## F5’te kapanan ve açık kalan yollar

1. **RAW yedekleri.** Runner 414–416’da vaka için iki hedef yolu belirler. 440–444 ve 452–456, yazım girişimini, tam uzunlukla dönüşü, kaydedilen yolu ve geri okunan gerçek bayt eşliğini ayırır. Bir yazım hata verirse yedeğin yokluğu varsayılmaz.
2. **Scratch yazımı ve restore.** 458–465 ile 474–482’de mutasyon/restore girişiminden önce güncel içerik bilinmiyor durumuna geçer. Tam yazım ve bayt eşliğinden sonra yeni doğrulanmış değer ve zamanı kaydedilir. Önceki incelemenin iki doğrudan kısmi yazım karşı örneği kapalıdır.
3. **İlk kayıt.** 555–565 traceback ve durumun kopyasını create-new/flush/fsync ile saklar. Ancak bundan sonra 569–588 kaynak hashini ve her bir bağımsız RAW yolunun stat gözlemini ekler. Genel stat hatası belirsiz, FileNotFoundError yok kaydedilir. Bu ek kayıt çekirdeğin ilk traceback’ini değiştirmez.
4. **Açık karşı örnek.** Başarılı mutant yazımı 465’te `current_source_is_mutant=True` bırakır. Örneğin 532, üç kaynak arasında aynı mutasyon hedefinin gerçek RAW baytlarının derleme bağından farklı olduğunu tespit ederse STOP oluşur. Benzer denetim 245/488’de de vardır. 557–558 eski bayrağı değiştirmeden ilk kalıcı çekirdeğe kopyalar. O sırada mutanta eşlik henüz doğrulanmış sayılamaz. Süreç sonraki vakaya geçmez, ancak çekirdek artık çelişen bir güncel içerik iddiası taşır. Timestamp’li `last_verified_source` tarihsel kanıt olarak korunabilir. İlk traceback anındaki güncel içerik ayrıca doğrulanmamışsa bilinmiyor bırakılmalı, post-core gözlemi ayrı okunmalıdır. Mevcut ret yoluna yeni ölçüm, test veya kaynak okuması eklemek gerekmez.

Bu tek açık bulgu, şu anda dosya değiştiği veya gerçekten kısmi yazım olduğu iddiası içermez. 02 Root değerlendirmesine itirazım yok. F5’in tüm STOP dalları için kapandığı yönündeki daha geniş çıkarımı kaynak desteklemiyor.

## Beş bulgunun kapanış durumu

| Bulgu | Durum | İncelenen kaynak | Sonuç |
|---|---|---|---|
| F1 | Kapalı | runner 335–348 ve observer 19–25 | İki CLI özeti 64 küçük hex. Gerçek karar ve manifest03 baytlarının eşliği ilk runtime dizini ve SDK çağrısından önce aranıyor. |
| F2 | Kapalı | runner 316–342 ve observer 22–43 | Karar tek seferde okunup aynı baytlardan hash ve katı UTF-8 çözümleniyor. Sınırlı ilk blokta yedi tekil alan ve açık MEASUREMENT_GO gerekiyor. Gövde tek başına yetki vermiyor. |
| F3 | Kapalı | observer 87–104, 121–203, 269–289, 430–469, 482–500, 586–606 | İlgili sorgunun aşama, sıra, başlangıç/bitiş zamanı ve filtresi, alınmış ham satırlar ve beklenen tuple aynı ilk olayda. Önceki poll verisi kendi zamanı ile ayrı gösteriliyor. |
| F4 | Kapalı | observer 205–242, 390–404, 455–459, 518–525, 593–599 | İlgili PID başına tüm adaylar saklanıp kabulden önce tekillik denetleniyor. Hedefli sorgu/final satırlarında da belirsizlik hata. |
| F5 | Kısmen açık | runner 239–248, 436–465, 474–488, 532, 549–588 | Doğrudan yazım ve restore hatasında yanlış bayt/RAW varlığı iddiası giderilmiş. Daha sonraki açık kaynak uyuşmazlığı ilk STOP kaydına önceki current bayrakla taşınabiliyor. |

## Dondurulmuş sürümün bütünlüğü

| Dosya | Bayt | SHA-256 |
|---|---:|---|
| FROZEN-R1-PREPARATION-SOURCE-03.zip | 622582 | `0b7a60daa8cf32f30bd8323296a52c0c140b5eafcfffe53f5f30396fe2cba1b0` |
| run_matrix.py | 47851 | `96181eb6f1d5749304ea6bb4d484581d64e6eba9d790c2d486e46e72afcb7492` |
| observe-case.ps1 | 50957 | `971b273b0c54d14d622c78d84b0e8789b752c4bb4826840257ff6526fff00c13` |
| portable_metadata.py | 13339 | `f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634` |
| SOURCE02-TO-R1-FULL-03.diff | 84525 | `b6ba49a745dcd7c1b3fe5a956dc259b273d83726ba2a24fd364f9ff5982c86c6` |
| PREPARATION-02-TO-03-FULL.diff | 13239 | `dd3c5077caf2c86e7973541eea312ba0c29003549bf6bf463af80e546cb20ac8` |
| R1-SOURCE-AST-IMPORTS-03.json | 24715 | `aa1e75be714805eadf69d9b0f0d4ad35399e9eeaa177fd8d20a0fa89fca3ed1d` |
| PREPARED-SOURCE-MANIFEST-R1-03.json | 16911 | `d5499f495e203bc7ab1fd47a88ec095cead007a3724c3c9b35979809a54f71c8` |
| AUTHOR-HANDOFF-R1-PREPARATION-03.md | 1789 | `e3384f30268bb8fcb628a0a3425868cf4b942cd06acab2a98399bdc59e14672a` |

21/21 ZIP üyesinin bütün baytları gerçek fiziksel karşılığıyla eşleşti. Bunlardan dördü manifestte belirtilen Root inceleme dosyalarıdır. Hem orijinal SOURCE02’den hem 02 paketinden 03’e tam diff yeniden üretildi. Teslim edilen iki diff de birebir eşleşti. Manifestin altı çalışma girdisi doğrulandı. Üç çalışma girdisi JSON’unun 02 sürümüyle bayt eşliği, kaynak44’ün canonical/RAW ayrımı ve tarihlenmiş on faz bağı doğrulandı. Tarihsel hazırlık ZIP’i için kullanılan RAW özet `439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5`.

Gözlemcinin tüm 656, yürütücünün 641 ve metadata ayrıştırıcısının 283 satırı kaynak kapsamındadır. 02 ile karşılaştırıldığında gözlemcide yalnız 25. satırdaki manifest adı, Python AST’de yalnız runner `main` değişmiş. Ayrıştırıcı SOURCE02 ve 02 ile bayt eş. Çalıştırmadan Python AST incelemesi 8.131 ve 3.453 düğüm gösterdi. Tek proje içi Python içe aktarımı `portable_metadata.inspect_build`. Yazarın PowerShell envanteri aynı SHA üzerinde 9.988 token ve sıfır ayrıştırma hatası bildirir. Komut/metot ve kimlik çağrı yollarını kaynakta izledim.

## Aynı sekiz vaka için tam inceleme

- **Yetki bağları.** v1.3, rev23 AC-45 kapsamı, F `c97efc9b3683f90dfa09650f9be875deb9b26cfc`, G `c7d550e0d70c790dec042a941f66d596200f302c`, kaynak44 `102ace4faf1530a62e65d70c4576b79179927f404f59d83f7ad9310cc19d8b30`, hazırlık kararı ve sekiz vakalık matris bağları korunuyor. Runner 335–348 ile observer 19–43 kesin manifest03 ve süreç dışından gelen gerçek karar özetini doğrular. Tek karar bayt görüntüsünden kesin UTF-8 ve ilk bounded frontmatter içindeki yedi isimli değer karşılaştırılır.
- **Kimlik ve süreklilik.** Observer 244–347 tam CIM PID/creation ticks/image/ad/ebeveyn ile native PID/start/image karşılaştırması yapar. PIN → ilk canlılık → getter’lar ve mevcut snapshot’taki tam parent zinciri → aynı handle üzerinde son canlılık sırası korunuyor. Karşılaştırma için ekstra CIM edinimi veya MainModule’ün doğrudan handle ile image ölçtüğü iddiası yok. Native registry ve seri hale gelen DTO ayrıdır. Birincil nesnenin sahibi launcher’dır.
- **Kısmi satır ve temizlik.** 349–364’te yalnız owned-refresh, yalnız eksik image, önceden canlı doğrulanmış aynı nesne/açık handle ve PID/tam ticks/parent/ad eşliğinde çıkış olgusu kaydeder. Bu olgu HasExited, ExitTime UTC ve gözlem UTC’sini taşır. Gözlenen CIM yokluğu, yeni canlı ebeveyn veya son listener yokluğu ayrıca sınanır. 482–500 aynı nesnede derinlik öncelikli tek-process Kill/Wait uygular. 632–645 birincil ve registry nesnelerinin tek dispose kaydını denetler.
- **Gözlem.** 5.000 ms, gerekli tek testhost, loopback ve yasak 27017/5000/5001/5011 portları, iki watcher/sekiz geçici abonelik, özel fixture yaşam döngüsü ve Mongo0 korunur. NEG01–04 fixture0, NEG05–08 oluşturma/silme/nihai yokluk gerektirir. İlk hata kaydı, acquired row ve ayrı gerçek query zamanı F3’teki kapanışı korur.
- **RED ve GREEN.** Matris değişmedi. Sekiz tekil kusur platform argümanı, binary/27017 reddi, gerçek directory/scanner denial ve gerçek DACL/protected-bit assertion’larına bağlı. Dört AI vektörü aynı fiziksel assertion bloğunda, gerçek çift önce. Yürütücü temiz G, 44 RAW kaynak, 546 etkili girdi, gerçek ortam/cache, literal argv ve gerçek çalışma yolunu bağlar. Her aşama taze derleme ve gerçek PE/associated portable PDB/RAW document checksum/pozitif güncel sequence point ister. RED aynı named target, gerçek hata stack’i ve TRX, test1/known1 ister. Restore-GREEN exact RAW geri yükleme, yeni derleme, test0/known0 ve sıfır skip ister. Başarılı test için dinamik stack iddiası yoktur. Vaka ancak tam çift ve cleanup ile ilerler.

## Sınırlar

Bu işlemde dondurulmuş kod içe aktarılmadı veya çalıştırılmadı. SDK, tanı/native API, CIM/TCP/FSW, ACL, test ve classifier çağrısı, scratch mutasyonu veya Git yazımı yapılmadı. Yalnız bu yeni rapor ve kanıt JSON’u E’ye yazıldı. Root’un 30 Kasım sekiz scratch ve ortam kaydı referans olarak yeniden hashlendi. Bu inceleme bağımsız yeni bir cache veya 8×546 fiziksel ölçümü değildir. Geçmiş büyük belgelerin ilgisiz bölümlerindeki semantik inceleme kısmidir.

Yüklenen CLR, gerçek zamanlamalar, alt-poll süreçleri, native/FSW temizliği ve 03’ün çalışma zamanı sonucu ölçülmedi. R1 0/8, ortak full456/exact35 GREEN yalnız F’ye ait. Bu raporla MEASUREMENT GO, E2/E4 kabulü veya yayın kararı verilmedi.
