# MOD-0191 WP-MOD0191-DL1-TEST-GAPS — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-DL1-TEST-GAPS.md` (HAZIR `4e4769b3d`). **Kararlar:** PP-1, XX-3,
  CCC-10, CCC-11 (XMC-001: MOD-0189 test klasörüne tek yeni dosya), CCC-68.
- **Dal:** `feature/scp/mod-0191-dl1-test-gaps`, taban `dac914c91` (DL-2 + SMALL-01), uç `7fc498c4f`; worktree `C:/Users/Ali/erp-vnext-wt-0191-tg` temiz.
- **Sonuç:** **KABUL — iki sabotaj notuyla** (TG-S8, TG-S11; §4). Bloklayan bulgu yok.

## 1. Kapsam (CT ölçtü)

`git diff --stat dac914c91..7fc498c4f`: 7 dosya, **hepsi yeni** (`A`), +1229, değişen/silinen satır yok. SafetyStock ve PlanningService `src/**`
farkı boş; `.csproj`, var olan testler, `contracts/**` dokunulmamış. PlanningService'e tek dosya:
`services/Diten.PlanningService/tests/Diten.PlanningService.Cycles.Tests/SafetyStockReadContractConsumerTests.cs` (CCC-11 sınırı içinde).

| Commit | AC | Test dosyası |
|---|---|---|
| `7c0f6a056` | AC-S05 gerekçe zorunlu | `ManualQuantityReasonRequiredTests.cs` + ortak `Dl1GapTestHost.cs` |
| `d3dd2ca4b` | AC-S06 uçtan uca 409 | `ConflictEndToEndHttpTests.cs` |
| `c40a2e51f` | AC-S02 iki kiracı × iki şirket | `TwoTenantIsolationMongoTests.cs` |
| `80580e509` | AC-S01 yabancı yazıcı yok | `ForeignWriterContractTests.cs` |
| `7fc498c4f` | AC-S11 üretici + tüketici | `EffectiveReadProducerContractTests.cs` + PlanningService tüketici testi |

## 2. Bağımsız CT ölçümü (ayrık detached LF worktree @ `7fc498c4f`, `DITEN_TEST_MONGOD` = 9.0, Mongo URI yok, filtresiz)

- SafetyStock Read: **114 / 0 / 0 atlanan** (taban 98; +16 yalnız yeni testler).
- Sabotajlar (CT; geri alma `git checkout`, LF sha256 önce = sonra `e795a94067d8312d`, `git status` temiz, worktree kaldırıldı):

| # | Değişiklik (üretim) | Kırmızı |
|---|---|---|
| TG-S4 | `ManualQuantityMongoStore.cs:67` politika aramasından `TenantId` koşulu kaldırıldı | `TwoTenantIsolationMongoTests` 2/2 (mağaza + HTTP) |
| TG-S7 | `:33` `string.IsNullOrWhiteSpace(command.Reason)` → `false` | `ManualQuantityReasonRequiredTests` 5/7 (mağaza ×2 görünür + HTTP `""`, `"   "`; HTTP `null` 400'ü model doğrulamasından — geliştiricinin TG-S7b'si bu katmanı ayrıca ölçtü) |

CT'nin ilk TG-S4 denemesi geçersizdi: değiştirme deseni dosyada iki yerde (`:67`, `:236`) bulunduğu için betik değişikliği uygulamadı; yalnız
`:67` hedeflenerek yeniden koşuldu (yukarıdaki sonuç).

Geliştirici ölçümü (CT tekrarlamadı): Calculation 34/0, PolicyState 18/0, PlanningService Cycles 414/1 (tek kırmızı tabanda da var —
`PublishedRevisionMongoIntegrationTests.RabbitMqOptIn_…`, makinede RabbitMQ yok), mimari 232/0 (yalnız sonda; başta ölçülmedi);
sabotaj TG-S1…S3, S5, S6, S7b, S9, S10, S11b kırmızı.

## 3. T-6

Her `WebApplicationFactory<Program>` host'u istekten önce servisin test replica set'ine (loopback, 27022–49151, `rs-mod0191`) bağlı olduğunu
iddia ediyor (geliştirici raporu; CT kod okumasıyla `Dl1GapTestHost.cs` doğrulandı). 27017–27021 kullanılmadı.

## 4. Sabotaj notları (sahip kararı bekliyor)

- **TG-S8:** `p.Version == policy.Version` koşulu (`:152`, `:308`) kaldırılınca kırmızı yok — eşzamanlı yazım Mongo işlem çakışmasıyla zaten
  409'a dönüyor; koşul gözlenemeyen yedek koruma. CT önerisi: "yedek koruma, sabotajla kanıtlanamaz" olarak not; ek iş yok.
- **TG-S11:** üretici kodunda alan adı değişince yalnız üretici yarısı kırmızı; tüketici örneği sözleşmeden üretildiği için yeşil (doğru
  davranış). Sözleşmede aynı değişiklik (TG-S11b) iki yarıyı da kırmızı yapıyor. CT önerisi: TG-S11b geçerli kanıt; PlanningService `src`
  sabotajı XMC-001 dışında, yapılmaz.

## 5. Açık

- S-4 (push / PR kimde), S-5 (`approvals.tsv:116` not hücresi) — iş notunda TBD. Push modül sonu kuralıyla, DL-2 + SMALL-01 + rota ile birlikte;
  PR, DL-2 PR'ı main'e girdikten sonra (CCC-10).
