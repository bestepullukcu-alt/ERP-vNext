---
id: MOD-0190
name: S&OP Workflow & Sign-offs
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: slim
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r4 (2026-11-30) — findings F-1…F-6 of the independent review of r3 (docs/records/reviews/MOD-0190/2026-11-30-4f4da885.md, KOŞULLU) and owner decisions D-3 and D-4 (docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md §2; Beste) recorded: F-1 / D-3 — an Invalidated source marks the plan source-invalidated and unusable, signing again is done on a new plan, old sign-offs stay on record; the mark is service-internal state shown on the screen, and a contract field, if needed, is an additive version shared with MOD-0192 (§26.4, AC-DV04, TN-4); F-2 — CT decision: the checksum prefix is the revision's own definitionId, also for CANONICAL-1 (§26.2, AC-DV02); F-3 / D-4 — demand.plans.consume for the planner and the signing roles, a per-operation read table, X-Legal-Entity-Id forwarded (§26.3, AC-DV03); F-4 — routing sentence in §7, TN-3 due before DL-3 acceptance; F-5 — evidence levels in the slice table, the first approval row covers the r1 body, shell note; F-6 — gate chain on G-1. No r1 business rule, AC, owned path or pinned hash changed. r3 (2026-11-30, commit 94735a81e, LF sha256 4f4da885…) — Demand v2 owner decisions G-2, G-3, G-4, G-6; stayed a draft, independent review KOŞULLU, no approval row; r4 replaces it. r2 (2026-11-25, commit 103c6b2fe, LF sha256 ade0fc91…) — Demand v2 uptake gate restated; draft, no approval row. r1 (text at HEAD d4377ac56, LF sha256 eb942e08…) — owner-promoted isolated pack with §21–§24. r4 is a draft: its own independent review (CT-APR-02) and version-bound approval row (CT-APR-01, approver Beste) are still needed; it grants no code scope."
status_note: "Owner-promoted isolated pack 6a57769c… (2026-09-22) bound to CT-accepted bounded work package MVP6-MOD0190-401-DISPOSITION-CT-02 (§22). Common-checkout integration, gateway/shared registration, live DEMAND/Workflow/Event Bus, UI, E5/G5 and rollout remain open."
owner: supply-chain-execution / control-tower
branch: feature/mvp6-logistics
started: 2026-09-15
target: 2026-09-30
form_field_count: 5
---

# MOD-0190 — S&OP Workflow & Sign-offs

> **Identity gate:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0190 --name "S&OP Workflow & Sign-offs"`
> returned `OK` on 2026-09-15. Blueprint 8.1 and the module ID registry prove the canonical identity.
>
> **Execution gate:** the 2026-09-22 owner approved this exact bounded 38-path backend core after published-contract and Phase 1.5 verification. It grants isolated core DEV and later independent VER only. Gateway, permission-registry, shared registration, Program.cs, live producer, UI and rollout remain separately owned. The bounded MOD-0183..0187 sequence-evidence prerequisite is met; full E5/G5 is not.
>
> **ASSUMPTION:** UI journeys and form fields are not sufficiently defined, so the initial slice uses `shell: none` and
> `golden_reference: none`. Any UI requires an approved revision or follow-up pack.

> **r3 (2026-11-30, draft):** the owner decisions of `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` item 1 (Beste; G-2, G-3, G-4, G-6; questions and measured reasons in `docs/records/decisions/2026-11/demand-v2-open-questions-plain-2026-11-27.md`) are recorded in §22 and in the new §26. The composition uptake gate stays BLOCKED on G-1 and G-5. This revision grants no code scope: it needs its own independent review (CT-APR-02) and approval row (CT-APR-01).

> **r4 (2026-11-30, draft):** the independent review of r3 ended KOŞULLU (`docs/records/reviews/MOD-0190/2026-11-30-4f4da885.md`, F-1…F-6). This revision closes the six findings and records owner decisions D-3 and D-4 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §2, Beste); the closure table is §26.8. The composition uptake gate stays BLOCKED on G-1 and G-5. r4 grants no code scope: it needs its own independent review (CT-APR-02) and approval row (CT-APR-01).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | Core: the owner-promoted isolated backend core (38 owned paths; six SANDOP-CAPACITY operations; plan / snapshot / sign-off lifecycle; idempotency; audit; Pending outbox) and its accepted bounded scope binding | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Dependencies, Runtime Constraints, Layout & Shell Contract, Backend File Convention, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations, Ready-for-dev Checklist, Implementation Notes, Follow-up Items, Published-contract reconciliation and approved bounded core, Accepted bounded scope binding | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Tenant UI (UI-REVISION-01 on GoldenReferenceSlim) and self-registration | Tenant UI scope (UI-REVISION-01) — GoldenReferenceSlim, Self-registration | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Demand v2 uptake: a real Demand v2 reader in place of the fixture reader; field mapping; prefixed checksum text; Gateway read with the user token; meaning of a later Superseded or Invalidated source (draft; blocked on G-1) | Dependencies, Accepted bounded scope binding, Demand v2 uptake (r3) | E5 | plan kimliği yok | plan satırı yok |

This table is new in r3; it was added so the approval gate can read the pack (module-pack-standard §6 row 22, §16). DL-1 and DL-2 only name what earlier pack versions already cover: no r1 rule, AC, owned path or pinned hash changes. The split into DL-1 (backend core) and DL-2 (UI and self-registration) is the author's reading of the existing sections and is for the independent review to confirm. DL-3 is the only new scope: the r2 / r3 gate block of §22 and all of §26. DL-3 rests on DL-1 and is a draft; it opens no code until r4 is approved and gate rows G-1 and G-5 are met. Plan columns: the module's plan row was not given to the authoring session (the plan file is not in the repository), so no value is invented (§26.7).

**r4 (review F-5):** (1) *Evidence level.* r3 wrote `önceki sürümde` in the evidence-level cell of DL-1 and DL-2; that is not a level. The cells now read `E4`: DL-1 is a state-changing backend contract and the pack's own acceptance text holds it to bounded E4 evidence (§16), and DL-2 is a state-changing UI (control-tower-sop §23.1, minimum evidence: "UI/state-changing: E4"). This names the level the existing work is held to; it adds no test and reopens no accepted row. DL-3 stays `E5`, a cross-module seam. (2) *First approval row.* This pack has never had a row in `execution/approvals/approvals.tsv` (measured 2026-11-30: no MOD-0190 row). Its `ready-for-dev` rests on the 2026-09-22 owner decision (§22), which is older than the version-bound approval policy. The approval row of this revision is therefore the first version-bound approval of the whole file: it covers the r1 body (§§1–24) for the first time, together with DL-3. The approver should know that the independent review of r3 read §16–§20 and §23–§24 only in part (review record, last paragraph); the review of r4 either reads them in full or states again which parts it did not read. The row opens no code: DL-3 stays blocked on G-1 and G-5, and DL-1 and DL-2 keep exactly the authority their own owner decisions gave them. (3) *Shell.* The künye says `shell: tenant` while §9 and §11 say `shell: none` and "not applicable". Both are right, each for its slice: §9 and §11 are r1 text for the backend core (DL-1); the künye values `shell: tenant`, `golden_reference: slim` and `form_field_count: 5` apply to the UI only, and the UI contract is §23.2 (stated in the opening paragraph of §23). DL-1 reads §9 and §11 as written, DL-2 reads §23; a pointer sentence was added under §9 and §11. (4) The review found the DL-1 / DL-2 / DL-3 split reasonable; the sentence above that left it for the review to confirm is thereby closed. `Dependencies` was added to the DL-3 cell because §7 now carries the DL-3 routing note.

## 1. Module Summary

MOD-0190 owns the governed S&OP plan, immutable review-input snapshot references and role-based sign-off decisions.
It lets planning, supply, finance, operations and executive actors approve or reject a known snapshot while preserving
an auditable correlation chain. It consumes frozen DEMAND v1 by reference and never becomes another demand source.

The planned initial slice is backend/contract only. It may be dispatched after the MVP-6 shipment lane is verified,
in parallel with MOD-0192, subject to this pack reaching `ready-for-dev`.

## 2. Ownership and Boundaries

**Owns:** `S&OPPlan`, immutable `S&OPSnapshot` provenance, `SignOff`, plan/sign-off lifecycle, idempotency records,
audit evidence and MOD-0190 lifecycle event payloads.

**Consumes in this bounded slice:** frozen DEMAND v1 via exact tenant/LE-scoped test fixtures and trusted JWT actor. No Workflow HTTP or Event Bus delivery; lifecycle events remain atomic Pending outbox records.

**Must not:** copy forecast series or demand quantities into a second SoR; edit MOD-0188 data; own capacity scenarios,
shipment, warehouse, inventory, supplier or gateway truth; accept tenant/legal-entity scope in request bodies.

## 3. Owned Objects

| Object | Purpose |
|---|---|
| `SandopPlan` | Planning horizon, frozen DEMAND reference and current review state |
| `SandopSnapshot` | Immutable input-reference provenance for a review cycle |
| `SignOff` | One role decision against one immutable snapshot |
| Commands | Create plan, capture snapshot, record sign-off |
| Queries | Get plan, list snapshots, list sign-offs |
| API | Six `/api/supply-chain/sandop-plans/**` operations from published SANDOP-CAPACITY 3.0.0, wire `v1` (identical to 2.0.0 for these six) |
| Events | Plan created, snapshot captured and sign-off recorded lifecycle events |
| Permissions | `supplychain.sandop-plans.read`, `.create`, `.snapshot.capture`, `.sign-off.record` |

## 4. Entity Fields

### SandopPlan

| Field | Rule |
|---|---|
| `Id` | Server-minted UUID |
| `TenantId` / `LegalEntityId` | Required, server-resolved, never request body |
| `Name` | Schema-valid nonempty string, exact value; no trim or added max-200 rule |
| `HorizonStart` / `HorizonEnd` | Date; end is not before start |
| `DemandPlanId` / `DemandPlanVersion` | Required opaque frozen-DEMAND reference |
| `Status` | `Draft`, `InReview`, `Approved`, `Rejected`, `Archived` |
| `CurrentSnapshotId` | Optional UUID; must belong to this plan |
| `Version` | Infrastructure optimistic-concurrency token |
| Soft-delete/audit | Repo-standard `IsDeleted`, `DeletedAt` and audit fields |

### SandopSnapshot and SignOff

| Field | Rule |
|---|---|
| Snapshot provenance | DEMAND plan ID/version, source contract/version, captured time and checksum |
| Supply input references | Opaque external references only; no foreign SoR payload copy |
| Sign-off role | DemandPlanning, SupplyPlanning, Finance, Operations or Executive |
| Decision | Approved or Rejected |
| DecidedBy / DecidedAt | Actor server-resolved; UTC timestamp |
| CorrelationId | Required UUID propagated from command to event/audit |

Tenant-first indexes: unique plan horizon+demand version among active records; unique snapshot sequence per plan;
unique active sign-off by `(TenantId, LegalEntityId, SnapshotId, Role)`.

## 5. Repo Scope

After a later `ready-for-dev` promotion, the bounded initial slice may write only:

- `services/Diten.SupplyChainService/src/**/Features/SandopPlans/**`.
- `services/Diten.SupplyChainService/tests/**/SandopPlans/**`.
- Module-local generated API reference and immutable verification evidence under canonical docs paths.
- This module pack's implementation notes/status when reality changes.

The 38 exact prospective runtime/test paths are pinned by `docs/roadmap/plans/mvp6-mod0190-0192-dispatch-preflight-01/MOD-0190-OWNED.tsv`. `Program.cs`, common DI, shared permission registry and gateway belong to integration owners.

`docs/analysis/contracts/sandop-capacity.openapi.yaml` is frozen implementation authority and is read-only during
runtime work. Contract changes require a separate versioned, single-writer specification task.

## 6. Protected Paths

- `.antigravity/**`.
- `docs/analysis/contracts/demand.openapi.yaml` and every other module-owned frozen contract.
- `docs/analysis/contracts/sandop-capacity.openapi.yaml`, `docs/analysis/contracts/sandop-capacity-semantics-v3.0.0.md` and `docs/analysis/contracts/sandop-capacity-semantics-v2.0.0.md` during runtime implementation.
- `gateway/Diten.ApiGateway/**/ocelot.json`; integration-agent only.
- Frontend Archive paths and `frontend/Diten.Web/Views/Shared/_Layout.cshtml`.
- Domain-external services and every non-MOD-0190 feature path.
- MOD-0183..0187, MOD-0192 and MOD-0147/0148 runtime paths.

## 7. Dependencies

| Dependency | State | Rule |
|---|---|---|
| `SANDOP-CAPACITY` 3.0.0 / wire `v1` | PUBLISHED / FROZEN | YAML SHA-256 `5213b5353267ad4c25d150975d6f38422bced72f678c02271b0cccf6e768adab`; annex SHA-256 `f9d9d5553d70e1c54af3e03924600f4c8f426de50355ae861a4d3d5cef21ee64`; read-only during DEV. The six S&OP operations are identical to 2.0.0 (YAML `9543e3f295dcabb9f7c1ab464fadfacfcbc53ada2f9bec9d32deb8f52cb02ff3`, annex `eb1df1383e637c744179abe4c8faa3b3b7ebe4cccd19738aadf41896a9311bda`; `docs/roadmap/plans/mvp6-text-patch-q83-01/COMPARE-0190-PIN.md`); §21/§22 acceptance evidence stays bound to 2.0.0 |
| `DEMAND` v1 | FROZEN / TEST FIXTURE ONLY | Exact tenant/LE/ID/version/checksum fixture; no invented endpoint or real producer validation claim |
| Shipment lane MOD-0183..0187 | BOUNDED SEQUENCE EVIDENCED | CT sequence disposition met; not full E5/G5 or shared-checkout uptake |
| Workflow / actor identity | JWT ACTOR ONLY | Trusted JWT actor; no Workflow HTTP/template integration in this slice |
| Event Bus | PENDING OUTBOX ONLY | Three frozen lifecycle events atomically persisted Pending; no publisher/worker/delivery claim |
| MOD-0192 | Parallel peer | Disjoint 38/43 paths; no shared persistence or internal types |

**r4 routing note (review F-4):** the table above is r1 text and stays bound to its pinned hashes (3.0.0 and 2.0.0). The canonical contract on `origin/main` is SANDOP-CAPACITY 3.1.0 (measured in §22 r3). For the Demand v2 uptake (DL-3) read §22 r3 and §26 instead of this table: DL-3 tests validate against 3.1.0, while the §16 and §23.11 evidence stays bound to 2.0.0 / 3.0.0. Moving that evidence pin to 3.1.0 is TN-3, a CT disposition that is due before DL-3 is accepted (§26.7 gates); this revision does not make it. The `DEMAND` v1 row is likewise r1: the DL-3 source is Demand v2 once G-1 freezes it (§22, r2 gate).

## 8. Runtime Constraints

- Planned service is `Diten.SupplyChainService` on port 5066, using five layers and CQRS/MediatR. (5061 is CRM's route; `gateway/Diten.ApiGateway/ocelot.json` sends SupplyChain to 5066 — corrected 2026-10-11, the pack had carried CRM's port)
- MongoDB data is tenant/legal-entity scoped; cross-scope access returns 404 without existence leakage.
- Mutations require a nonempty exact parsed `Idempotency-Key`; all six operations require one valid UUID `X-Correlation-Id`. No trim, case folding, Unicode normalization or added max-200 rule.
- Snapshots and sign-offs are append-only evidence. Prior decisions are not overwritten.
- Each mutation atomically writes state, durable receipt, audit and one Pending lifecycle event or exposes an explicit failure. Same-key/same-valid-payload replay returns original status/body without reread or new writes; current response correlation differs from original audit/event correlation when retried. Changed valid payload returns 409 `IDEMPOTENCY_KEY_REUSED`; unresolved unknown commit follows published 503 `COMMIT_RESULT_UNRESOLVED` and scoped receipt recovery.
- DEMAND ID/version/checksum is checked only against exact scoped test fixtures; no live DEMAND HTTP, Workflow HTTP, direct database/internal-type sharing or publisher is in this slice.
- This ready-for-dev pack authorizes only the exact isolated 38-path core DEV and subsequent independent VER granted by the 2026-09-22 owner decision; composed HTTP requires separate shared integration authority.

## 9. Layout & Shell Contract

`shell: none`. The initial slice has no Razor UI, menu, DataTable, localization surface or frontend route. **r4 pointer (review F-5):** this is r1 text for the backend core (DL-1). For the tenant UI (DL-2) the künye value `shell: tenant` applies and the layout contract is §23.2.

## 10. Backend File Convention

The eventual slice uses `Features/SandopPlans/Commands`, `Queries`, `Handlers/CommandHandlers`,
`Handlers/QueryHandlers`, `Validators` and `SandopPlanModels.cs`. Each public command/query/handler/validator has its
own file. Handler and validator names do not carry Command/Query suffixes. Runtime work must use the service's four
pipeline behaviors, base controller and explicit tenant/legal-entity repository predicates.

## 11. Frontend File Contract

Not applicable. A UI requires a revised/follow-up pack defining tenant shell, exact form-field count, localization,
authorization surface and Slim/Compact golden reference. **r4 pointer (review F-5):** r1 text for the backend core (DL-1); the UI file contract of DL-2 is §23.10.

## 12. Validation Rules

| Field/Header | Required | Rule | Pre-check |
|---|---|---|---|
| `Idempotency-Key` | Mutations | Nonempty exact parsed value; no trim or max-200 rule | Scoped operation+target receipt and decoded-JSON fingerprint |
| `X-Correlation-Id` | All six operations | Single valid UUID; missing/malformed/duplicate → 400 `INVALID_CORRELATION_ID` | Current response trace; original audit/event trace on replay |
| `Name` | Create | Schema-valid nonempty exact string; no trim/max-200 rule | — |
| Horizon | Create | Valid dates; end >= start | — |
| Demand reference | Create/snapshot | Nonempty ID/version, checksum/time where published | Exact scoped test fixture; DEMAND v1 has no ID+version endpoint |
| Source checksum/time | Snapshot | Non-empty checksum, UTC time | DEMAND version must match plan |
| Snapshot ID | Sign-off | UUID | Exists in same tenant/legal entity and plan |
| Role/decision | Sign-off | Frozen enum values | No prior decision for same role/snapshot |

## 13. Failure Path to Verify

- Unknown/unpublished/cross-scope or checksum-mismatched exact DEMAND fixture returns 422 `INVALID_DEMAND_REFERENCE` with zero writes; fixture evidence is not live producer validation.
- Cross-tenant or cross-legal-entity plan returns 404 without existence leakage.
- Duplicate plan horizon+demand version returns 409 and no duplicate aggregate.
- Capture Draft/InReview appends an immutable snapshot and sets InReview/currentSnapshotId; Approved/Rejected/Archived returns 409 `SANDOP_PLAN_STATE_CONFLICT`.
- Sign-off outside InReview returns 409 `SANDOP_SIGN_OFF_STATE_CONFLICT`; wrong-plan snapshot returns 422 `INVALID_SNAPSHOT_REFERENCE`.
- Repeated role sign-off returns 409 `SIGN_OFF_ALREADY_RECORDED` without overwriting evidence.
- Same scoped key and equivalent valid payload replays original status/body with current response correlation and original event/audit correlation, no reread or second event; changed valid payload returns 409 `IDEMPOTENCY_KEY_REUSED`.
- Missing/malformed/duplicate correlation returns 400 `INVALID_CORRELATION_ID` with one rejection-only UUID in error body/header and no write. Known dependency failure is 503 `DEPENDENCY_UNAVAILABLE`; unresolved mutation commit is 503 `COMMIT_RESULT_UNRESOLVED` after scoped receipt resolution.

## 14. Authorization Convention

Tenant actor/service actor with default-deny JWT and permission checks:

- `supplychain.sandop-plans.read`
- `supplychain.sandop-plans.create`
- `supplychain.sandop-plans.snapshot.capture`
- `supplychain.sandop-plans.sign-off.record`

Shared permission definition/seed remains the platform owner's seam. A future runtime WP may consume approved keys
but cannot edit the shared permission registry without a separately authorized owner/integration task.

## 15. Gateway / API Routing Decision

Desired public family is `/api/supply-chain/sandop-plans/**` routed to port 5066. This pack does not authorize an
`ocelot.json` change. An integration-agent WP must add/verify routes and propagation of authorization, tenant,
legal-entity, correlation and idempotency headers after endpoints exist.

## 16. Acceptance Criteria

- [x] Create stores one scoped Draft plan with null currentSnapshotId referencing an exact scoped Published DEMAND ID/version fixture; this does not prove live producer validation. — measured 2026-10-11: `SandopLifecycleTests.Create_capture_signoff_preserves_prior_snapshot_and_draft_to_inreview` asserts `201`, `status=="Draft"` and `currentSnapshotId.ValueKind==JsonValueKind.Null`; `SandopAtomicityTests.Invalid_fixture_creates_nothing_in_five_effect_collections` covers the rejected-fixture side. Bounded slice on the test-only fixture seam — not live producer validation, exactly as the line says.
- [x] Draft/InReview capture appends immutable fixture ID/version/checksum/time provenance, updates plan to InReview and preserves older snapshots; no DEMAND series is stored. — measured 2026-10-11: the preserve/InReview half was already covered (two captures, `items.Length==2`, `items[0]` equals the first body). The provenance and negative halves were **not asserted anywhere**, so `SandopLifecycleTests.Capture_persists_exact_fixture_provenance_and_stores_no_demand_series` was added: it reads the raw `sandop_snapshots` document and asserts `demandPlanId=="dp-2027"`, `demandPlanVersion=="3"`, `sourceChecksum=="sha256:abc"` and `sourceCapturedAt` present, then scans the whole stored document for `quantity|series|confidence|forecast` (case-insensitive) and requires none — the scan covers the full document, not just field names, because `Provenance` and `SupplyInputRefs` are persisted as JSON strings.
- [x] InReview sign-off binds to any same-plan immutable snapshot and role; duplicate role cannot overwrite the first and five approvals do not automatically advance plan status. — measured 2026-10-11: a second sign-off for the same role answers `409 SIGN_OFF_ALREADY_RECORDED`; `All_five_role_decisions_leave_plan_in_review_and_outbox_pending` records DemandPlanning/SupplyPlanning/Finance/Operations/Executive and the plan is still `InReview` afterwards; sign-off binds to a snapshot id returned by an earlier capture of the same plan.
- [x] Three mutations use scoped durable receipt, exact-key/decoded-JSON fingerprint, original-result replay and atomic audit plus at most one Pending event; no publisher or Workflow call. — measured 2026-10-11: 4 `SandopReplayTests` (all three mutations replay with no second effect and no fixture re-read; exact key is not trimmed; a changed payload conflicts; replay survives a new client) and 7 `SandopAtomicityTests` (receipt-insert rollback, unique-index duplicate, unknown-commit recovery, write-concern uncertainty, declared 503). `sandop_outbox` holds 7 records, every one `Status=="Pending"`; no publisher or Workflow client is composed.
- [x] Current UUID is in response header/error; original UUID remains in audit/event on replay. Missing/malformed/duplicate UUID and application-generated 401 follow published fallback. — measured 2026-10-11: the fallback half is now driven over real HTTP by `SandopHttpContractTests.Correlation_and_authentication_follow_the_published_fallback`: a well-formed `X-Correlation-Id` comes back unchanged in the `X-Correlation-Id` response header **and** in `error.correlationId`; a missing one is minted fresh rather than refused; a malformed one and a duplicated one each answer `400 INVALID_CORRELATION_ID`; and a request with no bearer answers the application's own `401`. The replay half is covered at the module boundary by `SandopReplayTests`, which asserts `audit["CorrelationId"]` still equals the FIRST request's correlation after a replay under the same idempotency key. Both halves re-measured twice in a row, 25/25 each time.
- [x] Cross-scope access returns 404; missing permission returns 403. — measured 2026-10-11: `SandopIsolationTests.Tenant_and_legal_entity_cross_scope_reads_are_404` asserts `404` for a foreign TenantId and for a foreign LegalEntityId; `Cross_scope_mutation_cannot_disclose_receipt_or_plan` asserts `404 UNKNOWN_SANDOP_PLAN` on the mutation path; `SandopContractTests.Module_request_gate_requires_permission_and_preserves_exact_key_and_correlation` asserts `403` from `SandopContextMiddleware.Resolve` without the permission and `0` with it. Module boundary, not gateway HTTP — the HTTP surface stays behind the §22 uptake gate.
- [ ] Six operations and three event payloads match published SANDOP-CAPACITY 3.0.0 YAML/annex, wire `contractVersion: v1`, including 400/401/409/422/503 precedence and required/null fields.
- [x] MOD-0190 shares no persistence/internal DTOs with MOD-0192 and runs against frozen mocks. — measured 2026-10-11: `SandopCapacitySeparationTests` (3 cases then; **6 as of 2026-10-12**, when the "frozen mocks" clause below stopped being an inspection and became two asserted cases with sabotage proof — see MOD-0192:202). `Neither_module_names_a_type_of_the_other` reflects over the product assemblies and walks bases, interfaces, fields, properties, method signatures and constructor parameters in both directions — 0 offenders. `The_two_modules_persist_into_disjoint_collections` reads the collection-name literals out of each module's own persistence source and asserts the two sets are non-empty and disjoint, and that neither borrows the other's prefix. "No project reference" is deliberately NOT the evidence: the five modules compile into one assembly set and share one `IMongoDatabase`, so that test would be vacuous. Sabotage proof: the same detector fires on the real `Shipments` <-> `SourceIntake` pair, so a green result is a measurement and not an empty scan. "Runs against frozen mocks" holds in both hosts — the repository suites and `SandopCapacityHttpHost` each resolve the test-only `DemandFixtureReader`, and no production implementation exists.
- [x] Bounded E4 evidence links decisions to immutable fixture provenance without overriding source SoRs; live producer uptake and E5/G5 are separate gates. — measured 2026-10-11: this record: `docs/records/audits/2026-10/mvp6-mod0190-0192-bounded-slice-01/REPORT.md`. It links each bounded decision to immutable fixture provenance (snapshot provenance fields; checksum disagreement refused with no effect; sign-off bound to a snapshot id) and states what it is not — no HTTP surface was exercised (`WebApplicationFactory` and `HttpClient` appear zero times in either suite), the modules stay outside the composed production host, and no gateway route, UI, live DEMAND or Event Bus delivery is claimed. Live producer uptake and E5/G5 remain separate gates.

## 17. Test Expectations

- DCP-002 identity verifier and OpenAPI syntax/reference validation PASS.
- Domain tests cover plan lifecycle, snapshot immutability and sign-off uniqueness.
- Handler/API tests cover validation, RBAC, tenant/legal-entity isolation, idempotency and concurrency.
- Contract tests cover every declared success/error shape and lifecycle event example.
- Mongo integration tests use isolated DB-010 naming and tenant-first indexes.
- Prism-compatible mock smoke uses frozen `DEMAND` and `SANDOP-CAPACITY` contracts.
- Relevant service and repo architecture gates pass; G5 remains open until E5 integration evidence exists.

## 18. Ready-for-dev Checklist

- [x] Canonical ID/name passed DCP-002 on 2026-09-15.
- [x] DCP-009, domain boundary, MVP-6 brief and frozen contracts were read.
- [x] Backend/contract initial slice, shell and golden-reference decisions are explicit.
- [x] Owned objects, paths, validation, failures and acceptance are specified.
- [x] Published SANDOP-CAPACITY 2.0.0 YAML/annex and MOD-0190 consumer repin hashes verified; re-pinned to 3.0.0 after the six operations were proven identical (`docs/roadmap/plans/mvp6-text-patch-q83-01/COMPARE-0190-PIN.md`); DEMAND v1 remains fixture-only here.
- [x] Fixture-only DEMAND, exact key/name, replay and validation boundaries map to the published annex; no uncontracted endpoint or narrower key/name rule.
- [x] Bounded MOD-0183..0187 sequence evidence is recorded by Returns/Claims CT; not full E5/G5.
- [x] Owner approved trusted JWT actor/no Workflow and atomic Pending-only outbox/no publisher for this bounded slice.
- [x] The 38 prospective SandopPlans paths are absent and disjoint from MOD-0192's 43; shared composition is integration-owned. Recheck hashes at dispatch.
- [x] User/owner approved exact draft target SHA-256 `04f2e36f89cae0a21300217b63756b0cd3104c33af145d985b9fc101a83b38a2`, Phase 1.5 and isolated 38-path core DEV/VER on 2026-09-22.

Status is `ready-for-dev` for the exact isolated core scope. Shared composition and broader integration remain separately gated.

## 19. Implementation Notes

- **ASSUMPTION:** runtime feature root will be `SandopPlans`, derived from the frozen route and owned aggregate.
- **Published bounded policy:** sign-off stores an immutable decision while the plan stays InReview; no automatic approval/quorum/status event. Any future approval transition needs separate owner/contract authority.
- **ASSUMPTION:** `demandPlanVersion` is an opaque string because DEMAND v1 does not publish a stronger version type.
- MOD-0190 and MOD-0192 are parallel peers only after the shipment lane gate; neither may write the other's data.

## 20. Follow-up Items

- Retain bounded MOD-0183..0187 sequence CT evidence; do not call it full E5/G5 or shared-checkout integration.
- Keep Workflow and Event Bus delivery outside this bounded slice; later live integration needs separate producer/owner binding.
- Create an integration-agent WP for gateway and shared permission/registration changes.
- Define a separate tenant UI follow-up if product journeys require one.
- Complete G5 E5 integration across S&OP, capacity, logistics and source reconciliation.

## 21. Published-contract reconciliation and approved bounded core

The owner-approved pack binds the six operations to published YAML `9543e3f295dcabb9f7c1ab464fadfacfcbc53ada2f9bec9d32deb8f52cb02ff3` and annex `eb1df1383e637c744179abe4c8faa3b3b7ebe4cccd19738aadf41896a9311bda`. D190-01…03 bounded fixture/JWT/Pending scope and D190-04/05 candidate design were later followed by exact consumer consent/publication. The separate 2026-09-22 owner decision approved draft target SHA-256 `04f2e36f89cae0a21300217b63756b0cd3104c33af145d985b9fc101a83b38a2`, its Phase 1.5 design and isolated core DEV/VER within the 38-path allowlist. The promotion status diff has its own hash; this promoted pack is not the draft target hash. Shared Program.cs composition, live integrations and broader acceptance remain excluded.

## 22. Accepted bounded scope binding

Approved: `docs/records/decisions/2026-09/mvp6-sop-pack-promotion-owner-decision-q27-01.md`

This section records, without changing any business rule above, the Control Tower acceptance that the owner-promoted isolated pack produced. The owner decision prepared in `docs/roadmap/plans/mvp6-pack-alignment-01/mod-0190-sop/PROMOTION-DECISION.md` is recorded in the `Approved:` record above.

| Binding | Exact value |
|---|---|
| Owner-promoted isolated pack (this pack before §22) | SHA-256 `6a57769ced4396d2bc4228749a7e24b0daf36ce279930bb77c5dfdfe19fd0983`, from approved draft target `04f2e36f89cae0a21300217b63756b0cd3104c33af145d985b9fc101a83b38a2`; recorded in `docs/records/audits/2026-09/mvp6-mod0190-mod0192-isolated-dispatch-01/README.md` |
| Controlling CT acceptance | `docs/records/audits/2026-09/mvp6-mod0190-401-disposition-ct-02/SOP-22.md` SHA-256 `91de3760119f95be388332799576c5f474629e7533ee764e5aadf3271fa391cb` — ACCEPTED, approved isolated work package only |
| Row-level acceptance | `SUCCESSOR-ACCEPTANCE-MATRIX.tsv` SHA-256 `e05c0cf9f9d8c81e8c4ebbf7bf63da279ef5625ea7806cd925345266c464bb0b`; evidence index `EVIDENCE-HASHES.tsv` SHA-256 `415c3c101497d849f93945582f3901f1f4b59a143049a00e467fa302b06f8ce9` |
| Accepted source | 379-entry manifest `ae7ef59e0158113c22389ccd3eec84207418f3a859c40480e70b42ee888a9bef`; archive `8fa00d40814a81472ec4221ad909321d058dea18a11f64dd2ac16ea800ecb745` |
| Accepted composition (`Program.cs`, integration-owner surface) | `23f1b55c4af4401bad090c5069bf8c83c6cdda0d3bb1217eda7fd59320c03b85` — **re-pinned 2026-10-18** by G6 (the S&OP and Capacity §24 manifest providers, registered only where composed; evidence `docs/records/audits/2026-10/mvp6-0190-g6-sop-ui-01/REPORT.md`, `docs/records/audits/2026-10/mvp6-0192-g6-capacity-ui-01/REPORT.md`), under the opened §22 gate (`mvp6-0190-0192-section22-gate-open-owner-decision-01`); previously `fac31608f8ac377306251a8cf8d7e3871a9522ab556b8c2cdde9a345b1713687` (G6 S&OP), `00a8d1fc593a59e4f68e8aaa0b166519543f94497aef69d567dfe123904545b8` (G4), before that `a2a216be15d07fa656f5fd7da43711aa989c4a8d52cd51c58e8ded48d5d735e5` |
| Contract at acceptance | SANDOP-CAPACITY 2.0.0 YAML `9543e3f295dcabb9f7c1ab464fadfacfcbc53ada2f9bec9d32deb8f52cb02ff3`; annex `eb1df1383e637c744179abe4c8faa3b3b7ebe4cccd19738aadf41896a9311bda` |

**Composition uptake gate (CT-QUEUE Q292, owner-approved 2026-10-03; ruling Q282):** the accepted composition above stands as the target shape, and its hash is kept. **Uptake is blocked** until MOD-0188 exists and a DEMAND v1.1 returns plan ID, version and checksum. Until then this module is not composed, and its `IDemandFixtureReader` is not registered in any composed host, because the only implementation is a declared test-only fixture. Evidence: `docs/records/audits/2026-10/mvp6-q281-demand-seam-01/` (`OPTIONS.md`, `UNRESOLVED.tsv`) and CT-QUEUE Q281, Q282, Q292.
- DEMAND v1 has only `GET /plan` and `GET /forecast`, keyed by item and period, and returns no version and no checksum; this module matches plan ID + version + checksum (`OPTIONS.md` §2 item 2; `docs/analysis/contracts/demand.openapi.yaml:14-55`).
- The producer MOD-0188 is `reserved / planned` and has no pack (`OPTIONS.md` §2 item 1; `execution/registries/module-id-registry.md:284`).
- The only implementation, `Infrastructure/Features/SandopPlans/DemandFixtureReader.cs`, takes `IEnumerable<DemandFixture>`; in a composed host the set is empty and every write is refused while the module looks alive (`OPTIONS.md` §4; CT-QUEUE Q281). The accepted composition feeds it from `Sandop:DemandFixtures` only in the `Testing` environment and an empty set otherwise (`docs/records/audits/2026-09/mvp6-mod0192-http-process-dev-01/PROGRAM-COMPOSITION.patch:21-23`, whose baseline is this `a2a216be…` `Program.cs` per `SOURCE-DELTA.tsv` there).
- This `IDemandFixtureReader` is MOD-0190's own (`Domain/Features/SandopPlans/ISandopRepository.cs:3`, `MatchesAsync`). MOD-0192 has a separate interface with a different signature; they are not one shared seam (F-Q281-1, `OPTIONS.md` §4).

Accepted rows A01–A09, F01–F04A, T01–T02 and R01 are satisfied only within the boundaries stated in that matrix. F04B (application-generated 401) is NOT_APPLICABLE to the accepted pipeline and is not a waiver. T03 (broad same-host 271/276) and T04 (Loads unknown-commit 0/1) remain NON_PASS and are not waived.

**Owned paths:** the 38 paths of `docs/roadmap/plans/mvp6-mod0190-pack-phase15-close-01/OWNED-PATHS.tsv` (SHA-256 `4bfc17f4811073553f1da773748cbc3733cd554671078188d122214ee3947982`). All 38 occur in the accepted 379-entry manifest; none exists in the common checkout yet. `Program.cs` is not a MOD-0190 owned path.

**Contract drift after acceptance (open, not decided here):** canonical SANDOP-CAPACITY is now 3.0.0 (YAML `5213b5353267ad4c25d150975d6f38422bced72f678c02271b0cccf6e768adab`, annex `f9d9d5553d70e1c54af3e03924600f4c8f426de50355ae861a4d3d5cef21ee64`). The publication patch changed metadata, the annex pointer and the Capacity `createCapacityScenario` 409 only; the six S&OP operations were not edited. The MOD-0190 evidence remains bound to 2.0.0 until a CT/owner disposition re-pins it.

**r3 (2026-11-30) — contract version measured:** on `origin/main` `2cea20b67` the canonical contract is SANDOP-CAPACITY **3.1.0**, FROZEN, wire `v1` (`docs/analysis/contracts/sandop-capacity.openapi.yaml:11-12`; YAML SHA-256 `bbe466ad18d37ed99169be42d52e1939251a7b29f6cacf46398e132473f4b927`; the annex pointer is unchanged, `sandop-capacity-semantics-v3.0.0.md`). 3.1.0 (commit `7bdf0110f`, 2026-10-18, Q498) is an additive minor version: it declares a `500` `InternalError` response on all twelve operations and adds that response component. No request or response schema of the six S&OP operations changed, and `demandPlanId`, `demandPlanVersion` and `sourceChecksum` are still unconstrained strings (`docs/analysis/contracts/sandop-capacity.openapi.yaml:743-748`, `docs/analysis/contracts/sandop-capacity.openapi.yaml:797-805`). Every 3.0.0 in §3, §7, §16, §18, §23 and in the paragraph above is r1 text bound to its own pinned hashes and is left as written: moving the module's evidence pin from 3.0.0 to 3.1.0 is a CT / owner disposition, not a wording fix (TN-3 in §26.7). The r2 gate row G-3 called the canonical contract "frozen 3.0.0"; that row is corrected below.

**Still open:** common-checkout integration, gateway and shared permission registration, live DEMAND/Workflow/Event Bus delivery, UI, rollout, E5/G5 and full-module acceptance. This section is not `done` status and grants no new DEV scope.

**r2 (2026-11-25), updated by r3 (2026-11-30) — Demand v2 uptake gate (draft; owner decisions G-2, G-3, G-4 and G-6 recorded in the 2026-11-30-02 record; the gate stays BLOCKED on G-1 and G-5):**

Measured facts that changed since r1 (HEAD `d4377ac56`):

- MOD-0188 now has a pack: `execution/domains/supply-chain-execution/module-packs/MOD-0188-demand-planning.md` (`ready-for-dev`, `Diten.PlanningService` 5068, approval row `execution/approvals/approvals.tsv:104`). The registry row still reads `reserved / planned` (`execution/registries/module-id-registry.md:333`); correcting it belongs to the registry owner, not to this pack. **r4:** re-measured on `origin/main` `2cea20b67`, unchanged; tracked as hand-off H-2 (§26.7). The r1 bullet "The producer MOD-0188 is `reserved / planned` and has no pack" is r1 history.
- No DEMAND v1.1 is planned. DEMAND v1 stays FROZEN and unchanged, and new MOD-0188 / MOD-0189 flows use v2 (MOD-0188 AC-D29 and §15). The r1 criterion "a DEMAND v1.1 returns plan ID, version and checksum" therefore cannot be met as written and is read as G-1 below.
- The Demand v2 producer contract `services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml` is `2.0.0-draft.1`, DRAFT (not frozen, not published). The frozen MOD-0189 bound-run contract 1.0.0 is an in-service binding for MOD-0189 runs (K-7); it is not a producer API for MOD-0190.
- Composition today: `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:122-133` composes S&OP and Capacity only with a non-production demand fixture seed; production carries none, so both stay uncomposed.

Demand v2 identity names (producer draft; the bound-run contract uses the same vocabulary): plan identity → `revisionId` (bound-run `demandRevisionId`); version → `stateVersion` (bound-run `demandStateVersion`) and/or `contentVersion` (bound-run `demandContentVersion`); checksum → `IntegrityProof { definitionId, digest }` (bound-run `demandIntegrity`, K-1; `definitionId` is `MOD0188-CANONICAL-1/SHA-256` or `MOD0188-CANONICAL-2/SHA-256`). **r3 (G-2):** the version MOD-0190 carries is `contentVersion`; `stateVersion` is not carried (§26.1).

Uptake gate — every row is required. r3: G-2, G-3, G-4 and G-6 are decided and closed as questions (building them is DL-3, §26); G-1 and G-5 are not met, so the gate stays BLOCKED:

| # | Condition | State |
|---|---|---|
| G-1 | The Demand v2 producer contract is frozen by a central decision, with revision identity, version and `IntegrityProof` readable by a consumer outside `Diten.PlanningService` | open — DRAFT `2.0.0-draft.1`. **r4 gate chain (review F-6):** the producer freeze comes after MOD-0188 DL-3: the event schema and outbox alignment A-7 (MOD-0188 AC-D32) and the `warehouseId` count step Q-6 with its recorded result (MOD-0188 AC-D35) are producer work that MOD-0188 places before the Demand v2 freeze (MOD-0188 §15, §18). Chain: MOD-0188 r4 approved → MOD-0188 DL-3 green → central freeze decision (G-1) → real reader (G-5) → DL-3 of this pack |
| G-2 | Owner decision on the mapping of MOD-0190's `demandPlanId` / `demandPlanVersion` / `sourceChecksum` to `revisionId` / (`stateVersion` or `contentVersion`) / `IntegrityProof` | Closed (Kapandı, kayıt 2026-11-30-02): `demandPlanId` = `revisionId`; `demandPlanVersion` = `contentVersion`; `sourceChecksum` = the integrity digest in the G-3 text form; `stateVersion` is not carried (§26.1) |
| G-3 | SANDOP-CAPACITY consumer change decided: the frozen contract — **3.1.0**, measured at `docs/analysis/contracts/sandop-capacity.openapi.yaml:11-12`; r2 wrote 3.0.0 here — carries `demandPlanId`, `demandPlanVersion` and `sourceChecksum` as opaque strings; carrying `definitionId` or a typed version as its own field would need a new contract version shared with MOD-0192 | Closed (Kapandı, kayıt 2026-11-30-02): no new contract version; `sourceChecksum` carries the definition as a text prefix, `MOD0188-CANONICAL-2/SHA-256:<digest>`; a typed field, if ever needed, comes later as an additive version (§26.2). **r4 (CT decision):** the prefix is always the revision's own `definitionId`, so a `CANONICAL-1` revision is written `MOD0188-CANONICAL-1/SHA-256:<digest>` (§26.2) |
| G-4 | Transport and identity of the cross-service read: MOD-0190 runs in `Diten.SupplyChainService` (5066), the producer in `Diten.PlanningService` (5068). Gateway (`/api/v2/demand/{everything}` exists, `gateway/Diten.ApiGateway/ocelot.json:11-17`) or a direct service call; user JWT or service token; which permission (MOD-0188 §14 describes `demand.plans.consume` for the MOD-0189 service identity) | Closed (Kapandı, kayıt 2026-11-30-02): through the Gateway, with the user's own token; permission `demand.plans.consume`, granted to the S&OP planner role; no service token and no direct service call (§26.3). **r4 (record 2026-11-30-03, D-4):** the permission is granted to the planner and to the signing roles (Finance, Operations, Executive); users who only watch a plan do not get it (§26.3) |
| G-5 | A real Demand v2 reader replaces `IDemandFixtureReader`, so a composed host never runs on an empty fixture set (the K4 rule above) | open |
| G-6 | What a recorded snapshot or sign-off means when its revision later becomes `Superseded` or `Invalidated` (MOD-0190 keeps its own provenance and stores no series) | Closed (Kapandı, kayıt 2026-11-30-02): `Superseded` — the sign-off stays valid and the screen says a newer demand revision exists; `Invalidated` — the sign-off is kept, flagged as source-invalid, and the plan needs a new sign-off before its next step (§26.4). **r4 (record 2026-11-30-03, D-3):** the plan is marked source-invalidated and cannot be used; signing again is done on a new plan; the old sign-offs stay on record (§26.4) |

Fixed by the bound-run contract and not changed here: bound historical reading is for MOD-0189 runs only; MOD-0190 gets no `Superseded` content read (bound-run §7, §11). MOD-0190 reads only what the producer API grants once frozen; the bound-run names are cited only so both consumers share one vocabulary. This r2 gate also governs the uptake sentence in §23.10, which still names DEMAND v1.1 as r1 text.

## 23. Tenant UI scope (UI-REVISION-01) — GoldenReferenceSlim

Approved: `docs/records/decisions/2026-09/mvp6-sop-capacity-ui-pack-signoff-owner-decision-01.md`

This section adds the tenant UI scope approved as option A in `docs/records/decisions/2026-09/mvp6-sop-capacity-ui-scope-owner-decision-01.md`
(SHA-256 `1814672b501cda4aa3a65e40b41930c013fcea77545a43e63ffb10b237be1553`), bound to the analysis package
`docs/roadmap/plans/mvp6-ui-scope-190-192-01/` (SHA256SUMS `83c6b7e96331e246cacc9f75890b8282c32fb6bda066b2d504d66e22e0f1e985`;
`UI-SCOPE-0190.md` `2447669e1050d3bcd04817fc8cc956afbcfdba42b252a51f27307b54d7facb82`; Phase 1.5 table `PH15-UI-190.md`
`fb6ad9d8f63381822e0287a0251fb69ddfe7354ff753442c0198a4a8a9945cf8`). It stacks on §22 and changes **no** business, contract,
backend, owned-backend-path or acceptance rule in §§1–22. The frontmatter changes `shell: tenant`, `golden_reference: slim` and
`form_field_count: 5` apply to the UI only. For the UI, §9 ("`shell: none`"), §11 ("Not applicable") and the header ASSUMPTION
on `shell: none` are superseded by this section; for the backend they remain as written. `status` stays `ready-for-dev`
(backend scope, per §§21–22). This section does not by itself authorize UI code (§23.14).

### 23.1 Identity

UI revision inside MOD-0190; no FU, child or new ID. The pack author runs
`python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0190 --name "S&OP Workflow & Sign-offs"` before applying;
non-zero exit stops. The UI adds no owned object, operation, field or permission key.

### 23.2 Layout and shell contract

- `shell: tenant` → the S&OP page views (`Index.cshtml`, `Details.cshtml`) state `Layout = "_LayoutTenantShell";` explicitly; partial views (`_*.cshtml`) set no `Layout`, because an explicit Layout on a partial renders a second shell (Q64b D-02; UI-PM-01); `_ViewStart.cshtml` unchanged.
- View folder `frontend/Diten.Web/Views/SupplyChain/SandopPlans/`; routes under `/SupplyChain/SandopPlans`; no `/Platform` prefix; no `Areas/`.
- Skeleton, empty and error are three distinct states (VIEW-001 §3.1); no spinner or "Loading" text.

### 23.3 Bound operations (nothing else)

Published SANDOP-CAPACITY operations, bound by `operationId`: `createSandopPlan`, `getSandopPlan`, `captureSandopSnapshot`,
`listSandopSnapshots`, `recordSandopSignOff`, `listSandopSignOffs`. These six are identical in 2.0.0 (YAML
`9543e3f295dcabb9f7c1ab464fadfacfcbc53ada2f9bec9d32deb8f52cb02ff3`, the §22 acceptance pin) and canonical 3.0.0 (YAML
`5213b5353267ad4c25d150975d6f38422bced72f678c02271b0cccf6e768adab`); the module is pinned to 3.0.0 (§7) and the
§22 acceptance evidence stays bound to 2.0.0 for these identical operations (`docs/roadmap/plans/mvp6-text-patch-q83-01/COMPARE-0190-PIN.md`). No plan list, search, paging, edit, delete, status transition, bulk,
import/export, DEMAND lookup, Workflow, notification or Capacity call.

### 23.4 Screens, routes, permissions

Browser → same-origin MVC (`proxy-profile`, NET-001) → Gateway 5000 → SupplyChain 5066. The browser never calls 5000/5066 or holds a bearer token.

| Surface | MVC route | Gateway downstream | UI display gate | Backend |
|---|---|---|---|---|
| Entry page | GET `/SupplyChain/SandopPlans` | — | `supplychain.sandop-plans.read` | — ("Create plan", "Open plan by ID"; **no plan list**, F190-LIST) |
| Plan workspace page | GET `/SupplyChain/SandopPlans/Details/{sandopPlanId:guid}` | — | read | — |
| Get adapter | GET `/SupplyChain/SandopPlans/api/{sandopPlanId:guid}` | GET `/api/supply-chain/sandop-plans/{sandopPlanId}` | read | `getSandopPlan` |
| Create adapter | POST `/SupplyChain/SandopPlans/api` | POST `/api/supply-chain/sandop-plans` | `.create` | `createSandopPlan` |
| Snapshots list adapter | GET `/SupplyChain/SandopPlans/api/{sandopPlanId:guid}/snapshots` | GET `/api/supply-chain/sandop-plans/{sandopPlanId}/snapshots` | read | `listSandopSnapshots` |
| Capture adapter | POST `/SupplyChain/SandopPlans/api/{sandopPlanId:guid}/snapshots` | POST `/api/supply-chain/sandop-plans/{sandopPlanId}/snapshots` | `.snapshot.capture` | `captureSandopSnapshot` |
| Sign-offs list adapter | GET `/SupplyChain/SandopPlans/api/{sandopPlanId:guid}/sign-offs` | GET `/api/supply-chain/sandop-plans/{sandopPlanId}/sign-offs` | read | `listSandopSignOffs` |
| Sign-off adapter | POST `/SupplyChain/SandopPlans/api/{sandopPlanId:guid}/sign-offs` | POST `/api/supply-chain/sandop-plans/{sandopPlanId}/sign-offs` | `.sign-off.record` | `recordSandopSignOff` |
| Unsupported list/edit/delete/transition/bulk/import/export | absent | absent | — | no route, control, proxy or request |

Permission keys stay exactly as published (§14): `supplychain.sandop-plans.read`, `.create`, `.snapshot.capture`, `.sign-off.record`.
The UI check is a display decision (UAS-001 §4); `[HasPermission]` on the backend stays the authority.

Adapter headers: `Authorization` server-side only; `X-Correlation-Id` = fresh UUID per request; `Idempotency-Key` = browser
per-intent key forwarded exactly (§12). Tenant and legal entity never come from the browser (§2). Antiforgery on every POST.

> **R-2 alignment (owner decision 2026-10-18, `mvp6-0190-0192-r2-legal-entity-alignment-owner-decision-01`).** Since R-2
> (`66250b1a1`) AuthService issues no `legal_entity_id` claim, and this module's gate still required it — every real user
> got 403. The gate now reads tenant and actor from the token and the legal entity from `X-Legal-Entity-Id` only (the
> page's company choice, carried by the adapter from `?legalEntityId=`), validated by MDM (`ILegalEntityScopeValidator`,
> fail-closed: not referenceable → this module's own not-found, unavailable → 503 `DEPENDENCY_UNAVAILABLE`), exactly as
> the five shipment-bundle modules. "Never from the browser" above now reads: never from the browser *unchecked* —
> tenant stays token-only; the legal entity is the user's choice and MDM, not the caller, decides it is the tenant's and Active.
"Open plan by ID" only navigates to the workspace route; a malformed UUID is rejected client-side without a request.

### 23.5 Workspace tables — bounded DataTables v2 profile (no plan list)

The entry page has no DataTable (F190-LIST). The workspace shows a plan summary (name, horizon, demand reference, localized status,
current snapshot, created) and two client-side tables: **Snapshots** over `listSandopSnapshots` (captured at, provenance
ID/version/checksum/time, supply input reference count; the current snapshot marked) and **Sign-offs** over `listSandopSignOffs`
(snapshot, localized role, localized decision, comment, decided by as UUID, decided at). Both use `data-dt-standard="v2"`,
`DtDefaults.create()`, `stateSave: false`, `serverSide: false`; client search/sort/paging over the returned set only; no filter,
column visibility, saved view, export or QuickView. UUIDs and checksums are LTR and copyable. Absent field → "not provided";
malformed envelope → error, never empty.

### 23.6 Forms — field count and validation

`form_field_count: 5` (create form) → **GoldenReferenceSlim**; offcanvas forms only (no edit mode), `.diten-field` + icon per field.
Client checks mirror the published schemas only (required, date order, enum, length); no tightening (§8, §12).

| Form (schema) | Field | Required | UI rule |
|---|---|---|---|
| Create plan (`CreateSandopPlanRequest`) | `name` | yes | Text sent as typed; no trim or maxlength |
| | `horizonStart`, `horizonEnd` | yes | Dates; end ≥ start mirrored, server authoritative |
| | `demandPlanId`, `demandPlanVersion` | yes | Free text (F190-DEMAND); no lookup |
| Capture snapshot (`CaptureSandopSnapshotRequest`) | `demandPlanId`, `demandPlanVersion`, `sourceChecksum` | yes | Free text |
| | `sourceCapturedAt` | yes | UTC date-time |
| | `supplyInputRefs[]` (`source`, `resourceId`, `resourceVersion`) | array optional (default `[]`); each row all 3 | Repeater; order kept |
| Record sign-off (`RecordSignOffRequest`) | `snapshotId` | yes | Select from this plan's `listSandopSnapshots` only |
| | `role` | yes | DemandPlanning / SupplyPlanning / Finance / Operations / Executive |
| | `decision` | yes | Approved / Rejected; final confirmation through `window.showConfirm` (MOD-0013) |
| | `comment` | no | ≤ 2000 |

On 201 from create the browser navigates to the returned `sandopPlanId`. First-open progress: create form 0/5 required filled.

### 23.7 State-gated actions

The UI never changes plan status; it shows the server status as returned. Five approvals do not advance the plan (§16, §19).

| Action | Shown when | Key |
|---|---|---|
| Create plan | always on the entry page | `.create` |
| Capture snapshot | status Draft or InReview (§13) | `.snapshot.capture` |
| Record sign-off | status InReview and at least one snapshot listed (§13) | `.sign-off.record` |
| any other | never | — |

No native dialog, manual `Swal.fire` or inline handler.

### 23.8 Errors, replay and concurrency (published codes; localized, never raw text)

| Code (HTTP) | UI behaviour |
|---|---|
| `INVALID_REQUEST`, `INVALID_CORRELATION_ID` (400) | Localized form summary; safe field mapping only |
| `UNAUTHENTICATED` (401) | Standard session surface; JSON adapters return 401 JSON without redirect |
| `FORBIDDEN` (403) | Page: `_AccessDenied` in shell. Action: close/disable + localized denial |
| `UNKNOWN_SANDOP_PLAN` (404) | One identical safe-not-found text + support reference for unknown, foreign-scope and soft-deleted plans; workspace content removed; late responses never re-expose it |
| `SANDOP_PLAN_ALREADY_EXISTS` (409) | Specific localized message; inputs kept |
| `SANDOP_PLAN_STATE_CONFLICT`, `SANDOP_SIGN_OFF_STATE_CONFLICT` (409) | Stale-state message + support reference; plan and lists reload |
| `SIGN_OFF_ALREADY_RECORDED` (409) | "Already recorded for this role and snapshot"; sign-offs reload; the first decision stays shown |
| `IDEMPOTENCY_KEY_REUSED` (409) | Stop retry; new user intent required |
| `INVALID_DEMAND_REFERENCE`, `INVALID_SNAPSHOT_REFERENCE` (422) | Specific localized message; inputs kept |
| `DEPENDENCY_UNAVAILABLE`, `COMMIT_RESULT_UNRESOLVED` (503) | Temporarily unavailable; same-key retry; unknown commit never shown as rolled back |

Per intent: one pending request; the same key and **identical body text** on network/503 retry.
**An intent is one opened create form or command panel (snapshot capture, sign-off), not one payload** (amended 2026-10-04, Q403). The UI mints the `Idempotency-Key` when that form or panel
opens and keeps it unchanged across edits, failures and network/503 retries until it closes; only a newly opened form or panel is a new
intent with a new key. A user who edits while the outcome is unknown resends under the same key, so a committed first attempt answers
409 `IDEMPOTENCY_KEY_REUSED` instead of creating a second record. On that 409 the UI stops, keeps the inputs, tells the user the
request was already received with different values and that a different request needs a new form, and never mints a key to get past it.
Measured on Returns (MOD-0186), whose create and command surfaces have this shape, by R-2 (`docs/records/audits/2026-10/mvp6-r2-returns-ui-01/evidence/traps-browser.md` §T2): a key re-minted per payload created **two Returns from one intent**; one key per opened form gave 409 and **one** Return.
Acceptance row SU-14 below still reads "edited payload new intent"; its replacement is proposed to the owner in `docs/records/audits/2026-10/mvp6-q403-intent-definition-01/REPORT.md`.
A replayed 201 is shown as completed, then the workspace reloads; a replay body is never shown as current state. The response
`X-Correlation-Id` is a copyable support reference.

### 23.9 Localization, UAS-001, accessibility

Seven tenant languages (en, tr, fr, es, zh, ar, ru) in `Resources/Views/SupplyChain/SandopPlans/{SandopPlansIndex,SandopPlanDetails}.{lang}.resx`,
marker classes `SandopPlansIndex` and `SandopPlanDetails`, `_IndexL10n.cshtml`/`_DetailsL10n.cshtml` JSON bridges + `index.l10n.js`/`details.l10n.js`.
Keys: the list in `UI-SCOPE-0190.md` §7 (titles, field labels, the five status, five role and two decision values) plus one key per
error code in §23.8; shared toolbar words from `SharedResource`; no English placeholder in other languages, no hardcoded fallback.
Arabic RTL; UUIDs, versions, checksums and timestamps LTR-isolated; 390/768/1024/1440 without horizontal overflow; keyboard focus/Escape in
offcanvas and dialogs. UAS-001: without `.read` only `_AccessDenied` inside the shell (no title, form, table, skeleton, button, toast
or redirect); no control without its key.

### 23.10 Owned UI paths (32, new files only), protected paths, shared handoff

Owned: `frontend/Diten.Web/Controllers/SupplyChainSandopPlansController.cs`; `frontend/Diten.Web/Models/SupplyChain/SandopPlans/SandopPlanViewModels.cs`;
`frontend/Diten.Web/Views/SupplyChain/SandopPlans/{SandopPlansIndex.cs, SandopPlanDetails.cs, Index.cshtml, Details.cshtml, _CreateOffcanvas.cshtml, _CaptureSnapshotOffcanvas.cshtml, _RecordSignOffOffcanvas.cshtml, _IndexL10n.cshtml, _DetailsL10n.cshtml}`;
`frontend/Diten.Web/wwwroot/assets/js/SupplyChain/SandopPlans/{index.js, index.l10n.js, details.js, details.l10n.js}`;
`frontend/Diten.Web/Resources/Views/SupplyChain/SandopPlans/SandopPlansIndex.{en,tr,fr,es,zh,ar,ru}.resx`;
`frontend/Diten.Web/Resources/Views/SupplyChain/SandopPlans/SandopPlanDetails.{en,tr,fr,es,zh,ar,ru}.resx`;
`frontend/Diten.Web.Tests/{Controllers/SupplyChainSandopPlansControllerTests.cs, Forms/SandopPlanFormContractTests.cs, JavaScript/SandopPlanDetailsBehaviorTests.cs}`.
These are separate from, and add nothing to, the 38 backend owned paths of §22.

> **As built (amended 2026-10-18, G8 L7; owner go "continue development").** The G6 build uses one localizer marker for both pages, so there is no `*Details.cs` marker, `*Details.*.resx`, `_DetailsL10n.cshtml` or `details.l10n.js`: the workspace reuses `_IndexL10n.cshtml` + `index.l10n.js` and `SandopPlansIndex.{7}.resx`. Owned as built: views `Index.cshtml`, `Details.cshtml`, `_CreateEditOffcanvas.cshtml`, `_CaptureSnapshotOffcanvas.cshtml`, `_SignOffOffcanvas.cshtml`, `_IndexL10n.cshtml`, `SandopPlansIndex.cs`; scripts `index.js`, `index.l10n.js`, `details.js`; model `Models/SupplyChain/SandopPlans/SandopPlanPermissions.cs`; tests `Controllers/SupplyChainSandopPlansControllerTests.cs`, `JavaScript/SandopPlansPageTests.cs`, `Lists/SandopPlansPageRenderTests.cs`. The create offcanvas keeps the shared `_CreateEditOffcanvas.cshtml` name (create-only). Same surface and behaviour; the independent VER audited exactly this set (`docs/roadmap/plans/mvp6-0190-0192-g8-ver-01/REPORT.md`).

Protected for the UI writer: all backend source (including `Features/SandopPlans/**` and service `Program.cs`), contracts/annexes,
`gateway/**`, shared layouts/partials/JS/CSS, `SharedResource.*.resx`, frontend `Program.cs`/DI, navigation/module/permission catalogues,
`frontend/Diten.Web/tests/diten-field-icons.test.js`, other modules' UI files (including MOD-0192), Golden Slim (read only), packs,
registries, `.antigravity/**`, guards, existing records and Git state.

One CT-appointed **integration owner** alone delivers exact diffs for: gateway routes (**listed, not edited here**): GET+POST
`/api/supply-chain/sandop-plans`, GET `/api/supply-chain/sandop-plans/{sandopPlanId}`, GET+POST `/api/supply-chain/sandop-plans/{sandopPlanId}/snapshots`,
GET+POST `/api/supply-chain/sandop-plans/{sandopPlanId}/sign-offs`, explicit routes with OPTIONS (NET-001), `/sandop-plansXYZ` not matched (§15);
page/permission registration; tenant navigation and Ctrl+K with registry-reconciled codes; shared L10n nav keys in 7 languages;
the `ICON_MAP` entries; the DCP-009 §21.1 exclusion change; and uptake of the accepted S&OP backend (38 paths + approved composition)
into the integrated target. That uptake is held by the §22 composition uptake gate (CT-QUEUE Q292): it does not start until MOD-0188
exists and DEMAND v1.1 returns plan ID, version and checksum.

### 23.11 Single acceptance matrix (UI) — early vertical slice first

No row has run. HTTP/browser/DB expectations follow §§13 and 16 and the tables above.

| ID | Criterion | Readiness |
|---|---|---|
| SU-VS1 | Early vertical slice: real-Auth actor with all four keys creates a plan on the exact DEMAND fixture (201 Draft, no current snapshot), captures a snapshot (201; plan InReview; snapshot listed and marked current), records one Approved sign-off after confirmation (201); reload shows the same rows; plan stays InReview; DB +1 plan, +1 snapshot, +1 sign-off, 3 receipts, 3 audits, 3 Pending events | BLOCKED (target, gateway, permission seed, fixture seed) |
| SU-01 | Same-origin chain: browser requests only `/SupplyChain/SandopPlans/**`; none to 5000/5066; no bearer token in the browser | BLOCKED (gateway) |
| SU-02 | Entry page issues no list request; malformed UUID blocked client-side; unknown ID → safe-not-found | READY |
| SU-03 | Skeleton / empty / error distinct in workspace and both tables | READY |
| SU-04 | UAS-001 without `.read` | READY |
| SU-05 | Action gating by key and status (§23.7); direct POST without key → 403, zero writes | READY |
| SU-06…SU-08 | Create (5 fields), capture (4 + repeater, `[]` when empty) and sign-off (snapshot from list, enums, comment ≤ 2000) body parity with the schemas; no trim or tightening | READY |
| SU-09 | Sign-off confirmation through `window.showConfirm`; no native dialog | READY |
| SU-10 | Duplicate role/snapshot → 409 `SIGN_OFF_ALREADY_RECORDED`; first decision unchanged in DB and UI | READY |
| SU-11 | Capture outside Draft/InReview → 409 `SANDOP_PLAN_STATE_CONFLICT`; sign-off outside InReview → 409 `SANDOP_SIGN_OFF_STATE_CONFLICT`; reload | READY |
| SU-12 | Five approvals do not change the displayed status | READY |
| SU-13 | Unknown, foreign-scope and soft-deleted plan → identical safe-not-found | READY |
| SU-14 | Idempotency: same key and body on retry; replay shown as completed; edited payload new intent; `IDEMPOTENCY_KEY_REUSED` stops | BLOCKED (DN-01) |
| SU-15, SU-16 | 422 demand/snapshot reference messages with inputs kept; 503 same-key retry, unknown commit not shown as rolled back | READY |
| SU-17 | 7 languages + RTL; LTR isolation; 390/768/1024/1440; keyboard | READY |
| SU-18 | Family routing `/sandop-plansXYZ`; regression incl. S&OP backend suites on target | BLOCKED |
| SU-19 | Source→binary→process→browser binding | READY |
| SU-20 | PNG via supported export only | BLOCKED (PRES-183-04) |

OUT at the start (scope rows, approved as option A): SU-SCR-01 plan list / search / paging / filters — **no plan list: the contract has
no list operation** (O-01, F190-LIST); SU-SCR-02 edit, delete, archive, bulk (O-02); SU-SCR-03 plan status change (O-03);
SU-SCR-04 overwrite/delete of snapshots or sign-offs (O-04); SU-SCR-05 DEMAND lookup, forecast series, quantities (O-05);
SU-SCR-06 Workflow tasks, notifications, Event Bus, live producers (O-06); SU-SCR-07 import/export, column visibility, saved views,
foreign QuickView (O-07); SU-SCR-08 Capacity data (O-08); SU-SCR-09 generic `verify_datatable_page.py --reference slim` as acceptance
(run and kept as a record only).

### 23.12 Test expectations (UI)

Module tests in the three owned test files; `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module SandopPlans --reference slim`
run and recorded (SU-SCR-09); RESX parity 7/7 for both markers with no placeholder; build of frontend, gateway and SupplyChain service
on the integrated target; real-Auth browser smoke with read-only, create, capture and sign-off identities in separate profiles;
`grep` scans for native dialogs, inline handlers and "Permission denied"/"Forbidden" text; independent VER on a frozen source.

### 23.13 Remaining gaps (recorded, not decided here)

- **F190-LIST:** no plan browsing; users reach a plan only by the ID returned on create or pasted in. A list needs a versioned contract change (§5).
- **F190-DEMAND:** demand references are free text and usable with the exact fixtures only until live DEMAND.
- **F190-PIN:** resolved — pinned to 3.0.0 (§7); the six operations are identical to 2.0.0 (`docs/roadmap/plans/mvp6-text-patch-q83-01/COMPARE-0190-PIN.md`).
- **F190-ENT:** backend entity base differs from `entity_base: EntityBase` (PH15-UI-190 row 4); recorded only.
- **Decided-by display:** `decidedBy` is a UUID; a person name needs a user lookup that is out of scope.
- **Verifier tension:** the generic DataTable verifier expects a list page; record-only until a scope-aware profile (DN-02 / PRES-183-03) exists.
- G-TARGET integrated target; S&OP backend absent from the common checkout; DN-01 retry policy; PNG; nav codes; DCP-009 §21.1 exclusion; G-ICONMAP.

### 23.14 Effort and authorization boundary

O/M/P (person-hours, option A; replaces `0190-1-REMAINING` 4.8/8/12.8 and `0190-4-REMAINING` 33.6/56/112 and is the UI sub-item of
`0190-5-REMAINING` 19.2/32/51.2 and `0190-6-REMAINING` 14.4/24/38.4; not additive): pack/Phase 1.5 4/8/16; frontend 28/44/72;
shared integration 8/14/24; independent UI VER 12/20/36; **total 52/86/148** (`ESTIMATE.tsv` `03669f33abb67a6be2ebdd1ae4e17fa26a7566d9190dc5d551f4969076a109e3`).

Not authorized by this section: UI code other than under the owner's separate decisions of 2026-09-26 ("modules first", draft
overlays; CT verdict Q64a F2) and a versioned UI dispatch; gateway, permission, navigation, L10n, icon-map or DCP edits except by the
single integration owner; contract or backend changes; `done` status; commit or push.

## 24. Self-registration

Approved: `docs/records/decisions/2026-09/mvp6-sop-capacity-ui-pack-signoff-owner-decision-01.md`

**Authority:** `docs/records/decisions/2026-09/mvp6-self-registration-design-owner-decision-01.md` (D1–D5 = A). **Design:** [`mvp6-self-registration-prep-01`](../../../../docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md) (MANIFESTS.md, NAV-L10N-KEYS.tsv, TEST-PLAN.md); MANIFESTS.md recorded MOD-0190 as "no UI scope → no manifest now", which §23 lifts.
**Foundation:** DCP-009 §21 (single integration owner).
This section specifies; it authorizes no code, `Program.cs`, `.csproj`, appsettings, `SharedResource`, Platform or gateway change, no new permission key or ID, and no commit, push or stash.

### Identity (D3 = A)

| Field | Value |
|---|---|
| ModuleCode / ModuleName / DisplayName | `sop-workflow-signoffs` / `SopWorkflowSignoffs` / `S&OP Workflow & Sign-offs` |
| Domain / Service | `SupplyChainExecution` / `DitenSupplyChainService` |
| ModuleVersion / IsTenantAssignable / IsBaseline | `1.0.0` / true / false |
| SortOrder / Icon (SOFT, proposed) | 440 / `bx-check-double` |
| Provider / tests (proposed paths) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/SopWorkflowSignoffsManifestProvider.cs` / `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/SopWorkflowSignoffsManifestProviderTests.cs` |
| Scope | every RoutePath starts with `/SupplyChain/`, none with `/Platform/` → Tenant |

### Pages

| PageCode | DisplayName | RoutePath | RequiredPermission | Parent | Nav | PageType | Sort |
|---|---|---|---|---|---|---|---|
| `SANDOP_PLANS` | S&OP Plans | `/SupplyChain/SandopPlans` (§23.4; not a route yet) | `supplychain.sandop-plans.read` | — | **true** | List (entry page without table, F190-LIST) | 10 |
| `SANDOP_PLAN_DETAILS` | S&OP Plan | `/SupplyChain/SandopPlans/Details/{sandopPlanId:guid}` | `supplychain.sandop-plans.read` | `SANDOP_PLANS` | false | Detail | 11 |

### Actions

| Page | ActionCode | DisplayName | PermissionKey | Placement | Dangerous |
|---|---|---|---|---|---|
| `SANDOP_PLANS` | `CREATE` | Create Plan | `supplychain.sandop-plans.create` | Toolbar | no |
| `SANDOP_PLAN_DETAILS` | `CAPTURE_SNAPSHOT` | Capture Snapshot | `supplychain.sandop-plans.snapshot.capture` | Toolbar | no |
| `SANDOP_PLAN_DETAILS` | `RECORD_SIGN_OFF` | Record Sign-off | `supplychain.sandop-plans.sign-off.record` | Toolbar | no (final decision; confirmation dialog) |

Existing keys only: `SandopPermissions` constants `Read`, `Create`, `Capture`, `SignOff` (accepted isolated source, archive `8fa00d40…b745`). Pages and buttons mirror the §23 tenant UI scope.

### Navigation keys (0/7 present today)

| Key | Required languages | Ships with |
|---|---|---|
| `Nav.Module.SOPWORKFLOWSIGNOFFS` | en, tr, fr, es, zh, ar, ru | this provider |
| `Nav.Page.SANDOPPLANS` (amended 2026-10-18, G8 L2: the runtime looks up `Nav.Page.` + `NavNameLocalizer.Normalize(PageCode)`, which drops `_`; `Nav.Page.SANDOP_PLANS` never resolves) | en, tr, fr, es, zh, ar, ru | this provider |

Values are added to `frontend/Diten.Web/Resources/SharedResource.{lang}.resx` by the integration owner and reviewed by the l10n agent (no empty value, no English placeholder, no key echoing its own name). This pack does not supply or approve values.

### Tests (TEST-PLAN.md §2; all required before the module counts as closed)

| ID | Pass condition |
|---|---|
| M-01 | Identity exactly as above; `IsTenantAssignable` true |
| M-02 | Every manifest `RequiredPermission` / `PermissionKey` is in the reflected `public const string` fields of `SandopPermissions` |
| M-03 | Every reflected key is in the manifest or on the API-only allow-list with a reason: none expected (all four constants are modeled) |
| M-04 | Manifest RoutePaths = the frontend view-route set of `SupplyChainSandopPlansController` (§23.4; to be built), counts equal (cross-checked by W-01) |
| M-05 | The action table above equals the manifest actions per page (code, key, placement, dangerous flag) |
| M-06 | PageCodes, RoutePaths and ActionCodes (per page) unique, case-insensitive |
| M-07 | Exactly one `IsNavigationVisible` page, with a null parent; every other page has a parent |
| M-08 | No RoutePath starts with `/Platform/` |

Shared guards W-01…W-04 and reconcile-state R-01…R-04 (DCP-009 §21.3) must also be green for this module.

### Ship rule (D4 = A)

The provider, its `AddSingleton<IModuleManifestProvider, …>` line and its navigation keys ship **together with this module's UI** in the integrated target, never ahead of it (SR-D4 overlay built with the UI, applied only at final integration).

### Open gaps (carried, not solved)

1. `SandopPermissions.cs` exists only in the accepted isolated source, not in the common checkout.
2. Closed: DCP-009 §21.1 no longer excludes MOD-0190 (applied DCP-009 text SHA-256 `ab728d67662037cd6bb73a8f5ad89f82c8fac64f2faf364d72d874cd21328fdf`; approved in `docs/records/decisions/2026-09/mvp6-text-patch-q83-signoff-owner-decision-01.md` (SHA-256 `d27458e19cda13c7453bd3c5378c22286078b3551f081ae5d91f0db1aff381da`)).
3. The S&OP UI is scoped (§23) but not built; routes and actions are re-checked against the built UI (M-04/M-05, W-01/W-02).
4. Runtime tests R-02…R-04 need a native executor and the integrated target.

## 25. Changelog

- **r4 (2026-11-30) — r3 review findings and decisions D-3 / D-4, draft.** Author: module-pack-author agent (Claude, WMS CT session); approver: Beste (author ≠ approver). Source: independent review of r3 `docs/records/reviews/MOD-0190/2026-11-30-4f4da885.md` (KOŞULLU, F-1…F-6); owner decisions `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §2 (D-3, D-4; Beste), whose closing sentence leaves the CANONICAL-1 prefix and the 3.1.0 routing to CT in r4; measured on origin/main `2cea20b67`. Changed: künye `revision`; r4 note before the slice table; `Teslim dilimleri` (evidence-level cells of DL-1 and DL-2 now `E4`; `Dependencies` added to DL-3; r4 paragraph on evidence level, first approval row and shell); §7 (routing note); §9 and §11 (pointer sentences); §22 (registry bullet; gate rows G-1, G-3, G-4, G-6 — r4 additions, the r3 text of each row kept); §26 intro; §26.2 (sign-off sentence corrected; CT decision on the CANONICAL-1 prefix in place of the TN-2 sentence); §26.3 (headers, D-4 roles, per-operation read table); §26.4 (rewritten for D-3); §26.5 (AC-DV02 and AC-DV03 extended, AC-DV04 rewritten); §26.6 (r4 tests); §26.7 (TN-2, TN-3, TN-4, H-1 rows; new rows D-3, D-4, H-2; gates); new §26.8 (closure table); this entry. Nothing of r1 deleted; no r1 AC, owned path, pinned hash or business rule changed; the r1 3.0.0 pins are left as written (TN-3). r3 text: commit `94735a81e`, LF sha256 `4f4da885e162a51d0b1245aa0276cf3b9cc02e5329aec6080e1fc707b081b43a`; it received no approval row. Identity preflight re-run 2026-11-30: OK. No new owner question; the gate stays BLOCKED on G-1 and G-5; CT proposals (two wire codes, one audit action name) and the open technical note TN-4 are in §26.7.
- **r3 (2026-11-30) — Demand v2 owner decisions, draft.** Author: module-pack-author agent (Claude, WMS CT session); approver: Beste (author ≠ approver). Source: `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` item 1 (commit `11a00dba2`; G-2, G-3, G-4, G-6), questions and reasons `docs/records/decisions/2026-11/demand-v2-open-questions-plain-2026-11-27.md`; `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN (unchanged); measured on origin/main `2cea20b67`. Changed: künye `revision`; r3 note and new `Teslim dilimleri` table (DL-1…DL-3) before §1; §22 — r3 paragraph on the measured contract version (3.1.0, not 3.0.0), r2 gate block heading, the identity-names sentence, the gate intro and gate rows G-2, G-3, G-4, G-6 (closed; G-3 row now reads 3.1.0); new §26 (DL-3: mapping, checksum text, read path, later source state, AC-DV01…AC-DV06, tests, status table, gates); this entry. Nothing of r1 deleted; no r1 AC, owned path, pinned hash or business rule changed; the r1 3.0.0 pins are left as written (TN-3). r2 text: commit `103c6b2fe`, LF sha256 `ade0fc91f9f5c94514df5e861372456cee3db0965d44d8eda5586eb06f42c11f`; it received no approval row. Identity preflight re-run 2026-11-30: OK. No owner question open; the gate stays BLOCKED on G-1 and G-5; notes TN-1…TN-4 and hand-off H-1 are in §26.7.
- **r2 (2026-11-25) — Demand v2 uptake gate, draft.** Author: module-pack-author agent (Claude, WMS CT session); approver: Beste (author ≠ approver). Source: `execution/domains/supply-chain-execution/work-packs/WP-MOD0189-BOUND-RUN-CONTRACT.md` 1.0.0 FROZEN and `docs/records/decisions/2026-11/mod0188-demand-v2-field-names-owner-decisions-01.md` K-1…K-12 (commit `66b165806`); measured at HEAD `d4377ac56`. Added: künye `approval_status` and `revision`; the r2 block at the end of §22; this section. Nothing of r1 deleted; no AC, owned path, hash or business rule changed. Identity preflight re-run 2026-11-25: OK. Open questions: G-2, G-3, G-4, G-6 (§22 r2).
- **r1 (text at HEAD `d4377ac56`, LF sha256 `eb942e08bd15d1805bc866ce24892ff38cb75b909a0421cc5d54fd1eeeea091b`)** — owner-promoted isolated pack (§21–§24). Revision label given retroactively by r2.

## 26. Demand v2 uptake (r3)

> Draft, DL-3. Owner decisions: `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-02.md` item 1 (Beste, 2026-11-30); questions and measured reasons: `docs/records/decisions/2026-11/demand-v2-open-questions-plain-2026-11-27.md`. Measured on `origin/main` `2cea20b67`. This section grants no code scope: r3 needs its independent review (CT-APR-02) and approval row (CT-APR-01), and the §22 gate stays BLOCKED until G-1 and G-5 are met. No r1 rule, AC, owned path or pinned hash is changed by this section. **r4:** owner decisions D-3 and D-4 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-30-03.md` §2) and the findings of the r3 review (`docs/records/reviews/MOD-0190/2026-11-30-4f4da885.md`) are worked into §26.2–§26.7; the closure table is §26.8. Where this section says r3 must be approved, read r4.

### 26.1 Field mapping (G-2)

| MOD-0190 field (SANDOP-CAPACITY 3.1.0, `string`) | Demand v2 source | Rule |
|---|---|---|
| `demandPlanId` | `revisionId` | The identity of the Demand v2 revision, as text |
| `demandPlanVersion` | `contentVersion` | The immutable content version of that revision, as text (text form: TN-1). It does not change when the state of the revision changes |
| `sourceChecksum` | `IntegrityProof { definitionId, digest }` | The prefixed text of §26.2 |
| not carried | `stateVersion` | It rises on state transitions such as `Published → Superseded`; carrying it would make an unchanged sign-off look different over time |

A sign-off answers one question: which content was approved. The content version never changes; the state version does. The MOD-0189 bound-run contract keeps the two apart in the same way (`demandContentVersion` next to `demandStateVersion`, bound-run §2). MOD-0190 still stores references and provenance only, never demand series or quantities (§2).

### 26.2 Checksum text (G-3)

No new SANDOP-CAPACITY version is opened. `sourceChecksum` stays the unconstrained string of the frozen 3.1.0 contract (`docs/analysis/contracts/sandop-capacity.openapi.yaml:797-805`) and carries the checksum definition as a text prefix:

`MOD0188-CANONICAL-2/SHA-256:<digest>`

- The prefix is the `definitionId` of the revision's `IntegrityProof`, followed by one colon. `<digest>` is the producer's digest, 64 upper-case hexadecimal characters (bound-run K-1). MOD-0190 copies it as read: it does not re-compute, re-case or re-format it.
- Create and capture compare with what the producer returns: create compares identity and version, capture compares the whole checksum text, prefix included. A missing or unknown prefix, a digest of another length, or any difference is the already published 422 `INVALID_DEMAND_REFERENCE` with zero writes (§13). No new error code is added, because no contract version is opened. **r4 (review F-3):** r3 wrote "capture and sign-off" here, which was wrong for sign-off: `RecordSignOffRequest` carries `snapshotId`, `role`, `decision` and `comment` only and no demand field (`docs/analysis/contracts/sandop-capacity.openapi.yaml:874-890`), and `recordSandopSignOff` does not declare `INVALID_DEMAND_REFERENCE`. What a sign-off reads from the producer is the source state only (§26.3 table, §26.4).
- The contract's own example already shows a prefixed value (`sourceChecksum: sha256:ee56d4f9a3c8`, `docs/analysis/contracts/sandop-capacity.openapi.yaml:147`); the six operations and the three event payloads validate against 3.1.0 unchanged.
- A separate typed field for the definition, if it is ever needed, comes later as an additive contract version shared with MOD-0192. This revision changes neither the contract file nor the MOD-0192 pack.
- The decided text names `MOD0188-CANONICAL-2/SHA-256`, the definition of method-origin Published revisions. A manually published revision carries `MOD0188-CANONICAL-1/SHA-256` in its `IntegrityProof` (MOD-0188 §15, §19). **r4 — CT decision (review F-2; the 2026-11-30-03 record, §2, leaves the CANONICAL-1 prefix to CT in r4):** the prefix is always the revision's own `definitionId`. A manually published revision is therefore written `MOD0188-CANONICAL-1/SHA-256:<digest>`. A `CANONICAL-1` digest is never relabelled with a `CANONICAL-2` prefix, and the only two known prefixes are the two `definitionId` values of bound-run K-1. The owner decision G-3 fixed the text form on the `CANONICAL-2` example; this CT decision applies the same form to `CANONICAL-1` and adds no rule of its own: the prefix says which definition produced the digest, and naming the wrong one would make the checksum unverifiable. TN-2 is closed.

### 26.3 Read path and identity (G-4)

- MOD-0190 runs in `Diten.SupplyChainService` (5066); the producer runs in `Diten.PlanningService` (5068). The read goes through the Gateway (5000) on the existing route `/api/v2/demand/{everything}` (`gateway/Diten.ApiGateway/ocelot.json:11-17`). There is no direct call to the producer's service port and no new Gateway route, so `ocelot.json` does not change and no integration-agent task arises from this decision.
- Identity is the calling user's own token, forwarded unchanged. There is no service token (no service-token infrastructure exists) and none is introduced. Tenant and LegalEntity stay server-resolved on both sides; MOD-0190 still accepts neither in a request body (§2). **r4 (review F-3) — headers:** the reader sends four things with every producer call: the caller's `Authorization` header unchanged, `X-Tenant-Id`, `X-Legal-Entity-Id` and `X-Correlation-Id`. `X-Legal-Entity-Id` is the legal entity MOD-0190 already resolved for the request: it comes from the request header and is validated against MDM as an active company of the tenant (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Features/SandopPlans/SandopContextMiddleware.cs:21-25`), never from a body. The producer needs both scope headers: without a valid `X-Tenant-Id` that equals the token's tenant it answers 400 or 404 (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/DemandTenantMiddleware.cs:25-38`), and it takes `X-Legal-Entity-Id` as an untrusted hint that it verifies itself (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/RevisionReadController.cs:13-16`). When the producer refuses the legal entity, the read is refused; MOD-0190 does not retry with another one.
- Permission: `demand.plans.consume`, which already guards the producer read (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/RevisionReadController.cs:13`). It is granted to the S&OP planner role. That grant is a role / permission-template change outside this pack's owned paths; it is hand-off H-1 to the owner of role templates and is not made by this pack (§14). **r4 (record 2026-11-30-03 §2, D-4):** the permission is granted to the planner and to the signing roles (Finance, Operations, Executive). Users who only watch a plan do not get it: they see the plan status, not the demand summary. The contract's sign-off roles are `DemandPlanning`, `SupplyPlanning`, `Finance`, `Operations` and `Executive` (`docs/analysis/contracts/sandop-capacity.openapi.yaml:884`); the decision names the planner and three signing roles, and this pack reads "the planner" as whoever signs as `DemandPlanning` or `SupplyPlanning`. H-1 therefore grants the permission to every platform role that may record a sign-off in any of the five sign-off roles; a signer without it is refused, never waved through.
- Fail closed: a user without the permission, a producer answer of 404 for an out-of-scope revision, or an unreachable producer all refuse the capture with zero writes. The published precedence and codes of the six operations apply (§13); MOD-0190 never falls back to a fixture, a cached value or an empty set (the K4 rule, §22).
- MOD-0190 reads only what the frozen producer API grants (G-1). It gets no `Superseded` content read: bound historical reading belongs to MOD-0189 runs only (bound-run §7, §11). Which producer operations are called is written when G-1 freezes the producer contract; none is assumed here.
- The same pattern is already used elsewhere in SupplyChain and in the MOD-0142-FU01 S-1 decision (questions record, G-4).

**r4 — which operation reads what, and with whose token (review F-3):**

| MOD-0190 operation | Caller | What it needs from the producer (through the Gateway, caller's token) | Needs `demand.plans.consume` | Refused when |
|---|---|---|---|---|
| `createSandopPlan` | planner | identity and content version of a `Published` revision | yes | the producer does not confirm the reference as `Published` in the caller's scope: published 422 `INVALID_DEMAND_REFERENCE`; producer unreachable: published 503 `DEPENDENCY_UNAVAILABLE`; zero writes |
| `captureSandopSnapshot` | planner | identity, content version and `IntegrityProof` of the plan's revision; the whole checksum text is compared (§26.2) | yes | as above; also when the plan is marked source-invalidated (§26.4); zero snapshots |
| `recordSandopSignOff` | signer, in any of the five sign-off roles | the source state of the plan's revision; no content | yes | source `Invalidated` or plan already marked: refused, zero sign-offs (wire code: TN-4); state unreadable or producer unreachable: published 503 `DEPENDENCY_UNAVAILABLE` |
| `getSandopPlan`, `listSandopSnapshots`, `listSandopSignOffs` | anyone with `supplychain.sandop-plans.read` | nothing for the stored data; the `Superseded` notice needs a live state read, made only with the token of a caller who holds the permission (where that read is made is part of TN-4) | no | never refused for a missing `demand.plans.consume`: a viewer gets the stored plan, its status and the stored source-invalidated mark, and no demand summary (D-4) |

A planner or signer who lacks `demand.plans.consume` is refused with zero writes; the wire code of that refusal is part of TN-4. Which producer operations supply these reads is written when G-1 freezes the producer contract; none is assumed here. Whether a further capture is possible on a plan whose revision has become `Superseded` depends on what the frozen producer API returns for a superseded revision (MOD-0190 gets no `Superseded` content read); the recorded snapshots and sign-offs stay valid either way (§26.4).

### 26.4 A source revision that changes state later (G-6)

| Source revision state | Recorded snapshot and sign-off | Plan | What the user sees |
|---|---|---|---|
| `Published` | valid | usable | nothing extra |
| `Superseded` | stay valid | usable; the notice does not block | a notice that a newer demand revision exists (callers who hold `demand.plans.consume`) |
| `Invalidated` | kept, never deleted or changed | marked source-invalidated and unusable: no new capture, no new sign-off, not accepted as input to a next step | the mark on the plan, also for viewers without the demand permission, because it is the plan's own stored state |

- `Superseded` is the normal life cycle: the approved content was not wrong. `Invalidated` says the content was wrong. Neither silent deletion nor silent validity is acceptable; both would leave a false trail.
- The state comes from the producer's authoritative status, read through the §26.3 path. An event alone is not authority (MOD-0188 §15).
- MOD-0190 keeps only the source identity, version and checksum text; it stores no series. Old snapshots and sign-offs remain as history in both cases (§8: append-only evidence).
- **r4 — owner decision D-3 (a) (record 2026-11-30-03 §2; review F-1):** when the source of a signed plan becomes `Invalidated`, the plan is marked source-invalidated and cannot be used; signing again is done by opening a new plan version; the old sign-offs stay on record. This replaces the r3 wording "refused until the plan is signed again", which could not be built on the r1 rules: one decision per snapshot and role (unique index `sandop_role_snapshot`, `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/SandopPlans/SandopSchema.cs:18`, and 409 `SIGN_OFF_ALREADY_RECORDED`), 409 `SANDOP_PLAN_STATE_CONFLICT` on capture for an `Approved`, `Rejected` or `Archived` plan, and a capture that must match the plan's demand version (§12), so the corrected revision can never be captured on the old plan. D-3 resolves this without changing an r1 rule.
- **New plan version, in this module's terms.** SANDOP-CAPACITY has no plan-version field (`SandopPlan`, `docs/analysis/contracts/sandop-capacity.openapi.yaml:749-787`); a plan is identified by its horizon and its demand reference. The new version is therefore a new plan, created with `createSandopPlan` for the same horizon and the new `Published` demand revision. The uniqueness rule allows it: the active-plan unique index includes `DemandPlanId` and `DemandPlanVersion` (same file as above, line 16), and a new revision has a new `revisionId`. Capture and sign-off then run on the new plan under the unchanged r1 rules. The old plan is not deleted, archived or edited by this. The contract has no field that links the new plan to the one it replaces, and none is assumed (TN-4).
- **Where the mark lives.** It is service-internal state on MOD-0190's own plan record. It is not a value of the contract `status` (a closed enum of `Draft`, `InReview`, `Approved`, `Rejected`, `Archived`), the plan's `status` is not changed by it, and 3.1.0 declares no field for it. The mark is set when an authoritative state read made through the §26.3 path returns `Invalidated`. There is no service token and no background reader (G-4), so the mark is set by the first such read after the invalidation: a capture, a sign-off, or a view by a caller who holds `demand.plans.consume`. Until that read the plan is not yet marked; the same read refuses the capture or sign-off that triggered it. Once set, the mark is never cleared: an `Invalidated` revision does not become valid again (MOD-0188 §19).
- **The mark write is audited.** It is a write, so it has an audit record in the same transaction as the mark; the actor is the user whose request made the read. Audit action name: `SandopPlanSourceInvalidated` (CT proposal, confirmed with the approval of this revision). No lifecycle event is emitted for it, because the frozen contract defines three event payloads and none for this; the three stay unchanged.
- **Display.** The mark is shown on the plan page, and the `Superseded` notice is shown to callers who hold the demand permission. How the two reach the screen is the open technical note TN-4: the 3.1.0 `SandopPlan` response declares no property for either. The schema does not forbid extra properties, but the contract is FROZEN, so nothing is added silently: if the display needs a response property, that is an additive minor contract version shared with MOD-0192, published before the display part of AC-DV04 is accepted. The service behaviour (mark stored, capture and sign-off refused, new plan allowed) needs no contract change.
- **State unreadable.** A capture or sign-off that cannot read the source state fails closed with the published 503 `DEPENDENCY_UNAVAILABLE` and zero writes. A view shows the stored plan and the stored mark and never presents an unread source state as valid.
- New user-visible texts (notice, mark, refusal) exist in the seven tenant languages (en, tr, fr, es, zh, ar, ru); none is hard-coded.

### 26.5 Acceptance criteria (DL-3, draft)

- [ ] **AC-DV01** (G-2) A captured snapshot stores `demandPlanId` = `revisionId`, `demandPlanVersion` = the `contentVersion` text and `sourceChecksum` = the §26.2 text; `stateVersion` is stored nowhere. After the source goes `Published → Superseded`, the three stored values and the sign-off comparison are unchanged.
- [ ] **AC-DV02** (G-3) `sourceChecksum` has the form `<definitionId>:<digest>` with a 64-character upper-case hexadecimal digest; a missing or unknown prefix, a digest of another length or a different value is 422 `INVALID_DEMAND_REFERENCE` with zero writes; the six operations and three event payloads validate against SANDOP-CAPACITY 3.1.0 with no contract file change. **r4 (CT decision, review F-2):** `<definitionId>` is the revision's own definition: a `CANONICAL-1` revision is stored and compared as `MOD0188-CANONICAL-1/SHA-256:<digest>`, and a `CANONICAL-1` digest presented with a `CANONICAL-2` prefix, or the reverse, is 422 `INVALID_DEMAND_REFERENCE` with zero writes. This criterion no longer depends on TN-2.
- [ ] **AC-DV03** (G-4) The Demand v2 read goes to the Gateway with the calling user's token: the reader's base address is the Gateway, no request reaches port 5068 directly, and no service token is sent. A user without `demand.plans.consume`, an out-of-scope revision and an unreachable producer each refuse the capture with zero snapshots written. `ocelot.json` is unchanged. **r4 (review F-3, D-4):** every producer call carries the caller's `Authorization` unchanged plus `X-Tenant-Id`, `X-Legal-Entity-Id` (the legal entity MOD-0190 resolved and MDM validated for the request) and `X-Correlation-Id`; no call is sent without `X-Legal-Entity-Id`. Capture is refused for a planner without the permission, and sign-off is refused for a signer without it in each of the five sign-off roles, with zero snapshots and zero sign-offs written. A viewer who holds `supplychain.sandop-plans.read` but not `demand.plans.consume` still gets the plan, its status and the stored source-invalidated mark, gets no demand summary, and gets no error for the missing demand permission.
- [ ] **AC-DV04** (G-6; r4: D-3, review F-1) *Service behaviour — needs no contract change:* (a) `Superseded` source: the recorded snapshot and sign-offs are unchanged, a further sign-off on the plan is still accepted and nothing is marked. (b) `Invalidated` source: after the first authoritative state read that returns `Invalidated`, the plan carries the stored source-invalidated mark, the mark has its audit record in the same transaction, and the plan's contract `status` is unchanged. (c) On the marked plan a capture is refused with 422 `INVALID_DEMAND_REFERENCE` and a sign-off is refused, each with zero snapshots, sign-offs and lifecycle events written. (d) No snapshot or sign-off of the marked plan is deleted or changed; all stay readable. (e) Signing again: `createSandopPlan` for the same horizon and the new `Published` revision returns 201, capture and sign-off on that new plan behave as in §13, and the old plan stays marked. (f) The mark is never cleared. *Display — bound to TN-4:* the mark is shown on the plan page to every user who may read the plan, and the `Superseded` notice to callers who hold `demand.plans.consume`. This part is accepted only after TN-4 names the display path; if that path is a response property, the additive contract version shared with MOD-0192 is published first. Until the technical design confirms it, the wire code of the refused sign-off is the TN-4 CT proposal, 409 `SANDOP_SIGN_OFF_STATE_CONFLICT`.
- [ ] **AC-DV05** (G-5) A composed host registers the real Demand v2 reader; the fixture reader is registered only in the `Testing` environment, and a composed host never runs on an empty fixture set.
- [ ] **AC-DV06** The notice, the flag and the refusal text exist in all seven tenant languages; a user without the page permission gets no page skeleton (UAS-001).

AC-DV01…AC-DV06 belong to DL-3 only. They add nothing to, and reopen nothing of, the accepted rows of §16, §22 and §23.11.

### 26.6 Test expectations (DL-3, draft)

One test per criterion, and a sabotage proof on each critical guard (guard removed → test red, guard restored → green): AC-DV01 — the mapping is switched to `stateVersion`; AC-DV02 — the prefix check is removed; AC-DV03 — the reader is pointed at the service port, and the permission check is removed; AC-DV04 — an `Invalidated` source is treated as valid, and a sign-off is deleted; AC-DV05 — the fixture reader is registered in a non-testing host. The E5 evidence is a real producer read through the Gateway; a fixture or mock result is not live evidence. No test uses a fixed or default tenant in production code paths. **r4:** AC-DV02 — a `CANONICAL-1` digest is given a `CANONICAL-2` prefix and the own-definition check is removed (red). AC-DV03 — the `X-Legal-Entity-Id` header is dropped from the producer call (red); a signer without the permission records a sign-off because the permission path is bypassed (red); a viewer without the demand permission is shown a demand summary (red). AC-DV04 — the mark is not written, or is cleared (red); a sign-off is accepted on a marked plan (red); creating the new plan is blocked by treating the marked plan as a duplicate (red). The service part of AC-DV04 runs with the reader seam returning `Invalidated`; the E5 evidence is still a real producer read through the Gateway.

### 26.7 Status of the open questions, technical notes and gates

| # | Item | State |
|---|---|---|
| G-2 | Field mapping | Closed (Kapandı, kayıt 2026-11-30-02) — §26.1 |
| G-3 | Contract version and checksum text | Closed (Kapandı, kayıt 2026-11-30-02) — §26.2 |
| G-4 | Read path, identity and permission | Closed (Kapandı, kayıt 2026-11-30-02) — §26.3 |
| G-6 | Later `Superseded` / `Invalidated` source | Closed (Kapandı, kayıt 2026-11-30-02) — §26.4 |
| G-1 | Demand v2 producer contract frozen by a central decision | Gate condition, not an owner question of this pack: not met — DRAFT `2.0.0-draft.1` |
| G-5 | A real Demand v2 reader replaces the fixture reader | Gate condition, not an owner question of this pack: not met — DL-3 work |
| TN-1 | Text form of `contentVersion` inside `demandPlanVersion` | Technical design note: the contract field is a string (`docs/analysis/contracts/sandop-capacity.openapi.yaml:743-748`), `contentVersion` is an integer; the exact text form is written in the technical design and tested by AC-DV01 |
| TN-2 | Prefix of a revision whose `definitionId` is `MOD0188-CANONICAL-1/SHA-256` | Closed (r4, CT decision; the 2026-11-30-03 record, §2, leaves it to CT): the prefix is always the revision's own `definitionId` (§26.2, AC-DV02) |
| TN-3 | Moving the r1 evidence pins from SANDOP-CAPACITY 3.0.0 to 3.1.0 | CT disposition, due before DL-3 is accepted (§7, r4 routing note); not made by this revision (§22 r3) |
| TN-4 | Mechanics of §26.4 | r4: the rule itself was an owner decision, not a technical note (review F-1), and the 2026-11-30-03 record settled it — plan marked and unusable, signing again on a new plan, mark kept as service-internal state and shown on the screen, unreadable state fails closed (§26.4). What remains is technical and stays listed here: (i) the display path of the mark and of the `Superseded` notice — a response property would be an additive contract version shared with MOD-0192; (ii) the wire code of two refusals the frozen annex does not spell out — sign-off on a marked plan (CT proposal: 409 `SANDOP_SIGN_OFF_STATE_CONFLICT`) and a planner or signer without `demand.plans.consume` (CT proposal: 403 `FORBIDDEN`); both are published codes already declared on the operations, and if the frozen annex wording does not carry these readings, the wording belongs to the same additive version; (iii) the audit action name of the mark write (CT proposal: `SandopPlanSourceInvalidated`); (iv) whether the new plan refers to the plan it replaces — no contract field exists |
| H-1 | Granting `demand.plans.consume` to the S&OP planner role and, by r4, to the signing roles (Finance, Operations, Executive) — every platform role that may record a sign-off in any of the five sign-off roles | Hand-off to the owner of role / permission templates; outside this pack's owned paths |
| H-2 | Registry row of MOD-0188 still reads `reserved / planned` (`execution/registries/module-id-registry.md:333`) | Hand-off to the registry owner (review F-6); not changed by this pack |
| D-3 | A signed plan whose source becomes `Invalidated` | Closed (Kapandı, kayıt 2026-11-30-03): option (a) — plan marked source-invalidated and unusable; signing again on a new plan; old sign-offs stay on record (§26.4) |
| D-4 | Who reads the demand plan | Closed (Kapandı, kayıt 2026-11-30-03): `demand.plans.consume` for the planner and the signing roles; viewers see the plan status, not the demand summary (§26.3) |

No owner question of the 2026-11-27 list is open in this pack. TN-2 and TN-3 were found while writing r3 and are listed so the independent review can rule on them; they are not answered here. **r4:** the review ruled on them. TN-2 is closed by the CT decision in §26.2. TN-3 stays a CT disposition, due before DL-3 is accepted. The rule behind TN-4 was settled by the owner in the 2026-11-30-03 record; its remaining technical parts are listed in the table. No new owner question arises from r4.

Gates for DL-3:

- [x] G-2, G-3, G-4 and G-6 decided and written into the pack (2026-11-30-02 record).
- [x] D-3 and D-4 decided and written into the pack (2026-11-30-03 record, §2).
- [x] r3 independent review done: KOŞULLU, F-1…F-6 (`docs/records/reviews/MOD-0190/2026-11-30-4f4da885.md`); the six findings are closed in r4 (§26.8).
- [ ] r4 independent review (CT-APR-02) and version-bound approval row (CT-APR-01, approver Beste; author ≠ approver). r2 and r3 received no approval row; r4 replaces them. This is the pack's first approval row and it covers the r1 body as well (`Teslim dilimleri`, r4 paragraph).
- [ ] G-1: Demand v2 producer contract frozen by a central decision. It follows MOD-0188 DL-3 (A-7 and the Q-6 count step); the chain is in §22, row G-1.
- [ ] G-5: real Demand v2 reader in place; AC-DV05.
- [ ] H-1: role grant made by its owner, for the planner and the signing roles (D-4).
- [ ] TN-1 and the remaining parts of TN-4 written in the technical design (TN-2 is closed). If TN-4 needs a response property, the additive contract version shared with MOD-0192 is published before the display part of AC-DV04 is accepted.
- [ ] TN-3: CT disposition on moving the evidence pin from 3.0.0 to 3.1.0, before DL-3 is accepted.

Plan alignment: the slice table's plan columns read `plan kimliği yok` / `plan satırı yok` because the module's plan row was not given to the authoring session and the plan file is not in the repository; no value is invented. When a plan row is given, the columns are filled by a separate revision.

### 26.8 Closure of the r3 review findings (r4)

Review record: `docs/records/reviews/MOD-0190/2026-11-30-4f4da885.md` (KOŞULLU). Every finding was checked against the code and contracts on `origin/main` `2cea20b67` before it was closed.

| Finding | Severity | Verification | Closure (r4) | Where |
|---|---|---|---|---|
| F-1 | ORTA | Correct. One decision per snapshot and role is enforced by a unique index (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Persistence/Features/SandopPlans/SandopSchema.cs:18`); the frozen annex allows sign-off only in `InReview` and capture only in `Draft` / `InReview`; 3.1.0 `SandopPlan` has neither a flag nor a plan-version field (`docs/analysis/contracts/sandop-capacity.openapi.yaml:749-787`). The r3 "sign again on the same plan" path could not be built | Owner decision D-3 (a): plan marked source-invalidated and unusable, signing again on a new plan, old sign-offs kept. Mark is service-internal state shown on the screen; a contract field, if needed, is an additive version shared with MOD-0192 (TN-4). AC-DV04 rewritten in a service part and a display part | §26.4, AC-DV04, §26.6, §26.7 (TN-4, D-3), §22 row G-6 |
| F-2 | ORTA | Correct. The 2026-11-30-02 record names only the `CANONICAL-2` text for G-3, while the producer draft defines both definitions (`services/Diten.PlanningService/contracts/drafts/demand-v2.openapi.yaml:35-38`) | CT decision: the prefix is always the revision's own `definitionId`; TN-2 closed; AC-DV02 no longer depends on it | §26.2, AC-DV02, §26.7 (TN-2), §22 row G-3 |
| F-3 | ORTA | Correct. Five sign-off roles exist (`docs/analysis/contracts/sandop-capacity.openapi.yaml:884`), r3 gave the permission to the planner only; the producer reads the legal-entity hint header (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/RevisionReadController.cs:13-16`) and r3 did not say how it is forwarded. Also found while checking: the sign-off request carries no demand field, so the r3 sentence "capture and sign-off compare" was wrong for sign-off | Owner decision D-4: permission for the planner and the signing roles, viewers see the plan status only. Per-operation read table; the four forwarded headers; the sign-off sentence corrected | §26.2, §26.3, AC-DV03, §26.6, §26.7 (H-1, D-4), §22 row G-4 |
| F-4 | DÜŞÜK | Correct. 3.1.0 is FROZEN on `origin/main` (`docs/analysis/contracts/sandop-capacity.openapi.yaml:11-12`; file SHA-256 re-computed, equal to the value in §22 r3); §7 still pins 3.0.0 as r1 text | Routing note under §7; TN-3 made an explicit gate before DL-3 acceptance | §7, §26.7 (TN-3, gates) |
| F-5 | DÜŞÜK | Correct. `önceki sürümde` is not one of the levels E0–E5; `execution/approvals/approvals.tsv` has no MOD-0190 row; §9 and §11 say `shell: none` while the künye says `shell: tenant` (the opening paragraph of §23 already scopes the künye value to the UI) | Evidence cells set to `E4`; note that the first approval row covers the r1 body; shell note and pointer sentences | `Teslim dilimleri`, §9, §11, §26.7 (gates) |
| F-6 | DÜŞÜK | Correct. MOD-0188 places A-7 and the Q-6 count step before the producer freeze; the MOD-0188 registry row still reads `reserved / planned` (`execution/registries/module-id-registry.md:333`) | Gate chain written on row G-1; registry row tracked as hand-off H-2 | §22 row G-1 and registry bullet, §26.7 (H-2, gates) |
