#!/usr/bin/env python3
"""MOD-0021-FU03 DL-1 (AUDIT-FU03-DL1) — CT · Denetim acceptance evidence run, version 02 (kanit-01 + the AC-4 suites the independent verification asked for).

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-12/mod-0021-fu03-dl1/kabul-01/audit-fu03-dl1-kanit-02.py <OUT>

Each step writes NNN-<name>.exit.txt / .stdout.txt / .stderr.txt into OUT; test steps write a JSON summary of the TRX
(counters + non-passed names) and NNN-<name>.tests.txt ("<outcome>\\t<test name>" per test, sorted).
Steps:
  scope      code files changed since BASE (Expected HEAD of prompt v1.3) all lie under izinli-yollar-01.txt (a line
             ending in '/' is a folder); git diff --check clean; nothing changed under tests/architecture/audit-ledger/
             (AC-24) nor in the CRM, SupplyChain, Procurement, Inventory, PVG or Platform services (AC-4, XMC-001)
  pack       pack_approval check --ref HEAD = 0
  lib        CentralAudit library tests, full: 0 failed, 0 not executed; the 7 named DL-1 tests passed (AC-1/2/3/5/30)
  arch       architecture tests, filter AuditTrailStandard: 0 failed; RunnerCall_InSourceTypeFixture_CountsAsWriterTrail
             passed (AC-38, AC-24)
  crm        CRM Application tests, full (owned Mongo): 0 failed (AC-4)
  inv        Inventory tests, FULL (owned Mongo): 0 failed (AC-4)
  sc         SupplyChain tests, filter CentralAudit, MOD0183_TEST_MONGO = this run's own single-member replica set
             (mongod on a free 127.0.0.1 port, temp dbpath, stopped by its own PID at the end): 0 failed (AC-4)
  proc       Procurement Api tests, filter CentralAudit: 0 failed (AC-4)
  plat       Platform Application tests, filter CentralAuditAppendMongoTests (owned Mongo): 0 failed (prompt DOĞRULA 6)
  build-*    Release build of the CRM, Inventory, Procurement, SupplyChain APIs: exit 0 (AC-4, AC-30)
  sab-*      CT's own sabotages (anchor found exactly once): the NAMED test is not passed; original bytes written back
             (sha checked), the same project green again, tree clean.
               S-A AC-5  runner abandons while the ambient event is still set
               S-B AC-1  Core csproj gains a MediatR PackageReference (restore closure)
               S-C AC-38 the fixture handler no longer calls RunAsync
               S-D AC-3  the behavior also takes the recorder
Exit 0 only when every step meets its expectation.
"""
import hashlib, json, os, shutil, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "57d1b48fbadab5b652c8a7937e017831cde0a0a4"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0021-FU03-central-audit-forwarder-extensions.md"
LIB = "services/Diten.Building.Blocks/Diten.BuildingBlocks.CentralAudit.Tests"
ARCH = "tests/architecture/TenantArchitecture.ArchitectureTests"
CRM = "services/Diten.CrmService/tests/Diten.CrmService.Application.Tests"
INV = "services/Diten.InventoryService/tests/Diten.InventoryService.Tests"
SC = "services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests"
PROC = "services/Diten.ProcurementService/tests/Diten.ProcurementService.Api.Tests"
PLAT = "services/Diten.Platform/tests/Diten.Platform.Application.Tests"
BEH = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditBehavior.cs"
APIS = ["services/Diten.CrmService", "services/Diten.InventoryService", "services/Diten.ProcurementService",
        "services/Diten.SupplyChainService"]
UNTOUCHED = ["tests/architecture/audit-ledger/", "services/Diten.CrmService/", "services/Diten.SupplyChainService/",
             "services/Diten.ProcurementService/", "services/Diten.InventoryService/", "services/Diten.PvgService/",
             "services/Diten.Platform/", "services/Diten.Platform.Common/", "services/Diten.Platform.Contracts/"]
DL1_TESTS = ["Core_assembly_does_not_reference_MediatR", "Runner_body_enlisting_in_a_transaction_writes_the_row_in_that_transaction",
             "AddCentralAuditCore_registers_no_pipeline_behavior", "Behavior_takes_only_the_runner_and_has_no_recorder_dependency",
             "Runner_and_behavior_write_identical_rows_for_the_same_declaration", "Runner_restores_ambient_when_the_body_throws",
             "Outbox_store_interface_members_are_exactly_the_v1_set"]
RUNNER = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditCommandRunner.cs"
CORE = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/Diten.BuildingBlocks.CentralAudit.Core.csproj"
ARCHT = "tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs"
SAB = [
 ("S-A", RUNNER, LIB, "            failure = ExceptionDispatchInfo.Capture(exception);\n        }",
  "            failure = ExceptionDispatchInfo.Capture(exception);\n            await _recorder.AbandonAsync(pending);\n            failure.Throw();\n        }",
  "Runner_restores_ambient_when_the_body_throws"),
 ("S-B", CORE, LIB, '    <PackageReference Include="MongoDB.Driver" Version="2.27.0" />',
  '    <PackageReference Include="MongoDB.Driver" Version="2.27.0" />\n    <PackageReference Include="MediatR" Version="12.3.0" />',
  "Core_assembly_does_not_reference_MediatR"),
 ("S-C", ARCHT, ARCH, "=> runner.RunAsync<CaseView>(command,", "=> cases.SaveAsync(command, ct); object _ = (command,",
  "RunnerCall_InSourceTypeFixture_CountsAsWriterTrail"),
 ("S-D", BEH, LIB, "public CentralAuditBehavior(ICentralAuditCommandRunner runner)",
  "public CentralAuditBehavior(ICentralAuditCommandRunner runner, CentralAuditRecorder recorder)",
  "Behavior_takes_only_the_runner_and_has_no_recorder_dependency"),
]
MONGOD = shutil.which("mongod") or ""
ENV = dict(os.environ, DITEN_TEST_MONGOD=MONGOD, DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu03dl1-kanit-")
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


def passed(s, name):
    return any(l.startswith("Passed\t") and (l.endswith("." + name) or l == f"Passed\t{name}") for l in s.get("_names", []))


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
test_step("lib-AC1-2-3-5-30", LIB, None, DL1_TESTS)
test_step("arch-AC24-AC38", ARCH, "FullyQualifiedName~AuditTrailStandard", ["RunnerCall_InSourceTypeFixture_CountsAsWriterTrail"])
test_step("crm-AC4", CRM, None)
test_step("inv-AC4", INV, None)

# own single-member replica set for SupplyChain (MOD0183_TEST_MONGO)
import socket
_s = socket.socket(); _s.bind(("127.0.0.1", 0)); PORT = _s.getsockname()[1]; _s.close()
DBP = os.path.join(TMP, "rs-db"); os.makedirs(DBP)
mongod = subprocess.Popen([MONGOD, "--replSet", "rsfu03", "--port", str(PORT), "--bind_ip", "127.0.0.1", "--dbpath", DBP,
                           "--logpath", os.path.join(TMP, "rs.log")], stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL)
try:
    init = None
    for _ in range(30):
        init = sh(["mongosh", "--quiet", f"mongodb://127.0.0.1:{PORT}/?directConnection=true", "--eval",
                   f"try {{ rs.status().ok }} catch (e) {{ rs.initiate({{_id:'rsfu03',members:[{{_id:0,host:'127.0.0.1:{PORT}'}}]}}).ok }}"])
        if init.returncode == 0:
            break
        time.sleep(1)
    for _ in range(30):
        st = sh(["mongosh", "--quiet", f"mongodb://127.0.0.1:{PORT}/?directConnection=true", "--eval", "db.hello().isWritablePrimary"])
        if st.stdout.strip() == "true":
            break
        time.sleep(1)
    step("rs-start", st.stdout.strip() == "true", f"replica set rsfu03 on a free local port, primary={st.stdout.strip()}\n")
    ENV["MOD0183_TEST_MONGO"] = f"mongodb://127.0.0.1:{PORT}/?replicaSet=rsfu03"
    test_step("sc-AC4", SC, "FullyQualifiedName~CentralAudit")
    del ENV["MOD0183_TEST_MONGO"]
finally:
    mongod.terminate()
    try:
        mongod.wait(timeout=60)
    except subprocess.TimeoutExpired:
        mongod.kill()
test_step("proc-AC4", PROC, "FullyQualifiedName~CentralAudit")
test_step("plat-DOGRULA6", PLAT, "FullyQualifiedName~CentralAuditAppendMongoTests")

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
    info["named_not_passed"] = "build_error" not in red and any(x.endswith(name) for x in red.get("not_passed", []))
    back = dotnet_test(proj, f"FullyQualifiedName~{name}", f"sab-{sid}-green")
    back.pop("_names", None)
    info["green_after"] = back
    info["tree_clean"] = git("status", "--porcelain", "--untracked-files=no").stdout == ""
    ok = info["named_not_passed"] and info["restored_sha_ok"] and green(back) and info["tree_clean"]
    step(f"sab-{sid}", ok, json.dumps(info, ensure_ascii=False, indent=1) + "\n", tests=names)

print(json.dumps({"results": results}, ensure_ascii=False))
sys.exit(0 if all(ok for _, ok in results) else 1)
