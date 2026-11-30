---
id: MOD-0144
name: Contracting & Clause Library
domain: procurement
service: Diten.ProcurementService
shell: tenant
golden_reference: compact
data_mode: server
screens:
  - module: Contracts
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
owner: procurement / control-tower
branch: feature/procurement-mvp-2
started: 2026-09-16
target: 2026-10-20
form_field_count: 10
---

# MOD-0144 — Contracting & Clause Library

> **Status guard.** `ready-for-dev` — DCP-010 `approved` (Ali) + bu pack `ready-for-dev` (Ali, 2026-09-17) → kod yetkili (CAP-001 §7). DCP-010 §8 **son dikey dilim** (0140→0145→0141→0142→0143→**0144**). SUPPLIER (0140) + SOURCING (0145) tüketir; build 0143'ten sonra yürür.
> **Contract authority.** Entity alanları `docs/analysis/contracts/contracting.openapi.yaml`'dan (x-owner MOD-0144, `x-min-contract: CLM-CONTRACT-BUNDLE`) türetilir; uydurma yasak (K12). Supplier (0140) ve award/rfx (0145) **consume edilir, yaratılmaz** — bilinmeyen supplier/rfx `fail-closed` (404 UNKNOWN_REFERENCE). Doküman binary burada saklanmaz; yalnız `evidenceRef` → MOD-0029/0031.
> **Revizyon 2 (2026-11-30, WP-PROC-COMMON-01 + WP-0144-0145-STATES-01) — dar revizyon; ONAYLANMADI.** Girdi: sahip kararları P-1, P-2, P-4, P-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §3) ve M-1 (düzeltilmiş hâli §3), M-3, M-4, M-5 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-04.md` §2, §3), R-5, R-6 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-05.md` §2) ve CT kararları (2026-11-30; §19); ölçüm `docs/records/audits/2026-11/mvp2-acceptance-gap-plan-2026-11-30.md` (§4.4; O-1, O-4…O-6); taslaklar `execution/domains/procurement/work-packs/WP-PROC-COMMON-01-uas-errors-datatable-host-tests.md` Bölüm 5 ve `execution/domains/procurement/work-packs/WP-0144-0145-STATES-01-contract-and-rfx-missing-states.md` Bölüm 4 (R-1…R-5). **İki parça:** (A) ortak dar revizyon — `data_mode` + `screens`, Repo Scope ek yolları, UAS-001 kapıları, hata kodu çevirisi (7 dil) ve `SUPPLIER_NOT_TRANSACTABLE` tüketimi, gerçek ana makine testleri, liste sunucu modu (son ortak dilim, M-3); (B) modüle özel — eksik durum geçişleri: **`InReview`** (yeni `SubmitContract` komutu ve ucu), **`Expired`** (okuma anında türetilir; yazma yok) ve **para birimi kuralı** (M-4: boş para birimi reddedilir; sabit "USD" varsayımı kalkar); sahip kararı R-5 ile davranışı değişen dört mevcut komut (`CreateContract`, `UpdateContract`, `ActivateContract`, `TerminateContract`) aynı dilimde denetime bağlanır. **Değişen yerler:** künye; §3 (ekran rotası dahil), §4 (`Status` ve `Currency` satırları), §5–§20; yeni bölümler `## 21. Audited Events`, `## Revizyon geçmişi`, `## Teslim dilimleri`. **Yerinde değişen kurallar:** §4 `Currency`, §12 `Currency`, §16 madde 3 (yaşam döngüsü) ve madde 7 (doğrulayıcı); ASSUMPTION-0144-02 ve -04'ün yeni okuması §19'da. **Yerinde düzeltilen ilk sürüm metni:** §3 ve §9 ekran rotası koda göre (`/Contracts`). **Yeni adlar (CT kararı 2026-11-30; bu revizyonun onay satırıyla yürürlüğe girer):** komut `SubmitContract`; sözleşme sürümü `contracting.openapi.yaml` 1.1.0 → 1.2.0 (yalnız eklemeli). **Yeni izin anahtarı ve yeni hata kodu yok.** Künyedeki `owner` ve `branch` satırları değişmez (CT kararı 2026-11-30). **Yerinde tamamlama (2026-11-30):** Revizyon 2 incelenmeden önce yazarın açık soruları sahip ve CT kararlarıyla kapatılıp aynı revizyona işlendi (yeni revizyon numarası açılmadı; kayıt §19). Ölçüm tabanı: `origin/main` `2cea20b67` (2026-11-30); manifest için hat dalı `aa3ea53d3`. Build ve test koşulmadı.
> **Onay notu (Revizyon 2).** Bu revizyon **onaylanmadı**. Yazar: CT (`bestepullukcu-alt`). Onaylayan: Ali (`GMG-ERP`) — yazan ≠ onaylayan; risk HIGH (yeni uç, sözleşme sürümü, kural değişikliği, izin / kiracı yüzeyi; CT-APR-01). Bu sürümün CT-APR-02 bağımsız incelemesi ve CT-APR-01 onay satırı main'de "onaylı" ölçülmeden DL-2…DL-7 kodu ve sözleşme dosyası başlamaz. Kod yetkisi yalnız ilgili iş paketinin dilimleriyle sınırlıdır (`WP-PROC-COMMON-01`: DL-2…DL-5; `WP-0144-0145-STATES-01`: DL-6, DL-7; eşleme `## Teslim dilimleri`). Yukarıdaki "Status guard" satırı ilk sürümün teslim edilmiş kapsamını (DL-1) anlatır; bu revizyonun eklediği dilimlere kod yetkisi vermez. Bu metin commit, push ya da dağıtım izni değildir.

## 1. Module Summary
Procurement/sourcing sözleşmeleri + clause library + clause deviation + onay (approval trail) SoR'u. Hedef kullanıcı: procurement operatörü + sözleşme onaylayan. Sözleşme yaşam döngüsü (Draft→InReview→Active→Expired/Terminated) ve standart clause kütüphanesi burada yönetilir; supplier kimliği (0140) ve award (0145) referans olarak bağlanır. Blueprint W-2, Procurement Suite / P2P; kanonik ad "Contracting & Clause Library"; Min Integration Contract = CLM-CONTRACT-BUNDLE.

## 2. Ownership and Boundaries
- **In-scope:** procurement/sourcing sözleşmesi (`Contract`: identity/status/lifecycle, supplier/award bağı, clause set, deviation, effective aralığı, currency), clause library (`Clause`: standart clause'lar), clause deviation kaydı (reference), sözleşme onay/aktifleştirme (approval trail via MOD-0023), evidenceRef linkage.
- **Out-of-scope:** doküman **binary** saklama (MOD-0029/0031 Evidence — yalnız `evidenceRef` referansı tutulur), supplier master/onboarding (MOD-0140), sourcing/RFx/bid/award **kararı** (MOD-0145), ödeme/AP (Finance/Treasury), supplier performance/portal (MOD-0147/0148 → MVP-6), envanter (n/a — bu modül stok tutmaz).
- **Owned contract:** `CONTRACTING` (`contracting.openapi.yaml`, x-owner MOD-0144). Tek-yazıcı seam (K15); producer surface additive-only (K16).

## 3. Owned Objects
- **Entity:** `Contract` (EntityBase) + `ClauseRef` (embedded: clauseId/deviation/deviationText), `Clause` (clause library, EntityBase).
- **Commands:** CreateContract, ActivateContract, (soft) DeleteContract, BulkDeleteContract, CreateClause. *(Update/soft-delete/bulk-delete → ASSUMPTION-0144-01.)*
- **Queries:** GetContractList, GetContractById, GetClauseLibraryList.
- **DTOs:** `contracting.openapi.yaml` şemaları (Contract, ContractUpsert, ClauseRef, ContractStatus, Clause, ClauseUpsert, Error).
- **API endpoints (server `/api/contracts`):** `POST /` (createContract), `GET /` (listContracts), `GET /{contractId}` (getContract), `POST /{contractId}/activate` (activateContract), `GET /clauses` (listClauseLibrary), `POST /clauses` (createClause).
- **Frontend route:** `/Contracts` (tenant shell) — koddaki Web rotası: `[Route("Contracts")]` (`frontend/Diten.Web/Controllers/ContractsController.cs:22`). **Revizyon 2 (CT kararı 2026-11-30):** metin koda göre düzeltildi; ilk sürüm `/Procurement/Contracts` yazıyordu. Görünüm klasörü `Views/Procurement/Contracts/` olarak kalır.
- **Permissions:** `procurement.contracts.{read|create|update|activate|delete|bulk-delete}`, `procurement.clauses.{read|create}`.
- **Revizyon 2 — komutlar:** + `SubmitContract` (yeni; DL-6; P-4). Kodda bugün olan yedi komut: `CreateContract`, `UpdateContract`, `ActivateContract`, `TerminateContract`, `DeleteContract`, `BulkDeleteContract`, `CreateClause` (`UpdateContract` ve `TerminateContract` ASSUMPTION-0144-01 / -02 ile gelmiş, sözleşme 1.1.0'a yazılmıştır). Bunlardan dördünün davranışı DL-6 ile değişir (`CreateContract`, `UpdateContract`: para birimi kuralı; `ActivateContract`: tarih kuralı; `TerminateContract`: `Expired` kapısı) ve dördü aynı dilimde denetime bağlanır (sahip kararı R-5; §21).
- **Revizyon 2 — uçlar (yalnız ekleme):** `POST /api/contracts/{contractId}/submit` (DL-6; `Idempotency-Key` zorunlu; gövde yok). Kodda ve sözleşme 1.1.0'da ayrıca `PATCH /api/contracts/{contractId}`, `POST /api/contracts/{contractId}/terminate`, `DELETE /api/contracts/{contractId}`, `DELETE /api/contracts/bulk` vardır. Liste ucuna DL-5 ile sunucu modu sorgu parametreleri eklenir.
- **Revizyon 2 — izinler:** yeni anahtar **yok**. `submit` ucu `procurement.contracts.update` ister (emsal: `terminate` aynı izinle çalışır — `ContractsController.cs:144-145`; ASSUMPTION-0144-02).
- **Revizyon 2 — hata kodları:** yeni kod adı **yok**; yeni kurallar mevcut `INVALID_STATE` (409) ve `VALIDATION_FAILED` (422) kodlarını döner. Tüketilen kod: `SUPPLIER_NOT_TRANSACTABLE` (422 — sözleşme oluşturmada; kuralın sahibi MOD-0140 DL-6).

## 4. Entity Fields
| Field | Type | Rules | Index |
|---|---|---|---|
| ContractId | string (public code) | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| SupplierId | string | required; **MOD-0140 consume**, fail-closed (unknown → 404) | Index |
| RfxId | string | nullable; **MOD-0145 award consume**, fail-closed | Index |
| Title | string | required, trim, max 200 | text |
| Status | enum(Draft/InReview/Active/Expired/Terminated) | required, default Draft. **Revizyon 2 (DL-6):** `InReview` `SubmitContract` ile yazılır; `Expired` **saklanmaz, türetilir** (§8) — saklanan değerler Draft / InReview / Active / Terminated | Index |
| EffectiveFrom | date | required | — |
| EffectiveTo | date | nullable; ≥ EffectiveFrom | — |
| Currency | string | **Revizyon 2 (M-4; DL-6): zorunlu** — boş para birimi 422 `VALIDATION_FAILED` ile reddedilir (oluşturma ve güncelleme); sunucu varsayılan yazmaz, sabit "USD" kalkar. Şirketin taban para biriminin MDM'den okunması MDM bağlantısı gelince (§20). İlk sürüm metni: "nullable; LE base currency (boşsa server default → ASSUMPTION-0144-04)" | — |
| Clauses[] | ClauseRef {clauseId, deviation?, deviationText?} | clauseId clause library referansı; deviation=true ise deviationText önerilir | — |
| WorkflowInstanceId | string | nullable; MOD-0023 approval instance (activate'te) | — |
| EvidenceRefs[] | string | nullable; **evidenceRef → MOD-0029/0031; binary YOK** | — |
| ContractVersion | string | contract shape sürümü (payload'da döner) | — |
| TenantId, LegalEntityId | Guid | **server-resolved, payload'da YOK**; her sorguda filtre | Compound |
| Id, IsDeleted, DeletedAt, CreatedAt, UpdatedAt | (EntityBase/audit) | soft-delete zorunlu | — |

**Clause (library) entity:**
| Field | Type | Rules | Index |
|---|---|---|---|
| ClauseId | string | server-assigned; unique/tenant+LE | Unique (Tenant+LE) |
| Category | string | required | Index (+Title unique-partial) |
| Title | string | required, trim | Unique(Category+Title, Tenant+LE) |
| Body | string | required | — |
| TenantId, LegalEntityId, EntityBase/audit | — | server-resolved; soft-delete | Compound |

> `form_field_count: 10` (supplierId, rfxId, title, effectiveFrom, effectiveTo, currency, clause satırı: clauseId/deviation/deviationText, evidenceRef) > 8 → `golden_reference: compact`. Clause create formu (category/title/body = 3) ikincil form; birincil sayım Contract create/edit formudur.

## 5. Repo Scope
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Contract/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Clause/**`
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Domain/**` (Contract, ClauseRef, Clause entities)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Persistence/**` (repositories, Mongo index config)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/ContractsController.cs`
- `frontend/Diten.Web/Views/Procurement/Contracts/**` + `wwwroot/assets/js/Procurement/Contracts/**` + `Resources/Views/Procurement/Contracts/**`
- **Revizyon 2 — ek yollar (yalnız DL-2…DL-7; dilim eşlemesi `## Teslim dilimleri`):**
- `frontend/Diten.Web/Controllers/ContractsController.cs` (Web denetleyicisi: hata kodu eşlemesi DL-2; yönlendirmenin kaldırılması ve "kayıt bulunamadı" yüzeyi DL-3; "incelemeye gönder" proxy eylemi DL-7)
- `frontend/Diten.Web/Models/Procurement/Contracts/**`
- `frontend/Diten.Web.Tests/Procurement/**` — beş paketin ortak klasörü; bu paket yalnız Contracts ekranının test dosyalarını ve ortak erişim reddi test dosyasındaki (öneri adı `ProcurementAccessDeniedTests.cs`) Contracts satırlarını yazar; mevcut `InvoiceMatchErrorL10nTests.cs` değişmez
- `frontend/Diten.Web/tests/**` — yalnız Contracts ekranının yeni vitest dosyaları; mevcut ortak test dosyaları değişmez
- `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Contracting/**`; ortak `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/TestInfrastructure/**` yalnız ekleme (mevcut üyeler değişmez; MOD-0140…0145 ortak kullanır)
- `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/ContractingManifestProvider.cs` — dosya bugün yalnız hat dalında (`aa3ea53d3`), `origin/main`'de yok (gap planı O-8); main'e girdikten sonra ve yalnız DL-3 / DL-7'de yazılır
- `docs/analysis/contracts/contracting.openapi.yaml` (§6: OWNED, yalnız eklemeli) — DL-5 (liste parametreleri) ve DL-6 (`submitContract`, türetme ve para birimi notları, `SUPPLIER_NOT_TRANSACTABLE` notu)
- `tests/architecture/audit-ledger/Diten.ProcurementService.md` — "Ölçüm notları" metni (işaretli komut listesi) ve `CreateContractCommand`, `UpdateContractCommand`, `ActivateContractCommand`, `TerminateContractCommand` satırlarının `## Bilinen borç` listesinden **çıkarılması** (DL-6; sahip kararı R-5; §21); listeye satır **eklenmez**
- `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` — yalnız `["Diten.ProcurementService"]` satırındaki `Debt` sayısı: defterden çıkan satır kadar **azaltılır**, aynı değişiklikte (DL-6; emsal MOD-0140 §5: 35 → 31). Sayı artırılmaz; dosyanın başka satırına dokunulmaz

## 6. Protected Paths
- `.antigravity/**`
- `services/Diten.SupplyChainService/**`, `services/Diten.MdmService/**` ve diğer domain servisleri
- `gateway/Diten.ApiGateway/**/ocelot.json` (integration-agent owned — ayrı task)
- `frontend/Diten.Web/Views/Archive/**`, `Views/Shared/_Layout.cshtml`
- `docs/analysis/contracts/supplier.openapi.yaml` (CONSUMED reference — SUPPLIER, redefine YASAK), `docs/analysis/contracts/sourcing.openapi.yaml` (CONSUMED reference — SOURCING award, redefine YASAK)
- `docs/analysis/contracts/inventory-bundle.openapi.yaml`, `product-master-bundle.openapi.yaml`, `location.openapi.yaml` (CONSUMED — redefine YASAK)
- `docs/analysis/contracts/contracting.openapi.yaml` **OWNED** (yazılabilir; additive-only, K16)
- **Revizyon 2:** ortak Web dosyaları — `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js`, `frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js`, `frontend/Diten.Web/Views/Shared/**` (`_AccessDenied`, `_TableSkeleton`, `_PermissionBootstrap` kullanılır, yazılmaz), `frontend/Diten.Web/Resources/SharedResource.*.resx` ve Governance rol köprüsü (`Views/Governance/RoleAssignments/**`, `wwwroot/assets/js/Governance/RoleAssignments/**`). Bunlardan birinde değişiklik gerekirse dokunmadan önce sorulur (XMC-001)
- **Revizyon 2:** öteki satın alma modüllerinin dosyaları (MOD-0140, MOD-0141, MOD-0142, MOD-0143, MOD-0145 görünümleri, betikleri, RESX'leri, handler'ları ve testleri). `CreateContractHandler` içindeki tedarikçi red kontrolü MOD-0140 DL-6'nın işidir — aynı dosyada bu paketin DL-6'sı yalnız para birimi kuralını değiştirir; iki iş aynı anda dallanmaz. `services/Diten.MdmService/**` yazılmaz ve bu revizyonda MDM çağrısı eklenmez

## 7. Dependencies
- **Backbone:** JWT/RBAC (MOD-0018), Audit (MOD-0021), Workflow/Approvals (MOD-0023, sözleşme onayı + clause deviation onayı), Evidence/Docs (MOD-0029/0031, doküman referansı — binary yok), Notification (MOD-0027).
- **Consumed contracts (owned-by-others, redefine YASAK):** `SUPPLIER` (MOD-0140 — `supplierId` doğrulama, fail-closed), `SOURCING` (MOD-0145 — `rfxId` award bağı, fail-closed). Consume-don't-own: yalnız okur/referanslar; lokal supplier/rfx kimliği açmaz.
- **Downstream consumers:** yok (sözleşme yaşam döngüsü şimdilik terminal SoR; MVP-6/raporlama ileride tüketebilir).
- **Revizyon 2 — para birimi kaynağı (M-4):** şirketin taban para birimi MDM'dedir (`LegalEntity.BaseCurrencyCode`); Procurement'ın MDM istemcisi bugün yoktur (MOD-0140 DL-4 ile gelecek). Bu revizyon MDM bağımlılığı **eklemez**: boş para birimi reddedilir. MDM okuması bağlantı gelince ayrı revizyondur (§20).
- **Revizyon 2 — denetim altyapısı:** BL-501 ortak iletici serviste kayıtlıdır (`AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)`; defterde kabul edilmiş iz `procurement-merkezi-iletim`, yol `b` — MOD-0140 DL-3, `origin/main`). Yeni komut ve davranışı değişen dört mevcut komut (sahip kararı R-5) bu yola bağlanır (§21); bayrak servis geneli olduğu için işaretli komut kaydını iş verisiyle aynı Mongo işleminde enlist etmek zorundadır.
- **Revizyon 2 — sıra bağımlılıkları:** `SUPPLIER_NOT_TRANSACTABLE` metni için MOD-0140'ın red kuralı revizyonunun onay satırı main'de (DL-2); manifest satırı için `ContractingManifestProvider.cs` `origin/main`'de (DL-7); aynı dosyaya aynı anda iki dal açılmaz (`WP-0140-DL6` → `CreateContractHandler.cs`; `WP-PROC-COMMON-01` → Web denetleyicisi ve Details sayfası).

## 8. Runtime Constraints
- Gateway port **5065**; frontend yalnız Gateway (5000) üzerinden çağırır.
- **Tenant + Legal-Entity izolasyonu her sorguda** (server-resolved; cross-LE fail-closed → 404).
- Soft delete (`IsDeleted`/`DeletedAt`).
- Idempotent create/activate (`Idempotency-Key` zorunlu header); replay yan-etki üretmez.
- Duplicate clause (Category+Title, Tenant+LE) → **409 DUPLICATE_CLAUSE**.
- Geçersiz durum geçişi (ör. aktif sözleşmeyi tekrar aktifleştirme) → **409 INVALID_STATE**.
- Bilinmeyen supplier/rfx → **404 UNKNOWN_REFERENCE** (fail-closed; consume-don't-own).
- Para = `Decimal` string (`^-?\d+(\.\d+)?$`), **float YASAK**; currency = LE base currency (AD-6).
- Mongo V3 GUID subtype-4.
- **Revizyon 2 — incelemeye gönderme (DL-6; P-4):** `SubmitContract` yalnız `Draft` sözleşmeyi `InReview` yapar; başka her durumda 409 `INVALID_STATE`, kayıt değişmez. `Idempotency-Key` zorunludur; aynı anahtarla tekrar mevcut durumu döner — ikinci geçiş ve ikinci denetim kaydı yazılmaz. Eşzamanlı iki gönderimden yalnız biri yazılır (sürüm koşullu yazma); kaybeden 409 `INVALID_STATE` alır. `InReview` sözleşme güncellenemez ve silinemez (bugünkü kural: yalnız `Draft`); etkinleştirilebilir (bugünkü kural: `Draft` / `InReview` → `Active`). Geri çekme (`InReview → Draft`) bu revizyonda **yoktur**.
- **Revizyon 2 — hata önceliği, `submit` (CT kararı 2026-11-30):** 403 (izin yok) → 404 `NOT_FOUND` (kayıt yok, silinmiş, başka şirketin ya da başka kiracının) → 409 `INVALID_STATE` (durum `Draft` değil) → 422 (bu uçta gövde yoktur; basamak boştur); aynı anahtarla tekrarda mevcut durum 404'ten sonra ve 409'dan önce döner.
- **Revizyon 2 — `Expired` türetilir (DL-6; P-4):** saklanan durum `Active` ve `EffectiveTo` doluysa ve **bugünün tarihi (UTC) `EffectiveTo`'dan büyükse** görünen durum `Expired`'dır (`EffectiveTo` günü dahil geçerlidir). Tek fonksiyon; yanıt eşlemesi (tekil ve liste), liste süzgeci (`status=Expired`, `status=Active`) ve durum kapıları aynı fonksiyonu kullanır. `Draft`, `InReview` ve `Terminated` kayıtlar türetmeye girmez. Arka plan işi yok, yazma yok, denetim olayı yok. `Expired` sözleşmenin sonlandırılması 409 `INVALID_STATE`; `EffectiveTo` değeri geçmiş bir sözleşmenin etkinleştirilmesi 422 `VALIDATION_FAILED`. Saat, test edilebilir bir saat kaynağından okunur. Bilinen sınır: şirketin saat dilimi kullanılmaz (kaynağı yok); gün sınırı UTC'dir.
- **Revizyon 2 — para birimi (DL-6; M-4):** oluşturma ve güncellemede para birimi boşsa (yok, boş metin ya da yalnız boşluk) 422 `VALIDATION_FAILED`, kayıt yazılmaz; `ContractingContract.DefaultCurrency` ("USD") kalkar ve `Features/Contract/**` altında sabit para birimi kalmaz. Yukarıdaki "currency = LE base currency (AD-6)" cümlesinin eşitlik kısmı MDM bağlantısı gelene kadar denetlenmez (bilinen sınır). Mevcut "USD" kayıtları taşınmaz: kullanıcının yazdığı USD ile eski varsayılan ayırt edilemez.
- **Revizyon 2 — tedarikçi red kodu (tüketim; M-1 düzeltmesi):** MOD-0140 DL-6 birleştikten sonra `POST /api/contracts`, çağıran şirketle ilişkisi `Active` olmayan tedarikçi için **422 `SUPPLIER_NOT_TRANSACTABLE`** döner; kayıt yazılmaz. Kuralın sahibi ve sırası MOD-0140 §8'dedir. Bu paket kodu yalnız **tüketir**: ekranda 7 dilde metin (DL-2) ve sözleşme açıklaması (DL-6). Sonradan kapanan tedarikçinin sözleşmesinin incelemeye gönderilmesi ya da etkinleştirilmesi tedarikçiyi yeniden okumaz (MOD-0140 §20, açık).
- **Revizyon 2 — liste (DL-5):** sözleşme listesi sunucu modundadır (`data_mode: server`); liste ucu sayfalama, arama ve sıralamayı sunucuda yapar, sayım kiracı + şirket süzgeçlidir; `status` süzgeci ve sayımlar türetilmiş durumu kullanır (§16).

## 9. Layout & Shell Contract
- `shell: tenant` → tüm `Views/Procurement/Contracts/*.cshtml` dosyalarında `Layout = "_LayoutTenantShell"` **AÇIKÇA**.
- View klasörü: `Views/Procurement/Contracts/` · Frontend route: `/Contracts`; alt sayfalar `/Contracts/Create`, `/Contracts/Edit/{id}`, `/Contracts/Details/{id}`. **Revizyon 2 (CT kararı 2026-11-30):** rota koda göre düzeltildi (§3); ilk sürüm `/Procurement/Contracts` yazıyordu.

## 10. Backend File Convention
Golden Reference **Compact** birebir: `Features/Contract/` (ve `Features/Clause/`) altında Commands/, Queries/, Handlers/CommandHandlers/, Handlers/QueryHandlers/, Validators/, `ContractModels.cs` (+ `ClauseModels.cs`). Naming: Command/Query record; Handler/Validator class **suffix YOK** (`CreateContractHandler`, `CreateContractValidator`, `ActivateContractHandler`, `CreateClauseHandler`).

**Revizyon 2 — yeni dosyalar (aynı kural: Command `record`; Handler adında `Command` soneki yok):** `Features/Contract/Commands/SubmitContractCommand.cs`, `Features/Contract/Handlers/CommandHandlers/SubmitContractHandler.cs`. `SubmitContract` gövde taşımaz; validator dosyası gerekmez. Türetme fonksiyonu `Features/Contract/` altında tek dosyadadır (`ContractEffectiveStatus.cs` — CT kararı 2026-11-30) ve `ContractMapping`, `ListContractsHandler`, `GetContractByIdHandler`, `TerminateContractHandler`, `ActivateContractHandler` onu kullanır. Yeni komut ve davranışı DL-6 ile değişen `CreateContractCommand`, `UpdateContractCommand`, `ActivateContractCommand`, `TerminateContractCommand` `ICentralAuditDeclaration` taşır (§21; sahip kararı R-5).

## 11. Frontend File Contract
Compact seti: `Index.cshtml`, `_Filter.cshtml`, `_DataTable.cshtml` (`data-dt-standard="v2"`), `_IndexL10n.cshtml`, `Create.cshtml`, `Edit.cshtml`, `Details.cshtml`, `_Form.cshtml`, `{Module}Index.cs` + `index.js` + `index.l10n.js`. **YASAK:** `_CreateEditOffcanvas`, `_DetailsQuickView` (compact). L10n: tenant modülü → **7 dil** (en, tr, fr, es, zh, ar, ru).
- **Revizyon 2 (DL-2):** servis hata kodu kullanıcıya ham gösterilmez. Kod → RESX anahtarı eşlemesi Web denetleyicisinde (`InvoiceMatchController` deseni: eşleme sözlüğü + genel hata metnine düşüş) ve `details.js` / `index.js` hata yollarında yapılır; metinler `Resources/Views/Procurement/Contracts/` altındaki yedi dosyadan gelir.
- **Revizyon 2 (DL-3):** `Create.cshtml`, `Edit.cshtml` ve `Details.cshtml` de izin kapısı taşır (`@inject Diten.Web.Services.IPermissionSnapshot Perms`; izin yoksa yalnız `<partial name="_AccessDenied" … />` + `return;` — emsal `Views/Manufacturing/Boms/{Create,Edit,Details}.cshtml`). Liste ve Details düğmeleri ile madde kütüphanesi paneli (`_ClauseLibrary.cshtml`) izne göre çizilir. Bu ekranın Edit sayfası kaydeder (yalnız `Draft`); "Düzenle" eylemi `procurement.contracts.update` izniyle ve yalnız `Draft` sözleşmede çizilir (M-3'ün bu ekrana uygulanışı — CT kararı 2026-11-30: kaydetmeyecek forma gidilmez).
- **Revizyon 2 (DL-5):** `_DataTable.cshtml` `data-dt-data-mode="server"` beyan eder ve ortak `<partial name="_TableSkeleton" />` parçasını kullanır; `index.js` `DitenDataTable.createList({ dataMode: 'server', … })` ile kurulur (sayfa `serverSide`, `ajax.data`, `ext.search` yazmaz); dışa aktarma sunucu modundadır (BL-452). Kural: `.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi".
- **Revizyon 2 (DL-7):** Details sayfasına "İncelemeye gönder" eylemi eklenir; yalnız `Draft` sözleşmede ve `procurement.contracts.update` izni olana çizilir. `_Form.cshtml`'de para birimi alanı zorunlu işaretlenir ve ipucu metni yeni kuralı söyler. Süzgeçteki `InReview` ve `Expired` seçenekleri gerçek kayıt döndürür. Yeni offcanvas / quick-view dosyası açılmaz (Compact kuralı). Metinler 7 dil.

## 12. Validation Rules
| Field | Required | Rule | DB | Pre-check |
|---|---|---|---|---|
| SupplierId | Evet | var olan supplier (0140); fail-closed | — | ValidateSupplier (SUPPLIER contract) |
| RfxId | Hayır | verilirse var olan award (0145); fail-closed | — | ValidateRfx (SOURCING contract) |
| Title | Evet | trim, max 200 | — | — |
| EffectiveFrom | Evet | date, zorunlu | — | — |
| EffectiveTo | Hayır | date; ≥ EffectiveFrom | — | — |
| Currency | **Evet (Revizyon 2, M-4)** | trim sonrası boş değil; boşsa 422 `VALIDATION_FAILED` (oluşturma ve güncelleme); sunucu varsayılan yazmaz. İlk sürüm metni: "Hayır — boşsa LE base currency" | — | — |
| Clauses[].clauseId | Evet (satırda) | clause library'de var | — | ExistsClauseAsync |
| Clauses[].deviationText | Koşullu | deviation=true ise önerilir | — | — |
| Clause.category / title / body | Evet | trim; (category+title) unique | Unique-partial | ExistsByCategoryTitleAsync |
| **Revizyon 2 (DL-6)** Contract.submit | — | Status=Draft (aksi 409); `Idempotency-Key` zorunlu | sürüm koşullu yazma | — |
| **Revizyon 2 (DL-6)** Contract.activate | — | mevcut kurala ek: `EffectiveTo` doluysa bugünden (UTC) küçük olamaz (aksi 422) | — | — |
| **Revizyon 2 (DL-6)** Contract.terminate | — | mevcut kurala ek: görünen durum `Expired` ise 409 | — | — |

## 13. Failure Path to Verify
- **Duplicate clause** (aynı Category+Title, Tenant+LE) → 409 DUPLICATE_CLAUSE + field-level error + kayıt yok + reload temiz.
- **Missing Title/EffectiveFrom** → 400/422 VALIDATION_FAILED + validator mesajı + save engellenir.
- **Unknown supplier/rfx** (consume fail-closed) → 404 UNKNOWN_REFERENCE + kayıt oluşmaz.
- **Invalid state transition** (aktif sözleşmeyi tekrar activate) → 409 INVALID_STATE + sessiz overwrite YOK.
- **Unauthorized actor** (izin yok) → 403 + action disabled/permission-denied (UAS-001: iskelet çizilmez, yönlendirme yok).
- **Cross-tenant/LE erişim** → 404 (sızıntı yok).
- **Revizyon 2 — incelemeye gönderme (DL-6):** `InReview`, `Active`, `Expired` ya da `Terminated` sözleşmeye `submit` → 409 `INVALID_STATE`; `procurement.contracts.update` izni yok → 403; başka şirketin / kiracının ya da silinmiş sözleşme → 404; `InReview` sözleşmeye `PATCH` ya da silme → 409. Her red yolunda kayıt değişmez ve denetim kaydı yazılmaz.
- **Revizyon 2 — süresi dolan sözleşme (DL-6):** `Active` ve `EffectiveTo` dünden eski → okumada ve listede `Expired`; sonlandırma → 409 `INVALID_STATE`; `EffectiveTo` = bugün → `Active`; süresi geçmiş tarihle etkinleştirme → 422 `VALIDATION_FAILED`.
- **Revizyon 2 — boş para birimi (DL-6; M-4):** para birimi olmadan oluşturma ya da güncelleme → 422 `VALIDATION_FAILED` + kayıt yok / kayıt değişmez; form alanın zorunlu olduğunu 7 dilde söyler (DL-7).
- **Revizyon 2 — işleme kapalı tedarikçi (DL-2; MOD-0140 DL-6):** ilişkisi `Active` olmayan tedarikçiyle sözleşme oluşturma → 422 `SUPPLIER_NOT_TRANSACTABLE` + kayıt yok; Create formu kodu ham göstermez, 7 dilde ne yapılacağını söyleyen metin gösterir ("tedarikçi bu şirkette işleme kapalı; tedarikçi kaydındaki durumu kontrol edin" anlamında).
- **Revizyon 2 — yetkisiz sayfa (DL-3; UAS-001):** sayfa iznini (§14) taşımayan oturumlu kullanıcı `/Contracts`, `/Contracts/Create`, `/Contracts/Edit/{id}` ya da `/Contracts/Details/{id}` açarsa (adresler koddaki Web rotalarıdır — §3, §9) → kabuk içinde **yalnız** erişim reddi açıklaması; başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır.
- **Revizyon 2 — okunamayan kayıt (DL-3):** kayıt yok, silinmiş, başka şirketin ya da başka kiracının → Edit / Details listeye **yönlendirmez**; aynı adreste, kabuk içinde "kayıt bulunamadı" açıklaması (HTTP 404). İzni olmayan kullanıcı aynı adreste erişim reddi görür: "yetki yok" ile "kayıt yok" ayırt edilir, kaydın varlığı sızmaz.
- **Revizyon 2 — ham hata kodu (DL-2):** servis `errors` dizisi, istisna iletisi ya da kod (`UNKNOWN_REFERENCE`, `DUPLICATE_CLAUSE`, …) ekrana çıkmaz; eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; 403 yanıtı erişim reddi metnidir.
- **Revizyon 2 — kiracılar arası erişim (DL-4):** kiracı A'nın sözleşmesi ya da maddesi kiracı B kullanıcısıyla okuma, liste, güncelleme, etkinleştirme, sonlandırma ve silmede → 404 / listede yok — gerçek ana makine ve gerçek Mongo ile ölçülür (ilk sürümde yalnız şirketler arası durum sahte depoda ölçülüyordu).

## 14. Authorization Convention
- Policy: `[Authorize]` (tenant actor).
- Permission format (PKS-001, lowercase-dotted, ≥3 segment): `procurement.contracts.{action}`, `procurement.clauses.{action}`.
- Actions (contracts): read, create, update, activate, delete, bulk-delete. Actions (clauses): read, create.
- Actor: tenant_user (procurement rolü); server-side `[HasPermission]` zorunlu.
- **Revizyon 2 — uç → izin:** `POST /api/contracts/{contractId}/submit` → `procurement.contracts.update` (yeni anahtar yok). Yeni uç `[HasPermission]` taşır; kiracı + şirket süzgeci her sorguda uygulanır. Bu revizyon izin anahtarı eklemez ve değiştirmez.
- **Revizyon 2 (DL-3, DL-7) — sayfa ve düğme izinleri (görüntüleme kararı; yetkinin tek kaynağı servis `[HasPermission]` olarak kalır, UAS-001 §4):** liste ve Details sayfası `procurement.contracts.read`; Create sayfası `procurement.contracts.create`; Edit sayfası `procurement.contracts.update`. Düğmeler: Yeni → `create`; Sil → `delete`; Toplu sil → `bulk-delete`; "Düzenle" → `update` ve yalnız `Draft`; Details "Etkinleştir" → `procurement.contracts.activate`; "Sonlandır" → `procurement.contracts.update`; "İncelemeye gönder" → `procurement.contracts.update` ve yalnız `Draft` (DL-7); madde kütüphanesi paneli → `procurement.clauses.read`; madde ekleme → `procurement.clauses.create`.
- **Revizyon 2 (DL-7) — manifest:** `SUBMIT` eylem satırı `procurement.contracts.update` taşır; rol ekranında etiketli görünür (ham anahtar yok). Rol köprüsü dosyalarına dokunulmaz.

## 15. Gateway / API Routing Decision
- Karar: Gateway değişikliği **gerekli** (`/api/contracts` → 5065). `ocelot.json` protected; bu pack yazmaz — explicit Upstream/Downstream (`/api/contracts`, `/api/contracts/{everything}`) + OPTIONS içeren **integration-agent task**'ı olarak ayrı yürütülür.
- **Revizyon 2 (ölçüm, `origin/main` `2cea20b67`):** `ocelot.json` `/api/contracts` ve `/api/contracts/{everything}` rotalarını GET / POST / PUT / PATCH / OPTIONS / DELETE ile 5065'e taşır; yeni `submit` alt yolu ve liste parametreleri yeni rota gerektirmez. Dilim başında yeniden ölçülür; rota eksikse integration-agent işi açılır, bu paket `ocelot.json` yazmaz. Tarayıcı betiği servis portunu (5065) çağırmaz.

## 16. Acceptance Criteria
- [ ] `POST /api/contracts` idempotent create → 201; `GET` list/by-id tenant+LE filtreli; bilinmeyen supplier/rfx → 404 UNKNOWN_REFERENCE (fail-closed).
- [ ] `POST /api/contracts/{contractId}/activate` idempotent; Draft/InReview→Active geçişi + approval trail (MOD-0023, `workflowInstanceId` set); aktif→activate → 409 INVALID_STATE.
- [ ] **(Revizyon 2: `InReview` ve `Expired` kısmının ölçülebilir hâli aşağıdaki DL-6 maddeleridir.)** Sözleşme yaşam döngüsü Draft→InReview→Active→Expired/Terminated izlenebilir; clause deviation (deviation/deviationText) kaydedilir; `evidenceRef` linkage (MOD-0029/0031) tutulur, binary saklanmaz.
- [ ] `GET/POST /api/contracts/clauses`: duplicate (category+title) → 409 DUPLICATE_CLAUSE; clause library sayfalı (cursor) döner.
- [ ] Tenant+LE izolasyon: cross-LE 404; unauthorized 403 (UAS-001); soft delete.
- [ ] L3 persistence (contracts/approvals) + E4 evidence (state-changing: create/activate).
- [ ] Tüm `Views/Procurement/Contracts/*.cshtml` → `Layout = "_LayoutTenantShell"` açık; `verify_datatable_page.py --area Procurement --module Contracts --reference compact` PASS. **(Revizyon 2, M-3):** doğrulayıcı çıkışı DL-5 sonunda ölçülür; ortak `personalization-client.js` kaynaklı satır **bilinen sapma (ortak dosya)** olarak kaydedilir ve bu maddenin dışındadır — ayrıntı aşağıdaki DL-5 maddeleri.
- [ ] RESX 7-dil parite PASS.
- [ ] **(DL-2; Revizyon 2; WP-PROC-COMMON-01 AC-B1)** Contracts ekranında (form gönderimi, Details eylemleri, madde ekleme, listede silme ve toplu silme) servis hata kodu kullanıcıya **ham gösterilmez**; servisin bu ekran için döndürdüğü her kod — ölçüm: `INVALID_STATE`, `NOT_FOUND`, `UNKNOWN_REFERENCE`, `VALIDATION_FAILED`, `DUPLICATE_CLAUSE` — `Resources/Views/Procurement/Contracts/` altında 7 dilde (en, tr, fr, es, zh, ar, ru) bir anahtara eşlenir. Dilim başında servis yeniden ölçülür; o gün dönen her kod eşlenir.
- [ ] **(DL-2; Revizyon 2; AC-B2)** `SUPPLIER_NOT_TRANSACTABLE` (422) sözleşme oluşturma formunda 7 dilde, ne yapılacağını söyleyen metinle gösterilir; kod ekrana çıkmaz; kayıt oluşmaz; aynı form ilişkisi `Active` olan tedarikçiyle başarılıdır.
- [ ] **(DL-2; Revizyon 2; AC-B3)** Eşlenmeyen kod, JSON olmayan gövde ve taşıma hatası genel hata metnine düşer; istisna iletisi ve kod ekrana çıkmaz; 403 yanıtı erişim reddi metnidir. `details.js` ve `index.js` hata yolları `errs.join` ile ham metin birleştirmez.
- [ ] **(DL-2; Revizyon 2; AC-B4)** Her hata anahtarı yedi RESX dosyasında vardır ve İngilizce dışındaki altı dilde değeri İngilizcesinden farklıdır (koruma testi).
- [ ] **(DL-3; Revizyon 2; AC-A1)** Create, Edit ve Details sayfaları, §14'teki sayfa iznini taşımayan oturumlu kullanıcıya kabuk içinde **yalnız** `_AccessDenied` çizer: başlık, form iskeleti, kart, düğme, sayfa betiği ve L10n bloğu yok; yönlendirme yok; adres aynı kalır. Liste sayfasının bugünkü kapısı korunur.
- [ ] **(DL-3; Revizyon 2; AC-A2)** Okunamayan kayıt (yok, silinmiş, başka şirketin, başka kiracının) için Edit / Details listeye yönlendirmez; aynı adreste "kayıt bulunamadı" açıklaması çizer (HTTP 404). İzinsiz kullanıcıya önce erişim reddi uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A3)** İzni olmayan eylemin düğmesi çizilmez: Yeni, Sil, Toplu sil, "Düzenle", Details "Etkinleştir" ve "Sonlandır", madde kütüphanesi paneli ve madde ekleme — her biri §14'teki izniyle.
- [ ] **(DL-3; Revizyon 2; M-3)** "Düzenle" eylemi yalnız `Draft` sözleşmede çizilir (taslak olmayan sözleşmede Edit kaydetmez; servis 409 döner). Edit sayfası adresle açılırsa sayfa izni kapısı ve "kayıt bulunamadı" kuralı uygulanır.
- [ ] **(DL-3; Revizyon 2; AC-A4)** Servis `[HasPermission]` denetimi değişmez ve tek yetki kaynağıdır: görünüm kapısı kaldırılsa da servis 403 döner.
- [ ] **(DL-3; Revizyon 2; AC-A5)** Erişim reddi ve "kayıt bulunamadı" metinleri 7 dilde RESX'ten gelir; ekranda `403`, `Forbidden`, `Permission denied` geçmez.
- [ ] **(DL-4; Revizyon 2; AC-D1)** Modülün her HTTP ucu (`GET /api/contracts`, `GET /api/contracts/{contractId}`, `POST /api/contracts`, `PATCH /api/contracts/{contractId}`, `POST /api/contracts/{contractId}/activate`, `POST /api/contracts/{contractId}/terminate`, `DELETE /api/contracts/{contractId}`, `DELETE /api/contracts/bulk`, `GET /api/contracts/clauses`, `POST /api/contracts/clauses`) için: gereken izin olmadan istek **403**, izinle başarı — gerçek ana makine (`ProcurementApiFactory`), gerçek izin denetimi. DL-6'nın `submit` ucu kendi diliminde aynı matrise eklenir.
- [ ] **(DL-4; Revizyon 2; AC-D2)** Kiracı A'nın sözleşmesi ve maddesi kiracı B kullanıcısıyla okuma, liste, güncelleme, etkinleştirme, sonlandırma ve silmede **404** / listede yok; şirket A'nın kaydı aynı kiracının şirket B kullanıcısıyla aynı sonuç. **Gerçek Mongo** (`ProcurementMongoReplicaSet`), sahte depo değil.
- [ ] **(DL-4; Revizyon 2; AC-D3)** Soft delete gerçek Mongo'da: silinen sözleşme listede ve tekil okumada yok; belge koleksiyonda `IsDeleted` / `DeletedAt` ile durur (hard delete yok).
- [ ] **(DL-4; Revizyon 2; AC-D4)** Testler 27017–27021 ve ≥ 49152 portlarına ve ortak geliştirme Mongo'suna bağlanmaz; `DITEN_TEST_MONGOD` yoksa kırmızıdır (atlanmaz).
- [ ] **(DL-4; Revizyon 2; AC-D5)** Mevcut sahte depolu testler (`Contracting/ContractingBackendTests.cs`) silinmez ve bu dilimde değiştirilmeden yeşil kalır. (DL-6'da değişen tek mevcut test aşağıda yazılıdır.)
- [ ] **(DL-5; Revizyon 2; AC-C1)** `data_mode: server` üç yerde aynıdır: bu paketin künyesi, `<table data-dt-data-mode="server">` ve sayfa betiği (`createList({ dataMode: 'server' })`).
- [ ] **(DL-5; Revizyon 2; AC-C2)** `_DataTable.cshtml` ortak `_TableSkeleton` parçasını kullanır (eski iskelet bloğu yok).
- [ ] **(DL-5; Revizyon 2; AC-C3)** Sözleşme listesi 50'den fazla kayıtta bütün kayıtlara sayfalama, arama ve sıralamayla ulaşır: `GET /api/contracts` `start` / `length` / `search` / `orderBy` / `orderDir` alır ve `{ items, total, filteredTotal }` döner; `total` ve `filteredTotal` kiracı + şirket (`TenantId` + `LegalEntityId`) süzgeçli ve silinmemiş kayıtlardan sayılır (başka kiracının ve başka şirketin kaydı ne satırlarda ne sayımlarda yer alır; `read` izni olmadan 403); `orderBy` beyaz liste dışı ve `orderDir` geçersiz → 400; `length` 1…500; dışa aktarma eşleşen bütün satırları verir (BL-452); parametresiz çağrı bugünkü şeklini korur. Sözleşmeye yalnız ekleme yapılır: liste parametreleri 1.2.0 içinde değildir, DL-5 ile ayrı eklemeli sürümdür (numarası o dilimde; CT kararı 2026-11-30). DL-6 birleşmişse `status` süzgeci ve sayımlar türetilmiş durumu kullanır; birleşmemişse bu, DL-6'nın ölçütüdür.
- [ ] **(DL-5; Revizyon 2)** Madde kütüphanesi ucu (`GET /api/contracts/clauses`, `category` + imleç) bu dilimde değişmez. Panelin tek sayfada (50) kesilip kesilmediği dilim başında ölçülür ve rapora yazılır; düzeltme ayrı karardır (sessiz düzeltme yok). İmleçli bu ikinci liste DL-5'in dışındadır; dilim başında ölçülür (CT kararı 2026-11-30).
- [ ] **(DL-5; Revizyon 2; AC-C4)** Doğrulayıcı Contracts ekranında koşulur; kalan her sapma numaralı listeyle rapora yazılır. Ortak `personalization-client.js` kaynaklı satır (referans ekran `DevEnablement/GoldenReferenceCompact`'ta da çıkar) modülün test kaydına **"bilinen sapma (ortak dosya)"** olarak yazılır (M-3); bu paket o dosyayı yazmaz. Sessiz düzeltme ve sessiz atlama yok (BL-440).
- [ ] **(DL-6; Revizyon 2; WP-0144-0145-STATES-01 AC-1)** `POST /api/contracts/{contractId}/submit` taslak sözleşmeyi `InReview` yapar; `InReview`, `Active` ya da `Terminated` sözleşmede 409 `INVALID_STATE`; aynı `Idempotency-Key` ile tekrar ikinci geçiş yapmaz; `procurement.contracts.update` olmadan **403**.
- [ ] **(DL-6; Revizyon 2; AC-2)** `InReview` sözleşme etkinleştirilebilir (mevcut `Activate_from_in_review_transitions_to_active` artık gerçek geçişle kurulur); güncellenemez ve silinemez (409).
- [ ] **(DL-6; Revizyon 2; AC-3)** `Active` ve `EffectiveTo` dünden eski olan sözleşme tekil okumada ve listede `Expired` görünür; `EffectiveTo` = bugün olan `Active` görünür; `EffectiveTo` boş olan hiç `Expired` olmaz. Sabit saatle test edilir.
- [ ] **(DL-6; Revizyon 2; AC-4)** Liste süzgeci türetilmiş durumla çalışır: `status=Expired` yalnız süresi dolanları, `status=Active` yalnız süresi dolmayanları döner (aynı kayıt iki süzgeçte birden çıkmaz) — gerçek Mongo süzgecinde ölçülür; `Expired` sözleşmenin sonlandırılması 409; süresi geçmiş tarihle etkinleştirme 422.
- [ ] **(DL-6; Revizyon 2; AC-5; M-4)** Boş para birimiyle oluşturma ve güncelleme 422 `VALIDATION_FAILED`; oluşturmada kayıt yok, güncellemede kayıt değişmez; kodda sabit para birimi **kalmaz** (kaynak ölçümü: `Features/Contract/**` altında `"USD"` 0 satır). Para birimi dolu istek bugünkü gibi başarılıdır.
- [ ] **(DL-6; Revizyon 2; AC-6)** Başka şirketin ya da başka kiracının sözleşmesine `submit` **404**; silinmiş sözleşmeye `submit` **404** — gerçek ana makine, gerçek Mongo. `submit` hard delete yapmaz ve silinmiş kaydı geri getirmez.
- [ ] **(DL-6; Revizyon 2; CT kararı 2026-11-30)** `submit` ucunda hata önceliği 403 → 404 → 409 → 422'dir (§8; uçta gövde yoktur) ve çakışma testleriyle sabitlenir: izinsiz kullanıcı var olmayan sözleşmede **403**; izinli kullanıcı var olmayan, silinmiş ya da başka şirketin / kiracının sözleşmesinde **404**; taslak olmayan sözleşmede **409**.
- [ ] **(DL-6; Revizyon 2; AC-12; sahip kararı R-5)** `SubmitContractCommand` ve davranışı DL-6 ile değişen dört mevcut komut (`CreateContractCommand`, `UpdateContractCommand`, `ActivateContractCommand`, `TerminateContractCommand`) BL-501 ile denetlenir (§21): başarılı komut iş verisiyle aynı Mongo işleminde tam bir kayıt bırakır; başarısız komut (403, 404, 409, 422) ve yazmadan biten tekrar kayıt bırakmaz. `AuditTrailStandardTests` yeşil; defterin "Bilinen borç" listesine satır **eklenmez**, dört satır **çıkar** ve `AuditTrailStandardTests.cs` içindeki `Diten.ProcurementService` `Debt` sabiti aynı değişiklikte dört azalır (ölçüm: `origin/main` `2cea20b67`'de 31; o günkü değerden düşülür). Beş komutun izin, kiracı + şirket izolasyonu (404) ve soft delete davranışı değişmez (DL-4 testleri yeşil kalır).
- [ ] **(DL-6; Revizyon 2; AC-13)** `contracting.openapi.yaml` yeni sürümü yalnız eklemelidir: önceki sürüme karşı fark ölçümünde silinen / değişen yol, işlem, parametre, alan, enum değeri, `required` ya da yanıt kodu **0** (`ContractUpsert.currency` şemada isteğe bağlı kalır; kural açıklamaya yazılır); `createContract` 422 açıklamasında `SUPPLIER_NOT_TRANSACTABLE` notu yer alır.
- [ ] **(DL-6; Revizyon 2; AC-17)** Değişen tek mevcut test `ContractingBackendTests.cs:230`'dur (sabit para birimi beklentisi): yeni kurala göre yeniden yazılır, silinmez.
- [ ] **(DL-7; Revizyon 2; AC-14)** Details sayfasında "İncelemeye gönder" yalnız taslak sözleşmede ve `procurement.contracts.update` izni olana çizilir; onay kutusu, başarı ve hata metinleri 7 dildedir; ham kod yok.
- [ ] **(DL-7; Revizyon 2; AC-15)** Sözleşme formunda para birimi alanı zorunludur ve ipucu metni yeni kuralı söyler (7 dil); süzgeçte `InReview` ve `Expired` seçenekleri gerçek kayıt döndürür.
- [ ] **(DL-7; Revizyon 2; AC-16)** Manifestteki `SUBMIT` eylemi rol ekranında etiketli görünür (ham anahtar yok).
- [ ] **(DL-2…DL-7; Revizyon 2; AC-O1, AC-O2)** Her dilimde: Procurement tam suite (süzgeçsiz), mimari testler, `frontend/Diten.Web.Tests` ve Web vitest — dilim başına göre yeni kırmızı yok, atlanan Mongo testi yok; `git diff --stat` ile dokunulan her dosya bu paketin §5 kapsamındadır.

## 17. Test Expectations
- Unit: validator (duplicate clause, missing title/effectiveFrom, effectiveTo≥from), handler (create/activate/createClause).
- Integration: tenant isolation (cross-LE 404), soft-delete, idempotency replay (create/activate yan-etki yok), invalid state transition 409, unknown supplier/rfx fail-closed 404.
- Contract: `contracting.openapi.yaml` mock (Prism) ile şekil uyumu; CONSUMED SUPPLIER/SOURCING doğrulama mock'a karşı.
- Frontend: browser smoke + DataTable verifier PASS.
- Build: ProcurementService + frontend + gateway 0-error.
- **Revizyon 2 — DL-2 (hata kodu):** `frontend/Diten.Web.Tests/Procurement/` altında Contracts hata eşleme testi (emsal `InvoiceMatchErrorL10nTests`: kod → anahtar, eşlenmeyen kod, 403, JSON olmayan gövde, taşıma hatası, 7 dilde anahtar ve çeviri); betik hata yolu için vitest ya da kaynak ölçüm testi. Sabotaj (üretim kodunda tek değişiklik → kırmızı): SB-1 eşleme sözlüğünden bir kod silinir; SB-2 bir dilin RESX'inden bir hata anahtarı silinir; SB-3 `details.js`'te ham `errs.join` geri konur; SB-4 istisna iletisi `ModelState`'e yazılır.
- **Revizyon 2 — DL-3 (UAS-001):** gerçek denetleyici + gerçek görünüm testi (emsal `frontend/Diten.Web.Tests/Controllers/LskuAccessDeniedTests.cs`): Create / Edit / Details × izinsiz kullanıcı; okunamayan kayıt; yalnız `read` izinli kullanıcıda düğmeler; taslak olmayan sözleşmede "Düzenle" yok. Sabotaj: SA-1 `Create.cshtml`'den kapı silinir; SA-2 denetleyicide `RedirectToAction(nameof(Index))` geri konur; SA-3 Yeni düğmesinin izin koşulu silinir; SA-4 Edit kapısı koşulsuz yapılır; SA-5 "Düzenle" eyleminin `Draft` koşulu silinir. UAS-001 §8 gereği ayrıca **canlı** denenir (gap planı T-3, T-4, T-5).
- **Revizyon 2 — DL-4 (gerçek ana makine):** `services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests/Contracting/` altında ana makine testleri (`ProcurementApiFactory.ClientFor(tenant, company, user, permissions, superAdmin)`, `ProcurementMongoReplicaSet`): izin matrisi, kiracı ve şirket izolasyonu, soft delete. Sabotaj: SD-1 depo süzgecinden `TenantId` çıkarılır → kiracılar arası testler; SD-2 `LegalEntityId` çıkarılır → şirketler arası testler; SD-3 bir denetleyici eyleminden `[HasPermission]` silinir → o ucun 403 testi; SD-4 silme belgeyi gerçekten siler → soft delete testi; SD-5 liste sorgusundan silinmiş kayıt süzgeci çıkarılır → "silinen kayıt listede yok" testi.
- **Revizyon 2 — DL-5 (liste):** servis testleri (sayfalama, arama, sıralama beyaz listesi 400, sayım kiracı + şirket süzgeçli, parametresiz çağrı eski şekil) + sözleşme fark ölçümü + doğrulayıcı çıktısı. Sabotaj: SC-1 sayım sorgusundan `TenantId` çıkarılır; SC-2 `orderBy` beyaz listesi kaldırılır; SC-3 `_DataTable`'dan `data-dt-data-mode` silinir.
- **Revizyon 2 — DL-6 (servis):** handler testleri mevcut desene ek (`Contracting/ContractingBackendTests.cs`); gerçek ana makine + gerçek Mongo: `submit` ucunun izin matrisi, izolasyon, türetilmiş durumun Mongo süzgecinde doğru çalışması, denetim kaydı sayımı (`central_audit_outbox`: başarıda 1, redde 0, tekrarda 0); sözleşme fark testi. Sabotaj (iş paketi S1…S8, S14, S15): S1 `SubmitContractHandler` durum denetimini atlar → `Active` sözleşmede 409 testi; S2 `submit` ucundan `[HasPermission]` silinir → 403 testi; S3 türetme fonksiyonu hep saklanan durumu döner → `Expired` okuma ve liste testleri; S4 türetmede "büyük" yerine "büyük ya da eşit" kullanılır → "`EffectiveTo` = bugün → `Active`" testi; S5 liste süzgeci saklanan durumu kullanır → "`status=Active` süresi dolanı döndürmez" testi; S6 `TerminateContractHandler` saklanan durumu kullanır → `Expired` sonlandırma 409 testi; S7 `CreateContractHandler`'a sabit para birimi geri konur → boş para birimi 422 testi + kaynak ölçüm testi; S8 `UpdateContractHandler`'da aynı → güncelleme 422 testi; S14 komuttan `ICentralAuditDeclaration` ya da enlist çağrısı silinir → denetim testi / `AuditTrailStandardTests`; S15 depo süzgecinden `LegalEntityId` (ayrı koşuda `TenantId`) çıkarılır → izolasyon testleri. CT eki (sahip kararı R-5): S17 `CreateContractCommand`, `UpdateContractCommand`, `ActivateContractCommand` ya da `TerminateContractCommand`'dan birinin `ICentralAuditDeclaration` işareti ya da enlist çağrısı silinir → o komutun denetim kaydı sayımı testi / `AuditTrailStandardTests` (dört komut için ayrı ayrı: başarıda 1, redde 0, tekrarda 0).
- **Revizyon 2 — DL-7 (Web):** `frontend/Diten.Web.Tests/Procurement/**` + vitest (BL-586: "İncelemeye gönder" `chord` — iş paketi Bölüm 7). Sabotaj: S16 Details'te düğmenin izin koşulu silinir → Web testi; para birimi alanının zorunlu işareti silinir → form testi.
- **Revizyon 2 — sabotaj kanıtı:** her sabotaj için bozuk hâlde kırmızı test adı + geri alınmış hâlde yeşil, çıktısıyla; sonunda `git status` temiz. Komutlar ve Mongo kuralı (`DITEN_TEST_MONGOD`; 27017 kullanılmaz; aynı anda ikinci Procurement suite koşusu yok): `WP-PROC-COMMON-01` Bölüm 8, `WP-0144-0145-STATES-01` Bölüm 8.

## 18. Ready-for-dev Checklist
- [ ] Golden Reference Compact okundu
- [ ] Frontmatter tam (service/shell/golden_reference/entity_base)
- [ ] Layout & Shell Contract Razor Layout açık
- [ ] Backend/Frontend file convention golden reference ile birebir
- [ ] Validation her field için yazılı
- [ ] Failure Path ≥4 senaryo (duplicate/missing/unauthorized/state-conflict) + unknown-reference + cross-tenant
- [ ] Authorization permission listesi + policy + actor
- [ ] Gateway routing kararı (integration-agent task)
- [ ] Acceptance test edilebilir + consume-don't-own (supplier 0140 / award 0145) fail-closed posture
- [ ] Test expectations build/verifier/RESX/smoke/contract-mock kapsıyor
- [x] DCP-010 approved + bu pack ready-for-dev onayı (Ali, 2026-09-17; kod kapısı AÇIK)
- [ ] **Revizyon 2:** CT-APR-02 bağımsız incelemesi (yazardan ayrı oturum) + CT-APR-01 onay satırı (Ali, `GMG-ERP`; HIGH; yazan ≠ onaylayan) main'de ve `scripts/pack_approval.py check` bu sürümün sha256'sı için "onaylı" — bundan önce DL-2…DL-7 kodu ve sözleşme dosyası başlamaz
- [ ] **Revizyon 2:** `data_mode: server` + `screens` künyede; `## 21. Audited Events`, `## Teslim dilimleri` ve `## Revizyon geçmişi` yazılı
- [ ] **Revizyon 2:** yeni adlar CT kararıyla (2026-11-30) yazıldı ve bu revizyonun onay satırıyla yürürlüğe girer — komut `SubmitContract`, dosya `ContractEffectiveStatus.cs`, sözleşme sürümü 1.2.0
- [ ] **Revizyon 2 (DL-2 kapısı):** MOD-0140'ın red kuralı revizyonunun (kod adı `SUPPLIER_NOT_TRANSACTABLE`) onay satırı main'de
- [ ] **Revizyon 2 (DL-7 kapısı):** `ContractingManifestProvider.cs` `origin/main`'de

## 19. Implementation Notes
DCP-010 §8 sırasında **son dikey dilim** (0140→0145→0141→0142→0143→0144). OD-4 gereği Contracting MVP-2 içinde mi yoksa **fast-follow** mu Ali onayında netleşir (şu an DCP üyesi, sıra sonuncu). Servis zaten 0140 ile scaffold edilmiş olacağından bu pack yeni servis doğurmaz; yalnız `Features/Contract` + `Features/Clause` eklenir (JWT + Mongo V3 GUID + TenantId+LE izolasyonu + port 5065 + gateway route integration-agent task). CONTRACTING contract `x-status: REVIEW` — freeze owner+consumer review sonrası. Approval MOD-0023 üzerinden; `workflowInstanceId` activate'te doldurulur.

**ASSUMPTION satırları (contract boşlukları — additive-safe, contract-bozan değil):**
- **ASSUMPTION-0144-01:** `contracting.openapi.yaml` yalnız `POST/GET /`, `GET /{id}`, `POST /{id}/activate`, `GET/POST /clauses` tanımlar; update/soft-delete/bulk-delete endpoint'i YOK. Permission seti (`update|delete|bulk-delete`) + compact CRUD deseni gereği `PATCH /{contractId}`, soft `DELETE`, bulk-delete **additive** eklenir; owned contract'a freeze öncesi additive yansıtılır (K16, superset korunur). Uydurma veri değil — CRUD yüzeyi.
- **ASSUMPTION-0144-02:** Lifecycle enum beş durum verir (Draft/InReview/Active/Expired/Terminated) ama endpoint yalnız `activate` (→Active). Geçiş tetikleri: `InReview` = onaya gönderme (update/submit), `Active` = activate, `Expired` = `EffectiveTo` geçince türetilen/scheduled durum, `Terminated` = additive terminate aksiyonu (`procurement.contracts.update` altında). Additive-safe modellenir.
- **ASSUMPTION-0144-03:** Clause library `GET/POST` (read|create) — update/delete YOK. Clause **immutable** kabul edilir (düzeltme = yeni clause/versiyon); permission seti bununla tutarlı (clause delete yok).
- **ASSUMPTION-0144-04:** `currency` contract'ta nullable; AD-6 gereği boş bırakılırsa server LE base currency ile doldurur (kullanıcı uydurması değil).
- **ASSUMPTION-0144-05:** `workflowInstanceId` (contract'ta nullable) MOD-0023 approval instance'ına bağlanır; activate approval trail'i başlatır/ilişkilendirir.

**2026-11-30 — Revizyon 2: ortak dar revizyon + eksik durumlar ve para birimi (WP-PROC-COMMON-01, WP-0144-0145-STATES-01).**
- Girdi ve süreç: başlıktaki Revizyon 2 ve onay notu. Yazar CT (`bestepullukcu-alt`); onaylayan Ali (`GMG-ERP`); bu kayıtla onay / inceleme satırı yazılmadı. Kimlik ön kontrolü: `verify_module_id.py . --check-id MOD-0144 --name "Contracting & Clause Library"` → `OK … proven against Blueprint/registry` (2026-11-30). Yerinde tamamlamadan sonra aynı ön kontrol ve `scripts/pack_readiness.py … --base origin/main` yeniden koşuldu (2026-11-30): kimlik `OK`, hazırlık 0 ENGEL / 0 ÖNEMLİ. Yeni MOD kimliği açılmadı.
- Karar atfı: **P-4** (MOD-0144 / MOD-0145 eksik durum geçişleri şimdi yazılır) — yukarıdaki OD-4 sorusunu ("Contracting MVP-2 içinde mi") bu iş için "içinde" olarak kapatır; **M-4** (sözleşmede para birimi boşsa şimdi reddedilir; MDM bağlantısı gelince MDM'den okunur) — Beste, 2026-11-30. Yerinde tamamlama: **R-5** (davranışı değişen mevcut komut denetime bağlanır; bilinen borç yalnız küçülür) ve **R-6** (ürün seçiciler için ikinci revizyon kabul) — Beste, 2026-11-30 (`ct-owner-decisions-2026-11-30-05.md` §2).
- ASSUMPTION-0144-02'nin yeni okuması: `InReview` = `SubmitContract` (ayrı uç, `procurement.contracts.update` altında); `Expired` = okuma anında türetilir (varsayımın izin verdiği iki yoldan "türetilen" seçildi; zamanlanmış iş yok). ASSUMPTION-0144-04 **kalkar**: sunucu boş para birimini doldurmaz, reddeder (M-4).
- Ölçüm (`origin/main` `2cea20b67`): `InReview` ve `Expired` durumlarını yazan ya da türeten kod yoktur (`InReview` yalnız okunur — `ActivateContractHandler.cs:41`); sabit değer üç yerdedir (`ContractModels.cs:16` `DefaultCurrency = "USD"`, `CreateContractHandler.cs:103`, `UpdateContractHandler.cs:93`) ve bir test onu sabitler (`ContractingBackendTests.cs:230`); Procurement'ta taban para birimi kaynağı yoktur.
- CT'nin iş paketi taslağına ekledikleri — **CT kararı 2026-11-30** (kurallar önerildiği gibi kalır): `submit` hata önceliği 403 → 404 → 409 → 422 (§8); türetmenin yalnız saklanan durumu `Active` olan kayda uygulanması; "Düzenle" eyleminin yalnız `Draft` sözleşmede çizilmesi (M-3'ün bu ekrana uygulanışı); defter dosyasının Repo Scope'a eklenmesi (audit-ledger notu).
- Sözleşme: `contracting.openapi.yaml` 1.1.0 (FROZEN) → **1.2.0 (CT kararı 2026-11-30), yalnız eklemeli**: `submitContract` işlemi; `Expired` türetme notu ve para birimi kuralı (açıklama; `ContractUpsert.currency` şemada isteğe bağlı kalır — 422 mevcut yanıttır); `createContract` 422 açıklamasına `SUPPLIER_NOT_TRANSACTABLE` notu. DL-5'in liste parametreleri 1.2.0 içinde **değildir**: DL-5 ile ayrı eklemeli sürümdür, numarası o dilimde yazılır (CT kararı 2026-11-30). Davranış etkisi: boş para birimiyle bugün başarılı olan istek 422 döner — oluşturma ucunu çağıran yalnız Diten.Web olarak ölçülmüştür (MOD-0140 §19); güncelleme ucunun çağıranları DL-6 başında ölçülür.
- `data_mode: server` gerekçesi: sözleşme kiracının sınırsız ekleyebildiği varlıktır (`module-pack-standard.md` §3 "Veri modeli kararı"). Bugünkü durum (ölçüm): liste istemci tablosudur, liste işleyicisi 50'lik imleçli sayfa döner (`ListContractsHandler.cs:13`), `index.js` imleci okumaz — kod okumasına göre 51. kayıttan sonrası listede görünmez (canlı turda doğrulanır). `screens` satırı, doğrulayıcının paketi ekran klasör adıyla (`Contracts`) bulması içindir: paket adı klasör adına eşit değildir (`verify_datatable_page.py` `find_pack_data_mode`).
- Ara durum: `data_mode` künyeye yazıldığı için DL-5 bitene kadar doğrulayıcı sunucu modu denetimlerini de kırmızı verir (sayfa bugün istemci modunda ve beyansız). Bu beklenen ara durumdur; DL-5 kapatır.
- Bilinen sapma — ortak dosya (M-3): doğrulayıcının `personalizationClient` kiracı başlığı satırı `frontend/Diten.Web/wwwroot/assets/js/personalization-client.js` dosyasından gelir ve referans ekranın kendisinde de çıkar (`WP-PROC-COMMON-01` Bölüm 4.3). Bu paket onu kapatmaz; modülün test kaydına "bilinen sapma (ortak dosya)" yazılır.
- Web rotası (CT kararı 2026-11-30): §3 ve §9 koda göre düzeltildi — koddaki Web denetleyicisi `[Route("Contracts")]` taşır (ölçüm: `origin/main` `2cea20b67` ve HEAD) ve hat dalındaki manifest bu rotayı kaydeder; "bilinen sapma" kaydı kaldırıldı. Liste betiği bugün doğrudan-Gateway profilindedir (`window.API.procurement`); DL-5 bu profili değiştirmez (proxy profiline geçiş ayrı karardır — `WP-PROC-COMMON-01` Soru 3).
- `SUPPLIER_NOT_TRANSACTABLE`: ad M-1'in düzeltilmiş hâlidir (`ct-owner-decisions-2026-11-30-04.md` §3: ilk önerilen ad başka bir servisin kuralında kullanıldığı için değişti; bu pakette yalnız bu ad geçer). Kodu `CreateContractHandler`'a koyan iş MOD-0140 DL-6'dır.
- Plan hizalaması: modülün plan satırı CT'ye verilmedi (plan dosyası depoda değildir); dilim tablosunda `plan kimliği yok` / `plan satırı yok` yazıldı, değer uydurulmadı.
- Ölçülmeyenler (kısmi inceleme): build ve test koşulmadı; canlı tur yapılmadı; `index.js` silme / toplu silme hata yolları, madde kütüphanesi paneli ve depo sınıflarının Mongo süzgeçleri satır satır okunmadı; sözleşme deposunun Mongo işlemi (transaction) desteği ölçülmedi — DL-6 başında ölçülür (denetim kaydı işlem ister; R-5 ile beş komut aynı işlem desteğine dayanır).
- Yerinde tamamlama (2026-11-30; yeni revizyon numarası açılmadı): Revizyon 2 incelenmeden önce yazarın açık soruları kapatıldı. Sahip kararı R-5: `CreateContract`, `UpdateContract`, `ActivateContract` ve `TerminateContract` DL-6'da işaretlenir (§21). CT kararları (2026-11-30): yeni adlar ve kurallar önerildiği gibi kalır; sözleşme 1.1.0 → 1.2.0, liste parametreleri DL-5 ile ayrı sürüm; ekran rotası koda göre düzeltilir; imleçli ikinci liste (madde kütüphanesi) DL-5 dışındadır ve dilim başında ölçülür; dilim numaralaması olduğu gibi kalır; denetim kategorisi `MasterData` (MOD-0140 emsali); künye `owner` / `branch` değişmez; BL-501 "reddedilen deneme kaydedilmez" bilinen boşluk olarak kalır (§21). R-1…R-4 bu paketi değiştirmez: yeni izin yoktur (R-1); R-2 ve R-3 MOD-0141'in kurallarıdır; R-4'ün sözleşmedeki karşılığı bu paketin M-4 kuralıdır (boş para birimi reddi) ve aynı kalır.

## 20. Follow-up Items
- CONTRACTING contract freeze (owner+consumer review) → `x-status: FROZEN`; update/delete/bulk-delete + terminate additive yansıması.
- Contract clause AI-extraction (DCP-010 §19 future) → follow-up.
- Sözleşme yenileme/hatırlatma (renewal/expiry notification via MOD-0027) → follow-up.
- Contract raporlama/analitik tüketici seam'i (MVP-6 olası) → follow-up.
- **Revizyon 2 — para biriminin MDM'den okunması (takip; M-4).** Procurement → MDM bağlantısı gelince (MOD-0140 DL-4 ile aynı bağlantı) boş para birimi şirketin taban para birimiyle doldurulur ve "currency = LE base currency" eşitliği denetlenir; ayrı revizyon (yeni bağımlılık, MDM erişilemezse davranış, izin). Tarih: TBD.
- **Revizyon 2 — bilinen sınırlar (bu revizyon yazmaz):** `InReview → Draft` geri çekme; şirketin saat dilimiyle süre sonu; eski "USD" kayıtlarının ayrıştırılması; sözleşme güncellemesinde istemciden sürüm (`If-Match`) alınmaması — bugünkü `PATCH` sürümü aynı istekte okuyup yazar (`ContractsController.cs:125-140`); etkinleştirmedeki sahte `WF-` kimliği ve gerçek MOD-0023 bağı (gap planı O-3).
- **Revizyon 2 — açık: sözleşme etkinleştirmedeki sahte `WF-` kimliği.** `ActivateContractHandler` de `"WF-" + Guid` üretir (`ActivateContractHandler.cs:64`; gap planı O-3). Sahip kararı R-3 yalnız sipariş onayını (MOD-0141) kapsar; etkinleştirmedeki aynı davranış için karar yoktur. `ActivateContract` DL-6'da denetime bağlanırken bu davranış **değişmez**; kaldırılması ayrı karar ister.
- **Revizyon 2 — bağlı işler:** sonradan kapanan tedarikçinin sözleşmesinin etkinleştirilmesi açık karardır (MOD-0140 §20). Ürün seçiciler (`WP-PROC-PM-01`) bugün bu ekrana dokunmaz (Contracts formunda ürün alanı yok — o iş paketinin O-4 ölçümü); dokunursa bu pakete **ikinci revizyon** kabul edilir (sahip kararı R-6).

## 21. Audited Events

Kural: `.antigravity/rules/audit-trail-standard.md` (AUD-001), `module-pack-standard.md` Bölüm 10.1. Servisin denetim altyapısı (ölçüm, `origin/main` `2cea20b67`): `tests/architecture/audit-ledger/Diten.ProcurementService.md` `## İzler` tablosunda kabul edilmiş iz `procurement-merkezi-iletim` (yol `b`, BL-501 ortak iletici `Diten.BuildingBlocks.CentralAudit`; `AddCentralAudit<ProcurementCentralAuditScope>(…, RequireEnlistment = true)` — MOD-0140 DL-3). Yeni komut ve davranışı değişen dört mevcut komut `ICentralAuditDeclaration` taşır; kayıt, iş verisini yazan deponun Mongo işleminde `CentralAuditTransaction.EnlistAsync` ile yazılır — iş verisiyle birlikte işlenir ya da hiç işlenmez. Başarısız komut ve yazmadan biten tekrar kayıt bırakmaz. Kategori `MasterData` (Platform `AuditCategory`'de satın alma değeri yoktur — ölçüm `AuditEnums.cs`; servisin tedarikçi komutları, Inventory ve SupplyChain ile aynı seçim; **CT kararı 2026-11-30**, MOD-0140 emsali), kaynak modül `procurement-contracts` (hat dalındaki manifestin `ModuleCode` değeri). Olay adı = Platform `AuditOperation` adı · nesne türü (MOD-0140 §21 kalıbı). Aktör: çağıran kullanıcı (`ActorType = TenantUser`, `ActorId` = token `sub`), `CompanyId` = çözülmüş şirket. BL-501 kaydı bugün değişen alan taşımaz: alan sütunu **bilgidir, kayda girmez**; değerler hiçbir koşulda yazılmaz.

| Komut | Olay adı | Nesne (tür) | Yol | Değişen alanlar (bilgi; kayda girmez) | İstisna sınıfı + gerekçe / durum |
|---|---|---|---|---|---|
| SubmitContractCommand (yeni) | `LifecycleTransition` · `Contract` (okunur ad: contract-submitted) | Contract (Id) | b — DL-6 | `Status` | — |
| CreateContractCommand (mevcut; para birimi kuralı DL-6 ile değişir) | `Create` · `Contract` (okunur ad: contract-created) | Contract (Id) | b — DL-6 (sahip kararı R-5) | — (yeni kayıt) | — (bugün işaretsiz, defterde "Bilinen borç"; DL-6 ile işaretlenir ve satırı defterden çıkar) |
| UpdateContractCommand (mevcut; para birimi kuralı DL-6 ile değişir) | `Update` · `Contract` (okunur ad: contract-updated) | Contract (Id) | b — DL-6 (sahip kararı R-5) | güncellenen sözleşme alanları (alan listesi DL-6 başında koddan ölçülür) | — (bugün işaretsiz, "Bilinen borç"; DL-6 ile işaretlenir ve satırı defterden çıkar) |
| ActivateContractCommand (mevcut; tarih kuralı DL-6 ile değişir) | `LifecycleTransition` · `Contract` (okunur ad: contract-activated) | Contract (Id) | b — DL-6 (sahip kararı R-5) | `Status` | — (bugün işaretsiz, "Bilinen borç"; DL-6 ile işaretlenir ve satırı defterden çıkar) |
| TerminateContractCommand (mevcut; `Expired` kapısı DL-6 ile değişir) | `LifecycleTransition` · `Contract` (okunur ad: contract-terminated) | Contract (Id) | b — DL-6 (sahip kararı R-5) | `Status` | — (bugün işaretsiz, "Bilinen borç"; DL-6 ile işaretlenir ve satırı defterden çıkar) |
| DeleteContractCommand (mevcut) | hedef: `Delete` · `Contract` | Contract | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| BulkDeleteContractCommand (mevcut) | hedef: `Delete` · `Contract` | Contract | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |
| CreateClauseCommand (mevcut) | hedef: `Create` · `Clause` | Clause | b (hedef) | — | — (istisna değil, borç): işaretsiz, "Bilinen borç" |

- `SubmitContractCommand` ilk gününden işaretlidir ve borca girmez; "Bilinen borç" listesine satır eklenmez (defter kuralı; mimari testi zorlar).
- `Expired` türetmedir: yazma yok, komut yok, denetim olayı yok. Süre sonu merkezi günlükte görünmez; kaynağı sözleşmenin `EffectiveTo` alanıdır.
- **Davranışı değişen mevcut komutlar (sahip kararı R-5: dokunulan komut denetlenir; bilinen borç yalnız küçülür).** DL-6 dört mevcut komutun kuralını değiştirir (tabloda işaretli); dördü aynı dilimde işaretlenir, satırları defterin "Bilinen borç" listesinden çıkar ve **denetim defteri borç sabiti küçülür**: `AuditTrailStandardTests.cs` içindeki `["Diten.ProcurementService"]` `Debt` değeri aynı değişiklikte dört azalır (ölçüm: `origin/main` `2cea20b67`'de sabit 31, defterde 31 satır; başka dilimler de aynı sayıyı düşürdüğü için o günkü değerden dört eksilir). Dilim büyür: sözleşme deposunun işlem desteği beş komut için gerekir (§19).
- Kalan üç mevcut komutun (`DeleteContract`, `BulkDeleteContract`, `CreateClause`) borcunu kapatan dilim bu revizyonda yoktur (gap planı O-7); kabul kaydında adıyla yazılır.
- K2 sınıfı (`audit-trail-standard.md` §4.3): bu komut kimlik, yetki, kiracı durumu, GxP kaydı ya da KVKK özel nitelikli veri değiştirmez; kayıt yine de işlem içinde yazıldığı için "kayıt ile veri birlikte" koşulu sağlanır.
- Kayda yazılmayan: sözleşme başlığı, madde metinleri, sapma metni, kanıt referansları ve para birimi değeri — değerler yazılmaz; alan adları da bugün kayda girmez.
- Reddedilen deneme (403, 404, 409, 422) merkezi günlüğe kayıt bırakmaz: BL-501 iletici yalnız başarılı komutu yazar. AUD-001 §3'ün "reddedilen komut da kaydedilir" cümlesi bu yolda bugün karşılanmaz — bilinen boşluk olarak kalır (CT kararı 2026-11-30); bu paketin kapatacağı iş değildir.
- Okuma denetimi (AUD-001 §7): bu revizyon hassas kayıt okuma yüzeyi eklemez.

## Revizyon geçmişi

| Revizyon | Tarih | Değişiklik | Yazar | Onay |
|---|---|---|---|---|
| 1 | 2026-09-16 … 2026-09-17 | İlk sürüm: paket (`f3bfe1e02`), `ready-for-dev` (`fc9a8a099`), port 5062 → 5065 (`de174eb97`). LF sha256 `8ac14632…` | Cihan (commit yazarı) | Ali, 2026-09-17 (pakette yazılı: "Status guard"); onay ölçümü `WP-PROC-COMMON-01` künyesinde: "kural başlangıcından beri değişmedi, eski onay geçerli" (2026-11-30) |
| 2 | 2026-11-30 | Ortak dar revizyon (`WP-PROC-COMMON-01`) + eksik durumlar ve para birimi (`WP-0144-0145-STATES-01`): `data_mode` + `screens`; Repo Scope ek yolları; UAS-001 kapıları; hata kodu çevirisi (7 dil) + `SUPPLIER_NOT_TRANSACTABLE` tüketimi; gerçek ana makine testleri; liste sunucu modu (M-3); yeni komut `SubmitContract` ve `submit` ucu (`InReview`); `Expired` türetme; boş para birimi reddi (M-4; "USD" varsayımı kalkar); `## 21. Audited Events`; `## Teslim dilimleri`. **Yerinde tamamlama (2026-11-30, incelemeden önce):** sahip kararları R-5, R-6 ve CT kararları işlendi — davranışı değişen dört komutun (`Create` / `Update` / `Activate` / `TerminateContract`) denetimi, hata önceliği 403 → 404 → 409 → 422, ekran rotasının koda göre düzeltilmesi, madde kütüphanesi listesinin DL-5 dışında kalması | CT (`bestepullukcu-alt`) | **Onaylanmadı** — onaylayan Ali (`GMG-ERP`); CT-APR-02 incelemesi ve CT-APR-01 onay satırı bekliyor |

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek (teslim edilmiş ilk sürüm kapsamı): sözleşme oluşturma / güncelleme / etkinleştirme / sonlandırma / silme ve madde kütüphanesi komutları ve sorguları + Contracts ekranı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Hata kodu çevirisi (7 dil) + SUPPLIER_NOT_TRANSACTABLE (422) tüketimi: ham kod gösterilmez | Repo Scope, Runtime Constraints, Frontend File Contract, Failure Path to Verify, Acceptance Criteria, Test Expectations | E3 | plan kimliği yok | plan satırı yok |
| DL-3 | UAS-001 yetki kapıları (Create / Edit / Details, düğmeler, yönlendirme yok) + kaydetmeyecek "Düzenle" eyleminin gizlenmesi | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Gerçek ana makine testleri: izin matrisi 403, kiracı ve şirket izolasyonu 404, soft delete — gerçek Mongo | Repo Scope, Failure Path to Verify, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | Liste ekranının sunucu moduna taşınması — ortak düzeltmenin son dilimi (M-3) + sözleşmeye eklemeli liste parametreleri | Repo Scope, Runtime Constraints, Frontend File Contract, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-6 | Eksik durumlar ve para birimi — servis: SubmitContract (InReview), Expired türetme, boş para birimi reddi, sözleşmeye eklemeli sürüm, yeni komutun ve davranışı değişen dört mevcut komutun denetimi (R-5) | Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-7 | Web + manifest (7 dil): Details sayfasında İncelemeye gönder, formda zorunlu para birimi, süzgeçte InReview ve Expired, manifestte SUBMIT | Repo Scope, Frontend File Contract, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

- İş paketi eşlemesi (numaralar farklıdır): `WP-PROC-COMMON-01` DL-1 (Parça B) = bu paketin DL-2'si; DL-2 (Parça A) = DL-3; DL-3 (Parça D) = DL-4; DL-4 (Parça C) = DL-5. `WP-0144-0145-STATES-01` DL-1 = bu paketin DL-6'sı; DL-3'ün Contracts kısmı = DL-7 (aynı iş paketi diliminin Sourcing kısmı MOD-0145 DL-7'dir).
- DL-1 notu: 2026-09'da onaylanan kapsamdır ve kodu yazılmıştır; kabul kaydı yoktur (gap planı Bölüm 2: "Bekler" — `InReview` / `Expired` eksikti; DL-6 bu eksiği kapatır). Çekirdeğin denetim parçası bugün borçtur (§21).
- DL-2 notu: ek başlama kapısı — MOD-0140'ın red kuralı revizyonunun onay satırı main'de (kod adı onunla kesinleşir).
- DL-6 notu: `CreateContractHandler.cs` `WP-0140-DL6` ile ortak dosyadır; iki iş aynı anda dallanmaz (sıra CT'de). DL-5 ile DL-6 hangi sırayla birleşirse birleşsin `status` süzgeci türetilmiş durumu kullanır (§16).
- DL-7 notu: DL-6 birleşmeden başlamaz; manifest dosyası `origin/main`'de olmalıdır.
- DL-2…DL-7 notu: Revizyon 2'nin onay satırı main'de olmadan başlamaz. Dilim numarası sıra değildir; sıra iş paketlerindedir (MVP-2 sırası: ortak düzeltmeler madde 3, eksik durumlar madde 5). DL-5 ortak düzeltmenin son dilimidir (M-3): öteki dilimler onu beklemez. Dilim numaralaması olduğu gibi kalır; M-3 okuması (sunucu modu DL-5 = ortak düzeltmenin son dilimi) bu şekilde teyit edildi (CT kararı 2026-11-30).
- Her dilim `origin/main`'den ayrı kısa dal ve ayrı PR'dır (P-5); push öncesi `origin/main` birleştirilir ve ölçüm yenilenir.
- Kanıt seviyeleri: DL-2 ekranda görünen metindir (E3 + canlı tur T-2, T-7); öteki dilimler izin, kiracı, kalıcı veri ya da durum geçişi yüzeyine dokunur (E4).
- Plan sütunları: plan satırı CT'ye verilmedi; değer uydurulmadı (§19).
