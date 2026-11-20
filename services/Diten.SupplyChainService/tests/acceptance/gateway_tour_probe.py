#!/usr/bin/env python3
"""Maintained runtime probe: a MOD-0183 shipment lifecycle THROUGH THE GATEWAY with a real login (CR-5).

History: written 2026-10-22 for lane stacks (ports 6100-6199, own mongod). Owner decision (Beste, 2026-11-20): the probe runs on
the NORMAL FLEET ports instead, against the data that is already there:
  * no password reset — the old "lane fixture" step that overwrote two users' PasswordHash is gone; an existing user logs in
    with their own password (USER_PASSWORD from the environment, else typed at a hidden prompt — never in code, files or the
    command line, never printed);
  * no legal entity is created — an existing one is used (LEGAL_ENTITY_ID, default GMG);
  * no role is created or assigned — when the user's token lacks a key the probe STOPS and names the missing keys;
  * no administrator account is needed.
What the probe still WRITES on the fleet (owner decision): one shipment through the Gateway ("Gateway Tour", source document
SO-GT-<tag>), its transitions Planned -> Dispatched -> InTransit, one refused transition, and one proof of delivery. MongoDB is
only READ (central audit outbox, Platform audit_events).

Modes:
  default (fleet): AUTH_URL http://localhost:5056, GW_URL http://localhost:5000, MongoDB mongodb://localhost:27017,
                   SC_DB diten_supplychain_dev, PLATFORM_DB diten_personalization_dev
                   (services/Diten.Platform/src/Diten.Platform.API/appsettings.Development.json:10).
  --lane:          every value from the environment; the operational MongoDB band 27017-27021 is refused (lane stacks only).

Flow (first failure stops; nothing is retried):
  1. the user logs in (real login) and the token holds the five keys
  2. the user creates a shipment through the Gateway -> 201; the lifecycle root is the correlation id the Gateway answered with
  3. Planned -> Dispatched -> InTransit through the Gateway, each with the root -> 200
  4. a transition with a foreign correlation id -> 400, state unchanged
  5. proof of delivery through the Gateway -> 201; GET shows Delivered with the POD
  6. central audit (E-2): five outbox rows for the shipment, all Delivered, and five Platform audit_events with that EntityId

Environment: USER_EMAIL (required), USER_PASSWORD (optional, else prompt), LEGAL_ENTITY_ID, TENANT, AUTH_URL, GW_URL,
SC_MONGO_URI, SC_DB, PLATFORM_MONGO_URI, PLATFORM_DB, EVIDENCE_DIR (default: the current directory). MongoDB is read with
pymongo when it is importable, else with mongosh.
"""
import base64
import getpass
import json
import os
import subprocess
import sys
import time
import urllib.error
import urllib.request
import uuid
from datetime import datetime, timedelta, timezone

LANE = "--lane" in sys.argv[1:]
FLEET_DEFAULTS = {
    "AUTH_URL": "http://localhost:5056",
    "GW_URL": "http://localhost:5000",
    "TENANT": "97c59330-dbc4-4665-b29c-0c26dbb5cc93",
    "LEGAL_ENTITY_ID": "1754b820-8e6d-4c38-b565-29b2acc03f41",
    "SC_MONGO_URI": "mongodb://localhost:27017",
    "SC_DB": "diten_supplychain_dev",
    "PLATFORM_MONGO_URI": "mongodb://localhost:27017",
    "PLATFORM_DB": "diten_personalization_dev",
    "EVIDENCE_DIR": os.getcwd(),
}
NAMES = ("AUTH_URL", "GW_URL", "TENANT", "LEGAL_ENTITY_ID", "SC_MONGO_URI", "SC_DB", "PLATFORM_MONGO_URI", "PLATFORM_DB",
         "USER_EMAIL", "EVIDENCE_DIR")
ENV = {k: os.environ.get(k) or ("" if LANE else FLEET_DEFAULTS.get(k, "")) for k in NAMES}
# Fleet stock and customer of the shipment line (Beste 2026-11-20): dispatch issues real stock (3.4.0 needs skuLevel + fromLocationId,
# else 422 SHIPMENT_LINE_STOCK_INCOMPLETE), and the CRM customerRef (3.5.0) gives MOD-0177-FU01 a customer with a CRM identity.
# GMG D01 · lot AMX-2604 on A-01-01-01 · CRM account "5M MİGROS ALIŞVERİŞ MAĞAZASI" (PH-192739). Optional in --lane.
STOCK_DEFAULTS = {
    "WAREHOUSE_ID": "7ee4d561-7ab9-40ee-9d6c-22ee9648702b",
    "LOT_ID": "da7bfb2a-66c4-4c2b-b5ce-9660ab28f56d",
    "FROM_LOCATION_ID": "859b9c62-f27f-43ce-89ab-be7cb68bf10d",
    "CUSTOMER_REF": "ec1106de-0d00-4c74-a7d6-9a828dbfd659",
    "QUANTITY": "1.000",
}
STOCK = {k: os.environ.get(k) or ("" if LANE else v) for k, v in STOCK_DEFAULTS.items()}
FEFO_BYPASS_REASON = os.environ.get("FEFO_BYPASS_REASON", "")
missing = [k for k, v in ENV.items() if not v]
if missing:
    sys.exit("missing environment: " + ", ".join(missing))
if LANE:
    for uri in (ENV["SC_MONGO_URI"], ENV["PLATFORM_MONGO_URI"]):
        if any(f":{p}" in uri for p in range(27017, 27022)):
            sys.exit("--lane refuses the operational MongoDB band 27017-27021")

PASSWORD = os.environ.get("USER_PASSWORD") or getpass.getpass(f"Password for {ENV['USER_EMAIL']}: ")
SECRETS = {PASSWORD}
EVIDENCE = []
KEYS = ["supplychain.shipments.read", "supplychain.shipments.create", "supplychain.shipments.dispatch",
        "supplychain.shipments.pod.capture", "mdm.legal-entities.read"]


class Stop(Exception):
    pass


def redact(text):
    text = str(text)
    for s in SECRETS:
        if s:
            text = text.replace(s, "<redacted>")
    return text


def record(step, ok, **facts):
    entry = {"step": step, "ok": ok, **{k: redact(v) for k, v in facts.items()}}
    EVIDENCE.append(entry)
    print(("PASS " if ok else "FAIL ") + step + ("  " + json.dumps({k: entry[k] for k in facts}) if facts else ""))
    if not ok:
        raise Stop(step)


def http(method, url, token=None, body=None, headers=None):
    req = urllib.request.Request(url, data=None if body is None else json.dumps(body).encode(), method=method)
    req.add_header("Accept", "application/json")
    if body is not None:
        req.add_header("Content-Type", "application/json")
    req.add_header("X-Tenant-Id", ENV["TENANT"])
    if token:
        SECRETS.add(token)
        req.add_header("Authorization", "Bearer " + token)
    for k, v in (headers or {}).items():
        req.add_header(k, v)
    try:
        with urllib.request.urlopen(req, timeout=30) as r:
            raw, status, hdrs = r.read(), r.status, {k.lower(): v for k, v in r.headers.items()}
    except urllib.error.HTTPError as e:
        raw, status, hdrs = e.read(), e.code, {k.lower(): v for k, v in e.headers.items()}
    try:
        parsed = json.loads(raw) if raw else None
    except ValueError:
        parsed = None
    return status, parsed, hdrs


def data(node):
    return node.get("data", node) if isinstance(node, dict) else node


def mongo_find(uri, db, collection, flt):
    """Read-only: the documents of one collection matching a filter, as plain dicts."""
    try:
        import pymongo  # noqa: WPS433 — optional dependency
    except ImportError:
        pymongo = None
    if pymongo is not None:
        # Platform stores Guids as BSON binary subtype 4 (STANDARD): decode them as uuid.UUID so str() is the "D" form the checks
        # compare with (without it they come back as raw bytes and no shipment id ever matches — CT live tour 2026-11-20, L-4).
        client = pymongo.MongoClient(uri, serverSelectionTimeoutMS=10000, uuidRepresentation="standard")
        try:
            return [{k: (str(v) if not isinstance(v, (str, int, float, bool, type(None))) else v) for k, v in d.items()}
                    for d in client[db][collection].find(flt)]
        finally:
            client.close()
    script = (f"db = db.getSiblingDB({json.dumps(db)}); print(JSON.stringify(db.getCollection({json.dumps(collection)})"
              f".find({json.dumps(flt)}).toArray().map(d => {{ const o = {{}}; for (const k in d) o[k] = String(d[k]); return o; }})))")
    out = subprocess.run(["mongosh", "--quiet", uri, "--eval", script], capture_output=True, text=True, timeout=60)
    if out.returncode != 0:
        raise Stop("mongosh: " + redact(out.stderr.strip()[:300]))
    return json.loads(out.stdout.strip() or "[]")


def token_permissions(token):
    try:
        payload = token.split(".")[1]
        claims = json.loads(base64.urlsafe_b64decode(payload + "=" * (-len(payload) % 4)))
    except (IndexError, ValueError):
        return set()
    perms = claims.get("permission", [])
    return set([perms] if isinstance(perms, str) else perms)


def iso(moment):
    return moment.astimezone(timezone.utc).strftime("%Y-%m-%dT%H:%M:%SZ")


def main():
    status, body, _ = http("POST", ENV["AUTH_URL"] + "/api/tenant-auth/login",
                           body={"email": ENV["USER_EMAIL"], "password": PASSWORD, "rememberMe": False})
    token = data(body).get("accessToken") if isinstance(data(body), dict) else None
    record(f"login {ENV['USER_EMAIL']}", status == 200 and bool(token), status=status)
    SECRETS.add(token)
    lacking = [k for k in KEYS if k not in token_permissions(token)]
    record("the token holds the five keys" + (f" — give {ENV['USER_EMAIL']} these keys: {', '.join(lacking)}" if lacking else ""),
           not lacking, missing=lacking)

    le = ENV["LEGAL_ENTITY_ID"]
    tag = uuid.uuid4().hex[:6]

    def gw(method, path, body=None, correlation=None, key=None):
        headers = {"X-Legal-Entity-Id": le, "X-Correlation-Id": correlation or str(uuid.uuid4())}
        if key:
            headers["Idempotency-Key"] = key
        return http(method, ENV["GW_URL"] + "/api/shipment-bundle" + path, token, body, headers)

    now = datetime.now(timezone.utc)
    shipment = {"sourceModule": "MOD-0141", "sourceType": "SALES_ORDER", "sourceDocumentId": "SO-GT-" + tag,
                "warehouseReferenceId": STOCK["WAREHOUSE_ID"] or "wh-01", "shipToReference": "Gateway Tour",
                "plannedShipAt": iso(now + timedelta(days=1)), "plannedDeliverAt": iso(now + timedelta(days=2)),
                "lines": [{"lineNumber": "1", "itemId": "b1f2c3d4-0000-0000-0000-000000000001",
                           "skuId": "c3d4e5f6-0000-0000-0000-000000000002", "quantity": STOCK["QUANTITY"] or "30.000",
                           "uomId": "EA"}]}
    line = shipment["lines"][0]
    if STOCK["FROM_LOCATION_ID"]:
        line.update({"skuLevel": "Lsku", "fromLocationId": STOCK["FROM_LOCATION_ID"]})
    if STOCK["LOT_ID"]:
        line["lotId"] = STOCK["LOT_ID"]
    if FEFO_BYPASS_REASON:
        line["fefoBypassReason"] = FEFO_BYPASS_REASON
    if STOCK["CUSTOMER_REF"]:
        shipment["customerRef"] = STOCK["CUSTOMER_REF"].lower()
    status, body, hdrs = gw("POST", "/shipments", shipment, key="gt-create-" + tag)
    shipment_id = (body or {}).get("shipmentId")
    root = hdrs.get("x-correlation-id")
    record("shipment created through the Gateway 201; root = the Gateway's correlation id",
           status == 201 and bool(shipment_id) and bool(root), status=status, shipmentId=shipment_id,
           code=((body or {}).get("error") or {}).get("code"))

    steps = [("Planned", now), ("Dispatched", now + timedelta(minutes=1)), ("InTransit", now + timedelta(minutes=2))]
    for target, at in steps:
        status, body, _ = gw("POST", f"/shipments/{shipment_id}/transition",
                             {"targetStatus": target, "occurredAt": iso(at)}, correlation=root, key=f"gt-{target}-{tag}")
        record(f"transition to {target} through the Gateway 200", status == 200, status=status,
               code=((body or {}).get("error") or {}).get("code"))

    status, body, _ = gw("POST", f"/shipments/{shipment_id}/transition",
                         {"targetStatus": "Delivered", "occurredAt": iso(now + timedelta(minutes=3))},
                         correlation=str(uuid.uuid4()), key="gt-foreign-" + tag)
    _, after, _ = gw("GET", f"/shipments/{shipment_id}", correlation=root)
    record("a foreign correlation id is refused 400 and the state stays InTransit",
           status == 400 and (after or {}).get("status") == "InTransit", status=status, state=(after or {}).get("status"))

    pod = {"recipientName": "Gateway Tour Receiver", "receivedAt": iso(now + timedelta(minutes=4)),
           "evidenceReferenceIds": ["doc-gt-" + tag]}
    status, body, _ = gw("POST", f"/shipments/{shipment_id}/pod", pod, correlation=root, key="gt-pod-" + tag)
    # SHIPMENT-BUNDLE captureProofOfDelivery answers 201 (a POD is created), not 200.
    record("proof of delivery through the Gateway 201", status == 201, status=status,
           code=((body or {}).get("error") or {}).get("code"))
    status, detail, _ = gw("GET", f"/shipments/{shipment_id}", correlation=root)
    record("GET shows Delivered with the POD", status == 200 and (detail or {}).get("status") == "Delivered"
           and bool((detail or {}).get("pod") or (detail or {}).get("proofOfDelivery")), status=status,
           state=(detail or {}).get("status"))

    rows = []
    for _ in range(30):
        rows = [r for r in mongo_find(ENV["SC_MONGO_URI"], ENV["SC_DB"], "central_audit_outbox",
                                      {"TenantId": ENV["TENANT"], "EntityType": "Shipment"})
                if shipment_id in str(r.get("EntityId"))]
        if len(rows) == 5 and all(r.get("Status") == "Delivered" for r in rows):
            break
        time.sleep(2)
    record("central audit outbox: five rows (create, 3 transitions, POD), all Delivered",
           len(rows) == 5 and all(r.get("Status") == "Delivered" for r in rows),
           rows={"n": len(rows), "s": [r.get("Status") for r in rows], "t": [r.get("RequestType") for r in rows]})
    events = [e.get("Operation") for e in mongo_find(ENV["PLATFORM_MONGO_URI"], ENV["PLATFORM_DB"], "audit_events",
                                                    {"SourceService": "Diten.SupplyChainService", "EntityType": "Shipment"})
              if shipment_id in str(e.get("EntityId"))]
    record("Platform audit_events: five events for the shipment", len(events) == 5, operations=events)


if __name__ == "__main__":
    started = time.time()
    result = "PASS"
    try:
        main()
    except Stop as stop:
        result = "FAIL at: " + str(stop)
    except Exception as e:  # an unexpected error is a failure too, never a pass
        result = "ERROR: " + redact(type(e).__name__ + ": " + str(e))[:300]
    out = {"result": result, "seconds": round(time.time() - started, 1), "mode": "lane" if LANE else "fleet",
           "tenant": ENV["TENANT"], "steps": EVIDENCE}
    with open(os.path.join(ENV["EVIDENCE_DIR"], "gateway-tour.json"), "w", encoding="utf-8") as f:
        json.dump(out, f, indent=2)
    print(result)
    sys.exit(0 if result == "PASS" else 1)
