---
id: MOD-0142
name: Receiving (GRN)
domain: procurement
service: Diten.ProcurementService
shell: tenant
golden_reference: compact
data_mode: server
screens:
  - module: Grn
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
owner: procurement / control-tower
branch: feature/procurement-mvp-2
started: 2026-09-16
target: 2026-10-15
form_field_count: 12
---

# MOD-0142 — Receiving (GRN)

> **Status guard.** `ready-for-dev` — DCP-010 `approved` (Ali) + bu pack `ready-for-dev` (Ali, 2026-09-17) → kod yetkili (CAP-001 §7). DCP-010 §8: 0140/0145/0141 done → **0142 aktif** (W-2, kritik: INVENTORY'ye post, shadow-stock YASAK, G2A golden flow).
> **Contract authority.** Entity alanları OWNED `docs/analysis/contracts/grn-event.openapi.yaml`'dan (FROZEN v1) türetilir; uydurma yasak (K12). Ürün/tedarikçi/stok/lokasyon kimliği consume edilir, yaratılmaz.
> **No shadow stock.** GRN envanteri **kendi balance'ı olarak tutmaz**; yalnız frozen INVENTORY-BUNDLE `POST /api/inventory/movements` (`GOODS_RECEIPT_PO`) ile post eder ve dönen `inventoryTransactionId` referansını saklar. İkinci stok balance/ledger YASAK (AD-2, rapor §21.1 rule 3).
> **Revizyon 2 (2026-11-30, WP-PROC-COMMON-01) — dar revizyon; ONAYLANMADI.** Girdi: sahip kararları P-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3) ve M-1 (düzeltilmiş hâli §3), M-3, M-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-04.md` §2, §3), R-6 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2) ve CT kararları (2026-11-30; §19); ölçüm `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` (O-1, O-4, O-5, O-6, O-9); taslak `execution/domains/procurement/work-packs/WP-PROC-COMMON-01-uas-errors-datatable-host-tests.md` Bölüm 5 (R-1…R-6). **Eklenen:** künyede `data_mode` + `screens`; §5 ek yollar (Web denetleyicisi, Web modeli, test projeleri, manifest); §6 ortak dosyalar; §11, §13, §14, §15 Revizyon 2 maddeleri; §16 ve §17'de dört yeni dilimin ölçütleri, testleri ve sabotajları; §18–§20 kayıtları; yeni bölümler `## 21. Audited Events`, `## Revizyon geçmişi`, `## Teslim dilimleri`. **Yerinde değişen tek madde:** §16'daki doğrulayıcı maddesi (ortak dosya kaynaklı satır "bilinen sapma"). **Yerinde düzeltilen ilk sürüm metni:** §3 ve §9 ekran rotası koda göre (`/Grn`). **Bu revizyon yeni yazma komutu, yeni izin ya da yeni hata kodu getirmez ve pakete yeni uç eklemez**; tek uç değişikliği, kodun toplu silme yolunun paketteki yola çekilmesidir (`DELETE /api/grn/bulk` → `POST /api/grn/bulk-delete`; CT kararı 2026-11-30, DL-5); GRN iş kuralları (§1–§4, §7–§10, §12) ilk sürümle aynıdır. Künyedeki `owner` ve `branch` satırları değişmez (CT kararı 2026-11-30). **Yerinde tamamlama (2026-11-30):** Revizyon 2 incelenmeden önce yazarın açık soruları sahip ve CT kararlarıyla kapatılıp aynı revizyona işlendi (yeni revizyon numarası açılmadı; kayıt §19). Ölçüm tabanı: `origin/main` `2cea20b67` (2026-11-30); manifest için hat dalı `aa3ea53d3`. Build ve test koşulmadı.
> **Onay notu (Revizyon 2).** Bu revizyon **onaylanmadı**. Yazar: CT (`bestepullukcu-alt`). Onaylayan: Ali (`GMG-ERP`) — yazan ≠ onaylayan; risk HIGH (izin / kiracı yüzeyi; CT-APR-01). Bu sürümün CT-APR-02 bağımsız incelemesi ve CT-APR-01 onay satırı main'de "onaylı" ölçülmeden DL-2…DL-5 kodu başlamaz. Kod yetkisi yalnız ilgili iş paketinin dilimleriyle sınırlıdır (`WP-PROC-COMMON-01`; eşleme `## Teslim dilimleri`). Yukarıdaki "Status guard" satırı ilk sürümün teslim edilmiş kapsamını (DL-1) anlatır; bu revizyonun eklediği dilimlere kod yetkisi vermez. Bu metin commit, push ya da dağıtım izni değildir.

## 1. Module Summary
Mal kabul (Goods Receipt Note / GRN) SoR'u. Hedef kullanıcı: depo/receiving operatörü + procurement kontrolör. PO'ya karşı fiziksel teslim alma kaydı; her satır frozen INVENTORY-BUNDLE'a `GOODS_RECEIPT_PO` movement olarak post edilir ve `GoodsReceived` event yayınlanır (0143 Invoice-Match / 0175 QC dinler). Blueprint W-2, Procurement Suite / P2P; Min Integration Contract = GRN-BUNDLE. Envanter gerçeği **MOD-0173'te** kalır; bu modül yalnız mal kabul dokümanını + dönen transaction referansını sahiplenir.

## 2. Ownership and Boundaries
- **In-scope:** goods receipt master (GRN başlık + satır), receiving exceptions (item/lokasyon/PO uyuşmazlığı — exception kaydı), match artifacts (GRN↔PO satır eşleşme referansları), GRN lifecycle (Draft/Posted/Reversed), INVENTORY'ye post + `GoodsReceived` event üretimi.
- **Out-of-scope / SHADOW STOCK YASAK:** **stok balance/ledger/valuation (MOD-0173/SCE — GRN ikinci balance AÇMAZ; yalnız `POST /movements` çağırır ve `inventoryTransactionId` saklar)**, ürün/SKU kimliği (MOD-0290/MDM), fiziksel lokasyon master (DEC-INV-03/SCE), lot/serial master yaşam döngüsü (MOD-0174 TRACE — GRN yalnız `lotNumber` verir, lot'u TRACE oluşturur), 3-yönlü eşleştirme kararı (MOD-0143), QC dispozisyon (MOD-0175), AP/ödeme (Finance/Treasury).
- **Owned contract:** `GRN-BUNDLE` (`grn-event.openapi.yaml`, x-owner MOD-0142, **x-status FROZEN v1**). Değişiklik yalnız additive (K16); mevcut şekil daraltılmaz/değişmez.

## 3. Owned Objects
- **Entity:** `GoodsReceipt` (EntityBase), `GrnLine` (embedded), `ReceivingException` (GoodsReceipt'e bağlı — item/lokasyon/PO iş kuralı ihlali kaydı).
- **Commands:** RecordGrn (create + INVENTORY post), ReverseGrn (INVENTORY `REVERSAL`/`SUPPLIER_RETURN` ile — **ASSUMPTION-GRN-02**), (soft) DeleteGrn, BulkDeleteGrn.
- **Queries:** GetGrnList, GetGrnById.
- **DTOs:** `grn-event.openapi.yaml` şemaları (GrnRequest, GrnResponse, GrnLine, GoodsReceivedEvent, Error). CONSUMED tipler (MovementRequest/MovementType) **redefine edilmez**, yalnız çağrı için map edilir.
- **API endpoints:** `POST /api/grn` (recordGrn, contract), `GET /api/grn/{grnId}` (getGrn, contract), `POST /api/grn/{grnId}/reverse` (**ASSUMPTION-GRN-02**), `DELETE /api/grn/{grnId}` + `POST /api/grn/bulk-delete` (**ASSUMPTION-GRN-03**, soft-delete; contract-additive).
- **Frontend route:** `/Grn` (tenant shell) — koddaki Web rotası: `[Route("Grn")]` (`frontend/Diten.Web/Controllers/GrnController.cs:20`). **Revizyon 2 (CT kararı 2026-11-30):** metin koda göre düzeltildi; ilk sürüm `/Procurement/Grn` yazıyordu. Görünüm klasörü `Views/Procurement/Grn/` olarak kalır.
- **Permissions:** `procurement.grn.read|create|delete|bulk-delete`, `procurement.grn.reverse` (**ASSUMPTION-GRN-02**).

## 4. Entity Fields
| Field | Type | Rules | Index |
|---|---|---|---|
| GrnId | string (public code, ör. `GRN-10001`) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| PoId | string | nullable; upstream MOD-0141 PO referansı (yaratılmaz) | — |
| WarehouseId | string | required; consumed LOCATION (yaratılmaz) | — |
| LocationId | string | nullable; consumed LOCATION | — |
| Status | enum(Draft/Posted/Reversed) | required; default Draft → başarılı INVENTORY post sonrası Posted; reverse → Reversed | — |
| Lines[] | GrnLine (embedded) | ≥1 satır (contract `lines` required) | — |
| Lines[].PoLineId | string | nullable | — |
| Lines[].ItemId | Guid (uuid) | required; consumed MOD-0290 (fail-closed 422 UNKNOWN_ITEM) | — |
| Lines[].SkuId | Guid (uuid) | required; consumed MOD-0290 | — |
| Lines[].SkuLevel | enum(Gsku/Lsku/FinishedGood) | required | — |
| Lines[].LotNumber | string | nullable; lot MOD-0174 TRACE `createLot` ile oluşur (GRN saklamaz) | — |
| Lines[].SerialIds[] | string[] | nullable | — |
| Lines[].Quantity | Decimal (string, `^-?\d+(\.\d+)?$`) | required; **float YASAK** | — |
| Lines[].UomId | string | required | — |
| Lines[].ToStockStatus | enum(AVAILABLE/QUALITY_INSPECTION/QUARANTINE) | required | — |
| Lines[].InventoryTransactionId | string | **INVENTORY `POST /movements` sonucu — salt referans, balance DEĞİL** | — |
| Lines[].LotId | string | nullable; INVENTORY/TRACE post sonucu referans | — |
| ReceivingExceptions[] | ReceivingException {code, message, correlationId} | UNKNOWN_ITEM/UNKNOWN_LOCATION/PO mismatch (**ASSUMPTION-GRN-01**) | — |
| ReceivedAt | date-time | server-assigned | — |
| ContractVersion | string | sabit `v1` (contract yüzeyi) | — |
| SourceSystem/ExternalRef | string | nullable (DEC-INV-19 dış besleme) | — |
| TenantId, LegalEntityId | Guid | **server-resolved, payload'da YOK**; her sorguda filtre | Compound |
| IdempotencyKey | string | `Idempotency-Key` header; replay-safe (balance mükerrer artmaz) | Unique (Tenant+LE) |
| Id, IsDeleted, DeletedAt, CreatedAt, UpdatedAt | (EntityBase/audit) | soft-delete zorunlu | — |

> `form_field_count: 12` > 8 → `golden_reference: compact`. Sayım (kullanıcının create formunda doldurduğu modül alanları): başlık **poId, warehouseId, locationId** (3) + satır bazlı **poLineId, itemId, skuId, skuLevel, lotNumber, serialIds, quantity, uomId, toStockStatus** (9) = **12**. `idempotencyKey` teknik header (sayılmaz); `TenantId/LegalEntityId/GrnId/Status/ReceivedAt/ContractVersion/InventoryTransactionId/LotId` server-resolved/türev (sayılmaz).

## 5. Repo Scope
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Grn/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Domain/**` (GoodsReceipt, GrnLine, ReceivingException entities)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/**` (repositories, Mongo index config, INVENTORY/TRACE contract client'ları)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/GrnController.cs`
- `frontend/Diten.Web/Views/Procurement/Grn/**` + `wwwroot/assets/js/Procurement/Grn/**` + `Resources/Views/Procurement/Grn/**`
- **Revizyon 2 — ek yollar (yalnız DL-2…DL-5; dilim eşlemesi `## Teslim dilimleri`):**
- `frontend/Diten.Web/Controllers/GrnController.cs` (Web denetleyicisi: hata kodu eşlemesi DL-2; yönlendirmenin kaldırılması ve "kayıt bulunamadı" yüzeyi DL-3)
- `frontend/Diten.Web/Models/Procurement/Grn/**`
- `frontend/Diten.Web.Tests/Procurement/**` — beş paketin ortak klasörü; bu paket yalnız Grn ekranının test dosyalarını ve ortak erişim reddi test dosyasındaki (öneri adı `ProcurementAccessDeniedTests.cs`) Grn satırlarını yazar; mevcut `InvoiceMatchErrorL10nTests.cs` değişmez
- `frontend/Diten.Web/tests/**` — yalnız Grn ekranının yeni vitest dosyaları; mevcut ortak test dosyaları değişmez
- `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Grn/**`; ortak `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/TestInfrastructure/**` yalnız ekleme (mevcut üyeler değişmez; MOD-0140…0145 ortak kullanır)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/ReceivingGrnManifestProvider.cs` — dosya bugün yalnız hat dalında (`aa3ea53d3`), `origin/main`'de yok (gap planı O-8); main'e girdikten sonra ve yalnız DL-3'te (Edit sayfası / eylem satırları) yazılır. Bu revizyon manifeste yeni izin eklemez
- Toplu silme yolu düzeltmesi (DL-5; CT kararı 2026-11-30; §8) yukarıdaki yolların içindedir: servis `Api/Controllers/GrnController.cs` (rota), `frontend/Diten.Web/Views/Procurement/Grn/Index.cshtml` (toplu eylemin `Endpoint` / `Method` değeri), `wwwroot/assets/js/Procurement/Grn/index.js` (çağrı) ve `tests/Diten.ProcurementService.Api.Tests/Grn/**`; `ocelot.json` yazılmaz (§15)
- `docs/analysis/contracts/grn-event.openapi.yaml` bu revizyonla **yazılabilir yapılmadı** (§6 aynı): GRN liste ucu (`GET /api/grn`) sözleşmede yoktur — 1.0.0 yalnız `recordGrn` ve `getGrn` taşır (ölçüm); DL-5'in liste parametreleri sözleşmeye yazılmaz: GRN liste ucu için sözleşme satırı bu pakette **eklenmez**, MOD-0142-FU01'in GRN-EVENT sözleşme PR'ına bırakılır (CT kararı 2026-11-30; §20)

## 6. Protected Paths
- `.antigravity/**`
- `services/Diten.SupplyChainService/**`, `services/Diten.MdmService/**` ve diğer domain servisleri
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent owned — ayrı task)
- `frontend/Diten.Web/Views/Archive/**`, `Views/Shared/_Layout.cshtml`
- `docs/analysis/contracts/inventory-bundle.openapi.yaml`, `product-master-bundle.openapi.yaml`, `location.openapi.yaml`, `trace.openapi.yaml` (CONSUMED — redefine YASAK, K16)
- `docs/analysis/contracts/grn-event.openapi.yaml` (OWNED-FROZEN — sessizce şekil değiştirilmez; yalnız additive)
- **Revizyon 2:** ortak Web dosyaları — `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js`, `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js`, `frontend/Diten.Web/Views/Shared/**` (`_AccessDenied`, `_TableSkeleton`, `_PermissionBootstrap` kullanılır, yazılmaz), `frontend/Diten.Web/Resources/SharedResource.*.resx` ve Governance rol köprüsü (`Views/Governance/RoleAssignments/**`, `wwwroot/assets/js/Governance/RoleAssignments/**`). Bunlardan birinde değişiklik gerekirse dokunmadan önce sorulur (XMC-001)
- **Revizyon 2:** öteki satın alma modüllerinin dosyaları (MOD-0140, MOD-0141, MOD-0143, MOD-0144, MOD-0145 görünümleri, betikleri, RESX'leri, handler'ları) ve MOD-0142-FU01'in kapsamı (INVENTORY / TRACE / LOCATION istemcileri, kayıt durum makinesi)

## 7. Dependencies
- **Backbone:** JWT/RBAC (MOD-0018), Audit (MOD-0021), Event Bus (MOD-0035, `GoodsReceived` yayını), Reference Data (MOD-0048), Notification (MOD-0027).
- **Consumed contracts (frozen, redefine YASAK):** INVENTORY-BUNDLE (MOD-0173, `POST /api/inventory/movements` `GOODS_RECEIPT_PO`/`SUPPLIER_RETURN` — mock şimdi, gerçek 0173 sonra; **GRN kodu değişmez**), PRODUCT-MASTER (MOD-0290, `itemId/skuId` doğrulama — fail-closed), LOCATION (`warehouseId/locationId`), TRACE (MOD-0174, `lotNumber` → lot oluşturma). Upstream: MOD-0141 PO (`poId/poLineId`).
- **Downstream consumers:** MOD-0143 Invoice-Match (`GoodsReceived` event + GRN referansı), MOD-0175 QC (`GoodsReceived` event, `QUALITY_INSPECTION` statüsü).

## 8. Runtime Constraints
- Servis portu **5065**; frontend yalnız Gateway (5000) üzerinden çağırır; servis portuna doğrudan gitmez.
- **Tenant + Legal-Entity izolasyonu her sorguda** (server-resolved; cross-LE fail-closed → 404; INVENTORY post'unda cross-LE → 403 CROSS_LE_FORBIDDEN).
- **Shadow stock YASAK:** GRN miktarı yalnız INVENTORY `POST /movements` ile post edilir; GRN kendi balance kolonu tutmaz, yalnız `inventoryTransactionId` referansı saklar.
- **Idempotent posting** (`Idempotency-Key`); replay'de mükerrer INVENTORY hareketi YOK (aynı key → orijinal `transactionId`).
- **Reversal via INVENTORY** (`REVERSAL`/`SUPPLIER_RETURN`) — GRN kaydı **edit edilmez**; düzeltme yeni reverse hareketiyle (append-only, DEC-INV-07).
- Soft delete (`IsDeleted`/`DeletedAt`). Mongo V3 GUID subtype-4.
- Money/quantity = `Decimal` (string), **float YASAK**.
- **Revizyon 2 — toplu silme yolu (DL-5; CT kararı 2026-11-30):** paket doğrudur, **kod düzeltilir**: servis toplu silmeyi `POST /api/grn/bulk-delete` yolunda sunar (§3, ASSUMPTION-GRN-03); bugünkü `DELETE /api/grn/bulk` (`GrnController.cs:94`) kalkar. Davranış değişmez: soft delete, `procurement.grn.bulk-delete` izni, kiracı + şirket süzgeci, istek ve yanıt şekli aynıdır; `BulkDeleteGrnCommand` değişmez (denetim durumu §21). Diten.Web çağrıları aynı dilimde yeni yola çevrilir (`Views/Procurement/Grn/Index.cshtml:34-35`, `wwwroot/assets/js/Procurement/Grn/index.js:363` — ölçüm `origin/main` `2cea20b67`); başka çağıran dilim başında `git grep` ile ölçülür. Yol `grn-event.openapi.yaml`'da yoktur (ASSUMPTION-GRN-03): sözleşme değişmez. Kararın doğrulayıcıya ve MOD-0142-FU01 metnine etkisi §19 ve §20'dedir.

## 9. Layout & Shell Contract
- `shell: tenant` → tüm `Views/Procurement/Grn/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` **AÇIKÇA**.
- View klasörü: `Views/Procurement/Grn/` · Frontend route: `/Grn`; alt sayfalar `/Grn/Create`, `/Grn/Edit/{id}`, `/Grn/Details/{id}`. **Revizyon 2 (CT kararı 2026-11-30):** rota koda göre düzeltildi (§3); ilk sürüm `/Procurement/Grn` yazıyordu.

## 10. Backend File Convention
Golden Reference **Compact** birebir: `Features/Grn/` altında Commands/, Queries/, Handlers/CommandHandlers/, Handlers/QueryHandlers/, Validators/, `GrnModels.cs`. Naming: Command/Query record; Handler/Validator class **suffix YOK** (`RecordGrnHandler`, `RecordGrnValidator`, `GetGrnByIdHandler`). INVENTORY/TRACE çağrıları Persistence/Infrastructure katmanındaki contract client'ları üzerinden (iç tip paylaşımı yok, yalnız contract).

## 11. Frontend File Contract
Compact seti: `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml` (`data-dt-standard="v2"`), `_IndexL10n.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `_Form.cshtml` (başlık + satır grid), `GrnIndex.cs` + `index.js` + `index.l10n.js`. **YASAK:** `_CreateEditOffcanvas`, `_DetailsQuickView` (compact). L10n: tenant modülü → **7 dil** (en, tr, fr, es, zh, ar, ru).
- **Revizyon 2 (DL-2):** servis hata kodu kullanıcıya ham gösterilmez. Kod → RESX anahtarı eşlemesi Web denetleyicisinde (`InvoiceMatchController` deseni: eşleme sözlüğü + genel hata metnine düşüş) ve `details.js` / `index.js` hata yollarında yapılır; metinler `Resources/Views/Procurement/Grn/` altındaki yedi dosyadan gelir.
- **Revizyon 2 (DL-3):** `Create.cshtml`, `Edit.cshtml` ve `Details.cshtml` de izin kapısı taşır (`@inject Diten.Web.Services.IPermissionSnapshot Perms`; izin yoksa yalnız `<partial name="_AccessDenied" … />` + `return;` — emsal `Views/Manufacturing/Boms/{Create,Edit,Details}.cshtml`). Liste ve Details düğmeleri izne göre çizilir. Edit sayfası dosya seti gereği kalır ama GRN düzenlenmez (§8) ve sayfa kaydetmez; listedeki "Düzenle" satır eylemi **gizlenir** (M-3).
- **Revizyon 2 (DL-5):** `_DataTable.cshtml` `data-dt-data-mode="server"` beyan eder ve ortak `<partial name="_TableSkeleton" />` parçasını kullanır; `index.js` `DitenDataTable.createList({ dataMode: 'server', … })` ile kurulur (sayfa `serverSide`, `ajax.data`, `ext.search` yazmaz); dışa aktarma sunucu modundadır (BL-452). Kural: `.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi".

## 12. Validation Rules
| Field | Required | Rule | DB | Pre-check |
|---|---|---|---|---|
| WarehouseId | Evet | consumed LOCATION; boş değil | — | LOCATION contract |
| Lines | Evet | ≥1 satır | — | — |
| Line.ItemId | Evet (satırda) | uuid; MOD-0290'da mevcut (fail-closed) | — | PRODUCT-MASTER doğrulama |
| Line.SkuId | Evet (satırda) | uuid; MOD-0290 | — | PRODUCT-MASTER doğrulama |
| Line.SkuLevel | Evet (satırda) | enum(Gsku/Lsku/FinishedGood) | — | — |
| Line.Quantity | Evet (satırda) | Decimal-string `^-?\d+(\.\d+)?$`, >0; **float YASAK** | — | — |
| Line.UomId | Evet (satırda) | boş değil | — | — |
| Line.ToStockStatus | Evet (satırda) | enum(AVAILABLE/QUALITY_INSPECTION/QUARANTINE) | — | — |
| IdempotencyKey | Evet (header) | boş değil; replay-safe | Unique (Tenant+LE) | ExistsByIdempotencyKeyAsync |

## 13. Failure Path to Verify
- **Unknown item/SKU** (MOD-0290'da yok) → 422 `UNKNOWN_ITEM` + GRN post edilmez (fail-closed, silent-pass YOK) + INVENTORY hareketi oluşmaz.
- **Unknown location** → 422 `UNKNOWN_LOCATION` + post yok.
- **Idempotency replay** (aynı `Idempotency-Key`) → orijinal `GrnResponse`/`transactionId`; **mükerrer INVENTORY hareketi YOK**, ikinci balance artışı YOK.
- **Cross-LE posting** → 403 `CROSS_LE_FORBIDDEN` (INVENTORY seam) + GRN başka LE'ye yazamaz.
- **Unauthorized actor** (izin yok) → 403 + action disabled (UAS-001: iskelet çizilmez, yönlendirme yok).
- **Cross-tenant/LE okuma** → 404 (sızıntı yok).
- **Unknown GRN** (getGrn) → 404 `UNKNOWN_GRN`.
- **Revizyon 2 — yetkisiz sayfa (DL-3; UAS-001):** `procurement.grn.read` izni olmayan oturumlu kullanıcı `/Grn`, `/Grn/Edit/{id}` ya da `/Grn/Details/{id}` açarsa, `procurement.grn.create` izni olmayan `/Grn/Create` açarsa (adresler koddaki Web rotalarıdır — §3, §9) → kabuk içinde **yalnız** erişim reddi açıklaması; başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır.
- **Revizyon 2 — okunamayan kayıt (DL-3):** kayıt yok, silinmiş, başka şirketin ya da başka kiracının → Edit / Details listeye **yönlendirmez**; aynı adreste, kabuk içinde "kayıt bulunamadı" açıklaması (HTTP 404). İzni olmayan kullanıcı aynı adreste erişim reddi görür: "yetki yok" ile "kayıt yok" ayırt edilir, kaydın varlığı sızmaz.
- **Revizyon 2 — ham hata kodu (DL-2):** servis `errors` dizisi, istisna iletisi ya da kod (`UNKNOWN_ITEM`, `INVALID_STATE`, …) ekrana çıkmaz; eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; 403 yanıtı erişim reddi metnidir.
- **Revizyon 2 — kiracılar arası erişim (DL-4):** kiracı A'nın GRN'i kiracı B kullanıcısıyla okuma, liste, ters kayıt ve silmede → 404 / listede yok — gerçek ana makine ve gerçek Mongo ile ölçülür (ilk sürümde yalnız şirketler arası durum sahte depoda ölçülüyordu).

## 14. Authorization Convention
- Policy: `[Authorize]` (tenant actor).
- Permission format (PKS-001, lowercase-dotted, ≥3 segment): `procurement.grn.{action}`.
- Actions: read, create, delete, bulk-delete, reverse (**ASSUMPTION-GRN-02**).
- Actor: tenant_user (procurement/receiving rolü); server-side `[HasPermission]` zorunlu.
- **Revizyon 2 (DL-3) — sayfa ve düğme izinleri (görüntüleme kararı; yetkinin tek kaynağı servis `[HasPermission]` olarak kalır, UAS-001 §4):** liste, Edit ve Details sayfaları `procurement.grn.read`; Create sayfası `procurement.grn.create`. Düğmeler: Yeni → `procurement.grn.create`; Sil → `procurement.grn.delete`; Toplu sil → `procurement.grn.bulk-delete`; Details "Ters kayıt" → `procurement.grn.reverse`. Bu revizyon izin anahtarı eklemez ve değiştirmez. Toplu silme ucu yol değiştirirken (DL-5; §8) aynı `[HasPermission("procurement.grn.bulk-delete")]` denetimini taşır.

## 15. Gateway / API Routing Decision
- Karar: Gateway değişikliği **gerekli** (`/api/grn` → 5065). `ocelot.json` protected; bu pack yazmaz — explicit Upstream/Downstream + OPTIONS içeren **integration-agent task**'ı olarak ayrı yürütülür. GRN'in çağırdığı `/api/inventory/movements` route'u MOD-0173 tarafında (mock/gerçek); procurement yalnız consumer.
- **Revizyon 2 (ölçüm, `origin/main` `2cea20b67`):** `ocelot.json` `/api/grn` ve `/api/grn/{everything}` rotalarını GET / POST / PUT / PATCH / OPTIONS / DELETE ile 5065'e taşır; DL-5'in liste parametreleri sorgu dizgisidir, yeni rota gerektirmez; `POST /api/grn/bulk-delete` (DL-5; §8) `/api/grn/{everything}` rotasının POST fiiliyle taşınır. Dilim başında yeniden ölçülür; rota eksikse integration-agent işi açılır, bu paket `ocelot.json` yazmaz. Tarayıcı betiği servis portunu (5065) çağırmaz.

## 16. Acceptance Criteria
- [ ] `POST /api/grn` idempotent create → 201 `GrnResponse`; her satır INVENTORY `POST /movements` (`GOODS_RECEIPT_PO`) ile post edilir ve `inventoryTransactionId` GRN satırında saklanır.
- [ ] **Shadow stock yok:** GRN hiçbir yerde kendi stok balance kolonu tutmaz; miktar yalnız INVENTORY'de artar (E5 kanıt: INVENTORY `getBalance`/`transactions` GRN post'unu gösterir, GRN kaydında balance alanı YOK).
- [ ] **G2A golden flow segmenti:** `PO → GRN → 0173 inventory posting → invoice 3-way match` — GRN'in **gerçekten 0173'e (mock/gerçek) post ettiği** kanıtlanır (idempotent, L3, evidence **E4** state-changing + **E5** cross-module GRN→INVENTORY seam). Replay ikinci hareket üretmez.
- [ ] `GoodsReceived` event yayınlanır (0143/0175 tüketir); event payload contract `GoodsReceivedEvent` şekliyle (`inventoryTransactionId` dahil).
- [ ] Fail-closed: unknown item → 422 `UNKNOWN_ITEM`; unknown location → 422 `UNKNOWN_LOCATION`; INVENTORY erişilemezse post yok (silent-pass YOK).
- [ ] Reverse (**ASSUMPTION-GRN-02**): INVENTORY `REVERSAL`/`SUPPLIER_RETURN` ile; GRN edit edilmez, Status→Reversed; balance düzeltmesi INVENTORY'de.
- [ ] Tenant+LE izolasyon: cross-LE 404 (okuma) / 403 (post); unauthorized 403 (UAS-001).
- [ ] GRN-EVENT contract yüzeyi (`recordGrn`/`getGrn`) **değişmeden** yanıt verir (FROZEN v1; additive-only).
- [ ] Tüm `Views/Procurement/Grn/*.cshtml` → `Layout = "_LayoutTenantShell"` açık; `verify_datatable_page.py --area Procurement --module Grn --reference compact` PASS. **(Revizyon 2, M-3):** doğrulayıcı çıkışı DL-5 sonunda ölçülür; ortak `personalization-client.js` kaynaklı satır **bilinen sapma (ortak dosya)** olarak kaydedilir ve bu maddenin dışındadır — ayrıntı aşağıdaki DL-5 maddeleri.
- [ ] RESX 7-dil parite PASS.
- [ ] **(DL-2; Revizyon 2; WP-PROC-COMMON-01 AC-B1)** Grn ekranında (form gönderimi, Details eylemleri, listede silme ve toplu silme) servis hata kodu kullanıcıya **ham gösterilmez**; servisin bu ekran için döndürdüğü her kod — ölçüm: `CONFLICT`, `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_GRN`, `UNKNOWN_ITEM`, `UNKNOWN_PO`, `VALIDATION_FAILED` — `Resources/Views/Procurement/Grn/` altında 7 dilde (en, tr, fr, es, zh, ar, ru) bir anahtara eşlenir. Dilim başında servis yeniden ölçülür; o gün dönen her kod eşlenir.
- [ ] **(DL-2; Revizyon 2; AC-B3)** Eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; istisna iletisi ve kod ekrana çıkmaz; 403 yanıtı erişim reddi metnidir. `details.js` ve `index.js` hata yolları `errs.join` ile ham metin birleştirmez.
- [ ] **(DL-2; Revizyon 2; AC-B4)** Her hata anahtarı yedi RESX dosyasında vardır ve İngilizce dışındaki altı dilde değeri İngilizcesinden farklıdır (koruma testi).
- [ ] **(DL-2; Revizyon 2; AC-B2)** `SUPPLIER_NOT_TRANSACTABLE` (422; MOD-0140 DL-6, M-1) GRN uçlarından **dönmez** — mal kabul tedarikçiyi doğrulamaz (MOD-0140 §8 "kapsam dışı"); bu ekrana o kod için metin yazılmaz. Kod başka bir kararla GRN uçlarına gelirse eşlenmeyen kod kuralı (genel hata metni) uygulanır ve metin o kararın işidir.
- [ ] **(DL-3; Revizyon 2; AC-A1)** Create, Edit ve Details sayfaları, §14'teki sayfa iznini taşımayan oturumlu kullanıcıya kabuk içinde **yalnız** `_AccessDenied` çizer: başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır. Liste sayfasının bugünkü kapısı korunur.
- [ ] **(DL-3; Revizyon 2; AC-A2)** Okunamayan kayıt (yok, silinmiş, başka şirketin, başka kiracının) için Edit / Details listeye yönlendirmez; aynı adreste "kayıt bulunamadı" açıklaması çizer (HTTP 404). İzinsiz kullanıcıya önce erişim reddi uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A3)** İzni olmayan eylemin düğmesi çizilmez: Yeni (`procurement.grn.create`), Sil (`procurement.grn.delete`), Toplu sil (`procurement.grn.bulk-delete`), Details "Ters kayıt" (`procurement.grn.reverse`).
- [ ] **(DL-3; Revizyon 2; M-3)** Listedeki "Düzenle" satır eylemi çizilmez (Edit sayfası kaydetmez; GRN düzenlenmez — §8). Edit sayfası adresle açılırsa `procurement.grn.read` kapısı ve "kayıt bulunamadı" kuralı uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A4)** Servis `[HasPermission]` denetimi değişmez ve tek yetki kaynağıdır: görünüm kapısı kaldırılsa da servis 403 döner.
- [ ] **(DL-3; Revizyon 2; AC-A5)** Erişim reddi ve "kayıt bulunamadı" metinleri 7 dilde RESX'ten gelir; ekranda `403`, `Forbidden`, `Permission denied` geçmez.
- [ ] **(DL-4; Revizyon 2; AC-D1)** GRN'in her HTTP ucu (`GET /api/grn`, `GET /api/grn/{grnId}`, `POST /api/grn`, `POST /api/grn/{grnId}/reverse`, `DELETE /api/grn/{grnId}` ve toplu silme ucu — o gün kodda olan yol: DL-5 birleşmeden önce `DELETE /api/grn/bulk`, birleştikten sonra `POST /api/grn/bulk-delete`) için: gereken izin olmadan istek **403**, izinle başarı — gerçek ana makine (`ProcurementApiFactory`), gerçek izin denetimi.
- [ ] **(DL-4; Revizyon 2; AC-D2)** Kiracı A'nın GRN'i kiracı B kullanıcısıyla okuma, liste, ters kayıt ve silmede **404** / listede yok; şirket A'nın GRN'i aynı kiracının şirket B kullanıcısıyla aynı sonuç. **Gerçek Mongo** (`ProcurementMongoReplicaSet`), sahte depo değil.
- [ ] **(DL-4; Revizyon 2; AC-D3)** Soft delete gerçek Mongo'da: silinen GRN listede ve tekil okumada yok; belge koleksiyonda `IsDeleted` / `DeletedAt` ile durur (hard delete yok).
- [ ] **(DL-4; Revizyon 2; AC-D4)** Testler 27017–27021 ve ≥ 49152 portlarına ve ortak geliştirme Mongo'suna bağlanmaz; `DITEN_TEST_MONGOD` yoksa kırmızıdır (atlanmaz).
- [ ] **(DL-4; Revizyon 2; AC-D5)** Mevcut sahte depolu testler (`Grn/GrnBackendTests.cs`) silinmez ve değiştirilmeden yeşil kalır.
- [ ] **(DL-5; Revizyon 2; AC-C1)** `data_mode: server` üç yerde aynıdır: bu paketin künyesi, `<table data-dt-data-mode="server">` ve sayfa betiği (`createList({ dataMode: 'server' })`).
- [ ] **(DL-5; Revizyon 2; AC-C2)** `_DataTable.cshtml` ortak `_TableSkeleton` parçasını kullanır (eski iskelet bloğu yok).
- [ ] **(DL-5; Revizyon 2; AC-C3)** GRN listesi 50'den fazla kayıtta bütün kayıtlara sayfalama, arama ve sıralamayla ulaşır: liste ucu `start` / `length` / `search` / `orderBy` / `orderDir` alır ve `{ items, total, filteredTotal }` döner; `total` ve `filteredTotal` kiracı + şirket (`TenantId` + `LegalEntityId`) süzgeçli ve silinmemiş kayıtlardan sayılır (başka kiracının ve başka şirketin kaydı ne satırlarda ne sayımlarda yer alır; `read` izni olmadan 403); `orderBy` beyaz liste dışı ve `orderDir` geçersiz → 400; `length` 1…500; dışa aktarma eşleşen bütün satırları verir (BL-452); parametresiz çağrı bugünkü şeklini korur (yalnız ekleme). Liste ucu için sözleşme satırı bu pakette eklenmez (MOD-0142-FU01'in GRN-EVENT sözleşme PR'ına bırakıldı — CT kararı 2026-11-30); parametreler servis testleriyle sabitlenir.
- [ ] **(DL-5; Revizyon 2; CT kararı 2026-11-30 — toplu silme yolu)** Servis toplu silmeyi `POST /api/grn/bulk-delete` yolunda sunar (paket §3): `procurement.grn.bulk-delete` izni olmadan **403**; izinle seçilen GRN'ler soft delete olur (`IsDeleted` / `DeletedAt`; hard delete yok); başka kiracının ya da başka şirketin GRN kimliği silinmez ve varlığı sızmaz (o kayıt değişmez — bugünkü davranış korunur; gerçek ana makine + gerçek Mongo ile ölçülür); istek ve yanıt şekli öncekiyle aynıdır. Eski `DELETE /api/grn/bulk` rotası kodda kalmaz (kaynak ölçümü: servis `GrnController.cs` içinde `HttpDelete("bulk")` 0 satır) ve o adrese giden istek hiçbir kaydı silmez (kod okumasına göre tekil silme rotasına `{grnId}` = `bulk` olarak düşer ve 404 döner; testle sabitlenir). Diten.Web toplu silme eylemi yeni yolu çağırır (`Index.cshtml` `Endpoint` / `Method`, `index.js`); onay kutusu, başarı ve hata metinleri bugünkü 7 dilli anahtarlardır (yeni metin yok). DL-4'ün toplu silme testleri aynı dilimde yeni yola çevrilir (silinmez).
- [ ] **(DL-5; Revizyon 2; AC-C4)** Doğrulayıcı Grn ekranında koşulur; kalan her sapma numaralı listeyle rapora yazılır. Ortak `personalization-client.js` kaynaklı satır (referans ekran `DevEnablement/GoldenReferenceCompact`'ta da çıkar) modülün test kaydına **"bilinen sapma (ortak dosya)"** olarak yazılır (M-3); bu paket o dosyayı yazmaz. Sessiz düzeltme ve sessiz atlama yok (BL-440).
- [ ] **(DL-5; Revizyon 2; toplu silme yolunun doğrulayıcıya etkisi)** Yol `bulk-delete` olduktan sonra doğrulayıcının toplu silme satırı (`verify_datatable_page.py:1587-1589`: `index.js` içinde `/bulk` ile biten adres arar) bu ekranda ölçülür; kırmızıysa numaralı listede gösterilir ve sahibe sorulur (BL-440) — sessiz düzeltme ve sessiz atlama yok; doğrulayıcı ve `.antigravity/**` bu paketle yazılmaz (§20).
- [ ] **(DL-2…DL-5; Revizyon 2; AC-O1, AC-O2)** Her dilimde: Procurement tam suite (süzgeçsiz), mimari testler, `frontend/Diten.Web.Tests` ve Web vitest — dilim başına göre yeni kırmızı yok, atlanan Mongo testi yok; `git diff --stat` ile dokunulan her dosya bu paketin §5 kapsamındadır.

## 17. Test Expectations
- Unit: validator (missing warehouse/lines, invalid quantity/decimal, empty idempotency-key), handler (recordGrn map → MovementRequest, reverse).
- Integration: tenant isolation (cross-LE 404/403), soft-delete, **idempotency replay (mükerrer INVENTORY hareketi YOK)**, fail-closed unknown item/location.
- **Cross-module (E5):** GRN→INVENTORY seam — GRN post'u INVENTORY mock/gerçek `POST /movements`'a `GOODS_RECEIPT_PO` gönderir, `inventoryTransactionId` döner ve saklanır; **GRN'de shadow balance olmadığı** doğrulanır (INVENTORY `getBalance` tek gerçek).
- Contract: `grn-event.openapi.yaml` mock (Prism) ile producer uyumu; `inventory-bundle.openapi.yaml` mock ile consumer seam uyumu (redefine YOK).
- Frontend: browser smoke + DataTable verifier PASS.
- Build: ProcurementService + frontend + gateway 0-error.
- **Revizyon 2 — DL-2 (hata kodu):** `frontend/Diten.Web.Tests/Procurement/` altında Grn hata eşleme testi (emsal `InvoiceMatchErrorL10nTests`: kod → anahtar, eşlenmeyen kod, 403, JSON olmayan gövde, taşıma hatası, 7 dilde anahtar ve çeviri); betik hata yolu için vitest ya da kaynak ölçüm testi. Sabotaj (üretim kodunda tek değişiklik → kırmızı): SB-1 eşleme sözlüğünden bir kod silinir; SB-2 bir dilin RESX'inden bir hata anahtarı silinir; SB-3 `details.js`'te ham `errs.join` geri konur; SB-4 istisna iletisi `ModelState`'e yazılır.
- **Revizyon 2 — DL-3 (UAS-001):** gerçek denetleyici + gerçek görünüm testi (emsal `frontend/Diten.Web.Tests/Controllers/LskuAccessDeniedTests.cs`): Create / Edit / Details × izinsiz kullanıcı; okunamayan kayıt; yalnız `read` izinli kullanıcıda düğmeler; "Düzenle" eylemi yok. Sabotaj: SA-1 `Create.cshtml`'den kapı silinir; SA-2 denetleyicide `RedirectToAction(nameof(Index))` geri konur; SA-3 Yeni düğmesinin izin koşulu silinir; SA-4 Edit kapısı koşulsuz yapılır; SA-5 "Düzenle" eylemi geri konur. UAS-001 §8 gereği ayrıca **canlı** denenir (gap planı T-3, T-4, T-5).
- **Revizyon 2 — DL-4 (gerçek ana makine):** `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Grn/` altında ana makine testleri (`ProcurementApiFactory.ClientFor(tenant, company, user, permissions, superAdmin)`, `ProcurementMongoReplicaSet`): izin matrisi, kiracı ve şirket izolasyonu, soft delete. Sabotaj: SD-1 depo süzgecinden `TenantId` çıkarılır → kiracılar arası testler; SD-2 `LegalEntityId` çıkarılır → şirketler arası testler; SD-3 bir denetleyici eyleminden `[HasPermission]` silinir → o ucun 403 testi; SD-4 silme belgeyi gerçekten siler → soft delete testi; SD-5 liste sorgusundan silinmiş kayıt süzgeci çıkarılır → "silinen kayıt listede yok" testi.
- **Revizyon 2 — DL-5 (liste):** servis testleri (sayfalama, arama, sıralama beyaz listesi 400, sayım kiracı + şirket süzgeçli, parametresiz çağrı eski şekil) + doğrulayıcı çıktısı. Sabotaj: SC-1 sayım sorgusundan `TenantId` çıkarılır; SC-2 `orderBy` beyaz listesi kaldırılır; SC-3 `_DataTable`'dan `data-dt-data-mode` silinir. Toplu silme yolu (CT kararı 2026-11-30): SC-4 `POST /api/grn/bulk-delete` ucundan `[HasPermission]` silinir → 403 testi; SC-5 toplu silme belgeyi gerçekten siler → soft delete testi; SC-6 depo süzgecinden `TenantId` (ayrı koşuda `LegalEntityId`) çıkarılır → "başka kiracının / şirketin GRN'i silinmez" testi; SC-7 eski `HttpDelete("bulk")` eylemi geri konur → kaynak ölçüm testi.
- **Revizyon 2 — sabotaj kanıtı:** her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz. Komutlar ve Mongo kuralı (`DITEN_TEST_MONGOD`; 27017 kullanılmaz; aynı anda ikinci Procurement suite koşusu yok): `WP-PROC-COMMON-01` Bölüm 8.

## 18. Ready-for-dev Checklist
- [ ] Golden Reference Compact okundu
- [ ] Frontmatter tam (service/shell/golden_reference/entity_base)
- [ ] Layout & Shell Contract Razor Layout açık
- [ ] Backend/Frontend file convention golden reference ile birebir
- [ ] Validation her field için yazılı
- [ ] Failure Path ≥4 senaryo (unknown item/location, idempotency replay, unauthorized, concurrency/cross-LE) + cross-tenant
- [ ] Authorization permission listesi + policy + actor
- [ ] Gateway routing kararı (integration-agent task)
- [ ] Acceptance test edilebilir + G2A zincirinde GRN→0173 post rolü (E4/E5) + shadow-stock-yok kanıtı
- [ ] Test expectations build/verifier/RESX/smoke/contract-mock + cross-module seam kapsıyor
- [x] DCP-010 approved + bu pack ready-for-dev onayı (Ali, 2026-09-17; kod kapısı AÇIK)
- [ ] **Revizyon 2:** CT-APR-02 bağımsız incelemesi (yazardan ayrı oturum) + CT-APR-01 onay satırı (Ali, `GMG-ERP`; HIGH; yazan ≠ onaylayan) main'de ve `scripts/pack_approval.py check` bu sürümün sha256'sı için "onaylı" — bundan önce DL-2…DL-5 kodu başlamaz
- [ ] **Revizyon 2:** `data_mode: server` + `screens` künyede; `## 21. Audited Events`, `## Teslim dilimleri` ve `## Revizyon geçmişi` yazılı

## 19. Implementation Notes
DCP-010 §8 sırasında W-2 dilimi (0140→0145→0141→**0142**→0143→0144). **Progressive integration:** GRN, frozen INVENTORY-BUNDLE'a post eder — mock şimdi (`prism mock inventory-bundle.openapi.yaml`), gerçek MOD-0173 sonra; contract sınır olduğu için GRN kodu değişmez (AD-2/§8). GRN-EVENT OWNED-FROZEN v1; şekli değiştirilmez, gerekirse additive-only. Kritik tasarım kuralı: GRN **doküman + dönen `inventoryTransactionId`** sahibidir, **stok gerçeği değil** — envanter tek SoR MOD-0173. INVENTORY `MovementRequest.sourceModule=MOD-0142`, `sourceType=GOODS_RECEIPT`, `sourceDocumentId=GrnId`, `sourceLineId=poLineId` map edilir (contract örneğiyle uyumlu).

**2026-11-30 — Revizyon 2: ortak dar revizyon (WP-PROC-COMMON-01).**
- Girdi ve süreç: başlıktaki Revizyon 2 ve onay notu. Yazar CT (`bestepullukcu-alt`); onaylayan Ali (`GMG-ERP`); bu kayıtla onay / inceleme satırı yazılmadı. Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0142 --name "Receiving (GRN)"` → `OK … proven against Blueprint/registry` (2026-11-30). Yerinde tamamlamadan sonra aynı ön kontrol ve `scripts/pack_readiness.py … --base origin/main` yeniden koşuldu (2026-11-30): kimlik `OK`, hazırlık 0 ENGEL / 0 ÖNEMLİ. Yeni MOD kimliği açılmadı.
- `data_mode: server` gerekçesi: mal kabul kiracının sınırsız ekleyebildiği varlıktır (`module-pack-standard.md` §3 "Veri modeli kararı"). Bugünkü durum (ölçüm): liste istemci tablosudur, liste işleyicisi 50'lik imleçli sayfa döner (`GetGrnListHandler.cs:12`), `index.js` imleci okumaz — kod okumasına göre 51. kayıttan sonrası listede görünmez (canlı turda doğrulanır). `screens` satırı, doğrulayıcının paketi ekran klasör adıyla (`Grn`) bulması içindir: paket adı klasör adına eşit değildir (`verify_datatable_page.py` `find_pack_data_mode`).
- Ara durum: `data_mode` künyeye yazıldığı için DL-5 bitene kadar doğrulayıcı sunucu modu denetimlerini de kırmızı verir (sayfa bugün istemci modunda ve beyansız). Bu beklenen ara durumdur; DL-5 kapatır.
- Bilinen sapma — ortak dosya (M-3): doğrulayıcının `personalizationClient` kiracı başlığı satırı `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js` dosyasından gelir ve referans ekranın kendisinde de çıkar (`WP-PROC-COMMON-01` Bölüm 4.3). Bu paket onu kapatmaz; modülün test kaydına "bilinen sapma (ortak dosya)" yazılır.
- Web rotası (CT kararı 2026-11-30): §3 ve §9 koda göre düzeltildi — koddaki Web denetleyicisi `[Route("Grn")]` taşır (ölçüm: `origin/main` `2cea20b67` ve HEAD) ve hat dalındaki manifest `/Grn`, `/Grn/Create`, `/Grn/Edit/{id}`, `/Grn/Details/{id}` kaydeder; "bilinen sapma" kaydı kaldırıldı. Liste betiği bugün doğrudan-Gateway profilindedir (`window.API.procurement` + `/api/grn`); DL-5 bu profili değiştirmez (proxy profiline geçiş ayrı karardır — `WP-PROC-COMMON-01` Soru 3).
- Toplu silme yolu (CT kararı 2026-11-30; gap planı O-9): **paket doğrudur, kod düzeltilir** — §3 ve §20 `POST /api/grn/bulk-delete` der; kod bugün `DELETE /api/grn/bulk` sunar (`GrnController.cs:94`). Düzeltme DL-5'tedir (§8, §16); DL-4 testleri o gün kodda olan yolu ölçer, DL-5 onları yeni yola çevirir. "Bilinen sapma" kaydı kaldırıldı. **Kararın ölçülen sonuçları** (inceleme ve onay öncesi CT'ye bildirildi; §20): (1) `.antigravity/rules/frontend-datatable-template.md:22` toplu silme çağrısını `/api/{module}/bulk` olarak tarif eder ve doğrulayıcı bunu ölçer (`verify_datatable_page.py:1587-1589`: `index.js` içinde `/bulk` ile biten adres arar) — yol `bulk-delete` olunca o satırın bu ekranda kırmızı vermesi beklenir; (2) referans ekran ve öteki beş satın alma ekranı `DELETE …/bulk` kullanır (`GoldenReferenceCompactController.cs:102`; `requisition-po.openapi.yaml:68,145`); (3) MOD-0142-FU01 paketi mevcut uçları sayarken `DELETE /api/grn/bulk` yazar (`:190-191`) — o paket bu revizyonda değiştirilmedi.
- `SUPPLIER_NOT_TRANSACTABLE` (M-1'in düzeltilmiş adı; `ct-owner-decisions-2026-11-30-04.md` §3): GRN uçları tedarikçiyi doğrulamaz, kod bu modülden dönmez. Sonradan kapanan tedarikçinin PO'suna mal kabul açık karardır (MOD-0140 §20) ve bu revizyonun dışındadır.
- Plan hizalaması: modülün plan satırı CT'ye verilmedi (plan dosyası depoda değildir); dilim tablosunda `plan kimliği yok` / `plan satırı yok` yazıldı, değer uydurulmadı.
- Ölçülmeyenler (kısmi inceleme): build ve test koşulmadı; canlı tur yapılmadı; `index.js` silme / toplu silme hata yolları ve depo sınıflarının Mongo süzgeçleri satır satır okunmadı — dilim başında ölçülür.
- Yerinde tamamlama (2026-11-30; yeni revizyon numarası açılmadı): Revizyon 2 incelenmeden önce yazarın açık soruları kapatıldı. CT kararları (2026-11-30): ekran rotası koda göre düzeltilir (`/Grn`); toplu silme yolunda paket değil kod düzeltilir; GRN liste ucu için sözleşme satırı bu pakette eklenmez (MOD-0142-FU01'in GRN-EVENT sözleşme PR'ına bırakılır); dilim numaralaması olduğu gibi kalır; künye `owner` / `branch` değişmez. Sahip kararı R-6 (ürün seçiciler için ikinci revizyon kabul) §20'dedir. Sahip kararları R-1…R-5 bu paketi değiştirmez: yeni izin yoktur (R-1), R-2…R-4 MOD-0141'in kurallarıdır ve bu revizyon hiçbir komutun davranışını değiştirmez (R-5 tetiklenmez — toplu silmede değişen HTTP yoludur, `BulkDeleteGrnCommand` değil; GRN komutlarının denetimi MOD-0142-FU01'dedir, §21).

## 20. Follow-up Items
- **ASSUMPTION-GRN-01:** GRN-EVENT contract "receiving exceptions" ve "match artifacts" SoR objelerini (domain-config §In-Scope) explicit şema olarak vermiyor; bu pack `ReceivingException` embedded modelini contract `Error` (UNKNOWN_ITEM/UNKNOWN_LOCATION) kodlarından türetir. Exception queue kalıcılık modeli freeze kapısında netleşir (additive-safe açıklık).
- **ASSUMPTION-GRN-02:** GRN-EVENT `status` enum'u `Reversed` içerir ama **reverse endpoint/permission** contract'ta tanımlı değil. `POST /api/grn/{grnId}/reverse` + `procurement.grn.reverse` additive olarak eklendi (INVENTORY `REVERSAL`/`SUPPLIER_RETURN` seam'i mevcut). Freeze owner review'da contract'a additive yazılır.
- **ASSUMPTION-GRN-03:** Permission seti `delete|bulk-delete` içeriyor ama contract yalnız `recordGrn`/`getGrn` tanımlar. Soft-delete endpoint'leri (`DELETE /api/grn/{grnId}`, `POST /api/grn/bulk-delete`) golden-reference compact deseni gereği additive eklendi; contract yüzeyi FROZEN v1 korunur.
- MOD-0143 Invoice-Match `GoodsReceived` event tüketimi (0143 pack) ve MOD-0175 QC dispozisyonu → ayrı modül.
- Gerçek MOD-0173 devreye girince mock→gerçek geçiş doğrulaması (contract sınırı, kod değişmez) → integration smoke follow-up.
- **Revizyon 2 — açık: toplu silme yolu kararının doğrulayıcıya ve MOD-0142-FU01'e etkisi (CT).** Karar bellidir: paket doğru, kod düzeltilir (CT kararı 2026-11-30; DL-5). Ölçülen sonuç (§19): yol `POST /api/grn/bulk-delete` olunca (1) `verify_datatable_page.py`'nin `/bulk` satırı ve `frontend-datatable-template.md:22` ile bu ekran ayrışır — doğrulayıcı ve kural `.antigravity/**` altındadır, değişikliği kullanıcı onayı ister; (2) bu ekran referans ekrandan ve öteki beş satın alma ekranından farklı yol kullanır; (3) MOD-0142-FU01 metni eski yolu sayar ve o paketin yazarınca hizalanmalıdır. Bu üçünün nasıl kapanacağı (doğrulayıcı satırının bu ekranda "bilinen sapma" sayılması, kural / doğrulayıcı değişikliği ya da kararın yeniden ele alınması) **CT'den beklenir**; DL-5'in toplu silme maddesi başlamadan önce yazılı kapatılır, dilimin öteki maddeleri bunu beklemez.
- **Revizyon 2 — GRN liste ucunun sözleşme satırı (takip; CT kararı 2026-11-30).** `GET /api/grn`, ters kayıt ve silme uçları `grn-event.openapi.yaml` 1.0.0'da yoktur (ASSUMPTION-GRN-02 / -03). Bu paket sözleşmeye satır **eklemez**: liste ucunun (DL-5'in sunucu modu parametreleriyle) sözleşmeye eklemeli yazılması MOD-0142-FU01'in GRN-EVENT sözleşme PR'ına (1.1.0) bırakılmıştır — iki iş aynı dosyada çakışmaz. O PR'a kadar liste parametreleri sözleşmesizdir; DL-5 onları servis testleriyle sabitler (§16). Not: MOD-0142-FU01 paketi bugün bu satırı saymaz (ölçüm: o pakette liste ucu geçmez, 0 satır); o PR'ın kapsamına alınması CT'nin takibindedir, bu paket MOD-0142-FU01 dosyasına dokunmaz.
- **Revizyon 2 — bağlı işler (bu paketin dilimi değil):** gerçek stok kaydı, `UNKNOWN_LOCATION`, `CROSS_LE_FORBIDDEN` ve GRN komutlarının denetimi → MOD-0142-FU01; ürün seçicisi ve gerçek ürün doğrulaması → `WP-PROC-PM-01` (geldiğinde bu pakete **ikinci revizyon** kabul edilir — sahip kararı R-6: "paket başına tek revizyon" yalnız bu tur içindir); hammadde / ambalaj (`Item`) seviyesinde mal kabul → MOD-0142-FU02 adayı (B-3).

## 21. Audited Events

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001), `module-pack-standard.md` Bölüm 10.1. Servisin denetim altyapısı (ölçüm, `origin/main` `2cea20b67`): `tests/architecture/audit-ledger/Diten.ProcurementService.md` `## İzler` tablosunda kabul edilmiş iz `procurement-merkezi-iletim` (yol `b`, BL-501 ortak iletici; MOD-0140 DL-3 ile geldi). **Revizyon 2 bu modüle yeni yazma komutu eklemez ve mevcut komutların davranışını değiştirmez** (DL-2…DL-5: ekran, çeviri, test, liste sorgusu; DL-5'te toplu silmenin HTTP yolu değişir, `BulkDeleteGrnCommand` değişmez — sahip kararı R-5 bu pakette tetiklenmez); bölüm, güncel standardın zorunlu bölümü olduğu için bugünkü durumu kaydeder.

| Komut | Olay adı (hedef) | Nesne (tür) | Yol | Bugünkü durum | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| RecordGrnCommand | `Create` · `GoodsReceipt` | GoodsReceipt | b (hedef) | işaretsiz — defterde "Bilinen borç" | — (istisna değil, borç) |
| ReverseGrnCommand | `LifecycleTransition` · `GoodsReceipt` | GoodsReceipt | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |
| DeleteGrnCommand | `Delete` · `GoodsReceipt` | GoodsReceipt | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |
| BulkDeleteGrnCommand | `Delete` · `GoodsReceipt` | GoodsReceipt | b (hedef) | işaretsiz — "Bilinen borç" | — (istisna değil, borç) |

- Borcun kapanışı bu paketin dilimlerinde değildir: dört komutun davranışını değiştiren ve onları işaretleyen iş MOD-0142-FU01'dir (o paketin §21'i; olay adları yukarıdaki hedeflerle aynıdır). FU01 gelene kadar bu modülün yazma komutları merkezi günlüğe kayıt bırakmaz — kabul kaydında adıyla yazılır (gap planı O-7).
- Bu revizyonun dilimleri defter dosyasına satır eklemez ve satır çıkarmaz.
- Okuma denetimi (AUD-001 §7): bu revizyon yeni okuma yüzeyi eklemez.

## Revizyon geçmişi

| Revizyon | Tarih | Değişiklik | Yazar | Onay |
|---|---|---|---|---|
| 1 | 2026-09-16 … 2026-09-17 | İlk sürüm: paket (`f3bfe1e02`), `ready-for-dev` (`fc9a8a099`), port 5062 → 5065 (`de174eb97`). LF sha256 `de649945…` | Cihan (commit yazarı) | Ali, 2026-09-17 (pakette yazılı: "Status guard"); onay ölçümü `WP-PROC-COMMON-01` künyesinde: "kural başlangıcından beri değişmedi, eski onay geçerli" (2026-11-30) |
| 2 | 2026-11-30 | Ortak dar revizyon (`WP-PROC-COMMON-01`): `data_mode` + `screens`; Repo Scope ek yolları; UAS-001 kapıları; hata kodu çevirisi (7 dil); gerçek ana makine testleri; liste sunucu modu (son dilim, M-3); `## 21. Audited Events`; `## Teslim dilimleri`. **Yerinde tamamlama (2026-11-30, incelemeden önce):** CT kararları işlendi — ekran rotasının koda göre düzeltilmesi, toplu silme yolunda kodun düzeltilmesi (DL-5), GRN liste ucu sözleşme satırının MOD-0142-FU01'e bırakılması; sahip kararı R-6 notu | CT (`bestepullukcu-alt`) | **Onaylanmadı** — onaylayan Ali (`GMG-ERP`); CT-APR-02 incelemesi ve CT-APR-01 onay satırı bekliyor |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek (teslim edilmiş ilk sürüm kapsamı): GRN kaydı / ters kayıt / silme komutları ve sorguları + Grn ekranı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E5 | plan kimliği yok | plan satırı yok |
| DL-2 | Hata kodu çevirisi (7 dil): ham kod gösterilmez | Repo Scope, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | UAS-001 yetki kapıları (Create / Edit / Details, düğmeler, yönlendirme yok) + kaydetmeyen "Düzenle" eyleminin gizlenmesi | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Gerçek ana makine testleri: izin matrisi 403, kiracı ve şirket izolasyonu 404, soft delete — gerçek Mongo | Repo Scope, Failure Path to Verify, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | Liste ekranının sunucu moduna taşınması — ortak düzeltmenin son dilimi (M-3) + toplu silme yolunun kodda paket yoluna çekilmesi (CT kararı 2026-11-30) | Repo Scope, Runtime Constraints, Frontend File Contract, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

- İş paketi eşlemesi (`WP-PROC-COMMON-01` Bölüm 3; numaralar farklıdır): bu paketin DL-2'si = iş paketinin DL-1'i (Parça B); DL-3 = DL-2 (Parça A); DL-4 = DL-3 (Parça D); DL-5 = DL-4 (Parça C). İş paketi beş pakette aynı numaralı dilimleri alır.
- DL-1 notu: 2026-09'da onaylanan kapsamdır ve kodu yazılmıştır; kabul kaydı yoktur (gap planı Bölüm 2: "Koşullu", MOD-0142-FU01'e bağlı ölçütler adıyla). E5, §16'daki GRN → INVENTORY ölçütünden gelir; gerçek stok kanıtı MOD-0142-FU01'dedir. Çekirdeğin denetim parçası bugün borçtur (§21).
- DL-2…DL-5 notu: Revizyon 2'nin onay satırı main'de olmadan başlamaz. Dilim numarası sıra değildir; sıra ve başlama kapıları iş paketindedir (MVP-2 sırası madde 3). DL-5 ortak düzeltmenin son dilimidir (M-3): DL-2, DL-3 ve DL-4 onu beklemez. Dilim numaralaması olduğu gibi kalır; M-3 okuması (sunucu modu DL-5 = ortak düzeltmenin son dilimi) bu şekilde teyit edildi (CT kararı 2026-11-30).
- Her dilim `origin/main`'den ayrı kısa dal ve ayrı PR'dır (P-5); push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.
- Kanıt seviyeleri: DL-2 ekranda görünen metindir (E3 + canlı tur T-2, T-7); DL-3, DL-4 ve DL-5 izin, kiracı ve kalıcı veri yüzeyine dokunur (E4).
- Plan sütunları: plan satırı CT'ye verilmedi; değer uydurulmadı (§19).
