# MOD-0231 Signal Minimum Scope — future work request candidate

> 2026-12-22: Bu adayın sonraki teknik hazırlığı [MOD-0231 hazırlık sonucu](../pvg-next-preparation-2026-12-22/MOD-0231-DL1-PREPARATION.md) içinde tamamlandı ve bağımsız belge kontrolü UYGUN geçti. Bu bağlantı normal READY/istem, paket onayı veya kod GO değildir; aşağıdaki tarihsel adayın sınırları korunur.

**NON-DISPATCH / CANDIDATE — 2026-12-21.** Artifact status is preparation only. This is not a real READY prompt,
registered WP, pack approval or Root code GO. Model/effort inherited; actual values unknown/unmeasured.

| Normal dispatch binding | Value |
|---|---|
| Registered WP ID / queue row | TBD — do not invent |
| Exact ExpectedHEAD / clean worker tree | TBD — source pin below is not ExpectedHEAD |
| Worker branch / worktree | TBD |
| Single writer / reservation | TBD — must be measured before dispatch |
| Worker model / effort and actual measurement | TBD / unknown-unmeasured |
| Final candidate reviews / HIGH pack approval / prompt gate | Formal UYGUN: docs/records/reviews/MOD-0231/2026-12-21-b5a0eec6-formal-02.md; independent HIGH UYGUN: docs/records/reviews/MOD-0231/2026-12-21-b5a0eec6-high-03.md. Version-bound human pack approval and prompt/dispatch gates absent; no code GO |
| Separate Root code GO | Absent |

Canonical pack target: `execution/domains/pharmacovigilance/module-packs/MOD-0231-case-processing.md`.
Candidate exact SHA-256: `b5a0eec6b9865b6c5175bed1a010196787ac7165ed4a402a6c2058a8a645c12c`; source base is
`db64dde64ec7f7a0f4681fa1ea0c61a32adaa751`, base SHA-256
`87d91089855ee1d1dbf38c89143d752198950cb3f06cf387accfd799c8d0203c`.
M104-OWN/GAP/GATE proposal acceptance is the committed decision record cited in PACK.md at
`db64dde64ec7f7a0f4681fa1ea0c61a32adaa751`, SHA-256
`ef8ac83a14fe26f682614cfa461e38c0c5a7ac3a41f3b3cf49565d3a924a0518`; it is not this candidate's formal approval.
Kapsanan dilim: only the existing Signal Minimum Scope contract/test preparation boundary under MOD-0231 Case
Processing. The candidate's pack-local DL-1/DL-2/DL-3 proposals partition this same scope: first mapping,
then only necessary metadata contracts, then production-contract boundary tests. The first deliverable here is
DL-1 field-mapping preparation only; this prompt does not dispatch all slices. A future contract/test worker needs
its separately selected subset of DL-2/DL-3, exact normal prompt and all gates. No FU or registered WP is assigned;
plan capability identifier and MVP row were not supplied (`plan kimliği yok` / `plan satırı yok`).

## First deliverable: field mapping, no code now

Read the pinned 5 Domain and 12 Application files, two existing tests and test csproj. Do not scaffold these again.
For each planned requirement (Case Processing Trace, Evidence Pack Requirement, Signal Handoff Summary), produce
one table with required metadata, existing path/symbol/field, producer/consumer, sensitivity, authority, source pin,
missing information and concrete reuse/new-type recommendation. Separate source facts from proposals.

Starting evidence (not a coverage conclusion): PvgCaseProcessingSuccessMetadata has Operation, RequiredPermission,
ActorKind, HasCorrelation; PvgCaseProcessingResult has Outcome/ReasonCodes/Metadata; CaseProcessingMetadataSummary
has CaseProcessingId/Status/LifecycleState/HasAssessment/IsSignalMinimumReady. SafetyCaseMaster retains internal UTC,
assessment and upstream reference; its internal fields are not an approved exposed summary. EvidenceCompletenessDecision
is an allow/deny decision and Mod0230HandoffReference.EvidenceLinkReferenceIds are references; neither is an evidence
requirement catalog or evidence-pack assembly proof. SignalMinimumAssessment.SignalHandoffSummary is PHI-class free
text; do not reuse it as safe handoff metadata. Current ready metadata proves no queued/accepted downstream handoff.

Concretely recommend reuse for case reference/status/lifecycle/readiness and operation/result metadata wherever
requirements match. For unresolved trace UTC/reference, evidence requirement identity/missing-pending-denied semantics,
and bounded downstream handoff fields, document the exact unmet requirement first. Recommend only the minimum of
these conditional new types justified by that mapping; recommend zero if all are covered. Do not invent clinical
values, evidence completeness policy, audit issuance, workflow acceptance or operational consumer agreement.
AT technical/delivery role and consumer owner review the recommendation; QPPV resolves clinical policy separately.
TBD person names do not stop this non-operational preparation.

## Conditional future scope ceiling — no current write permission

- `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingTraceMetadata.cs`
- `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgCaseProcessingEvidenceRequirement.cs`
- `services/Diten.PvgService/src/Diten.PvgService.Application/CaseProcessing/PvgSignalMinimumHandoffSummary.cs`
- `services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/PvgCaseProcessingHandoffBoundaryTests.cs`

The first three paths are conditional, not three mandatory new types. Proposed symbols match their filenames:
PvgCaseProcessingTraceMetadata (safe operation/reason/UTC/reference only), PvgCaseProcessingEvidenceRequirement
(metadata requirement only), PvgSignalMinimumHandoffSummary (safe case/lifecycle/readiness only).
The fourth is a conditional test consuming actual production contracts; no duplicate implementation in tests.
If reuse still needs a test, propose only that fourth path and its exact assertions; no empty new types.
If mapping requires any existing file/csproj/shared-contract edit, stop and propose its precise scope to CT. Do not
silently add it. This request itself implements none of these files.

## Future validation plan after real gates

Map all 16 assessment fields against the existing pack; preserve v0.1 upstream reference and server-only tenant/
correlation authority. Reuse existing tests as regression inputs, distinguishing what each actually forces.
Propose explicit per-path negative checks for missing/denied permission, field policy, workflow, evidence,
upstream handoff and correlation; PHI/PII/free text absence and cross-tenant invisibility must exercise production
types. Guards supplied by fixtures are not accepted operational adapters. Plan compiling scratch red/original green
checks for each changed protection; no test/build/sabotage was run here. Bind later results to final source hashes.
For prohibited surfaces, distinguish MOD-0231 additions/bindings from the existing MOD-0230-owned API/Gateway/Mongo
exceptions. Plan source-pinned change-set/composition inspection (source files, project inputs/references and
registration/route/config/persistence bindings reaching CaseProcessing), plus separate scratch refusal controls
for a forbidden MOD-0231 surface/file and a forbidden composition binding. Retain the original baseline with
legitimate MOD-0230 infrastructure as positive control. Application type-name scanning alone cannot prove this.
Any checker or source/project write beyond the same four paths requires a separate exact-path proposal; no code,
fixture or check is written now. No new AC semantics or evidence-completeness/clinical behavior is set by this plan.

## STOP

No API/host/controller/Program, Gateway, frontend/settings, Mongo/persistence/repository, seed/grant/catalog, jobs,
AI, integration, audit append, permissive adapter, export/archive/void/delete/bulk-delete. No other pack/domain,
rule, queue, approvals or reviews edits. MOD-0232 coded terms and MOD-0234 hypothesis/evaluation remain theirs;
MOD-0031 evidence, MOD-0021 audit, MOD-0023 workflow and MOD-0019 field policy remain external authorities.
No runtime, E5 or actual handoff success claim. No install, build/test, git write, GitHub/Drive or external message
in this candidate task. Later implementation requires a separately completed normal prompt with exact bindings,
reviewed final pack/HIGH approval, measured prompt/registered dispatch gate 0 and separate Root code GO.
