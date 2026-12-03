---
id: MOD-0033-FU03
name: Service Identity Reference Read Audience
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: GlobalEntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-11-30
target: 2026-12-03
form_field_count: 0
parent_module: MOD-0033
consumers: MOD-0290-FU08 / Diten.ManufacturingService / Diten.SupplyChainService / GOAL / MOD-0140
---

# MOD-0033-FU03 — Service Identity Reference Read Audience

> **Ready for dev, not yet a code permission.** `status: ready-for-dev`. The owner approved the content of rev 2
> (`db23d32b`) on 2026-11-30 and closed D-1, D-2, D-3 and D-9 (`docs/records/decisions/2026-11/mod-0033-fu03-decisions-02.md`).
> Rev 3 changes only this note, the front matter, the Open Decisions rows and the checklist. Code needs: the owner's own
> word «onayla» on this revision, an independent review (CT-APR-02) of its hash, a CT-APR-01 approval row on main and the
> registry row (D-8).
> Nothing here authorizes a credential, secret, tenant grant, configuration, data change, service start, push or PR.
>
> **Authority.** `AGENTS.md` §1 (authority order) and §7 (approved pack before code; DCP-002), then the owner decision
> record `docs/records/decisions/2026-11/mod-0033-fu03-decisions-01.md`: decision 1 accepts option A (a new shared
> audience that names its target for MDM reference-data reads; allowed clients Manufacturing, SupplyChain, GOAL;
> MOD-0140 DL-7 evaluated under the same decision; `TRUSTED_REFERENCE_DATA_CONSUMER` is not reused); decision 2 orders
> this pack written by a pack-author sub-agent and read blind by a separate reviewer. Names (audience, client codes,
> service names) follow MOD-0290-FU08 by agreement between the Auth and MDM towers (CT note, 2026-11-30); FU08 is not an
> authority over this pack, and the names hold only once both owners approve them (D-1, D-3).
>
> **DCP-002 proof.** `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0033-FU03 --name "Service
> Identity Reference Read Audience" --parent MOD-0033` returned `OK  MOD-0033-FU03: proven against Blueprint/registry.`
> (recorded in the decision record; re-run by the pack author on 2026-11-30, exit 0). Discovery
> (`--discover "service identity token audience MDM reference read client"`, exit 3) is
> `docs/records/audits/2026-11/mod-0033-fu03/DISCOVERY.txt`, `rapor-sha256 fb7ec49e19ee39290da3325941eb7ae75e250e1ccabb092017e97015b38fa0c7`.
> Findings and their recorded decisions: registry and pack finding MOD-0033-FU02 = parent and prerequisite (FU03
> continues it); pack MDM-041 = target domain (the reference data being read), producer-consumer; gateway `mdm` → 5059 =
> target service, producer-consumer; seven task findings (MVP-6 queue Q255/Q257/R-04/Q327/Q477/Q482, MDM-FU06-DL1) =
> word matches, unrelated to a service-identity audience. None is duplicate work. MOD-0290-FU08 was written after that
> discovery and is the receiving side of this pack, not a duplicate. The registry has no `MOD-0033-FU03` row yet
> (`grep -n "MOD-0033-FU03" execution/registries/module-id-registry.md` → 0 lines): D-8.
>
> **Receiver pack (status, measured).** MOD-0290-FU08 "Product Master Service Consumer Access" (MDM tower) exists only
> at commit `8954c1b6c` on the unmerged branch `chore/ct/mdm-ct-02` (`git branch -a --contains 8954c1b6c` → that branch
> only; not an ancestor of `origin/main`); path
> `execution/domains/master-data-management/module-packs/MOD-0290-FU08-product-master-service-consumer-access.md`, read
> with `git show 8954c1b6c:<path>`. It has no row in `execution/approvals/approvals.tsv` (0 matches), whatever its
> front-matter status says. It is a proposal, not a binding input. Its §7 D-1 (audience and allowed pairs in the Auth
> policy) is what DL-1 would deliver; its D-2 (three client declarations) and the pilot part of its D-3 (tenant grants)
> are what DL-2 would enable. If FU08 changes before both packs are approved, the names here are re-aligned through
> D-1 and D-3. This pack does not change FU08.
>
> **Golden Reference decision.** Neither Slim nor Compact. Backend-only security policy work; no page, DataTable, form or
> route. `shell: none`, `golden_reference: none`, `form_field_count: 0` follow the parent FU02. No `data_mode` (no list).
>
> **Measurement base.** Worktree HEAD `576552baa` (branch `chore/ct/auth-ct-01`). `origin/main` `2cea20b67` is 349
> commits ahead (`git rev-list --left-right --count HEAD...origin/main` → `100 349`). For the files cited here,
> `git diff HEAD origin/main` differs only in MDM `Program.cs` (two lines after line 454), the MOD-0140 pack (lines from
> 30 on) and ProcurementService (central audit added on main); references into those are pinned to a commit. Every other
> `file:line` was read at HEAD with numbered reads or `grep -n` and is the same text on main. Nothing was built or run.

## 1. Module Summary

FU02 gave AuthService a short-lived, RS256, one-tenant, one-audience service token, but its closed policy issues it to
exactly one service, `Diten.MDM` (`ServiceIdentityTokenAudiencePolicy.cs:15-17`), and every receiver of those tokens is
Platform. FU03 adds the first audience whose receiver is MDM, `TRUSTED_MDM_REFERENCE_CONSUMER` (FU08 K-2), and a closed
list of clients allowed to ask for it (FU08 K-3):

| Client code | `service_name` | `AllowedAudience` |
|---|---|---|
| `svc-manufacturing` | `Diten.Manufacturing` | `TRUSTED_MDM_REFERENCE_CONSUMER` |
| `svc-supplychain` | `Diten.SupplyChain` | `TRUSTED_MDM_REFERENCE_CONSUMER` |
| `svc-goal` | `Diten.GOAL` | `TRUSTED_MDM_REFERENCE_CONSUMER` |

Today's `Diten.MDM` pairs stay unchanged. A fourth client for MOD-0140 DL-7 (`svc-procurement` → `Diten.Procurement`) is
**not** added; it is open decision D-5.

Why: Manufacturing and SupplyChain validate legal entities by forwarding the **user's** token to MDM, so every user of
those modules needs the cross-domain key `mdm.legal-entities.read` (BL-652; for SupplyChain the validator states it,
`MdmLegalEntityScopeValidator.cs:12-15`). Other services forward the user's token to the same lookup-validation
endpoint and are **out of scope** here (Follow-up Items): SafetyStock, CRM, Planning and Platform.
BL-652 Option 2 (`docs/records/decisions/2026-10/mvp6-bl652-option2-owner-decision-2026-10-21.md`) is the standing
model: the calling service reads on its own authority. FU03 is the Auth half of it; FU08 is the MDM half.

Two slices: **DL-1** Auth pair policy (core; one runtime file; delivers FU08 D-1). **DL-2** pilot enablement: an
owner-run operational step with no repository change (delivers FU08 D-2 and the pilot part of D-3).

## 2. Ownership and Boundaries

- **MOD-0033 (Auth)** owns the audience literal, the closed `(service_name, audience)` pair policy, the client identity
  and tenant-grant model and issuance (FU02 §2). Who approves for MOD-0033 is open: FU02 is `review` and has no approval
  row (D-2).
- **MDM (MOD-0290-FU08)** owns the receiver: the `MdmTrustedReferenceConsumer` scheme, the internal surface
  `/api/internal/v1/...`, the per-endpoint allow list of `(service_name, sub)` pairs, the tenant and legal-entity checks
  and every answer (FU08 K-1, K-4…K-8). This pack touches no MDM file.
- **Clients** own their token provider, cache, direct call to MDM and error mapping (FU08 D-5). Out of this pack.
- **Platform** is not changed. Its four service audiences and its single `RequiredServiceName = "Diten.MDM"`
  (`TrustedServiceTokenValidationExtensions.cs:16-23`, `:29-30`) stay as they are.
- **Why `TRUSTED_REFERENCE_DATA_CONSUMER` is not reused (measured).** Auth binds it to `Diten.MDM` only
  (`ServiceIdentityTokenAudiencePolicy.cs:5-8`, `:15-17`). Platform validates it as the audience of MDM **calling
  Platform** (`TrustedServiceTokenValidationExtensions.cs:105-127`; `VerifiedReferenceDataServiceTenantContext.cs:44-52`
  requires service name `Diten.MDM` and that audience), and MDM's own client requests it
  (`AuthWorkflowVerifiedMarketServiceIdentityProvider.cs:13`, `:117`). Reused for Manufacturing → MDM, one audience would
  name two receivers; a token minted for one could be presented to the other and the receiver's audience check would no
  longer guard the target. A receiver-named audience keeps "one audience = one receiver".
- **MOD-0140 DL-7 under the same decision (evaluation).** DL-7 has two separate parts
  (`execution/domains/procurement/module-packs/MOD-0140-supplier-onboarding.md:347@576552baa` (S-2, MDM legal-entity
  check), `:348@576552baa` (Auth BL-652 Option 2 and Procurement → MDM identity), `:372@576552baa` (service token)):
  - **(i) Procurement → MDM** legal-entity check with Procurement's own identity (S-2 "then (b)"). Same receiver and same
    read, so it fits this audience. It needs three things this pack cannot decide alone: the MOD-0140 owner's yes, an
    FU08 allow-list row for the legal-entity group (MDM owner), and the pair here. Open: D-5.
  - **(ii) SupplyChain / Treasury → Procurement** eligibility reads with a service token (S-5; proposed audience
    `TRUSTED_SUPPLIER_ELIGIBILITY_CONSUMER`, `MOD-0140-supplier-onboarding.md:714@576552baa`). The receiver is
    Procurement, not MDM: by "one audience = one receiver" it is **not** this audience. Separate follow-up.
  - MOD-0119 (`execution/domains/finance-treasury/module-packs/MOD-0119-accounts-payable.md:1415-1416`) and MOD-0289
    (`execution/domains/master-data-management/module-packs/MOD-0289-bank-master-bank-account-registry.md:67`, `:1388`,
    `:1478`) defer their own service-token use to "after MOD-0140 DL-7 / 1.5.0"; that is part (ii). MOD-0119:1415 also
    records that part (i) removes the reason AP roles carry `mdm.legal-entities.read`. FU03 changes none of these packs.

## 3. Owned Objects

- **Audience literal** `TRUSTED_MDM_REFERENCE_CONSUMER` (FU08 K-2; owner confirmation D-1).
- **Closed pair policy**: the exact set of allowed `(service_name, audience)` pairs, replacing "`Diten.MDM` × any
  allowed audience".
- No new entity, collection, index, endpoint, permission key, command or configuration model.
- Operational data, **not code** (DL-2): one `ServiceClientIdentity` per client for this audience, one
  `ServiceClientTenantGrant` per tenant it serves, credentials per environment.

**Naming, measured against the existing audiences.** Auth knows three literals (`ServiceIdentityTokenAudiencePolicy.cs:6-8`)
and Platform validates four (`TrustedServiceTokenValidationExtensions.cs:17`, `:21`, `:23`, `:30`): `TRUSTED_AUDIT_SOURCE_INGEST`,
`TRUSTED_WORKFLOW_CONSUMER`, `TRUSTED_REFERENCE_DATA_CONSUMER`, `TRUSTED_DOCUMENT_REPOSITORY_CONSUMER`. Three of four
follow `TRUSTED_<capability>_CONSUMER`; none names its receiver, because until now every receiver was Platform. With a
second receiver the target must be in the name. `TRUSTED_MDM_REFERENCE_CONSUMER` keeps the family form (one grep finds
every service audience), and its `MDM` names the receiver. It is broader than the decision record's example
`MDM_REFERENCE_READ` on purpose (FU08 K-2): an identity holds one audience (Entity Fields), Manufacturing reads both
products and legal entities, and per-endpoint limits live in FU08's allow list. Read-only is FU08's promise: its four
internal endpoints are reads. The literal is an exact identifier the request validator accepts (≤ 128 characters, no
comma, no control character; `IssueServiceIdentityTokenValidator.cs:13-14`).

## 4. Entity Fields

Unchanged. `ServiceClientIdentity : GlobalEntityBase` holds **one** `AllowedAudience` (`ServiceClientIdentity.cs:3-7`;
FU02 Section D: "identity AllowedAudience remains singular"). This pack keeps that model and adds no multi-audience
client. **A service that reaches several targets gets one client identity per (service, audience), each with its own
client code, credential and tenant grants.** Example: if SupplyChain later also needs Procurement's audience (MOD-0140
DL-7 part (ii)), that is a second identity, not a second audience on `svc-supplychain`.

`ServiceClientTenantGrant : EntityBase` holds `ServiceClientIdentityId`, `Audience`, `IsEnabled` and the tenant
(`ServiceClientTenantGrant.cs:3-7`).

**Explicit audience for new clients.** An identity with an empty `AllowedAudience` resolves to
`TRUSTED_AUDIT_SOURCE_INGEST` (legacy default for the first MDM client, `ServiceIdentityTokenAudiencePolicy.cs:19-25`).
New clients therefore carry `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER` explicitly. Two guards make a missing
value harmless, and AC-5 proves both: the registry refuses a declaration without `AllowedAudience`
(`ServiceClientRegistryValidator.cs:36`); and a persisted new-client identity with an empty value resolves to the audit
audience, which (a) differs from the requested `TRUSTED_MDM_REFERENCE_CONSUMER`, so 403
(`IssueServiceIdentityTokenHandler.cs:77-82`), and (b) is outside the pair table for that service, so a request for the
audit audience is 403 too. No migration, no backfill.

## 5. Repo Scope

### DL-1 — Auth pair policy (core)

Runtime, one file:

- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs`

Tests (existing files extended, one new file):

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs` (new)
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenHandlerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenIssueTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenSecurityContractTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenMongoTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/ServiceIdentityTokens/ServiceClientOperationalProvisioningRunnerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceClientRegistryReconcilerTests.cs`
- `services/Diten.AuthService/tests/Diten.AuthService.ServiceClientRegistry.Tests/ServiceIdentityTokenAuditMongoTests.cs`

The callers of the policy change behavior through it and are **not** edited: the request validator
(`IssueServiceIdentityTokenValidator.cs:13-14`), the handler (`IssueServiceIdentityTokenHandler.cs:71-82`), the issuer
(`ServiceIdentityTokenIssuer.cs:24-28`), the registry validator and reconciler (`ServiceClientRegistryValidator.cs:41-44`,
`ServiceClientRegistryReconciler.cs:127-129`) and the operational service (`ServiceClientOperationalProvisioningService.cs:184`,
`:235-236`). If a test shows one of them must change, the slice stops and the scope is re-approved.

### DL-2 — Pilot enablement (owner-run, no repository change)

No repository file. Per-environment configuration outside git: three `ServiceClientRegistry:Clients[]` entries (hash
and version only) with the pilot tenant, done by the owner or environment owner. The CT prepares the entry text without
hashes and runs the read-only checks of AC-13…AC-15.

## 6. Protected Paths

Everything not listed in DL-1. Named because they are close: all of MDM (FU08 owns it), Platform (including
`TrustedServiceTokenValidationExtensions.cs`), Gateway and `gateway/Diten.ApiGateway/ocelot.json` (integration-agent
only), frontend, ManufacturingService, SupplyChainService, ProcurementService and any GOAL code, every
`appsettings*.json` and `appsettings.Development.local.json`, secret stores, `scripts/dev/setup-service-trust.sh` and
`services/Diten.AuthService/tools/**` (dev trust bootstrap and credential generator), the registry reconciler and
operational provisioning code, issuance handler, parser, controller and issuer, the human token `TokenService` and
`JwtSettings.Secret`, `.antigravity/**`, `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`,
`docs/records/**`, the parent packs (MOD-0033, MOD-0033-FU02), MOD-0290-FU08 and the MOD-0140, MOD-0119 and MOD-0289
packs. No direct Mongo write, no startup auto-provisioning beyond FU02 Section F as it is.

## 7. Dependencies

- **MOD-0033-FU02**: issuer, identity/grant model, Section F declared registry and Section E rotation, used unchanged.
  FU02 is `review` with no approval row (D-2).
- **MOD-0290-FU08 (MDM)**: the receiver. FU08 DL-1 can be built before this pack (its switch is off by default); FU08
  DL-2 needs this pack's DL-1 and DL-2 deployed in the pilot environment (FU08 §7 D-1…D-3, §23). Its allow list pins
  `sub` to `ServiceClientIdentityIds.FromClientCode(clientCode)`, so the client codes above are a cross-service
  contract (D-3).
- **Order inside Auth**: DL-1 code must be deployed before any DL-2 declaration. The registry validator stops Auth's
  startup for a declared pair the policy does not know (`ServiceClientRegistryValidator.cs:41-44`).
- **MOD-0140 owner and MDM owner** for D-5; **GOAL owner** for D-4. GOAL is not in this repository and has no row in
  `AGENTS.md` §3; nothing about it was measured.
- **Operational onboarding** (owner-only): credential pair per client per environment (FU02 F.2 generator), raw secret
  installed only in the client's secret store, MDM public-key configuration (FU08 D-4).
- **Audit**: the Auth ledger already holds the issuance exception (`tests/architecture/audit-ledger/Diten.AuthService.md:26`);
  no new trace is needed (Audited Events). Not a blocker.

## 8. Runtime Constraints

Token contract, unchanged from FU02: `POST /api/internal/v1/auth/service-tokens/issue`; headers `X-Service-Client-Id`,
`X-Service-Client-Secret`; body only `tenantId` and `audience`; RS256 with `kid`; exactly the claims `iss`, `aud`, `sub`
(the identity id), `actor_type=service`, `service_name`, **one** `tenant_id`, `jti`, `iat`, `nbf`, `exp`
(`ServiceIdentityTokenIssuer.cs:45-55`); TTL 300 s; no refresh; **one tenant and one audience per token**.

DL-1 policy:

- The allowed pairs are a closed, ordinal, exact table: the three existing `Diten.MDM` pairs unchanged, plus
  `TRUSTED_MDM_REFERENCE_CONSUMER` × {`Diten.Manufacturing`, `Diten.SupplyChain`, `Diten.GOAL`}. The `Diten.GOAL` pair is
  inert until a `svc-goal` identity and grant exist; its declaration waits for D-4.
- `Diten.MDM` cannot obtain `TRUSTED_MDM_REFERENCE_CONSUMER` (a receiver needs no token for itself). A new client cannot
  obtain any of the three existing audiences, including `TRUSTED_AUDIT_SOURCE_INGEST`, even when a wrong-purpose grant
  row exists.
- No wildcard, prefix match, case folding or configuration-driven extension of the table. Adding a client (D-5) is a
  code change with its own approval.

Security:

- Raw secrets and tokens are never stored, logged, put in an audit row, an error message, a test artefact or a report.
  Auth stores credential hashes only. Audit and logs carry client code, tenant, audience, UTC day and result.
- Credentials, secrets and tenant-grant provisioning stay **owner-only operational steps**: FU02 F.1 declaration (hash
  only, created if absent, never modified), F.2 generator, Section E rotation. This pack adds no code that creates,
  rotates, revokes or grants, and does not extend the dev bootstrap (it declares only `Diten.MDM` /
  `TRUSTED_WORKFLOW_CONSUMER`, `DevTrustBootstrapCommand.cs:27-28`).

Tenant isolation: one `tenant_id` per token, set from the request only after the persisted
`(tenant, identity, audience)` grant is found (`IssueServiceIdentityTokenHandler.cs:84-91`); a client serves only the
tenants listed in its declaration. At MDM the token's tenant is authoritative and a foreign or inactive legal entity
answers 404 (FU08 K-5, AC-3).

## 9. Layout & Shell Contract

Backend-only. `shell: none`; no `.cshtml` is created, so no Razor `Layout` line is written. No navigation, page or
browser surface.

## 10. Backend File Convention

DL-1 edits one static policy class in `Application/Features/ServiceIdentityTokens/`; no command, query, handler,
validator, model or DI registration is added, and Golden Reference CQRS folders do not apply (FU02 §10: five-layer
boundaries unchanged). The policy stays the single place where pairs are decided; its callers (Repo Scope) keep
calling it.

## 11. Frontend File Contract

None. No view, JS, l10n resource or route.

## 12. Validation Rules

| Field / fact | Rule | Where | Answer |
|---|---|---|---|
| `audience` (body) | exact member of the closed audience list, ≤ 128, no comma or control character | request validator | 400 |
| `tenantId` (body) | non-empty GUID | request validator | 400 |
| client id / secret headers | exact, present once | parser, verifier | 400 / 401 |
| `(service_name, audience)` | in the closed pair table | handler, issuer, registry, operational | 403 (handler); startup stop (registry); contract error (operational) |
| identity `AllowedAudience` | equals the requested audience; empty resolves to the audit audience | handler | 403 |
| identity `AllowedAudience` | resolvable from the closed list | handler | 409 |
| tenant grant | enabled `(tenant, identity, audience)` row | grant repository | 403 |
| registry declaration | all fields present; `ServiceName` + `AllowedAudience` in the pair table | registry validator | startup stops, entry index and field named, no value |

## 13. Failure Path to Verify

| Case | Expected |
|---|---|
| Malformed body, duplicate or unknown field, unknown audience literal (`MDM_REFERENCE_READ`, lower-case variant) | 400, no repository read |
| Unknown client; wrong, expired or revoked credential | 401, same body as today; unknown client audited under the fixed unknown-client code (`IssueServiceIdentityTokenHandler.cs:46-63`) |
| `Diten.Manufacturing` asks any existing audience; `Diten.MDM` asks `TRUSTED_MDM_REFERENCE_CONSUMER`; identity audience ≠ requested | 403 audience not permitted (`:77-82`), even with a wrong-purpose grant |
| New-client identity with empty `AllowedAudience` asks `TRUSTED_MDM_REFERENCE_CONSUMER` | 403: the empty value resolves to the audit audience, not to the new one |
| MDM-reference client (`svc-manufacturing`) asks `TRUSTED_AUDIT_SOURCE_INGEST`, with or without an empty `AllowedAudience` | 403: pair not in the table |
| Cross-tenant: grant for tenant A, request for tenant B | 403 tenant grant missing (`:84-89`); no token; denial audited |
| Persisted identity audience outside the list; credential state inconsistent | 409 (`:65-75`) |
| Audit write fails after signing | 503, token not handed out (`:94-98`) |
| Persistence or issuer unavailable; budget over two seconds | 503 / 504 (unchanged) |
| Declaration with a missing `AllowedAudience`, a duplicate client code or a pair outside the table | Auth startup stops; message names entry index and field only |
| Declaration deployed before DL-1 code | Auth startup stops (Dependencies "Order inside Auth") |
| Concurrent credential rotation | unchanged FU02 Section E CAS: one winner |

## 14. Authorization Convention

- The issuance endpoint takes no user JWT. Client authentication proves the service; the persisted tenant/audience grant
  authorizes issuance; the pair table bounds which service may ever ask which audience.
- The token carries no permission, role, email or user claim and grants only `TRUSTED_MDM_REFERENCE_CONSUMER` for one
  tenant. No new permission key; `Modules.*` / `Platform.*` formats do not apply.
- What the token may do at MDM is decided by FU08 alone (allow list by endpoint group and `(service_name, sub)`; no
  permission claim read; FU08 K-4, K-7).

## 15. Gateway / API Routing Decision

No Gateway change. The issuance endpoint stays internal and outside Ocelot (FU02 §15). Clients call MDM's internal
surface directly on the service network, MDM (5059) in development (FU08 K-8, §16); the Gateway validates only the human
HS256 token (`GatewayJwtAuthenticationHandler.cs:33-50`) and no route opens `/api/internal/*` (FU08 G-22). No
integration-agent task.

## 16. Acceptance Criteria

AC state is tracked in the acceptance record (`scripts/acceptance_record.py`); here each item is only "defined". Every
sabotage breaks **production code**, never a test double, and is shown in the delivery record as "break, red, restore,
green". The first twelve criteria belong to DL-1, the last three to DL-2 (slice map in Test Expectations).

- [ ] AC-1 (zorunlu) — Pair table: the policy returns true for exactly the three existing `Diten.MDM` pairs and `TRUSTED_MDM_REFERENCE_CONSUMER` × `Diten.Manufacturing`, `Diten.SupplyChain`, `Diten.GOAL`, and false for every other combination of the known service names (including `Diten.Procurement`) and the four audiences, including `Diten.MDM` × `TRUSTED_MDM_REFERENCE_CONSUMER`, each new client × each existing audience, case and whitespace variants. Sabotage: policy back to "MDM only" or to "any service × any allowed audience" turns the matrix test red.
- [ ] AC-2 (zorunlu) — Issue: a registered `svc-manufacturing` identity (`Diten.Manufacturing`, `AllowedAudience = TRUSTED_MDM_REFERENCE_CONSUMER`) with an active credential and an enabled grant for tenant A gets 200 and one RS256 token with `aud = TRUSTED_MDM_REFERENCE_CONSUMER`, `service_name = Diten.Manufacturing`, `tenant_id = A`, `sub = ServiceClientIdentityIds.FromClientCode("svc-manufacturing")`, `exp − nbf = 300` and exactly the ten claims; the same holds for `svc-supplychain` and `svc-goal`. Sabotage: dropping a client from the table turns its case red.
- [ ] AC-3 (zorunlu) — Cross-tenant: with a grant for tenant A only, a request for tenant B returns 403 with no token and a denial audit row with result tenant-grant-missing; the real-Mongo grant test shows A/B isolation for `TRUSTED_MDM_REFERENCE_CONSUMER`. Sabotage: the grant lookup ignoring the tenant turns it red.
- [ ] AC-4 (zorunlu) — Wrong audience: a new-client identity asking any existing audience, `Diten.MDM` asking `TRUSTED_MDM_REFERENCE_CONSUMER`, and an identity whose `AllowedAudience` differs from the request each return 403 audience-not-permitted, also when a matching wrong-purpose grant row exists. Sabotage: removing the identity-audience equality check in the handler turns a case red.
- [ ] AC-5 (zorunlu) — Missing audience value: a persisted `Diten.Manufacturing` identity with empty `AllowedAudience` and an enabled `TRUSTED_MDM_REFERENCE_CONSUMER` grant gets 403 for `TRUSTED_MDM_REFERENCE_CONSUMER`; the same identity and `svc-manufacturing` with an explicit audience each get 403 for `TRUSTED_AUDIT_SOURCE_INGEST` even with an audit grant; a registry declaration without `AllowedAudience` stops startup. Sabotage: making the empty-value fallback resolve to the requested audience, or adding `Diten.Manufacturing` × `TRUSTED_AUDIT_SOURCE_INGEST` to the table, turns it red.
- [ ] AC-6 (zorunlu) — Unknown audience: `MDM_REFERENCE_READ`, a lower-case variant and any literal outside the closed list are refused by `IssueServiceIdentityTokenValidator` (the MediatR validation step; the handler does not call it), and `TRUSTED_MDM_REFERENCE_CONSUMER` is accepted by it. Sabotage: removing `.Must(ServiceIdentityTokenAudiencePolicy.IsAllowedAudience)` (`IssueServiceIdentityTokenValidator.cs:14`) turns the validator theory red.
- [ ] AC-7 (zorunlu) — Unknown client, wrong secret, expired previous credential and revoked identity for a new client each return 401 with today's body; the unknown client is audited under the fixed unknown-client code, never under the caller's text. Sabotage: `DeniedAsync` recording `request.ClientCode` instead of `UnknownClientCode` (`IssueServiceIdentityTokenHandler.cs:146-148`) turns the existing `Fifty_invented_client_codes_in_a_day_leave_one_row_and_none_of_the_codes` red.
- [ ] AC-8 (zorunlu) — Registry: declarations (`svc-supplychain`, `Diten.SupplyChain`, `TRUSTED_MDM_REFERENCE_CONSUMER`) validate and reconcile to an identity whose id is `FromClientCode("svc-supplychain")`; (`Diten.SupplyChain`, `TRUSTED_WORKFLOW_CONSUMER`) and (`Diten.MDM`, `TRUSTED_MDM_REFERENCE_CONSUMER`) stop startup with a message naming the entry index and field and containing no value. Sabotage: the registry validator skipping the pair check turns it red.
- [ ] AC-9 (zorunlu) — Operational contract: the read and rotate operations accept a new pair and refuse a pair outside the table with the existing contract error; no operation is added. Sabotage: skipping the operational pair check turns it red.
- [ ] AC-10 (zorunlu) — Issuer defense in depth: `ServiceIdentityTokenIssuer.Issue` refuses a pair outside the table even when called directly, and the handler maps that refusal to 503 as today. Sabotage: removing the issuer's pair check turns it red.
- [ ] AC-11 (zorunlu) — Regression and no leak: the three `Diten.MDM` pairs issue the same claims as before and an MDM identity with empty `AllowedAudience` still resolves to `TRUSTED_AUDIT_SOURCE_INGEST`; captured logs, audit rows and error texts of the issue, denial and registry tests contain neither the raw client secret nor the issued token; the full AuthService suites and the Auth API Release build pass; Platform's validator tests pass unmodified. Sabotage (the handler has no logger, so the leak path is the audit row): passing `request.ClientSecret` as the client-code argument of `ServiceIdentityTokenAudit.Metadata` in `DeniedAsync` (`IssueServiceIdentityTokenHandler.cs:156`) turns the new `Denied_audit_row_carries_no_secret` red; the same change in `TryRecordIssuedAsync` (`:128`) turns the existing `Issued_tokens_leave_one_row_per_client_tenant_audience_and_day_with_nothing_secret` red (`ServiceIdentityTokenAuditMongoTests.cs:29`, `:56`).
- [ ] AC-12 (zorunlu) — DL-1 diff: `git diff --name-only` of the DL-1 branch lists only DL-1 Repo Scope paths; no appsettings, `ocelot.json`, MDM, Platform, client or tool file. Negative check: any path outside the list fails the slice.
- [ ] AC-13 (zorunlu) — Pilot enablement: in the pilot environment, after DL-1 is deployed, Auth starts with the three declarations; the startup notices show `svc-manufacturing` and `svc-supplychain` identities created and their pilot-tenant grants created, by client code only (no hash, no secret); `svc-goal` is declared only if D-4 has closed. Negative check: no hash, secret or token text appears in the startup output.
- [ ] AC-14 (zorunlu) — Pilot issuance: a real token request by `svc-manufacturing` for the pilot tenant and `TRUSTED_MDM_REFERENCE_CONSUMER` gets 200; the same client for a non-granted tenant and for `TRUSTED_AUDIT_SOURCE_INGEST` gets 403; each attempt has its issued or denied audit row (the two 403 cases are the negative checks).
- [ ] AC-15 (isteğe bağlı) — Cross-service (E5): the real Auth-issued token of AC-14 is accepted by FU08's receiver on an allowed endpoint for the pilot tenant; measured and recorded under FU08 AC-17, which this pack does not duplicate; FU08's negative cases (wrong audience, other service) are its own.

## 17. Test Expectations

| AC | Test (file) | Kind | Sabotage (production code) |
|---|---|---|---|
| AC-1 | `ServiceIdentityTokenAudiencePolicyTests` (new): full matrix of known service names × four audiences + variants | unit | table widened to "any service" or narrowed to "MDM only" |
| AC-2 | `ServiceIdentityTokenIssueTests`, `ServiceIdentityTokenSecurityContractTests`: claims, RS256, `kid`, TTL, `sub` per new client | unit / security contract | client removed from table |
| AC-3 | `ServiceIdentityTokenMongoTests`: grants A/B for the new audience; `ServiceIdentityTokenHandlerTests` denial audit | real Mongo / unit | tenant predicate removed from grant lookup |
| AC-4 | `ServiceIdentityTokenHandlerTests` (extends the existing `Other.Service` theory) | unit | identity-audience equality removed |
| AC-5 | `ServiceIdentityTokenHandlerTests`, `ServiceClientRegistryValidationTests` | unit | empty fallback resolves to the requested audience; audit pair added for a new client |
| AC-6 | `ServiceIdentityTokenSecurityContractTests` (the validator theories `Validator_accepts_only_each_exact_bounded_audience`, `Validator_rejects_case_trim_and_multi_audience_drift`, `:77-107`), new-audience rows | unit | audience `.Must` removed from validator `:14` |
| AC-7 | `ServiceIdentityTokenHandlerTests` (new-client 401 rows; existing `Fifty_invented_client_codes_in_a_day_leave_one_row_and_none_of_the_codes`) | unit | `DeniedAsync` records the caller's code for an unknown client (`:146-148`) |
| AC-8 | `ServiceClientRegistryValidationTests`, `ServiceClientRegistryReconcilerTests` | unit | registry pair check skipped |
| AC-9 | `ServiceClientOperationalProvisioningRunnerTests` | unit | operational pair check skipped |
| AC-10 | `ServiceIdentityTokenIssueTests` | unit | issuer pair check removed |
| AC-11 | existing FU02 suites; new `Denied_audit_row_carries_no_secret` in `ServiceIdentityTokenHandlerTests`; existing `ServiceIdentityTokenAuditMongoTests` (`:29`, `:56`) with a new-audience case; full AuthService suites + Release build; Platform `TrustedServiceTokenValidationTests` run, not edited | regression / unit / real Mongo | secret passed into `ServiceIdentityTokenAudit.Metadata` at handler `:156` (and `:128`) |
| AC-12 | `git diff --name-only` in the delivery record | process | none (process proof) |
| AC-13, AC-14 | pilot startup notices and audit rows, read-only, by the CT after the owner's declaration | live tour | none (operational) |
| AC-15 | FU08 AC-17 record | live tour (E5) | none (FU08's) |

Slice map: AC-1…AC-12 are DL-1, AC-13…AC-15 are DL-2.

Real-Mongo tests use the test-owned dynamic `127.0.0.1` replica and a fixed test database, never the application
database on 27017 (FU02 E.5). Counts are real run numbers compared with a baseline; known pre-existing reds are named.
A test that never turns red under its sabotage is not a guard.

## 18. Ready-for-dev Checklist

- [x] Golden Reference decision written (`none`, header note); front matter complete; `target` 2026-12-03 (D-9, decisions 02).
- [x] Layout & Shell Contract: no `.cshtml`, no `Layout` line.
- [x] Validation Rules, Failure Path to Verify (duplicate, missing, unauthorized, cross-tenant, concurrency), Authorization Convention and Gateway decision written.
- [x] Audited Events written; no new write command.
- [x] Acceptance Criteria identified, each mandatory code item with a production-code sabotage or a process proof.
- [x] Names aligned with MOD-0290-FU08 K-2 and K-3.
- [x] D-1 owner confirms the audience literal; D-2 MOD-0033 approver named; D-3 client codes and service names confirmed (decisions 02; the MDM owner's FU08 approval is still separate).
- [ ] D-8 registry row `MOD-0033-FU03` on main before the approval row.
- [ ] Independent review (CT-APR-02) of this hash and CT-APR-01 approval row on main.
- [ ] DL-2 only: D-6 grant model for the pilot and D-7 pilot environment and tenant named; DL-1 deployed there.

## 19. Implementation Notes

**Measured today (HEAD `576552baa`).** Auth's closed list has three audiences (`ServiceIdentityTokenAudiencePolicy.cs:10-13`)
and every pair needs service `Diten.MDM` (`:15-17`). MDM validates only the human HS256 token
(`services/Diten.MdmService/src/Diten.MdmService.Api/Program.cs:392-415`) and has no receiver for Auth-issued service
tokens; FU08 adds it. Today's MDM reads that callers make with a forwarded user token: legal-entity lookup-validation
(`LegalEntitiesController.cs:48-49`) by Manufacturing (`MdmLegalEntityReferenceValidator.cs:45-46`) and SupplyChain
(`MdmLegalEntityScopeValidator.cs:43-46`); product-master validate (`ProductMasterController.cs:76`) by Manufacturing
(`HttpProductReferenceValidator.cs:15`). FU08 K-7 maps them to its internal endpoint groups.

**Service names vs. the services' own names.** The token family is `Diten.<Domain>` (`Diten.MDM`). The services name
themselves differently elsewhere: `Diten.ManufacturingService` (`BomVersionEvents.cs:16`), `Diten.SupplyChainService`
(central audit source, `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Api/Program.cs:189`) and
`Diten.ProcurementService` (central audit source on main,
`services/Diten.ProcurementService/src/Diten.ProcurementService.Api/Program.cs:39@2cea20b67`; absent at HEAD). FU08 K-3
keeps the token family; this pack follows it. `service_name` is a label Auth assigns from the identity, not something
the client sends.

**Observation outside scope.** Platform validates a fourth audience, `TRUSTED_DOCUMENT_REPOSITORY_CONSUMER`
(`TrustedServiceTokenValidationExtensions.cs:29-30`), that Auth's closed list does not contain, so Auth cannot issue it
today. It belongs to MOD-0262-FU01; reported to the owner, not changed here.

**Estimate (honest, per slice).** DL-1: about 10 hours (range 8–14): one policy file, a matrix test, new-client cases in
eight existing test files, sabotage evidence, full Auth suites and Release build. DL-2: about 4 hours (range 3–6) of
owner and CT time: credential pairs, declarations for the pilot, restart, read-only checks; most of it waits on the
owner. Not counted: FU08's MDM work, each client's adoption (FU08 D-5) and onboarding of further environments.

**Plan alignment.** No plan row was given and the plan workbook is not in the repository; neither the decision record,
MOD-0033-FU02 nor FU08 names a plan capability id. Not invented: `plan kimliği yok` / `plan satırı yok`.

**Code branch proposal.** `feature/pss/mod-0033-fu03-service-identity-reference-read-audience-dl1`. The `branch` field
is the pack text's branch.

**Not run.** No build, test, service or live call. Anything about GOAL is unmeasured.

## 20. Follow-up Items

1. Client adoption in each client's own work (FU08 D-5): Manufacturing, SupplyChain, GOAL.
2. MOD-0140 DL-7 part (i), if D-5 says yes: one pair here, one FU08 allow-list row, Procurement's own adoption.
3. Procurement as a receiver (MOD-0140 DL-7 part (ii), S-5): its own receiver-named audience in a separate FU.
4. Dev bootstrap for more than one declared client (today `Diten.MDM` only), separately approved.
5. Grants for every tenant instead of a per-tenant list (FU08 AK-2, F-7; FU02 F.4).
6. MOD-0033 parent reconciliation (FU02 §20 item 1) and the D-2 ownership answer.
7. Other services that forward the user's token to MDM lookup-validation, out of scope here and not in the client list:
   SafetyStock (`services/Diten.SafetyStockService/src/Diten.SafetyStockService.Infrastructure/MdmLegalEntityReferenceValidator.cs:21-28`),
   CRM (`services/Diten.CrmService/src/Diten.CrmService.Infrastructure/CyclePeriod/MdmCyclePeriodLegalEntityValidator.cs:129-133`),
   Planning (`services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/Mrp/MdmLegalEntityScopeReader.cs:70-77`)
   and Platform (`services/Diten.Platform/src/Diten.Platform.Infrastructure/Services/Mdm/MdmLegalEntityShortCodeReader.cs:52-57`,
   FU08 G-17). Each would need its own client, pair, FU08 allow-list row and owner decision.

## 21. Audited Events

**The service's audit infrastructure today:** `auth-kullanici-iletimi` is accepted (path `b`); `auth-gunlugu` and
`auth-rbac-gunlugu` are `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:10-14`). Issuance is a recorded
exception (`:26`, class İ5): every issued and refused token request is a security event in `authAuditLogs`, and an
issued token whose row cannot be written is not handed out.

| Command | Event | Object (type) | Path | Changed fields | Exception class + reason |
|---|---|---|---|---|---|
| `IssueServiceIdentityTokenCommand` (unchanged; new pairs only) | `ServiceIdentityTokenAudit.IssuedEvent` / `DeniedEvent` (existing) | issue request (ephemeral) | existing İ5 | client code, tenant, audience, UTC day, result | İ5 — no persistent business record changes; the new audience appears in the existing rows |

- DL-1 adds no write command and changes none. DL-2 creates identities and grants only through the existing FU02
  Section F registry, which writes its audit row before each creation; that behavior is unchanged.
- Never recorded: raw secret, token, credential hash.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | core slice — Auth closed pair table with TRUSTED_MDM_REFERENCE_CONSUMER for svc-manufacturing, svc-supplychain and svc-goal; issue, refusal, registry and operational behavior through the one policy file (delivers FU08 D-1) | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Protected Paths, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | pilot enablement, owner-run, no repository change (depends on DL-1 deployed): client declarations and pilot tenant grants, read-only verification (delivers FU08 D-2 and the pilot part of D-3) | Repo Scope, Dependencies, Runtime Constraints, Gateway / API Routing Decision, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |

DL-1 is the core slice and can merge alone: until a client identity and grant exist, the new pairs issue nothing, and
until FU08 is switched on no MDM endpoint accepts the token. DL-2 depends on DL-1 being deployed in the pilot
environment and on D-6 and D-7. Both slices need E4: security and tenant isolation, failure paths and audit. The
cross-service proof (AC-15, E5) is recorded by FU08.

## Open Decisions

| # | Topic | Options | Pack recommendation (not a decision) | Owner | Needed before |
|---|---|---|---|---|---|
| D-1 | Audience literal `TRUSTED_MDM_REFERENCE_CONSUMER` (FU08 K-2, FU08 AK-1 waits for the Auth owner) | confirm · other | **Auth side closed 2026-11-30 (decisions 02 #5):** confirmed; the name holds only when the MDM owner also approves FU08 | MOD-0018 owner (Auth owner) + MDM owner | DL-1 code |
| D-2 | MOD-0033 ownership: FU02 is `review` with no approval row | Auth owner approves FU03 for MOD-0033 · another MOD-0033 owner is named | **closed 2026-11-30 (decisions 02 #4):** the Auth owner approves FU03 for MOD-0033 | product owner | approval row |
| D-3 | Client codes and service names as a cross-service contract (FU08 pins `sub` from the client code) | `svc-manufacturing` / `Diten.Manufacturing`, `svc-supplychain` / `Diten.SupplyChain`, `svc-goal` / `Diten.GOAL` · other | **Auth side closed 2026-11-30 (decisions 02 #5):** confirmed, FU08 K-3 unchanged; the same code in every environment | Auth owner + MDM owner + each client owner | DL-1 code |
| D-4 | GOAL: is it a first-party service FU02 Section F may declare, where does it run, can it reach MDM (FU08 AK-3) | first-party, declared like the others · external, separate registration path · defer | keep the inert `Diten.GOAL` pair in DL-1; declare `svc-goal` only when this closes | GOAL owner / product owner | `svc-goal` declaration |
| D-5 | MOD-0140 DL-7 part (i): a fourth client `svc-procurement` → `Diten.Procurement` under the same audience | add (pair here + FU08 allow-list row + MOD-0140 adoption) · not now | add when MOD-0140 reaches DL-7, as one amendment here and in FU08; not added silently | MOD-0140 owner + MDM owner + Auth owner | MOD-0140 DL-7 |
| D-6 | Tenant grants for each client (FU08 AK-2, D-3) | per-tenant list in `ServiceClientRegistry:Clients[]` (FU02 F.1) · entitlement-driven (follow-up) | per-tenant list for the pilot | Auth owner (operational) | DL-2 |
| D-7 | Pilot environment and pilot tenant for DL-2 | named by the owner | one tenant in Local Development first | owner + environment owner | DL-2 |
| D-8 | Registry row `MOD-0033-FU03` | separate change on main | before the approval row | CT · Auth | approval row |
| D-9 | Target date | set with D-2 | **closed 2026-11-30 (decisions 02 #6):** 2026-12-03 | Auth owner | approval |
