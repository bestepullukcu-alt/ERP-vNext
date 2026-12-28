# Bağımsız doğrulama 01 — AUDIT-FU03-DL2
doğrulayan: bağımsız alt ajan (general-purpose, claude-opus, ipucusuz, salt okunur; kodu ve kaydı yazmadı; test koşmadı)
kod: a84c7949e (taban efc564020) · kanıt: kanit-01@bb681c442 (koşu HEAD'i 953408254) · liste: LISTE-01@c05a2c2a4
kontrol uygulama: tamam — paketin DL-2 davranışı kodda var.
- Red satırı işlem dışında ve abort'tan sonra yazılıyor. CentralAuditCommandRunner.cs:97-98 ve :116-117 önce AbandonAsync, sonra RecordFailureAsync çağırıyor. CentralAuditRecorder.cs:190-205 yeni EventId, PendingV2, WrittenInCommandTransaction=false veriyor ve oturumsuz InsertAsync ile yazıyor.
- V2 satırı V1 durumuna geçmiyor. CentralAuditOutboxStore.cs:113-141'deki her geçiş tam durum eşitliğiyle süzüyor (AwaitingCommand→Pending, AwaitingCommandV2→PendingV2). AbandonAsync iki bekleyen durumu Abandoned yapıyor. MarkRetry/MarkDelivered/MarkRejected (:158-184) Pending yazmıyor. Recorder.cs:146 işlem içi V2 satırını AwaitingCommandV2 yazıyor.
- F-8: düzenlenmiş başarı EnsureEnlistedAsync'ten geçiyor (Runner.cs:121-130, :158-196). Katılmadan başarı → Failed/not-enlisted satırı + CentralAuditNotEnlistedException. İşlemsiz DeclareNoChange → aynı istisna, satır yok. DeclareNoChange+EnlistAsync → DeclarationInvalid. EnlistAsync yazım hatası yutulmuyor (Recorder.cs:147-149).
- Gövdeden önce: IsKnown, Regulated+OutsideTransaction ve olay adı kataloğu (Runner.cs:136-155). Katalog denetimi biçim + küme ile yapılıyor (CentralAuditEventCatalogGuard.cs:41-53).
- Değer sızıntısı yok:
  - Neden kodu yalnız biçim + katalog + kütüphane muafiyetinden geçiyor; geçmezse invalid-reason oluyor ve ham değer loglanmıyor (Guard.cs:59-72).
  - İstisna metinleri yalnız sabit kodu ve istek türünü taşıyor (Runner.cs:142, :147, :168; NotEnlistedException.cs:16; Guard.cs:48-49).
  - Platform yüküne yalnız doluysa eventName ve failureReason ekleniyor (PlatformCentralAuditClient.cs:63-80).
- ICentralAuditOutboxStore arayüzü değişmedi: taban..a84c7949e farkında ilk değişen satır :108, arayüz :12-47'de. Bildirim arayüzü ICentralAuditDeclaration.cs farkta yok.
kontrol testler: tamam — testler adı verilen davranışı üretim koduyla ölçüyor. Kopya sorgu yok, eski V1 süzgeci test koduna kopyalanmamış. Hiçbir test kendi sahtesini ölçmüyor.
- Gerçek replica set: CentralAuditTestMongo.cs bu testlere ait tek üyeli bir replica set başlatıyor (27022'den büyük port; mongod yoksa test kırmızı olur, atlanmaz; :17-22, :151-163). Gerçek Mongo isteyen testler bunu kullanıyor:
  - AC-6 throws testi (RefusalTests.cs:25-62): iş verisi 0, tek Failed satırı.
  - AC-26 iki testi ve AC-27 (RollingDeployTests.cs:44-167).
  - DoR explain testi: sürücünün gönderdiği gerçek find komutunu yakalıyor (:175-230).
  - AC-39 yedi olgu × iki host (EnlistmentTests.cs:30-138).
- Platform AC-41 testi DisposableMongoReplicaSet ve üretim AuditService'i kullanıyor (CentralAuditAppendMongoTests.cs:44-60).
- AC-7/8/9/32/33/35/42 TestKit'in bellek içi deposunu kullanıyor; prompt v1.3 :63 buna izin veriyor. Durum ve neden kodu üretim kodunda atanıyor. TestKit.cs değişmedi.
kontrol kanıt: tamam — kanit-01'de 19 adımın 19'u çıkış 0 verdi.
- 003 kütüphane 76/76, 21 must_pass testinin hepsi true.
- 004 mimari, 005 CRM, 006 Inventory, 008 SupplyChain, 009 Procurement yeşil.
- 010 Platform 9/9; dört AC-41 olgusu Failed/Denied × ardışık/eşzamanlı.
- 011-014 Release derlemeleri çıkış 0.
Sabotajların beşi de adı verilen testi kırmızı yaptı; geri alınınca sha doğrulandı, test yeşil, ağaç temiz:
- S-A → AC-39 olgu 1 ve 7, iki host, 4/14 kırmızı (015)
- S-B → Enlisted_v2_row_is_confirmed_to_PendingV2_never_Pending (016)
- S-C → Failed_row_is_sent_with_platform_outcome_2_and_denied_with_3 (017)
- S-D → Event_name_not_in_the_service_catalog_is_refused olgu 1 ve 2 (018)
- S-E → Failure_reason_and_read_request_type_outside_the_catalog_never_reach_the_record (019)
Çapalar derlenebilir biçimde: S-D'den sonra biçim denetimi duruyor, pvg.case-intake.ahmet-yilmaz biçime uyuyor; kırmızı rengi katalog denetiminin yokluğundan geliyor.
LISTE-01 atıflarının gösterdiği satırlar doğru:
- 003: :15, :34, :52, :53, :58, :59, :61, :63, :67, :68, :70, :72
- 010: :3
- 001: :25 (outside_allowed boş)
kontrol kapsam: tamam — 001'deki 19 kod dosyası izinli-yollar-01.txt içinde. Dört tüketici servis, PVG, Platform src, tests/architecture ve ICentralAuditDeclaration.cs boş; diff --check temiz. a84c7949e..c05a2c2a4 arasında services/ altında değişiklik yok, yalnız kayıt ve prompt dosyaları var.
bulgu: orta · Karar (1) pakete aykırı değil ama kayıt boşluğu bırakıyor. Durum: DeclareNoChange ve EnlistAsync aynı komutta çağrılıyor. Bu durumda iş işlemi commit olmuş oluyor (EnlistmentTests.cs:197-203: $inc + Enlist aynı işlemde). Koşucu katılmış satırı Abandoned yapıyor (Runner.cs:160-168) ve red satırı yazmıyor. Sonuç: commit olmuş GxP değişikliğinin merkezde ne başarı ne Failed kaydı var. Oysa aynı türden bir programlama hatası olan "katılmadan başarı" yolu Failed/not-enlisted satırı yazıyor (Runner.cs:182-195). Paket :244 ve AC-39 (3) yalnız "başarı dönmez" diyor, bu yüzden engel değil. CT teknik kararı olarak KABUL'e yazılmalı, ya da sonraki dilimde Failed satırı eklenmeli (ör. kütüphane kodu declaration-invalid). Ayrıca olgu (3) testi Assert.All ile sınıyor; satır yoksa da yeşil geçiyor ve iş verisinin son hâlini ölçmüyor.
bulgu: orta · AC-41'in okuma olgusu (Operation=Read) ölçülmedi; LISTE "geçti" yazıyor. Paketin Teslim dilimleri tablosunda AC-41 yalnız DL-2 satırında var (pack :853), DL-4 satırında yok (:855). Okuma olgusu AuditOperation.Read DL-4 ile geldiği için DL-2'de ölçülemez. Ertelemek kabulü engellemez, çünkü prompt v1.3 :53 bunu açık kalem olarak yazıyor ve CT'ye DL-4 prompt'una taşıtıyor. Ancak paket tablosu bu olguyu hiçbir dilime bağlamıyor, kaybolabilir. KABUL'de açık kalem olarak yazılmalı ve DL-4 prompt'unun kabul listesine girmeli. LISTE satırının sonucu "geçti (red olguları)" diye daraltılırsa daha doğru olur.
bulgu: düşük · Gövde istisna atıp ClassifyFailure da istisna atarsa ilk istisna kayboluyor (Runner.cs:97-99; RecordFailureAsync :209 try dışında). Belge yorumu "exception reaches the caller unchanged" diyor (:22); test yalnız yanıt yolunu ölçüyor (RefusalTests.cs:264-281). Bir kayıt kaybı yok, olay zaten bırakılmış. Sonraki dilimde düzeltilmesi önerilir.
bulgu: düşük · WithTransactionAsync yeniden denemesinde bayraklar sıfırlanmıyor. Bir denemede EnlistAsync, ötekinde DeclareNoChange çağrılırsa komut yanlışlıkla DeclarationInvalid ile reddediliyor; NoChangeDeclared ve Enlisted denemeler arasında kalıcı (Recorder.cs:153, :176). Ender görülen bir köşe durumu, başarı yanlışlıkla dönmüyor.
bulgu: diğer · Karar (2) uygun. DeclareNoChange işaretsiz bildirimde davranışı değiştirmiyor (Runner.cs:121 yalnız Regulated; Recorder.cs:226-242 eski yol). Paket :241-246 ve prompt (e) kuralı F-8 bağlamında, ICentralAuditRegulated için koyuyor.
bulgu: diğer · Karar (3) uygun. Koşucunun public yapıcısına CentralAuditEventCatalogGuard eklendi (Runner.cs:38-46). Repoda elle kuran yok, yalnız DI kuruyor (CoreServiceCollectionExtensions.cs:43-45). Paketin "Arayüz uyumu" ICentralAuditOutboxStore içindir, o değişmedi.
bulgu: diğer · Karar (4) uygun. DeclarationUnknown ve DeclarationInvalid public const string (Runner.cs:29, :32). Prompt v1.3 :53 bunları "paket kodu, yeni public tür DEĞİL" diye tanımlıyor; const tür değildir.
bulgu: diğer · Karar (5) uygun. Eşzamanlı gönderimde iki 202 dönüyor, merkezde tek kayıt kalıyor. Bu, dosyanın mevcut sözleşmesiyle aynı ("Queued, then Duplicate (202 both)", CentralAuditAppendMongoTests.cs:38-41) ve AC-41 metni de "tek kayıt" istiyor. Not: Task.WhenAll iki isteğin gerçekten üst üste bindiğini garanti etmiyor. Tekil indeks bunu sağlıyor ama bu koşu çakışmayı kanıtlamıyor.
bulgu: diğer · AC-39'un yedi sabotajından CT yalnız birini (S-A) koştu. AC-41'in Platform sabotajı ve G-c sabotajlarının çoğu yalnız işçi raporunda (S01-S27). LISTE bunu açıkça yazıyor, çelişki yok.
bulgu: diğer · Paket §18 "Çalıştırılmış kanıt" (:676-678) dev ortamında bir Failed kaydının gösterilmesini istiyor; prompt v1.3 :53 "CT kabulünde ölçülür" diyor. Bu adım kanit-01'de ve LISTE-01'de yok. Bir AC değil, ve Read ile changedFields kayıtları DL-3/DL-4'te gelecek. Ama KABUL'e açık kalem olarak yazılmalı.
bulgu: diğer · Kiracı kapsamı çözülmemiş düzenlenmiş komut F-8 denetiminden geçmeden çalışıyor (Runner.cs:60-65). Prompt v1.3 :53 bu davranışın bilerek değiştirilmediğini yazıyor; audit-owner'a açık soru. Recorder.cs:52-63 ve ICentralAuditOutboxStore :22-25'teki yorumlar V2 durumlarını anmıyor; yalnız belge eksiği.
bulgu: diğer · AC-35 ve AC-42 satırlarında ertelenen olgular (AC-35 olgu 3-4, AC-42 RequestType) paketle tutarlı: DL-2 satırı "(yazma ve kayıtsız katalog olguları)" diyor (:853), DL-4 satırı "AC-37, AC-42 (okuma olgusu)" diyor (:855). DL-2 dışı 28 satırın N/A'sı Teslim dilimleri tablosuyla uyumlu.
sonuç: UYGUN
not: DL-2 ölçütleri (AC-4, 6, 7, 8, 9, 22, 24, 26, 27, 32, 33, 35 olgu 1-2, 39, 41 red olguları, 42 neden kodu olgusu) kanıtla geçti; engel yok. KABUL'e üç açık kalem yazılması önerilir:
1. Karar (1)'deki kayıt boşluğu için CT teknik kararı.
2. AC-41 okuma olgusunun DL-4 kabul listesine bağlanması (paket tablosunda sahipsiz).
3. §18 dev ortamı Failed kanıtı.
