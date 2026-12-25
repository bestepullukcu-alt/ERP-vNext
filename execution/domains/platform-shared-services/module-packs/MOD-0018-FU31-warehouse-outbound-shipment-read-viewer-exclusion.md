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
> yapılandırma ya da kiracı verisi değiştirmez. Onay satırı yok. Kod dört şart birlikte sağlanınca yazılır: (1) bu paket
> `approved` / `ready-for-dev` ve CT-APR-01 onay satırı main'de; (2) K-18 kapısı **kapandı**: MOD-0178 sahibi şart 4 düzeyini kabul
> etti (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md`, karar 10); K-1 ve K-2, K-3, K-4, K-5, K-14, K-15, K-17, K-18 kapandı (kayıt 01, 02, 03); (3) kayıt satırı
> `MOD-0018-FU31` main'de (K-10); (4) Platform sahibinin `role_provisioning_skipped` etiketi için XMC-001 izni: **kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`,
> karar 11; en ve tr etiket satırları, dört şart, AC-32). Aynı olayın `_IndexL10n.cshtml` yük satırı için kapsam teyidi açık (K-20);
> teyit gelmezse DL-1 bekler. `branch` alanı paket metninin dalıdır. Kod dalı dilimde ayrıca açılır
> (öneri `feature/pss/mod-0018-fu31-warehouse-outbound-viewer-exclusion`).
>
> **Revizyon 2 (2026-11-11).** Birinci bağımsız inceleme `UYGUN DEĞİL` (2 ENGEL, 4 ORTA, 4 DÜŞÜK;
> `docs/records/reviews/MOD-0018-FU31/2026-11-11-ce8c53973.md`, hedef sha256 `cb46b3ee…9d77`). Bulguların nasıl kapandığı
> Implementation Notes "İnceleme 1 bulgularının kapanışı" tablosundadır.
>
> **Revizyon 3 (2026-11-11, HEAD `0714c1612`).** (1) K-1 kapandı: MOD-0178 sahibi üç depo rolünün modül hakkı gelen her
> kiracıda, var olanlar dahil, hibe profiliyle kurulmasını beş şartla onayladı
> (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md`, karar 1). Her şart kendi sabotajıyla bir kabul ölçütüdür
> (Runtime Constraints "K-1 beş şartı"; AC-9, AC-26…AC-29). (2) Son bakış (ikinci tur, `KOŞULLU`, 0 ENGEL;
> `docs/records/reviews/MOD-0018-FU31/2026-11-11-337eb0305.md`, hedef sha256 `06307e43…c4d0`) bulguları R2-1…R2-3 işlendi
> (Implementation Notes "Son bakış bulgularının kapanışı").
>
> **Revizyon 4 (2026-11-11, HEAD `f38b90c2a`, main birleşik).** (1) Sahip kararları 02
> (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`): K-2, K-3, K-4, K-5, K-14, K-15, K-17, K-18 önerileri kabul edildi;
> K-17 tanımı o kayıttadır. Açık kalan tek kapı: MOD-0178 sahibinin şart 4 düzeyini kabulü (K-18). (2) MOD-0178 r27 AC-76 (f) ve
> sabotaj (ep): aynı adlı **sistem dışı** rol atlanır; ona dokunulmaz, anahtar verilmez, merkezi denetime "atlandı" düşer, eşitleme
> sürer (yalnız depo profili; ürün profilleri değişmez). (3) Üçüncü tur son bakış (`docs/records/reviews/MOD-0018-FU31/2026-11-11-9ea166b4.md`,
> `KOŞULLU`, 0 ENGEL) F-1 ve F-3 kapatıldı; F-2 K-18 kapısıyla karşılandı.
>
> **Revizyon 5 (2026-11-11, HEAD `fe522f0b2`).** (1) K-18 kapısı kapandı (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md`). (2) Kayıt 03'e göre **yerel denetim satırı kesin**,
> merkezi iletim en iyi çaba: Runtime Constraints "Yerel kesinlik". Şart 4'ün kabul ölçümü (a)–(c) AC-28 ve AC-31'dedir.
> (3) Dördüncü tur son bakış (`docs/records/reviews/MOD-0018-FU31/2026-11-11-fdb7a5c4.md`, `KOŞULLU`, üç DÜŞÜK) F-1…F-3 kapatıldı.
> (4) K-19 kapandı (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`); Platform'un dört şartı AC-32'dir.
>
> **Kaynak ve XMC-001.** İş MOD-0178'den gelir (Putaway / Picking / Packing, domain `supply-chain-execution`, servis
> `Diten.InventoryService`). MOD-0178 r25 onaylıdır: `execution/approvals/approvals.tsv` satır 62 (bu dal ve origin/main aynı),
> paket sha256 `b24ff82545199af399d06ff6273143b75a9fd5d0d6cf0a2bead08fa657416de4`, `approve`, `HIGH`, 2026-11-02. MOD-0178 §7
> satır 605 bu değişikliği "başka modülün dosyası, ayrı WP" diye yazar. WP'nin sahibi MOD-0018 sahibidir. XMC-001 iznini MOD-0178
> sahibi 2026-11-02'de bu WP'ye vermiştir (MOD-0178 §7 satır 605, §19.5 satır 2914-2915). İzin ayrı bir karar dosyasında yazılı
> değildir (K-13).
>
> **DCP-002 kimlik notu.** Ön kontrol ilk sürümden hemen önce koşuldu (2026-11-11):
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU31 --name "Warehouse Outbound Shipment Read Viewer
> Exclusion" --parent MOD-0018` → `OK  MOD-0018-FU31: proven against Blueprint/registry.` (çıkış 0). Keşif (`--discover "warehouse
> outbound shipments viewer permission"`) CT tarafından koşuldu: iki gateway bulgusu (`permissions` → 5056, `warehouse` → 5067),
> ikisi de üretici-tüketici ilişkisi, mükerrer iş değil; rapor sha256 `85291e6a38e9bd05…`. Kayıtta
> (`execution/registries/module-id-registry.md`) `MOD-0018-FU31` satırı yok (`grep -n "MOD-0018-FU3"` → 0 satır, HEAD `98d27bc7d`).
>
> **Golden Reference kararı (Slim / Compact).** İkisi de değil. Bu FU arka uç yetki işidir; ön yüzde yalnız rol adı ve açıklaması
> köprüsü değişir. Yeni sayfa, DataTable, form ya da ön yüz rotası yok. Sayılacak form alanı olmadığı için alan sayımı kuralı
> (≤ 8 slim, > 8 compact) uygulanmaz: `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir (FU20 / FU30
> deseni). `data_mode` yazılmadı, çünkü yeni liste ekranı yok. Dokunulan kayıtlar mevcut `Role`, `RolePermission` ve
> `AuthAuditLog`'dur. `Role` ve `RolePermission` kiracıya aittir ve `EntityBase` üzerinde durur (`Role.cs:3`, `RolePermission.cs:3`).
> `Permission` katalog satırı geneldir (`Permission.cs:18`, `GlobalEntityBase`) ve bu paket onu değiştirmez.
>
> **Ölçüm tabanı.** Çalışma ağacı HEAD `98d27bc7d` (origin/main `084971b1e` birleşik; `git rev-list --left-right --count
> HEAD...origin/main` → `38 0`). `git diff --stat origin/main HEAD -- services frontend` boştur: kod main ile aynıdır. MOD-0178 paketi
> ve InventoryService çalışma ağacında günceldir (MOD-0178 sha256 yukarıdakiyle aynı). Aksi yazılmadıkça her `dosya:satır` bu
> ağaçtan numaralı okumayla ya da `grep -n` ile alındı.

## Module Summary

Bu FU, MOD-0178'in kişisel veri okumasını Auth'ta kapatır. `warehouse.outbound-shipments.read` anahtarı outbound kaydının alıcı
adını ve adresini (`ShipTo`) okutur. MOD-0178 sahibinin kararı Q-10a'ya göre (2026-11-02) bu anahtar varsayılan Görüntüleyici
(Viewer) rolüne otomatik ulaşmaz (MOD-0178 §14.2 satır 2095-2097). Token'daki izinler rol satırlarından olduğu gibi gelir; yalnız
PPM anahtarları hakla süzülür (`TenantEffectivePermissionResolver.cs:29-36`). Bu yüzden Viewer'da kalan **her** satır, kaynağı
ne olursa olsun, gerçek erişimdir.

**Viewer bu anahtarı bugün nereden alır (ölçüm) ve bu paket her yolu nasıl kapatır:**

| # | Yol | Satır kaynağı | Bugünkü kod | Bu paketteki kapanış | Dilim |
|---|---|---|---|---|---|
| 1 | Varsayılan rol şablonu (rol yaratılırken bir kez, hak denetimi yok) | `System` | `DefaultRolePermissionTemplate.cs:207-213`; `DefaultRoleProvisioningRule.cs:26-27`; `RoleProvisioningService.cs:53`, `:82-84` | Yeni rollerde: anahtar `EntitlementOnlyViewerPermissions`'a girer. Var olan rollerde: Viewer geri alma koşucusu (soft delete, denetim satırı) | DL-1 / DL-2 |
| 2 | `PUTAWAY-PICKING-PACKING` modül hakkı eşitlemesi | `Module` (`putaway-picking-packing`) | genel döngü Viewer'a modülün bütün `read` anahtarlarını verir, yalnız ekler (`EntitlementPermissionSyncService.cs:338-370`, `:572-580`) | Hak profili Viewer'a bu anahtarı vermez. Eşitlemenin ilk adımı Viewer'daki eski satırı siler; bu adım doğrulama ve ad çakışmasından önce koşar. Olay gelmeyen kiracıda satırı geri alma koşucusu da süpürür (K-5) | DL-1 / DL-2 |
| 3 | Başka bir modülün manifesti aynı anahtarı bildirirse | `Module` (başka kod) | bugün yok: anahtarı bildiren tek üretim manifesti `PutawayPickingPackingManifestProvider.cs` (tarama, Implementation Notes) | Genel `SelectForRole` Viewer dalı ve bütün özel profil Viewer planları anahtarı kaynak modüle bakmadan dışlar (F-5 seçeneği (i)) | DL-1 |
| 4 | Yöneticinin elle bağlaması | `Manual` | `AssignPermissionCommandHandler.cs:60-101` | **Kapatılmaz** (Q-10a: "yönetici başka bir role elle verebilir"). Hiçbir otomatik yol `Manual` satırı silmez | — |

| | Kapsam | Dilim |
|---|---|---|
| a | Anahtar `EntitlementOnlyViewerPermissions` listesine girer (yol 1, yeni roller) | DL-1 |
| b | `PUTAWAY-PICKING-PACKING` hak profili: Admin bütün anahtarlar, Viewer `read` anahtarları eksi bu anahtar; 3 ayrılmış sistem rolü `WarehouseSupervisor`, `ShippingPlanner`, `WarehouseOperator` (yol 2) | DL-1 |
| c | Güvenli daraltma adımı: Viewer'daki `Module` + `putaway-picking-packing` kaynaklı anahtar satırı, ad çakışmasında, doğrulama hatasında ve hak düşünce de silinir | DL-1 |
| d | Kişisel veri anahtarı Viewer'a hiçbir modül eşitlemesinden gitmez (yol 3) | DL-1 |
| e | Depo hatası aynı kiracıdaki öbür modüllerin verilmesini ve geri alınmasını durdurmaz | DL-1 |
| f | 3 rolün görünen adı ve açıklaması 7 dilde; Rol izinleri, Kullanıcı rolleri ve Roller ekranlarında | DL-1 |
| h | K-1 beş şartı: roller yalnız hakkı olan kiracıda; aynı adlı sistem dışı role dokunulmaz, o rol atlanır ve "atlandı" denetim satırı yazılır, eşitleme sürer (MOD-0178 r27 AC-76 (f)); kullanıcı ataması yok; her rol kurulumu ve izin değişikliği yerel ve merkezi denetim kaydına düşer; tekrar ve eşzamanlı koşuda kopya yok | DL-1 |
| g | Viewer geri alma koşucusu: `BaselineGrantRetraction` Viewer'a ve tek anahtara genelleşir; `System` (ve K-5 (c) ile `Module` + `putaway-picking-packing`) kaynaklı Viewer satırı soft delete, önce denetim satırı; Off / DryRun / Apply, varsayılan Off (yol 1 ve 2'nin eski satırları) | DL-2 |

**Kullanıcı:** Kiracı yöneticisi, depo modülü hakkı açılınca üç hazır rolü rol ekranlarında kendi dilinde, açıklamasıyla görür ve
kişilere elle verir. Görüntüleyici depo listelerini (yerleştirme, lokasyon rolü, toplama, koli) görür ama outbound alıcı bilgisini
görmez. Yönetici bu anahtarı istediği başka bir role elle bağlayabilir.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- `warehouse.outbound-shipments.read`'in `EntitlementOnlyViewerPermissions` listesine ve yeni `ViewerAutoGrantExcludedPermissions`
  listesine girmesi.
- `putaway-picking-packing` modül kodu için saf hak profili ve 3 ayrılmış sistem rol şablonu.
- Profilin mevcut eşitleme yoluna bağlanması: güvenli daraltma adımı, kiracı + kaynak modül sınırlı idempotent hak verme / geri alma,
  ad çakışmasında ve hak düşüşünde daraltmanın sürmesi, depo hatasının öbür modülleri durdurmaması. Kullanıcıya otomatik rol üyeliği yok.
- `BaselineGrantRetraction` / `Q358ShipmentGrantRetractionRunner` / `Q358ShipmentGrantRetractionHostedService`'in Viewer ve tek anahtar
  için genelleşmesi (DL-2).
- 3 rolün `SharedResource` görünen adı ve açıklaması (7 dil) ve üç ekranın köprüsü.

**MOD-0178 sahibinin (değişmez, bu paket dokunmaz):**

- Anahtarların beyanı: `services/Diten.InventoryService/src/Diten.InventoryService.Api/Warehouse/PutawayPickingPackingManifestProvider.cs`
  (135 satır) ve `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/WarehousePermissions.cs` (80 satır).
- Uçlarda `[HasPermission]` zorlaması, pick / koli cevaplarında `shipTo` olmaması (AC-76 (e)) ve AC-34 operatör akışı.

**Kapsam dışı:**

- `services/Diten.InventoryService/**`, Platform modül kataloğu, kiracı hakkı kayıtları, Gateway, yeni ekran, gezinme, sayfa yardımı.
- MVP-6 anahtarı `supplychain.shipments.read`'in herhangi bir role verilmesi (K-7).
- Var olan Admin / Viewer / 10 ürün rolünün açıklamalarının çevirisi (Follow-up Items).
- Rol üyeliği ataması, token içeriği, Production / Staging'de koşucunun `Apply` ile çalıştırılması (ayrı operasyon kapısı).
- FU27 (Hazine), FU29 (rol atama önce-yaz denetimi) ve FU30 (Etiketleme) kapsamları. Bu paket onların dosyalarına yalnız aşağıdaki
  Repo Scope satırlarıyla dokunur. Sıra Dependencies'tedir.

## Owned Objects

| Nesne | Sahip | Kesin değişmez |
|---|---|---|
| `EntitlementOnlyViewerPermissions` içinde `warehouse.outbound-shipments.read` | Auth (`DefaultRolePermissionTemplate`) | Varsayılan Viewer şablonu bu anahtarı hiçbir kiracıda vermez; öbür `warehouse.*.read` anahtarları şablonda kalır |
| `ViewerAutoGrantExcludedPermissions` (yeni, tek anahtar) | Auth (`DefaultRolePermissionTemplate`) | Hiçbir modül eşitlemesi (genel döngü ya da özel profil) bu anahtarı Viewer'a vermez. `SelectFor` bu listeyi okumaz: şablon kuralı yalnız `EntitlementOnlyViewerPermissions`'a bağlı kalır, böylece sabotaj (de) ölçülebilir |
| `PutawayPickingPackingEntitlementGrantProfile` | Auth `Application/Common/Services` | Saf eşleme; `ModuleCode = "putaway-picking-packing"`; bilinen anahtar kümesi (K-3) dışında `warehouse.` önekli anahtar → profil mutasyonu yok (daraltma adımı yine koşar) |
| 3 ayrılmış sistem rolü | Auth, kiracı başına sistem rolü | Authorization Convention tablosundaki küme ∩ beyan; kullanıcı ataması otomatik değil |
| Admin / Viewer depo varsayılanı | Auth hak profili | Admin: beyan edilen bütün anahtarlar; Viewer: `read` eylemli olanlar eksi `warehouse.outbound-shipments.read` |
| Modül kaynaklı haklar | Auth | Kiracı sınırlı; `GrantSource = Module`; `SourceModuleCode = putaway-picking-packing` |
| Viewer geri alma tanımı `Q10aViewerOutboundReadRetraction` (yeni) | Auth `Domain/Authorization` | Rol `Viewer`, tek anahtar, ilke "her zaman geri al"; kaynak `System` (K-5 (c) ile `Module` + `putaway-picking-packing`); `Manual` asla |
| Depo profili denetim satırları | Auth `authAuditLogs` (kesin) + Platform merkezi denetim günlüğü (en iyi çaba) | Her rol yaratımı, her eklenen / silinen depo izni ve atlanan her aynı adlı sistem dışı rol için tam bir yerel satır; kimlik satırın kalıcı kimliğinden türetilir (deterministik), bu yüzden tekrar, eşzamanlı ve çökme sonrası koşu ikinci satır üretmez; yerel yazım başarısızsa değişiklik kayıtsız kalmaz (Runtime Constraints "Yerel kesinlik") |
| 3 `RoleName_{RoleName}` ve 3 `RoleDescription_{RoleName}` kaynak anahtarı × 7 dil | Web `SharedResource` | İngilizce dışı değer `en` ile aynı olamaz |

**Yazma komutu yok. Sorgu, uç, DTO, ön yüz rotası yok.** Yeni kalıcı varlık yok. Mevcut `Permission`, `Role`, `RolePermission`,
`UserRole`, `AuthAuditLog`, `RoleAssignmentVersion` ve kiracı hakkı modelleri kullanılır.

## Entity Fields

Yeni varlık yok. Mevcut alanların bu paketteki değerleri:

| Nesne / alan | Değer ya da kural |
|---|---|
| `Permission.Key` | Authorization Convention tablosundaki anahtarlardan biri; küçük harf, noktalı, 3 parça (PKS-001 §1) |
| `Permission.Module` | `putaway-picking-packing`. Manifest değeri büyük harftir (`PutawayPickingPackingManifestProvider.cs:26`). Auth katalog ucu küçük harfe çevirir (`InternalPermissionsController.cs:74`). Eşitleme kodu aynı biçime normalleştirir (`ModulePermissionResolver.cs:50-51`) |
| `Permission.Resource` / `.Action` | `PermissionKeyParser` ayrımı: `warehouse.outbound-shipments.read` → kaynak `outbound-shipments`, eylem `read` |
| `Permission.Scope` | `Tenant` |
| `Role.Name` | 3 ayrılmış ad; kiracı sistem rolü (`IsSystem = true`); aynı adlı sistem dışı rol → profil rol / hak yazmaz (daraltma yine koşar) |
| `Role.DisplayName` / `.Description` | Saklı değer İngilizce (FU20 deseni, `ProductAbbreviationEntitlementGrantProfile.cs:39-61`); ekran sistem rolünde kaynak eşlemesini gösterir (Frontend File Contract) |
| `RolePermission.TenantId` | Eşitleme / koşucu çağrısının kiracısı; sabit ya da varsayılan kiracı yok |
| `RolePermission.GrantSource` | Atama kaynağı alanı (`RolePermission.cs:34-35`): `System`, `Manual`, `Module`. Alanı olmayan eski belge `System` okunur (koşucu `:85`, `:142-144`) |
| `RolePermission.SourceModuleCode` | `Module` satırında kaynak modül (`RolePermission.cs:37-38`). `Manual` ve `System` satırında `null` (`RolePermission.cs:12`, `:41-42`, `:49-50`; testte de böyle kurulur, `PlatformAccountAtTenantDoorTests.cs:1790`) |
| `RolePermission.IsDeleted` / `.DeletedAt` | Koşucu soft delete yapar (`Q358ShipmentGrantRetractionRunner.cs:150-151`). Eşitlemenin silmesi fiziksel silmedir (`RolePermissionRepository.cs:102-109`; K-15) |
| `AuthAuditLog` | Koşucu satırı: olay `role_permission_revoked` (`BaselineGrantRetraction.cs:25`), deterministik kimlik (`:81-82`), değişiklikten önce (`Q358ShipmentGrantRetractionRunner.cs:136-137`) |

## Repo Scope

Bu planlama görevi yalnız bu paketi yazar. Sonraki, ayrı onaylı teslim aşağıdaki **joker içermeyen** listeyle sınırlıdır.
"yeni" yazılmayan dosya mevcuttur. Her dosya tam yoldur.

**DL-1 — Auth üretim kodu:**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` —
  `EntitlementOnlyViewerPermissions` (`:120-168`, bugün 42 anahtar) bir satır; yeni `ViewerAutoGrantExcludedPermissions` kümesi.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/PutawayPickingPackingEntitlementGrantProfile.cs` —
  **yeni**; saf profil (desen `ProductAbbreviationEntitlementGrantProfile.cs:7-89`, tanım denetimi deseni
  `ProductLegalEntityScopeEntitlementGrantProfile.cs:75-98`).
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` —
  `ReconciliationRoleNames` (`:96-110`); `GrantModuleAsync` (`:132-149`) ve `GrantModuleWithKeysAsync` (`:151-278`) depo kodunda
  önce katalog okuması + daraltma adımı; tanımlayıcı denetimi (`:179-184`, `:221-228`, `:252`); `GrantPermissionsToRolesAsync`
  profil dalı (`:303-336`); `RevokeModuleAsync` sırası (`:383-426`); `SyncTenantModulesAsync` hata biriktirme (`:443-466`);
  `SelectForRole` Viewer dalı (`:576-578`); `ReconcileSpecialProfilesAsync` Viewer planı (`:666-674`) ve depo planı;
  `ResolveDedicatedRolesAsync` şablon listesi modüle sınırlı (`:804-835`); `IsCompositeSpecialModule` (`:922-926`); kurucuya
  `IRoleAuditRecorder` (`:118-130`); depo yolunda rol yaratımı `CreateSystemRoleIfMissingAsync` ile, silme `TryRemoveByIdAsync` ile;
  eşzamanlı eklemede `DuplicateRolePermissionException` "zaten var" sayılır (K-1 şart 4 ve 5).
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRolePermissionRepository.cs` — yalnız ekleme:
  `Task<bool> TryRemoveByIdAsync(Guid id, Guid tenantId, CancellationToken ct)`; varsayılan gövde `NotSupportedException`
  (`IRoleRepository.cs:19-20` deseni), böylece bu üyeyi kullanmayan sahte depolar değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs` — `TryRemoveByIdAsync`:
  `Id + TenantId` süzgeçli `DeleteOneAsync`, `DeletedCount == 1` döner (`RemoveByIdAsync` `:102-109` deseni). Mevcut üyeler değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/RoleAuditEvents.cs` — yeni olay `role_provisioning_skipped` ve
  Platform işlemi `Execute` (15) (`:37-44` sözlüğü; `Diten.Platform.Domain/Enums/AuditEnums.cs:57`). Olay adı mevcut desendir
  (`role_` öneki, geçmiş zaman: `role_created`, `role_permission_granted`, `:18-22`). Sözlükte olmayan olay iletilmez
  (`RoleAuditRecorder.cs:38-43`), bu yüzden ekleme zorunludur.
- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRoleAuditRecorder.cs`,
  `…/Common/Services/RoleAuditRecorder.cs`, `…/Common/Interfaces/IRbacAuditRecorder.cs`, `…/Common/Services/RbacAuditRecorder.cs` —
  yalnız ekleme: deterministik kimlikli `RecordOnceAsync(Guid auditId, …) → bool`. Davranış: yerel satırı mevcut
  `IAuthAuditService.WriteOnceAsync` ile yazar (`AuthAuditService.cs:29-50`, `IAuthAuditService.cs:18`); **yerel hata yutulmaz,
  çağırana fırlar**; yalnız `true` dönünce Platform'a iletir; iletim hatası yutulur ve `Warning` ile günlüğe yazılır. İki arayüzde
  de üye **varsayılan gövdeyle** girer: `=> throw new NotSupportedException("Idempotent role audit write is unavailable.");`
  (`IAuthAuditService.cs:18-19` deseni). Böylece bugünkü dört sahte sınıf değişmeden derlenir (dördüncü tur F-1:
  `Roles/RoleProvisioningServiceTests.cs:228`, `Roles/AssignPermissionCommandHandlerTests.cs:286`,
  `…/InternalPermissionsControllerTests.cs:883`, `Roles/RoleAuditRecorderTests.cs:128`); varsayılan gövde kapalı-başarısızdır: üyeyi
  sağlamayan bir uygulamayla depo yolu yazmadan durur. Mevcut `RecordAsync` üyeleri ve "asla fırlatmaz" sözleşmeleri
  (`IRbacAuditRecorder.cs:3-8`, `IRoleAuditRecorder.cs:3-10`) değişmez. FU29 aynı arayüzlere başka üyeler ekler (K-9).
- Platform ekranı etiketi — **izin kapsamı yalnız bu satırlardır** (XMC-001, `docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`, karar 11; K-19 kapandı):
  `frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx` ve `…/AuditLogIndex.tr.resx` — her birine yalnız
  bir `AuditLog.Event.role_provisioning_skipped` satırı (`AuditLog.Event.role_*` satırları `:205-209` yanına); başka satıra
  dokunulmaz. Değerler: en "Role setup skipped (name in use)", tr "Rol kurulumu atlandı (ad kullanımda)" (öneri).
- `frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml` — **izin kapsamı dışında, K-20 teyidine bağlı:** `AuditLogEventLabels`
  sözlüğüne (`:136-157`) tek satır `["role_provisioning_skipped"] = Localizer["AuditLog.Event.role_provisioning_skipped"].Value`.
  Ölçüm: bu satır olmadan `UserAuditEventLabelGuardTests.The_audit_log_payload_labels_exactly_the_vocabulary` (`:52-59`) kırmızı
  verir ve ekran etiketi okuyamaz (`wwwroot/assets/js/Platform/AuditLog/index.js:1190-1194` yalnız `L.AuditLogEventLabels`'tan
  okur, yoksa `null`). Satır sabit metin taşımaz, yalnız kaynak anahtarını yayınlar.

**DL-1 — Auth testleri:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs` (tam liste testi `:186-337`).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingEntitlementGrantProfileTests.cs` — **yeni**.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/PutawayPickingPackingPermissionOnboardingMongoTests.cs` —
  **yeni**; sabit veritabanı `diten_auth_fu31_itest`; ayrı sahipli loopback Mongo; uygulama portu 27017 yasak (FU20 deseni
  `ProductAbbreviationPermissionOnboardingMongoTests.cs:22`, `:202-212`).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs`
  — yazıcı envanteri (Runtime Constraints "Mimari sabit testler"): `EntitlementPermissionSyncService.cs` için yeni satırlar
  `IRolePermissionRepository|_rolePermissions.TryRemoveByIdAsync|n` ve `IRoleRepository|_roles.CreateSystemRoleIfMissingAsync|1`;
  `RolePermissionRepository.cs|RolePermission|Collection.DeleteOneAsync|2` → 3 (`:503`); `:413-415` kod anında ölçülen değerle.
  Her değişen satırın üstüne gerekçe yorumu. Yeni test: `EntitlementPermissionSyncService.cs` ve profil dosyası için envanterde
  `UserRole` / `IUserRoleRepository` satırı **yok** (K-1 şart 3). `AddPersistence` parmak izi (`:682`) değişmez.
- Kurucu imzası değiştiği için yalnız `new EntitlementPermissionSyncService(` çağrısı güncellenen beş test yeri (mekanik):
  `Roles/EntitlementPermissionSyncServiceTests.cs:2202`, `:2232`; `Roles/ProductAbbreviationPermissionOnboardingMongoTests.cs:39`;
  `Roles/ProductLegalEntityScopePermissionOnboardingMongoTests.cs:46`; `Roles/ProductIdentityLifecyclePermissionOnboardingMongoTests.cs:42`.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementSyncConsumerTests.cs` — K-1 şart 1 testleri
  (hak listesinde depo yok → rol yok).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleAuditRecorderTests.cs` — `RecordOnceAsync`
  (ilk çağrı yazar ve iletir, ikinci çağrı ne yazar ne iletir).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/UserAuditEventLabelGuardTests.cs` — değişmez; yeni olay
  için Platform etiketleri eklenmezse kırmızı verir (beklenen koruma; AC-32 şart 4).
- AC-32 testleri (yeni test sınıfları, Platform dosyası değil): `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/RoleAuditEventNamingTests.cs`
  (**yeni**, şart 3) ve `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs` içinde Platform etiketi bölümü
  (şart 1 ve 2).
- Salt okunur gerileme: `ProductAbbreviationEntitlementGrantProfileTests.cs`, `ProductLegalEntityScopeEntitlementGrantProfileTests.cs`,
  `ProductIdentityLifecycleEntitlementGrantProfileTests.cs`, `RoleProvisioningServiceTests.cs` (hepsi `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/`).

**DL-1 — Web (rol adı ve açıklaması; FU30 / FU27 D79/9 deseni):**

- `frontend/Diten.Web/Resources/SharedResource.en.resx`, `…/SharedResource.tr.resx`, `…/SharedResource.fr.resx`, `…/SharedResource.es.resx`,
  `…/SharedResource.zh.resx`, `…/SharedResource.ar.resx`, `…/SharedResource.ru.resx` — her birine 3 `RoleName_{RoleName}` ve
  3 `RoleDescription_{RoleName}` satırı (bugün `RoleName_` 4 satır, en `:567-570`; `RoleDescription_` 0 satır).
- `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:152-158`) — 3 giriş.
- `frontend/Diten.Web/Views/Governance/UserRoleAssignments/_IndexL10n.cshtml` (`RoleNames` `:32-38`) — 3 ad girişi ve yeni
  `RoleDescriptions` sözlüğü.
- `frontend/Diten.Web/wwwroot/assets/js/Governance/UserRoleAssignments/index.js` — sistem rolünde açıklama sözlükten (`:147`).
- `frontend/Diten.Web/Views/Governance/Roles/_IndexL10n.cshtml` ve `frontend/Diten.Web/wwwroot/assets/js/Governance/Roles/index.js` —
  **köprü main'de yoksa FU31 ekler** (K-8 kapandı): `RoleNames` + `RoleDescriptions`; sistem rolünde tablo sütunu `displayName`
  (`:218`), hızlı görünüm başlığı / alanı (`:104`, `:107`) ve açıklama (`:111`) sözlükten. Bugün iki dosyada `grep -n RoleNames` → 0.
- `frontend/Diten.Web.Tests/Governance/WarehouseRoleNameL10nGuardTests.cs` — **yeni**; beklenen rol kümesini üretim profilinin
  kaynak dosyasından okur (desen `frontend/Diten.Web.Tests/Navigation/NavManifestL10nGuardTests.cs`).

**DL-2 — Auth üretim kodu (Viewer geri alma koşucusu):**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs` — `Definition`'a hedef rol adı
  (varsayılan `Admin`), ilke (`EntitlementAware` varsayılan / `AlwaysRevoke`) ve kaynak kümesi (`System` ve isteğe bağlı
  `Module` + kaynak modül kodu); `Grant` kaydına `SourceModuleCode` (`:46`); tek aday koşulu `IsCandidate(definition, grant)`:
  `Plan` adayları ilkeye ve **kaynak modül koduna göre** bununla süzer (`:66-69`; son bakış R2-1) ve koşucunun kiracı atlama
  koşulu da aynı yöntemi çağırır (üçüncü tur F-1). Q358 ve G7 tanımlarının davranışı değişmez.
- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q10aViewerOutboundReadRetraction.cs` — **yeni**; tanım
  (ad `q10a`, ayar `Q10aViewerRetraction:Mode`, denetim kaynağı `q10a-viewer-outbound-read-retraction`, karar dosyası K-17).
- `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs` — rol süzgeci tanımdan
  (`:74-80`); `Grant` kurulumu `SourceModuleCode`'u taşır (`:91`); kiracı atlama koşulu "System satırı yok" yerine
  `!tenant.Any(g => BaselineGrantRetraction.IsCandidate(definition, g))` olur (Plan ile aynı koşul), böylece yalnız `Module` adayı olan kiracı da işlenir (`:111`; R2-2); `AlwaysRevoke`'ta hak okuması yok (`:114-123`);
  koşullu güncelleme süzgeci tanımın kaynak kümesinden ve kaynak modül kodundan (`:140-144`); denetim satırında rol adı tanımdan
  (`:196`) ve `before.grantSource` / `before.sourceModuleCode` satırın gerçek kaynağından (`:200`; bugün hep `System`; R2-2).
  **Yeni yazma çağrısı eklenmez** (envanter `:380-382` değişmez). Parmak izi etkisi yok: `AddPersistence` bu dosyayı içermez.
- `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs` —
  `Definitions` listesine üçüncü tanım (`:24-25`); özet günlüğünde rol adı tanımdan (`:45-48`).
- DI: değişiklik yok. Barındırılan servis zaten `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/DependencyInjection.cs:90`'da
  kayıtlı. `AddPersistence` değişmez.
- Yapılandırma: değişiklik yok. Ayar yoksa kip `Off`'tur (`BaselineGrantRetraction.cs:52-57`; `appsettings*.json`'da `Retraction`
  anahtarı yok, `grep` → 0). Ortam başına kip, ortam değişkeniyle (`Q10aViewerRetraction__Mode`) operasyon adımında verilir.

**DL-2 — Auth testleri:**

- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q10aViewerOutboundReadRetractionTests.cs` — **yeni**;
  plan testleri + gerçek Mongo koşucu testleri (desen `Q358ShipmentGrantRetractionTests.cs:22`, `:71-78`).
- Gerileme: `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Authorization/Q358ShipmentGrantRetractionTests.cs`
  (312 satır) ve `…/Authorization/G7SandopCapacityGrantRetractionTests.cs` (146 satır) — değişmeden yeşil; tanım imzası değişirse
  yalnız kurucu çağrısı güncellenir.

**Neden genişletildi:** CT iletisindeki ilk liste yalnız iki Auth dosyası ve iki testi sayıyordu. Profil dosyası ve testleri FU20 /
FU30 deseninin zorunlu parçasıdır. Gerçek Mongo testi kanıt seviyesi E4 için gerekir. DL-2 dosyaları inceleme bulgusu F-1'in (şablon
satırı her kiracıda kalır) kapanışıdır. Web dosyaları gerekir, çünkü üç yeni rol kiracı ekranlarında adı ve açıklamasıyla görünür
(`Layout = "_LayoutTenantShell"`: `Views/Governance/Roles/Index.cshtml:8`, `RoleAssignments/Index.cshtml:8`,
`UserRoleAssignments/Index.cshtml:7`); çekirdek kural 4 kiracı ekranında 7 dil ister.

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, Blueprint çalışma kitapları, DCP'ler, backlog.
- `execution/registries/module-id-registry.md`, `execution/approvals/**`, `execution/domains/platform-shared-services/domain-config.md`
  — bu görevde. Kayıt satırı ayrı değişiklikle yazılır (Ready-for-dev Checklist).
- Bütün öteki paketler; özellikle MOD-0178, MOD-0018-FU27 (iki dosya), MOD-0018-FU29, MOD-0018-FU30 ve `docs/records/**`.
- Repo Scope dışındaki bütün Auth dosyaları: token üretimi / yenileme, kullanıcı-rol ve rol-izin işleyicileri (FU29 alanı),
  `DataSeeder.cs`, `FullCatalogPermissionGrantService.cs`, `RoleProvisioningService.cs`, `DefaultRoleProvisioningRule.cs`,
  `Q358ShipmentGrantRetraction.cs` (tanım değerleri), `Persistence/DependencyInjection.cs` (`AddPersistence` parmak izi),
  `Infrastructure/DependencyInjection.cs`, `TenantEffectivePermissionResolver.cs`, öteki profil dosyaları, `appsettings*`, gizli bilgiler.
- `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `services/Diten.MdmService/**`, `gateway/**` (`ocelot.json` yalnız
  `integration-agent`).
- `frontend/**` — Repo Scope'taki Web dosyaları dışında; o dosyalarda yalnız rol adı / açıklaması satırları ve onları okuyan kod.
  `_Layout.cshtml` donuk. `frontend/Diten.Web.Tests/Warehouse/**` (MOD-0178'in testleri) değişmez.
- Katalog / hak eşitlemesi çalıştırma, koşucunun `Apply` ile çalıştırılması, rol üyeliği, kiracı verisi, Production / Staging.

## Dependencies

| Bağımlılık | Durum (ölçüm 2026-11-11, HEAD `98d27bc7d`) | Etki |
|---|---|---|
| Ana MOD `MOD-0018`; FU13 token / önbellek sınırlı bayatlık | var | Eşitleme rol atama sürümünü artırmaz (K-6); koşucu `Apply`'da artırır (`Q358ShipmentGrantRetractionRunner.cs:171`) |
| MOD-0178 r25 | onaylı (`approvals.tsv` satır 62, 2026-11-02, HIGH, sha256 `b24ff825…`) | Kaynak sözleşme: §14.2 (satır 2068-2124), §14.3 (satır 2126-2138), AC-34 (satır 2204), AC-76 (satır 2253), sabotajlar (de) / (dx) / (df) (satır 2410-2413) |
| MOD-0178 r27 | **main'de değil**; PR #402 açık (okuma kopyası sha256 `592da99c87eb8f0651cd4a1f9c6029c16e005347874608fcae692bcc43f93c83`, 3318 satır); onay bekliyor (`approval_status: pending`) | Kaynak: AC-76 (f) (r27 satır 2315), sabotaj (ep) (satır 2476-2477), §14.3 (satır 2194-2198). Bu paket r27 metnine göre yazıldı; r27 değişirse AC-30 yeniden ölçülür. r27 main'e girmeden önce bu paketin onay satırı yazılabilir, ama AC-76 (f) izlenebilirliği PR #402'nin birleşmesine bağlıdır |
| MOD-0178 anahtar beyanı | manifest `PUTAWAY-PICKING-PACKING` (`PutawayPickingPackingManifestProvider.cs:26`) 20 anahtar; `ApiPermissions: []` (`:134`); `WarehousePermissions.Implemented` = S1 (9) + Dl4 (2) + Dl5 (9) = 20 (`WarehousePermissions.cs:56-79`) | Profil bugün 20 anahtarla çalışır. S3 anahtarları kodda yok (K-3) |
| MOD-0178 DL-4 kabul kapısı | MOD-0178 §23 satır 3136; §7 satır 605; DL-5 / DL-6 kabul kayıtları açık kalan olarak anıyor (`docs/records/audits/2026-11/mod-0178-dl5-ct-acceptance-2026-11-06.md:60-61`, `…/mod-0178-dl6-ct-acceptance-2026-11-06.md:72`) | Bu paketin DL-1 kodu main'de = AC-76 (a)–(d) ölçülebilir; DL-2 = Q-10a'nın var olan kiracılarda kapanışı |
| Anahtarın main'e girişi | `warehouse.outbound-shipments.read` manifestte `9d7bab02b`'den beri (MOD-0178 DL-2, 2026-10-31); ilk warehouse manifesti `c5ffb454c` (2026-10-29) | O tarihten sonra yaratılan Viewer rollerinde `System`, hakkı açılan kiracıların Viewer'ında `Module` satırı olabilir. Sayı DL-2'nin DryRun koşusuyla ölçülür |
| `EntitlementOnlyViewerPermissions` | 42 anahtar (`DefaultRolePermissionTemplate.cs:120-168`); tam liste testi `DefaultRolePermissionTemplateTests.cs:186-337` | +1 → 43. FU27 / FU30 aynı listeye ekler; sayı kod anında yeniden ölçülür |
| MOD-0018-FU30 (Etiketleme) | `draft`, kodu yok | Aynı Auth dosyaları, `SharedResource` dosyaları ve köprüler. Önce birleşen kazanır |
| MOD-0018-FU27 (Hazine) | `draft`, kodu yok | Aynı Auth dosyaları ve köprüler (FU27 §5.5 Roller köprüsü); aynı kural |
| Platform denetim ekranı etiketleri (K-19, K-20) | K-19 kapandı (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`): yalnız en ve tr etiket satırları, dört şart; `_IndexL10n.cshtml` yük satırı kapsam dışı (K-20 açık); FU29 DL-2 aynı dosyalara S-9 izniyle ekleme yapar | `role_provisioning_skipped` için en / tr satırları; yük satırı K-20 teyidiyle; önce birleşen kazanır |
| MOD-0018-FU29 (rol atama önce-yaz denetimi) | `ready-for-dev`; onay satırı bu dalda `approvals.tsv` satır 68 (`--deferred`), origin/main'de yok; kodu yok | Anlam çakışması yok: FU29 hak eşitlemesini ve `Q358ShipmentGrantRetractionRunner`'ı "sistem yolu" diye kapsam dışı tutar (FU29 paketi satır 164). Dosya çakışması: `UserRoleAssignments/_IndexL10n.cshtml` ve `UserRoleAssignments/index.js` (FU29 DL-1 hata kodları `:63`; bu paket `RoleNames` / `RoleDescriptions` ve `:147`). Bu paketin elle atama testleri depodan kurulur; FU29 işleyici değişikliği onları etkilemez |
| Auth denetim defteri | `auth-kullanici-iletimi` `b`; `auth-gunlugu` ve `auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:10-14`) | Bu paket yazma komutu eklemez; defter değişmez (Audited Events) |
| Bağımlı (başka modülün) anahtarı | `supplychain.shipments.read` sevk eşitlemesi için gerekir (MOD-0178 §14.2 satır 2091-2093) | Bu paket vermez (K-7) |

## Runtime Constraints

**Modül kodu ve profil seçimi.**

- Manifest kodu `PUTAWAY-PICKING-PACKING`. Eşitleme kodu normalleştirir: `putaway-picking-packing` (`ModulePermissionResolver.cs:50-51`).
  Katalogdaki `Permission.Module` aynı değerdir (`InternalPermissionsController.cs:74`). Karşılaştırma büyük / küçük harf duyarsızdır.
- Modül kodu `DefaultRolePermissionTemplate.AdminModules` listesinde değildir (`:66`). Hak olmayan kiracının Admin'i depo anahtarı almaz.
- Profil iki giriş yolundan tetiklenir: `GrantModuleAsync` (`:132-149`) ve `GrantModuleWithKeysAsync` (`:151-278`); ikisi de
  `GrantPermissionsToRolesAsync`'e iner (`:148`, `:277`).

**Depo eşitlemesinin sırası (tek öneri).** Kod `putaway-picking-packing` iken:

1. Katalog okunur (bugün `:199`; depo kodunda tanımlayıcı denetiminden önce).
2. **Güvenli daraltma adımı:** kiracının Viewer rolünde `GrantSource = Module`, `SourceModuleCode = putaway-picking-packing`,
   anahtar `warehouse.outbound-shipments.read` olan satır silinir. Bu adım yalnız daraltır, ekleme yapmaz, `Manual` ve `System`
   satırına dokunmaz. Adım her zaman koşar: tanımlayıcı ya da katalog doğrulaması başarısız olsa da, ad çakışması olsa da.
3. Tanımlayıcı denetimi: boş / yinelenen (`:179-184` deseni), katalogda depo anahtarı varken boş küme (`:221-228` deseni), beyan ile
   etkin modül kataloğunun eşitliği (`:252` deseni), K-3 küme kuralı. Hata → hata fırlatılır; adım 2 zaten koşmuştur.
4. Katalog tanımı denetimi (`Scope = Tenant`, `Module = putaway-picking-packing`, kaynak / eylem anahtardan; `Ordinal`).
5. Admin / Viewer planı (ad çakışmasından **bağımsız**): Admin beyan edilen bütün anahtarlar; Viewer `read` eylemliler eksi
   `ViewerAutoGrantExcludedPermissions`. Eksik eklenir, bu kaynağın fazla satırı silinir.
6. Ayrılmış roller (MOD-0178 r27 AC-76 (f)): 3 ad yalnız depo şablonlarıyla çözülür (ürün şablonları denetlenmez; bugün
   `ResolveDedicatedRolesAsync` her çağrıda bütün şablonları denetliyor, `:804-835`). Ayrım `Role.IsSystem` ile yapılır: aynı adlı
   rol `IsSystem = false` ise **o rol atlanır**: ona ne rol alanı ne izin yazılır, ad / görünen ad / açıklama / izin kümesi aynen
   kalır; `role_provisioning_skipped` denetim satırı yazılır (aşağıda). Öbür ayrılmış roller normal kurulur ve izinlerini alır. Ad çakışması
   **hata değildir**, hata biriktirme listesine girmez, eşitleme fırlatmaz. Adım 5 (Admin / Viewer) ve adım 2 (daraltma) her durumda
   koşmuştur. Benimseme yoktur: sistem dışı rol sistem rolüne çevrilmez, ona `Module` satırı yazılmaz (FU20 kuralı).
7. Ayrılmış rol planları: şablon ∩ beyan. Yalnız eşleşen kiracı + `Module` + `putaway-picking-packing` satırları eklenir ya da
   silinir (`:734-742` süzgeci).

Ürün yolunun son dalı ABB ve kapsam dışındaki her ayrılmış rolü yaşam döngüsü şablonunda `.Single` ile arar (`:704-705`); depo rolleri
o dala girmez, depo planı ayrıdır.

**Ürün profilleri değişmez.** ABB, ürün kapsamı ve ürün kimliği yaşam döngüsü profillerinde aynı adlı sistem dışı rol bugünkü gibi
o profilin eşitlemesini hatayla bitirir (`:828-832`, `:857-861`): ürün profili kendi çakışmasında yine fırlatır; `SyncTenantModulesAsync`
yolunda bu hata, öbür modüller verilip bayat modüller geri alındıktan **sonra** fırlatılır (hata biriktirme; AC-23). Atlama davranışı yalnız depo profilindedir; ürün yolunun testleri
(`EntitlementPermissionSyncServiceTests.cs:1577-1590` çakışma testleri dahil) değişmeden yeşil kalır (AC-13).

**"Atlandı" denetim satırı (tek öneri).** Olay `role_provisioning_skipped` (Platform işlemi `Execute`, sonuç `Succeeded`: eşitleme adımı
atlama kararıyla tamamlandı); varlık = çakışan özel rol (`EntityType = Role`, `EntityId` = o rolün kimliği); üst veri yalnız
`roleName`, `reason = name_conflict_non_system`, `sourceModuleCode = putaway-picking-packing`, `trigger = entitlement-sync`; kişisel
veri yok. Yazım `IRoleAuditRecorder.RecordOnceAsync` ile, deterministik kimlikle: kimlik = MD5("fu31-skip|{tenant:N}|{roleName}|
{özelRolId:N}|name_conflict_non_system") (`BaselineGrantRetraction.cs:88` deseni). **Seçim: yalnız durum değişince, her koşuda
değil.** Aynı kiracıda aynı özel rol durdukça tekrar koşu aynı kimliği üretir, `WriteOnceAsync` `false` döner, ikinci satır ve ikinci
iletim olmaz; eşzamanlı iki koşuda `_id` benzersizliği tek kazanan seçer (şart 5, AC-29 ile tutarlı). Özel rol silinip yeniden
yaratılırsa kimlik değişir ve yeni durum bir kez yazılır. Yerel satır kesin, iletim en iyi çaba ("Yerel kesinlik").

**Kişisel veri anahtarı hiçbir modül eşitlemesinden Viewer'a gitmez (yol 3).** `SelectForRole` Viewer dalı (`:576-578`) ve ürün
profilinin Viewer planı (`:666-674`) `ViewerAutoGrantExcludedPermissions`'ı dışlar. Bugün anahtarı yalnız depo manifesti bildirir
(tarama, Implementation Notes); bu kural başka bir manifest bildirse de Viewer'ı korur.

**Hak düşünce (`RevokeModuleAsync`, `:373-426`).** Depo kodunda sıra: önce Admin ve Viewer'daki `Module` + `putaway-picking-packing`
satırları silinir; sonra ayrılmış roller çakışma **fırlatmadan** toplanır (`createMissing: false`): `IsSystem = false` aynı adlı rol
atlanır, ona dokunulmaz, hata fırlatılmaz (geri almada "atlandı" satırı yazılmaz: bir şey yaratılmadı). Bugün ürün kodunda çakışma
geri almayı durdurur (`:383-396` → `:828-832`); ürün yolu değişmez. `ReconciliationRoleNames`
3 adı içerir; yoksa hak düşünce bu rollerdeki satırlar kalır (`RevokeStaleModulesAsync` `:534-569`).

**Depo hatası öbür modülleri durdurmaz.** Kural yolunda (`SyncTenantModulesAsync`, `:443-466`) hatalar biriktirilir; döngü ve
`RevokeStaleModulesAsync` tamamlanır; sonra tek hata ya da `AggregateException` fırlatılır (`SyncTenantModulesWithKeysAsync`
deseni, `:485-522`). Bugün `IsCompositeSpecialModule` (`:457-460`, `:922-926`) ürün kodunda döngüyü hemen keser. Öneri: aynı
biriktirme ürün koduna da uygulanır (davranış daha çok yakınsar, yine fırlatır); `SyncTenantModulesAsync` için ürünün anında
fırlatmasını sabitleyen test yok (`EntitlementPermissionSyncServiceTests.cs`'te `SyncTenantModulesAsync` çağrıları `:373-438`,
`:1916`, `:2127`; hiçbiri `ThrowsAsync` değil).

**Varsayılan roller ve geriye dönük etki.**

- Yeni Viewer rolleri: şablon anahtarı vermez (`EntitlementOnlyViewerPermissions`).
- Var olan Viewer'daki `System` satırı: eşitleme dokunmaz; DL-2 koşucusu kaldırır (aşağıda).
- Var olan Viewer'daki `Module` + `putaway-picking-packing` satırı: o kiracıya bir sonraki hak olayında (`EntitlementSyncConsumer.cs:49-59`,
  `InternalEventsController.cs:282-301`) adım 2 siler. Olay gelmeyen kiracıda K-5 (c) ile DL-2 koşucusu soft delete eder.
- Elle atama (kural 4): hiçbir otomatik yol `Manual` satırı silmez ya da yeniden yazmaz. `Manual` satırın `SourceModuleCode`'u
  `null`'dır (`RolePermission.cs:49-50`), yani `:735-741` süzgecinin iki koşulu da onu korur.
- **Bilinen davranış (K-12):** Viewer'da `Module` satırı dururken yönetici aynı anahtarı Viewer'a elle bağlarsa cevap 409
  `PermissionAlreadyGranted` olur, `Manual` satırı yazılmaz (`AssignPermissionCommandHandler.cs:71-77`, `:100-101`). Eşitleme
  `Module` satırını siler; yönetici bağlamayı yeniden yapmalıdır.
- Ayrılmış roller sistem rolüdür. Yöneticinin bu rollerden sildiği `Module` satırı bir sonraki eşitlemede geri gelir (FU20 davranışı);
  elle eklenen (`Manual`) satır kalır.

**DL-2 — Viewer geri alma koşucusu (Q358 deseni).**

- Tanım: rol `Viewer` (sistem rolü, `TenantId ≠ Guid.Empty`), tek anahtar `warehouse.outbound-shipments.read`, ilke `AlwaysRevoke`:
  hak durumu okunmaz, her aday satır `SoftDelete`'tir. Gerekçe: anahtar Viewer'a hak olsa da otomatik gitmez (Q-10a), bu yüzden
  "hak varsa kaynağı düzelt" dalı (`BaselineGrantRetraction.cs:73-77`) Viewer için yanlıştır.
- Aday kaynaklar: `System` ve alanı olmayan eski belge (bugünkü koşullu güncelleme süzgeci `:142-144`); K-5 (c) seçilirse ayrıca
  `Module` + `SourceModuleCode = putaway-picking-packing`. `Manual` asla aday değildir.
- Kip: `Off` (varsayılan; ayar yoksa hiçbir şey okunmaz, `:65-66`) / `DryRun` (hiçbir şey yazmaz; plan günlüğe yazılır `:125-131`) /
  `Apply`. Bilinmeyen değer `Off`'tur (`BaselineGrantRetraction.cs:52-57`).
- `Apply`: her değişiklikten **önce** deterministik kimlikli denetim satırı (`:136-137`); koşullu güncelleme yalnız hâlâ canlı ve
  hâlâ aday kaynaklı satırı değiştirir (`:140-153`); soft delete `IsDeleted` + `DeletedAt` + `UpdatedAt` / `UpdatedBy` (`:150-151`);
  değişmeyen satır için kendi `…_not_applied` satırı (`:161-167`); kiracıda bir şey değiştiyse rol atama sürümü artar (`:171`).
  Tekrar koşu bir şeyi iki kez değiştirmez.
- Kiracı sınırı: satırlar kiracıya göre gruplanır (`:108-109`); rolüyle kiracısı uyuşmayan satıra dokunulmaz, günlüğe yazılır
  (`:103-106`); bir kiracının hatası öbürünü durdurmaz (`:177-182`).
- Q358 ve G7 tanımları değişmez: hedef rol `Admin`, ilke `EntitlementAware`, kaynak yalnız `System`.
- **Ortam başına salt okunur sayım (DryRun):** her ortamda (dev, staging, prod) önce `Q10aViewerRetraction__Mode=DryRun` ile bir
  başlatma; özet satırı (`Q358ShipmentGrantRetractionHostedService.cs:45-48`, rol adıyla) taranan Viewer rolü, planlanan satır,
  bilinmeyen ve başarısız kiracı sayısını verir; satır başına günlük kiracı / rol kimliği / anahtar / eylem taşır, kişisel veri
  taşımaz. Sayılar teslim kaydına (dev) ya da operasyon kaydına (staging, prod) yazılır. `Apply` her ortamda ayrı sahip kararıdır;
  Production'da Production kapısı ayrıca gerekir. Koşudan sonra ayar kaldırılır (`Off`).

**K-1 beş şartı (kod tasarımı; karar kaydı `docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md`).**

| Şart | Bugünkü kod (ölçüm) | Bu paketin tasarımı (tek öneri) | Kabul |
|---|---|---|---|
| 1. Roller yalnız `PUTAWAY-PICKING-PACKING` hakkı olan kiracıda | Profil yalnız eşitleme bir modülü verirken koşar. Tüketici modülü yalnız kesin okumada listede varsa verir (`EntitlementSyncConsumer.cs:153-166`), listede yoksa geri alır (`:157-162`), okuma kesin değilse hiçbir şey yapmaz (`:100-108`). `SyncTenantModulesWithKeysAsync` yalnız hak listesini dolaşır (`EntitlementPermissionSyncService.cs:488-506`) | Ayrılmış rol yalnız depo **verme** yolunda (`createMissing: true`) yaratılır. Daraltma adımı, `RevokeModuleAsync` ve DL-2 koşucusu rol yaratmaz (`createMissing: false`) | AC-26 |
| 2. Aynı adlı kendi rolü varsa üzerine yazılmaz | `ResolveDedicatedRolesAsync` sistem dışı aynı adlı rolde hata verir (`:828-832`, `:857-861`); `CreateSystemRoleIfMissingAsync` var olan rolü yalnız bulur, alanlarını değiştirmez (`RoleRepository.cs:89-121`, yalnız `SetOnInsert`); `uq_roles_tenant_name_active` ikinci etkin aynı adlı rolü engeller (`MongoDbIndexConfigurations.cs:135-142`) | Ayrım `IsSystem` ile: sistem dışı aynı adlı rol atlanır; adı, görünen adı, açıklaması ve izin satırları değişmez; ona izin yazılmaz; öbür iki rol kurulur; `role_provisioning_skipped` satırı bir kez; eşitleme fırlatmaz; Admin / Viewer planı ve daraltma yine uygulanır (MOD-0178 r27 AC-76 (f)) | AC-30 (AC-9, AC-21, AC-22 yeniden yazıldı) |
| 3. Kullanıcı ataması yok | Eşitleme servisinin kurucusunda `IUserRoleRepository` yok (`:118-130`); yazıcı envanterinde bu dosya için `UserRole` satırı yok (`ProductIdentityEntitlementReconciliationCommandContractTests.cs:413-415`; kullanıcı-rol yazıcıları yalnız `:365`, `:367`, `:398`, `:419-420`, `:439`, `:461`, `:469`) | Değişmez; yeni envanter iddiası ve gerçek Mongo `userRoles` sayımı bunu sabitler | AC-27 |
| 4. Her kurulum merkezi denetim kaydına düşer (kayıt 03: yerel kesin, merkezi en iyi çaba) | Eşitleme hiçbir denetim satırı yazmaz (kurucu yazıcı almaz). Rol komutları `IRoleAuditRecorder` kullanır: önce yerel `authAuditLogs` (`RoleAuditRecorder.cs:31-36`, `RbacAuditRecorder.cs:28-41`), sonra Platform merkezi günlüğü (`PlatformAuditForwarder.cs:52-110`, `POST /api/internal/audit/append`; olay → işlem eşlemesi `RoleAuditEvents.cs:37-44`). Bugünkü yerel yazım hatayı yutar (`RbacAuditRecorder.cs:37-41`) | Depo yolunda eşitleme `IRoleAuditRecorder.RecordOnceAsync`'i çağırır: `role_created`, `role_permission_granted`, `role_permission_revoked` (daraltma dahil), `role_provisioning_skipped`. Kimlik satırın kalıcı kimliğinden; yerel yazım kesin (yutulmaz), merkezi iletim en iyi çaba. Sıra ve çökme davranışı aşağıdaki "Yerel kesinlik"tedir. Aktör sistemdir (`ActorSystem`, `PlatformAuditForwarder.cs:141-152`) | AC-28 (a), (b); AC-31 (c) |
| 5. Tekrar koşuda kopya yok | Rol: `uq_roles_tenant_name_active`; izin: `(RoleId, PermissionId, TenantId)` benzersiz dizini (`MongoDbIndexConfigurations.cs:166`); eşzamanlı ekleme `DuplicateRolePermissionException` fırlatır (`RolePermissionRepository.cs:43-58`). Denetim yazıcısı kendiliğinden tekilleştirmez | Rol ve izin satırını dizinler tekil tutar; denetim satırını **deterministik kimlik** tekil tutar (`WriteOnceAsync`, `_id` benzersizliği): `role_created` = H(rol kimliği), `role_permission_granted` / `role_permission_revoked` = H(izin satırının kimliği), `role_provisioning_skipped` = H(kiracı, rol adı, özel rol kimliği, neden). Bir satır kimliği bir kez eklenir ve bir kez silinir; bu yüzden tekrar, eşzamanlı ya da çökme sonrası koşu aynı kimliği üretir. `DuplicateRolePermissionException` "zaten var" sayılır | AC-29 |

**Yerel kesinlik (kayıt 03; tek öneri).** Kural: denetim satırı her zaman **o anda var olan kalıcı bir satırın kimliğinden**
türetilir; bu yüzden kayıt satırın var olduğu anda yazılır.

| Değişiklik | Sıra | Kimlik | Çökme (yazım ile değişiklik arası) | Yerel yazım hatası |
|---|---|---|---|---|
| İzin silme (daraltma, plan farkı, hak düşüşü) | **Önce kayıt, sonra silme** (koşucu deseni `Q358ShipmentGrantRetractionRunner.cs:136-153`) | H("revoked", izin satırı kimliği) | Satır kayıtlı ama durur; sonraki koşu aynı satırı yine siler, `WriteOnceAsync` `false` döner, ikinci kayıt yok. Silme hiç olmazsa (başka yazıcı satırı değiştirdi) bu koşunun kendi kaydı için `role_permission_revoked:not_applied` (koşucu deseni `:161-167`) | Silme yapılmaz; bu modül için hata biriktirilir; sonraki koşu aynı kimlikle tamamlar |
| İzin ekleme | **Önce ekleme, sonra kayıt** + **kayıt tamamlama geçişi** | H("granted", eklenen izin satırının kimliği) | Satır var, kayıt yok: aynı eşitlemenin sonundaki ve her sonraki koşunun tamamlama geçişi, hedef rollerdeki her `Module` + `putaway-picking-packing` satırı için `RecordOnceAsync`'i çağırır; eksik kayıt yazılır (`recordedLate = true`), var olan için `false` | Kayıt fırlar; değişiklik durur; bu modül için hata biriktirilir; tamamlama geçişi sonraki koşuda kaydı yazar |
| Rol yaratımı | **Önce yaratım, sonra kayıt** + tamamlama geçişi | H("role_created", rol kimliği) | Tamamlama geçişi her depo sistem rolü için kaydı yazar | Aynı |
| `role_provisioning_skipped` | Karar anında kayıt | H(kiracı, rol adı, özel rol kimliği, neden) | Değişiklik yok; sonraki koşu aynı kimlikle yazar | Bu modül için hata biriktirilir |

**Neden bu sıra "kesin" sözünü karşılar.** Silmede satır kayıttan önce yok olsaydı çökmeden sonra hiçbir koşu onu bulamaz ve
kayıtsız silme kalırdı; bu yüzden silme yazım-öncedir. Eklemede kimlik ancak satır yazılınca bilinir; yazım-önce bir kimlik
çökmede hiç eklenmemiş bir satırı "eklendi" diye bırakırdı. Yazım-sonra + tamamlama geçişiyle kayıtsız ekleme en geç bir sonraki
koşuda kayda geçer ve hiçbir koşu kopya yazmaz. Sonuç: **kayıtsız değişiklik kalmaz; kalırsa (ekleme / yaratım) sonraki koşu onu
kaydeder.** Eşitleme yerel yazım hatasında bu modül için hata biriktirir; olay yeniden denenir (`EntitlementSyncConsumer.cs:178-199`
talep bırakma). Sınır: çökmeden sonra hiç eşitleme koşmazsa eklemenin kaydı gecikir; DL-2 koşucusu ve sonraki hak olayı kaydı
tamamlar. Merkezi iletim yalnız `WriteOnceAsync` `true` döndüğünde yapılır ve hatası yutulup `Warning` ile günlüğe yazılır
(`PlatformAuditForwarder.cs:53-57` anahtar yok, `:112-117` başarısız durum, `:130-135` ulaşılamaz; `RoleAuditRecorder.cs:68-72`).
İlk FU31 koşusunda tamamlama geçişi, FU31'den önce genel döngüyle verilmiş Admin / Viewer depo satırları için de `recordedLate`
kaydı yazar (bir kezlik geriye dönük kayıt).

**Ölçüm.** Yazıcı envanteri: `IRoleAuditRecorder` `NonAuthorityBindings`'tedir (`ProductIdentityEntitlementReconciliationCommandContractTests.cs:311`);
`WriteOnceAsync` çağrıları envanterde sayılmaz (bugünkü iki çağıranı, `ServiceClientRegistryReconciler.cs:94`, `:170`, envanterde
yok). Yerel kesinlik envantere yeni satır eklemez; Repo Scope'taki `TryRemoveByIdAsync` / `CreateSystemRoleIfMissingAsync` /
`DeleteOneAsync` değişiklikleri aynıdır. `AddPersistence` parmak izi (`:682`) değişmez. FU29'un çağıran sabit listesi
`RecordAttemptAsync` adına bağlıdır; FU31 bu üyeyi çağırmaz, `RecordOnceAsync` adı eşleşmez: liste değişmez.

**FU29 ile ilişki (şart 4).** FU29 yedi rol / kullanıcı-rol **işleyicisi** için önce-yaz getirir (`RecordAttemptAsync`, deneme + sonuç
satırı, kapalı-başarısız) ve çağıran kümesini yedi işleyicide sabitler (FU29 AC-34, `RbacWriteAheadCallerPinTests`). Hak eşitlemesini
"sistem yolu" diye kapsam dışı tutar (FU29 paketi satır 164). Bu paket `RecordAttemptAsync`'i **çağırmaz** (çağırsa FU29'un sabit
listesi kırmızıya döner); yalnız bugünkü `RecordAsync`'i kullanır. FU29 "mevcut `RecordAsync` üyelerinin anlamı değişmez" der (FU29
paketi satır 143-144). FU29 DL-1'den sonra rol geçmişi ekranı satırları `EntityType` / `EntityId` ile süzer; bu alanları taşımayan
satırlar o geçmişte görünmez (FU29 paketi satır 207-211). Bu paketin satırları Platform merkezi günlüğünde görünür; Auth'un rol geçmişi
ekranında görünüp görünmemesi K-18'dedir. Kod sırası çakışması yok: iki paket farklı çağrılara dokunur; ortak dosya yalnız
`UserRoleAssignments/_IndexL10n.cshtml` ve `UserRoleAssignments/index.js`.

**Token.** Eşitleme rol atama sürümünü artırmaz (`EntitlementPermissionSyncService.cs` içinde `IncrementAsync` yok). Viewer'ın
elindeki token anahtarı süresi bitene ya da yenilenene kadar taşır; erişim token'ı ömrü 120 dakikadır
(`services/Diten.AuthService/src/Diten.AuthService.Api/appsettings.json:49`). Karar K-6. Koşucu `Apply`'da sürümü artırır.

**Kiracı.** Eşitleme kiracıyı yalnız çağrının `tenantId`'sinden alır; roller `GetByNameAndTenantAsync(ad, tenantId)` ile okunur;
silme `Id + TenantId` ile süzülür (`RolePermissionRepository.cs:104-106`); okuma silinmemiş satırla sınırlıdır (`:92-99`). Koşucu
kiracıyı satırın kendisinden alır. Sabit ya da varsayılan kiracı yok.

**Platform kiracısı.** `00000000-0000-0000-0000-000000000001` hem platform hesaplarının alanı hem varsayılan iş kiracısıdır
(`PlatformSystemTenant.cs:8-16`). Hakkı varsa profil orada da her kiracıdaki gibi çalışır; koşucu bu kiracının Viewer'ını da
tarar (`TenantId ≠ Guid.Empty`). SuperAdmin tam katalog yolu (`FullCatalogPermissionGrantService.cs:12-15`) anahtarı SuperAdmin'e
vermeye devam eder; SuperAdmin Viewer değildir, Q-10a onu kapsamaz.

**Mimari sabit testler (ölçüm).**

- `AddPersistence` parmak izi: `ProductIdentityEntitlementReconciliationCommandContractTests.cs:668-682` `AddPersistence` gövdesinin
  özetini sabitler (`C0687A38…9C03`). Bu paket `Persistence/DependencyInjection.cs`'e dokunmaz; profil statik sınıftır; koşucu
  barındırılan servisle Infrastructure DI'da zaten kayıtlıdır (`Infrastructure/DependencyInjection.cs:90`). Infrastructure DI için
  parmak izi testi yoktur (`grep` → 0). Test değişmeden yeşil kalır.
- Yazıcı envanteri (`:121`): `EntitlementPermissionSyncService.cs` satırları bugün `AssignAsync|2`, `RemoveByIdAsync|2`,
  `UpsertSystemRoleAsync|1` (`:413-415`). DL-1 sonrası beklenen: yeni `_rolePermissions.TryRemoveByIdAsync` ve
  `_roles.CreateSystemRoleIfMissingAsync` satırları; `RolePermissionRepository.cs|…|Collection.DeleteOneAsync|2` → 3 (`:503`).
  Kesin sayılar kod anında ölçülür; dosya DL-1 kapsamındadır, satırlar gerekçeyle güncellenir. `IRoleAuditRecorder` çağrıları
  sayılmaz: `NonAuthorityBindings` listesindedir (`:311`). DI: `IRoleAuditRecorder` Application DI'da zaten kayıtlı (scoped,
  `Application/DependencyInjection.cs:35`), eşitleme servisi de scoped (`:29`); forwarder Infrastructure DI'da (`:136`). DI dosyaları
  değişmez. İşlemsel uzlaştırma kipi (`EntitlementReconciliationOperationalRunner.cs`) servisi kurmaz, yalnız kaynak yolunu listeler
  (`:234-235`). Koşucu satırları (`:380-382`: `IncrementAsync|1`, `UpdateOneAsync|1`,
  `InsertOneAsync|1`) DL-2'de değişmez, çünkü yeni çağrı eklenmez; yalnız mevcut çağrıların süzgeç ve değerleri tanımdan okunur.
- `RuntimeSources` (`:828-845`) özeti her koşuda yeniden hesaplanır, sabitlenmez.
- Hata kodu: bu paket kullanıcıya dönen yeni hata kodu eklemez; `RoleErrorCodeContractTests` etkilenmez. Kod eklenirse o testin
  desenine uyulur (Auth sabiti → ekran `ERROR_CODE_KEYS` → `_IndexL10n` → 7 dil).

## Layout & Shell Contract

`shell: none`. Bu FU Razor görünümü, ön yüz rotası, DataTable ya da gezinme öğesi sahiplenmez ve hiçbir `.cshtml` dosyası
oluşturmaz. Yalnız Repo Scope'taki mevcut `_IndexL10n.cshtml` köprülerine giriş eklenir. O ekranlar zaten
`Layout = "_LayoutTenantShell"` kullanır ve bu değişmez. Yazılacak yeni `Layout = "..."` satırı yoktur.

## Backend File Convention

- CRUD değildir ve CQRS klasörü açmaz. `Commands/`, `Queries/`, `Handlers/CommandHandlers/`, `Handlers/QueryHandlers/`, `Validators/`
  yoktur. Profil `Application/Common/Services` altında tek, saf, statik eşlemedir (FU20 / FU22 / FU30 deseni). Kalıcılık yalnız
  mevcut `EntitlementPermissionSyncService` ve mevcut koşucu üzerinden yapılır.
- Profil biçimi `ProductAbbreviationEntitlementGrantProfile.cs:7-89` ile aynıdır: `ModuleCode`, `PermissionPrefix = "warehouse."`,
  anahtar sabitleri, `KnownKeys` (K-3), `PersonalDataReadKey`, `DedicatedRoles` (3 şablon: `RoleName`, `DisplayName`, `Description`,
  anahtar kümesi), `AppliesTo`, `ValidateDeclaredPermissionSet`, `ValidatePermissionDefinitions`, `ViewerKeys(declared)`,
  `AdminKeys(declared)`.
- Geri alma tanımı `Q358ShipmentGrantRetraction.cs:8-26` biçimindedir: tek `public static class`, `Definition` sabiti.
- Profil InventoryService'e proje başvurusu almaz. Anahtar dizeleri Auth tarafında sabittir ve MOD-0178 §14.2 ile manifestten ölçülür.
- İptal belirteci depo sınırına kadar taşınır.

## Frontend File Contract

Yeni ekran, sayfa ya da ön yüz rotası yok. Ön yüz işi 3 rolün adı ve açıklamasıdır. Bu metinler üç kiracı ekranında görünür (ölçüm):

| Ekran | Ad | Açıklama | Bugünkü köprü |
|---|---|---|---|
| Rol izinleri | `RoleAssignments/index.js:37` (sistem rolünde `RoleNames`) | gösterilmez | `RoleNames` var (`_IndexL10n.cshtml:152-158`) |
| Kullanıcı rolleri | `UserRoleAssignments/index.js:97-99` (sistem rolünde `RoleNames`) | `:147` saklı `description` | `RoleNames` var (`:32-38`); açıklama köprüsü yok |
| Roller | tablo sütunu `displayName` (`Roles/index.js:218`), hızlı görünüm `:104`, `:107` | hızlı görünüm `:111` saklı `description` | yok |

**Kullanıcıya görünen metin — 7 dil.** Rol ekranları kiracı kabuğundadır; çekirdek kural 4 gereği 7 dil (en, tr, fr, es, zh, ar,
ru) yazılır. Eşleme:

- **Kod:** `Role.Name` = `RoleName` (İngilizce PascalCase, sabit).
- **Kaynak anahtarı:** `RoleName_{RoleName}` ve `RoleDescription_{RoleName}`, `Resources/SharedResource.{lang}.resx`.
- **Köprü:** her ekranın `_IndexL10n.cshtml`'inde `RoleNames` ve (açıklama gösteren iki ekranda) `RoleDescriptions` sözlüğü. Ekran
  yalnız `isSystem` rolde sözlüğe bakar; sözlükte yoksa saklı değer gösterilir. Özel rolde kullanıcının yazdığı değer aynen kalır.
- **Roller ekranı:** köprü main'de yoksa bu paket ekler (K-8). FU27 ya da FU30 önce birleşip eklemişse bu paket yalnız giriş ekler.
- **Kural:** İngilizce dışı değer `en` ile aynı olamaz. Çeviri belirsizse teslim durur ve MOD-0018 sahibinden kurumsal metin istenir.
- **Bilinen borç (ölçüm, kapsam dışı):** 10 ayrılmış ürün rolünün adı köprüde yok; Admin / Viewer açıklamaları saklı Türkçedir ve
  her dilde Türkçe görünür (`RoleProvisioningService.cs:19-20`). Bu paket onları düzeltmez (Follow-up Items).
- Değerler Authorization Convention "Görünen adlar" ve "Açıklamalar" tablolarındadır.

## Validation Rules

| Girdi / karar | Zorunlu | Kural | Hata |
|---|---|---|---|
| Tanımlayıcı biçimi | Evet | Boş ya da yinelenen anahtar yok (`:179-184` deseni) | Profil mutasyonu yok, hata; daraltma koşmuştur |
| Boş tanımlayıcı kümesi | Evet | Katalogda depo anahtarı varken boş küme kural yoluna düşmez (`:221-228` deseni) | Aynı |
| Beyan ile etkin katalog | Evet | Eşit (`:252` deseni) | Aynı |
| `warehouse.` önekli beyan kümesi | Evet | Bilinen kümenin (K-3) alt kümesi; büyük harfli (`WAREHOUSE.…`) ya da joker (`warehouse.*`) bilinmeyen sayılır (`Ordinal`) | Aynı; eksik değil, fazla anahtarlar adlarıyla |
| Katalog tanımı | Evet | Silinmemiş; `Scope = Tenant`; `Module = putaway-picking-packing`; kaynak / eylem anahtardan | Aynı |
| Viewer tabanı (hak yok) | Evet | `warehouse.outbound-shipments.read` yok; öbür `warehouse.*.read` var | Test kırmızı |
| Viewer modül hakkıyla | Evet | Beyan edilen `read` anahtarları eksi `warehouse.outbound-shipments.read` | Test kırmızı |
| Viewer başka modülden | Evet | Hiçbir modülün eşitlemesi `ViewerAutoGrantExcludedPermissions`'taki anahtarı Viewer'a vermez | Test kırmızı |
| Admin modül hakkıyla | Evet | Beyan edilen bütün anahtarlar | Test kırmızı |
| Rol şablonu kümeleri | Evet | Authorization Convention tablosu ∩ beyan; `WarehouseOperator`'da outbound okuması yok | Test kırmızı |
| Rol adları | Evet | Aynı adlı rol `IsSystem = false` → o rol atlanır (alan ve izin yazılmaz), `role_provisioning_skipped` bir kez; öbür ayrılmış roller kurulur; Admin / Viewer planı uygulanır; eşitleme fırlatmaz; ürün profili kendi çakışmasında bugünkü gibi hata verir (kural yolunda öbür modüllerden sonra) | Test kırmızı (AC-9, AC-30) |
| Denetim satırı | Evet | Depo yolunda bu çağrının yaptığı her rol yaratımı ve izin ekleme / silme için tam bir yerel satır ve bir merkezi iletim; değişiklik yoksa satır yok | Test kırmızı (AC-28, AC-29) |
| Geri alma kipi | Evet | `Off` / `DryRun` / `Apply`; başka değer `Off` | — |
| Geri alma adayı | Evet | Viewer sistem rolü + tek anahtar + kaynak `System` (K-5 (c) ile `Module` + `putaway-picking-packing`); `Manual` asla | Test kırmızı |
| Rol adı ve açıklaması | Evet | Her `RoleName` için iki anahtar yedi dosyada boş olmayan değerle; İngilizce dışı ≠ `en`; üç ekranın köprüsünde giriş | Test kırmızı (AC-14) |

## Failure Path to Verify

- **Mükerrer / tekrar oynatma:** aynı eşitleme iki kez → rol ve hak satırları tekil; ikinci koşu sıfır ekleme, sıfır silme. Koşucu
  iki kez `Apply` → ikinci koşu sıfır değişiklik, yeni denetim satırı yok.
- **Eksik / bilinmeyen anahtar:** bilinmeyen `warehouse.outbound-shipments.export`, büyük harf, joker, boş, yinelenen → profil
  mutasyonu yok, hata; daraltma koşmuş ve Viewer'daki eski `Module` satırı silinmiştir.
- **Sürüm farkı (K-3):** beyan yalnız S1'in 9 anahtarı → hata yok; roller kesişimi alır; Viewer dışlaması yine uygulanır.
- **Katalogda farklı tanım** (`Scope = PlatformAdmin`, başka `Module`, silinmiş) → profil mutasyonu yok; daraltma koşmuştur.
- **Rol adı çakışması** (`WarehouseSupervisor` ilk, `ShippingPlanner` orta, `WarehouseOperator` son, sistem dışı) → Admin / Viewer
  planı uygulanır (Viewer'daki eski satır silinir), çakışan rol atlanır ve `role_provisioning_skipped` bir kez yazılır, öbür iki rol kurulur,
  eşitleme hata vermez. Aynı kiracıda ürün eşitlemesi çalışır. Özel rol
  `WarehouseOperator` gerçek bir olasılıktır: MOD-0178 AC-34 (satır 2204) "WP gelmeden önce test aynı yedi anahtarlı rolü kendisi
  kurar" der (K-16).
- **Hak düştü / kapandı / süresi doldu:** Admin, Viewer ve 3 roldeki `Module` + `putaway-picking-packing` satırları kalkar; çakışan
  özel rol varsa Admin / Viewer yine temizlenir, özel role dokunulmaz.
- **Hak belirsiz / ulaşılamaz:** tüketici okumayı kesin değilse ne verir ne geri alır (`EntitlementSyncConsumer.cs:100-108`); değişmez.
- **Depo hatası + başka modül:** depo profili hata verirken aynı çağrıdaki başka modül verilir ve bayat modül geri alınır; hata sonra fırlatılır.
- **Kiracılar arası:** A kiracısının eşitlemesi ve koşucunun A grubu B'nin rol / hak durumunu yaratmaz, silmez, değiştirmez.
- **Koşucu yarıda kalır:** denetim satırı yazılmış, satır değişmemiş → sonraki koşu aynı kimlikle satırı bulur, değişikliği yapar ya
  da `…_not_applied` yazar (`:161-167`).
- **Yetkisiz aktör:** bu paket uç açmaz. Elle bağlama mevcut rol-izin ucunun bugünkü izniyle korunur (`auth.roles.assign-permission`).
- **Eşzamanlılık:** iki eşitleme aynı kiracıya → satırlar tekil (benzersiz dizin + "zaten var" dalı); ad çözümünden sonra araya
  giren aynı adlı sistem dışı rol: `CreateSystemRoleIfMissingAsync` onu bulur ve `IsSystem = false` görür; depo yolu o rolü atlar,
  ona izin yazmaz (ürün yolu bugünkü gibi `:857-861`'de hata verir). Koşucu ile eşitleme aynı anda → koşullu
  güncelleme yalnız hâlâ aday satırı değiştirir.
- **Merkezi günlük erişilemez / iletim yapılandırılmamış:** kurulum tamamlanır, yerel satır durur, `Warning` günlüğü yazılır (AC-31).
- **Yerel denetim yazımı başarısız:** silme yapılmaz; ekleme ve yaratım durur ve kaydı tamamlama geçişi sonraki koşuda yazar;
  eşitleme bu modül için hata biriktirir (AC-31).
- **Elle atama + Module atama çakışması:** K-12'deki 409 davranışı testle sabitlenir.
- **Rol adı / açıklaması bir dilde yok / boş / en ile aynı / köprüde yok:** guard testi kırmızı.

## Authorization Convention

- Politika: tüketici uçlarında `[Authorize]` + her eylemde `[HasPermission(WarehousePermissions.X)]` (MOD-0178, §14.3 satır
  2126-2128). Aktör `tenant_user`. SuperAdmin atlaması yok.
- Biçim PKS-001: küçük harf, noktalı, 3 parça. Ad alanı `warehouse.*` MOD-0178'indir (MOD-0178 §14.1 satır 2060-2066, karar Q-08).
  PKS-001 §4 tablosunda `warehouse.*` satırı yok (`.antigravity/rules/permission-key-standard.md:94-104`).
- Joker yok. `ExplicitGrantOnlyPermissions`'a anahtar eklenmez: bu anahtar Admin, `WarehouseSupervisor` ve `ShippingPlanner`'a
  otomatik gider (Q-10a).

**Anahtarlar — bugün 20 (`WarehousePermissions.cs:10-53`, `:56-79`; MOD-0178 §14.2 satır 2070-2089):**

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
satır 2136-2137). `WarehouseOperator` = yedi anahtar (satır 2112-2113; §14.3 satır 2134-2135; AC-34 satır 2204).

**S3 anahtarları (K-3; kodda yok):** `warehouse.exceptions.read`, `warehouse.activity.read`, `warehouse.integration-monitor.read`
(MOD-0178 §14.2 satır 2089). Beyan edilirlerse Admin, Viewer, `WarehouseSupervisor`, `ShippingPlanner` alır; `WarehouseOperator`
almaz (§14.3 satır 2134-2138).

**Kısmi beyan örneği (K-3, yalnız S1 = 9 anahtar):** Admin 9, Viewer 2 (`putaway-tasks.read`, `location-roles.read`),
`WarehouseSupervisor` 9, `ShippingPlanner` 1 (outbound okuması), `WarehouseOperator` 2 (`putaway-tasks.read` / `.confirm`).

**Görünen adlar — 3 rol × 7 dil** (`RoleName_{RoleName}`). tr değerleri MOD-0178'in adlarından alındı ve mevcut tr biçimine
(başlık harfi: "Süper Yönetici", "Salt Okunur") çekildi; fr / es / ru mevcut biçimde cümle harfidir ("Lecture seule", "Solo
lectura", "Только чтение"). Öteki diller öneridir; sahip teyidi K-2.

| # | Kod (`RoleName`) | en | tr | fr | es | zh | ar | ru |
|---|---|---|---|---|---|---|---|---|
| 1 | `WarehouseSupervisor` | Warehouse Supervisor | Depo Sorumlusu | Responsable d'entrepôt | Supervisor de almacén | 仓库主管 | مشرف المستودع | Начальник склада |
| 2 | `ShippingPlanner` | Shipping Planner | Sevkiyat Planlayıcısı | Planificateur des expéditions | Planificador de envíos | 发运计划员 | مخطط الشحن | Планировщик отгрузок |
| 3 | `WarehouseOperator` | Warehouse Operator | Depo Operatörü | Opérateur d'entrepôt | Operario de almacén | 仓库操作员 | مشغل المستودع | Оператор склада |

**Açıklamalar — 3 rol × 7 dil** (`RoleDescription_{RoleName}`; öneri, K-2 / K-14). `en` değeri profilde saklı `Description`'dır.

| Kod | Dil | Değer |
|---|---|---|
| `WarehouseSupervisor` | en | Manages all warehouse tasks, location roles, outbound shipments and packages, including integrity resolution. |
| `WarehouseSupervisor` | tr | Bütün depo görevlerini, lokasyon rollerini, outbound sevkiyatları ve kolileri yönetir; bütünlük hatalarını uzlaştırır. |
| `WarehouseSupervisor` | fr | Gère toutes les tâches d'entrepôt, les rôles d'emplacement, les expéditions sortantes et les colis, y compris la résolution des incohérences. |
| `WarehouseSupervisor` | es | Gestiona todas las tareas de almacén, los roles de ubicación, los envíos de salida y los paquetes, incluida la resolución de incidencias de integridad. |
| `WarehouseSupervisor` | zh | 管理所有仓库任务、库位角色、出库发运和包裹，包括处理完整性错误。 |
| `WarehouseSupervisor` | ar | يدير جميع مهام المستودع وأدوار المواقع والشحنات الصادرة والطرود، بما في ذلك معالجة أخطاء السلامة. |
| `WarehouseSupervisor` | ru | Управляет всеми складскими задачами, ролями мест хранения, исходящими отгрузками и упаковками, включая устранение ошибок целостности. |
| `ShippingPlanner` | en | Plans and releases outbound shipments and reads packages; sees the ship-to address. |
| `ShippingPlanner` | tr | Outbound sevkiyatları planlar ve sevke hazırlar, kolileri okur; alıcı adresini görür. |
| `ShippingPlanner` | fr | Planifie et libère les expéditions sortantes et consulte les colis ; voit l'adresse du destinataire. |
| `ShippingPlanner` | es | Planifica y libera los envíos de salida y consulta los paquetes; ve la dirección del destinatario. |
| `ShippingPlanner` | zh | 计划并放行出库发运，查看包裹；可见收货地址。 |
| `ShippingPlanner` | ar | يخطط الشحنات الصادرة ويجهزها للشحن ويطّلع على الطرود؛ يرى عنوان المستلم. |
| `ShippingPlanner` | ru | Планирует и выпускает исходящие отгрузки, просматривает упаковки; видит адрес получателя. |
| `WarehouseOperator` | en | Confirms putaway and pick tasks and packs; does not see the ship-to address. |
| `WarehouseOperator` | tr | Yerleştirme ve toplama görevlerini onaylar, koli hazırlar; alıcı adresini görmez. |
| `WarehouseOperator` | fr | Confirme les tâches de rangement et de prélèvement et prépare les colis ; ne voit pas l'adresse du destinataire. |
| `WarehouseOperator` | es | Confirma las tareas de ubicación y de preparación y prepara paquetes; no ve la dirección del destinatario. |
| `WarehouseOperator` | zh | 确认上架和拣货任务并打包；不可见收货地址。 |
| `WarehouseOperator` | ar | يؤكد مهام التخزين والالتقاط ويجهز الطرود؛ لا يرى عنوان المستلم. |
| `WarehouseOperator` | ru | Подтверждает задачи размещения и отбора и упаковывает; не видит адрес получателя. |

## Gateway / API Routing Decision

Karar: Gateway değişikliği **gereksiz**. Bu paket uç ya da yöntem eklemez. Rol adı / açıklaması işi mevcut `GET /api/roles`
yanıtındaki `name` kodunu kullanır. MOD-0178'in `/api/warehouse` rotaları MOD-0178'in `integration-agent` görevidir (MOD-0178 §7
satır 601). `ocelot.json`'a bu paket yazmaz. Portlar AGENTS.md §3'tendir: Auth 5056, Inventory 5067, Gateway 5000.

## Acceptance Criteria

AC durumu kabul kaydında (`scripts/acceptance_record.py`) izlenir; bu paketteki her madde yalnız "tanımlı"dır. Her maddenin sabotajı **üretim kodunda** yapılır ve teslim kaydında "boz, kırmızı, geri koy, yeşil" biçiminde gösterilir (kural 10). Testler üretim kodunu çağırır: `DefaultRolePermissionTemplate`, `EntitlementPermissionSyncService`, yeni profil, `BaselineGrantRetraction`, `Q358ShipmentGrantRetractionRunner`. Test kataloğu profilin üretim anahtar listesinden kurulur.

- [ ] AC-1 (zorunlu) — `DefaultRolePermissionTemplate.SelectFor("Viewer", katalog)` 20 depo anahtarlı katalogla `warehouse.outbound-shipments.read`'i **içermez** ve öbür dört `warehouse.*.read` anahtarını içerir; `EntitlementOnlyViewerPermissions` tam liste testi (`DefaultRolePermissionTemplateTests.cs:186-337`) bu anahtarı içerir ve öğe sayısı kod anındaki main tabanının bir fazlasıdır (2026-11-11'de 42 → 43); `SelectFor` `ViewerAutoGrantExcludedPermissions`'ı okumaz. Sabotaj (de): anahtar `EntitlementOnlyViewerPermissions`'tan çıkarılınca Viewer testi kırmızıya döner.
- [ ] AC-2 (zorunlu) — `putaway-picking-packing` etkin hakkıyla eşitleme sonrası rol başına küme Authorization Convention tablosuna birebir eşittir: Admin 20, Viewer 4, `WarehouseSupervisor` 20, `ShippingPlanner` 6, `WarehouseOperator` 7; üç giriş yolunda aynı (`GrantModuleAsync`, `GrantModuleWithKeysAsync`, `SyncTenantModulesWithKeysAsync`); manifest kodu `PUTAWAY-PICKING-PACKING` ve boşluklu verilse de aynı; otomatik `UserRole` satırı sıfır. Sabotaj (df): profil dalı kaldırılınca modül genel Admin + Viewer döngüsüne düşer, ayrılmış roller oluşmaz ve test kırmızıya döner.
- [ ] AC-3 (zorunlu) — `WarehouseOperator` tam yedi anahtarı alır ve `warehouse.outbound-shipments.read`'i almaz; `warehouse.*.resolve` yalnız Admin ve `WarehouseSupervisor`'da. Sabotaj (dx): `WarehouseOperator` kümesine `warehouse.outbound-shipments.read` eklenince test kırmızıya döner.
- [ ] AC-4 (zorunlu) — Elle atama korunur: `warehouse.outbound-shipments.read` Viewer'a ve bir özel role `GrantSource = Manual`, `SourceModuleCode = null` ile bağlıyken eşitleme iki kez koşar; iki satır da aynı kimlikle, aynı kaynakla durur. Sabotaj: plan döngüsündeki silme süzgeci (`:735-741`) yalnız `!desiredIds.Contains(grant.PermissionId)` yapılınca Viewer'daki `Manual` satırı silinir ve test kırmızıya döner. (Yalnız `GrantSource == Module` koşulunu kaldırmak yetmez: `Manual` satırın `SourceModuleCode`'u `null`'dır ve öbür koşul onu korur; bu ölçüm teslim kaydına yazılır.)
- [ ] AC-5 (zorunlu) — Eşitleme eski `Module` satırını geri alır: Viewer'da `Module` + `putaway-picking-packing` kaynaklı `warehouse.outbound-shipments.read` bulunan fikstürde eşitleme koşar → o satır kalkar; özel roldeki `Manual` satır, Viewer'daki öbür dört depo `read` satırı ve başka modül satırları kalır. Viewer'daki `System` kaynaklı aynı anahtar eşitlemeyle kalkmaz; onu DL-2 kaldırır (AC-18). Sabotaj: profilin Viewer kümesinden dışlama kaldırılınca satır kalır ve test kırmızıya döner.
- [ ] AC-6 (zorunlu) — Hak düştü / kapandı / süresi doldu: `RevokeModuleAsync` ve `SyncTenantModulesWithKeysAsync` (listede depo yok) Admin, Viewer ve 3 roldeki `Module` + `putaway-picking-packing` satırlarını kaldırır; `Manual`, `System` ve başka modül satırları kalır; hak yeniden açılınca tablo aynen geri gelir. Sabotaj: 3 depo rolü `ReconciliationRoleNames`'ten ve `RevokeModuleAsync` depo dalından çıkarılınca rollerde satır kalır ve test kırmızıya döner.
- [ ] AC-7 (zorunlu) — Tanımlayıcı reddi; her test kendi guard'ıyla eşlenir ve her reddedilen durumda ayrılmış rollere ve Admin'e sıfır yazma olur: (i) yinelenen ve boş anahtar → `:179-184` deseninin depo uzantısı (sabotaj: depo kodu bu denetimden çıkarılınca test kırmızı); (ii) depo kataloğu varken boş küme → `:221-228` (`catalogContainsSpecialProfile` depo anahtarını tanır; sabotaj: depo öneki bu tanımadan çıkarılınca boş küme kural yoluna düşer ve test kırmızı); (iii) beyan ≠ etkin modül kataloğu → `:252` eşitliği (sabotaj: depo kodu eşitlik bloğundan çıkarılınca test kırmızı); (iv) bilinmeyen anahtar (`warehouse.outbound-shipments.export`), büyük harfli anahtar ve joker (`warehouse.*`) → profilin K-3 küme kuralı (sabotaj: `ValidateDeclaredPermissionSet` bilinmeyeni kabul edince üç test kırmızı). Her ret fikstüründe Viewer'da `Module` + `putaway-picking-packing` kaynaklı `warehouse.outbound-shipments.read` satırı vardır ve test ret sonrasında bu satırın **silindiğini** de iddia eder (güvenli daraltma adımı doğrulamadan önce koşar; son bakış R2-3); AC-15'in sabotajı bu iddiayı her fikstürde kırmızıya döndürür.
- [ ] AC-8 (zorunlu) — Katalog tanımı denetimi: beyan anahtarlarından biri katalogda `Scope = PlatformAdmin`, başka `Module` ya da silinmiş ise profil mutasyonu yoktur. Fikstürde Viewer'ın eski `Module` + `putaway-picking-packing` outbound satırı vardır ve ret sonrasında silinmiş olmalıdır (R2-3). Sabotaj: `ValidatePermissionDefinitions` kaldırılınca `Scope = PlatformAdmin` anahtarla yazılan hak testi kırmızıya döner; AC-15'in sabotajı silinme iddiasını kırmızıya döndürür.
- [ ] AC-9 (zorunlu) — Ad çözümü modüle sınırlıdır ve ayrım `IsSystem`'dir: kiracıda `WarehouseSupervisor` (ilk), `ShippingPlanner` (orta) ya da `WarehouseOperator` (son) adlı sistem dışı rol varken (parametreli) depo eşitlemesi fırlatmaz; çakışan rolün `Id`, `Name`, `DisplayName`, `Description`, `IsSystem = false` ve izin satırlarının kümesi (kimlik, kaynak, anahtar) önce / sonra birebir aynıdır; öbür iki rol kurulur ve Authorization Convention kümesini alır; aynı kiracıda `product-item-sku-master` eşitlemesi bundan etkilenmez ve tersine `ProductAbbreviationRequester` adlı sistem dışı rol depo eşitlemesini durdurmaz; ürün profilinde aynı adlı sistem dışı rol bugünkü gibi ürün profilinin eşitlemesini hatayla bitirir (kural yolunda öbür modüller tamamlandıktan sonra; AC-23). Sabotaj: (i) şablon listesi modüle sınırlanmayınca (bugünkü `:804-822` birleşimi) ürün testi kırmızıya döner; (ii) depo yolunda `IsSystem` ayrımı kaldırılınca (sistem dışı rol benimsenir) özel role depo izinleri yazılır ve "özel rol aynen" iddiası kırmızıya döner; (iii) ürün yolunun fırlatan ön denetimi depo yoluna da uygulanınca (atlama yerine `:828-832` davranışı) eşitleme fırlatır, öbür iki rol kurulmaz ve test kırmızıya döner.
- [ ] AC-10 (zorunlu) — Kiracı yalıtımı (gerçek Mongo, AC-12 fikstürü): A kiracısının eşitlemesi B kiracısında aynı adlı rollerin ve satırların hiçbirini yaratmaz, silmez, değiştirmez; A'nın bütün yeni `Module` satırlarının `TenantId`'si A'dır; B'deki Viewer'ın eski `Module` satırı A'nın eşitlemesinden sonra durur. Sabotaj (üretim kodu): depo planındaki `RolePermission.ModuleGrant(…, tenantId, …)` çağrısında kiracı `PlatformSystemTenant.Id` yapılınca satırlar yanlış kiracıyla yazılır ve gerçek Mongo testi kırmızıya döner.
- [ ] AC-11 (zorunlu) — Modül kodu: profilin `ModuleCode` sabiti `putaway-picking-packing`'dir, `AdminModules`'te değildir; hak olmayan kiracının Admin'i varsayılan şablonla hiçbir `warehouse.*` anahtarı almaz; ürün modülü kodu depo profilini tetiklemez. Sabotaj: modül kodu `AdminModules`'e eklenince Admin taban testi kırmızıya döner.
- [ ] AC-12 (zorunlu) — Gerçek Mongo testi (`diten_auth_fu31_itest`; ayrı sahipli loopback Mongo, uygulama portu 27017 yasak, FU20 deseni): AC-2 sayıları, tekrar oynatma, AC-5 eski satırın kalkması, AC-4 `Manual` koruma, AC-6 geri al / geri yükle, AC-10 yalıtım, AC-21 çakışmada daraltma, sıfır otomatik `userRoles`; sahte ya da bellek içi depo bu maddeyi kapatmaz, test atlanmaz. Sabotaj: profilin Viewer kümesi genel `read` kümesi yapılınca gerçek Mongo'da Viewer satırı kalır ve test kırmızıya döner.
- [ ] AC-13 (zorunlu) — Gerileme: FU20 ABB (`1/1/3/5/3/2`), FU22 ve BL-592 ürün profillerinin rol matrisleri, genel modüllerin Admin-tam / Viewer-okuma davranışı ve iki mimari sabit test (`ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection`, yalnız `:414` ölçülen değişiklikle; `Bootstrap_WhenOperationalPathExists_LeavesNormalPersistenceRegistrationUnchangedAndAvoidsNormalHost` değişmeden) yeşil; gerçek sayılar teslim kaydında. Sabotaj: `ReconcileSpecialProfilesAsync`'teki genel küme süzgecinden ABB koşulu (`:611`) kaldırılınca (bu paketin değiştirdiği yöntem) Admin 8 ABB anahtarı alır ve FU20 matris testi kırmızıya döner.
- [ ] AC-14 (zorunlu) — Rol adı ve açıklaması, 7 dil: `WarehouseRoleNameL10nGuardTests` beklenen rol kümesini profilin kaynak dosyasından okur (elle yazılmış liste yok) ve her `RoleName` için şunları denetler: (i) `RoleName_{RoleName}` ve `RoleDescription_{RoleName}` yedi `SharedResource.{lang}.resx` dosyasında boş olmayan değerle vardır; (ii) İngilizce dışı altı dilde değer `en`'den farklıdır; (iii) Rol izinleri, Kullanıcı rolleri **ve Roller** ekranlarının `RoleNames` köprüsünde, açıklama gösteren iki ekranın (Kullanıcı rolleri, Roller) `RoleDescriptions` köprüsünde giriş vardır ve Roller ekranı sistem rolünün adını ve açıklamasını köprüden çizer; (iv) değerler K-2 / K-14 teyidinden sonra paketteki "Görünen adlar" ve "Açıklamalar" tablolarıyla eşittir (teyit bir değeri değiştirirse tablo ve yedi dosya birlikte düzeltilir). Sabotaj: bir satır `SharedResource.ar.resx`'ten silinince, bir değer `en` ile aynı yapılınca, Roller köprüsünden giriş kaldırılınca ya da profile kaynaksız yeni bir rol eklenince test kırmızıya döner.
- [ ] AC-15 (zorunlu) — Elle atama 409 davranışı belgelenir: Viewer'da `Module` satırı dururken `AssignPermissionCommand` 409 `PermissionAlreadyGranted` döner ve `Manual` satırı yazılmaz; eşitleme `Module` satırını sildikten sonra aynı komut başarılı olur ve satır `Manual` olarak durur (K-12). Sabotaj: güvenli daraltma adımı (eşitlemenin ilk adımı, Runtime Constraints "Depo eşitlemesinin sırası" adım 2) kaldırılınca bu testin ikinci adımı ret yolunda yine 409 döner; aynı sabotaj AC-7'nin dört ret fikstüründe, AC-8'de ve AC-21'de "Viewer satırı silindi" iddiasını kırmızıya döndürür (son bakış R2-3). Testin ilk eşitlemesi bir ret fikstürüyle (bilinmeyen anahtar) koşar, böylece silmeyi yalnız daraltma adımı yapabilir.
- [ ] AC-16 (zorunlu) — Kod kapısı: kod bu paket `approved` ya da `ready-for-dev` olduktan ve CT-APR-01 onay satırı main'e girdikten sonra yazılır; teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj: paketin bir boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez; bu ret çıktısı da kayda yazılır.
- [ ] AC-17 (zorunlu) — Kapsam sınırı: her dilimin dosya listesi o dilimin Repo Scope listesinin alt kümesidir (`git diff --name-only <taban>..HEAD` teslim kaydında); `services/Diten.InventoryService/**`, `services/Diten.Platform/**`, `gateway/**`, `Persistence/DependencyInjection.cs`, `Infrastructure/DependencyInjection.cs`, `DataSeeder.cs`, `FullCatalogPermissionGrantService.cs`, `appsettings*` ve token üretimi değişmez. Sabotaj: listede olmayan bir dosya eklenmiş dalda karşılaştırma farkı gösterir ve teslim kabul edilmez.
- [ ] AC-18 (zorunlu) — Viewer geri alma koşucusu (DL-2, gerçek Mongo): Viewer'da `System` kaynaklı (ve alanı olmayan eski belge) `warehouse.outbound-shipments.read` satırı olan iki kiracı, A'da ayrıca Viewer'da `Manual` başka satır, Admin'de `System` aynı anahtar: (i) `Off` → hiçbir okuma ve yazma yok; (ii) `DryRun` → plan iki satırı `SoftDelete` diye döner, sıfır yazma, sıfır denetim satırı; (iii) `Apply` → iki satır `IsDeleted = true`, `DeletedAt` dolu; her biri için değişiklikten önce `role_permission_revoked` denetim satırı (deterministik kimlik, `roleName = Viewer`, karar dosyası ve kaynak alanları; `before.grantSource = System`, eski belgede de `System`); iki kiracının rol atama sürümü artar; Admin satırı, `Manual` satır ve öbür anahtarlar değişmez; hak durumu hiç okunmaz; (iv) ikinci `Apply` → sıfır değişiklik, yeni denetim satırı yok. Sabotaj: tanımın rol adı `Admin` bırakılınca (genelleşme yapılmamış gibi) Viewer satırları kalır, Admin satırı silinir ve test kırmızıya döner.
- [ ] AC-19 (zorunlu) — Q358 ve G7 değişmez: `Q358ShipmentGrantRetractionTests` ve `G7SandopCapacityGrantRetractionTests` (plan + gerçek Mongo) yeşil; iki tanımın hedef rolü `Admin`, ilkesi `EntitlementAware`, kaynağı yalnız `System`; barındırılan servisin `Definitions` listesi üç tanımdır. Sabotaj: `Plan` ilke ayrımını yok sayıp her tanıma `AlwaysRevoke` uygulayınca Q358'in "hak var → ConvertToModule" testi kırmızıya döner.
- [ ] AC-20 (zorunlu) — Olay gelmeyen kiracı ve aday koşulu (K-5 (c); üçüncü tur F-1): benzersiz dizin `(RoleId, PermissionId, TenantId)` kısmi olmadığı için (`MongoDbIndexConfigurations.cs:166`, `RolePermissionRepository.cs:51-53`) üç kaynak üç ayrı kiracıdadır. Gerçek Mongo: T1 Viewer'da yalnız `Module` + `putaway-picking-packing` (hiç `System` satırı yok), T2 Viewer'da `Module` + `other-module`, T3 Viewer'da `Manual` aynı anahtar. `Apply` → T1 satırı soft delete ve bir `role_permission_revoked` (`before.grantSource = Module`, `before.sourceModuleCode = putaway-picking-packing`; T1 `:111`'de atlanmaz, R2-2); T2 ve T3 satırları değişmez ve onlar için hiçbir denetim satırı (ne `role_permission_revoked` ne `…_not_applied`) yoktur. Saf birim testi: üç kaynaklı üç `Grant` (aynı rol, aynı anahtar, bellekte) için `BaselineGrantRetraction.Plan` yalnız `putaway-picking-packing` kaynaklıyı döner; `IsCandidate` aynı sonucu verir ve koşucunun `:111` koşulu bu yöntemi çağırır. Sabotaj: `IsCandidate`'teki kaynak modül koşulu kaldırılınca T2 planlanır, koşullu güncelleme onu değiştirmese de T2 için `role_permission_revoked` + `…_not_applied` çifti yazılır ve "denetim satırı yok" iddiası ile birim testi kırmızıya döner.
- [ ] AC-21 (zorunlu) — Çakışmada güvenli daraltma ve atlama: kiracıda `WarehouseOperator` adlı sistem dışı rol (MOD-0178 AC-34 test rolüyle aynı yedi anahtar, `Manual`) ve Viewer'da `Module` + `putaway-picking-packing` kaynaklı anahtar satırı varken eşitleme koşar → Viewer satırı silinir, Admin / Viewer planı uygulanır, `WarehouseSupervisor` ve `ShippingPlanner` kurulur ve izinlerini alır, özel rolün yedi `Manual` satırı aynen kalır, `role_provisioning_skipped` bir kez yazılır, eşitleme fırlatmaz. Sabotaj: daraltma ve Admin / Viewer planı ayrılmış rol çözümünün arkasına taşınıp çözüm hatası yeniden fırlatılınca (bugünkü sıra `:639-645` → `:648`) Viewer satırı kalır ve test kırmızıya döner.
- [ ] AC-22 (zorunlu) — Çakışmada hak düşüşü: aynı fikstürde hak düşer → `RevokeModuleAsync` fırlatmaz; Admin, Viewer, `WarehouseSupervisor` ve `ShippingPlanner`'daki `Module` + `putaway-picking-packing` satırları kalkar; özel `WarehouseOperator` rolüne dokunulmaz ve geri almada "atlandı" satırı yazılmaz. Sabotaj: depo kodunda ayrılmış rolleri bugünkü fırlatan ön denetimle (`:828-832`) Admin / Viewer'dan önce toplamak geri getirilince `RevokeModuleAsync` fırlatır, satırlar kalır ve test kırmızıya döner.
- [ ] AC-23 (zorunlu) — Depo hatası öbür modülleri durdurmaz (F-3), iki yolda: (i) `SyncTenantModulesAsync(["putaway-picking-packing", "goldenslim"])` ve (ii) `SyncTenantModulesWithKeysAsync` aynı iki modülle, depo profili tanım hatası verirken çağrılır → `goldenslim` Admin / Viewer'a verilir, listede olmayan bayat bir modülün `Module` satırları geri alınır, sonra çağrı hata fırlatır (depo hatası adıyla). Ürün kodu için aynı test (i) yolunda da geçer. Sabotaj: (i) yolunda depo hatası anında yeniden fırlatılınca (bugünkü `:457-460` davranışı) `goldenslim` verilmez, bayat modül kalır ve test kırmızıya döner.
- [ ] AC-24 (zorunlu) — Kişisel veri anahtarı başka modülden Viewer'a gitmez (F-5 (i)): test kataloğunda `warehouse.outbound-shipments.read`'i bildiren ikinci bir modül kodu (ör. `other-module`) genel döngüyle eşitlenir → Admin anahtarı alır, Viewer almaz; `ViewerAutoGrantExcludedPermissions` tam olarak bu tek anahtardır. Sabotaj: `SelectForRole` Viewer dalından dışlama kaldırılınca Viewer anahtarı alır ve test kırmızıya döner.
- [ ] AC-25 (zorunlu) — Sürüm farkı (K-3): beyan yalnız S1'in 9 anahtarıysa (ör. eski InventoryService) eşitleme hata vermez ve roller kesişimi alır (Authorization Convention "Kısmi beyan örneği": Admin 9, Viewer 2, `WarehouseSupervisor` 9, `ShippingPlanner` 1, `WarehouseOperator` 2); Viewer outbound okumasını almaz. Sabotaj: küme kuralına "20 çekirdek anahtarın hepsi var" şartı eklenince eşitleme fırlatır ve test kırmızıya döner.
- [ ] AC-26 (zorunlu) — K-1 şart 1, roller yalnız hakkı olan kiracıda: katalogda 20 depo anahtarı varken (i) `SyncTenantModulesWithKeysAsync` hak listesinde depo olmayan B kiracısı için koşar; (ii) `EntitlementSyncConsumer` depo `Grant` olayını, kesin okuması depoyu listelemeyen B kiracısı için işler (`EntitlementSyncConsumer.cs:157-162`); (iii) B'de daraltma adımı ve `RevokeModuleAsync` koşar; (iv) DL-2 koşucusu `Apply` ile koşar → B'de üç depo rolünden hiçbiri oluşmaz (rol sayısı önce / sonra eşit, gerçek Mongo'da da); aynı testte depo hakkı olan A'da üç rol oluşur. Sabotaj (üretim kodu, iki ayrı koşu): (a) tüketicinin `grantedModule is null` dalı kesin okumadaki listeyi yok sayıp katalogdan `GrantModuleAsync` yapınca B'de roller oluşur ve test kırmızıya döner; (b) `RevokeModuleAsync`'in depo dalında `createMissing: true` verilince B'de roller oluşur ve test kırmızıya döner.
- [ ] AC-27 (zorunlu) — K-1 şart 3, kullanıcı ataması yok: (i) `ProductIdentityEntitlementReconciliationCommandContractTests` içinde yeni bir test, yazıcı envanterinde `EntitlementPermissionSyncService.cs` ve `PutawayPickingPackingEntitlementGrantProfile.cs` için `UserRole` ya da `IUserRoleRepository` alıcılı hiçbir satır olmadığını iddia eder (kullanıcı-rol yazıcılarının çağrı sayısı bu dosyalarda 0); (ii) eşitleme servisinin kurucusu `IUserRoleRepository` almaz (yansımayla); (iii) gerçek Mongo testinde (AC-12) depo eşitlemesi, geri alma ve tekrar koşudan sonra `userRoles` koleksiyonunun belge sayısı değişmez. Sabotaj: eşitleme servisine `IUserRoleRepository` eklenip bir `AssignAsync` çağrısı konunca (i), (ii) ve `ClosedWriterInventory_WhenAuthorityMutationCallChanges_RequiresPackCorrection` kırmızıya döner.
- [ ] AC-28 (zorunlu) — K-1 şart 4 (kayıt 03 (a) ve (b)): depo eşitlemesi ilk kez koşunca **(a)** yerel `authAuditLogs`'ta (i) üç rol için birer `role_created`; (ii) Admin, Viewer ve üç role eklenen her izin için birer `role_permission_granted` (20 + 4 + 20 + 6 + 7 = 57); (iii) daraltmayla ya da plan farkıyla silinen her izin için birer `role_permission_revoked`; (iv) atlanan her sistem dışı rol için bir `role_provisioning_skipped` satırı vardır (tenant, rol kimliği, `permissionKey` ya da `reason`, `roleName`, `grantSource = Module`, `sourceModuleCode`, `trigger = entitlement-sync`; kimlikler Runtime Constraints "Yerel kesinlik" tablosundaki türetmeyle eşit); **(b)** her yeni yerel satır için sahte forwarder tam bir kez çağrılır (`EntityType = Role`, işlem `RoleAuditEvents.cs:37-44`'e göre; `role_provisioning_skipped` → `Execute`); değişiklik olmayan rol ya da izin için satır ve iletim yoktur. Gerçek Mongo testi yerel satır sayısını ve kimliklerini ölçer. Sabotaj: (1) depo planında ekleme sonrasındaki `RecordOnceAsync` çağrısı **ve** tamamlama geçişi kaldırılınca (ii) kırmızıya döner; (2) `role_created` kimliği rol kimliği yerine her çağrıda yeni bir `Guid` yapılınca **eşzamanlı ilk koşuda** (AC-29 (ii) fikstürü) iki `role_created` yazılır ve test kırmızıya döner (üçüncü tur F-3); (3) `role_provisioning_skipped` çağrısı kaldırılınca (iv) ve AC-30 kırmızıya döner; (4) iletim `WriteOnceAsync` dönüşüne bakmadan yapılınca tekrar koşuda forwarder ikinci kez çağrılır ve (b) kırmızıya döner.
- [ ] AC-29 (zorunlu) — K-1 şart 5, kopya yok (gerçek Mongo, `diten_auth_fu31_itest`): (i) aynı eşitleme ikinci kez koşar → `roles`, `rolePermissions` ve `authAuditLogs` belge sayıları değişmez (`role_provisioning_skipped` dahil); (ii) iki eşitleme aynı kiracıya bir bariyerle aynı anda girer; bariyer depo yolunun en başında, katalog okumasından sonra ve **daraltma adımından ve ayrılmış rol çözümünden önce**dir (iki servis örneği, test kancası; üçüncü tur F-3); fikstürde Viewer'da `Module` + `putaway-picking-packing` outbound satırı ve sistem dışı bir `ShippingPlanner` vardır → iki koşu `CreateSystemRoleIfMissingAsync` ve `TryRemoveByIdAsync` için yarışır: her rol adından bir etkin rol (`uq_roles_tenant_name_active`), her (rol, izin, kiracı) için bir satır (`(RoleId, PermissionId, TenantId)` benzersiz dizini), iki yaratılan rol için tam iki `role_created`, Viewer satırı için tam bir `role_permission_revoked`, tam bir `role_provisioning_skipped`, her gerçek eklemeye tam bir `role_permission_granted`; kaybeden koşu `DuplicateRolePermissionException`'ı "zaten var" sayar ve hata vermeden biter; (iii) test, iki dizinin üretim dizin kurulumundan (`MongoDbIndexConfigurations.cs:135-142`, `:166`) geldiğini, dizinler silinmiş bir veritabanında aynı koşunun kopya ürettiğini göstererek kanıtlar. Sabotaj (üretim kodu): `role_permission_granted` kimliği izin satırının kimliği yerine her çağrıda yeni bir `Guid` yapılınca bariyerli koşuda ve tamamlama geçişinde ikinci satır yazılır; `role_permission_revoked` kimliği aynı biçimde rastgele yapılınca iki koşu iki satır yazar; `role_provisioning_skipped` deterministik kimlik yerine `RecordAsync` ile yazılınca (i)'de ikinci satır oluşur; `DuplicateRolePermissionException` yakalaması kaldırılınca kaybeden koşu hata verir. Her biri testi kırmızıya döndürür.
- [ ] AC-30 (zorunlu) — MOD-0178 r27 AC-76 (f) "aynı adlı rol" fikstürü (gerçek Mongo ve birim): `PUTAWAY-PICKING-PACKING` hakkı olan kiracıda sistem dışı `ShippingPlanner` (kendi adı, açıklaması, iki `Manual` anahtarı; `warehouse.outbound-shipments.read` yok) ve aynı eşitleme çağrısında ikinci bir modül (`goldenslim`) vardır → (i) eşitleme fırlatmaz ve hata biriktirme listesi boştur; (ii) özel `ShippingPlanner`'ın adı, görünen adı, açıklaması, `IsSystem = false` ve anahtar kümesi önce / sonra aynıdır, ona `warehouse.outbound-shipments.read` dahil hiçbir anahtar eklenmez; (iii) `WarehouseSupervisor` (20) ve `WarehouseOperator` (7) kurulur ve anahtarlarını alır; Admin 20, Viewer 4; (iv) yerel `authAuditLogs`'ta o rol için tam bir `role_provisioning_skipped` satırı (`reason = name_conflict_non_system`, kişisel veri yok) ve sahte forwarder'a tam bir iletim; (v) `goldenslim` Admin / Viewer'a verilir. Sabotaj: (ep) karşılığı — atlanan role depo anahtarları eklenince (ii) kırmızıya döner (rol değişti, anahtar eklendi, satır "atlandı" değil); `IsSystem` ayrımı kaldırılınca (sistem dışı rol benimsenir) (ii) kırmızıya döner; `role_provisioning_skipped` çağrısı kaldırılınca (iv) kırmızıya döner; fırlatan ön denetim (`:828-832`) depo yoluna geri getirilince (i), (iii) ve (v) kırmızıya döner.
- [ ] AC-31 (zorunlu) — K-1 şart 4 (kayıt 03 (c)) hata yolu: "Yerel kesinlik" ve en iyi çaba iletim üç vakada ölçülür; her vakada `ILogger` kaydı test yakalayıcısıyla iddia edilir. **Vaka 1, merkezi günlük erişilemez:** gerçek `PlatformAuditForwarder` sahte HTTP işleyicisiyle 503 döner (ayrı koşuda istisna fırlatır) → depo kurulumu tamamlanır (AC-2 kümeleri), bütün yerel satırlar (AC-28 (a)) durur, forwarder `Warning` yazar (`PlatformAuditForwarder.cs:112-117`, `:130-135`), eşitleme fırlatmaz. **Vaka 2, iletim yapılandırılmamış:** `InternalApiKey` boş → aynı sonuç, `Warning` "Audit forwarding skipped" (`:53-57`). **Vaka 3, yerel yazım başarısız:** `IAuthAuditService.WriteOnceAsync` ilk silme kaydında hata verir → o izin satırı **silinmez**, eşitleme bu modül için hata biriktirir ve hatayı döner; ekleme kaydında hata verir → satır eklenir, eşitleme hata biriktirir; depo sağlam olunca sonraki koşu silmeyi aynı kimlikle tamamlar ve eksik ekleme kaydını tamamlama geçişiyle `recordedLate = true` yazar; sonuçta kayıtsız değişiklik yoktur. Ayrıca çökme kancası: ekleme ile kaydı arasında, silme kaydı ile silme arasında koşu kesilir → sonraki koşu tek kayıtla tamamlar. Sabotaj: (1) `RoleAuditRecorder.RecordOnceAsync`'te iletim hatasını yutmak yerine fırlatınca vaka 1'de kurulum tamamlanmaz ve test kırmızıya döner; (2) iletim hatasının `Warning` günlüğü kaldırılınca günlük iddiası kırmızıya döner; (3) `RecordOnceAsync`'te yerel yazım hatası yutulunca vaka 3'te silme kayıtsız yapılır ve test kırmızıya döner; (4) silme sırası "önce silme, sonra kayıt" yapılınca çökme kancasında kayıtsız silme kalır ve test kırmızıya döner; (5) tamamlama geçişi kaldırılınca ekleme çökme kancasında kayıt hiç yazılmaz ve test kırmızıya döner.
- [ ] AC-32 (zorunlu) — Platform sahibinin dört şartı (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`, karar 11): **(1) yalnız ekleme:** `WarehouseRoleNameL10nGuardTests` `AuditLogIndex.en.resx` ve `AuditLogIndex.tr.resx`'i okur, `AuditLog.Event.role_provisioning_skipped` öğesini çıkarır ve kalan bütün `data` öğelerinin (ad + değer) kümesinin özetini kod anında main tabanından ölçülüp teste yazılan özetle karşılaştırır (K-20 teyidiyle `_IndexL10n.cshtml` için de aynı: eklenen tek satır çıkarılınca metin tabana eşit); teslim kaydı ayrıca `git diff --unified=0 <taban> -- <üç dosya>` çıktısını taşır ve çıktıda `-` satırı yoktur. Sabotaj: mevcut bir etiket değeri (ör. `AuditLog.Event.role_created`) değiştirilince özet tutmaz ve test kırmızıya döner. **(2) kaynak dosyasında, sabit metin yok:** aynı test en ve tr etiket değerlerini resx'ten okur ve `frontend/Diten.Web/wwwroot/assets/js/Platform/AuditLog/*.js` ile `frontend/Diten.Web/Views/Platform/AuditLog/*.cshtml` içinde bu değerlerin dize olarak geçmediğini, `_IndexL10n.cshtml` satırının `Localizer["AuditLog.Event.role_provisioning_skipped"]` biçiminde olduğunu iddia eder (`UserAuditEventLabelGuardTests.cs:52-59` deseni). Sabotaj: etiket `index.js`'e sabit metin olarak yazılınca test kırmızıya döner. **(3) adlandırma düzeni:** `RoleAuditEventNamingTests` her `RoleAuditEvents` sabitinin `^role_[a-z]+(_[a-z]+)*$` desenine uyduğunu ve sözlükte (`Operations`) bulunduğunu iddia eder; `UserAuditEventLabelGuardTests`'in yük deseni (`[a-z_]+`) aynı düzeni ister. Sabotaj: olay adı `RoleProvisioningSkipped` yapılınca adlandırma testi ve `UserAuditEventLabelGuardTests` kırmızıya döner. **(4) Platform'un dil ve denetim testleri yeşil, sonuç kabul raporunda:** teslim kaydı şu takımların koşu sonucunu (geçen / kalan / atlanan sayısı, komut, commit) taşır: (i) `Diten.AuthService.Application.Tests.Users.UserAuditEventLabelGuardTests` (dört test; Platform ekranı en / tr etiket guard'ı); (ii) `Diten.Platform.Application.Tests` içinde `Diten.Platform.Application.Tests.Audit` ad alanı (`dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests --filter "FullyQualifiedName~Diten.Platform.Application.Tests.Audit"`; merkezi ekleme ucu ve aktör / sonuç doğrulaması dahil, ör. `CentralAuditAppendMongoTests`, `AuditAppendActorHttpTests`); (iii) `frontend/Diten.Web.Tests` içinde `WarehouseRoleNameL10nGuardTests` ve `Diten.Web` derlemesi. Hiçbiri kırmızı ya da atlanmış olamaz. Sabotaj: etiket satırı tr dosyasından çıkarılınca (i) kırmızıya döner ve teslim kaydı kabul edilmez.

## Test Expectations

**MOD-0178 AC-76 eşlemesi (izlenebilirlik; Acceptance Criteria bölümünün dışında durur, çünkü kabul kaydı okuyucusu o bölümde yalnız `- [ ] AC-n` maddesi kabul eder):**

| AC-76 maddesi (MOD-0178 satır 2253) | Bu paketteki karşılığı | Kim ölçer | Not |
|---|---|---|---|
| (a) `SelectFor("Viewer", katalog)` anahtarı içermez, öbür `warehouse.*.read`'leri içerir | AC-1 | FU31 testleri | Sabotaj (de) |
| (b) etkinleştirme eşitlemesi: Viewer almaz; Admin, `WarehouseSupervisor`, `ShippingPlanner` alır; `WarehouseOperator` yedi anahtar, bu anahtar yok | AC-2, AC-3, AC-12, AC-24, AC-25 | FU31 testleri | Sabotaj (df) → AC-2, (dx) → AC-3 |
| (c) elle atama → yetkili kullanıcı `GET /outbound-shipments/search` 200 → eşitleme → atama durur | Auth yarısı: AC-4, AC-15. HTTP 200 yarısı: MOD-0178 DL-4 kabulü | Auth yarısı FU31; HTTP yarısı MOD-0178 CT (servisler arası, E5) | FU31 InventoryService'e dokunmaz |
| (d) Viewer'da `Module` kaynaklı eski atama geri alma koşusunda kalkar, elle atamaya dokunulmaz | AC-5, AC-21, AC-12 (eşitleme koşusu); AC-20 (koşucu, olay gelmeyen kiracı); `System` satırı için ayrıca AC-18 | FU31 testleri | Q-10a'nın tamamı DL-1 + DL-2 ile kapanır |
| (e) 0178: Viewer token'ıyla search / view 403; pick ve koli cevaplarında `shipTo` yok | — | MOD-0178 (DL-4 / DL-6) | Kapsam dışı; FU31 yalnız Viewer'ın anahtarı taşımamasını sağlar |
| (f) (r27 satır 2315; sabotaj (ep) satır 2476-2477) üç rol hakkı olan her kiracıda; beş koşul; aynı adlı kendi rolü değişmez, anahtar almaz, merkezi denetimde "atlandı" | AC-26, AC-27, AC-28, AC-29, AC-30 (AC-9, AC-21, AC-22) | FU31 testleri; MOD-0178 CT kabulde okur | Kaynak MOD-0178 r27, PR #402 açık, main'de değil (Dependencies) |

**MOD-0178 K-1 şartları (karar kaydı `docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md`; MOD-0178 kabulünde AC-76 ile birlikte ölçülür):**

| Şart | Bu paketteki karşılığı | Sabotaj (üretim kodu) | Kim ölçer |
|---|---|---|---|
| 1. Yalnız `PUTAWAY-PICKING-PACKING` hakkı olan kiracı | AC-26 | tüketicinin hak dalı katalogdan verir; geri almada `createMissing: true` | FU31 testleri; MOD-0178 CT kabulde okur |
| 2. Aynı adlı kendi rolüne dokunulmaz (r27: atlanır, "atlandı" satırı, eşitleme sürer) | AC-30 (AC-9, AC-21, AC-22) | atlanan role anahtar eklenir ((ep)); `IsSystem` ayrımı kaldırılır; "atlandı" çağrısı kaldırılır; fırlatan ön denetim geri gelir | FU31 testleri |
| 3. Kullanıcı ataması yok | AC-27 | eşitlemeye `IUserRoleRepository.AssignAsync` eklenir | FU31 testleri (envanter + gerçek Mongo) |
| 4. Her kurulum denetim kaydına düşer (kayıt 03: yerel kesin, merkezi en iyi çaba) | (a) yerel satır her kurulum, ekleme, silme ve "atlandı" için: AC-28 (a); (b) merkezi iletim çağrılır: AC-28 (b); (c) merkezi günlük erişilemez / yapılandırılmamış iken kurulum tamamlanır, yerel satır durur, hata günlüğe düşer; yerel yazım hatasında kayıtsız değişiklik yok: AC-31. DL-2 geri alması için AC-18, AC-20 | `RecordOnceAsync` çağrısı ve tamamlama geçişi kaldırılır; iletim hatası fırlatılır; `Warning` günlüğü kaldırılır; yerel hata yutulur; silme sırası ters çevrilir | FU31 testleri; merkezi günlük satırı canlı ortamda MOD-0178 CT |
| 5. Tekrar ve eşzamanlı koşuda kopya yok | AC-29 | denetim kimliği rastgele yapılır; yinelenen anahtar yakalaması kaldırılır | FU31 testleri (bariyerli gerçek Mongo) |

| Alan | Gerekli kanıt |
|---|---|
| Şablon | Viewer şablonu: outbound okuması yok, öbür dört okuma var; tam liste 42 → 43 (AC-1) |
| Profil birim | Bilinen küme, 3 rol, rol başına küme eşitliği, kısmi beyan, Viewer / Admin kümeleri, guard başına ret, katalog tanımı (AC-2, AC-3, AC-7, AC-8, AC-11, AC-25) |
| Eşitleme | Üç giriş yolu; `Manual` koruma; eski `Module` satırının kalkması; geri al / geri yükle; çakışmada daraltma ve geri alma; modüle sınırlı ön denetim; başka modülden Viewer dışlaması; depo hatasında öbür modüller (AC-2…AC-11, AC-15, AC-21…AC-24) |
| Gerçek Mongo (DL-1) | `diten_auth_fu31_itest`, ayrı sahipli örnek, uygulama 27017 yasak; AC-10 üretim kodu sabotajı burada ölçülür (AC-12) |
| Geri alma koşucusu (DL-2) | Plan testleri + gerçek Mongo koşucu testleri (`Q358ShipmentGrantRetractionTests.cs:71-78` fikstürü); Off / DryRun / Apply / tekrar; Q358 ve G7 gerilemesi (AC-18, AC-19, AC-20) |
| Gerileme | FU20 / FU22 / BL-592 profilleri, genel modüller, `EntitlementSyncConsumerTests`, `RoleProvisioningServiceTests`, iki mimari sabit test (AC-13) |
| Rol adı ve açıklaması | `frontend/Diten.Web.Tests` guard testi: profil kaynağından okunan her `RoleName` × 2 anahtar × 7 dil, en kopyası yok, üç ekran köprüsü (AC-14) |
| Süreç | `pack_approval.py check` çıktısı; dilim başına `git diff --name-only` (AC-16, AC-17); dev ortamında DryRun özet satırı (Runtime Constraints) |
| Platform etiketi (AC-32) | Yalnız ekleme özeti, sabit metin yok taraması, adlandırma deseni, Platform takımlarının koşu sonucu teslim kaydında |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi, Web derlemesi ve odaklı `Diten.Web.Tests`; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil. Test içindeki "beklenen" rol kümeleri yalnız bu
paketin Authorization Convention tablosundan gelir ve üretim profiliyle eşitlenir. Gösterilemeyen sabotajın koruması koruma sayılmaz.
MOD-0178'in sabotaj harfleri ((de), (dx), (df)) teslim kaydında aynen anılır; MOD-0178 DL-4 kabulünde CT onları bu paketin
testlerinde bulur.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok. Bu paket mevcut rol ekranlarına yalnız rol adı ve açıklaması kaynağı ekler. Tur gerekmez:
"kullanıcı + rol kurulumu" akışında adım değişmez, listede üç yeni sistem rolü görünür.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; Slim / Compact uygulanmaz, gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `target` TBD (K-11).
- [x] Layout & Shell Contract: `.cshtml` oluşturulmuyor, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path to Verify (mükerrer, eksik küme, yetkisiz, eşzamanlılık), Authorization Convention ve Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; koşucunun denetim satırı yazılı.
- [x] Acceptance Criteria kimlikli; her maddede üretim kodu sabotajı; MOD-0178 AC-76 eşleme tablosu (Test Expectations).
- [x] İnceleme 1 bulguları F-1…F-10 işlendi (Implementation Notes).
- [ ] **Kayıt satırı (K-10):** `MOD-0018-FU31` satırı ayrı değişiklikle yazıldı, `verify_module_id.py --check-id` yeniden koşuldu.
- [ ] **XMC-001 kaydı (K-13).** Geri alma karar dosyası (K-17): kapandı, `docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`.
- [x] **Onay satırı öncesi kapı (K-18):** MOD-0178 sahibi şart 4 düzeyini kabul etti (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md`, karar 10); yerel kesin, merkezi en iyi çaba; ölçüm AC-28, AC-31.
- [x] **Platform sahibinin izni (K-19):** kapandı (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`); yalnız en ve tr etiket satırları; dört şart AC-32.
- [ ] **`_IndexL10n.cshtml` yük satırı kapsam teyidi (K-20)** — Platform sahibinden.
- [x] K-1 kapandı (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md`); beş şart AC-9, AC-21, AC-22, AC-26…AC-29.
- [x] MOD-0018 sahibi kararları: K-2, K-3, K-4 (b), K-5 (c), K-14 (a), K-15 (b), K-17, K-18 (a) (kayıt 02).
- [ ] K-6, K-7, K-12 teyit edildi. K-16 dev sayımı bilgi içindir, engel değildir.
- [ ] MOD-0178 sahibinin teyidi: Authorization Convention tablosu §14.2 / §14.3 ile aynı (Viewer 4, `ShippingPlanner` 6); AC-34 test rolünün adı (K-16).
- [ ] CT-APR-02 bağımsız inceleme (ikinci tur, yazandan ayrı oturum), `reviews.tsv` satırı, açık ENGEL yok.
- [ ] CT-APR-01 onay satırı (yüksek risk: yetki, kişisel veri, kiracı verisi geri alma) — paketi yazmamış ve `high: evet` olan onaylayıcı.
- [ ] Ekran yok, tur yok, sayfa yardımı yok (UXH-001).

## Implementation Notes

**İnceleme 1 bulgularının kapanışı (`docs/records/reviews/MOD-0018-FU31/2026-11-11-ce8c53973.md`):**

| Bulgu | Kapanış | Paketteki yer |
|---|---|---|
| F-1 ENGEL (şablon `System` satırı) | K-4 önerisi (b), pakete girdi: DL-2 Viewer geri alma koşucusu (Q358 deseni, soft delete, önce denetim satırı, Off / DryRun / Apply, varsayılan Off, kiracı başına, idempotent); ortam başına DryRun sayımı; envanter / DI ölçümü | Module Summary (yol tablosu, g), Repo Scope DL-2, Runtime Constraints "DL-2", AC-18, AC-19, K-4 |
| F-2 ENGEL (çakışmada daraltma yok) | Güvenli daraltma adımı her şeyden önce; Admin / Viewer planı ad ön denetiminden bağımsız; geri almada Admin / Viewer önce, çakışma fırlatmaz; MOD-0178 AC-34 özel `WarehouseOperator` rolü fikstürde | Runtime Constraints "Depo eşitlemesinin sırası", "Hak düşünce"; AC-21, AC-22; K-16 |
| F-3 ORTA (depo hatası öbür modülleri durdurur) | Kural yolunda hata biriktirme (WithKeys deseni); K-3 sürüm farkı | Runtime Constraints "Depo hatası…"; AC-23, AC-25; K-3 |
| F-4 ORTA (sabotajlar) | AC-4 süzgeç `!desiredIds` sabotajı + `SourceModuleCode = null` ölçümü; AC-10 üretim kodu sabotajı gerçek Mongo'da; AC-7 guard başına; AC-13 gerçekçi sabotaj (`:611`) | AC-4, AC-7, AC-10, AC-13; Entity Fields `SourceModuleCode` |
| F-5 ORTA (iki yol iddiası) | Seçenek (i): `ViewerAutoGrantExcludedPermissions` genel ve özel Viewer planlarında; seçenek (ii) yerine tarama ölçümü kayda yazıldı. Gerekçe: (i) gelecekteki her manifesti kapsar; (ii) yalnız bugünü ölçer ve başka modülün manifestini Auth testine bağlar. Dayanak dosyalar aşağıda tam yolla | Module Summary yol 3; AC-24; aşağıdaki liste |
| F-6 ORTA (Roller köprüsü) | K-8 kapandı: köprü main'de yoksa FU31 ekler; AC-14 (iii) Roller'i zorunlu sayar; K-14 ölçüldü (açıklama iki ekranda görünür) ve karar önerisi (a) | Repo Scope Web, Frontend File Contract, AC-14, K-8, K-14 |
| F-7 DÜŞÜK (fiziksel silme, denetimsiz) | Yeni K-15 | K-15 |
| F-8 DÜŞÜK (ölçüm tabanı) | HEAD `98d27bc7d`, `38 0`; MOD-0178 satır 62, FU29 satır 68 | Künye notu, Dependencies |
| F-9 DÜŞÜK (tr biçimi) | tr başlık harfi; AC-14 (iv) K-2 teyidine bağlı | Authorization Convention, AC-14 |
| F-10 DÜŞÜK (tahmin) | Yeniden yapıldı: ~28 saat (revizyon 3'te ~36) | Aşağıda |

**Son bakış bulgularının kapanışı (`docs/records/reviews/MOD-0018-FU31/2026-11-11-337eb0305.md`):**

| Bulgu | Kapanış | Paketteki yer |
|---|---|---|
| R2-1 ORTA (AC-20 sabotajı yeşil kalır) | Koşucunun `Grant` kaydına `SourceModuleCode` (`BaselineGrantRetraction.cs:46`, `Q358ShipmentGrantRetractionRunner.cs:91`); `Plan` adayları kaynak modül koduna göre süzer (`:66-69`); AC-20 sabotajı plandaki süzgeci bozar ve "başka kaynaklı satır için denetim satırı yok" iddiası kırmızı verir. Yazıcı envanteri değişmez (yeni çağrı yok); parmak izi değişmez (`AddPersistence` bu dosyalara dokunmaz) | Repo Scope DL-2, AC-20 |
| R2-2 DÜŞÜK (`:111`, `:200`) | `:111` kiracı atlama koşulu "tanımın adayı yok" olur; `:200` `before.grantSource` / `before.sourceModuleCode` gerçek kaynağı yazar; AC-18 (`System`) ve AC-20 (`Module`) bu alanları ölçer | Repo Scope DL-2, AC-18, AC-20 |
| (3. tur) F-1 ORTA (AC-20 fikstürü kurulamaz) | Üç kaynak üç ayrı kiracıda; ayrıca saf `Plan` birim testi; `:111` ile `Plan` tek `IsCandidate` koşulunu paylaşır | Repo Scope DL-2, AC-20 |
| (3. tur) F-2 ORTA (şart 4 daraltmasının kapısı yok) | Onay satırı öncesi kapı: MOD-0178 sahibinin "en iyi çaba" kabulü (K-18; kayıt 02 "Açık kalan") | Künye notu, Ready-for-dev Checklist, K-18 |
| (3. tur) F-3 DÜŞÜK (bariyer geç) | Bariyer daraltmadan ve rol çözümünden önce; `role_created` ve `role_permission_revoked` tek kazanan yarışı ölçülür; AC-28 `role_created` sabotajı eşzamanlı ilk koşuda | AC-28, AC-29 |
| (4. tur) F-1 DÜŞÜK (`RecordOnceAsync` varsayılan gövdesiz) | İki arayüze varsayılan gövdeli (`NotSupportedException`, `IAuthAuditService.cs:18-19` deseni); dört sahte sınıf değişmeden derlenir | Repo Scope DL-1 |
| (4. tur) F-2 DÜŞÜK ("ürün profili bütün eşitlemeyi durdurur") | Cümle düzeltildi: ürün profili kendi çakışmasında yine fırlatır, kural yolunda öbür modüllerden sonra (AC-23 ile tutarlı); AC-9 ve Validation Rules aynı | Runtime Constraints "Ürün profilleri değişmez", AC-9 |
| (4. tur) F-3 DÜŞÜK (K-19 kod kapısında yok) | K-19 künyedeki kod kapısı listesine dördüncü şart olarak girdi; ret durumunda DL-1 bekler | Künye notu, K-19 |
| R2-3 ORTA (daraltma sabotajı yeşil kalır) | AC-7'nin dört ret fikstürü ve AC-8 "Viewer'daki eski Module satırı silindi" iddiasını taşır; AC-15'in sabotajı daraltma adımını kaldırır ve bu iddiaları kırmızıya döndürür | AC-7, AC-8, AC-15 |

**Okunan kaynaklar (tam yol; numaralı okuma ya da `grep -n`):**

1. `execution/domains/supply-chain-execution/module-packs/MOD-0178-putaway-picking-packing.md` (3158 satır, sha256 `b24ff825…`): 1-30;
   600-606; 2040-2041; 2058-2148; 2204; 2253; 2405-2413; 2751; 2796; 2914-2915; 2946; 3136.
2. `execution/approvals/approvals.tsv`: satır 12-13, 62 (MOD-0178), 68 (MOD-0018-FU29, yalnız bu dalda).
3. `services/Diten.InventoryService/src/Diten.InventoryService.Api/Warehouse/PutawayPickingPackingManifestProvider.cs` 1-135;
   `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/WarehousePermissions.cs` 1-80.
4. `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` 1-245.
5. `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/EntitlementPermissionSyncService.cs` 1-927.
6. `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/ProductAbbreviationEntitlementGrantProfile.cs` 1-89;
   `…/ProductLegalEntityScopeEntitlementGrantProfile.cs` 1-110; `…/ProductIdentityLifecycleEntitlementGrantProfile.cs` (sync servisindeki kullanımı).
7. `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRoleProvisioningRule.cs` 1-37;
   `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RoleProvisioningService.cs` 1-90.
8. `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/BaselineGrantRetraction.cs` 1-140;
   `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/Q358ShipmentGrantRetraction.cs` 1-26;
   `services/Diten.AuthService/src/Diten.AuthService.Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs` 1-240;
   `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Authorization/Q358ShipmentGrantRetractionHostedService.cs` 1-61;
   `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/DependencyInjection.cs:90`.
9. `services/Diten.AuthService/src/Diten.AuthService.Infrastructure/Eventing/EntitlementSyncConsumer.cs:49-204`;
   `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalEventsController.cs:282-301`;
   `services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalPermissionsController.cs:59-169`.
10. `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/ModulePermissionResolver.cs:28-80`;
    `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/PermissionModuleAttribution.cs` 1-60;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Authorization/TenantEffectivePermissionResolver.cs` 1-67.
11. `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/RolePermission.cs` 1-50;
    `services/Diten.AuthService/src/Diten.AuthService.Persistence/Repositories/RolePermissionRepository.cs:92-113`;
    `services/Diten.AuthService/src/Diten.AuthService.Domain/Entities/Role.cs:3`; `…/Permission.cs:18`;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Features/Roles/Handlers/CommandHandlers/AssignPermissionCommandHandler.cs:60-101`;
    `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/PlatformSystemTenant.cs` 1-17;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/FullCatalogPermissionGrantService.cs:10-58`;
    `services/Diten.AuthService/src/Diten.AuthService.Api/appsettings.json:49`.
12. Testler (hepsi `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/` altında): `Roles/DefaultRolePermissionTemplateTests.cs:186-357`;
    `Roles/EntitlementPermissionSyncServiceTests.cs` (`SyncTenantModulesAsync` `:373-438`, `:1916`, `:2127`; sahte depolar `:2236-2353`);
    `Roles/ProductAbbreviationPermissionOnboardingMongoTests.cs:20-24`, `:200-214`; `Roles/RoleErrorCodeContractTests.cs:10-17`;
    `Operational/ProductIdentityEntitlementReconciliationCommandContractTests.cs:121-135`, `:300-330`, `:370-420`, `:668-690`, `:825-845`;
    `Authorization/Q358ShipmentGrantRetractionTests.cs:22`, `:71-78`; `Authorization/G7SandopCapacityGrantRetractionTests.cs` (146 satır);
    `Auth/PlatformAccountAtTenantDoorTests.cs:1782-1796`; `Testing/AuthTestSerializersPinsProductionTests.cs:19-20`.
13. Web: `frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` (`RoleName_` 4 satır; en `:567-570`; `RoleDescription_` 0);
    `frontend/Diten.Web/Views/Governance/RoleAssignments/_IndexL10n.cshtml:148-158`; `…/UserRoleAssignments/_IndexL10n.cshtml:28-38`;
    `…/Roles/_IndexL10n.cshtml` 1-20 (köprü yok); `frontend/Diten.Web/wwwroot/assets/js/Governance/RoleAssignments/index.js:37`;
    `…/UserRoleAssignments/index.js:97-99`, `:140-150`; `…/Roles/index.js:95-112`, `:184-225`; üç `Index.cshtml` `Layout` satırı.
14. MOD-0178 Web testleri: `frontend/Diten.Web.Tests/Warehouse/WarehouseS2ScreensTests.cs:55-66`;
    `frontend/Diten.Web.Tests/JavaScript/Node/warehouse-s2-rules.test.mjs:15-25`; kabul kayıtları
    `docs/records/audits/2026-11/mod-0178-dl5-ct-acceptance-2026-11-06.md:55-66`, `…/mod-0178-dl6-ct-acceptance-2026-11-06.md:72`.
15. Denetim: `tests/architecture/audit-ledger/Diten.AuthService.md:1-30`; FU29 paketi satır 138-176, 324-330, 422-430, 1571-1630;
    `docs/records/reviews/MOD-0018-FU29/2026-11-06-df0565f4.md:5-12`.
16. Paketler: `execution/domains/platform-shared-services/module-packs/MOD-0018-FU20-product-abbreviation-register-abb-permission-onboarding.md`,
    `…/MOD-0018-FU22-product-legal-entity-scope-permission-onboarding.md` (FU30'un anıştırdığı §8 satır 167-185),
    `…/MOD-0018-FU30-tagging-taxonomy-permission-onboarding.md`.
21. Revizyon 5 eki: `docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md` (tamamı); `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/UserAuditEventLabelGuardTests.cs` 1-80;
    `frontend/Diten.Web/Views/Platform/AuditLog/_IndexL10n.cshtml:136-157`; `frontend/Diten.Web/wwwroot/assets/js/Platform/AuditLog/index.js:1188-1194`;
    `services/Diten.Platform/tests/Diten.Platform.Application.Tests/Audit/` (dosya listesi). Platform AuditLog resx'leri için başka bir dil
    guard'ı bulunamadı (`frontend/Diten.Web.Tests` ve `tests/` taraması).
20. Revizyon 5: `docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md` (tamamı); `docs/records/reviews/MOD-0018-FU31/2026-11-11-fdb7a5c4.md`;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IAuthAuditService.cs` 1-20;
    `…/Application/Common/Interfaces/IRbacAuditRecorder.cs` 1-12; `…/Infrastructure/Services/PlatformAuditForwarder.cs:100-136`;
    `…/Persistence/Seed/Q358ShipmentGrantRetractionRunner.cs:136-167`; `…/Infrastructure/Eventing/EntitlementSyncConsumer.cs:178-199`.
19. Revizyon 4: `docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md` (tamamı); `docs/records/reviews/MOD-0018-FU31/2026-11-11-9ea166b4.md`;
    MOD-0178 r27 okuma kopyası (PR #402; sha256 `592da99c…3c83`) satır 25, 37-40, 631, 2194-2198, 2315, 2473-2477;
    `services/Diten.Platform/src/Diten.Platform.Domain/Enums/AuditEnums.cs:37-74`;
    `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Users/UserAuditEventLabelGuardTests.cs:9-45`;
    `frontend/Diten.Web/Resources/Views/Platform/AuditLog/AuditLogIndex.en.resx:205-209`;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IAuthAuditService.cs:18`;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Interfaces/IRoleAuditRecorder.cs` 1-30.
18. Revizyon 3: `docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md` (tamamı); `docs/records/reviews/MOD-0018-FU31/2026-11-11-337eb0305.md`;
    `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/RbacAuditRecorder.cs` 1-43;
    `…/Application/Common/Services/RoleAuditRecorder.cs` 1-74; `…/Application/Features/Roles/RoleAuditEvents.cs:16-45`;
    `…/Infrastructure/Services/PlatformAuditForwarder.cs:11-19`, `:40-110`, `:141-161`; `…/Application/DependencyInjection.cs:29`, `:34-35`;
    `…/Infrastructure/DependencyInjection.cs:136`; `…/Application/Common/Interfaces/IRolePermissionRepository.cs` 1-28;
    `…/Application/Common/Interfaces/IRoleRepository.cs:11`, `:19-20`; `…/Persistence/Repositories/RoleRepository.cs:53-121`;
    `…/Persistence/Repositories/RolePermissionRepository.cs:43-73`; `…/Persistence/Repositories/AuthAuditService.cs:23-50`;
    `…/Persistence/Configurations/MongoDbIndexConfigurations.cs:130-145`, `:162-167`;
    `…/Application/Common/Exceptions/DuplicateRolePermissionException.cs:9`; `…/Api/Operational/EntitlementReconciliationOperationalRunner.cs:234-235`;
    yazıcı envanteri `ProductIdentityEntitlementReconciliationCommandContractTests.cs:300-312` (`NonAuthorityBindings`), `:360-510`
    (kullanıcı-rol ve rol-izin satırları); FU29 paketi satır 140-147, 185-188, 207-219, 283-302.
17. Kurallar: `.antigravity/rules/module-pack-standard.md` Bölüm 6 (satır 255-284), Bölüm 16 (satır 520-556);
    `.antigravity/rules/permission-key-standard.md:90-111`; `.antigravity/rules/multi-tenancy.md` 1-65; `.antigravity/rules/security-jwt.md` 1-54;
    `execution/domains/platform-shared-services/domain-config.md:26`, `:51`; AGENTS.md §3.

**Makineyle okunan desenler ve sonuçları (bu oturumda koşuldu):**

- Manifest taraması: `grep -rl "warehouse.outbound-shipments.read\|OutboundShipmentsRead" services` (testler hariç) → 4 dosya, hepsi
  InventoryService: `PutawayPickingPackingManifestProvider.cs`, `OutboundShipmentsController.cs`, `WarehousePermissions.cs`,
  `PickTaskQueries.cs` (yalnız yorum, `:21`). Anahtarı bildiren tek manifest depo manifestidir.
- `grep -rn "WarehouseSupervisor\|ShippingPlanner\|WarehouseOperator"` Auth servisi, `Resources`, `Views/Governance` → 0. Yalnız MOD-0178
  Web testleri ve yorumları anıyor (AC-34 test rolü kendi kopyası).
- `grep -rn "Retraction" services/Diten.AuthService/src/Diten.AuthService.Api/appsettings*.json` → 0 (kipler varsayılan `Off`).
- Infrastructure DI parmak izi testi: `grep` → yok.
- `git rev-list --left-right --count HEAD...origin/main` → `38 0`; `git diff --stat origin/main HEAD -- services frontend` → boş.

**Çıkarımlar (ölçülmedi, işaretli):**

- Hangi kiracının Viewer'ında bu anahtarın `System` ya da `Module` satırı olduğu bilinmiyor; DL-2 DryRun her ortamda sayar.
- Dev kiracısında `WarehouseOperator` adlı özel rol olup olmadığı bilinmiyor (K-16).
- Varsayılan kiracının Viewer rolünün depo anahtarı taşımadığı tohum sırasından çıkarıldı.

**Plan hizalaması.** Plan satırı verilmedi; plan çalışma kitabı depoda değil; MOD-0178 bu WP için plan satırı anmıyor. Değer
uydurulmadı: `plan kimliği yok` / `plan satırı yok`.

**Koşturulmayan:** derleme, test ve dev sunucusu (görev kuralı). Sayılar metin ölçümüdür, test çıktısı değildir.

**Neden ayrı FU.** FU20 / FU22 / BL-592 ürün modülüne, FU27 Hazine'ye, FU30 Etiketleme'ye aittir. MOD-0178 başka domain'in modül
kodunu, kişisel veri okuması kuralını ve üç rolü getirir. Q-10a'nın sahibi MOD-0178 sahibidir; Auth tarafı MOD-0018 sahibinindir.

**Tahmini kod süresi: ~44 saat (aralık 40–48; K-4 (b), K-14 (a), K-1 beş şartı, MOD-0178 r27 atlama davranışı ve yerel kesinlik dahil).**
MOD-0178 sahibinin kabul ettiği 36 saatten ~8 saat fazladır; fark aşağıdaki son dört satırdır (r27 atlama, son bakışlar, yerel kesinlik, Platform şartları).

| İş | Dilim | Saat | Gerekçe |
|---|---|---|---|
| Profil dosyası | DL-1 | 2 | ~120 satır; ABB ve kapsam profillerinin birleşimi, bilinen küme ve kesişim |
| Eşitleme servisi (daraltma adımı, sıra, çakışma ayrımı, geri alma sırası, hata biriktirme, Viewer dışlaması) | DL-1 | 5 | 9 noktada değişiklik; en riskli kısım |
| Şablon satırı + tam liste testi | DL-1 | 0.5 | |
| Eşitleme ve profil birim testleri | DL-1 | 6 | AC-2…AC-11, AC-15, AC-21…AC-25; mevcut sahte depolar var |
| Gerçek Mongo testi | DL-1 | 2.5 | FU20 Mongo testinin uyarlaması |
| 7 dil (adlar + açıklamalar, 42 resx satırı), üç köprü, Roller ve Kullanıcı rolleri JS, guard testi | DL-1 | 3.5 | Roller köprüsü yeni |
| Geri alma genelleşmesi (tanım, plan ilkesi, koşucu, barındırılan servis) | DL-2 | 2.5 | Yeni yazma çağrısı yok; mevcut koşucu |
| Geri alma testleri (plan + gerçek Mongo, Q358 / G7 gerilemesi) | DL-2 | 3 | `Q358ShipmentGrantRetractionTests` deseni |
| K-1 şart 4–5: deterministik denetim kimlikleri, `TryRemoveByIdAsync`, `CreateSystemRoleIfMissingAsync`, yinelenen anahtar yakalaması, beş test yerinin kurucu güncellemesi, envanter satırları | DL-1 | 3 | Yeni depo üyesi + envanter sayımı |
| K-1 şart testleri (AC-26…AC-29; bariyerli gerçek Mongo dahil) | DL-1 | 4 | Bariyer ve dizin kanıtı yeni fikstür ister |
| Son bakış R2-1…R2-3 (koşucu `Grant` alanı, `:111`, `:200`, ret fikstürleri) | DL-1 + DL-2 | 1 | |
| r27 atlama: `IsSystem` ayrımı, `role_provisioning_skipped` (olay sözlüğü, `RecordOnceAsync` dört dosyada, Platform ekranı etiketi en / tr), AC-30 ve AC-9 / AC-21 / AC-22 yeniden yazımı | DL-1 | 3 | Ürün yolu dokunulmadan ayrı depo dalı |
| Üçüncü tur F-1 / F-3 (ayrı kiracılı fikstür, saf `Plan` testi, erken bariyer) | DL-1 + DL-2 | 1 | |
| Yerel kesinlik: silmede önce kayıt, eklemede tamamlama geçişi, `RecordOnceAsync` hata ayrımı (yerel fırlar, iletim yutulur), AC-31 üç vaka + çökme kancaları + günlük yakalayıcı | DL-1 | 3 | Gerçek forwarder ile HTTP sahtesi ve Mongo hata enjeksiyonu yeni fikstür ister |
| Platform şartları (AC-32): taban özeti, sabit metin taraması, adlandırma testi, Platform Audit takımının koşusu ve kaydı | DL-1 | 1 | |
| Sabotaj koşuları (~36), tam takımlar, iki teslim kaydı, dev DryRun | DL-1 + DL-2 | 3 | |

K-14 (b) seçilirse ~2 saat düşer. K-5 (c) seçilmezse ~1 saat düşer. K-18 (b) seçilirse FU29 DL-1'e bağımlılık ve ~2 saat eklenir.

## Follow-up Items

- Var olan 10 ayrılmış ürün rolünün adı / açıklaması ve Admin / Viewer'ın saklı Türkçe açıklaması (`RoleProvisioningService.cs:19-20`)
  için 7 dil; FU27 / FU30 ile ortak rol adı guard'ı.
- MOD-0178'in Web testleri (`WarehouseS2ScreensTests.cs:61`, `warehouse-s2-rules.test.mjs:19`) yedi anahtarlı rolü kendi kopyasıyla
  kurar; bu paketten sonra kopya ile Auth profili arasında eşitlik testi (MOD-0178 sahibinin işi; XMC-001).
- Eşitlemenin rol-izin silmesi fiziksel silmedir (`RolePermissionRepository.cs:102-109`); soft delete kuralıyla hizalama ve denetim
  izi (K-15).
- Staging / Production'da DryRun sayımı ve `Apply` kararı: operasyon kapısı.
- FU29 DL-1 birleştikten sonra depo eşitlemesi denetim satırlarına `EntityType = Role` / `EntityId` (K-18); öteki modüllerin eşitlemesine
  denetim satırı; merkezi iletim için kuyruk (bugün yok, `PlatformAuditForwarder.cs:17-18`).
- PKS-001 §4 tablosuna `warehouse.*` → MOD-0178 satırı (korumalı yol, sahip onayı, ayrı değişiklik).
- Koşucunun dosya / tür adı (`Q358ShipmentGrantRetractionRunner`) artık üç tanımı koşuyor; yeniden adlandırma yazıcı envanteri
  satırlarını değiştirir, ayrı iş.

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`, en iyi çaba) kabul edilmiş; `auth-gunlugu` ve
`auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:10-14`).

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.** Değişiklikler iki sistem yolundadır; ikisi de
işleyiciden geçmez ve FU29 onları "sistem yolu" diye kapsam dışı bırakır (FU29 paketi satır 164):

- **Hak eşitlemesi** (`EntitlementPermissionSyncService`): bugün denetim satırı yazmaz (kurucusu yazıcı almaz, `:118-130`); silmesi
  fiziksel silmedir. Bu paketten sonra **depo yolunda** (K-1 şart 4) her rol yaratımı ve izin ekleme / silme (daraltma dahil)
  `IRoleAuditRecorder.RecordAsync` ile yerel `authAuditLogs`'a ve Platform merkezi günlüğüne gider (`role_created`,
  `role_permission_granted`, `role_permission_revoked`; deterministik kimlik; yerel satır kesin, merkezi iletim en iyi çaba) ve atlanan sistem dışı aynı adlı rol için
  `role_provisioning_skipped` (deterministik kimlik, bir kez). Öteki modüllerin eşitlemesi değişmez. Silme
  yine fiziksel silmedir (K-15). `RecordAttemptAsync` (FU29 önce-yaz) çağrılmaz (K-18).
- **Geri alma koşucusu** (`Q358ShipmentGrantRetractionRunner`): her değişiklikten önce `authAuditLogs`'a deterministik kimlikli
  `role_permission_revoked` satırı yazar (`:136-137`, `:188-211`), değişmeyen için `role_permission_retraction_not_applied`
  (`:38`, `:213-226`); soft delete yapar. Satır `AuthAuditLog`'a doğrudan yazılır, `IRbacAuditRecorder` üzerinden değil; bu yüzden
  defterdeki bir ize kredi vermez. Durum defterde olduğu gibi kalır.

Yeni K2 borcu yazılmaz. Anahtarın bir role elle bağlanması mevcut `AssignPermissionCommand` ile yapılır; o komutun denetimi FU29'un
kapsamıdır (bugün `## Bilinen borç`).

**FU29 ile sıra:** anlam çakışması yok. FU29 kodu yazılmadı; bu paket FU29'un yedi işleyicisine dokunmaz. Hangisi önce birleşirse
öteki yalnız `UserRoleAssignments/_IndexL10n.cshtml` ve `UserRoleAssignments/index.js` üzerinde metin tabanlı yeniden tabanlama yapar.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, outbound alıcı bilgisi. Koşucu satırı yalnız kimlikleri ve anahtar adını taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — Viewer dışlaması ve depo hak profili: şablon listesi, ViewerAutoGrantExcludedPermissions, putaway-picking-packing profili (Admin 20, Viewer 4) ve 3 rol, güvenli daraltma adımı, çakışmada ve hak düşüşünde daraltma, depo hatasında öbür modüller, 3 rolün 7 dilli adı ve açıklaması (Roller köprüsü dahil), K-1 beş şartı (hak olan kiracı, aynı adlı sistem dışı rol atlanır, kullanıcı ataması yok, denetim kaydı, kopya yok); AC-1…AC-17, AC-21…AC-32; MOD-0178 AC-76 (a)–(d) eşitleme tarafı | Module Summary, Ownership and Boundaries, Owned Objects, Entity Fields, Repo Scope, Dependencies, Runtime Constraints, Frontend File Contract, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Viewer geri alma koşucusu (DL-1'e dayanır): BaselineGrantRetraction Viewer ve tek anahtar için genelleşir, Q10a tanımı, Off / DryRun / Apply, soft delete ve önce denetim satırı, System ve (K-5 (c)) Module kaynaklı eski Viewer satırları, dev DryRun sayımı; AC-18…AC-20; Q358 ve G7 değişmez | Owned Objects, Entity Fields, Repo Scope, Runtime Constraints, Validation Rules, Failure Path to Verify, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin çekirdek dilimidir. DL-2, DL-1'den sonra birleşir: DL-1 olmadan koşucunun kaldırdığı `Module` satırı bir sonraki
eşitlemede genel döngüyle geri gelirdi. Kanıt seviyesi iki dilimde de E4'tür: kalıcılık (gerçek Mongo), RBAC / kiracı, denetim ve hata
yolları. **Tüketici kapısı:** DL-1 main'de = MOD-0178 DL-4'ün AC-76 (a)–(d) kabulü ölçülebilir (MOD-0178 §23 satır 3136). Q-10a'nın
var olan kiracılarda tam kapanışı DL-2 + ortam başına `Apply` kararıdır. AC-76 (c)'nin HTTP yarısı ve (e) MOD-0178'in kabulündedir.
Plan hücreleri Implementation Notes "Plan hizalaması"ndadır.

## Açık kararlar

| # | Konu | Seçenekler | CT önerisi (bu paketin önerisi; karar değil) | Sahip | Bağımlılık / son tarih |
|---|---|---|---|---|---|
| K-1 | Rollerin yeri ve adları | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-01.md`, karar 1, 2026-11-11): MOD-0178 sahibi üç rolün (`WarehouseSupervisor`, `ShippingPlanner`, `WarehouseOperator`) modül hakkı gelen her kiracıda, var olanlar dahil, hibe profiliyle kurulmasını beş şartla onayladı; şartlar AC-9, AC-21, AC-22, AC-26…AC-29. MOD-0178 §14.3 satır 2134'teki "yalnız yeni kiracılar" ifadesini MOD-0178 sahibi kendi paketinin bir sonraki sürümünde günceller; FU31 o dosyaya dokunmaz (XMC-001) | MOD-0178 sahibi (karar); MOD-0018 sahibi | Kapandı |
| K-2 | 7 dilli adlar ve açıklamalar | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 2, 2026-11-11): Authorization Convention tablolarındaki değerler 7 dilde; tr başlık harfli. AC-14 (iv) bu değerlerle ölçer | MOD-0018 sahibi | Kapandı |
| K-3 | Beyan kümesi kuralı (S3 ve sürüm farkı) | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 3, 2026-11-11): (b) bilinen küme 20 + 3 S3; beyan alt küme ve boş değil; eksik anahtar hata değil, roller kesişimi alır; bilinmeyen → ret (AC-7, AC-25) | MOD-0018 sahibi | Kapandı |
| K-4 | Viewer'da şablondan gelen `System` satırı | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 4, 2026-11-11): (b) DL-2 koşucusu: soft delete, önce denetim satırı, Off / DryRun / Apply, varsayılan Off (AC-18, AC-19) | MOD-0018 sahibi | Kapandı |
| K-5 | Olay gelmeyen kiracılardaki eski `Module` satırı | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 5, 2026-11-11): (c) koşucunun Viewer tanımı `Module` + `putaway-picking-packing` satırını da aday sayar (AC-20) | MOD-0018 sahibi | Kapandı |
| K-6 | Eşitlemede token bayatlığı | (a) kabul: en çok 120 dakika (FU13; FU20 emsali) · (b) eşitleme rol atama sürümünü artırır | **(a).** (b) yeni yazma çağrısı ekler (envanter), her hak olayında bütün oturumları etkiler. Koşucu `Apply`'da zaten artırır | MOD-0018 sahibi | DL-1 başlamadan |
| K-7 | `supplychain.shipments.read` (MVP-6 anahtarı) | (a) bu paket vermez · (b) çapraz modül bağımlılığı olarak iki role eklenir | **(a).** Ad alanı MVP-6'nındır (PKS-001 §4); MOD-0178 §14.2 kararı Auth'a bırakır (satır 2091-2094) | MOD-0018 sahibi; bilgi MOD-0178 ve MVP-6 sahipleri | DL-1 başlamadan |
| K-8 | Roller ekranındaki köprü | — | **Kapandı:** köprü kod anında main'de yoksa FU31 ekler (`RoleNames` + `RoleDescriptions`); FU27 / FU30 önce eklemişse yalnız giriş eklenir. AC-14 (iii) Roller'i zorunlu sayar | MOD-0018 sahibi | Kapandı (CT kararı, inceleme F-6) |
| K-9 | FU27 / FU29 / FU30 ile dosya sırası | sıra kararı · önce birleşen kazanır | **Önce birleşen kazanır.** Liste sayıları kod anında yeniden ölçülür | MOD-0018 sahibi + CT · Auth | Bilgi |
| K-10 | Kayıt satırı `MOD-0018-FU31` | — | Ayrı değişiklikle yazılır ve onay satırından önce main'e girer | CT · Auth | Onay satırından önce |
| K-11 | Hedef tarih | — | TBD; MOD-0178 DL-4 kabulüne bağlı; tarih MOD-0178 sahibiyle | MOD-0018 sahibi | Onay öncesi |
| K-12 | Elle atama 409 davranışı | (a) belgelenir, kod değişmez · (b) `AssignPermissionCommand` var olan `Module` satırını `Manual`'a çevirir | **(a).** (b) FU29'un işleyicisine dokunur | MOD-0018 sahibi | DL-1 başlamadan |
| K-13 | XMC-001 izninin kaydı | İzin yalnız MOD-0178 paket metninde (§7 satır 605, §19.5 satır 2914-2915) | Onay satırının notu MOD-0178 satırlarını ve tarihi anar; sahip isterse ayrı karar dosyası | CT · Auth + MOD-0178 sahibi | Onay satırından önce |
| K-14 | Rol açıklamasının dili (`Role.Description`) | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 6, 2026-11-11): (a) üç yeni rolün açıklaması `RoleDescription_{RoleName}` olarak 7 dilde, köprüsüyle; saklı değer İngilizce (AC-14) | MOD-0018 sahibi | Kapandı |
| K-15 | Eşitleme silmesinin denetimi | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 7, 2026-11-11): (b) yalnız depo yolunda: daraltma ve plan silmeleri `IRoleAuditRecorder` ile denetim satırı yazar; silme fiziksel kalır (AC-28) | MOD-0018 sahibi | Kapandı |
| K-16 | Kiracıda aynı adlı özel rol (`WarehouseOperator` vb.) | — | **Engel değil (revizyon 4).** MOD-0178 r27 AC-76 (f) ile aynı adlı sistem dışı rol güvenle atlanır (AC-30); benimseme yapılmaz (FU20 kuralı). DL-1 dağıtımından önce dev'de salt okunur sayım **bilgi olarak** önerilir: atlanan rol o kiracıda üç rolden birini eksik bırakır; kiracı yöneticisi özel rolü yeniden adlandırırsa bir sonraki eşitleme sistem rolünü kurar. MOD-0178 AC-34 test rolü (satır 2204) bu durumdadır | MOD-0018 sahibi + MOD-0178 sahibi | Bilgi |
| K-17 | Geri alma tanımının karar dosyası (`DecisionRef`) | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 9, 2026-11-11): tanım o kaydın "K-17" bölümündedir (Viewer, tek anahtar, `System` ve `Module` + `putaway-picking-packing` adayları, önce denetim satırı + soft delete, varsayılan Off, her ortamda önce DryRun, `Apply` ortam başına ayrı sahip sözüyle). `DecisionRef` = `docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md` | MOD-0018 sahibi | Kapandı |
| K-18 | Depo eşitlemesinin denetim düzeyi ve FU29 ile ilişkisi (K-1 şart 4) | — | **Kapandı.** Karar: `docs/records/decisions/2026-11/mod-0018-fu31-decisions-02.md`, karar 8 (MOD-0018 sahibi). Kabul: `docs/records/decisions/2026-11/mod-0018-fu31-decisions-03.md`, karar 10 (MOD-0178 sahibi, 2026-11-11). Düzey: Auth yerel denetim satırı **kesin** (Runtime Constraints "Yerel kesinlik"), merkezi iletim en iyi çaba, kuyruk yok; garantili merkezi iletim MOD-0178 sahibinin sözüyle BL-501 kapsamında, MVP'lerden sonra. FU29'dan bağımsız; FU29'un çağıran sabit listesi değişmez. Kabul ölçümü kayıt 03 (a)–(c): AC-28, AC-31 | MOD-0018 sahibi; MOD-0178 sahibi | Kapandı |
| K-19 | `role_provisioning_skipped` için Platform denetim ekranı etiketi | — | **Kapandı** (`docs/records/decisions/2026-11/mod-0018-fu31-decisions-04.md`, karar 11, 2026-11-11): Platform sahibi yalnız en ve tr etiket satırlarının eklenmesine izin verdi (XMC-001); şartlar: yalnız ekleme, etiket kaynak dosyasında, olay adı mevcut düzende, Platform'un dil ve denetim testleri yeşil ve sonucu kabul raporunda (AC-32). İzin kapsamı yalnız bu satırlardır | Platform sahibi (izin); MOD-0018 sahibi | Kapandı |
| K-20 | `_IndexL10n.cshtml` yük satırının izin kapsamı | (a) Platform sahibi, `AuditLogEventLabels` sözlüğüne eklenen tek yük satırının (sabit metin yok, yalnız `Localizer["AuditLog.Event.role_provisioning_skipped"]`) "etiket satırları" kapsamında olduğunu teyit eder · (b) kapsam dışı kalır | **(a).** Ölçüm: kayıt 04 notu "başka Platform dosyası bu iznin kapsamında değildir" der; ama yük satırı olmadan `UserAuditEventLabelGuardTests.The_audit_log_payload_labels_exactly_the_vocabulary` (`:52-59`) kırmızı kalır ve ekran etiketi gösteremez (`index.js:1190-1194`). (b) seçilirse DL-1 bekler: olay sözlükten çıkarılırsa iletilmez (`RoleAuditRecorder.cs:38-43`) ve MOD-0178 r27 AC-76 (f)'nin "merkezi denetimde atlandı" ölçütü karşılanmaz; guard testini gevşetmek bu paketin seçeneği değildir | Platform sahibi (teyit); MOD-0018 sahibi | DL-1 kodundan önce |
