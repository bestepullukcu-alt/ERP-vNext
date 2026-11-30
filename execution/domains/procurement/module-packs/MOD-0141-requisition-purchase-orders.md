---
id: MOD-0141
name: Requisition & Purchase Orders
domain: procurement
service: Diten.ProcurementService
shell: tenant
golden_reference: compact
data_mode: server
screens:
  - module: Requisitions
    data_mode: server
  - module: PurchaseOrders
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
owner: procurement / control-tower
branch: feature/procurement-mvp-2
started: 2026-09-16
target: 2026-10-15
form_field_count: 16
---

# MOD-0141 — Requisition & Purchase Orders

> **Status guard.** `ready-for-dev` — DCP-010 `approved` (Ali, 2026-09-16) + bu pack `ready-for-dev` (Ali, 2026-09-16) → kod yetkili (CAP-001 §7). runtime_code_allowed bu modül için AÇIK. DCP-010 §8 sırasında **üçüncü** dilim (0140 done → 0145 done → **0141 aktif** → 0142 → 0143 → 0144).
> **Contract authority.** Entity alanları `docs/analysis/contracts/requisition-po.openapi.yaml`'dan türetilir; uydurma yasak (K12). Ürün kimliği (0290) ve tedarikçi (0140) consume edilir, yaratılmaz; bilinmeyen referans fail-closed (404 `UNKNOWN_REFERENCE`).
> **Revizyon 2 (2026-11-30, WP-PROC-COMMON-01 + WP-0141-APPROVAL-UPDATE-01) — dar revizyon; ONAYLANMADI.** Girdi: sahip kararları P-1, P-2, P-3, P-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3) ve M-1 (düzeltilmiş hâli §3), M-2, M-3, M-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-04.md` §2, §3); ölçüm `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` (§4.1; O-1, O-3…O-6); taslaklar `execution/domains/procurement/work-packs/WP-PROC-COMMON-01-uas-errors-datatable-host-tests.md` Bölüm 5 ve `execution/domains/procurement/work-packs/WP-0141-APPROVAL-UPDATE-01-requisition-approval-and-update.md` Bölüm 4 (R-A…R-E). **İki parça:** (A) ortak dar revizyon — `data_mode` + `screens`, Repo Scope ek yolları, UAS-001 kapıları, hata kodu çevirisi (7 dil) ve `SUPPLIER_NOT_TRANSACTABLE` tüketimi, gerçek ana makine testleri, liste sunucu modu (son ortak dilim, M-3); (B) modüle özel — **talep onayı ve reddi** (M-2: MOD-0023 gelene kadar modül içi basit Onayla / Reddet; gönderen kendi talebini onaylayamaz; reddedilen talep kapalı kalır) ve **talep / sipariş güncellemesinin ayrıntısı** (yalnız `Draft`, `If-Match`). **Değişen yerler:** künye; §3, §4 (Requisition `WorkflowInstanceId` satırı + yeni alan satırları), §5–§8, §10–§20; yeni bölümler `## 21. Audited Events`, `## Revizyon geçmişi`, `## Teslim dilimleri`. **Yerinde değişen ölçütler:** §16 madde 1 (onay yolu), madde 4 (para birimi), madde 6 (`PATCH`), madde 8 (doğrulayıcı). **Yeni adlar (CT önerisi; onaylayanın onayıyla bağlayıcı):** izin `procurement.requisitions.approve`; hata kodu `REQUISITION_SELF_APPROVAL_FORBIDDEN` (403); komutlar `ApproveRequisition`, `RejectRequisition`; sözleşme sürümü `requisition-po.openapi.yaml` 1.1.0 → 1.2.0 (yalnız eklemeli). Künyedeki `owner` ve `branch` satırları değiştirilmedi (gap planı Bölüm 8 madde 8 açık). Ölçüm tabanı: `origin/main` `2cea20b67` (2026-11-30); manifest için hat dalı `aa3ea53d3`. Build ve test koşulmadı.
> **Onay notu (Revizyon 2).** Bu revizyon **onaylanmadı**. Yazar: CT (`bestepullukcu-alt`). Onaylayan: Ali (`GMG-ERP`) — yazan ≠ onaylayan; risk HIGH (yeni izin, yeni uçlar, sözleşme sürümü, kiracı yüzeyi; CT-APR-01). Bu sürümün CT-APR-02 bağımsız incelemesi ve CT-APR-01 onay satırı main'de "onaylı" ölçülmeden DL-2…DL-8 kodu ve sözleşme dosyası başlamaz. Kod yetkisi yalnız ilgili iş paketinin dilimleriyle sınırlıdır (`WP-PROC-COMMON-01`: DL-2…DL-5; `WP-0141-APPROVAL-UPDATE-01`: DL-6…DL-8; eşleme `## Teslim dilimleri`). Yukarıdaki "Status guard" satırı ilk sürümün teslim edilmiş kapsamını (DL-1) anlatır; bu revizyonun eklediği dilimlere kod yetkisi vermez. Bu metin commit, push ya da dağıtım izni değildir.

## 1. Module Summary
Requisition (satın alma talebi) + Purchase Order SoR'u. Hedef kullanıcı: procurement operatörü (talep/PO oluşturan) + onaylayan. Akış: Requisition → (onay, MOD-0023) → PurchaseOrder → (onay) → GRN'e açık. PO, G2A golden flow'un **upstream belgesidir**: MOD-0142 GRN (`poId/poLineId`) ve MOD-0143 Invoice-Match bu belgeyi okur. MOD-0189 MRP requirement önerir ama PO SoR burada kalır. Stok TUTMAZ. Blueprint W-1, Procurement Suite / P2P, Min Integration Contract = PO-BUNDLE.

## 2. Ownership and Boundaries
- **In-scope:** requisition master + satırlar (itemId/skuId consume, quantity/uom/needBy), requisition lifecycle (Draft/Submitted/Approved/Rejected/Converted/Cancelled), purchase order master + satırlar (unitPrice/lineAmount), PO lifecycle (Draft/Approved/PartiallyReceived/Received/Closed/Cancelled), approval trail + PO lifecycle event'leri, submit/approve geçişleri.
- **Out-of-scope:** ürün/SKU kimliği (MOD-0290/MDM — consume, `itemId/skuId` uydurulmaz), tedarikçi kimliği/master (MOD-0140 — consume, `supplierId`), stok balance/ledger (MOD-0173/SCE — **shadow stock YASAK**), mal kabul/GRN (MOD-0142 — PO'yu okur), fatura 3-yönlü eşleştirme (MOD-0143), MRP requirement üretimi (MOD-0189 — öneri girer, SoR burada), AP/ödeme (Finance/Treasury).
- **Owned contract:** `REQUISITION-PO` (`requisition-po.openapi.yaml`, x-owner MOD-0141, x-min-contract PO-BUNDLE). Producer surface additive; PO downstream consumer slice'ı (`getPurchaseOrder` → `poId/poLineId/status`) **superset** korunur (daraltma yasak, K16).

## 3. Owned Objects
- **Entity:** `Requisition` (EntityBase) + `RequisitionLine` (embedded), `PurchaseOrder` (EntityBase) + `PoLine` (embedded).
- **Commands:** CreateRequisition, SubmitRequisition, (soft) DeleteRequisition, BulkDeleteRequisition, UpdateRequisition; CreatePurchaseOrder, ApprovePurchaseOrder, (soft) DeletePurchaseOrder, BulkDeletePurchaseOrder, UpdatePurchaseOrder.
- **Queries:** GetRequisitionList, GetRequisitionById; GetPurchaseOrderList, GetPurchaseOrderById.
- **DTOs:** `requisition-po.openapi.yaml` şemaları (Requisition, RequisitionUpsert, RequisitionLine, RequisitionStatus, PurchaseOrder, PurchaseOrderUpsert, PoLine, PoStatus, Decimal, Error).
- **API endpoints (server root `/api`):** `POST/GET /api/requisitions`, `GET /api/requisitions/{requisitionId}`, `POST /api/requisitions/{requisitionId}/submit`, `POST/GET /api/purchase-orders`, `GET /api/purchase-orders/{poId}`, `POST /api/purchase-orders/{poId}/approve`.
- **Frontend routes:** `/Procurement/Requisitions` ve `/Procurement/PurchaseOrders` (tenant shell).
- **Permissions:** `procurement.requisitions.{read|create|update|delete|bulk-delete|submit}`, `procurement.purchase-orders.{read|create|update|delete|bulk-delete|approve}`.
- **Revizyon 2 — komutlar:** + `ApproveRequisition`, `RejectRequisition` (yeni; DL-7; M-2). `UpdateRequisition` ve `UpdatePurchaseOrder` ilk sürümde adıyla vardır ama kodu yazılmamıştır (gap planı §4.1 madde 6); ayrıntıları Revizyon 2 ile §8, §12 ve §16'da yazıldı (DL-6). Kodda bugün olan sekiz komut: `CreateRequisition`, `SubmitRequisition`, `DeleteRequisition`, `BulkDeleteRequisition`, `CreatePurchaseOrder`, `ApprovePurchaseOrder`, `DeletePurchaseOrder`, `BulkDeletePurchaseOrder`.
- **Revizyon 2 — uçlar (yalnız ekleme):** `PATCH /api/requisitions/{requisitionId}`, `PATCH /api/purchase-orders/{poId}` (DL-6; `If-Match` zorunlu); `POST /api/requisitions/{requisitionId}/approve`, `POST /api/requisitions/{requisitionId}/reject` (DL-7; `Idempotency-Key` zorunlu; gövde `{ reason }` — redde zorunlu, onayda isteğe bağlı). Silme uçları kodda ve sözleşme 1.1.0'da `DELETE /api/requisitions/{requisitionId}` ve `DELETE /api/requisitions/bulk` olarak vardır (sipariş için aynı kalıp). Liste uçlarına DL-5 ile sunucu modu sorgu parametreleri eklenir.
- **Revizyon 2 — izinler:** + `procurement.requisitions.approve` — **yeni anahtar, CT önerisi** (PKS-001: küçük harf, noktalı, üç kesim; `approve` Tier 2 kapalı kümesindedir; onay ve red tek izindir, ayrı `reject` anahtarı açılmaz; `origin/main` ve hat dalında (`aa3ea53d3`) aynı anahtar yok — `git grep`, 0 satır). `procurement.requisitions.update` ve `procurement.purchase-orders.update` ilk sürümde yazılıdır; koda DL-6, manifeste DL-8 ile girer. `procurement.requisitions.submit` tek başına onaya yetmez.
- **Revizyon 2 — hata kodları:** yeni dönen kodlar `CONCURRENCY_CONFLICT` (409 — güncellemede eski sürüm; ad serviste ve SUPPLIER sözleşmesinde mevcuttur) ve `REQUISITION_SELF_APPROVAL_FORBIDDEN` (403 — **yeni ad, CT önerisi**; kalıp `COUNT_SELF_APPROVAL_FORBIDDEN` / `ESIGN_SELF_APPROVAL_FORBIDDEN`; `origin/main` ve hat dalında (`aa3ea53d3`) aynı ad yok — `git grep`, 0 satır). Tüketilen kod: `SUPPLIER_NOT_TRANSACTABLE` (422 — sipariş oluşturmada; kuralın sahibi MOD-0140 DL-6).

## 4. Entity Fields
### Requisition (+ RequisitionLine)
| Field | Type | Rules | Index |
|---|---|---|---|
| RequisitionId | string (public code) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| Status | enum(Draft/Submitted/Approved/Rejected/Converted/Cancelled) | required, default Draft | — |
| Lines[] | RequisitionLine | required, ≥1 satır | — |
| Line.ItemId | Guid (uuid) | required; **MOD-0290 consume**, uydurulmaz; fail-closed | — |
| Line.SkuId | Guid (uuid) | nullable; MOD-0290 consume | — |
| Line.Quantity | Decimal (string, `^-?\d+(\.\d+)?$`) | required; float YASAK; > 0 | — |
| Line.UomId | string | required | — |
| Line.NeedBy | date | nullable | — |
| Justification | string | nullable | — |
| WorkflowInstanceId | string | nullable. **Revizyon 2 (M-2; DL-7):** modül içi onayda **boş kalır** — sahte `WF-` kimliği üretilmez; MOD-0023 bağlanınca dolar (§20). İlk sürüm metni: "submit'te MOD-0023'ten atanır" | — |
| SubmittedBy / SubmittedAt | string / date-time | **Revizyon 2 (DL-7):** nullable; gönderimde sunucu yazar (çağıran kullanıcının kimliği, UTC an); yükte gelmez; dört göz kuralının kaynağıdır (§8) | — |
| DecidedBy / DecidedAt / DecisionReason | string / date-time / string | **Revizyon 2 (DL-7):** nullable; onay ya da redde sunucu yazar; yükte yalnız `reason` gelir (redde zorunlu) | — |
| Version | int | **Revizyon 2 (DL-6):** mevcut `EntityBase.Version` alanı; yanıtta isteğe bağlı `version` olarak döner — istemci `If-Match` için okur; her başarılı yazmada artar | — |
| TenantId, LegalEntityId | Guid | **server-resolved, payload'da YOK**; her sorguda filtre | Compound |
| Id, IsDeleted, DeletedAt, CreatedAt, UpdatedAt | (EntityBase/audit) | soft-delete zorunlu | — |

### PurchaseOrder (+ PoLine)
| Field | Type | Rules | Index |
|---|---|---|---|
| PoId | string (public code) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| SupplierId | string | required; **MOD-0140 SUPPLIER consume**; fail-closed 404 | index |
| RequisitionId | string | nullable; onaylı requisition referansı | index |
| Status | enum(Draft/Approved/PartiallyReceived/Received/Closed/Cancelled) | required, default Draft | — |
| Currency | string | required; **LE base currency** | — |
| Lines[] | PoLine | required, ≥1 satır | — |
| Line.PoLineId | string | server-assigned; **GRN 0142 `poLineId` ile eşleşir** | — |
| Line.ItemId | Guid (uuid) | required; MOD-0290 consume | — |
| Line.SkuId | Guid (uuid) | nullable; MOD-0290 consume | — |
| Line.Quantity | Decimal (string) | required; float YASAK; > 0 | — |
| Line.UomId | string | required | — |
| Line.UnitPrice | Decimal (string) | required; float YASAK; ≥ 0 | — |
| Line.LineAmount | Decimal (string) | **server-computed** (quantity × unitPrice); kullanıcı girmez | — |
| TotalAmount | Decimal (string) | **server-computed** (Σ lineAmount); kullanıcı girmez | — |
| SourceSystem / ExternalRef | string | nullable (DEC-INV-19 dış besleme) | — |
| WorkflowInstanceId | string | nullable; approve'da MOD-0023'ten atanır | — |
| Version | int | **Revizyon 2 (DL-6):** mevcut `EntityBase.Version` alanı; yanıtta isteğe bağlı `version` olarak döner — istemci `If-Match` için okur; her başarılı yazmada artar | — |
| TenantId, LegalEntityId | Guid | **server-resolved, payload'da YOK**; her sorguda filtre | Compound |
| Id, IsDeleted, DeletedAt, CreatedAt, UpdatedAt | (EntityBase/audit) | soft-delete zorunlu | — |

> `form_field_count: 16` = Requisition formu **6** (Justification + satır: ItemId/SkuId/Quantity/UomId/NeedBy) + PurchaseOrder formu **10** (SupplierId/RequisitionId/Currency/SourceSystem/ExternalRef + satır: ItemId/SkuId/Quantity/UomId/UnitPrice). PO formu tek başına 10 > 8 → `golden_reference: compact`. LineAmount/TotalAmount server-computed, sayılmaz.
>
> `ASSUMPTION-P2P-0141-01:` Contract `requisitionId/poId` alanlarını `string` olarak verir ama public kod üretim kuralını (ör. `REQ-####`/`PO-####`) tanımlamaz; MOD-0140 `SupplierId` deseniyle uyumlu server-assigned tenant+LE-unique public code varsayılır (additive, contract-bozan değil).
> `ASSUMPTION-P2P-0141-02:` Contract yalnız POST/GET + submit/approve tanımlar; `update`/`delete`/`bulk-delete` permission'ları verilen yetki setinden gelir. Standart DataTable CRUD (`PATCH /api/{res}/{id}`, soft-delete `DELETE`, bulk-delete) golden reference compact + MOD-0140 deseniyle **additive** eklenir; contract freeze kapısında owner+consumer review'a additive-safe olarak sunulur.
> `ASSUMPTION-P2P-0141-03:` `Idempotency-Key` create/submit/approve akışlarında zorunlu header (contract `IdempotencyKey` parametresi); update optimistic concurrency `If-Match`/rowVersion ile yönetilir (contract 409 `StateConflict` ile uyumlu).
> **Revizyon 2:** ASSUMPTION-P2P-0141-02'nin `PATCH` kısmı ve -03'ün `If-Match` kısmı §8, §12 ve §16'da somutlaştı (DL-6). `form_field_count` değişmedi: onay / red gerekçesi Details sayfasındaki eylem alanıdır, create / edit formunun alanı değildir.

## 5. Repo Scope
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Requisition/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/PurchaseOrder/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Domain/**` (Requisition, RequisitionLine, PurchaseOrder, PoLine entities)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/**` (repositories, Mongo index config)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/RequisitionsController.cs`, `PurchaseOrdersController.cs`
- `frontend/Diten.Web/Views/Procurement/Requisitions/**` + `Views/Procurement/PurchaseOrders/**`
- `frontend/Diten.Web/wwwroot/assets/js/Procurement/Requisitions/**` + `.../PurchaseOrders/**`
- `frontend/Diten.Web/Resources/Views/Procurement/Requisitions/**` + `.../PurchaseOrders/**`
- **Revizyon 2 — ek yollar (yalnız DL-2…DL-8; dilim eşlemesi `## Teslim dilimleri`):**
- `frontend/Diten.Web/Controllers/RequisitionsController.cs`, `frontend/Diten.Web/Controllers/PurchaseOrdersController.cs` (Web denetleyicileri: hata kodu eşlemesi DL-2; yönlendirmenin kaldırılması ve "kayıt bulunamadı" yüzeyi DL-3; Edit POST'un gerçek kaydetmesi ve onay / red eylemleri DL-8)
- `frontend/Diten.Web/Models/Procurement/Requisitions/**`, `frontend/Diten.Web/Models/Procurement/PurchaseOrders/**`
- `frontend/Diten.Web.Tests/Procurement/**` — beş paketin ortak klasörü; bu paket yalnız Requisitions ve PurchaseOrders ekranlarının test dosyalarını ve ortak erişim reddi test dosyasındaki (öneri adı `ProcurementAccessDeniedTests.cs`) bu iki ekranın satırlarını yazar; mevcut `InvoiceMatchErrorL10nTests.cs` değişmez
- `frontend/Diten.Web/tests/**` — yalnız bu iki ekranın yeni vitest dosyaları; mevcut ortak test dosyaları değişmez
- `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/RequisitionPo/**`; ortak `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/TestInfrastructure/**` yalnız ekleme (mevcut üyeler değişmez; MOD-0140…0145 ortak kullanır)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/RequisitionPurchaseOrdersManifestProvider.cs` — dosya bugün yalnız hat dalında (`aa3ea53d3`), `origin/main`'de yok (gap planı O-8); main'e girdikten sonra ve yalnız DL-3 / DL-8'de yazılır
- `docs/analysis/contracts/requisition-po.openapi.yaml` — sahip olunan sözleşme (§2); **yazılabilir, yalnız eklemeli** (DL-5, DL-6, DL-7): önceki sürüme karşı silinen / değişen yol, işlem, parametre, alan, enum değeri, `required` ya da yanıt kodu olmaz
- `tests/architecture/audit-ledger/Diten.ProcurementService.md` — yalnız "Ölçüm notları" metni (işaretli komut listesi); `## Bilinen borç` listesine satır **eklenmez** (DL-6, DL-7; iş paketinde yoktu — CT eki, §21)
- Denetim için gereken işlem (transaction) desteği `Persistence/**` içindedir (yukarıda sayılı). Servis geneli kayıt (`Program.cs`, `AddCentralAudit`) MOD-0140 DL-3 ile yapılmıştır; bu paket onu değiştirmez

## 6. Protected Paths
- `.antigravity/**`
- `services/Diten.SupplyChainService/**`, `services/Diten.MdmService/**` ve diğer domain servisleri
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent owned — ayrı task)
- `frontend/Diten.Web/Views/Archive/**`, `Views/Shared/_Layout.cshtml`
- `docs/analysis/contracts/inventory-bundle.openapi.yaml`, `product-master-bundle.openapi.yaml`, `location.openapi.yaml`, `supplier.openapi.yaml` (CONSUMED referans — redefine YASAK)
- **Revizyon 2:** ortak Web dosyaları — `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js`, `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js`, `frontend/Diten.Web/Views/Shared/**` (`_AccessDenied`, `_TableSkeleton`, `_PermissionBootstrap` kullanılır, yazılmaz), `frontend/Diten.Web/Resources/SharedResource.*.resx` ve Governance rol köprüsü (`Views/Governance/RoleAssignments/**`, `wwwroot/assets/js/Governance/RoleAssignments/**`). Bunlardan birinde değişiklik gerekirse dokunmadan önce sorulur (XMC-001)
- **Revizyon 2:** öteki satın alma modüllerinin dosyaları (MOD-0140, MOD-0142, MOD-0143, MOD-0144, MOD-0145 görünümleri, betikleri, RESX'leri, handler'ları ve testleri). `CreatePurchaseOrderHandler` içindeki tedarikçi red kontrolü MOD-0140 DL-6'nın işidir; bu paketin dilimleri o kontrolü yazmaz ve değiştirmez. MOD-0140'ın denetim koruma testi (`Features/Supplier` kapsamlı) genişletilecekse önce sorulur (XMC-001)

## 7. Dependencies
- **Backbone:** JWT/RBAC (MOD-0018), Audit (MOD-0021), Workflow/Approvals (MOD-0023, requisition submit + PO approve), Reference Data (MOD-0048, UoM/currency), Notification (MOD-0027), Event Bus (MOD-0035, PO lifecycle event).
- **Consumed contracts (frozen — redefine YASAK):** PRODUCT-MASTER (`itemId/skuId` — MOD-0290/MDM; kimlik uydurulmaz), SUPPLIER (`supplierId` — MOD-0140; bilinmeyen → fail-closed 404). Bilinmeyen referans `UNKNOWN_REFERENCE` ile reddedilir, uydurma yok.
- **Downstream consumers:** MOD-0142 GRN (PO'yu `poId/poLineId` ile okur — G2A upstream), MOD-0143 Invoice-Match (3-way match PO'yu okur), MOD-0189 MRP (requirement önerir; PO SoR burada kalır).
- **Revizyon 2 — onay bağımlılığı (M-2):** talep onayı MOD-0023'e **bağlı değildir**; modül içinde çalışır. MOD-0023 bağı (şablon + atama kuralı; sahibi Ali) takip işidir (§20). Sipariş onayı (`ApprovePurchaseOrder`) bugünkü hâliyle kalır.
- **Revizyon 2 — denetim altyapısı:** BL-501 ortak iletici serviste kayıtlıdır (`AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)`; defterde kabul edilmiş iz `procurement-merkezi-iletim`, yol `b` — MOD-0140 DL-3, `origin/main`). Yeni dört komut bu yola bağlanır (§21); bayrak servis geneli olduğu için işaretli komut kaydını iş verisiyle aynı Mongo işleminde enlist etmek zorundadır.
- **Revizyon 2 — sıra bağımlılıkları:** `SUPPLIER_NOT_TRANSACTABLE` metni için MOD-0140'ın red kuralı revizyonunun onay satırı main'de (DL-2); manifest satırları için beş manifest dosyası `origin/main`'de (DL-8); aynı dosyaya aynı anda iki dal açılmaz (`WP-0140-DL6` → `CreatePurchaseOrderHandler.cs`; `WP-PROC-COMMON-01` → Web denetleyicileri ve Edit / Details sayfaları; `WP-PROC-PM-01` → formlar).

## 8. Runtime Constraints
- Gateway port **5065**; frontend yalnız Gateway (5000) üzerinden çağırır.
- **Tenant + Legal-Entity izolasyonu her sorguda** (server-resolved; cross-LE fail-closed → 404).
- Soft delete (`IsDeleted`/`DeletedAt`).
- Idempotent create/submit/approve (`Idempotency-Key`); update optimistic concurrency (`If-Match`/rowVersion) → 409.
- Para/decimal: parasal alanlar `Decimal` (string, `^-?\d+(\.\d+)?$`), **float YASAK**; para birimi LE base currency.
- **No shadow stock:** bu modül hiçbir stok balance/ledger tutmaz; envanter yalnız MOD-0142 GRN üzerinden MOD-0173'e post edilir.
- Mongo V3 GUID subtype-4.
- **Revizyon 2 — güncelleme (DL-6; P-3):** yalnız `Draft` talep ve `Draft` sipariş güncellenir; başka her durumda 409 `INVALID_STATE`, kayıt değişmez. `If-Match` başlığı kaydın `version` değerini taşır ve **zorunludur**: eksikse ya da tamsayı değilse 422 `VALIDATION_FAILED`; kayıttaki sürümden farklıysa 409 `CONCURRENCY_CONFLICT`. Yazma depoda sürüm koşuluyla yapılır; yarışı kaybeden istek de 409 `CONCURRENCY_CONFLICT` alır — sessiz üzerine yazma yok. Başarılı güncelleme `version`'ı artırır ve yanıtta yeni değeri döner. Gövde tam değiştirmedir: talepte `lines`, `justification`; siparişte `lines`, `currency`, `sourceSystem`, `externalRef`. Siparişte `supplierId` ve `requisitionId` **değiştirilemez**: gövdede kayıttakinden farklı bir değer gelirse 422 `VALIDATION_FAILED`, kayıt değişmez (CT önerisi: sessizce yok sayılmaz); değişecekse taslak silinir, yenisi açılır — tedarikçi uygunluk kuralı yalnız oluşturmada kalır (MOD-0140 DL-6). Doğrulama oluşturmayla aynıdır; tutarlar (`lineAmount`, `totalAmount`) sunucuda yeniden hesaplanır. Güncelleme durum değiştirmez ve `Idempotency-Key` almaz (tekrar koruması sürümdür).
- **Revizyon 2 — talep onayı ve reddi (DL-7; P-3, M-2):** MOD-0023 gelene kadar onay modül içindedir: `procurement.requisitions.approve` izni olan kullanıcı `Submitted` talebi onaylar (`Approved`) ya da reddeder (`Rejected`). Geçişler: `Draft → Submitted` (mevcut) → `Approved` ya da `Rejected`; başka durumdaki talebe karar 409 `INVALID_STATE`. `Idempotency-Key` zorunludur; aynı anahtar ve aynı eylemle tekrar mevcut durumu döner — ikinci geçiş ve ikinci denetim kaydı yazılmaz. Eşzamanlı iki karardan yalnız biri yazılır (sürüm koşullu yazma); kaybeden 409 `INVALID_STATE` alır. Karar izi kayıtta kalır (`DecidedBy`, `DecidedAt`, `DecisionReason`); `WorkflowInstanceId` boştur. Gönderim (`SubmitRequisition`) artık `SubmittedBy` / `SubmittedAt` yazar ve sahte `WF-` kimliği üretmez.
- **Revizyon 2 — dört göz (M-2):** talebi gönderen kullanıcı (`SubmittedBy`) kendi talebini onaylayamaz ve reddedemez → 403 `REQUISITION_SELF_APPROVAL_FORBIDDEN`, kayıt değişmez. Kural ayarla kapatılamaz ve her aktör için geçerlidir (CT önerisi; emsal `COUNT_SELF_APPROVAL_FORBIDDEN`). Denetim her çağrıda yapılır: aynı anahtarla tekrar da bu denetimden geçer.
- **Revizyon 2 — hata önceliği, onay / red (CT önerisi):** (1) izin yok → 403; (2) gövde geçersiz (redde `reason` boş) → 422 `VALIDATION_FAILED`; (3) kayıt yok, silinmiş, başka şirketin ya da başka kiracının → 404 `NOT_FOUND`; (4) çağıran = `SubmittedBy` → 403 `REQUISITION_SELF_APPROVAL_FORBIDDEN`; (5) aynı anahtar + aynı eylem → mevcut durum; (6) durum `Submitted` değil → 409 `INVALID_STATE`.
- **Revizyon 2 — DL-7 öncesi gönderilmiş talep (CT önerisi; karar açık, §20):** `SubmittedBy` alanı boş olan `Submitted` talepte dört göz kuralı ölçülemez; karar 409 `INVALID_STATE` ile reddedilir, kayıt değişmez. Ortamlarda böyle kayıt olup olmadığı DL-7 başında ölçülür.
- **Revizyon 2 — reddedilen talep kapalıdır (M-2):** `Rejected` son durumdur — güncellenemez, yeniden gönderilemez, silinemez (silme yalnız `Draft`: mevcut kural), sipariş kaynağı olamaz (422, mevcut kural); kullanıcı yeni talep açar. `Approved` talep de güncellenemez ve silinemez; sipariş kaynağı olur.
- **Revizyon 2 — tedarikçi red kodu (tüketim; M-1 düzeltmesi):** MOD-0140 DL-6 birleştikten sonra `POST /api/purchase-orders`, çağıran şirketle ilişkisi `Active` olmayan tedarikçi için **422 `SUPPLIER_NOT_TRANSACTABLE`** döner; kayıt yazılmaz. Kuralın sahibi ve sırası MOD-0140 §8'dedir. Bu paket kodu yalnız **tüketir**: ekranda 7 dilde metin (DL-2) ve sözleşme açıklaması (bu paketin sözleşmeyi yazan ilk dilimiyle). Güncelleme (`PATCH`) tedarikçiyi yeniden doğrulamaz — `supplierId` değişmez.
- **Revizyon 2 — liste (DL-5):** talep ve sipariş listeleri sunucu modundadır (`data_mode: server`); liste uçları sayfalama, arama ve sıralamayı sunucuda yapar, sayım kiracı + şirket süzgeçlidir (§16).
- **Revizyon 2 — bilinen sınırlar (bu revizyon yazmaz; kabul kaydında adıyla):** `Converted` ve `Cancelled` durumlarını yazan kod yoktur (aynı onaylı talepten birden çok sipariş açılabilir); sipariş para biriminin şirketin taban para birimine eşitliği denetlenmez (kaynağı MDM'dir; M-4 ile aynı yol — MDM bağlantısı gelince); sipariş onayı tek adımlı modül içi onaydır ve bugün sahte `WF-` kimliği üretir (gap planı O-3); GRN sipariş durumunu güncellemez (§20).

## 9. Layout & Shell Contract
- `shell: tenant` → tüm `Views/Procurement/Requisitions/*.cshtml` ve `Views/Procurement/PurchaseOrders/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` **AÇIKÇA**.
- View klasörleri: `Views/Procurement/Requisitions/`, `Views/Procurement/PurchaseOrders/` · Frontend route'ları: `/Procurement/Requisitions`, `/Procurement/PurchaseOrders`.

## 10. Backend File Convention
Golden Reference **Compact** birebir; her entity kendi feature klasöründe: `Features/Requisition/` ve `Features/PurchaseOrder/` altında Commands/, Queries/, Handlers/CommandHandlers/, Handlers/QueryHandlers/, Validators/, `RequisitionModels.cs` / `PurchaseOrderModels.cs`. Naming: Command/Query record; Handler/Validator class **suffix YOK** (`CreateRequisitionHandler`, `CreatePurchaseOrderValidator`, `ApprovePurchaseOrderHandler`, `SubmitRequisitionHandler`).

**Revizyon 2 — yeni dosyalar (aynı kural: Command / Query `record`; Handler / Validator adında `Command` soneki yok):** `Features/Requisition/Commands/{UpdateRequisition,ApproveRequisition,RejectRequisition}Command.cs`, `Features/Requisition/Handlers/CommandHandlers/{UpdateRequisition,ApproveRequisition,RejectRequisition}Handler.cs`, `Features/Requisition/Validators/{UpdateRequisition,RejectRequisition}Validator.cs`; `Features/PurchaseOrder/Commands/UpdatePurchaseOrderCommand.cs`, `Features/PurchaseOrder/Handlers/CommandHandlers/UpdatePurchaseOrderHandler.cs`, `Features/PurchaseOrder/Validators/UpdatePurchaseOrderValidator.cs`. DTO eklemeleri mevcut `RequisitionModels.cs` / `PurchaseOrderModels.cs` dosyalarına yapılır. Yeni dört komut `ICentralAuditDeclaration` taşır (§21).

## 11. Frontend File Contract
Compact seti — **her iki modül için ayrı**: `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml` (`data-dt-standard="v2"`), `_IndexL10n.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `_Form.cshtml`, `{Module}Index.cs` + `index.js` + `index.l10n.js`. **YASAK:** `_CreateEditOffcanvas`, `_DetailsQuickView` (compact). L10n: tenant modülü → **7 dil** (en, tr, fr, es, zh, ar, ru).
- **Revizyon 2 (DL-2):** servis hata kodu kullanıcıya ham gösterilmez. Kod → RESX anahtarı eşlemesi Web denetleyicilerinde (`InvoiceMatchController` deseni: eşleme sözlüğü + genel hata metnine düşüş) ve `details.js` / `index.js` hata yollarında yapılır; metinler her ekranın kendi RESX klasöründeki yedi dosyadan gelir.
- **Revizyon 2 (DL-3):** `Create.cshtml`, `Edit.cshtml` ve `Details.cshtml` de izin kapısı taşır (`@inject Diten.Web.Services.IPermissionSnapshot Perms`; izin yoksa yalnız `<partial name="_AccessDenied" … />` + `return;` — emsal `Views/Manufacturing/Boms/{Create,Edit,Details}.cshtml`). Liste ve Details düğmeleri izne göre çizilir. Edit sayfaları DL-8'e kadar kaydetmez; o güne kadar listedeki "Düzenle" satır eylemi **gizlenir** (M-3).
- **Revizyon 2 (DL-5):** iki `_DataTable.cshtml` `data-dt-data-mode="server"` beyan eder ve ortak `<partial name="_TableSkeleton" />` parçasını kullanır; iki `index.js` `DitenDataTable.createList({ dataMode: 'server', … })` ile kurulur (sayfa `serverSide`, `ajax.data`, `ext.search` yazmaz); dışa aktarma sunucu modundadır (BL-452). Kural: `.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi".
- **Revizyon 2 (DL-8):** Edit sayfaları taslağı gerçekten kaydeder (form `version` değerini taşır, kayıt `If-Match` ile gider); taslak olmayan kayıtta "Düzenle" eylemi çizilmez ve Edit adresi salt okunur açıklama gösterir. Talep Details sayfasına "Onayla" ve "Reddet" (gerekçe alanı) eylemleri eklenir; yalnız `Submitted` talepte ve `procurement.requisitions.approve` izni olana çizilir. Yeni offcanvas / quick-view dosyası açılmaz (Compact kuralı). Metinler 7 dil.

## 12. Validation Rules
| Field | Required | Rule | DB | Pre-check |
|---|---|---|---|---|
| Requisition.Lines | Evet | ≥1 satır | — | — |
| Line.ItemId | Evet | uuid; MOD-0290'da mevcut | — | ValidateItemsAsync (consume) |
| Line.Quantity | Evet | Decimal regex; > 0; float YASAK | — | — |
| Line.UomId | Evet | reference-data (MOD-0048) | — | — |
| PO.SupplierId | Evet | MOD-0140'da mevcut aktif supplier | index | ValidateSupplierAsync (consume, fail-closed) |
| PO.Currency | Evet | LE base currency | — | — |
| PoLine.UnitPrice | Evet | Decimal regex; ≥ 0; float YASAK | — | — |
| Requisition.submit | — | Status=Draft; ≥1 satır; geçerli geçiş | — | — |
| PO.approve | — | Status=Draft→Approved; geçersiz geçiş 409 | — | — |
| **Revizyon 2 (DL-6)** Requisition.update | — | Status=Draft (aksi 409); `If-Match` zorunlu ve kayıttaki `version`'a eşit; gövde doğrulaması oluşturmayla aynı (≥1 satır, miktar > 0, ondalık metin, ürün fail-closed) | sürüm koşullu yazma | — |
| **Revizyon 2 (DL-6)** PO.update | — | Status=Draft (aksi 409); `If-Match`; doğrulama oluşturmayla aynı (≥1 satır, miktar > 0, birim fiyat ≥ 0, para birimi dolu); `supplierId` / `requisitionId` kayıttakiyle aynı (aksi 422); tutarlar yeniden hesaplanır | sürüm koşullu yazma | — |
| **Revizyon 2 (DL-7)** Requisition.approve | — | Status=Submitted (aksi 409); çağıran ≠ `SubmittedBy` (aksi 403); `Idempotency-Key` zorunlu; `reason` isteğe bağlı | sürüm koşullu yazma | — |
| **Revizyon 2 (DL-7)** Requisition.reject | — | approve ile aynı + `reason` zorunlu (trim sonrası boş değil; en çok 1000 karakter — CT önerisi); aksi 422 | sürüm koşullu yazma | — |

## 13. Failure Path to Verify
- **Unknown supplier/item** (0140/0290'da yok) → 404 `UNKNOWN_REFERENCE` + kayıt yok + uydurma yok (fail-closed).
- **Empty lines / missing quantity** → 422 `VALIDATION_FAILED` + validator mesajı + save engellenir.
- **Invalid state transition** (onaylı PO tekrar approve, onaya gitmiş requisition tekrar submit) → 409 `INVALID_STATE`.
- **Concurrency conflict** (stale update) → 409 + "kayıt değişti, yeniden yükle" + sessiz overwrite YOK.
- **Unauthorized actor** (izin yok) → 403 + action disabled/permission-denied (UAS-001: iskelet çizilmez, yönlendirme yok).
- **Cross-tenant/LE erişim** → 404 (sızıntı yok).
- **Revizyon 2 — güncelleme (DL-6):** taslak olmayan kayda `PATCH` → 409 `INVALID_STATE`; eski sürümle `PATCH` → 409 `CONCURRENCY_CONFLICT` + kayıt değişmez + ekranda "kayıt değişti, yeniden yükleyin" (7 dil); `If-Match` yok → 422; siparişte farklı `supplierId` / `requisitionId` → 422; `update` izni yok → 403; başka şirketin / kiracının ya da silinmiş kayıt → 404.
- **Revizyon 2 — karar (DL-7):** `Draft`, `Approved` ya da `Rejected` talebe karar → 409 `INVALID_STATE`; gerekçesiz red → 422 `VALIDATION_FAILED`; gönderenin kendi talebi → 403 `REQUISITION_SELF_APPROVAL_FORBIDDEN`; `approve` izni yok (yalnız `submit` izni olan dahil) → 403; başka şirketin / kiracının ya da silinmiş talep → 404. Her red yolunda kayıt değişmez ve denetim kaydı yazılmaz.
- **Revizyon 2 — reddedilen talep (DL-7):** `Rejected` talebe `PATCH`, `submit` ya da silme → 409 `INVALID_STATE`; reddedilmiş ya da onaylanmamış talepten sipariş → 422 `VALIDATION_FAILED` (mevcut `Create_with_non_approved_requisition_is_422`).
- **Revizyon 2 — işleme kapalı tedarikçi (DL-2; MOD-0140 DL-6):** ilişkisi `Active` olmayan tedarikçiyle sipariş oluşturma → 422 `SUPPLIER_NOT_TRANSACTABLE` + kayıt yok; Create formu kodu ham göstermez, 7 dilde ne yapılacağını söyleyen metin gösterir ("tedarikçi bu şirkette işleme kapalı; tedarikçi kaydındaki durumu kontrol edin" anlamında).
- **Revizyon 2 — yetkisiz sayfa (DL-3; UAS-001):** sayfa iznini (§14) taşımayan oturumlu kullanıcı `/Requisitions`, `/Requisitions/Create`, `/Requisitions/Edit/{id}`, `/Requisitions/Details/{id}` ya da `/PurchaseOrders` altındaki aynı dört adresi açarsa (adresler koddaki Web rotalarıdır — §19) → kabuk içinde **yalnız** erişim reddi açıklaması; başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır.
- **Revizyon 2 — okunamayan kayıt (DL-3):** kayıt yok, silinmiş, başka şirketin ya da başka kiracının → Edit / Details listeye **yönlendirmez**; aynı adreste, kabuk içinde "kayıt bulunamadı" açıklaması (HTTP 404). İzni olmayan kullanıcı aynı adreste erişim reddi görür: "yetki yok" ile "kayıt yok" ayırt edilir, kaydın varlığı sızmaz.
- **Revizyon 2 — ham hata kodu (DL-2):** servis `errors` dizisi, istisna iletisi ya da kod (`UNKNOWN_REFERENCE`, `INVALID_STATE`, …) ekrana çıkmaz; eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; 403 yanıtı erişim reddi metnidir.
- **Revizyon 2 — kiracılar arası erişim (DL-4):** kiracı A'nın talebi ya da siparişi kiracı B kullanıcısıyla okuma, liste, gönderme, onay ve silmede → 404 / listede yok — gerçek ana makine ve gerçek Mongo ile ölçülür (ilk sürümde yalnız şirketler arası durum sahte depoda ölçülüyordu).

## 14. Authorization Convention
- Policy: `[Authorize]` (tenant actor).
- Permission format (PKS-001, lowercase-dotted, ≥3 segment): `procurement.requisitions.{action}`, `procurement.purchase-orders.{action}`.
- Actions: read, create, update, delete, bulk-delete + `submit` (requisitions) / `approve` (purchase-orders).
- Actor: tenant_user (procurement rolü); server-side `[HasPermission]` zorunlu.
- **Revizyon 2 — eylemler:** requisitions için + `approve` (DL-7; yeni anahtar `procurement.requisitions.approve`, CT önerisi — §3). Uç → izin: `PATCH /api/requisitions/{requisitionId}` → `procurement.requisitions.update`; `PATCH /api/purchase-orders/{poId}` → `procurement.purchase-orders.update`; `POST /api/requisitions/{requisitionId}/approve` ve `…/reject` → `procurement.requisitions.approve`. Her yeni uç `[HasPermission]` taşır; kiracı + şirket süzgeci her sorguda uygulanır.
- **Revizyon 2 — izin tek başına yetmez:** `approve` izni olan kullanıcı kendi gönderdiği talepte 403 `REQUISITION_SELF_APPROVAL_FORBIDDEN` alır (dört göz, §8).
- **Revizyon 2 (DL-3, DL-8) — sayfa ve düğme izinleri (görüntüleme kararı; yetkinin tek kaynağı servis `[HasPermission]` olarak kalır, UAS-001 §4):** iki ekranda liste ve Details sayfası kendi `read` izni; Create sayfası `create`; Edit sayfası DL-8'e kadar `read`, DL-8 ile `update`. Düğmeler: Yeni → `create`; Sil → `delete`; Toplu sil → `bulk-delete`; talep Details "Gönder" → `procurement.requisitions.submit`; talep Details "Onayla" / "Reddet" → `procurement.requisitions.approve` (DL-8); sipariş Details "Onayla" → `procurement.purchase-orders.approve`; "Düzenle" → ilgili `update` izni ve yalnız `Draft` kayıtta (DL-8).
- **Revizyon 2 (DL-8) — manifest ve rol ekranı:** manifestte Edit sayfaları `update` ister; `APPROVE` / `REJECT` eylem satırları `procurement.requisitions.approve` taşır. Rol ekranı köprüsünde `approve` ve `update` fiilleri mevcuttur (`Views/Governance/RoleAssignments/_IndexL10n.cshtml`, `origin/main`) — yeni fiil gerekmez; köprü dosyalarına dokunulmaz. Yeni iznin hangi role verileceği bu revizyonda yazılmadı (açık, §20).

## 15. Gateway / API Routing Decision
- Karar: Gateway değişikliği **gerekli** (`/api/requisitions` + `/api/purchase-orders` → 5065). `ocelot.json` protected; bu pack yazmaz — explicit Upstream/Downstream (submit/approve alt-path'leri + OPTIONS dahil) içeren **integration-agent task**'ı olarak ayrı yürütülür.
- **Revizyon 2 (ölçüm, `origin/main` `2cea20b67`):** `ocelot.json` `/api/requisitions`, `/api/requisitions/{everything}`, `/api/purchase-orders` ve `/api/purchase-orders/{everything}` rotalarını GET / POST / PUT / PATCH / OPTIONS / DELETE ile 5065'e taşır; yeni `PATCH` uçları ile `approve` / `reject` alt yolları ve liste parametreleri yeni rota gerektirmez. Dilim başında yeniden ölçülür; rota eksikse integration-agent işi açılır, bu paket `ocelot.json` yazmaz. Tarayıcı betiği servis portunu (5065) çağırmaz.

## 16. Acceptance Criteria
- [ ] `POST /api/requisitions` idempotent create → 201; `GET` list/by-id tenant+LE filtreli; `POST /submit` → onaya gönderir (MOD-0023 workflowInstanceId). **(Revizyon 2, M-2):** gönderim modül içi onaya gider — `Draft → Submitted`, `SubmittedBy` / `SubmittedAt` yazılır, `workflowInstanceId` boş kalır; "MOD-0023 workflowInstanceId" ifadesi MOD-0023 bağı gelene kadar ölçülmez (§20). Onay sonucunun ölçütleri aşağıdaki DL-7 maddeleridir.
- [ ] `POST /api/purchase-orders` idempotent create → 201; unknown supplier/item → 404 `UNKNOWN_REFERENCE` (fail-closed, uydurma yok).
- [ ] `POST /api/purchase-orders/{poId}/approve` → Draft→Approved; geçersiz geçiş 409 `INVALID_STATE`.
- [ ] `totalAmount`/`lineAmount` server-computed (Decimal-string); float yok; currency = LE base currency. **(Revizyon 2):** taban para birimine eşitlik MDM bağlantısı gelene kadar ölçülmez (bilinen sınır, §8); para birimi boşsa 422 kuralı geçerlidir.
- [ ] **G2A golden flow'daki rol:** approve edilmiş PO, MOD-0142 GRN ve MOD-0143 Invoice-Match'in `poId/poLineId` ile okuduğu **upstream belgedir** (PO → GRN → 0173 posting → invoice 3-way match); consumer slice şekli değişmeden yanıt verir.
- [ ] `PATCH` optimistic concurrency → stale update 409; soft-delete + bulk-delete tenant+LE filtreli. **(Revizyon 2):** `PATCH` kısmının ölçülebilir hâli aşağıdaki DL-6 maddeleridir.
- [ ] Tenant+LE izolasyon: cross-LE 404; unauthorized 403 (UAS-001).
- [ ] Tüm `Views/Procurement/{Requisitions,PurchaseOrders}/*.cshtml` → `Layout = "_LayoutTenantShell"` açık; `verify_datatable_page.py --area Procurement --module Requisitions --reference compact` ve `--module PurchaseOrders` PASS. **(Revizyon 2, M-3):** doğrulayıcı çıkışı DL-5 sonunda ölçülür; ortak `personalization-client.js` kaynaklı satır **bilinen sapma (ortak dosya)** olarak kaydedilir ve bu maddenin dışındadır — ayrıntı aşağıdaki DL-5 maddeleri.
- [ ] RESX 7-dil parite PASS (her iki modül).
- [ ] **(DL-2; Revizyon 2; WP-PROC-COMMON-01 AC-B1)** Requisitions ve PurchaseOrders ekranlarında (form gönderimi, Details eylemleri, listede silme ve toplu silme) servis hata kodu kullanıcıya **ham gösterilmez**; servisin bu ekranlar için döndürdüğü her kod — ölçüm: `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_REFERENCE`, `VALIDATION_FAILED` — ilgili ekranın RESX klasöründe 7 dilde (en, tr, fr, es, zh, ar, ru) bir anahtara eşlenir. Dilim başında servis yeniden ölçülür; o gün dönen her kod eşlenir. DL-6 ve DL-7'nin getirdiği kodlar (`CONCURRENCY_CONFLICT`, `REQUISITION_SELF_APPROVAL_FORBIDDEN`) kendi dilimlerinin Web işinde (DL-8) aynı kuralla eşlenir.
- [ ] **(DL-2; Revizyon 2; AC-B2)** `SUPPLIER_NOT_TRANSACTABLE` (422) sipariş oluşturma formunda 7 dilde, ne yapılacağını söyleyen metinle gösterilir; kod ekrana çıkmaz; kayıt oluşmaz; aynı form ilişkisi `Active` olan tedarikçiyle başarılıdır.
- [ ] **(DL-2; Revizyon 2; AC-B3)** Eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; istisna iletisi ve kod ekrana çıkmaz; 403 yanıtı erişim reddi metnidir. `details.js` ve `index.js` hata yolları `errs.join` ile ham metin birleştirmez.
- [ ] **(DL-2; Revizyon 2; AC-B4)** Her hata anahtarı yedi RESX dosyasında vardır ve İngilizce dışındaki altı dilde değeri İngilizcesinden farklıdır (koruma testi; iki ekran).
- [ ] **(DL-3; Revizyon 2; AC-A1)** İki ekranın Create, Edit ve Details sayfaları, §14'teki sayfa iznini taşımayan oturumlu kullanıcıya kabuk içinde **yalnız** `_AccessDenied` çizer: başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır. Liste sayfalarının bugünkü kapısı korunur.
- [ ] **(DL-3; Revizyon 2; AC-A2)** Okunamayan kayıt (yok, silinmiş, başka şirketin, başka kiracının) için Edit / Details listeye yönlendirmez; aynı adreste "kayıt bulunamadı" açıklaması çizer (HTTP 404). İzinsiz kullanıcıya önce erişim reddi uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A3)** İzni olmayan eylemin düğmesi çizilmez: Yeni, Sil, Toplu sil, talep Details "Gönder", sipariş Details "Onayla" — her biri §14'teki izniyle.
- [ ] **(DL-3; Revizyon 2; M-3)** DL-8 birleşene kadar iki listede "Düzenle" satır eylemi çizilmez (Edit sayfaları kaydetmez). Edit sayfası adresle açılırsa sayfa izni kapısı ve "kayıt bulunamadı" kuralı uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A4)** Servis `[HasPermission]` denetimi değişmez ve tek yetki kaynağıdır: görünüm kapısı kaldırılsa da servis 403 döner.
- [ ] **(DL-3; Revizyon 2; AC-A5)** Erişim reddi ve "kayıt bulunamadı" metinleri 7 dilde RESX'ten gelir; ekranda `403`, `Forbidden`, `Permission denied` geçmez.
- [ ] **(DL-4; Revizyon 2; AC-D1)** Modülün her HTTP ucu (iki kaynakta liste, tekil okuma, oluşturma, silme, toplu silme; `POST /api/requisitions/{requisitionId}/submit`; `POST /api/purchase-orders/{poId}/approve`) için: gereken izin olmadan istek **403**, izinle başarı — gerçek ana makine (`ProcurementApiFactory`), gerçek izin denetimi. DL-6 ve DL-7'nin yeni uçları kendi dilimlerinde aynı matrise eklenir.
- [ ] **(DL-4; Revizyon 2; AC-D2)** Kiracı A'nın talebi ve siparişi kiracı B kullanıcısıyla okuma, liste, gönderme, onay ve silmede **404** / listede yok; şirket A'nın kaydı aynı kiracının şirket B kullanıcısıyla aynı sonuç. **Gerçek Mongo** (`ProcurementMongoReplicaSet`), sahte depo değil.
- [ ] **(DL-4; Revizyon 2; AC-D3)** Soft delete gerçek Mongo'da: silinen kayıt listede ve tekil okumada yok; belge koleksiyonda `IsDeleted` / `DeletedAt` ile durur (hard delete yok).
- [ ] **(DL-4; Revizyon 2; AC-D4)** Testler 27017–27021 ve ≥ 49152 portlarına ve ortak geliştirme Mongo'suna bağlanmaz; `DITEN_TEST_MONGOD` yoksa kırmızıdır (atlanmaz).
- [ ] **(DL-4; Revizyon 2; AC-D5)** Mevcut sahte depolu testler (`RequisitionPo/RequisitionBackendTests.cs`, `RequisitionPo/PurchaseOrderBackendTests.cs`) silinmez ve değiştirilmeden yeşil kalır.
- [ ] **(DL-5; Revizyon 2; AC-C1)** `data_mode: server` iki ekranda üç yerde aynıdır: bu paketin künyesi (`screens`), `<table data-dt-data-mode="server">` ve sayfa betiği (`createList({ dataMode: 'server' })`).
- [ ] **(DL-5; Revizyon 2; AC-C2)** İki `_DataTable.cshtml` ortak `_TableSkeleton` parçasını kullanır (eski iskelet bloğu yok).
- [ ] **(DL-5; Revizyon 2; AC-C3)** Talep ve sipariş listeleri 50'den fazla kayıtta bütün kayıtlara sayfalama, arama ve sıralamayla ulaşır: `GET /api/requisitions` ve `GET /api/purchase-orders` `start` / `length` / `search` / `orderBy` / `orderDir` alır ve `{ items, total, filteredTotal }` döner; `total` ve `filteredTotal` kiracı + şirket (`TenantId` + `LegalEntityId`) süzgeçli ve silinmemiş kayıtlardan sayılır (başka kiracının ve başka şirketin kaydı ne satırlarda ne sayımlarda yer alır; `read` izni olmadan 403); `orderBy` beyaz liste dışı ve `orderDir` geçersiz → 400; `length` 1…500; dışa aktarma eşleşen bütün satırları verir (BL-452); parametresiz çağrı bugünkü şeklini korur. Sözleşmeye yalnız ekleme yapılır.
- [ ] **(DL-5; Revizyon 2; AC-C4)** Doğrulayıcı iki ekranda koşulur; kalan her sapma numaralı listeyle rapora yazılır. Ortak `personalization-client.js` kaynaklı satır (referans ekran `DevEnablement/GoldenReferenceCompact`'ta da çıkar) modülün test kaydına **"bilinen sapma (ortak dosya)"** olarak yazılır (M-3); bu paket o dosyayı yazmaz. Sessiz düzeltme ve sessiz atlama yok (BL-440).
- [ ] **(DL-6; Revizyon 2; WP-0141-APPROVAL-UPDATE-01 AC-1)** `PATCH /api/requisitions/{requisitionId}` taslak talebi günceller (200; satırlar ve gerekçe tam değişir); `Submitted`, `Approved` ya da `Rejected` talepte 409 `INVALID_STATE`, kayıt değişmez.
- [ ] **(DL-6; Revizyon 2; AC-2)** `PATCH /api/purchase-orders/{poId}` taslak siparişi günceller; `lineAmount` / `totalAmount` sunucuda yeniden hesaplanır; `Approved` siparişte 409 `INVALID_STATE`; gövdede kayıttakinden farklı `supplierId` ya da `requisitionId` → 422 `VALIDATION_FAILED`, kayıt değişmez.
- [ ] **(DL-6; Revizyon 2; AC-3)** `If-Match` eksik ya da tamsayı değil → 422 `VALIDATION_FAILED`; eski sürüm → 409 `CONCURRENCY_CONFLICT`, kayıt değişmez; doğru sürümle güncelleme yanıtta artmış `version` döner ve aynı (eski) sürümle ikinci güncelleme 409 alır. Okuma yanıtları (`GET` tekil ve liste) `version` taşır.
- [ ] **(DL-6; Revizyon 2; AC-4)** Güncelleme doğrulaması oluşturmayla aynıdır: boş satır listesi, sıfır / negatif miktar, kayan noktalı sayı, bilinmeyen ürün → oluşturmadaki kod ve durum.
- [ ] **(DL-6; Revizyon 2; AC-5)** İlgili `update` izni olmadan `PATCH` **403**; başka şirketin ya da başka kiracının kaydına `PATCH` **404**; silinmiş (soft delete) kayda `PATCH` **404** — gerçek ana makine, gerçek Mongo. Güncelleme hard delete yapmaz ve silinmiş kaydı geri getirmez.
- [ ] **(DL-7; Revizyon 2; AC-6)** `POST …/approve`: `Submitted → Approved`; `POST …/reject`: `Submitted → Rejected` (gerekçe zorunlu; boşsa 422). `Draft`, `Approved` ya da `Rejected` talepte 409 `INVALID_STATE`. Aynı `Idempotency-Key` ve aynı eylemle tekrar ikinci geçiş yapmaz, mevcut durumu döner.
- [ ] **(DL-7; Revizyon 2; AC-7)** Onaylı talepten `POST /api/purchase-orders` 201; gönderilmiş ama onaylanmamış ya da reddedilmiş talepten 422 (mevcut `Create_with_non_approved_requisition_is_422` yeşil kalır; onaylı yol için yeni test). Canlı akış: talep → gönder → onayla → sipariş (gap planı T-6).
- [ ] **(DL-7; Revizyon 2; AC-8)** `procurement.requisitions.approve` olmadan onay / red **403**; `procurement.requisitions.submit` tek başına yetmez. Talebi gönderen kullanıcı kendi talebinde 403 `REQUISITION_SELF_APPROVAL_FORBIDDEN` alır ve kayıt değişmez; aynı izne sahip başka kullanıcı 200 alır.
- [ ] **(DL-7; Revizyon 2; AC-9)** Karar izi kayıttadır: kim (`DecidedBy`), ne zaman (`DecidedAt`), red için gerekçe; gönderim `SubmittedBy` / `SubmittedAt` yazar; `workflowInstanceId` boştur (kodda `"WF-"` üretimi kalmaz — `Features/Requisition/**` kaynak ölçümü, 0 satır).
- [ ] **(DL-7; Revizyon 2; AC-10)** Başka şirketin ya da başka kiracının talebine karar **404**; silinmiş talebe karar **404** — gerçek ana makine, gerçek Mongo.
- [ ] **(DL-7; Revizyon 2; M-2)** Reddedilen talep kapalıdır: `Rejected` talebe `PATCH`, `submit` ve silme 409 `INVALID_STATE`; kayıt değişmez.
- [ ] **(DL-6, DL-7; Revizyon 2; AC-11)** Dört yeni komut BL-501 ile denetlenir (§21): başarılı komut, iş verisiyle aynı Mongo işleminde tam bir denetim kaydı bırakır; başarısız komut (403, 404, 409, 422) ve yazmadan biten tekrar kayıt bırakmaz. `AuditTrailStandardTests` yeşil; defterin "Bilinen borç" listesine satır **eklenmez**.
- [ ] **(DL-6, DL-7; Revizyon 2; AC-12)** `requisition-po.openapi.yaml` yeni sürümü yalnız eklemelidir: önceki sürüme karşı fark ölçümünde silinen / değişen yol, işlem, parametre, alan, enum değeri, `required` ya da yanıt kodu **0**; `x-status` ve sürüm notu güncel; `createPurchaseOrder` 422 açıklamasında `SUPPLIER_NOT_TRANSACTABLE` notu yer alır.
- [ ] **(DL-8; Revizyon 2; AC-13)** Requisitions ve PurchaseOrders Edit sayfaları taslağı gerçekten kaydeder; taslak olmayan kayıtta "Düzenle" eylemi yoktur; eski sürümle kayıt "kayıt değişti, yeniden yükleyin" metnini 7 dilde gösterir ve kayıt değişmez.
- [ ] **(DL-8; Revizyon 2; AC-14)** Talep Details sayfasında `Submitted` talep için "Onayla" ve "Reddet" (gerekçe alanı) yalnız `procurement.requisitions.approve` izni olana çizilir; onay kutusu, başarı ve hata metinleri 7 dildedir; ham kod yok; kendi talebinde alınan 403 için açıklayıcı metin gösterilir.
- [ ] **(DL-8; Revizyon 2; AC-15)** Manifestte Edit sayfaları `update` ister; rol ekranında `update` ve `approve` izinleri etiketlidir (ham anahtar yok).
- [ ] **(DL-8; Revizyon 2; AC-16)** Edit / Create / Details UAS-001 kapıları yeni izinlerle çalışır: `update` izni olmayan Edit'te yalnız erişim reddi.
- [ ] **(DL-2…DL-8; Revizyon 2; AC-O1, AC-O2, AC-17)** Her dilimde: Procurement tam suite (süzgeçsiz), mimari testler, `frontend/Diten.Web.Tests` ve Web vitest — dilim başına göre yeni kırmızı yok, atlanan Mongo testi yok; `git diff --stat` ile dokunulan her dosya bu paketin §5 kapsamındadır.

## 17. Test Expectations
- Unit: validator (empty lines, missing quantity, unknown supplier/item, invalid currency), handler (create/submit/approve, totalAmount hesap).
- Integration: tenant isolation (cross-LE 404), soft-delete, idempotency replay (duplicate side-effect yok), concurrency 409, state-machine (submit/approve geçersiz geçiş 409), fail-closed unknown reference.
- Contract: `requisition-po.openapi.yaml` mock (Prism) ile producer/consumer slice uyumu (özellikle `getPurchaseOrder` → `poId/poLineId`).
- Frontend: browser smoke + DataTable verifier PASS (her iki modül).
- Build: ProcurementService + frontend + gateway 0-error.
- **Revizyon 2 — DL-2 (hata kodu):** `frontend/Diten.Web.Tests/Procurement/` altında Requisitions ve PurchaseOrders hata eşleme testleri (emsal `InvoiceMatchErrorL10nTests`: kod → anahtar, eşlenmeyen kod, 403, JSON olmayan gövde, taşıma hatası, 7 dilde anahtar ve çeviri); betik hata yolu için vitest ya da kaynak ölçüm testi. Sabotaj (üretim kodunda tek değişiklik → kırmızı): SB-1 eşleme sözlüğünden bir kod silinir; SB-2 bir dilin RESX'inden bir hata anahtarı silinir; SB-3 `details.js`'te ham `errs.join` geri konur; SB-4 istisna iletisi `ModelState`'e yazılır.
- **Revizyon 2 — DL-3 (UAS-001):** gerçek denetleyici + gerçek görünüm testi (emsal `frontend/Diten.Web.Tests/Controllers/LskuAccessDeniedTests.cs`): iki ekran × Create / Edit / Details × izinsiz kullanıcı; okunamayan kayıt; yalnız `read` izinli kullanıcıda düğmeler; "Düzenle" eylemi yok. Sabotaj: SA-1 bir `Create.cshtml`'den kapı silinir; SA-2 bir denetleyicide `RedirectToAction(nameof(Index))` geri konur; SA-3 Yeni düğmesinin izin koşulu silinir; SA-4 Edit kapısı koşulsuz yapılır; SA-5 "Düzenle" eylemi geri konur. UAS-001 §8 gereği ayrıca **canlı** denenir (gap planı T-3, T-4, T-5).
- **Revizyon 2 — DL-4 (gerçek ana makine):** `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/RequisitionPo/` altında ana makine testleri (`ProcurementApiFactory.ClientFor(tenant, company, user, permissions, superAdmin)`, `ProcurementMongoReplicaSet`): izin matrisi, kiracı ve şirket izolasyonu, soft delete. Sabotaj: SD-1 depo süzgecinden `TenantId` çıkarılır → kiracılar arası testler; SD-2 `LegalEntityId` çıkarılır → şirketler arası testler; SD-3 bir denetleyici eyleminden `[HasPermission]` silinir → o ucun 403 testi; SD-4 silme belgeyi gerçekten siler → soft delete testi; SD-5 liste sorgusundan silinmiş kayıt süzgeci çıkarılır → "silinen kayıt listede yok" testi.
- **Revizyon 2 — DL-5 (liste):** servis testleri (sayfalama, arama, sıralama beyaz listesi 400, sayım kiracı + şirket süzgeçli, parametresiz çağrı eski şekil) + sözleşme fark ölçümü + doğrulayıcı çıktısı (iki ekran). Sabotaj: SC-1 sayım sorgusundan `TenantId` çıkarılır; SC-2 `orderBy` beyaz listesi kaldırılır; SC-3 bir `_DataTable`'dan `data-dt-data-mode` silinir.
- **Revizyon 2 — DL-6, DL-7 (servis):** handler testleri mevcut desene ek (`RequisitionPo/RequisitionBackendTests.cs`, `PurchaseOrderBackendTests.cs`); gerçek ana makine + gerçek Mongo: yeni dört ucun izin matrisi, izolasyon, `If-Match`, dört göz (iki ayrı kullanıcı zorunlu), denetim kaydı sayımı (`central_audit_outbox`: başarıda 1, redde 0, tekrarda 0); sözleşme fark testi (emsal: MOD-0140 1.2.0 ↔ 1.3.0, `Suppliers/Contract/**`). Sabotaj (iş paketi S1…S12): S1 `UpdateRequisitionHandler`'dan `Draft` denetimi silinir → gönderilmiş talep 409 testi; S2 güncellemede sürüm koşulu depo sorgusundan çıkarılır → eski sürüm 409 testi; S3 `UpdatePurchaseOrderHandler` tutarları yeniden hesaplamaz → tutar testi; S4 güncelleme `supplierId`'yi gövdeden yazar → "tedarikçi değişmez" testi; S5 `ApproveRequisitionHandler` durum denetimini atlar → 409 testleri; S6 onay ucundan `[HasPermission("procurement.requisitions.approve")]` silinir ya da `submit` yapılır → 403 testleri; S7 gönderen = karar veren denetimi silinir → kendi talebini onaylama testi; S8 red gerekçesi doğrulaması silinir → 422 testi; S9 tekrar denetimi (`Idempotency-Key`) silinir → "ikinci geçiş yok" testi; S10 bir komuttan `ICentralAuditDeclaration` ya da enlist çağrısı silinir → denetim testi / `AuditTrailStandardTests`; S11 depo süzgecinden `LegalEntityId` (ayrı koşuda `TenantId`) çıkarılır → izolasyon testleri; S12 `SubmitRequisitionHandler`'a sahte `WF-` üretimi geri konur → karar izi testi.
- **Revizyon 2 — DL-8 (Web):** `frontend/Diten.Web.Tests/Procurement/**` + vitest (Enter / birincil düğme kuralı BL-586: "Onayla" ve "Reddet" `chord` — iş paketi Bölüm 7); rol etiketi defteri testi (`tests/role-assignments-label-ledger.test.js`) yeşil kalır. Sabotaj: S13 Web Edit POST "desteklenmiyor" dalına döndürülür → Web kaydetme testi; S14 Details'te "Onayla" düğmesinin izin koşulu silinir → düğme testi.
- **Revizyon 2 — sabotaj kanıtı:** her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz. Komutlar ve Mongo kuralı (`DITEN_TEST_MONGOD`; 27017 kullanılmaz; aynı anda ikinci Procurement suite koşusu yok): `WP-PROC-COMMON-01` Bölüm 8, `WP-0141-APPROVAL-UPDATE-01` Bölüm 8.

## 18. Ready-for-dev Checklist
- [ ] Golden Reference Compact okundu
- [ ] Frontmatter tam (service/shell/golden_reference/entity_base)
- [ ] Layout & Shell Contract Razor Layout açık (her iki view klasörü)
- [ ] Backend/Frontend file convention golden reference ile birebir (iki feature klasörü)
- [ ] Validation her field için yazılı
- [ ] Failure Path ≥4 senaryo (unknown-reference/validation/state/concurrency/unauthorized) + cross-tenant
- [ ] Authorization permission listesi + policy + actor (submit/approve dahil)
- [ ] Gateway routing kararı (integration-agent task)
- [ ] Acceptance test edilebilir + G2A golden flow'da PO'nun upstream rolü
- [ ] Test expectations build/verifier/RESX/smoke/contract-mock kapsıyor
- [x] DCP-010 approved (Ali, 2026-09-16) + bu pack ready-for-dev onayı (Ali, 2026-09-16; kod kapısı AÇIK)
- [ ] **Revizyon 2:** CT-APR-02 bağımsız incelemesi (yazardan ayrı oturum) + CT-APR-01 onay satırı (Ali, `GMG-ERP`; HIGH; yazan ≠ onaylayan) main'de ve `scripts/pack_approval.py check` bu sürümün sha256'sı için "onaylı" — bundan önce DL-2…DL-8 kodu ve sözleşme dosyası başlamaz
- [ ] **Revizyon 2:** `data_mode: server` + `screens` künyede; `## 21. Audited Events`, `## Teslim dilimleri` ve `## Revizyon geçmişi` yazılı
- [ ] **Revizyon 2:** yeni adlar onaylayanın onayıyla kesinleşti — `procurement.requisitions.approve`, `REQUISITION_SELF_APPROVAL_FORBIDDEN`, sözleşme sürüm numarası
- [ ] **Revizyon 2 (DL-2 kapısı):** MOD-0140'ın red kuralı revizyonunun (kod adı `SUPPLIER_NOT_TRANSACTABLE`) onay satırı main'de
- [ ] **Revizyon 2 (DL-8 kapısı):** `RequisitionPurchaseOrdersManifestProvider.cs` `origin/main`'de

## 19. Implementation Notes
DCP-010 §8 sırasında üçüncü dilim (0140 Supplier → 0145 Sourcing → **0141 Req/PO** → 0142 GRN → 0143 Invoice → 0144 Contracting). Servis scaffold MOD-0140 ile doğmuş olur (JWT + Mongo V3 GUID + TenantId izolasyonu + port 5065); bu pack o servise iki yeni feature (Requisition, PurchaseOrder) ekler. REQUISITION-PO contract `x-status: REVIEW` — freeze owner+consumer review sonrası; PO downstream slice (`poId/poLineId/status`) superset korunur. MRP (MOD-0189) yalnız requirement önerir, PO SoR burada kalır — seam tek-yazıcı (K15). Update/delete/bulk-delete additive (ASSUMPTION-P2P-0141-02); freeze kapısında additive-safe sunulur.

**2026-11-30 — Revizyon 2: ortak dar revizyon + talep onayı ve güncelleme (WP-PROC-COMMON-01, WP-0141-APPROVAL-UPDATE-01).**
- Girdi ve süreç: başlıktaki Revizyon 2 ve onay notu. Yazar CT (`bestepullukcu-alt`); onaylayan Ali (`GMG-ERP`); bu kayıtla onay / inceleme satırı yazılmadı. Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0141 --name "Requisition & Purchase Orders"` → `OK … proven against Blueprint/registry` (2026-11-30). Yeni MOD kimliği açılmadı; MOD-0023 bağı için kimlik gerekiyorsa ayrıca ön kontrolle açılır.
- Karar atfı: **P-3** (talep onayı ve güncelleme yazılır) ve **M-2** (MOD-0023 gelene kadar modül içi basit Onayla / Reddet; gönderen kendi talebini onaylayamaz; reddedilen talep kapalı kalır) — Beste, 2026-11-30. İş paketindeki Soru 1 = (a), Soru 2 = "hayır", Soru 3 = "kapalı kalsın", Soru 4 = Ali.
- Ölçüm (`origin/main` `2cea20b67`): talebi `Approved` / `Rejected` yapan kod yoktur — `RequisitionStatus.Approved` yalnız okunur (`CreatePurchaseOrderHandler.cs:91`), talepten sipariş açmak her zaman 422'dir; `PATCH` ucu, `Update*` komutu ve `procurement.requisitions.update` kodda yoktur; Web Edit POST "desteklenmiyor" der (`RequisitionsController.cs:121`, `PurchaseOrdersController.cs:121`); gönderim sahte kimlik üretir (`SubmitRequisitionHandler.cs`: `"WF-" + Guid`); kayıtlarda sürüm alanı vardır (`EntityBase.Version`) ama yanıtta dönmez.
- CT'nin iş paketi taslağına ekledikleri (hepsi **CT önerisi**; inceleme ve onayla kesinleşir): hata kodu adı `REQUISITION_SELF_APPROVAL_FORBIDDEN`; onay / red hata önceliği (§8); siparişte farklı `supplierId` / `requisitionId` için 422 (taslak "yok sayılır ya da 422" diyordu); `If-Match` eksikse 422 (MOD-0140 güncellemesi bugün eksik başlıkta sürümü zorlamaz — `SuppliersController.cs:236-238`; bu paket daha sıkı kuralı seçer); red gerekçesi üst sınırı 1000 karakter; DL-7 öncesi gönderilmiş talebe karar 409; defter dosyasının Repo Scope'a "yalnız ölçüm notu" olarak eklenmesi.
- Sözleşme: `requisition-po.openapi.yaml` 1.1.0 (FROZEN) → **1.2.0 (CT önerisi), yalnız eklemeli**: iki `PATCH` işlemi, `approve` ve `reject` işlemleri, `Requisition` şemasına isteğe bağlı karar alanları, iki şemaya isteğe bağlı `version`, 409 açıklamasına `CONCURRENCY_CONFLICT`, yeni `approve` / `reject` işlemlerinin 403 yanıtına `REQUISITION_SELF_APPROVAL_FORBIDDEN`, `createPurchaseOrder` 422 açıklamasına `SUPPLIER_NOT_TRANSACTABLE` notu. `RequisitionStatus` enum'ında `Approved` ve `Rejected` zaten vardır. DL-6 ve DL-7 ayrı PR'da yazılırsa her biri kendi eklemeli sürümünü alır; DL-5'in liste parametreleri de ayrı eklemeli sürümdür — numaralar dilim incelemesinde kesinleşir. Şema ve işlem adları (`operationId`) sözleşme PR'ında yazılır, burada verilmedi.
- `data_mode: server` gerekçesi: talep ve sipariş kiracının sınırsız ekleyebildiği varlıklardır (`module-pack-standard.md` §3 "Veri modeli kararı"). Bugünkü durum (ölçüm): iki liste istemci tablosudur, liste işleyicileri 50'lik imleçli sayfa döner (`GetRequisitionListHandler.cs:13`, `GetPurchaseOrderListHandler.cs:13`), `index.js` imleci okumaz — kod okumasına göre 51. kayıttan sonrası listede görünmez (canlı turda doğrulanır). `screens` listesi iki ekranı ayrı ayrı bildirir; doğrulayıcı paketi ekran klasör adıyla bulur.
- Ara durum: `data_mode` künyeye yazıldığı için DL-5 bitene kadar doğrulayıcı sunucu modu denetimlerini de kırmızı verir (sayfalar bugün istemci modunda ve beyansız). Bu beklenen ara durumdur; DL-5 kapatır.
- Bilinen sapma — ortak dosya (M-3): doğrulayıcının `personalizationClient` kiracı başlığı satırı `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js` dosyasından gelir ve referans ekranın kendisinde de çıkar (`WP-PROC-COMMON-01` Bölüm 4.3). Bu paket onu kapatmaz; modülün test kaydına "bilinen sapma (ortak dosya)" yazılır.
- Bilinen sapma — Web rotası (kayıt, karar değil): §3 ve §9 ekran rotalarını `/Procurement/Requisitions` ve `/Procurement/PurchaseOrders` yazar; koddaki Web denetleyicileri `[Route("Requisitions")]` ve `[Route("PurchaseOrders")]` taşır ve hat dalındaki manifest bu rotaları kaydeder. Revizyon 2 maddeleri koddaki rotayı kullanır; §3 ve §9 metni değiştirilmedi. Liste betikleri bugün doğrudan-Gateway profilindedir (`window.API.procurement`); DL-5 bu profili değiştirmez (proxy profiline geçiş ayrı karardır — `WP-PROC-COMMON-01` Soru 3).
- `SUPPLIER_NOT_TRANSACTABLE`: ad M-1'in düzeltilmiş hâlidir (`ct-owner-decisions-2026-11-30-04.md` §3: ilk önerilen ad başka bir servisin kuralında kullanıldığı için değişti; bu pakette yalnız bu ad geçer). Kodu `CreatePurchaseOrderHandler`'a koyan iş MOD-0140 DL-6'dır.
- Plan hizalaması: modülün plan satırı CT'ye verilmedi (plan dosyası depoda değildir); dilim tablosunda `plan kimliği yok` / `plan satırı yok` yazıldı, değer uydurulmadı.
- Ölçülmeyenler (kısmi inceleme): build ve test koşulmadı; canlı tur yapılmadı; `index.js` silme / toplu silme hata yolları ve depo sınıflarının Mongo süzgeçleri satır satır okunmadı; talep ve sipariş depolarının Mongo işlemi (transaction) desteği ölçülmedi — DL-6 başında ölçülür (denetim kaydı işlem ister).

## 20. Follow-up Items
- MRP (MOD-0189) → PO requirement önerisi seam'i (öneri girişi; PO SoR bu modülde) → entegrasyon FU.
- PartiallyReceived/Received/Closed durum geçişleri GRN (MOD-0142) goods-receipt event'i ile tetiklenir → 0142 ready-for-dev'de netleşir.
- Dış ERP requisition/PO senkron adapter (SourceSystem/ExternalRef; DEC-INV-19 deseni) → follow-up.
- 3-way match tolerance (ASSUMPTION-P2P-01) MATCH contract'ında (MOD-0143) modellenir; bu modül yalnız PO tutarını üretir.
- **Revizyon 2 — MOD-0023 bağı (takip işi; M-2).** Talep onayının gerçek iş akışına bağlanması: yayımlı şablon + atama kuralı MOD-0023 sahibinden (Ali) gelince; ayrı revizyon ya da takip paketi (kimlik gerekiyorsa DCP-002 ön kontrolüyle). Bağlandığında `WorkflowInstanceId` dolar ve modül içi `approve` / `reject` uçlarının akıbeti o revizyonda yazılır. Tarih: TBD.
- **Revizyon 2 — açık: DL-7 öncesi gönderilmiş talepler.** `SubmittedBy` alanı boş `Submitted` kayıtlar için kural CT önerisidir (karar 409 ile reddedilir, §8). Ortamlarda böyle kayıt varsa ne yapılacağı (silme, yeniden gönderme yolu, elle düzeltme) karar ister.
- **Revizyon 2 — açık: yeni iznin rollere verilmesi.** `procurement.requisitions.approve` ve iki `update` izninin hangi satın alma rollerine verileceği bu revizyonda yazılmadı; canlı turdan önce belirlenir (dört göz için en az iki ayrı kullanıcı gerekir).
- **Revizyon 2 — açık: sipariş onayındaki sahte kimlik.** `ApprovePurchaseOrderHandler` de `"WF-" + Guid` üretir (gap planı O-3). Talep gönderiminde kaldırılan bu davranışın sipariş onayında da kaldırılması bu revizyonun kapsamında değildir; karar ister.
- **Revizyon 2 — bilinen sınırlar:** `Converted` / `Cancelled` geçişleri; sipariş para birimi = şirketin taban para birimi denetimi (MDM bağlantısı gelince; M-4 ile aynı yol); reddedilen talebin yeniden açılması (M-2: şimdilik yok, istenirse sonra eklenir).
- **Revizyon 2 — bağlı işler:** ürün seçicisi ve gerçek ürün doğrulaması → `WP-PROC-PM-01` (kararları açık; bu pakete ayrıca revizyon isteyebilir). Mevcut sekiz komutun denetimi → §21.
- **Revizyon 2 — künye:** `owner` ve `branch` satırları B-4 (MVP-2'yi merkezi ekip yürütür) ve P-5 (her dilim `origin/main`'den kısa dal + ayrı PR) sonrası eskidir; güncellenmesi açık karardır (gap planı Bölüm 8 madde 8).

## 21. Audited Events

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001), `module-pack-standard.md` Bölüm 10.1. Servisin denetim altyapısı (ölçüm, `origin/main` `2cea20b67`): `tests/architecture/audit-ledger/Diten.ProcurementService.md` `## İzler` tablosunda kabul edilmiş iz `procurement-merkezi-iletim` (yol `b`, BL-501 ortak iletici `Diten.BuildingBlocks.CentralAudit`; `AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)` — MOD-0140 DL-3). Yeni komutlar `ICentralAuditDeclaration` taşır; kayıt, iş verisini yazan deponun Mongo işleminde `CentralAuditTransaction.EnlistAsync` ile yazılır — iş verisiyle birlikte işlenir ya da hiç işlenmez. Başarısız komut ve yazmadan biten tekrar kayıt bırakmaz. Kategori `MasterData` (Platform `AuditCategory`'de satın alma değeri yoktur — ölçüm `AuditEnums.cs`; servisin tedarikçi komutları, Inventory ve SupplyChain ile aynı seçim; **CT önerisi**), kaynak modül `procurement-requisition-po` (hat dalındaki manifestin `ModuleCode` değeri). Olay adı = Platform `AuditOperation` adı · nesne türü (MOD-0140 §21 kalıbı). Aktör: çağıran kullanıcı (`ActorType = TenantUser`, `ActorId` = token `sub`), `CompanyId` = çözülmüş şirket. BL-501 kaydı bugün değişen alan taşımaz: alan sütunu **bilgidir, kayda girmez**; değerler hiçbir koşulda yazılmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar (bilgi; kayda girmez) | İstisna sınıfı + gerekçe / durum |
|---|---|---|---|---|---|
| UpdateRequisitionCommand (yeni) | `Update` · `Requisition` | Requisition (Id) | b — DL-6 | `Lines`, `Justification` | — |
| UpdatePurchaseOrderCommand (yeni) | `Update` · `PurchaseOrder` | PurchaseOrder (Id) | b — DL-6 | `Lines`, `Currency`, `SourceSystem`, `ExternalRef`, `TotalAmount` | — |
| ApproveRequisitionCommand (yeni) | `LifecycleTransition` · `Requisition` (okunur ad: requisition-approved) | Requisition (Id) | b — DL-7 | `Status`, `DecidedBy`, `DecidedAt`, `DecisionReason` | — |
| RejectRequisitionCommand (yeni) | `LifecycleTransition` · `Requisition` (okunur ad: requisition-rejected) | Requisition (Id) | b — DL-7 | `Status`, `DecidedBy`, `DecidedAt`, `DecisionReason` | — |
| SubmitRequisitionCommand (mevcut; davranışı DL-7 ile değişir) | hedef: `LifecycleTransition` · `Requisition` | Requisition (Id) | b (hedef) | `Status`, `SubmittedBy`, `SubmittedAt` | — (istisna değil, borç): bugün işaretsiz, defterde "Bilinen borç". DL-7'de işaretlenmesi **açık sorudur** (aşağıda) |
| CreateRequisitionCommand (mevcut) | hedef: `Create` · `Requisition` | Requisition | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| DeleteRequisitionCommand (mevcut) | hedef: `Delete` · `Requisition` | Requisition | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| BulkDeleteRequisitionCommand (mevcut) | hedef: `Delete` · `Requisition` | Requisition | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| CreatePurchaseOrderCommand (mevcut) | hedef: `Create` · `PurchaseOrder` | PurchaseOrder | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| ApprovePurchaseOrderCommand (mevcut) | hedef: `LifecycleTransition` · `PurchaseOrder` | PurchaseOrder | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| DeletePurchaseOrderCommand (mevcut) | hedef: `Delete` · `PurchaseOrder` | PurchaseOrder | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| BulkDeletePurchaseOrderCommand (mevcut) | hedef: `Delete` · `PurchaseOrder` | PurchaseOrder | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |

- Yeni dört komut ilk gününden işaretlidir ve borca girmez; "Bilinen borç" listesine satır eklenmez (defter kuralı; mimari testi zorlar).
- **Açık soru — davranışı değişen mevcut komut.** `SubmitRequisitionCommand` DL-7 ile değişir (`SubmittedBy` / `SubmittedAt` yazar, sahte kimlik üretmez). İş paketi taslağı (R-D) mevcut sekiz komutu borçta bırakır; MOD-0142-FU01 §21 ise geçiş kuralını "davranışı değişen komut işaretlenir" diye uygular. Dört göz kuralı gönderen kaydına dayandığı için CT'nin eğilimi DL-7'de işaretlemektir (borç bir satır küçülür); karar incelemede / onaylayanda. Bu revizyon iş paketi taslağını izler.
- Kalan yedi mevcut komutun borcunu kapatan dilim bu revizyonda yoktur (gap planı O-7); kabul kaydında adıyla yazılır.
- K2 sınıfı (`audit-trail-standard.md` §4.3): bu komutlar kimlik, yetki, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri değiştirmez; kayıt yine de işlem içinde yazıldığı için "kayıt ile veri birlikte" koşulu sağlanır.
- Kayda yazılmayan: red / onay gerekçesi metni, satır içerikleri, tutarlar ve fiyatlar — değerler yazılmaz; alan adları da bugün kayda girmez.
- Reddedilen deneme (403, 404, 409, 422) merkezi günlüğe kayıt bırakmaz: BL-501 iletici yalnız başarılı komutu yazar (ölçüm: `ICentralAuditDeclaration` belgesi). AUD-001 §3'ün "reddedilen komut da kaydedilir" cümlesi bu yolda bugün karşılanmaz — bilinen boşluk, bu paketin kapatacağı iş değildir.
- Okuma denetimi (AUD-001 §7): bu revizyon hassas kayıt okuma yüzeyi eklemez.

## Revizyon geçmişi

| Revizyon | Tarih | Değişiklik | Yazar | Onay |
|---|---|---|---|---|
| 1 | 2026-09-16 … 2026-09-17 | İlk sürüm: paket (`f3bfe1e02`), `ready-for-dev` (`e275a1924`), port 5062 → 5065 (`de174eb97`). LF sha256 `1dbbef2c…` | Cihan (commit yazarı) | Ali, 2026-09-16 (pakette yazılı: "Status guard"); onay ölçümü `WP-PROC-COMMON-01` künyesinde: "kural başlangıcından beri değişmedi, eski onay geçerli" (2026-11-30) |
| 2 | 2026-11-30 | Ortak dar revizyon (`WP-PROC-COMMON-01`) + talep onayı / reddi ve güncelleme ayrıntısı (`WP-0141-APPROVAL-UPDATE-01`): `data_mode` + `screens`; Repo Scope ek yolları; UAS-001 kapıları; hata kodu çevirisi (7 dil) + `SUPPLIER_NOT_TRANSACTABLE` tüketimi; gerçek ana makine testleri; liste sunucu modu (M-3); iki yeni komut, dört yeni uç, yeni izin `procurement.requisitions.approve`, yeni kod `REQUISITION_SELF_APPROVAL_FORBIDDEN`; `## 21. Audited Events`; `## Teslim dilimleri` | CT (`bestepullukcu-alt`) | **Onaylanmadı** — onaylayan Ali (`GMG-ERP`); CT-APR-02 incelemesi ve CT-APR-01 onay satırı bekliyor |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek (teslim edilmiş ilk sürüm kapsamı): talep ve sipariş oluşturma / gönderme / sipariş onayı / silme komutları ve sorguları + iki ekran | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Hata kodu çevirisi (7 dil) + SUPPLIER_NOT_TRANSACTABLE (422) tüketimi: ham kod gösterilmez | Repo Scope, Runtime Constraints, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | UAS-001 yetki kapıları (Create / Edit / Details, düğmeler, yönlendirme yok) + kaydetmeyen "Düzenle" eyleminin gizlenmesi | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Gerçek ana makine testleri: izin matrisi 403, kiracı ve şirket izolasyonu 404, soft delete — gerçek Mongo | Repo Scope, Failure Path to Verify, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | İki liste ekranının sunucu moduna taşınması — ortak düzeltmenin son dilimi (M-3) + sözleşmeye eklemeli liste parametreleri | Repo Scope, Runtime Constraints, Frontend File Contract, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | Güncelleme — servis: UpdateRequisition ve UpdatePurchaseOrder (yalnız Draft, If-Match), yanıtta version, sözleşmeye eklemeli PATCH işlemleri, denetim | Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-7 | Talep onayı ve reddi — servis: ApproveRequisition ve RejectRequisition, dört göz, karar izi, sahte WF kimliğinin kalkması, sözleşmeye eklemeli işlemler, denetim | Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-8 | Web + manifest (7 dil): Edit sayfaları gerçek kaydeder, talep Details sayfasında Onayla / Reddet, manifestte update ve approve | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

- İş paketi eşlemesi (numaralar farklıdır): `WP-PROC-COMMON-01` DL-1 (Parça B) = bu paketin DL-2'si; DL-2 (Parça A) = DL-3; DL-3 (Parça D) = DL-4; DL-4 (Parça C) = DL-5. `WP-0141-APPROVAL-UPDATE-01` DL-1 = bu paketin DL-6'sı; DL-2 = DL-7; DL-3 = DL-8.
- DL-1 notu: 2026-09'da onaylanan kapsamdır ve kodu yazılmıştır; kabul kaydı yoktur (gap planı Bölüm 2: "Bekler" — talep onayı ve `PATCH` eksikti; DL-6 ve DL-7 bu eksikleri kapatır). Çekirdeğin denetim parçası bugün borçtur (§21).
- DL-2 notu: ek başlama kapısı — MOD-0140'ın red kuralı revizyonunun onay satırı main'de (kod adı onunla kesinleşir).
- DL-6 / DL-7 notu: aynı PR'da yazılmazlarsa sözleşme iki ayrı eklemeli sürüm alır (§19). DL-7, DL-6'ya dayanmaz; ikisi de DL-1'e dayanır. Başlama kapıları iş paketinin Bölüm 3'ündedir (`WP-0140-DL6` ve ortak dilimlerle dosya çakışması).
- DL-8 notu: DL-6 ve DL-7 birleşmeden başlamaz; manifest dosyası `origin/main`'de olmalıdır. DL-3'te gizlenen "Düzenle" eylemi bu dilimle, yalnız `Draft` kayıt ve `update` izni için geri gelir.
- DL-2…DL-8 notu: Revizyon 2'nin onay satırı main'de olmadan başlamaz. Dilim numarası sıra değildir; sıra iş paketlerindedir (MVP-2 sırası: ortak düzeltmeler madde 3, talep onayı + güncelleme madde 4). DL-5 ortak düzeltmenin son dilimidir (M-3): öteki dilimler onu beklemez.
- Her dilim `origin/main`'den ayrı kısa dal ve ayrı PR'dır (P-5); push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.
- Kanıt seviyeleri: DL-2 ekranda görünen metindir (E3 + canlı tur T-2, T-7); öteki dilimler izin, kiracı, kalıcı veri ya da durum geçişi yüzeyine dokunur (E4).
- Plan sütunları: plan satırı CT'ye verilmedi; değer uydurulmadı (§19).
