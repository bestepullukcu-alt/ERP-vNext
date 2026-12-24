# MOD-0230 / DL-12 / R5 — independent V-role scope-study04 review

PREFLIGHT_OK

Reviewer: /root/pvg_v_scope04_review_01. Author: /root/pvg_v_scope_proposal_04. Author and reviewer differ. Requested model/effort: inherited; actual model/effort: unknown, unmeasured. Request anchor supplied by Root: CT S94 commit a335a2d1e3d4d729a06301f98b8a909d184a1539; no live Git/ref verification was permitted or performed.

**KOŞULLU — critical 0; blocking 0; other open 1; total open 1.** Suitable as a bounded blocker/research study, subject to R-1 below. This verdict is not a complete implementation approval. No source/build/probe/runtime/measurement GO, F-2 closure, acceptance or Done is issued. All real runtime behavior remains unmeasured.

## Exact input and preflight check

Only this review request, the exact sealed ZIP, and independently opened primary public sources linked in PROPOSAL.md were used. No other chat, live repository or source03 output was accessed.

- VT-V-ROLE-SCOPE-REVIEW-04.zip: 5,881,054 bytes; SHA256 c081dfd652e8bc0c4c0ad4fd40ee9184873ab6c661fa044049440fa840feb7e0.
- PROPOSAL.md: 19,115 bytes; SHA256 2cabd85c91dbf8c84fd2729c5f8fc5bced21ae656c4b7dabc3c978775c9b751f.
- PROPOSAL.proof.json: 42,354 bytes; SHA256 6af6837bdafe574b916f8bc55dd17a707e662442a59523ae73ed6b3d7b5f40af.
- SOURCE02-FULL-REVIEW.zip: 5,841,846 bytes; SHA256 b8d8ba1436bf355d20b9017754a37819237b84816e2d24ff85157b86beffb497.
- WRITTEN-SOURCE.zip: 108,035 bytes; SHA256 876ff776d1b614ed3bb2d2c8712c5bdedbcba26a215fcb48ecdaac3db0e5d6a3.
- CANONICAL-NORMAL-INPUT.zip: 5,737,501 bytes; SHA256 ea8a0d35e7f3ea5aa5da6502bbd155f0cba0336f315acad449816acfe4b37665.
- source-manifest.json: 260,629 bytes; SHA256 f1fc74f530f6cf4c4e663267ec04354a1454dcef3a9bbad68a836d190588247a.

All 5 outer, 8 source-review and 9 written-source MANIFEST entries matched. No duplicate ZIP entries were found in recursively read archives. The source-manifest's 74 mandatory canonical body byte/hash pins, its PROMPT pin, all nine ROOT-FREEZE pins, and the proposal proof's 75 normal plus 10 source02 inventory entries matched independently read bytes. Nested ZIP entry hashes were read before semantic review; the proof records the complete recursive archive inventory. Hash-reading a historical archive is not semantic approval of its contents.

## Binding scope and demanded-fact check

Archived module-pack lines11–17,28–35 and complete AC-45 line2699 establish existing MOD-0230 revision23, ready-for-dev/approved and operational gate closed. Domain-config lines7–60 describes the narrow source transition and preserves unrelated acceptance. No new MOD/WP/revision/status is inferred. The selected method and owner record are narrower than generic module authority: CONTRACT-02:7–14,46–51; METHOD-SCOPE-03:19–24; GATE-ADDENDUM-01:4–9; owner decision:20,24–36.

PROMPT.md:194,198–211 and CONTRACT-02:47 expressly require separate actual D/V/H invocation/cwd/environment/image and preserved resolved-runner/stream/stdin bindings. Requiring evidence that describes launch facts, rather than merely configuration or later mutable state, is a defensible reading of those invocation requirements. They do not expressly require a second raw-byte copy of every V private pipe. PROPOSAL.md:31,49 correctly preserves that distinction. D's captured bytes are not original V bytes merely because SDK messages are forwarded into D's stderr.

The proposed expanded receipt schema at PROPOSAL.md:39 and candidate private-object path at :25 are prospective design obligations, not already approved wire schemas or new AC-45 prerequisites. In particular, CONTRACT-02:9,13 and owner:27 preserve O's own V child receiver from first acquisition; they do not require O's receiver to equal the SDK creator. The proposal preserves separate owners (:43,50). A later design could use a different demonstrated producer; this review does not make private borrowing mandatory. No universal race absence, all-vendor manual audit, or private V ExitCode gate is added.

## Current source02 producer and consumer check

The missing-path finding is independently confirmed, rather than adopted from HIGH02:

| Current source | Source-derived result |
|---|---|
| TLAdapter.cs:15–50;53–66 | Real public Wrapper(path,ConsoleParameters), trace settings, StartSession and custom launcher. Callback forwards H startInfo, not a V creator receipt. No V cwd/environment/stdin/stream producer appears in the full 118-line file. |
| Driver.cs:92–104;151–169;195–226;334–375 | HELLO and complete genuine profile check describe D; BIRTH derives from creator-owned H and real vendor H startInfo. Wire metadata is nonce/case/stage/source/build bound. Neither message supplies V's missing facts. Existing public reflection at :209–211 invokes the own deferred adapter; it is not permission for private vendor/runtime field introspection. |
| observe-case.ps1:831–860;864–875;894–917 | V's retained native/full-CIM/live-parent/Job checks are real source paths. actualInvocation contains commandLine/image/osParent/association/query only. V acceptance at :912–913 checks a runner token. H environment comparison at :907 cannot establish V's profile. There is no V cwd/env/stdin/stream comparison before ACCEPT_HOST. |
| observe-case.ps1:1003–1030;1131–1134;1167–1177 | O creates D's redirected stdin/stdout/stderr, closes D stdin and copies D output streams. Final capture persists owned rows and D raw streams. It does not manufacture a V endpoint receipt. |
| run-matrix.py:99–185;564–574;723–757 | Runner capture configures its own child's stdio; final source checks bind owned native receipts, D invocation/config, D actual exit/event/TRX and lifecycle. They do not validate a complete V cwd/environment/endpoint receipt. |

The proposal correctly separates configured values from actual observations. No static text proves the pinned vendor changes any V launch value. No runtime counterexample was executed. HIGH02:46–54 agrees with the independently observed omission; its verdict remains an input judgment, not runtime evidence. HIGH02's separate F-1 is outside this proposal review and is neither closed nor re-certified.

## Exact versus near-source technical check

The exact SourceLink manager URL at commit af6d91883e4bd2435e368b92a34fee14f404a2d1 was independently attempted and inaccessible through the web tool. This is not proof that the source does not exist. The proposal's v17.11.1 sources and runtime v8.0.34 are reference evidence, not equality to the pinned hotfix or installed runtime.

The inspected [near-version wrapper](https://raw.githubusercontent.com/microsoft/vstest/v17.11.1/src/Microsoft.TestPlatform.VsTestConsole.TranslationLayer/VsTestConsoleWrapper.cs), [parameters](https://raw.githubusercontent.com/microsoft/vstest/v17.11.1/src/Microsoft.TestPlatform.VsTestConsole.TranslationLayer/ConsoleParameters.cs) and [interface](https://raw.githubusercontent.com/microsoft/vstest/v17.11.1/src/Microsoft.TestPlatform.VsTestConsole.TranslationLayer/Interfaces/IVsTestConsoleWrapper.cs) support the limited public-surface finding. The [near-version manager](https://raw.githubusercontent.com/microsoft/vstest/v17.11.1/src/Microsoft.TestPlatform.VsTestConsole.TranslationLayer/VsTestConsoleProcessManager.cs):93–152,157–210 starts a private Process, redirects stdout/error and consumes decoded async lines; default stdin is not redirected. Its trace does not provide the missing full launch receipt. This is no exhaustive claim about all vendor APIs/builds.

[ProcessStartInfo reference source](https://raw.githubusercontent.com/dotnet/runtime/v8.0.34/src/libraries/System.Diagnostics.Process/src/System/Diagnostics/ProcessStartInfo.cs):80–102 lazily obtains the caller environment. [Windows launch reference source](https://raw.githubusercontent.com/dotnet/runtime/v8.0.34/src/libraries/System.Diagnostics.Process/src/System/Diagnostics/Process.Windows.cs):424–475,534–575 supplies unredirected stdin from the current standard handle and uses inheritance for absent environment/empty cwd. Therefore a later lazy getter or current-state snapshot alone cannot establish the earlier inherited launch values. This timing limitation is an inference from source; it is not a measured V history. The linked CreateProcessW page was inaccessible in this independent review; no new claim relies solely on that unread page.

[Process reference source](https://raw.githubusercontent.com/dotnet/runtime/v8.0.34/src/libraries/System.Diagnostics.Process/src/System/Diagnostics/Process.cs):514–538,630–690 corroborates creator StartInfo and getter access/read-mode effects. Reading an already-created private reader might support parent-side binding; it does not by itself prove child endpoint identity, capture timing or race safety. Exact fields, object identity and lifecycle would need concrete evidence before use. The proposal does not prove such a safe read window, and does not claim it does.

The [native query](https://learn.microsoft.com/en-us/windows/win32/api/winternl/nf-winternl-ntqueryinformationprocess), [memory read](https://learn.microsoft.com/en-us/windows/win32/api/memoryapi/nf-memoryapi-readprocessmemory) and [published parameter layout](https://learn.microsoft.com/en-us/windows/win32/api/winternl/ns-winternl-rtl_user_process_parameters) do not constitute a historical launch log. Current-memory reads, even repeated stable reads, need a separate timing argument; published reserved fields do not justify invented offsets. No native call was made. The proposal correctly leaves these APIs/rights unselected.

[DuplicateHandle](https://learn.microsoft.com/en-us/windows/win32/api/handleapi/nf-handleapi-duplicatehandle) describes a second reference to the same object; [pipe documentation](https://learn.microsoft.com/en-us/windows/win32/ipc/pipe-handle-inheritance) ties EOF to closing all write handles. A duplicate can affect endpoint lifetime/EOF or broken-pipe timing; this is a conditional API-based concern, not a claim that every duplicate necessarily changes this SDK run. No duplication is approved. SafeHandle references and disposal races likewise remain unmeasured; no claim of harmless lifetime extension is accepted.

## R-1 — OTHER — qualify exclusivity of the recommended research step

Exact proposal sites: PROPOSAL.md:9,56,72; related prospective language :39,62–64. Evidence: HIGH02:54; PROMPT.md:202–203,207–211; observe-case.ps1:864–875,908–915,1176.

The exact-hotfix launch-path/source-provenance study is narrowly scoped, proportionate and useful **if the objective is to find a usable positive V-evidence producer**. It is necessary before asserting exact-build private-field feasibility on the basis of near-version source. However, no evidence establishes it as the unique technically necessary next step for every permitted disposition. HIGH02:54 explicitly permits fail-closed when required V facts cannot be obtained. Current source has a precise potential rejection location before ACCEPT_HOST (:908–915) and an existing infra98 path (:1176). A separately gated source proposal could reject unsupported V evidence there without first obtaining all private vendor source. No such repair has been written or authorized by this review.

Root should adopt :56 as the recommended positive-feasibility research, while retaining the existing fail-closed disposition. Do not turn exact-hotfix retrieval, the schema at :39, the optional Ali reply, or proof of a complete positive producer into a newly invented prerequisite to documenting the blocker or proposing rejection. This is the sole nonblocking condition; the proposal's honest missing-path conclusion stands.

Ali question (:72) is technically focused and suitable as an optional request for exact code, timing and missing-field limits. It is not itself necessary if the requested exact source/provenance can be obtained without Ali, or if Root elects continued STOP. It grants no communication permission; nobody was contacted. The narrower fail-closed path is not a successful 16-stage feasibility route, does not waive V facts, and supplies neither current F-2 closure nor a usable measurement candidate. No alternative positive producer is fabricated.

## Scope and phase-boundary check

PROPOSAL.md:54–58,62–76 selects no extra API/library/right/file/resource and no subject profile change. Seven Job APIs remain the existing allowlist; those APIs do not authorize process-memory reads or arbitrary private introspection. GATE-ADDENDUM-01:9 and owner:34–36 require a concrete new scope decision only for an actual new delta; normal later Root phase gates within approved scope need no repeated human approval. The prospective owner wording is explicitly incomplete and not a decision. Nine-file boundaries, genuine 22-name/21-delta/21-CT-removal distinctions, eight mutants/16 stages and original budgets are retained as constraints, not measured results.

## Read limits and output stability

Full semantic reads: proposal; HIGH02 report; CONTRACT02; METHOD03; GATE addendum; owner method decision; full TLAdapter and Driver. Targeted semantic reads: complete current V producer/acceptance and related D/H/stdio/final-runner consumers described above, PROMPT194–211 with surrounding/full initial read, archived AGENTS/reference, relevant rules, S-117 stops, module/domain current scope and complete AC45. Large initial tool output was truncated; decisive cited ranges were reread separately. No claim is made to semantically audit all 74 canonical sources, all historical nested records, every unrelated AC, entire governance tools or vendor tree.

File-only validation: recursive ZIP/hash reads and MANIFEST matching; full JSON parses of proposal proof, HIGH proof, ROOT-FREEZE and source manifest; three csproj XML parses; run-matrix.py ast.parse (12,475 nodes), without import/exec/py_compile. System ZIP library use was only for file reads; no subject/SDK/own assembly or compiler was loaded. No PowerShell subject parser, SDK/compiler/disassembler/probe/native/process/CIM/streams/IPC/test/classifier/download/install/cache/env/ACL/port/privilege/data action occurred. No helper/parser file was created. Request commit, actual model/effort, source/IL equivalence, installed runtime and all real timing/EOF/disposal/cleanup behavior are unmeasured.

Only the two create-exclusive review outputs were written. No source, queue, ZIP, ref or repository byte was changed. The proof records this report's final byte/hash pin; the proof's own pin is returned externally to avoid self-reference. Source03 remains entirely outside this review.
