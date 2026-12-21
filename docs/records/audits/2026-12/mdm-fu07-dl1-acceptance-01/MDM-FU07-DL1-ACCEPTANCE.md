---
format: rep-001-v2
module: MOD-0290-FU07
work_package: MDM-FU07-DL1
queue: mdm
evidence_level: E4
required_evidence_level: E4
required_evidence_source: execution/domains/master-data-management/module-packs/MOD-0290-FU07-product-identifiers-gtin.md@52304dae3f8fb0ad3e8f685427e496503f56c8fe:495
decision: accepted
completion: WP Done
conditions: -
commit: 4474c2a51a82fc6365f6f765fabdcb016bcef4c7
evidence: docs/records/audits/2026-11/mdm-fu07-dl1/accept-run-2/run-record-v1.json@5ff9b1a79eb8357e05caca72d0496d1406c5683f
acceptance_list: docs/records/audits/2026-12/mdm-fu07-dl1-acceptance-01/MDM-FU07-DL1-ACCEPTANCE-LIST.md@4ee6baf56a83780d01a028654614e9c0c7cdecab
date: 2026-12-02
supersedes: -
verifier: Claude Opus 5.5 (claude-opus-5-5), bağımsız doğrulayıcı alt ajan; kule chore/ct/mdm-ct-02 oturumundan başlatıldı, kodu, testleri ve kabul betiğini yazmadı, test ve betik koşmadı
implementer: işçi oturumu local_9470cb6e (Ana veri › GTIN numaraları)
module_pack: execution/domains/master-data-management/module-packs/MOD-0290-FU07-product-identifiers-gtin.md@52304dae3f8fb0ad3e8f685427e496503f56c8fe
---

# Kabul kaydı — MDM-FU07-DL1

**Karar: kabul (doğrulayıcının kanıt kararı). Tamamlanma: WP Done (yalnız DL-1; Module Done değildir).**
MOD-0290-FU07 DL-1 ürün tanımlayıcı defterini (`mdm_product_identifiers`), GS1 öneklerini, deftere bağlı FG satış
kutusu GTIN'ini, taslak iptallerinde aynı işlemde geri çekmeyi, açılış göçünü ve `product-master-bundle` v1.1
`1.1.0-draft.17` okuma ekini getiriyor. Paket §17'nin DL-1'e ait 15 zorunlu ölçütünün 15'i tek bir `run_record`
koşusunda (`accept-run-2`) geçti; §18'in 14 sabotajının 14'ü tuttu. Aynı kod ağacında süzgeçsiz bir destek koşusu
(`full-suite-1`) üç süitin tamamını yeşil verdi. DL-2'nin beş ölçütü (AC-11, AC-12, AC-13, AC-14, AC-19) bu kabulün
konusu değil ve ölçülmedi; listede `N/A — DL-2 dilimi; bu kaydın kapsamı dışında, DL-2 kabulünde ölçülür`. Liste:
`MDM-FU07-DL1-ACCEPTANCE-LIST.md`.

## Dayanak (doğrulayıcının kendi ölçümü)

- Dal `feature/mdm/mdm-fu07-dl1-r1`, HEAD `5ff9b1a79`. Expected HEAD `52304dae3` sonrası beş commit, zincir sırayla:
  `ffe5b206a` (ebeveyn `52304dae3`; yalnız `docs/analysis/contracts/product-master-bundle.openapi.yaml`),
  `c6099ac97` (kod ve `sabotage-plan.json`), `6e9e02124` (yalnız `accept-run-1/` altında 57 dosya), `4474c2a51` (yalnız
  `ProductIdentifierMigrationTests.cs`), `5ff9b1a79` (yalnız `accept-run-2/` altında 57 dosya).
- Koşu kaydı: argv kabul betiğini `--base 52304dae3…` ve `--out-dir …/accept-run-2` ile koşuyor; `commit`
  `4474c2a51…`, `tree` `c577bd786…` (`4474c2a51^{tree}` ile aynı), `exit` 0, 56 artefakt. 56 artefaktın baytı ve
  sha256'sı `git show 5ff9b1a79:<yol>` ile ölçüldü: 56/56 eşit, eksik yok. Ağaçta listede olmayan tek dosya
  `run-record-v1.json`'un kendisi. `run_record.py verify` koşulmadı (HEAD koşunun commit'i değil); bu ölçüm onun yerine
  geçer.
- `summary.json`: `betik_sha256` `7e57a319…4c37`, `base` `52304dae3…`, `çıkış` 0, AC-1…AC-10, AC-15…AC-18, AC-20
  `geçti`, KAPSAM, STATİK (42/42) ve KNOWN_FAILURES `geçti`; `dl2_dışı` AC-11, AC-12, AC-13, AC-14, AC-19. Betiğin
  sha256'sı ve blob'u (`2dd5cd066`) taban ve koşu commit'inde aynı.
- Talimat v1.8 (`MDM-FU07-DL1-v1.8.md`, sha256 `a75c3dc8…`, kule dalında `3688b0726`). Paket `6237e54f…` taban
  commit'inde; onay satırı `approvals.tsv:127` (`approve`, HIGH). `Teslim dilimleri` DL-1 satırı E4 (`:495`); §23
  DL-1 için E4'ü "otomatik test + gerçek Mongo kalıcılığı + kiracı ve tüzel kişi kapsamı + denetim + hata yolları
  (yerel)" diye tanımlar.
- **Destek kanıtı, süzgeçsiz koşu** (künyenin `evidence`'ı değil):
  `docs/records/audits/2026-11/mdm-fu07-dl1/full-suite-1/run-record-v1.json@b775888fa1205487cc830f3babc7ec70967f31b4`.
  `b775888fa`'nın ebeveyni `5ff9b1a79`; yalnız `full-suite-1/` altında 13 dosya ekliyor. Koşu kaydı: `commit`
  `5ff9b1a79…`, `tree` `bc6505e1b…` (`5ff9b1a79^{tree}` ile aynı), `exit` 0, 12 artefakt; 12/12 bayt ve sha256
  `git show b775888fa:<yol>` ile eşit, eksik yok. `4474c2a51..5ff9b1a79` yalnız `accept-run-2/` ekler (dışında 0 yol),
  yani iki koşu aynı kodu ölçtü. Betik `full_suite.sh` (koşu kendini artefakt olarak kopyalıyor) üç projeyi süzgeçsiz,
  Release yapılandırmasında koşuyor; her `dotnet test` ve mimari `known_failures check` çıkışı 0 değilse 1 döner.
  TRX'ten doğrulayıcının saydığı: app 3073 toplam / 3073 Passed; api 1251 toplam / 1250 Passed / 1 NotExecuted
  (`ProductMasterContractFixtureTests.S4_Fixture_v11_is_the_contract_lines_current_file`, `CONTRACT_LINE_ABSENT`);
  mimari 231/231 Passed; `known-failures-arch.txt` `YENİ=0`, `BİLİNMİYOR=0`, `DÜZELDİ=2`, çıkış 0 (`stdout.txt:19`);
  `MdmDocumentClassMapsTests` 115/115 Passed, `Every_document_type_the_repositories_store_is_covered` dahil
  (`full-app.trx:895`). `stdout.txt:7`, `:12`, `:18`, `:24`. Yük kapısı eşik 12'nin altında başlatıyor
  (`stdout.txt:1`–`:3`, `:13`–`:14`). Kabul koşusu Debug, destek koşusu Release yapılandırmasında.
- Taban ve son testler aynı: app 222/222, api 347/348 (tek atlama `S4_Fixture_v11_is_the_contract_lines_current_file`,
  `CONTRACT_LINE_ABSENT`, paketin izin verdiği), mimari `AuditTrailStandardTests` 22/22. NotExecuted 0, failed 0.
- Sabotajlar 14/14 tuttu; tanımlı 14 = ölçülen 14; paket §18'in (1)…(14) sırasıyla bire bir eşleşiyor. Her koşuda
  beklenen kırmızı görüldü, `eksik` ve `sınıf_dışı_kırmızı` boş, derleme hatası yok, toplam = taban toplamı, geri alma
  bayt eşit, `git diff --exit-code` 0, `--out-dir` dışında `git status` boş, denetim testi geçti. Fazladan kırmızılar
  (S4, S5, S7, S12) yalnız beklenen testin sınıfında. Doğrulayıcı 14 düzenlemeyi `kule_tanımı` ile yan yana okudu: her
  biri tanımını gerçekleştiriyor (S5, S6, S14 kulenin "en küçük gerçekleşme" tarifine uyuyor).
- S8 artık belirleyici: `accept-run-1` S8'de 222/222 yeşil kaldı (koşu çıkışı 1, "AC-7 kaldı, AC-10 kaldı").
  Neden: göç tutucuları sırasız okunuyor, N2 tohumundaki rastgele kod / rezervasyon / oluşturma komutu / GSKU anahtarları
  en son emekli FG'yi (Y) bazen ilk getirdi. `4474c2a51` yalnız tohumu sabitledi; doğrulama değişmedi. Doğrulayıcı
  okuması: `_id`, ekleme sırası, `(TenantId, Gtin)` dizini ve kiracı önekli dört dizinin her sırasında Y ortada, yani
  `FirstOrDefault()` sabotajı her koşuda yanlış FG'yi seçer. Üretim seçimi bellekte `RetiredAt` azalan + `Id` ile
  belirleyici. `accept-run-2`'de S8 221/222, N2 kırmızı.
- Kapsam: `git diff --no-renames --name-only 52304dae3 5ff9b1a79` 175 yol (59 servis yolu, sözleşme YAML'ı, `sabotage-plan.json` ve iki kanıt dizininin 57'şer dosyası);
  hepsi talimat v1.8 İzinli yollarında, silinen yok. Auth, Platform, Platform.Common, Building.Blocks, Inventory,
  frontend, gateway, `.antigravity`, `tests/` ve `.github` dokunulmadı. Korunan yollarla tek kesişim
  `MdmDocumentClassMaps.cs` (talimatın "Roots eki hariç" istisnası). Var olan testlerde değişen yalnız talimatın izinli
  yedi dosyasından altısı. Koşunun KAPSAM adımı (HEAD `4474c2a51`) 118 yol gördü: 60 + `sabotage-plan.json` + `accept-run-1`'in 57'si
  (doğrulayıcı `git diff --name-only 52304dae3 4474c2a51` ile 118 ölçtü); işçinin "118, 0 dışarıda" sözü doğru.
- Satır satır okunan farklar: `MdmDocumentClassMaps.cs` iki `+` satırı (bir açıklama, bir satırda `typeof(ProductIdentifier),
  typeof(Gs1CompanyPrefix)`), `-` satırı yok, ekleme Roots listesinin ortasında (Y-1). Üç komut kaydı
  (`CancelLskuDraftCommand.cs`, `FinishedGoodDraftCancellationModels.cs`, `StockBehaviourModels.cs`): her birinde yalnız
  `IAuditDetailsProvider` arayüzü ve `[JsonIgnore] AuditDetails` özelliği ile bir açıklama.
- Güvenlik (üretim farkı okundu): defter deposunun her okuma ve yazma süzgecinde `TenantId`; geri çekme yumuşak silme
  (`IsDeleted`, `DeletedAt`), silme çağrısı yok; sabit kiracı yok. Yeni sekiz eylemin her birinde `[Authorize]` +
  `[HasPermission]` (dört anahtar); `ProductMasterController`'ın iki yeni okuması sınıf düzeyi
  `mdm.product-master.read` altında. Yeni altı komut `IAuditableCommand` + `IAuditMetadataProvider` +
  `IAuditDetailsProvider` ile `AuditForwardingBehavior` yolundan gider; doğrudan denetim yazımı yok. Göç koşucusu satır
  yazmaz, her GTIN için `MigrateFinishedGoodGtinsCommand`'ı MediatR'dan gönderir; komut `IAuditSystemActor`, kimlik
  `system:mdm-gtin-migration` (sabit UUID, `actor_type system`), çiti kapalı kiracı ve 503'te kiracıyı bırakır, hata
  açılışı durdurmaz.

## Bulgular

| # | Önem | Bulgu |
|---|---|---|
| B-1 | kapandı (kule kararı) | DL-2'nin beş ölçütü listede `N/A — DL-2 dilimi; bu kaydın kapsamı dışında, DL-2 kabulünde ölçülür`. Biçim aracın kendi öz testindeki kalıp (`N/A — bu dilimde …`, `acceptance_record.py:1329`), emsal `docs/records/audits/2026-10/pvg-dl3b-acceptance-02/LIST.md` ("bu kaydın kapsamı dışında (DL-7)"). Bu beş ölçüt bu kayıtta ÖLÇÜLMEDİ ve geçti sayılmaz. Kalan risk Sınırlar'da: `module-check` gerekçeli N/A'yı modül kapsamı sayabilir. |
| B-2 | kapandı | Kabul koşusu süitleri talimatın süzgeciyle koştu (app 222, api 348, mimari 22). Süzgeçsiz destek koşusu `full-suite-1` (`b775888fa`) aynı kod ağacında bunu kapattı: app 3073/3073, api 1250/1251 (tek izinli atlama), mimari 231/231, known_failures 0. Doğrulayıcı run_record'u, 12 artefaktın sha256'sını ve TRX sayılarını kendisi ölçtü (Dayanak). Paket ölçütleri genel bir "var olan testler değişmeden geçer" şartı koymuyordu; yine de birleştirme öncesi risk kapandı. |
| B-3 | kapandı | Talimat v1.8 DOĞRULA 7b / kule notu Y-2: `MdmDocumentClassMapsTests` `full-suite-1` app TRX'inde 115/115 Passed, `Every_document_type_the_repositories_store_is_covered` dahil (`full-app.trx:895`). 7b'nin fark yarısını doğrulayıcı ayrıca ölçtü: `-` satırı yok, `+` satırları yalnız açıklama ve iki `typeof`. Sınır: bekçi kabul koşusundan sonra ve ayrı bir koşuda, Release yapılandırmasında koştu; işçinin commit öncesi koşusu commit'li kanıtta yok. |
| B-4 | düşük | Yeni sekiz eylem için yetkisiz (403) ya da jetonsuz (401) yanıtı ölçen test yok. `[HasPermission]` her eylemde kod okumasıyla doğrulandı; `static.json` dört anahtarın src'de bulunduğunu ölçüyor. Paket §23 DL-1 E4 tanımında RBAC yok; SOP §23 E4 tanımında var. |
| B-5 | düşük (süreç sapması, kayıt) | Talimat tek kabul koşusu ve `accept-run-1` dizinini söylüyordu. `accept-run-1` (`6e9e02124`, kod `c6099ac97`) çıkış 1 verdi: S8 tutmadı, çünkü N2 tohumu belirleyici değildi. İşçi yalnız tohumu düzeltti (`4474c2a51`; doğrulama ve üretim kodu değişmedi, dosya İzinli). Kabul koşusu kulenin talimatıyla yeni dizinde (`accept-run-2`) yeniden yapıldı. `accept-run-1` kayıt olarak kalır; bu kabul ona dayanmaz. |
| B-6 | bilgi | `summary.json:5` ve `sabotage-summary.json` `kaynak` alanı talimatı v1.3 diye yazıyor; bu metin betikte sabit (`mdm_fu07_dl1_accept.py:3`–`:4`). İşçi v1.8'i izledi; v1.8'in istediği betik sha256'sı koşunun `betik_sha256`'sıyla aynı. |
| B-7 | bilgi (kuleye not) | Her iki koşuda `known_failures check` mimari `DÜZELDİ=2`: BL-615'in iki `AuditTrailStandardTests` satırı (`EveryServiceWithWriteCommands_HasALedger_AndCommandNamesAreUnambiguous`, `EveryWriteCommand_IsAudited_OrADeclaredException_OrKnownDebt`) geçiyor, çıkış 0. Kulenin borcu: `tests/known-failures.tsv`'de iki satır `status=fixed` ve `last_verified_commit` güncellenir (silinmez), ardından `known_failures.py validate`; satır sahiplerine haber verilir. Aynı durum MDM-0220-DL1 B-3'te de var. |
| B-8 | bilgi | İptal işleyicileri `IProductIdentifierRepository? identifiers = null` alıyor (eski test kurulumları derlensin diye); DI her zaman veriyor. `LskuRepository` defter deposunu kendisi kuruyor (`new ProductIdentifierRepository(...)`). İşlemsiz yol yalnız `AllowNonTransactionalWrites` (Development) açıkken çalışıyor, yoksa 503. Kabulü etkilemez. |

## AC başına sonuç

AC-1 geçti · AC-2 geçti · AC-3 geçti · AC-4 geçti · AC-5 geçti · AC-6 geçti · AC-7 geçti · AC-8 geçti · AC-9 geçti ·
AC-10 geçti · AC-11 N/A (DL-2, ölçülmedi) · AC-12 N/A (DL-2, ölçülmedi) · AC-13 N/A (DL-2, ölçülmedi) · AC-14 N/A
(DL-2, isteğe bağlı, ölçülmedi) · AC-15 geçti · AC-16 geçti · AC-17 geçti · AC-18 geçti · AC-19 N/A (DL-2, ölçülmedi) ·
AC-20 geçti.

## Sınırlar ve açık kayıtlar

- **DL-2 ölçütleri ölçülmedi.** AC-11, AC-12, AC-13, AC-14 ve AC-19 bu kayıtta yalnız kapsam dışı diye işaretli; hiçbiri
  ölçülmedi, geçti sayılmaz. DL-2 kabulü beşini de kendi kanıtıyla ölçmek zorundadır. `module-check` gerekçeli N/A'yı
  modül kapsamı sayabilir (`module_coverage`); bu kaydın N/A satırları modülü kapatmak için kullanılamaz. Module Done
  için DL-2 kabulü şarttır.
- **Eksik artefakt yok.** `accept-run-2`'nin 56 artefaktı ve `full-suite-1`'in 12 artefaktı kanıt commit'lerinde, bayt ve
  sha256 eşit. TRX'ler `git add -f` ile girmiş.
- **accept-run-1 kırmızı ölçümdür, kabul kanıtı değildir** (B-5).
- **Destek koşusunun yeri.** `full-suite-1` künyenin `evidence`'ı değil; listede yalnız destek olarak anılır. Kabul
  koşusu Debug, destek koşusu Release yapılandırmasında; ikisi aynı kod ağacını ölçtü. `full_suite.sh` işçinin geçici
  dizininden koştu; koşu kendini artefakt olarak kopyalıyor ve o kopya ölçüldü.
- **Paketten açık kalanlar.** §23 DL-1 canlı adımı: kademeli dağıtımda bütün eski kopyalar durduktan sonra göçün yeniden
  koşusu, pilot kiracıda göç raporunun okunup kuleye verilmesi, FG ucunda emekli GTIN'e 409, `identifiers/{gtin}`
  çözümlemesi ve `getSku` `identifiers[]` denetimi. §16 Gateway rotası (`/api/product-identifiers`,
  `/api/gs1-company-prefixes`): yalnız integration-agent, kuyruk satırı DL-1'den sonra; DL-1'de yazma uçlarını yalnız
  testler çağırır. K-16 Auth Viewer değişikliği ayrı XMC-001 işi: Auth sürümü pilot ve canlıda dağıtılıp doğrulanmadan
  DL-2 manifesti kaydolmaz (AC-19). AK-10 (`target`, onaylayan, ikinci kişi) TBD. AK-11 (LSKU `gtin`'in kalıcı null
  olması için stok ekibinin yazılı kabulü) açık; DL-1'i durdurmaz. F-3 stok ekibine haber kulenin işi. AK-6 rol verimi
  ölçümü DL-2 öncesi açık.
- **Kuleye not (B-7).** `tests/known-failures.tsv` güncellemesi: BL-615'in iki satırı `fixed` olur.
- **Program.cs kesişimi (MDM-0220-DL1 r2).** İki dal da `Program.cs`'e ekleme yapıyor. FU07 tek parça +10 satır (taban
  satır 379 sonrası). 0220 r2 (`bc14d68aa`) üç parça: `using` (satır 9), 472 sonrası ve 619 sonrası. Parçalar ayrık;
  birleştirme ölçülmedi. Talimat v1.8 bunu kulenin bildiği kesişim sayar; sonra giren çözer, kule ölçer.
- **Doğrulayıcının ölçmedikleri.** Test, sabotaj ve betik yeniden koşulmadı; sonuçlar koşuların commit'li özetlerinden ve
  TRX'lerinden okundu. Test kodu satır satır okunmadı; `StockBehaviourMongoTests.cs`,
  `ProductLegalEntityScopeWriteAdmissionContractTests.cs`, fikstür testi ve `ProductIdentifierMigrationTests.cs` farkları
  okundu. Kabul betiğinin doğruluğu kod düzeyinde incelenmedi. 401/403 yanıtları (B-4), main ile ve MDM-0220-DL1 r2 ile
  birleştirme, gerçek yığın ve canlı ortam ölçülmedi. Kanıt bir özellik dalında; main'deki durum ölçülmedi.
- **Onay.** Paket onay satırı `approvals.tsv:127` taban commit'inde ve `origin/main`'de var.
- Bu kayıt DL-1 iş paketinin kabulüdür; DL-2, Gateway, Auth K-16 ve canlı sıra tamamlanmadan Module Done değildir.

## Araç durumu

`acceptance_list` commit'ini kule, listeyi 4ee6baf56'da commit'ledikten sonra doldurdu. `check`
`RECORD_PATH@COMMIT` ister, commit'lenmemiş dosyayı okumaz; bu yüzden koşulmadı. Commit'lenmemiş liste için `check_list`
salt okunur denendi (aracın kendi işlevi, `accept-run-2` artefakt sha256'larıyla): 20 satır, 0 engel; ID, ölçüt metni ve
Zorunlu sütunu taslakla bire bir aynı. Her 'geçti' satırının `Kanıt` sütunu `accept-run-2` artefaktıdır; `full-suite-1`
yalnız `Gerçek sonuç` metninde destek olarak anılır.
