#!/usr/bin/env python3
"""MOD-0018-FU31 DL-1 (AUTH-FU31-DL1) — CT acceptance evidence run, version 02 (v01 + per-test name lists; the v01 run was stopped before any test and is not recorded).

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-11/mod-0018-fu31-dl1/auth-fu31-dl1-kanit-02.py <OUT>

Every step writes NNN-<name>.exit.txt / .stdout.txt / .stderr.txt into OUT. Test runs write a compact JSON summary of
their TRX (counters + names of non-passed tests) instead of the TRX itself; the TRX goes to a temp directory. The
V2 / V4 / V5 steps also write NNN-<name>.tests.txt: one "<outcome>\t<test name>" line per test, sorted, so an acceptance
list row can cite the exact line of the test it relies on.
Steps:
  scope      git diff --name-only BASE..HEAD equals the 39 allowed paths (AC-17); diff --check; no '-' line in the three
             Platform AuditLog files (AC-32 (1))
  ac16       pack_approval check --ref HEAD --deferred = 0, and on a dangling commit whose pack has one character
             replaced by a space = non-zero (AC-16 sabotage); the dangling commit is never referenced
  v3         Auth API Release build, 0 errors
  v2         full Auth Application tests (owned Mongo), 0 failed, 0 not executed
  v4         Web build + Web tests filter Governance|RoleAssignments, 0 failed
  v5         Platform Audit tests (owned Mongo), 0 failed, 0 not executed
  sab-<id>   CT sample of sabotages (spec file sabotaj-specs-01.py, the worker's specs, run here independently): each
             edit's anchor occurs exactly once, the named tests go red, restore, the same filter is green, tree clean
The script exits 0 only when every step meets its expectation. It restores every file it edits (try/finally).
"""
import importlib.util, json, os, subprocess, sys, tempfile, time, hashlib
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "603802760e1cb51eff6e581a1138f7545daa13e3"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md"
AUTH = "services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj"
WEB = "frontend/Diten.Web.Tests/Diten.Web.Tests.csproj"
PLAT = "services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj"
SAMPLE = ["AC1-de", "AC10", "R1-4", "AC9-ii", "AC15", "AC28-1", "AC31-3", "R1-1a", "R1-2", "AC29-granted", "E1", "AC14-ar"]
ENV = dict(os.environ, DITEN_TEST_MONGOD="/opt/homebrew/bin/mongod", DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu31-kanit02-")
n = 0
results = []


def step(name, ok, stdout, stderr="", code=None, tests=None):
    global n
    n += 1
    p = os.path.join(OUT, f"{n:03d}-{name}")
    if tests is not None:
        open(p + ".tests.txt", "w", encoding="utf-8").write("\n".join(tests) + "\n")
    open(p + ".stdout.txt", "w", encoding="utf-8").write(stdout)
    open(p + ".stderr.txt", "w", encoding="utf-8").write(stderr)
    open(p + ".exit.txt", "w", encoding="utf-8").write(f"{0 if code is None else code}\n")
    results.append((f"{n:03d}-{name}", ok))
    print(f"{n:03d}-{name}: {'geçti' if ok else 'KALDI'}", flush=True)


def sh(cmd, **kw):
    return subprocess.run(cmd, capture_output=True, text=True, env=ENV, **kw)


def wait_load():
    for _ in range(16):
        if float(sh(["sysctl", "-n", "vm.loadavg"]).stdout.split()[1]) < 12:
            return
        time.sleep(60)


def trx_summary(path):
    r = ET.parse(path).getroot()
    c = r.find(".//t:Counters", NS)
    failed = sorted(u.get("testName") for u in r.iterfind(".//t:UnitTestResult", NS) if u.get("outcome") != "Passed")
    names = sorted(f"{u.get('outcome')}\t{u.get('testName')}" for u in r.iterfind(".//t:UnitTestResult", NS))
    return {k: int(c.get(k)) for k in ("total", "executed", "passed", "failed", "notExecuted")} | {"not_passed": failed, "_names": names}


def dotnet_test(project, flt, tag, build=True):
    wait_load()
    if build:
        b = sh(["dotnet", "build", project, "-c", "Debug"])
        if b.returncode != 0:
            return {"build_error": b.stdout[-3000:]}
    trx = f"{tag}.trx"
    cmd = ["dotnet", "test", project, "-c", "Debug", "--no-build", "--results-directory", TMP, "--logger", f"trx;LogFileName={trx}"]
    if flt:
        cmd += ["--filter", flt]
    t = sh(cmd)
    p = os.path.join(TMP, trx)
    if not os.path.exists(p):
        return {"no_trx": t.stdout[-3000:], "rc": t.returncode}
    s = trx_summary(p)
    s["rc"] = t.returncode
    return s


def git(*a):
    return sh(["git", *a])


# ── scope ──────────────────────────────────────────────────────────────────────────────────────────────────────────
allowed = set(l.strip() for l in open(os.path.join(HERE, "izinli-yollar-01.txt"), encoding="utf-8") if l.strip())
ev_dir = os.path.relpath(HERE, os.getcwd()).replace(os.sep, "/") + "/"
changed = set(git("diff", "--name-only", BASE + "..HEAD").stdout.split())
code_changed = {p for p in changed if not p.startswith(ev_dir)}
chk = git("diff", "--check", BASE + "..HEAD")
pl = git("diff", "--unified=0", BASE, "HEAD", "--",
         "frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx",
         "frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.tr.resx",
         "frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml")
minus = [l for l in pl.stdout.splitlines() if l.startswith("-") and not l.startswith("---")]
scope = {"head": git("rev-parse", "HEAD").stdout.strip(), "base": BASE, "evidence_dir": ev_dir,
         "allowed": len(allowed), "code_changed": len(code_changed),
         "changed_not_allowed": sorted(code_changed - allowed), "allowed_not_changed": sorted(allowed - code_changed),
         "other_changes_outside_evidence_dir": sorted(p for p in changed - code_changed if not p.startswith(ev_dir)),
         "diff_check_rc": chk.returncode, "diff_check_out": chk.stdout[:2000], "ac32_1_minus_lines": minus}
step("scope-AC17-AC32-1", code_changed == allowed and chk.returncode == 0 and not minus, json.dumps(scope, ensure_ascii=False, indent=1))

# ── AC-16 ──────────────────────────────────────────────────────────────────────────────────────────────────────────
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", "HEAD", "--deferred"])
blob = git("show", "HEAD:" + PACK).stdout
step("AC16-check-deferred", r.returncode == 0,
     f"pack sha256 at HEAD: {hashlib.sha256(blob.encode()).hexdigest()}\n" + r.stdout, r.stderr, r.returncode)
i = blob.index("Viewer")
sab = blob[:i] + " " + blob[i + 1:]
idx = os.path.join(TMP, "ac16-index")
ienv = dict(ENV, GIT_INDEX_FILE=idx)
subprocess.run(["git", "read-tree", "HEAD"], env=ienv, check=True)
bsha = subprocess.run(["git", "hash-object", "-w", "--stdin"], input=sab, capture_output=True, text=True, check=True).stdout.strip()
mode = git("ls-tree", "HEAD", PACK).stdout.split()[0]
subprocess.run(["git", "update-index", "--cacheinfo", f"{mode},{bsha},{PACK}"], env=ienv, check=True)
tree = subprocess.run(["git", "write-tree"], env=ienv, capture_output=True, text=True, check=True).stdout.strip()
cenv = dict(ENV, GIT_AUTHOR_NAME="CT", GIT_AUTHOR_EMAIL="ct@local", GIT_COMMITTER_NAME="CT", GIT_COMMITTER_EMAIL="ct@local")
csha = subprocess.run(["git", "commit-tree", tree, "-p", "HEAD", "-m", "AC-16 sabotage (dangling, never referenced)"],
                      env=cenv, capture_output=True, text=True, check=True).stdout.strip()
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", csha, "--deferred"])
step("AC16-sabotage-one-char-space", r.returncode != 0,
     f"dangling commit {csha}; sabotaged pack sha256 {hashlib.sha256(sab.encode()).hexdigest()}\n" + r.stdout, r.stderr, r.returncode)

# ── V3 / V2 / V4 / V5 ──────────────────────────────────────────────────────────────────────────────────────────────
wait_load()
b = sh(["dotnet", "build", "services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj", "-c", "Release"])
tail = "\n".join(b.stdout.splitlines()[-12:])
step("V3-auth-api-release-build", b.returncode == 0, tail, "", b.returncode)

s = dotnet_test(AUTH, None, "v2-auth-full")
names = s.pop("_names", [])
step("V2-auth-application-full", s.get("failed") == 0 and s.get("notExecuted") == 0 and s.get("total", 0) > 3000, json.dumps(s, indent=1), tests=names)

wait_load()
b = sh(["dotnet", "build", "frontend/Diten.Web/Diten.Web.csproj", "-c", "Debug"])
step("V4-web-build", b.returncode == 0, "\n".join(b.stdout.splitlines()[-12:]), "", b.returncode)
s = dotnet_test(WEB, "FullyQualifiedName~Governance|FullyQualifiedName~RoleAssignments", "v4-web")
names = s.pop("_names", [])
step("V4-web-governance-roleassignments", s.get("failed") == 0 and s.get("total", 0) > 0, json.dumps(s, indent=1), tests=names)

s = dotnet_test(PLAT, "FullyQualifiedName~Diten.Platform.Application.Tests.Audit", "v5-platform-audit")
names = s.pop("_names", [])
step("V5-AC32-4ii-platform-audit", s.get("failed") == 0 and s.get("notExecuted") == 0 and s.get("total", 0) > 0, json.dumps(s, indent=1), tests=names)

# ── CT sabotage sample ─────────────────────────────────────────────────────────────────────────────────────────────
spec = importlib.util.spec_from_file_location("sabotaj_specs_01", os.path.join(HERE, "sabotaj-specs-01.py"))
mod = importlib.util.module_from_spec(spec)
spec.loader.exec_module(mod)
specs = {x["id"]: x for x in mod.SPECS}
for sid in SAMPLE:
    sp = specs[sid]
    proj = WEB if sp.get("web") else AUTH
    orig, anchors = {}, []
    try:
        for f, old, new in sp["edits"]:
            cur = open(f, encoding="utf-8").read()
            orig.setdefault(f, cur)
            anchors.append({"file": f, "anchor_count": cur.count(old)})
            if cur.count(old) != 1:
                raise RuntimeError(f"anchor count {cur.count(old)} in {f}")
            open(f, "w", encoding="utf-8").write(cur.replace(old, new))
        red = dotnet_test(proj, sp["filter"], f"sab-{sid}-red")
    except RuntimeError as e:
        red = {"anchor_error": str(e)}
    finally:
        for f, s0 in orig.items():
            open(f, "w", encoding="utf-8").write(s0)
    clean = git("status", "--porcelain", "--untracked-files=no").stdout.strip() == ""
    green = dotnet_test(proj, sp["filter"], f"sab-{sid}-green")
    red.pop("_names", None)
    green.pop("_names", None)
    expect = sp.get("expect", [])
    ok_red = "not_passed" in red and red.get("failed", 0) > 0 and all(any(e in t for t in red["not_passed"]) for e in expect)
    ok_green = green.get("failed") == 0 and green.get("notExecuted") == 0 and green.get("total", 0) > 0
    rec = {"id": sid, "ac": sp["ac"], "anchors": anchors, "expect": expect, "red": red, "green": green, "tree_clean_after_restore": clean}
    step(f"sab-{sid}", ok_red and ok_green and clean, json.dumps(rec, ensure_ascii=False, indent=1))

summary = "\n".join(f"{k}: {'geçti' if ok else 'KALDI'}" for k, ok in results)
passed = sum(1 for _, ok in results if ok)
open(os.path.join(OUT, "sonuc.txt"), "w", encoding="utf-8").write(f"{summary}\nzorunlu geçti {passed} / {len(results)}\n")
print(f"zorunlu geçti {passed} / {len(results)}")
sys.exit(0 if passed == len(results) else 1)
