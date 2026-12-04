---
format: rep-001-v2
module: MOD-0220
work_package: MDM-0220-DL1
queue: mdm
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md@42f0f29bad4aeeabdc12dcce01a81b47df7205ee:2000
decision: accepted
completion: WP Done
conditions: -
commit: 03ee0bc12a2795c6087530ccb4df1ce10a1b8866
evidence: docs/records/audits/2026-11/mdm-0220-dl1/accept-run-2/run-record-v1.json@523743024f45049c8449900a0ff3681ff653d015
acceptance_list: docs/records/audits/2026-12/mdm-0220-dl1-acceptance-02/MDM-0220-DL1-ACCEPTANCE-LIST.md@cc7b9fc3b9032c6cd9798fc8fcd6ad732555eaee
date: 2026-12-04
supersedes: docs/records/audits/2026-12/mdm-0220-dl1-acceptance-01/MDM-0220-DL1-ACCEPTANCE.md
verifier: Claude Opus 5.5 (claude-opus-5-5), bağımsız doğrulayıcı alt ajan; kule chore/ct/mdm-ct-02 oturumundan başlatıldı, kodu, testleri ve kabul betiğini yazmadı, test, servis ve betik koşmadı
implementer: işçi oturumu local_748017b0 (Company Approval Status worker)
module_pack: execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md@42f0f29bad4aeeabdc12dcce01a81b47df7205ee
---

# Kabul kaydı — MDM-0220-DL1

**Karar: kabul (doğrulayıcının kanıt kararı). Tamamlanma: WP Done (yalnız MOD-0220 §22 DL-1; Module Done değildir).**
MOD-0220 §22 DL-1, şirket arama ve doğrulama yanıtına yedinci özellik olarak `approvalStatus`'u ekliyor. Yeni şirket
her zaman APPROVED doğuyor. Eski uygun satırlar kiracı başına bir kez APPROVED'a aktarılıyor. Her aktarımın aynı işlemde
kalıcı makbuzu ve merkezi denetim kaydı var. Round 2 (rev 2026-12-02b) bu aktarımı başlangıcı durdurmayan bir hazırlık
kapısının arkasına aldı: kapı kapalıyken on Legal Entity ucu 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` verir. Paket
§16'nın 14 zorunlu ölçütünün 14'ü tek bir `run_record` koşusunda (`accept-run-2`) geçti. 39 sabotajın 39'u tuttu. Aynı
koşunun süzgeçsiz TAM SÜİT adımı iki MdmService süitinin tamamını yeşil verdi. Kabul kaydı 01'in iki koşulu (kanıt
seviyesi ve tam süitler) kapandı; bu kayıt 01'in yerine geçer. Liste: `MDM-0220-DL1-ACCEPTANCE-LIST.md`.

## Dayanak (doğrulayıcının kendi ölçümü)

- **Dal ve commit'ler.** Dal `feature/mdm/mdm-0220-dl1-r2`, HEAD `523743024`. Zincir:
  - `f460a961e`: başlangıç birleştirmesi; ebeveynler sırayla `42f0f29ba` (BASE, kule) ve `44bcf9038` (eski işçi ucu).
  - `03ee0bc12`: kod commit'i; ebeveyni `f460a961e`.
  - `523743024`: kanıt commit'i; ebeveyni `03ee0bc12`. `03ee0bc12..523743024` yalnız `accept-run-2/` altına dosya
    ekliyor, dışında 0 yol.
- **Koşu kaydı.** argv kabul betiğini `--base 42f0f29ba…` ve `--out-dir …/accept-run-2` ile koşuyor.
  - `commit` `03ee0bc12…`; `tree` `61f35dfd7…`, `03ee0bc12^{tree}` ile aynı; `exit` 0; 132 artefakt.
  - Araç `scripts/run_record.py` sha256 `37bd43ba…`, kod commit'indeki dosyayla aynı.
  - 132 artefaktın baytı ve sha256'sı, `git archive 523743024` ile çıkarılan baytlarla ölçüldü: 132/132 eşit, eksik yok.
    Ağaçta listede olmayan tek dosya `run-record-v1.json`'un kendisi.
  - `run_record.py verify` koşulmadı (HEAD koşunun commit'i değil); bu ölçüm onun yerine geçer.
- **`summary.json`.** `betik_sha256` `fb21f164…c513`, `base` `42f0f29ba…`, `head` `03ee0bc12…`, `çıkış` 0
  (`summary.json:3`, `:8`, `:11`). AC-T1…AC-T14, KAPSAM ve TAM_SÜİT `geçti`. Betiğin blob'u (`48c373bfb`) ve sha256'sı
  taban ve kod commit'inde aynı.
- **Paket ve kararlar.**
  - Paket `d46afd73…` taban commit'inde ve kod commit'inde. Onay satırı `approvals.tsv:138` (`approve`, HIGH), taban
    commit'inde. Paket `origin/main`'de #474 ile (`6bf6e1d38`, tabanın atası).
  - §16: AC-1…AC-14, araç biçiminde (`- [ ] AC-n (zorunlu) — …`); `draft --part list` çıkış 0 verdi.
  - `Teslim dilimleri` DL-1 satırı E4 (`:2000`).
  - Sahip kararları 04 (başlangıç aktarımı Mongo'suz) ve 05 (on ucun hepsi kapıda) ile tutuş kaldırma 03 tabanda.
    03'te `status: approved` ve `hold_lifted_for: d46afd73…` var.
- **Talimat.** v1.10 (`MDM-0220-DL1-v1.10.md`, sha256 `235582d5…`, kule dalında `6f0665f07`). İstediği betik sha256'sı
  koşunun `betik_sha256`'sıyla aynı.
- **Taban ve son testler aynı:** app 91/91, api 58/58, mimari 23/23, Python 11/11. NotExecuted 0, atlanan 0. Süzgeç
  `Bl598IndexReadinessTests`'i de seçiyor.
- **TAM SÜİT (aynı koşu, `full-suite-summary.json`).** Doğrulayıcı TRX'i kendisi saydı.
  - Platform API Release derlemesi çıkış 0, dll var.
  - app 3114 toplam / 3114 Passed (asgari 3078).
  - api 1274 toplam / 1273 Passed / 1 NotExecuted (asgari 1255). Atlanan test:
    `ProductMasterContractFixtureTests.S4_Fixture_v11_is_the_contract_lines_current_file`, nedeni `CONTRACT_LINE_ABSENT`,
    izinli listedeki tek ad.
  - Failed 0.
  - `Bl598IndexReadinessTests.cs:254` ve `:313` testleri (`Bl598_Fix2_The_store_built_by_the_container_logs_a_failed_preparation`,
    `Bl598_With_Mongo_away_the_S4_read_and_a_policy_write_answer_a_coded_503_not_a_500`) Passed; dosya farkta yok.
  - `known-failures-full-app.txt` ve `known-failures-full-api.txt`: tüm sayılar 0.
- **Sabotajlar.** 39/39 tuttu; tanımlı 39 = ölçülen 39.
  - Eşleşme: talimatın S1a…S6'sı ve paket §22.4'ün sabotajları: T6a–f, T7a–h, T8a–b, T9a–c, T11a–b, T12, T13a–b,
    T14a–g. T14 (c) iki koşuya bölündü: c1 kapıda, c2 depoda.
  - Her projede beklenen kırmızı görüldü; `eksik` ve `eksik_satırlar` boş, `sınıf_dışı_kırmızı` boş.
  - Derleme hatası yok; toplam = taban toplamı.
  - Geri alma: bayt eşit, `git diff --exit-code` 0, `--out-dir` dışında `git status` boş. Denetim testi (ve T7/T14'te
    ek ping testi) Passed.
  - Fazladan kırmızılar yalnız bu WP'nin yeni sınıflarında.
  - T7a…T7h ve T14a…T14g'nin çapası ve düzenlemesi paket metniyle yan yana okundu. Her biri tarifini gerçekleştiriyor;
    T7f'nin farkı için bkz. B-4.
- **Kapsam (doğrulayıcı).** `git diff --no-renames --name-status 42f0f29ba 523743024`: 277 yol (271 A, 6 M, 0 D).
  - Kanıt dizinleri (`accept-run-1`, `accept-run-2`, `full-suite-1`) dışında 33 yol var; hepsi talimat v1.10 İzinli
    yollarında ve §22.3 listesinde.
  - Şu altı dosya değişmedi: `Bl598IndexReadinessTests.cs`, `MdmHttpHost.cs`, `CustomBaseController.cs`,
    `LegalEntityLookupsController.cs`, `RepositoryBase.cs`, `LegalEntityRepository.cs`.
  - `LegalEntitiesController.cs` farkı +2 satır: bir `using` ve sınıf düzeyi
    `[TypeFilter(typeof(LegalEntityApprovalBackfillGateFilter))]`.
  - Auth, Platform, Inventory, frontend, gateway, `.antigravity`, `execution/` ve `.github` dokunulmadı.
  - `services/Diten.MdmService/tests` altında yalnız yeni dosya var. Kod yollarında `git diff --check` temiz.
  - Program.cs'te eski fail-closed çağrısı (`44bcf9038`'deki `RunAsync`) kaldırıldı; yerinde tek
    `LegalEntityApprovalBackfillGate.StartAsync` çağrısı var, tek seferlik komutların `return`'ünden sonra.
- **§22.3.1 G satır satır okuması** (`LegalEntityApprovalBackfillGate.cs`, `…GateFilter.cs`, `…BackfillRunner.cs`,
  `LegalEntityApprovalStatusBackfillStore.cs`, Program.cs farkı; hepsi `03ee0bc12`'de):
  - **503 ve on uç:** süzgeç `IAsyncResourceFilter`; kapı kapalıyken
    `Response<NoContent>.Fail("LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING", 503)` döner ve model bağlamadan önce keser.
    `LegalEntitiesController` sınıf düzeyinde, G.1 satır 1–10'un on eylemini taşıyor.
    `LegalEntityLookupsController` (satır 11) ayrı denetleyici ve kapısız.
  - **Yetki kapıdan önce:** `[HasPermission]` her eylemde. Yetkilendirme ara katmanı ve yetki süzgeçleri kaynak
    süzgecinden önce çalışır.
  - **StartWait kapıyı açmaz:** `Task.Delay(StartWait)` kazanırsa yalnız Warning yazılır; `Open` yalnız başarılı
    denemede çağrılır.
  - **İstisna nesnesi yok:** kapının ve deponun `transfer_failed` günlük çağrılarında `Exception` argümanı yok, yalnız
    `GetType().Name` var. Kalıntı için bkz. B-3.
  - **Geri çekilme:** `RetryDelay(n)` = min(300, 5·2^(n−1)), üs 16'da kesiliyor (taşma yok). Deneme sınırı yok; aynı
    anda tek deneme; durdurma başarısızlık sayılmıyor.
  - **Ölçer:** `IMeterFactory.Create`; dört araç paketteki adlarla.
  - **Bakımsız kip:** yalnız `GetCandidateTenantsAsync` + `MarkerExistsAsync` okunuyor, yazma yok. İşaretsiz aday
    kiracı başarısız deneme sayılıyor (`UnmarkedCandidateTenant`).
  - **`IHostedService` / `BackgroundService` yok;** kapı Program.cs'ten başlatılan tekil (singleton).
- **Kiracı ve soft delete (üretim kodu okundu).**
  - Uygunluk süzgecinde `IsDeleted == false` var.
  - `GetEligibleIdsAsync` ve yazım süzgeci `TenantId` taşıyor; yazım süzgecinde `Id` ve uygunluk koşulu da var.
  - İşaret `_id`'si kiracı başına.
  - Aday kiracı okuması (`Distinct`) bilerek kiracılar arası: HTTP yüzeyi olmayan bir başlangıç bakımı.
  - Boş kiracı reddediliyor; deneme başarısız olur ve kapı kapalı kalır.
  - Silme çağrısı yok. Başka kiracının satırı 404 veriyor (H2).
- **Kanıtta gizli bilgi yok.** JWT, `Bearer` başlığı ve kimlik bilgili bağlantı metni taraması temiz. Tek eşleşme bir
  test Theory adındaki `mongodb://user:pw@localhost` örnek metni (`MdmOwnedMongoGuardTests`).

## Bulgular

| # | Önem | Bulgu |
|---|---|---|
| B-1 | kapandı | Kabul kaydı 01 koşul 1 (kanıt seviyesi): paket `d46afd73` `Teslim dilimleri` DL-1 satırı E4 diyor (`MOD-0220-legal-entity-foundation.md@42f0f29ba:2000`). Satır onaylı paket sürümünde ve tek seviye. Not: brifteki "~1644" satırı §22.4 AC-T4 metnidir; DL-1 satırı `:2000`'dedir. |
| B-2 | kapandı | Kabul kaydı 01 koşul 2 (tam süitler): kabul koşusunun zorunlu TAM SÜİT adımı aynı kod ağacında iki süiti süzgeçsiz Release koştu. app 3114/3114, api 1273/1274; tek atlama izinli. Bl598 :254 / :313 Passed, known_failures 0 (Dayanak). `full-suite-1`'in (@44bcf9038) iki kırmızısı (Platform Release çıktısı yok, Bl598) bu koşuda yok. |
| B-3 | düşük (bilinen, DEFERRED N-1) | Depo kendi günlükçüsünü `MasterDataAtomicWrite.RunAsync`'e veriyor. Bu korunan ortak dosya iki seyrek yolda istisna nesnesini günlüğe veriyor: geçici işlem hataları tükenince `:87` `LogWarning(exception, …)`, commit sonucu bilinmeyince `:122`. Günlük kategorisi `LegalEntityApprovalStatusBackfillStore` olur; G.4'ün sözü kapıyı ve deponun `transfer_failed` uyarısını bağlar, bu yolları değil. V2 bu iki yolu çalıştırmıyor. Kule bunu `DEFERRED.md`'de N-1 olarak zaten kaydetti; kabulü durdurmaz. |
| B-4 | bilgi | T7f'nin gerçekleşmesi paketin sözünden farklı. Paket: "kapı `AddHostedService` ile başlatılır → `MdmHttpHost` onu kaldırır → (a) 503". Betik ise Program.cs'teki `StartAsync` çağrısını `await Task.CompletedTask;` yapıyor, yani kapı hiç başlamıyor. Test ortamında gözlenen etki aynı: M1 kırmızı. Sabotaj "kapı Program.cs'ten başlatılmalı" kuralını ölçüyor; üretimde barındırılan servis olarak başlatmanın etkisini ölçmüyor. Kapsam okumasında `IHostedService` yok. |
| B-5 | bilgi | `summary.json:4`–`:5` ve `sabotage-summary.json` `kaynak` alanı talimatı v1.8 diye yazıyor; bu metin betikte sabit. İşçi v1.10'u izledi. v1.10 yalnız kule dalında (`6f0665f07`, tabandan sonra) ve betik sha256'sı olarak `fb21f164`'ü istiyor; koşunun değeri bu. |
| B-6 | bilgi (kuleye not) | Süzgeçli mimari `known_failures check` iki satırda `DÜZELDİ` verdi; ikisi de BL-615'in `AuditTrailStandardTests` satırları: `EveryServiceWithWriteCommands_HasALedger_AndCommandNamesAreUnambiguous` ve `EveryWriteCommand_IsAudited_OrADeclaredException_OrKnownDebt`. Sonuç `DÜZELDİ=2`, çıkış 0 (`known-failures-arch.txt:1`–`:3`). Tam süit app/api: 0. Kulenin borcu: `tests/known-failures.tsv` satır 2–3 `status=fixed` ve `last_verified_commit` güncellenir (silinmez), ardından `known_failures.py validate` koşar; satır sahiplerine haber verilir. Aynı not MDM-FU07-DL1 B-7'de de var. |
| B-7 | bilgi | Yerel `main` (`976db2ea3`) eski. Pakette `1b1a0680` sürümünü taşıyor ve #474'ü içermiyor. `origin/main` (`fa6b5d517`) ve taban `d46afd73`'ü taşıyor; onay satırı `origin/main`'de `approvals.tsv:138`. Kanıt kararını etkilemez. |
| B-8 | bilgi | Kapı tekil nesnesinin `Dispose`'u yalnız başarısız deneme sayacını durduruyor. `completed` ve `refused` sayaçları dispose sonrası korunmuyor. Paket D-7 yalnız "dispose sonrası başarısız deneme ve Error satırı yok" ister ve bunu V4 ölçtü. Ayrıca `StartAsync` en çok `StartWait` (10 s) bekler; bu sürede port açılmaz, `/health` da yanıt vermez. Paket B.1 bunu bilerek seçti. |

## AC başına sonuç

AC-1 geçti · AC-2 geçti · AC-3 geçti · AC-4 geçti · AC-5 geçti · AC-6 geçti · AC-7 geçti · AC-8 geçti · AC-9 geçti ·
AC-10 geçti · AC-11 geçti · AC-12 geçti · AC-13 geçti · AC-14 geçti.

## Sınırlar ve açık kayıtlar

- **O-6 (açık, ayrı iş).** Gerçek bir MDM süreci başlangıçta Mongo'ya ulaşamazsa, DL-1 öncesinden kalan
  `LegalEntityOperationalStatusMigration`'da yine durur. Bu çağrı `Persistence/DependencyInjection.cs:53-61`'de,
  eşzamanlı ve kapıdan önce koşuyor.
  - Karar 04'ün "servis açılsın"ı yalnız Bl598 testlerinin tanımladığı ölçüde geçerli: `MdmHttpHost.Variant`,
    `AddPersistence`'ı erişilebilir mongod ile koşar.
  - Dosya İzinli yolların dışında. Sahip ve tarih TBD (`DEFERRED.md`).
  - Bu kayıt O-6'yı kapatmaz; doğrulayıcı gerçek süreçte ölçmedi.
- **Sonraki MOD-0220 revizyonuna ertelenenler** (`execution/domains/master-data-management/work-packs/DEFERRED.md`,
  2026-12-02; kaynak `docs/records/reviews/MOD-0220/2026-12-02-d46afd73-son-bakis.md`):
  - (a) Beste notu: aktarım sürekli başarısız olursa on şirket ucu süresiz 503 döner. Alarm ya da hazırlık sinyali
    gerekiyor; O-7 ile birlikte. MdmService'te metrik dışa aktarıcı yok, yani dört sayaç bugün yalnız süreç içinde
    okunur. Gerileme riski orta.
  - (b) N-1 `MasterDataAtomicWrite.cs:87` / `:122` (B-3).
  - (c) N-2: AC-T14 (c) "Error" kuralına "(bakım açık)" eklenecek.
  - (d) N-3: AC-T7 (e) fail point'ine isteğe bağlı appName süzgeci.
  - (e) G.1 satır 5 ve 10 "author's choice, owner to confirm" → "owner confirmed (decision 05)".
  - Paket başlığı (Blueprint 8.7 adı) da bir sonraki revizyona girer.
- **Program.cs kesişimi (MDM-FU07-DL1).** İki dal da `Program.cs`'e ekleme yapıyor; ortak ata `52304dae3`'e göre:
  - FU07 (`feature/mdm/mdm-fu07-dl1-r1` @`b775888fa`): tek parça, satır 379'dan sonra +10.
  - 0220 r2 (`03ee0bc12`): üç parça. `using` satır 9'da; satır 472'den sonra +4 (iki kayıt); satır 619'dan sonra +5
    (kapı başlatma).
  - Parçalar ayrık. FU07 dalı `origin/main`'de değil. Birleştirme ölçülmedi: talimat v1.10'a göre sonra birleştiren
    taraf çözer, kule ölçer.
  - AC-T7 (f) ve AC-T7 (g) çapaları Program.cs satırlarına bağlı (`:629`, `:644`). FU07 önce girerse bu satırlar kayar;
    yeniden koşu gerekirse çapa ön denetimi bunu yakalar.
- **§22.5 sürüm adımları (bu kaydın kapsamı dışında; `summary.json:1346`).**
  - Adım 1: DL-1 main'e önce girer.
  - Adım 2: FU-RCS-15 aynı sürümde canlıya çıkar.
  - Adım 3: her ortamda işlem ön kontrolü ve sayım betiğiyle `--dry-run`. `bos_kiracili > 0` ya da çıkış 4 ise sürüm
    durur.
  - Adım 4: `kalan_draft = 0`.
  - Adım 5: kısa dondurma.
  - Adım 6: dağıtım. Her yeni kopya kendi aktarımı bitene kadar şirket uçlarında 503 verir; bu pencere bilgi satırıyla
    izlenir. Dağıtım aracı duraklayamıyorsa O-7 (hazırlık sondası kapıyı beklesin mi) o ortamdan önce karara bağlanır.
  - Adım 7: eski kopyalar kapanınca `--verify`.
  - Adım 8: işaretli kiracı çaresi (işareti sil, yeniden aktar).
  - Hiçbiri ölçülmedi. Sayım betiği yalnız tek kullanımlık mongod'da test edildi (AC-9).
- **Hazine D82/2 kapısı.** Paket "MDM WP accepted: code on main" diyor. Kod henüz main'de değil; PR, birleştirme ve
  canlı adımları kulenin ve sahibin işidir. Bu kayıt yalnız WP kabulüdür.
- **Tüketiciler.** G.1 satır 20–23'teki tüketicilerin (Platform, Hazine, CRM, SupplyChain, Manufacturing, Planning,
  Inventory, HCM, SafetyStock, Web) 503'ü nasıl karşıladığı ölçülmedi (§22.6a açık soru).
  - AC-T4 regresyon dumanı (manufacturing 11/11, supplychain 16/16, planning 19/19, web 6/6) uyumluluk kanıtı değildir.
  - AC-T4 takip kısmı, Platform okuma noktası 14 ve Hazine O-5 bu dilimin kabul şartı değil, açık.
  - TRM-14'ün tam kapanışı açık.
- **Eksik artefakt yok.** 132/132 eşit. TRX'ler commit'te.
- **Doğrulayıcının ölçmedikleri.**
  - Test, sabotaj, servis ve betik yeniden koşulmadı; sonuçlar commit'li özetlerden ve TRX'lerden okundu (TAM SÜİT
    TRX'leri ve W1'in on satırı ayrıca sayıldı).
  - Test kodu satır satır okunmadı; yalnız `LegalEntityApprovalBackfillStartupTests.cs`'in kapı satırları (G01…G10)
    ve sayım betiğinin Mongo çağrıları okundu.
  - Kabul betiğinin doğruluğu kod düzeyinde incelenmedi. Sabotajların çapa ve düzenlemesi ise okundu.
  - İşçi çalışma ağacının son durumu (`git status`) ölçülmedi.
  - main ile ve FU07 ile birleştirme, gerçek yığın, canlı ortam ve gerçek süreçte Mongo'suz başlangıç (O-6) ölçülmedi.
  - Kanıt bir özellik dalında; main'deki durum ölçülmedi.
- **Kulenin borcu.** `tests/known-failures.tsv` BL-615 iki satırı (B-6).

## Araç durumu

`acceptance_list` commit'ini kule, listeyi cc7b9fc3b'de commit'ledikten sonra doldurdu. `check`
`RECORD_PATH@COMMIT` ister ve commit'lenmemiş dosyayı okumaz, bu yüzden koşulmadı. Commit'lenmemiş liste aracın kendi
`check_list` işleviyle salt okunur denendi. Artefakt sha256'ları `accept-run-2` koşu kaydından alındı; baytlar
`523743024`'ten çıkarıldı. Sonuç: 14 satır, 0 engel. ID, ölçüt metni ve Zorunlu sütunu taslakla birebir aynı. Her
'geçti' satırının `Kanıt` sütunu `accept-run-2/summary.json@523743024…`'in ilgili AC satırıdır.
