# AUTH-FU31-DL2 — sabotaj yamaları (geçici; her biri geri alındı, sha256 doğrulandı)

Taban: `ca1094e5d`. Her bölüm sabotaj sırasında `git diff` çıktısı, koşudan önceki uptime ve özet satırıdır.

## AC-18

- uptime: `11:59  up 14 days, 23 mins, 2 users, load averages: 8.22 10.16 15.77`
- özet: `Başarısız! - Başarısız:    14, Başarılı:    29, Atlanan:     0, Toplam:    43, Süre: 12 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs
index c65cc0c0d..0abbef16e 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs
@@ -22,7 +22,7 @@ public static class Q10aViewerOutboundReadRetraction
         "q10a", "Q10aViewerRetraction:Mode", "q10a-viewer-outbound-read-retraction",
         "docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md",
         [new(ModuleCode, [OutboundReadKey])],
-        TargetRoleName: ViewerRoleName,
+        TargetRoleName: "Admin",
         RetractionPolicy: BaselineGrantRetraction.Policy.AlwaysRevoke,
         CandidateModuleCode: ModuleCode,
         Audit: BaselineGrantRetraction.AuditScheme.RowLifetime);
```

## AC-19

- uptime: `12:01  up 14 days, 25 mins, 2 users, load averages: 8.21 10.80 15.38`
- özet: `Başarısız! - Başarısız:     5, Başarılı:    38, Atlanan:     0, Toplam:    43, Süre: 15 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
index 71fe61ff5..3a47ae834 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
@@ -127,7 +127,7 @@ public static class BaselineGrantRetraction
             .Where(g => candidate(definition, g))
             .OrderBy(g => g.PermissionKey, StringComparer.Ordinal)
             .ToList();
-        if (definition.RetractionPolicy == Policy.AlwaysRevoke)
+        if (true)
             return candidates.Select(g => new Planned(g, Action.SoftDelete, definition.ModuleOf(g.PermissionKey) ?? string.Empty)).ToList();
         if (entitledModuleCodes is null)
             return candidates.Select(g => new Planned(g, Action.Skip, definition.ModuleOf(g.PermissionKey)!)).ToList();
```

## AC-20

- uptime: `12:01  up 14 days, 25 mins, 2 users, load averages: 8.27 10.61 15.16`
- özet: `Başarısız! - Başarısız:     3, Başarılı:    40, Atlanan:     0, Toplam:    43, Süre: 15 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
index 71fe61ff5..954208906 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
@@ -97,7 +97,7 @@ public static class BaselineGrantRetraction
         return grant.Source switch
         {
             GrantSource.System => true,
-            GrantSource.Module => definition.CandidateModuleCode is { } code && SameModuleCode(grant.SourceModuleCode, code),
+            GrantSource.Module => definition.CandidateModuleCode is { } code,
             _ => false
         };
     }
```

## AC-26iv-a

- uptime: `12:02  up 14 days, 26 mins, 2 users, load averages: 9.57 10.83 15.11`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 15 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs b/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs
index 15425543e..2d65de2ac 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs
@@ -158,7 +158,7 @@ public sealed class EntitlementSyncConsumer : IConsumer<EventTransportMessage>
                         .FirstOrDefault(m => string.Equals(m.ModuleCode, payload.ModuleCode, StringComparison.OrdinalIgnoreCase));
                     if (grantedModule is null)
                     {
-                        await _sync.RevokeModuleAsync(tenantId, payload.ModuleCode, Actor, ct);
+                        await _sync.GrantModuleAsync(tenantId, payload.ModuleCode, Actor, ct);
                         break;
                     }
```

## AC-26iv-b

- uptime: `12:02  up 14 days, 26 mins, 2 users, load averages: 10.99 11.17 15.09`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 14 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs b/services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs
index f3732fce5..8193dcc68 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs
@@ -1122,7 +1122,7 @@ public sealed class EntitlementPermissionSyncService : IEntitlementPermissionSyn
             await RevokeSourceGrantsAsync(tenantId, code, role, keyOf, ct);
         }
 
-        foreach (var (role, _) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: false, ct))
+        foreach (var (role, _) in await ResolveWarehouseRolesAsync(tenantId, code, createMissing: true, ct))
         {
             await RevokeSourceGrantsAsync(tenantId, code, role, keyOf, ct);
         }
```

## E-5

- uptime: `12:04  up 14 days, 28 mins, 2 users, load averages: 10.57 11.50 14.88`
- özet: `Başarısız! - Başarısız:     9, Başarılı:    34, Atlanan:     0, Toplam:    43, Süre: 21 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..f24915f55 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -327,7 +327,7 @@ public static class Q358ShipmentGrantRetractionRunner
 
     /// <summary>The one lifetime id of the runner (every Revoked / NotApplied id it builds goes through here).</summary>
     private static Guid RevokedId(Guid grantId, DateTime assignedAt, int generation)
-        => PutawayPickingPackingAuditIds.Revoked(grantId, assignedAt, generation);
+        => PutawayPickingPackingAuditIds.Revoked(grantId, DateTime.UnixEpoch, generation);
 
     /// <summary>
     /// D-4/3: the soft delete's filter — the read lifetime (<c>Id</c>, <c>TenantId</c>, live, <c>AssignedAt</c>) and a source
```

## D-4a

- uptime: `12:07  up 14 days, 31 mins, 2 users, load averages: 7.61 13.27 15.25`
- özet: `Başarısız! - Başarısız:     2, Başarılı:    41, Atlanan:     0, Toplam:    43, Süre: 23 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..a18670024 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -356,8 +356,7 @@ public static class Q358ShipmentGrantRetractionRunner
         for (var generation = 0; generation < MaxRevocationGenerations; generation++)
         {
             var revokedId = RevokedId(grant.GrantId, grant.AssignedAt, generation);
-            if (!await audit.ExistsAsync(revokedId, grant.TenantId, ct)
-                || !await audit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), grant.TenantId, ct))
+            if (!await audit.ExistsAsync(revokedId, grant.TenantId, ct))
             {
                 return generation;
             }
```

## D-4b

- uptime: `12:09  up 14 days, 33 mins, 2 users, load averages: 7.18 12.15 14.63`
- özet: `Başarısız! - Başarısız:     6, Başarılı:    37, Atlanan:     0, Toplam:    43, Süre: 18 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..dd0aa7020 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -217,6 +217,8 @@ public static class Q358ShipmentGrantRetractionRunner
                             if (pointHook is not null) await pointHook(Point.AfterPlan, item);
                             // D-4/2: the lowest generation that is absent or not withdrawn — an earlier interrupted run's
                             // record is reused (false: not written again, not forwarded again).
+                            await RecordRevokedAsync(recorder!, PutawayPickingPackingAuditIds.Granted(item.Grant.GrantId, item.Grant.AssignedAt), item.Grant.TenantId, item.Grant.RoleId,
+                                new Dictionary<string, object?> { ["recordedLate"] = true }, ct, Diten.AuthService.Application.Features.Roles.RoleAuditEvents.PermissionGranted);
                             generation = await SelectGenerationAsync(audit, item.Grant, ct);
                             auditId = RevokedId(item.Grant.GrantId, item.Grant.AssignedAt, generation);
                             ownRow = await RecordRevokedAsync(recorder!, auditId, item.Grant.TenantId, item.Grant.RoleId,
@@ -470,8 +472,8 @@ public static class Q358ShipmentGrantRetractionRunner
 
     /// <summary>D-6: the "revoked" record (and a K-D repair) — local certain, forwarded best effort by the writing call only.</summary>
     private static Task<bool> RecordRevokedAsync(
-        IRoleAuditRecorder recorder, Guid auditId, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> body, CancellationToken ct)
-        => recorder.RecordOnceAsync(auditId, BaselineGrantRetraction.RevokedEventName, tenantId, roleId, body, ct);
+        IRoleAuditRecorder recorder, Guid auditId, Guid tenantId, Guid roleId, IReadOnlyDictionary<string, object?> body, CancellationToken ct, string eventName = BaselineGrantRetraction.RevokedEventName)
+        => recorder.RecordOnceAsync(auditId, eventName, tenantId, roleId, body, ct);
 
     /// <summary>The row's real source (a missing field reads as System).</summary>
     private static Dictionary<string, object?> Before(GrantSource source, string? sourceModuleCode)
```

## D-4d-i

- uptime: `12:11  up 14 days, 35 mins, 2 users, load averages: 9.35 13.39 14.97`
- özet: `Başarısız! - Başarısız:     2, Başarılı:    41, Atlanan:     0, Toplam:    43, Süre: 15 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..46ff301fe 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -348,7 +348,7 @@ public static class Q358ShipmentGrantRetractionRunner
                & f.Eq(rp => rp.TenantId, grant.TenantId)
                & f.Eq(rp => rp.IsDeleted, false)
                & f.Eq(rp => rp.AssignedAt, grant.AssignedAt)
-               & source;
+               & f.Eq(rp => rp.GrantSource, grant.Source) & f.Eq(rp => rp.SourceModuleCode, grant.SourceModuleCode);
     }
 
     private static async Task<int> SelectGenerationAsync(AuthAuditService audit, BaselineGrantRetraction.Grant grant, CancellationToken ct)
```

## D-4d-ii

- uptime: `12:13  up 14 days, 36 mins, 2 users, load averages: 7.09 12.31 14.44`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 18 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..5a452bdf1 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -347,8 +347,7 @@ public static class Q358ShipmentGrantRetractionRunner
         return f.Eq(rp => rp.Id, grant.GrantId)
                & f.Eq(rp => rp.TenantId, grant.TenantId)
                & f.Eq(rp => rp.IsDeleted, false)
-               & f.Eq(rp => rp.AssignedAt, grant.AssignedAt)
-               & source;
+               & f.Eq(rp => rp.AssignedAt, grant.AssignedAt);
     }
 
     private static async Task<int> SelectGenerationAsync(AuthAuditService audit, BaselineGrantRetraction.Grant grant, CancellationToken ct)
```

## D-5a

- uptime: `12:14  up 14 days, 38 mins, 2 users, load averages: 11.44 13.24 14.65`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 19 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..8979b37ff 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -296,7 +296,6 @@ public static class Q358ShipmentGrantRetractionRunner
                     if (complete)
                     {
                         var roleIds = rolesOfTenant[tenantId];
-                        await WithdrawDanglingAsync(rpCol, auditCol, audit, definition, tenantId, roleIds, permissions, tally, ct);
                         await RepairWithdrawnAsync(rpCol, database, audit, recorder!, definition, tenantId, roleIds, permissions, tally, ct);
                     }
                 }
```

## D-5b-1

- uptime: `12:16  up 14 days, 40 mins, 2 users, load averages: 8.63 12.54 14.28`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 18 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..576e5c909 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -436,6 +436,7 @@ public static class Q358ShipmentGrantRetractionRunner
         foreach (var withdrawal in withdrawals)
         {
             if (!TryReadWithdrawal(withdrawal.Metadata, out var body)) continue;
+            if (!withdrawal.Metadata.Contains(definition.AuditSource, StringComparison.Ordinal)) continue;
             if (!permissions.ContainsKey(body.PermissionId) || !roleIds.Contains(body.RoleId)) continue;
             if (body.Withdraws != RevokedId(body.GrantId, body.AssignedAt, body.Generation)) continue;
```

## D-5b-2

- uptime: `12:19  up 14 days, 42 mins, 2 users, load averages: 6.58 13.12 14.51`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 13 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..893616748 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -171,7 +171,7 @@ public static class Q358ShipmentGrantRetractionRunner
             .GroupBy(g => g.TenantId)
             .ToDictionary(g => g.Key, g => g.ToList());
         var rolesOfTenant = targetRoles.GroupBy(r => r.TenantId).ToDictionary(g => g.Key, g => (IReadOnlyCollection<Guid>)g.Select(r => r.Id).ToList());
-        IEnumerable<Guid> visited = complete ? rolesOfTenant.Keys : byTenant.Keys;
+        IEnumerable<Guid> visited = byTenant.Keys;
         var tenantIds = visited.OrderBy(id => id).ToList();
 
         foreach (var tenantId in tenantIds)
```

## D-5c

- uptime: `12:19  up 14 days, 43 mins, 2 users, load averages: 7.84 12.92 14.40`
- özet: `Başarısız! - Başarısız:     8, Başarılı:    35, Atlanan:     0, Toplam:    43, Süre: 13 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..3fa93f378 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -218,7 +218,7 @@ public static class Q358ShipmentGrantRetractionRunner
                             // D-4/2: the lowest generation that is absent or not withdrawn — an earlier interrupted run's
                             // record is reused (false: not written again, not forwarded again).
                             generation = await SelectGenerationAsync(audit, item.Grant, ct);
-                            auditId = RevokedId(item.Grant.GrantId, item.Grant.AssignedAt, generation);
+                            auditId = BaselineGrantRetraction.AuditId(definition, item.Grant.TenantId, item.Grant.RoleId, item.Grant.PermissionKey, item.Action);
                             ownRow = await RecordRevokedAsync(recorder!, auditId, item.Grant.TenantId, item.Grant.RoleId,
                                 RevokedBody(definition, item.Grant.RoleId, item.Grant.PermissionId, item.Grant.PermissionKey, item.Grant.GrantId,
                                     item.Grant.AssignedAt, generation, recordedLate: false, Before(item.Grant.Source, item.Grant.SourceModuleCode)), ct);
```

## D-6

- uptime: `12:19  up 14 days, 43 mins, 2 users, load averages: 7.84 12.56 14.23`
- özet: `Başarısız! - Başarısız:     6, Başarılı:    37, Atlanan:     0, Toplam:    43, Süre: 13 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..2b1b271c8 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -219,9 +219,9 @@ public static class Q358ShipmentGrantRetractionRunner
                             // record is reused (false: not written again, not forwarded again).
                             generation = await SelectGenerationAsync(audit, item.Grant, ct);
                             auditId = RevokedId(item.Grant.GrantId, item.Grant.AssignedAt, generation);
-                            ownRow = await RecordRevokedAsync(recorder!, auditId, item.Grant.TenantId, item.Grant.RoleId,
+                            ownRow = await InsertOnceAsync(auditCol, new AuthAuditLog(BaselineGrantRetraction.RevokedEventName, Guid.Empty, item.Grant.TenantId, JsonSerializer.Serialize(
                                 RevokedBody(definition, item.Grant.RoleId, item.Grant.PermissionId, item.Grant.PermissionKey, item.Grant.GrantId,
-                                    item.Grant.AssignedAt, generation, recordedLate: false, Before(item.Grant.Source, item.Grant.SourceModuleCode)), ct);
+                                    item.Grant.AssignedAt, generation, recordedLate: false, Before(item.Grant.Source, item.Grant.SourceModuleCode)))) { Id = auditId }, ct);
                             if (pointHook is not null) await pointHook(Point.AfterAudit, item);
                         }
                         else
```

## D-9a

- uptime: `12:20  up 14 days, 44 mins, 2 users, load averages: 7.97 12.17 14.03`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 14 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs
index f141d8992..f1237fc5d 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs
@@ -115,8 +115,7 @@ public sealed class RolePermissionRepository : RepositoryBase<RolePermission>, I
         var filter = Builders<RolePermission>.Filter.And(
             Builders<RolePermission>.Filter.Eq(rp => rp.Id, id),
             Builders<RolePermission>.Filter.Eq(rp => rp.TenantId, tenantId),
-            Builders<RolePermission>.Filter.Eq(rp => rp.IsDeleted, false),
-            Builders<RolePermission>.Filter.Eq(rp => rp.AssignedAt, assignedAt));
+            Builders<RolePermission>.Filter.Eq(rp => rp.IsDeleted, false));
 
         var result = await Collection.DeleteOneAsync(filter, ct);
         return result.IsAcknowledged && result.DeletedCount == 1;
```

## D-9b

- uptime: `12:20  up 14 days, 44 mins, 2 users, load averages: 8.90 12.00 13.92`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 14 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs
index f141d8992..a002aeb5b 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs
@@ -115,7 +115,6 @@ public sealed class RolePermissionRepository : RepositoryBase<RolePermission>, I
         var filter = Builders<RolePermission>.Filter.And(
             Builders<RolePermission>.Filter.Eq(rp => rp.Id, id),
             Builders<RolePermission>.Filter.Eq(rp => rp.TenantId, tenantId),
-            Builders<RolePermission>.Filter.Eq(rp => rp.IsDeleted, false),
             Builders<RolePermission>.Filter.Eq(rp => rp.AssignedAt, assignedAt));
 
         var result = await Collection.DeleteOneAsync(filter, ct);
```

## N1

- uptime: `12:21  up 14 days, 45 mins, 2 users, load averages: 7.41 11.46 13.68`
- özet: `Başarısız! - Başarısız:     8, Başarılı:    35, Atlanan:     0, Toplam:    43, Süre: 13 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
index 71fe61ff5..662db1674 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs
@@ -98,6 +98,7 @@ public static class BaselineGrantRetraction
         {
             GrantSource.System => true,
             GrantSource.Module => definition.CandidateModuleCode is { } code && SameModuleCode(grant.SourceModuleCode, code),
+            GrantSource.Manual => true,
             _ => false
         };
     }
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..e5c253f32 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -338,7 +338,7 @@ public static class Q358ShipmentGrantRetractionRunner
     private static FilterDefinition<RolePermission> LifetimeFilter(BaselineGrantRetraction.Definition definition, BaselineGrantRetraction.Grant grant)
     {
         var f = Builders<RolePermission>.Filter;
-        var system = f.Or(f.Eq(rp => rp.GrantSource, GrantSource.System), f.Exists(rp => rp.GrantSource, false));
+        var system = f.Or(f.Eq(rp => rp.GrantSource, GrantSource.System), f.Exists(rp => rp.GrantSource, false), f.Eq(rp => rp.GrantSource, GrantSource.Manual));
         var source = definition.CandidateModuleCode is { } code
             ? f.Or(system, f.And(
                 f.Eq(rp => rp.GrantSource, GrantSource.Module),
```

## T-4

- uptime: `12:21  up 14 days, 45 mins, 2 users, load averages: 5.66 10.73 13.35`
- özet: `Başarısız! - Başarısız:     2, Başarılı:    44, Atlanan:     0, Toplam:    46, Süre: 13 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs b/services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs
index 5f20ea73e..0948df5ea 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs
@@ -48,6 +48,7 @@ public static class RoleAuditEvents
         [Deleted] = OperationDelete,
         [PermissionGranted] = OperationAssign,
         [PermissionRevoked] = OperationRevoke,
-        [ProvisioningSkipped] = OperationExecute
+        [ProvisioningSkipped] = OperationExecute,
+        ["role_permission_retraction_not_applied"] = OperationExecute
     };
 }
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..d2bf7db1b 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -296,7 +296,7 @@ public static class Q358ShipmentGrantRetractionRunner
                     if (complete)
                     {
                         var roleIds = rolesOfTenant[tenantId];
-                        await WithdrawDanglingAsync(rpCol, auditCol, audit, definition, tenantId, roleIds, permissions, tally, ct);
+                        await WithdrawDanglingAsync(rpCol, auditCol, audit, definition, tenantId, roleIds, permissions, tally, ct, recorder!);
                         await RepairWithdrawnAsync(rpCol, database, audit, recorder!, definition, tenantId, roleIds, permissions, tally, ct);
                     }
                 }
@@ -390,7 +390,8 @@ public static class Q358ShipmentGrantRetractionRunner
         IReadOnlyCollection<Guid> roleIds,
         IReadOnlyDictionary<Guid, string> permissions,
         Tally tally,
-        CancellationToken ct)
+        CancellationToken ct,
+        IRoleAuditRecorder recorder)
     {
         var live = await rpCol
             .Find(Builders<RolePermission>.Filter.In(rp => rp.RoleId, roleIds)
@@ -406,8 +407,8 @@ public static class Q358ShipmentGrantRetractionRunner
             var revokedId = RevokedId(row.Id, row.AssignedAt, latest);
             if (await audit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), tenantId, ct)) continue;
 
-            if (await InsertOnceAsync(auditCol, WithdrawalRow(definition, tenantId, row.RoleId, row.PermissionId, permissions[row.PermissionId],
-                    row.Id, row.AssignedAt, latest, revokedId, Before(row.GrantSource, row.SourceModuleCode), recordedLate: true), ct))
+            if (await recorder.RecordOnceAsync(PutawayPickingPackingAuditIds.NotApplied(revokedId), NotAppliedEventName, tenantId, row.RoleId,
+                    new Dictionary<string, object?> { ["withdraws"] = revokedId, ["recordedLate"] = true }, ct))
             {
                 tally.Withdrawn++;
             }
```

## Version

- uptime: `12:22  up 14 days, 45 mins, 2 users, load averages: 6.40 10.49 13.17`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    42, Atlanan:     0, Toplam:    43, Süre: 13 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..d1799f9e2 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -293,6 +293,8 @@ public static class Q358ShipmentGrantRetractionRunner
                         }
                     }
 
+                    if (changedAny) await versions.IncrementAsync(tenantId, ct);
+                    changedAny = false;
                     if (complete)
                     {
                         var roleIds = rolesOfTenant[tenantId];
@@ -304,7 +306,6 @@ public static class Q358ShipmentGrantRetractionRunner
                 {
                     // Cached authorization snapshots of this tenant are invalidated (FU13) once its grants changed — also
                     // when a later step of the same tenant fails after a change (design record 02, D-4).
-                    if (changedAny) await versions.IncrementAsync(tenantId, ct);
                 }
             }
             catch (OperationCanceledException) when (ct.IsCancellationRequested)
```

## Inventory

- uptime: `12:22  up 14 days, 46 mins, 2 users, load averages: 6.79 10.30 13.02`
- özet: `Başarısız! - Başarısız:     1, Başarılı:    62, Atlanan:     0, Toplam:    63, Süre: 2 s - Diten.AuthService.Application.Tests.dll (net8.0)`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..d882f1684 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -248,6 +248,7 @@ public static class Q358ShipmentGrantRetractionRunner
                         update = update.Set(rp => rp.UpdatedAt, now).Set(rp => rp.UpdatedBy, SystemUser);
 
                         var changed = await rpCol.UpdateOneAsync(filter, update, cancellationToken: ct);
+                        if (changed.ModifiedCount == 2) await rpCol.UpdateOneAsync(filter, update, cancellationToken: ct);
                         if (changed.ModifiedCount == 1)
                         {
                             changedAny = true;
```
