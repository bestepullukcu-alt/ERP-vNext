---
id: MOD-0018-FU31
name: Warehouse Outbound Shipment Read Viewer Exclusion
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-11-11
target: TBD
form_field_count: 0
parent: MOD-0018
consumer_module: MOD-0178
---

# MOD-0018-FU31 — Warehouse Outbound Shipment Read Viewer Exclusion

> **`status: ready-for-dev` yalnız inceleme içindir, kod izni değildir.** Bu alan yalnız bağımsız inceleme ZIP'inin kurulmasını
> sağlar; kod için CT-APR-01 onay satırı şarttır (`python3 scripts/pack_approval.py check <paket>` onaylı, çıkış 0).
>
> **Kod izni değildir.** Bu paket izin kataloğu, rol, hak, rol üyeliği, hak eşitlemesi, token, manifest, gezinme,
> yapılandırma ya da kiracı verisi değiştirmez. Onay satırı yok. Kod üç şart birlikte sağlanınca yazılır: (1) bu paket
> `approved` / `ready-for-dev` ve CT-APR-01 onay satırı main'de; (2) Açık kararlar K-1, K-2, K-3, K-4 ve K-5 kapalı; (3) kayıt
> satırı `MOD-0018-FU31` main'de (K-10). `branch` alanı paket metninin dalıdır. Kod dalı dilimde ayrıca açılır (öneri
> `feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion`).
>
> **Kaynak ve XMC-001.** İş MOD-0178'den gelir (Putaway / Picking / Packing, domain `supply-chain-execution`, servis
> `Diten.InventoryService`). MOD-0178 r25 onaylıdır: `execution/approvals/approvals.tsv` satır 62 (origin/main), paket sha256
> `b24ff825…16de4`, `approve`, `HIGH`, 2026-11-02. MOD-0178 §7 satır 605 bu değişikliği "başka modülün dosyası, ayrı WP" diye
> yazar. WP'nin sahibi MOD-0018 sahibidir. XMC-001 iznini MOD-0178 sahibi 2026-11-02'de bu WP'ye vermiştir (MOD-0178 §7 satır 605,
> §19.5 satır 2914-2915). İzin ayrı bir karar dosyasında yazılı değildir (Açık kararlar K-13).
>
> **DCP-002 kimlik notu.** Ön kontrol bu paket yazılmadan hemen önce yeniden koşuldu (2026-11-11, HEAD `549519bca`):
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU31 --name "Warehouse Outbound Shipment Read Viewer
> Exclusion" --parent MOD-0018` → `OK  MOD-0018-FU31: proven against Blueprint/registry.` (çıkış 0). Keşif (`--discover "warehouse
> outbound shipments viewer permission"`) CT tarafından koşuldu, bu oturumda yeniden koşulmadı. CT'nin raporuna göre iki gateway
> bulgusu var (`permissions` → 5056, `warehouse` → 5067). İkisi de üretici-tüketici ilişkisidir, mükerrer iş değildir. Rapor sha256
> `85291e6a38e9bd05…`. `MOD-0018-FU30`'a kadar olan kimlikler doludur. Kayıtta (`execution/registries/module-id-registry.md`)
> `MOD-0018-FU31` satırı yok (`grep -n "MOD-0018-FU3"` → 0 satır). Doğrulayıcı ana MOD'un FU'sunu satırsız da kabul ediyor
> (FU30 U-8 ile aynı).
>
> **Golden Reference kararı (Slim / Compact).** İkisi de değil. Bu FU arka uç yetki işidir ve rol görünen adlarının kaynak
> girişlerini ekler. Yeni sayfa, DataTable, form ya da ön yüz rotası yok. Sayılacak form alanı olmadığı için alan sayımı kuralı
> (≤ 8 slim, > 8 compact) uygulanmaz: `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir (FU20 / FU30
> deseni). `data_mode` yazılmadı, çünkü liste ekranı yok. Dokunulan kayıtlar mevcut `Role` ve `RolePermission`'dır. İkisi de
> kiracıya aittir ve `EntityBase` üzerinde durur (`Role.cs:3`, `RolePermission.cs:3`). `Permission` katalog satırı geneldir
> (`Permission.cs:18`, `GlobalEntityBase`) ve bu paket onu değiştirmez.
>
> **Ölçüm tabanı.** Çalışma ağacı HEAD `549519bca`, origin/main `084971b1e`. Dal main'in 283 commit gerisinde, 34 commit önünde.
> `git diff --stat HEAD origin/main -- services/Diten.AuthService` boştur. Bu yüzden Auth satır numaraları iki uçta aynıdır.
> InventoryService ve MOD-0178 paketi bu dalda eskidir. Onlar `git show origin/main:<yol>` ile okundu. Aksi yazılmadıkça her
> `dosya:satır` bu iki kaynaktan numaralı okumayla ya da `grep -n` ile alındı.

## Module Summary

Bu FU, MOD-0178'in kişisel veri okumasını Auth'ta kapatır. `warehouse.outbound-shipments.read` anahtarı outbound kaydının alıcı
adını ve adresini (`ShipTo`) okutur. MOD-0178 sahibinin kararı Q-10a'ya göre (2026-11-02) bu anahtar varsayılan Görüntüleyici
(Viewer) rolüne otomatik gitmez (MOD-0178 §14.2 satır 2095-2097).

| | Kapsam | Dilim |
|---|---|---|
| a | Anahtar `EntitlementOnlyViewerPermissions` listesine girer; varsayılan Viewer şablonu onu artık vermez (yol 1) | DL-1 |
| b | `PUTAWAY-PICKING-PACKING` modül hakkı için saf hak profili: Admin bütün anahtarlar, Viewer `read` anahtarları eksi bu anahtar (yol 2) | DL-1 |
| c | Profilin 3 ayrılmış sistem rolü: `WarehouseSupervisor`, `ShippingPlanner`, `WarehouseOperator` | DL-1 |
| d | Elle yapılmış (`Manual`) atama eşitlemede korunur; Viewer'daki eski `Module` kaynaklı atama eşitlemede kalkar | DL-1 |
| e | 3 rolün görünen adı, 7 dilde (en, tr, fr, es, zh, ar, ru) | DL-1 |

**Bugünkü kod (ölçüm).** Viewer bu anahtarı iki yoldan alır. MOD-0178 §14.2 de bu iki yolu yazar (satır 2098-2107):

1. **Rol şablonu.** `DefaultRolePermissionTemplate.SelectFor` Viewer dalı kiracı kapsamlı her `read` eylemli anahtarı verir. Dışarıda
   yalnız `TenantSelfServicePermissions` ve `EntitlementOnlyViewerPermissions` kalır (`DefaultRolePermissionTemplate.cs:207-213`).
   Şablon bir rolü yalnız o rolü yaratan çağrıda doldurur (`DefaultRoleProvisioningRule.cs:26-27`, `RoleProvisioningService.cs:44-59`).
   Hak `System` kaynaklıdır (`RoleProvisioningService.cs:82-83`).
2. **Modül hakkı eşitlemesi.** Genel döngü Admin'e modülün bütün anahtarlarını, Viewer'a `read` eylemli olanları verir
   (`EntitlementPermissionSyncService.cs:338-370`, `SelectForRole` `:572-580`). Bu döngü yalnız ekler, geri almaz (`:356-364`).

**Kullanıcı:** Kiracı yöneticisi, depo modülü hakkı açılınca üç hazır rolü rol ekranlarında kendi dilinde görür ve kişilere elle
verir. Görüntüleyici depo listelerini (yerleştirme, lokasyon rolü, toplama, koli) görür ama outbound alıcı bilgisini görmez.
Yönetici bu anahtarı istediği başka bir role elle bağlayabilir.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- `warehouse.outbound-shipments.read`'in `EntitlementOnlyViewerPermissions` listesine girmesi.
- `putaway-picking-packing` modül kodu için tam küme doğrulamalı, saf (kalıcılık yazmayan) hak profili ve 3 ayrılmış sistem rol
  şablonu.
- Profilin mevcut eşitleme yoluna bağlanması: kiracı + kaynak modül sınırlı, idempotent hak verme ve geri alma. Kullanıcıya otomatik
  rol üyeliği yok.
- 3 rolün `SharedResource` görünen adı (7 dil) ve mevcut `RoleNames` köprülerine girişleri.

**MOD-0178 sahibinin (değişmez, bu paket dokunmaz):**

- Anahtarların beyanı: `PutawayPickingPackingManifestProvider.cs` (origin/main, 135 satır) ve `WarehousePermissions.cs` (80 satır).
- Uçlarda `[HasPermission]` zorlaması, pick / koli cevaplarında `shipTo` olmaması (AC-76 (e)) ve AC-34 operatör akışı.

**Kapsam dışı:**

- `services/Diten.InventoryService/**`, Platform modül kataloğu, kiracı hakkı kayıtları, Gateway, yeni ekran, gezinme, sayfa yardımı.
- MVP-6 anahtarı `supplychain.shipments.read`'in herhangi bir role verilmesi (K-7).
- Viewer'da şablondan gelen `System` kaynaklı eski atamaların temizlenmesi (K-4).
- Rol üyeliği ataması, token içeriği, Production / Staging işlemleri, hak eşitlemesinin elle çalıştırılması.
- FU27 (Hazine), FU29 (rol atama önce-yaz denetimi) ve FU30 (Etiketleme) kapsamları. Bu paket onların dosyalarına yalnız aşağıdaki
  Repo Scope satırlarıyla dokunur. Sıra Dependencies'tedir.

## Owned Objects

| Nesne | Sahip | Kesin değişmez |
|---|---|---|
| `EntitlementOnlyViewerPermissions` içinde `warehouse.outbound-shipments.read` | Auth (`DefaultRolePermissionTemplate`) | Varsayılan Viewer şablonu bu anahtarı hiçbir kiracıda vermez; öbür `warehouse.*.read` anahtarları şablonda kalır |
| `PutawayPickingPackingEntitlementGrantProfile` | Auth `Application/Common/Services` | Saf eşleme; `ModuleCode = "putaway-picking-packing"`; bilinen anahtar kümesi (K-3) dışında `warehouse.` önekli anahtar → mutasyondan önce ret |
| 3 ayrılmış sistem rolü | Auth, kiracı başına sistem rolü | Authorization Convention tablosundaki tam küme; kullanıcı ataması otomatik değil |
| Admin / Viewer depo varsayılanı | Auth hak profili | Admin: modülün beyan ettiği bütün anahtarlar; Viewer: `read` eylemli olanlar eksi `warehouse.outbound-shipments.read` |
| Modül kaynaklı haklar | Auth | Kiracı sınırlı; `GrantSource = Module`; `SourceModuleCode = putaway-picking-packing` |
| 3 `RoleName_{RoleName}` kaynak anahtarı × 7 dil | Web `SharedResource` | İngilizce dışı değer `en` ile aynı olamaz |

**Yazma komutu yok. Sorgu, uç, DTO, ön yüz rotası yok.** Yeni kalıcı varlık yok. Mevcut `Permission`, `Role`, `RolePermission`,
`UserRole` ve kiracı hakkı modelleri kullanılır.

## Entity Fields

Yeni varlık yok. Mevcut alanların bu paketteki değerleri:

| Nesne / alan | Değer ya da kural |
|---|---|
| `Permission.Key` | Authorization Convention tablosundaki anahtarlardan biri; küçük harf, noktalı, 3 parça (PKS-001 §1) |
| `Permission.Module` | `putaway-picking-packing`. Manifest değeri büyük harftir (`PutawayPickingPackingManifestProvider.cs:26`). Auth katalog ucu küçük harfe çevirir (`InternalPermissionsController.cs:74`). Eşitleme kodu aynı biçime normalleştirir (`ModulePermissionResolver.cs:50-51`: trim + küçük harf) |
| `Permission.Resource` / `.Action` | `PermissionKeyParser` ayrımı: ör. `warehouse.outbound-shipments.read` → kaynak `outbound-shipments`, eylem `read` |
| `Permission.Scope` | `Tenant` |
| `Role.Name` | 3 ayrılmış ad; kiracı sistem rolü (`IsSystem = true`); aynı adlı sistem dışı rol → çakışma, hiçbir rol / hak yazılmaz |
| `Role.DisplayName` / `.Description` | Saklı değer İngilizce (FU20 deseni, `ProductAbbreviationEntitlementGrantProfile.cs:39-61`); ekran sistem rolünde kaynak eşlemesini gösterir |
| `RolePermission.TenantId` | Eşitleme çağrısının `tenantId`'si; sabit ya da varsayılan kiracı yok |
| `RolePermission.GrantSource` | Atama kaynağı alanı (`RolePermission.cs:34-35`): `System`, `Manual`, `Module`. Profil yalnız `Module` yazar ve yalnız `Module` siler |
| `RolePermission.SourceModuleCode` | `putaway-picking-packing` (`RolePermission.cs:37-38`) |

## Repo Scope

Bu planlama görevi yalnız bu paketi yazar. Sonraki, ayrı onaylı teslim aşağıdaki **joker içermeyen** listeyle sınırlıdır.
"yeni" yazılmayan dosya mevcuttur.

**Auth (MOD-0018 sahibi alanı):**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` —
  `EntitlementOnlyViewerPermissions` (`:120-168`, bugün 42 anahtar) bir satır ve gerekçe yorumu.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` —
  **yeni**; saf profil (desen `ProductAbbreviationEntitlementGrantProfile.cs:7-89`, tanım denetimi deseni
  `ProductLegalEntityScopeEntitlementGrantProfile.cs:75-98`).
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — rol listesi
  `ReconciliationRoleNames` (`:96-110`); tanımlayıcı denetimi `GrantModuleWithKeysAsync` (`:173-197`, `:207-210`, `:236-257`,
  `:263-275`); `GrantPermissionsToRolesAsync` profil dalı (`:303-336`); `RevokeModuleAsync` ayrılmış roller (`:383-396`);
  `ReconcileSpecialProfilesAsync` plan kurulumu (`:646-722`); `ResolveDedicatedRolesAsync` şablon listesi (`:804-822`);
  `IsCompositeSpecialModule` (`:922-926`).

**Auth testleri:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs` (tam liste testi
  `:186-337`).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingEntitlementGrantProfileTests.cs` — **yeni**.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs` —
  **yeni**; sabit veritabanı `diten_auth_fu31_itest`; ayrı sahipli loopback Mongo; uygulama portu 27017 yasak (FU20 deseni
  `ProductAbbreviationPermissionOnboardingMongoTests.cs:22`, `:202-212`).
- Salt okunur gerileme: `ProductAbbreviationEntitlementGrantProfileTests.cs`, `ProductLegalEntityScopeEntitlementGrantProfileTests.cs`,
  `ProductIdentityLifecycleEntitlementGrantProfileTests.cs`, üç `*PermissionOnboardingMongoTests.cs`, `EntitlementSyncConsumerTests.cs`,
  `RoleProvisioningServiceTests.cs` (aynı klasör).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — **değişmemesi beklenir** (Runtime Constraints "Mimari sabit testler"). Yalnız teslim yeni bir yazma çağrısı eklemek zorunda
  kalırsa `:413-415` satırları ölçülen sayıyla ve gerekçeyle güncellenir.

**Web (rol görünen adları; FU30 / FU27 D79/9 deseni):**

- `frontend/Diten.Web/Resources/SharedResource.en.resx`, `SharedResource.tr.resx`, `SharedResource.fr.resx`, `SharedResource.es.resx`,
  `SharedResource.zh.resx`, `SharedResource.ar.resx`, `SharedResource.ru.resx` — her birine 3 `RoleName_{RoleName}` satırı (bugünkü
  dört satırın yanına; en dosyasında `:567-570`; yedi dosyada `grep -c RoleName_` → 4).
- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` (`RoleNames` sözlüğü `:152-158`) ve
  `frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml` (`:32-38`) — 3 giriş.
- `frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml` ve `frontend/Diten.Web/wwwroot/assets/js/Governance/Roles/index.js` —
  **yalnız K-8'de "FU31 ekler" seçilirse.** Bugün Roller ekranında köprü yok (`grep -n RoleNames` iki dosyada 0 satır).
- `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs` — **yeni**; beklenen rol adı kümesini üretim profilinin
  kaynak dosyasından okur (desen `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs`).

**Neden genişletildi:** CT iletisindeki liste yalnız Auth dosyalarını sayıyordu. Profil dosyası ve iki test sınıfı FU20 / FU30
deseninin zorunlu parçasıdır. Gerçek Mongo testi kanıt seviyesi E4 için gerekir. Web dosyaları gerekir, çünkü üç yeni rol kiracı
ekranlarında görünür (`Layout = "_LayoutTenantShell"`: `Views/Governance/Roles/Index.cshtml:8`, `RoleAssignments/Index.cshtml:8`,
`UserRoleAssignments/Index.cshtml:7`). Çekirdek kural 4 de kiracı ekranında 7 dil ister.

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, Blueprint çalışma kitapları, DCP'ler, backlog.
- `execution/registries/module-id-registry.md`, `execution/approvals/**`, `execution/domains/platform-shared-services/domain-config.md`
  — bu görevde. Kayıt satırı ayrı değişiklikle yazılır (Ready-for-dev Checklist).
- Bütün öteki paketler; özellikle MOD-0178, MOD-0018-FU27 (iki dosya), MOD-0018-FU29, MOD-0018-FU30 ve `docs/records/**`.
- Repo Scope dışındaki bütün Auth dosyaları: token üretimi / yenileme, kullanıcı-rol ve rol-izin işleyicileri (FU29 alanı),
  `DataSeeder.cs`, `FullCatalogPermissionGrantService.cs`, `RoleProvisioningService.cs`, `BaselineGrantRetraction.cs`,
  `Q358ShipmentGrantRetraction.cs`, `Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs`,
  `Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs`, `Persistence/DependencyInjection.cs` (`AddPersistence`
  parmak izi), öteki profil dosyaları, `appsettings*`, gizli bilgiler.
- `services/Diten.InventoryService/**` (MOD-0178 manifesti ve `WarehousePermissions.cs` dahil), `services/Diten.Platform/**`,
  `services/Diten.MdmService/**`, `gateway/**` (`ocelot.json` yalnız `integration-agent`).
- `frontend/**` — Repo Scope'taki Web dosyaları dışında; o dosyalarda yalnız rol görünen adı satırları. `_Layout.cshtml` donuk.
  `frontend/Diten.Web.Tests/Warehouse/**` (MOD-0178'in testleri) değişmez.
- Katalog / hak eşitlemesi çalıştırma, rol üyeliği, kiracı verisi, Production / Staging.

## Dependencies

| Bağımlılık | Durum (ölçüm 2026-11-11) | Etki |
|---|---|---|
| Ana MOD `MOD-0018`; FU13 token / önbellek sınırlı bayatlık | var | Haklar token yenileme ya da yeni girişle görünür (K-6) |
| MOD-0178 r25 | onaylı (`approvals.tsv` satır 62, origin/main, 2026-11-02, HIGH, sha256 `b24ff825…`) | Kaynak sözleşme: §14.2 (satır 2068-2124), §14.3 (satır 2126-2138), AC-76 (satır 2253), sabotajlar (de) / (dx) / (df) (satır 2410-2413) |
| MOD-0178 anahtar beyanı | var: manifest `PUTAWAY-PICKING-PACKING` (`PutawayPickingPackingManifestProvider.cs:26`) 20 anahtar bildirir, hepsi sayfa ya da eylem anahtarı, `ApiPermissions: []` (`:134`); `WarehousePermissions.Implemented` = S1 (9) + Dl4 (2) + Dl5 (9) = 20 (`WarehousePermissions.cs:56-79`) | Profil bu kümeyle çalışır. S3 anahtarları (`exceptions.read`, `activity.read`, `integration-monitor.read`) kodda yok (K-3) |
| MOD-0178 DL-4 kabul kapısı | MOD-0178 §23 satır 3136: "kabul kapısı AuthService Viewer dışlaması"; §7 satır 605 | Bu paketin DL-1 kodu main'de = MOD-0178 DL-4'ün AC-76 kabulü ölçülebilir. MOD-0178 tarafı bekler |
| Anahtarın main'e girişi | `warehouse.outbound-shipments.read` manifestte `9d7bab02b`'den beri (MOD-0178 DL-2, commit tarihi 2026-10-31); ilk warehouse manifesti `c5ffb454c` (2026-10-29) | O tarihten sonra hakkı açılan kiracıların Viewer'ında `Module` kaynaklı atama olabilir; o tarihten sonra Viewer rolü yaratılan kiracılarda `System` kaynaklı atama olabilir. Canlı veri okunmadı (K-4, K-5) |
| `EntitlementOnlyViewerPermissions` | 42 anahtar (`DefaultRolePermissionTemplate.cs:120-168`); tam liste testi `DefaultRolePermissionTemplateTests.cs:186-337` | +1 → 43. FU27 / FU30 aynı listeye ekler; sayı kod anında yeniden ölçülür |
| MOD-0018-FU30 (Etiketleme) | `draft`, kodu yok | Aynı Auth dosyaları, aynı `SharedResource` dosyaları ve köprüler. Önce birleşen kazanır, öteki yeniden tabanlanır |
| MOD-0018-FU27 (Hazine) | `draft`, kodu yok (`MOD-0018-FU27-treasury-permission-onboarding.md` main'de; `…-finance-treasury-contract-…` bu dalda izlenmeyen dosya) | Aynı Auth dosyaları ve köprüler; aynı kural |
| MOD-0018-FU29 (rol atama önce-yaz denetimi) | `ready-for-dev`; onay satırı bu kule dalında (`approvals.tsv` satır 60, `549519bca`, `--deferred`), origin/main'de yok; kodu yok | Anlam çakışması yok: FU29 hak eşitlemesini "sistem yolu" diye kapsam dışı tutar (FU29 paketi satır 164). Dosya çakışması: `UserRoleAssignments/_IndexL10n.cshtml` (FU29 DL-1 hata kodları; bu paket `RoleNames` girişleri). Bu paketin elle atama testleri işleyiciden değil depodan kurulur; FU29 işleyici değişikliği onları etkilemez |
| Auth denetim defteri | `auth-kullanici-iletimi` `b`; `auth-gunlugu` ve `auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:10-14`) | Bu paket yazma komutu eklemez; defter değişmez (Audited Events) |
| Bağımlı (başka modülün) anahtarı | `supplychain.shipments.read` sevk eşitlemesi için gerekir (MOD-0178 §14.2 satır 2091-2093; yoksa 403 `WMS_DISPATCH_READ_FORBIDDEN`) | Bu paket vermez (K-7) |

## Runtime Constraints

**Modül kodu ve profil seçimi.**

- Manifest kodu `PUTAWAY-PICKING-PACKING` (büyük harf). Eşitleme kodu normalleştirir: `putaway-picking-packing`
  (`ModulePermissionResolver.cs:50-51`). Katalogdaki `Permission.Module` aynı değerdir (`InternalPermissionsController.cs:74`). Profilin
  `ModuleCode` sabiti normalleştirilmiş değerdir. Karşılaştırma büyük / küçük harf duyarsızdır (FU20 `AppliesTo` deseni).
- Modül kodu `DefaultRolePermissionTemplate.AdminModules` listesinde değildir (`:66`: `access-governance`, `legal-entity`,
  `crm-account`, `crm-contact`, `esign`). Bu yüzden hak olmayan kiracının Admin'i depo anahtarı almaz. Bu değişmez.
- Profil iki giriş yolundan da tetiklenir: `GrantModuleAsync` (katalogdan modüle göre, `:132-149`) ve `GrantModuleWithKeysAsync`
  (manifest anahtar kümesiyle, `:151-278`). İkisi de `GrantPermissionsToRolesAsync`'e iner (`:148`, `:277`); profil dalı oradadır
  (`:303-336`).
- Profil sırası (FU22 deseni): (1) kod ve anahtarlar normalleştirilir; boş ya da yinelenen tanımlayıcı → ret (`:179-184` deseni);
  (2) `warehouse.` önekli küme bilinen kümenin alt kümesi ve çekirdek 20 anahtarın üst kümesi olmalı (K-3), değilse mutasyondan
  **önce** hata, eksik ve fazla anahtarlar adlarıyla; (3) etkin katalog tanımları aynı denetimden geçer (`Scope = Tenant`,
  `Module = putaway-picking-packing`, kaynak / eylem `PermissionKeyParser` ile); (4) 3 rol adı çakışma için önceden denetlenir;
  (5) Admin, Viewer ve 3 rol için istenen küme kurulur; (6) yalnız eşleşen kiracı + `Module` + `putaway-picking-packing` satırları
  eklenir ya da silinir. `Manual`, `System`, başka modül ve başka kiracı satırları korunur (`:734-742` süzgeci).
- **Ad çakışması ön denetimi modüle sınırlıdır.** Bugün `ResolveDedicatedRolesAsync` bütün şablonları her çağrıda denetler
  (`:804-835`). Depo şablonları aynı listeye düz eklenirse, `WarehouseSupervisor` adlı sistem dışı rolü olan bir kiracıda ürün modülü
  eşitlemesi de durur. Öneri: liste çağrıyı yapan modülün profillerinden kurulur. Ürün ve depo birbirinin adını denetlemez (AC-9).
- **Ürün yolunun son dalı.** `ReconcileSpecialProfilesAsync` ABB ve kapsam şablonu olmayan her ayrılmış rolü yaşam döngüsü
  şablonunda `.Single` ile arar (`:704-705`). Depo rolleri o dala düşerse istisna fırlar. Depo planı ondan önce ayrılır.
- `IsCompositeSpecialModule` (`:922-926`) depo kodunu da içerir. Böylece kural yolu (`SyncTenantModulesAsync`, `:457-460`) profil
  hatasını yutmaz, yeniden fırlatır.
- `RevokeModuleAsync` depo kodunda 3 rolü de (`createMissing: false`) toplar. `ReconciliationRoleNames` 3 adı içerir. Yoksa hak
  düşünce bu rollerdeki `Module` satırları kalır.

**Varsayılan roller ve geriye dönük etki.**

- Viewer şablonu (yol 1): anahtar `EntitlementOnlyViewerPermissions`'a girer. Yalnız **bundan sonra yaratılan** Viewer rolleri etkilenir
  (`DefaultRoleProvisioningRule.cs:26-27`: şablon yalnız rolü yaratan çağrıda). Var olan Viewer rollerindeki `System` kaynaklı atama
  bu paketle kalkmaz (K-4).
- Hak eşitlemesi (yol 2): profil Viewer'ın istenen kümesinden anahtarı çıkarır. Viewer'da `Module` + `putaway-picking-packing`
  kaynaklı eski atama, o kiracı için eşitleme **bir sonraki kez** koşunca kalkar (`:734-748`). Eşitlemeyi şu olaylar tetikler:
  hak eklendi / açıldı / kapandı / süresi değişti / ayrıcalık kaldırıldı / abonelik değişti (`EntitlementSyncConsumer.cs:49-59`)
  ve kiracı yöneticisi daveti (`InternalEventsController.cs:282-301`). Olay gelmeyen kiracıda eski atama kalır (K-5).
- Elle atama (kural 4): profil `Manual` satırı silmez ve yeniden yazmaz (`:735` süzgeci, `:752` "zaten var" dalı). Anahtar bir
  başka role ya da Viewer'ın kendisine elle bağlanmışsa durur.
- **Bilinen davranış (K-12):** Viewer'da `Module` kaynaklı atama dururken yönetici aynı anahtarı Viewer'a elle bağlamak isterse cevap
  409 `PermissionAlreadyGranted` olur ve `Manual` satırı yazılmaz (`AssignPermissionCommandHandler.cs:71-77`, `:100-101`). Eşitleme
  sonra `Module` satırını siler. Yönetici bağlamayı yeniden yapmalıdır.
- Ayrılmış roller sistem rolüdür. Yöneticinin bu rollerden sildiği `Module` satırı bir sonraki eşitlemede geri gelir (FU20 davranışı).
  Yöneticinin bu rollere elle eklediği satır (`Manual`) kalır.
- **Silme biçimi (ölçüm, değişmez):** `RemoveByIdAsync` satırı fiziksel siler (`RolePermissionRepository.cs:102-109`,
  `DeleteOneAsync`). Bu bugünkü eşitleme davranışıdır; bu paket değiştirmez (Follow-up Items).

**Token.** Eşitleme rol atama sürümünü artırmaz (`EntitlementPermissionSyncService.cs` içinde `IncrementAsync` yok; sürümü artıranlar
yalnız işleyiciler ve `Q358ShipmentGrantRetractionRunner`). Viewer'ın elindeki token anahtarı süresi bitene ya da yenilenene kadar
taşır. Erişim token'ı ömrü 120 dakikadır (`appsettings.json:49`). Karar K-6.

**Kiracı.** Profil kiracıyı yalnız eşitleme çağrısının `tenantId`'sinden alır. Roller `GetByNameAndTenantAsync(ad, tenantId)` ile
okunur; silme `Id + TenantId` ile süzülür (`RolePermissionRepository.cs:104-106`). Sabit ya da varsayılan kiracı yok. Başka kiracının
rol / hak satırı okunmaz, yazılmaz, silinmez.

**Platform kiracısı.** `00000000-0000-0000-0000-000000000001` hem platform hesaplarının alanı hem varsayılan iş kiracısıdır
(`PlatformSystemTenant.cs:8-16`). Hakkı varsa profil orada da her kiracıdaki gibi çalışır. SuperAdmin tam katalog yolu
(`FullCatalogPermissionGrantService.cs:12-15`) bu anahtarı SuperAdmin'e vermeye devam eder. SuperAdmin Viewer değildir; Q-10a onu
kapsamaz. Bu kiracının Viewer rolü tohumla yaratıldığı için şablondan depo anahtarı almamış olmalıdır (çıkarım; canlı veri okunmadı).

**Mimari sabit testler (ölçüm).**

- `AddPersistence` parmak izi: `ProductIdentityEntitlementReconciliationCommandContractTests.cs:668-682` `AddPersistence` gövdesinin
  özetini sabitler (`C0687A38…9C03`). Bu paket `Persistence/DependencyInjection.cs`'e dokunmaz; profil statik sınıftır, DI kaydı
  yoktur. Test değişmeden yeşil kalır. K-4 (b) seçilirse bile geri alma servisi `Infrastructure/DependencyInjection.cs:90`'da
  kayıtlıdır, `AddPersistence`'ta değil.
- Yazıcı envanteri: aynı dosya `:121` `EntitlementPermissionSyncService.cs` için `_rolePermissions.AssignAsync|2`,
  `_rolePermissions.RemoveByIdAsync|2`, `_roles.UpsertSystemRoleAsync|1` satırlarını sabitler (`:413-415`). Öneri: depo planı
  mevcut plan döngüsünü (`:724-761`) ve `ResolveDedicatedRolesAsync`'i kullanır; yeni yazma çağrısı eklenmez, sayılar değişmez.
  Yeni bir çağrı zorunlu olursa satırlar ölçülen sayıyla güncellenir ve gerekçe teslim kaydına yazılır.
- Kaynak dosya özeti (`:828-845` `RuntimeSources`) her koşuda yeniden hesaplanır, sabitlenmez. `EntitlementPermissionSyncService.cs`
  değişikliği onu kırmaz.
- Hata kodu: bu paket kullanıcıya dönen yeni hata kodu eklemez. Profil hataları eşitleme içinde `InvalidOperationException`'dır,
  olay yeniden denenir. `RoleErrorCodeContractTests` etkilenmez. Kod eklenirse o testin desenine uyulur (Auth sabiti → ekran
  `ERROR_CODE_KEYS` → `_IndexL10n` → 7 dil).

## Layout & Shell Contract

`shell: none`. Bu FU Razor görünümü, ön yüz rotası, DataTable ya da gezinme öğesi sahiplenmez. Hiçbir `.cshtml` dosyası
oluşturulmaz. Yalnız Repo Scope'taki mevcut `_IndexL10n.cshtml` köprülerine rol görünen adı girişleri eklenir. O ekranlar zaten
`Layout = "_LayoutTenantShell"` kullanır ve bu değişmez. Sayfa, yerleşim (layout) ve kabuk değişmez. Bu yüzden yazılacak yeni
`Layout = "..."` satırı yoktur.

## Backend File Convention

- DL-1 CRUD değildir ve CQRS klasörü açmaz. `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`,
  `Validators/` yoktur. Profil `Application/Common/Services` altında tek, saf, statik eşlemedir (FU20 / FU22 / FU30 deseni). Kalıcılık
  yalnız mevcut `EntitlementPermissionSyncService` üzerinden yapılır.
- Profil biçimi `ProductAbbreviationEntitlementGrantProfile.cs:7-89` ile aynıdır: `ModuleCode`, `PermissionPrefix = "warehouse."`,
  anahtar sabitleri, `CoreKeys` (20), `KnownKeys` (K-3), `PersonalDataReadKey`, `DedicatedRoles` (3 şablon: `RoleName`,
  `DisplayName`, `Description`, anahtar kümesi), `AppliesTo`, `ValidateDeclaredPermissionSet`, `ValidatePermissionDefinitions`,
  `ViewerKeys(declared)`, `AdminKeys(declared)`. Bir dosyada tek `public static class` ve şablon kaydı mevcut desendeki gibi.
- Profil InventoryService'e proje başvurusu almaz. Anahtar dizeleri Auth tarafında sabittir ve MOD-0178 §14.2 ile manifestten
  ölçülür (aşağıdaki tablo).
- İptal belirteci depo sınırına kadar taşınır.

## Frontend File Contract

Yeni ekran, sayfa ya da ön yüz rotası yok. Ön yüz işi yalnız 3 rolün görünen adıdır. Rol izinleri ve Kullanıcı rolleri ekranları
sistem rolünün adını kod → kaynak eşlemesiyle gösterir (`wwwroot/assets/js/Governance/RoleAssignments/index.js:37`,
`…/UserRoleAssignments/index.js:99`). Roller ekranında köprü yok (K-8).

**Kullanıcıya görünen metin — 7 dil.** Rol ekranları kiracı kabuğundadır. Çekirdek kural 4 gereği 7 dil (en, tr, fr, es, zh, ar, ru)
yazılır. Auth'un kendi ekranlarının (platform) 2 dil kuralı burada uygulanmaz, çünkü ad kiracı ekranında görünür. Eşleme FU30 / FU27
desenidir:

- **Kod:** `Role.Name` = `RoleName` (İngilizce PascalCase, sabit, dilden bağımsız).
- **Kaynak anahtarı:** `RoleName_{RoleName}` (ör. `RoleName_WarehouseOperator`), `Resources/SharedResource.{lang}.resx`.
- **Köprü:** her ekranın `_IndexL10n.cshtml`'indeki `RoleNames` sözlüğü (`window.L10n.RoleNames`). Ekran yalnız `isSystem` rolde
  sözlüğe bakar. Özel rolde kullanıcının yazdığı `DisplayName` aynen kalır.
- **Kural:** İngilizce dışı değer `en` ile aynı olamaz. Çeviri belirsizse teslim durur ve MOD-0018 sahibinden kurumsal metin istenir.
- **Bilinen borç (ölçüm, kapsam dışı):** Bugünkü 10 ayrılmış ürün rolünün (ABB 4, kapsam 3, yaşam döngüsü 3) köprüde girişi yoktur;
  ekran saklı İngilizce adı gösterir (`RoleNames` sözlüğünde yalnız 4 giriş). Bu paket onları düzeltmez (Follow-up Items).
- Değerler Authorization Convention "Görünen adlar" tablosundadır. Rol açıklaması (`Role.Description`) kapsam dışıdır (K-14).

## Validation Rules

| Girdi / karar | Zorunlu | Kural | Hata |
|---|---|---|---|
| `warehouse.` önekli beyan kümesi | Evet | Çekirdek 20 anahtarın hepsi var; bilinen küme (K-3) dışında anahtar yok | Mutasyondan önce ret; eksik / fazla adlarıyla |
| Tanımlayıcı biçimi | Evet | Boş, yinelenen, büyük harfli (`WAREHOUSE.…`), joker (`warehouse.*`) anahtar yok | Mutasyondan önce ret |
| Boş tanımlayıcı kümesi | Evet | Katalogda depo anahtarı varken boş küme kural yoluna düşmez (`:221-228` deseni) | Ret |
| Katalog tanımı | Evet | Her beyan anahtarı silinmemiş; `Scope = Tenant`; `Module = putaway-picking-packing`; kaynak / eylem anahtardan; `Ordinal` karşılaştırma | Mutasyondan önce ret |
| Viewer tabanı (hak yok) | Evet | `warehouse.outbound-shipments.read` yok; öbür `warehouse.*.read` var | Test kırmızı |
| Viewer modül hakkıyla | Evet | Beyan edilen `read` anahtarları eksi `warehouse.outbound-shipments.read` | Test kırmızı |
| Admin modül hakkıyla | Evet | Beyan edilen bütün anahtarlar (bu anahtar dahil) | Test kırmızı |
| Rol şablonu kümeleri | Evet | Authorization Convention tablosu; `WarehouseOperator`'da `warehouse.outbound-shipments.read` yok | Fark → test kırmızı |
| Rol adları | Evet | 3 ad; aynı adlı sistem dışı rol → depo profilinin bütün mutasyonu durur; ürün profili etkilenmez | Rol ve hak yazılmaz |
| Modül kodu | Evet | `putaway-picking-packing`; `AdminModules`'te değil | Test kırmızı |
| Rol görünen adı | Evet | Her `RoleName` için `RoleName_{RoleName}` yedi dosyada boş olmayan değerle; İngilizce dışı değer `en` ile aynı değil; iki köprüde giriş var | Test kırmızı (AC-14) |

## Failure Path to Verify

- **Mükerrer / tekrar oynatma:** aynı eşitleme iki kez → rol ve hak satırları tekil (mevcut idempotent upsert, `:752`); ikinci koşu
  sıfır ekleme, sıfır silme.
- **Eksik / fazla anahtar:** çekirdek 20'den biri eksik, bilinmeyen `warehouse.outbound-shipments.export`, büyük harf, joker, boş, yinelenen
  → profil hatası, sıfır rol / hak mutasyonu, eksik ve fazla anahtar adlarıyla.
- **Katalogda farklı tanım** (`Scope = PlatformAdmin`, başka `Module`, silinmiş satır) → rol oluşturma ve hak yok.
- **Rol adı çakışması** (`WarehouseSupervisor` ilk, `ShippingPlanner` orta, `WarehouseOperator` son) → sıfır yeni rol, sıfır hak;
  kiracının önceki durumu aynen. Aynı kiracıda ürün modülü eşitlemesi çalışmaya devam eder.
- **Hak düştü / kapandı / süresi doldu:** Admin, Viewer ve 3 roldeki `Module` + `putaway-picking-packing` satırları kalkar; `Manual`,
  `System` ve başka modül satırları kalır.
- **Hak belirsiz / ulaşılamaz:** tüketici okumayı kesin değilse ne verir ne geri alır (`EntitlementSyncConsumer.cs:100-108`). Bu paket
  bu davranışı değiştirmez; gerileme testi korur.
- **Kiracılar arası:** A kiracısının eşitlemesi B'nin rol / hak durumunu yaratmaz, silmez, değiştirmez.
- **Yetkisiz aktör:** bu paket uç açmaz. Eşitleme iç olay ve iç uçtan gelir. Elle bağlama mevcut rol-izin ucunun bugünkü izniyle
  korunur (`auth.roles.assign-permission`). `platform_admin` geçişi kabul kanıtı değildir.
- **Eşzamanlılık:** aynı kiracıya iki eşitleme aynı anda gelir: rol ve hak satırları tekil kalır (benzersiz dizin + "zaten var" dalı).
  Ad ön denetiminden sonra araya giren aynı adlı sistem dışı rol, hak verilmeden önce kapalı-başarısız durur (`:857-861`). Atanmamış
  sistem rol iskeleti kalabilir (FU22 sınırı).
- **Elle atama + Module atama çakışması:** K-12'deki 409 davranışı testle sabitlenir (yalnız belgelenir, değiştirilmez).
- **Rol görünen adı bir dilde yok / boş / en ile aynı / köprüde yok:** guard testi kırmızı.

## Authorization Convention

- Politika: tüketici uçlarında `[Authorize]` + her eylemde `[HasPermission(WarehousePermissions.X)]` (MOD-0178'in işi, §14.3 satır
  2126-2128). Aktör `tenant_user`. SuperAdmin atlaması yok.
- Biçim PKS-001: küçük harf, noktalı, 3 parça. Ad alanı `warehouse.*` MOD-0178'indir (MOD-0178 §14.1 satır 2060-2066, karar Q-08).
  PKS-001 §4 tablosunda `warehouse.*` satırı yok (`permission-key-standard.md:94-104`). Bu paket ad alanına anahtar eklemez.
- Joker yok. `ExplicitGrantOnlyPermissions`'a anahtar eklenmez: bu anahtar Admin, `WarehouseSupervisor` ve `ShippingPlanner`'a otomatik
  gider (Q-10a).

**Anahtarlar — bugün 20 (çekirdek; `WarehousePermissions.cs:10-53`, `:56-79`; MOD-0178 §14.2 satır 2070-2089):**

| # | Anahtar | Admin | Viewer | `WarehouseSupervisor` | `ShippingPlanner` | `WarehouseOperator` |
|---|---|---|---|---|---|---|
| 1 | `warehouse.putaway-tasks.read` | ✓ | ✓ | ✓ | | ✓ |
| 2 | `warehouse.putaway-tasks.create` | ✓ | | ✓ | | |
| 3 | `warehouse.putaway-tasks.update` | ✓ | | ✓ | | |
| 4 | `warehouse.putaway-tasks.confirm` | ✓ | | ✓ | | ✓ |
| 5 | `warehouse.putaway-tasks.cancel` | ✓ | | ✓ | | |
| 6 | `warehouse.putaway-tasks.resolve` | ✓ | | ✓ | | |
| 7 | `warehouse.location-roles.read` | ✓ | ✓ | ✓ | | |
| 8 | `warehouse.location-roles.manage` | ✓ | | ✓ | | |
| 9 | `warehouse.outbound-shipments.read` | ✓ | **—** | ✓ | ✓ | **—** |
| 10 | `warehouse.outbound-shipments.create` | ✓ | | ✓ | ✓ | |
| 11 | `warehouse.outbound-shipments.update` | ✓ | | ✓ | ✓ | |
| 12 | `warehouse.outbound-shipments.cancel` | ✓ | | ✓ | ✓ | |
| 13 | `warehouse.outbound-shipments.release` | ✓ | | ✓ | ✓ | |
| 14 | `warehouse.pick-tasks.read` | ✓ | ✓ | ✓ | | ✓ |
| 15 | `warehouse.pick-tasks.update` | ✓ | | ✓ | | |
| 16 | `warehouse.pick-tasks.confirm` | ✓ | | ✓ | | ✓ |
| 17 | `warehouse.pick-tasks.resolve` | ✓ | | ✓ | | |
| 18 | `warehouse.packages.read` | ✓ | ✓ | ✓ | ✓ | ✓ |
| 19 | `warehouse.packages.create` | ✓ | | ✓ | | ✓ |
| 20 | `warehouse.packages.update` | ✓ | | ✓ | | ✓ |
| | **Sayı** | **20** | **4** | **20** | **6** | **7** |

**Kaynağı (ölçüm):** Admin = bütün anahtarlar (MOD-0178 §14.2 satır 2110, sahip kararı). Viewer = `read`'ler eksi outbound okuması
(satır 2110; §14.3 satır 2137-2138). `WarehouseSupervisor` = bütün `warehouse.*` (satır 2111; §14.3 satır 2135-2136; `.resolve`
yalnız bu rolde, satır 2133). `ShippingPlanner` = `outbound-shipments.*` + `packages.read` + S3 okumaları (satır 2111-2112; §14.3
satır 2136-2137). `WarehouseOperator` = yedi anahtar: `putaway-tasks.read` / `.confirm`, `pick-tasks.read` / `.confirm`,
`packages.read` / `.create` / `.update` (satır 2112-2113; §14.3 satır 2134-2135; AC-34 satır 2204 "§14.2'nin yedi anahtarı").

**S3 anahtarları (K-3; kodda yok):** `warehouse.exceptions.read`, `warehouse.activity.read`, `warehouse.integration-monitor.read`
(MOD-0178 §14.2 satır 2089). Beyan edilirlerse: Admin, Viewer, `WarehouseSupervisor`, `ShippingPlanner` alır; `WarehouseOperator`
almaz (§14.3 satır 2134-2138).

**Görünen adlar — 3 rol × 7 dil** (`SharedResource.{lang}.resx` içinde `RoleName_{RoleName}` değeri). tr değerleri MOD-0178'in
kullandığı adlardan alındı ("Depo sorumlusu", "Depo operatörü", "Sevkiyat"; §14.3 satır 2134-2136). Öteki diller öneridir; sahip
teyidinde düzeltilebilir (K-2). Düzeltme bu tabloya ve yedi kaynak dosyaya birlikte yazılır.

| # | Kod (`RoleName`) | en | tr | fr | es | zh | ar | ru |
|---|---|---|---|---|---|---|---|---|
| 1 | `WarehouseSupervisor` | Warehouse Supervisor | Depo sorumlusu | Responsable d'entrepôt | Supervisor de almacén | 仓库主管 | مشرف المستودع | Начальник склада |
| 2 | `ShippingPlanner` | Shipping Planner | Sevkiyat planlayıcısı | Planificateur des expéditions | Planificador de envíos | 发运计划员 | مخطط الشحن | Планировщик отгрузок |
| 3 | `WarehouseOperator` | Warehouse Operator | Depo operatörü | Opérateur d'entrepôt | Operario de almacén | 仓库操作员 | مشغل المستودع | Оператор склада |

`en` sütunu başlık harfiyle yazıldı. Mevcut rol adları bu biçimdedir (`SharedResource.en.resx:567-570`).

## Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Bu paket uç ya da yöntem eklemez. Rol görünen adı işi yeni uç ya da rota istemez; mevcut
`GET /api/roles` yanıtındaki `name` kodu kullanılır. MOD-0178'in `/api/warehouse` rotaları MOD-0178'in `integration-agent` görevidir
(MOD-0178 §7 satır 601). `ocelot.json`'a bu paket yazmaz. Portlar AGENTS.md §3'tendir: Auth 5056, Inventory 5067, Gateway 5000.

## Acceptance Criteria

AC durumu kabul kaydında (`scripts/acceptance_record.py`) izlenir; bu paketteki her madde yalnız "tanımlı"dır. Her maddenin sabotajı teslim kaydında "kaldır, kırmızı, geri koy, yeşil" biçiminde gösterilir. Testler üretim kodunu çağırır: `DefaultRolePermissionTemplate`, `EntitlementPermissionSyncService` ve yeni profilin kendisi. Test kataloğu profilin üretim anahtar listesinden kurulur.

- [ ] AC-1 (zorunlu) — `DefaultRolePermissionTemplate.SelectFor("Viewer", katalog)` 20 depo anahtarlı katalogla `warehouse.outbound-shipments.read`'i **içermez** ve öbür dört `warehouse.*.read` anahtarını (`putaway-tasks`, `location-roles`, `pick-tasks`, `packages`) içerir; `EntitlementOnlyViewerPermissions` tam liste testi (`DefaultRolePermissionTemplateTests.cs:186-337`) bu anahtarı içerir ve öğe sayısı kod anındaki main tabanının bir fazlasıdır (2026-11-11'de 42 → 43). Sabotaj (de): anahtar listeden çıkarılınca Viewer testi kırmızıya döner.
- [ ] AC-2 (zorunlu) — `putaway-picking-packing` etkin hakkıyla eşitleme sonrası rol başına küme Authorization Convention tablosuna birebir eşittir: Admin 20, Viewer 4, `WarehouseSupervisor` 20, `ShippingPlanner` 6, `WarehouseOperator` 7; `warehouse.outbound-shipments.read` Admin, `WarehouseSupervisor` ve `ShippingPlanner`'da var, Viewer ve `WarehouseOperator`'da yok; üç giriş yolunda da aynı sonuç (`GrantModuleAsync`, `GrantModuleWithKeysAsync`, `SyncTenantModulesWithKeysAsync`); manifest kodu büyük harfle (`PUTAWAY-PICKING-PACKING`) ve boşluklu verilse de sonuç aynı; otomatik `UserRole` satırı sıfır. Sabotaj (df): profil dalı kaldırılınca modül genel Admin + Viewer döngüsüne düşer; Viewer anahtarı alır, adanmış roller hiç oluşmaz ve test kırmızıya döner.
- [ ] AC-3 (zorunlu) — `WarehouseOperator` tam yedi anahtarı alır (`putaway-tasks.read` / `.confirm`, `pick-tasks.read` / `.confirm`, `packages.read` / `.create` / `.update`) ve `warehouse.outbound-shipments.read`'i almaz; `warehouse.*.resolve` anahtarları yalnız Admin ve `WarehouseSupervisor`'da. Sabotaj (dx): `WarehouseOperator` kümesine `warehouse.outbound-shipments.read` eklenince test kırmızıya döner.
- [ ] AC-4 (zorunlu) — Elle atama korunur: `warehouse.outbound-shipments.read` hem özel bir role hem Viewer'ın kendisine `GrantSource = Manual` ile bağlıyken eşitleme iki kez koşar; iki satır da aynı kimlikle, aynı kaynakla durur. Sabotaj: profil plan döngüsündeki silme süzgecinden `GrantSource == Module` koşulu kaldırılınca `Manual` satırı silinir ve test kırmızıya döner.
- [ ] AC-5 (zorunlu) — Eski atama geri alınır: Viewer'da `Module` + `putaway-picking-packing` kaynaklı `warehouse.outbound-shipments.read` bulunan fikstürde eşitleme koşar → o satır kalkar; aynı fikstürdeki özel roldeki `Manual` satır, Viewer'daki öbür dört depo `read` satırı ve başka modül kaynaklı satırlar kalır. Viewer'daki `System` kaynaklı aynı anahtar bu paketle kalkmaz; test bunu bilinçli davranış olarak sabitler (K-4). Sabotaj: profilin Viewer kümesindeki dışlama kaldırılınca satır kalır ve test kırmızıya döner.
- [ ] AC-6 (zorunlu) — Hak düştü / kapandı / süresi doldu: `RevokeModuleAsync` ve `SyncTenantModulesWithKeysAsync` (hak listesinde depo yok) Admin, Viewer ve 3 roldeki `Module` + `putaway-picking-packing` satırlarını kaldırır; `Manual`, `System` ve başka modül satırları kalır; hak yeniden açılınca tablo aynen geri gelir. Sabotaj: üç depo rolü `ReconciliationRoleNames` ve `RevokeModuleAsync` depo dalından çıkarılınca rollerde satır kalır ve test kırmızıya döner.
- [ ] AC-7 (zorunlu) — Beyan kümesi K-3 kuralına uymazsa hiçbir rol / hak yazılmaz ve hata eksik ve fazla anahtarları adıyla verir; altı ayrı test: çekirdek anahtar eksik, bilinmeyen anahtar (`warehouse.outbound-shipments.export`), büyük harfli anahtar, joker (`warehouse.*`), yinelenen anahtar, depo kataloğu varken boş küme. Sabotaj: küme doğrulaması kaldırılınca altı testin her biri kırmızıya döner.
- [ ] AC-8 (zorunlu) — Katalog tanımı denetimi: beyan anahtarlarından biri katalogda `Scope = PlatformAdmin`, başka `Module` ya da silinmiş ise mutasyondan önce ret, sıfır rol / hak. Sabotaj: tanım denetimi kaldırılınca `Scope = PlatformAdmin` anahtarla yazılan hak testi kırmızıya döner.
- [ ] AC-9 (zorunlu) — Rol adı çakışma ön denetimi: kiracıda `WarehouseSupervisor` (ilk), `ShippingPlanner` (orta) ya da `WarehouseOperator` (son) adlı sistem dışı rol varsa depo profili sıfır yeni rol ve sıfır hak yazar, kiracının önceki rol / hak durumu aynen kalır (parametreli test, FU22 deseni); aynı kiracıda `product-item-sku-master` eşitlemesi bu çakışmadan etkilenmez ve tersine `ProductAbbreviationRequester` adlı sistem dışı rol depo eşitlemesini durdurmaz. Sabotaj: ön denetim bir depo şablonu için atlanınca o parametrenin testi; şablon listesi modüle sınırlanmayınca ürün testi kırmızıya döner.
- [ ] AC-10 (zorunlu) — Kiracı yalıtımı: A kiracısının eşitlemesi, B kiracısında aynı adlı rollerin ve satırların hiçbirini yaratmaz, silmez, değiştirmez; B'deki Viewer'ın `Module` kaynaklı eski satırı A'nın eşitlemesinden sonra durur. Sabotaj: silme çağrısındaki kiracı süzgeci test deposunda kaldırılınca B'nin satırı silinir ve yalıtım testi kırmızıya döner.
- [ ] AC-11 (zorunlu) — Modül kodu: profilin `ModuleCode` sabiti `putaway-picking-packing`'dir, `AdminModules`'te değildir; hak olmayan kiracının Admin'i varsayılan şablonla hiçbir `warehouse.*` anahtarı almaz; ürün modülü kodu ve başka bir modül kodu depo profilini tetiklemez. Sabotaj: modül kodu `AdminModules` listesine eklenince Admin taban testi kırmızıya döner.
- [ ] AC-12 (zorunlu) — Gerçek Mongo testi (`diten_auth_fu31_itest`; ayrı sahipli loopback Mongo, uygulama portu 27017 yasak, FU20 deseni): AC-2 rol / hak sayıları, tekrar oynatma, AC-5 eski Viewer satırının kalkması, AC-4 `Manual` koruma, AC-6 geri al / geri yükle, A / B kiracı yalıtımı, sıfır otomatik `userRoles`; sahte ya da bellek içi depo bu maddeyi kapatmaz, test atlanmaz. Sabotaj: profil `Viewer` için genel `read` kümesini kullanınca gerçek Mongo'da Viewer satırı kalır ve test kırmızıya döner.
- [ ] AC-13 (zorunlu) — Gerileme: FU20 ABB (`1/1/3/5/3/2`), FU22 ve BL-592 ürün profillerinin rol matrisleri ve genel modüllerin Admin-tam / Viewer-okuma davranışı değişmez; `ProductIdentityEntitlementReconciliationCommandContractTests` içindeki `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` ve `Bootstrap_WhenOperationalPathExists_LeavesNormalPersistenceRegistrationUnchangedAndAvoidsNormalHost` değişmeden yeşil (dosya değişirse yalnız `:413-415` ölçülen sayılar ve gerekçe). Gerçek test sayıları teslim kaydında. Sabotaj: `warehouse.` önek denetimi önekin tamamı yerine `w` harfine gevşetilince başka modül anahtarı profile girer ve gerileme testi kırmızıya döner.
- [ ] AC-14 (zorunlu) — Görünen ad, 7 dil: `WarehouseRoleNameL10nGuardTests` beklenen rol adı kümesini profilin kaynak dosyasından okur (elle yazılmış liste yok) ve her `RoleName` için şunları denetler: (i) `RoleName_{RoleName}` yedi `SharedResource.{lang}.resx` dosyasında boş olmayan değerle vardır; (ii) İngilizce dışı altı dilde değer `en`'den farklıdır; (iii) main'de var olan her `RoleNames` köprüsünde giriş vardır; (iv) değerler Authorization Convention "Görünen adlar" tablosuyla eşittir. Sabotaj: bir satır `SharedResource.ar.resx`'ten silinince, bir değer `en` ile aynı yapılınca, bir köprüden giriş kaldırılınca ya da profile kaynaksız yeni bir rol eklenince test kırmızıya döner.
- [ ] AC-15 (zorunlu) — Elle atama 409 davranışı belgelenir: Viewer'da `Module` satırı dururken `AssignPermissionCommand` 409 `PermissionAlreadyGranted` döner ve `Manual` satırı yazılmaz; eşitleme `Module` satırını sildikten sonra aynı komut başarılı olur ve satır `Manual` olarak durur (K-12). Sabotaj: test ikinci adımda eşitlemeyi atlarsa 409 beklenen başarıyla çakışır ve kırmızıya döner.
- [ ] AC-16 (zorunlu) — Kod kapısı: DL-1 kodu bu paket `approved` ya da `ready-for-dev` olduktan ve CT-APR-01 onay satırı main'e girdikten sonra yazılır; teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj: paketin bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; bu ret çıktısı da kayda yazılır.
- [ ] AC-17 (zorunlu) — Kapsam sınırı: DL-1 değişikliğinin dosya listesi Repo Scope listesinin alt kümesidir (`git diff --name-only <taban>..HEAD` çıktısı teslim kaydında); `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `gateway/**`, `Persistence/DependencyInjection.cs`, `DataSeeder.cs`, `FullCatalogPermissionGrantService.cs` ve token üretimi değişmez. Sabotaj: listede olmayan bir dosya eklenmiş dalda karşılaştırma farkı gösterir ve teslim kabul edilmez.

## Test Expectations

**MOD-0178 AC-76 eşlemesi (izlenebilirlik; Acceptance Criteria bölümünün dışında durur, çünkü kabul kaydı okuyucusu o bölümde yalnız `- [ ] AC-n` maddesi kabul eder):**

| AC-76 maddesi (MOD-0178 satır 2253) | Bu paketteki karşılığı | Kim ölçer | Not |
|---|---|---|---|
| (a) `SelectFor("Viewer", katalog)` anahtarı içermez, öbür `warehouse.*.read`'leri içerir | AC-1 | FU31 testleri | Sabotaj (de) |
| (b) etkinleştirme eşitlemesi: Viewer almaz; Admin, `WarehouseSupervisor`, `ShippingPlanner` alır; `WarehouseOperator` yedi anahtar, bu anahtar yok | AC-2, AC-3, AC-12 | FU31 testleri | Sabotaj (df) → AC-2, (dx) → AC-3 |
| (c) elle atama → yetkili kullanıcı `GET /outbound-shipments/search` 200 → eşitleme → atama durur | Auth yarısı: AC-4, AC-15. HTTP 200 yarısı: MOD-0178 DL-4 kabulü | Auth yarısı FU31; HTTP yarısı MOD-0178 CT (servisler arası, E5) | FU31 InventoryService'e dokunmaz |
| (d) Viewer'da `Module` kaynaklı eski atama geri alma koşusunda kalkar, elle atamaya dokunulmaz | AC-5, AC-12; "geri alma koşusu" = profilin eşitleme koşusu | FU31 testleri | `System` kaynaklı atama K-4; olay gelmeyen kiracı K-5 |
| (e) 0178: Viewer token'ıyla search / view 403; pick ve koli cevaplarında `shipTo` yok | — | MOD-0178 (DL-4 / DL-6) | Bu paketin kapsamı dışında; FU31 yalnız Viewer'ın anahtarı almamasını sağlar |

| Alan | Gerekli kanıt |
|---|---|
| Şablon | Viewer şablonu: outbound okuması yok, öbür dört okuma var; tam liste 42 → 43 (AC-1) |
| Profil birim | 20 çekirdek anahtar, bilinen küme, 3 rol, rol başına küme eşitliği, Viewer / Admin kümeleri, eksik / fazla / büyük harf / joker / yinelenen / boş reddi, katalog tanımı denetimi (AC-2, AC-3, AC-7, AC-8, AC-11) |
| Eşitleme | Üç giriş yolu; `Manual` koruma; eski `Module` satırının kalkması; `System` satırının kalması; geri al / geri yükle; ad çakışması ve modüle sınırlı ön denetim; A / B kiracı (AC-2…AC-10, AC-15) |
| Gerçek Mongo | Ayrı sahipli örnek, sabit veritabanı `diten_auth_fu31_itest`, uygulama 27017 yasak; sahte / bellek içi kanıt kalıcılık iddiasını kapatmaz (AC-12) |
| Gerileme | FU20 / FU22 / BL-592 profilleri, genel modüller, `EntitlementSyncConsumerTests`, `RoleProvisioningServiceTests`, iki mimari sabit test (AC-13) |
| Rol görünen adı | `frontend/Diten.Web.Tests` guard testi: profil kaynağından okunan her `RoleName` × 7 dil, en kopyası yok, köprülerde giriş, tabloyla eşit (AC-14) |
| Süreç | `pack_approval.py check` çıktısı; `git diff --name-only` kapsam karşılaştırması (AC-16, AC-17) |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi, Web derlemesi ve odaklı `Diten.Web.Tests`; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla |

Kural üretim koduyla ölçülür. Test içindeki "beklenen" rol kümeleri yalnız bu paketin Authorization Convention tablosundan gelir ve
üretim profiliyle eşitlenir. Test kataloğu profilin `CoreKeys` listesinden kurulur. Gösterilemeyen sabotajın koruması koruma sayılmaz.
MOD-0178'in kendi sabotaj harfleri ((de), (dx), (df)) teslim kaydında aynen anılır. Böylece MOD-0178 DL-4 kabulünde CT onları
bu paketin testlerinde bulur.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok. Bu paket mevcut rol ekranlarına yalnız görünen ad kaynağı ekler. Tur gerekmez: "kullanıcı + rol
kurulumu" akışında adım değişmez, listede üç yeni sistem rolü görünür.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; Slim / Compact uygulanmaz, gerekçe künye notunda; profil FU20 / FU30 deseni).
- [x] Frontmatter zorunlu alanları dolu (`service`, `shell`, `golden_reference`, `entity_base`); `target` TBD (K-11).
- [x] Layout & Shell Contract: `.cshtml` oluşturulmuyor, yazılacak `Layout` satırı yok (gerekçe yazılı).
- [x] Validation Rules, Failure Path to Verify (mükerrer, eksik küme, yetkisiz, eşzamanlılık), Authorization Convention ve Gateway
  kararı yazılı.
- [x] Audited Events: yeni yazma komutu yok, gerekçe yazılı.
- [x] Acceptance Criteria kimlikli; her maddede sabotaj; MOD-0178 AC-76 eşleme tablosu yazılı.
- [ ] **Kayıt satırı (K-10):** `execution/registries/module-id-registry.md`'ye `MOD-0018-FU31` satırı ayrı bir değişiklikle yazıldı ve
  `verify_module_id.py --check-id` yeniden koşuldu.
- [ ] **XMC-001 kaydı (K-13):** MOD-0178 sahibinin 2026-11-02 izni bir karar kaydına ya da onay satırının notuna yazıldı.
- [ ] MOD-0018 sahibi incelemesi ve teyidi: rol yeri ve adları (K-1), 7 dilli adlar (K-2), S3 kuralı (K-3).
- [ ] K-4 (`System` kaynaklı Viewer atamaları) ve K-5 (olay gelmeyen kiracılar) kapandı.
- [ ] K-6 (token bayatlığı) ve K-7 (`supplychain.shipments.read`) teyit edildi.
- [ ] K-8 Roller ekranı köprüsünün sahibi seçildi (FU27 §5.5, FU30 K-9 ya da bu paket).
- [ ] MOD-0178 sahibinin teyidi: Authorization Convention tablosu §14.2 / §14.3 ile aynı (özellikle Viewer 4, `ShippingPlanner` 6).
- [ ] CT-APR-02 bağımsız inceleme (yazandan ayrı oturum), `reviews.tsv` satırı, açık ENGEL yok.
- [ ] CT-APR-01 onay satırı (yüksek risk: yetki, kişisel veri, ilk onay) — paketi yazmamış ve `high: evet` olan onaylayıcı. Tek dilim
  olduğu için satır `whole_pack=<WP>` taşır (module-pack-standard Bölüm 6, tablo satırı 22).
- [ ] Ekran yok, tur yok, sayfa yardımı yok (UXH-001: sayfa sahiplenilmiyor).

## Implementation Notes

**Okunan ve ölçülen:**

1. MOD-0178 r25 (`git show origin/main:…`, 3158 satır, sha256 `b24ff825…16de4`): künye 1-30; §7 Dependencies satır 600-606 (605
   bu WP); §13 senaryo 39 satır 2040-2041; §14.1 satır 2060-2066; §14.2 satır 2068-2124; §14.3 satır 2126-2138; §14.4 satır 2140-2148;
   AC-34 satır 2204; AC-76 satır 2253; sabotajlar (de) / (dx) / (df) satır 2410-2413; §19.1.19 satır 2751 (Q-10a ek geçişi);
   §19.1.22 SB F-16 satır 2796; §19.5 satır 2914-2915 ve 2946; §23 DL-4 satır 3136. CT'nin alıntı dosyası salt veri olarak okundu.
2. `approvals.tsv` (origin/main): satır 62 MOD-0178 r25 onayı (2026-11-02, HIGH). Bu dalda satır 60 MOD-0018-FU29 onayı.
3. InventoryService (origin/main): `PutawayPickingPackingManifestProvider.cs` 1-135 (`ModuleCode` `:26`, sayfalar `:40-130`,
   `ApiPermissions: []` `:134`); `WarehousePermissions.cs` 1-80 (20 sabit, `S1` `:56-60`, `Dl4` `:66`, `Dl5` `:69-73`, `Implemented`
   `:79`). Commit'ler: `c5ffb454c` (2026-10-29, DL-1), `9d7bab02b` (2026-10-31, DL-2, outbound okuması manifestte).
4. `DefaultRolePermissionTemplate.cs` (245 satır): `AdminModules` `:66`; `EntitlementOnlyViewerPermissions` `:120-168` (42);
   `SelectFor` `:175-217` (Viewer `:207-213`).
5. `EntitlementPermissionSyncService.cs` (927 satır): `TargetRoleNames` `:93-94`; `ReconciliationRoleNames` `:96-110`;
   `GrantModuleAsync` `:132-149`; `GrantModuleWithKeysAsync` `:151-278`; `GrantPermissionsToRolesAsync` `:282-371`; `RevokeModuleAsync`
   `:373-426`; `SyncTenantModulesAsync` `:428-467`; `RevokeStaleModulesAsync` `:527-570`; `SelectForRole` `:572-580`;
   `ReconcileSpecialProfilesAsync` `:582-794`; `ResolveDedicatedRolesAsync` `:796-867`; `IsCompositeSpecialModule` `:922-926`.
6. Profil emsalleri: `ProductAbbreviationEntitlementGrantProfile.cs` 1-89; `ProductLegalEntityScopeEntitlementGrantProfile.cs` 1-110;
   `ProductIdentityLifecycleEntitlementGrantProfile.cs` (460 satır, yalnız sync servisindeki kullanımı okundu).
7. Rol şablonu ve sağlama: `DefaultRoleProvisioningRule.cs` 1-37; `RoleProvisioningService.cs` 1-90; `BaselineGrantRetraction.cs`
   1-80; `Q358ShipmentGrantRetraction.cs` 1-26; `Q358ShipmentGrantRetractionHostedService.cs:13-39`; `Infrastructure/DependencyInjection.cs:90`.
8. Eşitleme tetikleyicileri: `EntitlementSyncConsumer.cs:49-59`, `:100-176`; `InternalEventsController.cs:282-301`.
9. Katalog: `InternalPermissionsController.cs:59-169` (`:74` küçük harf); `ModulePermissionResolver.cs:28-80`;
   `PermissionModuleAttribution.cs` 1-60.
10. Depo ve varlık: `RolePermission.cs:3-42` (`GrantSource` `:34-35`, `SourceModuleCode` `:37-38`); `RolePermissionRepository.cs:102-113`;
    `Role.cs:3`; `Permission.cs:18`; `AssignPermissionCommandHandler.cs:60-101`; `PlatformSystemTenant.cs` 1-17;
    `FullCatalogPermissionGrantService.cs:10-58`; `appsettings.json:49`.
11. Testler: `DefaultRolePermissionTemplateTests.cs:186-357`; `EntitlementPermissionSyncServiceTests.cs` (2353 satır; sahte depolar
    `:2236-2353`); `ProductAbbreviationPermissionOnboardingMongoTests.cs:20-24`, `:200-214`; `RoleErrorCodeContractTests.cs:10-17`;
    `ProductIdentityEntitlementReconciliationCommandContractTests.cs:121-135`, `:300-330`, `:395-420`, `:668-690`, `:825-845`.
12. Web: `SharedResource.{7 dil}.resx` (`RoleName_` 4 satır, en `:567-570`); `RoleAssignments/_IndexL10n.cshtml:148-158`;
    `UserRoleAssignments/_IndexL10n.cshtml:28-38`; `RoleAssignments/index.js:37`; `UserRoleAssignments/index.js:99`; üç `Index.cshtml`
    `Layout` satırı.
13. Denetim: `tests/architecture/audit-ledger/Diten.AuthService.md:1-30`; FU29 paketi satır 138-176 (sınırlar), 324-330, 422-430,
    1571-1630 (Audited Events, Teslim dilimleri); FU29 inceleme kaydı `docs/records/reviews/MOD-0018-FU29/2026-11-06-df0565f4.md:5-12`
    (F-2 `AddPersistence` parmak izi bulgusu).
14. Kurallar: `module-pack-standard.md` Bölüm 6 (satır 255-284) ve Bölüm 16 (satır 520-556); `permission-key-standard.md:90-111`;
    `multi-tenancy.md` 1-65; `security-jwt.md` 1-54; FU20 paketi (tamamı); FU30 paketi (tamamı); `domain-config.md:26`, `:51`;
    AGENTS.md §3 port tablosu.

**Makineyle okunan desenler ve sonuçları (bu oturumda koşuldu):**

- `grep -rn "WarehouseSupervisor\|ShippingPlanner\|WarehouseOperator\|PUTAWAY-PICKING-PACKING\|putaway-picking-packing"` Auth servisi,
  `Resources` ve `Views/Governance` altında → 0 satır. `git grep` origin/main `services frontend tests` → yalnız MOD-0178'in Web
  testleri ve yorumları (`WarehouseS2ScreensTests.cs:39`, `:61`, `warehouse-s2-rules.test.mjs:19`, `PickTasksController.cs:15`,
  `OutboundShipments/Index.cshtml:20`). Auth'ta rol adı yok.
- `grep -rn "warehouse\." services/Diten.AuthService/src services/Diten.AuthService/tests` → 0 satır. Auth tarafında depo anahtarı
  sabiti yok.
- `git diff --stat HEAD origin/main -- services/Diten.AuthService` → boş.
- `git rev-list --left-right --count HEAD...origin/main` → `34 283`.
- `git log origin/main --diff-filter=A -- …/WarehousePermissions.cs …/PutawayPickingPackingManifestProvider.cs` → `c5ffb454c`
  (2026-10-29); `git log origin/main -S "OutboundShipmentsRead" -- …/PutawayPickingPackingManifestProvider.cs` → `9d7bab02b` (2026-10-31).

**Çıkarımlar (ölçülmedi, işaretli):**

- Canlı / dev veride kaç kiracının Viewer'ında bu anahtarın `Module` ya da `System` kaynaklı satırı olduğu bilinmiyor. Kod yolu
  ikisinin de mümkün olduğunu gösteriyor (Runtime Constraints). Sayı DL-1 başında salt okunur bir sorguyla ölçülür (K-4, K-5).
- Platform'un desteklenen bir "kiracıyı yeniden eşitle" tetikleyicisi olup olmadığı ölçülmedi (K-5).
- Varsayılan kiracının Viewer rolünün depo anahtarı taşımadığı tohum sırasından çıkarıldı, veriyle ölçülmedi.

**Plan hizalaması.** Teslim dilimleri tablosundaki `plan yetenek kimliği` ve `plan MVP` hücreleri için plan satırı verilmedi. Plan
çalışma kitabı depoda değil. MOD-0178 paketi de bu WP için plan satırı anmıyor. Değer uydurulmadı: `plan kimliği yok` / `plan satırı yok`.

**Koşturulmayan:** derleme, test ve dev sunucusu (görev kuralı). Sayılar metin ölçümüdür, test çıktısı değildir.

**Neden ayrı FU.** FU20 / FU22 / BL-592 ürün modülüne, FU27 Hazine'ye, FU30 Etiketleme'ye aittir. MOD-0178 başka domain'in modül
kodunu, kişisel veri okuması kuralını ve üç rolü getirir. Q-10a sahibi MOD-0178 sahibidir; Auth tarafı MOD-0018 sahibinindir (XMC-001).

**Tahmini kod süresi: ~16 saat (aralık 13–20).** Gerekçe, FU20 deseniyle ve FU20'nin teslim kaydındaki iş kalemleriyle:

| İş | Saat | Gerekçe |
|---|---|---|
| Profil dosyası | 2 | ~110 satır; ABB ve kapsam profillerinin birleşimi |
| Eşitleme servisi bağlantısı | 3 | 7 noktaya küçük değişiklik; ad ön denetiminin modüle sınırlanması dikkat ister; yazıcı envanteri değişmesin |
| Şablon satırı + tam liste testi | 0.5 | Bir satır, bir test listesi |
| Eşitleme ve profil birim testleri | 4 | AC-2…AC-11, AC-15; mevcut sahte depolar var (`EntitlementPermissionSyncServiceTests.cs:2236-2353`) |
| Gerçek Mongo testi | 2.5 | FU20 Mongo testinin kopyası ve uyarlaması (304 satırlık emsal) |
| 7 dil + iki köprü + guard testi | 2 | 21 resx satırı; guard testi FU30 deseni |
| Sabotaj koşuları, tam takımlar, teslim kaydı | 2 | ~17 sabotaj; Auth tam takımı uzun sürer |

Aralığın üst ucu K-3 (bilinen küme kuralı) ya da K-8 (Roller ekranı köprüsü bu pakete düşerse) ile gelir. K-4 (b) seçilirse
(Viewer için geri alma servisi) +6–8 saat eklenir ve bu tahmin geçersizdir.

## Follow-up Items

- K-4 sonucu: Viewer'daki `System` kaynaklı `warehouse.outbound-shipments.read` satırları için geri alma (`BaselineGrantRetraction`'ın
  Viewer'a genelleştirilmesi; Q358 deseni; denetim satırları dahil) — sayı > 0 ise ayrı FU ya da bu paketin revizyonu.
- MOD-0178'in Web testleri (`WarehouseS2ScreensTests.cs:61`, `warehouse-s2-rules.test.mjs:19`) yedi anahtarlı rolü kendi kopyasıyla kurar.
  Bu paketten sonra kopya ile Auth profili arasında eşitlik testi (MOD-0178 sahibinin işi; XMC-001).
- 10 ayrılmış ürün rolünün görünen adı köprüde yok; FU27 / FU30 ile ortak rol adı guard'ı (tek kaynak denetimi).
- Eşitlemenin rol-izin silmesi fiziksel silmedir (`RolePermissionRepository.cs:102-109`); soft delete kuralıyla hizalama ayrı iştir.
- Eşitleme rol / hak değişikliklerinin denetim izi (sistem yolu; FU29 kapsam dışı bıraktı).
- PKS-001 §4 tablosuna `warehouse.*` → MOD-0178 satırı (korumalı yol, sahip onayı, ayrı değişiklik).
- Local Development / Production hak eşitlemesi, rol üyelikleri, token yenileme ve izin / ret duman testi: ayrı operasyon kapısı.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, en iyi çaba) kabul edilmiş; `auth-gunlugu` ve
`auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:10-14`).

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.** Rol ve hak satırları mevcut hak eşitlemesi yoluyla
yazılır (`EntitlementPermissionSyncService`). Bu yol bir işleyiciden geçmez. Bugün denetim satırı yazmaz: kurucusu denetim yazıcısı
almaz (`:118-130`); yalnız yaşam döngüsü rolleri için bilgi günlüğü vardır (`:785-787`). FU29 bu yolu "sistem yolu" diye kapsam
dışı bırakır (FU29 paketi satır 164). Durumu defterde olduğu gibi kalır. Yeni K2 borcu yazılmaz. Gerekçe FU20 / FU30 ile aynıdır.
Anahtarın bir role elle bağlanması mevcut `AssignPermissionCommand` ile yapılır. O komutun denetimi FU29'un kapsamıdır (bugün
`## Bilinen borç`).

**FU29 ile sıra:** çakışma yok. FU29 kodu yazılmadı; bu paket FU29'un yedi işleyicisine dokunmaz. Hangisi önce birleşirse birleşsin
öteki yalnız `UserRoleAssignments/_IndexL10n.cshtml` üzerinde metin tabanlı yeniden tabanlama yapar (farklı bloklar).

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** bu paket kayıt yazmaz.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — `warehouse.outbound-shipments.read` Viewer dışlaması: şablon listesi, `putaway-picking-packing` hak profili (Admin 20, Viewer 4), 3 rol şablonu (WarehouseSupervisor, ShippingPlanner, WarehouseOperator), elle atamanın korunması, Viewer'daki eski Module atamasının eşitlemede kalkması ve 3 rolün 7 dilli görünen adı; AC-1…AC-17; MOD-0178 AC-76 (a)–(d) Auth tarafı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

Tek dilim. DL-1 bu paketin çekirdek dilimidir ve tamamıdır. Kanıt seviyesi E4'tür: kalıcılık (gerçek Mongo), RBAC / kiracı ve hata
yolları. **Tüketici kapısı:** bu paketin DL-1 kodu main'de = MOD-0178 DL-4'ün AC-76 kabulü ölçülebilir (MOD-0178 §23 satır 3136).
AC-76 (c)'nin HTTP yarısı ve (e) MOD-0178'in kabulündedir. Plan hücreleri Implementation Notes "Plan hizalaması"ndadır.

## Açık kararlar

| # | Konu | Seçenekler | CT önerisi (bu paketin önerisi; karar değil) | Sahip | Bağımlılık / son tarih |
|---|---|---|---|---|---|
| K-1 | Rollerin yeri ve adları | (a) kiracı modül hakkı açılınca profil 3 sistem rolünü anahtarlarıyla oluşturur, üyelik elle (FU20 / FU22 / FU30 deseni, `ResolveDedicatedRolesAsync` `:796-867`) · (b) roller varsayılan şablonla her kiracıda · (c) roller elle kurulur | **(a)**, adlar `WarehouseSupervisor` / `ShippingPlanner` / `WarehouseOperator` (MOD-0178 §14.2 "rol adları öneri"). Rol yalnız hakkı olan kiracıda oluşur, anahtarları modülle birlikte gelir ve gider. Not: MOD-0178 §14.3 satır 2134 "yalnız yeni kiracılar, ROLE1" der; ROLE1 (`DefaultRoleProvisioningRule.cs:6-15`) varsayılan rol şablonunu yönetir. Profil `Module` kaynaklıdır ve var olan kiracılarda da hak olayıyla çalışır (FU20 emsali). Bu farkın sahip teyidi gerekir | MOD-0018 sahibi; teyit MOD-0178 sahibi | DL-1 başlamadan |
| K-2 | 7 dilli görünen adlar | Authorization Convention tablosu · başka metin | **Tablo.** tr değerleri MOD-0178'in kendi adları; öteki diller öneri. Kurumsal metin istenirse tablo ve yedi dosya birlikte düzeltilir | MOD-0018 sahibi | DL-1 başlamadan |
| K-3 | Beyan kümesi kuralı (S3 anahtarları) | (a) tam küme = bugünkü 20 (FU20 deseni); MOD-0178 S3'ü bildirince depo eşitlemesi kapalı-başarısız olur, Auth revizyonu gerekir · (b) bilinen küme = 20 + 3 S3 (`exceptions.read`, `activity.read`, `integration-monitor.read`); beyan 20'yi içermeli ve yalnız bilinen anahtarları taşımalı; bilinmeyen → ret | **(b).** MOD-0178 S3'ü açtığında Auth'un ayrı teslimi beklenmez ve her kiracıda depo eşitlemesi durmaz. Bilinmeyen anahtar yine kapalı-başarısızdır. S3 adları MOD-0178'de "öneri"dir; ad değişirse bu paket revize edilir | MOD-0018 sahibi; teyit MOD-0178 sahibi | DL-1 başlamadan |
| K-4 | Viewer'da şablondan gelen `System` kaynaklı atama | (a) bu paket dokunmaz; DL-1 başında dev verisinde salt okunur sayım; sayı > 0 ise ayrı geri alma işi · (b) bu pakette `BaselineGrantRetraction`'ı Viewer'a genelleştir (Q358 deseni: Off / DryRun / Apply, denetim satırı) · (c) hiçbir şey yapma | **(a).** İstenen kural yalnız `Module` kaynağını sayar; `System` satırını kaldırmak ROLE1 kararına (sistem rol içeriğine kendiliğinden dokunmaz) karşı yeni bir sahip kararı ister (Q358 emsali). Q-10a kişisel veri kararıdır; sayı > 0 çıkarsa beklemeden sahibe gelir | MOD-0018 sahibi + MOD-0178 sahibi | DL-1 başlamadan |
| K-5 | Olay gelmeyen kiracılardaki eski `Module` ataması | (a) bir sonraki hak olayında kalkar, kabul · (b) dağıtımdan sonra hakkı olan her kiracı için desteklenen bir yeniden eşitleme tetiklenir (operasyon adımı; Platform tarafı) · (c) başlangıçta tek seferlik geri alma servisi | **(b)**, DL-1 başında Platform'da desteklenen tetikleyici ölçülür (ölçülmedi). Tetikleyici yoksa (a) ve sahip kabulü. (c) yeni yazıcı ve yeni yapılandırma getirir, kapsamı büyütür | MOD-0018 sahibi + Platform sahibi | DL-1 kabulünden önce |
| K-6 | Token bayatlığı | (a) kabul: erişim token'ı en çok 120 dakika eski izni taşır (FU13 sınırı; FU20 emsali) · (b) eşitleme rol atama sürümünü artırır | **(a).** (b) eşitleme dosyasına yeni yazma çağrısı ekler, yazıcı envanterini (`:413-415`) değiştirir ve her hak olayında bütün oturumları etkiler | MOD-0018 sahibi | DL-1 başlamadan |
| K-7 | `supplychain.shipments.read` (MVP-6 anahtarı) | (a) bu paket vermez; elle verilir ya da MVP-6 hakkıyla gelir · (b) `WarehouseSupervisor` ve `ShippingPlanner` şablonuna çapraz modül bağımlılığı olarak eklenir (yaşam döngüsü profili deseni) | **(a).** Ad alanı MVP-6'nındır (PKS-001 §4); profil yalnız `warehouse.*` taşır. MOD-0178 §14.2 bu kararı Auth'a bırakır (satır 2091-2094) | MOD-0018 sahibi; bilgi MOD-0178 ve MVP-6 sahipleri | DL-1 başlamadan |
| K-8 | Roller ekranındaki `RoleNames` köprüsü | (a) FU27 §5.5 ekler · (b) bu paket ekler · (c) önce birleşen ekler, öteki yalnız giriş ekler | **(c).** FU30 K-9 ile aynı öneri; tek kopya kalır. Köprü yokken Roller ekranı saklı İngilizce adı gösterir (bugünkü bütün ayrılmış rollerde böyle) | MOD-0018 sahibi + Hazine CT | DL-1 başlamadan |
| K-9 | FU27 / FU29 / FU30 ile dosya sırası | sıra kararı · önce birleşen kazanır | **Önce birleşen kazanır.** Anlam çakışması yok; aynı listelere ve köprülere ekleme yapılır. Liste sayıları (`EntitlementOnlyViewerPermissions`, `ReconciliationRoleNames`) kod anında yeniden ölçülür | MOD-0018 sahibi + CT · Auth | Bilgi |
| K-10 | Kayıt satırı `MOD-0018-FU31` | — | Ayrı değişiklikle yazılır ve onay satırından önce main'e girer | CT · Auth | Onay satırından önce |
| K-11 | Hedef tarih | — | TBD. MOD-0178 DL-4 kabulü bu paketin koduna bağlıdır; tarih MOD-0178 sahibiyle birlikte konur | MOD-0018 sahibi | Onay öncesi |
| K-12 | Elle atama 409 davranışı | (a) belgelenir, kod değişmez; yöneticiye teslim notunda söylenir · (b) `AssignPermissionCommand` var olan `Module` satırını `Manual`'a çevirir | **(a).** (b) FU29'un işleyicisine dokunur ve başka modüllerin `Module` satırlarının anlamını değiştirir | MOD-0018 sahibi | DL-1 başlamadan |
| K-13 | XMC-001 izninin kaydı | İzin yalnız MOD-0178 paket metninde (§7 satır 605, §19.5 satır 2914-2915) | Onay satırının notu MOD-0178 satırlarını ve tarihi anar; ayrı karar dosyası gerekmez, sahip isterse yazılır | CT · Auth + MOD-0178 sahibi | Onay satırından önce |
| K-14 | Rol açıklamasının dili (`Role.Description`) | saklı İngilizce (bugünkü desen) · 7 dil | **Saklı İngilizce, kapsam dışı** (FU30 K-15 ile aynı) | MOD-0018 sahibi | Bilgi |
