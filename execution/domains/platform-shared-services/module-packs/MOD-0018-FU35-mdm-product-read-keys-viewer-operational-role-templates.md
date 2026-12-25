---
id: MOD-0018-FU35
name: MDM Product Read Keys for Viewer and Operational Role Templates
domain: platform-shared-services
service: Diten.AuthService
shell: none
golden_reference: none
entity_base: EntityBase
status: ready-for-dev
owner: auth-owner
branch: chore/ct/auth-ct-01
started: 2026-12-21
target: "DL-1 onay satırı main'e girdikten sonra ölçülür; DL-2…DL-5 kendi kapılarına bağlı"
form_field_count: 0
parent: MOD-0018
consumer_module: [MOD-0290, MOD-0178, MOD-0181, MOD-0177, MOD-0141, MOD-0145]
---

# MOD-0018-FU35 — MDM Product Read Keys for Viewer and Operational Role Templates

> **Rev 1.1 — ONAY YOK — KOD İZNİ YOK.** Rev 1.1, ilk sürümün (rev 1.0, sha256 `40a479ac…`, commit `bc5690062`) bağımsız incelemesinin
> (`docs/records/reviews/MOD-0018-FU35/2026-12-21-40a479ac.md`, KOŞULLU) sekiz bulgusunu CT kararlarıyla kapatır (revizyon notu rev 1.1).
> Rev 1.0 hiç onaylanmadı; rev 1.1 de onaysızdır, hiçbir kodu yetkilendirmez ve yeni sha256'sı üzerinde dar bir bağımsız kontrol (CT-APR-02)
> ister. Künye `ready-for-dev` yazıldı,
> çünkü onay aracı `status: draft` künyeli sürüme yazılan onay satırının kodu yetkilendirmediğini söyler (S-49, `DRAFT_WARNING`
> `scripts/pack_approval.py`); onaydan sonra künye değişirse sha256 değişir ve onay düşer. Kod için dördü de gerekir:
> 1. bağımsız inceleme (CT-APR-02; yazandan ayrı, ipucusuz, salt okunur oturum) ve `execution/approvals/reviews.tsv` satırı, açık ENGEL yok;
> 2. sahibin (MOD-0018 sahibi) bu sürüme «onayla» sözü;
> 3. bu sürümün sha256'sına bağlı CT-APR-01 onay satırı (`execution/approvals/approvals.tsv`; yüksek risk: yetki, kiracı verisi);
> 4. dilimin kendi kapısı ("Açık kararlar" ilk tablosu).
>
> **Kapsam değişikliği (rev 1.1, F-7).** `LoadPlanner` satırı (rev 1.0'ın FU35-12 / DL-6'sı) kapsamdan çıktı ve sahibe açık soru oldu (K-4);
> dilimi yoktur ve gönderilemez. Sahip "evet" derse sonraki revizyonla yeni dilim olur.
>
> **Kayıt satırı (registry) ayrı sözdür.** `execution/registries/module-id-registry.md`'de `MOD-0018-FU35` satırı yoktur
> (`grep -c "MOD-0018-FU35" execution/registries/module-id-registry.md` → 0, HEAD `55b2faeab`). Satır bu paketin onayıyla açılmaz; açık
> karar K-1'dir. «Onayla» sözü K-1'i kapsamaz.
>
> **Kapsamın dayanağı.** `docs/records/decisions/2026-12/mod-0018-fu35-decisions-01.md` (CT · Destek'in 2026-12-21'de aktardığı sahip
> sözü «İkisi de önerin gibi»): `mdm.product-master.read` stok, satın alma, reçete ve sevkiyat rol şablonlarına eklenir (küçük Auth işi).
> Aynı kayıt, MOD-0290-FU07 K-16'nın (`mdm.product-identifiers.read` → `EntitlementOnlyViewerPermissions`) bu işe alınıp alınamayacağının
> CT ölçümünü ister; ölçüm bu pakettir (DL-1). K-16 için sahip izni ayrıca vardır (`docs/records/decisions/2026-11/mdm-fu07-auth-viewer-xmc001-owner-decision-01.md`,
> main'de: "İzin ver, ayrı küçük iş"). Bu kayıtlar kod, push, PR ya da kayıt satırı izni değildir.
>
> **DCP-002 kimlik notu.** 2026-12-21, HEAD `55b2faeab`:
> `python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0018-FU35 --name "MDM Product Read Keys for Viewer and Operational Role Templates" --parent MOD-0018`
> → `OK  MOD-0018-FU35: proven against Blueprint/registry.` (çıkış 0; bu paketin yazarı yeniden koştu). `git log --all --oneline -S "MOD-0018-FU35"` → boş.
> Keşif: `docs/records/audits/2026-12/mod-0018-fu35/DISCOVERY.txt` (sha256 `9302f5fc…`, rapor-sha256 `a9046e01…`, çıkış 3; mükerrer iş yok;
> bulguların sınıflandırması Implementation Notes "Keşif bulguları").
>
> **Golden Reference kararı.** İkisi de değil. Arka uç yetki işidir; yeni sayfa, DataTable, form, rota ya da kullanıcıya görünen metin yok:
> `shell: none`, `golden_reference: none`, `form_field_count: 0` bilinçlidir (FU31 / FU32 / FU34 deseni); `data_mode` yazılmadı, yeni liste
> ekranı yok. Dokunulan kayıtlar mevcut `Permission` kataloğu, `Role`, `RolePermission` ve `AuthAuditLog`'dur.
>
> **Ölçüm tabanı.** Çalışma ağacı HEAD `55b2faeab` (dal `chore/ct/auth-ct-01`), main `de4e93f3b`. `git diff --stat origin/main HEAD --
> services/Diten.AuthService` → boş: Auth kodu dalda ve main'de aynıdır; Auth satır atıfları ikisi için geçerlidir. MDM, Platform, Inventory,
> Procurement ve Manufacturing atıfları `git show origin/main:<yol>` ile **main**'den ölçüldü (dalın kodu main'in gerisindedir). FU31 /
> FU32 / FU33 / FU34 paket atıfları **CT dalı** HEAD `55b2faeab`'dendir (paketlerin onaylı sürümleri yalnız bu dalda; birleşme bekliyor).
> Her atıf bu yazımda `sed -n` / `git grep -n` ile açılıp ölçüldü; ölçülemeyenler "Ölçülemeyenler"dedir.

## Module Summary

İki küçük Auth işi, **iki ayrı düzenekle, yeni düzenek yazmadan**:

| Parça | Ne | Düzenek | Dilim |
|---|---|---|---|
| K-16 (MOD-0290-FU07) | `mdm.product-identifiers.read` `EntitlementOnlyViewerPermissions`'a girer: yeni kiracının varsayılan Viewer'ı onu **modül hakkı olmadan** almaz; hakkı olan kiracının Viewer'ı MDM bildirince alır | Mevcut liste (`DefaultRolePermissionTemplate.cs:120-175`, bugün 44 öğe) | DL-1 |
| BL-592 kalıcı çözümü | `mdm.product-master.read` (sağlayıcı `product-item-sku-master`) operasyonel sistem rollerine, **iki hak** (ürün modülü + rolün modülü) kesin okumada varken | MOD-0018-FU32 DL-1'in `CrossModuleRoleGrantRules` tablosu (FU32 rev 5.2 :163-165, tablo :1031-1047); bu paket yalnız **satır** ekler | DL-2…DL-5 |

**Bugün (main, ölçüldü).** `mdm.items.read` ve `mdm.product-master.read` `EntitlementOnlyViewerPermissions`'tadır (`DefaultRolePermissionTemplate.cs:166-167`).
Yalnız ürün modülünün hak eşitlemesiyle Admin'e ve Viewer'a gider: ürün eşitlemesi Admin'e bildirilenlerin tamamını, Viewer'a `read`
eylemlileri verir (`EntitlementPermissionSyncService.cs:663-673`, ürün profili yolu `:749-769`); modül süzgeci `ModulePermissionResolver.cs:99-103`.
Ürün profili `mdm.product-master.*` kaynağında yalnız `.read`'i kabul eder (`ProductIdentityLifecycleEntitlementGrantProfile.cs:58`, `:152-156`,
`:299-300`, `:328-331`). MDM manifesti anahtarı main'de bildirir (`ProductItemSkuMasterManifestProvider.cs:52`, `:121`; MOD-0290-FU06 DL-1
commit `ca654fa79`, main'in atası). Başka modülün rolüne bir `mdm.*` anahtarı veren hiçbir düzenek main'de yoktur; BL-592 CT kararı
"MDM anahtarları Auth'a tohumla girmez; yol manifest → Platform kataloğu → Auth `/internal/permissions/sync`"
(`docs/roadmap/backlog/product-backlog.md:9204`). BL-592'nin açık önerisi "stok servisinin çağıranı olan kullanıcı rolleri" (`:9193`) bu
paketin DL-2…DL-5'sıdır.

**Kim çağırır (en az yetki girdisi, main).** Inventory ürün ana verisini **çağıranın tokenıyla** çağırır: `IProductMasterClient`
(`services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/DependencyInjection.cs:54-59`; Gateway üzerinden,
`Diten.InventoryService.Api/appsettings.json:31`), `ForwardCallerHeadersHandler.cs:21-27` `Authorization` başlığını iletir. Çağıran
özellikler: yerleştirme (`PutawayChecks.cs`, `GetPutawayCandidateListHandler.cs`), giden sevkiyat tahsisi (`OutboundAllocationPlanner.cs`),
sayım (`CycleCountProductFlags.cs`, `CountEvidenceDocumentBuilder.cs`), geri çağırma (`RecallEvidence.cs`, `RecallTraceSource.cs`) ve
başkaları (`git grep -l IProductMasterClient` 18 dosya). Procurement çağırmaz: tohum `PermissiveProductReferenceValidator`
(`Diten.ProcurementService.Persistence/DependencyInjection.cs:70-72`). SupplyChain (yükler, sevkiyatlar) çağırmaz (`git grep -i
"product-master\|ProductMaster"` `services/Diten.SupplyChainService/src` → 0). Manufacturing BOM doğrulayıcısı varsayılan `Permissive`'tir
(`Diten.ManufacturingService.Infrastructure/DependencyInjection.cs:31`; `Api/appsettings.json:28`); HTTP çağrısı yok.

**Kullanıcı.** Ürün modülü ve depo / sayım / geri çağırma / satın alma modülü açık kiracıda, ilgili sistem rolünü tutan
kişi ürün ana verisini okuyan ekranlarda 403 almaz. Rol kimseye kendiliğinden atanmaz; satır yalnız rolün iznidir.

## Ownership and Boundaries

**Kapsam içi (MOD-0018 sahibi yazar ve kabul eder):**

- DL-1: `EntitlementOnlyViewerPermissions`'a tek anahtar ve testleri.
- DL-2…DL-5: FU32'nin çapraz kural tablosuna `mdm.product-master.read` satırları (Authorization Convention "FU35 satırları") ve testleri.
- Var olan kiracılar: FU32 DL-1 koşucusunun ortam başına yeniden koşusu (kod değil; teslim kaydı).

**Kapsam dışı (değişmez):**

- MDM: anahtar beyanları ve manifest (MOD-0290, MOD-0290-FU06, MOD-0290-FU07). Bu paket `services/Diten.MdmService`'e yazmaz.
- Platform: güvenilir tüzel kişi kapsamı listesi (`TrustedLegalEntityScopeCredentialAuthenticator.cs:15`, `:35-56`; main). K-2.
- FU32 düzeneği: `CrossModuleRoleGrantRules`'un plan işlevi, `ReconcileCrossModuleGrantsAsync`, koşucu ve FU32 satırları (C-1…C-13). Bu paket
  yalnız tabloya kendi satırlarını ekler (V-2).
- FU31 / FU33 / FU34 profilleri, rolleri ve testleri (YAPMA listesi).
- Ürün profili `ProductIdentityLifecycleEntitlementGrantProfile.cs`: ölçüldü, DL-1 için değişmesi gerekmez (Runtime Constraints "K-16 ölçümü").
- Gateway (`ocelot.json`): rota istenmez.

## Owned Objects

| Nesne | Yer | Not |
|---|---|---|
| `EntitlementOnlyViewerPermissions` öğesi `mdm.product-identifiers.read` | Auth `Domain/Authorization/DefaultRolePermissionTemplate.cs` | DL-1; liste 44 → 45 |
| `CrossModuleRoleGrantRules` satırları FU35-1…FU35-11b | Auth `Application/Common/Services/CrossModuleRoleGrantRules.cs` (FU32 DL-1'in yeni dosyası; bugün kodda yok) | DL-2…DL-5; tek anahtar `mdm.product-master.read`, sağlayıcı `product-item-sku-master` |
| `RolePermission` satırları (`GrantSource = Module`, `SourceModuleCode = product-item-sku-master`) | Mongo `rolePermissions` | FU32 çapraz geçişi yazar; rol yaratılmaz |
| Denetim satırları | Mongo `authAuditLogs` + Platform merkezi günlük (en iyi çaba) | FU32 çapraz geçişinin `fu32-x-` kimlikleri (FU32 rev 5.2 :248, AC-7 :1177); yeni önek yok |

**Yazma komutu yok.** Yeni CQRS komutu, işleyici, uç ya da ekran yoktur. Yazma, hak eşitlemesinin sistem yolundadır (FU32 düzeneği).

## Entity Fields

Yeni varlık ya da alan yok. Kullanılan alanlar: `Permission` (`Key`, `Module`, `Scope`, `Action`, `IsDeleted`), `Role` (`Name`,
`IsSystem`, `TenantId`), `RolePermission` (`RoleId`, `PermissionId`, `TenantId`, `GrantSource`, `SourceModuleCode`, `AssignedAt`),
`AuthAuditLog`.

## Repo Scope

Kök: `services/Diten.AuthService/`. Dilim dışında hiçbir dosya değişmez (AC-24). **Teslim kaydı kuralı (rev 1.1, F-4):** dilimin teslim
kaydı (`docs/records/**`) kapsam ölçümüne girmez; AC-6 ve AC-24'ün ölçümü `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'`
komutudur ve kayıt dosyası bu dışlamayla aynı dalda durabilir.

**DL-1 — K-16 (FU32'den bağımsız):**

- `services/Diten.AuthService/src/Diten.AuthService.Domain/Authorization/DefaultRolePermissionTemplate.cs` — **yalnız** `:167`'den sonra
  bir yorum satırı (`// MOD-0018-FU35 DL-1 (MOD-0290-FU07 K-16): …`) ve `"mdm.product-identifiers.read",`. `ViewerAutoGrantExcludedPermissions`
  (`:184-190`, 2 öğe), `SelectFor` (`:197-238`) ve başka hiçbir satır değişmez.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/DefaultRolePermissionTemplateTests.cs` — (i) kesin liste
  iddiası (`Viewer_baseline_excludes_exact_Product_Item_Sku_Master_entitlement_permissions` `:186`, liste `:291-340`) yeni anahtarı alır;
  (ii) iki sayı iddiası 44 → 45 (`:370`, `:444`; yorum "FU35 DL-1: 44 → 45"); (iii) yeni test: hak yokken varsayılan Viewer ve Admin
  `mdm.product-identifiers.read`'i almaz (emsal `:455`). (i) ve (ii) beklenen değer güncellemesidir (V-1).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/EntitlementPermissionSyncServiceTests.cs` — yeni `FU35_DL1_*`
  vakaları (AC-3…AC-5; emsal BL-592 vakaları `:1952`, `:2042`, `:2102`, `:2121` ve yardımcı `WithItemAndProductMasterKeys`). Var olan
  vakalar değişmez.
- **Değişmeyen (ölçüldü):** `ProductIdentityLifecycleEntitlementGrantProfile.cs` (kapalı küme anahtarı reddetmez; Runtime Constraints),
  `EntitlementPermissionSyncService.cs`, Platform ve MDM dosyaları.

**DL-2 — depo ve giden sevkiyat rolleri (FU32 DL-1 main'de olunca):**

- `services/Diten.AuthService/src/Diten.AuthService.Application/Common/Services/CrossModuleRoleGrantRules.cs` — **yalnız** FU35-1, FU35-2,
  FU35-3 satırları (Authorization Convention). Plan işlevi, FU32 satırları ve dosyanın başka satırı değişmez.
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/Fu35ProductMasterReadCrossGrantTests.cs` — **yeni**; birim
  vakaları üretim kodunu çağırır (`EntitlementPermissionSyncService`, `CrossModuleRoleGrantRules`, `EntitlementSyncConsumer`; AC-11…AC-18).
- `services/Diten.AuthService/tests/Diten.AuthService.Application.Tests/Roles/Fu35ProductMasterReadCrossGrantMongoTests.cs` — **yeni**;
  gerçek Mongo, kendi mongod'u, veritabanı `diten_auth_fu35_itest`, 27017 yasak (emsal FU31 / FU32 Mongo testleri; AC-15).
- FU32'nin test dosyaları (`CrossModuleRoleGrantRulesTests.cs`, `RoleGrantsFu32MongoTests.cs`, `Fu32ExistingTenantGrantRunnerTests.cs`)
  değişmez ve yeşil kalır (AC-18).

**DL-3 — sayım rolleri (FU32 DL-3 main'de olunca):** `CrossModuleRoleGrantRules.cs` FU35-4…FU35-6; iki FU35 test dosyasında sayım vakaları.

**DL-4 — geri çağırma rolleri (FU32 DL-4 main'de olunca):** `CrossModuleRoleGrantRules.cs` FU35-7…FU35-10; iki FU35 test dosyasında vakalar.

**DL-5 — satın alma rolü (FU33 DL-2 main'de olunca):** `CrossModuleRoleGrantRules.cs` FU35-11a / FU35-11b; iki FU35 test dosyasında vakalar.

**DL-6 — yok (rev 1.1, F-7).** `LoadPlanner` satırı K-4'te açık sorudur; dilim, dosya ve test yoktur.

**Var olan kiracılar (DL-2…DL-5, kod değil):** FU32 DL-1 koşucusu (`Fu32ExistingTenantGrantRunner`, ayar `Fu32ExistingTenantGrants:Mode`;
FU32 rev 5.2 :710-732) dilimin Auth sürümü ortamda çalışınca ortam başına önce DryRun, sayım sıfır değilse Apply ile yeniden koşar. Koşu ve
sayım teslim kaydındadır (`docs/records/...`, yer `docs-organization` ile).

**YAPMA:**

- Tohum yok: hiçbir `mdm.*` anahtarı `DataSeeder`, `DefaultRolePermissionTemplate`'in Admin / Viewer şablonuna ya da başka tohuma girmez
  (BL-592 CT kararı). DL-1'in tek satırı bir **dışlama** listesidir, verme değil.
- FU31 / FU32 / FU33 / FU34 dosyalarında FU35 satırları dışında değişiklik yok: FU31 profili, FU31 depo bölümü
  (`EntitlementPermissionSyncService.cs:1024-1589`) ve `WarehouseSyncPoint` (`:1592-1609`); FU32'nin plan işlevi / çapraz geçişi / koşucusu /
  satırları; FU33'ün iki profili; FU34'ün profili. FU33 / FU34 profillerine başka modül anahtarı eklenmez (FU34 YY-2 :95-96).
- Platform (`services/Diten.Platform/**`) ve MDM (`services/Diten.MdmService/**`) dosyası yok; K-2 başka karar verirse ayrı iş.
- `ViewerAutoGrantExcludedPermissions`'a anahtar eklenmez; çapraz kural Viewer'a ya da Admin'e satır vermez.
- Yeni rol yaratılmaz; rolsüz kiracıya satır yazılmaz; `userRoles`'a yazılmaz.
- `ocelot.json`, `.antigravity/**`, kayıt satırı (K-1 sözü olmadan) yok.

## Protected Paths

- `.antigravity/**`, `AGENTS.md`, `CLAUDE.md` — kullanıcı onayı olmadan değişmez.
- `gateway/Diten.ApiGateway/ocelot.json` — yalnız `integration-agent`.
- `execution/registries/module-id-registry.md` — K-1 sözü olmadan yazılmaz.
- `execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv` — yalnız araçla, ekleme olarak.
- `services/Diten.MdmService/**`, `services/Diten.Platform/**`, `services/Diten.InventoryService/**`, `services/Diten.ProcurementService/**`,
  `services/Diten.SupplyChainService/**`, `services/Diten.ManufacturingService/**` — başka modülün; XMC-001.
- FU31 dosyaları (`PutawayPickingPackingEntitlementGrantProfile.cs` ve testleri, `WarehouseRoleNameL10nGuardTests.cs`), FU32 / FU33 / FU34
  dosyaları (FU35 satırları hariç), `ProductIdentityLifecycleEntitlementGrantProfile.cs`.
- Paketler: MOD-0018-FU31…FU34, MOD-0290-FU06…FU08.
- `docs/records/**` — commit'ten sonra değişmez.

## Dependencies

| Bağımlılık | Dilim | Durum (main `de4e93f3b`; paketler CT dalı `55b2faeab`) |
|---|---|---|
| Paket onayı (CT-APR-02, «onayla», CT-APR-01) | Hepsi | Yok |
| MOD-0290-FU07 K-16 sahip izni (XMC-001) | DL-1 | **Var** (`docs/records/decisions/2026-11/mdm-fu07-auth-viewer-xmc001-owner-decision-01.md`, main) |
| MDM FU07 DL-2 manifesti `mdm.product-identifiers.read`'i bildirir | DL-1'in **etkisi** (kod değil) ve AC-9 (ii) | Yok: anahtar yalnız sabit (`ProductIdentifiersModels.cs:25-27`, main), manifestte yok. FU07 kapısı (FU07 pack :104, :174, :352) bu pakette şöyle okunur (rev 1.1, F-1): "dağıtılmış ve doğrulanmış" = pilot ve canlı Auth yapısında DL-1 commit'inin bulunduğu sürüm ya da imaj kaydıyla gösterilir (AC-9 (i)); anlamlı Viewer ölçümü pilotta, FU07 DL-2 manifesti pilota girdikten sonra ve canlı manifestten önce yapılır (AC-9 (ii)). FU07 metni MDM'nindir ve değişmez; bu okuma AC-8 bildirimiyle MDM kulesine gider |
| MOD-0290-FU06 DL-1: manifest `mdm.product-master.read`'i bildirir | DL-2…DL-5 | **Var** (`ProductItemSkuMasterManifestProvider.cs:52`, `:121`; `ca654fa79`); ortamlarda yayın durumu ölçülmedi |
| FU32 DL-1 main'de (`CrossModuleRoleGrantRules`, çapraz geçiş, `RevokeModuleAsync` genişlemesi, koşucu) | DL-2…DL-5 | Yok. FU32 rev 5.2 (sha256 `d53a023e…`) onay satırı CT dalında (`approvals.tsv:173`), birleşme bekliyor |
| FU32 DL-3 main'de (sayım rolleri) | DL-3 | Yok (FU32 DL-3 kapıları açık) |
| FU32 DL-4 main'de (geri çağırma rolleri) | DL-4 | Yok |
| FU33 DL-2 main'de (`ProcurementManager`) | DL-5 | Yok. FU33 rev 1.1 (sha256 `8c42a907…`) onay satırı CT dalında (`approvals.tsv:176`) |
| FU34 DL-1 main'de (`LoadPlanner`) | Yalnız K-4 = evet olursa (sonraki revizyon) | Yok. FU34 rev 1.1 (sha256 `67d12298…`) onay satırı CT dalında (`approvals.tsv:174`) |
| Platform → Auth katalog eşitlemesi ortamda çalışıyor (Q354) | Pilot / canlı kabul (AC-9 (ii), AC-19) | Ortam ayarı; ölçülmedi |
| Pilot test kiracısı (AC-9 (ii)) | DL-1 pilot ölçümü | Gerekirse **pilot ortam sahibi** yaratır, yalnız onun sözüyle; adı ve sözü teslim kaydında. Canlıda kiracı yaratılmaz |
| Platform güvenilir kapsam listesinde FU07 anahtarları | FU07'nin Enforced kiracıda çalışması (bu paketin kodu değil) | Yok; K-2 (bilgi — bu paketin kapsamını etkilemez) |

## Runtime Constraints

**K-16 ölçümü (DL-1; Auth kodu dal = main).**

1. **Ürün profili anahtarı reddetmez.** `ValidateExactDeclaredPermissionSet` (`ProductIdentityLifecycleEntitlementGrantProfile.cs:284-359`)
   anahtarları yalnız şu ailelerle karşılaştırır: yaşam döngüsü önekleri (`:408-428`: `global-products`, `gskus`, `lskus`, `finished-goods`,
   `product-definition-revisions`), stok davranışı, temel, insan dışı, çapraz bağımlılık (boş, `:176-177`), `mdm.items.` (`:297-298`) ve
   `mdm.product-master.` (`:299-300`); bilinmeyen sayılan yalnız `product-definition-revisions` ve `mdm.brands.` (`:335-338`). `mdm.product-identifiers.*`
   ve `mdm.gs1-company-prefixes.manage` hiçbirine girmez: reddedilmez, sayıma (`:301-305`, `:339-343`) girmez. Tanım denetimi de yalnız aynı
   aileleri gezer (`:368-374`). Öteki iki ürün profili yalnız kendi önekini süzer (`ProductAbbreviationEntitlementGrantProfile.cs:67-78`,
   `ProductLegalEntityScopeEntitlementGrantProfile.cs:62-73`). **Sonuç: DL-1 profili genişletmez; FU07'nin manifest adımı rol eşitlemesini
   kırmaz.** Bildirilen anahtar ürün eşitlemesinde genel kümeye düşer (`EntitlementPermissionSyncService.cs:703-710`): Admin dördünü,
   Viewer yalnız `.read`'i alır (`:749-769`); adanmış ürün rolleri almaz (`DedicatedRoles` `:179-237`). Bu kapalılık yokluğu AC-4 ile
   korunur (gelecekte biri aileyi kapalı kümeye alırsa FU07 manifesti eşitlemeyi durdurur; test kızarır).
2. **Ürün modülünün yolu "katalog = beyan" ister.** `GrantModuleWithKeysAsync` ürün profilinde beyanı etkin modül kataloguna eşit ister
   (`:291-313`). Anahtar Platform kataloğundan geldiği için beyanla birlikte gelir; "bildirilmemiş" = "katalogda yok" (BL-592 testi `:2036-2055`
   yorumu). AC-4 bu durumu (hiç kimse almaz, ret yok) ölçer.
3. **Liste neyi değiştirir.** `EntitlementOnlyViewerPermissions` yalnız varsayılan şablonda okunur (`DefaultRolePermissionTemplate.cs:229-235`),
   şablon da yalnız rolü yaratan çağrıda uygulanır (`DefaultRoleProvisioningRule.cs:27`). Hak eşitlemesinin Viewer dalları listeyi okumaz
   (`EntitlementPermissionSyncService.cs:667-671`, `:759-769`; yalnız `ViewerAutoGrantExcludedPermissions`). Yani DL-1: (a) yeni kiracının
   Viewer'ı anahtarı hak olmadan almaz; (b) hakkı olan kiracının Viewer'ı MDM bildirince alır; (c) var olan kiracıların rolleri değişmez
   (yazma yok). Bugün anahtar hiçbir manifestte yok; sızıntı henüz olmadı, DL-1 önleyicidir.
4. **Platform listesi K-16 için gerekmez.** K-16 bir Auth listesidir; Platform'a dokunmaz. Ama FU07'nin kendi kapıları için ölçüm şudur
   (main): tanımlayıcı listesi ve ayrıntısı FG / LSKU hedefinde `ScopeAsync(ProductIdentifierPermissions.Read)` çağırır
   (`GetProductIdentifierListHandler.cs:24`, `:48`; `GetProductIdentifierByIdHandler.cs:18`, `:25`); atama, emekli, geri çekme `.assign` /
   `.retire` ile (`AssignProductIdentifierHandler.cs:30`, `:54`; `RetireProductIdentifierHandler.cs:25`, `:39`; `WithdrawProductIdentifierHandler.cs:24`,
   `:38`). Kapsam muhafızı yalnız `Enforced` kiracıda Platform'a gider (`GetGlobalProductsHandler.cs:191-204`). Platform çifti ancak
   `FirstConsumerPermissions`'taysa kabul eder (`TrustedLegalEntityScopeCredentialAuthenticator.cs:35-56`, `:97-101`; liste 38, `:15`);
   değilse 403 `LEGAL_ENTITY_SCOPE_FORBIDDEN` (`TrustedLegalEntityScopeRequestExecutor.cs:68-71`). `mdm.product-identifiers.*` listede yok
   (Platform'da 0 eşleşme). Liste ekranında sonuç sessizdir: kapsam alınamayınca FG / LSKU satırları gizlenir (`ProductIdentifiersModels.cs:272-279`,
   `:290-293`). **Bu bir FU07 / Platform bulgusudur, bu paketin kodu değildir:** üç anahtar (38 → 41) ve ortam çifti gerekir; K-2.

**Çapraz satır yöntemi (DL-2…DL-5; FU32 rev 5.2 sözleşmesi).** Satır yalnız sağlayıcı (`product-item-sku-master`) **ve** tüketici modül
kesin okumada varken, rol `IsSystem = true` iken ve anahtar sağlayıcının etkin kataloğunda iken durur; rol yaratılmaz; Viewer'a hiçbir şey
verilmez (FU32 :163-165, Validation Rules :964-966, :971). Eksik satır eklenir; kuralın artık tutmadığı satır önce kayıtla silinir. Tetikleyiciler
FU32 DL-1'indir: iki toplu eşitlemenin sonu ve tüketicinin `Grant` dalı (FU32 :303-312), koşucu (FU32 :710-732).

**FU31 eşitlemesi çapraz satırı silmez (ölçüldü, main = dal).** Depo yolu yalnız `GrantSource = Module` **ve** `SourceModuleCode =
putaway-picking-packing` satırlarını bayat sayar ve siler (`EntitlementPermissionSyncService.cs:1200` → `IsSourceGrant` `:1540-1542`;
hak düşüşü `RevokeSourceGrantsAsync` `:1133-1141`). FU35 satırının kaynak kodu `product-item-sku-master`'dır: FU31'in her koşusu ona
dokunmaz. FU31'in kapalı kümesi (`PutawayPickingPackingEntitlementGrantProfile.cs:129-147`) yalnız depo modülünün **beyanını** doğrular; ürün
modülünün anahtarını görmez. Çatışma yok; AC-14 bunu ölçer.

**Geri alma yolu (FU32 DL-1'e bağlı).** Bugün `RevokeModuleAsync("product-item-sku-master")` ürün dalında yalnız Admin, Viewer ve adanmış
ürün rollerini gezer (`:453-477`, silme döngüsü `:479-495`); depo rollerindeki `product-item-sku-master` satırını silmez. Bayat geçiş depo rollerini gezer
(`ReconciliationRoleNames` `:99-117`, döngü `:622`) ve bayat kodu `RevokeModuleAsync`'e verir (`:642`). FU32 DL-1 `RevokeModuleAsync`'i
"sağlayıcı ya da tüketici kodunda kural satırlarını önce kayıtla siler" diye genişletir (FU32 :303-306); FU35 satırlarının geri alınması buna
dayanır. FU32'nin sağlayıcıları bugün özel profil değildir (`crm`, `barcode-rfid`, `inventory-ledger`); ürün modülü özel profildir ve depo
tüketicisi `:447-451`'de erken döner. AC-13 iki dalı da ölçer; FU32 kodu bu iki dalda satırı silmiyorsa DL-2 durur ve sorar (FU32 dar
revizyonu, bu paket FU32 kodunu değiştirmez).

**Aynı satırı iki kural verirse (DL-5).** `ProcurementManager`'ı iki profil yaratır (`procurement-requisition-po`, `procurement-sourcing`; FU33 :131-132).
İki kural (FU35-11a, FU35-11b) aynı `(RoleId, PermissionId, TenantId)` satırını ister; benzersiz dizin tek satıra izin verir. Gerekli anlam
"birleşim": kurallardan biri tuttukça satır kalır. FU32 plan işlevinin bunu yapıp yapmadığı kod yazılmadan ölçülemez; DL-5 başında ölçülür,
yapmıyorsa DL-5 durur ve sorar (AC-22).

**Var olan kiracılar.** DL-1 yazmaz (yukarıda 3 (c)). DL-2…DL-5: satır, iki hakkı zaten tutan kiracıda sonraki kesin hak olayında ya da
toplu eşitlemede gelir; beklemeden ulaşmak için FU32 koşucusu yeniden koşar (Repo Scope). Koşucunun Apply'ı yalnız çapraz geçişi çağırır
(FU32 :725-730); FU32 metni koşucunun yazdığı satırları "C-1…C-13'ten main'de olanlar" diye adlandırır (FU32 :731-732). **CT okuması:**
koşucu tablonun plan işlevini çağırdığı için (FU32 :722-723) FU35 satırlarını da uygular; FU32 satırları için ikinci Apply sıfır yazmadır.
Kod satırları C-n kimlikleriyle süzüyorsa DL-2 durur ve sorar (AC-17). Erişim kaybı yoktur.

**Token bayatlığı.** Yeni satır kullanıcı tokenına sonraki tokenda girer (en çok 120 dakika; FU32 K-10 (a) emsali).

**Fiziksel silme (rev 1.1, F-6).** FU32'nin fiziksel silme istisnası adla sınırlıdır ("C-1…C-13'ün hepsi", "İstisna yalnız bu yollar
içindir", FU32 :648-651). FU35 satırları bu istisnaya kendiliğinden girmez; genişletme açık karar **K-7**'dir ve DL-2'den önce sahibin sözünü
ister. «Onayla» sözü K-7'yi kapsamaz. K-7 (a) seçilirse FU35 satırları FU32'nin aynı kuralıyla silinir (önce `IRoleAuditRecorder` satırı,
sonra fiziksel silme); seçilmezse DL-2…DL-5 başlamaz.

**Kiracı yalıtımı.** Bütün okuma ve yazmalar çağrının `tenantId`'siyle (FU32 :643-646); bu paket uç açmaz.

## Layout & Shell Contract

`shell: none`. Yeni `.cshtml` sayfası yok; yazılacak `Layout = "..."` satırı yok; mevcut görünüm değişmez.

## Backend File Convention

CQRS komut / sorgu / işleyici / doğrulayıcı yoktur (yeni yazma komutu yok). Golden Reference klasör yapısı uygulanmaz; emsal FU31 / FU32:
saf statik tablolar `Application/Common/Services/`, testler `tests/Diten.AuthService.Application.Tests/Roles/`.

## Frontend File Contract

Değişen ön yüz dosyası yok. **Yerelleştirme:** kullanıcıya görünen yeni metin yoktur. Rol adları ve açıklamaları sahiplerinin paketlerindedir
(FU31, FU32, FU33, FU34); `mdm.product-master.read` ve `mdm.product-identifiers.read` için görünen izin adları MDM manifestinindir. Bu yüzden
yedi dil işi yoktur; bir dilim görünen metin eklemek zorunda kalırsa durur ve sorar.

## Validation Rules

| Kural | Nerede | Sonuç |
|---|---|---|
| DL-1 listesi tam 45 öğe; ek tek öğe `mdm.product-identifiers.read` | `DefaultRolePermissionTemplateTests` kesin liste ve sayı | Fazla ya da eksik öğe test kırmızı |
| `ViewerAutoGrantExcludedPermissions` tam 2 öğe, değişmez | Aynı testler (`:442-446`) | Değişirse kırmızı |
| FU35 satırı: sağlayıcı `product-item-sku-master`, tek anahtar `mdm.product-master.read`, tüketici ve rol Authorization Convention tablosundaki gibi | `Fu35ProductMasterReadCrossGrantTests` tablo eşitliği | Başka anahtar, başka rol ya da Viewer / Admin satırı kırmızı |
| İki hak şartı | FU32 plan işlevi | Biri yoksa satır yok |
| Rol `IsSystem = true`; aynı adlı sistem dışı role yazılmaz | FU32 plan işlevi | Sistem dışı role satır yok |
| Anahtar etkin katalogda değilse hata yok, satır yok | FU32 kesişimi | Ret yok |
| Kiracı: her okuma ve yazma çağıranın `tenantId`'siyle | FU32 düzeneği | Kiracılar arası satır yok |
| İnsan rolüne verilemeyen anahtar verilmez | `DefaultRolePermissionTemplate.CanBeGrantedToHumanRole` (`:262`) | `mdm.product-master.read` bu sınıfta değil |

## Failure Path to Verify

- **Mükerrer:** aynı olay ikinci kez (yeni EventId) → yeni satır ve yeni denetim satırı yok (FU32 deterministik kimlik). Eşzamanlı iki koşu →
  benzersiz dizin ikinci eklemeyi `DuplicateRolePermissionException` ile yutar.
- **Eksik:** `mdm.product-master.read` ortamın Auth kataloğunda yok (FU06 yayını yok ya da Q354) → hata yok, satır yok; katalog gelince sonraki
  eşitleme ekler. DL-1: anahtar bildirilmemiş → kimse almaz, eşitleme reddedilmez (AC-4).
- **Tek hak:** ürün modülü var, depo yok (ya da tersi) → satır yok; biri düşünce satır önce kayıtla silinir (AC-12, AC-13).
- **Yetkisiz:** yeni uç yok. Rol kişiye atanmadıkça kimse izni almaz; `userRoles` yazılmaz.
- **Ad çakışması:** kiracının kendi `WarehouseOperator` rolü (`IsSystem = false`) → satır yazılmaz.
- **Elle atanmış satır:** aynı rol ve anahtarın `Manual` satırı varsa ekleme yutulur, geri almada `Manual` satır kalır (FU32 kuralı).
- **Kesin olmayan okuma:** yazma yok, olay yeniden denenir.
- **Kiracılar arası:** A'nın eşitlemesi B'ye dokunmaz (AC-15).

## Authorization Convention

**DL-1.** `mdm.product-identifiers.read` yalnız hak gerektiren Viewer okuma kümesine girer. Kim ne alır (FU07 DL-2 manifesti bildirdikten sonra,
ürün modülü hakkı olan kiracı): Admin bildirilen dört anahtarın tamamı, Viewer yalnız `.read`, adanmış ürün rolleri hiçbiri (FU07 §14'ün
`ProductDataSteward` sütunu ayrı karardır, K-6). Hakkı olmayan kiracı: kimse.

**FU35 satırları (`CrossModuleRoleGrantRules`; hepsi sağlayıcı `product-item-sku-master`, tek anahtar `mdm.product-master.read`):**

| Kural | Tüketici modül (kesin okuma) | Rol | Aile (sahip sözü) | Rolün dayanağı | Rolün servisi ürün ana verisini bugün çağırıyor mu (main) | Dilim |
|---|---|---|---|---|---|---|
| FU35-1 | `putaway-picking-packing` | `WarehouseSupervisor` | stok + sevkiyat | FU31 (`PutawayPickingPackingEntitlementGrantProfile.cs:57`) | Evet (Inventory; yerleştirme, tahsis) | DL-2 |
| FU35-2 | `putaway-picking-packing` | `ShippingPlanner` | sevkiyat | FU31 (`:58`) | Evet (giden sevkiyat tahsisi) | DL-2 |
| FU35-3 | `putaway-picking-packing` | `WarehouseOperator` | stok | FU31 (`:59`) | Evet (yerleştirme) | DL-2 |
| FU35-4 | `cycle-counting` | `CycleCounter` | stok | FU32 DL-3 (FU32 :1129) | Evet (sayım) | DL-3 |
| FU35-5 | `cycle-counting` | `CycleCountSupervisor` | stok | FU32 DL-3 (:1130) | Evet | DL-3 |
| FU35-6 | `cycle-counting` | `CycleCountApprover` | stok | FU32 DL-3 (:1131) | Evet | DL-3 |
| FU35-7 | `recall-readiness` | `RecallQualityLead` | stok (CT okuması, V-4) | FU32 DL-4 (:1132) | Evet (geri çağırma kanıtı ve izi) | DL-4 |
| FU35-8 | `recall-readiness` | `RecallStockOperator` | stok | FU32 DL-4 (:1133) | Evet | DL-4 |
| FU35-9 | `recall-readiness` | `RecallCustomerService` | stok (V-4) | FU32 DL-4 (:1134) | Evet | DL-4 |
| FU35-10 | `recall-readiness` | `RecallQualitySystemAdmin` | stok (V-4) | FU32 DL-4 (:1135) | Evet | DL-4 |
| FU35-11a | `procurement-requisition-po` | `ProcurementManager` | satın alma | FU33 DL-2 (FU33 :131) | **Hayır** (Permissive tohum; en az yetki notu aşağıda) | DL-5 |
| FU35-11b | `procurement-sourcing` | `ProcurementManager` | satın alma | FU33 DL-2 (FU33 :132) | **Hayır** (aynı) | DL-5 |
| (yok) | — | reçete / BOM rolü | reçete | Rol yok (`docs/records/analysis/roles/2026-10-09-canli-rol-onerisi.md:173` R8 "modül henüz yok"; `BomController.cs:21` var) | Manufacturing `Permissive` | K-3 |

**Satın alma ve en az yetki (rev 1.1, F-7).** `ProcurementManager` kapsamda kalır, çünkü sahip "satın alma"yı adıyla söyledi. Ölçüm (main):
Procurement bugün ürün ana verisini çağırmaz, doğrulayıcı `Permissive`'tir (`Diten.ProcurementService.Persistence/DependencyInjection.cs:70-72`).
Satır salt okumadır ve iki hak şartıyla sınırlıdır; Procurement çağırmaya başladığı gün rol hazırdır.

**Satır almayan roller:** `LoadPlanner` (rev 1.0'ın FU35-12'si; K-4 açık soru, CT önerisi "şimdilik hayır"); `RecallManagementViewer` (FU32
:1056 "C kuralı almaz", kayıt 02 madde 4; V-4); Admin ve Viewer (çapraz kural onlara
satır vermez; ürün hakkıyla bugünkü yoldan alırlar); FU07 `mdm.product-identifiers.read` hiçbir operasyonel role verilmez (K-6).

**Kapsam sınırı:** satırlar kiracı rolüne, `Scope = Tenant` anahtardır; yeni anahtar yaratılmaz (`permission-key-standard`).

**CT okumaları («onayla» ile kesinleşir; onay kartında bilgi satırı):**

- **V-1.** DL-1'in `DefaultRolePermissionTemplateTests.cs` `:291-340`, `:370`, `:444` güncellemeleri beklenen değer güncellemesidir
  (FU32 rev 4.2'nin `:338`, `:368` emsali); FU31 ya da FU32 dokunuşu sayılmaz.
- **V-2.** FU32'nin `CrossModuleRoleGrantRules.cs` dosyasına satır eklemek FU32 düzeneğini değiştirmez; FU32 "tek yöntem" ilkesidir (FU32 :161-165).
  Sahip "bu FU32 dokunuşudur" derse DL-2…DL-5 FU32'nin dar revizyonunu bekler.
- **V-3.** FU35 satırları FU33 / FU34 profil dosyalarına girmez (FU34 YY-2 :95-96 **şablon** kuralıdır). Rev 1.1 ile `LoadPlanner` satırı
  kapsam dışıdır (K-4); YY-2 ile çatışma sahip "evet" demedikçe doğmaz.
- **V-4.** "Stok" ailesi sayım ve geri çağırma rollerini kapsar (ikisi de Inventory modülü, ikisi de ürün ana verisini çağıranın tokenıyla
  okur); `RecallManagementViewer` FU32'nin kendi kararıyla dışarıda kalır.

**SAP / Oracle karşılaştırması (genel ürün bilgisi, doğrulanmadı).** SAP: malzeme ana verisi görüntüleme yetkisi (MM03, `M_MATE_*` nesneleri)
standart depo, satın alma ve üretim rollerinin parçasıdır. Oracle Fusion: "item inquiry" görevi Warehouse Manager, Buyer ve Production
Supervisor iş rollerinin içindedir. İkisinde de ürün okuması operasyonel rolün varsayılanıdır; bu paketin satırları aynı yöndedir, ek olarak iki
hak şartıyla daraltılmıştır.

## Gateway / API Routing Decision

Gerekmez. Yeni uç yok. Canlı kabul var olan rotaları kullanır: ürün ana verisi `/api/product-master/*` (Inventory'nin `ProductMasterBaseUrl`'i,
`Diten.InventoryService.Api/appsettings.json:31`). Bu paket `ocelot.json`'a yazmaz.

## Acceptance Criteria

Ürün davranışı maddelerinin sabotajı **üretim kodunda** yapılır ve teslim kaydında "boz, kırmızı, geri koy, yeşil" biçiminde gösterilir;
testler üretim kodunu çağırır (`DefaultRolePermissionTemplate`, `EntitlementPermissionSyncService`, `CrossModuleRoleGrantRules`,
`EntitlementSyncConsumer`, FU32 koşucusu). Beklenen kümeler yalnız Authorization Convention tablosundan gelir. Süreç maddeleri "Sabotaj (süreç)" yazar.
**Ulaşılabilirlik kuralı (rev 1.1, F-2 yeniden denetimi).** Her sabotaj, testin gerçekten geçtiği kod yolundadır. DL-2…DL-5 sabotajlarından bugün
kodda olmayan FU32 / FU33 düzeneğine düşenler (AC-12, AC-13, AC-15, AC-16, AC-17, AC-20 / AC-21 kopya kaynak şartı, AC-22) **dilim başında
ölçülür:** hedef satır kodda adıyla bulunur ve testin o satırdan geçtiği bir kez gösterilir (ör. kırılma noktası ya da geçici günlük, teslim
kaydında); bulunamazsa ya da yol geçilmiyorsa dilim durur ve sorar.

**DL-1**

- [ ] AC-1 (zorunlu) — Varsayılan şablon: katalogda `mdm.product-identifiers.read` (`Module = product-item-sku-master`, `Scope = Tenant`,
  eylem `read`) varken `SelectFor("Viewer", …)` ve `SelectFor("Admin", …)` onu döndürmez; `mdm.legal-entities.read` döner (emsal `:455`).
  Sabotaj: anahtar listeden çıkarılınca Viewer vakası kırmızı.
- [ ] AC-2 (zorunlu) — Liste kesinliği: kesin liste iddiası 45 öğe, sayı iddiaları 45, `ViewerAutoGrantExcludedPermissions` 2 öğe.
  Sabotaj: listeye ikinci bir anahtar (ör. `mdm.product-identifiers.assign`) eklenince ya da anahtar `ViewerAutoGrantExcludedPermissions`'a da
  eklenince kırmızı (ikincisi AC-3'ü de kızartır).
- [ ] AC-3 (zorunlu) — Hakla verme: ürün modülü `mdm.product-identifiers.read`, `.assign`, `.retire`, `mdm.gs1-company-prefixes.manage`'i
  temel ve yaşam döngüsü anahtarlarıyla birlikte bildirir, katalog aynı → `GrantModuleWithKeysAsync` reddetmez; Admin dördünü, Viewer yalnız
  `.read`'i alır; üç adanmış ürün rolü dördünden hiçbirini almaz. Sabotaj (rev 1.1, F-2): ürün profili Viewer planına
  (`EntitlementPermissionSyncService.cs:759-769`) `!EntitlementOnlyViewerPermissions.Contains` eklenince Viewer `.read`'i almaz → kırmızı. Not:
  bu sabotaj `mdm.items.read`, `mdm.product-master.read` ve listedeki öteki okuma anahtarlarını da Viewer'dan düşürür; iddia yalnız
  `mdm.product-identifiers.read` için yazılır, öteki kırmızılar beklenen yan etkidir. `SelectForRole` (`:667-671`) sabotajı burada geçersizdir:
  ürün modülü `GrantPermissionsToRolesAsync`'te `:371-374` ile `ReconcileSpecialProfilesAsync`'e gider (`:389-399`), genel döngüye (`:402-410`) ulaşmaz.
- [ ] AC-4 (zorunlu) — Kapalı küme yokluğu ve bildirilmemiş anahtar: (i) AC-3'teki dört anahtarlı beyan `ValidateExactDeclaredPermissionSet`'ten geçer (rev 1.1, F-5);
  (ii) anahtar katalogda ve beyanda yok → kimse almaz, eşitleme reddedilmez, öteki anahtarlar bugünkü gibi (emsal `:2042`). Sabotaj:
  `ProductIdentityLifecycleEntitlementGrantProfile.cs:335-338` bilinmeyen birleşimine `mdm.product-identifiers.` öneki eklenince (i) kırmızı.
- [ ] AC-5 (zorunlu) — Hakkı olmayan kiracı: `SyncTenantModulesAsync` ürün modülü olmadan (yalnız başka bir modülle) koşar → anahtarın satırı
  yok (emsal `:2121`). Sabotaj: `ModulePermissionResolver.cs:99-103` modül süzgecinden `p.Module` eşitliği kaldırılınca kırmızı.
- [ ] AC-6 (zorunlu) — Yazma yok: DL-1 eşitleme, koşucu ya da tohum yolu eklemez; var olan rollere satır yazılmaz (`git diff --name-only <taban>...HEAD -- .
  ':(exclude)docs/records'` DL-1'de yalnız Repo Scope DL-1'in üç dosyası; teslim kaydı dışlanır, rev 1.1 F-4; AC-24). Sabotaj (süreç): `DataSeeder`'a anahtar ekleyen bir dal farkta görünür ve kabul durur.
- [ ] AC-7 (zorunlu) — Gerileme: FU31, FU32 DL-0, BL-592 ve ürün profili testleri (V-1'in üç beklenen değeri dışında) değişmeden yeşil;
  tam AuthService takımı taban karşılaştırmasıyla. Sabotaj: `SelectForRole` Viewer dalından (`EntitlementPermissionSyncService.cs:667-671`)
  `ViewerAutoGrantExcludedPermissions` dışlaması kaldırılınca `FU32_DL0_AC30_ii_crm_entitlement_sync_never_gives_the_ship_to_read_to_the_Viewer`
  (`EntitlementPermissionSyncServiceTests.cs:3032`) kırmızı: `crm` özel profil değildir, genel döngüden (`:402-434`) `SelectForRole`'e ulaşır
  (rev 1.1: rev 1.0'daki "FU31 testi" ulaşılan yolu adlandırmıyordu).
- [ ] AC-8 (zorunlu, süreç) — FU07 bağlantısı: teslim kaydı DL-1 commit'ini ve FU07 K-16 / AC-19 metnini (FU07 pack :104, :352) adlandırır; CT · Destek
  üzerinden MDM kulesine "K-16 Auth'ta bitti, canlı yayın bekleniyor" bildirimi gider. Sabotaj (süreç): bildirim kaydı yoksa kabul durur.
- [ ] AC-9 (zorunlu, E4; rev 1.1, F-1) — (i) **Dağıtım kanıtı:** pilot ve canlıda çalışan Auth yapısının DL-1 commit'ini içerdiği sürüm ya da
  imaj kaydıyla gösterilir (yapı kimliği, commit, tarih ve ölçeni adlandıran satır); bu kayıt FU07 DL-2 manifestinin pilota girmesinden önce
  teslim kaydındadır. (ii) **Anlamlı Viewer ölçümü yalnız pilotta:** FU07 DL-2 manifesti pilota girdikten sonra ve canlı manifestten önce,
  Gateway 5000 üzerinden: ürün modülü hakkı olan bir pilot kiracının Viewer'ı `mdm.product-identifiers.read`'i tutar; hakkı olmayan ve anahtar
  pilot kataloğuna girdikten sonra yaratılmış bir kiracının Viewer'ı tutmaz. Böyle bir kiracı yoksa **pilot ortam sahibi** onu yalnız kendi
  sözüyle yaratır (ad ve söz teslim kaydında). **Canlıda kiracı yaratılmaz;** canlıda yalnız (i) yapılır. Sabotaj: — (E4 gözlem; (ii)
  yanlışlanabilir: DL-1'siz bir yapıda hakkı olmayan yeni kiracının Viewer'ı anahtarı tutar; ürün sabotajları AC-1…AC-5).

**DL-2**

- [ ] AC-10 (zorunlu, süreç) — Kapı: DL-2 tabanında `CrossModuleRoleGrantRules.cs`, `ReconcileCrossModuleGrantsAsync` ve `Fu32ExistingTenantGrantRunner`
  vardır (`git grep` çıktısı teslim kaydında). Sabotaj (süreç): ölçüm FU32 DL-1 öncesi tabanda koşulunca "başlamaz".
- [ ] AC-11 (zorunlu) — Satırlar: kesin okumada `product-item-sku-master` ve `putaway-picking-packing`, katalogda `mdm.product-master.read`
  (`Module = product-item-sku-master`) → üç depo rolü bu anahtarı tam bir satırla, `GrantSource = Module`, `SourceModuleCode = product-item-sku-master`
  ile alır; Admin, Viewer ve FU31 satırları değişmez; başka rol satır almaz. Sabotaj: tablodan FU35-2 çıkarılınca `ShippingPlanner` vakası kırmızı.
- [ ] AC-12 (zorunlu) — İki hak: (i) ürün modülü kesin listede yok → satır yok; (ii) depo modülü yok → satır yok; (iii) anahtar katalogda yok →
  satır yok, hata yok. Sabotaj: FU32 plan işlevinin sağlayıcı hakkı şartı kaldırılınca (i) kırmızı.
- [ ] AC-13 (zorunlu) — Geri alma: (i) `RevokeModuleAsync("product-item-sku-master")` (ürün dalı) → üç satır önce kayıtla silinir, depo rollerinin FU31
  satırları kalır, Admin / Viewer ürün satırları bugünkü gibi silinir; (ii) `RevokeModuleAsync("putaway-picking-packing")` (depo dalı, `:447-451`) →
  üç satır silinir; (iii) bayat geçiş (ürün modülü kesin listede yok) → satırlar silinir; (iv) hak geri gelince satırlar geri gelir. Sabotaj: FU32'nin
  `RevokeModuleAsync` kural satırı silmesi ürün dalında atlanınca (i) kırmızı; depo dalında atlanınca (ii) kırmızı.
- [ ] AC-14 (zorunlu) — FU31 çatışmazlığı: çapraz satırlar varken depo eşitlemesi (`GrantModuleWithKeysAsync("putaway-picking-packing", …)`) iki kez koşar
  → üç satır kalır, yeni denetim satırı yok. Sabotaj: `IsSourceGrant` (`:1540-1542`) `SourceModuleCode` şartını yok sayınca kırmızı.
- [ ] AC-15 (zorunlu) — Gerçek Mongo (`Fu35ProductMasterReadCrossGrantMongoTests`, `diten_auth_fu35_itest`, kendi mongod'u, 27017 yasak; sahte depo bu
  maddeyi kapatmaz, test atlanmaz): AC-11 sayıları, tekrar oynatma (yeni EventId), AC-13 (i) geri al / geri yükle, kiracı yalıtımı (A'nın eşitlemesi
  B'nin aynı adlı rollerine dokunmaz, A'nın satırlarının `TenantId`'si A), aynı adlı sistem dışı rol, sıfır `userRoles`. Sabotaj
  (dilim başında ölçülür): FU32 çapraz geçişinin yazdığı satırın kiracısı (satırı kuran çağrı; FU31 emsali `RolePermission.ModuleGrant(…)`)
  `PlatformSystemTenant.Id` yapılınca yalıtım vakası kırmızı.
- [ ] AC-16 (zorunlu) — Denetim: her ekleme sonrası bir `role_permission_granted` (`RoleAuditEvents.cs:21`), her silmeden önce bir
  `role_permission_revoked` (`:22`); kimlik FU32'nin `fu32-x-` önekli deterministik kimliği; tekrar koşuda yeni satır yok. Sabotaj (dilim başında
  ölçülür): FU32 çapraz geçişinin denetim kimliği her çağrıda yeni `Guid` yapılınca tekrar vakası kırmızı.
- [ ] AC-17 (zorunlu) — Var olan kiracılar: FU32 koşucusunun DryRun planı iki hakkı tutan kiracıda üç FU35 satırını içerir; Apply DryRun planıyla
  aynı satırları yazar; ikinci Apply sıfır yazma; koşucu kodu değişmez. Sabotaj: koşucunun planı kural tablosu yerine sabit bir C-satır
  listesinden okuyacak biçimde değiştirilince FU35 satırları planda olmaz → kırmızı.
- [ ] AC-18 (zorunlu) — Gerileme: FU31 ve FU32 testleri değişmeden yeşil; kapalı yazıcı envanteri
  (`ProductIdentityEntitlementReconciliationCommandContractTests.cs`) değişmeden yeşil (satır eklemek yazıcı çağrısı eklemez). Bir FU32 testi FU35
  satırları yüzünden kızarırsa beklenen değer sessizce değiştirilmez: dilim durur ve sorar. Sabotaj: FU35 satırının anahtarı `mdm.items.read`
  yapılınca AC-11 kırmızı ve envanter testi yeşil kalır (iki ölçümün ayrı şeyi ölçtüğünün kanıtı).
- [ ] AC-19 (zorunlu, E4 canlı) — Gateway 5000 üzerinden, ürün ve depo hakkı olan pilot kiracıda: önce Auth katalogunda `mdm.product-master.read`'in
  varlığı ölçülür (yoksa tur "ortam ayarı" diye durur). Yalnız `WarehouseOperator` atanmış kullanıcı ürün ana verisini okuyan bir depo akışında
  (uç DL-2 iş notunda ölçülür; ör. yerleştirme adayları) 403 almaz; rol kaldırılınca aynı akış ürün okumasında 403 alır. Sabotaj: — (E4 gözlem).

**DL-3 … DL-5**

- [ ] AC-20 (zorunlu) — DL-3 (FU32 DL-3 main'de; kapı AC-10 biçiminde): `cycle-counting` ve ürün modülü varken üç sayım rolü FU35-4…6 satırını alır;
  AC-12, AC-13 (sağlayıcı ve tüketici dalı), AC-15, AC-16, AC-18 karşılıkları. Sabotaj: FU35-5 çıkarılınca `CycleCountSupervisor` vakası kırmızı.
  **AC-14 karşılığı (rev 1.1, F-3):** FU35 satırları varken sayım profil eşitlemesi (FU32 kopya düzeneği `RoleGrantProfileSync`) iki kez koşar →
  FU35 satırları kalır, yeni denetim satırı yok. Sabotaj: `RoleGrantProfileSync`'in silme planındaki kaynak şartı (`SourceModuleCode` = profil
  kodu; FU32 sözleşmesi "Module + profil kodu satırları", FU32 :694-695) yok sayılınca kırmızı. Kod bugün yoktur: şartın yeri dilim başında
  ölçülür.
- [ ] AC-21 (zorunlu) — DL-4 (FU32 DL-4 main'de): dört geri çağırma rolü FU35-7…10 satırını alır; `RecallManagementViewer` hiçbir FU35 satırı almaz;
  aynı karşılıklar. Başta ölçüm: geri çağırma uçlarından hangisinin `IProductMasterClient` çağırdığı ve hangi rol anahtarıyla korunduğu teslim
  kaydına yazılır; bir rol hiçbir ürün okuyan uca ulaşmıyorsa dilim durur ve sorar (daraltma sahibin sözüdür). Sabotaj: tabloya
  `RecallManagementViewer` satırı eklenince kırmızı. **AC-14 karşılığı (rev 1.1, F-3):** geri çağırma profil eşitlemesi
  (`RoleGrantProfileSync`) için AC-20'deki vaka ve sabotajın aynısı; şartın yeri dilim başında ölçülür.
- [ ] AC-22 (zorunlu) — DL-5 (FU33 DL-2 main'de): iki satır tek `RolePermission` satırı üretir; yalnız `procurement-requisition-po` ya da yalnız
  `procurement-sourcing` hakkı olan kiracıda da rol anahtarı alır; biri düşünce satır kalır, ikisi de düşünce önce kayıtla silinir. FU32 plan
  işlevi birleşimi yapmıyorsa (başta ölçülür) dilim durur ve sorar. Sabotaj: FU35-11b çıkarılınca "yalnız sourcing" vakası kırmızı.
- AC-23 — rev 1.1'de kaldırıldı (F-7): `LoadPlanner` satırı K-4'e taşındı; dilim ve kabul maddesi yok. Numara yeniden kullanılmaz.

**Hepsi**

- [ ] AC-24 (zorunlu, süreç) — Kapsam: dilim başına `git diff --name-only <taban>...HEAD -- . ':(exclude)docs/records'` (teslim kaydı
  dışlanır, rev 1.1 F-4) yalnız Repo Scope'taki o dilimin dosyalarını gösterir;
  `services/Diten.Platform`, `services/Diten.MdmService`, `gateway/`, FU31 / FU33 / FU34 profil dosyaları ve `ProductIdentityLifecycleEntitlementGrantProfile.cs`
  listede yok; `CrossModuleRoleGrantRules.cs` farkı yalnız FU35 satırlarıdır. Sabotaj (süreç): listeye bir Platform dosyası eklenmiş dalda
  ölçüm farkı gösterir ve kabul durur.
- [ ] AC-25 (zorunlu, süreç) — Kod kapısı: kod bu paket sürümünün CT-APR-02 incelemesi ve CT-APR-01 onay satırı main'e girdikten sonra yazılır;
  teslim kaydı `python3 scripts/pack_approval.py check <paket>` çıktısını (çıkış 0) ve paket sha256'sını taşır. Sabotaj (süreç): paketin bir
  boşlukla değiştirilmiş kopyasında `check` çıkış 0 vermez.
- [ ] AC-26 (K-5 (a) seçilirse) — DL-1 ve DL-2 kod kabulünden önce security-agent incelemesi teslim kaydında; açık ENGEL yok. Sabotaj (süreç):
  inceleme kaydı yoksa kabul durur.

## Test Expectations

| Alan | Gerekli kanıt |
|---|---|
| Şablon birim (DL-1) | Varsayılan Viewer / Admin, kesin liste, sayı (AC-1, AC-2) |
| Eşitleme birim (DL-1) | Hakla verme, kapalı küme yokluğu, bildirilmemiş, hakkı olmayan kiracı (AC-3…AC-5) |
| Çapraz satır birim (DL-2…DL-5) | Tablo eşitliği, iki hak, geri alma iki dal + bayat, FU31 ve kopya düzenek çatışmazlığı, denetim, koşucu planı, birleşim (DL-5) (AC-11…AC-14, AC-16, AC-17, AC-20…AC-22) |
| Gerçek Mongo | `diten_auth_fu35_itest`, kendi mongod'u, 27017 yasak; tekrar vakaları yeni EventId'li ikinci olaydır (AC-15) |
| Gerileme | FU31, FU32, BL-592, envanter testleri (AC-7, AC-18) |
| Süreç | `pack_approval.py check`; dilim başına `git diff --name-only`; dilim kapı ölçümü (AC-10, AC-24, AC-25) |
| Pilot / canlı | DL-1: pilot ve canlı yapı kanıtı, Viewer ölçümü yalnız pilotta ve FU07 pilot manifestinden sonra (AC-9); DL-2 rol akışı Gateway 5000 (AC-19) |
| Derleme / takımlar | Odaklı Auth testleri, tam AuthService takımı, Auth API Release derlemesi; gerçek sayılar ve önceden bilinen kırmızılar taban karşılaştırmasıyla |

**Kaynak istek eşlemesi:**

| Kaynak | İstek | Bu paketteki karşılığı |
|---|---|---|
| MOD-0290-FU07 K-16, AC-19; sahip izni 2026-11-10 | `mdm.product-identifiers.read` Viewer'a yalnız hakla | DL-1, AC-1…AC-9 |
| Karar kaydı 01 (2026-12-21) | `mdm.product-master.read` stok, satın alma, reçete, sevkiyat rollerine | DL-2…DL-5, K-3 (reçete), K-4 (`LoadPlanner`) |
| BL-592 CT kararı (`product-backlog.md:9204`) | Tohum yok; manifest → katalog → eşitleme | YAPMA; çapraz satır yalnız katalogdaki anahtarı verir |

Kural üretim koduyla ölçülür; her sabotaj üretim kodunu bozar, test sahtesini değil.

## Page Help (UXH-001)

Yeni sayfa yok, sayfa yardımı yok, tur gerekmez.

## Ready-for-dev Checklist

- [x] Golden Reference kararı yazıldı (`none`; gerekçe künye notunda).
- [x] Frontmatter zorunlu alanları dolu; `parent: MOD-0018`, `consumer_module` altı modül (rev 1.1: MOD-0185 K-4 ile çıktı).
- [x] Kimlik ön kontrolü 2026-12-21 (çıkış 0; künye notu); keşif bulguları sınıflandırıldı.
- [x] Layout & Shell Contract: `.cshtml` sayfası yok, yazılacak `Layout` satırı yok.
- [x] Validation Rules, Failure Path (mükerrer, eksik, yetkisiz, eşzamanlılık), Authorization Convention, Gateway kararı.
- [x] Audited Events: yeni yazma komutu yok; çapraz satırların denetimi FU32'nindir.
- [x] Acceptance Criteria kimlikli; ürün maddelerinde üretim kodu sabotajı.
- [x] Rev 1.0 (sha256 `40a479ac…`) için CT-APR-02 bağımsız inceleme: `docs/records/reviews/MOD-0018-FU35/2026-12-21-40a479ac.md`, KOŞULLU
  (2 ORTA, 6 DÜŞÜK); rev 1.1 sekizini kapatır (revizyon notu rev 1.1).
- [ ] Rev 1.1'in yeni sha256'sı üzerinde dar bağımsız kontrol (CT-APR-02) ve `reviews.tsv` satırı; açık ENGEL yok.
- [ ] Sahibin bu sürüme «onayla» sözü (V-1…V-4 kartta ayrı satır).
- [ ] K-7: fiziksel silme istisnasının FU35 satırlarına genişletilmesi için ayrı söz (DL-2'den önce).
- [ ] CT-APR-01 onay satırı (yüksek risk; paketi yazmamış onaylayıcı).
- [ ] K-1: kayıt satırı için ayrı söz; söz gelirse satır onay satırından önce ayrı commit'le yazılır.
- [ ] K-2 sonucu MDM kulesine (CT · Destek üzerinden) iletildi (FU07 bulgusu; bu paketin kod kapısı değil).
- [ ] Ekran yok, tur yok, sayfa yardımı yok, yerelleştirme yok (UXH-001; Frontend File Contract).

## Implementation Notes

**Neden yeni FU, revizyon değil (CT önerisi).** FU32 rev 5.2 dalda onaylıdır ve DL-1 istemi sabitlenmiştir; FU33 / FU34 profilleri yalnız kendi
modüllerinin kapalı kümesini taşır (FU33 :131-132, :188; FU34 YY-2 :95-96). Üçünü revize etmek üç onayı yeniden açar ve FU32 DL-1'i geciktirir.
FU35 yalnız (a) bir listeye bir anahtar ve (b) FU32 tablosuna satır ekler: tek düzenek, ikinci kopya yok.

**Keşif bulguları (`DISCOVERY.txt`, çıkış 3; her bulgunun kararı).**

| Bulgu | Sınıf | Karar ve gerekçe |
|---|---|---|
| blueprint MOD-0049 'Master Data Management (MDM)' | ad benzerliği | Mükerrer değil: MDM şemsiyesi; bu paket Auth eşlemesidir |
| blueprint MOD-0290 'Product / Item / SKU Master'; sor (SoR sahibi MOD-0290) | üretici | `mdm.product-master.read` ve `mdm.product-identifiers.read`'in sahibi; bu paket anahtar tanımlamaz |
| registry MOD-0290-FU06 (ready-for-dev) | üretici | Anahtarı manifestte bildiren iş (DL-1 kabul, `MDM-FU06-DL1` ACCEPTED); DL-2…DL-5'nın girdisi |
| registry MOD-0290-FU08 (ready-for-dev) | tüketici (servis kimliği) | Servisler arası okuma; kullanıcı rolü değil, bu paketle çakışmaz |
| registry MOD-0018-FU34 (draft) | kardeş rol şablonu | `LoadPlanner`'ın sahibi; rev 1.1'de `LoadPlanner` satırı K-4 açık sorusudur, dilim yok; FU34 dosyası değişmez |
| registry MOD-0049, MOD-0290 | ad benzerliği / ebeveyn | Yukarıdaki gibi |
| paket MOD-0290, FU01, FU06, FU08 | üretici / ad | Yukarıdaki gibi; FU01 marka sınırı, ilgisiz |
| paket MOD-0018-FU34 | kardeş | Yukarıdaki gibi |
| paket MOD-0167-FU04, MOD-0029-FU02, MDM-007/025/042/045/049 | ad benzerliği ("product", "template") | İlgisiz; mükerrer değil |
| gateway `mdm`, `product-master` (5059), `roles` (5056) | var olan rotalar | Rota istenmez |
| görev Q327 | ilgisiz | CLAUDE.md port satırı |
| görev Q354 | ön koşul | Platform iç anahtarı yoksa katalog eşitlemesi durur; pilot / canlı turlar (AC-9 (ii), AC-19) önce katalogu ölçer |
| görev Q477 | ilgili, değişmez | Varsayılan roller `mdm.legal-entities.read`'i tutar; bu paket o anahtara dokunmaz (AC-1 iddiası onu korur) |
| görev TRM-10, TRM-13 | ilgisiz | MDM modül yerleşim kararları |
| görev MDM-FU06-DL1 [ACCEPTED] | üretici | FU06 DL-1 kabul edildi; DL-2'nin girdisi |

**Plan hizalaması.** Plan satırı verilmedi: altı dilim `plan kimliği yok` / `plan satırı yok`. Paket yeni plan MVP'si ya da yetenek kimliği getirmez.

**Ölçülemeyenler.** Testler koşulmadı; sabotaj hükümleri kod okumasıyla verildi. FU32 DL-1 kodu yoktur: plan işlevinin birleşim davranışı (DL-5),
özel profil sağlayıcısında geri alma (AC-13 (i)) ve koşucu planının tabloyu okuması (AC-17) FU32 metninden çıkarımdır. Pilot ve canlıda FU06
manifestinin yayını ve Auth katalogunda `mdm.product-master.read`'in varlığı; iki hakkı tutan kiracı sayısı; `Enforced` kiracı olup olmadığı (K-2'nin
canlı etkisi). Geri çağırma uçlarının rol anahtarı eşlemesi (AC-21 başta ölçülür). SAP / Oracle karşılaştırması doğrulanmadı.

## Follow-up Items

- K-2 (a) ise: FU07 / Platform işi — `FirstConsumerPermissions`'a üç anahtar, `MaxAllowedPairs` 38 → 41, ortam çiftleri, gerçek doğrulayıcı testi
  (BL-592 Platform deseni); sahibi MOD-0290-FU07 / MDM sahibi ve Platform sahibi (K-2, bilgi).
- K-4 = evet olursa: `LoadPlanner` satırı için dar revizyon (yeni dilim, kapı FU34 DL-1 main'de; FU34 YY-2 ile ilişki kartta).
- K-3: reçete / BOM rolü bir üretim rol paketinde adlandırılınca bu paketin dar revizyonu (yeni dilim, yeni satır).
- K-6: FU07 §14 `ProductDataSteward` sütunu (`mdm.product-identifiers.read/.assign/.retire`) ürün profili `DedicatedRoles` değişikliği ister; FU07 AK-6
  ölçümünde ayrıca sorulur.
- FU32 DL-1 kodu AC-13 (i) / AC-22 anlamını taşımazsa FU32 dar revizyonu (bu paket FU32'yi değiştirmez).

## Audited Events

**Servisin denetim altyapısı bugün:** `auth-kullanici-iletimi` (yol `b`), `auth-tedarikci-erisim-gecmisi` (yol `c`); `auth-gunlugu` ve
`auth-rbac-gunlugu` `aday` (`tests/architecture/audit-ledger/Diten.AuthService.md:12-15`). Rol olayları `IRoleAuditRecorder` ile yerelde kesin,
Platform'a en iyi çaba yazılır (FU31 / FU32 yöntemi).

**Bu paket yeni yazma komutu eklemez ve mevcut bir yazma komutunu değiştirmez.** DL-1 hiçbir şey yazmaz (yalnız bir listeye öğe); yeni kiracı
sağlamasındaki `default_role_provisioned` olayı (`DefaultRoleProvisioningRule.cs:23`) aynen kalır, yalnız izin sayısı bir eksik olabilir.
DL-2…DL-5 satırları FU32 çapraz geçişinin denetimiyle yazılır ve silinir: `role_permission_granted` (`RoleAuditEvents.cs:21`),
`role_permission_revoked` (`:22`, silmeden önce); kimlikler FU32'nin `fu32-x-` önekli deterministik kimlikleri; yeni olay adı ya da önek yok.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki/sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yeni yazma komutu yok) | — | — | — | — | — (sayılacak komut yok; Owned Objects) |

- **Kayda yazılmayan:** token, e-posta, ad-soyad, ürün içeriği. Satırlar yalnız kimlikleri, rol adını, anahtar adını, kaynak modül kodunu ve
  tetikleyiciyi taşır.
- **Okuma denetimi:** yok; bu paket okuma ucu açmaz.

## Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek dilim — K-16: mdm.product-identifiers.read EntitlementOnlyViewerPermissions'a (44 → 45), şablon ve eşitleme testleri; pilot ve canlı yapı kanıtı, Viewer ölçümü yalnız pilotta FU07 pilot manifestinden sonra; FU32'yi beklemez; AC-1…AC-9 | Module Summary, Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | DL-1'den bağımsız — depo ve giden sevkiyat: FU35-1…3 (WarehouseSupervisor, ShippingPlanner, WarehouseOperator); kapı FU32 DL-1 main'de; var olan kiracılar FU32 koşucusuyla; AC-10…AC-19 | Owned Objects, Repo Scope, Dependencies, Runtime Constraints, Validation Rules, Failure Path to Verify, Authorization Convention, Acceptance Criteria, Test Expectations, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | DL-1'den bağımsız — sayım: FU35-4…6; kapı FU32 DL-3 main'de ve DL-2 main'de; AC-20 | Repo Scope, Dependencies, Authorization Convention, Acceptance Criteria | E4 | plan kimliği yok | plan satırı yok |
| DL-4 | DL-1'den bağımsız — geri çağırma: FU35-7…10 (RecallManagementViewer hariç); kapı FU32 DL-4 main'de ve DL-2 main'de; AC-21 | Repo Scope, Dependencies, Authorization Convention, Acceptance Criteria | E4 | plan kimliği yok | plan satırı yok |
| DL-5 | DL-1'den bağımsız — satın alma: FU35-11a / 11b (ProcurementManager, birleşim); kapı FU33 DL-2 main'de ve DL-2 main'de; K-7; AC-22 | Repo Scope, Dependencies, Runtime Constraints, Authorization Convention, Acceptance Criteria | E4 | plan kimliği yok | plan satırı yok |

DL-1 bu paketin çekirdek dilimidir; öteki dilimler başka bir düzeneğe (FU32 tablosu) dayandığı için DL-1'den bağımsızdır. Rev 1.0'ın DL-6'sı
(`LoadPlanner`) rev 1.1'de kaldırıldı (F-7, K-4); bu tabloda yoktur ve gönderilemez. Paket tek «onayla» sözü
ve tek CT-APR-01 satırıyla onaylanır; dilim başına onay yoktur. Her ürün iş notu `Kapsanan dilim:` satırıyla tek dilim taşır.

## Sıra

1. Paket onayı (CT-APR-02 → «onayla» → K-1 kaydı, sonra CT-APR-01).
2. DL-1 hemen (FU32'yi beklemez) → Auth yayını pilot ve canlıda → AC-9 (i) yapı kanıtı (pilot ve canlı) → FU07 DL-2 manifesti pilotta (MDM
   kulesinin işi) → AC-9 (ii) Viewer ölçümü pilotta → FU07 DL-2 manifesti canlıda. Canlıda kiracı yaratılmaz.
3. K-7 sözü ve FU32 DL-1 main'e girince DL-2; ortam başına koşucu DryRun / Apply.
4. DL-3, DL-4, DL-5 her biri kendi rolü main'e girince ve DL-2'den sonra (tablo satırları DL-2'nin test iskeletini kullanır); aralarında sıra yok.
   `LoadPlanner` yalnız K-4 = evet olursa, sonraki revizyonla.
5. K-3 (reçete) bir üretim rol paketi rolü adlandırınca dar revizyon.

## Açık kararlar

**Dilim kapıları:**

| Dilim | Engelleyen açık karar / bağımlılık |
|---|---|
| DL-1 | Kod kapısı (AC-25); K-5 (yalnız kabul için) |
| DL-2 | Kod kapısı; FU32 DL-1 main'de (AC-10); K-7; K-5 (yalnız kabul için) |
| DL-3 | Kod kapısı; DL-2 main'de; FU32 DL-3 main'de; K-7 |
| DL-4 | Kod kapısı; DL-2 main'de; FU32 DL-4 main'de; K-7; AC-21 başlangıç ölçümü |
| DL-5 | Kod kapısı; DL-2 main'de; FU33 DL-2 main'de; K-7; AC-22 başlangıç ölçümü |

**Kararlar:**

| # | Konu | Seçenekler | CT önerisi (karar değil) | Sahip | Ne zamandan önce |
|---|---|---|---|---|---|
| K-1 | Kayıt satırı (registry) `MOD-0018-FU35` | (a) satır açılır (FU32 / FU33 / FU34 satırları `module-id-registry.md:96-98` biçimi, durum `draft`) · (b) şimdilik açılmaz | **(a)**, ayrı commit, onay satırından önce (FU33 K-5 / MOD-0033-FU05 K-1 emsali); kimlik ön kontrolü satırsız da geçer | MOD-0018 sahibi; yazan CT · Auth | CT-APR-01 onay satırı |
| K-2 | FU07 tanımlayıcı uçları için Platform güvenilir kapsam listesi | (a) bu pakette değil; ölçüm MDM kulesine bulgu olarak gider, Platform değişikliği (üç anahtar, 38 → 41, ortam çiftleri) ayrı XMC-001 işi · (b) bu pakete Platform dilimi eklenir · (c) hiçbir şey | **(a):** K-16 Platform istemez (Runtime Constraints 4); eksik FU07'nin Enforced kiracıdaki kapısıdır ve FU07 DL-1 main'de zaten bu durumda. **Bilgi — bu paketin kapsamını etkilemez** (rev 1.1, F-8) | MOD-0290-FU07 / MDM sahibi ve Platform sahibi | FU07 DL-2 canlı yayını |
| K-3 | Reçete / BOM rolü satırı | (a) bir üretim rol paketi rolü adlandırınca bu paketin dar revizyonu yeni dilimle satırı ekler, yazan CT · Auth · (b) şimdi TBD rolle satır ayrılır · (c) üretim rol paketi kendi Auth işinde yazar | **(a):** rol yok, kural rolsüz yazılamaz; tek yöntem korunur | MOD-0018 sahibi; bilgi üretim modülü sahibi | Üretim rol paketinin onayı |
| K-4 | `LoadPlanner` (`routing-load-planning`) `mdm.product-master.read` satırı alır mı? (rev 1.1, F-7: sahibe açık soru; `ProcurementManager` kapsamda kalır, sahip "satın alma"yı adıyla söyledi — ölçüm: Procurement bugün `Permissive`, çağrı yok, `DependencyInjection.cs:70-72`) | (a) hayır, şimdilik · (b) evet: sonraki revizyonla yeni dilim (kapı FU34 DL-1 main'de) | **(a):** FU34 YY-2 (:95-96) şablonun yalnız modülün anahtarlarını taşımasını ister; SupplyChain ürün ana verisini çağırmaz (`services/Diten.SupplyChainService/src`'de 0 eşleşme); sevkiyat ailesini `ShippingPlanner` (FU35-2) zaten karşılar. Bu pakette `LoadPlanner` dilimi yoktur | MOD-0018 sahibi | Yalnız (b) seçilirse: o revizyonun onayı |
| K-5 | Her dilimin kod kabulünden önce security-agent incelemesi | (a) DL-1 ve DL-2 için evet · (b) her dilim için · (c) hayır | **(a):** DL-1 Viewer sınırını, DL-2 yeni düzeneğin ilk ürün sağlayıcısını değiştirir; DL-3…DL-5 aynı düzenekte satırdır | MOD-0018 sahibi | DL-1 ve DL-2 kabulü |
| K-6 | `mdm.product-identifiers.read` operasyonel rollere (ve FU07 §14 `ProductDataSteward` sütunu) | (a) şimdi değil · (b) yalnız `ProductDataSteward` (ürün profili `DedicatedRoles`, ayrı FU) · (c) ikisi | **(a):** söz yalnız `mdm.product-master.read` içindi; Steward sütunu FU07 AK-6 ölçümünde ayrıca sorulur | MOD-0018 sahibi; bilgi MDM kulesi | FU07 DL-2 istemi |
| K-7 | FU32'nin fiziksel silme istisnası (FU32 :648-651, "C-1…C-13'ün hepsi", "İstisna yalnız bu yollar içindir") FU35 satırlarına genişler mi? (rev 1.1, F-6) | (a) evet: FU35-1…FU35-11b aynı kuralla (silmeden önce `IRoleAuditRecorder` satırı, sonra fiziksel silme) · (b) hayır: FU35 satırları için soft delete ya da başka yol (FU32 düzeneğinin değişmesi gerekir) | **(a):** aynı kural tablosunun satırları, aynı düzenek, aynı denetim; ayrı bir silme yolu ikinci kopya olurdu | Auth sahibi (MOD-0018 sahibi) | DL-2 (ve DL-3…DL-5) kodu |

## Revizyon notu — rev 1.1 (2026-12-21)

Girdi: rev 1.0 (sha256 `40a479ac57e6798820f379d20314927c2a6fb52678ba9f51b8ea0b1c57c6e821`, commit `bc5690062`, 607 satır) ve bağımsız incelemesi
`docs/records/reviews/MOD-0018-FU35/2026-12-21-40a479ac.md` (KOŞULLU; 2 ORTA, 6 DÜŞÜK; `reviews.tsv` satırı `d33c498b7`). Her bulgu CT'nin bulgu
başına kararıyla kapatıldı. Yük penceresi: derleme ve test koşulmadı; yeni atıflar (`EntitlementPermissionSyncService.cs:338-412`,
`EntitlementPermissionSyncServiceTests.cs:3032`, FU32 :648-651 ve :690-695) bu yazımda `sed -n` / `grep -n` ile ölçüldü. Karar kaydı ve
keşif değişmedi. **Rev 1.1 onaysızdır; yeni sha256'sı üzerinde dar bir bağımsız kontrol (CT-APR-02) gerekir.**

| Bulgu | Önem | CT kararı → değişiklik | Satır (rev 1.1) |
|---|---|---|---|
| F-1 — AC-9 yanlışlanamaz; canlı kiracı yaratımı adsız | ORTA | AC-9 iki parçaya ayrıldı: (i) pilot ve canlı Auth yapısında DL-1 commit'inin sürüm / imaj kaydı, ölçeni adlandırır; (ii) anlamlı Viewer ölçümü yalnız pilotta, FU07 DL-2 manifesti pilota girdikten sonra ve canlı manifestten önce; canlıda kiracı yaratılmaz, pilot test kiracısını pilot ortam sahibi yalnız kendi sözüyle yaratır. FU07 kapısının bu paketteki okuması Dependencies'e, Sıra adım 2'ye ve DL-1 dilim satırına yazıldı | 203, 211, 420-426, 503, 605, 618-619 |
| F-2 — AC-3'ün ilk sabotajına ulaşılmaz | ORTA | `SelectForRole` seçeneği çıkarıldı; yalnız ürün profili Viewer planı (`:759-769`) kaldı, `mdm.items.read` ve öteki okumaları da düşürdüğü notuyla; neden (`:371-374` → `:389-399`, genel döngü `:402-410`'a ulaşılmaz) yazıldı. Bütün AC sabotajları yeniden denetlendi; değişenler: AC-7 (ulaşılan test adlandırıldı), AC-15 ve AC-16 ("dilim başında ölçülür"), genel ulaşılabilirlik kuralı | 386-390, 399-405, 413-417, 443-450 |
| F-3 — AC-20 / AC-21'de AC-14 karşılığı yok | DÜŞÜK | İki maddeye `RoleGrantProfileSync` çatışmazlığı eklendi; sabotaj kopyanın silme planındaki kaynak şartı (FU32 :694-695), yeri dilim başında ölçülür | 464-474 |
| F-4 — teslim kaydı kapsam ölçümünü kızartır | DÜŞÜK | Seçilen yol: teslim kaydı yolu (`docs/records/**`) ölçümden açıkça dışlanır; ölçüm komutu `':(exclude)docs/records'` ile; Repo Scope, AC-6 ve AC-24 aynı kuralı kullanır | 130-132, 411-412, 482-483 |
| F-5 — AC-4 (i) yanlış atıf | DÜŞÜK | "AC-3'teki dört anahtarlı beyan" | 406 |
| F-6 — fiziksel silme istisnası K satırsız genişliyor | DÜŞÜK | K-7 eklendi (sahip Auth sahibi; CT önerisi (a): aynı kural satırları, aynı düzenek, aynı denetim; DL-2'den önce); Runtime Constraints "Fiziksel silme" yeniden yazıldı; DL-2…DL-5 kapılarına ve Ready-for-dev'e K-7 | 278-281, 533, 620, 632-635, 647 |
| F-7 — K-4 en az yetkiye aykırı; FU35-12 YY-2 ile çelişiyor | DÜŞÜK | `ProcurementManager` kapsamda kalır (sahip "satın alma"yı adıyla söyledi; ölçüm: Procurement `Permissive`, çağrı yok). `LoadPlanner` sahibe açık soru (K-4, CT önerisi: şimdilik hayır — FU34 YY-2, SupplyChain'de çağıran yok, `ShippingPlanner` FU35-2 sevkiyatı karşılar). DL-6, FU35-12 ve AC-23 kaldırıldı (dilim tablosunda yok, gönderilemez); `consumer_module`'den MOD-0185 çıktı | 16, 32-33, 166, 209, 350-355, 366-367, 478, 523, 576, 611-612, 622, 644 |
| F-8 — K-2 sahibi doğrulanmamış | DÜŞÜK | Sahip "MOD-0290-FU07 / MDM sahibi ve Platform sahibi"; "bilgi — bu paketin kapsamını etkilemez" işareti | 212, 575, 642 |

**Sayılar.** Bulgu 8/8 kapandı (2 ORTA, 6 DÜŞÜK). Dilim 6 → 5 (DL-6 kaldırıldı). AC: 26 numara korunur, AC-23 kaldırıldı (25 etkin); değişen AC:
AC-3, AC-4, AC-6, AC-7, AC-9, AC-15, AC-16, AC-20, AC-21, AC-24. Açık karar 6 → 7 (K-7 yeni; K-2 sahibi ve K-4 konusu değişti).

**Ölçülemeyenler.** Testler koşulmadı; sabotaj hükümleri kod okumasıyla verildi. FU32 DL-1 / DL-3 / DL-4 ve FU33 DL-2 kodu yoktur: AC-12,
AC-13, AC-15, AC-16, AC-17, AC-20 / AC-21 kopya kaynak şartı ve AC-22'nin hedef satırları dilim başında ölçülür. Pilot ortam sahibinin kim
olduğu ve pilotta uygun kiracı bulunup bulunmadığı ölçülmedi.
