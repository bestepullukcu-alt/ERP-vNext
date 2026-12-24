# Bağımsız doğrulama 01 — AUDIT-FU03-DL4
doğrulayan: bağımsız alt ajan (general-purpose, claude-opus-5-5, ipucusuz, salt okunur; kodu ve kaydı yazmadı; test koşmadı, derleme yapmadı)
kod: 790740766 (taban 5e0fa0f0a) · yetki: paket MOD-0021-FU03@5e0fa0f0a (DL-4 satırı, §8, §12, §13, §16 G-b, §17) · prompt: AUDIT-FU03-DL4-v1.3@cdc786bd2 · karar: dl4/ct-karar-01@cdc786bd2, dl2/kabul-01/ct-karar-01@5e0fa0f0a

kontrol uygulama: tamam — DL-4 davranışı üretim kodunda pakete uygun; DL-3/5/6 parçası yok.
- Load'dan önce yapılan denetimler (CentralAuditReadRecorder.cs): istek ve load null denetimi :35-36, Metadata :37, kategori :40, EntityType boş değil ve ≤160 :45, EntityId ≠ Guid.Empty :50. RequestType denetimi :55'te yapılıyor (CentralAuditEventCatalogGuard.cs:65-79: boş değil, ≤240, ReadRequestTypes kümesinde). EventName verilmişse biçim ve katalog denetimi :56'da (Guard :46-57). Kapsam çözülmemişse :58-64: hata logu ve CentralAuditUnavailableException. Load yalnız :67'de çağrılıyor. Paket :360-362 ve :377 ile uyumlu.
- Load null dönerse :68-72: satır yok, default dönüyor. Bulunamayan kayıt ile başka kiracının kaydı aynı sonucu veriyor (paket :378-379).
- Satır :76-99'da kuruluyor: Operation = Read :87, Outcome = Succeeded :93, Status = PendingV2 :97, WrittenInCommandTransaction = false. Kiracı, şirket ve aktör yalnız ICentralAuditScope'tan geliyor (:79-83). EventName satıra yazılıyor (:94).
- Önce yaz, kapalı başarısız: InsertAsync :105'te await ediliyor. Hata olursa :107-116'da log ve CentralAuditUnavailableException atılıyor. Veri ancak :118'de dönüyor. Ateşle-unut ya da en iyi çaba yolu yok.
- API yüzeyi: ICentralAuditReadRecorder.cs:21'de tek üye var, aşırı yükleme ya da politika parametresi yok. CentralAuditReadRequest.cs:12 kaydının üyeleri (Metadata, RequestType, EventName?, EntityId); kiracı ve politika üyesi yok. CentralAuditUnavailableException.cs:12-15 sabit mesaj taşıyor (kiracı, kimlik ya da değer yok).
- Read = 17 iki tarafta da var: AuditEnums.cs:58-64 (additive, Platform src'de tek değişen dosya) ve CentralAuditPlatformValues.cs:52-58 (ReadOperation sabiti). IsV2 Read'i de V2 sayıyor (CentralAuditOutboxRecord.cs:85-88, paket :263). DI kaydı CentralAuditCoreServiceCollectionExtensions.cs:46-47'de, scoped.
- İstemci kodu değişmedi. DL-2 eşlemesi Operation 17'yi ve Metadata["eventName"]'i taşıyor; Read_event_name_reaches_the_platform_payload bunu ölçüyor.
- ICentralAuditOutboxStore ve Abstractions değişmedi (fark listesinde yoklar).

kontrol testler: tamam — testler adı verilen davranışı üretim koduyla ölçüyor, kopya ya da kendi sahtesini ölçen test yok. Prompt'un istediği her test adı var.
- Hepsi üretim kaydını AddCentralAuditCore ile kuruyor (ReadCases/ReadHost, CentralAuditReadRecordTests.cs:301-346), ValidateScopes açık. Yerine konan tek şey depo, saat ve Platform HTTP işleyicisi.
- Gerçek Mongo: AC-15 sıra testi (:23-42) gerçek MongoCentralAuditOutboxStore'u HoldingInsertStoreProxy ile sarıyor (:349-394). AC-36 testi (:133-148) gerçek depoya yazıp satırı Mongo'dan okuyor. İkisi de CentralAuditTestMongo'yu kullanıyor: sahipli replica set, port ≥27022, mongod yoksa test kırmızı olur, atlanmaz. Platform testleri DisposableMongoReplicaSet'i kullanıyor (DITEN_TEST_MONGOD; yoksa istisna, atlanmaz).
- Sabotajların kırmızı olacağı kod okumasıyla doğrulandı:
  - Ekleme ateşle-unut yapılırsa read.IsCompleted true olur ve :34 kırmızı olur.
  - Null sonuçta satır yazılırsa :55 kırmızı olur.
  - RequestType denetimi kaldırılırsa :70 kırmızı olur (load sayacı).
  - Kapsam denetimi kaldırılırsa :212 kırmızı olur.
  - Satır kiracısı sabit yazılırsa :195 kırmızı olur.
  - Load sonucunun metni RequestType'a yazılırsa :167 kırmızı olur.
  - Yansıma testleri (:113-129, :173-184) üye eklemeyi yakalıyor.
- AC-40 (a): Outbox_mapper_accepts_read_operation (AuditOutboxNewEnumMappingTests.cs) işlemi Platform sembolüyle değil "Read" adıyla ve 17 sayısıyla veriyor. Yük gerçek controller, AuditService, Mongo audit_outbox ve AuditOutboxProcessor zincirinden geçiyor, böylece mapper'ın IsDefined dalı (AuditOutboxPayloadMapper.cs:220-228) çalışıyor. Read Platform enumundan kaldırılırsa dosya derlenir ve test kırmızı olur.
- AC-29: Platform olgusu Read_with_event_name_reaches_the_central_record (CentralAuditAppendMongoTests.cs) audit_events'te Operation = 17, Metadata["eventName"], RequestType ve TenantId'yi okuyor.
- AC-41 okuma olgusu (CT kararı 2): ardışık ve eşzamanlı iki gönderim için Assert.Single kullanılıyor.
- AC-14: The_platform_enum_mirror_matches_AuditEnums_cs (CentralAuditDispatcherTests.cs:155-164) değişmedi; kaynak dosyayı okuyup iki tarafı karşılaştırıyor. Enum içindeki yeni /// yorumunun ayrıştırıcıyı bozmadığını koşarak doğrulamadım.

kontrol kapsam: tamam — 17 dosyanın hepsi izinli yollarda.
- Platform src'de yalnız AuditEnums.cs değişti.
- Dört tüketici servis, PVG, tests/architecture, Abstractions, csproj, TestKit.cs, CentralAuditTestMongo.cs ve CentralAuditDispatcherTests.cs için fark boş. git diff --check temiz.
- WarehouseRoleNameL10nGuardTests.cs'te yalnız :154-155'teki iki özet değişti. Özetleri testin yöntemiyle kendim hesapladım: en b397fc7c…33eb ve tr 11340ab5…cac0, koddakiyle aynı. Her iki resx'te AuditLog.Operation.Read bir kez geçiyor (en "Read", tr "Görüntüleme"). :151'deki eski yorumun değişmemesi ct-karar-01 gereği.
- Mevcut olgular:
  - CentralAuditRefusalTests ve CentralAuditCatalogLeakTests'te olgu 1–2 ve "hasta-ahmet-yilmaz" bayt bayt aynı. Yalnız yeni InlineData satırları ve teorinin başında okuma dalı eklendi.
  - Platform teorisinde mevcut dört InlineData'ya ", false" eklendi ve özet yorumu değişti. Prompt :67 buna açıkça izin veriyor. Okuma dışı akış ve beklenen değerler aynı.

kontrol kiracı ve değer sızıntısı: tamam.
- Kiracı yalnız kapsamdan geliyor; istekte kiracı alanı yok.
- Null yolunda satır ve log yok, bu yüzden başka kiracının kimliği sızmıyor.
- Kapsam çözülmemişse load çağrılmıyor.
- Reddedilen değer hiçbir mesajda yankılanmıyor (Guard :69, :74-75; Recorder :42-52).
- Loglara yalnız katalogdan geçmiş RequestType, EventId ve EntityType giriyor; kiracı ve nesne kimliği girmiyor (Recorder :60-62, :108-114).
- Bunlar testlerle ölçülüyor: Read_record_carries_no_field_value satır, log ve Platform gövdesini birlikte tarıyor. AC-42 olgusu da mesaj, satır, log ve gövdeyi birlikte tarıyor (ReadCases :258-283).

kontrol yuvarlanan dağıtım: eksik (paket düzeyi) — sıra kuralına (Platform önce) aykırı kod yok; okuma satırı PendingV2 olduğu için FU03 öncesi sürümler onu seçmiyor. Ancak V2'nin kendi içindeki sürüm farkı ele alınmamış (bulgu 1).

bulgu: ORTA · Karışık sürümlü yuvarlanan dağıtımda ve kütüphane geri dönüşünde okuma kaydı Platform'a ulaşmaz.
- Paket §8 V2'yi tek katman sayıyor. DL-2/DL-3 düzeyindeki bir kütüphane örneği de PendingV2 satırlarını gönderiyor, ama eşlemesinde "Read" yok.
- O örneğin istemcisi (PlatformCentralAuditClient.cs@5e0fa0f0a, Operations.TryGetValue başarısız) satırı Rejected yapar. Satır outbox'ta kalır, sağlık Degraded olur; ancak satır yeniden gönderilmez ve okuma kaydı merkeze ulaşmaz.
- Risk iki durumda doğar: aynı outbox'u paylaşan eski ve yeni örnekler birlikte çalışırken (ör. PVG DL-5'in yuvarlanan dağıtımı), ya da DL-4'ten DL-2 düzeyine kütüphane geri dönüşünde (§8 "Geri dönüş" yalnız FU03 öncesini kapsıyor).
- Kod pakete uygun; açık olan bir kural. KABUL'de CT kararı olarak yazılmalı: (a) tekil okuma trafiği, servisin tüm örnekleri DL-4 düzeyi kütüphaneye geçmeden açılmaz; (b) DL-4 sonrası kütüphane geri dönüşünde Operation = Read taşıyan PendingV2 satır sayısı 0 olarak ölçülür.

bulgu: DÜŞÜK · IsV2'deki Read dalı (CentralAuditOutboxRecord.cs:85-88) hiçbir testle ölçülmüyor; sabotaj kanıtı yok.
- Okuma yolu durumu kendisi PendingV2 yazıyor (Recorder :97), yani dal bu yolda kullanılmıyor.
- Dalın tek etkisi yazma yolunda: "Read" artık IsKnown sayılıyor (PlatformValues :52-58, Runner :140). Operation = "Read" bildiren bir yazma komutu artık kabul ediliyor ve AwaitingCommandV2 yazılıyor.
- Paket bunu yasaklamıyor, ama okumanın yazma bildirimiyle kaydedilmesine kapı açıyor ve ölçülmemiş. Bir sonraki dilimde testle bağlanmalı ya da yazma yolunda Read reddedilmeli; karar CT'nin.

bulgu: DÜŞÜK · AC-37 olgu (4) olay adı reddini ölçmüyor.
- Katalog kayıtlı değilken istek önce RequestType denetiminde (Guard :72-76) reddediliyor; olay adı denetimine hiç gelmiyor.
- Sonuç: yalnız okuma yolundaki EnsureEventName kaldırılırsa olgu (4) yeşil kalır (olgu 3 kırmızı olur).
- Prompt :71 sabotajı "guard bütünüyle atlanır" diye tanımladığı için prompt'a aykırı değil; paketin "katalog kayıtlı değilse olay adı taşıyan her okuma reddedilir" cümlesi ise önemsiz biçimde sağlanıyor.

bulgu: DÜŞÜK · CentralAuditReadRecordTests.cs'te üç public tür var: test sınıfı, CaseView (:219) ve HoldingInsertStoreProxy (:349). Prompt :62 "bir dosyada bir public tür" diyor. DispatchProxy bu vekili public istiyor. CentralAuditTestMongo.cs'te aynı emsal var. CaseView internal olabilirdi.

not: Test koşmadım. Testlerin yeşil olduğu, sabotaj sonuçları ve Release derlemesi CT kanıtında ölçülmeli. Ayrıca DL-4 dışında kalan açık kalemler: AC-40 (b) hedef ortamda Operation = 17 → 2xx ve audit_events satırı; §18 dev ortamı Read kaydı kanıtı; AC-23 ekranda görünme (K-13); PVG kullanımı MOD-0230 DL-5.
sonuç: KOŞULLU — kod DL-4'ü pakete uygun ve kapsam içinde uyguluyor; engel yok. Koşul kod değişikliği değil: ORTA bulgunun dağıtım ve geri dönüş kuralı, hiçbir tüketici Read göndermeden önce KABUL'e CT kararı olarak yazılmalı.
