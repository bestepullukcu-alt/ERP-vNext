# Doğrulama 01 — AUTH-FU32-DL0 bağımsız kod incelemesi

- inceleyen: bağımsız alt ajan (general-purpose, Claude Opus, ipucusuz, salt okunur; işi yazmayan; yazarla aynı oturum değil)
- aralık: fa6b5d5175efa9bd3ef92c8d2b03fb5b69dc0895 → 7c90efe4543c117ef94fd92043d3770fdc0784d8 (tek commit); kod yalnız git nesnelerinden okundu
- tarih: 2026-12-07
- inceleme sorusu: (i) yeni Viewer şablondan anahtarı almaz, (ii) hiçbir hak eşitlemesi anahtarı Viewer'a vermez, Admin değişmez,
  (iii) iki liste; testler davranışı ölçüyor mu; zayıflayan iddia ya da silme yazısı; anahtar dizesi; öteki sorunlar
- test koşulmadı (inceleyene dotnet yasaktı; testler kanit-01'de)

## Ölçülen (inceleyenin sözüyle, özet)

1. **Kapsam.** `git diff --name-only` tam üç dosya (şablon, iki test dosyası); `git diff --check` temiz; `SelectFor` ve `AdminModules`
   değişmedi. Paketin Repo Scope DL-0'ı (pack:229-245) ve AC-31 ile uyumlu.
2. **(i)** Anahtar `EntitlementOnlyViewerPermissions`'ta (DefaultRolePermissionTemplate.cs:172-174); `SelectFor` Viewer dalı bu listeyi
   dışlar (:229-235, :233). Şablonun tek çağıranı `DefaultRoleProvisioningRule.GrantsFor` (DefaultRoleProvisioningRule.cs:26-27); onu
   kullananlar RoleProvisioningService.cs:53 (kiracı açılışı, davet, kayıt; RegisterCommandHandler.cs:84-88) ve DataSeeder.cs:1185-1189.
3. **(ii)** Anahtar `ViewerAutoGrantExcludedPermissions`'ta (:187-189). Viewer'a otomatik izin veren bütün eşitleme yolları bu listeyi
   okur: `SelectForRole` Viewer dalı (EntitlementPermissionSyncService.cs:667-670; `GrantModuleAsync` :179-181, `GrantModuleWithKeysAsync`
   :333 → `GrantPermissionsToRolesAsync` :410; `SyncTenantModulesWithKeysAsync` :579), özel ürün profilleri Viewer planı (:759-769, :768),
   depo profili (PutawayPickingPackingEntitlementGrantProfile.cs:189-190).
4. **Admin değişmedi.** Admin şablonu yalnız `AdminModules` (:66, :218-221); anahtarın modülü `crm` (CrmManifestProvider.cs:74, :91;
   InternalPermissionsController.cs:74, :85-86; PermissionModuleAttribution.cs:60-66) ve `crm` `AdminModules`'te yok. Eşitlemede Admin
   modülün tamamını alır (`SelectForRole` Admin dalı :666), değişmedi.
5. **Başka otomatik Viewer yolu kodda yok:** tüm katalog izni yalnız varsayılan kiracının SuperAdmin'i (FullCatalogPermissionGrantService.cs:15,
   :62); seed Viewer'a sabit mod0251 listesi (DataSeeder.cs:51-56, :1226); ExportGrantBackfillRunner yalnız dışa aktarma anahtarları
   (:178, :339); TenantAdminSelfServiceReconciler yalnız Admin (DataSeeder.cs:1287-1299); EntitlementReconciliationOperationStore yalnız
   sabit mdm satırları (:34-40); elle atama (AssignPermissionCommandHandler.cs:82) yetkilinin açık kararı.
6. **Testler davranışı ölçer.** AC30_i (DefaultRolePermissionTemplateTests.cs:420-437) üretim `SelectFor`'u çağırır, S1'de :429-430
   kırmızı. AC30_ii (EntitlementPermissionSyncServiceTests.cs:3029-3047) üretim servisini iki yoldan koşar, S2'de :3040-3041 kırmızı;
   Admin satırı `Module` + `crm`, B kiracısına yazı yok. İki sabotaj bağımsız (`SelectFor` yalnız birinci, `SelectForRole` yalnız ikinci
   listeyi okur). AC30_iii (:443-450) üretim listesini okur, totoloji değil.
7. **Dört beklenen değer doğru, hiçbiri gevşemedi:** sıralı listeye anahtar (:293-294, 44 öğe, ordinal sıra), 43 → 44 (:370), iki
   iki-anahtarlı dizi (:378-379; EntitlementPermissionSyncServiceTests.cs:3021-3022), tam eşitlik; pakette sayılan yerler (pack:612-613, :938).
8. **Silinen / zayıflayan iddia yok; `Delete` / `Remove` / `IsDeleted` yazısı yok** (K-15).
9. **Anahtar dizesi aynı:** CrmManifestProvider.cs:70, AccountController.cs:94 (`[HasPermission]`), şablon :174, :189; Auth'ta başka
   üretim satırı yok.
10. **Yorumlar** (:172-173, :179-180, :188) davranışla uyumlu. FU31'den kalma :116-119 özet yorumu ("modül hakkı gerekir") iki kişisel
    veri anahtarı için eksik kalıyor; DL-0'ın getirdiği bir şey değil, bulgu sayılmadı.

## Bulgular

bulgu: diğer · açık · FU31 testinin adı (`DefaultRolePermissionTemplateTests.cs:375` "…is_exactly_the_outbound_read…") artık iki anahtarı doğruluyor ama tek anahtar diyor; paket FU31 testlerinde yalnız beklenen değer değişikliğine izin verdiği için bilgi notu
kritik-açık: 0
engelleyici-açık: 0
sonuç: UYGUN
