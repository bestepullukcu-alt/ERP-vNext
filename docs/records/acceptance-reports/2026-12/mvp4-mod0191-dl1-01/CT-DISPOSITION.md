# MVP-4 CT kabul kararı — MOD-0191 DL-1 (r1 çekirdeği) · 2026-12-03

Durum: **karar verildi — koşullu kabul.** Sahip Beste 2026-12-03'te sohbette ("191 koşullu kabul") karar verdi; karar kaydı
`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-11.md` **PP-1**. Bu kayıt
`execution/domains/supply-chain-execution/work-packs/WP-MOD0191-DL2-ACTIVATION-MIGRATION.md` §1 başlama kapısı **G-4**'ü açar
(paket §18 C: "DL-1 (r1 çekirdeği) için REP-001 kabul kaydı var …"). Bu kayıt kod, commit, push ya da dağıtım izni değildir;
modülü "Module Done" yapmaz.

Önceki sürüm: `CT-DISPOSITION-DRAFT.md` (commit `fb9fee9f9`; salt-okunur kanıt haritası, ölçüm öncesi). Bu dosya onun yerini alır;
taslağın kanıt haritası aşağıda korunmuş, "Gerçek sonuç", "Sonuç" ve "Karar" doldurulmuştur.

## Dondurulmuş kaynak

- `origin/main` @ `9ecce653c0f2a0d79757cc2054ca3facc38b6f94` (2026-12-03 16:23 +0300). CT ölçümü bu commit'te, ayrık ve temiz
  worktree `erp-vnext-wt-ss-dl1-accept`'te yapıldı (koşu kayıtlarının `tree` alanı `8ba27ad28b2816861e6242e4ae29b3e9bd01944e`).
- Servis ağacına dokunan son commit `189128a6722ae35c4818773e30d869d1d52d90dd` (2026-10-20); o tarihten sonra servis kodu değişmedi.
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md` r7, sha256
  `588c451e7757fba6153f3c40c7bb51c2a3297d889d8d8586be394629e97ee14a` (main'e `f4bcb8342` ile girdi). Onay satırı
  `execution/approvals/approvals.tsv:116` (`origin/main`): `approve · HIGH`, yazan `bestepullukcu-alt`, onaylayan `GMG-ERP`,
  2026-11-27; inceleme 588c451e KOŞULLU F-1..F-3 (DL-5 giriş koşulu).
- **DL-1 kapsamı (paket §22, :754 ve :763):** "çekirdek kayıt (r1, main'de): politika ve revision, manuel miktar Draft → InReview →
  Approved, okuma uçları, işlem-içi c izi"; gerekli kanıt seviyesi **E4**; kabul ölçütleri **AC-S01…AC-S11 (r1)** (paket :433-443).
  Paket §18 B (:554-562) AC-S01…S11'in "gerçek kaynak gerektiren maddeleriyle" canlı kabulde kapanacağını söyler.

## DL-1 kodu main'de (ölçüldü, taslaktan)

| PR | Dal | Birleşme commit'i (`origin/main` atası) | Tarih | Commit'ler | İnceleme |
|---|---|---|---|---|---|
| #155 | `feature/sce/mod-0191-safety-stock-optimization` | `9144ef77b0c919356cb492def7f9e0e05e40d0ae` (head `1eb196a94`) | 2026-10-19 | `af923a8ef` Yöntem A hesaplayıcı, `48d03c268` oran düzeltmesi, `84255d76c` bellek içi revision çekirdeği, `fc7c4683e` okuma API iskeleti + MDM kontrolü, `3f83c0de8` politika revision kalıcılığı + işlem-içi yerel audit | yazar ElikPenco; `bestepullukcu-alt` APPROVED ve birleştirdi |
| #169 | `feature/sce/mod-0191-effective-quantity` | `a00538e1706dde4728faa30c63674eb5c67c6c06` (head `189128a67`) | 2026-10-21 | `8de646c8c` manuel etkin miktar, `189128a67` okuma sözleşmesi v1.0 / v1.1 DRAFT | aynı |

`git log origin/main -- services/Diten.SafetyStockService` yalnız bu yedi commit'i verir.

## Ölçüm — CT koşuları (REP-001 koşu kaydı, `scripts/run_record.py run`)

Ortam (CT beyanı; koşu kaydı bu değerleri taşımaz): `DITEN_TEST_MONGOD` = `C:\Program Files\MongoDB\Server\9.0\bin\mongod.exe`
(mongod **9.0**; CI 7.0.28 kullanır), `MOD0191_TEST_MONGO_URI` **boş** (Read takımı kendi `rs-mod0191` replica set'ini başlattı;
27017 kullanılmadı). Komutlar süzgeçsiz tam proje koşusudur (`dotnet test <csproj> --logger trx --results-directory <koşu>/trx`).

Kanıt dizini (bu depoda, ölçüm worktree'sinden bayt bayt kopya): `docs/records/audits/2026-12/mvp4-mod0191-dl1-01/`.

| Koşu | Proje | UTC | Çıkış | Sonuç (TRX `Counters`) | `run-record-v1.json` sha256 | TRX sha256 |
|---|---|---|---|---|---|---|
| `run-Calculation` | `Diten.SafetyStockService.Calculation.Tests` | 19:08:04–19:08:14 | 0 | **34/34** geçti, 0 kaldı, atlanan 0 | `13324b3fd16f7f3bbfb826a9c7bd6487329d0841c98ed9d1efe2853c1483d24c` | `1bf6556c3c046f3c74b17994679ae7aecd36ebc4ad896e6010e850ce066082d0` |
| `run-PolicyState` | `Diten.SafetyStockService.PolicyState.Tests` | 19:08:37–19:08:42 | 0 | **18/18** geçti, 0 kaldı, atlanan 0 | `9c6ad2089950be8a165f3097c096d0c6d1105c8f3de1b07fd47b1f4df9538163` | `adaefcf793e6915eebe04b77ee0e19bea42361374daa7e3ffb6ca10e00916b83` |
| `run-Read` | `Diten.SafetyStockService.Read.Tests` | 19:08:42–19:08:58 | 0 | **46/46** geçti, 0 kaldı, atlanan 0 | `887d62204fae46860e9ecdf5ea0cc303bf1c830de4314bedf517fc6b53b190a2` | `7470d8a95f24a78540734205973ab5f7bee1504cececd116a7455af0f42a70cf` |

- Üç kaydın `commit` alanı `9ecce653c0f2a0d79757cc2054ca3facc38b6f94`; koşucu özeti `37bd43ba…` = o commit'teki ve bu worktree HEAD'deki
  `scripts/run_record.py` git blob'unun sha256'sı (ölçüldü).
- Read takımında 12 Mongo testi (`PolicyMutationMongoTests`, `ManualQuantityMongoTests`) TRX'te `Passed`; atlanan 0 olduğundan
  gerçek replica set testleri koştu (değişken yoksa `Skip` olurdu). Sayılar bugünkü main CI ile aynı (34 / 18 / 46).

**`run_record.py verify` (salt-okunur; 2026-12-03, worktree `wms-ct-01`, HEAD `ce2e1f983`, `PYTHONUTF8=1`):**

```text
$ python scripts/run_record.py verify docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-Calculation/run-record-v1.json
KOŞU KAYDI biçimi geçerli · commit 9ecce653c0f2 · çıkış 0
$ python scripts/run_record.py verify docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-PolicyState/run-record-v1.json
KOŞU KAYDI biçimi geçerli · commit 9ecce653c0f2 · çıkış 0
$ python scripts/run_record.py verify docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-Read/run-record-v1.json
KOŞU KAYDI biçimi geçerli · commit 9ecce653c0f2 · çıkış 0
```

Üçü de çıkış 0. `verify` kaydın biçimini ve adlandırdığı kod commit'ini denetler; artefakt baytlarını ölçmez. Artefaktların
baytları kopyadan sonra ayrıca karşılaştırıldı: on iki dosyanın tümünde kaynak ve kopya sha256 eşit, kayıttaki sha256 ve boyutla eşit.

Koşturulmayanlar: taslaktaki **K-2** (üretim kodu sabotajı) ve **K-3** (kaynak taraması) bu kabulde koşturulmadı. AC-S10'un sabotaj
kanıtı test içi (atan audit ekleyici) olarak kalır; AC-S01 / S07 / S08'in tarama parçası ölçülmedi (aşağıda koşul).

## Kabul listesi (REP-001 §6.2 biçimi)

İlk yedi sütun paketten (r7 :433-443, metin kısaltıldı; tam metin pakettedir). "Gerçek sonuç" CT koşularından; "Sonuç":
**geçti** = ölçütün DL-1'de istenen parçası üretim kodu + koşulan testle kanıtlı; **koşullu** = bir parçası kanıtlı, açık parçası
DL-2 testleriyle kapanır (PP-1); **DL-1'de ölçülemez** = dış üretici ya da sonraki dilim ister (paket §18 B), sonraki dilimlere bağlı.

| ID | Ne kontrol edilir | Neden | Nasıl | Beklenen sonuç | Ekran mı | Zorunlu | Gerçek sonuç | Sonuç | Kanıt | Açık parça |
|---|---|---|---|---|---|---|---|---|---|---|
| AC-S01 | Policy dışı stok, forecast, MRP önerisi, PO kayıtlarına MOD-0191 yazıcısı yok; inventory erişimi yalnız availability okuması | SoR sınırı | Kod taraması + paketin istediği contract testi | Yabancı kayıt yazıcısı 0 | hayır | evet | Kod okuması: yalnız kendi altı `mod0191_*` koleksiyonu, dış istemci yalnız MDM; contract testi yok, tarama (K-3) koşulmadı | **koşullu** | `src/Diten.SafetyStockService.Persistence/SafetyStockMongoContext.cs:17-22`; `src/Diten.SafetyStockService.Api/Program.cs:85-95` | contract testi → DL-2 |
| AC-S02 | Her kayıt Tenant + sunucuda doğrulanmış LE ile sorgulanır; iki tenant / iki LE birbirini görmez; kapsam daralınca eski seçim API'de erişim vermez | Kiracı izolasyonu | Test | Yabancı → 404 / boş | hayır | evet | İşleyici düzeyi (taklit depo) başka tenant / LE NotFound, gerçek Mongo başka şirket NotFound, şirket başlığı yok 403 — Read 46/46 | **koşullu** | `run-Read`; `PolicyReadQueryHandlerTests.cs:16,27,63,71,81`; `PolicyMutationMongoTests.cs:70-72`; `ManualQuantityMongoTests.cs:110-111`; `WriteHttpTests.cs:38-53`; `ReadHttpTests.cs:56-59` | gerçek depoda iki-kiracı testi → DL-2; "kapsam daralınca" gerçek Platform yetkili şirket kümesi ister (geçici `MdmOnlyLegalEntityScopeReader`, `Program.cs:66`; §18 B) |
| AC-S03 | Yalnız Yöntem A, açık fixture; hatalı girdi aday vermez; doğrulanmış 0 geçerli; canlı run kapalı | Hesap girdisi bütünlüğü | Birim test | Hatalı girdide aday yok | hayır | evet | Calculation 34/34; değerlendirme ucu 503 (Read 46/46) | **geçti** | `run-Calculation`, `run-Read`; `MethodACalculatorTests.cs:42,156,171,185,201,218,239,256,269,282-347`; `ReadHttpTests.cs:35-36` | — |
| AC-S04 | Aynı girdi aynı ham decimal aday ve izi; taşmada aday yok; yuvarlama / kalıcı kayıt yok | Belirlenimci hesap | Birim test | Sabit örnekler eşit | hayır | evet | Calculation 34/34 | **geçti** (fixture düzeyi) | `run-Calculation`; `MethodACalculatorTests.cs:13,57,73,87,108,121,140,373,386,399,414,428` | canlı kaynak parçası §18 B (paket :436 "fixture kanıtı canlı kaynak … sayılmaz") |
| AC-S05 | Aday, manuel değişiklik, onaylı son değer ayrı; her manuel değişiklikte eski/yeni değer, gerekçe, aktör, zaman, revision görünür; gerekçesiz kayıt yok | İzlenebilirlik | Test + ekran | Gerekçesiz → kayıt yok; iz görünür | evet | evet | Onay akışı ve 3 iz satırı geçti (Read 46/46); gerekçe zorunluluğu kodda, testi yok | **koşullu** | `run-Read`; `ManualQuantityMongoTests.cs:16-55`; `ManualQuantityMongoStore.cs:21`; `PolicyRevisionEngineTests.cs:81` | gerekçesiz manuel miktar testi → DL-2; "eski/yeni değer görünür" ekran (DL-6) |
| AC-S06 | Revizyon/onay/eşzamanlılık çatışmasında 409 ve sıfır kısmi değişiklik; iş sürümü teknik Version'dan ayrı | Tutarlılık | Test | 409, değişiklik yok | hayır | evet | Depo düzeyi Conflict ve eşzamanlı iki oluşturmada tek kazanan geçti (Read 46/46, PolicyState 18/18) | **koşullu** | `run-Read`, `run-PolicyState`; `PolicyMutationMongoTests.cs:54-55,59-60,138-154`; `ManualQuantityMongoTests.cs:29-31,48-51`; `PolicyRevisionEngineTests.cs:258,284` | uçtan uca HTTP 409 testi → DL-2 |
| AC-S07 | Demand v1 hiç çağrılmaz; v2 tüketici onayıyla kapalı davranış ortak testle | Kaynak bütünlüğü | Ortak sözleşme testi | v1 çağrısı yok; v2 kapalı davranışı | hayır | evet | Ölçülmedi (Demand istemcisi yok, ortak test yok) | **DL-1'de ölçülemez** | `Program.cs:82-95` (yalnız MDM) | paket §18 B ikinci madde; sonraki dilimler |
| AC-S08 | BOM gereken senaryoda yalnız effective BOM; karar yoksa BOM etkisi kapalı | Kaynak bütünlüğü | Sözleşme testi | Karar yokken BOM etkisi yok | hayır | evet | Ölçülmedi (BOM istemcisi yok) | **DL-1'de ölçülemez** | — | §18 B üçüncü madde; sonraki dilimler |
| AC-S09 | Tenant ekranları `_LayoutTenantShell`; 7 dil RESX; durum yüzeyleri; yalnız Gateway; browser smoke | UI sözleşmesi | Tarayıcı smoke | Hepsi geçer | evet | evet | Ölçülmedi (ekran yok: manifest `Pages` boş; 5069 Gateway rotası yok) | **DL-1'de ölçülemez** | `WriteHttpTests.cs:75` | DL-6 / DL-7, Gateway X-1 / X-2 |
| AC-S10 | Beş onaylı komut ve değişmez geçici `c` audit'i aynı Mongo işleminde; audit arızasında sıfır iş etkisi, gerçek replica set ve sabotaj testiyle; BL-501 ayrıca açık | AUD-001 `c` yolu | Gerçek replica set testi | Her komutta geri alma | hayır | evet | `FiveCommands_…` ve `AuditWriteFailure_RollsBackEachCommand` (Create/Revise/Submit/Approve/Reject), `AuditFailure_RollsBackQuantityAndPolicyLock` (Create/Submit/Approve) gerçek replica set'te `Passed`; atlanan 0 | **geçti** | `run-Read` (TRX); `PolicyMutationMongoTests.cs:40-136`; `ManualQuantityMongoTests.cs:61-131`; `tests/architecture/audit-ledger/Diten.SafetyStockService.md` | BL-501 açık (paket kapatmaz); üretim kodu sabotajı (K-2) yapılmadı, sabotaj test içi |
| AC-S11 | MOD-0189'a aktarım yalnız onaylı, geçerli revision + bütünlük bilgisi; iki taraflı sözleşme; onaylanana kadar aktarım kapalı | Aşağı akış bütünlüğü | İki taraflı sözleşme testi | İki taraf yeşil; onaysız aktarım yok | hayır | evet | Üretici tarafı etkin miktar okuması (401/403/200, 404 ≠ 503) geçti (Read 46/46); sözleşme DRAFT, iki taraflı test yok | **koşullu** | `run-Read`; `ManualQuantityHttpTests.cs:29-64`; `contracts/drafts/safety-stock-read-v1.1.openapi.yaml`; tüketici `MrpUpstreamReaderTests.cs:105,142,154` (koşulmadı) | iki taraflı sözleşme testi → DL-2; sözleşme onayı §18 B dördüncü madde |

Sayım: **geçti 3** (AC-S03, AC-S04, AC-S10) · **koşullu 5** (AC-S01, AC-S02, AC-S05, AC-S06, AC-S11) ·
**DL-1'de ölçülemez 3** (AC-S07, AC-S08, AC-S09). Kaldı: 0.

## Araç denetimi — `scripts/acceptance_record.py check`

Bu kayda **uygulanamaz**; künye eklenmedi. Nedenler (ölçüldü):

1. **Kuyruk yok:** REP-001 §6.1 v2 künyesi yalnız katı kuyruklu (`strict=yes`) CT'lerin kabul kayıtları içindir; `work_package` ve
   `queue` "kuyruk satırının kimliği ve kayıtlı kuyruk"tur. MOD-0191 DL-1 için CT kuyruğu satırı yok; bu alanlar ancak uydurularak
   doldurulabilir. Uydurma bir v2 künyesi `docs/records/` altındaki v2 kayıt grafiğine (`v2_records`, `supersedes`) de girerdi.
2. **Tek koşu kaydı:** `evidence` tek bir `run-record-v1.json@commit` alır; bu kabulün kanıtı üç ayrı koşudur.
3. **Kanıt commit'i kod commit'inden ayrılmamalı:** araç, kanıt commit'inin kod commit'inden (`9ecce653c`) yalnız koşu dizini ve yeni
   kabul belgeleriyle ayrılmasını ister. Bu kayıt `wms-ct-01` dalına girecek; o dal `9ecce653c`'den çok sayıda başka dosyada ayrılır.
4. **Kayıt yeri:** araç kabul kaydını ve listesini `docs/records/audits/` altında ister; bu kayıt (görev gereği) mevcut
   `acceptance-reports/<yyyy-aa>/<iş>/CT-DISPOSITION.md` düzenini izler (MVP-6 Q500–Q505 kayıtlarıyla aynı).
5. **AC kimliği:** paket ölçütleri `AC-S01` biçimindedir; `module_pack` bağı ve `module-check` `AC-<n>` ister.
6. **Karar türü:** araç `conditional` kararı tasarım gereği çıkış 1 verir ("a record, not an acceptance").

Aracın taslağa (commit'li, künyesiz) gerçek çıktısı, salt-okunur, 2026-12-03:

```text
$ python scripts/acceptance_record.py check docs/records/acceptance-reports/2026-12/mvp4-mod0191-dl1-01/CT-DISPOSITION-DRAFT.md@fb9fee9f9 --module MOD-0191
ENGEL künye yok — REP-001 §6.1
sonuç: engel
çıkış: 1
```

Bu kayıt için de sonuç aynı olur (künye yok, kayıt commit'li değil). Kanıtın doğrulanabilir parçası `run_record.py verify` ve yukarıdaki
sha256 karşılaştırmasıdır. Bu kayıt "eski biçim" bir CT kararıdır; kuyruklu bir v2 kabulü değildir.

## Karar

| Satır | İş | Karar | Gerekçe |
|---|---|---|---|
| PP-1 | MOD-0191 DL-1 (r1 çekirdeği) | **Koşullu kabul** (Beste, 2026-12-03) | Kanıtlı ve ölçüldü: AC-S03, AC-S04, AC-S10 — üç takım `9ecce653c`'de süzgeçsiz 34/34, 18/18, 46/46, atlanan 0, gerçek replica set (mongod 9.0). Kısmi ölçütlerin test boşlukları DL-2 testleriyle kapanır; AC-S07 / S08 / S09 DL-1'de ölçülemez ve sonraki dilimlere bağlıdır. G-4 bu kayıtla açılır. Tamamlanma: yok (Module Done değil). |

**Koşullar (PP-1; DL-2 testleriyle kapanır, sahip Beste, tarih DL-2 kabulü):**

1. AC-S01 — inventory / yabancı kayıt yazıcısı için contract testi.
2. AC-S02 — gerçek depoda (Mongo) iki kiracı / iki LE izolasyon testi.
3. AC-S05 — gerekçesiz manuel miktar isteğinin reddini ölçen test (bugün `ManualQuantityMongoStore.cs:21` koşulu kaldırılsa kırmızıya dönecek test yok).
4. AC-S06 — uçtan uca HTTP 409 testi.
5. AC-S11 — iki taraflı (SafetyStock ↔ MOD-0189 Planning) sözleşme testi.

**Sonraki dilimlere bağlı (DL-1'de ölçülemez, paket §18 B):** AC-S07 (Demand v2 ortak sözleşme), AC-S08 (BOM senaryo kararı),
AC-S09 (ekranlar DL-6 / DL-7, Gateway X-1 / X-2). AC-S02 "kapsam daralınca" ve AC-S11 sözleşme onayı parçaları da gerçek kaynak ister.

**Açık kalanlar (karar değil, not):**

- BL-501 açık (paket kapatmaz); audit defteri `tests/architecture/audit-ledger/Diten.SafetyStockService.md` "bekliyor".
- K-2 (üretim kodu sabotajı) ve K-3 (kaynak taraması) koşturulmadı.
- PR #155 / #169'daki `phase1`, `platform-app`, `auth-app`, `planning-tests` kırmızılarının main tabanıyla aynı olduğu yalnız PR
  gövdesinde beyandır; ölçülmedi. `9ecce653c` push koşusundaki kırmızı `service-tests (auth-app)` SafetyStock dışıdır.
- mongod sürüm farkı: CT 9.0, CI 7.0.28; iki sürümde de sayılar aynı (34 / 18 / 46, atlanan 0).
