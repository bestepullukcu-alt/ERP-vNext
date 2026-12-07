# WP-MOD0191-SMALL-01 — Emniyet stoku: politika deposunda saat soyutlaması + test Mongo geçici klasör kalıntısı

Tarih: 2026-12-07 · Veren: CT (merkez, Beste adına) · Sahip: **Beste** · Yürüten: geliştirici oturumu (MVP-4)
Durum: **HAZIR (ready-for-dev) — CT 2026-12-07; K-3 ve K-4 kapandı (aşağıda). İş (c) eklendi (CCC-62).**

- **Modül:** MOD-0191 Safety Stock Optimization (supply-chain-execution), servis `Diten.SafetyStockService` (geçici, 5069), kiracı modülü, MVP-4.
- **Karar:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` **CCC-7** (satır 17): "(a) `MongoPolicyMutationStore.cs:107`
  `DateTime.UtcNow` → saat soyutlaması; (b) Read testlerinin `%TEMP%\mod0191-mongo-*` dizin kalıntısını temizleme." Kaynak: DL-2 CT kabul kaydı
  `docs/records/audits/2026-12/mod-0191-dl2/ct-kabul-01.md` §5 madde 2 ve 3 (yalnız DL-2 dalında, `50f3a9c20`).
- **Paket:** `execution/domains/supply-chain-execution/module-packs/MOD-0191-safety-stock-optimization.md` r7, LF sha256 `588c451e7757fba6…`
  (`origin/main` @ `84b0713e4`, 2026-12-07). Bu iş paket kapsamında küçük bir düzeltmedir (yeni davranış, uç, alan yok); paket §5 "kalıcı yazma
  dilimi" dosyaları (`services/Diten.SafetyStockService/**`) içinde kalır.
- **Yetki sırası:** paket > `domain-config.md` > `AGENTS.md` > `.antigravity/`.

Bu belge kod, commit, push, PR ya da dağıtım izni değildir.

Önek: `S = services/Diten.SafetyStockService/src/Diten.SafetyStockService.`, `R = services/Diten.SafetyStockService/tests/Diten.SafetyStockService.Read.Tests/`.
Ölçüm: DL-2 dalı `feature/scp/mod-0191-dl2-activation-migration` @ `50f3a9c20` (geliştirici ucu `4eb67cd8d`) `git show` ile; `origin/main` `84b0713e4`.

## 0. Ölçümler

### 0.1 İş (a) — `DateTime.UtcNow`

| # | Ölçüm | Kanıt |
|---|---|---|
| A-1 | `S Persistence/MongoPolicyMutationStore.cs:107` `var now = DateTime.UtcNow;` — `MutateAsync` içinde **tek** zaman kaynağı; aynı `now` politika/revizyon `CreatedAtUtc` / `UpdatedAtUtc` (`:123`, `:129`, `:166`, `:194`, `:206`), karar anı `DecidedAtUtc` (`:186`) ve iz `OccurredAtUtc` (`:135`, `:215` → `Audit(...)` `:287-293`) alanlarına gider | DL-2 ucu; dosya 295 satır |
| A-2 | Dosya DL-2'de **değişmedi** (`git diff origin/main feature/scp/mod-0191-dl2-activation-migration -- …MongoPolicyMutationStore.cs` boş); satır numarası iki tabanda aynı | `git diff --stat` |
| A-3 | `services/Diten.SafetyStockService/src/**` içinde DL-2 ucunda kalan **tek** `DateTime.UtcNow` / `DateTime.Now` / `DateTimeOffset.UtcNow` budur (`main`'de ayrıca `ManualQuantityMongoStore.cs:69` vardı; DL-2 onu `TimeProvider`'a çevirdi) | `git grep -n -E "DateTime\.(Utc)?Now\|DateTimeOffset\.(Utc)?Now"` |
| A-4 | **Emsal (aynı servis, DL-2):** `ManualQuantityMongoStore(SafetyStockMongoContext context, IPolicyAuditAppender audit, TimeProvider? clock = null)` (`S Persistence/ManualQuantityMongoStore.cs:12-13`), `_clock = clock ?? TimeProvider.System` (`:23`), kullanım `_clock.GetUtcNow().UtcDateTime` (`:88`, `:268`, `:547`, `:604`) | DL-2 ucu |
| A-5 | DI: `builder.Services.AddSingleton(TimeProvider.System);` (`S Api/Program.cs:55`, DL-2); `AddScoped<IPolicyMutationStore, MongoPolicyMutationStore>()` (`:84`) — yeni parametre DI'dan çözülür, `Program.cs` değişmez | DL-2 ucu |
| A-6 | Kurucu çağrıları (test): `R ManualQuantityK1TestKit.cs:61,81`, `R ManualQuantityMongoTests.cs:156`, `R PolicyMutationMongoTests.cs:43,98,99,144,145` — iki parametreli; isteğe bağlı üçüncü parametre bunları **değiştirmeden** derler | `git grep "new MongoPolicyMutationStore"` |
| A-7 | Elle ayarlanan saat test yardımcısı **yalnız DL-2'de**: `public sealed class ManualClock(DateTimeOffset now) : TimeProvider` (`R ManualQuantityK1TestKit.cs:12-16`); `origin/main`'de dosya yok | `git ls-tree` |

### 0.2 İş (b) — `%TEMP%\mod0191-mongo-*` kalıntısı

| # | Ölçüm | Kanıt |
|---|---|---|
| B-1 | Dizini yaratan tek yer: `OwnedMongoConnection.Start()` — `Path.Combine(Path.GetTempPath(), $"mod0191-mongo-{Guid.NewGuid():N}")` + `Directory.CreateDirectory` | `R PolicyMutationMongoTests.cs:240-320`, yaratma `:258-259` (DL-2 ucu). Aynı yardımcı `main`'de de var; DL-2 dosyada yalnız `Context()`'i değiştirdi (`:156-181`, `git diff` 20+/3−), yardımcıya dokunmadı |
| B-2 | Hangi testten kalıyor: **tek bir test değil — Read takımındaki her Mongo testi.** `OwnedMongoConnection.Uri` yalnız `PolicyMutationMongoTests.Context(string)`'ten çağrılır (`:167`); bu bağlam Read takımındaki tüm `[PolicyMutationMongoFact]` / `[PolicyMutationMongoTheory]` testlerinin girişidir (`Context(` geçen dosyalar: `ManualQuantityActivationMongoTests.cs` 14, `PolicyMutationMongoTests.cs` 4, `ManualQuantityMongoTests.cs` 3, `MdmReferenceValidatorTests.cs` 2, `ProductMasterBaseUomReaderTests.cs` 2, `ManualQuantityMigrationMongoTests.cs` 1). `Lazy<string>` (`:242`) yüzünden **her test süreci bir dizin** bırakır; Calculation ve PolicyState takımları geçici dizin açmaz (`git grep GetTempPath` yalnız bu dosya) | `git grep -c` DL-2 ucu |
| B-3 | Temizlik yalnız `AppDomain.CurrentDomain.ProcessExit` olayında (`:274`) → `Cleanup` (`:304-319`): `process.Kill(entireProcessTree: true)` + `WaitForExit(5000)` (`:308`), ardından `Directory.Delete(full, recursive: true)` (`:317`). `Cleanup` istisnayı yakalamaz; `ProcessExit` içinde atılan istisna sessizce kaybolur | kod okuması |
| B-4 | Kalıntı bugün (2026-12-07, `C:\Users\Ali\AppData\Local\Temp`): **30 dizin**, toplam **7,3 GB** (tarih: 1 × 12-03, 28 × 12-04, 1 × 12-07); örnek dizin ~201 MB; içerik WiredTiger dosyaları (`WiredTiger`, `WiredTiger.lock`, `*.wt`, `_tmp`). Şu an `mod0191` için çalışan `mongod` **yok** (çalışan üç `mongod` başka takımların: `y1xladrn.aed` 58045, `diten-platform-owned-mongo-*` 63419, bir tanesi komut satırı okunamadı) — yani 30 dizinin hiçbiri kullanımda değil | `ls -d $TEMP/mod0191-mongo-*`, `du -sch`, `Get-CimInstance Win32_Process mongod.exe` |
| B-5 | CT kabul kaydı: "temizlik mongod sürecini kapatıyor ama dizinler kalıyor" (5 dizin CT silmiş, 29 duruyormuş) | `ct-kabul-01.md` §5 madde 3 |
| B-6 | **Neden [Ç] çıkarım, ölçülmedi:** Windows'ta `Kill` sonrası `WaitForExit(5000)` dönse de WiredTiger dosya kilitleri (özellikle `WiredTiger.lock`, `mongod.log`) kısa süre bırakılmıyor → `Directory.Delete` `IOException` / `UnauthorizedAccessException` atıyor → `ProcessExit` içinde yutuluyor. İkinci olasılık: `vstest` test sürecini `ProcessExit` çalışmadan sonlandırıyor (o zaman `mongod` da yaşardı — B-4'te yaşayan `mod0191` `mongod` olmaması bu olasılığı zayıflatır). Geliştirici ilk adımda nedeni **ölçer** (§2 İş b, adım 1) | — |

## 1. Başlama kapıları (fail-closed)

| # | Kapı | Durum |
|---|---|---|
| K-1 | Paket sha + `approvals.tsv` son satırı `approve` (WP-MOD0191-DL1-TEST-GAPS T-1 ile aynı) | **karşılandı** (`origin/main` `84b0713e4`) |
| K-2 | CCC-7 karar kaydı okunur | **karşılandı** (CT zinciri) |
| K-3 | **DL-2 CT kabulü** — WP-MOD0191-DL1-TEST-GAPS T-3 ile aynı kapı. DL-2 dalında `50f3a9c20` "KABUL — KOŞULLU" kaydı görülüyor; CT kabulün son halini başka bir oturumda ölçüyor. **Kabul kaydı gelince** CT tabanı (S-1) ve commit'i yazarak kapatır | **karşılandı** — CT kabul `618402ef2` (KOŞULLU, koşul canlı tur); canlı tur 01 `5017a05e1` GEÇTİ, tek bulgu F-1 → iş (c) |
| K-4 | **Dal tabanı (S-1)** — CT dalı açar | **karşılandı** — CCC-53: DL-2 dalının kendisi `feature/scp/mod-0191-dl2-activation-migration` @ `50f3a9c20`, worktree `C:/Users/Ali/erp-vnext-wt-0191-dl2` (LF, temiz) |
| K-5 | Ortam: WP-MOD0191-DL1-TEST-GAPS T-6 ile aynı (ayrık LF worktree; `DITEN_TEST_MONGOD`; 27017–27021 yok; aynı anda tek test koşusu; ana checkout'ta derleme yok) | koşulur |
| K-6 | Dilim başı taban koşusu (§4.3) | koşulur |

## 2. Kapsam

### İş (a) — saat soyutlaması

1. `S Persistence/MongoPolicyMutationStore.cs`: kurucuya **isteğe bağlı** `TimeProvider? clock = null` (A-4 deseni: alan `_clock = clock ?? TimeProvider.System`);
   `:107` `DateTime.UtcNow` → `_clock.GetUtcNow().UtcDateTime`. Başka satır, imza, davranış değişmez; `Program.cs` değişmez (A-5).
2. Yeni test (Read.Tests, yeni dosya `PolicyMutationClockTests.cs`; gerçek replica set, `[PolicyMutationMongoFact]`): `ManualClock` (A-7) sabit bir
   anla (ör. `2031-05-17T08:00:00Z`) depoya verilir; oluştur → gönder → onayla zincirinde politika `CreatedAtUtc` / `UpdatedAtUtc`, revizyon
   `CreatedAtUtc` / `UpdatedAtUtc` / `DecidedAtUtc` ve her iz belgesinin `OccurredAtUtc`'si **tam olarak** o ana eşittir; saat ilerletilince
   (`Now = …+1h`) sonraki komutun alanları yeni anı taşır. Gerçek saate bağlı iddia yok.

### İş (b) — geçici klasör kalıntısı

1. **Önce ölç (zorunlu):** B-6'daki iki olasılıktan hangisi — `Cleanup`'a geçici günlük (stderr) koyarak tek bir Read koşusunda `Directory.Delete`
   istisnasının türü/mesajı ya da `ProcessExit`'in hiç çalışmadığı görülür; günlük commit'e girmez, bulgu rapora.
2. **Düzeltme** (yalnız `R PolicyMutationMongoTests.cs` içindeki `OwnedMongoConnection`, `:240-320`; DL-2'nin değiştirdiği `Context()` hunk'ına dokunulmaz):
   - `Cleanup`: `Kill` + `WaitForExit` sonrası `Directory.Delete` **sınırlı yeniden denemeyle** (ör. 10 × 200 ms); son deneme de başarısızsa
     istisna yutulmaz, `Console.Error`'a dizin adıyla yazılır (sessiz kalıntı yok).
   - `Start`: yeni dizini açmadan önce **eski kalıntı süpürmesi** — `%TEMP%` altında yalnız `mod0191-mongo-` önekli, **kilidi alınabilen**
     (çalışan bir `mongod`'un `--dbpath`'i olmayan; ölçüt: `mongod.lock` boş/yok ya da dizin silinebiliyor) ve yaşı ≥ 1 saat dizinler silinir.
     Önek ve `%TEMP%` sınırı mevcut `:313-316` korumasıyla aynı; başka önekli dizine dokunulmaz (Platform `diten-platform-owned-mongo-*`,
     B-4'teki diğer `mongod`'lar).
   - Silme mantığı test edilebilmesi için aynı dosyada `internal static` bir yardımcıya alınır (ör. `OwnedMongoDirectories.Sweep(string tempRoot, TimeSpan minAge)`
     ve `DeleteWithRetry(string dir, int attempts, TimeSpan delay)`), `OwnedMongoConnection` onu çağırır.
3. Yeni test (Read.Tests, yeni dosya `OwnedMongoDirectoryCleanupTests.cs`; Mongo gerekmez, düz `[Fact]`): geçici bir kök altında
   (a) eski `mod0191-mongo-x` dizini silinir; (b) yeni (< 1 saat) dizin kalır; (c) `other-prefix-x` dizinine dokunulmaz; (d) içinde açık tutulan
   (`FileShare.None`) bir dosya olan dizinde `DeleteWithRetry` kilit bırakılınca (ayrı görevde ~300 ms sonra `Dispose`) başarır; (e) kilit hiç
   bırakılmazsa istisna yutulmaz / hata yazılır. Gerçek `%TEMP%` yerine testin kendi kökü kullanılır.
4. Bu dilimde mevcut 30 dizin (B-4) **elle silinmez**; düzeltmeden sonra ilk Read koşusu süpürmeyi yapar ve rapora önce/sonra dizin sayısı +
   boyut yazılır. (Elle temizlik istenirse ayrı, açık onaylı adım — kalıcı silme.)

### İş (c) — F-1: istek başlığı sınırı (canlı tur 01, CCC-62)

Kaynak: `docs/records/audits/2026-12/mvp4-mod0191-dl2-01/ct-canli-tur-01.md` §3. `S Api/Program.cs` Kestrel başlık sınırını yükseltmiyor
(varsayılan 32 KB); gerçek hesapların jetonları 34–47 KB → her istek 431 (Gateway üzerinden ve doğrudan 5069, ölçüldü).

1. `S Api/Program.cs`: `var builder = WebApplication.CreateBuilder(args);` satırından sonra filo deseni — `builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestHeadersTotalSize = 64 * 1024);` (emsal: Inventory `Program.cs:28-31`, MDM `Program.cs:82-85`, Gateway `Program.cs:49`). Başka satır değişmez.
2. Yeni test `R RequestHeaderLimitTests.cs`: gerçek `Program` host'u (Kestrel, `TestServer` değil — `TestServer` başlık sınırını uygulamaz), ≥ 40 KB `Authorization` başlıklı `GET /health` → 200 (431 değil); 70 KB → 431 (sınırın 64 KB olduğunun kanıtı).
3. Sabotaj SM-S6: satır kaldırılır → test (40 KB kolu) kırmızı.

### 2.1 İzinli dosyalar

- `S Persistence/MongoPolicyMutationStore.cs` (yalnız kurucu + `:107`).
- `R PolicyMutationMongoTests.cs` (yalnız `OwnedMongoConnection` sınıfı ve aynı dosyaya eklenen silme yardımcısı; `:240-320` bölgesi).
- Yeni: `R PolicyMutationClockTests.cs`, `R OwnedMongoDirectoryCleanupTests.cs`.
- İş (c): `S Api/Program.cs` (yalnız tek `ConfigureKestrel` satırı), yeni `R RequestHeaderLimitTests.cs`.

**Değişmez (bağlayıcı):** `S Api/Program.cs` (iş (c)'nin tek satırı dışında); `S Persistence/ManualQuantityMongoStore.cs`; diğer `src/**`; var olan test dosyalarının geri kalanı
(`PolicyMutationMongoTests.Context()` dahil); `contracts/drafts/**`; `tests/architecture/**` (denetim defteri — bu iş yeni komut/yetki eklemez);
`frontend/**`, `gateway/**`, `.antigravity/**`, PlanningService, Building.Blocks.

## 3. Sabotaj (ayrık worktree; her biri geri alınır, LF sha256 önce = sonra, `git status` temiz)

| # | Yer | Geçici değişiklik | Kırmızı olması gereken |
|---|---|---|---|
| SM-S1 | `S Persistence/MongoPolicyMutationStore.cs:107` (üretim) | `_clock.GetUtcNow().UtcDateTime` → `DateTime.UtcNow` (geri dönüş) | `PolicyMutationClockTests` |
| SM-S2 | aynı dosya, `Audit(...)` çağrısı (`:135` ya da `:215`) (üretim) | `now` yerine `DateTime.UtcNow` | `PolicyMutationClockTests` (iz `OccurredAtUtc` kolu) — iddianın yalnız politika alanında değil izde de ölçüldüğünün kanıtı |
| SM-S3 | `OwnedMongoDirectories.DeleteWithRetry` (test altyapısı — ölçülen davranış budur) | tek deneme (`attempts = 1`) | `OwnedMongoDirectoryCleanupTests` (d) |
| SM-S4 | `OwnedMongoDirectories.Sweep` | önek denetimi kaldırılır | `OwnedMongoDirectoryCleanupTests` (c) |
| SM-S5 | `OwnedMongoDirectories.Sweep` | yaş eşiği kaldırılır | `OwnedMongoDirectoryCleanupTests` (b) |
| SM-S6 | `S Api/Program.cs` (üretim) | `ConfigureKestrel` satırı kaldırılır | `RequestHeaderLimitTests` (40 KB kolu) |

Not: SM-S3…S5 test altyapısındadır, çünkü (b) işinin "üretim kodu" test yardımcısının kendisidir; "testin kendi kopyasını bozmak" değildir —
sabotaj, yeni testin ölçtüğü **çağrılan** yardımcıya yapılır, testin içine değil (Çekirdek 10).

## 4. Kurallar ve ölçüm

### 4.1 Kurallar

- **Saat:** zamana bağlı iddia yalnız `ManualClock` ile; gerçek saat yok.
- **Kiracı:** yeni Mongo testi kendi rastgele kiracı / şirket kimlikleriyle.
- **Git (GIT-002):** `main`'e commit / push yok; stage yalnız açık dosya yoluyla; hook / imza atlanmaz. İki yerel commit:
  `fix(sce): MOD-0191 policy store clock via TimeProvider (CCC-7 a)`, `test(sce): MOD-0191 owned mongod temp dir cleanup (CCC-7 b)`.
  **Push / PR yok** — Beste'nin açık onayıyla; öncesinde taban birleştirilir (merge commit).

### 4.2 Teslim raporu

1. Taban (S-1), `git merge-base --is-ancestor <DL-2 kabul commit'i> HEAD`, dal adı.
2. İş (b) adım 1 bulgusu (neden; istisna türü/mesajı ya da `ProcessExit` gözlemi).
3. Commit listesi; `git diff --stat <taban>..<son>` (yalnız §2.1 dosyaları).
4. Takım sayıları başta / sonda: Calculation, PolicyState, Read — geçen / kalan / **atlanan** (atlanan Mongo testiyle kabul yok). Beklenen başlangıç
   DL-2 tabanında 34 / 18 / 88 (`ct-kabul-01.md` §2); sonda Read +yeni test sayısı.
5. Sabotaj tablosu SM-S1…S5: dosya:satır, kırmızı test + çıktı özeti, geri alma sha256.
6. `%TEMP%\mod0191-mongo-*` sayısı ve toplam boyutu: işe başlarken, son tam koşudan sonra (beklenen: koşunun kendi dizini de dahil 0; en çok
   o an çalışan süreçlerinki).

### 4.3 Ölçüm komutları (filtresiz; en fazla 2 tam koşu: başta + sonda)

- `dotnet test services/Diten.SafetyStockService/tests/Diten.SafetyStockService.Calculation.Tests`, `…PolicyState.Tests`, `…Read.Tests` (`--logger trx`;
  çıktı dosyaya).
- `dotnet test tests/architecture/…` (mimari takım; `ct-kabul-01.md` §2'de 232/0) — `src` değiştiği için bir kez sonda.
- Kapsam kanıtı: `git diff --name-only <taban>..<son>`; `git grep -n "DateTime.UtcNow" -- services/Diten.SafetyStockService/src` **boş**.

## 5. Açık sorular

| # | Soru | Sahip | Durum / öneri |
|---|---|---|---|
| S-1 | **Dal tabanı.** (a) DL-2 dalının CT'nin kabul ettiği ucundan kısa dal, PR DL-2 `main`'e girince (CCC-10 deseni); (b) `origin/main`'den kısa dal, bugün | Beste | **TBD** — CT önerisi **(a)** `feature/scp/mod-0191-small-01`: (1) CCC-10 aynı modülün DL-1 test işini DL-2 üzerine koydu, iki küçük iş aynı tabanda olursa CT kod kuyruğu tek sırada ilerler; (2) yeni saat testi DL-2'nin `ManualClock`'unu kullanır (A-7, `main`'de yok); (3) taban koşu sayıları DL-2 kabulüyle aynı (34/18/88). Teknik olarak (b) de mümkün: `MongoPolicyMutationStore.cs` DL-2'de değişmedi (A-2), `OwnedMongoConnection` hunk'ı DL-2'nin `Context()` hunk'ından ayrı (B-1) — ama (b)'de `ManualClock` kopyası gerekir ve DL-2 birleşince çakışma riski [Ç] |
| S-2 | Mevcut 30 kalıntı dizin (7,3 GB) bu işin ilk koşusunda süpürmeyle mi, yoksa önceden elle mi silinsin? | Beste | **TBD** — CT önerisi: **süpürmeyle** (düzeltmenin kanıtı olur); acil disk ihtiyacı varsa CT, Beste'nin açık onayıyla elle siler (kalıcı silme) |
| S-3 | Push / PR | Beste; birleştiren Ali (GMG-ERP) | **TBD** — DL-2 PR'ından sonra, DL-1 test işiyle birlikte ya da ayrı |

## 6. Kural haritası (AGENTS.md §6.1)

- **Daima:** `multi-tenancy`, `security-jwt`, `git-safety`, `code-style`, `docs-organization`, `cross-module-change-consent`.
- **Test / kanıt:** `status-reporting-and-evidence`, `dev-runbook`.

**Tahmini boyut:** üretim 1 dosya ~5 satır; test altyapısı ~60 satır; 2 yeni test dosyası ~150 satır; 0,5 gün.
