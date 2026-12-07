# MOD-0191 WP-MOD0191-SMALL-01 — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-SMALL-01-timeprovider-and-temp-residue.md` (HAZIR, `ca48be4ea`;
  iş (c) CCC-62). **Kararlar:** CCC-7 (a, b), CCC-53 (DL-2 dalı), CCC-62 (F-1).
- **Dal:** `feature/scp/mod-0191-dl2-activation-migration`, taban `50f3a9c20`, uç `dac914c91` (worktree `C:/Users/Ali/erp-vnext-wt-0191-dl2`, temiz).
- **Sonuç:** **KABUL.** Bloklayan bulgu yok. Açık sahip kararı: S-A (aşağıda).

## 1. Commit'ler ve kapsam (`git diff --stat 50f3a9c20..dac914c91`: 6 dosya, +389 / −9 — hepsi §2.1 izinli kümede)

| Commit | İş | Dosyalar |
|---|---|---|
| `d0046b78f` | (a) saat soyutlaması | `MongoPolicyMutationStore.cs` (kurucu `TimeProvider? clock = null`, `_clock = clock ?? TimeProvider.System`; `:109` `now = _clock.GetUtcNow().UtcDateTime`) + yeni `PolicyMutationClockTests.cs` |
| `39ee15aed` | (b) geçici dizin temizliği | `PolicyMutationMongoTests.cs` (yalnız `OwnedMongoConnection` + `OwnedMongoDirectories`; `Context()` değişmedi) + yeni `OwnedMongoDirectoryCleanupTests.cs` |
| `8bc222d2c` | (c) F-1 | `Program.cs` +1 satır `builder.WebHost.ConfigureKestrel(options => options.Limits.MaxRequestHeadersTotalSize = 64 * 1024);` + yeni `RequestHeaderLimitTests.cs` (gerçek Kestrel, rastgele loopback port; 40/48 KB → 200, 70 KB → 431) |
| `dac914c91` | (d) testinin kararlılığı | kilit bırakma ayrı thread'de (tam koşuda thread havuzu doluyken `Task.Run` 2 sn pencereyi kaçırıyordu) |

Üretim farkını CT satır satır okudu: iş notuyla birebir, davranış değişikliği yalnız saat kaynağı ve başlık sınırı.
İş notu iki commit öngörüyordu, dört oldu (S-B) — amend yok, kabul edilebilir.

## 2. Bağımsız CT ölçümü (ayrık detached LF worktree @ `dac914c91`, `DITEN_TEST_MONGOD` = 9.0, Mongo URI yok, filtresiz)

| Takım | Sonuç |
|---|---|
| Calculation | 34 / 0 / 0 atlanan |
| PolicyState | 18 / 0 / 0 |
| Read | **98** / 0 / 0 (taban 88; +1 saat, +6 temizlik, +3 başlık) |

Sabotajlar (CT, filtreli koşu; geri alma `git checkout`, LF sha256 önce = sonra, `git status` temiz, worktree kaldırıldı):

| # | Değişiklik | Kırmızı | sha |
|---|---|---|---|
| SM-S6 | `Program.cs` `ConfigureKestrel` satırı silindi | `RequestHeaderLimitTests` 40 KB ve 48 KB kolları (2/3 kırmızı; 70 KB kolu yeşil kalır — beklenen) | `89ad4c55cef78f27` = |
| SM-S1 | `now = DateTime.UtcNow` (geri dönüş) | `PolicyMutationClockTests.CreateSubmitApprove_StampEveryInstantFromTheInjectedClock` | `f89d7875cf3c6728` = |

Geliştirici ölçümü (CT tekrarlamadı): SM-S2…S5 kırmızı, mimari 232 / 0.

## 3. İş (b) — neden ve kalıntı

- Neden (geliştirici ölçtü, zaman damgalı günlükle): `ProcessExit` çalışıyor, `Cleanup` giriyor; test süreci `Kill` ile `WaitForExit` arasında
  sonlanıyor (vstest kapanma süresi). `VSTEST_TESTHOST_SHUTDOWN_TIMEOUT=15000` ile dizin siliniyor (ölçüldü). İş notundaki B-6 olasılıklarının
  ikisi de değil.
- Süpürme ile kalıntı sınırlandı: 29 dizin / 5,7 GB → 6 / 1,2 GB (yalnız son bir saatin koşuları). Elle kalıntı silinmedi.

## 4. Açık

- **S-A (Beste):** kalıntının sıfıra inmesi için `VSTEST_TESTHOST_SHUTDOWN_TIMEOUT` runsettings/csproj ile — §2.1 dışı, ayrı küçük iş önerisi.
- Push / PR: modül sonu kuralıyla, DL-2 dalının push'unda (stray `docs/records/audits/2026-12/mod-0191-dl2/ct-kabul-01.md` PR'dan önce silinir).
