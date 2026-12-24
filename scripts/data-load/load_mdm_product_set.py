#!/usr/bin/env python3
"""LOCAL / DEV test-data loader: a small, coherent MDM product set created ONLY through the MDM HTTP API.

Purpose
    Global Product (GP) -> Global SKU (GSKU) -> Local SKU (LSKU), plus one material Item, plus GTINs in the identifier
    ledger — each record taken through the lifecycle the API itself runs (code reservation, draft, submit for approval).
    Unlike load_global_products.py (direct Mongo insert, no code-reservation ledger), every write here goes through the
    service's own commands, so the code-reservation ledger, the approval workflow and the GTIN ledger rules all apply.

What it does, per planned GP (default --count 3: GSKUs 1, 2, 1; one LSKU on the first GSKU; one Item; one GTIN for
each LSKU and each Item):
    1. GP   — look up by name (GET /api/global-products?search=); if absent: POST /api/global-products/code-reservations,
              then POST /api/global-products/drafts (the reservation is consumed by the draft).
    2. GSKU — while the GP is Draft or IdentityApproved (the API's "referenceable" rule): look up by GP + pack, else
              POST /api/gskus/drafts (UOM from GET /api/gskus/create-options; the server reserves the GSKU code).
    3. GP submit — Draft -> POST /api/global-products/{id}/submit (starts the Platform identity-approval workflow).
    4. GSKU submit — only once the GP is IdentityApproved (server rule GSKU_PARENT_NOT_APPROVED): POST /api/gskus/{id}/submit.
    5. LSKU — only on an IdentityApproved GSKU (server rule GSKU_NOT_REFERENCEABLE): look up by GSKU + market, else
              POST /api/lskus/drafts (market from GET /api/lskus/create-options), then POST /api/lskus/{id}/submit.
    6. Item — look up by name (GET /api/mdm/items?q=), else POST /api/mdm/items (PACKAGING_SECONDARY, base UOM from
              GET /api/mdm/items/options), then POST /api/mdm/items/{id}/submit (activation approval).
    7. GTIN — the GS1 test company prefix must be ACTIVE in the tenant (GET /api/gs1-company-prefixes; added with
              POST /api/gs1-company-prefixes when absent). One GTIN-13 per LSKU (level Lsku) and per Item (level Item),
              origin Own: prefix + item reference + GS1 mod-10 check digit. A target that already holds an Active GTIN at
              that level is skipped; a GTIN already held in the ledger (any status — AK-3) is never re-used.

Approval needs a second person. Every submit starts a Platform workflow whose task is decided by an approver from the
workflow's candidate list; Platform refuses the maker (SOD_VIOLATION). This script never approves anything: a record
in PendingIdentityApproval / PendingActivation is reported as WAITING and everything that depends on it is reported as
BLOCKED. After the approver decides in the Workflow inbox (and MDM's recovery worker applies the decision), run the
script again: it skips what exists and continues from where the chain stopped.

Environment (secrets only from the environment, never on the command line; the token is never printed)
    MDM_TENANT_ID          tenant GUID, sent as X-Tenant-Id (must match the token's tenant_id)   (or --tenant-id)
    MDM_TOKEN              bearer token of a tenant user (the maker)                              — or both of:
    MDM_LOGIN_EMAIL        tenant user e-mail  } POST {base}/api/tenant-auth/login (no MFA / no forced password change)
    MDM_LOGIN_PASSWORD     tenant user password}
    MDM_BASE_URL           default http://localhost:5000 (Gateway, AGENTS.md §3)                (or --base-url)
    MDM_LEDGER_BASE_URL    default http://localhost:5059 (MDM service, AGENTS.md §3)            (or --ledger-base-url)
                           The Gateway (ocelot.json) has no route for /api/product-identifiers or
                           /api/gs1-company-prefixes, so the ledger calls go to the MDM service port.
    MDM_GS1_TEST_PREFIX    GS1 company prefix for the test GTINs, default 9529999                (or --gs1-prefix)
                           Must start with 952: the GS1 prefix range reserved for demonstrations and examples, never
                           allocated to a company, so no generated GTIN can be a real published product's GTIN.

Permissions the maker's token needs: mdm.global-products.read/create/submit, mdm.gskus.read/create/submit,
mdm.lskus.read/create/submit, mdm.items.read/create/submit, mdm.product-identifiers.read/assign and, only when the test
prefix is not yet active, mdm.gs1-company-prefixes.manage.

Usage
    MDM_TENANT_ID=<guid> MDM_TOKEN=<jwt> python3 scripts/data-load/load_mdm_product_set.py [--dry-run] [--count 3]

    --dry-run           prints the planned calls and sends NOTHING (no login, no reads)
    --count N           number of GPs (1..20, default 3)
    --name-prefix TEXT  record name prefix (default "DLTEST MDM SET"); names are "<prefix> GP 001" etc.
    --pack-uom / --market / --item-uom   pick a code from the server's option lists (default: first by sort order)
    --allow-non-local   required to talk to a host other than localhost / 127.0.0.1 / ::1 / *.localhost

What it does NOT do
    - no Mongo access of any kind (no reads, no writes); no direct database or code-ledger manipulation;
    - no approval, rejection or withdrawal of any workflow task, and no impersonation of the approver;
    - no Brand link, Finished Good, correction, retirement or GTIN retirement / withdrawal;
    - no legal-entity scope assignment: with the product legal-entity scope in Enforced mode a new GP may be invisible to
      the maker until a scope policy covers it (the API answers 404; the script reports it and stops that branch);
    - no Gateway / service configuration change; no workflow template or approver setup (scripts/dev/setup-service-trust.*).

Exit codes: 0 done (WAITING / BLOCKED items are normal) · 2 at least one call FAILED · 3 usage or environment error.
"""

from __future__ import annotations

import argparse
import hashlib
import json
import os
import re
import sys
import unicodedata
import urllib.error
import urllib.parse
import urllib.request
import uuid
from dataclasses import dataclass, field

DEFAULT_BASE_URL = "http://localhost:5000"  # Gateway (AGENTS.md §3)
DEFAULT_LEDGER_BASE_URL = "http://localhost:5059"  # MDM service (AGENTS.md §3) — no Gateway route for the ledger
DEFAULT_GS1_PREFIX = "9529999"
GS1_DEMO_RANGE = "952"  # GS1 prefix reserved for demonstrations and examples
DEFAULT_NAME_PREFIX = "DLTEST MDM SET"
DEFAULT_COUNT = 3
MAX_COUNT = 20
PACK_QUANTITIES = (10, 20)
ITEM_MATERIAL_TYPE = "PACKAGING_SECONDARY"  # packaging: no storage condition needed for activation (ItemActivationGate)
NAMESPACE = uuid.UUID("6f1c7a52-3d0e-4b7e-9a51-0d2f7c3e8b14")  # this loader's own UUIDv5 namespace (operation ids)
MAX_GTIN_ATTEMPTS = 20
LOCAL_HOSTS = {"localhost", "127.0.0.1", "::1"}

EXIT_OK = 0
EXIT_FAILED = 2
EXIT_USAGE = 3

# ProductIdentityLifecycleStatus (GP / GSKU / LSKU) and ItemLifecycleStatus — serialized as numbers.
IDENTITY_STATUS = {1: "Draft", 2: "PendingIdentityApproval", 3: "IdentityApproved", 4: "Retired"}
ITEM_STATUS = {1: "Draft", 2: "PendingActivation", 3: "Active", 4: "Deactivated", 5: "Retired"}


# ── pure parts (unit-tested) ───────────────────────────────────────────────────────────────────────────────────────
def gs1_check_digit(body: str) -> int:
    """GS1 mod-10 check digit of the digits before it (weights 3,1,3,... from the right) — StockBehaviourRules."""
    if not body or not body.isdigit():
        raise ValueError("digits required")
    total = 0
    for i, ch in enumerate(reversed(body)):
        total += int(ch) * (3 if i % 2 == 0 else 1)
    return (10 - total % 10) % 10


def is_valid_gtin14(gtin: str) -> bool:
    """The server's IsValidGtin14: exactly 14 ASCII digits whose last one is the check digit of the first 13."""
    return (isinstance(gtin, str) and len(gtin) == 14 and gtin.isascii() and gtin.isdigit()
            and gs1_check_digit(gtin[:13]) == int(gtin[13]))


def to_gtin14(gtin: str) -> str | None:
    """The server's Gs1Rules.ToGtin14: 8 / 12 / 13 / 14 digits, left-padded to 14, check digit holds; else None."""
    if not isinstance(gtin, str) or len(gtin) not in (8, 12, 13, 14) or not (gtin.isascii() and gtin.isdigit()):
        return None
    padded = gtin.rjust(14, "0")
    return padded if is_valid_gtin14(padded) else None


def validate_test_prefix(prefix: str) -> str | None:
    """None when usable; else why not. Gs1Rules.IsValidPrefix (4–12 digits) + this loader's demo-range rule."""
    if not isinstance(prefix, str) or not (prefix.isascii() and prefix.isdigit()) or not 4 <= len(prefix) <= 12:
        return "GS1 company prefix must be 4-12 digits"
    if not prefix.startswith(GS1_DEMO_RANGE):
        return f"test GS1 company prefix must start with {GS1_DEMO_RANGE} (GS1 demonstration range)"
    if len(prefix) > 11:
        return "prefix leaves no digit for the item reference of a GTIN-13"
    return None


def make_gtin13(prefix: str, item_reference: int) -> str:
    """GTIN-13 = prefix + zero-padded item reference + check digit (the server stores it as GTIN-14 with a leading 0)."""
    width = 12 - len(prefix)
    if item_reference < 0 or item_reference >= 10 ** width:
        raise ValueError("item reference out of range for this prefix")
    body = prefix + str(item_reference).rjust(width, "0")
    return body + str(gs1_check_digit(body))


def next_free_gtin13(prefix: str, used_gtin14: set[str], start: int = 1) -> tuple[str, int]:
    """The first GTIN-13 under the prefix (item reference >= start) whose GTIN-14 is not in the ledger set."""
    width = 12 - len(prefix)
    ref = start
    while ref < 10 ** width:
        candidate = make_gtin13(prefix, ref)
        if "0" + candidate not in used_gtin14:
            return candidate, ref
        ref += 1
    raise ValueError("no free item reference left under this prefix")


def normalize_name(name: str) -> str:
    """GlobalProductNameRules.NormalizeDuplicateKey: trim, NFKC, upper-case (the server's duplicate key)."""
    return unicodedata.normalize("NFKC", name.strip()).upper()


@dataclass(frozen=True)
class GskuSpec:
    index: int
    pack_quantity: int
    with_lsku: bool


@dataclass(frozen=True)
class GpSpec:
    index: int
    name: str
    gskus: tuple[GskuSpec, ...]
    item_name: str


def validate_name_prefix(prefix: str) -> str | None:
    if not isinstance(prefix, str) or not re.fullmatch(r"[A-Za-z0-9][A-Za-z0-9 \-]{1,59}", prefix):
        return "name prefix: 2-60 characters, letters, digits, space or hyphen"
    return None


def build_plan(count: int, name_prefix: str = DEFAULT_NAME_PREFIX) -> list[GpSpec]:
    """count GPs; GSKUs alternate 1, 2, 1, ...; one LSKU on each GP's first GSKU; one Item per GP."""
    if not 1 <= count <= MAX_COUNT:
        raise ValueError(f"count must be 1..{MAX_COUNT}")
    if (why := validate_name_prefix(name_prefix)) is not None:
        raise ValueError(why)
    plan = []
    for i in range(1, count + 1):
        gsku_count = 1 if i % 2 == 1 else 2
        gskus = tuple(GskuSpec(j, PACK_QUANTITIES[j - 1], j == 1) for j in range(1, gsku_count + 1))
        plan.append(GpSpec(i, f"{name_prefix} GP {i:03d}", gskus, f"{name_prefix} CARTON {i:03d}"))
    return plan


# Decisions: what to do with a record, given what the API answered on lookup.
CREATE, SUBMIT, SKIP, WAIT, STOP = "create", "submit", "skip", "wait", "stop"


def decide_identity(status: int | None, parent_ready: bool = True) -> str:
    """GP / GSKU / LSKU: absent -> create (if the parent allows); Draft -> submit (if the parent is approved);
    Pending -> wait for the approver; IdentityApproved -> skip; Retired / unknown -> stop (never revived)."""
    if status is None:
        return CREATE
    if status == 1:
        return SUBMIT if parent_ready else WAIT
    if status == 2:
        return WAIT
    if status == 3:
        return SKIP
    return STOP


def decide_item(status: int | None) -> str:
    """Item: absent -> create; Draft -> submit; PendingActivation -> wait; Active -> skip; Deactivated / Retired -> stop."""
    return {None: CREATE, 1: SUBMIT, 2: WAIT, 3: SKIP}.get(status, STOP)


def decide_gtin(rows: list[dict], target_id: str, level: str) -> str | None:
    """The Active GTIN the target already holds at the level (skip), or None (assign one)."""
    for row in rows:
        if (str(row.get("targetId", "")).lower() == target_id.lower() and row.get("packagingLevel") == level
                and row.get("status") == "Active"):
            return row.get("gtin")
    return None


def op_id(tenant: str, *parts: object) -> str:
    """A stable operation id (Idempotency-Key GUID) — the same step of the same record repeats as a replay."""
    return str(uuid.uuid5(NAMESPACE, "|".join([tenant.lower(), *map(str, parts)])))


def text_key(kind: str, tenant: str, *parts: object) -> str:
    """A stable text idempotency key (<= 120 chars) for the creates that take one."""
    digest = hashlib.sha256("|".join([tenant.lower(), kind, *map(str, parts)]).encode()).hexdigest()[:40]
    return f"dlmdmset-{kind}-{digest}"


def is_local_url(url: str) -> bool:
    host = (urllib.parse.urlsplit(url).hostname or "").lower()
    return host in LOCAL_HOSTS or host.endswith(".localhost")


# ── HTTP ──────────────────────────────────────────────────────────────────────────────────────────────────────────
class ApiError(Exception):
    def __init__(self, status: int, code: str, method: str, path: str):
        super().__init__(f"{method} {path} -> {status} {code}")
        self.status, self.code = status, code


class Api:
    def __init__(self, base_url: str, ledger_base_url: str, tenant: str, token: str | None, timeout: float = 30.0):
        self.base, self.ledger = base_url.rstrip("/"), ledger_base_url.rstrip("/")
        self.tenant, self._token, self.timeout = tenant, token, timeout

    def login(self, email: str, password: str) -> None:
        body = self._send("POST", self.base, "/api/tenant-auth/login", {"email": email, "password": password}, auth=False)
        data = body.get("data") or {}
        if data.get("requiresMfa") or data.get("requiresPasswordChange") or not data.get("accessToken"):
            raise ApiError(0, "LOGIN_NEEDS_INTERACTION (MFA / password change) — set MDM_TOKEN instead", "POST",
                           "/api/tenant-auth/login")
        self._token = data["accessToken"]

    def get(self, path: str, query: dict | None = None, ledger: bool = False):
        if query:
            path += "?" + urllib.parse.urlencode({k: v for k, v in query.items() if v is not None})
        return self._send("GET", self.ledger if ledger else self.base, path, None).get("data")

    def post(self, path: str, body: dict, key: str | None = None, ledger: bool = False):
        """The envelope's data; a 2xx without data (e.g. 202 *_RECONCILIATION_REQUIRED) is raised as ApiError."""
        envelope = self._send("POST", self.ledger if ledger else self.base, path, body, key=key)
        if envelope.get("data") is None:
            errors = envelope.get("errors") or []
            code = errors[0] if errors and isinstance(errors[0], str) else "NO_DATA"
            raise ApiError(int(envelope.get("statusCode") or 0), str(code), "POST", path)
        return envelope["data"]

    def post_accepted(self, path: str, body: dict, key: str | None = None) -> None:
        """A lifecycle command whose answer is re-read afterwards (any 2xx is accepted)."""
        self._send("POST", self.base, path, body, key=key)

    def _send(self, method: str, base: str, path: str, body, key: str | None = None, auth: bool = True) -> dict:
        headers = {"Accept": "application/json", "X-Tenant-Id": self.tenant}
        if auth and self._token:
            headers["Authorization"] = "Bearer " + self._token
        if key:
            headers["Idempotency-Key"] = key
        data = None
        if body is not None:
            data = json.dumps(body).encode()
            headers["Content-Type"] = "application/json"
        request = urllib.request.Request(base + path, data=data, method=method, headers=headers)
        try:
            with urllib.request.urlopen(request, timeout=self.timeout) as response:
                status, raw = response.status, response.read()
        except urllib.error.HTTPError as error:
            status, raw = error.code, error.read()
        except (urllib.error.URLError, TimeoutError, OSError) as error:
            raise ApiError(0, f"UNREACHABLE ({type(error).__name__})", method, path.split("?")[0]) from None
        try:
            parsed = json.loads(raw) if raw else {}
        except ValueError:
            parsed = {}
        if not isinstance(parsed, dict):
            parsed = {"data": parsed}
        if 200 <= status < 300:
            return parsed
        errors = parsed.get("errors") or []
        code = errors[0] if errors and isinstance(errors[0], str) else parsed.get("title") or "HTTP_ERROR"
        raise ApiError(status, str(code), method, path.split("?")[0])


# ── the run ───────────────────────────────────────────────────────────────────────────────────────────────────────
@dataclass
class Report:
    lines: list[str] = field(default_factory=list)
    failed: int = 0

    def add(self, verb: str, what: str, detail: str = "") -> None:
        if verb == "FAILED":
            self.failed += 1
        line = f"{verb:<9} {what}" + (f" — {detail}" if detail else "")
        self.lines.append(line)
        print(line, flush=True)


APPROVER_NOTE = ("approval pending in the Platform Workflow inbox; the maker cannot approve it (SOD_VIOLATION) — an "
                 "approver from the workflow's candidate list decides it, then re-run this script")


class Loader:
    def __init__(self, api: Api, args, report: Report):
        self.api, self.args, self.r = api, args, report
        self.tenant = api.tenant
        self._gsku_uom: str | None = None
        self._market: str | None = None
        self._item_uom: str | None = None
        self._ledger_rows: list[dict] | None = None
        self._prefix_ready: bool | None = None

    # options (the server's own lists; a given code must be one of them)
    @staticmethod
    def _pick(options: list[dict], wanted: str | None, label: str) -> str:
        codes = [o.get("code") for o in sorted(options, key=lambda o: o.get("sortOrder", 0)) if o.get("code")]
        if not codes:
            raise ApiError(0, f"NO_{label}_OPTIONS", "GET", "options")
        if wanted:
            if wanted not in codes:
                raise ApiError(0, f"{label}_NOT_OFFERED ({wanted}); offered: {', '.join(codes[:10])}", "GET", "options")
            return wanted
        return codes[0]

    def gsku_uom(self) -> str:
        if self._gsku_uom is None:
            data = self.api.get("/api/gskus/create-options", {"pageSize": 1}) or {}
            self._gsku_uom = self._pick(data.get("uoms") or [], self.args.pack_uom, "PACK_UOM")
        return self._gsku_uom

    def market(self) -> str:
        if self._market is None:
            data = self.api.get("/api/lskus/create-options", {"pageSize": 1}) or {}
            self._market = self._pick(data.get("markets") or [], self.args.market, "MARKET")
        return self._market

    def item_uom(self) -> str:
        if self._item_uom is None:
            data = self.api.get("/api/mdm/items/options") or {}
            types = [o.get("code") for o in data.get("materialTypes") or []]
            if ITEM_MATERIAL_TYPE not in types:
                raise ApiError(0, f"MATERIAL_TYPE_NOT_OFFERED ({ITEM_MATERIAL_TYPE})", "GET", "/api/mdm/items/options")
            self._item_uom = self._pick(data.get("uoms") or [], self.args.item_uom, "ITEM_UOM")
        return self._item_uom

    # paging helper
    def _find(self, path: str, query: dict, match, items_key: str = "items", page_key: str = "pageNumber",
              ledger: bool = False, pages: int = 10):
        for page in range(1, pages + 1):
            data = self.api.get(path, {**query, page_key: page}, ledger=ledger) or {}
            rows = data.get(items_key) or []
            for row in rows:
                if match(row):
                    return row
            if len(rows) < int(query.get("pageSize", 20)):
                return None
        return None

    # ── GP ──
    def ensure_gp(self, spec: GpSpec) -> dict | None:
        wanted = normalize_name(spec.name)
        row = self._find("/api/global-products", {"search": spec.name, "pageSize": 100},
                         lambda r: normalize_name(r.get("globalProductName", "")) == wanted)
        if row is None:
            key = text_key("gp", self.tenant, wanted)
            reservation = self.api.post("/api/global-products/code-reservations",
                                        {"globalProductName": spec.name, "idempotencyKey": key + "-reserve"})
            draft = self.api.post("/api/global-products/drafts", {
                "globalProductName": spec.name, "reservationId": reservation["reservationId"],
                "expectedReservationVersion": reservation["version"], "idempotencyKey": key + "-create"})
            self.r.add("CREATED", f"GP {draft['canonicalCode']} '{spec.name}'", "Draft (code reservation consumed)")
            gp_id = draft["globalProductId"]
        else:
            self.r.add("SKIPPED", f"GP {row['canonicalCode']} '{spec.name}'", "already exists")
            gp_id = row["id"]
        return self.api.get(f"/api/global-products/{gp_id}")

    def submit_gp(self, gp: dict) -> dict:
        action = decide_identity(gp["lifecycleStatus"])
        label = f"GP {gp['canonicalCode']}"
        if action == SUBMIT:
            self.api.post_accepted(f"/api/global-products/{gp['id']}/submit", {"expectedVersion": gp["version"]},
                          key=op_id(self.tenant, "gp-submit", gp["id"], gp["version"]))
            gp = self.api.get(f"/api/global-products/{gp['id']}")
            self.r.add("SUBMITTED", label, f"now {IDENTITY_STATUS.get(gp['lifecycleStatus'])}")
        if gp["lifecycleStatus"] == 2:
            self.r.add("WAITING", label, APPROVER_NOTE)
        elif gp["lifecycleStatus"] == 4:
            self.r.add("BLOCKED", label, "Retired — not used for new children")
        return gp

    # ── GSKU ──
    def ensure_gsku_draft(self, gp: dict, spec: GskuSpec) -> dict | None:
        label = f"GSKU {spec.index} of GP {gp['canonicalCode']} (pack {spec.pack_quantity})"
        uom = self.gsku_uom()
        row = self._find("/api/gskus", {"search": gp["canonicalCode"], "pageSize": 100},
                         lambda r: str(r.get("globalProductId")).lower() == gp["id"].lower()
                         and float(r.get("packQuantity", -1)) == float(spec.pack_quantity)
                         and r.get("packUomCode") == uom)
        if row is not None:
            self.r.add("SKIPPED", f"{label} {row['canonicalCode']}", "already exists")
            return self.api.get(f"/api/gskus/{row['id']}")
        if gp["lifecycleStatus"] not in (1, 3):  # the API's referenceable parent rule (PARENT_NOT_REFERENCEABLE)
            self.r.add("BLOCKED", label, "GP is not Draft / IdentityApproved — a GSKU cannot be created now")
            return None
        created = self.api.post("/api/gskus/drafts",
                                {"globalProductId": gp["id"], "packQuantity": spec.pack_quantity, "packUomCode": uom},
                                key=text_key("gsku", self.tenant, gp["id"], spec.index, spec.pack_quantity, uom))
        self.r.add("CREATED", f"{label} {created['canonicalCode']}", f"Draft, {spec.pack_quantity} {uom}")
        return self.api.get(f"/api/gskus/{created['gskuId']}")

    def submit_gsku(self, gp: dict, gsku: dict) -> dict:
        label = f"GSKU {gsku['canonicalCode']}"
        action = decide_identity(gsku["lifecycleStatus"], parent_ready=gp["lifecycleStatus"] == 3)
        if action == SUBMIT:
            self.api.post_accepted(f"/api/gskus/{gsku['id']}/submit", {"expectedVersion": gsku["gskuVersion"]},
                          key=op_id(self.tenant, "gsku-submit", gsku["id"], gsku["gskuVersion"]))
            gsku = self.api.get(f"/api/gskus/{gsku['id']}")
            self.r.add("SUBMITTED", label, f"now {IDENTITY_STATUS.get(gsku['lifecycleStatus'])}")
        elif action == WAIT and gsku["lifecycleStatus"] == 1:
            self.r.add("BLOCKED", label, "Draft; submit waits until its GP is IdentityApproved (GSKU_PARENT_NOT_APPROVED)")
        if gsku["lifecycleStatus"] == 2:
            self.r.add("WAITING", label, APPROVER_NOTE)
        return gsku

    # ── LSKU ──
    def ensure_lsku(self, gsku: dict) -> dict | None:
        label = f"LSKU of GSKU {gsku['canonicalCode']}"
        if gsku["lifecycleStatus"] != 3:
            self.r.add("BLOCKED", label, "the GSKU is not IdentityApproved yet (GSKU_NOT_REFERENCEABLE)")
            return None
        market = self.market()
        # The LSKU list searches the LSKU code or the market code (LskuRepository), not the GSKU code.
        row = self._find("/api/lskus", {"search": market, "pageSize": 100},
                         lambda r: str(r.get("gskuId")).lower() == gsku["id"].lower() and r.get("marketCode") == market)
        if row is not None:
            self.r.add("SKIPPED", f"{label} {row['canonicalCode']}", f"already exists ({market})")
            lsku = self.api.get(f"/api/lskus/{row['id']}")
        else:
            key = text_key("lsku", self.tenant, gsku["id"], market)
            body = {"gskuId": gsku["id"], "marketCode": market}
            try:
                try:
                    created = self.api.post("/api/lskus/drafts", body, key=key)
                except ApiError as error:
                    # 202 LSKU_BINDING_RECONCILIATION_REQUIRED: the API's way out is the same command again (same key).
                    if error.code != "LSKU_BINDING_RECONCILIATION_REQUIRED":
                        raise
                    created = self.api.post("/api/lskus/drafts", body, key=key)
            except ApiError as error:
                if error.code == "LSKU_MARKET_ALREADY_EXISTS":
                    self.r.add("SKIPPED", label, f"{market} LSKU exists but is not visible to this user")
                    return None
                raise
            self.r.add("CREATED", f"{label} {created['canonicalCode']}", f"Draft, market {market}")
            lsku = self.api.get(f"/api/lskus/{created['lskuId']}")
        return lsku

    def submit_lsku(self, lsku: dict) -> dict:
        label = f"LSKU {lsku['canonicalCode']}"
        if decide_identity(lsku["lifecycleStatus"]) == SUBMIT:
            self.api.post_accepted(f"/api/lskus/{lsku['id']}/submit", {"expectedVersion": lsku["version"]},
                          key=op_id(self.tenant, "lsku-submit", lsku["id"], lsku["version"]))
            lsku = self.api.get(f"/api/lskus/{lsku['id']}")
            self.r.add("SUBMITTED", label, f"now {IDENTITY_STATUS.get(lsku['lifecycleStatus'])}")
        if lsku["lifecycleStatus"] == 2:
            self.r.add("WAITING", label, APPROVER_NOTE)
        return lsku

    # ── Item ──
    def ensure_item(self, spec: GpSpec) -> dict:
        wanted = normalize_name(spec.item_name)
        row = self._find("/api/mdm/items", {"q": spec.item_name, "pageSize": 100, "materialType": ITEM_MATERIAL_TYPE},
                         lambda r: normalize_name(r.get("name", "")) == wanted, page_key="page")
        if row is not None:
            self.r.add("SKIPPED", f"Item {row['canonicalCode']} '{spec.item_name}'", "already exists")
            return self.api.get(f"/api/mdm/items/{row['id']}")
        created = self.api.post("/api/mdm/items", {
            "name": spec.item_name, "description": "Test data (load_mdm_product_set.py)",
            "materialType": ITEM_MATERIAL_TYPE, "baseUomCode": self.item_uom(), "uomConversions": [],
            "storageConditionCodes": [], "lotControlled": False, "stockable": False,
            "idempotencyKey": text_key("item", self.tenant, wanted)})  # the answer is the new item's id
        item = self.api.get(f"/api/mdm/items/{created}")
        self.r.add("CREATED", f"Item {item['canonicalCode']} '{spec.item_name}'", "Draft")
        return item

    def submit_item(self, item: dict) -> dict:
        label = f"Item {item['canonicalCode']}"
        action = decide_item(item["lifecycleStatus"])
        if action == SUBMIT:
            self.api.post_accepted(f"/api/mdm/items/{item['id']}/submit", {"expectedVersion": item["version"]})
            item = self.api.get(f"/api/mdm/items/{item['id']}")
            self.r.add("SUBMITTED", label, f"now {ITEM_STATUS.get(item['lifecycleStatus'])}")
        if item["lifecycleStatus"] == 2:
            self.r.add("WAITING", label, APPROVER_NOTE)
        elif action == STOP:
            self.r.add("BLOCKED", label, f"{ITEM_STATUS.get(item['lifecycleStatus'])} — left as it is")
        return item

    # ── GS1 prefix + GTIN ledger ──
    def prefix_ready(self) -> bool:
        if self._prefix_ready is None:
            prefix = self.args.gs1_prefix
            active = [p.get("prefix") for p in (self.api.get("/api/gs1-company-prefixes", ledger=True) or [])]
            if prefix in active:
                self.r.add("SKIPPED", f"GS1 prefix {prefix}", "already active")
                self._prefix_ready = True
            elif any(a.startswith(prefix) or prefix.startswith(a) for a in active if a):
                self.r.add("BLOCKED", f"GS1 prefix {prefix}",
                           "overlaps another active prefix (GS1_PREFIX_CONFLICT) — choose another MDM_GS1_TEST_PREFIX")
                self._prefix_ready = False
            else:
                self.api.post("/api/gs1-company-prefixes", {"prefix": prefix},
                              key=op_id(self.tenant, "gs1-prefix", prefix), ledger=True)
                self.r.add("CREATED", f"GS1 prefix {prefix}", "active (test / demonstration range)")
                self._prefix_ready = True
        return self._prefix_ready

    def ledger_rows(self) -> list[dict]:
        if self._ledger_rows is None:
            rows, page = [], 1
            while True:
                data = self.api.get("/api/product-identifiers",
                                    {"search": "0" + self.args.gs1_prefix, "page": page, "pageSize": 100}, ledger=True) or {}
                batch = data.get("items") or []
                rows.extend(batch)
                if len(batch) < 100 or page >= 100:
                    break
                page += 1
            self._ledger_rows = rows
        return self._ledger_rows

    def ensure_gtin(self, kind: str, target: dict) -> None:
        label = f"GTIN for {kind} {target['canonicalCode']}"
        if not self.prefix_ready():
            self.r.add("BLOCKED", label, "no usable GS1 test prefix")
            return
        rows = self.ledger_rows()
        held = decide_gtin(rows, target["id"], kind)
        if held:
            self.r.add("SKIPPED", label, f"already holds {held}")
            return
        used = {row.get("gtin") for row in rows}
        start = 1
        for _ in range(MAX_GTIN_ATTEMPTS):
            gtin13, ref = next_free_gtin13(self.args.gs1_prefix, used, start)
            try:
                view = self.api.post("/api/product-identifiers", {
                    "gtin": gtin13, "packagingLevel": kind, "targetKind": kind, "targetId": target["id"],
                    "origin": "Own"}, key=op_id(self.tenant, "gtin-assign", kind, target["id"], gtin13), ledger=True)
            except ApiError as error:
                if error.code == "GTIN_CONFLICT":  # held by a row this user cannot see (AK-3): never re-used, next one
                    used.add("0" + gtin13)
                    start = ref + 1
                    continue
                if error.code == "GTIN_LEVEL_OCCUPIED":
                    self.r.add("SKIPPED", label, "the target already holds an active GTIN at this level")
                    return
                raise
            rows.append(view)
            self.r.add("CREATED", label, f"{view['gtin']} (Own, level {kind})")
            return
        self.r.add("FAILED", label, f"no free GTIN after {MAX_GTIN_ATTEMPTS} attempts")

    # ── one GP's chain ──
    def run_gp(self, spec: GpSpec) -> None:
        gp = self.step(f"GP '{spec.name}'", self.ensure_gp, spec)
        if gp is not None:
            if gp["lifecycleStatus"] == 4:
                self.r.add("BLOCKED", f"GP {gp['canonicalCode']}", "Retired — chain stops")
            else:
                gskus = [self.step(f"GSKU {g.index} of '{spec.name}'", self.ensure_gsku_draft, gp, g) for g in spec.gskus]
                gp = self.step(f"GP {gp['canonicalCode']} submit", self.submit_gp, gp) or gp
                for gspec, gsku in zip(spec.gskus, gskus):
                    if gsku is None:
                        continue
                    gsku = self.step(f"GSKU {gsku['canonicalCode']} submit", self.submit_gsku, gp, gsku) or gsku
                    if gspec.with_lsku:
                        lsku = self.step(f"LSKU of {gsku['canonicalCode']}", self.ensure_lsku, gsku)
                        if lsku is not None:
                            self.step(f"GTIN of LSKU {lsku['canonicalCode']}", self.ensure_gtin, "Lsku", lsku)
                            self.step(f"LSKU {lsku['canonicalCode']} submit", self.submit_lsku, lsku)
        item = self.step(f"Item '{spec.item_name}'", self.ensure_item, spec)
        if item is not None:
            if item["lifecycleStatus"] != 5:
                self.step(f"GTIN of Item {item['canonicalCode']}", self.ensure_gtin, "Item", item)
            self.step(f"Item {item['canonicalCode']} submit", self.submit_item, item)

    def step(self, what: str, fn, *args):
        try:
            return fn(*args)
        except ApiError as error:
            self.r.add("FAILED", what, f"{error.status} {error.code}")
            return None


# ── dry run ───────────────────────────────────────────────────────────────────────────────────────────────────────
def print_dry_run(plan: list[GpSpec], args, tenant: str) -> None:
    b, l = args.base_url.rstrip("/"), args.ledger_base_url.rstrip("/")
    print(f"DRY RUN — nothing is sent. Gateway {b} · ledger (MDM service) {l} · tenant {tenant or '<MDM_TENANT_ID>'}")
    print(f"GS1 test prefix {args.gs1_prefix} — GTIN-13 = prefix + item reference + check digit; "
          f"first candidate {make_gtin13(args.gs1_prefix, 1)}")
    print(f"once:  GET {l}/api/gs1-company-prefixes ; POST {l}/api/gs1-company-prefixes (only if not active)")
    print(f"once:  GET {b}/api/gskus/create-options ; GET {b}/api/lskus/create-options ; GET {b}/api/mdm/items/options")
    print(f"once:  GET {l}/api/product-identifiers?search=0{args.gs1_prefix} (ledger rows under the prefix)")
    for gp in plan:
        print(f"\nGP '{gp.name}'")
        print(f"  GET  {b}/api/global-products?search=…  (skip when the name exists)")
        print(f"  POST {b}/api/global-products/code-reservations  then  POST {b}/api/global-products/drafts")
        for g in gp.gskus:
            print(f"  POST {b}/api/gskus/drafts  pack {g.pack_quantity} <uom>   (after GET /api/gskus?search=<GP code>)")
        print(f"  POST {b}/api/global-products/<id>/submit            -> PendingIdentityApproval (approver decides)")
        for g in gp.gskus:
            print(f"  POST {b}/api/gskus/<id>/submit  (GSKU {g.index}; only when the GP is IdentityApproved)")
            if g.with_lsku:
                print(f"  POST {b}/api/lskus/drafts <market>  (only when GSKU {g.index} is IdentityApproved)")
                print(f"  POST {l}/api/product-identifiers  level Lsku, origin Own")
                print(f"  POST {b}/api/lskus/<id>/submit")
        print(f"Item '{gp.item_name}' ({ITEM_MATERIAL_TYPE})")
        print(f"  GET  {b}/api/mdm/items?q=…  then  POST {b}/api/mdm/items")
        print(f"  POST {l}/api/product-identifiers  level Item, origin Own")
        print(f"  POST {b}/api/mdm/items/<id>/submit                  -> PendingActivation (approver decides)")
    total_gsku = sum(len(g.gskus) for g in plan)
    total_lsku = sum(1 for g in plan for s in g.gskus if s.with_lsku)
    print(f"\nplanned: {len(plan)} GP · {total_gsku} GSKU · {total_lsku} LSKU · {len(plan)} Item · "
          f"{total_lsku + len(plan)} GTIN")


# ── entry ─────────────────────────────────────────────────────────────────────────────────────────────────────────
def parse_args(argv: list[str]):
    p = argparse.ArgumentParser(description="LOCAL/DEV MDM product-set loader (HTTP API only).")
    p.add_argument("--dry-run", action="store_true", help="print the planned calls; send nothing")
    p.add_argument("--count", type=int, default=DEFAULT_COUNT, help=f"number of GPs (1..{MAX_COUNT})")
    p.add_argument("--name-prefix", default=DEFAULT_NAME_PREFIX)
    p.add_argument("--tenant-id", default=os.environ.get("MDM_TENANT_ID"))
    p.add_argument("--base-url", default=os.environ.get("MDM_BASE_URL", DEFAULT_BASE_URL))
    p.add_argument("--ledger-base-url", default=os.environ.get("MDM_LEDGER_BASE_URL", DEFAULT_LEDGER_BASE_URL))
    p.add_argument("--gs1-prefix", default=os.environ.get("MDM_GS1_TEST_PREFIX", DEFAULT_GS1_PREFIX))
    p.add_argument("--pack-uom")
    p.add_argument("--market")
    p.add_argument("--item-uom")
    p.add_argument("--allow-non-local", action="store_true", help="allow a host other than localhost")
    return p.parse_args(argv)


def main(argv: list[str] | None = None, environ: dict | None = None) -> int:
    env = os.environ if environ is None else environ
    args = parse_args(sys.argv[1:] if argv is None else argv)
    try:
        plan = build_plan(args.count, args.name_prefix)
    except ValueError as error:
        print(f"usage: {error}", file=sys.stderr)
        return EXIT_USAGE
    if (why := validate_test_prefix(args.gs1_prefix)) is not None:
        print(f"usage: {why}", file=sys.stderr)
        return EXIT_USAGE
    tenant = (args.tenant_id or "").strip()
    if tenant:
        try:
            tenant = str(uuid.UUID(tenant))
        except ValueError:
            print("usage: MDM_TENANT_ID / --tenant-id must be a GUID", file=sys.stderr)
            return EXIT_USAGE
    for url in (args.base_url, args.ledger_base_url):
        if urllib.parse.urlsplit(url).scheme not in ("http", "https"):
            print("usage: base URLs must be http(s)", file=sys.stderr)
            return EXIT_USAGE
        if not is_local_url(url) and not args.allow_non_local:
            print("usage: refusing a non-local host without --allow-non-local (this is a LOCAL/DEV loader)",
                  file=sys.stderr)
            return EXIT_USAGE
    if args.dry_run:
        print_dry_run(plan, args, tenant)
        return EXIT_OK
    if not tenant:
        print("usage: MDM_TENANT_ID (or --tenant-id) is required", file=sys.stderr)
        return EXIT_USAGE
    token = env.get("MDM_TOKEN")
    email, password = env.get("MDM_LOGIN_EMAIL"), env.get("MDM_LOGIN_PASSWORD")
    if not token and not (email and password):
        print("usage: set MDM_TOKEN, or MDM_LOGIN_EMAIL and MDM_LOGIN_PASSWORD", file=sys.stderr)
        return EXIT_USAGE

    api = Api(args.base_url, args.ledger_base_url, tenant, token)
    report = Report()
    if not token:
        try:
            api.login(email, password)
        except ApiError as error:
            print(f"login failed: {error.status} {error.code}", file=sys.stderr)
            return EXIT_USAGE
    loader = Loader(api, args, report)
    for spec in plan:
        loader.run_gp(spec)
    counts = {}
    for line in report.lines:
        verb = line.split()[0]
        counts[verb] = counts.get(verb, 0) + 1
    print("\nsummary: " + " · ".join(f"{k} {v}" for k, v in sorted(counts.items())))
    return EXIT_FAILED if report.failed else EXIT_OK


if __name__ == "__main__":
    sys.exit(main())
