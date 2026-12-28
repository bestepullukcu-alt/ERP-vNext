# Bağımsız doğrulama 03 — AUDIT-FU03-DL3 main birleştirmesi 20506f3e1
doğrulayan: bağımsız alt ajan (Claude Opus 5.5), ipucusuz, salt-okunur; yalnız `git show` / `git diff` / `git grep` kullandı. dotnet, test ya da derleme koşmadı, dosya değiştirmedi. Ebeveynler: ^1 = c56acbf17 (DL-3 dalı), ^2 = 023c868f6 (main, DL-4). Ortak taban: 5e0fa0f0a. Worktree HEAD'i artık 74c54ac7f ve izlenmeyen bir `kabul-02/kanit-02/` var. Değerlendirilen nesne yalnız 20506f3e1 commit'idir.

kontrol 1a — CentralAuditOutboxRecord.cs çözümü: tamam — İki tarafın davranışının birleşimi.
- `20506f3e1:…/CentralAuditOutboxRecord.cs:93-97`: `IsV2()` artık şu dört koşulun herhangi biri doğruysa true döner: başarısız/ret sonucu (Outcome), EventName, DL-3'ün `ChangedFields is not null` koşulu (:96) ve DL-4'ün `Operation == ReadOperation` koşulu (:97).
- DL-3'ün `ChangedFields` özelliği korunmuş (:86). DL-3'ün derin kopyası korunmuş (`Copy()`, :104).
- `git diff 023c868f6 20506f3e1` bu dosyada yalnız DL-3 eklerini gösteriyor. `git diff c56acbf17 20506f3e1` yalnız DL-4 satırını ve özet yorumunu gösteriyor. Hiçbir taraftan satır düşmemiş.

kontrol 1b — CentralAuditAppendMongoTests.cs çözümü: tamam — İki tarafın eklemeleri de tam ve değişmeden duruyor. Çakışma işareti yok (`git grep '^<<<<<<<'` boş).
- DL-4'ten gelen iki değişiklik:
  - Genişletilmiş Theory: `InlineData("Succeeded", false|true, true)` (:198-199) ve `read` parametresi (:200).
  - `Read_with_event_name_reaches_the_central_record` (:246).
- DL-3'ten gelen test: `Changed_field_names_reach_the_central_record_as_metadata` (:271).
- Main'e göre fark yalnız DL-3 testinin eklenmesi. DL-3'e göre fark yalnız DL-4'ün iki değişikliği.

kontrol 2 — Otomatik birleşen dosyalarda anlam etkileşimi: tamam — Yanlışlaşan bir etkileşim yok.
- Çakışan dosyalar: İki tarafın taban sonrası değiştirdiği dosyaların kesişimi yalnız bu iki çakışma dosyası (`comm -12`). Başka bir dosyada iki taraf aynı yere dokunmamış.
- ReadRecorder satırları: `CentralAuditReadRecorder.cs:76-100` satırı yeni bir Id ile kuruyor ve `ChangedFields` atamıyor (null). `Status = PendingV2` açıkça veriliyor (:97). Satır `InsertAsync` ile yazılıyor (:105). Yani DL-3'ün işlem içi birleştirme yolu (`InsertInTransactionAsync` → `MergeChangedFieldsAsync`) okuma satırına hiç değmiyor.
- Birleştirme süzgeci: Yalnız `AwaitingCommand` ve `AwaitingCommandV2` durumundaki aynı Id'li satırı güncelliyor (`CentralAuditOutboxStore.cs:127`). `PendingV2` durumundaki okuma satırı bu süzgece girmiyor.
- Teslim süzgeci: `Deliverable = [Pending, PendingV2]` (:194) okuma satırını teslim ediyor. Bu davranış değişmemiş.
- PlatformCentralAuditClient: `eventName` (:73-76) ve `changedFields` (:83-86) birbirinden bağımsız ve koşullu ekleniyor. Okuma satırında `changedFields` anahtarı çıkmıyor. Operasyon eşlemesi `Operations["Read"] = 17` (`CentralAuditPlatformValues.cs:54`) DL-4'ten aynen geldi.
- DI kaydı: `CentralAuditRecorder`, `AddScoped<CentralAuditRecorder>()` ile kayıtlı (`CentralAuditCoreServiceCollectionExtensions.cs:41`). Kayıtlı katalog yoksa container yeni `IEnumerable<ICentralAuditFieldCatalog>` parametresini boş koleksiyon olarak çözer. DL-4'ün `AddScoped<ICentralAuditReadRecorder, CentralAuditReadRecorder>()` kaydı (:47) korunmuş. ReadRecorder, CentralAuditRecorder'a bağımlı değil. Ağaçta elle yazılmış `new CentralAuditRecorder(` çağrısı yok (`git grep` boş), yani eski 6 parametreli bir çağrı derlemeyi kıramaz.
- CentralAuditCommandRunner: DL-4 bu dosyaya dokunmamış. DL-3'ün kullandığı `_catalog.RecordableReason` merge'de `CentralAuditEventCatalogGuard.cs:85`'te mevcut. DL-4'ün eklediği `EnsureReadRequestType` yalnız ReadRecorder'da kullanılıyor.
- Yansımalı testler (`CentralAuditReadRecordTests.cs:163,176`, `CentralAuditCommandRunnerTests.cs:132`): Yeni `ChangedFields` özelliği bu testleri bozmuyor. Okuma satırında null, değer sızdırmıyor, iki taraf da null olduğunda `Equals` true veriyor.

kontrol 3 — `git diff 023c868f6..20506f3e1 --stat` yalnız DL-3 mi: tamam — Main'e göre değişen 124 dosyanın her biri tek tek karşılaştırıldı. Çakışan iki dosya dışında hepsi blob düzeyinde c56acbf17'deki DL-3 haliyle aynı. Liste DL-3'ün kendi `5e0fa0f0a..c56acbf17` farkıyla dosya dosya örtüşüyor. Tek sayısal fark OutboxRecord'da (+21/−3 yerine +18/−3): DL-4'ün IsV2 satırları main'de zaten bulunduğu için. Silinen dosya yok (`--diff-filter=D` boş). Hiçbir DL-4 değişikliği geri alınmamış.

bulgu: DÜŞÜK — Bu doğrulama derleme ve test koşmadı. Değerlendirme statik okumaya dayanıyor. Birleşik ağacın derlendiği ve Mongo testlerinin geçtiği (özellikle :198-199, :246 ve :271) ayrı bir koşu kanıtıyla gösterilmeli.

sonuç: UYGUN
