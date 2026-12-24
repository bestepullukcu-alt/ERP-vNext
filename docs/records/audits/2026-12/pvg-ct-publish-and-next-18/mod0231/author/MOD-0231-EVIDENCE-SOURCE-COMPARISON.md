# MOD-0231 — evidence source comparison

2026-12-22 · PREPARATION / NONDISPATCH. Source S=`4eb76a8de2eca2708c926ccec1cb44bad93a46c4`; S is not ExpectedHEAD. Requested profile inherited Codex; actual model/effort unknown/unmeasured. This is a read-only source comparison, not an adapter, evidence acceptance decision, clinical policy, test result or dispatch prompt.

**Recommendation — not an owner decision:** keep existing PVG references and local decision shape for their current bounded purposes; add zero production types. Actual MOD-0031 retrieval can supply link/document observations. It does not itself supply the requirement catalog or authorized completeness/provenance decision that PVG still needs. Obtain that exact owner contract before selecting any conditional EvidenceRequirement type or conversion.

This adds the actual Platform source chain to the existing [field mapping](MOD-0231-FIELD-MAPPING.md), [next decisions](MOD-0231-NEXT-DECISIONS.md) and [MOD-0234 consumer comparison](MOD-0231-CONSUMER-REUSE.md). Their tables and the [conditional producer-output test brief](../pvg-governance-next-work-2026-12-21/MOD-0231-DL1-PROMPT-DRAFT.md) are not repeated or superseded.

## Source and authority boundary

The companion SOURCE-PINS.json records each S:path, Git blob, Git-raw SHA256, bytes, logical lines and actual read extent. Keys below identify those exact paths; a blob hash does not mean every line was semantically audited.

- PACK / DOMAIN: [MOD-0231 pack](../../../../execution/domains/pharmacovigilance/module-packs/MOD-0231-case-processing.md) and [PVG domain](../../../../execution/domains/pharmacovigilance/domain-config.md).
- EPACK / EDOMAIN: [MOD-0031 pack](../../../../execution/domains/platform-shared-services/module-packs/MOD-0031-evidence-linking-service.md) and [Platform domain](../../../../execution/domains/platform-shared-services/domain-config.md).
- PVG keys GUARD, VALIDATOR, SERVICE are under `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/`; HANDOFF and LIFECYCLE are under its Domain/CaseProcessing directory.
- Platform MODELS, REQUESTS, HANDLERS, STATE and ACCESS are under `services/Diten.Platform/src/Diten.Platform.Application/Features/EvidenceLinking/`. ENTITY, CONTROLLER, REPO, BASE and SCHEMA name their exact files in the pin manifest.

PACK:9–12,21–26,55–102 permits only bounded preparation; ready-for-dev/build-open/runtime-closed and owner AT do not supply approval_status (absent), version-bound human approval or Root code GO. PACK:233,252,261–272 still marks operational evidence/completeness approval blocked. AT is a technical/delivery role; persons/accounts, QA/QPPV and delegates remain TBD. DOMAIN:352–376 retains external evidence ownership and the non-operational boundary.

EPACK describes a partial backend slice. Optional EvidenceRequirement/EvidenceBundle ownership and general configured completeness aspirations are not concrete current records/contracts. Its current-slice open-items text places completeness in the consumer. ENTITY:15 independently says the aggregate does not decide completeness. EDOMAIN distinguishes evidence linking from document storage. SCHEMA is a real persistence collection/index manifest; it is not a PVG acceptance contract or proof of a module permission grant. No owner, service or catalog identity is invented from those sources.

## What the actual retrieval chain returns

CONTROLLER has `[Authorize]`; link reads use `platform.evidence.links.read`, separate from manage. It dispatches MediatR requests. This is source-level attribute evidence, not a measured JWT/HTTP authorization outcome. No gateway request or service process ran.

HANDLERS:468–486,507–560,579–591 and 620–646 first require resolved nonempty tenant context; NoTenant:41–42 returns 400/evidence_validation_failed. REPO inherits BASE GetByIdAsync, which combines Id with tenant+IsDeleted=false. Its object/reverse queries include the same ExecutionFilter. Thus an out-of-tenant ID cannot be retrieved through this selected repository chain; the handler emits the same link-not-found response as any unresolved ID. Runtime and alternate repository bindings were not audited.

| Selected read | Actual source behavior | Evidence limit for PVG |
|---|---|---|
| GetEvidenceLinkByIdQuery(Guid LinkId) | HANDLERS:586–591 returns 404/link_not_found or the DTO. Inherited by-id filter excludes soft-deleted rows; it does **not** require Status=active. | A resolved link may be removed. 404 does not identify whether a requirement item is absent, deleted, another tenant's or an unknown ID. |
| GetEvidenceLinksByObjectQuery; bulk QueryEvidenceLinksByObjectsQuery | Normalize module/type keys and trim ID; query ObjectRef. includeRemoved=false adds active status. Null ObjectVersion does not constrain to one object version. Bulk maximum 100 input entries; each distinct normalized requested ObjectRef gets one row, possibly empty; duplicate references coalesce (HANDLERS:490–560; REPO). | 200/empty is a retrieval result, not “required evidence missing” or a completed search against a requirement catalog. No PVG ObjectRef vocabulary or version selection is approved here. |
| GetEvidenceLinksByDocumentQuery | HANDLERS:628–646 checks document read access when controlled/external document resolves in this tenant; false returns 403/document_not_readable. If neither resolves, history links may still be listed. Reverse query returns active links, optionally by pinned version. | 403 is document-read denial, not an evidence-completeness verdict. Historical link presence does not establish an accessible/current/accepted supporting document. |

The controller's Layer2 comment is not substituted for implementation: selected object/by-id handlers do not call IEvidenceDocumentAccessGate; reverse-by-document does under the condition above. ACCESS delegates controlled-document decisions to MOD-0029 and checks the external view/admin authority. This comparison stops at that delegated authority; it is not a full security audit, a declaration that all queries enforce identical checks or a request to fix Platform.

MODELS:61–102 exposes Guid LinkId, ObjectRef `{Module,ObjectType,ObjectId,ObjectVersion?}`, DocumentId, optional DocumentVersionId, EvidenceTypeCode, status and computed current-document state. ENTITY describes controlled pinned document versions versus external SourceVersion snapshots. STATE can return unknown; missing register data does not become effective or superseded by guess. DocumentState/IsSuperseded observations are not PVG clinical sufficiency or evidence acceptance.

**Three distinct version concepts:** ObjectVersion is the owning object's optional version; DocumentVersionId/label is a supporting document's pinned version/snapshot; CurrentVersionId reports a document's present version. None is a requirement-catalog version. EvidenceTypeCode is membership in Global BRD `evidence-type` (MODELS:55–59; HANDLERS:245–261), not a requirement ID, minimum-count policy or requirement-version producer.

The DTO also contains DocumentTitle, Locator.Quote, SupportedSpans, LinkedBy and RemovalReason. It must not be copied wholesale into the PVG summary, trace or safe metadata. GUIDs and version fields likewise require approved reference exposure/provenance rules; their type alone is not a safe-payload guarantee. MOD-0019 field policy and consumer authority remain open.

## Where PVG currently stops

HANDOFF's evidence portion is an IReadOnlyCollection<string> EvidenceLinkReferenceIds; its other five fields describe intake/triage context. VALIDATOR:144–146 checks Count>0; it does not parse each string as Guid, retrieve a link, match ObjectRef/tenant/object version, reject removed links or evaluate requirements. Current string references are not proven aliases for Platform LinkId. SERVICE validates and uses its local case dictionary; its inspected methods do not call the retrieval requests above.

GUARD contains caller-supplied EvidenceCompletenessDecision of PvgCaseProcessingPortDecision(bool IsAllowed,string ReasonCode). VALIDATOR:111–126 maps null to fixed EvidenceCompletenessRequired, false to fixed EvidenceCompletenessDenied; supplied ReasonCode is not propagated by this check. True adds no failure. This local gate is neither an issuer/provenance record nor a catalog evaluation. LIFECYCLE EvidencePending is an enum label, not a pending decision producer.

Consequently, keep these distinctions without choosing a mapping: **missing decision port; unsuccessful link lookup; successful empty/filtered list; unreadable document; removed/superseded/unknown document observation; unmet business requirement; pending assessment**. No selected source converts these into one approved PVG outcome. In particular, do not turn unknown/empty/403/404 into Allowed, completeness or EvidencePending by convention.

The bounded EvidenceLinking entity, request/DTO, selected handler and resolver surface provides no requirement-catalog identity/version, required-item set, completeness decision issuer or pending contract. This is a bounded observation, not proof that none exists elsewhere in Platform, CRM, another branch or an unregistered source. Consumer-owned completeness in EPACK/ENTITY explains why link retrieval alone cannot close PACK:252.

## Minimum reuse and remaining owner decisions

Preserve existing internal v0.1 references and local fail-closed decision validation; create no new evidence type or Platform copy. A later owner-approved design may reuse actual retrieval observations, but this note selects no endpoint, adapter, object vocabulary, catalog, issuer or mapping. The existing conditional PvgCaseProcessingEvidenceRequirement remains unselected.

AT + MOD-0031 must establish the exact link-reference/ObjectRef and version/provenance contract available to PVG. AT with MOD-0031, MOD-0234 and QPPV must establish who owns the business requirement set, its identity/version and the authorized completeness decision; consumer-owned rules do not automatically assign all clinical rules to Platform. MOD-0023 participates in pending/readiness transitions; MOD-0019 controls exposure; MOD-0021 controls audit issuance. Actual people/delegates and QA/QPPV signoff remain TBD. These are open decisions, not an owner assignment made by this author.

[Root discovery/disposition](../../../records/audits/2026-12/pvg-ct-publish-and-next-18/discovery/DISPOSITION.md) retains existing MOD-0231 Case Processing and PVG-M1-01/PVG-M1-04 parents; no new MOD/FU/WP/AC or READY row. INTEGRITY records producer exit 3/check exit 0 and 696 refs. Author read discovery 1–55 plus integrity/disposition; did not rerun discovery/check-report or independently audit 696 ref semantics or open Blueprint XLSX. Hidden/later-pushed/dirty/other-machine/unregistered work and uninspected pack scopes remain outside this partial review.

Before implementation: independent preparation review, exact version-bound human pack approval, accepted exact scope/reuse decisions, registered WP/queue, clean single-writer worktree/ExpectedHEAD, selected/measured profile, normal prompt/dispatch gate 0 and separate Root code GO. This author wrote only the three authorized external documents; no product/test/checker/scratch/build/restore/install/runtime, foreign-domain write or Git mutation. Operational runtime stays closed.
