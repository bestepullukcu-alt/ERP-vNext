---
id: MOD-0185
name: Routing & Load Planning
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: slim
entity_base: EntityBase
status: ready-for-dev
approval_status: pending
revision: "r3 (2026-12-03) — D-15 (K-043) yük planı durum geçişi ekranı: yeni dilim DL-3 (§32). Sahip kararı docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01.md (Beste, docs/records/decisions/2026-12/ct-owner-decisions-2026-12-03-09.md NN-1…NN-5; devam kararı -11.md PP-3). NN-1: seçenek B — DL-2'den sonra ayrı DL-3, /SupplyChain/Loads listesinde satır eylemi CHANGE_STATUS. NN-2: iptalde ek onay penceresi ve zorunlu not, ekranda ve serviste; servis kuralı yayımlı Loads annex'ine yeni bir iş kısıtı ekler (annex :15, :193), bu yüzden DL-3 kendi SHIPMENT-BUNDLE sürümünü ister — 3.8.0'dan sonraki ilk küçük sürüm, numara ve sınıf CT kararı, ret kodu var olan 400 INVALID_REQUEST, yeni hata kodu yok (§32.4). NN-3: occurredAt geçmiş tarih alır, varsayılan formun açıldığı an; gelecek tarih ve alt sınır yasağı eklenmez (annex loads-semantics-v3.1.0.md:151 ve §22 ile hizalı). NN-4: geçiş yapan rol supplychain.carriers.read ve supplychain.shipments.read alır; yeni anahtar yok. NN-5: DL-3'ü merkez geliştirir. ROOT-UI-01 DL-3'e bağlandı (§29 boşluk 2, §30.1, §30.5 ve §31.3 notları). DL-2 kapsamı, §31.1–§31.9 ve §31.2 (MOD-0187 DL-2 ile tek PR, tek 3.8.0 yaması) değişmez. status ve approval_status değişmez (S-49; gerekçe §32.0). Kimlik ön kontrolü 2026-12-03: OK. r2 (2026-11-30) — closes the independent review docs/records/reviews/MOD-0185/2026-11-30-27ac8bca.md (KOŞULLU; F-1…F-5) of r1 (LF sha256 27ac8bcaa911bacdc6458f0c202ed93a17dfe2c27fe748cad7a108539e4b911c); closure table and change log in §31.9; every finding re-measured on origin/main e51672524. F-1: one combined delivery (CT decision 2026-11-30) — MOD-0185 DL-2 is the second part of the MOD-0187 DL-2 work package and lands in the same PR, which carries the single SHIPMENT-BUNDLE 3.8.0 patch and both ContractErrorCodes.cs removals; the patch owner is the MOD-0187 DL-2 work package; contract order 3.5.1 → 3.6.0 → 3.7.0 → 3.8.0 (§31.2). F-2: a nil X-Correlation-Id is never a root — createLoadPlan refuses it with 400 INVALID_REQUEST (new LR-10, LC-10 with S-LC-10; loads-semantics-v3.1.0.md :115, :178, :209 are bound to one rule in v3.2.0, L-4). F-3: the BL-501 central audit row carries the request's trace, loads_audit the load's root (§31.6, LC-11). F-4: annex v3.1.0 is published (owner decision and CT ACCEPTED, 2026-09-26) although its header and three contract descriptions still read candidate / Publication HELD; v3.2.0 and L-1 correct the wording. F-5: the two Web tests that assert the exact text LR-9 changes are named in §31.6. Also corrected while measuring: L-1 operation attribution, L-2 line numbers, L-4 adds :213, CreateLoadPlanCommand → CreateLoadCommand. O-185-1 and O-185-2 closed (docs/records/decisions/2026-11/ct-owner-decisions-2026-11-27-02.md item 3; CT 2026-11-30). No new owner question. status and approval_status unchanged; r1 is described in §31.8. Identity preflight re-run 2026-11-30: OK."
status_note: "2026-09-18 explicit user Phase1.5, promotion and bounded mock-first DEV approval; effective section28 supersedes historical proposals. Pending-only outbox; no operational rollout. Tenant UI scope (list + create) owner-approved 2026-10-04 (section 30); UI DEV released to R-4b; independent UI VER open. r1 (2026-11-27, §31: correlation root behind the Gateway, option C; slice DL-2) was reviewed KOŞULLU on 2026-11-30; r2 (2026-11-30, §31.9) closes F-1…F-5: ready-for-dev / approval_status pending — needs a narrow re-review (CT-APR-02) of r2 and a CT-APR-01 row before code; that approval covers DL-2 only. DL-2 is the second part of the MOD-0187 DL-2 work package: one PR carries both modules and the single SHIPMENT-BUNDLE 3.8.0 patch (§31.2); it merges only after 3.5.1, 3.6.0 (MOD-0186 DL-6) and 3.7.0 (MOD-0183 DL-5) are on its line. r3 (2026-12-03, §32: D-15 yük planı durum geçişi ekranı, dilim DL-3; Beste NN-1…NN-5): ready-for-dev / approval_status pending — r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı CT-APR-01 satırı (yazan bestepullukcu-alt, onaylayan Ali / GMG-ERP) olmadan DL-3 kodu yazılmaz. DL-3 kodu en erken DL-2 PR'ı (3.8.0) birleştikten ve DL-3'ün sözleşme sürümü (3.8.0'dan sonraki ilk küçük sürüm) CT tarafından numaralanıp yazıldıktan sonra başlar; geliştiren merkezdir."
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
| r3, DL-3: SHIPMENT-BUNDLE'ın 3.8.0'dan sonraki ilk küçük sürümü + Loads annex'inin v3.2.0'dan sonraki sürümü (aday ad `loads-semantics-v3.3.0.md`) — iptal geçişinde zorunlu not (NN-2, §32.4) | Yazılmadı; numara atanmadı (ölçüm 2026-12-03: 3.8.0 üstünde atanmış numara yok). Numara, semver sınıfı ve yama MVP-6 CT işidir; yama 3.8.0 sonucunun üstüne yazılır ve `git apply --check` ile ölçülür | DL-3 birleşmez: DL-2 PR'ı (3.8.0) DL-3'ün birleşeceği hatta değilken ve bu sürümün yaması yazılıp numaralanmadan. 3.8.0 ve §31.2 değişmez; DL-3 o sürüme binmez |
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

## 32. Yük planı durum geçişi ekranı — DL-3 (r3)

> **Revizyon r3 (2026-12-03).** D-15 = K-043 ("Yük planı durum geçişleri için ekran düğmeleri";
> `docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:54`). Sahip kararı:
> `docs/records/decisions/2026-12/mod0185-d15-load-plan-transition-ui-owner-decision-01.md` (Beste, 2026-12-03,
> `ct-owner-decisions-2026-12-03-09.md` NN-1…NN-5; devam: `ct-owner-decisions-2026-12-03-11.md` PP-3). Kod gerçekleri `origin/main`
> `9ecce653c` üzerinde ölçüldü (bu bölümün andığı servis, Web, sözleşme ve annex dosyaları CT çalışma ağacının HEAD'i `ce2e1f983` ile
> bayt bayt aynı: `git diff --stat` boş). **Kod izni değildir:** r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı CT-APR-01 satırı
> (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP) ister. **[Çıkarım]** işaretli cümleler koddan çıkarımdır, canlı ölçüm değildir.

### 32.0 Kararlar ve künye

| Karar | Özü | Bu bölümde |
|---|---|---|
| NN-1 (S-2) | Seçenek B: DL-2'den sonra ayrı DL-3, liste satır eylemi | 32.1, LU-1 |
| NN-2 (S-3) | İptalde ek onay penceresi ve zorunlu not | LU-4 (ekran), LU-5 (servis), 32.4 (sözleşme) |
| NN-3 (S-4) | `occurredAt` geçmiş tarih alır; varsayılan "şimdi"; gelecek / alt sınır paketle hizalanır | LU-3 |
| NN-4 (S-5) | Geçiş yapan rol `supplychain.carriers.read` ve `supplychain.shipments.read` alır; yeni anahtar yok | LU-10 |
| NN-5 (S-7) | DL-3'ü merkez geliştirir | 32.8 |

Kararda açık kalanlar: S-1 (K-043'ün özgün kapsamı), S-6 (bağımsız UI VER), S-8 (onay satırı) — 32.9.

**Künye neden `draft` değil.** `status: ready-for-dev` ve `approval_status: pending` korunur. Gerekçe: (1) S-49 — onay satırı künyesi
`ready-for-dev` olan sürüme yazılır; `draft` künyede `scripts/pack_approval.py` uyarır ve satır kodu yetkilendirmez
(`scripts/pack_approval.py:1511-1512`, `:1541`). (2) Emsaller: MOD-0186 r11/r12 yeni dilim DL-6'yı `ready-for-dev` / `pending` künyesiyle
ekledi; MOD-0187 r2 aynı; MOD-0192 r4b `ready-for-dev` künyeyle "Kod izni yok … CT-APR-02 ve CT-APR-01 bekler" notunu taşır; MOD-0023-FU05
r6d künyesini S-49 için `ready-for-dev`'e çekti (commit `e03d20351`). (3) Bu paket ayrıca DL-2 için bekleyen bir onaya sahiptir
(`execution/approvals/approvals.tsv:121`); `draft` künye o onayı da okunamaz kılar. Kod kapısı künye değil, sürüme bağlı onay satırıdır.

**Onayın kapsamı.** r3'ün CT-APR-01 satırı r3 baytlarına bağlanır; DL-2 metni r2 ile aynıdır, DL-3 yenidir. r2'nin bekleyen satırı
(`approvals.tsv:121`, `02ac2e24…`) r2 baytlarına bağlıdır; ikisinin ilişkisi açık sorudur (32.9 O-185-6).

### 32.1 Kapsam

| Kapsamda | Kapsam dışı |
|---|---|
| `/SupplyChain/Loads` listesinde satır eylemi `CHANGE_STATUS` ("Durumu değiştir"); geçiş offcanvas'ı (hedef, `occurredAt`, not); iptalde onay penceresi | Detay sayfası, by-ID GET, düzenleme, silme, toplu geçiş, geçiş geçmişi ya da not görüntüleme (S-1 açık), yeni durum ya da ok |
| Web adaptöründe geçiş rotası (Gateway 5000 üzerinden) | Gateway (`ocelot.json`), servis `Program.cs`, manifest, izin kataloğu, Auth rol şablonları |
| Servis: iptal geçişinde notun zorunlu olması (`LoadWire.TransitionValid`) ve testler | Durum makinesi (`LoadLifecycle.cs:4-9`), referans okuma kuralları (LIVE-185), atama ve bırakma kuralları |
| Sözleşme: 3.8.0'dan sonraki ilk küçük sürümün yaması, yalnız CT yamasının uygulanmasıyla (32.4) | 3.8.0 yaması ve §31.2; MOD-0183 / MOD-0186 / MOD-0187 dosyaları |

**[Çıkarım]** Bugün Gateway arkasında her `transitionLoad` 409 döner (§31 "Cause"); DL-2 LR-2 karşılaştırmayı kaldırır. DL-3 bu yüzden
DL-2 PR'ı birleşmeden başlamaz; sayfa hiçbir kök bilgisi okumaz ve göndermez (`LoadSummary.lifecycleCorrelationId` kullanılmaz, O-185-3).

### 32.2 Kurallar

| # | Kural |
|---|---|
| LU-1 | **Yüzey.** Var olan sayfa (`_LayoutTenantShell`, GoldenReferenceSlim, DataTables v2, `serverSide: false`; §30.1). Tablonun sonuna bir eylem sütunu eklenir (Golden Reference Slim deseni: `targets: -1`, `className: 'cell-fit all'`, `window.DitenDataTable.renderActions`; `frontend/Diten.Web/wwwroot/assets/js/DevEnablement/GoldenReferenceSlim/index.js:210-223`). Tek eylem "Durumu değiştir"; Completed ve Cancelled satırlarında eylem çizilmez (terminal durum, §8). Eylem, modülün kendi partial'ı `Views/SupplyChain/Loads/_TransitionOffcanvas.cshtml`'deki offcanvas'ı açar (emsal `Views/SupplyChain/Shipments/_TransitionOffcanvas.cshtml`); offcanvas başlığında yükün `loadNumber`'ı LTR ve kaçışlı gösterilir. |
| LU-2 | **Hedefler.** Seçenekler yalnız dondurulmuş oklardan, satırın o anki durumuna göre: Draft→Planned\|Cancelled; Planned→Tendered\|Cancelled; Tendered→Accepted\|Cancelled; Accepted→Dispatched\|Cancelled; Dispatched→Completed (§22 "Frozen transition description"; `LoadLifecycle.cs:4-9`). Etiketler var olan `Status*` anahtarlarından; tel değeri sözleşmenin İngilizce adı. Ekrandaki süzme kolaylıktır, kural değildir: arka uç yetkilidir (422 `INVALID_LOAD_TRANSITION`). |
| LU-3 | **`occurredAt` (NN-3).** `datetime-local` alanı; varsayılan değer **formun açıldığı an** (kullanıcının yerel saati), gönderimde aynı an UTC olarak gider; kullanıcının saat diliminde olmayan bir yerel saat reddedilir (§30.2 `plannedDepartAt` kuralı). Geçmiş tarih girilebilir. **Gelecek tarih ve alt sınır yasağı yoktur — ne serviste ne ekranda:** annex "Geçmiş/gelecek `occurredAt` için yeni business yasağı konmaz" der (`docs/analysis/contracts/loads-semantics-v3.1.0.md:151`) ve §22 "Past/future/time-order restrictions are not in schema" der; yalnız ekranda bir yasak, arka ucun bilmediği bir iş kuralı olurdu (§30.2: arka uç her iş kuralında yetkilidir). Gelecek tarih yasağı istenirse annex değişikliğidir ve DL-3'ün sözleşme sürümüne girer (32.9 O-185-9). Varsayılan bir kez, form açılınca konur; yeniden deneme aynı gövdeyi gönderir (LU-7). Alanın yanında kullanıcının saat dilimi gösterilir (Shipments emsali `occurredAtZone`). |
| LU-4 | **Not ve iptal onayı — ekran (NN-2).** Not alanı her hedefte görünür. Hedef Cancelled ise not **zorunludur**: boş ya da yalnız boşluktan oluşan not gönderimi engeller ve alanda yerelleştirilmiş uyarı çıkar. Hedef Cancelled ve not geçerliyse **ek onay penceresi** açılır: paylaşılan `window.showConfirm` (MOD-0013 `_GlobalConfirmation`; emsal `wwwroot/assets/js/SupplyChain/Claims/index.js:731-736`), metin iptalin geri alınamadığını ve yükün sevkiyat atamalarını bıraktığını söyler (annex `:11`; §28 "released only on Cancelled"). Onay verilmezse istek gönderilmez, form açık kalır, anahtar ve korelasyon değişmez. Diğer hedeflerde ek pencere yoktur (formdaki gönder düğmesi onaydır). Not metni kırpılmadan, yazıldığı gibi gönderilir; uzunluk sınırı yoktur (sözleşmede yok, §22). |
| LU-5 | **Not — servis (NN-2).** `transitionLoad` gövdesinde `targetStatus` = `Cancelled` iken `note` yoksa, `null` ise ya da boşluk dışı en az bir karakter içermiyorsa istek **400 `INVALID_REQUEST`** ile reddedilir. Kural `LoadWire.TransitionValid`'e (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Loads/LoadModels.cs:46`) eklenir; `TransitionLoadValidator` onu zaten çağırır ve doğrulama hatası `ValidationBehavior` ile 400 `INVALID_REQUEST` olur (`Application/Behaviors/ValidationBehavior.cs:11`). Diğer hedeflerde not isteğe bağlı kalır (annex `:137`: yokluk ve `null` eşdeğer, boş dize farklı). Kabul edilen not değiştirilmeden saklanır (`loads_audit.Note`, `Persistence/Features/Loads/LoadRepository.cs:70`) ve parmak izine bugünkü gibi girer (`LoadRequestFingerprint.cs:9`). Yeni hata kodu yok; `ContractErrorCodes` ve `ContractErrorCodeParityTests` değişmez. |
| LU-6 | **Aşama ve tekrar.** LU-5 annex'in 5. aşamasındadır (path → query → content type → JSON/şema; `loads-semantics-v3.1.0.md:68`): kimlik doğrulama, izin, başlık ve kapsam eşitliğinden **sonra**, alım kaydı (6), yük hedefi ve yaşam döngüsü (7) ve referans okumalarından **önce**. Sonuçlar: notsuz bir iptal Completed bir yükte 422 değil 400 alır; başka kiracının ya da silinmiş bir yükün kimliğiyle notsuz iptal de 400 alır (yükün varlığına bakılmadan; varlık sızmaz); notlu istekte 404 `LOAD_NOT_FOUND` kuralı değişmez. Annex `:132` gereği ("Aynı key + invalid payload → 400, receipt karşılaştırmasından önce") DL-3'ten önce notsuz yapılmış bir iptalin aynı anahtarla tekrarı 400 alır, özgün sonucu almaz. Reddedilen istek hiçbir şey yazmaz ve anahtar tüketmez (annex `:137`). |
| LU-7 | **Niyet, anahtar, korelasyon.** Açılan bir geçiş formu bir niyettir (§30.3): `Idempotency-Key` ve `X-Correlation-Id` form açılınca üretilir, kapanana dek korunur; korelasyon çağrının izidir, kök değildir (LR-8). Belirsiz sonuçtan (5xx, ağ hatası) sonra yeniden deneme aynı anahtar ve aynı gövdeyle gider. Gövde değiştirilip aynı anahtarla gönderilirse 409 `IDEMPOTENCY_KEY_REUSED` döner: form durur, girdileri korur, yeni anahtar üretmez; kullanıcı formu kapatıp yeniden açar. 200 `idempotentReplay: true` tamamlandı sayılır, liste yenilenir. `CORRELATION_ROOT_MISMATCH` sayfa haritasında yoktur (DL-2 LR-9). |
| LU-8 | **Web adaptörü.** `SupplyChainLoadsController`'a `[HttpPost("api/{loadId:guid}/transition")]`, `[JsonAdapterEndpoint]`, `[ValidateAntiForgeryToken]` (emsal `SupplyChainClaimsController.cs:135-137`). Sıra: `supplychain.loads.transition` yoksa 403 (Gateway çağrısı yok); JSON içerik türü değilse 415; gövde okunur; `targetStatus` okunamazsa 400 `INVALID_REQUEST`; hedef Planned, Tendered, Accepted ya da Dispatched ise ve kullanıcıda `supplychain.carriers.read` **ve** `supplychain.shipments.read` yoksa 403 (Gateway çağrısı yok; emsal Claims G-SHIPREAD, `SupplyChainClaimsController.cs:153`). Sonra gövde **gönderildiği metinle** (create gibi, `:71-74`) Gateway'e iletilir: `{GatewayUrl}/api/shipment-bundle/loads/{loadId:D}/transition`. Token ve `X-Tenant-Id` / `X-Legal-Entity-Id` yalnız imzalı taleplerden; `Idempotency-Key` ve `X-Correlation-Id` sayfadan; cevap durum kodu ve gövdesi değişmeden döner, `X-Correlation-Id` kopyalanır (var olan `ProxyAsync`). Adaptör notu denetlemez: iş kuralı servistedir (LU-5). Dosya başı açıklaması (`:11-18`) DL-3'ü anlatacak biçimde güncellenir. |
| LU-9 | **İzin ve UAS-001.** `supplychain.loads.read` yoksa yalnız `_AccessDenied` (değişmez, `Index.cshtml:12-16`). `supplychain.loads.transition` yoksa: eylem sütununda düğme çizilmez ve `_TransitionOffcanvas` sunucuda hiç işlenmez (`Index.cshtml`'de `Perms.Has(...)` koşulu, create offcanvas'ı deseni `:34-37`). Sayfaya giden izin JSON'u (`load-permissions`, `:39-41`) `canTransition`, `canReadCarriers`, `canReadShipments` bayraklarını da taşır. Tıklanamayacak düğme gösterilmez (`.antigravity/rules/unauthorized-surface-standard.md` §1). Yeni izin anahtarı yok; `supplychain.loads.transition`'ın anlamı değişmez (`.antigravity/rules/permission-key-standard.md` §2). `transition` fiili rol ekranının etiket ailesinde zaten var (`wwwroot/assets/js/Governance/RoleAssignments/perm-label.js:52`). |
| LU-10 | **Referans okuma izinleri (NN-4, LIVE-185).** Planned, Tendered, Accepted ve Dispatched hedefleri Carrier ve Shipment referanslarını yeniden okur; Completed ve Cancelled okumaz (annex `:9`; `LoadLifecycle.cs:10`). Okuma çağıranın token'ıyla yapılır (`Infrastructure/Features/Loads/LoadReferenceReader.cs:47`) ve üst servisin 401/403'ü 503 `DEPENDENCY_UNAVAILABLE` olur (`:52`; annex `:94`). Bu yüzden geçiş yapan rol `supplychain.loads.read`, `supplychain.loads.transition`, `supplychain.carriers.read` ve `supplychain.shipments.read` tutar. **Rolün bu izinleri nasıl aldığı:** depoda modüle özgü rol şablonu yoktur; varsayılan şablonlar yalnız Admin (kiracıya açık modüllerin bütün izinleri) ve Viewer'dır (yalnız okuma) (`services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs:575-577`) ve kiracı kurulumunda bir kez uygulanır; sonrasında rol içeriğine yönetici karar verir (`services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRoleTemplateOnceTests.cs:20-21`). DL-3 bu yüzden Auth kodu değiştirmez; NN-4 şu üç yerde bağlanır: (a) ekran, iki okuma izninden biri eksikse referans okuyan hedefleri listelemez ve formda bunun nedenini söyleyen yerelleştirilmiş bir not gösterir (Cancelled ve Completed her zaman listelenir; böylece terminal olmayan her satırda en az bir hedef kalır); (b) adaptör aynı durumda 403 döner (LU-8); (c) canlı tur ve süreç testi rol fikstürü dört izni birlikte tutar (LUC-12). Bir modül rol şablonu istenirse Auth değişikliğidir (XMC-001; 32.9 O-185-12). |
| LU-11 | **Kiracı izolasyonu.** Başka kiracının, başka tüzel kişinin ya da silinmiş yükün geçişi 404 `LOAD_NOT_FOUND` (annex `:82`; `LoadRepository.cs:44`); ekran "bulunamadı" der, formu kapatır ve listeyi yeniler; varlık sızdırmaz. Kapsam tarayıcı girdisinden seçilmez (LU-8). |
| LU-12 | **Hata eşlemesi (koda göre, ileti metnine göre değil; annex `:111`).** 400 / 415 → `ErrInvalidRequest`; 403 → `ErrForbidden`; 404 `LOAD_NOT_FOUND` → yeni metin + liste yenileme; 404 `CARRIER_NOT_FOUND` / `SHIPMENT_NOT_FOUND`, 422 `SHIPMENT_NOT_ELIGIBLE` / `SHIPMENT_CARRIER_MISMATCH` / `CARRIER_MODE_UNSUPPORTED`, 409 `SHIPMENT_ALREADY_ASSIGNED` → var olan metinler (`index.js:269-277`); 422 `INVALID_LOAD_TRANSITION` → yeni metin ("satır güncel değil") + liste yenileme; 409 `IDEMPOTENCY_KEY_REUSED` → LU-7; 502 / 503 (`DEPENDENCY_RESPONSE_INVALID`, `REFERENCE_STATE_UNAVAILABLE`, `DEPENDENCY_UNAVAILABLE`, `PERSISTENCE_UNAVAILABLE`) ve 500 → var olan metinler, aynı formdan aynı anahtarla yeniden deneme. Her hata iletisi destek referansını (`error.correlationId` ya da cevap `X-Correlation-Id`) taşır (`index.js:265-266`). |
| LU-13 | **7 dil.** Yeni görünen metinler `LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx` yedisine birlikte, aynı anahtar kümesiyle girer; hardcoded metin yok; durum etiketleri var olan `StatusDraft`…`StatusCancelled`. Öneri anahtar adları (son ad DL-3'te): `Actions`, `ChangeStatus`, `TransitionTitle`, `TargetStatus`, `TargetsHiddenNoReferenceRead`, `OccurredAt`, `OccurredAtHelp`, `Note`, `NoteRequiredForCancel`, `CancelConfirmTitle`, `CancelConfirmText`, `CancelConfirmButton`, `SubmitTransition`, `TransitionSuccess`, `TransitionReplaySuccess`, `ErrLoadNotFound`, `ErrInvalidLoadTransition`. Yeni menü ya da `SharedResource` anahtarı yok. Bir dil eksikse dilim bitmemiştir. |
| LU-14 | **Değişmeyenler.** Gateway (`ocelot.json`; rota var: `/api/shipment-bundle/loads/{loadId}/transition`, `origin/main` `:6640`, `:6648`), servis `Program.cs`, `LoadsController.cs`, `LoadPermissions.cs`, manifest sağlayıcısı ve testleri (M-01…M-08), izin kataloğu, Auth, `_Layout.cshtml`, `SharedResource`, MOD-0183 / MOD-0186 / MOD-0187 dosyaları, 3.8.0 yaması, §31 kuralları. |
| LU-15 | **Liste ekranı dokunma protokolü (BL-440).** DL-3 `Index.cshtml`, `_DataTable.cshtml` ve `index.js`'e dokunduğu için geliştirici `python3 .antigravity/scripts/verify_datatable_page.py . --area SupplyChain --module Loads --api-profile proxy --format gaps` koşturur, sapmaları numaralı listeyle raporlar ve sahibe sorar; sessiz düzeltme ve sessiz atlama yasak. CT ölçümü (2026-12-03, bugünkü sayfa): **35 sapma** — 21'i eksik `_IndexL10n` anahtarı (`Actions` dahil), geri kalanları veri modu bildirimi (`data_mode` künyede yok, `data-dt-data-mode` yok), paylaşılan `_TableSkeleton`, `#skeleton-loader`, sıfırlama taban durumu, Quick View ve toplu işlem kablolaması. Detay, toplu işlem ve silme §30.1 gereği kapsam dışıdır; bunlar "bilinen sapma"dır. `Actions` anahtarı DL-3'ün kendi işidir. `data_mode` kararı 32.9 O-185-11. |

### 32.3 Validation Rules (DL-3 formu)

| Field | Required | Format/Rule | DB-level | Pre-check |
|---|---|---|---|---|
| `targetStatus` | Evet | `LoadStatus` adı; ekranda yalnız LU-2'deki hedefler; arka uç 422 `INVALID_LOAD_TRANSITION` | Yok (durum `loads` belgesinde; atomik geçiş, §28) | Ekran: satır durumu; adaptör: okunabilir hedef ve LU-8 izinleri |
| `occurredAt` | Evet | `date-time`; yerel saat → aynı an UTC; olmayan yerel saat reddedilir; geçmiş ve gelecek kabul (annex `:151`) | Olay zarfında aynı an (annex `:149`) | Ekran: varsayılan form açılış anı |
| `note` | Cancelled'da evet; diğerlerinde hayır | Cancelled: yok / `null` / yalnız boşluk → 400 `INVALID_REQUEST` (LU-5); kırpılmaz, uzunluk sınırı yok | `loads_audit.Note` (`LoadRepository.cs:70`) | Ekran: Cancelled'da zorunlu alan + onay penceresi (LU-4) |

### 32.4 Sözleşme etkisi ve sürüm zinciri

**Neden sözleşme değişir.** Şemada `note` isteğe bağlıdır (`docs/analysis/contracts/shipment-bundle.openapi.yaml:3551-3558`,
`required: [targetStatus, occurredAt]`). Annex, şemanın değişmediğini ve ek koşulların annex'te yazılı iş kuralı olduğunu söyler
("Existing request … schemas remain unchanged. Additional conditions below are business policy, not silent JSON-schema restrictions.",
`loads-semantics-v3.1.0.md:15`) ve yeni iş kısıtının bazı şema-geçerli istekleri reddettiğini, bunun küçük sürüm uyumluluğunu
kanıtlamadığını bağlar (`:192-196`, R185-C04). LU-5 bugün şema-geçerli olan bir isteği (notsuz iptal) reddeder; bu yüzden annex'te
yazılmadan servis kuralı olamaz. Yalnız Web adaptöründe zorlamak sözleşmeyi değiştirmezdi ama Gateway üzerinden API çağıranı bağlamazdı;
NN-2 servis doğrulamasını istediği için bu yol seçilmedi.

**Hata kodu.** 400 `INVALID_REQUEST` (var olan kod; `transitionLoad` 400'ü bugün bildirir: `shipment-bundle.openapi.yaml:1242-1261`;
annex `:79`). Yeni kod (örneğin 422 ile ayrı bir kod) seçilmedi: yeni sabit, parite testi değişikliği ve sayfa haritası ister; ekran isteği
önceden engellediği için kullanıcıya fark yaratmaz. Bu bir CT önerisidir; inceleme teyit eder (32.9 O-185-10 ile birlikte).

**Değişecek yerler (CT yaması; DL-3 yalnız uygular).** Satırlar `origin/main` 3.5.1 dosyasında ölçüldü; 3.6.0, 3.7.0 ve 3.8.0 yamaları
onları kaydırır, CT yamayı yazarken yeniden ölçer.

| # | Yer | Değişiklik |
|---|---|---|
| T-1 | `transitionLoad` açıklaması (`:1099-1101`) ve `x-loads-semantics` (`:1463`; 3.8.0'dan sonra v3.2.0'ı gösterir) | Annex'in yeni sürümüne işaret; açıklamaya bir cümle: hedef `Cancelled` iken `note` zorunludur, yoksa / `null` / yalnız boşluksa 400 `INVALID_REQUEST` |
| T-2 | `transitionLoad` 400 yanıtı (`:1242-1261`) | İsteğe bağlı bir örnek (notsuz iptal); kod değişmez |
| T-3 | Yeni annex dosyası (aday ad `loads-semantics-v3.3.0.md`; v3.1.0 ve v3.2.0 kalır) | v3.2.0'ın üstüne: D185-04 tablosuna bir satır (T, 400 `INVALID_REQUEST`, 5. aşama, alım kaydı aranmaz, yazım yok); `:137`'deki not cümlesi Cancelled istisnasını anar; LU-6'daki tekrar sonucu (DL-3'ten önceki notsuz iptal alımı → 400) yazılır; `:151` (geçmiş/gelecek `occurredAt` yasağı yok) **aynen kalır** |
| T-4 | `TransitionLoadCommand` şeması (`:3551-3558`) | **Değişmez** (annex `:15` deseni: iş kuralı şemaya sessizce yazılmaz) |

**Sürüm zinciri.**

| # | Sürüm | Taşıyan | Durum (ölçüm 2026-12-03) |
|---|---|---|---|
| P-1 | 3.5.1 | MOD-0183 DL-8 | `origin/main` `9ecce653c`'de `info.version` 3.5.1 (`shipment-bundle.openapi.yaml:15`) |
| P-2 | 3.6.0 | MOD-0186 DL-6 | yama izlenir, uygulanmadı |
| P-3 | 3.7.0 | MOD-0183 DL-5 | numara atandı, yama yazılmadı |
| P-4 | 3.8.0 | MOD-0187 DL-2 + bu paketin DL-2'si, tek PR (§31.2) | yazılmadı; **r3 değiştirmez** |
| P-5 | 3.8.0'dan sonraki ilk küçük sürüm | bu paketin DL-3'ü | numara atanmadı: `docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md` yalnız 3.6.0 ve 3.7.0'ı atar; `origin/main` ve CT HEAD'de paket, MVP-6 planı ve 2026-12 kararlarında 3.8.0 üstünde numara geçmiyor. Numarayı CT kararı verir; D-16 (MOD-0183) gibi aynı hatta sözleşme isteyen başka iş varsa sırayı da o karar koyar |

**Semver sınıfı.** R185-C04 (`:192-196`) yeni iş kısıtını küçük sürüm uyumlu saymaz. Ölçüm: depoda `transitionLoad`'ı çağıran üretim
istemcisi yok — Web adaptöründe geçiş rotası yok (`SupplyChainLoadsController.cs:13`); `tests/loads/*.py` ve
`tests/acceptance/real_role_probe.py` iptal göndermiyor; `tests/e2e`'de Loads geçişi yok. Notsuz iptal gönderenler yalnız servis
testleridir (`LoadContractTests.cs:177` `TransitionBody` varsayılanı notsuz; `LoadAtomicityTests.cs:102`, `:105`; `LoadConcurrencyTests.cs:52`,
`:56`, `:70`; `LoadReplayTests.cs:39`; `LoadLifecycleTests.cs:26-29`; `LoadEventCorrelationTests.cs:36`) ve DL-3'te güncellenir (32.6).
**[Çıkarım]** Bu, 3.6.0'daki gerekçeli istisnaya (§31.2: değişiklik hiçbir istemciyi kırmaz, tek istemci aynı dilimde uyar) benzer bir
küçük sürümü savunur; dış tüketici envanteri ölçülmedi. Sınıf CT kararıdır (32.9 O-185-4).

**Sıra ve tek commit.** DL-3 yaması 3.8.0 sonucunun üstüne yazılır; DL-3 PR'ı, DL-2 PR'ı DL-3'ün birleşeceği hatta değilken birleşmez.
Yama, LU-5 servis değişikliğiyle **aynı commit'te** uygulanır (LL-1 deseni: MOD-0183 DL-8, MOD-0186 DL-6). DocsPathGuard'ın YAML hedefi
yeni özete ayrı bir sahip kaydı ve CT commit'iyle yeniden sabitlenir; aradaki tek beklenen kırmızı (`DocsPathGuardTests`) adıyla raporlanır
ve `main`'e çıkmaz (LL-2 deseni). Gateway değişmez.

### 32.5 Kabul ve sabotaj (DL-3)

Servis testleri `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/` (`LoadTestContext`); Web testleri
`frontend/Diten.Web.Tests/`. Her istek yeni bir korelasyon taşır (Gateway gibi; §31.5). Her sabotaj üretim kodunda satırını kırmızıya
çevirir.

| AC | Ölçülebilir kabul | Sabotaj |
|---|---|---|
| LUC-1 | Draft, Planned, Tendered ve Accepted bir yükte `Cancelled` hedefi: `note` yok, `null`, `""`, `"   "` → 400 `INVALID_REQUEST`; `loads`, `loads_receipts`, `loads_audit`, `loads_outbox`, `load_assignments`, `central_audit_outbox` değişmez; Carrier ve Shipment sahtelerine çağrı yok; aynı anahtar notlu gövdeyle → 200 (anahtar tüketilmedi). `note: "  Hasar  "` → 200; `loads_audit.Note` bayt bayt `"  Hasar  "`; atamalar bırakılır | S-LUC-1: LU-5 kuralını kaldırmak satırı kırmızıya çevirir |
| LUC-2 | Planned, Tendered, Accepted, Dispatched ve Completed hedefleri notsuz → 200 (kural yalnız Cancelled) | S-LUC-2: notu her hedefte zorunlu yapmak kırmızıya çevirir |
| LUC-3 | Aşama (LU-6): Completed bir yükte notsuz iptal → 400 (422 değil); başka kiracının ve başka tüzel kişinin yükünün kimliğiyle notsuz iptal → 400, notlu iptal → 404 `LOAD_NOT_FOUND`; izinsiz notsuz iptal → 403 | S-LUC-3: kuralı yaşam döngüsü kontrolünden sonraya taşımak kırmızıya çevirir |
| LUC-4 | Tekrar (LU-6): fikstürle yazılmış, DL-3'ten önceki notsuz bir iptal alımı aynı anahtar ve gövdeyle → 400, yazım yok; notlu iptal tekrarı → 200 `idempotentReplay: true`, ikinci audit / olay / bırakma yok | S-LUC-4: kuralı alım aramasından sonraya taşımak kırmızıya çevirir |
| LUC-5 | `occurredAt` (NN-3): 30 gün önce ve 1 gün sonra → 200; `LoadCancelled` / `LoadPlanned` zarfının `occurredAt`'i gönderilen an | S-LUC-5: geçmiş ya da gelecek yasağı eklemek kırmızıya çevirir |
| LUC-6 | Adaptör (LU-8): geçiş eylemi `[ValidateAntiForgeryToken]` ve `[JsonAdapterEndpoint]` taşır (öznitelik testi; emsal `frontend/Diten.Web.Tests/Controllers/SupplyChainClaimsControllerTests.cs:341`); `text/plain` → 415; izin yok → 403 ve Gateway çağrısı yok; hedef Planned iken `supplychain.carriers.read` ya da `supplychain.shipments.read` eksik → 403 ve Gateway çağrısı yok; hedef Cancelled ya da Completed iken okuma izni gerekmez; gövde bayt bayt iletilir; `X-Tenant-Id` / `X-Legal-Entity-Id` taleplerden (tarayıcı başlığı yok sayılır); `Idempotency-Key` ve `X-Correlation-Id` sayfadan; servis cevabı durum ve gövdesiyle değişmeden döner | S-LUC-6a: okuma izni kontrolünü kaldırmak; S-LUC-6b: kapsamı tarayıcı başlığından almak kırmızıya çevirir |
| LUC-7 | Sayfa davranışı (JS): `canTransition` yoksa eylem sütununda düğme yok; Completed / Cancelled satırda eylem yok; hedef listesi LU-2 ile birebir; okuma bayrağı eksikse referans okuyan hedefler yok ve not görünür; varsayılan `occurredAt` form açılış anı; Cancelled'da boş not gönderilmez; Cancelled'da `showConfirm` çağrılır, reddedilirse istek yok; diğer hedeflerde `showConfirm` yok; form başına tek anahtar ve korelasyon, yeniden denemede aynı; 409 `IDEMPOTENCY_KEY_REUSED`'da form durur; 404 `LOAD_NOT_FOUND` ve 422 `INVALID_LOAD_TRANSITION`'da liste yenilenir; dallanma koda göre | S-LUC-7a: Cancelled'da onayı atlamak; S-LUC-7b: her denemede yeni anahtar üretmek kırmızıya çevirir |
| LUC-8 | UAS-001 (sunucu çizimi): `supplychain.loads.read` yok → yalnız `_AccessDenied`; `supplychain.loads.transition` yok → `offcanvasLoadTransition` (son ad DL-3'te) HTML'de yok; varken var | S-LUC-8: offcanvas'ı izinden bağımsız çizmek kırmızıya çevirir |
| LUC-9 | İzolasyon: iki kiracı × iki tüzel kişi; başka kapsamın ve silinmiş yükün notlu geçişi 404 `LOAD_NOT_FOUND`, gövde ve başlıkta yük bilgisi yok | as §28 A03 |
| LUC-10 | 7 dil: `LoadsIndex` yedi dilde aynı anahtar kümesi; LU-13 anahtarlarının hepsi yedisinde dolu; `_IndexL10n` ve `index.l10n.js` yalnız resx'ten okur | Bir dilden bir anahtarı silmek parite testini kırmızıya çevirir |
| LUC-11 | Sözleşme: CT'nin P-5 yaması bayt bayt uygulandı (servis değişikliğiyle aynı commit); bütün sözleşme örnek testleri yeşil; `ContractErrorCodeParityTests` iki yönde yeşil (yeni kod yok); DocsPathGuard yeniden sabitlemesi ayrı kayıtla | CT yamasından farklı bir bayt kırmızıya çevirir |
| LUC-12 | Canlı (Gateway 5000, E4): rolü `supplychain.loads.read`, `.transition`, `supplychain.carriers.read`, `supplychain.shipments.read` olan kullanıcı sayfadan yük oluşturur, Planned'a geçirir, notla iptal eder; her adımdan sonra sayfa yenilenir ve veritabanı aynı durumu gösterir; `loads_audit` iptal satırında not var; okuma izinleri olmayan kullanıcı Planned hedefini görmez, Cancelled'ı görür | — (E4 kanıtı) |
| LUC-13 | Gerileme: SupplyChain ve Web test derlemeleri filtresiz; manifest M-01…M-08 değişmeden yeşil; §31.5 LC-1…LC-11 yeşil kalır; LU-15 protokol raporu (numaralı sapma listesi ve sahibin cevabı) teslim kaydında | — |

### 32.6 Sahip olunan dosyalar (DL-3)

Önek S, §25'teki gibi. **Servis:** `S.Application/Features/Loads/LoadModels.cs` (yalnız `LoadWire.TransitionValid`). **Servis testleri**
(`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Loads/`): `LoadContractTests.cs` (`TransitionBody` yardımcısı —
Cancelled'da varsayılan not; `LoadTestContext` dışı değişiklik yok), yeni `LoadCancellationNoteTests.cs`; `LoadLifecycleTests.cs`,
`LoadAtomicityTests.cs`, `LoadConcurrencyTests.cs`, `LoadReplayTests.cs`, `LoadEventCorrelationTests.cs` yalnız yardımcı değişikliği
yetmezse. **Web:** `frontend/Diten.Web/Controllers/SupplyChainLoadsController.cs`; `frontend/Diten.Web/Views/SupplyChain/Loads/{Index.cshtml,
_DataTable.cshtml, _IndexL10n.cshtml}` ve yeni `_TransitionOffcanvas.cshtml`; `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Loads/{index.js,
index.l10n.js}`; `frontend/Diten.Web/Resources/Views/SupplyChain/Loads/LoadsIndex.{en,tr,fr,es,zh,ar,ru}.resx`. **Web testleri:**
`frontend/Diten.Web.Tests/{Controllers/SupplyChainLoadsControllerTests.cs, Forms/LoadFormContractTests.cs, JavaScript/LoadIndexBehaviorTests.cs}`
ve gerekirse yeni bir `JavaScript/LoadTransitionBehaviorTests.cs`. **Sözleşme:** P-5 dosyaları yalnız CT yamasının uygulanmasıyla.
**Yazılmaz:** 32.1 "Kapsam dışı" ve LU-14'teki her yol; `gateway/**`; başka bir modülün dosyası (gerekirse önce sorulur, XMC-001).
DL-2 dosyaları DL-3'te değişebilir (aynı dosyalar), ama yalnız DL-2 birleştikten sonra ve §31 kurallarını bozmadan (LUC-13).

### 32.7 Audited Events (AUD-001)

DL-3 yeni yazma komutu eklemez. `TransitionLoadCommand` (işlem `transitionLoad`) bugünkü gibi denetlenir: modül satırı `loads_audit`
(`LoadRepository.cs:70`; iptalde artık her zaman dolu bir `Note`) ve BL-501 merkez satırı `central_audit_outbox` (§31.6). LU-5 ile
reddedilen istek ne modül ne merkez satırı bırakır (LUC-1; §31.5 LC-11 deseni).

### 32.8 Giriş kapıları (DL-3)

- [x] Kimlik ön kontrolü: `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0185 --name "Routing & Load Planning"` → OK (2026-12-03).
- [x] Sahip kararı: NN-1…NN-5 (`ct-owner-decisions-2026-12-03-09.md`), kesin kayıt `mod0185-d15-load-plan-transition-ui-owner-decision-01.md`.
- [ ] r3 bağımsız inceleme (CT-APR-02) ve sürüme bağlı CT-APR-01 satırı (yazan `bestepullukcu-alt`, onaylayan Ali / GMG-ERP).
- [ ] DL-2 PR'ı (MOD-0187 DL-2 + bu paketin DL-2'si, 3.8.0) DL-3'ün birleşeceği hatta.
- [ ] P-5 numarası ve semver sınıfı CT kararıyla; yama yazıldı ve `git apply --check` temiz.
- [ ] LL-4 kod sırası: DL-3, MOD-0187 + MOD-0185 DL-2'den sonra gelir (`ct-owner-decisions-2026-12-03-07.md` LL-4).
- [ ] Geliştiren: merkez (NN-5). Dal ve iş notu CT tarafından ayrıca verilir.

### 32.9 Açık maddeler (r3)

| # | Soru | Kime |
|---|---|---|
| O-185-4 | P-5'in semver sınıfı: gerekçeli istisnayla küçük sürüm mü (32.4 ölçümü), büyük sürüm mü (R185-C04)? | TBD — MVP-6 CT (sözleşme tek yazarı) |
| O-185-5 | P-5 numarası ve aynı hatta sözleşme isteyen başka iş (ör. D-16, MOD-0183) varsa sıra | TBD — MVP-6 CT |
| O-185-6 | r2'nin bekleyen onay satırı (`approvals.tsv:121`): önce r2 mi onaylanır (DL-2 iş paketi r2 baytlarına bağlanır), yoksa r3 satırı DL-2 + DL-3'ü birlikte mi kapsar? | TBD — Ali (GMG-ERP) / Beste |
| O-185-7 | K-043'ün özgün kapsamı yalnız düğmeler mi, geçiş geçmişi ya da not görüntüleme de mi (karar S-1)? Kapsam dışıysa ayrı revizyon | TBD — Beste |
| O-185-8 | Açık "Independent UI VER" (§30.5) DL-3 kabulüyle mi kapanır, ayrı mı (karar S-6)? | TBD — Beste |
| O-185-9 | `occurredAt` için gelecek tarih yasağı istenir mi? İstenirse annex değişikliğidir ve P-5'e girer (LU-3) | TBD — Beste |
| O-185-10 | "Zorunlu not" tanımı: yalnız boşluktan oluşan not geçersiz sayıldı (LU-4, LU-5; CT önerisi) ve ret kodu 400 `INVALID_REQUEST` seçildi (32.4). Teyit ya da değişiklik | TBD — Beste (tanım), inceleme (kod) |
| O-185-11 | Künyede `data_mode` yok (MOD-0186, MOD-0187, MOD-0192 künyelerinde de yok); kural onu ready-for-dev için zorunlu sayar. Liste kiracının sınırsız eklediği bir varlık ama sözleşmede sayfalama yok (`queryLoads` hepsini döner, §30.1 `serverSide: false`). DL-3 veri modelini değiştirmez; karar ayrı | TBD — Beste / CT |
| O-185-12 | NN-4 "rol alır": kiracı yöneticisinin ataması ve fikstür (LU-10) yeterli mi, yoksa modül rol şablonu mu isteniyor (Auth değişikliği, XMC-001)? | TBD — Beste |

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

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | yük planı çekirdeği ve ekranı (önceki sürümlerde kabul edildi) | Owned Objects, Entity Fields, Effective bounded Phase1.5 / ready-for-dev release — 2026-09-18, Tenant UI scope — MVP6-LOADS-UI-SCOPE-PREP-01 (approved 2026-10-04) | önceki sürümde | plan kimliği yok | plan satırı yok |
| DL-2 | yük korelasyon kökü servisin (C yolu, r1; r2: MOD-0187 DL-2 iş paketinin ikinci bölümü, tek PR) | Correlation root behind the Gateway (r1), Rules, Contract versions needed, Acceptance and sabotage, Owned files (DL-2) | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | yük planı durum geçişi ekranı — liste satır eylemi, iptalde onay ve zorunlu not (r3, D-15 / K-043; DL-2'den sonra) | Yük planı durum geçişi ekranı — DL-3 (r3), Kurallar, Validation Rules (DL-3 formu), Sözleşme etkisi ve sürüm zinciri, Kabul ve sabotaj (DL-3), Sahip olunan dosyalar (DL-3), Audited Events (AUD-001), Giriş kapıları (DL-3) | E4 | plan kimliği yok | plan satırı yok |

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
