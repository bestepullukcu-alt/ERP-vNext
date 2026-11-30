#!/usr/bin/env python3
"""MOD-0018-FU31 DL-2 (AUTH-FU31-DL2) — CT acceptance evidence run, version 02.

Version 02 differs from 01 in one line only: `git diff --check` excludes this evidence directory, as the scope
set already did. Run 01 (kanit-01) failed scope-AC17 only because the committed sabotage patches carry one-space
context lines; the code diff alone was clean (rc 0).

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-11/mod-0018-fu31-dl2/kabul-01/auth-fu31-dl2-kanit-02.py <OUT>

Each step writes NNN-<name>.exit.txt / .stdout.txt / .stderr.txt into OUT; test steps write a compact JSON summary of the
TRX (counters + non-passed names) and, for V1 / V2, NNN-<name>.tests.txt ("<outcome>\\t<test name>" per test, sorted).
Steps:
  scope      code files changed since BASE (outside this evidence dir) are a subset of the 11 allowed paths (AC-17);
             git diff --check clean
  ac17-sab   a dangling commit that adds a file outside the list → the same comparison reports it (AC-17 sabotage)
  ac16       pack_approval check --ref HEAD --deferred = 0; on a dangling commit whose pack has one character replaced
             by a space ≠ 0 (AC-16 sabotage). Dangling commits are never referenced.
  v3         Auth API Release build, 0 errors
  v1         Auth tests, filter Authorization|Roles|Operational (owned Mongo): 0 failed, 0 not executed
  v2         full Auth Application tests (owned Mongo): 0 failed, 0 not executed
  sab-<id>   CT sample of the worker's sabotage patches (sabotaj-yamalari-01.md, the worker's git diffs, applied here
             independently with git apply): the patch applies cleanly, the named tests go red, git apply -R restores,
             the same filter is green, tree clean.
  sab-R1-*/R2-*  the same for every patch of the two CT correction rounds (isci-duzeltme-tur1-01.md,
             isci-duzeltme-tur2-01.md; "### <id>" sections) except the anchor-removal controls (R1-2b, R2-both-anchors),
             which R2-1 and R2-2 split into one anchor each.
Exit 0 only when every step meets its expectation.
"""
import json, os, re, subprocess, sys, tempfile, time, hashlib
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "e2c008d09b9556267475e06632a56a4c1da646e4"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md"
AUTH = "services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj"
SABFILTER = "FullyQualifiedName~Q10aViewerOutboundReadRetraction|FullyQualifiedName~Q358ShipmentGrantRetraction|FullyQualifiedName~G7SandopCapacityGrantRetraction"
SAMPLE2 = [("isci-duzeltme-tur1-01.md", "R1-1-quick-check", "D4_4_"), ("isci-duzeltme-tur1-01.md", "R1-2a-no-i", "D4_3a_"),
           ("isci-duzeltme-tur1-01.md", "R1-3-f3-never", "D4_5_"), ("isci-duzeltme-tur1-01.md", "R1-3-f3-removed", "D6_"),
           ("isci-duzeltme-tur1-01.md", "R1-3-kd-catalog-removed", "D4_5_"),
           ("isci-duzeltme-tur1-01.md", "R1-4-hosted-recorder", "Hosted_service_gives_the_q10a_run"),
           ("isci-duzeltme-tur2-01.md", "R2-1-no-caret", "D4_3b_"), ("isci-duzeltme-tur2-01.md", "R2-2-no-dollar", "D4_3b_")]
SAMPLE = [("AC-18", "AC18_"), ("AC-20", "AC20_"), ("E-5", "E5_"), ("D-4d-i", "D4d_"), ("D-5b-2", "D5b_"),
          ("D-5c", "D5c_"), ("D-6", "D6_"), ("D-9a", "D9a_"), ("N1", "N1_"), ("Version", "Version_")]
ENV = dict(os.environ, DITEN_TEST_MONGOD="/opt/homebrew/bin/mongod", DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu31dl2-kanit-")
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


def git(*a, **kw):
    return sh(["git", *a], **kw)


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


def dotnet_test(flt, tag):
    wait_load()
    b = sh(["dotnet", "build", AUTH, "-c", "Debug"])
    if b.returncode != 0:
        return {"build_error": b.stdout[-3000:]}
    trx = f"{tag}.trx"
    cmd = ["dotnet", "test", AUTH, "-c", "Debug", "--no-build", "--results-directory", TMP, "--logger", f"trx;LogFileName={trx}"]
    if flt:
        cmd += ["--filter", flt]
    t = sh(cmd)
    p = os.path.join(TMP, trx)
    if not os.path.exists(p):
        return {"no_trx": t.stdout[-3000:], "rc": t.returncode}
    s = trx_summary(p)
    s["rc"] = t.returncode
    return s


def dangling(parent, path, content, msg):
    idx = os.path.join(TMP, f"idx-{hashlib.md5(msg.encode()).hexdigest()}")
    ienv = dict(ENV, GIT_INDEX_FILE=idx)
    subprocess.run(["git", "read-tree", parent], env=ienv, check=True)
    b = subprocess.run(["git", "hash-object", "-w", "--stdin"], input=content, capture_output=True, text=True, check=True).stdout.strip()
    mode = git("ls-tree", parent, path).stdout.split()
    subprocess.run(["git", "update-index", "--add", "--cacheinfo", f"{mode[0] if mode else '100644'},{b},{path}"], env=ienv, check=True)
    tree = subprocess.run(["git", "write-tree"], env=ienv, capture_output=True, text=True, check=True).stdout.strip()
    cenv = dict(ENV, GIT_AUTHOR_NAME="CT", GIT_AUTHOR_EMAIL="ct@local", GIT_COMMITTER_NAME="CT", GIT_COMMITTER_EMAIL="ct@local")
    return subprocess.run(["git", "commit-tree", tree, "-p", parent, "-m", msg], env=cenv, capture_output=True, text=True, check=True).stdout.strip()


ev_dir = os.path.relpath(HERE, os.getcwd()).replace(os.sep, "/") + "/"
allowed = set(l.strip() for l in open(os.path.join(HERE, "izinli-yollar-01.txt"), encoding="utf-8") if l.strip())


def scope(ref):
    changed = set(git("diff", "--name-only", BASE + ".." + ref).stdout.split())
    code = {p for p in changed if not p.startswith(ev_dir)}
    return {"ref": ref, "allowed": len(allowed), "code_changed": sorted(code), "changed_not_allowed": sorted(code - allowed),
            "allowed_not_changed": sorted(allowed - code)}


# ── scope (AC-17) ──────────────────────────────────────────────────────────────────────────────────────────────────
head = git("rev-parse", "HEAD").stdout.strip()
s = scope("HEAD")
chk = git("diff", "--check", BASE + "..HEAD", "--", ".", ":(exclude)" + ev_dir.rstrip("/"))
s["head"], s["base"], s["diff_check_rc"] = head, BASE, chk.returncode
step("scope-AC17", not s["changed_not_allowed"] and chk.returncode == 0 and len(s["code_changed"]) > 0, json.dumps(s, ensure_ascii=False, indent=1))
c17 = dangling(head, "services/Diten.Platform/AC17-sabotage.txt", "outside the DL-2 scope\n", "AC-17 sabotage (dangling, never referenced)")
s17 = scope(c17)
step("AC17-sabotage-file-outside-list", s17["changed_not_allowed"] == ["services/Diten.Platform/AC17-sabotage.txt"], json.dumps(s17, ensure_ascii=False, indent=1))

# ── AC-16 ──────────────────────────────────────────────────────────────────────────────────────────────────────────
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", "HEAD", "--deferred"])
blob = git("show", "HEAD:" + PACK).stdout
step("AC16-check-deferred", r.returncode == 0, f"pack sha256 at HEAD: {hashlib.sha256(blob.encode()).hexdigest()}\n" + r.stdout, r.stderr, r.returncode)
i = blob.index("Viewer")
c16 = dangling(head, PACK, blob[:i] + " " + blob[i + 1:], "AC-16 sabotage (dangling, never referenced)")
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", c16, "--deferred"])
step("AC16-sabotage-one-char-space", r.returncode != 0, f"dangling commit {c16}\n" + r.stdout, r.stderr, r.returncode)

# ── V3 / V1 / V2 ───────────────────────────────────────────────────────────────────────────────────────────────────
wait_load()
b = sh(["dotnet", "build", "services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj", "-c", "Release"])
step("V3-auth-api-release-build", b.returncode == 0, "\n".join(b.stdout.splitlines()[-12:]), "", b.returncode)
for tag, flt, minimum in (("V1-auth-authorization-roles-operational", "FullyQualifiedName~Authorization|FullyQualifiedName~Roles|FullyQualifiedName~Operational", 1600),
                          ("V2-auth-application-full", None, 3060)):
    s = dotnet_test(flt, tag)
    names = s.pop("_names", [])
    step(tag, s.get("failed") == 0 and s.get("notExecuted") == 0 and s.get("total", 0) >= minimum, json.dumps(s, indent=1), tests=names)

# ── dev DryRun equivalent (read-only mongosh on the dev Auth database) ─────────────────────────────────────────────
# The runner's first read is the target permission (non-deleted) and the system Viewer roles of real tenants; with no
# such permission it returns an empty plan (runner early return). This step reads exactly those inputs, writes nothing.
q = ('const p=db.permissions.find({Key:"warehouse.outbound-shipments.read",IsDeleted:false}).toArray();'
     'const roles=db.roles.find({Name:"Viewer",IsSystem:true,IsDeleted:false,TenantId:{$ne:UUID("00000000-0000-0000-0000-000000000000")}}).toArray();'
     'let planned=0, bySource={};'
     'if(p.length){const rp=db.rolePermissions.find({RoleId:{$in:roles.map(r=>r._id)},PermissionId:{$in:p.map(x=>x._id)},IsDeleted:false}).toArray();'
     'for(const g of rp){const k=(g.GrantSource===undefined?"absent":String(g.GrantSource))+"|"+(g.SourceModuleCode||"");bySource[k]=(bySource[k]||0)+1;}}'
     'printjson({database:db.getName(),targetPermissions:p.length,viewerRoles:roles.length,'
     'warehousePermissions:db.permissions.countDocuments({Key:/^warehouse\\./}),liveTargetRowsBySource:bySource});')
r = sh(["mongosh", "--quiet", "mongodb://localhost:27017/diten_auth_v3", "--eval", q])
step("dev-dryrun-equivalent-readonly", r.returncode == 0 and "targetPermissions" in r.stdout, r.stdout, r.stderr, r.returncode)

# ── CT sabotage sample (worker's patches) ──────────────────────────────────────────────────────────────────────────
docs = {f: open(os.path.join(HERE, f), encoding="utf-8").read()
        for f in ("sabotaj-yamalari-01.md", "isci-duzeltme-tur1-01.md", "isci-duzeltme-tur2-01.md")}
for src, mark, sid, prefix in ([("sabotaj-yamalari-01.md", "## ", a, b) for a, b in SAMPLE]
                               + [(f, "### ", a, b) for f, a, b in SAMPLE2]):
    m = re.search(r"^" + mark + re.escape(sid) + r"\n.*?```diff\n(.*?)```", docs[src], re.S | re.M)
    patch = os.path.join(TMP, f"{sid}.patch")
    rec = {"id": sid, "expect_prefix": prefix}
    if not m:
        rec["error"] = "patch section not found"
        step(f"sab-{sid}", False, json.dumps(rec, indent=1))
        continue
    open(patch, "w", encoding="utf-8").write(m.group(1))
    ap = git("apply", "--check", patch)
    rec["apply_check_rc"] = ap.returncode
    red = {}
    if ap.returncode == 0:
        git("apply", patch)
        try:
            red = dotnet_test(SABFILTER, f"sab-{sid}-red")
        finally:
            rv = git("apply", "-R", patch)
            rec["revert_rc"] = rv.returncode
    red.pop("_names", None)
    clean = git("status", "--porcelain", "--untracked-files=no").stdout.strip() == ""
    green = dotnet_test(SABFILTER, f"sab-{sid}-green")
    green.pop("_names", None)
    ok_red = ap.returncode == 0 and red.get("failed", 0) > 0 and any(prefix in t for t in red.get("not_passed", []))
    ok_green = green.get("failed") == 0 and green.get("notExecuted") == 0 and green.get("total", 0) > 0
    rec |= {"red": red, "green": green, "tree_clean_after_revert": clean}
    step(f"sab-{sid}", ok_red and ok_green and clean, json.dumps(rec, ensure_ascii=False, indent=1))

summary = "\n".join(f"{k}: {'geçti' if ok else 'KALDI'}" for k, ok in results)
passed = sum(1 for _, ok in results if ok)
open(os.path.join(OUT, "sonuc.txt"), "w", encoding="utf-8").write(f"{summary}\nzorunlu geçti {passed} / {len(results)}\n")
print(f"zorunlu geçti {passed} / {len(results)}")
sys.exit(0 if passed == len(results) else 1)
