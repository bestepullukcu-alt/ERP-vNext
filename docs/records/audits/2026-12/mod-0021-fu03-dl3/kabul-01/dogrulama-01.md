# Bağımsız doğrulama 01 — AUDIT-FU03-DL3
doğrulayan: bağımsız alt ajan (general-purpose, claude-opus-5-5). İpucusuz ve salt okunur çalıştı: kodu da kaydı da yazmadı, test ya da derleme koşmadı. Yalnız `git show`, `git diff` ve `git grep` kullandı.
kod: 1d284cb4d (taban 5e0fa0f0a) · yetki: paket MOD-0021-FU03@5e0fa0f0a (DL-3 satırı :859, §4 :125, §8 :236-301 ve :318-325, §12 :359, §13 :375/:380-381/:387, §16 G-d :539-570, AC-10/11/12 :635-637, AC-34 :659) · prompt AUDIT-FU03-DL3 v1.2@cdc786bd2 · ct-karar-01 ve KABUL (DL-2)@5e0fa0f0a

kontrol uygulama: tamam (bir orta bulgu var) — DL-3 davranışı kodda var, DL-3 dışı bir iş eklenmemiş.
- Yalnız ad taşınıyor, değer taşıyan API yok:
  - `CentralAuditChangedFields` yalnız `IEnumerable<string>` alan tek bir public kurucu taşıyor (CentralAuditChangedFields.cs:50). Public yüzeyi `Names` (IReadOnlyList<string>, :85) ile iki const'tan ibaret. `ToRowList` ve `EnsureCatalogued` internal.
  - `ICentralAuditFieldCatalog` yalnız `IReadOnlyDictionary<string, IReadOnlySet<string>>` üyesini taşıyor (Abstractions/ICentralAuditFieldCatalog.cs:18).
- Biçim, sınır ve tekillik kurucuda denetleniyor (:56-79):
  - null, 64 karakterden uzun ya da biçim dışı ad → ArgumentException. Biçim paket §4'ün düzenli ifadesi; sonda `\z` kullanıldığı için paketten biraz daha sıkı (:106).
  - 101. ad → TooMany.
  - Ad ordinal sıralanıyor; yinelenen ad → Duplicate.
  - Mesajlar sabit metin; ad ya da değer yankılanmıyor.
- Katalog denetimi işlem içi yazımdan önce yapılıyor:
  - Recorder.cs:176 `EnsureCatalogued`, satır `:181`'de oluşuyor, InsertInTransactionAsync `:186`'da.
  - İzinli küme, servisin kataloglarının nesne türüne göre birleşimi (:205-215). Katalog kayıtlı değilse küme boş, her ad reddediliyor.
  - İstisna geri çağırmanın içinde atıldığı için WithTransactionAsync işlemi geri alıyor, iş yazması commit olmuyor.
- Adlar aynı işlem içinde yazılıyor: `row.ChangedFields = names?.ToRowList()` (:181), ardından aynı oturumla ekleme (:186). Sonradan ayrı bir güncelleme yok.
- Boş ad listesi null sayılıyor (:174 `Names.Count: > 0`). Satır V1 kalıyor (OutboxRecord.cs:93-96 IsV2).
- Birleştirme (Store.cs:85-138):
  - Satır aynı oturumda okunuyor (:88). Adsız ikinci katılım hiçbir şey yazmıyor (:96-99).
  - Adlar eski ∪ yeni; Distinct ve Order ordinal (:113-117).
  - Birleşik liste 100'ü aşarsa işlemin içinde InvalidOperationException (:118-122).
  - Tek UpdateOne yapılıyor; `ChangedFields` ve `Status=AwaitingCommandV2` aynı `$set` belgesinde. `$addToSet` yok (:124-131).
  - Süzgeç `Id ∧ Status ∈ {AwaitingCommand, AwaitingCommandV2}` (:126-127). `MatchedCount != 1` → istisna (:132-136): Pending, PendingV2, Delivered, Rejected ve Abandoned satır yeniden açılmıyor.
  - V1 satır AwaitingCommandV2'ye yükseliyor. ConfirmAsync iki durumu da işliyor (:159-163), yani yükseltilmiş satır PendingV2'ye geçiyor.
- ICentralAuditOutboxStore'un üye kümesi değişmedi; farkta yalnız belge yorumu var (:14-18). Tek uygulayıcı Mongo deposu; TestKit'in bellek içi deposu değişmedi.
- Metadata["changedFields"] yalnız liste doluysa ekleniyor (PlatformCentralAuditClient.cs:83-86). Platform üretim kodu farkta yok.
- İşlem dışı yol: `CentralAuditEnding.Succeeded(entityId, changedFields)` (Ending.cs:30-34).
  - Koşucu, gövdeden sonra ve kayıt yazılmadan önce katalog denetimi yapıyor (Runner.cs:140-151).
  - Recorder.CompleteAsync adları satıra yazıp durumu PendingV2 yapıyor (Recorder.cs:329-334).
- CT kararı 1 uygulanmış (Runner.cs:192-206): AbandonAsync, ardından işlem dışı RecordRefusalAsync, ardından DeclarationInvalid istisnası.
  - Failed satırı yeni EventId, PendingV2, `not-enlisted` neden kodu ve `ChangedFields=null` taşıyor (Recorder.cs:262-279).
  - Neden kodu prompt'un söylediği gibi `not-enlisted`; prompt bunu "CT'ye soru" olarak bırakıyor.
- DL-2 düşük bulgusu (i), sınıflandırıcı istisnası: kapatılmış. RecordFailureAsync try içinde (Runner.cs:103-116). Sınıflandırıcı istisnası yalnız tür adıyla loglanıyor, gövdenin istisnası `failure.Throw()` ile aynen çağırana ulaşıyor.
- DL-2 düşük bulgusu (ii), yeniden denemede kalan bayraklar: kapatılmış. Katılım ve DeclareNoChange bayrakları artık işlem denemesi başına tutuluyor (Recorder.cs:190, :248, :217-228, :398-406). Aborted durumundaki deneme sayılmıyor.
- DL-4…DL-6'ya ait hiçbir şey eklenmemiş (okuma kaydı, AuditOperation.Read, ParsePrefixedGuid, resx).
- Kapsam notu: ICentralAuditTransaction'a yeni bir üye (EnlistAsync aşırı yüklemesi) ve CentralAuditRecorder'ın public kurucusuna `IEnumerable<ICentralAuditFieldCatalog>` eklendi. Repo taramasına göre bu arayüzün başka uygulayıcısı yok ve kurucuyu yalnız DI çağırıyor (`git grep "new CentralAuditRecorder("` boş). Prompt bu yüzeyi açıkça istiyor; DL-2 karar (3) ile aynı durum.

kontrol testler: tamam (iki boşluk var, aşağıda bulgu olarak) — prompt'un istediği test adlarının hepsi var ve hepsi üretim kodunu ölçüyor.
- AC-10 `Changed_fields_api_has_no_value_carrying_overload` (Tests:23-54): yansıma ile kurucuları ve DeclaredOnly yöntemleri tarıyor; EnlistAsync/Succeeded taşıyıcılarında sözlük ya da object parametresi arıyor. `Dictionary<string, object?>` alan bir kurucu ya da yöntem eklenirse kırmızı olur.
- AC-11 testleri:
  - `Changed_field_not_in_the_catalog_is_refused_before_the_body_runs` (gerçek Mongo; katalog var/yok; :71-98) commit olmuş iş yazmalarını sayıyor (beklenen 0) ve satır olmadığını ölçüyor. Prompt'un CT yorumuna uygun.
  - `Changed_field_name_with_spaces_or_value_shape_is_refused` ("Ahmet Yilmaz", "Narrative=..."; :128-143): biçim denetimi kaldırılırsa iki girdi de geçer, test kırmızı olur.
  - `Changed_fields_are_capped_at_100_names_of_64_chars` (:145-160): 65 karakterlik ad biçime uyuyor, bu yüzden uzunluk sınırı kaldırılırsa kırmızı olur.
- AC-12 `Changed_names_survive_a_crash_between_commit_and_completion` (gerçek Mongo, :168-194): Begin, adlı EnlistAsync ve commit var, Complete yok. ReleaseOrphans sonrası PendingV2, ConfirmedByCommand=false ve adlar ölçülüyor.
- AC-12 Platform olgusu `Changed_field_names_reach_the_central_record_as_metadata`: ayrı yöntem olarak eklenmiş (CentralAuditAppendMongoTests.cs +222-246). audit_events'te Metadata["changedFields"] okunuyor; adsız satırda bu anahtar olmadığı ölçülüyor.
- AC-34'ün beş gerçek-Mongo testi (:198-406):
  - İkinci adlar ve V1 → V2 yükseltmesi ölçülüyor: firstHasNames=false olgusu sonunda PendingV2 olmalı.
  - Geri alınan ikinci işlemde yalnız ilk adlar kalıyor.
  - 100'ü aşan birleşimde komut başarısız, satır ilk adlarla Abandoned, commit edilmiş yazma 1.
  - Tekillik ve sıra ölçülüyor ("Status" ile "status" ordinal ayrılıyor). Sıralama sabotajı da tekilleştirme sabotajı da ayrı ayrı kırmızı verir.
  - Yeniden açmama teorisinin beş durumu ölçülüyor; satır durumu ve adları değişmiyor, commit edilmiş yazma 1.
- CT kararı 1, EnlistmentTests (3) olgusu (+101-121), iki host için: tam iki satır var; katılmış satır Abandoned; işlem dışı satır PendingV2, Failed, not-enlisted, `ChangedFields` null, EventId farklı; iş verisi version=2 (commit olmuş). Satır yazımı kaldırılırsa `Assert.Equal(2, all.Count)` kırmızı olur. DL-2'deki "satır yokken de geçiyor" zayıflığı kapanmış.
- Düşük bulgu testleri:
  - `Classifier_failure_never_hides_the_body_exception` (:414-430): tür, mesaj ve InnerException=null ölçülüyor; logda mesaj olmadığı ölçülüyor.
  - `Retried_transaction_callback_does_not_double_count_enlistment_or_names` (gerçek Mongo, dört olgu, :452-537): ilk denemede TransientTransactionError etiketli MongoException atılıyor. EnlistThenNothing ve EnlistThenNoChange olguları eski "yapışkan bayrak" davranışında kırmızı olur.
- Ek test `Changed_names_on_the_ending_are_catalogued_before_the_row_outside_the_transaction` (:105-126): işlem dışı yolu ölçüyor.
- Bellek içi depo yalnız sınıflandırıcı testinde kullanılıyor (Mongo gerektirmiyor).
- Sabotaj koşuları bu doğrulamada yapılmadı. Testlerin sabotajla kırmızıya döneceği kod okumasıyla değerlendirildi.

kontrol kapsam: tamam
- `git diff --name-only 5e0fa0f0a..1d284cb4d` 11 dosya veriyor, hepsi prompt'un İzinli yollarında. services/Diten.Platform/src, dört tüketici servis, PvgService, tests/architecture, ICentralAuditDeclaration.cs, DL-2 Abstractions dosyaları ve test csproj'u farkta yok. `git diff --check` temiz.
- CentralAuditEnlistmentTests.cs'te yalnız (3) olgusunun gövdesi değişmiş (+100-121). Teorinin öteki altı olgusuna dokunulmamış.
- CentralAuditAppendMongoTests.cs'e yalnız yeni bir yöntem eklenmiş, mevcut yöntemler değişmemiş.

kontrol (4a) işlem dışı yolda geçersiz ad: tamam (kayıt şartıyla)
- Gövde yazdıktan sonra ArgumentException atılıyor; satır yazılmıyor, başarı dönmüyor (Runner.cs:140-151).
- Paket AC-11 (:636) ve §13 :387 "gövde çalışmaz, iş yazması olmaz" diyor. Bu yolda bu sağlanamaz, çünkü adlar gövdenin çıktısıdır.
- Prompt v1.2 NE (4) bu sapmayı CT yorumu olarak açıkça kabul ediyor ve açık kalem istiyor. Düzenlenmiş komut bu yola giremiyor: Regulated + OutsideTransaction gövdeden önce reddediliyor (Runner.cs:177-180). Sonuç olarak sapma yalnız işaretsiz komutları etkiliyor.
- Kalan risk: iş verisi commit olmuş ama merkezde kayıt yok, çağıran hata alıyor ve yeniden deneyebilir. KABUL'e açık kalem olarak yazılmalı.

kontrol (4b) katılmış komutun bitişte verdiği adlar: eksik — ayrıntı ve öneri aşağıdaki iki bulguda.
- Bitişteki adlar yazılmıyor, yalnız LogError düşülüyor (Recorder.cs:298-305). Başarı dönüyor, satır adsız kalıyor. Paket `ChangedFields`'i zorunlu tutmuyor (§12 :359 "Hayır") ve kanalları ayırıyor (G-d :547). Bu yüzden pakete aykırılık değil, ama geliştirici hatasında ad bilgisi kaybı.
- Asıl sorun ters yönde: aynı katılmış komut bitişte katalog DIŞI bir ad verirse koşucu, katalog denetimini katılım denetiminden önce yapıyor (Runner.cs:140-151, :153-155). AbandonAsync, commit olmuş satırı Abandoned yapıyor (Recorder.cs:343-350). Kayıt tamamen kayboluyor; ayrıntı ORTA bulguda.

kontrol (5) yeniden deneme bayrağı: tamam
- `AttemptOf`, `session.WrappedCoreSession.CurrentTransaction` değerini alıyor (Recorder.cs:217-228). Sürücü her yeniden denemede yeni bir CoreTransaction açıyor, geri alınan denemenin durumu Aborted oluyor. `Counts` yalnız Aborted durumunu dışlıyor (:406).
- İşlem yoksa ya da test sahtesi NotSupportedException atarsa (TestKit NotSupportedProxy) deneme null sayılıyor, yani eski davranış.
- MongoDB.Driver 2.27.0'da (Core.csproj:17) bu üyeler public.
- Üretimde güvenli: AttemptOf satır eklendikten sonra okunuyor, ekleme başarısızsa zaten çağrılmıyor.
- Sınır: yalnız NotSupportedException yakalanıyor. Başka bir sahte oturum farklı bir istisna atarsa EnlistAsync satır yazıldıktan sonra istisna atar. Repoda böyle bir sahte yok (`git grep` taraması).

kontrol (6) yuvarlanan dağıtım ve değer sızıntısı: tamam
- Adlı her satır V2 durumunda yazılıyor: işlem içi AwaitingCommandV2 (Recorder.cs:183), işlem dışı PendingV2 (:333), birleştirme yükseltmesi (Store.cs:130). Eski sürümün süzgeçleri bu durumları seçmiyor.
- Eski gönderici, yükseltmeden önce V1 satırı Pending'e taşıdıysa birleştirme reddediliyor ve işlem başarısız oluyor. Paket :283-285 bunu böyle istiyor.
- Boş liste hiçbir yerde satıra yazılmıyor.
- İstisna ve log metinleri yalnız sabit kod, istek türü (sınıf adı) ve EventId taşıyor:
  - CentralAuditChangedFields.cs:58-77, :100-101
  - Store.cs:120-121, :134-135
  - Recorder.cs:301-304
  - Runner.cs:111-115
- Sınıflandırıcı hata logu yalnız `classifierFailure.GetType().Name` yazıyor; mesaj ve yığın izi yok. Test bunu da ölçüyor (:428-429).

bulgu: ORTA · Bitişteki ad denetimi katılım denetiminden önce koşuyor (Runner.cs:140-151, :153-155). Bunun iki kayıt boşluğu var:
- (1) Katılmış bir komut (işaretli ya da işaretsiz) bitişte katalog dışı bir ad verirse koşucu AbandonAsync çağırıyor. Commit olmuş iş verisinin işlem içi satırı Abandoned oluyor (Recorder.cs:346-350). Failed satırı yazılmıyor. Commit olmuş bir değişikliğin merkezde hiçbir izi kalmıyor. Oysa bu adlar, geçerli olsalardı da zaten yazılmayacaktı (Recorder.cs:298-305).
- (2) İşaretli komut işleme katılmadan başarı döner ve bitişte geçersiz ad verirse, paket §8 :242'nin istediği Failed `not-enlisted` satırı yazılmıyor (ArgumentException, satır yok). Aynı şekilde "katıldı + DeclareNoChange + geçersiz ad" durumunda CT kararı 1'in satırı da atlanıyor.
- Bu, CT kararı 1'de kapatılan boşlukla aynı türden: programlama hatası yüzünden commit olmuş bir değişiklik kayıtsız kalıyor.
- Hiçbir test bu sırayı ölçmüyor.
- Öneri: katılmış olayda bitiş adlarını katalog denetiminden önce "yazılmaz + hata logu" yoluna al; işaretli komut için EnsureEnlistedAsync'i ad denetiminden önce koş. Ya da CT teknik kararı olarak kabul et ve KABUL'e yaz.

bulgu: DÜŞÜK · Katılmış komutun bitişte verdiği geçerli adlar sessizce düşüyor (Recorder.cs:298-305). Başarı dönüyor, iz yalnız bir hata logu. Paket ad alanını zorunlu tutmuyor, kanalları ayırıyor (G-d :547). Bu yol test edilmemiş. Öneri: bu kullanım programlama hatası olarak kapalı-başarısız yapılsın (koşucu en baştan reddetsin) ya da en azından bir testle sabitlensin.

bulgu: DÜŞÜK · İşlem dışı yolda katalog dışı ad, gövde yazdıktan sonra reddediliyor (Runner.cs:140-151). Paket AC-11 / §13 :387'nin "iş yazması olmaz" güvencesi bu yolda yok. Prompt v1.2 NE (4) bunu kabul ediyor; KABUL'e açık kalem olarak yazılmalı. Gerekirse audit-owner'a "işlem dışı yolda ad kullanılabilir mi" diye sorulmalı.

bulgu: DÜŞÜK · Yeniden deneme düzeltmesi yalnız geri çağırmanın içinde atılan geçici hatayı kapsıyor. Commit sırasında TransientTransactionError gelirse WithTransactionAsync geri çağırmayı yeniden koşuyor. Eski denemenin CoreTransaction durumu Aborted değil Committed kalırsa (sürücü 2.27 kaynağı okunmadı, doğrulanmadı) o deneme "katıldı" sayılır. Yeni deneme katılmazsa başarı döner, ConfirmAsync hiçbir satırla eşleşmez. Bu ender bir artık risk; sürücü davranışı ölçülmeli ya da açık kalem olarak yazılmalı.

bulgu: DÜŞÜK · `Changed_field_not_in_the_catalog_is_refused_before_the_body_runs` içindeki `Assert.DoesNotContain("Name,", …)` (:95) anlamsız bir iddia, hiçbir şeyi sınamıyor. Ayrıca boş bir `CentralAuditChangedFields` ile satırın V1 kaldığı doğrudan ölçülmüyor; kod bunu sağlıyor (Recorder.cs:174).

bulgu: diğer · CT kararı 1'in neden kodu `not-enlisted`. Prompt bunu "CT'ye soru" olarak bırakıyor; KABUL'de karara bağlanmalı. Paket §18'in "changedFields kaydı dev ortamında örnek host ile" adımı CT kabulünde ölçülecek (DL-2 KABUL "Bilinen, kapsam dışı"); bu doğrulama ölçmedi.

bulgu: diğer · CentralAuditRecorder'ın public kurucusu bir parametre kazandı, ICentralAuditTransaction'a bir üye eklendi. Repoda elle kuran ya da başka uygulayıcı yok. ICentralAuditOutboxStore değişmedi (Outbox_store_interface_members_are_exactly_the_v1_set korunuyor).

sonuç: KOŞULLU
not: DL-3 davranışı (AC-10, AC-11, AC-12, AC-34, CT kararı 1, iki DL-2 düşük bulgusu) kodda var. Testler gerçek Mongo ile üretim kodunu ölçüyor, kapsam temiz, değer sızıntısı yok. Koşullar:
1. ORTA bulgu (bitişteki ad denetiminin sırası, commit olmuş satırın Abandoned olması ve F-8 / CT kararı 1 Failed satırının atlanması) ya kodda düzeltilmeli ve bir testle ölçülmeli, ya da CT teknik kararıyla kabul edilip KABUL'e yazılmalı.
2. (4a) işlem dışı yol sapması, neden kodu sorusu ve §18 dev kanıtı KABUL'e açık kalem olarak yazılmalı.
