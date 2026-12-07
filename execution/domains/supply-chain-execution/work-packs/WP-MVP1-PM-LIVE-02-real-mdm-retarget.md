# WP-MVP1-PM-LIVE-02 — MVP-1 / MVP-5 / MVP-6: taklit 4010 → gerçek MDM (PM-LIVE yeniden taşıma)

Tarih: 2026-11-30 (taslak) · yeniden ölçüm **2026-12-07** (MVP-1 hattı `ee02dfe11`) · Veren: merkez CT (Beste adına) · Durum: **TASLAK —
başlama kapısı KAPALI** (kod kapısı: paket onay satırı / kodlama yetkisi kararı K-1; canlı tur kapısı: ürün verisi yüklemesi
V-0…V-4 ve eski veri kararı B-6). §2 Ali yanıtı 2026-12-07 ile güncellendi; C-3 ve K-7 kapandı. Neden hazır değil: §0 tablosu.

> Program: `docs/roadmap/plans/product-from-mdm-program-2026-11-30.md`. Bu belge kod, commit, push, PR ya da dağıtım izni değildir.
> Paket ile bu iş notu çelişirse **paket geçerlidir**; çelişkiyi CT'ye yaz, kendin çözme.

## Künye

| Alan | Değer |
|---|---|
| Paketler | `MOD-0173-inventory-ledger-valuation.md` (FU-PM-01, `:665-666`: "Closes with WP-MVP1-PM-LIVE"), `MOD-0173-FU01-inventory-ledger-ui.md` (köprü WP-0173-PM0 `:733-740`; "live data still on the 4010 bridge until PM-LIVE" `:579`), `MOD-0174-lot-serial-tracking.md` (iz SKU istemcisi) — üçü de `status: ready-for-dev` |
| Kimlik | Yeni MOD / FU yok. `PYTHONUTF8=1 python3 -P .antigravity/scripts/verify_module_id.py . --check-id MOD-0173 --name "Inventory Ledger & Valuation"`, `--check-id MOD-0173-FU01 --name "Inventory Ledger UI" --parent MOD-0173`, `--check-id MOD-0174 --name "Lot/Batch/Serial Tracking"` → üçü `OK … proven against Blueprint/registry`, çıkış 0 (**2026-12-07**, worktree `wms-ct-01`) |
| Kapsam yargısı | **Kapsamda:** FU-PM-01 paketin kendi takip maddesi ve kapanış yolu WP-MVP1-PM-LIVE olarak yazılı. FU gerekmez. Ürün verisi yüklemesi (§2) kod değil, ortam hazırlığıdır |
| Kaynak iş | Yerel dal `feature/sce/wp-mvp1-pm-live` `6606cd475` (uzakta yok), taban `7c0b58783` (2026-10-21), 4 commit: `58db9ba27` iz istemcisi taban adresi, `1be2dcda6` M-1, `91016f7f1` köprü kaldırma, `6606cd475` kanıt + runbook. Fark: 24 dosya, +692 / −353. **Birleştirilmez, rebase edilmez;** değişiklik hatta yeniden uygulanır |
| Neden yeniden taşıma | O dal tabanından bu yana başlatma betikleri, `ProductMasterHttpClient.cs` ve tüketiciler değişti; yeni tüketiciler geldi (MVP-5, MVP-6, hatta MOD-0181 / MOD-0182 SKU adı okuması — §1) |
| Ölçüm tabanı | MVP-1 hattı `ee02dfe11` (`C:/Users/Ali/erp-vnext-wt-line-1204`, salt okunur) ve `origin/main` `fa6b5d517`. `fa6b5d517` hattın atasıdır (`git merge-base --is-ancestor` → evet); hat main'in **226** commit önünde, main hattın 0 commit önünde. Kaynaklar `git show` / `git grep` ile okundu; build, test, canlı ölçüm **koşulmadı** |
| Çalışma dalı (öneri) | Tek çalışma dalı: MVP-1 hattı `feature/sce/mod-0173-inventory-ledger-valuation`; derleme / test / sabotaj **ayrık worktree**'de (Inventory 5067 ana checkout'tan `dotnet watch` ile koşar). WP-0175-Q5-03 BBB-8 emsali; bu iş için ayrıca yazılı karar → K-2 |
| CT doğrulayıcı | MVP-1 / MVP-5 CT (sahip Beste) |
| Durum | **draft** |

## 0. Başlama kapıları (fail-closed — biri tutmazsa kod yok)

| # | Kapı | Bugün (ölçüm 2026-12-07, hat `ee02dfe11`) | Kim |
|---|---|---|---|
| G-1 | **A-1: MDM `mdm.product-master.read` anahtarını beyan eder** | **Kodda karşılandı (hatta ve main'de).** `services/Diten.MdmService/src/Diten.MdmService.Api/ModuleRegistration/ProductItemSkuMasterManifestProvider.cs:50-52` (MOD-0290-FU06, "declared as a non-UI View action") ve `:121` `READ_PRODUCT_MASTER`; Auth `DefaultRolePermissionTemplate.cs:163-167` (`EntitlementOnlyViewerPermissions` içinde — Viewer anahtarı ürün modülü hakkıyla alır); Auth hak profili `ProductIdentityLifecycleEntitlementGrantProfile.cs:58`; Platform izin listesi `TrustedLegalEntityScopeCredentialAuthenticator.cs:13,53-55` (38. anahtar). Gateway `ocelot.json:513-521` `/api/product-master/{everything}` → MDM 5059 (değişiklik gerekmez). **Ölçülmedi:** stok rolündeki kullanıcıyla Gateway'den `GET /api/product-master/stockable-items?status=Active` → 200 (canlı; filo ve gerçek ürün kaydı gerekir, §2). İş başında CT ölçer | CT |
| G-2 | **A-2 (eski): kullanıcı token'ı mı servis token'ı mı?** | **Kapandı.** Ali 2026-11-30 (`docs/records/decisions/2026-11/ali-mdm-auth-answers-2026-11-30.md` §1): ekranda ürün seçilen yerler (Envanter, Depo, Web seçicileri) **kullanıcı token'ıyla** devam eder; "seçiciler A-3'ü beklemez; A-1 onları açar". Inventory bugün çağıranın token'ını iletir (`Diten.InventoryService.Infrastructure/DependencyInjection.cs:53-59`, `ForwardCallerHeadersHandler`) — değişmez. Kimlik seam'i dilimi **yok** | — |
| G-3 | **Paket onayı ve kodlama yetkisi** | **KAPALI.** `execution/approvals/approvals.tsv`'de `MOD-0173-inventory-ledger-valuation.md`, `MOD-0173-FU01-inventory-ledger-ui.md` ve `MOD-0174-lot-serial-tracking.md` için **satır yok** (hem `origin/main` hem `ee02dfe11`; `grep -n "MOD-0173\|MOD-0174"` → yalnız `MOD-0173-FU03` satırları 63, 69, 75). Paketler `approvals.tsv` öncesi dönemde `ready-for-dev` oldu. `PYTHONUTF8=1 python3 scripts/pack_approval.py check …/MOD-0173-inventory-ledger-valuation.md --ref origin/main` → "**sonuç: onay dosyası güvenilmez — hiçbir onay geçmez**", çıkış 1 (2026-12-07, bu worktree). WP-0175-Q5-03 BBB-7 emsali: sahip "karar kaydı + iş notu yeter, araç kırmızı kalır" diyebilir ya da onay satırı istenir → **K-1** | Beste (yetki); onay satırı gerekirse Ali (yazan ≠ onaylayan) |
| G-4 | **C-3: stok rolleri anahtarı alır** | **Kapandı (Ali yanıtı 2026-12-07).** Anahtar otomatik yalnız **Admin** ve **Viewer**'a gelir (`DefaultRolePermissionTemplate.cs:163-167`); stok / satın alma / BOM / sevkiyat rollerine deneme ortamında **kiracı yöneticisi elle ekler** (§2.1 R-7, §2.5 V-3b). Kod kapısı değildir; canlı tur adımıdır → K-4 kapalı | — |
| G-5 | **Aynı dosyada açık iş** | İş başında `git log -1 --format=%h -- <§3 dosyaları>` ve `git grep -n "ProductMasterBridge\|ProductMasterHttpClient" -- execution/domains/*/work-packs` ölçülür. Bugün: köprü dosyaları en son `83ddbb6a1`'de değişti; MVP-4 `WP-MVP4-PM-01` başka servis (Planning / SafetyStock), çakışmaz | CT |
| G-6 | **XMC-001 bildirimi** | **Yapılmadı.** MVP-6 (sevkiyat, iade seçicileri) ve başlatma betikleri (paylaşılan) için bildirim §6'da; gönderilmeden kod yok | CT |

**Canlı tur kapıları (kodu durdurmaz, DL-5'i durdurur):** V-0…V-4 ürün verisi yüklemesi (§2), B-6 eski veri kararı (K-3), C-2 Enforced
ortam çifti (K-5; yalnız Enforced kiracıda).

**Kapı durumu: KAPALI.** Açılması için G-3 (K-1) ve G-6 gerekir (G-4 kapandı); G-1'in canlı yarısı ve G-5 iş başında CT tarafından ölçülür.

## 1. Bağlam (ölçülen, hat `ee02dfe11`)

- **Servis istemcisi:** `services/Diten.InventoryService/src/Diten.InventoryService.Infrastructure/DependencyInjection.cs:54`
  `AddHttpClient<IProductMasterClient, ProductMasterHttpClient>` + `:59` çağıran başlık işleyicisi; varsayılan adres
  `Api/appsettings.json:31` = `http://localhost:5000/api/product-master/` (Gateway). Dört çağrı: `validate`
  (`Infrastructure/Upstream/ProductMasterHttpClient.cs:35`), `products/{id}` (`:48`), `skus/{id}?level=` (`:65`), `skus/{id}/uom` (`:125`).
- **Hatta main'den fark:** `ProductMasterHttpClient.cs` ve `Application/Common/Upstream/SkuReference.cs` hatta değişti (`b19765ef2`, MOD-0182
  DL-1 FIX-01): `getSku` yanıtından isteğe bağlı **`name`** okunur (`ProductMasterHttpClient.cs:84-86`, `SkuReference.Name`). Yeni tüketici:
  MOD-0181-FU01 sayım satırları, MOD-0182 `ScanResolved`. DL-3 bunu da ölçer.
- **M-1:** `ProductMasterHttpClient.cs:128` `UpstreamHttp.RequiredString(root, "baseUomId")`; `Application/Common/Upstream/SkuUomInfo.cs:6`
  `string BaseUomId`. MDM temel birimi olmayan kayıtta alanı göndermez (sözleşmede isteğe bağlı) → bugün 503. Tüketiciler:
  `MovementMasterDataValidator.cs`, `CycleCountProductFlags.cs` (boş değeri ele alıyor), `OutboundAllocationPlanner.cs` (ölçülecek).
- **İz istemcisi:** `Api/Traceability/TraceabilityServiceCollectionExtensions.cs:44-50` taban adresini normalleştirmeden `BaseAddress` yapar;
  adres `/` ile bitmezse `skus/{id}` yanlış çözülür.
- **Taklit (4010):** `run_watch.sh:43-60`, `run_all.sh:36-77`, `run-diten.sh:9-96`, `watch-diten.ps1:14-67` Prism 4010'u başlatır; Inventory'ye
  `Inventory__Upstream__ProductMasterBaseUrl`, Web'e `Inventory__ProductMasterBaseUrl` verir. `Api/appsettings.Mock.json:23` yalnız `Mock`
  ortamında yüklenir; `tests/runtime-probe/run-runtime-probe.ps1:25` kendi 4010'unu kullanır (kalır).
- **Web köprüsü:** `frontend/Diten.Web/Models/Inventory/ProductMasterBridge.cs` (`:27` ayar anahtarı, `:28` önek); kullanım
  `InventoryGatewayClient.cs:33-34,74`, `InventoryProxy.cs:33`; test `frontend/Diten.Web.Tests/Inventory/ProductMasterBridgeTests.cs`.
- **Köprüden geçen Web okumaları** (`InventoryGatewayClient` / `InventoryProxy.Gateway`): `ProductPickerSource.cs:34-39`;
  `MasterLabelResolver.cs:59,69`; `MovementFormSources.cs:48-50`; `ExpiryController.cs:359,441`; `Models/Warehouse/CycleCountProxy.cs:170`;
  **MVP-6:** `SupplyChainShipmentsController.cs:264,617`, `SupplyChainReturnsController.cs:512`.
- **Köprüden geçmeyen** (bugün de Gateway'e gider, bu işte değişmez): `Commercial/CommercialPricingController.cs:549`,
  `Commercial/PreOrdersController.cs:552` (kendi `ReadDataAsync`'leri).
- PM-LIVE'da ölçülmeyen, bugün tüketilen işlemler: `POST skus/bulk-read` (MVP-6 ad okumaları), `getSku.name` (MOD-0181 / 0182).
- MVP-6 seçicisi `baseUomId` taşımayan satırı listeden atar (`SupplyChainShipmentsController.cs:273`); gerçek MDM'de temel birimsiz kayıt
  seçicide görünmez (bulgu, MVP-6'ya; ürün verisi yüklemesinde her GSKU'ya temel birim verilirse görünmez olmaz — V-2).

## 2. Ürün verisi yükleme (ön koşul — Beste 2026-12-07; yol: Ali yanıtı 2026-12-07)

**Karar (Beste, 2026-12-07, sohbette):** dev ortamındaki gerçek ürün kayıtlarını (**Global Ürün, Global SKU, Lokal SKU, Item; hepsi Aktif**)
merkez (biz) açar; liste Beste'nin vereceği **Excel** dosyasıdır; yerel ortama yüklenir. Bu, programın **A-10** sorusunun ve Ali'nin
11-30 listesindeki **A-4 (d)** ("dev / test ürün verisi runbook'u — MDM kulesi yazacak") maddesinin yerini alır.

**Yol (Ali yanıtı 2026-12-07 — MDM sahibi; Beste sohbete yapıştırdı):** yükleme **MDM API'si ile, Gateway (5000) üzerinden** yapılır.
Ali bu yanıtla yüklemeyi merkezin API ile yapmasını kabul etti; ayrı bildirim gerekmez (K-7 kapandı).

### 2.1 Kurallar (Ali yanıtı 2026-12-07; ölçüm hat `ee02dfe11`, aynısı `origin/main`)

| # | Kural | Ölçüm |
|---|---|---|
| R-1 | **MDM'de içe aktarma ucu yok.** Kayıtlar genel API uçlarıyla tek tek açılır | `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/` altında `import` / `upload` / `template` ucu yok; yalnız `ProductMasterController.cs:70` `skus/bulk-read` (okuma) ve `BanksController.cs:85` `bulk-delete`. Marka: `BrandProductContractModels.cs:81` "there is no import" |
| R-2 | **Doğrudan Mongo'ya yazılmaz.** Kod sayacı ilerlemez (sonra API'nin verdiği kodlarla çakışır), rezervasyon bağı ve denetim kaydı oluşmaz | Kuralın gerekçesi Ali'nin; kod tarafı ölçülmedi (sayaç ve denetim yazımı canlı ölçüm ister) |
| R-3 | **`scripts/data-load/load_global_products.py` KULLANILMAZ** (yalnız Global Ürün yazar, onayı atlar) | Dosya hatta ve `origin/main`'de var. Kendi başlığı (`:1-14`): Mongo'ya doğrudan yazar, `LifecycleStatus=IdentityApproved(3)` verir, kodu `GP-{seq}` diye kendi üretir, `mdm_code_reservations` defterini doldurmaz — R-2'nin anlattığı bozulmanın ta kendisi |
| R-4 | **Kodu sunucu verir.** Önekler `GP-`, `GS-`, `LS-`, `FG-`, `IT-`; "`GSKU-` / `LSKU-`" öneki **yok**. Excel'de kod ya da kısaltma sütunu gerekmez | `Persistence/Repositories/CodeReservationRepository.cs:610-616` (`GP`, `GS`, `LS`, `FG`, `IT`); `AuditIntentDeliveryRepository.cs:1571-1573` (`GP-`, `GS-`, `LS-`) |
| R-5 | **Aktif olma Work Center onayıyla olur.** Onaycı izni `platform.workflow.tasks.approve`, rolü `ProductIdentityApprover`; **onaycı, kaydı girenden farklı kişidir** | Auth `ProductIdentityLifecycleEntitlementGrantProfile.cs:64` (`WorkflowTasksApprove`), `:68` (`ApproverRole = "ProductIdentityApprover"`); Platform `WorkflowModels.cs:16`. Kendi kaydını onaylayamama: `FirstGskuIdentityWorkflowProcessor.cs:1964` `FIRST_GSKU_IDENTITY_SELF_APPROVAL_IGNORED` (GSKU için ölçüldü; GP / LSKU / Item için **ölçülmedi**, Ali'nin kuralı geçerli) |
| R-6 | **Bitmiş Ürün (`FG-`) bugün API ile Aktif yapılamaz** (gönderme ucu yok). Gerekirse MDM işi olarak sıraya alınır; dört düzey (GP, GSKU, LSKU, Item) etkilenmez | `FinishedGoodsController.cs:43` `drafts`, `:52` `cancel-draft`, `:72` `operator/child-admission-repairs` — `submit` yok (hat ve `origin/main` aynı). Stok alanı ucu var: `StockBehaviourController.cs:59` |
| R-7 | **Ürün okuma izni** (`mdm.product-master.read`) otomatik yalnız **Admin** ve **Viewer**'a gelir; stok / satın alma / BOM / sevkiyat rollerine **kiracı yöneticisi elle ekler** (deneme ortamında elle — C-3 kapandı). Var olan kiracılarda manifest güncellemesi kendiliğinden eşitlenmez | Auth `DefaultRolePermissionTemplate.cs:163-167` (`EntitlementOnlyViewerPermissions`). "Var olan kiracıda eşitlenmez" kısmı ölçülmedi (Ali'nin sözü) |

### 2.2 Yerel kurulum ve yükleme sırası (Ali yanıtı 2026-12-07; ajan canlı veritabanına ve filoya dokunmaz)

| # | Adım | Ölçüm (hat `ee02dfe11`) |
|---|---|---|
| L-1 | MDM servisini **bir kez başlat** (dizinler oluşsun) | Ölçülmedi (canlı) |
| L-2 | Kiracıya **`product-item-sku-master`** modül hakkı ver | Modül kodu: `ProductItemSkuMasterManifestProvider.cs` (G-1). Hakkın hangi ekrandan / uçtan verildiği **ölçülmedi** |
| L-3 | `scripts/dev/setup-service-trust.ps1 -TenantId <kiracı> -ApproverUserId <onaycı>` (ya da `.sh`) ile **GP, GSKU, LSKU onay zincirleri** | `scripts/dev/setup-service-trust.ps1:5,10-11` (iki zorunlu parametre); araç `services/Diten.AuthService/tools/Diten.AuthService.DevTrustBootstrap/DevTrustBootstrapCommand.cs`: Auth / Platform / MDM dizinlerine birer `appsettings.Development.local.json` yazar (`:12-15,23`); **üzerine yazmaz** — üçü varsa "already set up", bir kısmı varsa durur (`:17-18`). MDM dosyasına GP akışı (`:226-233`) ile `FirstGskuIdentityWorkflow`, `GskuCorrectionWorkflow`, `GskuRetirementRequestWorkflow`, `LskuIdentityWorkflow`, `LskuRetirementRequestWorkflow` + işçilerini `Enabled=true` ve `CandidatePrincipalIds` = onaycılar olarak yazar (`:237-253`). **Item bölümünü yazmaz** (L-4). Platform tarafındaki güvenilir başlatma listesine `("Item","ITEM-ACTIVATION")` girer (`:59-62`) |
| L-3b | Onay tanımlarını kiracıya kur ve yayımla: `scripts/dev/ensure-workflow-templates.ps1 -Tenant <kiracı>` (kuru koşu) → `-Apply` | Ali'nin listesinde ayrı adım yok; CT ölçümü. `docs/guides/operations/service-trust-chain-runbook.md:92-104` ("Nothing seeds it at start-up"): yedi tanım (`GLOBAL-PRODUCT-IDENTITY`, `GSKU-IDENTITY`, `GSKU-CORRECTION`, `GSKU-RETIREMENT-REQUEST`, `LSKU-IDENTITY`, `LSKU-RETIREMENT-REQUEST`, `ITEM-ACTIVATION`) katalogdan (`services/Diten.Platform/src/Diten.Platform.API/Seed/workflow-templates/product-identity-templates.json`, `ITEM-ACTIVATION` `:138`) kurulur; var olanı ezmez. Betik `scripts/dev/ensure-workflow-templates.ps1:1-17` (`-Apply` yoksa kuru koşu). Hatta ve `origin/main`'de var |
| L-4 | **Item onayı:** MDM'nin git-dışı `appsettings.Development.local.json` dosyasına elle `ItemActivationWorkflow: { Enabled: true, ApproverPositionId: <Kalite Müdürü pozisyon kimliği> }`; `ITEM-ACTIVATION` tanımı kurulu ve yayımlı (L-3b). Yoksa Item gönderimi **503** | `ItemActivationWorkflowOptions.cs:5-8` ("Off by default: a submit answers 503 ITEM_ACTIVATION_APPROVAL_UNAVAILABLE and writes nothing"; onaycı bir **pozisyon** kimliği), `:12` `Enabled`, `:15` `ApproverPositionId`; izli ayar `Diten.MdmService.Api/appsettings.Development.json:53` (not: "Enabled and ApproverPositionId … go to the git-ignored appsettings.Development.local.json by hand: the trust bootstrap … does not write this flow's section"), `:54-57` (`TemplateCode: ITEM-ACTIVATION`, `ReasonCode: ITEM_ACTIVATION_APPROVAL`); Platform izli listesi `Diten.Platform.API/appsettings.Development.json:276-277` (`Item` / `ITEM-ACTIVATION`). Kalite Müdürü pozisyonunun dev verisinde var olup olmadığı **ölçülmedi** (K-11) |
| L-5 | **Global Ürün:** kod rezervasyonu → taslak → gönder → onay | `GlobalProductsController.cs:54` `POST api/global-products/code-reservations`, `:61` `POST …/drafts`, `:114` `POST …/{id}/submit` (izin `mdm.global-products.create` `:55,62`) |
| L-6 | **GSKU:** taslak (`GlobalProductId`, `PackQuantity`, `PackUomCode`) → stok alanları → gönder → onay | `GskusController.cs:57-64` `POST api/gskus/drafts` (`Idempotency-Key` başlığı zorunlu), `:67` `PUT api/gskus/{id}` (`PackQuantity`, `PackUomCode` `:257-260`), `:96` `POST …/{id}/submit`; stok alanları `StockBehaviourController.cs:26` `PUT api/gskus/{id}/stock-behaviour`. Taslak gövdesinin (`CreateFirstGskuDraftFacadeRequest`) alan listesi **ölçülmedi** |
| L-7 | **LSKU:** taslak (`GskuId`, `MarketCode`) → stok alanları → gönder → onay | `LskusController.cs:44-66` `POST api/lskus/drafts` (`GskuId`, `MarketCode`; `Idempotency-Key` zorunlu), `StockBehaviourController.cs:44` `PUT api/lskus/{id}/stock-behaviour`, `LskusController.cs:100` `POST …/{id}/submit` |
| L-8 | **Item:** oluştur → stok alanları → gönder → onay | `ItemsController.cs:59` `POST api/mdm/items`, `:65` `PUT api/mdm/items/{id}`, `:71` `POST …/{id}/submit`. Item için ayrı `stock-behaviour` ucu yok (`StockBehaviourController` yalnız GSKU / LSKU / FG); stok alanlarının `PUT` gövdesinde olduğu **ölçülmedi** |
| L-9 | **Tüzel kişi kapsam açılımı yapılmaz** (açılım yoksa kayıtlar görünür) | Ölçülmedi (Ali'nin sözü) |

### 2.3 Yükleme yolu — seçenekler (ikisi de API üzerinden)

| Yol | Ne | Artı | Eksi |
|---|---|---|---|
| **Y-1 Ekranlardan elle** | Ana Veri → Global Ürünler / GSKU / LSKU / Item ekranlarından Excel satırları L-5…L-8 sırasıyla tek tek girilir; ikinci kullanıcı Work Center'da onaylar | Kod yok; MDM doğrulamaları ve onay akışı aynen çalışır; L-1…L-4 bitince hemen başlar | Ürün başına 4 kayıt + 4 onay; 20+ üründe uzun ve hataya açık |
| **Y-2 Tek seferlik yükleme betiği (MDM API, Gateway 5000)** | Excel'i okur, L-5…L-8 uçlarını sırayla çağırır (taslak → stok alanları → gönder); onaylar yine Work Center'da ikinci kullanıcıyla. Oturum token'ını **Beste kendisi verir** (ajan parola / token girmez, token dosyaya yazılmaz). Çıktı: Excel satırı → MDM kimliği / sunucunun verdiği kod eşleme dosyası | Tekrarlanabilir (kuru koşu + gerçek koşu); doğrulamalar ve iş akışı aynen çalışır | Yazımı ~1 gün; gövde alanları iş başında `create-options` / `options` uçlarından ölçülür; onay adımı yine elle |
| Y-3 MDM'ye içe aktarma özelliği | MOD-0290 altında yeni FU (MDM sahibi Ali; XMC-001) | Kalıcı çözüm | Bu WP'nin kapsamı dışında |
| ~~Y-4 Doğrudan Mongo / `load_global_products.py`~~ | — | — | **Yasak** (R-2, R-3; RCS-001) |

**Y-2 sınırları:** betik **doğrudan Mongo'ya yazmaz** ve `load_global_products.py`'yi çağırmaz / kopyalamaz; yalnız Gateway'deki genel uçları
kullanır; kod üretmez (R-4); onay vermez (R-5). Yalnız `execution/domains/supply-chain-execution/work-packs/scripts/` altında yazılır
(emsal `wp0289_dl1_accept.py`; servis kodu değildir). **Excel dosyası depoya konmaz** (kişisel / ticari veri olabilir); depoya yalnız sütun
şablonu konur.

**Öneri:** liste **≤ 20 ürün** ise **Y-1**; daha büyükse **Y-2**. Karar → K-6 (Excel'deki ürün sayısı → K-8).

### 2.4 Excel'den beklenen sütunlar (öneri; kesin alan listesi iş başında `create-options` / `options` uçlarından ölçülür)

Kod sütunu **yok** (R-4: kodu sunucu verir).

| Kayıt | Sütunlar |
|---|---|
| Global Ürün | ürün adı (tr; varsa en), marka (varsa), ürün tipi |
| Global SKU | bağlı Global Ürün (satır anahtarı), ambalaj miktarı + birimi (`PackQuantity`, `PackUomCode`), **temel birim** (UN/ECE Rec 20 kodu, ör. `C62` adet, `XBX` kutu), raf ömrü (gün), tekrar test (gün, varsa), asgari kalan raf ömrü (gün, varsa), **lot takipli** (evet / hayır), saklama koşulu (varsa) |
| Lokal SKU | bağlı GSKU (satır anahtarı), pazar (`MarketCode`, ör. `TR`), **seri takipli** (evet / hayır), GTIN (boş kalabilir — MOD-0290-FU07 henüz yok) |
| Item | ad, tür (hammadde / ambalaj …), temel birim |
| Bitmiş Ürün | yalnız Aktif FG gerekiyorsa (K-10); bugün Aktif yapılamaz (R-6) |

Tüzel kişi / şirket kapsam sütunu **gerekmez** (L-9: açılım yapılmaz).

### 2.5 Adımlar (sahibi elle yürütür; ajan canlı veritabanına dokunmaz)

| # | Adım | Sahip | Kanıt |
|---|---|---|---|
| V-0 | L-1…L-4 yerel kurulum (MDM bir kez başlar, modül hakkı, `setup-service-trust`, `ensure-workflow-templates -Apply`, Item `ItemActivationWorkflow` ayarı) | merkez (Beste) | komut çıktıları; Item gönderiminin 503 dönmediği |
| V-1 | Beste Excel'i verir; CT §2.4'e göre denetler (eksik temel birim, raf ömrü, pazar) | Beste, CT | denetim notu |
| V-2 | Kayıtlar Y-1 ya da Y-2 ile L-5…L-8 sırasıyla açılır; her GSKU'da temel birim dolu (yoksa Inventory hareketi 422 `UOM_CONVERSION_MISSING`, MVP-6 seçicisi satırı gizler) | merkez (Beste) | eşleme dosyası: Excel satırı → `itemId` / `skuId` / sunucu kodu |
| V-3 | Kaydı girenden **farklı** bir `ProductIdentityApprover` kullanıcısı Work Center'da onaylar (`platform.workflow.tasks.approve`); hepsi **Active** | CCC-17'deki ikinci kullanıcı (K-9 kapalı) | MDM listesinde durum |
| V-3b | Stok / satın alma / BOM / sevkiyat rollerine kiracı yöneticisi `mdm.product-master.read`'i **elle** ekler (R-7) | kiracı yöneticisi (Beste) | rol ekranı |
| V-4 | CT kontrolü: stok rolündeki kullanıcıyla `GET /api/product-master/stockable-items?status=Active&q=<ad>` → 200 ve satır döner (G-1'in canlı yarısı) | CT | yanıt özeti |

Bundan sonra eski verinin işlenmesi (B-6, K-3) ve test verisinin yeniden kurulumu (runbook §3: lot → açılış hareketi → karantina → FEFO →
geri çağırma; MVP-5 yerleştirme / dalga / sayım / çıkış; MVP-6 sevkiyat / iade) gelir. Bunlar DL-4 runbook'unda yazılır.

## 3. Dilimler, izinli ve yasaklı dosyalar

| Dilim | Kapsam | Dosyalar |
|---|---|---|
| DL-1 servis uyumu | M-1: `baseUomId` isteğe bağlı okunur, yoksa 422 `UOM_CONVERSION_MISSING` (503 değil). İz istemcisi taban adresi normalleştirilir. MDM'nin gerçek yanıt biçimine karşı tüketici testi (`name` dahil) | `Infrastructure/Upstream/ProductMasterHttpClient.cs`, `Application/Common/Upstream/SkuUomInfo.cs`, `Api/Traceability/TraceabilityServiceCollectionExtensions.cs`, `Infrastructure/Upstream/UpstreamServicesOptions.cs` (yorum); testler `tests/Diten.InventoryService.Tests/Contract/MdmProductMasterAnswerTests.cs` (yeni), `Api/MasterDataValidationTests.cs`, `TestInfrastructure/StubProductMaster.cs` |
| DL-2 köprünün kaldırılması | `ProductMasterBridge.cs` ve testi silinir; `InventoryGatewayClient` köprü parametresi ve `Target` çağrısı, `InventoryProxy` `Resolve` satırı kalkar; dört betikten Prism 4010 bloğu ve iki ortam değişkeni kalkar; guard testi eklenir | `frontend/Diten.Web/Models/Inventory/{ProductMasterBridge,InventoryGatewayClient,InventoryProxy,MovementFormSources}.cs`; `frontend/Diten.Web.Tests/Inventory/ProductMasterGatewayOnlyTests.cs` (yeni), `ProductMasterBridgeTests.cs` (silinir); `run_watch.sh`, `run_all.sh`, `run-diten.sh`, `watch-diten.ps1` (XMC-001, §6) |
| DL-3 yeni tüketicilerin uyumu | PM-LIVE'dan sonra gelen çağrılar gerçek MDM yanıtına karşı ölçülür: `bulk-read`, `stockable-items` satır alanları (`baseUomId`, `lotControlled`, `canonicalCode`, `name`), `getSku.name`, `storageConditions`, sayım ve çıkış birimi okumaları. Uyumsuzluk Inventory tarafındaysa düzeltilir; MVP-6 dosyasındaysa bulgu olarak MVP-6 CT'ye gider | Ölçüm; değişiklik yalnız DL-1 dosyalarında |
| DL-4 runbook ve dev verisi | `docs/guides/operations/product-master-live-data-refresh-runbook.md` hatta yazılır (eski dal `6606cd475` metni taban; §2 ürün verisi yüklemesi, B-6 kararı, MVP-5 / MVP-6 yeniden kurulum listesi, G-1 durumu). Y-2 seçilirse yükleme betiği (yalnız MDM API, Gateway 5000; doğrudan Mongo yok, §2.3) + Excel sütun şablonu. **Canlı veri adımlarını ajan yapmaz** | runbook; (Y-2) `execution/domains/supply-chain-execution/work-packs/scripts/pm_live_02_product_load.py` + şablon; kanıt `docs/records/audits/2026-12/pm-live-02/` |
| DL-5 canlı doğrulama | Filoda 4010 olmadan tur: ürün araması, SKU / birim, hareket, lot, karantina, FEFO, geri çağırma, yerleştirme, sayım, çıkış, sevkiyat ve iade seçicileri | CT yürütür (V-0…V-4 ve B-6 sonrası) |

`Inventory:Upstream:ProductMasterBaseUrl` ayarı ve `appsettings.Mock.json` **kalır** (olağan upstream adresi; `Mock` yalnız runtime-probe ve
tarihli kanıt için).

**Yasak (dokunmadan dur, CT'ye yaz):** `services/Diten.MdmService/**`, `services/Diten.AuthService/**`, `services/Diten.Platform/**`,
`docs/analysis/contracts/**`, `gateway/**` ve `ocelot.json`, `.antigravity/**`, `_Layout.cshtml`, paket dosyaları, `execution/approvals/**`;
MVP-6 dosyaları (`SupplyChainShipmentsController.cs`, `SupplyChainReturnsController.cs`, `services/Diten.SupplyChainService/**`); Commercial
denetleyicileri. Canlı veritabanı okunmaz, yazılmaz; filodaki çalışan 4010'u CT kaldırır.

## 4. Kabul ölçütleri

- AC-1: Temel birimi olmayan SKU ile hareket → 422 `UOM_CONVERSION_MISSING`; hiçbir şey yazılmaz; 503 dönmez.
- AC-2: Taban adresi sonda `/` olmadan verildiğinde iz istemcisi `…/api/product-master/skus/{id}` adresini çağırır.
- AC-3: `MdmProductMasterAnswerTests`: gövdeler MDM'nin üretim biçimiyle aynı şekilde kurulur (bkz. O-5), v1.1 şemasına uyar ve Inventory'nin
  üretim kaydıyla kurulan istemcilerce okunur (ürün: kalem + Global Ürün; SKU: Gsku / Lsku / Item + iz istemcisi + `name`; birim: temel
  birimli ve temel birimsiz; 404 `UNKNOWN_SKU`).
- AC-4: `git grep -n -E "ProductMasterBridge|Inventory:ProductMasterBaseUrl|Inventory__ProductMasterBaseUrl" -- frontend services gateway '*.sh' '*.ps1'`
  yalnız guard testini döndürür (`docs/records/**` altındaki eski kanıt betikleri sayılmaz).
- AC-5: Dört betikte ve Inventory `appsettings.json` / `appsettings.Development.json` içinde 4010 geçmez; varsayılan adres Gateway'dir.
- AC-6: Eski köprü ayarı Development'ta dolu olsa bile Web'in ürün okuması Gateway'e gider (çağıranın Bearer'ı ve `X-Tenant-Id` ile).
- AC-7: Anahtarsız token ile ürün okuması: seçici "alınamadı" der; liste ekranları açılmaya devam eder ve ad çözülemeyen satırın gösterimi
  bugünkü davranışla aynı kalır.
- AC-8: DL-3 ölçüm tablosu: her Web ve servis çağrısı için beklenen alanlar, MDM işlemi, uyum sonucu; `bulk-read` ve `getSku.name` dahil.
- AC-9: Runbook hatta; §2 ürün verisi adımları, B-6 kararı ve canlı veri adımlarının sahibi ve sırası yazılı.
- AC-10 (canlı, CT): DL-5 turunun her adımı gerçek MDM kimliğiyle geçer; Gateway kaydında `product-master` çağrıları 5059'a gider, 4010 dinlemez.

## 5. Testler, ortam ve sabotaj

- Inventory: `MdmProductMasterAnswerTests` (4), `A_sku_without_a_base_unit_is_422_UOM_CONVERSION_MISSING`; mevcut
  `PrismConsumedContractSmokeTests` (v1.0) değişmeden yeşil.
- Web: `ProductMasterGatewayOnlyTests` (3): Gateway hedefi; kaynakta köprü yok; betiklerde ve ayarlarda 4010 yok.
- Süzgeçsiz Inventory takımı (kendi replica set'i; `INVENTORY_TEST_MONGO` boş; 27017 kullanılmaz; aynı anda tek Inventory koşusu),
  `frontend/Diten.Web.Tests`, `tests/architecture`, `Diten.ApiGateway.Tests`; iş başında ve sonunda; taban kırmızıları adlarıyla, aynı gün
  `origin/main`'de ölçülerek ayrılır. Derleme ve test ayrık worktree'de (LF: `git -c core.autocrlf=false worktree add --detach <yol> <taban>`);
  çıktı dosyaya, boru yok.

| # | Değişiklik (üretim kodunda tek değişiklik → kırmızı → bayt-eşit geri al → yeşil) | Kırmızı olması gereken |
|---|---|---|
| S1 | `baseUomId` yeniden `RequiredString` | temel birimsiz birim testi |
| S2 | İz istemcisinde `/` normalleştirmesi kaldırılır | AC-2 testi |
| S3 | `MovementMasterDataValidator` temel birim yokken 503 fırlatır | AC-1 testi |
| S4 | `InventoryGatewayClient` `/api/product-master/` çağrılarını `127.0.0.1:4010`'a yönlendirir | guard testi (2 teori satırı) |
| S5 | `run_watch.sh` Inventory'ye yeniden `Inventory__Upstream__ProductMasterBaseUrl=…4010` verir | kaynak guard'ı |
| S6 | `getSku` okumasında `name` alanı okunmaz | AC-3 SKU `name` satırı |

## 6. XMC-001

- **MVP-6 (bildirim, sor):** köprü kalkınca `SupplyChainShipmentsController` ve `SupplyChainReturnsController` ürün okumaları 4010 yerine
  MDM'ye gider. Bu dosyalar değiştirilmez; davranış değişimi paylaşılan `InventoryProxy.Gateway` üzerinden gelir. Gerçek MDM'de temel birimsiz
  kayıt seçicide görünmez (`:273`).
- **Başlatma betikleri (paylaşılan, sor):** dört dosya; code owners kuralı iş başında ölçülür. Betik değişikliği yalnız 4010 bloğunu ve iki ortam değişkenini siler;
  filoyu başlatma yöntemini değiştirmez.
- **MDM, Auth, Platform:** dokunulmaz. Ürün verisi yüklemesi MDM'nin **genel API'sini** kullanır (kod değişikliği değil); yol Ali yanıtı
  2026-12-07 ile MDM sahibince belirlendi (K-7 kapandı). Yerel ayar dosyaları (`appsettings.Development.local.json`) git-dışıdır, depoya girmez.
  Aktif Bitmiş Ürün gerekirse MDM işi olarak Ali'nin kuyruğuna gider (K-10).

## 7. Büyüklük

**Orta.** Kod küçük (2026-10-21 farkı 24 dosya, +692 / −353; yarısı test ve belge): DL-1 + DL-2 ~1-1,5 geliştirici günü + iki tam
Inventory koşusu ve Web takımı. DL-3 ölçümü ~0,5 gün. DL-4 runbook ~0,5 gün; Y-2 seçilirse yükleme betiği +1 gün. Ürün verisi
yüklemesi (V-0…V-4) Excel'in boyuna bağlı (Y-1'de ürün başına ~10-15 dk + onay). DL-5 canlı tur ~0,5 gün (CT).

## 8. Açık sorular

| # | Soru | Sahip | CT önerisi | Durum |
|---|---|---|---|---|
| K-1 | Kodlama yetkisi: MOD-0173 / MOD-0173-FU01 / MOD-0174 paketlerinin `approvals.tsv`'de satırı yok ve `pack_approval.py` kırmızı. WP-0175-Q5-03'teki gibi "karar kaydı + bu iş notu yeter" mi, yoksa onay satırı mı? | Beste (yetki); satır gerekirse Ali | Karar kaydı + bu iş notu (BBB-7 emsali, bilinçli istisna; araç kırmızı kalır, PR'da açıklanır). Kapsam paketin kendi FU-PM-01 maddesidir | açık |
| K-2 | Hangi dalda yazılır? | Beste | Tek çalışma dalı (MVP-1 hattı), ayrık worktree'de derleme / test (BBB-8 emsali) | açık |
| K-3 | **B-6 — eski dev verisi:** 4010 taklidi stok kayıtlarını sahte bir ürüne bağladı. Gerçek MDM'ye geçince bu eski satırların ürün adı çözülmez ve o eski lotlara yeni hareket yazılamaz. Ne yapalım? (A) **Tut:** satırlar kalır, ekranda ürün yerine "bilinmeyen ürün" görünür, kanıt satırları yerinde kalır. (B) **Sıfırla:** o kiracının stok test verisi temizlenir, gerçek ürünlerle yeniden kurulur | Beste | Önceki öneri: GMG kiracısı **A** (canlı tur kanıt satırları kalsın), tohum kiracısı **B**. MVP-5 (yerleştirme, dalga, sayım, çıkış) ve MVP-6 (sevkiyat, iade) verisi de bu kiracılarda olduğu için **yeniden onay** gerekir. Sayıları iş başında CT salt okunur ölçer | açık |
| K-4 | **C-3 — stok rolleri ürün okuma iznini nasıl alır?** | Ali + Beste | **Ali yanıtı 2026-12-07:** otomatik yalnız Admin ve Viewer; stok / satın alma / BOM / sevkiyat rollerine deneme ortamında kiracı yöneticisi elle ekler (§2.5 V-3b). Var olan kiracılarda manifest güncellemesi kendiliğinden eşitlenmez | **kapalı** |
| K-5 | **C-2 — Enforced kapsamlı ortamda Platform `AllowedPairs` 38. çifti** (`product-item-sku-master` + `mdm.product-master.read`) kim, ne zaman ekler? Kod hazır; ayar ortamda (depoda yok). Eksikse o ortamda ürün okuması başarısız olur | Ali (Platform) / dağıtım | Dev ortamı Enforced değilse bu iş için gerekmez; CT iş başında ölçer. Canlıya geçişte dağıtım listesine yazılsın | açık |
| K-6 | Ürün verisi yükleme yolu: ekranlardan elle (Y-1) mi, MDM API üzerinden tek seferlik betik (Y-2) mi? | Beste | ≤ 20 ürün → Y-1; daha çok → Y-2 (token'ı Beste verir, Excel depoya konmaz, doğrudan Mongo yok) | açık (Excel bekleniyor, K-8) |
| K-7 | Ali'ye bildirim: A-4 (d) "dev ürün verisi runbook'u — MDM kulesi" maddesini merkez üstlendi | Beste → Ali | **Ali yanıtı 2026-12-07:** yüklemeyi merkez MDM API'siyle yapar (§2); ayrı bildirim gerekmez | **kapalı** |
| K-8 | Excel'de kaç ürün (GP / GSKU / LSKU / Item satırı) var? Y-1 / Y-2 seçimini belirler | Beste | Excel gelince CT sayar (V-1) | açık |
| K-9 | Work Center'da onaylayan ikinci kullanıcı kim? (kaydı girenden farklı, `ProductIdentityApprover`) | Beste | **CCC-17 (`ct-owner-decisions-2026-12-07-01.md`):** CCC-17'deki ikinci kullanıcı onaylar. `setup-service-trust -ApproverUserId` bu hesabın kimliğiyle verilir | **kapalı** |
| K-10 | Aktif **Bitmiş Ürün** (`FG-`) gerekiyor mu? Bugün API ile Aktif yapılamaz (R-6) | Beste | Dört düzey (GP, GSKU, LSKU, Item) yeterliyse gerekmez; gerekiyorsa Ali'ye MDM işi olarak sıraya alınması istenir | açık |
| K-11 | Item onayı için `ApproverPositionId` (Kalite Müdürü pozisyonu) dev verisinde var mı, kimliği ne? Yoksa Item gönderimi 503 kalır (L-4) | Beste (+ Ali) | V-0'da CT salt okunur ölçer; pozisyon yoksa önce Platform'da açılır | açık |
| O-2 | `stockable-items` araması Global Ürün kodunu (`GP-…`) taramıyor (O-PMLIVE-1); Ali: BL-584 v1.2 ile | Ali | Düzelene kadar seçici ipucu metni "ad ya da SKU kodu" (7 dil) — MOD-0173-FU01 dilimi; bu WP'de yok | açık |
| O-3 | MDM 403'ü Inventory'de 503 görünüyor (O-PMLIVE-3); ayrı kod sözleşme sürümü ister | merkez CT | Bu WP'de yok; ayrı karar | açık |
| O-4 | Inventory MDM'ye `X-Tenant-Id` iletmiyor olabilir (O-PMLIVE-4, 2026-10-21 ölçümü) | CT | DL-3'te yeniden ölçülür | açık |
| O-5 | Test projesinin MDM Application derlemesine başvurusu (PM-LIVE'da `Diten.InventoryService.Tests.csproj` +3 satır) başka servise derleme bağıdır | CT | Başvuru yerine MDM'nin yayımladığı örnek gövdeler ya da sözleşme örnekleri; iş başında CT kararı | açık |

## 9. Ölçüm kaydı (2026-12-07)

- `git merge-base --is-ancestor fa6b5d517 ee02dfe11` → evet; `git rev-list --count fa6b5d517..ee02dfe11` → 226; ters yön → 0.
- `git grep "product-master.read" ee02dfe11 -- services/Diten.AuthService` → `DefaultRolePermissionTemplate.cs:167`,
  `ProductIdentityLifecycleEntitlementGrantProfile.cs:58`; MDM manifest `ProductItemSkuMasterManifestProvider.cs:50-52,121` (aynısı `origin/main`).
- `git diff --stat fa6b5d517 ee02dfe11 -- <Inventory upstream, iz, Web Inventory modelleri, dört betik>` → yalnız
  `ProductMasterHttpClient.cs` (+3 / −1) ve `SkuReference.cs` (+4 / −1).
- `approvals.tsv` (`origin/main`, `ee02dfe11`): MOD-0173 / MOD-0173-FU01 / MOD-0174 satırı yok.
- `pack_approval.py check …/MOD-0173-inventory-ledger-valuation.md --ref origin/main` → "onay dosyası güvenilmez — hiçbir onay geçmez", çıkış 1.
- `verify_module_id.py --check-id` MOD-0173, MOD-0173-FU01, MOD-0174 → OK, çıkış 0.
- MDM içe aktarma ucu: yok (§2.1 R-1).
- §2 ölçümü (hat `ee02dfe11`, `git grep` / dosya okuma; çalıştırma yok): `scripts/dev/setup-service-trust.ps1`, `DevTrustBootstrapCommand.cs:17-18,59-62,226-253`
  (Item bölümü yazılmaz), `ItemActivationWorkflowOptions.cs:5-15`, MDM `appsettings.Development.json:53-57`, Platform `appsettings.Development.json:276-277`,
  `product-identity-templates.json:138`, `service-trust-chain-runbook.md:92-104`, `ensure-workflow-templates.ps1:1-17`, `CodeReservationRepository.cs:610-616`,
  `FinishedGoodsController.cs:43,52,72` (submit yok), uç yolları `GlobalProductsController.cs:54,61,114`, `GskusController.cs:57,67,96`,
  `LskusController.cs:44,100`, `ItemsController.cs:59,65,71`, `StockBehaviourController.cs:26,44,59`; `load_global_products.py:1-14`.
  `git ls-tree origin/main`: `setup-service-trust.*`, `ensure-workflow-templates.*`, `load_global_products.py`, `ItemActivationWorkflowOptions.cs` main'de de var;
  `FinishedGoodsController` main'de de `submit`siz. **Ölçülmedi:** L-1, L-2 (modül hakkının veriliş yolu), L-9, GSKU taslak gövdesi, Item stok alanları,
  GP / LSKU / Item'da kendi kaydını onaylayamama, Kalite Müdürü pozisyonu (K-11).
