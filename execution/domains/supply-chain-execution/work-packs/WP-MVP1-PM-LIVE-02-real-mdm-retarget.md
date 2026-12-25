# WP-MVP1-PM-LIVE-02 — MVP-1 / MVP-5 / MVP-6: taklit 4010 → gerçek MDM (PM-LIVE yeniden taşıma)

> **TASLAK — başlama kapısı KAPALI.** Program: `docs/roadmap/plans/product-from-mdm-program-2026-11-30.md`. Kod, commit ya da dağıtım izni değildir.

## Künye

| Alan | Değer |
|---|---|
| Paketler | `MOD-0173-inventory-ledger-valuation.md` (FU-PM-01, `:665-666`: "Closes with WP-MVP1-PM-LIVE"), `MOD-0173-FU01-inventory-ledger-ui.md` (köprü WP-0173-PM0 `:733-740`; "live data still on the 4010 bridge until PM-LIVE" `:579`), `MOD-0174-lot-serial-tracking.md` (iz SKU istemcisi) — üçü de `ready-for-dev` |
| Kimlik | Yeni MOD / FU yok. `verify_module_id.py . --check-id` MOD-0173, MOD-0173-FU01 (`--parent MOD-0173`), MOD-0174 → `OK`, çıkış 0 (2026-11-30) |
| Kapsam yargısı | **Kapsamda:** FU-PM-01 paketin kendi takip maddesi ve kapanış yolu WP-MVP1-PM-LIVE olarak yazılı. FU gerekmez |
| Kaynak iş | Yerel dal `feature/sce/wp-mvp1-pm-live` `6606cd475` (uzakta yok), taban `7c0b58783` (2026-10-21), 4 commit: `58db9ba27` iz istemcisi taban adresi, `1be2dcda6` M-1, `91016f7f1` köprü kaldırma, `6606cd475` kanıt + runbook. Fark: 24 dosya, +692 / −353 |
| Neden yeniden taşıma | `origin/main` (`e51672524`) o tabandan 3333 commit ileride; dokunulan dosyalardan başlatma betikleri ve `ProductMasterHttpClient.cs` main'de değişti (`83ddbb6a1`, `838e36073`, `c5ffb454c`). Yeni tüketiciler geldi (MVP-5, MVP-6). Dal birleştirilmez; değişiklik main üzerinde yeniden uygulanır ve yeniden ölçülür |
| CT doğrulayıcı | MVP-1 / MVP-5 CT (sahip Beste) |
| Durum | **draft** |

## Başlama kapısı

1. **G-1 kapandı:** MDM manifesti `mdm.product-master.read` beyan ediyor (MOD-0290-FU06) ve stok rolündeki kullanıcıyla Gateway'den `GET /api/product-master/stockable-items?status=Active` 200 dönüyor. G-1 olmadan taklit kaldırılırsa her ürün okuması 403, her stok hareketi 503 `PRODUCT_MASTER_UNAVAILABLE` olur (PM-LIVE önizlemesinde ölçüldü).
2. **A-2 cevabı (Ali):** Inventory MDM'ye çağıranın token'ını iletir (`Diten.InventoryService.Infrastructure/DependencyInjection.cs:53-59`, `ForwardCallerHeadersHandler`). Ali "kullanıcı token'ı iletilmez" kuralını Inventory için de isterse bu WP ayrıca **G-3**'ü bekler ve kimlik seam'i dilimi eklenir.
3. Özel stok rollerine anahtar (C-3) ve Enforced kapsamlı ortamlarda Platform `AllowedPairs` 38. çifti (C-2) için sahip belirlendi.
4. Eski dev verisi kararı (program B-6) verildi; gerçek ürün kayıtlarını MDM'de açacak kişi belli (A-10).
5. MVP-6 CT'ye XMC-001 bildirimi yapıldı (aşağıda "XMC-001").

## Bağlam (ölçülen, `origin/main` `e51672524`)

- Servis istemcisi: `Diten.InventoryService.Infrastructure/DependencyInjection.cs:54` `AddHttpClient<IProductMasterClient, ProductMasterHttpClient>` + `:59` çağıran başlık işleyicisi; varsayılan adres `Api/appsettings.json:31` = `http://localhost:5000/api/product-master/` (Gateway). Dört çağrı: `validate` (`ProductMasterHttpClient.cs:35`), `products/{id}` (`:48`), `skus/{id}?level=` (`:65`), `skus/{id}/uom` (`:123`).
- **M-1:** `ProductMasterHttpClient.cs:126` `RequiredString(root, "baseUomId")`; `Application/Common/Upstream/SkuUomInfo.cs:6` `string BaseUomId`. MDM temel birimi olmayan kayıtta alanı göndermez (sözleşmede isteğe bağlı) → bugün 503. Tüketiciler: `MovementMasterDataValidator.cs:168-170`, `CycleCountProductFlags.cs:79-80` (ikisi de boş değeri zaten ele alıyor), `OutboundAllocationPlanner.cs:354` (ölçülecek).
- İz istemcisi: `Api/Traceability/TraceabilityServiceCollectionExtensions.cs:44-46` taban adresini normalleştirmeden kullanır; adres `/` ile bitmezse `skus/{id}` yanlış çözülür.
- Taklit: `run_watch.sh:43-60`, `run_all.sh:60-77`, `run-diten.sh:50-96`, `watch-diten.ps1:46-63` Prism 4010'u başlatır, Inventory'ye `Inventory__Upstream__ProductMasterBaseUrl`, Web'e `Inventory__ProductMasterBaseUrl` verir. `appsettings.Mock.json:23` yalnız `Mock` ortamında yüklenir.
- Web köprüsü: `frontend/Diten.Web/Models/Inventory/ProductMasterBridge.cs` (`:27` ayar anahtarı), kullanım `InventoryGatewayClient.cs:34,74`, `InventoryProxy.cs:33`; test `frontend/Diten.Web.Tests/Inventory/ProductMasterBridgeTests.cs`.
- Köprüden geçen Web okumaları (hepsi `InventoryGatewayClient`): `ProductPickerSource.cs:34-39`; `MasterLabelResolver.cs:59,69`; `MovementFormSources.cs:48-50`; `ExpiryController.cs:359,441`; `Models/Warehouse/CycleCountProxy.cs:170`; **MVP-6:** `SupplyChainShipmentsController.cs:262-265,617`, `SupplyChainReturnsController.cs:506-510`.
- PM-LIVE'da tüketilmeyen, bugün tüketilen işlem: `POST skus/bulk-read` (MVP-6 ad okumaları). PM-LIVE kanıtı bu işlemi ölçmedi.
- MVP-6 seçicisi `baseUomId` taşımayan satırı listeden atar (`SupplyChainShipmentsController.cs:270,273`); gerçek MDM'de temel birimsiz kayıt seçicide görünmez (bulgu, MVP-6'ya).

## Dilimler

| Dilim | Kapsam | Dosyalar |
|---|---|---|
| DL-1 servis uyumu | M-1: `baseUomId` isteğe bağlı okunur, yoksa 422 `UOM_CONVERSION_MISSING` (503 değil). İz istemcisi taban adresi normalleştirilir. MDM'nin gerçek yanıt biçimine karşı tüketici testi | `Infrastructure/Upstream/ProductMasterHttpClient.cs`, `Application/Common/Upstream/SkuUomInfo.cs`, `Api/Traceability/TraceabilityServiceCollectionExtensions.cs`, `Infrastructure/Upstream/UpstreamServicesOptions.cs` (yorum); testler `tests/Diten.InventoryService.Tests/Contract/MdmProductMasterAnswerTests.cs`, `Api/MasterDataValidationTests.cs`, `TestInfrastructure/StubProductMaster.cs` |
| DL-2 köprünün kaldırılması | `ProductMasterBridge.cs` ve testi silinir; `InventoryGatewayClient` köprü parametresi ve `Target` çağrısı, `InventoryProxy` `Resolve` satırı kalkar; dört betikten Prism 4010 bloğu ve iki ortam değişkeni kalkar; guard testi eklenir | `frontend/Diten.Web/Models/Inventory/{ProductMasterBridge,InventoryGatewayClient,InventoryProxy,MovementFormSources}.cs`; `frontend/Diten.Web.Tests/Inventory/ProductMasterGatewayOnlyTests.cs` (yeni), `ProductMasterBridgeTests.cs` (silinir); `run_watch.sh`, `run_all.sh`, `run-diten.sh`, `watch-diten.ps1` |
| DL-3 yeni tüketicilerin uyumu | PM-LIVE'dan sonra gelen çağrılar gerçek MDM yanıtına karşı ölçülür: `bulk-read`, `stockable-items` satır alanları (`baseUomId`, `lotControlled`), `storageConditions`, sayım ve çıkış birimi okumaları. Uyumsuzluk Inventory tarafındaysa düzeltilir; MVP-6 dosyasındaysa bulgu olarak MVP-6 CT'ye gider | Ölçüm; değişiklik yalnız Inventory kapsamındaki dosyalarda |
| DL-4 runbook ve dev verisi | `docs/guides/operations/product-master-live-data-refresh-runbook.md` main'e taşınır ve güncellenir: yeniden kurulum listesine MVP-5 (yerleştirme, dalga, sayım, çıkış) ve MVP-6 (sevkiyat, iade) kayıtları eklenir; ön koşul tablosu G-1 durumuyla yeniden yazılır. **Canlı veri adımlarını ajan yapmaz**; sahibi elle yürütür | runbook; kanıt `docs/records/audits/<yyyy-mm>/…` |
| DL-5 canlı doğrulama | Filoda 4010 olmadan tur: ürün araması, SKU / birim, hareket, lot, karantina, FEFO, recall, yerleştirme, sayım, çıkış, sevkiyat seçicisi | CT yürütür |

`Inventory:Upstream:ProductMasterBaseUrl` ayarı ve `appsettings.Mock.json` **kalır** (PM-LIVE gerekçesi: olağan upstream adresi; `Mock` yalnız runtime-probe ve tarihli kanıt için).

## Kabul kriterleri

- AC-1: Temel birimi olmayan SKU ile hareket → 422 `UOM_CONVERSION_MISSING`; hiçbir şey yazılmaz; 503 dönmez.
- AC-2: Taban adresi sonda `/` olmadan verildiğinde iz istemcisi `…/api/product-master/skus/{id}` adresini çağırır.
- AC-3: `MdmProductMasterAnswerTests`: gövdeler MDM'nin üretim biçim kodundan (`ProductMasterContract`) üretilir, v1.1 şemasına uyar ve Inventory'nin üretim kaydıyla kurulan istemcilerce okunur (ürün: kalem + Global Ürün; SKU: Gsku / Lsku / Item + iz istemcisi; birim: temel birimli ve temel birimsiz; 404 `UNKNOWN_SKU`).
- AC-4: `git grep -n -E "ProductMasterBridge|Inventory:ProductMasterBaseUrl|Inventory__ProductMasterBaseUrl" -- frontend services gateway '*.sh' '*.ps1'` yalnız guard testini döndürür.
- AC-5: Dört betikte ve Inventory `appsettings.json` / `appsettings.Development.json` içinde 4010 geçmez; varsayılan adres Gateway'dir.
- AC-6: Eski köprü ayarı Development'ta dolu olsa bile Web'in ürün okuması Gateway'e gider (çağıranın Bearer'ı ve `X-Tenant-Id` ile).
- AC-7: Anahtarsız token ile ürün okuması: seçici "alınamadı" der; liste ekranları açılmaya devam eder ve ad çözülemeyen satırın gösterimi bugünkü davranışla aynı kalır (2026-10-21 ölçümü: kimlik gösterilir; bu WP gösterimi değiştirmez).
- AC-8: DL-3 ölçüm tablosu: her Web ve servis çağrısı için beklenen alanlar, MDM işlemi, uyum sonucu (PM-LIVE kanıtı §a biçimi), `bulk-read` dahil.
- AC-9: Runbook main'de; canlı veri adımlarının sahibi ve sırası yazılı.
- AC-10 (canlı, CT): DL-5 turunun her adımı gerçek MDM kimliğiyle geçer; Gateway kaydında `product-master` çağrıları 5059'a gider, 4010 dinlemez.

## Testler

- Inventory: `MdmProductMasterAnswerTests` (4), `A_sku_without_a_base_unit_is_422_UOM_CONVERSION_MISSING`; mevcut `PrismConsumedContractSmokeTests` (v1.0) değişmeden yeşil.
- Web: `ProductMasterGatewayOnlyTests` (3): Gateway hedefi; kaynakta köprü yok; betiklerde ve ayarlarda 4010 yok.
- Filtresiz Inventory takımı, `frontend/Diten.Web.Tests`, `tests/architecture`, `Diten.ApiGateway.Tests`; aynı gün `origin/main` tabanıyla karşılaştırma, yeni kırmızı yok; taban kırmızıları adlarıyla. Derleme ve test `dotnet watch` koşan checkout'ta değil, ayrık worktree'de.
- Not (XMC-001): PM-LIVE'da Inventory test projesi MDM Application derlemesine başvuru aldı (`Diten.InventoryService.Tests.csproj` +3 satır) ve MDM'nin üç derleme uyarısı görünür oldu. Bu başvuru başka servisin koduna derleme bağıdır; alternatif (MDM'nin yayımladığı örnek gövdeler) iş başında CT'ye sorulur.

### Sabotajlar (tek değişiklik → kırmızı → bayt-eşit geri al → yeşil)

| # | Değişiklik | Kırmızı olması gereken |
|---|---|---|
| S1 | `baseUomId` yeniden `RequiredString` | temel birimsiz birim testi |
| S2 | İz istemcisinde `/` normalleştirmesi kaldırılır | AC-2 testi |
| S3 | `MovementMasterDataValidator` temel birim yokken 503 fırlatır | AC-1 testi |
| S4 | `InventoryGatewayClient` `/api/product-master/` çağrılarını `127.0.0.1:4010`'a yönlendirir | guard testi (2 teori satırı) |
| S5 | `run_watch.sh` Inventory'ye yeniden `Inventory__Upstream__ProductMasterBaseUrl=…4010` verir | kaynak guard'ı |

## XMC-001

- **MVP-6 (bildirim, sor):** köprü kalkınca `SupplyChainShipmentsController` ve `SupplyChainReturnsController` ürün okumaları 4010 yerine MDM'ye gider. Bu dosyalar değiştirilmez; davranış değişimi paylaşılan `InventoryProxy.Gateway` üzerinden gelir.
- **Başlatma betikleri (paylaşılan, sor):** dört dosya main'de EES güvenlik işiyle değişti; code owners kuralı iş başında ölçülür.
- **MDM, Auth, Platform:** dokunulmaz. `ocelot.json` değişmez (`/api/product-master/{everything}` → 5059 var).

## Yapılmayacaklar

- `services/Diten.MdmService/**`, `services/Diten.AuthService/**`, `services/Diten.Platform/**`, sözleşme dosyaları, `ocelot.json`, `.antigravity/**` değişmez.
- Canlı veritabanı okunmaz, yazılmaz; filodaki çalışan 4010'u CT kaldırır.
- INVENTORY-BUNDLE'a yeni hata kodu (403 için ayrı kod, O-PMLIVE-3) bu WP'de yok; ayrı karar.
- `feature/sce/wp-mvp1-pm-live` dalı birleştirilmez, rebase edilmez; push, PR, `main`'e commit yok; stage yalnız açık yolla.

## Büyüklük

**Orta.** Kod küçük (2026-10-21 farkı 24 dosya, +692 / −353; yarısı test ve belge). Asıl iş DL-3 uyum ölçümü, runbook ve DL-5 canlı turudur. Tek geliştirici + CT turu; süre tahmini verilmedi (G-1 tarihine ve veri kararına bağlı).

## Açık noktalar

- O-1: A-2 (kullanıcı token'ı) — G-3 beklenecek mi.
- O-2: O-PMLIVE-1 (`GP-…` koduyla arama) MDM'de düzeltilmezse seçici ipucu metni "ad ya da SKU kodu" olur (7 dil) — MOD-0173-FU01 dilimi.
- O-3: MDM 403'ün Inventory'de 503 görünmesi (O-PMLIVE-3) yanıltıcı; ayrı kod sözleşme sürümü ister.
- O-4: Inventory MDM'ye `X-Tenant-Id` iletmez (O-PMLIVE-4); 2026-10-21 ölçümü, yeniden ölçülmedi.
- O-5: Test projesinin MDM derlemesine başvurusu (yukarıdaki not).
