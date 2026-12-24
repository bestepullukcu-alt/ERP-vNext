import hashlib
import json
from pathlib import Path
import subprocess

R = Path('C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git')
G = Path(__file__).resolve().parent
A = G.parents[1] / 'author'
S = 'a556c652c9c96920897f42ac528d4206d4aa371f'

def git(*args):
    p = subprocess.run(['git', '-C', str(R), *args], capture_output=True, check=True)
    return p.stdout

def sha(b):
    return hashlib.sha256(b).hexdigest()

assert git('rev-parse', 'HEAD').decode().strip() == S
assert not git('status', '--porcelain')
manifest = json.loads((G / 'MANIFEST.json').read_text('utf-8'))
records = {c['name']: json.loads((G / c['record']).read_text('utf-8')) for c in manifest['commands']}
assert len(records) == 6
assert all(r['source_and_clean_unchanged'] for r in records.values() if r['actual_exit'] is not None)
for r in records.values():
    if r['actual_exit'] is None:
        continue
    for stream in ['stdout', 'stderr']:
        b = (G / r[stream]['path']).read_bytes()
        assert sha(b) == r[stream]['sha256'] and len(b) == r[stream]['bytes']

sources = []
extents = {
    'AGENTS.md': 'full supplied execution contract and file read; rule map applied',
    '.agents/skills/control-tower/SKILL.md': 'full',
    'docs/guides/operations/control-tower-operating-card.md': 'command table, changes, scope/authority sections; long output truncated, not full semantic review',
    'docs/guides/operations/control-tower-sop.md': 'selected lines 888-957,1398-1467: metadata/profile, review/approval/slice authority',
    'execution/domains/pharmacovigilance/domain-config.md': 'selected lines 197-240,352-409: repo scope/protected paths, ownership/runtime',
    'execution/domains/pharmacovigilance/module-packs/MOD-0231-case-processing.md': 'frontmatter, nonoperational boundary, normal full-scope card; not every pack scope independently audited',
    'execution/domains/pharmacovigilance/module-packs/MOD-0232-meddra-coding.md': 'frontmatter, nonoperational boundary, normal full-scope card and D3 evidence comparison; not every pack scope independently audited',
    'docs/roadmap/plans/pvg-governance-next-work-2026-12-21/MOD-0231-DL1-PROMPT-DRAFT.md': 'full',
    'docs/roadmap/plans/pvg-governance-next-work-2026-12-21/MOD-0232-DL2-PROMPT-DRAFT.md': 'full visible brief; prior combined output truncated before this brief',
    'docs/roadmap/plans/pvg-next-preparation-2026-12-22/MOD-0231-NEXT-DECISIONS.md': 'full',
    'docs/roadmap/plans/pvg-next-preparation-2026-12-22/MOD-0231-EVIDENCE-SOURCE-COMPARISON.md': 'full in targeted followup',
    'docs/roadmap/plans/pvg-next-preparation-2026-12-22/MOD-0232-VERSION-BINDING-EVIDENCE.md': 'full',
    'docs/records/decisions/2026-12/pvg-owner-decisions-approval-2026-12-21.md': 'full through line58 (file length recorded)',
    'docs/records/audits/2026-12/pvg-ct-publish-and-readiness-19/discovery/DISPOSITION.md': 'full',
    'docs/records/audits/2026-12/pvg-ct-publish-and-readiness-19/discovery/INTEGRITY.json': 'full',
    'docs/records/audits/2026-12/pvg-ct-publish-and-readiness-19/discovery/MOD-0231.txt': 'lines1-48 including non-ref findings/limits; disposition/integrity reused,696 ref semantics not independently audited',
    'docs/records/audits/2026-12/pvg-ct-publish-and-readiness-19/discovery/MOD-0232.txt': 'lines1-48 including non-ref findings/limits; disposition/integrity reused,696 ref semantics not independently audited',
    'execution/approvals/approvals.tsv': 'target-pack path search: no target approval row (DCP references are not target-pack approval)',
    'execution/approvals/reviews.tsv': 'target exact-version rows555-558',
    'execution/approvals/approvers.tsv': 'full',
    'execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv': 'target parent rows and related matches; normal require reads unchanged source',
    'execution/delivery/ct-queue-registry.tsv': 'normal require input; snapshot digest, not independent all-row semantic audit',
    'scripts/pack_approval.py': 'lines1-85 and normal CLI source/history handling targeted search; executed unchanged normal commands',
    'scripts/ct_queue.py': 'lines1-78 and require/in-force targeted search; executed unchanged normal commands',
    'scripts/acceptance_record.py': 'selected lines169-175,678-700 and run_record call search only; static transitive evidence-reader applicability',
    'scripts/run_record.py': 'pin only; not executed or semantically reviewed by this author',
}
for rule in ['multi-tenancy','security-jwt','git-safety','code-style','docs-organization','cross-module-change-consent']:
    extents['.antigravity/rules/' + rule + '.md'] = 'full rule read; initial combined output truncated, targeted followup used for relevant rules'
for path, extent in extents.items():
    b = git('show', S + ':' + path)
    sources.append({'path':path, 'source_commit':S, 'git_blob':git('rev-parse',S+':'+path).decode().strip(),
                    'git_raw_sha256':sha(b), 'bytes':len(b), 'logical_lines':len(b.decode('utf-8-sig').splitlines()), 'read_extent':extent})

def outcome(module):
    return '; '.join(n + '=' + (str(records[module+'-'+n]['actual_exit']) if records[module+'-'+n]['actual_exit'] is not None else records[module+'-'+n]['status']+' (no gate verdict)') for n in ['card','check','require'])

def raw(module):
    parts = []
    for n in ['check','require']:
        r = records[module+'-'+n]
        if r['actual_exit'] is None:
            parts.append('Require: **'+r['status']+'**, actual gate exit/verdict unknown or absent. '+r['reason']+'. No captured target-state verdict. See [controller stop record]('+str(G/'CONTROLLER-STOP.json').replace('\\','/')+').')
            continue
        lines = (G / r['stdout']['path']).read_text('utf-8').splitlines()
        excerpt = lines if len(lines) <= 7 else lines[:2] + ['[remaining history messages retained in linked full raw output]'] + lines[-2:]
        parts.append('['+n+' full stdout]('+str(G/r['stdout']['path']).replace('\\','/')+') · actual exit'+str(r['actual_exit'])+'; stderr bytes'+str(r['stderr']['bytes'])+'; selected excerpt:\n```text\n'+'\n'.join(excerpt)+'\n```')
    return '\n\n'.join(parts)

common = '''Publication/preparation date context remains UTC2026-12-22 / Asia-Baku2026-12-23; actual recovery began UTC2026-12-23T09:05:55Z (also Asia/Baku2026-12-23). Command records retain actual timestamps; no recovery result is backdated.

These are historical/preparation observations in the tool's local context: S=a556c652c9c96920897f42ac528d4206d4aa371f, local origin/main=9b106218ba07e772fb16e1fa325435f31a4da1ab. Root separately reported live remote main=86cec005202583977e711a194f2238f40d7190b7 during execution; this author did not fetch/change refs or independently verify that remote observation. No fresh remote-main gate or dispatch PASS is inferred. Normal check actual1 includes historical append-only refusals whose GitHub lookup could not be made (`[WinError 2]` missing executable); it does not independently prove ledger corruption. No actual exit is relabeled2, and no approval is inferred from this technical limitation.

AT is a role, not a person/account. Bind the actual implementation author/PR opener, eligible distinct-person HIGH approver and owner authority through the normal process; no account is assigned here. K5/ElikPenco has high=hayır; the existing K2/K3 high=evet entries are eligibility evidence only, not nominations or approvals. Formal/HIGH UYGUN exact-version records555–558 are governance reviews, not human pack approval or review of these new notes. No target-pack approval row was found. No row is generated or written.

Before any implementation, CT must bind the explicitly selected subset to a real registered/in-force WP and exact reviewed prompt, clean single-writer worker branch/worktree and measured ExpectedHEAD, and selected/measured model/effort/mode; then obtain normal prompt/dispatch gate0 and separate Root code GO. Parent INSPECTION_REQUIRED rows are independent CSV source facts, not READY implementation rows; require did not provide a captured target-state verdict. This note creates no WP/ID, reservation, worker, approval, person mapping or mode choice. Source S is not ExpectedHEAD.''' 

n231 = '''# MOD-0231 — dispatch readiness for conditional producer tests

PREPARATION / NONDISPATCH · UTC2026-12-22 / Asia-Baku2026-12-23. Source S=`{S}`. Requested author profile inherited Codex; actual model/effort unknown/unmeasured. **Implementation remains blocked; this is document readiness only.**

Keep the already-reviewed [conditional producer-output brief](../pvg-governance-next-work-2026-12-21/MOD-0231-DL1-PROMPT-DRAFT.md) as the single future proposal: one proposed test file `services/Diten.PvgService/tests/Diten.PvgService.CaseProcessing.Tests/PvgCaseProcessingHandoffBoundaryTests.cs`, zero new production types. Historical DL1 filename carries the conditional pack-local DL-3 proposal; it is not a new WP. It checks actual producer shapes/projection and specified synthetic-input exclusions under explicit fixture provenance. No test file was written or run.

AT must explicitly select that exact producer-only scope under the existing pack and accepted M104 policy. Pure producer characterization can remain bounded while downstream policy is open; its result cannot approve a consumer mapping. The [reuse decisions](MOD-0231-NEXT-DECISIONS.md) and [evidence/provenance comparison](MOD-0231-EVIDENCE-SOURCE-COMPARISON.md) remain separate unresolved AT/MOD-0234 and relevant owner decisions. Zero types is a proposal, not an already accepted consumer contract; local ready/Accepted does not issue consumer acceptance, evidence completeness, safe arbitrary ActorKind/reason provenance or trace/audit authority. This distinction does not bypass required AT/pack scope decisions.

Normal unchanged-tool recovery results at S: **{outcome}**. Card creation0 is not approval. Calculated risk HIGH (first approval); card SHA256 `84ab114b2553796afad4d4314359b3ea6b6e1dba172fe81c2fb507520063cd05`. Actual check and queue reasons, including any measurement limit, are retained verbatim below and in the [raw manifest]({manifest}). Exit2 means unreadable/incomplete; it is not approval rejection or permission. No bypass/helper replacement was used.

{raw}

{common}

Next step: independent review of this note and CT resolution of the measured normal blockers plus the exact producer-only scope/worker bindings above. Pack ready-for-dev/build-open/ownerAT and missing approval_status do not override those gates; runtime stays closed. The BE-01/MOD-0230 positive baseline remains unchanged. Broader guard/tenant/upstream matrices and checker/scratch work stay deferred, with separate exact-path/authority proposals if needed; no operational dependency is silently declared delivered.

Sources and partial-review limits: shared SOURCE-PINS.json and [discovery disposition](../../../records/audits/2026-12/pvg-ct-publish-and-readiness-19/discovery/DISPOSITION.md). Existing Case Processing/PVG-M1-04 parent is the sole candidate; no new identity. Blueprint was read by prior normal producer, not independently reopened here;696 refs retained, not independently semantically audited. Hidden/later-pushed/dirty/other-machine/unregistered work and uninspected scope remain unseen. No product/test/build/restore/install/scratch/checker/runtime, queue/pack/ledger write or Git mutation by this author.
'''

n232 = '''# MOD-0232 — dispatch readiness for first19 context tests

PREPARATION / NONDISPATCH · UTC2026-12-22 / Asia-Baku2026-12-23. Source S=`{S}`. Requested author profile inherited Codex; actual model/effort unknown/unmeasured. **Implementation remains blocked; this is document readiness only.**

Single future proposal remains the reviewed [first19/T2 brief](../pvg-governance-next-work-2026-12-21/MOD-0232-DL2-PROMPT-DRAFT.md): CASE-CATALOG cells1–19, **17 deny +2 allow**, only existing `services/Diten.PvgService/tests/Diten.PvgService.MeddraCoding.Tests/MeddraCodingInMemoryServiceTests.cs`. Preserve the current correlation Fact and other tests. Those are plan cells, not executed/discovered test counts. Other62 cells remain deferred open scope. No new test/catalog/fixture file, project/shared helper or production edit is selected; no licensed dictionary data.

Normal unchanged-tool recovery results at S: **{outcome}**. Card creation0 is not approval. Calculated risk HIGH (first approval); card SHA256 `92386cd2b996bafc753ad9b6734415d0b9ae31210b32616a4f21376d7fad78bb`. Actual check and queue reasons, including any measurement limit, are retained verbatim below and in the [raw manifest]({manifest}). Exit2 means unreadable/incomplete; it is not approval rejection or permission. No bypass/helper replacement was used.

{raw}

{common}

CT must explicitly select first19/T2 under the existing DL-2 pack scope and normal authority, rather than treating full81 coverage or M1-05 governance acceptance as implementation GO. Accepted D3 is preserved; **no D3 reapproval is requested**. The [version-binding evidence comparison](MOD-0232-VERSION-BINDING-EVIDENCE.md) keeps clinical/license/CODESET/snapshot/import/activation/recode/rollback evidence open for their actual operational scope. These operational TBDs are not blanket prerequisites for this bounded synthetic nonoperational test proposal. Public ID/status/true snapshots do not prove private version/code/history immutability.

Next step: independent review of this note and CT resolution of measured normal blockers, exact first19/T2 scope and worker bindings. AT remains role owner; QA/QPPV/delegates/persons remain TBD where not required by this bounded scope. No fabricated license/clinical or human approval. Pack ready-for-dev/build-open, missing approval_status and existing parent PVG-M1-05 do not supply execution authority; runtime stays closed. Any extra path or product fix requires STOP and separate exact-path/body/owner proposal.

Sources and partial-review limits: shared SOURCE-PINS.json and [discovery disposition](../../../records/audits/2026-12/pvg-ct-publish-and-readiness-19/discovery/DISPOSITION.md). Existing MedDRA Coding/PVG-M1-05 parent is the sole candidate; no new identity. Blueprint was read by prior normal producer, not independently reopened here;696 refs retained, not independently semantically audited. Hidden/later-pushed/dirty/other-machine/unregistered work and uninspected scope remain unseen. No product/test/build/restore/install/scratch/checker/runtime, queue/pack/ledger write or Git mutation by this author.
'''

A.mkdir(parents=True,exist_ok=False)
for module, template in [('mod0231',n231),('mod0232',n232)]:
    name = 'MOD-0231' if module == 'mod0231' else 'MOD-0232'
    text = template.format(S=S,outcome=outcome(module),raw=raw(module),common=common,manifest=str(G/'MANIFEST.json').replace('\\','/'))
    (A/(name+'-DISPATCH-READINESS.md')).write_text(text,encoding='utf-8')
(A/'SOURCE-PINS.json').write_text(json.dumps({'source_commit':S,'sources':sources,'gate_manifest':str(G/'MANIFEST.json'),'authority':'source pins only; not ExpectedHEAD or implementation GO'},ensure_ascii=False,indent=2)+'\n',encoding='utf-8')
report = '''# Readiness author report

UTC2026-12-22 / Asia-Baku2026-12-23. Source S=`{S}` unchanged and clean. Requested profile inherited Codex; actual model/effort unknown/unmeasured. Four external author documents only; future roadmap target `docs/roadmap/plans/pvg-next-preparation-2026-12-22/` for the two same-named notes. Actual normal gate evidence belongs in dated records, not a new product specification. Docs five-question placement: future work→roadmap; measured gate event→records. Root integrates/reviews separately.

The date above is the historical publication/preparation context. Actual recovery began UTC2026-12-23T09:05:55Z (Asia/Baku2026-12-23), as raw timestamps show; recovery was not performed on UTC22.

Original card attempts exit1 were cp1254 U+1F534 UnicodeEncodeError, not approval rejection. Prior checks were started; completion was not captured after the technical interruption and their actual exits are unknown. Root later measured zero matching remaining processes and authorized one technical recovery. Original helper/raw files retained unchanged. Six normal commands at S with `-B -X utf8` were planned; full tool history and GitHub lookup logic unchanged; no source shim/cache/approval helper or synthetic PASS. Root then narrowed the plan after the actual check prerequisite/history lookup failures: **4 recovery complete,1 first require Root-stopped incomplete,1 second require NOTRUN**. First require was started but target actual exit/stdout/stderr completion were not captured; no require verdict, no invented timeout. Ctrl-C controller session exit1 is distinct from target gate exit. Elevated read-only CIM afterward found0 matching python helper/ct_queue processes; no Stop-Process used. See CONTROLLER-STOP.json. No prompt draft/check was run. Recovery actual outcomes: MOD-0231 {o231}; MOD-0232 {o232}. See [raw manifest]({manifest}) and command records for actual argv/cwd/start/end/exit/stdout/stderr of completed commands and source cleanliness. Helper metadata capture is not gate or product PASS.

All gate results are tied to the tool's local origin/main=`9b106218ba07e772fb16e1fa325435f31a4da1ab` and pinned S. During execution Root separately reported live remote main=`86cec005202583977e711a194f2238f40d7190b7`; this author did not fetch/change refs or independently verify remote main. This is a historical/preparation readiness audit, not a fresh gate on remote86. Even an unchanged-input comparison by Root would not create normal dispatch PASS or code GO.

Root separately reported remote9b→86 changes only `scripts/run_record.py` and `scripts/tests/test_run_record_mask.py` (PR570); direct rules/gates/PVG inputs reportedly unchanged. This author only checked local static call-chain applicability: ct_queue.acceptance_checker imports acceptance_record and calls run_check for ACCEPTED rows; acceptance_record.run_record loads scripts/run_record.py and its evidence path invokes verify_record (169–175,678–700). Thus run_record is a transitive acceptance/evidence dependency and broad current-byte equivalence is not claimed. This does not establish which dynamic branch either actual require reached; no remote code was downloaded/executed and no cross-version result equivalence or current dispatch PASS is asserted.

Both normal checks actual1 contain history append-only refusals with GitHub lookup unavailable (`[WinError 2]` missing executable), ending 'onay dosyası güvenilmez — hiçbir onay geçmez'. Keep that exact actual1 and complete raw history. Missing gh was not repaired by shim/PATH modification/new login or another measurement; these outputs do not independently prove ledger corruption and are not relabeled exit2. The separate target-row source search found no MOD-0231/0232 approval row, but the normal checks did not reach a clean target-approval decision.

No owner/account/approval/model-mode/worker choice or implementation row was created. Target approval rows absent; exact-version formal/HIGH reviews and eligible-account rows are distinct evidence. Notes carry the normal observed blockers without broadening clinical/runtime TBDs into unrelated test prerequisites. Pack status/build-open and governance acceptance are not code GO. Operational runtime remains closed. No C#/test/build/restore/install/checker/scratch/runtime, queue/pack/ledger write, Git mutation or external message by this author.

Partial review: source extents are explicit in SOURCE-PINS.json. Blueprint not reopened; discovery696 refs not individually semantically audited; not every pack/domain scope independently inspected. Existing discovery reused for same readiness work with source commits explicit. Unfetched/later-pushed/dirty/other-machine/unregistered work unseen. CIM read-only process query was denied in this sandbox; actual execution session was polled instead. No extra retries or new login/install/env purge.
'''.format(S=S,o231=outcome('mod0231'),o232=outcome('mod0232'),manifest=str(G/'MANIFEST.json').replace('\\','/'))
(A/'REPORT.md').write_text(report,encoding='utf-8')
for p in sorted(A.iterdir()):
    print(p.name, sha(p.read_bytes()),len(p.read_bytes()))
assert git('rev-parse','HEAD').decode().strip()==S and not git('status','--porcelain')
