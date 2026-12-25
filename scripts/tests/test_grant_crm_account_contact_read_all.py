"""MOD-0149-FU02 (AC-16, S-19) — scripts/rbac/grant_crm_account_contact_read_all.py.

  * the tenant is a REQUIRED parameter and the script carries no tenant id (no 97c5 constant);
  * dry-run is the default: without --apply nothing is written;
  * --apply writes only the missing keys with the marker; a second run adds nothing (idempotent);
  * --keys accepts only the two read-all keys;
  * a role without mdm.legal-entities.read gets a WARNING and the script never grants that key (OD-13);
  * a missing role or a missing catalog row aborts without writing.

Run:

    python3 -m unittest discover -s scripts/tests -p 'test_grant_crm_account_contact_read_all.py'
"""

from __future__ import annotations

import os
import re
import sys
import unittest
import uuid
from contextlib import redirect_stderr, redirect_stdout
from io import StringIO

SCRIPTS = os.path.dirname(os.path.dirname(os.path.abspath(__file__)))
sys.path.insert(0, os.path.join(SCRIPTS, "rbac"))
import grant_crm_account_contact_read_all as grant  # noqa: E402

SCRIPT = os.path.join(SCRIPTS, "rbac", "grant_crm_account_contact_read_all.py")
GUID = re.compile(r"[0-9a-fA-F]{8}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{4}-[0-9a-fA-F]{12}")


class FakeStore:
    """The MongoStore surface, in memory."""

    def __init__(self, role_names, keys, held=()):
        self.role_list = [{"_id": uuid.uuid4(), "Name": n} for n in role_names]
        self.perms = {k: {"_id": uuid.uuid4(), "Key": k} for k in keys}
        by_name = {r["Name"]: r["_id"] for r in self.role_list}
        self.grants = {(by_name[r], self.perms[k]["_id"]) for r, k in held}
        self.inserted = []

    def roles(self):
        return self.role_list

    def permissions(self, keys):
        return {k: self.perms[k] for k in keys if k in self.perms}

    def held_permission_ids(self, role_id):
        return {p for r, p in self.grants if r == role_id}

    def native_template(self):
        return {"CreatedAt": [1, 0], "AssignedAt": "2026-12-01"}

    def new_grant(self, role_id, permission_id, template, marker):
        return {"RoleId": role_id, "PermissionId": permission_id, "CreatedBy": marker}

    def insert(self, doc):
        self.inserted.append(doc)
        self.grants.add((doc["RoleId"], doc["PermissionId"]))

    def non_subtype4(self, marker):
        return []


ALL = [grant.ACCOUNT_READ_ALL, grant.CONTACT_READ_ALL, grant.MDM_READ]


def run(store, role="Marketing", keys=None, apply=False):
    lines = []
    code = grant.run(store, role, keys or list(grant.KEYS), apply, out=lines.append)
    return code, "\n".join(lines)


class TenantIsAParameter(unittest.TestCase):
    def test_tenant_and_role_are_required(self):
        for argv in ([], ["--role", "Marketing"], ["--tenant", str(uuid.uuid4())]):
            with self.subTest(argv=argv), redirect_stderr(StringIO()), self.assertRaises(SystemExit) as exit_:
                grant.main(argv)
            self.assertEqual(2, exit_.exception.code)

    def test_tenant_must_be_a_guid(self):
        with redirect_stderr(StringIO()), self.assertRaises(SystemExit):
            grant.main(["--tenant", "97c5", "--role", "Marketing"])

    def test_the_script_carries_no_tenant_id(self):
        with open(SCRIPT, encoding="utf-8") as f:
            source = f.read()
        self.assertEqual([], GUID.findall(source))
        self.assertNotIn("97c5", source.lower())


class DryRunIsTheDefault(unittest.TestCase):
    def test_without_apply_nothing_is_written(self):
        store = FakeStore(["Marketing"], ALL, held=[("Marketing", grant.MDM_READ)])
        code, text = run(store)
        self.assertEqual(0, code)
        self.assertEqual([], store.inserted)
        self.assertIn("DRY-RUN", text)
        self.assertIn(grant.ACCOUNT_READ_ALL, text)
        self.assertIn(grant.CONTACT_READ_ALL, text)

    def test_the_command_line_without_apply_writes_nothing(self):
        # the CLI itself (not only run()): no --apply flag ⇒ dry-run; --apply ⇒ written
        store = FakeStore(["Marketing"], ALL, held=[("Marketing", grant.MDM_READ)])
        real = grant.MongoStore
        grant.MongoStore = lambda *_: store
        try:
            with redirect_stdout(StringIO()):
                self.assertEqual(0, grant.main(["--tenant", str(uuid.uuid4()), "--role", "Marketing"]))
                self.assertEqual([], store.inserted)
                self.assertEqual(0, grant.main(["--tenant", str(uuid.uuid4()), "--role", "Marketing", "--apply"]))
        finally:
            grant.MongoStore = real
        self.assertEqual(2, len(store.inserted))

    def test_apply_writes_the_missing_keys_with_the_marker_then_nothing(self):
        store = FakeStore(["Marketing"], ALL, held=[("Marketing", grant.MDM_READ), ("Marketing", grant.ACCOUNT_READ_ALL)])
        code, _ = run(store, apply=True)
        self.assertEqual(0, code)
        self.assertEqual([store.perms[grant.CONTACT_READ_ALL]["_id"]], [d["PermissionId"] for d in store.inserted])
        self.assertTrue(all(d["CreatedBy"] == grant.MARKER for d in store.inserted))
        self.assertEqual("manual-grant-crm-account-contact-read-all", grant.MARKER)

        code, text = run(store, apply=True)
        self.assertEqual(0, code)
        self.assertEqual(1, len(store.inserted))
        self.assertIn("skip (already granted)", text)


class KeysAreOnlyTheTwoReadAllKeys(unittest.TestCase):
    def test_default_is_both(self):
        self.assertEqual([grant.ACCOUNT_READ_ALL, grant.CONTACT_READ_ALL], grant.parse_keys(None))

    def test_one_key_only(self):
        self.assertEqual([grant.CONTACT_READ_ALL], grant.parse_keys("crm.contact.read-all"))
        store = FakeStore(["Marketing"], ALL, held=[("Marketing", grant.MDM_READ)])
        run(store, keys=[grant.ACCOUNT_READ_ALL], apply=True)
        self.assertEqual([store.perms[grant.ACCOUNT_READ_ALL]["_id"]], [d["PermissionId"] for d in store.inserted])

    def test_other_keys_are_refused(self):
        for raw in ("crm.account.read", "crm.account.read-all,mdm.legal-entities.read", "crm.visit-plan.read-all", ","):
            with self.subTest(raw=raw), self.assertRaises(ValueError):
                grant.parse_keys(raw)


class MdmReadIsWarnedNeverGranted(unittest.TestCase):
    def test_role_without_mdm_read_is_warned_and_mdm_read_is_not_granted(self):
        store = FakeStore(["Marketing"], ALL)
        code, text = run(store, apply=True)
        self.assertEqual(0, code)
        self.assertIn("WARNING", text)
        self.assertIn(grant.MDM_READ, text)
        self.assertNotIn(store.perms[grant.MDM_READ]["_id"], [d["PermissionId"] for d in store.inserted])

    def test_role_with_mdm_read_is_not_warned(self):
        store = FakeStore(["Marketing"], ALL, held=[("Marketing", grant.MDM_READ)])
        _, text = run(store)
        self.assertNotIn("WARNING", text)


class AbortsWithoutWriting(unittest.TestCase):
    def test_missing_role(self):
        store = FakeStore(["Marketing"], ALL)
        code, text = run(store, role="Nobody", apply=True)
        self.assertEqual(2, code)
        self.assertEqual([], store.inserted)
        self.assertIn("never creates roles", text)

    def test_missing_catalog_row(self):
        store = FakeStore(["Marketing"], [grant.ACCOUNT_READ_ALL, grant.MDM_READ])
        code, text = run(store, apply=True)
        self.assertEqual(3, code)
        self.assertEqual([], store.inserted)
        self.assertIn(grant.CONTACT_READ_ALL, text)


if __name__ == "__main__":
    unittest.main()
