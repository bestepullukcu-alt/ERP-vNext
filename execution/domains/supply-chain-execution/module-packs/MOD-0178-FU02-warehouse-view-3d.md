---
id: MOD-0178-FU02
name: Warehouse View 3D
parent: MOD-0178
parent_name: Putaway / Picking / Packing
domain: supply-chain-execution
service: Diten.InventoryService (5067, Warehouse in-process) + frontend/Diten.Web
port: 5067
shell: tenant
golden_reference: slim
data_mode: client
data_mode_max_rows: 50000
screens:
  - module: WarehouseView
    data_mode: client
    data_mode_max_rows: 50000
entity_base: EntityBase
status: draft
approval_status: pending
revision: "r1 (2026-12-02) — ilk taslak. Kaynak: CT sahip kararları O-1…O-9 (Beste, 2026-12-02; docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-02.md), CT fizibilite yanıtı ve salt okunur tasarım notu (HEAD dcb3685a1). Kod atıfları bu CT zincirinin HEAD'inde (c77022209) yeniden ölçüldü (§19.2). data_mode_max_rows = MaxBins hedefi (50 000), ölçülmedi — K-4."
risk: HIGH
risk_reason: "İlk onay; yeni izin anahtarı (warehouse.layout-view.read) ve onu taşıyan, kiracı + şirket verisi okuyan yeni uç (/api/warehouse/layout-view; stok miktarı döner); donmuş WMS-BUNDLE'a eklemeli yeni sürüm (CT tek yazıcı adımı; MVP-6 bu sözleşmeyi tüketir); ürün kodu yolu (InventoryService + Web); yeni üçüncü taraf kütüphane (Three.js, wwwroot/assets/vendor/libs) ve standarttan adlı istisna (ESM, frontend-js-standard.md:25). CT-APR-01: yüksek riskli iş — high: evet onaylayıcı, paketi yazmamış biri."
status_note: "draft r1 — yalnız sahip incelemesi için; kod izni yok. Onaydan önce: bağımsız inceleme (CT-APR-02) + onay satırı (CT-APR-01). Açık kararlar §19.5 (K-1…K-13), her biri bir dilim kapısına bağlı. Registry satırı yok (CT ekler; FU-0178-FU02-REG). branch / target: TBD — CT hattı kararı."
owner: supply-chain-execution / merkez (Beste) — MVP-5
approver: TBD (CT-APR-01; yüksek risk)
branch: TBD
started: 2026-12-02
target: TBD
form_field_count: 0
mockup: "yok — K-10 (sahip kararı bekliyor); Golden Reference Slim liste + QuickView desenleri, MOD-0178 S3 ekranları emsal"
dependencies: [MOD-0178 (ebeveyn; warehouse.* ad alanı, manifest PUTAWAY-PICKING-PACKING, WMS-BUNDLE sahibi), MOD-0173-FU02 (LOCATION — Location koleksiyonu, yalnız okuma), MOD-0173 (inventory_balances — yalnız okuma; balance ucu göz panelinde), MOD-0174 (TRACE — /api/trace/lots, göz panelinde lot no), MOD-0290 (PRODUCT-MASTER — ürün / SKU adları, göz panelinde), WMS-BUNDLE-v1.3.0 (owned, FROZEN → sonraki eklemeli sürüm, CT adımı, DL-1), MOD-0018 / MOD-0018-FU31 (Auth — yeni anahtarın rollere dağılımı; XMC-001), Three.js (MIT; sürüm ve indirme ayrıca sahip onayı, DL-3), DEV-0000]
---

# MOD-0178-FU02 — Warehouse View 3D (Depo Görünümü 3D)

> **Taslak r1 (2026-12-02).** Bu paket sahip kararlarını (O-1…O-9) uygulanabilir bir sözleşmeye çevirir. "CT önerisi" diye
> işaretli her madde paket incelemesinde kesinleşir (O-9); kesinleşmeyenler §19.5'te bir dilim kapısına bağlı açık karardır.
> Ölçülmemiş hiçbir sayı ölçülmüş gibi yazılmadı: performans ve yanıt boyutu "ölçülmedi"dir, ölçüm planı §8.7'dedir.

## 0. Kimlik ön kontrolü ve keşif

**DCP-002 ön kontrolü (fail-closed):**

| Komut | Sonuç |
|---|---|
| `PYTHONUTF8=1 python .antigravity/scripts/verify_module_id.py . --check-id MOD-0178-FU02 --name "Warehouse View 3D" --parent MOD-0178` | `OK  MOD-0178-FU02: proven against Blueprint/registry.` — çıkış **0** (CT koşusu; bu oturumda HEAD `c77022209`'de yeniden koşuldu, aynı sonuç) |
| `verify_module_id.py . --discover "warehouse layout view 3D"` | CT koşusu: rapor-sha256 `7be2f632…`; blueprint 0 · registry 0 · paket 0; gateway `warehouse` → 5067 (üretici servis); görev Q114 (Claims sayfa düzeni — ilgisiz). Bu oturumda yeniden koşulmadı. |

**Mükerrer kontrolü (bu oturum):** `git grep "0178-FU02" -- execution docs` boş; `git log --all -S "MOD-0178-FU02" -- execution docs` boş.
`layout-view`, `WAREHOUSEVIEW`, `LayoutView` adları `services/`, `frontend/`, `gateway/`, `execution/` altında kullanılmıyor (yalnız karar
dosyasında geçiyor; `ThirdPartyWarehouseView` MOD-0179'un ayrı bir kaydıdır, çakışmaz).

**Ebeveyn / FU kararı (O-2):** yeni modül değildir; Blueprint'te ayrı yetenek yok, iş MOD-0178'in depo alanının salt okunur bir ekranıdır →
**MOD-0178'in FU çocuğu**. Registry satırını CT ekler (FU-0178-FU02-REG; `execution/registries/**` bu paketin yazma alanı değildir).

## 1. Module Summary

Depo sorumlusu bugün bir deponun gözlerini (Bin) ve hangilerinde stok olduğunu yalnız liste ekranlarından, göz göz bakarak görebiliyor.
Bu FU seçilen deponun gözlerini **şematik bir 3D sahnede** ve aynı veriyi taşıyan **erişilebilir bir tabloda** gösterir: her göz boş mu,
dolu mu; kaç SKU, kaç lot; tek birimse miktar. Bir göz seçilince yan panel o gözün stok satırlarını açar.

Bağlayıcı sınırlar (sahip kararları):
- **Salt okunur, var olan işlere dokunmaz (O-1, O-8).** Yeni kayıt, yeni koleksiyon, yeni yazma komutu yok. Veri tek yeni toplu okuma
  ucundan gelir (`GET /api/warehouse/layout-view`, Envanter servisi); göz paneli var olan uçları kullanır.
- **Düzen yalnız göz kodundan çıkarılır (O-5).** `Location` kaydında koordinat, ölçü, kapasite alanı yoktur (§19.2 G-1). Göz kodu K-12
  biçimindeyse (`{AISLE}-{RACK:00}-{LEVEL:00}-{POS:00}`) koridor / raf / seviye / pozisyon koddan okunur; uymayan göz **yerleşimsiz**
  listesine gider ve sayısı belirgin gösterilir. Sahne bu yüzden **şematiktir, ölçekli değildir** (lejantta yazılır).
- **Doluluk yüzdesi yok (O-6):** yalnız boş / dolu / miktar. Bloke / kalite kontrol işareti ilk sürümde yok.
- **Three.js, React yok (O-3).** Yalnız sahneyi kuran küçük dosya ESM + importmap; ekranın kalanı standart IIFE `index.js`.
- **Araç canlı konumu yok (O-4).**

Dört dilim: **DL-1** backend uç + göz kodu ayrıştırıcısı (çekirdek); **DL-2** 3D'siz Web iskeleti (seçiciler, tablo, yerleşimsiz listesi,
UAS-001, 7 dil, manifest, yardım); **DL-3** Three.js + sahne; **DL-4** göz paneli.

Hedef kullanıcı: depo sorumlusu (`WarehouseSupervisor`), sevkiyat planlayıcısı, yönetim (okuma). Kiracı modülüdür (`_LayoutTenantShell`,
7 dil).

## 2. Ownership and Boundaries

| Konu | Sahip | Bu paketin payı |
|---|---|---|
| Depo Görünümü ekranı, `layout-view` ucu, göz kodu ayrıştırıcısı, `warehouse.layout-view.read` | MOD-0178 (bu FU) | yazar |
| `Location` kaydı ve koleksiyonu, `/api/locations` (LOCATION sözleşmesi, "tam on bir rota") | MOD-0173-FU02 | **yalnız okur** — kendi Find-only okuyucusuyla (§8.2); LOCATION dosyalarına ve sözleşmesine yazmaz |
| `inventory_balances` projeksiyonu, `/api/inventory/balance` | MOD-0173 | **yalnız okur** (uçta toplama sorgusu, panelde var olan uç) |
| Lot numarası (`/api/trace/lots`, `trace.lots.read`) | MOD-0174 | panelde var olan çözücüyle okur |
| Ürün / SKU adları (`/api/product-master`) | MOD-0290 | panelde var olan çözücüyle okur |
| WMS-BUNDLE sözleşmesi | MOD-0178 (CT tek yazıcı adımı) | eklemeli üyeyi tanımlar; dosyayı CT adımı yazar (§15) |
| Yeni anahtarın rol şablonlarına dağılımı | Auth (MOD-0018 / MOD-0018-FU31, Ali) | bağımlılık (XMC-001); dokunmaz |
| Gateway rotaları | integration-agent | değişiklik yok (§15) |

**Sınır kuralları**
- Uç **hiçbir şey yazmaz**: yerel olay, merkezi denetim kaydı, sayaç, önbellek yok. Okuyucu `Find` / `Aggregate` / `CountDocuments` dışında
  Mongo çağrısı içermez; toplamada `$out` / `$merge` aşaması yoktur (AC-10).
- Var olan MOD-0178 akışlarına (putaway, outbound, pick, pack, S3 izleme) dokunulmaz. Paylaşılan MOD-0178 dosyalarına yalnız **ekleme**
  yapılır: `WarehousePermissions`, `PutawayPickingPackingManifestProvider`, Web `WarehousePermissionKeys`, `PageHelpCatalog`,
  `warehouse.css`, `SharedResource.*.resx` (Nav / Perm satırları), `PageHelpResource.*.resx`. Mevcut satır değişmez; bu dosyaları sabitleyen
  testler (`WarehouseRegistrationTests`, `WmsBundleContractTests`) yalnız yeni anahtar / sayfa / yol için genişletilir.
- Tarayıcı servisi ya da Gateway'i doğrudan çağırmaz; Web aynı-origin MVC proxy'si sunucu tarafında Gateway'e (5000) gider (ebeveyn §11.5).
- Yanıt kişisel veri taşımaz (ad, adres, kullanıcı yok). Web proxy günlüğe yalnız durum kodu, hata kodu ve `X-Correlation-Id` yazar
  (emsal `frontend/Diten.Web/Controllers/WarehouseIntegrationController.cs:65-66`).

## 3. Owned Objects

Yeni koleksiyon, yeni komut, yeni kayıt kodu yok.

| Nesne | Tür | Yer | Dilim |
|---|---|---|---|
| `BinCodeLayout` (+ `BinSlot`) | saf domain kuralı (çerçevesiz) | `Domain/Rules/BinCodeLayout.cs` | DL-1 |
| `GetWarehouseLayoutViewQuery` → `GetWarehouseLayoutViewHandler` | sorgu + işleyici | `Application/Features/WarehouseLayoutView/` | DL-1 |
| `GetWarehouseLayoutViewValidator` | sorgu doğrulayıcı (400 `INVALID_REQUEST`) | aynı klasör, `Validators/` | DL-1 |
| `WarehouseLayoutViewModels.cs` | yanıt DTO'ları (tek dosya) | aynı klasör | DL-1 |
| `IWarehouseLayoutReader` / `WarehouseLayoutReads` | port + Find / Aggregate-only okuyucu | `Application/Features/Warehouse/Ports/`, `Persistence/Warehouse/` | DL-1 |
| `WarehouseLayoutViewOptions` (`MaxBins`) | seçenek | `Application/Features/Warehouse/` | DL-1 |
| `WarehouseLayoutViewController` — `GET /api/warehouse/layout-view` | API ucu | `Api/Controllers/Warehouse/` | DL-1 |
| `warehouse.layout-view.read` | izin anahtarı (Tier 1, Tenant) | `WarehousePermissions`, manifest | DL-1 (API izni) → DL-2 (sayfa anahtarı) |
| WMS-BUNDLE eklemeli sürüm (`/layout-view` yolu + şema) | sözleşme | `docs/analysis/contracts/wms-bundle.openapi.yaml` | DL-1 (CT adımı) |
| Depo Görünümü sayfası `WAREHOUSEVIEW` (`/Warehouse/WarehouseView`) | Web ekranı + manifest sayfası | `Views/Warehouse/WarehouseView/` | DL-2 |
| Web proxy eylemleri `warehouses`, `api/layout` | MVC JSON proxy | `Controllers/WarehouseViewController.cs` | DL-2 |
| 3D sahne (`scene.module.js`, `layout-rules.js`) + Three.js vendor klasörü | ESM sahne + saf kurallar | `wwwroot/assets/js/Warehouse/WarehouseView/`, `wwwroot/assets/vendor/libs/three/<sürüm>/` | DL-3 |
| Göz paneli (`_DetailsQuickView.cshtml`) + proxy eylemi `api/bin/{locationId}` | QuickView offcanvas + JSON proxy | aynı Web klasörü / denetleyici | DL-4 |

## 4. Entity Fields

Yeni varlık, yeni alan, yeni indeks **yok** (`entity_base: EntityBase` künyede biçim gereğidir; bu FU varlık yazmaz). Okunan alanlar:
`Location.Id / Code / Name / Type / ParentId / AncestorIds / Status` ve `EntityBase` kapsam alanları
(`services/Diten.InventoryService/src/Diten.InventoryService.Domain/Entities/Location.cs:10-28`);
`InventoryBalance.LocationId / WarehouseId / SkuId / SkuLevel / LotId / BaseUomId / OnHand` ve kapsam alanları
(`services/Diten.InventoryService/src/Diten.InventoryService.Domain/Entities/InventoryBalance.cs:11-46`).

### 4.1 Yanıt biçimi

CT önerisi (O-9; ad ve biçim paket incelemesinde kesinleşir — K-1). WMS-BUNDLE kuralına uyar: JSON `null` yok, uygulanmayan üye **yoktur**.

| Üye | Tip | Kural |
|---|---|---|
| `contractVersion` | string | yanıtı tanımlayan WMS-BUNDLE sürümü (CT adımı) |
| `asOf` | string (UTC, ISO-8601) | sunucunun okumaya başladığı an; gözler ve bakiyeler tek işlemde okunmaz — anlık görüntü garantisi yok (§8.2) |
| `warehouse` | `{ id, code, name, status }` | istenen depo düğümü (`Type = Warehouse`) |
| `scope` | `{ id, code, type }` | yalnız `zoneId` verildiyse; `type` ∈ `Zone`, `StorageLocation` |
| `scopes[]` | `{ id, code, name, type, status, bins }` | depoda doğrudan göz tutan `Zone` / `StorageLocation` düğümleri ve göz sayıları (Bin'in ebeveyni yalnız bu ikisi olabilir — `LocationHierarchyRules.cs:36`); bölge seçicinin kaynağı |
| `requiresScope` | boolean | kapsamdaki göz sayısı `MaxBins`'i aşıyorsa `true`; o zaman `placed` / `unplaced` / `stockOnNonBin` boş dizidir, `counts.bins` ve `scopes[]` doludur (§8.2 adım 4) |
| `counts` | `{ bins, placed, unplaced, occupied, empty, stockOnNonBin, stockOutsideTree? }` | sayılar; `stockOutsideTree` yalnız depo kapsamında (`zoneId` yokken) |
| `placed[]` | `{ id, code, status, aisle, rack, level, position, parentId, occ? }` | K-12 biçimine uyan gözler; sıra §8.1 |
| `unplaced[]` | `{ id, code, status, parentId, occ? }` | biçime uymayan gözler; `code`'a göre ordinal sıralı |
| `stockOnNonBin[]` | `{ id, code, type, occ }` | kapsamda göz olmayan ama stok tutan düğümler (ör. stoklanabilir `StorageLocation`, depo düğümünün kendisi) |
| `occ` | `{ rows, skus, lots, uoms, qty? }` | yalnız dolu düğümde; `rows` = `OnHand ≠ 0` bakiye satırı sayısı, `skus` = ayrık (`SkuId`, `SkuLevel`), `lots` = ayrık dolu `LotId`, `uoms` = ayrık `BaseUomId`; `qty` = `OnHand` toplamı **yalnız `uoms = 1` ise** (farklı birimler toplanmaz) |

`qty`'nin tel biçimi WMS-BUNDLE'ın var olan miktar biçimiyle CT sözleşme adımında seçilir (ölçülmedi). GUID'ler yalnız kimlik alanlarında
taşınır; ekran hiçbir GUID'i göstermez.

### 4.2 İndeks

Yeni indeks yok. Kullanılacak var olan indeksler (`services/Diten.InventoryService/src/Diten.InventoryService.Persistence/InventoryIndexConfiguration.cs`):
`ix_location_ancestors` (TenantId, LegalEntityId, AncestorIds — `:175-176`; `Type` indekste **yok**, `Type = Bin` artık süzgeçtir),
`ix_location_parent` (`:173-174`), `ix_tenant_le_location` (`:73-75`), `ix_tenant_le_warehouse` (`:76-77`). Sorgu planı DL-1'de `explain()`
ile ölçülür (§8.7). İndeks yetmezse yeni indeks **bu pakette yazılmaz**: MOD-0173 sahibine XMC-001 isteği ve paket revizyonu olur.

## 5. Repo Scope

**DL-1 (servis + sözleşme):**
- `services/Diten.InventoryService/src/Diten.InventoryService.Domain/Rules/BinCodeLayout.cs` (**yeni**) — saf ayrıştırıcı (§8.1).
- `services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/WarehouseLayoutView/**` (**yeni**) — §10 ağacı.
- `services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/Warehouse/Ports/IWarehouseLayoutReader.cs` (**yeni**),
  `…/Features/Warehouse/WarehouseLayoutViewOptions.cs` (**yeni**).
- `services/Diten.InventoryService/src/Diten.InventoryService.Persistence/Warehouse/WarehouseLayoutReads.cs` (**yeni**) — Find / Aggregate /
  CountDocuments-only okuyucu (emsal `services/Diten.InventoryService/src/Diten.InventoryService.Persistence/ThirdPartyLogistics/ThirdPartyWarehouseReader.cs:10-55`).
- `services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/Warehouse/WarehouseLayoutViewController.cs` (**yeni**).
- `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/Authorization/WarehousePermissions.cs` — `LayoutViewRead` sabiti,
  `Implemented` listesine ekleme (`:91`).
- `services/Diten.InventoryService/src/Diten.InventoryService.Api/Warehouse/PutawayPickingPackingManifestProvider.cs` — DL-1'de anahtar
  `ApiPermissions`'a (Tenant) girer ("sayfasız ilk dilim" emsali, aynı dosya `:11`), DL-2'de sayfa anahtarına taşınır.
- DI kaydı: okuyucu ve seçenek — InventoryService'in Warehouse kayıt uzantısı (dosya adı dilim başında ölçülür; FU01 §5 `WarehouseServiceCollectionExtensions.cs` adını verir).
- `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Warehouse/**` — DL-1 testleri; `WmsBundleContractTests.cs:455` ve
  `WarehouseRegistrationTests.cs:100` gibi sabitleyen testler yalnız yeni yol / anahtar için genişler.
- `docs/analysis/contracts/wms-bundle.openapi.yaml` — **yalnız CT'nin tek yazıcı adımıyla** (§15); geliştirici bu dosyayı yazmaz.

**DL-2 (Web iskeleti, 3D'siz):**
- `frontend/Diten.Web/Controllers/WarehouseViewController.cs` (**yeni**) — sayfa + `warehouses` + `api/layout` proxy eylemleri.
- `frontend/Diten.Web/Models/Warehouse/WarehouseLayoutDtos.cs` (**yeni**), `frontend/Diten.Web/Models/Warehouse/WarehouseProxy.cs` —
  `WarehousePermissionKeys.LayoutViewRead` (yalnız ekleme, `:15-44` deseni).
- `frontend/Diten.Web/Views/Warehouse/WarehouseView/{Index.cshtml, _Filter.cshtml, _DataTable.cshtml, _IndexL10n.cshtml, _Unplaced.cshtml, WarehouseViewIndex.cs}` (**yeni**; §11).
- `frontend/Diten.Web/wwwroot/assets/js/Warehouse/WarehouseView/{index.js, index.l10n.js, layout-rules.js}` (**yeni**).
- `frontend/Diten.Web/Resources/Views/Warehouse/WarehouseView/WarehouseViewIndex.{en,tr,fr,es,zh,ar,ru}.resx` (**yeni**).
- `frontend/Diten.Web/Resources/SharedResource.{en,tr,fr,es,zh,ar,ru}.resx` — `Nav.Page.WAREHOUSEVIEW` ve yeni anahtarın Rol İzinleri satır adı
  (`Perm.Entity.*`; kesin kod üretim `PermLabel.split`'inden ölçülür — §8.6).
- `frontend/Diten.Web/Resources/PageHelpResource.{en,tr,fr,es,zh,ar,ru}.resx`, `frontend/Diten.Web/Services/Help/PageHelpCatalog.cs` — §25.
- `frontend/Diten.Web/wwwroot/assets/css/Warehouse/warehouse.css` — gerekirse yerleşimsiz rozeti / lejant sınıfları (yeni CSS dosyası yok).
- `services/Diten.InventoryService/src/Diten.InventoryService.Api/Warehouse/PutawayPickingPackingManifestProvider.cs` — `WAREHOUSEVIEW` sayfası.
- Testler: `frontend/Diten.Web/tests/**` (vitest), `frontend/Diten.Web.Tests/Warehouse/**` (xUnit).

**DL-3 (Three.js + sahne):**
- `frontend/Diten.Web/wwwroot/assets/vendor/libs/three/<sürüm>/` (**yeni**) — `three.module.min.js` ve sahnenin kullandığı eklenti dosyaları
  (ör. OrbitControls; liste K-8) + `LICENSE` (MIT). Sürüm ve indirme ayrıca sahip onayı (O-3).
- `frontend/Diten.Web/wwwroot/assets/js/Warehouse/WarehouseView/scene.module.js` (**yeni**, ESM — adlı istisna §11), `layout-rules.js`
  (sahne eşlemesi), `index.js` (sahne ↔ tablo bağı), `Index.cshtml` (`_Scene.cshtml` partial'ı, importmap), resx (lejant, duyurular).
- Testler: vitest (saf kurallar, düşüş, reduced-motion), `frontend/Diten.Web.Tests` (görünüm: importmap / modül betiği yalnız izinle çizilir).

**DL-4 (göz paneli):**
- `frontend/Diten.Web/Views/Warehouse/WarehouseView/_DetailsQuickView.cshtml` (**yeni**), `WarehouseViewController.cs` — `api/bin/{locationId}`
  eylemi (balance + `MasterLabelResolver` + `LotNumberResolver`), `index.js`, resx, testler.

## 6. Protected Paths

- `gateway/Diten.ApiGateway/ocelot.json` — değişmez (§15); yalnız `integration-agent`. `gateway/Diten.ApiGateway.Tests/**` yalnız integration-agent.
- LOCATION: `services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/LocationsController.cs` ("tam on bir rota", `:20`),
  `…/Application/Features/Locations/**`, `…/Persistence/Repositories/LocationRepository.cs`, `…/Domain/Rules/LocationHierarchyRules.cs`,
  `docs/analysis/contracts/location.openapi.yaml` — MOD-0173-FU02'nin; okunur, değiştirilmez.
- Defter: `…/Persistence/Repositories/InventoryLedgerRepository.cs`, `…/Api/Controllers/InventoryController.cs`, INVENTORY-BUNDLE — MOD-0173'ün.
- `services/Diten.InventoryService/src/**/Traceability/**`, ürün ana verisi — MOD-0174 / MOD-0290'ın.
- MOD-0178'in var olan özellikleri: `…/Features/{OutboundShipments,PutawayTasks,PickTasks,WarehouseLocationRoles,WarehouseMonitoring}/**`,
  `…/Api/Controllers/Warehouse/` altındaki var olan altı denetleyici, Web'de var olan `Views/Warehouse/**` ekranları (O-1: var olan işlere dokunulmaz).
- `docs/analysis/contracts/wms-bundle.openapi.yaml`, `warehouse-outbound.openapi.yaml` — yalnız CT tek yazıcı adımı.
- `services/Diten.AuthService/**` — rol eşlemesi Auth'un (Ali; XMC-001).
- `frontend/Diten.Web/Views/Shared/_LayoutTenantShell.cshtml`, `_Layout.cshtml` — değişmez; importmap sayfanın `Scripts` bölümünde durur.
- `frontend/Diten.Web/wwwroot/assets/vendor/libs/**` — yalnız yeni `three/` klasörü eklenir; başka kütüphaneye dokunulmaz.
- `.antigravity/**`, `execution/registries/**`, `execution/approvals/**`, archive — CT / kullanıcı onayı.

## 7. Dependencies

| Bağımlılık | Tür | Durum (ölçüldü, HEAD `c77022209`) | Kullanım |
|---|---|---|---|
| LOCATION koleksiyonu (MOD-0173-FU02) | DL-1 HARD, yalnız okuma | `Location` + `ix_location_ancestors` var (§19.2 G-1, G-4) | gözlerin ve bölgelerin okunması |
| `inventory_balances` (MOD-0173) | DL-1 HARD, yalnız okuma | `ix_tenant_le_location` var (§19.2 G-4) | doluluk toplaması |
| **XMC-FU02-01 — MOD-0173 sahibine bilgi** | DL-1 kabul kapısı (bilgi, onay değil) | yok | MOD-0178 iki koleksiyonu kendi Find-only okuyucusuyla okur (emsal MOD-0179 `ThirdPartyWarehouseReader`, MOD-0182 `ScanContextReader`); MOD-0173 dosyası değişmez |
| WMS-BUNDLE eklemeli sürüm | **DL-1 kabul kapısı** (CT tek yazıcı adımı) | 1.3.0 FROZEN (`docs/analysis/contracts/wms-bundle.openapi.yaml:112-113`); sıradaki eklemeli sürüm MVP-6 Item adımına ayrılmış (aynı dosya 1.3.0 changelog'u: "the MVP-6 Item step is the next additive version (WMS-BUNDLE 1.4.0 …)") | `/layout-view` yolu + şema; sürüm numarası CT'nin dondurma sırasıyla (K-2) |
| Gateway `/api/warehouse/{everything}` | DL-1 HARD | var (`gateway/Diten.ApiGateway/ocelot.json:1153-1170`; ebeveyn DL-8) | yeni uç ek rota istemez — dilim başında canlı ölçülür (AC-15) |
| Auth: yeni anahtarın rollere dağılımı | DL-2 canlı tur kapısı (XMC-001, Ali) | bu HEAD'de `PUTAWAY-PICKING-PACKING` hibe profili kodda yok (`git grep` 0); MOD-0018-FU31 registry'de `ready-for-dev` (`execution/registries/module-id-registry.md:94`); FU31 profilinin manifestte yeni çıkan bir okuma anahtarını Admin / Viewer / üç depo rolüne nasıl dağıttığı **ölçülmedi** | K-6 |
| `inventory.locations.read` (depo seçici) | DL-2 yumuşak | `LocationPickerSource.ActiveWarehousesAsync` kullanıcının token'ıyla `/api/locations` okur (`frontend/Diten.Web/Models/Inventory/LocationPickerSource.cs:29-34`) | anahtar yoksa seçici "depolar okunamadı" der, sabit liste yok (K-5) |
| `inventory.stock.read`, `trace.lots.read`, ürün ana verisi okuma anahtarı | DL-4 yumuşak | var olan uçlar | göz paneli; anahtar yoksa ilgili bölüm çizilmez / "çözülemedi" (§8.4) |
| Three.js (MIT) | **DL-3 başlama kapısı** | depoda yok (`wwwroot/assets/vendor/libs/` 58 klasör, `three` yok) | sürüm ve indirme sahip onayı (O-3, K-8) |
| MOD-0178 S3 ekran desenleri | emsal | `Views/Warehouse/WarehouseIntegration/Index.cshtml:26-35` (UAS-001 + şirket seçici), `WarehouseActivity/` (Slim liste + QuickView) | DL-2 / DL-4 |

## 8. Runtime Constraints

### 8.1 Göz kodu ayrıştırıcısı

- **Kaynak düzen:** `LocationHierarchyRules.PlanBulkBins` ve `BulkBinPlan.Codes()`
  (`services/Diten.InventoryService/src/Diten.InventoryService.Domain/Rules/LocationHierarchyRules.cs:75-157`): koridor ya tek harf
  `A`–`Z` ya da 1–3 hane (alt sınırın yazıldığı genişlikte sıfır dolgulu — `:122-125`); raf ve seviye `01`–`99`; pozisyon `01`–`99`, her
  seviyede 1'den başlar (`:154`). Biçim `{AISLE}-{RACK:00}-{LEVEL:00}-{POS:00}` (`:15`, `:155`).
- **Ayrıştırıcı katıdır (O-5):** `BinCodeLayout.TryParse(code, out BinSlot slot)` yalnız şu düzeni kabul eder (CT önerisi; ifade düzeni K-3):
  `^([A-Z]|[0-9]{1,3})-(0[1-9]|[1-9][0-9])-(0[1-9]|[1-9][0-9])-(0[1-9]|[1-9][0-9])$`. Ayrıştırma `Code` üzerinde yapılır
  (`CodeNormalized` değil). Elle açılan küçük harfli kod (`a-01-01-01`; `CodePattern` küçük harfe izin verir — `:132-133`) **yerleşimsiz**dir.
  `00`, tek haneli raf (`A-1-01-01`), iki harfli koridor, dört haneli koridor, beşinci parça, baş / son boşluk, önek (`WH2-A-01-01-01`)
  yerleşimsizdir. Önekli kodlar katı kalır; ikinci depoda önekli kodların yerleşimsiz düşmesi **bilinen sınırdır** (O-5; kod kiracı + şirket
  içinde tekil — `InventoryIndexConfiguration.cs:166-167`).
- **Gidiş-dönüş:** `PlanBulkBins`'in ürettiği her kod ayrışır ve `BinSlot`'tan biçimlenen kod girdiyle bayt-eşittir (AC-2).
- **Sıra (CT önerisi, K-3):** harf koridorlar `A`→`Z`, sonra hane koridorlar sayısal artan (eşitlikte kısa yazım önce: `1` < `01` < `001`
  — ayrı koridorlardır); sonra raf, seviye, pozisyon artan.
- Ayrıştırıcı sunucudadır (DL-1); Web yanıttaki `aisle / rack / level / position`'ı kullanır, kodu yeniden ayrıştırmaz.

### 8.2 Toplu okuma ucu ve sorgu planı

`GET /api/warehouse/layout-view?warehouseId={uuid}&zoneId={uuid}&includeInactive={true|false}` — CT önerisi (ad K-1). Kapsam token'ın
kiracısı + seçili şirket (`X-Legal-Entity-Id`, W-0173-02); başka şirketin ya da kiracının düğümü **404** (MOD-0178 ailesinin kuralı —
§19.2 G-9; LOCATION'ın 403 `CROSS_LE_FORBIDDEN` deseni burada kullanılmaz).

1. **Depo:** `Scope & Id = warehouseId`. Yoksa ya da `Type ≠ Warehouse` → 404 `UNKNOWN_LOCATION` (InventoryErrorCodes'tan, yeni kod yok —
   `WarehouseErrorCodes.cs:4-6` kuralı). *"Warehouse değilse 404" CT önerisidir* (K-1).
2. **Bölge (isteğe bağlı):** `Scope & Id = zoneId & AncestorIds ∋ warehouseId & Type ∈ {Zone, StorageLocation}`; değilse 404 `UNKNOWN_LOCATION`.
3. **Göz sayısı ve bölge listesi:** kök = `zoneId ?? warehouseId`. `CountDocuments(Scope & AncestorIds ∋ kök & Type = Bin & Status ∈ S)`;
   `S` = `{Active}`, `includeInactive=true` ise `{Active, Inactive}`; `Archived` ve silinmiş hiçbir zaman (CT önerisi, K-7). `scopes[]`:
   depo altındaki `Zone` / `StorageLocation` düğümleri + gözlerin `ParentId`'ye göre sayımı (toplama; `ix_location_parent` / `ix_location_ancestors`).
4. **Eşik:** göz sayısı > `WarehouseLayoutViewOptions.MaxBins` → 200 + `requiresScope: true`, gözler okunmaz (bellek ve yanıt boyutu sınırı).
   Varsayılan `MaxBins` = 50 000 hedefi — **ölçülmedi**, eşik §8.7 ölçümünden sonra kesinleşir (K-4). Bölge de eşiği aşarsa aynı yanıt;
   v1'de daha dar kapsam yoktur (bilinen sınır).
5. **Gözler:** `Find(Scope & AncestorIds ∋ kök & Type = Bin & Status ∈ S)`, yalnız `Id, Code, Status, ParentId` izdüşümü.
6. **Göz olmayan düğümler:** kök + kök altındaki `Type ≠ Bin` düğümler (yalnız `stockOnNonBin` için).
7. **Doluluk:** `inventory_balances` üzerinde `Aggregate`: `$match BalanceScope & OnHand ≠ 0 & LocationId ∈ {5 ve 6'nın kimlikleri, "D" biçimli}`
   → `$group _id: LocationId` (`rows` sayısı, (`SkuId`,`SkuLevel`) / `LotId` / `BaseUomId` kümeleri, `OnHand` toplamı). **LocationId ile
   toplanır** — `WarehouseId` ağaçtan sapabilir (K-10 varlık kuralı bunu ayrıca sayar: `LocationRepository.cs:281-282`).
   `stockOutsideTree` (yalnız depo kapsamında): `BalanceScope & OnHand ≠ 0 & WarehouseId = warehouseId & LocationId ∉ ağaç` satır sayısı.
   Bu satırların bugün var olup olmadığı **ölçülmedi**. 50 000 kimlikli `$in` yerine `WarehouseId` + bellekte eşleme planı DL-1'de
   `explain()` ile karşılaştırılır (§8.7); seçilen plan kabul kaydına yazılır.
8. **Ayrıştırma ve sıralama** §8.1; yanıt §4.1.

Uç tek GET'tir; gövde, `Idempotency-Key`, `If-Match` yoktur. Bütün okumalar aynı `CancellationToken`'la yürür.

### 8.3 Doluluk

- **Dolu = `OnHand ≠ 0` olan en az bir bakiye satırı, stok durumu ne olursa olsun** — LOCATION'ın stok varlığı kuralıyla aynı (K-10,
  LOC-09: `LocationRepository.cs:265-288`). MOD-0178'in kendi stok okuyucusu `OnHand > 0` kullanır (`WarehouseStockReads.cs:27-29`); defter
  negatif satır yazmaz, yalnız eski / taşınmış veri taşıyabilir (`StockPresenceTests.cs:218-219`). Seçim CT önerisidir (K-9).
- Kapasite alanı olmadığı için yüzde, renk skalası ya da "dolu oranı" yoktur (O-6). Bloke / KK işareti yoktur (O-6); bloke stok da "dolu"dur.
- `qty` yalnız tek birimde; birden çok birimde "N birim" yazılır, toplam yazılmaz.

### 8.4 Göz paneli

Yeni uç yok (O-8). Web proxy eylemi `GET /Warehouse/WarehouseView/api/bin/{locationId}` sunucu tarafında:
1. `GET /api/inventory/balance?locationId={id}&page=1&pageSize=200` (`inventory.stock.read`; `InventoryController.cs:92-106`); `OnHand ≠ 0`
   satırları gösterilir. Satır sayısı 200'ü aşarsa ilk 200 ve "toplam N; ilk 200 gösteriliyor" (`total` yanıttan; `MaxPageSize = 200` —
   `InventoryContract.cs:30`).
2. Ürün / SKU adları `MasterLabelResolver.ResolveAsync` ile (sayfadaki kimlikler, tek çağrı kümesi). Çözücü eksik adı ham kimlikle gösterir
   (`frontend/Diten.Web/Models/Inventory/MasterLabelResolver.cs:5`); bu ekranda GUID gösterilmez → "Ad okunamadı" metni (CT önerisi).
3. Lot no `LotNumberResolver.ResolveAsync` ile — **ayrık SKU başına tek TRACE çağrısı** (`frontend/Diten.Web/Models/Traceability/LotNumberResolver.cs:26-32`;
   SKU başına ilk 200 lot okunur — `:16`; 200'den fazla lotlu SKU'da bazı lotlar "çözülemedi" kalır, bilinen sınır).
   Kullanıcıda `trace.lots.read` yoksa TRACE çağrılmaz, lot hücresi "çözülemedi" der.
4. Kullanıcıda `inventory.stock.read` yoksa adım 1–3 çağrılmaz; panel yalnız uç yanıtındaki göz bilgisini (kod, koridor / raf / seviye /
   poz, durum, `occ` özeti) gösterir, stok satırları bölümü **çizilmez** (UAS-001).
5. v1'de panel satırları (`SkuId`, `SkuLevel`, `LotId`, `BaseUomId`) üzerinden `OnHand` toplanır; **stok durumu sütunu yoktur** (O-6'nın
   panel için okunuşu — K-11).

### 8.5 3D sahne

- **Yalnız sahne ESM'dir (O-3).** `scene.module.js` Three.js'i importmap'teki çıplak ad (`three`) üzerinden alır; `index.js` (IIFE) veriyi okur,
  tabloyu, yerleşimsiz listesini ve paneli yönetir ve sahneye `window.WarehouseViewScene` köprüsüyle (CT önerisi) veri / seçim verir.
  Modül betiği ve importmap yalnız izinli ve WebGL'li istemcide yüklenir.
- **Eşleme saf fonksiyondur** (`layout-rules.js`, IIFE + `module.exports` — `OutboundShipments/rules.js` deseni): `placed[]` → örnek
  dizisi (`instanceId` → göz kimliği) ve dönüşüm matrisleri. Koridor sırası §8.1; raf X ekseninde, seviye Y'de, pozisyon rafın içinde X'te;
  aralık sabitleri görseldir (fiziksel ölçü yok — lejantta "şematik, ölçekli değil"). **Koridor yüzü (O-9):** v1'de her koridor tek sıra
  raf olarak, aynı yöne bakar; tek / çift raf karşılıklı dizilimi K-5'tir.
- **Performans kuralları:** gözler için **tek `InstancedMesh`** (durum rengi örnek rengiyle); **istek üzerine çizim** — sürekli
  `requestAnimationFrame` döngüsü yok, yalnız kamera hareketi, seçim, boyut değişimi bir kare ister (birleştirilmiş); **raycast yalnız
  tıklamada** (sürüklemeden ayırt edilir), üzerine gelmede yok. Yerleşimsiz gözler sahnede yoktur.
- **Renk tek başına anlam taşımaz:** boş / dolu / pasif / seçili lejantta metinle; seçili göz renk dışı bir vurguyla (çerçeve / ölçek) da
  ayrılır. Renk kontrastı ölçülmedi (DL-3 canlı turunda ölçülür).

### 8.6 Erişilebilirlik ve düşüş

- **Tablo, sahnenin erişilebilir eşdeğeridir:** aynı veriyi taşır (kod, koridor, raf, seviye, poz, durum metni, SKU / lot sayısı, miktar);
  sahnesiz de tam çalışır. Tablo satırından seçim sahnede aynı gözü vurgular, sahnede seçim tabloda satırı vurgular ve paneli açar (DL-3 / DL-4).
- **WebGL yoksa** (`webgl2` / `webgl` bağlamı alınamaz) ya da modül yüklenemezse: sahne alanı yerine kısa açıklama, tablo varsayılan görünüm;
  hata yok, yeniden deneme döngüsü yok.
- **Klavye:** sahnenin klavye yolu tablodur (DataTable v2 klavyesi); "Sahne / Tablo" geçişi ortak kısayol katmanına kaydedilir
  (`DitenShortcuts.register`; sayfa kendi `keydown` dinleyicisini yazmaz — `.antigravity/rules/page-help-and-keyboard.md:23`). Tuvalde ok
  tuşuyla gezinme v1'de yok (K-12).
- **`aria-live="polite"`** bölge: yükleme özeti ("N göz, M dolu, K yerleşimsiz") ve seçim ("Göz A-01-02-03: dolu, 3 SKU").
- **`prefers-reduced-motion: reduce`:** kamera geçişleri anlık; canlandırma yok.
- **RTL:** düzen `_LayoutTenantShell`'in `dir`'iyle (`_LayoutTenantShell.cshtml:33`); yeni CSS mantıksal özelliklerle (`margin-inline-*`,
  `inset-inline-*`); sahne aynalanmaz (koridor `A` her dilde aynı yerde), lejant ve araç çubuğu aynalanır.
- **Dar ekran (375 px):** sahne alanı küçülür; tablo ve panel tam genişlik.
- **Rol İzinleri satır adı:** yeni anahtar Rol İzinleri ekranında 7 dilde adıyla çizilir; aksi halde `role-assignments-label-ledger.test.js`
  kırmızıdır (`frontend/Diten.Web/tests/role-assignments-label-ledger.test.js:5-9`). Satır kodu üretim `PermLabel.split`'inden ölçülür (ölçülmedi).

### 8.7 Performans ölçüm planı

Hiçbir eşik ölçülmeden yazılmaz; ölçüm kayıtları dilim kabul kaydına girer.

| Ölçüm | Nasıl | Boyutlar | Dilim |
|---|---|---|---|
| Uç süresi p50 / p95 (soğuk + sıcak) | InventoryService testi gerçek replica set'le; fikstür `PlanBulkBins` ile 1 000 / 10 000 / 50 000 göz, gözlerin ~%30'unda bakiye | 3 boyut × 2 sorgu planı (§8.2 adım 7) | DL-1 |
| Sorgu planı | `explain("executionStats")` — kullanılan indeks adları, okunan belge / anahtar sayısı | aynı | DL-1 |
| Yanıt boyutu | ham bayt; Gateway ve Web üzerinden sıkıştırılmış bayt (sıkıştırmanın açık olup olmadığı **ölçülmedi**) | aynı | DL-1 / DL-2 |
| Web proxy + tablo çizimi | DL-2 canlı tur; DataTable v2 istemci modunda ilk çizim ve süzme süresi | 1k / 10k / 50k | DL-2 |
| Sahne | ilk görüntüye süre, kamera döndürmede kare süresi, boşta kare sayısı = 0 (istek üzerine çizim), tıklama → seçim gecikmesi, tarayıcı belleği | 1k / 10k / 50k; ölçüm makinesi ve tarayıcı kayda yazılır | DL-3 |

Sonuca göre K-4 (`MaxBins`, bölge seçimi zorunluluğu eşiği) kesinleşir; 50 000'de hedef karşılanmazsa eşik düşer, paket revizyonu olur.

## 9. Layout & Shell Contract

- `shell: tenant` → `Views/Warehouse/WarehouseView/Index.cshtml` Razor bloğunda **`Layout = "_LayoutTenantShell";` AÇIKÇA** yazılır
  (emsal `Views/Warehouse/WarehouseIntegration/Index.cshtml:14`). Partial'lar Layout taşımaz.
- `ViewData["PageCode"] = "WAREHOUSEVIEW"` (UXH-001 "?" paneli).
- **UAS-001:** `Perms.Has(WarehousePermissionKeys.LayoutViewRead)` yoksa yalnız `<partial name="_AccessDenied" … />` ve `return;` — başlık,
  seçici, tablo, sahne alanı, importmap, modül betiği çizilmez; yönlendirme yok (emsal aynı dosya `:26-30`).
- Şirket seçici: W-0173-02 bileşeni olduğu gibi (`CompanySelection.ResolveAsync` — emsal `:33-39`).
- **Golden Reference kararı (alan sayımı):** kullanıcının doldurduğu form yok → `form_field_count: 0` → **slim** (salt okunur Slim liste
  deseni; seçiciler süzgeçtir, form alanı sayılmaz). Sapmalar §11'de adlarıyla.
- Bölüm sırası (Slim): ① `_Filter` (depo, bölge, pasifleri göster) → ② sahne alanı (DL-3) → ③ `_Unplaced` → ④ `_DataTable` → ⑤ `_DetailsQuickView` (DL-4).
  BulkActionBar yok (seçim / toplu işlem yok).

## 10. Backend File Convention

Golden Reference Slim klasör düzeni; yalnız sorgu tarafı (yazma komutu olmadığı için `Commands/` ve `Handlers/CommandHandlers/` **yoktur**):

```text
services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/WarehouseLayoutView/
├── Queries/
│   └── GetWarehouseLayoutViewQuery.cs              (sealed record, IRequest<Response<WarehouseLayoutViewDto>>)
├── Handlers/
│   └── QueryHandlers/
│       └── GetWarehouseLayoutViewHandler.cs         (sealed class; Query soneki YOK)
├── Validators/
│   └── GetWarehouseLayoutViewValidator.cs           (Query soneki YOK; emsal Features/Inventory/Validators/GetBalanceValidator.cs)
└── WarehouseLayoutViewModels.cs                     (tek dosyada bütün yanıt DTO'ları)
services/Diten.InventoryService/src/Diten.InventoryService.Domain/Rules/BinCodeLayout.cs                         (saf; BinSlot ile)
services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/Warehouse/Ports/IWarehouseLayoutReader.cs
services/Diten.InventoryService/src/Diten.InventoryService.Application/Features/Warehouse/WarehouseLayoutViewOptions.cs
services/Diten.InventoryService/src/Diten.InventoryService.Persistence/Warehouse/WarehouseLayoutReads.cs        (Find / Aggregate / CountDocuments)
services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/Warehouse/WarehouseLayoutViewController.cs
```

- Denetleyici `Controllers.Warehouse` ad alanındadır; bu yüzden `WmsBundleContractTests.Every_served_warehouse_route_is_an_operation_with_its_permission_key`
  yolu WMS-BUNDLE'da arar ve sayıyı sabitler (`WmsBundleContractTests.cs:429-460`, `:455` `20 + 2 + 26`) → yeni yol CT sözleşme adımıyla
  girer ve sayı bir artar. Denetleyiciyi başka ad alanına koyup bekçiden kaçmak **yasaktır** (CT önerisi; K-2).
- "Tek dosyada birden fazla public tür" yasağı: `BinCodeLayout` ve `BinSlot` ayrı dosyalarda (`BinSlot.cs`) ya da `BinSlot` iç içe tür —
  geliştiricinin ilk ölçümü (var olan `LocationHierarchyRules.cs:143` `BulkBinPlan`'ı aynı dosyada tutuyor; emsal sayılmaz).
- İşleyicide iş kuralı yok: ayrıştırma `BinCodeLayout`'ta, kapsam ve sorgu okuyucuda (`.antigravity/rules/handler-design.md`).

## 11. Frontend File Contract

```text
frontend/Diten.Web/Views/Warehouse/WarehouseView/                  (Slim liste seti, salt okunur)
├── Index.cshtml                (Layout = "_LayoutTenantShell" AÇIKÇA; UAS-001; DL-3'te sahne alanı + importmap)
├── _Filter.cshtml              (depo, bölge, "pasifleri göster" — süzgeç, form değil)
├── _DataTable.cshtml           (data-dt-standard="v2", data-dt-data-mode="client", skeleton)
├── _Unplaced.cshtml            (yerleşimsiz gözler + göz olmayan stok düğümleri — DL-2)
├── _Scene.cshtml               (DL-3: canvas, lejant, düşüş metni, importmap + modül betiği)
├── _DetailsQuickView.cshtml    (DL-4: göz paneli)
├── _IndexL10n.cshtml
└── WarehouseViewIndex.cs       (marker)
frontend/Diten.Web/wwwroot/assets/js/Warehouse/WarehouseView/
├── index.js                    (IIFE — veri, tablo, yerleşimsiz, panel, sahne köprüsü)
├── index.l10n.js
├── layout-rules.js             (IIFE + module.exports — saf: eşleme, sıralama, durum metni, duyuru metni)
└── scene.module.js             (DL-3, ESM — yalnız sahne)
frontend/Diten.Web/wwwroot/assets/vendor/libs/three/<sürüm>/ (DL-3; LICENSE dahil)
frontend/Diten.Web/Resources/Views/Warehouse/WarehouseView/WarehouseViewIndex.{en,tr,fr,es,zh,ar,ru}.resx
frontend/Diten.Web/Controllers/WarehouseViewController.cs        (sayfa; warehouses; api/layout; DL-4 api/bin/{locationId})
frontend/Diten.Web/Models/Warehouse/WarehouseLayoutDtos.cs
```

**Bilinçli sapmalar (onayla kabul edilir):**
- **G-FU02-01** — `_CreateEditOffcanvas.cshtml` yok: ekran salt okunurdur, form yoktur (emsal ebeveyn §11.5: PickTasks'ta oluşturma
  offcanvas'ı yok, S3 listeleri salt okunur).
- **G-FU02-02** — Slim setine ek partial'lar `_Scene.cshtml`, `_Unplaced.cshtml` ve ek betikler `layout-rules.js`, `scene.module.js`.
- **G-FU02-03 — ESM istisnası (O-3):** `frontend-js-standard.md:25` her modülün `index.js`'ini IIFE ister; `index.js` IIFE kalır, **yalnız**
  `scene.module.js` ESM'dir (Three.js r160+ yalnız ESM dağıtılıyor — tasarım notu; sürüm seçilince ölçülür, K-8). importmap sayfanın
  `Scripts` bölümündedir (`_LayoutTenantShell.cshtml:700`); kabukta importmap ya da modül betiği yok (bu HEAD'de `grep` 0) — modül
  yüklemeden önce tek importmap. Web'de `.cs` içinde `Content-Security-Policy` başlığı bulunmadı (`grep` 0); başka katmanda CSP olup olmadığı
  ölçülmedi.
- **G-FU02-04** — tablo veriyi ayrı bir sayfalı uçtan değil, `layout-view` yanıtından alır (istemci modu; `data_mode_max_rows` = `MaxBins`).
  "Yeni" düğmesi, BulkActionBar, satır eylem menüsü yok; dışa aktarma `DtDefaults.exportButtons` standardıyla (yalnız görünen veri).

**Yeni resx anahtarları (öneri; kesin liste dilim kabulünde):** `WarehouseViewTitle`, `Filter.*` (depo, bölge, pasifleri göster, "depolar
okunamadı"), `Counts.*`, `Status.*` (boş, dolu, pasif), `Table.*` (sütunlar, boş durum), `Unplaced.*` ("Bu gözlerin kodu
{AISLE}-{RAF}-{SEVİYE}-{POZ} biçiminde değil; sahnede gösterilmez", "Göz olmayan düğümde stok", "Depo ağacı dışında stok satırı: {0}"),
`RequiresScope` ("Bu depoda {0} göz var; görüntülemek için bir bölge seçin"), `Scene.*` (lejant, "şematik, ölçekli değil", WebGL yok metni,
"Sahne / Tablo"), `Live.*` (duyurular), `Panel.*` (DL-4: başlık, sütunlar, "Ad okunamadı", "çözülemedi", "toplam {0}; ilk 200 gösteriliyor"),
`Shortcuts.*` (kısayol açıklaması), `Company*` (şirket seçici — emsal). Kiracı modülü → **7 dil**; bir dil eksikse dilim bitmemiştir.

## 12. Validation Rules

Kullanıcı formu yok; doğrulanan, uç ve proxy girdileridir.

| Girdi | Required | Kural | Yer | Hata |
|---|---|---|---|---|
| `warehouseId` | Evet | UUID | `GetWarehouseLayoutViewValidator` | 400 `INVALID_REQUEST` |
| `warehouseId` | — | kapsamda var + `Type = Warehouse` + silinmemiş | işleyici (okuyucu) | 404 `UNKNOWN_LOCATION` |
| `zoneId` | Hayır | UUID | doğrulayıcı | 400 `INVALID_REQUEST` |
| `zoneId` | — | kapsamda var + `AncestorIds ∋ warehouseId` + `Type ∈ {Zone, StorageLocation}` | işleyici | 404 `UNKNOWN_LOCATION` |
| `includeInactive` | Hayır | `true` / `false` (büyük / küçük harf kuralı var olan WMS okuma uçlarıyla aynı — geliştiricinin ilk ölçümü) | doğrulayıcı | 400 `INVALID_REQUEST` |
| Bilinmeyen sorgu parametresi | — | yok sayılır (var olan WMS GET uçlarının davranışı — ölçülecek) | — | — |
| Web `api/layout` | — | `warehouseId` / `zoneId` `WarehouseProxy.TryId` ile (Gateway'e gitmeden) | Web proxy | 400 |
| Web `api/bin/{locationId}` (DL-4) | — | `TryId` | Web proxy | 400 |

## 13. Failure Path to Verify

| Senaryo | Beklenen |
|---|---|
| Yetkisiz kullanıcı (`warehouse.layout-view.read` yok) — sayfa | yalnız `_AccessDenied`; başlık, seçici, tablo, sahne, importmap, modül betiği yok; yönlendirme yok (AC-17) |
| Yetkisiz kullanıcı — doğrudan API / proxy | servis 403; Web proxy 403 ve Gateway çağrılmaz (AC-1, AC-17) |
| Başka kiracının depo kimliği | 404 `UNKNOWN_LOCATION`; gövde başka hiçbir bilgi taşımaz (AC-7) |
| Aynı kiracının başka şirketinin depo kimliği | 404 `UNKNOWN_LOCATION` (MOD-0178 ailesi; 403 değil) (AC-7) |
| Depo kimliği bir Zone / Bin | 404 `UNKNOWN_LOCATION` (CT önerisi, K-1) (AC-7) |
| `zoneId` başka deponun bölgesi / Bin / Warehouse | 404 `UNKNOWN_LOCATION` (AC-7) |
| Eksik / bozuk parametre | 400 `INVALID_REQUEST` (AC-8) |
| Şirket seçilmemiş (token şirketsiz, seçim yok) | sayfada şirket seçici uyarısı; proxy Gateway'e gitmez (emsal `WarehouseIntegrationController.cs:64`) (AC-18) |
| Göz sayısı eşik üstü | 200 `requiresScope: true`; ekranda bölge seçimi istenir, kısmi çizim yok (AC-9, AC-21) |
| Biçime uymayan gözler | `unplaced[]`'te, sayı belirgin; sahnede yok (AC-3, AC-20) |
| Depo boş (göz yok) | 200, sayılar 0, "Bu depoda göz yok" (AC-3) |
| Eşzamanlı yazma (okuma sırasında putaway / sayım) | tutarlılık garantisi yok, `asOf` gösterilir; yenile düğmesi yeniden okur (salt okunur — concurrency çatışması yok) (AC-14) |
| Mongo erişilemez / zaman aşımı | 503 / 500 servis standardıyla; Web genel hata metni, yalnız durum + kod + korelasyon günlükte (AC-12) |
| WebGL yok / modül yüklenemedi | tablo varsayılan, açıklama metni, hata yok (AC-29) |
| Panel — `inventory.stock.read` yok | stok satırları bölümü çizilmez, balance çağrılmaz (AC-34) |
| Panel — `trace.lots.read` yok | lot hücresi "çözülemedi", TRACE çağrılmaz (AC-35) |
| Panel — ürün ana verisi okunamadı | "Ad okunamadı", GUID gösterilmez (AC-33) |
| Panel — göz silinmiş / başka şirkete ait | balance boş ya da 404 → "Bu göz okunamadı" (AC-33) |

## 14. Authorization Convention

- **Yeni anahtar: `warehouse.layout-view.read`** (O-7) — PKS-001 dilbilgisine uyar (üç kesim, küçük harf, kesim içi tire; eylem Tier 1
  `read`). `warehouse.*` ad alanı MOD-0178'indir (`.antigravity/rules/permission-key-standard.md` §4 tablosu, `warehouse.*` satırı); anahtar
  adlı alt ad alanlarından (`warehouse.waves.*`, `warehouse.barcode.*`, `warehouse.third-party-logistics.*`) hiçbirinde değildir → **PKS-001'e
  yeni satır gerekmez**, `.antigravity` değişmez (doğrulandı: §4 tablosu ve istisna cümlesi bu HEAD'de okundu).
- Politika: `[Authorize]` + `[HasPermission(WarehousePermissions.LayoutViewRead)]` (`AuthorizationGuardTests` her eylemi ölçer). Aktör
  `tenant_user`; servis-servis token'ı yok.
- **Panel alt çağrıları kendi anahtarlarıyla:** `inventory.stock.read` (balance), `trace.lots.read` (lot no), ürün ana verisi okuma anahtarı
  (adlar). Manifest yalnız `warehouse.*` bildirir; dış anahtarlar bildirilmez (ebeveyn §14.1, `ManifestNamespaceOwnershipTests`).
- Web: sayfa ve her proxy eylemi anahtarı sunucuda yeniden ister (`_permissions.Has` — emsal `WarehouseIntegrationController.cs:43`, `:50`);
  panel eylemi `inventory.stock.read` yoksa balance'ı çağırmaz.
- Manifest: DL-1'de `ApiPermissions` (Tenant) — sayfasız ilk dilim emsali; DL-2'de `WAREHOUSEVIEW` sayfasının `RequiredPermission`'ı olur,
  `ApiPermissions` yeniden boşalır (`WarehouseRegistrationTests.cs:100` bunu sabitler). Sayfada eylem yok (salt okunur; S3 emsali).
- **Rol dağılımı (K-6, XMC-001 Auth):** CT önerisi — Admin, Viewer, `WarehouseSupervisor`, `ShippingPlanner`, `WarehouseOperator` alır
  (yanıt kişisel veri taşımaz; Q-10a'nın Viewer dışlaması bu anahtara uygulanmaz). Bugünkü eşitlemede Viewer modülün okuma anahtarlarını
  alır (ebeveyn §14.2'nin ölçümü, `EntitlementPermissionSyncService`); FU31 hibe profilinin davranışı ölçülmedi.

## 15. Gateway / API Routing Decision

- **Gateway değişikliği gereksiz; `ocelot.json`'a dokunulmaz (O-8).** `/api/warehouse/{everything}` → `localhost:5067`, GET dahil
  (`gateway/Diten.ApiGateway/ocelot.json:1153-1170`). DL-1'in ilk adımı canlı ölçümdür: Gateway 5000 üzerinden `GET /api/warehouse/layout-view`
  çağrısı servise ulaşır (izinsiz 403, izinli 200) ve `git diff -- gateway/` boştur (AC-15).
- Rota kapsama testi (`gateway/Diten.ApiGateway.Tests/Mod0178WarehouseRouteTests.cs`) yeni yolu satır olarak isteyebilir — isteğe bağlı
  integration-agent görevi (INT-FU02-01); bu paket yazmaz.
- **WMS-BUNDLE:** yeni yol + `x-permission: warehouse.layout-view.read` + yanıt şeması eklemeli yeni sürümde (CT tek yazıcı adımı; sürüm
  numarası dondurma sırasıyla — 1.3.0 changelog'u bir sonraki eklemeli sürümü MVP-6 Item adımına ayırmış; K-2). Var olan hiçbir yol, şema,
  zorunlu liste, durum kodu değişmez; additive bekçisi yeşil kalır.

## 16. Acceptance Criteria

Her bekçi maddesi **üretim koduna karşı** ölçülür ve adlı sabotaj kanıtı ister: ilgili üretim satırı geçici bozulur, test kırmızıya döner,
bozma geri alınır. Sabotaj kimlikleri `S-FU02-n` biçimindedir (§24).

- [ ] AC-1 (zorunlu) — DL-1: `GET /api/warehouse/layout-view` yalnız GET'tir ve `[HasPermission("warehouse.layout-view.read")]` taşır; anahtarsız kullanıcı 403 alır, okuyucu çağrılmaz. Anahtar `WarehousePermissions.Implemented`'tadır ve DL-1'de manifest `ApiPermissions`'ında (Tenant) bildirilir. Sabotaj **S-FU02-1:** `[HasPermission]` kaldır → `AuthorizationGuardTests` kırmızı.
- [ ] AC-2 (zorunlu) — DL-1: `BinCodeLayout.TryParse` §8.1 düzenini katı uygular; `PlanBulkBins` ile üretilen her kod (harf koridor A–Z, hane koridor `1`–`12` ve `001`–`003`, raf / seviye / poz 01–99 sınırları) ayrışır ve yeniden biçimlenen kod bayt-eşittir; ret tablosu (`A-1-01-01`, `A-00-01-01`, `a-01-01-01`, `AB-01-01-01`, `1234-01-01-01`, `A-01-01-01-01`, ` A-01-01-01`, `WH2-A-01-01-01`, `A-01-01-100`) yerleşimsizdir. Sabotaj **S-FU02-2:** raf kesimini `[0-9]{1,2}` yap ya da `00`'a izin ver → ret tablosu kırmızı.
- [ ] AC-3 (zorunlu) — DL-1: uç kapsamdaki gözleri `placed[]` (§8.1 sırasıyla, `aisle / rack / level / position` dolu) ve `unplaced[]` (kod sıralı) olarak döner; `counts.bins = placed + unplaced`, `occupied + empty = bins`; göz yoksa 200 ve sayılar 0. Sabotaj **S-FU02-3:** sıralamada hane koridorları ordinal (dize) sırala → `10` / `9` sıra testi kırmızı.
- [ ] AC-4 (zorunlu) — DL-1: doluluk `OnHand ≠ 0` satırlarından, `LocationId` ile toplanır; her stok durumu sayılır; `OnHand = 0` satırı gözü dolu yapmaz; `occ.rows / skus / lots / uoms` fikstürle birebir; `qty` yalnız `uoms = 1` iken vardır ve toplamdır, iki birimde yoktur. Sabotaj **S-FU02-4:** `OnHand ≠ 0` süzgecini kaldır → sıfır satırlı göz testi kırmızı; **S-FU02-5:** `uoms = 1` koşulunu kaldır → iki birim testi kırmızı.
- [ ] AC-5 (zorunlu) — DL-1: kapsam altındaki göz olmayan stoklu düğümler (stoklanabilir `StorageLocation`, depo düğümünün kendisi) `stockOnNonBin[]`'de; depo kapsamında `WarehouseId = depo` olup `LocationId`'si ağaç dışında ya da boş olan satırlar `counts.stockOutsideTree`'dedir; bölge kapsamında bu üye yoktur.
- [ ] AC-6 (zorunlu) — DL-1: varsayılan yalnız `Active` gözler; `includeInactive=true` `Inactive`'i ekler; `Archived` ve silinmiş göz hiçbir koşulda gelmez. Sabotaj **S-FU02-6:** durum süzgecini kaldır → arşiv gözü testi kırmızı.
- [ ] AC-7 (zorunlu) — DL-1: başka kiracının, aynı kiracının başka şirketinin, var olmayan, `Type ≠ Warehouse` depo kimliği 404 `UNKNOWN_LOCATION`; depo altında olmayan ya da `Zone` / `StorageLocation` olmayan `zoneId` 404; 404 gövdesi düğüm adı / kodu taşımaz; başka şirketin gözü ve bakiyesi hiçbir yanıtta görünmez. Sabotaj **S-FU02-7:** okuyucunun `Scope()`'undan `LegalEntityId` (ayrıca `TenantId`) eşitliğini kaldır → kiracı / şirket testi kırmızı; **S-FU02-8:** `Type = Warehouse` denetimini kaldır → Zone kimliği testi kırmızı.
- [ ] AC-8 (zorunlu) — DL-1: `warehouseId` yok / UUID değil, `zoneId` UUID değil, `includeInactive` `true` / `false` değil → 400 `INVALID_REQUEST`, okuyucu çağrılmaz.
- [ ] AC-9 (zorunlu) — DL-1: kapsamdaki göz sayısı `MaxBins`'i aşınca 200 + `requiresScope: true`, `counts.bins` ve `scopes[]` dolu, `placed` / `unplaced` / `stockOnNonBin` boş ve göz / bakiye okuması yapılmaz (okuyucu çağrı sayacıyla); `MaxBins` seçenekten okunur. Sabotaj **S-FU02-9:** eşik denetimini kaldır → küçük `MaxBins`'li test kırmızı.
- [ ] AC-10 (zorunlu) — DL-1: özellik hiçbir şey yazmaz: `WarehouseLayoutReads.cs` `.Find(` / `.Aggregate(` / `.CountDocuments` dışında Mongo çağrısı, `$out` / `$merge` aşaması içermez; `Features/WarehouseLayoutView/` altında `Commands` / komut türü yoktur; uç çağrısı yerel olay, merkezi denetim kaydı ve outbox satırı üretmez (sayaçla). Sabotaj **S-FU02-10:** okuyucuya bir `UpdateOneAsync` ekle → mimari test kırmızı.
- [ ] AC-11 (zorunlu) — DL-1: yanıt JSON `null` taşımaz; uygulanmayan üye (`scope`, `occ`, `qty`, `stockOutsideTree`) yoktur; GUID'ler yalnız `id` / `parentId` üyelerindedir.
- [ ] AC-12 (zorunlu) — DL-1: WMS-BUNDLE'ın CT adımıyla dondurulan eklemeli sürümü `/layout-view` yolunu `x-permission` ile ve yanıt şemasını taşır; `Every_served_warehouse_route_is_an_operation_with_its_permission_key` yeni sayıyla yeşil, sürümler arası additive testi yeşil; uç yanıtı sözleşme şemasıyla doğrulanır. Sabotaj **S-FU02-12:** yanıta şemada olmayan bir üye ekle → şema doğrulaması kırmızı.
- [ ] AC-13 (zorunlu) — DL-1: §8.7'nin DL-1 ölçümleri (1k / 10k / 50k; p50 / p95; `explain` indeks adları; yanıt baytı; iki sorgu planı) kabul kaydına yazılmıştır ve seçilen plan adıyla gerekçelidir. Ölçüm eşik değildir; eşik K-4'tür.
- [ ] AC-14 (zorunlu) — DL-1: `asOf` sunucunun okuma başlangıcıdır (UTC); yanıt aynı isteğin içinde tutarlıdır ama tek işlem değildir — bu, sözleşme açıklamasında ve ekran yardımında yazılıdır.
- [ ] AC-15 (zorunlu) — DL-1: dilim başında Gateway 5000 üzerinden `GET /api/warehouse/layout-view` canlı ölçülür (anahtarsız 403, anahtarlı 200) ve dilim boyunca `git diff -- gateway/` boştur.
- [ ] AC-16 (zorunlu) — DL-2: `/Warehouse/WarehouseView` sayfası `Layout = "_LayoutTenantShell"` AÇIKÇA taşır; manifestte `WAREHOUSEVIEW` sayfası (nav'da, Scope Tenant, `RequiredPermission = warehouse.layout-view.read`, eylemsiz) vardır ve anahtar `ApiPermissions`'tan çıkar; `Nav.Page.WAREHOUSEVIEW` 7 dilde.
- [ ] AC-17 (zorunlu) — DL-2: anahtarsız kullanıcıya sayfa yalnız `_AccessDenied` çizer (başlık, seçici, tablo, sahne alanı, importmap, `<script type="module">` yok; yönlendirme yok); `warehouses` ve `api/layout` proxy eylemleri anahtarsız 403 döner ve Gateway'i çağırmaz. Sabotaj **S-FU02-17:** görünümdeki `Perms.Has` dalını sil → görünüm testi kırmızı; **S-FU02-18:** proxy'deki anahtar denetimini sil → proxy testi (sahte HTTP işleyicisi çağrılmadı) kırmızı.
- [ ] AC-18 (zorunlu) — DL-2: şirket seçici (W-0173-02) çalışır; depo seçici `LocationPickerSource.ActiveWarehousesAsync`'ten dolar; okunamazsa "depolar okunamadı" yazar ve sabit liste yoktur; bölge seçici yanıttaki `scopes[]`'ten (göz sayısıyla) dolar; "pasifleri göster" `includeInactive`'i yollar.
- [ ] AC-19 (zorunlu) — DL-2: tablo `data-dt-standard="v2"` ve `data-dt-data-mode="client"` taşır, `DtDefaults.create` ile kurulur; sütunlar kod, koridor, raf, seviye, poz, durum (metin), SKU sayısı, lot sayısı, miktar ("N birim" çok birimde); koridor ve durum süzgeci çalışır; GUID görünmez; `verify_datatable_page.py . --area Warehouse --module WarehouseView --format gaps` koşar ve her sapma sahibine sorulur (BL-440).
- [ ] AC-20 (zorunlu) — DL-2: yerleşimsiz göz sayısı sıfırdan büyükse sayfa üstünde sayıyla belirgin uyarı ve `_Unplaced` listesi (kod, durum, doluluk) çizilir; `stockOnNonBin` ve `stockOutsideTree` ayrı satırlarla gösterilir; yerleşimsiz gözler tabloda "yerleşimsiz" durumuyla da yer alır.
- [ ] AC-21 (zorunlu) — DL-2: `requiresScope: true` yanıtında ekran göz sayısını ve "bir bölge seçin" metnini gösterir, tablo ve sahne çizilmez; bölge seçilince yeniden okur.
- [ ] AC-22 (zorunlu) — DL-2: `WarehouseViewIndex` resx'i 7 dilde aynı anahtar kümesini taşır; `SharedResource` (Nav + Rol İzinleri satır adı) ve `PageHelpResource` anahtarları 7 dilde; `role-assignments-label-ledger.test.js` ve `page-help-ledger.test.js` yeşil. Sabotaj **S-FU02-22:** `ar` resx'inden bir anahtar sil → parite testi kırmızı.
- [ ] AC-23 (zorunlu) — DL-2: `aria-live="polite"` bölgesi yükleme özetini duyurur; tablo klavyeyle tam kullanılır; `dir="rtl"` (ar) altında yeni CSS mantıksal özelliklerle aynalanır; 375 px'te yatay taşma yok.
- [ ] AC-24 (zorunlu) — DL-2: sayfa yardımı §25'teki anahtarlarla 7 dilde; `PageHelpCatalog`'da `WAREHOUSEVIEW` satırı ve ilgili sayfalar; "tur yok".
- [ ] AC-25 (zorunlu) — DL-3: `wwwroot/assets/vendor/libs/three/<sürüm>/` yalnız sahnenin kullandığı dosyaları ve `LICENSE`'ı (MIT) taşır; sürüm ve kaynak (indirme adresi, sha256) kabul kaydındadır; indirme sahip onayından sonradır (O-3).
- [ ] AC-26 (zorunlu) — DL-3: importmap ve `scene.module.js` yalnız anahtarlı kullanıcıya ve yalnız sahne açıkken yüklenir; `index.js` IIFE'dir ve ESM'ye bağımlı değildir (modül yüklenmese de tablo, yerleşimsiz listesi ve panel çalışır).
- [ ] AC-27 (zorunlu) — DL-3: `layout-rules.js` saf eşlemesi `placed[]`'ten örnek dizisini üretir: `instanceId = i` ↔ `placed[i].id`; koordinatlar §8.5 kuralıyla (koridor sırası §8.1); aynı girdi aynı çıktı. Sabotaj **S-FU02-27:** eşleme dizisini bir kaydır → "örnek k seçilince göz k" testi kırmızı.
- [ ] AC-28 (zorunlu) — DL-3: sahnede bir göze tıklama (sürükleme değil) o gözü seçer: tabloda satır vurgulanır, `aria-live` seçimi duyurur, panel (DL-4'ten sonra) açılır; tablo satırı seçimi sahnede aynı örneği vurgular.
- [ ] AC-29 (zorunlu) — DL-3: WebGL bağlamı alınamazsa ya da modül yüklenemezse sahne alanında açıklama metni, tablo varsayılan görünüm; konsol hatası ve yeniden deneme döngüsü yok. Sabotaj **S-FU02-29:** WebGL denetimini her zaman `true` döndür → jsdom (WebGL'siz) testi kırmızı.
- [ ] AC-30 (zorunlu) — DL-3: `prefers-reduced-motion: reduce` altında kamera geçişi anlıktır. Sabotaj **S-FU02-30:** denetimi kaldır → test kırmızı.
- [ ] AC-31 (zorunlu) — DL-3: sahne istek üzerine çizer: etkileşim yokken kare istenmez (çizim zamanlayıcısının sayacıyla, saf birim testi); gözler tek `InstancedMesh`'tir; raycast yalnız tıklamada.
- [ ] AC-32 (zorunlu) — DL-3: §8.7'nin sahne ölçümleri (1k / 10k / 50k) canlı turda yapılıp kayda yazılmıştır; K-4 eşiği bu ölçümle kesinleşir.
- [ ] AC-33 (zorunlu) — DL-4: göz seçilince `_DetailsQuickView` paneli açılır: kod, koridor / raf / seviye / poz, durum, `occ` özeti; `inventory.stock.read` varsa stok satırları (ürün adı, SKU adı, lot no, birim, miktar — (`SkuId`, `SkuLevel`, `LotId`, `BaseUomId`) ile toplanmış); çözülemeyen ad "Ad okunamadı", GUID yok; okunamayan göz "Bu göz okunamadı".
- [ ] AC-34 (zorunlu) — DL-4: `inventory.stock.read` yoksa panelin stok satırları bölümü çizilmez ve balance çağrılmaz. Sabotaj **S-FU02-34:** anahtar denetimini kaldır → çağrı sayacı testi kırmızı.
- [ ] AC-35 (zorunlu) — DL-4: `trace.lots.read` yoksa TRACE çağrılmaz, lot hücresi "çözülemedi" der. Sabotaj **S-FU02-35:** anahtar denetimini kaldır → çağrı sayacı testi kırmızı.
- [ ] AC-36 (zorunlu) — DL-4: panel açılışı tek balance çağrısı yapar; TRACE çağrısı ayrık SKU sayısı kadardır (aynı SKU'nun iki lotu → bir çağrı); göz başına ayrı stock-presence çağrısı yoktur. Sabotaj **S-FU02-36:** lot çözümünü satır başına çağır → "SKU başına tek TRACE çağrısı" testi kırmızı.
- [ ] AC-37 (zorunlu) — DL-4: 200'den fazla bakiye satırlı gözde ilk 200 satır ve "toplam N; ilk 200 gösteriliyor" metni.
- [ ] AC-38 (isteğe bağlı) — DL-4: panelden göze ait listelere bağlantı (ör. stok defteri, lokasyon) — hedef sayfa okuyucunun menüsündeyse çizilir (PageHelpCatalog deseni).

## 17. Test Expectations

- **Servis (xUnit, gerçek replica set):** AC-1…AC-14 — `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Warehouse/`;
  ayrıştırıcı birim testleri (gidiş-dönüş + ret tablosu), işleyici + okuyucu entegrasyon testleri iki kiracı / iki şirket fikstürüyle,
  çağrı sayaçlı okuyucu sahtesi (AC-8, AC-9), mimari test (AC-10; emsal `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Barcode/BarcodeArchitectureTests.cs:250-253`),
  sözleşme testi (AC-12). Servise dokunulduğu için **bütün** InventoryService paketi koşar; `INVENTORY_TEST_MONGO` yoksa paket kendi replica
  set'ini başlatır.
- **Performans (DL-1, AC-13):** ayrı ölçüm testi / betiği; CI'ya bağlanmaz, sonucu kabul kaydına yazılır.
- **Web (xUnit, `frontend/Diten.Web.Tests/Warehouse/`):** görünüm testleri (AC-16, AC-17 — anahtarlı / anahtarsız izin anlık görüntüsü;
  emsal `WarehouseS2ScreensTests`), proxy testleri sahte HTTP işleyicisiyle (AC-17, AC-18, AC-34…AC-37), resx paritesi (AC-22),
  nav / manifest l10n bekçisi (`NavManifestL10nGuardTests`).
- **Web (vitest, `frontend/Diten.Web/tests/`):** gerçek `layout-rules.js` / `index.js`'e karşı (jsdom + fetch sahtesi): sıra, eşleme
  (AC-27), seçim köprüsü (AC-28), WebGL düşüşü (AC-29), reduced-motion (AC-30), istek üzerine çizim zamanlayıcısı (AC-31), yerleşimsiz
  listesi ve `requiresScope` (AC-20, AC-21), duyurular (AC-23). Var olan bekçiler: `role-assignments-label-ledger.test.js`,
  `page-help-ledger.test.js`, l10n / resx bekçileri.
- **Liste ekranı protokolü (BL-440):** `verify_datatable_page.py . --area Warehouse --module WarehouseView --format gaps` DL-2'de ve dosyaya her
  dokunuşta; sapmalar numaralı listeyle sahibine sorulur.
- **Sabotaj kanıtı:** §24'teki her `S-FU02-n` kabul kaydında komut + kırmızı çıktı + geri alma ile.
- **Canlı:** AC-15 (Gateway), AC-23 (RTL, 375 px), AC-28, AC-32 (sahne ölçümü), DL-4 paneli üç izin bileşimiyle.
- **Build:** `Diten.InventoryService`, `Diten.Web` PASS.

## 18. Ready-for-dev Checklist

- [x] Golden Reference Slim (salt okunur liste + QuickView) seçildi; alan sayımı §9 (`form_field_count: 0`)
- [x] Frontmatter zorunlu alanları dolu (service, shell, golden_reference, data_mode, screens, entity_base); `branch` / `target` TBD gerekçesi status_note'ta
- [x] Layout & Shell Contract'ta `_LayoutTenantShell` açıkça yazılı (§9)
- [x] Backend File Convention Golden Slim düzeninde (yalnız sorgu tarafı) (§10)
- [x] Frontend File Contract tam; sapmalar G-FU02-01…04 adıyla (§11)
- [x] Validation Rules her girdi için (§12)
- [x] Failure Path en az 4 senaryo (yetkisiz, eksik, başka kiracı / şirket, eşzamanlılık) (§13)
- [x] Authorization Convention: yeni anahtar, politika, aktör, PKS-001 doğrulaması (§14)
- [x] Gateway kararı: değişiklik yok; dilim başında ölçülür (§15)
- [x] AC'ler test edilebilir; her bekçi adlı sabotajlı (§16, §24)
- [x] Audited Events (§21) ve Page Help (§25) yazılı
- [ ] Açık kararlar K-1…K-13 (§19.5): onaydan önce cevap ya da "öneri kabul"; dilim kapısı olanlar o dilimden önce
- [ ] Bağımsız inceleme (CT-APR-02) ve onay satırı (CT-APR-01; yüksek risk)
- [ ] Registry FU satırı (CT; FU-0178-FU02-REG)

## 19. Implementation Notes

### 19.1 Sahip kararları (Beste, 2026-12-02) — bağlayıcı

Kayıt: `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-02.md`.

| # | Karar | Pakette |
|---|---|---|
| O-1 | Evet; MVP-5 depo alanı; var olan işlere dokunmayan yeni salt okunur özellik; MVP-1 hattı beklenmez | §1, §2 sınır kuralları, §6 |
| O-2 | MOD-0178'in FU'su; numara ön kontrolle | §0 |
| O-3 | Three.js, `vendor/libs/three/`, yalnız sahne ESM + importmap, kalanı IIFE; sürüm ve indirme ayrıca onay; MIT lisans dosyası | §8.5, §11 G-FU02-03, AC-25, AC-26, K-8 |
| O-4 | Araç canlı konumu kapsam dışı | §20 |
| O-5 | Düzen yalnız göz kodundan; uymayan "yerleşimsiz"; önekli kodlar katı; ikinci depo riski bilinen sınır | §8.1, AC-2, AC-20 |
| O-6 | Kapasite yok → yüzde yok; boş / dolu / miktar; bloke / KK işareti yok | §8.3, §8.4 madde 5, K-11 |
| O-7 | `warehouse.layout-view.read`; alt ad alanı satırı gerekmez | §14 |
| O-8 | Depo başına tek toplu salt okunur uç `/api/warehouse/...`; `/api/locations` ve `ocelot.json` değişmez; panel var olan uçlarla | §8.2, §8.4, §15 |
| O-9 | Uç adı ve yanıt biçimi, tablo bileşeni, göz sayısı eşiği, koridor yüzü CT önerisi; paket incelemesinde kesinleşir | K-1, K-3, K-4, K-5, §11 G-FU02-04 |

### 19.2 Ölçülen gerçekler (HEAD `c77022209`, salt okuma)

- **G-1** `Location`'da koordinat, ölçü, kapasite alanı yok: alanlar `Code`, `CodeNormalized`, `Name`, `Type`, `ParentId`, `AncestorIds`,
  `Status`, `IsStockable`, `OperatingMode`, `OrgUnitRef`, `CostCenterCode`, sayaçlar ve anahtarlar (`…/Domain/Entities/Location.cs:10-63`).
- **G-2** K-12 biçimi ve üretici `LocationHierarchyRules.cs:15`, `:75-157`; toplu üretim parti başına en çok 1 000 göz (`:23`); kod deseni
  küçük harfe izin verir (`:132-133`); tekillik büyük harfe çevrilmiş kodla (`:68`).
- **G-3** `/api/locations` "tam on bir rota" (`…/Api/Controllers/LocationsController.cs:20`); göz başına `stock-presence` (`:132-135`).
- **G-4** İndeksler: `ix_location_ancestors` (`InventoryIndexConfiguration.cs:175-176`, `Type` içermez), `ix_tenant_le_location` (`:73-75`),
  `ix_tenant_le_warehouse` (`:76-77`), kod tekilliği `:166-167`.
- **G-5** Bakiye listesi her sayfada `CountDocuments` yapar (`…/Persistence/Repositories/InventoryLedgerRepository.cs:121-134`); sayfa en çok
  200 (`…/Application/Common/InventoryContract.cs:30`) → depo görünümünü var olan uçlarla kurmak N+1'dir (tasarım notu bulgusu, kodda doğrulandı).
- **G-6** LOCATION stok varlığı `OnHand ≠ 0`, her durum (`LocationRepository.cs:265-288`); MOD-0178 okuyucusu `OnHand > 0`
  (`…/Persistence/Warehouse/WarehouseStockReads.cs:27-29`).
- **G-7** Find-only okuyucu emsali `…/Persistence/ThirdPartyLogistics/ThirdPartyWarehouseReader.cs:10-55` (MOD-0179 B-4); mimari bekçi emsali
  `…/Tests/Barcode/BarcodeArchitectureTests.cs:250-253`.
- **G-8** WMS-BUNDLE 1.3.0 FROZEN (`docs/analysis/contracts/wms-bundle.openapi.yaml:112-113`); `Controllers.Warehouse` ad alanındaki her yol
  sözleşmede olmalı ve sayı sabit (`WmsBundleContractTests.cs:429-460`, `:455`); manifest `ApiPermissions` boş sabitlenmiş
  (`WarehouseRegistrationTests.cs:100`; `PutawayPickingPackingManifestProvider.cs:168`).
- **G-9** MOD-0178 uçlarında başka şirket / kiracı 404 (`…/Api/Controllers/Warehouse/PutawayTasksController.cs:19`,
  `OutboundShipmentQueryHandlers.cs:71`); LOCATION'da başka şirket 403 `CROSS_LE_FORBIDDEN` (`…/Features/Locations/Services/LocationWriteSupport.cs:141-145`).
- **G-10** Gateway `/api/warehouse/{everything}` GET dahil 5067'ye (`gateway/Diten.ApiGateway/ocelot.json:1153-1170`).
- **G-11** Web emsali: `WarehouseIntegrationController.cs:39-56` (UAS-001 + `WarehouseProxy.Gateway`), `Views/Warehouse/WarehouseIntegration/Index.cshtml:26-39`;
  `WarehouseProxy.cs:15-44` (anahtar sabitleri), `:112-121` (Gateway kapısı). (Tasarım notu "InventoryProxy.Gateway kalıbı" diyordu;
  `/api/warehouse` için var olan kapı `WarehouseProxy.Gateway`'dir; panelin balance çağrısı `InventoryProxy`'yle.)
- **G-12** `LotNumberResolver` ayrık SKU başına tek çağrı, SKU başına 200 lot (`…/Models/Traceability/LotNumberResolver.cs:15-32`);
  `MasterLabelResolver` eksik adı ham kimlikle gösterir (`…/Models/Inventory/MasterLabelResolver.cs:5`).
- **G-13** Kabukta importmap / modül betiği yok; `Styles` `:193`, `Scripts` `:700`, `dir` `:33` (`_LayoutTenantShell.cshtml`); vendor'da Three.js
  yok; `driverjs/LICENSE` lisans dosyası emsali.
- **G-14** `frontend-js-standard.md:25` IIFE kuralı; `page-help-and-keyboard.md:23` sayfa `keydown` yasağı.
- **G-15** Auth: bu HEAD'de `PUTAWAY-PICKING-PACKING` hibe profili kodda yok (`git grep` 0, `services/Diten.AuthService/src`); MOD-0018-FU31
  registry'de `ready-for-dev` (`execution/registries/module-id-registry.md:94`).

### 19.3 Varsayımlar (yalnız yeni paket sürümüyle değişir)

- A-1: Gözlerin büyük çoğunluğu toplu üretimle (`bins/bulk`) açıldı ve K-12 biçimindedir. Gerçek kiracı verisinde oran **ölçülmedi**;
  yerleşimsiz oranı canlı turda kayda yazılır.
- A-2: Bir depoda `MaxBins` (hedef 50 000) üstü göz istisnadır; üstünde bölge seçimi kabul edilebilir.
- A-3: Bakiye satırlarının `LocationId`'si göz ağacındadır; `stockOutsideTree` satırlarının varlığı ölçülmedi (AC-5 yalnız sayar).

### 19.4 Bilinçli sapmalar

- G-FU02-01…04 (§11) — Golden Slim'den; onay satırıyla kabul edilir.
- Paket biçimi: bu taslak CT'nin istediği gibi `module-pack-standard` biçimindedir. 2026-11-16'da sahip onaylı kısa biçim
  (`.ees/standartlar/paket-standardi.md`, `pack_standard: kisa-v1`; KP9 "eski büyük pakete yeni dilim → kısa biçimli takip paketi") var;
  bu HEAD'de hiçbir pakette `kisa-v1` künyesi yok (`git grep` 0). Biçim seçimi K-13.

### 19.5 Açık kararlar (TBD) — her biri bir dilime bağlı

| # | Karar | CT önerisi | Kim | Bekleyen dilim |
|---|---|---|---|---|
| K-1 | Uç adı, sorgu parametreleri, yanıt biçimi (§4.1, §8.2); `Type ≠ Warehouse` → 404 | §4.1 / §8.2 olduğu gibi; 404 `UNKNOWN_LOCATION` | paket incelemesi (O-9) | DL-1 |
| K-2 | WMS-BUNDLE'a giriş ve sürüm numarası; denetleyici `Controllers.Warehouse`'ta | sözleşmeye girer (bekçiden kaçılmaz); numara CT dondurma sırasıyla | CT | DL-1 kabulü |
| K-3 | Ayrıştırıcı düzeni (küçük harf yerleşimsiz) ve koridor sırası (harf → hane, `1` < `01` < `001`) | §8.1 olduğu gibi | paket incelemesi | DL-1 |
| K-4 | `MaxBins` eşiği (bölge seçimi zorunluluğu) ve `data_mode_max_rows` | 50 000 hedef; ölçümden sonra kesin değer | CT + sahip | DL-1 başlangıç değeri, DL-3 sonunda kesin |
| K-5 | Koridor yüzü: tek sıra mı, tek / çift raf karşılıklı mı | v1 tek sıra | sahip (O-9) | DL-3 |
| K-6 | Yeni anahtarın rollere dağılımı (Viewer dahil) ve FU31 hibe profiliyle ilişkisi | Admin, Viewer, üç depo rolü alır (kişisel veri yok) | Ali (Auth, XMC-001) | DL-2 canlı tur |
| K-7 | `Archived` gözler hiç gösterilmez mi | hiç gösterilmez | paket incelemesi | DL-1 |
| K-8 | Three.js sürümü, indirme, kullanılacak eklenti dosyaları (ör. OrbitControls) | sahip onayıyla tek sürüm; yalnız gereken dosyalar | sahip (O-3) | DL-3 başlangıcı |
| K-9 | "Dolu" tanımı `OnHand ≠ 0` (LOCATION) mı `OnHand > 0` (MOD-0178 okuyucusu) mı | `≠ 0` (LOCATION stok varlığıyla aynı) | paket incelemesi | DL-1 |
| K-10 | Mockup / brief gerekli mi | sahip kararı | sahip | DL-2 |
| K-11 | Panelde stok durumu (Available / Blocked / QI) metni gösterilir mi (O-6 yalnız sahne işaretini mi kapsar) | v1'de gösterilmez, satırlar toplanır | sahip | DL-4 |
| K-12 | Tuvalde ok tuşuyla göz gezintisi (UXH-001 `keydown` kuralıyla birlikte) | v1'de yok; klavye yolu tablo | paket incelemesi | DL-3 |
| K-13 | Paket biçimi: `module-pack-standard` mı `kisa-v1` mi | CT kararı; bu taslak eski biçimde | CT | onaydan önce |

### 19.6 Plan bağı

Modülün plan satırı bu pakete verilmedi (plan depoda değildir) → `## 23. Teslim dilimleri`'nde "plan kimliği yok / plan satırı yok". Sahip
kararı O-1 işi "MVP-5 depo alanı"na koyar; plan MVP kimliği uydurulmadı.

## 20. Follow-up Items

- **FU-0178-FU02-REG:** registry'ye `MOD-0178-FU02` satırı (CT).
- **FU-0178-FU02-DL5 (sonraki, ayrı karar):** rol katmanı (Receiving / Staging lokasyon rolleri — `WarehouseLocationRole`), açık görev ve sayım
  rozetleri (putaway / pick / cycle count). Bu paketin dilimi değildir; ayrı sahip kararı ve paket revizyonu ya da yeni FU.
- **FU-0178-FU02-COORD:** elle yerleşim / gerçek koordinat ve ölçü (yeni veri; O-5 kapsam dışı).
- **FU-0178-FU02-CAP:** kapasite ve doluluk yüzdesi (kapasite alanı gelince; O-6).
- **FU-0178-FU02-BLOCK:** bloke / KK işareti (O-6).
- Kapsam dışı, bu pakette iş yok: araç canlı konumu (O-4), yazma işlemleri, sevkiyat / yük katmanı, dalga katmanı (MOD-0180'in).
- **INT-FU02-01 (isteğe bağlı, integration-agent):** `Mod0178WarehouseRouteTests`'e `/api/warehouse/layout-view` GET satırı.
- **XMC-FU02-01:** MOD-0173 sahibine bilgi notu (§7).

## 21. Audited Events

Servisin denetim altyapısı **bugün var** (`tests/architecture/audit-ledger/Diten.InventoryService.md` `## İzler` → `inventory-merkezi-iletim | b |
işaret | ICentralAuditDeclaration`). **Bu FU'da yazma komutu yoktur**; bu yüzden yeni olay adı, yerel olay, merkezi kayıt yoktur.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki / sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| `GetWarehouseLayoutViewQuery` | — | — | — | — | İ5 — kalıcı hiçbir kaydı değiştirmez (salt okuma sorgusu; AC-10 bunu mimari testle ölçer) |
| Web proxy `warehouses`, `api/layout`, `api/bin/{locationId}` | — | — | — | — | İ5 — Gateway'e salt okuma; günlüğe yalnız durum / kod / korelasyon |

Yanıt kişisel veri taşımaz; okuma denetimi (kim neyi gördü) bu pakette yoktur — gerekirse ayrı karar.

## 22. Record Codes

Yeni kayıt türü ve kayıt kodu yok (RCS-001 uygulanmaz). Ekran göz kodunu (`Location.Code`) gösterir, üretmez.

## 23. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: `GET /api/warehouse/layout-view` + `BinCodeLayout` ayrıştırıcısı + Find / Aggregate-only okuyucu + `warehouse.layout-view.read` (API izni) + WMS-BUNDLE eklemeli sürüm (CT adımı) + performans ölçümü | Owned Objects, Entity Fields, Yanıt biçimi, Göz kodu ayrıştırıcısı, Toplu okuma ucu ve sorgu planı, Doluluk, Performans ölçüm planı, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Web iskeleti (3D'siz): sayfa + UAS-001 + şirket / depo / bölge seçicileri + tablo + yerleşimsiz listesi + manifest sayfası + 7 dil + yardım | Layout & Shell Contract, Frontend File Contract, Erişilebilirlik ve düşüş, Authorization Convention, Page Help (UXH-001) | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Three.js + sahne: vendor klasörü + lisans + importmap + `scene.module.js` + eşleme + seçim köprüsü + düşüş + reduced-motion + sahne ölçümü | 3D sahne, Erişilebilirlik ve düşüş, Performans ölçüm planı, Frontend File Contract | E3 | plan kimliği yok | plan satırı yok |
| DL-4 | göz paneli: `_DetailsQuickView` + `api/bin/{locationId}` (balance + ad + lot çözümü, izin kapıları, N+1 bekçisi) | Göz paneli, Frontend File Contract, Authorization Convention | E4 | plan kimliği yok | plan satırı yok |

## 24. Dilim kapıları ve sabotajlar

Paket onaylanmadan (künye `approved` / `ready-for-dev` + CT-APR-02 inceleme kaydı + CT-APR-01 onay satırı) hiçbir dilim başlamaz.

| Dilim | Başlamadan kapanması gereken | Kabul kapısı | Seam'ler (XMC-001) | AC | Sabotajlar |
|---|---|---|---|---|---|
| DL-1 | K-1, K-3, K-7, K-9; Gateway canlı ölçümü dilimin ilk adımı (AC-15) | WMS-BUNDLE eklemeli sürüm CT adımı (K-2); XMC-FU02-01 bilgi notu | MOD-0173 / MOD-0173-FU02 (yalnız okuma; dosya değişmez) | AC-1…AC-15 | S-FU02-1, -2, -3, -4, -5, -6, -7, -8, -9, -10, -12 |
| DL-2 | DL-1 kabulü; K-10 | K-6 (rol dağılımı — canlı tur için) | Auth (yalnız soru), Rol İzinleri satır adı (`SharedResource`) | AC-16…AC-24 | S-FU02-17, -18, -22 |
| DL-3 | DL-2 kabulü; K-5, K-8 (sürüm ve indirme sahip onayı), K-12 | K-4 kesin değeri (AC-32 ölçümüyle) | yok | AC-25…AC-32 | S-FU02-27, -29, -30 |
| DL-4 | DL-2 kabulü (DL-3'ten bağımsız yürüyebilir; seçim tablodan da gelir); K-11 | — | TRACE / ürün ana verisi (var olan uçlar, yalnız okuma) | AC-33…AC-38 | S-FU02-34, -35, -36 |

**Sabotaj listesi** (her biri: üretim satırı bozulur → adı geçen test kırmızı → geri alınır; kanıt kabul kaydında):

| Kimlik | Bozulan üretim satırı | Kırmızıya dönmesi gereken test |
|---|---|---|
| S-FU02-1 | `WarehouseLayoutViewController`'dan `[HasPermission]` | `AuthorizationGuardTests` |
| S-FU02-2 | `BinCodeLayout` düzeninde raf `[0-9]{1,2}` ya da `00` kabulü | ayrıştırıcı ret tablosu |
| S-FU02-3 | hane koridorlarının dize sıralaması | sıra testi (`9` < `10`) |
| S-FU02-4 | okuyucuda `OnHand ≠ 0` süzgeci | sıfır satırlı göz testi |
| S-FU02-5 | `qty`'nin `uoms = 1` koşulu | iki birim testi |
| S-FU02-6 | göz durum süzgeci | arşiv / pasif göz testi |
| S-FU02-7 | okuyucu `Scope()`'unda `TenantId` ve ayrı koşuda `LegalEntityId` eşitliği | iki kiracı / iki şirket testi |
| S-FU02-8 | `Type = Warehouse` denetimi | Zone kimliğiyle 404 testi |
| S-FU02-9 | `MaxBins` denetimi | küçük eşikli `requiresScope` testi |
| S-FU02-10 | okuyucuya yazma çağrısı (`UpdateOneAsync`) ya da `$merge` | mimari "yazma yok" testi |
| S-FU02-12 | yanıta şemada olmayan üye | sözleşme şema doğrulaması |
| S-FU02-17 | görünümde `Perms.Has` → `_AccessDenied` dalı | görünüm testi (anahtarsız: yalnız erişim metni) |
| S-FU02-18 | Web proxy anahtar denetimi | proxy testi (Gateway sahtesi çağrılmadı) |
| S-FU02-22 | `ar` resx'inden bir anahtar | resx parite testi |
| S-FU02-27 | `instanceId` ↔ göz eşleme dizisinde bir kayma | seçim eşleme testi |
| S-FU02-29 | WebGL denetimi her zaman `true` | düşüş testi (jsdom) |
| S-FU02-30 | reduced-motion denetimi | kamera geçişi testi |
| S-FU02-34 | panelde `inventory.stock.read` denetimi | balance çağrı sayacı |
| S-FU02-35 | panelde `trace.lots.read` denetimi | TRACE çağrı sayacı |
| S-FU02-36 | lot çözümünün SKU başına değil satır başına çağrılması | "SKU başına tek TRACE çağrısı" testi |

Sıra: DL-1 → DL-2 → (DL-3 ‖ DL-4). DL-3 gecikirse DL-1 + DL-2 + DL-4 tablo ve panelle kendi başına canlıya çıkabilir (sahne yokken ekran
tam çalışır — AC-26).

## 25. Page Help (UXH-001)

- Sayfa kodu `WAREHOUSEVIEW`. Anahtarlar (7 dil): `Help.WAREHOUSEVIEW.Purpose` ("Bir deponun gözlerini ve hangilerinde stok olduğunu
  şematik olarak gösterir; düzen göz kodundan çıkarılır"), `.Audience` (depo sorumlusu, sevkiyat planlayıcısı, yönetim),
  `.Step1Title` / `.Step1` … `.Step4`: 1: şirketi ve depoyu seç (çok büyük depoda bölge seç); 2: sahnede ya da tabloda gözlere bak — boş /
  dolu, SKU ve lot sayısı; 3: bir göz seç, yan panelde stok satırlarını gör; 4: "Yerleşimsiz" listesini kontrol et — kodu
  `{KORİDOR}-{RAF}-{SEVİYE}-{POZ}` biçiminde olmayan gözler sahnede gösterilmez. `.Immediate`: "Görünüm salt okunurdur ve okuma anındaki
  durumu gösterir; yenilemek için yeniden yükleyin. Sahne şematiktir, ölçekli değildir."
- İlgili sayfalar (`PageHelpCatalog` + `Help.WAREHOUSEVIEW.Related.{KOD}`): `WAREHOUSELOCATIONROLES`, `PUTAWAYTASKS` (CT önerisi; okuyucunun
  menüsünde yoksa çizilmez).
- Kısayol: "Sahne / Tablo" geçişi `DitenShortcuts.register` + `Shortcuts.*` açıklaması (7 dil).
- **Tur yok** (beş akıştan biri değil). Sahip kontrol listesi: "?" metni doğru; kısayol çalışır; "tur yok". Panel salt okunurdur; Enter
  birincil işlemi yoktur (BL-586 bekçisinin bu panelde sonucu ölçülmedi — DL-4'te koşulur).
