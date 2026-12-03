# MOD-0230 R5 source03 — full-source dialogue re-review

POLICY-REVIEW-START

Reviewer /root/pvg_r5_source_high_02; author /root/pvg_r5_source_author_01; author ≠ reviewer.
Requested model/effort: inherited. Actual model/effort: unknown. HIGH describes the review/risk, not measured model effort.

Target source-manifest.json@8e7d6ceee03348757fc2f8f4448123b852e0f28cc383b1554996f96de9ed6344.

**KOŞULLU — only offline compilation-candidate suitability for Driver.csproj, TLAdapter.csproj and JobInterop.csproj.** No new compile-only source blocker identified. F-1 is statically closed; F-2 remains ORTA/open and blocks runtime/test/measurement. Open totals: critical0; ENGEL0; ORTA1; DÜŞÜK0; total1. Compile-only blocking findings0; runtime-blocking outstanding findings1 (F-2). This is not unqualified UYGUN, complete R5 delivery, successful compilation, Root adoption, build GO, runtime GO, acceptance or Done.

## PREFLIGHT — first input pins

Read entire bounded request VT-R5-WRITTEN-SOURCE-REVIEW-03-REQUEST.txt:5105B/SHA25657fc01522f2d826ecfd35ac5b609a2af4273628a4f0220921a3fd28231550c06. Its stated request commit fc804e0ebe1479b5d1e12b58b062bb88fe870bcc was not queried from Git.

- Dialogue ZIP5979113B/SHA256b08d2b49270a1b78647e9bc9df68b74dfa3b58918ac91ef84a8e3d5e6afcccbc.
- CURRENT-FULL-REVIEW.zip5847401B/SHA2566b79febcc5fb6ecba44e144f7af2bc50078d047f58e04dd307320e991604f49e.
- WRITTEN-SOURCE.zip112835B; exact nine payloads plus its MANIFEST. Outer dialogue, current core and written-source MANIFEST entries all verified; ROOT-FREEZE nine byte/hash pins and manifest eight source pins agree. The manifest's own digest remains external.
- Canonical normal package5737501B/SHA256ea8a0d35e7f3ea5aa5da6502bbd155f0cba0336f315acad449816acfe4b37665: PROMPT plus74 full sources, unchanged. Recomputed Git-blob digest4c883bb62798193556983ca09a9701ed1a8df35b65a042c33c02ca948e3aa173.
- PROMPT SHA2564163eb832f1eab400e8c96e6e762346cab950b657a713d367784280d8bbbd15f; declared source HEAD e00dda8a25fdf066d043d51cfbe0d04b2b378009. No live repo/ref verification.

| Current source | Bytes | SHA256 |
|---|---:|---|
| Driver.csproj |454|8a17e147912c9e277fd6511dffebc98841153ac87924ced35a44d16c6cb0fa04|
| Driver.cs |29929|23bd69a305290520631a9a097bac695b95e29d3ab2eb54898ecdcd18c23549dd|
| TLAdapter.csproj |926|c2b435a7b93a00ed13c827f09c2cc1b5bfc82609cab91616fc50517d96d529d9|
| TLAdapter.cs |7288|d89ad13dc05082d3b1a9b0f1335866b1392e6b7f591a691eeee3d354df0f303b|
| JobInterop.csproj |394|ab77a2002142ad6ad41fa309c0a4f805449bcd45f069e7987a1a6d087d08682d|
| JobInterop.cs |10301|00f3f1aafe42e66be95d09c48a8037e6fc41916aea6c21cb407bc1680bd7110b|
| observe-case.ps1 |95963|15ace86f3a7a99015da78ea45165171fb4a28dc7b026d1aae3c6afde75f8f080|
| run-matrix.py |82034|24f711869dac5c50d5e9303d1d0cc9cbff2abd7caabd0450608eb576c287a84d|
| source-manifest.json |270514|8e7d6ceee03348757fc2f8f4448123b852e0f28cc383b1554996f96de9ed6344|

## Findings and closure

### F-1 — ENGEL — closed statically, not executed

Exact current sites: run-matrix.py:487–494, :569–576, :193–204, :532. Old issue remains recorded in the embedded PREVIOUS-REVIEW.md; that report is unchanged.

Version selection now requires a list of exactly two arguments, literal --version, canonical equality with the historical executable and the unchanged pinned portable-dotnet tool. It normalizes only equivalent executable spelling. Thus the prior different-executable/echo counterexample, extra arguments and changed version switches are rejected by source conditions; a matching output string alone no longer authorizes the command.

In the retained main body, dotnet byte/hash identity and literal existing Python/Git pins are checked before metadata-helper import:605 and first runtime output mkdir:614. Each CT git_read also rechecks the pinned Git identity; classifier executable must match the pinned Python path. No PATH fallback was added. Embedded control pins agree exactly with control/VT-R5-EXISTING-CONTROL-TOOLS-03.json889B/SHA25666e3c25a2f4dfdee650cef991b53269856512023cb6f215f7b348e73316a0184. These are package receipt facts, not an independent fresh measurement of local executable bytes.

This logic is retained unreachable code in source03 because main returns98 earlier. Closure is source reasoning, not an executed sabotage test or runtime permission. Removing the capability guards later changes the reviewed source and requires review again.

### F-2 — ORTA — OPEN; runtime/test/measurement blocker

Exact current sites: TLAdapter.cs:27–42; observe-case.ps1:868–879 and :906–919; Driver.cs:105 and :159–177. The current producer/consumer still lacks actual V cwd, full genuine environment and stdin/stdout/stderr bindings. ActualInvocation at observe:878 still contains commandLine/image/osParent/association, and :917 checks a runner token. D/H receipts and configured request values do not measure V.

Counterexample/impact remains: V may have the same accepted native/CIM identity, command line, parent and Job membership while differing in cwd/profile or stream wiring; the retained telemetry does not distinguish these values. No claim is made that the pinned vendor actually does so. This is a missing source evidence path, separate from unmeasured compiler/API/ABI/hotfix behavior.

Source03 safely exposes this incompleteness for the requested narrow review by blocking its three orchestration entrypoints unconditionally:

| Entry | Static first action / rejection | Actions after rejection |
|---|---|---|
| run-matrix.main | :551 writes a literal reason, :552 returns98; before global/config/output/helper/launch logic | helper import:605; runtime mkdir:614; all child captures unreachable |
| observe-case.ps1 | :15 literal stderr, :16 exit98 immediately after parameter block | first output directory, file writes, assembly load:975, J:976, pipe:979 and D launch:1027 unreachable |
| Driver.Main | :41 calls private no-argument guard; :36 unconditionally throws; :42 catches and returns98 | owner allocation, config reads, IPC:103, H launch:170, adapter load:216 unreachable |

No Root JSON/hash/boolean, environment value or CLI argument participates in those rejection decisions. Argument-binding failures may reject before a guard; they do not open a launch path. Python's top level has standard-library imports/constants/definitions and CLI parsing, not a prepared-helper import or subject launch.

These guards protect the intended entry routes; they do not make arbitrary direct invocation of public TLAdapter.Execute or JobInterop constructors safe. Those assemblies must not be loaded/invoked in the compile-only phase. No such invocation is proposed or authorized.

F-2 is not closed by rejection or compilation. It requires an approved concrete actual-V producer/consumer solution and exact-source re-review before any later runtime route can be considered. No whole-vendor human audit is imposed as a substitute.

## Conditional compilation-only assessment

All three project XMLs retain net8.0, explicit single Compile items, nullable/implicit usings, no PackageReference, no project references/custom targets or build-event execution of prepared code. Driver has no TL/Job assembly reference and UseAppHost=false; TLAdapter has the two explicit offline TL/ObjectModel HintPaths with Private=false; JobInterop uses BCL references. Five source files are byte-identical to source02. C# API signatures, compile diagnostics and CLR/ABI feasibility have not been measured.

METHOD03 and GATE-ADDENDUM steps3–4 separate exact full-source review/Root adoption from later scoped build and runtime phases. This snapshot is technically suitable for conditional consideration of only three-project offline compilation under a separate concrete Root build GO, preserving these source guards and the freeze. That future phase must bind actual compiler/SDK/reference inputs, argv/env, owned output paths and budgets; it must not execute/load the prepared assemblies, orchestration scripts, tests or native/Job/IPC paths. Offline/restore/install/resource limits remain explicit phase conditions. No command or GO is issued here.

Successful compilation would answer compiler/API feasibility questions only. It would not supply actual V evidence, open runtime, validate native ABI/nesting/rights, establish cleanup or complete any of the sixteen stages.

## Full source, eight consumers and input closure

The review reconciled the full current eight source bodies plus manifest, the embedded complete source02, and full O4 baseline/program/data/input roles; it did not rely solely on the supplied diff or manifest closure assertions. PowerShell AST confirms all46 function bodies identical to source02; the new top-level rejection was separately inspected. Full current Python AST/function reconciliation shows only git_read, bind_fresh and main changed among existing functions; source constants/control pins were independently compared. Driver's complete retained bootstrap/ACK/result/cleanup flow and the unchanged adapter/Job/project sources were reassessed.

| Consumer | Current retained assurance and limit |
|---|---|
| Readiness / launch | observe:981–1034 retains full CIM/TCP/FSW readiness, literal D argv/cwd/streams and same primary creator borrow; all unreachable under :16. Deferred BCL-bootstrap → accepted J → TL load sequence retained. |
| Acquire | observe:349–384 retains one O child receiver and full native/CIM/live ancestry; Driver:159–200 retains separate D creator and shared STOP/PID success lock. |
| Native / parent | observe:306–333 retains live bracket and exact tuple; D OS parent and logical V remain separate. F-2 telemetry gap persists. |
| Whole listener chain | Seven listener bodies and Poll retain original full-CIM → saved pins → TCP → targeted-CIM ordering, original scalar/null/zero limits and historical-only zero correlation. No cleanup authority from listener shortcuts. |
| Capture exit | observe:926; TLAdapter:98–115 and Driver:297–339 retain unique actual event, same fresh genuine TRX/IDs/count/FQN/source/PE/PDB/checksum/assertion and actual outcome→OS0/1. Runner:767–781 independently requires real outer/driver and production classifier exits with same TRX hash. None executed. |
| Stop-Owned / absence | observe:929–948 retains current full identity/retained receiver/deepest-first kill; responsive Abort/EndSession opportunity and private-J emergency remain distinct. Final process/listener/root absence is mandatory; no Job-empty PASS. |
| H / FSW | observe:1127–1151 retains unique full accepted H, fixture lifecycle, Mongo0, late-event drainage, disposed watchers/subscriptions and final root absence. Passive sub-poll limitation retained. |
| Disposal | observe:335–347 and final registry/launcher/pipe/J receipts retain separate single owners; D creator receipt distinct from O receiver and SDK internal lifecycle. No native-close substitute for managed Dispose. |

JobInterop still declares only the seven selected kernel32 functions; unnamed/noninherit single-owner J, only KILL_ON_JOB_CLOSE, set/readback/retained assignment/exact membership before bootstrap. No new native creator, broader Job, helper, SDK extension, privilege or instrumentation surface was added.

Deadline/first-error paths remain original-stage/gap checked with bounded IPC and durable first error, raw exit preserved, infrastructure98, independent absence and shared stream deadline. Provider/CIM hangs may remain unresolved at outer420s; static checks do not prove wall-clock shutdown. Source03 explicitly discloses that limit and cannot execute the path.

Canonical74 raw pins/Git blobs, six selected full G4 source/data bodies, unchanged portable_metadata.py source AST, full reader/environment JSON bodies, complete8×546/8×21 structures, four F bodies/raw/Git mapping and every eight-case bridge agreement were rechecked. All eight CASE-SPEC mutation anchors and actual canonical F assertion texts remain unique. NEG01/02 argument, NEG03/04 refusal, NEG05 deny, NEG06 scanner, NEG07 RawAcl and NEG08 protection faults, exact RAW restore and eight independent red/restore-green pairs remain retained; sixteen stages are planned, zero run here. Classifier remains separate production code and its 1/0 requirement is not replaced by derived driver results.

Fresh explicit matrix/config/GO, deny roots, canonical/reparse paths, immutable inputs, source/dependency/runtimeconfig/deps bindings and no failed8 fallback remain in retained code. Future fresh R5 files and built artifacts are not current source-writing prerequisites. No active mandatory current full raw input was identified missing. Old d0be derivation, failed raw archives, phase authorization and historical full456 runtime results were not reverified; present full reader bodies do not claim those historical measurements.

## Static checks, read limits and final pin boundary

Measured without executing prepared code: Python ast.parse12806 nodes/0 errors; metadata helper AST parse0; PowerShell built-in Parser.ParseInput7.6.9/0 errors/18376 tokens/46 functions; three project XML parses0. C# not compiled.

Normative prompt/method03/contract02/gate/owner/current module-domain AC45 and scope/AGENTS/relevant rules were assessed against the unchanged canonical normal package. Full74 bodies were hash-read; this is not a semantic audit of every unrelated AC/governance CLI/historical review or every field of the17.5MB provenance document. Current source phase capability/ownership/dependency/consumer/acceptance paths were examined; no prior favorable outcome substitutes for current source evidence.

Only this request and exact dialogue ZIP were used; embedded prior own review/proof and gate-order dialogue are identified context. No live repo, other chat or web; no prepared import/exec/py_compile, SDK/compiler/assembly/native/process/CIM/IPC/test/classifier/probe/build/restore/install/global/cache/ACL/port/privilege/data operation.

PREFLIGHT final: request, dialogue ZIP, current full core, canonical normal package and all nine source pins are rechecked for the proof/output freeze. Exactly this new report and its proof are written create-exclusive; source02 report, source03, ZIPs, queue, refs and commits remain unchanged. Detailed raw input pins/static evidence/read limits are in the companion proof JSON.
