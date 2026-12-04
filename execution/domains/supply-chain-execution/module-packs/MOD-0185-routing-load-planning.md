---
id: MOD-0185
name: Routing & Load Planning
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: slim
data_mode: server
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r4d (2026-12-04) — r4c dar bakışı docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md (UYGUN; F-1, F-2 DÜŞÜK) ve kararlar docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md YY-1…YY-3, YY-6, YY-7 işlendi; günlük §32.15. YY-1 / YY-7: Ali XMC-001'i onayladı (O-185-15 kapandı) — rol şablonu LoadPlanner (görünen ad Yük planlama), içerik tam olarak supplychain.loads.read, supplychain.loads.create, supplychain.loads.transition; şablonu Auth kulesi kendi paketinde yazar ve Ali onaylar, bu paket Auth kodu yazmaz; kiracı modülü aldığında uygulanır, var olan kiracıları Auth kulesi ölçer; Auth sırasında önce LoadPlanner, sonra SupplierEvaluator, ikisi de Auth'taki mevcut iki işten sonra; RT'nin kabulü ve sabotajı Auth paketindedir. YY-2: şablon yalnız modülün kendi anahtarlarını verir; carriers.read, shipments.read ve auth.users.lookup elle atanır; TT-3 geçersiz. YY-3: geçmişte kim — işlemi yapanın görünen adı kayıt anında loads_audit satırına anlık kopya olarak yazılır (kaynak JWT given_name / family_name, SupplyChain emsali SupplyChainCentralAuditScope.ActorDisplayName), queryLoadHistory actorDisplayName döndürür, eski satırda kısa kimlik; display-label / auth.users.lookup çözümü düştü; e-posta yazılmaz. YY-6 (dar bakış F-1, F-2): sayfasız / sayfalı total ve filteredTotal anlamı T-5 ve T-3'te. DL-2 kuralları ve kabul ölçütleri (§31) bayt bayt değişmedi. status ve approval_status değişmez (S-49). Kimlik ön kontrolü 2026-12-04: OK. r4c (2026-12-04) — r4b (LF sha256 c9da85dd…38023d74) bağımsız incelemesi docs/records/reviews/MOD-0185/2026-12-04-c9da85dd.md (KOŞULLU; 0 ENGEL, F-1…F-2 ÖNEMLİ, F-3…F-8 DÜŞÜK) incelemenin önerileriyle kapatıldı; günlük ve kapanış §32.14. VV-1 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md, Beste): dışa aktarma CSV + Excel — exportLoads format=csv (varsayılan) ve format=xlsx verir, ortak liste bileşeni değişmez; künye, 32.0, LU-25, T-8, 32.8 ve onay notu önerisine işlendi. F-1: XLSX yolu LUC-25 ve LUC-26 kabul ve sabotajlarında. F-2: S-LUC-15c, S-LUC-25g, S-LUC-26e izin kapısı sabotajları. F-4: Loads hata zarfı ortak dışa aktarma hata gövdesinden bilinen sapma (annex :111). F-5: sözleşme satır numaraları düzeltildi, T-3 annex :195. F-6: semver gerekçesi üretim istemcisi olmamasına dayanır, 3.6.0 yalnız biçim emsali; 32.8 R185-C04 dış tüketici yok beyanı. F-7 (CT kararı): sayfasız ama search / orderBy / orderDir taşıyan queryLoads eski biçimi döndürür, total süzme sonrası sayı, filteredTotal yok. F-8: 32.8 kayıtları adıyla anar. DL-2 kuralları ve kabul ölçütleri (§31) bayt bayt değişmedi. status ve approval_status değişmez (S-49). Kimlik ön kontrolü 2026-12-04: OK. r4b (2026-12-04) — sahip ve CT kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md TT-1…TT-6 işlendi; günlük §32.13. TT-1: gelecek occurredAt payı 5 dakika — sunucu saati + 5 dakikaya kadar kabul, ötesi 400 INVALID_REQUEST; ekran aynı payı tarayıcı saatiyle uygular (O-185-13 kapandı). TT-2: sunucu taraflı dışa aktarma DL-3'e girdi — yeni okuma exportLoads (aday ad; GET /loads/export), listenin arama, sıralama ve süzgeçleriyle eşleşen bütün satırlar; kiracı ve izin sınırı liste ile aynı (supplychain.loads.read); en çok 50 000 satır (ortak ListExport yapı bloğu), fazlası 413 EXPORT_TOO_LARGE; başlıklar 7 dilde; CSV enjeksiyonu koruması ortak yazıcıdan; P-5'e T-8; ikinci Gateway rotası integration-agent işi (O-185-14 kapandı; Excel biçimi O-185-17, sahibi Beste). TT-3: auth.users.lookup rol şablonu RT'ye girer, elle atama da geçerli (O-185-16 kapandı). TT-4 / TT-5: P-5 küçük sürüm, gerekçeli istisna; numara 3.9.0, sıra 3.6.0 → 3.7.0 → 3.8.0 → 3.9.0 (O-185-4, O-185-5 kapandı). TT-6: RT DL-3 içinde ayrı kapılı alt madde kalır. r4 onaylanmadı; tek onay satırı r4b baytlarına bağlanır. DL-2 kuralları ve kabul ölçütleri (§31) bayt bayt değişmedi. status ve approval_status değişmez (S-49). Kimlik ön kontrolü 2026-12-04: OK. r4 (2026-12-04) — r3 bağımsız incelemesi docs/records/reviews/MOD-0185/2026-12-04-1feda2ad.md (KOŞULLU; F-1…F-8) ve sahip kararları docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-02.md SS-1…SS-11 (Beste) işlendi; bulgu kapanışı ve günlük §32.12. DL-3 büyüdü: SS-1 yük planının durum geçmişi (kim, ne zaman, hangi durumdan hangisine) ve iptal notları ekranda — sözleşmede geçmişi döndüren okuma yok, yeni okuma queryLoadHistory P-5'e girer; SS-2 occurredAt için gelecek tarih yasak, geçmiş serbest, ekranda ve serviste 400 INVALID_REQUEST (saat kayması toleransı O-185-13, sahibi Beste); SS-3 yalnız boşluktan oluşan not geçersiz (O-185-10 kapandı); SS-4 + SS-11 elle atama geçerli kalır, modül rol şablonu ayrı alt madde RT (§32.11; Auth değişikliği, XMC-001, Ali'nin yazılı onayı açık kapı; RT DL-3'ün geri kalanını bekletmez); SS-5 tek r4 onay satırı DL-2 + DL-3'ü kapsar, r2 satırı approvals.tsv:121 (02ac2e24) bırakılır; SS-6 bağımsız UI doğrulaması DL-3 kabulüyle kapanır (O-185-8 kapandı); SS-7 yük planları listesi sunucu taraflı sayfalı, künyede data_mode: server, queryLoads sayfalama P-5'e girer; SS-10 P-5 sınıfı ve numarası bu CT'nin kararı — r4 önerisi SHIPMENT-BUNDLE 3.9.0, gerekçeli istisnayla küçük sürüm (O-185-4, O-185-5). Ölçüm origin/main 600d5ec27: sözleşme 3.5.1; atıf yapılan Loads, Web, sözleşme, annex ve Gateway dosyaları r3'ün ölçtüğü 9ecce653c ile bayt bayt aynı. DL-2 kuralları ve kabul ölçütleri (§31) bayt bayt değişmedi. status ve approval_status değişmez (S-49). Kimlik ön kontrolü 2026-12-04: OK. r3 (2026-12-03) — D-15 (K-043) yük planı durum geçişi ekranı: yeni dilim DL-3 (§32). Sahip kararı docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01.md (Beste, docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-09.md NN-1…NN-5; devam kararı -11.md PP-3). NN-1: seçenek B — DL-2'den sonra ayrı DL-3, /SupplyChain/Loads listesinde satır eylemi CHANGE_STATUS. NN-2: iptalde ek onay penceresi ve zorunlu not, ekranda ve serviste; servis kuralı yayımlı Loads annex'ine yeni bir iş kısıtı ekler (annex :15, :193), bu yüzden DL-3 kendi SHIPMENT-BUNDLE sürümünü ister — 3.8.0'dan sonraki ilk küçük sürüm, numara ve sınıf CT kararı, ret kodu var olan 400 INVALID_REQUEST, yeni hata kodu yok (§32.4). NN-3: occurredAt geçmiş tarih alır, varsayılan formun açıldığı an; gelecek tarih ve alt sınır yasağı eklenmez (annex loads-semantics-v3.1.0.md:151 ve §22 ile hizalı). NN-4: geçiş yapan rol supplychain.carriers.read ve supplychain.shipments.read alır; yeni anahtar yok. NN-5: DL-3'ü merkez geliştirir. ROOT-UI-01 DL-3'e bağlandı (§29 boşluk 2, §30.1, §30.5 ve §31.3 notları). DL-2 kapsamı, §31.1–§31.9 ve §31.2 (MOD-0187 DL-2 ile tek PR, tek 3.8.0 yaması) değişmez. status ve approval_status değişmez (S-49; gerekçe §32.0). Kimlik ön kontrolü 2026-12-03: OK. r2 (2026-11-30) — closes the independent review docs/records/reviews/MOD-0185/2026-11-30-27ac8bca.md (KOŞULLU; F-1…F-5) of r1 (LF sha256 27ac8bcaa911bacdc6458f0c202ed93a17dfe2c27fe748cad7a108539e4b911c); closure table and change log in §31.9; every finding re-measured on origin/main e51672524. F-1: one combined delivery (CT decision 2026-11-30) — MOD-0185 DL-2 is the second part of the MOD-0187 DL-2 work package and lands in the same PR, which carries the single SHIPMENT-BUNDLE 3.8.0 patch and both ContractErrorCodes.cs removals; the patch owner is the MOD-0187 DL-2 work package; contract order 3.5.1 → 3.6.0 → 3.7.0 → 3.8.0 (§31.2). F-2: a nil X-Correlation-Id is never a root — createLoadPlan refuses it with 400 INVALID_REQUEST (new LR-10, LC-10 with S-LC-10; loads-semantics-v3.1.0.md :115, :178, :209 are bound to one rule in v3.2.0, L-4). F-3: the BL-501 central audit row carries the request's trace, loads_audit the load's root (§31.6, LC-11). F-4: annex v3.1.0 is published (owner decision and CT ACCEPTED, 2026-09-26) although its header and three contract descriptions still read candidate / Publication HELD; v3.2.0 and L-1 correct the wording. F-5: the two Web tests that assert the exact text LR-9 changes are named in §31.6. Also corrected while measuring: L-1 operation attribution, L-2 line numbers, L-4 adds :213, CreateLoadPlanCommand → CreateLoadCommand. O-185-1 and O-185-2 closed (docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md item 3; CT 2026-11-30). No new owner question. status and approval_status unchanged; r1 is described in §31.8. Identity preflight re-run 2026-11-30: OK."
status_note: "2026-09-18 explicit user Phase1.5, promotion and bounded mock-first DEV approval; effective section28 supersedes historical proposals. Pending-only outbox; no operational rollout. Tenant UI scope (list + create) owner-approved 2026-10-04 (section 30); UI DEV released to R-4b; independent UI VER open. r1 (2026-11-27, §31: correlation root behind the Gateway, option C; slice DL-2) was reviewed KOŞULLU on 2026-11-30; r2 (2026-11-30, §31.9) closes F-1…F-5: ready-for-dev / approval_status pending — needs a narrow re-review (CT-APR-02) of r2 and a CT-APR-01 row before code; that approval covers DL-2 only. DL-2 is the second part of the MOD-0187 DL-2 work package: one PR carries both modules and the single SHIPMENT-BUNDLE 3.8.0 patch (§31.2); it merges only after 3.5.1, 3.6.0 (MOD-0186 DL-6) and 3.7.0 (MOD-0183 DL-5) are on its line. r3 (2026-12-03, §32: D-15 yük planı durum geçişi ekranı, dilim DL-3; Beste NN-1…NN-5): ready-for-dev / approval_status pending — r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı CT-APR-01 satırı (yazan bestepullukcu-alt, onaylayan Ali / GMG-ERP) olmadan DL-3 kodu yazılmaz. DL-3 kodu en erken DL-2 PR'ı (3.8.0) birleştikten ve DL-3'ün sözleşme sürümü (3.8.0'dan sonraki ilk küçük sürüm) CT tarafından numaralanıp yazıldıktan sonra başlar; geliştiren merkezdir. r4 (2026-12-04, §32.12; Beste SS-1…SS-11): ready-for-dev / approval_status pending — r4 dar bağımsız inceleme (CT-APR-02) ve r4 baytlarına bağlı tek CT-APR-01 satırı (yazan bestepullukcu-alt, onaylayan Ali / GMG-ERP) ister; o satır DL-2 ve DL-3'ü birlikte kapsar (SS-5), bu yüzden yukarıdaki that approval covers DL-2 only ve r3 bağımsız inceleme cümleleri r4 ile geçerliliğini yitirir; r2 satırı (approvals.tsv:121) bırakılır, DL-2 de r4 onayını bekler. DL-3 kodu yine DL-2 PR'ı (3.8.0) birleştikten ve P-5 (r4 önerisi 3.9.0) CT kararıyla yazıldıktan sonra başlar; alt madde RT (modül rol şablonu, Auth) ayrıca Ali'nin yazılı XMC-001 onayını bekler. r4b (2026-12-04, §32.13; TT-1…TT-6): r4 onaylanmadan r4b onun yerine geçti — ready-for-dev / approval_status pending; tek CT-APR-01 satırı r4b baytlarına bağlanır ve DL-2 + DL-3'ü kapsar, önce r4b dar bağımsız inceleme (CT-APR-02). P-5 = SHIPMENT-BUNDLE 3.9.0, küçük sürüm (TT-4, TT-5); DL-3 sunucu taraflı dışa aktarmayı da taşır (TT-2); DL-3 kodu yine DL-2 PR'ı birleştikten ve 3.9.0 yaması yazıldıktan sonra başlar. r4c (2026-12-04, §32.14): r4b incelemesi KOŞULLU (F-1…F-8) kapatıldı; dışa aktarma CSV + Excel (VV-1); tek CT-APR-01 satırı r4c baytlarına bağlanır (DL-2 + DL-3; RT ayrı kapılı), önce r4c farkına dar bakış (CT-APR-02). r4d (2026-12-04, §32.15; YY-1…YY-3, YY-6, YY-7): r4c dar bakışı UYGUN; RT ve geçmişteki kişi adı değiştiği için tek CT-APR-01 satırı r4d baytlarına bağlanır (DL-2 + DL-3; RT'nin şablonu Auth kulesinin paketindedir), önce r4d farkına dar bakış (CT-APR-02)."
owner: supply-chain-execution / control-tower
branch: feature/mvp6-logistics
started: 2026-09-15
target: 2026-09-30
form_field_count: 7
---

# MOD-0185 — Routing & Load Planning

> **Effective authority: §28.** Historical draft/HELD statements below are retained as design history and superseded for the approved bounded scope. Published SHIPMENT-BUNDLE2.0.0 + Loads annex are frozen authority; no contract edits in DEV.

> **Identity gate:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0185 --name "Routing & Load Planning"`
> returned `OK` again on 2026-09-17 against Blueprint 8.1 and the module ID registry.
>
> **Execution gate:** `status: draft`; no runtime code, scaffold or dispatch is authorized.

## 1. Module Summary

MOD-0185 owns route stops and load-plan lifecycle that groups MOD-0183 shipments under a MOD-0184 carrier.
Its first prospective slice is backend/contract only and conforms to `SHIPMENT-BUNDLE` v1.

## 2. Ownership and Boundaries

**Owns:** load identity/number, carrier and shipment references, transport mode, ordered stops, planned departure and
Draft→Planned→Tendered→Accepted→Dispatched→Completed lifecycle.

**Consumes:** MOD-0184 carrier; MOD-0183 shipment references; existing frozen **WAREHOUSE-OUTBOUND** as upstream context only (see §21; no direct receiving/ingress authority).

**Does not own:** Carrier/Shipment aggregates, warehouse pick/pack/trigger, inventory truth, POD, return or claim.

## 3. Owned Objects

| Object | Purpose |
|---|---|
| `LoadPlan` | Shipment grouping, carrier, mode and current lifecycle |
| `LoadStop` | Ordered pickup/delivery/return reference |
| Commands | Create load and transition lifecycle |
| Queries | List load plans; no by-ID GET in frozen contract |
| Events | Load created/planned/tendered/accepted/dispatched/completed/cancelled |

## 4. Entity Fields

`LoadPlan` carries server UUID, server-resolved TenantId and request-borne, MDM-validated LegalEntityId, unique `LoadNumber`, required `CarrierId`,
one or more `ShipmentIds`, `Mode`, UTC `PlannedDepartAt`, at least two ordered stops, status/version and audit fields.
`LoadStop` contains positive unique sequence, opaque location reference and Pickup/Delivery/Return action.

## 5. Repo Scope

The exact prospective file allowlist is §25. No broad service/features wildcard, generated documentation
or shared composition edit is authorized. This PREP lane edits this pack only for this module.
Frozen contracts remain read-only. Future DEV requires explicit pack and shared-file release.

## 6. Protected Paths

- `.antigravity/**`, gateway routes, shared registrations, archive/frontend shells.
- Carrier and Shipment persistence/features and every other domain service.
- Frozen contracts and central Warehouse/Supplier contracts.
- Any inventory balance, reservation or warehouse trigger implementation.

## 7. Dependencies

| Dependency | State | Rule |
|---|---|---|
| MOD-0184 Carrier | Required before runtime | Carrier must exist and be Active; contract/reference only |
| MOD-0183 Shipment | Required reference | Eligible shipment states only; no shipment SoR mutation |
| `SHIPMENT-BUNDLE` v1 | Frozen | Load schema, transitions, event and mock authority |
| SHIPMENT-BUNDLE 3.8.0 + Loads annex `loads-semantics-v3.2.0.md` (r1, §31.2; r2: one patch shared with MOD-0187, owned by the MOD-0187 DL-2 work package) | Not written; proposal and patch are MVP-6 CT work, written before DL-2 development and checked with `git apply --check` (LC-9). Number and grouping are set (Beste 2026-11-27, `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` item 3; CT 2026-11-30: one combined delivery). Versions before it, measured 2026-11-30 (§31.2 P-1…P-4): `origin/main` `e51672524` is 3.5.0; 3.5.1 (MOD-0183 DL-8) is on the MVP-1 line only; 3.6.0 (MOD-0186 DL-6) has a tracked patch, not applied; 3.7.0 (MOD-0183 DL-5 intake) is not written | DL-2 does not merge before 3.5.1, 3.6.0 and 3.7.0 are on the line it merges into, in that order, and merges only together with MOD-0187 DL-2, in the one PR that carries the 3.8.0 patch (§31.2); single writer MVP-6 CT; this pack touches no contract file |
| r3, DL-3: SHIPMENT-BUNDLE'ın 3.8.0'dan sonraki ilk küçük sürümü (P-5) + Loads annex'inin v3.2.0'dan sonraki sürümü (aday ad `loads-semantics-v3.3.0.md`) — iptal geçişinde zorunlu not (NN-2, §32.4). **r4:** P-5 ayrıca gelecek `occurredAt` yasağını (SS-2), `queryLoads` sayfalamasını (SS-7) ve yeni okuma `queryLoadHistory`'yi (SS-1) taşır. **r4b:** P-5 ayrıca sunucu taraflı dışa aktarma okuması `exportLoads`'u taşır (TT-2) | Yazılmadı. r4 ölçümü (2026-12-04, `origin/main` `600d5ec27`): `info.version` 3.5.1; 3.6.0, 3.7.0, 3.8.0 atanmış ve yazılmamış; SHIPMENT-BUNDLE için 3.8.0 üstünde atanmış numara yok. Sınıf, numara ve yama bu CT'nin kararıdır (SS-10); **karar (r4b): 3.9.0, gerekçeli istisnayla küçük sürüm** (TT-4, TT-5; `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md`; §32.4). Yama 3.8.0 sonucunun üstüne yazılır ve `git apply --check` ile ölçülür | DL-3 birleşmez: DL-2 PR'ı (3.8.0) DL-3'ün birleşeceği hatta değilken ve P-5'in yaması CT kararıyla numaralanıp yazılmadan. 3.8.0 ve §31.2 değişmez; DL-3 o sürüme binmez. r4b: r4'ün O-185-13 kapısı kalktı (TT-1: 5 dakika pay); geçmiş ve dışa aktarma okumalarının iki Gateway rotası `integration-agent` işidir (§32.2 LU-23) |
| Warehouse outbound | Frozen read-only upstream seam exists | No inbound return, receiving or automatic ingress implied; see §21 |

## 8. Runtime Constraints

Prospective runtime is tenant/legal-entity scoped, idempotent and event-backed. UUID correlation propagates unchanged
from command to load lifecycle events. Terminal Completed/Cancelled loads cannot transition. This draft grants no
runtime code authority.

## 9. Layout & Shell Contract

`shell: none`; no frontend or DataTable work.

## 10. Backend File Convention

Prospective root: `Features/Loads/` with the standard Commands, Queries, separated handler folders, Validators and
`LoadModels.cs`. Repository and outbox logic must preserve tenant predicates and atomic transitions.

## 11. Frontend File Contract

Not applicable; any planning UI requires a separate approved revision and golden reference decision.

## 12. Validation Rules

Historical draft business proposals below; exact frozen schema and unresolved approvals are distinguished in §§22–24.

- Carrier reference is required and must resolve to Active MOD-0184 carrier.
- Shipment IDs are unique/non-empty and resolve through MOD-0183 without internal DB sharing.
- Stop sequence is unique, contiguous and starts at 1; at least one Pickup and one Delivery.
- Lifecycle accepts only the transition matrix frozen in `SHIPMENT-BUNDLE` v1.
- All mutations require correlation/idempotency headers; tenant/legal entity never comes from payload.

## 13. Failure Path to Verify

Unknown/inactive carrier, duplicate shipment assignment, invalid stop order and invalid lifecycle return deterministic
errors with correlation UUID and no partial writes/events; cross-scope resources return 404.

## 14. Authorization Convention

Prospective permissions: `supplychain.loads.read`, `.create`, `.transition`. Shared registration is integrator-owned.

## 15. Gateway / API Routing Decision

Use the `SHIPMENT-BUNDLE` `/loads**` surface. Gateway changes belong only to a later integration-agent WP.

## 16. Acceptance Criteria

- [ ] No runtime code exists while this pack is `draft`. — **⊘ SUPERSEDED** (pack :474 supersedes draft language; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Future implementation consumes verified MOD-0184 and MOD-0183 seams by contract. — **✅ MET** (`LoadReferenceTests.*`; Q151-02; G5 run; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Load commands/responses/events match frozen v1 examples and schemas. — **✅ MET** (live commands/responses (`LoadEventCorrelationTests.Live_responses…`) and all 7 event envelopes validate against `LifecycleEventEnvelope` — 2026-10-19; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Invalid transitions and duplicate assignment are atomic failures. — **✅ MET** (`LoadLifecycleTests.EverySourceTargetPair…`, `LoadConcurrencyTests.CompetingCreates…`; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [ ] The load's correlation root (the create's correlation) is preserved through all load events while later commands carry their own trace (r1, §31 LR-1, LR-3). — **↻ RE-MEASURE (r1)** (old evidence: `LoadEventCorrelationTests.Every_load_event_type_carries_the_root` (7/7 types, 2026-10-19); G5 run 6/6; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md` — measured with every transition sent under the root; under r1 re-measured by LC-3, LC-4 and LC-8)

## 17. Test Expectations

DCP-002 PASS, OpenAPI/mock validation, route/stop invariants, lifecycle matrix, idempotency, tenant isolation, RBAC,
outbox atomicity and dependency contract tests with MOD-0184/MOD-0183 mocks.

## 18. Ready-for-dev Checklist

- [x] Canonical ID/name passed DCP-002.
- [x] Frozen contract and MOD-0184/MOD-0183 dependency edges are explicit.
- [x] Backend-only slice and paths are bounded.
- [ ] MOD-0184 executable dependency gate is satisfied.
- [ ] Owner changed this draft to `ready-for-dev`.

## 19. Implementation Notes

**ASSUMPTION:** route optimization is deterministic ordered-stop planning in v1; maps, pricing, tender marketplace and
external optimization engines are follow-ups. This avoids inventing an external carrier/warehouse contract.

## 20. Follow-up Items

- Wait for MOD-0184 approval and executable seam before MOD-0185 runtime dispatch.
- Historical trigger-absence wording is superseded by §21: outbound exists; live ingress remains separate.
- Separate integration WP assigns load reference into Shipment and wires gateway/events.


## 21. NEXT-PREP-01 v1.0 — current authority, bounded outcome and consumed identities

This refinement supersedes imprecise scope/readiness/default claims in §§1–20. Earlier business rules
are draft proposals, not proof of frozen wire semantics. Status remains draft. No runtime file is writable
in this PREP lane; only this pack is modified for this module. Preparation is serial 0185→0186→0187.

Measured 2026-09-17: branch `feature/mvp6-logistics`, HEAD
`4a8d4d4b339528a88e6220fb8402e5a2c771136c`. Existing dirty publication, Carrier runtime/Program.cs,
0184 pack and records are protected inputs. No commit/push/stash. Current plan:
`docs/roadmap/plans/mvp6-development-plan-v4.0.md` §7; WP-MVP6 is intake, not runtime authority.
DCP-009 and inventory capability report §§15/21/22 establish ownership and contract-first/mock-first
execution; historical G3/en-son text does not block this spec preparation or authorize runtime.

Frozen authority `docs/analysis/contracts/shipment-bundle.openapi.yaml`: **info.version 1.1.0**,
**wire contractVersion v1**, base `/api/shipment-bundle`. Publication SHA-256
`ba9d85f086dd2bfc150c1818843fa22c5b00b0dba1948a57a3672e2529d9880f`.
Carrier annex SHA-256 `87557ef9f5b5a4427862effbece2bb528ebc1b95361c29416373709223021fee`.
That annex applies to Carrier, not Loads/Returns/Claims: no inherited permission to copy Carrier
error precedence, response headers, cross-correlation replay or 409 transition semantics.

`docs/analysis/contracts/warehouse-outbound.openapi.yaml` is FROZEN 1.0.0, wire v1, MOD-0178 owned.
Real operations: GET `/api/warehouse/outbound-shipments` (`listOutboundShipments`, status/warehouseId/cursor)
and GET `/api/warehouse/outbound-shipments/{outboundId}` (`getOutboundShipment`).
OutboundShipmentReadyEvent schema exists; it is not a POST ingress operation or a return receipt.
It exposes pick/pack-ready outbound lines, packages and shipTo; no inbound-return receiving, disposition,
stock posting or command acknowledgement. The bundle's historical WAREHOUSE-SHIPMENT-TRIGGER marker
is not proof of absent outbound contracts. Its correlation string/UUID, trusted LE and OAS3.1 nullable
cursor issues remain separate MOD-0183 integration GAPs; do not modify or silently work around them.
This module consumes Shipment's published seam, not that upstream event or Warehouse DB.

MOD-0183 bounded E4 is centrally accepted (2026-09-16 CT report). MOD-0184 has independent VER02/03
and published uptake, but bounded CT acceptance is separate (`mod-0184-ct-continuation-2026-09-17/README.md`).
Do not re-request already granted Carrier publication approvals or claim Carrier CT acceptance.
DocsPathGuard disposition is not a prerequisite for drafting these packs. Historical architecture14 PASS/4 FAIL
is not a fresh run, waiver or green gate. Future runtime sequencing follows plan v4.0 and explicit CT disposition.

## 22. Exact frozen operation and field parity

Only the following three operations belong to this slice. No GET-by-ID, edit/delete/bulk, new lookup,
paging/sorting/search, assignment command or integration endpoint may be invented.
Operation and schema names below are literal keys under `paths` / `components.schemas` in frozen YAML.

| Operation ID | Method / relative path after base | Declared statuses |
|---|---|---|
| `queryLoads` | GET `/loads` | 200 |
| `createLoadPlan` | POST `/loads` | 201, 404, 409, 422 |
| `transitionLoad` | POST `/loads/{loadId}/transition` | 200, 404, 422 |


Exact GET query parameters (all optional; not nullable unless specified):

- `status`: `{"$ref":"#/components/schemas/LoadStatus"}`.
- `carrierId`: `{"type":"string","format":"uuid"}`.

All command/nested input objects listed below have additionalProperties:false. Required absence and null
are distinct. No extra TenantId/LegalEntityId/version/audit/actor field is accepted.

| Schema.field | Required | Exact schema (not an invented validator limit) |
|---|---|---|
| `CreateLoadCommand.carrierId` | yes | `{"type":"string","format":"uuid"}` |
| `CreateLoadCommand.shipmentIds` | yes | `{"type":"array","minItems":1,"items":{"type":"string","format":"uuid"}}` |
| `CreateLoadCommand.mode` | yes | `{"$ref":"#/components/schemas/TransportMode"}` |
| `CreateLoadCommand.plannedDepartAt` | yes | `{"type":"string","format":"date-time"}` |
| `CreateLoadCommand.stops` | yes | `{"type":"array","minItems":2,"items":{"$ref":"#/components/schemas/LoadStop"}}` |
| `TransitionLoadCommand.targetStatus` | yes | `{"$ref":"#/components/schemas/LoadStatus"}` |
| `TransitionLoadCommand.occurredAt` | yes | `{"type":"string","format":"date-time"}` |
| `TransitionLoadCommand.note` | no | `{"type":["string","null"]}` |
| `LoadStop.sequence` | yes | `{"type":"integer","minimum":1}` |
| `LoadStop.locationReferenceId` | yes | `{"type":"string"}` |
| `LoadStop.action` | yes | `{"type":"string","enum":["Pickup","Delivery","Return"]}` |

`LoadStatus`, `TransportMode` and `Decimal` use frozen enums/patterns. Decimal is a **string** matching
`^-?\d+(\.\d+)?$`; it admits signed/zero values and gives no precision/scale cap. Positive quantity/amount
is a draft business condition (§24), not a JSON-schema fact. No binary float, rounding or invented length cap.
Optional string|null fields permit absence/null/empty unless an explicitly approved business decision says otherwise.
Optional arrays allow omission but **not null** and have no minItems/uniqueItems unless specified above.
Required string without minLength permits empty text; no blanket NotEmpty/trim rule.
Date-time accepts valid offsets, not only literal Z; UTC storage must preserve the instant. Past/future/time-order
restrictions are not in schema. UUID nil rejection and array duplicate rules cannot be copied from other modules.

Responses: `LoadListResponse` requires items,total,contractVersion. `LoadSummary` has **no required list**;
listed non-null property types do not imply their presence is schema-required. The implementation proposal
emits all summary properties for useful reloads, without rewriting the contract. `LoadResponse` must follow
its exact schema, including allOf where used. No outer data envelope; internal Response<T> is adapted at API.

Exact response schema: `{"type":"object","required":["loadId","loadNumber","status","idempotentReplay","contractVersion"],"properties":{"loadId":{"type":"string","format":"uuid"},"loadNumber":{"type":"string"},"status":{"$ref":"#/components/schemas/LoadStatus"},"idempotentReplay":{"type":"boolean"},"contractVersion":{"$ref":"#/components/schemas/ContractVersion"}}}`.

Frozen transition description (authority, no extra arrows):

> Izinli gecisler: Draft->Planned|Cancelled; Planned->Tendered|Cancelled; Tendered->Accepted|Cancelled; Accepted->Dispatched|Cancelled; Dispatched->Completed. Diger gecisler INVALID_LOAD_TRANSITION ile reddedilir.

Create success starts **Draft**. Same-state/new-key and all non-listed arrows are invalid; terminal
states have no outgoing arrow. Current-state check must be atomic; no request Version/If-Match exists.
Exact replay precedes new transition evaluation only after current auth/scope/schema checks, subject to
owner resolution of the replay policy below. List filtering uses only frozen parameters, not an invented detail query.

## 23. Errors, security, headers and replay — covered vs unresolved

Policy proposal: `[Authorize]` plus server-side `[HasPermission]`; actor tenant_user in validated tenant/LE context.
`supplychain.loads.read` for GET, `supplychain.loads.create` for create and `supplychain.loads.transition` for each transition (existing draft proposal; no shared catalog write).
No permission inferred from a valid token alone; test scoped actors independently from platform bypass.

| Case | Frozen fact / bounded requirement | Exact unresolved decision / acceptance oracle |
|---|---|---|
| Headers | GET and both POST require UUID X-Correlation-Id; POST key is string length1..128 | Nil UUID, duplicate header, parser/whitespace behavior, validation/auth ordering and fallback trace must be owner-bound for this family; no Carrier-default import |
| JWT + scope | Bearer; server-resolved tenant; LegalEntityId request-borne and MDM-validated fail-closed (R-2, SHIPMENT-BUNDLE 3.2.0); global JWT/header matching; no payload-selected scope | Security owner binds trusted claim names, missing/duplicate claim handling, scope-header validation and precedence. Test two tenants×two LEs and missing permission; all lookups fail closed |
| Missing/cross-scope target | POST create/transition declare404 NotFound; list declares200 only | Target code `LOAD_NOT_FOUND` exists in shared examples; reference-specific404 mapping/disclosure must be chosen; list no-leak filtering required |
| Schema / auth / persistence failure | Shared Error requires code/message/correlationId plus contractVersion:v1, details optional | GET lacks declared errors; POST lacks400/401/403/5xx (and415). Owner supplies exact status/code/header matrix and decides clarification vs versioned amendment before DEV |
| Duplicate / changed payload | Create declares409 Conflict; shared IDEMPOTENCY_KEY_REUSED example | Transition **does not declare409**; cannot substitute422 to conceal it or silently add409. Business duplicate code/error is separately unresolved |
| Lifecycle | Transition422 + INVALID_LOAD_TRANSITION frozen | Verify all source×target pairs and zero partial writes/events; create422 examples from other modules are not local business scenarios |
| Correlation | LifecycleEventEnvelope requires UUID equal to first command root, preserved in chain | Different-root subsequent mutation/replay response body/header/root semantics need owner decision; never hash/replace root or copy Carrier cross-root policy |
| Same key, same valid payload/root | idempotentReplay field exists | Proposal: durable original result, no new mutation/audit/event; create201/transition200 proposed but no dedicated replay status description. Owner confirms |
| Same key/payload, different correlation | Not specified for this family | Decide same-root restriction vs accepted retry trace policy consistent with immutable event root; exact failure status/code if denied required |
| Same key, different payload | Shared conflict example | Scope tuple, actor policy, canonicalization (decimal representations, order, null/omission), retention and transition response mapping must be approved |
| Concurrent same-key / lost response | Durable L3 and idempotency required | One committed entity/receipt/audit/event. After commit loss retry returns original receipt; before commit rollback leaves none. Uncertain commit never reported as definitely rolled back |

No new error code or undocumented status is declared resolved by this draft. Owner decision must attach
operation/schema pointer and a failing/passing scenario, then update or publish affected authority if necessary.
Error.code being open string is not permission to invent business policy. Required output schema stays plain Error;
Carrier no-details rule is not universal. Error correlation for invalid/missing header is currently undefined here.

Proposed internal key identity: (TenantId,LegalEntityId,operationId,targetId-or-create,key), durable success receipt,
no TTL until approved retention; auth validated before receipt access. These are **review proposals**, not defaults.
Replay tests must cover same key/same payload/same root; different root; changed payload; different tenant/LE/target;
parallel requests; postcommit response loss; original receipt after later lifecycle and restart. Invalid input
must not consume a success key; error retention/caching policy needs explicit owner confirmation.

## 24. Module-specific boundaries and exact owner decisions
**Reviewable first bounded DEV scope:** create Draft LoadPlan, list by status/carrierId and all frozen
transitions; scoped published Shipment/Carrier read adapters; immutable source-reference snapshot,
assignment constraint, local lifecycle audit/receipt/outbox. No route optimization engine, tender transport,
Shipment write or automatic dispatch. No separate Carrier/Supplier master. Active Carrier is the existing pack
business requirement; Carrier `GET /carriers?status=Active` is the only frozen read seam (no getCarrierById).
Resolve carrierId from that scoped list, verify mode against supportedModes; no database/internal-type sharing.
Shipment has GET `/shipments/{shipmentId}` and list; read the authoritative detail for every selected ID.
List absence/ambiguous ID, malformed data or dependency failure must not become a fabricated Active reference.

| Decision ID / accountable owner | Exact decision still required before runtime | Acceptance once bound |
|---|---|---|
| D185-01 business + contract | Define eligible Shipment status set (draft pack says only "eligible"); whether existing carrierId must match, mode compatibility, duplicate IDs and repeated stop sequences; confirm contiguous sequence1..N and Pickup+Delivery requirement beyond schema | Enumerate every ShipmentStatus accepted/rejected; mismatched carrier/mode; two same IDs; missing Pickup/Delivery; no local write on reject |
| D185-02 business + data | At what transitions recheck Carrier Active/Shipment eligibility? Authoritative read-at-command snapshot vs stronger guarantee: published seams have no lease/version compare API | Mock changes Active→Suspended or Shipment status between read/commit; result matches approved snapshot semantics. Cannot promise cross-aggregate serializability with HTTP GET alone |
| D185-03 business + data | Define assignment reservation state set, release on Cancelled, Completed and soft-delete; reassign/cancel races. No Shipment mutation is allowed | Two different keys/loads claim same shipment concurrently: at most one blocking assignment; loser approved conflict; lifecycle/release and reservation commit atomically |
| D185-04 contract/security | Resolve §23 full operation error/header/replay matrix, root propagation, remote403/404/timeout mapping, and action permissions | Recorded fixtures and real negative HTTP tests; transition409 amendment if chosen; no Carrier semantics leakage |
| D185-05 data/CT | Approve internal uniqueness for loadNumber, generator/retry, same-scope indexes and specific repository transaction; root event time/causation policy and local outbox with no publisher | Unique number collision retries without partial state; exactly one correct envelope per successful state change |

Proposed assignment design for D185-03: one load-owned constraint record keyed by tenant+LE+shipmentId
for the approved blocking states, in the same Mongo transaction as LoadPlan/receipt/audit/outbox.
This record is not stock, a Shipment shadow master or availability projection. No quantities or inventory
reservation are stored. A pre-check alone is insufficient; unique index/write-conflict arbitration is required.
Completed assignment history and immutable idempotency history are retained; release eligibility is not assumed.
Local transaction does not atomically freeze a remote Carrier or Shipment. Shipment.loadId/carrierId changes,
if later desired, require a separate approved integration contract/WP; they are not hidden in createLoadPlan.

## 25. Exact prospective DEV owned files and shared exception proposal

Effective DEV allowlist is approved by the user on 2026-09-18, limited by §28. Prefix S expands literally to
`services/Diten.SupplyChainService/src/Diten.SupplyChainService`.
No parent wildcard or another feature is writable. Only the following module paths are proposed:

`S.Domain/Features/Loads/` exact files:

- `LoadPlan.cs`
- `LoadStatus.cs`
- `LoadScope.cs`
- `LoadLifecycle.cs`
- `LoadAuditEntry.cs`
- `LoadMutationResult.cs`
- `ILoadRepository.cs`
- `LoadStop.cs`
- `LoadAssignment.cs`

`S.Application/Features/Loads/` exact files:

- `Commands/CreateLoadCommand.cs`
- `Commands/TransitionLoadCommand.cs`
- `Queries/GetLoadListQuery.cs`
- `Handlers/CommandHandlers/CreateLoadHandler.cs`
- `Handlers/CommandHandlers/TransitionLoadHandler.cs`
- `Handlers/QueryHandlers/GetLoadListHandler.cs`
- `Validators/CreateLoadValidator.cs`
- `Validators/TransitionLoadValidator.cs`
- `Validators/GetLoadListValidator.cs`
- `LoadModels.cs`
- `LoadRequestContext.cs`
- `LoadRequestFingerprint.cs`
- `ILoadReferenceReader.cs`
- `LoadReferenceSnapshot.cs`

`S.Api/Features/Loads/` exact files:

- `LoadsController.cs`
- `LoadContextMiddleware.cs`
- `LoadContractError.cs`

`S.Persistence/Features/Loads/` exact files:

- `LoadRepository.cs`
- `LoadSchema.cs`
- `LoadPersistenceRegistration.cs`
- `LoadOutboxStore.cs`
- `ILoadCommitProbe.cs`
- `NoOpLoadCommitProbe.cs`

`S.Infrastructure/Features/Loads/` exact files:

- `LoadReferenceReader.cs`
- `LoadPermissions.cs`
- `LoadPermissionAttribute.cs`
- `LoadOutboxWorker.cs` is **excluded**: no worker/publisher is authorized; no such file is to be created.

Tests prefix `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/`:
`LoadContractTests.cs`, `LoadLifecycleTests.cs`, `LoadIsolationTests.cs`, `LoadReplayTests.cs`,
`LoadConcurrencyTests.cs`, `LoadAtomicityTests.cs`, `LoadReferenceTests.cs`.
Probes prefix `services/Diten.SupplyChainService/tests/loads/`:
`runtime_probe.py`, `restart_probe.py`, `verify_evidence.py`.
No other test or historical evidence edits. DEV/VER report destinations must be separately assigned by CT;
this allowlist grants no new docs record writes. New files beyond this list require versioned scope review.

Existing shared file requiring **separate explicit authorization and single writer**:
`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs`.
Approved: register this module's scoped context/reference client and owned Persistence registration;
exact family-only middleware/model-error adapter. No outbox worker/publisher registration. Preserve existing Carrier branch and exclude
only approved module routes from broad Shipment middleware; never use naive prefix matching (e.g. loadsXYZ).
No health/JWT/CORS/Shipment worker/global error rewrite. No source edit made here.
Application assembly scans already find validators/handlers. Persistence extension reuses existing MongoClient
and database; no second client, cross-feature collection or service scaffold. Project references/configuration
changes are not assumed; if needed stop and extend owner allowlist explicitly. Existing base controller/entity
read-only reuse; family wire adapter cannot invoke Shipment-specific context/error policy accidentally.

Protect **every other repository path**, especially Program.cs until separately released, all existing Carrier/
Shipment/SourceIntake source/tests/evidence, all frozen contracts/annexes, .antigravity, gateway, registries,
DCPs, other packs/domains/services, shared permission registry, frontend/shells and shared outbox/DI files.
Generic CRUD cannot implement this atomic multi-document operation alone; module-specific repository exception
under REPO-001 is proposed with mandatory tenant+LE+soft-delete predicates, subject to Phase1.5 approval.
Gateway publication/shared permission seeding/live Event Bus transport are separate integration-owner WPs.

## 26. Transaction/event and verification contract (future acceptance)

Proposed durability L3: replica-set Mongo transaction, no standalone/in-memory fallback. Collections owned only
by this module: `loads`, `loads_receipts`, `loads_audit`, `loads_outbox`;
additional `load_assignments` for the approved constraint, never inventory reservations.
scope tenant+LE on entity/receipt/outbox/audit reads and mutations; soft-deleted aggregates excluded from
normal reads, no delete API. Internal Version CAS/retry revalidates state; no new client version/header.
Unique scoped business number, receipt identity and eventId indexes; assignment/entitlement unique identity
where applicable. Number format/generation and retention are owner decisions, examples are not sequence specs.

Successful commit = aggregate + receipt + audit + lifecycle event outbox (+ constraint record where applicable).
Injected failure at each boundary rolls back all; committed response loss replays without another event.
Unknown commit resolves by durable receipt lookup, never blind insert. Success replay must retain original
result even after subsequent state changes; exact transport/correlation decisions still need §23 approval.

Envelope: LifecycleEventEnvelope with eventId, eventType, occurredAt, correlationId, aggregateType=`Load`,
aggregateId, payload=`LoadEventPayload`, contractVersion=v1; optional nullable causationId.
Only frozen enum events: LoadCreated, LoadPlanned, LoadTendered, LoadAccepted, LoadDispatched, LoadCompleted, LoadCancelled. Initial event and each permitted target event map exactly to lifecycle; no duplicate event on replay.
Event root must preserve first command UUID. occurredAt on transitions comes from validated command; creation
server time/causation choice needs explicit policy. Local pending outbox can be restart-tested; no registration
as the shared IEventOutboxStore that would replace Shipment's store. Delivery semantics/transport/dedup at
remote consumer remain separate integration decisions. No live publish or E5 claim in bounded mock scope.

| AC | Future measurable acceptance / failure test |
|---|---|
| A01 wire | Exactly three listed routes, exact frozen request fields/nullability and responses; all inline examples validated. No by-ID/update/delete endpoints. Compare version1.1.0 metadata vs wire v1 |
| A02 schema | Every required field missing/null/type error; optional null vs omission, additional properties; preserve allowed empty strings/arrays/decimal strings. No generic NotEmpty tightening |
| A03 identity/security | Real JWT tests: anonymous, missing operation/action grant, invalid/duplicate trusted claims, body/query scope injection; two tenants×two LEs. Cross-scope ID cannot leak or mutate; exact wire results follow signed §23 matrix |
| A04 reference | Published mock shape only; unknown/foreign/malformed/timeout/unavailable references fail closed without transaction success; observe outbound HTTP method/path/headers, no DB sharing or source writes |
| A05 state | Enumerate every source×target pair against frozen arrows; create initial state exact; no terminal reopen; same-state/new-key invalid; real concurrent transitions yield allowed serial history only |
| A06 replay | Same/split root, changed payload, scoped key isolation, concurrent duplicate, old result after new state, restart and lost response. At most one success receipt/audit/event; do not infer PASS from HTTP alone |
| A07 atomic | Fault after aggregate, receipt, audit, event and constraint write and before commit rolls back all. After commit/response loss returns original receipt. Mongo unavailable/index failure/unsupported transaction fails closed |
| A08 module business | Each §24 decision row gets boundary and concurrent negative/positive tests; no unresolved business decision silently skipped or converted into an invented default |
| A09 persistence | Restart fresh process; list reload, scoped DB counts, exact source references/decimal text, Version and audit/outbox/constraint contents retained. Replays unchanged; no stale binary evidence |
| A10 no SoR duplication | No Warehouse/Inventory mutation, stock/shadow-stock/finance/Supplier master collection; source service source and DB unchanged; HTTP reads only for approved dependencies |
| A11 regression | Existing Shipment and Carrier suites/runtime golden flow unchanged after separately approved composition; compare fresh architecture failures to historical14/4; no waiver or rewritten historical evidence |
| A12 evidence | Capture actual sent request bytes/status/body/headers (bodyless GET remains empty), exact source/binary/input hashes and process IDs, command exits and AC mapping; manifest complete and immutable |

Future commands: `dotnet build services/Diten.SupplyChainService/Diten.SupplyChainService.sln`;
`dotnet test services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Diten.SupplyChainService.Tests.csproj`;
`dotnet test tests/architecture/TenantArchitecture.ArchitectureTests` plus owned HTTP/restart probes.
DB-010 isolated test DB rules apply. Evidence target E2+E3+E4; no current runtime evidence generated by PREP.
Logs carry operation/result/correlation/replay, never token/connection string/raw evidence or confidential payload.
Rollback removes only this future module's approved composition; retain business/audit/receipt/outbox data,
no shared DB drop or unplanned destructive migration. Readiness fails if transaction/index guarantees unavailable.

## 27. Phase 1.5 proposal and DEV preconditions

| # | Mandatory architectural check | Plan (not implementation evidence or approval) |
|---|---|---|
| 1 | Entity fields | Preserve every §22 business field; server Id/TenantId/LegalEntityId/CreatedBy/UpdatedBy/UTC audit/soft-delete/internal Version; command-only occurredAt/reason/note history in audit; no DTO tenant |
| 2 | Global names | Exact frozen names; no local aliases, invented Supplier/stock/finance fields |
| 3 | Repository isolation | §25 repository scoped tenant+LE+IsDeleted=false; indexes and atomic unit §26; specific-repository exception needs approval |
| 4 | Entity base | Existing Domain/Common/EntityBase read-only, tenant-owned; LegalEntityId and actor fields module-owned; no GlobalEntity |
| 5 | CQRS | Exact Commands/Queries/Handlers/CommandHandlers/Handlers/QueryHandlers/Validators paths §25; four existing pipeline behaviors reused, response adapted without wire wrapper |
| 6 | Golden reference | N/A UI; shell:none/form_field_count:0/golden_reference:none; Slim backend naming reference only, no copied CRUD endpoints |
| 7 | Compact sections | N/A; no Razor/forms/details/pages/RESX/DataTable/browser verifier |
| 8 | Required parity | §22 schema matrix covers all inputs; validators must await §23/24 business/security decisions; **BLOCKED**, not assumed complete |
| 9 | Platform lookup | None. Frozen enum/reference consumption only; no PSS lookup or locally invented master |

Ready design: bounded three-operation backend slice, exact file ownership, transaction/event boundaries,
field/nullability matrix and acceptance A01–A12 ready for owner review. No UI/integration/optimization scope.
Open exact decisions: §23 common security/errors/replay plus every D-row §24. These are concrete runtime
blockers, not reasons to defer this completed specification. No undocumented default is selected.

DEV prerequisites, all required:
- [x] Existing canonical module ID/name verified DCP-002 exit0 on2026-09-17; no new/FU ID minted.
- [x] Frozen operation/schema parity measured; outdated outbound-absence statement reconciled.
- [x] Exact proposed ownership and protected-file/shared-composition separation recorded.
- [ ] §23/24 owner decisions signed with exact test outcomes; any required amendment published and consumed.
- [ ] CT confirms bounded dependency acceptance under v4.0 sequence (0184 independent PASS is not CT acceptance).
- [ ] Phase1.5 full approval, specific repository/index/reference-snapshot choices and Program.cs single writer released.
- [ ] User/CT explicitly promotes this draft and issues new SOP§17 versioned DEV prompt with fresh dirty snapshot hashes.
- [ ] Independent VER assigned after completed DEV; CT acceptance follows VER, not inferred from agent PASS.

ASSUMPTION: backend-only and contract-first/mock-first derive from v4.0 §7 and the existing draft, not from
runtime availability. No supplier/stock/live-ingress/financial posting implied. Historical DCP/board status
reconciliation belongs to central CT, not this pack lane. No new writer/subagent launched.


## 28. Effective bounded Phase1.5 / ready-for-dev release — 2026-09-18

Authority: user's explicit current approval of bounded Phase1.5, pack promotion, §25 Loads files,
specific transactional repository and minimal Loads-only Program.cs composition; development against
frozen mocks and isolated test MongoDB. This supersedes draft/HELD/open-decision language in §§1–27.
D18501–05 and R185-C01–05 remain approved. Exact release and canonical uptake were completed in
`docs/records/audits/2026-09/mvp6-loads-r2-publication-2026-09-18/README.md`.

Frozen canonical YAML info.version2.0.0, wire contractVersionv1:
SHA25693c696e2fba13dbc8fbfcf2cd1ae0ae0bd93cd9d0935b3ee743229e810163571.
Loads annex SHA256a2187c934cf9176cae4cb8b9c70dfd1298154e5124cdc197d3029103636c2be1.
The annex's preserved candidate/publication-status preamble is historical; the exact publication record
and current user approval govern release status. Normative business/security behavior is unchanged.
Carrier annex remains87557ef9f5b5a4427862effbece2bb528ebc1b95361c29416373709223021fee.
No frozen artifact may be edited by DEV. Static uptake does not prove runtime enforcement.

**Exact implemented target:** queryLoads/createLoadPlan/transitionLoad only; GET/POST loads and
POST loads/{loadId}/transition. No public by-ID/edit/delete/bulk/search endpoint. §22 fields/schemas
remain; operation error/header/root/replay matrix is the published Loads annex, not historical §23 gaps.
Fresh create and transitions to Planned/Tendered/Accepted/Dispatched read scoped Carrier Active list and
Shipment details through published HTTP mocks. Complete Carrier validation; Shipment optional decision
fields absent→503, malformed→502. Immutable timestamped reference snapshots; no cross-aggregate lock claim.
Create Draft; all frozen arrows only; assignment retained through Completed/soft-delete, released only on
Cancelled with old-owner conditional predicate. Receipt root checked before fingerprint; fresh transition
root immutable; historical replay skips dependencies. All strings/arrays, null equivalence and UUID/instant
normalization follow annex exactly. Server number LOAD- plus uppercase UUID N; bounded3 true-collision attempts.

**Persistence:** approved specific transactional repository, scoped loads/load_assignments/loads_receipts/
loads_audit/loads_outbox; atomic aggregate+constraint+receipt+audit+one lifecycle event. Replica-set transactions,
version/current-state retry and durable receipt recovery. Source Carrier/Shipment objects and DBs not shared.
Outbox status only Pending, including after restart. LoadOutboxStore may persist/query owned pending entries;
no LoadOutboxWorker, hosted publishing task, shared IEventOutboxStore replacement, delivery ACK or live transport.

**Single writer:** lane AL-MVP6-MOD0185-DEV01, sole runtime writer assigned through DEV prompt v1.0.
§25 exact filenames only, excluding LoadOutboxWorker.cs. Program.cs only adds Loads context/client/persistence,
Loads family invalid-model mapping and exact family middleware exclusion from broad Shipment middleware.
Carrier branch, Shipment worker, health/JWT/CORS/global errors remain unchanged. No project/reference/config
file edits; use module-owned configuration binding. Any required expansion stops affected work for scope review.
DEV evidence may be added only under docs/records/audits/2026-09/mod-0185-dev-01/.
DEV API notes may be placed there; shared service README remains protected. UI/manual/browser gates N/A.

### Approved Phase1.5 checklist

| # | Approved plan |
|---|---|
|1|Entity: Id, TenantId, LegalEntityId, base audit/soft-delete/Version; LoadNumber, CarrierId, ShipmentIds, Mode, PlannedDepartAt, Stops; Status, immutable CorrelationRoot, previous eventId; scoped reference snapshots/audit/receipt/pending event and assignment records. All business fields retained.|
|2|Frozen DTO names unchanged; internal operational fields never leak into wire. No invented masters.|
|3|§25 LoadRepository.cs: tenant+LE on all reads/writes; IsDeleted=false for fresh aggregate operations; authorized historical receipt replay before fresh target lookup; unique scoped constraints and conditional old-load release.|
|4|Domain/Features/Loads/LoadPlan.cs inherits existing EntityBase; tenant-owned, no GlobalEntity.|
|5|§25 separate Commands/Queries/Handlers/Validators; existing MediatR and four pipeline behaviors reused. Specific repository explicitly approved.|
|6|N/A shell:none, form_field_count0, golden_reference:none.|
|7|N/A no UI/Razor/details/forms.|
|8|§22 exact required/nullability + published2.0.0 operation schemas; no NotEmpty tightening for allowed empty strings; optional note missing/null equal, empty distinct. Web/tracker N/A.|
|9|No Platform lookup; only frozen enums and approved Carrier/Shipment mock HTTP reads.|

**DoR:** DCP002 fresh PASS2026-09-18; existing domain/DCP009 ownership; user-approved pack and Phase1.5;
canonical publication/binding/uptake verified; bounded dependencies have Carrier/Shipment independent runtime
evidence and user authorizes mock-first DEV. Carrier CT recommendation is not silently changed into CT ACCEPTED.
Branch feature/mvp6-logistics HEAD4a8d4d4b339528a88e6220fb8402e5a2c771136c; fresh baseline in dispatch record.
A01–A12 apply with current architecture50/3 baseline and Pending-only outbox. Agent PASS is not CT acceptance.

ASSUMPTION-185-DEV-A: isolated fixture execution is not operational rollout. Operational data inventory,
existing-data/migration decision remains a separate pre-rollout gate; no operational connection/migration.
ASSUMPTION-185-DEV-B: module-owned reference base URL configuration is explicit and fixture-configured;
missing/unreachable endpoint fails closed. No implicit live host, token fabrication or service-DB fallback.

Versioned DEV: docs/roadmap/plans/mod-0185-dev-01-prompt-v1.0.md (READY by current user grant).
Versioned VER: docs/roadmap/plans/mod-0185-ver-01-prompt-v1.0.md (HELD until completed DEV handoff).
Protected: frozen contracts/17seals/authority, other modules/source/tests, gateway, UI, shared catalogs,
DCP/registry/board and .antigravity. No commit/push/stash. No E5/G5 or integrated consumer acceptance.

## 29. Self-registration — after Loads UI approval

Approved: `docs/records/decisions/2026-09/mvp6-self-registration-patches-signoff-owner-decision-01.md`

**Authority:** `docs/records/decisions/2026-09/mvp6-self-registration-design-owner-decision-01.md` (D1–D5 = A; pack preparation only). **Design:** [`mvp6-self-registration-prep-01`](../../../../docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md) (MANIFESTS.md, NAV-L10N-KEYS.tsv, TEST-PLAN.md).
**Foundation:** DCP-009 §21 (interface, hosted service, options, `PlatformRegistration` settings via the existing `X-Internal-Api-Key`, project reference and `Program.cs` lines — single integration owner).
This section specifies; it authorizes no code, `Program.cs`, `.csproj`, appsettings, `SharedResource`, Platform or gateway change, no new permission key or ID, and no commit, push or stash.

> **After Loads UI approval.** Nothing in this section is actionable until the Loads UI scope (`mvp6-loads-ui-scope-01`, HELD) is approved by the owner and built. Until then no provider, no `AddSingleton` line and no `Nav.Module.ROUTINGLOADPLANNING` / `Nav.Page.LOADS` values ship.
>
> **Disposition 2026-10-04:** the scope was owner-approved (§30) and the UI built by R-4b; this section shipped with it (provider,
> `AddSingleton`, `Nav.Module.ROUTINGLOADPLANNING` / `Nav.Page.LOADS` in seven languages).

### Identity (D3 = A)

| Field | Value |
|---|---|
| ModuleCode / ModuleName / DisplayName | `routing-load-planning` / `RoutingLoadPlanning` / `Routing & Load Planning` |
| Domain / Service | `SupplyChainExecution` / `DitenSupplyChainService` |
| ModuleVersion / IsTenantAssignable / IsBaseline | `1.0.0` / true / false |
| SortOrder / Icon (SOFT, seed-once) | 410 / `bx-map-alt` |
| Provider / tests (proposed paths) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/RoutingLoadPlanningManifestProvider.cs` / `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/RoutingLoadPlanningManifestProviderTests.cs` |
| Scope | every RoutePath starts with `/SupplyChain/`, none with `/Platform/` → Tenant |

### Pages

| PageCode | DisplayName | RoutePath | RequiredPermission | Parent | Nav | PageType | Sort |
|---|---|---|---|---|---|---|---|
| `LOADS` | Loads | `/SupplyChain/Loads` (proposed; not a route yet) | `supplychain.loads.read` | — | **true** | List | 10 |

### Actions

| Page | ActionCode | DisplayName | PermissionKey | Placement | Dangerous |
|---|---|---|---|---|---|
| `LOADS` | `CREATE` | Create | `supplychain.loads.create` | Toolbar | no |
| `LOADS` | `CHANGE_STATUS` | Change Load Status | `supplychain.loads.transition` | RowAction | no |

All keys are existing constants in `Infrastructure/Features/Loads/LoadPermissions.cs`. **Amended 2026-10-04 (R-4b):** `supplychain.loads.transition`
was "not modeled" here because the UI scope has no transition button (ROOT-UI-01). But `LoadsController.Transition` enforces it, and
Platform syncs to Auth only declared keys, so an undeclared key could never be granted and that endpoint would answer 403 to every
caller — the defect R-2 measured for Returns (`docs/records/audits/2026-10/mvp6-r2-returns-ui-01/` F-R2-1) and the R-3 guard
(`EnforcedPermissionDeclarationGuardTests`) rejects. It is therefore declared as `CHANGE_STATUS`. This UI slice still renders no
transition control; the declaration makes the key holdable, not a button.

### Navigation keys (NAV-L10N-KEYS.tsv; 0/7 present today)

| Key | Required languages | Ships with |
|---|---|---|
| `Nav.Module.ROUTINGLOADPLANNING` | en, tr, fr, es, zh, ar, ru | this provider, only after the Loads UI is approved and built |
| `Nav.Page.LOADS` | en, tr, fr, es, zh, ar, ru | this provider, only after the Loads UI is approved and built |

Values are added to `frontend/Diten.Web/Resources/SharedResource.{lang}.resx` by the integration owner and reviewed by the l10n agent (no empty value, no English placeholder, no key echoing its own name). This pack does not supply or approve values.

### Tests (TEST-PLAN.md §2; all required before the module counts as closed)

| ID | Pass condition |
|---|---|
| M-01 | Identity exactly as above; `IsTenantAssignable` true |
| M-02 | Every manifest `RequiredPermission` / `PermissionKey` is in the reflected `public const string` fields of `LoadPermissions` |
| M-03 | Every reflected key is in the manifest (amended 2026-10-04: the allow-list is empty; `supplychain.loads.transition` is the `CHANGE_STATUS` action) |
| M-04 | Manifest RoutePaths = the frontend view-route set of the Loads controller (to be built), counts equal (cross-checked by W-01) |
| M-05 | The action table above equals the manifest actions per page (code, key, placement, dangerous flag) |
| M-06 | PageCodes, RoutePaths and ActionCodes (per page) unique, case-insensitive |
| M-07 | Exactly one `IsNavigationVisible` page, with a null parent; every other page has a parent |
| M-08 | No RoutePath starts with `/Platform/` |

Shared guards W-01…W-04 and reconcile-state R-01…R-04 (DCP-009 §21.3) must also be green for this module.

### Ship rule (D4 = A)

The provider, its `AddSingleton<IModuleManifestProvider, …>` line and its navigation keys ship **together with this module's UI** in the integrated target (Q14/Q15), never ahead of it. For this module that means: only after the Loads UI is approved **and** built.

### Open gaps (carried, not solved)

1. Loads UI scope is HELD and unbuilt; the RoutePath and the action table are proposals and must be re-checked against the approved UI before this section is applied.
2. ~~If a transition button is later approved, `supplychain.loads.transition` moves from the allow-list into the action table.~~ Done
   2026-10-04 for a different reason (the key must be holdable at all); a transition **button** still needs its own approved scope.
   **r3:** that scope is DL-3 (§32). The action stays the one `CHANGE_STATUS` row of the table above (same key, same placement,
   `Dangerous` stays no); the cancel confirmation of NN-2 is page behaviour (§32.2 LU-4), not a second action. M-01…M-08 do not change.
   **r4:** the history view of DL-3 (SS-1) is the Golden Slim quick view of the page, read under the page's own `supplychain.loads.read`
   (§32.2 LU-16); it adds no manifest action, so this table and M-01…M-08 still do not change.
3. Runtime tests R-02…R-04 need a native executor and the integrated target.

## 30. Tenant UI scope — MVP6-LOADS-UI-SCOPE-PREP-01 (approved 2026-10-04)

**Approved** by the owner on 2026-10-04: `docs/records/decisions/2026-10/mvp6-carrier-loads-ui-scope-owner-decision-01.md`. The full scope
text is `docs/roadmap/plans/mvp6-loads-ui-scope-01/SCOPE.md` (`ce1cadef…f7b65`, Turkish) with `PHASE15-PROPOSED.md` (`e1e579fa…d900d287`);
this section states what it binds. It changes no backend, contract or acceptance rule in §§1–29; the backend `ready-for-dev` scope stays.

### 30.1 Surface and operations

- Page `/SupplyChain/Loads` in the tenant shell (`_LayoutTenantShell`), GoldenReferenceSlim, DataTables v2 (`serverSide: false`; client
  search/sort/paging over the returned set). Bound operations: `queryLoads` (list, refresh, filter) and `createLoadPlan` (create
  offcanvas). **No transition UI** in this slice (ROOT-UI-01); no detail, edit, delete, bulk, import, lookup or optimisation.
  **r3:** the transition UI is the later slice DL-3 (§32), a row action on this page; this slice (DL-1) is not re-opened.
  **r4 (SS-7):** DL-3 moves this list to server-side paging (`data_mode: server` in the front matter; §32.2 LU-20, LU-21); until DL-3 ships
  the page stays as DL-1 built it (`serverSide: false`), which `verify_datatable_page.py` reports as a known gap (LU-15).
- Browser → same-origin MVC adapter → Gateway 5000. The adapter alone holds the token and sends `X-Tenant-Id`/`X-Legal-Entity-Id` from the
  signed claims; scope never comes from browser input.
- List columns: `loadNumber`, `carrierId`, `shipmentIds`, `status` (no enrichment; opaque ids shown escaped and LTR; an absent summary field
  reads "not provided"). Filters: `status` (single; ShowAll omits it) and `carrierId` (UUID text, not a lookup). Save View / column
  visibility / reset through the shared `personalizationClient`; no browser storage.

### 30.2 Create form — 7 field types (Slim)

`carrierId` (UUID), `shipmentIds` (repeatable UUIDs, at least one, order kept), `mode` (Road/Air/Sea/Rail/Parcel, labels localized),
`plannedDepartAt` (local wall clock in a `datetime-local` field, sent as the same instant in UTC; a time that does not exist in the
user's zone is rejected), `stops[]` with `sequence` (positive integer), `locationReferenceId` (opaque string, empty allowed, no trim or
length cap) and `action` (Pickup/Delivery/Return); at least two stops. Correlation, idempotency key, tenant/LE, number, audit and version are
not user fields. The backend is authoritative for every business rule (stop numbering, Pickup+Delivery, eligibility, carrier mode).

### 30.3 Intent, correlation and replay

**An intent is one opened create form, not one payload** (Q403; `docs/records/audits/2026-10/mvp6-r2-returns-ui-01/evidence/traps-browser.md`
§T2). The UI mints the `Idempotency-Key` **and** the `X-Correlation-Id` when the form opens and keeps both across edits, failures and
retries until it closes: the create's correlation is the new Load's root (`CreateLoadHandler` passes `context.CorrelationId`), and a replay
under a different root answers 409 `CORRELATION_ROOT_MISMATCH` (`LoadRepository.cs:16`). On 409 `IDEMPOTENCY_KEY_REUSED` or
`CORRELATION_ROOT_MISMATCH` the form stops, keeps the inputs and never mints a key to get past it. A 201 with `idempotentReplay: true` is
shown as completed and the list reloads.
**r1 (§31 LR-5, LR-9):** behind the Gateway the form's correlation never reaches the service (the Gateway mints its own), so this replay rule
turned every create retry into 409. From DL-2 a replay is recognised by key and fingerprint only, `CORRELATION_ROOT_MISMATCH` leaves the
page and the form stops only on 409 `IDEMPOTENCY_KEY_REUSED`. The form still keeps one key and one correlation per opened form (the
correlation is the call's trace).

### 30.4 Localization, states, access

Seven tenant languages; status, mode and stop-action labels localized, wire values the contract's English names. Skeleton while the first
load runs; a failed load is an alert in place of the table, worded as a read failure; a 403 shows the denied card. UAS-001: without
`supplychain.loads.read`, only `_AccessDenied` inside the shell. The create CTA appears only with `supplychain.loads.create`.

### 30.5 Open items carried

- **LIVE-185:** the create reads Carrier and Shipment references live with the caller's token (`LoadReferenceReader`), so a creator also
  needs `supplychain.carriers.read` and `supplychain.shipments.read`, and Carrier's provider must be registered for the first to exist.
- **ROOT-UI-01:** a transition UI needs its own approved scope. Independent UI VER remains open.
  **r3 — DL-3'e bağlandı.** Kapsam §32'dir (sahip kararı `docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01.md`,
  NN-1). Engelin nedeni geçiş isteğinin yükün kökünü taşıma zorunluluğuydu (`LoadRepository.cs:45`); DL-2 LR-2 bu karşılaştırmayı kaldırır,
  bu yüzden DL-3 DL-2 PR'ı birleşmeden başlamaz ve kök bilgisi istemez. ROOT-UI-01, DL-3 kabulüyle (LUC-1…LUC-13) kapanır; o güne kadar açık
  kalır. Bağımsız UI VER açığının DL-3 kabulüyle mi ayrı mı kapanacağı açık sorudur (§32.9 O-185-8).
  **r4 (SS-6):** Bağımsız UI VER DL-3 kabulüyle kapanır; ekran son haliyle bir kez doğrulanır (§32.2 LU-24, §32.5 LUC-24). O-185-8 kapandı.

## 31. Correlation root behind the Gateway (r1)

> **Revision r1 — `ready-for-dev`, `approval_status: pending`.** Option C of MOD-0183 r11 (pack section "Correlation root behind the
> Gateway (r11)", Natig 2026-11-15), as MOD-0186 r11/r12 §36 applied it to Returns (Beste 2026-11-20 and 2026-11-24,
> `docs/records/decisions/2026-11/mod-0186-correlation-c-path-owner-decision-01.md`), applied to Loads. Mandate: Beste, 2026-11-27,
> "devam edelim" on D7 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27.md` §3; `docs/roadmap/plans/mvp6-development-plan-v10.3.md`
> D7). Needs an independent review (CT-APR-02) and a CT-APR-01 row before any code; that approval covers DL-2 only. Code facts below are
> measured on `main` `85e3b1eec` (2026-11-27; the Loads sources are byte-identical on the MVP-1 line); the claim that the rule fails
> behind the Gateway is an inference from code, not a live measurement.
>
> **Revision r2 (2026-11-30)** closes the independent review of r1 (KOŞULLU; F-1…F-5); the closure table and the change log are 31.9.
> What r2 adds is measured on `origin/main` `e51672524`; every source this section cites is byte-identical between `85e3b1eec` and
> `e51672524` (`git diff --stat` over the cited paths: empty), so the r1 line numbers stand.

**Cause.** The Gateway does not adopt a caller's `X-Correlation-Id`: it removes the caller's header and forwards a value it minted
(`gateway/Diten.ApiGateway/Observability/EdgeCorrelation.cs:16-17`, `CorrelationPropagationDelegatingHandler.cs:24-27`). Unlike Returns
and Claims, a Load's root was never the shipment's: it is the correlation the service received on `createLoadPlan` (`CreateLoadHandler`
passes `context.CorrelationId`; `LoadRepository.cs:40` stores it; annex `loads-semantics-v3.1.0.md:217`), so create works behind the
Gateway. What breaks is every later comparison with that root (prefix `services/Diten.SupplyChainService/src/Diten.SupplyChainService.`):

| Place | Check |
|---|---|
| `Persistence/Features/Loads/LoadRepository.cs:17` | replay: the receipt's stored correlation ≠ request → 409 `CORRELATION_ROOT_MISMATCH` (create and transition; reached from `:32` and the post-commit recovery `:91`) |
| `Persistence/Features/Loads/LoadRepository.cs:45` | transition: the load's `CorrelationRoot` ≠ request → 409 |

Behind the Gateway each request carries a new Gateway correlation, so every `transitionLoad` answers 409, and every replay does too —
including the create retry of the Loads form after an unknown outcome (§30.3: the form keeps one correlation per opened form, but the
Gateway replaces it). There is no Loads transition UI (ROOT-UI-01), so today the defect is reachable through the API and through the form's
retry. The tests do not see it because `LoadTestContext` (`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/LoadContractTests.cs:75`)
sends the create's correlation on every later call, and `LoadReplayTests.cs:19`, `:22` assert the old rule.

**Decision.** Option C, as for Shipments (MOD-0183 r11) and Returns (MOD-0186 r11): the service decides the root and does not compare later
correlations with it. Option C for Loads is confirmed (r2): Beste, 2026-11-27,
`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` item 3; O-185-1 is closed (31.7).

### 31.1 Rules

| # | Rule |
|---|---|
| LR-1 | The load's root is the `X-Correlation-Id` the service received on `createLoadPlan` (behind the Gateway: the Gateway's), stored as `LoadPlan.CorrelationRoot` at create (`LoadRepository.cs:40`, unchanged), never changed, never taken from `X-Client-Correlation-Id` and never derived from a Shipment root. Loads created before DL-2 keep their root; nothing is back-filled. A nil UUID never becomes a root (r2, LR-10). |
| LR-2 | `transitionLoad` does not compare the request's correlation with the load's root (`LoadRepository.cs:45` removed). A different correlation is not a refusal. No other check moves: scope, permissions, lifecycle (`:46`), reference observation (`:50`), assignment and release rules, and the 404 for a missing, foreign or soft-deleted load. |
| LR-3 | Every load event and outbox envelope and every `loads_audit` row carries the stored root: the envelope's `correlationId` (`:72`, today the request value `root`) and the audit's `CorrelationRoot` (`:70`, today the request value) are written from `load.CorrelationRoot`. On create the two are equal. `causationId` (the previous event id, `:47`) is unchanged. |
| LR-4 | The request's correlation is the command's trace: it is the response `X-Correlation-Id` and `error.correlationId` (`Api/Features/Loads/LoadContextMiddleware.cs:46-47`), it is written on that command's idempotency receipt in the existing field (`LoadRepository.cs:68`; field name kept, no migration, read as the trace) and on its log lines (`LoadContextMiddleware.cs:92`). |
| LR-5 | Replay: a receipt is found by (tenant, legal entity, operation, target-or-create, key). Same fingerprint → the original result with `idempotentReplay: true` and the **current** request's correlation in the header; the correlation is not compared (`LoadRepository.cs:17` root clause removed). Different fingerprint → 409 `IDEMPOTENCY_KEY_REUSED` as today. Same rule as MOD-0183 R11-5 and MOD-0186 RR-5. |
| LR-6 | No caller value decides a root or gates a write: `X-Client-Correlation-Id` is not read by the service. The 400 for a missing or non-UUID `X-Correlation-Id` (`LoadContextMiddleware.cs:59`) is unchanged; its generated trace is never a root. On `createLoadPlan` the same refusal also covers the nil UUID (r2, LR-10). |
| LR-7 | 409 `CORRELATION_ROOT_MISMATCH` leaves `createLoadPlan` and `transitionLoad`: no Loads path returns it. After MOD-0186 DL-6 (Returns, 3.6.0) no other operation declares the code, so it leaves the contract (31.2 L-3) and, in the same change, `ContractErrorCodes.CorrelationRootMismatch` (`Application/Common/ContractErrorCodes.cs:38`, `:110`); `ContractErrorCodeParityTests` stays green in both directions. r2: the removal is made once, in the one contract commit of the shared PR, together with `ClaimCorrelationMismatch` of MOD-0187 (31.2). This is why DL-2 runs after DL-6 (`ReturnReceiptCoordinator.cs:50` uses the constant until DL-6). |
| LR-8 | Web adapter: it keeps forwarding the page's per-form UUID as `X-Correlation-Id` (`frontend/Diten.Web/Controllers/SupplyChainLoadsController.cs:140-143`); that value is the call's trace, not a root. The file comment `:13-17` changes. The answer log lines (`:95-100`) also write the `X-Correlation-Id` of the Gateway's response — the value the browser receives (`CopyCorrelationHeader`, `:170-173`) and the root on create — so the support reference the user sees is in the adapter log. |
| LR-9 | UI code set: `CORRELATION_ROOT_MISMATCH` leaves the Loads page map, comment and branch (`wwwroot/assets/js/SupplyChain/Loads/index.js:274`, `:338`, `:450` — the form stops only on `IDEMPOTENCY_KEY_REUSED`), `index.l10n.js:25`, `Views/SupplyChain/Loads/_IndexL10n.cshtml:84`, the `ErrCorrelationRootMismatch` key of the 7 `LoadsIndex` languages (`Resources/Views/SupplyChain/Loads/LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx:63`) and the Web tests that list it (`frontend/Diten.Web.Tests/Forms/LoadFormContractTests.cs:14`, `JavaScript/LoadIndexBehaviorTests.cs:18`), in DL-2, together with the contract version of 31.2. |
| LR-10 | **Nil is never a root (r2, F-2; CT decision 2026-11-30).** On `createLoadPlan` the nil UUID (`00000000-0000-0000-0000-000000000000`) is not an acceptable `X-Correlation-Id`: it is refused exactly as a missing or non-UUID header is — 400 `INVALID_REQUEST` at the header gate (`LoadContextMiddleware.cs:59`), with the generated rejection trace of `:46` as the response `X-Correlation-Id` and `error.correlationId` — after 401 / 403 and before the body, the receipt lookup and the carrier and shipment reads. Nothing is written, no assignment is taken and no key is reserved: a create replay sent with nil is refused the same way, and the same key sent again with a non-nil correlation is served normally. The message text is descriptive only and clients branch on the code (`docs/analysis/contracts/loads-semantics-v3.1.0.md:111`). On `queryLoads` and `transitionLoad` nil stays a syntactically valid trace, echoed as today (LR-4); there it is written on the receipt of that command only, never on a load, an envelope or a `loads_audit` row (LR-3). A root already stored as nil on a load created before DL-2 is kept (LR-1) and `LoadSummary.lifecycleCorrelationId` shows it as stored (annex `:209`); whether such a load exists is a data question, not measured here. Through the Gateway a nil cannot arrive: it forwards the value it minted (`services/Diten.Platform.Common/src/Diten.Platform.Common/Observability/CorrelationIdMiddleware.cs:74`), so the rule guards a direct call to the service. No Web change follows: the page mints its per-form UUID (`wwwroot/assets/js/SupplyChain/Loads/index.js:33-38`, `:340`; both branches are version-4 UUIDs) and the Gateway replaces the header anyway. |

### 31.2 Contract versions needed

No contract file is touched here. Single writer MVP-6 CT. **Number: SHIPMENT-BUNDLE 3.8.0**, one minor shared with MOD-0187 (Claims, same
defect) — set by Beste on 2026-11-27 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` item 3). 3.6.0 is MOD-0186
Returns and 3.7.0 is MOD-0183 warehouse intake (CT decision `docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md`),
and the change has the same shape and the same justified semver exception as 3.6.0 (removing an error the server no longer sends after the
slice breaks no client; the only clients are the Web Loads adapter and page, which drop it in the same slice, LR-9). The proposal and patch
are CT work, written before DL-2 development and measured with `git apply --check` on the line DL-2 merges into; LC-9 measures DL-2
against that patch.

**Versions before 3.8.0 are a precondition, in this order (r2, F-1).** State measured on 2026-11-30:

| # | Version | Carried by | State |
|---|---|---|---|
| P-1 | 3.5.1 | MOD-0183 DL-8 | on the MVP-1 line (commit `20aaffc78`; `info.version` 3.5.1 at its head `8c32f4d90` and, same file, at the CT worktree head `4a93f5da6`); not on `origin/main` `e51672524`, where `docs/analysis/contracts/shipment-bundle.openapi.yaml:15` reads 3.5.0 |
| P-2 | 3.6.0 | MOD-0186 DL-6 | proposal and patch tracked (`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.6.0.patch`); applied on neither line |
| P-3 | 3.7.0 | MOD-0183 DL-5 (warehouse intake) | number assigned; patch not written |
| P-4 | 3.8.0 | MOD-0187 DL-2 together with the DL-2 of this pack | not written; cut on 3.7.0 |

DL-2 does not merge before P-1, P-2 and P-3 are on the line it merges into. If 3.7.0 is still gated when DL-2 is ready, exchanging the
numbers is a CT decision (same record, item 3); this pack does not re-number. The places below are on the 3.6.0 result: r2 re-measured them
by applying the tracked 3.6.0 patch to the 3.5.1 file of `4a93f5da6` in a scratch copy (`git apply --check` clean; `info.version` 3.6.0).
They move with 3.7.0 and are measured again when the 3.8.0 patch is written.

**Annex v3.1.0 is published (r2, F-4).** `docs/analysis/contracts/loads-semantics-v3.1.0.md` was written to the canonical path together
with SHIPMENT-BUNDLE 3.1.0 on 2026-09-26, under the owner decision `docs/records/decisions/2026-09/mvp6-loads-publication-guard-owner-decision-01.md`,
verified independently (6 of 6 checks) and accepted by the CT (`docs/records/audits/2026-09/mvp6-ct-disposition-q25-q32-2026-09-26.md`);
the file entered the repository history with commit `ce3396656` (2026-10-03).
Its bytes are unchanged since: on `origin/main` `e51672524` its LF sha256 is `9d8a370664abb8221d5f8b23038f7c506e0621fadb2e5c83450ad93e63cf5034`,
the value that record accepted, and every later contract version, 3.5.0 included, still points to it through `x-loads-semantics`. The
words "NOT PUBLISHED" in its header (`:3`) and "Normative Loads candidate … Publication HELD" in three contract descriptions
(`docs/analysis/contracts/shipment-bundle.openapi.yaml:698`, `:1078`, `:1088`) are wording inside the published bytes that the publication
did not rewrite; they do not describe its state. v3.2.0 is therefore built on a published annex, and the 3.8.0 patch replaces that wording
(L-1, L-4).

| # | Place | Change |
|---|---|---|
| L-1 | `queryLoads` (`:712-714`), `createLoadPlan` (`:1092-1094`) and `transitionLoad` (`:1101-1103`, `:1465`) `x-loads-semantics` and descriptions (r2 corrects the attribution of r1: `:712-713` closes `queryLoads` and `:1092-1093` closes `createLoadPlan`) | annex v3.1.0 → v3.2.0; a 3.8.0 paragraph states LR-1…LR-6 and LR-10 (root = the correlation received on create; later commands and replays not compared; a nil refused on create); the sentence "Normative Loads candidate: loads-semantics-v3.1.0.md. Publication HELD; D185-01..05 approved design only." (`:713-714`, `:1093-1094`, `:1103`) is replaced by a plain reference to v3.2.0 (r2, F-4) |
| L-2 | `components/parameters/CorrelationId` (`:3333-3345`; its description is `:3337-3344` — r2 corrects the `:3336-3343` of r1) | its "Loads ve Claims yollari degismez" sentence (`:3344`) becomes: on Loads paths the "envelope correlation = request correlation" rule holds only for `createLoadPlan`, and `createLoadPlan` refuses a nil UUID (LR-10). The sentence is written once, for Claims and Loads, in the shared patch (MOD-0187 K-2) |
| L-3 | 409 of `createLoadPlan` (`:831-838`) and of `transitionLoad` (`:1333-1340`) | the `CORRELATION_ROOT_MISMATCH` example leaves both; the 409 status stays (`IDEMPOTENCY_KEY_REUSED`; on create also `SHIPMENT_ALREADY_ASSIGNED`). The code then has no `code:` occurrence in the contract — the extraction rule of `ContractErrorCodeParityTests.cs:16`; the 3.6.0 descriptions that say the code is no longer returned stay as history — → LR-7 constant removal |
| L-4 | Loads annex `loads-semantics-v3.1.0.md` | a new file `loads-semantics-v3.2.0.md` (v3.1.0 kept) replaces `:69-70` (precedence "receipt: root → fingerprint", "target → root → lifecycle"), `:85-86` (different-root row; root error precedence), `:101-105` (the `CORRELATION_ROOT_MISMATCH` error example), `:129-131` (replay table: same root; different correlation → 409), `:139` ("a fresh transition with a different correlation is refused") and the D185-ROOT-ACQ-01 sentences that say a root gates a transition (`:211`, `:215`; r2 adds `:213`, "root-before-fingerprint … rules remain unchanged"). **Nil, one rule (r2, F-2).** v3.1.0 says a nil correlation is valid and compared like any other UUID (`:115`, `:178`) and expects that a nil root can be stored (`:209`), while the Claims annex says a nil is "never a new root" (`docs/analysis/contracts/claims-semantics-v3.0.0.md:188`); under C both services would store a nil sent on create as the root. v3.2.0 states one rule and nothing else about a nil correlation: on `createLoadPlan` it is refused with 400 `INVALID_REQUEST`; on `queryLoads` and `transitionLoad` it is a valid trace; the stored-nil sentence of `:209` then describes only loads created before DL-2. **Publication wording (r2, F-4):** the header of v3.2.0 states its own state and does not copy `:3` ("NOT PUBLISHED … candidate metadata only"). It keeps `:150` (every event carries the create's correlation) and `LoadSummary.lifecycleCorrelationId` (optional, nullable; still the stored root, no longer needed by any client — O-185-3) |

**One delivery (r2, F-1; CT decision 2026-11-30).** MOD-0187 DL-2 and MOD-0185 DL-2 are delivered together: one work package, one PR.
The patch owner is the MOD-0187 DL-2 work package; the DL-2 of this pack is the second part of that work package, not a separate dispatch.
The PR carries the one SHIPMENT-BUNDLE 3.8.0 patch (the YAML, `claims-semantics-v3.1.0.md` and `loads-semantics-v3.2.0.md`), both removals
in `ContractErrorCodes.cs` (`CorrelationRootMismatch` and `ClaimCorrelationMismatch`, each with its list entry), the Loads and the Claims
service changes and both UI code sets (LR-9; MOD-0187 CLR-9). Why one PR and not two: `ContractErrorCodeParityTests` compares the one YAML
with the one constants file in both directions (`ContractErrorCodeParityTests.cs:27`, `:35`), so the patch and both constant removals
cannot be split over two changes; and both repositories return their code as a string literal (`LoadRepository.cs:17`, `:45`;
`ClaimRepository.cs:32`, `:71`, `:102`), so a PR that carried the patch with the service change of only one module would leave the other
module answering a code the contract no longer declares, with no compile error to show it. Inside the PR the contract commit — the patch
and both constant removals, one commit — comes after the two service changes or is the same commit; it never precedes either. Neither
DL-2 merges alone, and the PR does not merge before MOD-0186 DL-6 (LR-7).

DocsPathGuard: the YAML target is re-pinned to the 3.8.0 digest once, in a separate owner record and CT commit (3.5.0 / 3.5.1 / 3.6.0
pattern). Gateway routes are unchanged.

### 31.3 Not changed

Lifecycle and arrows, permissions (`supplychain.loads.*`), scope and 404 rules, stop and assignment rules, carrier and shipment reference
rules (LIVE-185), event types and payloads, status codes other than LR-7 and the nil refusal of LR-10 (an existing code, 400
`INVALID_REQUEST`), the §30 screen other than LR-9, every MOD-0183, MOD-0186 and MOD-0187 file (the Claims files of the same PR change
under MOD-0187 DL-2, not under this pack; the one shared edit is described in 31.2). No transition UI is added (ROOT-UI-01 stays a separate scope).
(r3: that separate scope is DL-3, §32, which starts after this DL-2 has merged; DL-2 itself still adds no transition UI and its scope does
not change.)

### 31.4 Other modules

MOD-0187 (Claims) fixes the same defect. Its DL-2 work package owns the shared 3.8.0 patch, and the DL-2 of this pack is the second part of
that work package, in the same PR (31.2). MOD-0186 DL-6 must be on the line first (LR-7). The nil rule covers Loads (LR-10) and Claims
(MOD-0187 CLR-10) only: the Returns annex keeps its own nil wording, and no MOD-0183 or MOD-0186 file is touched here (XMC-001).

### 31.5 Acceptance and sabotage

Service tests under `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/` (`LoadTestContext`); Web tests in
`frontend/Diten.Web.Tests/`. **Gateway-like calls:** in every LC row each request after the create carries a new correlation, as the
Gateway does. Each sabotage turns its row red on production code.

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| LC-1 | Create with correlation c1: 201; stored `CorrelationRoot` = c1; `LoadCreated` envelope `correlationId` = c1 (unchanged behaviour, now asserted) | S-LC-1: storing anything but the request correlation at `LoadRepository.cs:40` turns it red |
| LC-2 | Transitions Planned, Tendered, Accepted, Dispatched, Completed (and the Cancelled path with its assignment release) each with a new correlation c2, c3…: 200, not 409 | S-LC-2: restoring `:45` turns it red |
| LC-3 | Every envelope and every `loads_audit` row of LC-1 and LC-2 carries c1; each command's receipt carries its own request correlation; each response `X-Correlation-Id` and `error.correlationId` equals that request's correlation | S-LC-3: writing the request correlation into the envelope (`:72`) or the audit (`:70`) turns it red |
| LC-4 | §16 item: the 7 event types carry the load's root while each transition is sent with a new correlation (`LoadEventCorrelationTests.Every_load_event_type_carries_the_root` rewritten so) | as LC-3 |
| LC-5 | Replay of create and transition with the same key and body and a new correlation: original result, `idempotentReplay: true`, header = the new correlation, no second write, receipt, audit, event or assignment; a changed body → 409 `IDEMPOTENCY_KEY_REUSED`. `LoadReplayTests.cs:19`, `:22` become "a different correlation is accepted" / "a changed body is 409 `IDEMPOTENCY_KEY_REUSED`" | S-LC-5: restoring the root clause of `:17` turns it red |
| LC-6 | Post-commit recovery (`:91`, commit outcome unknown) returns the original result under a new correlation, not 409. r2 names the two cases, as MOD-0187 CLC-10 does: the retry of the arrangement of `LoadAtomicityTests.cs:117-136`, sent under a new correlation, answers 201 with `idempotentReplay: true` and writes nothing; and when the receipt the recovery read of `:91` finds carries another correlation than the request, the answer is still the original result | S-LC-6: as S-LC-5, through the commit probe |
| LC-7 | Web: the Loads page and adapter name no `CORRELATION_ROOT_MISMATCH`; after 409 `IDEMPOTENCY_KEY_REUSED` the form stays blocked; the adapter answer log line carries the page's trace and the Gateway response's `X-Correlation-Id` (fixture: different values) | S-LC-7: putting the code back into the page map turns the list test red; leaving the response correlation out of the log line turns the adapter test red |
| LC-8 | Through the real Gateway (lane stack): create, then Planned and Tendered on that load succeed through the API; a create retried from the form with the same key answers 201 `idempotentReplay: true`; a caller-sent `X-Client-Correlation-Id` changes nothing; the stored root equals the Gateway's create correlation | — (E4 evidence) |
| LC-9 | The SHIPMENT-BUNDLE / `loads-semantics` / `claims-semantics` proposal and the one 3.8.0 patch the CT writes for 31.2 applied byte-for-byte, in the one PR that carries both modules (r2, 31.2); all contract example tests green; `ContractErrorCodeParityTests` green in both directions with `CorrelationRootMismatch` and `ClaimCorrelationMismatch` both removed; at the head of that PR this table and MOD-0187 CLC-1…CLC-13 are green in the same run; no Loads source, UI file, adapter or test names `CORRELATION_ROOT_MISMATCH` (CT check: `git grep` over `services/Diten.SupplyChainService/src` and `frontend/Diten.Web`; a Returns hit would be a MOD-0186 DL-6 leftover and is reported, not fixed here); the 7 `LoadsIndex` languages stay in parity | Any contract or annex byte that differs from the CT patch, a leftover constant (parity red) or a leftover UI reference turns it red; S-LC-9b: applying the patch with only one of the two constants removed turns the parity test red |
| LC-10 | Nil is never a root (r2, F-2; LR-10): `createLoadPlan` with a nil `X-Correlation-Id` → 400 `INVALID_REQUEST`; the response `X-Correlation-Id` and `error.correlationId` are one generated non-nil UUID; `loads`, `loads_receipts`, `loads_audit`, `loads_outbox`, `load_assignments` and `central_audit_outbox` are unchanged and the carrier and shipment mocks receive no call (`LoadTestContext.Calls`); the same key and body sent again with a non-nil correlation → 201 (no key was reserved); a nil sent with a key that already has a create receipt → 400, not a replay; without a valid token the nil create is 401, without the permission 403 (the order of `LoadContextMiddleware.cs:56-59`). `queryLoads` and `transitionLoad` with nil → 200 with nil echoed, and the envelope and `loads_audit` row of that transition carry the stored root | S-LC-10: removing the nil refusal turns it red (a load with a nil root is stored) |
| LC-11 | Central audit (r2, F-3; BL-501, 31.6): for LC-1 and LC-2 each fresh command leaves exactly one `central_audit_outbox` row with `EntityId` = the load id; its `CorrelationId` is the correlation of that request (c1 on create; c2, c3… on the transitions), while the `loads_audit` rows of the same commands carry c1. A replay (LC-5) and a refused request (LC-10) leave no central row | S-LC-11: assigning anything but the request correlation to `loggingContext.CorrelationId` (`LoadContextMiddleware.cs:92`) turns it red; S-LC-3 covers the `loads_audit` half |

The full SupplyChain and Web test assemblies run unfiltered; the phase-1 gates and the Python script tests run before any PR.

### 31.6 Owned files (DL-2)

Prefix S as in §25. Changed: `S.Persistence/Features/Loads/LoadRepository.cs`, `S.Api/Features/Loads/LoadContextMiddleware.cs` (r2: the nil
refusal of LR-10 only), `S.Application/Common/ContractErrorCodes.cs` (the `CorrelationRootMismatch` constant and its list entry; shared
file — the same-change exception of 31.2, as MOD-0183 DL-8 §5; r2: the edit is made once, by the MOD-0187 DL-2 work package, in the one
contract commit of the shared PR, together with `ClaimCorrelationMismatch`); tests
`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/{LoadReplayTests.cs, LoadEventCorrelationTests.cs, LoadAtomicityTests.cs (r2: only as far as LC-6 needs), LoadContractTests.cs (LoadTestContext only, if a per-call correlation helper is needed)}`
and new `…/Loads/LoadCorrelationRootTests.cs`. Web: `frontend/Diten.Web/Controllers/SupplyChainLoadsController.cs` (comment and log lines),
the LR-9 files (`wwwroot/assets/js/SupplyChain/Loads/{index.js, index.l10n.js}`, `Views/SupplyChain/Loads/_IndexL10n.cshtml`,
`Resources/Views/SupplyChain/Loads/LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx`) with `frontend/Diten.Web.Tests/{Forms/LoadFormContractTests.cs, JavaScript/LoadIndexBehaviorTests.cs}`
and the Loads controller tests. **Early warning (r2, F-5):** those two Web tests assert the exact text LR-9 changes — the key list at
`LoadFormContractTests.cs:14` and the whole script line of `wwwroot/assets/js/SupplyChain/Loads/index.js:450` at
`LoadIndexBehaviorTests.cs:18` — so they turn red as soon as the page changes; they are edited in the same commit as the page and the resx
files, not afterwards, and S-LC-7 covers them. Contract files (31.2) only by applying the CT patch, once, for both modules. Not written
under this pack: `gateway/**`, service `Program.cs`, any building-block or Platform file, any Shipment, Returns or Claims source (the Claims
sources of the same PR are changed under MOD-0187 DL-2).

**Audited Events (AUD-001):** DL-2 adds no write command; the audit rows of the two write commands, `CreateLoadCommand` (operation
`createLoadPlan`; r2 corrects r1, which wrote `CreateLoadPlanCommand` — no such type, see `Commands/CreateLoadCommand.cs:6`) and
`TransitionLoadCommand`, are unchanged (the module-local `loads_audit` row keeps its fields; only the `CorrelationRoot` value source
changes, LR-3). **Central audit (BL-501;
r2, F-3):** the central row (`central_audit_outbox`, enlisted with the load id at `LoadRepository.cs:74`) carries the correlation of the
request — the trace of the command — while the module row in `loads_audit` carries the root of the load; on create the two are equal, on a
transition they differ, and that is intended (LC-11). This is measured, no longer an inference: the recorder takes the correlation from
the scope (`CentralAuditRecorder.cs:110`), the SupplyChain scope adapter returns the request context value
(`SupplyChainCentralAuditScope.cs:52`), and the Loads gate sets that value from the request header (`LoadContextMiddleware.cs:92`). A nil
trace is replaced by the own id of the central row (same recorder line). DL-2 changes neither the recorder nor the scope adapter and keeps
the assignment of `:92`.

### 31.7 Open items

- **O-185-1 — closed (r2).** Option C for Loads is confirmed: Beste, 2026-11-27 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md`
  item 3).
- **O-185-2 — closed (r2).** One SHIPMENT-BUNDLE 3.8.0 for Claims and Loads (same record, item 3), delivered as one work package and one
  PR whose patch owner is the MOD-0187 DL-2 work package (CT, 2026-11-30; 31.2). The base is 3.7.0; exchanging the numbers if 3.7.0 is
  still gated stays a CT decision under the same item and is not a question of this pack.
- **O-185-3 (CT):** `LoadSummary.lifecycleCorrelationId` (D185-ROOT-ACQ-01) stays in the contract as an optional field; no client needs it
  after r1. Proposal: keep it (removing a field is not additive); a later version may deprecate it.

r2 opens no new item. The nil rule (LR-10) and the one delivery (31.2) are CT decisions of 2026-11-30, applied here; they were given with
the r2 dispatch, and their record file is CT work, not part of this pack.

### 31.8 Revision r1 — what changed and why

| Place | Before r1 | r1 |
|---|---|---|
| Front matter | no `revision`, no `approval_status` | `revision` r1, `approval_status: pending`, `status_note` r1 sentence |
| §7 | — | SHIPMENT-BUNDLE 3.8.0 (proposed) + `loads-semantics-v3.2.0.md` row |
| §16 correlation item | ✅ MET (every command under the root) | ↻ RE-MEASURE by LC-3, LC-4, LC-8 |
| §30.3 | replay under a different root → 409 | r1 note: replay by key and fingerprint; the code leaves the page (LR-5, LR-9) |
| §31, slice table | — | new |

No other section changes meaning. Earlier text describing the same-root rule (§23 rows "Correlation" and "Same key/payload, different
correlation", §26, annex D185 citations) is history; where it conflicts with §31, §31 governs from DL-2 on.

### 31.9 Revision r2 — review closure and what changed

r2 (2026-11-30) closes the independent review `docs/records/reviews/MOD-0185/2026-11-30-27ac8bca.md` of r1 (LF sha256
`27ac8bcaa911bacdc6458f0c202ed93a17dfe2c27fe748cad7a108539e4b911c`; KOŞULLU; 2 ORTA, 3 DÜŞÜK). Each finding was measured again on
`origin/main` `e51672524` before it was closed. The CT decisions applied are those of 2026-11-30, given with the r2 dispatch. Scope stays
DL-2; no rule of r1 changes meaning except where a row below says so.

| Finding | Measured on `origin/main` `e51672524` | Closed by |
|---|---|---|
| F-1 ORTA — which slice carries the 3.8.0 patch, and in what order | Holds, and is tighter than written: the parity test reads every `code:` of the one YAML (`ContractErrorCodeParityTests.cs:16`) and compares it with the one constants file in both directions (`:27`, `:35`), so the patch and both constant removals cannot be split; both repositories return their code as a string literal (`LoadRepository.cs:17`, `:45`; `ClaimRepository.cs:32`, `:71`, `:102`), so a patch-first PR would still compile. The constant has one user outside its own file, `ReturnReceiptCoordinator.cs:50`, which is why MOD-0186 DL-6 comes first (LR-7) | 31.2 "One delivery": one work package and one PR, patch owner MOD-0187 DL-2, the DL-2 of this pack its second part; table P-1…P-4; LC-9 with S-LC-9b; 31.6; §7; slice note. O-185-2 closed |
| F-2 ORTA — a nil UUID becomes a root | Holds. The header parser accepts any `D`-format UUID, nil included (`LoadContextMiddleware.cs:11-20`); `:59` refuses only a missing or non-UUID header; the repository stores the request value as the root (`LoadRepository.cs:40`). Annex v3.1.0 says a nil is valid (`:115`, `:178`) and expects a stored nil (`:209`). No Loads test sends a nil correlation today (searched `Tests/Loads`) | LR-10 (refused, 400 `INVALID_REQUEST`), LR-1, LR-6; L-2 and L-4 (one rule in annex v3.2.0); LC-10 with S-LC-10; the middleware added to 31.6 |
| F-3 DÜŞÜK — which correlation the BL-501 central row carries | Measured, no longer an inference: recorder `CentralAuditRecorder.cs:110`, scope adapter `SupplyChainCentralAuditScope.cs:52`, gate `LoadContextMiddleware.cs:92` — the correlation of the request. The repository enlists with the load id (`LoadRepository.cs:74`) | the central-audit sentence of 31.6; LC-11 with S-LC-11 |
| F-4 DÜŞÜK — the publication state of annex v3.1.0 is not stated | Measured: published on 2026-09-26 (owner decision, independent verification 6 of 6, CT ACCEPTED); bytes unchanged since (LF sha256 `9d8a3706…f5034`). The "NOT PUBLISHED" header (`:3`) and the "Publication HELD" descriptions (`docs/analysis/contracts/shipment-bundle.openapi.yaml:698`, `:1078`, `:1088`) are wording inside the published bytes | the paragraph "Annex v3.1.0 is published" of 31.2; L-1 and L-4 replace the wording |
| F-5 DÜŞÜK — two Web tests assert the exact line that changes | Holds: `LoadIndexBehaviorTests.cs:18` asserts the whole script line of the page (`index.js:450`) and `LoadFormContractTests.cs:14` lists the key; both files are already in the owned list | the early-warning sentence of 31.6; LC-7 unchanged |

Also measured for r2, because the review had not read them: the Gateway drops the caller value and forwards the correlation it minted
(`gateway/Diten.ApiGateway/Observability/CorrelationPropagationDelegatingHandler.cs:24-27`; minted at
`services/Diten.Platform.Common/src/Diten.Platform.Common/Observability/CorrelationIdMiddleware.cs:74`), so the premise of the Cause
paragraph holds in code. Three r1 details were wrong and are corrected: L-1 gave the `queryLoads` and `createLoadPlan` description lines
to the operation after each; L-2 was one line off; 31.6 named a command type that does not exist. Not measured: a live Gateway run (LC-8
is the live row), stored data (whether any load has a nil root), and the Returns sources as MOD-0186 DL-6 will leave them.

Change log (r1 → r2):

| Place | r1 | r2 | Finding |
|---|---|---|---|
| Front matter `revision`, `status_note` | r1 | r2 named; `status` and `approval_status` unchanged | — |
| §7 contract row | "proposed"; number and base a CT decision | number set; the versions before it and the one PR stated | F-1 |
| §31 header, Decision | C to be confirmed (O-185-1) | r2 note; C confirmed | — |
| 31.1 LR-1, LR-6, LR-7; new LR-10 | nil not named; constant removal "in the same change" | a nil is never a root; the removal is made once in the shared contract commit | F-1, F-2 |
| 31.2 | proposed number; "same commit" as a proposal; L-1 attribution; L-2 at `:3336-3343`; "appears nowhere in the contract"; v3.1.0 state not stated | number set; P-1…P-4; "Annex v3.1.0 is published"; "One delivery"; L-1 and L-2 re-measured; L-3 says "no `code:` occurrence"; L-4 adds `:213`, the one nil rule and the header wording | F-1, F-2, F-4 |
| 31.3, 31.4 | — | the nil refusal named; this DL-2 is the second part of the MOD-0187 work package | F-1, F-2 |
| 31.5 | LC-1…LC-9 | LC-6 names its two cases; LC-9 at the head of the one PR, S-LC-9b; new LC-10 and LC-11 with sabotages | F-1, F-2, F-3 |
| 31.6 | middleware not listed; `CreateLoadPlanCommand` | `LoadContextMiddleware.cs` and `LoadAtomicityTests.cs` added; the constant edit made once by the shared work package; early warning for the two Web tests; `CreateLoadCommand`; central-audit sentence | F-1, F-2, F-3, F-5 |
| 31.7 | O-185-1 and O-185-2 waiting | both closed; no new item | F-1 |
| Slice table DL-2 and its note | r1; LC-1…LC-9 | second part of the MOD-0187 DL-2 work package, one PR; LC-1…LC-11 | F-1 |

Not changed by r2: §1–§30, 31.8, every other rule and row of §31, the `status` and `approval_status` fields. Earlier texts: before r1 the
LF sha256 was `88716c8a493ab1be67bb26cfc0a6be5638c804dd578de7f5661c53f31f31a859` (main `85e3b1eec`); r1 is `27ac8bca…b911c`. r2 needs a
narrow re-review (CT-APR-02) before the CT-APR-01 row.

## 32. Yük planı durum geçişi ekranı; durum kaydı görünümü ve sayfalı liste — DL-3 (r3 ve r4)

> **Revizyon r3 (2026-12-03).** D-15 = K-043 ("Yük planı durum geçişleri için ekran düğmeleri";
> `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:54`). Sahip kararı:
> `docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01.md` (Beste, 2026-12-03,
> `ct-owner-decisions-2026-12-03-09.md` NN-1…NN-5; devam: `ct-owner-decisions-2026-12-03-11.md` PP-3). Kod gerçekleri `origin/main`
> `9ecce653c` üzerinde ölçüldü (bu bölümün andığı servis, Web, sözleşme ve annex dosyaları CT çalışma ağacının HEAD'i `ce2e1f983` ile
> bayt bayt aynı: `git diff --stat` boş). **Kod izni değildir:** r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı CT-APR-01 satırı
> (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP) ister. **[Çıkarım]** işaretli cümleler koddan çıkarımdır, canlı ölçüm değildir.
>
> **Revizyon r4 (2026-12-04).** r3'ün (LF sha256 `1feda2adb02bc07b1b7c01681069f9fe1d39b592b9bd79ee635a0ae99ae2dfb9`) bağımsız incelemesi
> `docs/records/reviews/MOD-0185/2026-12-04-1feda2ad.md` (KOŞULLU; 0 ENGEL, F-1…F-3 ÖNEMLİ, F-4…F-8 DÜŞÜK) ve sahip kararları
> `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-02.md` SS-1…SS-7, SS-10, SS-11 (Beste) işlendi. SS-1, SS-2, SS-4 ve SS-7
> r3'ün varsayılanlarını değiştirdi: DL-3 artık durum geçmişini ve iptal notlarını gösterir, gelecek `occurredAt`'i reddeder, listeyi
> sunucudan sayfalı alır ve modül rol şablonunu ayrı bir alt madde (RT, 32.11) olarak taşır. Kod gerçekleri `origin/main` `600d5ec27`
> üzerinde ölçüldü; r3'ün andığı Loads servis kodu, Web Loads ve Claims adaptörleri, Loads ve Shipments sayfaları, sözleşme, annex,
> `ocelot.json` ve `EntitlementPermissionSyncService.cs` `9ecce653c` ile bayt bayt aynı (`git diff --stat 9ecce653c origin/main` bu yollar
> üzerinde boş). r4'ün yeni ölçümleri `origin/main` `600d5ec27`'dendir. **Kod izni değildir:** r4 dar bağımsız inceleme (CT-APR-02) ve r4
> baytlarına bağlı tek CT-APR-01 satırı ister (32.0 "Onayın kapsamı"). DL-2 kuralları ve kabul ölçütleri (§31) r4'te değişmez.
>
> **Revizyon r4b (2026-12-04).** r4 (LF sha256 `ce5343366737ca286069b42aebc7d6854ca0ad600a28c6cc4fc27d62f75304de`, commit `ac259f6db`)
> onaylanmadan, sahip ve CT kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md` TT-1…TT-6 ile r4b'ye döndü:
> TT-2 kapsamı genişletir (sunucu taraflı dışa aktarma; LU-25, LU-26), TT-1 gelecek tarih payını 5 dakika yapar, TT-3 `auth.users.lookup`'ı
> RT içeriğine ekler, TT-4 / TT-5 P-5'i küçük sürüm 3.9.0 olarak bağlar, TT-6 RT'nin yerini teyit eder. Yeni ölçümler `origin/main`
> `600d5ec27`'dendir. **Kod izni değildir:** r4b dar bağımsız inceleme (CT-APR-02) ve r4b baytlarına bağlı tek CT-APR-01 satırı ister.
> §31 r4b'de de değişmez; günlük 32.13.
>
> **Revizyon r4c (2026-12-04).** r4b'nin (LF sha256 `c9da85ddbf0b53dea4b8f9dd5cf64cdc5753f0d6cde3d99bd8d1c4de38023d74`) bağımsız
> incelemesi `docs/records/reviews/MOD-0185/2026-12-04-c9da85dd.md` (KOŞULLU; F-1…F-8) incelemenin önerileriyle kapatıldı; VV-1
> (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md`, CSV + Excel) bütün ilgili yerlere işlendi; F-7 CT kararıyla yazıldı.
> **Kod izni değildir:** r4c farkına dar bakış (CT-APR-02) ve r4c baytlarına bağlı tek CT-APR-01 satırı ister. §31 r4c'de de değişmez;
> günlük ve bulgu kapanışı 32.14.
>
> **Revizyon r4d (2026-12-04).** r4c'nin (LF sha256 `a976e3eb42786c7daa510d458749d5d20d579ecbb375d0a4c65025071631111a`) dar bakışı
> `docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md` (UYGUN; F-1, F-2 DÜŞÜK) ve kararlar `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md` YY-1…YY-3, YY-6,
> YY-7 işlendi: RT (32.11) Auth kulesinin paketine geçti ve içeriği `LoadPlanner` oldu; geçmişte "kim" artık servisin kayıt anında yazdığı
> addır (LU-18, LU-19); F-7 kuralı T-3 ve T-5'te. **Kod izni değildir:** r4d farkına dar bakış (CT-APR-02) ve r4d baytlarına bağlı tek
> CT-APR-01 satırı ister. §31 r4d'de de değişmez; günlük 32.15.

### 32.0 Kararlar ve künye

| Karar | Özü | Bu bölümde |
|---|---|---|
| NN-1 (S-2) | Seçenek B: DL-2'den sonra ayrı DL-3, liste satır eylemi | 32.1, LU-1 |
| NN-2 (S-3) | İptalde ek onay penceresi ve zorunlu not | LU-4 (ekran), LU-5 (servis), 32.4 (sözleşme) |
| NN-3 (S-4) | `occurredAt` geçmiş tarih alır; varsayılan "şimdi"; gelecek / alt sınır paketle hizalanır | LU-3 (r4: SS-2 ile gelecek yasak) |
| NN-4 (S-5) | Geçiş yapan rol `supplychain.carriers.read` ve `supplychain.shipments.read` alır; yeni anahtar yok | LU-10 |
| NN-5 (S-7) | DL-3'ü merkez geliştirir | 32.8 |
| SS-1 (r4; O-185-7, F-1) | Geçmiş de kapsamda: yük planının durum geçmişi (kim, ne zaman, hangi durumdan hangisine) ve iptal notları ekranda | LU-16…LU-19, LU-23; 32.4 T-3, T-6; LUC-15…LUC-18, LUC-23 |
| SS-2 (r4; O-185-9, F-1) | `occurredAt` için gelecek tarih yasak, geçmiş serbest; sözleşme / annex değişikliği, P-5 | LU-3, LU-22; 32.4 T-1, T-3; LUC-5, LUC-14; O-185-13 |
| SS-3 (r4; O-185-10, F-1) | Yalnız boşluktan oluşan not boş sayılır; ekran kaydetmez, servis 400 `INVALID_REQUEST` | LU-4, LU-5 (değişmez; teyit) |
| SS-4 (r4; O-185-12, F-1) | Kiracı yöneticisinin elle ataması geçerli kalır; ayrıca modül rol şablonu (Auth, XMC-001) | LU-10; 32.11 (RT) |
| SS-5 (r4; O-185-6, F-2) | Seçenek A: tek onay satırı r4 baytlarına bağlanır ve DL-2 + DL-3'ü kapsar; r2 satırı bırakılır | aşağıda "Onayın kapsamı"; dilim notu |
| SS-6 (r4; O-185-8) | Bağımsız UI doğrulaması DL-3 kabulüyle kapanır | LU-24, LUC-24; §30.5 r4 notu |
| SS-7 (r4; O-185-11, F-3) | Liste sunucudan sayfa sayfa gelir (`data_mode: server`); `queryLoads` sayfalama, P-5 | künye; LU-20, LU-21; 32.4 T-5; LUC-19…LUC-22 |
| SS-10 (r4; O-185-4, O-185-5) | P-5'in sınıfı, numarası ve yaması bu CT oturumunda belirlenir (MVP-6 hattı merkezde) | 32.4 "Sürüm önerisi"; 32.9 |
| SS-11 (r4; SS-4) | Rol şablonu için Auth onayı Ali'ye (GMG-ERP) yazılı sorulur; yanıta kadar açık kapı, Auth'a dokunulmaz | 32.11; 32.8 |
| TT-1 (r4b; O-185-13) | Gelecek `occurredAt` payı 5 dakika: sunucu saati + 5 dakikaya kadar kabul, ötesi 400 `INVALID_REQUEST`; ekran aynı payla | LU-3, LU-6, LU-22; 32.3; 32.4 T-1, T-3; LUC-7, LUC-14 |
| TT-2 (r4b; O-185-14) | Sunucu taraflı dışa aktarma DL-3'e girer: geçerli arama ve sıralamayla bütün kayıtlar, CSV (VV-1 ile CSV + Excel); kiracı ve izin sınırı liste ile aynı; uç P-5'e, Gateway rotası `integration-agent` | 32.1; LU-15, LU-21, LU-23, LU-25, LU-26; 32.3; 32.4 T-3, T-8; LUC-22, LUC-23, LUC-25, LUC-26; O-185-17 |
| TT-3 (r4b; O-185-16) | `auth.users.lookup` rol şablonuna girer; yönetici elle de atayabilir; şablonun tamamı Ali'nin XMC-001 onayını bekler. **r4d: YY-2 ile geçersiz** — `auth.users.lookup` şablona girmez; ad YY-3 ile servisten | LU-19; 32.11 |
| TT-4 (r4b; O-185-4) | P-5 küçük sürüm, gerekçeli istisna | 32.4 "Semver sınıfı" |
| TT-5 (r4b; O-185-5) | P-5 = 3.9.0; sıra 3.6.0 → 3.7.0 → 3.8.0 → 3.9.0 | §7; 32.4 P-5 ve "Numara" |
| TT-6 (r4b) | RT DL-3 içinde ayrı kapılı alt madde kalır; DL-3 kabulü RT'yi beklemez; RT iş notu ayrı ve yalnız Ali'nin onayından sonra | 32.11; 32.8; dilim notu |
| VV-1 (r4b / r4c; O-185-17) | Dışa aktarma biçimi **CSV + Excel**: `exportLoads` `format=csv` (varsayılan) ve `format=xlsx` verir; ortak liste bileşeni (`diten-datatable.js`, `dt-defaults.js`) değişmez; MOD-0143 DL-5 (V-2) ile aynı davranış; TT-2'nin "CSV" ifadesi genişler (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md`) | LU-25, LU-26; 32.3; T-8; LUC-25, LUC-26; 32.8; dilim notu |
| F-7 (r4c; CT; r4d: YY-6) | Sayfasız ama `search` / `orderBy` / `orderDir` taşıyan `queryLoads` eski biçimi döndürür; `total` süzme sonrası sayı; `filteredTotal` yok (geriye uyum; `items.length == total`); sayfalıda `total` arama öncesi, `filteredTotal` arama sonrası. Karar kaydı `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md` YY-6 | LU-20; LUC-20; r4d: T-3, T-5 |
| YY-1 (r4d; O-185-15) | Ali XMC-001'i onayladı; şablonu Auth kulesi kendi paketinde yazar, Ali onaylar; rol kodu `LoadPlanner`, görünen ad "Yük planlama"; içerik `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition`; kiracı modülü aldığında uygulanır, var olan kiracıları Auth kulesi ölçer | 32.1; LU-10; 32.8; 32.9; 32.11 |
| YY-2 (r4d) | Şablon yalnız modülün kendi anahtarlarını verir; `supplychain.carriers.read`, `supplychain.shipments.read`, `auth.users.lookup` elle atanır; TT-3'ü geçersiz kılar | LU-10; LU-19; 32.11 |
| YY-3 (r4d) | Geçmişte "kim": işlemi yapanın görünen adı kayıt anında `loads_audit`'e yazılır (anlık kopya); Auth'a çağrı yok, ek izin yok; eski satırda kısa kimlik; `display-label` çözümü düşer | LU-16…LU-19; 32.4 T-3, T-6; LUC-12, LUC-15…LUC-18; 32.6; 32.7 |
| YY-6 (r4d; dar bakış F-1, F-2) | F-7 kuralı P-5 yamasında T-5 ve T-3'e açıkça yazılır | 32.4 T-3, T-5 |
| YY-7 (r4d) | Ali iki şablonu da onayladı; Auth sırasında önce `LoadPlanner`, sonra `SupplierEvaluator` (MOD-0147); ikisi de Auth'taki mevcut iki işten sonra | 32.8; 32.11 |


r3'te açık kalan S-1, S-6 ve S-8 r4'te kapandı: S-1 = SS-1, S-6 = SS-6, S-8 = SS-5. r4'te açık kalanlar 32.9'dadır. r4b'de O-185-4,
O-185-5, O-185-13, O-185-14 ve O-185-16 kapandı (TT-1…TT-5); açık kalanlar yine 32.9'dadır. r4c: O-185-17 VV-1
ile kapandı; açık soru yalnız O-185-15'tir (Ali). r4d: O-185-15 YY-1 ile kapandı; açık sahip sorusu kalmadı. YY-4 (MOD-0147)
ve YY-5 (Ali'ye dönüş metni) bu paketi değiştirmez.

**Künye neden `draft` değil.** `status: ready-for-dev` ve `approval_status: pending` korunur. Gerekçe: (1) S-49 — onay satırı künyesi
`ready-for-dev` olan sürüme yazılır; `draft` künyede `scripts/pack_approval.py` uyarır ve satır kodu yetkilendirmez
(`scripts/pack_approval.py:1511-1512`, `:1541`). (2) Emsaller: MOD-0186 r11/r12 yeni dilim DL-6'yı `ready-for-dev` / `pending` künyesiyle
ekledi; MOD-0187 r2 aynı; MOD-0192 r4b `ready-for-dev` künyeyle "Kod izni yok … CT-APR-02 ve CT-APR-01 bekler" notunu taşır; MOD-0023-FU05
r6d künyesini S-49 için `ready-for-dev`'e çekti (commit `e03d20351`). (3) Bu paket ayrıca DL-2 için bekleyen bir onaya sahiptir
(`execution/approvals/approvals.tsv:121`); `draft` künye o onayı da okunamaz kılar. Kod kapısı künye değil, sürüme bağlı onay satırıdır.

**`data_mode: server` (r4, SS-7, F-3).** Künyeye eklendi. Yük planı kiracının sınırsız eklediği bir varlıktır
(`.antigravity/rules/module-pack-standard.md` "Veri modeli kararı": sınırsız varlık → `server`). Karar DL-3'te uygulanır (LU-20, LU-21);
DL-3 birleşene kadar sayfa DL-1'deki gibi istemci modundadır ve `verify_datatable_page.py` bunu sapma olarak raporlar (LU-15).

**Onayın kapsamı (r4, SS-5, F-2).** Tek CT-APR-01 satırı r4 baytlarına bağlanır ve **DL-2 + DL-3'ü birlikte** kapsar; DL-2 de bu satırı
bekler. r2'nin bekleyen satırı (`approvals.tsv:121`, `02ac2e24…`) bırakılır: `approvals.tsv` yalnız eklenir, satır silinmez; satır r2
baytlarına bağlı olduğu için r4 main'e girdiğinde güncel paketle eşleşmez ve hiçbir şeyi yetkilendirmez. **DL-2 kuralları ve kabul
ölçütleri r2 ile bayt bayt aynıdır; §31'e yalnız §31.3'e bir r3 notu eklendi** (r3 incelemesi F-6; r3'ün "DL-2 metni r2 ile aynıdır"
cümlesinin düzeltilmiş hali). r4 §31'e dokunmaz. Önerilen satır notu dilim notundadır. Satırın `whole_pack` taşımaması önerilir: alt madde
RT (32.11) Ali'nin ayrı XMC-001 onayına bağlıdır ve DL-3'ün iş notu onu kapsamaz. **r4b:** r4 onaylanmadı; tek satır r4b baytlarına
bağlanır, kapsamı aynıdır (DL-2 + DL-3; RT ayrı kapılı, TT-6) ve DL-3 dışa aktarmayı da kapsar (TT-2). Önerilen not dilim notundadır (r4b).
**r4c:** r4b onaylanmadı; tek satır r4c baytlarına bağlanır, kapsam aynıdır. Önerilen not dilim notundadır (r4c).
**r4d:** r4c onaylanmadı (dar bakışı UYGUN, `docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md`); YY-1…YY-3 RT'yi ve LU-19'u
değiştirdiği için tek satır r4d baytlarına bağlanır; kapsam DL-2 + DL-3; RT'nin şablonu bu paketin kodu değildir (Auth kulesinin paketi).
Önerilen not dilim notundadır (r4d).

### 32.1 Kapsam

| Kapsamda | Kapsam dışı |
|---|---|
| `/SupplyChain/Loads` listesinde satır eylemi `CHANGE_STATUS` ("Durumu değiştir"); geçiş offcanvas'ı (hedef, `occurredAt`, not); iptalde onay penceresi | Detay sayfası, by-ID GET, düzenleme, silme, toplu geçiş, yeni durum ya da ok. **r4:** r3'ün "geçiş geçmişi ya da not görüntüleme" dışlaması SS-1 ile kalktı |
| **r4 (SS-1):** her satırda Golden Slim hızlı görünümü (`_DetailsQuickView.cshtml`): satırın özeti ve **durum geçmişi** (sıra, önceki → yeni durum, kim, işlem zamanı, kayıt zamanı, not; iptal notları dahil) | Geçmişte düzeltme ya da silme; geçmişin dışa aktarılması; `loads_audit`'in referans anlık görüntüsü (`References`) ve kök (`CorrelationRoot`) gösterimi |
| **r4 (SS-1):** sözleşmeye yeni okuma `queryLoadHistory` (aday ad; `GET /loads/{loadId}/history`), servis uygulaması, `loads_audit`'e `OccurredAt` yazımı ve geçmiş dizini (LU-17, LU-18) | Geçmişin geriye dönük doldurulması (DL-3'ten önce yazılmış satırlarda `occurredAt` boş kalır) |
| **r4 (SS-7):** `queryLoads` sunucu taraflı sayfalama, arama ve sıralama (sözleşme, servis, Web adaptörü, `DitenDataTable.createList` sunucu modu) | r4'ün "sunucu dışa aktarması kapsam dışı" satırı TT-2 ile kalktı (aşağıdaki r4b satırı) |
| **r4b (TT-2):** sunucu taraflı dışa aktarma — yeni okuma `exportLoads` (aday ad; `GET /loads/export`): listenin arama, sıralama ve süzgeçleriyle eşleşen bütün satırlar; ortak `Diten.BuildingBlocks.ListExport` yapı bloğu; Web adaptöründe `api/export`; ekranda `export: { mode: 'server' }` (LU-25, LU-26) | 50 000'den fazla satır için arka plan işi (BL-452 paket 4; 413 döner); ayrı dışa aktarma izin anahtarı (BL-452 paket 3); dışa aktarma denetim kaydı; geçmişin dışa aktarılması |
| Web adaptöründe geçiş rotası, r4'te geçmiş rotası ve sayfalı liste (Gateway 5000 üzerinden) | Servis `Program.cs`, manifest, izin kataloğu |
| **r4:** Gateway'e tek yeni rota (`/api/shipment-bundle/loads/{loadId}/history`, GET) — yalnız `integration-agent` iş notuyla (LU-23); **r4b:** ikinci yeni rota `/api/shipment-bundle/loads/export` (GET; TT-2) | Var olan Loads Gateway rotalarında değişiklik |
| Servis: iptal geçişinde notun zorunlu olması (`LoadWire.TransitionValid`), r4'te gelecek `occurredAt` reddi (`TransitionLoadValidator`; r4b: 5 dakika pay, TT-1) ve testler | Durum makinesi (`LoadLifecycle.cs:4-9`), referans okuma kuralları (LIVE-185), atama ve bırakma kuralları |
| Sözleşme: P-5 yaması, yalnız CT yamasının uygulanmasıyla (32.4) | 3.8.0 yaması ve §31.2; MOD-0183 / MOD-0186 / MOD-0187 dosyaları |
| **r4 (SS-4, SS-11):** alt madde RT — modül rol şablonu; yalnız Ali'nin yazılı XMC-001 onayından sonra, ayrı iş notuyla (32.11) | Onaydan önce herhangi bir Auth dosyası; **r4d (YY-1):** onaydan sonra da hiçbir Auth dosyası bu paketin değildir — şablonu Auth kulesi kendi paketinde yazar |

**[Çıkarım]** Bugün Gateway arkasında her `transitionLoad` 409 döner (§31 "Cause"); DL-2 LR-2 karşılaştırmayı kaldırır. DL-3 bu yüzden
DL-2 PR'ı birleşmeden başlamaz; sayfa hiçbir kök bilgisi okumaz ve göndermez (`LoadSummary.lifecycleCorrelationId` kullanılmaz, O-185-3).

### 32.2 Kurallar

| # | Kural |
|---|---|
| LU-1 | **Yüzey.** Var olan sayfa (`_LayoutTenantShell`, GoldenReferenceSlim, DataTables v2; §30.1). Tablonun sonuna bir eylem sütunu eklenir (Golden Reference Slim deseni: `targets: -1`, `className: 'cell-fit all'`, `window.DitenDataTable.renderActions`; `frontend/Diten.Web/wwwroot/assets/js/DevEnablement/GoldenReferenceSlim/index.js:210-223`). **r4:** sütunda iki eylem vardır: "Görüntüle" (`quickView`, `js-quick-view`, her satırda; LU-16) ve "Durumu değiştir" (yalnız `canTransition` varken ve satır terminal değilken). Completed ve Cancelled satırlarında "Durumu değiştir" çizilmez (terminal durum, §8); "Görüntüle" çizilir. "Durumu değiştir", modülün kendi partial'ı `Views/SupplyChain/Loads/_TransitionOffcanvas.cshtml`'deki offcanvas'ı açar (emsal `Views/SupplyChain/Shipments/_TransitionOffcanvas.cshtml`); offcanvas başlığında yükün `loadNumber`'ı LTR ve kaçışlı gösterilir. Liste sunucu modundadır (r4, LU-21); r3'ün `serverSide: false` ifadesi r4 ile geçersizdir. |
| LU-2 | **Hedefler.** Seçenekler yalnız dondurulmuş oklardan, satırın o anki durumuna göre: Draft→Planned\|Cancelled; Planned→Tendered\|Cancelled; Tendered→Accepted\|Cancelled; Accepted→Dispatched\|Cancelled; Dispatched→Completed (§22 "Frozen transition description"; `LoadLifecycle.cs:4-9`). Etiketler var olan `Status*` anahtarlarından; tel değeri sözleşmenin İngilizce adı. Ekrandaki süzme kolaylıktır, kural değildir: arka uç yetkilidir (422 `INVALID_LOAD_TRANSITION`). |
| LU-3 | **`occurredAt` (NN-3; r4: SS-2).** `datetime-local` alanı; varsayılan değer **formun açıldığı an** (kullanıcının yerel saati, dakikaya yazılır: `wwwroot/assets/js/SupplyChain/Loads/index.js:71` saniye yazmaz), gönderimde aynı an UTC olarak gider; kullanıcının saat diliminde olmayan bir yerel saat reddedilir (§30.2 `plannedDepartAt` kuralı). **Geçmiş tarih girilebilir; alt sınır yoktur.** **Gelecek tarih yasaktır (r4, SS-2; r4b, TT-1: 5 dakika pay):** gönderimde girilen an tarayıcının o anki saatinden **5 dakikadan fazla** ilerideyse istek gönderilmez (alan dakikaya yazıldığı için ekranda sınır dakikadır: tarayıcı saati 10:00:00 iken 10:05 gönderilir, 10:06 gönderilmez), alanda yerelleştirilmiş uyarı (`OccurredAtFuture`) çıkar, form açık kalır, anahtar ve korelasyon değişmez. Ekrandaki kontrol kolaylıktır; yetkili kural serviste ve sunucu saatiyle LU-22'dir (aynı 5 dakika pay; TT-1). r3'ün "Gelecek tarih ve alt sınır yasağı yoktur — ne serviste ne ekranda" cümlesi ve annex `docs/analysis/contracts/loads-semantics-v3.1.0.md:151` atfı r4'te yalnız geçmiş tarih için geçerlidir; gelecek yasağı annex değişikliğidir ve P-5'e girer (32.4 T-3). Varsayılan bir kez, form açılınca konur; yeniden deneme aynı gövdeyi gönderir (LU-7). Alanın yanında kullanıcının saat dilimi gösterilir (Shipments emsali `occurredAtZone`). |
| LU-4 | **Not ve iptal onayı — ekran (NN-2; r4: SS-3 teyit).** Not alanı her hedefte görünür. Hedef Cancelled ise not **zorunludur**: boş ya da yalnız boşluktan oluşan not gönderimi engeller ve alanda yerelleştirilmiş uyarı çıkar. Hedef Cancelled ve not geçerliyse **ek onay penceresi** açılır: paylaşılan `window.showConfirm` (MOD-0013 `_GlobalConfirmation`; emsal `wwwroot/assets/js/SupplyChain/Claims/index.js:731-736`), metin iptalin geri alınamadığını ve yükün sevkiyat atamalarını bıraktığını söyler (annex `:11`; §28 "released only on Cancelled"). Onay verilmezse istek gönderilmez, form açık kalır, anahtar ve korelasyon değişmez. Diğer hedeflerde ek pencere yoktur (formdaki gönder düğmesi onaydır). Not metni kırpılmadan, yazıldığı gibi gönderilir; uzunluk sınırı yoktur (sözleşmede yok, §22). |
| LU-5 | **Not — servis (NN-2; r4: SS-3 teyit).** `transitionLoad` gövdesinde `targetStatus` = `Cancelled` iken `note` yoksa, `null` ise ya da boşluk dışı en az bir karakter içermiyorsa istek **400 `INVALID_REQUEST`** ile reddedilir. Kural `LoadWire.TransitionValid`'e (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Loads/LoadModels.cs:46`) eklenir; `TransitionLoadValidator` onu zaten çağırır ve doğrulama hatası `ValidationBehavior` ile 400 `INVALID_REQUEST` olur (`Application/Behaviors/ValidationBehavior.cs:11`). Diğer hedeflerde not isteğe bağlı kalır (annex `:137`: yokluk ve `null` eşdeğer, boş dize farklı). Kabul edilen not değiştirilmeden saklanır (`loads_audit.Note`, `Persistence/Features/Loads/LoadRepository.cs:70`) ve parmak izine bugünkü gibi girer (`LoadRequestFingerprint.cs:9`). Yeni hata kodu yok; `ContractErrorCodes` ve `ContractErrorCodeParityTests` değişmez. **r4b:** bu cümle not kuralı içindir; dışa aktarma (LU-25) ortak yapı bloğunun üç kodunu sözleşmeye ve `ContractErrorCodes`'a ekler. |
| LU-6 | **Aşama ve tekrar.** LU-5 annex'in 5. aşamasındadır (path → query → content type → JSON/şema; `loads-semantics-v3.1.0.md:68`): kimlik doğrulama, izin, başlık ve kapsam eşitliğinden **sonra**, alım kaydı (6), yük hedefi ve yaşam döngüsü (7) ve referans okumalarından **önce**. Sonuçlar: notsuz bir iptal Completed bir yükte 422 değil 400 alır; başka kiracının ya da silinmiş bir yükün kimliğiyle notsuz iptal de 400 alır (yükün varlığına bakılmadan; varlık sızmaz); notlu istekte 404 `LOAD_NOT_FOUND` kuralı değişmez. Annex `:132` gereği ("Aynı key + invalid payload → 400, receipt karşılaştırmasından önce") DL-3'ten önce notsuz yapılmış bir iptalin aynı anahtarla tekrarı 400 alır, özgün sonucu almaz. **r4 (F-4):** bu, o istekler için annex `:134` ("Commit sonrası HTTP yanıtı kayıp → aynı-key retry orijinal başarıyı getirir") ve `:135` ("Sonraki lifecycle değişiminden sonra eski receipt → orijinal tarihsel response") satırlarının istisnasıdır ve P-5 annex'inde adıyla yazılır (32.4 T-3). LU-22 için de aynısı geçerlidir: P-5'ten önce kabul edilmiş, gelecek `occurredAt` taşıyan bir geçişin tekrarı, o an hâlâ sunucu saati + 5 dakikadan ilerideyse (r4b, TT-1) 400 alır. Reddedilen istek hiçbir şey yazmaz ve anahtar tüketmez (annex `:137`). |
| LU-7 | **Niyet, anahtar, korelasyon.** Açılan bir geçiş formu bir niyettir (§30.3): `Idempotency-Key` ve `X-Correlation-Id` form açılınca üretilir, kapanana dek korunur; korelasyon çağrının izidir, kök değildir (LR-8). Belirsiz sonuçtan (5xx, ağ hatası) sonra yeniden deneme aynı anahtar ve aynı gövdeyle gider. Gövde değiştirilip aynı anahtarla gönderilirse 409 `IDEMPOTENCY_KEY_REUSED` döner: form durur, girdileri korur, yeni anahtar üretmez; kullanıcı formu kapatıp yeniden açar. 200 `idempotentReplay: true` tamamlandı sayılır, liste yenilenir. `CORRELATION_ROOT_MISMATCH` sayfa haritasında yoktur (DL-2 LR-9). |
| LU-8 | **Web adaptörü — geçiş.** `SupplyChainLoadsController`'a `[HttpPost("api/{loadId:guid}/transition")]`, `[JsonAdapterEndpoint]`, `[ValidateAntiForgeryToken]` (emsal `SupplyChainClaimsController.cs:135-137`). Sıra: `supplychain.loads.transition` yoksa 403 (Gateway çağrısı yok); JSON içerik türü değilse 415; gövde okunur; `targetStatus` okunamazsa 400 `INVALID_REQUEST`; hedef Planned, Tendered, Accepted ya da Dispatched ise ve kullanıcıda `supplychain.carriers.read` **ve** `supplychain.shipments.read` yoksa 403 (Gateway çağrısı yok; emsal Claims G-SHIPREAD, `SupplyChainClaimsController.cs:153`). Sonra gövde **gönderildiği metinle** (create gibi, `:71-74`) Gateway'e iletilir: `{GatewayUrl}/api/shipment-bundle/loads/{loadId:D}/transition`. Token ve `X-Tenant-Id` / `X-Legal-Entity-Id` yalnız imzalı taleplerden; `Idempotency-Key` ve `X-Correlation-Id` sayfadan; cevap durum kodu ve gövdesi değişmeden döner, `X-Correlation-Id` kopyalanır (var olan `ProxyAsync`). Adaptör notu ve `occurredAt`'i denetlemez: iş kuralı servistedir (LU-5, LU-22). Dosya başı açıklaması (`:11-18`) DL-3'ü (geçiş, geçmiş, sayfalı liste) anlatacak biçimde güncellenir. |
| LU-9 | **İzin ve UAS-001.** `supplychain.loads.read` yoksa yalnız `_AccessDenied` (değişmez, `Index.cshtml:12-16`). `supplychain.loads.transition` yoksa: eylem sütununda "Durumu değiştir" çizilmez ve `_TransitionOffcanvas` sunucuda hiç işlenmez (`Index.cshtml`'de `Perms.Has(...)` koşulu, create offcanvas'ı deseni `:34-37`). **r4:** "Görüntüle" ve `_DetailsQuickView` yalnız `supplychain.loads.read` ister (sayfanın kendi izni); okuma izni olan her kullanıcı geçmişi görür. Sayfaya giden izin JSON'u (`load-permissions`, `:39-41`) `canTransition`, `canReadCarriers`, `canReadShipments` bayraklarını da taşır. Tıklanamayacak düğme gösterilmez (`.antigravity/rules/unauthorized-surface-standard.md` §1). Yeni izin anahtarı yok; `supplychain.loads.transition`'ın anlamı değişmez (`.antigravity/rules/permission-key-standard.md` §2). `transition` fiili rol ekranının etiket ailesinde zaten var (`wwwroot/assets/js/Governance/RoleAssignments/perm-label.js:52`). |
| LU-10 | **Referans okuma izinleri (NN-4, LIVE-185; r4: SS-4).** Planned, Tendered, Accepted ve Dispatched hedefleri Carrier ve Shipment referanslarını yeniden okur; Completed ve Cancelled okumaz (annex `:9`; `LoadLifecycle.cs:10`). Okuma çağıranın token'ıyla yapılır (`Infrastructure/Features/Loads/LoadReferenceReader.cs:47`) ve üst servisin 401/403'ü 503 `DEPENDENCY_UNAVAILABLE` olur (`:52`; annex `:94`). Bu yüzden geçiş yapan rol `supplychain.loads.read`, `supplychain.loads.transition`, `supplychain.carriers.read` ve `supplychain.shipments.read` tutar. **Rolün bu izinleri nasıl aldığı (r4, F-5 ile yeniden ölçüldü, `origin/main` `600d5ec27`):** genel varsayılan şablonlar Admin (modülün bütün izinleri) ve Viewer'dır (okuma izinleri) (`services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs:93-97`, `:663-673`; r3'ün `:575-577` atfı `origin/main`'de değil CT çalışma ağacının eski dosyasındaydı) ve kiracı kurulumunda bir kez uygulanır; sonrasında rol içeriğine yönetici karar verir (`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRoleTemplateOnceTests.cs:20-21`). r3'ün "depoda modüle özgü rol şablonu yoktur" cümlesi düzeltilir: `origin/main`'de modül koduna bağlı özel rol şablonu emsali vardır (MOD-0018-FU31, `PutawayPickingPackingEntitlementGrantProfile.cs`, üç kiracı sistem rolü), `routing-load-planning` için yoktur. **SS-4 iki yolu birlikte ister:** (1) **elle atama geçerli kalır** — DL-3 Auth kodu değiştirmez ve NN-4'ü üç yerde bağlar: (a) ekran, iki okuma izninden biri eksikse referans okuyan hedefleri listelemez ve formda bunun nedenini söyleyen yerelleştirilmiş bir not gösterir (Cancelled ve Completed her zaman listelenir; böylece terminal olmayan her satırda en az bir hedef kalır); (b) adaptör aynı durumda 403 döner (LU-8); (c) canlı tur ve süreç testi rol fikstürü dört izni birlikte tutar (LUC-12). (2) **modül rol şablonu** ayrı alt madde RT'dir (32.11): Auth değişikliği, XMC-001; Ali'nin yazılı onayı gelmeden Auth'a dokunulmaz ve DL-3'ün kabulü RT'yi beklemez. **r4d (YY-1, YY-2, YY-7):** Ali onayladı; şablon `LoadPlanner` yalnız modülün üç anahtarını verir, iki okuma izni her durumda elle atanır (yol 1 kalıcıdır); şablonu Auth kulesi yazar (32.11). |
| LU-11 | **Kiracı izolasyonu.** Başka kiracının, başka tüzel kişinin ya da silinmiş yükün geçişi 404 `LOAD_NOT_FOUND` (annex `:82`; `LoadRepository.cs:44`); ekran "bulunamadı" der, formu kapatır ve listeyi yeniler; varlık sızdırmaz. Kapsam tarayıcı girdisinden seçilmez (LU-8). **r4:** aynı kural geçmiş okumasında (LU-17) ve sayfalı listede (LU-20) geçerlidir: her sorgu `TenantId` ve `LegalEntityId` ile sınırlıdır, `total` ve `filteredTotal` yalnız o kapsamdan sayılır. |
| LU-12 | **Hata eşlemesi (koda göre, ileti metnine göre değil; annex `:111`).** 400 / 415 → `ErrInvalidRequest`; 403 → `ErrForbidden`; 404 `LOAD_NOT_FOUND` → yeni metin + liste yenileme; 404 `CARRIER_NOT_FOUND` / `SHIPMENT_NOT_FOUND`, 422 `SHIPMENT_NOT_ELIGIBLE` / `SHIPMENT_CARRIER_MISMATCH` / `CARRIER_MODE_UNSUPPORTED`, 409 `SHIPMENT_ALREADY_ASSIGNED` → var olan metinler (`index.js:269-278`); 422 `INVALID_LOAD_TRANSITION` → yeni metin ("satır güncel değil") + liste yenileme; 409 `IDEMPOTENCY_KEY_REUSED` → LU-7; 502 / 503 (`DEPENDENCY_RESPONSE_INVALID`, `REFERENCE_STATE_UNAVAILABLE`, `DEPENDENCY_UNAVAILABLE`, `PERSISTENCE_UNAVAILABLE`) ve 500 → var olan metinler, aynı formdan aynı anahtarla yeniden deneme. Her hata iletisi destek referansını (`error.correlationId` ya da cevap `X-Correlation-Id`) taşır (`index.js:265-266`). r4: 400 `INVALID_REQUEST` iki ekran kuralının (LU-4 not, LU-3 gelecek tarih) atlatıldığı durumda da gelir; ekran hangi kuralın çiğnendiğini sunucu cevabından çıkarmaz (`details` üretilmez, annex `:111`), `ErrInvalidRequest` gösterir. |
| LU-13 | **7 dil.** Yeni görünen metinler `LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx` yedisine birlikte, aynı anahtar kümesiyle girer; hardcoded metin yok; durum etiketleri var olan `StatusDraft`…`StatusCancelled`. Öneri anahtar adları: `Actions`, `ChangeStatus`, `TransitionTitle`, `TargetStatus`, `TargetsHiddenNoReferenceRead`, `OccurredAt`, `OccurredAtHelp`, `Note`, `NoteRequiredForCancel`, `CancelConfirmTitle`, `CancelConfirmText`, `CancelConfirmButton`, `SubmitTransition`, `TransitionSuccess`, `TransitionReplaySuccess`, `ErrLoadNotFound`, `ErrInvalidLoadTransition`; **r4 ekleri:** `OccurredAtFuture` (LU-3), `QuickView`, `GeneralInformation`, `HistoryTitle`, `HistoryEmpty`, `HistoryLoading`, `HistoryLoadFailed`, `HistoryRetry`, `HistoryCreated`, `HistoryFromTo`, `HistoryActor`, `HistoryUnknownUser`, `HistoryOccurredAt`, `HistoryCommittedAt`, `HistoryNote` (LU-16). **Son ad listesi (r4, F-7):** DL-3 teslim kaydında sabitlenir ve bir Web testi bu listenin yedi dilde dolu olduğunu ad ad doğrular (LUC-10); var olan parite testi tek başına yetmez, çünkü bir anahtar yedi dilden birlikte silinirse kırmızıya dönmez. Yeni menü ya da `SharedResource` anahtarı yok. Bir dil eksikse dilim bitmemiştir. |
| LU-14 | **Değişmeyenler (r4 güncel).** Servis `Program.cs`, `LoadPermissions.cs`, manifest sağlayıcısı ve testleri (M-01…M-08), izin kataloğu, `_Layout.cshtml`, `SharedResource`, MOD-0183 / MOD-0186 / MOD-0187 dosyaları, 3.8.0 yaması, §31 kuralları; var olan Gateway rotaları (`ocelot.json`; geçiş rotası var: `/api/shipment-bundle/loads/{loadId}/transition`, `origin/main` `:6640`, `:6648`). **r3'ten farklı olarak r4'te değişir:** `LoadsController.cs` (liste parametreleri ve geçmiş eylemi), `LoadContextMiddleware.cs` (sorgu doğrulaması), Gateway'e yalnız yeni geçmiş rotası ve r4b'de dışa aktarma rotası (`integration-agent`, LU-23) ve Auth yalnız alt madde RT ile, Ali'nin onayından sonra (32.11). **r4b:** ayrıca `S.Api/Diten.SupplyChainService.Api.csproj` (tek `ListExport` proje başvurusu satırı) ve `S.Application/Common/ContractErrorCodes.cs` (üç dışa aktarma kodu) değişir (LU-25). |
| LU-15 | **Liste ekranı dokunma protokolü (BL-440).** DL-3 `Index.cshtml`, `_DataTable.cshtml` ve `index.js`'e dokunduğu için geliştirici `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module Loads --api-profile proxy --format gaps` koşturur, sapmaları numaralı listeyle raporlar ve sahibe sorar; sessiz düzeltme ve sessiz atlama yasak. CT ölçümü (r3 2026-12-03 ve r4 2026-12-04, r4 künyesiyle, bugünkü sayfa): **35 sapma** — 21'i eksik `_IndexL10n` anahtarı (`Actions` dahil), geri kalanları veri modu bildirimi (`data-dt-data-mode` yok), paylaşılan `_TableSkeleton`, `#skeleton-loader`, sıfırlama taban durumu, Quick View (`#offcanvasDetailsPreview`, `.js-quick-view`) ve toplu işlem kablolaması. **r4'te DL-3'ün kendi işi olanlar:** veri modu (künyede `data_mode: server`, tabloda `data-dt-data-mode="server"`, `createList({ dataMode: 'server' })`; LU-21), Quick View (LU-16) ve `Actions` / `QuickView` anahtarları. Toplu işlem ve silme §30.1 gereği kapsam dışıdır; sunucu modunda `export: { mode: 'server' }` beyanı yokluğu da sapmadır; **r4b (TT-2):** DL-3 beyanı ekler (LU-26), bu sapma "bilinen sapma" olarak kalmaz. |
| LU-16 | **Geçmiş — ekran (r4, SS-1).** "Görüntüle" eylemi Golden Slim hızlı görünümünü açar: `Views/SupplyChain/Loads/_DetailsQuickView.cshtml`, kimlik `offcanvasDetailsPreview`, olay bağlama `closest('.js-quick-view')` ile (Golden Slim `_DetailsQuickView.cshtml`, `index.js:219`). Üst bölüm satırın liste verisinden çizilir (`loadNumber` LTR, `carrierId`, `shipmentIds`, durum rozeti); by-ID GET yapılmaz. "Durum geçmişi" bölümü açılışta Web geçmiş rotasını (LU-19) çağırır; yüklenirken iskelet, boşsa `HistoryEmpty`, hata olursa `HistoryLoadFailed` + destek referansı + `HistoryRetry` düğmesi (aynı yükü yeniden ister, yeni iz). Satırlar `version` artan sırada: önceki → yeni durum (oluşturma satırında önceki yok: `HistoryCreated` → Draft), **kim** (r4d, YY-3: `actorDisplayName`, kaçışlı ve `dir="auto"`; `null` ise — YY-3'ten önce yazılmış satır ya da adı olmayan token — kimliğin ilk 8 karakteri + `HistoryUnknownUser`, tahmin edilmiş ad yok), **işlem zamanı** (`occurredAt`, kullanıcının yerel saati ve dilimi; `null` ise `NotProvided`), **kayıt zamanı** (`committedAt`, yerel saat ve dilim), **not** (varsa; kaçışlı, kırpılmadan, `white-space: pre-wrap`, `dir="auto"`; iptal notları dahil her geçişin notu). 404 `LOAD_NOT_FOUND` → `ErrLoadNotFound`, görünüm kapanır, liste yenilenir; 403 → `ErrForbidden`. Bütün değerler `textContent` ya da `escapeHtml` ile yazılır (not kullanıcı girdisidir). |
| LU-17 | **Geçmiş — sözleşme ve servis (r4, SS-1).** Sözleşmede geçmişi döndüren okuma **yok** (ölçüm: `docs/analysis/contracts/shipment-bundle.openapi.yaml` Loads yolları yalnız `queryLoads` `:514`, `createLoadPlan` `:716`, `transitionLoad` `:1097`; annex yalnız bu üçünü yönetir, `loads-semantics-v3.1.0.md:3`, ve detay işlemi eklemez, `:219`). P-5 yeni okumayı ekler (32.4 T-6): `GET /loads/{loadId}/history`, aday operationId `queryLoadHistory`, izin `supplychain.loads.read` (yeni anahtar yok), `LoadsController`'da `[LoadPermission(LoadPermissions.Read)]` ile; böylece `LoadContextMiddleware`'in kimlik, izin, başlık, kapsam, MDM ve yol UUID kapıları (`LoadContextMiddleware.cs:56-86`) aynen uygulanır. Sıra: annex 1–5. aşamalar → yük, `loads`'ta kapsam + `IsDeleted: false` + `_id` ile aranır (`LoadRepository.cs:13`, `:44` deseni); yoksa 404 `LOAD_NOT_FOUND` (başka kiracı, başka tüzel kişi, silinmiş, hiç yok: aynı cevap) → `loads_audit`'ten kapsam + `LoadId` satırları `Version` artan okunur. Cevap: `{ loadId, items: [{ version, fromStatus, toStatus, actorId, occurredAt, committedAt, note }], contractVersion }` (r4d, YY-3: her satırda `actorId`'den sonra `actorDisplayName` da — LU-18'deki anlık ad, yoksa `null`); `fromStatus` oluşturmada `null`, `occurredAt` LU-18'den önce yazılmış satırda `null`, `note` yoksa `null`. Cevapta **olmayanlar:** `CorrelationRoot`, `References`, kiracı ve tüzel kişi kimlikleri, alım kayıtları. Sayfalama yok: yaşam döngüsü doğrusaldır ve geri ok yoktur (`LoadLifecycle.cs:4-9`), tekrar audit yazmaz (annex `:129`), bu yüzden bir yükün en çok 6 geçmiş satırı olur (oluşturma + 5 geçiş). Hatalar: 400 `INVALID_REQUEST` (yol UUID değil, başlık, kapsam sorgu anahtarları R185-C02), 401, 403, 404 `LOAD_NOT_FOUND`, 503 `PERSISTENCE_UNAVAILABLE`, 500 `INTERNAL_ERROR`; zarf `LoadContractError`. Okuma yazmaz ve denetim satırı bırakmaz (32.7). Yeni dosyalar: `Queries/GetLoadHistoryQuery.cs`, `Handlers/QueryHandlers/GetLoadHistoryHandler.cs`, `Validators/GetLoadHistoryValidator.cs` (Golden Reference klasör ve ad kuralı). |
| LU-18 | **Geçmiş — `loads_audit.OccurredAt` ve dizin (r4, SS-1).** "Ne zaman" iki andır: kullanıcının girdiği işlem anı (`occurredAt`) ve sunucunun kayıt anı (`CommittedAt`). Bugün `loads_audit` satırı `occurredAt` taşımaz (`LoadRepository.cs:70`: `ActorId`, `FromStatus`, `ToStatus`, `Note`, `CommittedAt`, …); an yalnız olay zarfındadır (`:72`). DL-3'ten itibaren her taze komut audit satırına `OccurredAt` yazar: geçişte komutun `occurredAt`'i, zarftaki ile aynı an, UTC'ye normalleştirilmiş (`LoadWire.NormalizeInstant`, `LoadModels.cs:15-22`); oluşturmada `load.CreatedAt` (zarfın `occurredAt`'i ile aynı an). Eski satırlar doldurulmaz (geri dolum yok; kaynak olarak bekleyen giden kutusu okunmaz). `LoadSchema.cs`'e kapsam dizini deseninde yeni, tekil olmayan bir dizin eklenir: `(TenantId, LegalEntityId, LoadId, Version)` (aday ad `load_audit_history`; `LoadSchema.cs:11-15`, `:19-20`). Domain kaydı `LoadAuditEntry` (`Domain/Features/Loads/LoadAuditEntry.cs:2`) `OccurredAt` alır. Annex `:150`'deki audit alan listesi P-5'te `occurredAt` ile genişler (32.4 T-3). **r4d (YY-3): işlemi yapanın görünen adı.** Her taze komut — oluşturma ve geçiş; ikisi de aynı audit yazımından geçer (`LoadRepository.cs:70`) — audit satırına `ActorDisplayName` (string \| `null`) da yazar: istek token'ındaki ad, kayıt anında, **anlık kopya**; ad sonradan değişse de satır değişmez, geçmiş işlem anındaki adı gösterir. Tekrar (replay) audit yazmadığı için adı değiştirmez; eski satırlar doldurulmaz. **Kaynak (ölçüldü, `origin/main` `e00c3f903`):** Auth kiracı token'ına `given_name` ve `family_name` yazar (`services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/TokenService.cs:37-38`); SupplyChain JWT'yi claim adlarını eşlemeden okur (`S.Api/Program.cs:64`, `MapInboundClaims = false`); servisin kendi emsali `S.Api/CentralAudit/SupplyChainCentralAuditScope.cs:28-43` (`ActorDisplayName`: `name` varsa o, yoksa `given_name` + `family_name`, ikisi de boşsa `null`) bugün BL-501 merkez satırına aynı adı verir. Loads aynı kuralı uygular; iki yerin aynı adı verdiği bir testle bağlanır (LUC-16). Kuralı ortak bir yardımcıya taşımak `SupplyChainCentralAuditScope.cs`'e dokunur; o dosya BL-501'indir, önce sorulur (XMC-001). Ad `LoadContextMiddleware`'de yetkilendirmeden sonra, kapsamla aynı yerde (`LoadContextMiddleware.cs:88`) `LoadRequestContext`'e konur ve depoya oradan gelir; istek gövdesinden ad okunmaz. Token ad taşımıyorsa (ör. servis token'ı, `ServiceIdentityTokenIssuer.cs:47-52`) `null` yazılır. **Kişisel veri:** yalnız görünen ad yazılır; token'daki `email` (`TokenService.cs:36`) yazılmaz; Auth'a çağrı yapılmaz, kullanıcıya ek izin gerekmez. Domain kaydı `LoadAuditEntry` (`Domain/Features/Loads/LoadAuditEntry.cs:2`) `ActorDisplayName` alır; annex `:150` audit alan listesine `actorDisplayName` (32.4 T-3). Oluşturma satırının da adı taşıması bir CT yorumudur: YY-3 "durum değişikliği" der, oluşturma satırı geçmişin ilk durum satırıdır (Draft). |
| LU-19 | **Geçmiş — Web adaptörü ve "kim" (r4, SS-1; r4d, YY-3).** `[HttpGet("api/{loadId:guid}/history")]`, `[JsonAdapterEndpoint]`. `supplychain.loads.read` yoksa 403 (Gateway çağrısı yok). Kapsam, token ve iz bugünkü okuma gibi (`TryCreateGatewayRequest`, `SupplyChainLoadsController.cs:123-151`; `legalEntityId` sorgudan, her okuma yeni iz, `index.js:40`). Hedef `{GatewayUrl}/api/shipment-bundle/loads/{loadId:D}/history`. Cevap — 200 dahil — durum ve gövdesiyle **değişmeden** döner. **r4d (YY-3):** adaptör ad çözmez ve Auth'a çağrı yapmaz; ad servisin cevabındaki `actorDisplayName`'dir (LU-17, LU-18). r4'ün `actorLabel` zenginleştirmesi (`GET /api/users/{id}/display-label`, `auth.users.lookup`; emsal `QuarantinePeople.cs`) ve r4b'nin TT-3 notu düştü; kullanıcıya ek izin gerekmez (Ali: `auth.users.lookup` yalnız kiracı yöneticisindedir). E-posta ya da başka profil verisi sayfaya gitmez. |
| LU-20 | **Sayfalı liste — sözleşme ve servis (r4, SS-7).** `queryLoads` bugün sayfalamasızdır: parametreleri yalnız `status`, `carrierId` ve iki doğrulama başlığıdır (`shipment-bundle.openapi.yaml:516-540`; r4c, F-5), `LoadListResponse` yalnız `items`, `total`, `contractVersion` taşır (`:3577-3583`); servis kapsamdaki bütün satırları sırasız döner (`LoadRepository.cs:14-15`, `GetLoadListHandler.cs:8`). P-5 (32.4 T-5), aynı paketteki `queryShipments` emsaliyle (`:44-48`, `ShipmentListResponse` `:3472-3481`) **isteğe bağlı** parametreler ekler: `page` (tam sayı ≥ 1, varsayılan 1), `pageSize` (1–200, varsayılan 50), `search` (en çok 100 karakter; büyük-küçük harf duyarsız, düz metin — düzenli ifade değil — `loadNumber`, `carrierId` ve `shipmentIds` içinde alt dize), `orderBy` (`loadNumber`, `carrierId`, `status`; durum İngilizce tel adına göre sıralanır, yaşam döngüsü sırasına göre değil), `orderDir` (`asc` \| `desc`, varsayılan `asc`; yalnız `orderBy` ile okunur). Sıralama her zaman `_id` ile biter; `orderBy` yoksa `loadNumber` artan + `_id` (sayfalar arası kayma olmaz). **Geriye uyum:** `page` ve `pageSize`'ın ikisi de yoksa cevap bugünkü biçimdedir (`items`, `total`, `contractVersion`; bütün satırlar) — `.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi": parametresiz çağrı eski şeklini korur. **r4c (F-7, CT kararı):** sayfasız ama `search`, `orderBy` ya da `orderDir` taşıyan çağrı da eski biçimi döndürür: `items` süzgeç ve aramayla eşleşen **bütün** satırlardır, istenen sırayla; `total` süzme (`status`, `carrierId` ve arama) **sonrası** sayıdır; `filteredTotal`, `page` ve `pageSize` dönmez. Gerekçe geriye uyumdur: sayfasız çağrıda `items.length == total` değişmezi korunur. Biri varsa cevap sayfalıdır ve `page`, `pageSize`, `filteredTotal` de taşır; şemada bu üç alan isteğe bağlı eklenir. `total` bugünkü anlamını korur (`status` ve `carrierId` süzgeçlerinden sonra, arama öncesi); `filteredTotal` arama dahil. Son sayfadan ötesi 200 ve boş `items`. Doğrulama 5. aşamada, var olan `status` / `carrierId` kontrolünün yanında (`LoadContextMiddleware.cs:83-86`): sayı olmayan, sınır dışı ya da tekrarlı `page` / `pageSize`, 100'den uzun `search`, beyaz liste dışı `orderBy`, `asc` / `desc` dışı `orderDir` → 400 `INVALID_REQUEST` Loads hata zarfıyla (ASP.NET varsayılan doğrulama cevabıyla değil). Sorgu Mongo'da `Count` + `Find(...).Sort(...).Skip(...).Limit(...)` ile, `Collation.Simple`; var olan `load_number` dizini (`LoadSchema.cs:12`) varsayılan sıralamayı taşır. |
| LU-21 | **Sayfalı liste — Web adaptörü ve ekran (r4, SS-7).** Adaptör `List` (`SupplyChainLoadsController.cs:46-59`) DataTables sunucu sorgusunu alır: `start`, `length`, `search`, `orderBy`, `orderDir`, `draw` + `status`, `carrierId` (+ `legalEntityId` kapsamı); `start < 0`, `length` 1–200 dışı, 100'den uzun `search`, beyaz liste dışı `orderBy` ya da `orderDir` → yerel 400 (Gateway çağrısı yok); `page = start / length + 1`; cevap fabrikanın zarfına çevrilir: `{ data: { items, total, filteredTotal, page, pageSize }, draw, contractVersion }` (emsal `SupplyChainShipmentsController.cs:68-109`). Ekran: `DitenDataTable.createList({ dataMode: 'server', … })` (emsal `wwwroot/assets/js/SupplyChain/Shipments/index.js:72-82`; kapsam her sayfa isteğinde `beforeSend` ile `legalEntityId`, her istek yeni `X-Correlation-Id`); `_DataTable.cshtml`'de `data-dt-data-mode="server"`; sayfa `serverSide`, `ajax.data` ya da tarayıcı süzgeci yazmaz (`.antigravity/rules/frontend-datatable-template.md` "Sunucu modu sözleşmesi"). `shipmentIds` sütunu sıralanamaz (`orderable: false`). Süzgeçler (`status`, `carrierId`), arama ve sıralama sunucuya gider; kayıtlı görünüm sözleşmesi aynı kalır, sütun görünürlüğü ve sırası tarayıcıda. Eylem sütunuyla sütun sayısı 5'ten 6'ya çıkar (`index.js:14`); eski kayıtlı görünümün 5'lik sütun sırası geçersiz sayılır ve varsayılana döner (`index.js:102-107`), süzgeç ve arama korunur; okunamayan kayıt hata vermez, varsayılan görünüm açılır. Başarılı oluşturma ve geçişten sonra liste aynı sayfada yenilenir. **r4b (TT-2):** `createList` çağrısı `export` beyanını da taşır (LU-26). |
| LU-22 | **Gelecek `occurredAt` — servis (r4, SS-2; r4b, TT-1).** `transitionLoad` gövdesindeki `occurredAt` sunucu saatinden 5 dakikadan fazla ileriyse istek **400 `INVALID_REQUEST`** alır; geçmiş serbesttir, alt sınır yoktur. Kural `TransitionLoadValidator`'dadır (`Validators/TransitionLoadValidator.cs:4`): `TimeProvider` enjekte edilir (`Application/DependencyInjection.cs:41`'de kayıtlı); `LoadWire.TransitionValid` şema denetimi olarak saf kalır. Karşılaştırma normalleştirilmiş an (`LoadWire.NormalizeInstant`) ile sunucunun o anki UTC saati arasındadır; **pay 5 dakikadır (r4b, TT-1):** `occurredAt ≤ sunucu saati + 5 dakika` kabul (sınırın kendisi, + 5:00, kabul), ötesi 400. Pay tek bir sabittir (aday ad `LoadWire.FutureOccurredAtTolerance` = `TimeSpan.FromMinutes(5)`) ve annex P-5 metninde aynı sayıyla yazılır (32.4 T-3). Aşama LU-5 ile aynıdır (5. aşama: alım kaydı, yaşam döngüsü ve referans okumalarından önce); sonuçları LU-6'daki gibidir (Completed yükte gelecek tarihli istek 400; varlık sızmaz; P-5 öncesi gelecek tarihli kabulün tekrarı LU-6 istisnası). Reddedilen istek yazmaz, anahtar tüketmez. `createLoadPlan`'ın `plannedDepartAt` alanı bu kurala girmez (planlanan kalkış gelecektedir). Yeni hata kodu yok. |
| LU-23 | **Gateway rotaları (r4, SS-1; r4b, TT-2).** Geçmiş okuması Gateway'de yeni bir rota ister: bugün Loads için yalnız `/api/shipment-bundle/loads` (GET, POST) ve `/api/shipment-bundle/loads/{loadId}/transition` (POST) vardır (`gateway/Diten.ApiGateway/ocelot.json:6623-6654`; `gateway/Diten.ApiGateway.Tests/Mvp6ExplicitRoutesTests.cs:26-27`). Yeni rota `/api/shipment-bundle/loads/{loadId}/history`, yalnız GET ve OPTIONS, var olan Loads rotalarıyla aynı aşağı akış; `Mvp6ExplicitRoutesTests` listesine aynı satır. `ocelot.json`'u yalnız `integration-agent` değiştirir (AGENTS.md §4): bu paket rotayı tanımlar, değişikliği ayrı bir `integration-agent` iş notu yapar. Liste sayfalaması rota istemez (sorgu dizesi var olan GET rotasından geçer). **r4b (TT-2):** dışa aktarma yeni bir rota ister, çünkü `/api/shipment-bundle/loads/export` var olan iki Loads rotasının hiçbirine uymaz: `/api/shipment-bundle/loads/export`, yalnız GET ve OPTIONS, aynı aşağı akış; `Mvp6ExplicitRoutesTests`'e ikinci satır. Dosya yanıtı Gateway'den değişmeden geçer. Aynı `integration-agent` iş notu iki rotayı birlikte yazar. |
| LU-24 | **Bağımsız UI doğrulaması (r4, SS-6).** §30.5'teki açık "Independent UI VER", DL-3 kabulünün parçasıdır ve DL-3 ekranı son haliyle (geçiş, geçmiş, sayfalı liste, 7 dil, UAS) bir kez, ekranı yazan oturumdan ayrı bir oturumda doğrulanır; kayıt `docs/records/reviews/MOD-0185/` altına (LUC-24). Ayrı bir UI VER turu açılmaz. |
| LU-25 | **Dışa aktarma — sözleşme ve servis (r4b, TT-2).** Yeni okuma `GET /loads/export`, aday operationId `exportLoads`, izin `supplychain.loads.read` (listeyle aynı; yeni anahtar yok — `Infrastructure/Features/Loads/LoadPermissions.cs:4-6`'da `export` anahtarı yok; ayrı dışa aktarma izni BL-452 paket 3'ün işidir, `.antigravity/rules/frontend-datatable-template.md:129`). `LoadsController`'da `[HttpGet("export"), LoadPermission(LoadPermissions.Read)]`; böylece `LoadContextMiddleware`'in kimlik, izin, başlık, kapsam, MDM ve sorgu kapıları (`LoadContextMiddleware.cs:56-86`) listeyle aynı uygulanır ve kiracı ve tüzel kişi sınırı listeyle aynıdır (LU-11). Sabit `export` kesimi geçmiş yoluyla (`{loadId}/history`) karışmaz. **Emsal ve tek kaynak:** ortak yapı bloğu `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ListExport/` — `ListExportContract.cs` (biçim `TryParseFormat`, kültür `ResolveCulture`, dosya adı `FileName`, kodlar `:33-35`), sütun beyaz listesi `ListExportColumnSet.cs`, yazıcı `ListExportWriter.cs`; uygulama deseni AuthService `UsersController.cs:88-122` ve MOD-0143 DL-5 (V-2; `execution/domains/procurement/module-packs/MOD-0143-invoice-capture-3-way-match.md`, o paketin §3, §5, §8 ve §16 dışa aktarma maddeleri); kural `.antigravity/rules/frontend-datatable-template.md` "Dışa aktarma — dosya = ekran" (`:107-125`). **Sorgu = liste sorgusu:** parametreler listenin kendi `search`, `orderBy`, `orderDir`, `status`, `carrierId`'sidir; doğrulama LU-20 ile aynı, süzgeç ve sıralama aynı kurucudan (`GetLoadListHandler` ve `LoadRepository` sorgusu; dışa aktarma ikinci bir sorgu yazmaz — emsal `GetAllUsersQuery(… ExportRowCap)`, `UsersController.cs:101`); `page` / `pageSize` dışa aktarmada parametre değildir → 400 `INVALID_REQUEST`. Ek parametreler: `format` (`csv` varsayılan, `xlsx`; r4c: VV-1 — iki biçim de verilir) ve `columns` (görünen sütun anahtarları, ekran sırasıyla, virgülle ya da tekrarla; beyaz liste `loadNumber`, `carrierId`, `shipmentIds`, `status` — liste satırının alan adları; yoksa dördü). **Satır sınırı 50 000** (ölçüm: `ListExportContract.cs:31` `MaxRows = 50_000`; kural `:121`): önce eşleşen satır sayılır; 50 000'den fazlaysa 413 `EXPORT_TOO_LARGE`, dosya yok, satır okunmaz (kesilmiş dosya verilmez); değilse eşleşen satırların hepsi okunur. Sınır yeni bir değer değildir, bütün sunucu dışa aktarmalarının ortak değeridir; bir kiracının gerçek yük sayısı ölçülmedi. **Dosya:** ortak yazıcı (`ListExportWriter.Write`) — CSV RFC 4180, UTF-8 BOM, `text/csv; charset=utf-8`; ad `loads-{yyyyMMdd-HHmm}.csv` (UTC, `ListExportContract.FileName`). **r4c (VV-1):** XLSX aynı yazıcının XLSX dalıdır (`ListExportWriter.Write`, `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`, ad `loads-{yyyyMMdd-HHmm}.xlsx`); satırlar, sütunlar ve sıra CSV ile aynıdır; bütün hücreler metin tipindedir, formül çalışmaz, önek yoktur (`.antigravity/rules/frontend-datatable-template.md:122`); sayfa adı `LoadExport` resx'inden (aday anahtar `Title`; emsal `UsersController.cs:120`); 50 000 / 413 sınırı biçimden bağımsızdır. **CSV enjeksiyonu:** `= + - @` TAB CR ile başlayan hücre yazıcıda `'` alır, düz sayı dokunulmaz (`ListExportWriter.cs:79-86`, `NeutralizeFormula`); servis CSV'yi kendisi yazmaz. **Hücreler:** `loadNumber`, `carrierId` düz metin; `shipmentIds` tek boşlukla birleştirilir (ekranın görüntü dışı değeri, `wwwroot/assets/js/SupplyChain/Loads/index.js:538`); `status` istek kültüründe etiket (`StatusDraft`…`StatusCancelled`), etiket yoksa İngilizce tel adı. **Dil:** başlık ve durum etiketleri istek kültüründe (`Accept-Language`, 7 kiracı dili, yoksa İngilizce; `ListExportContract.ResolveCulture`); kelimeler servisin kendi resx'indedir — yeni `S.Api/Resources/LoadExport{,.tr,.fr,.es,.zh,.ar,.ru}.resx` (taban dosya İngilizce) ve `S.Api/Export/LoadExportColumns.cs` (`ListExportColumnSet<LoadSummary>`; emsal Manufacturing `Export/BomExportColumns.cs`, Procurement `Export/ContractExportColumns.cs`) — ve ekranın kelimeleriyle aynıdır (LU-26 koruma testi). **Hatalar** Loads zarfıyla (`LoadContractError`, `code`): 400 `INVALID_REQUEST` (LU-20 doğrulaması, kapsam sorgu anahtarları, `page` / `pageSize`), 400 `EXPORT_FORMAT_INVALID`, 400 `EXPORT_COLUMNS_INVALID`, 401, 403, 404 `LOAD_NOT_FOUND` (kapsam başlığı tutmaz ya da tüzel kişi başvurulamaz; `LoadContextMiddleware.cs:69`, `:77`), 413 `EXPORT_TOO_LARGE`, 503 `DEPENDENCY_UNAVAILABLE` / `PERSISTENCE_UNAVAILABLE`, 500 `INTERNAL_ERROR`; ekranın fabrikası duruma göre dallanır (`wwwroot/assets/js/diten-datatable.js:1274-1289`). **r4c (F-4):** bu, `.antigravity/rules/frontend-datatable-template.md:124`'teki ortak dışa aktarma hata gövdesinden (`{ isSuccessful, statusCode, errors, errorCodes }`) **bilinen sapmadır**; gerekçe: Loads yanıtları tek hata zarfını taşır ve istemciler `code`'a göre dallanır (annex `:111`), fabrika ise yalnız durum koduna göre dallanır, bu yüzden ekranın davranışı değişmez. Üç dışa aktarma kodu sözleşmede `code:` olarak geçtiği için `S.Application/Common/ContractErrorCodes.cs`'e ortak yapı bloğunun değerleriyle eklenir (parite testi `Shipments/ContractErrorCodeParityTests.cs` iki yönlü); servis kodu sabitten okur. **Bağımlılık:** `S.Api/Diten.SupplyChainService.Api.csproj`'a tek `ListExport` proje başvurusu satırı (bugün yok; emsal `Diten.ProcurementService.Api.csproj:29`). Okuma yazmaz ve denetim satırı bırakmaz (32.7). |
| LU-26 | **Dışa aktarma — Web adaptörü ve ekran (r4b, TT-2).** Adaptör: `SupplyChainLoadsController`'a `[HttpGet("api/export")]`, `[JsonAdapterEndpoint]` (emsal `SupplyChainShipmentsController.cs:116-117`). Sıra: `supplychain.loads.read` yoksa 403 (Gateway çağrısı yok); `format` (`csv`, `xlsx`), `columns` beyaz listesi, `search` ≤ 100, `orderBy` / `orderDir` beyaz listesi, `status` / `carrierId` liste ile aynı kurallarla, aksi yerel 400 (Gateway çağrısı yok); `start`, `length`, `draw` iletilmez. Fabrikanın isteği `X-Correlation-Id` taşımaz; adaptör yoksa yeni bir tane üretir, varsa korur (emsal `:128`). Hedef `{GatewayUrl}/api/shipment-bundle/loads/export` + sorgu (`format`, `columns`, `search`, `orderBy`, `orderDir`, `status`, `carrierId`); kapsam `legalEntityId` sorgusundan, token ve `X-Tenant-Id` / `X-Legal-Entity-Id` imzalı taleplerden (`TryCreateGatewayRequest`, `SupplyChainLoadsController.cs:123-151`); `Accept-Language` aynen iletilir. Cevap **bayt olarak** döner: 200'de gövde baytları (BOM dahil), `Content-Type` ve `Content-Disposition` değişmeden; 200 dışı durum ve gövde değişmeden; `X-Correlation-Id` kopyalanır. Var olan `ProxyAsync` gövdeyi metin olarak okur (`:91`), dışa aktarma onu kullanmaz. Adaptör satır sayfalamaz: Shipments'ın `queryShipments`'i sayfalayan adaptör dışa aktarması (`SupplyChainShipmentsController.cs:111-194`, `ShipmentExport.MaxRows = 10_000`) burada emsal değildir, çünkü Loads'un sözleşmede kendi ucu vardır (TT-2). **Ekran:** `createList` çağrısına `export: { mode: 'server', url: '/SupplyChain/Loads/api/export?legalEntityId=…', fileName: 'loads' }` (taban `endpoint` = `/SupplyChain/Loads/api`, `index.js:9`; emsal `wwwroot/assets/js/SupplyChain/Shipments/index.js:85`); bugünkü dışa aktarma düğmesi süzgeci kaldırılır (`wwwroot/assets/js/SupplyChain/Loads/index.js:503-505`). Fabrika sorguyu tablonun o anki durumundan kurar (görünen sütunlar, süzgeç, arama, sıralama; `start` / `length` yok; `diten-datatable.js:820-826`) ve `Accept-Language` gönderir; 413 → `ExportTooLarge`, 403 → `AccessDenied`, diğer → `ErrorOccurred` (ortak anahtarlar; `ExportTooLarge` `SharedResource`'un yedi dilinde var). Sunucu modunda Yazdır ve PDF (kontrollü kopya) de CSV ucundan okur (`.antigravity/rules/frontend-datatable-template.md:141`). Eylem ve denetim sütunları dışa aktarılmaz (`exportColumns` yalnız dört veri sütunu). **Koruma testi:** yeni `frontend/Diten.Web/tests/supplychain-loads-export-labels.test.js` — servis `LoadExport` resx'i 7 dilde dolu ve ekranın kelimesine eşit (`LoadsIndex` `LoadNumber`, `CarrierId`, `ShipmentIds`, `StatusDraft`…`StatusCancelled`; `SharedResource` `Status`); emsal `frontend/Diten.Web/tests/procurement-list-export-labels.test.js`; ortak `frontend/Diten.Web/tests/list-export-labels-match-screen.test.js` değişmez (MOD-0143 deseni; satır eklemek gerekirse önce sorulur, XMC-001). Yeni `LoadsIndex` anahtarı yok. |

### 32.3 Validation Rules (DL-3 formu ve r4 sorguları)

| Field | Required | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| `targetStatus` | Evet | `LoadStatus` adı; ekranda yalnız LU-2'deki hedefler; arka uç 422 `INVALID_LOAD_TRANSITION` | Yok (durum `loads` belgesinde; atomik geçiş, §28) | Ekran: satır durumu; adaptör: okunabilir hedef ve LU-8 izinleri |
| `occurredAt` | Evet | `date-time`; yerel saat → aynı an UTC; olmayan yerel saat reddedilir; **geçmiş kabul; sunucu saati + 5 dakikaya kadar kabul, ötesi → 400 `INVALID_REQUEST`** (r4, SS-2; r4b, TT-1; LU-22) | Olay zarfında aynı an (annex `:149`); r4: `loads_audit.OccurredAt` (LU-18) | Ekran: varsayılan form açılış anı; gönderimde tarayıcı saatiyle gelecek kontrolü, 5 dakika pay (LU-3) |
| `note` | Cancelled'da evet; diğerlerinde hayır | Cancelled: yok / `null` / yalnız boşluk → 400 `INVALID_REQUEST` (LU-5; SS-3 teyit); kırpılmaz, uzunluk sınırı yok | `loads_audit.Note` (`LoadRepository.cs:70`) | Ekran: Cancelled'da zorunlu alan + onay penceresi (LU-4) |
| `page` (r4, `queryLoads`) | Hayır | Tam sayı ≥ 1; yok + `pageSize` yok → sayfasız eski biçim | — | Adaptör: `start ≥ 0`'dan hesaplanır |
| `pageSize` (r4) | Hayır | 1–200; varsayılan 50 | — | Adaptör: `length` 1–200 |
| `search` (r4) | Hayır | ≤ 100 karakter; düz metin, büyük-küçük harf duyarsız; `loadNumber`, `carrierId`, `shipmentIds` | — | Adaptör: ≤ 100 |
| `orderBy` / `orderDir` (r4) | Hayır | `loadNumber` \| `carrierId` \| `status`; `asc` \| `desc`; sıralama `_id` ile biter | `load_number` dizini (`LoadSchema.cs:12`) | Adaptör: beyaz liste |
| `loadId` (r4, `queryLoadHistory` yolu) | Evet | UUID; değilse 400 `INVALID_REQUEST` (`LoadContextMiddleware.cs:80`) | `loads_audit` dizini `(TenantId, LegalEntityId, LoadId, Version)` (LU-18) | Adaptör: `{loadId:guid}` rota kısıtı |
| `format` (r4b, `exportLoads`) | Hayır | `csv` (varsayılan) \| `xlsx` (VV-1); başka değer → 400 `EXPORT_FORMAT_INVALID` | — | Adaptör: `csv` \| `xlsx` |
| `columns` (r4b) | Hayır | `loadNumber`, `carrierId`, `shipmentIds`, `status`; virgülle ya da tekrarla, ekran sırası; bilinmeyen anahtar → 400 `EXPORT_COLUMNS_INVALID`; yoksa dördü | — | Adaptör: beyaz liste |
| `page` / `pageSize` (r4b, `exportLoads`) | — | Dışa aktarmada parametre değil → 400 `INVALID_REQUEST`; satır sınırı 50 000, fazlası 413 `EXPORT_TOO_LARGE` (LU-25) | — | Adaptör: iletmez |

### 32.4 Sözleşme etkisi ve sürüm zinciri

**Neden sözleşme değişir.** Şemada `note` isteğe bağlıdır (`docs/analysis/contracts/shipment-bundle.openapi.yaml:3551-3558`,
`required: [targetStatus, occurredAt]`). Annex, şemanın değişmediğini ve ek koşulların annex'te yazılı iş kuralı olduğunu söyler
("Existing request … schemas remain unchanged. Additional conditions below are business policy, not silent JSON-schema restrictions.",
`loads-semantics-v3.1.0.md:15`) ve yeni iş kısıtının bazı şema-geçerli istekleri reddettiğini, bunun küçük sürüm uyumluluğunu
kanıtlamadığını bağlar (`:192-196`, R185-C04). LU-5 bugün şema-geçerli olan bir isteği (notsuz iptal) reddeder; bu yüzden annex'te
yazılmadan servis kuralı olamaz. Yalnız Web adaptöründe zorlamak sözleşmeyi değiştirmezdi ama Gateway üzerinden API çağıranı bağlamazdı;
NN-2 servis doğrulamasını istediği için bu yol seçilmedi. **r4:** aynı gerekçe gelecek `occurredAt` yasağı için de geçerlidir (LU-22;
annex `:151` "Geçmiş/gelecek `occurredAt` için yeni business yasağı konmaz" der). Ayrıca iki eklenti gelir: `queryLoads` sayfalaması
(LU-20) ve yeni okuma `queryLoadHistory` (LU-17); ikisi de isteğe bağlı ve eklemelidir, ama annex yalnız üç işlemi yönetir (`:3`) ve
"No Loads detail/search operation, … Gateway change" der (`:219`), bu yüzden yeni annex sürümüne yazılır. **r4b (TT-2):**
dışa aktarma okuması `exportLoads` da eklemelidir ve aynı nedenle (annex `:3`, `:219`) yeni annex sürümüne yazılır.

**Hata kodu.** 400 `INVALID_REQUEST` (var olan kod; `transitionLoad` 400'ü bugün bildirir: `shipment-bundle.openapi.yaml:1242-1264`;
annex `:79`). Yeni kod seçilmedi: yeni sabit, parite testi değişikliği ve sayfa haritası ister; ekran isteği önceden engellediği için
kullanıcıya fark yaratmaz. r3'te CT önerisiydi; r4'te sahip teyidiyle (SS-3) kesinleşti, gelecek tarih yasağı da aynı kodu kullanır (SS-2).
**r4b (TT-2):** dışa aktarma üç kod getirir ama yeni değildir: ortak yapı bloğunun `EXPORT_FORMAT_INVALID` (400),
`EXPORT_COLUMNS_INVALID` (400) ve `EXPORT_TOO_LARGE` (413) kodları (`ListExportContract.cs:33-35`; AuthService, DevEnablement ve
Procurement aynı değerleri döner). SHIPMENT-BUNDLE'da ilk kez geçtikleri için `exportLoads` yanıtlarına ve `ContractErrorCodes.cs`'e
eklenirler (LU-25); geçiş ve okuma kuralları için yeni kod yine yoktur.

**Değişecek yerler (CT yaması; DL-3 yalnız uygular).** Satırlar `origin/main` `600d5ec27` 3.5.1 dosyasında ölçüldü; 3.6.0, 3.7.0 ve
3.8.0 yamaları onları kaydırır, CT yamayı yazarken yeniden ölçer.

| # | Yer | Değişiklik |
|---|---|---|
| T-1 | `transitionLoad` açıklaması (`:1099-1101`) ve `x-loads-semantics` (`:1463`; 3.8.0'dan sonra v3.2.0'ı gösterir) | Annex'in yeni sürümüne işaret; açıklamaya iki cümle: hedef `Cancelled` iken `note` zorunludur, yoksa / `null` / yalnız boşluksa 400 `INVALID_REQUEST`; **r4 / r4b:** `occurredAt` sunucu saatinden 5 dakikadan fazla ilerideyse (TT-1) 400 `INVALID_REQUEST`, geçmiş serbest |
| T-2 | `transitionLoad` 400 yanıtı (`:1242-1264`; r4c, F-5) | İsteğe bağlı örnekler (notsuz iptal; r4: gelecek `occurredAt`); kod değişmez |
| T-3 | Yeni annex dosyası (aday ad `loads-semantics-v3.3.0.md`; v3.1.0 ve v3.2.0 kalır) | v3.2.0'ın üstüne: D185-04 tablosuna satırlar (T notsuz iptal ve T gelecek `occurredAt`: 400 `INVALID_REQUEST`, 5. aşama, alım kaydı aranmaz, yazım yok; r4: Q sayfalama parametre hataları 400; H `queryLoadHistory` satırları; r4b: E `exportLoads` satırları — 400 `EXPORT_FORMAT_INVALID`, 400 `EXPORT_COLUMNS_INVALID`, 413 `EXPORT_TOO_LARGE`, 5. aşama, yazım yok); `:137`'deki not cümlesi Cancelled istisnasını anar; LU-6'daki tekrar sonucu yazılır ve **r4 (F-4):** `:134` ve `:135`'in o istekler için istisnası adıyla yazılır — DL-3'ten önce kaydedilmiş notsuz iptal alımı ve P-5'ten önce kabul edilmiş, o an sunucu saati + 5 dakikadan ileride olan `occurredAt` taşıyan geçiş alımı aynı anahtarla tekrar edilince özgün başarıyı değil 400'ü alır; **r4:** `:151` değişir — sunucu saatinden en çok 5 dakika ilerisi kabul, ötesi yasak (r4b, TT-1; pay annex metninde sayıyla), geçmiş serbest, işlem sırası yine commit / Version ile; `:3` kapsam cümlesi `queryLoadHistory`'yi ve r4b'de `exportLoads`'u ekler; `:150` audit alanlarına `occurredAt` (P-5'ten sonra yazılan satırlarda; geri dolum yok) ve r4d'de `actorDisplayName` (YY-3; kayıt anındaki görünen ad, anlık kopya; e-posta değil; eski satırda yok); `:219` yerine yeni okumalar (`queryLoadHistory`; r4b: `exportLoads`), `queryLoads` sayfalaması ve iki Gateway rotası yazılır; H için izin (`supplychain.loads.read`), aşama sırası (1–5, sonra yük görünürlüğü → 404), alan listesi, açıklanmayan alanlar (kök, referanslar) ve en çok 6 satır gerekçesi (LU-17); r4b: E için izin (`supplychain.loads.read`), sorgunun listeyle aynı olduğu, 50 000 sınırı, sütun beyaz listesi, kültür ve CSV enjeksiyonu kuralı (LU-25); **r4c (F-5):** R185-C04'ün `:195` cümlesi ("No new route is introduced") de değişir — P-5 iki yeni yol (`/loads/{loadId}/history`, `/loads/export`) ve iki Gateway rotası getirir; `:192-194` ve `:196` (yeni kısıtlar küçük sürüm uyumluluğunu kanıtlamaz; tüketici onayı ayrı ön koşul) aynen kalır; **r4d (YY-6; dar bakış F-1):** Q satırlarına `total`'ın iki anlamı açıkça yazılır — sayfasız çağrıda (`page` ve `pageSize` yok; `search`, `orderBy`, `orderDir` olsa da) cevap eski biçimdir, `total` süzme ve arama sonrası sayıdır, `filteredTotal` dönmez; sayfalı çağrıda `total` arama öncesi, `filteredTotal` arama sonrası sayıdır |
| T-4 | `TransitionLoadCommand` şeması (`:3551-3558`) | **Değişmez** (annex `:15` deseni: iş kuralı şemaya sessizce yazılmaz) |
| T-5 (r4) | `queryLoads` parametreleri (`:516-540`; r4c, F-5), `LoadListResponse` (`:3577-3583`), `x-loads-semantics` (`:710`) ve açıklama (`:711-712`) | `page`, `pageSize`, `search`, `orderBy`, `orderDir` (LU-20; biçim `queryShipments` `:44-48` gibi); `LoadListResponse`'a isteğe bağlı `page`, `pageSize`, `filteredTotal` (`required` değişmez); sayfalı örnek; v3.3.0'a işaret; **r4d (YY-6; dar bakış F-1):** `queryLoads` açıklaması ve `LoadListResponse.total` alan açıklaması iki anlamı açıkça yazar — sayfasız çağrı (arama ve sıralama olsa da) eski biçimdir, `total` süzme ve arama sonrası sayıdır, `filteredTotal` dönmez (`items.length == total`); sayfalı çağrıda `total` arama öncesi, `filteredTotal` arama sonrası sayıdır (LU-20); iki örnek: sayfasız arama ve sayfalı arama |
| T-6 (r4) | Yeni yol `/loads/{loadId}/history` (GET) ve şemalar | operationId `queryLoadHistory` (aday); parametreler `loadId` (yol, uuid), `CorrelationId`, `X-Tenant-Id`, `X-Legal-Entity-Id` (`queryLoads` gibi); 200 `LoadHistoryResponse` (`loadId`, `items`, `contractVersion`), `LoadHistoryEntry` (`version` tam sayı, `fromStatus` `LoadStatus` \| `null`, `toStatus` `LoadStatus`, `actorId` uuid, `actorDisplayName` string \| `null` (r4d, YY-3), `occurredAt` date-time \| `null`, `committedAt` date-time, `note` string \| `null`); 400 / 401 / 403 / 404 `LOAD_NOT_FOUND` / 500 / 503 `PERSISTENCE_UNAVAILABLE` Loads-yerel yanıt deseninde (`queryLoads` `:541-709` gibi; r4c, F-5); `x-loads-semantics: loads-semantics-v3.3.0.md` |
| T-7 (r4) | `info.version` (`:15`) | 3.8.0 → **3.9.0** (r4b: karar TT-5, aşağıda) |
| T-8 (r4b) | Yeni yol `/loads/export` (GET) | operationId `exportLoads` (aday); parametreler `format` (`csv` \| `xlsx`, varsayılan `csv`; VV-1), `columns`, `search`, `orderBy`, `orderDir`, `status`, `carrierId` (listeyle aynı tanımlar, T-5), `CorrelationId`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `Accept-Language`; `page` / `pageSize` yok; 200 `text/csv; charset=utf-8` (string) ve `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet` (binary; VV-1), ikisinde de `Content-Disposition`; 400 `INVALID_REQUEST` / `EXPORT_FORMAT_INVALID` / `EXPORT_COLUMNS_INVALID`, 401, 403, 404 `LOAD_NOT_FOUND`, 413 `EXPORT_TOO_LARGE`, 500, 503 Loads-yerel yanıt deseninde; açıklamada 50 000 sınırı, kültür ve CSV enjeksiyonu kuralı; `x-loads-semantics: loads-semantics-v3.3.0.md` |

**Sürüm zinciri (r4 ölçümü, 2026-12-04, `origin/main` `600d5ec27`).**

| # | Sürüm | Taşıyan | Durum |
|---|---|---|---|
| P-1 | 3.5.1 | MOD-0183 DL-8 | `origin/main` `600d5ec27`'de `info.version` 3.5.1 (`shipment-bundle.openapi.yaml:15`); MVP-1 hattı `ddf17b87a` ve CT HEAD'de de 3.5.1 |
| P-2 | 3.6.0 | MOD-0186 DL-6 | öneri ve yama izlenir (`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.6.0.patch`), uygulanmadı |
| P-3 | 3.7.0 | MOD-0183 DL-5 | numara atandı (`docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md`), yama yazılmadı (depoda `SHIPMENT-BUNDLE-3.7.0*` dosyası yok) |
| P-4 | 3.8.0 | MOD-0187 DL-2 + bu paketin DL-2'si, tek PR (§31.2) | numara Beste 2026-11-27; yazılmadı (depoda `SHIPMENT-BUNDLE-3.8.0*` dosyası yok); **r3 ve r4 değiştirmez** |
| P-5 | **3.9.0 (karar: TT-5)** | bu paketin DL-3'ü | Karar `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md` TT-4 / TT-5 (r4b); yama yazılmadı. r4 ölçümü: SHIPMENT-BUNDLE için 3.8.0 üstünde atanmış numara yok — `git grep` (`origin/main` ve CT HEAD; `execution`, `docs/records`, `docs/roadmap`, `docs/analysis`) 3.9.0'ı yalnız MongoDB.Driver için anıyor; 3.7.0 ve 3.8.0 yama dosyası hiçbir dalda yok |

**Semver sınıfı — karar: TT-4, küçük sürüm, gerekçeli istisnayla (O-185-4 kapandı; r4 önerisi kabul edildi).** P-5'in parçaları
(r4b'de beş) iki sınıftadır: (1) `queryLoads` sayfalaması, `queryLoadHistory` ve r4b'de `exportLoads` isteğe bağlı ve eklemelidir — parametresiz `queryLoads` cevabı bayt biçimini korur
(LU-20), yeni yol yeni bir okumadır; bunlar küçük sürüme uyar. (2) Notsuz iptal ve gelecek `occurredAt` reddi, R185-C04'ün (`:192-196`)
"küçük sürüm uyumluluğu kanıtlanmadı" dediği yeni iş kısıtlarıdır. Ölçüm: depoda `transitionLoad`'ı çağıran üretim istemcisi yok — Web
adaptöründe geçiş rotası yok (`SupplyChainLoadsController.cs:12-13`), `queryLoads`'un tek üretim tüketicisi de o adaptördür (`:57`;
`git grep` `services`, `frontend`, `tests`, `gateway` üzerinde; `tests/acceptance/real_role_probe.py` Loads çağırmaz); notsuz iptal
ve gelecek tarih gönderenler yalnız servis testleridir (`LoadContractTests.cs:177` `TransitionBody` varsayılanı notsuz; `LoadAtomicityTests.cs:102`,
`:105`; `LoadConcurrencyTests.cs:52`, `:56`, `:70`; `LoadReplayTests.cs:39`; `LoadLifecycleTests.cs:26-29`; `LoadEventCorrelationTests.cs:36`)
ve DL-3'te güncellenir (32.6). **[Çıkarım]** DL-2'ye kadar Gateway arkasında her geçiş 409 aldığı için (§31 "Cause") istisna olan alım
kayıtları (T-3, F-4) yalnız DL-2 ile P-5 arasındaki pencerede, API'den doğrudan oluşabilir. **r4c (F-6):** gerekçenin dayanağı
bu ölçümdür — iki yeni kısıtı gönderen üretim istemcisi yoktur ve tek istemci (Web adaptörü) aynı dilimde uyar. 3.6.0'daki gerekçeli
istisna (§31.2) yalnız **biçim** emsalidir (küçük sürüm + yazılı gerekçe); içerik farklıdır: 3.6.0 gönderilmeyen bir hatayı kaldırıyordu,
P-5 bugün şema-geçerli olan istekleri reddeder. R185-C04 tüketici uyumunu ve onayını ayrı yayın ön koşulu sayar ve envanter beyanından
onay çıkarmaz (`:195-196`); bu yüzden P-5 yayımlanmadan önce CT kaydına "dış tüketici yok" beyanı yazılır (32.8). Büyük sürüm (4.0.0)
R185-C04 gereği rota pazarlığı, geçiş ya da geri alma getirmez, yalnız etiketi değiştirirdi. Dış tüketici envanteri ölçülmedi.

**Numara — karar: TT-5, 3.9.0 (O-185-5 kapandı).** Sıra 3.6.0 (MOD-0186 DL-6) → 3.7.0 (MOD-0183 DL-5) → 3.8.0 (MOD-0187 +
MOD-0185 DL-2) → 3.9.0 (MOD-0185 DL-3). 3.8.0'dan sonraki ilk küçük sürüm; atanmış başka bir sahibi yok (yukarıdaki
ölçüm). Sıra kuralı 2026-11-25 CT kararının deseniyle: P-5, 3.8.0 sonucunun üstüne kesilir; aynı hatta sözleşme isteyen başka iş (ör.
D-16, MOD-0183 taşıyıcı / yük atama; bugün numarası yok) bir sonraki boş numarayı alır ve 3.9.0'ın üstüne kesilir. D-16 DL-3'ten önce
hazır olursa numaraların değişimi ayrı bir CT kararıdır; bu paket kendini yeniden numaralamaz. Karar kaydı
`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md` (TT-4, TT-5); bu paket onu yazmaz.

**Sıra ve tek commit.** DL-3 yaması 3.8.0 sonucunun üstüne yazılır; DL-3 PR'ı, DL-2 PR'ı DL-3'ün birleşeceği hatta değilken birleşmez.
Yama, LU-5, LU-17, LU-18, LU-20, LU-22 ve r4b'de LU-25 servis değişiklikleriyle **aynı commit'te** uygulanır (LL-1 deseni: MOD-0183 DL-8, MOD-0186 DL-6).
DocsPathGuard'ın YAML hedefi yeni özete ayrı bir sahip kaydı ve CT commit'iyle yeniden sabitlenir; aradaki tek beklenen kırmızı
(`DocsPathGuardTests`) adıyla raporlanır ve `main`'e çıkmaz (LL-2 deseni). r4b: Gateway'de iki yeni rota (geçmiş ve dışa aktarma; LU-23, `integration-agent`);
var olan rotalar değişmez. r4'ün "P-5 yaması O-185-13 kararı olmadan yazılamaz" kapısı TT-1 ile kalktı: annex `:151`'in yerine geçen
cümle 5 dakikayı taşır.

### 32.5 Kabul ve sabotaj (DL-3)

Servis testleri `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/` (`LoadTestContext`); Web testleri
`frontend/Diten.Web.Tests/`. Her istek yeni bir korelasyon taşır (Gateway gibi; §31.5). Her sabotaj üretim kodunda satırını kırmızıya
çevirir. Zamana bağlı satırlar (LUC-5, LUC-14) sunucu saatini `TimeProvider` sahtesiyle sabitler; r4b: LUC-7 tarayıcı saatini sabitler.

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| LUC-1 | Draft, Planned, Tendered ve Accepted bir yükte `Cancelled` hedefi: `note` yok, `null`, `""`, `"   "` → 400 `INVALID_REQUEST`; `loads`, `loads_receipts`, `loads_audit`, `loads_outbox`, `load_assignments`, `central_audit_outbox` değişmez; Carrier ve Shipment sahtelerine çağrı yok; aynı anahtar notlu gövdeyle → 200 (anahtar tüketilmedi). `note: "  Hasar  "` → 200; `loads_audit.Note` bayt bayt `"  Hasar  "`; atamalar bırakılır | S-LUC-1: LU-5 kuralını kaldırmak satırı kırmızıya çevirir |
| LUC-2 | Planned, Tendered, Accepted, Dispatched ve Completed hedefleri notsuz → 200 (kural yalnız Cancelled) | S-LUC-2: notu her hedefte zorunlu yapmak kırmızıya çevirir |
| LUC-3 | Aşama (LU-6): Completed bir yükte notsuz iptal → 400 (422 değil); başka kiracının ve başka tüzel kişinin yükünün kimliğiyle notsuz iptal → 400, notlu iptal → 404 `LOAD_NOT_FOUND`; izinsiz notsuz iptal → 403 | S-LUC-3: kuralı yaşam döngüsü kontrolünden sonraya taşımak kırmızıya çevirir |
| LUC-4 | Tekrar (LU-6): fikstürle yazılmış, DL-3'ten önceki notsuz bir iptal alımı aynı anahtar ve gövdeyle → 400, yazım yok; notlu iptal tekrarı → 200 `idempotentReplay: true`, ikinci audit / olay / bırakma yok | S-LUC-4: kuralı alım aramasından sonraya taşımak kırmızıya çevirir |
| LUC-5 | `occurredAt` (NN-3; r4: SS-2): sabit sunucu saatine göre 30 gün önce ve 1 saat önce → 200; `LoadCancelled` / `LoadPlanned` zarfının `occurredAt`'i gönderilen an; `loads_audit.OccurredAt` aynı an (LU-18) | S-LUC-5: geçmiş tarihe alt sınır ya da yasak eklemek kırmızıya çevirir |
| LUC-6 | Adaptör (LU-8): geçiş eylemi `[ValidateAntiForgeryToken]` ve `[JsonAdapterEndpoint]` taşır (öznitelik testi; emsal `frontend/Diten.Web.Tests/Controllers/SupplyChainClaimsControllerTests.cs:341`); `text/plain` → 415; izin yok → 403 ve Gateway çağrısı yok; hedef Planned iken `supplychain.carriers.read` ya da `supplychain.shipments.read` eksik → 403 ve Gateway çağrısı yok; hedef Cancelled ya da Completed iken okuma izni gerekmez; gövde bayt bayt iletilir; `X-Tenant-Id` / `X-Legal-Entity-Id` taleplerden (tarayıcı başlığı yok sayılır); `Idempotency-Key` ve `X-Correlation-Id` sayfadan; servis cevabı durum ve gövdesiyle değişmeden döner | S-LUC-6a: okuma izni kontrolünü kaldırmak; S-LUC-6b: kapsamı tarayıcı başlığından almak kırmızıya çevirir |
| LUC-7 | Sayfa davranışı (JS): `canTransition` yoksa eylem sütununda "Durumu değiştir" yok, "Görüntüle" var; Completed / Cancelled satırda "Durumu değiştir" yok, "Görüntüle" var; hedef listesi LU-2 ile birebir; okuma bayrağı eksikse referans okuyan hedefler yok ve not görünür; varsayılan `occurredAt` form açılış anı; Cancelled'da boş ya da yalnız boşluk not gönderilmez; Cancelled'da `showConfirm` çağrılır, reddedilirse istek yok; diğer hedeflerde `showConfirm` yok; r4 / r4b: sabit tarayıcı saati 10:00:00 iken 10:05 gönderilir, 10:06 gönderilmez ve `OccurredAtFuture` görünür (5 dakika pay, TT-1); form başına tek anahtar ve korelasyon, yeniden denemede aynı; 409 `IDEMPOTENCY_KEY_REUSED`'da form durur; 404 `LOAD_NOT_FOUND` ve 422 `INVALID_LOAD_TRANSITION`'da liste yenilenir; dallanma koda göre | S-LUC-7a: Cancelled'da onayı atlamak; S-LUC-7b: her denemede yeni anahtar üretmek; **r4 (F-7):** S-LUC-7c: Cancelled'da boş not gönderimini açmak; S-LUC-7d: okuma bayrağı eksikken Planned hedefini listelemek; S-LUC-7e: ekrandaki gelecek tarih kontrolünü kaldırmak; S-LUC-7f (r4b): ekrandaki 5 dakikalık payı kaldırmak (10:05 reddedilir) — her biri kırmızıya çevirir |
| LUC-8 | UAS-001 (sunucu çizimi): `supplychain.loads.read` yok → yalnız `_AccessDenied`; `supplychain.loads.transition` yok → `offcanvasLoadTransition` (son ad DL-3'te) HTML'de yok; varken var. r4: `supplychain.loads.read` varken `offcanvasDetailsPreview` HTML'de var | S-LUC-8: geçiş offcanvas'ını izinden bağımsız çizmek kırmızıya çevirir |
| LUC-9 | İzolasyon: iki kiracı × iki tüzel kişi; başka kapsamın ve silinmiş yükün notlu geçişi 404 `LOAD_NOT_FOUND`, gövde ve başlıkta yük bilgisi yok. r4: aynı fikstürde başka kapsamın ve silinmiş yükün geçmiş okuması 404 `LOAD_NOT_FOUND` (aynı gövde); sayfalı listede `total` ve `filteredTotal` yalnız kendi kapsamını sayar | as §28 A03; r4: S-LUC-9: geçmiş sorgusundan `LegalEntityId` koşulunu kaldırmak kırmızıya çevirir |
| LUC-10 | 7 dil: `LoadsIndex` yedi dilde aynı anahtar kümesi; LU-13'ün **teslim kaydında sabitlenen son anahtar listesi** (r4, F-7) yedi dilin her birinde ad ad var ve dolu; `_IndexL10n` ve `index.l10n.js` yalnız resx'ten okur | Bir dilden bir anahtarı silmek parite testini kırmızıya çevirir; r4: bir anahtarı yedi dilden birlikte silmek ad listesi testini kırmızıya çevirir |
| LUC-11 | Sözleşme: CT'nin P-5 yaması bayt bayt uygulandı (servis değişikliğiyle aynı commit); bütün sözleşme örnek testleri yeşil; `ContractErrorCodeParityTests` iki yönde yeşil (r4b: yalnız üç ortak dışa aktarma kodu eklenir, LU-25); DocsPathGuard yeniden sabitlemesi ayrı kayıtla | CT yamasından farklı bir bayt kırmızıya çevirir; r4b: `ContractErrorCodes.cs`'ten `EXPORT_TOO_LARGE`'ı silmek parite testini kırmızıya çevirir |
| LUC-12 | Canlı (Gateway 5000, E4): rolü `supplychain.loads.read`, `.transition`, `supplychain.carriers.read`, `supplychain.shipments.read` olan kullanıcı (r4: dört izin yönetici tarafından elle atanmış; RT'yi beklemez) sayfadan yük oluşturur, Planned'a geçirir, notla iptal eder; her adımdan sonra sayfa yenilenir ve veritabanı aynı durumu gösterir; `loads_audit` iptal satırında not var; okuma izinleri olmayan kullanıcı Planned hedefini görmez, Cancelled'ı görür. r4: aynı yükün "Görüntüle" penceresi üç satırı (Draft, Planned, Cancelled) kim, iki an ve iptal notuyla gösterir; liste, sayfa uzunluğundan fazla yükle sayfa sayfa gelir ve ikinci sayfa ağda ayrı istektir. r4d (YY-3): pencerede her satırda işlemi yapanın adı görünür — kullanıcıda `auth.users.lookup` yoktur ve Auth'a çağrı yapılmaz; dışa aktarma listenin süzgeç ve aramasıyla eşleşen bütün yükleri CSV olarak indirir, dosyanın veri satırı sayısı ekrandaki `filteredTotal` ile aynıdır ve dosya Gateway üzerinden gelir | — (E4 kanıtı) |
| LUC-13 | Gerileme: SupplyChain ve Web test derlemeleri filtresiz; manifest M-01…M-08 değişmeden yeşil; §31.5 LC-1…LC-11 yeşil kalır; `LoadContractTests`'in parametresiz liste anahtar kümesi testi (`LoadContractTests.cs:348-351`) değişmeden yeşil (LU-20 geriye uyum); `Mvp6ExplicitRoutesTests` yeni satırlarla (r4b: iki) yeşil; LU-15 protokol raporu (numaralı sapma listesi ve sahibin cevabı) teslim kaydında; r4b: `frontend/Diten.Web/tests/list-export-labels-match-screen.test.js` ve `procurement-list-export-labels.test.js` değişmeden yeşil | — |
| LUC-14 (r4; r4b) | Gelecek `occurredAt` (LU-22; TT-1): sabit sunucu saati T'ye göre T + 4 dk 59 sn → 200; T + 5 dk 00 sn → 200 (sınır kabul); T + 5 dk 01 sn ve T + 1 gün → 400 `INVALID_REQUEST`, altı koleksiyon değişmez, sahtelere çağrı yok, aynı anahtar geçmiş tarihle → 200; tam sunucu anı → 200; ofsetli gönderim (`+03:00`) normalleştirilmiş anla karşılaştırılır; Completed yükte gelecek tarihli istek → 400 (422 değil); fikstürle yazılmış, gelecek `occurredAt`'li bir alımın tekrarı → 400 (LU-6 istisnası) | S-LUC-14a: validator'daki gelecek kontrolünü kaldırmak; S-LUC-14b: karşılaştırmayı `TimeProvider` yerine sabit bir saatle yapmak; S-LUC-14c: kontrolü alım aramasından sonraya taşımak; S-LUC-14d (r4b): payı 0 yapmak (T + 4:59 reddedilir); S-LUC-14e (r4b): payı 10 dakika yapmak (T + 5:01 kabul edilir); S-LUC-14f (r4b): karşılaştırmayı `<` yapmak (T + 5:00 reddedilir) — her biri kırmızıya çevirir |
| LUC-15 (r4) | Geçmiş okuması (LU-17): oluştur → Planned → notlu Cancelled sonrası `GET /api/shipment-bundle/loads/{id}/history` → 200; `items` üç satır, `version` 1, 2, 3; `fromStatus` `null` / Draft / Planned; `toStatus` Draft / Planned / Cancelled; `actorId` her komutun aktörü; `note` iptalde bayt bayt; cevap anahtar kümesi tam olarak `loadId`, `items`, `contractVersion` ve her satırda tam olarak sekiz alan (r4d: `actorDisplayName` dahil; `CorrelationRoot`, `References` yok); r4d: `actorDisplayName` her satırda o komutu gönderen token'ın adı; izin yok → 403; yol UUID değil → 400; hiç olmayan yük → 404 `LOAD_NOT_FOUND`; okuma hiçbir koleksiyona yazmaz | S-LUC-15a: cevaba `CorrelationRoot` eklemek; S-LUC-15b: sıralamayı kaldırmak (ters sırayla yazılmış fikstür); S-LUC-15c (r4c, F-2): geçmiş eyleminden `LoadPermission` özniteliğini kaldırmak (izin yok → 403 satırı; öznitelik yoksa middleware bütün kapıları atlar, `LoadContextMiddleware.cs:44`) — her biri kırmızıya çevirir |
| LUC-16 (r4) | Audit `OccurredAt` (LU-18): oluşturma satırında `OccurredAt` = `CreatedAt`; geçiş satırında komutun normalleştirilmiş anı ve zarftaki `occurredAt` ile aynı an; DL-3 öncesi fikstür satırında alan yok → geçmiş cevabında `occurredAt: null`; `load_audit_history` dizini `LoadSchema` başlangıcında var. **r4d (YY-3):** oluşturma ve geçiş satırında `ActorDisplayName` istek token'ının adı (`name` varsa o, yoksa `given_name` + `family_name`); A kullanıcısının geçişini B okuyunca satırda A'nın adı; aynı kullanıcı adı değiştikten sonra (yeni token) ikinci geçişi yapınca ilk satır eski adı, ikinci satır yeni adı taşır; adsız token → `null`; satırda ve geçmiş cevabında e-posta yok; DL-3 öncesi fikstür satırında alan yok → geçmişte `actorDisplayName: null`; aynı token için Loads kuralı ile `SupplyChainCentralAuditScope.ActorDisplayName` aynı adı verir | S-LUC-16: audit'e `OccurredAt` yerine `CommittedAt` yazmak (gönderilen 30 gün önceki an); S-LUC-16b (r4d): adı audit'e yazmamak (ad satırı); S-LUC-16c (r4d): adı geçmiş okumasında okuyanın token'ından ya da kullanıcı kaydından çözmek (A / B ve ad değişikliği satırları); S-LUC-16d (r4d): ad yerine `email` yazmak (e-posta satırı) — her biri kırmızıya çevirir |
| LUC-17 (r4) | Geçmiş adaptörü (LU-19): `supplychain.loads.read` yok → 403, Gateway çağrısı yok; hedef URL tam olarak `/api/shipment-bundle/loads/{id:D}/history`; r4d (YY-3): 200 gövdesi bayt bayt değişmeden döner ve Auth'a hiçbir istek gitmez (`/api/users/` çağrısı yok); 404 ve 503 servis cevapları değişmeden geçer | S-LUC-17a (r4d): adaptöre Auth etiket okuması eklemek ya da gövdeyi değiştirmek (bayt ve çağrı satırı); S-LUC-17b: izin kontrolünü kaldırmak kırmızıya çevirir |
| LUC-18 (r4) | Geçmiş ekranı (JS, LU-16): "Görüntüle" her satırda; açılınca tek geçmiş isteği; satırlar `version` sırasıyla; r4d: `actorDisplayName` doluyken ad metin olarak (ad `<b>x</b>` içerse de DOM'da öğe oluşmaz), `null` iken (eski satır) kısa kimlik + `HistoryUnknownUser`; `occurredAt` `null` iken `NotProvided`; not `<script>` içerse de metin olarak görünür (DOM'da öğe oluşmaz); 404'te görünüm kapanır ve liste yenilenir; hata durumunda `HistoryRetry` yeni istek atar | S-LUC-18a: notu `innerHTML` ile yazmak; S-LUC-18b: `actorDisplayName` yokken `actorId`'yi ad gibi göstermek; S-LUC-18c (r4d): adı `innerHTML` ile yazmak — her biri kırmızıya çevirir |
| LUC-19 (r4) | Sayfalı liste servisi (LU-20): 7 yükle `page=2&pageSize=3` → 3 satır, `total` 7, `filteredTotal` 7, `page` 2, `pageSize` 3; `search` bir `loadNumber` parçasıyla → yalnız eşleşen, `filteredTotal` < `total`; `search` `.*` → düz metin (eşleşme yok); `orderBy=status&orderDir=desc` ve eşit değerlerde `_id` ile kararlı sıra (iki çağrıda aynı); son sayfa ötesi → 200 boş `items`; `pageSize=0`, `pageSize=201`, `page=0`, `page=abc`, tekrarlı `page`, 101 karakter `search`, `orderBy=shipmentIds`, `orderDir=up` → 400 `INVALID_REQUEST` Loads zarfıyla | S-LUC-19a: `Skip` / `Limit`'i kaldırmak; S-LUC-19b: aramayı düzenli ifade olarak çalıştırmak; S-LUC-19c: sıralamadan `_id`'yi çıkarmak kırmızıya çevirir |
| LUC-20 (r4) | Geriye uyum (LU-20): `page` ve `pageSize` olmadan çağrı → cevap anahtar kümesi tam olarak `contractVersion`, `items`, `total` ve bütün satırlar (`LoadContractTests.cs:348-351` değişmez); **r4c (F-7):** 7 yük, sayfasız `search` (bir `loadNumber` parçası) + `orderBy=loadNumber&orderDir=desc` → anahtar kümesi tam olarak `contractVersion`, `items`, `total`; `items` yalnız eşleşenler, azalan sırayla; `total` == `items.length` (arama sonrası); `filteredTotal`, `page`, `pageSize` yok | S-LUC-20: parametresiz çağrıda varsayılan sayfalamayı açmak; S-LUC-20b (r4c, F-7): sayfasız aramada `total`'ı arama öncesi saymak ya da `filteredTotal` eklemek — her biri kırmızıya çevirir |
| LUC-21 (r4) | Sayfalı liste adaptörü (LU-21): `start=50&length=50` → Gateway sorgusunda `page=2&pageSize=50`; `length=201`, `start=-1`, beyaz liste dışı `orderBy` → yerel 400, Gateway çağrısı yok; cevap zarfı `{ data: { items, total, filteredTotal, page, pageSize }, draw }` ve `draw` istekteki değer | S-LUC-21: `length` üst sınırını kaldırmak kırmızıya çevirir |
| LUC-22 (r4) | Sayfalı liste ekranı (LU-21): `verify_datatable_page.py … --format gaps` veri modu satırını üretmez (künye, `data-dt-data-mode="server"` ve `createList({ dataMode: 'server' })` eşit); JS testi: sayfa `serverSide` ya da `ajax.data` yazmaz; her istekte `legalEntityId`; 5 sütunlu eski kayıtlı görünüm hata vermeden varsayılan sütun sırasıyla açılır; r4b: doğrulayıcı dışa aktarma beyanı satırını da üretmez (`export: { mode: 'server' }` var) | S-LUC-22: tabloda `data-dt-data-mode="client"` bırakmak doğrulayıcıyı kırmızıya çevirir |
| LUC-23 (r4) | Gateway (LU-23, `integration-agent` iş notu): `ocelot.json`'da `/api/shipment-bundle/loads/{loadId}/history` ve (r4b) `/api/shipment-bundle/loads/export` yalnız GET ve OPTIONS; `Mvp6ExplicitRoutesTests` iki satırı yeşil; canlıda geçmiş ve dışa aktarma Gateway üzerinden 200 (dosya baytları servisinkiyle aynı) | Bir rota satırını silmek `Mvp6ExplicitRoutesTests`'i kırmızıya çevirir |
| LUC-24 (r4) | Bağımsız UI doğrulaması (LU-24, SS-6): ekranı yazan oturumdan ayrı bir oturum, DL-3 ekranını son haliyle (geçiş, iptal onayı, geçmiş, sayfalı liste, 7 dil, UAS) bir kez doğrular; kayıt `docs/records/reviews/MOD-0185/` altında; bulgusuz ya da bulguları kapanmış olmadan DL-3 kabul edilmez ve ROOT-UI-01 ile §30.5 "Independent UI VER" kapanmaz | — (inceleme kaydı) |
| LUC-25 (r4b) | Dışa aktarma servisi (LU-25; gerçek Mongo, `LoadTestContext`): iki kiracı × iki tüzel kişi, kendi kapsamında 7 yük + 1 silinmiş; `GET /api/shipment-bundle/loads/export` (biçimsiz) → 200, `text/csv; charset=utf-8`, UTF-8 BOM, ad `loads-yyyyMMdd-HHmm.csv`, başlık + 7 satır, sütunlar `loadNumber`, `carrierId`, `shipmentIds`, `status` sırasıyla; başka kapsamın ve silinmiş yükün satırı yok; `search` + `orderBy=status&orderDir=desc` + `status` süzgeciyle dosyanın satır sırası, aynı parametrelerle `queryLoads`'un bütün sayfalarının sırasıyla bire bir aynı; `columns=status,loadNumber` → iki sütun bu sırayla; `columns=tenantId` ve `columns=lifecycleCorrelationId` → 400 `EXPORT_COLUMNS_INVALID`; `format=pdf` → 400 `EXPORT_FORMAT_INVALID`; `page=1` → 400 `INVALID_REQUEST`; `orderBy=shipmentIds` → 400 `INVALID_REQUEST`; izin yok → 403; `Accept-Language: tr` → başlıklar ve durum etiketleri `LoadExport.tr.resx`'ten, `Accept-Language: de` → İngilizce; `loadNumber`'ı `=HYPERLINK("x")` olan yükün hücresi `'=` ile başlar, `-5` olan dokunulmaz; tam 50 000 eşleşen satır → 200 ve 50 000 veri satırı, 50 001 → 413 `EXPORT_TOO_LARGE` ve dosya yok (fikstür doğrudan `InsertMany`); dışa aktarma altı koleksiyonun hiçbirine yazmaz. **r4c (F-1, VV-1):** `format=xlsx` → 200, içerik türü `application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`, ad `loads-yyyyMMdd-HHmm.xlsx`; dosya ClosedXML ile geri okunur: başlık satırı, veri satırı sayısı ve satır sırası aynı parametrelerle CSV ile aynı; `=HYPERLINK("x")` hücresi metin tipli, formülsüz (`HasFormula` false) ve değeri aynen; `Accept-Language: tr` başlıkları `LoadExport.tr.resx`'ten; 50 000 eşleşen satırda `format=xlsx` → 200, 50 001'de → 413 `EXPORT_TOO_LARGE` ve dosya yok | S-LUC-25a: CSV'yi `ListExportWriter` yerine elle yazmak (enjeksiyon satırı); S-LUC-25b: dışa aktarma sorgusundan `LegalEntityId` koşulunu kaldırmak (izolasyon satırı); S-LUC-25c: sınır karşılaştırmasını `>=` yapmak (50 000 satırı) ya da sınırı kaldırmak (50 001 satırı); S-LUC-25d: dışa aktarmanın sıralamasını listeden ayrı kurmak ya da `_id` kırıcısını çıkarmak (sıra eşitliği satırı); S-LUC-25e: başlıkları sabit İngilizce yazmak (`tr` satırı); S-LUC-25f: bilinmeyen sütunu sessizce atlamak (400 satırı); S-LUC-25g (r4c, F-2): dışa aktarma eyleminden `LoadPermission` özniteliğini kaldırmak (izin yok → 403 satırı; `LoadContextMiddleware.cs:44`); S-LUC-25h (r4c, F-1): XLSX hücresini formül olarak yazmak ya da XLSX'i `ListExportWriter.Write` dışında üretmek (metin satırı); S-LUC-25i (r4c, F-1): satır sınırı kontrolünü yalnız CSV dalına koymak (XLSX 50 001 satırı) — her biri kırmızıya çevirir |
| LUC-26 (r4b) | Dışa aktarma adaptörü ve ekranı (LU-26): `supplychain.loads.read` yok → 403, Gateway çağrısı yok; `format=pdf`, bilinmeyen sütun, 101 karakter `search`, beyaz liste dışı `orderBy` → yerel 400, Gateway çağrısı yok; Gateway hedefi tam olarak `/api/shipment-bundle/loads/export`, sorgu `format`, `columns`, `search`, `orderBy`, `orderDir`, `status`, `carrierId` taşır, `start` / `length` / `draw` / `legalEntityId` taşımaz; kapsam başlıkları taleplerden; `Accept-Language` aynen; istekte `X-Correlation-Id` yoksa üretilir, varsa aynısı gider; 200 gövdesi bayt bayt (BOM dahil) ve `Content-Type` / `Content-Disposition` aynen döner; 413 ve 400 durum ve gövdesi aynen döner. JS testi: `createList` `export: { mode: 'server', url: '/SupplyChain/Loads/api/export?legalEntityId=…', fileName: 'loads' }` alır; dışa aktarma girdileri İşlem menüsünde var; dışa aktarma isteği tablonun süzgeç, arama ve sıralamasını taşır, `start` / `length` taşımaz; 413'te `ExportTooLarge` uyarısı. Koruma testi `supplychain-loads-export-labels.test.js` 7 dilde yeşil. **r4c (F-1, VV-1):** `format=xlsx` Gateway sorgusuna aynen gider; 200 XLSX gövdesi bayt bayt, `Content-Type` (`application/vnd.openxmlformats-officedocument.spreadsheetml.sheet`) ve `Content-Disposition` (`.xlsx`) aynen döner; JS testi: Excel girdisi `format=xlsx` ister | S-LUC-26a: dışa aktarmayı var olan `ProxyAsync` ile metin olarak geçirmek (bayt satırı; **[Çıkarım]** BOM metin okumada düşer, test ölçer); S-LUC-26b: `Accept-Language`'ı iletmemek; S-LUC-26c: `index.js:503-505` süzgecini bırakmak (menü satırı); S-LUC-26d: `LoadExport.tr.resx`'te bir başlığı ekrandan farklı yazmak (koruma testi); S-LUC-26e (r4c, F-2): adaptörde `supplychain.loads.read` kontrolünü kaldırmak (403 ve Gateway çağrısı yok satırı); S-LUC-26f (r4c, F-1): adaptörde `format`'ı `csv`'ye sabitlemek ya da XLSX gövdesini metin olarak geçirmek (XLSX bayt satırı) — her biri kırmızıya çevirir |

### 32.6 Sahip olunan dosyalar (DL-3)

Önek S, §25'teki gibi. **Servis:** `S.Application/Features/Loads/LoadModels.cs` (`LoadWire.TransitionValid`; r4: `LoadListResponse`
isteğe bağlı alanları, `LoadHistoryResponse`, `LoadHistoryEntry`); r4: `S.Api/Features/Loads/LoadsController.cs` (liste parametreleri,
geçmiş eylemi), `S.Api/Features/Loads/LoadContextMiddleware.cs` (yalnız LU-20 sorgu doğrulaması), `S.Application/Features/Loads/Queries/GetLoadListQuery.cs`,
yeni `…/Queries/GetLoadHistoryQuery.cs`, `…/Handlers/QueryHandlers/GetLoadListHandler.cs`, yeni `…/Handlers/QueryHandlers/GetLoadHistoryHandler.cs`,
`…/Validators/GetLoadListValidator.cs`, yeni `…/Validators/GetLoadHistoryValidator.cs`, `…/Validators/TransitionLoadValidator.cs` (LU-22),
`S.Domain/Features/Loads/ILoadRepository.cs`, `S.Domain/Features/Loads/LoadAuditEntry.cs`, `S.Persistence/Features/Loads/LoadRepository.cs`
(sayfalı sorgu, geçmiş okuması, audit `OccurredAt`), `S.Persistence/Features/Loads/LoadSchema.cs` (geçmiş dizini). **Servis testleri**
(`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/`): `LoadContractTests.cs` (`TransitionBody` yardımcısı —
Cancelled'da varsayılan not, r4: varsayılan `occurredAt` geçmişte; `LoadTestContext`'e r4'te yalnız `TimeProvider` sahtesi), yeni
`LoadCancellationNoteTests.cs`; r4: yeni `LoadOccurredAtTests.cs`, `LoadHistoryTests.cs`, `LoadPagingTests.cs`; `LoadLifecycleTests.cs`,
`LoadAtomicityTests.cs`, `LoadConcurrencyTests.cs`, `LoadReplayTests.cs`, `LoadEventCorrelationTests.cs`, `LoadIsolationTests.cs` yalnız
yardımcı değişikliği yetmezse. **Web:** `frontend/Diten.Web/Controllers/SupplyChainLoadsController.cs`; `frontend/Diten.Web/Views/SupplyChain/Loads/{Index.cshtml,
_DataTable.cshtml, _IndexL10n.cshtml}` ve yeni `_TransitionOffcanvas.cshtml`, r4: yeni `_DetailsQuickView.cshtml`;
`frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Loads/{index.js, index.l10n.js}`; `frontend/Diten.Web/Resources/Views/SupplyChain/Loads/LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx`.
**Web testleri:** `frontend/Diten.Web.Tests/{Controllers/SupplyChainLoadsControllerTests.cs, Forms/LoadFormContractTests.cs, JavaScript/LoadIndexBehaviorTests.cs}`
ve gerekirse yeni `JavaScript/LoadTransitionBehaviorTests.cs`, r4: `JavaScript/LoadHistoryBehaviorTests.cs`. Etiket çözümü için
`frontend/Diten.Web/Models/Quarantine/QuarantinePeople.cs` **değiştirilmez**; gerekirse Loads'a özgü küçük bir yardımcı yazılır (paylaşılan
bir yardımcıya çevirmek başka modülün dosyasıdır, önce sorulur, XMC-001). **Sözleşme:** P-5 dosyaları yalnız CT yamasının uygulanmasıyla.
**Gateway (r4):** `gateway/Diten.ApiGateway/ocelot.json` ve `gateway/Diten.ApiGateway.Tests/Mvp6ExplicitRoutesTests.cs` bu paketin değil,
`integration-agent` iş notunun dosyalarıdır (LU-23). **Auth (r4):** hiçbir Auth dosyası bu paketin değildir; RT yalnız 32.11'deki kapıyla.
**Yazılmaz:** 32.1 "Kapsam dışı" ve LU-14'teki her yol; başka bir modülün dosyası (gerekirse önce sorulur, XMC-001). DL-2 dosyaları DL-3'te
değişebilir (aynı dosyalar), ama yalnız DL-2 birleştikten sonra ve §31 kurallarını bozmadan (LUC-13).

**r4b (TT-2) dosyaları.** Servis: `S.Api/Features/Loads/LoadsController.cs` (dışa aktarma eylemi), yeni `S.Api/Export/LoadExportColumns.cs`,
yeni `S.Api/Resources/LoadExport{,.tr,.fr,.es,.zh,.ar,.ru}.resx`, `S.Api/Diten.SupplyChainService.Api.csproj` (yalnız tek `ListExport` proje
başvurusu satırı; paylaşılan derleme dosyası), `S.Application/Common/ContractErrorCodes.cs` (yalnız üç sabit eklenir; DL-2 de bu dosyayı
değiştirir, DL-3 değişikliği DL-2 birleştikten sonra), `…/Queries/GetLoadListQuery.cs` ve `…/Handlers/QueryHandlers/GetLoadListHandler.cs`
(dışa aktarma satır sınırı), `S.Persistence/Features/Loads/LoadRepository.cs` (sayım ve sınırlı okuma); servis testi yeni `LoadExportTests.cs`.
Web: `frontend/Diten.Web/Controllers/SupplyChainLoadsController.cs` (`api/export`), `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Loads/index.js`
(`export` beyanı, süzgecin kaldırılması); Web testleri `Controllers/SupplyChainLoadsControllerTests.cs`, `JavaScript/LoadIndexBehaviorTests.cs`
ve yeni `frontend/Diten.Web/tests/supplychain-loads-export-labels.test.js`. `Diten.Building.Blocks` dosyaları, ortak
`frontend/Diten.Web/tests/list-export-labels-match-screen.test.js`, `diten-datatable.js` ve `dt-defaults.js` **değiştirilmez** (başka
sahibin dosyaları; gerekirse önce sorulur, XMC-001). Gateway: iki rota `integration-agent` iş notunda (LU-23).

**r4d (YY-3) dosyaları.** Ad çözümü Web'den kalktığı için yukarıdaki `QuarantinePeople.cs` / etiket yardımcısı cümlesi geçersizdir (Web'de
yeni yardımcı yok). Servis: `S.Application/Features/Loads/LoadRequestContext.cs` (ad), `S.Api/Features/Loads/LoadContextMiddleware.cs`
(adı token'dan okur), `S.Domain/Features/Loads/LoadAuditEntry.cs`, `S.Persistence/Features/Loads/LoadRepository.cs` (`ActorDisplayName`),
`S.Application/Features/Loads/LoadModels.cs` (`LoadHistoryEntry.actorDisplayName`); test `LoadHistoryTests.cs`. `S.Api/CentralAudit/SupplyChainCentralAuditScope.cs`
değiştirilmez (XMC-001). Auth dosyası yok.

### 32.7 Audited Events (AUD-001)

DL-3 yeni yazma komutu eklemez. `TransitionLoadCommand` (işlem `transitionLoad`) bugünkü gibi denetlenir: modül satırı `loads_audit`
(`LoadRepository.cs:70`; iptalde artık her zaman dolu bir `Note`) ve BL-501 merkez satırı `central_audit_outbox` (§31.6). LU-5 ile
reddedilen istek ne modül ne merkez satırı bırakır (LUC-1; §31.5 LC-11 deseni). **r4:** LU-22 ile reddedilen istek de iz bırakmaz
(LUC-14). `CreateLoadCommand` ve `TransitionLoadCommand`'ın `loads_audit` satırı bir alan kazanır (`OccurredAt`, LU-18); merkez satırı
değişmez. `queryLoadHistory` ve sayfalı `queryLoads` okumadır, denetim satırı yazmaz (AUD-001 yazma komutlarını kapsar). Servisin denetim
altyapısı bugün vardır (`loads_audit` ve `central_audit_outbox`, §31.6); `Dependencies`'e engel eklenmez. **r4b:** `exportLoads` okumadır;
dosya üretmek denetim satırı yazmaz (AUD-001 yazma komutlarını kapsar; dışa aktarma denetimi bugün yalnız Platform'dadır,
`.antigravity/rules/frontend-datatable-template.md:129`). **r4d (YY-3):** `CreateLoadCommand` ve `TransitionLoadCommand`'ın `loads_audit` satırı
`ActorDisplayName` alanını da kazanır (LU-18); merkez satırı değişmez.

### 32.8 Giriş kapıları (DL-3)

- [x] Kimlik ön kontrolü: `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0185 --name "Routing & Load Planning"` → OK (2026-12-03; r4, r4b, r4c ve r4d: 2026-12-04 OK).
- [x] Sahip kararı: NN-1…NN-5 (`ct-owner-decisions-2026-12-03-09.md`), kesin kayıt `mod0185-d15-load-plan-transition-ui-owner-decision-01.md`; r4: SS-1…SS-7, SS-10, SS-11 (`ct-owner-decisions-2026-12-04-02.md`); r4b: TT-1…TT-6 (`ct-owner-decisions-2026-12-04-03.md`); r4d: YY-1…YY-3, YY-6, YY-7 (`ct-owner-decisions-2026-12-04-08.md`).
- [x] r4b bağımsız incelemesi (CT-APR-02): `docs/records/reviews/MOD-0185/2026-12-04-c9da85dd.md` — KOŞULLU, F-1…F-8; r4c ile kapatıldı (32.14).
- [x] r4c dar bakışı (CT-APR-02): `docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md` — UYGUN; F-1 r4d'de kapandı (T-3, T-5), F-2 YY-6 ile kapandı.
- [ ] r4d farkına dar bakış (CT-APR-02) ve r4d baytlarına bağlı tek CT-APR-01 satırı (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP); satır DL-2 + DL-3'ü kapsar (SS-5).
- [ ] Karar kayıtları (r4b: `ct-owner-decisions-2026-12-04-03.md`; r4c: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md` dahil) ve inceleme kayıtları (r4c: `docs/records/reviews/MOD-0185/2026-12-04-c9da85dd.md` dahil; r4d: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md` ve `docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md`) r4d onay satırıyla aynı docs PR'ında `main`'e girer (r4, F-8; 32.12).
- [ ] DL-2 PR'ı (MOD-0187 DL-2 + bu paketin DL-2'si, 3.8.0) DL-3'ün birleşeceği hatta.
- [x] P-5 sınıfı ve numarası (r4b): TT-4 küçük sürüm, gerekçeli istisna; TT-5 3.9.0 (`ct-owner-decisions-2026-12-04-03.md`); pay TT-1 (5 dakika).
- [x] Dışa aktarma biçimi (r4c, F-3): CSV + Excel — VV-1 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md`); O-185-17 kapandı.
- [ ] P-5 yaması (3.9.0; T-1…T-8) yazıldı ve 3.8.0 sonucunun üstüne `git apply --check` temiz.
- [ ] R185-C04 tüketici onayı (r4c, F-6): "dış tüketici yok" beyanı bir CT kaydında, P-5 yayımından önce (annex `:195-196`).
- [ ] `integration-agent` iş notu: iki Gateway rotası — geçmiş ve (r4b) dışa aktarma (LU-23), DL-3 canlı turundan (LUC-12, LUC-23) önce.
- [ ] LL-4 kod sırası: DL-3, MOD-0187 + MOD-0185 DL-2'den sonra gelir (`ct-owner-decisions-2026-12-03-07.md` LL-4).
- [ ] Geliştiren: merkez (NN-5). Dal ve iş notu CT tarafından ayrıca verilir; DL-3 iş notu alt madde RT'yi kapsamaz.
- [x] Alt madde RT için XMC-001 onayı: Ali (GMG-ERP) — YY-1, YY-7 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md`).
- [ ] Alt madde RT: şablon `LoadPlanner` Auth kulesinin kendi paketinde yazılır ve Ali onaylar; Auth sırasında önce `LoadPlanner`, sonra `SupplierEvaluator` (MOD-0147); ikisi de Auth'taki mevcut iki işten sonra (YY-7). Bu paket Auth kodu yazmaz; DL-3'ün kabulü bu kapıyı beklemez (TT-6).

### 32.9 Açık maddeler (r4, r4b)

| # | Soru | Kime |
|---|---|---|
| O-185-4 | Kapandı (r4b): TT-4 — küçük sürüm, gerekçeli istisna (32.4) | — |
| O-185-5 | Kapandı (r4b): TT-5 — 3.9.0; sıra 3.6.0 → 3.7.0 → 3.8.0 → 3.9.0 (32.4) | — |
| O-185-6 | Kapandı (r4): SS-5 seçenek A — tek r4 satırı DL-2 + DL-3; r2 satırı bırakılır | — |
| O-185-7 | Kapandı (r4): SS-1 — geçmiş ve iptal notları kapsamda (LU-16…LU-19) | — |
| O-185-8 | Kapandı (r4): SS-6 — UI VER DL-3 kabulüyle (LU-24, LUC-24) | — |
| O-185-9 | Kapandı (r4): SS-2 — gelecek tarih yasak, geçmiş serbest (LU-3, LU-22) | — |
| O-185-10 | Kapandı (r4): SS-3 — yalnız boşluk not geçersiz; ret kodu 400 `INVALID_REQUEST` (LU-4, LU-5) | — |
| O-185-11 | Kapandı (r4): SS-7 — `data_mode: server`, `queryLoads` sayfalama (LU-20, LU-21) | — |
| O-185-12 | Karar kısmı kapandı (r4): SS-4 — elle atama + modül rol şablonu. Uygulama kapısı O-185-15'e taşındı | — |
| O-185-13 | Kapandı (r4b): TT-1 — 5 dakika pay; ekran ve servis (LU-3, LU-22, LUC-7, LUC-14) | — |
| O-185-14 | Kapandı (r4b): TT-2 — sunucu taraflı dışa aktarma DL-3'te (LU-25, LU-26, T-8, LUC-25, LUC-26) | — |
| O-185-15 | Kapandı (r4d): YY-1, YY-7 — Ali onayladı; `LoadPlanner` / "Yük planlama", içerik `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition`; şablon yalnız modülün kendi anahtarlarını verir (YY-2); kiracı modülü aldığında uygulanır, var olan kiracıları Auth kulesi ölçer; şablonu Auth kulesi kendi paketinde yazar (32.11) | — |
| O-185-16 | Kapandı (r4b): TT-3 — `auth.users.lookup` RT içeriğinde. **r4d: TT-3 YY-2 ile geçersiz** — `auth.users.lookup` şablona girmez; geçmişte ad YY-3 ile servisten gelir (LU-18, LU-19) | — |
| O-185-17 (yeni, r4b) | Dışa aktarma biçimi. TT-2 CSV der. Ortak ekran fabrikası sunucu modunda CSV **ve** Excel girdisini birlikte çizer, Excel `format=xlsx` ister (`wwwroot/assets/js/dt-defaults.js:1385-1389`, `diten-datatable.js:826`); Excel girdisini tek başına gizleyen seçenek yok (`diten-datatable.js:928-940` yalnız `mode` ve `url` okur). r4b varsayılanı: uç ortak sözleşmenin iki biçimini de verir (aynı satırlar, aynı sütunlar; XLSX hücreleri metin, `.antigravity/rules/frontend-datatable-template.md:122`; emsal MOD-0143 DL-5 `format=csv\|xlsx`). Yalnız CSV istenirse `xlsx` → 400 `EXPORT_FORMAT_INVALID` olur ve Excel girdisi her tıklamada hata verir; girdiyi gizlemek ortak dosyaların (`diten-datatable.js`, `dt-defaults.js`) değişikliğidir, XMC-001. Excel de kalsın mı? Cevap P-5 yaması yazılmadan gerekir (T-8 içerik türleri) | **KARARLANDI: CSV + Excel** (Beste 2026-12-04, `ct-owner-decisions-2026-12-04-05.md` VV-1): uç iki biçimi de verir (r4b varsayılanı); ortak dosyalar değişmez |

### 32.10 Revizyon r3 — değişiklik günlüğü

r2'nin LF sha256'sı `02ac2e24d2a51594445edd37bd4ed303a5205e79a95869326ab90c880cd64e51` (`origin/main` `9ecce653c`'deki dosya; CT HEAD'deki
dosya bayt bayt aynı).

| Yer | r2 | r3 |
|---|---|---|
| Künye `revision`, `status_note` | r2 | r3 notu öne eklendi; r3 cümlesi; `status` ve `approval_status` değişmez (32.0) |
| §7 | DL-2 sözleşme satırı | DL-3 sözleşme satırı (P-5) eklendi; DL-2 satırı değişmez |
| §29 açık boşluk 2 | "a transition button still needs its own approved scope" | r3 notu: kapsam DL-3; eylem tablosu ve M-01…M-08 değişmez |
| §30.1 | "No transition UI in this slice (ROOT-UI-01)" | r3 notu: DL-3 sonraki dilim; DL-1 yeniden açılmaz |
| §30.5 ROOT-UI-01 | açık | DL-3'e bağlandı; DL-3 kabulüyle kapanır |
| §31.3 son cümle | "ROOT-UI-01 stays a separate scope" | parantez içi r3 notu; DL-2 kapsamı değişmez |
| §32 | — | yeni (DL-3) |
| Teslim dilimleri | DL-1, DL-2 | DL-3 satırı ve notu |

r3'te değişmeyen: §1–§6, §8–§28, §29'un boşluk 2 dışı, §30.2–§30.4, §31.1, §31.2, §31.4–§31.9 ve dilim tablosundaki DL-1 ve DL-2
satırları ve notu; DL-2'nin hiçbir kuralı ve kabul ölçütü. Eklenen notlar var olan cümleleri silmez; her biri "r3" diye başlar.

### 32.11 Modül rol şablonu — alt madde RT (r4)

**Karar (r4d).** SS-4 iki yolu birlikte ister: kiracı yöneticisinin elle ataması geçerli kalır **ve** modül için hazır bir rol şablonu
eklenir. Ali (GMG-ERP; Auth sahibi) XMC-001'i onayladı (YY-1, YY-7; `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md`). Şablonu **Auth
kulesi kendi paketinde yazar ve Ali onaylar**; bu paket Auth kodu yazmaz. Auth sırasında önce `LoadPlanner`, sonra MOD-0147'nin
`SupplierEvaluator`'ı gelir; ikisi de Auth'taki mevcut iki işten sonra yapılır (YY-7). RT DL-3 içinde ayrı kapılı alt madde olarak kalır;
DL-3'ün kuralları ve kabulü RT'yi beklemez, DL-3 iş notu RT'yi kapsamaz (TT-6). r4'ün SS-11 "açık kapı" metni ve r4b'nin beş anahtarlı
içeriği r4d ile geçersizdir.

**İçerik (YY-1, YY-2).**
- Rol kodu `LoadPlanner`, görünen ad "Yük planlama" (yerelleştirme kurallarına göre; çevirileri Auth paketi yazar).
- Anahtarlar tam olarak `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition` (`loads.create`'i Ali'nin ekibi
  önerdi, Beste teyit etti). Üçü de modülün kendi anahtarlarıdır (`Infrastructure/Features/Loads/LoadPermissions.cs:4-6`). Yeni anahtar yok.
- Şablon yalnız modülün kendi anahtarlarını verir (YY-2). `supplychain.carriers.read` ve `supplychain.shipments.read` (referans okuyan
  hedefler için, LU-10) ve `auth.users.lookup` şablona girmez; gerekirse kiracı yöneticisi elle atar. r4b'nin TT-3'ü YY-2 ile geçersizdir;
  geçmişte kişi adı Auth'a gitmeden servisten gelir (YY-3; LU-18, LU-19).
- Uygulama: şablon kiracı modülü aldığında uygulanır; var olan kiracılara etkisini Auth kulesi ölçer (YY-1).

**Ölçülen emsal ve r4 kısıtlarının durumu (`origin/main` `600d5ec27`; `e00c3f903`'te aynı).**
- Emsal: MOD-0018-FU31 — `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs:8-15`:
  modül koduna bağlı profil, özel kiracı sistem rolleri, her rol "şablonu ∩ modülün bildirdiği anahtarlar" alır; yönlendirme
  `EntitlementPermissionSyncService.cs:358-364`, özel rollerin bulunması ya da oluşturulması `:891-930`. **[Çıkarım]** Bu desen YY-2 ile
  uyumludur; tasarım Auth paketinindir.
- r4 Kısıt 1 (iki okuma anahtarını başka modül kodları bildirir) ve Kısıt 2 (Q358: `supplychain.shipments.*` yalnız Shipments
  yetkilendirmesiyle) YY-2 ile konu dışı kaldı: şablonda başka modülün anahtarı yoktur.
- r4 Kısıt 3 (varsayılan şablon kiracı kurulumunda bir kez uygulanır; `DefaultRoleTemplateOnceTests.cs:20-21`) YY-1 ile Auth kulesinin
  ölçümüne bırakıldı.

**Dosyalar ve kabul.** Hiçbir Auth dosyası bu paketin değildir (XMC-001). **RT'nin bu pakette kabul ölçütü ve sabotajı yoktur: kabul ve
sabotaj Auth kulesinin paketinde yazılır ve ölçülür.** Aşağıdaki tablo yalnız Auth paketine devredilen beklentidir; bu paketin kabulü
sayılmaz ve DL-3 kanıtına girmez. Auth paketindeki tasarım bu içerikten ayrılırsa (rol kodu, anahtar kümesi) bu paket r5 ve dar bakış ister.

| AC | Auth paketine devredilen beklenti (bu paketin kabulü değil) | Sabotaj |
|---|---|---|
| LUC-RT1 | Şablon `LoadPlanner` / "Yük planlama"; anahtar kümesi tam olarak `supplychain.loads.read`, `supplychain.loads.create`, `supplychain.loads.transition`; başka modülün anahtarı yok (`supplychain.carriers.read`, `supplychain.shipments.read`, `auth.users.lookup` dahil); modülü alan kiracıda uygulanır | — Auth paketinde; r4 / r4b'nin S-LUC-RT1 ve S-LUC-RT1b'si bu paketten düştü |
| LUC-RT2 | Canlı (Gateway 5000, E4): yalnız `LoadPlanner` atanmış kullanıcı listeyi görür ve bir yükü notla iptal eder → 200; referans okuyan hedefler (Planned…Dispatched) ekranda listelenmez (LU-10 a); `LoadPlanner` + elle atanmış iki okuma izniyle Planned → 200 | — Auth paketinde ve DL-3 canlı turunda gözlem; bu paketin sabotajı yok |

### 32.12 Revizyon r4 — değişiklik günlüğü ve bulgu kapanışı

r3'ün LF sha256'sı `1feda2adb02bc07b1b7c01681069f9fe1d39b592b9bd79ee635a0ae99ae2dfb9` (commit `bc6f75eb6`). Kaynaklar: sahip kararları
`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-02.md` (SS-1…SS-11) ve inceleme `docs/records/reviews/MOD-0185/2026-12-04-1feda2ad.md`
(F-1…F-8). Bütün atıflar `origin/main` `600d5ec27` üzerinde yeniden açıldı.

**Bulgu kapanışı.**

| Bulgu | `origin/main` `600d5ec27` ölçümü | Kapatan |
|---|---|---|
| F-1 ÖNEMLİ — dört varsayılan sahip teyidi istiyor | Beste dört soruyu cevapladı: SS-1 (geçmiş kapsamda), SS-2 (gelecek tarih yasak), SS-3 (teyit), SS-4 (elle atama + şablon). Üçü varsayılanı değiştirdi; inceleme önerisi gereği r4 ve dar yeniden inceleme | LU-3, LU-10, LU-16…LU-24, 32.4, 32.11; O-185-7, O-185-9, O-185-10, O-185-12 kapandı |
| F-2 ÖNEMLİ — r2 satırı ile yeni satırın ilişkisi, öneri notu DL-2'yi anmıyor | `approvals.tsv:121` r2 baytlarına (`02ac2e24…`) bağlı, onay bekliyor; SS-5 seçenek A | 32.0 "Onayın kapsamı"; dilim notundaki öneri notu DL-2 + DL-3; `status_note` r4 cümlesi; O-185-6 kapandı |
| F-3 ÖNEMLİ — künyede `data_mode` yok | SS-7: sunucu modu; `queryLoads` sayfalamasız (`shipment-bundle.openapi.yaml:516-536`, `:3577-3582`) | künyede `data_mode: server`; LU-20, LU-21; T-5; LUC-19…LUC-22; O-185-11 kapandı |
| F-4 DÜŞÜK — annex `:134` / `:135` istisnası yazılmamış | Annex satırları aynı (LF sha256 `9d8a3706…f5034`) | LU-6 r4 cümlesi; T-3; semver gerekçesi (32.4) |
| F-5 DÜŞÜK — `EntitlementPermissionSyncService.cs:575-577` origin/main'e göre yanlış | Doğru yerler `:93-97` (hedef roller) ve `:663-673` (`SelectForRole`); ayrıca FU31 emsali `origin/main`'de var, CT HEAD'de yok | LU-10 düzeltildi; 32.11 emsal ve kısıtlar |
| F-6 DÜŞÜK — "DL-2 metni r2 ile aynıdır" fazla geniş | §31'de tek fark §31.3'teki r3 notu; r4 §31'e dokunmadı | 32.0 cümlesi düzeltildi |
| F-7 DÜŞÜK — anahtar listesi ve iki JS sabotajı eksik | — | LU-13 (son liste teslim kaydında, ad listesi testi); LUC-7 S-LUC-7c, S-LUC-7d (ve S-LUC-7e); LUC-10 |
| F-8 DÜŞÜK — karar dosyası `origin/main`'de yok | `mod0185-d15-…-01.md`, `ct-owner-decisions-2026-12-03-09.md`, `-2026-12-04-02.md` ve iki inceleme kaydı `origin/main`'de yok, CT dalında izleniyor | PR işi: r4 paketi, bu karar ve inceleme kayıtları ve r4 onay satırı aynı docs PR'ıyla `main`'e girer (32.8). Paket değişikliği gerektirmez |

**Değişiklik günlüğü (r3 → r4).**

| Yer | r3 | r4 |
|---|---|---|
| Künye | `data_mode` yok; `revision` r3 başta | `data_mode: server` eklendi; `revision`'ın başına r4 özeti; `status_note`'a r4 cümlesi (r2 "that approval covers DL-2 only" ve r3 inceleme cümlelerini geçersiz kılar); `status` ve `approval_status` değişmez (S-49) |
| §7 DL-3 sözleşme satırı | P-5 yalnız zorunlu not; numara atanmadı | P-5 dört parça; r4 ölçümü ve önerisi 3.9.0; O-185-13 ve Gateway rotası kapıları. DL-2 satırı değişmez |
| §29 açık boşluk 2 | r3 notu | r4 notu: geçmiş görünümü manifest eylemi eklemez; M-01…M-08 değişmez |
| §30.1 | r3 notu | r4 notu: DL-3 listeyi sunucu moduna taşır |
| §30.5 | UI VER O-185-8'e bağlı | r4 notu: SS-6, DL-3 kabulüyle kapanır |
| §31 | — | **değişmez** (bayt bayt) |
| §32 başlığı ve giriş | "Yük planı durum geçişi ekranı — DL-3 (r3)" | "Yük planı durum geçişi ekranı; durum kaydı görünümü ve sayfalı liste — DL-3 (r3 ve r4)"; r4 giriş paragrafı |
| 32.0 | NN tablosu; onay kapsamı açık soru | SS satırları; `data_mode` paragrafı; "Onayın kapsamı" SS-5 ile; F-6 düzeltmesi |
| 32.1 | geçmiş kapsam dışı | geçmiş, sayfalı liste, Gateway rotası ve RT satırları |
| 32.2 | LU-1…LU-15 | LU-1, LU-3, LU-4, LU-5 (teyit), LU-6 (F-4), LU-8, LU-9, LU-10 (F-5, SS-4), LU-11, LU-12, LU-13 (F-7), LU-14, LU-15 güncellendi; yeni LU-16…LU-24 |
| 32.3 | üç alan | `occurredAt` gelecek yasağı; beş sorgu parametresi ve geçmiş yolu |
| 32.4 | T-1…T-4; P-5 numarasız | T-1…T-3 genişledi; yeni T-5…T-7; zincir `600d5ec27`'de yeniden ölçüldü; sınıf ve numara önerisi; tek commit kapsamı |
| 32.5 | LUC-1…LUC-13 | LUC-5, LUC-7 (F-7), LUC-8, LUC-9, LUC-10 (F-7), LUC-12, LUC-13 güncellendi; yeni LUC-14…LUC-24 |
| 32.6 | servis yalnız `LoadModels.cs` | r4 servis, test, Web dosyaları; Gateway ve Auth dosyalarının sahipliği yazıldı |
| 32.7 | — | LU-22 reddi iz bırakmaz; audit `OccurredAt`; okumalar denetlenmez |
| 32.8 | r3 kapıları | r4 inceleme ve tek onay; docs PR (F-8); P-5 kararı ve O-185-13; `integration-agent`; RT kapısı |
| 32.9 | O-185-4…O-185-12 açık | O-185-6…O-185-11 kapandı, O-185-12 karar kısmı kapandı; O-185-4 / O-185-5 CT önerisiyle; yeni O-185-13…O-185-16 |
| 32.11, 32.12 | — | yeni |
| Teslim dilimleri | DL-3 satırı ve notu (r3) | DL-3 adı ve kapsadığı bölümler r4; r4 notu ve önerilen onay notu (SS-5) |

r4'te değişmeyen: §1–§28, §29'un boşluk 2 dışı, §30.2–§30.4, **§31'in tamamı** (DL-2 kuralları LR-1…LR-10 ve kabul ölçütleri LC-1…LC-11
bayt bayt), 32.10 (r3 günlüğü) ve dilim tablosundaki DL-1 ve DL-2 satırları ve notu. Eklenen notlar var olan cümleleri silmez; her biri "r4"
diye başlar. LU-4 ve LU-5'in kural metni değişmez (yalnız başlıklarına "r4: SS-3 teyit" eklendi).

**Ölçülmeyenler (r4).** Build, test ve sabotaj koşulmadı (paket işi). Canlı Gateway koşusu yapılmadı. Dış tüketici envanteri ölçülmedi.
`loads_audit`'te gerçek veride kaç satır olduğu ve geçmiş dizininin oluşturma süresi ölçülmedi. Auth'ta modüller arası bir şablonun
uygulanabilirliği koşularak ölçülmedi (32.11 kısıtları kod okumasından). `createList` sunucu modunun bu sayfanın kayıtlı görünüm biçimiyle
birlikte çalışması koşularak ölçülmedi (LUC-22 ölçer). `verify_datatable_page.py` 2026-12-04'te bugünkü sayfa üzerinde koşuldu (35 sapma).

### 32.13 Revizyon r4b — değişiklik günlüğü

r4'ün LF sha256'sı `ce5343366737ca286069b42aebc7d6854ca0ad600a28c6cc4fc27d62f75304de` (commit `ac259f6db`; onaylanmadı, incelenmedi).
Kaynak: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md` TT-1…TT-6 (TT-1…TT-3 Beste, TT-4…TT-6 CT; commit `da4fba60d`).
VV-1 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md`, Beste; O-185-17 CSV + Excel) r4b'ye commit `52568c068` ile yalnız 32.8 ve 32.9'da
işlendi; kalan yerler r4c'de (32.14).
r4b'nin yeni atıfları `origin/main` `600d5ec27` üzerinde açıldı: ortak `ListExport` yapı bloğu, AuthService ve Shipments dışa aktarma
uçları, MOD-0143 dışa aktarma maddeleri, Procurement etiket koruma testi, `diten-datatable.js` ve `dt-defaults.js` dışa aktarma kodu,
`LoadContextMiddleware.cs`, `LoadsController.cs`, `LoadPermissions.cs`, `ContractErrorCodes.cs`, SupplyChain `Api.csproj`, Auth
`UsersController.cs`.

| Yer | r4 | r4b |
|---|---|---|
| Künye | `revision` r4 başta; `status_note` r4 cümlesiyle biter | `revision`'ın başına r4b özeti; `status_note`'a r4b cümlesi; `status` ve `approval_status` değişmez (S-49) |
| §7 DL-3 sözleşme satırı | P-5 dört parça; r4 önerisi 3.9.0; O-185-13 kapısı | P-5'e `exportLoads`; karar 3.9.0, küçük sürüm (TT-4, TT-5); O-185-13 kapısı kalktı; iki Gateway rotası |
| §32 giriş | r3 ve r4 paragrafları | r4b paragrafı eklendi; başlık değişmedi |
| 32.0 | SS satırları; onay r4 baytlarına | TT-1…TT-6 satırları; kapanan sorular cümlesi; onay r4b baytlarına |
| 32.1 | dışa aktarma kapsam dışı; tek Gateway rotası | dışa aktarma kapsamda (yeni satır), sınırları kapsam dışında; ikinci Gateway rotası; 5 dakika pay notu |
| 32.2 | LU-1…LU-24 | LU-3, LU-6, LU-22 (TT-1); LU-5 (üç dışa aktarma kodu notu); LU-14, LU-15, LU-21, LU-23 (TT-2); LU-19 (TT-3) güncellendi; yeni LU-25 (servis ve sözleşme), LU-26 (Web adaptörü, ekran, koruma testi) |
| 32.3 | `occurredAt` "tolerans O-185-13" | 5 dakika pay; yeni `format`, `columns`, dışa aktarmada `page` / `pageSize` satırları |
| 32.4 | T-1…T-7; P-5 öneri; O-185-13 kapısı | T-1, T-3, T-7 güncellendi; yeni T-8 (`/loads/export`); hata kodu paragrafına üç ortak kod; P-5 = 3.9.0 ve sınıf "karar: TT-4 / TT-5"; sıra yazıldı; tek commit LU-25'i kapsar; O-185-13 kapısı kalktı |
| 32.5 | LUC-1…LUC-24 | LUC-7 (S-LUC-7f), LUC-11, LUC-12, LUC-13, LUC-14 (+4:59 / +5:00 / +5:01; S-LUC-14d…f), LUC-22, LUC-23 güncellendi; yeni LUC-25, LUC-26 |
| 32.6 | r4 dosyaları | r4b dosya paragrafı: `LoadExportColumns.cs`, `LoadExport` resx'leri, csproj satırı, `ContractErrorCodes.cs`, `LoadExportTests.cs`, Web dosyaları, yeni etiket koruma testi; değiştirilmeyen ortak dosyalar |
| 32.7 | okumalar denetlenmez | `exportLoads` de denetim satırı yazmaz |
| 32.8 | P-5 ve O-185-13 açık kapı; r4 onayı | P-5 sınıf ve numara kapısı kapandı (TT-4, TT-5), yama kapısı ayrı; r4b inceleme ve onayı; iki rota; RT yeri TT-6 |
| 32.9 | O-185-4, -5, -13…-16 açık | O-185-4, -5, -13, -14, -16 kapandı; O-185-15 açık (Ali); yeni O-185-17 kapandı (VV-1: CSV + Excel) |
| 32.11 | dört anahtar | beş anahtar (`auth.users.lookup`, TT-3); TT-6 atfı; Kısıt 1'e `auth.users.lookup` notu; LUC-RT1 ve LUC-RT2 r4b ekleri |
| 32.13 | — | yeni |
| Teslim dilimleri | DL-3 adı r4; r4 onay notu önerisi | DL-3 adına r4b; r4b paragrafı ve r4b onay notu önerisi |

r4b'de değişmeyen: §1–§6, §8–§30, **§31'in tamamı** (bayt bayt), §32 başlığı, 32.10 (r3 günlüğü), 32.12 (r4 günlüğü) ve dilim tablosundaki
DL-1 ve DL-2 satırları ve notu. Eklenen ya da değişen her cümle "r4b" ya da "TT-n" atfı taşır; r4 cümleleri yalnız TT kararının
doğrudan değiştirdiği yerde (tolerans, öneri → karar, açık → kapandı) değişti.

**Ölçülmeyenler (r4b).** Build, test ve sabotaj koşulmadı (paket işi). 50 000 ve 50 001 satırlık fikstürün test süresi ölçülmedi.
Bir kiracının gerçek yük sayısı ölçülmedi (sınır ortak değerdir, yeni değer değildir). `ListExport` başvurusunun SupplyChain servisine
getirdiği paket bağımlılıklarının (XLSX yazıcısı) derlemeye ve dağıtıma etkisi ölçülmedi. `ProxyAsync`'in metin okumasında BOM'un düştüğü
koşularak ölçülmedi (S-LUC-26a **[Çıkarım]**). `auth.users.lookup`'ı bildiren modül kodu ölçülmedi. Dış tüketici envanteri ölçülmedi.

### 32.14 Revizyon r4c — değişiklik günlüğü ve bulgu kapanışı

r4b'nin LF sha256'sı `c9da85ddbf0b53dea4b8f9dd5cf64cdc5753f0d6cde3d99bd8d1c4de38023d74` (ilk r4b `f5a8057bf` + VV-1 `52568c068`). Kaynaklar:
inceleme `docs/records/reviews/MOD-0185/2026-12-04-c9da85dd.md` (KOŞULLU; 0 ENGEL, F-1…F-2 ÖNEMLİ, F-3…F-8 DÜŞÜK), karar
`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-05.md` (VV-1) ve F-7 için CT kararı (koordinatör, 2026-12-04). Satır numaraları
`origin/main` `e00c3f903` üzerinde yeniden açıldı (`600d5ec27` ile atıf yapılan yollarda fark yok).

**Bulgu kapanışı.**

| Bulgu | Ölçüm | Kapatan |
|---|---|---|
| F-1 ÖNEMLİ — XLSX yolunun kabul ölçütü yok | VV-1 Excel'i kapsama aldı; LUC-25 ve LUC-26 yalnız CSV ölçüyordu | LU-25 XLSX cümlesi; LUC-25 XLSX satırı (ClosedXML geri okuma, sayı ve sıra CSV ile aynı, `=HYPERLINK` metin, 50 000 / 413, içerik türü, ad) + S-LUC-25h, S-LUC-25i; LUC-26 XLSX satırı + S-LUC-26f |
| F-2 ÖNEMLİ — yeni okumalarda izin kapısı sabotajı yok | `LoadContextMiddleware.cs:44`: öznitelik yoksa kapılar atlanır | S-LUC-15c, S-LUC-25g (öznitelik kaldırma), S-LUC-26e (adaptör izin kontrolü kaldırma); her biri 403 satırını kırmızıya çevirir |
| F-3 DÜŞÜK — VV-1 yalnız 32.8 ve 32.9'da | — | künye `revision` ve `status_note`; 32.0 VV-1 satırı ve TT-2 notu; LU-25; 32.3; T-8; 32.8 ayrı işaretli biçim maddesi; 32.13 kaynakları; r4c onay notu önerisi "sunucu taraflı dışa aktarma (CSV + Excel, VV-1)" |
| F-4 DÜŞÜK — hata gövdesi sapması adsız | `frontend-datatable-template.md:124` | LU-25: bilinen sapma; gerekçe annex `:111`, fabrika duruma göre dallanır (`diten-datatable.js:1274-1289`) |
| F-5 DÜŞÜK — satır numaraları | `queryLoads` parametreleri `:516-540`, yanıtlar `:541-709`, `LoadListResponse` `:3577-3583`, `transitionLoad` 400 `:1242-1264`; annex R185-C04 `:195` "No new route is introduced" | LU-20, 32.4 "Hata kodu", T-2, T-5, T-6 düzeltildi; T-3'e `:195`. 32.12 (r4 günlüğü) değiştirilmedi: oradaki `:516-536` ve `:3577-3582` bu satırla düzeltilmiş sayılır |
| F-6 DÜŞÜK — semver benzetmesi ve tüketici onayı | annex `:192-196` | 32.4 "Semver sınıfı": gerekçe üretim istemcisi olmamasına dayanır, 3.6.0 yalnız biçim emsali; 32.8'e R185-C04 "dış tüketici yok" beyanı maddesi. TT-4 değişmez |
| F-7 DÜŞÜK — sayfasız arama cevabı tanımsız | — | CT kararı: eski biçim, `total` süzme sonrası, `filteredTotal` yok; LU-20; LUC-20 satırı + S-LUC-20b; 32.0 satırı |
| F-8 DÜŞÜK — kayıtlar `origin/main`'de yok | `pack_readiness` R3 | 32.8: `ct-owner-decisions-2026-12-04-05.md` ve `2026-12-04-c9da85dd.md` adıyla; r4c onay satırıyla aynı docs PR'ı. Paket değişikliği dışında PR işi |

**Değişiklik günlüğü (r4b → r4c).**

| Yer | r4b | r4c |
|---|---|---|
| Künye | `revision` r4b başta | `revision`'ın başına r4c özeti; `status_note`'a r4c cümlesi; `status` ve `approval_status` değişmez (S-49) |
| §32 giriş | r3, r4, r4b paragrafları | r4c paragrafı |
| 32.0 | TT satırları; onay r4b baytlarına | VV-1 ve F-7 satırları; TT-2'ye VV-1 notu; açık soru cümlesi; onay r4c baytlarına |
| 32.2 | LU-20, LU-25 | LU-20 (F-5, F-7); LU-25 (VV-1 XLSX, F-4) |
| 32.3 | `format` (O-185-17) | `format` (VV-1) |
| 32.4 | eski satır numaraları; 3.6.0 "aynısı" | F-5 satır numaraları; T-3'e `:195`; T-8 XLSX içerik türü; semver gerekçesi F-6 |
| 32.5 | LUC-15, LUC-20, LUC-25, LUC-26 | XLSX satırları; S-LUC-15c, S-LUC-20b, S-LUC-25g…i, S-LUC-26e…f; LUC-20 F-7 satırı |
| 32.8 | r4b inceleme kapısı; biçim kararı yama maddesinde | r4b incelemesi işaretli; r4c dar bakış ve onay; ayrı biçim maddesi (VV-1); R185-C04 maddesi; kayıtlar adıyla |
| 32.13 | TT kaynakları | VV-1 kaynak cümlesi |
| 32.14 | — | yeni |
| Teslim dilimleri | r4b onay notu önerisi | r4c paragrafı ve onay notu önerisi |

r4c'de değişmeyen: §1–§30, **§31'in tamamı** (bayt bayt), §32 başlığı, 32.1, 32.6, 32.7, 32.9, 32.10, 32.11, 32.12 ve dilim tablosunun
satırları. Yeni kod izni, yeni izin anahtarı, yeni yol ya da yeni hata kodu yok.

**Ölçülmeyenler (r4c).** Build, test ve sabotaj koşulmadı (paket işi). ClosedXML'in SupplyChain servisine bağımlılık etkisi ve XLSX'te
`ar` için sağdan sola sayfa yönü ölçülmedi (paket sağdan sola iddia etmez). 50 000 / 50 001 fikstürünün XLSX süresi ölçülmedi. Dış
tüketici envanteri ölçülmedi (32.8 maddesi bunu CT kaydına bağlar).

### 32.15 Revizyon r4d — değişiklik günlüğü

r4c'nin LF sha256'sı `a976e3eb42786c7daa510d458749d5d20d579ecbb375d0a4c65025071631111a` (commit `1bcdee53f`). Kaynaklar: kararlar
`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md` YY-1…YY-3, YY-6, YY-7 (commit'ler `13d97e078`, `2e04df288`, `a8f8494ff`) ve r4c dar bakışı
`docs/records/reviews/MOD-0185/2026-12-04-a976e3eb.md` (UYGUN; F-1, F-2 DÜŞÜK). Yeni atıflar `origin/main` `e00c3f903` üzerinde açıldı: Auth
`TokenService.cs:36-38`, `ServiceIdentityTokenIssuer.cs:47-52`, SupplyChain `Program.cs:64`, `SupplyChainCentralAuditScope.cs:28-43`,
`LoadRepository.cs:70`, `LoadContextMiddleware.cs:88`, `LoadAuditEntry.cs:2`.

**Bulgu kapanışı (r4c dar bakışı).**

| Bulgu | Kapatan |
|---|---|
| F-1 DÜŞÜK — F-7 kuralı T-5 ve T-3'te yok | T-5 (`queryLoads` açıklaması, `LoadListResponse.total`, iki örnek) ve T-3 (Q satırları) iki anlamı açıkça yazar (YY-6) |
| F-2 DÜŞÜK — F-7'nin karar kaydı yok | 32.0 F-7 satırı `ct-owner-decisions-2026-12-04-08.md` YY-6'ya bağlandı |

**Değişiklik günlüğü (r4c → r4d).**

| Yer | r4c | r4d |
|---|---|---|
| Künye | `revision` r4c başta | `revision`'ın başına r4d özeti; `status_note`'a r4d cümlesi; `status` ve `approval_status` değişmez (S-49) |
| §32 giriş | r3…r4c paragrafları | r4d paragrafı |
| 32.0 | TT-3 geçerli; F-7 karar kaydısız | TT-3'e "YY-2 ile geçersiz"; F-7 YY-6'ya bağlı; YY-1, YY-2, YY-3, YY-6, YY-7 satırları; açık soru cümlesi; onay r4d baytlarına |
| 32.1 | RT satırı "onaydan önce Auth dosyası yok" | onaydan sonra da Auth dosyası bu paketin değil (YY-1) |
| 32.2 | LU-10, LU-16…LU-19 | LU-10 (YY-1, YY-2, YY-7); LU-16 ve LU-17 `actorDisplayName`; LU-18 ad anlık kopyası, kaynak ve kişisel veri; LU-19 Auth çağrısı ve `actorLabel` düştü |
| 32.4 | T-3, T-5, T-6 | T-3 `:150`'ye `actorDisplayName` ve Q `total` anlamları; T-5 iki anlam ve örnekler; T-6 `LoadHistoryEntry.actorDisplayName` |
| 32.5 | LUC-12, LUC-15…LUC-18 | LUC-12 ad görünür, Auth çağrısı yok; LUC-15 sekiz alan; LUC-16 ad satırları + S-LUC-16b…d; LUC-17 bayt eşit, Auth çağrısı yok, S-LUC-17a yeniden; LUC-18 ad / kısa kimlik + S-LUC-18c |
| 32.6 | Web etiket yardımcısı notu | r4d dosya paragrafı (servis dosyaları; Web yardımcısı yok) |
| 32.7 | — | `loads_audit`'e `ActorDisplayName` |
| 32.8 | r4c onayı; RT Ali'nin onayını bekler | r4c dar bakışı işaretli; r4d dar bakış ve onay; kayıtlar adıyla; XMC-001 onayı işaretli; RT Auth paketinde, sıra YY-7 |
| 32.9 | O-185-15 açık (Ali) | O-185-15 kapandı (YY-1, YY-7); O-185-16'ya YY-2 notu; açık sahip sorusu yok |
| 32.11 | beş anahtar; Kısıt 1…3; LUC-RT1 / RT2 bu paketin kabulü | `LoadPlanner`, üç anahtar; Auth paketi ve sıra; kısıtların durumu; LUC-RT1 / RT2 yalnız devredilen beklenti, bu pakette kabul ve sabotaj yok |
| 32.15 | — | yeni |
| Teslim dilimleri | r4c onay notu önerisi | r4d paragrafı ve onay notu önerisi; dilim tablosu satırları değişmez |

r4d'de değişmeyen: §1–§30, **§31'in tamamı** (bayt bayt), §32 başlığı, 32.3, 32.10, 32.12, 32.13, 32.14 ve dilim tablosunun satırları.
LUC-19 (sayfalı liste servisi) bu revizyonda değişmedi: geçmişteki ad kabulü LUC-15…LUC-18'dedir.

**Ölçülmeyenler (r4d).** Build, test ve sabotaj koşulmadı (paket işi). Platform yöneticisi token'ının (`actor_type` `platform_admin`) Loads'a
erişip erişmediği ve hangi ad claim'lerini taşıdığı ölçülmedi; ad yoksa `null` yazılır. Ad uzunluğu için sınır ölçülmedi (Auth'taki kullanıcı
adı alanlarının sınırına bağlıdır). Auth kulesinin şablon paketi ve sırası bu paketin ölçümü değildir. Dış tüketici envanteri ölçülmedi.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | yük planı çekirdeği ve ekranı (önceki sürümlerde kabul edildi) | Owned Objects, Entity Fields, Effective bounded Phase1.5 / ready-for-dev release — 2026-09-18, Tenant UI scope — MVP6-LOADS-UI-SCOPE-PREP-01 (approved 2026-10-04) | önceki sürümde | plan kimliği yok | plan satırı yok |
| DL-2 | yük korelasyon kökü servisin (C yolu, r1; r2: MOD-0187 DL-2 iş paketinin ikinci bölümü, tek PR) | Correlation root behind the Gateway (r1), Rules, Contract versions needed, Acceptance and sabotage, Owned files (DL-2) | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | yük planı durum geçişi ekranı — liste satır eylemi, iptalde onay ve zorunlu not (r3, D-15 / K-043; DL-2'den sonra); r4: durum geçmişi ve iptal notları, gelecek tarih yasağı, sunucu taraflı sayfalı liste, alt madde RT (modül rol şablonu, ayrı kapı); r4b: sunucu taraflı dışa aktarma (TT-2), 5 dakika pay (TT-1), P-5 = 3.9.0 (TT-5) | Yük planı durum geçişi ekranı; durum kaydı görünümü ve sayfalı liste — DL-3 (r3 ve r4), Kurallar, Validation Rules (DL-3 formu ve r4 sorguları), Sözleşme etkisi ve sürüm zinciri, Kabul ve sabotaj (DL-3), Sahip olunan dosyalar (DL-3), Audited Events (AUD-001), Giriş kapıları (DL-3), Modül rol şablonu — alt madde RT (r4) | E4 | plan kimliği yok | plan satırı yok |

DL-1 names the work accepted before r1 (§28, §30); it is not re-opened. DL-2 (r1, r2) covers LC-1…LC-11 and re-measures the §16
correlation item. It is the second part of the MOD-0187 DL-2 work package: one PR carries both modules, the single SHIPMENT-BUNDLE 3.8.0
patch and both `ContractErrorCodes.cs` removals (31.2). It starts after MOD-0186 DL-6 and merges only when 3.5.1, 3.6.0 and 3.7.0 are on
its line. Under this pack it changes no Shipment, Returns or Claims source. Until DL-2 ships, every Loads transition and every replay
(including the form's create retry) behind the Gateway answers 409 (inference from code, §31). Plan columns: the MVP-6 plan
(`mvp6-development-plan-v10.3.md`, rows D7 and MOD-0185) gives no capability id. CT-APR-01 note for r2: "only DL-2; one PR with MOD-0187
DL-2"; evidence level is a proposal.

DL-3 (r3) LU-1…LU-15 ve LUC-1…LUC-13'ü kapsar; ROOT-UI-01'i kapatır (§30.5). DL-1'in ekranına dayanır ve DL-2'den sonra gelir: kodu DL-2
PR'ı (3.8.0) DL-3'ün birleşeceği hatta olmadan başlamaz; kendi sözleşme sürümü (P-5, 3.8.0'dan sonraki ilk küçük sürüm, numara CT kararı)
servis değişikliğiyle aynı commit'te uygulanır (§32.4). Yeni plan MVP'si ya da yeni yetenek kimliği getirmez; kaynak düzeltme planı
satırıdır (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:54`, D-15 = K-043), MVP-6 planı yetenek kimliği vermez,
bu yüzden takip paketi değil aynı pakette yeni dilim ve yeni onaydır (Bölüm 16 "Plan hizalaması"). Geliştiren merkezdir (NN-5).
CT-APR-01 notu için öneri: "DL-3 (r3) — D-15 geçiş ekranı; DL-2 PR'ından sonra; P-5 sözleşme sürümüyle".

r4: DL-3 artık LU-1…LU-24 ve LUC-1…LUC-24'ü kapsar; SS-1 (geçmiş), SS-2 (gelecek tarih), SS-6 (UI VER) ve SS-7 (sayfalı liste) aynı
dilimdedir, çünkü hepsi aynı ekranın ve aynı P-5 sürümünün parçasıdır ve yeni plan MVP'si ya da yetenek kimliği getirmez. Alt madde RT
(32.11, LUC-RT1…LUC-RT2) DL-3'ün içindedir ama ayrı kapılıdır: DL-3 iş notu onu kapsamaz, DL-3 kabulü onu beklemez, kodu yalnız Ali'nin
yazılı XMC-001 onayından sonra ayrı bir iş notuyla yazılır. Yukarıdaki r2 ve r3 onay notu önerileri r4 ile geçerliliğini yitirir (SS-5).
**CT-APR-01 notu için öneri (r4):** "MOD-0185 r4 — tek satır, DL-2 + DL-3: DL-2 r2 kuralları ve kabul ölçütleri değişmeden (MOD-0187 DL-2
ile tek PR, SHIPMENT-BUNDLE 3.8.0); DL-3 r4 (geçiş, iptal notu, geçmiş, gelecek tarih yasağı, sayfalı liste; P-5 = CT kararı, öneri
3.9.0); alt madde RT yalnız Ali'nin XMC-001 onayından sonra; r2 satırı approvals.tsv:121 (02ac2e24) bırakıldı".

r4b: DL-3 artık LU-1…LU-26 ve LUC-1…LUC-26'yı kapsar. Dışa aktarma (TT-2) aynı ekranın, aynı listenin ve aynı P-5 sürümünün parçasıdır
ve yeni plan MVP'si ya da yetenek kimliği getirmez; bu yüzden takip paketi değil aynı dilimdir. Alt madde RT'nin yeri TT-6 ile teyitlidir
(DL-3 içinde ayrı kapılı; LUC-RT1…LUC-RT2). r4 onaylanmadı; yukarıdaki r4 onay notu önerisi r4b ile geçerliliğini yitirir.
**CT-APR-01 notu için öneri (r4b):** "MOD-0185 r4b — tek satır, DL-2 + DL-3: DL-2 r2 kuralları ve kabul ölçütleri değişmeden (MOD-0187
DL-2 ile tek PR, SHIPMENT-BUNDLE 3.8.0); DL-3 r4b (geçiş, iptal notu, geçmiş, 5 dakika paylı gelecek tarih yasağı, sayfalı liste, sunucu
taraflı dışa aktarma; P-5 = SHIPMENT-BUNDLE 3.9.0, küçük sürüm, TT-4 / TT-5); alt madde RT yalnız Ali'nin XMC-001 onayından sonra; r2
satırı approvals.tsv:121 (02ac2e24) bırakıldı".

r4c: kapsam r4b ile aynıdır (LU-1…LU-26, LUC-1…LUC-26; RT ayrı kapılı); r4b incelemesinin F-1…F-8'i kapandı (32.14). r4b onaylanmadı;
yukarıdaki r4b onay notu önerisi r4c ile geçerliliğini yitirir. **CT-APR-01 notu için öneri (r4c):** "MOD-0185 r4c — tek satır, DL-2 +
DL-3: DL-2 r2 kuralları ve kabul ölçütleri değişmeden (MOD-0187 DL-2 ile tek PR, SHIPMENT-BUNDLE 3.8.0); DL-3 r4c (geçiş, iptal notu,
geçmiş, 5 dakika paylı gelecek tarih yasağı, sayfalı liste, sunucu taraflı dışa aktarma (CSV + Excel, VV-1); P-5 = SHIPMENT-BUNDLE 3.9.0,
küçük sürüm, TT-4 / TT-5); alt madde RT yalnız Ali'nin XMC-001 onayından sonra; r2 satırı approvals.tsv:121 (02ac2e24) bırakıldı".

r4d: kapsam r4c ile aynıdır (LU-1…LU-26, LUC-1…LUC-26); alt madde RT'nin şablonu Auth kulesinin paketindedir ve bu pakette kabul ve
sabotaj satırı yoktur (32.11; LUC-RT1 ve LUC-RT2 yalnız devredilen beklenti). r4c onaylanmadı; yukarıdaki r4c onay notu önerisi r4d ile
geçerliliğini yitirir. **CT-APR-01 notu için öneri (r4d):** "MOD-0185 r4d — tek satır, DL-2 + DL-3: DL-2 r2 kuralları ve kabul ölçütleri
değişmeden (MOD-0187 DL-2 ile tek PR, SHIPMENT-BUNDLE 3.8.0); DL-3 r4d (geçiş, iptal notu, geçmiş ve kayıt anındaki kişi adı, 5 dakika
paylı gelecek tarih yasağı, sayfalı liste, sunucu taraflı dışa aktarma (CSV + Excel, VV-1); P-5 = SHIPMENT-BUNDLE 3.9.0, küçük sürüm,
TT-4 / TT-5); alt madde RT (LoadPlanner) Auth kulesinin paketinde, Ali'nin onayıyla (YY-1, YY-7); r2 satırı approvals.tsv:121 (02ac2e24)
bırakıldı".
