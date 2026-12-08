# WP-MOD0183-PM-01 — MVP-6 SupplyChain: sevkiyat satırında servis ürün doğrulaması

> **TASLAK — başlama kapısı KAPALI.** Program: `docs/roadmap/plans/product-from-mdm-program-2026-11-30.md`. Kod, commit ya da dağıtım izni değildir.

## Künye

| Alan | Değer |
|---|---|
| Paket | `execution/domains/supply-chain-execution/module-packs/MOD-0183-shipment-tracking-pod.md` (`ready-for-dev`); ilgili: `MOD-0186-reverse-logistics.md` |
| Kimlik | Yeni MOD / FU yok. `verify_module_id.py . --check-id MOD-0183 --name "Shipment Tracking & POD"` ve `MOD-0186 "Reverse Logistics"` → `OK`, çıkış 0 (2026-11-30) |
| Kapsam yargısı | **Paketin bu sürümünde kapsamda DEĞİL.** Pack `:200` (Dependencies, PRODUCT-MASTER satırı): "a later MOD-0183 revision after the contract is frozen (G6); not a slice of this version". Pack `:1630-1631`: "Not slices of this version: the product check (… dispatchable only after PRODUCT-MASTER is frozen, by a new revision)". Pack `:956`: "the service still does not validate products" (OD-183-2, Natig 2026-11-03: taslak okuma yalnız gösterim ve seçim için). **Yol: MOD-0183 yeni pack revizyonu + yeni dilim + onay** — paketin kendi kuralı. Takip paketi (FU) gerekmez; yeni kimlik açılmadı |
| CT doğrulayıcı | MVP-6 CT; ürünle ilgili kararlar Natig |
| Durum | **draft** |

## Başlama kapısı

1. **G-2:** PRODUCT-MASTER `1.1.0` donduruldu (paketin yazılı ön koşulu; `product-master-bundle.openapi.yaml:19` bugün `1.1.0-draft.16`).
2. **G-3:** MDM servis kimliğini kabul ediyor. Ali 2026-11-24: servis kimliği işi "GOAL ve SupplyChain'in aynı ihtiyacıyla tek işte" yapılacak (`docs/records/decisions/2026-11/mvp3-int3-owner-decisions-01.md`). Kullanıcı token'ı ile geçici adım yok (Ali 2026-11-25, Manufacturing için; SupplyChain için aynı cevap A-2 ile teyit edilir).
3. MOD-0183 pack revizyonu yazıldı, bağımsız incelemeden geçti ve onay satırı alındı.
4. SHIPMENT-BUNDLE için eklemeli sürüm kararı (K-e2) verildi.
5. `WP-MVP1-PM-LIVE-02` bitti (filoda taklit yok).

## Bağlam (ölçülen, `origin/main` `e51672524`)

- Satır doğrulayıcı yalnız biçim denetler: `services/Diten.SupplyChainService/src/Diten.SupplyChainService.Application/Features/Shipments/Validators/ShipmentLineValidator.cs:7` (`ItemId`, `SkuId`, `UomId` boş olamaz), `:8` miktar deseni.
- `CreateShipmentHandler.cs:7` yalnız depo ve istek bağlamı alır; ürün için dış çağrı yok (`:20,45` satırlar olduğu gibi yazılır).
- Serviste ürün ana verisi istemcisi yok: `git grep -i -l -E "product-?master|IProduct" -- services/Diten.SupplyChainService/src` boş.
- Mevcut dış okuma deseni: `Api/Program.cs:85-110` typed `HttpClient` kayıtları (5 s zaman aşımı); MDM tüzel kişi doğrulayıcısı `MdmLegalEntityScopeValidator` (`:110`).
- Web seçicisi var ve yalnız seçtirir: `frontend/Diten.Web/Controllers/SupplyChainShipmentsController.cs:254-275` (`:255` yorumu: "the service still does not validate products"); satırdan `skuId`, `itemId`, `skuLevel`, `uomId` gelir (`:267-271`).
- Sevk anında INVENTORY ürünü zaten doğrular: paket `:716-723` kapalı `inventoryCode` listesi `UNKNOWN_ITEM`, `ITEM_NOT_ACTIVE`, `SKU_ITEM_MISMATCH`, `SKU_LEVEL_NOT_STOCKABLE`, `UOM_CONVERSION_MISSING` kodlarını taşır. Bugün hatalı ürün **kayıt anında değil, sevk denemesinde** yakalanır.
- İade (MOD-0186): satır ürün alanları sevkiyat satırından gelir, yeniden girilmez (pack `:974`, `:1128`); ayrı ürün seçicisi ve ayrı doğrulama gerekmez. Açık: kapalı (Deactivated / Retired) ürünün iadesi (gereksinim belgesi X-01) ve D186-01 (birim eşitliği mi, çevrim mi; pack `:309`).
- Sözleşme: `shipment-bundle.openapi.yaml` `origin/main`'de `3.5.0` (`:15`); bu worktree'nin HEAD'inde `3.5.1`; MOD-0187 / MOD-0185 çalışmaları 3.8.0 önerisi taşıyor. Sürüm iş başında ölçülür. 503 `DEPENDENCY_UNAVAILABLE` örneği sözleşmede var (`:1038-1065`); hangi işlemlere ait olduğu ve `createShipment`'ın 422 kod listesi **ölçülmedi**.
- Gateway: `/api/product-master/{everything}` → 5059 var (`ocelot.json:465-473`); değişmez.

## Kapsam (pack revizyonu onaylandıktan sonra)

| # | İş | Dosyalar |
|---|---|---|
| 1 | Seam `IShipmentProductValidator` (ad çalışma adıdır) + Http uygulaması: `POST /api/product-master/validate`, her satır için `{ itemId, skuId, skuLevel? }`; 200'lük parçalama; yanıt denetimi; kimlik seam'i (servis token'ı) | `Application/Features/Shipments/**`, altyapı sınıfı, `Api/Program.cs` kayıt satırı |
| 2 | `createShipment` akışında doğrulama: bilinmeyen ürün ya da SKU, SKU'nun başka ürüne ait olması, Active olmayan kayıt → kayıt oluşmaz | `CreateShipmentHandler.cs` |
| 3 | Mod anahtarı (Permissive / Http) ve varsayılan: açma ayrı karar; test ortamı sahte doğrulayıcıyla | `Api/appsettings*.json`, DI |
| 4 | Sözleşme: yeni 422 kodları (K-e2) → SHIPMENT-BUNDLE eklemeli sürüm; Web hata metinleri 7 dil | `shipment-bundle.openapi.yaml` (sahibi MOD-0183), `Resources/Views/SupplyChain/**` |
| 5 | Web seçici yorumu ve paket metni güncellenir (`:255` "does not validate" artık doğru değil) | `SupplyChainShipmentsController.cs`, pack |

### Kararlar (pack revizyonunda kapanır; sahip Natig / MVP-6 CT)

- **K-e1 doğrulama anı:** yalnız `createShipment` mı, durum geçişlerinde (ör. sevk öncesi) yeniden mi? Öneri: yalnız oluşturma; sevk anında INVENTORY zaten doğruluyor.
- **K-e2 hata kodları:** (a) INVENTORY ile aynı adlar (`UNKNOWN_ITEM`, `ITEM_NOT_ACTIVE`, `SKU_ITEM_MISMATCH`) `createShipment` 422 listesine eklenir; (b) tek genel kod. Öneri: **(a)** — ekran metinleri zaten bu adlar için var (`InventoryRefused.*`), kullanıcı aynı nedeni aynı sözle görür.
- **K-e3 seviyesiz satır:** `ShipmentLine` `skuLevel` taşımayabilir (paket `:694-698`: seviyesiz satır sevkte 422 `SHIPMENT_LINE_STOCK_INCOMPLETE`). v1.1'de seviye kimlikten çözülür (program K-5). Doğrulama seviyeyi MDM yanıtından alıp satıra yazsın mı? Öneri: yazmasın (kayıt alanı eklemek sözleşme değişikliğidir); yalnız doğrulasın.
- **K-e4 erişilemezlik:** MDM 5xx / zaman aşımı / 401-403 → 503 `DEPENDENCY_UNAVAILABLE`, kayıt oluşmaz; MDM 4xx → 500 + ayrı günlük (WP-INT3-01-DL1 K-2…K-4 ile aynı kurallar).
- **K-e5 iade:** kapalı ürünün iadesi kabul edilir mi (X-01)? Bu WP'nin dışında; MOD-0186 kararı.

## Kabul kriterleri (taslak; pack revizyonuna taşınır)

- AC-1: Var olmayan `itemId` ya da `skuId` ile `createShipment` → 422 (K-e2 kodu), sevkiyat ve geçmiş satırı oluşmaz.
- AC-2: `skuId` gönderilen `itemId`'ye ait değilse → 422, kayıt oluşmaz.
- AC-3: Active olmayan ürün ya da SKU → 422, kayıt oluşmaz.
- AC-4: Başka kiracının kimliği "yok" cevabı alır (ifşa yok); istek kiracı ve tüzel kişi bağlamıyla gider.
- AC-5: MDM erişilemez → 503 `DEPENDENCY_UNAVAILABLE`, kayıt oluşmaz; MDM 400 → 500, kayıt oluşmaz; çağıranın iptali 503'e çevrilmez.
- AC-6: 201 satırlık sevkiyat → 2 doğrulama isteği, her biri en çok 200 kimlik.
- AC-7: Mod `Permissive` iken bugünkü davranış aynen (mevcut testler değişmeden yeşil).
- AC-8: Yeni hata metinleri 7 dilde; ekranda genel doğrulama metni değil kodun kendi metni görünür.
- AC-9: Sözleşme sürümü eklemelidir; `ContractErrorCodeParityTests` yeşil.
- AC-10: MDM çağrısı servis kimliğiyle gider; kullanıcının `Authorization` başlığı MDM'ye iletilmez.

## Testler ve sabotajlar

- Birim: sahte `HttpMessageHandler` ile parça sayısı, eşleme tablosu, yanıt denetimi, iptal, başlıklar.
- API: gerçek istemciyi koruyan alt fabrika; her testte sahte işleyici çağrı sayısı > 0.
- Sözleşme: SHIPMENT-BUNDLE eşlik testi; Web: hata kodu → metin eşlemesi, 7 resx paritesi.
- Koşu: filtresiz SupplyChain takımı (kendi replica set'i), `frontend/Diten.Web.Tests`, `tests/architecture`; aynı gün `origin/main` tabanı; LF worktree (`core.autocrlf=false`).

| # | Sabotaj (tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | `createShipment` doğrulama çağrısı kaldırılır | AC-1, AC-2, AC-3 |
| S2 | `Http` dalında `Permissive` kaydedilir | AC-1, DI testi |
| S3 | 5xx "bilinmeyen ürün"e eşlenir | AC-5 |
| S4 | 4xx "erişilemez"e eşlenir | AC-5 (500 bekleyen test) |
| S5 | Yanıt denetimi kaldırılır (sonuçta olmayan kimlik = bilinmeyen) | bozuk yanıt testi |
| S6 | Kullanıcının `Authorization` başlığı MDM'ye iletilir | AC-10 |
| S7 | `lifecycleStatus` denetimi kaldırılır | AC-3 |
| S8 | Parça boyu 200 → 201 | AC-6 |

## XMC-001 ve yapılmayacaklar

- Bu taslağı MVP-1 / MVP-5 kulesi hazırladı; MOD-0183 MVP-6'nın modülüdür. **Pack revizyonunu ve işi MVP-6 kulesi sahiplenir**; bu belge girdidir.
- `services/Diten.MdmService/**`, `services/Diten.InventoryService/**`, `ocelot.json`, `product-master-bundle*.yaml`, `.antigravity/**` değişmez.
- İade (MOD-0186), yük (MOD-0185) ve talep (MOD-0187) ekranlarına ürün doğrulaması eklenmez.
- Push, PR, `main`'e commit yok; stage yalnız açık yolla.

## Büyüklük

**Orta.** Servis: 1 seam, 1 altyapı sınıfı, 1 işleyici, DI ve testler (Manufacturing'in Http doğrulayıcısı emsal). Ek yük: pack revizyonu + bağımsız inceleme + SHIPMENT-BUNDLE sürümü + 7 dil metin. Süre tahmini verilmedi.

## Açık noktalar

- O-1: G-2 ve G-3 tarihleri (program A-1); servis kimliğinde kiracı ve tüzel kişi bağlamının taşınması (A-8).
- O-2: `createShipment` 422 kod listesi ve 503 örneğinin hangi işlemlere ait olduğu ölçülmedi.
- O-3: Mevcut sevkiyat kayıtları (taklit kimlikli satırlar) doğrulama açıldığında geçmişe dönük denetlenmez; yalnız yeni kayıt. Eski satırlar sevk denemesinde INVENTORY tarafından reddedilir — runbook veri kararına bağlı (program B-6).
- O-4: Web seçicisi temel birimi olmayan satırı listeden atıyor (`SupplyChainShipmentsController.cs:270,273`); gerçek MDM verisinde görünmeyen ürün şikâyeti doğabilir — MVP-6 kulesine bulgu.
