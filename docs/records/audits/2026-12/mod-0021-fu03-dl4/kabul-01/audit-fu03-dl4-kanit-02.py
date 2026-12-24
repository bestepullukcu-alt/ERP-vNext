#!/usr/bin/env python3
"""MOD-0021-FU03 DL-4 (AUDIT-FU03-DL4) — CT · Denetim acceptance evidence run, version 02 (Inventory only).

kanit-01 (same code tree) passed 23 of 24 steps; step 007 inv-AC4 had ONE failed test,
OutboundRecoveryTests.AC71_ii_a_batch_committed_before_transaction_B_is_completed_with_the_same_keys_and_one_reservation_set.
DL-4 changes no Inventory file (kanit-01 step 001). The same test failed under load in the DL-2 acceptance (kanit-540-10)
on another code tree. This run re-measures Inventory on THIS code tree:
  head        the HEAD measured, and the code diff against kanit-01's code tree (expected: none outside kabul-01)
  inv-full    the full Inventory test suite once: 0 failed (performance tests skipped in source are allowed as in kanit-01)
  ac71-1..10  the failing test alone, ten times: passed each time
Run through scripts/run_record.py:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-12/mod-0021-fu03-dl4/kabul-01/audit-fu03-dl4-kanit-02.py <OUT>
Exit 0 only when every step meets its expectation.
"""
import hashlib, json, os, shutil, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "5e0fa0f0af764cd2d38f29028dc91d3b3e48d2e9"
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
             "services/Diten.Platform.Common/", "services/Diten.Platform.Contracts/",
             "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/"]
PLATFORM_SRC_ONLY = "services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs"
GUARD = "frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs"
DL4_TESTS = ["Read_record_is_written_before_the_caller_receives_data", "Read_of_missing_or_foreign_entity_writes_no_record",
 "Read_request_without_request_type_is_refused_before_load", "Read_event_name_reaches_the_platform_payload",
 "Sensitive_read_returns_no_data_when_its_record_cannot_be_written", "Read_recorder_has_no_best_effort_mode",
 "Read_row_is_written_with_PendingV2_status", "Read_record_carries_no_field_value", "Read_request_has_no_tenant_member",
 "Read_record_tenant_is_the_scope_tenant", "Read_without_a_resolved_scope_is_refused_before_load",
 "The_platform_enum_mirror_matches_AuditEnums_cs", "Event_name_not_in_the_service_catalog_is_refused",
 "Failure_reason_and_read_request_type_outside_the_catalog_never_reach_the_record"]
PLAT_TESTS = ["Outbox_mapper_accepts_read_operation", "Same_event_id_sent_twice_leaves_one_central_record",
 "Read_with_event_name_reaches_the_central_record"]
CORE = "services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/"
RR = CORE + "CentralAuditReadRecorder.cs"
SAB = [
 ("S-A", RR, LIB, "        if (data is null)\n", "        if (false && data is null)\n", "Read_of_missing_or_foreign_entity_writes_no_record"),
 ("S-B", RR, LIB, "            Status = CentralAuditOutboxStatus.PendingV2,\n", "            Status = CentralAuditOutboxStatus.Pending,\n",
  "Read_row_is_written_with_PendingV2_status"),
 ("S-C", RR, LIB, "            TenantId = _scope.TenantId,\n", "            TenantId = Guid.NewGuid(),\n", "Read_record_tenant_is_the_scope_tenant"),
 ("S-D", RR, LIB, "await _store.InsertAsync(row, CancellationToken.None);", "_ = _store.InsertAsync(row, CancellationToken.None);",
  "Read_record_is_written_before_the_caller_receives_data"),
 ("S-E", CORE + "CentralAuditPlatformValues.cs", LIB, "[ReadOperation] = 17", "[ReadOperation] = 18",
  "The_platform_enum_mirror_matches_AuditEnums_cs"),
 ("S-F", PLATFORM_SRC_ONLY, PLAT, "    Read = 17\n", "    Read = 117\n", "Outbox_mapper_accepts_read_operation"),
 ("S-G", "frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx", WEB,
  'name="AuditLog.Operation.Read" xml:space="preserve"><value>Read</value>',
  'name="AuditLog.Operation.Read" xml:space="preserve"><value>Reading</value>', "Platform_audit_log_resx_only_adds_the_skip_label"),
]
MONGOD = shutil.which("mongod") or ""
ENV = dict(os.environ, DITEN_TEST_MONGOD=MONGOD, DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu03dl4-kanit02-")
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



AC71 = "AC71_ii_a_batch_committed_before_transaction_B_is_completed_with_the_same_keys_and_one_reservation_set"
KANIT01_CODE = "f9a6d51b7b2ca09cf88ea21f990817d5dde67272"
d = git("diff", "--name-only", KANIT01_CODE + "..HEAD").stdout.split()
other = [p for p in d if not p.startswith("docs/records/audits/2026-12/mod-0021-fu03-dl4/kabul-01/")]
step("head", not other, json.dumps({"head": git("rev-parse", "HEAD").stdout.strip(), "kanit01_code_tree": KANIT01_CODE,
     "changed_outside_kabul01": other}, indent=1) + "\n")
test_step("inv-full", INV, None)
for i in range(1, 11):
    test_step(f"ac71-{i}", INV, "FullyQualifiedName~OutboundRecoveryTests." + AC71, [AC71])
shutil.rmtree(TMP, ignore_errors=True)
print(json.dumps({"results": results}, ensure_ascii=False))
sys.exit(0 if all(ok for _, ok in results) else 1)
