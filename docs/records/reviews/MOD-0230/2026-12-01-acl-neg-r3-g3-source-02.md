# R3 G3 bağımsız kaynak kapanışı — aday 02

**UYGUN. 0 kritik, 0 engelleyici, 0 diğer bulgu.** Aday 01'in B1 bulgusu aday 02'de kapandı. Sonuç, dondurulmuş kaynak ve girdilerin hazırlık sözleşmesiyle uyumuna aittir. Ölçüm kararı için ayrılan yol inceleme sırasında mevcut değildi. R3'te yeni RED/restore-GREEN çifti 0/8.

## B1’in kapanışı

observe-case.ps1 satır 523 özgün LocalAddress alanının değerini alıyor. 524–526, alanın string olmasını ve yalnız 127.0.0.1 ya da ::1 ile StringComparison.Ordinal kullanılarak eşleşmesini istiyor. Ham değer kırpılmıyor, yeniden yazılmıyor veya başka türe çevrilmiyor. Gömülü U+0000 dâhil fazladan bir UTF-16 kod birimi artık karşılaştırmada yok sayılamaz. 527–528 port kararlarını da aynı bağlama kaydediyor. 529 ilk ihlalde duruyor. Tek hedef CIM okuması 532'de, kanıttan sonraki endpoint toplama 549'da. Aday 01'in 69d7d22b… raporundaki UYGUN DEĞİL ve 0/1/0 sonucu o sürümde korunuyor.

## Kaynaklar, iki tam fark ve yetki

İnceleyen /root/pvg_r3_g3_source_closure_review_01. İstenen gpt-6.2-astra/high, fiilî model/efor unknown. Rev23 ready-for-dev, owner 3af4cf4d… ve Y3 @ed30c235… kapsamındaki gerçek hazırlık GO'su @24b904be… ve 21b87cb7896db933329785b88b31f7c42adecc1741cdc7e40eae9726b254adad. Hazırlık BAŞLADI kaydı @fd0746d5…. Root'un ilettiği yeni @81ed7e46… CT kaydı önceki olumsuz incelemeyi saklıyor. Bu incelemede yeni Root HEAD veya Git temizliği ayrı bir Git komutuyla ölçülmedi.

Güncel exact prompt 219806/8ab7db50…, normal ZIP 11132439/565b9a69… ve 67 CRC tekrar doğrulandı. Archive'daki prompt fiziksel baytlarla eş. 66 yol prompt sırasıyla gerçek kanonik üye ve Git blobuna eşlendi. Yol ve bloblardan tekrar hesaplanan normal paket özeti 4c82ff9a8def7ed669718be5aa94ec62f1c781aa1d4c90fe1d97c34c789c64bd. Carrier manifestinin iki adımlı üye zincirinden SOURCE01 120377/03d3ea35… yeniden okundu. Altı orijinal gövde ve 17183/bcf2a7c7… manifest doğrulandı.

Aday 02 ZIP 115131 bayt, SHA-256 69b7550ebd8bd10d2027b9a2943706374d7c6c43dd88db6308f0b35b7df77b68. On iki üyenin tamamı CRC ve fiziksel dosyayla bayt eş. Manifest 19936/d405684346f2a6a9fb29c1448d1d2132f319b16b9a5f5f164cf679c363dc8f71. Tam altı benzersiz gövdenin boyut ve SHA değerleri doğrulandı. Freeze proof 3866/775bc2e8… ve handoff 4033/5b81d91e… okundu. Önceki aday ZIP'i, ilk olumsuz rapor/proof ve yürütülmemiş taslak eski özetleriyle fiziksel olarak korundu.

Her iki diff'in her hunk'ını, değişmeyen aralıkları ve son ekleri gerçek önceki/sonraki gövdelere karşı denetledim. SOURCE01 → 02 tam fark 57244/b07271cb… içinde runner 7, observer 6, üçüncü veri 4 hunk. Aday 01 → 02 tam fark 2539/b9ed1052… içinde runner 1, observer 2 hunk. İki okuyucunun manifest adı 02'ye geçiyor. İki programdaki diğer tek değişiklik B1 satırlarıdır. Parser ve üç veri gövdesi aday 01'le aynıdır. Parser ile iki tarihsel veri gövdesi aynı zamanda SOURCE01'le bayt eş.

AST raporlarındaki 33 eski ve 38 yeni PowerShell fonksiyon extent'inin özetlerini yeniden hesapladım. Mevcut fonksiyonlar içinde SOURCE01'e göre yalnız Poll, aday 01'e göre yalnız Observe-TestListener değişti. Beş yeni yerel işlev ön-TCP pinlerini, ham alan ve tip kontrolünü, normal listener kararını ve ayrı skaler kaydı kapsıyor. Her iki Python dosyasındaki importları ve fonksiyon gövdesi farklarını kaynakta kontrol ettim. Runner'da SOURCE01'e göre ancestors ve main değişik. Parser bütünüyle aynı. Parser sonuçları yazara ait statik kayıtlardır.

## S1–S4 kararları ve karşı örnekler

| Koşul | Kaynaktaki karar |
|---|---|
| S1 — PID, çoklu aday ve endpoint | 515–529. Kayıp/null veya biçimsiz PID cast öncesinde durur. Gerçek UInt32 sıfır ve geçerli yabancı PID için sıfır aday kapsam dışında kalır. Çoğul sahipli eşleşmeler ham satır ve tüm anahtarlarla hedef CIM'den önce durur. Port özgün integral, 1–65535 aralığında ve dört korunan portun dışında olmalıdır. Bozuk adres ve bozuk port birlikte kaydedilir. Önceki güvenli gözlem takip eden satırın bağımsız kontrolünü atlatamaz. |
| S2 — kimlik ve pin | 405–418, 435–488, 532–541, 613–615. TCP öncesi doğrulanmış owned tuple, registry kaydı, Process, SafeHandle ve receipt referansları korunmalıdır. Tek taze hedef CIM satırında beş property bulunmalı, yalnız path tam null olmalıdır. PID/parent, ordinal ad ve tam UTC tick karşılaştırılır. Kaybolan bağ, tek tick farkı, eksik/boş/yanlış path, geçmiş hata/gap/rejection, gone/nativeExited/reuse veya birden çok satır kısmi atfı geçemez. Dolu path eski tam Identity yoluna gider. |
| S3 — her örneğin kanıtı | 489–507, 539, 549–550. Ayrı kaydın TCP/CIM alanları, gerçek null path, iki sorgunun sıra/zamanı, önceki kimlik ve pin sürekliliği skalerdir. AutoFlush yazıcısına kayıt dedup kararından önce yapılır. Aynı endpoint ikinci kez görüldüğünde ikinci kısmi örnek de yazılmalıdır. Eksik yazıcı veya yazma hatası ilk hata yoluna yayılır. İlk taslaktaki yazıcı gölgelemesi yürütülebilir kaynakta bulunmuyor. |
| S4 — süreç yaşam döngüsü | Kısmi yol yalnız normal Poll 723'te seçilir. Cleanup çağrıları 739/751/755 eski gövdeye gider. İki PID indeksinin kuruluş sırası 585/610'da korunur. Edinim, canlı parent, refresh'in önceden var olan dar exit kolu, yeniden tarama, doğrulanmış en derin nesneden STOP, launcher/registry tek disposal, unresolved/FSW/fixture ve final-absence kontrolleri tam diff'te değişmez. Son yokluk için taze TCP/CIM 760/766'dadır. Kısmi kayıt güncel canlılık, çıkış, kalıcı soket ömrü veya temizlik yetkisi üretmez. |

Normal kaynakta ek native kimlik getter'ı, handle edinimi, sorgu, thread veya bekleme yoktur. 300 saniye capture, 420 saniye outer observer, 30+10 saniye istisna beklemeleri, 5000 ms gap, 3000 ms termination, beş dakika normal çalışma, on saniye cleanup ve 10000 ms stream beklemesi korundu. Runner'ın ilk traceback ve ayrı secondary hata kaydı, CORE flush/fsync, alternatif kayıt, final cache/index ve çıkış mantığı tam farkla denetlendi.

## Girdiler, iki ölçüm okuyucusu ve sınırlar

Python 317–349 ve PowerShell 17–45 yalnız sabit yeni ölçüm karar yolu için iki küçük harfli tam 64-hex girdiyi, tek GO bayt okumasını ve katı UTF-8'i uygular. Baştaki frontmatter'da tam yedi alan eşlenir. Yinelenen, eksik, fazladan, biçimsiz, gövdeyle taklit edilen veya yanlış fazdaki karar durur. Gerçek prompt/matrix ve komut satırından gelecek manifest özeti doğrulanır. Her iki okuyucu 02 manifestini seçer. Henüz verilmemiş karar özetine döngü yoktur.

33 fiziksel faz girdisi, üç tarihsel STOP ve 110 kapsamlı tarihsel dosya okuması bu turda hash'lendi. Matrix fcf0b507…, helper d0be6e97…, proof db6d53ef…, bridge dc18a318…, ancestors fe37cd1a… eş. 546 sıralı RAW/kanonik eşleme ile 66 doğrudan girdi sekiz gerçek çalışma ağacında doğrulandı. Vaka başına 596 ayrı dosya, toplam 4768 çalışma ağacı/dosya bağı ve 21'er gerçek üst dizin incelendi. Sekiz ağacın her biri bu turda 27163 fiziksel dosya ile kök dahil 4681 dizin verdi. 27162 takipli yol ve 27149 değişmez kanonik yol sayıları sabit Git delilinden gelir. Ortam, araç yürütümü ve tam cache ölçümü bu kaynak denetiminde tekrarlanmadı.

SDK, test, classifier, observer, PowerShell/CLR, native edinim veya ağ çalıştırılmadı. Ölçüm GO, E2/parent E4, entegrasyon ve operasyonel kabul ayrı aşamalardır. R2'nin tarihsel 1/8 çifti R3'e eklenmedi.

Bağımsız proof ACL-NEG-R3-G3-SOURCE-CLOSURE-REVIEW-02.proof.json, 55470 bayt, SHA-256 2f5465f8d173d6003d4efa84e7127e480836ab149cb51fd2675b63fbb8089fbe.
