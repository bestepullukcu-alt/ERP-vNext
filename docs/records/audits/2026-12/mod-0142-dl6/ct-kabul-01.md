# MOD-0142 DL-6 (GRN sipariş bağı) — CT kabul kaydı (01)

- **Tarih:** 2026-12-08. **Kontrol eden:** merkez CT (bağımsız kontrol alt ajanı; yazandan ayrı bağlam).
- **Dal:** `feature/procurement/mod-0142-dl6-po-link`, uç `957e91148`, taban `34ff569cb` (3 commit: `34d505a20`, `609f9b157`, `957e91148`; 41 dosya, +3565 / −14).
- **Paket:** `MOD-0142-receiving-grn.md` Revizyon 9, sha256 `3e225246…`; onay satırı origin/main `execution/approvals/approvals.tsv:130` (künyedeki `approval_status: pending` eski künye; onayın kaynağı onay satırıdır).
- **Sonuç: KABUL** — K-1 sahip kararıyla (CCC-107) kapandı.

## Ölçüm (ayrı LF worktree, süzgeçsiz)

| Koşu | Sonuç |
|---|---|
| Procurement.Api.Tests (`DITEN_TEST_MONGOD` = Mongo 9.0) | 849 / 0 / 0 (taban 779) |
| TenantArchitecture.ArchitectureTests | 232 / 0 / 0 |
| Diten.Web.Tests (`Procurement\|Grn`) | 236 / 0 / 0 |
| vitest (`procurement-grn-po-line-picker`, `procurement-grn-error-l10n`) | 15 / 15 |
| resx 7 dil (`GrnIndex` 79 anahtar, `GrnErrorText` 20 anahtar) | eşit, mükerrer yok, çeviriler İngilizceden farklı |

## CT sabotajları (çapa sayısı 1; sha önce = sonra; `git status` temiz)

| # | Dosya | Değişiklik | Kırmızı |
|---|---|---|---|
| S1 | `GrnPoLinkRules.cs` | miktar aşımı koşulu devre dışı | 6/9 (ACP8) |
| S2 | `RecordGrnHandler.cs` | satır eşleşme kontrolü devre dışı | 6/8 (ACP2) |
| S3 | `PurchaseOrderRepository.cs` `GetByPoIdAsync` | `TenantFilter()` çıkarıldı | 2/9 (ACP10, ACP5 kiracılar arası 404 / UNKNOWN_PO) |
| S4 | `GrnPurchaseOrderStatusWriter.cs` | ters kayıtlar da sayıldı | 2/3 (ACP3, ACP8 ters kayıt) |
| S5 | `GetGrnPoLinesHandler.cs` | seçicide `IsReceivable` kapısı devre dışı | 4/8 (ACP10) |

## Kapsam

`ocelot.json`, Auth, `.antigravity/**`, sözleşme yaml'ı, audit ledger / Debt, `_Layout.cshtml`, MOD-0141 dosyaları ve başka servisler değişmedi. Var olan testler zayıflatılmadı (`GrnBackendTests.Record_grn_unknown_po_is_422` kontrol bloğu AC-P7'ye uygun; `GrnHostTests` matrisine yalnız yeni uç satırı). Sipariş yazımlarında filtre TenantId + LegalEntityId + IsDeleted + Id + Version. `GrnLegacyPoLineRelink` üretimde çağrılmıyor (apply hiçbir ortamda koşmadı).

## Kararlar ve notlar

- **K-1 (CCC-107):** AC-P2 "poId yok ama poLineId var → 422" DL-6'da uygulanmadı (AC-P7 / AC-P13 ile çelişki; FU01 testleri siparişsiz istekte poLineId gönderiyor). İzleme işine taşınır; paket revizyonunda FU01 harness varsayılanının sayılı test değişikliği olarak değişmesine izin verilir.
- Geliştirici soruları kabul: CONFLICT için mevcut `ErrorConflict` metni (§8 (e)); relink'in GRN Version / UpdatedAt artırması (iyimser kilit); seçicide 404 NOT_FOUND (§8 (f), AC-P10); FU01 dosyasında +28/−4 siparişli dal (AC-P13 "tek satır" ifadesi paket revizyonunda düzeltilir).
- Davranışla ölçülemeyen sabotajlar (eşdeğer mutant): SP-8a / SP-8b (yazım filtresindeki tenant / LE koşulu; Id kiracı sınırlı okumadan gelir), SP-30b (sürücünün WriteConflict yeniden denemesi). Savunma katmanı; kod değişikliği yok.
- DÜŞÜK, canlı tura: seçici seçeneğinde ürün adı yerine `itemId`; `RecordGrnHandler` siparişi iki kez okuyor; `ReverseGrnHandler` çakışma dalında `SaveClaimedAsync` sonucu kullanılmıyor.
- Açık: G-1 ortam sayımı canlı turda; push / PR öncesi origin/main alınır (#519 birleşti); push ve PR Beste onayıyla.
