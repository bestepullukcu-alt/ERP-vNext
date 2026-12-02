# AUTH-FU31-DL2 — CT kabul düzeltme turu 2 (işçi raporu)

Kaynak: CT iletisi. Tur 1'in yeniden incelemesi UYGUN çıktı; bir test boşluğu ve iki metin düzeltmesi istendi. Yalnız test.

## Sonuç

**TAMAM — dur koşulu oluşmadı.** Üretim kodu ve İzinli yolların dışı değişmedi. Mevcut test kırılmadı. Mongo atlanmadı.

| | Değer |
|---|---|
| Dal | `feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner` (değiştirilmedi) |
| Başlangıç | `9d227302f`, ağaç temiz (ölçüldü) |
| **Yeni HEAD** | **`034a31e2cafae8b17ef677b1b5bc449b697d4109`**: test(auth): … CT acceptance round 2 (half-anchor rows, K-D comment, tenant-context note). Tek commit |
| `git diff --name-only 9d227302f..HEAD` | `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q10aViewerOutboundReadRetractionTests.cs` (1 dosya; 25 ekleme, 12 silme) |
| `git diff --check` | temiz |
| Push / PR / dal değişimi | yok |

## Sayılar (sahipli Mongo: `DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod`, `DITEN_REQUIRE_OWNED_MONGO=1`)

| Ölçüm | Tur 1 (9d227302f) | Tur 2 (034a31e2c) |
|---|---|---|
| q10a + Q358 + G7 süzgeci | 48 / 0 / 0 | **48 / 0 / 0** (13:50 uptime 6.30) |
| DOĞRULA 1 (`Authorization\|Roles\|Operational`) | 1608 / 0 / 0 | **1608 / 0 / 0** (13:52 uptime 7.67) |
| DOĞRULA 2 (tam Auth takımı) | 3070 / 0 / 0 | **3070 / 0 / 0** (13:58 uptime 5.81) |
| Yazıcı envanteri `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` | geçti | **geçti** (iki TRX'te de) |

Test sayısı değişmedi; yeni satırlar mevcut `D4_3b` testine eklendi. Atlanan 0.

## Maddeler

1. **Yarım çapa boşluğu (`D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused`).**
   - Kodlar: `x-putaway-picking-packing-y` (eski), `x-putaway-picking-packing` (yalnız `^` çapasını ölçer) ve `putaway-picking-packing-y` (yalnız `$` çapasını ölçer).
   - Benzersiz `(RoleId, PermissionId, TenantId)` dizini yüzünden her satır ayrı bir kiracının Viewer rolündedir.
   - Her satır için saklanan kod okunarak doğrulanır ve `IsCandidate == false` iddia edilir.
   - Seam üç satırı da planlar. Beklenen: `SoftDeleted = 0` ve her satır içerikçe aynı kalır.
2. **`:806` yorumu (D4_5).**
   - Yorum artık şunu söyler: K-D katalog istisnasının kanıtı aynı koşudaki iddiadır.
   - İkinci koşu K-D'ye ulaşmaz: izin katalogda olmadığı için koşucu erken döner (`Q358ShipmentGrantRetractionRunner.cs:138-139`, `permissions.Count == 0`). Bu koşunun iddiası yalnız sonrasında da hiçbir şeyin yazılmadığını gösterir.
   - İkinci koşuya bunu ölçen `Assert.Empty(second.Planned)` iddiası eklendi.
3. **`:816-817` (D4_5).** `context.SetTenant(t.Id)` kaldırıldı. Yerine şu not yazıldı: depo bir kiracı bağlamıyla kurulur, ama `RemoveByPermissionIdAsync` onu kullanmaz ve iznin satırlarını bütün kiracılarda siler; üretimde de katalog silmesi geneldir.

## Sabotaj tablosu (her biri ayrı koşu; boz → kırmızı → geri koy, sha256 aynı)

Süzgeç `Q10aViewerOutboundReadRetraction|Q358ShipmentGrantRetraction|G7SandopCapacityGrantRetraction` (48 test). Derleme hatası yok. Sabotajlar test dosyasının tur 2 hâli üzerinde koştu, commit'ten önce; commit edilen test dosyası koşulanla aynıdır.

| Sabotaj | Üretim yaması (runner :345) | Kırmızı test | Hata | Geri alındı |
|---|---|---|---|---|
| R2-1-no-caret | yalnız `^` kaldırıldı: `Regex.Escape(code) + "$"` | `D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused` | `SoftDeleted` beklenen 0, 1 satır silindi (`x-putaway-picking-packing`) | evet (sha256) |
| R2-2-no-dollar | yalnız `$` kaldırıldı: `"^" + Regex.Escape(code)` | `D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused` | `SoftDeleted` beklenen 0, 1 satır silindi (`putaway-picking-packing-y`) | evet (sha256) |
| R2-both-anchors | iki çapa birlikte kaldırıldı (kontrol; tur 1 R1-2b'nin aynısı) | `D4_3b_the_filter_is_anchored_a_code_that_only_contains_the_module_code_is_refused` | `SoftDeleted` beklenen 0, 3 satır silindi | evet (sha256) |

Hata iletileri: `Assert.Equal() Failure … Expected: 0 Actual: 1`, ardından `Actual: 1`, ardından `Actual: 3`. Tek çapa kaldırıldığında silinen satır tam o çapanın koruduğu satırdır.

## Yamalar

### R2-1-no-caret

uptime: `13:51  up 2 days,  3:46, 1 user, load averages: 9.09 6.79 5.05`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..12bff8a1c 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -342,7 +342,7 @@ public static class Q358ShipmentGrantRetractionRunner
         var source = definition.CandidateModuleCode is { } code
             ? f.Or(system, f.And(
                 f.Eq(rp => rp.GrantSource, GrantSource.Module),
-                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code) + "$", "i"))))
+                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression(Regex.Escape(code) + "$", "i"))))
             : system;
         return f.Eq(rp => rp.Id, grant.GrantId)
                & f.Eq(rp => rp.TenantId, grant.TenantId)
```

### R2-2-no-dollar

uptime: `13:51  up 2 days,  3:46, 1 user, load averages: 9.18 7.00 5.17`

```diff
diff --git a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
index 791e27949..64dead4b4 100644
--- a/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
+++ b/services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs
@@ -342,7 +342,7 @@ public static class Q358ShipmentGrantRetractionRunner
         var source = definition.CandidateModuleCode is { } code
             ? f.Or(system, f.And(
                 f.Eq(rp => rp.GrantSource, GrantSource.Module),
-                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code) + "$", "i"))))
+                f.Regex(rp => rp.SourceModuleCode, new BsonRegularExpression("^" + Regex.Escape(code), "i"))))
             : system;
         return f.Eq(rp => rp.Id, grant.GrantId)
                & f.Eq(rp => rp.TenantId, grant.TenantId)
```

### R2-both-anchors

uptime: `13:51  up 2 days,  3:47, 1 user, load averages: 10.41 7.55 5.42`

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
