---
id: MOD-0018-FU32
name: Warehouse CRM Barcode Count Recall Role Grants
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: draft
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-11-30
target: TBD
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0178, MOD-0182, MOD-0181, MOD-0177, MOD-0179]
---

# MOD-0018-FU32 — Warehouse CRM Barcode Count Recall Role Grants

> **`status: draft` — kod izni değildir, onay da değildir.** Bu paket sahibin «onayla» sözü, bağımsız inceleme (CT-APR-02) ve
> CT-APR-01 onay satırı olmadan geliştirmeye hazır sayılmaz. Paketi yazma izni sahip kararı 3'tür
> (`docs/records/decisions/2026-11/mod-0018-fu32-decisions-04.md`); o kayıt kod, push ve PR izni vermez. `branch` alanı paket
> metninin dalıdır; kod dalı dilimde ayrıca açılır (öneri `feature/pss/mod-0018-fu32-role-grants`).
>
> **Kapsamın dayanağı (değiştirilmez, genişletilmez, daraltılmaz):** sahip kararları 01 (kapsam, iki dilim), 02 (kapsam beş dilime
> genişledi), 03 (MOD-0182 sahibinin T-1 / T-2 teyidi), 04 (paket şimdi yazılır, FU31 DL-2 kabulüyle paralel; denetim ayrı alt ajan):
> `docs/records/decisions/2026-11/mod-0018-fu32-decisions-01.md`, `…-02.md`, `…-03.md`, `…-04.md`.
>
> **Yöntem kaynağı.** FU31 (`execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md`,
> sha256 `07db37117210ccad…`, sahip onaylı 2026-11-16) ile aynı yöntem: hakla açılan sistem rolleri, hak profili, aynı adlı
> sistem dışı rolün atlanması, var olan kiracılarda uzlaştırma, yerel kesin + merkezi en iyi çaba denetim, kapalı yazıcı envanteri.
>
> **DCP-002 kimlik notu.** Ön kontrol bu paketten hemen önce yeniden koşuldu (2026-11-30):
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU32 --name "Warehouse CRM Barcode Count Recall Role Grants"
> --parent MOD-0018` → `OK  MOD-0018-FU32: proven against Blueprint/registry.` (çıkış 0). Keşif kayıt 01'dedir (sha256 `8ef90c8e…`,
> mükerrer iş yok). Kayıtta `MOD-0018-FU32` satırı yok (`grep -n "MOD-0018-FU3" execution/registries/module-id-registry.md` → yalnız
> FU31 satırı, satır 94); satır ayrı değişiklikle yazılır (K-9).
>
> **Golden Reference kararı (Slim / Compact).** İkisi de değil. Bu FU arka uç yetki işidir; ön yüzde yalnız yeni sistem rollerinin
> adı ve açıklaması köprüsü değişir. Yeni sayfa, DataTable, form ya da ön yüz rotası yok; sayılacak form alanı olmadığı için
> `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir (FU20 / FU30 / FU31 deseni); `data_mode` yazılmadı,
> çünkü yeni liste ekranı yok. Dokunulan kayıtlar mevcut `Role`, `RolePermission` ve `AuthAuditLog`'dur.
>
> **Ölçüm tabanı.** Çalışma ağacı HEAD `576552baa` (dal `chore/ct/auth-ct-01`; `git rev-list --left-right --count HEAD...origin/main` →
> `100 349`; origin/main `2cea20b67`, 2026-11-30 11:23). FU31 DL-1 kodu bu dalda var, origin/main'de **yok** (ör.
> `PutawayPickingPackingEntitlementGrantProfile.cs` origin/main'de yok). Aksi yazılmadıkça her `dosya:satır` HEAD `576552baa`'dan
> numaralı okumayla ya da `grep -n` ile alındı; FU31'in dokunduğu dosyalarda atıf `@576552baa` ile sabitlendi. InventoryService
> ve Platform'daki atıf yapılan dosyalar HEAD ile origin/main arasında aynıdır (`git diff --stat HEAD origin/main -- <dosyalar>` boş).
> Kaynak paketlerden MOD-0177-FU01 ve MOD-0182'nin origin/main sürümü bu dalınkinden yenidir; ikisi origin/main'den okundu (Implementation Notes).

## Module Summary

Bu FU, beş depo / kalite modülünün Auth'a bıraktığı rol eşlemelerini tek pakette, FU31'in yöntemiyle kapatır. Kapsam sahip
kararlarıyla sabittir (kayıt 01 karar 1, kayıt 02 karar 2):

| Dilim | Ne | Kaynak istek | Anahtar bugün kodda (HEAD `576552baa`) | Hedef rol bugün kodda |
|---|---|---|---|---|
| DL-1 | CRM anahtarları `crm.account.lookup-validation` ve `crm.account-ship-to.read` → `ShippingPlanner`, `WarehouseSupervisor` | MOD-0178-FU01 Q-5 | `crm.account.lookup-validation` **var** (`CrmManifestProvider.cs:66`, ModuleCode `CRM` `:70`, `ApiPermissions` `:80-83`); `crm.account-ship-to.read` **yok** (servislerde 0 eşleşme; MOD-0149 §32 DL-3b ekler) | Var: FU31 rolleri (`PutawayPickingPackingEntitlementGrantProfile.cs:53-55@576552baa`) |
| DL-2 | `warehouse.barcode.*` → `WarehouseOperator` (okutma, cihaz kaydı), `WarehouseSupervisor` (cihaz, ayar, etiket, aşım onayı, iz) | MOD-0182 Q-14; teyit kayıt 03 T-1, T-2 | **Yok**: `warehouse.barcode` ve `BARCODE-RFID` servislerde 0 eşleşme (HEAD ve origin/main) | Var: FU31 rolleri |
| DL-3 | Üç sayım rolü (Sayan, Sayım sorumlusu, Onaylayıcı) | MOD-0181 DL-4 kapısı, §14 | Var: 16 `cycle-count.*` anahtarı (`CycleCountPermissions.cs:12-57`, `Implemented` `:76`); manifest `CYCLE-COUNTING` (`CycleCountingManifestProvider.cs:23`) 16 ayrı anahtar bildirir | Yok |
| DL-4 | Beş geri çağırma rolü + D-4 (`crm.account.lookup-validation` dört role) | MOD-0177 §14.3; MOD-0177-FU01 §7 D-4, AC-30 | Var: 22 `recall.*` anahtarı (`RecallPermissions.cs:11-53`, `All` `:56-61`, `Implemented` `:71`); manifest `RECALL-READINESS` (`RecallReadinessManifestProvider.cs:23`) 22 ayrı anahtar bildirir | Yok |
| DL-5 | 3PL iş ortağı okuması (A-2): `mdm.business-partners.read` → MOD-0179 sahibinin adlandıracağı rol | MOD-0049-FU01 X-10, A-2; MOD-0179 X-16, Q-13 | **Yok**: `mdm.business-partners.*`, `business-partner-master` ve `THIRD-PARTY-LOGISTICS` servislerde 0 eşleşme | Tanımsız (K-2) |

**Tek yöntem, iki yapı taşı (tek öneri).**

1. **Çapraz modül hibe kuralı** (DL-1, DL-2, DL-4'ün D-4 kısmı, DL-5): sağlayıcı modülün anahtarları, tüketici modülün sistem
   rolüne `GrantSource = Module`, `SourceModuleCode = <sağlayıcı kod>` ile verilir. Satır **yalnız iki modülün hakkı da** kesin
   okumada varken durur; rol yaratılmaz (rol tüketici profilinindir). Kural tablosu Authorization Convention "Çapraz kural tablosu"ndadır.
2. **Hakla açılan rol profili** (DL-3, DL-4): FU31 depo profilinin yolu (`ReconcileWarehouseProfileAsync` `EntitlementPermissionSyncService.cs:1063-1103@576552baa`,
   `ResolveWarehouseRolesAsync` `:1146-1183@576552baa`, `RevokeWarehouseModuleAsync` `:1107-1131@576552baa`) profil parametreli hale gelir;
   `CYCLE-COUNTING` ve `RECALL-READINESS` iki yeni profil örneğidir. Depo profilinin davranışı bit bit aynı kalır.

**Kullanıcı:** Kiracı yöneticisi, ilgili modül hakkı açılınca yeni hazır rolleri (3 sayım, 5 geri çağırma) rol ekranlarında kendi
dilinde, açıklamasıyla görür ve kişilere elle verir. Sevkiyat planlayıcısı ve depo sorumlusu, kiracıda CRM hakkı da varsa CRM'den
alıcı seçer (MOD-0178-FU01 §8.4 çizim kapısı); depo çalışanı barkod okutur ve cihaz kaydeder; kalite ekipleri geri çağırma
vakasında CRM müşterisine kayıt yazabilir (MOD-0177-FU01 §7 D-4). Görüntüleyici (Viewer) kuralları değişmez.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- Çapraz modül hibe kuralı: saf kural tablosu, eşitlemenin kesin hak listesiyle koşan geçişi, sağlayıcı ya da tüketici hakkı
  düşünce geri alma, `EntitlementSyncConsumer`'ın `Grant` dalından çağrı.
- FU31 depo yolunun profil parametreli genelleşmesi ve iki yeni profil (`cycle-counting`, `recall-readiness`), sekiz yeni sistem
  rolü, aynı adlı sistem dışı rolün atlanması, var olan kiracılarda uzlaştırma (DL-4'te K-1'e bağlı), denetim satırları.
- Sekiz yeni rolün `SharedResource` görünen adı ve açıklaması (7 dil) ve üç rol ekranı köprüsünde girişleri.
- MOD-0177-FU01 AC-30 kontrolünün Auth verisi üzerindeki salt okuma sorgu biçimi (DL-4 teslim kaydında; MOD-0177-FU01 §14 "sorgunun
  biçimi Auth sahibinin").

**Kaynak modül sahiplerinin (değişmez, bu paket dokunmaz):**

- Anahtar beyanları ve manifestler: MOD-0149 (`CrmManifestProvider.cs`, Platform; `crm.account-ship-to.read` satırı MOD-0149 §32
  DL-3b'dir), MOD-0182 (`warehouse.barcode.*`, manifest `BARCODE-RFID`), MOD-0181 (`CycleCountPermissions.cs`,
  `CycleCountingManifestProvider.cs`), MOD-0177 (`RecallPermissions.cs`, `RecallReadinessManifestProvider.cs`), MOD-0049-FU01
  (`mdm.business-partners.*`, manifest `business-partner-master`), MOD-0179 (manifest `THIRD-PARTY-LOGISTICS`).
- Uçlarda `[HasPermission]` zorlaması, ekranların çizim kapıları (UAS-001), MOD-0177-FU01 AC-30 kontrolünü koşmak (MVP-1 CT).

**Kapsam dışı:**

- `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `services/Diten.CrmService/**`,
  Gateway, yeni ekran, gezinme, sayfa yardımı, Platform denetim ekranı etiketleri (yeni olay adı yok).
- Görüntüleyici dışlama listelerinin (`EntitlementOnlyViewerPermissions`, `ViewerAutoGrantExcludedPermissions`) değişmesi; kiracının
  kendi tanımladığı rollere otomatik ekleme (kayıt 02 madde 4); kullanıcıya rol ataması; token içeriği.
- FU31 DL-2 koşucusu (`q10a`), FU27, FU29, FU30 kapsamları.

## Owned Objects

| Nesne | Sahip | Kesin değişmez |
|---|---|---|
| `CrossModuleRoleGrantRules` (yeni, saf tablo) | Auth `Application/Common/Services` | Kural = (sağlayıcı modül kodu, tüketici modül kodu, rol adı, anahtar kümesi). Satır yalnız iki hak da kesin okumada varken ve rol `IsSystem = true` iken; anahtar kümesi ∩ sağlayıcının etkin katalog anahtarları; rol yaratılmaz |
| Çapraz kural geçişi `ReconcileCrossModuleGrantsAsync` (yeni arayüz üyesi) | Auth `EntitlementPermissionSyncService` | Yalnız kesin hak listesiyle çağrılır (iki toplu eşitlemenin sonu ve tüketicinin `Grant` dalı); eksik satırı ekler, kuralın artık tutmadığı satırı (önce kayıt) siler; `Manual`, `System` ve başka kaynaklı satıra dokunmaz |
| Hakla açılan rol profili (genelleşmiş FU31 yolu) | Auth `EntitlementPermissionSyncService` + profil dosyaları | Depo profilinin bugünkü davranışı, denetim kimlikleri (`fu31-` öneki, `PutawayPickingPackingEntitlementGrantProfile.cs:216-246@576552baa`) ve testleri aynen |
| `CycleCountingEntitlementGrantProfile` (yeni) | Auth | `ModuleCode = "cycle-counting"`; bilinen küme 16 anahtar; 3 sistem rolü (Authorization Convention) |
| `RecallReadinessEntitlementGrantProfile` (yeni) | Auth | `ModuleCode = "recall-readiness"`; bilinen küme 22 anahtar; 5 sistem rolü |
| 8 yeni sistem rolü | Auth, kiracı başına sistem rolü | Kullanıcı ataması otomatik değil; aynı adlı sistem dışı rol atlanır, `role_provisioning_skipped` bir kez |
| Modül ve çapraz kaynaklı haklar | Auth | Kiracı sınırlı; `GrantSource = Module`; `SourceModuleCode` = sağlayıcı ya da profil modül kodu |
| Denetim satırları | Auth `authAuditLogs` (kesin) + Platform merkezi günlüğü (en iyi çaba) | Deterministik kimlik; öneki profil / kural başına (`fu32-cc-`, `fu32-rr-`, `fu32-x-`); tekrar, eşzamanlı ve çökme sonrası koşu ikinci satır üretmez |
| 8 `RoleName_{RoleName}` + 8 `RoleDescription_{RoleName}` × 7 dil | Web `SharedResource` | İngilizce dışı değer `en` ile aynı olamaz |

**Yazma komutu yok. Sorgu, uç, DTO, ön yüz rotası yok.** Yeni kalıcı varlık yok.

## Entity Fields

Yeni varlık yok. Mevcut alanların bu paketteki değerleri:

| Nesne / alan | Değer ya da kural |
|---|---|
| `Permission.Module` | Manifest kodunun küçük harfi (`InternalPermissionsController.cs:74`): `crm`, `barcode-rfid`, `cycle-counting`, `recall-readiness`, `business-partner-master`; eşitleme `ModulePermissionResolver.NormalizeModuleCode` ile karşılaştırır (`ModulePermissionResolver.cs:50`) |
| `Permission.Action` | Anahtarın son kesimi (`PermissionKeyParser.cs:39-41`); `recall.lots.status.read` → eylem `read`, kaynak `lots.status` |
| `Role.Name` / `.IsSystem` | 8 yeni ad (Authorization Convention); sistem rolü; aynı adlı `IsSystem = false` rol atlanır (FU31 kuralı, `EntitlementPermissionSyncService.cs:1169-1177@576552baa`) |
| `Role.DisplayName` / `.Description` | Saklı değer İngilizce (FU31 deseni); ekran sistem rolünde kaynak eşlemesini gösterir |
| `RolePermission.TenantId` | Eşitleme çağrısının kiracısı; sabit ya da varsayılan kiracı yok |
| `RolePermission.GrantSource` / `.SourceModuleCode` | Çapraz satır: `Module` + sağlayıcı kodu (`crm`, `barcode-rfid`, `business-partner-master`). Profil satırı: `Module` + `cycle-counting` / `recall-readiness` |
| `RolePermission.IsDeleted` / `.DeletedAt` | Eşitlemenin silmesi bugün fiziksel silmedir (FU31 K-15 kaydı; `RolePermissionRepository.cs` `TryRemoveByIdAsync`); bu paket bunu değiştirmez, her silmeden önce denetim satırı yazar |
| `AuthAuditLog` | `role_created`, `role_permission_granted`, `role_permission_revoked`, `role_provisioning_skipped` (`RoleAuditEvents.cs:18-28@576552baa`); yeni olay adı yok |

## Repo Scope

Bu planlama görevi yalnız bu paketi yazar. Sonraki, ayrı onaylı teslim aşağıdaki **joker içermeyen** listeyle sınırlıdır. "yeni"
yazılmayan dosya HEAD `576552baa`'da mevcuttur.

**DL-1 — Auth üretim kodu (çapraz modül kuralı, CRM):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/CrossModuleRoleGrantRules.cs` — **yeni**; saf tablo;
  DL-1'de C-1, C-2 satırları.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — yeni
  `ReconcileCrossModuleGrantsAsync`; `SyncTenantModulesAsync` (`:498-554@576552baa`) ve `SyncTenantModulesWithKeysAsync`
  (`:556-610@576552baa`) sonunda çağrı (hata biriktirme, FU31 F-3 deseni); `RevokeModuleAsync` (`:437-496@576552baa`) sağlayıcı ya da
  tüketici kodunda kural satırlarını önce kayıtla siler (bugünkü genel dal yalnız Admin / Viewer'ı temizler, `:468-495@576552baa`);
  `RevokeStaleModulesAsync` (`:614-661@576552baa`) değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IEntitlementPermissionSyncService.cs` — yeni üye
  (varsayılan gövdesiz; iki sahte sınıf mekanik güncellenir, aşağıda).
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs` — `Grant` dalında
  (`:153-167`) modül verme ya da geri almadan sonra kesin listeyle `ReconcileCrossModuleGrantsAsync`; `Revoke` (`:168-170`) ve
  `Reconcile` (`:171-175`) dalları değişmez (`Reconcile` toplu eşitlemenin içinden geçer).

**DL-1 — Auth testleri:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/CrossModuleRoleGrantRulesTests.cs` — **yeni**.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementSyncConsumerTests.cs` — `FakeSync` (`:502`) yeni
  üye ve `Grant` dalı testleri.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRoleTemplateOnceTests.cs` — `NoSync` (`:350`) yalnız yeni
  üye (mekanik).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleGrantsFu32MongoTests.cs` — **yeni**; sabit veritabanı
  `diten_auth_fu32_itest`; ayrı sahipli loopback Mongo, uygulama portu 27017 yasak (FU31 deseni
  `PutawayPickingPackingPermissionOnboardingMongoTests.cs:39-47@576552baa`).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — kapalı yazıcı envanteri (`PackCorrectionFu31DepotWriterCalls` `:422-427@576552baa`; `FrozenWriterCalls` içindeki eşitleme satırları
  `:447-448@576552baa`) kod anında ölçülen sayıyla ve gerekçe yorumuyla; FU31 AC-27 testine (`:140-160@576552baa`) yeni profil ve kural
  dosyaları eklenir (kullanıcı-rol yazıcısı 0).

**DL-2 — Auth (barkod):** `CrossModuleRoleGrantRules.cs` C-3, C-4 satırları; `CrossModuleRoleGrantRulesTests.cs`,
`EntitlementPermissionSyncServiceTests.cs`, `RoleGrantsFu32MongoTests.cs` barkod vakaları. Üretim kodunda başka dosya yok.

**DL-3 — Auth üretim kodu (sayım rolleri ve profil genelleşmesi):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/DedicatedRoleEntitlementProfile.cs` — **yeni**; profil
  sözleşmesi (modül kodu, bilinen küme, roller, Viewer kuralı, denetim öneki, daraltma adımı var / yok).
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/CycleCountingEntitlementGrantProfile.cs` — **yeni**.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` —
  yalnız profil sözleşmesine bağlanma; anahtarlar, roller, `fu31-` kimlikleri değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` — depo yolu
  yöntemlerinin profil parametresi (`:1031-1500@576552baa` aralığı); `GrantModuleAsync` (`:170`), `GrantModuleWithKeysAsync` (`:209`),
  `GrantPermissionsToRolesAsync` (`:360`), `RevokeModuleAsync` (`:447`) profil seçimi; `ReconciliationRoleNames` (`:99-117@576552baa`)
  3 ad; `IsCompositeSpecialModule` (`:1017-1022@576552baa`) yeni kod. Depo daraltma adımı (`NarrowViewerPersonalDataReadAsync`
  `:1036@576552baa`) yalnız depo profilinde koşar.

**DL-3 — testler ve Web:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/CycleCountingEntitlementGrantProfileTests.cs` — **yeni**.
- `EntitlementPermissionSyncServiceTests.cs`, `RoleGrantsFu32MongoTests.cs` (sayım vakaları), yazıcı envanteri (yukarıdaki dosya).
- Değişmeden yeşil kalacak gerileme: `PutawayPickingPackingEntitlementGrantProfileTests.cs`, `PutawayPickingPackingPermissionOnboardingMongoTests.cs`,
  `ProductAbbreviationEntitlementGrantProfileTests.cs`, `ProductLegalEntityScopeEntitlementGrantProfileTests.cs`,
  `ProductIdentityLifecycleEntitlementGrantProfileTests.cs` (hepsi `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/`).
- `frontend/Diten.Web/Resources/SharedResource.en.resx`, `…tr.resx`, `…fr.resx`, `…es.resx`, `…zh.resx`, `…ar.resx`, `…ru.resx` — her
  birine 3 `RoleName_` + 3 `RoleDescription_` satırı (bugün en `:567-576@576552baa`).
- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:152@576552baa`),
  `frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:32@576552baa`, `RoleDescriptions` `:45@576552baa`),
  `frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml` (`RoleNames` `:72@576552baa`, `RoleDescriptions` `:82@576552baa`) — giriş.
- `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs` — beklenen rol kümesi bugün yalnız depo profilinin kaynağından
  okunur (`:24@576552baa`); iki yeni profil kaynağı eklenir.

**DL-4 — Auth ve Web (geri çağırma rolleri, D-4):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RecallReadinessEntitlementGrantProfile.cs` — **yeni**.
- `CrossModuleRoleGrantRules.cs` C-5…C-8 satırları; `EntitlementPermissionSyncService.cs` profil seçimi, `ReconciliationRoleNames` 5 ad,
  `IsCompositeSpecialModule`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RecallReadinessEntitlementGrantProfileTests.cs` — **yeni**;
  `EntitlementPermissionSyncServiceTests.cs`, `RoleGrantsFu32MongoTests.cs` (geri çağırma ve D-4 vakaları, AC-30 sorgusu), yazıcı envanteri.
- Web: yedi `SharedResource.{lang}.resx` dosyasına 5 `RoleName_` + 5 `RoleDescription_`; üç `_IndexL10n.cshtml` köprüsü; guard testi.

**DL-5 — bekler:** `CrossModuleRoleGrantRules.cs` C-9 satırı ve testleri, ya da K-2 cevabı bir MOD-0179 profil rolü gerektirirse
ayrı paket revizyonu. Dosya listesi K-2 cevabıyla kesinleşir.

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, Blueprint çalışma kitapları, DCP'ler, backlog.
- `execution/registries/module-id-registry.md`, `execution/approvals/**` (`approvals.tsv`, `reviews.tsv`),
  `execution/domains/platform-shared-services/domain-config.md` — bu görevde. Kayıt satırı ayrı değişiklikle (K-9).
- Bütün öteki paketler (FU31 dahil) ve `docs/records/**`.
- Repo Scope dışındaki bütün Auth dosyaları: `DefaultRolePermissionTemplate.cs` (Görüntüleyici listeleri değişmez), token üretimi /
  yenileme, rol ve kullanıcı-rol işleyicileri (FU29 alanı), `RoleProvisioningService.cs`, `DataSeeder.cs`,
  `FullCatalogPermissionGrantService.cs`, `Persistence/DependencyInjection.cs` (`AddPersistence` parmak izi),
  `Infrastructure/DependencyInjection.cs`, FU31 DL-2 koşucu dosyaları, `RoleAuditEvents.cs`, `appsettings*`, gizli bilgiler.
- `services/Diten.InventoryService/**`, `services/Diten.Platform/**` (`CrmManifestProvider.cs` dahil), `services/Diten.MdmService/**`,
  `services/Diten.CrmService/**`, `gateway/**` (`ocelot.json` yalnız `integration-agent`).
- `frontend/**` — Repo Scope'taki Web dosyaları dışında; o dosyalarda yalnız rol adı / açıklaması satırları. `_Layout.cshtml` donuk.
  `frontend/Diten.Web/Resources/Views/Platform/AuditLog/**` değişmez (yeni olay adı yok).
- Katalog / hak eşitlemesi çalıştırma, rol üyeliği, kiracı verisi, Production / Staging.

## Dependencies

| Bağımlılık | Durum (ölçüm 2026-11-30, HEAD `576552baa`) | Etki |
|---|---|---|
| MOD-0018-FU31 DL-1 kodu | Bu dalda (`75479b7e9`, `bf9f67944`); origin/main'de yok | Bütün dilimler FU31 profil yolunun üstüne kurulur; FU32 kodu FU31 DL-1 ile aynı tabana (ya da main'e girdikten sonra main'e) yazılır |
| MOD-0018-FU31 DL-2 | Kabulde (kayıt 04 karar 4); kod `feature/pss/mod-0018-fu31-viewer-outbound-retraction-runner` dalında | Dosya çakışması yok (FU32 koşucuya dokunmaz); sıra bilgisi |
| `crm.account.lookup-validation` | CRM manifestinde (`CrmManifestProvider.cs:66`, `:80-83`; ModuleCode `CRM` `:70`) | DL-1 bugün bu anahtarla çalışır |
| `crm.account-ship-to.read` | Kodda yok; MOD-0149 §32.3 DL-3b ekler (MOD-0149 satır 878, AC-ST-10 satır 897) | DL-1 kural kesişimi: anahtar katalogda yokken satır yazılmaz, hata yok (AC-6); MOD-0178-FU01 DL-3 kabulü bu satıra bağlı |
| `warehouse.barcode.*`, manifest `BARCODE-RFID` | Kodda yok (HEAD ve origin/main). MOD-0182 künyesi DL-1'i "VERIFIED (3395f5cd7 …)" yazar; bu commit bu klonda yok (`git cat-file` → yok) | **DL-2 kodu, anahtarlar ve manifest main'e girmeden yazılmaz**; anahtar adları MOD-0182 §14'ten (origin/main sürümü) |
| `cycle-count.*`, manifest `CYCLE-COUNTING` | Var (16 anahtar) | DL-3 bugün yazılabilir; MOD-0181 DL-4 kabul kapısı bu dilimdir (MOD-0181 §24) |
| `recall.*`, manifest `RECALL-READINESS` | Var (22 anahtar) | DL-4 bugün yazılabilir; K-1'e bağlı |
| `mdm.business-partners.*`, `business-partner-master`, `THIRD-PARTY-LOGISTICS` | Kodda yok | DL-5 bekler (K-2 ve iki modülün kodu) |
| MOD-0018-FU27 / FU29 / FU30 | Kodu yok ya da ayrı dalda | Ortak dosya: `EntitlementPermissionSyncService.cs`, `SharedResource.*.resx`, üç köprü, yazıcı envanteri. Önce birleşen kazanır; sayılar kod anında yeniden ölçülür |
| Auth denetim defteri | `auth-kullanici-iletimi` `b`; `auth-gunlugu`, `auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`) | Yazma komutu eklenmez; defter değişmez (Audited Events) |

## Runtime Constraints

**Kiracı izolasyonu (multi-tenancy).** Eşitleme kiracıyı yalnız çağrının `tenantId`'sinden alır; roller
`GetByNameAndTenantAsync(ad, tenantId)` ile okunur; rol-izin okuması ve silmesi `Id + TenantId` süzgeçlidir; okuma silinmemiş
satırla sınırlıdır. Sabit ya da varsayılan kiracı yok. Bu paket uç açmaz; kiracılar arası erişim bu yoldan mümkün değildir ve mevcut
uçların "başka kiracı → 404" kuralı değişmez. Silme: eşitlemenin rol-izin silmesi bugün fiziksel silmedir (FU31 K-15 kararı, yalnız
denetim satırıyla); bu paket yeni silme türü getirmez, kiracı verisine fiziksel silme eklemez.

**Çapraz kural geçişinin sırası (tek öneri).** Girdi: kiracı, **kesin** hak listesi (normalize modül kodları), aktör.

1. Katalog bir kez okunur; her kural için sağlayıcının etkin katalog anahtarları (`!IsDeleted`, `Scope = Tenant`,
   `Module = sağlayıcı kod`, `CanBeGrantedToHumanRole`, `ExplicitGrantOnlyPermissions` dışı) ∩ kural kümesi = istenen küme.
2. Rol `GetByNameAndTenantAsync(rol, tenantId)`; yoksa geçilir (rol yaratılmaz); `IsSystem = false` ise geçilir, ona hiçbir şey
   yazılmaz ve satır yazılmaz (atlama satırını tüketici profilinin kendi yolu yazar, FU31 `:1169-1177@576552baa`).
3. Sağlayıcı **ve** tüketici kesin listede ise: eksik satır `RolePermission.ModuleGrant(rol, izin, tenantId, aktör, sağlayıcı)` ile
   eklenir, sonra `role_permission_granted` kaydı (+ tamamlama geçişi, FU31 "Yerel kesinlik"). Rol aynı izni başka kaynakla taşıyorsa
   dokunulmaz (bugünkü `:424-428@576552baa` kuralı).
4. Biri listede yoksa ya da anahtar artık istenen kümede değilse: o rolde `Module` + sağlayıcı kaynaklı **ve kural kümesindeki**
   satır önce `role_permission_revoked` kaydıyla, sonra silinir. Kural dışı satıra (ör. yöneticinin elle verdiği, başka modülün) dokunulmaz.
5. Hata: bir kuralın hatası öbür kuralları durdurmaz; biriktirilir ve çağrının sonunda fırlatılır (FU31 F-3 deseni).

**Ne zaman koşar.** (a) `SyncTenantModulesAsync` ve `SyncTenantModulesWithKeysAsync` sonunda (bayat geri alma geçişinden sonra);
(b) `EntitlementSyncConsumer` `Grant` dalında, modül verme ya da geri almadan sonra, aynı kesin okumanın listesiyle
(`EntitlementSyncConsumer.cs:102`, `:157-166`); okuma kesin değilse hiçbir şey yapılmaz (`:103-108`). (c) `RevokeModuleAsync(kod)`
liste istemez: kod bir kuralın sağlayıcısı ya da tüketicisiyse o kuralın satırlarını siler (yalnız daraltır).
**Ölçüm (neden gerekli):** bugün `RevokeStaleModulesAsync` bayat kodu bütün `ReconciliationRoleNames`'te bulur ama genel
`RevokeModuleAsync` yalnız Admin / Viewer'ı temizler (`:468-495@576552baa`); CRM hakkı düşünce depo rolündeki `crm` satırı kalırdı.
Tek modüllük `GrantModuleWithKeysAsync` öbür modüllerin hakkını bilmez (`:184@576552baa`); sıra bağımsızlığını yalnız kesin listeli
çağrı sağlar (AC-2).

**Hakla açılan rol profili (DL-3, DL-4).** FU31 depo yolunun sırası aynen, profil başına: katalog → (yalnız depo) Viewer daraltma →
tanımlayıcı denetimi (bilinen kümenin boş olmayan alt kümesi; bilinmeyen, büyük harfli ya da joker anahtar ret; eksik anahtar hata
değil, roller kesişimi alır — FU31 K-3) → katalog tanımı denetimi (`Scope = Tenant`, `Module = profil kodu`) → Admin (beyanın tamamı)
ve Viewer (`read` eylemliler eksi `ViewerAutoGrantExcludedPermissions`) → sistem rolleri (şablon ∩ beyan; aynı adlı sistem dışı rol
atlanır, `role_provisioning_skipped` bir kez) → denetim tamamlama. Rol yalnız verme yolunda yaratılır; geri alma ve daraltma rol
yaratmaz. Hak düşünce Admin, Viewer ve profil rollerindeki `Module` + profil kodu satırları silinir; rol durur (FU31 davranışı).

**Var olan kiracılar.** Yeni roller ve çapraz satırlar o kiracının bir sonraki kesin hak olayında (`Grant` / `Reconcile`,
`EntitlementSyncConsumer.cs:153-175`) ya da sağlama eşitlemesinde (`InternalEventsController.cs:301`) kurulur; yeni koşucu yok.
**DL-4 istisnası:** MOD-0177 §14.3 başlığı "only new tenants" (ROLE1) der; K-1 cevaplanmadan DL-4 kodlanmaz (AC-25).
**DL-3 notu:** MOD-0181 §14 da "yalnız yeni kiracılar" yazar (satır 1008); kayıt 02 bu farkı sormadı; K-4.

**İlk geçişte geriye dönük kayıt.** Bugün `cycle-counting` ve `recall-readiness` hakkı olan kiracılarda Admin / Viewer satırları genel
döngüyle, denetimsiz yazılmıştır. Profile geçişten sonraki ilk koşuda tamamlama geçişi bu satırlar için bir kez `recordedLate` kaydı yazar
(FU31 ilk koşusu emsali).

**Token.** Eşitleme rol atama sürümünü artırmaz; erişim token'ı en çok 120 dakika eski izni taşır (FU31 K-6 emsali; K-10).

**Mimari sabit testler.** `AddPersistence` parmak izi (`ProductIdentityEntitlementReconciliationCommandContractTests.cs:700@576552baa`)
değişmez: bu paket `Persistence/DependencyInjection.cs`'e dokunmaz. Kapalı yazıcı envanteri (`:121@576552baa`) eşitleme dosyasındaki çağrı
sayısı değişirse kırmızı verir; satırlar kod anında ölçülüp gerekçeyle güncellenir. Yeni profil ve kural dosyaları saf statiktir:
envanterde satırları olmaz.

## Layout & Shell Contract

`shell: none`. Bu FU Razor görünümü, ön yüz rotası, DataTable ya da gezinme öğesi sahiplenmez ve hiçbir `.cshtml` dosyası
oluşturmaz. Yalnız Repo Scope'taki mevcut `_IndexL10n.cshtml` köprülerine giriş eklenir. O ekranlar zaten
`Layout = "_LayoutTenantShell"` kullanır (`Views/Governance/Roles/Index.cshtml:8`, `RoleAssignments/Index.cshtml:8`,
`UserRoleAssignments/Index.cshtml:7`) ve bu değişmez. Yazılacak yeni `Layout = "..."` satırı yoktur.

## Backend File Convention

- CRUD değildir ve CQRS klasörü açmaz. `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`, `Validators/`
  yoktur. Profiller ve kural tablosu `Application/Common/Services` altında saf, statik eşlemedir (FU20 / FU31 deseni). Kalıcılık yalnız
  mevcut `EntitlementPermissionSyncService` üzerinden yapılır.
- Profil biçimi `PutawayPickingPackingEntitlementGrantProfile.cs:16-202@576552baa` ile aynıdır: `ModuleCode`, `PermissionPrefix`, anahtar
  sabitleri, `KnownKeys`, `DedicatedRoles` (rol adı, görünen ad, açıklama, anahtar kümesi), `AppliesTo`, `ValidateDeclaredPermissionSet`,
  `ValidatePermissionDefinitions`, `AdminKeys`, `ViewerKeys`, `RoleKeys`.
- Profil InventoryService'e proje başvurusu almaz; anahtar dizeleri Auth tarafında sabittir ve kaynak paketlerin §14'ünden ve
  manifestlerden ölçülür. İptal belirteci depo sınırına kadar taşınır.

## Frontend File Contract

Yeni ekran, sayfa ya da ön yüz rotası yok. Ön yüz işi sekiz yeni rolün adı ve açıklamasıdır; FU31'in kurduğu üç köprüye giriş
eklenir (Rol izinleri, Kullanıcı rolleri, Roller). Kiracı ekranı olduğu için **7 dil** (en, tr, fr, es, zh, ar, ru). Eşleme:
`Role.Name` = kod (İngilizce PascalCase) → `RoleName_{RoleName}` / `RoleDescription_{RoleName}` (`Resources/SharedResource.{lang}.resx`)
→ köprü sözlüğü. Ekran yalnız `isSystem` rolde sözlüğe bakar. İngilizce dışı değer `en` ile aynı olamaz; çeviri belirsizse teslim durur
ve MOD-0018 sahibinden kurumsal metin istenir. Değerler Authorization Convention "Görünen adlar" tablosundadır (öneri; K-3, K-6).

## Validation Rules

| Girdi / karar | Zorunlu | Kural | Hata |
|---|---|---|---|
| Çapraz kural | Evet | Satır yalnız sağlayıcı **ve** tüketici kesin listede, rol `IsSystem = true` ve anahtar sağlayıcının etkin kataloğunda iken | Test kırmızı |
| Çapraz kural anahtarı katalogda yok | Evet | Kesişim; hata yok (ör. `crm.account-ship-to.read` DL-3b'den önce) | Test kırmızı |
| Çapraz satırın silinmesi | Evet | Yalnız `Module` + sağlayıcı kaynaklı **ve** kural kümesindeki satır; önce denetim satırı | Test kırmızı |
| Profil beyanı | Evet | Bilinen kümenin boş olmayan alt kümesi (`Ordinal`); bilinmeyen / büyük harf / joker → ret | Profil mutasyonu yok, hata biriktirilir |
| Profil katalog tanımı | Evet | Silinmemiş; `Scope = Tenant`; `Module = profil kodu` | Aynı |
| Rol kümeleri | Evet | Authorization Convention tablosu ∩ beyan | Test kırmızı |
| Aynı adlı sistem dışı rol | Evet | Atlanır; ad, açıklama, izinler aynen; `role_provisioning_skipped` bir kez; eşitleme fırlatmaz | Test kırmızı |
| Görüntüleyici | Evet | Değişmez: profilde `read` eylemliler eksi `ViewerAutoGrantExcludedPermissions`; çapraz kural Viewer'a hiçbir şey vermez | Test kırmızı |
| Denetim satırı | Evet | Her rol yaratımı, ekleme ve silme için tam bir yerel satır ve bir iletim; değişiklik yoksa satır yok | Test kırmızı |
| Rol adı ve açıklaması | Evet | Her yeni rol için iki anahtar yedi dosyada boş olmayan değerle; en dışı ≠ en; üç köprüde giriş | Test kırmızı |

## Failure Path to Verify

- **Mükerrer / tekrar oynatma:** aynı eşitleme ya da aynı `Grant` olayı iki kez → rol, hak ve denetim satırları tekil; ikinci koşu
  sıfır ekleme, sıfır silme.
- **Sıra:** CRM önce, depo sonra (ya da tersi) verilir → sonuç aynı (AC-2).
- **Eksik anahtar:** `crm.account-ship-to.read` katalogda yok → yalnız `lookup-validation` yazılır, hata yok. Barkod anahtarları
  katalogda yok → DL-2 kuralı hiçbir şey yazmaz.
- **Bilinmeyen profil anahtarı** (`cycle-count.counts.delete`, `RECALL.CASES.READ`, `recall.*`) → profil mutasyonu yok, hata.
- **Rol adı çakışması:** kiracıda `CycleCounter` ya da `RecallQualityLead` adlı sistem dışı rol → atlanır, öbür roller kurulur;
  çapraz kural o role hiçbir şey yazmaz.
- **Hak düştü / kapandı / süresi doldu:** sağlayıcı (CRM, barkod) düşünce tüketici rollerindeki kural satırları; tüketici (depo,
  geri çağırma) düşünce o rollerdeki profil ve kural satırları kalkar. `Manual` ve `System` satırları kalır.
- **Hak belirsiz / ulaşılamaz:** tüketici okumayı kesin değilse ne verir ne geri alır (`EntitlementSyncConsumer.cs:103-108`); değişmez.
- **Kiracılar arası:** A kiracısının eşitlemesi B'nin rol / hak durumunu yaratmaz, silmez, değiştirmez.
- **Yetkisiz aktör:** bu paket uç açmaz; elle bağlama mevcut rol-izin ucunun bugünkü izniyle korunur.
- **Eşzamanlılık:** iki eşitleme aynı kiracıya → benzersiz dizinler + `DuplicateRolePermissionException` "zaten var" + deterministik
  denetim kimliği (FU31 AC-29 deseni).
- **Merkezi günlük erişilemez / yerel yazım başarısız:** FU31 "Yerel kesinlik" davranışı: kurulum sürer, yerel satır kesin; yerel hata
  silmeyi durdurur ve hata biriktirilir.
- **Kiracının kendi rolü** kayıt / dışa aktarma `recall.*` anahtarı taşıyor ama `lookup-validation` taşımıyor → otomatik ekleme yok;
  AC-30 sorgusu o rolü "eksik" sayar (AC-26).

## Authorization Convention

- Politika: tüketici uçlarında `[Authorize]` + her eylemde `[HasPermission(...)]` (kaynak paketlerin §14'ü; `.antigravity/rules/security-jwt.md:26`).
  Aktör `tenant_user`. SuperAdmin atlaması yok. Bu paket uç açmaz, `[HasPermission]` eklemez ya da kaldırmaz.
- Biçim PKS-001 (`.antigravity/rules/permission-key-standard.md`): küçük harf, noktalı, en az 3 parça, tek sahip. Ad alanları:
  `cycle-count.*` MOD-0181 (`:103`), `warehouse.*` MOD-0178 (`:105`), `warehouse.barcode.*` MOD-0182 (`:107`), `mdm.*` MDM (`:97`);
  `crm.*` gelecek alanlar satırında (`:109`), `recall.*` §4 tablosunda satırsız (Follow-up). Bu paket anahtar tanımlamaz.
- Joker yok. `ExplicitGrantOnlyPermissions`'a anahtar eklenmez. Görüntüleyici listeleri değişmez.

**Çapraz kural tablosu (`CrossModuleRoleGrantRules`):**

| Kural | Sağlayıcı (kaynak kodu) | Tüketici modül | Rol | Anahtarlar | Dilim |
|---|---|---|---|---|---|
| C-1 | `crm` | `putaway-picking-packing` | `ShippingPlanner` | `crm.account.lookup-validation`, `crm.account-ship-to.read` | DL-1 |
| C-2 | `crm` | `putaway-picking-packing` | `WarehouseSupervisor` | aynı iki anahtar | DL-1 |
| C-3 | `barcode-rfid` | `putaway-picking-packing` | `WarehouseOperator` | `warehouse.barcode.scans.create`, `warehouse.barcode.devices.create` | DL-2 |
| C-4 | `barcode-rfid` | `putaway-picking-packing` | `WarehouseSupervisor` | `devices.read` / `.create` / `.update` / `.activate` / `.deactivate`, `settings.read` / `.configure`, `label-templates.read` / `.create` / `.update` / `.activate` / `.deactivate`, `label-prints.read` / `.create`, `scan-overrides.approve`, `trace.read` / `.export` (hepsi `warehouse.barcode.` önekli; 17) | DL-2 |
| C-5 | `crm` | `recall-readiness` | `RecallQualityLead` | `crm.account.lookup-validation` | DL-4 |
| C-6 | `crm` | `recall-readiness` | `RecallStockOperator` | `crm.account.lookup-validation` | DL-4 |
| C-7 | `crm` | `recall-readiness` | `RecallCustomerService` | `crm.account.lookup-validation` | DL-4 |
| C-8 | `crm` | `recall-readiness` | `RecallQualitySystemAdmin` | `crm.account.lookup-validation` | DL-4 |
| C-9 | `business-partner-master` | `third-party-logistics` (öneri) | TBD (K-2) | `mdm.business-partners.read` | DL-5 |

C-4 kayıt 01'in sözüyle sınırlıdır ("cihaz, ayar, etiket, aşım onayı ve iz"); `scans.create` ve `scan-events.read` bu sözde geçmez (K-5).
`ShippingPlanner` barkod anahtarı almaz. `RecallManagementViewer` C kuralı almaz (kayıt 02 madde 4).

**Görüntüleyici (değişmez, ölçüm):** CRM ve barkod modülleri genel döngüden geçer: Admin modülün bütün anahtarlarını, Viewer `read`
eylemlilerini alır (`SelectForRole` `:663-673@576552baa`). Barkodda Viewer altı okuma anahtarını alır, yazma anahtarlarını ve
`trace.export`'u almaz (kayıt 03 T-1). `crm.account.lookup-validation` eylemi `lookup-validation` olduğu için Viewer'a gitmez.
`crm.account-ship-to.read` eylemi `read` olduğu için manifeste girince Viewer'a gider (K-7, bilgi).

**Sayım rolleri — `cycle-count.*`, bugün 16 (`CycleCountPermissions.cs:12-57`):**

| Anahtar | Admin | Viewer | `CycleCounter` | `CycleCountSupervisor` | `CycleCountApprover` |
|---|---|---|---|---|---|
| `counts.read` | ✓ | ✓ | ✓ | ✓ | |
| `counts.create` / `.update` / `.bulk-delete` / `.cancel` | ✓ | | | ✓ | |
| `counts.record` | ✓ | | ✓ | ✓ | |
| `variances.read` | ✓ | ✓ | | ✓ | ✓ |
| `variances.recount` | ✓ | | | ✓ | ✓ |
| `variances.approve` / `.reject` / `.post` / `.resolve` | ✓ | | | | ✓ |
| `settings.read` | ✓ | ✓ | | | ✓ |
| `settings.configure` | ✓ | | | | ✓ |
| `evidence.read` | ✓ | ✓ | | | ✓ |
| `evidence.export` | ✓ | | | | ✓ |
| **Sayı** | **16** | **4** | **2** | **8** | **10** |

Kaynak: kayıt 02 madde 3 = MOD-0181 §14 (satır 1007-1009). `CycleCounter` `variances.read` almaz: kör sayım kuralı (MOD-0181 satır 484-486).

**Geri çağırma rolleri — `recall.*`, bugün 22 (`RecallPermissions.cs:56-61`); kaynak MOD-0177 §14.3 (satır 1004-1011):**

| Rol (kod, öneri) | MOD-0177 adı | Anahtarlar | Sayı | + C kuralı (CRM hakkıyla) |
|---|---|---|---|---|
| `RecallQualityLead` | Kalite (QA) · geri çağırma sorumlusu | dashboard.read, trace.run, trace.export, cases.read / create / update / approve / cancel / close, effectiveness.complete, quarantine-requests.create, notifications.create, consumptions.create, drills.read, drills.run, evidence.export, settings.read | 17 | C-5 |
| `RecallStockOperator` | Depo / stok operatörü | dashboard.read, cases.read, segregations.confirm, returns.link, lots.status.read | 5 | C-6 |
| `RecallCustomerService` | Ticari / müşteri hizmetleri | dashboard.read, cases.read, notifications.create, consumptions.create | 4 | C-7 |
| `RecallQualitySystemAdmin` | Kalite sistem yöneticisi | dashboard.read, trace.run, cases.read, drills.read / manage / run, evidence.export, settings.read / manage | 9 | C-8 |
| `RecallManagementViewer` | Yönetim · salt-okunur | dashboard.read, cases.read | 2 | yok |

Admin 22; Viewer 5 (`dashboard.read`, `cases.read`, `drills.read`, `settings.read`, `lots.status.read`). C-5…C-8'in dört rolü
MOD-0177-FU01 AC-30'un saydığı kayıt / dışa aktarma anahtarlarından (`notifications.create`, `consumptions.create`, `returns.link`,
`evidence.export`, `trace.export`) en az birini taşır; `RecallManagementViewer` hiçbirini taşımaz.

**Görünen adlar — 8 rol × 7 dil (`RoleName_{RoleName}`; öneri, K-3 / K-6):**

| Kod | en | tr | fr | es | zh | ar | ru |
|---|---|---|---|---|---|---|---|
| `CycleCounter` | Cycle Counter | Sayım Personeli | Agent d'inventaire | Contador de inventario | 盘点员 | موظف الجرد | Сотрудник инвентаризации |
| `CycleCountSupervisor` | Cycle Count Supervisor | Sayım Sorumlusu | Responsable d'inventaire | Supervisor de inventario | 盘点主管 | مشرف الجرد | Руководитель инвентаризации |
| `CycleCountApprover` | Cycle Count Approver | Sayım Onaylayıcısı | Approbateur d'inventaire | Aprobador de inventario | 盘点审批人 | معتمد الجرد | Утверждающий инвентаризацию |
| `RecallQualityLead` | Recall Quality Lead | Kalite · Geri Çağırma Sorumlusu | Responsable qualité des rappels | Responsable de calidad de retiradas | 质量召回负责人 | مسؤول الجودة للاستدعاء | Ответственный по качеству за отзыв |
| `RecallStockOperator` | Recall Stock Operator | Depo / Stok Operatörü (Geri Çağırma) | Opérateur de stock (rappels) | Operario de stock (retiradas) | 库存操作员（召回） | مشغل المخزون (الاستدعاء) | Оператор склада (отзыв) |
| `RecallCustomerService` | Recall Customer Service | Ticari / Müşteri Hizmetleri (Geri Çağırma) | Service client (rappels) | Atención al cliente (retiradas) | 客户服务（召回） | خدمة العملاء (الاستدعاء) | Обслуживание клиентов (отзыв) |
| `RecallQualitySystemAdmin` | Recall Quality System Administrator | Kalite Sistem Yöneticisi (Geri Çağırma) | Administrateur du système qualité (rappels) | Administrador del sistema de calidad (retiradas) | 质量体系管理员（召回） | مدير نظام الجودة (الاستدعاء) | Администратор системы качества (отзыв) |
| `RecallManagementViewer` | Recall Management (Read-only) | Yönetim · Salt Okunur (Geri Çağırma) | Direction (lecture seule, rappels) | Dirección (solo lectura, retiradas) | 管理层（只读，召回） | الإدارة (للقراءة فقط، الاستدعاء) | Руководство (только чтение, отзыв) |

**Açıklamalar (`RoleDescription_{RoleName}`):** en değeri profilde saklı `Description`'dır. Bu taslakta en ve tr yazıldı; fr, es, zh,
ar, ru değerleri K-6 teyidiyle pakete girer ve ondan önce DL-3 / DL-4 kodu başlamaz.

| Kod | en | tr |
|---|---|---|
| `CycleCounter` | Enters counted quantities and submits counts; does not see expected quantities or variances. | Sayılan miktarı girer ve sayımı gönderir; beklenen miktarı ve farkı görmez. |
| `CycleCountSupervisor` | Plans, assigns, releases and cancels counts, records counts and requests recounts. | Sayımları planlar, atar, başlatır ve iptal eder; sayım girer ve yeniden sayım ister. |
| `CycleCountApprover` | Approves or rejects count variances, resolves corrections, manages count settings and evidence. | Sayım farklarını onaylar ya da reddeder, düzeltmeleri uzlaştırır, sayım ayarlarını ve kanıt paketini yönetir. |
| `RecallQualityLead` | Runs traces, opens and manages recall cases through approval and closure, records notifications and exports evidence. | İz çalıştırır, geri çağırma vakasını açar, onaya ve kapanışa götürür, bildirim kaydeder, kanıt dışa aktarır. |
| `RecallStockOperator` | Confirms physical segregation, links customer returns and reads lot recall status. | Fiziksel ayırmayı onaylar, müşteri iadesini bağlar, lotun geri çağırma durumunu okur. |
| `RecallCustomerService` | Records customer notifications and consumption declarations on recall cases. | Geri çağırma vakasına müşteri bildirimi ve tüketim beyanı kaydeder. |
| `RecallQualitySystemAdmin` | Manages recall drills and settings, runs traces and exports evidence. | Geri çağırma tatbikatlarını ve ayarlarını yönetir, iz çalıştırır, kanıt dışa aktarır. |
| `RecallManagementViewer` | Reads the recall dashboard and cases. | Geri çağırma panosunu ve vakalarını okur. |

## Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Bu paket uç ya da yöntem eklemez; rol adı / açıklaması işi mevcut `GET /api/roles`
yanıtındaki `name` kodunu kullanır. Kaynak modüllerin rotaları kendi `integration-agent` görevleridir. `ocelot.json`'a bu paket yazmaz.
Portlar AGENTS.md §3'tendir: Auth 5056, Inventory 5067, Gateway 5000.

## Acceptance Criteria

Her maddenin sabotajı **üretim kodunda** yapılır ve teslim kaydında "boz, kırmızı, geri koy, yeşil" biçiminde gösterilir (kural 10). Testler üretim kodunu çağırır: `EntitlementPermissionSyncService`, `CrossModuleRoleGrantRules`, yeni profiller, `EntitlementSyncConsumer`. Beklenen kümeler yalnız bu paketin Authorization Convention tablolarından gelir.

- [ ] AC-1 (zorunlu) — DL-1 C-1 / C-2: `putaway-picking-packing` ve `crm` kesin listede, katalogda `crm.account.lookup-validation` ve `crm.account-ship-to.read` varken `SyncTenantModulesWithKeysAsync` koşar → `ShippingPlanner` ve `WarehouseSupervisor` iki anahtarı `GrantSource = Module`, `SourceModuleCode = crm` ile alır; `WarehouseOperator` ve Viewer `crm.account.lookup-validation`'ı almaz; FU31 depo kümeleri (Admin 20, Viewer 4, roller 20 / 6 / 7) değişmez. Sabotaj: `SyncTenantModulesWithKeysAsync` sonundaki `ReconcileCrossModuleGrantsAsync` çağrısı kaldırılınca iki rol anahtarı almaz ve test kırmızıya döner.
- [ ] AC-2 (zorunlu) — Sıra bağımsızlığı: (i) liste `[crm, putaway-picking-packing]` ve `[putaway-picking-packing, crm]` sırasıyla; (ii) yalnız depo `Grant` olayı, kesin okuması `crm`'yi de listelerken `EntitlementSyncConsumer` ile; (iii) yalnız CRM `Grant` olayı, roller önceden kurulmuşken → üç yolda da AC-1 sonucu birebir aynıdır. Sabotaj: tüketicinin `Grant` dalındaki çapraz geçiş çağrısı kaldırılınca (ii) kırmızıya döner.
- [ ] AC-3 (zorunlu) — Koşul: (i) `crm` listede yok → depo rollerinde `crm` satırı yok; (ii) depo listede yok (roller yok) → CRM eşitlemesinden sonra kiracının rol sayısı önce / sonra eşit, hiçbir depo rolü yaratılmaz; (iii) okuma kesin değil → hiçbir yazma yok. Sabotaj: çapraz geçişte eksik rol `CreateSystemRoleIfMissingAsync` ile yaratılınca (ii) kırmızıya döner.
- [ ] AC-4 (zorunlu) — Geri alma: (i) CRM hakkı düşer (`RevokeModuleAsync("crm")` ve bayat geçiş) → iki roldeki `crm` satırları kalkar, Admin / Viewer `crm` satırları bugünkü gibi kalkar, depo satırları kalır; (ii) depo hakkı düşer, CRM kalır → iki roldeki `crm` kural satırları da kalkar, Admin'in `crm` satırları kalır; (iii) hak geri gelince tablo aynen geri gelir. Sabotaj: genel `RevokeModuleAsync` dalı çapraz kurallar için genişletilmeyince (bugünkü `:468-495@576552baa`) (i) kırmızıya döner.
- [ ] AC-5 (zorunlu) — Korunan satırlar ve roller: `ShippingPlanner`'da aynı anahtar `Manual` iken eşitleme iki kez koşar → satır aynı kimlik ve kaynakla durur; aynı adlı sistem dışı `ShippingPlanner` varken ona hiçbir `crm` satırı yazılmaz, adı / açıklaması / izin kümesi aynen kalır; kural dışı bir `crm` anahtarı (ör. `crm.account.read`) `Module` + `crm` ile `WarehouseSupervisor`'da elle konmuşsa geri almada silinmez. Sabotaj: çapraz geçişten `IsSystem` denetimi kaldırılınca sistem dışı role satır yazılır ve test kırmızıya döner.
- [ ] AC-6 (zorunlu) — Kısmi katalog: `crm.account-ship-to.read` katalogda yokken eşitleme hata vermez ve iki rol yalnız `crm.account.lookup-validation`'ı alır; anahtar kataloğa girince sonraki eşitleme ikincisini ekler. Sabotaj: kural kümesinin tamamı katalogda aranıp yoksa fırlatılınca eşitleme hata verir ve test kırmızıya döner.
- [ ] AC-7 (zorunlu) — Denetim (FU31 "Yerel kesinlik" ile aynı): her çapraz ekleme için ekleme sonrası tam bir yerel `role_permission_granted`, her silme için silmeden önce tam bir `role_permission_revoked`; kimlik `fu32-x-` önekli deterministik; her yeni yerel satır için sahte forwarder tam bir kez; tekrar koşuda yeni satır ve iletim yok; yerel yazım hatasında silme yapılmaz ve hata biriktirilir. Sabotaj: kimlik her çağrıda yeni `Guid` yapılınca tekrar koşuda ikinci satır oluşur ve test kırmızıya döner; silme sırası "önce silme" yapılınca çökme kancası testinde kayıtsız silme kalır ve test kırmızıya döner.
- [ ] AC-8 (zorunlu) — Kiracı yalıtımı (gerçek Mongo): A kiracısının eşitlemesi B'de aynı adlı rollerin ve satırların hiçbirini yaratmaz, silmez, değiştirmez; A'nın bütün yeni satırlarının `TenantId`'si A'dır. Sabotaj: çapraz geçişte `RolePermission.ModuleGrant(…, tenantId, …)` kiracısı `PlatformSystemTenant.Id` yapılınca test kırmızıya döner.
- [ ] AC-9 (zorunlu) — Gerçek Mongo testi (`diten_auth_fu32_itest`; ayrı sahipli loopback Mongo, uygulama portu 27017 yasak): AC-1 sayıları, tekrar oynatma, AC-4 geri al / geri yükle, AC-8 yalıtım ve sıfır otomatik `userRoles`; sahte ya da bellek içi depo bu maddeyi kapatmaz, test atlanmaz. Sabotaj: kural tablosundan C-2 çıkarılınca gerçek Mongo'da `WarehouseSupervisor` anahtarı almaz ve test kırmızıya döner.
- [ ] AC-10 (zorunlu) — Kullanıcı ataması yok ve kapalı envanter: (i) yazıcı envanterinde `EntitlementPermissionSyncService.cs`, `CrossModuleRoleGrantRules.cs` ve yeni profil dosyaları için `UserRole` / `IUserRoleRepository` satırı yoktur; (ii) yeni kural ve profil dosyalarında yetki yazıcısı çağrısı sıfırdır; (iii) eşitleme dosyasının satırları kod anında ölçülen sayıyla ve gerekçe yorumuyla güncellenmiştir. Sabotaj: eşitleme servisine `IUserRoleRepository` eklenip bir `AssignAsync` çağrısı konunca (i) ve `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` kırmızıya döner.
- [ ] AC-11 (zorunlu) — Gerileme: FU31 testleri (`PutawayPickingPackingEntitlementGrantProfileTests`, `PutawayPickingPackingPermissionOnboardingMongoTests`, FU31 AC-27 testi), FU20 / FU22 / BL-592 profil testleri, `EntitlementSyncConsumerTests`, `DefaultRolePermissionTemplateTests` (Görüntüleyici listeleri öğe sayısı değişmez) ve `Bootstrap_WhenOperationalPathExists_LeavesNormalPersistenceRegistrationUnchangedAndAvoidsNormalHost` değişmeden yeşil; gerçek sayılar teslim kaydında. Sabotaj: `SelectForRole` Viewer dalından `ViewerAutoGrantExcludedPermissions` dışlaması kaldırılınca FU31 testi kırmızıya döner (bu paketin dokunduğu dosyada koruma sürer).
- [ ] AC-12 (zorunlu) — Kod kapısı: kod bu paket `approved` ya da `ready-for-dev` olduktan ve CT-APR-01 onay satırı main'e girdikten sonra yazılır; teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj: paketin bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; bu ret çıktısı da kayda yazılır.
- [ ] AC-13 (zorunlu) — Kapsam sınırı: her dilimin dosya listesi o dilimin Repo Scope listesinin alt kümesidir (`git diff --name-only <taban>..HEAD` teslim kaydında); `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `gateway/**`, `DefaultRolePermissionTemplate.cs`, `RoleAuditEvents.cs`, `Persistence/DependencyInjection.cs`, `Infrastructure/DependencyInjection.cs`, `appsettings*` ve token üretimi değişmez. Sabotaj: listede olmayan bir dosya eklenmiş dalda karşılaştırma farkı gösterir ve teslim kabul edilmez.
- [ ] AC-14 (zorunlu) — DL-2 C-3 / C-4: `barcode-rfid` ve `putaway-picking-packing` kesin listede, katalogda MOD-0182 §14'ün 19 `warehouse.barcode.*` anahtarı varken → `WarehouseOperator` tam `scans.create` ve `devices.create`'i (2), `WarehouseSupervisor` C-4'ün 17 anahtarını (K-5 cevabıyla değişirse tablo ve test birlikte), `ShippingPlanner` hiçbirini almaz; Admin 19, Viewer altı okuma anahtarını alır ve yazma anahtarlarını ve `trace.export`'u almaz (kayıt 03 T-1, T-2). Sabotaj: C-3 kümesine `warehouse.barcode.trace.export` eklenince test kırmızıya döner.
- [ ] AC-15 (zorunlu) — DL-2 koşul ve geri alma: `barcode-rfid` listede yok → depo rollerinde barkod satırı yok; barkod hakkı düşer → iki roldeki `barcode-rfid` satırları kalkar, depo ve `crm` satırları kalır; depo hakkı düşer → barkod kural satırları da kalkar. Sabotaj: `RevokeModuleAsync` kural genişletmesi yalnız `crm` sağlayıcısına sınırlanınca barkod satırları kalır ve test kırmızıya döner.
- [ ] AC-16 (zorunlu) — DL-3 genelleşme gerilemesi: profil parametreli yoldan sonra FU31 depo davranışı bit bit aynıdır: FU31 testlerinin tamamı değişmeden yeşil, depo denetim kimlikleri `fu31-` önekiyle aynı (`PutawayPickingPackingAuditIds` sabit vektör testi), Viewer daraltma adımı yalnız depo profilinde koşar. Sabotaj: depo profilinin denetim öneki `fu32-` yapılınca FU31 Mongo testi ve sabit vektör testi kırmızıya döner.
- [ ] AC-17 (zorunlu) — DL-3 küme eşitliği: `cycle-counting` kesin listedeyken eşitleme sonrası Admin 16, Viewer 4, `CycleCounter` 2, `CycleCountSupervisor` 8, `CycleCountApprover` 10 anahtarla Authorization Convention tablosuna birebir eşittir; `CycleCounter` `cycle-count.variances.read` almaz; otomatik `UserRole` satırı sıfırdır. Sabotaj: `CycleCounter` kümesine `cycle-count.variances.read` eklenince test kırmızıya döner.
- [ ] AC-18 (zorunlu) — DL-3 koşul, atlama, geri alma ve beyan kuralı: (i) hak listesinde `cycle-counting` olmayan kiracıda üç rol oluşmaz; (ii) aynı adlı sistem dışı `CycleCountApprover` atlanır, öbür iki rol kurulur, `role_provisioning_skipped` bir kez yazılır, eşitleme fırlatmaz; (iii) hak düşünce profil satırları kalkar, roller durur; (iv) bilinmeyen `cycle-count.counts.delete` → profil mutasyonu yok, hata; yalnız DL-1 anahtarlarının beyanı → hata yok, kesişim. Sabotaj: geri alma yolunda `createMissing: true` verilince (i)'deki kiracıda roller oluşur ve test kırmızıya döner.
- [ ] AC-19 (zorunlu) — DL-3 denetim ve kopya (gerçek Mongo, `diten_auth_fu32_itest`): ilk eşitlemede üç `role_created` ve her eklenen izin için bir `role_permission_granted` (`fu32-cc-` önekli deterministik kimlik), ilk geçişte genel döngüyle yazılmış eski Admin / Viewer satırları için bir kez `recordedLate` kaydı; ikinci koşu ve bariyerli eşzamanlı koşu `roles`, `rolePermissions`, `authAuditLogs` sayılarını değiştirmez. Sabotaj: `role_created` kimliği rol kimliği yerine yeni `Guid` yapılınca eşzamanlı koşuda iki satır yazılır ve test kırmızıya döner.
- [ ] AC-20 (zorunlu) — DL-3 rol adı ve açıklaması, 7 dil: guard testi beklenen rol kümesini sayım profilinin kaynak dosyasından okur ve her rol için `RoleName_` ve `RoleDescription_` anahtarlarının yedi `SharedResource.{lang}.resx` dosyasında boş olmayan değerle bulunduğunu, en dışı değerin en'den farklı olduğunu, üç köprüde (açıklama için iki köprüde) giriş olduğunu iddia eder. Sabotaj: bir satır `SharedResource.ar.resx`'ten silinince ya da profile kaynaksız yeni bir rol eklenince test kırmızıya döner.
- [ ] AC-21 (zorunlu) — DL-4 küme eşitliği: `recall-readiness` kesin listedeyken Admin 22, Viewer 5, `RecallQualityLead` 17, `RecallStockOperator` 5, `RecallCustomerService` 4, `RecallQualitySystemAdmin` 9, `RecallManagementViewer` 2 anahtarla tabloya birebir eşittir; `recall.cases.approve` ve `recall.cases.close` beş rol arasında yalnız `RecallQualityLead`'dedir. Sabotaj: `RecallManagementViewer` kümesine `recall.cases.update` eklenince test kırmızıya döner.
- [ ] AC-22 (zorunlu) — DL-4 D-4 (C-5…C-8): `recall-readiness` ve `crm` kesin listede → dört rol `crm.account.lookup-validation`'ı `Module` + `crm` ile alır, `RecallManagementViewer` almaz; kiracının kendi tanımladığı ve `recall.notifications.create` taşıyan sistem dışı role hiçbir şey eklenmez; `crm` listede yoksa dört rolde `crm` satırı yoktur; CRM ya da geri çağırma hakkı düşünce kural satırları kalkar. Sabotaj: kural tablosuna `RecallManagementViewer` eklenince test kırmızıya döner.
- [ ] AC-23 (zorunlu) — DL-4 koşul, atlama, denetim: AC-18 (i)–(iv) ve AC-19 ölçümleri geri çağırma profili için (`fu32-rr-` önekli kimlik; bilinmeyen anahtar örneği `recall.cases.delete`). Sabotaj: geri çağırma profilinin `AppliesTo`'su önek eşlemesine (`recall`) çevrilince bilinmeyen modül kodu profili tetikler ve test kırmızıya döner.
- [ ] AC-24 (zorunlu) — DL-4 rol adı ve açıklaması, 7 dil: AC-20 ölçümleri geri çağırma profilinin beş rolü için. Sabotaj: `RoleDescription_RecallQualityLead` `SharedResource.zh.resx`'te en değeriyle aynı yapılınca test kırmızıya döner.
- [ ] AC-25 (zorunlu) — DL-4 var olan kiracılar, K-1 cevabına göre: cevap "evet" ise `recall-readiness` hakkı FU32'den önce açılmış bir kiracıda sonraki kesin `Reconcile` olayı beş rolü kurar (gerçek Mongo); cevap "hayır" ise bu madde ve ilgili tasarım paket revizyonuyla yeniden yazılır, DL-4 o revizyondan önce kodlanmaz. Sabotaj ("evet" için): profil seçimi yalnız yeni hak olayına bağlanınca (`Reconcile` dalı profili atlayınca) var olan kiracıda roller oluşmaz ve test kırmızıya döner.
- [ ] AC-26 (zorunlu) — DL-4 MOD-0177-FU01 AC-30 uyumu: DL-4 teslim kaydı, MOD-0177-FU01 AC-30 kontrolünün Auth rol-izin verisi üzerindeki salt okuma sorgusunu (kiracı süzgeçli, `IsDeleted = false`, kayıt ve dışa aktarma anahtarlarını ayrı sayan) verir; gerçek Mongo testi aynı sorguyu koşar: FU32 rolleri ve CRM hakkı olan kiracıda sonuç 0, `recall.notifications.create` taşıyan ama `crm.account.lookup-validation` taşımayan kiracı rolünde sonuç 1 ve rol adı listede. Sabotaj: C-6 kuralı tablodan çıkarılınca sorgu `RecallStockOperator`'ı eksik sayar ve test kırmızıya döner.
- [ ] AC-27 (zorunlu) — DL-5 (K-2 cevabından sonra): `business-partner-master` ve tüketici modülü kesin listede iken MOD-0179 sahibinin adlandırdığı rol `mdm.business-partners.read`'i `Module` + `business-partner-master` ile alır; iki haktan biri düşünce satır kalkar; Viewer ve Admin genel döngü davranışını korur (MOD-0049-FU01 A-3). Sabotaj: C-9'un tüketici koşulu kaldırılınca tüketici hakkı olmayan kiracıda satır yazılır ve test kırmızıya döner.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Kural birim | Kural tablosu ∩ katalog, iki koşul, `IsSystem`, kural dışı satır koruması, sıra bağımsızlığı (AC-1…AC-6, AC-14, AC-15, AC-22) |
| Tüketici | `EntitlementSyncConsumer` `Grant` dalı: kesin listeyle çapraz geçiş; kesin değilse yazma yok (AC-2, AC-3) |
| Profil birim | Sayım ve geri çağırma profillerinin küme eşitliği, beyan kuralı, katalog tanımı (AC-17, AC-18, AC-21, AC-23) |
| Gerçek Mongo | `diten_auth_fu32_itest`, ayrı sahipli örnek, uygulama 27017 yasak; AC-8, AC-9, AC-19, AC-25, AC-26 |
| Denetim | Yerel satır sayısı ve deterministik kimlikler, forwarder çağrı sayısı, çökme kancası, yerel yazım hatası (AC-7, AC-19, AC-23) |
| Gerileme | FU31 testlerinin tamamı, FU20 / FU22 / BL-592 profilleri, iki mimari sabit test, Görüntüleyici listeleri (AC-10, AC-11, AC-16) |
| Rol adı ve açıklaması | `frontend/Diten.Web.Tests` guard testi profil kaynaklarından (AC-20, AC-24) |
| Süreç | `pack_approval.py check` çıktısı; dilim başına `git diff --name-only` (AC-12, AC-13) |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi, Web derlemesi ve odaklı `Diten.Web.Tests`; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla |

**Kaynak istek eşlemesi (izlenebilirlik; kabul kaydı okuyucusu Acceptance Criteria bölümünde yalnız madde satırı kabul ettiği için burada):**

| Kaynak | İstek | Bu paketteki karşılığı | Kim ölçer |
|---|---|---|---|
| MOD-0178-FU01 Q-5 (satır 878) | İki CRM anahtarı `ShippingPlanner` / `WarehouseSupervisor`'a, var olan kiracılarda da | AC-1…AC-9 | FU32 testleri; HTTP / ekran yarısı MOD-0178-FU01 AC-28 |
| MOD-0182 Q-14 (satır 1807), §14 (satır 1191-1194) | Rol şablonu; kayıt 01 ve 03 ile mevcut üç role dağıtım | AC-14, AC-15 | FU32 testleri |
| MOD-0181 §24 DL-4 kabul kapısı (satır 1479) | Auth rol şablonu WP'si | AC-16…AC-20 | FU32 testleri; MOD-0181 CT kabulde okur |
| MOD-0177 §14.3 (satır 1004-1011); MOD-0177-FU01 §7 D-4 | Beş rol; `lookup-validation` kayıt / dışa aktarma rollerine | AC-21…AC-26 | FU32 testleri; canlı geçiş kontrolü MVP-1 CT (MOD-0177-FU01 AC-30) |
| MOD-0049-FU01 X-10 / A-2 (satır 306, 949); MOD-0179 X-16 / Q-13 (satır 411, 774-776) | 3PL rolüne iş ortağı okuması | AC-27 | FU32 testleri (K-2 sonrası) |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil. Gösterilemeyen sabotajın koruması koruma sayılmaz.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok. Bu paket mevcut rol ekranlarına yalnız rol adı ve açıklaması kaynağı ekler. Tur gerekmez.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `status: draft`; `target` TBD (K-8).
- [x] Layout & Shell Contract: `.cshtml` oluşturulmuyor, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path to Verify (mükerrer, eksik küme, yetkisiz, eşzamanlılık), Authorization Convention ve Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; eşitlemenin denetim satırları yazılı.
- [x] Acceptance Criteria kimlikli; her maddede üretim kodu sabotajı.
- [ ] Sahip «onayla» sözü (kayıt 04: "Paket onayı yalnız sahibin «onayla» sözüyle").
- [ ] Kayıt satırı `MOD-0018-FU32` (K-9) ayrı değişiklikle; `verify_module_id.py --check-id` yeniden koşuldu.
- [ ] CT-APR-02 bağımsız inceleme (yazandan ayrı, ipucusuz, salt okunur oturum — kayıt 04 karar 5), `reviews.tsv` satırı, açık ENGEL yok.
- [ ] CT-APR-01 onay satırı (yüksek risk: yetki, kiracı verisi) — paketi yazmamış onaylayıcı.
- [ ] Dilim kapıları: DL-2 ← MOD-0182 kodu main'de + K-5; DL-3 ← K-3, K-4, K-6; DL-4 ← K-1, K-6, DL-3; DL-5 ← K-2 + iki modülün kodu.
- [ ] Ekran yok, tur yok, sayfa yardımı yok (UXH-001).

## Implementation Notes

**Okunan kaynaklar (tam yol; numaralı okuma ya da `grep -n`, HEAD `576552baa` aksi yazılmadıkça):**

1. Sahip kayıtları: `docs/records/decisions/2026-11/mod-0018-fu32-decisions-01.md` … `-04.md` (tamamı).
2. Yöntem: `execution/domains/platform-shared-services/module-packs/MOD-0018-FU31-warehouse-outbound-shipment-read-viewer-exclusion.md` (tamamı).
3. Kaynak paketler: MOD-0178-FU01 (`execution/domains/supply-chain-execution/module-packs/MOD-0178-FU01-outbound-form-v2.md`) satır 149, 280,
   372-377, 669-673, 878; MOD-0182 **origin/main sürümü** (2117 satır, sha256 `6838d397…`) satır 1160-1199, 1807, 2088; MOD-0181
   (`…/MOD-0181-cycle-counting.md`) satır 480-486, 983-1020, 1470-1488; MOD-0177 (`…/MOD-0177-recall-readiness.md`) satır 966-1023;
   MOD-0177-FU01 **origin/main sürümü** (1805 satır, sha256 `6181b276…`) satır 348, 1124-1144, 1187; MOD-0049-FU01
   (`execution/domains/master-data-management/module-packs/MOD-0049-FU01-business-partner-master-foundation.md`) satır 121, 306, 600-608, 949;
   MOD-0179 (`…/MOD-0179-3pl-integration.md`) satır 411, 770-778, 984, 1162; MOD-0149 (`execution/domains/commercial-suite/module-packs/MOD-0149-customer-360-account-hierarchy.md`)
   satır 367, 377-388, 801-808, 865-897.
4. Kod: `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/CycleCountPermissions.cs` 1-77;
   `services/Diten.InventoryService/src/Diten.InventoryService.Api/CycleCount/CycleCountingManifestProvider.cs` 1-106;
   `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/RecallPermissions.cs` 1-78;
   `services/Diten.InventoryService/src/Diten.InventoryService.Api/Recall/RecallReadinessManifestProvider.cs` 12-146;
   `services/Diten.Platform/src/Diten.Platform.Application/Features/Crm/SelfRegistration/CrmManifestProvider.cs` 25-92.
5. Auth: `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs:120-233@576552baa`
   (kayıt 03'ün `:207-213` atfı origin/main `4ff797087` tabanınındır; HEAD'de Admin kuralı `:212-215`, Viewer kuralı `:223-229`);
   `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` 95-183, 338-500,
   556-690, 755-775, 1017-1190 (kayıt 03'ün `:576-577` ve `:666-669` atıfları HEAD'de `SelectForRole` `:663-673` ve ürün profili Viewer
   planı `:759-769`'dur); `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` 1-248;
   `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs` 95-180;
   `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalEventsController.cs` 285-305;
   `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ModulePermissionResolver.cs` 28-105;
   `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PermissionKeyParser.cs` 20-45;
   yazıcı envanteri `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
   121, 140-160, 398-450, 700 (kayıt 02 / görevin `:402-404` atfı HEAD'de FU31 bloğu `:416-427` ve dondurulmuş satırlar `:447-448`'dir).
6. Web: `frontend/Diten.Web/Resources/SharedResource.en.resx:567-576@576552baa`; üç `_IndexL10n.cshtml` (Repo Scope satırları);
   `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs:24@576552baa`.
7. Kurallar: `.antigravity/rules/permission-key-standard.md:92-109`; `.antigravity/rules/multi-tenancy.md` 1-65;
   `.antigravity/rules/security-jwt.md` 1-54; `tests/architecture/audit-ledger/Diten.AuthService.md:1-20`.

**Makineyle okunan desenler ve sonuçları (bu oturumda koşuldu):**

- `grep -rln "warehouse.barcode" services --include='*.cs'` → 0; `git grep -l "warehouse\.barcode" origin/main -- services` → 0;
  `git log --all -S"warehouse.barcode" -- services` → 0. MOD-0182 DL-1 commit'i `3395f5cd7` bu klonda yok.
- `grep -rn "account-ship-to" services --include='*.cs'` → 0 (HEAD ve origin/main).
- `grep -rln "mdm.business-partners\|THIRD-PARTY-LOGISTICS\|BARCODE-RFID" services --include='*.cs'` → 0 (HEAD ve origin/main).
- Manifestlerde ayrı anahtar sayısı: `RecallReadinessManifestProvider.cs` 22, `CycleCountingManifestProvider.cs` 16.
- `IEntitlementPermissionSyncService` uygulayıcıları: üretim 1 (`EntitlementPermissionSyncService.cs:91`), test sahtesi 2.

**Çıkarımlar (ölçülmedi, işaretli):**

- Hangi kiracıda `cycle-counting` / `recall-readiness` / `crm` hakkının açık olduğu ve aynı adlı özel rol bulunduğu bilinmiyor; dev'de
  salt okunur sayım DL-3 / DL-4 dağıtımından önce bilgi olarak önerilir.
- `crm` modül kodunun Platform'daki hak kaydında da `CRM` olduğu manifestten çıkarıldı.

**Plan hizalaması.** Plan satırı verilmedi; plan çalışma kitabı depoda değil. Değer uydurulmadı: `plan kimliği yok` / `plan satırı yok`.

**Koşturulmayan:** derleme, test ve dev sunucusu (görev kuralı). Sayılar metin ölçümüdür, test çıktısı değildir.

**Tahmini kod süresi: ~54 saat (aralık 46–64), DL-5 hariç.**

| İş | Dilim | Saat | Gerekçe |
|---|---|---|---|
| Kural tablosu, çapraz geçiş, `RevokeModuleAsync` genişletmesi, tüketici çağrısı, arayüz + iki sahte | DL-1 | 6 | Yeni yöntem; geri alma dalı ve sıra en riskli kısım |
| Denetim (FU31 yerel kesinlik yardımcılarının kural için kullanımı) | DL-1 | 2 | Yeni yazma çağrısı yok, önek parametresi |
| Birim + gerçek Mongo testleri, envanter, sabotajlar, teslim kaydı | DL-1 | 8 | AC-1…AC-13 |
| Barkod kuralları ve testleri | DL-2 | 5 | Yöntem DL-1'de; anahtar ve manifest main'e girince |
| Depo yolunun profil parametreli genelleşmesi + FU31 tam gerilemesi | DL-3 | 8 | FU31 kodu kabulde; bit bit aynı davranış şartı |
| Sayım profili, birim + Mongo testleri | DL-3 | 7 | AC-17…AC-19 |
| 3 rol × 2 × 7 dil, köprüler, guard | DL-3 | 3 | Köprüler FU31'de var |
| Geri çağırma profili, D-4 kuralları, testler, AC-30 sorgusu | DL-4 | 9 | AC-21…AC-26 |
| 5 rol × 2 × 7 dil, köprüler, guard | DL-4 | 4 | |
| DL-5 | DL-5 | TBD (3–6) | K-2 cevabı bir MOD-0179 profil rolü isterse DL-3 kadar büyür |

K-5 cevabı C-4'e iki anahtar eklerse süre değişmez. K-1 "hayır" ise DL-4 tasarımı ve süresi revizyonla yeniden ölçülür.

## Follow-up Items

- `crm.account-ship-to.read` manifeste girince varsayılan okuma kuralıyla Görüntüleyici'ye ve CRM hakkıyla Viewer'a gider (K-7);
  MOD-0149 sahibi bu anahtarı Görüntüleyici'den ayırmak isterse FU31 Q-10a benzeri ayrı iş.
- PKS-001 §4 tablosunda `recall.*` → MOD-0177 ve `crm.*` → MOD-0149 satırları (korunan yol, sahip onayı, ayrı değişiklik).
- Var olan kiracılarda yeni rollerin kurulması bir sonraki kesin hak olayına bağlıdır; ortam başına toplu `Reconcile` tetiklemesi
  operasyon adımıdır (kod değil).
- 10 ürün rolünün ve Admin / Viewer'ın 7 dilli adı / açıklaması (FU31 Follow-up ile aynı borç).
- Eşitlemenin rol-izin silmesinin soft delete ile hizalanması (FU31 K-15 izi).

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, en iyi çaba) kabul edilmiş; `auth-gunlugu` ve
`auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-14`).

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.** Değişiklik hak eşitlemesi sistem yolundadır
(işleyiciden geçmez; FU29 onu "sistem yolu" diye kapsam dışı tutar). Bu paketten sonra çapraz kural ve iki yeni profil yolunda her rol
yaratımı, izin ekleme ve silme FU31'in yerel kesin + merkezi en iyi çaba yoluyla (`IRoleAuditRecorder.RecordOnceAsync`, deterministik
kimlik) `role_created`, `role_permission_granted`, `role_permission_revoked` ve atlanan aynı adlı sistem dışı rol için
`role_provisioning_skipped` yazar. Yeni olay adı yoktur; Platform denetim ekranı etiketleri değişmez.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, müşteri ya da alıcı bilgisi. Satırlar yalnız kimlikleri, rol adını, anahtar adını,
  kaynak modül kodunu ve tetikleyiciyi taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — çapraz modül hibe kuralı ve CRM anahtarları: CrossModuleRoleGrantRules C-1 / C-2, kesin listeyle çapraz geçiş, sağlayıcı ya da tüketici hakkı düşünce geri alma, tüketicinin Grant dalı, denetim, envanter; AC-1…AC-13 | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | barkod anahtarları (DL-1'e dayanır): C-3 / C-4 kuralları WarehouseOperator ve WarehouseSupervisor için; MOD-0182 kodu main'de olmadan başlamaz; AC-14, AC-15 | Repo Scope, Dependencies, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | sayım rolleri: depo yolunun profil parametreli genelleşmesi, cycle-counting profili ve 3 sistem rolü, 7 dilli ad ve açıklama; AC-16…AC-20 | Owned Objects, Repo Scope, Runtime Constraints, Frontend File Contract, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | geri çağırma rolleri ve D-4 (DL-1 ve DL-3'e dayanır): recall-readiness profili ve 5 sistem rolü, C-5…C-8, AC-30 sorgusu, 7 dilli ad ve açıklama; AC-21…AC-26 | Owned Objects, Repo Scope, Runtime Constraints, Frontend File Contract, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | 3PL iş ortağı okuması (A-2), bekler: C-9 kuralı; iş ortağı ve 3PL modülleri kodda ve MOD-0179 sahibi hedef rolü adlandırınca; AC-27 | Repo Scope, Dependencies, Authorization Convention, Acceptance Criteria | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin çekirdek dilimidir. Sıra: DL-1 → DL-2 (MOD-0182 kodu gelince) ve DL-3 paralel → DL-4 (DL-1 ve DL-3'ten sonra) → DL-5
(bekler). Kanıt seviyesi E4: kalıcılık (gerçek Mongo), RBAC / kiracı, denetim ve hata yolları. Dilim başına engeller
"Açık kararlar" bölümünün ilk tablosundadır.

## Açık kararlar

**Dilim kapıları (hangi açık karar ya da bağımlılık hangi dilimi engeller):**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-1 | Kod kapısı (onay); FU31 DL-1 tabanı. `crm.account-ship-to.read` satırı MOD-0149 DL-3b'yi bekler ama dilimi engellemez (AC-6) |
| DL-2 | MOD-0182 anahtarları ve `BARCODE-RFID` manifesti main'de; K-5 |
| DL-3 | K-3, K-4, K-6 |
| DL-4 | K-1, K-6; DL-1 ve DL-3 |
| DL-5 | K-2; `mdm.business-partners.*` (MOD-0049-FU01) ve `THIRD-PARTY-LOGISTICS` (MOD-0179) kodda |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (bu paketin önerisi; karar değil) | Sahip | Engellediği dilim |
|---|---|---|---|---|---|
| K-1 | Beş geri çağırma rolü var olan kiracılarda da açılsın mı? MOD-0177 §14.3 başlığı "only new tenants" (ROLE1) der | (a) evet, FU31 gibi hakkı olan her kiracıda · (b) hayır, yalnız yeni kiracılar | (a): MOD-0177-FU01 AC-30 canlı geçişte kiracı başına eksik rol arar; (b) bu eksikleri elle kapatmayı gerektirir. Karar MOD-0177 sahibinindir | MOD-0177 sahibi | DL-4 (TBD) |
| K-2 | A-2'de `mdm.business-partners.read` hangi role gider? MOD-0179 §14 "3PL Operatörü" adlı rol önermez (satır 774-776: Entegrasyon sorumlusu, Stok / mutabakat sorumlusu, Depo yöneticisi) | MOD-0179 §14'teki üç rolden biri ya da birkaçı · yeni bir rol | Öneri yok; rol MOD-0179 profilinin parçası olacaksa DL-5 bir profil revizyonudur | MOD-0179 sahibi | DL-5 (TBD) |
| K-3 | Sayım rol adları kesin mi? (MOD-0181 §14 "rol adları öneri") | Paketteki kodlar (`CycleCounter`, `CycleCountSupervisor`, `CycleCountApprover`) ve 7 dilli adlar · başka adlar | Paketteki kodlar; ad değişirse tablo, profil ve guard birlikte | MOD-0181 sahibi | DL-3 (TBD) |
| K-4 | MOD-0181 §14 de "yalnız yeni kiracılar" yazar (satır 1008); kayıt 02 bu farkı sormadı. FU31'de aynı fark kaynak modül sahibinin onayını istedi (FU31 K-1) | (a) FU31 gibi hakkı olan her kiracı · (b) yalnız yeni kiracılar | (a); K-3 ile birlikte MOD-0181 sahibine sorulsun | MOD-0181 sahibi; MOD-0018 sahibi | DL-3 (TBD) |
| K-5 | C-4 kapsamı: kayıt 01 sözü `WarehouseSupervisor` için "cihaz, ayar, etiket, aşım onayı ve iz" der; `scans.create` ve `scan-events.read` sayılmaz. `WarehouseOperator` için MOD-0182'nin "Depo çalışanı" önerisindeki `label-prints.read` / `.create` sayılmaz | (a) sözdeki gibi (Supervisor 17, Operator 2) · (b) Supervisor'a `scans.create` + `scan-events.read` (19) · (c) ayrıca Operator'a `label-prints.*` | (a) pakette yazılı; (b) sorumlunun okutma olaylarını görmesi için önerilir. Karar sahibindir | MOD-0018 sahibi; bilgi MOD-0182 sahibi | DL-2 (TBD) |
| K-6 | 8 rolün kodları ve fr / es / zh / ar / ru açıklamaları | Paketteki kodlar ve adlar · başka metin | Kodlar paketteki gibi; beş dilin açıklama metni DL-3 / DL-4 kodundan önce pakete girer | MOD-0018 sahibi | DL-3, DL-4 (TBD) |
| K-7 | `crm.account-ship-to.read` manifeste girince varsayılan okuma kuralıyla Görüntüleyici'ye gider | (a) bilgi; FU32 değiştirmez · (b) MOD-0149 sahibi ayrı iş ister | (a); kapsam kayıtlarla sabit | MOD-0149 sahibi; MOD-0018 sahibi | Hiçbiri (bilgi) |
| K-8 | Hedef tarih | — | TBD; dilim kapılarına bağlı | MOD-0018 sahibi | Onay öncesi |
| K-9 | Kayıt satırı `MOD-0018-FU32` | — | Ayrı değişiklikle yazılır ve onay satırından önce main'e girer | CT · Auth | Onay satırından önce |
| K-10 | Eşitlemede token bayatlığı | (a) kabul: en çok 120 dakika (FU31 K-6 emsali) · (b) sürüm artışı | (a) | MOD-0018 sahibi | DL-1 başlamadan |
