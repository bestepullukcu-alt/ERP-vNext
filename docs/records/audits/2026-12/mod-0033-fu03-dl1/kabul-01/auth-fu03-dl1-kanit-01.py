#!/usr/bin/env python3
"""MOD-0033-FU03 DL-1 (AUTH-FU03-DL1) — CT · Auth acceptance evidence run, version 01.

Run through scripts/run_record.py at the repository root:
    python3 scripts/run_record.py run --out <OUT> -- python3 -B docs/records/audits/2026-12/mod-0033-fu03-dl1/kabul-01/auth-fu03-dl1-kanit-01.py <OUT>

Each step writes NNN-<name>.exit.txt / .stdout.txt / .stderr.txt into OUT; test steps write a compact JSON summary of the
TRX (counters + non-passed names) and, for the D-runs, NNN-<name>.tests.txt ("<outcome>\\t<test name>" per test, sorted).
Steps:
  scope-AC12   code files changed since BASE (Expected HEAD of prompt v1.1; outside this evidence dir) are a subset of the
               10 allowed paths (izinli-yollar-01.txt); git diff --check clean
  AC12-sab     a dangling commit that adds a file outside the list -> the same comparison reports it
  pack         pack_approval check --ref HEAD = 0; on a dangling commit whose pack has one character replaced by a space != 0
  D5           Auth API Release build, 0 errors
  D1 / D2 / D4 / D3   Auth Application ~ServiceIdentityTokens, ServiceClientRegistry.Tests, Platform
               ~TrustedServiceTokenValidation, full Auth Application suite (owned Mongo): 0 failed, 0 not executed
  sab-<AC>     CT's own re-application of the 14 sabotages of the worker's table (exact text, anchor found exactly once):
               build ok, the NAMED test is not passed; original bytes written back (sha checked, mtime moved forward), the
               same project/filter green, tree clean.
Exit 0 only when every step meets its expectation. Dangling commits are never referenced.
"""
import hashlib, json, os, subprocess, sys, tempfile, time
import xml.etree.ElementTree as ET

OUT = sys.argv[1]
HERE = os.path.dirname(os.path.abspath(__file__))
BASE = "6fa866346a3b780fc38a29a20f7e365c91dec8c2"
PACK = "execution/domains/platform-shared-services/module-packs/MOD-0033-FU03-service-identity-reference-read-audience.md"
APP = "services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj"
REGT = "services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/Diten.AuthService.ServiceClientRegistry.Tests.csproj"
PLAT = "services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj"
SIT = "FullyQualifiedName~ServiceIdentityTokens"
SRC = "services/Diten.AuthService/src/"
POL = SRC + "Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs"
HND = SRC + "Diten.AuthService.Application/Features/ServiceIdentityTokens/Handlers/CommandHandlers/IssueServiceIdentityTokenHandler.cs"
VAL = SRC + "Diten.AuthService.Application/Features/ServiceIdentityTokens/Validators/IssueServiceIdentityTokenValidator.cs"
ISS = SRC + "Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs"
REG = SRC + "Diten.AuthService.Application/Features/ServiceIdentityTokens/Registry/ServiceClientRegistryValidator.cs"
OPS = SRC + "Diten.AuthService.Application/Features/ServiceIdentityTokens/Operational/ServiceClientOperationalProvisioningService.cs"
GRA = SRC + "Diten.AuthService.Persistence/Repositories/ServiceClientTenantGrantRepository.cs"
NEW3 = ("\n        || IsPair(serviceName, audience, ManufacturingServiceName, TrustedMdmReferenceConsumer)"
        "\n        || IsPair(serviceName, audience, SupplyChainServiceName, TrustedMdmReferenceConsumer)"
        "\n        || IsPair(serviceName, audience, GoalServiceName, TrustedMdmReferenceConsumer);")
GOAL = "\n        || IsPair(serviceName, audience, GoalServiceName, TrustedMdmReferenceConsumer);"
SAB = [
 ("AC-1a", POL, NEW3, ";", APP, SIT, "Pair_table_allows_exactly_the_six_pairs"),
 ("AC-1b", POL, "    public static bool IsAllowedPair(string serviceName, string audience) =>\n",
  "    public static bool IsAllowedPair(string serviceName, string audience) => IsAllowedAudience(audience) ||\n",
  APP, SIT, "Pair_outside_the_table_is_refused"),
 ("AC-2", POL, GOAL, ";", APP, SIT, "Registered_reference_client_gets_one_rs256_token_naming_the_mdm_receiver"),
 ("AC-3", GRA, "        var filter = Builders<ServiceClientTenantGrant>.Filter.And(\n"
               "            Builders<ServiceClientTenantGrant>.Filter.Eq(x => x.TenantId, tenantId),\n"
               "            Builders<ServiceClientTenantGrant>.Filter.Eq(x => x.ServiceClientIdentityId, serviceClientIdentityId),",
  "        var filter = Builders<ServiceClientTenantGrant>.Filter.And(\n"
  "            Builders<ServiceClientTenantGrant>.Filter.Eq(x => x.ServiceClientIdentityId, serviceClientIdentityId),",
  APP, SIT, "Reference_client_grants_keep_tenants_apart_for_the_new_audience"),
 ("AC-4", HND, "\n                || !string.Equals(identityAudience, request.Audience, StringComparison.Ordinal))", ")",
  APP, SIT, "New_client_identity_whose_audience_differs_from_the_request"),
 ("AC-5a", POL, "            audience = TrustedAuditSourceIngest;", "            audience = TrustedMdmReferenceConsumer;",
  APP, SIT, "New_client_identity_with_empty_audience_cannot_get_the_new_audience"),
 ("AC-5b", POL, GOAL, "\n        || IsPair(serviceName, audience, GoalServiceName, TrustedMdmReferenceConsumer)"
                      "\n        || IsPair(serviceName, audience, ManufacturingServiceName, TrustedAuditSourceIngest);",
  APP, SIT, "Manufacturing_identity_cannot_get_the_audit_audience_even_with_an_audit_grant"),
 ("AC-6", VAL, ".Must(IsExactValue)\n            .Must(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience);", ".Must(IsExactValue);",
  APP, SIT, "Validator_rejects_case_trim_and_multi_audience_drift"),
 ("AC-7", HND, "            ? ServiceIdentityTokenAudit.UnknownClientCode\n", "            ? request.ClientCode\n",
  APP, SIT, "Fifty_invented_client_codes_in_a_day_leave_one_row_and_none_of_the_codes"),
 ("AC-8", REG, "            if (!ServiceIdentityTokenAudiencePolicy.IsAllowedPair(serviceName, audience))\n"
               "                throw Invalid(entry, nameof(entry.ServiceName), \"is not a service the issuer accepts\");\n", "",
  REGT, None, "Startup_WhenADeclaredPairIsOutsideTheTable_Stops"),
 ("AC-9", OPS, "        if (!ServiceIdentityTokenAudiencePolicy.IsAllowedPair(request.ServiceName!, request.Audience!))\n"
               "            throw new ServiceClientOperationalContractException(\"Service client purpose is not supported.\");\n", "",
  APP, SIT, "Operational_service_refuses_a_pair_outside_the_table_with_the_contract_error"),
 ("AC-10", ISS, "        if (clientId == Guid.Empty || tenantId == Guid.Empty\n"
                "            || !ServiceIdentityTokenAudiencePolicy.IsAllowedPair(serviceName, audience))",
  "        if (clientId == Guid.Empty || tenantId == Guid.Empty)", APP, SIT, "Issuer_defends_the_first_bounded_pair"),
 ("AC-11a", HND, "ServiceIdentityTokenAudit.Metadata(clientCode, request.Audience, day, result),",
  "ServiceIdentityTokenAudit.Metadata(request.ClientSecret, request.Audience, day, result),",
  APP, SIT, "Denied_audit_row_carries_no_secret"),
 ("AC-11b", HND, "ServiceIdentityTokenAudit.Metadata(request.ClientCode, request.Audience, day, null),",
  "ServiceIdentityTokenAudit.Metadata(request.ClientSecret, request.Audience, day, null),",
  REGT, None, "Issued_tokens_leave_one_row_per_client_tenant_audience_and_day_with_nothing_secret"),
]
ENV = dict(os.environ, DITEN_TEST_MONGOD="/opt/homebrew/bin/mongod", DITEN_REQUIRE_OWNED_MONGO="1", DOTNET_CLI_UI_LANGUAGE="en")
NS = {"t": "http://microsoft.com/schemas/VisualStudio/TeamTest/2010"}
TMP = tempfile.mkdtemp(prefix="fu03dl1-kanit-")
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
        return {"build_error": b.stdout[-3000:]}
    trx = f"{tag}.trx"
    cmd = ["dotnet", "test", proj, "-c", "Debug", "--no-build", "--results-directory", TMP, "--logger", f"trx;LogFileName={trx}"]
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


# ── scope (AC-12) ──────────────────────────────────────────────────────────────────────────────────────────────────
head = git("rev-parse", "HEAD").stdout.strip()
s = scope("HEAD")
chk = git("diff", "--check", BASE + "..HEAD", "--", ".", ":(exclude)" + ev_dir.rstrip("/"))
s["head"], s["base"], s["diff_check_rc"] = head, BASE, chk.returncode
step("scope-AC12", not s["changed_not_allowed"] and chk.returncode == 0 and len(s["code_changed"]) > 0,
     json.dumps(s, ensure_ascii=False, indent=1))
c12 = dangling(head, "services/Diten.Platform/AC12-sabotage.txt", "outside the DL-1 scope\n", "AC-12 sabotage (dangling, never referenced)")
s12 = scope(c12)
step("AC12-sabotage-file-outside-list", s12["changed_not_allowed"] == ["services/Diten.Platform/AC12-sabotage.txt"],
     json.dumps(s12, ensure_ascii=False, indent=1))

# ── pack approval at HEAD ──────────────────────────────────────────────────────────────────────────────────────────
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", "HEAD"])
blob = git("show", "HEAD:" + PACK).stdout
step("pack-approval-check", r.returncode == 0, f"pack sha256 at HEAD: {hashlib.sha256(blob.encode()).hexdigest()}\n" + r.stdout,
     r.stderr, r.returncode)
i = blob.index("TRUSTED_MDM_REFERENCE_CONSUMER")
cp = dangling(head, PACK, blob[:i] + " " + blob[i + 1:], "pack sabotage (dangling, never referenced)")
r = sh(["python3", "scripts/pack_approval.py", "check", PACK, "--ref", cp])
step("pack-approval-sabotage-one-char-space", r.returncode != 0, f"dangling commit {cp}\n" + r.stdout, r.stderr, r.returncode)

# ── D5 / D1 / D2 / D4 / D3 ─────────────────────────────────────────────────────────────────────────────────────────
wait_load()
b = sh(["dotnet", "build", "services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj", "-c", "Release"])
step("D5-auth-api-release-build", b.returncode == 0, "\n".join(b.stdout.splitlines()[-12:]), "", b.returncode)
for tag, proj, flt, minimum in (("D1-auth-app-service-identity-tokens", APP, SIT, 390),
                                ("D2-auth-service-client-registry", REGT, None, 172),
                                ("D4-platform-trusted-service-token-validation", PLAT, "FullyQualifiedName~TrustedServiceTokenValidation", 33),
                                ("D3-auth-app-full", APP, None, 3222)):
    s = dotnet_test(proj, flt, tag)
    names = s.pop("_names", [])
    step(tag, s.get("failed") == 0 and s.get("notExecuted") == 0 and s.get("total", 0) >= minimum, json.dumps(s, indent=1), tests=names)

# ── CT re-application of the 14 sabotages ──────────────────────────────────────────────────────────────────────────
for sid, rel, old, new, proj, flt, expect in SAB:
    rec = {"id": sid, "file": rel, "expect": expect, "project": proj, "filter": flt}
    orig = open(rel, "rb").read()
    text = orig.decode("utf-8")
    rec["anchor_count"] = text.count(old)
    red = {}
    if rec["anchor_count"] == 1:
        open(rel, "w", encoding="utf-8", newline="").write(text.replace(old, new))
        try:
            red = dotnet_test(proj, flt, f"sab-{sid}-red")
        finally:
            open(rel, "wb").write(orig)
            t = time.time() + 2
            os.utime(rel, (t, t))
    rec["restored_sha_equal"] = hashlib.sha256(open(rel, "rb").read()).hexdigest() == hashlib.sha256(orig).hexdigest()
    red.pop("_names", None)
    clean = git("status", "--porcelain", "--untracked-files=no").stdout.strip() == ""
    green = dotnet_test(proj, flt, f"sab-{sid}-green")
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
