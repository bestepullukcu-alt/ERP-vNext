# PVG — discovery disposition for two existing draft refreshes

2026-12-22. Preparation only. Source HEAD 46f92530587a3d9c369e28f4cd64afbf8dbce119; origin/main 9b106218ba07e772fb16e1fa325435f31a4da1ab is already an ancestor. Own CT branch chore/ct/pvg-ct-01 was clean. No PR/main merge or new worker execution is authorized.

Normal discovery ran once per query with the unchanged Git-LF producer (SHA256 72d27f77dcf4aa6c40cf6bd6c44808fe79b15c9911f4cae835da637e0763368f), explicit CT checkout, and existing bundled Python/openpyxl 3.1.5. Actual exits 3, stderr empty; actual --check-report exits 0. All non-ref lines were read before saving; all 696 ref identities were retained and counted, not individually semantically audited. Windows transport was normalized to the producer's canonical LF representation, preserving its report hash. Report files and INTEGRITY.json retain exact bytes and results.

The previously pinned runtime 26.1218 executable no longer existed: its attempted startup did not invoke the producer. Read-only load_workspace_dependencies located the already bundled 26.1221 runtime. No download, installation, dependency modification or producer-source change occurred. This is a startup-path correction, not a discovery rerun to obtain a preferred result.

| Finding | Disposition |
|---|---|
| MOD-0231 Blueprint, canonical registry and pack | Existing parent Case Processing. Refresh its existing NON-DISPATCH draft; no new MOD/FU/WP/AC or alternate implementation. |
| MOD-0232 Blueprint, canonical registry and pack | Existing parent MedDRA Coding. Refresh its existing NON-DISPATCH draft; no new identity. |
| Historical draft/TBD headers across refs | Preserve historical evidence. Current CT packs have owner AT, status ready-for-dev, build_gate open, operational_runtime_gate closed; approval_status absent. Header status and role proposal acceptance do not supply version-bound human/code/dispatch authority. |
| hr-case-management fuzzy gateway match | Unrelated HCM controller, services/Diten.HumanCapitalService/src/Diten.HumanCapitalService.Api/Controllers/Hcm/HrCaseManagementController.cs, route api/hr-case-management. Not a PVG route; no HCM/gateway writes. |
| PVG-M1-01 and PVG-M1-04 / PVG-M1-05 | Existing preparation parents remain INSPECTION_REQUIRED. No queue/registry/approval-ledger writes or invented dispatch status. |

Single next preparation scopes: MOD-0231 narrows the existing draft from completed static field mapping to a conditional producer-only output/metadata boundary-test brief, zero new production types and no consumer agreement inference. MOD-0232 narrows its existing draft to the first 19 context cells in the existing in-memory-service test file; other 62 planned cells remain deferred. Technical authors work separately, followed by separate independent document checks. These are document scopes, not product test execution authorization.

The prior static mapping, boundary baseline, consumer comparison, 81-cell catalog and test-shape preparations at docs/roadmap/plans/pvg-next-preparation-2026-12-22/ remain source material, not runtime or stakeholder acceptance. Full source binding for refreshed drafts follows this discovery commit.

Limits: 339 distinct domain trees, 418 pack paths, 931 header blobs; neither all scopes nor all ref semantics were audited. Unfetched/later-pushed, other-machine, dirty and unregistered work remain unseen. Raw fetch-mtime 2026-11-20 label is retained; it is not today's network timestamp. Current remote main observation is a separate fetch fact. Discovery integrity is not freshness/dispatch approval. Generated task-label trailing whitespace is retained for report integrity and excluded from prose-only whitespace checks.

Auth is not a preparation dependency; no CI retry or new Auth wait. Product/test/checker/scratch/build/restore/install/runtime work, pack/domain changes, push and PR/main merge are not performed by this record. Persons/QPPV/QA remain TBD; existing operational and clinical gates remain closed. Root only records/disposes/pins; delegated agents author technical drafts.
