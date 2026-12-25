---
id: MOD-0189
name: MRP & Replenishment
domain: supply-chain-execution
service: Diten.PlanningService
service_port: 5068
shell: tenant
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r4 (2026-11-30) — r3 bağımsız incelemesinin bulguları F-1…F-6 (docs/records/reviews/MOD-0189/2026-11-30-2cdf4778.md, KOŞULLU) ve sahip kararları D-1, D-2 (docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md §2; Beste) işlendi: F-1 kalıcı run okuma uçları DL-2'de (liste ve ayrıntı, mrp.runs.read; §14, §15, AC-BR16); F-2 üç ret nedeni 422 ve Completed run iptali 409 RUN_STATE_CONFLICT (§12, §13, AC-BR17; üç yeni kod adı CT önerisi); F-3 ortak kanıt bölüşümü, DL-2 başlama koşulu MOD-0188 DL-3 seam kanıtları (Teslim dilimleri, §17, §18, AC-BR18); F-4 runVersion ilk değeri 1, RunCreated 0 → 1 (§4, AC-BR05; CT önerisi); F-5 sistem aktörü ret vakası (AC-BR09); F-6 sıra cümlesi düzeltildi, onay satırı kod yetkisini DL-2 ile sınırlar (Teslim dilimleri). Bağlı koşu sözleşmesi 1.0.0 FROZEN değişmedi. r3 (2026-11-30, commit 94735a81e, LF sha256 2cdf4778…) — Demand v2 sahip kararları Q-1…Q-4 ve A-5; taslak kaldı, bağımsız incelemesi KOŞULLU, onay satırı almadı; r4 onun yerine geçer. r2 (2026-11-25, commit 103c6b2fe, LF sha256 923d5fc8…) — bound-run 1.0.0 uyumu; taslak kaldı, onay satırı almadı. r1 (HEAD d4377ac56 içindeki metin, LF sha256 0551b33a…) — Ali onaylı dar dilim ve PR #160 takip dilimi (§18)."
status_note: "ready-for-dev yalnız DL-1 içindir (r1 kapsamı: §18 dar dilim ve PR #160 takip dilimi). r2 / r3 / r4 eklemeleri (DL-2, DL-3, DL-4) taslaktır: r4'ün bağımsız incelemesi (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01, onaylayıcı Beste) yok; DL-2…DL-4 için kod izni yok. Onay satırı geldiğinde kod yetkisi yalnız DL-2'yi açar; DL-3 ve DL-4 kabul ölçütleri yazılana kadar kapalı kalır."
owner: supply-chain-execution / control-tower (human owner TBD)
branch: feature/sce/mod-0189-mrp-core
started: TBD
target: TBD
---

# MOD-0189 — MRP & Replenishment

> DCP-002 kimlik kontrolü Blueprint 8.1 `Blueprint_Data` ve registry'de `MOD-0189 / MRP & Replenishment` için geçti. `ready-for-dev` §18'deki izole dilimi ve PR #160 icin onayli canli MDM/Published Demand/Inventory takip dilimini kapsar; tam modul kabulunu, dis aktarimi veya Gateway/UI isini kapsamaz. MVP-4 kapsamı MOD-0188, MOD-0189 ve MOD-0191'dir; MOD-0190/0192 MVP-6'ya aittir.

> **r2 (2026-11-25, taslak):** Bağlı koşu sözleşmesi `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN (K-1…K-12) bu paketin Demand v2 tüketici sınırında alan adı, tip, durum, izin, denetim ve sayfa kaynağıdır. Sözleşme kod izni değildir; Demand v2 üretici API'si (`2.0.0-draft.1`) DRAFT kalır. r2 maddeleri bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) olmadan kod kapısı açmaz.

> **r3 (2026-11-30, taslak):** Sahip kararları `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` madde 1 (Beste; Q-1…Q-4 ve A-5; sorular ve gerekçeler `docs/records/decisions/2026-11/demand-v2-open-questions-plain-2026-11-27.md`) bu pakete işlendi. r2'nin açık soruları kapandı; dilim adları DL-1…DL-4 oldu (aşağıdaki tablo). Bağlı koşu sözleşmesi 1.0.0 FROZEN değişmedi. Bu revizyon kod izni değildir: bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01) olmadan DL-2…DL-4 açılmaz.

> **r4 (2026-11-30, taslak):** r3'ün bağımsız incelemesi KOŞULLU sonuçlandı (`docs/records/reviews/MOD-0189/2026-11-30-2cdf4778.md`, F-1…F-6). Bu revizyon altı bulguyu kapatır ve sahip kararları D-1, D-2'yi işler (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §2, Beste). Kapanış tablosu §20 r4'tedir. Bağlı koşu sözleşmesi 1.0.0 FROZEN değişmedi. Bu revizyon kod izni değildir: r4'ün kendi bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01) gerekir; onay satırı kod yetkisini yalnız DL-2 için açar.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Çekirdek — bugün main'de olan r1 kapsamı: izole netting, tarihli / sürümlü lead time komutları ve işlem-içi denetim (dar dilim) ile PR #160 takip dilimi (gerçek JWT izinleri, MDM aktif şirket, Published Demand ve Inventory okuması) | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Ready-for-dev Checklist, Implementation Notes, Follow-up Items, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Bağlı koşu (bound-run 1.0.0) kodu: kalıcı run + bağ + işlem-içi denetim, `runState` geçişleri ve `runVersion`, idempotency, hata kodları, `mrp.runs.create` / `mrp.runs.cancel`, kalıcı run okuma uçları (liste ve ayrıntı, `mrp.runs.read`; r4), servis içi tarihsel okuma (eski öneri adı DL-R1) | Entity Fields, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Ready-for-dev Checklist, Follow-up Items, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | MRP izleme ekranı (MRP Monitor): run listesi ve ayrıntısı, run başlatma ve gerekçeli iptal (eski öneri adı DL-E1) | Layout & Shell Contract, Frontend File Contract, Gateway / API Routing Decision, Ready-for-dev Checklist | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | Teslim süresi (lead time) ekranı: taslak, yeni sürüm, incelemeye gönderme, bağımsız onay / gerekçeli ret (eski öneri adı DL-E2) | Layout & Shell Contract, Frontend File Contract, Gateway / API Routing Decision, Ready-for-dev Checklist | E4 | plan kimliği yok | plan satırı yok |

Karar: Q-2 (kayıt 2026-11-30-02). `ready-for-dev` yalnız DL-1 içindir. Bölümlerin r1 metni DL-1'e, `r2` / `r3` / `r4` işaretli bağlı koşu paragrafları DL-2'ye, §9 ve §11'in ekran / Gateway kısmı DL-3 ve DL-4'e aittir. Bağımlılık, sıra, ortak kanıt ve onay sınırı aşağıdaki r4 paragraflarındadır. X-1…X-3 (§11) dilim değildir; her biri kendi sahibinin ayrı işidir. Plan sütunları: modülün plan satırı bu revizyonu yazan oturuma verilmedi (plan dosyası depoda değildir); değer uydurulmadı (§19 r3).

**r4 — bağımlılık ve sıra (inceleme F-6, F-1, F-3):** Q-2 kararı dilim numaralarını ve kapsamını verir, sıra yazmaz (kayıt 2026-11-30-02 madde 1); r3'teki "Sıra karardaki gibidir" cümlesi bu yüzden kaldırıldı. Bağımlılıklar şunlardır: DL-2 DL-1'e dayanır; DL-3 DL-2'ye dayanır (DL-3'ün kullandığı kalıcı run okuma uçları r4 ile DL-2 kapsamındadır: §14 r4, AC-BR16); DL-4 yalnız DL-1'in lead time komutlarına dayanır, DL-2'yi ve DL-3'ü beklemez. Bu bağımlılıkların zorunlu kıldığı tek sıra DL-1 → DL-2 → DL-3'tür; DL-4, DL-1'den sonra bu sıranın herhangi bir yerinde gelebilir. **Ortak kanıt bölüşümü (r4; MOD-0188 ve MOD-0189 paketlerinde aynı cümle):** MOD-0188 DL-3 üretici tarafını bağ okuyucu seam'i ile kanıtlar (PlanningService içi arayüz; DL-3'te bağı test ikizi verir, kalıcı bağ gerekmez); kalıcı bağ üzerindeki gerçek geçici Mongo `runId`–`demandRevisionId` karışması ve kapsam iptali testleri MOD-0189 DL-2'dedir; MOD-0189 DL-2, MOD-0188 DL-3 seam kanıtları yeşil olmadan başlamaz; `Superseded` içerik okuma yolu iki yarı da yeşil olmadan açılmaz (A-8). Seam kanıtları MOD-0188 AC-D30, AC-D31, AC-D34, AC-D36 ve AC-D37'dir; bu paketin yarısı AC-BR18'dir. DL-3 ve DL-4'ün kabul ölçütleri mockup brief ve form alan sayımından sonra ayrı revizyonla yazılır (§11); o zamana kadar ekran kodu açılmaz.

**r4 — onay satırı notu (inceleme F-6):** Bu sürümün onay satırı (CT-APR-01) kod yetkisini yalnız DL-2 için açar. DL-3 ve DL-4'ün bu pakette kabul ölçütü yoktur: onay satırı onlar için kod, ekran ya da Gateway izni vermez; her biri kendi kabul ölçütlerini getiren ayrı revizyon ve ayrı onay ister. Bu sınır onay satırının `note` alanına yazılır. DL-1'in `ready-for-dev` kapsamı (r1) bu onayla değişmez.

## 1. Module Summary

Ali'nin servis kararı `Diten.PlanningService` (5068); ayrı servis açılmaz. MOD-0188 PlanningService main'dedir. §18'deki onayli takip diliminde canli MDM, Published Demand ve Inventory okumalari acilir; tam modul kabulu acik kalir.

MRP, onaylı talebi stok ve doğrulanmış tedarik girdilerine karşı netleyerek açıklanabilir net ihtiyaç ve ikmal önerisi üretir. Hedef, `MRP Monitor`, istisna kuyruğu ve kanıt paketidir. İlk sürüm SKU × Warehouse × ISO haftası ve lot-for-lot hesabıdır; MOQ/koli yuvarlaması ve sipariş tetikleyicisi açık kalır.

## 2. Ownership and Boundaries

MOD-0189 `MRPRun`, `NetRequirement`, `ReplenishmentProposal` ve MRP istisnalarının SoR'udur. Satın alma siparişi, satın alma talebi ve onay akışı MOD-0141'in; stok gerçeği MOD-0173'ün; BOM kompozisyonu MOD-0193'ün; brüt talep revision'ı MOD-0188'in; safety-stock politikası MOD-0191'in SoR'udur. MOD-0189 başka modülün veritabanına doğrudan erişmez ve PO oluşturmaz. Onaylı requirement için MOD-0141'e yalnız kararlaştırılmış handoff yapar.

## 3. Owned Objects

| Nesne | Taslak sorumluluk | Açık karar |
|---|---|---|
| MRPRun | Seçilmiş dönem, girdi revision/sürüm referansları, durum, kapsam, başlatan ve kanıt. | Run yaşam döngüsü, durdurma ve tekrar anahtarı. |
| NetRequirement | SKU × Warehouse × zaman kovası için brüt ihtiyaç, uygun stok, açık tedarik, safety stock ve net sonuç izleri. | Netting sırası, birim, kovalar ve kısmi verinin anlamı. |
| ReplenishmentProposal | Net ihtiyaçtan türeyen idempotent, gerekçeli öneri; PO değil. | Lot/lead-time, onay ve MOD-0141 handoff alındısı. |
| MRPException | Eksik, çelişkili, geçersiz veya güncelliğini yitirmiş girdinin görünür kaydı. | Şiddet, çözüm ve run'a etkisi. |
| PlanningLeadTime | SKU × Warehouse için gün cinsinden tarihli ve sürümlü planlama parametresi; planlamacı hazırlar, bağımsız kişi onaylar. | Kalıcı yazma/audit yolu ve gelecekteki yetkili tedarikçi kaydına geçiş sözleşmesi. |

## 4. Entity Fields

`TenantId`, `LegalEntityId`, `IsDeleted`, `DeletedAt`, oluşturma/güncelleme izi ve teknik sürüm repo standardına göre zorunludur. İş alanları adaydır: `runId`, `planningPeriodKey`, `demandRevisionId`, `demandStateVersion`, `inventoryAsOf`, `bomVersionId`, `sourceVersion`, `skuId`, `warehouseId`, `baseUomId`, `grossQuantity`, `availableQuantity`, `openSupplyQuantity`, `safetyStockQuantity`, `netQuantity`, `proposalId`, `idempotencyKey`, `evidenceChecksum`. Lead time parametresinde `leadTimeDays`, geçerlilik aralığı, policy revision, hazırlayan, bağımsız onaylayan ve onay izi gerekir. Alan adları ve kalıcı şema ayrıca incelenir.

**r2 — bağ kaydı (bound-run 1.0.0 §2, FROZEN):** Run–talep bağının iş alanları artık aday değildir; adı ve tipi sözleşmeyle sabittir: `runId`, `tenantId`, `legalEntityId`, `planningCycleId` (UUID); `planningPeriodKey` (`yyyy-MM-dd`); `demandRevisionId` (UUID; üreticide `revisionId`); `demandStateVersion` (64 bit tamsayı; üreticide `stateVersion`); `demandContentVersion` (K-2); `demandIntegrity { definitionId, digest }` (K-1; `definitionId` ∈ `MOD0188-CANONICAL-1/SHA-256`, `MOD0188-CANONICAL-2/SHA-256`); `demandExpectedRowCount` (K-2); `skuId` ve `warehouseId` (ikisi de UUID; K-3); `baseUomId`; `boundAt`, `startedAt` (UTC, `Utc` eki yok; K-4); `boundBy`, `bindingAuditId` (UUID; ad / e-posta yok; K-5); `runState`, `runVersion`, `stopReason` (K-6); `idempotencyKey`, `requestHash` (K-11). r1 aday listesindeki `demandRevisionId`, `demandStateVersion`, `skuId`, `warehouseId`, `baseUomId` ve `idempotencyKey` bu adlarla aynıdır; `warehouseId`'nin tipi UUID olarak kesinleşti. `demandChecksum`, `boundAtUtc` ve `startedAtUtc` adları kullanılmaz. Bağ kaydı dışındaki run kanıt ve öneri alanları (`inventoryAsOf`, `leadTimeRevisionId`, `leadTimeDays`, `safetyPolicyRevisionId`, `bomVersionId`, `sourceVersion`, `evidenceChecksum`, `proposalId`) ve `NetRequirement` miktar alanları r1'deki gibi adaydır; kalıcı şemaları ayrıca incelenir. Ölçülen başlangıç (HEAD `d4377ac56`): kodda kalıcı run kaydı yoktur; `MrpPublishedDemand` (`MrpLiveSources.cs`) özeti yalnız metin olarak taşır, `definitionId` eklenmesi MOD-0189 kod dilimindedir (K-1). **r3 — Kapandı (kayıt 2026-11-30-02, Q-1):** `runVersion` ayrı bir iş alanıdır ve yalnız `runState` geçişinde tam bir artar. Teknik `Version` (iyimser kilit sayacı; PlanningService'te `services/Diten.PlanningService/src/Diten.PlanningService.Domain/Features/DemandPlanning/EntityBase.cs:10`) ayrıca kalır, durum dışı yazımlarda da artabilir ve `runVersion` yerine kullanılmaz; denetimdeki `runVersionBefore` / `runVersionAfter` teknik sayaçtan okunmaz, yoksa denetim geçişleri değil yazımları sayardı. Emsal MOD-0188'dir: `StateVersion` ≠ `Version` (`services/Diten.PlanningService/src/Diten.PlanningService.Domain/Features/DemandPlanning/DemandRevisionDraft.cs:197`). **r4 (inceleme F-4; CT önerisi, bu sürümün onayıyla kesinleşir):** Sözleşme §5'te `runVersionBefore` ve `runVersionAfter` tamsayıdır, `null` olamaz; ilk değer bu yüzden tasarıma bırakılmaz, burada yazılır. Yeni run'ın `runVersion` değeri 1'dir ve `RunCreated` denetim kaydı `runVersionBefore` = 0, `runVersionAfter` = 1 yazar. 0 yalnız "run henüz yok" anlamındadır ve hiçbir run belgesinde saklanmaz; ilk durum geçişi (ör. `Running → Suspended`) 1 → 2'dir. Böylece her denetim kaydında `runVersionAfter` = `runVersionBefore` + 1 kuralı `RunCreated` dahil tek biçimde tutar. Emsalden fark açıkça yazılır: MOD-0188 `StateVersion` 0'dan başlar (aynı dosyada başlangıç ataması yoktur, `services/Diten.PlanningService/src/Diten.PlanningService.Domain/Features/DemandPlanning/DemandRevisionDraft.cs:197`); burada ilk değer 1'dir, çünkü sözleşme §5 oluşturma kaydı için de önce / sonra tamsayısı ister. T-2 bu cümleyle kapandı (§20 r4).

## 5. Repo Scope

Bu dilimin yazma kapsamı bu pack, main'e merge edilmiş `services/Diten.PlanningService/` içindeki MOD-0189 `Features/Mrp` kodu ve testleri, PlanningService API bagimlilik/izin/manifest kayitlarindaki yalniz MOD-0189 satirlari, kendi servisinin audit defterindeki MOD-0189 satirlari ve `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` icindeki yalniz MOD-0189 c-yolu izi sabitlemesidir. Servis portu 5068'dir. MOD-0188'in mevcut Published okuma tipleri degistirilmez; ayni servis icinde butunlugu dogrulanmis snapshot okumasindan yararlanilir. Gateway, UI ve merkezî contract degisiklikleri ayri sahiplik ve onay gerektirir.

## 6. Protected Paths

`AGENTS.md`, `.antigravity/**`, domain config, DCP-009, Gateway `ocelot.json`, Platform/MDM/Auth, MOD-0188/MOD-0191 servisleri, MOD-0190/0192 ve MVP-3 kodu bu pack'in yazma kapsamı dışındadır. FROZEN sözleşme dosyaları tüketici tarafından değiştirilmez.

## 7. Dependencies

| Girdi / sahip | Bugünkü sözleşme kanıtı | MRP için eksik karar veya sınır |
|---|---|---|
| Talep / MOD-0188 | PlanningService main'de; owned Demand v2 revision/status sözleşmesi DRAFT. Demand v1 FROZEN ama bu akışın girdisi değil. | Takip dilimi ayni servis icindeki butunlugu dogrulanmis guncel Published snapshot'i okur; v1'e sessiz dusus yoktur. DRAFT v2'nin dis servis tuketimi dondurulana kadar kapali; dort yetkili durum kontrolu ve `Invalidated` uzlastirmasi tam modul icin acik. |
| Stok / MOD-0173 | `inventory-bundle.openapi.yaml` v1.2.1 FROZEN, `GET /availability`; `available`, `reserved`, `byStatus`, `baseUomId`, `asOf`. | Anlık görünüm gelecekteki planlanmış giriş veya tarihsel stok yokluğu kanıtı değildir. Kova/asOf tutarlılığı ve kalite/bloke stok kuralı kararlaştırılmalı. |
| Ürün / MOD-0290 | `product-master-bundle.v1.0.openapi.yaml` FROZEN; v1.1 dosyası DRAFT. | Item/SKU ve temel UoM dönüşümü yalnız onaylı sürümden; taslak alanlara canlı bağımlılık yok. |
| Açık PO / MOD-0141 | Main ProcurementService `requisition-po.openapi.yaml` v1.1.0 FROZEN list/get PO; `poId`, `poLineId`, durum, satır miktarı ve UoM. `needBy` yalnız requisition satırında; runtime `PoLine` da teslim tarihi veya açık bakiye tutmaz. | Üreticiden sürümlü açık satır görünümü (kalan miktar, beklenen teslim tarihi, asOf) istenir. Tüketicide `PO - GRN` hesaplanmaz. Görünüm gelene kadar açık sipariş terimi uygulanmaz; her plan görünür `DEGRADED: açık siparişler hesaba katılmadı` işareti taşır. |
| Mal kabul / MOD-0142 | `grn-event.openapi.yaml` v1.0.0 FROZEN; GRN, `poId/poLineId` ve alınan miktarı taşır, stok hareketini MOD-0173'e post eder. | PO açık bakiyesinin yetkili hesabı ve çift sayımı önleyen ilişki ayrıca kararlaştırılmalı; GRN tek başına gelecekteki tedarik değildir. |
| BOM / MOD-0193 | `bom.openapi.yaml` v1.2.0 FROZEN, `current` / `explode` ve `BomVersionEffective` / `BomVersionSuperseded` olayları. | Olay yalnız kontrol işaretidir; güncel/yürürlükteki BOM ve patlatma her zaman BOM servisinden ayrıca doğrulanır. Çok seviyeli patlatma, alternatif, fire/verim, geçerlilik tarihi, döngü ve sürüm sabitleme kuralları açık. Manufacturing yolu dışında BOM zorunlu değil. |
| Safety stock / MOD-0191 | DRAFT v1.1 yürürlükteki onaylı miktar okuması; her ISO haftası başlangıcında `asOf` ile sorgulanır. | Her hafta ayrı miktar, politika revizyonu ve kayıt sürümü taşınır. Kayıtsız hafta yalnız o hafta için safety-stock DEGRADED olur; servis/yetki hatası tüm hesabı kapatır. |

## 8. Runtime Constraints

Tenant × LegalEntity ve SKU × Warehouse kapsamı sunucuda doğrulanır. Geçici şirket kuralı tenant'ın MDM'de aktif şirketidir; MDM doğrulaması fail-closed çalışır, kullanıcı-şirket pozisyon yetkisi merkezi "yetkili şirketlerim" ucu gelene kadar açık maddedir. Claim veya form tek başına kapsam kanıtı değildir. Her run girdilerinin sürüm/asOf bağını korur; eksik veya bozuk girdi sıfıra çevrilmez. Açık PO görünümü yokluğu ayrıca DEGRADED olarak kaydedilir, gerçek sıfır tedarik diye sunulmaz. Her sorgu tenant filtresi ve soft-delete kuralı taşır. Kısmi snapshot'tan güvenilir öneri üretilmez. Repo kuralları beş katman, CQRS, Mongo, Response<T> ve dört pipeline behavior için geçerlidir; servis 5068 PlanningService olarak seçilmiştir, bu canlı tüketim izni değildir.

## 9. Layout & Shell Contract

İleride tenant çalışma alanı `_LayoutTenantShell.cshtml` kullanır; yetkisiz kullanıcıya sayfa iskeleti çizilmez. Bu taslak ekran açmaz. MRP Monitor/Exception Queue/Evidence Pack için form alan sayısı ve DataTable gereksinimi ayrıca belirlenecektir; `golden_reference: none` yalnız bugün UI sözleşmesinin kararsızlığını belirtir.

## 10. Backend File Convention

Servis kararı sonrası feature klasörleri Command, Query, Handler ve Validator için ayrı tutulur. MOD-0188 veya MOD-0141 iç modelini referans almak yerine yayımlanmış HTTP/olay sözleşmelerine uygun tüketici adaptörleri kullanılır. İdempotency, sürüm ve kanıt doğrulaması katman sınırlarında test edilir. Bu bölüm dosya oluşturma izni değildir.

## 11. Frontend File Contract

UI ve Gateway ayrı onay konusudur. Frontend doğrudan servis portuna istek atmaz; rota yalnız integration-agent tarafından açılır. Yedi tenant dili (en, tr, fr, es, zh, ar, ru), erişilebilir yetkisiz yüzey ve varsa DataTable v2 profili ekran kararıyla birlikte tanımlanır.

**r2 / r3 — ekran ve Gateway dilimleri (dilim adları Q-2 ile karara bağlandı; X-1…X-3 ayrı sahiplik işidir):** Ölçüm (HEAD `d4377ac56`): MOD-0189'un HTTP uçları PlanningService'te `api/v1/mrp/calculations` (GET, `mrp.runs.read`) ve `api/v1/mrp/lead-times` (dört POST komutu) olarak vardır (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MrpCalculationController.cs:9`, `services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/LeadTimeController.cs:18`). `gateway/Diten.ApiGateway/ocelot.json` içinde `mrp` geçen rota yoktur; `frontend/Diten.Web` altında MRP görünümü, denetleyicisi ya da JS dosyası yoktur. Bu yüzden r1'in onaylı lead time komutlarını planlamacı ve bağımsız onaylayıcı bugün yalnız doğrudan API ile kullanabilir; r1 ekran açmadı (§9).

| Dilim / iş | Kapsam | Sahip | Ön koşul / bağımlılık |
|---|---|---|---|
| DL-2 (eski öneri adı DL-R1) | Bound-run kod dilimi: kalıcı run + bağ + işlem-içi denetim, `runState` geçişleri, idempotency, `mrp.runs.create` / `mrp.runs.cancel` kaydı, `mrp.runs.read` açıklaması, kalıcı run okuma uçları (liste ve ayrıntı; r4), servis içi tarihsel okuma (AC-BR01…AC-BR18) | MOD-0189 (MOD-0188 üretici tarafı: MOD-0188 DL-3) | r4 onayı (CT-APR-02, CT-APR-01); MOD-0188 DL-3 seam kanıtları yeşil (ortak kanıt bölüşümü, `Teslim dilimleri` r4); A-1…A-4 ve T-3 teknik tasarım; A-8'in MOD-0189 yarısı bu dilimdedir (AC-BR18) |
| DL-3 (eski öneri adı DL-E1) | MRP izleme ekranı (MRP Monitor): run listesi ve run ayrıntısı (bağ alanları, `runState`, `stopReason`, DEGRADED nedenleri, kanıt özeti); run başlatma (`mrp.runs.create`) ve gerekçeli iptal (`mrp.runs.cancel`) | MOD-0189 | DL-2 (kalıcı run okuma uçları r4 ile DL-2 kapsamındadır: §14 r4, AC-BR16); mockup brief; `golden_reference` / `data_mode` / `form_field_count` kararı; X-1, X-3; anlık hesap (önizleme) ucunun yeri bu dilimde yeniden değerlendirilir (Q-4) |
| DL-4 (eski öneri adı DL-E2) | Teslim süresi (lead time) ekranı: taslak, yeni sürüm, incelemeye gönderme, bağımsız onay / gerekçeli ret (r1'in onaylı dört komutu) | MOD-0189 | Mockup brief; Slim / Compact alan sayımı; bugün lead time liste / okuma ucu yok, eklenmesi ayrı karar; X-1, X-3 |
| X-1 | Gateway rotası: upstream `/api/v1/mrp` ve `/api/v1/mrp/{everything}` → downstream PlanningService (5068) aynı yollar; yöntemler `GET`, `POST`, `OPTIONS`; Bearer | integration-agent | DL-3 / DL-4 kabulü; `ocelot.json`'u yalnız integration-agent değiştirir. Bağ okuma için rota açılmaz (K-7, §15 r2) |
| X-2 | PKS-001 §4 tablosuna `mrp.*` → `Diten.PlanningService` / MOD-0189 satırı (`demand.*` → MOD-0188 için de) | `.antigravity` sahibi (kullanıcı onayı) | DL-2 kabulü; bugün §4'te iki ad alanı da yok (ölçüldü) |
| X-3 | Tenant navigasyonu, sayfa / izin manifesti ve 7 dilde nav anahtarları | integration sahibi + l10n ajanı | DL-3 / DL-4 |

Rol izin köprüsü: `create` ve `cancel` fiilleri `perm-label.js` ailelerinde ve RoleAssignments `_IndexL10n` sözlüğünde vardır (`frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js:51`, `frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js:55`, `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:167`, `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:196`); yeni fiil köprüsü gerekmez. **r3 — Kapandı (kayıt 2026-11-30-02, Q-2):** `Teslim dilimleri` tablosu eklendi (paketin başında); öneri adları dilim numarasına çevrildi: DL-R1 → DL-2, DL-E1 → DL-3, DL-E2 → DL-4; DL-1 bugünkü r1 kapsamıdır.

## 12. Validation Rules

Ali kararı: her SKU × Warehouse × ISO haftası için girdi sürüm/asOf kesiti kaydedilir. Hesap izi
`netRequirement = max(0, grossDemand + approvedSafetyStock - availableStock - openOrderQuantity)` biçimindedir.
Stok anlık görüntüsü yayımlanmış talebin ilk haftasından sonraysa MRP, görüntünün UTC tarihini
içeren ISO haftasından başlar; önceki haftalar hesaplanmaz. Görüntü tüm 52 haftalık ufkun
sonrasındaysa plan üretilmez. Talep revision kimliği ve checksum'ı değişmeden korunur.
Güvenlik stoğu yalnız MOD-0191'in onaylı politika sürümünden gelir. İlk sürüm lot-for-lot'tur;
MOQ/koli yuvarlaması yapılmaz. MOD-0141 açık satır görünümü yokken `openOrderQuantity` güvenilir
bir sıfır olarak yazılmaz: terim hesaptan çıkarılır ve her plan
`DEGRADED: açık siparişler hesaba katılmadı` işaretini taşır. Haftalık tahmini fazla stok sonraki
ISO haftasına devreder; negatif öneri üretilmez. Lead time, MOD-0189'un SKU × Warehouse için gün
cinsinden tarihli ve sürümlü planlama parametresidir; planlamacı girer, hazırlayandan bağımsız
inceleyen onaylar. Sourcing teklifindeki nullable `leadTimeDays` yetkili kaynak değildir.
İleride satın alma tarafında yetkili tedarikçi × SKU kaydı gelirse tercih sırası ayrıca onaylanır.
Kova içi tarih tahsisi ve önerinin gerçekleşmiş tedarik sayılacağı an teknik tasarımda açık tutulur.

Ali'nin haftalık safety-stock kararı: MOD-0191 v1.1 yürürlükteki onaylı miktar ucu
her ISO haftasının başlangıç tarihinde okunur. Hafta sonucu miktar, temel birim,
politika revizyonu ve kayıt sürümünü ayrı taşır; tek plan-geneli revizyon yetkili
kanıt sayılmaz. Kayıt bulunmayan hafta DEGRADED işaretlenir ve onaylı sıfır gibi
sunulmaz. Üreticiye erişilemiyorsa veya birim uyuşmuyorsa plan üretilmez. Açık PO
görünümü gelene kadar her planın açık sipariş DEGRADED nedeni ayrıca sürer.

| Alan / kanıt | Önerilen doğrulama | Açık ürün kararı |
|---|---|---|
| Tenant/LegalEntity | Sunucu kaynaklı yetkili kapsam; her girdi aynı kapsamda. | Platform sözleşmesi ve iptal testi. |
| Demand revision | Aynı `revisionId`, yetkili durum ve checksum; kısmi sayfa yok. | Dört kontrol noktası ve tarihsel bağ şeması. |
| Item/SKU/UoM/Warehouse | FROZEN üreticilerde mevcut ve aynı ölçü biriminde. | Dönüşüm, boyut ve lokasyon kapsamı. |
| Inventory/PO/BOM asOf | Run sınırında sürümlü, tekrarlanabilir kesit. | Gecikme toleransı ve MOD-0141 açık satır görünümü. |
| Miktar ve zaman | Decimal, ISO haftası, lot-for-lot, `max(0, …)` ve fazla stok devri. | Kova içi tarih tahsisi ve ileride MOQ/koli yuvarlaması. |

**r2 — Demand revision bağı (bound-run 1.0.0):** Yukarıdaki "Demand revision" satırı ve "Talep revision kimliği ve checksum'ı değişmeden korunur" cümlesi r2'de bağ kaydı alanlarıyla okunur: `demandRevisionId`, `demandStateVersion`, `demandContentVersion`, `demandIntegrity { definitionId, digest }` ve `demandExpectedRowCount`.

| Alan / kanıt (r2) | Kural | Hata davranışı |
|---|---|---|
| Kaynak durum | Bağ yalnız `Published` revizyona kurulur; `Superseded` / `Invalidated` revizyona yeni bağ yok | Ret, sıfır yazım |
| `demandIntegrity` | `definitionId` iki kanonik tanımdan biri; `digest` 64 büyük harf onaltılık; özet üreticinin kanonik tanımı ve yazdığı baytlarla doğrulanır | Uyuşmazlıkta bağ yok; bağlı run `Stopped` (`IntegrityFailed`) |
| `demandExpectedRowCount` | Tam anlık görüntü ve tarihsel sayfaların toplamı bu sayıyla tutmalı | Kısmi sayfa / kısmi hesap yok |
| `warehouseId` (K-3) | Üreticinin metin değeri sınırda UUID'ye çözülür; eşleştirme UUID değeriyle yapılır | Çözülemezse kapalı hata: bağ kurulmaz, sayfa verilmez |
| `idempotencyKey` + `requestHash` (K-11) | Tenant × LegalEntity içinde aynı anahtar + aynı özet aynı run'ı döndürür | Aynı anahtar + farklı özet: çatışma, yazım yok; alan kümesi A-4 |
| `stopReason` | Yalnız `Stopped` durumunda zorunlu: `DemandInvalidated`, `ScopeRevoked`, `IntegrityFailed`, `Cancelled` | `Cancelled` gerekçesiz reddedilir |

**r3 — hata kodları ve HTTP durumları (Kapandı, kayıt 2026-11-30-02, Q-3):** Bağlı koşu sözleşmesi davranışı sabitler, kod adını ve HTTP durumunu yazmaz; aşağıdaki tablo DL-2 run uçları için sahip kararıdır. Her satırda run, bağ, geçiş ve denetim yazımı sıfırdır.

| Durum | HTTP | Kod |
|---|---|---|
| Aynı `idempotencyKey` + farklı `requestHash` | 409 | `IDEMPOTENCY_KEY_REUSED` |
| Uç durumdan (`Stopped`, `ResultUntrusted`) geçiş isteği | 409 | `RUN_STATE_CONFLICT` |
| `Published` olmayan (`Superseded` / `Invalidated`) revizyona bağ isteği | 409 | `DEMAND_REVISION_NOT_PUBLISHED` |
| Talep durumu ya da yetki kaynağı okunamıyor | 503 | `DEMAND_STATUS_UNAVAILABLE` |
| Kapsam dışı Tenant / LegalEntity / seri ya da run | 404 | gövde boş, kod yok |
| Gerekçesiz iptal | 422 | `VALIDATION_FAILED` |

503 satırı istek anındaki sonuçtur: run kabulünde (kontrol noktası 1) durum okunamazsa run ve bağ oluşmaz. Kabul edilmiş run'da aynı kesinti HTTP yanıtı değil, `Running → Suspended` geçişidir (§13). Yetkisiz kullanıcı 403'tür (sözleşme §4); bu karar onu değiştirmez. Emsal: üretici taslağı aynı durum ailesini bildirir ve `IDEMPOTENCY_KEY_REUSED` InventoryService'te aynı anlamla kullanılır (ölçüm: sorular kaydı Q-3 gerekçesi). Anlık hesap (önizleme) ucu bugünkü yanıtlarını korur: geçersiz istek 400, kapsam dışı 404, kaynak doğrulanamıyor 503 (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MrpCalculationController.cs:22-28`). r3'ün teknik tasarıma bıraktığı üç ret nedeni ve `Completed` run'a kullanıcı iptali r4'te karara bağlandı (aşağıdaki r4 paragrafı).

**r4 — ek ret nedenleri ve `Completed` run (Kapandı, kayıt 2026-11-30-03 §2, D-1 ve D-2; inceleme F-2):** Üç ret nedeni sahip kararıyla 422'dir ve her biri kendi kodunu taşır (doğrulama hatası ailesi). Karar HTTP durumunu ve "her biri kendi koduyla" kuralını verir, kod adlarını paket revizyonuna bırakır. Aşağıdaki üç ad **CT önerisidir**: sahip kararında yazılı değildir, bu sürümün onay satırıyla kesinleşir ve onaydan önce koda yazılmaz.

| Durum | HTTP | Kod | Kaynak |
|---|---|---|---|
| Bağ anında özet (`demandIntegrity.digest`) ya da satır sayısı (`demandExpectedRowCount`) uyuşmazlığı | 422 | `DEMAND_INTEGRITY_MISMATCH` (CT önerisi) | D-1 |
| Bilinmeyen `definitionId` (iki kanonik tanımdan biri değil) | 422 | `DEMAND_INTEGRITY_DEFINITION_UNKNOWN` (CT önerisi) | D-1 |
| UUID'ye çözülemeyen `warehouseId` (K-3) | 422 | `DEMAND_WAREHOUSE_ID_INVALID` (CT önerisi) | D-1 |
| `Completed` run'a kullanıcı iptali | 409 | `RUN_STATE_CONFLICT` | D-2 |

Dört satırda da run, bağ, geçiş ve denetim yazımı sıfırdır. Üç 422 yalnız istek anındaki (kontrol noktası 1, run oluşturma) reddir: bağ kurulduktan sonra bulunan özet bozulması HTTP yanıtı değil `Stopped` (`IntegrityFailed`) geçişidir (§13 (5)); tarihsel sayfada çözülemeyen `warehouseId` o sayfanın verilmemesidir (sözleşme §2). D-2: `Completed` uç durum değildir (sözleşme §3'te `Completed → ResultUntrusted` sistem geçişi vardır), ama `Completed` durumundan kullanıcı iptaline geçiş de yoktur; istek 409 `RUN_STATE_CONFLICT` ile reddedilir, `runState`, `runVersion` ve denetim değişmez; sonuç yanlışsa yeni run açılır. r3 tablosundaki `RUN_STATE_CONFLICT` satırı bu yüzden "uç durumdan geçiş isteği ya da `Completed` run'a kullanıcı iptali" diye okunur; sözleşmenin geçiş tablosu değişmez. Ad emsali (ölçüm: origin/main `2cea20b67`): depodaki sözleşmelerde `_MISMATCH`, `_UNKNOWN` ve `_INVALID` son ekleri aynı anlam aileleri için kullanılır (`docs/analysis/contracts/`); PlanningService kaynak kodunda bugün büyük harfli hata kodu sabiti yoktur, bu adlar DL-2 ile ilk kez yazılır. T-1 bu paragrafla kapandı (§20 r4).

## 13. Failure Path to Verify

Yanlış tenant/şirket/seri için kayıt veya run görünmez; eksik işlem izni reddedilir. Yetki, Demand durumu, stok asOf veya BOM sürümü doğrulanamıyorsa run/proposal güvenilir ilan edilmez. Açık PO görünümü yoksa kullanıcıdan gizlenmeyen DEGRADED plan hesaplanır, incelenir ve öneri üretebilir; açık tedarik sıfır diye doğrulanmış sayılmaz. MOD-0141'e otomatik aktarım yasaktır. Bağımsız onaylayıcı yalnız "açık siparişler kontrol edildi" gerekçesini yazarak manuel aktarabilir; gerekçe zorunlu audit kaydında tutulur. Görünüm varken bozuk veya çelişkili bakiye sessizce DEGRADED'a düşmez, kapalı hata/istisna üretir. Aynı istek aynı girdilerle tek run/öneri etkisi üretir; aynı anahtar farklı içerikle çatışır. Audit veya zorunlu kanıt başarısızlığı yarım sonuç bırakmaz. Olay kaybında düzenli yetkili durum uzlaştırması gerekir; aralık ve kullanıcıya görünen askı durumu açık karardır.

**r2 — bağlı koşu hata yolları:** r1'in "aralık ve kullanıcıya görünen askı durumu" maddesi bound-run 1.0.0'ın A-1 (uzlaştırma sıklığı), A-2 (`Suspended` azami bekleme) ve A-3 (`ResultUntrusted` görünürlük süresi) açık noktalarına bağlanır; sayılar teknik tasarımda ölçülerek gelir, varsayılmaz (K-12). Doğrulanacak ek yollar: (1) bağ, ilk run ve denetim tek Mongo işlemidir; denetim yazılamazsa run ve bağ yoktur; (2) durum okunamazsa `Running → Suspended`; yeniden okunduğunda yalnız aynı `demandRevisionId`, uygun `demandStateVersion` ve aynı özetle `Running`; (3) `Invalidated` devam eden run'ı `Stopped` (`DemandInvalidated`), tamamlanmış run'ı `ResultUntrusted` yapar, uygulanmamış öneriler bloklanır; (4) kapsam iptali `Stopped` (`ScopeRevoked`); (5) özet bozulması `Stopped` (`IntegrityFailed`); (6) uç durumdan (`Stopped`, `ResultUntrusted`) geçiş reddedilir; (7) başka run'ın, imzası bozuk ya da 30 dakikası dolmuş cursor reddedilir; (8) `Superseded` tek başına run'ı durdurmaz; (9) UUID'ye çözülemeyen `warehouseId` kapalı hatadır. **r3 (Q-3):** bu yolların HTTP sonucu §12 r3 tablosundadır: (6) 409 `RUN_STATE_CONFLICT`; aynı anahtar + farklı içerik 409 `IDEMPOTENCY_KEY_REUSED`; `Published` olmayan revizyona bağ 409 `DEMAND_REVISION_NOT_PUBLISHED`; istek anında durum / yetki kaynağı kesintisi 503 `DEMAND_STATUS_UNAVAILABLE`; kapsam dışı boş 404; gerekçesiz iptal 422 `VALIDATION_FAILED`. **r4 (D-1, D-2; §12 r4):** run oluşturma anında özet ya da satır sayısı uyuşmazlığı 422 `DEMAND_INTEGRITY_MISMATCH`; bilinmeyen `definitionId` 422 `DEMAND_INTEGRITY_DEFINITION_UNKNOWN`; (9) run oluşturma anında çözülemeyen `warehouseId` 422 `DEMAND_WAREHOUSE_ID_INVALID` (üç ad CT önerisi); `Completed` run'a kullanıcı iptali 409 `RUN_STATE_CONFLICT`. Kalıcı run okuma uçları (§14 r4): izinsiz kullanıcı 403; başka kiracının, başka şirketin ya da silinmiş run'ın ayrıntısı boş 404; kapsam kaynağı okunamıyorsa 503 (§12 r3 tablosundaki 503 satırı); okuma hiçbir yazım yapmaz. Sistem aktörünün bağsız, seri dışı ya da başka revizyonlu okuması içerik vermez ve run'ı `Suspended` bırakır (AC-BR09 r4).

## 14. Authorization Convention

Taslak izin ayrımı: `mrp.runs.read`, `mrp.runs.create`, `mrp.proposals.read`, `mrp.proposals.approve`, `mrp.evidence.read`. Bunlar kayıtlı runtime izinleri değildir. Hazırlayan/onaylayan ayrımı, Platform aktör–LegalEntity ataması, SKU × Warehouse kapsamı ve iptal semantiği Security/CT onayı ister. MDM yalnız referans doğrular.

Ali'nin onayladığı dar lead-time komut izinleri: `mrp.lead-times.create` (ilk taslak),
`mrp.lead-times.update` (yeni sürüm), `mrp.lead-times.submit` (incelemeye gönderme) ve
`mrp.lead-times.review` (bağımsız onay veya gerekçeli ret). Her komut Tenant × aktif
LegalEntity × SKU × Warehouse kapsamında sunucuda doğrulanır; MDM referans doğrulaması
erişilemezse işlem kapalı kalır. MDM doğrulaması kullanıcının o şirkete yetkisi olduğunun
kanıtı değildir; Platform `yetkili şirketlerim` bağı merkezi ekip gelene kadar açıktır.

**r2 — izinler (bound-run 1.0.0 §4, K-8):** `mrp.runs.create` (kalıcı run + bağ oluşturma) ve `mrp.runs.cancel` (kullanıcı iptali, `stopReason` = `Cancelled`, gerekçe zorunlu) yeni anahtarlardır; runtime kaydı DL-2 kod dilimindedir (§11). Yukarıdaki "Bunlar kayıtlı runtime izinleri değildir" cümlesi `mrp.runs.read` için ölçümle düzeltilir: anahtar bugün kayıtlıdır (`services/Diten.PlanningService/src/Diten.PlanningService.Api/ModuleRegistration/MrpManifestProvider.cs:24`, `services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/DemandPlanningServiceCollectionExtensions.cs:36`) ve anlık hesap ucunu korur (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MrpCalculationController.cs:13`). Açıklaması bugün "Calculate scoped MRP plan"dır; DL-2'de "View MRP runs" anlamına düzeltilir. `mrp.proposals.read`, `mrp.proposals.approve` ve `mrp.evidence.read` taslak kalır, kayıtlı değildir ve bu sözleşmenin konusu değildir. Tarihsel talep okuması için yeni izin yoktur: `demand.plans.consume` + sunucunun okuduğu kalıcı bağ. `Running → Suspended`, `Suspended → Running`, `Running → Completed`, sistem nedenli `Stopped` ve `ResultUntrusted` sistem geçişleridir, izin istemez. Yetkisiz kullanıcı 403, kapsam dışı run boş 404. **r3 — Kapandı (kayıt 2026-11-30-02, Q-4):** Anlık hesap ucu `GET /api/v1/mrp/calculations` kalır; `mrp.runs.read` altında, kayıt yazmayan önizlemedir: run, bağ ya da run denetim kaydı oluşturmaz, `mrp.runs.create` istemez ve kalıcı run'ın yerine geçmez. Önizleme yanıtı tarihsel okuma yetkisi ya da bağ kanıtı değildir (sözleşme §1). Ölçüm (origin/main `2cea20b67`): uç yalnız okur (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MrpCalculationController.cs:9-29`); Gateway'de `mrp` rotası ve Web'de bu ucu tüketen kod yoktur. `mrp.runs.read` bu yüzden iki okumayı korur: run / bağ görüntüleme ve önizleme; açıklaması sözleşme §4'teki gibi "View MRP runs" olur. Kaldırmak ya da `mrp.runs.create`'e taşımak seçilmedi: ikincisi okuma ucuna yazma izni isterdi. Ucun yeri MRP izleme ekranı (DL-3) gelince yeniden değerlendirilir. **r3 (Q-5; MOD-0188 §14 r3):** bağlı tarihsel okumada okuyan, istek içindeyse isteği yapan kullanıcıdır (`demand.plans.consume` ondan aranır); istek dışında sistemin sürdürdüğü okumada (ör. `Suspended → Running`) servis içi sistem aktörüdür, yalnız kalıcı bağdaki seri için; ayrı token yoktur.

**r4 — kalıcı run okuma uçları (inceleme F-1; DL-2):** Sözleşme §4 `mrp.runs.read` anahtarını "run ve bağ görüntüleme" için tanımlar; r3 bu okumayı hiçbir dilime ve hiçbir kabul ölçütüne vermemişti, DL-3 ise sahipsiz bir "kalıcı run okuma ucu"na dayanıyordu. Ölçüm (origin/main `2cea20b67`): PlanningService'te `Features/Mrp` altındaki 14 dosyada kalıcı run kaydı ve run okuma ucu yoktur; tek GET ucu önizlemedir (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MrpCalculationController.cs:9-29`). İki okuma ucu DL-2 kapsamındadır; DL-3'ün dayandığı uçlar bunlardır:

| Uç | İzin | Döndürdüğü | Ret |
|---|---|---|---|
| `GET /api/v1/mrp/runs` (liste) | `mrp.runs.read` | İsteğin Tenant × LegalEntity kapsamındaki run'lar: `runId`, `planningPeriodKey`, `skuId`, `warehouseId`, `runState`, `runVersion`, `stopReason`, `boundAt`, `startedAt`; sayfalı, toplam sayıyla | izinsiz 403; doğrulanamayan şirket boş 404; kapsam kaynağı okunamıyor 503 |
| `GET /api/v1/mrp/runs/{runId}` (ayrıntı) | `mrp.runs.read` | Tek run: bağ kaydının alanları (sözleşme §2), `runState`, `runVersion`, `stopReason` | izinsiz 403; başka kiracının, başka şirketin ya da silinmiş run'ı boş 404; kapsam kaynağı okunamıyor 503 |

Kurallar: (1) iki uç da yalnız okur: run, bağ, geçiş ya da denetim kaydı yazmaz, `runVersion` değerini değiştirmez; (2) kapsam sunucuda çözülür (§8): kiracı JWT'den, şirket önizleme ucundaki gibi `X-Legal-Entity-Id` başlığından alınır ve MDM aktif şirket doğrulamasından geçer; sorgu parametresi ya da gövde kapsam kanıtı değildir; (3) kapsam dışı run'ın yanıtı, var olmayan `runId` yanıtıyla aynıdır (varlık sızdırmaz); (4) yanıt talep satırı ya da talep miktarı taşımaz, yalnız bağ kanıtını (kimlik, sürüm, özet) gösterir; `demand.plans.consume` istemez ve vermez; (5) bu uçlar K-7'nin kapattığı bağ okuma yolu değildir: K-7, MOD-0188'in tarihsel talep içeriğini verirken bağı sunucuda okumasını ve bunun için `/api/v2/demand` altında uç açılmamasını söyler; run ayrıntısının yanıtı tarihsel okuma yetkisi ya da bağ kanıtı sayılmaz (sözleşme §7 madde 2) ve AC-BR10 değişmez; (6) Gateway rotası bu dilimde açılmaz: uçlar DL-2'de PlanningService (5068) üzerinde test edilir, kullanıcıya X-1 ile DL-3'te açılır; (7) liste filtreleri (`planningPeriodKey`, `skuId`, `warehouseId`, `runState`), sıralama ve sayfa boyutu üst sınırı teknik tasarımda yazılır (T-3, §20 r4): sayı uydurulmaz, sınırsız liste yoktur ve DL-3'ün `data_mode` kararı bu ucun sayfalama biçimine bağlanır; (8) run kanıt alanları (DEGRADED nedenleri, kanıt özeti) aday şemadır (§4) ve şeması kesinleşen revizyonla ayrıntı yanıtına eklenir. Yol adları mevcut aileyle aynıdır (`api/v1/mrp/calculations`, `api/v1/mrp/lead-times`); run oluşturma ve iptal uçları da `api/v1/mrp/runs` ailesindedir, yöntem ve alt yolları teknik tasarımda yazılır. Kabul ölçütü AC-BR16'dır.

## 15. Gateway / API Routing Decision

Servis `Diten.PlanningService`, port 5068 olarak kararlaştırıldı; yeni servis açılmaz. `PLAN-MRP-BUNDLE` producer sözleşmesi, Gateway rotası ve merkezî kayıt ayrı review/freeze gerektirir. PR #160 takip diliminde servis portunda dogrudan HTTP ile MDM aktif sirket ve Inventory availability okunur; Demand ayni servisin dogrulanmis Published snapshot'idir. Demand v2 DRAFT dis tuketimi ve MOD-0141 aktarimi acilmaz.

**r2 — bağ okuma servis içi (K-7):** Run–revizyon bağı ve `Superseded` tarihsel okuma PlanningService içindeki sunucu arayüzüdür; bunun için HTTP ucu ve Gateway rotası açılmaz, `ocelot.json` ve Gateway testleri bu nedenle değişmez, integration-agent işi doğmaz. Ölçüm: Gateway'de `/api/v2/demand/{everything}` → PlanningService genel rotası vardır (`gateway/Diten.ApiGateway/ocelot.json:11-17`); `/api/v2/demand` altına eklenecek her HTTP ucu kendiliğinden dışarı açılır. Bu yüzden bağlı tarihsel okuma HTTP ucu olarak eklenmez; AC-BR10 bunu test eder. MRP'nin kendi kullanıcı uçları için rota önerisi §11 r2 X-1'dedir ve bağ okumasını kapsamaz. Bound-run sözleşmesi OpenAPI değildir; `PLAN-MRP-BUNDLE` üretici sözleşmesi ayrı kalır. **r4 (inceleme F-1):** `GET /api/v1/mrp/runs` ve `GET /api/v1/mrp/runs/{runId}` MOD-0189'un kendi kullanıcı uçlarıdır (§14 r4); `/api/v2/demand` altında değildir ve bağlı tarihsel talep okuması değildir. DL-2'de bu uçlar için Gateway rotası açılmaz ve `ocelot.json` değişmez; rota X-1 ile DL-3 kabulüne bağlıdır ve integration-agent işidir.

## 16. Acceptance Criteria

- [ ] MRP run aynı onaylı Demand revision ve aynı sürümlü stok/PO/BOM girdileriyle yeniden hesaplandığında aynı net ihtiyaç ve kanıt özetini verir.
- [ ] Manufacturing yolunda effective BOM sürümü sabitlenir; component ihtiyaçları belgelenmiş netting kuralına göre hesaplanır. BOM olmayan ticari yolda patlatma yapılmaz.
- [ ] Uygun stok ve doğrulanmış açık tedarik çift sayılmadan, safety stock/lead-time kuralıyla açıklanabilir net ihtiyaç üretilir.
- [ ] Açık PO görünümü yokken her plan DEGRADED işaretlidir; açık tedarik sıfır diye sertifikalanmaz. Görünüm varken bozuk veri ayrı kapalı hatadır.
- [ ] DEGRADED plan incelenir ve öneri üretir; otomatik MOD-0141 devri reddedilir. Bağımsız onaylayıcının gerekçeli manuel devri audit kaydıyla birlikte doğrulanır.
- [ ] Tarihli/sürümlü SKU × Warehouse lead time parametresini hazırlayan kendi revision'ını onaylayamaz; eski/çakışan sürüm reddedilir.
- [ ] Fazla tahmini stok sonraki ISO haftasına devreder; net ihtiyaç ve öneri negatif olmaz.
- [ ] Aynı girdi ve idempotency anahtarı ikinci run/öneri oluşturmaz; farklı içerikli tekrar çatışır.
- [ ] Sadece onaylı requirement, MOD-0141'e sözleşmeli handoff alındısıyla iletilir; MOD-0189 PO oluşturmaz.
- [ ] Demand `Superseded` veya `Invalidated`, kayıp/geç olay ve durum sorgusu kesintisi hallerinde kararlaştırılmış dört tüketici kontrolü ve uzlaştırma güvenli sonuç verir.
- [ ] Tenant/LegalEntity/SKU × Warehouse izolasyonu, izin, görev ayrılığı, audit arızası ve yeniden başlatma gerçek kaynakla test edilir.

Bu maddeler önerilen kabul kapsamıdır; Ali/CT incelemesi olmadan tamamlanmış sayılmaz.

**r2 / r3 / r4 — bağlı koşu kabul ölçütleri (bound-run 1.0.0; DL-2; taslak, r4 onaylanmadan kabul kapısı değildir):**

- [ ] **AC-BR01** Kalıcı bağ kaydı sözleşme §2'deki alanların tamamını adı ve tipiyle taşır (`warehouseId` UUID, `demandIntegrity { definitionId, digest }`, `boundAt` / `startedAt` UTC); `demandChecksum`, `boundAtUtc`, `startedAtUtc` adında alan yoktur; bağ alanları ve `demandRevisionId` oluşturulduktan sonra hiçbir komut ya da geçişle değişmez.
- [ ] **AC-BR02** Bağ, ilk run yazısı ve `RunCreated` denetim kaydı (`auditId` = `bindingAuditId`) tek Mongo işleminde yazılır; denetim yazımı başarısızsa run, bağ ve iz yoktur.
- [ ] **AC-BR03** Bağ yalnız `Published`, `demandIntegrity`'si doğrulanmış ve satır sayısı `demandExpectedRowCount` ile tutan revizyona kurulur; `Superseded` / `Invalidated` revizyona, bilinmeyen `definitionId`'ye ya da özet uyuşmazlığına yeni bağ sıfır yazımla reddedilir.
- [ ] **AC-BR04** Üreticinin `warehouseId` metni UUID'ye çözülemezse bağ kurulmaz ve tarihsel sayfa verilmez; eşleştirme UUID değeriyle yapılır (aynı UUID'nin farklı harf büyüklüğündeki metni eşleşir); özet doğrulamasında depo kimliği yeniden biçimlendirilmez.
- [ ] **AC-BR05** `runState` yalnız sözleşme §3 geçiş tablosundaki geçişleri yapar; her geçiş `runVersion`'ı tam bir artırır ve tek denetim kaydı yazar (`RunSuspended`, `RunResumed`, `RunCompleted`, `RunStopped`, `RunResultUntrusted`); uç durumlardan (`Stopped`, `ResultUntrusted`) geçiş reddedilir. **r4 (inceleme F-4):** Oluşturma aynı kurala bağlıdır: yeni run'ın `runVersion` değeri 1'dir ve `RunCreated` kaydı `runVersionBefore` = 0, `runVersionAfter` = 1 yazar (ikisi de tamsayı, `null` değil); her denetim kaydında `runVersionAfter` = `runVersionBefore` + 1'dir ve `runVersion` değeri 0 olan run belgesi yoktur. **r4 (D-2):** `Completed` run'a kullanıcı iptali geçiş değildir ve reddedilir (AC-BR17).
- [ ] **AC-BR06** Kullanıcı iptali yalnız `mrp.runs.cancel` ve zorunlu gerekçeyle `Running` / `Suspended` → `Stopped` (`Cancelled`) yapar; izinsiz istek 403, kapsam dışı run 404, gerekçesiz istek ret, üçünde de sıfır geçiş; sistem geçişleri izin istemez.
- [ ] **AC-BR07** Run oluşturma `mrp.runs.create` ister (yoksa 403). Aynı Tenant × LegalEntity içinde aynı `idempotencyKey` + aynı `requestHash` ilk run'ı döndürür, ikinci run / bağ / denetim kaydı oluşmaz; aynı anahtar + farklı `requestHash` çatışmadır ve yazım yoktur.
- [ ] **AC-BR08** `Superseded` tarihsel okuma yalnız `demand.plans.consume` + sunucunun okuduğu kalıcı bağla ve yalnız run'ın kendi serisi (`skuId` × `warehouseId`) için verilir; satır sayfası en çok 500 (varsayılan 200), denetim sayfası en çok 200 (varsayılan 100), cursor ömrü 30 dk; cursor `runId`'ye bağlıdır ve başka run'da reddedilir; satır toplamı `demandExpectedRowCount` ile tutmazsa kısmi sayfa yoktur.
- [ ] **AC-BR09** Dört kontrol noktasında yetkili durum okunamazsa run `Suspended` olur; yeniden okunduğunda yalnız aynı revizyon, uygun `demandStateVersion` ve aynı özetle `Running`'e döner; `Invalidated` devam eden run'ı `Stopped` (`DemandInvalidated`), tamamlanmış run'ı `ResultUntrusted` yapar ve uygulanmamış öneriler bloklanır; `Superseded` run'ı durdurmaz. Kayıp, geç ya da yinelenmiş olay kararı değiştirmez; uzlaştırma yetkili durum sorgusundan karar verir. **r4 (inceleme F-5; Q-5):** İstek dışı okumada (ör. `Suspended → Running`) servis içi sistem aktörü yalnız run'ın kalıcı bağındaki seriyi (`skuId` × `warehouseId`) ve yalnız bağdaki `demandRevisionId` değerini okur. Bağı olmayan run için, bağdaki seri dışındaki bir seri için ya da bağdaki revizyondan başka bir revizyon için yapılan sistem okuması reddedilir: içerik verilmez, run `Suspended` kalır, `runVersion` değişmez ve `RunResumed` kaydı yazılmaz. Sistem geçişinin denetim kaydında `actorId` servis kimliğidir (UUID); sistem aktörü için ayrı token kabul eden uç yoktur.
- [ ] **AC-BR10** Bağ okuma için HTTP ucu ve Gateway rotası yoktur (K-7): Gateway `/api/v2/demand/{everything}` üzerinden `runId` ya da başka bir parametreyle `Superseded` içerik alınamaz; `ocelot.json` bu dilimde değişmez.
- [ ] **AC-BR11** Denetim kaydı sözleşme §5 alanlarını taşır (`actorId` UUID, `correlationId`, `runVersionBefore` / `runVersionAfter`, bağ kanıtı); talep satırı, miktar, kişi adı ya da e-posta yazılmaz.
- [ ] **AC-BR12** `mrp.runs.create` ve `mrp.runs.cancel` manifestte ve runtime izin listesinde kayıtlıdır; `mrp.runs.read` açıklaması "View MRP runs"tır; her run ucu `[HasPermission]` taşır.
- [ ] **AC-BR13** (r3, Q-3) Run uçları §12 r3 tablosundaki durum ve kodları döndürür: aynı `idempotencyKey` + farklı `requestHash` → 409 `IDEMPOTENCY_KEY_REUSED`; uç durumdan geçiş → 409 `RUN_STATE_CONFLICT`; `Published` olmayan revizyona bağ → 409 `DEMAND_REVISION_NOT_PUBLISHED`; talep durumu ya da yetki kaynağı okunamıyor → 503 `DEMAND_STATUS_UNAVAILABLE`; kapsam dışı → boş 404; gerekçesiz iptal → 422 `VALIDATION_FAILED`. Her birinde run, bağ, geçiş ve denetim yazımı sıfırdır.
- [ ] **AC-BR14** (r3, Q-4) `GET /api/v1/mrp/calculations` `mrp.runs.read` ister ve `mrp.runs.create` istemez; çağrıdan önce ve sonra run, bağ ve run denetim kaydı sayısı aynıdır; önizlemesi yapılmış ama run'ı olmayan seri için bağlı tarihsel okuma içerik vermez.
- [ ] **AC-BR15** (r3, Q-1) Run belgesinde `runVersion` ve teknik `Version` iki ayrı alandır: `runState`'i değiştirmeyen yazım `runVersion`'ı değiştirmez; denetimdeki `runVersionBefore` / `runVersionAfter` yalnız `runVersion`'dan okunur.
- [ ] **AC-BR16** (r4, inceleme F-1) `GET /api/v1/mrp/runs` ve `GET /api/v1/mrp/runs/{runId}` `mrp.runs.read` ister: izni olmayan kullanıcı 403 alır (yalnız `mrp.runs.create` ya da yalnız `mrp.runs.cancel` taşıyan kullanıcı dahil). Başka kiracının, aynı kiracıda başka şirketin ya da silinmiş run'ın ayrıntısı boş 404'tür ve var olmayan `runId` ile aynı yanıtı verir; liste yalnız isteğin Tenant × LegalEntity kapsamındaki run'ları döndürür, başka kapsamın run'ı hiçbir filtre ya da sayfa ile listeye girmez. Ayrıntı, sözleşme §2 bağ alanlarını, `runState`, `runVersion` ve `stopReason` değerini adı ve tipiyle döndürür; talep satırı ya da talep miktarı döndürmez. Çağrıdan önce ve sonra run, bağ ve denetim kaydı sayısı ile `runVersion` aynıdır. Bu dilimde `ocelot.json` değişmez.
- [ ] **AC-BR17** (r4, D-1, D-2) Run oluşturma isteğinde: bağ anında özet ya da satır sayısı uyuşmazlığı → 422 `DEMAND_INTEGRITY_MISMATCH`; bilinmeyen `definitionId` → 422 `DEMAND_INTEGRITY_DEFINITION_UNKNOWN`; UUID'ye çözülemeyen `warehouseId` → 422 `DEMAND_WAREHOUSE_ID_INVALID` (üç kod adı CT önerisidir, §12 r4). `Completed` run'a kullanıcı iptali → 409 `RUN_STATE_CONFLICT` ve run `Completed` kalır. Dördünde de run, bağ, geçiş ve denetim yazımı sıfırdır, `runVersion` değişmez.
- [ ] **AC-BR18** (r4, inceleme F-3; A-8'in MOD-0189 yarısı) Gerçek geçici Mongo replica set üzerinde (27017–27021 kullanılmaz), kalıcı bağ kaydıyla ve bağ okuyucu seam'inin gerçek (Mongo'dan okuyan) uygulamasıyla: (a) `runId`–`demandRevisionId` karışması — A run'ının `runId` değeriyle B run'ının revizyonu, serisi ya da cursor'u istenince içerik verilmez; (b) kapsam iptali — bağ kurulduktan sonra kapsamı iptal edilen run `Stopped` (`ScopeRevoked`) olur ve sonraki tarihsel sayfa verilmez. A-8'in diğer başlıkları (yarış / rollback: AC-BR02 ve AC-BR07; yeniden başlatma; özet bozulması; olay kaybı: AC-BR09) aynı ortamda bu dilimin kendi run ve bağ verisi için koşar (§17 r2). Bu ölçüt MOD-0188 DL-3 seam kanıtlarının yerine geçmez, onları tamamlar.

r1'in "Demand `Superseded` veya `Invalidated` …" maddesi AC-BR03, AC-BR08 ve AC-BR09 ile ölçülür; metni değişmez. AC-BR05, AC-BR06 ve AC-BR07'deki ret / çatışma sonuçlarının HTTP durumu ve kodu AC-BR13 ile ölçülür. Ekran (DL-3 / DL-4) kabul ölçütleri mockup brief ve alan sayımından sonra yazılır; bu revizyonda yoktur. **r4:** AC-BR16 (okuma uçları), AC-BR17 (D-1 / D-2 kodları) ve AC-BR18 (ortak kanıtın MOD-0189 yarısı) DL-2'nin ölçütleridir; AC-BR05 ve AC-BR09'a r4 cümleleri eklendi, önceki metinleri değişmedi.

## 17. Test Expectations

Karar sonrası saf netting için sınır/decimal/UoM ve eksik-veri testleri; FROZEN sözleşmelere karşı mock/fixture testleri; idempotency ve yarış için geçici loopback Mongo replica set testleri; tenant/şirket/seri izolasyonu; JWT/HTTP izin hattı; audit ve durum-kaybı sabotajı; yedi dil ve ekran testi gerekir. 27017–27021 test için kullanılmaz. CI başarısı ve canlı üretici kanıtı ayrı tutulur. İzole lead time yazımı için gerçek Mongo'da işlem-içi audit sabotajı gerekir; fixture başarısı canlı üretici kanıtı değildir.

**r2 — bağlı koşu testleri:** Her AC-BR için ayrı test; kritik korumada sabotaj kanıtı (koruma kaldırılır → test kırmızı, geri konur → yeşil). AC-BR01: alan adı / tip yansıma testi ve bağ alanını değiştirmeye çalışan geçişin reddi. AC-BR02: denetim yazımı sabotajında run ve bağ sayısı 0. AC-BR03: `Superseded` ve `Invalidated` bağ denemesi, bilinmeyen `definitionId`, tek baytı bozuk özet, eksik satır. AC-BR04: çözülemeyen ve farklı harf büyüklüğündeki `warehouseId`. AC-BR05: her geçişte `runVersion` +1 ve tek iz; uç durumdan geçiş negatif testi. AC-BR06: izinsiz, gerekçesiz ve kapsam dışı iptal. AC-BR07: aynı anahtar aynı özet, aynı anahtar farklı özet, eşzamanlı iki aynı istek. AC-BR08: 501 satırlık sayfa isteği, başka run'ın cursor'u, sabit saatle 30 dakikası dolmuş cursor, seri dışı okuma. AC-BR09: durum servisi kesintisi, yeniden okuma, `Invalidated` sonrası uzlaştırma, kayıp / yinelenmiş / sırası değişmiş olay. AC-BR10: Gateway üzerinden `/api/v2/demand/...` ile `Superseded` içerik denemesinin içerik vermemesi (HTTP / Gateway testi) ve `ocelot.json` farksızlığı. AC-BR11: denetim belgesinde satır, miktar ve ad alanı olmaması. AC-BR12: manifest ve runtime izin listesi yansıma testi. A-8 gereği Mongo yarış / rollback, yeniden başlatma, kapsam iptali, özet bozulması, olay kaybı ve `runId`–`demandRevisionId` karışması gerçek geçici Mongo replica set ile test edilmeden `Superseded` içerik okuması açılmaz; 27017–27021 kullanılmaz. MOD-0188'in üretici testleri MOD-0188 §17 r2'dedir; ortak test iki tarafın ayrı kanıtıdır.

**r3 — ek testler (DL-2):** AC-BR13: §12 r3 tablosunun her satırı için HTTP durumu + kod + sıfır yazım; korumayı kaldıran ya da kodu değiştiren sabotajda test kırmızı. AC-BR14: önizleme çağrısı öncesi / sonrası run, bağ ve denetim sayımı; yalnız `mrp.runs.create` taşıyan kullanıcı önizlemede 403, yalnız `mrp.runs.read` taşıyan kullanıcı run oluşturmada 403. AC-BR15: `runState`'i değiştirmeyen yazımda `runVersion` sabit; `runVersion`'ı teknik `Version`'dan okuyan sabotajda test kırmızı. Sıra ve ortak kanıt r4 paragrafındadır.

**r4 — ek testler ve ortak kanıt (DL-2):** **Ortak kanıt bölüşümü (r4; MOD-0188 ve MOD-0189 paketlerinde aynı cümle):** MOD-0188 DL-3 üretici tarafını bağ okuyucu seam'i ile kanıtlar (PlanningService içi arayüz; DL-3'te bağı test ikizi verir, kalıcı bağ gerekmez); kalıcı bağ üzerindeki gerçek geçici Mongo `runId`–`demandRevisionId` karışması ve kapsam iptali testleri MOD-0189 DL-2'dedir; MOD-0189 DL-2, MOD-0188 DL-3 seam kanıtları yeşil olmadan başlamaz; `Superseded` içerik okuma yolu iki yarı da yeşil olmadan açılmaz (A-8). Seam kanıtları MOD-0188 AC-D30, AC-D31, AC-D34, AC-D36 ve AC-D37'dir. r3'teki iki farklı cümle ("DL-2 başlamaz": §11, §18; "testler kabul sayılmaz": §17) bu tek kuralla değiştirildi: başlama koşulu seam kanıtlarıdır, `Superseded` okumanın açılması iki yarıya bağlıdır. AC-BR16: iki okuma ucu için izinsiz 403 (izin denetimi kaldırılınca test kırmızı); başka kiracı, başka şirket ve silinmiş run için boş 404 ve var olmayan kimlikle aynı yanıt (kapsam filtresi kaldırılınca test kırmızı); okuma öncesi / sonrası yazım sayımı. AC-BR17: dört satırın her biri için HTTP durumu + kod + sıfır yazım; doğrulamayı kaldıran ya da kodu değiştiren sabotajda test kırmızı; `Completed` run iptalinde durum ve `runVersion` aynı. AC-BR18: gerçek geçici Mongo replica set üzerinde karışma ve kapsam iptali; bağ okuyucunun `runId` eşleşme denetimi kaldırılınca test kırmızı. AC-BR05 r4: `RunCreated` kaydında 0 → 1, ilk geçişte 1 → 2; ilk değeri 0'a çeken sabotajda test kırmızı. AC-BR09 r4: bağsız, seri dışı ve başka revizyonlu sistem okumasının reddi ve run'ın `Suspended` kalması; sistem aktörünün seri sınırı kaldırılınca test kırmızı.

## 18. Ready-for-dev Checklist

- [x] Ali servis ve portu `Diten.PlanningService` / 5068 olarak seçti; ayrı servis yok.
- [x] MOD-0188 PlanningService main'e merge edildi; yalnız aşağıdaki dar MOD-0189 kod kapısı açıldı.
- [x] İzole lead time parametresi PlanningService'te MOD-0189 sahipliğinde kalır; başka modülün iç deposuna yazılmaz.
- [x] Ali, SKU × Warehouse × ISO hafta netting formülü, lot-for-lot, onaylı MOD-0191 policy ve BOM olayının kontrol işareti olmasını kararlaştırdı.
- [ ] MOD-0141 sürümlü açık PO satırı ve beklenen teslim tarihi sözleşmesi; yokluğunda her izole sonuç DEGRADED, hiçbir aktarım bu dilimde açık değil.
- [x] Ali, ilk lead time kaynağını MOD-0189'un tarihli/sürümlü SKU × Warehouse planlama parametresi ve bağımsız onayı olarak seçti.
- [ ] Demand v2 tüketici sınırı (dört durum kontrolü, bağlı run kanıtı, uzlaştırma) onaylandı; DRAFT v2 canlı girdi sayılmadı.
- [x] Ali dört lead-time komut iznini onayladı (`create`, `update`, `submit`, `review`); MDM aktif şirket/SKU/depo referans doğrulaması ara düzendir.
- [ ] Kullanıcı-şirket yetkisi ve seri kapsamı Platform'un yetkili kaynağıyla doğrulandı; merkezi `yetkili şirketlerim` bağı açık.
- [x] Lead time yazma ve yerel audit aynı Mongo işlemindedir; audit arızasında sıfır iş etkisi sabotaj testiyle kanıtlanır. Bu geçici `c` yolu merkezi audit değildir; BL-501 açık borçtur.
- [x] İzole fixture dilimi ve canlı kabul kapısı ayrıldı; Ali dar `ready-for-dev` kapsamını onayladı.
- [ ] Owner ve hedef tarih idari olarak belirlendi; `TBD` değerleri onaylı kararla değiştirildi.

Onaylı dar dilim: test verisi / Prism taklidiyle SKU × Warehouse × ISO haftası netting,
fazla stok devri, lot-for-lot, açık PO olmadan görünür DEGRADED hesap ve öneri;
ayrıca tarihli/sürümlü SKU × Warehouse lead time parametresinin planlamacı tarafından
hazırlanması, bağımsız onayı ve işlem-içi audit ile kalıcı yazımı. Lead time komutlarının
izinleri §14'te onaylandı. Bunun dışında kalıcı MRPRun/öneri yazımı, UI,
canlı Demand v2/PO/BOM tüketimi ve MOD-0141'e otomatik ya da gerekçeli manuel
aktarım kapalıdır. Açık PO üretici sözleşmesi, canlı kaynaklar ve tam modül kabulü ayrı kapıdır.

Ali'nin PR #160 Request Changes karariyla acilan takip dilimi: lead-time komutlari icin gercek JWT izinleri ve tek `ILegalEntityScopeReader` arkasinda MDM aktif sirket listesi/`lookup-validation` (MDM kesintisinde 503); kullanici-sirket atama yetkisi acik borctur. MRP hesabi ayni PlanningService'teki yalniz `Published`, butunlugu dogrulanmis Demand revision satirlarini ve InventoryService'in canli `availability` yanitini tuketir; herhangi biri okunamaz veya kapsam/birim uyusmazsa kapali hata verir. Acik PO yoktur ve her basarili hesap gorunur `DEGRADED` kalir. Test verisi yalniz testtedir. Gercek Mongo + MDM + Inventory HTTP kaniti, audit rollback testi ve main karsilastirmali test kapisi gerekir. Bu ek, tum modulu veya Demand v2 sozlesmesini dondurmaz; MOD-0141 aktarimi, BL-501 ve ekranlar acik kalir.

Ali karari: MOD-0191'in bugunku okuma sozlesmesi onayli safety-stock miktari sunmadigindan bu etki hesapta kullanilmaz; dogrulanmis sifir gibi sunulmaz. Basarili her hesap iki ayri gorunur neden tasir: acik PO hesaba katilmadi ve onayli safety-stock hesaba katilmadi. Yetkili miktar baglanincaya kadar tam netting kabulu aciktir.

**r2 / r3 / r4 kapıları (bound-run 1.0.0; DL-2…DL-4):**

- [x] Bound-run sözleşmesi 1.0.0 FROZEN (2026-11-24, sahip Beste, K-1…K-12; commit `66b165806`). Yukarıdaki "Demand v2 tüketici sınırı" maddesinin bağ kaydı, durum, izin, denetim ve sayfa kısmını karşılar; madde açık kalır, çünkü Demand v2 üretici API'si DRAFT, A-1…A-4 ile A-8 teknik tasarımda / testte bekliyor ve r4 onaylanmadı.
- [x] Q-1, Q-2, Q-3 ve Q-4 sahip kararları pakete işlendi (kayıt 2026-11-30-02): §4, `Teslim dilimleri`, §12, §14.
- [x] D-1 ve D-2 sahip kararları pakete işlendi (kayıt 2026-11-30-03 §2): §12, §13, AC-BR17.
- [x] r3 bağımsız incelemesi yapıldı: KOŞULLU, F-1…F-6 (`docs/records/reviews/MOD-0189/2026-11-30-2cdf4778.md`); altı bulgu r4'te kapatıldı (§20 r4 kapanış tablosu).
- [ ] r4 bağımsız incelemesi (CT-APR-02) ve sürüme bağlı onay satırı (CT-APR-01, onaylayıcı Beste; yazar ≠ onaylayıcı). r2 ve r3 onay satırı almadı; r4 onların yerine geçer. Onay satırı kod yetkisini yalnız DL-2 için açar (`Teslim dilimleri` r4).
- [ ] A-1, A-2, A-3 (sıklık / süreler) ve A-4 (`requestHash` alan kümesi) teknik tasarımda ölçülerek yazıldı (teknik tasarım notu; sahibe soru değil); T-3 (run listesi filtreleri, sıralama, sayfa üst sınırı) aynı tasarımda yazıldı. T-1 ve T-2 r4'te kapandı (§12 r4, §4 r4).
- [x] A-5: sözleşme §5 denetim alan tablosu sahip tarafından uygun bulundu — Kapandı (kayıt 2026-11-30-02).
- [ ] MOD-0188 DL-3 seam kanıtları yeşil (MOD-0188 AC-D30, AC-D31, AC-D34, AC-D36, AC-D37): DL-2'nin başlama koşulu (ortak kanıt bölüşümü, `Teslim dilimleri` r4).
- [ ] A-8: ortak kanıtın iki yarısı geçti — MOD-0188 DL-3 seam kanıtları ve bu paketin AC-BR18'i (gerçek geçici Mongo, §17 r2 ve r4); iki yarı geçmeden `Superseded` içerik okuması açılmaz.
- [ ] MOD-0188 DL-3'ün kalan kapıları yeşil: A-7 (K-9 olay şeması ve outbox çevirisi) ve Q-6 / A-6 ölçüm adımı ile sonucu (MOD-0188 §15, §18). Bunlar DL-2'nin başlama koşulu değildir; DL-2 kabulünden önce yeşil olmaları r3 kapısı olarak korunur. Demand v2 üretici dondurması ayrı merkez kararıdır.
- [ ] Ekran ve Gateway: DL-3 / DL-4 için mockup brief, X-1 (integration-agent), X-2 (PKS-001 §4, kullanıcı onayı), X-3 (§11 r2).

## 19. Implementation Notes

Blueprint 8.1 `Blueprint_Data`, MOD-0189'u W-4 Planning Execution, SoR `MRP runs, replenishment proposals, exceptions`, min contract `PLAN-MRP-BUNDLE` olarak gösterir. `WP-MVP4-planning.md` golden flow'u forecast → gerekiyorsa BOM explode → availability'ye karşı net → safety-stock/lead-time → requirement → proposal → MOD-0141 handoff olarak verir. Bu sıralama otomatik PO onayı değildir. Main'deki FROZEN Demand v1, owned DRAFT v2'nin yerine geçmez.

**r3 — plan hizalaması:** `Teslim dilimleri` tablosundaki plan sütunları `plan kimliği yok` / `plan satırı yok` yazıldı: modülün plan satırı bu revizyonu yazan oturuma verilmedi ve plan dosyası depoda değildir (module-pack-standard Bölüm 16, Plan hizalaması); değer uydurulmadı. Plan satırı verildiğinde sütunlar ayrı revizyonla doldurulur; paketin hiçbir diliminde olmayan yeni bir plan MVP'si ya da yetenek kimliği getiren iş takip paketidir (`MOD-0189-FUxx`).

## 20. Follow-up Items

### Ali kararları ve açık üretici bağımlılıkları

| Kapsam | Karar / davranış | Hazırlık durumu |
|---|---|---|
| ISO hafta netting | SKU × Warehouse; sürümlü kesit; `max(0, brüt talep + onaylı safety stock − kullanılabilir stok − varsa açık sipariş)`; fazla tahmini stok devreder, ilk sürüm lot-for-lot. | Ürün kuralı onaylı; UoM ve kova içi tarih tahsisi teknik tasarımda açık. |
| Demand | Yalnız onaylı ve Published v2 revision; v1 fallback yok. | Ali: v2 şimdi dondurulmaz. Prism taklidi izole geliştirme adayı; canlı tüketici kabulü açık. |
| BOM | v1.2.0 olayları kontrol işareti; `current` / `explode` ile güncel effective sürüm ayrıca doğrulanır. | Tüketici kuralı onaylı; canlı test ve çok seviyeli hesap sınırı açık. |
| Açık PO | Tüketicide `PO - GRN` yapılmaz; görünüm yokken her plan DEGRADED. Hesap/inceleme/öneri serbest; MOD-0141'e otomatik devir yok. Gerekçeli manuel devir kararı yalnız sonraki dilim içindir. | MOD-0141 üretici sözleşmesi açık; canlı kabul engeli. |
| Lead time | MOD-0189 SKU × Warehouse başına gün; tarihli/sürümlü; planlamacı girer, bağımsız kişi onaylar. Sourcing teklif alanı yetkili değildir. | Ürün kararı onaylı; kalıcı komut/audit tasarımı ve gelecekteki satın alma kaynağı geçişi açık. |
| MOQ / koli | İlk sürüm lot-for-lot. | Daha sonraki ürün kararı; ilk sürümü engellemez. |

MOD-0141 sahibine iletilecek açık satır görünümü alan adayları (henüz onaylı şema değildir):

| Alan | Tip | MRP anlamı |
|---|---|---|
| `tenantId`, `legalEntityId` | UUID | Üreticide doğrulanmış kapsam. |
| `poId`, `poLineId` | UUID veya üreticinin sabit opaque kimliği | Tekil sipariş/satır bağı ve tekrar ayıklama. |
| `skuId`, `warehouseId` | UUID / üreticinin kanonik depo kimliği | Netting serisine eşleme; depo eşlemesi kanıtlanamazsa satır kullanılmaz. |
| `baseUomId` | string | Netting temel birimi; dönüşüm referansı yoksa farklı birim toplanmaz. |
| `remainingQuantityBaseUom` | decimal string | İptal, GRN ve ters kayıtlar sonrasında açık kalan yetkili miktar. |
| `expectedDeliveryDate` | date | Açık miktarın beklenen giriş tarihi; bilinmiyorsa satır kovaya tahsis edilmez. |
| `asOfUtc`, `sourceVersion` | date-time / string | Tekrarlanabilir kesit ve değişim denetimi. |
| `lineStatus` | enum | İptal/kapalı/bloke satırın açık tedarik sayılmasını önler; değer kümesi üreticide kararlaştırılır. |

Lead time kaynak kararı: ilk sürümde MOD-0189'un kendi onaylı planlama parametresi tek yetkili
kaynaktır. İleride satın alma tarafının yetkili tedarikçi × SKU kaydı gelirse öncelik ona geçer;
alan/sürüm/effective-date ve mevcut planların geçişi ayrı sözleşme işidir. MOD-0145 Sourcing
teklifindeki nullable `leadTimeDays` ve sessiz sabit varsayılan kullanılmaz.

### Önceki seçeneklerin karar izi

| Konu / secenek | Artisi | Eksisi | Bagimli modul / sozlesme | Oneri |
|---|---|---|---|---|
| Netting: tek donem toplami | Basit fixture hesabi. | Vadesi sonraki kovada olan tedariki erken sayabilir. | MOD-0188 Demand, MOD-0173 Inventory, MOD-0191 policy. | Yalniz izole karsilastirma. |
| Netting: SKU x Warehouse icin zaman kovasi ve surumlu girdi kesiti | Ihtiyac, stok ve tedarik sirasi aciklanabilir. | Stok devri, negatif sonuc, lead time ve UoM karari gerekir. | MOD-0188 v2, MOD-0173, MOD-0141/0142, MOD-0191; BOM yolunda MOD-0193. | Ali karari: ISO haftasi ve yukaridaki formul. |
| Acik PO: mevcut PO ve GRN'den tuketicide bakiye turetme | Mevcut FROZEN yuzeyler okunabilir. | PO satirinda teslim tarihi ve yetkili acik bakiye yok; ters kayit ve kesit tutarliligi kanitlanamaz. | MOD-0141 `requisition-po` v1.1.0; MOD-0142 `grn-event` v1.0.0. | Canli netting icin kullanma. |
| Acik PO: ureticinin surumlu acik satir gorunumu | Kalan miktar, beklenen tarih ve asOf ureticide dogrulanir. | Yeni/onayli uretici sozlesmesi gerekir. | MOD-0141 PO, MOD-0142 GRN. | Onerilen yon. |
| Demand: FROZEN v1 `/plan` veya `/forecast` | Main'de yayimli. | Degismez revision, durum surumu ve butunluk bagi yok. | MOD-0188 Demand v1. | V2 yerine sessiz kullanim yok. |
| Demand: DRAFT v2 fixture | Izole cekirdek testi mumkun. | Canli veya onayli sozlesme kaniti degil. | MOD-0188 owned v2 DRAFT. | Yalniz pack onayli izole test. |
| Demand: onayli v2 snapshot ve durum sorgusu | Run-revision bagi ve invalidation uzlastirmasi kurulabilir. | Merkezi freeze ve tuketici kabulu bekler. | MOD-0188 / MOD-0189 v2 karari. | Canli tuketim icin onerilen yol. |

MOD-0188 v2 merkezî freeze; MOD-0141 açık PO bakiye/tarih üretici sözleşmesi; MOD-0191 policy tüketici sözleşmesi; Platform yetkili şirketlerim ve seri kapsamı; canlı Inventory/Product/BOM üretici testi; MOD-0141 handoff; Gateway, izin kaydı, UI ve merkezi audit/BL-501 bağlantısı ayrı işlerdir. MOD-0190/0192 MVP-6 işlerine dokunulmaz.

**r2 — seçenek tablosu güncellemesi (bound-run 1.0.0):**

| Konu / seçenek | Artısı | Eksisi | Bağımlı modül / sözleşme | Öneri / karar |
|---|---|---|---|---|
| Demand: bound-run 1.0.0 bağ kaydı + servis içi tarihsel okuma | Run–revizyon bağı, durumlar, izinler ve sayfa sınırları dondu; aynı serviste HTTP / Gateway yok (K-7) | Üretici v2 API'si DRAFT; A-1…A-4, A-7 ve A-8 teknik tasarım / dilim işi (A-5 ve A-6 karara bağlandı); kalıcı run kodu yok | MOD-0188 v2 (DRAFT); `WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 | Sahip kararı K-1…K-12 ile seçildi; kod DL-2'de, r4 onayından sonra |
| Demand: bağı HTTP ucu / Gateway üzerinden okumak | Servisler ayrılırsa hazır yüzey | Yeni dış yüzey; istemci beyanının bağ kanıtı sanılma riski | Gateway, integration-agent | K-7 ile seçilmedi |

r1'deki "Demand: onaylı v2 snapshot ve durum sorgusu" satırının "Merkezi freeze" eksisi bağ sözleşmesi için kapandı, Demand v2 üretici API'si için açık kalır. "Ali kararları" tablosundaki Demand satırının "v2 şimdi dondurulmaz" ifadesi üretici API'si içindir; bağ sözleşmesi 1.0.0 FROZEN'dır.

**r3 — açık soruların durumu (kayıt 2026-11-30-02 madde 1; sorular kaydı 2026-11-27):**

| # | Konu | Durum |
|---|---|---|
| Q-1 | `runVersion` ↔ teknik `Version` | Kapandı (kayıt 2026-11-30-02): ayrı alan, yalnız durum geçişinde +1 (§4) |
| Q-2 | Dilim tablosu ve numaralar | Kapandı (kayıt 2026-11-30-02): DL-1…DL-4 (`Teslim dilimleri`) |
| Q-3 | Hata kodları ve HTTP durumları | Kapandı (kayıt 2026-11-30-02): 409 / 503 / 404 / 422 ve beş kod adı (§12) |
| Q-4 | Anlık hesap ucu | Kapandı (kayıt 2026-11-30-02): `mrp.runs.read` altında önizleme olarak kalır (§14) |
| A-5 | Denetim alan listesi (sözleşme §5) | Kapandı (kayıt 2026-11-30-02): liste uygun (§21) |
| A-6 | Üreticide `warehouseId` biçimi | Kapandı (kayıt 2026-11-30-02, Q-6): önce geçersiz UUID sayımı; MOD-0188 §15 r3 |
| A-1 | Uzlaştırma sıklığı | Teknik tasarım notu: sayı ölçülerek yazılır, varsayılmaz; sahibe soru değil |
| A-2 | Durum kesintisinde azami bekleme (`Suspended` süresi) | Teknik tasarım notu: ölçülerek yazılır; sahibe soru değil |
| A-3 | `ResultUntrusted` sonucun görünür kalma süresi | Teknik tasarım notu: ölçülerek yazılır; sahibe soru değil |
| A-4 | `requestHash` alan kümesi ve kanonik biçimi | Teknik tasarım notu: DL-2 teknik tasarımında yazılır; sahibe soru değil |
| A-7 | Olay şeması ve outbox çevirisi | Teknik tasarım / dilim notu: MOD-0188 DL-3 (Q-8) |
| A-8 | Gerçek geçici Mongo testleri | Teknik tasarım / dilim notu: MOD-0188 DL-3 (seam kanıtları) ve bu paketin DL-2'si (AC-BR18); bölüşüm `Teslim dilimleri` r4'te; iki yarı geçmeden `Superseded` içerik okuması açılmaz |
| T-1 | Q-3'te sayılmayan ret nedenlerinin HTTP durumu ve kodu (özet / satır sayısı uyuşmazlığı, bilinmeyen `definitionId`, çözülemeyen `warehouseId`) | Kapandı (r4; kayıt 2026-11-30-03 §2, D-1): üçü de 422, her biri kendi koduyla; kod adları CT önerisi (§12 r4, AC-BR17) |
| T-2 | `runVersion`'ın ilk değeri ve `RunCreated` satırındaki önce / sonra değerleri | Kapandı (r4; inceleme F-4): ilk değer 1, `RunCreated` 0 → 1; CT önerisi (§4 r4, AC-BR05) |

r3 bu noktada "sahibe sorulacak soru kalmadı" yazıyordu; inceleme (F-2) bunu fazla iddialı buldu ve haklıydı: T-1 ile `Completed` run iptali genel API kodu kararıydı. İkisi r4'te sahip kararıyla kapandı (aşağıdaki tablo). A ve T satırları kod izni ya da varsayılan değer değildir; teknik tasarım yazılmadan DL-2 kabul edilmez (§18).

**r4 — yeni kararlar ve notlar (kayıt 2026-11-30-03 §2; inceleme `docs/records/reviews/MOD-0189/2026-11-30-2cdf4778.md`):**

| # | Konu | Durum |
|---|---|---|
| D-1 | Özet / satır sayısı uyuşmazlığı, bilinmeyen `definitionId`, çözülemeyen `warehouseId` | Kapandı (kayıt 2026-11-30-03): üçü de 422, her biri kendi koduyla (§12 r4). Kod adları CT önerisi: `DEMAND_INTEGRITY_MISMATCH`, `DEMAND_INTEGRITY_DEFINITION_UNKNOWN`, `DEMAND_WAREHOUSE_ID_INVALID` |
| D-2 | `Completed` run'a kullanıcı iptali | Kapandı (kayıt 2026-11-30-03): iptal edilemez, 409 `RUN_STATE_CONFLICT`; yanlışsa yeni run (§12 r4) |
| T-3 | Run listesinin filtreleri, sıralaması ve sayfa boyutu üst sınırı | Teknik tasarım notu (r4'te yazar ekledi): sayı uydurulmaz; DL-3 `data_mode` kararına bağlanır (§14 r4) |
| CT önerisi 1 | Üç 422 kodunun adı | Sahip kararı değil; bu sürümün onay satırıyla kesinleşir (§12 r4) |
| CT önerisi 2 | `runVersion` ilk değeri 1, `RunCreated` 0 → 1 | Sahip kararı değil; bu sürümün onay satırıyla kesinleşir (§4 r4) |

Bu revizyonda sahibe yeni soru doğmadı. İki CT önerisi onaylayıcının önüne paketle birlikte gelir; onaylayıcı başka bir ad ya da başka bir ilk değer isterse bu ayrı revizyondur.

**r4 — r3 inceleme bulgularının kapanış tablosu (her bulgu origin/main `2cea20b67` koduyla ve donmuş sözleşmeyle doğrulandı):**

| Bulgu | Önem | Doğrulama | Kapanış (r4) | Yer |
|---|---|---|---|---|
| F-1 | ORTA | Doğru. `Features/Mrp` altındaki 14 dosyada kalıcı run kaydı ve run okuma ucu yok; tek GET ucu önizleme (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MrpCalculationController.cs:9-29`). Sözleşme §4 `mrp.runs.read` için "run ve bağ görüntüleme" der; r3'te bu okuma hiçbir dilimde ve ölçütte değildi | İki okuma ucu (liste, ayrıntı) DL-2 kapsamına alındı; kapsam dışı boş 404, izinsiz 403; AC-BR16 ve testi | `Teslim dilimleri`, §11, §14 r4, §15 r4, AC-BR16, §17 r4 |
| F-2 | ORTA | Doğru. r3 §12 tablosunda üç ret nedeni ve `Completed` run iptali yoktu; sözleşme §3'te `Completed` durumundan tek geçiş sistem geçişidir (`ResultUntrusted`); PlanningService kaynak kodunda hata kodu sabiti yok | D-1: üçü de 422, her biri kendi koduyla (adlar CT önerisi). D-2: `Completed` iptali 409 `RUN_STATE_CONFLICT` | §12 r4, §13 r4, AC-BR17, §17 r4 |
| F-3 | ORTA | Doğru. r3'te §11 ve §18 "başlamaz", §17 "kabul sayılmaz" diyordu; MOD-0188 AC-D30, AC-D31, AC-D34 ve AC-D37 kalıcı bağ istiyordu ve kodda kalıcı bağ yok: döngü gerçekti | Ortak kanıt bölüşümü iki pakette aynı cümleyle yazıldı; DL-2 başlama koşulu "MOD-0188 DL-3 seam kanıtları yeşil"; gerçek Mongo karışma ve kapsam iptali testleri AC-BR18 | `Teslim dilimleri` r4, §11, §17 r4, §18, AC-BR18 |
| F-4 | DÜŞÜK | Doğru. Sözleşme §5'te `runVersionBefore` / `runVersionAfter` tamsayı; MOD-0188 emsali 0'dan başlar (`services/Diten.PlanningService/src/Diten.PlanningService.Domain/Features/DemandPlanning/DemandRevisionDraft.cs:197`) | İlk değer 1, `RunCreated` 0 → 1 (CT önerisi); AC-BR05'e r4 cümlesi | §4 r4, AC-BR05, §21 r4 |
| F-5 | DÜŞÜK | Doğru. r3'te sistem aktörü kuralı yalnız §14 cümlesindeydi; AC-BR01…AC-BR15 içinde ret vakası yoktu | AC-BR09'a bağsız, seri dışı ve başka revizyonlu sistem okumasının reddi eklendi; sabotaj testi | AC-BR09, §13 r4, §17 r4 |
| F-6 | DÜŞÜK | Doğru. Kayıt 2026-11-30-02 madde 1 Q-2 yalnız dilim numarası ve kapsam verir, sıra yazmaz; DL-4 yalnız DL-1'e dayanır | "Sıra karardaki gibidir" cümlesi kaldırıldı, bağımlılıklar yazıldı; onay satırı notu kod yetkisini DL-2 ile sınırlar | `Teslim dilimleri` r4, künye `status_note`, §18 |

## 21. Audited Events

Dar dilimdeki lead time oluşturma, yeni sürüm, incelemeye gönderme, bağımsız onay ve gerekçeli ret komutları; aktör, Tenant/LegalEntity, SKU × Warehouse, geçerlilik, önce/sonra sürüm ve kararı işlem-içi değiştirilemez yerel izde tutar (`c` yolu, geçici). Audit yazılamazsa parametre/karar yazılmaz; her komut için sabotaj kanıtı gerekir. Bu merkezi audit değildir: `BL-501 bekliyor`, geldiğinde yerel iz kaldırılmaz. Onaylı izin anahtarları §14'tedir; runtime kaydı ve HTTP/UI bu dar dilimin dışında kalır. `RunCreated`, `RunStopped`, `ProposalApproved`, `ProposalHandedOff` bu dilimde yetkili yazma komutu değildir; bunların audit ve canlı sözleşme kararı ayrıca gerekir. MDM iletici kodu kopyalanmaz, BL-501 arayüzü uydurulmaz.

**r2 — run denetim eylemleri (bound-run 1.0.0 §5, K-6):**

| Yazma / geçiş | Olay adı | Yol | Not |
|---|---|---|---|
| Run oluşturma + bağ (`mrp.runs.create`) | `RunCreated` | `c` (yerel, işlem-içi, geçici); `BL-501 bekliyor` | `auditId` = `bindingAuditId`; denetim yazılamazsa run yok |
| Kullanıcı iptali (`mrp.runs.cancel`) | `RunStopped` (`stopReason` = `Cancelled`, gerekçe) | `c`; `BL-501 bekliyor` | Gerekçe zorunlu |
| Sistem: askıya alma / sürdürme | `RunSuspended` / `RunResumed` | `c`; `BL-501 bekliyor` | `actorId` servis kimliği |
| Sistem: tamamlama | `RunCompleted` | `c`; `BL-501 bekliyor` | Kontrol noktası 3 |
| Sistem: durdurma | `RunStopped` (`DemandInvalidated`, `ScopeRevoked`, `IntegrityFailed`) | `c`; `BL-501 bekliyor` | |
| Sistem: güvenilmez sonuç | `RunResultUntrusted` | `c`; `BL-501 bekliyor` | Uygulanmamış öneriler bloklu |

Yukarıdaki "`RunCreated`, `RunStopped` … bu dilimde yetkili yazma komutu değildir" cümlesi r1 dar dilimi için doğrudur. DL-2 ile `RunCreated` ve kullanıcı iptalindeki `RunStopped` yazma komutu olur; diğer dört ad sistem geçişidir. `ProposalApproved` ve `ProposalHandedOff` bu revizyonun konusu değildir. Her yeni `c` izi `tests/architecture/audit-ledger/Diten.PlanningService.md` defterine ve sabotaj kanıtına bağlanır; merkezi audit gelince yerel iz kaldırılmaz. **r3 — Kapandı (kayıt 2026-11-30-02, A-5):** sözleşme §5 denetim alan tablosu sahip tarafından uygun bulundu: kişi yalnız UUID ile yazılır (ad / e-posta yok), talep satırı ve miktar yazılmaz; liste AC-BR11 ile ölçülür. Anlık hesap (önizleme) ucu yazma komutu değildir ve run denetim olayı üretmez (Q-4, AC-BR14). **r4:** Kalıcı run okuma uçları (`GET /api/v1/mrp/runs`, `GET /api/v1/mrp/runs/{runId}`) yazma komutu değildir ve denetim olayı üretmez (AC-BR16). `RunCreated` kaydının `runVersionBefore` / `runVersionAfter` değerleri 0 / 1'dir (§4 r4, AC-BR05). `Completed` run'a reddedilen iptal isteği geçiş değildir: `RunStopped` yazılmaz (AC-BR17). Reddedilen sistem okuması `RunResumed` yazmaz (AC-BR09 r4).

## 22. Değişiklik günlüğü

- **r4 (2026-11-30) — r3 inceleme bulguları ve D-1 / D-2 kararları, taslak.** Yazar: module-pack-author ajanı (Claude, WMS CT oturumu); onaylayıcı: Beste (yazar ≠ onaylayıcı). Kaynak: r3 bağımsız incelemesi `docs/records/reviews/MOD-0189/2026-11-30-2cdf4778.md` (KOŞULLU, F-1…F-6); sahip kararları `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §2 (D-1, D-2; Beste); `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN (değişmedi); ölçüm tabanı origin/main `2cea20b67`. Değişenler: künye (`revision`, `status_note`); başlık notu; `Teslim dilimleri` (DL-2 adı; r4 bağımlılık / sıra ve onay satırı notu paragrafları; r3 sıra cümlesi kaldırıldı); §4 (r4: ilk değer; r3'ün T-2 cümlesi yerine); §11 (DL-2 ve DL-3 satırları); §12 (r4 tablosu; r3'ün T-1 cümlesi yerine); §13, §14 (okuma uçları), §15, §21 (r4 cümleleri); §16 (AC-BR05 ve AC-BR09'a r4 cümleleri; yeni AC-BR16, AC-BR17, AC-BR18); §17 (r4 testleri; r3 sıra cümlesi yerine ortak kanıt cümlesi); §18 (r4 kapıları); §20 (T-1, T-2, A-8 satırları; r4 durum tablosu; kapanış tablosu). r1 metni ve r2 / r3'ün AC-BR01…AC-BR15 metni silinmedi; AC-BR05 ve AC-BR09'a yalnız ekleme yapıldı. r3 metni: commit `94735a81e`, LF sha256 `2cdf4778aae772373175938794d1203ff7998c352f0fa254901c49c033e0f578`; onay satırı almadı. Kimlik ön kontrolü 2026-11-30'da yeniden koşuldu: OK. Sahibe yeni soru yok; CT önerisi olarak işaretli iki madde (üç 422 kod adı; `runVersion` ilk değeri) onayla kesinleşir; teknik tasarım notları A-1…A-4, A-7, A-8, T-3 (§20).
- **r3 (2026-11-30) — Demand v2 sahip kararları, taslak.** Yazar: module-pack-author ajanı (Claude, WMS CT oturumu); onaylayıcı: Beste (yazar ≠ onaylayıcı). Kaynak: `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` madde 1 (commit `11a00dba2`; Q-1…Q-4, A-5), sorular ve gerekçeler `docs/records/decisions/2026-11/demand-v2-open-questions-plain-2026-11-27.md`; `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN (değişmedi); ölçüm tabanı origin/main `2cea20b67`. Değişenler: künye (`revision`, `status_note`); başlık notu; `Teslim dilimleri` (yeni bölüm, Q-2: DL-1…DL-4; DL-R1 → DL-2, DL-E1 → DL-3, DL-E2 → DL-4); §4 (Q-1); §11 (dilim adları, r3 kapanış cümlesi); §12 (Q-3 tablosu); §13 (Q-3 atfı); §14 (Q-4; Q-5 atfı; dilim adı); §16 (AC-BR13…AC-BR15); §17 (r3 testleri); §18 (A-5 kapandı; r3 kapıları); §19 (plan hizalaması notu); §20 (seçenek tablosu satırı; r3 durum tablosu); §21 (A-5; dilim adı). r2'deki dört açık soru cümlesi kapanış cümlesiyle değiştirildi; r1 metni ve AC-BR01…AC-BR12 metni değişmedi. r2 metni: commit `103c6b2fe`, LF sha256 `923d5fc8d4db438b8cf77df9211061fbb79e0c90bceae09d9bb1293b9f7c2a5d`; onay satırı almadı. Kimlik ön kontrolü 2026-11-30'da yeniden koşuldu: OK. Sahibe açık soru yok; teknik tasarım notları A-1…A-4, A-7, A-8, T-1, T-2 (§20 r3).
- **r2 (2026-11-25) — bound-run 1.0.0 uyumu, taslak.** Yazar: module-pack-author ajanı (Claude, WMS CT oturumu); onaylayıcı: Beste (yazar ≠ onaylayıcı). Kaynak: `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN ve `docs/records/decisions/2026-11/mod0188-demand-v2-field-names-owner-decisions-01.md` K-1…K-12 (commit `66b165806`); ölçüm tabanı HEAD `d4377ac56`. Eklenenler: künye `approval_status`, `revision`, `status_note`; başlık notu; §4, §11, §12, §13, §14, §15, §16 (AC-BR01…AC-BR12), §17, §18, §20 ve §21 sonlarına r2 paragrafları; bu bölüm. r1 metni silinmedi, r1 kabul maddelerinin anlamı değişmedi. Kimlik ön kontrolü 2026-11-25'te yeniden koşuldu: OK. Açık sorular: §4 (`runVersion` ↔ teknik `Version`), §11 (dilim tablosu ve numaralar), §12 (hata kodları / HTTP durumları), §14 (anlık hesap ucunun izni), A-1…A-8.
- **r1 (HEAD `d4377ac56`'daki metin, LF sha256 `0551b33af99ea26c59d563dbca23dc0be8b8e2b996bd2f2216da30ef7ffcd511`)** — Ali onaylı dar dilim ve PR #160 takip dilimi (§18). Revizyon etiketi r2 ile geriye dönük verildi.
