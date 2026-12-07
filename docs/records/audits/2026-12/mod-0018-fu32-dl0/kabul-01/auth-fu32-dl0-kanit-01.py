#!/usr/bin/env python3
"""MOD-0018-FU32 DL-0 (AUTH-FU32-DL0) — CT · Auth acceptance evidence run, version 01.

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-12/mod-0018-fu32-dl0/kabul-01/auth-fu32-dl0-kanit-01.py <OUT>

Each step writes NNN-<name>.exit.txt / .stdout.txt / .stderr.txt into OUT; test steps write a compact JSON summary of the
TRX (counters + non-passed names) and, for the D-runs, NNN-<name>.tests.txt ("<outcome>\\t<test name>" per test, sorted).
Steps:
  scope-AC13-AC31  code files changed since BASE (Expected HEAD of prompt v1.1 = origin/main; outside this evidence dir) are
                   EXACTLY the 3 allowed paths (izinli-yollar-01.txt); git diff --check clean; in the production file the
                   removed lines are only the two list tails and the :176 summary line, the added lines are only the two
                   key literals and comments; no added line in the 3 files names IsDeleted or a delete call (K-15)
  AC13-sab         a dangling commit that adds a file outside the list -> the comparison reports it
  AC31-sab         a dangling commit that adds one line to EntitlementPermissionSyncService.cs -> the comparison reports it
  pack             pack_approval check --ref HEAD = 0 (pack sha256 written); on a dangling commit whose pack has one
                   character replaced by a space != 0
  D4               Auth API Release build, 0 errors
  D1 / D2 / D3     Auth Application: the DL-0 filter (2 roles test classes + PutawayPickingPackingEntitlementSyncTests),
                   the FU31 / product-profile regression filter, and the full suite (owned Mongo): 0 failed, 0 not executed
  sab-S1 / S2 / S3 CT's own re-application (exact text, anchor found exactly once) of the worker's two sabotages plus one
                   CT sabotage of the Admin half of AC-30 (i): build ok, the NAMED test is not passed; original bytes
                   written back (sha checked, mtime moved forward), the same filter green, tree clean.
Exit 0 only when every step meets its expectation. Dangling commits are never referenced.
"""
import hashlib, json, os, shutil, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0018-FU32-warehouse-crm-barcode-count-recall-role-grants.md"
APP = "services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj"
F1 = ("FullyQualifiedName~DefaultRolePermissionTemplateTests|FullyQualifiedName~EntitlementPermissionSyncServiceTests"
      "|FullyQualifiedName~PutawayPickingPackingEntitlementSyncTests")
F2 = "FullyQualifiedName~PutawayPickingPacking|FullyQualifiedName~EntitlementSyncConsumerTests|FullyQualifiedName~ProductIdentity"
TPL = "services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs"
SYNC = "services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs"
KEY = "crm.account-ship-to.read"
SAB = [
 ("S1", TPL, '\n            "crm.account-ship-to.read"\n        };\n\n    /// <summary>\n    /// MOD-0018-FU31 — keys NO',
  "\n        };\n\n    /// <summary>\n    /// MOD-0018-FU31 — keys NO",
  "FU32_DL0_AC30_i_default_Viewer_template_excludes_the_ship_to_read_and_keeps_the_other_crm_reads"),
 ("S2", TPL, 'no entitlement sync gives it to the Viewer.\n            "crm.account-ship-to.read"\n',
  "no entitlement sync gives it to the Viewer.\n",
  "FU32_DL0_AC30_ii_crm_entitlement_sync_never_gives_the_ship_to_read_to_the_Viewer"),
 ("S3", TPL, '"crm-contact", "esign" };', '"crm-contact", "esign", "crm" };',
  "FU32_DL0_AC30_i_default_Viewer_template_excludes_the_ship_to_read_and_keeps_the_other_crm_reads"),
]
MONGOD = shutil.which("mongod") or ""
ENV = dict(os.environ, DITEN_TEST_MONGOD=MONGOD, DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu32dl0-kanit-")
ROOT = os.getcwd()
n = 0
results = []


def rel(text):
    return text.replace(ROOT + "/", "").replace(ROOT, ".")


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


def git(*a, **kw):
    return sh(["git", *a], **kw)


def wait_load():
    while float(sh(["sysctl", "-n", "vm.loadavg"]).stdout.split()[1]) > 12:
        time.sleep(60)


def trx_summary(path):
    r = ET.parse(path).getroot()
    c = r.find(".//t:Counters", NS)
    res = list(r.iterfind(".//t:UnitTestResult", NS))
    failed = sorted(u.get("testName") for u in res if u.get("outcome") != "Passed")
    names = sorted(f"{u.get('outcome')}\t{u.get('testName')}" for u in res)
    return {k: int(c.get(k)) for k in ("total", "executed", "passed", "failed", "notExecuted")} | {"not_passed": failed, "_names": names}


def dotnet_test(proj, flt, tag):
    wait_load()
    b = sh(["dotnet", "build", proj, "-c", "Debug"])
    if b.returncode != 0:
        return {"build_error": rel(b.stdout[-3000:])}
    trx = f"{tag}.trx"
    cmd = ["dotnet", "test", proj, "-c", "Debug", "--no-build", "--results-directory", TMP, "--logger", f"trx;LogFileName={trx}"]
    if flt:
        cmd += ["--filter", flt]
    t = sh(cmd)
    p = os.path.join(TMP, trx)
    if not os.path.exists(p):
        return {"no_trx": rel(t.stdout[-3000:]), "rc": t.returncode}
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


ev_dir = os.path.relpath(HERE, ROOT).replace(os.sep, "/") + "/"
allowed = set(l.strip() for l in open(os.path.join(HERE, "izinli-yollar-01.txt"), encoding="utf-8") if l.strip())


def scope(ref):
    changed = set(git("diff", "--name-only", BASE + ".." + ref).stdout.split())
    code = {p for p in changed if not p.startswith(ev_dir)}
    return {"ref": ref, "allowed": len(allowed), "code_changed": sorted(code), "changed_not_allowed": sorted(code - allowed),
            "allowed_not_changed": sorted(allowed - code)}


# ── scope (AC-13, AC-31) ───────────────────────────────────────────────────────────────────────────────────────────
head = git("rev-parse", "HEAD").stdout.strip()
s = scope("HEAD")
chk = git("diff", "--check", BASE + "..HEAD", "--", ".", ":(exclude)" + ev_dir.rstrip("/"))
u0 = git("diff", "-U0", BASE + "..HEAD", "--", TPL).stdout
removed = [l[1:].strip() for l in u0.splitlines() if l.startswith("-") and not l.startswith("---")]
added = [l[1:].strip() for l in u0.splitlines() if l.startswith("+") and not l.startswith("+++")]
ok_removed = sorted(removed) == sorted(['"warehouse.outbound-shipments.read"', '"warehouse.outbound-shipments.read"',
                                       "/// loop nor any special profile's Viewer plan), whatever module declares them. "
                                       "Keep this list EXACT: one key."])
ok_added = all(a.startswith("//") or a in ('"warehouse.outbound-shipments.read",', f'"{KEY}"') for a in added) \
    and added.count(f'"{KEY}"') == 2
all_added = [l for l in git("diff", "-U0", BASE + "..HEAD", "--", *sorted(allowed)).stdout.splitlines()
             if l.startswith("+") and not l.startswith("+++")]
deletes = [l for l in all_added if "IsDeleted" in l or "Delete(" in l or "DeleteAsync" in l or "TryRemove" in l]
s |= {"head": head, "base": BASE, "diff_check_rc": chk.returncode, "template_removed": removed, "template_added": added,
      "template_removed_ok": ok_removed, "template_added_ok": ok_added, "added_lines_naming_delete": deletes}
step("scope-AC13-AC31", not s["changed_not_allowed"] and not s["allowed_not_changed"] and chk.returncode == 0
     and ok_removed and ok_added and not deletes,
     json.dumps(s, ensure_ascii=False, indent=1) + "\n\n" + u0)
c13 = dangling(head, "services/Diten.Platform/AC13-sabotage.txt", "outside the DL-0 scope\n", "AC-13 sabotage (dangling, never referenced)")
s13 = scope(c13)
step("AC13-sabotage-file-outside-list", s13["changed_not_allowed"] == ["services/Diten.Platform/AC13-sabotage.txt"],
     json.dumps(s13, ensure_ascii=False, indent=1))
sync_src = git("show", "HEAD:" + SYNC).stdout
c31 = dangling(head, SYNC, sync_src + "// AC-31 sabotage line\n", "AC-31 sabotage (dangling, never referenced)")
s31 = scope(c31)
step("AC31-sabotage-sync-service-line", s31["changed_not_allowed"] == [SYNC], json.dumps(s31, ensure_ascii=False, indent=1))

# ── pack approval at HEAD (AC-12) ──────────────────────────────────────────────────────────────────────────────────
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", "HEAD"])
blob = git("show", "HEAD:" + PACK).stdout
step("pack-approval-check", r.returncode == 0, f"pack sha256 at HEAD: {hashlib.sha256(blob.encode()).hexdigest()}\n" + r.stdout,
     r.stderr, r.returncode)
i = blob.index(KEY)
cp = dangling(head, PACK, blob[:i] + " " + blob[i + 1:], "pack sabotage (dangling, never referenced)")
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", cp])
step("pack-approval-sabotage-one-char-space", r.returncode != 0, f"dangling commit {cp}\n" + r.stdout, r.stderr, r.returncode)

# ── D4 / D1 / D2 / D3 ──────────────────────────────────────────────────────────────────────────────────────────────
wait_load()
b = sh(["dotnet", "build", "services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj", "-c", "Release"])
step("D4-auth-api-release-build", b.returncode == 0, "\n".join(b.stdout.splitlines()[-12:]), "", b.returncode)
for tag, flt, minimum in (("D1-auth-app-dl0-roles", F1, 226),
                          ("D2-auth-app-fu31-product-regression", F2, 339),
                          ("D3-auth-app-full", None, 3378)):
    s = dotnet_test(APP, flt, tag)
    names = s.pop("_names", [])
    step(tag, s.get("failed") == 0 and s.get("notExecuted") == 0 and s.get("total", 0) >= minimum, json.dumps(s, indent=1), tests=names)

# ── CT re-application of the sabotages ─────────────────────────────────────────────────────────────────────────────
for sid, path, old, new, expect in SAB:
    rec = {"id": sid, "file": path, "expect": expect, "filter": F1}
    orig = open(path, "rb").read()
    text = orig.decode("utf-8")
    rec["anchor_count"] = text.count(old)
    red = {}
    if rec["anchor_count"] == 1:
        open(path, "w", encoding="utf-8", newline="").write(text.replace(old, new))
        try:
            red = dotnet_test(APP, F1, f"sab-{sid}-red")
        finally:
            open(path, "wb").write(orig)
            t = time.time() + 2
            os.utime(path, (t, t))
    rec["restored_sha_equal"] = hashlib.sha256(open(path, "rb").read()).hexdigest() == hashlib.sha256(orig).hexdigest()
    red.pop("_names", None)
    clean = git("status", "--porcelain", "--untracked-files=no").stdout.strip() == ""
    green = dotnet_test(APP, F1, f"sab-{sid}-green")
    green.pop("_names", None)
    ok_red = rec["anchor_count"] == 1 and "build_error" not in red and any(expect in t for t in red.get("not_passed", []))
    ok_green = green.get("failed") == 0 and green.get("notExecuted") == 0 and green.get("total", 0) > 0
    rec |= {"red": red, "green": green, "tree_clean_after_restore": clean}
    step(f"sab-{sid}", ok_red and ok_green and clean and rec["restored_sha_equal"], json.dumps(rec, ensure_ascii=False, indent=1))

summary = "\n".join(f"{k}: {'geçti' if ok else 'KALDI'}" for k, ok in results)
passed = sum(1 for _, ok in results if ok)
open(os.path.join(OUT, "sonuc.txt"), "w", encoding="utf-8").write(f"{summary}\nzorunlu geçti {passed} / {len(results)}\n")
print(f"zorunlu geçti {passed} / {len(results)}")
sys.exit(0 if passed == len(results) else 1)
