---
status: draft
kind: contract-change-proposal
contract: SHIPMENT-BUNDLE (docs/analysis/contracts/shipment-bundle.openapi.yaml)
from_version: 3.6.0
to_version: 3.7.0 (additive, plus one narrowed type, MOD-0183 25.3.1 item 3; takes effect with the MOD-0183 DL-5 code)
measured_at: origin/main a728bdab6 (contract file 3.6.0 as published by MOD-0186 DL-6; SHA-256 6024d3f0…d7bb, LF, equal to the DocsPathGuard pin)
revised: 2026-12-09 — CCC-110 (ENGEL-1 of the independent review) and the review's three low items (§8)
---

STATUS: DRAFT — a proposal, not an approval. The frozen contract file is **not changed** here. The change is applied
exactly as `SHIPMENT-BUNDLE-3.7.0-intake.patch` in this folder by the MOD-0183 DL-5 change, under the "§25 DL-5 exception" of
MOD-0183's Repo Scope (pack r13 `dc12f8fe`, line 168; unchanged in r14). Contract single writer: MVP-6 CT.

# SHIPMENT-BUNDLE 3.7.0 — Warehouse intake, outbound number, `CustomerRef` type (proposal)

Sources (pack = `execution/domains/supply-chain-execution/module-packs/MOD-0183-shipment-tracking-pod.md`; line numbers are r13's,
SHA-256 `dc12f8fe…9d1`. r14, SHA-256 `6bbf81bd…4e5c` (LF), keeps every line up to `:1427` and adds one line after it (IR-22) and §29):

- Pack 25.3.1 (`:1292-1318`), the three items (`:1313`, `:1314`, `:1315`) and "Not in 3.7.0" (`:1317`); §13.1 table and
  "Two keys" (`:472-510`); 25.1 `outboundNumber` and `readyAt` rows (`:1205`, `:1206`); 25.3 (`:1244-1290`, operation `:1258`,
  permissions `:1253`, one shipment per outbound `:1265`); R11-8 (`:1540`); 25.7 gate (`:1397`); IR-5, IR-17, IR-20 (`:1411`,
  `:1423`, `:1426`); 25.9 (`:1446`, `:1448`); §27 r12 (`:1646-1676`); §5 "§25 DL-5 exception" (`:168`). r14: item 3 and IR-22
  (`:1428`), §29.
- Decisions: R10-5, R10-7, R10-9 (Natig 2026-11-11 / 2026-11-12) in
  `docs/records/decisions/2026-11/mod0183-r10-owner-decisions-2026-11-11.md` (they say "3.6.0"; renumbered by r12);
  version assignment `docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md` (3.6.0 = MOD-0186,
  3.7.0 = MOD-0183 intake, cut from 3.6.0); order `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-04-03.md` TT-5
  (3.6.0 → 3.7.0 → 3.8.0 → 3.9.0); **CCC-110** (Beste 2026-12-09, option a) in
  `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` (the row is on the CT chain, commit `0b3f336f9`; on
  `origin/main` `a728bdab6` the file does not carry it yet).
- Read-only source contract: `docs/analysis/contracts/wms-bundle.openapi.yaml` 1.1.0 `x-status: FROZEN` (`getOutboundShipment`
  `:167`; `OutboundShipment.outboundNumber` / `legalEntityId` `:1101-1102`; `readyAt` `:1099`; `listOutboundShipments` example of
  the outbound `9b2f6c1e…4b5c` `:130-140`; `OutboundLine` 1.1.0 members).

Items 1 and 2 are additive. Item 3 narrows `CustomerRef`; the service stops writing `customerRef: null` with the DL-5 code (CCC-110),
so 3.7.0 takes effect with that code and not before (§3). No path, parameter, schema member, status code or error code of 3.6.0 is
removed; `reservationId` is not in 3.7.0 (R10-2, pack `:1317`).

## 1. What changes

| # | Place | 3.6.0 | 3.7.0 | Pack |
|---|---|---|---|---|
| V | `info.version` | 3.6.0 | 3.7.0 | 25.3.1 |
| V | `info.x-changelog` | one line (3.6.0) | a second line for 3.7.0 appended; the 3.6.0 line unchanged | 25.3.1 (`:1307-1308`, "a 3.7.0 line in the `info.x-changelog` that 3.6.0 opens") |
| 1 | `paths` | — | new `POST /shipments/warehouse-intake/{outboundId}` `intakeWarehouseOutbound`, inserted after `/shipments/{shipmentId}/pod` (§2) | item 1 `:1313`; 25.3 `:1258` |
| 2 | `ShipmentSummary.properties` | — | `outboundNumber: { type: string, readOnly: true, description }`, after `customerRef`; inherited by `ShipmentDetail` and every list row; no command schema carries it; **absent, never `null`**, when there is none (the type has no `null`, so a body with `outboundNumber: null` is invalid, §5) | item 2 `:1314`; 25.1 `:1205`; IR-20, IR-22 |
| 3 | `components/schemas/CustomerRef` | `type: [string, 'null']`, pattern, description "Null or absent on records …" | `type: string`, `format: uuid`, the same pattern; description "Absent on records …" plus one 3.7.0 sentence (null left the type; the 3.6.0 service wrote `customerRef: null` on a shipment without a customer, the DL-5 code stops writing it and 3.7.0 takes effect with that code; an explicit `null` in a `createShipment` request is still read as absent) | item 3 `:1315` (r14); R10-9; CCC-110 |

Not changed (pack `:1317`): `reservationId`, every 3.6.0 Returns text, every other path, schema member, status and event
payload, `components/parameters/*` (also the `CorrelationId` description, see §2 and §8), `ReturnSummary.customerRef` (see Q-3).

**Rule for both members (CCC-110):** from DL-5 on, the service writes neither `customerRef` nor `outboundNumber` with a `null`
value in any response; an empty one is left out (pack r14 IR-22). The patch says so in the changelog line, in the `CustomerRef`
description and in the `outboundNumber` description and the operation description.

## 2. `intakeWarehouseOutbound`

Parameters: path `outboundId` (`type: string`, `format: uuid`, item 1), then `LegalEntityId`, `CorrelationId`,
`IdempotencyKey` (the `createShipment` components). No request body. The description states 25.3 / §13.1 / R11-8: user-triggered,
the Warehouse read with the caller's token, `supplychain.shipments.create` plus `warehouse.outbound-shipments.read`, only a
`ReadyToShip` outbound of the scope company, one shipment per outbound (also a Cancelled one), the two keys, receipts only for
201 / 200, every error retryable, the stored root (R11-8), `shipTo` neither stored nor returned. Revised 2026-12-09 (§8): it also
states that `plannedShipAt` is the outbound's `readyAt` (25.1 `:1206`; the first successful read time when `readyAt` is absent,
`WarehouseShipmentMapper.cs:44-45`), that `outboundNumber` is absent (never `null`) when the outbound sends none, what the response
`X-Correlation-Id` header carries and how this operation relates to the shared `CorrelationId` parameter text, and that the answer
has no `idempotentReplay` member.

| Status | Codes (examples in the patch) | §13.1 row(s) |
|---|---|---|
| 201 | `ShipmentDetail` — intake shipment (`MOD-0178` / `WAREHOUSE_OUTBOUND`, `outboundNumber`, pointer `shipToReference`, `plannedShipAt` = the outbound's `readyAt`, no `customerRef` member) | new shipment |
| 200 | `ShipmentDetail` — outbound already linked (same key replayed, or another key) | "Two keys"; Q-M6-10 |
| 400 | `$ref BadRequest` (`INVALID_REQUEST`) | `INVALID_UPSTREAM_CORRELATION` if reached; commit pass-through |
| 401 | `UNAUTHENTICATED` (existing code, block as `queryShipments`) | 25.3 status list (Q-2) |
| 403 | `FORBIDDEN` | no permission; Warehouse 401 / 403 |
| 404 | `SOURCE_NOT_FOUND` **new**, `SHIPMENT_NOT_FOUND` | Warehouse 404; `legalEntityId` ≠ scope; commit pass-through |
| 409 | `SOURCE_DRIFT` **new**, `SOURCE_NOT_READY` **new**, `IDEMPOTENCY_KEY_REUSED`, `CORRELATION_ROOT_MISMATCH` (declared, not reachable) | drift; not ReadyToShip; key reuse; `CONFLICTING_CORRELATION` / `CONFLICTING_PERSISTED_ROOT` if reached |
| 422 | `EMPTY_SOURCE_LINES`, `SHIPMENT_MAPPING_INCOMPATIBLE` (`details.field`, example `warehouseReferenceId`), `SOURCE_LEGAL_ENTITY_MISSING`, `SOURCE_LINE_WAREHOUSE_MISMATCH`, `SOURCE_STOCK_FIELDS_MISSING`, `SOURCE_STOCK_STATUS_UNSUPPORTED`, `SOURCE_ITEM_SKU_MISMATCH` (`details.lineNumber`; summary "Served from MOD-0183 DL-7") — all **new** | the r10 rows; 25.6 |
| 500 | `INTERNAL_ERROR` (existing code, block as `queryShipments`) | 25.3 status list (Q-2) |
| 502 | `DEPENDENCY_RESPONSE_INVALID` | `SCHEMA_INCOMPATIBLE`, `SOURCE_ID_MISMATCH` |
| 503 | `DEPENDENCY_UNAVAILABLE`, `PERSISTENCE_UNAVAILABLE` | other Warehouse status / timeout / unavailable; `COMMIT_FAILED` |

Every error response carries the `Error` schema and an `X-Correlation-Id` header, as the inline Shipments blocks of
`queryShipments` do. The ten new codes appear as `code:` occurrences, so `ContractErrorCodeParityTests` (rule
`\bcode:\s*([A-Z][A-Z0-9_]*)\b`) sees exactly these ten added and none removed; DL-5 adds them to `ContractErrorCodes` in the same
change (pack `:168`, §13.1).

## 3. Version kind — minor 3.7.0, in force with the DL-5 code

Items 1 and 2 add an operation and an optional read-only member. Item 3 removes `null` from the documented type of an optional
field. That is a narrowing, not an addition. **Corrected basis (CCC-110, 2026-12-09).** The earlier text of this proposal said
"the service never writes `null`" (pack r10…r13 `:1315`, citing `ShipmentModels.cs:20`, `ReturnModels.cs:9,17,20`). Measured on
`a728bdab6`: those `WhenWritingNull` sites are the `createShipment` request record and the Returns bodies; the shipment read
projection `ShipmentProjection.Summary`
(`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Shipments/ShipmentProjection.cs:7-22`,
serialized with `new(JsonSerializerDefaults.Web)` at `:49`, no ignore condition) writes `"customerRef": null` on `ShipmentSummary`,
`ShipmentDetail` (`Detail` at `:23-37` starts from `Summary`) and every list row of a shipment without a customer. A body the 3.6.0
service writes is therefore invalid under the 3.7.0 type.

Decision (option a): the narrowing is kept, and **the DL-5 code stops writing it** — an empty `customerRef` and an empty
`outboundNumber` are left out of every response body (pack r14 IR-22, with SB-22 changed as a numbered test change and one
sabotage). 3.7.0 enters into force with the DL-5 code, in the same change that applies the patch (pack `:168`); it is never
applied to `main` without that code. It stays minor because: after DL-5 no response body carries `null` in these members, and
every consumer measured in §4 already reads an absent member as "no customer"; and the service keeps reading an explicit `null` in
a create request as absent, so a 3.5.0 client keeps working. The patch's changelog line says "additive, plus one narrowed type"
instead of "additive only", and states that 3.7.0 takes effect with the DL-5 code.

## 4. Consumers and producers (measured on origin/main a728bdab6)

| Consumer / producer | Uses | Effect of 3.7.0 |
|---|---|---|
| **`ShipmentProjection.cs:7-22,49`** (producer: `Summary`, `Detail` `:23-37`, list rows) | writes `customerRef` as given, `null` included | **changes in DL-5:** an empty `customerRef` (and the new `outboundNumber`) is not written (IR-22); a value is written as today. In DL-5's Repo Scope (`src/**/Features/Shipments/**`, pack §5) |
| **SB-22** `ShipmentBundle350Tests.cs:123-135` (`A340ClientWithoutCustomerRef_StillCreates_AndReplaysWithItsOldFingerprint`) | creates without `customerRef`, reads the detail, `:130` `Assert.Null(detail.Body["customerRef"])`, `:131` validates the body against the contract file | **numbered test change in DL-5** (pack r14 IR-22): `:130` becomes an absent-member assertion (the indexer returns `null` for an absent member and a JSON `null` alike, so `:130` does not tell them apart today); `:131` validates against 3.7.0, where a `null` is refused (§5); `:132`, `:134` unchanged. Sabotage: writing `null` again makes it red. In DL-5's Repo Scope (`tests/**/Shipments/**`) |
| `ContractErrorCodeParityTests.cs:12-18`, `ContractErrorCodes.cs` | every `code:` in the YAML | +10 codes; DL-5 adds the constants in the same change |
| `ShipmentBundleContract.cs`, `ShipmentBundleContractExampleTests.cs:19` (walks every path's examples) | the YAML | 22 new response examples; all validate (§5) |
| `ReturnReferenceReader.cs:18-19` (`Property` checks a member only when present), `:23-30` (line allow-list), `:58` (top-level duplicate check only), `:70-72` (`customerRef` null or string; absent → no customer) | `getShipment` | `outboundNumber` is top-level, not a line member: accepted; an absent `customerRef` was already accepted; no change |
| Inventory `ShipmentBundleHttpReader.cs:103` | `getShipment` (`status`, `actualDeliverAt`, `shipToReference`, `customerRef`) | none: absent and `null` both give "no account" |
| `ClaimReferenceReader.cs`, `LoadReferenceReader.cs` | `getShipment` named fields | none (no top-level allow-list, per the 3.5.0 proposal §6) |
| Web `SupplyChainShipmentsController.cs:534` (and `SupplyChainReturnsController.cs:471-473`) | `customerRef` as string or nothing | none: a missing member is read like `null` ("old record" / intake state). Web test stubs that send `"customerRef":null` (`SupplyChainShipmentsListTests.cs:25`, `SupplyChainReturnsControllerTests.cs:497`) test that tolerance and stay valid |
| MOD-0183 Web adapters (Shipments list, details, create) | Shipments | DL-5 adds the intake action, picker and `outboundNumber` display (25.3, IR-16, IR-19, IR-20) |
| Gateway `ocelot.json` | — | new explicit route `POST /api/shipment-bundle/shipments/warehouse-intake/{outboundId}` by the integration-agent lane before the DL-5 merge (25.7, IR-18) |

No SupplyChain source or Web file names `outboundNumber` today for Shipments (the hits are WMS outbound screens and Inventory's
own outbound models). Not measured: the full SupplyChain, Inventory and Web suites against 3.7.0 (DL-5's job).

## 5. Check

Re-run 2026-12-09 on `origin/main` `a728bdab6` (contract file still `6024d3f0…d7bb`), outside the worktree's contract file (scratch
git repository holding a copy of 3.6.0), `PYTHONUTF8=1`:

- The patch was rebuilt: the 3.6.0 copy with the reviewed patch applied, then the §8 / CCC-110 edits, then `git diff` with the
  `index` line and the hunk function context removed (the same normalization reproduces the earlier patch `5fed1a4c…87dc` byte for
  byte). `git apply --check -v` and `git apply` (`core.autocrlf=false`) on 3.6.0: pass; the result equals the edited 3.7.0 byte for
  byte; reverse check: pass. `git apply --check` and `git apply --check --cached` in the worktree: pass (nothing written).
- Patched YAML (LF, 4765 lines) SHA-256: `26ce3d3b24cf69a5ceab65a15acb601b4bc8b2da55a6b139819db7b1bbbfb406`. Patch file SHA-256
  (LF): `e88e0f1b0e6dc9681f5be7de596c879815e269f77bc302b9ec363293a32fbb3b`. (Superseded: YAML `089fdf8f…90b1`, patch `5fed1a4c…87dc`.)
- PyYAML 6.0.3 with a loader that refuses duplicate mapping keys (timestamps kept as strings): 3.6.0 and 3.7.0 load, no duplicate key.
- Leaf comparison: all 2903 leaves of 3.6.0 are present and equal in 3.7.0 except the exempt ones, which are checked against
  their item: `info.version` (3.6.0 → 3.7.0), `CustomerRef.type` (`[string, null]`, two leaves → `string`), `CustomerRef.description`
  ("Null or absent" → "Absent" + the 3.7.0 sentence). 186 leaves added: the new path (180), `outboundNumber` (3),
  `CustomerRef.type` / `format` (2), `x-changelog[1]` (1). `x-changelog[0]` (3.6.0) unchanged. 3.7.0 has 3087 leaves.
- Codes by the parity rule: 59 → 69; added = exactly the ten new codes of item 1; removed: none. Every reused code of item 1 is on
  the operation (`INVALID_REQUEST` through `BadRequest`); extra existing codes on it: `UNAUTHENTICATED`, `INTERNAL_ERROR` (Q-2).
- `$ref`: 85 distinct targets (351 occurrences in 3.7.0, 337 in 3.6.0), all resolve. `outboundNumber`: `type: string`,
  `readOnly: true`, named by no schema other than `ShipmentSummary`. `reservationId`: 0 occurrences before and after.
- Every published example validated against its schema (JSON Schema 2020-12, `jsonschema` 4.26.0, `uuid` / `date` / `date-time`
  formats): response-body examples 3.6.0 270, 3.7.0 292 (22 on the new operation), plus response-header and request-body examples
  (318 and 348 in all; 30 on the new operation); 0 errors in either. The counts differ from the first measurement (281 / 303) because
  the example scope of that run is not recorded; the 22 new response-body examples are the same.
- Validator sabotage: in 3.7.0 `CustomerRef` refuses `null` and an upper-case GUID; `ShipmentSummary` refuses `outboundNumber: 5`,
  `outboundNumber: null` and **`customerRef: null`** (the 3.6.0 body of a shipment without a customer, ENGEL-1) and accepts the
  201 example's summary members. In 3.6.0 `null` for `CustomerRef`, `outboundNumber: 5`, `outboundNumber: null` and
  `customerRef: null` are accepted; the upper-case GUID is refused (pattern).
- Not run: `ContractErrorCodeParityTests`, `ShipmentBundleContractExampleTests`, SB-22, Prism, service and Web builds — they belong
  to the DL-5 change (parity is red until DL-5 adds the ten constants, and SB-22 `:131` is expected red against 3.7.0 until DL-5
  stops writing `null`, by design; **[inference: not run]**).

## 6. Approval path and follow-ups

MVP-6 CT (single writer) → independent CT-APR-02 review of this proposal and patch against 3.6.0, and of MOD-0183 r14 → CT-APR-01
row for r14 → DL-5 work row READY (25.7) → applied byte-for-byte in the DL-5 change with `ContractErrorCodes`, its parity test,
`ShipmentBundleContract.cs` (pack `:168`), the `ShipmentProjection` change and the SB-22 change (r14 IR-22) → **DocsPathGuard re-pin
step 2** in the same change: `docs/reference/architecture/docs-path-authority.json` `canonicalTargets` entry of the YAML from
`6024d3f0…d7bb` (3.6.0, step 1 by MOD-0186 DL-6) to the 3.7.0 hash measured in §5, under its own owner decision record in
`docs/records/decisions/` (the 3.3.0…3.6.0 pattern; owner MVP-6 CT, Beste). Step 2 never starts from 3.5.1. If the YAML on `main`
is no longer `6024d3f0…d7bb` when DL-5 starts, the patch is re-measured, not forced. `docs/analysis/contracts/README.md` has no
SHIPMENT-BUNDLE row, so no index row is added. 3.8.0 (MOD-0187 + MOD-0185 DL-2, TT-5) is cut from this 3.7.0.

## 7. Open questions (one recommendation each)

| # | Question | Recommendation |
|---|---|---|
| Q-1 | Same `Idempotency-Key`, same outbound after a 201: §13.1 says "replay of the first answer", 25.3 and IR-6 say "200 (replay)". | 200 with the first answer's shipment (25.3, IR-6), as the patch writes; DL-5 pins it in the "Two keys" test. |
| Q-2 | 25.3 lists 401 and 500 among the statuses, item 1 names no code for them. | Reuse the existing Shipments blocks `UNAUTHENTICATED` / `INTERNAL_ERROR` (as `queryShipments`), as the patch does; no new code, parity unaffected. |
| Q-3 | `ReturnSummary.customerRef` description still says "Null on a return created before 3.5.0 …"; after item 3 the wording is stale, but 25.3.1 keeps every other 3.6.0 leaf. | Leave it in 3.7.0; note to the MOD-0186 owner for the next Returns version. (Returns bodies already leave a `null` out, `ReturnModels.cs:9,17,20`.) |
| Q-4 | With item 3 two things become schema-invalid: an explicit `customerRef: null` in a create request, which the service still accepts (R10-9), and — ENGEL-1 — the `customerRef: null` the 3.6.0 service writes in `ShipmentSummary` / `ShipmentDetail` / list rows. | **Decided (CCC-110, option a):** keep the narrowing; DL-5 stops writing `null` for `customerRef` and `outboundNumber` (r14 IR-22, SB-22 numbered change, sabotage); 3.7.0 is applied only together with that code. The request-side tolerance stays as R10-9 decided (IR-17 tests the service tolerance, not the schema); a strict validator or Prism mock refuses a request `null`. |
| Q-5 | `outboundId` is `format: uuid` here; WMS-BUNDLE 1.1.0's frozen `{outboundId}` is a plain string (a non-UUID gets the Warehouse 404). Under 3.7.0 a non-UUID answers 400 before any Warehouse read. | Keep uuid (item 1); outbound ids are server UUIDs (WMS ASSUMPTION-0178-06) and the picker sends only listed ids. |
| Q-6 | r12 has its own CT-APR-01 row `approvals.tsv:118` (`13117762`) still marked "onay bekliyor — Ali"; the r13 row `:161` approves `dc12f8fe`, which contains §27. | **Open — asked to Ali (CCC-110, 2026-12-09):** does the r13 row cover r12's version assignment, or does Ali close row 118? The DL-5 row is not READY until he answers. Recommendation unchanged: confirm that the r13 row covers it. |
| Q-7 | The shared `components/parameters/CorrelationId` text (3.5.1, 3.6.0) ties the request-made root to `createShipment` only among the Shipments paths; `intakeWarehouseOutbound` is a second path whose request correlation becomes the root (R11-8). 25.3.1 keeps every other 3.6.0 leaf, so the parameter text cannot change in 3.7.0; only the operation description says it (§8). | Leave the leaf unchanged in 3.7.0 (25.3.1); correct the shared parameter text in 3.8.0 to name `intakeWarehouseOutbound` next to `createShipment` (owner MVP-6 CT, with the 3.8.0 patch). |

## 8. Review low items (2026-12-09)

The independent review's three low items were applied in this revision. The review text itself was not available to the writer;
each item was measured again in the proposal and the patch, and the inconsistency found was corrected:

- **Correlation header text.** Measured: the shared `CorrelationId` parameter (3.6.0, `components/parameters/CorrelationId`) names
  `createShipment` as the only Shipments path whose request correlation becomes the root; the new operation also stores a root
  (R11-8), and its description did not say what the response `X-Correlation-Id` carries. Fix (operation description only; the
  parameter text stays a 3.6.0 leaf, 25.3.1): the response header is the current request's correlation, also on a 200, and the root
  does not change; this operation is the second Shipments path with a request-made root, and the shared parameter text is left
  unchanged in 3.7.0.
- **`plannedShipAt` in the new operation's examples.** Measured: the 201 and 200 examples carried `2026-09-20T08:00:00Z` (copied from
  `createShipment`), while the outbound they name (`9b2f6c1e…4b5c`, `GMG-OUT-000001`, `wh-01`) has `readyAt: 2026-09-15T08:00:00Z` in
  WMS-BUNDLE 1.1.0 (`:130-140`) and the mapping is `readyAt → plannedShipAt` (25.1, `WarehouseShipmentMapper.cs:44-45`). Fix: both
  examples now carry `2026-09-15T08:00:00Z`, and the description states the rule. Also: the `SHIPMENT_MAPPING_INCOMPATIBLE` example
  named `details.field: plannedShipAt`, a field the mapping cannot fail (always a UTC time: `readyAt` or the read time, checked by
  `CreateShipmentValidator.cs:15`); it now names `warehouseReferenceId` (from the outbound's `warehouseId`, `NotEmpty` at `:12`),
  which it can.
- **Replay flag (information).** `createShipment` answers with `idempotentReplay`; this operation answers `ShipmentDetail`, which has
  no such member. The description now says so: 201 = new shipment, 200 = outbound already linked (same key or another key), and the
  two 200 cases are not told apart. No schema change.
