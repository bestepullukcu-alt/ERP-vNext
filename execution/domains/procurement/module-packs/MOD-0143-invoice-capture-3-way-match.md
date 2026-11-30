---
id: MOD-0143
name: Invoice Capture & 3-Way Match
domain: procurement
service: Diten.ProcurementService
shell: tenant
golden_reference: compact
data_mode: server
screens:
  - module: InvoiceMatch
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
owner: procurement / control-tower
branch: feature/procurement-mvp-2
started: 2026-09-16
target: 2026-10-15
form_field_count: 11
---

# MOD-0143 — Invoice Capture & 3-Way Match

> **Status guard.** `ready-for-dev` — DCP-010 `approved` (Ali) + bu pack `ready-for-dev` (Ali, 2026-09-17) → kod yetkili (CAP-001 §7). DCP-010 §8: 0142 GRN'den sonra (W-2). 3-way match GoodsReceived (0142) + PO (0141) tüketir; build 0142'den sonra yürür.
> **Contract authority.** Entity alanları/objeleri/endpoint'leri `docs/analysis/contracts/invoice-match.openapi.yaml` (OWNED, x-owner MOD-0143, x-min-contract MATCH-BUNDLE) türetilir; uydurma yasak (K12). Gap'ler açıkça `ASSUMPTION-...:` ile işaretlenir. PO/GRN/ürün kimliği **consume edilir, yaratılmaz** (K16). Bu modül **AP/payment SoR DEĞİLDİR** — yalnız eşleşme sonucunu üretir.
> **Revizyon 2 (2026-11-30, WP-PROC-COMMON-01) — dar revizyon; ONAYLANMADI.** Girdi: sahip kararları P-1, P-2, P-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3) ve M-1 (düzeltilmiş hâli §3), M-3, M-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-04.md` §2, §3), R-5, R-6 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2) ve CT kararları (2026-11-30; §19); ölçüm `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` (O-1, O-4, O-5, O-6); taslak `execution/domains/procurement/work-packs/WP-PROC-COMMON-01-uas-errors-datatable-host-tests.md` Bölüm 5 (R-1…R-5). **Eklenen:** künyede `data_mode` + `screens`; §5 ek yollar (Web denetleyicisi, Web modeli, test projeleri, manifest); §6 ortak dosyalar; §8, §11, §13, §14, §15 Revizyon 2 maddeleri; §16 ve §17'de dört yeni dilimin ölçütleri, testleri ve sabotajları; §18–§20 kayıtları; yeni bölümler `## 21. Audited Events`, `## Revizyon geçmişi`, `## Teslim dilimleri`. **Yerinde değişen tek madde:** §16'daki doğrulayıcı maddesi (ortak dosya kaynaklı satır "bilinen sapma"). **Yerinde düzeltilen ilk sürüm metni:** §3 ve §9 ekran rotası koda göre (`/InvoiceMatch`). **Bu revizyon yeni yazma komutu, yeni uç ya da yeni izin getirmez**; tükettiği tek yeni hata kodu MOD-0140'ın red kodudur (`SUPPLIER_NOT_TRANSACTABLE`, 422 — fatura yakalamada). Eşleştirme ve istisna iş kuralları (§1–§4, §7, §9, §10, §12) ilk sürümle aynıdır. Künyedeki `owner` ve `branch` satırları değişmez (CT kararı 2026-11-30). **Yerinde tamamlama (2026-11-30):** Revizyon 2 incelenmeden önce yazarın açık soruları sahip ve CT kararlarıyla kapatılıp aynı revizyona işlendi (yeni revizyon numarası açılmadı; kayıt §19). Ölçüm tabanı: `origin/main` `2cea20b67` (2026-11-30); manifest için hat dalı `aa3ea53d3`. Build ve test koşulmadı.
> **Onay notu (Revizyon 2).** Bu revizyon **onaylanmadı**. Yazar: CT (`bestepullukcu-alt`). Onaylayan: Ali (`GMG-ERP`) — yazan ≠ onaylayan; risk HIGH (izin / kiracı yüzeyi; CT-APR-01). Bu sürümün CT-APR-02 bağımsız incelemesi ve CT-APR-01 onay satırı main'de "onaylı" ölçülmeden DL-2…DL-5 kodu başlamaz. Kod yetkisi yalnız ilgili iş paketinin dilimleriyle sınırlıdır (`WP-PROC-COMMON-01`; eşleme `## Teslim dilimleri`). Yukarıdaki "Status guard" satırı ilk sürümün teslim edilmiş kapsamını (DL-1) anlatır; bu revizyonun eklediği dilimlere kod yetkisi vermez. Bu metin commit, push ya da dağıtım izni değildir.

## 1. Module Summary
Fatura yakalama + 3-yönlü eşleştirme (PurchaseOrder ↔ GoodsReceipt ↔ Invoice) SoR'u. Hedef kullanıcı: procurement/AP-önü operatörü + exception çözen onaylayan. Modül supplier faturasını PO'ya referanslı yakalar, PO (0141) ↔ GRN (0142) ↔ Invoice üçlüsünü policy-driven tolerans profiline göre eşleştirir ve sonucu (`Matched | MatchedWithinTolerance | Exception`) üretir; eşleşmeyenleri exception kuyruğuna düşürür ve approval/audit ile çözer. Blueprint canonical adı **"Invoice Capture & 3-Way Match"**, Wave **W-2**, Suite **Procurement / P2P**, Min Integration Contract **MATCH-BUNDLE**. Ödeme YÜRÜTMEZ.

## 2. Ownership and Boundaries
- **In-scope:** invoice capture (supplier faturası, PO-referanslı), 3-way match yürütme (`runThreeWayMatch`), match outcome (Matched/MatchedWithinTolerance/Exception + variances), invoice exception kuyruğu + çözüm (approve/reject/tolerance-override), invoice yaşam döngüsü (Captured/Matched/MatchedWithinTolerance/Exception/Rejected/ClearedForPayment).
- **Out-of-scope:** **AP/ödeme SoR** (Finance/Treasury; `ClearedForPayment` yalnız bir eşleşme-durumu işaretidir, ödeme tetiklemez), **Payment Run Support (MOD-0146 — bu domain dışı)**, PO/requisition kimliği (MOD-0141), GRN/mal kabul (MOD-0142), ürün/SKU kimliği (MOD-0290/MDM), stok balance/ledger (MOD-0173/SCE — shadow stock YASAK), tolerans sayısal değerlerinin sahipliği (EA/Finance-TBD; bkz ASSUMPTION-P2P-01).
- **Owned contract:** `MATCH` (`invoice-match.openapi.yaml`, x-owner MOD-0143, x-min-contract MATCH-BUNDLE). Tek-yazıcı (K15). Producer surface additive-only (K16).

## 3. Owned Objects
- **Entity:** `Invoice` (EntityBase), `InvoiceLine` (embedded), `MatchException` (Invoice'a bağlı; exception kuyruğu). `MatchOutcome` = eşleştirme sonucu projeksiyonu (Invoice + variances + exceptionRef üzerinden türetilir/persist edilir).
- **Commands:** CaptureInvoice (`captureInvoice`), RunThreeWayMatch (`runThreeWayMatch`), ResolveMatchException (`resolveMatchException`), (soft) DeleteInvoice, BulkDeleteInvoice.
- **Queries:** GetInvoiceById (`getInvoice`), GetInvoiceList (liste; tenant+LE filtreli), ListMatchExceptions (`listMatchExceptions` — reasonCode + cursor sayfalı).
- **DTOs:** `invoice-match.openapi.yaml` şemaları (InvoiceUpsert, Invoice, InvoiceLine, MatchOutcome, MatchException, InvoiceStatus, ExceptionReason, Decimal, Error).
- **API endpoints (server `/api/invoice-match`):** `POST /invoices` (captureInvoice), `GET /invoices/{invoiceId}` (getInvoice), `POST /invoices/{invoiceId}/match` (runThreeWayMatch), `GET /exceptions` (listMatchExceptions), `POST /exceptions/{exceptionId}/resolve` (resolveMatchException).
- **Frontend route:** `/InvoiceMatch` (tenant shell) — koddaki Web rotası: `[Route("InvoiceMatch")]` (`frontend/Diten.Web/Controllers/InvoiceMatchController.cs:28`). **Revizyon 2 (CT kararı 2026-11-30):** metin koda göre düzeltildi; ilk sürüm `/Procurement/InvoiceMatch` yazıyordu. Görünüm klasörü `Views/Procurement/InvoiceMatch/` olarak kalır.
- **Permissions:** `procurement.invoice-match.read|create|match|resolve-exception` (+ `delete`, `bulk-delete`).

## 4. Entity Fields
| Field | Type | Rules | Index |
|---|---|---|---|
| InvoiceId | string (public code) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| SupplierId | string | required; consume MOD-0140 (fail-closed → 404 UNKNOWN_REFERENCE); **redefine yok** | — |
| PoId | string | required; consume MOD-0141 (fail-closed → 404 UNKNOWN_REFERENCE); **redefine yok** | — |
| InvoiceNumber | string | required, trim; (SupplierId+InvoiceNumber) unique/tenant+LE → 409 | Unique (Tenant+LE+Supplier) |
| Currency | string | required; **PO currency ile eşleşmeli** (uyumsuz → CurrencyMismatch/422) | — |
| Status | enum(Captured/Matched/MatchedWithinTolerance/Exception/Rejected/ClearedForPayment) | default Captured (yakalamada); geçiş `runThreeWayMatch`/`resolve` ile | — |
| Lines[] | InvoiceLine | required, ≥1; her satır: itemId, quantity, unitPrice zorunlu | — |
| Lines[].PoLineId | string | nullable; MOD-0141 PO satır referansı | — |
| Lines[].ItemId | Guid (uuid) | required; consume MOD-0290 (fail-closed → 404); lokal ürün açılmaz | — |
| Lines[].Quantity | Decimal (string, `^-?\d+(\.\d+)?$`) | required; **float YASAK** | — |
| Lines[].UnitPrice | Decimal (string) | required; **float YASAK** | — |
| Lines[].LineAmount | Decimal (string) | nullable; qty×unitPrice tutarlılık kontrolü | — |
| TotalAmount | Decimal (string) | server-hesaplı (Σ lineAmount); float YASAK | — |
| ToleranceProfileId | string | nullable; policy-driven; verilmezse LE/tenant default profil uygulamada çözülür (ASSUMPTION-P2P-01; contract sayı gömmez) | — |
| SourceSystem/ExternalRef | string | nullable (DEC-INV-19 dış besleme) | — |
| ContractVersion | string | response'ta yayılır | — |
| TenantId, LegalEntityId | Guid | **server-resolved, payload'da YOK**; her sorguda filtre | Compound |
| Id, IsDeleted, DeletedAt, CreatedAt, UpdatedAt | (EntityBase/audit) | soft-delete zorunlu; Mongo V3 GUID subtype-4 | — |

`MatchException`: ExceptionId (unique/tenant+LE), InvoiceId, PoId, ReasonCode (enum: QtyMismatch/PriceMismatch/AmountMismatch/NoReceipt/NoPo/DuplicateInvoice/CurrencyMismatch), Status (enum: Open/Resolved), ContractVersion, + EntityBase/audit.

> `form_field_count: 11` (supplierId, poId, invoiceNumber, currency + satır alanları poLineId/itemId/quantity/unitPrice/lineAmount + sourceSystem, externalRef) > 8 → `golden_reference: compact`. `runThreeWayMatch`/`resolveMatchException` ayrı aksiyon akışları olup capture formu alan sayısına dahil değildir.

## 5. Repo Scope
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/InvoiceMatch/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Domain/**` (Invoice, InvoiceLine, MatchException entities)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/**` (repositories, Mongo index config)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/InvoiceMatchController.cs`
- `frontend/Diten.Web/Views/Procurement/InvoiceMatch/**` + `wwwroot/assets/js/Procurement/InvoiceMatch/**` + `Resources/Views/Procurement/InvoiceMatch/**`
- **Revizyon 2 — ek yollar (yalnız DL-2…DL-5; dilim eşlemesi `## Teslim dilimleri`):**
- `frontend/Diten.Web/Controllers/InvoiceMatchController.cs` (Web denetleyicisi: `ErrorCodeKeys` eşlemesine yeni kod DL-2; yönlendirmenin kaldırılması ve "kayıt bulunamadı" yüzeyi DL-3)
- `frontend/Diten.Web/Models/Procurement/InvoiceMatch/**`
- `frontend/Diten.Web.Tests/Procurement/**` — beş paketin ortak klasörü; bu paket `InvoiceMatchErrorL10nTests.cs` dosyasını, InvoiceMatch ekranının yeni test dosyalarını ve ortak erişim reddi test dosyasındaki (öneri adı `ProcurementAccessDeniedTests.cs`) InvoiceMatch satırlarını yazar
- `frontend/Diten.Web/tests/**` — yalnız InvoiceMatch ekranının yeni vitest dosyaları; mevcut ortak test dosyaları değişmez
- `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/InvoiceMatch/**`; ortak `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/TestInfrastructure/**` yalnız ekleme (mevcut üyeler değişmez; MOD-0140…0145 ortak kullanır)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/InvoiceMatchManifestProvider.cs` — dosya bugün yalnız hat dalında (`aa3ea53d3`), `origin/main`'de yok (gap planı O-8); main'e girdikten sonra ve yalnız DL-3'te (Edit sayfası / eylem satırları) yazılır. Bu revizyon manifeste yeni izin eklemez
- `docs/analysis/contracts/invoice-match.openapi.yaml` (§6: OWNED, yalnız eklemeli) — yalnız DL-5: `listInvoices` sunucu modu sorgu parametreleri ve yanıt şekli + `captureInvoice` 422 açıklamasına `SUPPLIER_NOT_TRANSACTABLE` notu (şekil değişmez; `error.code` serbest metindir). Bugünkü sürüm 1.1.1 (FROZEN); bu revizyonun tek sözleşme sürümü DL-5'in eklemeli sürümüdür ve numarası o dilimde yazılır (CT kararı 2026-11-30)

## 6. Protected Paths
- `.antigravity/**`
- `services/Diten.SupplyChainService/**`, `services/Diten.MdmService/**` ve diğer domain servisleri
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent owned — ayrı task)
- `frontend/Diten.Web/Views/Archive/**`, `Views/Shared/_Layout.cshtml`
- **CONSUMED contract'lar (redefine YASAK, K16):** `docs/analysis/contracts/inventory-bundle.openapi.yaml`, `product-master-bundle.openapi.yaml`, `requisition-po.openapi.yaml` (consumed reference), `grn-event.openapi.yaml` (consumed reference)
- `invoice-match.openapi.yaml` → **OWNED** (bu modül yazar; additive-only)
- **Revizyon 2:** ortak Web dosyaları — `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js`, `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js`, `frontend/Diten.Web/Views/Shared/**` (`_AccessDenied`, `_TableSkeleton`, `_PermissionBootstrap` kullanılır, yazılmaz), `frontend/Diten.Web/Resources/SharedResource.*.resx` ve Governance rol köprüsü (`Views/Governance/RoleAssignments/**`, `wwwroot/assets/js/Governance/RoleAssignments/**`). Bunlardan birinde değişiklik gerekirse dokunmadan önce sorulur (XMC-001)
- **Revizyon 2:** öteki satın alma modüllerinin dosyaları (MOD-0140, MOD-0141, MOD-0142, MOD-0144, MOD-0145 görünümleri, betikleri, RESX'leri, handler'ları). `CaptureInvoiceHandler` içindeki tedarikçi red kontrolü MOD-0140 DL-6'nın işidir; bu paketin dilimleri o kontrolü yazmaz ve değiştirmez

## 7. Dependencies
- **Backbone:** JWT/RBAC (MOD-0018), Audit (MOD-0021), Workflow/Approvals (MOD-0023 — exception resolve onay trail), Notification (MOD-0027), Event Bus (MOD-0035 — `GoodsReceived` seam).
- **Consumed contracts (frozen/owned-by-others, redefine YASAK):** REQUISITION-PO (`poId`, PO currency/satır — MOD-0141), GRN-EVENT (goods receipt — MOD-0142; `GoodsReceived` tetikleyici + eşleşen GRN referansları), PRODUCT-MASTER (`itemId` — MOD-0290). Bilinmeyen PO/receipt/item → **fail-closed** (404 UNKNOWN_REFERENCE).
- **Upstream master:** SUPPLIER (`supplierId` — MOD-0140).
- **Downstream consumers:** Finance/Treasury (match outcome → AP/payment; MOD-0146 dışarıda). Match outcome üretir, ödeme yürütmez.

## 8. Runtime Constraints
- Gateway port **5065**; frontend yalnız Gateway (5000) üzerinden çağırır (`/api/invoice-match`).
- **Tenant + Legal-Entity izolasyonu her sorguda** (server-resolved; cross-LE fail-closed → 404).
- Soft delete (`IsDeleted`/`DeletedAt`).
- **Idempotent capture/match/resolve** (`Idempotency-Key` header zorunlu — replay yan-etki üretmez).
- **Duplicate invoice** (SupplierId+InvoiceNumber) → 409 DUPLICATE_INVOICE.
- Geçersiz durum geçişi (zaten Matched faturaya tekrar match; kapalı exception resolve) → 409 INVALID_STATE.
- **Para = Decimal string, float YASAK**; Currency PO currency ile uyumlu olmalı (uyumsuz → CurrencyMismatch/422).
- **Shadow stock YASAK; payment execution YASAK** — modül yalnız match outcome üretir.
- **Revizyon 2 — tedarikçi red kodu (tüketim; M-1 düzeltmesi):** MOD-0140 DL-6 birleştikten sonra `POST /api/invoice-match/invoices`, çağıran şirketle ilişkisi `Active` olmayan tedarikçi için **422 `SUPPLIER_NOT_TRANSACTABLE`** döner; kayıt yazılmaz. Kuralın sahibi ve sırası MOD-0140 §8'dedir (aynı `Idempotency-Key` ile tekrar → mevcut kayıt; ilişki yok → 404 `UNKNOWN_REFERENCE`; ilişki `Active` değil → 422). Bu paket kodu yalnız **tüketir**: ekranda 7 dilde metin (DL-2) ve sözleşme açıklaması (DL-5). Mevcut 422'lerden (`VALIDATION_FAILED`, `CURRENCY_MISMATCH`, `LINE_AMOUNT_MISMATCH`) ayrıdır.
- **Revizyon 2 — liste (DL-5):** fatura listesi sunucu modundadır (`data_mode: server`); liste ucu sayfalama, arama ve sıralamayı sunucuda yapar, sayım kiracı + şirket süzgeçlidir (§16).
- Mongo V3 GUID subtype-4.

## 9. Layout & Shell Contract
- `shell: tenant` → tüm `Views/Procurement/InvoiceMatch/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` **AÇIKÇA**.
- View klasörü: `Views/Procurement/InvoiceMatch/` · Frontend route: `/InvoiceMatch`; alt sayfalar `/InvoiceMatch/Create`, `/InvoiceMatch/Edit/{id}`, `/InvoiceMatch/Details/{id}`. **Revizyon 2 (CT kararı 2026-11-30):** rota koda göre düzeltildi (§3); ilk sürüm `/Procurement/InvoiceMatch` yazıyordu.

## 10. Backend File Convention
Golden Reference **Compact** birebir: `Features/InvoiceMatch/` altında Commands/, Queries/, Handlers/CommandHandlers/, Handlers/QueryHandlers/, Validators/, `InvoiceMatchModels.cs`. Naming: Command/Query record; Handler/Validator class **suffix YOK** (`CaptureInvoiceHandler`, `RunThreeWayMatchHandler`, `ResolveMatchExceptionHandler`, `CaptureInvoiceValidator`). Tek dosyada birden fazla public type YASAK; `*CommandHandler`/`*QueryHandler` suffix YASAK.

## 11. Frontend File Contract
Compact seti: `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml` (`data-dt-standard="v2"`), `_IndexL10n.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `_Form.cshtml`, `{Module}Index.cs` + `index.js` + `index.l10n.js`. **YASAK:** `_CreateEditOffcanvas`, `_DetailsQuickView` (compact). Exception kuyruğu + match sonucu görünümü Details/Index içinde compact sayfa deseniyle sunulur. L10n: tenant modülü → **7 dil** (en, tr, fr, es, zh, ar, ru).
- **Revizyon 2 (DL-2):** bu ekran hata kodunu bugün de çevirir (`InvoiceMatchController` `ErrorCodeKeys`, `LocalizeErrorCode`; `details.js` `ERROR_CODE_KEYS`). DL-2 eşlemeye `SUPPLIER_NOT_TRANSACTABLE` ekler, `index.js` silme / toplu silme hata yollarını aynı kurala bağlar ve servisin döndürdüğü her kodun eşlendiğini ölçer; metinler `Resources/Views/Procurement/InvoiceMatch/` altındaki yedi dosyadan gelir.
- **Revizyon 2 (DL-3):** `Create.cshtml`, `Edit.cshtml` ve `Details.cshtml` de izin kapısı taşır (`@inject Diten.Web.Services.IPermissionSnapshot Perms`; izin yoksa yalnız `<partial name="_AccessDenied" … />` + `return;` — emsal `Views/Manufacturing/Boms/{Create,Edit,Details}.cshtml`). Liste ve Details düğmeleri izne göre çizilir. Edit sayfası dosya seti gereği kalır ama kaydetmez (fatura güncelleme komutu bu pakette yoktur); listedeki "Düzenle" satır eylemi **gizlenir** (M-3).
- **Revizyon 2 (DL-5):** `_DataTable.cshtml` `data-dt-data-mode="server"` beyan eder ve ortak `<partial name="_TableSkeleton" />` parçasını kullanır; `index.js` `DitenDataTable.createList({ dataMode: 'server', … })` ile kurulur (sayfa `serverSide`, `ajax.data`, `ext.search` yazmaz); dışa aktarma sunucu modundadır (BL-452). Kural: `.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi".

## 12. Validation Rules
| Field | Required | Rule | DB | Pre-check |
|---|---|---|---|---|
| SupplierId | Evet | consume; bilinmeyen → 404 | — | ValidateSupplier (0140) |
| PoId | Evet | consume; bilinmeyen → 404 | — | ValidatePo (0141) |
| InvoiceNumber | Evet | trim; (Supplier+InvoiceNumber) unique | Unique (Tenant+LE+Supplier) | ExistsByInvoiceNumberAsync |
| Currency | Evet | PO currency ile eşleşmeli; uyumsuz → 422 CurrencyMismatch | — | PO currency karşılaştırma |
| Lines | Evet | ≥1 satır | — | — |
| Lines[].ItemId | Evet (satırda) | uuid; consume 0290; bilinmeyen → 404 | — | ValidateItem (0290) |
| Lines[].Quantity / UnitPrice | Evet (satırda) | Decimal regex; float YASAK; >0 | — | — |
| Lines[].LineAmount | Hayır | Decimal; qty×unitPrice tutarlılık | — | — |
| ToleranceProfileId | Hayır | policy-driven; verilmezse default profil uygulamada çözülür (sayı gömülmez) | — | — |
| resolve.decision | Evet | enum(approve/reject/tolerance-override) | — | Exception Open olmalı |

## 13. Failure Path to Verify
- **Duplicate invoice** (aynı Supplier+InvoiceNumber) → 409 DUPLICATE_INVOICE + field-level error + kayıt yok + reload temiz.
- **Unknown reference** (bilinmeyen PO/supplier/item) → 404 UNKNOWN_REFERENCE (fail-closed) + kayıt yok.
- **Currency mismatch** (fatura currency ≠ PO currency) → 422 VALIDATION_FAILED + CurrencyMismatch + capture engellenir.
- **Invalid state transition** (zaten Matched faturaya tekrar match; kapalı exception resolve) → 409 INVALID_STATE + sessiz overwrite YOK.
- **Missing required (ItemId/Quantity/UnitPrice)** → 422 + validator mesajı + save engellenir.
- **Unauthorized actor** (izin yok) → 403 + action disabled/permission-denied (UAS-001: iskelet çizilmez, yönlendirme yok).
- **Cross-tenant/LE erişim** → 404 (sızıntı yok).
- **Revizyon 2 — işleme kapalı tedarikçi (DL-2; MOD-0140 DL-6):** ilişkisi `Active` olmayan tedarikçiyle fatura yakalama → 422 `SUPPLIER_NOT_TRANSACTABLE` + kayıt yok; Create formu kodu ham göstermez, 7 dilde ne yapılacağını söyleyen metin gösterir ("tedarikçi bu şirkette işleme kapalı; tedarikçi kaydındaki durumu kontrol edin" anlamında).
- **Revizyon 2 — yetkisiz sayfa (DL-3; UAS-001):** `procurement.invoice-match.read` izni olmayan oturumlu kullanıcı `/InvoiceMatch`, `/InvoiceMatch/Edit/{id}` ya da `/InvoiceMatch/Details/{id}` açarsa, `procurement.invoice-match.create` izni olmayan `/InvoiceMatch/Create` açarsa (adresler koddaki Web rotalarıdır — §3, §9) → kabuk içinde **yalnız** erişim reddi açıklaması; başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır.
- **Revizyon 2 — okunamayan kayıt (DL-3):** kayıt yok, silinmiş, başka şirketin ya da başka kiracının → Edit / Details listeye **yönlendirmez**; aynı adreste, kabuk içinde "kayıt bulunamadı" açıklaması (HTTP 404). İzni olmayan kullanıcı aynı adreste erişim reddi görür: "yetki yok" ile "kayıt yok" ayırt edilir, kaydın varlığı sızmaz.
- **Revizyon 2 — kiracılar arası erişim (DL-4):** kiracı A'nın faturası ya da istisnası kiracı B kullanıcısıyla okuma, liste, eşleştirme, istisna çözme ve silmede → 404 / listede yok — gerçek ana makine ve gerçek Mongo ile ölçülür (ilk sürümde yalnız şirketler arası durum sahte depoda ölçülüyordu).

## 14. Authorization Convention
- Policy: `[Authorize]` (tenant actor).
- Permission format (PKS-001, lowercase-dotted, ≥3 segment, kebab-case multiword): `procurement.invoice-match.{action}`.
- Actions: read, create, match, resolve-exception, delete, bulk-delete.
- Actor: tenant_user (procurement / AP-önü rolü); server-side `[HasPermission]` zorunlu.
- **Revizyon 2 (DL-3) — sayfa ve düğme izinleri (görüntüleme kararı; yetkinin tek kaynağı servis `[HasPermission]` olarak kalır, UAS-001 §4):** liste, Edit ve Details sayfaları `procurement.invoice-match.read`; Create sayfası `procurement.invoice-match.create`. Düğmeler: Yeni → `procurement.invoice-match.create`; Sil → `procurement.invoice-match.delete`; Toplu sil → `procurement.invoice-match.bulk-delete`; Details "Eşleştir" → `procurement.invoice-match.match`; "İstisnayı çöz" → `procurement.invoice-match.resolve-exception`. Bu revizyon izin anahtarı eklemez ve değiştirmez.

## 15. Gateway / API Routing Decision
- Karar: Gateway değişikliği **gerekli** (`/api/invoice-match` → 5065). `ocelot.json` protected; bu pack yazmaz — explicit Upstream/Downstream + OPTIONS içeren **integration-agent task**'ı olarak ayrı yürütülür. Frontend servis portuna (5065) doğrudan gitmez; yalnız Gateway (5000).
- **Revizyon 2 (ölçüm, `origin/main` `2cea20b67`):** `ocelot.json` `/api/invoice-match` ve `/api/invoice-match/{everything}` rotalarını GET / POST / PUT / PATCH / OPTIONS / DELETE ile 5065'e taşır; DL-5'in liste parametreleri sorgu dizgisidir, yeni rota gerektirmez. Dilim başında yeniden ölçülür; rota eksikse integration-agent işi açılır, bu paket `ocelot.json` yazmaz. Tarayıcı betiği servis portunu (5065) çağırmaz.

## 16. Acceptance Criteria
- [ ] `POST /invoices` idempotent capture → 201 (Captured); duplicate (Supplier+InvoiceNumber) → 409; bilinmeyen PO/supplier/item → 404 (fail-closed).
- [ ] `POST /invoices/{id}/match` (`runThreeWayMatch`) PO↔GRN↔Invoice'u policy-driven tolerans profiline göre değerlendirir; sonuç `Matched | MatchedWithinTolerance | Exception` + variances; **kodda/contract'ta sabit sayısal tolerans YOK** (ASSUMPTION-P2P-01).
- [ ] **G2A golden flow kuyruğu:** GRN 0173'e post ettikten sonra invoice 3-way match çalışır; `MatchedWithinTolerance` yolunda variance `withinTolerance:true`; `Exception` yolunda exception kuyruğa düşer.
- [ ] **Exception queue + tolerance-override yolu kanıtlanır:** `GET /exceptions` reasonCode+cursor filtreli listeler; `POST /exceptions/{id}/resolve` (approve/reject/tolerance-override) approval trail (MOD-0023) + audit ile durumu günceller (Evidence E4, state-changing; L3 persistence — match outcome/approval kalıcı).
- [ ] Currency PO ile uyumsuz → 422 CurrencyMismatch; para alanları Decimal-string (float yok).
- [ ] Tenant+LE izolasyon: cross-LE 404; unauthorized 403 (UAS-001).
- [ ] Ödeme YÜRÜTÜLMEZ; modül yalnız match outcome üretir (AP/payment Finance/Treasury sınırı).
- [ ] MATCH contract consumer/producer shape'i değişmeden yanıt verir (additive-only, K16).
- [ ] Tüm `Views/Procurement/InvoiceMatch/*.cshtml` → `Layout = "_LayoutTenantShell"` açık; `verify_datatable_page.py --area Procurement --module InvoiceMatch --reference compact` PASS. **(Revizyon 2, M-3):** doğrulayıcı çıkışı DL-5 sonunda ölçülür; ortak `personalization-client.js` kaynaklı satır **bilinen sapma (ortak dosya)** olarak kaydedilir ve bu maddenin dışındadır — ayrıntı aşağıdaki DL-5 maddeleri.
- [ ] RESX 7-dil parite PASS.
- [ ] **(DL-2; Revizyon 2; WP-PROC-COMMON-01 AC-B1)** InvoiceMatch ekranında (form gönderimi, Details eylemleri, listede silme ve toplu silme) servis hata kodu kullanıcıya **ham gösterilmez**; servisin bu ekran için döndürdüğü her kod — ölçüm: `CURRENCY_MISMATCH`, `DUPLICATE_INVOICE`, `INVALID_STATE`, `LINE_AMOUNT_MISMATCH`, `NOT_FOUND`, `UNKNOWN_REFERENCE`, `VALIDATION_FAILED` — `Resources/Views/Procurement/InvoiceMatch/` altında 7 dilde (en, tr, fr, es, zh, ar, ru) bir anahtara eşlenir. Dilim başında servis yeniden ölçülür; o gün dönen her kod eşlenir.
- [ ] **(DL-2; Revizyon 2; AC-B2)** `SUPPLIER_NOT_TRANSACTABLE` (422) fatura yakalama formunda 7 dilde, ne yapılacağını söyleyen metinle gösterilir; kod ekrana çıkmaz; kayıt oluşmaz; aynı form ilişkisi `Active` olan tedarikçiyle başarılıdır.
- [ ] **(DL-2; Revizyon 2; AC-B3)** Eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; istisna iletisi ve kod ekrana çıkmaz; 403 yanıtı erişim reddi metnidir. `index.js` silme ve toplu silme hata yolları ham metin birleştirmez.
- [ ] **(DL-2; Revizyon 2; AC-B4)** Her hata anahtarı yedi RESX dosyasında vardır ve İngilizce dışındaki altı dilde değeri İngilizcesinden farklıdır (mevcut koruma testi yeni anahtarı da kapsar).
- [ ] **(DL-3; Revizyon 2; AC-A1)** Create, Edit ve Details sayfaları, §14'teki sayfa iznini taşımayan oturumlu kullanıcıya kabuk içinde **yalnız** `_AccessDenied` çizer: başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır. Liste sayfasının bugünkü kapısı korunur.
- [ ] **(DL-3; Revizyon 2; AC-A2)** Okunamayan kayıt (yok, silinmiş, başka şirketin, başka kiracının) için Edit / Details listeye yönlendirmez; aynı adreste "kayıt bulunamadı" açıklaması çizer (HTTP 404). İzinsiz kullanıcıya önce erişim reddi uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A3)** İzni olmayan eylemin düğmesi çizilmez: Yeni (`procurement.invoice-match.create`), Sil (`procurement.invoice-match.delete`), Toplu sil (`procurement.invoice-match.bulk-delete`), Details "Eşleştir" (`procurement.invoice-match.match`), "İstisnayı çöz" (`procurement.invoice-match.resolve-exception`).
- [ ] **(DL-3; Revizyon 2; M-3)** Listedeki "Düzenle" satır eylemi çizilmez (Edit sayfası kaydetmez). Edit sayfası adresle açılırsa `procurement.invoice-match.read` kapısı ve "kayıt bulunamadı" kuralı uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A4)** Servis `[HasPermission]` denetimi değişmez ve tek yetki kaynağıdır: görünüm kapısı kaldırılsa da servis 403 döner.
- [ ] **(DL-3; Revizyon 2; AC-A5)** Erişim reddi ve "kayıt bulunamadı" metinleri 7 dilde RESX'ten gelir; ekranda `403`, `Forbidden`, `Permission denied` geçmez.
- [ ] **(DL-4; Revizyon 2; AC-D1)** Modülün her HTTP ucu (`GET /api/invoice-match/invoices`, `GET /api/invoice-match/invoices/{invoiceId}`, `POST /api/invoice-match/invoices`, `POST /api/invoice-match/invoices/{invoiceId}/match`, `GET /api/invoice-match/exceptions`, `POST /api/invoice-match/exceptions/{exceptionId}/resolve`, `DELETE /api/invoice-match/invoices/{invoiceId}`, `DELETE /api/invoice-match/invoices/bulk`) için: gereken izin olmadan istek **403**, izinle başarı — gerçek ana makine (`ProcurementApiFactory`), gerçek izin denetimi.
- [ ] **(DL-4; Revizyon 2; AC-D2)** Kiracı A'nın faturası ve istisnası kiracı B kullanıcısıyla okuma, liste, eşleştirme, istisna çözme ve silmede **404** / listede yok; şirket A'nın kaydı aynı kiracının şirket B kullanıcısıyla aynı sonuç. **Gerçek Mongo** (`ProcurementMongoReplicaSet`), sahte depo değil.
- [ ] **(DL-4; Revizyon 2; AC-D3)** Soft delete gerçek Mongo'da: silinen fatura listede ve tekil okumada yok; belge koleksiyonda `IsDeleted` / `DeletedAt` ile durur (hard delete yok).
- [ ] **(DL-4; Revizyon 2; AC-D4)** Testler 27017–27021 ve ≥ 49152 portlarına ve ortak geliştirme Mongo'suna bağlanmaz; `DITEN_TEST_MONGOD` yoksa kırmızıdır (atlanmaz).
- [ ] **(DL-4; Revizyon 2; AC-D5)** Mevcut sahte depolu testler (`InvoiceMatch/InvoiceMatchBackendTests.cs`) silinmez ve değiştirilmeden yeşil kalır.
- [ ] **(DL-5; Revizyon 2; AC-C1)** `data_mode: server` üç yerde aynıdır: bu paketin künyesi, `<table data-dt-data-mode="server">` ve sayfa betiği (`createList({ dataMode: 'server' })`).
- [ ] **(DL-5; Revizyon 2; AC-C2)** `_DataTable.cshtml` ortak `_TableSkeleton` parçasını kullanır (eski iskelet bloğu yok).
- [ ] **(DL-5; Revizyon 2; AC-C3)** Fatura listesi 50'den fazla kayıtta bütün kayıtlara sayfalama, arama ve sıralamayla ulaşır: `GET /api/invoice-match/invoices` `start` / `length` / `search` / `orderBy` / `orderDir` alır ve `{ items, total, filteredTotal }` döner; `total` ve `filteredTotal` kiracı + şirket (`TenantId` + `LegalEntityId`) süzgeçli ve silinmemiş kayıtlardan sayılır (başka kiracının ve başka şirketin kaydı ne satırlarda ne sayımlarda yer alır; `read` izni olmadan 403); `orderBy` beyaz liste dışı ve `orderDir` geçersiz → 400; `length` 1…500; dışa aktarma eşleşen bütün satırları verir (BL-452); parametresiz çağrı bugünkü şeklini korur. Sözleşmeye yalnız ekleme yapılır (liste parametreleri DL-5'in ayrı eklemeli sürümüdür; numarası o dilimde — CT kararı 2026-11-30): önceki sürüme karşı silinen / değişen yol, işlem, parametre, alan, enum değeri, `required` ya da yanıt kodu **0**.
- [ ] **(DL-5; Revizyon 2)** İstisna kuyruğu ucu (`GET /api/invoice-match/exceptions`, `reasonCode` + imleç) bu dilimde değişmez. Kuyruk görünümünün tek sayfada (50) kesilip kesilmediği dilim başında ölçülür ve rapora yazılır; düzeltme ayrı karardır (sessiz düzeltme yok). İmleçli bu ikinci liste DL-5'in dışındadır; dilim başında ölçülür (CT kararı 2026-11-30).
- [ ] **(DL-5; Revizyon 2; AC-C4)** Doğrulayıcı InvoiceMatch ekranında koşulur; kalan her sapma numaralı listeyle rapora yazılır. Ortak `personalization-client.js` kaynaklı satır (referans ekran `DevEnablement/GoldenReferenceCompact`'ta da çıkar) modülün test kaydına **"bilinen sapma (ortak dosya)"** olarak yazılır (M-3); bu paket o dosyayı yazmaz. Sessiz düzeltme ve sessiz atlama yok (BL-440).
- [ ] **(DL-2…DL-5; Revizyon 2; AC-O1, AC-O2)** Her dilimde: Procurement tam suite (süzgeçsiz), mimari testler, `frontend/Diten.Web.Tests` ve Web vitest — dilim başına göre yeni kırmızı yok, atlanan Mongo testi yok; `git diff --stat` ile dokunulan her dosya bu paketin §5 kapsamındadır.

## 17. Test Expectations
- Unit: validator (duplicate invoiceNumber, currency mismatch, missing item/qty/price), handler (capture, runThreeWayMatch matched/within-tolerance/exception, resolveMatchException).
- Integration: tenant isolation (cross-LE 404), soft-delete, idempotency replay (capture/match/resolve yan-etki yok), invalid-state 409, fail-closed unknown reference (PO/GRN/item), G2A tail (GRN post → 3-way match → exception queue → tolerance-override resolve).
- Contract: `invoice-match.openapi.yaml` mock (Prism) ile producer shape uyumu; consumed REQUISITION-PO/GRN-EVENT/PRODUCT-MASTER mock'a karşı fail-closed.
- Frontend: browser smoke + DataTable verifier PASS (exception kuyruğu görünümü dahil).
- Build: ProcurementService + frontend + gateway 0-error.
- **Revizyon 2 — DL-2 (hata kodu):** `frontend/Diten.Web.Tests/Procurement/InvoiceMatchErrorL10nTests.cs` yeni kodu kapsar (kod → anahtar, 7 dilde anahtar ve çeviri); `index.js` hata yolu için vitest ya da kaynak ölçüm testi. Sabotaj (üretim kodunda tek değişiklik → kırmızı): SB-1 eşleme sözlüğünden `SUPPLIER_NOT_TRANSACTABLE` silinir; SB-2 bir dilin RESX'inden o anahtar silinir; SB-3 `index.js` hata yoluna ham birleştirme konur; SB-4 istisna iletisi `ModelState`'e yazılır.
- **Revizyon 2 — DL-3 (UAS-001):** gerçek denetleyici + gerçek görünüm testi (emsal `frontend/Diten.Web.Tests/Controllers/LskuAccessDeniedTests.cs`): Create / Edit / Details × izinsiz kullanıcı; okunamayan kayıt; yalnız `read` izinli kullanıcıda düğmeler; "Düzenle" eylemi yok. Sabotaj: SA-1 `Create.cshtml`'den kapı silinir; SA-2 denetleyicide `RedirectToAction(nameof(Index))` geri konur; SA-3 Yeni düğmesinin izin koşulu silinir; SA-4 Edit kapısı koşulsuz yapılır; SA-5 "Düzenle" eylemi geri konur. UAS-001 §8 gereği ayrıca **canlı** denenir (gap planı T-3, T-4, T-5).
- **Revizyon 2 — DL-4 (gerçek ana makine):** `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/InvoiceMatch/` altında ana makine testleri (`ProcurementApiFactory.ClientFor(tenant, company, user, permissions, superAdmin)`, `ProcurementMongoReplicaSet`): izin matrisi, kiracı ve şirket izolasyonu, soft delete. Sabotaj: SD-1 depo süzgecinden `TenantId` çıkarılır → kiracılar arası testler; SD-2 `LegalEntityId` çıkarılır → şirketler arası testler; SD-3 bir denetleyici eyleminden `[HasPermission]` silinir → o ucun 403 testi; SD-4 silme belgeyi gerçekten siler → soft delete testi; SD-5 liste sorgusundan silinmiş kayıt süzgeci çıkarılır → "silinen kayıt listede yok" testi.
- **Revizyon 2 — DL-5 (liste):** servis testleri (sayfalama, arama, sıralama beyaz listesi 400, sayım kiracı + şirket süzgeçli, parametresiz çağrı eski şekil) + sözleşme fark ölçümü + doğrulayıcı çıktısı. Sabotaj: SC-1 sayım sorgusundan `TenantId` çıkarılır; SC-2 `orderBy` beyaz listesi kaldırılır; SC-3 `_DataTable`'dan `data-dt-data-mode` silinir.
- **Revizyon 2 — sabotaj kanıtı:** her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz. Komutlar ve Mongo kuralı (`DITEN_TEST_MONGOD`; 27017 kullanılmaz; aynı anda ikinci Procurement suite koşusu yok): `WP-PROC-COMMON-01` Bölüm 8.

## 18. Ready-for-dev Checklist
- [ ] Golden Reference Compact okundu
- [ ] Frontmatter tam (service/shell/golden_reference/entity_base/form_field_count)
- [ ] Layout & Shell Contract Razor Layout açık
- [ ] Backend/Frontend file convention golden reference ile birebir
- [ ] Validation her field için yazılı
- [ ] Failure Path ≥4 senaryo (duplicate/unknown-ref/currency/invalid-state/missing/unauthorized) + cross-tenant
- [ ] Authorization permission listesi + policy + actor
- [ ] Gateway routing kararı (integration-agent task)
- [ ] Acceptance test edilebilir + G2A golden flow kuyruğu (GRN post → 3-way match → exception/tolerance-override) + E4/L3
- [ ] Test expectations build/verifier/RESX/smoke/contract-mock kapsıyor
- [ ] CONSUMED contract redefine yok (0141/0142/0290 fail-closed consume)
- [x] DCP-010 approved + 0141/0142 dilimleri + bu pack ready-for-dev onayı (Ali, 2026-09-17; kod kapısı AÇIK)
- [ ] **Revizyon 2:** CT-APR-02 bağımsız incelemesi (yazardan ayrı oturum) + CT-APR-01 onay satırı (Ali, `GMG-ERP`; HIGH; yazan ≠ onaylayan) main'de ve `scripts/pack_approval.py check` bu sürümün sha256'sı için "onaylı" — bundan önce DL-2…DL-5 kodu başlamaz
- [ ] **Revizyon 2:** `data_mode: server` + `screens` künyede; `## 21. Audited Events`, `## Teslim dilimleri` ve `## Revizyon geçmişi` yazılı
- [ ] **Revizyon 2 (DL-2 kapısı):** MOD-0140'ın red kuralı revizyonunun (kod adı `SUPPLIER_NOT_TRANSACTABLE`) onay satırı main'de — ad onunla kesinleşir

## 19. Implementation Notes
DCP-010 §8 sırasında W-2 dilimi: 0142 GRN'den sonra, 0144 Contracting'den önce (0140→0145→0141→0142→**0143**→0144). Servis scaffold MOD-0140 ile doğar; bu modül mevcut `Diten.ProcurementService`'e feature olarak eklenir (port 5065, JWT + Mongo V3 GUID + TenantId izolasyonu). MATCH contract producer surface `x-status: REVIEW` — freeze owner+consumer review sonrası.

**ASSUMPTION-P2P-01 (carry-forward, DCP-010 AD-7 / domain-config §Key Decisions ile hizalı):** 3-yönlü eşleştirme toleransı **POLICY-DRIVEN** modellenir (`toleranceProfileId` + qty/price/amount toleransları); mismatch → exception queue. Koda/contract'a **sabit sayısal varsayılan GÖMÜLMEZ**; gerçek tolerans değeri/sahibi tenant policy/Finance kararıdır (EA/Finance-TBD). Bu **contract-bozan değil additive-safe** bir açıklıktır; contract `runThreeWayMatch` request'inde `toleranceProfileId` opsiyonel ve verilmezse LE/tenant default profil uygulama tarafından çözülür.

**ASSUMPTION-P2P-02 (yeni, capture kimliği):** `invoiceId` public code server-assigned; contract `Invoice.invoiceId` string olduğundan format (ör. `INV-...`) uygulama/registry kararı, contract sayı/format gömmez.

**2026-11-30 — Revizyon 2: ortak dar revizyon (WP-PROC-COMMON-01).**
- Girdi ve süreç: başlıktaki Revizyon 2 ve onay notu. Yazar CT (`bestepullukcu-alt`); onaylayan Ali (`GMG-ERP`); bu kayıtla onay / inceleme satırı yazılmadı. Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0143 --name "Invoice Capture & 3-Way Match"` → `OK … proven against Blueprint/registry` (2026-11-30). Yerinde tamamlamadan sonra aynı ön kontrol ve `scripts/pack_readiness.py … --base origin/main` yeniden koşuldu (2026-11-30): kimlik `OK`, hazırlık 0 ENGEL / 0 ÖNEMLİ. Yeni MOD kimliği açılmadı.
- `data_mode: server` gerekçesi: fatura kiracının sınırsız ekleyebildiği varlıktır (`module-pack-standard.md` §3 "Veri modeli kararı"). Bugünkü durum (ölçüm): liste istemci tablosudur, liste işleyicisi 50'lik imleçli sayfa döner (`ListInvoicesHandler.cs:14`), `index.js` imleci okumaz — kod okumasına göre 51. kayıttan sonrası listede görünmez (canlı turda doğrulanır). `screens` satırı, doğrulayıcının paketi ekran klasör adıyla (`InvoiceMatch`) bulması içindir: paket adı klasör adına eşit değildir (`verify_datatable_page.py` `find_pack_data_mode`).
- Ara durum: `data_mode` künyeye yazıldığı için DL-5 bitene kadar doğrulayıcı sunucu modu denetimlerini de kırmızı verir (sayfa bugün istemci modunda ve beyansız). Bu beklenen ara durumdur; DL-5 kapatır.
- Bilinen sapma — ortak dosya (M-3): doğrulayıcının `personalizationClient` kiracı başlığı satırı `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js` dosyasından gelir ve referans ekranın kendisinde de çıkar (`WP-PROC-COMMON-01` Bölüm 4.3). Bu paket onu kapatmaz; modülün test kaydına "bilinen sapma (ortak dosya)" yazılır.
- Web rotası (CT kararı 2026-11-30): §3 ve §9 koda göre düzeltildi — koddaki Web denetleyicisi `[Route("InvoiceMatch")]` taşır (ölçüm: `origin/main` `2cea20b67` ve HEAD) ve hat dalındaki manifest `/InvoiceMatch` altındaki sayfaları kaydeder; "bilinen sapma" kaydı kaldırıldı. Liste betiği bugün doğrudan-Gateway profilindedir (`window.API.procurement`); DL-5 bu profili değiştirmez (proxy profiline geçiş ayrı karardır — `WP-PROC-COMMON-01` Soru 3).
- `SUPPLIER_NOT_TRANSACTABLE`: ad M-1'in düzeltilmiş hâlidir (`ct-owner-decisions-2026-11-30-04.md` §3: ilk önerilen ad başka bir servisin kuralında kullanıldığı için değişti; bu pakette yalnız bu ad geçer). Kodu `CaptureInvoiceHandler`'a koyan iş MOD-0140 DL-6'dır; bu paket ekrandaki metni ve sözleşme açıklamasını yazar. MOD-0140 §19 "Sözleşme etkisi": `captureInvoice` 422 yanıtı tanımlıdır ve `error.code` serbest metindir — şekil değişmez. Açıklama notu DL-5'in sözleşme sürümüyle birlikte yazılır (**CT kararı 2026-11-30**; ayrı sürüm açmamak için — bu paketin tek sözleşme sürümü DL-5'tedir, numarası o dilimde).
- Plan hizalaması: modülün plan satırı CT'ye verilmedi (plan dosyası depoda değildir); dilim tablosunda `plan kimliği yok` / `plan satırı yok` yazıldı, değer uydurulmadı.
- Ölçülmeyenler (kısmi inceleme): build ve test koşulmadı; canlı tur yapılmadı; `index.js` silme / toplu silme hata yolları, istisna kuyruğu görünümü ve depo sınıflarının Mongo süzgeçleri satır satır okunmadı — dilim başında ölçülür.
- Yerinde tamamlama (2026-11-30; yeni revizyon numarası açılmadı): Revizyon 2 incelenmeden önce yazarın açık soruları kapatıldı. CT kararları (2026-11-30): ekran rotası koda göre düzeltilir (`/InvoiceMatch`); sözleşme açıklama notu DL-5'in eklemeli sürümüyle yazılır (numarası o dilimde); imleçli ikinci liste (istisna kuyruğu) DL-5 dışındadır ve dilim başında ölçülür; dilim numaralaması olduğu gibi kalır; denetim hedeflerinde kategori `MasterData` (MOD-0140 emsali); künye `owner` / `branch` değişmez. Sahip kararı R-6 (ürün seçiciler için ikinci revizyon kabul) §20'dedir; R-5 (dokunulan komut denetlenir) §21'deki kuralı teyit eder. R-1…R-4 bu paketi değiştirmez: yeni izin yoktur (R-1) ve R-2…R-4 MOD-0141'in kurallarıdır; bu revizyon bu modülün hiçbir komutunun davranışını değiştirmez.

## 20. Follow-up Items
- 3-way match tolerance profil sahipliği/değeri (0143-FU) → EA/Finance-TBD (ASSUMPTION-P2P-01).
- Match outcome → Finance/Treasury AP/payment seam (MOD-0146 out; `ClearedForPayment` işareti bu domainde kalır, ödeme başka domain) → cross-domain follow-up.
- Dış ERP fatura besleme adapter (SourceSystem/ExternalRef; DEC-INV-19 deseni) → follow-up.
- `GoodsReceived` event tüketimi (0142 → auto-match trigger) detay tasarımı → Event Bus (MOD-0035) follow-up.
- **Revizyon 2 — açık kararlar (bu paketin dilimi değil):** OD-2 eşleştirme toleransının sahibi ve değeri (üretimde tek politika sıfır toleranstır — gap planı O-2); istisna çözümünün gerçek MOD-0023 onayına bağlanması (bugün yerel iz — O-3); beş yazma komutunun denetimi (§21). Kabul kaydında adıyla yazılır.
- **Revizyon 2 — bağlı işler:** ürün seçicisi ve gerçek ürün doğrulaması → `WP-PROC-PM-01`; geldiğinde bu pakete **ikinci revizyon** kabul edilir (sahip kararı R-6: "paket başına tek revizyon" yalnız bu tur içindir). Sonradan kapanan tedarikçinin faturasının eşleştirilmesi açık karardır (MOD-0140 §20).

## 21. Audited Events

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001), `module-pack-standard.md` Bölüm 10.1. Servisin denetim altyapısı (ölçüm, `origin/main` `2cea20b67`): `tests/architecture/audit-ledger/Diten.ProcurementService.md` `## İzler` tablosunda kabul edilmiş iz `procurement-merkezi-iletim` (yol `b`, BL-501 ortak iletici; MOD-0140 DL-3 ile geldi). **Revizyon 2 bu modüle yeni yazma komutu eklemez ve mevcut komutların davranışını değiştirmez** (DL-2…DL-5: ekran, çeviri, test, liste sorgusu; `CaptureInvoiceCommand`'a red kontrolünü MOD-0140 DL-6 ekler ve red kayıt yazmadığı için olay üretmez); bölüm, güncel standardın zorunlu bölümü olduğu için bugünkü durumu kaydeder.

| Komut | Olay adı (hedef) | Nesne (tür) | Yol | Bugünkü durum | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| CaptureInvoiceCommand | `Create` · `Invoice` | Invoice | b (hedef) | işaretsiz — defterde "Bilinen borç" | — (istisna değil, borç) |
| RunThreeWayMatchCommand | `LifecycleTransition` · `Invoice` | Invoice | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |
| ResolveMatchExceptionCommand | `LifecycleTransition` · `MatchException` | MatchException | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |
| DeleteInvoiceCommand | `Delete` · `Invoice` | Invoice | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |
| BulkDeleteInvoiceCommand | `Delete` · `Invoice` | Invoice | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |

- Olay adları Platform `AuditOperation` adı · nesne türü biçimindedir (MOD-0140 §21 ile aynı kalıp); hedef sütunu ve kategori (`MasterData`) **CT kararıdır (2026-11-30; MOD-0140 emsali)**; borcu kapatan iş bu hedefleri uygular.
- Borcun kapanışı bu revizyonun dilimlerinde **değildir** ve bugün sahibi belli bir iş yoktur (açık; gap planı O-7). §16'daki "approval trail (MOD-0023) + audit" ölçütü bu yüzden koşulludur; kabul kaydında adıyla yazılır. Bu modüle yeni yazma komutu ekleyen ya da mevcut komutu değiştiren ilk iş, o komutu işaretlemeden başlayamaz (sahip kararı R-5: dokunulan komut denetlenir; defter: "Bilinen borç yalnız küçülür").
- Bu revizyonun dilimleri defter dosyasına satır eklemez ve satır çıkarmaz.
- Okuma denetimi (AUD-001 §7): bu revizyon yeni okuma yüzeyi eklemez.

## Revizyon geçmişi

| Revizyon | Tarih | Değişiklik | Yazar | Onay |
|---|---|---|---|---|
| 1 | 2026-09-16 … 2026-09-17 | İlk sürüm: paket (`f3bfe1e02`), `ready-for-dev` (`fc9a8a099`), port 5062 → 5065 (`de174eb97`). LF sha256 `89c73f34…` | Cihan (commit yazarı) | Ali, 2026-09-17 (pakette yazılı: "Status guard"); onay ölçümü `WP-PROC-COMMON-01` künyesinde: "kural başlangıcından beri değişmedi, eski onay geçerli" (2026-11-30) |
| 2 | 2026-11-30 | Ortak dar revizyon (`WP-PROC-COMMON-01`): `data_mode` + `screens`; Repo Scope ek yolları; UAS-001 kapıları; hata kodu çevirisi (7 dil) + `SUPPLIER_NOT_TRANSACTABLE` tüketimi; gerçek ana makine testleri; liste sunucu modu (son dilim, M-3); `## 21. Audited Events`; `## Teslim dilimleri`. **Yerinde tamamlama (2026-11-30, incelemeden önce):** CT kararları işlendi — ekran rotasının koda göre düzeltilmesi, sözleşme notunun DL-5 sürümüyle yazılması, istisna kuyruğunun DL-5 dışında kalması; sahip kararı R-6 notu | CT (`bestepullukcu-alt`) | **Onaylanmadı** — onaylayan Ali (`GMG-ERP`); CT-APR-02 incelemesi ve CT-APR-01 onay satırı bekliyor |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek (teslim edilmiş ilk sürüm kapsamı): fatura yakalama / eşleştirme / istisna çözme / silme komutları ve sorguları + InvoiceMatch ekranı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Hata kodu çevirisi (7 dil) + SUPPLIER_NOT_TRANSACTABLE (422) tüketimi: ham kod gösterilmez | Repo Scope, Runtime Constraints, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | UAS-001 yetki kapıları (Create / Edit / Details, düğmeler, yönlendirme yok) + kaydetmeyen "Düzenle" eyleminin gizlenmesi | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Gerçek ana makine testleri: izin matrisi 403, kiracı ve şirket izolasyonu 404, soft delete — gerçek Mongo | Repo Scope, Failure Path to Verify, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | Liste ekranının sunucu moduna taşınması — ortak düzeltmenin son dilimi (M-3) + sözleşmeye eklemeli liste parametreleri | Repo Scope, Runtime Constraints, Frontend File Contract, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

- İş paketi eşlemesi (`WP-PROC-COMMON-01` Bölüm 3; numaralar farklıdır): bu paketin DL-2'si = iş paketinin DL-1'i (Parça B); DL-3 = DL-2 (Parça A); DL-4 = DL-3 (Parça D); DL-5 = DL-4 (Parça C). İş paketi beş pakette aynı numaralı dilimleri alır.
- DL-1 notu: 2026-09'da onaylanan kapsamdır ve kodu yazılmıştır; kabul kaydı yoktur (gap planı Bölüm 2: "Koşullu" — OD-2 ve onay bağı adıyla). Çekirdeğin denetim parçası bugün borçtur (§21).
- DL-2 notu: ek başlama kapısı — MOD-0140'ın red kuralı revizyonunun onay satırı main'de (kod adı onunla kesinleşir); DL-6 kodunun birleşmesi beklenmez (metin kod adına bağlıdır, koda değil).
- DL-2…DL-5 notu: Revizyon 2'nin onay satırı main'de olmadan başlamaz. Dilim numarası sıra değildir; sıra ve başlama kapıları iş paketindedir (MVP-2 sırası madde 3). DL-5 ortak düzeltmenin son dilimidir (M-3): DL-2, DL-3 ve DL-4 onu beklemez. Dilim numaralaması olduğu gibi kalır; M-3 okuması (sunucu modu DL-5 = ortak düzeltmenin son dilimi) bu şekilde teyit edildi (CT kararı 2026-11-30).
- Her dilim `origin/main`'den ayrı kısa dal ve ayrı PR'dır (P-5); push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.
- Kanıt seviyeleri: DL-2 ekranda görünen metindir (E3 + canlı tur T-2, T-7); DL-3, DL-4 ve DL-5 izin, kiracı ve kalıcı veri yüzeyine dokunur (E4).
- Plan sütunları: plan satırı CT'ye verilmedi; değer uydurulmadı (§19).
