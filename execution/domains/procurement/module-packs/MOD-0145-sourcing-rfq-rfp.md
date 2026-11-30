---
id: MOD-0145
name: Sourcing (RFQ/RFP)
domain: procurement
service: Diten.ProcurementService
shell: tenant
golden_reference: compact
data_mode: server
screens:
  - module: Sourcing
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
owner: procurement / control-tower
branch: feature/procurement-mvp-2
started: 2026-09-16
target: 2026-10-15
form_field_count: 14
---

# MOD-0145 — Sourcing (RFQ/RFP)

> **Status guard.** `ready-for-dev` — DCP-010 `approved` (Ali, 2026-09-16) + bu pack `ready-for-dev` (Ali, 2026-09-16) → kod yetkili (CAP-001 §7). runtime_code_allowed bu modül için AÇIK. DCP-010 §8 sıra: 0140 (done)→**0145 (FAZ 2 dilim 2, aktif)**→0141→0142→0143→0144.
> **Contract authority.** Entity alanları `docs/analysis/contracts/sourcing.openapi.yaml`'dan (x-owner MOD-0145) türetilir; uydurma yasak (K12), boşluklar `ASSUMPTION-...` ile işaretlenir. Supplier kimliği (0140) ve ürün/UoM kimliği (0290) **consume** edilir, yaratılmaz; bilinmeyen referans fail-closed.
> **Revizyon 2 (2026-11-30, WP-PROC-COMMON-01 + WP-0144-0145-STATES-01) — dar revizyon; ONAYLANMADI.** Girdi: sahip kararları P-1, P-2, P-4, P-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3) ve M-1 (düzeltilmiş hâli §3), M-3, M-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-04.md` §2, §3); ölçüm `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` (§4.5; O-1, O-4…O-6, O-9); taslaklar `execution/domains/procurement/work-packs/WP-PROC-COMMON-01-uas-errors-datatable-host-tests.md` Bölüm 5 ve `execution/domains/procurement/work-packs/WP-0144-0145-STATES-01-contract-and-rfx-missing-states.md` Bölüm 4 (R-6…R-12). **İki parça:** (A) ortak dar revizyon — `data_mode` + `screens`, Repo Scope ek yolları, UAS-001 kapıları, hata kodu çevirisi (7 dil) ve `SUPPLIER_NOT_TRANSACTABLE` tüketimi, gerçek ana makine testleri, liste sunucu modu (son ortak dilim, M-3); (B) modüle özel — eksik durum geçişleri: **teklif puanını yazan yüzey** (yeni `RecordBidEvaluation` komutu ve ucu; M-5: ayrı izin `procurement.sourcing.evaluate`), **`Evaluating`** (ilk puanla) ve ödülde RFx belgesine gömülü **`RfxAwarded`** kaydı. **Değişen yerler:** künye (`data_mode`, `screens`, `form_field_count` 13 → 14); §3, §4 (`Status`, `Bid.EvaluationScore`, `AwardDecision` satırları + sayım notu), §5–§8, §10–§20; yeni bölümler `## 21. Audited Events`, `## Revizyon geçmişi`, `## Teslim dilimleri`. **Yerinde değişen ölçütler:** §16 madde 4 (ödül ve denetim), madde 5 (yaşam döngüsü), madde 9 (doğrulayıcı); ASSUMPTION-SRC-02'nin yeni okuması §19'da. **Yeni adlar:** izin `procurement.sourcing.evaluate` (sahip kararı M-5); komut `RecordBidEvaluation`, uç yolu, şema adı `RfxAwardedEvent` ve sözleşme sürümü `sourcing.openapi.yaml` 1.1.0 → 1.2.0 (CT önerisi; onaylayanın onayıyla bağlayıcı). **Yeni hata kodu yok.** Künyedeki `owner` ve `branch` satırları değiştirilmedi (gap planı Bölüm 8 madde 8 açık). Ölçüm tabanı: `origin/main` `2cea20b67` (2026-11-30); manifest için hat dalı `aa3ea53d3`. Build ve test koşulmadı.
> **Onay notu (Revizyon 2).** Bu revizyon **onaylanmadı**. Yazar: CT (`bestepullukcu-alt`). Onaylayan: Ali (`GMG-ERP`) — yazan ≠ onaylayan; risk HIGH (yeni izin, yeni uç, sözleşme sürümü, kiracı yüzeyi; CT-APR-01). Bu sürümün CT-APR-02 bağımsız incelemesi ve CT-APR-01 onay satırı main'de "onaylı" ölçülmeden DL-2…DL-7 kodu ve sözleşme dosyası başlamaz. Kod yetkisi yalnız ilgili iş paketinin dilimleriyle sınırlıdır (`WP-PROC-COMMON-01`: DL-2…DL-5; `WP-0144-0145-STATES-01`: DL-6, DL-7; eşleme `## Teslim dilimleri`). Yukarıdaki "Status guard" satırı ilk sürümün teslim edilmiş kapsamını (DL-1) anlatır; bu revizyonun eklediği dilimlere kod yetkisi vermez. Bu metin commit, push ya da dağıtım izni değildir.

## 1. Module Summary
RFx (RFQ/RFP/RFI) → teklif (bid) → değerlendirme/skor → award (kazanan) SoR'u. Hedef kullanıcı: procurement sourcing operatörü + award onaylayan. Akış: RFx oluştur (Draft) → yayınla (Published) → davetli supplier'lar (0140 consume) teklif verir → skorla (Evaluating) → award (Awarded, kazanan bid). Award çıktısı MOD-0141 requisition/PO ve MOD-0144 contracting'e **downstream** beslenir. Blueprint W-3, Procurement Suite / P2P; Min Integration Contract = SOURCING-BUNDLE.

## 2. Ownership and Boundaries
- **In-scope:** RFx event (identity/type/status/closesAt/invited suppliers/lines), bid (supplier teklifi + satır fiyat/lead-time), evaluation score, award decision (kazanan bid + rationale + karar zamanı), RFx yaşam döngüsü (Draft/Published/Evaluating/Awarded/Closed/Cancelled).
- **Out-of-scope:** supplier master/onboarding (MOD-0140), ürün/UoM kimliği (MOD-0290/MDM), requisition/PO (MOD-0141, award downstream tüketici), procurement contract/clause (MOD-0144, award downstream tüketici), reverse auction / gelişmiş sourcing (follow-up), AP/ödeme (Finance/Treasury).
- **Owned contract:** `SOURCING` (`sourcing.openapi.yaml`, x-owner MOD-0145, x-min-contract SOURCING-BUNDLE). Tek yazıcı bu modül (K15); producer surface additive-only (K16).

## 3. Owned Objects
- **Entity:** `RfxEvent` (EntityBase) + `RfxLine` (embedded), `Bid` (EntityBase) + `BidLine` (embedded), `AwardDecision` (RfxEvent'e bağlı, embedded/1-1).
- **Commands:** CreateRfxEvent, PublishRfxEvent, SubmitBid, AwardRfxEvent, (soft) DeleteRfxEvent, BulkDeleteRfxEvent.
- **Queries:** GetRfxEventList, GetRfxEventById, GetBidList (rfxId'ye göre).
- **DTOs:** `sourcing.openapi.yaml` şemaları (RfxUpsert, RfxEvent, RfxLine, BidUpsert, Bid, BidLine, AwardDecision, RfxStatus, RfxType, Decimal, Error).
- **API endpoints (server `/api/sourcing`):** `POST/GET /events`, `GET /events/{rfxId}`, `POST /events/{rfxId}/publish`, `POST/GET /events/{rfxId}/bids`, `POST /events/{rfxId}/award`.
- **Frontend route:** `/Procurement/Sourcing` (tenant shell).
- **Permissions:** `procurement.sourcing.{read|create|publish|bid|award|delete|bulk-delete}`.
- **Revizyon 2 — komutlar:** + `RecordBidEvaluation` (yeni; DL-6; P-4, M-5). Kodda bugün olan altı komut: `CreateRfxEvent`, `PublishRfxEvent`, `SubmitBid`, `AwardRfxEvent`, `DeleteRfxEvent`, `BulkDeleteRfxEvent`. `AwardRfxEvent` DL-6 ile ödül anında `RfxAwarded` kaydını da yazar (§8).
- **Revizyon 2 — uçlar (yalnız ekleme):** `POST /api/sourcing/events/{rfxId}/bids/{bidId}/evaluation` (DL-6; `Idempotency-Key` zorunlu; gövde `{ evaluationScore }`). Silme uçları kodda ve sözleşme 1.1.0'da `DELETE /api/sourcing/events/{rfxId}` ve `DELETE /api/sourcing/events/bulk` olarak vardır. Liste ucuna DL-5 ile sunucu modu sorgu parametreleri eklenir.
- **Revizyon 2 — izinler:** + `procurement.sourcing.evaluate` — **yeni anahtar; ad sahip kararıdır (M-5)**. PKS-001: küçük harf, noktalı, üç kesim; `evaluate` Tier 3 (modüle özel) eylemdir ve bu paketle kaydedilir; `origin/main` ve hat dalında (`aa3ea53d3`) aynı anahtar yok (`git grep`, 0 satır). Puanı yazmak için gerekir; ödül kararı `procurement.sourcing.award` olarak kalır — değerlendiren ile ödül veren ayrılabilir, istenirse aynı role ikisi birden verilir. Puanı okumak mevcut `procurement.sourcing.read` yüzeyindedir.
- **Revizyon 2 — hata kodları:** yeni kod adı **yok**; yeni kurallar mevcut `INVALID_STATE` (409), `NOT_FOUND` (404) ve `VALIDATION_FAILED` (422) kodlarını döner. Tüketilen kod: `SUPPLIER_NOT_TRANSACTABLE` (422 — RFx oluşturmada davetliler için ve teklif vermede; kuralın sahibi MOD-0140 DL-6).

## 4. Entity Fields
| Field | Type | Rules | Index |
|---|---|---|---|
| RfxId | string (public code) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| Type | enum(RFQ/RFP/RFI) | required | — |
| Title | string | required, trim | text |
| Status | enum(Draft/Published/Evaluating/Awarded/Closed/Cancelled) | required, default Draft; server-driven geçiş. **Revizyon 2 (DL-6):** `Evaluating` ilk değerlendirme puanı yazılınca yazılır (§8); `Closed` ve `Cancelled` bu revizyonda da yazılmaz (§20) | — |
| ClosesAt | datetime | nullable | — |
| InvitedSupplierIds[] | string | nullable; her id 0140'ta doğrulanır (fail-closed) | — |
| Lines[] (RfxLine) | {itemId, quantity, uomId} | ≥1 satır; itemId→0290 (uuid) consume, quantity Decimal string (float YASAK), uomId→0290 consume | — |
| BidId | string (public code) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| Bid.SupplierId | string | required; 0140'ta doğrulanır (fail-closed); RFx invited listesinde olmalı | — |
| Bid.Lines[] (BidLine) | {itemId, unitPrice, leadTimeDays?} | itemId→0290 consume, unitPrice Decimal string (float YASAK), leadTimeDays int nullable | — |
| Bid.EvaluationScore | Decimal (string) | nullable; float YASAK; ≥ 0. **Revizyon 2 (DL-6; M-5):** `RecordBidEvaluation` ile yazılır (insan girer; aralık, ağırlık ve hesap kuralı yok — ASSUMPTION-SRC-03); `Bid` okumalarında döner. İlk sürüm metni: "Evaluating aşamasında set; okuma-yalnız yüzey" | — |
| AwardDecision | {awardedBidId, awardedSupplierId, rationale?, decidedAt} | awardedBidId required; awardedSupplierId server-resolve (bid'den); rationale nullable | — |
| RfxAwarded kaydı | gömülü, yalnız eklenen kayıt (RFx belgesinde) | **Revizyon 2 (DL-6):** ödül anında sunucu yazar; yük = ödül yanıtının mevcut alanları (`rfxId`, `awardedBidId`, `awardedSupplierId`, `rationale`, `decidedAt`) + kazanan teklifin `evaluationScore` değeri (varsa). Yeni alan uydurulmaz; emsal GRN'in gömülü `GoodsReceived` kaydı. Olay yolu (MOD-0035) bağlanınca yayınlanır | — |
| ContractVersion | string | response envelope (contract sürüm işareti) | — |
| SourceSystem/ExternalRef | string | nullable (DEC-INV-19 dış besleme) | — |
| TenantId, LegalEntityId | Guid | **server-resolved, payload'da YOK**; her sorguda filtre | Compound |
| Id, IsDeleted, DeletedAt, CreatedAt, UpdatedAt | (EntityBase/audit) | soft-delete zorunlu | — |

> `form_field_count: 13` > 8 → `golden_reference: compact`. Sayım (yalnız kullanıcı-giriş modül alanları; Id/TenantId/audit/DataTable kolonları hariç): RFx formu → Type, Title, ClosesAt, InvitedSupplierIds, RfxLine.itemId, RfxLine.quantity, RfxLine.uomId (7); Bid formu → SupplierId, BidLine.itemId, BidLine.unitPrice, BidLine.leadTimeDays (4); Award formu → awardedBidId, rationale (2) = **13**. **Revizyon 2:** değerlendirme girişi → evaluationScore (1) = **14** (paketin eylem formlarını sayan kendi kuralıyla; `golden_reference: compact` değişmez).

## 5. Repo Scope
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Sourcing/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Domain/**` (RfxEvent, Bid, AwardDecision entities)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/**` (repositories, Mongo index config)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/SourcingController.cs`
- `frontend/Diten.Web/Views/Procurement/Sourcing/**` + `wwwroot/assets/js/Procurement/Sourcing/**` + `Resources/Views/Procurement/Sourcing/**`
- **Revizyon 2 — ek yollar (yalnız DL-2…DL-7; dilim eşlemesi `## Teslim dilimleri`):**
- `frontend/Diten.Web/Controllers/SourcingController.cs` (Web denetleyicisi: hata kodu eşlemesi DL-2; yönlendirmenin kaldırılması ve "kayıt bulunamadı" yüzeyi DL-3; puan girişi proxy eylemi DL-7)
- `frontend/Diten.Web/Models/Procurement/Sourcing/**`
- `frontend/Diten.Web.Tests/Procurement/**` — beş paketin ortak klasörü; bu paket yalnız Sourcing ekranının test dosyalarını ve ortak erişim reddi test dosyasındaki (öneri adı `ProcurementAccessDeniedTests.cs`) Sourcing satırlarını yazar; mevcut `InvoiceMatchErrorL10nTests.cs` değişmez
- `frontend/Diten.Web/tests/**` — yalnız Sourcing ekranının yeni vitest dosyaları; mevcut ortak test dosyaları değişmez
- `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Sourcing/**`; ortak `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/TestInfrastructure/**` yalnız ekleme (mevcut üyeler değişmez; MOD-0140…0145 ortak kullanır)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/SourcingManifestProvider.cs` — dosya bugün yalnız hat dalında (`aa3ea53d3`), `origin/main`'de yok (gap planı O-8); main'e girdikten sonra ve yalnız DL-3 / DL-7'de yazılır
- `docs/analysis/contracts/sourcing.openapi.yaml` (§6: OWNED, yalnız eklemeli) — DL-5 (liste parametreleri) ve DL-6 (`recordBidEvaluation`, isteğe bağlı `RfxAwardedEvent` şeması, `SUPPLIER_NOT_TRANSACTABLE` notu)
- `tests/architecture/audit-ledger/Diten.ProcurementService.md` — yalnız "Ölçüm notları" metni ve `AwardRfxEventCommand` satırının `## Bilinen borç`'tan **çıkarılması** (DL-6; §21); listeye satır eklenmez

## 6. Protected Paths
- `.antigravity/**`
- `services/Diten.SupplyChainService/**`, `services/Diten.MdmService/**` ve diğer domain servisleri
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent owned — ayrı task)
- `frontend/Diten.Web/Views/Archive/**`, `Views/Shared/_Layout.cshtml`
- `docs/analysis/contracts/supplier.openapi.yaml` (CONSUMED reference — SUPPLIER, redefine YASAK), `product-master-bundle.openapi.yaml` (CONSUMED — MOD-0290 identity/UoM, redefine YASAK)
- `docs/analysis/contracts/sourcing.openapi.yaml` **OWNED** — bu modül yazar (additive-only, K16); consumed contract'lar salt-referans.
- **Revizyon 2:** ortak Web dosyaları — `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js`, `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js`, `frontend/Diten.Web/Views/Shared/**` (`_AccessDenied`, `_TableSkeleton`, `_PermissionBootstrap` kullanılır, yazılmaz), `frontend/Diten.Web/Resources/SharedResource.*.resx` ve Governance rol köprüsü (`Views/Governance/RoleAssignments/**`, `wwwroot/assets/js/Governance/RoleAssignments/**`). Bunlardan birinde değişiklik gerekirse (ör. rol ekranında nesne etiketi satırı) dokunmadan önce sorulur (XMC-001)
- **Revizyon 2:** öteki satın alma modüllerinin dosyaları (MOD-0140, MOD-0141, MOD-0142, MOD-0143, MOD-0144 görünümleri, betikleri, RESX'leri, handler'ları ve testleri). `CreateRfxEventHandler` ve `SubmitBidHandler` içindeki tedarikçi red kontrolü MOD-0140 DL-6'nın işidir; bu paketin dilimleri o kontrolü yazmaz ve değiştirmez. `PublishRfxEventHandler`, `SubmitBidHandler` ve `CreateRfxEventHandler` DL-6'da değişmez (teklif kapısı zaten `Published` ister; testle sabitlenir)

## 7. Dependencies
- **Backbone:** JWT/RBAC (MOD-0018), Audit (MOD-0021), Workflow/Approvals (MOD-0023, award onayı), Notification (MOD-0027, davet/award bildirimi), Reference Data (MOD-0048), Event Bus (MOD-0035, `RfxAwarded` yayını).
- **Consumed contracts:** `SUPPLIER` (MOD-0140 — `invitedSupplierIds`/`bid.supplierId` doğrulama, fail-closed), `PRODUCT-MASTER` (MOD-0290 — `itemId`/`uomId` doğrulama, fail-closed). Yalnız okur; yazıcı değildir.
- **Downstream consumers:** MOD-0141 Requisition/PO (award → PO kaynağı), MOD-0144 Contracting (award → sözleşme kaynağı).
- **Revizyon 2 — olay yolu:** servis bir olay yoluna (MOD-0035) bağlı değildir. `RfxAwarded` bu revizyonda **yayınlanmaz**; RFx belgesine gömülü, yalnız eklenen kayıt olarak yazılır ve olay yolu bağlanınca yayınlanır (emsal: GRN'in gömülü `GoodsReceived` kaydı, ASSUMPTION-GRN-EVENT). Yukarıdaki "`RfxAwarded` yayını" bağımlılığı yayın için geçerlidir.
- **Revizyon 2 — denetim altyapısı:** BL-501 ortak iletici serviste kayıtlıdır (`AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)`; defterde kabul edilmiş iz `procurement-merkezi-iletim`, yol `b` — MOD-0140 DL-3, `origin/main`). Yeni komut bu yola bağlanır (§21); bayrak servis geneli olduğu için işaretli komut kaydını iş verisiyle aynı Mongo işleminde enlist etmek zorundadır.
- **Revizyon 2 — sıra bağımlılıkları:** `SUPPLIER_NOT_TRANSACTABLE` metni için MOD-0140'ın red kuralı revizyonunun onay satırı main'de (DL-2); manifest satırı ve yeni izin için `SourcingManifestProvider.cs` `origin/main`'de (DL-7); aynı dosyaya aynı anda iki dal açılmaz (`WP-PROC-COMMON-01` → Web denetleyicisi ve Details sayfası).

## 8. Runtime Constraints
- Gateway port **5065**; frontend yalnız Gateway (5000) üzerinden çağırır.
- **Tenant + Legal-Entity izolasyonu her sorguda** (server-resolved; cross-LE fail-closed → 404).
- Soft delete (`IsDeleted`/`DeletedAt`); yalnız Draft RFx silinebilir (bkz. §12/§13).
- Idempotent create/publish/bid/award (`Idempotency-Key` header zorunlu — contract); replay yan-etkisiz.
- Geçersiz durum geçişi → 409 (INVALID_STATE): yayınlanmamış/kapanmış/awarded RFx'e teklif; Draft dışı RFx'e publish; kazanan bid seçilemeyen durumda award.
- Bilinmeyen supplier/item/uom → 404 (UNKNOWN_REFERENCE, fail-closed).
- Mongo V3 GUID subtype-4. Parasal alanlar (`unitPrice`, `evaluationScore`, `quantity`) **Decimal string** (`^-?\d+(\.\d+)?$`); **float YASAK**; para birimi LE base currency.
- **No shadow stock:** bu modül stok tutmaz (n/a); consume-don't-own duruşu — supplier (0140) ve item/UoM (0290) uydurulmaz.
- **Revizyon 2 — teklif puanı (DL-6; P-4, M-5):** `RecordBidEvaluation` puanı yalnız `Published` ya da `Evaluating` RFx'in **kendi** teklifine yazar. `evaluationScore` ondalık metindir, ≥ 0; aralık, ağırlık ve hesap kuralı yoktur (ASSUMPTION-SRC-03: algoritma koda gömülmez, puanı insan girer). `Idempotency-Key` zorunludur; aynı anahtarla tekrar mevcut teklifi döner — ikinci yazma ve ikinci denetim kaydı olmaz. `Evaluating` RFx'te yazılmış puan yeni bir istekle değiştirilebilir. `Draft`, `Awarded`, `Closed` ya da `Cancelled` RFx'te 409 `INVALID_STATE`; başka RFx'in teklifi ya da olmayan teklif 404 `NOT_FOUND`.
- **Revizyon 2 — `Evaluating` (DL-6; P-4):** ilk puan yazılınca RFx `Published → Evaluating` olur (ASSUMPTION-SRC-02'nin "skorlama" tetiği) ve **teklif kabulü kapanır** — teklif yalnız `Published` RFx'e verilir (§12, mevcut kural; `SubmitBid` satırı değişmez). Puan, RFx durum geçişi ve denetim kaydı **aynı Mongo işleminde** yazılır: biri yazılamazsa hiçbiri yazılmaz. İki "ilk puan" yarışırsa yalnız biri durumu yazar; kaybeden istek 409 `INVALID_STATE` alır ve hiçbir şey yazmaz (yeniden denendiğinde RFx `Evaluating` olduğu için başarılıdır).
- **Revizyon 2 — hata önceliği, puan (CT önerisi):** (1) izin yok → 403; (2) gövde geçersiz (puan boş, negatif ya da kayan noktalı sayı) → 422 `VALIDATION_FAILED`; (3) RFx ya da teklif yok, silinmiş, başka şirketin ya da başka kiracının, ya da teklif başka RFx'in → 404 `NOT_FOUND`; (4) aynı anahtar → mevcut kayıt; (5) RFx durumu `Published` / `Evaluating` değil → 409 `INVALID_STATE`.
- **Revizyon 2 — ödül ve `RfxAwarded` (DL-6):** `AwardRfxEvent` kuralı değişmez (kazanan elle seçilir; en yüksek puan zorunlu değildir; puan yazılmadan `Published` RFx'ten ödül de çalışır). Başarılı ödülde RFx belgesine tek `RfxAwarded` kaydı yazılır (§4); aynı anahtarla tekrar ikinci kayıt yazmaz; ödül başarısızsa kayıt yoktur. Kayıt yayın değildir (§7).
- **Revizyon 2 — tedarikçi red kodu (tüketim; M-1 düzeltmesi):** MOD-0140 DL-6 birleştikten sonra `POST /api/sourcing/events` (davetlilerden biri kuralı geçmezse bütün istek) ve `POST /api/sourcing/events/{rfxId}/bids`, çağıran şirketle ilişkisi `Active` olmayan tedarikçi için **422 `SUPPLIER_NOT_TRANSACTABLE`** döner; kayıt yazılmaz. Kuralın sahibi ve sırası MOD-0140 §8'dedir. Bu paket kodu yalnız **tüketir**: ekranda 7 dilde metin (DL-2) ve sözleşme açıklaması (DL-6). Puan girişi ve ödül tedarikçiyi yeniden okumaz (MOD-0140 §20, açık).
- **Revizyon 2 — liste (DL-5):** RFx listesi sunucu modundadır (`data_mode: server`); liste ucu sayfalama, arama ve sıralamayı sunucuda yapar, sayım kiracı + şirket süzgeçlidir (§16).

## 9. Layout & Shell Contract
- `shell: tenant` → tüm `Views/Procurement/Sourcing/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` **AÇIKÇA**.
- View klasörü: `Views/Procurement/Sourcing/` · Frontend route: `/Procurement/Sourcing`.

## 10. Backend File Convention
Golden Reference **Compact** birebir: `Features/Sourcing/` altında Commands/, Queries/, Handlers/CommandHandlers/, Handlers/QueryHandlers/, Validators/, `SourcingModels.cs`. Naming: Command/Query record; Handler/Validator class **suffix YOK** (`CreateRfxEventHandler`, `SubmitBidHandler`, `AwardRfxEventHandler`, `CreateRfxEventValidator`). Tek dosyada tek `public` tip yasağı; `Requests/Commands/` gibi ekstra alt klasör yok.

**Revizyon 2 — yeni dosyalar (aynı kural: Command `record`; Handler / Validator adında `Command` soneki yok):** `Features/Sourcing/Commands/RecordBidEvaluationCommand.cs`, `Features/Sourcing/Handlers/CommandHandlers/RecordBidEvaluationHandler.cs`, `Features/Sourcing/Validators/RecordBidEvaluationValidator.cs`. DTO eklemeleri mevcut `SourcingModels.cs` dosyasına yapılır. `RecordBidEvaluationCommand` ve (§21'deki öneriyle) `AwardRfxEventCommand` `ICentralAuditDeclaration` taşır.

## 11. Frontend File Contract
Compact seti: `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml` (`data-dt-standard="v2"`), `_IndexL10n.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `_Form.cshtml`, `{Module}Index.cs` + `index.js` + `index.l10n.js`. **YASAK:** `_CreateEditOffcanvas`, `_DetailsQuickView` (compact). Bid submit + award actions Details sayfasından yürür (publish/bid/award state-driven aksiyonlar). L10n: tenant modülü → **7 dil** (en, tr, fr, es, zh, ar, ru).
- **Revizyon 2 (DL-2):** servis hata kodu kullanıcıya ham gösterilmez. Kod → RESX anahtarı eşlemesi Web denetleyicisinde (`InvoiceMatchController` deseni: eşleme sözlüğü + genel hata metnine düşüş) ve `details.js` / `index.js` hata yollarında yapılır; metinler `Resources/Views/Procurement/Sourcing/` altındaki yedi dosyadan gelir.
- **Revizyon 2 (DL-3):** `Create.cshtml`, `Edit.cshtml` ve `Details.cshtml` de izin kapısı taşır (`@inject Diten.Web.Services.IPermissionSnapshot Perms`; izin yoksa yalnız `<partial name="_AccessDenied" … />` + `return;` — emsal `Views/Manufacturing/Boms/{Create,Edit,Details}.cshtml`). Liste ve Details düğmeleri izne göre çizilir. Edit sayfası dosya seti gereği kalır ama kaydetmez (RFx güncelleme komutu ve izni bu pakette yoktur); listedeki "Düzenle" satır eylemi **gizlenir** (M-3).
- **Revizyon 2 (DL-5):** `_DataTable.cshtml` `data-dt-data-mode="server"` beyan eder ve ortak `<partial name="_TableSkeleton" />` parçasını kullanır; `index.js` `DitenDataTable.createList({ dataMode: 'server', … })` ile kurulur (sayfa `serverSide`, `ajax.data`, `ext.search` yazmaz); dışa aktarma sunucu modundadır (BL-452). Kural: `.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi".
- **Revizyon 2 (DL-7) — puanı yazan yüzey (M-5):** RFx Details sayfasında teklif satırında puan girişi; yalnız `Published` ya da `Evaluating` RFx'te ve `procurement.sourcing.evaluate` izni olana çizilir; izni olmayan puanı salt okunur görür. Yeni offcanvas / quick-view dosyası açılmaz (Compact kuralı). Onay kutusu, başarı ve hata metinleri 7 dil.

## 12. Validation Rules
| Field | Required | Rule | DB | Pre-check |
|---|---|---|---|---|
| Type | Evet | enum(RFQ/RFP/RFI) | — | — |
| Title | Evet | trim, NotEmpty | text | — |
| Lines | Evet | ≥1 satır (422 VALIDATION_FAILED); her satır itemId+quantity+uomId | — | ValidateItems (0290) |
| RfxLine.quantity | Evet | Decimal regex; > 0 | — | — |
| InvitedSupplierIds[] | Hayır | her id 0140'ta var | — | ValidateSuppliers (0140) |
| Bid.supplierId | Evet | 0140'ta var + RFx invited listesinde | — | ValidateSuppliers (0140) |
| BidLine.unitPrice | Evet | Decimal regex; ≥ 0 | — | — |
| Bid submit | — | RFx status ∈ {Published} ve closesAt geçmemiş | — | RFx state gate |
| Award.awardedBidId | Evet | RFx'e ait mevcut bid; RFx status ∈ {Published, Evaluating} | — | Bid ownership gate |
| **Revizyon 2 (DL-6)** Evaluation.evaluationScore | Evet | Decimal regex; ≥ 0; float YASAK; boş olamaz (aksi 422) | — | — |
| **Revizyon 2 (DL-6)** Bid evaluation | — | RFx status ∈ {Published, Evaluating} (aksi 409); teklif bu RFx'in (aksi 404); `Idempotency-Key` zorunlu | sürüm koşullu yazma, tek işlem | Bid ownership gate |

## 13. Failure Path to Verify
- **Bid on unpublished/closed RFx** (Draft/Closed/Awarded/Cancelled) → 409 INVALID_STATE + teklif kaydı yok + reload temiz.
- **Unknown supplier/item/uom** (invited/bid/line) → 404 UNKNOWN_REFERENCE (fail-closed) + kayıt yok.
- **Empty lines / missing Title** → 422 VALIDATION_FAILED + validator mesajı + save engellenir.
- **Award with foreign/nonexistent bidId** (başka RFx'in bid'i) → 404/409 + award yok + sessiz overwrite YOK.
- **Delete non-Draft RFx** → 409 INVALID_STATE (yalnız Draft soft-delete).
- **Unauthorized actor** (izin yok) → 403 + action disabled/permission-denied (UAS-001: iskelet çizilmez, yönlendirme yok).
- **Cross-tenant/LE erişim** → 404 (sızıntı yok).
- **Revizyon 2 — puan (DL-6):** `Awarded`, `Draft`, `Closed` ya da `Cancelled` RFx'te puan → 409 `INVALID_STATE`; başka RFx'in teklifine puan → 404 `NOT_FOUND`; negatif, boş ya da kayan noktalı puan → 422 `VALIDATION_FAILED`; `procurement.sourcing.evaluate` izni yok (yalnız `award` ya da `bid` izni olan dahil) → 403; başka şirketin / kiracının ya da silinmiş RFx → 404. Her red yolunda teklif ve RFx değişmez, denetim kaydı yazılmaz.
- **Revizyon 2 — `Evaluating` RFx'e teklif (DL-6):** ilk puandan sonra yeni teklif → 409 `INVALID_STATE` + teklif kaydı yok (mevcut teklif kapısı; `SubmitBidHandler` değişmeden).
- **Revizyon 2 — ödül kaydı (DL-6):** başarısız ödül (`INVALID_STATE`, yabancı teklif) → `RfxAwarded` kaydı yok; aynı anahtarla tekrar → ikinci kayıt yok.
- **Revizyon 2 — işleme kapalı tedarikçi (DL-2; MOD-0140 DL-6):** ilişkisi `Active` olmayan tedarikçiyi davet eden RFx ya da onun adına teklif → 422 `SUPPLIER_NOT_TRANSACTABLE` + kayıt yok (RFx'te kısmi davet listesi yazılmaz); formlar kodu ham göstermez, 7 dilde ne yapılacağını söyleyen metin gösterir ("tedarikçi bu şirkette işleme kapalı; tedarikçi kaydındaki durumu kontrol edin" anlamında).
- **Revizyon 2 — yetkisiz sayfa (DL-3; UAS-001):** `procurement.sourcing.read` izni olmayan oturumlu kullanıcı `/Sourcing`, `/Sourcing/Edit/{id}` ya da `/Sourcing/Details/{id}` açarsa, `procurement.sourcing.create` izni olmayan `/Sourcing/Create` açarsa (adresler koddaki Web rotalarıdır — §19) → kabuk içinde **yalnız** erişim reddi açıklaması; başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır.
- **Revizyon 2 — okunamayan kayıt (DL-3):** kayıt yok, silinmiş, başka şirketin ya da başka kiracının → Edit / Details listeye **yönlendirmez**; aynı adreste, kabuk içinde "kayıt bulunamadı" açıklaması (HTTP 404). İzni olmayan kullanıcı aynı adreste erişim reddi görür: "yetki yok" ile "kayıt yok" ayırt edilir, kaydın varlığı sızmaz.
- **Revizyon 2 — ham hata kodu (DL-2):** servis `errors` dizisi, istisna iletisi ya da kod (`UNKNOWN_REFERENCE`, `INVALID_STATE`, …) ekrana çıkmaz; eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; 403 yanıtı erişim reddi metnidir.
- **Revizyon 2 — kiracılar arası erişim (DL-4):** kiracı A'nın RFx'i ya da teklifi kiracı B kullanıcısıyla okuma, liste, yayımlama, teklif, ödül ve silmede → 404 / listede yok — gerçek ana makine ve gerçek Mongo ile ölçülür (ilk sürümde yalnız şirketler arası durum sahte depoda ölçülüyordu).

## 14. Authorization Convention
- Policy: `[Authorize]` (tenant actor).
- Permission format (PKS-001, lowercase-dotted, ≥3 segment): `procurement.sourcing.{action}`.
- Actions: read, create, publish, bid, award, delete, bulk-delete.
- Actor: tenant_user (procurement sourcing rolü); server-side `[HasPermission]` zorunlu.
- **Revizyon 2 — eylemler:** + `evaluate` (DL-6; yeni anahtar `procurement.sourcing.evaluate` — sahip kararı M-5; PKS-001 Tier 3 eylem olarak bu pakette kayıtlıdır). Uç → izin: `POST /api/sourcing/events/{rfxId}/bids/{bidId}/evaluation` → `procurement.sourcing.evaluate`. Yeni uç `[HasPermission]` taşır; kiracı + şirket süzgeci her sorguda uygulanır. `award` ya da `bid` izni puan yazmaya yetmez; `evaluate` izni ödül vermeye yetmez.
- **Revizyon 2 (DL-3, DL-7) — sayfa ve düğme izinleri (görüntüleme kararı; yetkinin tek kaynağı servis `[HasPermission]` olarak kalır, UAS-001 §4):** liste, Edit ve Details sayfaları `procurement.sourcing.read`; Create sayfası `procurement.sourcing.create`. Düğmeler: Yeni → `create`; Sil → `delete`; Toplu sil → `bulk-delete`; Details "Yayımla" → `procurement.sourcing.publish`; "Teklif ekle" → `procurement.sourcing.bid`; "Ödüllendir" → `procurement.sourcing.award`; puan girişi → `procurement.sourcing.evaluate` (DL-7).
- **Revizyon 2 (DL-7) — manifest ve rol ekranı:** manifeste `procurement.sourcing.evaluate` ve `EVALUATE` eylem satırı eklenir; rol ekranında etiketli görünür (ham anahtar yok). Rol köprüsünde `evaluate` fiili mevcuttur (`Views/Governance/RoleAssignments/_IndexL10n.cshtml`, `origin/main`) — yeni fiil gerekmez; nesne etiketi satırı gerekirse köprü dosyasına dokunmadan önce sorulur (XMC-001). Yeni iznin hangi role verileceği bu revizyonda yazılmadı (açık, §20).

## 15. Gateway / API Routing Decision
- Karar: Gateway değişikliği **gerekli** (`/api/sourcing` → 5065). `ocelot.json` protected; bu pack yazmaz — explicit Upstream/Downstream (POST/GET `/events`, `/events/{rfxId}`, `/events/{rfxId}/publish`, `/events/{rfxId}/bids`, `/events/{rfxId}/award`) + OPTIONS içeren **integration-agent task**'ı olarak ayrı yürütülür.
- **Revizyon 2 (ölçüm, `origin/main` `2cea20b67`):** `ocelot.json` `/api/sourcing` ve `/api/sourcing/{everything}` rotalarını GET / POST / PUT / PATCH / OPTIONS / DELETE ile 5065'e taşır; yeni `…/bids/{bidId}/evaluation` alt yolu ve liste parametreleri yeni rota gerektirmez. Dilim başında yeniden ölçülür; rota eksikse integration-agent işi açılır, bu paket `ocelot.json` yazmaz. Tarayıcı betiği servis portunu (5065) çağırmaz.

## 16. Acceptance Criteria
- [ ] `POST /api/sourcing/events` idempotent create → 201 (Draft); `GET /events` list + `GET /events/{rfxId}` tenant+LE filtreli.
- [ ] `POST /events/{rfxId}/publish` idempotent → Draft→Published; Draft dışı → 409 INVALID_STATE.
- [ ] `POST /events/{rfxId}/bids` yalnız Published + closesAt öncesi kabul (aksi 409); unknown supplier/item → 404; idempotent replay yan-etkisiz.
- [ ] `POST /events/{rfxId}/award` → Awarded; `awardedSupplierId` server tarafından bid'den çözülür; rationale + evaluationScore audit'e yazılır (E4, L3 persistence). **(Revizyon 2):** bu cümlenin ölçülebilir hâli — gerekçe ve kazanan teklifin puanı RFx belgesinde kalıcıdır (ödül kararı + `RfxAwarded` kaydı); merkezi denetim kaydı kim / ne zaman / hangi RFx bilgisini taşır, **değerleri taşımaz** (AUD-001 §3; BL-501 kaydı değişen alan taşımaz) — §21 ve aşağıdaki DL-6 maddeleri.
- [ ] RFx lifecycle Draft→Published→Evaluating→Awarded doğrulanır; award decision rationale + evaluation skoruyla persist edilir. **(Revizyon 2):** `Evaluating` ve puan kısmının ölçülebilir hâli aşağıdaki DL-6 maddeleridir.
- [ ] SUPPLIER (0140) ve PRODUCT-MASTER (0290) referansları consume-only; fail-closed 404; lokal supplier/item kimliği yaratılmaz.
- [ ] Money alanları Decimal string; float serileştirme yok.
- [ ] Tenant+LE izolasyon: cross-LE 404; unauthorized 403 (UAS-001).
- [ ] Tüm `Views/Procurement/Sourcing/*.cshtml` → `Layout = "_LayoutTenantShell"` açık; `verify_datatable_page.py --area Procurement --module Sourcing --reference compact` PASS. **(Revizyon 2, M-3):** doğrulayıcı çıkışı DL-5 sonunda ölçülür; ortak `personalization-client.js` kaynaklı satır **bilinen sapma (ortak dosya)** olarak kaydedilir ve bu maddenin dışındadır — ayrıntı aşağıdaki DL-5 maddeleri.
- [ ] RESX 7-dil parite PASS.
- [ ] **(DL-2; Revizyon 2; WP-PROC-COMMON-01 AC-B1)** Sourcing ekranında (form gönderimi, Details eylemleri, listede silme ve toplu silme) servis hata kodu kullanıcıya **ham gösterilmez**; servisin bu ekran için döndürdüğü her kod — ölçüm: `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_REFERENCE`, `VALIDATION_FAILED` — `Resources/Views/Procurement/Sourcing/` altında 7 dilde (en, tr, fr, es, zh, ar, ru) bir anahtara eşlenir. Dilim başında servis yeniden ölçülür; o gün dönen her kod eşlenir.
- [ ] **(DL-2; Revizyon 2; AC-B2)** `SUPPLIER_NOT_TRANSACTABLE` (422) RFx oluşturma formunda (davetliler) ve teklif ekleme formunda 7 dilde, ne yapılacağını söyleyen metinle gösterilir; kod ekrana çıkmaz; kayıt oluşmaz; aynı formlar ilişkisi `Active` olan tedarikçiyle başarılıdır.
- [ ] **(DL-2; Revizyon 2; AC-B3)** Eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; istisna iletisi ve kod ekrana çıkmaz; 403 yanıtı erişim reddi metnidir. `details.js` ve `index.js` hata yolları `errs.join` ile ham metin birleştirmez.
- [ ] **(DL-2; Revizyon 2; AC-B4)** Her hata anahtarı yedi RESX dosyasında vardır ve İngilizce dışındaki altı dilde değeri İngilizcesinden farklıdır (koruma testi).
- [ ] **(DL-3; Revizyon 2; AC-A1)** Create, Edit ve Details sayfaları, §14'teki sayfa iznini taşımayan oturumlu kullanıcıya kabuk içinde **yalnız** `_AccessDenied` çizer: başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır. Liste sayfasının bugünkü kapısı korunur.
- [ ] **(DL-3; Revizyon 2; AC-A2)** Okunamayan kayıt (yok, silinmiş, başka şirketin, başka kiracının) için Edit / Details listeye yönlendirmez; aynı adreste "kayıt bulunamadı" açıklaması çizer (HTTP 404). İzinsiz kullanıcıya önce erişim reddi uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A3)** İzni olmayan eylemin düğmesi çizilmez: Yeni, Sil, Toplu sil, Details "Yayımla", "Teklif ekle" ve "Ödüllendir" — her biri §14'teki izniyle.
- [ ] **(DL-3; Revizyon 2; M-3)** Listedeki "Düzenle" satır eylemi çizilmez (Edit sayfası kaydetmez). Edit sayfası adresle açılırsa `procurement.sourcing.read` kapısı ve "kayıt bulunamadı" kuralı uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A4)** Servis `[HasPermission]` denetimi değişmez ve tek yetki kaynağıdır: görünüm kapısı kaldırılsa da servis 403 döner.
- [ ] **(DL-3; Revizyon 2; AC-A5)** Erişim reddi ve "kayıt bulunamadı" metinleri 7 dilde RESX'ten gelir; ekranda `403`, `Forbidden`, `Permission denied` geçmez.
- [ ] **(DL-4; Revizyon 2; AC-D1)** Modülün her HTTP ucu (`GET /api/sourcing/events`, `GET /api/sourcing/events/{rfxId}`, `POST /api/sourcing/events`, `POST /api/sourcing/events/{rfxId}/publish`, `GET /api/sourcing/events/{rfxId}/bids`, `POST /api/sourcing/events/{rfxId}/bids`, `POST /api/sourcing/events/{rfxId}/award`, `DELETE /api/sourcing/events/{rfxId}`, `DELETE /api/sourcing/events/bulk`) için: gereken izin olmadan istek **403**, izinle başarı — gerçek ana makine (`ProcurementApiFactory`), gerçek izin denetimi. DL-6'nın `evaluation` ucu kendi diliminde aynı matrise eklenir.
- [ ] **(DL-4; Revizyon 2; AC-D2)** Kiracı A'nın RFx'i ve teklifi kiracı B kullanıcısıyla okuma, liste, yayımlama, teklif, ödül ve silmede **404** / listede yok; şirket A'nın kaydı aynı kiracının şirket B kullanıcısıyla aynı sonuç. **Gerçek Mongo** (`ProcurementMongoReplicaSet`), sahte depo değil.
- [ ] **(DL-4; Revizyon 2; AC-D3)** Soft delete gerçek Mongo'da: silinen RFx listede ve tekil okumada yok; belge koleksiyonda `IsDeleted` / `DeletedAt` ile durur (hard delete yok).
- [ ] **(DL-4; Revizyon 2; AC-D4)** Testler 27017–27021 ve ≥ 49152 portlarına ve ortak geliştirme Mongo'suna bağlanmaz; `DITEN_TEST_MONGOD` yoksa kırmızıdır (atlanmaz).
- [ ] **(DL-4; Revizyon 2; AC-D5)** Mevcut sahte depolu testler (`Sourcing/SourcingBackendTests.cs`) silinmez ve değiştirilmeden yeşil kalır.
- [ ] **(DL-5; Revizyon 2; AC-C1)** `data_mode: server` üç yerde aynıdır: bu paketin künyesi, `<table data-dt-data-mode="server">` ve sayfa betiği (`createList({ dataMode: 'server' })`).
- [ ] **(DL-5; Revizyon 2; AC-C2)** `_DataTable.cshtml` ortak `_TableSkeleton` parçasını kullanır (eski iskelet bloğu yok).
- [ ] **(DL-5; Revizyon 2; AC-C3)** RFx listesi 50'den fazla kayıtta bütün kayıtlara sayfalama, arama ve sıralamayla ulaşır: `GET /api/sourcing/events` `start` / `length` / `search` / `orderBy` / `orderDir` alır ve `{ items, total, filteredTotal }` döner; `total` ve `filteredTotal` kiracı + şirket (`TenantId` + `LegalEntityId`) süzgeçli ve silinmemiş kayıtlardan sayılır (başka kiracının ve başka şirketin kaydı ne satırlarda ne sayımlarda yer alır; `read` izni olmadan 403); `orderBy` beyaz liste dışı ve `orderDir` geçersiz → 400; `length` 1…500; dışa aktarma eşleşen bütün satırları verir (BL-452); parametresiz çağrı bugünkü şeklini korur. Sözleşmeye yalnız ekleme yapılır. Teklif listesi ucu (`GET …/events/{rfxId}/bids`) bu dilimde değişmez.
- [ ] **(DL-5; Revizyon 2; AC-C4)** Doğrulayıcı Sourcing ekranında koşulur; kalan her sapma numaralı listeyle rapora yazılır. Ortak `personalization-client.js` kaynaklı satır (referans ekran `DevEnablement/GoldenReferenceCompact`'ta da çıkar) modülün test kaydına **"bilinen sapma (ortak dosya)"** olarak yazılır (M-3); bu paket o dosyayı yazmaz. Sessiz düzeltme ve sessiz atlama yok (BL-440).
- [ ] **(DL-6; Revizyon 2; WP-0144-0145-STATES-01 AC-7)** `POST /api/sourcing/events/{rfxId}/bids/{bidId}/evaluation` `Published` RFx'in teklifine puan yazar; RFx `Evaluating` olur; teklif okumasında `evaluationScore` döner (ondalık metin). Kayan noktalı sayı, negatif ya da boş puan 422 `VALIDATION_FAILED`.
- [ ] **(DL-6; Revizyon 2; AC-8)** `Evaluating` RFx'e yeni teklif 409 `INVALID_STATE` (teklif kaydı yok); aynı RFx'in ikinci teklifine puan yazılabilir; yazılmış puan yeni istekle değiştirilebilir; aynı `Idempotency-Key` ile tekrar ikinci yazma yapmaz; `Awarded` RFx'te puan 409; başka RFx'in teklifi 404; `procurement.sourcing.evaluate` olmadan **403** (`award` ya da `bid` izni yetmez).
- [ ] **(DL-6; Revizyon 2; AC-9)** Yaşam döngüsü uçtan uca: `Draft → Published → Evaluating → Awarded`; puan yazılmadan `Published` RFx'ten ödül de çalışmaya devam eder (mevcut testler değişmeden yeşil).
- [ ] **(DL-6; Revizyon 2; AC-10)** Başarılı ödülde RFx belgesine tek `RfxAwarded` kaydı yazılır (§4'teki alanlar; kazanan teklifin puanı varsa içinde); aynı anahtarla tekrar ikinci kayıt yazmaz; ödül başarısızsa kayıt yoktur.
- [ ] **(DL-6; Revizyon 2; AC-11)** Başka şirketin ya da başka kiracının RFx'ine puan **404**; silinmiş RFx'e puan **404** — gerçek ana makine, gerçek Mongo. Puan yazımı hard delete yapmaz ve silinmiş kaydı geri getirmez.
- [ ] **(DL-6; Revizyon 2)** Puan, ilk puandaki RFx durum geçişi ve denetim kaydı tek Mongo işlemindedir: durum yazımı başarısız olursa puan da yazılmaz (yarıda kalan iş yok); iki eşzamanlı ilk puandan biri 409 alır ve hiçbir şey yazmaz.
- [ ] **(DL-6; Revizyon 2; AC-12)** `RecordBidEvaluationCommand` ve (§21'deki öneri kabul edilirse) `AwardRfxEventCommand` BL-501 ile denetlenir: başarılı komut iş verisiyle aynı Mongo işleminde tam bir kayıt bırakır; başarısız komut (403, 404, 409, 422) ve yazmadan biten tekrar kayıt bırakmaz. `AuditTrailStandardTests` yeşil; defterin "Bilinen borç" listesine satır **eklenmez** (`AwardRfxEventCommand` satırı çıkar).
- [ ] **(DL-6; Revizyon 2; AC-13)** `sourcing.openapi.yaml` yeni sürümü yalnız eklemelidir: önceki sürüme karşı fark ölçümünde silinen / değişen yol, işlem, parametre, alan, enum değeri, `required` ya da yanıt kodu **0**; `createRfxEvent` ve `submitBid` 422 açıklamalarında `SUPPLIER_NOT_TRANSACTABLE` notu yer alır.
- [ ] **(DL-7; Revizyon 2; AC-14)** RFx Details sayfasında puan girişi yalnız `Published` / `Evaluating` RFx'te ve `procurement.sourcing.evaluate` izni olana çizilir; onay kutusu, başarı ve hata metinleri 7 dildedir; ham kod yok.
- [ ] **(DL-7; Revizyon 2; AC-15)** Süzgeçte `Evaluating` seçeneği gerçek kayıt döndürür; `Evaluating` RFx'te "Teklif ekle" eylemi çizilmez (servis 409 döner).
- [ ] **(DL-7; Revizyon 2; AC-16)** Manifestteki `EVALUATE` eylemi ve `procurement.sourcing.evaluate` izni rol ekranında etiketli görünür (ham anahtar yok); rol etiketi defteri testi yeşil kalır.
- [ ] **(DL-2…DL-7; Revizyon 2; AC-O1, AC-O2, AC-17)** Her dilimde: Procurement tam suite (süzgeçsiz), mimari testler, `frontend/Diten.Web.Tests` ve Web vitest — dilim başına göre yeni kırmızı yok, atlanan Mongo testi yok; `git diff --stat` ile dokunulan her dosya bu paketin §5 kapsamındadır.

## 17. Test Expectations
- Unit: validator (empty lines, missing title, decimal/float reddi), handler (create/publish/bid/award state geçişleri).
- Integration: tenant isolation (cross-LE 404), soft-delete (yalnız Draft), idempotency replay (create/publish/bid/award duplicate side-effect yok), state gate (unpublished/closed RFx'e bid 409), fail-closed (unknown supplier/item 404), award→`RfxAwarded` event.
- Contract: `sourcing.openapi.yaml` mock (Prism) ile owned surface uyumu (RfxEvent/Bid/AwardDecision şekli + error kodları NOT_FOUND/UNKNOWN_REFERENCE/INVALID_STATE/VALIDATION_FAILED).
- Frontend: browser smoke + DataTable verifier PASS.
- Build: ProcurementService + frontend + gateway 0-error.
- **Revizyon 2 — DL-2 (hata kodu):** `frontend/Diten.Web.Tests/Procurement/` altında Sourcing hata eşleme testi (emsal `InvoiceMatchErrorL10nTests`: kod → anahtar, eşlenmeyen kod, 403, JSON olmayan gövde, taşıma hatası, 7 dilde anahtar ve çeviri); betik hata yolu için vitest ya da kaynak ölçüm testi. Sabotaj (üretim kodunda tek değişiklik → kırmızı): SB-1 eşleme sözlüğünden bir kod silinir; SB-2 bir dilin RESX'inden bir hata anahtarı silinir; SB-3 `details.js`'te ham `errs.join` geri konur; SB-4 istisna iletisi `ModelState`'e yazılır.
- **Revizyon 2 — DL-3 (UAS-001):** gerçek denetleyici + gerçek görünüm testi (emsal `frontend/Diten.Web.Tests/Controllers/LskuAccessDeniedTests.cs`): Create / Edit / Details × izinsiz kullanıcı; okunamayan kayıt; yalnız `read` izinli kullanıcıda düğmeler; "Düzenle" eylemi yok. Sabotaj: SA-1 `Create.cshtml`'den kapı silinir; SA-2 denetleyicide `RedirectToAction(nameof(Index))` geri konur; SA-3 Yeni düğmesinin izin koşulu silinir; SA-4 Edit kapısı koşulsuz yapılır; SA-5 "Düzenle" eylemi geri konur. UAS-001 §8 gereği ayrıca **canlı** denenir (gap planı T-3, T-4, T-5).
- **Revizyon 2 — DL-4 (gerçek ana makine):** `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Sourcing/` altında ana makine testleri (`ProcurementApiFactory.ClientFor(tenant, company, user, permissions, superAdmin)`, `ProcurementMongoReplicaSet`): izin matrisi, kiracı ve şirket izolasyonu, soft delete. Sabotaj: SD-1 depo süzgecinden `TenantId` çıkarılır → kiracılar arası testler; SD-2 `LegalEntityId` çıkarılır → şirketler arası testler; SD-3 bir denetleyici eyleminden `[HasPermission]` silinir → o ucun 403 testi; SD-4 silme belgeyi gerçekten siler → soft delete testi; SD-5 liste sorgusundan silinmiş kayıt süzgeci çıkarılır → "silinen kayıt listede yok" testi.
- **Revizyon 2 — DL-5 (liste):** servis testleri (sayfalama, arama, sıralama beyaz listesi 400, sayım kiracı + şirket süzgeçli, parametresiz çağrı eski şekil) + sözleşme fark ölçümü + doğrulayıcı çıktısı. Sabotaj: SC-1 sayım sorgusundan `TenantId` çıkarılır; SC-2 `orderBy` beyaz listesi kaldırılır; SC-3 `_DataTable`'dan `data-dt-data-mode` silinir.
- **Revizyon 2 — DL-6 (servis):** handler testleri mevcut desene ek (`Sourcing/SourcingBackendTests.cs`); gerçek ana makine + gerçek Mongo: `evaluation` ucunun izin matrisi, izolasyon, tek işlem (puan + durum), denetim kaydı sayımı (`central_audit_outbox`: başarıda 1, redde 0, tekrarda 0); sözleşme fark testi; `SubmitBidHandler`'ın değişmediğini sabitleyen test (`Evaluating` RFx'e teklif 409). Sabotaj (iş paketi S9…S15): S9 `RecordBidEvaluationHandler` RFx durumunu değiştirmez → `Evaluating` testi ve "yeni teklif 409" testi; S10 puan doğrulaması silinir (kayan nokta / negatif geçer) → 422 testleri; S11 teklifin RFx'e ait olduğu denetimi silinir → başka RFx'in teklifi 404 testi; S12 `Awarded` RFx'te puan engeli silinir → 409 testi; S13 `AwardRfxEventHandler` olay kaydını yazmaz ya da tekrarında ikinci kez yazar → `RfxAwarded` testleri; S14 bir komuttan `ICentralAuditDeclaration` ya da enlist çağrısı silinir → denetim testi / `AuditTrailStandardTests`; S15 depo süzgecinden `LegalEntityId` (ayrı koşuda `TenantId`) çıkarılır → izolasyon testleri; ek: `evaluation` ucundaki `[HasPermission]` `award` yapılır → "`award` izni yetmez" testi.
- **Revizyon 2 — DL-7 (Web):** `frontend/Diten.Web.Tests/Procurement/**` + vitest; rol etiketi defteri testi (`tests/role-assignments-label-ledger.test.js`) yeşil kalır. Sabotaj: S16 Details'te puan girişinin izin koşulu silinir → Web testi.
- **Revizyon 2 — sabotaj kanıtı:** her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz. Komutlar ve Mongo kuralı (`DITEN_TEST_MONGOD`; 27017 kullanılmaz; aynı anda ikinci Procurement suite koşusu yok): `WP-PROC-COMMON-01` Bölüm 8, `WP-0144-0145-STATES-01` Bölüm 8.

## 18. Ready-for-dev Checklist
- [ ] Golden Reference Compact okundu
- [ ] Frontmatter tam (service/shell/golden_reference/entity_base)
- [ ] Layout & Shell Contract Razor Layout açık
- [ ] Backend/Frontend file convention golden reference ile birebir
- [ ] Validation her field için yazılı
- [ ] Failure Path ≥4 senaryo (state-conflict/unknown-ref/validation/unauthorized) + cross-tenant
- [ ] Authorization permission listesi + policy + actor
- [ ] Gateway routing kararı (integration-agent task)
- [ ] Acceptance test edilebilir + G2A zincirinde award→PO(0141)/Contracting(0144) upstream rolü
- [ ] Test expectations build/verifier/RESX/smoke/contract-mock kapsıyor
- [x] DCP-010 approved (Ali, 2026-09-16) + bu pack ready-for-dev onayı (Ali, 2026-09-16; kod kapısı AÇIK)
- [ ] **Revizyon 2:** CT-APR-02 bağımsız incelemesi (yazardan ayrı oturum) + CT-APR-01 onay satırı (Ali, `GMG-ERP`; HIGH; yazan ≠ onaylayan) main'de ve `scripts/pack_approval.py check` bu sürümün sha256'sı için "onaylı" — bundan önce DL-2…DL-7 kodu ve sözleşme dosyası başlamaz
- [ ] **Revizyon 2:** `data_mode: server` + `screens` künyede; `## 21. Audited Events`, `## Teslim dilimleri` ve `## Revizyon geçmişi` yazılı
- [ ] **Revizyon 2:** yeni adlar onaylayanın onayıyla kesinleşti — komut `RecordBidEvaluation`, uç yolu, şema adı `RfxAwardedEvent`, sözleşme sürüm numarası (`procurement.sourcing.evaluate` sahip kararıdır, M-5)
- [ ] **Revizyon 2 (DL-2 kapısı):** MOD-0140'ın red kuralı revizyonunun (kod adı `SUPPLIER_NOT_TRANSACTABLE`) onay satırı main'de
- [ ] **Revizyon 2 (DL-7 kapısı):** `SourcingManifestProvider.cs` `origin/main`'de

## 19. Implementation Notes
DCP-010 §8 sıra: 0140→**0145**→0141→0142→0143→0144 (Sourcing 2. dikey dilim, Supplier'dan sonra). Servis 0140 ile scaffold edilir (JWT + Mongo V3 GUID + TenantId izolasyonu + port 5065); bu modül mevcut servise `Features/Sourcing` olarak eklenir. SOURCING contract producer surface `x-status: REVIEW` — freeze owner+consumer review sonrası. Award decision **upstream** çıktıdır: PO (0141) ve Contracting (0144) tüketir.
- **ASSUMPTION-SRC-01 (id üretimi):** `rfxId`/`bidId` contract'ta server-assigned public code olarak varsayılır (0140 `SupplierId` deseni); alan tipi string, tenant+LE unique.
- **ASSUMPTION-SRC-02 (state geçiş sahipliği):** Contract yalnız `publish`/`award` endpoint'i verir; `Evaluating`/`Closed`/`Cancelled` geçişleri için ayrı endpoint yok → `Evaluating` ilk bid/skorlama ile, `Closed` `closesAt` geçince (server-driven), award yalnız Published/Evaluating'den yapılır varsayıldı. Cancel akışı follow-up.
- **ASSUMPTION-SRC-03 (evaluation skoru):** `Bid.evaluationScore` contract'ta okuma-yalnız alan; skorlama algoritması/ağırlıkları koda gömülmez (policy-driven, EA/procurement-TBD) — sabit varsayılan yok.
- **ASSUMPTION-SRC-04 (uom sahipliği):** `RfxLine.uomId` MOD-0290/MDM UoM kataloğundan consume edilir; lokal UoM açılmaz.
- **ASSUMPTION-SRC-05 (award onayı):** Award, Workflow/Approvals (MOD-0023) ile onaya bağlanabilir; onay eşiği tenant policy — contract'ta zorunlu değil, additive.

**2026-11-30 — Revizyon 2: ortak dar revizyon + eksik durumlar ve teklif puanı (WP-PROC-COMMON-01, WP-0144-0145-STATES-01).**
- Girdi ve süreç: başlıktaki Revizyon 2 ve onay notu. Yazar CT (`bestepullukcu-alt`); onaylayan Ali (`GMG-ERP`); bu kayıtla onay / inceleme satırı yazılmadı. Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0145 --name "Sourcing (RFQ/RFP)"` → `OK … proven against Blueprint/registry` (2026-11-30). Yeni MOD kimliği açılmadı.
- Karar atfı: **P-4** (MOD-0144 / MOD-0145 eksik durum geçişleri şimdi yazılır) ve **M-5** (teklif puanı için ayrı izin `procurement.sourcing.evaluate`) — Beste, 2026-11-30.
- ASSUMPTION-SRC-02'nin yeni okuması: `Evaluating` tetiği **ilk puandır**, "ilk teklif" değil. Gerekçe (ölçüm): teklif yalnız `Published` RFx'e kabul edilir (§12; `SubmitBidHandler.cs:51-54`) — ilk teklifte `Evaluating`'e geçilseydi ikinci teklif reddedilirdi. ASSUMPTION-SRC-03 aynı kalır: puanı insan girer, algoritma koda gömülmez; puanlama motoru takip işidir (§20).
- Ölçüm (`origin/main` `2cea20b67`): `Evaluating`'i yazan kod yoktur (yalnız okunur — `AwardRfxEventHandler.cs:40`); `EvaluationScore` alanı ve DTO'su vardır, yazan yoktur (`Bid.cs:36`, `SourcingMapping.cs:25`); `RfxAwarded` kodda ve sözleşmede geçmez; ödülün eşzamanlı yazımda döndüğü kod `INVALID_STATE`'tir (bu revizyonun yarış kuralı aynı kodu kullanır).
- CT'nin iş paketi taslağına ekledikleri (hepsi **CT önerisi**; inceleme ve onayla kesinleşir): puan hata önceliği (§8); puan + durum + denetim kaydının tek Mongo işleminde yazılması ve iki "ilk puan" yarışının sonucu; "`award` / `bid` izni puana yetmez" ölçütü; `Evaluating` RFx'te "Teklif ekle" eyleminin çizilmemesi; `form_field_count` 13 → 14.
- §16 madde 4'ün okuması: "rationale + evaluationScore audit'e yazılır" cümlesi ilk sürümde yazılmıştır; merkezi denetim kaydı (BL-501) değer ve değişen alan taşımaz (MOD-0140 §21, F-2). Bu yüzden ölçülebilir hâl: değerler RFx belgesinde kalıcıdır (ödül kararı + `RfxAwarded` kaydı), denetim kaydı olayı taşır. Cümlenin bu okuması onaylayanın onayına sunulur.
- Sözleşme: `sourcing.openapi.yaml` 1.1.0 (FROZEN) → **1.2.0 (CT önerisi), yalnız eklemeli**: `recordBidEvaluation` işlemi; isteğe bağlı `RfxAwardedEvent` şeması (§4'teki alanlar); `createRfxEvent` ve `submitBid` 422 açıklamalarına `SUPPLIER_NOT_TRANSACTABLE` notu. DL-5'in liste parametreleri ayrı eklemeli sürümdür; numaralar dilim incelemesinde kesinleşir.
- `data_mode: server` gerekçesi: RFx kiracının sınırsız ekleyebildiği varlıktır (`module-pack-standard.md` §3 "Veri modeli kararı"). Bugünkü durum (ölçüm): liste istemci tablosudur, liste işleyicisi 50'lik imleçli sayfa döner (`GetRfxEventListHandler.cs:12`), `index.js` imleci okumaz — kod okumasına göre 51. kayıttan sonrası listede görünmez (canlı turda doğrulanır). `screens` satırı, doğrulayıcının paketi ekran klasör adıyla (`Sourcing`) bulması içindir: paket adı klasör adına eşit değildir (`verify_datatable_page.py` `find_pack_data_mode`).
- Ara durum: `data_mode` künyeye yazıldığı için DL-5 bitene kadar doğrulayıcı sunucu modu denetimlerini de kırmızı verir (sayfa bugün istemci modunda ve beyansız). Bu beklenen ara durumdur; DL-5 kapatır.
- Bilinen sapma — ortak dosya (M-3): doğrulayıcının `personalizationClient` kiracı başlığı satırı `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js` dosyasından gelir ve referans ekranın kendisinde de çıkar (`WP-PROC-COMMON-01` Bölüm 4.3). Bu paket onu kapatmaz; modülün test kaydına "bilinen sapma (ortak dosya)" yazılır.
- Bilinen sapma — `createRfxEvent` 404 (kayıt, karar değil; gap planı O-9): sözleşme 1.1.0 bu işlem için yalnız 201 ve 422 sayar (`sourcing.openapi.yaml:37-38`); kod bilinmeyen tedarikçi / üründe 404 döner (`CreateRfxEventHandler.cs:63,77`) ve bu paketin §13'ü de 404 der. Sözleşmenin eklemeli düzeltilmesi açıktır (§20).
- Bilinen sapma — Web rotası (kayıt, karar değil): §3 ve §9 ekran rotasını `/Procurement/Sourcing` yazar; koddaki Web denetleyicisi `[Route("Sourcing")]` taşır ve hat dalındaki manifest bu rotayı kaydeder. Revizyon 2 maddeleri koddaki rotayı kullanır; §3 ve §9 metni değiştirilmedi. Liste betiği bugün doğrudan-Gateway profilindedir (`window.API.procurement`); DL-5 bu profili değiştirmez (proxy profiline geçiş ayrı karardır — `WP-PROC-COMMON-01` Soru 3).
- `SUPPLIER_NOT_TRANSACTABLE`: ad M-1'in düzeltilmiş hâlidir (`ct-owner-decisions-2026-11-30-04.md` §3: ilk önerilen ad başka bir servisin kuralında kullanıldığı için değişti; bu pakette yalnız bu ad geçer). Kodu `CreateRfxEventHandler` ve `SubmitBidHandler`'a koyan iş MOD-0140 DL-6'dır.
- Plan hizalaması: modülün plan satırı CT'ye verilmedi (plan dosyası depoda değildir); dilim tablosunda `plan kimliği yok` / `plan satırı yok` yazıldı, değer uydurulmadı.
- Ölçülmeyenler (kısmi inceleme): build ve test koşulmadı; canlı tur yapılmadı; `index.js` silme / toplu silme hata yolları ve depo sınıflarının Mongo süzgeçleri satır satır okunmadı; RFx ve teklif depolarının Mongo işlemi (transaction) desteği ölçülmedi — DL-6 başında ölçülür (tek işlem kuralı ve denetim kaydı işlem ister).

## 20. Follow-up Items
- Reverse auction / çok-turlu sourcing → follow-up (bu modül değil).
- RFx `Cancelled` explicit endpoint + gerekçe → follow-up (SRC-02).
- Evaluation skorlama motoru (ağırlıklı kriter/TCO) → policy-driven follow-up (SRC-03).
- Award → PO (0141) / Contracting (0144) otomatik seam (event/handoff) → downstream modül packs.
- Dış e-sourcing/EDI adapter (SourceSystem/ExternalRef; DEC-INV-19 deseni) → follow-up.
- **Revizyon 2 — bilinen sınırlar (bu revizyon yazmaz):** `Closed` (`closesAt` geçince) ve `Cancelled` durumlarını yazan kod yoktur — kapanış teklifte `closesAt` ile denetlenir; puanlama motoru (ağırlıklı kriter) takip işidir (SRC-03); `RfxAwarded` yayını olay yolu bağlanınca (MOD-0035); ödül onayının MOD-0023'e bağlanması (SRC-05).
- **Revizyon 2 — açık: `createRfxEvent` 404 sözleşme notu.** Kodun döndüğü 404'ün sözleşmeye eklemeli yazılması (bir sonraki sözleşme sürümüyle birlikte olabilir) karar ister; karar gelene kadar kod ve sözleşme değişmez (§19).
- **Revizyon 2 — açık: yeni iznin rollere verilmesi.** `procurement.sourcing.evaluate` izninin hangi satın alma rollerine verileceği bu revizyonda yazılmadı; canlı turdan önce belirlenir.
- **Revizyon 2 — açık: ödül komutunun denetimi** (§21): `AwardRfxEventCommand`'ın DL-6'da BL-501'e bağlanması CT önerisidir (iş paketi R-10); onaylayanın kararına sunulur.
- **Revizyon 2 — bağlı işler:** ürün seçicisi ve gerçek ürün doğrulaması → `WP-PROC-PM-01` (kararları açık; bu pakete ayrıca revizyon isteyebilir). Sonradan kapanan tedarikçinin RFx'inin yayımlanması / ödüllendirilmesi açık karardır (MOD-0140 §20).
- **Revizyon 2 — künye:** `owner` ve `branch` satırları B-4 (MVP-2'yi merkezi ekip yürütür) ve P-5 (her dilim `origin/main`'den kısa dal + ayrı PR) sonrası eskidir; güncellenmesi açık karardır (gap planı Bölüm 8 madde 8).

## 21. Audited Events

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001), `module-pack-standard.md` Bölüm 10.1. Servisin denetim altyapısı (ölçüm, `origin/main` `2cea20b67`): `tests/architecture/audit-ledger/Diten.ProcurementService.md` `## İzler` tablosunda kabul edilmiş iz `procurement-merkezi-iletim` (yol `b`, BL-501 ortak iletici `Diten.BuildingBlocks.CentralAudit`; `AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)` — MOD-0140 DL-3). İşaretli komut `ICentralAuditDeclaration` taşır; kayıt, iş verisini yazan deponun Mongo işleminde `CentralAuditTransaction.EnlistAsync` ile yazılır — iş verisiyle birlikte işlenir ya da hiç işlenmez. Başarısız komut ve yazmadan biten tekrar kayıt bırakmaz. Kategori `MasterData` (Platform `AuditCategory`'de satın alma değeri yoktur — ölçüm `AuditEnums.cs`; servisin tedarikçi komutları, Inventory ve SupplyChain ile aynı seçim; **CT önerisi**), kaynak modül `procurement-sourcing` (hat dalındaki manifestin `ModuleCode` değeri). Olay adı = Platform `AuditOperation` adı · nesne türü (MOD-0140 §21 kalıbı). Aktör: çağıran kullanıcı (`ActorType = TenantUser`, `ActorId` = token `sub`), `CompanyId` = çözülmüş şirket. BL-501 kaydı bugün değişen alan taşımaz: alan sütunu **bilgidir, kayda girmez**; değerler hiçbir koşulda yazılmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar (bilgi; kayda girmez) | İstisna sınıfı + gerekçe / durum |
|---|---|---|---|---|---|
| RecordBidEvaluationCommand (yeni) | `Update` · `Bid` (okunur ad: bid-evaluation-recorded) | Bid (Id) | b — DL-6 | `EvaluationScore`; ilk puanda ayrıca RFx `Status` | — |
| AwardRfxEventCommand (mevcut; `RfxAwarded` kaydı DL-6 ile eklenir) | `LifecycleTransition` · `RfxEvent` (okunur ad: rfx-awarded) | RfxEvent (Id) | b — DL-6 (**CT önerisi**, iş paketi R-10) | `Status`, `Award` | — (öneri kabul edilmezse: istisna değil, borç — işaretsiz kalır) |
| CreateRfxEventCommand (mevcut) | hedef: `Create` · `RfxEvent` | RfxEvent | b (hedef) | — | — (istisna değil, borç): işaretsiz, defterde "Bilinen borç" |
| PublishRfxEventCommand (mevcut) | hedef: `LifecycleTransition` · `RfxEvent` | RfxEvent | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| SubmitBidCommand (mevcut) | hedef: `Create` · `Bid` | Bid | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| DeleteRfxEventCommand (mevcut) | hedef: `Delete` · `RfxEvent` | RfxEvent | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| BulkDeleteRfxEventCommand (mevcut) | hedef: `Delete` · `RfxEvent` | RfxEvent | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |

- `RecordBidEvaluationCommand` ilk gününden işaretlidir ve borca girmez; "Bilinen borç" listesine satır eklenmez (defter kuralı; mimari testi zorlar).
- `AwardRfxEventCommand` DL-6 ile davranış değiştirir (`RfxAwarded` kaydını yazar). CT önerisi onu aynı dilimde işaretlemektir: borç bir satır küçülür ve §16 madde 4'teki denetim ölçütü ancak böyle karşılanır (emsal: MOD-0142-FU01 §21 — davranışı değişen komut işaretlenir). Onaylayan kabul etmezse komut borçta kalır ve §16 madde 4'ün denetim kısmı koşullu kalır.
- İlk puanda teklif ve RFx aynı işlemde yazılır; komut başına **tek** denetim kaydı vardır (nesne: teklif). RFx'in `Evaluating` olması ayrı olay üretmez.
- Kalan beş mevcut komutun borcunu kapatan dilim bu revizyonda yoktur (gap planı O-7); kabul kaydında adıyla yazılır.
- K2 sınıfı (`audit-trail-standard.md` §4.3): bu komutlar kimlik, yetki, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri değiştirmez; kayıt yine de işlem içinde yazıldığı için "kayıt ile veri birlikte" koşulu sağlanır.
- Kayda yazılmayan: puan değeri, ödül gerekçesi metni, teklif fiyatları — değerler yazılmaz; alan adları da bugün kayda girmez. Puan ve gerekçe RFx / teklif belgelerinde kalıcıdır ve `procurement.sourcing.read` ile okunur.
- Reddedilen deneme (403, 404, 409, 422) merkezi günlüğe kayıt bırakmaz: BL-501 iletici yalnız başarılı komutu yazar. AUD-001 §3'ün "reddedilen komut da kaydedilir" cümlesi bu yolda bugün karşılanmaz — bilinen boşluk, bu paketin kapatacağı iş değildir.
- Okuma denetimi (AUD-001 §7): bu revizyon hassas kayıt okuma yüzeyi eklemez.

## Revizyon geçmişi

| Revizyon | Tarih | Değişiklik | Yazar | Onay |
|---|---|---|---|---|
| 1 | 2026-09-16 … 2026-09-17 | İlk sürüm: paket (`f3bfe1e02`), `ready-for-dev` (`ad7e91521`), port 5062 → 5065 (`de174eb97`). LF sha256 `84a3050b…` | Cihan (commit yazarı) | Ali, 2026-09-16 (pakette yazılı: "Status guard"); onay ölçümü `WP-PROC-COMMON-01` künyesinde: "kural başlangıcından beri değişmedi, eski onay geçerli" (2026-11-30) |
| 2 | 2026-11-30 | Ortak dar revizyon (`WP-PROC-COMMON-01`) + eksik durumlar ve teklif puanı (`WP-0144-0145-STATES-01`): `data_mode` + `screens`; `form_field_count` 13 → 14; Repo Scope ek yolları; UAS-001 kapıları; hata kodu çevirisi (7 dil) + `SUPPLIER_NOT_TRANSACTABLE` tüketimi; gerçek ana makine testleri; liste sunucu modu (M-3); yeni komut `RecordBidEvaluation` ve `evaluation` ucu, yeni izin `procurement.sourcing.evaluate` (M-5); `Evaluating` geçişi; gömülü `RfxAwarded` kaydı; `## 21. Audited Events`; `## Teslim dilimleri` | CT (`bestepullukcu-alt`) | **Onaylanmadı** — onaylayan Ali (`GMG-ERP`); CT-APR-02 incelemesi ve CT-APR-01 onay satırı bekliyor |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek (teslim edilmiş ilk sürüm kapsamı): RFx oluşturma / yayımlama / teklif / ödül / silme komutları ve sorguları + Sourcing ekranı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Hata kodu çevirisi (7 dil) + SUPPLIER_NOT_TRANSACTABLE (422) tüketimi: ham kod gösterilmez | Repo Scope, Runtime Constraints, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | UAS-001 yetki kapıları (Create / Edit / Details, düğmeler, yönlendirme yok) + kaydetmeyen "Düzenle" eyleminin gizlenmesi | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Gerçek ana makine testleri: izin matrisi 403, kiracı ve şirket izolasyonu 404, soft delete — gerçek Mongo | Repo Scope, Failure Path to Verify, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | Liste ekranının sunucu moduna taşınması — ortak düzeltmenin son dilimi (M-3) + sözleşmeye eklemeli liste parametreleri | Repo Scope, Runtime Constraints, Frontend File Contract, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | Eksik durumlar ve teklif puanı — servis: RecordBidEvaluation (evaluationScore), Evaluating geçişi, ödülde gömülü RfxAwarded kaydı, sözleşmeye eklemeli sürüm, denetim | Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-7 | Web + manifest (7 dil): RFx Details sayfasında puan girişi, süzgeçte Evaluating, manifestte EVALUATE ve yeni izin | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

- İş paketi eşlemesi (numaralar farklıdır): `WP-PROC-COMMON-01` DL-1 (Parça B) = bu paketin DL-2'si; DL-2 (Parça A) = DL-3; DL-3 (Parça D) = DL-4; DL-4 (Parça C) = DL-5. `WP-0144-0145-STATES-01` DL-2 = bu paketin DL-6'sı; DL-3'ün Sourcing kısmı = DL-7 (aynı iş paketi diliminin Contracts kısmı MOD-0144 DL-7'dir).
- DL-1 notu: 2026-09'da onaylanan kapsamdır ve kodu yazılmıştır; kabul kaydı yoktur (gap planı Bölüm 2: "Bekler" — `Evaluating` ve `evaluationScore` eksikti; DL-6 bu eksiği kapatır). Çekirdeğin denetim parçası bugün borçtur (§21).
- DL-2 notu: ek başlama kapısı — MOD-0140'ın red kuralı revizyonunun onay satırı main'de (kod adı onunla kesinleşir).
- DL-7 notu: DL-6 birleşmeden başlamaz; manifest dosyası `origin/main`'de olmalıdır.
- DL-2…DL-7 notu: Revizyon 2'nin onay satırı main'de olmadan başlamaz. Dilim numarası sıra değildir; sıra iş paketlerindedir (MVP-2 sırası: ortak düzeltmeler madde 3, eksik durumlar madde 5). DL-5 ortak düzeltmenin son dilimidir (M-3): öteki dilimler onu beklemez.
- Her dilim `origin/main`'den ayrı kısa dal ve ayrı PR'dır (P-5); push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.
- Kanıt seviyeleri: DL-2 ekranda görünen metindir (E3 + canlı tur T-2, T-7); öteki dilimler izin, kiracı, kalıcı veri ya da durum geçişi yüzeyine dokunur (E4).
- Plan sütunları: plan satırı CT'ye verilmedi; değer uydurulmadı (§19).
