# AUTH-FU32-DL0 — işçi raporu (SOP §22), aynen aktarım

Kaynak: işçi oturumu local_cb1cef81 ("MOD-0018-FU32 DL0 - Viewer Ship-To Exclusion (worker)"), son mesajı, 2026-12-07.
CT · Auth bu metni değiştirmeden kayda alır; ölçümü değildir. CT'nin kendi ölçümü kanit-01/ altındadır.

---

**AUTH-FU32-DL0 is done, KABUL İÇİN HAZIR: local commit `7c90efe4543c117ef94fd92043d3770fdc0784d8` on `feature/pss/mod-0018-fu32-role-grants-dl0`, three files changed, all tests green, both sabotages red then green, nothing pushed and no PR.**

One deviation to report: the baseline run for DOĞRULA 2 started while the 1-minute load was 22.98, because I did not wait first. The result was 337/337, and every later dotnet command waited for load ≤ 12 using a loop. Nothing else departed from the prompt and no stop condition was hit.

## SOP §22 report

**Agent verdict:** KABUL İÇİN HAZIR.

**Branch and HEAD:** branch `feature/pss/mod-0018-fu32-role-grants-dl0`, base `fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895`, HEAD `7c90efe4543c117ef94fd92043d3770fdc0784d8`. The prompt's sha256 matched (`eb152e30…`). The tree was clean at the start and is clean after the commit; test results stay in the ignored `TestResults/` folder.

**Changed files:** the three allowed paths only.

**Contract flow:** no new endpoint, key, command, event or role. One existing key, `crm.account-ship-to.read`, now sits in both Viewer exclusion lists.

**Failure paths:** none new.

### Tests (baseline → final)

| Run | Baseline | Final |
|---|---|---|
| DOĞRULA 1 | 222/222 | 226/226 (+4 new) |
| DOĞRULA 2 | 337/337 | 339/339 (+2, the AC-30 (ii) cases are in PutawayPickingPacking) |
| DOĞRULA 3 (full suite) | 3374/3374 | 3378/3378 |
| DOĞRULA 4 (Release build of `Diten.AuthService.Api`) | — | 0 errors, 5 warnings |

- Failed 0, skipped 0, NotExecuted 0 everywhere.
- The known flaky pipe/FIFO tests did not show up.

### Persistence evidence
DOĞRULA 2 and 3 ran on the owned Mongo, with `DITEN_TEST_MONGOD` set to `mongod`'s path and `DITEN_REQUIRE_OWNED_MONGO=1`. No test was skipped.

### Security / RBAC / tenant evidence
- A default Viewer does not get the ship-to key from the template or from CRM entitlement sync.
- The Admin path is unchanged: the template still gives Admin no `crm` key, and sync still gives Admin the key as Module + `crm`.
- Tenant B gets no rows.
- No delete call or `IsDeleted` write was added (K-15).

### Sabotages
The template file's sha256 (`d30ceb33…`) was identical before each sabotage and after each restore. Both used DOĞRULA 1's exact command and filter.

- **S1:** removing the key from `EntitlementOnlyViewerPermissions` turned 4 tests red. Named test: `DefaultRolePermissionTemplateTests.FU32_DL0_AC30_i_default_Viewer_template_excludes_the_ship_to_read_and_keeps_the_other_crm_reads`. Also red: `FU32_DL0_AC30_iii_…`, `FU31_AC1_default_Viewer_template_excludes_the_outbound_read_…` and `Viewer_baseline_excludes_exact_Product_Item_Sku_Master_entitlement_permissions`. After restoring, 226/226 green.
- **S2:** removing the key from `ViewerAutoGrantExcludedPermissions` turned 5 tests red. Named test: `PutawayPickingPackingEntitlementSyncTests.FU32_DL0_AC30_ii_crm_entitlement_sync_never_gives_the_ship_to_read_to_the_Viewer`, both cases (`GrantModuleWithKeysAsync` and `SyncTenantModulesWithKeysAsync`). Also red: `FU32_DL0_AC30_iii_…`, `FU31_AC1_ViewerAutoGrantExcludedPermissions_is_exactly_…` and `AC24_another_module_declaring_the_outbound_read_never_gives_it_to_the_Viewer`. After restoring, 226/226 green.

### Acceptance criteria

| AC | Status |
|---|---|
| AC-30 (i) | Met, test named above |
| AC-30 (ii) | Met, test named above, both paths |
| AC-30 (iii) | Met: `FU32_DL0_AC30_iii_both_Viewer_lists_hold_the_ship_to_read_and_the_auto_grant_list_is_exactly_two_keys`, plus the existing FU31 test that checks the `SelectFor` body |
| AC-12 | `check` part met; the whitespace-copy sabotage and writing the sha to the record are CT work |
| AC-13 / AC-31 | Diffs met; the process sabotages, the main-entry commit and the live-gate notice are CT work |

The FU31 tests changed only in the four expected values the change requires (the exact list, the count 43→44, the two two-key arrays, sorted with `StringComparer.Ordinal`).

### pack_approval check
Command: `python3 scripts/pack_approval.py check <pack> --ref HEAD`. It printed a list of sections that changed against earlier pack versions, then:
```
hesaplanan risk: HIGH
  - bu sürüm için 1 inceleme: claude UYGUN
sonuç: onaylı — HIGH · onaylayan GMG-ERP · 2026-12-03
çıkış: 0
```
The pack's sha256 at HEAD is `43130db8b940bff25d7d57ca34378e89d193505acc7d0e08669025ebbb162e2a`.

### AC-13 / AC-31 diffs
`git diff --name-only fa6b5d51..HEAD`:
```
services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs
services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs
services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs
```
`git diff -U0 fa6b5d51..HEAD -- …/DefaultRolePermissionTemplate.cs`:
```
@@ -171 +171,4 @@
-            "warehouse.outbound-shipments.read"
+            "warehouse.outbound-shipments.read",
+            // MOD-0018-FU32 DL-0 (K-7 (a)): the ship-to read carries the customer's ship-to name and address (personal
+            // data). A NEW default Viewer never receives it from the template.
+            "crm.account-ship-to.read"
@@ -176 +179,2 @@
-    /// loop nor any special profile's Viewer plan), whatever module declares them. Keep this list EXACT: one key.
+    /// loop nor any special profile's Viewer plan), whatever module declares them. Keep this list EXACT: two keys
+    /// (FU31 outbound read; MOD-0018-FU32 DL-0 ship-to read).
@@ -183 +187,3 @@
-            "warehouse.outbound-shipments.read"
+            "warehouse.outbound-shipments.read",
+            // MOD-0018-FU32 DL-0 (K-7 (a)): the ship-to address is personal data — no entitlement sync gives it to the Viewer.
+            "crm.account-ship-to.read"
```
`git diff --check fa6b5d51..HEAD` is clean.
