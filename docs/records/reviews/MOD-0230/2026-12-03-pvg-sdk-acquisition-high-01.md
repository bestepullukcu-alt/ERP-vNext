POLICY-REVIEW-START — PRECHECK PASS

# SDK acquisition command04 / prompt v1.0 independent HIGH review

Verdict: **UYGUN DEĞİL**. Open findings: **critical 0 / blocking 1 / other 1**. The exact prompt is reviewable; the separate machine record is honestly rejected. This review grants no acquisition, SDK, build, native, runtime, test, measurement or acceptance permission.

Reviewer: `/root/pvg_sdk_acquisition_high_01`, independent of command author `/root/pvg_sdk_acquire_operator_01`, gate scaffold author `/root/pvg_sdk_gate_prep_01`, and final packager PVG CT Root. Requested model/effort inherited, HIGH review requested; actual model/effort unknown/unmeasured. Only the neutral request and exact ZIP were used. No author/peer exchange, live repository/Git/SDK, web or prior verdict was used as decision authority.

## Pin verification

- Request: 4073 B, SHA256 `99b49be786e655533cf1ad2accdc96d16a0eb2d2d7a5902b880f3b969a2b100f`.
- Outer ZIP: 6264883 B, SHA256 `3c33825c405851d11cee887996c7a6bea4aaefffc533ff17b20b31a825985048`.
- Outer MANIFEST: all 77 entries match; annex MANIFEST: all 116 entries match; no unmanifested entries apart from each manifest itself.
- All 74 source bodies match their Git blob SHA1. Using the archived production formula `scripts/prompt_gate.py:1172-1173` (newline-joined `path blob`, no final newline), canonical digest is `4c883bb62798193556983ca09a9701ed1a8df35b65a042c33c02ca948e3aa173`.
- Full command04: 43243 B, SHA256 `e47e9ac34b161d5627f34d1c24b4502ea359c5920f5a3f7a8b46805e96a60e9f`; exact bytes occur in the full prompt. Prompt: 60157 B, SHA256 `9becdc9bdbf847e8ab8df0df216bc1e924c0bbde93eebb0c352203da39896d9f`.
- Source05 freeze: 2316 B/SHA256 `a3e7c03e931e52b5e98857e49ce600539542afe4e76fffdb6a66cd0b1a02186a`; archive: 124805 B/SHA256 `9aa1873a7fb7dc5b55ce965a864e33e62f541b65de43d5f4053a695f41ed2160`. Nine bodies, their byte lengths/SHA256, archive manifest, and current manifest SHA256 `791fb2f8734578e181b4f02011a066af460ee6119bc061e69b433ff854df66f0` all match.

## Command and file-profile check

**B1 — blocking, open: the targeted closure omits SDK Analyzer item inputs.** Exact locations: PROMPT.md:339, 361-402, 529-578; annex `old-sdk-metadata/sdk/8.0.428/Sdks/Microsoft.NET.Sdk/targets/Microsoft.NET.Sdk.Analyzers.targets:68-103,111-122`; `old-sdk-metadata/sdk/8.0.428/Roslyn/Microsoft.CSharp.Core.targets:90-91`.

The actual supplied XML declares `Microsoft.CodeAnalysis.CSharp.NetAnalyzers.dll` for C# and `Microsoft.CodeAnalysis.NetAnalyzers.dll` under `ItemGroup Condition="$(EnableNETAnalyzers)"`; CoreCompile passes `@(Analyzer)` to Csc. Neither the three frozen projects, the consumed plan controls, nor the prospective profile binds `EnableNETAnalyzers=false`. `EnforceCodeStyleInBuild=false` concerns the separate codestyle imports at lines105-108; it does not disable the .NET analyzers at lines111-122. The profile explicitly remains a possible selection when an effective property is unknown.

Command04 only creates file edges for `Import` and `UsingTask`. It visits Analyzer elements without recording `Include`; neither of the two SDK analyzer DLL paths occurs in the archived selector's imports/assembly_files/xml_files. The supplied MSBuild/dotnet deps contain empty analyzer package entries, so those manifests do not recover these DLL paths. FrameworkList concerns the ref pack and likewise does not supply these SDK analyzer entries.

Consequently `unknown_required=[]` (the archived selector's result) is not sufficient evidence of the stated targeted C# command-file closure. A missing/unresolved Analyzer Include does not reach required-closure STOP at all. Full archive/disk inventory equality proves the extracted set; it cannot prove membership of a semantic dependency the selector never records. This is a coverage counterexample in the current code and metadata, **not a claim that the future official ZIP actually lacks those files**. Acquisition itself was not run.

Correction: cover the exact profile's relevant Analyzer Include and analyzer configuration file inputs with bounded host-only selection; a literal candidate under an unknown condition must be included conservatively, and an unresolved required input must STOP. Bind selected extracted entries and necessary metadata to the official ZIP. Reissue/review the exact corrected command, prompt and annex. Do not silently disable analyzers or weaken acceptance to obtain zero unknowns.

The declared conditional future compile binding is legitimate in principle for this file-only phase: a finite prospective net8.0/C# profile can select files without measuring SDK/MSBuild intrinsics. Its explicit RoslynTargetsPath/VisualStudioVersion/layout/EnforceCodeStyle controls and future fresh compile-plan revalidation are properly separated from current command execution. Reserved MSBuild/project intrinsics require the actual future argv/SDK/project and separate validation, not ordinary /p overrides. BuildingInsideVisualStudio is not explicitly bound; in the supplied bodies its observed uses concern target behavior/warnings rather than a missing external Import/UsingTask edge, so its absence alone is not raised as a separate blocker. None of these future conditions fixes B1. The current profile/selector combination is therefore **insufficient for acquisition-ready closure approval**.

## Report and error-path check

**O1 — other, open: success status mismatch.** PROMPT.md:586 and :609 use `FILES_VERIFIED_REVIEW_PENDING`; :625 specifies `PASSED_FILE_VERIFICATION_PENDING_REVIEW` or STOP. A strict consumer can reject the actual success receipt. Align the exact status across prose, JSON, Markdown and exit predicate in the corrected version. No runtime authorization follows from either spelling.

Other reviewed paths are appropriately narrow: the full inline cell invokes the existing Python host through a literal PowerShell here-string, `-X utf8 -B -`, with the stated V cwd and genuine inherited environment/no delta. It records actual argv/cwd/interpreter; command hash binding is expressly external, not a self-hash of consumed stdin. Actual future host identity/cwd/environment and Root receipt remain future dispatch checks, not measurements made here.

A begins absent and is exclusively created; reparse/containment checks, no overwrite, source9/tool9/compile-record preservation, no retry/cleanup, fixed official URLs/SHA512, redirects rejected, one GET per resource, Content-Length/stream caps, wall deadlines/report reserve, and stop/exit98 paths were inspected. ZIP all-path prevalidation precedes extraction; device/ADS/traversal/alias/file-directory collision/type/feature bounds, actual bytes/CRC and full file/directory inventory equality are present. Runtime181/84missing/97surviving and nine tool/vendor byte equality are enforced; selected file dependencies and native PE import/version metadata remain bounded static checks. OS inbox names are classification only, without local loader availability claims. No SDK subprocess, assembly/native load, compiler, target execution or download occurs during this review.

Timeout/error receipts can legitimately lack completed post-preservation and terminate98; a report write failure cannot be represented as a successful receipt. No independent systemwide absence, all-process census, exact local SDK usability or resource adequacy is inferred. Budgets reviewed: metadata2MiB/checksum128KiB/ZIP512MiB/tree2GiB/50000 entries/file256MiB/reports16MiB/free4GiB; phases60/300/180/300/60s within900s, outer960s. Future failure must preserve the area and stop.

## Authority and normal-gate check

W/e00 canonical source74 is distinct from `current-CT/` annex bodies. The new owner/proposal/support WP are not claimed to exist at e00. Owner approval is bound to the exact17621 B proposal SHA256 `74f05cab09a9c17006d97dfc245bff5d7a21bb011d33bbf6a412eda24f286c34`; owner annex:3-13 authorizes only the narrow official acquisition/resource difference and a separately reviewed future relocation. Old method approval:34-36 requires separate handling of new download/resource scope; no old GO is borrowed.

Archived production `scripts/prompt_gate.py:370-409,915-964,1039-1054,1161-1229,1252-1301,1375-1394,1422-1442` was read for actual requirements: exact W HEAD/branch/common repository and sources, approved/version-bound authority and slices/formal review, registered current queue, discovery binding, committed independent exact-prompt/source-digest HIGH record, and fail-closed normal gate. These production functions were not executed. Sourcepack hashing/byte validation is not a live Git/ref/ledger measurement.

Current annex queue:58 is PLANNED; original R5:57 is IN_PROGRESS. Prompt:19 is expressly the **future enforced READY row**, qualified at :20, :612-623. No present READY/PQG0/RootGO is asserted. This candidate review does not require fabricating future DoR/READY/normal check0 receipts; Root must complete them after a satisfactory exact review. With B1 open, the honest machine record cannot pass the production check_review requirements at :1210-1229 and must not be used as dispatch approval.

Source03 compile evidence remains STOP before C# (Driver restore exit1); no Source05 build/runtime result is inferred. Current Source05 contains the unconditional runtime guards at Driver.cs:37, observe-case.ps1:15-16, run-matrix.py:551-552. Acquisition cannot close V/F2 or remove these guards; eight pairs/16 stages, exact restore/source/TRX/PE-PDB and acceptance requirements remain open. No ACCEPTED/Done, relocation adoption, build/native/test/runtime or publication permission is created.

## Read, semantic and execution limits

All manifest-listed outer/annex bytes were read and hashed. All90 selected actual SDK .props/.targets bodies (1319365 B;6180 XML elements), the full appropriate selected JSON metadata bodies, FrameworkList and version stamp were host-parsed; selected import/task/property/condition relationships and compiler/analyzer inputs were semantically checked against command04. Complete XML byte-read/parse does not mean a full semantic audit of every vendor target, scheduling rule, property function or loader implementation. Full command04 and all757 prompt lines were read; Python AST was parsed, never imported/compiled/executed as a target program. Source05 was hash-validated and its projects/guards inspected; this is not a fresh full source05 implementation audit.

The official future ZIP is not downloaded; its current byte length/inventory, 97 survivor equality, OS dependency availability and actual closure remain future artifacts/checks, without invented pins. No missing current command/prompt/90XML or selected JSON body was found in this supplied review corpus. The issue is a demonstrated selection omission, not a missing future binary. No acquisition, build, SDK, assembly, native, runtime, test, measurement, acceptance gate or live Git was run. Only the three exclusive requested output files were created.
