# MVP-4 CT kabul kaydı — MOD-0191 DL-1 (r1 çekirdeği) · TASLAK · 2026-12-03

Durum: **TASLAK, karar verilmedi.** Bu dosya CT'nin ölçümünden önce repoda bulunan kanıtı toplar. "Sonuç" sütunu ve
"Karar" bölümü boştur; ölçümden sonra CT doldurur. Bu dosya kabul, kod, commit ya da dağıtım izni değildir.

Amaç: `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-DL2-ACTIVATION-MIGRATION.md` §1 başlama kapısı **G-4**
(paket §18 C: "DL-1 (r1 çekirdeği) için REP-001 kabul kaydı var ya da CT, r2 dilimlerinin DL-1 kabul kaydı olmadan
başlayabileceğini açıkça kaydetti").

Hazırlayan: salt-okunur araştırma ajanı (Claude, CT oturumu). Test, servis, build koşturulmadı; yalnız bu dosya yazıldı.

## Dondurulmuş kaynak

- `origin/main` @ `9ecce653c0f2a0d79757cc2054ca3facc38b6f94` (2026-12-03 16:23 +0300), `git fetch` sonrası ölçüldü.
- Taslağın yazıldığı worktree `wms-ct-01` HEAD `aa25421a1` (origin/main'in 859 commit gerisinde, 544 commit önünde;
  birleşme tabanı `58eb6fa90`). `services/Diten.SafetyStockService` ağacı HEAD ile `origin/main` arasında **aynı**
  (`git diff --stat HEAD origin/main -- services/Diten.SafetyStockService` boş). Aşağıdaki yol:satır atıfları bu ağaca göredir.
- Servis ağacına dokunan son commit `189128a6722ae35c4818773e30d869d1d52d90dd` (2026-10-20); o tarihten sonra servis kodu değişmedi.
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md` r7, sha256
  `588c451e7757fba6153f3c40c7bb51c2a3297d889d8d8586be394629e97ee14a` (HEAD ve `origin/main` aynı; main'e `f4bcb8342` ile girdi).
  Onay satırı `execution/approvals/approvals.tsv:116` (`origin/main`): `approve · HIGH`, yazan `bestepullukcu-alt`, onaylayan
  `GMG-ERP`, 2026-11-27; not sütunu "onay bekliyor — Ali (GMG-ERP); sahip kabulü Beste 2026-11-27; inceleme 588c451e KOŞULLU F-1..F-3
  DL-5 giriş koşulu".
- **DL-1 kapsamı (paket §22, :754 ve :763):** "çekirdek kayıt (r1, main'de): politika ve revision, manuel miktar Draft → InReview →
  Approved, okuma uçları, işlem-içi c izi"; gerekli kanıt seviyesi **E4**; kabul ölçütleri **AC-S01…AC-S11 (r1)** (paket :433-443).
  Paket §18 B (:554-562) AC-S01…S11'in "gerçek kaynak gerektiren maddeleriyle" canlı kabulde kapanacağını söyler.

## DL-1 kodu main'de mi, hangi PR ile girdi (ölçüldü)

| PR | Dal | Birleşme commit'i (`origin/main` atası) | Tarih | Commit'ler | İnceleme |
|---|---|---|---|---|---|
| #155 | `feature/sce/mod-0191-safety-stock-optimization` | `9144ef77b0c919356cb492def7f9e0e05e40d0ae` (head `1eb196a94`) | 2026-10-19 | `af923a8ef` Yöntem A hesaplayıcı, `48d03c268` oran düzeltmesi, `84255d76c` bellek içi revision çekirdeği, `fc7c4683e` okuma API iskeleti + MDM kontrolü, `3f83c0de8` politika revision kalıcılığı + işlem-içi yerel audit | yazar ElikPenco; `bestepullukcu-alt` APPROVED ve birleştirdi |
| #169 | `feature/sce/mod-0191-effective-quantity` | `a00538e1706dde4728faa30c63674eb5c67c6c06` (head `189128a67`) | 2026-10-21 | `8de646c8c` manuel etkin miktar, `189128a67` okuma sözleşmesi v1.0 / v1.1 DRAFT | aynı |

`git merge-base --is-ancestor` ile ikisi de `origin/main`'in atası (ölçüldü). `git log origin/main -- services/Diten.SafetyStockService`
yalnız bu yedi commit'i verir.

## CI sonuçları (PR kontrolleri ve bugünkü main; GitHub Actions)

| Koşu | safety-stock-calculation | safety-stock-policy-state | safety-stock-read | Not |
|---|---|---|---|---|
| PR #155 head (2026-10-19), iş 118096696852 / 118096696972 / 118096696868 | 34/34, atlanan 0 | 18/18, atlanan 0 | 33/33, atlanan 0 | |
| PR #169 head (2026-10-20), iş 118561497337 / 118561497315 / 118561497185 | 34/34, atlanan 0 | 18/18, atlanan 0 | 46/46, atlanan 0 | |
| `origin/main` `9ecce653c` push koşusu 47115192323 (2026-12-03), iş 144284175270 / 144284175204 / 144284175177 | 34/34, atlanan 0 | 18/18, atlanan 0 | 46/46, atlanan 0 | Koşunun genel sonucu `failure`: kırmızı satır `service-tests (auth-app)` — SafetyStock dışı |

- CI'da Mongo testleri gerçekten koştu: iş akışı `DITEN_TEST_MONGOD`'u sabit mongod **7.0.28**'e ayarlar
  (`.github/workflows/service-tests.yml:167-177`; PR head'lerinde de aynı satır var: `1eb196a94:…:136`, `189128a67:…:143`) ve
  Read takımında atlanan test 0'dır (değişken yoksa Mongo testleri `Skip` olur, `PolicyMutationMongoTests.cs:13-31`).
- İki PR'da da kırmızı kontroller var: `phase1` (iki koşu), `service-tests (platform-app)`; #155'te ayrıca `auth-app`, #169'da
  `planning-tests`. Nedenleri bu taslakta **ölçülmedi**. PR gövdeleri mimari (127/17) ve Web (5222/38; 5219/42) kırmızılarının
  aynı gün main'deki sayıyla eşit olduğunu ve "dal-özel yeni kırmızı 0" olduğunu beyan eder — beyandır, depoda koşu kaydı yok.
- REP-001 §3: CI günlükleri ve PR gövdeleri depoda değildir; REP-001 v2 `evidence` alanı için CT'nin `scripts/run_record.py` ile
  koşu kaydı üretmesi gerekir (aşağıda "CT'nin koşturacağı komutlar").

## Audit / handoff kayıtları (repoda bulunan)

- `tests/architecture/audit-ledger/Diten.SafetyStockService.md` — iki `c` yolu izi (`IPolicyMutationStore.ExecuteAsync`,
  `IManualQuantityStore.ExecuteAsync`), BL-501 bekliyor; `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs:90,170-171`
  bu defteri mimari teste bağlar.
- `docs/records/audits/2026-11/mvp4-developer-handoff-01/README.md:11` — "geçici SafetyStockService çekirdek, politika/revision, okuma,
  gerekçeli manuel miktar ve MRP tüketici sözleşmesi dilimleri main'de".
- `docs/records/acceptance-reports/` ve `docs/records/audits/**` altında MOD-0191 için **kabul kaydı yok** (ölçüldü; WP G-4 ile aynı).
- MOD-0191 için CT kuyruğu satırı yok (`git grep MOD-0191 origin/main -- '*CT-QUEUE*.tsv' '*queue*.tsv'` boş); REP-001 v2 künyesinin
  `queue` / `work_package` alanları bu yüzden doldurulamaz (açık nokta 1).

## Test düzeni (kaynaklardan)

- Takımlar: `services/Diten.SafetyStockService/tests/` altında üç proje — `Diten.SafetyStockService.Calculation.Tests`,
  `Diten.SafetyStockService.PolicyState.Tests`, `Diten.SafetyStockService.Read.Tests`.
- Mongo: Read takımındaki Mongo testleri kendi replica set'ini başlatır (`PolicyMutationMongoTests.cs:222-270`, `OwnedMongoConnection`):
  `MOD0191_TEST_MONGO_URI` verilmişse onu kullanır; yoksa `DITEN_TEST_MONGOD` ikilisiyle `--replSet rs-mod0191`, `--bind_ip 127.0.0.1`,
  port `31994 + k·1000` (k = 0…16, ilk boş olan; 31994…47994) ve geçici `dbpath`. `Assert.InRange(server.Port, 27022, 49151)`
  (`:175`) 27017–27021'i dışlar. **27017 kullanılmaz**; `MOD0191_TEST_MONGO_URI` boş bırakılmalı.
- Bu makinede bulunan ikili: `C:\Program Files\MongoDB\Server\9.0\bin\mongod.exe` (ölçüldü). CI 7.0.28 kullanır; sürüm farkı not edilmeli.
- HTTP testleri `WebApplicationFactory<Program>` + `ConfigureTestServices` ile MDM ve depo arayüzlerini taklit eder
  (`ManualQuantityHttpTests.cs:67-77`); izin ve kapsam davranışı ölçülür, gerçek MDM / Platform ölçülmez.

## Kabul listesi (REP-001 §6.2 biçimi)

İlk yedi sütun paketten (r7 :433-443, metin kısaltıldı; tam metin pakettedir). "Gerçek sonuç" ve "Sonuç" boş; CT ölçümden sonra
doldurur. "Kanıt" sütunu bugün repoda olanı gösterir; "Durum" sütunu bu taslağın sınıflamasıdır: **kanıtlı** = ölçütün DL-1'de
istenen parçası için üretim kodu + test var, CT'nin koşu kaydı bekleniyor; **kısmi** = bir parçası kanıtlı, bir parçası ölçülmedi;
**DL-1'de ölçülemez** = ölçüt dış üretici ya da sonraki dilim ister (paket §18 B).

| ID | Ne kontrol edilir | Neden | Nasıl | Beklenen sonuç | Ekran mı | Zorunlu | Gerçek sonuç | Sonuç | Kanıt | Durum / ölçülmeyen |
|---|---|---|---|---|---|---|---|---|---|---|
| AC-S01 | Policy dışı stok, forecast, MRP önerisi, PO kayıtlarına MOD-0191 yazıcısı yok; inventory erişimi yalnız availability okuması | SoR sınırı | Kod taraması + paketin istediği contract testi | Yabancı kayıt yazıcısı 0 | hayır | evet | | | Kod: yalnız kendi altı koleksiyonu (`src/Diten.SafetyStockService.Persistence/SafetyStockMongoContext.cs:17-22`, `mod0191_*`); dış HTTP istemcisi yalnız MDM LegalEntity ve Product Master okuması (`src/Diten.SafetyStockService.Api/Program.cs:85-95`); inventory istemcisi yok | **kısmi** — kod okuması var; paketin istediği "contract testi" repoda **yok**. Ölçülmedi — CT koşturmalı: tarama komutu K-3 |
| AC-S02 | Her kayıt Tenant + sunucuda doğrulanmış LE ile sorgulanır; iki tenant / iki LE birbirini görmez; kapsam daralınca eski seçim API'de erişim vermez | Kiracı izolasyonu | Test | Yabancı → 404 / boş | hayır | evet | | | `tests/…Read.Tests/PolicyReadQueryHandlerTests.cs:63` (başka tenant NotFound), `:71` (başka LE NotFound), `:81` (kapsam dışı satır → liste kapalı hata), `:16`, `:27`; `PolicyMutationMongoTests.cs:70-72` (gerçek Mongo, başka şirket → NotFound); `ManualQuantityMongoTests.cs:110-111` (boş seri kapsamı → NotFound); `WriteHttpTests.cs:38-53` (şirket başlığı yok → 403); `ReadHttpTests.cs:56-59` | **kısmi** — iki-tenant testi işleyici düzeyinde taklit depoyla; Mongo düzeyinde iki-tenant okuma testi yok. "Kapsam daralınca" maddesi gerçek Platform yetkili şirket kümesi ister; bugün geçici `MdmOnlyLegalEntityScopeReader` (`Program.cs:66`), paket §18 B ilk madde açık. Ölçülmedi — CT koşturmalı: K-1 |
| AC-S03 | Yalnız Yöntem A, açık fixture; eksik/yinelenen gün, kapsam/birim uyuşmazlığı, negatif talep, bozuk dönem, eksik/≤0 kapsama günü aday vermez; doğrulanmış 0 geçerli; canlı run kapalı | Hesap girdisi bütünlüğü | Birim test | Hatalı girdide aday yok | hayır | evet | | | `tests/…Calculation.Tests/MethodACalculatorTests.cs:42` (sıfır), `:156` (eksik gün), `:171` (yinelenen), `:185` (pencere dışı), `:201` (bilinmeyen/negatif), `:218` (kapsam), `:239` (birim), `:256` (kapsama günü), `:269` (ters aralık), `:282-347` (eksik meta, null); canlı run ucu yok — değerlendirme ucu 503 (`ReadHttpTests.cs:35-36`) | **kanıtlı** (CI 34/34). CT koşu kaydı bekleniyor: K-1 |
| AC-S04 | Aynı girdi aynı ham decimal aday ve izi; günlük toplam / gün sayısı × kapsama günü; taşmada aday yok; yuvarlama / kalıcı kayıt yok | Belirlenimci hesap | Birim test | Sabit örnekler eşit | hayır | evet | | | `MethodACalculatorTests.cs:13` (aday + iz), `:57`, `:73` (yuvarlama yok), `:87` (artık gün), `:108`, `:121` (sıra bağımsız iz), `:140` (iz anlık görüntüsü), `:373`, `:386` (taşma), `:399`, `:414`, `:428`; `Calculation` projesi kalıcılık katmanına bağlı değil | **kanıtlı** (CI 34/34). Paket: "Fixture kanıtı canlı kaynak veya AC kapanışı sayılmaz" (:436) — canlı kaynak parçası §18 B. CT koşu kaydı: K-1 |
| AC-S05 | Aday, manuel değişiklik, onaylı son değer ayrı; her manuel değişiklikte eski/yeni değer, gerekçe, aktör, zaman, revision görünür; gerekçesiz kayıt yok | İzlenebilirlik | Test + ekran | Gerekçesiz → kayıt yok; iz görünür | evet | evet | | | Gerekçe zorunluluğu kodda: `src/…Persistence/ManualQuantityMongoStore.cs:21` (boş gerekçe → Invalid); iz satırı aktör/gerekçe/miktar taşır (`:159`, `:238`); onay akışı ve iz sayısı `ManualQuantityMongoTests.cs:16-55` (3 iz satırı, `:43-44`); politika reddinde gerekçe `PolicyRevisionEngineTests.cs:81` | **kısmi** — manuel miktarda gerekçesiz istek için **test yok** (kod var); "eski/yeni değer görünür" ekran ister (DL-6) ve r1 kaydında önceki değer alanı yok; iz görünürlüğü defterde "bekliyor". Ölçülmedi — CT koşturmalı / DL-6 |
| AC-S06 | Revizyon/onay/eşzamanlılık çatışmasında 409 ve sıfır kısmi değişiklik; iş sürümü teknik Version'dan ayrı | Tutarlılık | Test | 409, değişiklik yok | hayır | evet | | | Depo: `PolicyMutationMongoTests.cs:54-55` (aynı anahtar farklı içerik → Conflict), `:59-60` (öz onay → Conflict), `:138-154` (eşzamanlı iki oluşturma → tek kazanan, tek iz); `ManualQuantityMongoTests.cs:29-31`, `:48-51`; bellek içi `PolicyRevisionEngineTests.cs:258` (eski sürüm), `:284`; HTTP eşlemesi kodda `Controllers/SafetyStockCommandController.cs:71`, `Controllers/ManualQuantityController.cs:76` (Conflict → 409) | **kısmi** — HTTP 409'u uçtan uca ölçen test **yok**; "iş sürümü teknik Version'dan ayrı" için ayrı test bulunmadı. Ölçülmedi — CT koşturmalı: K-1 + inceleme |
| AC-S07 | Demand v1 hiç çağrılmaz; v2 tüketici onayıyla Published/Superseded/Invalidated, eksik sayfa/checksum, gecikmiş olay, arıza kapalı davranış ortak testle | Kaynak bütünlüğü | Ortak sözleşme testi | v1 çağrısı yok; v2 kapalı davranışı | hayır | evet | | | Servis kaynağında Demand istemcisi yok (`Program.cs:82-95` yalnız MDM); hesap yalnız fixture alır | **DL-1'de ölçülemez** — v2 tüketici sözleşmesi ve ortak test yok (paket §18 B ikinci madde). "v1 çağrılmaz" kısmı tarama ile: K-3 |
| AC-S08 | BOM gereken senaryoda yalnız effective BOM; senaryo kararı yoksa BOM etkisi kapalı | Kaynak bütünlüğü | Sözleşme testi | Karar yokken BOM etkisi yok | hayır | evet | | | Servis kaynağında BOM istemcisi yok (tarama: K-3) | **DL-1'de ölçülemez** — senaryo kararı yok (§18 B üçüncü madde). Kapalı olduğu tarama ile: K-3 |
| AC-S09 | Tenant ekranları `_LayoutTenantShell`; 7 dil RESX; yükleme/boş/hata/izinsiz yüzey; yalnız Gateway; browser smoke | UI sözleşmesi | Tarayıcı smoke | Hepsi geçer | evet | evet | | | Ekran yok: manifest `Pages` boş (`WriteHttpTests.cs:75`); 5069 için Gateway rotası yok (`gateway/**/*.json` içinde `5069` yok, ölçüldü) | **DL-1'de ölçülemez** — ekranlar DL-6 / DL-7, Gateway X-1 / X-2 |
| AC-S10 | Beş onaylı komut ve değişmez geçici `c` audit'i aynı Mongo işleminde; audit arızasında sıfır iş etkisi, gerçek replica set ve sabotaj testiyle; BL-501 ayrıca açık | AUD-001 `c` yolu | Gerçek replica set testi | Her komutta geri alma | hayır | evet | | | `PolicyMutationMongoTests.cs:40-90` (Create/Revise/Submit/Approve/Reject, 6 iz satırı `:82`), `:95-136` (beş komutun her biri için `ThrowingAuditAppender` → politika/revision/iz sayısı ve sürüm değişmez); manuel miktar `ManualQuantityMongoTests.cs:61-94` (3 komut), `:96-131` (iz bozulunca okuma kapalı); defter `tests/architecture/audit-ledger/Diten.SafetyStockService.md`; CI Read 46/46 atlanan 0 | **kanıtlı** — test içi sabotaj (atan audit ekleyici). Üretim kodunda elle sabotaj (ör. iz eklemeyi işlem dışına alma) bu kabulde yapılmadı. BL-501 açık (paket bunu kapatmaz). CT koşu kaydı: K-1; isteğe bağlı sabotaj: K-2 |
| AC-S11 | MOD-0189'a aktarım yalnız onaylı, geçerli revision + bütünlük bilgisi; idempotency ve invalidation iki taraflı sözleşmeyle; sözleşme onaylanana kadar aktarım kapalı | Aşağı akış bütünlüğü | İki taraflı sözleşme testi | İki taraf yeşil; onaysız aktarım yok | hayır | evet | | | Üretici: etkin miktar okuması v1.1 (`ManualQuantityHttpTests.cs:29-64`: 401/403/200 alanları, 404 ≠ 503), sözleşme `services/Diten.SafetyStockService/contracts/drafts/safety-stock-read-v1.1.openapi.yaml` (DRAFT); tüketici: `services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/MrpUpstreamReaderTests.cs:105`, `:142`, `:154` (tek taraflı, sahte HTTP) | **kısmi** — sözleşme DRAFT, iki taraflı test ve sözleşme onayı yok (§18 B dördüncü madde); aktarım "push" yok, tüketici okur. Ölçülmedi |

Sayım (bu taslağın sınıflaması): **kanıtlı 3** (AC-S03, AC-S04, AC-S10) · **kısmi 5** (AC-S01, AC-S02, AC-S05, AC-S06, AC-S11) ·
**DL-1'de ölçülemez 3** (AC-S07, AC-S08, AC-S09). On bir ölçütün hiçbiri için depoda REP-001 koşu kaydı yok; hepsi CT ölçümü bekliyor.

## CT'nin koşturacağı komutlar (önerilen; koşturulmadı)

Temiz, ayrık bir worktree'de `origin/main` üzerinde (ana checkout'ta değil: Inventory `dotnet watch` ana checkout'u kilitler).
`run_record.py run` temiz ağaç ister (`git status --porcelain --untracked-files=all` boş); `__pycache__` gibi izlenmeyen dosya
olmamalı. `MOD0191_TEST_MONGO_URI` **boş** olmalı; aksi halde testler o adrese bağlanır. Komutlar Git Bash içindir.

**K-0 hazırlık**

```bash
git fetch origin main
git worktree add --detach ../ss-dl1-accept origin/main
cd ../ss-dl1-accept
unset MOD0191_TEST_MONGO_URI
export DITEN_TEST_MONGOD="C:/Program Files/MongoDB/Server/9.0/bin/mongod.exe"
git status --porcelain --untracked-files=all   # boş olmalı
```

**K-1 tam takım, süzgeçsiz, koşu kaydıyla** (üç proje; her biri ayrı koşu dizini)

```bash
python3 scripts/run_record.py run --out docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-calculation -- \
  dotnet test services/Diten.SafetyStockService/tests/Diten.SafetyStockService.Calculation.Tests/Diten.SafetyStockService.Calculation.Tests.csproj \
  --logger "trx;LogFileName=calculation.trx" --results-directory docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-calculation
python3 scripts/run_record.py run --out docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-policystate -- \
  dotnet test services/Diten.SafetyStockService/tests/Diten.SafetyStockService.PolicyState.Tests/Diten.SafetyStockService.PolicyState.Tests.csproj \
  --logger "trx;LogFileName=policystate.trx" --results-directory docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-policystate
python3 scripts/run_record.py run --out docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-read -- \
  dotnet test services/Diten.SafetyStockService/tests/Diten.SafetyStockService.Read.Tests/Diten.SafetyStockService.Read.Tests.csproj \
  --logger "trx;LogFileName=read.trx" --results-directory docs/records/audits/2026-12/mvp4-mod0191-dl1-01/run-read
```

Kabul şartı: Read takımında **Skipped = 0** (değişken eksikse Mongo testleri sessizce atlanır ve kanıt sayılmaz); bugünkü
main CI'daki beklenen sayılar 34 / 18 / 46. Koşu sonrası `python3 scripts/run_record.py verify <dizin>/run-record-v1.json`.

**K-2 isteğe bağlı üretim kodu sabotajı (AC-S10, AC-S05)** — ayrı bir geçici worktree'de, kayıt dışında; geri alınır:
(a) `MongoPolicyMutationStore` içinde audit ekleme çağrısını oturumsuz/işlem dışı yazıma çevir → `AuditWriteFailure_RollsBackEachCommand`
kırmızı beklenir; (b) `ManualQuantityMongoStore.cs:21`'den `string.IsNullOrWhiteSpace(command.Reason)` koşulunu kaldır → bugün
kırmızıya dönecek test **yok** (AC-S05 boşluğunu gösterir).

**K-3 tarama (AC-S01, AC-S07, AC-S08)**

```bash
git grep -n -i -E "inventory|demand|bom|purchase|mrp|forecast" origin/main -- services/Diten.SafetyStockService/src
git grep -n -E "AddHttpClient|GetCollection<" origin/main -- services/Diten.SafetyStockService/src
```

Beklenen: yalnız `Calculation` içindeki fixture adları (`DailyDemand*`) ve iki MDM istemcisi; altı `mod0191_*` koleksiyonu.

## Açık noktalar (CT kararı)

1. **Kayıt yeri ve biçimi:** REP-001 §3 / §6.1 kabul kaydını `docs/records/audits/<yyyy-aa>/` altında ve v2 künyesiyle ister;
   bu taslak görev gereği mevcut `acceptance-reports/<yyyy-aa>/<iş>/CT-DISPOSITION.md` düzenini izler. MOD-0191 için kuyruk satırı
   yok; `scripts/acceptance_record.py check` bu yüzden koşamaz (MVP-6 kaydındaki "eski biçim" durumuna benzer). Kuyruk satırı
   açılıp v2 künyesi yazılacak mı, yoksa bu düzen mi kullanılacak — CT.
2. **Karar türü:** AC-S07, AC-S08, AC-S09 ve AC-S02 / AC-S11'in canlı parçaları DL-1'de ölçülemez (paket §18 B). DL-1 için en fazla
   `conditional` mümkün görünür; alternatif G-4 yolu "r2 dilimleri DL-1 kabul kaydı olmadan başlar" CT kaydıdır. Seçim CT'nin.
3. **Test boşlukları:** AC-S05 gerekçesiz manuel miktar testi; AC-S06 uçtan uca HTTP 409 testi; AC-S01 contract testi;
   AC-S02 Mongo düzeyinde iki-tenant testi. Bunlar DL-1 kodunda mı (XMC-001 değil, aynı modül) yoksa DL-2 testleriyle mi
   kapanacak — CT / sahip (Beste).
4. **PR kırmızıları:** #155 / #169'daki `phase1`, `platform-app`, `auth-app`, `planning-tests` kırmızılarının main tabanıyla
   aynı olduğu yalnız PR gövdesinde beyan; ölçülmedi.
5. **mongod sürümü:** CI 7.0.28, bu makine 9.0. Kayıtta hangi sürümle koşulduğu yazılmalı.

## Karar

| Satır | İş | Karar | Gerekçe |
|---|---|---|---|
| — | MOD-0191 DL-1 (r1 çekirdeği) | | |

(CT ölçümden sonra doldurur.)
