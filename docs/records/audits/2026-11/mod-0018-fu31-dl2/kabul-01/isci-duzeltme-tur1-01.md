# AUTH-FU31-DL2 — CT kabul düzeltme turu 1 (işçi raporu)

Kaynak: CT iletisi (bağımsız kod incelemesi 0 kritik / 0 engelleyici; kabulden önce kapanacak test boşlukları). Yalnız test.

## Sonuç

**TAMAM — dur koşulu oluşmadı.** Beş maddenin hepsi yalnız yeni q10a test dosyasında kapandı. Üretim kodu, İzinli yolların dışı ve tasarım kaydı 02 değişmedi.

| | Değer |
|---|---|
| Dal | `feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner` (değiştirilmedi) |
| Başlangıç | `ca1094e5d`, ağaç temiz (yeniden kurulan worktree ölçüldü) |
| **Yeni HEAD** | **`9d227302f0ae5f7a6011d984ab87f4b246a2e28c`** — test(auth): … CT acceptance round 1 test gaps |
| `git diff --name-only ca1094e5d..HEAD` | `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q10aViewerOutboundReadRetractionTests.cs` (tek dosya; İzinli) |
| `git diff --check` | temiz |
| Push / PR / dal değişimi | yok |

## Sayılar

| Ölçüm | Önceki (ca1094e5d) | Şimdi (9d227302f) |
|---|---|---|
| q10a sınıfları | 23 | **28 / 0 / 0** (+5) |
| DOĞRULA 1 (`Authorization\|Roles\|Operational`) | 1603 / 0 / 0 | **1608 / 0 / 0** (12:08 uptime 11.02) |
| DOĞRULA 2 (tam Auth takımı) | 3065 / 0 / 0 | **3070 / 0 / 0** (12:14 uptime 4.17) |
| Kapalı yazıcı envanteri `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` | geçti | **geçti** (iki TRX'te de) |

Atlanan 0. Sahipli Mongo `DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod`, `DITEN_REQUIRE_OWNED_MONGO=1` ile koştu.

## Maddeler

| # | Yeni ya da güçlenen test | Ne ölçer |
|---|---|---|
| 1 | `D4_4_a_record_withdrawn_between_the_delete_and_the_quick_check_gets_the_next_generation_at_delete_time` | `AfterDelete` noktasında revoked_0'ın geri çekmesi (DL-1 gövdesi) yazılır ve koşu sürer. Silme anında `Revoked(L,1)` yazılır (`recordedLate = true`, `generation = 1`, `before.grantSource = System`) ve bir kez iletilir. `Repaired = 0`: kaydı K-D değil hızlı kontrol yazar. `Revoked(L,2)` yok |
| 2a | `D4_3a_the_filter_matches_the_module_code_case_insensitively` | Saklanan `SourceModuleCode = "PUTAWAY-PICKING-PACKING"` (fikstür doğrudan yazar ve okuyarak doğrular). Apply satırı yumuşak siler; tek revoked kaydı vardır, geri çekme yoktur |
| 2b | `D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused` | Kod `"x-putaway-picking-packing-y"`. `IsCandidate` false (iddia edilir); seam planlar; güncelleme 0 döner; satır içerikçe aynı kalır |
| 3 | `D4_5_a_permission_removed_from_the_catalog_mid_run_gets_a_local_withdrawal_and_no_repair` | revoked_0 yazılır. `AfterAudit` noktasında izin üretim sırasıyla katalogdan kalkar: `RolePermissionRepository.RemoveByPermissionIdAsync` (sert silme), sonra `PermissionRepository.DeleteAsync` (yumuşak silme); `InternalPermissionsController.cs:211-212` sırası. Koşu sürer: `SoftDeleted = 0`, `Withdrawn = 1`, yerel geri çekme (`recordedLate = false`, `source = q10a`) yazılır; iletim yalnız revoked'dur. Aynı koşuda K-D revoked_1 yazmaz, sonraki koşu da yazmaz |
| 4 | `Hosted_service_gives_the_q10a_run_the_role_audit_recorder_from_its_scope` | Gerçek `Q358ShipmentGrantRetractionHostedService` kullanılır. ServiceCollection'da sahipli Mongo `IMongoDatabase`, sahte `ITenantEntitlementClient` ve scoped sahte `IRoleAuditRecorder` vardır; yapılandırmada `Q10aViewerRetraction:Mode = Apply`; tek Viewer System satırı. `StartAsync` + `ExecuteTask`. Sahte recorder tam bir çağrı alır: `(Revoked(L,0), role_permission_revoked, tenant, Viewer)`; satır silinir |
| 5 | `AC18_…` | Yerel revoked gövdesinde `grantId` ve `permissionId`; (iv)'te b kiracısının sürümü 1 kalır |
| 5 | `D5b_…` | Onarımda `grantId`, `permissionId`, `roleId`, `assignedAt`; `before` boş nesnedir |

**Madde 5, D-5b `before` notu:** Tasarım kaydı 02, D-5 "Kimlik alanları ve `before` kaynağı geri çekme kaydından alınır … DL-1'in geri çekmesinde bu alanlar yoksa onarım `before`'u boş bırakır" der. D-5b fikstürü tasarımın istediği gibi DL-1 gövdesidir ve `before` taşımaz. Bu yüzden iddia "`before` boş nesne"dir. `before` kaynağının geri çekmeden taşındığı durum ayrıca D-4/4 testinde görünür: hızlı kontrolün yazdığı revoked_1'de `before.grantSource = System`.

## Sabotajlar (her biri ayrı koşu; boz → kırmızı → geri koy (sha256 aynı) → son DOĞRULA 1/2 yeşil)

Filtre: `Q10aViewerOutboundReadRetraction|Q358ShipmentGrantRetraction|G7SandopCapacityGrantRetraction` (48 test). Derleme hatası yok.

| Sabotaj | Madde / yer | Kırmızı test(ler) | Geri alındı |
|---|---|---|---|
| Hızlı kontrol koşulu `if (false)` yapıldı (runner :259) | 1 · D-4/4 hızlı kontrol | `D4_4_a_record_withdrawn_between_the_delete_and_the_quick_check_gets_the_next_generation_at_delete_time` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |
| `BsonRegularExpression("^…$", "i")` → `"i"` kaldırıldı (runner :345) | 2a · D-4/3 `i` seçeneği | `D4_3a_the_filter_matches_the_module_code_case_insensitively` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |
| Desen `Regex.Escape(code)` (çapasız) yapıldı (runner :345) | 2b · D-4/3 `^…$` çapaları | `D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |
| F-3 katalog kontrolü `false` yapıldı: geri çekme hiç yazılmaz (runner :276) | 3 · F-3 katalog kuralı (yazmaz) | `D4_5_a_permission_removed_from_the_catalog_mid_run_gets_a_local_withdrawal_and_no_repair` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |
| `ownRow && IsPermissionRemovedFromCatalogAsync(…)` → yalnız `ownRow` (runner :276) | 3 · F-3 katalog kontrolü kaldırıldı | `D6_the_runner_forwards_its_revoked_record_once_when_the_depot_sync_loses_the_race` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |
| K-D'de `|| IsPermissionRemovedFromCatalogAsync(…)` kaldırıldı (runner :452) | 3 · K-D katalog istisnası | `D4_5_a_permission_removed_from_the_catalog_mid_run_gets_a_local_withdrawal_and_no_repair` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |
| `recorder: recorder` argümanı kaldırıldı (hosted service :46) | 4 · barındırılan servis bağlantısı | `Hosted_service_gives_the_q10a_run_the_role_audit_recorder_from_its_scope` (Başarısız:     1, Başarılı:    47, Atlanan:     0, Toplam:    48) | evet |

**Madde 3 notu:** CT'nin yazdığı tek sabotaj ("katalog kontrolü kaldırılır") iki yerde ayrı ölçüldü.
- **F-3:** Kontrolü bütünüyle kaldırmak kuralı gevşetir: geri çekme her `ownRow`'da yazılır. Bu durumda yeni test beklediği geri çekmeyi yine görür ve yeşil kalır. Bu yöndeki kırmızıyı, katalog sağlamken geri çekme olmadığını iddia eden `D6_…` verir. Ters yön (kontrol `false`, geri çekme hiç yok) yeni testi kırmızıya çevirir.
- **K-D katalog istisnası:** Kontrol kaldırılınca aynı koşuda revoked_1 yazılır ve yeni test kırmızıya döner.
- **Ölçüm notu:** K-D'nin katalog kontrolü yalnız aynı koşu içinde ölçülebilir, çünkü sonraki koşu katalogda olmayan izin için erken döner (bugünkü satır 81, tasarım D-5). Yeni test bu yüzden kataloğu koşunun ortasında kaldırır.

## Yamalar

### R1-1-quick-check

uptime: `12:04  up 2 days, 2 hrs, 1 user, load averages: 6.43 5.16 4.20`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..271d44b2a 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -256,7 +256,7 @@ public static class Q358ShipmentGrantRetractionRunner
                             {
                                 if (pointHook is not null) await pointHook(Point.AfterDelete, item);
                                 // D-4/4, the quick check: withdrawn meanwhile → the next generation, late.
-                                if (await audit.ExistsAsync(PutawayPickingPackingAuditIds.NotApplied(auditId), tenantId, ct))
+                                if (false)
                                 {
                                     await RecordRevokedAsync(recorder!, RevokedId(item.Grant.GrantId, item.Grant.AssignedAt, generation + 1),
                                         item.Grant.TenantId, item.Grant.RoleId,
```

### R1-2a-no-i

uptime: `12:05  up 2 days, 2 hrs, 1 user, load averages: 11.17 6.79 4.85`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..86c5040ad 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -342,7 +342,7 @@ public static class Q358ShipmentGrantRetractionRunner
         var source = definition.CandidateModuleCode is { } code
             ? f.Or(system, f.And(
                 f.Eq(rp => rp.GrantSource, GrantSource.Module),
-                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code) + "$", "i"))))
+                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code) + "$"))))
             : system;
         return f.Eq(rp => rp.Id, grant.GrantId)
                & f.Eq(rp => rp.TenantId, grant.TenantId)
```

### R1-2b-no-anchors

uptime: `12:06  up 2 days,  2:02, 1 user, load averages: 7.08 7.10 5.19`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..07d308782 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -342,7 +342,7 @@ public static class Q358ShipmentGrantRetractionRunner
         var source = definition.CandidateModuleCode is { } code
             ? f.Or(system, f.And(
                 f.Eq(rp => rp.GrantSource, GrantSource.Module),
-                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code) + "$", "i"))))
+                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression(Regex.Escape(code), "i"))))
             : system;
         return f.Eq(rp => rp.Id, grant.GrantId)
                & f.Eq(rp => rp.TenantId, grant.TenantId)
```

### R1-3-f3-never

uptime: `12:07  up 2 days,  2:02, 1 user, load averages: 7.01 7.07 5.24`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..263107ead 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -273,7 +273,7 @@ public static class Q358ShipmentGrantRetractionRunner
                             // D-4/5 (F-3): not deleted — the row is not re-read (no production path leaves it live in the
                             // same lifetime). Another run that deleted it holds a true record; only THIS call's record
                             // whose permission left the catalog is withdrawn, locally.
-                            if (ownRow && await IsPermissionRemovedFromCatalogAsync(database, item.Grant.PermissionId, ct)
+                            if (ownRow && false
                                 && await InsertOnceAsync(auditCol, WithdrawalRow(definition, item.Grant.TenantId, item.Grant.RoleId, item.Grant.PermissionId,
                                     item.Grant.PermissionKey, item.Grant.GrantId, item.Grant.AssignedAt, generation, auditId,
                                     Before(item.Grant.Source, item.Grant.SourceModuleCode), recordedLate: false), ct))
```

### R1-3-f3-removed

uptime: `12:07  up 2 days,  2:03, 1 user, load averages: 8.98 7.60 5.47`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..e4101fa1b 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -273,7 +273,7 @@ public static class Q358ShipmentGrantRetractionRunner
                             // D-4/5 (F-3): not deleted — the row is not re-read (no production path leaves it live in the
                             // same lifetime). Another run that deleted it holds a true record; only THIS call's record
                             // whose permission left the catalog is withdrawn, locally.
-                            if (ownRow && await IsPermissionRemovedFromCatalogAsync(database, item.Grant.PermissionId, ct)
+                            if (ownRow
                                 && await InsertOnceAsync(auditCol, WithdrawalRow(definition, item.Grant.TenantId, item.Grant.RoleId, item.Grant.PermissionId,
                                     item.Grant.PermissionKey, item.Grant.GrantId, item.Grant.AssignedAt, generation, auditId,
                                     Before(item.Grant.Source, item.Grant.SourceModuleCode), recordedLate: false), ct))
```

### R1-3-kd-catalog-removed

uptime: `12:07  up 2 days,  2:03, 1 user, load averages: 11.27 8.38 5.82`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..6f7eb2363 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -449,7 +449,7 @@ public static class Q358ShipmentGrantRetractionRunner
             var lifetimeEnded = row is null
                                 || row.IsDeleted
                                 || PutawayPickingPackingAuditIds.Lifetime(row.AssignedAt) != PutawayPickingPackingAuditIds.Lifetime(body.AssignedAt);
-            if (!lifetimeEnded || await IsPermissionRemovedFromCatalogAsync(database, body.PermissionId, ct)) continue;
+            if (!lifetimeEnded) continue;
 
             if (await RecordRevokedAsync(recorder, nextId, tenantId, body.RoleId,
                     RevokedBody(definition, body.RoleId, body.PermissionId, body.PermissionKey ?? permissions[body.PermissionId], body.GrantId,
```

### R1-4-hosted-recorder

uptime: `12:08  up 2 days,  2:03, 1 user, load averages: 10.73 8.43 5.90`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs b/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs
index aa52127e5..4117bd6b9 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs
@@ -43,7 +43,7 @@ public sealed class Q358ShipmentGrantRetractionHostedService(
                 {
                     var read = await client.ReadEntitledModulesWithPermissionKeysAsync(tenantId, ct);
                     return read.IsAuthoritative ? read.Modules.Select(m => m.ModuleCode).ToList() : null;
-                }, logger, stoppingToken, recorder: recorder);
+                }, logger, stoppingToken);
 
                 logger.LogInformation(
                     "{Retraction} retraction {Mode} finished, clean {Clean}: {Roles} {RoleName} role(s), {Planned} grant(s) planned, {Converted} converted to Module, {SoftDeleted} soft-deleted, {NotApplied} not applied, {Withdrawn} withdrawn, {Repaired} repaired, {Unknown} tenant(s) unknown, {Failed} failed.",
```
