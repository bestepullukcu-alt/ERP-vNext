# MOD-0230 AC45 — R3 ilk STOP, bağımsız E2 incelemesi

**STOP. Sekiz gerekli çiftin hiçbiri tamamlanmadı.** NEG01'in kasıtlı RED aşaması geçerli. Özgün kaynak geri yüklendikten sonraki derleme ve aynı isimli xUnit testi geçti. Bu ikinci aşamada gözlemci sorgusunun kimlik koşulu sağlanamadığı için restore-GREEN sınıflandırıcısına ulaşılamadı. NEG02–NEG08 çalışmadı. R3 kapsamındaki AC45 E2 kabulü açık kaldı.

| NEG01 | Derleme çıkışı | Test çıkışı ve gerçek TRX | Gözlemci çıkışı | Üretim sınıflandırıcısı |
|---|---:|---|---:|---|
| RED | 0 | 1 · tek beklenen Failed, 0 skip | 1 | 1 · aynı hedef YENİ=1 |
| Restore | 0 | 0 · aynı hedef Passed, 0 skip | 98 | Çalışmadı |

## İlk hata ve zaman sırası

1 Aralık 2026 UTC. Geri yükleme aşamasında dotnet.exe PID 36696, parent 4056, tam CIM tick 639317229129207250 ve retained association 107e85ae41464697960cbd72f02b25e7 ile 11:55:13.1086904'te canlı doğrulandı. Aynı endpoint'in önceki TCP 6 / CIM 7 gözleminde tek tam satır vardı. Genel CIM 8'de owned-refresh ve parent denetimleri tam kimlik gördü.

Yeni TCP 9, 11:55:13.7948704–11:55:14.0145639 arasında PID 36696 için 127.0.0.1, port 58071 bildirdi. Özgün alan tipleri UInt32, String ve UInt16. Adres, port ve izinli port kararları geçti. Hedef CIM 10, 11:55:14.0280022–11:55:14.0993982 arasında sorgu hatası olmadan **sıfır satır** döndürdü. 11:55:14.1117212'de observe-case.ps1 satır 535, “Listener CIM identity is not unique” hatasını kaydetti. Tam bir güncel satır gerektiren Y3 kısmi atıf koşuluna ulaşılamadı. Çoğul aday veya bir satırda boş path saptanmadı.

Özgün first-observer-error.json 5354 bayt, SHA-256 40b3841f3e65a89ec6f753e9a5f5837fdde6ab29ead17a127e6caa83e87d1b93. Dosya ve aynı andaki events.jsonl kaydı, observedGone, sameProcessAbsent ve listenerAbsent için false içeriyor. Son capture içindeki ilk hata kopyasında bu üç alan true. Sonradan serileştirilen ortak tuple son temizlik durumunu taşıyor. Hata anını özgün kayıtla değerlendirdim. 11:55:14.1378160'taki test çıkışı 0, launcher'ın çocuğu PID 9512'ye aittir. PID 36696'nın hangi anda çıktığını, sorguda görünmeme nedenini veya iki örnek arasındaki soket ömrünü kanıtlamaz.

Runner 523. satırdaki gözlemci kabul koşulunda durdu. 11:55:16.717720 tarihli CORE ilk traceback'i, boş tamamlanmış çift listesini ve son doğrulanmış kaynak durumunu içeriyor. CORE'da current_source_is_mutant alanı null. Sonraki fiziksel kayıt özgün kaynağı doğruluyor. PID 6504 için dış başlatıcının Popen makbuzu 11:54:05.042322, bitişi 11:55:30.323953, çıkışı 98. Dış stdout ve stderr 0'ar bayt. İlk dispatch isteğinin iptaline ilişkin ölçüm işçisi anlatımı ve fiziksel tek başlatma makbuzu ayrı kanıtlardır.

## NEG01'in derleme ve test bağı

CASE-SPEC'teki tek özgün konum, kaydedilen mutant RAW'ı birebir üretiyor. Özgün dosya 15302/f8a91d03…, mutant 15277/eae1208c… ve diff 430/509468f5…. STOP sonrası çalışma ağacındaki gerçek harness özgün RAW ile bayt eş. Kanonik Git blobu 8a8c69ab0086dd5c0bb893422c5224d99fc7148c. Başlangıç ve her iki aşamada üretilmiş altı ayrı 546 satırlı girdi kaydını bridge ile karşılaştırdım. Sapma yok.

Her iki aşamanın korunmuş gerçek DLL/PDB çiftini dosya olarak çözdüm. PE CodeView GUID/stamp/age ile portable PDB kimliğini, modül MVID'ini, üç ayrı kaynak belgesinin RAW checksum'larını ve tek hedef MethodDef'ini doğruladım. RED MVID 2731e076-f722-4d84-a9f9-b2397b386224, restore MVID 9d934ffb-559e-46d5-a522-14c78bef9af4. İkisinde de güncel hedef 0x06000150, kod uzunluğu 275 bayt. Boundary dosyasının SHA-256 değeri 763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a. Assert.DoesNotContain satır 207, kolon 9–67 için tek pozitif statik IL aralığı [45,57). Bu iki derleme ayrı ayrı çözüldü.

RED TRX 5829/98a6d089… tam hedefi PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation olarak veriyor. Gerçek ErrorInfo, beklenmeyen --nounixsocket unsurunu ve aynı metotta gerçek dosya/satır 207 frame'ini içeriyor. Test adı, method, testId/executionId, storage/codeBase ve gerçek derleme yolu eş. Üretim known_failures.py bu TRX ile pvg-api suite'inde 1 döndürdü. Restore TRX 3325/c3780cee… aynı hedef için 1 Passed/0 Failed/0 Skipped ve ErrorInfo yok. Bu başarılı TRX'e yapay stack veya dinamik IL offset atfedilmedi. Sınıflandırıcı komutu, aşama makbuzu ve çift kaydı bu restore akışında üretilemedi.

## Sahiplik, temizlik ve tamamlanmayan işler

Her iki aşamada gözlemci hazır olduktan sonra test çocuğu başladı. Aşama başına altı sahipli süreç, altı ilişkilendirilmiş native makbuz, bir launcher sahibi, bir testhost ve bir loopback listener görüldü. Fixture ve mongod sayıları sıfır. Altı retained handle her aşamada birer kere kapatıldı. Son kayıtlar her sahipli süreç ve listener için yokluğu gösteriyor. Kapatılan watcher 2, kaldırılan abonelik 8, kalan olay 0, unresolved native 0. Akışlar flush edildi. Cleanup, diagnostic ve coverage-gap listeleri boş. Restore aşamasındaki first_observer_error ayrı alanda doludur. İki normal aşamada kayıtlı retained-owned-listener-sample yok. RED'deki dört known-owned-exited-partial-row olayı eski owned-refresh koluna ait.

Cache makbuzları ön ve son için 7578 dosya ve aynı c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8 özetini veriyor. SDK sürüm kaydı bir kez 8.0.428. CORE sonrası cache/index ve secondary hata dosyası yok. NEG02–NEG08 için önceden oluşturulmuş çıktı dizinleri ve NuGet.Config mevcut. Bu vakalarda RED, restore, classifier veya AI vektörleri çalışmadı. Ölçüm işçisinin son Git makbuzları sekiz ağacın staged/unstaged durumunu temiz gösteriyor. NEG01'in üretilmiş build çıktıları korunmuş. Bu E2 sırasında Git veya cache taraması yeniden çalıştırılmadı.

Tarihsel R2'nin özgün 6202 baytlık hata dosyası (9c07d485…) NEG02 RED'de bir CIM satırı ve mevcut fakat null ExecutablePath içeriyor. R3 NEG01 restore'da CIM satırı yok. İki kayıt ortak bir çalışma zamanı nedenini ispatlamaz. R2'nin 1/8'i kendi sürümünde kalır. Parent E4, Unix, üretici ve entegrasyon kabulü bu ölçümle kapanmadı.

## Kanıt kapsamı

Bağımsız inceleyen /root/pvg_r3_g3_source_closure_review_01. İstenen gpt-6.2-astra/high, fiilî model ve efor unknown. Ölçüm GO 5530/145ed3b0… @d4481af5…, exact prompt 8ab7db50…, matrix fcf0b507…, frozen 02 arşivi 69b7550e… ve altı fiziksel dosyanın manifest d4056843… ile eşliği tekrar denetlendi. O3'teki 138 dosyanın tamamı okundu. Runner indeksinde yer alan 137 dosyanın boyutları ve RAW SHA-256 değerleri eş. Geriye kalan dosya indeksin kendisidir. Beş özgün dış başlatıcı kaydı, iki TRX, iki ham olay akışı (64 ve 61 kayıt), ilk hata/CORE ve takip eden kayıtlar, derlenmiş baytlar ve gerçek kaynak okundu. Ölçüm işçisinin 5989/1c4b5543… raporu, 250848/9c70c439… proof'u ve 5365/6b98cc7d… Root kontrolü özgünlerle karşılaştırıldı.

İnceleme salt okunurdu. Yeni test, sınıflandırıcı, native sorgu, süreç sonlandırma veya dosya temizliği yapılmadı. Sonuç teknik kabul ölçütünün karşılanmadığını kaydeder. Yöntem değişikliği veya yeniden deneme kararı vermez.

Bağımsız proof ACL-NEG-R3-G3-FIRST-STOP-E2-01.proof.json, 100827 bayt, SHA-256 21522aeaa0790c697d9560800ce1a945caf580c69a07f421d8d6023fd1d44790.
