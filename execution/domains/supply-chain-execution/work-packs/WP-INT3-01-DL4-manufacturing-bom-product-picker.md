# WP-INT3-01-DL4 — MOD-0193: BOM formunda ürün seçicisi (ana ürün, bileşen, alternatif)

> **TASLAK — başlama kapısı KAPALI.** Program: `docs/roadmap/plans/product-from-mdm-program-2026-11-30.md`. WP-INT3-01'e ek dilimdir; DL-1 (Http doğrulama), DL-2 (aktiflik) ve DL-3 (servis token'ı) `WP-INT3-01-DL1-manufacturing-product-validation-http.md` içinde tanımlıdır ve **beklemededir** (Ali 2026-11-25). Dilim numarası (DL-4) çalışma adıdır; CT değiştirebilir.

## Künye

| Alan | Değer |
|---|---|
| Paket | `execution/domains/supply-chain-execution/module-packs/MOD-0193-bom-routings.md`, `status: done` |
| Kimlik | Yeni MOD / FU yok. `verify_module_id.py . --check-id MOD-0193 --name "BOM & Routings"` → `OK`, çıkış 0 (2026-11-30) |
| Paketin kapsadığı yer | `:264`: "item seçimi MOD-0290 kimliği (uuid) ile — MDM picker FU (F-0193-02)"; `:288`: "F-0193-02 item seçici: MOD-0290 ürün arama (MDM lookup) — bugün uuid girişi". Repo Scope `:98-103`: `frontend/Diten.Web/Controllers/ManufacturingBomsController.cs`, `Models/Manufacturing/Boms/**`, `Views/Manufacturing/Boms/**`, `wwwroot/assets/js/Manufacturing/Boms/**`, `Resources/Views/Manufacturing/Boms/**`, `frontend/Diten.Web.Tests/**` (yalnız BOM testleri) |
| Kapsam yargısı | **Kapsamda** (paketin kendi takip maddesi; dosyalar Repo Scope içinde). FU gerekmez — emsal WP-INT3-01-DL1 (F-0193-07, "Yeni MOD/FU yok"). Paket `done` olduğu için yeni dilim ve yeni onay ister (`module-pack-standard.md` §16); kapanışta paketin uygulama kaydı bölümüne satır düşülür ve F-0193-02 güncellenir |
| CT doğrulayıcı | MVP-3 CT (sahip Beste) |
| Durum | **draft** |

## Başlama kapısı

1. **G-1 kapandı** ve BOM rollerine `mdm.product-master.read` verilmesi kararı alındı (program A-3). Not: Ali'nin 2026-11-24 kaydı "BOM kullanıcılarına `mdm.product-master.read` gerekmez" der; o cümle servis doğrulama çağrısı içindir. Seçici Web'den kullanıcının token'ıyla okur, yani anahtar gerekir — Ali'ye sorulmadan başlanmaz.
2. `WP-MVP1-PM-LIVE-02` bitti (filoda taklit 4010 yok; aksi halde BOM gerçek, stok taklit kimlik görür).
3. MOD-0193 için yeni dilim onayı (CT-APR-01) ve K-c1…K-c3 kararları.
4. **G-3 bu dilimin teknik kapısı değildir** (G-3 servis doğrulamasının kapısıdır). CT seçiciyi doğrulamayla birlikte teslim etmek isterse G-3 de beklenir (program B-5).
5. G-2: `stockable-items` v1.1 taslak işlemidir; "yalnız gösterim ve seçim için taslak okuma" kabulü (MVP-6 emsali OD-183-2) bu modül için de kayda geçmelidir.

## Bağlam (ölçülen, `origin/main` `e51672524`)

- Form `frontend/Diten.Web/Views/Manufacturing/Boms/_Form.cshtml`: ana ürün `:147` (`asp-for="ItemId"`, UUID deseni; Edit'te `:143` salt okunur), bileşen `:67` (`Components[i].ComponentItemId`, UUID deseni), birim `:69` (`Components[i].UomId`, serbest metin, en çok 32), alternatifler `:70` (`Components[i].Alternates`, metin).
- Betik `wwwroot/assets/js/Manufacturing/Boms/form.js`: tek uzak okuma tüzel kişi listesi (`:72`).
- Denetleyici `ManufacturingBomsController.cs`: izinler `:25-29`; aynı-origin okuma ucu örneği `api/legal-entities` (`:176`); Gateway çağrısı `:235`.
- Metinler `Resources/Views/Manufacturing/Boms/BomsIndex.{en,tr,fr,es,zh,ar,ru}.resx`; test `frontend/Diten.Web.Tests/Lists/BomsL10nTests.cs`.
- Sözleşme `bom.openapi.yaml` 1.2.0 FROZEN: `itemId`, `componentItemId`, `alternates[]` UUID; seviye alanı yok. **Bu WP sözleşmeyi değiştirmez.**
- Servis: `ProductMaster:Mode=Permissive` (`Diten.ManufacturingService.Api/appsettings.json:27-28`); doğrulama DL-1'e kadar her kimliği kabul eder.
- BOM kimlik düzeyi **ürün / kalem**dir (`itemId`); gereksinim belgesi B-01: ana ürün ve bileşen Global Ürün ya da kalem. `stockable-items` ise SKU satırı döner (her satırda `itemId`, `skuId`, `skuLevel`). Inventory'nin ürün seçicisi satırları `itemId`'ye göre toplar ve Global Ürünün kendi adını `GET /api/product-master/products/{itemId}` ile okur (`ProductPickerSource.cs:55-70`).
- Sınırlar: Global Ürün kendi koduyla (`GP-…`) aranamaz (O-PMLIVE-1, 2026-10-21 ölçümü); Global Ürün araması `GET /products?q=` v1.2'dedir.

## Kapsam

| # | İş | Dosyalar |
|---|---|---|
| 1 | Aynı-origin okuma ucu `GET Manufacturing/Boms/api/products?q=` → Gateway `GET /api/product-master/stockable-items?status=Active&page=1&pageSize=…&q=`; satırlar `itemId`'ye göre toplanır; seçenek = `{ itemId, name, code, kind }`. İzin: `manufacturing.bom.create` ya da `manufacturing.bom.update`; yoksa 403. Arama 200 karakteri aşarsa 400 | `ManufacturingBomsController.cs`, `Models/Manufacturing/Boms/**` |
| 2 | Ana ürün alanı seçici olur (Create); Edit'te salt okunur ad + kod | `_Form.cshtml:140-149`, `form.js` |
| 3 | Bileşen satırı: `ComponentItemId` seçici; kimlik gizli alanda, görünen ad + kod; kendine referans (ana ürün = bileşen) istemcide de engellenir (servis kuralı `SELF_REFERENCE` aynen kalır) | `_Form.cshtml:55-70`, `form.js` |
| 4 | Alternatifler: virgüllü UUID metni yerine çoklu seçici (en çok 10; sözleşme sınırı) | `_Form.cshtml:70`, `form.js`, ViewModel eşlemesi |
| 5 | Edit ve Details'te kimlik yerine ad + kod: ürün / kalem adı okuma anında çözülür (K-c3) | `Details.cshtml`, `details.js`, denetleyici |
| 6 | 7 dil: seçici yer tutucusu, "sonuç yok", "alınamadı", "ad alınamadı"; `ItemIdHint` metni güncellenir | 7 resx, `_IndexL10n.cshtml` gerekiyorsa |

Birim alanı (`UomId`) bu dilimde **değişmez**: F-0193-03 ayrı takip maddesidir (ASSUMPTION-BOM-03).

### Kararlar (başlamadan kapanır)

- **K-c1 ortak okuyucu:** (a) `Models/Inventory/ProductPickerSource` yeniden kullanılır (MOD-0173-FU01'in paylaşılan sınıfı; XMC-001: sorulur; şirket başlığı zorunluluğu taşır); (b) denetleyici kendi okumasını yapar (MVP-6 emsali). Öneri: **(b)**.
- **K-c2 seçenek düzeyi:** BOM satırı ürün / kalem düzeyindedir. Öneri: seçenek `itemId` düzeyinde gösterilir (Global Ürün bir satır, kalem bir satır); SKU seçtirilmez. Açık soru (program K-8): patlatma sonucu ürün düzeyinde, stok SKU düzeyindedir — MRP eşlemesi X-05'i (v1.2) bekler; bu WP onu çözmez.
- **K-c3 ad çözümü:** `bulk-read` yalnız SKU kimliği kabul eder, Global Ürün kimliğine `notFound` verir (`product-master-bundle.openapi.yaml:472`). Seçenekler: (a) kalem için `bulk-read` (kalemde `skuId == itemId`), Global Ürün için satır başına `GET /products/{itemId}`; (b) hepsi için `GET /products/{itemId}`. Üst sınır: 500 bileşen × (1 + 10 alternatif) → sayfa başına okuma sayısı sınırlanmalı (ör. yalnız görünen satırlar). Karar ölçümle verilir.

## Kabul kriterleri

- AC-1: Create ve Edit formunda ana ürün, bileşen ve alternatif için serbest metin UUID girişi yok; kimlikler gizli alanlarda ve yalnız seçiciyle dolar.
- AC-2: Seçici yalnız Active kayıtları sunar; ad ve kodla arar; kaynak 403 / 5xx ise "alınamadı" (7 dil), sabit ya da yedek liste yok.
- AC-3: `manufacturing.bom.create` / `.update` taşımayan kullanıcı okuma ucundan 403 alır.
- AC-4: Tarayıcı yalnız aynı-origin ucu çağırır; uç Gateway (5000) üzerinden okur.
- AC-5: Ana ürün bileşen ya da alternatif olarak seçilemez (istemci); servis yine 422 `SELF_REFERENCE` döner.
- AC-6: Kaydedilen gövde bugünkü sözleşmeyle bayt düzeyinde aynı alanları taşır (`itemId`, `components[].componentItemId`, `alternates[]`); `bom.openapi.yaml` değişmez.
- AC-7: Details ve Edit satırları ad + kod gösterir; çözülemeyen ad yerelleştirilmiş "ad alınamadı" metnidir.
- AC-8: Yeni metinler 7 dilde; `BomsL10nTests` ve resx anahtar paritesi yeşil.
- AC-9: `Permissive` modda seçicisiz bir istemcinin gönderdiği geçerli UUID yine kabul edilir (servis davranışı değişmedi) — bu açıklık DL-1'e kadar bilinen durumdur ve teslim raporuna yazılır.

## Testler ve sabotajlar

- Web denetleyici: izin (403), uzun arama (400), kaynak 403 / 503 eşlemesi, satırların `itemId`'ye göre toplanması, Gateway yolunun ve `status=Active` parametresinin denetimi.
- Betik: seçim gizli alanı doldurur; satır ekleme / silme sonrası dizinler doğru; ana ürün değişince çakışan bileşen işaretlenir; eski yanıt değişmiş alanı doldurmaz.
- L10n: 7 resx paritesi.
- Koşu: `frontend/Diten.Web.Tests` filtresiz; Manufacturing takımı (davranış değişmediğinin kanıtı); `tests/architecture`; aynı gün `origin/main` tabanı.

| # | Sabotaj (tek değişiklik) | Kırmızı olması gereken |
|---|---|---|
| S1 | Bileşen kimlik alanı yeniden görünür metin kutusu olur | AC-1 testi |
| S2 | Okuma ucundan `status=Active` kaldırılır | AC-2 testi |
| S3 | Okuma ucundan izin denetimi kaldırılır | AC-3 testi |
| S4 | Kaynak hatasında sabit liste döner | AC-2 testi |
| S5 | Ana ürün = bileşen istemci denetimi kaldırılır | AC-5 testi |
| S6 | Bir dilde "alınamadı" anahtarı silinir | AC-8 |

## Yapılmayacaklar

- `services/Diten.ManufacturingService/**` davranışı, `bom.openapi.yaml`, `product-master-bundle*.yaml`, `services/Diten.MdmService/**`, `ocelot.json`, `.antigravity/**` değişmez.
- `ProductMaster:Mode` değişmez; servis doğrulaması, aktiflik ve servis token'ı DL-1 / DL-2 / DL-3'tür.
- Birim seçicisi (F-0193-03) yok.
- Liste ekranı dosyalarına (`Index.cshtml`, `_DataTable.cshtml`, `_Filter.cshtml`, `index.js`) dokunulursa BL-440 dokunma protokolü uygulanır; hedef form ve ayrıntı dosyalarıdır.
- Push, PR, `main`'e commit yok; stage yalnız açık yolla.

## Büyüklük

**Küçük-orta.** 1 denetleyici, 1 form, 2 betik, 1 ayrıntı görünümü, 7 resx, Web testleri. En belirsiz kısım ad çözümü (K-c3) ve alternatiflerin çoklu seçicisidir. Süre tahmini verilmedi.

## Açık noktalar

- O-1: Program A-3 (BOM rollerine anahtar) ve B-5 (seçici önce, doğrulama sonra).
- O-2: Yarı mamul (ara ürün) MDM'de hangi kayıt türüdür — kalem mi, Global Ürün mü? Seçicinin sunduğu türleri belirler (Ali).
- O-3: `materialType` süzgeci (yalnız hammadde / ambalaj bileşen olabilir mi) — `stockable-items` `materialType` parametresi var (`ProductMasterController.cs:61`); kural paket sahibinin kararı.
