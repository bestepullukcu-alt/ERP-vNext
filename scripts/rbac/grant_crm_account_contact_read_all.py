"""MOD-0149-FU02 (§3.4, AC-16, S-19) — grant crm.account.read-all and/or crm.contact.read-all to ONE tenant role.

Why a script: both keys are EXPLICIT-GRANT-ONLY (AuthService ExplicitGrantOnlyPermissions) — the DataSeeder only
catalogues them, and no automatic path (module-entitlement sync, SuperAdmin full catalog, default role template) ever
grants them. Without them a user sees only the CRM accounts / contacts of their own territory; with them, on top of it,
every account (contact) whose country belongs to their company tree (Platform seat → MDM legal entities). Granting them
is a person's decision — run it yourself, LOCALLY / ON A TEST DATABASE. It is never run against the live system by an
agent; live grants are the tenant administrator's (pack §18).

Prerequisite (OD-13): CRM asks MDM `GET api/legal-entities` with the CALLER's token, so every role holding a read-all key
also needs `mdm.legal-entities.read` — without it the user gets 503 on both lists. This script WARNS when the role lacks
it; it never grants it. Order (§3.4): Auth catalog rows + Platform manifest live → mdm.legal-entities.read → read-all →
CRM DL-2.

Safety (memory mongo-guid-subtype-write-recipe / rolepermission-guid-subtype-login-500):
  * the tenant is a REQUIRED parameter — no tenant id lives in this repository (the fixed-tenant constant of
    grant_visit_planning_read_all is NOT copied);
  * every GUID is written as BSON binary subtype-4 (UuidStandard) — subtype-3 breaks ALL logins;
  * date fields are COPIED VERBATIM from a native rolePermissions doc of the same tenant;
  * the role is NEVER created and permissions are NEVER created (missing → abort with a message);
  * idempotent (existing non-deleted grant → skipped); every inserted row carries CreatedBy/AssignedBy marker
    `manual-grant-crm-account-contact-read-all` so it can be found and rolled back;
  * dry-run is the default: nothing is written without --apply.

Usage:
  py -3 scripts/rbac/grant_crm_account_contact_read_all.py --tenant <guid> --role "<RoleName>"
  py -3 scripts/rbac/grant_crm_account_contact_read_all.py --tenant <guid> --role "<RoleName>" --keys crm.account.read-all
  py -3 scripts/rbac/grant_crm_account_contact_read_all.py --tenant <guid> --role "<RoleName>" --apply
Rollback:
  db.rolePermissions.deleteMany({TenantId: UUID("<guid>"), CreatedBy: "manual-grant-crm-account-contact-read-all"})
Users holding the role must log in again (permissions are minted into the JWT).
"""
from __future__ import annotations

import argparse
import sys
import uuid

MARKER = "manual-grant-crm-account-contact-read-all"
ACCOUNT_READ_ALL = "crm.account.read-all"
CONTACT_READ_ALL = "crm.contact.read-all"
KEYS = [ACCOUNT_READ_ALL, CONTACT_READ_ALL]
MDM_READ = "mdm.legal-entities.read"


class MongoStore:
    """The few reads / one write the script needs, on the Auth database, for ONE tenant."""

    def __init__(self, uri: str, db_name: str, tenant: uuid.UUID):
        from pymongo import MongoClient  # lazy: the unit tests run without a database
        self._uri, self._db_name, self._tenant = uri, db_name, tenant
        self._db = MongoClient(uri, uuidRepresentation="standard")[db_name]

    @staticmethod
    def std(g: uuid.UUID):
        from bson.binary import Binary, UuidRepresentation
        return Binary.from_uuid(g, UuidRepresentation.STANDARD)  # subtype 4

    def roles(self) -> list:
        return list(self._db.roles.find({"TenantId": self._tenant, "IsDeleted": False}, {"Name": 1}))

    def permissions(self, keys: list) -> dict:
        return {p["Key"]: p for p in self._db.permissions.find({"Key": {"$in": keys}, "IsDeleted": False})}

    def held_permission_ids(self, role_id) -> set:
        return {g["PermissionId"] for g in self._db.rolePermissions.find(
            {"TenantId": self._tenant, "RoleId": role_id, "IsDeleted": False}, {"PermissionId": 1})}

    def native_template(self):
        # A real grant of THIS tenant not written by an ad-hoc script, to copy the date-field BSON types verbatim.
        return self._db.rolePermissions.find_one(
            {"TenantId": self._tenant, "IsDeleted": False, "CreatedBy": {"$not": {"$regex": "^manual-grant"}}})

    def new_grant(self, role_id, permission_id, template: dict, marker: str) -> dict:
        # Explicit field list — NOT a full template copy: a template carrying GrantSource=Module/SourceModuleCode would make
        # the entitlement sync treat this manual grant as revocable. Omitted GrantSource = System (0).
        return {
            "_id": self.std(uuid.uuid4()),
            "CreatedAt": template["CreatedAt"],   # [ticks, offset] array — verbatim BSON type
            "CreatedBy": marker,
            "UpdatedAt": None,
            "UpdatedBy": None,
            "IsDeleted": False,
            "TenantId": self.std(self._tenant),
            "RoleId": self.std(role_id),
            "PermissionId": self.std(permission_id),
            "AssignedAt": template["AssignedAt"],  # plain BSON DateTime — verbatim BSON type
            "AssignedBy": marker,
        }

    def insert(self, doc: dict) -> None:
        self._db.rolePermissions.insert_one(doc)

    def non_subtype4(self, marker: str) -> list:
        from pymongo import MongoClient
        raw = MongoClient(self._uri)[self._db_name]  # default codec → raw Binary, so the subtype is visible
        return [d["_id"] for d in raw.rolePermissions.find({"CreatedBy": marker})
                if any(getattr(d.get(f), "subtype", 4) != 4 for f in ("_id", "TenantId", "RoleId", "PermissionId"))]


def parse_keys(raw: str | None) -> list:
    """--keys: a comma list of the two read-all keys (default both); anything else is refused."""
    if raw is None:
        return list(KEYS)
    keys = [k.strip() for k in raw.split(",") if k.strip()]
    unknown = sorted(set(keys) - set(KEYS))
    if unknown or not keys:
        raise ValueError(f"--keys accepts only {KEYS}; got {keys or raw!r}")
    return sorted(set(keys), key=KEYS.index)


def run(store, role_name: str, keys: list, apply: bool, out=print) -> int:
    role = next((r for r in store.roles() if r["Name"] == role_name), None)
    if role is None:
        names = sorted(r["Name"] for r in store.roles())
        out(f"ABORT: role '{role_name}' not found in the tenant (this script never creates roles). Existing: {names}")
        return 2

    perms = store.permissions(keys + [MDM_READ])
    missing = [k for k in keys if k not in perms]
    if missing:
        out(f"ABORT: permission(s) not in the Auth catalog: {missing}. The Auth catalog rows (DataSeeder) must be live first "
            f"(§3.4); this script never creates permissions.")
        return 3

    held = store.held_permission_ids(role["_id"])
    if MDM_READ not in perms or perms[MDM_READ]["_id"] not in held:
        out(f"WARNING: role '{role_name}' does not hold {MDM_READ} — its users will get 503 on the CRM account and contact "
            f"lists until it is granted (OD-13). This script does NOT grant it.")

    todo = []
    for key in keys:
        if perms[key]["_id"] in held:
            out(f"skip (already granted): {key}")
        else:
            todo.append(key)

    out(f"role '{role_name}' ({role['_id']}): {len(todo)} grant(s) to insert: {todo}")
    if not apply:
        out("DRY-RUN — nothing written. Re-run with --apply.")
        return 0
    if not todo:
        out("OK: nothing to insert.")
        return 0

    template = store.native_template()
    if template is None:
        out("ABORT: no native rolePermissions doc of this tenant to copy date-field types from.")
        return 4

    for key in todo:
        store.insert(store.new_grant(role["_id"], perms[key]["_id"], template, MARKER))

    bad = store.non_subtype4(MARKER)
    if bad:
        out(f"ERROR: non-subtype-4 GUIDs on {bad} — roll back with the command in the docstring NOW.")
        return 5
    out(f"OK: {len(todo)} inserted, all GUIDs subtype-4. Role holders must log in again.")
    return 0


def main(argv=None) -> int:
    ap = argparse.ArgumentParser(description=__doc__.splitlines()[0])
    ap.add_argument("--tenant", required=True, type=uuid.UUID, help="the tenant id (GUID) — required, never defaulted")
    ap.add_argument("--role", required=True, help="exact role name in that tenant")
    ap.add_argument("--keys", default=None, help=f"comma list, default both: {','.join(KEYS)}")
    ap.add_argument("--mongo", default="mongodb://localhost:27017")
    ap.add_argument("--db", default="diten_auth_v3")
    ap.add_argument("--apply", action="store_true", help="actually write (default: dry-run)")
    args = ap.parse_args(argv)
    try:
        keys = parse_keys(args.keys)
    except ValueError as e:
        ap.error(str(e))
    return run(MongoStore(args.mongo, args.db, args.tenant), args.role, keys, args.apply)


if __name__ == "__main__":
    sys.exit(main())
