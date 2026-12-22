"""scripts/data-load/load_mdm_product_set.py — the pure parts and a run against an in-memory fake of the MDM API.

  * GS1: the check digit agrees with an independent (left-to-right) formula, GTIN-8/12/13/14 padding, the demo-range
    prefix rule, the next free GTIN skips every ledger GTIN (Active or Retired);
  * the plan (counts, names, GSKUs 1/2/1, one LSKU per GP) and the idempotency decisions per lifecycle status;
  * a run against a fake API: the first run creates and submits, a second run creates nothing; after the "approver"
    decides, a third run goes on (GSKU submit, LSKU, GTIN) and a fourth creates nothing; nothing is ever approved by
    the script; the token is never printed;
  * --dry-run sends nothing; a non-local host is refused; the script imports no Mongo driver.

    PYTHONDONTWRITEBYTECODE=1 python3 -m unittest discover -s scripts/tests -p test_load_mdm_product_set.py
"""

from __future__ import annotations

import ast
import importlib.util
import io
import os
import sys
import unittest
import uuid
from contextlib import redirect_stderr, redirect_stdout
from unittest import mock

sys.dont_write_bytecode = True  # loading the script by path leaves no __pycache__ under scripts/

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SCRIPT = os.path.join(ROOT, "scripts", "data-load", "load_mdm_product_set.py")
TENANT = "11111111-2222-3333-4444-555555555555"
SECRET_TOKEN = "header.payload-NEVER-PRINTED.signature"


def load_script():
    spec = importlib.util.spec_from_file_location("load_mdm_product_set", SCRIPT)
    module = importlib.util.module_from_spec(spec)
    sys.modules[spec.name] = module  # dataclasses resolve the module by name
    spec.loader.exec_module(module)
    return module


m = load_script()


def independent_check_digit(body13: str) -> int:
    """GTIN-14 positions 1..13 from the LEFT weigh 3,1,3,... (GS1 General Specifications table) — not the script's loop."""
    total = sum(int(d) * (3 if i % 2 == 0 else 1) for i, d in enumerate(body13))
    return (10 - total % 10) % 10


class Gs1Tests(unittest.TestCase):
    def test_check_digit_agrees_with_independent_formula(self):
        for seed in range(500):
            body = str(uuid.UUID(int=seed * 7919 + 13).int)[:12].rjust(12, "0")
            gtin13 = body + str(m.gs1_check_digit(body))
            self.assertEqual(int(gtin13[12]), independent_check_digit("0" + body), gtin13)

    def test_to_gtin14_pads_and_checks(self):
        gtin13 = m.make_gtin13("9529999", 1)
        self.assertEqual(len(gtin13), 13)
        self.assertEqual(m.to_gtin14(gtin13), "0" + gtin13)
        wrong = gtin13[:12] + str((int(gtin13[12]) + 1) % 10)
        self.assertIsNone(m.to_gtin14(wrong))
        self.assertIsNone(m.to_gtin14("12345"))
        self.assertIsNone(m.to_gtin14("95299990000a"))
        body7 = "9529999"
        gtin8 = body7 + str(m.gs1_check_digit(body7))
        self.assertEqual(m.to_gtin14(gtin8), gtin8.rjust(14, "0"))
        self.assertTrue(m.is_valid_gtin14("0" + gtin13))

    def test_every_generated_gtin_is_valid_and_under_the_prefix(self):
        for ref in (0, 1, 42, 99999):
            gtin13 = m.make_gtin13("9529999", ref)
            self.assertTrue(gtin13.startswith("9529999"))
            self.assertTrue(m.is_valid_gtin14("0" + gtin13))
        with self.assertRaises(ValueError):
            m.make_gtin13("9529999", 100000)

    def test_prefix_rule(self):
        self.assertIsNone(m.validate_test_prefix("9529999"))
        self.assertIsNone(m.validate_test_prefix("9520"))
        self.assertIsNotNone(m.validate_test_prefix("8690000"))  # not the demo range
        self.assertIsNotNone(m.validate_test_prefix("952"))  # too short (4-12)
        self.assertIsNotNone(m.validate_test_prefix("952999999999"))  # no item reference digit left
        self.assertIsNotNone(m.validate_test_prefix("95a9999"))

    def test_next_free_gtin_skips_ledger_rows(self):
        first, ref = m.next_free_gtin13("9529999", set())
        self.assertEqual(ref, 1)
        used = {"0" + m.make_gtin13("9529999", 1), "0" + m.make_gtin13("9529999", 2)}
        gtin, ref = m.next_free_gtin13("9529999", used)
        self.assertEqual(ref, 3)
        self.assertNotIn("0" + gtin, used)


class PlanAndDecisionTests(unittest.TestCase):
    def test_default_plan(self):
        plan = m.build_plan(3)
        self.assertEqual([len(gp.gskus) for gp in plan], [1, 2, 1])
        self.assertEqual(sum(1 for gp in plan for g in gp.gskus if g.with_lsku), 3)
        self.assertEqual(plan[0].name, "DLTEST MDM SET GP 001")
        self.assertEqual(plan[1].gskus[1].pack_quantity, 20)
        self.assertEqual(len({gp.name for gp in plan}), 3)
        self.assertEqual(len({gp.item_name for gp in plan}), 3)

    def test_plan_bounds(self):
        for bad in (0, m.MAX_COUNT + 1):
            with self.assertRaises(ValueError):
                m.build_plan(bad)
        with self.assertRaises(ValueError):
            m.build_plan(1, "bad/prefix")

    def test_identity_decisions(self):
        self.assertEqual(m.decide_identity(None), m.CREATE)
        self.assertEqual(m.decide_identity(1), m.SUBMIT)
        self.assertEqual(m.decide_identity(1, parent_ready=False), m.WAIT)
        self.assertEqual(m.decide_identity(2), m.WAIT)
        self.assertEqual(m.decide_identity(3), m.SKIP)
        self.assertEqual(m.decide_identity(4), m.STOP)
        self.assertEqual(m.decide_identity(99), m.STOP)

    def test_item_decisions(self):
        self.assertEqual([m.decide_item(s) for s in (None, 1, 2, 3, 4, 5)],
                         [m.CREATE, m.SUBMIT, m.WAIT, m.SKIP, m.STOP, m.STOP])

    def test_gtin_decision(self):
        target = str(uuid.uuid4())
        rows = [{"targetId": target, "packagingLevel": "Lsku", "status": "Retired", "gtin": "0"},
                {"targetId": target.upper(), "packagingLevel": "Item", "status": "Active", "gtin": "1"}]
        self.assertIsNone(m.decide_gtin(rows, target, "Lsku"))  # a retired row does not occupy the level
        self.assertEqual(m.decide_gtin(rows, target, "Item"), "1")

    def test_keys_are_stable_and_bounded(self):
        self.assertEqual(m.op_id(TENANT, "gp-submit", "x", 0), m.op_id(TENANT.upper(), "gp-submit", "x", 0))
        self.assertNotEqual(m.op_id(TENANT, "gp-submit", "x", 0), m.op_id(TENANT, "gp-submit", "x", 1))
        uuid.UUID(m.op_id(TENANT, "a"))
        self.assertLessEqual(len(m.text_key("gsku", TENANT, "x" * 500)), 120)

    def test_local_hosts(self):
        self.assertTrue(m.is_local_url("http://localhost:5000"))
        self.assertTrue(m.is_local_url("http://127.0.0.1:5059"))
        self.assertTrue(m.is_local_url("http://mdm.localhost"))
        self.assertFalse(m.is_local_url("https://dev.example.com"))


# ── a run against an in-memory fake of the API surface the script uses ─────────────────────────────────────────────
class FakeApi:
    """Answers like the controllers the script calls (shapes of the DTOs; the server rules the script relies on)."""

    def __init__(self):
        self.tenant = TENANT
        self.gps, self.gskus, self.lskus, self.items, self.ledger, self.prefixes = {}, {}, {}, {}, [], []
        self.keys = {}
        self.calls = []
        self.seq = 0

    def _code(self, kind):
        self.seq += 1
        return f"{kind}-{self.seq:012d}"

    def _replay(self, key, make):
        if key not in self.keys:
            self.keys[key] = make()
        return self.keys[key]

    def get(self, path, query=None, ledger=False):
        self.calls.append(("GET", path))
        q = query or {}
        if path == "/api/global-products":
            rows = [dict(id=i, canonicalCode=g["canonicalCode"], globalProductName=g["name"],
                         lifecycleStatus=g["status"]) for i, g in self.gps.items()]
            return {"items": rows}
        if path.startswith("/api/global-products/"):
            g = self.gps[path.rsplit("/", 1)[1]]
            return dict(id=path.rsplit("/", 1)[1], canonicalCode=g["canonicalCode"], lifecycleStatus=g["status"],
                        version=g["version"])
        if path == "/api/gskus/create-options":
            return {"uoms": [{"code": "PK", "sortOrder": 2}, {"code": "EA", "sortOrder": 1}], "globalProducts": []}
        if path == "/api/gskus":
            return {"items": [dict(id=i, **{k: v for k, v in s.items() if k != "status"}, lifecycleStatus=s["status"])
                              for i, s in self.gskus.items()]}
        if path.startswith("/api/gskus/"):
            s = self.gskus[path.rsplit("/", 1)[1]]
            return dict(id=path.rsplit("/", 1)[1], canonicalCode=s["canonicalCode"], lifecycleStatus=s["status"],
                        gskuVersion=s["version"])
        if path == "/api/lskus/create-options":
            return {"markets": [{"code": "TR", "sortOrder": 1}], "gskus": []}
        if path == "/api/lskus":
            return {"items": [dict(id=i, gskuId=s["gskuId"], marketCode=s["marketCode"], canonicalCode=s["canonicalCode"])
                              for i, s in self.lskus.items()]}
        if path.startswith("/api/lskus/"):
            s = self.lskus[path.rsplit("/", 1)[1]]
            return dict(id=path.rsplit("/", 1)[1], canonicalCode=s["canonicalCode"], lifecycleStatus=s["status"],
                        version=s["version"])
        if path == "/api/mdm/items/options":
            return {"materialTypes": [{"code": "PACKAGING_SECONDARY"}], "uoms": [{"code": "EA", "sortOrder": 1}],
                    "storageConditions": []}
        if path == "/api/mdm/items":
            return {"items": [dict(id=i, name=s["name"], canonicalCode=s["canonicalCode"]) for i, s in self.items.items()],
                    "total": len(self.items), "page": q.get("page"), "pageSize": q.get("pageSize")}
        if path.startswith("/api/mdm/items/"):
            s = self.items[path.rsplit("/", 1)[1]]
            return dict(id=path.rsplit("/", 1)[1], canonicalCode=s["canonicalCode"], lifecycleStatus=s["status"],
                        version=s["version"])
        if path == "/api/gs1-company-prefixes":
            assert ledger
            return [{"prefix": p, "status": "Active"} for p in self.prefixes]
        if path == "/api/product-identifiers":
            assert ledger
            return {"items": [r for r in self.ledger if r["gtin"].startswith(q["search"])]}
        raise AssertionError(path)

    def post(self, path, body, key=None, ledger=False):
        self.calls.append(("POST", path))
        if path == "/api/global-products/code-reservations":
            return self._replay(body["idempotencyKey"], lambda: dict(
                reservationId=str(uuid.uuid4()), version=1, reservedCode=self._code("GP")))
        if path == "/api/global-products/drafts":
            def make():
                gid = str(uuid.uuid4())
                code = next(v["reservedCode"] for v in self.keys.values()
                            if isinstance(v, dict) and v.get("reservationId") == body["reservationId"])
                self.gps[gid] = dict(name=body["globalProductName"], canonicalCode=code, status=1, version=0)
                return dict(globalProductId=gid, canonicalCode=code)
            return self._replay(body["idempotencyKey"], make)
        if path == "/api/gskus/drafts":
            gp = self.gps[body["globalProductId"]]
            assert gp["status"] in (1, 3), "PARENT_NOT_REFERENCEABLE"

            def make():
                sid = str(uuid.uuid4())
                self.gskus[sid] = dict(canonicalCode=self._code("GSKU"), globalProductId=body["globalProductId"],
                                       packQuantity=body["packQuantity"], packUomCode=body["packUomCode"], status=1,
                                       version=0)
                return dict(gskuId=sid, canonicalCode=self.gskus[sid]["canonicalCode"])
            return self._replay(key, make)
        if path == "/api/lskus/drafts":
            assert self.gskus[body["gskuId"]]["status"] == 3, "GSKU_NOT_REFERENCEABLE"

            def make():
                lid = str(uuid.uuid4())
                self.lskus[lid] = dict(canonicalCode=self._code("LSKU"), gskuId=body["gskuId"],
                                       marketCode=body["marketCode"], status=1, version=0)
                return dict(lskuId=lid, canonicalCode=self.lskus[lid]["canonicalCode"])
            return self._replay(key, make)
        if path == "/api/mdm/items":
            def make():
                iid = str(uuid.uuid4())
                self.items[iid] = dict(name=body["name"], canonicalCode=self._code("IT"), status=1, version=0)
                return iid
            return self._replay(body["idempotencyKey"], make)
        if path == "/api/gs1-company-prefixes":
            assert ledger and m.validate_test_prefix(body["prefix"]) is None
            self.prefixes.append(body["prefix"])
            return {"prefix": body["prefix"]}
        if path == "/api/product-identifiers":
            assert ledger
            gtin14 = m.to_gtin14(body["gtin"])
            assert gtin14 and any(gtin14[1:].startswith(p) for p in self.prefixes), "GTIN_PREFIX_MISMATCH"
            if any(r["gtin"] == gtin14 for r in self.ledger):
                raise m.ApiError(409, "GTIN_CONFLICT", "POST", path)
            row = dict(gtin=gtin14, packagingLevel=body["packagingLevel"], targetKind=body["targetKind"],
                       targetId=body["targetId"], status="Active", origin=body["origin"])
            self.ledger.append(row)
            return row
        raise AssertionError(path)

    def post_accepted(self, path, body, key=None):
        self.calls.append(("POST", path))
        kind, rid = path.split("/")[-3], path.split("/")[-2]
        store = {"global-products": self.gps, "gskus": self.gskus, "lskus": self.lskus, "items": self.items}[kind]
        record = store[rid]
        assert body["expectedVersion"] == record["version"], "VERSION_CONFLICT"
        if kind == "gskus":
            gp = self.gps[record["globalProductId"]]
            assert gp["status"] == 3, "GSKU_PARENT_NOT_APPROVED"
        assert record["status"] == 1
        record["status"], record["version"] = 2, record["version"] + 1  # pending: only an approver moves it on

    def approve_everything_pending(self):
        """What the approver (a second person, in Platform) and MDM's recovery worker do — never the script."""
        for store, approved in ((self.gps, 3), (self.gskus, 3), (self.lskus, 3), (self.items, 3)):
            for record in store.values():
                if record["status"] == 2:
                    record["status"], record["version"] = approved, record["version"] + 1


def run(fake, count=3):
    args = m.parse_args(["--count", str(count)])
    report = m.Report()
    out = io.StringIO()
    with redirect_stdout(out):
        loader = m.Loader(fake, args, report)
        for spec in m.build_plan(args.count, args.name_prefix):
            loader.run_gp(spec)
    return report, out.getvalue()


def verbs(report, verb):
    return [line for line in report.lines if line.startswith(verb)]


class FakeRunTests(unittest.TestCase):
    def test_runs_are_idempotent_and_follow_the_approval_chain(self):
        fake = FakeApi()
        first, _ = run(fake)
        self.assertEqual(first.failed, 0, first.lines)
        self.assertEqual(len(fake.gps), 3)
        self.assertEqual(len(fake.gskus), 4)  # drafts under Draft GPs
        self.assertEqual(len(fake.lskus), 0)  # GSKUs are not approved: no LSKU
        self.assertEqual(len(fake.items), 3)
        self.assertEqual({g["status"] for g in fake.gps.values()}, {2})  # submitted, waiting for the approver
        self.assertEqual({i["status"] for i in fake.items.values()}, {2})
        self.assertEqual(len(fake.ledger), 3)  # Item GTINs (drafts may hold a GTIN)
        self.assertEqual(len(verbs(first, "WAITING")), 6)

        second, _ = run(fake)
        self.assertEqual(verbs(second, "CREATED"), [])
        self.assertEqual(verbs(second, "SUBMITTED"), [])
        self.assertEqual(second.failed, 0, second.lines)
        self.assertEqual((len(fake.gps), len(fake.gskus), len(fake.items), len(fake.ledger)), (3, 4, 3, 3))

        fake.approve_everything_pending()  # the approver decides (outside the script)
        third, _ = run(fake)
        self.assertEqual(third.failed, 0, third.lines)
        self.assertEqual({s["status"] for s in fake.gskus.values()}, {2})
        fake.approve_everything_pending()
        fourth, _ = run(fake)
        self.assertEqual(fourth.failed, 0, fourth.lines)
        self.assertEqual(len(fake.lskus), 3)
        self.assertEqual(len(fake.ledger), 6)
        gtins = [r["gtin"] for r in fake.ledger]
        self.assertEqual(len(set(gtins)), 6)
        self.assertTrue(all(m.is_valid_gtin14(g) and g.startswith("09529999") for g in gtins))

        fake.approve_everything_pending()
        fifth, _ = run(fake)
        self.assertEqual(verbs(fifth, "CREATED"), [])
        self.assertEqual(verbs(fifth, "SUBMITTED"), [])
        self.assertEqual((len(fake.gps), len(fake.gskus), len(fake.lskus), len(fake.items), len(fake.ledger)),
                         (3, 4, 3, 3, 6))

    def test_a_hidden_ledger_gtin_is_never_reused(self):
        fake = FakeApi()
        fake.prefixes.append("9529999")
        hidden = "0" + m.make_gtin13("9529999", 1)

        def get(path, query=None, ledger=False, _orig=fake.get):
            data = _orig(path, query, ledger)
            if path == "/api/product-identifiers":
                return {"items": [r for r in data["items"] if r["gtin"] != hidden]}
            return data
        fake.ledger.append(dict(gtin=hidden, packagingLevel="Item", targetKind="Item", targetId="x", status="Retired"))
        fake.get = get
        report, _ = run(fake, count=1)
        self.assertEqual(report.failed, 0, report.lines)
        assigned = [r["gtin"] for r in fake.ledger if r["targetId"] != "x"]
        self.assertEqual(assigned, ["0" + m.make_gtin13("9529999", 2)])


class EntryTests(unittest.TestCase):
    def test_dry_run_sends_nothing(self):
        out = io.StringIO()
        with mock.patch("urllib.request.urlopen", side_effect=AssertionError("network used")), redirect_stdout(out):
            code = m.main(["--dry-run", "--count", "2"], environ={"MDM_TOKEN": SECRET_TOKEN})
        self.assertEqual(code, m.EXIT_OK)
        self.assertIn("nothing is sent", out.getvalue())
        self.assertNotIn(SECRET_TOKEN, out.getvalue())

    def test_usage_errors(self):
        cases = [
            (["--tenant-id", TENANT, "--base-url", "https://dev.example.com"], {"MDM_TOKEN": "t"}),
            (["--tenant-id", TENANT, "--gs1-prefix", "8690000"], {"MDM_TOKEN": "t"}),
            (["--tenant-id", "not-a-guid"], {"MDM_TOKEN": "t"}),
            (["--tenant-id", TENANT], {}),
            ([], {"MDM_TOKEN": "t"}),
            (["--count", "0"], {}),
        ]
        for argv, environ in cases:
            err = io.StringIO()
            with mock.patch.dict(os.environ, {}, clear=True), \
                    mock.patch("urllib.request.urlopen", side_effect=AssertionError("network used")), \
                    redirect_stderr(err), redirect_stdout(io.StringIO()):
                self.assertEqual(m.main(argv, environ=environ), m.EXIT_USAGE, argv)

    def test_token_is_sent_as_header_and_never_printed(self):
        seen = []

        class Answer:
            status = 200

            def __init__(self, body):
                self._body = body

            def read(self):
                return self._body

            def __enter__(self):
                return self

            def __exit__(self, *exc):
                return False

        def urlopen(request, timeout=None):
            seen.append(request)
            return Answer(b'{"data": {"items": []}, "isSuccessful": true, "statusCode": 200}')

        api = m.Api("http://localhost:5000", "http://localhost:5059", TENANT, SECRET_TOKEN)
        out = io.StringIO()
        with mock.patch("urllib.request.urlopen", urlopen), redirect_stdout(out):
            api.get("/api/global-products", {"search": "x"})
        self.assertEqual(seen[0].get_header("Authorization"), "Bearer " + SECRET_TOKEN)
        self.assertEqual(seen[0].get_header("X-tenant-id"), TENANT)
        self.assertNotIn(SECRET_TOKEN, out.getvalue())
        self.assertNotIn(SECRET_TOKEN, str(m.ApiError(401, "X", "GET", "/p")))

    def test_no_mongo_and_no_approval_calls(self):
        with open(SCRIPT, encoding="utf-8") as handle:
            tree = ast.parse(handle.read())
        imported = {alias.name.split(".")[0] for node in ast.walk(tree) if isinstance(node, ast.Import)
                    for alias in node.names}
        imported |= {node.module.split(".")[0] for node in ast.walk(tree)
                     if isinstance(node, ast.ImportFrom) and node.module}
        self.assertFalse(imported & {"pymongo", "bson", "motor", "requests"})
        strings = [n.value for n in ast.walk(tree) if isinstance(n, ast.Constant) and isinstance(n.value, str)]
        self.assertFalse([s for s in strings if "/approve" in s or "/api/v1/workflow" in s or "mongodb://" in s])


if __name__ == "__main__":
    unittest.main()
