"""MOD-0220 §22.4 AC-T9 (MDM-0220-DL1) — the legacy approval count script is read-only and counts correctly.

Static tests read the script (AST) and load it by path; they need neither pymongo nor a mongod. Live tests start their OWN
disposable mongod from DITEN_TEST_MONGOD (random free port, --bind_ip 127.0.0.1, a temporary dbpath outside the
repository; tearDown stops only the PID it started) and run the script as a child process against it — never against a
shared, test or live database. Without DITEN_TEST_MONGOD the live tests are skipped (CI phase 1 has no mongod); with it,
a missing pymongo or a mongod that does not start is RED, named OWNED_TEST_MONGO_*.

    DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod PYTHONDONTWRITEBYTECODE=1 \
        python3 -m unittest discover -v -s scripts/tests -p test_mdm_legal_entity_approval_backfill_count.py
"""

from __future__ import annotations

import ast
import datetime
import importlib.util
import json
import os
import re
import shutil
import socket
import subprocess
import sys
import tempfile
import time
import unittest
import uuid

sys.dont_write_bytecode = True  # loading the script by path leaves no __pycache__ under scripts/

ROOT = os.path.dirname(os.path.dirname(os.path.dirname(os.path.abspath(__file__))))
SCRIPT = os.path.join(ROOT, "scripts", "data-load", "mdm_legal_entity_approval_backfill_count.py")
MONGOD_VARIABLE = "DITEN_TEST_MONGOD"
SHARED_PORT = int("270" + "17")
DB = "diten_mdm_dl1_count"
MARKER_KEY = "mdm-0220-dl1-legacy-approval-backfill"
COLUMNS = ("toplam", "APPROVED", "DRAFT", "SUBMITTED", "REJECTED", "TANIMSIZ", "aktarilacak_bos_alan",
           "aktarilacak_acik_draft", "kalan_draft", "dokunulmayan", "aktarilan_makbuz")
FORBIDDEN = ("insert", "update", "replace", "delete", "bulk_write", "find_one_and_", "create_index", "drop", "rename",
             "aggregate", "command")
MONGO_NAMES = {"client", "db", "entities", "markers", "receipts"}
READ_CALLS = {"count_documents", "distinct", "find"}


def load_script():
    spec = importlib.util.spec_from_file_location("mdm_legal_entity_approval_backfill_count", SCRIPT)
    module = importlib.util.module_from_spec(spec)
    spec.loader.exec_module(module)
    return module


def root_name(node):
    while isinstance(node, (ast.Attribute, ast.Subscript, ast.Call)):
        node = node.func if isinstance(node, ast.Call) else node.value
    return node.id if isinstance(node, ast.Name) else None


class CountScriptStaticTests(unittest.TestCase):
    @classmethod
    def setUpClass(cls):
        with open(SCRIPT, encoding="utf-8") as handle:
            cls.source = handle.read()
        cls.tree = ast.parse(cls.source)
        cls.module = load_script()

    def calls(self):
        return [node for node in ast.walk(self.tree) if isinstance(node, ast.Call)]

    def test_only_read_calls_on_mongo_objects(self):
        names = set()
        for node in ast.walk(self.tree):
            if isinstance(node, ast.Attribute):
                names.add(node.attr)
            elif isinstance(node, ast.Name):
                names.add(node.id)
            elif isinstance(node, (ast.FunctionDef, ast.ClassDef)):
                names.add(node.name)
            elif isinstance(node, ast.Constant) and isinstance(node.value, str):
                self.assertNotIn(node.value, ("$out", "$merge"), "an aggregation output stage is named")
        named = sorted(name for name in names if any(token in name.lower() for token in FORBIDDEN))
        self.assertEqual([], named, "a write, admin or aggregation name appears in the script")

        mongo_calls = [call for call in self.calls()
                       if isinstance(call.func, ast.Attribute) and root_name(call.func.value) in MONGO_NAMES]
        methods = {call.func.attr for call in mongo_calls}
        self.assertEqual(READ_CALLS, methods, "calls on Mongo objects other than count_documents / distinct / find")
        for call in mongo_calls:
            if call.func.attr != "find":
                continue
            keywords = {keyword.arg: keyword.value for keyword in call.keywords}
            self.assertIn("projection", keywords, "find without a projection")
            self.assertIsInstance(keywords["projection"], ast.Name)
            self.assertEqual("LIST_PROJECTION", keywords["projection"].id)
        self.assertEqual({"Code": 1, "LegalName": 1, "OperationalStatus": 1, "_id": 0}, self.module.LIST_PROJECTION)

    def test_no_apply_and_connection_only_from_environment(self):
        strings = {node.value for node in ast.walk(self.tree)
                   if isinstance(node, ast.Constant) and isinstance(node.value, str)}
        self.assertNotIn("--apply", strings)
        options = set()
        for call in self.calls():
            if isinstance(call.func, ast.Attribute) and call.func.attr == "add_argument":
                options.update(arg.value for arg in call.args
                               if isinstance(arg, ast.Constant) and str(arg.value).startswith("--"))
        self.assertEqual({"--dry-run", "--verify", "--env", "--out", "--tenant"}, options)

        environment = []
        for call in self.calls():
            func = call.func
            if (isinstance(func, ast.Attribute) and func.attr == "get" and isinstance(func.value, ast.Attribute)
                    and func.value.attr == "environ"):
                self.assertEqual(1, len(call.args) + len(call.keywords), "an environment read with a default")
                environment.append(call.args[0].value)
        for node in ast.walk(self.tree):
            if (isinstance(node, ast.Subscript) and isinstance(node.value, ast.Attribute)
                    and node.value.attr == "environ"):
                self.fail("os.environ[...] read — use .get without a default")
        self.assertEqual(["MONGO_URI", "MDM_DB"], environment)

        assigned = [node for node in ast.walk(self.tree) if isinstance(node, ast.Assign)
                    and any(isinstance(target, ast.Name) and target.id == "uri" for target in node.targets)]
        self.assertEqual(1, len(assigned))
        value = assigned[0].value
        self.assertTrue(isinstance(value, ast.Call) and isinstance(value.func, ast.Attribute)
                        and value.func.attr == "get" and value.args[0].value == "MONGO_URI")

    def test_client_opened_with_standard_uuid_representation(self):
        clients = [call for call in self.calls()
                   if (isinstance(call.func, ast.Attribute) and call.func.attr == "MongoClient")
                   or (isinstance(call.func, ast.Name) and call.func.id == "MongoClient")]
        self.assertEqual(1, len(clients))
        client = clients[0]
        self.assertEqual(["uri"], [arg.id for arg in client.args if isinstance(arg, ast.Name)])
        keywords = {keyword.arg: keyword.value for keyword in client.keywords}
        self.assertIn("uuidRepresentation", keywords)
        self.assertIsInstance(keywords["uuidRepresentation"], ast.Constant)
        self.assertEqual("standard", keywords["uuidRepresentation"].value)

    def test_filters_equal_the_pack_rule(self):
        module = self.module
        tenant = uuid.uuid4()
        eligible = {"IsDeleted": False, "$or": [{"ApprovalStatus": {"$exists": False}}, {"ApprovalStatus": 1}]}
        self.assertEqual(eligible, module.eligible_filter())  # §22.3.1 B.3
        self.assertEqual({"IsDeleted": False, "TenantId": tenant}, module.tenant_rows(tenant))
        self.assertEqual({"IsDeleted": False, "TenantId": tenant, "ApprovalStatus": {"$exists": False}},
                         module.absent_rows(tenant))
        for value in (1, 2, 3, 4):
            self.assertEqual({"IsDeleted": False, "TenantId": tenant, "ApprovalStatus": value},
                             module.value_rows(tenant, value))
        self.assertEqual({"IsDeleted": False, "TenantId": tenant, "ApprovalStatus": {"$exists": True, "$nin": [1, 2, 3, 4]}},
                         module.undefined_rows(tenant))
        self.assertEqual({"IsDeleted": False, "TenantId": tenant, "ApprovalStatus": {"$exists": True, "$nin": [1, 3]}},
                         module.untouched_rows(tenant))
        self.assertEqual({"$and": [eligible, {"$or": [{"TenantId": {"$exists": False}}, {"TenantId": None},
                                                      {"TenantId": uuid.UUID(int=0)}]}]},
                         module.tenantless_eligible())
        self.assertEqual(f"{MARKER_KEY}:{tenant}", module.marker_id(tenant))


def free_port():
    with socket.socket(socket.AF_INET, socket.SOCK_STREAM) as probe:
        probe.bind(("127.0.0.1", 0))
        return probe.getsockname()[1]


class CountScriptLiveTests(unittest.TestCase):
    def setUp(self):
        mongod = os.environ.get(MONGOD_VARIABLE)
        if not mongod:
            self.skipTest("OWNED_TEST_MONGO_UNAVAILABLE: DITEN_TEST_MONGOD is not set (no own mongod for the live tests)")
        try:
            import pymongo  # noqa: F401 — the live tests only
        except ImportError as exc:
            raise AssertionError("OWNED_TEST_MONGO_PYMONGO_MISSING: DITEN_TEST_MONGOD is set but pymongo is missing") from exc
        if not os.path.isabs(mongod) or not os.path.isfile(mongod):
            raise AssertionError(f"OWNED_TEST_MONGO_INVALID: {MONGOD_VARIABLE} is not an absolute path to a file")
        self.pymongo = pymongo
        self.port = free_port()
        if self.port == SHARED_PORT:
            raise AssertionError("OWNED_TEST_MONGO_SHARED_PORT: refusing the shared port")
        self.dbpath = tempfile.mkdtemp(prefix="diten_mdm_dl1_count_mongod_")
        self.outdir = tempfile.mkdtemp(prefix="diten_mdm_dl1_count_out_")
        self.process = subprocess.Popen(
            [mongod, "--port", str(self.port), "--bind_ip", "127.0.0.1", "--dbpath", self.dbpath, "--nounixsocket",
             "--quiet"],
            stdout=subprocess.DEVNULL, stderr=subprocess.DEVNULL, stdin=subprocess.DEVNULL)
        self.uri = f"mongodb://127.0.0.1:{self.port}/?directConnection=true&serverSelectionTimeoutMS=3000"
        self.client = pymongo.MongoClient(self.uri, uuidRepresentation="standard")
        deadline = time.monotonic() + 60
        while True:
            try:
                self.client.admin.command("ping")
                break
            except Exception as exc:  # noqa: BLE001 — not up yet
                if self.process.poll() is not None or time.monotonic() > deadline:
                    self.stop_own_mongod()
                    raise AssertionError(f"OWNED_TEST_MONGO_START_FAILED: own mongod did not answer ({type(exc).__name__})")
                time.sleep(0.2)
        self.db = self.client[DB]
        self.runs = 0

    def tearDown(self):
        self.stop_own_mongod()

    def stop_own_mongod(self):
        client = getattr(self, "client", None)
        if client is not None:
            client.close()
            self.client = None
        process = getattr(self, "process", None)
        if process is not None and process.poll() is None:
            process.terminate()  # only the PID this test started
            try:
                process.wait(timeout=20)
            except subprocess.TimeoutExpired:
                process.kill()
                process.wait()
        for directory in (getattr(self, "dbpath", None), getattr(self, "outdir", None)):
            if directory:
                shutil.rmtree(directory, ignore_errors=True)

    # ── seeds ──────────────────────────────────────────────────────────────────────────────────────────────────────
    def row(self, tenant, operational, approval, deleted=False, code=None):
        identifier = uuid.uuid4()
        document = {"_id": identifier, "Code": code or f"C-{identifier.hex[:8].upper()}",
                    "LegalName": f"Company {identifier.hex[:6]}", "OperationalStatus": operational, "IsDeleted": deleted,
                    "Version": 2}
        if tenant is not None:
            document["TenantId"] = tenant
        if approval is not None:
            document["ApprovalStatus"] = approval
        return document

    def ac6_seed(self, a, b):
        """Pack §22.4 AC-T6: 14 documents (tenant A unless B), 9 eligible."""
        return [
            self.row(a, 4, None), self.row(a, 5, None), self.row(a, 6, None),
            self.row(a, 1, None), self.row(a, 2, None), self.row(a, 3, None),
            self.row(a, 4, 1), self.row(a, 1, 1),
            self.row(a, 4, 2, code="SUB-1"), self.row(a, 4, 4, code="REJ-1"), self.row(a, 4, 7, code="UND-7"),
            self.row(a, 4, None, deleted=True), self.row(a, 4, 1, deleted=True),
            self.row(b, 4, None),
        ]

    def after_transfer(self, rows):
        """The state the runner leaves (pack §22.3.1 B.4), raw: rows 3 (Version +1), one marker per tenant, one receipt
        per transfer — the same BSON types the C# store writes (AC-T13 Q1 / AC-T6 B3 measure them there)."""
        now = datetime.datetime.now(datetime.timezone.utc).replace(microsecond=0)
        receipts, transferred = [], {}
        for document in rows:
            eligible = not document["IsDeleted"] and document.get("ApprovalStatus", 1) == 1
            if not eligible:
                continue
            before = document.get("ApprovalStatus")
            receipts.append({
                "_id": f"{document['TenantId']}:{document['_id']}:{uuid.uuid4()}",
                "TenantId": document["TenantId"], "LegalEntityId": document["_id"], "BeforeVersion": document["Version"],
                "BeforeApprovalStatus": before, "BeforeApprovalStatusName": "ABSENT" if before is None else "DRAFT",
                "AfterApprovalStatus": 3, "AfterApprovalStatusName": "APPROVED",
                "OperationalStatus": document["OperationalStatus"], "OccurredAtUtc": now, "ActorType": "system",
                "Reason": "LEGACY_RECORD_BACKFILL", "Source": "MDM-0220-DL1"})
            document["ApprovalStatus"] = 3
            document["Version"] += 1
            transferred[document["TenantId"]] = transferred.get(document["TenantId"], 0) + 1
        markers = [{"_id": f"{MARKER_KEY}:{tenant}", "Key": MARKER_KEY, "TenantId": tenant, "CompletedAtUtc": now,
                    "TransferredCount": count} for tenant, count in transferred.items()]
        return rows, markers, receipts

    def insert(self, collection, documents):
        for document in documents:
            self.db[collection].insert_one(document)

    # ── running the script ─────────────────────────────────────────────────────────────────────────────────────────
    def db_hash(self):
        return self.client[DB].command("dbHash")["md5"]

    def run_script(self, *args, uri=None):
        self.runs += 1
        out = os.path.join(self.outdir, f"count-{self.runs}.json")
        environment = dict(os.environ, MONGO_URI=uri or self.uri, MDM_DB=DB, PYTHONDONTWRITEBYTECODE="1")
        before = self.db_hash()
        done = subprocess.run([sys.executable, SCRIPT, *args, "--env", "test", "--out", out], env=environment,
                              capture_output=True, text=True, timeout=180)
        self.assertEqual(before, self.db_hash(), "the database changed during a script run")
        data = None
        text = ""
        if os.path.exists(out):
            with open(out, encoding="utf-8") as handle:
                text = handle.read()
            data = json.loads(text)
        return done.returncode, done.stdout, done.stderr, data, text

    @staticmethod
    def tenant_row(data, tenant):
        rows = [row for row in data["kiracilar"] if row["kiraci"] == str(tenant)]
        assert len(rows) == 1, rows
        return rows[0]

    @staticmethod
    def screen_rows(stdout):
        rows = {}
        for line in stdout.splitlines():
            parts = line.split()
            if len(parts) == len(COLUMNS) + 2 and (parts[0] == "TOPLAM" or re.fullmatch(r"[0-9a-f-]{36}", parts[0])):
                rows[parts[0]] = dict(zip(COLUMNS, (int(value) for value in parts[1:-1])))
        return rows

    def assert_screen_equals_json(self, stdout, data):
        screen = self.screen_rows(stdout)
        expected = {row["kiraci"]: {column: row[column] for column in COLUMNS} for row in data["kiracilar"]}
        expected["TOPLAM"] = {column: data["TOPLAM"][column] for column in COLUMNS}
        self.assertEqual(expected, screen)

    # ── tests ──────────────────────────────────────────────────────────────────────────────────────────────────────
    def test_owned_mongod_answers_ping(self):
        self.assertEqual(1.0, self.client.admin.command("ping")["ok"])

    def test_dry_run_on_ac_t6_seed(self):
        a, b = uuid.uuid4(), uuid.uuid4()
        self.insert("mdm_legal_entities", self.ac6_seed(a, b))

        code, stdout, stderr, data, _ = self.run_script("--dry-run")

        self.assertEqual(0, code, stderr)
        header = data["baslik"]
        self.assertEqual("test", header["ortam"])
        self.assertEqual(DB, header["veritabani"])
        self.assertEqual("dry-run", header["kip"])
        self.assertTrue(header["zaman_utc"].endswith("+00:00"))
        for value in ("test", DB, "dry-run", header["zaman_utc"]):
            self.assertIn(value, stdout)
        expected_a = {"toplam": 11, "APPROVED": 0, "DRAFT": 2, "SUBMITTED": 1, "REJECTED": 1, "TANIMSIZ": 1,
                      "aktarilacak_bos_alan": 6, "aktarilacak_acik_draft": 2, "kalan_draft": 0, "dokunulmayan": 3,
                      "aktarilan_makbuz": 0}
        expected_b = {column: 0 for column in COLUMNS}
        expected_b.update({"toplam": 1, "aktarilacak_bos_alan": 1})
        row_a, row_b = self.tenant_row(data, a), self.tenant_row(data, b)
        self.assertEqual(expected_a, {column: row_a[column] for column in COLUMNS})
        self.assertEqual(expected_b, {column: row_b[column] for column in COLUMNS})
        self.assertEqual({column: expected_a[column] + expected_b[column] for column in COLUMNS},
                         {column: data["TOPLAM"][column] for column in COLUMNS})
        self.assertEqual(0, data["bos_kiracili"])
        listing = sorted((item["kod"], item["deger"]) for item in row_a["dokunulmayan_liste"])
        self.assertEqual([("REJ-1", "REJECTED"), ("SUB-1", "SUBMITTED"), ("UND-7", "TANIMSIZ(7)")], listing)
        self.assertEqual({"kod", "yasal_ad", "operasyonel_durum", "deger"},
                         set(row_a["dokunulmayan_liste"][0].keys()))
        self.assert_screen_equals_json(stdout, data)

    def test_known_tenant_filter_gives_a_nonzero_count(self):
        a, b = uuid.uuid4(), uuid.uuid4()
        self.insert("mdm_legal_entities", self.ac6_seed(a, b))

        code, stdout, stderr, data, _ = self.run_script("--dry-run", "--tenant", str(b))

        self.assertEqual(0, code, stderr)
        self.assertEqual([str(b)], [row["kiraci"] for row in data["kiracilar"]])
        row = self.tenant_row(data, b)
        self.assertEqual(1, row["toplam"])
        self.assertEqual(1, row["aktarilacak_bos_alan"])

    def test_verify_after_transfer_and_with_late_rows(self):
        a, b = uuid.uuid4(), uuid.uuid4()
        rows, markers, receipts = self.after_transfer(self.ac6_seed(a, b))
        self.insert("mdm_legal_entities", rows)
        self.insert("mdm_maintenance_markers", markers)
        self.insert("mdm_legal_entity_approval_backfill_receipts", receipts)
        self.assertEqual(9, len(receipts))
        self.assertEqual(2, len(markers))

        code, stdout, stderr, data, _ = self.run_script("--verify")

        self.assertEqual(0, code, stderr)
        row_a, row_b = self.tenant_row(data, a), self.tenant_row(data, b)
        for row in (row_a, row_b):
            self.assertEqual(0, row["aktarilacak_bos_alan"])
            self.assertEqual(0, row["aktarilacak_acik_draft"])
            self.assertEqual(0, row["kalan_draft"])
        self.assertEqual((8, 0, 8, 3), (row_a["APPROVED"], row_a["DRAFT"], row_a["aktarilan_makbuz"], row_a["dokunulmayan"]))
        self.assertEqual((1, 1), (row_b["APPROVED"], row_b["aktarilan_makbuz"]))
        self.assert_screen_equals_json(stdout, data)

        # AC-T11's two late rows in the marked tenant A: an old copy's create (1) and a restored row (absent).
        self.insert("mdm_legal_entities", [self.row(a, 4, 1), self.row(a, 4, None)])

        code, stdout, stderr, data, _ = self.run_script("--verify")

        self.assertEqual(3, code, stderr)
        row_a = self.tenant_row(data, a)
        self.assertEqual(2, row_a["kalan_draft"])
        self.assertEqual(1, row_a["DRAFT"])
        self.assertEqual(0, row_a["aktarilacak_bos_alan"] + row_a["aktarilacak_acik_draft"])

    def test_tenantless_row_exits_4(self):
        self.insert("mdm_legal_entities", [self.row(None, 4, None)])

        code, stdout, stderr, data, _ = self.run_script("--dry-run")

        self.assertEqual(4, code, stderr)
        self.assertEqual(1, data["bos_kiracili"])

    def test_verify_before_the_runner_exits_3(self):
        self.insert("mdm_legal_entities", self.ac6_seed(uuid.uuid4(), uuid.uuid4()))

        code, stdout, stderr, data, _ = self.run_script("--verify")

        self.assertEqual(3, code, stderr)
        self.assertEqual(7, data["TOPLAM"]["aktarilacak_bos_alan"])  # A 6 + B 1
        self.assertEqual(2, data["TOPLAM"]["aktarilacak_acik_draft"])

    def test_connection_string_never_printed(self):
        password = "MARKER-PW-" + uuid.uuid4().hex
        user = "dl1reader" + uuid.uuid4().hex[:6]
        self.client.admin.command("createUser", user, pwd=password, roles=[{"role": "read", "db": DB}])
        self.insert("mdm_legal_entities", self.ac6_seed(uuid.uuid4(), uuid.uuid4()))
        secret_uri = (f"mongodb://{user}:{password}@127.0.0.1:{self.port}/?directConnection=true"
                      f"&serverSelectionTimeoutMS=3000&authSource=admin")

        code, stdout, stderr, data, text = self.run_script("--dry-run", uri=secret_uri)

        self.assertEqual(0, code, stderr)
        self.assertIsNotNone(data)
        for secret in (password, user, f"127.0.0.1:{self.port}", secret_uri):
            self.assertNotIn(secret, stdout)
            self.assertNotIn(secret, stderr)
            self.assertNotIn(secret, text)

        closed = free_port()
        unreachable = f"mongodb://{user}:{password}@127.0.0.1:{closed}/?directConnection=true&serverSelectionTimeoutMS=1500"
        code, stdout, stderr, data, text = self.run_script("--dry-run", uri=unreachable)

        self.assertEqual(2, code, stdout + stderr)
        self.assertIsNone(data)
        for secret in (password, user, f"127.0.0.1:{closed}", unreachable):
            self.assertNotIn(secret, stdout)
            self.assertNotIn(secret, stderr)
        self.assertNotIn("pymongo.errors.", stdout + stderr)


if __name__ == "__main__":
    unittest.main()
