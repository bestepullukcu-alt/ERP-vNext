---
id: MOD-0187
name: Claims Management
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: slim
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r2 (2026-11-30) — closes the independent review docs/records/reviews/MOD-0187/2026-11-30-ef9dec61.md (KOŞULLU; F-1…F-7) of r1 (LF sha256 ef9dec61805d04b4dbcfa09de074522d743e05620fbfea7444474912024e699f); closure table and change log in §34.9; every finding re-measured on origin/main e51672524. F-1: a nil X-Correlation-Id is never a root — createClaim refuses it with 400 INVALID_REQUEST (new CLR-10, CLC-12 with S-CLC-12; the nil contradiction of claims-semantics-v3.0.0.md :131 / :8 / :145 / :188 is bound to one rule in v3.1.0, K-4). F-2: a claim created before DL-2 (root = the shipment's) is transitioned and replayed under a new correlation and keeps its root (CLC-11). F-3: one combined delivery (CT decision 2026-11-30) — MOD-0187 DL-2 and MOD-0185 DL-2 are one work package and one PR, which carries the single SHIPMENT-BUNDLE 3.8.0 patch and both ContractErrorCodes.cs removals; the patch owner is the MOD-0187 DL-2 work package, MOD-0185 DL-2 is its second part; contract order 3.5.1 → 3.6.0 → 3.7.0 → 3.8.0 (§34.2). F-4: post-commit recovery under a new correlation (CLC-10). F-5: the BL-501 central audit row carries the request's trace, claims_audit the claim's root (§34.6, CLC-13). F-6: the contract versions before 3.8.0 are a stated precondition (P-1…P-4); K-1…K-4 places re-measured, K-2 corrected. F-7: ClaimRootResolution and ClaimRootState are deleted together with their test (CLR-8). O-187-1 and O-187-2 closed (docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md item 3; CT 2026-11-30). No new owner question. status and approval_status unchanged; r1 is described in §34.8. Identity preflight re-run 2026-11-30: OK."
status_note: "Owner-promoted isolated pack d035d420… (PACK-ACTIVATE-01, 2026-09-20) bound to CT-accepted bounded work package MVP6-MOD0187-CT-ACCEPT-01, accepted on published SHIPMENT-BUNDLE 3.0.0 and re-pinned to 3.1.0 / wire v1 (§31, Q380). Common-checkout integration, gateway, live producer uptake, UI, E5/G5 and rollout remain open. r1 (2026-11-27, §34: correlation root behind the Gateway, option C; slice DL-2) was reviewed KOŞULLU on 2026-11-30; r2 (2026-11-30, §34.9) closes F-1…F-7: ready-for-dev / approval_status pending — needs a narrow re-review (CT-APR-02) of r2 and a CT-APR-01 row before code; that approval covers DL-2 only. DL-2 is delivered with MOD-0185 DL-2 as one work package and one PR that carries the single SHIPMENT-BUNDLE 3.8.0 patch (§34.2); it merges only after 3.5.1, 3.6.0 (MOD-0186 DL-6) and 3.7.0 (MOD-0183 DL-5) are on its line."
owner: supply-chain-execution / control-tower
branch: feature/mvp6-logistics
started: 2026-09-15
target: 2026-09-30
form_field_count: 6
---

# MOD-0187 — Claims Management

> **Identity gate:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0187 --name "Claims Management"`
> returned `OK` again on 2026-09-17 against Blueprint 8.1 and the module ID registry.
>
> **Execution gate:** `status: draft`; no runtime implementation, scaffold, commit or dispatch is authorized.

## 1. Module Summary

MOD-0187 owns logistics claims raised against an existing MOD-0183 shipment, with evidence references, claimed and
approved decimal amounts and an auditable resolution lifecycle. It does not own finance settlement or shipment facts.

## 2. Ownership and Boundaries

**Owns:** claim identity/number, shipment/carrier references, reason/evidence, claimed/approved amount and lifecycle.

**Consumes:** MOD-0183 shipment/POD; optional MOD-0184 carrier reference; existing frozen **WAREHOUSE-OUTBOUND** as upstream context only (see §21; no direct receiving/ingress authority).

**Does not own:** shipment, POD, carrier, warehouse trigger, INVENTORY, Accounts Payable/Receivable or payment SoR.

## 3. Owned Objects

| Object | Purpose |
|---|---|
| `Claim` | Logistics claim identity, amount, evidence and status |
| Commands | Create and transition claim |
| Queries | List claims by shipment/status; no by-ID GET |
| Events | Opened/investigating/approved/rejected/settled/closed/withdrawn |
| Permissions | Claims read/create/investigate/decide/settle |

## 4. Entity Fields

`Claim` has server UUID, server-resolved TenantId and request-borne, MDM-validated LegalEntityId, unique `ClaimNumber`, required `ShipmentId`, optional
`CarrierId`, reason, positive decimal-string `ClaimedAmount`, three-uppercase-letter currency (ISO-4217 membership is not specified by the schema), evidence refs, nullable approved amount,
resolution code, status/version and audit/soft-delete fields.

## 5. Repo Scope

The current proposed future file allowlist is §29 / FINAL-PACK-DELTA-01 (47 paths, no worker). §§25–28 are historical proposals where superseded. No broad wildcard or shared composition edit is authorized. This INS lane prepares a patch only under docs/roadmap/plans/mod-0187-final-pack-delta-01/; it does not apply this pack change.
Frozen contracts remain read-only. Future DEV requires explicit pack and shared-file release.

## 6. Protected Paths

- `.antigravity/**`, gateway/shared registrations, archive/frontend shell files.
- MOD-0183/MOD-0184 persistence/features and every other SupplyChain feature.
- Finance/payment services and all foreign-domain data stores.
- Frozen and central Warehouse/Supplier contracts.
- `docs/analysis/contracts/shipment-bundle.openapi.yaml`, `docs/analysis/contracts/claims-semantics-v3.0.0.md` and `docs/analysis/contracts/shipment-root-semantics-v3.0.0.md` (published, frozen; read-only for this module).

## 7. Dependencies

| Dependency | State | Rule |
|---|---|---|
| MOD-0183 Shipment/POD | Required before runtime | Claim must reference an existing eligible shipment |
| MOD-0184 Carrier | Optional reference | No Carrier mutation or local copy |
| `SHIPMENT-BUNDLE` v1 | Frozen | Claim schema/lifecycle/event/mock authority |
| SHIPMENT-BUNDLE 3.8.0 + Claims annex `claims-semantics-v3.1.0.md` (r1, §34.2; r2: one patch shared with MOD-0185, owned by this module's DL-2 work package) | Not written; proposal and patch are MVP-6 CT work, written before DL-2 development and checked with `git apply --check` (CLC-9). Number and grouping are set (Beste 2026-11-27, `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` item 3; CT 2026-11-30: one combined delivery). Versions before it, measured 2026-11-30 (§34.2 P-1…P-4): `origin/main` `e51672524` is 3.5.0; 3.5.1 (MOD-0183 DL-8) is on the MVP-1 line only; 3.6.0 (MOD-0186 DL-6) has a tracked patch, not applied; 3.7.0 (MOD-0183 DL-5 intake) is not written | DL-2 does not merge before 3.5.1, 3.6.0 and 3.7.0 are on the line it merges into, in that order, and merges only together with MOD-0185 DL-2, in the one PR that carries the 3.8.0 patch (§34.2); single writer MVP-6 CT; this pack touches no contract file |
| Warehouse outbound | Frozen read-only upstream seam exists | No inbound return, receiving or automatic ingress implied; see §21 |

## 8. Runtime Constraints

Prospective amounts use decimal strings, never float. Mutations are tenant/LE scoped, idempotent and carry the claim's UUID
correlation root unchanged into events (r1: the root is the correlation the service received on `createClaim`, §34 CLR-1; the request correlation of a later command is its trace, CLR-4; the envelope `correlationId` is no link to the shipment — the link is `shipmentId`). Settlement state records an operational outcome and does not execute payment; no settlement-reference input is defined.
This draft grants no runtime authority.

## 9. Layout & Shell Contract

`shell: none`; no UI, form, localization or DataTable.

## 10. Backend File Convention

Prospective root: `Features/Claims/` with standard Commands, Queries, separated handlers, Validators and
`ClaimModels.cs`. Evidence is stored as immutable references, not binary content.

## 11. Frontend File Contract

Not applicable; a future claims UI requires an approved pack revision.

## 12. Validation Rules

Historical draft business proposals below; exact frozen schema and unresolved approvals are distinguished in §§22–24.

- Shipment must resolve in the same tenant/LE; carrier reference, if supplied, must match/relate to the shipment.
- Claimed amount is positive decimal; currency is three uppercase letters.
- Approved amount is required only for Approved and cannot exceed claimed amount.
- Lifecycle follows Open→Investigating|Withdrawn; Investigating→Approved|Rejected; Approved→Settled;
  Rejected→Closed; Settled→Closed.
- Tenant/LE payload fields are rejected; mutation headers are mandatory.

## 13. Failure Path to Verify

Unknown shipment, mismatched carrier, invalid amount/currency, approved amount overflow, invalid transition and
idempotency mismatch return deterministic errors with no partial write/event; cross-scope IDs return 404.

## 14. Authorization Convention

Prospective permissions: `supplychain.claims.read`, `.create`, `.investigate`, `.decide`, `.settle`.

## 15. Gateway / API Routing Decision

Use frozen `SHIPMENT-BUNDLE` `/claims**`; only a separate integration-agent WP may add gateway routes.

## 16. Acceptance Criteria

- [ ] No runtime implementation exists while status is `draft`. — **⊘ SUPERSEDED** (status ready-for-dev (PACK-ACTIVATE-01); draft condition lapsed; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Future payloads, responses, errors and events match frozen v1. — **✅ MET** (live payloads/responses/errors (`ReturnsClaimsObservabilityTests.Live_responses…`) and all 7 event envelopes validate against `LifecycleEventEnvelope` — 2026-10-19; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Shipment/POD is consumed through MOD-0183 contract/reference only. — **✅ MET** (`ClaimReferenceTests`; BOUNDARY-REFS 0 namespace refs; Q151-02 and G5 runs; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Amount precision and lifecycle transitions are deterministic and atomic. — **✅ MET** (`ClaimAmountTests.*`, `ClaimLifecycleTests.CanTransition_All49Pairs…`, `ClaimAtomicityTests`; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Settled status does not create a payment/AP/AR record. — **✅ MET** (`ClaimSettlementBoundaryTests.Settled_and_closed_write_only_claim_collections…` (2026-10-19); `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [ ] The claim's correlation root is carried on every claim event (r1: the root stored at createClaim, §34 CLR-1, CLR-3). — **↻ RE-MEASURE (r1)** (old evidence measured the inherited Shipment root: `ClaimSettlementBoundaryTests.Every_claim_event_type_carries_the_shipment_root` (7/7, 2026-10-19); `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`; under r1 re-measured by CLC-4 and CLC-8)

## 17. Test Expectations

DCP-002, OpenAPI/mock, MOD-0183 dependency, decimal/currency validation, lifecycle, idempotency, tenant isolation,
RBAC, evidence reference, atomic outbox and no-finance-SoR architecture tests.

## 18. Ready-for-dev Checklist

- [x] Canonical ID/name passed DCP-002.
- [x] MOD-0183 dependency and frozen contract authority are explicit.
- [x] Backend-only slice and ownership boundaries are bounded.
- [ ] MOD-0183 executable verification is available.
- [ ] Owner approval changed status from `draft`.

## 19. Implementation Notes

**ASSUMPTION (documented scope):** v1 claim is a logistics operational record; settlement is a status. No settlement-reference field exists in the command; do not invent one. Financial
posting, insurer/carrier EDI and recovery accounting are follow-up integrations.

## 20. Follow-up Items

- Verify MOD-0183 contract/runtime before MOD-0187 dispatch.
- WAREHOUSE-OUTBOUND exists; Claims needs no direct Warehouse call. No invented trigger/adapter.
- Separate integration WP links claim outcome to finance or supplier performance without duplicating their SoR.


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
| `queryClaims` | GET `/claims` | 200 |
| `createClaim` | POST `/claims` | 201, 404, 409, 422 |
| `transitionClaim` | POST `/claims/{claimId}/transition` | 200, 404, 422 |


Exact GET query parameters (all optional; not nullable unless specified):

- `shipmentId`: `{"type":"string","format":"uuid"}`.
- `status`: `{"$ref":"#/components/schemas/ClaimStatus"}`.

All command/nested input objects listed below have additionalProperties:false. Required absence and null
are distinct. No extra TenantId/LegalEntityId/version/audit/actor field is accepted.

| Schema.field | Required | Exact schema (not an invented validator limit) |
|---|---|---|
| `CreateClaimCommand.shipmentId` | yes | `{"type":"string","format":"uuid"}` |
| `CreateClaimCommand.carrierId` | no | `{"type":["string","null"],"format":"uuid"}` |
| `CreateClaimCommand.reasonCode` | yes | `{"type":"string"}` |
| `CreateClaimCommand.claimedAmount` | yes | `{"$ref":"#/components/schemas/Decimal"}` |
| `CreateClaimCommand.currency` | yes | `{"type":"string","pattern":"^[A-Z]{3}$"}` |
| `CreateClaimCommand.evidenceReferenceIds` | no | `{"type":"array","items":{"type":"string"}}` |
| `TransitionClaimCommand.targetStatus` | yes | `{"$ref":"#/components/schemas/ClaimStatus"}` |
| `TransitionClaimCommand.occurredAt` | yes | `{"type":"string","format":"date-time"}` |
| `TransitionClaimCommand.resolutionCode` | no | `{"type":["string","null"]}` |
| `TransitionClaimCommand.approvedAmount` | no | `{"anyOf":[{"$ref":"#/components/schemas/Decimal"},{"type":"null"}]}` |
| `TransitionClaimCommand.note` | no | `{"type":["string","null"]}` |

`ClaimStatus`, `TransportMode` and `Decimal` use frozen enums/patterns. Decimal is a **string** matching
`^-?\d+(\.\d+)?$`; it admits signed/zero values and gives no precision/scale cap. Positive quantity/amount
is a draft business condition (§24), not a JSON-schema fact. No binary float, rounding or invented length cap.
Optional string|null fields permit absence/null/empty unless an explicitly approved business decision says otherwise.
Optional arrays allow omission but **not null** and have no minItems/uniqueItems unless specified above.
Required string without minLength permits empty text; no blanket NotEmpty/trim rule.
Date-time accepts valid offsets, not only literal Z; UTC storage must preserve the instant. Past/future/time-order
restrictions are not in schema. UUID nil rejection and array duplicate rules cannot be copied from other modules.

Responses: `ClaimListResponse` requires items,total,contractVersion. `ClaimSummary` has **no required list**;
listed non-null property types do not imply their presence is schema-required. The implementation proposal
emits all summary properties for useful reloads, without rewriting the contract. `ClaimResponse` must follow
its exact schema, including allOf where used. No outer data envelope; internal Response<T> is adapted at API.

Exact response schema: `{"type":"object","required":["claimId","claimNumber","shipmentId","status","idempotentReplay","contractVersion"],"properties":{"claimId":{"type":"string","format":"uuid"},"claimNumber":{"type":"string"},"shipmentId":{"type":"string","format":"uuid"},"status":{"$ref":"#/components/schemas/ClaimStatus"},"approvedAmount":{"anyOf":[{"$ref":"#/components/schemas/Decimal"},{"type":"null"}]},"idempotentReplay":{"type":"boolean"},"contractVersion":{"$ref":"#/components/schemas/ContractVersion"}}}`.

Frozen transition description (authority, no extra arrows):

> Izinli gecisler: Open->Investigating|Withdrawn; Investigating->Approved|Rejected; Approved->Settled; Rejected->Closed; Settled->Closed. Diger gecisler INVALID_CLAIM_TRANSITION ile reddedilir.

Create success starts **Open**. Same-state/new-key and all non-listed arrows are invalid; terminal
states have no outgoing arrow. Current-state check must be atomic; no request Version/If-Match exists.
Exact replay precedes new transition evaluation only after current auth/scope/schema checks, subject to
owner resolution of the replay policy below. List filtering uses only frozen parameters, not an invented detail query.

## 23. Errors, security, headers and replay — covered vs unresolved

Policy proposal: `[Authorize]` plus server-side `[HasPermission]`; actor tenant_user in validated tenant/LE context.
Existing draft keys are `supplychain.claims.read`, `supplychain.claims.create`, `supplychain.claims.investigate`, `supplychain.claims.decide`, `supplychain.claims.settle`. Read/create mapping is clear as a proposal; closure/withdrawal and approval separation require D187-04.
No permission inferred from a valid token alone; test scoped actors independently from platform bypass.

| Case | Frozen fact / bounded requirement | Exact unresolved decision / acceptance oracle |
|---|---|---|
| Headers | GET and both POST require UUID X-Correlation-Id; POST key is string length1..128 | Nil UUID, duplicate header, parser/whitespace behavior, validation/auth ordering and fallback trace must be owner-bound for this family; no Carrier-default import |
| JWT + scope | Bearer; server-resolved tenant; LegalEntityId request-borne and MDM-validated fail-closed (R-2, SHIPMENT-BUNDLE 3.2.0); global JWT/header matching; no payload-selected scope | Security owner binds trusted claim names, missing/duplicate claim handling, scope-header validation and precedence. Test two tenants×two LEs and missing permission; all lookups fail closed |
| Missing/cross-scope target | POST create/transition declare404 NotFound; list declares200 only | Target code `CLAIM_NOT_FOUND` exists in shared examples; reference-specific404 mapping/disclosure must be chosen; list no-leak filtering required |
| Schema / auth / persistence failure | Shared Error requires code/message/correlationId plus contractVersion:v1, details optional | GET lacks declared errors; POST lacks400/401/403/5xx (and415). Owner supplies exact status/code/header matrix and decides clarification vs versioned amendment before DEV |
| Duplicate / changed payload | Create declares409 Conflict; shared IDEMPOTENCY_KEY_REUSED example | Transition **does not declare409**; cannot substitute422 to conceal it or silently add409. Business duplicate code/error is separately unresolved |
| Lifecycle | Transition422 + INVALID_CLAIM_TRANSITION frozen | Verify all source×target pairs and zero partial writes/events; create422 examples from other modules are not local business scenarios |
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
**Reviewable bounded DEV scope:** create Open Claim, list, frozen claim transitions; scoped Shipment read
and optional Carrier read, exact decimal amount evidence, immutable audit/success receipt/outbox.
Settled means an **operational claim status**, never AP/AR posting, payment, credit note, recovery accounting
or bank settlement. No settlementReference field exists; do not add one to command/entity as a claimed wire field.
Optional carrierId resolves through scoped Carrier list; no get-by-ID invented. Shipment/POD and evidence
are reference-only; no files copied and no Supplier/Carrier/evidence master created.

| Decision ID / accountable owner | Exact decision still required before runtime | Acceptance once bound |
|---|---|---|
| D187-01 business + contract | Eligible Shipment statuses; nullable Carrier relationship when Shipment.carrierId absent/different; whether inactive/retired carrier allowed for historical claim; evidence existence policy | Carrier absent/null, same/mismatched/cross-scope; past claim against retired carrier; unavailable evidence cannot silently validate |
| D187-02 business/finance + contract | Confirm claimedAmount>0; Approved requires approvedAmount and define lower bound (zero allowed?) plus <=claimed; behavior if approvedAmount supplied at other targets; resolutionCode condition | negative/zero/equal/over-bound, missing/null Approved, gratuitous amount on Closed; correct business reject/error or preserve policy without finance side effects |
| D187-03 contract + data | Decimal arbitrary schema length vs chosen storage capacity; lexical replay equality for 250/250.0, negative zero and leading zeros; currency membership (schema only A-Z3, not ISO catalog) | Very large/precise schema-valid values must not silently overflow/round; no exponent/JSON number accepted; no invented two-decimal cap or ISO whitelist |
| D187-04 security + business | Map all target states to read/create/investigate/decide/settle or owner-approved additional key; closure/withdrawal, self-approval and Workflow requirement not defined | Actor/action matrix including Approved/Rejected/Settled/Closed/Withdrawn; fail closed uncovered permission; no fabricated approver roles or limits |
| D187-05 contract/security | §23 exact error/replay/root policy and dependency error mapping, conditional validation status/codes | Changed amount/key conflict, different-root replay, same-state/new-key; no undocumented transition409 added |
| D187-06 data/CT | Atomic claim+receipt+audit+outbox, unique claimNumber generator/index; allowed duplicate claims vs create idempotency; root/event time and immutable amount history | Racing create same key once; different keys same Shipment follow approved duplicate policy (not assumed unique); lifecycle races cannot settle twice |

Existing draft positive amount and approved<=claimed are **proposed business rules**, not Decimal schema
constraints. Exact arithmetic must use arbitrary-precision representation or an explicitly owner-approved
bounded-domain amendment; selecting .NET decimal/Decimal128 alone does not cover unrestricted wire precision.
Persist original accepted decimal text plus exact arithmetic representation if needed; preserve wire type string.
No currency FX, financial posting, balance, rounding policy or automatic payment inferred from operational settlement.
Evidence IDs are opaque strings in contract; existence/auth lookup requires an actual published seam and decision,
not a mock invented solely to make a dependency pass. No new currency/evidence lookup endpoint in this pack.

## 25. Exact prospective DEV owned files and shared exception proposal

This is a design allowlist for **future approval**, not this PREP's write grant. Prefix S expands literally to
`services/Diten.SupplyChainService/src/Diten.SupplyChainService`.
No parent wildcard or another feature is writable. Only the following module paths are proposed:

`S.Domain/Features/Claims/` exact files:

- `Claim.cs`
- `ClaimStatus.cs`
- `ClaimScope.cs`
- `ClaimLifecycle.cs`
- `ClaimAuditEntry.cs`
- `ClaimMutationResult.cs`
- `IClaimRepository.cs`

`S.Application/Features/Claims/` exact files:

- `Commands/CreateClaimCommand.cs`
- `Commands/TransitionClaimCommand.cs`
- `Queries/GetClaimListQuery.cs`
- `Handlers/CommandHandlers/CreateClaimHandler.cs`
- `Handlers/CommandHandlers/TransitionClaimHandler.cs`
- `Handlers/QueryHandlers/GetClaimListHandler.cs`
- `Validators/CreateClaimValidator.cs`
- `Validators/TransitionClaimValidator.cs`
- `Validators/GetClaimListValidator.cs`
- `ClaimModels.cs`
- `ClaimRequestContext.cs`
- `ClaimRequestFingerprint.cs`
- `IClaimReferenceReader.cs`

`S.Api/Features/Claims/` exact files:

- `ClaimsController.cs`
- `ClaimContextMiddleware.cs`
- `ClaimContractError.cs`

`S.Persistence/Features/Claims/` exact files:

- `ClaimRepository.cs`
- `ClaimSchema.cs`
- `ClaimPersistenceRegistration.cs`
- `ClaimOutboxStore.cs`
- `IClaimCommitProbe.cs`
- `NoOpClaimCommitProbe.cs`

`S.Infrastructure/Features/Claims/` exact files:

- `ClaimReferenceReader.cs`
- `ClaimPermissions.cs`
- `ClaimPermissionAttribute.cs`
- `ClaimOutboxWorker.cs`

Tests prefix `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Claims/`:
`ClaimContractTests.cs`, `ClaimLifecycleTests.cs`, `ClaimIsolationTests.cs`, `ClaimReplayTests.cs`,
`ClaimConcurrencyTests.cs`, `ClaimAtomicityTests.cs`, `ClaimReferenceTests.cs`.
Probes prefix `services/Diten.SupplyChainService/tests/claims/`:
`runtime_probe.py`, `restart_probe.py`, `verify_evidence.py`.
No other test or historical evidence edits. DEV/VER report destinations must be separately assigned by CT;
this allowlist grants no new docs record writes. New files beyond this list require versioned scope review.

Existing shared file requiring **separate explicit authorization and single writer**:
`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs`.
Proposal: register this module's scoped context/reference client, owned Persistence registration and local
outbox worker; exact family-only middleware/model-error adapter. Preserve existing Carrier branch and exclude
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
by this module: `claims`, `claims_receipts`, `claims_audit`, `claims_outbox`;
scope tenant+LE on entity/receipt/outbox/audit reads and mutations; soft-deleted aggregates excluded from
normal reads, no delete API. Internal Version CAS/retry revalidates state; no new client version/header.
Unique scoped business number, receipt identity and eventId indexes; assignment/entitlement unique identity
where applicable. Number format/generation and retention are owner decisions, examples are not sequence specs.

Successful commit = aggregate + receipt + audit + lifecycle event outbox (+ constraint record where applicable).
Injected failure at each boundary rolls back all; committed response loss replays without another event.
Unknown commit resolves by durable receipt lookup, never blind insert. Success replay must retain original
result even after subsequent state changes; exact transport/correlation decisions still need §23 approval.

Envelope: LifecycleEventEnvelope with eventId, eventType, occurredAt, correlationId, aggregateType=`Claim`,
aggregateId, payload=`ClaimEventPayload`, contractVersion=v1; optional nullable causationId.
Only frozen enum events: ClaimOpened, ClaimInvestigating, ClaimApproved, ClaimRejected, ClaimSettled, ClaimClosed, ClaimWithdrawn. Initial event and each permitted target event map exactly to lifecycle; no duplicate event on replay.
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


## 28. MVP6-MOD0187-PREP-02 — current owner review (2026-09-19)

**Status remains draft; DEV/VER HELD; Phase1.5 approval BLOCKED.** No runtime, scaffold, shared composition,
canonical publication, finance posting or pack promotion is authorized by this preparation.

Current preparation source: [PREP-02 package](../../../../docs/roadmap/plans/mod-0187-prep-02/README.md).
The [single decision set](../../../../docs/roadmap/plans/mod-0187-prep-02/owner-decisions.md) refines existing
D187-01–06 into exact proposed rules/scenarios with required owners; all remain UNAPPROVED.
It supersedes unresolved proposal descriptions in §§12,23–27 for this review, without converting any into a default.
[Phase1.5 and closed future ownership](../../../../docs/roadmap/plans/mod-0187-prep-02/phase-1.5-and-scope.md)
supersede §25's allowlist and §27's historical readiness references. Earlier observations remain historical context.

Current frozen SHIPMENT-BUNDLE metadata2.0.0 / wirev1 SHA256:
`93c696e2fba13dbc8fbfcf2cd1ae0ae0bd93cd9d0935b3ee743229e810163571`.
Claims operations/schema/arrows remain as enumerated in §22; old §21 metadata1.1.0/hash and v4.0 pending Carrier
sequencing are superseded by the exact published-input/authority reconciliation in PREP-02 README/inputs.
Carrier bounded CT acceptance and Loads publication remain intact; neither grants Claims runtime acceptance or
approval of Claims business/security rules. No MOD-0186 unapproved decision is consumed.

[Contract GAPs](../../../../docs/roadmap/plans/mod-0187-prep-02/contract-gaps.md) route root seam, amount/reference
semantics, errors/headers/replay/RBAC, architecture exceptions, exact publication/consumer uptake and composition
to CT. ShipmentDetail currently exposes no authoritative original lifecycle root: no fabricated value or direct DB
access is permitted. Any producer seam change is a separate authorized WP, not MOD-0183 ingress or a hidden DEV edit.

[HELD DEV v1.0](../../../../docs/roadmap/plans/mod-0187-prep-02/dev-held-v1.0.md) and
[HELD VER v1.0](../../../../docs/roadmap/plans/mod-0187-prep-02/ver-held-v1.0.md) are review-only templates.
Activation requires exact owner decisions, amendments/publication/mock uptake, approved Phase1.5/exceptions,
single-writer Program.cs scope and explicit pack promotion/new prompt version. All existing prompts preserved.
[SOP§22 evidence report](../../../../docs/records/audits/2026-09/mod-0187-prep-02/report.md) distinguishes static
preparation checks from unperformed runtime tests. Existing Shipment/Carrier/**Loads** regressions are mandatory;
historical architecture test totals are not a future waiver.


## 29. FINAL-PACK-DELTA-01 — proposed final-release binding (2026-09-20)

This section supersedes contrary current-readiness statements in §§12,23–28 **only when this proposed pack patch is separately accepted/applied**. Earlier proposals remain historical. Status stays draft. Source package: `docs/roadmap/plans/mod-0187-final-pack-delta-01/`; authority-and-contract.md binds the actual user approval, runtime-acceptance-R01-R30.md covers every partial/declaration row, prospective-owned-paths.txt is the closed47-file proposal, phase-1.5-and-integration.md lists pending architectural grants; DEV-v1.0-HELD.md and VER-v1.0-HELD.md are not dispatches.

D18701–06 reconciled design is already approved for consumer amendment preparation, not runtime execution; do not re-open those business choices. Current canonical remains2.0.0/wirev1 hash93c696e2fba13dbc8fbfcf2cd1ae0ae0bd93cd9d0935b3ee743229e810163571. Proposed final target3.0.0/wirev1 YAML5dfe7c1bba32551bd8d4b532243878684e69a6d9560e667a4183bfd516b9d21c, Claims annex16e65c26faeb53887607dd16de0de34bad61dcc89d3beb7f6b8adca0ec4eeb63, root annex7d1327a12b9775a594631dd9eb3c3c4c90e7f8429581f9ff7f42dde419f7b8af. Final release/VER technical PASS is not publication/consent. Publication→approved pack/Phase1.5→runtime DEV remains the integration order.

Exactly GET/POST /claims and POST /claims/{claimId}/transition. Reference eligibility and all wire/error/header rules follow the final Claims annex, not old Carrier/Returns policy. Withdrawn=investigate; Closed=decide; granted self-approval permitted; zero approved amount valid; distinct-key duplicate claims and no cross-claim total cap; exact BSON decimal strings, lexical amount/time fingerprint; no ISO/precision/scale restriction added. Lifecycle422 INVALID_CLAIM_TRANSITION; payload409 IDEMPOTENCY_KEY_REUSED; root409 CLAIM_CORRELATION_MISMATCH.

Authentication and current grant precede receipt access. Receipt key=(tenant,LE,operation,target-or-create,key); actor/root excluded. Found receipt: saved-root check before fingerprint; wrongroot+changedpayload returns root409. Identicalrequest returns original201/200 plus replay flag without reread/newwrite even after state change. Fresh create inherits authoritative Shipment root only; missing/null/empty503 CLAIM_REFERENCE_INCOMPLETE; malformed502 CLAIM_REFERENCE_INVALID; differing validroot409; authoritative nil preserved. No trace/ID derivation or internalDB. Final schema seam availability does not imply producer uptake. Direct dependency Shipment; optionalCarrier, no MOD0185/0186 acceptance gate invented.

Successful persistence is exactly four owned collections: claims,claims_receipts,claims_audit,claims_outbox. No assignment/entitlement collection. Unique scoped number/receipt/event IDs; CLM-lowercaseUUIDN number, known collision503 atomically, no automatic renumber. Separate aggregate→receipt→audit→outbox stage failpoints prove reachedstage and rollback on known precommit faults. Unknowncommit/postcommitresponse loss is not zero-write: resolve durable receipt/samekey recovery. InternalCAS/reread;49lifecycle pairs and20way races require real Mongo evidence. Original approved amount retained; createevent serverUTC, transition original validateddate-time, inheritedroot, stableeventID, causationnull. No worker/publisher/fake transport; outbox Pending throughrestart. Settled is not finance posting.

Exact prospective scope removes ClaimOutboxWorker.cs from PREP02's48paths; remaining47paths only. Program.cs is NOT Claims-owned: separate integration-owner proposal limited to Claims DI/family middleware/error adapter and exact exclusion from generic Shipment branch, no worker/sharedoutbox/globalJWT changes. Every other source/test/contract/pack/registry/guard path protected. R01–R30 model declarations/partial proofs remain runtime-unverified until explicit RT-Rxx acceptance. No new source files are authorized by this proposed patch.

Remaining activation gates: exact canonical release disposition/publication; separate pack/47path/Phase1.5 exceptions approval and explicit runtime grant; fresh isolated execution checkout with current baseline and separate Program.cs lease; writer-complete then independent VER/CT. Contract-faithful mocks can support bounded isolated DEV after those grants; real consumer create/rollout requires separately verified producer seam. No repeated PREP or reapproval of D187 business defaults is requested. No runtime/canonical/guard/pack promotion occurs in this preparation.

## 30. PACK-ACTIVATE-01 — controlling isolated dispatch disposition

This section supersedes older draft/HELD/publication-pending wording only for the approved bounded Claims slice. Actual user conditional grant 2026-09-20T11:44:45.025Z is extracted in docs/roadmap/plans/mod-0187-runtime-dispatch-01/owner-authority.md. Exact delta afe36ff9123088593ec920191657176e5343270655b7b0a2be4106bc05820187 applied without conflict. Canonical SHIPMENT-BUNDLE3.0.0/wirev1 and Claims/root annex hashes match publication handoff. Phase1.5 nine-row checklist is recorded in the dispatch package; module-specific repository, internal CAS/audit and contract-envelope exceptions are limited to this owner-approved slice.

Isolated DEV GO applies only to the47 Claims paths in the dispatch allowlist; no worker/publisher, finance posting or shared edits. R01–R30 acceptance remains mandatory and UNEXECUTED at activation. Actual HTTP/JWT/Mongo/concurrency/restart and consumer uptake are DEV/VER outputs, not prerequisites requiring a finished consumer. Root producer isolated acceptance does not prove final-target uptake. Program.cs remains integration-owner-only; HTTP integration requiring its separately approved exact diff remains gated. Independent VER starts after writer-complete. No rollout/migration/backfill/E5/G5/full-module acceptance. Common checkout pack is not promoted by this isolated copy.

## 31. Accepted bounded scope binding

Approved: `docs/records/decisions/2026-09/mvp6-claims-pack-signoff-owner-decision-01.md`

This section records, without changing any business rule above, the Control Tower acceptance of the bounded work package built under this pack. It is a proposal until the owner decision in `docs/roadmap/plans/mvp6-pack-alignment-02-claims/PROMOTION-DECISION.md` is recorded.

| Binding | Exact value |
|---|---|
| Owner-promoted isolated pack (this pack before §31, apart from the §6 contract line) | SHA-256 `d035d42059141f17edb90bb97183892a3c98c171a16770795ce2557f834ac9b0` = shared pack `a342054c…1c1f` + `docs/roadmap/plans/mod-0187-runtime-dispatch-01/pack-activation.patch` (SHA-256 `9b5327e2ff93ee6498459f496f855e80513c784ef2d95b72930680f0e5988a16`), which contains the owner-approved delta `afe36ff9123088593ec920191657176e5343270655b7b0a2be4106bc05820187` |
| Owner authority | `docs/roadmap/plans/mod-0187-runtime-dispatch-01/owner-authority.md` (SHA-256 `8a89e5d040a1c2fde4d4053a0226542786c79e28011a09211780dce9f72212c6`), user message 2026-09-20T11:44:45Z |
| Controlling CT acceptance | `docs/records/audits/2026-09/mvp6-mod0187-ct-accept-01/SOP-22.md` SHA-256 `30c9233e3d8ac170e53517531b75c616df427d9ceee76aa6bee7c4ea1bab7942` — ACCEPTED, approved isolated bounded work package only |
| Row-level acceptance | `R01-R30.tsv` SHA-256 `e8e0856fc28b335846710510d7567fd46e185353893d2edcecc3b50b80b1216f`; controlling requirement file `runtime-acceptance-R01-R30.md` SHA-256 `75f3f178b9f4b0169f459de3a43c76fe5568db9b14d83c444b473d6e44a4661b` |
| Accepted source | 341-entry manifest `92879d2098e5c50fb4c2862ee52060cbe8ba1aab2e038e77f513f49680e80f80`; archive `edb759a07475184e11ae7ef94698f6300572b72aaeb2a39c7e2be13b74795a21` |
| Accepted composition (`Program.cs`, integration-owner surface) | `11c586e04e12c7ecc9c543907414bf77a6c8fe3b23643ae5f42666c580c7b0f1` (R14 patch `3423940b958c8a66c8300f71ecd5d3b9525103ab645662545fca8811905259f0`) |
| Published contracts at acceptance | SHIPMENT-BUNDLE 3.0.0 YAML `5dfe7c1bba32551bd8d4b532243878684e69a6d9560e667a4183bfd516b9d21c`; Claims annex `16e65c26faeb53887607dd16de0de34bad61dcc89d3beb7f6b8adca0ec4eeb63`; root annex `7d1327a12b9775a594631dd9eb3c3c4c90e7f8429581f9ff7f42dde419f7b8af`; wire `contractVersion: v1` |
| Published contracts today (Q380) | SHIPMENT-BUNDLE 3.1.0 YAML `6dc1dd486375130dc4225d59f08bc4ff05e62d148ac72aeeb2034731e7796aa2`; Claims annex and root annex unchanged (same hashes as above); wire `contractVersion: v1`. re (`docs/records/audits/2026-10/mvp6-q218-contract-pin-01/VERSION-DELTA.md`, re-measured in `docs/records/audits/2026-10/mvp6-q380-contract-repin-01/`) |

**Precedence over stale wording:** SHIPMENT-BUNDLE 3.0.0 was published at acceptance; this pack is now bound to the canonical 3.1.0 (`6dc1dd48…96aa2`), re-pinned by Q380 because every Claims operation and the `getShipment` and `queryCarriers` reads are identical in both versions (Q218). The sentence in §29 that the current canonical "remains 2.0.0 / `93c696e2…`" and the §5 note that this lane "does not apply this pack change" are historical. §30's "R01–R30 … UNEXECUTED at activation" is superseded by the accepted matrix above. No business rule in §§21–30 is changed.

**Accepted boundary:** R01–R30 are satisfied only at the evidence class stated per row in `R01-R30.tsv`. R22/R25 are accepted only at the separately authorised `ClaimsEvidence` E4 boundary; normal composition keeps `NoOpClaimCommitProbe`. The historical broad `~Shipment` 51-test run with 12 serializer failures stays recorded and is not relabelled PASS.

**Owned paths:** the 47 paths of `docs/roadmap/plans/mod-0187-runtime-dispatch-01/owned-paths.txt` (SHA-256 `eebaf0ac75206a664c168c072411224dc22e4f9b295cf70ad79031eb72e99517`). All 47 occur in the accepted 341-entry manifest; none exists in the common checkout today. `Program.cs` and `ClaimOutboxWorker.cs` are not owned paths.

**Still open:** common-checkout source uptake and composition, gateway and shared permission registration, real producer authoritative-root uptake beyond the accepted seam, publisher/Event Bus delivery, finance posting, UI, migration/backfill, rollout, E5/G5 and full-module acceptance. This section is not `done` status and grants no new DEV scope.

## 32. Tenant UI scope (UI-REVISION-01) — GoldenReferenceSlim

This section adds the tenant UI scope approved in `docs/records/decisions/2026-09/mvp6-returns-claims-ui-scope-owner-decision-01.md`
(SHA-256 `309319173e77bcc5da1d4587082742dfa4feb31b0d5e6337b04309646acfaee9`), bound to the draft package
`docs/roadmap/plans/mvp6-ui-pack-drafts-01/` (SHA256SUMS `b568c94f7f524dd0bff1e2fa3277571fed174c6214ac0a9efd3ab13200abb57f`;
`claims/APPROVAL-DECISION.md` `ea11f670af31355e67e939c219c8d27142977c2ea79c09398efded4a47bf4813`). It stacks on §31 and changes
**no** business, contract, backend, owned-backend-path or acceptance rule in §§1–31. The frontmatter changes `shell: tenant`,
`golden_reference: slim` and `form_field_count: 6` apply to the UI only. For the UI, §9 ("`shell: none`") and §11 ("not applicable")
are superseded by this section; for the backend they remain as written. `status` stays `ready-for-dev` (backend scope, per §§30–31);
UI code is authorized only as §32.14 states.

### 32.1 Identity

UI revision inside MOD-0187; no FU, child or new ID. The pack author runs
`python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0187 --name "Claims Management"` before applying; non-zero exit stops.
Observed 2026-09-26: `OK`, exit 0.

### 32.2 Layout and shell contract

- `shell: tenant` → the Claims page view (`Index.cshtml`) states `Layout = "_LayoutTenantShell";` explicitly; partial views (`_*.cshtml`)
  set no `Layout`, because an explicit Layout on a partial renders a second shell (Q64b D-02); `_ViewStart.cshtml` unchanged.
- View folder `frontend/Diten.Web/Views/SupplyChain/Claims/`; route `/SupplyChain/Claims`; no `/Platform` prefix; no `Areas/`.
- Skeleton, empty and error are three distinct states (VIEW-001 §3.1); no spinner or "Loading" text.

### 32.3 Bound operations (nothing else)

Published SHIPMENT-BUNDLE 3.1.0 / wire v1 (`6dc1dd48…96aa2`; accepted on 3.0.0, see §31) and Claims annex (`16e65c26…4eb63`) only:
`queryClaims` (list/filter/reload), `createClaim` (create offcanvas), `transitionClaim` (row action), and Shipment-owned
`getShipment` consumed read-only (status, `carrierId`, and the lifecycle root resolved **server-side**). No Claim by-ID GET, detail page,
edit, delete, bulk, import/export, server paging/search/sort, carrier lookup, evidence upload/verification, currency catalogue or finance call.

### 32.4 Screens, routes, permissions

Browser → same-origin MVC (`proxy-profile`, NET-001) → Gateway 5000 → SupplyChain 5061. The browser never calls 5000/5061 or holds a bearer token.

| Surface | MVC route | Gateway downstream | UI display gate | Backend |
|---|---|---|---|---|
| Page | GET `/SupplyChain/Claims` | — | `supplychain.claims.read` | — |
| List adapter | GET `/SupplyChain/Claims/api?shipmentId=&status=` | GET `/api/shipment-bundle/claims` | read | `queryClaims` |
| Shipment resolve adapter | GET `/SupplyChain/Claims/api/shipments/{shipmentId:guid}` | GET `/api/shipment-bundle/shipments/{shipmentId}` | `.create` + `supplychain.shipments.read` | `getShipment`; projection = number, status, carrierId; root never returned to the browser |
| Create adapter | POST `/SupplyChain/Claims/api` | root via `getShipment`, then POST `/api/shipment-bundle/claims` | `.create` + `supplychain.shipments.read` | `createClaim` |
| Transition adapter | POST `/SupplyChain/Claims/api/{claimId:guid}/transition` | root via `getShipment`, then POST `/api/shipment-bundle/claims/{claimId}/transition` | exact target key + `supplychain.shipments.read` | `transitionClaim` |
| Unsupported detail/edit/delete/bulk/import/export | absent | absent | — | no route, control, proxy or request |

Permission keys stay exactly as published and approved: `supplychain.claims.read`, `.create`, `.investigate`, `.decide`, `.settle`
(annex D187-04 target map), plus the approved UI prerequisite **`supplychain.shipments.read`** for create and transition actors (G-SHIPREAD).
The UI check is a display decision (UAS-001 §4); `[HasPermission]` on the backend stays the authority.

Adapter headers: `Authorization` server-side only; `X-Correlation-Id` = fresh UUID trace for GET, **the Shipment's
`lifecycleCorrelationId`** for create/transition; `Idempotency-Key` = browser per-intent key forwarded exactly. Optional
`X-Tenant-Id`/`X-Legal-Entity-Id` and scope query keys are never sent. Antiforgery on every POST.
The browser-supplied `shipmentId` on a transition is a lookup hint only; the backend root check (409 `CLAIM_CORRELATION_MISMATCH`) is authoritative.
**r1 (§34 CLR-8, CLR-9):** from DL-2 the adapter sends its own trace as `X-Correlation-Id` on create and transition, as for GET, and no
longer reads `lifecycleCorrelationId`; the backend checks no root and `CLAIM_CORRELATION_MISMATCH` leaves. The paragraph above and the
Q279 measurement below describe the rule before DL-2.

**Measured 2026-10-03 (Q279, ledger rows Q279 and Q285 in `docs/roadmap/plans/mvp6-process-pilot-01/CT-QUEUE.tsv`):** the root rule
above is enforced by the backend for every caller of `createClaim`, not only this adapter. Against a started service, a create with a
fresh `X-Correlation-Id` returned 409 `CLAIM_CORRELATION_MISMATCH`; the same create carrying the Shipment's own `lifecycleCorrelationId`
returned 201. Source of the check: `ClaimRepository.cs:70` (create) and `:101` (transition). Any client must read `lifecycleCorrelationId`
from the Shipment detail and send it. The Claims UI is not built (§33 open gap 3), so no built client has been checked against this rule.

### 32.5 List — bounded DataTables v2 profile

`data-dt-standard="v2"`, `DtDefaults.create()`, explicit `stateSave: false`, `serverSide: false`; client search/sort/paging over the
returned set only; `total` shown as returned. Filter (`_Filter.cshtml` inline collapse): `status` single Select2 with `ShowAll`
(omits the parameter), `shipmentId` UUID text input (not a lookup). No other query parameter. Save View / column visibility / colReorder / Reset
through the shared `personalizationClient` (`moduleKey`/`pageKey` codes assigned by the integration owner); no localStorage.
Columns: `claimNumber`, `shipmentId` (LTR, copyable), localized status, `claimedAmount` (exact wire text, LTR, no grouping/rounding),
`currency` (as sent), actions. Absent summary field → "not provided"; no action without `claimId`; malformed envelope → error, never empty.
QuickView (`_DetailsQuickView.cshtml`) shows the row summary and copyable `claimId` only, with no by-ID request and no Edit button.
`approvedAmount` is not in `ClaimSummary` and is not listed (gap §32.13).

### 32.6 Create offcanvas — field count and validation

`form_field_count: 6` → **GoldenReferenceSlim**, create-only `_CreateEditOffcanvas.cshtml` (no edit mode), `.diten-field` + icon per field.

| Field | Required | UI rule (no client tightening; backend authoritative) |
|---|---|---|
| `shipmentId` | yes | UUID text + Resolve; a late response for a previous UUID never populates; 404 → safe-not-found, no shipment data left in DOM |
| `carrierId` | no | Checkbox "link the shipment's carrier", enabled only when the resolved Shipment has non-null `carrierId`; checked sends that UUID, unchecked omits |
| `reasonCode` | yes (presence) | Free text sent as typed; empty allowed; no HTML `required`, trim or maxlength |
| `claimedAmount` | yes | Text, `inputmode=decimal`, sent as a JSON **string** exactly as typed; no conversion, locale comma handling, formatting or float |
| `currency` | yes | Text sent as typed; no ISO list, no auto-uppercase |
| `evidenceReferenceIds` | no | Repeatable text; omitted when empty; order, duplicates, empty strings preserved; no upload |

Eligibility (Dispatched, InTransit, Delivered, Exception, Closed) is shown as a note and submit is disabled for other statuses
(display only; backend 422 `CLAIM_SHIPMENT_INELIGIBLE` stays authoritative). Required-contract parity follows the backend validator
(presence ≠ nonempty).

### 32.7 Transition action

Shown only when the row status permits the arrow and the actor holds the exact key. `occurredAt` (date-time with explicit offset;
default now; exact text kept for retries) on every target; optional `resolutionCode`/`note` on every target.

| Current | Target | Key | Extra |
|---|---|---|---|
| Open | Investigating / Withdrawn | `.investigate` | — |
| Investigating | Approved | `.decide` | `approvedAmount` required, text, 0 ≤ x ≤ claimed (server-checked) |
| Investigating | Rejected | `.decide` | — |
| Approved | Settled | `.settle` | label "Settled (operational status, no payment posted)" |
| Rejected / Settled | Closed | `.decide` | — |
| Withdrawn, Closed | none | — | no action |

`approvedAmount` is sent only for Approved. Confirmations use the shared premium wrapper (`window.showConfirm`, MOD-0013); no native
dialog, manual `Swal.fire`, or inline handler (form surface: gap §32.13 G-MODAL).

### 32.8 Errors, replay and concurrency (annex D187-05; localized, never raw text)

| Code (HTTP) | UI behaviour |
|---|---|
| `INVALID_REQUEST` (400), `UNSUPPORTED_MEDIA_TYPE` (415) | Localized form summary; safe field mapping only |
| `UNAUTHENTICATED` (401) | Standard session surface; JSON adapters return 401 JSON without redirect |
| `FORBIDDEN` (403) | Page: `_AccessDenied` in shell. Action: close/disable + localized denial |
| `CLAIM_NOT_FOUND` (404) | One identical safe-not-found text + support reference for unknown, foreign-scope and soft-deleted targets; action closed; list reload; hidden surfaces inert and not keyboard-reachable; late responses never re-expose them |
| `CLAIM_SHIPMENT_INELIGIBLE`, `CLAIM_CARRIER_MISMATCH`, `CLAIM_AMOUNT_INVALID`, `CLAIM_APPROVAL_AMOUNT_INVALID`, `CLAIM_APPROVED_AMOUNT_NOT_ALLOWED` (422) | Specific localized message; inputs kept |
| `INVALID_CLAIM_TRANSITION` (422) | Stale-state conflict + support reference + reload |
| `CLAIM_CORRELATION_MISMATCH` (409) | **r1: no longer sent by any Claims operation (§34 CLR-7).** The row, the adapter's published-code entry (`SupplyChainClaimsController.cs:44`), the page map and branch and the `ErrClaimCorrelationMismatch` text of the 7 `ClaimsIndex` languages leave in DL-2, in the same slice as the contract version that removes the code (§34.2, CLR-9). Until then the old text ("Request no longer matches the shipment record"; no automatic new key) stays |
| `IDEMPOTENCY_KEY_REUSED` (409) | Stop retry; new user intent required |
| `CLAIM_REFERENCE_INVALID` (502) | Reference data invalid; no retry loop |
| `CLAIM_REFERENCE_INCOMPLETE`, `CLAIM_REFERENCE_UNAVAILABLE`, `CLAIM_STORAGE_UNAVAILABLE` (503) | Temporarily unavailable; same-key retry; unknown commit never shown as rolled back |
| `INTERNAL_ERROR` (500) | Sanitized error; explicit same-intent retry |

Per intent: one pending request; the same key and **identical body text** on network/500/503 retry.
**An intent is one opened create form or transition panel, not one payload** (amended 2026-10-04, Q403). The UI mints the `Idempotency-Key` when that form or panel
opens and keeps it unchanged across edits, failures and network/500/503 retries until it closes; only a newly opened form or panel is a new
intent with a new key. A user who edits while the outcome is unknown resends under the same key, so a committed first attempt answers
409 `IDEMPOTENCY_KEY_REUSED` instead of creating a second record. On that 409 the UI stops, keeps the inputs, tells the user the
request was already received with different values and that a different request needs a new form, and never mints a key to get past it.
Measured on Returns (MOD-0186), whose create and command surfaces have this shape, by R-2 (`docs/records/audits/2026-10/mvp6-r2-returns-ui-01/evidence/traps-browser.md` §T2): a key re-minted per payload created **two Returns from one intent**; one key per opened form gave 409 and **one** Return.
A 201/200 with `idempotentReplay: true` is shown as completed, then the list reloads; a replay snapshot is never shown as current state.
The response `X-Correlation-Id` (= `error.correlationId`) is a copyable support reference, never labelled as the lifecycle root.

### 32.9 Localization, UAS-001, accessibility

Seven tenant languages (en, tr, fr, es, zh, ar, ru) in `Resources/Views/SupplyChain/Claims/ClaimsIndex.{lang}.resx`, marker class
`ClaimsIndex`, `_IndexL10n.cshtml` JSON bridge + `index.l10n.js`; mandatory keys `ClaimsTitle`, `PageDescription`, `AddNewClaims`
and column headers; shared toolbar vocabulary from `SharedResource`; no English placeholder in other languages, no hardcoded fallback; all 18 annex codes localized.
Arabic RTL; UUIDs/amounts/currency LTR-isolated; 390/768/1024/1440 without horizontal overflow; keyboard focus/Escape in offcanvas
and dialogs. UAS-001: without `.read` only `_AccessDenied` inside the shell (no title, filter, table, skeleton, button, toast or redirect);
no create CTA without `.create` + `supplychain.shipments.read`; no action without its key.

### 32.10 Owned UI paths (21, new files only), protected paths, shared handoff

Owned: `frontend/Diten.Web/Controllers/SupplyChainClaimsController.cs`; `frontend/Diten.Web/Models/SupplyChain/Claims/ClaimViewModels.cs`;
`frontend/Diten.Web/Views/SupplyChain/Claims/{ClaimsIndex.cs, Index.cshtml, _Filter.cshtml, _DataTable.cshtml, _IndexL10n.cshtml, _CreateEditOffcanvas.cshtml, _DetailsQuickView.cshtml}`;
`frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Claims/{index.js, index.l10n.js}`;
`frontend/Diten.Web/Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx`;
`frontend/Diten.Web.Tests/{Controllers/SupplyChainClaimsControllerTests.cs, Forms/ClaimFormContractTests.cs, JavaScript/ClaimIndexBehaviorTests.cs}`.
These are separate from, and add nothing to, the 47 backend owned paths of §31.

Protected for the UI writer: all backend source (including `Features/Claims/**` and service `Program.cs`), contracts/annexes,
`gateway/**`, shared layouts/partials/JS/CSS, `SharedResource.*.resx`, frontend `Program.cs`/DI, navigation/module/permission catalogues,
`frontend/Diten.Web/tests/diten-field-icons.test.js`, other modules' UI files, Golden Slim (read only), packs, registries, `.antigravity/**`,
guards, existing records and Git state.

One CT-appointed **integration owner** (the same owner for Returns when its UI revision exists) alone delivers exact diffs for:
gateway routes (**listed, not edited here**): GET+POST `/api/shipment-bundle/claims`, POST `/api/shipment-bundle/claims/{claimId}/transition`,
and confirmation of GET `/api/shipment-bundle/shipments/{shipmentId}`, explicit routes with OPTIONS (NET-001), `/claimsXYZ` not matched;
page/permission registration and G-SHIPREAD role design; tenant navigation and Ctrl+K with registry-reconciled module/page codes; shared
L10n nav keys in 7 languages; personalization confirmation; the `ICON_MAP` entries; Shipment root emission in the target; and uptake
of the accepted Claims backend (47 paths + approved `Program.cs` composition) into the integrated target.

### 32.11 Single acceptance matrix (UI) — early vertical slice first

Full row text with HTTP/browser/DB expectations, owner, evidence type and dependency is controlling in
`docs/roadmap/plans/mvp6-ui-pack-drafts-01/claims/ACCEPTANCE.md` (bound by the draft SHA256SUMS above). No row has run.

| ID | Criterion | Readiness |
|---|---|---|
| CU-VS1 | Early vertical slice: real-Auth actor resolves a Dispatched Shipment (non-null root, no carrier), creates a claim `250.00 EUR`; 201 Open with the Gateway's `X-Correlation-Id` as the claim's root (r1, §34 CLR-1; before r1: = Shipment root); +1 claim/receipt/audit/Pending outbox; reload shows `250.00` | BLOCKED (target, gateway, G-SHIPREAD, seed) |
| CU-01…CU-03 | Same-origin chain; list query parity; envelope/absent fields | BLOCKED (gateway) / READY |
| CU-04…CU-06 | Exact amount text; skeleton/empty/error; UAS-001 no read | READY |
| CU-07, CU-08 | Create CTA gating (BLOCKED G-SHIPREAD); action gating matrix with 403 zero-write | BLOCKED / READY |
| CU-09…CU-13 | Create body parity; carrier link; amount/currency lexical; presence ≠ nonempty; resolve stale-response guard | READY |
| CU-14…CU-17 | Safe-not-found (create, transition); cross-LE list; eligibility display vs server 422 | READY |
| CU-18, CU-19 | Root seam (BLOCKED producer uptake); idempotency (BLOCKED DN-01) | BLOCKED |
| CU-20…CU-26 | Approval amount; stale transition; Settled wording; support ref vs root; 7 languages + RTL; responsive + keyboard; premium dialogs/no secrets | READY |
| CU-27, CU-28 | Family routing `/claimsXYZ`; regression incl. Claims backend suites on target | BLOCKED |
| CU-29 | Source→binary→process→browser binding | READY |
| CU-30 | PNG via supported export only | BLOCKED (PRES-183-04) |
| CU-31 | QuickView without by-ID request | READY |

OUT at the start (scope-change rows, approved by the owner decision above): CU-SCR-01 checkbox + BulkActionBar; CU-SCR-02 edit/delete/bulk
delete (incl. QuickView Edit button); CU-SCR-03 import/export; CU-SCR-04 server paging/search/sort; CU-SCR-05 multi-select status;
CU-SCR-06 generic `verify_datatable_page.py --reference slim` as acceptance (run and kept as a record only).

### 32.12 Test expectations (UI)

Module tests in the three owned test files; `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module Claims --reference slim`
run and recorded (CU-SCR-06); `quality-gate-datatable` result recorded against the bounded profile; RESX parity 7/7 with no placeholder;
build of frontend, gateway and SupplyChain service on the integrated target; real-Auth browser smoke with three identities and separate
profiles; `grep` scans for native dialogs, inline handlers and "Permission denied"/"Forbidden" text; independent VER on a frozen source.

### 32.13 Remaining gaps (recorded, not decided here)

- **Approved-amount list gap:** `ClaimSummary` has no `approvedAmount`; it shows only in the transition success message. Contract change not authorized.
- **G-MODAL:** MOD-0013 §4 requires `window.showConfirm` and forbids manual `Swal.fire` on layout pages; whether it can host the transition inputs is unverified. If not, a module-owned form surface (one more owned partial) needs a scope amendment.
- **G-ICONMAP:** FORM template requires an icon per field registered in shared `diten-field-icons.test.js`; that edit belongs to the integration owner.
- **G-DATETIME:** `occurredAt` needs date-time with offset; the shared date field is date-oriented; component choice is a Phase 1.5 item.
- **Verifier tension:** module-pack standard §15 expects DataTable verifier PASS; the approved OUT rows make the generic verifier record-only until a scope-aware profile (DN-02 / PRES-183-03) exists.
- G-TARGET integrated target; Claims backend absent from the common checkout; DN-01 retry policy; producer root uptake; PNG; nav/personalization codes; Loads 3.1.0 forward drift of the SHIPMENT-BUNDLE pin (closed by the Q380 re-pin to 3.1.0); `module-implementation-status.md` update is a separate path.

### 32.14 Effort and authorization boundary

O/M/P (person-hours, replacement of 0187-1/4-REMAINING and the UI sub-items of 0187-5/6-REMAINING, not additive): pack/Phase 1.5 4/8/16;
frontend 30/50/84; shared integration 8/16/28; independent UI VER 14/24/40; **total 56/98/168**; with the non-UI remainders 68/118/200
(net +6.8/+16/+14.4 against the old rows). Joint delivery with Returns lowers the shared parts (draft README).

Authorized UI work (owner decisions of 2026-09-26): Phase 1.5 table PH15-UI-187 (`docs/records/decisions/2026-09/mvp6-claims-ui-ph15-owner-decision-01.md`,
SHA-256 `95a5c4f40d1a912c29b95d82c5c83fc817ed9fef578d885ae064e480de30f74e`); module-first delivery in an isolated environment with integration at the end
(`docs/records/audits/2026-09/mvp6-ct-owner-decisions-modules-first-2026-09-26.md`, SHA-256 `63e8601ec5bf28225fa0793e1a882e533139adc4696c4af2fa32ebb378d9df32`);
DRAFT code overlays written in chat lanes and built, tested and runtime-verified later on the Mac, not writer-complete
(`docs/records/decisions/2026-09/mvp6-draft-overlays-owner-decision-01.md`, SHA-256 `050336246812218e2f22bb9cfb40529b6969d1ab96717113599a7efbaf8da67c`).
UI code is written only through a CT-dispatched lane; applying it to the shared target waits for the final integration.

Not authorized by this section: gateway, permission, navigation, L10n or icon-map edits except by the single integration owner; contract
changes; `done` status; commit or push.

## 33. Self-registration

Approved: `docs/records/decisions/2026-09/mvp6-self-registration-patches-signoff-owner-decision-01.md`

**Authority:** `docs/records/decisions/2026-09/mvp6-self-registration-design-owner-decision-01.md` (D1–D5 = A; pack preparation only). **Design:** [`mvp6-self-registration-prep-01`](../../../../docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md) (MANIFESTS.md, NAV-L10N-KEYS.tsv, TEST-PLAN.md).
**Foundation:** DCP-009 §21 (interface, hosted service, options, `PlatformRegistration` settings via the existing `X-Internal-Api-Key`, project reference and `Program.cs` lines — single integration owner).
This section specifies; it authorizes no code, `Program.cs`, `.csproj`, appsettings, `SharedResource`, Platform or gateway change, no new permission key or ID, and no commit, push or stash.

### Identity (D3 = A)

| Field | Value |
|---|---|
| ModuleCode / ModuleName / DisplayName | `claims-management` / `ClaimsManagement` / `Claims Management` |
| Domain / Service | `SupplyChainExecution` / `DitenSupplyChainService` |
| ModuleVersion / IsTenantAssignable / IsBaseline | `1.0.0` / true / false |
| SortOrder / Icon (SOFT, seed-once) | 430 / `bx-receipt` |
| Provider / tests (proposed paths) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/ClaimsManagementManifestProvider.cs` / `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/ClaimsManagementManifestProviderTests.cs` |
| Scope | every RoutePath starts with `/SupplyChain/`, none with `/Platform/` → Tenant |

### Pages

| PageCode | DisplayName | RoutePath | RequiredPermission | Parent | Nav | PageType | Sort |
|---|---|---|---|---|---|---|---|
| `CLAIMS` | Claims | `/SupplyChain/Claims` (approved in §32.4; not a route yet) | `supplychain.claims.read` | — | **true** | List | 10 |

### Actions

| Page | ActionCode | DisplayName | PermissionKey | Placement | Dangerous |
|---|---|---|---|---|---|
| `CLAIMS` | `CREATE` | Create Claim | `supplychain.claims.create` | Toolbar | no |
| `CLAIMS` | `INVESTIGATE` | Investigate | `supplychain.claims.investigate` | RowAction | no |
| `CLAIMS` | `WITHDRAW` | Withdraw | `supplychain.claims.investigate` | RowAction | **yes** |
| `CLAIMS` | `APPROVE` | Approve | `supplychain.claims.decide` | RowAction | no |
| `CLAIMS` | `REJECT` | Reject | `supplychain.claims.decide` | RowAction | **yes** |
| `CLAIMS` | `SETTLE` | Settle (no payment posted) | `supplychain.claims.settle` | RowAction | no |
| `CLAIMS` | `CLOSE` | Close | `supplychain.claims.decide` | RowAction | no |

Existing keys only: `ClaimPermissions` constants `Read`, `Create`, `Investigate`, `Decide`, `Settle` (accepted isolated source, `normal-source.tar.gz` `edb759a0…`). Pages and buttons mirror the §32 GoldenReferenceSlim tenant UI scope.

### Navigation keys (NAV-L10N-KEYS.tsv; 0/7 present today)

| Key | Required languages | Ships with |
|---|---|---|
| `Nav.Module.CLAIMSMANAGEMENT` | en, tr, fr, es, zh, ar, ru | this provider |
| `Nav.Page.CLAIMS` | en, tr, fr, es, zh, ar, ru | this provider |

Values are added to `frontend/Diten.Web/Resources/SharedResource.{lang}.resx` by the integration owner and reviewed by the l10n agent (no empty value, no English placeholder, no key echoing its own name). This pack does not supply or approve values.

### Tests (TEST-PLAN.md §2; all required before the module counts as closed)

| ID | Pass condition |
|---|---|
| M-01 | Identity exactly as above; `IsTenantAssignable` true |
| M-02 | Every manifest `RequiredPermission` / `PermissionKey` is in the reflected `public const string` fields of `ClaimPermissions` |
| M-03 | Every reflected key is in the manifest or on the API-only allow-list with a reason: none expected (every constant is modeled; any addition needs a reason) |
| M-04 | Manifest RoutePaths = the frontend view-route set of `SupplyChainClaimsController` (§32.4; to be built), counts equal (cross-checked by W-01) |
| M-05 | The action table above equals the manifest actions per page (code, key, placement, dangerous flag) |
| M-06 | PageCodes, RoutePaths and ActionCodes (per page) unique, case-insensitive |
| M-07 | Exactly one `IsNavigationVisible` page, with a null parent; every other page has a parent |
| M-08 | No RoutePath starts with `/Platform/` |

Shared guards W-01…W-04 and reconcile-state R-01…R-04 (DCP-009 §21.3) must also be green for this module.

### Ship rule (D4 = A)

The provider, its `AddSingleton<IModuleManifestProvider, …>` line and its navigation keys ship **together with this module's UI** in the integrated target (Q14/Q15), never ahead of it.

### Open gaps (carried, not solved)

1. `ClaimPermissions.cs` exists only in the accepted isolated source, not in the common checkout.
2. `CREATE` and every row action also need `supplychain.shipments.read` (G-SHIPREAD); the single-key action model cannot express that conjunction.
3. The Claims UI is approved (§32) but not built; the route and actions are re-checked against the built UI (M-04/M-05, W-01/W-02).
4. Runtime tests R-02…R-04 need a native executor and the integrated target.

## 34. Correlation root behind the Gateway (r1)

> **Revision r1 — `ready-for-dev`, `approval_status: pending`.** Option C of MOD-0183 r11 (pack section "Correlation root behind the
> Gateway (r11)", Natig 2026-11-15), as MOD-0186 r11/r12 §36 applied it to Returns (Beste 2026-11-20 and 2026-11-24,
> `docs/records/decisions/2026-11/mod-0186-correlation-c-path-owner-decision-01.md`), applied to Claims. Mandate: Beste, 2026-11-27,
> "devam edelim" on D7 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27.md` §3; `docs/roadmap/plans/mvp6-development-plan-v10.3.md`
> D7). Needs an independent review (CT-APR-02) and a CT-APR-01 row before any code; that approval covers DL-2 only. Code facts below are
> measured on `main` `85e3b1eec` (2026-11-27; the Claims sources are byte-identical on the MVP-1 line); the claim that the rule fails
> behind the Gateway is an inference from code, not a live measurement.
>
> **Revision r2 (2026-11-30)** closes the independent review of r1 (KOŞULLU; F-1…F-7); the closure table and the change log are 34.9.
> What r2 adds is measured on `origin/main` `e51672524`; every source this section cites is byte-identical between `85e3b1eec` and
> `e51672524` (`git diff --stat` over the cited paths: empty), so the r1 line numbers stand.

**Cause.** The Gateway does not adopt a caller's `X-Correlation-Id`: it removes the caller's header and forwards a value it minted
(`gateway/Diten.ApiGateway/Observability/EdgeCorrelation.cs:16-17`, `CorrelationPropagationDelegatingHandler.cs:24-27`); the caller's
value travels apart on `X-Client-Correlation-Id`. This is a security decision and stays. The Claims service still requires the request's
correlation to equal a root (prefix `services/Diten.SupplyChainService/src/Diten.SupplyChainService.`):

| Place | Check |
|---|---|
| `Persistence/Features/Claims/ClaimRepository.cs:32` | replay: the receipt's stored correlation ≠ request → 409 `CLAIM_CORRELATION_MISMATCH` (create and transition; reached from `:65`, `:94` and the post-commit recovery `:169`) |
| `Persistence/Features/Claims/ClaimRepository.cs:71` | create: the shipment's `lifecycleCorrelationId` (`snapshot.Root`) ≠ request → 409 |
| `Persistence/Features/Claims/ClaimRepository.cs:102` | transition: the claim's `CorrelationRoot` ≠ request → 409 |

The Web adapter sends the Shipment root as `X-Correlation-Id` on create and transition (`frontend/Diten.Web/Controllers/SupplyChainClaimsController.cs:233`
`ClaimRootResolution.From`, `:247` header = `root.Root`; log lines `:250-251`, `:257-258` write the root), and the Gateway replaces it, so
behind the Gateway every create, transition and replay answers 409. The service tests do not see it: the HTTP host's Claims reader stub
echoes the request's correlation back as the shipment root (`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Common/ReturnsClaimsHttpHost.cs:112-117`,
file comment `:41-45`). Q279 (§32.4, 2026-10-03) measured the old rule without the Gateway.

**Decision.** Option C, as for Shipments (MOD-0183 r11) and Returns (MOD-0186 r11): the service decides the root. Options A (match on
`X-Client-Correlation-Id`) and B (a body field) are not chosen, for the reasons recorded in MOD-0183 r11. Option C for Claims is
confirmed (r2): Beste, 2026-11-27, `docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` item 3; O-187-1 is closed (34.7).

### 34.1 Rules

| # | Rule |
|---|---|
| CLR-1 | The claim's root is the `X-Correlation-Id` the service received on `createClaim` (behind the Gateway: the Gateway's). It is stored as `Claim.CorrelationRoot` at create (`ClaimRepository.cs:76` already stores the request's value; with CLR-2 it is no longer forced to equal the shipment's), never changed, never derived from the shipment and never taken from `X-Client-Correlation-Id`. The link to the shipment stays `ShipmentId`. Claims created before DL-2 keep the root they have (the shipment's); nothing is back-filled, and such a claim is transitioned and replayed under any later correlation exactly like a new one (r2, CLC-11). A nil UUID never becomes a root (r2, CLR-10). |
| CLR-2 | `createClaim` does not compare the shipment's `lifecycleCorrelationId` with the request (`ClaimRepository.cs:71` removed); `transitionClaim` does not compare the request's correlation with the claim's root (`:102` removed). A different correlation is not a refusal. No other check moves: scope, permissions, lifecycle, carrier, amount rules, `RequireIndexes`, and the reference reader's `CLAIM_REFERENCE_INCOMPLETE` (503) / `CLAIM_REFERENCE_INVALID` (502) for a missing or malformed shipment root (`Infrastructure/Features/Claims/ClaimReferenceReader.cs:10-11`, `:49-50`) stay as they are (O-187-3). |
| CLR-3 | Every claim event and outbox envelope and every `claims_audit` row carries the stored root: the envelope's `correlationId` (`ClaimRepository.cs:132`, today the request value `root`) and the audit's `CorrelationRoot` (`:127`, today the request value) are written from `claim.CorrelationRoot`. On create the two are equal. `causationId` is unchanged. |
| CLR-4 | The request's correlation is the command's trace: it is the response `X-Correlation-Id` and `error.correlationId` (`Api/Features/Claims/ClaimContextMiddleware.cs:50-51`), it is written on that command's idempotency receipt in the existing field (`ClaimRepository.cs:119`; field name kept, no migration, read as the trace) and on its log lines (`ClaimContextMiddleware.cs:109`). The shipment read keeps its own fresh trace (`ClaimReferenceReader.cs:96`, unchanged). |
| CLR-5 | Replay: a receipt is found by (tenant, legal entity, operation, target-or-create, key). Same fingerprint → the original result with `idempotentReplay: true` and the **current** request's correlation in the header; the correlation is not compared (`ClaimRepository.cs:32` removed; the comment `:63` "root is checked before fingerprint" changes). Different fingerprint → 409 `IDEMPOTENCY_KEY_REUSED` as today. Same rule as MOD-0183 R11-5 and MOD-0186 RR-5. |
| CLR-6 | No caller value decides a root or gates a write: `X-Client-Correlation-Id` is not read by the service. The 400 `INVALID_REQUEST` for a missing or non-UUID `X-Correlation-Id` (`ClaimContextMiddleware.cs:68`) is unchanged; its generated trace (`:50`) is never a root. On `createClaim` the same refusal also covers the nil UUID (r2, CLR-10). |
| CLR-7 | 409 `CLAIM_CORRELATION_MISMATCH` leaves `createClaim` and `transitionClaim`: no Claims path returns it. No other operation declares the code, so it leaves the contract (34.2 K-3) and, in the same change, `ContractErrorCodes.ClaimCorrelationMismatch` (`Application/Common/ContractErrorCodes.cs:95`, `:121`) and its message entry (`Api/Features/Claims/ClaimContractError.cs:21`); `ContractErrorCodeParityTests` stays green in both directions. r2: the constant is removed in the one contract commit of the shared PR, together with `CorrelationRootMismatch` of MOD-0185 (34.2). |
| CLR-8 | Web adapter: `X-Correlation-Id` on every Claims call is the adapter's trace for that call (as for GET today, `SupplyChainClaimsController.cs:182`, `:302`). It no longer reads `lifecycleCorrelationId`; `ClaimRootResolution` (`Models/SupplyChain/Claims/ClaimViewModels.cs:126`) and its adapter-originated 503 / 502 mapping (`SupplyChainClaimsController.cs:233-240`) leave the mutation path. r2 (F-7): the types are deleted, not kept — once `:233-240` goes, `ClaimRootResolution` (`ClaimViewModels.cs:125-153`) and `ClaimRootState` (`:116-123`) have no production user; the only other user is the theory `Root_resolution_follows_the_annex` (`frontend/Diten.Web.Tests/Forms/ClaimFormContractTests.cs:82-94`), so both types and that theory are deleted in DL-2. The answer log line writes the adapter's trace together with the `X-Correlation-Id` of the Gateway's response (the correlation the service received; on create, the claim's root), read before the adapter replaces the response header with its trace (`:256`), so the support reference the user sees reaches the service log and the claim's root without the Gateway request log (MOD-0186 RR-8 wording). The shipment pre-read stays for its 404 mapping (O-187-4). The browser never had the root and still does not. |
| CLR-9 | UI code set: `CLAIM_CORRELATION_MISMATCH` leaves the adapter's published-code list (`SupplyChainClaimsController.cs:44`) and comment (`:133`), the page map and branch comment (`wwwroot/assets/js/SupplyChain/Claims/index.js:81`, `:657`), `index.l10n.js:112`, `Views/SupplyChain/Claims/_IndexL10n.cshtml:124`, the `ErrClaimCorrelationMismatch` key of the 7 `ClaimsIndex` languages (`Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx:95`) and the Web tests that list it (`frontend/Diten.Web.Tests/Forms/ClaimFormContractTests.cs:250`, `JavaScript/ClaimIndexBehaviorTests.cs:152`), in DL-2, together with the contract version of 34.2. |
| CLR-10 | **Nil is never a root (r2, F-1; CT decision 2026-11-30).** On `createClaim` the nil UUID (`00000000-0000-0000-0000-000000000000`) is not an acceptable `X-Correlation-Id`: it is refused exactly as a missing or non-UUID header is — 400 `INVALID_REQUEST` at the header gate (`ClaimContextMiddleware.cs:68`), with the generated rejection trace of `:50` as the response `X-Correlation-Id` and `error.correlationId` — after 401 / 403 and before the body, the receipt lookup and the shipment read. Nothing is written and no key is reserved: a create replay sent with nil is refused the same way, and the same key sent again with a non-nil correlation is served normally. On `queryClaims` and `transitionClaim` nil stays a syntactically valid trace, echoed as today (CLR-4); there it is written on that command's receipt only, never on a claim, an envelope or a `claims_audit` row (CLR-3). A root already stored as nil — possible only for a claim created before DL-2 on a shipment whose root was nil (`ClaimReplayTests.cs:11`) — is kept (CLR-1); whether such a claim exists is a data question, not measured here. Through the Gateway a nil cannot arrive: it forwards the value it minted (`services/Diten.Platform.Common/src/Diten.Platform.Common/Observability/CorrelationIdMiddleware.cs:74`), so the rule guards a direct call to the service. The shipment reader's rule is separate and unchanged: a nil shipment `lifecycleCorrelationId` is still a present value for `CLAIM_REFERENCE_INCOMPLETE` / `CLAIM_REFERENCE_INVALID` (CLR-2, O-187-3), but it is no claim's root. |

### 34.2 Contract versions needed

No contract file is touched here. Single writer MVP-6 CT. **Number: SHIPMENT-BUNDLE 3.8.0**, one minor shared with MOD-0185 (Loads, same
defect) — set by Beste on 2026-11-27 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md` item 3). 3.6.0 is MOD-0186
Returns and 3.7.0 is MOD-0183 warehouse intake (CT decision `docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md`),
and the change has the same shape and the same justified semver exception as 3.6.0 (removing an error the server no longer sends after the
slice breaks no client; the only client is the Web Claims adapter and page, which drop it in the same slice, CLR-9). The proposal and patch
are CT work, written before DL-2 development and measured with `git apply --check` on the line DL-2 merges into; CLC-9 measures DL-2
against that patch.

**Versions before 3.8.0 are a precondition, in this order (r2, F-6).** State measured on 2026-11-30:

| # | Version | Carried by | State |
|---|---|---|---|
| P-1 | 3.5.1 | MOD-0183 DL-8 | on the MVP-1 line (commit `20aaffc78`; `info.version` 3.5.1 at its head `8c32f4d90` and, same file, at the CT worktree head `4a93f5da6`); not on `origin/main` `e51672524`, where `docs/analysis/contracts/shipment-bundle.openapi.yaml:15` reads 3.5.0 |
| P-2 | 3.6.0 | MOD-0186 DL-6 | proposal and patch tracked (`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.6.0.patch`); applied on neither line |
| P-3 | 3.7.0 | MOD-0183 DL-5 (warehouse intake) | number assigned; patch not written |
| P-4 | 3.8.0 | the DL-2 of this pack together with MOD-0185 DL-2 | not written; cut on 3.7.0 |

DL-2 does not merge before P-1, P-2 and P-3 are on the line it merges into. If 3.7.0 is still gated when DL-2 is ready, exchanging the
numbers is a CT decision (same record, item 3); this pack does not re-number. The places below are on the 3.6.0 result: r2 re-measured them
by applying the tracked 3.6.0 patch to the 3.5.1 file of `4a93f5da6` in a scratch copy (`git apply --check` clean; `info.version` 3.6.0).
They move with 3.7.0 and are measured again when the 3.8.0 patch is written.

| # | Place | Change |
|---|---|---|
| K-1 | `createClaim` and `transitionClaim` descriptions (`:3003-3011`, `:3027-3035`) and the `queryClaims` description (`:2701-2709`) | annex v3.0.0 → v3.1.0; the embedded JSON's `"root": [409, "CLAIM_CORRELATION_MISMATCH"]` leaves; a 3.8.0 paragraph states CLR-1…CLR-6 and CLR-10 (root = the correlation the service received on `createClaim`; later commands and replays not compared; a nil refused on create) |
| K-2 | `components/parameters/CorrelationId` (`:3333-3345`; its description is `:3337-3344` — r2 corrects the `:3336-3343` of r1) | its "Loads ve Claims yollari degismez" sentence (`:3344`) becomes: on Claims paths the "envelope correlation = request correlation" rule holds only for `createClaim`, and `createClaim` refuses a nil UUID (CLR-10). The sentence is written once, for Claims and Loads, in the shared patch (MOD-0185 L-2) |
| K-3 | 409 of `createClaim` (`:2862-2868`) and of `transitionClaim` (`:3186-3192`) | the `CLAIM_CORRELATION_MISMATCH` example leaves both; the 409 status stays (`IDEMPOTENCY_KEY_REUSED`). The code then has no `code:` occurrence in the contract — the extraction rule of `ContractErrorCodeParityTests.cs:16`; a description may still name it as history, as 3.6.0 does for the Returns code — → CLR-7 constant removal |
| K-4 | Claims annex `claims-semantics-v3.0.0.md` | a new file `claims-semantics-v3.1.0.md` (v3.0.0 kept) replaces `:8` ("different valid UUID→409 CLAIM_CORRELATION_MISMATCH"), `:125` (create needs the Shipment-root seam), `:131` (nil "syntactically allowed"), `:138-139` (root check before fingerprint), `:141-147` (create uses the Shipment root; transitions/replays must match; same-root replay), `:179` (code row), `:188-191` (H02, H03, "wrong root+changed payload"). It keeps the 503 / 502 shipment-root rules for create (O-187-3) and says: the `correlationId` of a claim envelope carries no link to the shipment; the link is `shipmentId` only; claims created before DL-2 carry the shipment's root. **Nil, one rule (r2, F-1).** Once the root is the correlation of the request, v3.0.0 contradicts itself: it lets a nil correlation in (`:131`), compares it with the shipment root (`:8` and `:145`, "including nil when different") and says a nil is "never a new root" (`:188`) — yet under C a nil sent on create would be exactly a new root. v3.1.0 states one rule and nothing else about a nil correlation: on `createClaim` it is refused with 400 `INVALID_REQUEST`; on `queryClaims` and `transitionClaim` it is a valid trace (the "valid GET nil trace echoed" half of `:188` stays). A nil shipment `lifecycleCorrelationId` stays a present value for the 503 / 502 rules of the reader ("Same nil is not automatically missing", `:8`) |

**One delivery (r2, F-3; CT decision 2026-11-30).** MOD-0187 DL-2 and MOD-0185 DL-2 are delivered together: one work package, one PR.
The patch owner is the MOD-0187 DL-2 work package; MOD-0185 DL-2 is the second part of that work package, not a separate dispatch. The PR
carries the one SHIPMENT-BUNDLE 3.8.0 patch (the YAML, `claims-semantics-v3.1.0.md` and `loads-semantics-v3.2.0.md`), both removals in
`ContractErrorCodes.cs` (`ClaimCorrelationMismatch` and `CorrelationRootMismatch`, each with its list entry), the Claims and the Loads
service changes and both UI code sets (CLR-9; MOD-0185 LR-9). Why one PR and not two: `ContractErrorCodeParityTests` compares the one YAML
with the one constants file in both directions (`ContractErrorCodeParityTests.cs:27`, `:35`), so the patch and both constant removals
cannot be split over two changes; and both repositories return their code as a string literal (`ClaimRepository.cs:32`, `:71`, `:102`;
`LoadRepository.cs:17`, `:45`), so a PR that carried the patch with the service change of only one module would leave the other module
answering a code the contract no longer declares, with no compile error to show it. Inside the PR the contract commit — the patch and both
constant removals, one commit — comes after the two service changes or is the same commit; it never precedes either. Neither DL-2 merges
alone.

DocsPathGuard: the YAML target is re-pinned from the digest of the base to the 3.8.0 digest once, in a separate owner record and CT commit
(3.5.0 / 3.5.1 / 3.6.0 pattern). Gateway routes are unchanged.

### 34.3 Not changed

Lifecycle and arrows, permissions (`supplychain.claims.*`, G-SHIPREAD), scope and 404 rules, amounts and decimal rules, carrier rules,
event types and payloads, status codes other than CLR-7 and the nil refusal of CLR-10 (an existing code, 400 `INVALID_REQUEST`), the §32
screens other than CLR-9, every MOD-0183, MOD-0185 and MOD-0186 file (the Loads files of the same PR change under MOD-0185 DL-2, not under
this pack; the one shared edit is described in 34.2).

### 34.4 Other modules

MOD-0186 DL-6 changes only the Returns stub of the shared `ReturnsClaimsHttpHost.cs` (`StubReturnReferenceReader`, `:104-108`); DL-2 changes
only the Claims stub (`StubClaimReferenceReader`, `:112-117`) and must run after DL-6 (34.6). MOD-0185 (Loads) fixes the same defect for
Loads; its DL-2 is the second part of the DL-2 work package of this module and shares the PR and the 3.8.0 patch (34.2). The nil rule covers
Claims (CLR-10) and Loads (MOD-0185 LR-10) only: the Returns annex keeps its own wording — a nil correlation is "syntactically valid"
(`docs/analysis/contracts/returns-semantics-v3.0.0.md:16-17`, carried unchanged into the 3.6.0 annex) — and no MOD-0183 or MOD-0186 file
is touched here (XMC-001). r2 records that difference; it changes nothing in those modules.

### 34.5 Acceptance and sabotage

Service tests under `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Claims/` and the HTTP host; Web tests in
`frontend/Diten.Web.Tests/`. **Gateway-like host:** in every CLC row the Claims reader stub of `ReturnsClaimsHttpHost` returns a shipment
root fixed when the host is built, never the request's correlation, and each request carries a new correlation, as the Gateway does.
Each sabotage turns its row red on production code.

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| CLC-1 | Create over HTTP with correlation c1 while the shipment's root is s0 ≠ c1: 201; stored `CorrelationRoot` = c1; `ClaimOpened` envelope `correlationId` = c1 | S-CLC-1: restoring `ClaimRepository.cs:71` turns it red |
| CLC-2 | Transitions Investigating, Approved (with amount), Settled, Closed (and the Rejected and Withdrawn paths) each with a new correlation c2, c3…: 200, not 409. A claim created before DL-2 is CLC-11 (r2) | S-CLC-2: restoring `:102` turns it red |
| CLC-3 | Every envelope and every `claims_audit` row of CLC-1 and CLC-2 carries c1; each command's receipt carries its own request correlation; each response `X-Correlation-Id` and `error.correlationId` equals that request's correlation. Replaces the assertion of `ClaimSettlementBoundaryTests.Every_claim_event_type_carries_the_shipment_root` (§16) | S-CLC-3: writing the request correlation into the envelope (`:132`) or the audit (`:127`) turns it red |
| CLC-4 | §16 item: the 7 event types carry the claim's root (CLC-3 over all types) | as CLC-3 |
| CLC-5 | Replay of create and transition with the same key and body and a new correlation: original result, `idempotentReplay: true`, header = the new correlation, no second write, receipt, audit or event; a changed body → 409 `IDEMPOTENCY_KEY_REUSED`. `ClaimReplayTests.cs:39` (`wrongRoot` → 409) becomes "a different correlation is accepted". The post-commit recovery is CLC-10 (r2) | S-CLC-5: restoring `:32` turns it red |
| CLC-6 | Host self-test: two requests with different correlations to the Claims reader stub return the same fixed shipment root, different from both | S-CLC-6: making the stub echo `context.CorrelationId` again turns it red |
| CLC-7 | Web adapter: create and transition send the adapter's trace; the fixture shipment's `lifecycleCorrelationId` appears in no outgoing header, log line or response; the adapter originates no 503 / 502 root code; the answer log line carries the trace with the `X-Correlation-Id` of the Gateway's response (fixture: a value different from the trace); the browser receives the trace | S-CLC-7: sending the root as `X-Correlation-Id` turns it red; S-CLC-7b: leaving the Gateway response's `X-Correlation-Id` out of the answer log line turns it red |
| CLC-8 | Through the real Gateway (lane stack): create, then Investigating, Approved and Settled on that claim succeed; a caller-sent `X-Client-Correlation-Id` changes nothing; the stored root equals the Gateway's create correlation (also measures CU-VS1's root clause and the §16 item) | — (E4 evidence) |
| CLC-9 | The SHIPMENT-BUNDLE / `claims-semantics` / `loads-semantics` proposal and the one 3.8.0 patch the CT writes for 34.2 applied byte-for-byte, in the one PR that carries both modules (r2, 34.2); all contract example tests green; `ContractErrorCodeParityTests` green in both directions with `ClaimCorrelationMismatch` and `CorrelationRootMismatch` both removed; at the head of that PR this table and MOD-0185 LC-1…LC-11 are green in the same run; no Claims UI file, adapter list or test names `CLAIM_CORRELATION_MISMATCH`, and no file under `services/Diten.SupplyChainService/src` or `frontend/Diten.Web` contains it (CT check: `git grep`); the 7 `ClaimsIndex` languages stay in parity | Any contract or annex byte that differs from the CT patch, a leftover constant (parity red) or a leftover UI reference turns it red; S-CLC-9b: applying the patch with only one of the two constants removed turns the parity test red |
| CLC-10 | Post-commit recovery (r2, F-4; the counterpart of MOD-0185 LC-6): with the commit probe failing at `afterCommit` (the arrangement of `ClaimAtomicityTests.cs:50`), for create and for transition, (a) the request itself answers the original result with `idempotentReplay: true` through the recovery read (`ClaimRepository.cs:169`), not 409 and not 503; (b) the retry with the same key and body under a new correlation answers the same result and the four collection counts do not change; (c) when the receipt the recovery read finds carries another correlation than the request — arranged by the test probe rewriting the stored correlation of the just-committed receipt before it fails, the only deterministic way to reach `:169` with a different correlation — the answer is still the original result, not 409 | S-CLC-10: restoring `:32` turns (b) and (c) red |
| CLC-11 | A claim created before DL-2 (r2, F-2): a claim whose stored `CorrelationRoot` is the shipment root s0 and whose create receipt carries s0 — the same documents the code before DL-2 writes (`ClaimRepository.cs:76`, `:119`; DL-2 renames no stored field), seeded by creating the claim with s0 as the request correlation on a host whose shipment root is s0. Each transition under a new correlation c2, c3…: 200; every envelope and every `claims_audit` row of those transitions carries s0; the stored root is still s0 afterwards (nothing back-filled); the replay of the old create and of a transition (same key and body, new correlation) answers the original result with `idempotentReplay: true` and writes nothing | S-CLC-11: restoring `:102` or `:32` turns it red; writing the request correlation into `Claim.CorrelationRoot` on a transition turns the root assertion red |
| CLC-12 | Nil is never a root (r2, F-1; CLR-10): `createClaim` over HTTP with a nil `X-Correlation-Id` → 400 `INVALID_REQUEST`; the response `X-Correlation-Id` and `error.correlationId` are one generated non-nil UUID; `claims`, `claims_receipts`, `claims_audit`, `claims_outbox` and `central_audit_outbox` are unchanged and the Claims reader stub is not called; the same key and body sent again with a non-nil correlation → 201 (no key was reserved); a nil sent with a key that already has a create receipt → 400, not a replay; without a valid token the nil create is 401, without the permission 403 (the order of `ClaimContextMiddleware.cs:64-68`). `queryClaims` and `transitionClaim` with nil → 200 with nil echoed, and the envelope and `claims_audit` row of that transition carry the stored root. Replaces `ClaimReplayTests.cs:11` (a nil root persists) and the create case of `ClaimIsolationTests.cs:111` (a nil create proceeds; the nil-trace case moves to GET) | S-CLC-12: removing the nil refusal turns it red (a claim with a nil root is stored) |
| CLC-13 | Central audit (r2, F-5; BL-501, 34.6): for CLC-1 and CLC-2 each fresh command leaves exactly one `central_audit_outbox` row with `EntityId` = the claim id; its `CorrelationId` is the correlation of that request (c1 on create; c2, c3… on the transitions), while the `claims_audit` rows of the same commands carry c1. A replay (CLC-5) and a refused request (CLC-12) leave no central row | S-CLC-13: assigning anything but the request correlation to `loggingContext.CorrelationId` (`ClaimContextMiddleware.cs:109`) turns it red; S-CLC-3 covers the `claims_audit` half |

The full SupplyChain and Web test assemblies run unfiltered; the phase-1 gates and the Python script tests run before any PR.

### 34.6 Owned files (DL-2)

Prefix S as in §25. Changed: `S.Persistence/Features/Claims/ClaimRepository.cs`, `S.Api/Features/Claims/ClaimContextMiddleware.cs` (r2: the
nil refusal of CLR-10 only), `S.Application/Common/ContractErrorCodes.cs` (shared file — the same-change exception of 34.2, as MOD-0183
DL-8 §5; r2: this work package removes both constants with their list entries in the one contract commit, `ClaimCorrelationMismatch` for
this pack and `CorrelationRootMismatch` for MOD-0185 LR-7), `S.Api/Features/Claims/ClaimContractError.cs` (`:21` only); tests
`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Claims/{ClaimReplayTests.cs, ClaimSettlementBoundaryTests.cs, ClaimIsolationTests.cs, ClaimAtomicityTests.cs}`
(r2: `ClaimReplayTests.cs:11` and `ClaimIsolationTests.cs:111` for CLC-12; the fixture and probe of `ClaimAtomicityTests.cs` only as far
as the CLC-10 arrangement needs them), new `…/Claims/ClaimCorrelationRootTests.cs`, and `…/Common/ReturnsClaimsHttpHost.cs` (Claims stub
and the file comment only). Web: `frontend/Diten.Web/Controllers/SupplyChainClaimsController.cs`, `frontend/Diten.Web/Models/SupplyChain/Claims/ClaimViewModels.cs`
(r2, F-7: `ClaimRootResolution` and `ClaimRootState` are deleted — CLR-8), and the CLR-9 files (`wwwroot/assets/js/SupplyChain/Claims/{index.js, index.l10n.js}`,
`Views/SupplyChain/Claims/_IndexL10n.cshtml`, `Resources/Views/SupplyChain/Claims/ClaimsIndex.{en,tr,fr,es,zh,ar,ru}.resx`) with
`frontend/Diten.Web.Tests/{Forms/ClaimFormContractTests.cs, JavaScript/ClaimIndexBehaviorTests.cs}` (r2: the theory
`Root_resolution_follows_the_annex`, `Forms/ClaimFormContractTests.cs:82-94`, is deleted with the types) and the Claims controller tests.
Contract files (34.2) only by applying the CT patch, once, for both modules. Not written under this pack: `gateway/**`, service
`Program.cs`, any building-block or Platform file, any Shipment, Returns or Loads source, the Returns stub (the Loads sources of the same
PR are changed under MOD-0185 DL-2). **Order:** DL-2 starts after MOD-0186 DL-6 is on its line (shared host file) and merges only together
with MOD-0185 DL-2, after 3.5.1, 3.6.0 and 3.7.0 are on that line (34.2).

**Audited Events (AUD-001):** DL-2 adds no write command; the `CreateClaimCommand` and `TransitionClaimCommand` audit rows are unchanged
(the module-local `claims_audit` row keeps its fields; only the `CorrelationRoot` value source changes, CLR-3). **Central audit (BL-501;
r2, F-5):** the central row (`central_audit_outbox`, enlisted with the claim id at `ClaimRepository.cs:137`) carries the correlation of the
request — the trace of the command — while the module row in `claims_audit` carries the root of the claim; on create the two are equal, on
a transition they differ, and that is intended (CLC-13). This is measured, no longer an inference: the recorder takes the correlation from
the scope (`CentralAuditRecorder.cs:110`), the SupplyChain scope adapter returns the request context value
(`SupplyChainCentralAuditScope.cs:52`), and the Claims gate sets that value from the request header (`ClaimContextMiddleware.cs:109`). A
nil trace is replaced by the own id of the central row (same recorder line). DL-2 changes neither the recorder nor the scope adapter and
keeps the assignment of `:109`.

### 34.7 Open items

- **O-187-1 — closed (r2).** Option C for Claims is confirmed: Beste, 2026-11-27 (`docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md`
  item 3).
- **O-187-2 — closed (r2).** One SHIPMENT-BUNDLE 3.8.0 for Claims and Loads (same record, item 3), delivered as one work package and one
  PR whose patch owner is the DL-2 work package of this module (CT, 2026-11-30; 34.2). The base is 3.7.0; exchanging the numbers if 3.7.0
  is still gated stays a CT decision under the same item and is not a question of this pack.
- **O-187-3 (CT / Beste):** `CLAIM_REFERENCE_INCOMPLETE` (503) and `CLAIM_REFERENCE_INVALID` (502) still refuse a create when the
  shipment detail has no valid `lifecycleCorrelationId`, although the claim no longer uses it. Proposal: keep them in r1 (CLR-2, no other
  check moves) and decide in the annex version, as MOD-0186 O-R11-2.
- **O-187-4 (CT):** the adapter's shipment pre-read now only maps a 404 the backend gives anyway. Proposal: keep it in DL-2; removing it is
  a later clean-up (as MOD-0186 O-R11-3).

r2 opens no new item. The nil rule (CLR-10), the claim created before DL-2 (CLC-11) and the one delivery (34.2) are CT decisions of
2026-11-30, applied here; they were given with the r2 dispatch, and their record file is CT work, not part of this pack.

### 34.8 Revision r1 — what changed and why

| Place | Before r1 | r1 |
|---|---|---|
| Front matter | no `revision`, no `approval_status` | `revision` r1, `approval_status: pending`, `status_note` r1 sentence |
| §7 | — | SHIPMENT-BUNDLE 3.8.0 (proposed) + `claims-semantics-v3.1.0.md` row |
| §8 | "carry UUID correlation unchanged into events" | the claim's root; request correlation = trace; envelope correlation is no link to the shipment |
| §16 correlation item | ✅ MET (shipment root) | ↻ RE-MEASURE by CLC-3, CLC-4, CLC-8 |
| §32.4 | adapter sends the Shipment root | r1 note: adapter's trace from DL-2 (CLR-8, CLR-9) |
| §32.8 `CLAIM_CORRELATION_MISMATCH` row | 409 shown | no longer sent; leaves with DL-2 and the contract |
| §32.11 CU-VS1 | Gateway `X-Correlation-Id` = Shipment root | the Gateway's correlation is the claim's root |
| §34, slice table | — | new |

No other section changes meaning. Earlier text describing the Shipment-root rule (§23 rows, §28–§31, annex D187-05 citations, Q279) is
history; where it conflicts with §34, §34 governs from DL-2 on.

### 34.9 Revision r2 — review closure and what changed

r2 (2026-11-30) closes the independent review `docs/records/reviews/MOD-0187/2026-11-30-ef9dec61.md` of r1 (LF sha256
`ef9dec61805d04b4dbcfa09de074522d743e05620fbfea7444474912024e699f`; KOŞULLU; 3 ORTA, 4 DÜŞÜK). Each finding was measured again on
`origin/main` `e51672524` before it was closed. The CT decisions applied are those of 2026-11-30, given with the r2 dispatch. Scope stays
DL-2; no rule of r1 changes meaning except where a row below says so.

| Finding | Measured on `origin/main` `e51672524` | Closed by |
|---|---|---|
| F-1 ORTA — a nil UUID becomes a root | Holds. The header parser accepts any `D`-format UUID, nil included (`ClaimContextMiddleware.cs:12-21`); `:68` refuses only a missing or non-UUID header; the handler passes the value as the root (`CreateClaimHandler.cs:13`) and `ClaimRepository.cs:76` stores it. Annex v3.0.0: `:131` allows nil, `:8` and `:145` compare it with the shipment root, `:188` says "never a new root". Two tests pin the old behaviour: `ClaimReplayTests.cs:11` (a nil root persists) and `ClaimIsolationTests.cs:111` (a nil create proceeds) | CLR-10 (refused, 400 `INVALID_REQUEST`), CLR-1, CLR-6; K-2 and K-4 (one rule in annex v3.1.0); CLC-12 with S-CLC-12; the middleware and the two tests added to 34.6 |
| F-2 ORTA — no AC for a claim created before DL-2 | Holds: CLC-2 and CLC-5 use only claims created inside the test under the new rule. The stored fields are the same before and after DL-2 (`ClaimRepository.cs:76`, `:119`), so no migration is involved | CLC-11 with S-CLC-11; CLR-1 and CLC-2 point to it |
| F-3 ORTA — which slice carries the 3.8.0 patch | Holds, and is tighter than written: the parity test reads every `code:` of the one YAML (`ContractErrorCodeParityTests.cs:16`) and compares it with the one constants file in both directions (`:27`, `:35`), so the patch and both constant removals cannot be split; both repositories return their code as a string literal (`ClaimRepository.cs:32`, `:71`, `:102`; `LoadRepository.cs:17`, `:45`), so a patch-first PR would still compile | 34.2 "One delivery": one work package and one PR, patch owner MOD-0187 DL-2, MOD-0185 DL-2 its second part; CLC-9 with S-CLC-9b; 34.6; §7; slice note. O-187-2 closed |
| F-4 DÜŞÜK — post-commit recovery not tried under a new correlation | Holds: the recovery read (`ClaimRepository.cs:169`) calls the same `Replay` as `:65` and `:94`; the existing test retries under the same root (`ClaimAtomicityTests.cs:57`) | CLC-10 with S-CLC-10; CLC-5 points to it |
| F-5 DÜŞÜK — which correlation the BL-501 central row carries | Measured, no longer an inference: recorder `CentralAuditRecorder.cs:110`, scope adapter `SupplyChainCentralAuditScope.cs:52`, gate `ClaimContextMiddleware.cs:109` — the correlation of the request. `CreateClaimCommand.cs:10` returns null and the repository supplies the claim id when it enlists (`ClaimRepository.cs:137`) | the central-audit sentence of 34.6; CLC-13 with S-CLC-13 |
| F-6 DÜŞÜK — the earlier contract versions are a precondition; K places not measurable on `main` | Holds: `origin/main` is 3.5.0; 3.5.1 is on the MVP-1 line only (`20aaffc78`); 3.6.0 is not applied; 3.7.0 and 3.8.0 are not written. The K-1, K-3 and K-4 places were reproduced by applying the tracked 3.6.0 patch to 3.5.1 in a scratch copy; K-2 was off (`:3336-3343` → `:3333-3345`, sentence on `:3344`) | 34.2 table P-1…P-4 and its merge rule; K-2 corrected; §7; slice note |
| F-7 DÜŞÜK — `ClaimRootResolution` still used by a test | Holds: its users are the adapter (`SupplyChainClaimsController.cs:233`, leaving with CLR-8) and one theory (`ClaimFormContractTests.cs:82-94`); `ClaimRootState` has the same two users | CLR-8 and 34.6: both types and the theory are deleted in DL-2; "if no other user remains" is gone |

Also measured for r2, because the review had not read them: the Gateway drops the caller value and forwards the correlation it minted
(`gateway/Diten.ApiGateway/Observability/CorrelationPropagationDelegatingHandler.cs:24-27`; minted at
`services/Diten.Platform.Common/src/Diten.Platform.Common/Observability/CorrelationIdMiddleware.cs:74`), so the premise of the Cause
paragraph holds in code. Not measured: a live Gateway run (CLC-8 is the live row), stored data (whether any claim has a nil root), and
the MOD-0186 pack beyond its §36.

Change log (r1 → r2):

| Place | r1 | r2 | Finding |
|---|---|---|---|
| Front matter `revision`, `status_note` | r1 | r2 named; `status` and `approval_status` unchanged | — |
| §7 contract row | "proposed"; number and base a CT decision | number set; the versions before it and the one PR stated | F-3, F-6 |
| §34 header, Decision | C to be confirmed (O-187-1) | r2 note; C confirmed | — |
| 34.1 CLR-1, CLR-6, CLR-7, CLR-8; new CLR-10 | nil not named; constant removal "in the same change"; `ClaimRootResolution` only "leaves the mutation path" | a nil is never a root; a claim created before DL-2 named; the removal is made once in the shared contract commit; both types deleted | F-1, F-2, F-3, F-7 |
| 34.2 | proposed number; "same commit" as a proposal; K-2 at `:3336-3343`; "appears nowhere in the contract" | number set; P-1…P-4; "One delivery"; K-2 re-measured; K-3 says "no `code:` occurrence"; K-4 adds `:131` and the one nil rule | F-1, F-3, F-6 |
| 34.3, 34.4 | — | the nil refusal named; MOD-0185 DL-2 is the second part; the Returns nil wording recorded | F-1, F-3 |
| 34.5 | CLC-1…CLC-9 | pointers in CLC-2 and CLC-5; CLC-9 at the head of the one PR, S-CLC-9b; new CLC-10…CLC-13 with sabotages | F-1…F-5 |
| 34.6 | middleware and two test files not listed; one constant; "if no other user remains" | `ClaimContextMiddleware.cs`, `ClaimIsolationTests.cs`, `ClaimAtomicityTests.cs` added; both constants; types and theory deleted; central-audit sentence; order | F-1, F-3, F-4, F-5, F-7 |
| 34.7 | O-187-1 and O-187-2 waiting | both closed; no new item | F-3 |
| Slice table DL-2 and its note | r1; CLC-1…CLC-9 | one work package and one PR with MOD-0185 DL-2; CLC-1…CLC-13 | F-3 |

Not changed by r2: §1–§33, 34.8, every other rule and row of §34, the `status` and `approval_status` fields. Earlier texts: before r1 the
LF sha256 was `251512c7e0687dfb4147379a2e938f1f21655d5fe3221d37cd2d2abce5906ec1` (main `85e3b1eec`); r1 is `ef9dec61…e699f`. r2 needs a
narrow re-review (CT-APR-02) before the CT-APR-01 row.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | talep çekirdeği ve ekranı (önceki sürümlerde kabul edildi) | Owned Objects, Entity Fields, Accepted bounded scope binding, Tenant UI scope (UI-REVISION-01) — GoldenReferenceSlim | önceki sürümde | plan kimliği yok | plan satırı yok |
| DL-2 | talep korelasyon kökü servisin (C yolu, r1; r2: MOD-0185 DL-2 ile tek iş paketi ve tek PR) | Correlation root behind the Gateway (r1), Rules, Contract versions needed, Acceptance and sabotage, Owned files (DL-2) | E4 | plan kimliği yok | plan satırı yok |

DL-1 names the work accepted before r1 (isolated core and UI, §31, §32); it is not re-opened. DL-2 (r1, r2) covers CLC-1…CLC-13 and
re-measures the §16 correlation item and the root clause of CU-VS1. It is delivered with MOD-0185 DL-2 as one work package and one PR that
carries the single SHIPMENT-BUNDLE 3.8.0 patch and both `ContractErrorCodes.cs` removals; the DL-2 work package of this module owns the
patch and MOD-0185 DL-2 is its second part (34.2). It starts after MOD-0186 DL-6 and merges only when 3.5.1, 3.6.0 and 3.7.0 are on its
line. Under this pack it changes no Shipment, Returns or Loads source. Until DL-2 ships, every Claims create, transition and replay behind
the Gateway answers 409 (inference from code, §34). Plan columns: the MVP-6 plan (`mvp6-development-plan-v10.3.md`, rows D7 and MOD-0187)
gives no capability id. CT-APR-01 note for r2: "only DL-2; one PR with MOD-0185 DL-2"; evidence level is a proposal.
