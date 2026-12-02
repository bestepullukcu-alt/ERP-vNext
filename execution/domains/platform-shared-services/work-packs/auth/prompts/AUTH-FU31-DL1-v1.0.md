@[.antigravity/agents/backend-architect.md]
WP: AUTH-FU31-DL1 · Prompt PSS-AUTH-FU31-DL1-P v1.0
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion · Expected HEAD: 3194abc667a7086105f5a4116d405999a6c27c96 · Worktree: /private/tmp/claude-501/-Users-alitufanoglu-ERP-vNext/4ae208ce-bd3d-4be2-8a41-adbda964c44c/scratchpad/wt/auth-fu31-dl1
Risk: HIGH · §9.1 sinyalleri: yetki, kiracı, silme, denetim
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md
İzinli yollar: services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRolePermissionRepository.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRoleAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRbacAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RbacAuditRecorder.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IAuthAuditService.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/AuthAuditService.cs, frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx, frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.tr.resx, frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingEntitlementGrantProfileTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProductAbbreviationPermissionOnboardingMongoTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProductLegalEntityScopePermissionOnboardingMongoTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProductIdentityLifecyclePermissionOnboardingMongoTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementSyncConsumerTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleAuditRecorderTests.cs, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleAuditEventNamingTests.cs, frontend/Diten.Web/Resources/SharedResource.en.resx, frontend/Diten.Web/Resources/SharedResource.tr.resx, frontend/Diten.Web/Resources/SharedResource.fr.resx, frontend/Diten.Web/Resources/SharedResource.es.resx, frontend/Diten.Web/Resources/SharedResource.zh.resx, frontend/Diten.Web/Resources/SharedResource.ar.resx, frontend/Diten.Web/Resources/SharedResource.ru.resx, frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml, frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml, frontend/Diten.Web/wwwroot/assets/js/Governance/UserRoleAssignments/index.js, frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml, frontend/Diten.Web/wwwroot/assets/js/Governance/Roles/index.js, frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, services/Diten.AuthService/src/Diten.AuthService.Persistence/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Infrastructure/DependencyInjection.cs, services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/**, services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleProvisioningService.cs, services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/FullCatalogPermissionGrantService.cs, services/Diten.AuthService/src/Diten.AuthService.Api/appsettings*, services/Diten.InventoryService/**, services/Diten.Platform/**, services/Diten.MdmService/**, gateway/**, frontend/Diten.Web/Views/Shared/_Layout.cshtml, frontend/Diten.Web.Tests/Warehouse/**, services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/UserAuditEventLabelGuardTests.cs
Kapsanan dilim: DL-1

Önce oku (sırayla):
1. execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md — DL-1 için bütün bölümler; özellikle Repo Scope, Runtime Constraints ("Depo eşitlemesinin sırası", "Yerel kesinlik"), Authorization Convention, Acceptance Criteria, Test Expectations, Teslim dilimleri
2. docs/records/decisions/2026-11/mod-0018-fu31-dl1-design-01.md — F-1 ve F-3 için bağlayıcı tasarım; pakete göre önceliklidir (yalnız F-1 ve F-3 konusunda)
3. docs/records/decisions/2026-11/mod-0018-fu31-decisions-05.md — beş bağlayıcı şart (F-1…F-5)
4. docs/records/decisions/2026-11/mod-0018-fu31-decisions-08.md — IAuthAuditService.cs ve AuthAuditService.cs için yalnız okuma eki
5. docs/records/decisions/2026-11/mod-0018-fu31-decisions-06.md — K-20 kapandı: _IndexL10n.cshtml yük satırı Platform izni kapsamında
6. docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md — Platform sahibinin dört şartı (AC-32)
7. docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md — denetim düzeyi: yerel kesin, merkezi en iyi çaba
8. docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md — K-2 / K-14 rol adları ve açıklamaları, K-17
9. docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md — MOD-0178 K-1 beş şartı
10. docs/records/reviews/MOD-0018-FU31/2026-11-11-07db3711.md — beşinci tur inceleme, bulgular F-1…F-5
11. AGENTS.md
12. .antigravity/rules/multi-tenancy.md
13. .antigravity/rules/security-jwt.md
14. .antigravity/rules/permission-key-standard.md
15. .antigravity/rules/localization-standard.md
16. .antigravity/rules/git-safety.md
17. .antigravity/rules/cross-module-change-consent.md
18. services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs — yazım-önce ve not_applied deseni (salt okunur)
19. services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/ProductAbbreviationPermissionOnboardingMongoTests.cs — sahipli Mongo test deseni

Sözleşme yüzeyleri:
- API: «**Yetkisiz aktör:** bu paket uç açmaz.» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:601)
- İzin: «`ViewerAutoGrantExcludedPermissions` (yeni, tek anahtar)» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:147)
- Test: «AC-12 (zorunlu) — Gerçek Mongo testi» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:716)
- Sabotaj: «Sabotaj (de): anahtar `EntitlementOnlyViewerPermissions`'tan çıkarılınca Viewer testi kırmızıya döner.» (execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md:705)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/mod-0018-fu31-dl1/DISCOVERY-02.txt@3194abc667a7086105f5a4116d405999a6c27c96 · sha256 ac568f297968ec9d3685258e93bae7920aaeea531e4f299b8b04d248dd01e63c
Keşif kararı 1: parent — kayıt satırı MOD-0018-FU31 bu işin kendi kimliğidir; bu iş paketin DL-1 dilimidir, yeni modül açılmaz
Keşif kararı 2: parent — paket MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion bu işin yetki paketidir (sha256 07db3711…, onaylı, S-115 dal onayı); ikinci ref bu işin işçi dalıdır
Keşif kararı 3: yeni — gateway 'warehouse' → 5067 InventoryService'in rota ailesidir; bu iş uç açmaz ve gateway'e dokunmaz
Keşif kararı 4: yeni — Q34 (MVP-6) Returns and Claims UI kapsam onayı, kapanmış; yalnız kelime benzerliği, bu işle yol paylaşmaz
Keşif kararı 5: yeni — Q399 (MVP-6) Returns'ün Q357 geçici izin genişlemesine tarihli bağımlılığı; supplychain.shipments.* anahtarlarıdır, warehouse.* değil; bu iş ona dokunmaz
Keşif kararı 6: yeni — Q416 (MVP-6) Loads'ın aynı Q357 bağımlılığı; aynı gerekçe, bu iş ona dokunmaz
Keşif kararı 7: parent — WMS-MVP5-DL4 MOD-0178 DL-4 outbound backend'idir; bu işin tüketicisidir (MOD-0178 AC-76), InventoryService'e dokunulmaz

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.AuthService (Domain, Application, Persistence) · Web yalnız rol adı / açıklaması ve Platform etiketi satırları · test projeleri services/Diten.AuthService/tests/Diten.AuthService.Application.Tests ve frontend/Diten.Web.Tests
- Aggregate / alanlar: entity değişmez; yeni saf profil PutawayPickingPackingEntitlementGrantProfile; üç kiracı sistem rolü (WarehouseSupervisor, ShippingPlanner, WarehouseOperator)
- Komut / sorgu listesi: yeni komut ve uç yok; eşitleme servisi yolları (GrantModuleAsync, GrantModuleWithKeysAsync, SyncTenantModulesAsync, SyncTenantModulesWithKeysAsync, RevokeModuleAsync)
- Neden kodları: yeni kod yok
- Doğrulayıcı kuralları: profilin K-3 küme kuralı ve tanım denetimi (paket Validation Rules)
- İzin anahtarları: yeni anahtar yok; 20 warehouse.* anahtarı paketin Authorization Convention tablosuna göre dağıtılır
- Response<T> ve CustomBaseController: değişmez (uç yok)
- Alt ajan yönlendirmesi: 7 dilli SharedResource satırları ve iki Platform etiketi satırı l10n-agent ile yazılır (çekirdek kural 4); JS köprüsü ve guard testi frontend-ui-ux kurallarına uyar

NE: MOD-0018-FU31 DL-1 — paketin Teslim dilimleri tablosundaki DL-1 satırı, tamamı: (1) DefaultRolePermissionTemplate: warehouse.outbound-shipments.read EntitlementOnlyViewerPermissions'a girer; yeni ViewerAutoGrantExcludedPermissions tam bu tek anahtardır ve SelectForRole Viewer dalı ile ürün profilinin Viewer planı onu dışlar; SelectFor onu okumaz. (2) Yeni saf PutawayPickingPackingEntitlementGrantProfile (Admin 20, Viewer 4, WarehouseSupervisor 20, ShippingPlanner 6, WarehouseOperator 7). (3) EntitlementPermissionSyncService depo yolu: katalog okuması, güvenli daraltma adımı, profil dalı, hak düşüşü sırası, hata biriktirme, modüle sınırlı rol çözümü, aynı adlı sistem dışı rol atlanır ve role_provisioning_skipped yazılır, CreateSystemRoleIfMissingAsync ve TryRemoveByIdAsync. (4) Yerel kesin denetim: RecordOnceAsync (iki arayüz, varsayılan gövdeli), tamamlama geçişi ve tasarım kaydı 01'in K-A…K-D kuralları; role_permission_retraction_not_applied yalnız yerel. (5) IAuthAuditService / AuthAuditService yalnız okuma üyeleri (kayıt 08). (6) 3 rolün 7 dilli adı ve açıklaması, üç ekran köprüsü. (7) Platform en/tr etiketi ve _IndexL10n.cshtml yük satırı. Kabul: AC-1…AC-17, AC-21…AC-32 ve tasarım kaydı 01'deki E-1…E-4, T-1, T-2, T-4 testleri.
NEDEN: MOD-0178 AC-76 (Q-10a): sevkiyat okuması alıcı / adres kişisel verisi taşır ve Viewer'a kendiliğinden gitmemelidir; depo işleri üç ayrılmış rolle verilir. Paket 2026-11-16'da MOD-0018 sahibinin «onayla» sözüyle onaylandı (beşinci tur KOŞULLU, 0 ENGEL); kayıt 05'in beş şartı bağlayıcıdır, F-1 tasarımı ve F-3 tasarım kaydı 01'de kapandı.
NASIL:
- Makine yükü: her dotnet build / test komutundan önce uptime koş; 1 dakikalık yük 12'den büyükse 60 saniye bekle ve yeniden ölç; 12'nin altına inmeden derleme başlatma. Testleri proje proje ve filtreyle koş; çözüm genelinde dotnet test yok.
- Önce taban çizgisi (değişiklik yapmadan): DOĞRULA 1'in filtresiyle Auth testleri ve DOĞRULA 4'ün Web filtresi; geçen / kalan / atlanan sayıları yaz. auth-app takımının tests/known-failures.tsv'de satırı yoktur; tabanda kırmızı varsa adıyla yaz.
- Sahipli Mongo: Mongo testleri DITEN_TEST_MONGOD=/opt/homebrew/bin/mongod ve DITEN_REQUIRE_OWNED_MONGO=1 ile koşar (services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Persistence/DisposableAuthMongoReplicaSet.cs); böylece test atlanmaz, mongod yoksa kırmızı verir. Uygulama portu 27017 yasak. Yeni gerçek Mongo testi veritabanı adı diten_auth_fu31_itest.
- Sıra (önerilen): (a) şablon + profil + birim testleri; (b) eşitleme yolu + RecordOnceAsync + okuma üyeleri; (c) tasarım kaydı 01 kuralları ve testleri; (d) gerçek Mongo testi; (e) Web köprüleri ve resx (l10n-agent); (f) Platform etiketi ve AC-32.
- Tasarım kaydı 01 bağlayıcıdır: kimlik ömür damgası (Id, AssignedAt milisaniye) ve nesil; silmeden önce eksik granted (recordedLate); K-C taraması ve K-D onarımı her koşunun sonunda, önce K-C sonra K-D; katalog istisnası; geri çekme yalnız IAuthAuditService.WriteOnceAsync ile, RoleAuditEvents.Operations'a eklenmez. Kanca kuralı: çökme kancası bütün koşuyu durdurur (modül başına hata yakalaması yutmamalı) ve her vakada ön koşul ayrıca iddia edilir.
- IAuthAuditService ve AuthAuditService'e yalnız okuma üyeleri eklenir (kayıt 08): varsayılan gövdeli, kiracı süzgeçli; yeni dizin, şema, DI değişikliği yok.
- Kurucu imzası değişirse yalnız paketin saydığı beş test yeri mekanik güncellenir.
- Sabotaj kuralı: her sabotaj üretim kodunu bozar, test sahtesini değil; geçici uygulanır, adı verilen test kırmızı görülür, geri alınır, yeşil görülür. Derleme hatası kırmızı sayılmaz.
- AC-16: kod kapısı S-115 dal onayıyla okunur: `python3 scripts/pack_approval.py check execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md --ref HEAD --deferred` → çıkış 0 (insan adımı modül PR'ında); çıktıyı rapora koy. Katı okuma (deferred olmadan) modül PR'ı birleşince ölçülür.
- Commit ve teslim: kendi dalında yerel commit(ler); push ve PR yok; bitince dur ve CT'ye dal adı, HEAD sha'sı ve test sonuçlarını bildir.
YAPMA:
- DL-2 (BaselineGrantRetraction, Q10a tanımı, Q358 koşucusu, barındırılan servis) — ayrı dilim.
- İzinli yollar dışında dosya; özellikle DataSeeder, FullCatalogPermissionGrantService, RoleProvisioningService, DependencyInjection dosyaları, appsettings, token üretimi, kullanıcı-rol ve rol-izin işleyicileri (FU29 alanı), InventoryService, Platform servisi, gateway.
- Yeni izin anahtarı, uç, rota, dizin, koleksiyon ya da şema; RoleAuditEvents.Operations'a role_provisioning_skipped dışında olay.
- Mevcut testlerin beklenen değerlerini kendi kodunu geçirmek için değiştirmek (paketin saydığı ölçülen değişiklikler hariç: tam liste 42→43 ve yazıcı envanteri satırları).
- Push, PR, merge, dal değiştirme, stash, reset, rebase, force.
DOĞRULA: (komutlar worktree kökünde; her dotnet komutundan önce uptime; Mongo testleri NASIL'daki iki değişkenle)
1. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --filter "FullyQualifiedName~Roles|FullyQualifiedName~Operational|FullyQualifiedName~Authorization|FullyQualifiedName~Users.UserAuditEventLabelGuardTests" --logger "trx;LogFileName=fu31-dl1-auth.trx" → 0 failed; NotExecuted 0 (Mongo testleri atlanmadı); sayı = taban + yeni testler.
2. dotnet test services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Diten.AuthService.Application.Tests.csproj -c Debug --logger "trx;LogFileName=fu31-dl1-auth-full.trx" → tam takım; tabandaki kırmızılar dışında yeni kırmızı yok (adıyla karşılaştır).
3. dotnet build services/Diten.AuthService/src/Diten.AuthService.Api/Diten.AuthService.Api.csproj -c Release → 0 hata.
4. dotnet build frontend/Diten.Web/Diten.Web.csproj -c Debug → 0 hata; dotnet test frontend/Diten.Web.Tests/Diten.Web.Tests.csproj -c Debug --filter "FullyQualifiedName~Governance" → 0 failed.
5. AC başına kanıt: AC-1…AC-17, AC-21…AC-32 için test adı ve sonucu; E-1…E-4, T-1, T-2, T-4 ve iki sabitleme testi için test adı ve sonucu.
Sabotajlar (her biri geçici; kırmızı test adlarını raporla):
6. Paketin her AC'sindeki sabotaj (AC-1…AC-15, AC-21…AC-32; AC-16 ve AC-17 süreç kanıtıdır) — "boz, kırmızı, geri koy, yeşil".
7. Tasarım kaydı 01'in sabotajları: E-1…E-4, T-1, T-2, T-4 ve sabitleme testleri.
8. Kayıt 05 F-2: AC-31 (1)–(2) sabotajları ölçülen davranışın bulunduğu yerde (fırlatan sahte forwarder, RoleAuditRecorderTests.cs:56-68 deseni) ve her biri kırmızı.
9. git diff --check temiz; git diff --name-only 3194abc667a7086105f5a4116d405999a6c27c96..HEAD yalnız İzinli yolları gösterir (AC-17); git diff --unified=0 3194abc667a7086105f5a4116d405999a6c27c96 -- frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.tr.resx frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml çıktısında '-' satırı yok (AC-32 (1)).
Durma koşulları:
- Worktree HEAD Expected HEAD'den farklı, dal farklı ya da başlangıçta kirli dosya → DUR.
- Tabanda DOĞRULA 1 filtresinde kırmızı → değişiklik yapmadan DUR ve adıyla raporla.
- İş İzinli yolların dışında değişiklik gerektiriyorsa → DUR ve adıyla raporla (XMC-001; kayıt 08 dışındaki Auth dosyaları da buna girer).
- Paket ile tasarım kaydı 01 ya da kod arasında çözülmeyen çelişki → DUR.
- Bir sabotaj adı verilen testi kırmızı yapmıyorsa ya da geri alma sonrası yeşile dönmüyorsa → DUR ve raporla.
- Değişiklik sonrası paketin saymadığı mevcut bir test kırılırsa → testi düzeltmeden DUR ve adıyla raporla.
- Mongo testleri atlanıyorsa ya da sahipli mongod başlamıyorsa → DUR.
- 1 dakikalık yük 15 dakika boyunca 12'nin altına inmiyorsa → DUR ve uptime çıktılarıyla raporla.
- Commit dışında push, PR, merge gerekirse → DUR.
Rapor formatı: SOP §22 yapılandırılmış rapor (Agent Verdict · Branch / HEAD · Worktree status · Changed files · Contract flow · Failure paths · Tests (taban ve son sayılar) · Persistence evidence (gerçek Mongo koştu, atlanmadı) · Security/RBAC/Tenant evidence · Sabotaj başına kırmızı test adı · AC başına durum · Tasarım kaydı 01 vakaları · pack_approval check --deferred çıktısı). Açık kayıt: F-4 (geriye dönük recordedLate) ve F-5 (metin) kabul kaydında hizalanır; MOD-0178 sabotaj harfleri (de), (dx), (df) aynen anılır.
