# AUTH-FU03-DL1 — worker report (SOP §22)

Prompt PSS-AUTH-FU03-DL1-P v1.1, prompt-sha256 4bcbd427… (verified equal before start).

- **Agent Verdict:** DONE: all AC-1…AC-12 met. Local commit only, no push or PR.
- **Branch / HEAD:** `feature/pss/mod-0033-fu03-service-identity-reference-read-audience-dl1` · `a5284200dcef0ebf6ee044222b0640b2e90e378e` (parent = Expected HEAD 6fa866346).
- **Worktree:** clean after the commit. Every sabotage was restored byte-for-byte (sha checked).

## Changed files (AC-12: `git diff --name-only 6fa866346..HEAD`, 10 files, +1011 −8)
1. src/…/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicy.cs (the only production file)
2. tests/…Application.Tests/ServiceIdentityTokens/ServiceIdentityTokenAudiencePolicyTests.cs (new)
3. …/ServiceIdentityTokenHandlerTests.cs
4. …/ServiceIdentityTokenIssueTests.cs
5. …/ServiceIdentityTokenSecurityContractTests.cs
6. …/ServiceIdentityTokenMongoTests.cs
7. …/ServiceClientOperationalProvisioningRunnerTests.cs
8. tests/…ServiceClientRegistry.Tests/ServiceClientRegistryValidationTests.cs
9. …/ServiceClientRegistryReconcilerTests.cs
10. …/ServiceIdentityTokenAuditMongoTests.cs

All 10 are in the prompt's İzinli yollar list. No caller, appsettings, tools, MDM, Platform, gateway, docs or execution file was changed. `git diff --check` is clean.

## Policy change
- New public constants: `TrustedMdmReferenceConsumer` = TRUSTED_MDM_REFERENCE_CONSUMER, `ManufacturingServiceName`, `SupplyChainServiceName`, `GoalServiceName`.
- `IsAllowedAudience`: 4 literals, ordinal comparison.
- `IsAllowedPair`: closed table of 6 exact ordinal pairs: MDM×{AUDIT, WORKFLOW, REFERENCE_DATA} and {Manufacturing, SupplyChain, GOAL}×MDM_REFERENCE. No wildcard, no prefix, no configuration.
- `TryResolveIdentityAudience`: unchanged.

## Tests (baseline → final; failed 0 and notExecuted 0 everywhere)
| Run | Baseline | Final |
|---|---|---|
| DOĞRULA 1 App `~ServiceIdentityTokens` | 250 | 390 |
| DOĞRULA 2 ServiceClientRegistry.Tests | 160 | 172 |
| DOĞRULA 3 App full suite | 3082 | 3222 (= baseline + 140 new) |
| DOĞRULA 4 Platform `~TrustedServiceTokenValidation` (not edited) | – | 33/33 |
| DOĞRULA 5 Auth API Release build | – | 0 errors, 5 warnings, all in untouched files |

- No reds in the baseline. The known pipe/FIFO flaky test did not appear.
- AccountKindAcceptanceHost.Tests was not run, as the prompt says: it does not reference the policy class, does not exercise the service-token path, and runs in the CI macOS job.
- Real Mongo: DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod and DITEN_REQUIRE_OWNED_MONGO=1. The Mongo tests ran on the owned mongod (none skipped) and used their existing database names.

## Sabotages (break → red → restore → green; each restored file's sha checked)
| AC | Production change | Red tests (names) |
|---|---|---|
| AC-1a | table narrowed to "MDM only" | Pair_matrix_…(Manufacturing/SupplyChain/GOAL × MDM_REFERENCE), Pair_table_allows_exactly_the_six_pairs |
| AC-1b | `IsAllowedAudience(audience) \|\| …` (any service) | Pair_matrix_… (14 cases), Pair_outside_the_table_is_refused (18), Pair_table_allows_exactly_the_six_pairs |
| AC-2 | Diten.GOAL dropped | Registered_reference_client_gets_one_rs256_token_naming_the_mdm_receiver(svc-goal), Issuer_emits_the_new_audience_…(Diten.GOAL) |
| AC-3 | grant repo :19 tenant predicate removed | Reference_client_grants_keep_tenants_apart_for_the_new_audience, Fixed_database_enforces_…_tenant_grant_isolation |
| AC-4 | handler :77-82 equality removed | New_client_identity_whose_audience_differs_from_the_request_… (3), New_client_identity_with_empty_audience_… (2), plus 3 existing MDM tests |
| AC-5a | empty value → TRUSTED_MDM_REFERENCE_CONSUMER | New_client_identity_with_empty_audience_cannot_get_the_new_audience (2), Legacy_missing_or_empty_purpose_remains_audit_only (2), plus 5 others |
| AC-5b | Manufacturing × AUDIT added | Manufacturing_identity_cannot_get_the_audit_audience_even_with_an_audit_grant (null, ""), Wrong_purpose_identity_…, Wrong_service_or_audience_… |
| AC-6 | validator :14 `.Must(IsAllowedAudience)` removed, `;` kept on :13 | Validator_rejects_case_trim_and_multi_audience_drift (8, incl. MDM_REFERENCE_READ), Validator_mirrors_transport_boundaries |
| AC-7 | handler :146-148 records the caller's code | Fifty_invented_client_codes_in_a_day_leave_one_row_and_none_of_the_codes, Unknown_new_client_code_is_401_… |
| AC-8 | registry validator :43-44 skipped | Startup_WhenADeclaredPairIsOutsideTheTable_Stops_… (5), plus 2 existing |
| AC-9 | operational :235-236 skipped | Operational_service_refuses_a_pair_outside_the_table_with_the_contract_error (7). Real service on in-memory repositories, not RunnerHarness. |
| AC-10 | issuer :24-28 pair check removed | Issuer_defends_the_first_bounded_pair (11) |
| AC-11a | handler :156 Metadata(request.ClientSecret, …) | Denied_audit_row_carries_no_secret, plus 7 others |
| AC-11b | handler :128 Metadata(request.ClientSecret, …) | Issued_tokens_leave_one_row_per_client_tenant_audience_and_day_with_nothing_secret, Reference_client_issued_and_denied_rows_… |

## AC status
AC-1…AC-12: met (evidence above). AC-13…AC-15 belong to DL-2 (owner-run) and are not part of this work.

## Security
- A leak scan of every final log and .trx file found no test secret, hash or token text.
- The handler has no logger. Audit rows are checked in the in-memory and real-Mongo tests.
- Registry messages carry no value (asserted).

## pack_approval
`python3 scripts/pack_approval.py check …MOD-0033-FU03…md --ref HEAD`: «sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-11-30», exit 0.

## Deviations (honest)
1. In the first baseline chain, the 2nd and 3rd dotnet commands started at 1-minute load 16.7 / 15.7. My script took `uptime` but did not wait. From then on every dotnet command went through a gate script that waits while load > 12. The baseline results are not affected (all green).
2. The first sabotage run had invalid "green" steps: the restore kept the old file time, so MSBuild reused the sabotaged DLL. That run also stopped at AC-3 because the anchor matched twice. I fixed both and reran all 14 from the start. The table above is from the second run only.
3. The .trx files went to the scratchpad (`--results-directory`) so that no TestResults folder lands in the tree.
