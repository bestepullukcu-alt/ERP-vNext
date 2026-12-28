#!/usr/bin/env python3
"""MOD-0021-FU03 DL-3 (AUDIT-FU03-DL3) — CT · Denetim acceptance evidence run, version 02 (kabul-02).

kanit-01 of kabul-01 measured the branch on base 5e0fa0f0a. After #573 (DL-4) was merged into main (023c868f6), main was
merged into this branch (conflicts in CentralAuditOutboxRecord.IsV2 and CentralAuditAppendMongoTests resolved by keeping
both sides). This version is the same script with BASE = 023c868f6 and the whole DL-3 record folder outside the scope check.

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-12/mod-0021-fu03-dl3/kabul-02/audit-fu03-dl3-kanit-02.py <OUT>

Same step format as the DL-4 kanit-01 script. Steps:
  scope      code files changed since BASE (main after #573, 023c868f6) all lie under izinli-yollar-01.txt;
             git diff --check clean; nothing changed under tests/architecture/, the four consumer services, PVG, Platform
             production code, Abstractions other than ICentralAuditFieldCatalog.cs (AC-4, AC-24, XMC-001)
  pack       pack_approval check --ref HEAD = 0
  lib        CentralAudit library tests, full (owned Mongo): 0 failed, 0 not executed; every DL-3 test name passed
  arch, xdb, crm, inv, sc, proc   as in DL-4 (AC-4, AC-24)
  plat       Platform filter Audit (owned Mongo): 0 failed; AC-12 Platform case passed
  build-*    Release build of the four consumer APIs: exit 0
  sab-*      CT's own sabotages (anchor found exactly once), each on its own: the NAMED test is not passed; original bytes
             written back (sha checked), the same test green again, tree clean.
               S-A AC-34 the merge no longer filters on the awaiting statuses (a released row is reopened)
               S-B AC-12 the Platform payload no longer carries changedFields
               S-C AC-10 the name format is no longer checked
               S-D AC-11 the catalog no longer refuses a name
               S-E AC-34 the merged names are no longer de-duplicated
               S-F CT decision 1 the not-enlisted Failed row is no longer written
               S-G DL-2 low finding (ii) an aborted attempt's enlistment counts again
Exit 0 only when every step meets its expectation.
"""
import hashlib, json, os, shutil, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "023c868f6cbee8b90357856d9476651fb240901d"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md"
LIB = "services/Diten.Building.Blocks/tests/Diten.BuildingBlocks.CentralAudit.Tests"
WEB = "frontend/Diten.Web.Tests"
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
             "services/Diten.Platform/src/", "services/Diten.Platform.Common/", "services/Diten.Platform.Contracts/", "frontend/"]
ABS = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/"
ABS_ONLY = ABS + "ICentralAuditFieldCatalog.cs"
DL3_TESTS = ["Changed_fields_api_has_no_value_carrying_overload", "Changed_field_not_in_the_catalog_is_refused_before_the_body_runs",
 "Changed_field_name_with_spaces_or_value_shape_is_refused", "Changed_fields_are_capped_at_100_names_of_64_chars",
 "Changed_names_survive_a_crash_between_commit_and_completion", "Second_transaction_of_one_command_adds_its_changed_names_to_the_same_row",
 "Aborted_second_transaction_leaves_only_the_first_names", "Merged_changed_names_over_100_fail_the_second_transaction",
 "Merged_changed_names_are_unique_and_ordinal_sorted", "Merge_never_reopens_a_released_delivered_or_abandoned_row",
 "Regulated_command_never_succeeds_without_enlisting", "Classifier_failure_never_hides_the_body_exception",
 "Retried_transaction_callback_does_not_double_count_enlistment_or_names",
 "Classifier_exception_abandons_the_event_and_reaches_the_caller", "Outbox_store_interface_members_are_exactly_the_v1_set"]
PLAT_TESTS = ["Changed_field_names_reach_the_central_record_as_metadata", "Same_event_id_sent_twice_leaves_one_central_record"]
CORE = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/"
SAB = [
 ("S-A", CORE + "CentralAuditOutboxStore.cs", LIB,
  "x => x.Id == existing.Id\n                 && (x.Status == CentralAuditOutboxStatus.AwaitingCommand || x.Status == CentralAuditOutboxStatus.AwaitingCommandV2),",
  "x => x.Id == existing.Id,", "Merge_never_reopens_a_released_delivered_or_abandoned_row"),
 ("S-B", CORE + "PlatformCentralAuditClient.cs", PLAT, '            metadata["changedFields"] = changedFields;\n',
  "            _ = changedFields;\n", "Changed_field_names_reach_the_central_record_as_metadata"),
 ("S-C", CORE + "CentralAuditChangedFields.cs", LIB, "|| !NameFormat().IsMatch(name))", "|| (false && !NameFormat().IsMatch(name)))",
  "Changed_field_name_with_spaces_or_value_shape_is_refused"),
 ("S-D", CORE + "CentralAuditChangedFields.cs", LIB, "            if (!permitted.Contains(name))\n",
  "            if (false && !permitted.Contains(name))\n", "Changed_field_not_in_the_catalog_is_refused_before_the_body_runs"),
 ("S-E", CORE + "CentralAuditOutboxStore.cs", LIB, "            .Distinct(StringComparer.Ordinal)\n", "",
  "Merged_changed_names_are_unique_and_ordinal_sorted"),
 ("S-F", CORE + "CentralAuditCommandRunner.cs", LIB,
  "V2 status, the library's reason code (catalog-exempt), no names.\n            await _recorder.RecordRefusalAsync(",
  "V2 status, the library's reason code (catalog-exempt), no names.\n            if (false) await _recorder.RecordRefusalAsync(",
  "Regulated_command_never_succeeds_without_enlisting"),
 ("S-G", CORE + "CentralAuditRecorder.cs", LIB, "pending.MarkEnlisted(AttemptOf(session));", "pending.MarkEnlisted(null);",
  "Retried_transaction_callback_does_not_double_count_enlistment_or_names"),
]
MONGOD = shutil.which("mongod") or ""
ENV = dict(os.environ, DITEN_TEST_MONGOD=MONGOD, DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu03dl3-kanit02-")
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
ev_dir = os.path.relpath(os.path.dirname(HERE), ROOT).replace(os.sep, "/") + "/"  # all DL-3 records (kabul-01 + kabul-02)
allowed = [l.strip() for l in open(os.path.join(HERE, "izinli-yollar-01.txt"), encoding="utf-8") if l.strip()]
changed = [p for p in git("diff", "--name-only", BASE + "..HEAD").stdout.split() if not p.startswith(ev_dir)]
outside = [p for p in changed if not any(p == a or (a.endswith("/") and p.startswith(a)) for a in allowed)]
touched = {u: [p for p in changed if p.startswith(u)] for u in UNTOUCHED}
abs_other = [p for p in changed if p.startswith(ABS) and p != ABS_ONLY]
chk = git("diff", "--check", BASE + "..HEAD", "--", ".", ":(exclude)" + ev_dir.rstrip("/"))
ok = (bool(changed) and not outside and not any(touched.values()) and not abs_other
      and chk.returncode == 0 and not chk.stdout)
step("scope-AC4-AC24", ok, json.dumps({"head": git("rev-parse", "HEAD").stdout.strip(), "base": BASE,
     "code_changed": changed, "outside_allowed": outside, "untouched_violations": touched,
     "abstractions_other_than_field_catalog": abs_other,
     "diff_check_rc": chk.returncode, "diff_check_out": chk.stdout}, indent=1) + "\n")

# ── pack approval ─────────────────────────────────────────────────────────
pa = sh([sys.executable, "scripts/pack_approval.py", "check", PACK, "--ref", "HEAD"])
step("pack-approval", pa.returncode == 0, pa.stdout, pa.stderr, pa.returncode)

# ── tests ─────────────────────────────────────────────────────────────────
test_step("lib-DL3", LIB, None, DL3_TESTS)
test_step("arch-AC24", ARCH, "FullyQualifiedName~AuditTrailStandard|FullyQualifiedName~MongoTestDatabaseGuard")
x = sh(["bash", "scripts/check_cross_db_enforcement.sh"])
step("xdb", x.returncode == 0, x.stdout[-6000:], x.stderr[-3000:], x.returncode)
test_step("crm-AC4", CRM, None)
test_step("inv-AC4", INV, None)

# own single-member replica set for SupplyChain (MOD0183_TEST_MONGO)
import socket
_s = socket.socket(); _s.bind(("127.0.0.1", 0)); PORT = _s.getsockname()[1]; _s.close()
DBP = os.path.join(TMP, "rs-db"); os.makedirs(DBP)
mongod = subprocess.Popen([MONGOD, "--replSet", "rsfu03d3", "--port", str(PORT), "--bind_ip", "127.0.0.1", "--dbpath", DBP,
                           "--logpath", os.path.join(TMP, "rs.log")], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
try:
    init = None
    for _ in range(30):
        init = sh(["mongosh", "--quiet", f"mongodb://127.0.0.1:{PORT}/?directConnection=true", "--eval",
                   f"try {{ rs.status().ok }} catch (e) {{ rs.initiate({{_id:'rsfu03d3',members:[{{_id:0,host:'127.0.0.1:{PORT}'}}]}}).ok }}"])
        if init.returncode == 0:
            break
        time.sleep(1)
    for _ in range(30):
        st = sh(["mongosh", "--quiet", f"mongodb://127.0.0.1:{PORT}/?directConnection=true", "--eval", "db.hello().isWritablePrimary"])
        if st.stdout.strip() == "true":
            break
        time.sleep(1)
    step("rs-start", st.stdout.strip() == "true", f"replica set rsfu03d3 on a free local port, primary={st.stdout.strip()}\n")
    ENV["MOD0183_TEST_MONGO"] = f"mongodb://127.0.0.1:{PORT}/?replicaSet=rsfu03d3"
    test_step("sc-AC4", SC, "FullyQualifiedName~CentralAudit")
    del ENV["MOD0183_TEST_MONGO"]
finally:
    mongod.terminate()
    try:
        mongod.wait(timeout=60)
    except subprocess.TimeoutExpired:
        mongod.kill()
test_step("proc-AC4", PROC, "FullyQualifiedName~CentralAudit")
test_step("plat-AC12", PLAT, "FullyQualifiedName~Audit", PLAT_TESTS)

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
