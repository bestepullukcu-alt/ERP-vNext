# MOD-0230 — Evidence-Link consumption preparation

2026-12-24 · DRAFT / NONDISPATCH. Source S=`6ff4349ca8d53f790b705c466da31b6621047316`; S is not ExpectedHEAD. Requested profile: inherited Codex; actual model/effort unknown/unmeasured. This is existing-module contract preparation, with no new identity, pack, WP, adapter or product decision.

**Recommendation — not approval:** retain fail-closed consumption; prepare the existing `PVG-MOD0230-EvidenceLink-v1` against the actual payload gap below. Do not infer a durable link or completeness from a successful boolean gate.

Sources: [APP](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftApplicationService.cs), [REQUEST](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgEvidenceLinkRequest.cs), [PORT](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/IPvgEvidenceLinkPort.cs), [DECISION](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgPortDecision.cs), [DENY](../../../../services/Diten.PvgService/src/Diten.PvgService.Infrastructure/RegPvBase/DenyAllEvidenceLinkPort.cs), [API](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgCaseIntakeTriageEndpoints.cs), [VALIDATOR](../../../../services/Diten.PvgService/src/Diten.PvgService.Application/RegPvBase/PvgIntakeDraftValidator.cs), [MAPPER](../../../../services/Diten.PvgService/src/Diten.PvgService.Persistence/PvgIntakeDraftDocumentMapper.cs), [HOST](../../../../services/Diten.PvgService/src/Diten.PvgService.Api/PvgServiceApiHost.cs), [PACK](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md), [DOMAIN](../../../../execution/domains/pharmacovigilance/domain-config.md). Exact Git/disk pins and read extents accompany the [proposed future sidecar](../../../records/audits/2026-12/pvg-field-evidence-preparation-29/evidence-author/SOURCE-PINS.json); that target does not exist at S.

## Actual call and payload

These are source paths, not executed calls. Earlier denials prevent reaching later steps.

| Path | Order before evidence; action afterwards |
|---|---|
| Create | Tenant → actor/correlation/permission → shape/field validation → field policy → conditional evidence → store Add. CaseId is **null** at evaluation; the store allocates the draft ID later. [APP:49–123] |
| Update | Same initial guards → field policy → tenant-scoped lookup → editable-state/reporter-link checks → conditional evidence → expected-version check → build/Replace. Evidence evaluation precedes version conflict detection. [APP:136–263] |
| Triage / Route | Tenant → context/permission → validation → tenant-scoped lookup → field policy → workflow → evidence, if execution reaches it; no reference-collection predicate here → lifecycle mutation/Replace. [APP:266–455] |
| Detail / List | Tenant/context/permission and field policy → scoped store reads; neither method calls Evidence-Link. Detail returns stored references; list returns summaries. [APP:458–557; API:536–568] |

All four mutation call sites use the same helper: `PvgEvidenceLinkRequest(Operation, TenantId, CaseId, ActorId, null, null)`. Thus **EvidenceReference and EvidenceText are always null**, including when body references triggered evaluation. Update/Triage/Route use the command IntakeDraftId as CaseId. Actor/tenant come from command context, not those body references; API:628–682 derives them from matching tenant header/token claim and authenticated subject. Correlation, expected version and the collection are absent from this port request. [REQUEST:5–11; APP:609–622]

PORT returns `PvgPortDecision(IsAllowed, IsSatisfied, ReasonCode)`. Only both booleans true permit continuation; otherwise the reason blocks. There is no returned link ID, durable receipt, issuer or approved assessment version. DENY returns false/false with `EvidenceLinkUnavailable`, without persistence. HOST:115–120 registers it only under `UseNonProductionAdapters`; earlier DenyAll permission/field/workflow gates can stop first.

## Body collection and storage

Create/Update API-to-application mapping forwards `IReadOnlyList<string>? EvidenceLinkReferences`. Evaluation occurs **once** only if the collection contains any non-whitespace item; `null`, empty and all-blank collections skip it. Validation caps collection count at 20; this selected path does not parse each item as Guid or resolve its identity. [API:243–296,319–374; VALIDATOR:15,27–96,208–251; APP:785–786]

If other checks permit writing, shared BuildIntake uses `references ?? []`. Null therefore becomes empty; explicit empty stays empty. Update does not interpret null as “retain stored references”: either clears them on replacement. Non-null collections retain their entries without per-item trimming/filtering, including blanks. Mongo mapping copies the list both ways; this stores reference strings, not supporting documents or durable EvidenceLink records. [APP:795–855; MAPPER:63,88–98,122]

**Unproven mapping:** body reference strings, the port's singular EvidenceReference, handoff reference IDs and Platform LinkId cannot be treated as interchangeable. No inspected call connects them. Parsed Guid syntax alone would still prove neither tenant/object/version match nor document access, completeness, acceptance or issuer authority.

## Minimum future owner contract and evidence

PACK:1336,1358,1376,2829 requires MOD-0031's exact signed artifact/version, approver/date and exclusions; person/delegate remains TBD. It must bind reference meaning and cardinality, object/version and document-access semantics, Create's missing CaseId, requiredness per lifecycle stage, completeness authority, outage behavior and any separately approved durable pending state. No endpoint, object vocabulary, reason enum or pending adapter is selected here. Link issuer and TraceBundle issuer remain separate; retrieval completeness is not clinical acceptance.

Later evidence must bind actual producer/consumer versions and prove tenant/object/version rejection, document denial/removal/unknown states, missing/unavailable evidence blocking before commit, signed completeness decisions, no content duplication/PHI echo, link/unlink audit and correlation. Gate booleans and `PvgAuditIntent` are insufficient durable-link/audit proof. [PACK:2083–2096]

[Ali's acceptance](../../../records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md):33–36 accepts seven signature/role/dependency approaches, not actual signatures, adapters or E5. PACK revision 23 is ready-for-dev/build-open/approval-approved for its narrow ACL transition; operational runtime remains closed. DL-5 remains frozen pending FU03 DL-3…DL-6 closure and Ali's permission. [PACK:1–45; DOMAIN:7–13]

**Partial inspection:** the [older MOD-0231 comparison](../pvg-next-preparation-2026-12-22/MOD-0231-EVIDENCE-SOURCE-COMPARISON.md) reports Platform retrieval at another S; it is context, not MOD-0230 integration proof or today's full MOD-0031 audit. No full Blueprint/696-reference, operational or clinical audit, discovery, build/test, runtime, API or network work ran. Beste's MOD-0231/0232 HIGH approvals remain pending; no code GO, queue/approval change, push, merge or PR is supplied. Root retains the #568 merge-before-push boundary and one eventual combined PR.
