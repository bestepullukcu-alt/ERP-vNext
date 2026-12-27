#!/usr/bin/env python3
"""MOD-0021-FU03 DL-2 (AUDIT-FU03-DL2) — CT · Denetim acceptance evidence run, version 01.

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-12/mod-0021-fu03-dl2/kabul-01/audit-fu03-dl2-kanit-01.py <OUT>

Same step format as the DL-1 kanit-02 script. Steps:
  scope      code files changed since BASE (Expected HEAD of prompt v1.3, efc564020) all lie under izinli-yollar-01.txt;
             git diff --check clean; nothing changed under tests/architecture/ (AC-24 ledger and architecture tests), the
             four consumer services, PVG, Platform production code (AC-4, XMC-001)
  pack       pack_approval check --ref HEAD = 0
  lib        CentralAudit library tests, full (owned Mongo): 0 failed, 0 not executed; every DL-2 test name of the pack passed
  arch       architecture tests, filter AuditTrailStandard: 0 failed (AC-24)
  crm, inv   full suites (owned Mongo): 0 failed (AC-4)
  sc         SupplyChain filter CentralAudit on this run's own replica set (MOD0183_TEST_MONGO): 0 failed (AC-4)
  proc       Procurement Api filter CentralAudit: 0 failed (AC-4)
  plat       Platform filter CentralAuditAppendMongoTests (owned Mongo): 0 failed; Same_event_id_sent_twice_leaves_one_central_record passed (AC-41)
  build-*    Release build of the four consumer APIs: exit 0
  sab-*      CT's own sabotages (anchor found exactly once), each on its own: the NAMED test is not passed; original bytes
             written back (sha checked), the same test green again, tree clean.
               S-A AC-39 runner no longer refuses a regulated success without enlisting
               S-B AC-26 ConfirmAsync moves AwaitingCommandV2 to V1 Pending
               S-C AC-6/AC-8 a Denied row is sent with Platform outcome 2 (Failed)
               S-D AC-33/AC-35 the catalog guard no longer checks the service catalog
               S-E AC-42 a failure reason outside the catalog reaches the row as is
Exit 0 only when every step meets its expectation.
"""
import hashlib, json, os, shutil, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "efc5640209938b109fb54f74665ae5f9c4077378"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md"
LIB = "services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests"
ARCH = "tests/architecture/TenantArchitecture.ArchitectureTests"
CRM = "services/Diten.CrmService/tests/Diten.CrmService.Application.Tests"
INV = "services/Diten.InventoryService/tests/Diten.InventoryService.Tests"
SC = "services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests"
PROC = "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests"
PLAT = "services/Diten.Platform/tests/Diten.Platform.Application.Tests"
APIS = ["services/Diten.CrmService", "services/Diten.InventoryService", "services/Diten.ProcurementService",
        "services/Diten.SupplyChainService"]
UNTOUCHED = ["tests/architecture/", "services/Diten.CrmService/", "services/Diten.SupplyChainService/",
             "services/Diten.ProcurementService/", "services/Diten.InventoryService/", "services/Diten.PvgService/",
             "services/Diten.Platform/src/", "services/Diten.Platform.Common/", "services/Diten.Platform.Contracts/",
             "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditDeclaration.cs"]
DL2_TESTS = ["Regulated_command_that_throws_leaves_one_failed_row_outside_the_aborted_transaction",
 "Unregulated_command_that_fails_leaves_nothing_as_today", "Denied_is_written_only_when_the_body_reports_it",
 "Regulated_validation_envelope_is_not_recorded_when_the_declaration_classifies_it_so",
 "Regulated_marker_requires_a_failure_classifier", "Runner_without_mediatr_classifies_failures_through_the_declaration",
 "Failure_class_type_lives_in_abstractions", "Failed_row_is_sent_with_platform_outcome_2_and_denied_with_3",
 "Failure_reason_never_carries_exception_message_or_stack", "Refusal_row_is_written_with_PendingV2_status",
 "Enlisted_v2_row_is_confirmed_to_PendingV2_never_Pending", "Orphaned_v2_row_is_released_to_PendingV2_unconfirmed",
 "Write_event_name_reaches_the_platform_payload", "Event_name_not_in_the_service_catalog_is_refused",
 "Backlog_counts_PendingV2_and_takes_the_oldest_of_both", "Regulated_declaration_with_unknown_category_refuses_before_the_body",
 "Regulated_command_never_succeeds_without_enlisting",
 "Failure_reason_and_read_request_type_outside_the_catalog_never_reach_the_record",
 "Classifier_exception_abandons_the_event_and_reaches_the_caller", "Due_query_uses_the_status_next_attempt_index",
 "A_failed_marked_command_leaves_nothing"]
CORE = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/"
SAB = [
 ("S-A", CORE + "CentralAuditCommandRunner.cs", LIB, "        if (!pending.Enlisted && !pending.NoChangeDeclared)\n",
  "        if (false && !pending.Enlisted && !pending.NoChangeDeclared)\n", "Regulated_command_never_succeeds_without_enlisting"),
 ("S-B", CORE + "CentralAuditOutboxStore.cs", LIB,
  "CentralAuditOutboxStatus.AwaitingCommandV2, CentralAuditOutboxStatus.PendingV2, ct);",
  "CentralAuditOutboxStatus.AwaitingCommandV2, CentralAuditOutboxStatus.Pending, ct);",
  "Enlisted_v2_row_is_confirmed_to_PendingV2_never_Pending"),
 ("S-C", CORE + "CentralAuditPlatformValues.cs", LIB, "CentralAuditFailureClass.DeniedOutcome => OutcomeDenied,",
  "CentralAuditFailureClass.DeniedOutcome => OutcomeFailed,", "Failed_row_is_sent_with_platform_outcome_2_and_denied_with_3"),
 ("S-D", CORE + "CentralAuditEventCatalogGuard.cs", LIB, "\n            || !_eventNames.Contains(eventName))", ")",
  "Event_name_not_in_the_service_catalog_is_refused"),
 ("S-E", CORE + "CentralAuditEventCatalogGuard.cs", LIB,
  "return _failureReasons.Contains(reasonCode) ? reasonCode : InvalidReason;", "return reasonCode;",
  "Failure_reason_and_read_request_type_outside_the_catalog_never_reach_the_record"),
]
MONGOD = shutil.which("mongod") or ""
ENV = dict(os.environ, DITEN_TEST_MONGOD=MONGOD, DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu03dl2-kanit-")
ROOT = os.getcwd()
n = 0
results = []


def rel(text):
    return text.replace(ROOT + "/", "").replace(ROOT, ".").replace(TMP, "<tmp>")


def step(name, ok, stdout, stderr="", code=None, tests=None):
    global n
    n += 1
    p = os.path.join(OUT, f"{n:03d}-{name}")
    if tests is not None:
        open(p + ".tests.txt", "w", encoding="utf-8").write("\n".join(tests) + "\n")
    open(p + ".stdout.txt", "w", encoding="utf-8").write(rel(stdout))
    open(p + ".stderr.txt", "w", encoding="utf-8").write(rel(stderr))
    open(p + ".exit.txt", "w", encoding="utf-8").write(f"{0 if code is None else code}\n")
    results.append((f"{n:03d}-{name}", ok))
    print(f"{n:03d}-{name}: {'geçti' if ok else 'KALDI'}", flush=True)


def sh(cmd, **kw):
    return subprocess.run(cmd, capture_output=True, text=True, env=ENV, **kw)


def git(*a):
    return sh(["git", *a])


def wait_load():
    while float(sh(["sysctl", "-n", "vm.loadavg"]).stdout.split()[1]) > 12:
        time.sleep(60)


def dotnet_test(proj, flt, tag):
    wait_load()
    b = sh(["dotnet", "build", proj, "-c", "Debug"])
    if b.returncode != 0:
        return {"build_error": rel(b.stdout[-3000:]), "rc": b.returncode}
    trx = f"{tag}.trx"
    cmd = ["dotnet", "test", proj, "-c", "Debug", "--no-build", "--results-directory", TMP, "--logger", f"trx;LogFileName={trx}"]
    if flt:
        cmd += ["--filter", flt]
    t = sh(cmd)
    p = os.path.join(TMP, trx)
    if not os.path.exists(p):
        return {"no_trx": rel(t.stdout[-3000:]), "rc": t.returncode}
    r = ET.parse(p).getroot()
    c = r.find(".//t:Counters", NS)
    res = list(r.iterfind(".//t:UnitTestResult", NS))
    s = {k: int(c.get(k)) for k in ("total", "executed", "passed", "failed", "notExecuted")}
    s["not_passed"] = sorted(u.get("testName") for u in res if u.get("outcome") != "Passed")
    s["_names"] = sorted(f"{u.get('outcome')}\t{u.get('testName')}" for u in res)
    s["rc"] = t.returncode
    return s


def green(s):
    return "failed" in s and s["failed"] == 0 and s["notExecuted"] == 0 and s["total"] > 0 and s["rc"] == 0


def method(test_name):
    # a theory's TRX name carries its arguments: "Ns.Class.Method(x: 1)" -> "Method"
    return test_name.split("(", 1)[0].rsplit(".", 1)[-1]


def passed(s, name):
    rows = [l.split("\t", 1) for l in s.get("_names", [])]
    hits = [o for o, t in rows if method(t) == name]
    return bool(hits) and all(o == "Passed" for o in hits)


def test_step(name, proj, flt, must_pass=()):
    s = dotnet_test(proj, flt, name)
    names = s.pop("_names", [])
    s["_names"] = names
    ok = green(s) and all(passed(s, t) for t in must_pass)
    s.pop("_names")
    s["must_pass"] = {t: passed(dict(_names=names), t) for t in must_pass}
    step(name, ok, json.dumps(s, ensure_ascii=False, indent=1) + "\n", code=s.get("rc"), tests=names)
    return ok


# ── scope ─────────────────────────────────────────────────────────────────
ev_dir = os.path.relpath(HERE, ROOT).replace(os.sep, "/") + "/"
allowed = [l.strip() for l in open(os.path.join(HERE, "izinli-yollar-01.txt"), encoding="utf-8") if l.strip()]
changed = [p for p in git("diff", "--name-only", BASE + "..HEAD").stdout.split() if not p.startswith(ev_dir)]
outside = [p for p in changed if not any(p == a or (a.endswith("/") and p.startswith(a)) for a in allowed)]
touched = {u: [p for p in changed if p.startswith(u)] for u in UNTOUCHED}
chk = git("diff", "--check", BASE + "..HEAD", "--", ".", ":(exclude)" + ev_dir.rstrip("/"))
ok = bool(changed) and not outside and not any(touched.values()) and chk.returncode == 0 and not chk.stdout
step("scope-AC4-AC24", ok, json.dumps({"head": git("rev-parse", "HEAD").stdout.strip(), "base": BASE,
     "code_changed": changed, "outside_allowed": outside, "untouched_violations": touched,
     "diff_check_rc": chk.returncode, "diff_check_out": chk.stdout}, indent=1) + "\n")

# ── pack approval ─────────────────────────────────────────────────────────
pa = sh([sys.executable, "scripts/pack_approval.py", "check", PACK, "--ref", "HEAD"])
step("pack-approval", pa.returncode == 0, pa.stdout, pa.stderr, pa.returncode)

# ── tests ─────────────────────────────────────────────────────────────────
test_step("lib-DL2", LIB, None, DL2_TESTS)
test_step("arch-AC24", ARCH, "FullyQualifiedName~AuditTrailStandard")
test_step("crm-AC4", CRM, None)
test_step("inv-AC4", INV, None)

# own single-member replica set for SupplyChain (MOD0183_TEST_MONGO)
import socket
_s = socket.socket(); _s.bind(("127.0.0.1", 0)); PORT = _s.getsockname()[1]; _s.close()
DBP = os.path.join(TMP, "rs-db"); os.makedirs(DBP)
mongod = subprocess.Popen([MONGOD, "--replSet", "rsfu03b", "--port", str(PORT), "--bind_ip", "127.0.0.1", "--dbpath", DBP,
                           "--logpath", os.path.join(TMP, "rs.log")], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
try:
    init = None
    for _ in range(30):
        init = sh(["mongosh", "--quiet", f"mongodb://127.0.0.1:{PORT}/?directConnection=true", "--eval",
                   f"try {{ rs.status().ok }} catch (e) {{ rs.initiate({{_id:'rsfu03b',members:[{{_id:0,host:'127.0.0.1:{PORT}'}}]}}).ok }}"])
        if init.returncode == 0:
            break
        time.sleep(1)
    for _ in range(30):
        st = sh(["mongosh", "--quiet", f"mongodb://127.0.0.1:{PORT}/?directConnection=true", "--eval", "db.hello().isWritablePrimary"])
        if st.stdout.strip() == "true":
            break
        time.sleep(1)
    step("rs-start", st.stdout.strip() == "true", f"replica set rsfu03b on a free local port, primary={st.stdout.strip()}\n")
    ENV["MOD0183_TEST_MONGO"] = f"mongodb://127.0.0.1:{PORT}/?replicaSet=rsfu03b"
    test_step("sc-AC4", SC, "FullyQualifiedName~CentralAudit")
    del ENV["MOD0183_TEST_MONGO"]
finally:
    mongod.terminate()
    try:
        mongod.wait(timeout=60)
    except subprocess.TimeoutExpired:
        mongod.kill()
test_step("proc-AC4", PROC, "FullyQualifiedName~CentralAudit")
test_step("plat-AC41", PLAT, "FullyQualifiedName~CentralAuditAppendMongoTests", ["Same_event_id_sent_twice_leaves_one_central_record"])

# ── consumer builds ───────────────────────────────────────────────────────
for svc in APIS:
    api = next(os.path.join(dp, f) for dp, _, fs in os.walk(os.path.join(svc, "src")) for f in fs if f.endswith(".Api.csproj"))
    wait_load()
    b = sh(["dotnet", "build", api, "-c", "Release", "-nologo", "-v", "q"])
    step(f"build-{os.path.basename(svc)}", b.returncode == 0, rel(b.stdout[-4000:]), rel(b.stderr[-2000:]), b.returncode)

# ── CT sabotages ──────────────────────────────────────────────────────────
for sid, path, proj, anchor, repl, name in SAB:
    orig = open(path, "rb").read()
    text = orig.decode("utf-8")
    info = {"id": sid, "file": path, "named_test": name, "anchor_count": text.count(anchor)}
    if info["anchor_count"] != 1:
        step(f"sab-{sid}", False, json.dumps(info, indent=1) + "\n")
        continue
    open(path, "w", encoding="utf-8", newline="").write(text.replace(anchor, repl))
    try:
        red = dotnet_test(proj, f"FullyQualifiedName~{name}", f"sab-{sid}-red")
    finally:
        open(path, "wb").write(orig)
    info["restored_sha_ok"] = hashlib.sha256(open(path, "rb").read()).hexdigest() == hashlib.sha256(orig).hexdigest()
    names = red.pop("_names", [])
    info["red"] = {k: v for k, v in red.items() if k != "build_error"} | ({"build_error": True} if "build_error" in red else {})
    info["named_not_passed"] = "build_error" not in red and any(method(x) == name for x in red.get("not_passed", []))
    back = dotnet_test(proj, f"FullyQualifiedName~{name}", f"sab-{sid}-green")
    back.pop("_names", None)
    info["green_after"] = back
    info["tree_clean"] = git("status", "--porcelain", "--untracked-files=no").stdout == ""
    ok = info["named_not_passed"] and info["restored_sha_ok"] and green(back) and info["tree_clean"]
    step(f"sab-{sid}", ok, json.dumps(info, ensure_ascii=False, indent=1) + "\n", tests=names)

print(json.dumps({"results": results}, ensure_ascii=False))
sys.exit(0 if all(ok for _, ok in results) else 1)
