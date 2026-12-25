---
id: MOD-0033-FU04
name: Trusted Supplier Eligibility Consumer Audience
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: GlobalEntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-03
target: "FU03 DL-1 main'e girdikten sonra ölçülür"
form_field_count: 0
parent_module: MOD-0033
consumers: MOD-0140 (receiver, Diten.ProcurementService) / Diten.SupplyChainService (MOD-0148)
---

# MOD-0033-FU04 — Trusted Supplier Eligibility Consumer Audience (rev 3.2)

> **Rev 3.2, not approved until its CT-APR-01 row is on main.** `status: ready-for-dev`. No code may be written from this text before that. Code needs: the owner's own word
> «onayla» on a revision of this file, an independent review (CT-APR-02) of its hash, a CT-APR-01 approval row on main,
> the registry row (K-7) on main before that row, and FU03 DL-1 on main (K-4).
> Nothing here authorizes a credential, secret, tenant grant, configuration, data change, service start, push or PR.
>
> **Revision.** rev 1 = sha256 `c95cdc096e29ae5ca1eda61a526eabbf632c88902b8efec9d1d3e4ee0366e9a2` (commit `ea19c2b45`).
> rev 2 answers its independent review `docs/records/reviews/MOD-0033-FU04/2026-12-03-c95cdc09.md` (KOŞULLU; F-1…F-3
> ÖNEMLİ, F-4…F-10 DÜŞÜK) and takes in decision record 01. Closure table: "Review closure (rev 2)" at the end.
> rev 2 = sha256 `d5cb08230e9b603af254d0d179bc3db21b22b5ca26b5c861161956be92fa1318` (commit `1315b3fbe`).
> **rev 3** takes in decision records 02 (commit `5f86d047a`: K-1 (i), K-1 (ii), K-4, K-6, K-8 closed; record 01's
> question text corrected) and 03 (commit `8f35f8f57`: K-2, K-5 closed), and closes the ÖNEMLİ finding F-1 of the rev 2
> review `docs/records/reviews/MOD-0033-FU04/2026-12-03-d5cb0823.md` (KOŞULLU; F-1 ÖNEMLİ, F-2…F-7 DÜŞÜK) by rewriting
> AC-15 as a base diff. Of the DÜŞÜK findings only what the K closures bring with them changed (F-2: the K-1 question is
> gone; F-7: K-8 is closed); F-3…F-6 are closed in the approval note and are unchanged in rev 3. Closure table: "Review
> closure (rev 3)" at the end. rev 3 is a new hash and needs its own narrow independent review.
> rev 3 = sha256 `d17ed3ede65b44aa3a7b8af54f63e45153daa84460a7cf2c1cb0a29e8ea72d0b` (commit `0603cf4a8`).
> **rev 3.1** (CT edit) changes one thing: AC-15's allowed set for SupplyChain widens from its `appsettings*.json` to
> `services/Diten.SupplyChainService/**`, closing the ÖNEMLİ finding F-1 of the rev 3 review
> `docs/records/reviews/MOD-0033-FU04/2026-12-03-d17ed3ed.md` (KOŞULLU; F-1 ÖNEMLİ, F-2…F-3 DÜŞÜK). Nothing else changed;
> the DÜŞÜK findings go to the approval note. Closure table: "Review closure (rev 3.1)" at the end.
> rev 3.1 = sha256 `d04048dc39270f47c54777eb5e532f57d1525f5b209e6ac2d914fe37df319758` (commit `0ab8b38dc`), review
> `docs/records/reviews/MOD-0033-FU04/2026-12-03-d04048dc.md` UYGUN; owner «Onayla» (decision record 04).
> **rev 3.2** (CT edit, wording fix) changes only the front matter `status: draft` → `ready-for-dev` and this banner's
> first sentence, because `pack_approval.py` (S-49) says an approval row of a `draft` pack does not authorize code.
> Nothing else changed; the eight acceptance conditions of record 04 apply unchanged.
>
> **Authority.** `AGENTS.md` §1 (authority order) and §7 (approved pack before code; DCP-002), then the owner decision
> record `docs/records/decisions/2026-12/mod-0033-fu04-decisions-01.md` (commit `ea19c2b45`). Decision 1 (`:20`): a
> separate service audience and a new, small Auth pack are opened for the supplier eligibility read; word «Evet, açılsın»,
> relayed by CT · Destek on 2026-12-03 (`:4-5`); **a scope decision, not an approval**. The question, in the corrected
> text of record 02 (`docs/records/decisions/2026-12/mod-0033-fu04-decisions-02.md:17`; record 01 `:24` left the name
> out): **"Tedarikçi uygunluk okuması için ayrı bir izin adı (`TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) ve yeni küçük bir
> Auth paketi açılsın mı?"** The record's context for it is MOD-0140 `:375`, `:763` and FU03's "one audience = one
> receiver" (`:25-27`). How "ayrı izin adı" is read is settled in record 02 (K-1 (ii), CT reading of the owner's answer):
> the named thing is the service audience; no RBAC permission key is opened. Record 03
> (`docs/records/decisions/2026-12/mod-0033-fu04-decisions-03.md:15-16`; word «Evet, öyle olsun», relayed) closes K-2
> (only `Diten.SupplyChain`) and K-5 (Treasury out of scope). Records 02 and 03 are not approvals.
> The need comes from MOD-0140 §20 S-5 (`execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md:763`:
> "AÇIK; zaman: DL-7 öncesi; sahip: Auth sahibi") and from MOD-0033-FU03, which left this receiver out on purpose
> (`MOD-0033-FU03-service-identity-reference-read-audience.md:117-119`: "The receiver is Procurement, not MDM … Separate
> follow-up").
>
> **DCP-002 proof.** Run by the pack author on 2026-12-03 (rev 1 and again for rev 2):
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0033-FU04 --parent MOD-0033 --name "Trusted Supplier
> Eligibility Consumer Audience"` → `OK  MOD-0033-FU04: proven against Blueprint/registry.` (exit 0).
> Discovery (rev 1 run): `--discover "supplier eligibility service identity audience"` → exit 3 ("inceleme gerekli"),
> `rapor-sha256 e88053119c44ff7869ee87e71b03db82b8e1aac441b8dad17542b4f60782e6f5` at HEAD `2f82cceca` (the CT's earlier run
> at `9520066b4` reported `9b5db71c…`; the hash covers HEAD and ref lists, so it moves with HEAD; the findings are the
> same four). Findings and their reading: registry and pack **MOD-0033-FU03** = sibling under the same parent, edits the
> same policy file, explicitly excluded this work (not a duplicate; "Order with MOD-0033-FU03 and other packs on the
> same policy file"); gateway `suppliers` → 5065 = the **producer** (Procurement, the receiver of this audience),
> producer-consumer, not a duplicate; task Q502 (MOD-0147 DL-1, DONE) = word match, unrelated. Not seen by the tool (its
> own `EKSİK` lines): unpushed branches, uncommitted work, chats. Discovery matches names, not file scope: the other
> packs that edit the same policy file were found by a separate `git grep` (F-1, measured in the Order section). The
> registry has no `MOD-0033-FU04` row (K-7).
>
> **Golden Reference decision.** Neither Slim nor Compact. Backend-only security policy work; no page, DataTable, form or
> route. `shell: none`, `golden_reference: none`, `form_field_count: 0`, no `data_mode` (no list), as in FU02 and FU03.
>
> **Measurement base.** rev 1 was measured at HEAD `2f82cceca`; rev 2 at HEAD `4bdeb3d41` (branch `chore/ct/auth-ct-01`;
> the commits between them are FU32 decision records, this pack and its review). `origin/main` `a778a32a9`
> (`git rev-list --left-right --count HEAD...origin/main` → `13 0`). For the code paths cited here `git diff --stat`
> against `origin/main` differed only in one Auth test file (`OperationalSingleInstanceLockTests.cs`, rev 1 measure), which
> this pack does not cite. rev 3's changed citations were measured at HEAD `1fa25e147` (`origin/main` still `a778a32a9`;
> `19 0`). Every `file:line` was read with numbered reads or `grep -n`. A CT pre-measurement note
> (2026-12-03) was used only as a list of claims; each claim used here was measured again. Nothing was built or run.
> Text marked **(aktarılan)** is relayed and was not measured.

## 1. Module Summary

FU02 gave AuthService a short-lived, RS256, one-tenant, one-audience service token. Its closed policy issues it to one
service, `Diten.MDM`, for three audiences (`ServiceIdentityTokenAudiencePolicy.cs:5-8`, `:10-13`, `:15-17`). FU03 adds
the first non-Platform receiver, MDM; its content was approved by the owner on 2026-11-30, but its approval row is not
valid under the strict check and its code is not written (measured in the Order section). FU04 adds the **second
non-Platform receiver, Procurement**: one audience literal and one allowed pair.

| Client code (proposal, K-3) | `service_name` | `AllowedAudience` |
|---|---|---|
| `svc-supplychain-supplier-eligibility` | `Diten.SupplyChain` | `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` |

- **Audience** `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` — MOD-0140's proposal (`MOD-0140-supplier-onboarding.md:375`,
  `:763`: "öneri …, yalnız öneri"). Name and the reading of "ayrı izin adı" closed in K-1 (record 02).
- **Allowed `service_name`:** only `Diten.SupplyChain` (MOD-0140 S-5 list, `:763`; K-2 closed, record 03). Treasury is
  **out of scope** (K-5 closed, record 03):
  there is no Treasury service and no Treasury service name (`AGENTS.md:84`: "FinanceTreasury Service (planlı — kod yok)";
  `ls services/Diten.FinanceTreasuryService` → no such directory), and MOD-0119 says its v1 does not use a service token
  (`execution/domains/finance-treasury/module-packs/MOD-0119-accounts-payable.md:1416`). S-5's wording "MOD-0119 pack'i
  `draft`" is stale (MOD-0119 front matter now `status: ready-for-dev`, `:11`); the reason still holds.

Why: MOD-0140 DL-7 lets a calling **service** read supplier eligibility without a user's permission, on exactly two
endpoints (`POST /validate`, single `GET /{supplierId}/eligibility`; `GET /eligible` closed — S-4, `:375`, `:463`).
MOD-0148 (Supplier Portal) needs that read because a supplier user's token must never hold a Procurement permission
(`execution/domains/supply-chain-execution/module-packs/MOD-0148-supplier-portal.md:228-231`) and lists "SupplyChain's
`service_name` on the accepted list (MOD-0140 S-5, Auth owner)" as a v1 gate (`:67-69`). Auth must be able to issue such
a token before any receiver or client can use it (MOD-0140 DL-7 note, `:825`: "Auth sahibinin BL-652 Option 2 kaydı …
olmadan başlamaz").

Two slices: **DL-1** Auth pair policy (core; one runtime file). **DL-2** pilot enablement: owner-run operational step
with no repository change.

## 2. Ownership and Boundaries

- **MOD-0033 (Auth)** owns the audience literal, the closed `(service_name, audience)` pair policy, the client identity
  and tenant-grant model and issuance (FU02 §2; FU03 §2). FU04 is approved for MOD-0033 by the Auth owner, as FU03
  (K-6 closed, record 02).
- **MOD-0140 (Procurement)** owns the receiver: the authentication scheme, the accepted `service_name` list, the two
  endpoints, the `X-Tenant-Id` / `X-Legal-Entity-Id` rules and every answer (401 / 404 / 503). See the named section
  "Procurement bağımlılığı (XMC-001)". This pack touches no Procurement file.
- **SupplyChain (MVP-6)** owns its client: token provider, cache, call, error mapping. Out of this pack.
- **Platform and MDM** are not changed.
- **One audience = one receiver (FU03 §2, `:104-110`).** The new literal names Procurement's capability and is never
  accepted by MDM or Platform; `TRUSTED_MDM_REFERENCE_CONSUMER` (FU03) and `TRUSTED_REFERENCE_DATA_CONSUMER` are not
  reused. This matters more here than in FU03: SupplyChain will hold **two** identities that both carry
  `service_name = Diten.SupplyChain` (FU03's `svc-supplychain` for MDM and this one). A token for MDM and a token for
  Procurement differ only in `aud`; the receivers' audience checks are what keep them apart (MOD-0140 `:433`: wrong
  audience → 401). Auth's part is to never mint the wrong audience for an identity (AC-4); the receiver side is
  measured in AC-15 (below).
- **Receiver side, measured (F-7).** Platform: every scheme validates `ValidateAudience = true` with one exact
  `ValidAudience` (`services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs:224-225`,
  `:331-332`), re-checks `aud` exactly (`:306`) and requires `service_name` = `Diten.MDM` (`:18`, `:309`), so a token with
  `aud = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` and `service_name = Diten.SupplyChain` fails every Platform scheme twice.
  MDM: no receiver for Auth service tokens exists in code (FU08 is not merged; `git grep -l -E
  "TRUSTED_MDM_REFERENCE_CONSUMER|TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER" -- services` → 0 files). Procurement: no receiver
  yet either (named section, item 1). So today no service accepts the new literal; AC-15 allows it only in Auth, in
  Procurement's receiver and in SupplyChain's client (`services/Diten.SupplyChainService/**`; rev 3.1).
- **Not this pack — other audiences on the same file.** Listed and measured in "Order with MOD-0033-FU03 and other packs
  on the same policy file" (F-1). FU04 adds none of them.

## 3. Owned Objects

- **Audience literal** `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` (K-1).
- **One allowed pair** in the closed pair table: (`Diten.SupplyChain`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) (K-2).
- No new entity, collection, index, endpoint, **permission key**, command or configuration model.
- Operational data, **not code** (DL-2): one `ServiceClientIdentity` for the client of K-3, one `ServiceClientTenantGrant`
  per tenant it serves, credentials per environment.

**Naming, measured.** Auth's literals are `TRUSTED_<capability>_CONSUMER` except the audit one
(`ServiceIdentityTokenAudiencePolicy.cs:6-8`); Platform validates four of that family
(`TrustedServiceTokenValidationExtensions.cs:17`, `:21`, `:23`, `:30`). `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` keeps the
family form and names what is read; it is 37 characters, upper case, no comma or control character, so the request
validator accepts it once it is in the closed list (`IssueServiceIdentityTokenValidator.cs:13-14`: ≤ 128, exact value,
`.Must(IsAllowedAudience)`). It is narrower than the receiver (Procurement also has non-eligibility endpoints) on purpose:
MOD-0140 opens only the two eligibility reads to a service token (`:375`).

## 4. Entity Fields

Unchanged. `ServiceClientIdentity : GlobalEntityBase` holds **one** `ServiceName` and **one** `AllowedAudience`
(`services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/ServiceClientIdentity.cs:3-7`). FU03 §4 already stated
the rule this pack applies: a service that reaches several targets gets **one identity per (service, audience)**, with
its own client code, credential and grants — "if SupplyChain later also needs Procurement's audience …, that is a second
identity, not a second audience on `svc-supplychain`" (FU03 `:149-151`).

Measured that a second identity with the same `ServiceName` is allowed: the only unique index on identities is the
active `ClientCode` (`services/Diten.AuthService/src/Diten.AuthService.Persistence/Configurations/MongoDbIndexConfigurations.cs:175-179`,
`ux_service_client_identity_code_active`); grants are unique per (tenant, identity, audience) (`:188-192`); the registry
refuses a duplicate client code (`ServiceClientRegistryValidator.cs:61`), not a duplicate service name.

**Explicit audience for the new client.** An empty `AllowedAudience` resolves to `TRUSTED_AUDIT_SOURCE_INGEST`
(`ServiceIdentityTokenAudiencePolicy.cs:19-25`). The new client carries `AllowedAudience =
TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` explicitly. A missing value is harmless: the registry refuses it
(`ServiceClientRegistryValidator.cs:36`), and a persisted empty value resolves to the audit audience, which is neither the
requested audience (handler equality, `IssueServiceIdentityTokenHandler.cs:78`) nor in the table for `Diten.SupplyChain`.
No migration, no backfill.

## 5. Repo Scope

### DL-1 — Auth pair policy (core)

Runtime, one file:

- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs`

Tests (existing files extended; `ServiceIdentityTokenAudiencePolicyTests.cs` is created by FU03 DL-1):

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenHandlerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenIssueTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenSecurityContractTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenMongoTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceClientOperationalProvisioningRunnerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryReconcilerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceIdentityTokenAuditMongoTests.cs`

The callers of the policy change behavior through it and are **not** edited (measured with
`git grep -n "ServiceIdentityTokenAudiencePolicy\." -- services/Diten.AuthService/src`, nine call sites): the request
validator (`IssueServiceIdentityTokenValidator.cs:14`), the handler (`IssueServiceIdentityTokenHandler.cs:71`, `:77`),
the issuer (`services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Services/ServiceIdentityTokenIssuer.cs:27`),
the registry validator and reconciler (`ServiceClientRegistryValidator.cs:41`, `:43`; `ServiceClientRegistryReconciler.cs:127`)
and the operational service (`ServiceClientOperationalProvisioningService.cs:184`, `:235`). If a test shows one of them
must change, the slice stops and the scope is re-approved.

### DL-2 — Pilot enablement (owner-run, no repository change)

No repository file. Per-environment configuration outside git: one `ServiceClientRegistry:Clients[]` entry (hash and
version only) with the pilot tenant, done by the owner or environment owner. The CT prepares the entry text without a
hash and runs the read-only checks of AC-12 and AC-13.

## 6. Protected Paths

Everything not listed in DL-1. Named because they are close: **all of `services/Diten.ProcurementService/**` and
`docs/analysis/contracts/supplier.openapi.yaml`** (MOD-0140 DL-7 owns them), `services/Diten.SupplyChainService/**`,
MDM, Platform (including `TrustedServiceTokenValidationExtensions.cs`), Gateway and `gateway/Diten.ApiGateway/ocelot.json`
(integration-agent only), frontend, every `appsettings*.json` and `appsettings.Development.local.json`, secret stores,
`scripts/dev/setup-service-trust.sh` and `services/Diten.AuthService/tools/**`, the registry reconciler and operational
provisioning code, issuance handler, parser, controller and issuer, the human token `TokenService` and
`JwtSettings.Secret`, `.antigravity/**`, `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`,
`execution/registries/module-id-registry.md` (K-7 is a separate change), `docs/records/**`, and the packs and drafts
MOD-0033, MOD-0033-FU02, MOD-0033-FU03, MOD-0140, MOD-0148, MOD-0119, MOD-0360-FU01, MOD-0012-FU01, MOD-0262-FU01,
MOD-0040-FU02 and the PKG-A draft. No direct Mongo write, no startup auto-provisioning beyond FU02 Section F as it is.

## 7. Dependencies

- **MOD-0033-FU02**: issuer, identity/grant model, Section F declared registry, Section E rotation, used unchanged.
  Registry status `review / local integration` (`execution/registries/module-id-registry.md:135`).
- **MOD-0033-FU03 DL-1** (prerequisite, K-4): the closed pair table. See "Order with MOD-0033-FU03 and other packs on the
  same policy file".
- **Order inside Auth**: DL-1 code must be deployed before the DL-2 declaration. The registry validator stops Auth's
  startup for a declared pair the policy does not know (`ServiceClientRegistryValidator.cs:41-44`).
- **Receiver, client and Procurement → MDM identity**: named section below.
- **Operational onboarding** (owner-only): credential pair per environment (FU02 F.2 generator), raw secret installed
  only in SupplyChain's secret store, Auth public key configured at Procurement (MOD-0140 DL-7).
- **Audit**: the Auth ledger already holds the issuance exception (`tests/architecture/audit-ledger/Diten.AuthService.md:26`,
  class İ5); no new trace is needed (Audited Events). Not a blocker.

## Procurement bağımlılığı (XMC-001)

FU04 is only the issuing half. Everything below belongs to other modules; FU04 **does not touch** any of their files
(XMC-001). Each item is a dependency for using the token, not for writing DL-1.

**What the other side said (aktarılan).** Decision record 01 (`:31-32`): on 2026-12-03 the MVP-2 side reported that it has
tied the service-identity part of MOD-0148 FU01 DL-2 and of MOD-0140 DL-7 to FU04, and that it will prepare the
Procurement receiver change (XMC-001) itself; FU04 does not touch Procurement files. Measured around it: **this clone has
no MOD-0148-FU01 pack** (`git ls-files | grep -i "MOD-0148"` lists only the MOD-0148 pack and its reviews;
`git log --all --oneline -- '*MOD-0148-FU01*'` → 0 commits), so the FU01 DL-2 link cannot be checked here.

**1. Procurement receiver — MOD-0140 DL-7 (owner: MOD-0140; preparation: MVP-2 side, aktarılan).** Measured in
`MOD-0140-supplier-onboarding.md`:

| What | Where | Note |
|---|---|---|
| Accepts the service token **only** on `POST /validate` and single `GET /{supplierId}/eligibility`; `GET /eligible` and every other endpoint closed (S-4) | `:375`, `:463`, `:517` | Treasury bulk read would need a MOD-0140 pack change (`:375`) |
| Scheme in Platform's shape: exact claim set `iss, aud, sub, actor_type, service_name, tenant_id, jti, iat, nbf, exp`; `iat == nbf`; `exp = nbf + 300` | `:375`, `:411` | matches FU02's issuer (`ServiceIdentityTokenIssuer.cs:45-55`, TTL 300) |
| `service_name` is an **explicit list** (configuration, no wildcard, ordinal exact); outside the list → 401 | `:375`, `:433`, `:536` | FU04's K-2 value `Diten.SupplyChain` must be on it; the two lists must agree |
| Audience literal registered by the Auth owner | `:375`, `:351`, `:587`, `:825` | FU04's K-1 value |
| The service token carries no permission claim; on the two endpoints the scheme itself is the authorization | `:375` ("Servis token'ı izin claim'i taşımaz"), `:463` | why "ayrı izin adı" reads as an audience, not an RBAC key (K-1) |
| `X-Tenant-Id` must equal `tenant_id`, else 401 | `:375`, `:433` | Auth puts exactly one `tenant_id` in the token |
| `X-Legal-Entity-Id` mandatory and re-validated (C2) through **Procurement's own MDM identity**; if that identity is missing, the service-token request gets **503** (LE check never skipped) | `:375`, `:433` | see item 3 |
| Wrong audience, unlisted `service_name`, expired, extra/missing claim → 401; foreign LE → 404 | `:433`, `:536` | receiver-side negative tests are MOD-0140's |
| Security scheme enters the contract only in additive version **1.5.0** | `:56`, `:825` | `supplier.openapi.yaml` is MOD-0140's |

Today (measured): Procurement has no service-token scheme (`git grep -n -i -E "TRUSTED_|TrustedService|service_name" --
services/Diten.ProcurementService/src` → 0 lines); the controller is `[Authorize]` with user permissions only
(`services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/SuppliersController.cs:19`; single
eligibility `:51-57` with `[HasAnyPermission("procurement.suppliers.eligibility.read", "procurement.suppliers.read")]`;
`POST /validate` `:196-197`, also `[HasAnyPermission]`). No MOD-0140 DL-7 branch is visible in this clone (`git branch -a |
grep -i -E "0140|procure"` lists only docs branches, `feature/procurement-mvp-2` and a gateway-port fix). Whether
Procurement also pins `sub` is MOD-0140's choice; its text pins only the `service_name` list. If it later pins `sub`, the
client code of K-3 becomes a cross-service contract (as in FU03 D-3).

**2. SupplyChain client — MVP-6 (owner: MVP-6 / MOD-0148).** Token provider, per-tenant cache, call with `X-Tenant-Id` and
`X-Legal-Entity-Id`, error mapping (MOD-0148 maps Procurement's rejection of the service token (401 / 403) to 503 with no
write, `MOD-0148-supplier-portal.md:219-228`). Today SupplyChain reads eligibility with the **caller's** token through the
Gateway (MOD-0147, `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:102-107`), and the
string `"Diten.SupplyChain"` occurs nowhere in service code (`git grep -c '"Diten.SupplyChain"' -- services` → 0 files).

**3. Procurement → MDM identity — MOD-0033-FU03 D-5 (owners: MOD-0140 + MDM + Auth).** MOD-0140 DL-7 part (i): Procurement
calls MDM's legal-entity check with its own service identity (FU03 `:114-116`, D-5 `:465`: "add when MOD-0140 reaches
DL-7, as one amendment here and in FU08"). Without it, every service-token request to Procurement answers 503 (MOD-0140
`:375`). It is an FU03 amendment, **not** FU04 scope: different receiver (MDM), different audience.

**Order of the chain (recommendation).** FU03 DL-1 → FU04 DL-1 → { MOD-0140 DL-7 receiver; FU03 D-5 amendment and its
FU08 allow-list row; SupplyChain client } → FU04 DL-2 in the pilot → cross-service proof recorded under MOD-0140 DL-7
(`:517`). MOD-0140 DL-7 does not need FU04's code to be built: its tests use signed test tokens of the same shape
(`:536`); it needs only the names K-1 and K-2 closed.

## Order with MOD-0033-FU03 and other packs on the same policy file

**Measured state of FU03 (2026-12-03).** Pack hash `ad07e820…` (`shasum -a 256` of the file = the approved hash). The
owner approved its content on 2026-11-30 (FU03 decisions 02). Two approval rows exist (`execution/approvals/approvals.tsv:136`,
`:141`), but the strict check says the approval is not valid: `python3 scripts/pack_approval.py check <FU03>` → "ENGEL:
insan adımı yok: satırı ekleyen ve merge eden aynı yazar … sonuç: onay geçersiz", exit 1, at HEAD and with `--ref
origin/main` (`a778a32a9`). The registry row still says `draft` (`module-id-registry.md:136`). FU03's code exists on no
branch of this clone (`git log --all -S TRUSTED_MDM_REFERENCE_CONSUMER -- services` → 0 commits). That a second fix is
pending is relayed (aktarılan), not measured.

**Every pack or draft that plans to edit the policy file (F-1).** Measured with
`git grep -n -E "ServiceIdentityTokenAudiencePolicy|IsAllowedPair|IsAllowedAudience" -- execution docs ':!docs/records'`
and reading each hit:

| # | Pack / draft (status) | Planned change in `ServiceIdentityTokenAudiencePolicy.cs` | Where | In Auth code today |
|---|---|---|---|---|
| 1 | MOD-0033-FU03 DL-1 (ready-for-dev front matter; approval invalid, above) | replaces "`Diten.MDM` × any allowed audience" with a closed pair table; adds `TRUSTED_MDM_REFERENCE_CONSUMER` × `Diten.Manufacturing`, `Diten.SupplyChain`, `Diten.GOAL` | FU03 `:171`, `:235-236` | no |
| 2 | MOD-0262-FU01 DL-2 (ready-for-dev; `approval_status: pending`) | adds `TRUSTED_DOCUMENT_REPOSITORY_CONSUMER` to `IsAllowedAudience`; caller `Diten.MDM` (relies on today's "MDM × any"); Auth owner, date TBD | `execution/domains/platform-shared-services/module-packs/MOD-0262-FU01-document-binary-store.md:251`, `:149` | no (`git grep` of the literal in `services/Diten.AuthService` → 0) |
| 3 | MOD-0012-FU01 DL-5, X-1 (ready-for-dev; `approval_status: pending`) | one pair (`Diten.Inventory`, `TRUSTED_SECRET_VAULT_CONSUMER`); existing pairs unchanged | `MOD-0012-FU01-tenant-runtime-secret-vault.md:233`, `:574`; `WP-0012-FU01-DL2-resolve-contract.md:103` | no |
| 4 | MOD-0040-FU02 DL-9 (ready-for-dev) | a service audience for Platform record-code background callers; whether it is an FU02 revision or a new FU is TBD | `MOD-0040-FU02-record-code-service.md:1404`, `:1447-1451` | no |
| 5 | PKG-A draft "MOD-0033-FU02 · Treasury Workflow Service Identity" (`DRAFT / OWNER DECISION REQUIRED / NOT AUTHORIZED`; written for repository `ERP-vNext-recovery`) | L1: `IsAllowedPair` closed list for a Treasury service name (name owner TBD, `:126`) | `docs/roadmap/plans/erp-finance-legal-module-intake-01/PKG-A-MOD-0033-FU02-TREASURY-WORKFLOW-IDENTITY-DRAFT-v0.1.md:29`, `:164`; also `PKG-A-D1-DECISION-PROPOSAL-v0.2.md:146` | no |
| 6 | MOD-0360-FU01 (draft r4) | needs `TRUSTED_SUPPLIER_BINDING_CONSUMER` for `Diten.SupplyChain` (receiver Auth itself; SQ-3); the pack does not name the policy file (`grep -n ServiceIdentityTokenAudiencePolicy` → 0 lines) | `docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md:32-34`; `MOD-0148-supplier-portal.md:107-108` | no |
| 7 | **MOD-0033-FU04 (this pack)** | one literal + one pair | DL-1 | no |

Hits read and **not** counted as planned edits: MOD-0290-FU08 `:236`, `:286` (cites FU03 DL-1 as the Auth half of its
receiver); MOD-0126 `:819` (cites PKG-A; "v1'de kullanılmaz"); MOD-0290 `:4164` (reuses the file unchanged); MOD-0033-FU02
`:231` (the file's origin). Pack 2 is the one that silently depends on today's shape: if it lands after FU03, it must add a
pair row, not only a literal (its owner's concern; reported here, not changed).

**Why FU04 cannot be "one line" on today's code.** Adding `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` only to
`IsAllowedAudience` would let **`Diten.MDM`** obtain the Procurement audience (pair = "MDM × any allowed audience",
`:15-17`) and would still refuse `Diten.SupplyChain`. FU04 needs the closed pair table that FU03 DL-1 introduces.

**Decision (F-2): option (b) is removed.** rev 1 offered (b) "FU04 first, building the pair table itself". It is no longer
an option of this pack, for three reasons: (1) under (b) AC-4, AC-8, AC-13 and two Failure Path rows cannot be measured,
because they rely on FU03's `TRUSTED_MDM_REFERENCE_CONSUMER` and `svc-supplychain`, which are in no code (above), and the
request validator would answer 400 for that literal (`IssueServiceIdentityTokenValidator.cs:14`) where the criteria
expect 403; (2) writing a second set of acceptance variants doubles the review for a path the pack does not recommend;
(3) (b) would rebuild FU03's core under another pack and invalidate the starting state FU03's approved text describes.
If the owner wants FU04 before FU03, that is a **new revision** of this pack with its own criteria, review and approval.

**Rule for all seven (K-4).** One change to this file on main at a time; each branch is cut from main after the previous
one merged; FU03 DL-1 goes before FU04 DL-1. The order among the others is free. FU04's criteria do not assume what else
has landed: AC-1 and AC-10 compare against **main at FU04's merge base** (the expected-set diff), not against a fixed
count, so FU04 stays measurable whichever of packs 2–6 merge first. Parallel branches on the file are refused: a merge
conflict on `:10-17` resolved carelessly can reopen "MDM × any".

| Option for FU04 | What | Conflict risk |
|---|---|---|
| **(a) after FU03 DL-1 on main — the only option in this pack** | one literal + one table row on top of FU03's table; extends FU03's matrix test | none textual if cut from main after the previous merge; FU04 waits for FU03's valid approval and code |
| parallel with any of packs 1–6 | — | refused (above) |

## 8. Runtime Constraints

Token contract, unchanged from FU02: `POST /api/internal/v1/auth/service-tokens/issue`; headers `X-Service-Client-Id`,
`X-Service-Client-Secret`; body only `tenantId` and `audience`; RS256 with `kid`; exactly the claims `iss`, `aud`, `sub`
(the identity id), `actor_type=service`, `service_name`, **one** `tenant_id`, `jti`, `iat`, `nbf`, `exp`
(`ServiceIdentityTokenIssuer.cs:45-55`); TTL 300 s; no refresh; one tenant and one audience per token. No legal-entity
claim: the legal entity travels in `X-Legal-Entity-Id` and is checked by Procurement (named section, item 1).

DL-1 policy:

- The allowed pairs are a closed, ordinal, exact table: the table on main at FU04's merge base, unchanged, plus
  (`Diten.SupplyChain`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`).
- **One direction.** The pair lets SupplyChain obtain a token **for** Procurement. `Diten.Procurement` (the receiver),
  `Diten.MDM`, `Diten.Manufacturing`, `Diten.GOAL` and any other name cannot obtain `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`;
  the new identity cannot obtain any other audience, including `TRUSTED_MDM_REFERENCE_CONSUMER`, although
  `Diten.SupplyChain` × that audience is an allowed pair (FU03): the identity-audience equality check stops it
  (`IssueServiceIdentityTokenHandler.cs:77-82`), even when a wrong-purpose grant row exists.
- No wildcard, prefix match, case folding or configuration-driven extension. Adding Treasury (K-5, closed) needs a new
  owner word, a new revision of this pack and its own approval before any code change (record 03, `:16`).
- **SEC-001 deviation, with reason (F-8).** `.antigravity/rules/security-jwt.md:14` says Authority, Audience and Secret
  are never hard-coded but come from configuration. The audience literal and pair table here are compile-time constants
  on purpose, as in FU02 Section D and FU03: (1) they are the issuer's **trust boundary**, not a validator's connection
  setting; if configuration could add a pair, an environment file could widen who may mint which token without code
  review, an approval row or a sabotage test; (2) the closed list is what the registry validator checks a declaration
  against at startup (`ServiceClientRegistryValidator.cs:41-44`), so a typo stops Auth instead of issuing; (3) nothing
  secret is in the literal. What stays in configuration, as the rule wants: issuer, signing key, key id, lifetime
  (`ServiceIdentityTokenIssuer.cs:30-32`), client declarations and grants (FU02 F.1). The human JWT is untouched.

Security: raw secrets and tokens are never stored, logged, put in an audit row, an error message, a test artefact or a
report; Auth stores credential hashes only. Credentials, secrets and grants stay owner-only operational steps (FU02 F.1,
F.2, Section E). No code that creates, rotates, revokes or grants is added; the dev bootstrap is not extended.

Tenant isolation: one `tenant_id` per token, set only after the persisted `(tenant, identity, audience)` grant is found
(`IssueServiceIdentityTokenHandler.cs:84-91`); the client serves only the tenants listed in its declaration. At
Procurement, `X-Tenant-Id` ≠ `tenant_id` answers 401 and a foreign legal entity 404 (MOD-0140 `:433`).

**Cross-tenant answers 403, not 404 — recorded exception (F-9).** The tenant rule says a cross-tenant access answers 404.
At the issuance endpoint a request for a tenant without a grant answers 403 (`IssueServiceIdentityTokenHandler.cs:84-89`),
unchanged from FU02. Reasons: (1) the endpoint reads no tenant-owned record; `tenantId` is the scope the client asks for,
not a resource id, so there is nothing whose existence a 404 would hide; (2) the answer is the same 403 for a foreign
tenant, an unknown tenant and a granted-but-disabled tenant (the handler looks only for an enabled grant), so it is not an
existence oracle; (3) the caller is an authenticated first-party service, and the 403 is audited. FU04 does not change
it; AC-3 measures it.

## 9. Layout & Shell Contract

Backend-only. `shell: none`; no `.cshtml` is created, so no Razor `Layout` line is written. No navigation, page or
browser surface.

## 10. Backend File Convention

DL-1 edits one static policy class in `Application/Features/ServiceIdentityTokens/`; no command, query, handler,
validator, model or DI registration is added; Golden Reference CQRS folders do not apply (FU02 §10, FU03 §10). The policy
stays the single place where pairs are decided.

## 11. Frontend File Contract

None. No view, JS, l10n resource or route.

## 12. Validation Rules

| Field / fact | Rule | Where | Answer |
|---|---|---|---|
| `audience` (body) | exact member of the closed audience list, ≤ 128, no comma or control character | request validator | 400 |
| `tenantId` (body) | non-empty GUID | request validator | 400 |
| client id / secret headers | exact, present once | parser, verifier | 400 / 401 |
| `(service_name, audience)` | in the closed pair table | handler, issuer, registry, operational | 403 (handler); startup stop (registry); contract error (operational); 503 (issuer refusal mapped by handler) |
| identity `AllowedAudience` | equals the requested audience; empty resolves to the audit audience | handler | 403 |
| identity `AllowedAudience` | resolvable from the closed list | handler | 409 |
| tenant grant | enabled `(tenant, identity, audience)` row | grant repository | 403 (recorded exception, Runtime Constraints) |
| registry declaration | all fields present; `ServiceName` + `AllowedAudience` in the pair table | registry validator | startup stops; entry index and field named, no value |

## 13. Failure Path to Verify

| Case | Expected |
|---|---|
| Unknown audience literal (`TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER ` with trailing space, lower-case variant, comma list, `SUPPLIER_ELIGIBILITY_READ`) | 400, no repository read |
| Unknown client; wrong, expired or revoked credential | 401, same body as today; unknown client audited under the fixed unknown-client code (`IssueServiceIdentityTokenHandler.cs:146-148`) |
| Identity with `service_name` `Diten.Procurement`, `Diten.MDM` or `Diten.Manufacturing` and `AllowedAudience = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` asks that audience | 403 audience not permitted (`:77-82`), even with an enabled grant |
| New identity asks `TRUSTED_MDM_REFERENCE_CONSUMER`, `TRUSTED_AUDIT_SOURCE_INGEST` or any other audience | 403, even with a matching wrong-purpose grant |
| FU03's `svc-supplychain` (MDM audience) asks `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` | 403: identity audience ≠ request |
| New-client identity with empty `AllowedAudience` asks the new audience | 403: empty resolves to the audit audience |
| Cross-tenant: grant for tenant A, request for tenant B | 403 tenant grant missing (`:84-89`; recorded exception); no token; denial audited |
| Persisted identity audience outside the list; credential state inconsistent | 409 (`:65-75`) |
| Audit write fails after signing | 503, token not handed out (`:94-98`) |
| Persistence or issuer unavailable; budget over two seconds | 503 / 504 (unchanged) |
| Declaration with a missing `AllowedAudience`, a duplicate client code, or (`Diten.Procurement`, new audience) | Auth startup stops; message names entry index and field only |
| Declaration deployed before DL-1 code | Auth startup stops (Dependencies, "Order inside Auth") |
| Concurrent credential rotation | unchanged FU02 Section E CAS: one winner |

## 14. Authorization Convention

- The issuance endpoint takes no user JWT. Client authentication proves the service; the persisted tenant/audience grant
  authorizes issuance; the pair table bounds which service may ever ask which audience.
- The token carries no permission, role, email or user claim and grants only `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` for
  one tenant. **No new permission key** — "ayrı izin adı" in the owner's question is the audience (K-1 (ii) closed,
  record 02), because the receiver's own rule is that the service token carries no permission claim (MOD-0140 `:375`:
  "Servis token'ı izin claim'i taşımaz"; `:463`) and FU02 forbids roles/permissions claims in it (FU02 `:115`). The user
  path keeps `procurement.suppliers.eligibility.read` / `procurement.suppliers.read` (`SuppliersController.cs:52`), which
  this pack neither adds nor changes. `Modules.*` / `Platform.*` formats do not apply.
- What the token may do at Procurement is decided by MOD-0140 alone: "the scheme itself is the authorization" on the two
  endpoints, bound to no other endpoint (`MOD-0140-supplier-onboarding.md:375`, `:463`).

## 15. Gateway / API Routing Decision

No Gateway change. The issuance endpoint stays internal and outside Ocelot (FU02 §15). Whether SupplyChain reaches
Procurement's two endpoints through the existing `/api/suppliers/{everything}` route or directly is MOD-0140's and
MVP-6's decision (MOD-0140 `:474`: no gateway change needed for the eligibility routes). No integration-agent task here.

## 16. Acceptance Criteria

AC state is tracked in the acceptance record (`scripts/acceptance_record.py`); here each item is only "defined". Every
sabotage breaks **production code**, never a test double, and is shown in the delivery record as "break, red, restore,
green". AC-1…AC-11 and AC-15 belong to DL-1, AC-12…AC-14 to DL-2. **Baseline** = the merge base of the DL-1 branch with
main (FU03 DL-1 included, K-4); no criterion assumes a fixed number of pairs or audiences.

- [ ] AC-1 (zorunlu) — Pair table, exact, measured against the baseline: the policy's true-set equals, by exact set equality, the expected set written in `ServiceIdentityTokenAudiencePolicyTests`; the DL-1 diff of that expected set against the baseline adds exactly one entry, (`Diten.SupplyChain`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`), and removes none; the diff of the audience list adds exactly the one literal. The matrix covers every service name and audience present in the baseline table, plus `Diten.Procurement`, `Diten.SupplyChainService` and case and whitespace variants of names and literals. **Wrong service_name rejected:** `Diten.Procurement`, `Diten.MDM`, `Diten.SupplyChainService`, `diten.supplychain` × the new audience → false. Sabotage: opening the new audience to any service (or reverting `IsAllowedPair` to "`Diten.MDM` × any allowed audience") turns the matrix red.
- [ ] AC-2 (zorunlu) — Issue: a registered `svc-supplychain-supplier-eligibility` identity (`Diten.SupplyChain`, `AllowedAudience = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) with an active credential and an enabled grant for tenant A gets 200 and one RS256 token with `aud = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, `service_name = Diten.SupplyChain`, `tenant_id = A`, `sub = ServiceClientIdentityIds.FromClientCode("svc-supplychain-supplier-eligibility")`, `iat == nbf`, `exp − nbf = 300` and exactly the ten claims (MOD-0140 checks all of these, `:375`). Sabotage: removing the new pair from the table turns it red.
- [ ] AC-3 (zorunlu) — Cross-tenant: with a grant for tenant A only, a request for tenant B returns 403 (recorded exception, not 404) with no token and a denial audit row with result tenant-grant-missing; the real-Mongo grant test shows A/B isolation for the new audience. Sabotage: the grant lookup ignoring the tenant turns it red.
- [ ] AC-4 (zorunlu) — **Wrong audience rejected, both identities of one service:** the new identity asking `TRUSTED_MDM_REFERENCE_CONSUMER` (an allowed pair for `Diten.SupplyChain`) or any other baseline audience, and FU03's `svc-supplychain` asking `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, each return 403 audience-not-permitted, also when a matching wrong-purpose grant row exists. Sabotage: removing the identity-audience equality check (`IssueServiceIdentityTokenHandler.cs:78`) turns a case red.
- [ ] AC-5 (zorunlu) — **One direction:** an identity with `service_name` `Diten.Procurement` (the receiver) and `AllowedAudience = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, with an active credential and an enabled grant, gets 403; so do `Diten.MDM` and `Diten.Manufacturing` identities set up the same way; a declaration (`Diten.Procurement`, new audience) stops startup. Sabotage: adding `Diten.Procurement` to the new audience's row turns it red.
- [ ] AC-6 (zorunlu) — Missing audience value: a persisted `Diten.SupplyChain` identity with empty `AllowedAudience` and an enabled new-audience grant gets 403 for the new audience; a declaration without `AllowedAudience` stops startup. Sabotage: making the empty-value fallback resolve to the requested audience turns it red.
- [ ] AC-7 (zorunlu) — Unknown audience literal: the variants of Failure Path row 1 are refused by `IssueServiceIdentityTokenValidator` and `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` is accepted by it (new rows in `Validator_accepts_only_each_exact_bounded_audience` and `Validator_rejects_case_trim_and_multi_audience_drift`, `ServiceIdentityTokenSecurityContractTests.cs:82-107`). Sabotage: removing `.Must(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience)` (`IssueServiceIdentityTokenValidator.cs:14`) turns the reject theory red.
- [ ] AC-8 (zorunlu) — Registry and operational: the declaration (`svc-supplychain-supplier-eligibility`, `Diten.SupplyChain`, new audience) validates and reconciles to an identity whose id is `FromClientCode(...)`, alongside a `svc-supplychain` declaration for the MDM audience (two identities, one service name); (`Diten.SupplyChain`, `TRUSTED_WORKFLOW_CONSUMER`) and (`Diten.MDM`, new audience) stop startup with entry index and field, no value. The operational read and rotate operations accept the new pair and refuse a pair outside the table. Sabotage: the registry validator skipping the pair check (`ServiceClientRegistryValidator.cs:43-44`), and separately the operational pair check (`ServiceClientOperationalProvisioningService.cs:235`), each turn a test red.
- [ ] AC-9 (zorunlu) — Issuer defense in depth: `ServiceIdentityTokenIssuer.Issue` refuses (`Diten.Procurement`, new audience) and (`Diten.MDM`, new audience) even when called directly, and the handler maps the refusal to 503 as today. Sabotage: removing the issuer's pair check (`ServiceIdentityTokenIssuer.cs:27`) turns it red.
- [ ] AC-10 (zorunlu) — **Existing pairs unchanged and no leak:** every pair true in the baseline is still true and issues the same claims (measured by AC-1's expected-set diff: no removed entry, one added; no fixed count); an MDM identity with empty `AllowedAudience` still resolves to `TRUSTED_AUDIT_SOURCE_INGEST`; captured logs, audit rows and error texts of the issue, denial and registry tests contain neither the raw client secret nor the issued token; the full AuthService suites and the Auth API Release build pass; Platform's validator tests pass unmodified. Sabotage: deleting one baseline pair from the table turns the exact-set test red; passing `request.ClientSecret` into `ServiceIdentityTokenAudit.Metadata` at `IssueServiceIdentityTokenHandler.cs:156` turns the denial no-secret test red.
- [ ] AC-11 (zorunlu) — DL-1 diff: `git diff --name-only` of the DL-1 branch lists only DL-1 Repo Scope paths; no Procurement, SupplyChain, contract, appsettings, `ocelot.json`, MDM, Platform or tool file. Negative check: any path outside the list fails the slice.
- [ ] AC-12 (zorunlu) — Pilot enablement: in the pilot environment, after DL-1 is deployed, Auth starts with the one declaration; the startup notices show the identity and its pilot-tenant grant created, by client code only. Negative check: no hash, secret or token text in the startup output.
- [ ] AC-13 (zorunlu) — Pilot issuance: a real token request by the new client for the pilot tenant and the new audience gets 200; each attempt has its issued or denied audit row. Negative check: the same client for a non-granted tenant and for `TRUSTED_MDM_REFERENCE_CONSUMER` gets 403 and no token.
- [ ] AC-14 (isteğe bağlı) — Cross-service (E5): the real Auth-issued token of AC-13 is accepted by Procurement on `GET /{supplierId}/eligibility` for the pilot tenant. Negative check: the same token is refused on `GET /eligible` (never 200). Measured and recorded under MOD-0140 DL-7 (`:517`), which this pack does not duplicate.
- [ ] AC-15 (zorunlu) — **Receiver isolation, one audience = one receiver, measured as a base diff (rev 3, F-1; set widened in rev 3.1, review d17ed3ed F-1):** B = the baseline above (merge base of the DL-1 branch with main). **Allowed set** (one set for the positive and the negative check): Auth `services/Diten.AuthService/**`; Procurement's receiver `services/Diten.ProcurementService/**` (MOD-0140 DL-7); SupplyChain, the client, `services/Diten.SupplyChainService/**` (MVP-6; code, tests and configuration — the repository's client precedent keeps the audience literal in C# constants, e.g. `services/Diten.MdmService/src/Diten.MdmService.Infrastructure/ReferenceData/AuthWorkflowVerifiedMarketServiceIdentityProvider.cs:13`; a client is a sender, not a receiver). The DL-1 delivery record shows: (1) **FU04's own diff** — `git diff --name-only -G "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER" B..<DL-1 head> -- services` lists only paths under `services/Diten.AuthService/` (DL-1 adds the literal only in Auth), and `git diff --name-only B..<DL-1 head>` does not list `services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs` (the lines that bind each Platform scheme to one exact audience and to `service_name` `Diten.MDM`, `:224-225`, `:306`, `:309`, `:331-332`, stay as in B); (2) **the tree at the DL-1 head** — `git grep -l "TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER" -- services` lists only files in the allowed set. The criterion does not assume whether MOD-0140 DL-7 or the SupplyChain client merged before or after B: files of the allowed set pass whether present or absent. Negative check: a path outside `services/Diten.AuthService/` in (1), or any grep hit outside the allowed set in (2) (MDM, Platform, any other service), fails the slice. DL-2 changes no repository file; its record repeats (2) on the main commit deployed in the pilot, with the same allowed set. The receiver's own wrong-audience 401 test is MOD-0140's (`:536`).

## 17. Test Expectations

| AC | Test (file) | Kind | Sabotage (production code) |
|---|---|---|---|
| AC-1 | `ServiceIdentityTokenAudiencePolicyTests`: matrix of every baseline service name and audience + `Diten.Procurement` + variants; exact expected set; expected-set diff vs baseline = +1, −0 (in the delivery record) | unit + process | new audience opened to any service; `IsAllowedPair` back to "MDM × any" |
| AC-2 | `ServiceIdentityTokenIssueTests`, `ServiceIdentityTokenSecurityContractTests`: claims, RS256, `kid`, TTL, `iat == nbf`, `sub` | unit / security contract | new pair removed |
| AC-3 | `ServiceIdentityTokenMongoTests` (A/B grants for the new audience); `ServiceIdentityTokenHandlerTests` denial audit | real Mongo / unit | tenant predicate removed from grant lookup |
| AC-4 | `ServiceIdentityTokenHandlerTests` (two `Diten.SupplyChain` identities, crossed requests, wrong-purpose grants) | unit | equality check at handler `:78` removed |
| AC-5 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | unit | `Diten.Procurement` added to the new row |
| AC-6 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | unit | empty fallback resolves to the requested audience |
| AC-7 | `ServiceIdentityTokenSecurityContractTests` (`:82-107`), new rows | unit | `.Must` removed from validator `:14` |
| AC-8 | `ServiceClientRegistryValidationTests`, `ServiceClientRegistryReconcilerTests`, `ServiceClientOperationalProvisioningRunnerTests` | unit | registry pair check skipped; operational pair check skipped |
| AC-9 | `ServiceIdentityTokenIssueTests` | unit | issuer pair check removed |
| AC-10 | existing FU02/FU03 suites; exact-set test; `ServiceIdentityTokenAuditMongoTests` with a new-audience case; full AuthService suites + Release build; Platform `TrustedServiceTokenValidationTests` run, not edited | regression / unit / real Mongo | one baseline pair deleted; secret passed into audit metadata at handler `:156` |
| AC-11 | `git diff --name-only` in the delivery record | process | none (process proof) |
| AC-12, AC-13 | pilot startup notices and audit rows, read-only, by the CT after the owner's declaration | live tour | none (operational) |
| AC-14 | MOD-0140 DL-7 record | live tour (E5) | none (MOD-0140's) |
| AC-15 | base diff `B..<DL-1 head>` (`-G` on the literal; Platform file not in `--name-only`) and `git grep -l` of the literal against the allowed set, in the DL-1 record; the grep repeated in the DL-2 record | process | none (process proof; the negative check is the diff and the grep) |

Slice map: AC-1…AC-11 and AC-15 are DL-1, AC-12…AC-14 are DL-2 (AC-15's grep (2) is repeated in the DL-2 record).

Real-Mongo tests use the test-owned dynamic `127.0.0.1` replica and a fixed test database, never the application
database on 27017 (FU02 E.5). Counts are real run numbers compared with a baseline; known pre-existing reds are named.
A test that never turns red under its sabotage is not a guard.

## 18. Ready-for-dev Checklist

- [x] Golden Reference decision written (`none`, header note); front matter complete (`target` carries no date: "FU03 DL-1 main'e girdikten sonra ölçülür", K-8 closed).
- [x] Layout & Shell Contract: no `.cshtml`, no `Layout` line.
- [x] Validation Rules, Failure Path to Verify (duplicate, missing, unauthorized, cross-tenant, concurrency), Authorization Convention and Gateway decision written.
- [x] Audited Events written; no new write command.
- [x] Acceptance Criteria identified, each mandatory code item with a production-code sabotage or a process proof.
- [x] Procurement dependency written as its own section (XMC-001); no Procurement file in scope.
- [x] Every pack and draft that edits the same policy file listed (F-1); option (b) removed (F-2).
- [x] K-11 decision record: `docs/records/decisions/2026-12/mod-0033-fu04-decisions-01.md` (commit `ea19c2b45`).
- [x] K-1 (i) audience literal and K-1 (ii) reading of "ayrı izin adı", K-4 order, K-6 MOD-0033 approver, K-8 target closed (record 02); K-2 service-name list and K-5 Treasury out closed (record 03). MOD-0140's mirroring of K-1/K-2 is its own pack's work.
- [ ] K-3 client code.
- [ ] K-7 registry row `MOD-0033-FU04` on main before the approval row.
- [ ] Independent review (CT-APR-02) of this hash and CT-APR-01 approval row on main.
- [ ] FU03 DL-1 merged to main before FU04 DL-1 code starts (K-4).
- [ ] DL-2 only: K-9 timing and K-10 pilot environment, tenant and grants; DL-1 deployed there.

## 19. Implementation Notes

**Measured today.** Auth's closed list has three audiences (`ServiceIdentityTokenAudiencePolicy.cs:10-13`) and every pair
needs `Diten.MDM` (`:15-17`). Procurement has no service-token receiver (named section, item 1). SupplyChain reads
eligibility with the caller's token (item 2).

**Risk: HIGH.** Reasons: (1) first approval of this pack (`pack_approval.py` computes HIGH for a first approval, as it
did for FU03); (2) it changes the security policy that decides which service may mint which token — a cross-service
trust boundary; (3) the wrong edit fails open in a non-obvious way (the "MDM × any" trap; a widened row lets any
first-party service read supplier eligibility in any granted tenant); (4) the same ~36-line file is the target of six
other packs or drafts (Order section, F-1). Mitigations: one runtime file, exact-set test against the baseline (AC-1,
AC-10), receiver-isolation grep (AC-15), sabotage per check, receiver negative tests owned by MOD-0140, and the
one-change-at-a-time rule (K-4). The runtime change itself is small; the risk is in the boundary, not in the size.

**Service names.** `service_name` is a label Auth assigns from the identity; the token family is `Diten.<Domain>`
(FU03 §19). `Diten.SupplyChain` is the value MOD-0140 S-5 and MOD-0148 (`:107`) use; the service's own name elsewhere is
`Diten.SupplyChainService`, which is **not** accepted (AC-1).

**Estimate (per slice; measured and estimated parts kept apart).**

| Item | Value | Kind |
|---|---|---|
| FU03 pack phase: first draft `84fcc654f` 2026-11-30 14:09 → rev 2 `a97532d6f` 14:17 → ready-for-dev `598c6e7fc` 15:31 → approval row `ebe0a7792` 16:44 | ≈ 2 h 35 min, owner in the chat | **measured** (`git log --all` on the FU03 pack and `approvals.tsv`) |
| FU03 time to a **valid** approval | not reached on 2026-12-03 (strict check: "onay geçersiz") | **measured as open**; duration unknown |
| FU03 code phase | not written on any branch | **measured as absent** |
| FU03 DL-1 ~10 h (8–14), DL-2 ~4 h (3–6) (FU03 `:402-403`) | FU03's own estimate | **estimate, never measured** |
| FU04 pack phase so far | rev 1 commit `ea19c2b45` 11:07 → review `4bdeb3d41` 11:14 → rev 2 the same day | **measured** for the commits; rev 2 time not yet committed |
| FU04 pack to valid approval | 2–3 h with the owner present, plus the valid-approval path (unknown, see FU03) | estimate from the measured FU03 precedent |
| **FU04 DL-1** | **~5 h (4–8)**: one literal + one row (< 0.5 h); matrix extended over the baseline names and audiences; new-identity cases in eight test files; about twelve sabotage runs (Test Expectations); full Auth suites, real Mongo and Release build (fixed cost, as FU03); rebase if another pack on the file merged first (+0.5–1 h) | estimate, derived from FU03's unmeasured estimate |
| **FU04 DL-2** | **~3 h (2–5)** owner and CT time: one credential pair, one declaration, restart, read-only checks; most of it waits on the owner | estimate, scaled from FU03 DL-2 (three clients → one) |
| Not counted | MOD-0140 DL-7 receiver; SupplyChain client; FU03 D-5 amendment and FU08 row; further environments; the waiting time for FU03 DL-1 | — |

**Plan alignment.** No plan row was given and the plan workbook is not in the repository; neither MOD-0140 S-5 nor FU03
names a plan capability id for this work. Not invented: `plan kimliği yok` / `plan satırı yok`.

**Registry row (K-7).** `MOD-0033-FU04` is written to `execution/registries/module-id-registry.md` in a separate change
that reaches main **before** the approval row (FU03 D-8 pattern). This pack does not write it.

**Code branch proposal.** `feature/pss/mod-0033-fu04-trusted-supplier-eligibility-consumer-audience-dl1`, cut from main
after FU03 DL-1 merges (K-4). The `branch` field is the pack text's branch.

**Not run.** No build, test, service or live call. The MVP-2 side's preparation of the receiver change, its link of
MOD-0148 FU01 DL-2 to FU04 and the pending second FU03 fix are relayed (aktarılan), not measured.

## 20. Follow-up Items

1. **Treasury client (K-5).** When a Treasury service exists and has a `service_name` (PKG-A leaves the name to an owner,
   `:126`), and a Treasury pack asks for the service-token read (MOD-0119 v1 says no, `:1416`), one pair here and the
   name on MOD-0140's list; per K-5 (record 03) only with a new owner word and a new revision of this pack. Treasury's
   bulk `GET /eligible` stays closed unless MOD-0140 changes S-4 (`:375`).
2. MOD-0140 S-5 text (`:763`) still says "MOD-0119 pack'i `draft`"; MOD-0119 is now `ready-for-dev`. **To be reported**
   to the MOD-0140 owner by the CT; not done by this pack and not changed here (XMC-001).
3. MOD-0262-FU01 DL-2 relies on today's "MDM × any"; after FU03 DL-1 it needs a pair row (Order section, pack 2).
   **To be reported** to its owner by the CT.
4. MOD-0148's second audience `TRUSTED_SUPPLIER_BINDING_CONSUMER` (receiver Auth, MOD-0360-FU01 SQ-3), MOD-0012-FU01 X-1,
   MOD-0040-FU02 DL-9 and PKG-A: each its own pack's scope, sequenced by the K-4 rule.
5. Procurement → MDM identity: FU03 D-5 amendment (named section, item 3).
6. Dev bootstrap for more than one declared client (FU03 Follow-up 4).
7. Grants for every tenant instead of a per-tenant list (FU03 Follow-up 5).

## 21. Audited Events

**The service's audit infrastructure today:** `auth-kullanici-iletimi` is accepted (path `b`); `auth-gunlugu` and
`auth-rbac-gunlugu` are `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`). Issuance is a recorded
exception (`:26`, class İ5): every issued and refused token request is a security event in `authAuditLogs`, and an
issued token whose row cannot be written is not handed out.

| Command | Event | Object (type) | Path | Changed fields | Exception class + reason |
|---|---|---|---|---|---|
| `IssueServiceIdentityTokenCommand` (unchanged; one new pair) | `ServiceIdentityTokenAudit.IssuedEvent` / `DeniedEvent` (existing) | issue request (ephemeral) | existing İ5 | client code, tenant, audience, UTC day, result | İ5 — no persistent business record changes; the new audience appears in the existing rows |

- DL-1 adds no write command and changes none. DL-2 creates one identity and its grants only through the existing FU02
  Section F registry, which writes its audit row before each creation; unchanged.
- Never recorded: raw secret, token, credential hash.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | core slice — Auth closed pair table gains TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER for Diten.SupplyChain only; issue, refusal, registry and operational behavior through the one policy file (after MOD-0033-FU03 DL-1 on main, K-4) | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | pilot enablement, owner-run, no repository change (depends on DL-1 deployed; K-9, K-10): one client declaration and its pilot tenant grant, read-only verification | Repo Scope, Dependencies, Runtime Constraints, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

DL-1 is the core slice and can merge alone: until an identity and grant exist the new pair issues nothing, and until
MOD-0140 DL-7 ships no endpoint accepts the token. DL-2 should not run before the SupplyChain client and the Procurement
receiver exist in the pilot (K-9): a credential nobody uses is exposure without benefit. Both slices need E4. The
cross-service proof (AC-14, E5) is recorded by MOD-0140 DL-7.

## Open Decisions (K)

"Owner" column = who decides. "Ask the owner" marks the rows that go to the owner as questions; the others are CT work
or are asked later.

| # | Topic | Options | Pack recommendation (not a decision) | Owner | Ask the owner | Needed before |
|---|---|---|---|---|---|---|
| K-1 | Audience literal (MOD-0140 S-5 proposal) **and the reading of "ayrı izin adı"** | — | **closed (record 02, `:25-26`):** (i) `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` (named in the owner's question, answered «Evet, açılsın»); (ii) "ayrı izin adı" = the service audience; no RBAC permission key — a service token carries no permission claim (MOD-0140 `:375`, `:463`) and FU02 forbids roles/permissions claims in it (FU02 `:115`). Procurement must use the same literal (MOD-0140's work) | CT (reading of the owner's answer) | no (closed) | — |
| K-2 | Allowed `service_name` list | — | **closed (record 03, `:15`):** only `Diten.SupplyChain`; word «Evet, öyle olsun» (relayed). Closes the Auth half of S-5; MOD-0140's accepted list must match | Auth owner | no (closed) | — |
| K-3 | Client code of SupplyChain's second identity | `svc-supplychain-supplier-eligibility` · other | `svc-supplychain-supplier-eligibility` (one identity per (service, audience), FU03 §4); same code in every environment | Auth owner + MVP-6 owner | **yes** | DL-1 code (test data) / DL-2 |
| K-4 | Order on the shared policy file (FU03 and the packs of the Order section) | — | **closed (record 02, `:27`):** (a) FU03 DL-1 first, then FU04; one change to the file on main at a time; each branch cut from main after the previous merge. FU04 before FU03 = a new revision of this pack | CT (technical order) | no (closed) | — |
| K-5 | Treasury in the list | — | **closed (record 03, `:16`):** out of scope; added later only with a new owner word and a new revision of this pack; word «Evet, öyle olsun» (relayed) | Auth owner | no (closed) | — |
| K-6 | Who approves FU04 for MOD-0033 | — | **closed (record 02, `:28`):** the Auth owner, as for FU03; asked when the approval is due | relayed by CT · Destek | no (closed) | — |
| K-7 | Registry row `MOD-0033-FU04` | separate change on main | before the approval row | CT · Auth (prepares) + owner (merge) | no (CT work; owner only merges) | approval row |
| K-8 | Target date | — | **closed (record 02, `:29`):** no date; front matter `target` says "FU03 DL-1 main'e girdikten sonra ölçülür"; the `2026-12-10` proposal of rev 1–2 is removed | CT | no (closed) | — |
| K-9 | When DL-2 runs | after MOD-0140 DL-7 receiver and SupplyChain client exist in the pilot · right after DL-1 | after receiver and client | Auth owner + MOD-0140 owner + MVP-6 owner | **yes** | DL-2 |
| K-10 | Pilot environment, tenant and grant model | named by the owner; per-tenant list (FU02 F.1) · entitlement-driven | one tenant in Local Development first; per-tenant list | owner + environment owner | later (at DL-2) | DL-2 |
| K-11 | Decision record for the relayed scope word «Evet, açılsın» | — | **closed:** `docs/records/decisions/2026-12/mod-0033-fu04-decisions-01.md` (commit `ea19c2b45`) | CT · Auth | no (closed) | — |

## Review closure (rev 2)

Review `docs/records/reviews/MOD-0033-FU04/2026-12-03-c95cdc09.md` (rev 1, KOŞULLU).

| F | Level | Finding (short) | Closure in rev 2 | State |
|---|---|---|---|---|
| F-1 | ÖNEMLİ | Packs editing the same policy file under-counted; AC-1/AC-10 and K-4 did not account for them | Order section: table of seven packs/drafts, measured by `git grep` (MOD-0262-FU01 `:251`, MOD-0040-FU02 `:1404`, PKG-A `:29`, `:164` added, plus non-counted hits named); AC-1, AC-10 bound to "baseline + exactly one pair" (expected-set diff), no fixed count; K-4 widened to one change at a time for all of them | closed |
| F-2 | ÖNEMLİ | AC-4, AC-8, AC-13 and Failure Path rows unmeasurable under K-4 (b) | (b) removed, with three reasons (Order section, "Decision (F-2)"); FU04 before FU03 = new revision | closed |
| F-3 | ÖNEMLİ | Owner's question paraphrased; "izin adı = audience" not confirmed | Question quoted from the record (`:24`) in the header; K-1 (ii) asks the owner to confirm, with the CT recommendation and MOD-0140 `:375`; Authorization Convention says it is unconfirmed | closed in text; the confirmation itself is open in K-1 |
| F-4 | DÜŞÜK | Decision record said missing; K-11 open | Header cites the record; K-11 and the checklist row closed | closed |
| F-5 | DÜŞÜK | Two citations one line off | MOD-0119 `status` → `:11`; `POST /validate` → `:196-197` | closed |
| F-6 | DÜŞÜK | FU03 called "approved content" and "approval invalid" | Module Summary now says: content approved by the owner 2026-11-30; approval row invalid under strict check; code not written | closed |
| F-7 | DÜŞÜK | No receiver-side criterion for "one audience = one receiver" | Ownership: Platform measured (`:224-225`, `:306`, `:309`, `:331-332`), MDM receiver absent in code; new AC-15 (grep of the literal + unchanged Platform lines, DL-1 and DL-2 records) | closed |
| F-8 | DÜŞÜK | SEC-001 deviation unexplained | Runtime Constraints, "SEC-001 deviation, with reason" (`security-jwt.md:14`) | closed |
| F-9 | DÜŞÜK | Cross-tenant 403 not written as an exception | Runtime Constraints, "Cross-tenant answers 403, not 404 — recorded exception"; Validation Rules, Failure Path and AC-3 point to it | closed |
| F-10 | DÜŞÜK | Relayed facts written as measured; MOD-0148 FU01 DL-2 link missing | "(aktarılan)" marking defined in the header and used; Follow-up 2–3 "to be reported"; named section quotes the record's MOD-0148 FU01 DL-2 link as relayed and records that this clone has no MOD-0148-FU01 pack | closed |

## Review closure (rev 3)

Review `docs/records/reviews/MOD-0033-FU04/2026-12-03-d5cb0823.md` (rev 2, KOŞULLU). The rev 2 table above stays as
history. rev 3 changes only the K closures of records 02 and 03 and the ÖNEMLİ finding F-1; DÜŞÜK findings not brought in
by a K closure are left to the approval note.

| F | Level | Finding (short) | Closure in rev 3 | State |
|---|---|---|---|---|
| F-1 | ÖNEMLİ | AC-15 assumed when other modules merge; positive and negative text named different sets | AC-15 rewritten as a base diff against B (merge base): FU04's own diff adds the literal only under `services/Diten.AuthService/`; the tree grep at the DL-1 head is checked against one allowed set (Auth, Procurement receiver, SupplyChain `appsettings*.json`) for both the positive and the negative check; files of the allowed set pass whether merged before B or not; DL-2 repeats the grep with the same set. Test Expectations row, slice map and Ownership sentence aligned | closed |
| F-2 | DÜŞÜK | K-1 question bundled two decisions; RBAC option contradicted FU02 `:115`, MOD-0140 `:375`, `:463` | brought in by the K-1 closure: the question is gone; the K-1 row states the closure with FU02 `:115` and MOD-0140 `:375`, `:463` as the reason | closed (by K-1) |
| F-3 | DÜŞÜK | "every scheme" / "twice" wrong for `TrustedWorkflowDelegatedUser` | onay notunda kapatılır, rev 3'te değişmedi | open (approval note) |
| F-4 | DÜŞÜK | AC-1 audience list "+1" without "−0" | onay notunda kapatılır, rev 3'te değişmedi | open (approval note) |
| F-5 | DÜŞÜK | K-4 rule written as binding the other six packs; MOD-0262-FU01 Platform half not in the table | onay notunda kapatılır, rev 3'te değişmedi | open (approval note) |
| F-6 | DÜŞÜK | 403 exception without citation of `multi-tenancy.md:54` and FU02 `:141` | onay notunda kapatılır, rev 3'te değişmedi | open (approval note) |
| F-7 | DÜŞÜK | K-8 open while rev 2 was reviewed; records 02/03 change the hash | brought in by the K-8 closure: K-8 is closed (no date, front matter `target` per record 02). rev 3 is a new hash; the d5cb0823 review covers only rev 2, so rev 3 needs its own narrow independent review | closed (by K-8); new review owed |

Open after rev 3: K-3, K-7, K-9, K-10 (K-11 closed since rev 2).

## Review closure (rev 3.1)

Review `docs/records/reviews/MOD-0033-FU04/2026-12-03-d17ed3ed.md` (rev 3, KOŞULLU). The rev 3 table above stays as
history. Round budget: rev 3.1 changes only the ÖNEMLİ finding; DÜŞÜK findings are closed in the approval note.

| F | Level | Finding (short) | Closure in rev 3.1 | State |
|---|---|---|---|---|
| F-1 | ÖNEMLİ | AC-15 allowed only SupplyChain `appsettings*.json`; the client precedent keeps the literal in C# constants | AC-15's allowed set for SupplyChain is `services/Diten.SupplyChainService/**` (client, a sender); the negative list no longer names SupplyChain code; the "Receiver side" sentence says the same set | closed |
| F-2 | DÜŞÜK | K-1 closure cites FU02 `:115` and MOD-0140 `:463`, not record 02's own reason (02:26) | onay notunda kapatılır, rev 3.1'de değişmedi | open (approval note) |
| F-3 | DÜŞÜK | `pack_approval.py card` shows "Repo Scope: (bölüm yok)" and a history row under open decisions | onay notunda kapatılır, rev 3.1'de değişmedi (tool behaviour, not pack content) | open (approval note) |

Open after rev 3.1: K-3, K-7, K-9, K-10.
