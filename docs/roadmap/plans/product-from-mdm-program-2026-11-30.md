# Ürün MDM'den — program planı (2026-11-30)

> **Durum: HAZIRLIK.** Bu belge plan ve iş paketi taslaklarının dizinidir. Kod, ortam açma, commit ya da dağıtım izni değildir.
> Belge yeri: `docs-organization` soru 3 ("henüz olmamış") → `docs/roadmap/plans/`.

## 0. Künye

| Alan | Değer |
|---|---|
| Sahip kararı | Beste, 2026-11-30 (sohbet). **Karar dosyasına henüz yazılmadı**; CT `docs/records/decisions/2026-11/` altına kaydeder (bu belge kayıt yerine geçmez) |
| Karar | Bütün MVP'ler ürünü Ali'nin MDM kayıtlarından alır: Global SKU (GSKU), Local SKU (LSKU), Bitmiş Ürün, Item (kalem). Ekranlarda ürün alanı serbest metin değil **seçicidir** |
| Sıra | Önce MDM'deki üç eksik (Ali): G-1, G-2, G-3 — "bunlar düzeltildikten sonra düzeltelim". Şimdi yalnız hazırlık |
| Ölçüm tabanı | `origin/main` `e51672524`; hat dalı `origin/feature/sce/mod-0173-inventory-ledger-valuation` `902383037`; PM-LIVE dalı `feature/sce/wp-mvp1-pm-live` `6606cd475` (**yalnız yerel dal, uzakta yok**; taban `7c0b58783`, 2026-10-21; 4 commit; `origin/main` o tabandan 3333 commit ileride) |
| Satır numaraları | `origin/main` `e51672524`'e göredir; iş başında yeniden ölçülür. Hat dalı ile fark: ölçülen dosyalardan yalnız `Diten.ProcurementService.Persistence/DependencyInjection.cs` ve `Views/Procurement/InvoiceMatch/Details.cshtml` farklı |
| Yazan / onay | module-pack-author (hazırlık) / CT ve Beste |
| Kimlik ön kontrolü | `verify_module_id.py --check-id` (2026-11-30): MOD-0173, MOD-0173-FU01, MOD-0174, MOD-0141, MOD-0142, MOD-0143, MOD-0145, MOD-0193, MOD-0188, MOD-0191, MOD-0183, MOD-0186 → hepsi `OK … proven against Blueprint/registry`, çıkış 0. Yeni kimlik açılmadı |

## 1. Ön koşullar (G-1 … G-4)

| # | Ne | Sahip | Bugünkü ölçüm | Kayıt / paket | Kapandığını gösteren ölçüm |
|---|---|---|---|---|---|
| G-1 | `mdm.product-master.read` anahtarının modül manifestinde beyanı | Ali (MDM kulesi) | Anahtar MDM kaynağında yalnız `Application/Features/ProductMaster/ProductMasterContract.cs:19` (sabit) ve `Api/Controllers/ProductMasterController.cs:24` (zorlama) satırlarında; manifest sağlayıcıda yok (`git grep "product-master.read" -- services/Diten.MdmService/src` başka sonuç vermez). Auth şablonu hazır: `DefaultRolePermissionTemplate.cs:163-167` | MOD-0290-FU06 (`ready-for-dev`); MDM kuyruğu `MDM-FU06-DL1` durumu `DISCOVERED` | Stok rolündeki kullanıcıyla Gateway'den `GET /api/product-master/stockable-items?status=Active` → 200 |
| G-2 | PRODUCT-MASTER `1.1.0` dondurma | Ali (sözleşme sahibi) | `docs/analysis/contracts/product-master-bundle.openapi.yaml:19` `version: 1.1.0-draft.16`; dondurulmuş tek sürüm `product-master-bundle.v1.0.openapi.yaml:9-10` (`1.0.0`, `x-status: FROZEN`) | Ali 2026-11-24: "1.1.0 olarak dondurulmasına evet; tarih ayrıca" (`docs/records/decisions/2026-11/mvp3-int3-owner-decisions-01.md`, "Ek — INT3-01 için Ali'nin kararları") | Sözleşme dosyasında `version: 1.1.0` ve dondurma kaydı |
| G-3 | MDM'nin servis kimliğini kabul etmesi | Ali (MDM + Auth) | `ProductMasterController.cs:18-19`: "no service identity reads here"; denetleyici `[Authorize]` + `[HasPermission]` (`:21-24`) | MOD-0033-FU02 "Service Identity Token Issuance Foundation" (registry: `review / local integration`); Ali 2026-11-24 / 11-25: Manufacturing MDM'ye servis token'ı ile gider, kullanıcı token'ı ile geçici adım başlatılmaz | Servis token'ı ile `POST /api/product-master/validate` → 200 (kullanıcı token'ı olmadan) |
| G-4 | Planning `contractVersion` denetimi `v1` bekliyor, MDM `v1.1` yazıyor | MVP-4 (bizim taraf; MDM eksiği değil) | `services/Diten.PlanningService/src/Diten.PlanningService.Api/Features/DemandPlanning/LiveHistoryImportReferences.cs:79,82` tam `"v1"`; MDM `ProductMasterContract.cs:18` `ContractVersion = "v1.1"` | MOD-0188 pack DL-2 (D5 sürüm kapısı, pack `:39,137,306`); PR #227 **OPEN, taslak** (`feature/sce/mod-0188-product-master-uom`, son güncelleme 2026-11-11) | DL-2 testi: `v1.1` kabul, eksik ya da başka sürüm ret |

G-1'den sonra da kalan yetki adımları (PM-LIVE kanıtı §c, dal `feature/sce/wp-mvp1-pm-live`, `docs/records/audits/2026-10/mvp1-pm-live-evidence-2026-10-21.md`; **2026-10-21 ölçümü, yeniden ölçülmedi**):
anahtarı hak eşitlemesi yalnız Admin ve Viewer'a verir, özel rollere (stok, satın alma, BOM, sevkiyat) kiracı yöneticisi ekler (C-3); MDM kapsamı Enforced olan kiracıda Platform `TrustedLegalEntityScopeCredential:Mdm:AllowedPairs` 38. çifti gerekir (C-2).

## 2. MVP başına bugünkü durum (ölçüm)

| MVP | Servis doğrulaması | Ekran (ürün alanı) | Kaynak (yol:satır, `origin/main`) |
|---|---|---|---|
| MVP-1 Inventory (0173-0177) | **Var, fail-closed.** `IProductMasterClient` → `ProductMasterHttpClient` + `ForwardCallerHeadersHandler` (çağıranın token'ı iletilir). Filoda hedef **taklit 4010** | **Seçici var.** `ProductPickerSource` → `/api/product-master/stockable-items` (`status=Active`); Development'ta Web köprüsü 4010'a yönlendirir | `Diten.InventoryService.Infrastructure/DependencyInjection.cs:53-59`; varsayılan adres `Api/appsettings.json:31` (Gateway); taklit `run_watch.sh:43-60`, `run_all.sh:60-77`, `run-diten.sh:50-96`, `watch-diten.ps1:46-63`; `frontend/Diten.Web/Models/Inventory/ProductPickerSource.cs:34,36`; `ProductMasterBridge.cs:25-28`; `InventoryGatewayClient.cs:74`; `InventoryProxy.cs:33` |
| MVP-5 Warehouse (0178-0182) | Aynı Inventory istemcisi (süreç içi): `PutawayChecks`, `OutboundAllocationPlanner.cs:354`, `CycleCountProductFlags.cs:79` | Seçici var (aynı kaynak): `OutboundShipmentsController.cs:258,270`, `CycleCountsController.cs:276,287,298`; ad okumaları `Models/Warehouse/CycleCountProxy.cs:170` | MOD-0182 DL-5 (GTIN'den ürün) MOD-0290-FU07'ye bağlı (`MOD-0182-barcode-rfid.md:214,229`); FU07 `ready-for-dev`, kod yok |
| MVP-6 SupplyChain (0183-0187) | **Yok.** Satır doğrulayıcı yalnız biçim: `ShipmentLineValidator.cs:7`. Serviste ürün ana verisi istemcisi yok (`git grep -i product-master -- services/Diten.SupplyChainService/src` boş) | **Seçici var** (Web): `SupplyChainShipmentsController.cs:254-275` `stockable-items`, `InventoryProxy.Gateway` üzerinden (`:262`) — bugün köprü nedeniyle 4010'a gider; adlar `:617` ve `SupplyChainReturnsController.cs:510` `skus/bulk-read`. İade satırı ürünü sevkiyat satırından gelir, yeniden girilmez (MOD-0186 `:974`) | Pack: "the service still does not validate products" (MOD-0183 `:956`); ürün denetimi "not a slice of this version" (`:200,1630-1631`) |
| MVP-2 Procurement (0141-0145) | **Yok (her kimliği kabul eder).** `PermissiveProductReferenceValidator`; arayüz yalnız `itemId` listesi alır | **Serbest metin.** Requisitions `_Form.cshtml:70,73,79`; PurchaseOrders `:70,73,79`; Grn `:105,108,128` (+ `SkuLevel` açılır listesi `:111-116`, yalnız Gsku / Lsku / FinishedGood); InvoiceMatch `:112`; Sourcing `:103,109` | `Diten.ProcurementService.Persistence/DependencyInjection.cs:70-72`; `Application/Common/IProductReferenceValidator.cs:15,22-26`; `GoodsReceipt.cs` `GrnSkuLevel` (Gsku, Lsku, FinishedGood); `grn-event.openapi.yaml:60` |
| MVP-3 Manufacturing (0193) | **Yok (Permissive).** Http istemcisi kodda var, kapalı | **UUID metin kutusu.** `Views/Manufacturing/Boms/_Form.cshtml:147` (ana ürün), `:67` (bileşen), `:70` (alternatifler), `:69` (birim, serbest metin) | `Diten.ManufacturingService.Api/appsettings.json:27-28` `Mode: Permissive`; `WP-INT3-01-DL1-manufacturing-product-validation-http.md` **beklemede** (Ali 2026-11-25) |
| MVP-4 Planning (0188, 0189, 0191) | Demand: `SingleUnitInterim` (ürün ana verisi sözleşmesi çağrılmaz; SKU varlığı Model A uçlarından `api/gskus`, `api/lskus`). `ProductMasterV1` yolu G-4 nedeniyle her satırı reddeder. Safety stock: MDM adresi boş | Ekranda ürün alanı girişi bu ölçümde incelenmedi | `LiveHistoryImportReferences.cs:60-63,71-73,75-87`; `Diten.PlanningService.Api/appsettings.json:15`; `DemandPlanningServiceCollectionExtensions.cs:146-147` (`IProductMasterV1Reader` → `UnconfiguredFrozenContractReaders`); `Diten.SafetyStockService.Api/appsettings.json:8-11`, `Program.cs:92-97`, `Infrastructure/ProductMasterBaseUomReader.cs:15` |

**Çağrı metnindeki ölçüme göre düzeltmeler (bu ölçümde bulundu):**

1. **Procurement "skuLevel yok" kısmen doğru.** Requisition / PO / Invoice / RFx satırında yok; GRN'de var (`Grn/_Form.cshtml:111-116`, `GrnSkuLevel`). Asıl boşluk: GRN seviyesi `Item` değerini taşımıyor (`grn-event.openapi.yaml:60`), yani hammadde / ambalaj kalemi GRN ile alınamıyor (MOD-0142-FU01 `:1254` S-7, "FU02 adayı").
2. **G-4 zaten MOD-0188 pack DL-2 kapsamında** ve kodu PR #227'de (açık, taslak). `ProductMasterV1` modunun açılması yalnız G-1'e değil D1'e bağlı: v1.1 dondurma kaydı (G-2) + canlı tüketici kanıtı + ayrı kayıtlı sahip açma kararı (`docs/records/decisions/2026-11/mod0188-history-unit-mode-owner-decisions-01.md` D1).
3. **Planning yalnız Gsku / Lsku kabul ediyor** (`LiveHistoryImportReferences.cs:60`); Bitmiş Ürün ve Item satırı geçersiz sayılır. Sahip kararının dört seviyesiyle uyumu açık karardır (B-7).
4. **Manufacturing seçicisinin teknik kapısı G-1'dir, G-3 değil.** Seçici Web'den kullanıcının token'ıyla okur; G-3 servis doğrulamasının (WP-INT3-01 DL-1 / DL-3) kapısıdır (bkz. Bölüm 5).
5. **SafetyStock okuyucusu göreli yol kullanıyor** (`api/product-master/skus/{id}`, `ProductMasterBaseUomReader.cs:15`): `Mdm:ProductMasterUrl` Gateway kökü olmalıdır; adres boşsa başlangıçta hata vermez (`Program.cs:94-95`). `level` göndermez — v1.0'da `level` zorunlu (`product-master-bundle.v1.0.openapi.yaml:50`), v1.1'de isteğe bağlı.
6. **Ölçüm anında worktree HEAD (4a93f5da6; aynı worktree içinde başka bir oturum sonradan 0c238ed03 commit etti) `origin/main`'den 232 commit geride, hat dalından 494 ileride.** Orada `ProductMasterHttpClient.cs` `baseUomId` satırı `:128`'dir (`origin/main`'de `:126`).

## 3. Hedef durum

- Ürün kimliği yalnız MDM'den gelir; hiçbir ekranda ürün, SKU ya da kalem kimliği elle yazılmaz.
- Her ürün alanı **seçicidir**: kaynak `GET /api/product-master/stockable-items` (`status=Active`), aynı-origin MVC ucu → Gateway (5000) → MDM (5059). Tarayıcı servis portunu çağırmaz. Sabit liste ve yedek veri yok; kaynak okunamazsa seçici "alınamadı" der.
- Seçici kimlik üretmez: servis her yazmada kimliği MDM'ye karşı yeniden doğrular (fail-closed). Doğrulaması olmayan servisler (Procurement, Manufacturing, SupplyChain) Http doğrulayıcıya geçer.
- Kayıtta yalnız kimlik saklanır; ad ve kod okuma anında çözülür (`POST /api/product-master/skus/bulk-read`, en çok 200 kimlik).
- Filoda taklit (4010) ve Web köprüsü yoktur; dev verisi gerçek MDM kayıtlarıyla yeniden kurulur (runbook).

| MVP | Hedef | İş paketi taslağı |
|---|---|---|
| MVP-1 / MVP-5 / MVP-6 (okuma tarafı) | Taklit 4010 → gerçek MDM; Web köprüsü kalkar; M-1; iz istemcisi taban adresi; dev verisi runbook'u | `WP-MVP1-PM-LIVE-02` |
| MVP-2 | 5 formda ürün (ve birim) seçicisi, 7 dil; Http doğrulayıcı; `skuId` / seviye doğrulaması | `WP-PROC-PM-01` (+ MOD-0142-FU02 adayı: GRN'de `Item`) |
| MVP-3 | BOM formunda ana ürün, bileşen ve alternatif seçicisi | `WP-INT3-01-DL4` (WP-INT3-01'e ek dilim) |
| MVP-4 | `contractVersion` `v1.1` (MOD-0188 DL-2); SafetyStock MDM adresi | `WP-MVP4-PM-01` |
| MVP-6 (servis) | `createShipment` satır ürün doğrulaması | `WP-MOD0183-PM-01` (MOD-0183 yeni pack revizyonu) |

## 4. Kimlik seviyesi kuralları

| # | Kural | Kaynak |
|---|---|---|
| K-1 | Stok **SKU düzeyinde** tutulur: her stok satırı `itemId` + `skuId` + `skuLevel` taşır; seviye `Gsku`, `Lsku`, `FinishedGood`, `Item` | `inventory-bundle.openapi.yaml:383` (1.8.0); `execution/domains/supply-chain-execution/domain-config.md:62` (DEC-INV-17) |
| K-2 | Kalemde (hammadde, ambalaj) **`skuId == itemId`**, `skuLevel: Item` | `product-master-bundle.openapi.yaml:13,29,30,575` |
| K-3 | Global Ürün bir SKU değildir: `bulk-read` Global Ürün kimliğine `notFound` verir; Global Ürünün kendi birimi yoktur, birim ve çevrim GSKU düzeyindedir | aynı dosya `:472,36` |
| K-4 | GSKU düzeyinde stok hareketi yalnız ürünün seri bayrağı açıkça `false` ise yapılır; değilse hareket LSKU / Bitmiş Ürün düzeyindedir | aynı dosya `:30` (stok ekibi kuralı, 2026-10-09) |
| K-5 | Seviyesiz satır: v1.1'de `level` isteğe bağlıdır, sunucu seviyeyi kimlikten çözer ve yanıtta döner; verilen seviye uymazsa 404 / `exists: false` | aynı dosya `:29` (taslak; G-2'ye kadar dondurulmuş davranış değildir) |
| K-6 | Seçici yalnız `Active` kaydı sunar; seçici referans yaratmaz, servis yine doğrular | `ProductPickerSource.cs:18-24` |
| K-7 | Seçici değeri: `itemId`, `skuId`, `skuLevel`; gösterim `name` + `canonicalCode`. Ad anahtar olarak kullanılmaz, saklanmaz | `product-master-bundle.openapi.yaml:472`; `SupplyChainShipmentsController.cs:267-271` |
| K-8 | **Açık soru:** satın alma ya da BOM satırı yalnız `itemId` taşıyorsa SKU nasıl çözülür? Kalemde cevap vardır (K-2: SKU = kalem). Global Üründe sözleşmede "bir ürünün SKU'ları" okuması yoktur (X-05, v1.2); bugün tek yol `stockable-items` sayfalarını taramaktır (`ProductPickerSource` `SearchSkusOfProductAsync`, en çok 5 × 100 satır) | `docs/roadmap/plans/mod-0290-product-master-requirements-all-mvps-2026-10-09.md:39,144` |
| K-9 | Global Ürünün kendi koduyla (`GP-…`) arama sonuç vermez; ad ve SKU koduyla bulunur | PM-LIVE kanıtı O-PMLIVE-1 (2026-10-21; **yeniden ölçülmedi**) |

## 5. Ön koşul matrisi

"Zorunlu" = bu olmadan iş başlamaz ya da canlıda çalışmaz. "Karar" = Ali'nin ya da sahibin cevabına göre zorunlu olur. "—" = bağlı değil.

| İş | G-1 | G-2 | G-3 | G-4 | Başka kapı |
|---|---|---|---|---|---|
| `WP-MVP1-PM-LIVE-02` (MVP-1/5/6 gerçek MDM) | **Zorunlu** (anahtar yoksa her okuma 403, her hareket 503) | Karar (canlı kabul ilanı için dondurma istenir mi) | **Karar (A-2):** Inventory bugün kullanıcı token'ı iletiyor; Ali "iletilmez" kuralını Inventory'ye de uygularsa zorunlu | — | Runbook veri kararı (B-6); özel rollere anahtar (C-3) |
| `WP-PROC-PM-01` seçiciler (DL-1, DL-2) | **Zorunlu** | Karar (taslak okuma "yalnız gösterim ve seçim" için kabul edilir mi — MVP-6 emsali OD-183-2) | — (Web kullanıcı token'ıyla okur) | — | `WP-MVP1-PM-LIVE-02` önce (aksi halde Procurement gerçek, Inventory taklit kimlik görür); pack revizyonu; B-1 |
| `WP-PROC-PM-01` Http doğrulayıcı (DL-3, DL-4) | Kullanıcı token'ı iletilirse zorunlu | **Zorunlu** (`lifecycleStatus`, seviyesiz `skuId`, `Item`) | **Zorunlu** (Ali kullanıcı token'ını kabul etmezse; A-2) | — | — |
| `WP-INT3-01-DL4` BOM seçicisi | **Zorunlu** + BOM rollerine anahtar (A-3) | Karar (yukarıdaki gibi) | — teknik olarak; CT seçici ile doğrulamayı birlikte isterse zorunlu | — | `WP-MVP1-PM-LIVE-02` önce; MOD-0193 yeni dilim onayı |
| WP-INT3-01 DL-1 / DL-3 (servis doğrulaması; mevcut WP) | — | DL-2 (aktiflik) için zorunlu | **Zorunlu** (Ali 2026-11-25) | — | — |
| `WP-MVP4-PM-01` kısım 1: `v1` → `v1.1` kodu | — | — | — | Bu işin kendisi | MOD-0188 DL-2 onayı; PR #227 kararı |
| `ProductMasterV1` modunu açmak | **Zorunlu** (canlı tüketici kanıtı çağıranın token'ıyla okur) | **Zorunlu** (D1) | Karar (A-2) | **Zorunlu** | Ayrı kayıtlı sahip açma kararı (D1); D6 dönüşüm kuralları ayrı pack revizyonu |
| `WP-MVP4-PM-01` kısım 2: SafetyStock MDM adresi | **Zorunlu** (çağıranın token'ı iletilir) | Karar (`level`'siz `getSku` v1.1 davranışı) | Karar (A-2) | — | — |
| `WP-MOD0183-PM-01` servis doğrulaması | — | **Zorunlu** (pack kuralı: "after the contract is frozen") | **Zorunlu** (Ali: SupplyChain servis kimliği aynı işte) | — | MOD-0183 yeni pack revizyonu; SHIPMENT-BUNDLE yeni hata kodu |
| MOD-0182 DL-5 (GTIN'den ürün) | — | — | — | — | MOD-0290-FU07 (GTIN defteri, `identifiers/{gtin}`) |
| MOD-0142-FU02 adayı (GRN'de `Item`) | — | **Zorunlu** (`Item` seviyesi v1.1) | — | — | GRN-EVENT eklemeli sürüm; sahip kararı B-3 |

## 6. Sıra

1. **Faz 0 — şimdi, kodsuz.** (a) Sahip kararı karar dosyasına yazılır. (b) Ali'ye sorular (Bölüm 9) iletilir. (c) Beste kararları (Bölüm 8). (d) Pack revizyonları taslaklanır: MOD-0141 / 0142 / 0143 / 0145 (seçici + doğrulayıcı dilimi), MOD-0193 (seçici dilimi), MOD-0183 (ürün denetimi revizyonu). (e) MOD-0188 PR #227 için karar: dar D5 dilimi mi, bütün PR mı.
2. **Faz 1 — Ali.** G-1 → G-2 → G-3 (sıra ve tarih Ali'den; A-1).
3. **Faz 2 — G-1 kapanınca.** `WP-MVP1-PM-LIVE-02` (önce bu: paylaşılan Web geçidi `InventoryProxy.Gateway` köprü kalkana kadar Development'ta ürün okumalarını 4010'a yollar; başka MVP'nin seçicisi bundan önce canlıya alınırsa iki servis farklı kimlik görür). Aynı fazda runbook ile dev verisi ve `WP-MVP4-PM-01` kısım 2.
4. **Faz 3 — G-1 + pack onayları.** Seçiciler: `WP-PROC-PM-01` DL-1 / DL-2, `WP-INT3-01-DL4`.
5. **Faz 4 — G-2 + G-3.** Http doğrulayıcılar: WP-INT3-01 DL-1 / DL-2 / DL-3, `WP-PROC-PM-01` DL-3 / DL-4, `WP-MOD0183-PM-01`.
6. **Faz 5.** `ProductMasterV1` modunun açılması (D1); MOD-0290-FU07 → MOD-0182 DL-5; v1.2'ye bağlı işler (X-05, Global Ürün araması, `uomId` doğrulaması).

`WP-MVP4-PM-01` kısım 1 (`v1` → `v1.1` kodu) G'lerden bağımsızdır; sahip "düzeltildikten sonra" dediği için Faz 2'ye konmuştur, daha erken alınması ayrı karardır.

## 7. Sahiplik ve XMC-001

| Alan | Sahip (kayıt) | Bu programda | XMC-001 notu |
|---|---|---|---|
| `services/Diten.MdmService/**`, PRODUCT-MASTER sözleşmesi, MDM manifesti | Ali / MDM kulesi | Dokunulmaz; G-1, G-2, G-3 Ali'nin işi | Her bulgu Ali'ye soru olarak gider (Bölüm 9) |
| Auth / Platform (servis kimliği MOD-0033-FU02, rol şablonu, `AllowedPairs`) | Ali / Auth | Dokunulmaz | Aynı |
| `services/Diten.InventoryService/**`, Inventory Web (MVP-1, MVP-5) | MVP-1 / MVP-5 CT (Beste) | `WP-MVP1-PM-LIVE-02` | Kendi kapsamı |
| Paylaşılan Web geçidi: `frontend/Diten.Web/Models/Inventory/InventoryGatewayClient.cs`, `InventoryProxy.cs`, `ProductPickerSource.cs` | MOD-0173-FU01 (MVP-1 CT) | Köprü kaldırma bu dosyaları değiştirir | Tüketen MVP-6 (`SupplyChainShipmentsController.cs:262`, `SupplyChainReturnsController.cs:506`): hedef 4010'dan MDM'ye döner → MVP-6 CT'ye bildirim. Procurement ve Manufacturing seçicileri bu sınıfları kullanacaksa paylaşılan bileşen sayılır, sorulur |
| Başlatma betikleri (`run_watch.sh`, `run_all.sh`, `run-diten.sh`, `watch-diten.ps1`) | Paylaşılan; PM-LIVE'dan sonra EES işi dokundu (`83ddbb6a1`, `838e36073` — code owners) | 4010 bloklarının kaldırılması | Paylaşılan dosya: her zaman sorulur; code owners kuralı iş başında ölçülür |
| `services/Diten.ProcurementService/**`, `Views/Procurement/**` (MVP-2) | Pack kaydı: "procurement / merkez (Beste) — MVP-2 sahibi; geliştirme merkezi ekip" (MOD-0142-FU01 `:13`); MOD-0140 satırlarında Cihan | `WP-PROC-PM-01` | Sahiplik iki kayıtta farklı → B-4. `Application/Common/IProductReferenceValidator.cs` dört modülün ortak seam'i |
| `services/Diten.ManufacturingService/**`, `Views/Manufacturing/Boms/**` (MVP-3) | MVP-3 CT (sahip Beste) — WP-INT3-01 künyesi | `WP-INT3-01-DL4` | Kendi kapsamı; `bom.openapi.yaml` değişmez |
| `services/Diten.PlanningService/**` (MOD-0188, 0189), `services/Diten.SafetyStockService/**` (MOD-0191) (MVP-4) | Pack yazarı ElikPenco, onaylayan Beste; birim kararları D1-D6 Ali | `WP-MVP4-PM-01` | PR #227 başka bir dalda açık: aynı dosyaya ikinci değişiklik çakışır → MVP-4 kulesine sorulur |
| `services/Diten.SupplyChainService/**`, `SupplyChainShipmentsController.cs` (MVP-6) | MVP-6 CT; ürün kararları Natig (OD-183-2, OD-186-5) | `WP-MOD0183-PM-01` | SHIPMENT-BUNDLE sürümü sahibinin kararı |
| Sözleşmeler `docs/analysis/contracts/*` | Her biri kendi modül sahibinin (`grn-event` MOD-0142, `shipment-bundle` MOD-0183, `bom` MOD-0193, `requisition-po` MOD-0141) | Değişiklik gerekirse sahibin eklemeli sürümü | Başka sahibin sözleşmesine dokunulmaz |
| `gateway/Diten.ApiGateway/ocelot.json` | integration-agent | **Değişiklik gerekmez:** `/api/product-master/{everything}` → 5059 zaten var (`:465-473`) | — |

## 8. Açık kararlar — Beste

| # | Karar | Seçenekler | Öneri ve gerekçe |
|---|---|---|---|
| B-1 | **Satın alma hangi seviyeden?** Requisition / PO satırı bugün `itemId` zorunlu, `skuId` isteğe bağlı, seviye yok (`requisition-po.openapi.yaml:180-185`) | (a) Ürün düzeyi (Global Ürün ya da kalem), SKU yalnız GRN'de seçilir; (b) her satır SKU düzeyinde (sözleşmede `skuId` zorunlu olur — sıkılaştırma); (c) seçici stoklanabilir satır seçtirir, `itemId` + `skuId` birlikte dolar, sözleşme değişmez | **(c).** Sözleşme değişmez; stokla aynı düzey (K-1); kalemde zaten `skuId == itemId`; K-8'deki SKU çözme sorusu doğmaz. SAP'de de satın alma kalemi stokla aynı malzeme numarasını taşır. Bedeli: ambalaj boyu henüz bilinmeyen talep satırı yazılamaz |
| B-2 | **Brand / Model B açılacak mı?** Model B = CRM "Product" kaydı; kalem değildir, stok tüketmez (MOD-0290-FU04 `:138,384`; domain-config `:62` "Model B'ye dokunma") | (a) kapalı kalır; (b) bazı ekranlarda marka seçimi açılır | **(a).** Sahip kararındaki dört kayıt türü Model A + Item'dır; MVP-1…6 ekranlarında Model B ihtiyacı ölçülmedi |
| B-3 | GRN'de `Item` seviyesi (hammadde / ambalaj mal kabulü) şimdi mi? | (a) bu programda, MOD-0142-FU02 ile; (b) sonra | **(a).** Karar "Item da MDM'den" diyor; `Item` yoksa kalem satırı sipariş edilir ama teslim alınamaz. Kimlik ön kontrolü geçti (`WP-PROC-PM-01` §2) |
| B-4 | MVP-2 işini kim geliştirir ve kim onaylar? | Pack kaydı: merkez (Beste); MOD-0140: Cihan | Soru; öneri yok |
| B-5 | Seçici önce, servis doğrulaması sonra (seçici G-1 ile, doğrulama G-2 + G-3 ile) kabul mü? | (a) evet, iki adım; (b) hayır, birlikte | **(a).** MVP-6 aynı yolu izledi (OD-183-2). Arada servis her kimliği kabul etmeye devam eder; bu bugünkü durumdan kötü değildir |
| B-6 | Köprü ürününe bağlı eski dev verisi | Runbook §4: A tut, B sıfırla | Önceki öneri: GMG kiracısı A, tohum kiracısı B (G1-D4). MVP-5 ve MVP-6 verisi eklendiği için yeniden onay gerekir |
| B-7 | Planning geçmişi Bitmiş Ürün ve Item seviyesini kabul etsin mi? (bugün yalnız Gsku / Lsku) | (a) evet, dört seviye; (b) hayır | Soru (MVP-4 kulesi ve Ali ile); MOD-0188 pack revizyonu ister |
| B-8 | Birim alanı da seçici mi? | (a) seçilen SKU'nun birimleri (`getSkuUom`); (b) MOD-0048 birim listesi; (c) serbest metin kalır | **(a)**, SKU seçilmemişse (b). Gerekçe: Inventory çevrimi zaten `getSkuUom` ile doğruluyor. Not: gereksinim belgesi PO biriminin MOD-0048'den geldiğini söylüyor (`mod-0290-product-master-requirements-all-mvps-2026-10-09.md:58`) |
| B-9 | Procurement pack yolu | (a) dört pakete ayrı dilim; (b) ortak işi MOD-0141 dilimi taşır, diğer üçü tüketir | **(b).** Ortak seam tek yerde değişir; onay sayısı azalır |
| B-10 | Bu kararın kaydı | — | CT `docs/records/decisions/2026-11/` altına yazar |

## 9. Ali'ye sorular

| # | Soru | Neden |
|---|---|---|
| A-1 | G-1, G-2, G-3 için sıra ve tarih | Bütün plan buna bağlı |
| A-2 | "Kullanıcı token'ı MDM'ye iletilmez" kuralı (Manufacturing için, 2026-11-25) Inventory, Procurement, Planning ve SafetyStock için de geçerli mi? Inventory bugün çağıranın token'ını iletiyor (`Diten.InventoryService.Infrastructure/DependencyInjection.cs:53-59`); Planning (`LiveHistoryImportReferences.cs:106-109`) ve SafetyStock (`ProductMasterBaseUomReader.cs:12-16`) da öyle | Geçerliyse PM-LIVE ve MVP-4 işleri G-3'ü de bekler |
| A-3 | Web seçicileri kullanıcının token'ıyla Gateway'den okur (başka yol yok). Stok, satın alma, BOM ve sevkiyat rollerine `mdm.product-master.read` verilmesi kabul mü? Eşitleme anahtarı yalnız Admin ve Viewer'a veriyor; özel rollere otomatik dağıtım olacak mı? | 2026-11-24 kaydı "BOM kullanıcılarına gerekmez" diyor; seçici bunu değiştirir |
| A-4 | Kapsamı Enforced olan ortamlarda Platform `AllowedPairs` 38. çifti (`product-item-sku-master` + `mdm.product-master.read`) kim, ne zaman ekler? | Eksikse o kiracılarda okuma başarısız olur (PM-LIVE kanıtı C-2) |
| A-5 | 1.1.0 dondurulurken: (i) `contractVersion` değeri `v1.1` mi kalacak (Planning tam eşitlik denetliyor); (ii) 401 / 403 / 503 ve 400 `TENANT_CONTEXT_REQUIRED` sözleşmeye yazılacak mı (O-PMLIVE-2); (iii) `getSkuUom` temel birimi olmayan kayıtta `baseUomId` göndermemeye devam edecek mi (M-1) | Tüketici davranışları buna göre sabitlenir |
| A-6 | `stockable-items` araması Global Ürün kodunu (`GP-…`) tarayacak mı (O-PMLIVE-1)? | Kullanıcı ürünü koduyla arar |
| A-7 | "Bir ürünün SKU'ları" (X-05) ve Global Ürün araması (`GET /products?q=`) v1.2 tarihi | B-1 (a) seçilirse ve BOM seçicisinde gerekir |
| A-8 | Servis kimliği işi hangi tüketicileri kapsıyor (kayıt: GOAL, SupplyChain, Manufacturing)? Procurement, Planning, SafetyStock, Inventory dahil mi; kiracı ve tüzel kişi bağlamı servis çağrısında nasıl taşınır? | G-3'ün kapsamı |
| A-9 | MOD-0290-FU07 (GTIN) tarihi | MOD-0182 DL-5 |
| A-10 | Dev ortamında gerçek ürün kayıtlarını (runbook §2: Global Ürün, GSKU, LSKU, kalem; hepsi Active) kim açar? | Kimlik ve kod MDM'den gelir; elle yazılamaz |

## 10. Ölçülmeyenler ve riskler

- **Kısmi inceleme.** Okunanlar: yukarıda yol:satır ile verilen dosyalar ve paketlerin ilgili satırları (bütün paket metni değil). Okunmayanlar: MVP-4 ekranları; MOD-0189 MRP kodu; MOD-0144 Contracts ve MOD-0140 Suppliers formları (ürün alanı `grep` ile bulunmadı); MVP-6'da Loads, Claims, Carrier ekranları; CRM'deki `GlobalProductPicker` uçları (MVP-1…6 dışında).
- Derleme ve test koşulmadı (talimat). Bütün bulgular kod okumasıdır.
- PM-LIVE kanıtındaki yetki ve arama ölçümleri 2026-10-21 tarihlidir; `origin/main`'de yeniden ölçülmedi.
- Plan (Capability Planning) dosyası depoda değil: "plan satırı yok". Dilimlerin plan MVP'si ve yetenek kimliği doğrulanamadı; takip paketi sınırı (`module-pack-standard.md` §16) CT tarafından yeniden değerlendirilir.
- `--discover "GRN Item Level Receiving Material"`: çıkış 3 (inceleme gerekli), rapor-sha256 `1a0cfeecbcd1…`; bulgular MOD-0142 (ebeveyn) ve MOD-0290-FU04 (üretici); aynı işi yapan başka paket bulunmadı. Aracın kendi EKSİK satırları geçerlidir (itilmemiş dallar, sohbetler görülmedi).
- Filoda SafetyStock'un nasıl başlatıldığı ölçülmedi (dört başlatma betiğinde adı geçmiyor).
- Risk: G-1 kapanmadan taklit kaldırılırsa her stok hareketi 503 `PRODUCT_MASTER_UNAVAILABLE` olur (PM-LIVE önizlemesinde ölçüldü).
- Risk: seçiciler MVP sırasına göre ayrı ayrı canlıya alınırsa aynı kiracıda bir ekran gerçek, diğeri taklit kimlik üretir (Faz 2 sırası bunun içindir).

## 11. İş paketi taslakları

| # | Dosya | Paket | Kimlik | Durum |
|---|---|---|---|---|
| a | `execution/domains/supply-chain-execution/work-packs/WP-MVP1-PM-LIVE-02-real-mdm-retarget.md` | MOD-0173, MOD-0173-FU01, MOD-0174 | Yeni MOD / FU yok | draft; kapı G-1 (+ A-2'ye göre G-3) |
| b | `execution/domains/procurement/work-packs/WP-PROC-PM-01-product-pickers-http-validator.md` | MOD-0141, 0142, 0143, 0145 | Yeni FU yok (pack revizyonu); **FU gerekir:** MOD-0142-FU02 adayı (`Item` seviyesi) | draft; seçici G-1, doğrulayıcı G-2 + G-3 |
| c | `execution/domains/supply-chain-execution/work-packs/WP-INT3-01-DL4-manufacturing-bom-product-picker.md` | MOD-0193 (F-0193-02) | Yeni MOD / FU yok | draft; kapı G-1 |
| d | `execution/domains/supply-chain-execution/work-packs/WP-MVP4-PM-01-planning-contract-version-safetystock-mdm-url.md` | MOD-0188 (DL-2), MOD-0191 | Yeni MOD / FU yok | draft; kısım 1 DL-2 onayı, kısım 2 G-1 |
| e | `execution/domains/supply-chain-execution/work-packs/WP-MOD0183-PM-01-shipment-line-product-validation.md` | MOD-0183 (yeni revizyon) | Yeni MOD / FU yok | draft; kapı G-2 + G-3 |
