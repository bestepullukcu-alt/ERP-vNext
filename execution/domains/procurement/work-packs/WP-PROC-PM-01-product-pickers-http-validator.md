# WP-PROC-PM-01 — MVP-2 Procurement: ürün seçicileri (5 form, 7 dil) + Http ürün doğrulayıcı

> **TASLAK — başlama kapısı KAPALI.** Program: `docs/roadmap/plans/product-from-mdm-program-2026-11-30.md`. Kod, commit ya da dağıtım izni değildir.

> **Karar notu — Revizyon 5 (2026-12-01).** Sahip kararı Y-1 (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-03.md`) MOD-0142 Revizyon 5 olarak pakete yazıldı (onaysız): GRN formundaki **sipariş satırı seçicisi** bu işi beklemez — MOD-0142 DL-6'da, `poLineId` zorunluluğuyla aynı PR'da gelir; liste siparişin kendi satırlarıdır (MDM'ye çağrı yok). Siparişli GRN satırında ürün / SKU / birim sipariş satırından salt okunur dolar (MOD-0142 §8 (f), CT önerisi) — K-b4'ün GRN için önerisiyle aynı. Bu işin GRN formundaki ürün seçicisi yalnız **siparişsiz** GRN satırı için geçerli kalır; çakışmada paket kazanır.
> **Karar notu — Revizyon 6 (2026-12-01).** Sahip kararı **Q-4** (`docs/records/decisions/2026-12/ct-owner-decisions-2026-12-01-05.md`) MOD-0142 Revizyon 6'ya yazıldı (onaysız): (a) GRN formundaki sipariş satırı seçicisinin izni yalnız `procurement.grn.create`'tir; (b) sipariş kodu GRN formunda şimdilik **elle** yazılır ve **sipariş başlık seçicisi** (sipariş kodunu listeden seçme) **bu işe kalır**. Bu belgenin bugünkü dilim tablosu sipariş başlık seçicisini saymaz; kapsamı ve dilimi bu işin bir sonraki revizyonunda CT tarafından yazılır (kaynağı, izni ve hangi formlarda — GRN, fatura — kullanılacağı orada belirlenir). Çakışmada paket kazanır; bu belgede çelişen satır bulunmadı.

## 1. Künye

| Alan | Değer |
|---|---|
| Paketler | `execution/domains/procurement/module-packs/` MOD-0141 Requisition & Purchase Orders, MOD-0142 Receiving (GRN), MOD-0143 Invoice Capture & 3-Way Match, MOD-0145 Sourcing (RFQ/RFP) — dördü `ready-for-dev`. MOD-0142-FU01 `draft` (GRN → INVENTORY kaydı) |
| Kimlik | `verify_module_id.py . --check-id` MOD-0141, MOD-0142, MOD-0143, MOD-0145 → `OK`, çıkış 0 (2026-11-30). Yeni kimlik açılmadı |
| CT doğrulayıcı | MVP-2 CT — sahiplik program B-4 ile netleşir (pack kaydı: "merkez (Beste) — MVP-2 sahibi", MOD-0142-FU01 `:13`; MOD-0140 kayıtlarında Cihan) |
| Durum | **draft** |

## 2. Kapsam yargısı (paketler ölçülerek)

| Konu | Paketlerde ne yazıyor | Yargı |
|---|---|---|
| Servis ürün doğrulaması | Fail-closed tüketim paketlerin kendi kuralı: MOD-0141 `:20,103,129,139` (404 `UNKNOWN_REFERENCE`), MOD-0142 `:50,87,114,123` (422 `UNKNOWN_ITEM`), MOD-0143 `:50,82,115`, MOD-0145 `:48,78,106,138`. Kod bunu karşılamıyor: `Diten.ProcurementService.Persistence/DependencyInjection.cs:70-72` her kimliği kabul eden uygulamayı kaydeder. MOD-0142-FU01 gerçek doğrulayıcıyı "ayrı iş" sayar (`:161,1141`) | **Kapsamda** (paketin yazılı kuralı, uygulanmamış). FU gerekmez |
| Ürün seçicisi | Hiçbir pakette yazılı değil; formlar kimliği metin olarak alır (gereksinim belgesi X-03: "0141 / 0145 forms … take raw item uuids"). Form alanı sayısı değişmez; yeni kayıt türü, yeni izin, yeni uç (servis) yok | **Paket revizyonu + yeni dilim + yeni onay** (`module-pack-standard.md` §16: sınırın altındaki ekleme aynı pakette yeni dilim ve yeni onaydır). FU gerekmez. Plan satırı yok (plan depoda değil); sınır CT'ce yeniden değerlendirilir |
| Repo Scope boşluğu | Paketler `Views/Procurement/**`, `wwwroot/assets/js/Procurement/**`, `Resources/Views/Procurement/**` ve servis `Application` / `Domain` / `Persistence` / `Api/Controllers` yollarını sayar (MOD-0141 `:84-92`). **Saymadıkları:** Web denetleyicileri (`frontend/Diten.Web/Controllers/{Requisitions,PurchaseOrders,Grn,InvoiceMatch,Sourcing}Controller.cs`), `Diten.ProcurementService.Infrastructure/**`, `Application/Common/**` | Revizyonda Repo Scope'a eklenir |
| GRN'de `Item` seviyesi | GRN-EVENT `SkuLevel` `[Gsku, Lsku, FinishedGood]` (`grn-event.openapi.yaml:60`); `GrnSkuLevel` aynı. MOD-0142-FU01 `:1254` S-7: "hammadde/ambalaj (`Item`) GRN ile alınamıyor … FU02 mi, şimdi mi?"; §20 "FU02 adayı" | **FU gerekir: MOD-0142-FU02 (aday).** Sözleşmeye eklemeli enum değeri ve tüketici (MOD-0143) etkisi ayrı paket ister |

**MOD-0142-FU02 ön kontrolü (uydurulmadı; aday kimlik MOD-0142-FU01 §20'de adıyla geçiyor):**
`python3 .antigravity/scripts/verify_module_id.py . --check-id MOD-0142-FU02 --name "GRN Item-Level Receiving" --parent MOD-0142` → `OK  MOD-0142-FU02: proven against Blueprint/registry.`, çıkış 0 (2026-11-30, HEAD `4a93f5da6`). `git log --all -S 'MOD-0142-FU02'`: 0 commit; registry'de satır yok. `--discover "GRN Item Level Receiving Material"`: çıkış 3 (inceleme gerekli), bulgular MOD-0142 (ebeveyn) ve MOD-0290-FU04 (üretici), mükerrer yok. **Ad çalışma adıdır;** MOD-0142-FU01 §20 FU02 adayına başka konular da yazıyor (varsayılan mal kabul konumu, lot tarih alanları S-6). FU02'nin adı ve kapsamı MVP-2 paket sahibinin kararıdır; bu WP paketi açmaz.

## 3. Başlama kapısı

| Dilim | Kapı |
|---|---|
| DL-0 (kodsuz) | Şimdi başlayabilir: paket revizyonları ve kararlar |
| DL-1, DL-2 (seçiciler) | **G-1** (kullanıcı anahtarı olmadan seçici 403 alır) + satın alma rollerine `mdm.product-master.read` (program A-3) + `WP-MVP1-PM-LIVE-02` bitti (aksi halde Procurement gerçek, Inventory taklit kimlik görür ve GRN kaydı `UNKNOWN_ITEM` alır) + paket revizyonlarının onayı + karar B-1 |
| DL-3 (Http doğrulayıcı, yalnız `exists`) | **G-3** ya da Ali'nin kullanıcı token'ı iletimine onayı (A-2). MOD-0142-FU01 S-1 kararı INVENTORY ve TRACE çağrıları için kullanıcı token'ıdır; MDM çağrısı için ayrı cevap gerekir |
| DL-4 (aktiflik, `skuId` / seviye) | **G-2** (`lifecycleStatus`, seviyesiz `skuId`, `Item` v1.1 alanlarıdır) |

## 4. Bağlam (ölçülen, `origin/main` `e51672524`)

- Seam: `Application/Common/IProductReferenceValidator.cs:15` `GetUnknownItemIdsAsync(IReadOnlyList<string> itemIds, …)` — yalnız `itemId`; `:22-26` her kimliği bilinen sayar. Kayıt `Persistence/DependencyInjection.cs:72` (singleton). Hat dalında bu dosya `origin/main` sürümünden farklıdır; iş başında yeniden ölçülür.
- Çağıranlar (6): `CreateRequisitionHandler.cs:21-25`, `CreatePurchaseOrderHandler.cs:25-31`, `RecordGrnHandler.cs:29-35,78-83` (422 `UNKNOWN_ITEM`), `CaptureInvoiceHandler.cs:26-32`, `CreateRfxEventHandler.cs:20-25`, `SubmitBidHandler.cs:20-25`. Requisition / PurchaseOrder / Grn / InvoiceMatch / Sourcing altında `Update*` adlı işleyici yok (dosya adı ölçümü); Edit görünümleri var.
- `Diten.ProcurementService.Infrastructure/` bugün yalnız yetki, ara katman ve kullanıcı bağlamı taşır; HTTP istemcisi yok. `IInventoryPostingClient` de `Mock` (`Persistence/DependencyInjection.cs:78`; gerçek istemci MOD-0142-FU01 işi).
- Formlar (serbest metin `input`): Requisitions `_Form.cshtml:70` ItemId, `:73` SkuId, `:79` UomId; PurchaseOrders `:70,73,79`; Grn `:105` ItemId, `:108` SkuId, `:111-116` SkuLevel açılır listesi, `:128` UomId; InvoiceMatch `:112` ItemId; Sourcing `:103` ItemId, `:109` UomId. Betikler `wwwroot/assets/js/Procurement/{modül}/form.js`; metinler `Resources/Views/Procurement/{modül}/{Modül}Index.{en,tr,fr,es,zh,ar,ru}.resx`.
- Sözleşmeler: `requisition-po.openapi.yaml` 1.1.0 (`:180-185` `itemId` zorunlu, `skuId` isteğe bağlı, seviye yok; `:246` `UNKNOWN_REFERENCE`); `grn-event.openapi.yaml` 1.0.0 (`:60-68`); `invoice-match.openapi.yaml` 1.1.1 (`:177-180`); `sourcing.openapi.yaml` 1.1.0 (`:154-158,181-183`).
- Web denetleyicileri Gateway'i doğrudan çağırır (`RequisitionsController.cs:46,77,164`); Inventory'nin `InventoryGatewayClient` sınıfını kullanmaz.
- Emsal: Manufacturing `Diten.ManufacturingService.Infrastructure/DependencyInjection.cs:30-49` (`ProductMaster:Mode` Permissive / Http, `BaseUrl` zorunlu, bilinmeyen mod başlangıç hatası) ve `WP-INT3-01-DL1` davranış sözleşmesi (200'lük parça, 4xx / 5xx ayrımı).

## 5. Dilimler

| Dilim | Kapsam | Dosyalar |
|---|---|---|
| DL-0 | Paket revizyonları (dilim tablosu, Repo Scope, AC, test, sabotaj); kararlar K-b1…K-b5; seçici için ekran taslağı (B-1 sonucuna göre) | 4 paket; karar kaydı |
| DL-1 seçici altyapısı | Her formun denetleyicisinde aynı-origin `lookups/products?q=` ucu → Gateway `GET /api/product-master/stockable-items?status=Active&page=1&pageSize=20&q=`; yanıt `{ items: [{ itemId, skuId, skuLevel, name, code, baseUomId }] }`. Ortak satır seçici betiği. İzin: formun kendi `create` izni; yoksa 403. Kaynak okunamazsa "alınamadı" (7 dil), sabit liste yok | 5 Web denetleyicisi; ortak okuyucu (K-b1); ortak JS |
| DL-2 formlar | 5 formda kimlik kutuları yerine seçici: seçilen satırdan `ItemId`, `SkuId` (ve GRN'de `SkuLevel`) gizli alanlara dolar; görünen alan ad + kod. Edit ve Details'te adlar `POST /api/product-master/skus/bulk-read` ile çözülür. Birim alanı K-b3'e göre. GRN ve fatura satırında ürün PO satırından gelir (K-b4) | 5 `_Form.cshtml`, 5 `form.js`, 5 `details.js`, 35 resx (7 dil × 5), ilgili ViewModel'ler |
| DL-3 Http doğrulayıcı | `HttpProductReferenceValidator` (`Infrastructure/ProductMaster/`), `ProductMaster:Mode` Permissive / Http, kimlik seam'i, 200'lük parçalama, yanıt denetimi (gönderilen her kimlik sonuçta tam bir kez), hata eşlemesi (aşağıda). `appsettings.json` varsayılanı `Permissive` kalır; açma ayrı karar | `Application/Common/IProductReferenceValidator.cs`, `Infrastructure/**`, `Persistence/DependencyInjection.cs:70-72`, `Api/appsettings*.json`, testler |
| DL-4 aktiflik ve SKU | `validate` isteğine `skuId` (+ varsa `skuLevel`) eklenir; `lifecycleStatus` Active değilse ret; SKU başka ürüne aitse ret. Arayüz imzası genişler → 6 çağıran ve test çiftleri güncellenir | aynı + 6 işleyici |

### Davranış sözleşmesi (DL-3; WP-INT3-01-DL1 ile aynı kurallar)

| MDM cevabı | Procurement yanıtı |
|---|---|
| 200, hepsi `exists: true` | işlem sürer |
| 200, biri `exists: false` | modülün bugünkü kodu: Requisition / PO / Invoice / RFx / Bid 404 `UNKNOWN_REFERENCE`; GRN 422 `UNKNOWN_ITEM`; hiçbir şey yazılmaz |
| 200 ama gövde bozuk, sonuç eksik ya da fazla | "doğrulanamadı" — 503; **kod adı her sözleşmede ölçülür** (K-b5); 404 / 422'ye dönmez |
| 401 / 403, 5xx, bağlantı hatası, zaman aşımı | 503 (aynı kod) |
| 400, 404, 409, 413 ve öteki 4xx | 500 + ayrı hata günlüğü (istemci ya da sözleşme kusuru; kullanıcı hatası değil) |
| Çağıranın iptali | iptal yayılır, 503'e çevrilmez |

### Kararlar (DL-0'da kapanır)

- **K-b1 ortak okuyucu:** (a) `frontend/Diten.Web/Models/Inventory/ProductPickerSource` yeniden kullanılır — MOD-0173-FU01'in paylaşılan sınıfı, şirket başlığı zorunluluğu taşır (XMC-001: sorulur); (b) Procurement kendi küçük okuyucusunu yazar (denetleyiciler Gateway'i zaten doğrudan çağırıyor). Öneri: **(b)**; MVP-6 da kendi ucunu yazdı (`SupplyChainShipmentsController.cs:254-275`). İleride tek ortak bileşene toplama merkezi iştir.
- **K-b2 seviye (program B-1):** öneri (c) — seçici stoklanabilir satır seçtirir, `itemId` + `skuId` birlikte dolar, sözleşme değişmez.
- **K-b3 birim (program B-8):** öneri — SKU seçiliyse o SKU'nun birimleri (`GET /api/product-master/skus/{skuId}/uom`), değilse MOD-0048 birim listesi. RFx satırında SKU yoktur; kalemde `getSkuUom(skuId = itemId)` cevap verir, Global Üründe birim yoktur (program K-3).
- **K-b4 PO'dan gelen ürün:** GRN ve fatura satırında `poLineId` seçilince ürün PO satırından salt okunur gelsin mi? Öneri: evet (yeniden seçtirmek tutarsızlık üretir). GRN'de PO satırı yalnız `itemId` taşıyorsa SKU, o ürünün stoklanabilir satırlarından seçilir (program K-8 sınırı: en çok 5 × 100 satır taranır).
- **K-b5 erişilemezlik kodu:** dört sözleşmede 503 için tanımlı kod var mı ölçülür; yoksa eklemeli sürüm sahibin kararıdır.

## 6. Kabul kriterleri

- AC-1: 5 formun hiçbirinde ürün, SKU ya da kalem kimliği için serbest metin girişi yok; kimlik alanları gizli ve yalnız seçiciyle dolar.
- AC-2: Seçici yalnız `status=Active` satırları sunar; arama ad ve kodla çalışır; en çok 20 satır; kaynak 403 / 5xx ise "alınamadı" metni (7 dil) ve boş liste — sabit ya da yedek liste yok.
- AC-3: Tarayıcı servis portu çağırmaz; istekler aynı-origin denetleyici → Gateway (5000) yoluyla gider.
- AC-4: Formun `create` iznini taşımayan kullanıcı seçici ucundan 403 alır; sayfa iskeleti çizilmez (UAS-001).
- AC-5: Edit ve Details'te satırlar kimlik yerine ad + kod gösterir; adı çözülemeyen satır yerelleştirilmiş "ad alınamadı" metnini gösterir, kimlik gösterilmez (MOD-0183 SB-10 ile aynı kural; öneri).
- AC-6: Yeni ve değişen her metin 7 dilde (en, tr, fr, es, zh, ar, ru); resx anahtar paritesi testi yeşil.
- AC-7 (DL-3): `Mode=Http` iken bilinmeyen ürün → modülün yazılı kodu (404 `UNKNOWN_REFERENCE` ya da 422 `UNKNOWN_ITEM`), kayıt oluşmaz; MDM erişilemez → 503, kayıt oluşmaz; MDM 400 → 500, kayıt oluşmaz.
- AC-8 (DL-3): `Mode` yok ya da `Permissive` → bugünkü davranış bayt düzeyinde aynı (mevcut testler değişmeden yeşil); `Http` + `BaseUrl` yok → başlangıç hatası; bilinmeyen mod → başlangıç hatası.
- AC-9 (DL-3): 201 kimlik → 2 istek, her biri en çok 200; birleşim girdi kümesine eşit.
- AC-10 (DL-4): Active olmayan ürün ya da SKU reddedilir; SKU ürüne ait değilse reddedilir; kiracılar arası kimlik 404 (ifşa yok).
- AC-11: Liste ekranı dosyalarına (`Index.cshtml`, `_DataTable.cshtml`, `_Filter.cshtml`, `index.js`) dokunulursa BL-440 dokunma protokolü uygulanır; bu WP'nin hedefi form dosyalarıdır.

## 7. Testler ve sabotajlar

- Servis birim: sahte `HttpMessageHandler` ile parça sayısı, hata eşlemesi, yanıt denetimi, iptal, başlıklar. API: `ProcurementApiFactory` üzerinde gerçek istemciyi koruyan alt fabrika; her testte sahte işleyicinin çağrı sayısı > 0 denetlenir. Mevcut `Sourcing/FakeProductReferenceValidator.cs` yolu korunur.
- Web: denetleyici testleri (izin, 400 uzun arama, 503 eşlemesi, alan eşlemesi), form betiği testleri (seçim gizli alanları doldurur; ürün değişince SKU ve birim temizlenir; eski yanıt değişmiş alanı doldurmaz), resx paritesi.
- Koşu: filtresiz Procurement takımı, `frontend/Diten.Web.Tests`, `tests/architecture`; aynı gün `origin/main` tabanıyla karşılaştırma; yeni worktree'de CRLF kaynaklı sahte kırmızılara karşı `core.autocrlf=false`.

| # | Sabotaj (tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | Formda gizli kimlik alanı yeniden görünür metin kutusu yapılır | AC-1 testi |
| S2 | Seçici ucundan `status=Active` kaldırılır | AC-2 testi |
| S3 | Seçici ucundan izin denetimi kaldırılır | AC-4 testi |
| S4 | Kaynak hatasında sabit liste döndürülür | AC-2 testi |
| S5 | `Http` dalında `Permissive` kaydedilir | AC-7, DI testi |
| S6 | 4xx "erişilemez"e eşlenir | AC-7 (500 bekleyen test) |
| S7 | Yanıt denetimi kaldırılır (sonuçta olmayan kimlik = bilinmeyen) | bozuk yanıt testi |
| S8 | Parça boyu 200 → 201 | AC-9 |
| S9 | Bir dilin resx anahtarı silinir | AC-6 |

## 8. XMC-001 ve yapılmayacaklar

- `services/Diten.MdmService/**`, `services/Diten.InventoryService/**`, `frontend/Diten.Web/Models/Inventory/**`, `ocelot.json`, sözleşme dosyaları, `.antigravity/**` değişmez. `/api/product-master/{everything}` rotası var (`ocelot.json:465-473`).
- `Application/Common/IProductReferenceValidator.cs` dört modülün ortak seam'idir: imza değişikliği (DL-4) tek dilimde, dört modülün testleriyle birlikte yapılır.
- GRN-EVENT'e `Item` eklemek bu WP'de yok (MOD-0142-FU02 adayı). O gelene kadar seçici GRN'de `Item` satırını sunmaz ya da seçilince açık bir metinle reddeder (K-b2 ile birlikte kararlaştırılır).
- Push, PR, `main`'e commit yok; stage yalnız açık yolla.

## 9. Büyüklük

**Büyük.** Ölçülen yüzey: 5 form + 5 form betiği + 5 ayrıntı betiği + 5 Web denetleyicisi + 35 resx dosyası; servis tarafında 1 seam, 6 çağıran, yeni altyapı sınıfları ve testleri; 4 paket revizyonu. Önerilen bölme: DL-1 + DL-2 bir iş (önce Requisitions ve PurchaseOrders, sonra kalan üç form), DL-3 bir iş, DL-4 bir iş. Süre tahmini verilmedi.

## 10. Açık noktalar

- O-1: Program B-1, B-3, B-4, B-8, B-9 ve A-2, A-3.
- O-2: Edit ekranları var, `Update*` işleyicisi yok: seçicinin Edit'te ne yaptığı MVP-2 kulesiyle netleşir (ölçüm dosya adına dayanır; işleyiciler okunmadı).
- O-3: Bid satırı (`SubmitBidHandler`) ürünü RFx satırlarından mı seçer, MDM'den mi — form ölçülmedi.
- O-4: MOD-0144 Contracts ve MOD-0140 Suppliers formlarında ürün alanı `grep` ile bulunmadı; kapsam dışı sayıldı.
