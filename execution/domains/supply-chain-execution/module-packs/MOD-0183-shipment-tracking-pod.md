---
id: MOD-0183
name: Shipment Tracking & POD
domain: supply-chain-execution
service: Diten.SupplyChainService
shell: tenant
golden_reference: compact
data_mode: server
entity_base: EntityBase
status: ready-for-dev
status_note: "Phase A spec approved by owner on 2026-09-15; first executable slice is backend/contract only. WAREHOUSE-OUTBOUND v1 is present; adapter compatibility and integrated acceptance remain separately gated. §23 (WP-P1, Inventory stock issue at dispatch): r6 approved (CT-APR-01 #269, 2026-10-28); r7 is a text revision from the DL-1 code reviews and awaits CT-APR-02 and a CT-APR-01 row. r9 (slice B, K1, K4; customer identity in a separate customerRef field, SHIPMENT-BUNDLE 3.5.0, per the MVP-1 CT answer of 2026-11-03 accepted by Natig K1): approved (CT-APR-01 row 0d0e64ef, 2026-11-04; DL-3 / DL-4 on main with PR #400). r10 (§25: warehouse intake opened, reservationId internal, K3 restoreReservation, Item level gated; owner decisions R10-1…R10-9, Natig 2026-11-11 / 2026-11-12; text revised after the CT-APR-02 reviews of 2026-11-12): approved (CT-APR-01 row 2df5a5f8, 2026-11-14, PR #426; only DL-5, DL-6, DL-7); code waits for the §25.7 gates. r11 (§26: the correlation root is read from the stored shipment, not from the request, because the Gateway mints its own X-Correlation-Id since WP-PLATFORM-AUDIT-INTX-01 FIX2/FIX3; SHIPMENT-BUNDLE 3.5.1; Shipment Details without GUIDs; Natig 2026-11-15 option C): approved (CT-APR-01 row 6c8c5c95, 2026-11-17; only DL-8, DL-9). r12 (§27, text only: the intake contract version becomes SHIPMENT-BUNDLE 3.7.0, cut from 3.6.0 of MOD-0186, which lands first; CT decision 2026-11-25; no behaviour, AC or slice changed): awaits a narrow CT-APR-02 review and a CT-APR-01 row (approver as for r11: bestepullukcu-alt); until then r10 / r11 stand as approved. r13 (§28: D-16 shipment carrier assignment — one assignment operation on the shipment, no loadId written, carrier chosen directly or taken from the shipment's load, change only in Draft / Planned, supplychain.shipments.assign, Shipment Details offcanvas, SHIPMENT-BUNDLE 3.10.0, slice DL-10; owner decision CCC-74, Beste 2026-12-07, all seven CT recommendations): DRAFT — awaits an independent CT-APR-02 review and a version-bound CT-APR-01 row (author bestepullukcu-alt, approver Ali / GMG-ERP); it authorizes no code; until then r10 / r11 stand as approved and r12 as its own row says. r14 (§29, small: 25.3.1 item 3 basis corrected — the service writes customerRef: null today and stops in DL-5; DL-5 obligation IR-22, SB-22 numbered test change; owner decision CCC-110, Beste 2026-12-09): DRAFT — awaits an independent CT-APR-02 review and a version-bound CT-APR-01 row; it authorizes no code and changes no slice other than DL-5."
revision: "r14 (2026-12-09) — small revision, CCC-110 (Beste 2026-12-09, option a; docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md): 25.3.1 item 3 basis corrected (the 3.6.0 service writes customerRef: null on a shipment without a customer, ShipmentProjection.cs:7-22,49; DL-5 stops writing it, so SHIPMENT-BUNDLE 3.7.0 takes effect with the DL-5 code); DL-5 obligation IR-22 (an empty customerRef or outboundNumber is not written in any response), numbered change of SB-22 and one sabotage (§29). Previous revision line, kept verbatim: r13 (2026-12-07) — §28 D-16 shipment carrier assignment (DL-10, SHIPMENT-BUNDLE 3.10.0 cut from 3.9.0, supplychain.shipments.assign); decisions: docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md CCC-74 and docs/records/decisions/2026-12/mod0183-d16-shipment-carrier-load-assignment-owner-decision-01-DRAFT.md §3. Previous revision line, kept verbatim: r12 (2026-11-25) — SHIPMENT-BUNDLE version of the DL-5 intake renumbered 3.6.0 → 3.7.0 (3.6.0 = MOD-0186 Returns correlation, r12 Ali approved); 3.7.0 is cut from 3.6.0; order MOD-0186 DL-6 (3.6.0) then MOD-0183 DL-5 (3.7.0); intake patch SHIPMENT-BUNDLE-3.7.0-intake.patch (to be written); docs-path re-pin in two steps. Decision: docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md"
owner: supply-chain-execution / control-tower
branch: feature/mvp6-logistics
started: 2026-09-15
target: 2026-09-30
form_field_count: 10
---

# MOD-0183 — Shipment Tracking & POD

> **Identity gate:** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0183 --name "Shipment Tracking & POD"`
> returned `OK` on 2026-09-15. The canonical source is Blueprint 8.1 and the module ID registry.
>
> **Phase A owner decision:** MVP-6 is the first contract-first lane. Approval of this pack authorizes Phase B to
> scaffold `Diten.SupplyChainService` on port 5061 and implement the bounded MOD-0183 backend slice. It does not
> authorize runtime work for MOD-0184/0185/0186/0187/0190/0192/0147/0148.
>
> **ASSUMPTION:** the first slice is backend-only (`shell: none`). UI shape and form-field count are intentionally
> not invented; any tenant UI requires an approved follow-up or pack revision with an explicit Slim/Compact decision.

## 1. Module Summary

MOD-0183 is the system of record for a shipment and its proof of delivery. It owns shipment identity, shipment
lifecycle, delivery confirmation, exceptions, immutable lifecycle history, idempotent commands, audit evidence and
the correlation chain emitted through the Event Bus. It is the first writer in the MVP-6 logistics sequence.

The first Phase B slice provides a contract-faithful backend vertical slice and the initial
`Diten.SupplyChainService` scaffold. It is developed against published mocks and does not wait for another service
implementation. Central consumer contracts are present. Unresolved compatibility gates affect their adapters and G5 integration evidence; see the readiness record linked below.

## 2. Ownership and Boundaries

**Owns:**

- Shipment aggregate and server-minted shipment number.
- Shipment line references; product and stock facts remain external references.
- Shipment lifecycle and append-only lifecycle entries.
- Proof of delivery, including delivery time, receiver, evidence references and exception note.
- Shipment lifecycle event payloads in `SHIPMENT-BUNDLE`.
- Correlation and causation propagation for its own HTTP commands and events.
- **The sales stock issue request (W-4, owner decision 2026-10-21; revision §23):** MOD-0183 is the single writer of
  `GOODS_ISSUE_SALES`, posted through the frozen INVENTORY `postMovement` when a shipment becomes `Dispatched`, and keeps the
  resulting movement references. Inventory remains the balance owner (below).

**Consumes:**

- `INVENTORY-BUNDLE` v1 frozen read surface for availability/balance/transaction reconciliation.
- Event Bus transport/envelope from Diten Building Blocks.
- `WAREHOUSE-OUTBOUND` v1, centrally owned by MOD-0178: read-only outbound list/detail and `OutboundShipmentReadyEvent`.
- `SUPPLIER` v1 was inspected: MOD-0140 owns it; it serves MOD-0147/0148 and is not a MOD-0183 runtime dependency.
- Product and Location identifiers as opaque references through their frozen contracts when validation is needed.

**Does not own:**

- Warehouse task, pick, pack or shipment-ready trigger semantics.
- Inventory balance, reservation or movement truth; no shadow stock.
- Carrier master, routing/load, reverse logistics, claims or supplier master.
- Gateway global route files, permission registry or shared platform registrations.

## 3. Owned Objects

| Object | Purpose |
|---|---|
| `Shipment` | Stable shipment identity, source references, route endpoints and current lifecycle state |
| `ShipmentLine` | Opaque item/SKU, quantity and warehouse-dispatch line references; no stock balance |
| `ShipmentLifecycleEntry` | Append-only transition history with correlation/causation and actor evidence |
| `ProofOfDelivery` | Delivery confirmation bound one-to-one to a delivered shipment |
| `ShipmentException` | Shipment-owned exception record; claims remain MOD-0187 |
| `ShipmentCarrierAssignment` (r13, §28) | Append-only carrier assignment history entry on the shipment (previous → new carrier, mode, source load, note, actor, time, correlation) |
| Commands | Create, assign carrier (r13 §28, DL-10: one operation `assignShipmentCarrier`; **no load reference is written** — load membership stays MOD-0185's `load_assignments`), dispatch, record exception, capture POD, cancel |
| Queries | List shipments, get shipment, get lifecycle, get POD, reconcile source references |
| API | `/api/shipment-bundle/shipments/**` from `SHIPMENT-BUNDLE` v1 (r13: adds `POST /shipments/{shipmentId}/carrier-assignment` in 3.10.0) |
| Events | Shipment created/dispatched/in-transit/exception/delivered/cancelled and POD captured v1 (r13 adds no event type, §28.2 CA-R11) |
| Permissions | `supplychain.shipments.read`, `.create`, `.dispatch`, `.pod.capture`, `.cancel`, `.reconcile`; r13: `.assign` (§14, §28.4) |

## 4. Entity Fields

### Shipment

| Field | Rule |
|---|---|
| `Id` | Server-minted stable UUID |
| `TenantId` | Required; server context only, never request body |
| `LegalEntityId` | Required; arrives WITH THE REQUEST (query) and the service validates it against MDM for tenant ownership and Active state, fail-closed (R-2, SHIPMENT-BUNDLE 3.2.0); header policy on the service seam, never request body |
| `ShipmentNumber` | Server-minted, tenant/legal-entity unique |
| `WarehouseReferenceId` | Required opaque Location warehouse reference; map `OutboundShipment.warehouseId`, never `outboundId` |
| `SourceModule` / `SourceType` / `SourceDocumentId` | Required frozen create fields; Warehouse mapping is `MOD-0178` / `WAREHOUSE_OUTBOUND` / `outboundId` |
| `SourceSystem` / `ExternalRef` | Optional DEC-INV-19 reconciliation hooks |
| `CarrierId` | Optional MOD-0184 reference. **r13 (§28):** written only by `assignShipmentCarrier` (DL-10), under the state rules of §28.2; never by create, transition, POD or intake |
| `LoadPlanId` | Optional internal MOD-0185 reference; wire projection is `loadId`; no new assignment API. **r13 (§28.2 CA-R2):** D-16 does not write it; load membership is MOD-0185's (`load_assignments`), and the Details page reads the load number from `queryLoads` |
| `CarrierAssignments` (r13) | Append-only list of `ShipmentCarrierAssignment` (§28.6): `sequence`, `previousCarrierId`, `carrierId` (null on clear), `mode` (`Direct` / `FromLoad` / `Clear`), `sourceLoadId` (only for `FromLoad`; history, not membership), `note`, actor, `occurredAt`, `correlationId`; empty on records written before DL-10; never edited or deleted |
| `ShipToReference` | Required opaque delivery destination reference |
| `CustomerRef` | **r9 (SHIPMENT-BUNDLE 3.5.0, §24.1):** optional customer key, a MOD-0149 `Account.Id` as a lower-case Guid "D" string; the service checks the contract `pattern` and stores the value, never calling CRM; null on records written before 3.5.0 and on Warehouse-intake shipments |
| `Lines` | At least one `ShipmentLine`; quantity uses the frozen v1 decimal-string schema |
| `PlannedShipAt` / `PlannedDeliverAt` | UTC date-time; planned delivery cannot precede planned shipment |
| `Status` | `Draft`, `Planned`, `Dispatched`, `InTransit`, `Delivered`, `Exception`, `Closed`, `Cancelled` |
| `IsDeleted` / audit fields | Repo-standard soft delete and audit fields |

### ProofOfDelivery

| Field | Rule |
|---|---|
| `Id` | Server-minted stable UUID |
| `ShipmentId` | Required; one active POD per shipment |
| `ReceivedAt` | Required UTC date-time |
| `RecipientName` | Required, trimmed |
| `EvidenceReferenceIds` | At least one immutable document/evidence reference; binary content not stored here |
| `Note` | Optional, max 1000 |
| `CorrelationId` | Required UUID propagated from command through emitted events |

Indexes are tenant-first: `(TenantId, LegalEntityId, ShipmentNumber)` unique; `(TenantId, LegalEntityId, Status,
PlannedDeliverAt)`; `(TenantId, LegalEntityId, WarehouseReferenceId)`; lifecycle entries by
`(TenantId, ShipmentId, Sequence)` unique; POD by `(TenantId, ShipmentId)` unique among non-deleted records.

## 5. Repo Scope

Phase B may write only:

- `services/Diten.SupplyChainService/**` for the initial five-layer service scaffold and MOD-0183 slice.
- `services/Diten.SupplyChainService/src/**/Features/Shipments/**`.
- `services/Diten.SupplyChainService/tests/**/Shipments/**` and service-level architecture/contract tests.
- The tenant UI that §9 and §11 bind, under `frontend/Diten.Web/` and only these paths: `Controllers/SupplyChainShipmentsController.cs`
  (§9 Routes), `Views/SupplyChain/Shipments/**` (§11 Screens), `Models/SupplyChain/Shipments/ShipmentViewModels.cs` (§11 form
  fields), `wwwroot/assets/js/SupplyChain/Shipments/**` (§11 open item 4) and
  `Resources/Views/SupplyChain/Shipments/ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (§9 Localization surface). Not granted
  here: the shared shell and layout files (§6) and `SharedResource.*.resx`, whose navigation values the integration owner adds (§22).
- The Shipment Web tests under `frontend/Diten.Web.Tests/`, and only these: `JavaScript/Shipment*Tests.cs`,
  `JavaScript/Node/shipment-*.test.mjs`, `Controllers/SupplyChainShipmentsControllerTests.cs`, `Forms/ShipmentFormContractTests.cs` (r11; DL-3 already wrote here, §24.9).
- `docs/reference/architecture/api/**` for generated MOD-0183 API reference.
- `docs/records/audits/**` for verification evidence.
- This module pack and applicable backlog/seam records required by closure.

The frozen file `docs/analysis/contracts/shipment-bundle.openapi.yaml` is implementation authority. Phase B must not
edit it; any additive contract revision is a separately versioned, single-writer Phase A change.

**§23 DL-1 exception (WP-P1 r3, MOD-0183 review F-6).** The 3.4.0 contract change and its code must land in one change,
because `ContractErrorCodeParityTests` pins the contract's codes to `ContractErrorCodes`. DL-1 therefore also writes, and
only these: `docs/analysis/contracts/shipment-bundle.openapi.yaml` (3.3.0 → 3.4.0, exactly
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.4.0.patch` as approved; single writer: the MOD-0183 contract
writer, MVP-6 CT), `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Common/ContractErrorCodes.cs`,
`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Shipments/ContractErrorCodeParityTests.cs`,
`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Common/ShipmentBundleContract.cs`, and the return
reader's line whitelist `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/Returns/ReturnReferenceReader.cs`
with its test under `services/Diten.SupplyChainService/tests/**/Returns/**` (accepting the 3.4.0 line fields only; no MOD-0186
behaviour change). Inventory's `ShipmentBundleHttpReader` does not read lines and needs no change.

**§24 DL-3 exception (r9, same pattern as DL-1).** The DL-3 change applies SHIPMENT-BUNDLE 3.4.0 → 3.5.0 together with its
code, because the create command, the summary projection and the contract tests must agree in one change. DL-3 therefore also
writes, and only these: `docs/analysis/contracts/shipment-bundle.openapi.yaml` (exactly
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.5.0.patch` as approved; single writer: the MOD-0183 contract
writer, MVP-6 CT) and `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Common/ShipmentBundleContract.cs`.
Every other DL-3 file is already in the paths above. 3.5.0 adds no error code, so `ContractErrorCodes` and its parity test are not
touched. MOD-0186 code is not changed by DL-3: the Returns additions of 3.5.0 (`ReturnSummary.customerRef`, `getReturn` with
`ReturnDetail`) are optional or not yet served, and MOD-0186 serves them in its own DL-4 (MOD-0186 section "Contract changes
needed", items 1 and 6). No DL-5 surface is in 3.5.0.

**§25 DL-5 exception (r10, same pattern as DL-1 and DL-3).** The DL-5 change applies SHIPMENT-BUNDLE 3.6.0 → 3.7.0 (25.3.1; r12: cut from 3.6.0, which MOD-0186 DL-6 applies first on top of the 3.5.1 of DL-8)
together with its code, because the intake operation, its error codes and the contract tests must agree in one change. DL-5
therefore also writes, and only these: `docs/analysis/contracts/shipment-bundle.openapi.yaml` (exactly
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.7.0-intake.patch` as reviewed, 25.7; single writer: the MOD-0183
contract writer, MVP-6 CT), `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Common/ShipmentBundleContract.cs`,
`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Common/ContractErrorCodes.cs` and its parity test
(`ContractErrorCodeParityTests`, because 3.7.0 adds wire codes, §13.1), and the docs-path authority re-pin of the contract file
(`docs/reference/architecture/docs-path-authority.json` plus its owner decision record under `docs/records/decisions/`, as for
3.3.0…3.5.1; the second of two re-pins, 25.3.1). The Gateway route is not in DL-5's paths: the integration-agent lane writes it (§6, 25.3).

**§26 DL-8 exception (r11, same pattern as DL-1 and DL-3).** DL-8 applies SHIPMENT-BUNDLE 3.5.0 → 3.5.1 together with its
code, because the contract text and the service's correlation behaviour must agree in one change. DL-8 therefore also writes,
and only these: `docs/analysis/contracts/shipment-bundle.openapi.yaml` (exactly
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.5.1.patch` as approved; single writer: the MOD-0183 contract
writer, MVP-6 CT) and `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Common/ShipmentBundleContract.cs`.
3.5.1 adds and removes no error code, so `ContractErrorCodes` and its parity test are not touched. No MOD-0185, MOD-0186 or
MOD-0187 file is written by DL-8 (§26.5).

**§28 DL-10 exception (r13, same pattern as DL-1, DL-3, DL-5 and DL-8).** DL-10 applies SHIPMENT-BUNDLE 3.9.0 → 3.10.0 (§28.3)
together with its code, because the new operation, its schemas and the contract tests must agree in one change. DL-10 therefore
also writes, and only these: `docs/analysis/contracts/shipment-bundle.openapi.yaml` (exactly
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.10.0.patch` as reviewed — to be written, §28.8; single writer: the
MOD-0183 contract writer, MVP-6 CT), `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Common/ShipmentBundleContract.cs`,
the docs-path authority re-pin of the contract file (`docs/reference/architecture/docs-path-authority.json` plus its owner decision
record under `docs/records/decisions/`, as for 3.3.0…3.7.0), `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Authorization/ShipmentPermissions.cs`
(one new constant, §28.4), `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/ShipmentTrackingPodManifestProvider.cs`
and its test `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Shipments/ShipmentTrackingPodManifestProviderTests.cs`
(one action, §22), and `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/CentralAudit/CentralAuditDeclarationTests.cs`
(the declared-command count rises by one, §25.11). **CT-APR-02 fix (r13):** the CA-R10 reads add, by name and only these: the
reader interface `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Shipments/IShipmentCarrierReferenceReader.cs`
and class `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Infrastructure/Features/Shipments/ShipmentCarrierReferenceReader.cs`
(both inside the `Features/Shipments/**` paths above; the `ILoadReferenceReader` / `LoadReferenceReader` pair is the pattern),
**one line** in `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs` —
`builder.Services.AddHttpClient<IShipmentCarrierReferenceReader, ShipmentCarrierReferenceReader>(client => client.Timeout = TimeSpan.FromSeconds(5));`,
as `Program.cs:85` registers `LoadReferenceReader` and `:99`, `:101` the Returns and Claims readers — and **one key** in
`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/appsettings.Development.json`: `"Shipments": { "ReferenceBaseUrl": "http://127.0.0.1:5066/" }`,
the value of the `Loads`, `Returns` and `Claims` sections there (`appsettings.Development.json:3`, `:6`, `:15`; §28.2 CA-R10). No
other `Program.cs`, `.csproj` or appsettings change. 3.10.0 adds no error code (§28.3), so `ContractErrorCodes` and its parity test
are not touched. The Web files are already in the paths above (`SupplyChainShipmentsController.cs`, `Views/SupplyChain/Shipments/**`,
`ShipmentViewModels.cs`, `wwwroot/assets/js/SupplyChain/Shipments/**`, the 7 `ShipmentsIndex.*.resx` and the Shipment Web tests).
Not in DL-10's paths: `ocelot.json` (integration-agent lane, §15), every MOD-0184, MOD-0185 and MOD-0187 file (§28.9), and
`frontend/Diten.Web/Views/Governance/**` (the `assign` verb label already exists, §28.4).

## 6. Protected Paths

- `.antigravity/**`.
- `gateway/Diten.ApiGateway/**/ocelot.json`; only `integration-agent` may change routes in a separate WP.
- `frontend/Diten.Web/Controllers/Archive/**`, `frontend/Diten.Web/Views/Archive/**`.
- `frontend/Diten.Web/Views/Shared/_Layout.cshtml` and shared shell files.
- Every other domain service and every non-MOD-0183 feature in `Diten.SupplyChainService`.
- Existing eight frozen Wave-0 contracts and central Warehouse/Supplier contracts.
- MOD-0184/0185/0186/0187/0190/0192/0147/0148 runtime paths.

## 7. Dependencies

| Dependency | State for Phase B | Rule |
|---|---|---|
| `SHIPMENT-BUNDLE` v1 | SATISFIED when Phase A validation passes | Owned frozen contract |
| `INVENTORY-BUNDLE` v1 | SATISFIED (1.5.0) | Consume via contract client or mock; reads, and — §23 only — `postMovement` (`GOODS_ISSUE_SALES`; `REVERSAL` per §23.4, decided in WP-P1 r3) |
| `PRODUCT-MASTER` 1.1 | DRAFT (`1.1.0-draft.16`) | a later MOD-0183 revision after the contract is frozen (G6); not a slice of this version |
| Event Bus | SATISFIED as platform foundation | Use outbox/event envelope; preserve correlation UUID |
| Location/Product contracts | SATISFIED | Opaque IDs; validation through frozen mock where invoked |
| `WAREHOUSE-OUTBOUND` v1 | PRESENT / FROZEN; compatibility PARTIAL | GET list/detail + ready event; mapping and GAP-0183-01/02/03 in readiness record |
| `SUPPLIER` v1 | PRESENT / FROZEN; N/A for this slice | Supplier identity belongs to MOD-0140; no Shipment dependency |
| MOD-0184 Carrier | OPEN | Optional reference only; no Carrier aggregate here. **r13 (DL-10):** `assignShipmentCarrier` reads `queryCarriers?status=Active` with the caller's token, as `LoadReferenceReader.cs:60-62` does; read only, no Carrier write |
| MOD-0185 Load | OPEN | Optional reference only; no LoadPlan aggregate here. **r13 (DL-10):** reads `queryLoads` (with the caller's token) to find the shipment's non-Cancelled, non-Completed load; never writes a load, `load_assignments` or `Shipment.LoadPlanId`; MOD-0185's "no shipment SoR mutation" rule (MOD-0185 pack `:78`, `:300`, `:309-310`) is unchanged |

The missing-contract claim is resolved. The inbound adapter remains disabled for untrusted tenant/legal-entity
context or non-UUID/mismatched correlation; no local contract substitute, scope guessing or silent correlation
replacement is allowed. The approved HTTP core is independent of this blocked automatic intake.

## 8. Runtime Constraints

- Service: `Diten.SupplyChainService`, port 5066 (AGENTS.md §3), five layers + CQRS/MediatR.
- MongoDB tenant/legal-entity scoped collections; cross-tenant and cross-LE lookup returns 404.
- `TenantId` and `LegalEntityId` never come from mutation payloads.
- State transitions are append-only history; a delivered/cancelled shipment is not edited back to an earlier state.
- Commands require `Idempotency-Key` and UUID `X-Correlation-Id` exactly as frozen contract v1 specifies. **r11 (§26):** the
  shipment's correlation root is the correlation the service received on its create; later commands are not compared with it.
  Behind the Gateway every request carries a correlation the Gateway minted, never the caller's.
- Duplicate idempotency key returns the prior successful result without a second transition/event.
- State transition + outbox event are atomic or use an explicit compensating/partial marker; silent partial success is forbidden.
- Inventory is consumed by API/mock only; no database/internal-type sharing and no second balance.
- **Explicit pack exception to the default response-envelope rule:** the externally observable
  `/api/shipment-bundle` wire response is the unwrapped OpenAPI v1 schema, matching the eight Wave-0 mock contracts.
  Application handlers may use `Response<T>` internally, but the contract adapter unwraps `Data`; it must not add
  `data/isSuccessful/statusCode/errors` fields to this frozen wire surface. This exception is required for exact
  contract/mock compatibility and is limited to this contract route.

### 8.1 Required observability signals

> Added by C-04, 2026-10-03. **Nothing here is new policy.** These signals were already named in
> `docs/roadmap/plans/mod-0183-readiness-and-development-prompt.md` §8 ("Conditional gates and
> defaults", the `Observability:` line), but that record is a plan, and AGENTS.md §1 makes the module
> pack the authority. SOP §18.0 gate row 13 therefore could not be closed: the requirement existed in
> a document that does not bind. Lifting it here makes it contractual. The wording is the readiness
> record's; only the per-signal implementation status is new.

SOP §18.0 row 13 is satisfied for this module when, and only when, all four exist:

| # | signal | required form | status measured 2026-10-03 |
|---|---|---|---|
| O-1 | Correlation trace | one correlation ID spanning web, gateway and service **in the logs** for a single user action | **NOT MET end to end — service half fixed, re-checked 2026-10-03 by Q312.** Q264 measured live against all five services: Web **0** occurrences of an ID it issued itself, Gateway **2** (as `RequestId`), SupplyChain **0**; echoing is not logging. Since then the SupplyChain service writes the ID on handler, hosting and middleware-rejection lines (`CorrelationIdEnricher` plus an explicit output template, `Program.cs:36-37`; Q270 measured live: 8, 6 and 2 lines for its three requests, 0, 0 and 0 with the change reverted), and logs the ID it generated when the inbound one is invalid (Q280, `CorrelationIdEnricher.cs:15`). Web has not been re-measured since Q264, so one ID in all three logs is still unproven. Evidence: `docs/records/audits/2026-10/mvp6-r03-r07-runtime-01/CORRELATION.tsv` |
| O-2 | Operation latency | measured and reported **p95**. ASSUMPTION A9 stands: the existing 500 ms threshold is an initial observation threshold, **not** an acceptance SLA, and no SLA may be invented from it | **partial** — the histogram `shipment.operation.duration` (ms, tagged by request type, `ShipmentTelemetry.cs:20`) is recorded for every MediatR operation (`PerformanceBehavior.cs:14`), so p95 is readable by an out-of-process listener such as `dotnet-counters`; no exporter is registered in the service and no p95 has been measured or reported. The 500 ms warning remains (A9) |
| O-3 | Intake, replay, drift and denial counts | four counters, each incremented on the matching named behaviour in §13 | **present in code — 4 of 4, re-measured 2026-10-03 by Q323.** Defined in `ShipmentTelemetry.cs:24-31`: intake (`IntakeBlocked`, incremented at `WarehouseIntakeCoordinator.cs:78` for the intake-blocked causes of §13), replay (`IdempotentReplays`, `ShipmentRepository.cs:142`), denial (`ScopeDenials`, `ShipmentContextMiddleware.cs:29`) and drift (`SourceDrifts`, `shipment.intake.drift`, built by Q315 against the §13 drift line, incremented at `WarehouseIntakeCoordinator.cs:87` for both `SOURCE_DRIFT` sites `:38` and `:54`; it counts every detection, not every business event, CT ruling 2026-10-03). Drift tests: `ShipmentTelemetryTests.cs:98-170`. No exporter; not measured live. The earlier status, "absent — 0 files contain `Meter(`, `Counter<` or `ActivitySource`", predates Q265 |
| O-4 | Outbox pending, retry and dead-letter counts | three counters over the outbox collection's own states | **present in code, re-measured 2026-10-03 by Q312** — `OutboxPending` (`ShipmentRepository.cs:143`), `OutboxRetries` and `OutboxDeadLetters` (`ShipmentOutboxStore.cs:38,43`), defined in `ShipmentTelemetry.cs:34-39`. No exporter; not measured live |

**How O-2, O-3 and O-4 are read** (Q314, applying CT ruling 3 of 2026-10-03). All eight instruments sit on one
`System.Diagnostics.Metrics` meter, `Diten.SupplyChainService.Shipments`, version `1.0` (`ShipmentTelemetry.cs:15-17`):
`shipment.operation.duration` (histogram, ms), `shipment.intake.blocked`, `shipment.idempotency.replays`,
`shipment.scope.denials`, `shipment.intake.drift`, `shipment.outbox.pending`, `shipment.outbox.retries` and
`shipment.outbox.dead_letters` (`:20-39`). The service registers **no exporter**: `AddOpenTelemetry`, `AddPrometheus`, `AddMeter`, `MeterListener` and
`UseOpenTelemetry` occur 0 times in `src/`. An operator reads the meter out of process, with no code change:
`dotnet-counters monitor --process-id <pid> --counters Diten.SupplyChainService.Shipments`, which shows each counter and
the histogram's percentiles, p95 included. That reading path is what makes these rows falsifiable, and with it the
counters satisfy their O-3 and O-4 rows as module deliverables; O-3 is four of four since Q315. An exporter is a
**deployment** concern, recorded separately as ledger Q316, and is not a gate for this module. No reading has been
taken live yet.

Two constraints carry over verbatim from the readiness record and bind here:

- Event names are exactly the frozen Shipment/POD event names.
- **A retry is not a second business event** and must not be counted or published as one.

Anything not in this table is explicitly **not** required for row 13. A module that adds further
telemetry is not thereby closer to closing the gate, and a reviewer may not demand a signal that is
absent from this table.

### 8.2 Warehouse provenance snapshot — obligations

> Added by Q314, 2026-10-03, applying CT rulings 1 and 2 on Q313. The readiness record says "restrict snapshot
> access" (`docs/roadmap/plans/mod-0183-readiness-and-development-prompt.md:177`), but that record is a plan and does
> not bind (AGENTS.md §1); until now this pack said only that provenance snapshots "remain internal" (§19). The
> obligations below bind. The measurements are Q313's, re-checked by Q314 against the code.

What is stored today:

- The full canonical Warehouse outbound detail, including `shipTo` with the recipient `name` and the address fields
  (`warehouse-outbound.openapi.yaml:80-84,113`), is persisted in three collections:
  `sce_shipment_source_intents` (the `IntentJson` of every intake that reaches preparation, successful ones included —
  `SourceIntakeStore.cs:29`), `sce_shipment_source_links` (every committed intake — `ShipmentRepository.cs:127`) and
  `sce_shipment_source_evidence` (6 of the 11 evidence-writing sites store the full snapshot, not only drift —
  `WarehouseIntakeCoordinator.cs:33,38,40,42,51,54`).
- The Warehouse read schema is open: `additionalProperties` occurs 0 times in
  `docs/analysis/contracts/warehouse-outbound.openapi.yaml`, so any field the producer adds is persisted with the
  snapshot, unclassified.
- Recipient, address, note and evidence references are confidential PII
  (`docs/roadmap/plans/mod-0183-readiness-and-development-prompt.md:176`).

Obligations:

1. **Snapshot access is restricted.** No query, API, export, report or log may read or return a stored Warehouse
   snapshot from any of the three collections without an approved revision of this pack. Today nothing in `src/` reads
   `sce_shipment_source_evidence`; it has a writer (`SourceIntakeStore.cs:44`) and an index (`ShipmentSchema.cs:20`) only.

2. **Intake is not wired to production** until obligation 3 has landed: no host registration of
   `WarehouseIntakeCoordinator`, its Warehouse read client or a poller. This costs nothing today —
   `WarehouseIntakeCoordinator` has no production caller (no reference in `src/` outside its own file).
3. **Target shape**, across all three collections: keep the snapshot hash (drift detection depends on it), drop
   `shipTo`, and persist only whitelisted declared fields. This must land **before any production row exists** in any
   of the three collections.
4. **No retention period may be set.** The readiness record says retention "follows shared evidence policy, no invented
   TTL" (`:181`), but that policy is named and defined nowhere — a search of `docs`, `execution`, `.antigravity` and
   `AGENTS.md` finds it only in the readiness record — and its candidate owners are not live: MOD-0029 Controlled
   Documents is `planned` (`execution/registries/module-id-registry.md:110`) and MOD-0031 Evidence Linking is
   `review / planned` (`:114`). Retention therefore cannot be written today and stays an open owner/Platform decision.

> **r10 (§25.2, §25.3):** obligation 3 lands with the whitelist of §25.2 in the change that opens intake (DL-5); obligation 2
> is replaced by the user-triggered intake of §25.3 (no poller); obligations 1 and 4 stay as written.

## 9. Layout & Shell Contract

**Shell: tenant.** Reconciled with §22 on 2026-10-03 by Q320, on the owner's decision of that day to reconcile.
The first slice was backend-only, and this section then read: "`shell: none`. Phase B creates no Razor UI, menu,
DataTable, localization surface or frontend route." That slice is over. §22, whose authority is the owner decision
`docs/records/decisions/2026-09/mvp6-self-registration-design-owner-decision-01.md` (D1–D5 = A), declares this
module's three tenant pages, and the tree holds them. Each bound the old sentence set still holds, in this form:

- **Shell.** The three page views render inside the tenant shell: `Layout = "_LayoutTenantShell"` at
  `Index.cshtml:7`, `Create.cshtml:8` and `Details.cshtml:8`. Shared shell files stay protected (§6); this module
  does not edit them.
- **Routes.** Exactly the three §22 RoutePaths, served by `SupplyChainShipmentsController.cs:39-49`. No other frontend
  route is added without a revision of this pack; §22 test M-04 checks the set.
- **Menu.** No hand-written menu or sidebar entry. Navigation comes only from the §22 manifest page `SHIPMENTS` (the one
  navigation-visible page) and its navigation keys, which ship with the UI and never ahead of it (§22 Ship rule, D4 = A).
- **DataTable.** The list uses the shared v2 DataTable contract: `data-dt-standard="v2"` at `_DataTable.cshtml:4`
  (AGENTS.md DataTable rule).
- **Localization surface.** Tenant module, seven languages: the view resource `ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx`
  holds 63 keys in each of the seven. Hard-coded user text is not added.
- **Denied access.** Each page renders only the shared `_AccessDenied` partial when the key it needs is missing
  (`Index.cshtml:9`, `Create.cshtml:10`, `Details.cshtml:11`), inside the shell and without redirect; Q264 measured
  this live and found UAS-001 satisfied on all three pages
  (`docs/records/audits/2026-10/mvp6-r03-r07-runtime-01/R03-DENIED.tsv`).

The UI is **not** complete. Reconciling the contract makes its open defects closable; it does not close them (§11,
open items).

## 10. Backend File Convention

- Five projects/layers: Api, Application, Domain, Persistence, Infrastructure.
- Each command/query/handler/validator is in its own file.
- Feature root: `Features/Shipments/Commands`, `Queries`, `Handlers/CommandHandlers`,
  `Handlers/QueryHandlers`, `Validators`, and `ShipmentModels.cs`.
- Four pipeline behaviors and `CustomBaseController` are installed before endpoint implementation.
- Specific repositories are allowed for append-only lifecycle/idempotency/outbox atomicity; no generic repository shortcut
  may weaken tenant, legal-entity or current-state transition predicates.

## 11. Frontend File Contract

Reconciled with §22 on 2026-10-03 by Q320. The first slice said: "Not applicable in the first slice. A future UI
requires a pack revision/follow-up with tenant shell, exact form fields, DataTable decision and Slim/Compact
reference." This section is that revision. Tenant shell and DataTable are answered in §9; the rest follows. All paths
are under `frontend/Diten.Web/`.

**Screens.** Taken from §22's page table, each matched to its view under `Views/SupplyChain/Shipments/`:

| §22 PageCode | PageType | View | Partials it composes |
|---|---|---|---|
| `SHIPMENTS` | List | `Index.cshtml` | `_Filter`, `_DataTable`, `_IndexL10n` |
| `SHIPMENT_CREATE` | Detail | `Create.cshtml` | `_Form`, `_IndexL10n` |
| `SHIPMENT_DETAILS` | Detail | `Details.cshtml` | `_TransitionOffcanvas`, `_PodOffcanvas`, `_IndexL10n`; r13 (DL-10): `_CarrierAssignmentOffcanvas` (§28.5) |

The folder's other files are not pages: seven partials (the six above plus `_LineEditor.cshtml`, a one-line comment
composed by no view — the line template lives in `_Form.cshtml`) and `ShipmentsIndex.cs`, the localizer's marker type.

**Exact form fields.** Method: every `input`, `select` and `textarea` in the form's view, counted once; the repeatable
line template is counted once per field, the way MOD-0186 counts its lines. The view models
(`Models/SupplyChain/Shipments/ShipmentViewModels.cs`) carry the same fields.

| Form | View | Fields | Count | View model |
|---|---|---|---|---|
| Create | `_Form.cshtml` | header: `sourceModule`, `sourceType`, `sourceDocumentId`, `warehouseReferenceId`, `shipToReference`, `plannedShipAt`, `plannedDeliverAt`; each line: `lineNumber`, `itemId`, `skuId`, `quantity`, `uomId`, `inventoryReferenceId` | 7 + 6 per line = 13 | `CreateShipmentViewModel` (7, plus the `Lines` container) and `CreateShipmentLineViewModel` (6), `:5-25` |
| Change Status | `_TransitionOffcanvas.cshtml` | `targetStatus`, `occurredAt`, `reasonCode`, `note` | 4 | `TransitionShipmentViewModel`, `:27-35` |
| Capture POD | `_PodOffcanvas.cshtml` | `recipientName`, `receivedAt`, `evidenceReferenceIds`, `note` | 4 | `CaptureShipmentPodViewModel`, `:37-43` |
| Assign Carrier (r13, DL-10) | `_CarrierAssignmentOffcanvas.cshtml` | `mode`, `carrierId` (search-and-pick, no UUID box), `note` | 3 | new view model in `ShipmentViewModels.cs` (name fixed in DL-10) |
| List filter | `_Filter.cshtml` | `status`, `sourceDocumentId` | 2 | none — query parameters |

**Golden reference: Compact.** The Create form has 13 fields, more than 8, and AGENTS.md binds more than 8 to
`GoldenReferenceCompact`: separate `Create.cshtml`, `Edit.cshtml`, `Details.cshtml` and `_Form.cshtml`, with no
create/edit offcanvas on the list. The design record agrees: the list's "Create Shipment" button is navigation, "as in
GoldenCompact" (`docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md:35`), and the Compact reference treats
Add-New, Edit, Quick View and Details as navigation, not actions
(`services/Diten.DevEnablementService/src/Diten.DevEnablementService.Api/ModuleRegistration/GoldenCompactManifestProvider.cs:6-11`).
Compact therefore binds: full-page Create and Details, a shared `_Form`, and list navigation that is never a manifest
action. Two declared differences from the Compact file set: there is no `Edit.cshtml`, because the frozen contract has
no shipment update operation (§21 lists its five); and Details carries two offcanvas command forms, Change Status and
Capture POD, which are state transitions, not edit forms. r13 (DL-10) adds a third, Assign Carrier (§28.5): a single-purpose
command form of 3 fields on the Details page, not an edit form, so the Compact decision is unchanged.

**Open items** — none is closed by this reconciliation:

1. **Navigation keys.** §22 tracks them as "0/7 present today" for each key. Measured 2026-10-03: all three keys
   (`Nav.Domain.SUPPLYCHAINEXECUTION`, `Nav.Module.SHIPMENTTRACKINGPOD`, `Nav.Page.SHIPMENTS`) have non-empty values in
   all seven `Resources/SharedResource.{lang}.resx` files of the working tree — 21 of 21 — but none is in the committed
   tree, and no l10n review is recorded. They ship with the UI (§22 Ship rule).
2. **UX defects.** Q231 recorded four DEFECT rows: a 403 or a failed load on the list drawn as an empty table plus a
   toast, and no client check on the Change Status and Capture POD forms
   (`docs/records/audits/2026-10/mvp6-q231-mod0183-18-0-gap-01/UX-STATES.tsv`). Q264 could not measure 15 view-state rows
   without a user holding the keys (`docs/records/audits/2026-10/mvp6-r03-r07-runtime-01/UX-STATES.tsv`).
3. **Note length.** The UI allows 2000 characters (`ShipmentViewModels.cs:34,42`; `maxlength="2000"` in both offcanvas
   forms) and the server allows 1000 (§4, `ShipmentNoteRules.cs:15`).
4. **Status names are not localized.** The eight shipment status names are hard-coded English in `_Filter.cshtml:4`
   and shown raw in the list badge (`wwwroot/assets/js/SupplyChain/Shipments/index.js:16-19`), in all seven languages.

## 12. Validation Rules

| Field/Header | Required | Rule | Persistence/pre-check |
|---|---|---|---|
| `Idempotency-Key` | State changes | Trimmed, max 128 | `(TenantId, LegalEntityId, operation, IdempotencyKey)` unique replay record |
| `X-Correlation-Id` | Every operation | UUID, non-empty | Persist on lifecycle/outbox records for mutations |
| `WarehouseReferenceId` | Create | Non-empty opaque reference | Warehouse mapping uses `warehouseId`; source identity separately uses `outboundId` |
| `ShipToReference` | Create | Non-empty opaque reference | — |
| `CustomerRef` | Optional on the wire (r9, 3.5.0); always sent by the MVC create form | Must match the contract `pattern` (lower-case Guid "D"), else 400 `INVALID_REQUEST`; no CRM call by the service. The MVC create adapter also checks the account (§24.1) | — |
| `Lines` | Create | At least one; fields and decimal-string quantity match v1 schema | Product refs validate when mock available |
| `PlannedShipAt` | Create | UTC | Must be before optional planned delivery |
| `TargetStatus` / `OccurredAt` | Transitions | Frozen transition matrix + UTC timestamp | Current state is checked atomically |
| `ReceivedAt` | POD | UTC, not before dispatch | Shipment must be Dispatched or InTransit |
| `RecipientName` | POD | Trimmed, non-empty | — |
| `EvidenceReferenceIds` | POD | At least one | Reference only; no binary upload |
| `mode` (r13) | Carrier assignment | `Direct`, `FromLoad` or `Clear`; else 400 `INVALID_REQUEST` | — |
| `carrierId` (r13) | Carrier assignment, `Direct` only | UUID; required for `Direct`, absent for `FromLoad` and `Clear`, else 400 `INVALID_REQUEST` (`details.field`) | Must be in `queryCarriers?status=Active` of the caller's scope, else 404 `CARRIER_NOT_FOUND` (§28.2 CA-R4) |
| `note` (r13) | Carrier assignment: required when the shipment is `Dispatched`, `InTransit` or `Exception`; optional otherwise | Trimmed, max 1000 (`ShipmentNoteRules.cs:15`); missing when required → 400 `INVALID_REQUEST` with `details.field: note` | Current status is checked atomically with the write (§28.2 CA-R6) |

**Waiver (owner, 2026-10-03; recorded by Q334 from ledger row Q255).** SOP §18.0's shared-evidence-service requirement is **waived for MOD-0183 POD evidence** only, because this row prescribes references and no binding to an evidence service. Owner: the repository owner. **Expiry: MVP-6 closure.** The waiver does not survive into MVP-7 and must be re-decided there. Gate row 10 (Audit / Evidence) is therefore **CLOSED UNDER WAIVER, not MET**. A measurement records it that way while MVP-6 is open, and without a new owner decision measures the row on its merits after MVP-6 closure. The audit half of row 10 is not waived, and neither is any other row, module or standard. Record: `docs/records/decisions/2026-10/mvp6-shipment-pod-evidence-row10-waiver-owner-decision-01.md`.

## 13. Failure Path to Verify

- Duplicate idempotency key replays the first result and creates no second lifecycle/outbox record.
- Invalid lifecycle transition returns `INVALID_SHIPMENT_TRANSITION` with correlation ID and no write.
- A concurrent or repeated transition is resolved by atomic current-state validation plus idempotency; invalid state returns `INVALID_SHIPMENT_TRANSITION` without a write.
- Unknown/cross-tenant/cross-LE shipment returns 404 without existence leakage.
- Duplicate POD returns 409 `POD_ALREADY_CAPTURED`.
- Missing/invalid UUID correlation returns 400 and publishes no event.
- Unavailable Warehouse detail or incompatible correlation keeps automatic intake blocked and emits no fabricated shipment; an untrusted tenant/LE context never reaches intake — `TrustedSourceContext.FromValidatedPrincipal` throws `UnauthorizedAccessException` to the caller before the coordinator runs, so it leaves no intake result code, no evidence row and no counter increment, and emits no shipment.
- A Warehouse source whose canonical snapshot differs from the hash already recorded for the same source identity, on a later or concurrent intake, ends in the intake result `Drift` / `SOURCE_DRIFT` (r10: answered 409 `SOURCE_DRIFT` by `intakeWarehouseOutbound`, §13.1), records one `Drift` evidence row per detection, and creates or changes no shipment, lifecycle, audit, outbox or receipt record and publishes no event.
- Inventory reconciliation failure is explicit and never mutates inventory or shipment state silently.
- **r13 (`assignShipmentCarrier`, §28.2):** unknown, other-tenant, other-company or deleted shipment → 404 `SHIPMENT_NOT_FOUND`
  without existence leakage; carrier not Active or not in the caller's scope → 404 `CARRIER_NOT_FOUND`; carrier different from the
  carrier of the shipment's non-Cancelled, non-Completed load, or `Clear` while such a load exists → 422 `SHIPMENT_CARRIER_MISMATCH`;
  `FromLoad` without such a load → 404 `LOAD_NOT_FOUND`; status `Delivered`, `Closed` or `Cancelled`, or a change / clear in
  `Dispatched`, `InTransit` or `Exception` → 422 `SHIPMENT_NOT_ELIGIBLE` (`details.reason`); same `Idempotency-Key` with another
  body → 409 `IDEMPOTENCY_KEY_REUSED`; Carriers or Loads read unavailable → 503 `DEPENDENCY_UNAVAILABLE`, invalid read → 502
  `DEPENDENCY_RESPONSE_INVALID`. Every refusal writes nothing (no carrier, history entry, audit record or receipt).

### 13.1 Intake result codes and their HTTP answer

The frozen contract governs the wire. These codes are the Warehouse intake coordinator's result
(`SourceIntakeResult.State` / `.Error`). Up to r9 the coordinator had no HTTP route and none of these reached a client. **r10:**
the user-triggered operation `intakeWarehouseOutbound` (25.3, SHIPMENT-BUNDLE 3.7.0 since r12) answers each of them as the table's
"HTTP answer (3.7.0)" column says; the wire codes it names are the only intake codes added to `shipment-bundle.openapi.yaml`
(25.3.1 item 1), every other name stays internal. They are declared here so that no intake code exists undeclared. Source identity is tenant, legal entity, `MOD-0178`, `WAREHOUSE_OUTBOUND` and `outboundId`.
Every row writes one row to `sce_shipment_source_evidence` with its state, except where the "Evidence row" column says no (r10
change: a Warehouse 401 / 403 / 404 writes none, so no row names another tenant's or company's outbound, IR-4, IR-5).
"Counted" means the O-3 intake counter (`IntakeBlocked`) increments.

| Code | State | Emitted at (`WarehouseIntakeCoordinator.cs`) | Trigger | Counted | HTTP answer (3.7.0) | Evidence row |
|---|---|---|---|---|---|---|
| `INVALID_UPSTREAM_CORRELATION` | Quarantined | `:23` | an upstream correlation is supplied that is not a non-empty UUID | yes | not reachable: the operation passes no upstream or envelope correlation; if reached, 400 `INVALID_REQUEST` | yes |
| `CONFLICTING_CORRELATION` | Quarantined | `:28` | the supplied correlations (caller, upstream, envelope) include an empty UUID or disagree | yes | not reachable (as above); if reached, 409 `CORRELATION_ROOT_MISMATCH` | yes |
| `DEPENDENCY_HTTP_<status>`, `SCHEMA_INCOMPATIBLE`, `DEPENDENCY_TIMEOUT`, `DEPENDENCY_UNAVAILABLE` | Blocked | `:30`, passed through from `ReadOnlySourceClients.cs:62-72` | the Warehouse detail read fails or does not match the frozen read schema | yes | Warehouse 401 / 403 → 403 `FORBIDDEN`; Warehouse 404 → 404 `SOURCE_NOT_FOUND`; `SCHEMA_INCOMPATIBLE` → 502 `DEPENDENCY_RESPONSE_INVALID`; every other status, timeout or unavailable → 503 `DEPENDENCY_UNAVAILABLE` | no for 401 / 403 / 404 (and not counted); yes otherwise |
| `SOURCE_ID_MISMATCH` | Blocked | `:33` | the detail returned carries a different `outboundId` than requested | no | 502 `DEPENDENCY_RESPONSE_INVALID` (a Warehouse fault, also logged as an integrity fault) | yes |
| `SOURCE_DRIFT` | Drift | `:38`, `:54` | see the drift line in §13 | no — counted instead by the O-3 drift counter `SourceDrifts`, once per detection (`:87`, Q315) | 409 `SOURCE_DRIFT` | yes |
| `SOURCE_NOT_READY` | Blocked | `:40` | the Warehouse status is not `ReadyToShip` | no | 409 `SOURCE_NOT_READY` | yes |
| `EMPTY_SOURCE_LINES` | Blocked | `:42` | the Warehouse detail has no lines | no | 422 `EMPTY_SOURCE_LINES` | yes |
| `SHIPMENT_MAPPING_INCOMPATIBLE` | Blocked | `:51` | the mapped shipment fails `CreateShipmentValidator` | no | 422 `SHIPMENT_MAPPING_INCOMPATIBLE` (`details.field` names the failing field, never a value) | yes |
| `CONFLICTING_PERSISTED_ROOT` | Quarantined | `:56` | r11 (R11-8): an upstream or envelope correlation differs from the prepared intent's stored root; the caller correlation is no longer compared | yes | not reachable from the user-triggered operation (it passes no upstream or envelope correlation); if reached, 409 `CORRELATION_ROOT_MISMATCH` | yes |
| `COMMIT_FAILED` | Blocked | `:66` | the shipment transaction throws; the pending intent is kept for a later retry | no | 503 `PERSISTENCE_UNAVAILABLE`; a retry with the same `Idempotency-Key` resumes the kept intent | yes |
| `SHIPMENT_NOT_FOUND`, `IDEMPOTENCY_KEY_REUSED`, `INVALID_REQUEST` | Blocked | `:61`, passed through from `ShipmentRepository.cs:63,69,70,73` | the commit itself returns an error; no evidence row is written | no | as today: 404 `SHIPMENT_NOT_FOUND`, 409 `IDEMPOTENCY_KEY_REUSED`, 400 `INVALID_REQUEST` | no |
| `SOURCE_LEGAL_ENTITY_MISSING` (r10) | Blocked | new (25.1) | the outbound carries no `legalEntityId` | no | 422 `SOURCE_LEGAL_ENTITY_MISSING` | yes |
| outbound `legalEntityId` ≠ scope (r10) | — | new (25.1) | the outbound belongs to another company of the tenant | no | 404 `SOURCE_NOT_FOUND`, without saying it exists (§13); logged as an integrity fault without PII | no |
| `SOURCE_LINE_WAREHOUSE_MISMATCH`, `SOURCE_STOCK_FIELDS_MISSING`, `SOURCE_STOCK_STATUS_UNSUPPORTED`, `SOURCE_ITEM_SKU_MISMATCH` (r10) | Blocked | new (25.1, 25.6) | the line checks of 25.1 / 25.6 | no | 422 with the same code (`details.lineNumber`) | yes |

**Two keys (r10).** The operation's `Idempotency-Key` is the HTTP receipt key; the intake key (`WarehouseShipmentMapper.Key`,
`:31-35`) is the business key and stays the key the coordinator passes to `MutateAsync` (`:59`), so one outbound gives one
shipment. The receipt (operation `warehouse-intake`) fingerprints `outboundId` only. Same `Idempotency-Key`, same outbound →
replay of the first answer. Same `Idempotency-Key`, another outbound → 409 `IDEMPOTENCY_KEY_REUSED`, nothing read or written.
Another `Idempotency-Key`, an outbound already linked → 200 with the linked shipment (Q-M6-10), and the new key's receipt is stored.
The `warehouse-intake` receipt is written **only for 201 and 200**, in the same Mongo transaction as the shipment and its link
(201) or as the read of the link (200). An error answer is never stored as a receipt: every error of the table, transient ones
(409 `SOURCE_NOT_READY`, 503) included, may be retried with the same `Idempotency-Key` and is evaluated again; the replay rule
(r11, R11-5: fingerprint only, the correlation is not compared; `ShipmentRepository.cs:70-80`) applies only to a stored 201 / 200.
The `warehouse-intake` receipt stores the request's correlation as its trace (R11-4); the internal `create` receipt the
coordinator writes through `MutateAsync` stores the shipment's root (`WarehouseIntakeCoordinator.cs:59-60`).

## 14. Authorization Convention

Actor type: tenant user/service actor. Server-side permissions:

- Read: `supplychain.shipments.read`.
- Create: `supplychain.shipments.create`.
- Dispatch/transitions: `supplychain.shipments.dispatch`.
- POD: `supplychain.shipments.pod.capture`.
- Cancel: `supplychain.shipments.cancel`.
- Reconcile: `supplychain.shipments.reconcile`.
- Carrier assignment (r13, DL-10): `supplychain.shipments.assign` — PKS-001 Tier-2 `assign` (`.antigravity/rules/permission-key-standard.md:134`; line numbers on
  `origin/main` `971652cb7`), three segments, `supplychain.*` owned by `Diten.SupplyChainService` (`:105`). `supplychain.shipments.dispatch` is **not** widened
  to cover assignment (PKS §2, immutable-key rule, `:69-75`). No segregation of duties (owner decision CCC-74, Karar 4): assignment
  posts no financial record, is reversible before dispatch and after dispatch only fills an empty carrier with a mandatory note
  and a trace. The screen also needs `supplychain.carriers.read` (picker, Carrier read) and, for "take from load",
  `supplychain.loads.read`, because the service reads both with the caller's token (`LoadReferenceReader.cs:47` pattern, §28.4).

Permission definition/seed is a shared seam and must be handled by its single owner/integration WP. Phase B may use
the approved names but must not edit shared permission registries outside an explicitly authorized integration task.

## 15. Gateway / API Routing Decision

The canonical contract family is `/api/shipment-bundle/**` to service port 5066 (AGENTS.md §3; `ocelot.json` routes it there), exactly matching the OpenAPI
`servers.url` plus its paths. The Phase B developer does not edit
`ocelot.json`. A separate `integration-agent` WP adds the route after controller endpoints exist and validates
`Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id`, `X-Correlation-Id` and `Idempotency-Key` propagation.

**r13 (DL-10).** Shipment routes are written one by one in `ocelot.json` (no catch-all; `/shipments`, `/{shipmentId}`, `/transition`,
`/pod` at `gateway/Diten.ApiGateway/ocelot.json:6533`, `:6550`, `:6566`, `:6582` on `origin/main` `971652cb7`), so
`POST /api/shipment-bundle/shipments/{shipmentId}/carrier-assignment` needs one new route to port 5066 with the same header
propagation. It is written only by `integration-agent` in a separate work note (named by the CT), before the DL-10 live tour;
DL-10 code does not touch `ocelot.json`. The Carriers and Loads read routes the service and the Web use already exist
(`ocelot.json:6598`, `:6631`, same ref).

## 16. Acceptance Criteria

- [ ] `Diten.SupplyChainService` builds with the mandated five layers, four pipeline behaviors and base controller. — **⚠ PARTIAL** (build measured (Q335); layers/behaviors/base controller structural, no test; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Create shipment persists exactly one tenant/legal-entity scoped shipment and one lifecycle/outbox entry. — **✅ MET** (`ShipmentTests.EveryForbiddenTransitionLeavesPersistenceUnchanged`, `FailureBeforeCommitRollsBack…`; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Repeating the same create/transition idempotency key returns the same result without a second write/event. — **✅ MET** (create/POD replay `ShipmentTests.GoldenFlow_Replay…`; transition replay `SameKeyTransitionReplayIsOneWrite…` (2026-10-19); `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Allowed transitions match `SHIPMENT-BUNDLE` v1 and invalid transitions fail without partial state. — **✅ MET** (`ShipmentTests.EveryForbiddenTransitionLeavesPersistenceUnchanged` (8×8), `AllowedBranches…`; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Capturing POD transitions the shipment to Delivered atomically and emits the specified events once. — **✅ MET** (`ShipmentTests.AllowedBranchesAndPodFailureHaveAtomicHistory`; G5 run: POD 201 → Delivered, PodCaptured once; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] A command's UUID correlation ID is preserved across shipment lifecycle and POD events. **r11:** read as "the shipment's root (the create's correlation) is carried by every lifecycle and POD event"; re-measured by CR-3 through the Gateway (§26.7). — **✅ MET** (`ShipmentTests.GoldenFlow_…`; G5 run: 6/6 shipment events carry the root; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Cross-tenant/cross-LE reads and mutations return 404; missing permissions return 403. — **✅ MET** (reads `Scope_Rbac_Schema_AndCorrelationFailClosed`; mutations `CrossScopeMutationsAre404AndWriteNothingAnywhere` (2026-10-19); 403 `CancelPermissionIsRequired…`; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [ ] Inventory data is read only through `INVENTORY-BUNDLE` v1 mock/client; no stock collection or balance exists locally. — **⚠ PARTIAL** (client tested (`SourceClientTests.InventoryReadOnly…`) but not composed; no absent-stock guard; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [ ] Warehouse intake uses the recorded v1 map; incompatible correlation, missing trusted scope and source drift are explicit blocked/reconciliation states, never fabricated shipments. — **⚠ PARTIAL** (component level (`SourceIntakeTests`); coordinator not composed; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] Contract examples pass a live mock smoke test and implementation payloads match the frozen OpenAPI. — **✅ MET** (all 247 contract examples validate (`ShipmentBundleContractExampleTests`); live success+error answers validate (`ShipmentTests.Live_responses_match_the_frozen_contract`) — 2026-10-19; `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
- [x] G5 evidence plan covers shipment→carrier/load→POD→return/claim, source reconciliation and regression; module — **✅ MET** (`mvp6-g5-e2e-chain-01` — full chain through the gateway, reconciled (2026-10-19); `docs/records/audits/2026-10/mvp6-pack16-evidence-audit-01/REPORT.md`)
      completion remains open until downstream modules and central contracts pass E5 integration.

## 17. Test Expectations

- DCP-002 identity verifier PASS.
- OpenAPI syntax/reference validation and Prism mock startup/smoke for `SHIPMENT-BUNDLE`.
- Domain transition matrix unit tests.
- Handler tests for tenant/legal-entity isolation, permission denial, idempotency, concurrent state transition and atomic outbox.
- API contract tests for every success and declared error response.
- Mongo integration tests use isolated test database naming per DB-010.
- Runtime E4 for MOD-0183 state changes; G5 requires later E5 cross-module integration.
- Architecture tests include the new service and verify no competing stock SoR or direct foreign database access.
- Observability tests for the four signals in §8.1: one test per counter in O-3 and O-4 asserting it moves on the
  named behaviour and does **not** move on a retry, and one test asserting a p95 is reported for O-2. A test that
  only asserts the counter exists does not satisfy this (SOP §24.2 vacuity rule — see Q247 for a worked example of
  a test in this module that asserted nothing and still counted as green).
- r13 (DL-10): the carrier assignment tests and sabotage of §28.7 (CA-1…CA-24); every row turns red when the production
  rule it names is sabotaged, and is restored byte-equal afterwards.

## 18. Ready-for-dev Checklist

- [x] Canonical ID/name passed DCP-002.
- [x] DCP-009 and Supply Chain domain boundary were read.
- [x] Owned contract is versioned, validated and frozen as `SHIPMENT-BUNDLE` v1.
- [x] Backend-only first slice selected for Phase A; the UI that followed is reconciled in §9 and §11 (Q320): tenant shell, GoldenReferenceCompact, no pattern invented.
- [x] Service/port, entity base, owned objects and repository paths are explicit.
- [x] Commands, queries, event/correlation behavior and error codes are frozen in the contract.
- [x] Tenant/legal-entity, RBAC, idempotency, concurrency, audit and outbox gates are explicit.
- [x] At least four failure paths and measurable acceptance criteria are defined.
- [x] Gateway ownership remains with `integration-agent`.
- [x] Central `WAREHOUSE-OUTBOUND` is present; field mapping, adapter compatibility gaps and fail-closed boundary are recorded.
- [ ] All Warehouse automatic-intake compatibility gates pass (GAP-0183-01/02/03 remain open).
- [x] User explicitly authorized `ready-for-dev` for Phase A on 2026-09-15.

## 19. Implementation Notes

- **ASSUMPTION:** the Phase B runtime naming root is `Shipments`; this is derived from the canonical module name and
  contract base path and may not broaden into Carrier/Load/Reverse/Claims features.
- **ASSUMPTION:** the target date `2026-09-30` is a planning default required by the module-pack schema; it is not a
  commitment to promote the eight draft packs or complete all MVP-6 integration by that date.
- **ASSUMPTION:** UUID `X-Correlation-Id` is mandatory on every frozen HTTP operation and maps losslessly to the Event
  Bus `Guid CorrelationId` for lifecycle events.
- **ASSUMPTION:** warehouse-originated creation is an adapter into the owned create-shipment command, using central
  `WAREHOUSE-OUTBOUND` v1. Provenance snapshots remain internal and cannot extend the frozen create DTO.
- This pack supersedes the earlier DCP-009 note that named MOD-0173 as the only possible initial service-scaffold
  trigger, based on the owner's explicit 2026-09-15 instruction that MOD-0183 is the first contract-first lane.

## 20. Follow-up Items

- Central CT review: resolve correlation, trusted LE event context and strict OpenAPI example compatibility gaps
  recorded in `docs/roadmap/plans/mod-0183-readiness-and-development-prompt.md`; contract publication is no longer missing.
- MOD-0184 pack must freeze Carrier before MOD-0185 Routing/Load becomes executable.
- MOD-0186 and MOD-0187 become executable after Shipment lifecycle v1 is frozen and verified.
- Separate integration WP for gateway route and permission/shared registration seams.
- Separate UI follow-up after actor journeys and form fields are approved.
- G5 E5 integration after all MVP-6 modules and central consumer contracts are available.

## 21. Readiness reconciliation — 2026-09-15

See [field mapping, assumptions, SOP §17 prompt, DoR and Phase 1.5 checklist](../../../../docs/roadmap/plans/mod-0183-readiness-and-development-prompt.md).
The user explicitly approved the reconciled MOD-0183 scope and Phase 1.5 checklist in this session. That approval
is recorded; it is not implementation or acceptance evidence. The subsequent CT request invokes independent
acceptance before advancing to MOD-0184. No runtime implementation is present at this inspection.

Exact initial HTTP surface: `queryShipments`, `createShipment`, `getShipment`, `transitionShipment`,
`captureProofOfDelivery`. Lifecycle/POD/history/source-reconciliation queries without a frozen standalone route
are internal/read-model responsibilities, not authorization to invent endpoints. Carrier/load assignment commands
listed conceptually in §3 are not implemented without an approved frozen assignment surface. `loadId`/`carrierId`
remain nullable read-model references. **r13:** the approved assignment surface is §28 (DL-10, SHIPMENT-BUNDLE 3.10.0): one
operation, `assignShipmentCarrier`, writes `carrierId` only; `loadId` stays unwritten by MOD-0183. Until DL-10 is on `main` the
sentence above stands as written. Shipment event production is in scope; the bundle webhook documents consumer
intake and does not authorize a new public Shipment event-ingest endpoint.

**Status:** core planning/approval recorded; automatic Warehouse intake NOT READY; runtime acceptance NOT READY.
All §16 implementation acceptance boxes remain open. MOD-0184 remains draft and sequence-gated.

## 22. Self-registration

Approved: `docs/records/decisions/2026-09/mvp6-self-registration-patches-signoff-owner-decision-01.md`

**Authority:** `docs/records/decisions/2026-09/mvp6-self-registration-design-owner-decision-01.md` (D1–D5 = A; pack preparation only). **Design:** [`mvp6-self-registration-prep-01`](../../../../docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md) (MANIFESTS.md, NAV-L10N-KEYS.tsv, TEST-PLAN.md).
**Foundation:** DCP-009 §21 (interface, hosted service, options, `PlatformRegistration` settings via the existing `X-Internal-Api-Key`, project reference and `Program.cs` lines — single integration owner).
This section specifies; it authorizes no code, `Program.cs`, `.csproj`, appsettings, `SharedResource`, Platform or gateway change, no new permission key or ID, and no commit, push or stash. (r13: for DL-10 only, the §28 DL-10 exception of Repo Scope names the one `Program.cs` line, the one `appsettings.Development.json` key and the new key `supplychain.shipments.assign` with its `ASSIGN_CARRIER` action; nothing else of this sentence changes.)

### Identity (D3 = A)

| Field | Value |
|---|---|
| ModuleCode / ModuleName / DisplayName | `shipment-tracking-pod` / `ShipmentTrackingPod` / `Shipment Tracking & POD` |
| Domain / Service | `SupplyChainExecution` / `DitenSupplyChainService` |
| ModuleVersion / IsTenantAssignable / IsBaseline | `1.0.0` / true / false |
| SortOrder / Icon (SOFT, seed-once) | 390 / `bx-package` |
| Provider / tests (proposed paths) | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/ModuleRegistration/ShipmentTrackingPodManifestProvider.cs` / `services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/ModuleRegistration/ShipmentTrackingPodManifestProviderTests.cs` |
| Scope | every RoutePath starts with `/SupplyChain/`, none with `/Platform/` → Tenant |

### Pages

| PageCode | DisplayName | RoutePath (verbatim) | RequiredPermission | Parent | Nav | PageType | Sort |
|---|---|---|---|---|---|---|---|
| `SHIPMENTS` | Shipments | `/SupplyChain/Shipments` | `supplychain.shipments.read` | — | **true** | List | 10 |
| `SHIPMENT_CREATE` | Create Shipment | `/SupplyChain/Shipments/Create` | `supplychain.shipments.create` | `SHIPMENTS` | false | Detail | 11 |
| `SHIPMENT_DETAILS` | Shipment Details | `/SupplyChain/Shipments/Details/{shipmentId:guid}` | `supplychain.shipments.read` | `SHIPMENTS` | false | Detail | 12 |

### Actions

| Page | ActionCode | DisplayName | PermissionKey | Placement | Dangerous |
|---|---|---|---|---|---|
| `SHIPMENT_CREATE` | `SAVE` | Save | `supplychain.shipments.create` | Toolbar | no |
| `SHIPMENT_DETAILS` | `CHANGE_STATUS` | Change Status | `supplychain.shipments.dispatch` | Toolbar | no |
| `SHIPMENT_DETAILS` | `CANCEL` | Cancel Shipment | `supplychain.shipments.cancel` | Toolbar | **yes** |
| `SHIPMENT_DETAILS` | `CAPTURE_POD` | Capture POD | `supplychain.shipments.pod.capture` | Toolbar | no |

r13 / DL-10: the row `SHIPMENT_DETAILS` · `ASSIGN_CARRIER` · Assign Carrier · `supplychain.shipments.assign` · Toolbar · no is added to the table above by DL-10, in the same change as the provider action and the constant; until then the table equals today's provider (M-05, `ShipmentTrackingPodManifestProviderTests.Actions_WhenComparedWithPack22_…`).

All keys are existing constants in `Diten.SupplyChainService.Infrastructure/Authorization/ShipmentPermissions.cs` (r13: `supplychain.shipments.assign` becomes one in DL-10, in the same change as the `ASSIGN_CARRIER` action, so M-02 / M-03 / M-05 stay green). Not modeled: the list row's details link (navigation); the list page's "Create Shipment" button (navigation, deliberately not an action — see below); and `supplychain.shipments.reconcile` (API-only, no UI route or button). The list's create button (`frontend/Diten.Web/Views/SupplyChain/Shipments/Index.cshtml:17-18`, `asp-action="CreatePage"`, shown only with `supplychain.shipments.create`) opens the `SHIPMENT_CREATE` page, which is already registered above with that same permission; the creating operation is that page's `SAVE` action. This follows the Compact pattern the design chose ("the list's 'Create Shipment' button is navigation, as in GoldenCompact", `docs/roadmap/plans/mvp6-self-registration-prep-01/MANIFESTS.md:35`) and the reference provider it names, which treats Add-New, Edit and Details as navigation, not actions (`services/Diten.DevEnablementService/src/Diten.DevEnablementService.Api/ModuleRegistration/GoldenCompactManifestProvider.cs:10-12`). MOD-0184…0187 §22 each do model a list-page `CREATE` Toolbar action; for MOD-0186/0187 that follows from GoldenReferenceSlim, where create runs in an offcanvas on the list page itself (AGENTS.md §6 Golden Reference table). Route truth today: `SupplyChainShipmentsController` (`[Route("SupplyChain/Shipments")]`) in the A12 successor archive `docs/records/audits/2026-09/mvp6-shipment-a12-safe404-rework-01/successor-source.tar.gz` (`7b6a0d1a…`).

### Navigation keys (NAV-L10N-KEYS.tsv; 0/7 present today)

| Key | Required languages | Ships with |
|---|---|---|
| `Nav.Domain.SUPPLYCHAINEXECUTION` | en, tr, fr, es, zh, ar, ru | first SupplyChain provider to ship (with the DCP-009 §21 foundation) |
| `Nav.Module.SHIPMENTTRACKINGPOD` | en, tr, fr, es, zh, ar, ru | this provider |
| `Nav.Page.SHIPMENTS` | en, tr, fr, es, zh, ar, ru | this provider |

Values are added to `frontend/Diten.Web/Resources/SharedResource.{lang}.resx` by the integration owner and reviewed by the l10n agent (no empty value, no English placeholder, no key echoing its own name). This pack does not supply or approve values.

### Tests (TEST-PLAN.md §2; all required before the module counts as closed)

| ID | Pass condition |
|---|---|
| M-01 | Identity exactly as above; `IsTenantAssignable` true |
| M-02 | Every manifest `RequiredPermission` / `PermissionKey` is in the reflected `public const string` fields of `ShipmentPermissions` |
| M-03 | Every reflected key is in the manifest or on the API-only allow-list with a reason: `supplychain.shipments.reconcile` (API-only) |
| M-04 | Manifest RoutePaths = the frontend view-route set of `SupplyChainShipmentsController`, counts equal (cross-checked by W-01) |
| M-05 | The action table above equals the manifest actions per page (code, key, placement, dangerous flag) |
| M-06 | PageCodes, RoutePaths and ActionCodes (per page) unique, case-insensitive |
| M-07 | Exactly one `IsNavigationVisible` page, with a null parent; every other page has a parent |
| M-08 | No RoutePath starts with `/Platform/` |

Shared guards W-01…W-04 and reconcile-state R-01…R-04 (DCP-009 §21.3) must also be green for this module.

### Ship rule (D4 = A)

The provider, its `AddSingleton<IModuleManifestProvider, …>` line and its navigation keys ship **together with this module's UI** in the integrated target (Q14/Q15), never ahead of it. If Shipment is the first SupplyChain module to ship, the DCP-009 §21 foundation and `Nav.Domain.SUPPLYCHAINEXECUTION` ship with it.

### Open gaps (carried, not solved)

1. The Shipment UI is not in the common checkout: its controller, views and scripts exist in the working tree but are untracked, so none is in HEAD (`git ls-files frontend/Diten.Web/Views/SupplyChain` → 0, measured 2026-10-03 by Q323). Route truth is the archived A12 successor source until integration.
2. The RoutePath keeps the `:guid` constraint verbatim (other manifests use `{id}`); the platform normalizer's handling is confirmed by R-01.
3. The details action bar is a page-level bar; `Toolbar` is the nearest supported placement.
4. `supplychain.shipments.read` is also a UI prerequisite of Returns/Claims create and transition (G-SHIPREAD); the single-key action model cannot express that conjunction.
5. Runtime tests R-02…R-04 need a native executor and the integrated target.

## 23. Inventory stock issue at dispatch

> W-4 — WP-P1 r7 (r6 approved). Owner decisions: W-4, E-1, E-6, E-7 (Beste, 2026-10-21, integration plan §2.1 / §4.1) and G1, G5, G6, G7, G9, G10 (Natig,
> 2026-10-22, `docs/roadmap/plans/mvp6-integration-wp-p1-01/DECISION-DRAFT.md` §3a) and the MVP-1 Control Tower's answers
> to G2, G3 and G4 (2026-10-23, DECISION-DRAFT §3b), **corrected by the MVP-1 CT's CT-APR-02 review of 2026-10-23**
> (`docs/records/reviews/MOD-0183/2026-10-23-febf6e35.md`, UYGUN DEĞİL): per-attempt keys replace the fixed keys (F-1),
> one active attempt per shipment (F-2), the REVERSAL body and the exit from a failed compensation are written out (F-3,
> F-4), the company header comes from the shipment (F-5), `inventoryReferenceId` is unused in v1 (F-10); r3 closes F-3
> (REVERSAL fields as INVENTORY's code requires), F-6 (§5 scope), F-7 (slice table), F-8, F-9, F-10, F-11; **r4** (2026-10-26)
> closes the independent r3 review (`docs/records/reviews/MOD-0183/2026-10-26-2acd1866.md`, KOŞULLU): fencing F-1, external
> reversal F-2, closed code list and declared statuses F-3, `skuLevel` / lot check F-4, text and order F-5; **r5** closes the
> review of r4 (`docs/records/reviews/MOD-0183/2026-10-26-85e1bd04.md`): late writer reverses only a closed attempt's
> unrecorded issue, 403 during compensation, patch texts; **r6** (simpler, Natig) replaces the reconciliation job with a *sent*
> marker and resend-before-compensate, compares attempt numbers for a late writer, keeps attempt history, adds
> `ShipmentDetail.stockIssued` (review `2026-10-26-c9976f3f.md`); r6 was approved (CT-APR-01 #269, 2026-10-28). **r7**
> (2026-10-28, owner Natig, `docs/records/decisions/2026-10/mvp6-mod0183-dl1-review-owner-decisions-2026-10-28.md`; text only,
> it describes the Q500 code on `feature/sce/mod0183-dl1-01` @ `b010c4b3a`): an ambiguous
> answer keeps the attempt `InProgress`; the late writer reverses only an **unrecorded** issue; v1 central-audit interim for
> failed outcomes; a `IDEMPOTENCY_KEY_REUSED`-blocked attempt stays blocked in v1. Needs CT-APR-02 and a CT-APR-01 row.

### 23.1 What is posted

| Field (INVENTORY 1.5.0 `MovementRequest`) | Value |
|---|---|
| `movementType` | `GOODS_ISSUE_SALES` |
| `itemId`, `skuId`, `quantity`, `uomId` | the shipment line (the whole line quantity; no partial issue of a line) |
| `skuLevel`, `lotId`, `fromLocationId`, `fefoBypassReason` | the shipment line's SHIPMENT-BUNDLE 3.4.0 fields (G1); `fromWarehouseId` = `WarehouseReferenceId` |
| `serialIds` | not sent in v1. A serial-tracked SKU is therefore refused by INVENTORY (`SERIAL_COUNT_MISMATCH`, shown as `INVENTORY_REFUSED`); serial-tracked shipments are out of v1 |
| `fromStockStatus` | `AVAILABLE` |
| `sourceModule` / `sourceType` | `MOD-0183` / `SHIPMENT` |
| `sourceDocumentId` / `sourceLineId` / `documentGroupId` | shipment id / line number / shipment id |
| `transactionDate` / `postingDate` | the validated `occurredAt` of the dispatch command that **opened the attempt**; posting day = UTC day (E-6); stored with the attempt and never changed |
| `idempotencyKey` (body) and `Idempotency-Key` (header) | per line and attempt: `{shipmentId}:{lineNumber}:dispatch:a{n}` (F-1), `n` = the shipment's stored attempt number |
| `X-Legal-Entity-Id` | the shipment's stored, validated `LegalEntityId` — always sent, because INVENTORY requires it when the token has no `legal_entity_id` claim (F-5) |
| `X-Correlation-Id` | the current dispatch command's correlation id, forwarded (E-1) |

The legacy line field `inventoryReferenceId` is **not used in v1** — it is neither sent nor read for the issue (F-10);
consuming an MVP-5 reservation needs `MovementRequest.reservationId`, which the MOD-0173 owner adds (W-5). **r10:** INVENTORY
1.7.0 has it; an intake line's internal `reservationId` is sent under §25.4 (DL-6).

Sources of the line stock fields (G1, G10): in a tenant **without** a warehouse module the user enters them on the shipment;
in a tenant with one, MVP-5 picking (WAREHOUSE-OUTBOUND `ReadyToShip`) fills them — that mapping is written when MOD-0178
exists. **Before INVENTORY is called (r4, review F-4):** a line without `skuLevel` → 422 `SHIPMENT_LINE_STOCK_INCOMPLETE`
(`details.lineNumber`), nothing posted — INVENTORY requires `skuLevel`. Whether a line is lot-tracked is **not** decided here
(that needs PRODUCT-MASTER, not frozen): a lot-tracked line without `lotId` is refused by INVENTORY (`LOT_REQUIRED`) and shown
as `INVENTORY_REFUSED` (§23.3), which compensates like any refusal.

### 23.2 Authorization

The caller's token is forwarded. The dispatching role needs `inventory.movements.create` in addition to
`supplychain.shipments.dispatch`, granted through Roles → Permissions (the BL-652 interim path), never through the default
role template. **An INVENTORY 403 is an authorization outcome and is answered as 403 `INVALID_REQUEST`** (the pattern of the
return reader, Q420), never as 503; the log line keeps INVENTORY's code, so `CROSS_LE_FORBIDDEN` (wrong or missing
`X-Legal-Entity-Id`) is told apart from a missing permission: before the first post of an attempt nothing changes; during an attempt the attempt stays
`InProgress` (§23.4) and the shipment stays `Planned`. During a **compensation**, an INVENTORY 403 on a REVERSAL makes the
attempt `CompensationFailed` (§23.4), like any failed REVERSAL; the user exit resends it (r5, review F-2). A service identity comes with BL-652 Option 2.

### 23.3 Refusals and events

- Any INVENTORY 422 → 422 `INVENTORY_REFUSED` with `details.lineNumber` and `details.inventoryCode` (SHIPMENT-BUNDLE 3.4.0);
  the shipment does **not** become `Dispatched`. The Shipments screen shows a localized text per `inventoryCode` (7 languages:
  `Resources/Views/SupplyChain/Shipments/ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx`, already in §5 Repo Scope).
- **Closed `inventoryCode` list (r4, review F-3):** the 422 codes of INVENTORY's `InventoryErrorCodes.cs` (at `origin/main`
  when DL-1 starts; today `FEFO_BYPASS_REASON_REQUIRED`, `FEFO_ORDER_VIOLATION`, `INSUFFICIENT_AVAILABLE`,
  `INSUFFICIENT_STOCK`, `ITEM_NOT_ACTIVE`, `LOT_BELOW_MIN_REMAINING_SHELF_LIFE`, `LOT_BLOCKED`, `LOT_EXPIRED`,
  `LOT_NOT_ALLOWED`, `LOT_REQUIRED`, `LOT_RETEST_DUE`, `LOT_SKU_MISMATCH`, `LOT_UNDER_RECALL`, `PRODUCT_MASTER_DATA_INCOMPLETE`,
  `RESERVATION_CONFLICT`, `SERIAL_ALREADY_EXISTS`, `SERIAL_COUNT_MISMATCH`, `SERIAL_LOT_MISMATCH`, `SERIAL_NOT_AVAILABLE`,
  `SKU_ITEM_MISMATCH`, `SKU_LEVEL_NOT_STOCKABLE`, `UNKNOWN_ITEM`, `UNKNOWN_LOCATION`, `UNKNOWN_LOT`,
  `UOM_CONVERSION_MISSING`); each has a text, and a code outside the list shows the generic text key
  `ShipmentsIndex.InventoryRefused.Unknown` with the code itself — never the generic `validationError` text.
- INVENTORY unreachable / 5xx / timeout → 503 `DEPENDENCY_UNAVAILABLE`. A **definite** answer means INVENTORY certainly
  stored nothing: INVENTORY's own 503 (with its error envelope), 401, any other 4xx that is not 409 (e.g. 404, 405, 415),
  and a client that is not configured (nothing is sent); on a first post it leaves nothing changed. An **ambiguous** answer
  — 500 / 502 / 504, a 503 without INVENTORY's envelope (a Gateway error), 409, a timeout, a connection error, a 2xx that
  cannot be read or has no `transactionId` — means INVENTORY may have posted:
  the line stays *sent* and the attempt stays `InProgress` under its lease, even on the first post (r7); the next holder
  resends the same key (§23.4). During an attempt the lines already posted stay posted (a later user retry resumes it).
- **Declared statuses (r4, review F-3):** `transitionShipment` declares 200 / 404 / 409 / 422 / 503 in 3.3.0. §23 also answers
  403 (INVENTORY 403, §23.2) and 500 (INVENTORY 400, §23.4); SHIPMENT-BUNDLE 3.4.0 **adds 403 and 500 to
  `transitionShipment`** (additive), so no status of §23 is undeclared.
- The `ShipmentDispatched` event keeps its frozen shape; it is written only after every line's movement exists (G9). MVP-5
  will use it to mark its outbound record `Shipped`; any later change of its shape is announced to the MVP-1 CT first.

### 23.4 Reservations attempts and compensation

**G2 — reservations.** No INVENTORY change is needed for this slice: INVENTORY consumes an active reservation in the same
posting transaction when the movement's (`sourceModule`, `sourceDocumentId`, `sourceLineId`) equals the reservation's
(MOD-0173, ASSUMPTION-0173-15). MOD-0183 opens no reservation in v1, so its issue consumes none. Matching is an **exact text
comparison within the same SKU** (`"1"` does not match `"001"`), a reservation with an empty `sourceDocumentId` is never
matched, and only a movement that reduces `AVAILABLE` consumes one. A shipment reservation, if MOD-0183 ever opens one,
carries **no `expiresAt`**. Consuming an MVP-5 (MOD-0178) reservation needs `MovementRequest.reservationId` (W-5, MOD-0173
owner); r10 sends it for intake lines (§25.4, DL-6), and then the source-triple match is not used. "Release first, then issue" is not used.

**The dispatch attempt (F-1, F-2).** The shipment stores one `DispatchAttempt` at a time:

| Stored | Meaning |
|---|---|
| `n` | attempt number, 1 for the first attempt; it increases **only** when an attempt is closed as `Compensated` (all its posted lines reversed). A completed (`Dispatched`) attempt ends the dispatch; an `InProgress` or `CompensationFailed` attempt keeps its `n` |
| `state` | `InProgress` / `CompensationFailed` / `Compensated` / `Completed`; the wire shows it as `ShipmentDetail.dispatchState` (`None` when there is no open attempt, 3.4.0) |
| `occurredAt`, `transactionDate`, `postingDate` | from the command that opened the attempt; sent unchanged on every retry within the attempt |
| per line | the *sent* marker (r6), the full §23.1 request body as first sent, the issue `transactionId` and `lotId` when INVENTORY answered, the reversal dates and reversal `transactionId` when compensated |
| `leaseUntil` | the attempt's single-writer lease (request timeout + 30 s), renewed before each INVENTORY call |

- **One active attempt (F-2).** Opening or resuming an attempt is a conditional update on the shipment (`dispatchState` and
  `leaseUntil` checked in the filter). A dispatch command while another holds the lease → 409 `DISPATCH_IN_PROGRESS`
  (3.4.0); `Planned → Cancelled` and POD capture while an attempt is `InProgress` → 409 `DISPATCH_IN_PROGRESS`; any
  transition while `CompensationFailed` other than the exit below → 409 `DISPATCH_COMPENSATION_FAILED`.
- **Posting.** Each line is posted with its attempt key and the stored body. **A retry within the attempt resends the same
  request** (same key, same body, same dates): INVENTORY answers an already-processed request with
  `idempotentReplay: true`, which is success. A refused request is not stored by INVENTORY, so resending it re-runs its rules.
  `IDEMPOTENCY_KEY_REUSED` is an integrity fault (logged; the attempt is blocked like `CompensationFailed`), never a reason to
  post again. The command that meets it answers 500 `INTERNAL_ERROR` (like an INVENTORY 400). Every issue the attempt has
  recorded is still reversed; only the line behind that key stays open. **In v1 such
  an attempt stays blocked** (owner decision 2026-10-28): every exit answers 409 `DISPATCH_COMPENSATION_FAILED`, and the
  movement behind the key is investigated with the INVENTORY (MOD-0173) owner; an operator close action is a later revision.
- **Completion.** When every line has an issue `transactionId`, the shipment becomes `Dispatched`, the attempt `Completed`,
  the read-only `ShipmentDetail.stockIssued` becomes `true` (SHIPMENT-BUNDLE 3.4.0; `null` on a shipment with no dispatch
  attempt — e.g. one dispatched before DL-1 — which MOD-0186 uses as its pre-WP-P1 marker, r6),
  and the frozen `ShipmentDispatched` event is written in the same transaction (with receipt and central audit). MOD-0186
  reads the per-line issue of the **completed** attempt only.
- **Refusal → compensation (G3, F-3).** If a line is refused (422), every posted line of the attempt is reversed. The
  REVERSAL body is fixed:

  | Field | Value |
  |---|---|
  | `movementType` | `REVERSAL` |
  | `itemId`, `skuId`, `skuLevel`, `quantity`, `uomId` | equal to the original issue (stored request of that line) — INVENTORY checks the equality (`ReversalRules.cs:37-56`) |
  | `sourceModule` / `sourceType` | `MOD-0173` / `REVERSAL` |
  | `sourceDocumentId` | the original issue `transactionId` (a UUID) |
  | `documentGroupId` | shipment id |
  | `transactionDate` / `postingDate` | the moment compensation starts (server UTC), stored at the first reversal attempt and resent unchanged |
  | `idempotencyKey` / `Idempotency-Key` | `{shipmentId}:{lineNumber}:reversal:a{n}` |
  | `X-Legal-Entity-Id`, `X-Correlation-Id` | as §23.1 |
  | `restoreReservation` (r10, DL-6) | `true` **only when the stored issue body of that line carries `reservationId`**; otherwise not sent (§25.5 rule 1; late writer: §25.5 item 5) |
  | **not sent** | `lotId`, `serialIds` (`MovementRequestParser.cs:125-126`), every `from*` / `to*` field including the stock statuses (`MovementDirectionRules.cs:109-112`), `fefoBypassReason`, `sourceLineId`, `reservationId` (r10) — INVENTORY derives lot, location and direction from the original |

  **An INVENTORY 400 (`INVALID_REQUEST`) is never a business refusal (F-3):** it means our request is malformed. On an issue
  post the attempt is compensated as for a refusal and the command answers 500 with the correlation id; on a REVERSAL the
  attempt becomes `CompensationFailed`. Both are logged as integrity faults. A compensating REVERSAL restores the reservation
  its issue consumed (r10, §25.5 rule 1), so the next attempt can consume it again; an issue without reservation restores
  nothing. When all reversals are done → attempt `Compensated`, `n` increases, `dispatchState = None`, the shipment stays
  `Planned`, and the command answers 422 `INVENTORY_REFUSED` (§23.3).
- **Issue reversed by someone else (r4, review F-2).** Anyone holding `inventory.movements.create` can reverse our issue in
  INVENTORY under another key; our REVERSAL then answers 422 `ALREADY_REVERSED`. That line **counts as reversed** (the stock
  is already back); it is logged as an integrity fault and written to the shipment's audit record with the original
  `transactionId` (v1 central-audit interim, below). When the other lines are reversed, the attempt is `Compensated` — no `CompensationFailed` loop.
  During a dispatch (not a compensation) a line whose issue was reversed externally is still a posted line; the attempt is
  completed or compensated as usual.
- **Sent marker and fencing (r6, simpler — review F-1 / F-2 on r5).** The lease carries an id. Every call a **lease
  holder** makes to INVENTORY and every result it writes is conditional on the shipment still holding **this attempt `n` and
  this lease id**; the only call made without the lease is the late writer's REVERSAL below (review F-3). Before each post,
  the holder marks the line **sent** in the attempt (key and body), with that same condition. Consequences:
  - **Resend before compensating or completing.** Whoever holds the lease treats a *sent* line without a `transactionId`
    first: it resends the stored request with the same key — a replay returns the issue that a crashed or paused writer
    made, a 422 means nothing was posted. Only then does it complete the attempt or compensate it. So a crash after a 201
    leaves no unrecorded issue behind, and **no reconciliation job and no INVENTORY query are needed** (the r5 job and R-3
    are dropped).
  - **Late writer.** A writer whose lease expired and who got a 201 it cannot record re-reads the shipment and compares
    **its own attempt number** with the stored `n`: stored `n` equal and the attempt `Completed`, or `InProgress` and **not
    compensating** (no stored refusal, no reversal date, no reversed line) → it does nothing but log (the holder resends the same key and gets the same `transactionId`); stored `n` **greater**, or equal and
    `Compensated` / `CompensationFailed`, or `InProgress` and compensating (nobody resends its key) → it reverses its **unrecorded**
    issue (an issue the shipment already records is never reversed by a late writer, r7) with the
    §23.4 REVERSAL body and key `{shipmentId}:{lineNumber}:reversal:a{own n}` and logs an integrity fault. **r10 (K3 = A,
    §25.5 item 5):** that REVERSAL carries `restoreReservation: true` under rule 1 unless the re-read shipment has a
    `Completed` attempt.
  - **History.** The shipment keeps, per closed attempt, each line's issue and reversal `transactionId`s (an append-only
    list beside the current attempt), and the late writer's movements in a separate append-only late-write list, so an audit
    can trace every movement of the shipment; MOD-0186 reads only the
    `Completed` attempt.
  - **Residual risk, stated:** INVENTORY may still process a request after the writer's own HTTP timeout. The lease is
    longer than that timeout (request timeout + 30 s), and the holder's resend with the same key turns such a late post into a
    replay, so the window is the gap between INVENTORY's own processing and the lease; it is logged, not reconciled.
- **Order (r4, review F-5).** Lines are posted, and reversed, in the order they are stored on the shipment (create order),
  never sorted by `lineNumber` text.
- **Failed compensation and the exit (F-4).** If a REVERSAL itself fails, the attempt becomes `CompensationFailed`, the
  wire `status` stays `Planned` (the frozen lifecycle has no `Planned → Exception` arrow) and the command answers 409
  `DISPATCH_COMPENSATION_FAILED` with the affected lines. **Exit:** a user sends a transition to `Dispatched` or `Cancelled`.
  The service first resends the sent issues without a `transactionId` (same keys), then the attempt's open reversals (same
  keys, same stored reversal dates). If all succeed, the attempt
  is `Compensated`, `n` increases, and only then is the requested transition carried out — `Cancelled` cancels; `Dispatched`
  opens attempt `n + 1` with this command's `occurredAt`. If a reversal fails again, nothing else happens and the answer is
  409 `DISPATCH_COMPENSATION_FAILED`. The exit is therefore the existing transition command, with no new endpoint (F-4):
  permission `supplychain.shipments.dispatch` for `Dispatched` and `supplychain.shipments.cancel` for `Cancelled`, both plus
  `inventory.movements.create` for the reversals; the Shipments screen shows the `CompensationFailed` label and the two
  existing actions only to a user who holds the permission (UAS-001); the reversal `transactionId`s and the outcome are
  written to the shipment's audit record (v1 central-audit interim, below).
- **Central audit of failed outcomes — v1 interim (owner decision 2026-10-28, r7).** The shared central-audit behaviour
  (BuildingBlocks BL-501, AUD-001) records only successful commands and has no details field, so the outcomes of a
  compensation (`Compensated` → 422 / 500, `CompensationFailed` → 409), `ALREADY_REVERSED` with the original
  `transactionId`, the exit's reversal ids and the late writer's reversals are written, **in the same Mongo transaction as the
  outcome**, to the shipment's in-product audit (`sce_shipment_audit`, operation `dispatch-attempt`) and to the shipment record
  (closed attempts in the attempt history, the open or blocked attempt in place, the late writer's movements in the late-write
  list). A successful completion (`Dispatched`) is in the central audit as before. Recording failed outcomes
  centrally needs a BuildingBlocks / Platform change owned elsewhere (XMC-001); it is requested separately and is not a v1
  gate.
- **After `Dispatched` (F-11).** `Dispatched → Exception → Cancelled` and every later transition post nothing and reverse
  nothing: the stock issue stands, and goods that come back return through MOD-0186 (§34, `CUSTOMER_RETURN` into
  quarantine).
- **MVP-5 reservations (F-10).** When MVP-5 S2 opens MOD-0178 reservations, the issue must name them
  (`MovementRequest.reservationId`, added by the MOD-0173 owner, W-5); that is a new MOD-0183 revision and a **dependency of
  MVP-5 S2 going live** — until then an MVP-5 reservation stays open and may make the issue fail the AVAILABLE − Reserved
  check.
- **Crash and resume.** Resume happens only on a user action (the caller's token is needed): a dispatch command after the
  lease expired takes the lease and resumes the same attempt. A background job may only flag attempts whose lease expired; it
  posts and reverses nothing.

### 23.5 Acceptance

| AC | Measurable acceptance |
|---|---|
| S23-1 | One-line shipment dispatched → one `GOODS_ISSUE_SALES` with the §23.1 fields and `X-Legal-Entity-Id` = the shipment's LE; AVAILABLE falls by the quantity (MVP-1 live tour "Dispatched → stok düştü") |
| S23-2 | Lot under recall → 422 `INVENTORY_REFUSED` / `LOT_UNDER_RECALL`, shipment not `Dispatched`, no event (live tour "recall altındaki lot → sevkiyat reddedildi") |
| S23-3 | Replaying the dispatch command (same `Idempotency-Key`) posts no second movement and no second event |
| S23-4 | INVENTORY unavailable (its own 503, definite) → 503, no state change before the first post; an ambiguous answer on the first post (a 503 without INVENTORY's envelope, 500, 502, 504, a timeout) → 503, line *sent*, attempt `InProgress`, while INVENTORY's enveloped 503 and 401 leave no attempt (r7; sabotage: counting the envelope-less 503 as definite turns it red); INVENTORY 403 → 403 `INVALID_REQUEST`, never 503; sabotage: dropping `X-Legal-Entity-Id` makes the test red (INVENTORY `CROSS_LE_FORBIDDEN`) |
| S23-5 | A line without `skuLevel` → 422 `SHIPMENT_LINE_STOCK_INCOMPLETE`, INVENTORY not called; a lot-tracked line without `lotId` → INVENTORY `LOT_REQUIRED` → 422 `INVENTORY_REFUSED`, posted lines compensated |
| S23-6 | Cross-tenant / cross-LE shipment id → 404, no movement |
| S23-7 | Every `inventoryCode`, the module codes `INVENTORY_REFUSED`, `SHIPMENT_LINE_STOCK_INCOMPLETE`, `DISPATCH_IN_PROGRESS`, `DISPATCH_COMPENSATION_FAILED`, `DEPENDENCY_UNAVAILABLE`, and the `dispatchState` labels (`InProgress`, `CompensationFailed`) have a non-empty text in all 7 languages of `ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (parity measured by MATCH count); the screen never falls back to the generic `validationError` text for them (F-9) |
| S23-8 | Three-line dispatch, line 2 refused → line 1 reversed with key `…:1:reversal:a1` and the §23.4 body; attempt `Compensated`, `n = 2`; shipment `Planned`; no event |
| S23-9 | Crash between line 1 and line 2, user retry after the lease → line 1 resent with key `…:dispatch:a1` and the stored body answers `idempotentReplay: true`, line 2 posted, `Dispatched` once |
| S23-20 | **403 during compensation (r5 rule, review F-3):** an INVENTORY 403 on a REVERSAL → attempt `CompensationFailed`, the command answers 409 `DISPATCH_COMPENSATION_FAILED` (not 403) |
| S23-10 | Compensating REVERSAL fails → `CompensationFailed`, transitions and POD 409 `DISPATCH_COMPENSATION_FAILED`; exit by `Cancelled` and by `Dispatched` both resend the reversals first; `Dispatched` then opens attempt 2 with keys `…:a2` |
| S23-11 | Stored dates are resent within an attempt; a forced date change in a test shows `IDEMPOTENCY_KEY_REUSED` handled as an integrity fault: the command answers 500, every recorded issue is reversed, the attempt stays `CompensationFailed` and every exit answers 409 (r7) |
| S23-21 | **Failed outcomes audited (r7):** each of `Compensated` (422 / 500), `CompensationFailed` (409), `ALREADY_REVERSED` and a late-writer reversal writes one `dispatch-attempt` row to `sce_shipment_audit` in the same transaction as the outcome; sabotage: moving the write out of the transaction, or dropping it, turns the test red |
| S23-12 | A background job never posts or reverses; it only flags an expired lease |
| S23-18 | **Fencing (review F-1, r6; (f) r7):** (f) a late 201 arrives while its attempt is `InProgress` and compensating → the late writer reverses it, net stock unchanged (sabotage: dropping the compensating condition turns it red). (d) a1 compensated, a2 `Dispatched`, then A wakes with an a1 201 for line 2 → stored `n` (2) is greater → A reverses it with `…:2:reversal:a1`; net stock −(sum of lines). (e) A crashes after a 201 while a1 is `InProgress` → B, holding the lease, resends the *sent* line → replay, recorded. Earlier cases:  (a) A gets 201 `T2` for line 2 and pauses; B takes the lease, resends `…:2:dispatch:a1` → replay `T2`, records it, completes `Dispatched`; A wakes → **does not reverse**, AVAILABLE net −(sum of lines). (b) A's attempt was compensated while it paused → A reverses its unrecorded issue with `…:3:reversal:a1`, net stock unchanged. (c) A crashes after its 201 → B resends the *sent* line before compensating. Sabotage: reversing in case (a), or dropping the lease-id condition, makes the test red |
| S23-19 | **External reversal (review F-2):** line 1's issue is reversed in INVENTORY by a user, then line 2 is refused → our REVERSAL of line 1 answers `ALREADY_REVERSED`, counted as reversed, attempt `Compensated`, no `CompensationFailed` loop |
| S23-17 | REVERSAL body: only the §23.4 fields, and `restoreReservation` under §25.5 rule 1 (r10), are sent; sabotage: adding `lotId` or a `from*` field makes the compensation test red (INVENTORY 400), and a 400 is handled as an integrity fault |
| S23-13 | Compensation retried after a crash → each REVERSAL resent with its `…:reversal:a{n}` key and stored dates → `idempotentReplay: true`, no `ALREADY_REVERSED`, no second reversal |
| S23-14 | **Re-dispatch after compensation (F-1):** after S23-8 the cause is removed and the shipment is dispatched again → three new issues with keys `…:a2`, three new `transactionId`s different from attempt 1, AVAILABLE net −(sum of lines); none answered by replay |
| S23-15 | **One active attempt (F-2):** two concurrent dispatch commands → one proceeds, the other 409 `DISPATCH_IN_PROGRESS`; `Cancelled` and POD during `InProgress` → 409 `DISPATCH_IN_PROGRESS`; never two attempts |
| S23-16 | **Joint scenario with MOD-0186 (R34-8):** partial dispatch → compensation → re-dispatch → partial return → retry, with the movement ids and net stock checked after each step (MOD-0186 §34.3) |

Each rule gets a sabotage proof; the full SupplyChain test assembly runs unfiltered; MDM and INVENTORY consumer tests and the
MVP-1 CT's live tours are the acceptance.

## 24. Screen slice B

> **Draft revision r9 — not approved.** Owner decisions K1, K3 and K4 (K1 corrected 2026-11-03), and the MVP-1 CT's answer on
> customer identity (MOD-0177 owner, 2026-11-03, accepted by Natig K1 the same day), both in
> `docs/records/decisions/2026-11/mvp6-screens-and-return-approval-owner-decisions-2026-11-02.md`. r9 replaces r8's "the account
> id goes into `shipToReference`, SHIPMENT-BUNDLE does not change" with a separate `customerRef` field (SHIPMENT-BUNDLE 3.5.0);
> what changed is listed in 24.10. Needs CT-APR-02 and a CT-APR-01 row before any code. Facts below are measured on `main` `49012bd7b` unless marked. Slice A is PR `bestepullukcu-alt/ERP-vNext#355`
> (branch `feature/sce/mvp6-screen-fixes-a-01`, `1ca0e36cc`); this section is written on top of it. Whether #355 is merged is **not
> measured** (no `gh` here); slice B starts only after it is on `main`. When approved, this section replaces the "Exact form fields"
> table and the Compact paragraph's field count in section "Frontend File Contract". Dispatch stays permission-based (K2): no workflow here.

### 24.1 Sender and recipient (K1)

- **Sender:** the company of the session. The create form shows it read-only from the shared company selector of slice A (`CompanySelection`). The form's own `formLegalEntity` select goes away; changing company happens only in the shared selector. It still rides the query, never the body (R-2).
- **Recipient (customer):** a MOD-0149 CRM account. Its id goes into a **separate field, `customerRef`** (SHIPMENT-BUNDLE 3.5.0, additive; 24.7 item 3), never into `shipToReference`. Value: `Account.Id` as a Guid in "D" format, lower case; every consumer compares it case-insensitively. Reason (MVP-1 CT, 2026-11-03): one field never carries two meanings, and a new id cannot be confused with the free text already stored in `shipToReference`.
- **Delivery destination:** `shipToReference` keeps its meaning, the delivery destination. **Decided (OD-183-4, Natig K1, 2026-11-03):** the create adapter writes into it the chosen account's address as one text. **Rule (CT kararı 2026-11-03):** take the four fields in the order CRM lists them in `AccountDetailDto` — `CountryRef`, `CityRef`, `DistrictRef`, `AddressLine` (`services/Diten.CrmService/src/Diten.CrmService.Application/Features/Account/AccountModels.cs:54-57`) —, trim each, drop the empty ones, join the rest with `", "`. The contract sets no maximum length on `shipToReference` (3.4.0 and 3.5.0; `CreateShipmentValidator.cs:12` checks only `NotEmpty`), so nothing is cut. **All four empty → the MVC adapter refuses the create with 400 `CUSTOMER_ADDRESS_MISSING`**, localized in 7 languages, nothing sent: never an empty or invented destination. The text is stored on the shipment, never logged, and never used as a customer key.
- **Picker:** new adapter GET `/SupplyChain/Shipments/api/customers?search=&page=` → `GET /api/crm/accounts` (`search`, `page`, `pageSize`, `status`, measured from `AccountController.cs`). The list shows `AccountName` and `AccountCode`: `AccountListItemDto` carries no `AddressLine` or `CityRef`, so the address shows right after the choice (next item) and the user confirms name and address together before saving. Whether the list itself must show the address is open with MVP-1 (OD-183-5); this is the default until they answer. No GUID is shown in the list, the field or anywhere on the form; the id rides to `customerRef` behind the scenes. Display gate: `supplychain.shipments.create` + `crm.account.read`. A user without `crm.account.read` sees a disabled field with a localized reason, and cannot create.
- **Address:** after a choice, the adapter reads `GET /api/crm/accounts/{id:guid}` (`crm.account.read`) and v1 shows the account's single address (`AddressLine`, `CityRef`, `DistrictRef`, `CountryRef`) read-only. No delivery-address list. The reference fields show as stored; no display-name source is added for them.
- **Contractless, measured use (MVP-1 CT, 2026-11-03).** CRM's list and by-id reads have no contract today (open item 1). Until the CRM owner decides, this measured use is accepted on two conditions: to the browser only name, code and the four address fields; nothing read from CRM appears in any log line (no name, code, address, person, phone or e-mail). When the contracted endpoint opens, the adapters switch to it (open item 5).
- **Projection.** `AccountDetailDto` also holds the responsible person's name, phone and e-mail, notes, coordinates and logo. Every CRM adapter here returns only name, code and the four address fields to the browser, and logs none of them.
- **Scope:** `Account.cs` has no `LegalEntityId`, so a CRM account is tenant-wide and a picker result is not company-filtered. Tenant isolation is CRM's.
- **Intercompany shipment:** out of v1; needs a separate decision.
- **Validation:** the service never calls CRM. **It checks the format (CT kararı 2026-11-03):** the 3.5.0 `CustomerRef` schema carries the lower-case Guid "D" `pattern`, `CreateShipmentValidator` checks it, and a mismatch answers 400 `INVALID_REQUEST`, the code the service already uses for a malformed field (`ValidationBehavior.cs:11`); a matching value is stored as given. So no free text, name or e-mail can be stored as `customerRef` through the API. Screens never show a `customerRef` that is not a lower-case Guid as a name: they show the localized "not found" text, with no CRM call. The MVC create adapter also checks it: the value must parse as a Guid in lower-case "D" format, and `GET /api/crm/accounts/{id:guid}` with the caller's token (the read already measured for the address) must answer 200. A missing or malformed value, or a CRM 404 (including another tenant's id) → 400 `INVALID_CUSTOMER_ACCOUNT`, localized, nothing sent; an account whose four address fields are all empty → 400 `CUSTOMER_ADDRESS_MISSING` (above). Adapter error list of this form: `INVALID_CUSTOMER_ACCOUNT`, `CUSTOMER_ADDRESS_MISSING`. A CRM 403 → 403; CRM unreachable → 503, nothing sent. A caller that goes straight to `createShipment` gets only the service's format check, not the CRM check; it may omit `customerRef`, and readers then keep their earlier rule (below).

**Open items on MOD-0149:**

1. **No frozen contract for these reads.** `docs/analysis/contracts` has no frozen CRM contract. A **draft** exists: CRM-ACCOUNT-LOOKUP 1.0.0 (`docs/analysis/contracts/drafts/crm-account-lookup-validation-v1.0-proposal.md`, `x-status: DRAFT`, consumer MOD-0120 only), whose U-1 `GET /api/crm/accounts/{accountId:guid}/lookup-validation` answers name, code and status by id. It has no list and no address, so the picker and the address read stay on `AccountController.cs` and `AccountModels.cs` as measured. A change there can break the picker silently. Owner: CRM / MOD-0149 owner.
2. **TRM-09.** The registry row says `reserved / planned`, the pack `ready-for-dev`. Resolved by its owner; this module does not touch it.
3. **`accountType` filter.** Which account types count as a customer is **not decided**: proposal, no filter in v1 beyond `status`. `Active` as the status value is **not measured**.
4. **Permission.** `crm.account.read` is in no SupplyChain role template; the tenant grants it (BL-652 interim path, as `inventory.movements.create`).
5. **Switch to the contracted endpoint.** When CRM opens a contracted list / address / by-id endpoint, the three adapters (picker, address, name) move to it and the contractless use above ends. Owner: CRM / MOD-0149 owner. Not a DL-3 or DL-4 gate.
6. **MOD-0177 in the CRM-ACCOUNT-LOOKUP consumer table.** MOD-0177 is to be added as a consumer of U-1. That is MVP-1's and CRM's item, not this module's; this pack does not edit the draft contract.
7. **MOD-0177 FU on `main` — merge gate of DL-3 (CT kararı 2026-11-03).** Owner: MVP-1 CT. MOD-0183 DL-3 does not merge before the MOD-0177 FU is on `main` (below, "Effect on other readers"; SB-24).

**Effect on other readers:**

- **Old records:** `shipToReference` values already stored (free text, or `warehouse-outbound:{id}:ship-to` from the intake mapper) are not rewritten, and no `customerRef` is back-filled for them. A shipment without `customerRef` shows on list and details marked "old record", with its `shipToReference` as stored and no CRM call (SB-11, SB-19).
- **MOD-0177 recall (XMC-001, MOD-0177 is not changed here).** Rule given by the MOD-0177 owner (MVP-1 CT, 2026-11-03): when `customerRef` is set it is the customer key; when it is empty, today's order stays (`shipToReference`, then `"DOC:" + sourceDocumentId`). MOD-0177 resolves name and code with CRM-ACCOUNT-LOOKUP 1.0.0 U-1 (draft, open item 1); a deleted account keeps its id and shows the name "not found". MOD-0177 reads `getShipment`, whose `ShipmentDetail` carries `customerRef` from 3.5.0 (it inherits `ShipmentSummary`). The change in MOD-0177 is a small MOD-0177 FU that MVP-1 opens once it sees the 3.5.0 draft (`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.5.0-PROPOSAL.md`).
  **Merge gate (CT kararı 2026-11-03).** Until that FU is on `main`, MOD-0177 keeps keying on `shipToReference` (`RecallTraceEngine.cs:375`) and would key new shipments on their address text, and a case keeps the value read at trace time (`CaseDetailReadHandlers.cs:15`). So **MOD-0183 DL-3 does not merge before the MOD-0177 FU is on `main`** (CT kararı 2026-11-03; it replaces the earlier "may merge, no release ships it" wording, which no mechanism could enforce once the code was on `main`). The gate covers the whole DL-3 change, including the service side of SHIPMENT-BUNDLE 3.5.0 (the `customerRef` pattern, the summary fields, search); MOD-0186 DL-3 and DL-4, which depend on 3.5.0, therefore wait too. The window between DL-3 and the FU cannot open: it is closed by this gate, not accepted as a limit. Owner of the FU: MVP-1 CT; owner of the gate: MVP-6 CT (SB-24).
  **The r8 DL-3 precondition is closed.** r8 required a written answer from the MOD-0177 owner before DL-3. The MVP-1 CT's answer of 2026-11-03, accepted by Natig (K1) the same day and recorded in the decision record above (section "2026-11-03 — MVP-1 CT answer on customer identity (MOD-0177)"), is that answer.
- **Same customer on two rows (SB-19) — accepted limit.** In recall, an old-key row (free text, or `warehouse-outbound:…:ship-to`) and a new `customerRef` row of the same customer stay two rows. Nothing merges them automatically, and no lookup links an old key to an account id by a guessed match. Screens show the old-key row separately, marked "old record".
- **MOD-0186** reads the customer through the same display rule: its eligible-shipment picker uses `ShipmentSummary.customerRef`, and a return carries its own read-only copy (MOD-0186 section "Contract changes needed", item 6).

### 24.2 Golden Compact form

Today's form asks the user for internal references. After this revision the form is:

| Card | Field | Control | Sent as |
|---|---|---|---|
| Source and destination | Source document | text | `sourceDocumentId` |
| | Warehouse | picker: `GET /api/locations/search`, `search`, `type=Warehouse`, `status=Active` | `warehouseReferenceId` |
| | Customer | picker (24.1): name and code in the list, address shown read-only after the choice | `customerRef` (account id); `shipToReference` = the account's address as one text (24.1, OD-183-4 decided) |
| Schedule | Planned ship at | flatpickr | `plannedShipAt` |
| | Planned deliver at | flatpickr | `plannedDeliverAt` |
| Lines (sub-table) | Product / SKU | picker: `GET /api/product-master/stockable-items?q=`, showing `name` and `canonicalCode` | `itemId`, `skuId`, `skuLevel` |
| | Lot | picker: `GET /api/trace/lots?skuId=&q=`; empty for a line without lots | `lotId` |
| | From location | tree picker from the chosen warehouse, below | `fromLocationId` |
| | Quantity | text, decimal string | `quantity` |
| | FEFO bypass reason | textarea, shown only after `FEFO_BYPASS_REASON_REQUIRED` or `FEFO_ORDER_VIOLATION` | `fefoBypassReason` |

- **Field count:** 5 header + 5 per line = **10**, more than 8, so Compact stands (`form_field_count: 10`). `_Form.cshtml` and `Details.cshtml` keep the same card map.
- **Not asked any more:** `sourceModule` and `sourceType` (the MVC adapter sends `MOD-0183` / `MANUAL`, OD-183-3, decided), `lineNumber` (assigned in order, `1, 2, 3`, read-only), `uomId` (read-only from the chosen SKU), `inventoryReferenceId` (unused in v1, section "What is posted").
- `lotId`: a lot-tracked SKU without a lot is refused by INVENTORY as today (`LOT_REQUIRED`); the form does not decide lot tracking.
- Location pickers use `/search` because `GET /api/locations` accepts only `type`, `parentId`, `legalEntityId`. The company comes from `LocationRepository.Scope()`; `inventory.locations.read` is required.
- **Tree picker.** `parentId` returns direct children only (`LocationRepository`), and the contract has no ancestor filter, so the contract does not change. The picker opens the tree one layer at a time with `GET /api/locations/search`, `parentId` = the opened node, `status=Active`, **without** `isStockable`, so non-stockable parents stay visible: Warehouse → StorageLocation → Zone → Bin, or StorageLocation → Bin (`LocationHierarchyRules`, K-01). Only a node with `isStockable = true` can be chosen; a StorageLocation may be both chosen and opened. `search` narrows the open layer only.
- Pickers: same adapter rule as MOD-0186: same-origin MVC, no GUID as a label, a stale response never fills a changed field; changing warehouse clears From location, changing SKU clears Lot.
- Required parity: validator, view model, Razor `required`, label star and the required-fields tracker agree. `Models/SupplyChain/Shipments/ShipmentViewModels.cs` changes accordingly.
- **PRODUCT-MASTER is `1.1.0-draft.16`, not frozen.** Section "Dependencies" keeps its row "a later MOD-0183 revision after the contract is frozen". This picker uses that read for selection, and the service still does not validate products. The read is accepted before G6 for display and selection only; field names are bound at Phase 1.5 (OD-183-2, decided).
- `Edit.cshtml` stays absent: the contract has no update operation.

### 24.3 Golden Compact list

- `data_mode: server` goes into the front matter. Today `index.js` builds its own paged calls.
- Columns: shipment number, source document, **customer name and code** (from `customerRef`), **warehouse name**, localized status, planned ship, planned delivery, details link. No GUID column. A row without `customerRef` shows "old record" and its `shipToReference` as stored (SB-11, SB-19).
- `queryShipments` accepts `status`, `sourceDocumentId`, `page`, `pageSize` only in 3.4.0. Golden server mode needs `search`, `orderBy`, `orderDir`, `filteredTotal`, so DL-4 waits for 24.7 items 1 and 2. `ShipmentSummary` has no `shipToReference`, `warehouseReferenceId` or `customerRef` in 3.4.0 (`ShipmentProjection.Summary`), so the name columns need items 2 and 3. All three items are in SHIPMENT-BUNDLE 3.5.0, which DL-3 applies with its code (Repo Scope, §24 DL-3 exception); DL-4 therefore starts after DL-3. `search` matches shipment number and source document only: names are not stored, so a customer name is not searchable.
- Filter: status as Select2, source document as text, company from the shared selector.
- `verify_datatable_page.py --reference compact` fails today on checkbox, bulk bar, bulk endpoint, bulk delete, reload-with-toast, clear-selection and `window.API` rows. The contract has no delete or bulk operation, so those rows are **declared exceptions**, run and recorded only. The rest must pass.
- Status names are localized here, closing open item 4 of section "Frontend File Contract". The note length mismatch (open item 3) is closed in the same slice: UI 1000, as the server.

### 24.4 Names instead of GUIDs and the line sub-table

- **Read-time resolution.** Names are not stored on the shipment; 3.5.0 adds only the `customerRef` key. The MVC adapters resolve names for the page: warehouse and location from `/api/locations/{id}`, customer name and code from `GET /api/crm/accounts/{id:guid}` with `customerRef` (projected to name and code; no CRM call for a row without `customerRef`), SKU through `POST /api/product-master/skus/bulk-read` (`name`, `canonicalCode`), lot through `/api/trace/lots/{lotId}`.
- **Cost.** `pageSize` default 50 and `AccountController` has no bulk read: per-request de-duplication, bounded concurrency, no cross-request cache across tenants. Latency is measured in the slice's evidence.
- **Failure.** A failed or denied name read shows a localized "name unavailable" text and the reference in a small LTR block. The page never fails for it, and it never shows a blank. **Exception (r9):** for the customer the reference is not shown, because it is an id: the cell shows only the localized "name unavailable" text.
- **Changed master data.** Names are current, not historic: a renamed customer shows the new name on an old shipment (OD-183-1, decided). A deleted account keeps its `customerRef`; the screen shows a localized "not found" name, never the id.
- **Details page:** the summary card shows customer name and code, the delivery destination (`shipToReference` as stored), warehouse name, company. No GUID is a label; a shipment without `customerRef` is marked "old record". **Lines sub-table:** line, product / SKU name and code (one pair: `BulkSkuReadItem.name` already names the product, and bulk-read has no separate product code), lot number, from location name, quantity, UoM, FEFO reason. `issueTransactionId` is not a column. A pre-existing line with an unresolved reference shows it as stored (r11: replaced by §26.3 — no reference is shown; only the localized "name unavailable" text).

### 24.5 Warehouse intake: FU-0178-MVP6

> **r10:** superseded by §25 (mapping 25.1, whitelist 25.2, user-triggered intake 25.3, `reservationId` 25.4, Item 25.6); the
> customer row is decided by R10-6 (§25.3). The r9 text below is kept as history.

The automatic intake stays off (section "Warehouse provenance snapshot — obligations", obligation 2). This revision writes no field list and no mapping. They are bound to **FU-0178-MVP6** (MOD-0178, section "Follow-up Items"), whose answers to Q-M6-1…9 are open:

| Work | Bound to |
|---|---|
| The whitelist of obligation 3: which `OutboundShipment` / `OutboundLine` fields persist. Known input: `shipTo` is dropped; the hash stays | FU-0178-MVP6, with Q-M6-1 (location and `lotId` absent from the frozen outbound line, only `lotNumber`) |
| Customer on an intake shipment. `WarehouseShipmentMapper` writes `warehouse-outbound:{id}:ship-to` into `shipToReference` and sets no `customerRef` | FU-0178-MVP6; K1 and `customerRef` cover the manual form only until that mapping is written |
| Reservation on the line, `fromLocationId`, FEFO, dispatch signal, cancellation, token, `outboundId` mapping | FU-0178-MVP6, Q-M6-2…9 |
| `Item` level in the reader's `SkuLevels` (Q-M6-6) | FU-0178-MVP6 and the tour measurement of `GOODS_ISSUE_SALES` with `skuLevel = Item` |

MOD-0178's pack is not changed by this revision.

### 24.6 Open item: `restoreReservation` and K3

> **r10: closed by §25.5.** MOD-0173-FU03 r5 approved (CT-APR-01, GMG-ERP, 2026-11-11); its r5 text (§8.3.1, Q-09 = A) was read
> on `main` `3b42f0005`, so the "not readable" point below no longer applies. The five changes listed below are made in §23.4,
> §23.5 S23-17 and §25.5; acceptance IR-11, IR-12, IR-13. The r9 text below is kept as history.

**Open; effective only with the approval of MOD-0173-FU03.** No text of section "Reservations attempts and compensation" changes until then.

- K3 (Q-09): the correcting REVERSAL of a late dispatch record sends `restoreReservation: true`; it does not send it when the shipment has a `Dispatched` attempt.
- FU03 r4 (`d9c378d4e`, not approved) is reported by the MVP-6 CT as leaving Q-09 to MVP-6, with Natig choosing option A. That commit was **not readable** in this checkout, so its text is **not measured**. The readable r3 (`d4176fbee`) says the late-writer correction does **not** send the field; the CT states that r3 wording is out of date. The approval step must read r4.
- When FU03 is approved, a revision of this pack must: add `restoreReservation` to the REVERSAL table and its "not sent" row; extend S23-17, whose rule "only the §23.4 fields are sent" otherwise refuses it; update "A reversed issue does not restore a reservation it consumed"; state the compensation case from FU03; add acceptance for both K3 branches. It requires INVENTORY 1.7.0, not 1.5.0.
- MOD-0183 opens no reservation in v1, so the field has no effect on v1 issues.

### 24.7 Contract changes needed (SHIPMENT-BUNDLE; no contract file is touched here)

All five items form **SHIPMENT-BUNDLE 3.5.0** (3.4.0 → 3.5.0, additive only; single writer MVP-6 CT). Sequencing (Natig K1,
2026-11-03): the whole of 3.5.0 lands with MOD-0183 DL-3; MOD-0183 DL-4 and MOD-0186 DL-3 / DL-4 start after it. Proposal:
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.5.0-PROPOSAL.md`; patch: `SHIPMENT-BUNDLE-3.5.0.patch` in the same
folder (`git apply --check` passes against the contract at 3.4.0). The patch is applied by the DL-3 code change (Repo Scope, §24
DL-3 exception), as 3.4.0 was by DL-1. r8 said "DL-3 and K1 need none"; with `customerRef` (MVP-1 CT, 2026-11-03) DL-3 needs item 3.

| # | Change | For |
|---|---|---|
| 1 | `queryShipments`: optional `search` (shipment number and source document only), `orderBy`, `orderDir`; `ShipmentListResponse.filteredTotal` | DL-4; MOD-0186 DL-3 |
| 2 | `ShipmentSummary`: `shipToReference`, `warehouseReferenceId` in the list response (absent in 3.4.0) | DL-4; MOD-0186 DL-3 |
| 3 | New schema `CustomerRef` (nullable string with a lower-case Guid "D" `pattern`; `Account.Id`; compared case-insensitively; the service checks the pattern and never calls CRM). `CreateShipmentCommand.customerRef` (optional) and `ShipmentSummary.customerRef` (so also `ShipmentDetail` and the list). `shipToReference` keeps its type and its meaning, the delivery destination; only its description says it carries no customer identity | DL-3; DL-4; MOD-0186 DL-3; MOD-0177 FU (MVP-1) |
| 4 | `ReturnSummary.customerRef`, read-only, the same `CustomerRef` (so also `ReturnResponse` and the return list); filled by MOD-0186 | MOD-0186 DL-4 |
| 5 | MOD-0186 section "Contract changes needed" item 1 only (Natig K1, 2026-11-03: `getReturn` joins 3.5.0): `GET /returns/{returnId}` `getReturn` and `ReturnDetail` (`reasonCode`, `createdAt`, `lines[]`; no authorization or workflow field); statuses 200, 400, 401, 403, 404, 500, 503, as `queryReturns`. Declared here with `x-served-from: MOD-0186 DL-4`, because the contract lands with this module's DL-3 before MOD-0186 serves it. The DL-5 items (submit, workflow fields, codes) are not in 3.5.0 | MOD-0186 DL-4 |

Not changed by 3.5.0: `ShipmentResponse` (the create acknowledgement carries no header field today), every event payload, every
Shipments path, status code and error code, the shipment lifecycle. The MVC adapter codes `INVALID_CUSTOMER_ACCOUNT` and `CUSTOMER_ADDRESS_MISSING` are not wire codes.

### 24.8 Follow-ups and open decisions

- **SHP record code:** `SHP-{id:N}` today (`CreateShipmentHandler.cs`, `49012bd7b`) while the contract's example shows `SHP-2026-000001`, and RCS-001's table has no `SHP` row. A separate FU after MOD-0040-FU02, not on `main`. No identity is minted here.
- **OD-183-1** Current name versus name at shipment time on old shipments (24.4): **decided** (Natig, 2026-11-03): current name.
- **OD-183-2** Using PRODUCT-MASTER draft reads in the picker before G6 (24.2): **decided** (Natig, 2026-11-03): accepted for display and selection only.
- **OD-183-3** `sourceModule` / `sourceType` values of a hand-made shipment (24.2): **decided** (Natig, 2026-11-03): `MOD-0183` / `MANUAL`.
- **Customer identity (24.1):** **decided** (MVP-1 CT as MOD-0177 owner, 2026-11-03; accepted by Natig K1 the same day): separate `customerRef`, SHIPMENT-BUNDLE 3.5.0; no GUID on screen; contractless measured CRM use until CRM decides; MOD-0177 keeps its fallback order; SB-19 is an accepted limit; MVP-1 opens a small MOD-0177 FU after seeing the 3.5.0 draft.
- **OD-183-4** What the create adapter writes into `shipToReference` now that it carries no customer identity (24.1): **decided** (Natig K1, 2026-11-03; decision record section "2026-11-03 — MVP-1 CT answer on customer identity (MOD-0177)"): the chosen account's address as one text.
- **OD-183-5** Must the customer picker list itself show the address (decision point 2 says "name + address"; CRM's list carries no address)? **Open, owner MVP-1 CT.** Default until answered: name and code in the list, address after the choice (24.1).
- **MOD-0177 FU on `main` as the DL-3 merge gate** (24.1 open item 7; covers all of DL-3 including the 3.5.0 service side, so MOD-0186 DL-3 / DL-4 wait too): **open**, owner MVP-1 CT (FU), MVP-6 CT (gate; CT kararı 2026-11-03).
- **CRM contract switch** (24.1 open item 5): **open**, owner CRM / MOD-0149 owner.
- **MOD-0177 as a CRM-ACCOUNT-LOOKUP consumer** (24.1 open item 6): **open**, owner MVP-1 CT and CRM; recorded here only.
- **Plan mapping:** the plan file is not in the repository; no plan identity is written for the new slices. Whether they add a new plan MVP (which would require an FU) is asked of the planning side.

### 24.9 Acceptance, tests and sabotage

Tests live in `frontend/Diten.Web.Tests/` (`Forms/ShipmentFormContractTests.cs`, `Controllers/SupplyChainShipmentsControllerTests.cs`, `JavaScript/ShipmentIndexBehaviorTests.cs`, `JavaScript/ShipmentDetailActionTests.cs`). Each row gets a test on production code; a row with a sabotage is red when that sabotage is applied.

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| SB-1 | Create form shows the session company read-only; the query carries it, the body never does; changing it in the shared selector changes the request | Sending the company in the body turns it red |
| SB-2 | Customer picker lists CRM accounts by name and code; choosing one shows the address and sends the account id, lower-case Guid "D", as `customerRef`; `shipToReference` carries the delivery destination (24.1), never the id; the wire body is valid against SHIPMENT-BUNDLE 3.5.0 | Sending the id in `shipToReference`, or the name in `customerRef`, turns it red |
| SB-2a | Create adapter with a missing `customerRef`, free text, an upper-case or otherwise malformed id, or another tenant's id (CRM 404) → 400 `INVALID_CUSTOMER_ACCOUNT`, no `createShipment` call; CRM 503 → 503, no call. The service stores `customerRef` as given and makes no CRM call | Removing the adapter's CRM read, or adding a CRM client to the service, turns it red |
| SB-3 | Without `crm.account.read`: field disabled with a localized reason, no CRM request, no create | Sending the CRM request anyway turns it red |
| SB-4 | After a choice the address comes from the by-id read and is shown read-only; v1 offers no address choice. The adapter's JSON holds only name, code and the four address fields: no person, phone, e-mail, notes, coordinates or logo | Returning the raw `AccountDetailDto` turns it red |
| SB-5 | Form field set equals the 24.2 table; `sourceModule`, `sourceType`, `lineNumber`, `uomId`, `inventoryReferenceId` are not user inputs; the adapter sends `MOD-0183` / `MANUAL`; `form_field_count` matches | Re-adding `inventoryReferenceId` fails `ShipmentFormContractTests` |
| SB-6 | Line numbers are assigned in order and stay unique after a line is removed | Numbering by index after removal without renumbering turns it red |
| SB-7 | Location pickers call `/api/locations/search`; an Inactive place is not offered; against the real INVENTORY query a Bin under Zone under StorageLocation can be reached and chosen while the Zone cannot be chosen, and a Bin directly under a StorageLocation is reached too. Changing warehouse clears From location; changing SKU clears Lot and UoM; a stale response never fills a changed field | Removing the clear, or sending `isStockable=true` on the layers, turns it red |
| SB-8 | `fefoBypassReason` appears only after the FEFO refusal codes and is sent unchanged | Showing it always turns it red |
| SB-9 | List shows customer name and code (from `customerRef`), warehouse name and localized status; no GUID in any cell except the shipment number until the SHP follow-up; `data_mode: server` is declared in pack, table and `createList` alike | Rendering `customerRef` raw for a resolved row turns it red |
| SB-10 | A failed or denied name read: page loads, localized "name unavailable", reference shown small for warehouse and location; for the customer only the text, no id; no blank. A deleted account shows "not found", not its id | Throwing on a read failure, or showing `customerRef` in the failure cell, turns it red |
| SB-11 | DL-3: no DL-3 adapter treats a stored `shipToReference` as an account id; an old shipment (no `customerRef`, free-text or `warehouse-outbound:…:ship-to`) is never sent to CRM by the create form or its adapters | Treating `shipToReference` as an account id turns it red |
| SB-11a | DL-4: on list and details an old shipment shows its `shipToReference` as stored, marked "old record", with no CRM call | Dropping the mark, or calling CRM for it, turns it red |
| SB-12 | Details page: customer name and code, delivery destination, warehouse name; lines sub-table with product / SKU name and code, lot number, location name, for Item, Gsku, Lsku and FinishedGood lines; `issueTransactionId` is not a column; `_Form` and `Details` share one card map | — |
| SB-13 | Status names localized in 7 languages on filter, badge and details; note limit 1000 in UI and server | Removing the `zh` key turns parity red |
| SB-14 | `verify_datatable_page.py --reference compact`: only the declared bulk and delete rows fail; the failures are recorded | A new failing row stops the slice |
| SB-15 | Cross-tenant data: a name adapter uses the caller's token and sends the current tenant; no shared cache across requests | Adding a static cache turns it red |
| SB-16 | Real browser on the integrated target: a user with the tour's permissions plus `crm.account.read` and `trace.lots.read` creates a shipment with pickers only and dispatches it; `GOODS_ISSUE_SALES` as S23-1 | — |
| SB-17 | Intake stays off: no host registration of `WarehouseIntakeCoordinator` (r10: replaced from DL-5 by IR-3) | Registering it fails the existing obligation check |
| SB-19 | **Accepted limit (MVP-1 CT, 2026-11-03).** Old-key records are shown separately, marked "old record": a shipment without `customerRef` is never linked to an account by any match on `shipToReference` (name, code or text), and nothing merges it with a `customerRef` shipment of the same customer. DL-3 evidence cites the decision record section "2026-11-03 — MVP-1 CT answer on customer identity (MOD-0177)". MOD-0177 files are unchanged in the DL-3 diff | Adding a lookup that fills a name or `customerRef` for an old record from its `shipToReference` turns it red |
| SB-20 | **No GUID on screen.** On create form, list and details, no visible text, option label, tooltip or `title` holds `customerRef` or any account id; the id rides only in the request body. Measured on the rendered pages, 7 languages | Rendering the id as the picker's option text turns it red |
| SB-21 | **Nothing from CRM in logs.** With a capturing logger on the picker, address, name and create adapters, no log line holds the account name, code, any address field, person, phone or e-mail | Adding a log line with the CRM response turns it red |
| SB-22 | **3.5.0 applied exactly.** The contract file equals 3.4.0 plus `SHIPMENT-BUNDLE-3.5.0.patch`; `CreateShipmentCommand` stores `customerRef` as given and `ShipmentSummary` / `ShipmentDetail` return it with `shipToReference` and `warehouseReferenceId`; `search`, `orderBy`, `orderDir`, `filteredTotal` behave as the contract text; no error code is added; all contract examples validate; a 3.4.0 client without `customerRef` still creates | Dropping `customerRef` from the summary projection turns it red |
| SB-23 | **Destination text (CT kararı 2026-11-03).** An account with `CountryRef` "TR", `CityRef` " Istanbul ", empty `DistrictRef`, `AddressLine` "Ataturk Cad. No 12" → `shipToReference` = `TR, Istanbul, Ataturk Cad. No 12`; an account with all four empty → 400 `CUSTOMER_ADDRESS_MISSING`, no `createShipment` call | Sending an empty or placeholder destination, or changing the order or separator, turns it red |
| SB-24 | **Merge gate (CT kararı 2026-11-03).** The DL-3 PR description cites the MOD-0177 FU merge commit on `main`, and before merge the CT runs `git merge-base --is-ancestor <FU commit> <DL-3 base>` and records exit code 0 in the DL-3 evidence; exit code 1, or no FU commit cited, means DL-3 is not merged | Merging DL-3 on a base that does not contain the FU commit (the check exits 1) is refused |
| SB-25 | **Format on the service (CT kararı 2026-11-03).** `createShipment` with `customerRef` in upper case, braces, free text or an e-mail → 400 `INVALID_REQUEST`, nothing stored; a lower-case Guid is stored as given; a screen given a stored non-Guid value shows "not found" and calls no CRM | Removing the pattern check from `CreateShipmentValidator` turns it red |
| SB-26 | **7-language parity of the r9 texts.** "old record", "not found", "name unavailable", `INVALID_CUSTOMER_ACCOUNT`, `CUSTOMER_ADDRESS_MISSING`, the "Customer" label and the address caption have a non-empty value in all 7 `ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx` (parity by MATCH count) | Removing one key from `ar` turns it red |
| SB-18 | No write path changed: S23-1…S23-21 stay green; the REVERSAL body is unchanged until 24.6 closes (r10: replaced from DL-6 by the widened S23-17, IR-11 and IR-12) | Adding `restoreReservation` before FU03 fails S23-17 |

The full SupplyChain and Web test assemblies run unfiltered. Measure page latency of the list with 50 rows in the slice's evidence (24.4); no latency target is invented.

### 24.10 Revision r9 — what changed and why

Cause: the MVP-1 CT's answer as MOD-0177 owner on customer identity (2026-11-03), accepted by Natig (K1) the same day,
recorded in the decision record's section "2026-11-03 — MVP-1 CT answer on customer identity (MOD-0177)". It replaces r8's
rule "`shipToReference` carries the account id; SHIPMENT-BUNDLE does not change". r8 (`f85b7c21…`) passed its last narrow
review (`docs/records/reviews/MOD-0183/2026-11-03-f85b7c21.md`, UYGUN); none of the closed findings is reopened: the
location tree picker, the `/search` source, the name/code + by-id address split, the projection rule and the single name +
`canonicalCode` stay as written.

| Place | r8 | r9 |
|---|---|---|
| Front matter `status_note` | r8 draft | r9 draft; `approved_by` not set |
| §4 Entity fields, §12 Validation rules | no customer field | `CustomerRef` row: optional, opaque, stored as given |
| §5 Repo Scope | DL-1 exception only | adds the §24 DL-3 exception: DL-3 applies the 3.5.0 patch and its contract test helper |
| 24.1 Sender and recipient | account id in `shipToReference`; contract unchanged | `customerRef` (lower-case Guid "D", compared case-insensitively); `shipToReference` stays the delivery destination, filled with the account's address as one text (OD-183-4 decided by Natig K1); no GUID on screen; contractless measured CRM use with log rule; adapter error code `INVALID_CUSTOMER_ACCOUNT` |
| 24.1 Open items on MOD-0149 | "no contract file" | draft CRM-ACCOUNT-LOOKUP 1.0.0 cited (U-1 only, no list or address); item 5 switch to the contracted endpoint (CRM owner); item 6 MOD-0177 consumer row (MVP-1 / CRM) |
| 24.1 Effect on other readers | MOD-0177 answer is a DL-3 precondition | MOD-0177 rule written; precondition closed by the decision; SB-19 accepted limit |
| 24.2 form table | Recipient → `shipToReference` | Customer → `customerRef` + `shipToReference` destination; field count unchanged (10) |
| 24.3, 24.4 | recipient name from `shipToReference` | customer name and code from `customerRef`; "old record" mark; no id in the customer failure cell; DL-4 starts after DL-3 |
| 24.5 | intake writes no account id | intake sets no `customerRef` (FU-0178-MVP6) |
| 24.7 | items 1, 2; "DL-3 and K1 need none" | items 1–5 = SHIPMENT-BUNDLE 3.5.0, proposal + patch, applied whole by DL-3 (item 5 = MOD-0186 `getReturn` only, joined by Natig K1; the DL-5 surface is kept out); DL-4 and MOD-0186 DL-3 / DL-4 after DL-3 |
| 24.8 | OD-183-1…3 | customer-identity decision; OD-183-4 decided (Natig K1); OD-183-5 open with MVP-1 CT; CRM switch, MOD-0177 consumer row added |
| 24.9 | SB-2, SB-2a, SB-9…SB-11, SB-19 as precondition | rows reworded; SB-19 accepted limit; new SB-20 (no GUID on screen), SB-21 (nothing from CRM in logs), SB-22 (3.5.0 applied exactly) |
| Slice table and its note | DL-3: "no contract change", MOD-0177 answer first | DL-3 row adds "Contract changes needed" (the only slice-table change, required by the decision); DL-3 applies 3.5.0; DL-4 after DL-3 |

r9 holds two change sets, not reviewed in between: the customer-identity rule, then Natig K1's four decisions of 2026-11-03 on the open questions (OD-183-4; sequencing; `getReturn` only in 3.5.0, DL-5 surface kept out; MOD-0186 owned files). A third set closes the narrow re-review of `107861b0…` (KOŞULLU, 0 YÜKSEK) with CT kararları 2026-11-03:

| Finding | Closed by |
|---|---|
| F-1 destination text | 24.1 rule (CRM order, trim, drop empty, `", "`, no cut); all empty → 400 `CUSTOMER_ADDRESS_MISSING`; SB-23 |
| F-2 MOD-0177 window | DL-3 gate on the MOD-0177 FU on `main`; 24.1 effect + open item 7, 24.8, slice note, SB-24 |
| F-10 gate not enforceable (final review `0c0d1bac…`) | gate is now "DL-3 does not merge before the MOD-0177 FU is on `main`", over the whole DL-3 change incl. the 3.5.0 service side (MOD-0186 DL-3 / DL-4 wait too); SB-24 = PR cites the FU commit + `git merge-base --is-ancestor` exit 0; 24.1, open item 7, 24.8, slice note |
| F-11 citation and table | `AccountModels.cs:54-57`; the proposal's two "Screens" rows merged |
| F-3 format only on MVC | `CustomerRef` `pattern` in the 3.5.0 patch; service 400 `INVALID_REQUEST` (`ValidationBehavior.cs:11`); non-Guid shown as "not found"; §4, §12, 24.1, 24.7, SB-25 |
| F-4 `getReturn` statuses | patch declares 200, 400, 401, 403, 404, 500, 503 as `queryReturns`; 24.7 item 5 |
| F-5 7-language parity | SB-26 |
| F-6 consumer table | proposal §6 adds `ClaimReferenceReader` and `LoadReferenceReader` |
| F-7 example value | examples' `shipToReference` = `TR, Istanbul, Kadikoy, Ataturk Cad. No 12` |
| F-8 decision record table | "superseded by" notes at the K1 row and the "applied in" line, append-only |
| F-9 SB-11 slice | SB-11 (DL-3) and SB-11a (DL-4) |

Nothing in §1–§3, §6–§11, §13–§23 or the DL-1 / DL-2 rows changed; no YAML block was edited.

## 25. Warehouse intake, reservation and Item level (r10)

> **r10 draft (2026-11-11), not approved.** Owner decisions R10-1…R10-8 (Natig K1, 2026-11-11):
> `docs/records/decisions/2026-11/mod0183-r10-owner-decisions-2026-11-11.md`. Requested by MOD-0178 (MVP-5) as one revision
> after Dilim B (PR #400, merged 2026-11-11, `3b42f0005`). This section closes FU-0178-MVP6 on the MOD-0183 side (§24.5) and the
> open item of §24.6. **No contract file is changed by this revision**; the DL-5 code applies SHIPMENT-BUNDLE 3.7.0 (25.3.1: the
> intake operation and `outboundNumber`, R10-5 / R10-7; numbered 3.6.0 up to r11, §27). `reservationId` is not part of 3.7.0 and never on the SHIPMENT wire (R10-2).
>
> **Basis (R10-4).** The source members come from the WMS-BUNDLE draft, not from a file on `main`: on `origin/main` `3b42f0005`
> WMS-BUNDLE exists only as `docs/analysis/contracts/drafts/wms-bundle-v1-proposal.md`, and the frozen WAREHOUSE-OUTBOUND is
> 1.0.0 (`docs/analysis/contracts/warehouse-outbound.openapi.yaml:12`, `SkuLevel` without `Item` at `:71`). MOD-0178 r27 states
> that WMS-BUNDLE 1.1.0 froze on the MVP-1 line (CT 2026-11-10) and reaches `main` with the line PR
> (`MOD-0178-putaway-picking-packing.md:1677-1681`); that frozen file was **not readable here** (not measured). Code starts only
> through the gates of 25.7.

### 25.1 Intake fields and mapping

Source: WMS-BUNDLE draft §2.3, the single list of additive members (`drafts/wms-bundle-v1-proposal.md:113-135`), with the MVP-6
answers Q-M6-1, Q-M6-3, Q-M6-5, Q-M6-9 recorded in MOD-0178 (`MOD-0178-putaway-picking-packing.md:1434-1444`, `:3033-3050`).
The intake reads `getOutboundShipment` (`warehouse-outbound.openapi.yaml:54-66`) and maps it in `WarehouseShipmentMapper.Map`
(`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/SourceIntake/WarehouseShipmentMapper.cs:37-61`),
which today sets only `lineNumber`, `itemId`, `skuId`, `quantity`, `uomId` per line (`:53-55`). r10 mapping, mapping version
`warehouse-shipment-v2` (the constant at `:11`; v1 intents keep `v1`):

| Source member (1.0.0 / 1.1.0 draft) | Shipment field | Rule |
|---|---|---|
| `outboundId` | `sourceDocumentId`; `sourceModule` / `sourceType` = `MOD-0178` / `WAREHOUSE_OUTBOUND` | unchanged (`:49`) |
| `warehouseId` | `warehouseReferenceId` | unchanged (`:50`) |
| `legalEntityId` (1.1.0) | — (check only) | must equal the caller's validated `X-Legal-Entity-Id` scope (GAP-0183-02); absent → `Blocked` / 422 `SOURCE_LEGAL_ENTITY_MISSING`; different → 404 `SOURCE_NOT_FOUND` without saying it exists (§13), no evidence row; no shipment either way |
| `outboundNumber` (1.1.0) | `Shipment.OutboundNumber` (new optional field) | stored as given and returned as the read-only `outboundNumber` of `ShipmentSummary` in SHIPMENT-BUNDLE 3.7.0 (R10-7, 25.3.1); shown as the source code on list and details; null for manual shipments and for an outbound that sends none |
| `readyAt` | `plannedShipAt` | unchanged (`:44-45`) |
| `shipTo` | — | **dropped** (25.2); `shipToReference` keeps the pointer text `warehouse-outbound:{outboundId}:ship-to` (`:51`); `customerRef` stays empty; the screens show the intake customer state of 25.3 (R10-6) |
| line `skuLevel` | `ShipmentLine.SkuLevel` | as given; `Item` only after the gate of 25.6 |
| line `lotId` (1.1.0) | `ShipmentLine.LotId` | as given; `lotNumber` is not mapped (INVENTORY needs the id, Q-M6-1) |
| line `fromWarehouseId` (1.1.0) | — (check only) | must equal `warehouseId`; different → `Blocked` / `SOURCE_LINE_WAREHOUSE_MISMATCH` |
| line `fromLocationId` (1.1.0, Staging) | `ShipmentLine.FromLocationId` | required for intake; absent → `Blocked` / `SOURCE_STOCK_FIELDS_MISSING` (otherwise the shipment could never dispatch, 422 `SHIPMENT_LINE_STOCK_INCOMPLETE`, §23) |
| line `stockStatus` (1.1.0) | — (check only) | absent or `AVAILABLE`; any other value → `Blocked` / `SOURCE_STOCK_STATUS_UNSUPPORTED` (§23.1 sends `fromStockStatus: AVAILABLE` only) |
| line `reservationId` (1.1.0) | `ShipmentLine.ReservationId` (new internal field, 25.4) | as given, never shown, never on the SHIPMENT wire |
| line `fefoBypassReason` (1.1.0, 10–1000) | `ShipmentLine.FefoBypassReason` | sent unchanged with `GOODS_ISSUE_SALES` (Q-M6-3); never on REVERSAL (§23.4) |
| line `orderLineId`, `serialIds` | — | `orderLineId` kept in the snapshot only; `serialIds` not sent in v1 (§23.1 row `serialIds`), so a serial line is refused at dispatch as today |
| `packages`, `orderRef` | — | snapshot only (whitelist), never mapped |

A line picked from several lots arrives as several lines with the same `orderLineId` (`drafts/wms-bundle-v1-proposal.md:134-135`);
each becomes its own shipment line, numbered `1, 2, 3` in source order. The new `Blocked` codes are intake result codes with the
HTTP answer of the §13.1 table (wire codes of 3.7.0, 25.3.1 item 1). At dispatch the stored line fields feed `InventoryMovementMapper.Issue` unchanged
(`…/Application/Features/Shipments/Dispatch/InventoryMovementMapper.cs:42-44`), plus `reservationId` (25.4).

### 25.2 Snapshot whitelist — §8.2 obligation 3 lands

Obligation 3 of §8.2 is met by this revision's code, **in the same change that enables intake** (25.3) and therefore before any
production row exists:

- **Persisted, in all three collections** (`sce_shipment_source_intents` `IntentJson`, `sce_shipment_source_links`,
  `sce_shipment_source_evidence`): only this projection of the outbound detail — `outboundId`, `outboundNumber`, `legalEntityId`,
  `warehouseId`, `orderRef`, `status`, `readyAt`, `contractVersion`, `packages[] { packageId, weightKg, dimensionsCm }`, and
  `lines[] { orderLineId, itemId, skuId, skuLevel, lotNumber, lotId, fromWarehouseId, fromLocationId, stockStatus, reservationId,
  fefoBypassReason, quantity, uomId }`. Any other member, including members a later producer version adds, is not persisted.
- **Dropped:** `shipTo` (all of `Address`) and `serialIds`. The evidence sites that store a snapshot today
  (`WarehouseIntakeCoordinator.cs:33,38,40,42,51,54`) store the projection instead.
- **Hash kept:** the drift hash stays the SHA-256 of the canonical **full** detail as read (`WarehouseShipmentMapper.cs:41-43`),
  so a change to `shipTo` before commit is still `SOURCE_DRIFT`. Only the hash of the full detail is stored, never the detail.
  **Accepted residual risk (R10-8, Natig 2026-11-11):** the hash covers a body that contains an address; only the SHA-256 is
  stored, the address is neither stored nor recoverable from it.
- **Obligation 1** (snapshot access restricted) is unchanged: r10 adds no reader that returns a snapshot; the intake's own
  replay / drift read (`SourceIntakeStore.cs:20-21`) and the link lookup inside the shipment transaction
  (`ShipmentRepository.cs:190-193`, also used by the 25.3 replay answer) stay the only readers, and neither returns snapshot content. **Obligation 2** is replaced by 25.3. **Obligation 4**
  (no retention period) stays open with its owner (§8.2); dropping `shipTo` removes the PII it named, the retention question remains.

### 25.3 User-triggered intake

There is no service identity for background work (MOD-0178 §8.21, `MOD-0178-putaway-picking-packing.md:1524-1527`; Q-M6-8 at
`:2171-2175`: MVP-6 reads with the user's Bearer token, `X-Tenant-Id`, `X-Legal-Entity-Id`, `X-Correlation-Id`). The intake is
therefore started by a user, as MOD-0178's own dispatch sync is (Q-M6-4):

- **Who:** a user on the Shipments list chooses a `ReadyToShip` outbound of the selected company (outbound list
  `listOutboundShipments?status=ReadyToShip&warehouseId=…`, `warehouse-outbound.openapi.yaml:21-28`) and starts the intake. No
  hosted service, poller or event handler calls `WarehouseIntakeCoordinator` (sabotage IR-3).
- **Permission keys (existing only):** `supplychain.shipments.create` on the SupplyChain operation
  (`…/Infrastructure/Authorization/ShipmentPermissions.cs`), and the user's token must also hold `warehouse.outbound-shipments.read`
  for the Warehouse read (MOD-0178 permission table, `MOD-0178-putaway-picking-packing.md:2128`). A Warehouse 401 / 403 ends the
  intake as 403 `FORBIDDEN` with no shipment and no evidence row (§13.1; a change from today's coordinator, which records one). Which role carries both keys is MOD-0178's / Auth's note (`ShippingPlanner`, `:2171-2173`), not
  this pack's.
- **Operation (R10-5):** the Web adapter calls `intakeWarehouseOutbound`, `POST /shipments/warehouse-intake/{outboundId}`,
  through the Gateway; it is part of SHIPMENT-BUNDLE 3.7.0 (25.3.1). `Idempotency-Key` required; answers 201 (new) / 200 (replay)
  `ShipmentDetail`, and every error exactly as the §13.1 "HTTP answer (3.7.0)" column says (400, 401, 403, 404, 409, 422,
  500, 502, 503); the two keys follow §13.1 "Two keys". The Gateway route is written only by the integration-agent lane (AGENTS.md §4).
- **Scope:** tenant from the token, company from the validated `X-Legal-Entity-Id` (`TrustedSourceContext`), as every Shipments
  call; the outbound's `legalEntityId` must match (25.1). A cross-tenant or cross-company outbound answers Warehouse 404 (or carries another
  `legalEntityId`, 25.1) and ends as 404 `SOURCE_NOT_FOUND` with no shipment and no evidence row naming the other tenant or company.
- **One shipment per outbound (Q-M6-10):** the intake key is `WarehouseShipmentMapper.Key` (tenant, company, `MOD-0178`,
  `WAREHOUSE_OUTBOUND`, outboundId, `:31-35`) under the unique `source_identity` index; a second intake returns the same shipment
  (200, replay); two concurrent intakes create one. **After commit** the intake answers from the committed link and does **not**
  re-read the outbound: MOD-0178 changes only `status` after `ReadyToShip` (`MOD-0178-putaway-picking-packing.md:1361-1363`), and
  a re-read after `Shipped` would otherwise report false drift (CT proposal; inference from the code at
  `WarehouseIntakeCoordinator.cs:34-38`).
- **Drift:** before commit, a detail whose hash differs from the prepared intent's is `SOURCE_DRIFT` (unchanged rule, §13); the
  user sees a localized text, nothing is created.
- **Cancellation (Q-M6-7):** there is no source cancellation after `ReadyToShip` in v1. A MOD-0183 user may cancel the intake
  shipment (`Draft` / `Planned → Cancelled`, existing rule); the link stays, a new intake of the same outbound returns the cancelled
  shipment and creates no second one. MOD-0178 sees a cancelled shipment without stock issue as "not dispatched"
  (`MOD-0178-putaway-picking-packing.md:1514-1517`).
- **Screen:** a "receive from warehouse" action on the Shipments list (`SHIPMENTS` page; new action in the §22 manifest, with
  `supplychain.shipments.create`), an outbound picker that shows the outbound number and warehouse name (never a GUID, SB-20), and
  the result texts of 25.1 / 25.3 in 7 languages.
- **Picker data (no address to the browser):** the Web adapter maps each `listOutboundShipments` row to `outboundId` (option
  value only, never a visible text), `outboundNumber`, warehouse name and `readyAt`; `shipTo` and every other member stay in the
  adapter and never reach the view model, the page or its JSON (IR-16). An outbound without `outboundNumber` (optional in 1.1.0)
  shows a localized "no outbound number" text with the warehouse name and `readyAt`, never the id. The exact keys are written in DL-5.
- **Customer state of an intake shipment (R10-6):** a shipment with `sourceModule = MOD-0178` / `sourceType = WAREHOUSE_OUTBOUND`
  and no `customerRef` shows the state "warehouse shipment — no customer" on list and details, never "Old record" (that state stays
  for manual shipments made before 3.5.0) and never an id. Proposed text key `WarehouseShipmentNoCustomer` in
  `frontend/Diten.Web/Resources/Views/SupplyChain/Shipments/ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx`, next to the existing
  `OldRecord` key (proposal; the final name is set in DL-5). A customer on the outbound is a later MOD-0178 topic.
- **Source code on screen (R10-7):** list and details show `outboundNumber` as the shipment's source code when present; a
  manual shipment (null) keeps today's display.

### 25.3.1 SHIPMENT-BUNDLE 3.7.0 (no contract file is touched here)

3.6.0 → 3.7.0; single writer MVP-6 CT (R10-5, R10-7, R10-9). **r12 (CT decision 2026-11-25, §27):** the intake version was
numbered 3.6.0 up to r11; 3.6.0 is now MOD-0186's Returns correlation version (`SHIPMENT-BUNDLE-3.6.0-PROPOSAL.md` / `.patch` in
the same folder, cut from 3.5.1, applied with MOD-0186 DL-6), so the intake items below are 3.7.0, cut from 3.6.0. Order:
DL-8 publishes 3.5.1 (§26.2); MOD-0186 DL-6 applies 3.6.0; then this DL-5 applies 3.7.0. 3.6.0 changes descriptions, two
Returns 409 examples and the Returns annex only (no path, schema or Shipments body), so no item below depends on it; it is
the base the patch must apply to. Items 1 and 2 are
additive; item 3 narrows the documented type; **r14 (CCC-110):** the 3.6.0 service still writes `customerRef: null`
on a shipment without a customer, DL-5 stops writing it (IR-22), so 3.7.0 takes effect with the DL-5 code; the 3.6.0 bodies stay
byte-identical (IR-17) except that this `null` member leaves the body. The DL-5 code applies the patch in the same change, under the §25 DL-5 exception of Repo Scope,
together with the docs-path authority re-pin of the contract file (owner decision, as for 3.3.0…3.5.1). **The re-pin happens in
two steps:** (1) MOD-0186 DL-6 re-pins the YAML target from the 3.5.1 hash (`8f7564b3…e241`) to the 3.6.0 hash (`6024d3f0…d7bb`,
LF, `SHIPMENT-BUNDLE-3.6.0-PROPOSAL.md` §5) under its own owner record; (2) this DL-5 re-pins it from the 3.6.0 hash to the 3.7.0
hash measured when the intake patch is written. Step 2 never starts from 3.5.1. The patch file
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.7.0-intake.patch` (to be written) is written and reviewed (`git apply --check` on 3.6.0 as
MOD-0186 DL-6 publishes it, duplicate-key YAML load, every 3.6.0 leaf unchanged except `info.version`, a 3.7.0 line in the
`info.x-changelog` that 3.6.0 opens, and the `CustomerRef` schema of item 3 — its `type`, the added `format` and
its description, whose "Null or absent" becomes "Absent" — which is checked against item 3 instead) before the DL-5 work row is READY (25.7).

| # | Change | For |
|---|---|---|
| 1 | New operation `intakeWarehouseOutbound` `POST /shipments/warehouse-intake/{outboundId}` (`outboundId` uuid path parameter); parameters `LegalEntityId`, `CorrelationId`, `IdempotencyKey` (the `createShipment` components); no request body; responses 201 / 200 `ShipmentDetail` and the errors of the §13.1 "HTTP answer (3.7.0)" column with the shared `Error` schema. New wire codes: `SOURCE_NOT_FOUND`, `SOURCE_DRIFT`, `SOURCE_NOT_READY`, `EMPTY_SOURCE_LINES`, `SHIPMENT_MAPPING_INCOMPATIBLE`, `SOURCE_LEGAL_ENTITY_MISSING`, `SOURCE_LINE_WAREHOUSE_MISMATCH`, `SOURCE_STOCK_FIELDS_MISSING`, `SOURCE_STOCK_STATUS_UNSUPPORTED`, `SOURCE_ITEM_SKU_MISMATCH`; reused: `FORBIDDEN`, `DEPENDENCY_UNAVAILABLE`, `DEPENDENCY_RESPONSE_INVALID`, `CORRELATION_ROOT_MISMATCH`, `PERSISTENCE_UNAVAILABLE`, `INVALID_REQUEST`, `IDEMPOTENCY_KEY_REUSED`, `SHIPMENT_NOT_FOUND` | DL-5 (DL-7 serves `SOURCE_ITEM_SKU_MISMATCH`) |
| 2 | `ShipmentSummary.outboundNumber`: optional, read-only `type: string`, absent when there is none (never `null`; so also `ShipmentDetail` and the list) | DL-5 |
| 3 | `CustomerRef` (R10-9, MOD-0177-FU01 AC-17): `type: string`, `format: uuid`, the lower-case pattern kept; no longer `null` in the type. Still optional everywhere it is used (`CreateShipmentCommand`, `ShipmentSummary`, `ReturnSummary`); absent means "no customer" (records before 3.5.0, intake shipments, calls that do not send it). **r14 (CCC-110, Beste 2026-12-09, option a; the r10…r13 basis "the service already never writes `null`" was wrong):** the request record `ShipmentModels.cs:20` and the Returns bodies `ReturnModels.cs:9,17,20` leave a null out (`WhenWritingNull`), but the shipment read projection `ShipmentProjection.Summary` (`ShipmentProjection.cs:7-22`, serialized with `JsonSerializerDefaults.Web` at `:49`, no ignore condition) writes `"customerRef": null` on `ShipmentSummary`, `ShipmentDetail` and every list row of a shipment without a customer; SB-22 (`ShipmentBundle350Tests.cs:127-131`) runs that body through the 3.5.0 contract. The narrowing is kept: from the DL-5 code on, the service leaves an empty `customerRef` and an empty `outboundNumber` out of every response body it writes (no member, never `null`; IR-22), and 3.7.0 takes effect with that code, not before; it keeps reading an explicit `null` in a create request as absent, for clients built on 3.5.0 | DL-5 |

Not in 3.7.0: `reservationId` (R10-2, internal only), every 3.6.0 Returns change (MOD-0186), every other existing path, schema member, status and event payload, the FEFO
reason at dispatch for manual shipments (DL-3 VER F-1 follow-up, a later version).

### 25.4 `reservationId` — internal line field sent to INVENTORY 1.7.0

R10-2: the reservation id travels **inside** MOD-0183. It is stored on `ShipmentLine` (new optional property `ReservationId`,
next to `LotId` / `FromLocationId`, `…/Domain/Features/Shipments/ShipmentLine.cs:6-9`), set only by the intake (25.1), never by
`createShipment`, never returned by any SHIPMENT-BUNDLE response: `reservationId` does not change SHIPMENT-BUNDLE (3.7.0 exists
for the intake operation and `outboundNumber` only, 25.3.1). The old line field
`inventoryReferenceId` stays unused (§23.1, F-10). MOD-0178's text "SHIPMENT 3.5.0 line field" (`MOD-0178…md:1468`, `:3036`,
`drafts/wms-bundle-v1-proposal.md:128`) is corrected on their side (MOD-0178 owner).

At dispatch the §23.1 issue body gains `reservationId` **only when the line has one** (INVENTORY-BUNDLE 1.7.0
`MovementRequest.reservationId`, `docs/analysis/contracts/inventory-bundle.openapi.yaml:24`, `:50-58`, `:415`). INVENTORY puts it
into the idempotency fingerprint only when sent (`:24`), so every v1 line (no reservation) keeps a byte-identical body and
fingerprint, and a resend within an attempt stays identical (§23.4). With `reservationId` INVENTORY does not use the source-triple
match (§23.4 G2 text) and never takes the rest from free stock.

The five 1.7.0 refusals (`inventory-bundle.openapi.yaml:618-622`; all in `InventoryErrorCodes.cs` on `main`) follow §23.3 / §23.4
exactly — 422 `INVENTORY_REFUSED` with `details.inventoryCode`, posted lines compensated, attempt `Compensated`, `n + 1`:

| `inventoryCode` | Meaning for a MOD-0183 attempt | Extra |
|---|---|---|
| `RESERVATION_NOT_ACTIVE` | the reservation was consumed, released or expired (e.g. a compensation without restore, or MOD-0178 released it) | business refusal; user text says the warehouse reservation is closed |
| `RESERVATION_QUANTITY_EXCEEDED` | the line asks for more than the reservation still holds | business refusal |
| `RESERVATION_NOT_FOUND` | unknown id, other tenant / company, or not a UUID | also logged as an integrity fault (our stored id is wrong) |
| `RESERVATION_MISMATCH` | SKU, warehouse or lot of the line differs from the reservation (`details.field`) | also an integrity fault |
| `RESERVATION_NOT_APPLICABLE` | the movement type cannot name a reservation | also an integrity fault: a `GOODS_ISSUE_SALES` out of `AVAILABLE` can (`:52`) |

The §23.3 closed `inventoryCode` list gains these five codes (they are on `main` since INVENTORY 1.7.0); each gets a text in the
Shipments resource in 7 languages (S23-7 extended; `RESERVATION_CONFLICT` already has one).

### 25.5 K3 — `restoreReservation`

§24.6 is closed by this revision (MOD-0173-FU03 r5 approved, CT-APR-01 GMG-ERP 2026-11-11; INVENTORY 1.7.0 on `main`). FU03 rule
§8.3.1 (`MOD-0173-FU03-inventory-lot-location-reservation.md:500-530`): a REVERSAL with `restoreReservation: true` of a movement
that consumed a reservation by `reservationId` restores it in the same ledger transaction; without the field it stays closed; a
REVERSAL never carries `reservationId`; `true` on an original without reservation has no effect; the field enters the fingerprint
only when `true`. Q-09 = A (K3, Natig 2026-11-02; FU03 `:102`, `:516-523`). The five changes §24.6 listed:

1. **REVERSAL table (§23.4):** new row `restoreReservation` = `true` **only when the stored issue body of that line carries
   `reservationId`**; otherwise not sent. The "not sent" row adds `reservationId`. Reason for "only when": a REVERSAL of a v1 issue
   keeps its body and fingerprint, so a compensation resend that started before r10 still answers `idempotentReplay: true`.
2. **S23-17** reads "only the §23.4 fields, and `restoreReservation` under rule 1, are sent".
3. **"A reversed issue does not restore a reservation it consumed"** (§23.4) now reads: a compensating REVERSAL restores the
   reservation its issue consumed (rule 1), so the next attempt can consume it again; an issue without reservation restores nothing.
4. **Compensation case:** every compensating REVERSAL of an attempt before `Dispatched` sends the field under rule 1 (FU03 rule 5,
   `:98-100`). There is no REVERSAL after `Dispatched` in MOD-0183 (Q-M6-11; goods come back through MOD-0186), so no reservation
   is restored after a shipment is dispatched.
5. **Late writer (K3 = A):** the late writer's REVERSAL of its unrecorded issue sends `restoreReservation: true` under rule 1,
   **unless** the shipment it re-read has a `Completed` (`Dispatched`) attempt; then it does not send it (orphan-reservation reason,
   FU03 `:510-515`).

INVENTORY 1.7.0 is the version this needs (§24.6 said so); it is on `main`.

### 25.6 Item level

INVENTORY 1.7.0 already accepts `Item` (`inventory-bundle.openapi.yaml:371-373`; for `Item`, `skuId == itemId`, MOD-0178 §8.24
`MOD-0178…md:1640-1645`). MOD-0183's reader does not: `FrozenReadSchema.SkuLevels` = `Gsku`, `Lsku`, `FinishedGood`
(`…/Infrastructure/SourceIntake/FrozenReadSchema.cs:11`), used by the outbound line check (`:26`, `:34-36`) and by the INVENTORY
read client (`…/SourceIntake/ReadOnlySourceClients.cs:31`). r10 rule:

- `Item` joins `SkuLevels` **only after** the first WAREHOUSE-OUTBOUND and WMS-BUNDLE versions with `Item` in the outbound
  `SkuLevel` (expected 1.2.0 and 1.4.0; the content, not the number, is the gate)
  are FROZEN on `main` (MOD-0178's one CT step, §8.24 rule 4, `:1675-1683`). **Order (F-3 of the 2026-11-12 review):** r10 approved on `main` →
  MOD-0178 writes WAREHOUSE-OUTBOUND 1.2.0 and WMS-BUNDLE 1.4.0 in one CT step (MOD-0178 CT message to MVP-6, 2026-11-12:
  "when the revision comes"; numbers corrected in r11 per the MOD-0178 owner's message of 2026-11-16 (recorded in `docs/records/decisions/2026-11/mod0183-r11-owner-decisions-2026-11-16.md`), because versions are
  numbered in freeze order: WMS-BUNDLE 1.2.0 went to the wave members, WMS-BUNDLE 1.3.0 + WAREHOUSE-OUTBOUND 1.1.0 to the
  customerRef addition of the outbound form) → MOD-0183 DL-7 code. The trigger of MOD-0178's step is this pack's approval, not MOD-0183 code; the
  matching wording in MOD-0178 (`MOD-0178…md:1676-1677`, `:3045-3047`) is changed on their side (OD-R10-6). Before that a single `Item` outbound still
  fails the whole page (`WarehousePage`, `:39`) — MOD-0178's publication gate keeps such outbounds invisible.
- An `Item` line must have `skuId == itemId`; otherwise `Blocked` / `SOURCE_ITEM_SKU_MISMATCH` (no shipment). SHIPMENT
  `skuLevel` stays a free string (no SHIPMENT change).
- Dispatch of an `Item` line posts `GOODS_ISSUE_SALES` with `skuLevel: Item`; INVENTORY's own checks (`SKU_ITEM_MISMATCH`,
  `SKU_LEVEL_NOT_STOCKABLE`) are already in the closed list. MOD-0178 Q-M6-6 asked for the INVENTORY answer to be measured: IR-15.

### 25.7 Code gates (R10-4)

| Slice | Code may start when (measured on `origin/main` by the CT before the work row is made READY) |
|---|---|
| DL-5, DL-6 | r10 approved (CT-APR-02 review + CT-APR-01 row); DL-8 on `main` with SHIPMENT-BUNDLE 3.5.1 FROZEN (r11); MOD-0186 DL-6 on `main` with SHIPMENT-BUNDLE 3.6.0 FROZEN and its docs-path re-pin (r12, so the 3.7.0 patch applies to 3.6.0; re-pin step 1, 25.3.1); `docs/analysis/contracts/wms-bundle.openapi.yaml` at 1.1.0 `x-status: FROZEN` with the 25.1 members; the SHIPMENT-BUNDLE 3.7.0 patch file `SHIPMENT-BUNDLE-3.7.0-intake.patch` (25.3.1) written and reviewed against 3.6.0 before READY, then applied in the DL-5 change with re-pin step 2; the Gateway route for `intakeWarehouseOutbound` from the integration-agent lane before the DL-5 merge |
| DL-7 | DL-5 on `main`; the first WAREHOUSE-OUTBOUND **and** WMS-BUNDLE versions FROZEN on `main` with `Item` in the outbound `SkuLevel` (expected WAREHOUSE-OUTBOUND 1.2.0 and WMS-BUNDLE 1.4.0, MOD-0178 owner 2026-11-16, `docs/records/decisions/2026-11/mod0183-r11-owner-decisions-2026-11-16.md`; the content, not the number, is the gate) (written by MOD-0178 after r10 is approved, 25.6 order) |

If a frozen member differs from the draft §2.3 (name, type, optionality), the code follows the frozen file and this pack gets a
text revision before merge.

### 25.8 Acceptance

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| IR-1 | Each of the three collections stores only the 25.2 projection; no `shipTo` member anywhere, on success, drift and every `Blocked` path | persisting the full detail in one evidence site makes the test red |
| IR-2 | A `shipTo`-only change between prepare and commit → `SOURCE_DRIFT`, nothing created | hashing the projection instead of the full detail lets the `shipTo`-only change commit a shipment, so the test is red |
| IR-3 | Intake is reachable only through the 25.3 operation; no hosted service, poller or event handler resolves `WarehouseIntakeCoordinator` (replaces SB-17) | registering a poller makes the composition test red |
| IR-4 | Without `supplychain.shipments.create` → 403; Warehouse 401 / 403 → 403 `FORBIDDEN`; no shipment, no evidence row (§13.1 change) | removing `[HasPermission]` makes the authorization guard red |
| IR-5 | Outbound `legalEntityId` absent → 422 `SOURCE_LEGAL_ENTITY_MISSING`; ≠ the scope LE, or a cross-tenant outbound → 404 `SOURCE_NOT_FOUND` with a body identical to an unknown outbound's and no evidence row; no shipment | skipping the LE check creates a shipment → red; answering 422 for another company's outbound makes the identical-body assertion red |
| IR-6 | Second intake → same shipment, 200 replay; two concurrent → one shipment; after commit no Warehouse read | re-reading after commit (status `Shipped`) gives drift → red |
| IR-7 | Status ≠ `ReadyToShip` → `SOURCE_NOT_READY`; a cancelled intake shipment is returned on re-intake, no second shipment | dropping the link check opens a second shipment → red |
| IR-8 | Mapping: every 25.1 row; `fromWarehouseId` ≠ `warehouseId`, missing `fromLocationId`, `stockStatus` ≠ `AVAILABLE` → the named `Blocked` code; split lot lines numbered in order | mapping `lotNumber` into `LotId` makes the mapping test red |
| IR-9 | Dispatch of an intake shipment: issue body = §23.1 + `lotId`, `fromLocationId`, `fefoBypassReason`, `reservationId` as stored; a line without reservation gives a body byte-identical to r9 | always sending `reservationId: null` changes the r9 golden body → red |
| IR-10 | Each of the five `RESERVATION_*` codes → 422 `INVENTORY_REFUSED` with that `inventoryCode`, posted lines compensated; NOT_FOUND / MISMATCH / NOT_APPLICABLE also log an integrity fault; each code has a text in 7 languages | deleting one text key makes the parity test red |
| IR-11 | Compensating REVERSAL of an issue with `reservationId` carries `restoreReservation: true` and no `reservationId`; of an issue without, the r9 body exactly | sending the field on every REVERSAL changes the v1 replay fingerprint → red |
| IR-12 | Late writer: shipment without a `Completed` attempt → `true` (rule 1); with a `Completed` attempt → field absent | inverting the condition makes both branch tests red |
| IR-13 | Joint run with a real INVENTORY: reserve → intake → dispatch with line 2 refused → reservation restored → re-dispatch consumes it; net reserved and available checked after each step | dropping rule 1 leaves the re-dispatch on `RESERVATION_NOT_ACTIVE` → red |
| IR-14 | Before the DL-7 gate an `Item` line is refused by the reader; after it an `Item` line with `skuId == itemId` is taken in, otherwise `SOURCE_ITEM_SKU_MISMATCH` | adding `Item` without the frozen WAREHOUSE-OUTBOUND and WMS-BUNDLE versions that carry it (expected 1.2.0 / 1.4.0) makes the contract-presence test red |
| IR-15 | INVENTORY answer for `GOODS_ISSUE_SALES` with `skuLevel: Item` measured on a live INVENTORY (Q-M6-6); the record names the INVENTORY commit and holds the request / response pair | a record made against a mock, or without the commit and the pair, is not accepted and the row stays open |
| IR-16 | No PII from the outbound in any log line or audit row (`shipTo` never read into a log); the outbound picker's view model, page and JSON carry no `shipTo` member and no visible outbound id (25.3) | logging the detail makes the log-scan test red; passing the list row unchanged to the page makes the picker test red |
| IR-17 | SHIPMENT-BUNDLE 3.7.0 applied exactly on 3.6.0 (the reviewed `SHIPMENT-BUNDLE-3.7.0-intake.patch`, 25.3.1 items 1–3; 3.6.0 Shipments bodies (equal to 3.5.1 and 3.5.0 bodies) byte-identical when there is no `outboundNumber`, with one exception (r14, CCC-110): an empty `customerRef` is absent from the body under IR-22 (the `null` member of 3.6.0 leaves the body); an explicit `customerRef: null` in a create request is still read as absent); every row of the §13.1 "HTTP answer" column answered as written and the "Two keys" cases; the service's `intakeWarehouseOutbound` statuses and error codes equal the contract's (`ContractErrorCodeParityTests`); the docs-path authority pins the 3.7.0 file (re-pin step 2, from the 3.6.0 hash) | removing one declared code from the contract, or answering an undeclared status, makes the parity test red |
| IR-18 | Through the Gateway, `POST /api/shipment-bundle/shipments/warehouse-intake/{outboundId}` reaches SupplyChain (explicit route pinned in `Mvp6ExplicitRoutesTests`) | removing the route makes the Gateway test red |
| IR-19 | An intake shipment without `customerRef` shows "warehouse shipment — no customer" on list and details in 7 languages, never "Old record" and never an id; a manual pre-3.5.0 shipment still shows "Old record" | mapping the intake case to `OldRecord` makes the list and details tests red; deleting the key in one language makes the parity test red |
| IR-20 | `outboundNumber` is stored from the outbound, returned on `ShipmentSummary` / `ShipmentDetail` / list, shown as the source code; null for a manual shipment and absent from its body (`WhenWritingNull`) | dropping the field from the summary projection makes the list test red; writing `outboundNumber: null` changes the 3.5.0 golden body → red |
| IR-21 | A committed intake writes exactly one central audit record with operation `Create`, entity `Shipment` and the new shipment's id (25.11, BL-501), as `createShipment` does; the declaration test counts 20 commands; a replay writes none; a refused intake writes none centrally and leaves only the evidence row §13.1 names | sending the intake outside the MediatR pipeline (no `CentralAuditBehavior`) makes the central-record test red |
| IR-22 | **r14 (CCC-110).** No response body of the service carries `customerRef` or `outboundNumber` with a `null` value: for a shipment without a customer or without an outbound number the member is absent (`ContainsKey` false) on `getShipment`, on every `queryShipments` row and on the 201 / 200 `ShipmentDetail` of `intakeWarehouseOutbound`; a shipment with a value carries it as today. Each of these bodies validates against the 3.7.0 file (`ShipmentBundleContract`), whose `CustomerRef` has no `null`. SB-22 (`ShipmentBundle350Tests.cs:123-135`) changes in DL-5 as a numbered test change: `:130` `Assert.Null(detail.Body["customerRef"])` (true for an absent member and for a JSON `null` alike) becomes an absent-member assertion; the replay (`:132`) and the 409 (`:134`) stay; `:131` now checks against 3.7.0. No other SB test changes for IR-22 | putting `"customerRef": null` back into `ShipmentProjection.Summary` (or dropping the ignore rule that leaves it out) makes the changed SB-22 red at the absent-member assertion and at the 3.7.0 contract check |

S23-1…S23-21 and SB-1…SB-26 stay green, except SB-17 (replaced by IR-3 from DL-5) and SB-18 (replaced by the widened S23-17, IR-11
and IR-12 from DL-6), which change in the same change as their replacement, and SB-22 (changed by IR-22 in DL-5, r14); the full SupplyChain assembly runs unfiltered; the MVP-1 / MVP-5 live tour is the
acceptance of IR-13 and IR-15.

### 25.9 Open items

- ~~**OD-R10-1**~~ **decided (R10-5, Natig 2026-11-11):** SHIPMENT-BUNDLE 3.7.0 (3.6.0 in the R10-5 record; renumbered by r12, §27) carries `intakeWarehouseOutbound` (25.3, 25.3.1);
  Gateway route by the integration-agent lane; lands with the DL-5 code.
- ~~**OD-R10-2**~~ **decided (R10-6):** separate customer state "warehouse shipment — no customer" (25.3, IR-19); a customer on the
  outbound is a later MOD-0178 topic (owner: MOD-0178 owner, Beste; not scheduled).
- ~~**OD-R10-3**~~ **decided (R10-7):** optional read-only `ShipmentSummary.outboundNumber` in 3.7.0 (3.6.0 in the record; r12) (25.1, 25.3.1, IR-20).
- **OD-R10-4** MOD-0178's wording "SHIPMENT 3.5.0 line field `reservationId`" (25.4). Owner: MOD-0178 owner (Beste); MOD-0178
  accepted the correction on 2026-11-11 (chat); their pack text is not yet changed.
- ~~**OD-R10-5**~~ **decided (R10-8):** accepted residual risk — hash only, address neither stored nor recoverable (25.2).
- **OD-R10-6** MOD-0178's wording of the Item order (`MOD-0178…md:1676-1677`, `:3045-3047`: "after the MOD-0183 reader accepts
  Item") becomes "after the MOD-0183 revision r10 is approved on `main`" (25.6 order; MOD-0178 CT message 2026-11-12). Owner:
  MOD-0178 owner (Beste).
- **SHIPMENT-BUNDLE 3.7.0 patch file** `SHIPMENT-BUNDLE-3.7.0-intake.patch` (25.3.1): written against 3.6.0 and reviewed before the
  DL-5 work row is READY. Owner: MVP-6 CT.
- **docs-path re-pin of the 3.7.0 contract file:** an owner decision at DL-5 time, as for 3.3.0…3.5.1; step 2 of two, after
  MOD-0186 DL-6's re-pin to 3.6.0 (25.3.1). Owner: MVP-6 CT (Beste since 2026-11-18).
- **§8.2 obligation 4** (retention) stays open with its owners as written in §8.2.
- **Date:** target ≈ 2026-11-21 (MOD-0178 agreement; restated by the owner 2026-11-12), confirmed only when r10 is approved.

### 25.10 Revision r10 — what changed and why

Cause: MOD-0178's request for one revision (intake mapping, `reservationId`, `skuLevel: Item`) and the owner decisions R10-1…R10-8
(2026-11-11; R10-5…R10-8 decide OD-R10-1, 2, 3 and 5). FU03 r5's approval the same day closes §24.6.

| Place | r9 | r10 |
|---|---|---|
| Front matter `status_note` | "r9 … draft, not approved" (stale since the r9 approval, VER F-12) | r9 approved; r10 draft, not approved |
| §8.2 | obligations 1–4, intake off | pointer: obligation 3 lands with 25.2, obligation 2 replaced by 25.3 |
| §23.1, §23.4, §23.5 | no reservation by id; REVERSAL without `restoreReservation`; "a reversed issue does not restore …"; S23-17 "only the §23.4 fields" | short r10 notes in §23.1 and the G2 paragraph; REVERSAL table row `restoreReservation` + `reservationId` in "not sent"; the restore sentence replaced; late-writer note; S23-17 widened; the five codes and rules in 25.4 / 25.5 |
| §24.5 | bound to FU-0178-MVP6, no mapping | points to §25 |
| §24.6 | open | closed by 25.5 |
| new §25 | — | intake mapping, whitelist, user-triggered intake, SHIPMENT-BUNDLE 3.6.0 item list (25.3.1), intake customer state, `outboundNumber`, `reservationId`, K3, Item gate, IR-1…IR-20, OD-R10-1…5 (four decided) |
| Slice table | DL-1…DL-4 | adds DL-5, DL-6, DL-7 |

No YAML block and no contract file was edited; 3.6.0 is listed here and applied by the DL-5 code.

**Text revision after the CT-APR-02 review `docs/records/reviews/MOD-0183/2026-11-12-1e75cb36.md` (2026-11-12).** F-1: §13.1 gets
the "HTTP answer (3.6.0)" and "Evidence row" columns and the "Two keys" rule; §13, 25.1, 25.3 and 25.3.1 item 1 follow it. F-2:
SB-17 / SB-18 marked as replaced; 25.8 and the slice paragraphs say so. F-3: the Item order in 25.6 / 25.7, OD-R10-6. F-4: 25.11
Audited Events, IR-21. F-5: §25 DL-5 exception in Repo Scope; the 3.6.0 operation shape in 25.3.1; the patch file as a gate.
F-6: different company → 404, missing → 422 `SOURCE_LEGAL_ENTITY_MISSING`. F-7: picker data rule, IR-16 widened. F-8: the eight
text fixes. F-9: port 5066 in §8 and §15 (the quoted Phase A decision near the top keeps its original wording). Also R10-9: 3.6.0
item 3, `customerRef` as `type: string`, `format: uuid`.

### 25.11 Audited Events

AUD-001 (`module-pack-standard.md` §10.1) is written here because r10 adds a write command; it covers every write command of the
module. Path `b`: SupplyChain forwards to the central log through BL-501 (`AddCentralAudit`, `…/Api/Program.cs:189`;
`SupplyChainCentralAuditScope`), which records a command only when its response is successful (`Response.IsSuccessful`,
`…/Application/Common/Response.cs:4-6`). BL-501 does not derive the operation name: each command **declares** it through `ICentralAuditDeclaration`
(`CentralAuditMetadata` from `SupplyChainCentralAudit.For(module, operation, entity)`; operations `Create`, `Update`,
`LifecycleTransition` at `…/Application/Common/SupplyChainCentralAudit.cs:31-33`). The intake command declares it the same way as
`CreateShipmentCommand` (`…/Shipments/Commands/CreateShipmentCommand.cs:6-11`): module `ShipmentModule`, operation `Create`,
entity `Shipment`, `CentralAuditEntityId` = `null` because the repository enlists with the id of the shipment it wrote
(`ShipmentRepository.cs:265`). The declaration test pins the number of declared commands (`CentralAuditDeclarationTests.cs:25`,
19 today); DL-5 raises it to 20 in the same change. The intake command's type name is fixed in DL-5. BL-501 has
no details field, so failed outcomes keep the equivalent in-product traces named below. No command is K2 class (it changes no
identity, permission, tenant state, GxP record or special-category personal data).

| Command | Event (BL-501 operation) | Object | Path | What is recorded | Exception + reason |
|---|---|---|---|---|---|
| `CreateShipmentCommand` | `Create` (declared) | Shipment | b | successful create; actor, tenant, company, correlation | — |
| `TransitionShipmentCommand` (every transition of the frozen state model, dispatch included) | `LifecycleTransition` (declared) | Shipment | b | successful transition; failed dispatch outcomes also in `sce_shipment_audit` (§23.4, v1 interim) | — |
| `CapturePodCommand` | `Update` (declared) | Shipment (POD) | b | successful capture; no PII from the POD in the record | — |
| intake command (`intakeWarehouseOutbound`, r10) | `Create` (declared, as `CreateShipmentCommand`) | Shipment | b | successful intake (201); a replay (200) adds no record; a refused intake is traced by its `sce_shipment_source_evidence` row (§13.1), never with `shipTo` | — |
| carrier assignment command (`assignShipmentCarrier`, r13, DL-10; type name fixed in DL-10) | `Update` (declared, `SupplyChainCentralAudit.cs:32`) | Shipment | b | successful assign, change or clear; actor, tenant, company, correlation; the detail BL-501 cannot hold (previous → new carrier, mode, source load, note) is the append-only `CarrierAssignments` entry on the shipment (§28.6); a replay adds no record and no entry; a refusal writes nothing | — |

Not written to any audit record: `shipTo` and every other address member, the outbound snapshot, tokens. Acceptance: IR-21.

## 26. Correlation root behind the Gateway (r11)

> Numbered §26 because r10 adds §25. r10 reached `main` (PR #426, CT-APR-01 row 2df5a5f8) while r11 was drafted; r11 was
> merged onto it, keeping both sections and resolving only the `status_note` line and the slice table.

**Cause.** Since WP-PLATFORM-AUDIT-INTX-01 FIX2/FIX3 the Gateway does not adopt a caller's `X-Correlation-Id`: it removes it and
forwards one it minted (`gateway/Diten.ApiGateway/Observability/CorrelationPropagationDelegatingHandler.cs:24-27`); the caller's
value travels apart on `X-Client-Correlation-Id` (`:32-36`). This is a security decision and stays. The service still required
each later command's correlation to equal the stored root, so on dev (2026-11-15, MOD-0177-FU01 recall tour, `SHP-95f19ef9…`)
every transition, POD and dispatch answered 400 `INVALID_REQUEST`, and every retry of an already committed command did too:

| Place | Check |
|---|---|
| `Application/Features/Shipments/Handlers/CommandHandlers/TransitionShipmentHandler.cs:31` | `s.CorrelationId != context.CorrelationId` → 400 |
| `Application/Features/Shipments/Handlers/CommandHandlers/CapturePodHandler.cs:17` | same → 400 |
| `Application/Features/Shipments/Dispatch/ShipmentDispatchCoordinator.cs:33` | same → 400 (Dispatched, and the CompensationFailed exit) |
| `Persistence/Features/Shipments/ShipmentRepository.cs:76` | stored receipt correlation ≠ request → 400 on replay (create, transition, POD) |

The service tests send one fixed correlation for every request (`ShipmentTests.cs:96`) and pin the 400 (`ShipmentTests.cs:181`),
so they could not see it; the G5 chain (2026-10-19) ran before FIX2 reached `main`.

**Decision.** Natig, 2026-11-15: option C — the service decides the root. Not chosen: A, matching on `X-Client-Correlation-Id`
(it makes a value the Gateway marks as caller-supplied the gate of a write; the root is readable anyway through
`lifecycleCorrelationId`, so the check protects nothing; the value is not guaranteed to be a UUID), and B, a body field (same
objection, plus a schema change on four commands).

### 26.1 Rules

| # | Rule |
|---|---|
| R11-1 | The shipment's root is the `X-Correlation-Id` the service received on `createShipment` (behind the Gateway: the Gateway's). It is stored as `Shipment.CorrelationId` and `LifecycleCorrelationId`, never changed, and returned as `lifecycleCorrelationId`. Warehouse intake: R11-8. |
| R11-2 | `transitionShipment`, `captureProofOfDelivery` and the dispatch coordinator do not compare the request's correlation with the root. A different correlation is not a refusal. The checks in the table above are removed; no other check moves. |
| R11-3 | Every lifecycle entry, outbox event and `PodCaptured` keeps carrying the stored root (`ShipmentRepository.cs:221,235,244` already do); `causationId` stays the command id. |
| R11-4 | The request's correlation is the command's trace: it is the response `X-Correlation-Id` and `error.correlationId`, it is written on the command's idempotency receipt (as today, `ShipmentRepository.cs:249`; for intake: the HTTP `warehouse-intake` receipt, while the internal `create` receipt keeps the root, `WarehouseIntakeCoordinator.cs:59-60`, §13.1 "Two keys") and on its log lines (`CorrelationIdEnricher`), and §23.1 still forwards it to INVENTORY at dispatch. |
| R11-5 | Replay: a receipt is found by (tenant, legal entity, operation, key). Same fingerprint → the original result with `idempotentReplay: true` and the **current** request's correlation in the header; the correlation is not compared. Different fingerprint → 409 `IDEMPOTENCY_KEY_REUSED` as today. (SupplierPerformance RP13 already behaves so: `SupplierPerformanceReplayTests.cs:296`.) |
| R11-6 | No caller value decides a root or gates a write: `X-Client-Correlation-Id` is not read by the service. Scope, permissions, idempotency and the 400 for a missing or non-UUID `X-Correlation-Id` (§13) are unchanged. |
| R11-7 | Web: the details page no longer sends `lifecycleCorrelationId` as the command's `X-Correlation-Id` (`details.js:22-23,213`); each intent mints one UUID and keeps it for its retries, as `create.js:11` does. The browser no longer needs the root. |
| R11-8 | Warehouse intake (§13, §25.3; Natig 2026-11-16, option C applied to intake): the root of an intake shipment is the caller correlation of the **first** intake request that prepares its intent (behind the Gateway: the Gateway's), stored on the intent and the shipment. A retry with the same `Idempotency-Key`, a resumed intent after `COMMIT_FAILED`, and a later intake of an already committed outbound use the **stored** root; the request's correlation is not compared with it (at `WarehouseIntakeCoordinator.cs:55-56` only the caller correlation leaves the compared set; the upstream and envelope correlations stay in it) and is only the command's trace (R11-4). `CONFLICTING_PERSISTED_ROOT` stays only for an upstream or envelope correlation that differs from the stored root, which the user-triggered operation does not pass (§13.1). `CONFLICTING_CORRELATION` is unchanged (the operation supplies one correlation, so it is not reachable). |

### 26.2 Contract: SHIPMENT-BUNDLE 3.5.1

Description-only change, proposal `docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.5.1-PROPOSAL.md`, patch
`SHIPMENT-BUNDLE-3.5.1.patch` in the same folder (`git apply --check` passes against 3.5.0 on `main` @ `6ef2c884b`): `info.version`
3.5.0 → 3.5.1; `components/parameters/CorrelationId` says its "event correlation equals request correlation" sentence holds for
Shipments only on `createShipment`; `createShipment`, `transitionShipment` and `captureProofOfDelivery` state R11-1, R11-2 and
R11-5. No path, parameter, schema, status code, error code or example changes; Loads, Returns and Claims text is untouched.
Single writer MVP-6 CT; applied by DL-8 under the §26 DL-8 exception. r10's planned intake version (§25.3.1) was then to be cut from
3.5.1; r12: 3.6.0 (MOD-0186 Returns correlation) is cut from 3.5.1, and the intake version is 3.7.0, cut from 3.6.0.

### 26.3 Shipment Details without GUIDs

Measured on dev 2026-11-15 and in code:

| What the user saw | Cause | r11 |
|---|---|---|
| "Yaşam Döngüsü Kökü" with a bare GUID | `Details.cshtml:26` (`LifecycleRoot`), `details.js:184` | row removed; §24.4's Details list never named it; the `LifecycleRoot` key leaves the 7 `ShipmentsIndex.*.resx` |
| Carrier and load as raw ids | `details.js:185` (`carrierId`, `loadId`) | rows removed, as above (not in §24.4's list); a later revision may show carrier name and load number |
| "Ad alınamadı c3d4e5f6-…0002" on a line | bulk-read has no such SKU (`SupplyChainShipmentsController.cs:561,617`); the id is a PRODUCT-MASTER contract example (`product-master-bundle.openapi.yaml:498`), not a dev SKU — data, not code | §24.4 / SB-10 change: an unresolved SKU, location, lot or warehouse shows only the localized "name unavailable" text, no reference (the r9 customer rule for every name cell). This resolves the SB-10 ↔ SB-20 conflict in favour of SB-20 |
| Header `SHP-95f19ef9…` | the number itself is `SHP-{id:N}` (`CreateShipmentHandler.cs:33`) | unchanged: the SHP record-code follow-up (§24.7 note) stays out of this version |

§24.4 "Failure" is read with r11: the reference is not shown for any name cell. SB-10 is replaced by CR-6.

**r13 (§28.5, DL-10):** the "later revision" of the carrier / load row is r13. DL-9 removes the raw-id rows; DL-10 adds a Carrier
row (carrier `displayName`) and a Load row (`loadNumber` of the shipment's non-Cancelled, non-Completed load, read from `queryLoads`),
each showing only the localized "name unavailable" / "none" text when it cannot be resolved — never an id. CR-6 holds for both.
If DL-10 lands before DL-9, DL-10 removes the raw-id rows itself.

Two more places on the Details page:

- **Support reference in an error message** (`details.js:80-81`, `:196-197`, `error.correlationId`): kept, as the one allowed
  id-like text besides the shipment number. It is the trace the user quotes to support, not a record identity, it appears only
  after a failed action, and it is labelled with the localized "Support reference" text. It is never shown in a data cell.
- **Intake shipments** (r10 DL-5): the source cell (`detailSource`, `details.js:182`) shows the localized "Warehouse outbound"
  text and `outboundNumber` when the snapshot has one, never `SourceDocumentId` (the outbound id); the ship-to cell
  (`detailShipTo`, `:183`) shows only the localized "Address kept in Warehouse" text, never `ShipToReference`
  (`warehouse-outbound:<id>:ship-to`, `WarehouseShipmentMapper.cs:49,51`): an intake shipment stores no address (§25.2,
  R10-8), so none is read or shown. The "Warehouse outbound" and "Address kept in Warehouse" texts are new
  `ShipmentsIndex.*.resx` keys in all 7 languages, written with the DL-5 screen texts. DL-9 writes the rule; an intake shipment exists only after DL-5, which measures it (CR-6).

### 26.4 Not changed

Lifecycle, permissions, scope, status and error codes, event payloads, §23 posting and compensation, the intake rules of §13,
the Web adapters' scope handling, and every MOD-0184…0187 file.

### 26.5 Other modules (not in r11)

The same pattern breaks behind the Gateway, but there it is the normative rule of each module's frozen annex, so it needs that
module's own revision and annex version; r11 does not touch them:

| Module | Code | Annex rule |
|---|---|---|
| MOD-0186 Returns | `Persistence/Features/Returns/ReturnRepository.cs:31,71,109`: create needs request = shipment root; 409 `CORRELATION_ROOT_MISMATCH` | `returns-semantics-v3.0.0.md:9,30-31,66-67,76` |
| MOD-0187 Claims | `Persistence/Features/Claims/ClaimRepository.cs:32,71,102`: 409 `CLAIM_CORRELATION_MISMATCH` | `claims-semantics-v3.0.0.md:8,121-139` (D187-05) |
| MOD-0185 Loads | `Persistence/Features/Loads/LoadRepository.cs:17,45`: 409 `CORRELATION_ROOT_MISMATCH` | `loads-semantics-v3.1.0.md:85,130,139` (D185-ROOT-ACQ-01) |

Not affected: MOD-0190, MOD-0192, MOD-0147. The intake coordinator (`WarehouseIntakeCoordinator.cs:26-28,55`) has no caller behind
the Gateway today. r10's user-triggered intake (§25.3) would answer 409 on every Gateway retry, because `:55-56` compares the
new Gateway correlation with the stored root; R11-8 (Natig 2026-11-16) removes that comparison for the caller correlation.

### 26.6 Urgency

DL-8 first: Shipments transitions, POD, dispatch and replay block the MOD-0177-FU01 tour on dev. DL-9 second (rule breach, the
tour is not blocked). The §26.5 revisions next, in the order Returns, Claims, Loads.

### 26.7 Acceptance and sabotage

Service tests under `services/Diten.SupplyChainService/tests/**/Shipments/**` and `ShipmentTests.cs`; Web tests in
`frontend/Diten.Web.Tests/JavaScript/ShipmentDetailActionTests.cs`, `ShipmentDetailsDateNodeTests.cs` and the details controller tests.

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| CR-1 | Create with correlation c1, then transition Planned, Dispatched, InTransit and POD each with a new correlation: all succeed; `ShipmentTests.cs:181` becomes "a different correlation is accepted" | Restoring `TransitionShipmentHandler.cs:31` turns it red |
| CR-2 | Same as CR-1 for dispatch through the coordinator and for the CompensationFailed exit | Restoring `ShipmentDispatchCoordinator.cs:33` turns it red |
| CR-3 | Every lifecycle entry and outbox event of CR-1 carries c1; the transition receipts carry their own request correlations | Writing the request correlation into the event envelope turns it red |
| CR-4 | Replay of create, transition and POD with the same key and body and a new correlation: original result, `idempotentReplay: true`, header = the new correlation, no second write or event; a changed body → 409 `IDEMPOTENCY_KEY_REUSED` | Restoring `ShipmentRepository.cs:76` turns it red |
| CR-5 | Through the real Gateway (lane stack), a transition and a POD on a shipment created through the Gateway succeed; `X-Client-Correlation-Id` sent by the caller changes nothing | — (E4 evidence) |
| CR-6 | Details page: no GUID in any visible text, `title` or tooltip, 7 languages, for a manual shipment with an unknown SKU, location and lot, a carrier and a load, and (from DL-5 on) for an intake shipment with and without `outboundNumber` (ship-to cell: the "Address kept in Warehouse" text only); the only id-like texts are the shipment number (until the SHP follow-up) and, after a failed action, the labelled support reference | Showing the reference in a failure cell, or `SourceDocumentId` / `ShipToReference` of an intake shipment, turns it red |
| CR-7 | `details.js` sends a fresh UUID per intent, the same one on its retries, never `lifecycleCorrelationId` | Sending the root turns it red |
| CR-8 | 3.5.1 applied exactly (`git apply` of the patch, `info.version` 3.5.1, all contract example tests green); `ContractErrorCodeParityTests` unchanged | Any other contract byte turns it red |
| CR-9 | Intake through the coordinator: the first call with c1 prepares the intent with root c1; a retry with the same key and c2, a resume after `COMMIT_FAILED` with c3, and a later intake of the committed outbound with c4 all succeed with root c1 and no `CONFLICTING_PERSISTED_ROOT` evidence row; a later call whose envelope correlation equals that call's own caller correlation c5 (≠ c1) still gives `CONFLICTING_PERSISTED_ROOT` (an envelope ≠ the caller gives `CONFLICTING_CORRELATION` first, `:26-28`) | Restoring the caller check at `WarehouseIntakeCoordinator.cs:55-56` turns it red |

The phase-1 gates (`./scripts/run_phase1_gates.sh`, `DOTNET_ROOT=$HOME/.dotnet`) and the Python script tests run before any PR.

### 26.8 Revision r11 — what changed and why

| Place | r9 / r10 | r11 |
|---|---|---|
| Front matter `status_note` | r9 / r10 | r11 draft added |
| §5 Repo Scope | DL-1, DL-3 exceptions | adds the §26 DL-8 exception (3.5.1 patch + contract test helper) |
| §8 | correlation "exactly as frozen contract v1 specifies" | adds R11-1 in one sentence |
| §13.1 `CONFLICTING_PERSISTED_ROOT`, R11-1 | caller correlation compared with the stored intake root (409 on every Gateway retry) | R11-8: stored root used, caller not compared; CR-9 (Natig 2026-11-16) |
| §16 | "command's correlation preserved across events" | read as "the root is carried"; re-measured by CR-3 / CR-5 |
| §24.4 Details page, SB-10 | reference shown for an unresolved line reference | one sentence marks it replaced; §26.3 rules no reference in any name cell, a labelled support reference, intake source and ship-to cells; SB-10 replaced by CR-6 |
| §13.1 "Two keys", R11-4 | replay "fingerprint, then correlation" | fingerprint only; which correlation each intake receipt stores |
| §5 Repo Scope (§25 DL-5 exception), 25.3.1, IR-17, §25.7 DL-5 gate | 3.5.0 → 3.6.0 | 3.5.1 → 3.6.0; DL-5 waits for DL-8 |
| §5 Repo Scope | Web tests not listed | Shipment Web test paths under `frontend/Diten.Web.Tests/` |
| IR-14, 25.6, §25.7 DL-7 gate, DL-7 note | WAREHOUSE-OUTBOUND 1.1.0 and WMS-BUNDLE 1.2.0 | gate on content ("first versions with `Item`"), expected WAREHOUSE-OUTBOUND 1.2.0 and WMS-BUNDLE 1.4.0 (MOD-0178 owner, 2026-11-16) |
| Slice note (DL-5 gate summary) | r10 approved, WMS-BUNDLE 1.1.0 FROZEN | adds DL-8 / SHIPMENT-BUNDLE 3.5.1 on `main` |
| §26 | — | new |
| Slice table | DL-1…DL-4 (r10: DL-5…DL-7) | DL-8, DL-9 |

Nothing else in §1–§25 changed than the rows of this table; no YAML block was edited. Owner decisions of r11: `docs/records/decisions/2026-11/mod0183-r11-owner-decisions-2026-11-16.md`.

## 27. Revision r12 — intake contract version 3.7.0

**Cause.** Up to r11 the DL-5 intake contract version was numbered SHIPMENT-BUNDLE 3.6.0 (R10-5, R10-7, R10-9). MOD-0186 r12
(Returns correlation root behind the Gateway, option C) took 3.6.0 with a written and reviewed patch,
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.6.0-PROPOSAL.md` / `SHIPMENT-BUNDLE-3.6.0.patch`, cut from 3.5.1;
the intake patch was not yet written. The MVP-6 owner (Beste) left the number to the CT; CT decision 2026-11-25:
3.6.0 = MOD-0186 Returns correlation, 3.7.0 = MOD-0183 intake. Record:
`docs/records/decisions/2026-11/shipment-bundle-version-assignment-ct-decision-01.md`.

**Order.** DL-8 publishes 3.5.1 (§26.2) → MOD-0186 DL-6 applies 3.6.0 and re-pins the docs-path target (step 1) → this pack's
DL-5 applies 3.7.0, cut from 3.6.0, and re-pins it again (step 2). The 3.7.0 patch is
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.7.0-intake.patch` (to be written; the name keeps the intake apart from MOD-0186's
`SHIPMENT-BUNDLE-3.6.0.patch`).

| Place | r11 | r12 |
|---|---|---|
| Front matter `status_note`, new `revision` | r11 draft | r11 approved (6c8c5c95); r12 awaits CT-APR-02 and a CT-APR-01 row |
| §5 Repo Scope (§25 DL-5 exception) | 3.5.1 → 3.6.0, `SHIPMENT-BUNDLE-3.6.0.patch` | 3.6.0 → 3.7.0, `SHIPMENT-BUNDLE-3.7.0-intake.patch`; second of two re-pins |
| §13.1, §25 intro, 25.1, 25.3, 25.4 | 3.6.0; column "HTTP answer (3.6.0)" | 3.7.0; column "HTTP answer (3.7.0)" |
| 25.3.1 heading and text | 3.6.0 cut from 3.5.1 | 3.7.0 cut from 3.6.0; order; re-pin in two steps; patch check on 3.6.0 |
| §25.7 DL-5 gate | DL-8 with 3.5.1 on `main`; 3.6.0 patch | adds MOD-0186 DL-6 with 3.6.0 and its re-pin on `main`; 3.7.0 patch |
| IR-17 | 3.6.0 applied; pins the 3.6.0 file | 3.7.0 applied on 3.6.0; pins the 3.7.0 file (step 2) |
| 25.9 OD-R10-1, OD-R10-3, patch and re-pin items | 3.6.0 | 3.7.0 (the R10 record keeps "3.6.0"); re-pin owner MVP-6 CT (Beste) |
| §26.2 last sentence | intake version cut from 3.5.1 | 3.6.0 = MOD-0186, intake 3.7.0 cut from 3.6.0 |
| Slice table DL-5 row, slice note | 3.6.0 | 3.7.0; gate summary adds MOD-0186 DL-6 / 3.6.0 |

Not changed: behaviour, the intake items 1–3 (25.3.1), every AC (IR-1…IR-21, CR-1…CR-9) and its sabotage, the slices and their
evidence levels. 25.10 and 26.8 stay as history (they say 3.6.0 for what r10 / r11 wrote). No contract file, YAML block or
docs-path pin is changed by r12. CT-APR-01 note proposed for r12: "only DL-5, DL-6, DL-7" (as r10; r12 changes only their contract
version).

## 28. Shipment carrier assignment — D-16 (r13)

> **DRAFT revision.** r13 awaits an independent CT-APR-02 review and a version-bound CT-APR-01 row (author `bestepullukcu-alt`,
> approver Ali / GMG-ERP). It authorizes no code, contract, Gateway, catalog or translation change. Until its row exists, r10 / r11
> stand as approved and r12 as its own row says.

**Cause.** Process-gap plan item D-16 (K-045, K-057): "Sevkiyata taşıyıcı / yük atama; hasar talebinde taşıyıcı seçimi bununla
kendiliğinden açılır" (`docs/records/audits/2026-12/surec-fark-duzeltme-plani-2026-12-01.md:55`). Up to r12 the conceptual command
"assign carrier/load references" (§3) had no surface: §21 kept it unimplemented "without an approved frozen assignment surface", and
no production code writes `Shipment.CarrierId` or `Shipment.LoadPlanId` (measured below). The K-045 / K-057 source texts are not in
the repository (OI-R13-3).

**Decision.** Owner decision CCC-74 (Beste, 2026-12-07): "Hepsi CT önerisi gibi" for the seven questions of
`docs/records/decisions/2026-12/mod0183-d16-shipment-carrier-load-assignment-owner-decision-01-DRAFT.md` §3 — Karar 1 → 1-A, 2 → 2-C,
3 → 3-B, 4 → 4-B with no segregation of duties, 5 → 5-A, 6 → 6-A, 7 → 7-C (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md:84`, CT chain;
the `origin/main` copy ends at CCC-69).
The name "D-16" is the process-gap plan item; it is unrelated to the D-16 decisions of MOD-0177, MOD-0180 and WP-0180-DL4/DL5.

### 28.1 Measurements (r13)

Read on `origin/main` `971652cb7` unless marked "CT chain" (`.claude/worktrees/wms-ct-01`, HEAD `95921da63`; first measured at
`9b10faefa`, and `git diff 9b10faefa 95921da63` is empty for `services`, `frontend`, `gateway`, `docs/analysis` and
`execution/approvals`; `origin/main` is not an ancestor of it, measured). Line numbers are those refs'.

| Measurement | Source |
|---|---|
| Fields exist: `Guid? CarrierId`, `Guid? LoadPlanId` | `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Domain/Features/Shipments/Shipment.cs:19-20` |
| Projected as `carrierId` and `loadId = s.LoadPlanId` | `…/Application/Features/Shipments/ShipmentProjection.cs:17-18` |
| Carried on lifecycle event payloads | `…/Persistence/Features/Shipments/ShipmentRepository.cs:238` |
| No writer: `git grep -E 'CarrierId\s*=\|LoadPlanId\s*='` under `services/Diten.SupplyChainService/src` finds only `ClaimModels.cs:41` and `LoadModels.cs:47` (Claim and Load objects), none on a Shipment | git grep, both refs |
| Five service endpoints, none for assignment | `…/Api/Controllers/ShipmentsController.cs:13-30` |
| Contract version: `origin/main` 3.6.0; CT chain 3.5.1 | `docs/analysis/contracts/shipment-bundle.openapi.yaml:15` |
| `CreateShipmentCommand` takes no carrier or load | `shipment-bundle.openapi.yaml:3392-3405` |
| `ShipmentResponse` (reused as the 200 body) | `shipment-bundle.openapi.yaml:3432-3440` |
| `queryLoads` filters only `status`, `carrierId`; unpaged list of `loadId`, `loadNumber`, `carrierId`, `shipmentIds`, `status` | `shipment-bundle.openapi.yaml:512-560` |
| `LoadStatus`: Draft, Planned, Tendered, Accepted, Dispatched, Completed, Cancelled | `shipment-bundle.openapi.yaml:3373` |
| Existing codes reused by r13: `SHIPMENT_NOT_FOUND`, `SHIPMENT_NOT_ELIGIBLE`, `SHIPMENT_CARRIER_MISMATCH`, `CARRIER_NOT_FOUND`, `LOAD_NOT_FOUND` | `…/Application/Common/ContractErrorCodes.cs:44`, `:48`, `:51`, `:62`, `:68` |
| Contract convention: `Unprocessable` = "Is kurali veya lifecycle gecisi gecersiz"; `Conflict` = "Idempotency veya tekillik cakismasi"; `INVALID_SHIPMENT_TRANSITION` is a 422 example | `shipment-bundle.openapi.yaml` components `Conflict`, `Unprocessable` (`:3841-3858`) |
| Load pattern: carriers read as `api/shipment-bundle/carriers?status=Active`, missing → 404 `CARRIER_NOT_FOUND`; shipment status Draft / Planned else 422 `SHIPMENT_NOT_ELIGIBLE`; carrier differs → 422 `SHIPMENT_CARRIER_MISMATCH` | `…/Infrastructure/Features/Loads/LoadReferenceReader.cs:60-62`, `:69-70` |
| Reads carry the caller's `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id`; base address `Loads:ReferenceBaseUrl` | `LoadReferenceReader.cs:44`, `:47` |
| In-service reference readers: `AddHttpClient<ILoadReferenceReader, LoadReferenceReader>` (5 s), Returns and Claims the same; their Development base URLs `Loads` / `Returns` / `Claims:ReferenceBaseUrl` = `http://127.0.0.1:5066/` (the service itself); cross-service `LegalEntity` / `Inventory` = `http://127.0.0.1:5000/` (Gateway); no `Shipments` section today | `…/Api/Program.cs:85`, `:99`, `:101`; `…/Api/appsettings.Development.json:3`, `:6`, `:9`, `:12`, `:15`; `appsettings.json` has none of these keys |
| Shipment command with a remote call checks the receipt first, then visibility: `FindReceiptAsync` then `GetAsync` → 404 | `…/Application/Features/Shipments/Dispatch/ShipmentDispatchCoordinator.cs:29-32`; in-transaction the same order in `ShipmentRepository.cs:201-204` |
| A conditional write that matches nothing → 503 `PERSISTENCE_UNAVAILABLE` (load precedent) | `LoadRepository.cs:63` |
| Web Details error text: no entry for `DEPENDENCY_RESPONSE_INVALID`; a 502 falls to the generic validation text | `frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Shipments/details.js:63-69` (both refs) |
| Load membership: `load_assignments` unique on `ShipmentId`; released only when the load is Cancelled | `…/Persistence/Features/Loads/LoadSchema.cs:13`; `LoadRepository.cs:55`, `:61` |
| Scope filter `TenantId`, `LegalEntityId`, `!IsDeleted`; invisible → 404 `SHIPMENT_NOT_FOUND` | `ShipmentRepository.cs:16`, `:78` |
| Shipment state machine | `…/Domain/Features/Shipments/ShipmentLifecycle.cs:6-11`; `ShipmentStatus.cs:2` |
| Claims: carrier on a claim must equal the shipment's, else 422 `CLAIM_CARRIER_MISMATCH`; claims only on Dispatched or later | `…/Domain/Features/Claims/ClaimLifecycle.cs:10-11` |
| BL-501 operations `Create`, `Update`, `LifecycleTransition`; declared-command count 19 | `…/Application/Common/SupplyChainCentralAudit.cs:31-33`; `tests/…/CentralAudit/CentralAuditDeclarationTests.cs:25` |
| Six permission constants, no `assign` | `…/Infrastructure/Authorization/ShipmentPermissions.cs:4-9` |
| No `supplychain.*.assign` key anywhere | git grep, `origin/main` |
| `assign` verb label exists: `frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/perm-label.js:56`; `ActionVerb_Assign` in all 7 `RoleAssignmentsIndex.*.resx`; bound at `Views/Governance/RoleAssignments/_IndexL10n.cshtml:177` | `frontend/Diten.Web/…`, counted per language |
| Gateway: shipment routes one by one, no assignment route; Carriers and Loads routes exist | `gateway/Diten.ApiGateway/ocelot.json:6533`, `:6550`, `:6566`, `:6582`; `:6598`, `:6631` |
| Web Details: raw `CarrierId` / `LoadId` rows on `origin/main` (`Details.cshtml:27`, `details.js:183`); removed on the CT chain (DL-9) | both refs |
| `ShipmentsIndex.*.resx`: 140 keys in each of 7 on `origin/main`; 137 on the CT chain | count of `<data name=` per file |
| Web adapter routes: no assignment route | `frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs:51-335` |
| No SHIPMENT-BUNDLE patch above 3.6.0 in `docs/roadmap/plans/mvp6-integration-wp-p1-01/` | `git ls-tree`, both refs |

Not measured: the live Carriers / Loads reads through the Gateway; how a new permission key reaches the Platform catalog from the
manifest; the default role templates (the draft cites `mod0185-d15-…-01.md:40` for "Admin / Viewer only"); `pack_approval.py check`
for MOD-0183 in strict (main) mode.

### 28.2 Rules

| # | Rule |
|---|---|
| CA-R1 | **One operation, one writer.** `assignShipmentCarrier` (`POST /api/shipment-bundle/shipments/{shipmentId}/carrier-assignment`) is the only writer of `Shipment.CarrierId`. Create, transition, POD, dispatch and intake never write it. MOD-0185 never writes a shipment (its rule is unchanged). |
| CA-R2 | **No `loadId`.** The operation never writes `Shipment.LoadPlanId`; `loadId` keeps its value (null on every record today). Load membership has one source, MOD-0185's `load_assignments`. A stale shadow copy would make `LoadReferenceReader.cs:71` refuse re-planning with 409 after a load is cancelled. |
| CA-R3 | **Three modes.** `Direct` — the caller picks a carrier (`carrierId` required). `FromLoad` — the service copies the carrier of the shipment's binding load (no `carrierId` in the body). `Clear` — sets the carrier to null (no `carrierId`). A body that breaks this → 400 `INVALID_REQUEST` with `details.field`. **No-change rule (CT-APR-02):** a request that would leave the carrier as it is — `Clear` on an empty carrier, `Direct` or `FromLoad` resolving to the current carrier — is refused with 422 `SHIPMENT_NOT_ELIGIBLE`, `details.reason: NO_CHANGE`, in Draft and Planned; nothing is written (no history entry, no audit record, no receipt). In the other statuses the CA-R6 reasons take precedence (STATUS_LOCKED, then CARRIER_ALREADY_SET), so in Dispatched with a carrier set, `Direct` to the same carrier answers `CARRIER_ALREADY_SET`; in Dispatched with no carrier, `Clear` answers `NO_CHANGE`. |
| CA-R4 | **Carrier must be Active and in scope.** The service reads `queryCarriers?status=Active` for the caller's tenant and company and looks the id up in it (the `LoadReferenceReader.cs:60-62` pattern); absent → 404 `CARRIER_NOT_FOUND` (another company's, Suspended and Retired carriers alike; no existence leak). For `FromLoad` the copied carrier passes the same check. |
| CA-R5 | **Binding load.** The binding load is the load whose `shipmentIds` holds the shipment and whose status is neither Cancelled nor Completed, found by reading `queryLoads` (all pages, if a later version pages it). If one exists, the resulting carrier must equal the load's `carrierId`, else 422 `SHIPMENT_CARRIER_MISMATCH`; `Clear` is refused the same way. `FromLoad` with no binding load → 404 `LOAD_NOT_FOUND`. More than one binding load → 502 `DEPENDENCY_RESPONSE_INVALID`, logged as an integrity fault. No load endpoint is added (XMC-001). |
| CA-R6 | **State rule (Karar 3 → 3-B).** Draft, Planned: assign, change and clear allowed; note optional. Dispatched, InTransit, Exception: only a first assignment (`Direct` or `FromLoad` while the carrier is null), with a mandatory note; a change or `Clear` → 422 `SHIPMENT_NOT_ELIGIBLE`, `details.reason: CARRIER_ALREADY_SET`. Delivered, Closed, Cancelled: locked → 422 `SHIPMENT_NOT_ELIGIBLE`, `details.reason: STATUS_LOCKED`. Reason precedence: `STATUS_LOCKED` → `CARRIER_ALREADY_SET` → `NO_CHANGE` (CA-R3). **Lost race (CT-APR-02):** the decision is re-applied inside the write transaction to the record read there (the `MutateAsync` pattern, `ShipmentRepository.cs:201-204`); if its status or carrier differs from what the earlier checks and reads were based on, nothing is written and the request is evaluated once more from step 3 of the check order below with fresh reads; a second difference answers 503 `PERSISTENCE_UNAVAILABLE` (`LoadRepository.cs:63` precedent), nothing written. |
| CA-R7 | **Note.** Trimmed, max 1000 (`ShipmentNoteRules.cs:15`); required in Dispatched, InTransit, Exception (missing → 400 `INVALID_REQUEST`, `details.field: note`). It is stored on the history entry only, never on an event. |
| CA-R8 | **Idempotency.** `Idempotency-Key` and a UUID `X-Correlation-Id` are required (§8, §12). Receipt operation `carrier-assignment`, keyed by (tenant, company, operation, key), fingerprint = shipment id + body. Same key and body → the first result with `idempotentReplay: true`, no second carrier write, history entry or audit record (R11-5 applies: the correlation is not compared). Same key, other body → 409 `IDEMPOTENCY_KEY_REUSED`. Only a 200 is stored as a receipt; a refusal is evaluated again on retry. |
| CA-R9 | **Scope.** Tenant only from the JWT; company only from `X-Legal-Entity-Id` validated against MDM (§4); never from the body. Another tenant's, another company's or a deleted shipment → 404 `SHIPMENT_NOT_FOUND` **before** any Carriers or Loads read, so no read reveals a record. No delete exists; history entries are never removed. |
| CA-R10 | **Reads.** Carriers and Loads are read over HTTP with the caller's `Authorization`, `X-Tenant-Id`, `X-Legal-Entity-Id` and correlation, as `LoadReferenceReader.cs:44-47` does, by the new `ShipmentCarrierReferenceReader` (interface `IShipmentCarrierReferenceReader`), registered with `AddHttpClient` and a 5 s timeout like `Program.cs:85`. Base address: configuration key `Shipments:ReferenceBaseUrl` (the `{Feature}:ReferenceBaseUrl` pattern of `LoadReferenceReader.cs:44`); Development value `http://127.0.0.1:5066/`, as `Loads` / `Returns` / `Claims` (`appsettings.Development.json:3`, `:6`, `:15`). An absent or non-http(s) value → 503 `DEPENDENCY_UNAVAILABLE`, fail-closed (`LoadReferenceReader.cs:45`); `appsettings.json` carries none of these keys today, so a non-Development host needs the key set by its deployment (not set here). **AGENTS.md §3:** 5066 is the SupplyChain row of the port table (`AGENTS.md:80`); the "Web (5001) only through the Gateway (5000)" rule (`AGENTS.md:29`, `:89`) binds the frontend and is unchanged — the Web adapter still calls the Gateway (§28.5). Carriers and Loads are features of the same `Diten.SupplyChainService`, so the read stays in the service like the Loads, Returns and Claims readers; cross-service reads (LegalEntity, Inventory) go through 5000 (`appsettings.Development.json:9`, `:12`). No port is added. 5xx, 401 / 403, timeout or no connection → 503 `DEPENDENCY_UNAVAILABLE`; an unreadable or schema-breaking body → 502 `DEPENDENCY_RESPONSE_INVALID` (the `LoadReferenceReader.cs:51-55` mapping). Nothing is written on any read failure. |
| CA-R11 | **No new event.** r13 publishes no event type and adds no outbox row for an assignment. The carrier reaches consumers through `getShipment` / `queryShipments` and the existing lifecycle payload (`ShipmentRepository.cs:238`) of the next transition. |
| CA-R12 | **MOD-0187 unchanged.** A claim's carrier checkbox depends on the shipment's `carrierId` (`frontend/Diten.Web/wwwroot/assets/js/SupplyChain/Claims/index.js:565`); once DL-10 writes a carrier it opens with no MOD-0187 code change. CA-R6 keeps the claim equality of `ClaimLifecycle.cs:11` intact: after dispatch a set carrier never changes. |

**Order of checks (CT-APR-02).** The order follows the closest precedent, a shipment command with a remote call
(`ShipmentDispatchCoordinator.cs:29-32`: receipt, then visibility, then the remote step) behind the request pipeline (schema
validation in `ValidationBehavior` before the handler). The first failing step answers; no later step runs.

| Step | Check | Answer | Why here |
|---|---|---|---|
| 1 | Headers and body shape: `Idempotency-Key`, UUID `X-Correlation-Id`, `mode`, `carrierId` presence per mode, UUID format, `note` length, no extra property (CA-R3, CA-R7) | 400 `INVALID_REQUEST` (`details.field`) | static; the pipeline validator runs before any handler |
| 2 | `supplychain.shipments.assign` | 403 `FORBIDDEN` | as the transition handler checks its key first |
| 3 | Receipt for (tenant, company, `carrier-assignment`, key) | same fingerprint → stored 200 replayed; other fingerprint → 409 `IDEMPOTENCY_KEY_REUSED` | a replay costs no read (`ShipmentDispatchCoordinator.cs:29`, `ShipmentRepository.cs:201-202`) |
| 4 | Shipment visible in scope | 404 `SHIPMENT_NOT_FOUND` | before any remote read (CA-R9) |
| 5 | Note required for the current status (CA-R7) | 400 `INVALID_REQUEST`, `details.field: note` | needs the status read in step 4 |
| 6 | State rule and no-change for `Direct` / `Clear` (CA-R6, CA-R3) | 422 `SHIPMENT_NOT_ELIGIBLE` (`STATUS_LOCKED`, `CARRIER_ALREADY_SET`, `NO_CHANGE`) | own record only; a locked shipment causes no remote read |
| 7 | Carriers read; Loads read (CA-R4, CA-R5, CA-R10) | 404 `CARRIER_NOT_FOUND`; 404 `LOAD_NOT_FOUND` (`FromLoad`); 502 `DEPENDENCY_RESPONSE_INVALID` (bad body or two binding loads); 503 `DEPENDENCY_UNAVAILABLE` | remote reads only for a request that can still succeed |
| 8 | `FromLoad` resolving to the current carrier (CA-R3) | 422 `SHIPMENT_NOT_ELIGIBLE`, `NO_CHANGE` | known only after the load read |
| 9 | Binding-load consistency (CA-R5) | 422 `SHIPMENT_CARRIER_MISMATCH` | needs both reads |
| 10 | Conditional write of carrier, history entry and receipt in one transaction (CA-R6 lost race) | 200 `ShipmentResponse`; second lost race 503 `PERSISTENCE_UNAVAILABLE` | atomicity (§28.6) |

### 28.3 Contract: SHIPMENT-BUNDLE 3.10.0 (no contract file is touched here)

Minor, additive version, cut from 3.9.0 (MOD-0185 DL-3), the next free number after the TT-5 order 3.6.0 → 3.7.0 (MOD-0183 DL-5)
→ 3.8.0 (MOD-0187 + MOD-0185 DL-2) → 3.9.0 (MOD-0185 DL-3) (MOD-0185 pack `:1154-1158`). No pack is renumbered; if DL-10 is ready
before 3.9.0, a number change is a separate CT decision (MOD-0185 pack `:1157-1158`). Single writer MVP-6 CT; proposal and patch
`docs/roadmap/plans/mvp6-integration-wp-p1-01/SHIPMENT-BUNDLE-3.10.0-PROPOSAL.md` / `SHIPMENT-BUNDLE-3.10.0.patch` (to be written,
`git apply --check` on 3.9.0); applied by DL-10 under the §28 DL-10 exception of Repo Scope.

1. **New operation** `assignShipmentCarrier`, `POST /shipments/{shipmentId}/carrier-assignment`, tag Shipments; parameters
   `LegalEntityId`, `ShipmentId`, `CorrelationId`, `IdempotencyKey` (as `transitionShipment`). Body `AssignShipmentCarrierCommand`,
   `additionalProperties: false`, `required: [mode]`: `mode` enum `Direct`, `FromLoad`, `Clear`; `carrierId` `[string, 'null']`,
   `format: uuid`; `note` `[string, 'null']`, `maxLength: 1000`. Responses: 200 `ShipmentResponse`; 400 `BadRequest`; 403
   `Forbidden`; 404 `NotFound` (`SHIPMENT_NOT_FOUND`, `CARRIER_NOT_FOUND`, `LOAD_NOT_FOUND`); 409 `Conflict` (`IDEMPOTENCY_KEY_REUSED`);
   422 `Unprocessable` (`SHIPMENT_NOT_ELIGIBLE` with `details.reason` `STATUS_LOCKED` / `CARRIER_ALREADY_SET` / `NO_CHANGE`,
   `SHIPMENT_CARRIER_MISMATCH`); 502 / 503 dependency answers (503 also `PERSISTENCE_UNAVAILABLE`, CA-R6); 500. Description states CA-R1…CA-R8 and the order of
   checks in short.
2. **`ShipmentDetail.carrierAssignments`** (optional, read-only): array of `ShipmentCarrierAssignment` — `sequence` (integer),
   `previousCarrierId` / `carrierId` (`[string, 'null']`, uuid), `mode`, `sourceLoadId` (`[string, 'null']`, uuid; set only for
   `FromLoad`), `note` (`[string, 'null']`), `occurredAt` (date-time), `correlationId` (uuid). Absent or empty on records written
   before DL-10. No existing schema narrows; `carrierId` / `loadId` on `ShipmentSummary` keep their meaning.
3. **No error code is added**: every code above exists in the contract and in `ContractErrorCodes` (§28.1), so
   `ContractErrorCodeParityTests` is unchanged. Examples are added only under the new operation.

### 28.4 Permission key and manifest action

- Service: `[HasPermission("supplychain.shipments.assign")]` on the new endpoint; without it → 403 `FORBIDDEN` (UAS-001: no
  redirect). `supplychain.shipments.dispatch` alone is not enough (PKS §2).
- `ShipmentPermissions.Assign = "supplychain.shipments.assign"` (new constant, DL-10); manifest action `ASSIGN_CARRIER` on
  `SHIPMENT_DETAILS`, Toolbar, Dangerous: no (§22); M-02, M-03, M-05 cover it.
- The picker and the Details names read Carriers (`supplychain.carriers.read`, `CarrierPermissions.cs:4`) and, for "take from
  load" and the load number, Loads (`supplychain.loads.read`) with the caller's token. A role that assigns needs both reads
  (OI-R13-6). Without `supplychain.loads.read` the Web hides the "take from load" mode and shows the "load unavailable" text; a
  `FromLoad` call then gets 503 `DEPENDENCY_UNAVAILABLE` from the Loads 403 (CA-R10).
- The `assign` verb already has its label bridge (§28.1), so no Governance file changes (no XMC-001 request).
- How the key reaches the Platform catalog and role grants follows §14's shared-seam rule; it is not measured here.

### 28.5 Screen: Shipment Details (Karar 5 → 5-A)

- **Toolbar action** "Assign Carrier" (`ASSIGN_CARRIER`), drawn only when the user holds `supplychain.shipments.assign`; hidden in
  Delivered, Closed and Cancelled, and in Dispatched, InTransit and Exception when a carrier is already set (the service still
  enforces CA-R6).
- **Offcanvas** `_CarrierAssignmentOffcanvas.cshtml` (the `_TransitionOffcanvas` pattern, §11): mode choice (choose a carrier /
  take from load / remove carrier — remove only in Draft and Planned with a carrier set); carrier "search and pick from list"
  (CCC-1 pattern: no UUID text box; only Active carriers of the scope); note with `maxlength="1000"` (the server limit, not the
  2000 of §11 open item 3) and a "required after dispatch" hint. One `X-Correlation-Id` per intent, kept for its retries (R11-7);
  one `Idempotency-Key` per intent.
- **Details rows:** "Carrier" shows the carrier `displayName`; "Load" shows the binding load's `loadNumber`; unresolved → the
  localized "name unavailable" / "none" text, never an id (CR-6, §26.3 r13 note).
- **History section:** the `carrierAssignments` entries, newest first: time, previous → new carrier name, mode, load number for
  `FromLoad`, note. The actor is recorded but not shown in r13 (no user-name read surface is defined here).
- **List and create form do not change** (5-A; no list-row action, no carrier field on create).
- **Web adapter** (`SupplyChainShipmentsController.cs`), all through the Gateway 5000, token and `X-Tenant-Id` /
  `X-Legal-Entity-Id` from the signed claims, never from the browser: one write route `POST api/{shipmentId:guid}/carrier-assignment`
  with `[ValidateAntiForgeryToken]` and the permission check; one picker route `GET api/carriers` (Active carriers, search; the Web checks `supplychain.shipments.assign` and the Gateway
  read needs `supplychain.carriers.read`, so the route answers 403 without either — CT-APR-02 note); the
  existing details read `GET api/{shipmentId:guid}` (`:197`) adds the carrier names and the load number. Route names are fixed by
  this list; no other route is added.
- **Localization** (`ShipmentsIndex.{en,tr,fr,es,zh,ar,ru}.resx`, all 7 together; values are written in DL-10, not here; an empty
  value, an English placeholder in another language or a key echoing its own name fails; a missing language means the slice is not
  done). New keys (25): `AssignCarrier`, `CarrierAssignmentMode`, `CarrierAssignmentModeDirect`, `CarrierAssignmentModeFromLoad`,
  `CarrierAssignmentModeClear`, `CarrierPicker`, `CarrierAssignmentNoteRequired`, `Carrier`, `Load`, `NoCarrier`, `NoLoad`,
  `CarrierAssignmentHistory`, `CarrierAssignmentPrevious`, `CarrierAssignmentNew`, `CarrierAssignmentSourceLoad`,
  `CarrierAssignmentAt`, `CarrierReadMissing`, `LoadReadMissing`, `ErrCarrierNotFound`, `ErrLoadNotFound`,
  `ErrShipmentCarrierMismatch`, `ErrCarrierAssignmentLocked`, `ErrCarrierAlreadySet`, `ErrDependencyResponseInvalid`,
  `ErrCarrierAssignmentNoChange` (CT-APR-02: 24th key for the 502 `DEPENDENCY_RESPONSE_INVALID` text — today a 502 falls to the
  generic validation text, `details.js:63-69`, and no existing key in the 140 / 137 means "the other module answered wrongly"; 25th
  key for the `NO_CHANGE` reason that the same fix adds, CA-R3). Meanings that bind the values: `ErrCarrierNotFound` = "the carrier
  was not found or is not active" (404 `CARRIER_NOT_FOUND` covers both, CA-R4); `ErrCarrierAssignmentLocked` = `STATUS_LOCKED`;
  `ErrCarrierAlreadySet` = `CARRIER_ALREADY_SET`; `ErrCarrierAssignmentNoChange` = `NO_CHANGE` ("the carrier is already so; nothing
  changed"). Reused existing keys: `PickerSearching`,
  `PickerNoResults`, `PickerUnavailable`, `NameUnavailable`, `Note`, `Cancel`, `Success`, `SupportReference`, `ErrInvalidRequest`,
  `ErrForbidden`, `ErrShipmentNotFound`, `ErrIdempotencyKeyReused`, `ErrDependencyUnavailable`. The key total after DL-10 is the
  base it lands on plus 25 (measured in DL-10).

### 28.6 Audited Events and history

AUD-001 row: §25.11 (`Update`, path `b`). The command declares `ICentralAuditDeclaration` with
`SupplyChainCentralAudit.For(ShipmentModule, Update, "Shipment")`; `CentralAuditDeclarationTests` (`:25`, 19 on `origin/main`)
rises by one over the count of the base DL-10 lands on (20 → 21 if DL-5 lands first). The carrier write, the `CarrierAssignments`
entry and the receipt commit in one Mongo transaction; a refusal writes none of them. No K2-class change (no identity, permission,
tenant state, GxP record or special-category personal data). Not written to any audit record: the note text (it stays on the
shipment's history entry), tokens.

### 28.7 Acceptance and sabotage

Service tests under `services/Diten.SupplyChainService/tests/**/Shipments/**`; Web tests in the §5 Shipment Web test paths. Every
row with a sabotage must turn red when that production change is applied and green again after a byte-equal restore (sha recorded);
a guard without sabotage evidence is not a guard.

| AC | Measurable acceptance | Sabotage |
|---|---|---|
| CA-1 | Two tenants × two companies: assigning on another tenant's, another company's or a deleted shipment → 404 `SHIPMENT_NOT_FOUND`; no Carriers / Loads read is issued; nothing written anywhere | Dropping the `LegalEntityId` (or `TenantId`) term of the assignment write filter turns it red |
| CA-2 | Another company's carrier → 404 `CARRIER_NOT_FOUND`, nothing written | Accepting a `carrierId` not in the scoped Active list turns it red |
| CA-3 | Suspended and Retired carriers → 404 `CARRIER_NOT_FOUND` | Dropping `status=Active` from the read turns it red |
| CA-4 | Draft and Planned: `Direct`, change to another carrier, `Clear` and `FromLoad` succeed; `getShipment.carrierId` as expected; one history entry each, in order | Skipping the history-entry write (carrier still written) turns it red (CT-APR-02) |
| CA-5 | Dispatched, InTransit, Exception: empty carrier + note → 200; without note → 400 `details.field: note`; carrier set + `Direct` or `Clear` → 422 `SHIPMENT_NOT_ELIGIBLE` `CARRIER_ALREADY_SET`; nothing written on a refusal | Letting a set carrier change in Dispatched turns it red |
| CA-6 | Delivered, Closed, Cancelled × 3 modes → 422 `SHIPMENT_NOT_ELIGIBLE` `STATUS_LOCKED`; the full 8 statuses × 3 modes matrix is asserted | Removing any status from the lock set turns it red |
| CA-7 | Shipment in a Planned load with carrier A: `Direct` B → 422 `SHIPMENT_CARRIER_MISMATCH`; `Clear` → 422 `SHIPMENT_CARRIER_MISMATCH`; `Direct` A → 200; `FromLoad` → A; after the load is Cancelled, `Direct` B → 200 | Skipping the binding-load read turns it red |
| CA-8 | `FromLoad` with no binding load (none, or only Cancelled / Completed loads) → 404 `LOAD_NOT_FOUND` | Counting a Cancelled load as binding turns it red |
| CA-9 | After every CA case `loadId` keeps its prior value and no `load_assignments` row changes | Writing `LoadPlanId` on `FromLoad` turns it red |
| CA-10 | Replay with the same key and body (new correlation) → first result, `idempotentReplay: true`, no second history entry or audit record; another body → 409 `IDEMPOTENCY_KEY_REUSED` | Skipping the receipt lookup turns it red |
| CA-11 | A successful assignment gives one BL-501 record (`Update`, `Shipment`, actor, tenant, company, correlation); a refusal gives none; the declaration count is base + 1 | Removing the command's audit declaration turns the declaration test red |
| CA-12 | Without `supplychain.shipments.assign`: service 403; a user holding only `supplychain.shipments.dispatch` also 403; Web Details draws no button and the Web POST answers 403 | Gating the endpoint with the dispatch key turns it red |
| CA-13 | Manifest: `ASSIGN_CARRIER` on `SHIPMENT_DETAILS` with `supplychain.shipments.assign`, Toolbar, not dangerous; M-02, M-03, M-05 green | Removing the action or the constant turns M-02 / M-05 red |
| CA-14 | Carriers or Loads read 5xx / 401 / 403 / timeout → 503 `DEPENDENCY_UNAVAILABLE`; invalid body → 502 `DEPENDENCY_RESPONSE_INVALID`; nothing written | Swallowing a read failure as "no load" turns it red |
| CA-15 | 3.10.0 applied exactly (`git apply` of the patch, `info.version` 3.10.0, all contract example tests and live-response contract tests green); `ContractErrorCodeParityTests` unchanged | Any other contract byte turns it red |
| CA-16 | Web: the 25 keys present and non-empty in all 7 `ShipmentsIndex.*.resx` (key-set equality); no GUID in any visible text, `title` or tooltip of the Carrier, Load and history cells (CR-6); the picker has no UUID input; note `maxlength` 1000; antiforgery and permission checked on the POST | Deleting one key from one language, or rendering a `carrierId`, turns it red |
| CA-17 | E4 (lane stack, real Gateway 5000 with the integration-agent route): assign on a Planned shipment, dispatch it, open a damage claim — the claim's carrier checkbox is enabled; recorded as a P-04 / P-05 process-test step; `git diff` shows no MOD-0187 file | none — E4 live evidence, not a guard; the rules it touches are guarded by CA-5, CA-7 and CA-12 (CT-APR-02) |
| CA-18 | Body matrix (CA-R3, step 1): `mode` missing or unknown; `Direct` without `carrierId`; `FromLoad` or `Clear` with `carrierId`; non-UUID `carrierId`; an extra property → each 400 `INVALID_REQUEST` with the right `details.field`; no read, nothing written | Dropping the "`carrierId` absent for `Clear`" rule from the validator turns it red |
| CA-19 | Note (CA-R7): `"  text  "` is stored as `"text"`; 1001 characters → 400 `details.field: note`; a whitespace-only note in Dispatched counts as missing → 400 | Removing the trim, or the 1000 limit, turns it red |
| CA-20 | Two binding loads holding the shipment (CA-R5) → 502 `DEPENDENCY_RESPONSE_INVALID`, one integrity-fault log line, nothing written | Taking the first binding load turns it red |
| CA-21 | Lost race (CA-R6): checks pass on Planned with carrier A, a dispatch commits before the write, the assignment to B is re-evaluated and answers 422 `CARRIER_ALREADY_SET`; a second difference in the re-evaluation → 503 `PERSISTENCE_UNAVAILABLE`; carrier stays A, no entry, no receipt | Dropping the status / carrier terms from the in-transaction re-check turns it red |
| CA-22 | No event (CA-R11): after a successful assignment the outbox row count and the published-event list are unchanged; the next transition's lifecycle payload carries the new `carrierId` | Enqueueing a lifecycle event on assignment turns it red |
| CA-23 | No-change rule (CA-R3): Draft — `Clear` on an empty carrier, `Direct` to the current carrier and `FromLoad` resolving to it → 422 `NO_CHANGE`, nothing written; Dispatched with a carrier set — `Direct` to the same carrier → 422 `CARRIER_ALREADY_SET`; Dispatched with none — `Clear` → 422 `NO_CHANGE` | Writing a history entry for an unchanged carrier turns it red |
| CA-24 | Order of checks (§28.2 table): one request that fails steps 1 and 4 answers 400; 3 and 4 (replay of a request whose shipment was then hidden) answers as `ShipmentRepository.cs:75-78` (fingerprint, then visibility: 404); 4 and 7 answers 404 with no Carriers / Loads read issued; 6 and 7 answers 422 with no read issued | Moving the remote reads before step 6 turns it red |

### 28.8 Gates (DL-10 code does not start before all are met)

1. r13 approved: CT-APR-02 review row and CT-APR-01 row (note proposal "only DL-10"; the note carries Ali's word in the
   `approvals.tsv:115` form (`origin/main`) — Karar 7-C, OI-R13-2).
2. SHIPMENT-BUNDLE 3.9.0 on the line DL-10 merges into (hence 3.7.0 MOD-0183 DL-5 and 3.8.0 MOD-0187 + MOD-0185 DL-2 before it).
3. 3.10.0 proposal and patch written by the CT and checked with `git apply --check` on 3.9.0.
4. Gateway route work note for `integration-agent` (§15 r13); the route lands before the CA-17 tour.
5. Code queue: CCC-70 adds "0183 D-16" once these decisions and this revision are done (`ct-owner-decisions-2026-12-07-01.md:80`, CT chain);
   the CT writes the work note WP-0183-DL10 (name from the D-16 draft §5 step 8).

Document steps (review, approval row, proposal, work notes) may run now, apart from the code chain (CCC-71).

### 28.9 Not changed

MOD-0184, MOD-0185 and MOD-0187 packs, code and tests; `CreateShipmentCommand` (no carrier on create); the list page; transitions,
POD, dispatch, §23 posting, intake (§25), correlation rules (§26); event types and payloads; `ocelot.json` outside the
integration-agent lane; `_Layout.cshtml` and shared shell files; Governance views and resources.

### 28.10 Open items (TBD)

| # | Item | Owner |
|---|---|---|
| OI-R13-1 | The 22-row "onay bekliyor" pattern in `execution/approvals/approvals.tsv` (rows 116–153 on `origin/main` `971652cb7`, notes "onay bekliyor" with the approver column filled; measured 22 by awk, 22 in the whole file): one question to Ali, separate from D-16 (Karar 7-C). The r12 row (`approvals.tsv:118`) is not touched (append-only). | TBD — Ali (GMG-ERP) |
| OI-R13-2 | r13 CT-APR-01 row. Before it the CT reads MOD-0183 with `pack_approval.py check` in strict (main) mode in a detached copy (not run; not measured); green → the r13 row's note carries Ali's word; red → the 7-B correction-row path. | TBD — Ali (GMG-ERP); check: CT |
| OI-R13-3 | K-045 / K-057 source texts (draft S-1): only carrier, or also picking a load from the shipment screen? Not in the repository; r13 covers the carrier only. | TBD — Beste |
| OI-R13-4 | Automatic carrier write when a load is finalised (draft S-3, 1-B / 1-C): out of r13; needs a MOD-0185 revision and a contract decision. | TBD — Beste |
| OI-R13-5 | A dedicated event type (e.g. "ShipmentCarrierAssigned", draft S-4 second half): r13 publishes none (CA-R11, the draft's recommendation); a later revision if wanted. | TBD — Beste |
| OI-R13-6 | Whether the assigning role gets `supplychain.carriers.read` and `supplychain.loads.read` (draft S-5); a module role template is an Auth change (XMC-001). | TBD — Beste |
| OI-R13-7 | Who develops DL-10 — centre or the MVP-6 line (draft S-6). | TBD — Beste |
| OI-R13-8 | Status code for a state breach: the CT brief for r13 said "409"; the owner-approved draft (§3 Karar 3, §4) and the contract convention (§28.1) give 422. r13 writes 422 `SHIPMENT_NOT_ELIGIBLE`; 409 stays only for `IDEMPOTENCY_KEY_REUSED`. **Çözüldü (CT-APR-02):** the reviewer confirmed 422. | closed — CT-APR-02 |
| OI-R13-9 | Suspended / Retired carrier: the draft's acceptance list said 422; Karar 2 and the load pattern (`LoadReferenceReader.cs:60-62`) give 404 `CARRIER_NOT_FOUND`. r13 writes 404. **Çözüldü (CT-APR-02):** accepted — draft §3 Karar 2 governs; the §4 acceptance line contradicted §3. | closed — CT-APR-02 |
| OI-R13-10 | Race with a concurrent `createLoadPlan`: no cross-aggregate lock (MOD-0185 pack `:309`, "Local transaction does not atomically freeze a remote Carrier or Shipment"); an assignment and a load creation may interleave. **[Inference]** residual risk; accept or ask for a guard. | TBD — CT / reviewer |
| OI-R13-11 | MOD-0185 D185-03 says assignments are released on Cancelled, Completed and soft-delete (MOD-0185 pack `:300`); the code releases on Cancelled only (`LoadRepository.cs:61`). r13 treats Completed loads as non-binding by status. The gap is MOD-0185's (XMC-001); noted only. | MOD-0185 owner (Beste) |
| OI-R13-12 | CCC-13 (claim lines) will need its own SHIPMENT-BUNDLE version; its order against 3.10.0 is a CT decision. | TBD — CT |
| OI-R13-13 | Information for the owner (CT-APR-02 NOT-2): the Details history section does not show who made each assignment; the actor is recorded on the entry and in BL-501 but no user-name read surface is defined in r13 (§28.5). A later revision if wanted. | info — Beste |

### 28.11 Revision r13 — what changed and why

| Revision | Date | Source | Status |
|---|---|---|---|
| r13 | 2026-12-07 | CCC-74 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md:84`, CT chain); `docs/records/decisions/2026-12/mod0183-d16-shipment-carrier-load-assignment-owner-decision-01-DRAFT.md` §3–§5 | draft — awaits CT-APR-02 review and CT-APR-01 row |
| r13 — CT-APR-02 bulguları işlendi | 2026-12-07 | CT-APR-02 review of `460a9a61…` (pack commit `f97502687`): KOŞULLU; OI-R13-8 and OI-R13-9 closed; ÖNEMLİ-1 reader / `Program.cs` / `appsettings.Development.json` named (§5, §22, CA-R10); ÖNEMLİ-2 CA-18…CA-24, CA-4 sabotage, CA-17 note, order of checks, no-change rule; ÖNEMLİ-3 `ErrDependencyResponseInvalid`, `ErrCarrierAssignmentNoChange`, `ErrCarrierNotFound` meaning (25 keys); notes: picker permission, CT chain HEAD `95921da63`, `perm-label.js` full path, OI-R13-13 | draft — same revision; awaits CT-APR-02 re-check and CT-APR-01 row |
| r13 — M-05 düzeltmesi | 2026-12-07 | PR #504 CI: `ShipmentTrackingPodManifestProviderTests.Actions_WhenComparedWithPack22_…` (M-05) red — the §22 action table held the DL-10 row before the code. The row leaves the table and stays as a sentence under it (DL-10 adds it with the provider). Approval row for `09a76c59…` is superseded; no other text changed | draft — same revision; awaits CT-APR-02 short check and a new CT-APR-01 row |

| Place | r12 | r13 |
|---|---|---|
| Front matter `status_note`, `revision` | r12 awaits its row | r13 sentence appended; `revision` names r13 and keeps the r12 line verbatim |
| §3 Owned Objects | "assign carrier/load references" (conceptual) | `ShipmentCarrierAssignment`; assign carrier only, no load reference; API, events, `.assign` |
| §4 Entity Fields | `CarrierId` optional; `LoadPlanId` "no new assignment API" | `CarrierId` written only by DL-10; `LoadPlanId` not written by D-16; `CarrierAssignments` |
| §5 Repo Scope | DL-1, DL-3, DL-5, DL-8 exceptions | adds the §28 DL-10 exception |
| §7 Dependencies | MOD-0184 / MOD-0185 "optional reference only" | adds the read-only Carriers / Loads reads |
| §11 Frontend | two Details offcanvas forms | adds Assign Carrier (3 fields); Compact unchanged |
| §12, §13 | — | `mode`, `carrierId`, `note` rules; r13 failure paths |
| §14 Authorization | six keys | adds `supplychain.shipments.assign`, no segregation of duties |
| §15 Gateway | — | r13 route by integration-agent |
| §17 Test Expectations | — | CA-1…CA-24 with sabotage |
| §21 | assignment not implemented | the surface is §28 (DL-10) |
| §22 Actions | three Details actions | names the `ASSIGN_CARRIER` row that DL-10 adds to the table (not in the r13 table: M-05 compares it with today's provider) |
| §25.11 Audited Events | four commands | adds the carrier assignment command (`Update`, path b) |
| §26.3 | "a later revision may show carrier name and load number" | that revision is r13; DL-9 / DL-10 relation |
| §28 | — | new |
| Slice table | DL-1…DL-9 | adds DL-10 |

§16 is not changed: as r9…r12 did, the new acceptance lives in its own section (§28.7). No contract file, YAML block, docs-path pin,
approval row or other module's file is changed by r13. CT-APR-01 note proposed for r13: "only DL-10".

## 29. Revision r14 — `customerRef` basis of 3.7.0 item 3 (CCC-110)

**Cause.** The independent review of `SHIPMENT-BUNDLE-3.7.0-PROPOSAL.md` (ENGEL-1) measured that the shipment read projection
writes `"customerRef": null` on a shipment without a customer (`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Shipments/ShipmentProjection.cs:7-22`,
anonymous object serialized with `Options = new(JsonSerializerDefaults.Web)` at `:49`, which has no `WhenWritingNull`), so 25.3.1
item 3's basis "the service already never writes `null`" (r10…r13, R10-9) was wrong for `ShipmentSummary` / `ShipmentDetail` and the
list. The cited `WhenWritingNull` sites (`ShipmentModels.cs:20`, `ReturnModels.cs:9,17,20`) are the create request record and the
Returns bodies. **Decision CCC-110 (Beste 2026-12-09, option a):** the narrowing of item 3 is kept; the DL-5 code stops writing an
empty `customerRef` and an empty `outboundNumber` (no member); the 3.7.0 proposal says "DL-5 stops writing it"; SB-22 changes in DL-5
as a numbered test change. Record: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md` (row CCC-110).

| Revision | Date | Source | Status |
|---|---|---|---|
| r14 | 2026-12-09 | CCC-110 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-07-01.md`); ENGEL-1 of the independent review of the 3.7.0 proposal | draft — awaits CT-APR-02 review and a version-bound CT-APR-01 row |

| Place | r13 | r14 |
|---|---|---|
| Front matter `status_note`, `revision` | r13 draft | r14 sentence appended; `revision` names r14 and keeps the r13 line verbatim |
| 25.3.1 intro, item 3 | "narrows … to what the service already writes"; "the service already never writes `null`" | the 3.6.0 service writes `customerRef: null`; DL-5 stops writing it and an empty `outboundNumber`; 3.7.0 takes effect with the DL-5 code |
| 25.8 | IR-1…IR-21; SB exceptions SB-17, SB-18 | adds IR-22 (DL-5 obligation, acceptance, sabotage); SB-22 changes in DL-5 as a numbered test change |
| 25.8 IR-17 | 3.6.0 Shipments bodies byte-identical when there is no `outboundNumber` | same, with one exception: an empty `customerRef` is absent under IR-22 (the 3.6.0 `null` member leaves the body); also named in the 25.3.1 intro |
| Slice note (Teslim dilimleri), DL-5 | "IR-1…IR-8 and IR-16…IR-21" | "IR-1…IR-8 and IR-16…IR-22"; the "kapsadığı bölümler" cell names sections, not ACs, and is unchanged |

**DL-5 obligation (IR-22).** No response body carries `customerRef` or `outboundNumber` with a `null` value; an empty one is absent.
The write sites are the summary projection (`ShipmentProjection.cs:7-22`, inherited by `Detail` at `:23-37` and by the list) and
whatever DL-5 adds for `outboundNumber` (IR-20 already says "absent from its body"). **Numbered test change:** SB-22
(`services/Diten.SupplyChainService/tests/Diten.SupplyChainService.Tests/Shipments/ShipmentBundle350Tests.cs:123-135`) — only the
assertion at `:130` changes to an absent-member check; `:131` validates against 3.7.0 once the patch is applied. **Sabotage:** writing
`"customerRef": null` again makes the changed SB-22 red (absent-member assertion and 3.7.0 contract check). DL-5 covers IR-22 (slice
note: IR-16…IR-22).

**Repo Scope.** Not widened: `ShipmentProjection.cs` is under `services/Diten.SupplyChainService/src/**/Features/Shipments/**` and
SB-22 under `services/Diten.SupplyChainService/tests/**/Shipments/**` (§5). Consumers that read `customerRef` already treat an absent
member as "no customer" (Inventory `ShipmentBundleHttpReader.cs:103`, `ReturnReferenceReader.cs:18-19,70-72`, Web
`SupplyChainShipmentsController.cs:534`); none changes **[inference from the code; DL-5 measures it with the full suites]**.

Not changed: behaviour other than IR-22, items 1 and 2 of 25.3.1, the 3.7.0 version kind, every other AC and sabotage, the slices and
their evidence levels, §27 and §28. No contract file, YAML block, docs-path pin, approval row or other module's file is changed by
r14. CT-APR-01 note proposed for r14: "only DL-5" (r14 adds a DL-5 obligation; DL-5 still needs r10's row and the §25.7 gates).

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | SHIPMENT-BUNDLE 3.4.0 + çıkış çekirdeği | Ownership and Boundaries, Repo Scope, Dependencies, Inventory stock issue at dispatch, What is posted, Authorization, Refusals and events, Reservations attempts and compensation, Acceptance | önceki sürümde | plan kimliği yok | plan satırı yok |
| DL-2 | ret ve durum metinleri | Refusals and events, Acceptance | önceki sürümde | plan kimliği yok | plan satırı yok |
| DL-3 | gönderen, alıcı ve Compact form (K1) | Sender and recipient (K1), Golden Compact form, Contract changes needed (SHIPMENT-BUNDLE; no contract file is touched here) | E3 | plan kimliği yok | plan satırı yok |
| DL-4 | Compact liste, ad gösterimi, satır alt tablosu | Golden Compact list, Names instead of GUIDs and the line sub-table, Contract changes needed (SHIPMENT-BUNDLE; no contract file is touched here) | E3 | plan kimliği yok | plan satırı yok |
| DL-5 | depo intake'i: eşleme, beyaz liste, kullanıcı tetikli alım | Repo Scope, Warehouse provenance snapshot — obligations, Intake result codes and their HTTP answer, Intake fields and mapping, Snapshot whitelist — §8.2 obligation 3 lands, User-triggered intake, SHIPMENT-BUNDLE 3.7.0 (no contract file is touched here), Code gates (R10-4), Acceptance, Audited Events | E3 | plan kimliği yok | plan satırı yok |
| DL-6 | reservationId ve K3 restoreReservation | Reservations attempts and compensation, `reservationId` — internal line field sent to INVENTORY 1.7.0, K3 — `restoreReservation`, Code gates (R10-4), Acceptance | E3 | plan kimliği yok | plan satırı yok |
| DL-7 | Item düzeyi (kapılı) | Item level, Code gates (R10-4), Acceptance | E3 | plan kimliği yok | plan satırı yok |
| DL-8 | korelasyon kökü sunucuda (Gateway arkasında geçiş, POD, tekrar) | Repo Scope, Runtime Constraints, Correlation root behind the Gateway (r11), Rules, Contract: SHIPMENT-BUNDLE 3.5.1, Acceptance and sabotage | E4 | plan kimliği yok | plan satırı yok |
| DL-9 | Details ekranında GUID yok | Shipment Details without GUIDs, Acceptance and sabotage | E3 | plan kimliği yok | plan satırı yok |
| DL-10 | sevkiyat taşıyıcı ataması (D-16) | Owned Objects, Entity Fields, Repo Scope, Dependencies, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Test Expectations, Self-registration, Audited Events, Shipment carrier assignment — D-16 (r13), Rules, Contract: SHIPMENT-BUNDLE 3.10.0 (no contract file is touched here), Permission key and manifest action, Screen: Shipment Details (Karar 5 → 5-A), Audited Events and history, Acceptance and sabotage, Gates (DL-10 code does not start before all are met) | E3 (CA-17: E4) | plan kimliği yok | plan satırı yok |

DL-1 covers S23-1…S23-6, S23-8…S23-15 and S23-17…S23-21; the 3.4.0 contract patch ships in the same change
(`ContractErrorCodeParityTests`) together with the return reader's acceptance of the 3.4.0 line fields (Repo Scope, §23 DL-1
exception). DL-2 covers the screen texts and labels of S23-7. S23-16 is measured when MOD-0186 DL-1 lands (it needs both
modules). Not slices of this version: the product check (Dependencies, PRODUCT-MASTER row — dispatchable only after
PRODUCT-MASTER is frozen, by a new revision) and MVP-5 reservation consumption (`reservationId`, MOD-0173 owner's W-5 work, a
later MOD-0183 revision — r10: now DL-6). CT-APR-01 note: "only DL-1, DL-2".

DL-3 covers SB-1…SB-8, SB-2a, SB-11, SB-16, SB-19, SB-22…SB-25 and the create-form part of SB-20, SB-21 and SB-26; it applies the whole of SHIPMENT-BUNDLE 3.5.0 (all five items of "Contract changes needed"; the Shipments service side of items 1–3 included, the Returns items 4 and 5 only as declarations) in the same change, under the §24 DL-3 exception of Repo Scope. The MOD-0177 owner's written answer that r8 required first is given (decision record, 2026-11-03), so that precondition is closed. **Merge gate (CT kararı 2026-11-03):** MOD-0183 DL-3 — the whole change, including the service side of SHIPMENT-BUNDLE 3.5.0 — does not merge before the MOD-0177 FU (MVP-1) is on `main` (SB-24); MOD-0186 DL-3 and DL-4 wait with it through 3.5.0. DL-4 covers SB-9, SB-10, SB-11a, SB-12…SB-15 and the list and details part of SB-20, SB-21 and SB-26, and starts after DL-3 (contract items 1–3). SB-17 and SB-18 run in both. Not slices of this version (r9; r10 adds them as DL-5…DL-7): the K3 / `restoreReservation` item (after MOD-0173-FU03 is approved, by a new revision), FU-0178-MVP6 intake work, SHP record codes, the MOD-0177 FU (MVP-1's; it gates the DL-3 merge). CT-APR-01 note for r9: "only DL-3, DL-4"; evidence levels are proposals.

DL-5 covers IR-1…IR-8 and IR-16…IR-22 (mapping, whitelist, the user-triggered intake operation, SHIPMENT-BUNDLE 3.7.0 applied in
the same change, the Gateway route from the integration-agent lane, the intake customer state, `outboundNumber`, the `customerRef` type of 3.7.0 item 3, the Audited Events
of 25.11, screen action and texts) and lands §8.2 obligation 3 in the same change that opens intake; it starts only when the §25.7 DL-5 gate is met (r10
approved, WMS-BUNDLE 1.1.0 FROZEN on `main`; r11: DL-8 with SHIPMENT-BUNDLE 3.5.1 on `main`; r12: MOD-0186 DL-6 with SHIPMENT-BUNDLE
3.6.0 on `main`, so DL-5 applies 3.7.0). DL-6 covers IR-9…IR-13 (the internal `reservationId`, the five `RESERVATION_*` codes
and their texts, K3 `restoreReservation`) and follows DL-5 (only intake lines carry a reservation); IR-13 is measured on the joint
MVP-1 / MVP-5 live tour. DL-7 covers IR-14 and IR-15 and starts only after the WAREHOUSE-OUTBOUND and WMS-BUNDLE versions with `Item` (expected 1.2.0 and 1.4.0) are FROZEN
on `main` (MOD-0178's one CT step, 25.6 order). S23-1…S23-21 and SB-1…SB-26 run in all three, except SB-17 and SB-18 as 25.8 says. Not slices of r10: the SHP record code, the CRM
switch, FEFO reason at dispatch for manual shipments (a later SHIPMENT-BUNDLE version, DL-3 VER F-1 follow-up), OD-R10-4, a customer on
the outbound (MOD-0178). CT-APR-01 note
for r10: "only DL-5, DL-6, DL-7"; evidence levels are proposals.

DL-8 covers CR-1…CR-5, CR-7, CR-8 and CR-9 (R11-8 in the existing coordinator, so DL-5 inherits it) and applies SHIPMENT-BUNDLE 3.5.1 in the same change (Repo Scope, §26 DL-8 exception); it
is urgent (§26.6). DL-9 covers CR-6 and may land with DL-8 or after it. DL-8 and DL-9 are numbered after r10's DL-5…DL-7 so
the two revisions do not collide. Not slices of this version: the §26.5 Returns, Claims and Loads revisions, the SHP record code.
CT-APR-01 note for r11: "only DL-8, DL-9"; evidence levels are proposals.

DL-10 (r13, D-16) covers CA-1…CA-24: the `assignShipmentCarrier` operation, SHIPMENT-BUNDLE 3.10.0 applied in the same change
(Repo Scope, §28 DL-10 exception), the permission constant and manifest action, the Web Details offcanvas, adapter routes and the
25 keys in all 7 languages, and the tests with their sabotage — one slice, UI in the same change. It starts only when the §28.8
gates are met (r13 approved; SHIPMENT-BUNDLE 3.9.0 on the line; the 3.10.0 patch; the Gateway route note; CCC-70 queue). CA-17 is
E4 evidence on the lane stack after the integration-agent route. DL-10 is independent of DL-5…DL-7 in behaviour **[inference]**, but
its contract version is cut from 3.9.0, so it follows them on the contract line. If DL-9 has not landed, DL-10 removes the raw-id
Details rows itself (§26.3 r13 note). Not slices of r13: automatic carrier write from MOD-0185 (OI-R13-4), a carrier-assigned event
type (OI-R13-5), list-row or create-form assignment. CT-APR-01 note for r13: "only DL-10"; evidence levels are proposals.
