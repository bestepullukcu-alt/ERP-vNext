# MOD-0143 DL-7 — CT kabul kaydı (01)

- **Tarih:** 2026-12-04. **Yazan:** merkez CT (Beste adına). Bu kayıt push, PR ya da merge izni değildir.
- **İş notu:** `execution/domains/procurement/work-packs/WP-0143-DL7-segregation-of-duties-po-invoiceable.md`.
- **Dal:** `feature/procurement/mod-0143-dl7-sod-po-invoiceable` (yerel; push yok). Taban `ed1af34e4`, HEAD `602c8b7ba`.
- **Geliştirici commit'leri:** `c24621d66`, `c689f76df`, `c5d059c8a`, `602c8b7ba` (33 dosya, +1406 / −40).
- **Sonuç:** **KABUL — KOŞULLU.** Teknik ölçümlerde bloklayan bulgu yok. Koşul: canlı tur (§5).

## 1. Kapsam

- 33 dosyanın tamamı iş notu §1.2 izinli listesine (S1–S10, T1/T3, A1–A2, W1–W7) eşleniyor.
- Yasaklı yollar değişmedi: `.antigravity/**`, `ocelot.json`, `execution/approvals/*`, `_Layout*`, `docs/analysis/contracts/*`, MOD-0141 `PurchaseOrder*.cs`, başka servisler.
- §1.3 değişmezleri tutuyor: `CaptureInvoiceHandler.cs`'te tedarikçi durumu adları 0, `RejectIfAnyNotTransactable<` 1; `PoStatus.` InvoiceMatch altında yalnız `PurchaseOrderInvoiceability.cs`'de.

## 2. CT'nin bağımsız koşuları (detached LF worktree, filtresiz)

| Takım | Sonuç | Geliştirici raporuyla |
|---|---|---|
| Procurement.Api.Tests | 759 / 0 kırmızı | aynı (709 → 759) |
| TenantArchitecture.ArchitectureTests | 232 / 0 | aynı |
| Diten.Web.Tests | 5124 / 25 kırmızı: 24 `PvgCaseIntakeTriageWebTests` (Node 24 ortamı) + `ReturnDetailsBehaviorTests.DetailsJs_shows_names_not_ids…` | bilinen küme, yeni kırmızı yok |
| vitest | 5770 / 2 kırmızı: `dialog-one-implementation`, `wcn-dialog-one-language` | bilinen; DL-7 testleri 6/6 ve 10/10 yeşil |

Ortam: `DITEN_TEST_MONGOD` 9.0, `INVENTORY_TEST_MONGO` boş, 27017 kullanılmadı, koşular sırayla.

## 3. CT sabotajları (`~InvoiceMatch`, 135 test; her biri geri alındı, sha256 önce = sonra, `git status` temiz)

| # | Sabotaj | Sonuç |
|---|---|---|
| a | `ResolveMatchExceptionHandler`: kaydeden = çözen kontrolü kapatıldı | 9 kırmızı (AC-X8 ×6, AC-X14 SoD-önce ×3) |
| b | `PurchaseOrderInvoiceability`: kümeden `Draft` çıkarıldı | 8 kırmızı (AC-X11, AC-X12, AC-X14 Draft olguları) |
| c | `InvoiceMatchRepository.CreateCapturedAsync`: `CentralAuditTransaction.EnlistAsync` silindi | 2 kırmızı (AC-X9) |

Geliştiricinin SX-15…SX-38 listesi raporda (35/35 kırmızı); CT yeniden koşmadı.

## 4. Denetim defteri

`AuditTrailStandardTests.cs:93` `Debt: 24` (taban 26). Defterden `CaptureInvoiceCommand` ve `ResolveMatchExceptionCommand` çıktı; "Bilinen borç" 24 madde; mimari 232/0. Tutarlı.

## 5. Sapmalar ve notlar

1. **AC-X14 geçersiz karar → 400 (paket 422 diyor).** `ResolveMatchExceptionValidator` MediatR `ValidationBehavior`'da işleyiciden önce çalışır ve 400 döner (`DependencyInjection.cs:19,24`). İşleyicinin 422 `VALIDATION_FAILED`'ı yalnız işleyici testinden ölçülür. Sonuç olarak geçersiz karar 404 ve SoD 403'ten de önce 400 alır. Bu, servisteki genel doğrulama düzenidir; sahip kararı bekliyor (§6).
2. **İptal ve ret tek `Cancelled`.** `PoStatus`'ta `Rejected` yok (`PurchaseOrder.cs:8-16`). Paketteki "iptal ve ret ayrı" ifadesi tek değere iner. Sahip kararı bekliyor (§6).
3. **Closed / Cancelled üreten yol yok.** Procurement'ta siparişi `Closed` ya da `Cancelled` yapan komut yok (yalnız Draft → Approved). Bu durumlar canlıda ancak veriyle kurulabilir; kusur değil, bilgi.
4. **K-8 / L-2 sayımları:** geliştirici `diten_procurement_dev`'de 0 ölçtü; CT yeniden saymadı.

## 6. Açık kalan

- ~~Sapma 1 ve 2 için Beste'nin kararı~~ → **karar verildi** (`ct-owner-decisions-2026-12-04-11.md` BBB-4, BBB-5): geçersiz karar **400 kalır**; ret de **`Cancelled`** (tek durum). Kod işi yok; paket metni bir sonraki revizyonda hizalanır.
- Canlı tur: AC-X10 ve AC-X13 sayfa metinlerinin 7 dilde gözle doğrulanması; Closed / Cancelled olguları yalnız tohum veriyle.
- Push ve PR: modül sonunda, Beste'nin açık onayıyla.
