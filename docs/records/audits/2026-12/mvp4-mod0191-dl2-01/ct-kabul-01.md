# MOD-0191 DL-2 — CT kabul kaydı (mvp4-mod0191-dl2-01 / 01)

- **Tarih:** 2026-12-07. **Yazan:** merkez CT, bağımsız kabul denetçisi (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/supply-chain-execution/work-packs/WP-MOD0191-DL2-ACTIVATION-MIGRATION.md` (paket r7, LF sha256
  `588c451e7757fba6153f3c40c7bb51c2a3297d889d8d8586be394629e97ee14a` — dal ucunda yeniden ölçüldü, eşit; `approvals.tsv:116` `approve`, HIGH).
- **Sahip kararları:** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` CCC-5 (canlı tur: 5069 §3 tablosuna + Gateway
  rotası, ardından DL-2 canlı turu), CCC-6 (gerçek veri yok; ilk açılış izlemesi gerekmez), CCC-7 (a, b küçük işler açılsın), CCC-10
  (DL-1 test açığı DL-2 kodunun üzerine), CCC-11 (AC-S11 iki taraflı; MOD-0189 test klasörüne tek yeni dosya, XMC-001 onaylı).
- **Dal:** `feature/scp/mod-0191-dl2-activation-migration`, uç `50f3a9c20`. Taban `600d5ec27` (`origin/main`, 2026-12-04) + CT commit'i
  `5ad9a4616` (WP, PP-1, DL-1 kararı). Geliştirici commit'leri: `8c3717457` (üretim), `4eb67cd8d` (test + audit defteri). `50f3a9c20` yalnız
  belge (dal içindeki önceki kabul notu, aşağıda S-1).
- **Sonuç:** **KOŞULLU KABUL.** Teknik ölçümlerde bloklayan bulgu yok; 12/12 sabotaj kırmızı, hepsi bayt-eşit geri alındı. Koşul: canlı tur
  (Gateway 5000 → 5069) — rota ve §3 satırı henüz yok (CCC-5).

## 1. Kapsam denetimi (`git diff 5ad9a4616 4eb67cd8d`, kendim ölçtüm)

- 30 dosya: `services/Diten.SafetyStockService/**` (src 21, tests 8) + `tests/architecture/audit-ledger/Diten.SafetyStockService.md`. WP §2
  iş 1–9 ve dosya düzeniyle (`Application/Features/ManualQuantities/{Commands,Handlers/CommandHandlers,Validators}/`,
  `Infrastructure/Authorization/`) eşleşiyor. İzinli küme dışında dosya yok.
- Dokunulmamış (boş diff, `600d5ec27..50f3a9c20`): `gateway/**` (`ocelot.json`), `.antigravity/**`, `AGENTS.md`, `execution/approvals/**`,
  `docs/records/reviews/**`, `frontend/**`, `services/Diten.PlanningService/**`, `services/Diten.Building.Blocks/**`.
- `origin/main` (`84b0713e4`) tabandan 72 commit önde; o aralıkta SafetyStock servisi, defteri ve paket değişmedi; `git merge-tree` çakışmasız.
- **Yetki:** etkinleştirme `ManualQuantityController.Activate`, eylem düzeyinde tek `[HasPermission("safety-stock.quantities.activate")]`,
  `[Authorize(Policy)]` yok; `Program.cs` r1 politika listesi değişmedi, yalnız `PermissionPolicyProvider` / `PermissionAuthorizationHandler`
  (önekli ad, tam `permission` claim eşleşmesi, rol kısayolu yok) eklendi. Manifest: anahtar `Tenant` kapsamıyla; Admin şablonuna eklenmedi.
- **Kiracı / şirket:** etkinleştirmede politika ve kayıt `TenantId` + `LegalEntityId` süzgeçli; başka kiracı/şirket → 404 sıfır etki.
  Geçiş sistem aktörüyle bütün kiracıları tarar (tasarım gereği), her seri `TenantId × LegalEntityId × SKU × Depo` ile ayrı işlemde.
  Effective okuma, askı denetimi ve idempotency makbuzu kiracı süzgeçli.
- **Denetim izi (AUD-001):** `safety-stock.manual-quantity-activated` / `-activated-by-migration` / `migration-k1-series-held` iş yazımıyla
  aynı Mongo işleminde; defter iki yeni komutla "c yolu — geçici, BL-501 bekliyor" olarak güncel; mimari 232/0.
- **Saat:** `ManualQuantityMongoStore.cs`'te `DateTime.UtcNow` yok (enjekte `TimeProvider`, `Program.cs` `TimeProvider.System`).
  `MongoPolicyMutationStore.cs:107` `DateTime.UtcNow` duruyor — dosya bu dilimde değişmedi; CCC-7 (a) ile ayrı iş.

## 2. Bağımsız test koşuları

Ortam: ayrık detached LF worktree `C:/Users/Ali/erp-vnext-wt-0191-ct` @ `50f3a9c20` (`git -c core.autocrlf=false worktree add --detach`;
`ls-files --eol` → `i/lf w/lf`). `DITEN_TEST_MONGOD` = Program Files mongod 9.0 (testin kendi geçici replica set'i);
`MOD0191_TEST_MONGO_URI` ve `INVENTORY_TEST_MONGO` boş; 27017 kullanılmadı. Süzgeçsiz, sırayla; Platform süiti koşulmadı.

| Takım | Toplam | Geçen | Kırmızı | Atlanan |
|---|---|---|---|---|
| Diten.SafetyStockService.Calculation.Tests | 34 | 34 | 0 | 0 |
| Diten.SafetyStockService.PolicyState.Tests | 18 | 18 | 0 | 0 |
| Diten.SafetyStockService.Read.Tests (DL-2 testleri burada) | 88 | 88 | 0 | **0** |
| TenantArchitecture.ArchitectureTests | 232 | 232 | 0 | 0 |
| Read.Tests — sabotajlar sonrası yeniden | 88 | 88 | 0 | 0 |

TRX sha256: Calculation `a028272b…ab635df`, PolicyState `0c74b12b…4f5ab`, Read `2ce11328…80c66`, Arch `6ec5b147…1ca09`.
Mongo testleri gerçekten koştu (notExecuted = 0) — WP §5 "atlanan Mongo testiyle kabul yok" sağlandı. DL-2 yeni test projesi eklemedi.
Diten.Web.Tests / vitest koşulmadı: dal `frontend/**`'a dokunmuyor.

## 3. Sabotajlar (Read.Tests, üretim kodunda tek değişiklik; her biri kırmızı → bayt-eşit geri al)

sha256 önce = sonra: `ManualQuantityMongoStore.cs` `e795a940…8d2a9e2e`, `ManualQuantityController.cs` `32ea5227…baa1fa454`,
`PermissionAuthorizationHandler.cs` `a903f84a…e65390666`. Sonunda `git status` izli dosyada temiz.

| # | Kaynak | Sabotaj | Kırmızı test(ler) |
|---|---|---|---|
| W1 | WP (AC-S22) | etkinleştirme iz satırı yazımı `try { } catch { }` ile yutuldu | `AC_S22_TrailRowFailure_LeavesZeroBusinessEffect` |
| W2 | WP (AC-S12) | S-13 bitiş < bugün denetimi kapatıldı | `AC_S12_S13Boundary_UsesTheInjectedUtcDay_YesterdayConflicts_TodayActivates` |
| W3 | WP (AC-S17 a) | geçişte "onay ≥ StartedAtUtc ise atla" kesimi kapatıldı | `AC_S17d_ARunningMarkerResumes_AndKeepsItsStartedAt` |
| W4 | WP (AC-S17 e) | askı belgesi yazılmadan `true` döndürüldü | 5: `AC_S17c…`, `AC_S17e…`, `AC_S16…`, `AC_S22_MigrationTrailRowFailure…`, `AC_S38a_EachTenantMigrates…` |
| W5 | WP (AC-S35 a) | gönder/onayla da politikanın güncel revision'ını ister | `AC_S35ac_NewPolicyRevision_DoesNotLockRecordsOfTheOldRevision_ButBlocksNewNormalRecords` |
| W6 | WP (AC-S38 a) | geçiş seri sorgusundan `TenantId` süzgeci kaldırıldı | `AC_S38a_EachTenantMigratesInItsOwnScope_AHoldInOneTenantDoesNotTouchTheOther` |
| W7 | WP (AC-S40 a) | `[HasPermission]` → `[Authorize(Policy = "safety-stock.policies.review")]` | 4: `AC_S40a_EveryNewAction_CarriesExactlyItsTabledHasPermission_AtActionLevel`, `AC_S40_EveryEndpoint_…(Activate)`, `Activation_MdmFailsClosed_BeforeTheStore` ×2 |
| O1 | CT | etkinleştirmede `State == Approved` ön koşulu kaldırıldı | `Activation_OutsideApproved_OrStaleVersion_Conflicts` |
| O2 | CT | effective okumada askı (hold) denetimi kapatıldı | 5: `AC_S16…`, `AC_S17c…`, `AC_S17e…`, `AC_S22_MigrationTrailRowFailure…`, `AC_S38a_EachTenantMigrates…` |
| O3 | CT | `PermissionAuthorizationHandler` her kimlikliye izin verir | `AC_S40_EveryEndpoint_Anonymous401_WithoutItsKey403_WithItsKeySuccess(Activate)` |
| O4 | CT | `MigrationCompletedAsync` her zaman `true` (503 kapısı açık) | `AC_S17b_UntilTheMarkerIsCompleted_ReadsAndWritesAnswerUnavailable`, `AC_S17e…` |
| O5 | CT | etkinleştirmede politika ve kayıt sorgusundan kiracı + şirket süzgeci kaldırıldı | `AC_S38a_ActivationOnAnotherTenantsOrCompanysRecord_IsNotFoundWithZeroEffect` |

WP §5 listesinden 7, CT'nin kendi seçimi 5 bağımsız sabotaj. Önceki dal-içi notun 4 sabotajı (K2, örtüşme, `Approved` süzgeci,
`[HasPermission]` silme) burada tekrarlanmadı; W7 farklı bir biçimdir (değiştirme).

## 4. Sapmalar ve notlar

1. **S-1 — Kabul notu yanlış yerde:** `50f3a9c20` DL-2 dalına `docs/records/audits/2026-12/mod-0191-dl2/ct-kabul-01.md` ("KABUL — KOŞULLU")
   koydu. CT kaydı CT zincirinde olmalı; resmi kayıt bu dosyadır. Dal-içi not PR'dan önce çıkarılmalı ya da bu kayda bağlanmalı
   (yol da farklı: `mod-0191-dl2` ≠ `mvp4-mod0191-dl2-01`). Sayıları bu ölçümle örtüşüyor.
2. **Test kapsamı (bilgi):** W3'te `AC_S17a_SecondStart…` yeşil kaldı — ikinci açılışta işaret `Completed` olduğundan yalnız askılar yeniden
   denenir; StartedAt kesimini yalnız `AC_S17d` (Running devamı) ölçüyor. Koruma test altında; kusur değil.
3. **`/health` anonim (bilgi):** sağlık ucu kiracılar arası toplam askı/kayıt sayılarını anonim döner (miktar ve kişisel veri yok; §23.3 "yalnız
   sayılar" ile uyumlu). Canlı turda Gateway'de bu ucun dışa açılıp açılmayacağı rota kararında belirtilmeli.
4. **Göçün uçlardan önce koşması** (hosted service sırası) yalnız kod okumasıyla doğrulandı; ayrıca işaret `Completed` olmadıkça bütün
   yazma/okuma 503 döndüğü için (O4 ile ölçüldü) sıra hatası güvenli tarafta kalır. Canlıda ölçülmedi.
5. **Taban eski:** `origin/main` 72 commit önde, SafetyStock'a dokunmuyor, çakışma yok. Push/PR öncesi `origin/main` birleştirilir ve ölçüm
   yenilenir (WP §7).
6. **CCC-7 açık:** (a) `MongoPolicyMutationStore.cs:107` `DateTime.UtcNow`; (b) Read testleri her koşuda `%TEMP%\mod0191-mongo-*` dizini
   bırakıyor (bu CT'nin 14 koşusu 14 dizin bıraktı, CT sildi; önceki 29 dizin duruyor). mongod süreci sızmadı.
7. `pack_approval.py check` bu makinede 120 sn'de bitmedi, durduruldu; G-3 yerine paket sha'sı ve `approvals.tsv:116` satırı elle ölçüldü.

## 5. Koşullar ve açık kalanlar

- **Canlı tur (koşul):** Gateway 5000 → SafetyStock 5069 rotası ve AGENTS.md §3 satırı yok (CCC-5: açılsın; §3 AGENTS.md +
  `sync_adapters.py`, `ocelot.json` yalnız integration-agent). Rota açılınca: etkinleştirme ucu Gateway üzerinden (401/403/200),
  `/health` üç durumu, servis açılışında göç. Gerçek veri yok (CCC-6) — canlı tur sentetik veriyle; gerçek veri öncesi yeniden sorulur.
- **WP §1 kabul kapıları:** X-3 (PKS-001 §4'e `safety-stock.*` satırı, `.antigravity`, kullanıcı onayı); MOD-0189 paket revizyonunun `Active`
  semantiğine hizalanması; bağımsız kod incelemesi.
- **WP-MOD0191-DL1-TEST-GAPS:** T-3 bu kayıt CT zincirine commit edilince kapanır; taban (S-1/S-3) = DL-2 dal ucu `50f3a9c20` (kod
  `4eb67cd8d`; bu kabul düzeltme commit'i getirmedi). CCC-10: test işi DL-2 kodunun üzerine, PR DL-2 main'e girince. T-5, CCC-11 ile
  (b) seçeneğinde onaylandı. T-4 (CT dalı açar) açık.
- Push ve PR: modül sonunda, Beste'nin açık onayıyla.
