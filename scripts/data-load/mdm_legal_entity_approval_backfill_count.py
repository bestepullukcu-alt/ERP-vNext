#!/usr/bin/env python3
"""MDM-0220-DL1 — legacy approval backfill count (MOD-0220 §22.3.1 E). READ-ONLY: it never writes to the database.

What it counts, per tenant (non-deleted Legal Entity rows only): toplam; APPROVED / DRAFT / SUBMITTED / REJECTED /
TANIMSIZ (element present, by value 3 / 1 / 2 / 4 / anything else); aktarilacak_bos_alan (element absent) and
aktarilacak_acik_draft (element 1) — eligible rows (§22.3.1 B.3) in a tenant WITHOUT a completion marker: what the
start-up backfill will write; kalan_draft — the same rows in a tenant WITH a marker (only an old copy or a restored
backup makes them; they read DRAFT and are not transferred); dokunulmayan — element 2, 4 or an undefined number (left as
they are), listed by short code, legal name, operational status and value; aktarilan_makbuz — the tenant's durable
receipts (the number of transfers). Then a TOPLAM row and bos_kiracili (eligible rows whose TenantId is missing, null or
the empty Guid).

Connection: the MDM database the service uses, only through the environment — MONGO_URI and MDM_DB, both required, no
default, never on the command line. The connection string, host, user and password are never printed or written; on a
connection or query error only the exception's type name is printed.

    MONGO_URI=... MDM_DB=... python3 scripts/data-load/mdm_legal_entity_approval_backfill_count.py --dry-run --env test --out <path>.json

Exactly one mode: --dry-run (before release) or --verify (after release: every aktarilacak_* and kalan_draft must be 0).
--env <label> (required, printed in the header), --out <path> (required JSON file, must not exist; a LOCAL file kept with
the environment's release record, never committed — it holds company data), optional --tenant <guid>.

Exit codes: 0 counted · 2 connection or query error · 3 --verify and something is left to transfer (aktarilacak_* > 0
or kalan_draft > 0) · 4 bos_kiracili > 0 · 5 usage or environment error.
"""

from __future__ import annotations

import argparse
import datetime
import json
import os
import sys
import uuid

LEGAL_ENTITIES = "mdm_legal_entities"
MARKERS = "mdm_maintenance_markers"
RECEIPTS = "mdm_legal_entity_approval_backfill_receipts"
MARKER_KEY = "mdm-0220-dl1-legacy-approval-backfill"
EMPTY_TENANT = uuid.UUID(int=0)
APPROVAL_NAMES = {1: "DRAFT", 2: "SUBMITTED", 3: "APPROVED", 4: "REJECTED"}
OPERATIONAL_NAMES = {1: "DRAFT", 2: "INREVIEW", 3: "APPROVED", 4: "ACTIVE", 5: "SUSPENDED", 6: "ARCHIVED"}
# The only projection the script reads company data with (no internal id, no personal data).
LIST_PROJECTION = {"Code": 1, "LegalName": 1, "OperationalStatus": 1, "_id": 0}
COLUMNS = ("toplam", "APPROVED", "DRAFT", "SUBMITTED", "REJECTED", "TANIMSIZ", "aktarilacak_bos_alan",
           "aktarilacak_acik_draft", "kalan_draft", "dokunulmayan", "aktarilan_makbuz")
EXIT_COUNTED = 0
EXIT_STORE_ERROR = 2
EXIT_LEFT_TO_TRANSFER = 3
EXIT_TENANTLESS = 4
EXIT_USAGE = 5


# ── filters (pack §22.3.1 B.3 and E) ──────────────────────────────────────────────────────────────────────────────
def eligible_filter() -> dict:
    """B.3: not deleted AND (ApprovalStatus element absent OR 1 Draft) — the runner's and the store's rule."""
    return {"IsDeleted": False, "$or": [{"ApprovalStatus": {"$exists": False}}, {"ApprovalStatus": 1}]}


def tenant_rows(tenant) -> dict:
    return {"IsDeleted": False, "TenantId": tenant}


def absent_rows(tenant) -> dict:
    return {**tenant_rows(tenant), "ApprovalStatus": {"$exists": False}}


def value_rows(tenant, value) -> dict:
    return {**tenant_rows(tenant), "ApprovalStatus": value}


def undefined_rows(tenant) -> dict:
    return {**tenant_rows(tenant), "ApprovalStatus": {"$exists": True, "$nin": [1, 2, 3, 4]}}


def untouched_rows(tenant) -> dict:
    return {**tenant_rows(tenant), "ApprovalStatus": {"$exists": True, "$nin": [1, 3]}}


def tenantless_eligible() -> dict:
    return {"$and": [eligible_filter(),
                     {"$or": [{"TenantId": {"$exists": False}}, {"TenantId": None}, {"TenantId": EMPTY_TENANT}]}]}


def marker_id(tenant) -> str:
    return f"{MARKER_KEY}:{tenant}"


# ── counting ────────────────────────────────────────────────────────────────────────────────────────────────────
def listed(entities, tenant, value, label) -> list:
    return [{"kod": item.get("Code"), "yasal_ad": item.get("LegalName"),
             "operasyonel_durum": OPERATIONAL_NAMES.get(item.get("OperationalStatus"), str(item.get("OperationalStatus"))),
             "deger": label}
            for item in entities.find(value_rows(tenant, value), projection=LIST_PROJECTION)]


def tenant_count(entities, markers, receipts, tenant) -> dict:
    marked = markers.count_documents({"_id": marker_id(tenant)}) > 0
    absent = entities.count_documents(absent_rows(tenant))
    draft = entities.count_documents(value_rows(tenant, 1))
    untouched = listed(entities, tenant, 2, "SUBMITTED") + listed(entities, tenant, 4, "REJECTED")
    for value in sorted(entities.distinct("ApprovalStatus", undefined_rows(tenant)), key=str):
        untouched += listed(entities, tenant, value, f"TANIMSIZ({value})")
    return {
        "kiraci": str(tenant),
        "isaret_var": marked,
        "toplam": entities.count_documents(tenant_rows(tenant)),
        "APPROVED": entities.count_documents(value_rows(tenant, 3)),
        "DRAFT": draft,
        "SUBMITTED": entities.count_documents(value_rows(tenant, 2)),
        "REJECTED": entities.count_documents(value_rows(tenant, 4)),
        "TANIMSIZ": entities.count_documents(undefined_rows(tenant)),
        "aktarilacak_bos_alan": 0 if marked else absent,
        "aktarilacak_acik_draft": 0 if marked else draft,
        "kalan_draft": absent + draft if marked else 0,
        "dokunulmayan": entities.count_documents(untouched_rows(tenant)),
        "aktarilan_makbuz": receipts.count_documents({"TenantId": tenant}),
        "dokunulmayan_liste": untouched,
    }


def count(db, tenant) -> dict:
    entities = db[LEGAL_ENTITIES]
    markers = db[MARKERS]
    receipts = db[RECEIPTS]
    if tenant is None:
        tenants = [value for value in entities.distinct("TenantId", {"IsDeleted": False})
                   if value is not None and value != EMPTY_TENANT]
    else:
        tenants = [tenant]
    rows = [tenant_count(entities, markers, receipts, value) for value in sorted(tenants, key=str)]
    totals = {column: sum(row[column] for row in rows) for column in COLUMNS}
    return {"kiracilar": rows, "TOPLAM": totals, "bos_kiracili": entities.count_documents(tenantless_eligible())}


# ── output ──────────────────────────────────────────────────────────────────────────────────────────────────────
def show(report: dict) -> None:
    header = report["baslik"]
    print("MDM-0220-DL1 · şirket onay durumu sayımı (salt okunur)")
    print(f"ortam: {header['ortam']} · veritabanı: {header['veritabani']} · zaman (UTC): {header['zaman_utc']} · "
          f"kip: {header['kip']}")
    print("kiraci " + " ".join(COLUMNS) + " isaret")
    for row in report["kiracilar"]:
        print(row["kiraci"] + " " + " ".join(str(row[column]) for column in COLUMNS) + " "
              + ("var" if row["isaret_var"] else "yok"))
    print("TOPLAM " + " ".join(str(report["TOPLAM"][column]) for column in COLUMNS) + " -")
    print(f"bos_kiracili: {report['bos_kiracili']}")
    for row in report["kiracilar"]:
        for item in row["dokunulmayan_liste"]:
            print(f"dokunulmayan · {row['kiraci']} · {item['kod']} · {item['yasal_ad']} · "
                  f"{item['operasyonel_durum']} · {item['deger']}")
    print(f"sonuç: çıkış {report['cikis']}")


class Parser(argparse.ArgumentParser):
    def error(self, message):
        self.print_usage(sys.stderr)
        print(f"kullanım hatası: {message}", file=sys.stderr)
        sys.exit(EXIT_USAGE)


def main(argv=None) -> int:
    parser = Parser(prog="mdm_legal_entity_approval_backfill_count.py",
                    description="MDM-0220-DL1 legacy approval backfill count (read-only; MOD-0220 §22.3.1 E)")
    mode = parser.add_mutually_exclusive_group(required=True)
    mode.add_argument("--dry-run", action="store_true", help="before release: what the start-up backfill will do")
    mode.add_argument("--verify", action="store_true", help="after release: nothing may be left to transfer")
    parser.add_argument("--env", required=True, help="environment label printed in the header")
    parser.add_argument("--out", required=True, help="JSON file to write (must not exist; local, never committed)")
    parser.add_argument("--tenant", help="count only this tenant (a GUID)")
    args = parser.parse_args(argv)

    uri = os.environ.get("MONGO_URI")
    database_name = os.environ.get("MDM_DB")
    if not uri or not database_name:
        print("kullanım hatası: MONGO_URI ve MDM_DB ortam değişkenleri gerekli", file=sys.stderr)
        return EXIT_USAGE
    try:
        tenant = uuid.UUID(args.tenant) if args.tenant else None
    except ValueError:
        print("kullanım hatası: --tenant bir GUID olmalı", file=sys.stderr)
        return EXIT_USAGE
    if os.path.exists(args.out):
        print("kullanım hatası: --out dosyası zaten var", file=sys.stderr)
        return EXIT_USAGE
    try:
        import pymongo
    except ImportError:
        print("ortam hatası: pymongo yok", file=sys.stderr)
        return EXIT_USAGE

    try:
        client = pymongo.MongoClient(uri, uuidRepresentation="standard")
        report = count(client[database_name], tenant)
    except Exception as exc:  # noqa: BLE001 — any connection or query error: the type name only, never its text
        print(f"HATA: bağlantı ya da sorgu hatası ({type(exc).__name__})", file=sys.stderr)
        return EXIT_STORE_ERROR

    report = {"baslik": {"ortam": args.env, "veritabani": database_name,
                         "zaman_utc": datetime.datetime.now(datetime.timezone.utc).isoformat(timespec="seconds"),
                         "kip": "verify" if args.verify else "dry-run"},
              **report}
    left = any(row["aktarilacak_bos_alan"] or row["aktarilacak_acik_draft"] or row["kalan_draft"]
               for row in report["kiracilar"])
    if report["bos_kiracili"] > 0:
        code = EXIT_TENANTLESS
    elif args.verify and left:
        code = EXIT_LEFT_TO_TRANSFER
    else:
        code = EXIT_COUNTED
    report["cikis"] = code
    show(report)
    with open(args.out, "x", encoding="utf-8") as handle:
        json.dump(report, handle, ensure_ascii=False, indent=1, default=str)
        handle.write("\n")
    return code


if __name__ == "__main__":
    sys.exit(main())
