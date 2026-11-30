# ACL-NEG R1 ilk STOP bağımsız incelemesi

**Karar — STOP doğrulandı. Geçerli RED→GREEN çifti 0/8.** 30 Kasım 2026 tarihli tek sürücü çağrısı NEG01 RED gözleminde zorunlu testhost kimliğini alamadı. Sürücü 98 ile kapandı. NEG02–08 için yalnız ilk hazırlığın dizinleri ve NuGet.Config dosyaları oluştu. Ürün kabulü, R4, E2/E4 veya başka bir faz için ilerleme kaydedilemez.

**İnceleyen** `/root/pvg_acl_neg_r1_source_recovery_review_01`. İstenen model ve efor `gpt-6.2-astra/high`, gerçekleşen model ve efor ölçülemedi. İnceleme, dondurulmuş kaynak ve korunmuş çıktıların bağımsız dosya okumasıdır. Başarısız çalışma ağacına erişilmedi. Yeni SDK, sınıflandırıcı, metadata parser, sistem sorgusu, test veya Git işlemi çalıştırılmadı.

## Hangi çağrı durdu?

Root kararının `7cbbedf0a9fd23392784369799ee3a55038772ca` commitine atfedilen çalışma kopyasının SHA-256 değeri `2e66480adf940d44f5939cc41ada974389d9b32b1a55f663552786f8021618a6`. Sürücü başlangıç ve bitiş argv kayıtları bu değer ile 04 manifestinin `9fd707bb4849b8ece24663a71bb2cf611abb2e2c799c0b03f658d8d07ca2f0cb` özetini taşıyor. Çalışma kimliği G `c7d550e0d70c790dec042a941f66d596200f302c`. Önceki 04 kaynak incelemesi aynı baytlar için statik UYGUN kararı vermişti. Bu denetim, ardından yapılan ilk R1 ölçümünün gözlem sırasında durduğunu belgeliyor.

| Komut | Ham sonuç |
| --- | --- |
| Python sürücüsü, PID 26812 | 11:00:53.7082857–11:02:07.4378365 UTC, çıkış 98 |
| SDK sürümü, paket restore, taze RED build | 8.0.428 / 0, restore 0, build 0. Derleme çıktısında 0 uyarı ve 0 hata |
| Adlandırılmış test komutu, PID 36616 | Çıkış 1. Gözlemci çıkışı 98, PID 8364 |
| Sınıflandırma, özgün kaynak geri yüklemesi, GREEN | Çalıştırılmadı. İlerleme çiftinin iki aşaması tamamlanmadı |

Başlangıç Git çıktılarında beklenen dal, G HEAD, `e360f5650a86307890f7473f3cc092ff4c684409` ağacı ve boş durum çıktısı var. İlk 546 girdiyle derleme öncesindeki 546 girdi arasında tek değişen ham özet `PvgMongoTestHarness.cs`. RED derlemesinin öncesi ve sonrasındaki 546 yolun ham özetleri eşit. İki 21 satırlık üst dizin girdisi kaydı eşit. Bunlar çalışmanın kendi zamanındaki kanıtlardır.

## İlk hata ve zaman sınırları

Tüm saatler UTC. CIM sorgusu 8, 11:01:49.2281526–49.3295665 arasında tamamlandı. Tek adayın adı `testhost.exe`, PID 21668, parent 30316. G çalışma ağacındaki testhost'un mutlak yolu, oluşturma zamanı 11:01:48.7277560 ve tam CIM tick değeri 639316333087277560 mevcut. Beş alanın tamamı dolu. Aynı snapshot'ta parent kontrolü 49.5388035, yeni aday bağlamı 49.5407301, acquisition bağlamı 49.5428113 zamanını taşıyor.

`observe-case.ps1:325` içindeki `GetProcessById(21668)`, “Process with an Id of 21668 is not running.” mesajıyla hata verdi. Bağımsız hata dosyasında 49.5597456, `MethodInvocationException`, iç `System.ArgumentException`, FQID, kategori, invocation konumu ve `Acquire-Owned:325 → Poll:440 → ana döngü:550` zinciri korunmuş. Aynı ErrorRecord ve aday bağlamı, olay günlüğü ile nihai gözlemci yakalamasında yapısal olarak bire bir eşleşiyor. Beşinci kayıt Process oluşturulmadan kaldı. Handle alınmadı, canlılık doğrulanmadı, dispose girişimi 0. Çocuk için önceden doğrulanmış nesne bulunmadığından owned-refresh istisnası uygulanamaz.

Sorgu bitişinden acquisition bağlamına **213,2448 ms**, bağlamdan hata kaydına **16,9343 ms** geçti. TRX koşu bitiş saati 49.5364891. Çocuk test komutunun çıkış olayı 49.5922401'de PID 36616 için kaydedildi. Bunlar farklı kaynaklardaki gözlem zamanlarıdır. 21668'in kesin çıkış zamanı, native çıkış kodu, sorgu boyunca hangi anda canlı olduğu, her satırın işlenme maliyeti veya PID yeniden kullanımı bu kayıtlardan belirlenemiyor. Kısa ömürlü süreç ile sonradan yapılan PID alımının yarışması gözlemlerle uyumlu bir çıkarımdır.

## RED çıktısı ve kapanış

Ham TRX içinde tek adlandırılmış test var. Sayaçlar total/executed/failed 1, passed/notExecuted 0. Hata `Assert.DoesNotContain`, bulunan öğe `--nounixsocket`, ilk gerçek yığın satırı `PvgPersistenceBoundaryScanTests.cs:207`. Test tanımı, sonuç ve execution kimlikleri tutarlı. Korunmuş DLL/PDB özetleri bağlama ve derleme haritasına uyuyor. Harita MVID `80b45c09-fad7-4919-a350-d67f66c507ca`, belge özeti `763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a`, statik IL [45,57) ve satır 207 sütun 9–67 veriyor. Dinamik IL ölçülmedi. İstenen assertion'a ulaşılması, zorunlu canlı sahiplik gözlemini karşılamıyor.

Dört kabul edilen PID 36616, 25008, 34416 ve 30316. Her birinin pinlenmiş handle'ı bir kez kapatılmış ve o sahiplik kimliği için final CIM/listener yokluğu kaydedilmiş. Tek sahipli listener `127.0.0.1:52298` PID 30316 idi. Gözlenen fixture/Mongo kökü 0. İki watcher kapandı, sekiz abonelik kaldırıldı, bekleyen olay ve çözümsüz native sahiplik 0. Akışlar flush edildi, cleanup/diagnostic hata listeleri boş. 45 olay arasında dört başarılı canlı kimlik ve dört final kimlik kaydı var. Dört tamamlanmış poll kaydında en büyük başlangıç aralığı 1446,3499 ms. Hata alan poll tamamlanmadı. 51.8805501'deki zorunlu tek canlı testhost kapsam boşluğu, önceki API hatasını değiştirmedi.

Gözlemci, ilk hata dosyasında create-new, writer flush ve `Flush(true)` kullanıyor. Sürücüde satır 509 gözlem koşulunda durup ilk traceback'i core içine yazıyor ve satır 565'te fsync uyguluyor. Core zamanı 11:01:52.124948. Önceki doğrulanmış mutant bilgisi 11:01:24.681567 tarihli, core anındaki kaynak sınıfı bilinmiyor. Sonraki gözlem 11:01:52.126942'de mutant SHA-256 değerini `eae1208c4dc15b6fbbeeafa6723eaeb4805ee7755de73642968d6201f25ffe03` olarak kaydetmiş. Özgün ve mutant RAW kopyalarını ayrıca hashledim. Core ve sonraki dosyanın ortak alanları eşit. Önbellek başlangıç ve STOP fişlerinde 7578 dosya ve aynı `c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8` özeti var. Bu doğrulama fiziksel depolama dayanıklılığı veya güncel makine durumu ölçümü içermiyor.

## Tek sonraki tanı kapsamı

**Mevcut sorgu 8'in bitişinden native alım bağlamına kadar olan 213,2448 ms için çevrimdışı kaynak ve zaman çizelgesi incelemesi.** Son owned-refresh kaydı ile ilk aynı-snapshot parent bağlamı arasında 181,5901 ms var. Donmuş `Poll` satır 421–440, aynı snapshot'ta adayları tararken sahiplik ve parent eşleşmelerini değerlendiriyor. Önerilen çıktı, hangi sıranın mevcut kanıtta görüldüğünü, hangi aralıkların içinin ölçülmediğini ve tüm güvenlik koşulları korunurken aynı snapshot'tan gelen adayın daha erken değerlendirilebilmesinin kaynak düzeyinde savunulup savunulamayacağını gösteren tek zaman çizelgesidir. Daha erken edinimin başarılı olacağı çıkarılamaz. Mevcut kararın kapsamı STOP'ta bitti. Bu öneri yalnız eldeki dosyalara dayanır. Kod değişikliği, yeni sorgu, izleme, ayrıcalık, süreç ömrünü uzatma, çalışma ağacını geri yükleme veya yeniden ölçüm için yetki vermez.

## Ham bağ

Dış indeks `1cf6735025b263818d2ce5d008b8301767994fb2705cca0745e41eaf4c0b4fb9` için 107/107 dosyanın yol, boyut ve SHA-256 eşliği ölçüldü. O dizininde indeksin kendisi dışında listelenmemiş dosya yoktu. Önceki sürücü indeksindeki 104 dosyanın tümü son baytlarla eşleşti. Son indekste ek olarak önceki indeks, sürücü bitiş kaydı ve ölçüm devri bulunuyor. Eşlik eden proof, tüm 107 ham dosyanın özetlerini, argv ve çıkışları, kaynak ve karar bağlarını, çalışma sınırlarını içerir.
