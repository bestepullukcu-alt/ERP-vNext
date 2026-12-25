# MOD-0231 DL-1 — bounded preparation

PREPARATION / NONDISPATCH, 2026-12-22. Source 2aa0168a2cf0cf49820f58d85aba442e4d5f749b. Source is not ExpectedHEAD. Requested model/effort inherited; actual unknown/unmeasured. No code/tests/build/restore/install/runtime, clinical values, licensed data or operational acceptance.

The single next recommendation is to review FIELD-MAPPING.md with AT technical/delivery role and MOD-0234 consumer owner. Reuse current summary/result shapes and create zero new types unless an exact residual requirement is accepted. No whole-module completion or delivered-core claim. DL-1 is pack-local, not a registered WP/FU/MOD. Plan capability identity and plan MVP row were not supplied.

## Independent review questions

- Are all 16 assessment fields preserved as existing internal shape, with PHI/free text excluded from bounded output?
- Are five summary fields and result/success metadata reused without claiming clinical completeness, safe arbitrary strings, audit issuance or downstream acceptance?
- Are event UTC/reference provenance and evidence requirement identity/pending semantics explicitly unresolved?
- Does zero new types remain the minimum justified option? If not, identify the exact missing field/consumer requirement before selecting a conditional path.
- Are external authorities intact: MOD-0230 intake, MOD-0232 coding, MOD-0234 evaluation/acceptance, MOD-0031 evidence, MOD-0021 audit, MOD-0023 workflow, MOD-0019 field policy?
- Is every future source/project need within the four-path ceiling? If not, return an exact-path proposal; do not silently broaden it.

## Existing test source and limits

At the source commit, T/ means services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/. These were read, not executed.

| Source symbol:line | Existing assertion | Limit / future residual |
|---|---|---|
| T/PvgCaseProcessingContractTests.cs:Command_and_query_contracts_do_not_accept_client_tenant_id:24 | No top-level TenantId property on listed command/query/input types | Does not verify runtime middleware/JWT or server context trust. |
| Same file:Mod0230_handoff_v01_shape_stays_build_test_only_and_has_no_client_tenant_id:46 | Six-property v0.1 shape | Shape only; no operational v1 handoff acceptance. |
| Same file:Missing_mod0230_handoff_blocks_without_sensitive_echo:92 | Validator null handoff → fixed Blocked reason | Not live source/owner acceptance. |
| Same file:Missing_tenant_actor_permission_and_correlation_fail_closed:111 | Missing contexts, invalid correlation rejected | Primarily ValidateAcceptHandoff; not all public service methods/branches. |
| Same file:Missing_field_workflow_and_evidence_guards_fail_closed:132; Denied_guard_decisions_block_without_sensitive_echo:147 | Null/denied guards rejected | Caller-supplied Allowed fixtures are not enabler adapters. |
| Same file:Assessment_validation_requires_minimum_fields_without_echoing_values:171 | Nine required nonempty fields | Not controlled clinical taxonomy or all field-policy rules. |
| Same file:Runtime_infrastructure_contracts_are_absent:231; Archive_void_export_delete_and_bulk_delete_contracts_do_not_exist:67 | Assembly type/enum-name fragments | Not source-file absence, project references, DI/endpoint/route/config/persistence binding proof. |
| T/PvgCaseProcessingApplicationServiceTests.cs:Accept_handoff_validation_runs_before_mutation:24; Denied_guards_block_accept_before_mutation:70; Missing_correlation_blocks_accept_before_mutation:86 | Local service blocked accept/no case creation | No live service or remote dependency. |
| Same file:Update_assessment_validation_and_guards_block_before_mutation:101; Update_assessment_then_mark_ready_mutates_only_after_guards_pass:123; Mark_ready_without_assessment_fails_closed_before_ready_mutation:145 | Invalid/denied update and ready-without-assessment blocked; local happy path changes metadata | Not complete Cartesian guard coverage or clinical readiness/consumer acceptance. |
| Same file:Cross_tenant_read_and_write_do_not_leak_existence:163 | Other tenant update/get → NotFound; list empty | Class-library result, not measured HTTP 404. |
| Same file:Read_metadata_requires_context_and_guards_before_returning_results:183 | Selected missing/denied read cases return empty | Need complete per-method negative matrix if later implemented. |
| Same file:Runtime_infrastructure_types_remain_absent:212 | Application assembly type-name fragments | Same source/composition limitation. |
| T/Diten.PvgService.CaseProcessing.Tests.csproj:ProjectReference:20/21 | net8 test project references actual Application + Domain | SDK default compile inputs currently include new .cs under project; do not edit csproj merely to add test. Actual future gate must inspect imported/custom inputs. |

## Concrete future boundary-test plan — not executed

Only conditional future test path: services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/PvgCaseProcessingHandoffBoundaryTests.cs. Consume actual production records, validators and application service. Do not copy guard/projection implementation into a fixture.

1. Exact output shape: serialize actual production query/mutation results after valid local accept → assessment → ready. Assert five summary properties, bounded result/success properties, correct case reference/status/lifecycle/presence/readiness; assert no tenant, actor ID, raw correlation, raw upstream IDs, internal UTC, assessment object, narrative, notes or PHI SignalHandoffSummary. Set unique synthetic sentinel in every string assessment field, including regulated-safety fields, so exclusion is meaningful. Assert the service-produced fixed operation/permission values. Deliberately tainted ActorKind/reason factory strings expose the current value-provenance limitation; do not claim sanitization or invent a passing assertion. Any necessary producer/validator fix needs separate exact-path scope.
2. Per-public-method matrix: AcceptMod0230Handoff, UpdateSignalMinimumAssessment, MarkSignalMinimumReady, GetByIdMetadata, ListMetadata. For each, independently set missing and denied permission, field policy, workflow and evidence decision; missing tenant/actor; missing and invalid correlation. Assert fixed expected reason and Blocked; mutation methods produce no changed observable case metadata, queries empty. Snapshot metadata using a separately authorized read before/after each rejected mutation. For accept, assert null case ID and no added item; for update/ready assert prior status/lifecycle/HasAssessment/ready unchanged. Existing two test files remain regression inputs.
3. Upstream: null reference, each blank required v0.1 string, default ReceivedAtUtc and empty EvidenceLinkReferenceIds must block accept without result echo. Do not assert an individual nonempty link is accepted evidence, UTC normalized, same-tenant upstream ownership verified or operational v1 available: existing local validation does not establish those. No extra client TenantId field.
4. Evidence missing/denied: null evidence decision → EvidenceCompletenessRequired; false → EvidenceCompletenessDenied, separately per public method. Empty link list → Required only in accept. No separate pending producer exists: record pending-case test as awaiting owner contract, not a fabricated passing case. When approved pending semantics exist, require independent pending fixture and fixed expected state; it must never advance readiness/delivery unless explicitly approved. Changing production guards to model pending is outside current write authority.
5. Tenant: valid tenant B contexts and otherwise allowed guards cannot read/update/mark-ready tenant A record; class-library NotFound and empty list, no foreign case metadata. Query filters remain server-context driven. Do not call this measured JWT/HTTP isolation.
6. Ready is not delivery: after local accept/update/ready, assert summary status and lifecycle equal SignalMinimumReady; neither Queued nor Accepted enum state. No endpoint, sender or workflow dispatch invented. A property asserting HasAssessment must not assert clinical correctness.
7. For each actually changed protection after future gates, compile isolated scratch mutant that removes/bypasses that specific production protection, keep same production-consuming assertion, record compiling RED; restore original source and record GREEN. For output shape, add forbidden projection field; for permission/field/workflow/evidence/correlation, bypass one relevant branch; for tenant, bypass point/list filtering separately. Do not execute now. If any mutant cannot be represented or check cannot discriminate, report inconclusive. Bind final original/mutant hashes, exact test and raw result. No implementation mirrored solely inside tests.

## Separate source and composition proof plan

Baseline: source 2aa0168a2cf0cf49820f58d85aba442e4d5f749b. Legitimate MOD-0230 build/test API/Gateway/Mongo infrastructure remains the positive control. MOD-0231 gains no exception from sharing PvgService.

Inspect and record each changed path/symbol/owner plus project compile inputs/references/imports, registration and call chains, endpoint/route/config/persistence bindings reaching CaseProcessing. Follow aliases/direct references as well as names. A broad service-wide absence claim and Application type-name scanning alone are insufficient.

Separate negative controls in isolated scratch source fixtures after real authorization:
- Surface/file refusal: add a MOD-0231 controller/Program/settings/repository/job or equivalent prohibited source file. The relevant source-boundary check must refuse, including a file not compiled into Application.
- Composition refusal: retain existing MOD-0230 infrastructure, add a DI/endpoint/route/project/registration or persistence binding reaching MOD-0231 without a suspicious new Application type name. The composition check must refuse.
- Positive control: unchanged baseline, including legitimate MOD-0230 infrastructure, remains accepted. Restore after each independent mutation; record baseline/original/mutant source hashes, inspected ownership/binding and checker result. Compiled checks need compiling RED/original GREEN; static refusals remain static evidence.

This author only performed a narrow read-only CaseProcessing-name search in service csproj/Program/DependencyInjection and gateway/frontend source. No matching service composition binding appeared; a frontend MOD-0230 UI test regex mentioned CaseProcessing. This is a search observation, not full absence proof. No checker, fixture or source/project edit is written. If a checker/custom compile input/shared file outside the four paths is needed, stop and present exact path/body/owner scope to CT.

## Open decisions and normal gates

Technical/content: AT + MOD-0234 consumer review of this mapping; UTC event/reference provenance and exposure; MOD-0031 requirement identity/item state/port availability/pending vocabulary; controlled metadata-string sources; sensitivity/field-policy acceptance. QPPV retains clinical semantics; no clinical values supplied.

People: AT is a role label, not a person/GitHub account. QPPV/QA/delegates and consumer/enabler persons remain TBD. Person names do not block this bounded non-operational preparation; operational signatures/acceptance remain absent.

Normal gates: independent review of this preparation; exact version-bound human pack approval, registered WP/queue binding, normal prompt/dispatch gate, measured clean single writer branch/worktree and ExpectedHEAD, selected/measured model/effort and separate Root code GO remain absent/TBD. Formal/HIGH UYGUN records for pack b5a0eec6… exist; they are not human approval or code GO. No READY, WP, approval row or passed normal gate is invented. Future DL-3 may follow DL-1 directly if zero types accepted; otherwise only separately gated necessary DL-2 subset first.

STOP: no host/API/controller/Program, Gateway, frontend/settings, Mongo/persistence/repository, seed/grant/catalog, jobs, AI/integration, audit append or permissive adapter; no export/archive/void/delete/bulk-delete, other module/domain/rule/queue/ledger change. No runtime/E5/delivery/clinical/license claim. No install/build/test/git write/push/PR/merge.

