# Test: R5 source iteration02 — dar kaynak düzeltme GO

2026-12-03 Asia/Baku. Root yalnız aşağıdaki bounded source-only düzeltme için SOURCE_REPAIR_GO verir. Önceki exact source01 ve olumsuz incelemesi immutable ham pakette korunur. Canonical v1.3 görev/metot/owner, API/resource/bütçe ve kabul şartı değişmez. Aynı kaynak hazırlığı fazındaki düzeltmedir; yeni WP/READY/dispatch veya runtime izni değildir. Kuyruk IN_PROGRESS değişmedi.

```json
{
  "utc": "2026-12-03T09:04:10.173603+00:00",
  "issuer": "/root PVG CT",
  "decision": "SOURCE_REPAIR_GO",
  "phase": "SOURCE-PREPARATION-ONLY iteration02",
  "work_package": "WP-0230-DL12-ACL-NEG-01-R5",
  "control_parent": "6559d31ea4a8ad983bfda30dacd2c961e7d72779",
  "canonical_prompt_sha256": "4163eb832f1eab400e8c96e6e762346cab950b657a713d367784280d8bbbd15f",
  "source01_manifest_sha256": "173c512311faf65983ce95e0d75869151273abe8e4a5b46c1e60d3806ff4a10a",
  "source01_archive_sha256": "ae01a595ebd1980d0e849dda9660611d1aa3d34d725bf6f50ffd1425ff54b64a",
  "author": "/root/pvg_r5_source_author_01",
  "approved_repair_items": [
    "F1",
    "F2",
    "F3",
    "Root-C2"
  ],
  "allowed_existing_file_edits": [
    "Driver.cs",
    "TLAdapter.cs",
    "observe-case.ps1",
    "run-matrix.py",
    "source-manifest.json"
  ],
  "other4_source_files_unchanged": true,
  "repair_brief_sha256": "e8ba965717327527f6dc990448bdabba9b38f115da3bd1afcdcf4bdb35ea153d",
  "full_source_review_and_Root_adoption_required_again": true,
  "build_runtime_measurement_productmerge_push_PR_mainmerge_GO": false,
  "same_approved_method_API_resource_budget_acceptance": true,
  "queue_remains_IN_PROGRESS": true
}
```

## Yazara tam bounded brief

```text
PVG R5 SOURCE-PREPARATION iteration02 — canonical v1.3 prompt/method unchanged; same author resumes. Requested model/effort inherited, actual unknown unless measurable. This is source-only repair, not a new method/WP or build/runtime permission.
First immutable source01 manifest173c512311faf65983ce95e0d75869151273abe8e4a5b46c1e60d3806ff4a10a; full source ZIP83712B/ae01a595ebd1980d0e849dda9660611d1aa3d34d725bf6f50ffd1425ff54b64a preserved. Canonical prompt35776B/4163eb832f1eab400e8c96e6e762346cab950b657a713d367784280d8bbbd15f and normal inputZIP5737501B/ea8a0d35e7f3ea5aa5da6502bbd155f0cba0336f315acad449816acfe4b37665 remain exact. Re-read/recheck those pins and full first report + proof and Root disposition/GO before editing.
Only existing author-owned V/vt-launcher-source-preparation-03/Driver.cs, TLAdapter.cs, observe-case.ps1, run-matrix.py, source-manifest.json may change. Three csproj and JobInterop.cs must stay byte-equal to source01. Exactly9 total files; no helper/parser/report/temp/new output files, no Git/W/R/O4 writes. Root controls/archives immutable. Source01 is now archived; iteration02 may edit these five own files in place after checking all9 baseline pins. Do not modify original sourceZIP/report/proof/freeze.
Repair all four items in one coherent source delivery:
F1: STOP and final PID success must share one explicit linearization/lock protocol. No IPC wait under hostGate. Post-send final state/stopped/deadline/creator handle/H alive recheck; STOP ordered first rejects success. Do not claim physical scheduler/kernel atomicity.
Root-C2 (author+reviewer agree): preserve actual responsive normal stop, not immediate Environment.Exit98/unconditional J kill. Lock STOP, fail pending callback, request only one cancellation AbortTestRun, allow owner EndSession/finally within existing remaining pay. O must give responsive shutdown its existing cleanup opportunity before normal full-CIM/native/retained Stop-Owned. Private J emergency for incomplete preaccept identity, D/pipe loss, vendor hang or original deadline; never old H creator pre-CIM kill/PID reopen/debugger/ancestor Job. A blocking Abort/EndSession cannot extend existing deadline. STOP/unknown/crash/incomplete receipts remain98, not cleanup PASS. Merely moving EmergencyStop is insufficient; actual source ordering must allow responsive shutdown.
F2: use selected DIRECT FULL BODY route. Canonical74/normalZIP/prompt + future freshR5manifest/matrix/config/GO are current authority. Keep old67 ordered pairs/count/digest from full canonical R4-PREPARATION-INPUTS metadata; do NOT claim missing old stdout raw was reverified. Actual six full reader/environment bodies and four F canonical bodies close F/G4/current product; preserve real current546input measurement,21ancestor,exact env/tools/dependencies/cache/portable_metadata/current source/PE-PDB/TRX/classifier/RAWrestore/fixture/identity/cleanup guards. Old stdout/R3/R4phase/d0be/failure raw pointer lists remain honest historical provenance, not unconditional live-open/reconstruction/runtime authority. No missing-file skip/fallback. Closed canonical member selection/pins must be explicit. Manifest maps every retired file-open check oldrole->actualnewassurance or history-only->claim no longer made. Do not silently drop a real acceptance guard; if concrete role cannot be preserved STOP and explain.
F3: all fresh output/worktree/path-delta targets and deny roots get one Windows canonical absolute/case-insensitive comparison before FIRST mkdir/write. Normalize or reject relative/.. aliases; parent/child/uniqueness/reparse checks and all later writes use same canonical paths. O's later GetFullPath refusal is insufficient. Source-only verify with inert stdlib path counterexamples/AST (never invoke prepared runner or touch a target directory).
No native/API/SDK/compiler/Roslyn/Add-Type/assembly/process/job/CIM/TCP/FSW/IPC/test/classifier/probe/build/restore/install/cache/globalACL/ports/privilege/tenant/data action. No new native/API/helper/resource/budget/waiver/acceptance change. Original300s/420s/readiness30+10/gap5000/Kill3000/cleanup10s/streams10000 preserved. Only file/hash/diff/JSON/XML/Python ast.parse/built-in PowerShell Parser AST and static source reasoning. No prepared import/exec/py_compile. No new parser program.
Manifest still hashes8source files only, own SHA outside Root freeze. Add precise F1/F2/F3/RootC2 closure map, consumer8+guard parity, retired historical roles and static checks. Future files/hashes not invented. Whole rewritten exact FULL9files must independently review+Root adoption again; original report remains UYGUN DEĞİL. Root must separately issue concrete build/runtime/measurement GO later. Same method scope does not require repeated human approval.
First PREFLIGHT_OK/BAŞLADI; report concrete progress. Complete source-only repair or report actual scoped blocker. Final provide exact9 byte/SHA, all source changes, parse results/unmeasured API/runtime and changed manifest SHA; then leave files stable for Root freeze02.
```
