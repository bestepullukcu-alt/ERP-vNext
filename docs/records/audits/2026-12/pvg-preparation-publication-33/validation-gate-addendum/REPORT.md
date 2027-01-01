# Gate applicability addendum

Append-only history is measured clean; both pack approvals are refused; corrected queue validation is unresolved. No blanket publication clearance is issued. This finding applies only to H `dbd33f21b29b789925f7df1ee0fa5250d48a296e` versus M `4bfac330baa6d543c48e47c0c526ff0d6d197c43` and the already authorized docs-only scope. Root owns the publication decision; no PR merge or code GO is issued.

The agent read Root's actual raw command receipts/stdout/stderr and independently verified every recorded output byte count and SHA-256. It ran no gate or network/auth command. The earlier validation-01 report, JSON and hash manifest remain unchanged.

| Actual Root receipt | Classification | Recorded exit / termination | stdout/stderr bytes |
|---|---|---:|---:|
| history-vs-main.json | append-only-history | 0 | 168/0 |
| mod0231-check.json | version-bound-pack-approval | 1 | 278/0 |
| mod0232-check.json | version-bound-pack-approval | 1 | 276/0 |
| pvg-queue-current-corrected.json | corrected-queue-validation | null — UNKNOWN_TIMEOUT | 0/0 |
| pvg-queue-current.json | invalid-selector-attempt-not-queue-validation | 1 | 0/194 |
| pvg-queue-main-baseline-corrected.json | corrected-queue-validation | 4294967295 — controller stop; no validator exit | 0/0 |
| pvg-queue-main-baseline.json | invalid-selector-attempt-not-queue-validation | 1 | 0/194 |

The actual append-only history run at H against M is exit 0: no newly introduced ledger-history breach. Both MOD-0231 and MOD-0232 exact pack checks are **exit 1**, with the explicit missing-approval-row result and stderr 0. These remain genuine code-dispatch approval blocks; independent document review and PR review do not satisfy them. Both initial filepath-selector attempts are unsuccessful invocations, not queue-validation results, and are excluded from the corrected comparison.

Corrected `--queue pvg` validation at H ended after the Root controller's 420-second bound with **actual_exit null / timed_out true / stdout 0 / stderr 0: UNKNOWN_TIMEOUT**. Its automatically started M baseline was explicitly stopped; the owned-process receipt binds PID 10328, parent 24596, creation time and full command. The raw process termination code **4294967295 is not a validator FAIL or validator exit**: M is **UNKNOWN_CONTROLLER_STOPPED**, also with no output. There is **no error/warning count or multiset comparison**, no claim that either has zero or the same errors, and no reuse of the earlier six-error expectation. Full commands, references, raw hashes and controller-stop receipt are in GATE-APPLICABILITY.json. No historical ACCEPTED row is re-certified and no `require` or prompt-gate PASS is inferred.

Primary applicability:

- **AGENTS.md core 7 and §10** bind module-pack approval to writing new module/feature code. The prospective diff writes 32 documentation files and CT-TRACKING only; no product/test/pack/queue/approval-ledger or CI/workflow source change. Fifteen relevant pack/queue/registry/ledger/policy/validator/workflow source files have independently measured identical Git-LF bytes at H and M.
- **CT card §7a/1** requires main to be merged in the correct direction and the pack/queue checks rerun before push. Root actually attempted those checks; measured pack refusals and unresolved corrected queue attempts are retained above. Successful queue verification has not been established. The clause does not itself turn a docs-publication instruction into a product-WP dispatch, and this report does not waive a verification or dispatch requirement.
- **POLICY-START.md scope** requires a valid version-bound approval before dispatch for a pack changed since the policy start. **SOP §20.4/8 and POLICY-DISPATCH-REVIEW-START.md** explicitly address every new product-WP dispatch and acceptance. These protect the proposed future code work; this docs PR creates no such dispatch or approval row.
- **scripts/pack_approval.py CLI** defines check exits 0=approved, 1=not approved, 2=unreadable; **scripts/ct_queue.py validate** returns 1 on HATA, while `require` is a separate dispatchability decision. Neither corrected queue invocation delivered such a validator result. Timeout and controller termination are UNKNOWN, not a negative validation, zero errors, PASS or a waiver.
- **.github/workflows/approvals-append-only.yml** requires every PR to run history with its actual base SHA, even without ledger-tree changes; the observed H/M history 0 is the corresponding local check. It does not execute a blanket missing-pack-approval check on every unrelated PR. The strict ci-main branch is scoped to added approval/review rows and its configured main-push path triggers; this PR adds none. **scripts/run_phase1_gates.sh** invokes tool self-tests, not a live PVG pack or queue approval override. Normal PR phase1/service/web/UI checks and review remain to be observed after publication.
- **GIT-002 §§4–5 and CT card §7** keep push/PR authorization separate from code or module approval. Root's existing explicit docs-publication instruction is the authorization basis; this addendum creates none. Merge remains outside it.

The completed history result establishes no new append-only breach, and the narrow file diff establishes no pack/queue/ledger write. Neither fact supplies the missing queue-validator outcome. Queue verification remains an unresolved pre-push item; Root must preserve that limitation in any separately authorized docs publication. No finding here waives it or marks it green, and no unqualified publication-ready verdict is issued. An actual new error, incomplete corrected run, content/identity mismatch, newly introduced ledger-history breach, or failed required PR CI requires its own assessment; none is silently assumed green here.

Limits: this is a bounded independent applicability review, not a new full semantic or producer audit. Prior PR611 CI green is not H CI green. The 117 warning-only personal home-path findings remain visible in frozen validation-01; this addendum does not erase them. Before/after HEAD, tree, clean status, branch and raw index hash match, and only this external addendum directory was written.
