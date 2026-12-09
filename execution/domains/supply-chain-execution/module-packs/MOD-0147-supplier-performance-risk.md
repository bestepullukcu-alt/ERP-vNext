---
id: MOD-0147
name: Supplier Performance & Risk
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: slim
data_mode: server
screens:
  - module: SupplierScorecards
    data_mode: server
  - module: SupplierEvaluations
    data_mode: server
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "D-17e (2026-12-04) — bağımsız inceleme docs/records/reviews/MOD-0147/2026-12-04-fd8d4546.md (D-17d, KOŞULLU) F-1…F-9 kapatıldı; kararlar ZZ-1, ZZ-4, ZZ-5 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-09.md): dışa aktarma sınırı ortak 50 000 (413 EXPORT_TOO_LARGE), ortak ListExportWriter (CSV formül etkisizleştirme, XLSX metin hücre), format ve columns MOD-0185 LU-25 gibi, formül önekli tedarikçi adı kabul ve sabotajı; MOD-0140 imleç düzeltmesi yalnız canlıya çıkış kapısı (giriş kapılarından çıktı), kusur ve kapanma ölçütü yazıldı, KA-12 imleç sabotajı; SupplierEvaluator kümesi ZZ-5; F-3, F-5, F-6, F-7, F-9 metin düzeltmeleri; F-8 docs PR'ında; açık yalnız O-147-10; günlük §22.18. Önceki: D-17d (2026-12-04) — kararlar YY-2, YY-4, YY-7 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md) §22.14 RT'ye işlendi: rol kodu SupplierEvaluator, görünen ad Tedarikçi değerlendirme; şablon yalnız modülün kendi üç anahtarı (supplychain.supplier-performance.read, .evaluate, .publish), .risk-manage yok; mdm.legal-entities.read ve procurement.suppliers.read elle atanır; Ali iki şablonu onayladı (YY-7), Auth kulesi sırası LoadPlanner sonra SupplierEvaluator; RT'nin tek kapısı anahtarların MOD-0147 manifestinde tanımlanması (DL-3; origin/main eb70f11eb'de yok); açık yalnız O-147-10; günlük §22.17. Önceki: D-17c (2026-12-04) — kararlar XX-1 ve XX-2 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-07.md) işlendi: şirket okuma izni olmayan okuyucu tek açıklama görür, liste gösterilmez (§0.5 3b değişmez; WW-5 'liste çalışır' düştü); sözleşme halefi 1.1.0, küçük sürüm gerekçeli istisna, 422 SUBMITTED_AT_IN_FUTURE kalır; O-147-16 ve O-147-17 kapandı; açık yalnız O-147-10; günlük §22.16. Önceki: D-17b (2026-12-04) — sahip kararları WW-1…WW-12 (docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-06.md) işlendi: O-147-1…O-147-9 ve O-147-11…O-147-15 kapandı; iki listede sunucu tarafı CSV + Excel dışa aktarma; submittedAt gelecek yasak, 5 dakika pay (ekran + servis, 422 SUBMITTED_AT_IN_FUTURE, sınır testleri +4:59 / +5:00 kabul, +5:01 ret); DL-4 giriş kapısı MOD-0140 listSuppliers imleç düzeltmesi; modül rol şablonu ayrı kapılı alt madde RT (§22.14); sözleşme halefi önerisi 1.1.0, küçük sürüm gerekçeli istisna (CT önerisi, karar kaydı bekler); açık: O-147-10, O-147-16, O-147-17; günlük §22.15. Önceki: D-17 (2026-12-04) — tedarikçi karnesi ekranı (K-168, K-169, K-170), §22 yeni: DL-3 etkinleştirme (manifest sağlayıcısı sayfasız ve üç izinle, KnownWithoutProvider girdisi silinir, rol ekranı satır adı 7 dilde, Gateway rotası ayrı integration-agent iş paketiyle) ve DL-4 ekran (Karneler ve Değerlendirmeler listeleri sunucu tarafı sayfalı, iki detay, yeni değerlendirme paneli, gönderme penceresi, sunucu tarafı dışa aktarma, 7 dil); sözleşme eki E-1…E-9, sürüm TBD; sahip kararları MM-1, NN-6…NN-9, OO-1…OO-13 (BRIEF Q-1…Q-13); sahiplik merkezde (Beste); açık sorular O-147-1…O-147-15; DL-1 ve DL-2 kuralları ve kabul ölçütleri değişmedi; günlük §22.13."
status_note: "ready-for-dev by the then module owner (Natig, 2026-10-27, CT card S-49: the CT-APR-01 row is written on the ready-for-dev version); the §0.0 code and enabling gates still bind; v1 scope revision 2026-10-22, D2 eligibility and RCS-001 added 2026-10-26, start-on-mock 2026-10-26 (§0.0): v1 = supplier performance scorecard with evaluator-entered metric values, risk part after MOD-0216 TPRM. No runtime code authority until this revision has CT-APR-02 and CT-APR-01 and the §0.0 code conditions (start-on-mock: CT-APR-01 row, PR #198, frozen SUPPLIER 1.3.0, replay receipt amendment — decided §0.5, permission/composition single writer — decided D2) are met; enabling for users waits for the §0.0 enabling gates. Placement CONCURRED (DC-01, 2026-10-18). SUPPLIER-BASE frozen (supplier.openapi.yaml v1.2.0, 780f8368a). D-17 (2026-12-04): module owner is the centre (Beste, MM-1, 2026-12-03); that earlier ready-for-dev and its approval row stay valid for the earlier bytes; §22 adds DL-3 (enabling) and DL-4 (scorecard screens); approval_status pending until this version has its CT-APR-02 review and its own CT-APR-01 row (writer bestepullukcu-alt, approver Ali / GMG-ERP, NN-9)."
owner: supply-chain-execution / control-tower
branch: feature/sce/mod-0147-supplier-performance-risk
started: 2026-09-15
target: 2026-12-31
form_field_count: 7
---

# MOD-0147 — Supplier Performance & Risk

> **Identity gate:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0147 --name "Supplier Performance & Risk"`
> returned `OK` on 2026-09-15 against Blueprint 8.1 and again on 2026-10-19 against Blueprint 8.8 and the module ID
> registry.
>
> **ready-for-dev (module owner, 2026-10-27):** runtime code only under §0.0 (start-on-mock conditions (1)–(5)); no
> enabling change (manifest provider, permission definition, Gateway route) before the §0.0 enabling gates.
>
> **Placement (CONCURRED, DC-01 2026-10-18):** MOD-0147 is a Blueprint Procurement Suite (P2P) module placed in
> `supply-chain-execution` / `Diten.SupplyChainService` for delivery (`docs/records/decisions/2026-10/mvp6-supplier-dc01-approved-01.md`). MOD-0140 remains the Supplier
> master owner (domain `procurement`). Placement grants no runtime, contract, gateway or permission ownership.
>
> **D-17 (2026-12-04):** module ownership moved to the centre (Beste, MM-1). §22 adds the supplier scorecard screen as
> DL-3 (enabling) and DL-4 (screens) and is the authority for those slices; DL-1 and DL-2 are unchanged. No code
> authority until this version's CT-APR-01 row and the §22.10 gates.

## 0.0 v1 scope — performance scorecard now and risk after TPRM

Owner decision 2026-10-22; ready-for-dev 2026-10-27.

> `docs/records/decisions/2026-10/mvp6-mod0147-v1-scorecard-split-owner-decision-2026-10-22.md` (Natig). **ready-for-dev;
> CT-APR-01 row pending** (high risk: first product code). Where this section and an older
> line below disagree about v1, this section wins.

| Area | v1 (now) | Later |
|---|---|---|
| Operations | `createSupplierEvaluation`, `submitSupplierEvaluation`, `GET /evaluations[/{id}]`, `GET /scorecards[/{id}]` | risk operations (`POST /risks`, `POST /risks/{id}/status`, `GET /risks`) — after MOD-0216 TPRM, reading TPRM's result |
| Objects | `SupplierEvaluation`, `EvaluationMetricResult`, `SupplierScorecard` | `SupplierRisk` |
| Metric policy (DC-04) | pack-held revision `supplier-score-policy/1` = §0.4 set | Metric Registry (MOD-0004) when it exists |
| Metric values | **entered by the evaluator** per metric (frozen v1 contract shape); server enforces codes, weights, ranges, 3-of-4 rule | **v1.1:** computed from Procurement facts (read contracts MOD-0141/0142/0143 + QC source; XMC-001); 5-receipt-line minimum applies from v1.1 |
| Supplier (DC-02) | tenant-wide supplier from MOD-0140 1.3.0; eligibility per **DC-02 D2** (below) | — |
| Permissions | `create` → `.evaluate`; `submit` → `.publish`; the four GETs → `.read`; one person may hold both `.evaluate` and `.publish` (no separation of duty in v1 — Natig, 2026-10-22) | `.risk-manage` |
| Audit (§21) | path b, `supplychain-merkezi-iletim` (central forwarder) — **valid: PR #198 merged 2026-10-23**, trail in the ledger on `main` | risk commands with the risk part |
| UI | none in v1 (backend first, as §9); a scorecard screen is a later revision with 7-language scope | **D-17:** scorecard and evaluation screens — §22 (DL-3 enabling, DL-4 screens) |

**Start on mock (Natig, 2026-10-26):** DL-1 code may be **written, tested and merged** once (1) this revision's CT-APR-01 row
is on `main`, (2) the PR #198 audit path is on `main`, (3) the SUPPLIER **1.3.0 contract is frozen on `main`** (MOD-0140
Revision 2 DL-1), (4) the replay receipt amendment (Phase 1.5, §0 table) and (5) the permission/composition single writer
(§14) are decided — DL-1's create is an idempotent command registered in `Program.cs`, so it is not written without them
(review F-2). **(2) is met:** PR #198 is merged (2026-10-23) and `tests/architecture/audit-ledger/Diten.SupplyChainService.md`
on `main` carries the `supplychain-merkezi-iletim` trail (b, marker). **(4) is decided** by §0.5 (Natig, 2026-10-28). **(5) is
decided** by owner decision D2 of 2026-10-26 — the MVP-6 CT is the single writer of `supplychain.supplier-performance.*` and the
SupplyChain composition (`docs/records/decisions/2026-10/mvp6-owner-decisions-2026-10-26.md`, PR #241 @ `1c626e696`; it counts
for the CT-APR-01 row only once that record is on `main`). D2 names the writer; the timing stays as this pack says: DL-1
declares the keys with a `KnownWithoutProvider` entry for the CI guard, and the provider, the permission definitions and the
Gateway route come in the enabling change below. (1) and (3) remain. Tests use the frozen contract's **declared** answers plus **hand-written stubs** for every undeclared case of
T-0147-V1-ELIG-01: a route 404 with a ProblemDetails body without `code`, a 404 without a body, a malformed or mismatched 200,
Procurement 401 / 403 / 5xx / timeout (review F-3). It is safe to merge before MOD-0140 DL-3: until the endpoint exists
Procurement answers a route 404, which §0.0 maps to 503 `SUPPLIER_BASE_UNAVAILABLE` — create fails closed, nothing is written.

**Nothing is switched on by the merge (review F-1).** Until the enabling gates below close, a DL-1 merge **adds no
`/api/supplier-performance` route to `ocelot.json` and registers no `supplychain.supplier-performance.*` permission in the
catalog** — DL-1 registers no `IModuleManifestProvider` for MOD-0147 in `Program.cs` and the module code is not added to
`AdminModules`, so neither `FullCatalogPermissionGrantService` (SuperAdmin) nor `DefaultRolePermissionTemplate` (Viewer
`read`) can grant it (the Q358 lesson). Tests put the permissions into their tokens directly. **CI guard (review F-1):**
`EnforcedPermissionDeclarationGuardTests.Every_enforced_key_is_declared_by_its_module_provider` (runs in `supplychain-tests`)
requires every enforced key to be declared; DL-1 meets it with a **`KnownWithoutProvider` entry** for area
`supplier-performance` (ModuleCode of MOD-0147, reason "provider ships with the enabling change") — the path S&OP and
Capacity used until 2026-10-18 — and not with a provider class, which would be one `AddSingleton` away from switching the
permissions on. The **enabling change** removes that entry and adds the provider, its `AddSingleton`, the permission
definitions and the Gateway route, after the gates below.

**Still gates for enabling v1 (the enabling change: manifest provider, permission definition, Gateway route):** DC-02 — MOD-0140 1.3.0 contract **frozen on `main`**
(MOD-0140 Revision 2 DL-1) **and the eligibility endpoint implemented on `main`** (MOD-0140 DL-3; until then the endpoint answers a route 404 — MOD-0140 §2, the 1.3.0 "Sunum" bullet, `MOD-0140-supplier-onboarding.md@7f937c812:38`),
proven by a live run through the Gateway that shows a real 200, a real 404 `UNKNOWN_SUPPLIER` and a real permission refusal
(403) for `GET /api/suppliers/{supplierId}/eligibility` (Natig P2, 2026-10-26) — a frozen contract alone is not enough; PR #198 on
`main` (audit path b — met, PR #198 merged 2026-10-23), this revision's CT-APR-02 + CT-APR-01, **MOD-0140 DL-4 on `main`** (the MDM
lookup behind `LEGAL_ENTITY_LOOKUP_FORBIDDEN` goes live there), and the evaluating role's `mdm.legal-entities.read` (SupplyChain's
own company check and MOD-0140 S-2 path (a), until the service identities of BL-652 Option 2 / MOD-0140 DL-7).

**Supplier eligibility — DC-02 D2 (Natig 2026-10-23 Q1/Q2, 2026-10-26 Q3/Q4; Cihan's MOD-0140 Revision 2,
`origin/feature/mvp2/supplier-tenant-01` @ `7f937c812`, §3.1 `SupplierEligibility`):**

- **Request identity (Natig P1, review F-2):** v1 accepts only a canonical `SUP-` code or the tenant-wide master uuid as the
  request's `supplierId`; a legacy supplier code → 422 `BUSINESS_RULE_VIOLATION` with `details.code =
  SUPPLIER_CODE_NOT_CANONICAL`, no Procurement call (there is no live supplier data, so no legacy code is in use; a legacy code
  could not be matched against the answer).
- At create, the service reads `GET /api/suppliers/{supplierId}/eligibility` (SUPPLIER 1.3.0) through the Gateway with the
  caller's token and `X-Legal-Entity-Id` = the evaluation's validated LE (XMC-001, read only; no copy of Procurement data).
  The evaluating role needs `procurement.suppliers.eligibility.read` in addition to `.evaluate`, granted through Roles →
  Permissions (the BL-652 interim path), **and `mdm.legal-entities.read`**: MOD-0140 validates the LE header with MDM using
  the same caller token (MOD-0140 §7, C2). Without that permission MOD-0140 answers **403 `LEGAL_ENTITY_LOOKUP_FORBIDDEN`**
  (MOD-0140 Revision 5, `origin/feature/mvp2/supplier-tenant-02`, pack sha256 `b3259e40…`, PR #273; S-2 decided 2026-10-28; the MDM
  lookup — and so this 403 — is live only from MOD-0140 DL-4, which is an enabling gate here), which this pack answers as 403 `FORBIDDEN` like any Procurement 403; an MDM
  401 or an unreachable MDM is MOD-0140's 503, answered here as 503 `SUPPLIER_BASE_UNAVAILABLE`. **But SupplyChain checks the
  company first, with the same caller token** (§0.5 stage 3b, `MdmLegalEntityScopeValidator.cs:55-58`): a role without
  `mdm.legal-entities.read` is stopped there and answered **503 `DEPENDENCY_UNAVAILABLE`** (house rule: an MDM 403 is
  Unavailable, not NotReferenceable), before Procurement is called. So the evaluating role needs the permission for
  SupplyChain's own check until a SupplyChain → MDM service identity exists (BL-652 Option 2), independent of MOD-0140 DL-7;
  the Procurement 403 `LEGAL_ENTITY_LOOKUP_FORBIDDEN` row applies only when SupplyChain's check passed.
- **How the endpoint answers "no":** MOD-0140 answers **404 with body `code = UNKNOWN_SUPPLIER`** when the supplier is
  unknown, belongs to another tenant or has no relationship with the caller's company; on a 200 `relationshipExists` is
  always `true` (MOD-0140 §3.1). **Only that 404** maps to **404** (declared for create; the same answer as a supplier of
  another tenant or company, so nothing leaks), no draft. A 200 with `relationshipExists != true` is handled the same way
  (defensive). Every other 404 — `UNKNOWN_LEGAL_ENTITY` from MOD-0140's LE check (C2), a route 404 before MOD-0140 DL-3, a 404
  without a body or with another code — is a dependency failure → 503 `SUPPLIER_BASE_UNAVAILABLE` (review F-1).
- **Malformed or mismatched answer (AC-04):** a 200 that does not match the `SupplierEligibility` schema, has a null
  `status` or a null `supplierMasterId`, or **belongs to another supplier** — when the request names a `SUP-` code the
  answer's `supplierId` must equal it, when it names a master uuid the answer's `supplierMasterId` must equal it (Natig P1,
  review F-2) — and every other unexpected Procurement status (400, 401, …) → 503, no draft.
- Any relationship `status` (Active, OnHold, Blocked, Inactive) and any `onboardingStatus` **may be evaluated** (Q1, Q2): a
  block stops new purchasing (`eligibleForTransactions`), not the record of past performance. `eligibleForTransactions` is
  not used by MOD-0147.
- The evaluation stores the **canonical** `supplierId` returned by the answer (a master uuid in the request is resolved to
  it), so one supplier never gets two evaluation series: the "one active evaluation per Tenant + LE + supplier +
  period" key uses the canonical code; the idempotency fingerprint covers the request as sent (a replay is the same request);
  the `supplierId` filter of `listSupplierEvaluations` / `listSupplierScorecards` matches the stored canonical code exactly
  (a legacy code in the filter finds nothing and is not resolved — no Procurement call on reads).
- Procurement unreachable / 5xx / timeout → 503 with code `SUPPLIER_BASE_UNAVAILABLE` (the declared create 503's own code,
  chosen deliberately). Procurement 403 (the caller lacks `procurement.suppliers.eligibility.read`, or `mdm.legal-entities.read` —
  `LEGAL_ENTITY_LOOKUP_FORBIDDEN`) → 403 `FORBIDDEN` (the
  service's 403 code) — an authorization outcome, never hidden as 503; create declares no 403 (table below). No draft in any
  case (F-4).
- Publish (`submitSupplierEvaluation`) does not re-read eligibility: the evaluation records a past period.

**Undeclared statuses (F-4):** the frozen wire declares no default response; v1 also returns these statuses, as
documented exceptions that the contract successor declares:

| Operation | Declared (frozen v1) | Also returned in v1 (undeclared) |
|---|---|---|
| `createSupplierEvaluation` | 201, 200, 400, 404, 422, 503 | 401, 403 (missing `.evaluate` or Procurement 403), 409 `DUPLICATE_EVALUATION` (an active evaluation exists for the same Tenant + LE + canonical supplier + period, review F-3), 409 `IDEMPOTENCY_KEY_REUSED` (§0.5), 500, 503 `PERSISTENCE_UNAVAILABLE` / `DEPENDENCY_UNAVAILABLE` (§0.5) |
| `submitSupplierEvaluation` | 200, 404, 409, 422 | 400 (malformed JSON, header syntax, `Idempotency-Key`, body schema — §0.5 stages 3–4), 401, 403, 409 `IDEMPOTENCY_KEY_REUSED` (§0.5), 500, 503 `PERSISTENCE_UNAVAILABLE` / `DEPENDENCY_UNAVAILABLE` (§0.5) |
| `listSupplierEvaluations` | 200, 400 | 401, 403, 404 `NOT_FOUND` (scope, §0.5 3a/3b), 500, 503 `DEPENDENCY_UNAVAILABLE` |
| `getSupplierEvaluation` | 200, 404 | 400 (header / path syntax), 401, 403, 500, 503 `DEPENDENCY_UNAVAILABLE` |
| `listSupplierScorecards` | 200 | 400 (invalid query value, header syntax), 401, 403, 404 `NOT_FOUND` (scope), 500, 503 `DEPENDENCY_UNAVAILABLE` |
| `getSupplierScorecard` | 200, 404 | 400 (header / path syntax), 401, 403, 500, 503 `DEPENDENCY_UNAVAILABLE` |

**Visible code (RCS-001, BL-565):** evaluations and scorecards are new record types, but the shared record-code service
(BL-565) does not exist yet. v1 shows **no visible code** — only the frozen contract's opaque `evaluationId` /
`scorecardId` — and never creates its own counter or format. When BL-565 exists, a later revision takes the visible code
(`MG-…` form) from that service; the opaque ids stay the keys.

**Rules that bind v1** (owner decisions 2026-10-21 and 2026-10-22; where §0.1 / §0.2 say ÖNERİLEN or BLOKE, this list wins
for v1):

- From §0.1: unique codes; `PERCENT`, `0..100`, `HIGHER_IS_BETTER`; at most four fractional digits; negative or excess
  values → 422, no silent rounding; aggregate in exact decimal with no intermediate rounding; overall rounded **once** to
  two decimals, round-half-even; band from the **unrounded** aggregate: `[90,100] LOW`, `[75,90) MEDIUM`, `[50,75) HIGH`,
  `[0,50) CRITICAL` (bands decided by Natig 2026-10-22); the band never creates or changes a `SupplierRisk`.
- **Missing metrics (decided rule, implementation confirmed by Natig 2026-10-22):** the client sends only the metrics that
  have data, each with its policy weight `25`; `overallScore = Σ(measuredValue × weight) / Σ(weight)` over the sent metrics,
  exact decimal — a re-scaled weight never enters the computation and the response `weight` is the policy weight (25); a
  missing metric is shown by its absence from `metrics[]` (the v1 wire has no other marker). Fewer than **3** metrics, an
  unknown code, a duplicated code, a fifth metric or a weight other than 25 → **422 `BUSINESS_RULE_VIOLATION`** at create,
  and no `DRAFT` is created. This replaces §0.1's "total weight exactly 100" and "sum / 100" for v1.
- **Exact computation (review round 2, F-1):** with three metrics the quotient need not be a finite decimal (e.g.
  6025 / 75 = 80.3333…). So the band is decided **without dividing**: `Σ(value × 25) ≥ threshold × Σ(25)` against 90, 75 and
  50; and `overallScore` is produced by **one** decimal division rounded half-even to two places
  (`round_half_even(Σ(value × 25) / Σ(25), 2)`), never by dividing first at a chosen precision and rounding again.
- Codes are exactly `OTD`, `QTY_ACC`, `QUAL_ACC`, `INV_MATCH`. The frozen contract's examples (`ON_TIME_DELIVERY`,
  `QUALITY_ACCEPTANCE`) are not normative and answer 422 in v1; fixtures use the v1 codes. Likewise the contract's
  `supplierId` example `sup-0140-8821` (`supplier-performance.openapi.yaml:51`, `:70`, `:83`) is not normative and answers
  422 `SUPPLIER_CODE_NOT_CANONICAL` in v1; fixtures use canonical `SUP-` codes or master uuids.
- **Period:** `periodStart` = the first day and `periodEnd` = the last day of the same calendar month (UTC dates), otherwise
  422; the contract's quarterly example is a 422 in v1. From §0.2: at most one active evaluation per Tenant + LE + supplier +
  period (`DRAFT`/`PUBLISHED`), second create → 409. There is no correction path (`CorrectionOf` is not in the v1 wire) and
  no `CANCELLED` (no cancel operation).
- Not applicable in v1: the live registry pointer, validity/withdrawal oracle and the 503 "metric authority unavailable"
  path (AC-21) — the policy is pack-held.

v1 acceptance examples (policy `supplier-score-policy/1`; §0.1's 60/40 and 100-weight examples are unit tests of the
arithmetic only, not v1 inputs — under v1 they are 422):

| v1 input | Result |
|---|---|
| OTD 90, QTY_ACC 80, QUAL_ACC 100, INV_MATCH 70 (each weight 25) | 85.00, MEDIUM |
| OTD 90, QTY_ACC 80, INV_MATCH 70 (QUAL_ACC absent) | 240·25/75 = 80 → 80.00, MEDIUM |
| OTD 90, QTY_ACC 90, INV_MATCH 90 (QUAL_ACC absent) | 90.00, **LOW** |
| OTD 90, QTY_ACC 80, INV_MATCH 71 (QUAL_ACC absent) | 6025/75 = 80.3333… → 80.33, MEDIUM (band: 6025 ≥ 75 × 75 = 5625 and < 90 × 75 = 6750) |
| OTD 89.995, QTY_ACC 89.995, QUAL_ACC 89.995, INV_MATCH 89.995 | 90.00, **MEDIUM** (band from the unrounded 89.995) |
| two metrics | 422 `BUSINESS_RULE_VIOLATION`, no draft |
| a weight of 33.3333 or 40 | 422 |
| period 2026-07-01 … 2026-09-30 | 422 (not one calendar month) |

v1 test IDs (added with this revision; the r2 test map stays unchanged and these IDs go into the next test-map revision, r3,
when the folder's hash manifests are renewed with it): T-0147-V1-SCORE-01 (the table above),
T-0147-V1-MISS-01 (3-of-4 and absence), T-0147-V1-CODE-01 (codes, duplicates, fifth metric, weight 25),
T-0147-V1-PER-01 (calendar month), T-0147-V1-BAND-01 (bands from the unrounded value), T-0147-V1-PERM-01 (§14 mapping),
T-0147-V1-ELIG-01 (D2: the Procurement mock answers **404** for no relationship → 404; a malformed 200, a null `status`
and a Procurement 401 → 503; a role without `mdm.legal-entities.read` → 503 `DEPENDENCY_UNAVAILABLE` at SupplyChain's own company check, no Procurement call; a Procurement 403 `LEGAL_ENTITY_LOOKUP_FORBIDDEN` after that check passed → 403 `FORBIDDEN`; a second create with the
master uuid of an already evaluated supplier and period → 409 `DUPLICATE_EVALUATION`; a legacy code → 422
`SUPPLIER_CODE_NOT_CANONICAL` with no Procurement call; a 200 naming another (validly formatted) supplier → 503; a 404
`UNKNOWN_LEGAL_ENTITY` and a 404 without a body → 503; OnHold, Blocked, Inactive and not-approved
onboarding → 201; a master uuid stored as the canonical `supplierId`; Procurement 403 → 403, 503 → 503, no draft; sabotage:
skipping the read makes the no-relationship case red).

## 0. Requirement status and traceability (review 2026-10-19)

Every requirement below carries one of three labels. A label is a claim about authority, not about code (there is none).

| Label | Meaning |
|---|---|
| **ONAYLI** | Fixed today: the frozen wire surface of `SUPPLIER-PERFORMANCE` v1.0.0 FROZEN (`docs/analysis/contracts/supplier-performance.openapi.yaml`, `eb1306590`, sha256 `e311cd102bed0041…`), or a CONCURRED gate. |
| **ÖNERİLEN** | Selected target written in `docs/roadmap/plans/mvp6-mod0147-spec-split-01/SPEC-DELTA.md` (`ce3396656`, sha256 `68732d5ae31740e0…`). **Not merged into this pack** — that delta may be merged only after its named owner artifacts are exact and hash-bound. Reviewable, not binding. |
| **BLOKE** | Depends on an OPEN gate in `docs/roadmap/plans/mvp6-mod0147-spec-split-01/CONCURRENCE-OPEN.md`; the named owner must close it. A fixture or mock never closes it. |

Where this pack's own text (sections 1–21) states a behaviour as a rule and the label below says ÖNERİLEN or BLOKE, **the
label wins**: the text is the target, not an approved rule.

| Endpoint (operationId) | Wire | Behaviour | Gate / decision owner | Tests (`ACCEPTANCE-TEST-MAP.r2.tsv`) |
|---|---|---|---|---|
| `POST /evaluations` (createSupplierEvaluation) | ONAYLI | **BLOKE** — Supplier eligibility (DC-02, MOD-0140). v1: metric policy = pack-held `supplier-score-policy/1` and the v1 rules of §0.0 (DC-04 no longer blocks v1) | MOD-0140 owner | AC-04; **AC-03 does not apply in v1** (its "Active only" oracle is replaced by the D2 rule, Natig Q1/Q2 — r3 oracle = T-0147-V1-ELIG-01); v1: T-0147-V1-SCORE-01, -MISS-01, -CODE-01, -PER-01, -BAND-01; AC-18, AC-19, AC-22 as far as they agree with §0.0; **AC-20 and AC-21 do not apply in v1** |
| `POST /evaluations/{id}/submit` (submitSupplierEvaluation) | ONAYLI | v1: snapshot of `supplier-score-policy/1` (DC-04 no longer blocks v1); atomic publication ÖNERİLEN (§0.3) | MOD-0147 owner | v1: T-0147-V1-SCORE-01, T-0147-V1-BAND-01; AC-22 (revision snapshot = `supplier-score-policy/1`) |
| `GET /evaluations`, `GET /evaluations/{id}` | ONAYLI | ÖNERİLEN — Tenant+LE isolation, 404 without leakage | MOD-0147 owner | T-0147-ISO-01 |
| `GET /scorecards`, `GET /scorecards/{id}` | ONAYLI | ÖNERİLEN — immutable publication | MOD-0147 owner | AC-22 (revision snapshot), T-0147-ISO-01, T-0147-IMM-01 |
| `POST /risks` (registerSupplierRisk) | ONAYLI | **BLOKE** — risk taxonomy (DC-05, Risk Register — deferred), DC-02; lifecycle ÖNERİLEN | Risk Register owner; MOD-0140 owner | AC-23…AC-26 |
| `POST /risks/{id}/status` (changeSupplierRiskStatus) | ONAYLI | ÖNERİLEN — linear `OPEN→ACKNOWLEDGED→MITIGATED→CLOSED`; **BLOKE** — taxonomy snapshot (DC-05) | Risk Register owner | AC-23, AC-24 |
| `GET /risks` | ONAYLI | ÖNERİLEN — Tenant+LE isolation | MOD-0147 owner | T-0147-ISO-01 |
| Risk source `PORTAL_SUBMISSION` | ONAYLI enum | **BLOKE** — portal source resolution (with MOD-0148) | MOD-0148 owner; Risk owner | AC-25 |
| Replay receipt tuple / error precedence (create, submit; risk mutations with the risk revision) | not declared in v1 | **ONAYLI** (Natig, 2026-10-28) — §0.5; 409 `IDEMPOTENCY_KEY_REUSED` declared by this pack, contract successor 1.1.0 | MOD-0147 owner; CT contract writer | T-0147-RP-01…T-0147-RP-16 |
| Permissions, Program.cs composition | — | **ONAYLI** — single writer = MVP-6 CT (D2, 2026-10-26); keys registered only in the enabling change (§0.0) | MVP-6 CT | T-0147-V1-PERM-01 |
| Placement / Supplier pointer / frozen contract hash | — | ONAYLI (DC-01) / pointer re-pinned to SUPPLIER v1.2.0 / hash guard | — | AC-01 (r2: CONCURRED), AC-02, AC-07 (hash only) |
| Fixtures (`SIMULATED-ONLY`) | — | never evidence for a live producer | CT fixture coordinator | AC-06, AC-27 |


**Test map revision r2 (2026-10-19).** The original `ACCEPTANCE-TEST-MAP.tsv` and `SHA256SUMS` stay byte-identical: four records pin their hashes. The controlled revision is additive — `ACCEPTANCE-TEST-MAP.r2.tsv` (AC-01 oracle refreshed for DC-01; the `T-…` rows below added) and `SHA256SUMS.r2`, which records the folder's current bytes. The original `SHA256SUMS` already failed on `CONCURRENCE-OPEN.md` since `12416679d` (DC-01 edit, sums not updated); r2 records that file's current hash. r2 is the map this pack follows.

Test IDs added in r2 (MOD-0147) — the behaviours are proposed (§0.2, §0.3); the IDs are in `ACCEPTANCE-TEST-MAP.r2.tsv`:

| ID | Asserts | Rule |
|---|---|---|
| T-0147-ISO-01 | Every read (evaluations, scorecards, risks) with a foreign Tenant or LE → 404, no existence detail | §8 |
| T-0147-IMM-01 | A published scorecard never changes; a newer metric/policy revision does not rewrite it | §0.1, §8 |
| T-0147-PER-01 | Second create for the same Supplier+period **and the same `CorrectionOf`** (sequential and concurrent) → 409, one active record | §0.2 |
| T-0147-PER-02 | A `DRAFT` and a `PUBLISHED` for one Supplier+period **and the same `CorrectionOf`** cannot coexist; an original and its correction (different `CorrectionOf`) can | §0.2 |
| T-0147-COR-01 | A correction target is checked in this order and the first failure wins: (1) not a `PUBLISHED` scorecard of the same Tenant+LE+Supplier+period → 422; (2) superseded — it already has a published correction → 422; (3) an active `DRAFT` correction of it exists → 409. Only a target passing all three gets a new correction — BLOKE until the contract successor | §0.2 |
| T-0147-TXN-01 | Transaction abort leaves no state, receipt, audit or outbox record | §0.3 |
| T-0147-TXN-02 | A duplicate delivery of one outbox event is ignored by the consumer (EventId) | §0.3 |
| T-0147-TXN-03 | A crash between commit and publish is recovered by the publisher from the Pending record | §0.3 |

### 0.1 Score policy — ÖNERİLEN (SPEC-DELTA "Evaluation delta"), BLOKE on DC-04/DC-05

The selected target, by reference — not merged:

- Metrics: unique codes, unit `PERCENT`, direction `HIGHER_IS_BETTER`, measured `0..100`, weights `>0..100`, **total weight
  exactly 100**, at most four fractional digits; negative values or excess scale → 422, no silent rounding. Client weight
  must equal the registry policy weight (`supplier-score-policy/1`).
- Aggregate `sum(measuredValue × weight) / 100` in exact decimal, no intermediate rounding; overall rounded **once** to two
  decimals, **round-half-even**; display scores never feed the aggregate.
- Band from the **unrounded** aggregate: `[90,100] LOW`, `[75,90) MEDIUM`, `[50,75) HIGH`, `[0,50) CRITICAL`. The band never
  creates or changes a `SupplierRisk`.
- Evaluation and scorecard carry the metric revision, policy revision, weights, inputs, Tenant+LE scope and source hash
  snapshot; a newer revision never rewrites them. Missing, stale or unverifiable authority → no evaluation, receipt, audit
  success record or outbox item.

**Decided 2026-10-21 (Natig, management; §0.4):** the v1 metric set, `policy1` weights (25 each), the period (calendar
month), the missing-metric rule (replaces "every policy metric is required") and the minimum volume.
**Still for the Metric/Risk owners to decide (BLOKE) — after v1:** the live registry pointer and immutable revision shape
(until the Metric Registry — MOD-0004 — exists, the §0.4 set is the pack-held revision `supplier-score-policy/1`); validity
and withdrawal oracle. Band consent for v1 is given (Natig, 2026-10-22, §0.0).

Derived acceptance examples (from the proposed policy; they become acceptance examples only when it is approved):

| Inputs (value × weight) | Aggregate (exact) | Overall (half-even, 2dp) | Band (from exact) |
|---|---|---|---|
| 92.5 × 60, 80 × 40 | 87.5 | 87.50 | MEDIUM |
| 89.995 × 100 | 89.995 | 90.00 | **MEDIUM** (band uses the unrounded value) |
| 75.125 × 100 | 75.125 | 75.12 (tie → even digit 2) | MEDIUM |
| 49.995 × 100 | 49.995 | 50.00 | **CRITICAL** (unrounded 49.995 < 50) |
| 60 × 60, 40 × 39.9999 | — | — | 422 (total weight 60 + 39.9999 = 99.9999 ≠ 100) |
| 60 × 60, 39.9999 × 40 | 51.99996 | 52.00 | HIGH (weights sum to 100 — a valid input, not a negative case) |
| 50.12345 × 100 | — | — | 422 (five fractional digits) |

### 0.4 v1 fixed metric set

DECIDED (Natig, 2026-10-21); ready-for-dev 2026-10-27.

> Source: `docs/records/decisions/2026-10/mvp6-mod0147-v1-metric-set-owner-decision-2026-10-21.md`. Timing changed on
> 2026-10-22 (`mvp6-mod0147-v1-scorecard-split-owner-decision-2026-10-22.md`): v1 (this scorecard) starts now; only the risk
> part waits for MOD-0216 TPRM. This section is the pack text of the metric decision and needs CT-APR-02 and a new CT-APR-01
> row like any pack change. It authorizes no code by itself. In v1 the values are entered by the evaluator; the formula
> column is what v1.1 computes (and what an evaluator follows when entering values).

Scope per Tenant + LE + supplier + period; every metric `PERCENT`, `0..100`, `HIGHER_IS_BETTER` (§0.1).

| code | metric | formula (period) | weight | source (read contract + XMC-001 needed) |
|---|---|---|---|---|
| `OTD` | On-time delivery rate | receipt lines received on or before the promised date — up to 3 days early counts as on time — ÷ receipt lines × 100 | 25 | MOD-0141 PO line promised date, MOD-0142 GRN receipt date |
| `QTY_ACC` | Quantity accuracy | receipt lines whose received quantity is within ±2 % of the ordered quantity ÷ receipt lines × 100 | 25 | MOD-0141 ordered qty, MOD-0142 received qty |
| `QUAL_ACC` | Quality acceptance rate (= 100 − reject rate) | accepted quantity ÷ inspected quantity × 100 | 25 | QC inspection result — **source module not yet identified** |
| `INV_MATCH` | Invoice match rate (= 100 − mismatch rate) | invoices passing 3-way match without exception ÷ invoices × 100 | 25 | MOD-0143 Invoice Capture & 3-Way Match |

- **Period:** calendar month (§0.2's duplicate-period rule applies to it).
- **Missing data:** a metric with no data in the period is left out and the remaining metrics carry the score (the exact
  v1 computation is in §0.0: Σ(value × 25) / Σ(25)); an evaluation needs **at least 3 of the 4** metrics, and the missing
  metric is shown by its absence.
- **Minimum volume (from v1.1):** fewer than **5 receipt lines** in the period → "insufficient data", no score, no band. The
  v1 contract carries no receipt count, so v1 cannot enforce it.
- Rounding and bands stay as in §0.1 (exact aggregate, two decimals round-half-even once, band from the unrounded value).
- Changing weights, tolerances or the period later is a new policy revision; published scorecards are never rewritten.

Acceptance examples of the decided rules (in addition to §0.1's):

| Inputs | Result |
|---|---|
| OTD 90, QTY_ACC 80, QUAL_ACC 100, INV_MATCH 70 (each × 25) | aggregate 85 → 85.00, MEDIUM |
| OTD 90, QTY_ACC 80, QUAL_ACC no data, INV_MATCH 70 | Σ(value × 25) / 75 = 80 → 80.00, MEDIUM; QUAL_ACC absent from `metrics[]` |
| two of four metrics with data | 422 at create, no draft |
| 4 receipt lines in the month (from v1.1) | "insufficient data", no score |
| a line received 3 days before the promised date | on time; 4 days early → not on time |
| ordered 100, received 102 / 103 | within ±2 % / outside |

### 0.2 Evaluation period, correction and CANCELLED — proposal of this review (not in SPEC-DELTA), MOD-0147 owner decides

- Duplicate period (proposed): at most **one active** evaluation per `(TenantId, LegalEntityId, SupplierId, PeriodStart,
  PeriodEnd, CorrectionOf)`, active = `DRAFT` or `PUBLISHED`. Enforced by a unique index on exactly those fields — **`Status` is
  not in the key**, so a `DRAFT` and a `PUBLISHED` for one period cannot coexist — whose partial filter selects only active
  records (a server-maintained `IsActivePeriod` boolean, true for `DRAFT`/`PUBLISHED`; the exact filter form is verified when
  implemented). A second create — sequential or concurrent — gets 409 and nothing commits. `CorrectionOf` is `null` for an
  original evaluation. In v1 every period is one calendar month (§0.0), so periods never partly overlap.
- `CANCELLED` (proposed): v1 has **no cancel operation**, so this slice never produces `CANCELLED`; the enum value stays
  unused until a cancel command is approved in a contract successor.
- Correction (BLOKE): scorecards are immutable; a correction is a new evaluation and publication with `CorrectionOf` =
  the scorecard it corrects. Because `CorrectionOf` is part of the uniqueness key, a correction does not collide with the
  original's active record, and only one active correction per corrected scorecard exists.
  - **Target rule (proposed):** `CorrectionOf` must name a `PUBLISHED` scorecard of the **same Tenant, LE, Supplier and
    period** as the correction; anything else is 422 without disclosing the foreign record.
  - **Chain rule (proposed):** corrections form one linear chain per original — a correction may target only the **latest**
    published scorecard of that chain (the original, or the newest published correction); there are no forks. Every
    scorecard stays immutable; "current" means the latest in the chain.
  - **Error precedence (proposed):** a correction target is checked in this order and the first failure wins: (1) not a `PUBLISHED` scorecard of the same Tenant+LE+Supplier+period → 422; (2) superseded — it already has a published correction → 422; (3) an active `DRAFT` correction of it exists → 409. Only a target passing all three gets a new correction.
    A foreign-scope target is reported as 422 without disclosing that it exists.
  - The field is not in v1 — contract successor (CT contract writer); until then no correction path exists.

### 0.3 Transaction outbox and delivery

ÖNERİLEN (SPEC-DELTA "Failure, isolation and atomicity targets").

- One MongoDB multi-document transaction commits business state, idempotency receipt, audit record and Pending outbox
  item; no compensation path. Replay adds no state, version or event.
- "Exactly once" applies to the **state and the outbox record**. **Delivery** (outbox publisher, outside this slice) is
  at-least-once; consumers deduplicate by EventId.
- Acceptance tests to add when authorised: transaction abort leaves zero of the four records; publisher retry delivers a
  duplicate that the consumer ignores; a crash between commit and publish is recovered by the publisher from the Pending
  record.

### 0.5 Replay receipt (Phase 1.5)

Phase 1.5 amendment, decided by the module owner (Natig, 2026-10-28).


Pattern: `docs/analysis/contracts/carrier-semantics-v1.1.0.md` §4, §6, §7 (house pattern on `main`), adapted to the frozen v1
contract. Applies to `createSupplierEvaluation` (DL-1) and `submitSupplierEvaluation` (DL-2); the risk mutations take it in the
revision that opens them.

- **Tuple:** (validated TenantId, validated LegalEntityId, operationId, target, Idempotency-Key); target = `create` for create,
  the path `evaluationId` for submit. Actor and `X-Correlation-Id` are not in the tuple; another user of the same tenant and
  company with the same permission gets the replay (permission re-checked; the original actor stays in audit). Other tenants,
  companies, operations or targets may reuse the key and never see this receipt.
- **Key:** one header value, 1..200 Unicode code points; stored and compared as sent (ordinal); no trim, case-fold or Unicode
  normalisation; a key whose every code point is Unicode `White_Space` (.NET `char.IsWhiteSpace` / `Rune.IsWhiteSpace`) → 400
  (owner decision 1).
- **Fingerprint:** the stored canonical representation of the schema-valid typed body (`"v1:" + JSON`, as
  `CarrierRequestFingerprint.cs`); equality on the representation, never on a hash alone. Create: `supplierId` as sent (before
  canonicalisation), `periodStart`, `periodEnd`, `metrics` (order and duplicates count; `metricCode`, `measuredValue`, `weight`
  as text), `notes` (absent = `null`; empty string distinct). Submit: `submittedAt`, `comment`; `If-Match` is not in the
  fingerprint. `submittedAt` is compared as the instant it denotes (parsed RFC 3339 `date-time`, so `…Z` and `…+00:00` for the
  same instant are equal); `comment` follows `notes` (absent = `null`; empty string distinct). Not included: correlation, auth
  headers, actor, time.
- **Reads:** the four GETs run stages 1–3b and 4 the same way (no key, no receipt); their 404 / 400 / 503 are in the
  undeclared-statuses table.
- **404 bodies of stages 3a / 3b** are non-disclosing and reuse the operation's declared 404 object: create → `UnknownSupplier`,
  get / submit → `UnknownEvaluation`, lists → 404 with code `NOT_FOUND` (house: one generic 404 for a scope mismatch).
- **Legal entity (house pattern R-2, `LoadContextMiddleware.cs`):** the company comes only from `X-Legal-Entity-Id` (required in
  v1 though the frozen file does not declare the header); MDM validates it for the tenant (`ILegalEntityScopeValidator`). The
  token carries tenant, actor and permission, not the company.
- **Precedence (first failing stage wins):** 1 token → 401; 2 signed claims `tenant_id`, `sub` and the operation's permission
  (`.evaluate` / `.publish`) → 403; 3 header syntax (`X-Correlation-Id`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `Idempotency-Key`) →
  400; 3a `X-Tenant-Id` ≠ the signed tenant → 404, no lookup; 3b MDM: company not referenceable for the tenant → 404, MDM
  unreachable → 503 `DEPENDENCY_UNAVAILABLE`; 4 path and body schema → 400 (an invalid body is 400 even under a used key); **5 scoped receipt lookup + fingerprint: equal → replay, different → 409 `IDEMPOTENCY_KEY_REUSED`**;
  6 (new submit only) target in scope and not deleted → 404, `If-Match` → 409 `VERSION_CONFLICT`, lifecycle → 422; 7 (new create
  only) canonical code (422 `SUPPLIER_CODE_NOT_CANONICAL`), Procurement eligibility read (§0.0), 409 `DUPLICATE_EVALUATION`,
  policy rules 422; 8 one Mongo transaction (state + receipt + audit; + Pending outbox on submit only, §0.3) → 503
  `PERSISTENCE_UNAVAILABLE` when the commit outcome is unknown, 500 otherwise. **Concurrency at stage 8:** on any unique-index clash
  (receipt tuple or active period Tenant + LE + canonical supplier + period) the transaction is aborted and stage 5 runs again
  first: a receipt with an equal fingerprint → replay 200; a receipt with another fingerprint → 409 `IDEMPOTENCY_KEY_REUSED`;
  no receipt for this key → 409 `DUPLICATE_EVALUATION`. Procurement is not called again after a clash.
- **A replay does not call Procurement** (stage 5 precedes stage 7; owner decision 2): the original success is returned even when
  Procurement is down, and a later change of eligibility does not change it.
- **Storage:** a receipt is written only for a successful commit, in the same transaction; 400/401/403/404/409/422/500/503 write
  none and do not consume the key; a failed request never alters a committed receipt; no TTL. Collection
  `supplier_performance_receipts` with a unique index on the tuple (concurrent identical requests: one new result, the rest replay).
  The receipt keeps the original HTTP status, body snapshot, `contractVersion` and the original correlation / actor evidence.
  Create writes no outbox item (the contract's only evaluation event is `SupplierEvaluationPublished`, on submit).
- **Correlation in errors:** a valid `X-Correlation-Id` is echoed; a missing or invalid one gets one generated UUID; the response
  header and the error body carry the same value (as every SupplyChain context middleware).
- **Replay answer (frozen v1):** create → **200** with the original `Evaluation` body (contract "Idempotent replay — özgün sonuç";
  no `idempotentReplay` field in v1); submit → 200 with the original body. The response header carries the current request's
  correlation id. A create replay returns the original DRAFT snapshot even after the evaluation moved on. Unknown commit → 503;
  the client retries with the same key (committed → replay, not committed → new request). A replay adds no state, version,
  event or audit record (§0.3).
- **409 `IDEMPOTENCY_KEY_REUSED`** is not in the frozen v1 file; this pack declares it (undeclared statuses table, §0.0) and the
  contract successor 1.1.0 (CT contract writer) adds it; the v1 file is not changed (owner decision 3).

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| T-0147-RP-01 | create, same key + body → first 201, second 200 with the same body; one evaluation, receipt and audit record, no outbox item | write the receipt outside the commit |
| T-0147-RP-02 | same key, another schema-valid body → 409 `IDEMPOTENCY_KEY_REUSED`; entity, receipt and audit unchanged | fingerprint on `supplierId` only |
| T-0147-RP-03 | replay while Procurement is down → 200 original body; zero Procurement calls | look up the receipt after the eligibility read |
| T-0147-RP-04 | user whose permission was revoked, same key → 403; the receipt's existence is not revealed | look up the receipt before the permission check |
| T-0147-RP-05 | other company / tenant, same key + body → a new request in its own scope | drop `LegalEntityId` from the tuple |
| T-0147-RP-06 | a request answered 422 / 503, corrected under the same key → new request, 201 | write a receipt for a failed request |
| T-0147-RP-07 | N concurrent identical creates released by a barrier → one 201, the rest 200 (never 409); one entity | drop the unique index; map a period clash to 409 without re-reading the receipt |
| T-0147-RP-08 | answer lost after commit → same key → 200 original; commit outcome unknown → 503, retry → replay if committed, else one new 201 | treat an unknown commit as rolled back and write again (second entity) |
| T-0147-RP-10 | same key, different bodies, concurrent (barrier) → one 201, the other 409 `IDEMPOTENCY_KEY_REUSED`; no second Procurement call after the clash | drop the receipt unique index |
| T-0147-RP-11 | different keys, same supplier + period, concurrent → one 201, the other 409 `DUPLICATE_EVALUATION` | drop the active-period index |
| T-0147-RP-12 | key of only spaces / tabs / U+3000 → 400; keys of 1, 200 code points accepted, 201 → 400 | trim the key |
| T-0147-RP-13 | replay with another `X-Correlation-Id` → original body, current correlation in the header | copy the stored correlation into the header |
| T-0147-RP-14 | create replay after the evaluation was submitted → 200 with the original DRAFT snapshot | read the current entity on replay |
| T-0147-RP-15 | `notes` absent / `null` / `""` → absent and `null` replay each other, `""` → 409 | normalise `""` to `null` |
| T-0147-RP-16 | invalid body under a used key → 400, receipt unchanged | look up the receipt before schema validation |
| T-0147-RP-09 | submit replay → 200 original, no second publication or event; another body → 409 | skip the submit receipt |

## 1. Module Summary

MOD-0147 owns tenant/legal-entity scoped supplier evaluations, published scorecards and supplier risk lifecycle.
Its initial proposed Phase B slice is backend-only and contract-first against
`docs/analysis/contracts/supplier-performance.openapi.yaml` (`SUPPLIER-PERFORMANCE` v1). Supplier identity is an
opaque external reference; this module never becomes the base Supplier system of record.

## 2. Ownership and Boundaries

**Owns:** evaluation periods and metric results, scorecard publication, overall score/risk classification,
supplier-risk records, lifecycle transitions, idempotent commands, audit/outbox evidence and correlation propagation.

**Consumes:** Metric Registry and Risk Register building blocks, Event Bus and
**CONSUMES: SUPPLIER-BASE (merkez üretecek)** through a frozen mock contract.

**Does not own:** MOD-0140 Supplier master/onboarding, supplier names/status/profile/KYC, MOD-0148 portal submissions,
source procurement facts, gateway/shared permission seams or other services' persistence.

## 3. Owned Objects

| Object | Purpose |
|---|---|
| `SupplierEvaluation` | Period-bound metric evaluation for an opaque `supplierId` |
| `EvaluationMetricResult` | Metric Registry code, score and weight snapshot |
| `SupplierScorecard` | Immutable publication derived from a submitted evaluation |
| `SupplierRisk` | Module-owned risk record and lifecycle |
| Commands | Create/submit evaluation; register/change status of supplier risk |
| Queries | List/get evaluations; list/get scorecards; list risks |
| API | Evaluation, scorecard and risk paths in `SUPPLIER-PERFORMANCE` v1 |
| Events | Evaluation published; risk raised/status changed |
| Permissions | `supplychain.supplier-performance.read`, `.evaluate`, `.publish`, `.risk-manage` |

## 4. Entity Fields

### SupplierEvaluation / SupplierScorecard

| Field | Rule |
|---|---|
| `Id`, `EvaluationId`, `ScorecardId` | Server-minted stable identifiers |
| `TenantId`, `LegalEntityId` | Required, server-resolved; never mutation payload |
| `SupplierId` | Required opaque MOD-0140 reference; no Supplier fields copied |
| `PeriodStart`, `PeriodEnd` | ISO dates; start must not exceed end |
| `Metrics` | v1: 3 or 4 of the four policy codes, each once, weight 25 — the full rule is §0.0 and §12; decimal-string score/weight |
| `OverallScore` | Derived 0..100 decimal string; client cannot override |
| `RiskLevel` | `LOW`, `MEDIUM`, `HIGH`, `CRITICAL` |
| `Status` | `DRAFT`, `PUBLISHED`, `CANCELLED` |
| `Version` | Optimistic concurrency token |
| Soft-delete/audit fields | Repo-standard `EntityBase` fields |

### SupplierRisk

| Field | Rule |
|---|---|
| `RiskId`, `SupplierId` | Server ID + opaque supplier reference |
| `Category` | Contract enum: delivery/quality/compliance/financial/continuity/other |
| `Level`, `Status` | Frozen contract enums; transition matrix enforced server-side |
| `SourceType`, `SourceId` | Traceable source reference; source record is not copied |
| `Summary` | Required, trimmed, max 1000 |
| `DetectedAt`, `ResolvedAt` | UTC; resolution only for terminal/mitigated states |
| `CorrelationId` | Required UUID propagated to audit/outbox event |

Proposed indexes are tenant-first: evaluation `(TenantId, LegalEntityId, SupplierId, PeriodStart, PeriodEnd)`,
scorecard `(TenantId, LegalEntityId, SupplierId, PeriodEnd)`, risk `(TenantId, LegalEntityId, SupplierId, Status, Level)`.

## 5. Repo Scope

After all ready-for-dev gates pass, the proposed Phase B slice may write only:

- `services/Diten.SupplyChainService/src/**/Features/SupplierPerformance/**`.
- `services/Diten.SupplyChainService/tests/**/SupplierPerformance/**`.
- Module-specific API reference/audit evidence paths explicitly assigned by the implementation WP.
- This module pack's status/evidence fields.

The frozen `supplier-performance.openapi.yaml` is read-only implementation authority in Phase B. This draft grants
no current write permission to runtime paths.

**D-17:** DL-3 and DL-4 write only the paths listed in §22.8; the contract file
only through the §22.5 CT patch, in the same commit as the DL-4 service change.

## 6. Protected Paths

- `.antigravity/**`, all existing frozen contract files and MOD-0140 Supplier contract/schema.
- `gateway/Diten.ApiGateway/**/ocelot.json`, shared permission registries and shared registrations.
- Archive controllers/views, frozen layout and all frontend paths in this backend-only slice.
- Other domain services and non-MOD-0147 features, including MOD-0148 portal runtime paths.
- Supplier master/profile/onboarding persistence and any direct foreign database access.
- **D-17:** in DL-3 and DL-4 only the frontend paths listed in §22.8 are owned; every other frontend path stays
  protected. `ocelot.json` stays the `integration-agent`'s (§22.2 EN-6); Procurement / MOD-0140 and Auth paths are
  not written (§22.7 WW-6 / ZZ-1, §22.14 RT; XMC-001).

## 7. Dependencies

| Dependency | State | Rule |
|---|---|---|
| `SUPPLIER-PERFORMANCE` v1 | FROZEN | Owned contract; implementation must match exactly |
| `SUPPLIER-BASE` | FROZEN in `docs/analysis/contracts/supplier.openapi.yaml` (x-owner MOD-0140, `780f8368a`, v1.2.0, sha256 `373ebb21bae15f152d1b9ac24e03f7bfd02e595d343cf68cf918da553f5f42f7`; first pinned at `c8badff96` v1.0) — identity surface only; consumption authority open (DC-02) | **CONSUMES: SUPPLIER-BASE (merkez üretecek)**; no local substitute |
| Metric Registry / Risk Register | Building-block dependency | Contract adapters only; no local registry clone |
| Event Bus | Platform dependency | Correlation-preserving outbox publication |
| Domain ownership | **CONCURRED** (DC-01, 2026-10-18) | Placement recorded in domain-config, DCP-009 `placed_non_canonical_modules`, module-id registry |

## 8. Runtime Constraints

- Proposed service is `Diten.SupplyChainService` on port 5066 (AGENTS.md §3; 5061 was CRM's port, corrected 2026-10-19); this draft does not authorize runtime work.
- MongoDB records are tenant/legal-entity scoped; cross-scope access returns 404 without existence leakage.
- `TenantId` and `LegalEntityId` are server-resolved and absent from mutation payloads.
- Commands require `Idempotency-Key` and UUID `X-Correlation-Id`; replay creates no duplicate state/event.
- Scorecards are immutable publications; corrections require a new evaluation/publication trail.
- State, receipt, audit and outbox commit in one transaction (ÖNERİLEN, §0.3); silent partial success is forbidden.
- SUPPLIER-BASE unavailability fails closed; supplier validation is never silently skipped.

## 9. Layout & Shell Contract

`shell: none`. The proposed first slice has no Razor UI, route, menu, DataTable or localization surface.

**D-17:** the DL-4 screens use the tenant shell: every view writes `Layout = "_LayoutTenantShell"` explicitly; Golden
Slim with the declared differences of §22.3 KU-1. The frontmatter `shell`, `golden_reference`, `data_mode` and `screens`
describe those screens only; DL-1 and DL-2 stay backend-only.

## 10. Backend File Convention

Proposed feature root is `Features/SupplierPerformance/` with separate `Commands`, `Queries`,
`Handlers/CommandHandlers`, `Handlers/QueryHandlers`, `Validators` and one models file. Each public command, query,
handler and validator remains in its own file. The service's five-layer CQRS, pipeline and response-envelope standards
apply after authorization; this section is not scaffold permission.

## 11. Frontend File Contract

Not applicable. Any UI requires an approved pack revision with tenant shell, exact fields, DataTable decision,
golden reference and seven-language localization scope.

**D-17:** that revision is §22: file set §22.8, fields §22.3 KU-10 and §22.4, DataTable decision `server` for both
lists (§22.3 KU-5, KU-6), Golden Slim, seven languages (§22.3 KU-18).

## 12. Validation Rules

| Field/Header | Required | Rule | Pre-check |
|---|---|---|---|
| `Idempotency-Key` | Mutations | 1..200 Unicode code points, stored and compared as sent (no trim, case-fold or normalisation); a key of only whitespace → 400 (§0.5) | Receipt tuple per §0.5 |
| `X-Correlation-Id` | All operations | UUID | Propagate to response/audit/event |
| `SupplierId` | Create evaluation/risk | Non-empty opaque ID | SUPPLIER-BASE frozen mock; fail closed |
| Period | Evaluation | v1: `periodStart` first day and `periodEnd` last day of the same calendar month, else 422 | Duplicate = same Supplier+period in DRAFT/PUBLISHED → 409 (§0.0) |
| Metrics | Evaluation | v1: 3 or 4 of the codes `OTD`, `QTY_ACC`, `QUAL_ACC`, `INV_MATCH`, each once, weight exactly 25, value 0..100 with ≤ 4 fractional digits, else 422 | pack-held policy `supplier-score-policy/1` (§0.0, §0.4) |
| `ExpectedVersion`/`If-Match` | Lifecycle mutation | Current positive version | Conditional update |
| Risk transition | Status command | Frozen state matrix | Terminal state cannot reopen silently |

## 13. Failure Path to Verify

- Missing/unknown supplier returns the contract error; unavailable SUPPLIER-BASE fails closed with no write.
- Duplicate idempotency key returns the original result without a second evaluation/risk/event.
- Invalid metric, period or transition returns declared 400/422 error with UUID correlation.
- Stale `If-Match` returns 409 and never overwrites concurrent state.
- Cross-tenant/cross-legal-entity lookup returns 404; unauthorized actor returns 403.
- Scorecard publication failure leaves no partial publication/outbox state.

## 14. Authorization Convention

Actor type: tenant user/service actor. Proposed server-side permissions:

- `supplychain.supplier-performance.read`
- `supplychain.supplier-performance.evaluate`
- `supplychain.supplier-performance.publish`
- `supplychain.supplier-performance.risk-manage` (risk part, after TPRM)

v1 mapping: `createSupplierEvaluation` → `.evaluate`; `submitSupplierEvaluation` → `.publish`; `GET /evaluations[/{id}]` and
`GET /scorecards[/{id}]` → `.read`. No separation of duty in v1 (one person may hold `.evaluate` and `.publish`; Natig,
2026-10-22). Grants go through Roles → Permissions, never the default role template. Single writer of the keys and the composition: the
MVP-6 CT (owner decision D2, 2026-10-26); DL-1 declares them with a `KnownWithoutProvider` entry, the provider and the
definitions are written in the enabling change (§0.0).

**D-17:** the enabling change is DL-3 (§22.2 EN-1…EN-7): a provider declaring the three v1 keys as `ApiPermissions`
with no pages; `.risk-manage` stays undeclared. The DL-4 screens also read `procurement.suppliers.read` and
`mdm.legal-entities.read` to decide what to draw (§22.3 KU-3, KU-4); the server stays the authority (403 / 503).

## 15. Gateway / API Routing Decision

The frozen contract base is `/api/supplier-performance`. A future `integration-agent` WP must own Ocelot changes and
verify auth, tenant/legal-entity context, correlation and idempotency propagation. This draft grants no gateway write.

**D-17:** the route `/api/supplier-performance/{everything}` (GET, POST, OPTIONS) to the SupplyChain service is a DL-3
gate and a separate `integration-agent` WP (§22.2 EN-6, §22.6 EA-5); this pack still writes no gateway file.

## 16. Acceptance Criteria

- [ ] Implementation payloads and declared failures match `SUPPLIER-PERFORMANCE` v1 contract tests.
- [ ] Evaluation creation derives a score from the v1 policy `supplier-score-policy/1` (§0.0) and persists one audit/outbox chain.
- [ ] Submit publishes exactly one immutable scorecard and `SupplierEvaluationPublished` event.
- [ ] **Later slice (risk, after TPRM):** risk create/status commands follow the frozen lifecycle and preserve correlation.
- [ ] Idempotent replay and stale version paths have no duplicate or overwritten side effects.
- [ ] Tenant/legal-entity isolation returns 404 and server-side permission denial returns 403.
- [ ] SUPPLIER-BASE is consumed only through its central frozen mock; no Supplier master/schema is local.
- [ ] G5 evidence links scorecard/risk feedback to MVP-6 integration without overriding Supplier or procurement SoRs. **BLOKE** — needs live DC-02/DC-04/DC-05 producers; not part of a first slice.

## 17. Test Expectations

- DCP-002 identity verifier PASS and OpenAPI syntax/reference/mock validation.
- Domain tests for score calculation, publication immutability and risk transitions.
- Handler/API tests for idempotency, optimistic concurrency, permission and tenant/legal-entity isolation.
- Contract tests for every success/error response and lifecycle event payload.
- Mongo integration tests follow DB-010 isolated database naming.
- E4 module runtime evidence when authorized; G5 remains open until cross-module E5 integration passes.

## 18. Ready-for-dev Checklist

- [x] Canonical ID/name passed DCP-002 on 2026-09-15.
- [x] Owned OpenAPI is frozen as `SUPPLIER-PERFORMANCE` v1.
- [x] Backend-only proposed first slice, paths, objects, failures and acceptance are explicit.
- [x] Central CT publishes/freezes SUPPLIER-BASE and mock — done 2026-09-15 in `docs/analysis/contracts/supplier.openapi.yaml` (x-status FROZEN, x-owner MOD-0140, `c8badff96`), the day before this pack was committed.
- [x] Placement: DC-01 CONCURRED 2026-10-18; domain-config / DCP-009 / registry aligned 2026-10-19.
- [ ] Supplier base consumption + Tenant/LE eligibility (DC-02) — MOD-0140 owner; build seam, not built. Start-on-mock (§0.0): for DL-1 code only the frozen 1.3.0 contract is needed; the DC-02 endpoint (DL-3) is an **enabling** gate.
- [ ] Metric policy (DC-04) — no Metric Registry service exists; **deferred**. For v1 met by the pack-held policy `supplier-score-policy/1` (§0.4) with this ready-for-dev revision.
- [ ] Risk taxonomy (DC-05) — no Risk Register service exists; **deferred**. Blocks risk registration — **out of v1** (§0.0, risk part after MOD-0216).
- [x] Replay receipt (decided, §0.5) and permission/composition writer (decided, D2 — writer only; definitions in the enabling change).
- [ ] Shared contract successor (1.1.0: 409 `IDEMPOTENCY_KEY_REUSED`, 503 `PERSISTENCE_UNAVAILABLE` and `DEPENDENCY_UNAVAILABLE`, the `X-Tenant-Id` / `X-Legal-Entity-Id` headers, 401 / 403 / 500 and the 404 / 400 rows of the undeclared-statuses table), fixture, portal-source
      resolution — OPEN in `docs/roadmap/plans/mvp6-mod0147-spec-split-01/CONCURRENCE-OPEN.md`.
- [x] SupplyChain service audit trail accepted under AUD-001 (§21) — **met: PR #198 merged 2026-10-23** (ledger `Diten.SupplyChainService.md`, trail `supplychain-merkezi-iletim`, path b).
- [x] Module owner set `status: ready-for-dev` (Natig, 2026-10-27, CT card S-49: the CT-APR-01 row must be written on the ready-for-dev version). This is not code authority on its own: code starts only when the §0.0 code conditions are met, and the module is enabled for users only after the §0.0 enabling gates.
- [ ] **D-17 (DL-3, DL-4):** independent review (CT-APR-02) and this version's CT-APR-01 row; owner confirmation of the §22.11 defaults before the row.
- [ ] **D-17:** §22.10 entry gates (enabling gates, house `[HasPermission]` change on the line, Gateway WP, contract successor number and class).
- [ ] Runtime implementation WP supplies base HEAD, agent lane and bounded allowed paths.

## 19. Implementation Notes

- **ASSUMPTION:** scores and weights are decimal strings in range 0..100; overall score is server-derived.
- **ASSUMPTION:** the initial slice is backend-only and uses `SupplierPerformance` as feature root.
- **Resolved 2026-10-19:** the ownership ASSUMPTION is replaced by DC-01 placement (above); the governance records are
  aligned in the same change.
- **CONSUMES: SUPPLIER-BASE (merkez üretecek)**; only opaque `supplierId` crosses this boundary.

## 20. Follow-up Items

- SUPPLIER-BASE contract/mock owned by MOD-0140 is published and frozen: `docs/analysis/contracts/supplier.openapi.yaml` (x-status FROZEN, `c8badff96`, 2026-09-15), offering `listSuppliers`, `getSupplier` and `validateSuppliers`. What remains open is the authority to consume it — DC-02, AWAITING-CT per the 2026-10-05 CT ruling — not the contract's existence.
- ~~Reconcile MOD-0147 ownership in domain-config and central records~~ — done 2026-10-19 (DC-01 governance alignment).
- Separate permission/gateway integration WP after endpoints exist.
- Future UI pack revision if an operator surface is approved. **D-17:** written as §22 (2026-12-04).
- **D-17 follow-ups:** visible record code (RCS-001; WW-9: a separate revision); the `listSuppliers` cursor fix in MOD-0140
  (WW-6, ZZ-1: a separate MOD-0140 job, a DL-4 go-live gate, not an entry gate; XMC-001); the module role template `SupplierEvaluator` (WW-7, YY-7: approved by Ali, written by the Auth tower;
  §22.14 RT); a summary endpoint for band cards (OO-4: not now).
- G5 cross-module verification with MOD-0148 and the MVP-6 logistics/planning feedback flow.

## 21. Audited Events

AUD-001 (`audit-trail-standard.md`). The evaluation commands use **path b, trail `supplychain-merkezi-iletim`** (the
service's central forwarder, ledger `tests/architecture/audit-ledger/Diten.SupplyChainService.md`), **valid: PR #198 merged
2026-10-23** (§0.0 code condition (2) met). The risk commands keep the dependency note until the risk part.
No command here is K2 class.

| Komut | Olay adi | Nesne (tur) | Yol | Onceki/sonraki ya da degisen alanlar | Istisna sinifi + gerekce |
|---|---|---|---|---|---|
| CreateSupplierEvaluationCommand | supplier-evaluation.created | SupplierEvaluation | b — supplychain-merkezi-iletim (PR #198 main'de) | AfterState: SupplierId, PeriodStart, PeriodEnd, Metrics, OverallScore, RiskLevel | — |
| SubmitSupplierEvaluationCommand | supplier-evaluation.published | SupplierEvaluation → SupplierScorecard | b — supplychain-merkezi-iletim (PR #198 main'de) | Before/After: Status; AfterState: ScorecardId, OverallScore | — |
| RegisterSupplierRiskCommand | supplier-risk.registered | SupplierRisk | — (bagimlilik: SupplyChain izi) | AfterState: SupplierId, Category, Level, Status, SourceType, SourceId | — |
| ChangeSupplierRiskStatusCommand | supplier-risk.status-changed | SupplierRisk | — (bagimlilik: SupplyChain izi) | Before/After: Status, Level, ResolvedAt | — |

Not recorded: no credential or token is part of these commands. Free text may carry personal or sensitive data, so the
audit record keeps its **length and SHA-256, not the text**: in v1 the evaluation `notes` (max 2000, create) and the submit
`comment` (max 1000); with the risk part `Summary` (max 1000) and `resolutionNote` (max 2000). The business record keeps the
text under `supplychain.supplier-performance.read`. (The central forwarder records no request body at all; this line binds
any module-local trail.)

**D-17:** no new write command (§22.9). The §22.5 E-6 rule refuses a submit before anything is written; the list
export is a read and is not audited.

## 22. Tedarikçi karnesi ekranı — D-17 (DL-3 ve DL-4)

> **Revizyon D-17 (2026-12-04).** D-17 = K-168, K-169, K-170 ("Tedarikçi karnesi ekranı; önce Gateway rotası (integration-agent) ve
> izin tanımı"; `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:56`; düzeltme sırası Z-1,
> `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-04.md`). Sahip kararları (Beste): MM-1 (MOD-0147 merkeze alındı,
> `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-08.md`), NN-6…NN-9 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-09.md`),
> OO-1…OO-13 = BRIEF Q-1…Q-13 yanıtları (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-10.md`, bağlayıcı), LL-3, LL-4, LL-5
> (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-07.md`); D-17b: WW-1…WW-12
> (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-06.md`); D-17c: XX-1, XX-2
> (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-07.md`); D-17d: YY-2, YY-4, YY-7
> (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md`); D-17e: inceleme `docs/records/reviews/MOD-0147/2026-12-04-fd8d4546.md`
> (F-1…F-9) ve ZZ-1, ZZ-4, ZZ-5 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-09.md`). Ekran tanımı: BRIEF
> `execution/domains/supply-chain-execution/work-packs/mockups/supplier-performance/BRIEF-MOD-0147-supplier-scorecard.md` ve tek dosyalık
> mockup `MOD-0147-supplier-scorecard-mockup.html` (6 ekran: karne listesi, karne detayı, değerlendirme listesi, değerlendirme detayı,
> yeni değerlendirme paneli, durum örnekleri). Karar taslağı `mod0147-d17-supplier-scorecard-ui-owner-decision-01-DRAFT.md` CT'nindir; bu
> bölüm onu değiştirmez. Karar kayıtları 2026-12-03 (07…10) ve 2026-12-02 (09), BRIEF, mockup ve taslak CT çalışma ağacında izlenir,
> `origin/main`'de henüz yoktur; paketle aynı belge PR'ıyla `main`'e girer. Kod gerçekleri `origin/main` `600d5ec27` üzerinde ölçüldü;
> `origin/main` `e00c3f903`'e ilerlediğinde ölçülen yollar değişmemişti (2026-12-04). **Kod izni değildir:** bu revizyonun bağımsız
> incelemesi (CT-APR-02), sürüme bağlı CT-APR-01 satırı (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP, NN-9) ve 22.10 kapıları
> gerekir. **[Çıkarım]** işaretli cümleler koddan çıkarımdır, canlı ölçüm değildir.

### 22.0 Kararlar, künye ve onayın kapsamı

| Karar | Özü | Bu bölümde |
|---|---|---|
| Z-1 | D-17 düzeltme sırasında 7. grupta (D-07, D-09, D-17, D-06) | 22.10 |
| LL-3 | CT taslak hazırlar, Beste onaylar; sonra yeni paket revizyonu, bağımsız inceleme ve Ali (GMG-ERP) onay satırı | 22.0, 22.10 |
| LL-4 | Yeni kod işleri var olan kod kuyruğunun, hat birleştirmesinin ve MOD-0182 DL-4 FIX-01'in arkasına girer | 22.10 |
| LL-5 | MOD-0147 sahipliği sorulmuştu; MM-1 ile kapandı | künye |
| MM-1 | MOD-0147 sahipliği merkeze (Beste) alındı (MOD-0148 emsali); önceki ready-for-dev ve `approvals.tsv:25` geçerli kalır | künye, 22.11 |
| NN-6 | MOD-0140 sahipliği bizde | 22.10, 22.11 (O-147-6) |
| NN-7 | Seçenek B: revizyon şimdi; kod etkinleştirme kapıları kapanınca, DL-3 etkinleştirme → DL-4 tam v1 ekranı | 22.1, dilim tablosu |
| NN-8 | Mockup ve BRIEF revizyondan önce, CT hazırlar (yapıldı) | 22.3 |
| NN-9 | Yeni onay satırı: yazan `bestepullukcu-alt`, onaylayan Ali (GMG-ERP) | 22.0, 22.10 |
| OO-1…OO-13 | BRIEF Q-1…Q-13 yanıtları | 22.12 (izlenebilirlik), 22.2…22.5 |
| WW-1…WW-12 | D-17 açık sorularının (O-147-1…O-147-15) sahip yanıtları, 2026-12-04 (06); O-147-10 açık | 22.11, 22.14, 22.15 |
| XX-1 | Şirket okuma izni olmayan okuyucu: tek açıklama, liste gösterilmez; §0.5 3b değişmez; WW-5'in "liste çalışır" kısmı düşer (Beste) | KU-3, KA-7, 22.11 |
| XX-2 | Sözleşme halefi 1.1.0, küçük sürüm gerekçeli istisna; 422 `SUBMITTED_AT_IN_FUTURE` kalır (merkez CT, WW-8) | 22.5, 22.10, 22.11 |
| YY-2 | Rol şablonu yalnız modülün kendi izinlerini verir; başka modüllerin anahtarlarını yönetici elle atar (Ali) | 22.14, KU-3 |
| ZZ-1 | MOD-0140 imleç düzeltmesi yalnız DL-4'ün canlıya çıkış kapısıdır; geliştirme beklemez; kapanma ölçütü düzeltme işinin kanıt testi (Beste) | KU-10, 22.7 |
| ZZ-4 | Dışa aktarma: ortak 50 000 sınırı, 413 `EXPORT_TOO_LARGE`, ortak `ListExportWriter`, `format` ve `columns` MOD-0185 LU-25 gibi (CT) | KU-9, KA-11 |
| ZZ-5 | `SupplierEvaluator` tam olarak üç anahtar; `.risk-manage` yok; YY-2 ve YY-7'den türetildi, Auth kulesine bu satırla bildirilir (CT) | 22.14 |
| YY-4, YY-7 | `SupplierEvaluator` ("Tedarikçi değerlendirme"); Ali onayladı; Auth kulesi sırası `LoadPlanner` → `SupplierEvaluator`, ikisi de Auth'taki mevcut iki işten sonra; ön koşul anahtarların MOD-0147 manifestinde tanımlanması (DL-3) | 22.14, 22.10, 22.11 |

**XX-1 yorumu (F-3).** "Liste gösterilmez" şudur: `.read` olup `mdm.legal-entities.read` olmayan kullanıcıya dört sayfada liste,
süzgeç, dışa aktarma, oluşturma öğesi ve iskelet çizilmez, sayfa servise liste ya da detay isteği göndermez ve yerinde tek açıklama
durur (KU-3, KA-7).

**Künye.** `status: ready-for-dev` korunur ve `approval_status: pending` eklenir (S-49: onay satırı künyesi `ready-for-dev` olan sürüme
yazılır; `draft` künyede `scripts/pack_approval.py:1511` uyarısı çıkar ve satır kodu yetkilendirmez, `scripts/pack_approval.py:1541`;
MOD-0185 r3 / r4 ve MOD-0186 r11 / r12 emsali). Kod kapısı künye değil, bu sürüme bağlı onay satırıdır. Ekran künyesi: `shell: tenant`,
`golden_reference: slim`, `form_field_count: 7` (yeni değerlendirme formundaki modül alanları: tedarikçi, ay, dört metrik değeri, not;
"Veri var" anahtarları metrik satırının parçasıdır, ayrı alan sayılmaz), `data_mode: server` ve ekran başına `screens:` (22.3 KU-5,
KU-6). `shell`, `golden_reference`, `data_mode` ve `form_field_count` yalnız D-17 ekranları içindir; DL-1 ve DL-2 arka ucu değişmez.

**Onayın kapsamı.** Bu revizyonun CT-APR-01 satırı bu baytlara bağlanır ve DL-3 ile DL-4'ü kapsar. DL-1 ve DL-2'nin kuralları ve kabul
ölçütleri bayt bayt aynıdır; o bölümlere yalnız "D-17" diye başlayan notlar eklendi (22.13). DL-1 ve DL-2 kodu `main`'dedir (mock
üzerinde kabul, `docs/records/acceptance-reports/2026-11/mvp6-q502-q505-01/CT-DISPOSITION.md`). `approvals.tsv:25` satırı (`f1c951bc…`)
önceki baytlara bağlı kalır; yeni satırın notu açık sorudur (O-147-10).

### 22.1 Kapsam

| Dilim | Kapsamda | Kapsam dışı |
|---|---|---|
| DL-3 etkinleştirme | MOD-0147 manifest sağlayıcısı (sayfasız, üç izin anahtarı), `AddSingleton`, `KnownWithoutProvider` girdisinin kaldırılması, rol ekranı satır adı (7 dil), Gateway rotası (ayrı `integration-agent` iş paketi), canlı kanıt | Menü girdisi ve sayfalar (DL-4), ekran, Auth rol şablonu (WW-7: ayrı kapılı alt madde RT, 22.14), `.risk-manage` |
| DL-4 ekran | Sözleşme halefinin D-17 ekleri (22.5 E-1, E-3…E-9) ve servis değişiklikleri; Web: iki liste sayfası, iki detay sayfası, yeni değerlendirme paneli, gönderme penceresi, hızlı bakış, sunucu tarafı dışa aktarma, tedarikçi adı okuması, manifest sayfaları, menü, sayfa yardımı, 7 dil | Risk kayıtları ve risk ekranı (MOD-0216 TPRM sonrası), v1.1 hesaplanan metrikler, bant özet kartları (OO-4), yeni metrik (OO-12), görünen kayıt kodu (WW-9: ayrı revizyon), düzenleme, silme, iptal, düzeltme, toplu işlem |

### 22.2 Etkinleştirme kuralları (DL-3)

| # | Kural |
|---|---|
| EN-1 | **Sağlayıcı.** Yeni `SupplierPerformanceManifestProvider` (`Api/ModuleRegistration/`; emsal `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/CarrierManagementManifestProvider.cs:11-39`). `ModuleCode` = `supplier-performance-risk`, yani `SupplyChainCentralAudit.SupplierPerformanceModule` (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Common/SupplyChainCentralAudit.cs:28-29`); `Domain` = `Procurement` (menü grubu Satın Alma, OO-11; Blueprint yeri P2P, paket başı DC-01; WW-1); `Service` diğer SupplyChain sağlayıcılarıyla aynı; `IsTenantAssignable: true`. DL-3'te **`Pages: []`** (emsal `services/Diten.PlanningService/src/Diten.PlanningService.Api/ModuleRegistration/MrpManifestProvider.cs:16`) ve üç anahtar `ApiPermissions` olarak bildirilir: `supplychain.supplier-performance.read`, `.evaluate`, `.publish` (emsal `services/Diten.ProcurementService/src/Diten.ProcurementService.Api/ModuleRegistration/SupplierOnboardingManifestProvider.cs:42-46`). `.risk-manage` bildirilmez (uygulanan bir uç yok). Neden sayfasız: menü yalnız görünür sayfası olan modülü çizer (`services/Diten.Platform/src/Diten.Platform.Application/Features/Navigation/Handlers/GetTenantNavigationMenuQueryHandler.cs:16-17`); DL-4'ten önce menüde ölü bağlantı olmaz ve guard'ın "gezinme anahtarları ekranla gelir" kuralı (`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs:24-27`) korunur. Sayfalar ve eylemler DL-4'te eklenir (KU-2). |
| EN-2 | **Kompozisyon.** `Program.cs`'e bir `AddSingleton<IModuleManifestProvider, SupplierPerformanceManifestProvider>()` satırı, diğer sağlayıcıların yanına (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:148-163`). Anahtarların ve kompozisyonun tek yazıcısı D2 kuralıdır (§0.0, §14); yazıcı merkez CT'dir (WW-8). |
| EN-3 | **CI koruması.** `KnownWithoutProvider` içindeki `supplier-performance` girdisi silinir (`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs:33-34`); girdi kendini geçersiz kılar, sağlayıcı geldiğinde kalırsa test kızarır. `SupplyChainCentralAudit.cs:28`'deki "no manifest provider yet" yorumu güncellenir; sabitin değeri değişmez. |
| EN-4 | **Ev deseni.** Denetleyici bugün modüle özel özniteliği kullanır (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/SupplierPerformance/SupplierPerformanceController.cs:20-44`; `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/SupplierPerformance/SupplierPerformancePermissionAttribute.cs:13-14`). Ev `[HasPermission]` desenine geçiren `5b855c675` (2026-11-25) yalnız `feature/sce/mod-0173-inventory-ledger-valuation` hattındadır, `origin/main`'de ve CT HEAD'inde yoktur. DL-3 o değişikliğin bulunduğu hatta başlar (22.10); DL-3 onu yeniden yazmaz. |
| EN-5 | **Rol ekranı.** Fiiller hazır: `publish` ve `evaluate` aileleri (`frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js:54`, `:57`), köprü (`frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:198`, `:205`) ve `ActionVerb_Publish` / `ActionVerb_Evaluate` 7 dilde dolu (`frontend/Diten.Web/Resources/Views/Governance/RoleAssignments/RoleAssignmentsIndex.en.resx:84`, `:93`; yedi dil sayıldı). Satır adı için `SharedResource` 7 dilde bir `Perm.Entity.{KOD}` girdisi eklenir (`docs/roadmap/backlog/role-permission-label-ledger.md` kuralı); **[Çıkarım]** KOD `SUPPLIERPERFORMANCE`'tır, son kodu üretimdeki `PermLabel.split` verir ve `frontend/Diten.Web/tests/role-assignments-label-ledger.test.js` ölçer. Defter tavanı değişmez. |
| EN-6 | **Gateway (ayrı `integration-agent` iş paketi).** Bugün `ocelot.json`'da `supplier-performance` yok (tedarikçi rotaları `gateway/Diten.ApiGateway/ocelot.json:610-638`). Eklenecek: Upstream `/api/supplier-performance/{everything}` → Downstream aynı yol, SupplyChain Service (5066), yöntemler GET, POST, OPTIONS. Bu paket `ocelot.json`'a yazmaz (§15). |
| EN-7 | **Atama.** İzinler Roller → İzinler ekranından verilir; varsayılan rol şablonu değişmez (§14). SupplyChain modülleri Admin taban listesinde değildir (`services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs:66`); anahtarlar kiracıya modül ataması (entitlement) ile gelir. Canlı turda kiracıya MOD-0147 ataması bir adımdır (EA-7). Elle atama geçerli kalır; modül rol şablonu ayrıca gelir (WW-7: ayrı kapılı alt madde RT, 22.14). |
| EN-8 | **Sonuç.** DL-3'ten sonra uçlar Gateway üzerinden izni olan çağırana açıktır; ekran ve menü DL-4 ile gelir. §0.0 etkinleştirme kapıları DL-3'ün giriş kapısıdır (22.10). |

### 22.3 Ekran kuralları (DL-4)

| # | Kural |
|---|---|
| KU-1 | **Yüzey (OO-11).** İki ayrı sayfa, sekme değil: `/SupplyChain/SupplierScorecards` (Karneler) ve `/SupplyChain/SupplierEvaluations` (Değerlendirmeler); detaylar `/SupplyChain/SupplierScorecards/Details/{scorecardId:guid}` ve `/SupplyChain/SupplierEvaluations/Details/{evaluationId:guid}` (`Details/{id:guid}` deseni: `frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs:57`). Web adaptörleri `SupplyChainSupplierScorecardsController` ve `SupplyChainSupplierEvaluationsController`; Gateway yolu `/api/supplier-performance` (§15). Her `.cshtml`'de `Layout = "_LayoutTenantShell"` açıkça yazılır. Golden Slim; **beyan edilen farklar:** iki `Details.cshtml` (emsal MOD-0186, `frontend/Diten.Web/Views/SupplyChain/Returns/Details.cshtml:6-10`), Karneler'de `_CreateEditOffcanvas.cshtml` yok (karne yalnız gönderimle doğar), Değerlendirmeler'de `_SubmitDialog.cshtml`. Toplu işlem yok (`HasSelection = false`). |
| KU-2 | **Manifest ve menü (OO-11).** DL-4, EN-1 sağlayıcısına sayfaları ekler: `SUPPLIER_SCORECARDS` (List, menüde, `.read`, sıra 10), `SUPPLIER_EVALUATIONS` (List, menüde, `.read`, sıra 20; eylemler `CREATE` → `.evaluate` araç çubuğu, `SUBMIT` → `.publish` satır), `SUPPLIER_SCORECARD_DETAILS` ve `SUPPLIER_EVALUATION_DETAILS` (Detail, menüde değil). Menü anahtarları 7 dilde `SharedResource`'ta: `Nav.Module.SUPPLIERPERFORMANCERISK`, `Nav.Page.SUPPLIERSCORECARDS`, `Nav.Page.SUPPLIEREVALUATIONS` (`frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs` ölçer). Alan grubu var: `Nav.Domain.PROCUREMENT` = "Satın Alma" (`frontend/Diten.Web/Resources/SharedResource.tr.resx:1056`). **[Çıkarım]** Menü modeli alan → modül → sayfadır (`GetTenantNavigationMenuQueryHandler.cs`); başka modülün sayfası "Tedarikçiler" modülünün (`procurement-suppliers`, `SupplierOnboardingManifestProvider.cs:15-35`) altına giremez. İki girdi Satın Alma grubunda, "Tedarikçiler"in yanında "Tedarikçi Performansı" modülü altında görünür (WW-1). |
| KU-3 | **UAS-001 sayfa kapısı.** `.read` yoksa dört sayfada yalnız `_AccessDenied` çizilir (emsal `frontend/Diten.Web/Views/SupplyChain/Returns/Details.cshtml:16-20`); başlık, süzgeç, tablo, iskelet, düğme yok; yönlendirme yok. **Şirket okuma izni (WW-5, XX-1).** Okumalar dahil her istek şirketi MDM'e çağıranın token'ıyla sorar (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/SupplierPerformance/SupplierPerformanceContextMiddleware.cs:94-97`); MDM 403'ü 503 `DEPENDENCY_UNAVAILABLE` olur (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Common/MdmLegalEntityScopeValidator.cs:55-58`). Karar (XX-1): `.read` olup `mdm.legal-entities.read` olmayan kullanıcı dört sayfada da **tek açıklama** görür (anahtar `CompanyReadMissing`, eksik izni adıyla söyler; bir kez, sayfanın içerik alanında); **liste gösterilmez**: tablo, süzgeç, dışa aktarma, "Yeni değerlendirme", iskelet ve hata bildirimi (tost) çizilmez ve sayfa liste ya da detay isteği yapmaz. Karar sunucuda verilir (Razor'da izin anlık görüntüsü, `Perms.Has`); tarayıcıda 503 beklenip sonra gizlenmez. §0.5 3b (DL-1) değişmez; WW-5'in "liste çalışır" kısmı XX-1 ile düştü. `mdm.legal-entities.read` elle atanır; rol şablonu onu vermez (YY-2, 22.14). |
| KU-4 | **Eylem görünürlüğü (OO-13, OO-1).** "Yeni değerlendirme" (araç çubuğu ve boş liste bağlantısı) ve `_CreateEditOffcanvas` yalnız `.evaluate` ∧ `procurement.suppliers.read` ∧ `mdm.legal-entities.read` varken sunucuda çizilir. Gerekçe: seçici `listSuppliers`'ı okur ve o uç `procurement.suppliers.read` ister (`services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/SuppliersController.cs:98-99`); uygunluk ucu `procurement.suppliers.eligibility.read` **ya da** `procurement.suppliers.read` kabul eder (`:51-52`), bu yüzden ikincisi iki okumayı da karşılar. "Gönder" ve `_SubmitDialog` yalnız `.publish` ile çizilir. Pasif düğme yok: çizilmez. Ekran denetimi güvenlik değildir; servis yine 403 / 503 döner (§0.0). |
| KU-5 | **Karneler listesi (OO-2, OO-3, OO-4).** Sütunlar: tedarikçi (kod + ad, KU-8), dönem (ay adı, kullanıcının dili), genel puan (iki ondalık, kullanıcının sayı biçimi), risk bandı rozeti (metin + renk; yalnız renk değil), metrik sayısı (n / 4), yayın zamanı, karne no (opak `scorecardId`, LTR). Süzgeçler yalnız sözleşmedekiler: tedarikçi (`supplierId`, kanonik kod tam eşleşme), dönem başlangıç / bitiş, risk bandı (`docs/analysis/contracts/supplier-performance.openapi.yaml:139-143`). Bant özet kartı yok (OO-4). Satır eylemleri: Hızlı bakış (`_DetailsQuickView`, Golden Slim) ve Aç (detay). Veri modu `server` (E-1); serbest metin araması yok, sözleşmede yok (`searching: false`, emsal `frontend/Diten.Web/wwwroot/assets/js/Inventory/StockLedger/index.js:250-251`); varsayılan sıra dönem azalan: adaptör ilk yüklemede ve sıra seçilmemişken servise açıkça `orderBy=periodStart&orderDir=desc` gönderir; servisin parametresiz sırası (artan, E-8) ekranın varsayılanı değildir (F-9). |
| KU-6 | **Değerlendirmeler listesi (OO-5).** Sütunlar: değerlendirme no, tedarikçi, dönem, durum rozeti, genel puan, risk bandı, sürüm. Süzgeçler: tedarikçi, durum, dönem başlangıç / bitiş (`supplier-performance.openapi.yaml:35-42`). Durum süzgecinde `DRAFT`, `PUBLISHED` **ve `CANCELLED`** ("İptal edildi") seçilebilir (OO-5); v1 `CANCELLED` üretmez (§0.2), seçilince liste boş döner, ekran ayrıca açıklama yazmaz. Satır: Hızlı bakış, Aç; taslak satırında Gönder (KU-4). Veri modu `server`: sözleşmede `page` / `pageSize` var (`:41-42`); sıra E-8 ile; varsayılan sıra dönem azalan, adaptör açıkça `orderBy=periodStart&orderDir=desc` gönderir (F-9). |
| KU-7 | **Liste adaptörü.** `GET /SupplyChain/SupplierScorecards/api` ve `GET /SupplyChain/SupplierEvaluations/api`, `[JsonAdapterEndpoint]`. Sıra: `.read` yoksa 403, Gateway çağrısı yok; `start` ≥ 0, `length` 1…200 ve `start`, `length`'in katı değilse 400; `orderBy` beyaz liste dışıysa ya da `orderDir` asc / desc değilse 400; boş olmayan `search` 400 (sözleşmede arama yok). Çeviri `page = start / length + 1`, `pageSize = length` (Shipments emsali `SupplyChainShipmentsController.cs:81-87`). Şirket sayfanın `?legalEntityId=` değerinden (`:64`); token ve `X-Tenant-Id` yalnız oturumun imzalı taleplerinden; `X-Correlation-Id` yoksa adaptör üretir (`:128`). Cevap fabrikanın biçimi: `{ data: { items, total, filteredTotal } }` + `draw` (`.antigravity/rules/frontend-datatable-template.md:85-96`). Servis hata kodu değişmeden sayfaya döner; sayfa koda göre dallanır, metne göre değil. |
| KU-8 | **Tedarikçi adı (OO-2).** Adaptör adı `getSupplier` ile okur (`GET /api/suppliers/{supplierId}`, `SuppliersController.cs:110-111`; Gateway `ocelot.json:630-638`), çağıranın token'ı ve aynı şirketle; istek başına her farklı `supplierId` için en çok bir çağrı. Kullanıcıda `procurement.suppliers.read` yoksa hiç çağrı yapılmaz, yalnız kod görünür. 404 / 403 / 503 / zaman aşımı → yalnız kod + yerelleştirilmiş "ad okunamadı" ipucu. Ad SupplyChain'e gönderilmez, kayda yazılmaz, istekler arası saklanmaz (§2, §4). Detay sayfaları ve dışa aktarma aynı kuralla. |
| KU-9 | **Dışa aktarma (OO-3, WW-2, ZZ-4).** **İki listede de** (Karneler ve Değerlendirmeler), **CSV + Excel** (MOD-0185 VV-1 emsali). Uç Web adaptörünündür: `GET /SupplyChain/SupplierScorecards/api/export` ve `GET /SupplyChain/SupplierEvaluations/api/export`, `[JsonAdapterEndpoint]`; servise dışa aktarma ucu eklenmez (E-2). **Tek kaynak:** ortak yapı bloğu `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.ListExport/` (Web projesi bağlı: `frontend/Diten.Web/Diten.Web.csproj:23`) — biçim `ListExportContract.TryParseFormat` (`ListExportContract.cs:44`), kültür `ResolveCulture`, dosya adı `FileName`, kodlar `:33-35`; sütun beyaz listesi `ListExportColumnSet.TryResolve` (`ListExportColumnSet.cs:50`); yazıcı `ListExportWriter.Write`. Web adaptörü emsali `frontend/Diten.Web/Controllers/CRM/PotentialThresholdsController.cs:114-134`. **`format` ve `columns` MOD-0185 LU-25 gibidir** (`execution/domains/supply-chain-execution/module-packs/MOD-0185-routing-load-planning.md` LU-25 ve LUC-25): `format` yoksa `csv`, `xlsx` da verilir, başka değer → 400 `EXPORT_FORMAT_INVALID`; `columns` görünen sütun anahtarları, ekran sırasıyla, virgülle ya da tekrarla; yoksa listenin bütün sütunları; beyaz liste dışı anahtar → 400 `EXPORT_COLUMNS_INVALID` (sessizce atlanmaz). Beyaz liste, liste satırının alanlarıdır: Karneler `supplierId`, `supplierName`, `period`, `overallScore`, `riskLevel`, `metricCount`, `publishedAt`, `scorecardId`; Değerlendirmeler `evaluationId`, `supplierId`, `supplierName`, `period`, `status`, `overallScore`, `riskLevel`, `version`. Shipments emsali biçimsiz isteği 400'le reddeder (`frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs:124`); bu pakette LU-25 izlenir (ZZ-4). **Sorgu = liste sorgusu:** listenin kendi süzgeçleri ve `orderBy` / `orderDir`'i, aynı doğrulamayla (KU-7, E-8); `start`, `length`, `page`, `pageSize` dışa aktarmada parametre değildir → 400 `INVALID_REQUEST`. **Satır sınırı ortak 50 000** (`ListExportContract.cs:31` `MaxRows = 50_000`): adaptör önce ilk servis sayfasını (`pageSize=200`) okur ve `total`'a bakar (E-1); 50 000'den fazlaysa 413 `EXPORT_TOO_LARGE`, dosya yok, başka sayfa okunmaz; değilse eşleşen bütün satırları sayfa sayfa okur, aynı süzgeç ve sırayla (kesilmiş dosya yok). **Dosya:** yalnız `ListExportWriter.Write`: CSV RFC 4180, UTF-8 BOM, `text/csv; charset=utf-8`; XLSX aynı yazıcının XLSX dalı; ad `ListExportContract.FileName` ile (`supplier-scorecards-…`, `supplier-evaluations-…`). **Formül enjeksiyonu:** tedarikçi adı MOD-0140'tan gelen kullanıcı metnidir; CSV'de `=`, `+`, `-`, `@` önekli hücre yazıcının `NeutralizeFormula`'sıyla etkisizleşir (`ListExportWriter.cs:79`, `:88-90`), XLSX'te bütün hücreler metindir (`:62`); adaptör hücreyi kendisi yazmaz. Başlık, durum ve bant metinleri isteğin kültüründe ve ekranla aynı resx'ten (`frontend/Diten.Web/tests/list-export-labels-match-screen.test.js`); tedarikçi adları KU-8 ile; izin `.read`, yoksa 403 ve Gateway çağrısı yok. 413 iletisi `ErrExportTooLarge` (7 dil, KU-18). Sunucu modundaki iki liste de sunucu dışa aktarmasını beyan eder (`.antigravity/rules/frontend-datatable-template.md:128-130`). |
| KU-10 | **Yeni değerlendirme formu** (`_CreateEditOffcanvas.cshtml`, yalnız oluşturma). (1) **Tedarikçi** (OO-1): seçici `listSuppliers`'tan (`GET /api/suppliers`, adaptör üzerinden; Gateway `ocelot.json:610-618`; `docs/analysis/contracts/supplier.openapi.yaml:43-49`). 1.4.0'da bu liste çağıranın şirketinin ilişkileridir (`services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Supplier/Handlers/QueryHandlers/SupplierQueryHandlers.cs:8`); Active, OnHold, Blocked, Inactive hepsi seçilebilir, her seçenekte yerelleştirilmiş durum etiketi, durum seçimi engellemez (§0.0 D2 Q1/Q2). Değer kanonik `SUP-` kodudur; eski kod yazılamaz. İmleç (`nextCursor`) izlenir; 50'den fazla tedarikçide imleç kusuru MOD-0140'ta ayrı işle düzeltilir (WW-6, ZZ-1: DL-4'ün canlıya çıkış kapısı, giriş kapısı değil; 22.7 sonu). (2) **Ay**: ay seçici → `periodStart` ayın ilk günü, `periodEnd` son günü (UTC). (3) **Metrikler**: dört sabit satır `OTD`, `QTY_ACC`, `QUAL_ACC`, `INV_MATCH`; her satırda "Veri var" anahtarı, değer (0…100, en çok 4 ondalık; kullanıcının ondalık ayırıcısı kabul, nokta ile gönderilir), ağırlık 25 salt okunur, formül ipucu (resx'ten). (4) **Not** (≤ 2000; kişisel veri yazılmaması ipucu, §21). En az 3 metrik, tedarikçi ve ay geçerli olmadan "Oluştur" pasif ve nedeni yazılı. |
| KU-11 | **Puan önizlemesi (OO-9).** Panelde "Önizleme" etiketli genel puan ve bant, "Kesin puan ve bant sunucudan gelir" notuyla. Hesap §0.0 ile aynıdır: tek bölme, yarıya-çift iki ondalık; bant `Σ(değer × 25) ≥ eşik × Σ(25)` ile, bölmeden; kayan nokta yok (değerler 10⁴ ile ölçeklenmiş tam sayılarla). Önizleme gönderilmez; taslak oluşunca ekranda sunucunun değeri görünür. |
| KU-12 | **Niyet ve hata eşlemesi (oluşturma; OO-10).** `Idempotency-Key` ve `X-Correlation-Id` form açılınca üretilir, yeniden denemede aynı kalır; form kapanıp açılınca yenilenir (§0.5). 201 ve 200 (yeniden gönderim) → bildirim + değerlendirme detayı. 404 `UNKNOWN_SUPPLIER` → "Tedarikçi bulunamadı ya da bu şirketle ilişkisi yok" (yabancı kiracı / şirket ayrımı yok). 422 `details.code` = `SUPPLIER_CODE_NOT_CANONICAL` → eski kod iletisi. 422 `BUSINESS_RULE_VIOLATION` → metrik / dönem kuralı. 409 `DUPLICATE_EVALUATION` → ileti + "Mevcut değerlendirmeyi aç" bağlantısı, hedef `error.details.existingEvaluationId` (E-5); bağlantı yalnız `.read` varken çizilir. 409 `IDEMPOTENCY_KEY_REUSED` → form durur, girdiler korunur. 403 `FORBIDDEN`. 503 `SUPPLIER_BASE_UNAVAILABLE`, `DEPENDENCY_UNAVAILABLE`, `PERSISTENCE_UNAVAILABLE` → "kayıt oluşturulmadı / sonuç bilinmiyor, aynı işlemi tekrar deneyin" (aynı anahtar). 400 → geçersiz istek. Her iletide destek kodu (`correlationId`). |
| KU-13 | **Gönderme penceresi (`_SubmitDialog.cshtml`; OO-8).** Metin: gönderilince karne yayınlanır ve değiştirilemez. `submittedAt` tarih-saat alanını **kullanıcı seçer**: varsayılan pencerenin açıldığı an (kullanıcının saati, saat dilimi yanında yazılı), aynı an UTC olarak gider; geçmiş seçilebilir, alt sınır yok; **gelecek yasak, 5 dakika pay (WW-3)**: seçilen an tarayıcı saatinden 5 dakikadan fazla ilerideyse ekran istek göndermeden alanda iletiyle reddeder (tam 5 dakika kabul); servis aynı payı sunucu saatiyle uygular (E-6). `comment` ≤ 1000, isteğe bağlı. `If-Match` = ekrandaki `version`; pencere başına anahtar ve korelasyon. 200 → "Karne yayınlandı" + karne bağlantısı; 409 `VERSION_CONFLICT` → "kayıt değişti, yenileyin"; 422 yaşam döngüsü → "yalnız taslak gönderilebilir" + yenileme; 422 E-6 → alanda ileti; 404 `UNKNOWN_EVALUATION` → "Kayıt bulunamadı"; 409 `IDEMPOTENCY_KEY_REUSED` → KU-12 gibi. |
| KU-14 | **Karne detayı (OO-6, OO-12).** Başlık: tedarikçi kodu + adı (KU-8), dönem, bant rozeti, genel puan, "Yayınlandı" ve yayın zamanı. Metrik tablosu dört satırı hep gösterir; `metrics[]`'te olmayan metrik "Bu dönemde veri yok" yazar (§0.0: yokluk işarettir); ağırlık 25; formül ipucu. Bant açıklaması: 90,00 görünen bir puanın Orta olabileceği notuyla (§0.0 örnek tablosu). Değişmezlik notu. "Kayıt" kartı: karne no, puanlama politikası sürümü yanıttaki alandan (E-3; sabit metin yazılmaz), kaynak değerlendirme bağlantısı (`evaluationId`, OO-12 b). **Önceki dönem karneleri (OO-12 a):** var olan `listSupplierScorecards`, `supplierId` = bu tedarikçi, `periodTo` = bu dönemin başından önceki gün, `orderBy=periodStart&orderDir=desc`, `pageSize=12` (WW-11); açık karne listede olmaz; yeni uç yok; kayıt yoksa "Bu tedarikçinin başka yayınlanmış karnesi yok". |
| KU-15 | **Değerlendirme detayı (OO-7, OO-12).** Başlık, durum çizgisi (Taslak → Yayınlandı), genel puan + bant, sürüm; metrik tablosu KU-14 gibi; "Not ve açıklama" kartı salt okunur (`notes`, `comment`; boşsa "—"; E-4); yayınlanmışsa gönderim zamanı (`submittedAt`) ve yayın zamanı (`publishedAt`) ayrı satırlarda (E-4, E-9; ilki kullanıcının beyanı, ikincisi sunucu saati — `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/SupplierPerformance/SupplierEvaluation.cs:27-28`). Taslakta Gönder (KU-4, KU-13); yayınlanmışta "İlgili karneyi aç" (`scorecardId`, E-9; OO-12 b). |
| KU-16 | **Bulunamadı ve izolasyon.** Olmayan kimlik ya da başka kiracı / şirket → servis 404 `UNKNOWN_EVALUATION` / `UNKNOWN_SCORECARD` (§0.5) → tek tip "Kayıt bulunamadı"; "başka şirkete ait" ayrımı yok. Şirket seçici değişince listeler yeniden yüklenir; açık detay o şirkette yoksa aynı ileti. Kapsam tarayıcı girdisinden seçilmez (KU-7). |
| KU-17 | **Durumlar ve erişilebilirlik.** Yükleniyor (paylaşılan iskelet), boş (liste başına metin; boş Değerlendirmeler'de oluşturma bağlantısı yalnız KU-4 izinleriyle), hata (ileti + destek kodu + "Tekrar dene"). Dört sayfada yardım paneli (UXH-001; 22.3 KU-18 anahtarları): bant tablosu, metrik formülleri, 3-of-4 kuralı. Tur yok (beş akıştan biri değil). 375 px'te sayfa yatay kaymaz; klavye ile kullanılır; açık / koyu tema. |
| KU-18 | **7 dil.** Kiracı modülü: en, tr, fr, es, zh, ar, ru; ar sağdan sola; sayı ve tarih kullanıcının kültürüyle. Metrik, bant, durum adları ve hata metinleri dahil hiçbir görünen metin sabit yazılmaz. Dosyalar: `SupplierScorecardsIndex` ve `SupplierEvaluationsIndex` resx kümeleri (her biri 7 dil, aynı anahtar kümesi), `SharedResource` (KU-2 menü anahtarları, EN-5 satır adı), `PageHelpResource` (`Help.SUPPLIERSCORECARDS.*`, `Help.SUPPLIEREVALUATIONS.*`, `Help.SUPPLIERSCORECARDDETAILS.*`, `Help.SUPPLIEREVALUATIONDETAILS.*`: `Purpose`, `Audience`, `Step{n}` + `Step{n}Title`, 1–5 adım; ilgili sayfalar `PageHelpCatalog`). Öneri anahtarlar (son liste DL-4 teslim kaydında sabitlenir): liste ve süzgeç başlıkları (`ColSupplier`, `ColPeriod`, `ColOverallScore`, `ColRiskLevel`, `ColMetricCount`, `ColPublishedAt`, `ColScorecardNo`, `ColEvaluationNo`, `ColStatus`, `ColVersion`, `FilterPeriodFrom`, `FilterPeriodTo`), `RiskLevelLow` / `Medium` / `High` / `Critical`, `StatusDraft` / `Published` / `Cancelled`, `SupplierStatusActive` / `OnHold` / `Blocked` / `Inactive`, `MetricOtd` / `QtyAcc` / `QualAcc` / `InvMatch` + `…Formula`, `MetricNoData`, `BandLegend`, `ImmutableNote`, `PolicyRevision`, `PreviousScorecards`, `PreviousScorecardsEmpty`, `SupplierNameUnavailable`, `CompanyReadMissing`, `NewEvaluation`, `MinThreeMetrics`, `PreviewLabel`, `PreviewNote`, `SubmitWarning`, `SubmittedAtHelp`, `SubmittedAtFuture`, `OpenExistingEvaluation`, `OpenScorecard`, `OpenSourceEvaluation`, `ErrExportTooLarge` ve KU-12 / KU-13 hata metinleri (`Err…`). Bir dil eksikse dilim bitmemiştir. |
| KU-19 | **Liste ekranı dokunma protokolü (BL-440).** Geliştirici iki ekran için `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module SupplierScorecards --api-profile proxy --format gaps` (ve `--module SupplierEvaluations`) koşturur; KU-1'deki beyan edilen farklar dışındaki her sapmayı numaralı listeyle sahibe sorar. Sessiz düzeltme ve sessiz atlama yok. |

### 22.4 Validation Rules (DL-4 formları ve sorguları)

| Field | Required | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| Tedarikçi (form) | Evet | Seçiciden kanonik `SUP-` kodu; serbest metin yok | Kanonik kod saklanır (§0.0 D2) | `listSuppliers`; servis uygunluğu okur (§0.0) |
| Ay | Evet | Ay → `periodStart` ilk gün, `periodEnd` son gün, UTC | Etkin dönem indeksi (§0.2) | Servis takvim ayı dışını 422 |
| Metrik değeri | 4'ten en az 3 | 0…100, ≤ 4 ondalık, nokta ile metin; ağırlık metni `25` | — | Servis 422 (§0.0) |
| `notes` | Hayır | ≤ 2000 kod noktası, yazıldığı gibi (kırpılmaz); yok = `null`, `""` ayrı (§0.5 parmak izi) | `Notes` | — |
| `submittedAt` | Evet | RFC 3339 an; geçmiş serbest, alt sınır yok; sunucu saati + 5 dakikaya kadar kabul (sınır dahil), ötesi → 422 `BUSINESS_RULE_VIOLATION` / `SUBMITTED_AT_IN_FUTURE` (E-6, WW-3) | `SubmittedAt` | Ekran: gönderimde tarayıcı saatiyle aynı pay; servis: sunucu saatiyle (`TimeProvider`) |
| `comment` | Hayır | ≤ 1000, yazıldığı gibi | `SubmitComment` | — |
| `If-Match` | Evet | Ekrandaki `version` | Koşullu güncelleme | 409 `VERSION_CONFLICT` |
| Liste sorgusu | — | `page` ≥ 1, `pageSize` 1…200 (varsayılan 1 / 50); `orderBy` beyaz liste, `orderDir` asc / desc (E-8); `periodFrom` / `periodTo` tarih; `status`, `riskLevel` enum | Sıra `_id` ile biter | Aksi 400 `INVALID_REQUEST` |

### 22.5 Sözleşme eki ve servis değişiklikleri (DL-4)

**Neden.** Dondurulmuş dosya 1.0.0'dır (`docs/analysis/contracts/supplier-performance.openapi.yaml:17-18`) ve ekranın istediği şunları taşımaz:
karne listesinde sayfalama (`:134-143`, `:472-479`), puanlama politikası sürümü (`:457-471`), değerlendirme yanıtında not, açıklama, gönderim
zamanı, karne kimliği ve yayın zamanı (`:416-430`), 409'da mevcut kaydın kimliği, iki listede sıralama, gelecek `submittedAt` kuralı
(`:441-446` yalnız `date-time` der). Servis E-3, E-4 ve E-9'un verisini zaten saklar (`SupplierEvaluation.cs:18-30`).

| # | Karar | Sözleşme | Servis | Geriye uyum |
|---|---|---|---|---|
| E-1 | OO-3 | `listSupplierScorecards`'a `page`, `pageSize` (değerlendirme listesiyle aynı: `:41-42`); `ScorecardList`'e `page`, `pageSize` | Bugün bütün satırlar döner ve `total` = dönen sayı (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/SupplierPerformance/Handlers/QueryHandlers/GetSupplierScorecardListHandler.cs:11-13`); depo sayım + atlama + sınır ile okur, `ListAsync` gibi (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/SupplierPerformance/EvaluationRepository.cs:142-153`; bugünkü `:159-165`) | **[Çıkarım]** Parametresiz çağrı bütün liste yerine ilk 50'yi alır. Ölçüm: `origin/main`'de bu ucu çağıran tek kod SupplierPerformance testleridir. Sınıf aşağıda (Sürüm) |
| E-2 | OO-3 | Değişiklik yok: dışa aktarma Web adaptörünündür (KU-9) | — | — |
| E-3 | OO-6 | `Scorecard`'a politika sürümü alanı (öneri ad `policyRevision`; iş sürümü olduğu için `version` adı kullanılmaz; son ad sözleşme yazarının) | Saklı `PolicyRevision`'dan (`SupplierEvaluation.cs:18`; oluşturmada yazılır, `CreateSupplierEvaluationHandler.cs:49`); `SupplierScorecard` kaydına alan eklenir; bugün taşımıyor (`SupplierScorecard.cs:3-9`; F-7) | Eklemeli |
| E-4 | OO-7 | `Evaluation`'a `notes`, `comment`, `submittedAt` (taslakta `null`) | `EvaluationResponse.From` saklı `Notes`, `SubmitComment`, `SubmittedAt`'i eşler (`SupplierEvaluation.cs:19`, `:28`, `:30`; bugünkü eşleme `SupplierPerformanceModels.cs:8-12`) | Eklemeli. Bir yeniden gönderim alım kaydındaki özgün gövdeyi döner (§0.5, T-0147-RP-14); DL-4'ten önce yazılmış alımların gövdesinde yeni alanlar yoktur |
| E-5 | OO-10 | 409 `DUPLICATE_EVALUATION` gövdesinde `error.details.existingEvaluationId` (409 paketin beyan ettiği bir durumdur, halef bildirir) | Depo, aynı Kiracı + şirket + kanonik tedarikçi + dönemdeki etkin değerlendirmenin kimliğini döner (bugün yalnız var / yok: `IEvaluationRepository.cs:15`); sıralı yol `CreateSupplierEvaluationHandler.cs:36-37` ve çakışma yolu `:72-75` ikisi de | Eklemeli; anahtar Kiracı + şirketi içerdiği için başka kapsamın kimliği hiç dönmez |
| E-6 | OO-8, WW-3 | Gönderimde `submittedAt` > sunucu saati + 5 dakika ise 422 `BUSINESS_RULE_VIOLATION`, `details.code` = `SUBMITTED_AT_IN_FUTURE`; tam + 5 dakika kabul. Ret kodunun gerekçesi tablonun altında | §0.5 6. aşamada; hedef, `If-Match` ve yaşam döngüsü denetimlerinden sonra; saat `TimeProvider`'dan. Yeniden gönderim (5. aşama) etkilenmez; reddedilen istek hiçbir şey yazmaz, anahtarı tüketmez | Şema-geçerli bir isteği reddeder; sınıf aşağıda (Sürüm) |
| E-7 | OO-11 | Yok (UI tanımı: KU-1, KU-2) | — | — |
| E-8 | OO-12 (CT eki), WW-4 kabul | İki listeye `orderBy` ve `orderDir`. Beyaz liste: karneler `periodStart`, `supplierId`, `overallScore`, `publishedAt`; değerlendirmeler `periodStart`, `supplierId`, `overallScore`, `status`. Dışı → 400 `INVALID_REQUEST` | Sıra her zaman `_id` ile biter; `overallScore` metin olarak saklanır (`SupplierEvaluation.cs:13`), sayısal sıralanır (iki ondalık; `100.00` > `85.00` > `9.50`); parametresiz çağrı bugünkü sırayı korur (`EvaluationRepository.cs:168`); ekranın varsayılanı (dönem azalan) adaptörde açıkça gönderilir (KU-5, KU-6; F-9) | Eklemeli |
| E-9 | OO-12 b (CT eki) | `Evaluation`'a `scorecardId` ve `publishedAt` (yayınlanana dek `null`) | Saklı `ScorecardId`, `PublishedAt`'ten (`SupplierEvaluation.cs:22-23`) | Eklemeli. Sözleşmesiz yol (karne listesini tedarikçi + dönemle aramak) iki çağrı ister; seçilmedi |

**E-6 ret kodu (WW-3; ev kuralıyla tutarlılık).** MOD-0185 aynı kuralda 400 `INVALID_REQUEST` kullandı (TT-1; kural Loads annex'inin
5. aşama doğrulayıcısında, `TransitionLoadValidator`). Bu pakette 422 önerilir: (a) bu servisin öncelik düzeninde 4. aşama yalnız
şema ve biçimdir, saatten bağımsızdır ve kullanılmış anahtar altında bile 400 verir (§0.5 "Precedence"); içerik ve politika
kuralları 6. ve 7. aşamada 422'dir (yaşam döngüsü, 3-of-4 kuralı, eski kod). Saate bağlı bir kural 4. aşamaya girerse aynı gövde
zamana göre 400 ya da 200 alır ve 400'ün "biçim hatası" anlamı bozulur. (b) 1.0.0'da `submitSupplierEvaluation` 422'yi bildirir,
400'ü bildirmez (`docs/analysis/contracts/supplier-performance.openapi.yaml:131-133`; §0.0 "Undeclared statuses"); 422 bugünkü bildirilmiş
yüzeyde kalır. (c) Ekran durum koduna değil `details.code`'a göre dallanır (KU-12); kullanıcı iki modülde aynı payı ve aynı iletiyi
görür. Hizalama seçeneği (4. aşamada 400) bu yüzden seçilmedi. **Karar: XX-2** (merkez CT, WW-8): 422 `SUBMITTED_AT_IN_FUTURE`
kalır (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-07.md`).

**Sürüm. Karar: XX-2** (merkez CT, WW-8; kayıt 22.0'da). Ölçüm (`origin/main`
`e00c3f903`): `docs/analysis/contracts/supplier-performance.openapi.yaml` 1.0.0 FROZEN (`:17-18`); dosyanın bütün dallardaki geçmişi
iki commit (`4a8d4d4b3`, `eb1306590`), ikisinde de 1.0.0; halef dosya ya da numara yok. §0.5 ve §18'in andığı halef "1.1.0"
(`IDEMPOTENCY_KEY_REUSED`, 503 kodları, başlıklar, 401 / 403 / 500 ve 404 / 400 satırları) yazılmadı; MOD-0148 numarasız bir halef
bekler (sayfalı kendi listesi, portal kodları). Satın alma sözleşmesi `docs/analysis/contracts/supplier.openapi.yaml` 1.4.0 FROZEN'dir
(`:30-31`, MOD-0140); D-17 onu değiştirmez. **Karar (XX-2):** (1) Numara **1.1.0**: §0.5 ve §18'in bildirimleri ile D-17'nin E-1, E-3…E-9
eki tek halefte. MOD-0148'in halefi daha önce `main`'e çıkarsa 1.1.0'ı o alır; D-17 bir sonraki boş küçük numarayı alır (MOD-0185
TT-5 sıra kuralı). (2) Sınıf **küçük sürüm, gerekçeli istisna** (MOD-0185 TT-4 emsali): E-3, E-4, E-5, E-8 ve E-9 eklemelidir; E-1
parametresiz karne listesini ilk 50 satıra indirir ve E-6 şema-geçerli bir isteği reddeder, ama bu uçları çağıran üretim istemcisi
yoktur. `ocelot.json`'da `supplier-performance` rotası yok ve `/api/supplier-performance` yolu `origin/main`'de yalnız servisin kendi
denetleyicisinde ve ara katmanında geçer
(`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/SupplierPerformance/SupplierPerformanceController.cs:17`,
`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/SupplierPerformance/SupplierPerformanceContextMiddleware.cs:19`).
DL-3 rotayı açar ama ekran DL-4 ile gelir; CT halefi dondururken rotayı çağıran başka istemci olmadığını yeniden ölçer, varsa sınıfı
yeniden değerlendirir. Dosya MOD-0148 ile ortaktır (`supplier-performance.openapi.yaml:20`); halef MOD-0148 işlemlerini değiştirmez.
Yama DL-4'ün servis değişikliğiyle **aynı commit'te** uygulanır (LL-1 deseni). `SupplierPerformanceErrorCodeTests` bu paketi ve sözleşmeyi okur
(`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/SupplierPerformance/SupplierPerformanceErrorCodeTests.cs:23-30`):
DL-4'ün yaydığı her yeni kod ya sözleşmede ya bu pakette ters tırnak içinde yazılı olmalıdır (`SUBMITTED_AT_IN_FUTURE` burada yazılıdır).

### 22.6 Kabul ve sabotaj (DL-3)

Servis testleri `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/`; her sabotaj üretim kodunda
yapılır ve satırını kırmızıya çevirir.

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| EA-1 | Yeni `SupplierPerformanceManifestProviderTests`: EN-1 alanları birebir; `ModuleCode` = `SupplyChainCentralAudit.SupplierPerformanceModule`; `Domain` = `Procurement`; DL-3'te `Pages` boş; `ApiPermissions` tam olarak üç anahtar | Sağlayıcıda `ModuleCode`'u değiştirmek kırmızı |
| EA-2 | Kompozisyon: sağlayıcı bir kez kayıtlı; `ModuleRegistrationHostedService` onu okur | `AddSingleton` satırını silmek kırmızı |
| EA-3 | `KnownWithoutProvider`'da `supplier-performance` yok; `Every_enforced_key_is_declared_by_its_module_provider` yeşil | Sağlayıcıdan `.publish`'i çıkarmak kırmızı (uygulanan anahtar bildirilmemiş) |
| EA-4 | Rol ekranı defter testi yeşil, tavan değişmedi; satır adı 7 dilde | Bir dilden satır adını silmek kırmızı |
| EA-5 | (`integration-agent`) `OcelotConfigurationTests` rotayı, yöntemleri ve 5066'yı ölçer | Rotayı silmek kırmızı |
| EA-6 | Ev `[HasPermission]` desen testi DL-3'ün hattında yeşil (EN-4) | Bir eylemi modül özniteliğine geri çevirmek kırmızı |
| EA-7 | Canlı (E4, Gateway 5000): §0.0'ın Natig P2 üçlüsü (uygunluk ucunda gerçek 200, 404 `UNKNOWN_SUPPLIER`, 403) kayıtlı; MOD-0147 atanmış kiracıda `.read`'li kullanıcı `GET /api/supplier-performance/scorecards` → 200, `.read`'siz → 403; menüde MOD-0147 girdisi yok | — (E4 kanıtı) |
| EA-8 | Gerileme: SupplyChain test takımı filtresiz; T-0147-V1-*, T-0147-RP-* yeşil | — |

### 22.7 Kabul ve sabotaj (DL-4)

Servis testleri `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/SupplierPerformance/`; Web testleri
`frontend/Diten.Web.Tests/` ve `frontend/Diten.Web/tests/`. Her sabotaj üretim kodunda yapılır.

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| KA-1 | E-1: `page` 0, `pageSize` 201 ya da sayı dışı → 400; `total` bütün eşleşmeler; son sayfanın ötesi → boş `items`, doğru `total` | `total`'ı dönen sayfadan hesaplamak kırmızı |
| KA-2 | E-8: beyaz liste dışı `orderBy` → 400; `overallScore` sayısal (`100.00`, `85.00`, `9.50`); eşit değerde sayfalar çakışmaz; parametresiz sıra bugünkü | `overallScore`'u metin sıralamak kırmızı; `_id` ile bitirmeyi kaldırmak sayfa çakışması testini kırmızı |
| KA-3 | E-3, E-4, E-9: alanlar saklı değerlerden; taslakta `null`; politika sürümü saklı kayıttan | Eşleyicide `ScorePolicy.Revision` sabitini yazmak başka sürümle yazılmış fikstürde kırmızı; `comment`'i `Notes`'tan eşlemek kırmızı |
| KA-4 | E-5: sıralı ve çakışma (bariyer) yolunda 409 gövdesi etkin değerlendirmenin kimliğini taşır; başka şirkette aynı tedarikçi + dönem → 201 | Kimliği şirket süzgeci olmadan aramak kırmızı |
| KA-5 | E-6 (WW-3) sınırları, sahte `TimeProvider` ile sunucu saati T: `submittedAt` = T + 4:59 → 200; T + 5:00 → 200; T + 5:01 → 422 `BUSINESS_RULE_VIOLATION` / `SUBMITTED_AT_IN_FUTURE` ve hiçbir şey yazılmaz (değerlendirme `DRAFT` kalır; alım kaydı, denetim satırı, olay yok); aynı anahtarla geçerli bir gövde sonra 200 alır (anahtar tüketilmedi); T ve geçmiş → 200; kullanılmış anahtarla farklı ve gelecek tarihli gövde → 409 `IDEMPOTENCY_KEY_REUSED` (5. aşama önce); eski `If-Match` ile T + 5:01 → 409 `VERSION_CONFLICT` (6. aşamada `If-Match` E-6'dan önce; F-6); `PUBLISHED` değerlendirmede gelecek tarih → yaşam döngüsü 422 (E-6 değil) | Payı 0 yapmak T + 4:59 satırını kırmızı; karşılaştırmayı `>=` yapmak T + 5:00 satırını kırmızı; payı 6 dakika yapmak ya da kuralı kaldırmak T + 5:01 satırını kırmızı; kuralı 5. aşamadan önceye almak 409 `IDEMPOTENCY_KEY_REUSED` satırını kırmızı; kuralı `If-Match` denetiminden önceye almak 409 `VERSION_CONFLICT` satırını kırmızı (F-6); `TimeProvider` yerine `DateTime.UtcNow` okumak sahte saatli satırları kırmızı |
| KA-6 | Sözleşme: CT yaması bayt bayt, servis değişikliğiyle aynı commit'te; örnek testleri ve `SupplierPerformanceErrorCodeTests` yeşil | CT yamasından farklı bir bayt kırmızı |
| KA-7 | UAS-001 (sunucu çizimi): `.read` yok → dört sayfada yalnız `_AccessDenied`. XX-1: `.read` var, `mdm.legal-entities.read` yok → dört sayfada HTML'de yalnız `CompanyReadMissing` açıklaması (bir kez); tablo, süzgeç, dışa aktarma ve oluşturma öğesi yok, iskelet yok; sayfa yüklenince liste ya da detay isteği gitmez, hata bildirimi yok. İki izin de varsa açıklama yok, liste çizilir. **Ölçüm katmanı (F-3):** `frontend/Diten.Web.Tests` sunucu çizimi testi — sahte Gateway işleyicisi giden istekleri sayar (sayfa GET'i boyunca 0) ve HTML'de liste tablosu öğesi yoktur; vitest — `index.js` tablo öğesi yokken listeyi kurmaz ve istek atmaz | Sayfayı izin denetiminden önce çizmek kırmızı; açıklama yerine boş tablo çizmek (DataTable kurulur, 503 sonrası boş) kırmızı; açıklama yerine hata tostu göstermek (503'ü tarayıcıda yakalayıp bildirmek) kırmızı; `mdm.legal-entities.read` denetimini kaldırmak kırmızı |
| KA-8 | KU-4: üç anahtardan biri eksikse "Yeni değerlendirme" ve panel HTML'de yok; `.publish` yoksa Gönder ve pencere yok | `procurement.suppliers.read` koşulunu kaldırmak kırmızı |
| KA-9 | KU-7 adaptörü: çeviri, 400'ler, izinsiz 403 ve Gateway çağrısı yok, şirket sorgudan, kapsam başlıkları taleplerden | `page`'i `+1`'siz hesaplamak kırmızı |
| KA-10 | KU-8 adları: farklı kimlik başına bir `getSupplier`; izin yoksa çağrı yok; hata → yalnız kod; SupplyChain isteğinde ad yok | İzin denetimini kaldırmak kırmızı |
| KA-11 | KU-9 dışa aktarma (WW-2, ZZ-4), iki listede ayrı ayrı (Web testleri, sahte Gateway işleyicisi): biçimsiz istek → 200 `text/csv; charset=utf-8`, UTF-8 BOM, `ListExportContract.FileName` adı, başlık + bütün eşleşen satırlar (201 satırlık fikstürde iki servis sayfası), süzgeç ve sıra listeyle bire bir; `format=xlsx` → 200, XLSX içerik türü, dosya ClosedXML ile geri okunur: başlık, satır sayısı ve sıra CSV ile aynı; `format=pdf` → 400 `EXPORT_FORMAT_INVALID`; `columns=status,supplierId` → iki sütun bu sırayla; `columns=tenantId` → 400 `EXPORT_COLUMNS_INVALID`; `page=1` → 400 `INVALID_REQUEST`; **formül önekli tedarikçi adı** (`getSupplier` adı `=HYPERLINK("x")` döner): CSV hücresi `'=` ile başlar, `-5` gibi düz sayı dokunulmaz; XLSX hücresi metin tipli, formülsüz (`HasFormula` false) ve değeri aynen; `total` = 50 000 → 200, 50 001 → 413 `EXPORT_TOO_LARGE`, dosya yok ve ilk sayfadan sonra servis çağrısı yok (iki biçimde de); `Accept-Language: tr` → başlıklar ekranla aynı resx'ten; `.read` yoksa 403 ve Gateway çağrısı yok | CSV'yi `ListExportWriter` yerine elle yazmak formül satırını kırmızı; XLSX hücresini formül olarak yazmak ya da XLSX'i `ListExportWriter.Write` dışında üretmek metin satırını kırmızı; sınır karşılaştırmasını `>=` yapmak 50 000 satırını, sınırı kaldırmak 50 001 satırını kırmızı; sınırı yalnız CSV dalına koymak XLSX 50 001 satırını kırmızı; yalnız ilk sayfayı yazmak 201 satırını kırmızı; bilinmeyen sütunu sessizce atlamak 400 satırını kırmızı; Değerlendirmeler adaptöründen dışa aktarma ucunu kaldırmak kırmızı; bir başlığı sabit metinle yazmak etiket testini kırmızı |
| KA-12 | KU-10 seçici: dört durum etiketiyle listelenir; değer kanonik kod; imleç izlenir: sahte `listSuppliers` 51 tedarikçiyi iki sayfada döner (50 + 1, `nextCursor` dolu); seçicide 51 tedarikçinin hepsi bir kez görünür | `status=Active` süzmek kırmızı; seçicinin `nextCursor`'ı yok sayması (yalnız ilk sayfa) 51. tedarikçi satırını kırmızı (F-2) |
| KA-13 | KU-11 önizleme (JS): §0.0 v1 örnekleri — 85.00 MEDIUM; 80.00; 90.00 LOW; 80.33; 89.995 × 4 → 90.00 MEDIUM | Bandı yuvarlanmış değerden almak 89.995 satırını kırmızı |
| KA-14 | KU-12, KU-13 niyet: form başına bir anahtar, yeniden denemede aynı; 409 anahtar tekrarında form durur; yinelenen bağlantı `details.existingEvaluationId`'ye gider; `If-Match` = sürüm; `submittedAt` varsayılanı pencere açılış anı; tarayıcı saati T iken T + 4:59 ve T + 5:00 gönderilir, T + 5:01 istek gönderilmeden alanda reddedilir (WW-3) | Her denemede yeni anahtar üretmek kırmızı; ekran payını kaldırmak T + 4:59 satırını kırmızı; gelecek denetimini kaldırmak T + 5:01 satırını kırmızı |
| KA-15 | KU-14, KU-15 detaylar: veri yok satırı, politika satırı yanıttan, iki yönlü bağlantılar; önceki karneler 14 yayınlanmış karneli fikstürde: açık karne yok, en çok 12, dönem azalan | Açık karneyi önceki karnelerde göstermek kırmızı; `pageSize=12` sınırını kaldırmak ya da 13 yapmak 12 satırını kırmızı; `orderDir=asc` göndermek azalan sıra satırını kırmızı (F-5) |
| KA-16 | KU-5, KU-6 süzgeçler: `CANCELLED` seçeneği var; bant süzgeci var; özet kartı yok | `CANCELLED` seçeneğini kaldırmak kırmızı |
| KA-17 | İzolasyon: başka kiracı / şirket kimliği → "Kayıt bulunamadı", veri yok; şirket değişince yeniden yükleme (T-0147-ISO-01'in ekranı) | — |
| KA-18 | 7 dil: iki resx kümesi, menü ve yardım anahtarları 7 dilde aynı kümede | Bir dilden bir anahtarı silmek kırmızı |
| KA-19 | KU-19 doğrulayıcı raporu ve sahibin cevabı teslim kaydında; yalnız beyan edilen farklar | — |
| KA-20 | Canlı (E4, Gateway 5000): bütün izinli kullanıcı sayfadan oluşturur, gönderir, karneyi listede görür ve dışa aktarır; okuyucu görür, oluşturamaz; veritabanı ekranla aynı | — (E4 kanıtı) |
| KA-21 | Gerileme: SupplyChain ve Web takımları filtresiz; vitest (rol etiket defteri, dışa aktarma etiketleri, sayfa yardımı) | — |

**Canlıya çıkış kapısı (DL-4; WW-6, ZZ-1).** Bu bir giriş kapısı değildir: DL-4 geliştirmesi ve kabulü (KA-1…KA-21) MOD-0140
düzeltmesini beklemez; düzeltme `main`'e girmeden DL-4 canlıya çıkmaz. **Kusur** (`origin/main` `eb70f11eb`, kod okumasıyla):
`services/Diten.ProcurementService/src/Diten.ProcurementService.Application/Features/Supplier/Handlers/QueryHandlers/SupplierQueryHandlers.cs:19-33` listeyi önce ada, sonra koda göre sıralar (`:19-22`), ama imleç son dönen tedarikçinin kodudur (`:33`) ve sonraki
sayfa ada göre sıralı listeden kodu imleçten büyük olanları alır (`:27`). 50'den fazla tedarikçide sonraki sayfa, adı sonra gelip kodu
küçük olanları atlar; adı önce gelip kodu büyük olanları yeniden döndürür. **Kapanma ölçütü (ZZ-1):** MOD-0140 düzeltme işinin kanıt
testi `main`'de yeşildir: 50'den fazla tedarikçili fikstürde imleçle bütün sayfalar okunduğunda her tedarikçiye tam bir kez erişilir.
Düzeltme işini merkez yapar, iş notunu CT açar; bu paket MOD-0140 dosyalarını yazmaz (XMC-001). Seçicinin kendi imleç izlemesi KA-12'dir.

### 22.8 Sahip olunan dosyalar (DL-3 ve DL-4)

Önek S = `services/Diten.SupplyChainService/src/Diten.SupplyChainService`, T = `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests`,
W = `frontend/Diten.Web`.

- **DL-3:** `S.Api/ModuleRegistration/SupplierPerformanceManifestProvider.cs` (yeni); `S.Api/Program.cs` (yalnız EN-2 satırı);
  `S.Application/Common/SupplyChainCentralAudit.cs` (yalnız yorum); `T/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs`
  (yalnız girdi silme); `T/ModuleRegistration/SupplierPerformanceManifestProviderTests.cs` (yeni); `W/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx`
  (yalnız EN-5 satır adı). Gateway dosyaları (`gateway/Diten.ApiGateway/ocelot.json`, `gateway/Diten.ApiGateway.Tests/OcelotConfigurationTests.cs`)
  yalnız `integration-agent` iş paketiyle.
- **DL-4 sözleşme:** `docs/analysis/contracts/supplier-performance.openapi.yaml` yalnız CT yamasının uygulanmasıyla (22.5).
- **DL-4 servis:** `S.Application/Features/SupplierPerformance/` altında `SupplierPerformanceModels.cs`, `SupplierPerformanceErrorCodes.cs`,
  iki liste sorgusu ve doğrulayıcısı, `SubmitSupplierEvaluationValidator.cs`, iki liste işleyicisi, `CreateSupplierEvaluationHandler.cs`,
  `SubmitSupplierEvaluationHandler.cs`; `S.Domain/Features/SupplierPerformance/SupplierScorecard.cs`, `IEvaluationRepository.cs`;
  `S.Persistence/Features/SupplierPerformance/EvaluationRepository.cs`; `S.Api/Features/SupplierPerformance/SupplierPerformanceController.cs`
  (yeni sorgu parametreleri); `S.Api/ModuleRegistration/SupplierPerformanceManifestProvider.cs` (KU-2 sayfaları); testler `T/SupplierPerformance/`
  ve `T/ModuleRegistration/SupplierPerformanceManifestProviderTests.cs`.
- **DL-4 Web:** `W/Controllers/SupplyChainSupplierScorecardsController.cs`, `W/Controllers/SupplyChainSupplierEvaluationsController.cs` (yeni);
  gerekirse ortak tedarikçi adı yardımcısı `W/Services/SupplyChain/` altında; `W/Views/SupplyChain/SupplierScorecards/` (`Index`, `Details`,
  `_Filter`, `_DataTable`, `_IndexL10n`, `_DetailsQuickView` `.cshtml` + `SupplierScorecardsIndex.cs`); `W/Views/SupplyChain/SupplierEvaluations/`
  (aynısı + `_CreateEditOffcanvas`, `_SubmitDialog` + `SupplierEvaluationsIndex.cs`); `W/wwwroot/assets/js/SupplyChain/SupplierScorecards/`
  ve `…/SupplierEvaluations/` (`index.js`, `index.l10n.js`, `details.js`); `W/Resources/Views/SupplyChain/SupplierScorecards/SupplierScorecardsIndex.{7 dil}.resx`
  ve `…/SupplierEvaluations/SupplierEvaluationsIndex.{7 dil}.resx`; `W/Resources/SharedResource.{7 dil}.resx` (KU-2);
  `W/Resources/PageHelpResource.{7 dil}.resx` ve `W/Services/Help/PageHelpCatalog.cs` (KU-17). Testler `frontend/Diten.Web.Tests/` altında
  yeni dosyalar ve `W/tests/` (vitest).
- **Yazılmaz:** `ocelot.json` (`integration-agent` dışında), Auth servisi (22.14 RT; XMC-001), Procurement servisi ve MOD-0140 dosyaları (WW-6;
  XMC-001), `_Layout.cshtml`, `.antigravity/**`, risk yolları, MOD-0148 yolları, başka modüllerin dosyaları (gerekirse önce sorulur).

### 22.9 Audited Events (D-17)

D-17 yeni yazma komutu eklemez. DL-3 yalnız kompozisyondur. DL-4 okumalara alan, 409'a bir ayrıntı ve var olan
`SubmitSupplierEvaluationCommand`'a E-6 kuralını ekler; §21 tablosu eksiksiz kalır. E-6 ile reddedilen gönderim alım kaydı, denetim
satırı ve olay yazmaz (§0.5 "Storage"). Dışa aktarma bir okumadır; bu serviste dışa aktarma denetim yazıcısı yoktur (BL-452 notu,
`.antigravity/rules/frontend-datatable-template.md:129`). `notes` / `comment` için uzunluk + SHA-256 kuralı (§21) değişmez; metni ekran
`.read` altında gösterir.

### 22.10 Giriş kapıları (DL-3 ve DL-4)

- [x] Kimlik ön kontrolü (2026-12-04): `verify_module_id.py . --check-id MOD-0147 --name "Supplier Performance & Risk"` → OK.
- [x] Sahip kararları MM-1, NN-6…NN-9, OO-1…OO-13; mockup ve BRIEF (NN-8).
- [ ] Bu revizyonun bağımsız incelemesi (CT-APR-02) ve CT-APR-01 satırı (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP).
- [x] 22.11'deki varsayılanların sahip teyidi (MOD-0185 r3 inceleme F-1 dersi): WW-1…WW-12, 2026-12-04.
- [x] O-147-16 (XX-2) ve O-147-17 (XX-1) kapandı, 2026-12-04; açık yalnız O-147-10 (onay satırının kendi notu).
- [ ] **DL-3:** §0.0 etkinleştirme kapıları, `origin/main` `600d5ec27` ölçümü: SUPPLIER sözleşmesi donmuş (karşılandı,
  `docs/analysis/contracts/supplier.openapi.yaml:30-31`, 1.4.0 FROZEN); MOD-0140 DL-3 uygunluk ucu `main`'de (karşılandı,
  `SuppliersController.cs:51-53`); Gateway üzerinden canlı 200 / 404 `UNKNOWN_SUPPLIER` / 403 kaydı (açık; plan M7,
  `docs/roadmap/plans/mvp6-development-plan-v10.3.md:65`); MOD-0140 DL-4 `main`'de (açık: Procurement kaynağında
  `LEGAL_ENTITY_LOOKUP_FORBIDDEN` yok; NN-6'ya göre DL-4 Ali'nin S-3 şablonunu bekler); değerlendiren rolde `mdm.legal-entities.read`
  (çalışma zamanı verisi, ölçülmedi).
- [ ] **DL-3:** Ev `[HasPermission]` değişikliği (`5b855c675`) DL-3'ün hattında (EN-4).
- [ ] **DL-3:** Gateway rotası `integration-agent` iş paketiyle (EN-6, EA-5).
- [ ] **DL-4:** DL-3 birleşti; halef sözleşmenin numarası ve sınıfı kararlaştı (XX-2: 1.1.0, ya da MOD-0148 halefi önce girerse bir sonraki boş küçük numara; 22.5), CT yaması yazıldı ve `git apply --check` temiz.
- [x] **RT (22.14):** Ali'nin (GMG-ERP) Auth XMC-001 onayı (YY-7, 2026-12-04).
- [ ] **RT (22.14), tek kapı:** `supplychain.supplier-performance.read`, `.evaluate`, `.publish` MOD-0147 manifestinde tanımlı (DL-3,
  EN-1; `origin/main` `eb70f11eb`'de tanımlı değil). DL-3 ve DL-4 kabulü RT'yi beklemez.
- [ ] Kod sırası: D-17 kodu LL-4 kuyruğunun, hat birleştirmesinin (NN-10) ve MOD-0182 DL-4 FIX-01'in arkasından (Z-1 sırasında 7. grup).
- [ ] Geliştiren merkez (WW-12); iş notu, dal ve taban CT'den.

MOD-0140 imleç düzeltmesi bu listede değildir: DL-4'ün canlıya çıkış kapısıdır (WW-6, ZZ-1; 22.7 sonu).

### 22.11 Açık sorular ve sahiplik (D-17)

**Sahiplik.**

| Konu | Durum | Kaynak |
|---|---|---|
| MOD-0147 modül sahibi | Merkez (Beste); önceki ready-for-dev ve `approvals.tsv:25` geçerli | MM-1 |
| MOD-0140 (seçici, ad, uygunluk ucu) sahibi | Merkez | NN-6 |
| MOD-0140 `listSuppliers` imleç düzeltmesi | Merkezde ayrı iş; iş notunu CT açar; DL-4'ün canlıya çıkış kapısı | WW-6, ZZ-1 |
| MOD-0148 (sözleşme dosyasının ortak sahibi) | Merkez (FF-1, 2026-12-02) | `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-09.md` |
| Onay satırı | Yazan `bestepullukcu-alt`, onaylayan Ali (GMG-ERP) | NN-9 |
| Gateway (`ocelot.json`) | `integration-agent` | §15, AGENTS.md §4 |
| Natig'e bilgi | Verildi (Beste) | WW-10 |
| D2 tek yazıcı (anahtarlar, kompozisyon) ve sözleşme halefinin yazarı | Merkez CT | WW-8 |
| Auth (modül rol şablonu `SupplierEvaluator`) | Auth kulesi kendi paketinde yazar; Ali (GMG-ERP) onayladı | WW-7, YY-4, YY-7, 22.14 |
| DL-3 / DL-4 geliştiricisi | Merkez | WW-12 |

**Kapanan sorular** (2026-12-04, `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-06.md` ve `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-07.md`).

| # | Soru | Karar | Pakette |
|---|---|---|---|
| O-147-1 | Menü yeri | WW-1: Satın Alma grubunda "Tedarikçi Performansı" altında iki girdi (`Domain` = `Procurement`) | EN-1, KU-2 |
| O-147-2 | Değerlendirme listesinde dışa aktarma | WW-2: karne ve değerlendirme listelerinde | KU-9, KA-11 |
| O-147-3 | `submittedAt` kuralları ve pay | WW-3: varsayılan açılış anı, geçmiş serbest, gelecek yasak, 5 dakika pay; ekran ve servis | KU-13, 22.4, E-6, KA-5, KA-14 |
| O-147-4 | Sütun sıralaması (E-8) | WW-4: kabul | E-8, KA-2 |
| O-147-5 | Şirket okuma izni olmayan okuyucu | WW-5: sayfada tek açıklama; "liste çalışır" kısmı XX-1 ile düştü | KU-3, KA-7 |
| O-147-6 | `listSuppliers` imleç kusuru | WW-6: MOD-0140'ta ayrı düzeltme işi; DL-4 canlıya ondan önce çıkmaz. ZZ-1: yalnız canlıya çıkış kapısı, kanıt testiyle kapanır | KU-10, 22.10 |
| O-147-7 | Modül rol şablonu | WW-7: elle atama ve rol şablonu; şablon ayrı kapılı alt madde. YY-2, YY-4, YY-7: `SupplierEvaluator`, yalnız modülün kendi üç anahtarı, Ali onayladı | EN-7, 22.14 |
| O-147-8 | Sözleşme halefi | WW-8: sınıf ve numara merkez CT'de; karar XX-2 | 22.5 |
| O-147-9 | RCS-001 görünen kod | WW-9: ayrı revizyon, D-17 dışında | 22.1, §20 |
| O-147-11 | Excel | WW-2: CSV + Excel | KU-9, KA-11 |
| O-147-12 | D2 tek yazıcı | WW-8: merkez CT | EN-2 |
| O-147-13 | Natig'e bilgi | WW-10: verildi | Sahiplik |
| O-147-14 | Önceki karneler | WW-11: en çok 12 | KU-14, KA-15 |
| O-147-15 | Geliştirici | WW-12: merkez | 22.10 |
| O-147-16 | Sözleşme halefi ve E-6 ret kodu | XX-2 (merkez CT): 1.1.0, küçük sürüm gerekçeli istisna; MOD-0148 halefi önce girerse bir sonraki boş küçük numara; 422 `SUBMITTED_AT_IN_FUTURE` kalır; CT halefi dondururken tüketici yokluğunu yeniden ölçer | 22.5, 22.10 |
| O-147-17 | Şirket okuma izni olmayan okuyucuda liste | XX-1 (Beste): tek açıklama, liste gösterilmez; §0.5 3b değişmez | KU-3, KA-7 |

**Açık sorular.**

| # | Soru | CT önerisi | Kime |
|---|---|---|---|
| O-147-10 | Yeni onay satırının notu: "D-17: DL-3, DL-4; DL-1, DL-2 `main`'de" yeterli mi? | Evet | Ali (GMG-ERP) / Beste |

### 22.12 Q-1…Q-13 izlenebilirlik

BRIEF §10'un ilk sürümü (`ef78f2e0c`) soruları öneri sütunu olmadan sordu; CT önerileri sohbette verildi ve Beste "öneri gibi" dedi.
Yorum notu, kararın pakete nasıl çevrildiğini söyler.

| Q | Karar | Pakette | Yorum notu |
|---|---|---|---|
| Q-1 | OO-1: tam tedarikçi listesi `listSuppliers`; değerlendiren rol var olan okuma iznini alır; OnHold / Blocked / Inactive seçilebilir | KU-10, KU-4, KA-12 | Anahtar `procurement.suppliers.read` (BRIEF R-2 ölçüldü). BRIEF'in "liste ilişki değil tedarikçi listesidir" önermesi 1.4.0'da geçersiz: liste şirketin ilişkileridir (`SupplierQueryHandlers.cs:8`). İmleç kusuru MOD-0140'ta ayrı iş (WW-6) |
| Q-2 | OO-2: ad MOD-0140'tan okunur, kopyalanmaz | KU-8, KU-5, KU-14, KA-10 | Ad Web adaptöründe okunur; servis kaydına ve SupplyChain isteğine girmez |
| Q-3 | OO-3: sunucu tarafı sayfalama (sözleşme eki), standart DataTable, sunucu CSV | E-1, E-2, KU-5, KU-9, künye `data_mode` / `screens` | Dışa aktarma servis ucu değil Web adaptörü (Shipments emsali); iki listede, CSV + Excel (WW-2) |
| Q-4 | OO-4: bant kartı yok, yalnız bant süzgeci | KU-5, KA-16 | Özet ucu sonraki revizyon (§20) |
| Q-5 | OO-5: `CANCELLED` süzgeçte görünür | KU-6, KA-16 | "Gözüksün" = durum süzgecinde "İptal edildi" seçeneği; v1 üretmez, seçim boş liste verir, ek açıklama yok |
| Q-6 | OO-6: politika sürümü karne detayında, sözleşmeye alan | E-3, KU-14, KA-3 | Değer saklı kayıttan; sabit metin yok |
| Q-7 | OO-7: not ve açıklama yanıtlarda, ekranda okunur | E-4, KU-15, KA-3 | Denetim kuralı (uzunluk + özet) değişmez (22.9) |
| Q-8 | OO-8: `submittedAt` kullanıcı seçer; kurallar paketle hizalanır | KU-13, E-6, 22.4, KA-5, KA-14 | "Kullanıcı seçsin" = tarih-saat alanı, varsayılan açılış anı, geçmiş serbest; gelecek yasak, 5 dakika pay (WW-3; MOD-0185 TT-1 emsali); ret kodu 22.5 |
| Q-9 | OO-9: "Önizleme" etiketli önizleme, kesin puan sunucudan | KU-11, KA-13 | Ondalık aritmetik, bant yuvarlanmamış değerden |
| Q-10 | OO-10: 409'a mevcut kimlik, "Mevcut değerlendirmeyi aç" | E-5, KU-12, KA-4, KA-14 | Kimlik yalnız aynı kiracı + şirketten; bağlantı `.read` ile |
| Q-11 | OO-11: iki ayrı sayfa, menü Satın Alma → Tedarikçiler; rota ve sayfa anahtarını CT önerir | KU-1, KU-2 | Rota `/SupplyChain/…`, sayfa kodları KU-2; menü yeri WW-1 |
| Q-12 | OO-12: mockup kapsamı esas; CT ekleyebilir; önceki karneler ve iki yönlü bağlantı; risk ve yeni metrik yok | KU-14, KU-15, E-9, E-8, KU-1 | Bu revizyonun CT ekleri: E-8 sıralama, E-9 değerlendirmede karne kimliği (bağlantı için gerekli), Golden Slim hızlı bakış, KU-3 şirket izni kuralı, sayfa yardımı. Hepsi mockup kapsamında; WW-4 (sıralama), WW-5 ve XX-1 (şirket izni), WW-11 (12 satır) |
| Q-13 | OO-13: ek izin eksikse "Yeni değerlendirme" gizli, sunucu yine 403 | KU-4, KA-8 | Üç anahtar: `.evaluate`, `procurement.suppliers.read` (OO-1 ile), `mdm.legal-entities.read`; `procurement.suppliers.eligibility.read` ikincisiyle karşılanır |

### 22.13 Revizyon D-17 — değişiklik günlüğü

Önceki sürüm: LF sha256 `f1c951bc4d68bd617326bed9f7c2e835393765424832fe46ee709cc12216aa03` (`origin/main` `e00c3f903` ile CT HEAD `52568c068`
bayt bayt aynı; `execution/approvals/approvals.tsv:25`).

| Yer | Önce | D-17 |
|---|---|---|
| Künye | `shell: none`, `golden_reference: none`, `form_field_count: 0`; `revision` ve `approval_status` yok; `status_note` "module owner (Natig)" | `shell: tenant`, `golden_reference: slim`, `data_mode: server`, `screens:`, `form_field_count: 7`, `approval_status: pending`, `revision`; `status_note`'ta sahiplik MM-1 ve D-17 cümlesi; `status` değişmez |
| Paket başı | — | D-17 notu (sahiplik MM-1, §22) |
| §0.0 UI satırı | "Later" sütunu boş | D-17 notu (§22) |
| §5, §6 | ekran yolu yok, ön yüz korunur | D-17 notları (22.8) |
| §9, §11 | `shell: none`, ön yüz yok | D-17 notları (KU-1, 22.8) |
| §14, §15 | — | D-17 notları (EN-1, EN-6) |
| §18 | — | iki D-17 maddesi |
| §20 | "Future UI pack revision" | D-17 notu ve dört takip maddesi |
| §21 | — | D-17 notu (22.9) |
| §22 | — | yeni |
| Teslim dilimleri | DL-1, DL-2; üç sütun | 2026-11-01 sütunları; DL-3, DL-4 satırları; plan hizalama notu; DL-1, DL-2'nin ilk üç hücresi ve notları aynen, önceki onay notuna bir cümle |

D-17'de değişmeyen: §0.0'ın kuralları, §0, §0.1–§0.5, §1–§4, §7, §8, §10, §12, §13, §16, §17, §19 ve §21 tablosu; DL-1 ve DL-2'nin hiçbir kuralı
ve kabul ölçütü. Eklenen notlar var olan cümleleri silmez; her biri "D-17" diye başlar.

### 22.14 Modül rol şablonu — alt madde RT (D-17b)

**Karar.** WW-7: değerlendiren rol iki yolla verilir. Roller → İzinler ile elle atama (EN-7) geçerli kalır **ve** modülün bir rol
şablonu eklenir. **D-17d (YY-4, YY-7;** `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md`**):**
- Rol kodu **`SupplierEvaluator`**; görünen ad "Tedarikçi değerlendirme", Auth'un yerelleştirme kuralıyla 7 dilde.
- Ali (GMG-ERP) şablonu onayladı (YY-7).
- Şablonu Auth kulesi kendi paketinde yazar ve Ali onaylar; bu paket ve bizim taraf Auth'a kod yazmaz (XMC-001).
- Auth kulesindeki sıra: önce `LoadPlanner` ("Yük planlama", MOD-0185, YY-1), sonra `SupplierEvaluator`; ikisi de Auth'taki mevcut iki
  işten sonra.

RT kapılı alt madde olarak kalır. **RT, DL-3 ve DL-4'ü bekletmez:** EA-1…EA-8 ve KA-1…KA-21 elle atanmış izinlerle koşar; DL-3 ve DL-4
iş notları RT'yi kapsamaz. Dilim yeri DL-3'tür, çünkü anahtarları DL-3'ün sağlayıcısı bildirir.

**İçerik (karar: ZZ-5; YY-2 ve YY-7'den türetildi, Auth kulesine ZZ-5 satırıyla bildirilir).** Anahtar adları üretimdeki sabitlerdir
(`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/SupplierPerformance/SupplierPerformancePermissions.cs:6-8`):
- `supplychain.supplier-performance.read`;
- `supplychain.supplier-performance.evaluate`;
- `supplychain.supplier-performance.publish` (v1'de görev ayrılığı yok, §0.0 ve §14).

`supplychain.supplier-performance.risk-manage` şablona girmez: manifest onu bildirmez ve onu isteyen uygulanmış bir uç yoktur (EN-1);
risk kısmı TPRM sonrası ayrı revizyonla gelir. Başka modüllerin anahtarları şablona girmez; yönetici elle atar (YY-2):
- `procurement.suppliers.read`: seçici ve ad okuması (OO-1, KU-4, KU-8, KU-10);
- `mdm.legal-entities.read`: §0.5 3b, KU-3 ve XX-1.

Bu iki anahtar elle atanmadıkça yalnız şablon rolündeki kullanıcı XX-1 açıklamasını görür; listeyi göremez.

**Tek kapı: ön koşul (YY-4, YY-7).** Şablon yalnız manifestte tanımlı bir izni verebilir. Ölçüm (`origin/main` `eb70f11eb`, 2026-12-04):
- Hiçbir manifest sağlayıcısı `supplychain.supplier-performance.*` anahtarlarını bildirmiyor; `ModuleRegistration` altında eşleşme yok.
- Anahtarlar yalnız `SupplierPerformancePermissions.cs:6-8`'deki sabitlerdir.
- Guard'da `KnownWithoutProvider` girdisi duruyor
  (`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/EnforcedPermissionDeclarationGuardTests.cs:33-34`).

Kapı: DL-3 bu üç anahtarı `supplier-performance-risk` manifestinde `ApiPermissions` olarak tanımlar ve `main`'e çıkar (EN-1, EN-3, EA-1,
EA-3). RT'nin başka kapısı yoktur. Auth kulesi şablonu bu kapı kapandıktan sonra, kendi sırasıyla yazar.

**Ölçülen emsal** (`origin/main` `e00c3f903`): MOD-0018-FU31,
`services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs:8-15`.
Profil modül koduna bağlıdır; özel rol "şablon ∩ modülün bildirdiği anahtarlar"ı alır. YY-2 ile üç anahtarın hepsi modülün kendisinindir;
D-17b'nin "modüller arası şablon" kısıtı düştü. Var olan kiracılara şablonun nasıl ulaşacağını Auth kulesi ölçer (YY-1 emsali).

**Dosyalar.** Hiçbiri bu paketin değildir: Auth başka bir kulenin alanıdır (XMC-001). Auth paketindeki tasarım bu içerikten ayrılırsa
(rol kodu, anahtar kümesi) yeni revizyon ve dar bir inceleme gerekir.

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| EA-RT1 | Kural Auth kulesinin paketindedir; bu paket ölçütü verir (küme ZZ-5): `SupplierEvaluator`'ın anahtar kümesi tam olarak yukarıdaki üç anahtardır; `.risk-manage`, `procurement.suppliers.read` ve `mdm.legal-entities.read` yoktur; MOD-0147 ataması olmayan kiracıda rol bu anahtarları almaz | Şablondan `supplychain.supplier-performance.publish`'i çıkarmak ya da `mdm.legal-entities.read`'i eklemek satırı kırmızıya çevirir |
| EA-RT2 | Canlı (Gateway 5000, E4): `SupplierEvaluator` ve elle atanmış `procurement.suppliers.read` + `mdm.legal-entities.read` ile kullanıcı karne listesini görür (200), değerlendirme oluşturur ve gönderir. Yalnız `SupplierEvaluator` ile kullanıcı XX-1 açıklamasını görür; liste isteği gitmez | Şablondan `.evaluate`'i çıkarmak "Yeni değerlendirme"yi gizler ve oluşturma 403 alır |

### 22.15 Revizyon D-17b — değişiklik günlüğü

Önceki sürüm: LF sha256 `8db0c0ea7ec6204221dfbd42ebd4b606f68a567cf27d5eaf4f964a03b23bedf2` (commit `2e9712ce0`; onay satırı yok).
Kaynak: WW-1…WW-12 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-06.md`).

| Yer | D-17 | D-17b |
|---|---|---|
| Künye | `revision` D-17 | `revision` başına D-17b özeti; diğer alanlar aynı |
| 22.0 | — | WW-1…WW-12 satırı |
| EN-1, KU-2, 22.12 | menü yeri açık | WW-1 |
| EN-2 | D2 yazıcısı açık | WW-8: merkez CT |
| EN-7, 22.1, 22.8, 22.14 | rol şablonu açık soru | WW-7: ayrı kapılı alt madde RT; içerik, emsal, kısıtlar, EA-RT1 ve EA-RT2 |
| KU-3 | CT önerisi | WW-5 ve ölçüm çelişkisi (O-147-17) |
| KU-9, KA-11 | karne listesi kesin; değerlendirme listesi ve Excel açık | iki listede CSV + Excel (WW-2) |
| KU-10, 22.10 | imleç kusuru açık | WW-6: DL-4'ün canlıya çıkış kapısı (D-17b'de yanlışlıkla giriş kapısı yazılmıştı; D-17e, ZZ-1 ile düzeltildi); MOD-0140 dosyaları yazılmaz |
| KU-13, 22.4, E-6, KA-5, KA-14 | gelecek yasak, pay açık | 5 dakika pay; sınır testleri (+4:59 ve +5:00 kabul, +5:01 ret) ve sabotajlar; 422 gerekçesi |
| KU-14 | 12 (CT önerisi) | WW-11 |
| E-1, E-8, 22.5 "Sürüm" | sınıf ve numara TBD | E-8 kabul (WW-4); öneri 1.1.0, küçük sürüm gerekçeli istisna (O-147-16) |
| 22.10 | — | WW kapıları, RT kapısı, geliştirici merkez |
| 22.11 | 15 açık soru | 14 kapandı; açık O-147-10, O-147-16, O-147-17 |
| §6 ve §20 D-17 notları | O-147 atıfları | WW atıfları |
| Teslim dilimleri | — | DL-3 satırına RT alt maddesi ve 22.14 bölümü |

D-17b'de değişmeyen: DL-1 ve DL-2'nin bütün kuralları ve kabul ölçütleri, DL-1 ve DL-2 satırları, D-17 öncesi §0.0–§21 metni, §22.13.

### 22.16 Revizyon D-17c — değişiklik günlüğü

Önceki sürüm: LF sha256 `53e0cfdcdd41592fef2733ddeca08b93cee1279eed0d2034d76d5357607bc956` (commit `f565cb5fa`; onay satırı yok).
Kaynak: XX-1, XX-2 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-07.md`).

| Yer | D-17b | D-17c |
|---|---|---|
| Künye | `revision` D-17b | `revision` başına D-17c özeti; diğer alanlar aynı |
| 22.0 | — | XX-1, XX-2 satırları |
| KU-3, KA-7 | WW-5 ve ölçüm çelişkisi | XX-1: tek açıklama, liste gösterilmez, istek yok; sabotajlar (boş tablo, hata tostu, izin denetimi yok) |
| 22.5 | 422 ve 1.1.0 CT önerisi | Karar XX-2 |
| 22.10 | O-147-16, O-147-17 kapısı açık | kapandı; DL-4 sözleşme kapısı XX-2 ile |
| 22.11 | açık O-147-10, O-147-16, O-147-17 | O-147-16, O-147-17 kapandı; açık yalnız O-147-10 |

D-17c'de değişmeyen: DL-1 ve DL-2'nin bütün kuralları, kabul ölçütleri ve dilim satırları, D-17 öncesi §0.0–§21 metni, §22.13–§22.15.

### 22.17 Revizyon D-17d — değişiklik günlüğü

Önceki sürüm: LF sha256 `d663a9ec9a73463bf853611fe73148df7f3d945783e0f701e99f36d7af47d36c` (commit `26ff79e44`; onay satırı yok).
Kaynak: YY-2, YY-4, YY-7 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-08.md`).

| Yer | D-17c | D-17d |
|---|---|---|
| Künye | `revision` D-17c | `revision` başına D-17d özeti; diğer alanlar aynı |
| 22.0 | — | YY-2, YY-4 ve YY-7 satırları |
| 22.14 | beş anahtar (iki başka modülün), Ali onayı bekleniyor, modüller arası şablon kısıtı | `SupplierEvaluator` ("Tedarikçi değerlendirme"); yalnız modülün kendi üç anahtarı; `.risk-manage` yok (gerekçeli); iki anahtar elle; Ali onayladı (YY-7); Auth kulesi sırası; tek kapı manifest (DL-3) ölçümüyle; EA-RT1 ve EA-RT2 yeniden yazıldı |
| KU-3 | şablonun MDM anahtarını verdiği çıkarımı | anahtar elle atanır, şablon vermez (YY-2) |
| 22.10 | RT: Ali onayı açık | Ali onayı kapandı; RT'nin tek kapısı manifest (DL-3) |
| 22.11 | Auth satırı "onay sorulur" | Auth kulesi yazar, Ali onayladı; O-147-7'ye YY atfı |
| §20 D-17 notu | "Auth approval by Ali" | `SupplierEvaluator`, YY-7 |

D-17d'de değişmeyen: DL-1 ve DL-2'nin bütün kuralları, kabul ölçütleri ve dilim satırları, D-17 öncesi §0.0–§21 metni, §22.13, §22.15 ve
§22.16. Açık soru: yalnız O-147-10.

### 22.18 Revizyon D-17e — inceleme bulgularının kapanışı ve değişiklik günlüğü

Önceki sürüm: LF sha256 `fd8d45469cb9d2372bb2d09f3ac545f5731fa62ed0326a6764a89ee4efa59c1a` (commit `9e7192214`; onay satırı yok).
Kaynak: bağımsız inceleme `docs/records/reviews/MOD-0147/2026-12-04-fd8d4546.md` (D-17d, KOŞULLU: 0 ENGEL, 2 ÖNEMLİ, 7 DÜŞÜK) ve ZZ-1, ZZ-4, ZZ-5
(`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-09.md`). İnceleme, CT-APR-01 satırını F-1 ve F-2 kapandıktan sonra D-17e baytlarına
yazmayı ve kapanışı dar bir bakışla doğrulamayı önerir.

| Bulgu | Önem | Kapanış | Pakette |
|---|---|---|---|
| F-1 | ÖNEMLİ | ZZ-4: sınır ortak 50 000 (`ListExportContract.cs:31`), üstü 413 `EXPORT_TOO_LARGE`; ortak `ListExportWriter` (CSV formül etkisizleştirme, XLSX metin hücre); `format` (yoksa `csv`, `xlsx`, başkası 400 `EXPORT_FORMAT_INVALID`) ve `columns` (beyaz liste, 400 `EXPORT_COLUMNS_INVALID`) MOD-0185 LU-25 ve LUC-25 gibi; Shipments'in biçimsiz 400'ünden farkı yazıldı; formül önekli tedarikçi adıyla kabul satırı ve sabotajlar | KU-9, KU-18, KA-11 |
| F-2 | ÖNEMLİ | ZZ-1: WW-6 yalnız canlıya çıkış kapısı; 22.10 giriş kapılarından çıktı; kusur `SupplierQueryHandlers.cs:19-33` ile tarif edildi; kapanma ölçütü MOD-0140 düzeltme işinin kanıt testi; KA-12'ye imleç sabotajı; §20 ve 22.15'teki "giriş kapısı" ifadeleri düzeltildi | KU-10, KA-12, 22.7 sonu, 22.10, 22.11, §6 ve §20 notları, 22.15 |
| F-3 | DÜŞÜK | XX-1 yorumu 22.0'da tek cümle; "istek sayısı 0" ölçütünün katmanı (Web sunucu çizimi testi ve vitest) KA-7'de | 22.0, KA-7 |
| F-4 | DÜŞÜK | Küme ZZ-5 ile karar kaydında; türetme (YY-2, YY-7) yazıldı | 22.14, EA-RT1 |
| F-5 | DÜŞÜK | "En çok 12" ve "azalan" için 14 karneli fikstür ve sabotajlar | KA-15 |
| F-6 | DÜŞÜK | Eski `If-Match` ile gelecek `submittedAt` → 409 `VERSION_CONFLICT` satırı ve sabotajı | KA-5 |
| F-7 | DÜŞÜK | "`SupplierScorecard` kaydına alan eklenir; bugün taşımıyor" | E-3 |
| F-8 | DÜŞÜK | Pakete yazılacak bir şey yok: anılan karar kayıtları, inceleme kaydı ve BRIEF CT-APR-01 satırından önce aynı docs PR'ıyla `main`'e girer | — |
| F-9 | DÜŞÜK | Varsayılan sıra adaptörde açıkça `orderBy=periodStart&orderDir=desc` | KU-5, KU-6, E-8 |

| Yer | D-17d | D-17e |
|---|---|---|
| Künye | `revision` D-17d | `revision` başına D-17e özeti; diğer alanlar aynı |
| §6 ve §20 D-17 notları | WW-6 "entry gate" | canlıya çıkış kapısı (ZZ-1) |
| 22.0 | — | ZZ-1, ZZ-4, ZZ-5 satırları; XX-1 yorumu |
| 22.3 | KU-9 sınır ve formül kuralı yok | KU-9 yeniden yazıldı; KU-5, KU-6 varsayılan sıra; KU-10 kapı türü; KU-18 `ErrExportTooLarge` |
| 22.5 | E-3 "taşır" | E-3 "eklenir"; E-8 varsayılan sıra notu |
| 22.7 | — | KA-5, KA-7, KA-11, KA-12, KA-15 genişledi; canlıya çıkış kapısı paragrafı |
| 22.10, 22.11 | WW-6 giriş kapısı | listeden çıktı; sahiplik ve O-147-6'ya ZZ-1 |
| 22.14 | içerik YY-2'den | karar ZZ-5 |

D-17e'de değişmeyen: DL-1 ve DL-2'nin bütün kuralları, kabul ölçütleri ve dilim satırları; §0.0–§5, §7–§19 ve §21 metni; §22.13,
§22.16, §22.17; dilim tablosu. Açık soru: yalnız O-147-10.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | değerlendirme çekirdeği ve okumalar | v1 scope — performance scorecard now and risk after TPRM, v1 fixed metric set, Owned Objects, SupplierEvaluation / SupplierScorecard, Validation Rules, Failure Path to Verify, Authorization Convention, Replay receipt (Phase 1.5) | mock üzerinde kabul (CT-DISPOSITION mvp6-q502-q505-01); canlı bağ plan M7 | plan kimliği yok | MVP-6 (plan v10.3 satır 102) |
| DL-2 | gönderim, yayın ve değişmezlik | Transaction outbox and delivery, Runtime Constraints, Failure Path to Verify, Audited Events, Replay receipt (Phase 1.5) | mock üzerinde kabul (CT-DISPOSITION mvp6-q502-q505-01); canlı bağ plan M7 | plan kimliği yok | MVP-6 (plan v10.3 satır 102) |
| DL-3 | etkinleştirme: manifest, rol satır adı ve Gateway rotası; ayrı kapılı alt madde RT (modül rol şablonu) | Tedarikçi karnesi ekranı — D-17 (DL-3 ve DL-4), Etkinleştirme kuralları (DL-3), Kabul ve sabotaj (DL-3), Sahip olunan dosyalar (DL-3 ve DL-4), Giriş kapıları (DL-3 ve DL-4), Modül rol şablonu — alt madde RT (D-17b), Authorization Convention, Gateway / API Routing Decision | E4 canlı (Gateway üzerinden, EA-7) | plan kimliği yok | MVP-6 (plan v10.3 satır 102) |
| DL-4 | karne ve değerlendirme ekranları | Tedarikçi karnesi ekranı — D-17 (DL-3 ve DL-4), Ekran kuralları (DL-4), Validation Rules (DL-4 formları ve sorguları), Sözleşme eki ve servis değişiklikleri (DL-4), Kabul ve sabotaj (DL-4), Sahip olunan dosyalar (DL-3 ve DL-4), Audited Events (D-17), Giriş kapıları (DL-3 ve DL-4), Layout & Shell Contract, Frontend File Contract | E4 canlı (Gateway üzerinden, KA-20) | plan kimliği yok | MVP-6 (plan v10.3 satır 102) |

DL-1: oluşturma, dört GET, D2 uygunluk okuması (§0.0), v1 eşlemesi (§14). DL-2: gönderim (submit), yayın ve değişmezlik,
değerlendirme komutlarının denetimi (§21).

v1 dışı işler (v1.1 hesaplanan metrikler — okuma sözleşmeleri ve XMC-001; risk kısmı — MOD-0216 TPRM ve DC-05) bu sürümde dilim
**değildir**; ayrı bir paket revizyonu ve onayıyla gelir. CT-APR-01 satırının not alanı: "yalnız DL-1, DL-2".

D-17: bu not önceki satır içindir (`execution/approvals/approvals.tsv:25`). DL-3: §22.2 etkinleştirme (sağlayıcı sayfasız,
`KnownWithoutProvider` girdisi silinir, rol ekranı satır adı 7 dilde; Gateway rotası ayrı `integration-agent` iş paketi).
DL-4: §22.3–§22.7 (sözleşme eki ve servis değişikliği aynı commit'te, Web ekranları, manifest sayfaları, menü, 7 dil);
DL-4, DL-3 birleşmeden başlamaz (NN-7 seçenek B). D-17 satırının not önerisi §22.11 O-147-10.

Plan hizalaması: plan v10.3'ün MOD-0147 satırı (`docs/roadmap/plans/mvp6-development-plan-v10.3.md:102`) yetenek kimliği
vermez ve "DL-3, DL-4, DL-7 open" der; bu paketin dilimleri DL-1…DL-4'tür, DL-7 yoktur. Paket kazanır (yetki sırası);
plan bir sonraki sürümünde düzeltilir. D-17 yeni bir plan MVP'si ya da yetenek kimliği getirmez; takip paketi gerekmez.
