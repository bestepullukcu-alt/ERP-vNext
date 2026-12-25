# MOD-0230 R5 source02 — independent HIGH review

POLICY-REVIEW-START

Reviewer: /root/pvg_r5_source_high_02. Author: /root/pvg_r5_source_author_01. Author ≠ reviewer.
Requested model/effort: inherited / HIGH (review request). Actual model/effort: unknown; not measured.

Target: source-manifest.json@f1fc74f530f6cf4c4e663267ec04354a1454dcef3a9bbad68a836d190588247a.

**UYGUN DEĞİL.** Critical: 0; blocking open: 1; other open: 1; total open: 2. This is a source-only verdict. No build/runtime PASS, GO, acceptance or Done is issued.

## Exact input and integrity check

Only VT-R5-WRITTEN-SOURCE-REVIEW-02.zip and this review request were used. No live repo, other chat, external source, previous written-source review or author discussion was consulted.

- Outer: 5841846 bytes; SHA256 b8d8ba1436bf355d20b9017754a37819237b84816e2d24ff85157b86beffb497.
- WRITTEN-SOURCE.zip: 108035 bytes; SHA256 876ff776d1b614ed3bb2d2c8712c5bdedbcba26a215fcb48ecdaac3db0e5d6a3. Its MANIFEST verifies all nine payloads; ROOT-FREEZE nine byte/hash pins agree. Manifest hashes eight source files; its self-hash is external.
- CANONICAL-NORMAL-INPUT.zip: 5737501 bytes; SHA256 ea8a0d35e7f3ea5aa5da6502bbd155f0cba0336f315acad449816acfe4b37665. Exact PROMPT + 74 source bodies; each current pin checked. Independently recomputed Git-blob digest: 4c883bb62798193556983ca09a9701ed1a8df35b65a042c33c02ca948e3aa173.
- PROMPT SHA256 4163eb832f1eab400e8c96e6e762346cab950b657a713d367784280d8bbbd15f; declared source HEAD e00dda8a25fdf066d043d51cfbe0d04b2b378009. Git HEAD itself was not queried.
- No dialogue envelope / CURRENT-FULL-REVIEW.zip exists in this outer ZIP.

| Source | Bytes | SHA256 |
|---|---:|---|
| Driver.csproj | 454 | 8a17e147912c9e277fd6511dffebc98841153ac87924ced35a44d16c6cb0fa04 |
| Driver.cs | 29379 | 31efe5aff4eaad689d3768442c3ec9a40d0c389373ea98e1092c0659f16041e0 |
| TLAdapter.csproj | 926 | c2b435a7b93a00ed13c827f09c2cc1b5bfc82609cab91616fc50517d96d529d9 |
| TLAdapter.cs | 7288 | d89ad13dc05082d3b1a9b0f1335866b1392e6b7f591a691eeee3d354df0f303b |
| JobInterop.csproj | 394 | ab77a2002142ad6ad41fa309c0a4f805449bcd45f069e7987a1a6d087d08682d |
| JobInterop.cs | 10301 | 00f3f1aafe42e66be95d09c48a8037e6fc41916aea6c21cb407bc1680bd7110b |
| observe-case.ps1 | 95652 | 48739888c44b17a02f988d683bc1cae4986f908261102bbb195d4e1f4790247a |
| run-matrix.py | 79425 | 33b57ed173d829a00a054f25e64afec8f407aa2840e82b7e1a630f490210ed60 |
| source-manifest.json | 260629 | f1fc74f530f6cf4c4e663267ec04354a1454dcef3a9bbad68a836d190588247a |

## Findings

### F-1 — ENGEL — open: fresh matrix leaves one executable command unbound

Exact sites: run-matrix.py:475 (bind_fresh, through :533), :650, :651; historical EXECUTION-MATRIX-02.json field version_argv_once_only.

bind_fresh compares tool pins, environment, restore/build/classifier/TRX and driver prefix, but never constrains version_argv_once_only. main directly passes that field to capture at :650 and accepts only exit0 plus stdout 8.0.428 at :651. Historical baseline was the pinned dotnet.exe followed by --version; the old runner's exact matrix hash froze that command. The newly accepted matrix no longer provides that immutable selection by itself.

Static counterexample, NOT executed: keep every checked field unchanged and replace version_argv_once_only with a different literal executable/argv that prints 8.0.428 and exits0. For example cmd.exe /c echo 8.0.428. No fresh binder condition rejects that command; the SDK-version receipt can pass while an unapproved executable was run. A hash-bound future Root GO authenticates the chosen matrix bytes but does not implement the required unchanged-command/source-scope check. This violates the prompt's pinned existing tools and no unapproved API/resource/scope expansion boundary.

Required closure: explicitly bind this command to the canonical pinned dotnet version invocation, allowing only expressly approved path differences. Reject any changed executable or arguments before output creation or child launch. Re-review changed exact source. No counterexample program was run.

### F-2 — ORTA — open: V's actual cwd/environment and stream/stdin evidence has no complete path

Exact sites: TLAdapter.cs:27–42; observe-case.ps1:864–875, :902–915; Driver.cs:97, :151–169; PROMPT.md:203 and CONTRACT-02.md:47.

D has direct ProcessStartInfo/HELLO and full environment hashing. H has real vendor startInfo cwd and environment hash in BIRTH. V's accepted actualInvocation contains commandLine, image, osParent and association only (:874); its further check is presence of the runner-path token (:912–913). TLAdapter constructs the wrapper and uses its internal launch path without producing V's actual cwd/environment or stdin/stream bindings. Neither final runner checks nor manifest prose supplies these missing role-specific facts.

Static counterexample: two V launches can have the same accepted PID/native/CIM tuple, command line, image, parent and Job membership while differing in cwd or inherited profile. This code has no V cwd/profile field or comparison to distinguish them. D/H environment agreement does not measure V. Likewise D's raw streams are not by themselves a V stdin/stdout/stderr receipt. No claim is made that the pinned vendor actually changes these values; that behavior is unmeasured. The issue is the missing evidence producer/consumer required by the selected contract.

Required closure: make the approved actual V invocation/cwd/environment/stream/stdin evidence and its validation explicit, or fail closed when it cannot be obtained. Do not equate D's receipt or a configured runner path with V's actual facts; do not introduce a new API/scope implicitly.

## Eight consumer checks

| Existing consumer | New source and assessment |
|---|---|
| Readiness / launch 859–877 | observe:977–1030; full readiness before D, same creator primary borrow. BCL-only Driver project; SDK adapter load deferred until bound bootstrap GO. Configured startup evidence remains a precondition, not measured safety. |
| Acquire 340–376 | observe:345–380 is identical; D creator and O observer H receivers remain distinct. Driver:151–192 shares STOP / PID success state lock; post-send commit rechecks alive/deadline. |
| Native / live parent 320–325 | observe:302–329 identical; new H OS parent D / logical V and exact private Job checks at :899–915 add constraints. F-2 remains. |
| Whole listener chain 431–809 | Seven listener function bodies identical after LF normalization; Poll still retains full CIM → saved pin → TCP → targeted CIM ordering. Partial/zero cases do not grant termination authority. |
| Capture exit / runner592 | Capture-Exit identical at observe:922. TLAdapter:98–115 → Driver:289–331 requires unique actual event, genuine fresh TRX, IDs, counts, source/PE/PDB/checksum and actual assertion; maps actual Passed/Failed to OS0/1. runner:743–757 separately requires actual O/driver exits, same TRX hash and production classifier exit. |
| Stop-Owned / final absence | observe:925–944 identical; responsive Abort/EndSession opportunity, emergency private J, final per-tuple/listener/root absence remain distinct. No Job-empty or native close PASS. |
| Required H / FSW | observe:1123–1147 requires unique accepted genuine H, fixture lifecycle, Mongo0, late-event drainage and final roots absent. Sub-poll mathematical absence is explicitly not claimed. |
| Disposal | Dispose-Candidate identical at :331; registry children / launcher primary / D creator / Job / pipe have separate receipts. runner:728–750 requires ownership/disposal agreement. |

Job source declares only the seven approved kernel32 functions. It uses unnamed/noninherit single-owner J and only KILL_ON_JOB_CLOSE; assign/readback/exact membership precede bootstrap. No native primary creator, broad parent job or privilege path was added. API/ABI, CLR loading, access rights and nesting are unmeasured.

Deadlines and first-error paths were read: D's original stage/gap watchdog and O's remaining-pay IPC checks, infrastructure98, durable first error, actual exit preservation, normal retained-handle termination, independent final absence and shared stream deadline. Synchronous CIM/TCP/native/provider completion and real shutdown timing remain runtime limits; static parse does not establish bounded execution.

## Case and input closure

All six selected full G4 programs/data pins matched. portable_metadata.py was read/AST-parsed as source only; it was not imported. Actual six reader/environment bodies were fully read and JSON-parsed: helper17503830B, proof7871B, bridge2362290B, ancestors41267B, receipt3433B, profile16237B. Their pinned total is19934928B; the old null aggregate is not used as that total. Complete8×546 bridge and8×21 ancestor structures, F/G4 and helper bindings were inspected. Four F bodies/raw SHA/Git blobs matched their canonical mapping and each case's bridge.

All eight CASE-SPEC original mutation anchors and intended assertion text occur uniquely in the actual canonical F bodies. The runner retains independent NEG01/02 argument, NEG03/04 refusal, NEG05 deny, NEG06 scanner, NEG07 RawAcl and NEG08 protection faults; red then exact RAW restore-green, eight pairs / sixteen stages, fresh PE/PDB and real classifier1/0. No stage was run. Historical outcomes are not new results.

Fresh explicit matrix/config/measurement-GO parameters, hash bindings, deny roots, canonical paths/reparse checks, source freeze and reader equality have no historical failed8 runtime fallback. F-1 is the identified command closure exception. Future fresh R5 worktrees/matrix/config/binary/PDB/runtime evidence do not exist here and are not source-writing prerequisites. No active mandatory current full raw body was identified as missing. Historical d0be re-derivation, old failed raw archives, stdout/phase authorization and old full456 outcomes were not reverified; the selected direct full-body route and current source assurances are separately described.

## Read limits and validation

Read: full new eight source texts; manifest JSON; PROMPT, METHOD03, CONTRACT02, gate addendum, method owner decision; AGENTS/reference and relevant rules; module/domain current metadata and AC45/scope sections; selected G4 three programs/three data, full reader/environment JSON and relevant F implementations; separate production classifier paths. All74 normal bodies were hash-read. This is not a claim to semantically audit every unrelated AC, entire governance CLI, every historical review, all27149 tree entries or every byte of17.5MB provenance manually. Prior written-source judgments were not used to select or close findings.

Measured: Python ast.parse successful (12475 nodes); PowerShell built-in Parser.ParseInput7.6.9,0 errors/18359 tokens/46 functions; three csproj XML parses successful;13 key observer function bodies and12 common runner function ASTs unchanged. C# was not compiled. No prepared program/helper import/exec/py_compile, SDK, compiler, assembly load, native/process/job/CIM/TCP/FSW/IPC subject, test/classifier/probe/build/restore/install, live Git, cache/global ACL/port/privilege/data mutation occurred.

Only this report and its .proof.json are written create-exclusive. No source, queue, ref, ZIP or commit changed. Root adoption and every later authorized phase remain separate.
