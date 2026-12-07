# MOD-0191 DL-2 — CT kabul kaydı (01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-DL2-ACTIVATION-MIGRATION.md` (paket r7, LF sha256 `588c451e…`).
- **Karar dayanağı:** `ct-owner-decisions-2026-12-04-07.md` XX-3 (Beste): DL-1 test boşlukları AC-S01, S02, S05, S06, S11 ayrı küçük test işi; "DL-2 bu haliyle CT kabulüne gider".
- **Dal:** `feature/scp/mod-0191-dl2-activation-migration` (yerel; push yok). Taban `600d5ec27` (`origin/main`, 2026-12-04) + CT commit'i `5ad9a4616` (WP, PP-1 kaydı, DL-1 kararı). HEAD `4eb67cd8d`.
- **Geliştirici commit'leri:** `8c3717457` (üretim kodu), `4eb67cd8d` (testler, audit defteri) — 30 dosya; dalın `600d5ec27`'den farkı CT commit'iyle 33 dosya (+2331 / −87).
- **Sonuç:** **KABUL — KOŞULLU.** Teknik ölçümlerde bloklayan bulgu yok. Koşullar: canlı tur ölçülemez (§5), WP §1 kabul kapıları (§6).

## 1. Kapsam

- 30 geliştirici dosyasının tamamı `services/Diten.SafetyStockService/**` (src 21, tests 8) ve `tests/architecture/audit-ledger/Diten.SafetyStockService.md` altında; WP §2 iş 1–9 ve §2 dosya düzeniyle (`Application/Features/ManualQuantities/{Commands,Handlers/CommandHandlers,Validators}/`, `Infrastructure/Authorization/`) eşleniyor. Servis ve defter dışında geliştirici farkı yok (`git diff 5ad9a4616 HEAD` ölçüldü).
- Yasaklı yollar değişmedi: `.antigravity/**`, `gateway/**/ocelot.json`, `execution/approvals/*`, `_Layout*`, `docs/analysis/contracts/*`, `frontend/**`, `services/Diten.PlanningService/**`, `services/Diten.Building.Blocks/**`, MDM / Auth.
- WP değişmezleri: `Program.cs`'teki r1 politika listesi değişmedi (yalnız sağlayıcı / işleyici / `TimeProvider` / göç hosted service / `/health` eklendi); etkinleştirme eylemi `ManualQuantityController.Activate`, eylem düzeyinde tek `[HasPermission("safety-stock.quantities.activate")]`, `[Authorize(Policy)]` yok; manifestte anahtar `Tenant` kapsamıyla, Admin şablonuna eklenmedi.
- `ManualQuantityMongoStore.cs`'te `DateTime.UtcNow` kalmadı (enjekte `TimeProvider`).

## 2. CT'nin bağımsız koşuları (ayrık, detached LF worktree `4eb67cd8d`, filtresiz, sırayla)

| Takım | Sonuç | Not |
|---|---|---|
| SafetyStockService.Calculation.Tests | 34 / 0 kırmızı, 0 atlanan | |
| SafetyStockService.PolicyState.Tests | 18 / 0, 0 atlanan | |
| SafetyStockService.Read.Tests | 88 / 0, **0 atlanan** | Mongo testleri gerçekten koştu (WP §5 "atlanan Mongo testiyle kabul yok" sağlandı) |
| TenantArchitecture.ArchitectureTests | 232 / 0 | audit defteri ve mimari kurallar yeşil |

Diten.Web.Tests ve vitest koşulmadı: dal `frontend/**`'a dokunmuyor.

Ortam: `DITEN_TEST_MONGOD` = Program Files mongod 9.0 (Read takımı kendi `rs-mod0191` replica set'ini 31994+ loopback portunda başlattı), `MOD0191_TEST_MONGO_URI` boş, `INVENTORY_TEST_MONGO` boş, 27017 ve 27022+ kullanılmadı.

## 3. CT sabotajları (Read.Tests, 88 test; her biri geri alındı, sha256 önce = sonra, `git status` temiz)

| # | Sabotaj (üretim kodunda tek değişiklik) | Sonuç |
|---|---|---|
| a | `ManualQuantityMongoStore` etkinleştirme: `quantity.ReviewedBy == actor` denetimi kapatıldı (K2, AC-S14) | 1 kırmızı: `AC_S14_TheApproverCannotActivate_PreparerWhoAlsoSubmittedCan` |
| b | `ManualQuantityMongoStore` etkinleştirme: `Active` örtüşme denetimi kapatıldı (K1-A, AC-S13) | 2 kırmızı: `AC_S13_OverlappingActive_Conflicts…`, `ManualAmount_RequiresIndependentApproval_OverlapsMayBeApproved_OnlyOneCanBeActive` |
| c | Effective okuma süzgeci `Active` → `Approved` (AC-S15 (a)) | 13 kırmızı (AC-S12, S13, S15a, S16, S17b/c/e, S32, S35ac, S38a ve r1 okuma testleri) |
| d | `ManualQuantityController.Activate`'ten `[HasPermission]` silindi (AC-S40 (a)) | 2 kırmızı: `AC_S40a_EveryNewAction_CarriesExactlyItsTabledHasPermission_AtActionLevel`, `AC_S40_EveryEndpoint_…(Activate)` |

sha256 (önce = sonra): `ManualQuantityMongoStore.cs` `e795a940…2a9e2e`, `ManualQuantityController.cs` `32ea5227…a1fa454`.

Not (bilgi): b sabotajında `AC_S13_ConcurrentActivationOfTwoOverlappingRecords_ExactlyOneWins` yeşil kaldı. Eşzamanlı iki etkinleştirmede tek kazananı politika sürüm kilidi (`ManualQuantityMongoStore.cs` etkinleştirme, `Policies.UpdateOneAsync … p.Version == policy.Version`) de sağlıyor; örtüşme kuralını sıralı test ölçüyor. Kusur değil.

## 4. Denetim defteri

`tests/architecture/audit-ledger/Diten.SafetyStockService.md`: `ActivateManualQuantityCommand` ve `MigrateApprovedQuantitiesCommand` "c yolu — gecici, BL-501 bekliyor" olarak eklendi; her iddia adı geçen testlere bağlı. Mimari 232/0. Tutarlı.

## 5. Sapmalar ve notlar

1. **Taban eski:** dal `600d5ec27` üzerinde; `origin/main` (`fa6b5d517`) 53 commit önde. O aralıkta `services/Diten.SafetyStockService/**` ve SafetyStock defteri değişmedi (yalnız Procurement defteri). Push / PR öncesi `origin/main` birleştirilir ve ölçüm yenilenir (WP §7).
2. **`MongoPolicyMutationStore.cs:107` `DateTime.UtcNow` duruyor.** Dosya bu dilimde değişmedi; WP "dokunulan yollarda" dediği için uyumlu. FU olarak not.
3. **Test Mongo kalıntısı:** Read takımının `OwnedMongoConnection` temizliği mongod sürecini kapatıyor ama `%TEMP%\mod0191-mongo-*` dizinleri kalıyor (bu koşudan 5 dizin CT tarafından silindi; önceki günlerden 29 dizin duruyor). Test yardımcısı işi; bu dilimi bloklamaz.
4. Geliştiricinin sabotaj listesi (WP §5, 11 madde) CT tarafından yeniden koşulmadı; CT 4 bağımsız sabotajı koştu.

## 6. Koşullar ve açık kalanlar

- **Canlı tur ölçülemez:** SafetyStock servisi (5069, geçici) AGENTS.md §3 port tablosunda yok ve filoda çalışmıyor; Gateway rotası yok. Göçün servis açılışında gerçek veriyle koşması, `/health` üç durumu ve etkinleştirme ucunun Gateway üzerinden çağrısı canlıda ölçülmedi. Port tablosu (X-1/X-2) ve rota kararı sahiplerinde.
- **WP §1 kabul kapıları:** X-3 (PKS-001 §4'e `safety-stock.*` satırı, `.antigravity`, kullanıcı onayı); MOD-0189 paket revizyonunun `Active` semantiğine hizalanması; bağımsız kod incelemesi.
- DL-1 test boşlukları (AC-S01, S02, S05, S06, S11): XX-3 gereği ayrı küçük test işi; iş notunu CT yazar.
- Push ve PR: modül sonunda, Beste'nin açık onayıyla; öncesinde `origin/main` birleştirilir.
