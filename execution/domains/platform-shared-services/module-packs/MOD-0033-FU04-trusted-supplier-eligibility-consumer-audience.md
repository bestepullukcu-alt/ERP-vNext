---
id: MOD-0033-FU04
name: Trusted Supplier Eligibility Consumer Audience
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: GlobalEntityBase
status: draft
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-03
target: 2026-12-10
form_field_count: 0
parent_module: MOD-0033
consumers: MOD-0140 (receiver, Diten.ProcurementService) / Diten.SupplyChainService (MOD-0148)
---

# MOD-0033-FU04 — Trusted Supplier Eligibility Consumer Audience

> **Draft, not approved.** `status: draft`. No code may be written from this text. Code needs: the owner's own word
> «onayla» on a revision of this file, an independent review (CT-APR-02) of its hash, a CT-APR-01 approval row on main,
> the registry row (K-7) on main before that row, and the order decision K-4.
> Nothing here authorizes a credential, secret, tenant grant, configuration, data change, service start, push or PR.
>
> **Authority.** `AGENTS.md` §1 (authority order) and §7 (approved pack before code; DCP-002). Scope decision, relayed:
> the owner answered «Evet, açılsın» on 2026-12-03 (relayed by CT · Destek) to the question "should a separate name and a
> new small Auth pack be opened for the supplier eligibility read?". That is a **scope decision, not an approval**. No
> decision record file exists yet (`git grep -l "MOD-0033-FU04" -- docs/records` → 0 files); K-11. The need comes from
> MOD-0140 §20 S-5 (`execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md:763`: "AÇIK; zaman: DL-7
> öncesi; sahip: Auth sahibi") and from MOD-0033-FU03, which left this receiver out on purpose
> (`MOD-0033-FU03-service-identity-reference-read-audience.md:117-119`: "The receiver is Procurement, not MDM … Separate
> follow-up"). The "separate name" in the owner's question is the **audience literal**; this pack adds no RBAC
> permission key (Authorization Convention).
>
> **DCP-002 proof.** Re-run by the pack author on 2026-12-03:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0033-FU04 --parent MOD-0033 --name "Trusted Supplier
> Eligibility Consumer Audience"` → `OK  MOD-0033-FU04: proven against Blueprint/registry.` (exit 0).
> Discovery re-run by the pack author: `--discover "supplier eligibility service identity audience"` → exit 3 ("inceleme
> gerekli"), `rapor-sha256 e88053119c44ff7869ee87e71b03db82b8e1aac441b8dad17542b4f60782e6f5` at HEAD `2f82cceca`
> (the CT's earlier run at `9520066b4` reported `9b5db71c…`; the hash covers HEAD and ref lists, so it moves with HEAD;
> the findings are the same four). Findings and their reading:
> registry and pack **MOD-0033-FU03** = sibling under the same parent, edits the same policy file, explicitly excluded
> this work (Section "Order with MOD-0033-FU03" below; not a duplicate); gateway `suppliers` → 5065 = the **producer**
> (Procurement, the receiver of this audience), producer-consumer, not a duplicate; task Q502 (MOD-0147 DL-1, DONE) =
> word match, unrelated to a service audience. Not seen by the tool (its own `EKSİK` lines): unpushed branches,
> uncommitted work, chats. The registry has no `MOD-0033-FU04` row (K-7).
>
> **Golden Reference decision.** Neither Slim nor Compact. Backend-only security policy work; no page, DataTable, form or
> route. `shell: none`, `golden_reference: none`, `form_field_count: 0`, no `data_mode` (no list), as in FU02 and FU03.
>
> **Measurement base.** Worktree HEAD `2f82cceca` (branch `chore/ct/auth-ct-01`); `origin/main` `a778a32a9`
> (`git rev-list --left-right --count HEAD...origin/main` → `9 3`). For the paths cited here `git diff --stat HEAD
> origin/main` differs only in one Auth test file (`OperationalSingleInstanceLockTests.cs`), which this pack does not
> cite. Every `file:line` was read at HEAD with numbered reads or `grep -n`. A CT pre-measurement note (2026-12-03) was
> used only as a list of claims; each claim used here was measured again. Nothing was built or run.

## 1. Module Summary

FU02 gave AuthService a short-lived, RS256, one-tenant, one-audience service token. Its closed policy issues it to one
service, `Diten.MDM`, for three audiences (`ServiceIdentityTokenAudiencePolicy.cs:5-8`, `:10-13`, `:15-17`). FU03
(approved content, code not written) adds the first non-Platform receiver, MDM. FU04 adds the **second non-Platform
receiver, Procurement**: one audience literal and one allowed pair.

| Client code (proposal, K-3) | `service_name` | `AllowedAudience` |
|---|---|---|
| `svc-supplychain-supplier-eligibility` | `Diten.SupplyChain` | `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` |

- **Audience** `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` — MOD-0140's proposal (`MOD-0140-supplier-onboarding.md:375`,
  `:763`: "öneri …, yalnız öneri"). It is the Auth owner's decision; K-1 asks for confirmation; this pack recommends this
  name.
- **Allowed `service_name`:** only `Diten.SupplyChain` (MOD-0140 S-5 list, `:763`). Treasury is **out of scope** (K-5):
  there is no Treasury service and no Treasury service name (`AGENTS.md:84`: "FinanceTreasury Service (planlı — kod yok)";
  `ls services/Diten.FinanceTreasuryService` → no such directory), and MOD-0119 says its v1 does not use a service token
  (`execution/domains/finance-treasury/module-packs/MOD-0119-accounts-payable.md:1416`). S-5's wording "MOD-0119 pack'i
  `draft`" is stale (MOD-0119 front matter now `status: ready-for-dev`, `:10`); the reason still holds.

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
  and tenant-grant model and issuance (FU02 §2; FU03 §2). Who approves FU04 for MOD-0033 is K-6 (FU03 D-2 named the Auth
  owner for FU03).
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
  audience → 401). Auth's part is to never mint the wrong audience for an identity (AC-4).
- **Not this pack — other audiences on the same file.** MOD-0148 also needs `TRUSTED_SUPPLIER_BINDING_CONSUMER` for
  `Diten.SupplyChain`, whose receiver is **Auth itself** (MOD-0360-FU01 S2S `binding_rev` endpoint; owner decision SQ-3,
  `docs/records/decisions/2026-11/dc03-supplier-user-binding-owner-decisions-01.md:32-34`; `MOD-0148-supplier-portal.md:107-108`).
  It is a different receiver, so a different audience, owned by MOD-0360-FU01 (`status: draft`). MOD-0012-FU01 plans the
  pair (`Diten.Inventory`, `TRUSTED_SECRET_VAULT_CONSUMER`) in the same file (its X-1 row,
  `execution/domains/platform-shared-services/module-packs/MOD-0012-FU01-tenant-runtime-secret-vault.md:233`). FU04
  adds neither (Risks; Follow-up Items).

## 3. Owned Objects

- **Audience literal** `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` (K-1).
- **One allowed pair** in the closed pair table: (`Diten.SupplyChain`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) (K-2).
- No new entity, collection, index, endpoint, permission key, command or configuration model.
- Operational data, **not code** (DL-2): one `ServiceClientIdentity` for the client of K-3, one `ServiceClientTenantGrant`
  per tenant it serves, credentials per environment.

**Naming, measured.** Auth's literals are `TRUSTED_<capability>_CONSUMER` except the audit one
(`ServiceIdentityTokenAudiencePolicy.cs:6-8`); Platform validates four of that family
(`services/Diten.Platform/src/Diten.Platform.API/Security/TrustedServiceTokenValidationExtensions.cs:17`, `:21`, `:23`,
`:30`). `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` keeps the family form and names what is read; it is 37 characters, upper
case, no comma or control character, so the request validator accepts it once it is in the closed list
(`IssueServiceIdentityTokenValidator.cs:13-14`: ≤ 128, exact value, `.Must(IsAllowedAudience)`). It is narrower than the
receiver (Procurement also has non-eligibility endpoints) on purpose: MOD-0140 opens only the two eligibility reads to a
service token (`:375`).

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

Tests (existing files extended):

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs` (created by FU03 DL-1; under K-4 (b) created here)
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
`execution/registries/module-id-registry.md` (K-7 is a separate change), `docs/records/**`, and the packs MOD-0033,
MOD-0033-FU02, MOD-0033-FU03, MOD-0140, MOD-0148, MOD-0119, MOD-0360-FU01 and MOD-0012-FU01. No direct Mongo write, no
startup auto-provisioning beyond FU02 Section F as it is.

## 7. Dependencies

- **MOD-0033-FU02**: issuer, identity/grant model, Section F declared registry, Section E rotation, used unchanged.
  Registry status `review / local integration` (`execution/registries/module-id-registry.md:135`).
- **MOD-0033-FU03 DL-1** (recommended prerequisite, K-4): the closed pair table. See "Order with MOD-0033-FU03".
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

**1. Procurement receiver — MOD-0140 DL-7 (owner: MOD-0140; preparation: Beste, MVP-2 side).** Measured in
`MOD-0140-supplier-onboarding.md`:

| What | Where | Note |
|---|---|---|
| Accepts the service token **only** on `POST /validate` and single `GET /{supplierId}/eligibility`; `GET /eligible` and every other endpoint closed (S-4) | `:375`, `:463`, `:517` | Treasury bulk read would need a MOD-0140 pack change (`:375`) |
| Scheme in Platform's shape: exact claim set `iss, aud, sub, actor_type, service_name, tenant_id, jti, iat, nbf, exp`; `iat == nbf`; `exp = nbf + 300` | `:375`, `:411` | matches FU02's issuer (`ServiceIdentityTokenIssuer.cs:45-55`, TTL 300) |
| `service_name` is an **explicit list** (configuration, no wildcard, ordinal exact); outside the list → 401 | `:375`, `:433`, `:536` | FU04's K-2 value `Diten.SupplyChain` must be on it; the two lists must agree |
| Audience literal registered by the Auth owner | `:375`, `:351`, `:587`, `:825` | FU04's K-1 value |
| `X-Tenant-Id` must equal `tenant_id`, else 401 | `:375`, `:433` | Auth puts exactly one `tenant_id` in the token |
| `X-Legal-Entity-Id` mandatory and re-validated (C2) through **Procurement's own MDM identity**; if that identity is missing, the service-token request gets **503** (LE check never skipped) | `:375`, `:433` | see item 3 |
| Wrong audience, unlisted `service_name`, expired, extra/missing claim → 401; foreign LE → 404 | `:433`, `:536` | receiver-side negative tests are MOD-0140's |
| Security scheme enters the contract only in additive version **1.5.0** | `:56`, `:825` | `supplier.openapi.yaml` is MOD-0140's |

Today (measured): Procurement has no service-token scheme (`git grep -n -i -E "TRUSTED_|TrustedService|service_name" --
services/Diten.ProcurementService/src` → 0 lines); the controller is `[Authorize]` with user permissions only
(`services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Controllers/SuppliersController.cs:19`; single
eligibility `:51-57` with `[HasAnyPermission("procurement.suppliers.eligibility.read", "procurement.suppliers.read")]`;
`POST /validate` `:195-196`). No MOD-0140 DL-7 branch is visible in this clone (`git branch -a | grep -i -E
"0140|procure"` lists only docs, `feature/procurement-mvp-2` and a gateway-port fix). Beste's statement that she will
prepare the receiver change is **relayed** (CT · Destek, 2026-12-03), not measured. Whether Procurement also pins `sub`
is MOD-0140's choice; its text pins only the `service_name` list. If it later pins `sub`, the client code of K-3 becomes a
cross-service contract (as in FU03 D-3).

**2. SupplyChain client — MVP-6 (owner: MVP-6 / MOD-0148).** Token provider, per-tenant cache, call with `X-Tenant-Id` and
`X-Legal-Entity-Id`, error mapping (MOD-0148 maps Procurement's rejection of the service token (401 / 403) to 503 with no write,
`MOD-0148-supplier-portal.md:219-228`). Today SupplyChain reads eligibility with the **caller's** token through the Gateway (MOD-0147,
`services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:102-107`), and the string
`"Diten.SupplyChain"` occurs nowhere in service code (`git grep -c '"Diten.SupplyChain"' -- services` → 0 files).

**3. Procurement → MDM identity — MOD-0033-FU03 D-5 (owners: MOD-0140 + MDM + Auth).** MOD-0140 DL-7 part (i): Procurement
calls MDM's legal-entity check with its own service identity (FU03 `:114-116`, D-5 `:465`: "add when MOD-0140 reaches
DL-7, as one amendment here and in FU08"). Without it, every service-token request to Procurement answers 503 (MOD-0140
`:375`). It is an FU03 amendment, **not** FU04 scope: different receiver (MDM), different audience.

**Order of the chain (recommendation).** FU03 DL-1 → FU04 DL-1 → { MOD-0140 DL-7 receiver; FU03 D-5 amendment and its
FU08 allow-list row; SupplyChain client } → FU04 DL-2 in the pilot → cross-service proof recorded under MOD-0140 DL-7
(`:517`). MOD-0140 DL-7 does not need FU04's code to be built: its tests use signed test tokens of the same shape
(`:536`); it needs only the names K-1 and K-2 closed.

## Order with MOD-0033-FU03

**Measured state of FU03 (2026-12-03).** Pack hash `ad07e820…` (`shasum -a 256` of the file at HEAD = the approved hash).
Two approval rows exist (`execution/approvals/approvals.tsv:136`, `:141`), but the strict check says the approval is not
valid: `python3 scripts/pack_approval.py check <FU03>` → "ENGEL: insan adımı yok: satırı ekleyen ve merge eden aynı yazar …
sonuç: onay geçersiz", exit 1, at HEAD and with `--ref origin/main` (`a778a32a9`). The registry row still says `draft`
(`module-id-registry.md:136`). FU03's code exists on no branch of this clone (`git log --all -S
TRUSTED_MDM_REFERENCE_CONSUMER -- services` → 0 commits). That a second fix is pending is relayed, not measured.

**Overlap.** FU03 DL-1 replaces `IsAllowedPair` ("`Diten.MDM` × any allowed audience", `:15-17`) with a closed pair table
and adds a literal to `IsAllowedAudience` (`:10-13`). FU04 needs the same two places. A third and fourth pack plan the
same file (MOD-0012-FU01 X-1; MOD-0360-FU01 if it issues its audience through this policy — its text does not name the
file; `grep -n ServiceIdentityTokenAudiencePolicy` in that pack → 0 lines).

**The trap if FU04 is written on today's code without the table.** Adding `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` only
to `IsAllowedAudience` would let **`Diten.MDM`** obtain the Procurement audience (pair = "MDM × any allowed audience")
and would still refuse `Diten.SupplyChain`. So FU04 cannot be "one line" on today's code; it needs the pair table.

| Option | What | Cost | Conflict risk |
|---|---|---|---|
| **(a) after FU03 DL-1 on main (recommended)** | FU04 adds one literal and one table row on top of FU03's table and extends FU03's matrix test | smallest (Estimate) | textual: none if FU04 branches from main after FU03 merges; FU04 waits for FU03's valid approval and code |
| (b) independent, FU04 first | FU04 builds the closed pair table itself (MDM's three pairs + its own) | ≈ FU03 DL-1 effort; FU03 must then rebase and its AC-1 matrix ("the four audiences", FU03 `:326`) gains a fifth audience | high: same lines (`:10-17`) and same new test file in both; FU03's approved text describes a starting state that would no longer exist |
| (c) parallel branches | both edit the same lines at once | — | merge conflict certain on `:10-17`; a careless resolution can reopen "MDM × any" — **not recommended** |

Recommendation: **(a)**. FU04's DL-1 code starts only after FU03 DL-1 is merged to main; the FU04 branch is cut from that
main. If FU03 stays blocked and the owner wants FU04 first, (b) is the fallback, decided explicitly (K-4) and with FU03
re-based. In every option, AC-1 and AC-10 are the guard against a silent "MDM × any" or "any service" widening.

## 8. Runtime Constraints

Token contract, unchanged from FU02: `POST /api/internal/v1/auth/service-tokens/issue`; headers `X-Service-Client-Id`,
`X-Service-Client-Secret`; body only `tenantId` and `audience`; RS256 with `kid`; exactly the claims `iss`, `aud`, `sub`
(the identity id), `actor_type=service`, `service_name`, **one** `tenant_id`, `jti`, `iat`, `nbf`, `exp`
(`ServiceIdentityTokenIssuer.cs:45-55`); TTL 300 s; no refresh; one tenant and one audience per token. No legal-entity
claim: the legal entity travels in `X-Legal-Entity-Id` and is checked by Procurement (named section, item 1).

DL-1 policy:

- The allowed pairs are a closed, ordinal, exact table. Under K-4 (a): FU03's six pairs unchanged plus
  (`Diten.SupplyChain`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`). Under K-4 (b): the three `Diten.MDM` pairs unchanged plus
  that one pair.
- **One direction.** The pair lets SupplyChain obtain a token **for** Procurement. `Diten.Procurement` (the receiver),
  `Diten.MDM`, `Diten.Manufacturing`, `Diten.GOAL` and any other name cannot obtain `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`;
  the new identity cannot obtain any other audience, including `TRUSTED_MDM_REFERENCE_CONSUMER`, although
  `Diten.SupplyChain` × that audience is an allowed pair (FU03): the identity-audience equality check stops it
  (`IssueServiceIdentityTokenHandler.cs:77-82`), even when a wrong-purpose grant row exists.
- No wildcard, prefix match, case folding or configuration-driven extension. Adding Treasury (K-5) is a code change with
  its own approval.

Security: raw secrets and tokens are never stored, logged, put in an audit row, an error message, a test artefact or a
report; Auth stores credential hashes only. Credentials, secrets and grants stay owner-only operational steps (FU02 F.1,
F.2, Section E). No code that creates, rotates, revokes or grants is added; the dev bootstrap is not extended.

Tenant isolation: one `tenant_id` per token, set only after the persisted `(tenant, identity, audience)` grant is found
(`IssueServiceIdentityTokenHandler.cs:84-91`); the client serves only the tenants listed in its declaration. At
Procurement, `X-Tenant-Id` ≠ `tenant_id` answers 401 and a foreign legal entity 404 (MOD-0140 `:433`).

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
| tenant grant | enabled `(tenant, identity, audience)` row | grant repository | 403 |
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
| Cross-tenant: grant for tenant A, request for tenant B | 403 tenant grant missing (`:84-89`); no token; denial audited |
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
  one tenant. **No new permission key**: the user path keeps `procurement.suppliers.eligibility.read` /
  `procurement.suppliers.read` (`SuppliersController.cs:52`), which this pack neither adds nor changes. `Modules.*` /
  `Platform.*` formats do not apply.
- What the token may do at Procurement is decided by MOD-0140 alone: "the scheme itself is the authorization" on the two
  endpoints, bound to no other endpoint (`MOD-0140-supplier-onboarding.md:375`, `:463`).

## 15. Gateway / API Routing Decision

No Gateway change. The issuance endpoint stays internal and outside Ocelot (FU02 §15). Whether SupplyChain reaches
Procurement's two endpoints through the existing `/api/suppliers/{everything}` route or directly is MOD-0140's and
MVP-6's decision (MOD-0140 `:474`: no gateway change needed for the eligibility routes). No integration-agent task here.

## 16. Acceptance Criteria

AC state is tracked in the acceptance record (`scripts/acceptance_record.py`); here each item is only "defined". Every
sabotage breaks **production code**, never a test double, and is shown in the delivery record as "break, red, restore,
green". AC-1…AC-11 belong to DL-1, AC-12…AC-14 to DL-2. Pair counts below assume K-4 (a); under (b) read "the three
`Diten.MDM` pairs" for "FU03's six pairs".

- [ ] AC-1 (zorunlu) — Pair table, exact: the policy returns true for exactly FU03's six pairs and (`Diten.SupplyChain`, `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`), and false for every other combination of the known service names (`Diten.MDM`, `Diten.Manufacturing`, `Diten.SupplyChain`, `Diten.GOAL`, `Diten.Procurement`, `Diten.Inventory`) and the five audiences, plus case and whitespace variants of the name and the literal. **Wrong service_name rejected:** `Diten.Procurement`, `Diten.MDM`, `Diten.SupplyChainService`, `diten.supplychain` × the new audience → false. Sabotage: widening the new audience to "any service" (or reverting `IsAllowedPair` to "`Diten.MDM` × any allowed audience") turns the matrix red.
- [ ] AC-2 (zorunlu) — Issue: a registered `svc-supplychain-supplier-eligibility` identity (`Diten.SupplyChain`, `AllowedAudience = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`) with an active credential and an enabled grant for tenant A gets 200 and one RS256 token with `aud = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, `service_name = Diten.SupplyChain`, `tenant_id = A`, `sub = ServiceClientIdentityIds.FromClientCode("svc-supplychain-supplier-eligibility")`, `iat == nbf`, `exp − nbf = 300` and exactly the ten claims (MOD-0140 checks all of these, `:375`). Sabotage: removing the new pair from the table turns it red.
- [ ] AC-3 (zorunlu) — Cross-tenant: with a grant for tenant A only, a request for tenant B returns 403 with no token and a denial audit row with result tenant-grant-missing; the real-Mongo grant test shows A/B isolation for the new audience. Sabotage: the grant lookup ignoring the tenant turns it red.
- [ ] AC-4 (zorunlu) — **Wrong audience rejected, both identities of one service:** the new identity asking `TRUSTED_MDM_REFERENCE_CONSUMER` (an allowed pair for `Diten.SupplyChain`) or any existing audience, and FU03's `svc-supplychain` asking `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, each return 403 audience-not-permitted, also when a matching wrong-purpose grant row exists. Sabotage: removing the identity-audience equality check (`IssueServiceIdentityTokenHandler.cs:78`) turns a case red.
- [ ] AC-5 (zorunlu) — **One direction:** an identity with `service_name` `Diten.Procurement` (the receiver) and `AllowedAudience = TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, with an active credential and an enabled grant, gets 403; so do `Diten.MDM` and `Diten.Manufacturing` identities set up the same way; a declaration (`Diten.Procurement`, new audience) stops startup. Sabotage: adding `Diten.Procurement` to the new audience's row turns it red.
- [ ] AC-6 (zorunlu) — Missing audience value: a persisted `Diten.SupplyChain` identity with empty `AllowedAudience` and an enabled new-audience grant gets 403 for the new audience; a declaration without `AllowedAudience` stops startup. Sabotage: making the empty-value fallback resolve to the requested audience turns it red.
- [ ] AC-7 (zorunlu) — Unknown audience literal: the variants of Failure Path row 1 are refused by `IssueServiceIdentityTokenValidator` and `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` is accepted by it (new rows in `Validator_accepts_only_each_exact_bounded_audience` and `Validator_rejects_case_trim_and_multi_audience_drift`, `ServiceIdentityTokenSecurityContractTests.cs:82-107`). Sabotage: removing `.Must(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience)` (`IssueServiceIdentityTokenValidator.cs:14`) turns the reject theory red.
- [ ] AC-8 (zorunlu) — Registry and operational: the declaration (`svc-supplychain-supplier-eligibility`, `Diten.SupplyChain`, new audience) validates and reconciles to an identity whose id is `FromClientCode(...)`, alongside a `svc-supplychain` declaration for the MDM audience (two identities, one service name); (`Diten.SupplyChain`, `TRUSTED_WORKFLOW_CONSUMER`) and (`Diten.MDM`, new audience) stop startup with entry index and field, no value. The operational read and rotate operations accept the new pair and refuse a pair outside the table. Sabotage: the registry validator skipping the pair check (`ServiceClientRegistryValidator.cs:43-44`), and separately the operational pair check (`ServiceClientOperationalProvisioningService.cs:235`), each turn a test red.
- [ ] AC-9 (zorunlu) — Issuer defense in depth: `ServiceIdentityTokenIssuer.Issue` refuses (`Diten.Procurement`, new audience) and (`Diten.MDM`, new audience) even when called directly, and the handler maps the refusal to 503 as today. Sabotage: removing the issuer's pair check (`ServiceIdentityTokenIssuer.cs:27`) turns it red.
- [ ] AC-10 (zorunlu) — **Existing pairs unchanged and no leak:** every pair that was true before FU04 is still true and issues the same claims; an MDM identity with empty `AllowedAudience` still resolves to `TRUSTED_AUDIT_SOURCE_INGEST`; the pair-table test asserts the full true-set by exact equality (not "contains"), so a removed or an added pair both fail it; captured logs, audit rows and error texts of the issue, denial and registry tests contain neither the raw client secret nor the issued token; the full AuthService suites and the Auth API Release build pass; Platform's validator tests pass unmodified. Sabotage: deleting one existing `Diten.MDM` pair from the table turns the exact-set test red; passing `request.ClientSecret` into `ServiceIdentityTokenAudit.Metadata` at `IssueServiceIdentityTokenHandler.cs:156` turns the denial no-secret test red.
- [ ] AC-11 (zorunlu) — DL-1 diff: `git diff --name-only` of the DL-1 branch lists only DL-1 Repo Scope paths; no Procurement, SupplyChain, contract, appsettings, `ocelot.json`, MDM, Platform or tool file. Negative check: any path outside the list fails the slice.
- [ ] AC-12 (zorunlu) — Pilot enablement: in the pilot environment, after DL-1 is deployed, Auth starts with the one declaration; the startup notices show the identity and its pilot-tenant grant created, by client code only. Negative check: no hash, secret or token text in the startup output.
- [ ] AC-13 (zorunlu) — Pilot issuance: a real token request by the new client for the pilot tenant and the new audience gets 200; each attempt has its issued or denied audit row. Negative check: the same client for a non-granted tenant and for `TRUSTED_MDM_REFERENCE_CONSUMER` gets 403 and no token.
- [ ] AC-14 (isteğe bağlı) — Cross-service (E5): the real Auth-issued token of AC-13 is accepted by Procurement on `GET /{supplierId}/eligibility` for the pilot tenant. Negative check: the same token is refused on `GET /eligible` (never 200). Measured and recorded under MOD-0140 DL-7 (`:517`), which this pack does not duplicate.

## 17. Test Expectations

| AC | Test (file) | Kind | Sabotage (production code) |
|---|---|---|---|
| AC-1 | `ServiceIdentityTokenAudiencePolicyTests`: full matrix of six service names × five audiences + variants; exact true-set | unit | new audience opened to any service; `IsAllowedPair` back to "MDM × any" |
| AC-2 | `ServiceIdentityTokenIssueTests`, `ServiceIdentityTokenSecurityContractTests`: claims, RS256, `kid`, TTL, `iat == nbf`, `sub` | unit / security contract | new pair removed |
| AC-3 | `ServiceIdentityTokenMongoTests` (A/B grants for the new audience); `ServiceIdentityTokenHandlerTests` denial audit | real Mongo / unit | tenant predicate removed from grant lookup |
| AC-4 | `ServiceIdentityTokenHandlerTests` (two `Diten.SupplyChain` identities, crossed requests, wrong-purpose grants) | unit | equality check at handler `:78` removed |
| AC-5 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | unit | `Diten.Procurement` added to the new row |
| AC-6 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | unit | empty fallback resolves to the requested audience |
| AC-7 | `ServiceIdentityTokenSecurityContractTests` (`:82-107`), new rows | unit | `.Must` removed from validator `:14` |
| AC-8 | `ServiceClientRegistryValidationTests`, `ServiceClientRegistryReconcilerTests`, `ServiceClientOperationalProvisioningRunnerTests` | unit | registry pair check skipped; operational pair check skipped |
| AC-9 | `ServiceIdentityTokenIssueTests` | unit | issuer pair check removed |
| AC-10 | existing FU02/FU03 suites; exact-set test; `ServiceIdentityTokenAuditMongoTests` with a new-audience case; full AuthService suites + Release build; Platform `TrustedServiceTokenValidationTests` run, not edited | regression / unit / real Mongo | one existing pair deleted; secret passed into audit metadata at handler `:156` |
| AC-11 | `git diff --name-only` in the delivery record | process | none (process proof) |
| AC-12, AC-13 | pilot startup notices and audit rows, read-only, by the CT after the owner's declaration | live tour | none (operational) |
| AC-14 | MOD-0140 DL-7 record | live tour (E5) | none (MOD-0140's) |

Slice map: AC-1…AC-11 are DL-1, AC-12…AC-14 are DL-2.

Real-Mongo tests use the test-owned dynamic `127.0.0.1` replica and a fixed test database, never the application
database on 27017 (FU02 E.5). Counts are real run numbers compared with a baseline; known pre-existing reds are named.
A test that never turns red under its sabotage is not a guard.

## 18. Ready-for-dev Checklist

- [x] Golden Reference decision written (`none`, header note); front matter complete (`target` is a proposal, K-8).
- [x] Layout & Shell Contract: no `.cshtml`, no `Layout` line.
- [x] Validation Rules, Failure Path to Verify (duplicate, missing, unauthorized, cross-tenant, concurrency), Authorization Convention and Gateway decision written.
- [x] Audited Events written; no new write command.
- [x] Acceptance Criteria identified, each mandatory code item with a production-code sabotage or a process proof.
- [x] Procurement dependency written as its own section (XMC-001); no Procurement file in scope.
- [ ] K-1 audience literal and K-2 service-name list confirmed by the Auth owner (and mirrored by the MOD-0140 owner).
- [ ] K-3 client code; K-4 order with FU03; K-6 MOD-0033 approver; K-8 target; K-11 decision record.
- [ ] K-7 registry row `MOD-0033-FU04` on main before the approval row.
- [ ] Independent review (CT-APR-02) of this hash and CT-APR-01 approval row on main.
- [ ] Under K-4 (a): FU03 DL-1 merged to main before FU04 DL-1 code starts.
- [ ] DL-2 only: K-9 timing and K-10 pilot environment, tenant and grants; DL-1 deployed there.

## 19. Implementation Notes

**Measured today (HEAD `2f82cceca`).** Auth's closed list has three audiences (`ServiceIdentityTokenAudiencePolicy.cs:10-13`)
and every pair needs `Diten.MDM` (`:15-17`). Procurement has no service-token receiver (named section, item 1).
SupplyChain reads eligibility with the caller's token (item 2).

**Risk: HIGH.** Reasons: (1) first approval of this pack (`pack_approval.py` computes HIGH for a first approval, as it
did for FU03); (2) it changes the security policy that decides which service may mint which token — a cross-service
trust boundary; (3) the wrong edit fails open in a non-obvious way (the "MDM × any" trap; a widened row lets any
first-party service read supplier eligibility in any granted tenant); (4) it shares one ~36-line file with three other
packs (FU03, MOD-0012-FU01, possibly MOD-0360-FU01). Mitigations: one runtime file, exact-set matrix test (AC-1, AC-10),
sabotage per check, receiver negative tests owned by MOD-0140, and the K-4 order. The runtime change itself is small;
the risk is in the boundary, not in the size.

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
| FU04 pack phase | 2–3 h with the owner present, plus the valid-approval path (unknown, see FU03) | estimate from the measured FU03 precedent |
| **FU04 DL-1 under K-4 (a)** | **~5 h (4–8)**: one literal + one row (< 0.5 h); matrix extended to five audiences and six names; new-identity cases in eight test files; about twelve sabotage runs (Test Expectations); full Auth suites, real Mongo and Release build (fixed cost, as FU03) | estimate, derived from FU03's unmeasured estimate |
| FU04 DL-1 under K-4 (b) | ~10 h (8–14), as FU03 DL-1, plus ~1–2 h for FU03 to rebase | estimate |
| **FU04 DL-2** | **~3 h (2–5)** owner and CT time: one credential pair, one declaration, restart, read-only checks; most of it waits on the owner | estimate, scaled from FU03 DL-2 (three clients → one) |
| Not counted | MOD-0140 DL-7 receiver; SupplyChain client; FU03 D-5 amendment and FU08 row; further environments | — |

**Plan alignment.** No plan row was given and the plan workbook is not in the repository; neither MOD-0140 S-5 nor FU03
names a plan capability id for this work. Not invented: `plan kimliği yok` / `plan satırı yok`.

**Registry row (K-7).** `MOD-0033-FU04` is written to `execution/registries/module-id-registry.md` in a separate change
that reaches main **before** the approval row (FU03 D-8 pattern). This pack does not write it.

**Code branch proposal.** `feature/pss/mod-0033-fu04-trusted-supplier-eligibility-consumer-audience-dl1`, cut from main
after FU03 DL-1 merges (K-4 (a)). The `branch` field is the pack text's branch.

**Not run.** No build, test, service or live call. Beste's preparation of the receiver change and the pending second
FU03 fix are relayed, not measured.

## 20. Follow-up Items

1. **Treasury client (K-5).** When a Treasury service exists and has a `service_name`, and a Treasury pack asks for the
   service-token read (MOD-0119 v1 says no, `:1416`), one pair here (revision or new FU) and the name on MOD-0140's list.
   Treasury's bulk `GET /eligible` stays closed unless MOD-0140 changes S-4 (`:375`).
2. MOD-0140 S-5 text (`:763`) still says "MOD-0119 pack'i `draft`"; MOD-0119 is now `ready-for-dev`. Reported to the
   MOD-0140 owner; not changed here (XMC-001).
3. MOD-0148's second audience `TRUSTED_SUPPLIER_BINDING_CONSUMER` (receiver Auth, MOD-0360-FU01 SQ-3): MOD-0360-FU01's
   scope; if issued through this policy, one more row on the same file, sequenced after FU04 or FU03 the same way (K-4).
4. MOD-0012-FU01 X-1 pair (`Diten.Inventory`, `TRUSTED_SECRET_VAULT_CONSUMER`) on the same file: same sequencing note.
5. Procurement → MDM identity: FU03 D-5 amendment (named section, item 3).
6. Dev bootstrap for more than one declared client (FU03 Follow-up 4).
7. Grants for every tenant instead of a per-tenant list (FU03 Follow-up 5).

## 21. Audited Events

**The service's audit infrastructure today:** `auth-kullanici-iletimi` is accepted (path `b`); `auth-gunlugu` and
`auth-rbac-gunlugu` are `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:10-14`, as cited by FU03).
Issuance is a recorded exception (`:26`, class İ5): every issued and refused token request is a security event in
`authAuditLogs`, and an issued token whose row cannot be written is not handed out.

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

| # | Topic | Options | Pack recommendation (not a decision) | Owner | Needed before |
|---|---|---|---|---|---|
| K-1 | Audience literal (MOD-0140 S-5 proposal) | `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER` · other | **`TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`**; Procurement must use the same literal | Auth owner (decides) + MOD-0140 owner (mirrors) | DL-1 code |
| K-2 | Allowed `service_name` list | only `Diten.SupplyChain` · add more | **only `Diten.SupplyChain`**; closes the Auth half of S-5; MOD-0140's accepted list must match | Auth owner + MOD-0140 owner | DL-1 code |
| K-3 | Client code of SupplyChain's second identity | `svc-supplychain-supplier-eligibility` · other | `svc-supplychain-supplier-eligibility` (one identity per (service, audience), FU03 §4); same code in every environment | Auth owner + MVP-6 owner | DL-1 code (test data) / DL-2 |
| K-4 | Order with MOD-0033-FU03 (same policy file) | (a) after FU03 DL-1 on main · (b) independent, FU04 builds the pair table · (c) parallel | **(a)**; (b) only by explicit owner choice if FU03 stays blocked; never (c) | Auth owner | DL-1 code |
| K-5 | Treasury in the list | out of scope now, follow-up · include now | **out of scope**: no Treasury service or service name (`AGENTS.md:84`), MOD-0119 v1 uses no service token (`:1416`) | Auth owner + MOD-0119 owner | — (closes scope) |
| K-6 | Who approves FU04 for MOD-0033 | Auth owner (as FU03 D-2) · another MOD-0033 owner | Auth owner, as for FU03 | product owner | approval row |
| K-7 | Registry row `MOD-0033-FU04` | separate change on main | before the approval row | CT · Auth (prepares) + owner (merge) | approval row |
| K-8 | Target date (front matter `2026-12-10` is a proposal) | confirm · other | confirm or replace **before** the review, so the reviewed hash does not change afterwards | Auth owner | CT-APR-02 review |
| K-9 | When DL-2 runs | after MOD-0140 DL-7 receiver and SupplyChain client exist in the pilot · right after DL-1 | after receiver and client | Auth owner + MOD-0140 owner + MVP-6 owner | DL-2 |
| K-10 | Pilot environment, tenant and grant model | named by the owner; per-tenant list (FU02 F.1) · entitlement-driven | one tenant in Local Development first; per-tenant list | owner + environment owner | DL-2 |
| K-11 | Decision record for the relayed scope word «Evet, açılsın» (2026-12-03) | written under `docs/records/decisions/2026-12/` | write it before the review | CT · Auth | CT-APR-02 review |
