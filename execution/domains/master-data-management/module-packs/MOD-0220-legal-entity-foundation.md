---
id: MOD-0220
name: Corporate Secretarial / Entity Management
domain: master-data-management
service: Diten.MdmService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: mdm-domain-team
branch: feature/mdm/mod-0220-legal-entity-foundation
started: ""
target: ""
form_field_count: 0
---

# MOD-0220 — Corporate Secretarial / Entity Management (formerly titled: Legal Entity Foundation)

> **Ready-for-dev note:** MOD-0220 is ready-for-dev for the explicitly authorized minimal backend slice only.
> This does not authorize frontend, gateway, full Corporate Secretarial scope, business-country catalog, or
> MOD-0040 implementation.

> **Audit note — lifecycle rollback:** `ready-for-dev` -> `under-review`.
> Reason: minimal backend schema reconciliation before orchestrator implementation. The prior ready-for-dev
> decision remains historical and must be re-approved after schema reconciliation review.

> **Promotion note — schema reconciliation:** `under-review` -> `ready-for-dev`.
> Reason: minimal backend schema reconciliation reviewed and explicitly approved.

> **Canonical-ID note:** `MOD-0220` is reserved by explicit user decision after authoritative planning Excel mapping
> confirmation (`MOD-0220` -> `Corporate Secretarial / Entity Management`). Authoritative Enterprise Blueprint
> repository migration remains pending.

## 1. Module Summary

MOD-0220 is the MDM-owned Corporate Secretarial / Entity Management module. The first delivery slice is Legal
Entity Foundation: a narrow system-of-record foundation for Legal Entity identity and the read-only
`LegalEntityId` lookup / validation contract consumed by downstream modules such as MOD-0040.

## 2. Ownership and Boundaries

**V1 owned scope:**

- Legal Entity master record
- stable `LegalEntityId`
- legal name
- display name
- tenant-scoped only ownership model
- soft-delete / archival semantics
- audit semantics
- `DRAFT` / `ACTIVE` / `ARCHIVED` lifecycle and referenceable state
- minimal validation
- read-only `LegalEntityId` lookup / validation contract for consumers such as MOD-0040

**V1 out of scope:**

- Entity relationships
- Corporate actions
- Filing obligations
- Filing records
- Statutory document links
- Full workflow / evidence engine
- Full approval workflow
- Full Legal Entity UI
- Gateway route implementation
- Business-country catalog ownership
- RegistrationNumber and TaxIdentifier for the minimal lookup slice
- Jurisdiction and related uniqueness rules before Reference Data governance is settled
- Legal Form hardcoded enum
- Territory
- Permission evaluation
- `IDataScopeResolver` algorithm
- MOD-0040 organization structure implementation
- Global/shared Legal Entity ownership
- Mixed ownership model
- Cross-tenant permitted scope
- `IN_REVIEW`, `APPROVED`, `SUSPENDED`, or `INACTIVE` lifecycle states
- Workflow approval engine
- Evidence gate
- Frontend UI
- Gateway route
- Business-country catalog

## 3. Owned Objects

Conceptual baseline for the minimal backend slice:

- Legal Entity master record
- Legal Entity lifecycle/referenceable state
- Legal Entity lookup / validation contract

Concrete entity, collection, repository, command, query, DTO, endpoint, permission, and test details are authored
during minimal backend implementation. No frontend route is authorized by this pack.

## 4. Entity Fields

Field-level schema reconciliation has been reviewed and explicitly approved. The first backend slice locks only
the minimal lookup-safe schema below.

| Field | Rule |
|---|---|
| `LegalEntityId` | Stable canonical entity identifier. Repo-standard `EntityBase` identifier usage must be reviewed before adding any duplicate second identifier. |
| `TenantId` | Set from server-side tenant context. Not accepted from body, DTO, form, or other client payload. |
| `Code` | Required. Unique business code within the current tenant. |
| `LegalName` | Required. |
| `DisplayName` | Optional. |
| `LifecycleStatus` | Required. Enum: `DRAFT`, `ACTIVE`, `ARCHIVED`. Default: `DRAFT`. |
| `IsDeleted` | Technical soft-delete semantics; inherited or explicit according to repo standard. |
| Audit fields | Repo-standard `EntityBase` audit semantics. |

Referenceable rule:

- Only `ACTIVE` records are referenceable.

Registration and jurisdiction boundary:

- `RegistrationNumber` and `TaxIdentifier` are not required for the first minimal lookup slice.
- Jurisdiction and uniqueness rules are not locked until Reference Data governance is settled.

Tenant model:

- V1 is tenant-scoped only.
- `TenantId` is set server-side from tenant context.
- `TenantId` is not accepted from body, DTO, form, or other client payload.
- Legal Entity records may be read and changed only inside the current tenant scope.
- Cross-tenant access must fail closed.
- Global/shared and mixed ownership models are out of scope for v1.

Deferred field groups:

**MDM Reference Data Governance Foundation follow-up**

- `LegalFormId`
- `JurisdictionCountryId`
- `CurrencyId`
- `StatutoryStatusId`
- `EntityKindId`
- `AccountingStandardId`
- `TaxRegimeId`
- `ControlTypeId`

Legal Form is not a hardcoded enum. It comes from a Reference Data Management source. PSS-011 countries lookup is
Platform provisioning/support only and is not the Legal Entity business-country source.

**Entity Relationship follow-up**

- `ParentEntityId`
- `OwnershipPercent`
- `ControlTypeId`
- Subsidiary / Holding / Joint Venture relationship semantics

These relationship semantics must not be embedded directly into the Legal Entity core aggregate.

**Core Profile follow-up**

- `RegistrationNumber`
- `TaxIdentifier`
- VAT/GST Number
- PlaceOfIncorporation
- IncorporationDate
- DissolutionDate
- RegisteredAddress
- CorrespondenceAddress
- OfficialEmail
- OfficialPhone
- Website
- `BaseCurrencyId`
- FiscalYearVariant

**Workflow / Evidence follow-up**

- ApprovalStatus
- ReviewDue
- SourceSystem
- LegacyCode
- EvidenceStatus
- CompletenessScore
- Review & Submit workflow

**Broader Corporate Secretarial follow-up**

- Corporate Actions
- Filing Calendar / Inbox
- Statutory Documents

Organization Role modeling note:

- Prototype Organization Role dropdown mixes different concepts and must not be implemented as one hardcoded enum.
- EntityKind follow-up: Legal Entity, Branch, Representative Office.
- EntityRelationship follow-up: Subsidiary, Holding, Joint Venture, ownership / control semantics.
- Headquarters follow-up: evaluate as address / facility / org-unit concept.

## 5. Repo Scope

This promotion milestone may touch only governance documents:

- `execution/domains/master-data-management/**`
- `execution/registries/module-id-registry.md`
- `execution/portfolio/master-development-plan.md`
- `execution/portfolio/blueprint-master-plan-reconciliation.md`
- minimal boundary synchronization in DCP-001 and MOD-0040 references

Allowed implementation paths for the first backend slice:

- `services/Diten.MdmService/**`
- repo-standard `Diten.MdmService` test paths

The first backend slice is limited to:

- minimal Legal Entity aggregate
- MongoDB persistence
- tenant isolation
- `TenantId` server-side only
- cross-tenant fail-closed behavior
- `IsDeleted` technical soft-delete
- lifecycle: `DRAFT` / `ACTIVE` / `ARCHIVED`
- referenceable: `ACTIVE` only
- read-only `LegalEntityId` lookup / validation contract
- backend tests

This promotion task does not create or edit production implementation files.

Not authorized in the first backend slice:

- frontend UI implementation
- gateway route implementation
- full Corporate Secretarial scope
- business-country catalog
- MOD-0040 implementation

Conditional paths:

- `gateway/**` only through integration-agent and separate approved scope.
- `frontend/**` only through separate approved UI scope.
- MOD-0040 implementation only through its own ready-for-dev gate.

## 6. Protected Paths

- `frontend/**` - protected for the first backend slice.
- `gateway/**` - protected for the first backend slice; route changes require integration-agent and separate
  approved implementation scope.
- `services/Diten.Platform/**` - protected; MOD-0040 implementation has its own gate.
- `services/Diten.AuthService/**` - protected unless later explicit contract integration scope is approved.
- other domain services - not owned by MOD-0220.
- `.antigravity/**` - protected global engineering system.
- archive / frozen paths - reference-only unless explicitly approved.
- `execution/domains/platform-shared-services/**` - protected except explicitly approved minimal DCP/MOD-0040
  reconciliation references.

## 7. Dependencies

- DCP-001 Access Governance, for MOD-0040 consumer boundary.
- MOD-0040 Tenant Organization Foundation, as a future read-only `LegalEntityId` consumer.
- Module ID Registry, where `MOD-0220` is reserved.
- Blueprint / Master Plan Reconciliation, where authoritative Enterprise Blueprint repository migration remains pending.

## 8. Runtime Constraints

- MOD-0220 is ready-for-dev for the explicitly approved minimal backend-only slice after schema reconciliation
  review.
- Runtime persistence is authorized only under `services/Diten.MdmService/**`.
- Frontend, gateway, full Corporate Secretarial scope, business-country catalog, and MOD-0040 implementation are
  not authorized by this pack.
- Future implementation must follow `.antigravity/rules/` standards and the approved MDM domain-config.
- Legal Entity Foundation v1 uses tenant-scoped only ownership.
- `TenantId` must be set server-side from tenant context and must not be accepted from body, DTO, form, or other
  client payload.
- Same-tenant validation only is authorized for v1.
- Future explicitly permitted cross-tenant scope remains a separate governance follow-up.

Lifecycle / referenceable state:

| State | Referenceable |
|---|---|
| `DRAFT` | no |
| `ACTIVE` | yes |
| `ARCHIVED` | no |

`IsDeleted` is technical soft-delete. `ARCHIVED` is a business lifecycle status.

## 9. Layout & Shell Contract

`shell: none`. Legal Entity Foundation is backend/contract-only for the authorized first slice.

- No Razor layout applies.
- No frontend route applies.
- No DataTable verifier applies in this governance step.

## 10. Backend File Convention

No backend files are authored by this governance promotion.

Future implementation must follow the approved module pack, the real MDM service scaffold decision, and the
standard 5-layer CQRS architecture referenced by `.antigravity/rules/erp-architecture.md`.

## 11. Frontend File Contract

No frontend files are authorized by this pack.

Future planning note:

- Future Legal Entity UI is expected to exceed 8 user-editable fields.
- If UI is later approved, the default candidate is `GoldenReferenceCompact`.
- This is a planning note, not an implementation authorization.

## 12. Validation Rules

Concrete validation rules are deferred. V1 validation intent:

- Legal Entity identifiers must be stable and non-duplicated within the approved tenant/business boundary.
- Legal/display names must satisfy approved requiredness and length rules.
- Registration and tax identifiers must satisfy approved minimal format rules.
- Reference validation must fail closed for missing, cross-tenant, inaccessible, or non-referenceable Legal Entities.
- MOD-0040 validation is same-tenant only: `LegalEntityId` exists, `LegalEntity.TenantId` equals the current
  tenant ID, and `LegalEntity.Status == ACTIVE`.

V1 read-only `LegalEntityId` lookup / validation contract:

- Validate `LegalEntityId` exists.
- Validate `LegalEntity.TenantId == current TenantId`.
- Validate `LegalEntity.Status == ACTIVE`.
- Return:
  - `LegalEntityId`
  - legal name
  - display name
  - lifecycle state
  - `referenceable = true`

Cross-tenant permitted scope is out of scope for v1.

## 13. Failure Path to Verify

Future implementation must verify at least:

- Unknown `LegalEntityId` rejected.
- Cross-tenant or unauthorized `LegalEntityId` rejected.
- Archived or non-referenceable Legal Entity rejected for new MOD-0040 references.
- Duplicate legal/registration identity handled according to approved v1 uniqueness rules.

## 14. Authorization Convention

No permission keys are fixed in this promotion.

Permission evaluation remains owned by MOD-0018. MOD-0220 may define CRUD/admin permissions during
`ready-for-dev`, but it does not own authorization evaluation or data-scope algorithms.

## 15. Gateway / API Routing Decision

No gateway route in this governance step.

Future gateway changes require:

- approved / ready-for-dev module pack scope
- production API endpoint decision
- integration-agent ownership for Ocelot route changes

## 16. Acceptance Criteria

These are the §22 DL-1 (WP `MDM-0220-DL1`) acceptance criteria, defined in full in §22.4 under their AC-T labels; each
line below names its AC-T label, and the §22.4 text is the criterion.

- [ ] AC-1 (zorunlu) — AC-T1: `lookup-validation` for an Active entity returns `approvalStatus` equal to the entity's `ApprovalStatus` in upper case, for each of the four values; full text in §22.4
- [ ] AC-2 (zorunlu) — AC-T2: 404 unchanged (missing, soft-deleted, other-tenant, every non-Active `OperationalStatus`, also when `ApprovalStatus = Approved`), Active + `Rejected` still 200, with its sabotage; full text in §22.4
- [ ] AC-3 (zorunlu) — AC-T3: JSON compatibility (six existing properties unchanged, exactly one added `approvalStatus`) and the consumer read-form test with its sabotage; full text in §22.4
- [ ] AC-4 (zorunlu) — AC-T4, MDM WP part only: the AC-T3 consumer read-form test passes, and its sabotage (applied to production code) turns it red, observed, reverted and recorded; the existing MdmService tests pass unchanged; the named existing consumer tests are run with no test file changed and each result is written into the MDM WP evidence as regression smoke, not compatibility evidence — the run and its record are required, but a green or red smoke result neither passes nor fails AC-4; not DL-1 acceptance conditions: the AC-T4 follow-up part (§22.6a), read point 14 (Platform, not run in the MDM WP) and the Treasury O-5 interim-period record; full text in §22.4
- [ ] AC-5 (zorunlu) — AC-T5: code compatibility: `dotnet build` of `Diten.MdmService` succeeds and the re-run construction-site scan shows no construction outside `ToLookupDto`; full text in §22.4
- [ ] AC-6 (zorunlu) — AC-T6: legacy transfer rule (scope decision-02) on a real mongod, including the cross-tenant call, markers and its sabotages; full text in §22.4
- [ ] AC-7 (zorunlu) — AC-T7 (rev 2026-12-02b): no `DRAFT` window through the shipped host — every gated legal-entity path answers 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` until the replica's backfill completes, then serves; Mongo away at start → the host opens, the gated paths answer 503 and `Bl598IndexReadinessTests.cs:254` and `:313` pass unchanged; after Mongo returns the backfill completes and the gated paths serve; with its sabotages; full text in §22.4
- [ ] AC-8 (zorunlu) — AC-T8: audit through the real MediatR pipeline, exactly one forward per transfer and none on a not-applicable call, with its sabotages; full text in §22.4
- [ ] AC-9 (zorunlu) — AC-T9: count script read-only and correct (static AST test, filters, dry-run / verify numbers, exit codes, no secret in output), with its sabotages; full text in §22.4
- [ ] AC-10 (zorunlu) — AC-T10: scope and rollback: the WP diff touches only the §22.3 allowed paths, named files unchanged, MdmService build green; full text in §22.4
- [ ] AC-11 (zorunlu) — AC-T11: one-time transfer per tenant (marker, interrupted run, remedy, re-transfer), with its sabotages; full text in §22.4
- [ ] AC-12 (zorunlu) — AC-T12: create writes `APPROVED` through the real handler and `POST /api/legal-entities`, with its sabotage; full text in §22.4
- [ ] AC-13 (zorunlu) — AC-T13: durable receipt in the same transaction, one per transfer, with its sabotages; full text in §22.4
- [ ] AC-14 (zorunlu) — AC-T14 (rev 2026-12-02b): the backfill never stops the start and retries (5 s doubling, cap 300 s, no attempt limit) with its log lines and counters; the gate in the Development no-maintenance mode opens only on a read-only check; with its sabotages; full text in §22.4

## 16a. Initial readiness conditions (scaffold, historical)

These are the pack's original ready-for-dev readiness conditions from the scaffold era, kept verbatim for history; they
are not acceptance criteria of any slice.

This pack is ready-for-dev when:

1. `MOD-0220` is reserved in the registry as MDM-owned and ready-for-dev after schema reconciliation approval.
2. MDM domain scaffold exists with README, domain-config, and this module pack.
3. Legal Entity is recorded as the MDM system of record.
4. MOD-0040 remains only a read-only `LegalEntityId` contract consumer.
5. PSS-011 countries lookup remains Platform provisioning/support only.
6. No production, frontend, gateway, test, CI, or `.antigravity/**` implementation files are changed.
7. First implementation scope is limited to `services/Diten.MdmService/**` and repo-standard
   `Diten.MdmService` test paths.

## 17. Test Expectations

No tests are authored in this governance reconciliation.

First backend-slice tests should cover lookup validation, tenant boundary behavior, server-side `TenantId`,
cross-tenant fail-closed behavior, soft delete, lifecycle/referenceable state, and fail-closed handling.

## 18. Ready-for-dev Checklist

- [ ] Enterprise Blueprint repository migration completed
    Non-blocking governance follow-up for the minimal backend slice.
- [x] reserved MOD-0220 registry entry reviewed
- [x] MDM domain scaffold reviewed
- [x] OD-MDM-le-contract approved
- [x] MOD-0040 OD-MOD-le-contract reconciled
- [x] service scaffold milestone approved
- [x] tenant ownership model approved: tenant-scoped only
- [x] lifecycle / referenceable states approved: DRAFT / ACTIVE / ARCHIVED; only ACTIVE referenceable
- [x] MDM production-service scaffold strategy approved
- [x] implementation repo scope explicitly authorized before orchestrator development
- [x] OD-MDM-le-contract final reconciliation review completed
- [x] MOD-0040 OD-MOD-le-contract reconciliation completed
- [x] test expectations final review completed
- [x] v1 entity fields schema reconciliation reviewed and explicitly approved
- [x] test expectations approved
- [x] implementation branch strategy approved
- [x] explicit human approval for ready-for-dev promotion granted
- [x] MOD-0220 under-review -> ready-for-dev promotion re-approved after schema reconciliation

## 19. Implementation Notes

**OD-MDM-le-contract:** Resolved. The minimal read-only `LegalEntityId` lookup / validation contract consumed by
MOD-0040 is locked for v1.

Minimal contract candidate:

- Validate `LegalEntityId` exists.
- Validate `LegalEntity.TenantId == current TenantId`.
- Validate `LegalEntity.Status == ACTIVE`.
- Return minimal lookup metadata:
  - `LegalEntityId`
  - legal name
  - display name
  - lifecycle state
  - `referenceable = true`

Cross-tenant permitted scope is out of scope for v1 and remains a future governance follow-up.

Lifecycle:

- `DRAFT` -> not referenceable
- `ACTIVE` -> referenceable
- `ARCHIVED` -> not referenceable

`IsDeleted` is technical soft-delete. `ARCHIVED` is a business lifecycle status.

Country boundary:

- PSS-011 countries lookup is Platform provisioning/support only.
- It is not the MDM business-country source of record.
- MDM business-country reference ownership is a separate governance follow-up.
- Legal Entity Foundation must not silently default business-country ownership to PSS-011.

Service / UI / gateway:

- MOD-0220 is ready-for-dev for the explicitly approved minimal backend-only slice after schema reconciliation
  review.
- Allowed implementation paths are `services/Diten.MdmService/**` and repo-standard `Diten.MdmService` test paths.
- First backend slice is limited to minimal aggregate, MongoDB persistence, tenant isolation, server-side
  `TenantId`, cross-tenant fail-closed behavior, `IsDeleted` technical soft-delete, `DRAFT` / `ACTIVE` /
  `ARCHIVED` lifecycle, `ACTIVE`-only referenceability, read-only `LegalEntityId` lookup / validation contract,
  and backend tests.
- Frontend and gateway remain outside this first implementation slice.
- Future gateway changes require separately approved scope and integration-agent.
- MOD-0040 implementation requires its own ready-for-dev gate.

## 20. Follow-up Items

- Authoritative Enterprise Blueprint repository migration for `MOD-0220`.
- MDM business-country reference ownership module/follow-up.
- `Diten.MdmService` minimal scaffold implementation will be executed by @orchestrator after this
  ready-for-dev promotion and an explicit implementation handoff.
- Legal Entity UI planning, likely `GoldenReferenceCompact` if approved.
- Entity relationships, corporate actions, filing obligations, filing records, statutory document links, and
  workflow/evidence gates.

## 21. FG-A1-OWNER-AMENDMENT-01 v1 — bounded Legal Entity writer hardening (planning only)

**Owner-decision record:** This amendment records the current code truth and freezes a two-step A1 plan. The user
later explicitly approved and completed the bounded A1a 25-field slice as recorded in §21.3; that approval does not
change this pack's frontmatter/status or promote another slice to `ready-for-dev`. A1b remains `BLOCKED` until every
unresolved decision in §21.5 is resolved. Completed MOD-0290/FU03 A0 evidence is unchanged.

Cross-pack authority links:

- MOD-0290 records the Finished Good writer-fence integration boundary and the same planning-only verdict in
  [§21.15.7](MOD-0290-product-item-sku-master.md#21157-fg-a1-owner-amendment-01-v1--legal-entity-owner-decision-link).
- MOD-0290-FU03 records the A0 reuse/non-expansion boundary in
  [§22](MOD-0290-FU03-product-legal-entity-scope-assignment.md#22-fg-a1-owner-amendment-01-v1--a0-reuse-boundary).

### 21.1 Current code truth and ordered scope

**Done / existing:** the current shared `LegalEntityWriteRequest` exposes 30 business fields, and Update maps the
request into an aggregate before the generic `RepositoryBase.ReplaceOneAsync` path. That stale whole-document
replacement can write back `OperationalStatus`/`IsDeleted` and the five owner-governance fields. Existing Suspend,
Archive, Delete, Activate and Create behavior remains the regression baseline; no claim is made that those writers
are already physically fenced.

The exact current writer/side-effect chain is frozen below. Line references describe the current binary source, not
future authorization:

| Writer / side effect | Current code-truth chain | Required state after this amendment |
|---|---|---|
| Create | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:56-61` → `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/CreateLegalEntityHandler.cs:16-40` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs:29-37` | A1-outside expansion writer; regression-only and unchanged. |
| Update | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:64-69` → `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/UpdateLegalEntityHandler.cs:16-52` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs:40-51` | A1a must replace this terminal generic whole-document route with the dedicated editable-field CAS and close the generic Update bypass. |
| Activate | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:72-77` → `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/ActivateLegalEntityHandler.cs:17-38` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs:40-51` | A1-outside expansion/restoration writer; current generic writer is explicitly retained as regression-only, not claimed fenced. |
| Suspend | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:80-85` → `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/SuspendLegalEntityHandler.cs:17-34` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs:40-51` | A1b target; terminal physical write must move behind the approved guarded transaction. |
| Archive | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:88-93` → `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/ArchiveLegalEntityHandler.cs:17-34` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs:40-51` | A1b target; terminal physical write must move behind the approved guarded transaction. |
| Delete | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:96-101` → `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/DeleteLegalEntityHandler.cs:16-21` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs:54-66` | A1b target; terminal physical soft-delete must move behind the approved guarded transaction. |
| Startup migration | `services/Diten.MdmService/src/Diten.MdmService.Persistence/DependencyInjection.cs:38-43` → `services/Diten.MdmService/src/Diten.MdmService.Persistence/Configurations/LegalEntityOperationalStatusMigration.cs:19-38` | A1b blocker; owner disposition is retire/default-disable with completion precondition or separately approved enrollment. |
| Audit forwarding | `services/Diten.MdmService/src/Diten.MdmService.Application/Behaviors/AuditForwardingBehavior.cs:30-57` | Post-handler best-effort forwarding with swallowed failure; it is not the same-transaction immutable outcome required by A1b. |

After A1a, only Update's generic replacement bypass is closed; Create and Activate remain explicit current writers
outside the A1b contraction set. After A1b, Suspend/Archive/Delete must have no reachable generic physical-write
route. The startup migration disposition and durable-outcome decisions still prevent an all-writer-fence claim.

**A1a — first bounded slice, approved and completed:** the explicit edit CAS and field-scoped Mongo update are
evidenced in §21.3. This does not enroll Update in the A1b foreground contraction fence.

**A1b — later bounded slice, blocked:** enroll only `Suspend`, `Archive` and `Delete` in a separate Legal Entity typed
foreground contraction authority. `Activate`, `Create` and A1a Update are non-enrolled and regression-only. A
handler call by itself is not a physical writer fence.

### 21.2 A1a approved owner decision — exact editable CAS

The proposed request/version contract is:

- add nullable `ExpectedVersion` to `LegalEntityWriteRequest` and carry it through browser, API and Update command;
- Create rejects a non-null `ExpectedVersion`;
- Update requires `ExpectedVersion >= 0`;
- missing, foreign-tenant or already-deleted targets return the same non-disclosing `404`;
- a matching visible target with a stale version returns `409` and performs no write;
- `RepositoryBase` remains unchanged;
- add `ILegalEntityRepository.UpdateEditableFieldsAsync(proposed, expectedVersion, ct)` and implement it only in
  `LegalEntityRepository` with filter `TenantId + Id + IsDeleted:false + Version`;
- the physical update uses `$set` for only the approved editable fields plus server-derived
  `CompletenessScore`/`UpdatedAt`, and `$inc` for `Version`.

The exact approved **25-field UI-backed editable set** is:

1. `Code`
2. `LegalName`
3. `DisplayName`
4. `LegalFormCode`
5. `OrganizationRoleCode`
6. `RegistrationNumber`
7. `TaxId`
8. `VatNumber`
9. `PlaceOfIncorporation`
10. `IncorporationDate`
11. `DissolutionDate`
12. `CountryCode`
13. `StatutoryStatus`
14. `ParentLegalEntityId`
15. `OwnershipPercent`
16. `ControlTypeCode`
17. `FiscalYearVariant`
18. `AccountingStandardCode`
19. `TaxRegimeCode`
20. `BaseCurrencyCode`
21. `RegisteredAddressJson`
22. `CorrespondenceAddressJson`
23. `OfficialEmail`
24. `OfficialPhone`
25. `Website`

This 25-only set is the explicitly approved owner decision: it matches the current wizard-backed edit surface while
preventing ordinary edits from owning lifecycle, deletion, identity, provenance or evidence state.
It preserves the five owner-governance fields `ApprovalStatus`, `ReviewDueUtc`, `SourceSystem`, `LegacyCode` and
`EvidenceStatus`; it also preserves `OperationalStatus`, `IsDeleted`, `DeletedAt`, `TenantId`, `Id`, `CreatedAt` and
unknown BSON fields. `CompletenessScore` and `UpdatedAt` are server-derived, not client-owned. The user approved this
exact set; §21.3 records its bounded implementation and evidence.

#### A1a exact runtime allow-list (proposed; closed)

1. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/LegalEntityModels.cs`
2. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/UpdateLegalEntityCommand.cs`
3. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Validators/LegalEntityCommandValidators.cs`
4. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/UpdateLegalEntityHandler.cs`
5. `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/ILegalEntityRepository.cs`
6. `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/LegalEntityRepository.cs`
7. `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs`
8. `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js`

#### A1a exact test allow-list (proposed; closed)

1. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityCommandTests.cs`
2. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/InMemoryLegalEntityRepository.cs`
3. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityUpdateContractTests.cs` (**new, proposed**)
4. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityEditableCasMongoTests.cs` (**new, proposed**)
5. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/LegalEntitiesControllerPermissionTests.cs`
6. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityWriteRequestValidatorTests.cs`
7. `frontend/Diten.Web/tests/legal-entities.test.js` (**new, proposed**)

No file outside these two lists is authorized by A1a. Existing regression suites may be executed read-only but are
not writable scope.

The existing MVC proxy at `frontend/Diten.Web/Controllers/LegalEntitiesController.cs:70-75` already forwards the
Update request body without remodeling it and therefore needs no A1a runtime edit. That file is read-only evidence,
not A1a runtime scope. The proposed frontend contract test must inspect that raw-body preservation together with the
wizard contract; if implementation proves the controller must change, work stops for an explicit allow-list
amendment.

### 21.3 A1a measurable plan — planned assertions, not PASS evidence

The planned focused unit/contract/security count is **13 assertions**:

| # | Planned assertion |
|---|---|
| 1 | Shared request contract exposes nullable `ExpectedVersion`; existing business-field JSON names remain compatible. |
| 2 | `LegalEntityWriteRequestValidatorTests` proves Create rejects non-null `ExpectedVersion` without persistence. |
| 3 | `LegalEntityWriteRequestValidatorTests` proves Update rejects missing `ExpectedVersion`. |
| 4 | `LegalEntityWriteRequestValidatorTests` proves Update rejects negative `ExpectedVersion`. |
| 5 | The frontend test proves detail/edit hydration captures the returned version. |
| 6 | The frontend test proves the same captured version is present in the Update PUT JSON payload. |
| 7 | The frontend test inspects the MVC proxy contract and proves raw request-body preservation to the Gateway route. |
| 8 | API Update permission and route binding remain unchanged. |
| 9 | Update maps missing/foreign/deleted to the same non-disclosing `404`. |
| 10 | A visible stale-version miss maps to `409`, while a matching version succeeds. |
| 11 | Repository contract statically limits `$set` to the exact 25 fields plus server-derived values and `$inc Version`; `RepositoryBase` is untouched. |
| 12 | Owner/lifecycle/identity/deletion/unknown-BSON fields remain preservation contracts. |
| 13 | Existing Activate behavior remains an explicit regression contract. |

The planned real-Mongo count is **8 assertions**:

| # | Planned assertion |
|---|---|
| 1 | Matching-version normal edit updates the exact 25-set, server-derived completeness/time and increments `Version` once. |
| 2 | All five owner-governance fields remain byte-for-byte/equivalent-value preserved. |
| 3 | Operational/deletion/tenant/id/created fields remain preserved. |
| 4 | An injected unknown BSON field survives the edit. |
| 5 | Stale CAS produces zero physical mutation and the application returns `409`. |
| 6 | Two concurrent edits from one version yield exactly one success and one stale conflict. |
| 7 | Missing, foreign and deleted probes are indistinguishable `404` with zero mutation. |
| 8 | Edits captured before Suspend, Archive and Delete cannot revert those outcomes; normal edit and existing Activate behavior still regress GREEN. |

The real-Mongo evidence fixture is fixed to `AuditIntentTemporalMongoFixture` plus
`ProductLegalEntityScopeMongoCollection`, database `diten_mdm_product_scope_itest`, a fresh tenant per test and
tenant-owned cleanup. A localhost fallback is prohibited. `LegalEntityMongoRoundTripTests` may remain a general
regression signal, but its fallback-capable harness is **not A1 evidence** and contributes zero to the counts above.
Existing Create/Update validation, controller permission, lifecycle and Legal Entity tests are regressions reported
separately; overlapping runs are never summed.

#### A1a completed implementation and evidence — 2026-09-13

The user explicitly approved the bounded A1a slice and its exact 25-field decision after the planning record above.
That approval supersedes the earlier A1a-only `proposed`/`no code-start` gate; it does not change frontmatter/status,
approve A1b, or alter any A0/history. The implementation consumed only this exact runtime change set:

1. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/LegalEntityModels.cs`
2. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Validators/LegalEntityCommandValidators.cs`
3. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/UpdateLegalEntityHandler.cs`
4. `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/ILegalEntityRepository.cs`
5. `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/LegalEntityRepository.cs`
6. `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js`

The exact implemented test change set is:

1. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityCommandTests.cs`
2. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/InMemoryLegalEntityRepository.cs`
3. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityWriteRequestValidatorTests.cs`
4. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityUpdateContractTests.cs` (**new**)
5. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityEditableCasMongoTests.cs` (**new**)
6. `frontend/Diten.Web/tests/legal-entities.test.js` (**new**)

The already-compatible `UpdateLegalEntityCommand.cs`, MDM API controller and MVC raw-body proxy required no runtime
change. `LegalEntitiesControllerPermissionTests.cs` remained a read-only regression/evidence input. No other planned
path was consumed.

The RED records under `.testoutput/fg-a1a-legal-entity-editable-cas-01/red/` were separate runs and are not summed:

- .NET focused RED: `34/10/0` (passed/failed/skipped). The exact ten failures were:
  1. `Diten.MdmService.Application.Tests.LegalEntityEditableCasMongoTests.UpdateEditableFieldsAsync_TwoConcurrentEditsFromOneVersionYieldOneSuccessAndOneConflict` — expected one success, observed two;
  2. `Diten.MdmService.Application.Tests.LegalEntityWriteRequestValidatorTests.Update_WithNegativeExpectedVersion_Fails` — `ExpectedVersion` property was absent;
  3. `Diten.MdmService.Application.Tests.LegalEntityUpdateContractTests.LegalEntityRepository_ExposesDedicatedEditableVersionCas` — dedicated repository method was absent;
  4. `Diten.MdmService.Application.Tests.LegalEntityCommandTests.Update_WhenLifecycleChangesAfterRead_ReturnsConflictAndDoesNotResurrect` — stale update incorrectly succeeded;
  5. `Diten.MdmService.Application.Tests.LegalEntityEditableCasMongoTests.UpdateEditableFieldsAsync_StaleCapturedEditCannotResurrectLifecycleInvalidator(invalidatedStatus: Suspended)` — stale update incorrectly succeeded;
  6. `Diten.MdmService.Application.Tests.LegalEntityWriteRequestValidatorTests.Update_WithoutExpectedVersion_Fails` — `ExpectedVersion` property was absent;
  7. `Diten.MdmService.Application.Tests.LegalEntityEditableCasMongoTests.UpdateEditableFieldsAsync_StaleCapturedEditCannotResurrectLifecycleInvalidator(invalidatedStatus: Archived)` — stale update incorrectly succeeded;
  8. `Diten.MdmService.Application.Tests.LegalEntityWriteRequestValidatorTests.Create_WithExpectedVersion_Fails` — `ExpectedVersion` property was absent;
  9. `Diten.MdmService.Application.Tests.LegalEntityUpdateContractTests.LegalEntityWriteRequest_ExposesNullableExpectedVersion` — nullable property contract was absent; and
  10. `Diten.MdmService.Application.Tests.LegalEntityUpdateContractTests.UpdateHandler_UsesDedicatedCasAndDoesNotUseGenericWholeDocumentUpdate` — handler source did not call `UpdateEditableFieldsAsync`.
- Frontend RED: `1/2/0`. The exact failures were
  `MOD-0220 Legal Entity editable-version contract > captures the detail version while hydrating an edit` and
  `MOD-0220 Legal Entity editable-version contract > sends the captured expectedVersion in the update JSON payload`;
  the MVC raw-body pass-through contract already passed.

The bounded correction implemented nullable `ExpectedVersion`, Create/Update validation, browser detail-version
hydration and PUT payload propagation, handler stale-version conflict behavior, and the dedicated tenant/id/
`IsDeleted:false`/version field-scoped CAS. The repository `$set`s only the approved 25 fields plus server-derived
`CompletenessScore`/`UpdatedAt`, `$inc`s `Version`, and preserves governance, lifecycle, deletion, identity,
creation-time and unknown BSON state; generic `RepositoryBase` was not changed.

Corrected focused .NET evidence was `42/0/0`. The first A1a real-Mongo correction run was `7/1/0`: only
`Update_NormalEditUpdatesExactEditableSetAndPreservesAllProtectedStateAndUnknownBson` failed with a test-harness
`FormatException` because the test asked the typed `LegalEntity` serializer to read the deliberately injected raw
`A1aUnknown` BSON field. This was not a business-write failure. The test harness was narrowed to a tenant-scoped raw
BSON filter (`TenantId + _id`), a typed projection excluding the deliberate unknown field, and tenant+id cleanup;
the corrected exact A1a real-Mongo rerun was `8/0/0`.

The final frontend contract run was `3/0/0`, and JavaScript syntax validation for
`frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js` passed. The initial MDM Release build had
`3` existing warnings and `0` errors; the final recorded MDM Release build and final MDM test-project Release build
were each `0` warnings / `0` errors. The frontend Release build had `14` existing warnings and `0` errors.

A0 and adjacent regressions were intentionally executed and reported separately, with overlap never aggregated:
focused A0 `25/0/0`; write-admission Mongo `23/0/0`; activation Mongo `3/0/0`; rollout Mongo `20/0/0`; Finished Good
human-context `17/0/0`; DI `4/0/0`; and non-Mongo manifest/audit `11/0/0`. Mongo evidence used the existing
test-owned dynamic loopback replica set and fixed `diten_mdm_product_scope_itest` database; no
`localhost:27017` fallback was used. No general suite or live acceptance was run.

The post-correction security-agent verdict was `PASS` for this bounded A1a implementation/evidence. Two limitations
remain explicit: parent Legal Entity referenceability is still checked before, rather than atomically inside, the
editable CAS and can race a parent lifecycle change; and the A1b-target Suspend/Archive/Delete paths remain current
generic writers until a separately approved A1b implementation. A1a therefore closes only stale editable Update;
it grants no A1b, all-writer-fence, Production or live-acceptance claim.

**A1a module-pack-author verdict:** `PASS — BOUNDED A1a ONLY`. This verdict records the approved implementation and
evidence above; it does not change the existing A1b planning/blocker contract.

### 21.4 A1b frozen proposal — typed foreground contraction authority

The exact operations and permissions proposed for A1b are:

| Operation | Required outer permission | Required input concepts after owner decision |
|---|---|---|
| Suspend | `mdm.legal-entities.update` | `LegalEntityId` + stable `CommandId` + nonnegative `ExpectedVersion`; final wire/record shape unresolved. |
| Archive | `mdm.legal-entities.update` | `LegalEntityId` + stable `CommandId` + nonnegative `ExpectedVersion`; final wire/record shape unresolved. |
| Delete | `mdm.legal-entities.delete` | `LegalEntityId` + stable `CommandId` + nonnegative `ExpectedVersion`; final wire/record shape unresolved. |

Current producer/transport is bodyless end to end: MDM API endpoints at
`services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs:72-100` construct the
three commands whose records currently contain only `LegalEntityId` at
`services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/SuspendLegalEntityCommand.cs:7`,
`ArchiveLegalEntityCommand.cs:7` and `DeleteLegalEntityCommand.cs:7`; MVC proxies at
`frontend/Diten.Web/Controllers/LegalEntitiesController.cs:78-99` forward bodyless PATCH/DELETE; list actions at
`frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/index.js:139-156` send bodyless requests, and the
details action in `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/details.js:112-121` is bodyless too.
Consequently the exact HTTP shape, version source, idempotency owner and compatibility behavior are not frozen.
The conceptual command shape above is not a final C# record signature and cannot be implemented until §21.5.

The separate Legal Entity authority binds tenant, canonical human subject, Legal Entity id, stable `CommandId`,
nonnegative `ExpectedVersion`, exact operation (`Suspend|Archive|Delete`), required permission, mutation kind and
fingerprint, and proof fingerprint. The provider independently validates exact outer permission plus tenant/actor;
controller authorization is necessary but not sufficient. JWT revocation is a point-in-time invocation boundary:
this proposal does not claim continuous revocation after the authority is issued or invent a new credential flow.

Persistence owns the Mongo session/transaction. In the same transaction it revalidates the active unexpired
token/generation using Mongo server time, performs the qualified rollout-state write, applies the Legal Entity
semantic/version CAS or soft-delete, and persists an immutable exact outcome/readback. Exact committed replay is a
read-only success; payload, actor, operation or fingerprint drift is denied. Rollback or ambiguous outcome must not
release authority until exact persisted resolution. There is no automatic state reset, takeover, extension, blind
unlock, recovery/background grant, new credential/audience, schema/index/collection authority.

MOD-0290-FU03 A0 `ProductLegalEntityScope*` authority types/methods remain named and limited to foreground
`Replace`; A1b does not rename, generalize or expand them. Only the proven low-level server-time expiry predicate,
lease-retention/no-takeover discipline and technical guarded-write patterns may be reused in separately named Legal
Entity types.

The existing FU03 singleton tenant rollout-state writer lease is frozen as an **ordering/serialization dependency
only**. It is never Legal Entity authority and never confers permission. The separately named Legal Entity provider
must issue proof-bound typed authority, and the guarded transaction must independently validate the existing lease
token/generation. No second Legal Entity lease/state/document/collection/index/schema may be created. These existing
paths are read-only/reused dependencies unless a later code-start amendment explicitly authorizes an exact change:

1. `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/IProductLegalEntityScopeRolloutStateRepository.cs`
2. `services/Diten.MdmService/src/Diten.MdmService.Domain/Entities/ProductLegalEntityScopeWriterLease.cs`
3. `services/Diten.MdmService/src/Diten.MdmService.Domain/Entities/ProductLegalEntityScopeRolloutState.cs`
4. `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/ProductLegalEntityScopeRolloutStateRepository.cs`

If A1b requires any interface/model/repository change in this dependency set, the exact file/member change is a
new owner/code-start amendment decision; it is not silently authorized here.

#### A1b verified existing minimum paths (proposed scope; no code-start)

1. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Validators/LegalEntityCommandValidators.cs`
2. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/SuspendLegalEntityHandler.cs`
3. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/ArchiveLegalEntityHandler.cs`
4. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/DeleteLegalEntityHandler.cs`
5. `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/ILegalEntityRepository.cs`
6. `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/LegalEntityRepository.cs`
7. `services/Diten.MdmService/src/Diten.MdmService.Application/DependencyInjection.cs`
8. `services/Diten.MdmService/src/Diten.MdmService.Persistence/DependencyInjection.cs`
9. `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/DependencyInjection.cs`

#### A1b candidate producer/transport paths (unresolved; no code-start)

These paths are not a closed runtime allow-list. They are the verified current producer/transport surface that an
owner-approved request-shape decision may amend:

1. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/LegalEntityModels.cs` (candidate home for an exact request model; a separate model/file requires a further amendment)
2. `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs`
3. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/SuspendLegalEntityCommand.cs`
4. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/ArchiveLegalEntityCommand.cs`
5. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/DeleteLegalEntityCommand.cs`
6. `frontend/Diten.Web/Controllers/LegalEntitiesController.cs`
7. `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/index.js`
8. `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/details.js`
9. `frontend/Diten.Web/tests/legal-entities.test.js` (**new, proposed transport/compatibility evidence**)

The following filenames are **PROPOSED candidates requiring explicit owner approval**. Listing them neither creates
the files nor authorizes their implementation, storage collection, index or schema:

1. `services/Diten.MdmService/src/Diten.MdmService.Domain/ValueObjects/LegalEntityVerifiedWriterAuthority.cs`
2. `services/Diten.MdmService/src/Diten.MdmService.Application/Contracts/Authorization/ILegalEntityWriterAuthorityProvider.cs`
3. `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Security/LegalEntityWriterAuthorityProvider.cs`
4. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/LegalEntityMutationIdentity.cs`
5. `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/LegalEntityWriteFenceCoordinator.cs`
6. `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/ILegalEntityGuardedWriteSession.cs`
7. `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/LegalEntityGuardedWriteSession.cs`
8. `services/Diten.MdmService/src/Diten.MdmService.Domain/ValueObjects/LegalEntityContractionWriteOutcome.cs`
9. `services/Diten.MdmService/src/Diten.MdmService.Domain/Entities/LegalEntityContractionOperation.cs`

The final two candidates describe only the typed immutable result and recommended durable journal concept. Their
physical collection/index/retention model is deliberately unresolved and unauthorized.

#### A1b exact test allow-list (proposed; no code-start)

1. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityCommandTests.cs`
2. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/InMemoryLegalEntityRepository.cs`
3. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityWriterAuthorityTests.cs` (**new, proposed**)
4. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/LegalEntityScopeWriteFenceMongoTests.cs` (**new, proposed**)
5. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/ProductLegalEntityScopeWriteAdmissionContractTests.cs` (exact inventory/direct-bypass checks only)
6. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/Authorization/LegalEntitiesControllerPermissionTests.cs`
7. `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/DependencyInjectionSmokeTests.cs`
8. `frontend/Diten.Web/tests/legal-entities.test.js` (**new, proposed producer/transport compatibility evidence**)

### 21.5 Real blockers and owner decisions

1. **Command producer/transport is undecided.** The owner must freeze an exact PATCH/DELETE HTTP request shape; the
   authoritative `ExpectedVersion` source and refresh behavior; the component that creates one stable `CommandId`
   per human intent and reuses it for transport retries; and compatibility/error behavior for current bodyless
   browser/MVC/API callers. Body JSON versus headers (for example, but not authorizing, `If-Match` and an idempotency
   key), model location and final command record signatures remain choices. No producer/transport file may change
   until one exact end-to-end decision is approved.
2. **Durable exact outcome/audit is missing.** Current `AuditForwardingBehavior` forwards only after the handler and
   treats forwarding failures as best-effort; it cannot prove same-transaction immutable exact outcome or safely
   resolve an ambiguous commit. The recommended decision is a tenant-owned immutable Legal Entity contraction
   operation/receipt journal, but this amendment does not authorize its collection, index, retention, schema or
   audit ordinals. If the owner instead requires central audit, the Legal Entity operation names must be
   collision-checked and [Platform MOD-0021-FU01](../../platform-shared-services/module-packs/MOD-0021-FU01-trusted-durable-source-audit-intent-ingestion.md)
   must receive a separate mapping amendment before code-start.
3. **An automatic writer remains outside the fence.** `LegalEntityOperationalStatusMigration.cs`, invoked from
   `Persistence/DependencyInjection.cs`, is a startup, untenant-qualified Legal Entity writer. The owner must either
   retire/default-disable it with an explicit completion precondition or enroll it through a separately approved
   design. A lazy-compatible substitute or new startup migration must not be silently invented. Until this is
   decided and proven, no all-writer-fence claim is valid.
4. **A1a prerequisite — satisfied, not an A1b approval.** The exact 25-field editable set was explicitly approved and
   the bounded implementation/evidence is recorded in §21.3. A1b still requires its own owner/code-start decision.

Therefore A1b implementation is `BLOCKED`; this document is not a DoR/code-start approval.

### 21.6 A1b measurable plan — planned assertions, not PASS evidence

The planned focused unit/contract/security count remains **9 assertion groups**; each group is counted once even
when one contract test inspects more than one layer:

1. the approved browser/MVC/API wire shape carries the authoritative version and one stable per-intent `CommandId`,
   preserves retry identity and defines bodyless-caller compatibility;
2. the three final command shapes bind `LegalEntityId`, stable `CommandId` and nonnegative `ExpectedVersion`;
3. operation-to-permission mapping is exact and independently enforced by the provider;
4. tenant, canonical human actor, Legal Entity identity, operation and mutation/proof fingerprints are proof-bound,
   and any drift is denied;
5. A0 `ProductLegalEntityScope*` inventory remains Replace-only, the shared lease is ordering-only and direct-bypass
   contracts stay closed;
6. A1a Update, Activate and Create are not enrolled and remain regression-only;
7. stale token/generation and expired authority are denied with lease retention;
8. exact committed replay/readback succeeds without mutation while rollback/ambiguous paths retain authority; and
9. DI resolves only the approved foreground graph, honors the migration disposition and exposes no
   background/recovery authority.

The planned real-Mongo count is **13 assertions**:

1. qualified Suspend commits rollout qualification, version CAS, status mutation and exact outcome atomically;
2. qualified Archive does the same;
3. qualified Delete performs the soft-delete semantic/version CAS and exact outcome atomically;
4. stale token is denied with zero business mutation;
5. wrong generation is denied with zero business mutation;
6. a lease expired by Mongo server time is denied and retained;
7. a forced transaction failure rolls back rollout, Legal Entity and outcome together;
8. an ambiguous commit is resolved only by exact persisted readback and retains authority until resolution;
9. exact committed replay returns the stored result without a duplicate mutation;
10. actor/operation/payload/proof drift after the same `CommandId` is denied;
11. direct repository/handler bypass cannot produce a physical mutation;
12. concurrent contraction contenders produce exactly one committed semantic/version transition; and
13. edits captured before Suspend, Archive or Delete cannot overwrite the committed contraction state.

The A1b real-Mongo harness has the same fixed fixture/database/tenant-cleanup requirements as A1a. Counts are plans,
not observed PASS totals. General suites, live acceptance and overlapping regression runs remain separately reported.

### 21.7 Explicitly out of scope and module-pack-author verdict

Out of scope: any new module ID; frontmatter/status change; RepositoryBase rewrite; A1a fields beyond the proposed
25; A1b enrollment of Update/Create/Activate; A0 type or method renaming; A2/Finished Good/background/recovery
authority; automatic reset/takeover/extension/unlock; new credential or audience; schema/index/collection/migration;
any second Legal Entity lease/state/document; central-audit operation ordinals/mappings without the separate Platform
amendment; gateway changes; live acceptance; and any runtime/test/build/Mongo/Git mutation in this authoring turn.

**module-pack-author verdict:** `A1a PASS; A1b CONDITIONAL / BLOCKED — PLANNING ONLY`. The explicitly approved bounded
A1a implementation/evidence is complete, subject to the stated parent-referenceability limitation. A1b has no
code-start until its producer/transport, durable outcome/audit and startup-migration writer decisions are explicitly
approved. No `ready-for-dev`, all-writer-fence, Production or live-acceptance claim is granted.

## 22. TRM-14 — additive `approvalStatus` on the lookup / validation contract (rev 2026-11-19, re-review and approval pending)

**Status of this amendment:** the earlier version of this pack (sha256 `91248a47…`, §22 with delivery "together with
MOD-0126 DL-1") passed CT-APR-02 as `UYGUN` with 0 open findings
(`docs/records/reviews/MOD-0220/2026-10-25-91248a47.md`) and was approved under CT-APR-01 by `bestepullukcu-alt`
(`execution/approvals/approvals.tsv`, rows for this pack at hash `91248a47…` dated 2026-10-26 and 2026-10-30, note
`whole_pack=TRM-14 — yalnız §22`). **Revision 2026-11-06** changes only the delivery condition and its acceptance
measure; the changed parts are this status paragraph itself, §22.4 AC-T3 and AC-T4, §22.5 Delivery, §22.6a and the
`Teslim dilimleri` section. It follows the MDM domain owner's decision of 2026-11-06 (Ali, MDM Control Tower
chat, option "Ana veri önce, ayrı"; re-applied 2026-11-06 with option "Yeniden uygula";
`docs/records/decisions/2026-11/mdm-mod0220-s22-delivery-owner-decision-01.md`). **Comparing with the approved version:**
the version approved on 2026-10-30 (sha256 `91248a47…`) is found with
`git log --format='%h %ad %s' --date=short origin/main -- execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md`
as the newest commit whose copy of this file hashes to `91248a47…` (`git show <commit>:<path> | shasum -a 256`);
measured 2026-11-06: commit `393baf735` (2026-10-25, on main). The difference is then
`git diff 393baf735 -- execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md`.
This revision changes the pack hash, so the earlier
review and approval do **not** carry over: this version has **no approval** and authorizes no code until it passes a
new CT-APR-02 (independent review) and a new CT-APR-01 approval row bound to its hash. The amendment was authored by
the Treasury Intake Control Tower under owner decisions D9 and D10/2
(`docs/records/decisions/2026-10/treasury-intake-owner-decisions-02.md`; the repository owner, K1, took the MDM domain
owner's decision for this change). **Revision 2026-11-06 is made under the MDM domain owner's own decision** (Ali;
`docs/records/decisions/2026-11/mdm-mod0220-s22-delivery-owner-decision-01.md`), not under D10/2: it replaces D10/2's
sentence "kod MOD-0126 ile birlikte (TRM-14)" (`docs/records/decisions/2026-10/treasury-intake-owner-decisions-02.md`,
D10/2). Open record: this replacement is to be reported to the Treasury Intake Control Tower (not done by this pack).
**Authority basis for "MDM domain owner (Ali)":** `docs/records/decisions/2026-10/treasury-intake-owner-decisions-05.md`
D84/4 and D97/5 name Ali as the person who decides the MOD-0220 §22 hold and re-approval (D84/4: Ali's note
"§22 alanı netleşene kadar ready-for-dev yok", "Ali'ye soruldu"; D97/5: "Ali ayrıca cevaplayacak"); these two entries do
not themselves use the title "MDM owner". The title is written in
`docs/records/decisions/2026-10/treasury-intake-owner-decisions-03.md` D38/4 ("MDM sahibine (Ali)"),
`docs/records/decisions/2026-10/treasury-intake-owner-decisions-05.md` D91/4 ("sahip MDM / Ali") and
`docs/records/decisions/2026-10/treasury-intake-owner-decisions-06.md` D125/3 ("MDM sahibi Ali"). It does **not** change
this pack's frontmatter/status. Contract:
[`docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md`](../../../../docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md)
(LEGAL-ENTITY-LOOKUP 1.1.0, rev 3). Queue: `mdm`, WP `MDM-0220-DL1`; TRM-14 stays a tracking row in Treasury
(`treasury-intake`). The contract draft's header still reads `x-queue: treasury-intake TRM-14`; that file is not changed
by this revision (follow-up, §22.6a Consumer-test follow-ups (owners, not this amendment)). This pack's existing `ready-for-dev` status covers
the earlier slices only and does **not** approve §22; TRM-14 is not closed until §22 is approved, AC-T1…T14 (AC-T14 rev 2026-12-02b) have **passed** (running a test is not passing
it), the MdmService build is green (AC-T5) and every AC-T4 consumer result is bound to that service owner's evidence
(§22.6a).

**Revision 2026-11-19 (legacy approval backfill):** the version approved on 2026-11-09 (sha256 `1b1a0680…`,
`execution/approvals/approvals.tsv:80`, approver `bestepullukcu-alt`, note `whole_pack=MDM-0220-DL1`) is on main at commit
`55937aa10` (measured 2026-11-19: `git show 55937aa10:<this path> | shasum -a 256` → `1b1a0680…`); the difference is
`git diff 55937aa10 -- execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md`. This
revision adds, inside the same WP `MDM-0220-DL1`, a one-time backfill of `ApprovalStatus` for existing legal entities and
a read-only count script, under the owner decisions of 2026-11-19
(`docs/records/decisions/2026-11/mdm-0220-dl1-legacy-backfill-owner-decision-01.md`: Karar 1 "Pakete ekle, aynı işte
(Önerilen)", Karar 2 "Onaylı yaz (Önerilen)" — **replaced** by `docs/records/decisions/2026-11/mdm-0220-dl1-backfill-scope-owner-decision-02.md`
"Mevcut tüm şirketler (Önerilen)": every non-deleted company whose element is absent or explicitly `DRAFT` is transferred,
whatever its operational status; `docs/records/decisions/2026-11/mdm-0220-dl1-platform-reader-owner-decision-01.md`:
"Aynı sürüm + önce ölç (Önerilen)"; `docs/records/decisions/2026-11/mdm-0220-dl1-approval-path-owner-decision-01.md`: Karar 1
"Şimdilik onaylı açılsın (Önerilen)", Karar 2 "Kısa dondurma (Önerilen)", Karar 3 "Kalıcı makbuz (Önerilen)"). Reason (Beste's local measurement, 2026-11-19, as written in the first record): 42 rows
in `mdm_legal_entities` (41 Active, 1 Suspended), none carries the `ApprovalStatus` element; read with the type default
`Draft` (`LegalEntity.cs:50`) every one would answer `DRAFT` after DL-1, and Platform's `MdmLegalEntityShortCodeReader`
would refuse record code, unit and position creation for all of them. Changed parts: this heading and paragraph, the
TRM-14 closure list above (AC-T1…T13), §22.3 (items 2 and 4, the allowed paths), new §22.3.1, §22.4 (AC-T4 read point 14 and the Treasury line,
new AC-T6…AC-T13), §22.5 (acceptance list, D82/2 bullet, release order, open decisions), §22.6a (four rows), §22.6 and
`Teslim dilimleri`. AC-T1…AC-T5 keep their numbers and meaning. The pack hash changes, so the 2026-11-09 approval does
**not** carry over: no §22 code is written until a new CT-APR-02 review and a new CT-APR-01 row bound to this hash
(Karar 1: "bağımsız incelemeden geçer ve Beste yeniden onaylar"). The D84/4 / D97/5 hold text of §22.5 is not changed by
this revision.

**Revision 2026-12-02 (format, plus one new acceptance parameter):** approved base sha256 `0227b308…` (`execution/approvals/approvals.tsv:126`); §16 holds AC-1…AC-13, one per §22.4 AC-T1…T13 (the §22.4 text is the criterion; §16 gains a two-line preamble); the old §16 list moved to §16a verbatim with a one-line intro marking it historical; `Teslim dilimleri` gains the column `gerekli kanıt seviyesi`, DL-1 E4 (new value, SOP §23.1 state-changing backend); no criterion, scope, path or decision changed.

**Revision 2026-12-02b (content):** on top of the 2026-12-02 format revision (sha256 `b827c47a…`, not approved; the last
approved version is `0227b308…` at commit `1d1ba2c28`, the difference is
`git diff 1d1ba2c28 -- execution/domains/master-data-management/module-packs/MOD-0220-legal-entity-foundation.md`). Owner
decision `docs/records/decisions/2026-12/mdm-0220-startup-backfill-owner-decision-04.md` ("Açılsın, yalnız şirket araması
beklesin"): the service opens without Mongo (BL-598 kept), the backfill never stops the start, until it has completed the
Legal Entity surface answers a coded 503 and no Legal Entity answer is given from un-backfilled data, other endpoints are
not affected, a failed backfill retries with logs and counters; Karar 4: this content revision and the format revision go
to Beste's approval as one revision. Measured cause: the DL-1 code (branch `feature/mdm/mdm-0220-dl1-r2` @`a9735d9df`)
awaits `LegalEntityApprovalStatusBackfillRunner.RunAsync` before serving and lets its exception out
(`Program.cs:623-629`), as rev 2026-11-19 §22.3.1 B.1 required; `Bl598IndexReadinessTests.cs:254` and `:313` build a
host with Mongo unreachable and expect it to open and answer a coded 503, so the host start throws `TimeoutException`
and both turn red (`docs/records/audits/2026-11/mdm-0220-dl1/full-suite-1` @44bcf9038), which also breaks AC-T4's
"existing MdmService tests pass unchanged". Changed parts: §16 (AC-7 rewritten, AC-14 added); this paragraph and the
TRM-14 closure list (AC-T1…T14); §22.3 allowed paths (two new files — `Api/Services/LegalEntities/LegalEntityApprovalBackfillGate.cs`,
`Api/Services/LegalEntities/LegalEntityApprovalBackfillGateFilter.cs`; `Api/Controllers/LegalEntitiesController.cs` added
for one attribute; the `Program.cs` and runner entries reworded; the tests entry names the DL-1 test files that change and
the two that do not, `Bl598IndexReadinessTests.cs` and `MdmHttpHost.cs`), the "nothing else" list and the read-only
references; §22.3.1 B (heading, rejected options, B.1 rewritten) and new G (inventory of every Legal Entity path, gate
mechanism, per-replica readiness model, retry 5 s doubling capped at 300 s with no attempt limit, logs and counters,
no-maintenance mode, one-shot commands, several replicas, and what stays unchanged); D first bullet; F (three stop
conditions); §22.4 AC-T7 rewritten, AC-T14 added, wording only in AC-T10, AC-T11 and AC-T13; §22.5 (acceptance list,
D82/2 bullet, release steps 3 (a) and (b) and 6, open decisions O-6…O-8); §22.6a (two rows); §22.6; the `Teslim
dilimleri` paragraph (AC-T14). **Changes to B.2–B.6 forced by the new placement:** B.2 — a failed run (any refusal, an
empty or `null` tenant id) ends the attempt and is retried with the gate closed, instead of stopping the start; B.4 —
`Unavailable` / `Ambiguous` fail the attempt (retried) instead of stopping the start, "on the next start" becomes "on
the next attempt", and the duplicate-key consequence reads "fail every attempt"; B.6 — a failed attempt is treated like
a crash inside one process, and rows of marked tenants that read `DRAFT` are named as outside the gate (clarification).
**Not changed:** B.3 (eligible rule), B.5 (command and handler), C (audit and receipt trace), E (count script), the
one-time-per-tenant rule, markers, receipts, the release order other than steps 3 and 6, the DL-1 row and its E4.
Review fixes (blind review of `161f02ed…`, KOŞULLU, K-1…K-3, D-1, D-3…D-9): no exception object in any gate or store
log call, measured by a test-local logger provider, and the store's `transfer_failed` warning and `:59-60` comment
added to the allowed changes (K-1); a `StartWait` timeout never opens the gate, measured by the new AC-T7 (e) with a
`failCommand` block (K-2); the concurrent-variant case removed from AC-T14 (K-3); the G.1 reasons for rows 5–10
corrected — 7–9 required (lost update), 6 only for Development's ordered mode, 5 and 10 the author's choice for the
owner to confirm (D-1); recovery bounds tied to the gate's last Error line (D-3); the no-maintenance check waits
`StartWait` and counts an unmarked tenant as a failed attempt (D-4); stale text in E, the precedent naming and the
store comment (D-5); the GET-only sabotage probes suspend and create (D-6); meter ownership and no Error after dispose
(D-7); release step 6 uses the Information line and a paused rollout (D-8); a middleware-before-authentication sabotage
(D-9); and an O-6 line. The
pack hash changes; neither the 2026-12-02 format revision nor this revision is approved: the code changes this revision
asks for (§22.3.1 B.1, G and the paths above) are not authorized until a new CT-APR-02 review and a new CT-APR-01 row
bound to this hash.

### 22.1 Why

Treasury (MOD-0126, MOD-0119, MOD-0120, MOD-0124) may move money only for a legal entity that is **Active and
Approved** (D10/1, D14/4). The current contract returns only `lifecycleState` (from `OperationalStatus`) and
`referenceable`; `ApprovalStatus` exists on the entity (`LegalEntity.cs:50@03fb1257c`) but is not exposed. A second
read path or a copy in Treasury would duplicate MDM state; one additive field is the smallest change (D9).

### 22.2 Current code truth (@03fb1257c; MdmService identical to origin/main, last change e87fa5a4)

- Endpoint `GET /api/legal-entities/{id}/lookup-validation`, `[HasPermission("mdm.legal-entities.read")]`
  (`LegalEntitiesController.cs:48-54`).
- Handler returns 404 when the entity is missing or `OperationalStatus != Active`
  (`ValidateLegalEntityReferenceHandler.cs:19-25`); tenant and soft-delete filters in the repository
  (`LegalEntityRepository.cs:22, 41-43`).
- Response `LegalEntityLookupDto(LegalEntityId, Code, LegalName, DisplayName, LifecycleState, Referenceable)`
  (`LegalEntityModels.cs:100-106`), single mapping `ToLookupDto` (`:238-245`), also used by `GET /api/legal-entities/lookup`.
- Drift noted, not fixed here: §4/§12 of this pack still say `LifecycleStatus` / `Status == ACTIVE`; code uses
  `OperationalStatus` (six values) plus a separate `ApprovalStatus` (four values).

### 22.3 Change (additive only)

1. Add `string ApprovalStatus` to `LegalEntityLookupDto` (appended as the last positional member); map it in
   `ToLookupDto` as `e.ApprovalStatus.ToString().ToUpperInvariant()` (`DRAFT` | `SUBMITTED` | `APPROVED` | `REJECTED`).
   The constructor signature changes: measured (@4cf291b94) the only construction site is `ToLookupDto`
   (`LegalEntityModels.cs:238-245`); no other `new LegalEntityLookupDto(` in `services/`, `frontend/` or `tests/`, and the
   type is not shared as a compiled reference outside MdmService.
2. No other change: 404 decision, `Referenceable`, `LifecycleState`, route, permission, gateway, index, schema and
   collection unchanged. `ApprovalStatus` never takes part in the 404 decision or in `Referenceable`. Rev 2026-11-19:
   the only data change is the backfill of §22.3.1, which writes values of the existing `ApprovalStatus` element; no
   element, index or class map is added.
3. The `/lookup` list gains the same field through the shared mapping (no second DTO).
4. **Create writes `APPROVED` (rev 2026-11-19; approval-path decision Karar 1 "Şimdilik onaylı açılsın").** In
   `LegalEntityMappings.Apply` (`LegalEntityModels.cs:150`) the create path sets `ApprovalStatus = Approved` and no longer
   reads `LegalEntityWriteRequest.ApprovalStatus` (`:47`). The request member stays and is **silently ignored** — no 400:
   the wizard never sends it (`frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js:269-302`), and an
   API caller that sends it today gets 201, so a 400 would break the existing create contract for no gain; ignoring it
   also means no undefined number (for example `"7"`, which `Enum.TryParse` accepts today, `:250-253`) can be written.
   No validator change. The Domain default stays `Draft` (`LegalEntity.cs:50`, not changed): an element-absent row is
   handled only by §22.3.1. Until the real approval flow (a separate pack, open decision O-4) exists: after the transfer
   `DRAFT` occurs only in rows an old copy writes during the rollout (§22.3.1 D) and in tests; `SUBMITTED` / `REJECTED`
   only in rows already written so through the service (untouched by the transfer, reported by the count) and in tests.
   The detail and lookup answers show `APPROVED` for every new company.

Allowed paths (rev 2026-11-19; `(new)` = file created by the WP):

- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/LegalEntityModels.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/BackfillLegacyLegalEntityApprovalStatusCommand.cs` (new)
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/BackfillLegacyLegalEntityApprovalStatusHandler.cs` (new)
- `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/ILegalEntityApprovalStatusBackfillStore.cs` (new)
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/LegalEntityApprovalStatusBackfillStore.cs` (new;
  rev 2026-12-02b, two changes only: its `transfer_failed` warning (`:118-121`@a9735d9df, `LogWarning(exception, …)`)
  drops the exception object and keeps only `exception.GetType().Name` as a template argument (G.4); the comment at
  `:59-60` ("the start stops") reads "the attempt fails; the gate stays closed")
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/DependencyInjection.cs` (one scoped registration of the store;
  the store also writes the per-tenant completion marker in the new collection `mdm_maintenance_markers`, §22.3.1 B.4)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalStatusBackfillRunner.cs` (new;
  rev 2026-12-02b: `RunAsync` keeps its behaviour — it still throws on a failed run; only its summary comment changes from
  "the start stops" to "the attempt fails", §22.3.1 B.1–B.2)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalBackfillGate.cs` (yeni, rev
  2026-12-02b; singleton: the replica's readiness flag, the first attempt and the retry loop, the read-only check of the
  no-maintenance mode, its log lines and its meter, §22.3.1 G)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Services/LegalEntities/LegalEntityApprovalBackfillGateFilter.cs` (yeni,
  rev 2026-12-02b; the resource filter that answers 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` while the gate is closed,
  §22.3.1 G)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntitiesController.cs` (rev 2026-12-02b: one
  class-level filter attribute and its `using`; no action, route, permission or body change, §22.3.1 G)
- `services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs` (runner and gate registration and the one start-up call of
  §22.3.1 B.1; rev 2026-12-02b: the call at `Program.cs:623-629`@a9735d9df, which awaited `RunAsync` and let its
  exception stop the start, is replaced by the gate's start call, which never throws)
- `services/Diten.MdmService/tests/**` (new test files; existing test files are not changed — AC-T4, AC-T10. "Existing" means
  present on main before the WP; the WP's own new test files — for example the DL-1 files
  `Api.Tests/LegalEntityApprovalBackfillStartupTests.cs`, `Application.Tests/LegalEntityApprovalBackfillNoMaintenanceModeTests.cs`,
  `Application.Tests/LegalEntityApprovalBackfillOneTimeTests.cs`, `Application.Tests/LegalEntityApprovalBackfillReceiptTests.cs`
  — change with rev 2026-12-02b where their assertion was "the start stops". In particular
  `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/Bl598IndexReadinessTests.cs` and
  `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/MdmHttpHost.cs` are **not** changed)
- `scripts/data-load/mdm_legal_entity_approval_backfill_count.py` (new)
- `scripts/tests/test_mdm_legal_entity_approval_backfill_count.py` (new)
- `tests/architecture/audit-ledger/Diten.MdmService.md` (one `## İzler` row and its measurement note for the receipt
  trace, §22.3.1 C; MDM's own audit list — approval-path decision Karar 3)
- `tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs` (one `Diten.MdmService` entry in
  `AcceptedTrails` — the list that starts at `:101` — for the same trace; nothing else in the file)

Nothing else in MdmService (in particular not `Domain/Entities/LegalEntity.cs`, `Persistence/Configurations/MdmDocumentClassMaps.cs`,
`Persistence/Configurations/LegalEntityOperationalStatusMigration.cs`,
`Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeActivationDebt.cs`; rev 2026-12-02b: not
`Persistence/DependencyInjection.cs` beyond its one store registration, not `Controllers/LegalEntityLookupsController.cs`,
not `Controllers/CustomBaseController.cs`, not `tests/Diten.MdmService.Api.Tests/Bl598IndexReadinessTests.cs`, not
`tests/Diten.MdmService.Api.Tests/MdmHttpHost.cs`); no other ledger file or
architecture test change; no other service (Platform and Auth are outside this scope).

Read-only references (dayanak, rev 2026-11-19 — files §22.3.1 and AC-T6…AC-T13 rely on; **not** changed by the WP; listed
in full so a review package can carry them):

- `services/Diten.MdmService/src/Diten.MdmService.Domain/Entities/LegalEntity.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Domain/Entities/EntityBase.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Domain/Enums/LegalEntityApprovalStatus.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Domain/Enums/LegalEntityOperationalStatus.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Configurations/MdmDocumentClassMaps.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Configurations/LegalEntityOperationalStatusMigration.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/RepositoryBase.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/LegalEntityRepository.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Configuration/ApiStartupExecutionMode.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Audit/PlatformAuditForwarder.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Api/Services/ProductLegalEntityScopes/ProductLegalEntityScopeProofIndexInitializer.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Behaviors/AuditForwardingBehavior.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Contracts/Audit/IPlatformAuditForwarder.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Contracts/Audit/IAuditDetailsProvider.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ItemMaster/Commands/ApplyItemActivationDecisionCommand.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Commands/ActivateLegalEntityCommand.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/CreateLegalEntityHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/ActivateLegalEntityHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/SuspendLegalEntityHandler.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/CommandHandlers/ArchiveLegalEntityHandler.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/ApiStartupExecutionModeTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/MdmTestMongo.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/ProductLegalEntityScopeWriteAdmissionContractTests.cs`
- `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/MdmHttpHost.cs`
- `tests/architecture/audit-ledger/Diten.MdmService.md` (also an allowed path: one row is added)
- `services/Diten.MdmService/src/Diten.MdmService.Persistence/Repositories/MasterDataAtomicWrite.cs`
- `services/Diten.MdmService/src/Diten.MdmService.Domain/Repositories/IBrandRepository.cs` (`BrandWriteOutcome`)
- `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js`
- `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs`
- `services/Diten.Platform/src/Diten.Platform.Application/Features/RecordCodes/Handlers/CommandHandlers/AllocateRecordCodeHandler.cs`
- `scripts/data-load/load_global_products.py`
- `execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md`
- Rev 2026-12-02b (the gate, §22.3.1 G; read at `a9735d9df`, branch `feature/mdm/mdm-0220-dl1-r2`):
  `services/Diten.MdmService/tests/Diten.MdmService.Api.Tests/Bl598IndexReadinessTests.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/CustomBaseController.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/LegalEntityLookupsController.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Authorization/HasPermissionAttribute.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Api/Services/StockBehaviour/ProductStockBehaviourIndexInitializer.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Persistence/DependencyInjection.cs`,
  the four Legal Entity query handlers and the six user command handlers (Create, Update, Activate, Suspend, Archive,
  Delete) under
  `services/Diten.MdmService/src/Diten.MdmService.Application/Features/LegalEntity/Handlers/`,
  `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeCandidateFacade.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/Handlers/CommandHandlers/CreateProductLegalEntityScopePolicyHandler.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/Handlers/CommandHandlers/ReplaceProductLegalEntityScopePolicyHandler.cs`,
  `services/Diten.MdmService/src/Diten.MdmService.Application/Features/ProductLegalEntityScopes/Handlers/QueryHandlers/GetProductLegalEntityScopeCreateOptionsHandler.cs`,
  `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityReferenceValidator.cs`,
  `docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md`,
  `docs/records/decisions/2026-12/mdm-0220-startup-backfill-owner-decision-04.md`

### 22.3.1 Legacy approval backfill and count script

Rev 2026-11-19, owner decisions in the status paragraph of this section. Measured @270260f26; every file cited here is
identical on `origin/main` @6a452cb5f (`git diff --stat HEAD origin/main -- services/Diten.MdmService` lists only
ProductItemSkuMaster manifest files and their tests).

**A. Measured code truth**

- Persisted values (ints, no string-enum convention in MdmService — `EnumRepresentationConvention` is not used):
  `ApprovalStatus` Draft=1, Submitted=2, Approved=3, Rejected=4 (`LegalEntityApprovalStatus.cs:5-10`);
  `OperationalStatus` Draft=1, InReview=2, Approved=3, Active=4, Suspended=5, Archived=6
  (`LegalEntityOperationalStatus.cs:6-13`). A document without the element reads as `Draft` (`LegalEntity.cs:50`).
- Who writes the element today: create inserts the whole entity, value from the request or `Draft`
  (`CreateLegalEntityHandler.cs:37-39`, `LegalEntityModels.cs:150`, `RepositoryBase.cs:29-37`); Activate / Suspend /
  Archive replace the whole document filtered by tenant + id with **no version condition** (`ActivateLegalEntityHandler.cs:34-35`,
  `SuspendLegalEntityHandler.cs:31`, `ArchiveLegalEntityHandler.cs:31` → `RepositoryBase.cs:40-52`), so a row touched by
  them carries the element, usually `1`. The editable update does not write it (`LegalEntityRepository.cs:46-74`). No
  command sets `ApprovalStatus` on an existing entity (the real approval flow is open decision O-4). Consequence: an explicit `1` is the
  create default or a whole-replace echo, never an approval decision (no approval flow ever existed); under the scope
  decision-02 it is transferred like an absent element. Explicit `2` / `4` (or an undefined number) can only come through
  the create request and is left untouched.
- Visibility: the application sees only `TenantId == current && IsDeleted == false` (`RepositoryBase.cs:69-71`); the
  backfill and the script use the same `IsDeleted == false` condition.
- Strict document: `LegalEntity` is strict by design (`MdmDocumentClassMaps.cs:67-68, 73-75`); an unknown element fails the
  read. No marker element may be added; the backfill writes existing elements only.
- Start-up order: `AddPersistence` (`Program.cs:90`) runs `LegalEntityOperationalStatusMigration` synchronously when
  maintenance is on (`Persistence/DependencyInjection.cs:53-61`, `LegalEntityOperationalStatusMigration.cs:19-39`), so
  legacy `LifecycleStatus` rows already carry `OperationalStatus` before the app is built; `builder.Build()`
  (`Program.cs:472`); the one-shot operational commands return at `Program.cs:474-616`; the HTTP pipeline begins at
  `Program.cs:619`; the server listens only at `app.Run()` (`Program.cs:639`). The Development-only mode
  `--serve-api-without-startup-maintenance` turns maintenance off (`ApiStartupExecutionMode.cs:13, 40-48, 64-72`).
- Precedents: (i) synchronous start-up migration before serving — `LegalEntityOperationalStatusMigration` (tenant-free, no
  audit; §21.5 item 3); (ii) hosted-service initializer that never fails the start and may finish after serving began —
  `ProductLegalEntityScopeProofIndexInitializer.cs:7-19`; (iii) audited system-actor command with explicit tenant through
  the pipeline — `ApplyItemActivationDecisionCommand.cs:24-49` (`IAuditTenantProvider`, `IAuditSystemActor`,
  `IAuditFailureRepeatFilter`) → `AuditForwardingBehavior.cs:37-69` → `PlatformAuditForwarder.cs:51-56` (system actor;
  tenant from the command when there is no token).
- Contract test: every `*RecoveryRunner.cs` under MdmService `src` must read the product scope fence
  (`ProductLegalEntityScopeWriteAdmissionContractTests.cs:91-108`); the backfill runner's file name must not end in
  `RecoveryRunner`.

**B. Chosen path — start-up step that never stops the start, behind a readiness gate; one audited command per row
(rev 2026-12-02b)**

Rejected: a read-side mapping ("element absent + Active/Suspended/Archived → APPROVED") with background persistence — the
typed read cannot see "absent" (default `Draft`, `LegalEntity.cs:50`) without changing the Domain entity or the strict
class map (`MdmDocumentClassMaps.cs:67-75`), every whole-document replace (`RepositoryBase.cs:50`) would then persist the
mapped value outside any audit, and §21.5 item 3 forbids a silently invented lazy-compatible substitute. Rejected: a
hosted service — precedent (ii) can serve before it finishes, which is the `DRAFT` window. Rev 2026-12-02b: the `DRAFT`
window is now closed by the gate of G (the legal-entity surface answers 503 until the run completes), not by holding the
start; the driver is still **not** an `IHostedService` registration, because the shipped-host test host removes every
hosted service (`MdmHttpHost.cs:270-274`@a9735d9df) — the gate would never open there and every HTTP test of the Legal
Entity surface would answer 503, while `MdmHttpHost.cs` may not change (§22.3). **Rejected (rev 2026-12-02b): the
synchronous fail-closed step of rev 2026-11-19** — measured: it is the call at `Program.cs:623-629`@a9735d9df (awaits
`RunAsync`, lets its exception out); with Mongo unreachable the host start throws `TimeoutException`, so
`Bl598IndexReadinessTests.cs:254` and `:313` (which build a host with Mongo away and expect it to open and answer a coded
503, BL-598) turn red (MDM-0220-DL1 full suite, `docs/records/audits/2026-11/mdm-0220-dl1/full-suite-1` @44bcf9038), and
the AC-T4 MDM WP part ("existing MdmService tests pass unchanged") cannot hold; owner decision
`docs/records/decisions/2026-12/mdm-0220-startup-backfill-owner-decision-04.md` ("Açılsın, yalnız şirket araması
beklesin"). Chosen: the first attempt at the place of precedent (i) but bounded in time and never thrown; the retry of the
hosted-initializer pattern of precedent (ii) as MdmService has it today — named here by one file,
`Api/Services/StockBehaviour/ProductStockBehaviourIndexInitializer.cs:7-19`@a9735d9df (which follows
`ProductLegalEntityScopeProofIndexInitializer.cs`, the file precedent (ii) cites): never fails the start, waits at most a
bounded time, retries, logs and counts — but **not** its log call, which passes the exception object
(`ProductStockBehaviourIndexInitializer.cs:101-104`, `LogWarning(exception, …)`) and is not to be copied (G.4); the gate
of G in front of the Legal Entity surface; and the audit of precedent (iii).

1. **Where and when.** `Program.cs`, at the place of the rev 2026-11-19 call — after the one-shot command branches and
   before `app.UseSwagger()` (`Program.cs:623-631`@a9735d9df) — on **every** API-serving start (maintenance on or off):
   `await app.Services.GetRequiredService<LegalEntityApprovalBackfillGate>().StartAsync(apiStartupExecutionMode.RunStartupMaintenance, app.Lifetime.ApplicationStopping)`.
   `StartAsync` **never throws** and never stops the start. With maintenance on it begins the first backfill attempt
   (`LegalEntityApprovalStatusBackfillRunner.RunAsync`, unchanged) and waits for it at most `StartWait` = 10 s (the
   precedent's value): an attempt that succeeds within it opens the gate before the port opens (a healthy start has no
   503 window at all); an attempt that fails or is still running when `StartWait` ends lets the start go on with the gate
   closed, and the attempt and its retries continue in the background (G). Any exception of an attempt is caught by the
   gate, logged and counted (G); it is never rethrown. One-shot commands (they return earlier, `Program.cs:479-621`)
   neither run the backfill nor start the gate — they serve no HTTP. The Development no-maintenance mode does not run the
   backfill; its gate opens only on the read-only check of G. It is called on every normal start, but it writes in a
   tenant **only until that tenant's completion marker exists** (B.4, B.6): the transfer is one-time per tenant (review
   F-2), not a rule applied on every start.
2. **Runner** (`Api/Services/LegalEntities/LegalEntityApprovalStatusBackfillRunner.cs`, singleton): asks the store for the
   candidate tenants — every tenant with at least one eligible row (B.3) — and skips each tenant that already has a
   marker. Rows without a usable `TenantId` (review F-15): a row with **no** `TenantId` element is not returned by
   `Distinct` and is never reached (it stays as it is; the application cannot see it either, `RepositoryBase.cs:69-71`);
   an explicit `null` fails the typed `Distinct` with a deserialization exception and the empty Guid is refused by the
   runner with `LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED` — in both cases the run throws (rev 2026-12-02b: the attempt
   fails, the gate stays closed and the attempt is retried at the capped interval of G; since the row does not change by
   itself, the legal-entity surface of every new replica answers 503 until the row is repaired). All three shapes are
   counted first as `bos_kiracili` (exit 4; E and §22.5 step 3), so the release stops before this can happen. For an
   unmarked tenant it lists the eligible row ids (B.3) and per id sends
   `BackfillLegacyLegalEntityApprovalStatusCommand(LegalEntityId, TenantId)` through `IMediator` in its own scope. Success
   → transferred; `LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE` → already done (another replica or a concurrent write);
   any other result → throws `LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED` and writes no marker (rev 2026-12-02b: the gate
   catches it — the attempt fails, nothing stops). After every listed id is
   transferred or not applicable, it writes the tenant's marker (B.4). One log line per tenant: tenant id, transferred
   count, not-applicable count, marker written or already present (no connection data, no company data).
3. **Eligible row — one rule for runner, store and script (scope decision-02, "Mevcut tüm şirketler"):**
   `IsDeleted == false` AND (the `ApprovalStatus` element **does not exist** OR `ApprovalStatus == 1 Draft`), whatever
   the `OperationalStatus` (never-activated drafts included). The absent case is written as `$exists: false` — never only
   `Eq(ApprovalStatus, Draft)`, which renders `{ApprovalStatus: 1}` and misses absent elements (known Diten trap); the
   filter is the `Or` of both. Rows with `2 Submitted`, `4 Rejected` or an undefined number keep their value and are
   reported by the count (`dokunulmayan`, E). There is no approval flow yet (separate pack, O-4); new companies are
   created `APPROVED` (§22.3 item 4).
4. **Store** (`Domain/Repositories/ILegalEntityApprovalStatusBackfillStore.cs`,
   `Persistence/Repositories/LegalEntityApprovalStatusBackfillStore.cs`, scoped): the typed collection
   `IMongoCollection<LegalEntity>` on `mdm_legal_entities` (so Guid, enum and `DateTimeOffset` representations are the
   repository's own, `Persistence/DependencyInjection.cs:38-45`) with an explicit tenant (no `ITenantContext` exists at
   start-up). Members on `mdm_legal_entities`: candidate tenants (`Distinct(TenantId, eligible filter)`); eligible ids of
   one tenant (`TenantId == t` + eligible filter, id projection only); and the write member
   `TransferAsync(t, id)` — the receipt trace's writer (C). `TransferAsync` runs through `MasterDataAtomicWrite.RunAsync`
   (`MasterDataAtomicWrite.cs:39-99`, the same `BrandProductStoreOptions` instance, `Program.cs:467-470`) and in **one
   Mongo transaction** does: the conditional write
   `FindOneAndUpdate(TenantId == t AND Id == id AND eligible filter; Set ApprovalStatus = Approved, Set UpdatedAt = now,
   Inc Version 1; ReturnDocument.Before, projection Version + ApprovalStatus + OperationalStatus)`; no document → outcome
   `Stale` (transaction aborted, no receipt → handler 409 not applicable); a document → insert the receipt (below) with
   the returned before-values → `Written`. A receipt insert failure aborts the transaction, so the row is not written either
   (approval-path decision Karar 3: "makbuz yazılamazsa satır da yazılmaz"). `Unavailable` (no transaction support outside
   Development, or transient errors exhausted) and `Ambiguous` (commit result unknown) → the handler fails with
   `LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED` → the runner throws (rev 2026-12-02b: the attempt fails and is retried, G; it
   no longer stops the start); on the next attempt (rev 2026-11-19: "start") an `Ambiguous` row that did
   commit is no longer eligible (not applicable) and already has its receipt. Development's ordered mode on a standalone
   mongod (`MasterDataAtomicWrite.cs:57-66`) reads the row, writes the receipt **first**, then the row with the read
   `Version` added to the filter: a receipt is never missing; an orphan receipt (row not modified) is possible only there.
   The server re-evaluates the row filter atomically, so two replicas cannot both transfer one row: of two concurrent
   transactions only one matches the eligible filter (the other gets no document, or a write conflict whose retry then
   gets no document), and only that winner inserts a receipt.
   **Receipt** — new collection `mdm_legal_entity_approval_backfill_receipts`, untyped `BsonDocument` outside the strict
   Legal Entity document (no class map, no index beyond `_id`), insert only, never updated or deleted:
   `{ _id: t + ":" + id + ":" + r (Guid "D" forms; r = a new Guid per transfer), TenantId, LegalEntityId (binary subtype 4,
   Standard), BeforeVersion, BeforeApprovalStatus: null
   (element absent) or 1, BeforeApprovalStatusName: "ABSENT" (the owner's "yok") or "DRAFT", AfterApprovalStatus: 3, AfterApprovalStatusName: "APPROVED", OperationalStatus (at transfer),
   OccurredAtUtc, ActorType: "system", Reason: "LEGACY_RECORD_BACKFILL", Source: "MDM-0220-DL1" }`.
   **One receipt per transfer, not per row (review F-17).** A row can be transferred more than once: after an old copy
   puts `1` back and the remedy of §22.5 step 8 deletes the marker, the row is transferred again. A fixed `t:id` key
   would then hit the first receipt's `_id`; the duplicate key aborts the transaction (`MasterDataAtomicWrite.cs:93-97`),
   the handler fails and the runner would fail every attempt (rev 2026-11-19: "stop every start"). So the key carries a
   new Guid per transfer; "one transfer,
   one receipt" comes from the single winner above, not from the key. A key built from `BeforeVersion` was not chosen: a
   restored backup can bring an older `Version` back and collide with an earlier receipt in the same way; `BeforeVersion`
   is kept as a field. Measured by AC-T11 (re-transfer) and AC-T13 (two runners: exactly one receipt per transfer).
   On the Legal Entity row no other element is written (`Code` included — the MOD-0220-FU01 N-10 rule "a writer never writes
   the code" holds). Members on the **new collection `mdm_maintenance_markers`** (outside the strict Legal Entity document,
   untyped `BsonDocument`, so no class map and no index is added): marker exists for tenant `t`; insert marker
   `{ _id: "mdm-0220-dl1-legacy-approval-backfill:" + t (Guid "D" form), Key: "mdm-0220-dl1-legacy-approval-backfill",
   TenantId: t (binary subtype 4, Standard), CompletedAtUtc, TransferredCount }`. The `_id` is unique by itself; a
   duplicate-key error means another replica marked the tenant first and counts as marked. The code never updates or
   deletes a marker; only the manual remedy of §22.5 step 8 (owner decision) deletes one.
5. **Command and handler** (`Application/Features/LegalEntity/Commands/BackfillLegacyLegalEntityApprovalStatusCommand.cs`,
   `Application/Features/LegalEntity/Handlers/CommandHandlers/BackfillLegacyLegalEntityApprovalStatusHandler.cs`):
   `sealed record BackfillLegacyLegalEntityApprovalStatusCommand(Guid LegalEntityId, Guid TenantId) : IRequest<Response<NoContent>>,
   IAuditableCommand, IAuditMetadataProvider, IAuditDetailsProvider, IAuditTenantProvider, IAuditSystemActor, IAuditFailureRepeatFilter`.
   `LegalEntityId` is the first Guid member, so the forwarded `EntityId` is the legal entity (`AuditForwardingBehavior.cs:83-101`).
   Metadata: `MasterData`, `Update`, `EntityType "LegalEntity"`, `SourceModule "legal-entity"` (as `ActivateLegalEntityCommand.cs:10-12`).
   Handler: an empty Guid → 400 `LEGAL_ENTITY_APPROVAL_BACKFILL_INVALID`; `TransferAsync` → `Unavailable` / `Ambiguous`
   → 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED`; `Written` →
   `AuditDetails.Change("approvalStatus", null | "DRAFT", "APPROVED")`, `AuditDetails.Set("reason", "LEGACY_RECORD_BACKFILL")` (the
   owner's "eski kayıt aktarımı" note as a code — a sentence is never forwarded, `AuditForwardingBehavior.cs:47-52`), 204;
   `Stale` → 409 `LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE`. `ShouldAuditFailure` is false only for
   `LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE` (a replica that lost the race records nothing); other refusals are
   forwarded as failed. No controller action, no HTTP route, no permission, no validator file (system command, no user
   input).
6. **One-time per tenant (review F-2; scope decision-02).** After its first complete run a tenant has no eligible row
   left, and no current path makes one: new code creates `APPROVED` (§22.3 item 4); MOD-0220-FU01 (approved,
   `execution/approvals/approvals.tsv:103`) Ö-6 turns Activate / Suspend / Archive into a targeted write of
   `OperationalStatus`, `UpdatedAt` and `Version + 1` (`MOD-0220-FU01-legal-entity-short-code-lock.md:117`), and today's
   whole replace (`RepositoryBase.cs:40-52`) writes back the value it read (`3`). A post-marker explicit `DRAFT` (or an
   absent element) can therefore come only from an **old (pre-DL-1) copy** — its create writes `Draft`, and a whole
   replace that read the row before the transfer and writes after it puts `1` back over `3` — or from a restored backup.
   The marker keeps the transfer one-time: such a row is **not** approved silently on a later start; it reads `DRAFT` and
   the count reports it (`kalan_draft`, E; §22.5 step 7 stops the release). In a tenant that had no eligible row at the
   first run there is no marker; an eligible row that an old copy creates there is transferred on the next start, which is
   the same result as a new company (§22.3 item 4). The behaviour does not depend on whether FU01 or DL-1 merges first. A
   crash before the marker leaves the tenant unmarked; the next start finishes it (per-row writes are conditional), then
   marks it. Rev 2026-12-02b: a failed attempt is the same case inside one process — the next attempt (G) lists the
   candidate tenants again, skips the marked ones and finishes the rest; "next start" above means a new process only
   where it speaks of a row made **after** this replica's run completed (after completion the replica runs no further
   attempt). Rows of a **marked** tenant that read `DRAFT` (B.6: old copy, restored backup) are outside the gate: the
   transfer there is done, they are served as `DRAFT` and reported by the count (`kalan_draft`), unchanged.

**C. Audit (rev 2026-11-19, approval-path decision Karar 3 "Kalıcı makbuz").** Primary record: path c, a new trace
`mdm-sirket-onay-aktarim-makbuzu` — `yazıcı`, token `ILegalEntityApprovalStatusBackfillStore.TransferAsync` (the handler
calls it, as `mdm-kisaltma-gecmisi` does with `IProductAbbreviationHistoryRepository.AppendIfAbsentAsync`,
`tests/architecture/audit-ledger/Diten.MdmService.md:13`). The receipt (B.4) is written in the same transaction as the
row, so a transferred row without its receipt cannot exist outside Development's ordered mode. The trace is declared in
the ledger (`## İzler` row + measurement note) and granted in `AuditTrailStandardTests.AcceptedTrails` (both allowed
paths, §22.3). Secondary record: path b, `mdm-merkezi-iletim` (`Diten.MdmService.md:12`) — the command carries the markers
and forwards to Platform: actor system, tenant = the row's tenant, entity = the legal entity id, before
`approvalStatus: null`, after `approvalStatus: APPROVED`, metadata `reason: LEGACY_RECORD_BACKFILL`; it stays best-effort
(`AuditForwardingBehavior.cs:71-75`, `PlatformAuditForwarder.cs:45-48`) and is only the central view. Platform is not
touched. Tertiary: the runner's per-tenant log line and the count script (`aktarilan_makbuz`, E).

| command | event | path |
|---|---|---|
| `BackfillLegacyLegalEntityApprovalStatusCommand` | receipt in `mdm_legal_entity_approval_backfill_receipts` (`Reason LEGACY_RECORD_BACKFILL`, actor system), same transaction as the row | c (`mdm-sirket-onay-aktarim-makbuzu`) |
| `BackfillLegacyLegalEntityApprovalStatusCommand` | `LegalEntity` `Update`, `reason = LEGACY_RECORD_BACKFILL`, actor system, forwarded to Platform | b (`mdm-merkezi-iletim`), best-effort |

**D. Rolling deployment and rollback (measured)**

- Old replicas (pre-DL-1) do not return `approvalStatus`, and Platform's reader treats absence as before
  (`MdmLegalEntityShortCodeReader.cs:124-137`). New replicas answer the Legal Entity surface only after their backfill
  (rev 2026-12-02b: gate of G — before it they answer 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` there and serve every
  other endpoint), so no replica answers `DRAFT` for an eligible row. A request routed to a new replica whose gate is
  still closed gets the 503; Platform's reader maps it to unavailable (`MdmLegalEntityShortCodeReader.cs:61-70`), not to
  not-eligible (§22.5 step 6 keeps old copies until every new replica's gate is open).
- Residual window, named and not closed by code: an old replica's Activate / Suspend / Archive replaces the whole
  document without a version condition (`RepositoryBase.cs:40-52`). Before the transfer it writes `1` (still eligible, so
  it is transferred); if it read the row before the transfer and writes after it, it puts `1` back over `3` in a marked
  tenant. An old replica's create also writes `Draft` (new replicas write `APPROVED`, §22.3 item 4). Either way a row
  reads `DRAFT` after the transfer (`kalan_draft`, E). Closed operationally, code unchanged (approval-path decision Karar 2 "Kısa dondurma"): from
  the pre-release count until every old copy is closed, no company is created, activated, suspended or archived (§22.5
  release order, step 5); the `--verify` count afterwards detects any breach (step 7).
- Rollback: the backfill is **not** reversed. The pre-DL-1 binary already maps `ApprovalStatus` (`LegalEntity.cs:50` on
  main @55937aa10), so a backfilled document reads through the strict map — the element is known, not ignored and not a
  read failure; the old lookup DTO omits the field and Platform falls back to its pre-check; a whole-document replace by
  the old binary keeps `3`. Measured by AC-T6 (typed read) and AC-T10.
- The backfill is a second automatic Legal Entity writer outside the A1b fence (beside `LegalEntityOperationalStatusMigration`,
  §21.5 item 3). It is not silently invented: owner decision 2026-11-19. A1b stays `BLOCKED`; any all-writer-fence claim
  must list it.

**E. Count script (read-only; format by tower decision 2026-11-19)**

- Path: `scripts/data-load/mdm_legal_entity_approval_backfill_count.py` (beside the MDM Mongo scripts that read
  `MONGO_URI` / `MDM_DB`, `scripts/data-load/load_global_products.py:13-18`); test
  `scripts/tests/test_mdm_legal_entity_approval_backfill_count.py`.
- Connection: the MDM database the service uses (`Mongo:ConnectionString`, `Mongo:DatabaseName`,
  `Persistence/DependencyInjection.cs:33-36`), given only through the environment variables `MONGO_URI` and `MDM_DB` — both
  required, no default, never in argv. Python 3 + `pymongo`, imported inside `main` (the static test runs without it).
  The client is opened with `uuidRepresentation="standard"` — the service stores `TenantId` / `Id` as binary subtype 4
  (`Persistence/DependencyInjection.cs:38-44`); without it a tenant filter matches nothing and gives a false zero.
- Arguments: exactly one mode — `--dry-run` (before release: what the backfill will do) or `--verify` (after release:
  the same counts, and `aktarilacak = 0` is required); `--env <label>` (environment name printed in the header, required);
  `--out <path>` (JSON file, required, must not exist); optional `--tenant <guid>` — parsed as `uuid.UUID` (a malformed
  value is a usage error) and passed as a UUID, never as a string. There is **no** `--apply`: the script never writes.
- Header (screen and JSON): environment label, database name (`MDM_DB`), UTC time of the run, mode.
- Per tenant (`IsDeleted == false` rows only), one table row and one JSON object:
  - `tenant` — the tenant id. No tenant code: measured, the MDM database holds no tenant collection (no tenant
    collection in MdmService; Platform keeps `tenants` in its own database, `PlatformCollections.cs:212`, Platform
    `appsettings.json:20`, MDM `appsettings.json:9`); the script does not connect to Platform.
  - `toplam` — all non-deleted rows.
  - `APPROVED`, `DRAFT`, `SUBMITTED`, `REJECTED`, `TANIMSIZ` — rows whose element is present, by value 3 / 1 / 2 / 4 /
    anything else.
  - `aktarilacak_bos_alan` (element absent) and `aktarilacak_acik_draft` (element 1) — eligible rows by B.3 in a tenant
    **without** a completion marker: what the transfer will write.
  - `kalan_draft` — rows with the element absent or 1 in a tenant **with** a marker: read `DRAFT` and will not be
    transferred (only an old copy or a restored backup makes them, B.6; §22.5 step 7).
  - `dokunulmayan` — element 2 `SUBMITTED`, 4 `REJECTED` or an undefined number: left untouched by the transfer (scope
    decision-02), reported for the owner.
  - `aktarilan_makbuz` — receipts of the tenant in `mdm_legal_entity_approval_backfill_receipts` (C): the durable number
    of **transfers**, not of rows — a row transferred again after the remedy of §22.5 step 8 counts twice (B.4).
  - Then one `TOPLAM` row summing every column (the script also reads `mdm_maintenance_markers` and the receipts
    collection, read-only), and `bos_kiracili` — eligible rows whose `TenantId` element is missing, `null` or the empty
    Guid (B.2: a missing element is skipped by the runner, `null` and the empty Guid (rev 2026-12-02b: fail every
    attempt; the gate stays closed); all three stop the release, exit 4).
- List of the `dokunulmayan` companies per tenant: short code (`Code`), legal name, operational status, approval value —
  no internal id, no personal data.
- Output: the table on screen and the same content in the `--out` JSON file. Never printed or written: the connection
  string, host, user or password; on a connection or query error the script prints the exception type name only.
- Exit codes: 0 counted (`dokunulmayan` rows are **not** an error); 2 connection or query error; 3 `--verify` and some
  `aktarilacak_*` > 0 or `kalan_draft` > 0; 4 `bos_kiracili` > 0; 5 usage or environment error (missing variable, two or no modes,
  malformed `--tenant`, `--out` exists).
- Writes nothing **to the database**: on Mongo objects it calls only `count_documents`, `distinct` and `find` with a
  projection of `Code`, `LegalName`, `OperationalStatus` (no `aggregate`, no `command`, no write, index or drop method).
  Measured by the static test and by `dbHash` before / after on a disposable mongod (AC-T9).
- The `--out` JSON file is a **local file** (review F-16). It holds counts, tenant ids and, for `dokunulmayan` companies,
  short code, legal name, operational status and approval value — company data, no personal data, no connection data.
  The person who runs the count keeps it with that environment's release record (outside the repository — never
  committed) and shares it only with the owner and the MDM Control Tower.
- Run (example): `MONGO_URI=… MDM_DB=… python3 scripts/data-load/mdm_legal_entity_approval_backfill_count.py --dry-run
  --env test --out <path>.json`. Who: local and test — Beste's team; live — Beste (legacy-backfill record, "Sonuç"). When: `--dry-run`
  before release in every environment, `--verify` after every old copy is closed (§22.5 release order). The number
  actually transferred is `aktarilan_makbuz` (C).

**F. Stop conditions for the worker (WP `MDM-0220-DL1`)**

- A needed change outside the allowed paths of §22.3 (for example `LegalEntity.cs`, `MdmDocumentClassMaps.cs`, another
  ledger row, `ProductLegalEntityScopeActivationDebt.cs`, an existing MdmService test file, Platform or Auth) → stop and report; the scope
  is not widened by the worker.
- The backfill would need a new element on the Legal Entity document, a changed class map or an untyped write of
  `UpdatedAt` → stop.
- `AuditTrailStandardTests` would need more than the one `AcceptedTrails` entry, or
  `ProductLegalEntityScopeWriteAdmissionContractTests` would need any change → stop.
- An existing MdmService test asserts `Draft` (or the request value) after create, so §22.3 item 4 would turn it red →
  stop and report (existing test files are not changed); measured 2026-11-19: no MdmService test asserts the create-time
  `ApprovalStatus` (`git grep -n -i approvalStatus -- services/Diten.MdmService/tests`).
- The test mongod cannot run transactions for AC-T13 → AC-T13 is "koşmadı" and the WP is not accepted.
- AC-T7 cannot seed the database before the shipped host is built → stop; AC-T7 is not weakened to a unit test.
- `pymongo` or the disposable mongod is missing for AC-T9 (c) → AC-T9 is "koşmadı" and the WP is not accepted.
- A test that enumerates collections, class maps or start-up writers would need a change because of `mdm_maintenance_markers`
  or `mdm_legal_entity_approval_backfill_receipts` or the runner → stop and report.
- Rev 2026-12-02b: the gate would need a change to `MdmHttpHost.cs`, `Bl598IndexReadinessTests.cs`,
  `CustomBaseController.cs`, `LegalEntityLookupsController.cs`, any Legal Entity handler or the repository, or more than
  the one class-level attribute in `LegalEntitiesController.cs` → stop and report.
- Rev 2026-12-02b: an existing MdmService test (present on main before the WP) turns red because a Legal Entity request
  meets the gate's 503, because of the gate's log lines (several existing tests count Error entries of the shared host
  log sink, filtered by their own ids, for example `ItemS2Fix1HttpTests.cs:121`, `LskuFix4HttpTests.cs:303`@a9735d9df), or
  because the start now waits up to `StartWait` → stop and report; the existing test is not changed and the gate is not
  weakened.
- Rev 2026-12-02b: the gate can only be driven through an `IHostedService` registration, or the first attempt can only
  be awaited without a time bound → stop and report (G).

**G. Readiness gate (rev 2026-12-02b; owner decision `docs/records/decisions/2026-12/mdm-0220-startup-backfill-owner-decision-04.md`)**

Measured on the DL-1 code, branch `feature/mdm/mdm-0220-dl1-r2` @`a9735d9df` (paths below are under
`services/Diten.MdmService/src/` unless named; read with `git show a9735d9df:<path>` and
`git grep -n ILegalEntityRepository a9735d9df -- services/Diten.MdmService/src`, which lists only the Legal Entity
handlers, the four product-scope files below, the repository, its interface and `Persistence/DependencyInjection.cs`).

*G.1 Inventory — every path that reads or writes Legal Entity data.* "Gated" = answers 503
`LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` while the replica's gate is closed, before any handler or database call.

| # | path | reads / writes | gate | reason (file:line @a9735d9df) |
|---|---|---|---|---|
| 1 | `GET /api/legal-entities` (list) | reads all rows | gated | `Api/Controllers/LegalEntitiesController.cs:24-30` → `GetLegalEntitiesHandler.cs:18, 57-58` → `ToDetailDto` exposes `approvalStatus` (`LegalEntityModels.cs:231`): an un-backfilled row answers `DRAFT` |
| 2 | `GET /api/legal-entities/lookup` | reads Active rows | gated | `LegalEntitiesController.cs:32-38` → `GetLegalEntitiesLookupHandler.cs:21-22` → `ToLookupDto` (`LegalEntityModels.cs:251`) |
| 3 | `GET /api/legal-entities/{id}` (detail) | reads one row | gated | `LegalEntitiesController.cs:40-46` → `GetLegalEntityByIdHandler.cs:18-21` → `ToDetailDto` |
| 4 | `GET /api/legal-entities/{id}/lookup-validation` | reads one row | gated | `LegalEntitiesController.cs:48-54` → `ValidateLegalEntityReferenceHandler.cs:19-25` → `ToLookupDto`; the contract consumers' read point |
| 5 | `POST /api/legal-entities` (create) | reads (code, parent), inserts | gated (author's choice, owner to confirm) | `LegalEntitiesController.cs:56-62` → `CreateLegalEntityHandler.cs:20-39`; writes `APPROVED` itself (§22.3 item 4), so decision 04's safety clause does not require the gate here; gated for one class-level attribute and a uniform Legal Entity surface |
| 6 | `PUT /api/legal-entities/{id}` (update) | reads, targeted CAS write | gated (needed only in Development's ordered mode) | `LegalEntitiesController.cs:64-70` → `UpdateLegalEntityHandler.cs:25-65` → `LegalEntityRepository.cs:33-87`: does not write `ApprovalStatus` but bumps `Version`; in the ordered mode of B.4 (`MasterDataAtomicWrite.cs:57-66`, the write filtered by the read `Version`) an update between the store's read and its write gives `Stale` → `NOT_APPLICABLE` → the runner marks the tenant with the row still eligible → a permanent `DRAFT`. With transactions the server re-evaluates the eligible filter and the update is harmless |
| 7 | `PATCH /api/legal-entities/{id}/activate` | reads, whole-document replace | gated (required) | `LegalEntitiesController.cs:72-78` → `ActivateLegalEntityHandler.cs:19-35` (on a non-Active row; an Active row → 409, `:29-31`) → `RepositoryBase.cs:40-52`: **lost update** — `UpdateAsync` replaces the whole document without a version condition, so a call that read the row before the transfer and writes after it puts `1` back over `3`; the tenant's marker is then written and the row reads `DRAFT` for ever (B.6). Needed for decision 04's safety clause ("no answer from un-backfilled data") |
| 8 | `PATCH /api/legal-entities/{id}/suspend` | same | gated (required) | `LegalEntitiesController.cs:80-86` → `SuspendLegalEntityHandler.cs:31` → `RepositoryBase.cs:40-52`: the same lost update (an Active row read before the transfer, written after it) |
| 9 | `PATCH /api/legal-entities/{id}/archive` | same | gated (required) | `LegalEntitiesController.cs:88-94` → `ArchiveLegalEntityHandler.cs:31` → `RepositoryBase.cs:40-52`: the same lost update |
| 10 | `DELETE /api/legal-entities/{id}` | soft delete | gated (author's choice, owner to confirm) | `LegalEntitiesController.cs:96-102` → `DeleteLegalEntityHandler.cs:18` → `RepositoryBase.cs:54-67` (sets `IsDeleted`, no `ApprovalStatus`; a deleted row leaves the eligible set, B.3, and is invisible); decision 04's safety clause does not require the gate here; gated for one class-level attribute and a uniform Legal Entity surface |
| 11 | `GET /api/legal-entities/lookups/{type}` | no Legal Entity row; static reference data | safe, not gated | `Api/Controllers/LegalEntityLookupsController.cs:14, 24-30` → `GetLegalEntityLookupQuery.cs:11-13` (`LegalEntityReferenceData`, no Mongo); the route `{legalEntityId:guid}` of 3–10 never matches it |
| 12 | product scope candidates (and the product-abbreviation handlers that use them) | reads ids of Active rows | safe | `Application/Features/ProductLegalEntityScopes/ProductLegalEntityScopeCandidateFacade.cs:110-116` → `GetReferenceableByIdsAsync` (`LegalEntityRepository.cs:98-126`, filter `OperationalStatus == Active`); uses ids only; no `ApprovalStatus` anywhere in `Features/ProductLegalEntityScopes/**`; writes no Legal Entity |
| 13 | product scope policy create | same | safe | `CreateProductLegalEntityScopePolicyHandler.cs:119`; ids only; writes the scope policy, not a Legal Entity |
| 14 | product scope policy replace | same | safe | `ReplaceProductLegalEntityScopePolicyHandler.cs:115`; ids only |
| 15 | product scope create options | reads Active rows | safe | `GetProductLegalEntityScopeCreateOptionsHandler.cs:49-55`: returns id, `Code`, `DisplayName ?? LegalName` — no approval value |
| 16 | `LegalEntityOperationalStatusMigration` (start-up, maintenance on) | raw `UpdateMany` | safe, not gated (no HTTP) | `Persistence/Configurations/LegalEntityOperationalStatusMigration.cs:19-39`, called at `Persistence/DependencyInjection.cs:53-61`: writes only `OperationalStatus` / unsets `LifecycleStatus`, never reads typed, never writes `ApprovalStatus` (G.6 for its own Mongo-away behaviour) |
| 17 | the backfill (runner, command, handler, store) | the writer | not gated — it opens the gate | B.2–B.5; a system command with no HTTP route (B.5), audited (C) |
| 18 | one-shot commands `--run-*` | none on Legal Entity | safe | `Api/Program.cs:479-621` return before the gate starts; none resolves `ILegalEntityRepository` or the backfill store (grep above) |
| 19 | hosted services and workers (module registration, workflow workers, index initializers) | none on Legal Entity | safe | same grep: none reads `mdm_legal_entities` |
| 20 | Platform `MdmLegalEntityShortCodeReader` (record codes; unit, position and bank code allocation through Platform) | HTTP to 4 | gated at MDM | `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs:61-70` (main): 503 → `Unavailable` — never not-eligible, never approved |
| 21 | Platform `MdmLegalEntityReferenceValidator` | HTTP to 4 | gated at MDM | `MdmLegalEntityReferenceValidator.cs:115-118` (main): non-success → fail closed |
| 22 | Treasury (MOD-0126, 0119, 0120, 0124; not yet built) | HTTP to 4 | gated at MDM | contract §2 table: 5xx → 503 `…_LEGAL_ENTITY_UNAVAILABLE` |
| 23 | the other contract §3 read points (CRM ×2, SupplyChain, Manufacturing, Planning ×2, Inventory, HCM, SafetyStock, Web ×2) and Web's own wizard proxy (§22.6a) | HTTP to 1, 2 or 4 | gated at MDM | their handling of a 503 is **not measured** in this revision (§22.6a row; open question) |

The contract documents no MDM error body: it fixes 200 and the unchanged 404 (contract §1 item 1); its §2 table is
Treasury's own classification. So the gate answers with the service's own envelope — `Response<NoContent>.Fail(
"LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING", 503)` written as an object result with status 503, the shape
`CustomBaseController.cs:9-21` writes for any other status (first error = the code, read in tests by
`Envelope.FirstError`). The contract draft gains this documented response as a follow-up (§22.6a; the file is not
changed by this revision).

*G.2 Mechanism.* `LegalEntityApprovalBackfillGateFilter` (new) is an ASP.NET Core resource filter, applied once at class
level on `LegalEntitiesController` (rows 1–10; one attribute). Authorization runs before it — `[HasPermission]` is an
`AuthorizeAttribute` (`Infrastructure/Authorization/HasPermissionAttribute.cs:6`) evaluated by `app.UseAuthorization()`
(`Program.cs:646`) — so a caller without a token or the permission still gets 401 / 403 and learns nothing of the gate
(UAS-001). The filter runs before model binding and validation: a pending request reaches no handler, no repository and
no database. Not a MediatR behaviour (the backfill command itself goes through MediatR, and Application tests call the
handlers directly) and not in the repository (rows 12–15 are safe and would turn existing tests red).

*G.3 Readiness model — per replica, in memory.* `LegalEntityApprovalBackfillGate` (new, singleton) holds one flag. It
starts **closed** and is set **open** only (a) with maintenance on: when one `RunAsync` call returned without an
exception — every candidate tenant transferred and marked, or already marked, at that run's listing; or (b) with
maintenance off: when the read-only check of G.5 succeeds. It never closes again in the process. **A `StartWait`
timeout never opens the gate**: it only lets the start go on with the gate closed while the attempt continues (AC-T7 (e)). Why per replica and not
per tenant by marker: (1) a tenant with no legacy rows never gets a marker (B.2 marks only candidate tenants), so a
marker gate would close such a tenant forever or need a per-request Mongo query on every Legal Entity request, which
itself fails while Mongo is away; (2) a marker says the tenant's transfer was done once, not that this replica's run
finished; (3) the approved unit of rev 2026-11-19 is already the replica ("a replica opens its port only after the
backfill finished for every tenant") — this revision moves the same unit from the port to the Legal Entity surface.
Tenants with no legacy rows are covered by the same run: a completed run means no unmarked tenant had an eligible row
at its listing. Cost, named: one tenant's failing row (for example a `bos_kiracili` shape, B.2) keeps the surface closed
for every tenant on that replica (fail closed; the count's exit 4 stops the release before it, §22.5 step 3).

*G.4 Retry, back-off, logs and counters.* With maintenance on, `StartAsync` starts attempt 1 and waits for it at most
`StartWait` = 10 s (B.1). After a failed attempt the next starts after a delay `RetryDelay(n)` for the n-th consecutive
failure: 5 s, then doubled each time — 5, 10, 20, 40, 80, 160 s — **capped at 300 s**; **no attempt limit**: attempts go on
until one succeeds or `ApplicationStopping` is signalled. One attempt at a time per replica. Each attempt is one full
`RunAsync` (it lists the candidate tenants again). A stop is not a failure (not counted, not logged as an error). Log
lines, category `LegalEntityApprovalBackfillGate`, carrying no connection data, no company data and no exception
text, because driver messages carry host names. **The gate passes no `Exception` object to any log call; only
`exception.GetType().Name` as a template argument** (a logger provider that renders the exception would otherwise print
its message and stack). The same rule binds the store's `transfer_failed` warning
(`LegalEntityApprovalStatusBackfillStore.cs:118-121`@a9735d9df, today `LogWarning(exception, …)`; changed, §22.3). The
precedent's log call (`ProductStockBehaviourIndexInitializer.cs:101-104`) passes the exception object and is not copied:

- each failed attempt: Error — attempt number, exception type name, next delay, and that the Legal Entity endpoints
  answer 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`;
- `StartWait` elapsed with the attempt still running: Warning — the start goes on with the gate closed;
- success: Information — the attempt number and that the Legal Entity endpoints are open;
- the runner's per-tenant lines (B.2) unchanged.

Meter `Diten.MdmService.LegalEntities`, instruments of a meter the gate instance owns — created through `IMeterFactory`,
or created by the gate and disposed in its `Dispose` (not a static meter as in the precedent, so two hosts in one test
process never share a value): `mdm.legal_entity.approval_backfill_pending`
(observable gauge, 1 while the gate is closed, 0 after); `mdm.legal_entity.approval_backfill_attempt_failed` (counter,
tag `error` = exception type name); `mdm.legal_entity.approval_backfill_completed` (counter, 1 per process when the
gate opens); `mdm.legal_entity.approval_backfill_refused` (counter, one per 503 the filter answers).

*G.5 Interactions.*

- Markers (B.4, B.6) and receipts (B.4, C): unchanged. With maintenance on the gate reads neither; it observes only
  `RunAsync`'s outcome. Retries are safe by the existing rules: the per-row write is conditional (a row transferred by
  a failed attempt is no longer eligible, so it is not transferred or receipted again), an `Ambiguous` commit is
  resolved as not applicable on the next attempt, and a tenant is marked only after all its listed rows.
- Development no-maintenance mode (`RunStartupMaintenance` false, `ApiStartupExecutionMode.cs:40-48`): the backfill does
  not run and nothing is written (rev 2026-11-19 unchanged). The gate runs, on the same schedule as G.4, a **read-only
  check** with existing store members — `GetCandidateTenantsAsync`, then `MarkerExistsAsync` per candidate tenant — and
  opens iff there is no candidate tenant without a marker. `StartAsync` waits for the first check at most `StartWait`, as
  for the first attempt. A check that finds an unmarked candidate tenant is a **failed attempt**: a Warning line (count of
  such tenants, next delay), the failed-attempt counter with tag `error=UnmarkedCandidateTenant`, and the G.4 back-off; a
  check that throws is a failed attempt as in G.4. So that mode serves the Legal Entity surface only where the
  transfer is already done (for example shared development data a normal start transferred) and never serves an
  un-backfilled row; a gate closed for ever in that mode was not chosen, because it would disable the Legal Entity
  pages there even on fully transferred data. Rows of marked tenants that read `DRAFT` are B.6 rows (B.6 last sentence).
- One-shot commands: unchanged; they return before the gate starts and serve no HTTP (row 18).
- Several replicas: each has its own flag and its own run; runs at the same time are safe by the server-side
  conditional write and the marker `_id` (B.4, unchanged). A replica's gate opens only on its **own** completed run; a
  replica that starts after every tenant is marked completes in one pass (one `Distinct`, one marker read per candidate
  tenant) as soon as Mongo answers. During a rollout a request routed to a replica whose gate is closed gets the 503
  (D; §22.5 step 6).
- `/health` (`Program.cs:648`) is unchanged and answers 200 while the gate is closed (owner decision: other endpoints are
  not affected). Whether the deployment's readiness probe should wait for the gate is open decision O-7 (§22.5).

*G.6 Not changed by this revision (named).* With maintenance on, `AddPersistence` (`Program.cs:91`) runs
`LegalEntityOperationalStatusMigration` synchronously before the app is built (`Persistence/DependencyInjection.cs:53-61`),
on the configured client with the driver's default server-selection timeout. By code reading (not run), a real process
whose Mongo is unreachable therefore still fails at that call before the gate exists. `Bl598IndexReadinessTests.cs:254`
and `:313` do not reach it: `MdmHttpHost.Variant` re-runs `AddPersistence` with the test host's reachable mongod and
swaps the client only afterwards (`MdmHttpHost.cs:363-376`; `Bl598IndexReadinessTests.cs:253-260, 312-319`). This
revision preserves BL-598 as those tests define it and removes the DL-1 backfill as a cause of a failed start; the
pre-DL-1 migration is outside the allowed paths (§22.3) — open decision O-6 (§22.5).

### 22.4 Acceptance criteria (defined; not implemented or run)

- AC-T1 — `lookup-validation` for an Active entity returns `approvalStatus` equal to the entity's `ApprovalStatus`
  in upper case, for each of the four values (theory test).
- AC-T2 — 404 unchanged: missing, soft-deleted, other-tenant and every non-Active `OperationalStatus` (Draft, InReview,
  Approved, Suspended, Archived) still return 404 with the same body, **including** when `ApprovalStatus = Approved`;
  an Active entity with `ApprovalStatus = Rejected` still returns 200 with `referenceable = true`. Sabotage: if the
  handler is changed to use `ApprovalStatus` in the 404 decision, the test turns red.
- AC-T3 — JSON compatibility: the 200 JSON keeps the six existing properties with the same **name, JSON type and
  meaning** and adds exactly one, `approvalStatus` (non-empty string, one of four values); `/lookup` list items carry the
  same seven. **Property order is not asserted.** The contract example (full UUID) deserializes into the test's
  expectation unchanged.
  - **Consumer read-form test (rev 2026-11-06, new MdmService test, acceptance condition of the MDM WP):** a test in
    `services/Diten.MdmService/tests/**` takes the real `ToLookupDto` output (no hand-written JSON), serializes it with the
    JSON options MdmService uses for its API responses, and reads it back in both read forms listed in the contract §3
    (`docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md` §3 Mevcut tüketicilere etki):
    (a) **typed read** — `System.Text.Json` deserialize with default unknown-member handling (unknown members ignored)
    into a test-local record shaped like the consumers' own DTOs (the six existing members only, no `approvalStatus`);
    every member is populated with the source value; (b) **name-based read** — `JsonDocument` / `JsonElement.TryGetProperty`
    finds each of the six existing properties by its JSON name with the same `JsonValueKind` as before (string, or `true`
    / `false` for `referenceable`) and finds `approvalStatus` as a non-empty string. The same test runs for a `/lookup`
    list item. **Sabotage:** renaming any existing DTO member, or changing its type (for example `Referenceable` to a
    string or `LegalEntityId` to a non-string JSON value), turns this test red; the sabotage is applied to production
    code (`LegalEntityModels.cs`), observed red, and reverted, and the red result is recorded in the MDM WP evidence.
- AC-T4 — Existing consumers unaffected: the existing MdmService tests and the consumer parsers' own tests
  (Manufacturing `MdmLegalEntityReferenceValidatorTests`, SupplyChain `LegalEntityScopeValidatorTests`, Planning
  `MrpUpstreamReaderTests` / `LiveHistoryImportReferencesTests`, Web `CompanySelectionTests`) pass unchanged, run
  against a body that includes `approvalStatus`. CRM `MdmCyclePeriodLegalEntityValidator` has no parser test
  (measured: no test file references it); its typed `System.Text.Json` read ignores unknown members by default. Adding a
  CRM test is another service (XMC-001) and is listed as a follow-up, not done here.
  **Status until run: expected compatibility, not tested** — for all 13 read points listed in the contract §3 (CRM ×2,
  SupplyChain, Manufacturing, Planning ×2, Inventory, Platform ×2, HCM, SafetyStock, Web ×2). Adding or changing a
  consumer's test, and binding a consumer result to that service owner's evidence, is that service owner's task (§22.6a
  Consumer-test follow-ups (owners, not this amendment)); only MdmService tests are in this amendment's write paths.
  **Read point 14 (rev 2026-11-19; not in the contract §3):** Platform
  `services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs` (MOD-0040-FU02)
  reads `lookup-validation` and **reacts** to `approvalStatus`: absent → its own pre-check (`:124`); `DRAFT` /
  `SUBMITTED` / `REJECTED` → NotEligible (`:23, 125-131`); `APPROVED` → continues; anything else → unavailable
  (`:133-136`). NotEligible becomes 422 `LEGAL_ENTITY_NOT_ELIGIBLE` in `AllocateRecordCodeHandler`
  (`services/Diten.Platform/src/Diten.Platform.Application/Features/RecordCodes/Handlers/CommandHandlers/AllocateRecordCodeHandler.cs:164-165`);
  record code allocation, including unit and position creation, uses it (owner decision record
  `docs/records/decisions/2026-11/mdm-0220-dl1-platform-reader-owner-decision-01.md`, "Durum"). This behaviour change
  is intended by the contract and is released together with Beste's MOD-0040-FU02 FU-RCS-15 (§22.5 release order). The
  backfill (§22.3.1) is what keeps existing companies eligible. **Status: not run in the MDM WP** (Platform is another
  service; its test is the Platform owner's, §22.6a).
  **Treasury effect (rev 2026-11-19, approval-path decision Karar 1):** new companies are created `APPROVED` (§22.3
  item 4) and every existing non-deleted company except explicit `SUBMITTED` / `REJECTED` is transferred to `APPROVED`
  (§22.3.1), so Treasury's "Active and
  Approved" gate (§22.1) is in practice the same as "Active" until the real approval flow (O-4) exists; it tightens then,
  with no contract change (§22.6a). **Condition (review F-12):** before the Treasury DL-1s (MOD-0126, MOD-0119,
  MOD-0120, MOD-0124) rely on `approvalStatus`, a record is needed in which the Treasury Control Tower accepts this interim
  period (`APPROVED` ≈ Active until the real approval flow). This is a Treasury deployment precondition, **not** an
  acceptance condition of this MDM WP (open decision O-5).
  **Split for the separate MDM WP (rev 2026-11-06):**
  - AC-T4 (MDM WP part) — **acceptance condition:** the consumer read-form test of AC-T3 (new MdmService test, with its
    sabotage) passes; it is the MDM WP's compatibility evidence, because it reads the real `ToLookupDto` output. The
    existing MdmService tests pass unchanged.
  - AC-T4 (MDM WP part, regression smoke) — the existing consumer tests named above (Manufacturing
    `MdmLegalEntityReferenceValidatorTests`, SupplyChain `LegalEntityScopeValidatorTests`, Planning `MrpUpstreamReaderTests`
    / `LiveHistoryImportReferencesTests`, Web `CompanySelectionTests`) are also run inside the MDM WP with no test file
    changed, and each result is written into the MDM WP evidence. These tests use their own fixtures and do not call
    MdmService, so they stay green even if the DTO breaks: this run is **regression smoke, not compatibility evidence**,
    and is not the acceptance condition (the consumer read-form test is). Running a test creates build output (`bin/`,
    `obj/`, `TestResults/`) under the test projects; these files are not committed, and the MDM WP commit touches only
    the allowed paths (§22.3 Change (additive only)).
  - AC-T4 (follow-up part) — binding each consumer result to that service owner's evidence, and consumer tests that put
    `approvalStatus` into the test body (new or changed consumer tests, CRM parser tests), stay follow-ups in §22.6a
    Consumer-test follow-ups (owners, not this amendment) and remain a TRM-14 closure condition (status paragraph of this
    section). They are not an MDM WP acceptance gate.
  - The owner decision record's "AC-T1…T5"
    (`docs/records/decisions/2026-11/mdm-mod0220-s22-delivery-owner-decision-01.md`) covers AC-T4 (MDM WP part).
- AC-T5 — Code compatibility (separate from JSON): `dotnet build` of `Diten.MdmService` succeeds and the construction-site
  scan (`git grep -n "LegalEntityLookupDto"` over `services/ frontend/ tests/`) is re-run at code time and shows no
  construction outside `ToLookupDto`; any new site found is updated in the same commit or the change stops.

Rev 2026-11-19 — legacy backfill and count script (§22.3.1). Every sabotage below is applied to production code, observed
red, reverted, and the red result is recorded in the MDM WP evidence.

- [ ] AC-T6 (zorunlu) — Transfer rule (scope decision-02) on a real mongod (`MdmTestMongo`, `DITEN_TEST_MONGOD`). Seed as
  raw BSON (the `ApprovalStatus` element left out where the row says "absent"); run the real runner, command, handler and
  store:

  | # | seed (tenant A unless named) | after |
  |---|---|---|
  | 1 | absent, `OperationalStatus` 4 Active | `ApprovalStatus` 3 |
  | 2 | absent, `OperationalStatus` 5 Suspended | 3 |
  | 3 | absent, `OperationalStatus` 6 Archived | 3 |
  | 4 | absent, `OperationalStatus` 1, 2 and 3 (three rows) | 3 each |
  | 5 | present 1, `OperationalStatus` 4 | 3 |
  | 6 | present 1, `OperationalStatus` 1 | 3 |
  | 7 | present 2 and present 4, `OperationalStatus` 4 (two rows) | unchanged |
  | 8 | present 7 (undefined), `OperationalStatus` 4 | unchanged |
  | 9 | absent and present 1, `OperationalStatus` 4, `IsDeleted` true (two rows) | unchanged |
  | 10 | absent, `OperationalStatus` 4, tenant B | 3, only through tenant B's own run |

  Cross-tenant call (review F-5): on a **fresh** seed, **before** any runner run, the command with row 10's id and tenant A
  → 409 `LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE` and row 10 unchanged (still eligible, so a write without the tenant
  condition would change it). Then the runner runs. On a changed row only `ApprovalStatus`, `UpdatedAt` and `Version` (+1)
  differ; every other element (`Code` included) is equal before and after. After the run, tenants A and B each have one
  marker in `mdm_maintenance_markers`; a second full run modifies 0 rows. Every changed row reads through
  `LegalEntityRepository` and the unchanged strict `LegalEntity` type, and `ToLookupDto` gives `APPROVED`. Sabotage:
  (a) the absent-element branch `$exists: false` replaced by `Eq(ApprovalStatus, Draft)` → rows 1–4 keep no element →
  red; (b) the `Draft` branch removed → rows 5–6 stay 1 → red; (c) the filter widened to `ApprovalStatus ≠ 3` → rows 7–8
  change → red; (d) `IsDeleted == false` removed → row 9 red; (e) the tenant condition removed from the write → the
  cross-tenant call changes row 10 → red; (f) an `OperationalStatus ∈ {4, 5, 6}` condition added back (the replaced rule)
  → rows 4 and 6 red.
- [ ] AC-T7 (zorunlu) — No `DRAFT` window, through the shipped host (`MdmHttpHost` unchanged, `Program.cs` as shipped;
  rev 2026-12-02b, gate of §22.3.1 G). Text of rev 2026-11-19, replaced: "A store failure injected at start → the host
  does not start and no request is answered 200"; the no-maintenance part moved to AC-T14.
  (a) **Healthy start:** row 1 of AC-T6 seeded before the host is built; the host's first
  `GET /api/legal-entities/{id}/lookup-validation` answers 200 with `approvalStatus = "APPROVED"`, and the row's `/lookup`
  item carries `APPROVED` (the first attempt finished within `StartWait`, so there was no 503 window).
  (b) **Window — every gated path answers 503 until the backfill completes:** the same seed in a derived host whose
  store fails on the server (the receipts collection refuses every insert by a validator, as `LegalEntityApprovalBackfillStartupTests.cs`@a9735d9df
  does — no hook in production code) → the host **opens** (no exception from building it). While the failure stays: each
  of the ten gated requests of G.1 rows 1–10 (list, `/lookup`, detail, `lookup-validation`, create, update, activate,
  suspend, archive, delete; theory, a valid token with the needed permission and a well-formed body) answers 503 with
  first error `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`; afterwards the seeded row is byte-for-byte unchanged (element
  absent, `Version` 0), no row was created, no receipt and no marker exists, and the recording audit forwarder holds no
  user-command forward. A request without a token → 401 and one without the permission → 403 (not 503). Not gated:
  `/health` → 200, `GET /api/legal-entities/lookups/legal-form` → 200, and one non-Legal-Entity data endpoint (a product
  master item read) answers anything but the gate's code. Then the validator is removed (`collMod`) → within the delay
  named in the gate's last Error line + 10 s the gate opens: `lookup-validation` → 200 `APPROVED`, `/lookup` item `APPROVED`, exactly one receipt for the row.
  (c) **Mongo away at start:** `Bl598IndexReadinessTests.cs:254` (`Bl598_Fix2_The_store_built_by_the_container_logs_a_failed_preparation`)
  and `:313` (`Bl598_With_Mongo_away_the_S4_read_and_a_policy_write_answer_a_coded_503_not_a_500`) pass with the file
  unchanged (`git diff <main base> -- <that file>` empty). A new test builds a variant whose `IMongoClient` /
  `IMongoDatabase` point at a test-local loopback TCP forwarder (`directConnection=true`, server-selection timeout ≤ 2 s)
  that refuses connections, with row 1 seeded on the host's own mongod in a fresh tenant: the variant opens within
  `StartWait` + 5 s; `lookup-validation` for the row → 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`; `/health` → 200.
  (d) **Mongo returns:** the forwarder starts forwarding to the host's throwaway mongod → within the delay named in the
  gate's last Error line + 10 s the variant's `lookup-validation` for the row → 200 `APPROVED`, the row's element is 3
  with one receipt, and the tenant's marker exists.
  (e) **First attempt still running at `StartWait` (review K-2):** the same seed in a derived host; before the host is
  built, a `failCommand` fail point is set on that host's own mongod (test commands are enabled there,
  `MdmHttpHost.cs:139`): `mode {times: 1}`, `data {failCommands: ["distinct"], blockConnection: true, blockTimeMS: 15000}`
  — the store's candidate-tenant `Distinct` (§22.3.1 B.4) waits 15 s and then succeeds. The host opens after about
  `StartWait` (10 s, not before it and well before 15 s) and logs the gate's Warning line (G.4); while the command is
  blocked `lookup-validation` for the row → 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`; after the attempt ends → 200
  `APPROVED`, and no failed attempt is counted.
  Sabotage: (a) the filter attribute removed from `LegalEntitiesController` → (b) answers 200 `DRAFT` → red; (b) the
  filter lets non-GET requests through → (b)'s suspend writes `ApprovalStatus 1` and `Version 1` and its create inserts
  a row → red (activate is not the probe: the seeded row is Active, so activate answers 409,
  `ActivateLegalEntityHandler.cs:27-31`); (c) the gate
  opened when the first attempt ends whatever its outcome → (b) answers 200 `DRAFT` → red; (d) `StartAsync` rethrows the
  attempt's exception (the rev 2026-11-19 fail-closed) → (b) and (c), including the two Bl598 tests, fail to build the
  host → red; (e) the retry removed (one attempt only) → (b)'s last step and (d) stay 503 → red; (f) the gate started
  through `AddHostedService` instead of `Program.cs` → `MdmHttpHost` removes it (`MdmHttpHost.cs:270-274`) → (a) answers
  503 → red; (g) the gate moved to a middleware before `UseAuthentication` → (b)'s 401 / 403 cases answer 503 → red
  (review D-9); (h) the gate opened when `StartWait` elapses → (e) answers 200 `DRAFT` while the command is blocked →
  red (review K-2).
- [ ] AC-T8 (zorunlu) — Audit through the real MediatR pipeline with a recording `IPlatformAuditForwarder`: exactly one
  forward per transfer (a row transferred again in AC-T11 forwards again) — `RequestType BackfillLegacyLegalEntityApprovalStatusCommand`, `Category MasterData`,
  `Operation Update`, `EntityType LegalEntity`, `SourceModule legal-entity`, `EntityId` = row id, `TenantId` = row tenant,
  `SystemActor true`, outcome succeeded, `BeforeState {approvalStatus: null}` (absent) or `{approvalStatus: "DRAFT"}` (rows 5–6), `AfterState {approvalStatus: "APPROVED"}`,
  `Metadata {reason: "LEGACY_RECORD_BACKFILL"}`. Direct check "no forward on a not-applicable call": the command sent
  once more for an already transferred row → 409 `LEGAL_ENTITY_APPROVAL_BACKFILL_NOT_APPLICABLE` and zero forwards. Two
  runners started together on the AC-T6 seed: each eligible row transferred once, exactly one forward per transfer (information;
  not a sabotage target, because its outcome depends on timing). `AuditTrailStandardTests` passes; in
  `tests/architecture/audit-ledger/Diten.MdmService.md` only the one receipt-trace row of AC-T13 (and its note) is added,
  every other row unchanged. Sabotage: (a) `IAuditSystemActor` removed →
  `SystemActor false` → red; (b) `ShouldAuditFailure` returns true for the not-applicable code → the direct check sees one
  forward → red (review F-5).
- [ ] AC-T9 (zorunlu) — Count script read-only and correct (§22.3.1 E): (a) a static test parses the script (AST): on
  Mongo objects the only calls are `count_documents`, `distinct` and `find` with the `Code` / `LegalName` /
  `OperationalStatus` projection; no write, admin or aggregation name appears (`insert`, `update`, `replace`, `delete`,
  `bulk_write`, `find_one_and_`, `create_index`, `drop`, `rename`, `aggregate`, `command`, `$out`, `$merge`); there is no
  `--apply`; the connection string is read only from `os.environ`; the client is opened with
  `uuidRepresentation="standard"`; (b) the script's filters equal §22.3.1 B.3 and E; (c) on a disposable mongod with the
  AC-T6 seed, `--dry-run`: tenant A `toplam 11`, `APPROVED 0`, `DRAFT 2`, `SUBMITTED 1`, `REJECTED 1`, `TANIMSIZ 1`,
  `aktarilacak_bos_alan 6`, `aktarilacak_acik_draft 2`, `kalan_draft 0`, `dokunulmayan 3` (list: the `SUBMITTED`,
  `REJECTED` and undefined rows — code, legal name, operational status, value only), `aktarilan_makbuz 0`; tenant B
  `toplam 1`, `aktarilacak_bos_alan 1`, every other column 0; `TOPLAM` is the column sum; `bos_kiracili 0`; exit 0; the
  screen table and the `--out` JSON carry the same numbers and the header (environment label, database name, UTC time,
  mode). **Known-tenant filter (review F-9):** `--tenant <tenant B id>` gives `toplam 1`, `aktarilacak_bos_alan 1` — a
  non-zero number. After the runner has run, `--verify`: every `aktarilacak_*` 0, tenant A `APPROVED 8`, `DRAFT 0`,
  `aktarilan_makbuz 8`, tenant B `APPROVED 1`, `aktarilan_makbuz 1`, `dokunulmayan` unchanged, exit 0; after AC-T11's
  two late rows, `kalan_draft 2`, `DRAFT 1` and `--verify` exit 3. The database `dbHash` is equal before and after every script run.
  (d) Separate seeds: one absent-element Active row without `TenantId` →
  `bos_kiracili 1`, exit 4; the AC-T6 seed with `--verify` before the runner → exit 3. (e) A connection string carrying
  a marker password never appears in stdout, stderr or the JSON file, also with an unreachable host (exit 2). Sabotage:
  (a) one `update_one` call added to the script → static test red; (b) the `--tenant` value passed as a string instead of
  a UUID → the known-tenant filter gives 0 → red; (c) `uuidRepresentation` removed → the known-tenant filter gives 0 → red.
- [ ] AC-T10 (zorunlu) — Scope and rollback: the WP diff touches only the §22.3 allowed paths; `Domain/Entities/LegalEntity.cs`,
  `Persistence/Configurations/MdmDocumentClassMaps.cs` and every existing test file are unchanged (rev 2026-12-02b: in
  particular `Bl598IndexReadinessTests.cs` and `MdmHttpHost.cs`; `LegalEntitiesController.cs` differs from main only by
  the one class-level gate attribute and its `using`), except the one
  `AcceptedTrails` entry in `AuditTrailStandardTests.cs` (so the pre-DL-1 binary
  reads a backfilled row, §22.3.1 D); the runner's file name does not end in `RecoveryRunner` and
  `ProductLegalEntityScopeWriteAdmissionContractTests` passes unchanged; the MdmService build is green (with AC-T5).

- [ ] AC-T11 (zorunlu) — One-time transfer per tenant (review F-2; scope decision-02; §22.3.1 B.4, B.6), real mongod and
  the real runner. Under the new rule a post-marker eligible row can only come from an old (pre-DL-1) copy — its create
  writes `Draft`, or its whole replace puts `1` back over `3` — or from a restored backup (B.6). After the runner has run on
  the AC-T6 seed: one new Active tenant-A row with the element present as 1 (the shape an old copy's create writes) and one with
  the element absent (a restored row) are inserted raw; the runner runs again (restart) → both keep their value, both read
  `DRAFT` through `lookup-validation`, no receipt and no forward are written, and tenant A's marker is
  unchanged. Interrupted run: a failure injected after the first transferred row of tenant A → the run throws (rev
  2026-12-02b; rev 2026-11-19 said "the start fails" — through the gate the attempt fails and is retried, G) and no
  marker is written for A; the next run transfers the remaining eligible rows and then writes the marker. Remedy (§22.5
  step 8): tenant A's marker document deleted in the test → the next run transfers both late rows, writes two receipts
  and writes the marker again. Re-transfer (review F-17): AC-T6 row 1 (already transferred, one receipt) is set back to
  `1` raw, tenant A's marker is deleted, the runner runs again → the row is 3, it has a **second** receipt with a
  different `_id`, and the run completes (no exception). Sabotage: (a) the runner ignores the marker → both late rows
  become 3 before the deletion → red; (b) the receipt `_id` set back to `t:id` → the re-transfer hits a duplicate key,
  the run throws (rev 2026-11-19: "the start stops") → red.

- [ ] AC-T12 (zorunlu) — Create writes `APPROVED` (§22.3 item 4; approval-path decision Karar 1), through the real
  `CreateLegalEntityHandler` and through `POST /api/legal-entities` on `MdmHttpHost`: with the request's `approvalStatus`
  omitted, `null`, `"APPROVED"`, `"DRAFT"`, `"Rejected"` and `"7"` (theory), the answer is 201 (no 400), the stored element
  is 3, the detail answer shows `APPROVED`, and after activation `lookup-validation` answers `approvalStatus = "APPROVED"`.
  Sabotage: `Apply` set back to `ParseEnum(r.ApprovalStatus, LegalEntityApprovalStatus.Draft)` → the omitted, `null`,
  `"DRAFT"`, `"Rejected"` and `"7"` cases red.
- [ ] AC-T13 (zorunlu) — Durable receipt in the same transaction (§22.3.1 B.4, C; approval-path decision Karar 3), on a
  test mongod that runs transactions: after the runner on the AC-T6 seed there is exactly one receipt per transfer
  (rows 1–6 and 10, one each; two runners started together still give one receipt per row; AC-T11's re-transfer adds a
  second receipt with a different `_id` for that row) with every field of B.4 (`TenantId`, `LegalEntityId`, before `null` / `ABSENT` for rows 1–4 and 10
  and `1` / `DRAFT` for rows 5–6, after 3 / `APPROVED`, UTC time, `ActorType system`, `Reason LEGACY_RECORD_BACKFILL`);
  none for rows 7–9, none for a not-applicable call, none added by a
  second run. A failure injected on the receipt insert → the row is still eligible (unchanged), the runner throws,
  no marker is written. With transactions unavailable and `AllowNonTransactionalWrites = false` → `Unavailable`, nothing
  is written and the run throws (rev 2026-11-19: "the start stops"; through the gate the attempt fails and the gate stays
  closed, G). `AuditTrailStandardTests` passes with the new ledger row and the one new
  `AcceptedTrails` entry. Sabotage: (a) the receipt insert removed → red; (b) the receipt written outside the
  transaction (after the commit) → with the injected receipt failure the row is `APPROVED` without a receipt → red.
- [ ] AC-T14 (zorunlu) — The start is never stopped; retry, logs, counters and the no-maintenance mode (rev 2026-12-02b;
  §22.3.1 B.1, G.3–G.5). (a) **Back-off:** a unit test of `RetryDelay(n)`: n = 1…8 → 5, 10, 20, 40, 80, 160, 300,
  300 s, and n = 50 → 300 s (no overflow). (b) **No attempt limit:** in AC-T7 (b)'s derived host the server-side failure
  is kept until at least three failed attempts are counted, then removed → the gate opens on a later attempt. (c) **Logs
  (review K-1):** for each failed attempt exactly one Error entry of category `LegalEntityApprovalBackfillGate` names the
  attempt number, the exception type name and the next delay; on success one Information entry. A test-local
  `ILoggerProvider`, registered in the derived host or variant (the host's `LogSink` stores only the formatter's output,
  `MdmHttpHost.cs:529-533`), records the `exception` argument of every call: every entry of the categories
  `LegalEntityApprovalBackfillGate` and `LegalEntityApprovalStatusBackfillStore` has `exception == null` (AC-T7 (b)'s
  receipt failure goes through the store's `transfer_failed` warning), and no rendered entry of those categories contains
  the forwarder's port number (AC-T7 (c)) or an exception message. (d) **Counters** (a `MeterListener` on the gate's meter):
  `mdm.legal_entity.approval_backfill_attempt_failed` +1 per failed attempt with tag `error` = the exception type name;
  `mdm.legal_entity.approval_backfill_pending` 1 while closed and 0 after; `mdm.legal_entity.approval_backfill_completed`
  1 after the gate opens; `mdm.legal_entity.approval_backfill_refused` +1 per 503 the filter answered; disposing a host
  whose gate is closed adds no failed attempt and no Error line of the gate's category after the dispose (review D-7).
  (e) **No-maintenance mode** (`--serve-api-without-startup-maintenance`,
  child process as in `LegalEntityApprovalBackfillNoMaintenanceModeTests.cs`@a9735d9df, with a token made from the child's
  own JWT settings): with AC-T6 row 1 seeded in an unmarked tenant, the process becomes healthy, `lookup-validation` for
  the row → 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`, and the element stays absent, `Version` 0, no receipt and no
  marker (the rev 2026-11-19 assertions kept); with the same row stored as `ApprovalStatus 3` and its tenant's marker
  present (as after a normal run) → `lookup-validation` → 200 `APPROVED`. In the first case the child's output carries
  the gate's Warning line for the unmarked tenant (review D-4); in process, the gate's check run against the real store
  on a test mongod with the same seed counts one failed attempt with tag `error=UnmarkedCandidateTenant` and keeps the
  gate closed. Concurrency of several replicas is measured by AC-T13's two runners; no concurrent-variant test is
  written (`MdmHttpHost.Variant` sets and restores process environment variables, `MdmHttpHost.cs:365-382`, and is not
  safe to call in parallel — review K-3). Sabotage: (a) the cap removed → n = 7 gives 320 s → red; (b) the doubling
  replaced by a constant → n = 2 gives 5 s → red; (c) `LogError(exception, …)` in the gate, or the store's
  `LogWarning(exception, …)` kept → (c) red; (d) the exception's message written into the log line → (c) red; (e) the
  failed-attempt counter not incremented → (d) red; (f) the no-maintenance gate opened without the read-only check →
  (e)'s first case answers 200 `DRAFT` → red; (g) the read-only check replaced by `RunAsync` → (e)'s element is present
  → red.

### 22.5 Delivery

- **Revision 2026-11-06 (MDM domain owner decision, "Ana veri önce, ayrı"):** the MDM side (§22.3 Change (additive
  only), AC-T1…T5) is delivered **first, as its own MDM WP**, without waiting for MOD-0126 DL-1, inside the MdmService
  allowed paths above only; XMC-001 consent is D9 and must be restated in that WP prompt. Earlier wording, replaced:
  "Code lands together with MOD-0126 DL-1 (first Treasury consumer), as a separate commit inside the MdmService allowed
  paths above". The MDM WP's acceptance is measured by the MDM WP: AC-T1, AC-T2, AC-T3, AC-T4 (MDM WP part: the
  consumer read-form test of AC-T3 with its sabotage, and the existing MdmService tests unchanged), AC-T5 and — rev
  2026-11-19 — AC-T6…AC-T13 and — rev 2026-12-02b — AC-T14 (§22.4 Acceptance criteria (defined; not implemented or run)); the WP's allowed paths are the
  §22.3 list (MdmService files plus the two script paths). The existing consumer tests are also run unchanged and
  recorded as regression smoke, not compatibility evidence. AC-T4 (follow-up part) is a follow-up (§22.6a
  Consumer-test follow-ups (owners, not this amendment)), not an MDM WP gate.
- Treasury consumers start using `approvalStatus` with their own DL-1 (MOD-0126 DL-1 first); the classification rules
  below are unchanged by this revision.
- **D9 condition 2 — two halves.** D9 (`docs/records/decisions/2026-10/treasury-intake-owner-decisions-02.md`, D9/2)
  allows code only once this pack and the related Treasury pack are `ready-for-dev`.
  - Treasury half: **met.** MOD-0126 (`execution/domains/finance-treasury/module-packs/MOD-0126-payments-approvals.md`) is
    `ready-for-dev` and approved on main since 2026-11-06 (`execution/approvals/approvals.tsv`, row for that pack at hash
    `4fc00697…`, approver `bestepullukcu-alt`, 2026-11-06).
  - MOD-0220 half: **not yet met.** It is met only by this revision's CT-APR-01 approval row, bound to its hash after a
    new CT-APR-02. Until that row is on main, no §22 code is written.
  - Hold in `docs/records/decisions/2026-10/treasury-intake-owner-decisions-05.md` D84/4 and D97/5: Ali's note "§22
    alanı netleşene kadar ready-for-dev yok"; D97/5 left the outcome to a separate answer from Ali. The MDM domain owner's
    decisions of 2026-11-06 (Ali, options "Ana veri önce, ayrı" and "Yeniden uygula";
    `docs/records/decisions/2026-11/mdm-mod0220-s22-delivery-owner-decision-01.md`) set the §22 delivery; they do not
    state that the hold is lifted, and this pack does not lift it. **Control Tower task (open):** the person who placed
    the hold, Ali (MDM owner), writes that he lifts it with this revision's approval — in the approval note of this
    revision's CT-APR-01 row or in a new decision record. Until that statement exists, the hold stands and no §22 code
    is written, even after the approval row.
- **Why "together" no longer holds:** Treasury's later decisions make TRM-14 a **DL-1 slice gate** of four Treasury
  packs, MOD-0126 among them (`docs/records/decisions/2026-10/treasury-intake-owner-decisions-05.md` D82/2;
  `docs/records/decisions/2026-10/treasury-intake-owner-decisions-06.md` D135/2): their DL-1 waits for TRM-14, so the
  MDM change cannot land inside MOD-0126 DL-1. Owner decision record:
  `docs/records/decisions/2026-11/mdm-mod0220-s22-delivery-owner-decision-01.md`.
- **D82/2 gate — what the MDM side delivers:** for the Treasury DL-1 slice gate (D82/2, D135/2), the MDM side's delivery
  is the MDM WP `MDM-0220-DL1` accepted: code on main, AC-T1…T14 passed (AC-T6…AC-T13 rev 2026-11-19, AC-T14 rev 2026-12-02b), including the
  consumer read-form test (AC-T3, AC-T4 (MDM WP part)); the existing consumer tests' run is recorded as regression smoke.
  - **Recommendation (not a decision):** TRM-14's full closure (consumer results bound to their owners' evidence,
    §22.6a Consumer-test follow-ups (owners, not this amendment)) should not hold Treasury DL-1.
  - This needs a Treasury-side decision, because D82/2 and D135/2 are Treasury decisions. Open record: to be asked to
    the Treasury Intake Control Tower; not decided in this pack. Until Treasury decides, D82/2 is read as written.
- Treasury side (not this pack): `ILegalEntityEligibilityPort` classifies responses by the contract §2 table — invalid or
  contradictory 200 (missing / null / empty / unknown `approvalStatus`, missing or different `legalEntityId`,
  `referenceable = false`, `lifecycleState ≠ ACTIVE`) → 503; defined but not approved, or 404 → 422; never approved by
  default. Reconcile is exempt only when recording an existing remote result; a Reconcile re-issue re-checks.
- **Release order (rev 2026-11-19; owner decisions of 2026-11-19, status paragraph):**
  1. `MDM-0220-DL1` (with §22.3.1) merges to main first; PR target 26 November 2026 (legacy-backfill record, Karar 1).
  2. Beste's MOD-0040-FU02 FU-RCS-15 merges after DL-1; both go live in the **same release** (platform-reader record).
     DL-1 is not released to live without it.
  3. Before release, in every environment, two checks:
     (a) **transactions (review F-14):** the target Mongo must run transactions — a replica set, or a sharded cluster
     with transactions (`mongos`) — the person who runs the release checks it read-only, for example
     `mongosh "$MONGO_URI" --quiet --eval 'const h = db.hello(); print(h.setName || h.msg)'` (a set name, or `isdbgrid`
     for `mongos`; empty = neither). Without transactions, outside Development every transfer answers `Unavailable` → the handler fails with
     `LEGAL_ENTITY_APPROVAL_BACKFILL_FAILED` and, while an eligible row exists, every attempt fails and the Legal Entity
     surface of every new replica answers 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` (rev 2026-12-02b; rev 2026-11-19:
     "MDM does not start"; §22.3.1 B.4, G) → that environment's release stops;
     (b) the count script (§22.3.1 E) with `--dry-run` — local and test: Beste's team; live: Beste. The per-tenant numbers
     and the JSON file are kept as §22.3.1 E says. `bos_kiracili > 0` (exit 4) → that environment's release stops (the
     runner would fail every attempt and keep the gate closed — rev 2026-11-19: "stop the MDM start" — or skip the row,
     §22.3.1 B.2; review F-10, F-15).
  4. After the transfer nothing explicitly `DRAFT` may remain: in the `--dry-run` count `kalan_draft` must be 0 (it can be
     above 0 only after an earlier partial release) — otherwise that environment's release stops. `dokunulmayan > 0`
     (explicit `SUBMITTED` / `REJECTED` or an undefined number, left untouched by scope decision-02) → the CT reports the
     list to the owner, who decides (the release waits for that decision). `bos_kiracili > 0` → stop as in step 3.
  5. **Short freeze (approval-path decision Karar 2; operational instruction, code unchanged):** from the step-3 count
     until every old MDM copy is closed, no company is created, activated, suspended or archived in that environment.
  6. Release. Each new MDM replica answers the Legal Entity surface only after its own backfill has completed (§22.3.1
     B.1, G; rev 2026-11-19: "serves only after its own backfill"): it opens and serves every other endpoint at once, and
     until its gate opens the ten Legal Entity paths of G.1 answer 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`. Each
     replica runs its own backfill; the gate of one replica does not open because another finished. **Old copies are
     closed only after every new replica's gate is open** — the person who runs the release checks, per new replica, the
     gate's success Information line (§22.3.1 G.4) as the primary check (the gauge `mdm.legal_entity.approval_backfill_pending`
     = 0 only through `dotnet-counters`, because MdmService has no metrics exporter); the rollout is **paused**, keeping
     the old copies, until every replica's line is seen, so that during the rollout a Legal Entity request can still be
     answered by an old copy. If the deployment tool cannot pause a rollout, O-7 is decided before that environment's
     release. A new replica whose gate stays closed
     (its failed-attempt log lines and counter say why) stops the release in that environment; the CT reports to the
     owner.
  7. After every old copy is closed, the count runs again with `--verify`. Required: every `aktarilacak_*` = 0, and
     `kalan_draft` = 0 and `DRAFT` = 0 (an explicit `DRAFT` after the transfer can only come from an old copy, §22.3.1
     B.6) — otherwise exit 3; no column above its step-3 number except `APPROVED` and `aktarilan_makbuz`. If a requirement
     fails, the release stops and the CT reports to the owner (§22.3.1 D); `dokunulmayan` above its step-3 number is
     reported to the owner. When all hold, the freeze ends.
     **What "stops" means (review F-11).** Before live (steps 3–4, and step 7 in local / test): the release does not go
     on to the next environment. In live, step 7 runs after the new version is already serving: "stops" means the release
     is not declared complete and the freeze stays in force; rows that still read `DRAFT` there are handled by step 8, not
     by rolling back.
  8. **Remedy for a marked tenant (owner decision `docs/records/decisions/2026-11/mdm-0220-dl1-backfill-remedy-owner-decision-01.md`,
     "İşareti sil, yeniden aktar"; operational step, code unchanged).** Marked and unmarked tenants differ: in an unmarked
     tenant an eligible row is transferred automatically on the next start (§22.3.1 B.6); in a marked tenant it never is —
     the transfer is one-time — so a `kalan_draft` row there (an old copy after a rollback or a freeze breach) stays
     `DRAFT` and Platform answers 422. The remedy, per tenant: (i) the owner decides and a decision record names the
     tenant; (ii) `--dry-run` count (the rows show as `kalan_draft`); (iii) the person who runs the release in that
     environment (live: Beste) deletes exactly that tenant's marker document in `mdm_maintenance_markers`
     (`_id` = `mdm-0220-dl1-legacy-approval-backfill:<tenant id>`) — a manual database write, never done by the count
     script, which stays read-only; (iv) MDM restarts with only new-version copies running; on that start the runner
     transfers the tenant's eligible rows, writes a receipt for each and writes the marker again; (v) `--verify` count:
     the tenant's `kalan_draft` = 0 and `aktarilan_makbuz` grew by the number of transferred rows.
  Rollback: §22.3.1 D — the backfill is not reversed; the pre-DL-1 binary reads backfilled rows. After a rollback the old
  binary creates companies as `Draft` again (§22.3 item 4 is in DL-1 only).
- **Open decisions (rev 2026-11-19; owner = MDM domain owner, Ali, unless named):**
  - O-1 — **closed** by the approval-path decision Karar 1 ("Şimdilik onaylı açılsın", 2026-11-19): new companies are
    created `APPROVED` (§22.3 item 4).
  - O-2 — Retiring the start-up step once every environment shows `aktarilacak = 0` (recommendation: a later MDM
    follow-up; until then it runs on every start and finds nothing). This WP keeps it.
  - O-3 — **closed** by the approval-path decision Karar 3 ("Kalıcı makbuz", 2026-11-19): durable receipt in MDM, same
    transaction (§22.3.1 B.4, C).
  - O-4 — The real approval flow pack (producing `DRAFT` / `SUBMITTED` / `REJECTED` and approving existing companies):
    owner (Ali), date TBD. Until it exists Treasury's gate is in practice "Active" (§22.4 AC-T4 Treasury line).
  - O-5 — Treasury's acceptance of the interim period (`APPROVED` ≈ Active until O-4) before its DL-1s (MOD-0126, 0119,
    0120, 0124) rely on `approvalStatus`: owner Treasury Control Tower (Natig), date TBD. Treasury deployment
    precondition, not an MDM WP acceptance condition (§22.4 AC-T4 Treasury line, §22.6a).
  - O-6 (rev 2026-12-02b) — A real MDM process whose Mongo is unreachable at start still fails at the pre-DL-1
    synchronous `LegalEntityOperationalStatusMigration` in `AddPersistence` (by code reading, not run; §22.3.1 G.6),
    before the gate exists; BL-598's tests do not reach that call. Whether "the service opens without Mongo" (owner
    decision 04, Karar 1) must also hold there is the owner's decision; changing it is outside this WP's allowed paths.
    Karar 1 holds as the BL-598 tests define it; a real process with Mongo away still fails at the pre-DL-1
    `LegalEntityOperationalStatusMigration` in `AddPersistence` — separate job, owner to confirm at approval.
  - O-7 (rev 2026-12-02b) — Whether the deployment's readiness probe (load balancer, orchestrator) should wait for the
    gate, so that no request is routed to a replica whose Legal Entity surface still answers 503: `/health` is not
    changed by this WP (owner decision 04: other endpoints are not affected); owner: MDM domain owner with the person who
    runs the release.
  - O-8 (rev 2026-12-02b) — How the read points other than Platform and Treasury (contract §3: CRM ×2, SupplyChain,
    Manufacturing, Planning ×2, Inventory, HCM, SafetyStock, Web ×2) and Web's own Legal Entity pages react to the new
    503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` is not measured (§22.3.1 G.1 row 23); each service owner (§22.6a).

### 22.6a Consumer-test follow-ups (owners, not this amendment)

| Service | Test to run / add with an `approvalStatus` body | Owner |
|---|---|---|
| CRM | add parser tests for `MdmCyclePeriodLegalEntityValidator` and `MdmCyclePeriodLegalEntityCatalog` (none exist) | commercial-suite |
| SupplyChain, Manufacturing, Planning, Inventory, Platform, HCM, SafetyStock, Web | bind the existing tests' results (contract §3) to the owner's evidence; add or change tests so the body includes `approvalStatus` | each service owner |
| Web — MOD-0220's own Legal Entity wizard (not in contract §3) | `frontend/Diten.Web/Controllers/LegalEntitiesController.cs` `LookupListProxy` (`GET /LegalEntities/api/lookup` → Gateway `/api/legal-entities/lookup`, body passed through unchanged) and `frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js` `loadParentOptions` (reads `legalEntityId`, `code`, `legalName` / `displayName` from each item; other members are not read). Measured: no test references either. Add a read test or a recorded live check with a body that includes `approvalStatus`; frontend is outside §22's write paths, so this is a separate MDM item | MDM |
| Contract draft (MDM) | `docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md` header `x-queue: treasury-intake TRM-14` → queue `mdm`, WP `MDM-0220-DL1` (TRM-14 tracking in Treasury); not changed by this revision | MDM |
| Platform — read point 14 (rev 2026-11-19) | `MdmLegalEntityShortCodeReader` (MOD-0040-FU02) reacts to `approvalStatus` (§22.4 AC-T4, read point 14): test with an `approvalStatus` body and release with FU-RCS-15 in the same release as DL-1 (§22.5 release order) | Platform owner (Beste) |
| Contract draft — read point 14 (rev 2026-11-19) | add `MdmLegalEntityShortCodeReader` to the contract §3 consumer list (13 → 14); not changed by this revision | MDM |
| Treasury (rev 2026-11-19) | the "Active and Approved" gate (D10/1, D14/4) is in practice "Active" while new companies are created `APPROVED` and every existing company except explicit `SUBMITTED` / `REJECTED` is transferred (§22.3 item 4, §22.3.1); it tightens when the real approval flow (O-4) lands — no contract change; to be reported to the Treasury Intake Control Tower. Before the Treasury DL-1s (MOD-0126, 0119, 0120, 0124) rely on `approvalStatus`, the Treasury Control Tower records that it accepts this interim period — a Treasury deployment precondition, not an MDM WP acceptance condition (O-5) | Treasury Control Tower (Natig); CT report: MDM |
| Contract draft — gate response (rev 2026-12-02b) | `docs/analysis/contracts/drafts/legal-entity-lookup-validation-v1.1-proposal.md` documents only 200 and 404 for MDM; add the 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING` answered by a replica whose backfill has not completed (§22.3.1 G.1), in the service's standard envelope; not changed by this revision | MDM |
| Every consumer of the Legal Entity surface (rev 2026-12-02b) | measure how the read points of contract §3 and Web's Legal Entity pages handle the 503 `LEGAL_ENTITY_APPROVAL_BACKFILL_PENDING`; measured here only for Platform (`MdmLegalEntityShortCodeReader.cs:61-70` → unavailable; `MdmLegalEntityReferenceValidator.cs:115-118` → fail closed) and Treasury's contract §2 table (5xx → unavailable); open decision O-8 | each service owner; Web pages: MDM |
| MOD-0220-FU01 (rev 2026-11-19) | `execution/domains/master-data-management/module-packs/MOD-0220-FU01-legal-entity-short-code-lock.md` §0.3 / N-10 writer list gains the backfill store (writes no code; §22.3.1 B.4); not changed by this revision | MDM |

Rev 2026-11-06: each consumer result counts only when bound to that service owner's evidence. Running the existing
consumer tests unchanged is part of the MDM WP as regression smoke, not compatibility evidence (§22.4 Acceptance criteria
(defined; not implemented or run), AC-T4 (MDM WP part)); the binding and the tests that put `approvalStatus` into the body are **not** part of the separate MDM WP's
acceptance (§22.5 Delivery). They are tracked as follow-ups after the MDM WP lands and are required before TRM-14 closes
(status paragraph of this section). No earlier deadline is defined in this pack or in the owner decisions it cites.

### 22.6 Out of scope

Rejecting unapproved entities inside MOD-0220; any change to the 404 rule (that would be a major contract version);
fixing the §4/§12 status-name drift; frontend; gateway; new permission; any other MDM field. Rev 2026-11-19: approving
existing companies whose `ApprovalStatus` is present and not `APPROVED` and the real approval flow (O-4); retiring the
start-up step (O-2); a Platform-side durable audit for the backfill; any Platform change (FU-RCS-15 is Beste's); a new element or class-map change on the
Legal Entity document. Rev 2026-12-02b: the pre-DL-1 start-up migration's behaviour with Mongo unreachable (O-6); a
readiness-probe change or any `/health` change (O-7); consumer changes for the new 503 (O-8); a gate on any path that
G.1 marks safe.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi |
|---|---|---|---|
| DL-1 | TRM-14 `approvalStatus` eki + eski kayıt aktarımı ve sayım betiği (yalnız §22) | Change (additive only), Legacy approval backfill and count script, Acceptance criteria (defined; not implemented or run), Delivery | E4 |

Bu tablo **yalnız §22 ekini** kapsar (CT-APR-02 bulgusu F-1, 2026-10-25). §1–§21'in eski kapsamı ve pack'in mevcut
`ready-for-dev` durumu bu dilime yetki **vermez**; bu dilim de eski kapsamdan yetki almaz. Bitiş (MDM WP kabulü, MDM WP
içinde ölçülür): AC-T1, AC-T2, AC-T3, AC-T4 (MDM WP kısmı: kabul şartı, AC-T3'teki yeni MdmService tüketici okuma
biçimi testinin sabotajıyla birlikte geçmesi ve var olan MdmService testlerinin değiştirilmeden geçmesidir; AC-T4'te adı
geçen var olan tüketici testleri de değiştirilmeden koşulur ve sonuçları MDM WP kanıtına "regresyon dumanı; uyumluluk
kanıtı değildir" diye yazılır), AC-T5 ve (rev 2026-11-19, eski kayıt aktarımı ve sayım betiği) AC-T6…AC-T13 ve (rev
2026-12-02b, hazırlık kapısı) AC-T14. AC-T4 (takip
kısmı: tüketici sonuçlarının sahiplerinin kanıtına bağlanması ve gövdeye `approvalStatus` koyan tüketici testleri) bu
dilimin kabul şartı değildir; Consumer-test follow-ups (owners, not this amendment) bölümünde takip edilir ve TRM-14
kapanışının şartı olarak kalır. Tek dilim olduğu için onay satırı `note` alanında `whole_pack=<WP>` taşır (onaylayanın
kararı); kod (rev 2026-11-06, MDM sahibinin 2026-11-06 kararı) MOD-0126 DL-1'e bağlı değildir: ayrı ve önce gelen bir MDM
WP'sinde, yalnız Change (additive only) bölümündeki izinli yollarda (rev 2026-11-19: MdmService dosyaları ve iki betik
yolu). Canlı sırası Delivery bölümündedir: DL-1 önce birleşir, FU-RCS-15 ile aynı sürümde canlıya çıkar, sayım canlıdan
önce ve sonra koşar. D9/2 ön şartı (Delivery bölümü): Treasury yarısı
karşılandı (MOD-0126 `ready-for-dev`, onaylı, 2026-11-06); MOD-0220 yarısı yalnız bu sürümün CT-APR-01 onay satırıyla
karşılanır — o satır main'de değilken kod yazılmaz. D84/4 / D97/5 tutuşu (Delivery bölümü): tutuşu koyan Ali (MDM
sahibi) bu sürümün onayıyla kaldırdığını onay notunda ya da yeni bir karar kaydında yazana kadar tutuş sürer (kule işi,
açık).
