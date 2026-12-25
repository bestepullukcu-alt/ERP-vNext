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
data_mode_max_rows: 5000
screens:
  - module: WarehouseView
    data_mode: client
    data_mode_max_rows: 5000
entity_base: EntityBase
status: ready-for-dev
revision: "r4b (2026-12-07) — yalnız künye: status draft → ready-for-dev; approval_status alanı kaldırıldı; status_note güncellendi (S-49: onay satırı künyesi ready-for-dev olan sürüme yazılır; r4 eb65bba9 metni, inceleme UYGUN docs/records/reviews/MOD-0178/2026-12-02-eb65bba9.md, onay satırı execution/approvals/approvals.tsv:143 GMG-ERP — draft sürüme yazıldığı için kodu yetkilendirmez; MOD-0023-FU05 r6d emsali, approvals.tsv:153). Gövde r4 ile bayt-eşit; metin, kapsam, AC, dilim, sabotaj ve açık kararlar değişmedi. r4 (2026-12-02) — bağımsız inceleme 2026-12-02-047f8849 (r3 @ 047f8849, KOŞULLU, F-1…F-8) CT kararlarıyla işlendi; kapanış tablosu 'Revizyon 4' notunda; yeni kod atıfları HEAD 7c0dfb60f'te ölçüldü (§19.2 G-21…G-27). data_mode_max_rows = MaxBins geçici 5 000 (ölçülmedi — K-4). Önceki: r3 (2026-12-02) — bağımsız inceleme 2026-12-02-f643540f (r2 @ f643540f, KOŞULLU, F-1…F-7) CT kararlarıyla işlendi; kapanış tablosu 'Revizyon 3' notunda. r2 (2026-12-02) — bağımsız inceleme 2026-12-02-8cbf01ff (KOŞULLU, F-1…F-11) ve sahip kararları AA-17…AA-21 (ct-owner-decisions-2026-12-02-04.md) işlendi; kapanış tablosu 'Revizyon 2' notunda. r1 (2026-12-02) — ilk taslak. Kaynak: CT sahip kararları O-1…O-9 (Beste, 2026-12-02; docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-02.md), CT fizibilite yanıtı ve salt okunur tasarım notu (HEAD dcb3685a1). Kod atıfları bu CT zincirinin HEAD'inde (c77022209) yeniden ölçüldü (§19.2)."
risk: HIGH
risk_reason: "İlk onay; yeni izin anahtarı (warehouse.layout-view.read) ve onu taşıyan, kiracı + şirket verisi okuyan yeni uç (/api/warehouse/layout-view; stok miktarı, SKU ve lot sayısı yalnız inventory.stock.read ile döner — AA-17); donmuş WMS-BUNDLE'a eklemeli yeni sürüm (CT tek yazıcı adımı; MVP-6 bu sözleşmeyi tüketir); ürün kodu yolu (InventoryService + Web); yeni üçüncü taraf kütüphane (Three.js, wwwroot/assets/vendor/libs) ve standarttan adlı istisna (ESM, frontend-js-standard.md:25). CT-APR-01: yüksek riskli iş — high: evet onaylayıcı, paketi yazmamış biri."
status_note: "ready-for-dev r4b — yalnız künye değişti (status draft → ready-for-dev, approval_status kaldırıldı; S-49). İçerik r4 eb65bba9 ile aynı: inceleme UYGUN (2026-12-02-eb65bba9), onay satırı approvals.tsv:143 (yazan bestepullukcu-alt, onaylayan GMG-ERP, HIGH) draft sürüme yazıldı ve kodu yetkilendirmez. Kod izni yok — r4b kısa bağımsız kontrol (CT-APR-02) + yeni onay satırı (CT-APR-01, HIGH, yazan ≠ onaylayan, onaylayan Ali / GMG-ERP) bekler. DL-1 kararları K-1, K-3, K-7, K-9 CT önerisiyle kesinleşti (O-9, ct-owner-decisions-2026-12-02-02.md:16; inceleme 2026-12-02-eb65bba9 UYGUN, K-7 için F-3 DÜŞÜK notu); §19.5 tablosu gövdede r4 metniyle kalır. Açık kalanlar K-2, K-4, K-6, K-12, her biri kendi dilim kapısına bağlı. Yayın kapısı: MOD-0018-FU32 Auth anahtarı main'e girmeden DL-1 yayına çıkmaz (II-4). Registry satırı yok (CT ekler; FU-0178-FU02-REG). branch / target: TBD — CT hattı kararı."
owner: supply-chain-execution / merkez (Beste) — MVP-5
approver: TBD (CT-APR-01; yüksek risk)
branch: TBD
started: 2026-12-02
target: TBD
form_field_count: 0
mockup: "CT mockup (AA-20; K-10 kapandı): https://claude.ai/artifact/F1gTVUKywkwxhBVkGhkYda — iki çizim: ana ekran 3D / Tablo + stok izni var / yok; yetkisiz kullanıcı UAS-001. Bağlayıcı değil, görsel referanstır; çelişkide paket kazanır."
dependencies: [MOD-0178 (ebeveyn; warehouse.* ad alanı, manifest PUTAWAY-PICKING-PACKING, WMS-BUNDLE sahibi), MOD-0173-FU02 (LOCATION — Location koleksiyonu, yalnız okuma), MOD-0173 (inventory_balances — yalnız okuma; balance ucu göz panelinde), MOD-0174 (TRACE — /api/trace/lots, göz panelinde lot no), MOD-0290 (PRODUCT-MASTER — ürün / SKU adları, göz panelinde), WMS-BUNDLE-v1.3.0 (owned, FROZEN → sonraki eklemeli sürüm, CT adımı, DL-1), MOD-0018 / MOD-0018-FU31 (Auth — yeni anahtarın rollere dağılımı; XMC-001), Three.js (MIT; tek sürüm, yalnız gereken dosyalar, indirme öncesi sahip onayı — AA-19, DL-3), DEV-0000]
---

# MOD-0178-FU02 — Warehouse View 3D (Depo Görünümü 3D)

> **Taslak r4 (2026-12-02).** Bu paket sahip kararlarını (O-1…O-9, AA-17…AA-21) uygulanabilir bir sözleşmeye çevirir. "CT önerisi"
> diye işaretli her madde paket incelemesinde kesinleşir (O-9); kesinleşmeyenler §19.5'te bir dilim kapısına bağlı açık karardır.
> Ölçülmemiş hiçbir sayı ölçülmüş gibi yazılmadı: performans ve yanıt boyutu "ölçülmedi"dir, ölçüm planı §8.7'dedir.

### Revizyon 4 (2026-12-02) — karar notu

Girdi: bağımsız inceleme `docs/records/reviews/MOD-0178/2026-12-02-047f8849.md` (r3 @ `047f8849…`, **KOŞULLU**, F-1…F-8) ve bu
bulgular için CT kararları (2026-12-02; metinde "CT kararı, r4 F-n" diye işaretli). Yeni kod atıfları HEAD `7c0dfb60f`'te ölçüldü
(§19.2 G-21…G-27); önceki atıflar değişmedi. Var olan AC kimlikleri değişmedi; yeni **AC-42** (servis `Cache-Control`) ve **AC-43** (Web
proxy `Cache-Control`). Sabotaj kimlikleri yeniden numaralanmadı: S-FU02-1…42 aynı kalır, yenileri sona eklendi (**S-FU02-43…64**,
ardışık); tanımı değişen **S-FU02-32** (F-1: "N" tanımı).

| Bulgu | Konu | Kapanış | Pakette |
|---|---|---|---|
| F-1 | Panel balance ucunun `OnHand = 0` satırlarını da döndürmesi; "toplam N, ilk 200" sıfır satırları sayıyordu, sıfır satırı çok gözde gerçek satırlar kaybolabiliyordu | **Kapandı — CT kararı.** Panel için **"N" = `OnHand ≠ 0` satır sayısı**. Web proxy balance ucunu `OnHand ≠ 0` satırları 200'ü aşana (201. satır "daha fazlası var"ın kanıtıdır — "200'e ulaşana" kararının paket yazarı okuması, onayda teyit) ya da kaynak bitene dek sayfa sayfa okur; **üst sınır en çok 5 sayfa / 1 000 satır**; aşılırsa "ilk 200, daha fazlası var" ve Stok Defteri bağlantısı (`/StockLedger?locationId=…` — var olan derin bağlantı, G-22). `total` yalnız kaynağın bittiğini anlamak için okunur, "N" değildir (G-21). AC-37'ye sıfır satırlı göz fikstürü ve üç fikstür daha; sabotajlar **S-FU02-53…55**; **S-FU02-32** yeniden tanımlandı ("N" `total`'dan alınırsa kırmızı); AC-36'nın "tek balance çağrısı" cümlesi "en çok 5"e güncellendi | §8.4 madde 1–3 ve 6, §11 resx, §13, §17, §19.2 G-21, G-22, AC-36, AC-37, §24 |
| F-2 | Plan B (`WarehouseId = depo` + bellekte eşleme) plan A'ya eşdeğer değildi; doluluk kaçabilirdi | **Kapandı — CT kararı.** Doluluk tanımı sabit: **`LocationId ∈ ağaç`**. Plan B kaldırıldı; yalnız `LocationId` planı vardır; §8.7'den plan B karşılaştırması çıktı. Plan yetmezse çözüm eşiktir (K-4) ya da MOD-0173'e XMC indeks isteği (§4.2), plan B değil. AC-4 ve AC-40 fikstürüne `LocationId`'si ağaçtaki bir gözde olup `WarehouseId`'si boş ya da başka depo olan satır; sabotaj **S-FU02-56** | §8.2 adım 7, §8.7, AC-4, AC-13, AC-40, §24 |
| F-3 | "Ağaç" tanımı yoktu; durum süzgeçli okunursa Inactive göz stoku "ağaç dışı" sayılırdı | **Kapandı — CT kararı.** **Ağaç = depo düğümü + silinmemiş tüm alt ağacı, durumdan bağımsız** (LOCATION emsali `LocationRepository.cs:269-281`; `descendantsFilter` `:271` durum süzmez — G-23). Görünür göz kümesi (`Status ∈ S`) ağacı daraltmaz. Sonucu (paket yazarının çıkarımı, onayda teyit): görünür kümede olmayan gözdeki stok bu görünümde gösterilmez ve ağaç dışı sayılmaz — K-7 satırına yazıldı. AC-5'e Inactive / Archived gözde stok fikstürü; sabotaj **S-FU02-57** | §4.1 `hasStockOutsideTree`, §8.2 adım 6 ve 7, AC-5, §19.5 K-7, §24 |
| F-4 | `scopes[]` düğüm durumunu süzmüyordu; `scopes[].status` enum'u tanımsızdı; Archived bölge seçicide çıkıp 404 dönebilirdi | **Kapandı — CT kararı.** `scopes[]` **Archived düğümleri dışlar** (adım 2'nin kabul ettiği kümeyle aynı); `scopes[].status` ∈ `Active`, `Inactive`. AC-41'e satır; sabotaj **S-FU02-58** | §4.1, §8.2 adım 3, AC-41, §24 |
| F-5 | WMS-BUNDLE kural 2 (`wms-bundle.openapi.yaml:14-16`) pakette yoktu; "bilinmeyen parametre yok sayılır" bununla çelişiyordu | **Kapandı — CT kararı.** Sorguda `tenantId` / `legalEntityId` → 400 `INVALID_REQUEST`; başlık / token / üyelik uyuşmazlığı → 403 `CROSS_LE_FORBIDDEN`. **MOD-0178 ailesinin davranışı ölçüldü (G-24)** ve aynısı yapılır: `/api/warehouse` ortak kapsam ara katmanındadır (`InventoryScopeResolutionMiddleware.cs:57-61`), kural ara katmanda uygulanır (`:105-110`, `:115-120`, `:172-179`); yeni uç onu devralır, yeni kod yazılmaz, davranış yeni yol için testle kanıtlanır. "Bilinmeyen parametre yok sayılır" cümlesine istisna yazıldı. Sabotajlar **S-FU02-59, -60** | §8.2 giriş, §12, §13, §19.2 G-24, G-25, AC-8, §24 |
| F-6 | WMS-BUNDLE kural 7 ("bu sözleşme stok bakiyesi tutmaz") ile yeni yolun `OnHand` toplamı ve doluluğu arasındaki ilişki yazılı değildi | **Kapandı — CT kararı.** §15'e CT sözleşme adımı notu: kural 7 "bakiye tutmaz / stok değiştirmez" der; yeni yol bakiyenin **salt okunur izdüşümüdür**, bakiye sahibi INVENTORY'dir (MOD-0173); CT adımı bu açıklamayı yeni sürümün changelog'una yazar. AC-12'ye satır (belge maddesi, §24 gerekçesi) | §15, AC-12, §24 |
| F-7 | Sabotajsız koruyucu satırlar: AC-7 `zoneId` koşulları, AC-9 / AC-5 ağaç dışı stok üyelerinin yokluğu, AC-41 Inactive depo / bölge `status` ve Archived bölge, AC-20 izinsizde yalnız boolean metni, AC-11 `aisle` dize / sıfır dolgusu | **Kapandı — CT kararı.** Listedeki her koruyucu satıra adlı sabotaj, ardışık: **S-FU02-43, -44** (AC-7), **-45** (AC-9), **-46** (AC-5), **-47…-50** (AC-41; -50 ekran uyarısı, DL-2), **-51** (AC-20), **-52** (AC-11) | AC-5, AC-7, AC-9, AC-11, AC-20, AC-41, §17, §24 |
| F-8 | Aynı URL'nin yanıtı çağıranın iznine göre değişiyor (`stockDetail`, `occ`); önbellek yasağı yoktu (Gateway rotasında `CacheOptions` yok) | **Kapandı — CT kararı.** Servis ucu ve Web proxy JSON yanıtları **`Cache-Control: no-store`** taşır (emsal G-26); `no-store` her önbelleği kapattığı için `Vary` yazılmaz (paket yazarının gerekçesi). Yeni **AC-42** (servis, denetleyici testi) ve **AC-43** (Web proxy, denetleyici testi); sabotajlar **S-FU02-61…64**; başlığın Gateway'den geçtiği AC-15 canlı turunda ölçülür (ölçülmedi, G-27) | §8.2, §8.4 madde 6, §13, §14, §17, §19.2 G-26, G-27, AC-42, AC-43, §24 |

Kalan açıklar: K-1, K-2, K-3, K-4, K-6, K-7, K-9, K-12 (§19.5); r4'ün bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01);
registry satırı (FU-0178-FU02-REG).

### Revizyon 3 (2026-12-02) — karar notu

Girdi: bağımsız inceleme `docs/records/reviews/MOD-0178/2026-12-02-f643540f.md` (r2 @ `f643540f…`, **KOŞULLU**, F-1…F-7) ve bu
bulgular için CT kararları (2026-12-02; aşağıda ve metinde "CT kararı" diye işaretli). r3'te yeni kod ölçümü yapılmadı; yalnız sözleşme
metni değişti, kod atıfları r2'deki gibidir (§19.2). AC kimlikleri değişmedi (yeni AC yok). Sabotaj kimlikleri yeniden numaralanmadı:
S-FU02-1…36 aynı kalır, yenileri sona eklendi (S-FU02-37…42); tanımı değişen S-FU02-6, S-FU02-23, S-FU02-35.

| Bulgu | Konu | Kapanış | Pakette |
|---|---|---|---|
| F-1 | `occ.qty` aynı gözdeki farklı SKU'ları tek sayıda topluyordu (WMS-BUNDLE kural 10) | **Kapandı — CT kararı.** `qty` yalnız `skus = 1` **ve** `uoms = 1` iken döner (`wms-bundle.openapi.yaml:34-35`); aksi halde üye yoktur, tabloda toplam yazılmaz ("N SKU" / "N birim"). AC-4 ve AC-39 fikstürüne iki SKU / tek birim gözü; ayrı sabotaj **S-FU02-38** (`skus = 1` koşulu); S-FU02-6 yalnız birim koşulunu korur | §1, §4.1, §8.2 adım 7, §8.3, §11 resx, §13, §15, §19.2 G-16, AC-4, AC-19, AC-39, §24 |
| F-2 | `counts.stockOutsideTree` satır sayısı `stockDetail: false` iken de dönüyordu | **Kapandı — CT kararı (AA-17'nin sıkı okuması).** İzinsiz kullanıcıya sayı **dönmez**; yerine boolean `hasStockOutsideTree` (depo kapsamında, her iki yanıtta). Sayı (`counts.stockOutsideTree`) yalnız `inventory.stock.read` ile; izinsizde sunucu sayım yapmaz, yalnız varlık sorgusu koşar (`Find … Limit(1)`; sayımla aynı süzgeç kurucusu). Sabotaj **S-FU02-39** | §4.1, §7, §8.2 adım 0 ve 7, §8.3, §11 resx, §13, §14, §15, AC-5, AC-11, AC-20, AC-39, AC-40, §24 |
| F-3 | `requiresScope: true` iken `counts.occupied` / `empty` / `stockOutsideTree` tanımsızdı | **Kapandı — CT kararı.** Bu yanıtta `counts.occupied`, `counts.empty` ve ağaç dışı stok üyeleri (`counts.stockOutsideTree`, `hasStockOutsideTree`) **yoktur** (null değil, üye yok). *Paket yazarının çıkarımı (onayda teyit):* aynı nedenle (gözler okunmadı) `counts.placed`, `counts.unplaced`, `counts.stockOnNonBin` da yoktur; `counts` yalnız `bins` taşır. AC-9'a eklendi; sabotaj **S-FU02-40** (paket yazarının eklemesi) | §4.1, §8.2 adım 4, §13, AC-3, AC-9, AC-11, §24 |
| F-4 | `scopes[].bins` doğrudan çocuk (`ParentId`) sayıyordu; seçilen bölge alt ağaçla okunuyor | **Kapandı — CT kararı.** `scopes[].bins` = düğümün **alt ağacındaki** (`AncestorIds ∋ düğüm`) göz sayısı — o düğüm `zoneId` olarak seçildiğinde adım 3'ün saydığı sayının aynısı, `MaxBins` eşiğiyle tutarlı. AC-18'e StorageLocation altında hem doğrudan göz hem Zone fikstürü; sabotaj **S-FU02-41** (paket yazarının eklemesi; sunucu satırı, DL-1) | §4.1, §8.2 adım 3, AC-18, §17, §24 |
| F-5 | IIFE ↔ ESM köprüsü `window.WarehouseViewScene` genel nesnesiydi | **Kapandı — CT kararı.** Köprü sayfa kök elemanındaki `CustomEvent`'lerle (`wh:view-*`; emsal `Warehouse/PutawayTasks/index.js:290` `wh:bin`); genel nesne yok. G-FU02-03'e yazıldı; S-FU02-23 yeniden tanımlandı; "genel ad yok" bekçisi sabotaj **S-FU02-42** (paket yazarının eklemesi) | §8.5, §11 (ağaç, G-FU02-03), AC-26, AC-28, §17, §24 |
| F-6 | AC-19 `verify_datatable_page.py` gerekçesiyle sabotajdan muaftı | **Kapandı — CT kararı.** Muafiyet kaldırıldı; **S-FU02-37:** sütun kümesini `stockDetail`'e bağlayan satır kaldırılır → vitest kırmızı (tablo ve dışa aktarım sütunları) | §11 G-FU02-04, AC-19, §17, §24 |
| F-7 | Künye `revision` satırı r1'in 50 000 cümlesini taşıyordu | **Kapandı — CT kararı.** Cümle çıkarıldı; künyede yalnız geçici 5 000 | künye `revision` |
| r1 inceleme F-7 (8cbf01ff) | Archived 404 / Inactive 200 + uyarı | **Yeniden etiketlendi — CT kararı:** "kapandı" değil, **onayda kesinleşecek CT önerisi (K-7)** | Revizyon 2 tablosu, §18, §19.5 K-7 |
| r1 inceleme F-10 (8cbf01ff) | WMS-BUNDLE sürüm numarası | **Yeniden etiketlendi — CT kararı:** "kapandı" değil, **onayda kesinleşecek CT önerisi (K-2)** | Revizyon 2 tablosu, §18, §19.5 K-2 |

Kalan açıklar: K-1, K-2, K-3, K-4, K-6, K-7, K-9, K-12 (§19.5); r3'ün bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01);
registry satırı (FU-0178-FU02-REG).

### Revizyon 2 (2026-12-02) — karar notu

Girdiler: bağımsız inceleme `docs/records/reviews/MOD-0178/2026-12-02-8cbf01ff.md` (r1 @ `8cbf01ff…`, **KOŞULLU**, F-1…F-11) ve sahip
kararları `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md` AA-17…AA-21 (Beste, 2026-12-02). Yeni ölçümler HEAD
`48d161a05`'te (§19.2 G-16…G-20). AC kimlikleri değişmedi (yalnız eklendi: AC-39, AC-40, AC-41); sabotaj kimlikleri ardışık yeniden
numaralandı (eşleme aşağıda).

| Girdi | Konu | Kapanış | Pakette |
|---|---|---|---|
| F-1 | Düzen `^…$`; sonda satır sonu kaçıyor | **Kapandı.** Düzen `\A…\z` (`$` yasak; `[0-9]`, `\d` değil); ret tablosuna sonda `\n`, sonda `\r\n`, sonda boşluk; ayrı sabotaj S-FU02-3 (`\z` → `$`) | §8.1, AC-2, §24 |
| F-2 | `client` kipi, 50 000 ölçülmemiş, standart sapması adsız | **Kapandı (gerekçeyle kabul).** Server kipi değerlendirildi ve reddedildi (gerekçe G-FU02-04); `client` kalır, "öneri ≤ 200" sapması G-FU02-04'te adıyla; `data_mode_max_rows` = `MaxBins` **geçici 5 000** (DL-1 / DL-2 ölçümüne kadar; K-4) | künye, §8.2 adım 4, §8.7, §11 G-FU02-04, AC-19, K-4 |
| F-3 | Stok miktarı `warehouse.layout-view.read` ile dönüyor | **Kapandı (AA-17).** `inventory.stock.read` yoksa uç yalnız dolu / boş döner: `occ` (miktar, SKU, lot, satır, birim sayısı) **sunucuda** hiç üretilmez, `stockDetail: false`; tablo sütunları ve panel özeti çizilmez; yeni AC-39 + sabotaj S-FU02-33 | §4.1, §8.2, §8.3, §8.4, §13, §14, AC-19, AC-33, AC-34, AC-39 |
| F-4 | Sabotajsız zorunlu AC'ler; atlayan numaralar | **Kapandı.** AC-5, 8, 11, 16, 20, 21, 26, 31, 37 adlı sabotaj aldı (AC-26 iki: importmap / modül betiği izin dalı dışına → kırmızı; `index.js` modüle bağımlı → kırmızı); AC-33 de sabotaj aldı; sabotaj gerekmeyen maddeler gerekçesiyle §24'te; numaralar S-FU02-1…36 ardışık | §16, §24 |
| F-5 | Bakiye kolunun kiracı + şirket kapsamı sabotajsız | **Kapandı.** Yeni AC-40: iki kiracı / iki şirket fikstüründe `occ`, `counts.occupied` ve `stockOutsideTree` yalnız kendi kapsamından; sabotaj S-FU02-34 (`BalanceScope` `TenantId` / `LegalEntityId`) ve S-FU02-35 (`stockOutsideTree` kolunda kapsam) | §8.2 adım 7, AC-40, §24 |
| F-6 | Tel tipleri tanımsız | **Kapandı.** `aisle` string (yazıldığı gibi, sıfır dolgusu korunur), `rack` / `level` / `position` integer 1–99, sayaçlar integer ≥ 0, `qty` WMS-BUNDLE `Quantity` (ondalık dize, kural 10 — ölçüldü G-16); AC-11 + sabotaj | §4.1, AC-11 |
| F-7 | Depo düğümü Inactive / Archived davranışı yok | **Onayda kesinleşecek CT önerisi (K-7)** — r3'te yeniden etiketlendi, "kapandı" sayılmaz: Archived depo / bölge → 404 `UNKNOWN_LOCATION`; Inactive → 200 + `warehouse.status` / `scope.status` ve ekranda uyarı; yeni AC-41 + sabotaj S-FU02-36 | §8.2 adım 1–2, §12, §13, AC-41 |
| F-8 | Bölge de `MaxBins`'i aşarsa çıkış yok | **Kapandı.** Bölge kapsamında `requiresScope: true` ayrı metinle (`RequiresScopeZone` — "daha dar bölge seçin; yoksa Lokasyonlar ekranı"); AC-21'e satır | §8.2 adım 4, §11 resx, §13, AC-21 |
| F-9 | Sorguya İ5 atfı (İ5 komut içindir) | **Kapandı.** Tablo yalnız yazma komutlarını sayar; sorgu ve proxy okumaları tabloda yok, istisna sınıfı onlara uygulanmaz; okuma denetimi `audit-trail-standard.md` §7'nin üç sınıfına girmez ve AA-17 bir **erişim kapısıdır, iz değil** | §21 |
| F-10 | WMS-BUNDLE sürüm numarası | **Onayda kesinleşecek CT önerisi (K-2)** — r3'te yeniden etiketlendi, "kapandı" sayılmaz: bir sonraki boş eklemeli sürüm; MVP-6 Item adımıyla (1.4.0'a ayrılmış — G-20) çakışırsa sıra CT'nin dondurma sırasıdır; numara CT adımında yazılır, DL-1 kabulünden önce | §7, §15, K-2 |
| F-11 | K-13 paket biçimi | **Kapandı (CT kararı):** `module-pack-standard` biçimi korunur | §19.4, K-13 |
| AA-17 | stok miktarı yalnız `inventory.stock.read` ile | F-3 satırı | — |
| AA-18 | v1 tek sıra raf | K-5 kapandı | §8.5, K-5 |
| AA-19 | tek Three.js sürümü, yalnız gereken dosyalar, indirme öncesi sahip onayı | K-8 kapandı (karar); indirme onayı DL-3 başlama kapısı olarak kalır | §5 DL-3, AC-25, K-8, §24 |
| AA-20 | CT mockup hazırlar | K-10 kapandı — CT mockup: https://claude.ai/artifact/F1gTVUKywkwxhBVkGhkYda (bağlayıcı değil, görsel referans; çelişkide paket kazanır) | künye `mockup`, K-10, §24 |
| AA-21 | panelde stok durumu metni yok | K-11 kapandı | §8.4 madde 5, AC-33, K-11 |

Sabotaj kimlik eşlemesi (r1 → r2): 1→1, 2→2, (yeni 3), 3→4, 4→5, 5→6, (yeni 7), 6→8, 7→9, 8→10, (yeni 11), 9→12, 10→13, (yeni 14),
12→15, (yeni 16), 17→17, 18→18, (yeni 19, 20), 22→21, (yeni 22, 23), 27→24, 29→25, 30→26, (yeni 27, 28), 34→29, 35→30, 36→31,
(yeni 32…36).

Kalan açıklar: K-1, K-2, K-3, K-4, K-6, K-7, K-9, K-12 (§19.5); r2'nin bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01);
registry satırı (FU-0178-FU02-REG).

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
dolu mu; stok okuma izni (`inventory.stock.read`) olana ayrıca kaç SKU, kaç lot, tek SKU ve tek birimse miktar (AA-17; r3 F-1). Bir göz seçilince yan
panel o gözü, izin varsa stok satırlarını açar.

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
| `stockDetail` | boolean | her zaman var; `true` yalnız çağıranın token'ında `inventory.stock.read` varsa (AA-17). `false` iken yanıtta hiçbir `occ` yoktur |
| `warehouse` | `{ id, code, name, status }` | istenen depo düğümü (`Type = Warehouse`); `status` ∈ `Active`, `Inactive` (Archived 404 — §8.2 adım 1) |
| `scope` | `{ id, code, type, status }` | yalnız `zoneId` verildiyse; `type` ∈ `Zone`, `StorageLocation`; `status` ∈ `Active`, `Inactive` |
| `scopes[]` | `{ id, code, name, type, status, bins }` | depo altındaki, **Archived olmayan** ve alt ağacında en az bir göz (`Status ∈ S`, §8.2 adım 3) bulunan `Zone` / `StorageLocation` düğümleri — Archived düğüm listede yoktur, böylece seçicide görünen her düğüm adım 2'de kabul edilir; `status` ∈ `Active`, `Inactive` (CT kararı, r4 F-4) (Bin'in ebeveyni yalnız bu ikisi olabilir — `LocationHierarchyRules.cs:36`); bölge seçicinin kaynağı. `bins` = düğümün **alt ağacındaki** (`AncestorIds ∋ düğüm`, `Type = Bin`, `Status ∈ S`) göz sayısı — o düğüm `zoneId` olarak seçildiğinde adım 3'ün sayacağı sayının aynısı (CT kararı, r3 F-4); `ParentId` ile sayılmaz. İç içe düğümlerde bir göz hem üst hem alt düğümün sayısına girer; `scopes[].bins` toplamı `counts.bins`'i aşabilir |
| `requiresScope` | boolean | kapsamdaki göz sayısı `MaxBins`'i aşıyorsa `true`; o zaman `placed` / `unplaced` / `stockOnNonBin` boş dizidir, `scopes[]` doludur ve `counts` yalnız `bins` taşır: `counts.occupied`, `counts.empty`, `counts.stockOutsideTree` ve `hasStockOutsideTree` **üye olarak yoktur** — null değil (CT kararı, r3 F-3); `counts.placed`, `counts.unplaced`, `counts.stockOnNonBin` da yoktur, gözler okunmadı (paket yazarının çıkarımı, onayda teyit) (§8.2 adım 4). Bölge kapsamında da (`scope` varken) aynı kural; ekran ayrı metin gösterir (F-8) |
| `counts` | `{ bins, placed?, unplaced?, occupied?, empty?, stockOnNonBin?, stockOutsideTree? }` | sayılar. `requiresScope: false` iken `bins`, `placed`, `unplaced`, `occupied`, `empty`, `stockOnNonBin` hep vardır; `requiresScope: true` iken yalnız `bins` (r3 F-3). `stockOutsideTree` yalnız depo kapsamında (`zoneId` yokken), `requiresScope: false` **ve** `stockDetail: true` iken — izinsiz kullanıcıya ağaç dışı stok satır sayısı dönmez (CT kararı, r3 F-2) |
| `hasStockOutsideTree` | boolean | yalnız depo kapsamında (`zoneId` yokken) ve `requiresScope: false` iken; `stockDetail`'den bağımsız iki yanıtta da vardır: `OnHand ≠ 0` olup `WarehouseId = depo` ve `LocationId`'si ağaç dışında ya da boş en az bir bakiye satırı varsa `true` — **ağaç** = depo düğümü + silinmemiş tüm alt ağacı, durumdan bağımsız (Inactive / Archived düğümler ağaçtadır; CT kararı, r4 F-3; §8.2 adım 7) (anahtarlıda `counts.stockOutsideTree > 0` ile aynı). İzinsiz kullanıcının ağaç dışı stok hakkında gördüğü tek bilgi budur — var / yok, sayı değil (CT kararı, r3 F-2; AA-17'nin sıkı okuması) |
| `placed[]` | `{ id, code, status, aisle, rack, level, position, parentId, occupied, occ? }` | K-12 biçimine uyan gözler; sıra §8.1 |
| `unplaced[]` | `{ id, code, status, parentId, occupied, occ? }` | biçime uymayan gözler; `code`'a göre ordinal sıralı |
| `stockOnNonBin[]` | `{ id, code, type, occ? }` | kapsamda göz olmayan ama stok tutan düğümler (ör. stoklanabilir `StorageLocation`, depo düğümünün kendisi); listede olmak dolu demektir |
| `occupied` | boolean | her gözde var; `OnHand ≠ 0` en az bir bakiye satırı (§8.3). İzinsiz kullanıcının gördüğü tek doluluk bilgisi budur (AA-17) |
| `occ` | `{ rows, skus, lots, uoms, qty? }` | **yalnız `stockDetail: true` iken** ve yalnız dolu düğümde; `rows` = `OnHand ≠ 0` bakiye satırı sayısı, `skus` = ayrık (`SkuId`, `SkuLevel`), `lots` = ayrık dolu `LotId`, `uoms` = ayrık `BaseUomId`; `qty` = `OnHand` toplamı **yalnız `skus = 1` ve `uoms = 1` ise** — farklı SKU'lar ve farklı birimler toplanmaz (WMS-BUNDLE kural 10, `wms-bundle.openapi.yaml:34-35`; CT kararı, r3 F-1); aksi halde `qty` üyesi yoktur |

**Tel tipleri (F-6):**

| Üye | Tel tipi | Kural |
|---|---|---|
| `id`, `parentId`, `warehouse.id`, `scope.id`, `scopes[].id` | string, `format: uuid` | küçük harf `D` biçimi (WMS-BUNDLE'ın var olan kimlik biçimi) |
| `code`, `name` | string | `Location`'daki gibi, değiştirilmeden |
| `status`, `type` | string (enum adı) | `LocationStatus` / `LocationType` adları |
| `aisle` | string | koddaki yazımıyla: `A`…`Z` ya da 1–3 hane **sıfır dolgusuyla** (`1`, `01`, `001` ayrı koridorlardır — §8.1); sayıya çevrilmez |
| `rack`, `level`, `position` | integer | 1–99 (koddaki `01` → `1`) |
| `counts.*`, `scopes[].bins`, `occ.rows`, `occ.skus`, `occ.lots`, `occ.uoms` | integer | ≥ 0 |
| `occupied`, `requiresScope`, `stockDetail`, `hasStockOutsideTree` | boolean | — |
| `qty` | string — WMS-BUNDLE `Quantity` şeması | ondalık dize `^-?\d+(\.\d{1,6})?$`, SKU'nun temel biriminde; yalnız `skus = 1` ve `uoms = 1` iken — farklı SKU'lar ve farklı birimler toplanmaz (WMS-BUNDLE kural 10 — §19.2 G-16; r3 F-1). JSON sayısı **değildir** |

GUID'ler yalnız kimlik alanlarında taşınır; ekran hiçbir GUID'i göstermez.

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
  (ör. OrbitControls) + `LICENSE` (MIT). **Tek sürüm, yalnız gereken dosyalar; indirme öncesi sahip onayı** (O-3, AA-19).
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
| WMS-BUNDLE eklemeli sürüm | **DL-1 kabul kapısı** (CT tek yazıcı adımı) | 1.3.0 FROZEN (`docs/analysis/contracts/wms-bundle.openapi.yaml:112-113`); sıradaki eklemeli sürüm MVP-6 Item adımına ayrılmış (aynı dosya 1.3.0 changelog'u: "the MVP-6 Item step is the next additive version (WMS-BUNDLE 1.4.0 …)") | `/layout-view` yolu + şema; sürüm numarası: bir sonraki boş eklemeli sürüm, MVP-6 Item adımıyla çakışırsa CT'nin dondurma sırası (K-2, CT önerisi) |
| Gateway `/api/warehouse/{everything}` | DL-1 HARD | var (`gateway/Diten.ApiGateway/ocelot.json:1153-1170`; ebeveyn DL-8) | yeni uç ek rota istemez — dilim başında canlı ölçülür (AC-15) |
| Auth: yeni anahtarın rollere dağılımı | DL-2 canlı tur kapısı (XMC-001, Ali) | bu HEAD'de `PUTAWAY-PICKING-PACKING` hibe profili kodda yok (`git grep` 0); MOD-0018-FU31 registry'de `ready-for-dev` (`execution/registries/module-id-registry.md:94`); FU31 profilinin manifestte yeni çıkan bir okuma anahtarını Admin / Viewer / üç depo rolüne nasıl dağıttığı **ölçülmedi** | K-6 |
| `inventory.locations.read` (depo seçici) | DL-2 yumuşak | `LocationPickerSource.ActiveWarehousesAsync` kullanıcının token'ıyla `/api/locations` okur (`frontend/Diten.Web/Models/Inventory/LocationPickerSource.cs:29-34`) | anahtar yoksa seçici "depolar okunamadı" der, sabit liste yok (K-5) |
| `inventory.stock.read` | DL-1 (uçta ayrıntı kapısı, AA-17) + DL-4 yumuşak | anahtar var (Envanter); serviste token iddiasıyla okunur (emsal `TraceController.cs:178-180`, §19.2 G-17) | yoksa uç `occ` ve ağaç dışı stok sayısını üretmez (`stockDetail: false`; yalnız `hasStockOutsideTree` — r3 F-2), panel stok satırı çizmez |
| `trace.lots.read`, ürün ana verisi okuma anahtarı | DL-4 yumuşak | var olan uçlar | göz paneli; anahtar yoksa ilgili bölüm "çözülemedi" (§8.4) |
| Three.js (MIT) | **DL-3 başlama kapısı** | depoda yok (`wwwroot/assets/vendor/libs/` 58 klasör, `three` yok) | tek sürüm, yalnız gereken dosyalar; indirme öncesi sahip onayı (O-3, AA-19) |
| MOD-0178 S3 ekran desenleri | emsal | `Views/Warehouse/WarehouseIntegration/Index.cshtml:26-35` (UAS-001 + şirket seçici), `WarehouseActivity/` (Slim liste + QuickView) | DL-2 / DL-4 |

## 8. Runtime Constraints

### 8.1 Göz kodu ayrıştırıcısı

- **Kaynak düzen:** `LocationHierarchyRules.PlanBulkBins` ve `BulkBinPlan.Codes()`
  (`services/Diten.InventoryService/src/Diten.InventoryService.Domain/Rules/LocationHierarchyRules.cs:75-157`): koridor ya tek harf
  `A`–`Z` ya da 1–3 hane (alt sınırın yazıldığı genişlikte sıfır dolgulu — `:122-125`); raf ve seviye `01`–`99`; pozisyon `01`–`99`, her
  seviyede 1'den başlar (`:154`). Biçim `{AISLE}-{RACK:00}-{LEVEL:00}-{POS:00}` (`:15`, `:155`).
- **Ayrıştırıcı katıdır (O-5):** `BinCodeLayout.TryParse(code, out BinSlot slot)` yalnız şu düzeni kabul eder (CT önerisi; ifade düzeni K-3):
  `\A([A-Z]|[0-9]{1,3})-(0[1-9]|[1-9][0-9])-(0[1-9]|[1-9][0-9])-(0[1-9]|[1-9][0-9])\z` — `RegexOptions.CultureInvariant`, `IgnoreCase`
  **yok**. Çapalar `\A` / `\z`'dir: .NET'te `$` sondaki tek bir `\n`'den önce de eşleşir, bu yüzden `^…$` **yasaktır** (F-1). Haneler
  `[0-9]`'dur, `\d` değil (`\d` .NET'te Unicode rakamlarını da kabul eder). Girdi kırpılmaz (`Trim` yok). Ayrıştırma `Code` üzerinde yapılır
  (`CodeNormalized` değil). Elle açılan küçük harfli kod (`a-01-01-01`; `CodePattern` küçük harfe izin verir — `:132-133`) **yerleşimsiz**dir.
  `00`, tek haneli raf (`A-1-01-01`), iki harfli koridor, dört haneli koridor, beşinci parça, baştaki ya da sondaki boşluk, sondaki satır
  sonu (`\n`, `\r\n`), önek (`WH2-A-01-01-01`) yerleşimsizdir. Önekli kodlar katı kalır; ikinci depoda önekli kodların yerleşimsiz düşmesi **bilinen sınırdır** (O-5; kod kiracı + şirket
  içinde tekil — `InventoryIndexConfiguration.cs:166-167`).
- **Gidiş-dönüş:** `PlanBulkBins`'in ürettiği her kod ayrışır ve `BinSlot`'tan biçimlenen kod girdiyle bayt-eşittir (AC-2).
- **Sıra (CT önerisi, K-3):** harf koridorlar `A`→`Z`, sonra hane koridorlar sayısal artan (eşitlikte kısa yazım önce: `1` < `01` < `001`
  — ayrı koridorlardır); sonra raf, seviye, pozisyon artan.
- Ayrıştırıcı sunucudadır (DL-1); Web yanıttaki `aisle / rack / level / position`'ı kullanır, kodu yeniden ayrıştırmaz.

### 8.2 Toplu okuma ucu ve sorgu planı

`GET /api/warehouse/layout-view?warehouseId={uuid}&zoneId={uuid}&includeInactive={true|false}` — CT önerisi (ad K-1). Kapsam token'ın
kiracısı + seçili şirket (`X-Legal-Entity-Id`, W-0173-02); başka şirketin ya da kiracının düğümü **404** (MOD-0178 ailesinin kuralı —
§19.2 G-9; LOCATION'ın 403 `CROSS_LE_FORBIDDEN` deseni burada kullanılmaz).
**WMS-BUNDLE kural 2 (CT kararı, r4 F-5; `wms-bundle.openapi.yaml:14-16`):** 403 `CROSS_LE_FORBIDDEN` yalnız **başlık / token / üyelik
uyuşmazlığındadır** — token'daki şirket ≠ `X-Legal-Entity-Id`, ya da claim'siz token'da MDM'nin çağıranın kiracısının etkin şirketi saymadığı
şirket; başka şirketin / kiracının **kaydı** 404 kalır. Sorguda `tenantId` / `legalEntityId` (ayrıca `tenant_id` / `legal_entity_id`,
büyük / küçük harf duyarsız) → 400 `INVALID_REQUEST`. İkisini de MOD-0178 ailesinin bugünkü yolu uygular: ortak kapsam ara katmanı
`/api/warehouse`'u kapsar (`InventoryScopeResolutionMiddleware.cs:57-61`) — sorgu `:105-110`, başlık ≠ token `:115-120`, üyelik
`:172-179` (§19.2 G-24). Uç bu davranışı devralır, yeni kod yazılmaz; yeni yol için testle kanıtlanır (AC-8).

0. **Ayrıntı izni (AA-17):** denetleyici token'da `inventory.stock.read` iddiasını okur (aynı iddia testi — emsal
   `services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/Traceability/TraceController.cs:178-180`) ve sorguya
   `IncludeStockDetail` olarak geçirir; istemciden gelen hiçbir parametre bunu açamaz. `false` iken adım 7 yalnız dolu `LocationId`
   kümesini üretir: `skus`, `lots`, `uoms`, `rows`, `OnHand` toplamı **hesaplanmaz** ve yanıtta `occ` yoktur (sunucu tarafında; ekranın
   gizlemesine güvenilmez). Ağaç dışı stok için de sayım yapılmaz: yalnız varlık sorgusu koşar, yanıtta `counts.stockOutsideTree` yoktur,
   `hasStockOutsideTree` vardır (CT kararı, r3 F-2).
1. **Depo:** `Scope & Id = warehouseId`. Yoksa, `Type ≠ Warehouse` ya da `Status = Archived` ise → 404 `UNKNOWN_LOCATION` (InventoryErrorCodes'tan,
   yeni kod yok — `WarehouseErrorCodes.cs:4-6` kuralı). `Inactive` depo → 200 ve `warehouse.status = Inactive`; ekran "Bu depo pasif"
   uyarısını gösterir (F-7). *"Warehouse değilse 404" ve "Archived 404 / Inactive 200 + uyarı" CT önerisidir* (K-1, K-7). Gerekçe:
   `Archived` uç durumdur (`LocationStatus.cs:3`: "Active / Inactive → Archived (terminal)") ve gözleri de hiç gösterilmez (adım 3);
   `Inactive` geri dönebilir, gözleri `includeInactive` ile görülebilmelidir. Depo seçici zaten yalnız `Active` depoları listeler
   (`LocationPickerSource.cs:31`); pasif depo yalnız doğrudan kimlikle açılır.
2. **Bölge (isteğe bağlı):** `Scope & Id = zoneId & AncestorIds ∋ warehouseId & Type ∈ {Zone, StorageLocation} & Status ≠ Archived`; değilse
   404 `UNKNOWN_LOCATION`. `Inactive` bölge → 200 ve `scope.status = Inactive`, aynı uyarı deseni (CT önerisi, F-7). Üç koşulun her biri
   ayrı sabotajla korunur: `AncestorIds ∋ warehouseId` S-FU02-43, `Type ∈ {Zone, StorageLocation}` S-FU02-44, `Status ≠ Archived`
   S-FU02-47 (r4 F-7).
3. **Göz sayısı ve bölge listesi:** kök = `zoneId ?? warehouseId`. `CountDocuments(Scope & AncestorIds ∋ kök & Type = Bin & Status ∈ S)`;
   `S` = `{Active}`, `includeInactive=true` ise `{Active, Inactive}`; `Archived` ve silinmiş hiçbir zaman (CT önerisi, K-7). `scopes[]`:
   depo altındaki `Zone` / `StorageLocation` düğümleri ve her birinin **alt ağaç** göz sayısı — `Aggregate`: `$match Scope & AncestorIds ∋
   warehouseId & Type = Bin & Status ∈ S` → `$unwind AncestorIds` → `$group _id: AncestorIds` (sayı); sonuç `Scope & AncestorIds ∋ warehouseId &
   Type ∈ {Zone, StorageLocation} & Status ≠ Archived` düğümleriyle eşlenir (`ix_location_ancestors`): **Archived düğüm `scopes[]`'e
   girmez**, seçicideki küme adım 2'nin kabul ettiği kümeyle aynıdır; `scopes[].status` yalnız `Active` / `Inactive` (CT kararı, r4 F-4). Sayı `AncestorIds` ile alınır, `ParentId` ile değil (CT kararı, r3 F-4): bir
   StorageLocation hem doğrudan göz hem göz taşıyan Zone tutuyorsa sayısı ikisini de kapsar ve o düğüm seçildiğinde adım 4'ün `MaxBins`
   karşılaştırmasıyla aynı sayıdır. Bu toplamanın süresi §8.7'de ölçülür.
4. **Eşik:** göz sayısı > `WarehouseLayoutViewOptions.MaxBins` → 200 + `requiresScope: true`, gözler okunmaz (bellek ve yanıt boyutu sınırı).
   Varsayılan `MaxBins` = **5 000, geçici** (F-2; = `data_mode_max_rows`) — **ölçülmedi**; kesin değer §8.7'nin DL-1 / DL-2 ölçümünden
   sonra K-4 ile yazılır (yükseltme ya da düşürme paket revizyonudur). Bölge de eşiği aşarsa aynı yanıt (`scope` dolu); ekran bunu depo
   düzeyinden **ayrı bir metinle** söyler: "Bu bölgede {0} göz var; bu görünüm bir seferde bu kadarını gösteremez. Bölge seçicide daha dar
   bir bölge varsa onu seçin; yoksa gözleri Lokasyonlar ekranından inceleyin." (`RequiresScopeZone`, F-8). v1'de bölgeden dar kapsam
   (koridor süzgeci) yoktur — bilinen sınır. `requiresScope: true` yanıtında `counts` yalnız `bins` taşır; `counts.occupied`,
   `counts.empty`, `counts.stockOutsideTree` ve `hasStockOutsideTree` üye olarak yoktur (null değil — CT kararı, r3 F-3; §4.1).
5. **Gözler:** `Find(Scope & AncestorIds ∋ kök & Type = Bin & Status ∈ S)`, yalnız `Id, Code, Status, ParentId` izdüşümü.
6. **Göz olmayan düğümler:** kök + kök altındaki silinmemiş `Type ≠ Bin` düğümler, durumdan bağımsız (yalnız `stockOnNonBin` için;
   adım 7'nin ağaç tanımıyla tutarlı — r4 F-3; paket yazarının çıkarımı, onayda teyit).
7. **Doluluk:** `inventory_balances` üzerinde `Aggregate`: `$match BalanceScope & OnHand ≠ 0 & LocationId ∈ {5 ve 6'nın kimlikleri, "D" biçimli}`
   → `$group _id: LocationId` (`rows` sayısı, (`SkuId`,`SkuLevel`) / `LotId` / `BaseUomId` kümeleri, `OnHand` toplamı); `qty` yalnız
   `skus = 1` ve `uoms = 1` olan düğümde yanıta yazılır (CT kararı, r3 F-1). **Doluluk tanımı sabittir: `LocationId ∈ ağaç`** (CT kararı,
   r4 F-2); `$match`'teki kimlik kümesi ağacın görünür düğümleridir (adım 5 ve 6). `WarehouseId` doluluğa hiç girmez: ağaçtaki bir gözü gösteren satır `WarehouseId`'si boş ya da başka depo olsa da o gözü
   doldurur — `WarehouseId` ağaçtan sapabilir (LOCATION'ın K-10 varlık kuralı bunu ayrıca sayar: `LocationRepository.cs:281`). Tek sorgu
   planı budur; r3'ün `WarehouseId` + bellekte eşleme planı (plan B) eşdeğer olmadığı için **kaldırıldı** (§8.7).
   **Ağaç** (CT kararı, r4 F-3) = depo düğümü + `Scope & AncestorIds ∋ warehouseId` ile okunan **silinmemiş bütün** alt düğümler,
   **durumdan bağımsız** (Active, Inactive, Archived — LOCATION emsali `LocationRepository.cs:269-281`; `descendantsFilter` `:271` durum
   süzmez). Görünür göz kümesi (`Status ∈ S`, adım 3) ağacı daraltmaz: Inactive ya da Archived gözdeki stok ağaç dışı sayılmaz. Bu stok,
   göz görünür kümede değilse bu görünümde gösterilmez (`includeInactive=true` Inactive gözleri getirir; Archived göz hiç gösterilmez — K-7).
   Stoklu düğüm Inactive / Archived'a geçemez (`ChangeLocationStatusHandler.cs:55-58`); pasif bir göze sonradan stok yazılıp yazılamayacağı
   ölçülmedi — bilinen sınır (paket yazarının çıkarımı, onayda teyit). Ağaç kimlik listesi görünür göz sayısından büyük olabilir
   (Inactive / Archived gözler, göz olmayan düğümler); boyutu §8.7'de ölçülür.
   **Ağaç dışı stok** (yalnız depo kapsamında): süzgeç `BalanceScope & OnHand ≠ 0 & WarehouseId = warehouseId & LocationId ∉ ağaç` —
   tek süzgeç kurucusu, iki kullanım: `stockDetail: true` iken `CountDocuments` → `counts.stockOutsideTree` (satır sayısı; miktar, SKU,
   lot değil) ve `hasStockOutsideTree = sayı > 0`; `stockDetail: false` iken **sayım yapılmaz**, yalnız varlık sorgusu
   (`Find(süzgeç).Limit(1)`, izdüşüm `_id`) → `hasStockOutsideTree`, `counts.stockOutsideTree` üyesi yoktur (CT kararı, r3 F-2 — AA-17'nin
   sıkı okuması: izinsiz kullanıcıya ağaç dışı stok satır sayısı dönmez, yalnız var / yok).
   `BalanceScope` = token kiracısı + seçili şirket (`TenantId`, `LegalEntityId`, silinmemiş — emsal `LocationRepository.cs:277`, `:317`);
   doluluk ve ağaç dışı stok **iki kolu da** bu kapsamla süzülür (ağaç dışı kolda sayım ve varlık sorgusu aynı süzgeç kurucusunu kullanır)
   ve ayrı ayrı sabotajla korunur (AC-40, r1 F-5).
   Bu satırların bugün var olup olmadığı **ölçülmedi**. `MaxBins` kadar (geçici 5 000) kimlikli `$in` ve ağaç kimlikli `$nin` planının
   süresi DL-1'de `explain()` ile ölçülür (§8.7); yetmezse önce eşik düşer (K-4) ya da MOD-0173'e XMC indeks isteği gider (§4.2) —
   doluluk tanımı değişmez, plan B'ye dönülmez (r4 F-2).
8. **Ayrıştırma ve sıralama** §8.1; yanıt §4.1.

Uç tek GET'tir; gövde, `Idempotency-Key`, `If-Match` yoktur. Bütün okumalar aynı `CancellationToken`'la yürür.
**Önbellek (CT kararı, r4 F-8):** yanıt — 200 ve denetleyiciye ulaşan her hata yanıtı — `Cache-Control: no-store` taşır: aynı URL'nin
gövdesi çağıranın iznine (`stockDetail`, `occ`) ve şirketine göre değişir, paylaşılan ya da tarayıcı önbelleğinde tutulamaz (emsal
`services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/Barcode/ScanDevicesController.cs:133`; AC-42). `no-store` her
önbelleği kapattığı için `Vary` yazılmaz (paket yazarının gerekçesi).

### 8.3 Doluluk

- **Dolu = `OnHand ≠ 0` olan en az bir bakiye satırı, stok durumu ne olursa olsun** — LOCATION'ın stok varlığı kuralıyla aynı (LOCATION K-10,
  LOC-09: `LocationRepository.cs:265-288`). MOD-0178'in kendi stok okuyucusu `OnHand > 0` kullanır (`WarehouseStockReads.cs:27-29`); defter
  negatif satır yazmaz, yalnız eski / taşınmış veri taşıyabilir (`StockPresenceTests.cs:218-219`). Seçim CT önerisidir (K-9).
- Kapasite alanı olmadığı için yüzde, renk skalası ya da "dolu oranı" yoktur (O-6). Bloke / KK işareti yoktur (O-6); bloke stok da "dolu"dur.
- `qty` yalnız tek SKU **ve** tek birimde (`skus = 1`, `uoms = 1`); farklı SKU'lar ya da farklı birimler toplanmaz (WMS-BUNDLE kural 10,
  `wms-bundle.openapi.yaml:34-35`; CT kararı, r3 F-1). Tabloda miktar hücresi o zaman toplam yazmaz: birden çok SKU'da "N SKU", tek SKU
  birden çok birimde "N birim" (`Table.QtyNotSummedSkus` / `Table.QtyNotSummedUoms`).
- **Ayrıntı yalnız `inventory.stock.read` ile (AA-17):** izinsiz kullanıcı yalnız dolu / boş görür (`occupied`, `counts.occupied`,
  `counts.empty`); miktar, SKU, lot sayısı ve ağaç dışı stok satır sayısı sunucudan hiç gelmez — ağaç dışı stok için yalnız `hasStockOutsideTree`
  (§8.2 adım 0, AC-39; r3 F-2).

### 8.4 Göz paneli

Yeni uç yok (O-8). Web proxy eylemi `GET /Warehouse/WarehouseView/api/bin/{locationId}` sunucu tarafında:
1. **Sayfa sayfa okuma (CT kararı, r4 F-1).** Balance ucu sıfır satırlarını süzmez: `QueryBalancesAsync`
   (`InventoryLedgerRepository.cs:121-134`) süzgeci `BalanceFilter` (`:646-656`) `OnHand` koşulu taşımaz ve `total` süzgeçteki bütün
   satırlardır (`:128`; §19.2 G-21). Bu yüzden panel tek sayfayla yetinmez: proxy
   `GET /api/inventory/balance?locationId={id}&page={p}&pageSize=200` (`inventory.stock.read`; `InventoryController.cs:92-106`;
   `MaxPageSize = 200` — `InventoryContract.cs:30`) çağrısını `p = 1, 2, …` ile yineler ve her sayfada yalnız `OnHand ≠ 0` satırlarını
   tutar (`OnHand` ondalık dizesi değişmez kültürle sayıya çevrilir; `0`, `0.000`, `-0` sıfırdır). Okuma şu üç koşuldan biri olunca durur:
   (a) toplanan `OnHand ≠ 0` satırı 200'ü aştı (201. satır görüldü — "daha fazlası var"ın kanıtı; "200'e ulaşana" kararının paket yazarı
   okuması, onayda teyit); (b) kaynak bitti (`p × 200 ≥ total` ya da sayfa 200'den az satır döndü); (c) **üst sınır:** 5 sayfa / 1 000
   satır okundu. `total` yalnız (b) için okunur, ekranda gösterilmez.
   - **"N"** = okunan sayfalardaki `OnHand ≠ 0` satır sayısı (CT kararı); sıfır satırları saymaz.
   - Kaynak bitti, N ≤ 200 → bütün satırlar, kesme metni yok.
   - Kaynak bitti, N > 200 → ilk 200 satır ve "toplam N; ilk 200 gösteriliyor" (`Panel.Truncated`; N kesindir).
   - Kaynak bitmedi, N > 200 → ilk 200 satır ve "İlk 200 satır gösteriliyor; daha fazlası var" (`Panel.MoreExists`) + Stok Defteri
     bağlantısı; toplam yazılmaz (bilinmiyor).
   - Kaynak bitmedi, N ≤ 200 (üst sınır sıfır satırlarla doldu) → toplanan N satır ve "İlk 1 000 bakiye satırı okundu; daha fazlası
     olabilir" (`Panel.ScanLimit`) + Stok Defteri bağlantısı (paket yazarının eklemesi: "daha fazlası var" burada kanıtsız olurdu; onayda
     teyit).
   - **Stok Defteri bağlantısı:** `/StockLedger?locationId={id}` — var olan derin bağlantı (`frontend/Diten.Web/wwwroot/assets/js/Inventory/StockLedger/index.js:134-143`,
     LOCATION'ın "stok listesinde gör" emsali; §19.2 G-22); yalnız `inventory.stock.read` sahibine çizilir (panelin stok bölümü zaten bu
     izinle çizilir). Stok Defteri ekranının kendi süzgeç davranışı (`:142`) bu paketin kapsamı dışıdır.
   - **Bilinen sınır (paket yazarının ölçümü):** sayfalar tek anlık görüntü değildir (skip / limit); balance sıralaması (`:130-132`:
     ItemId, SkuId, WarehouseId, LocationId, LotId, StockStatus) boyut anahtarının tamamı değildir (`ux_balance_dimension` ayrıca
     `SkuLevel`, `OwnerId`, `ProjectId` içerir — `InventoryIndexConfiguration.cs:66-70`), bu yüzden sıralaması eşit satırlar sayfa
     sınırında yer değiştirebilir. MOD-0173 dosyası değişmez; düzeltme gerekirse XMC-001 isteğidir (§20 XMC-FU02-02).
2. Ürün / SKU adları `MasterLabelResolver.ResolveAsync` ile (gösterilen en çok 200 satırın kimlikleri, tek çağrı kümesi). Çözücü eksik adı ham kimlikle gösterir
   (`frontend/Diten.Web/Models/Inventory/MasterLabelResolver.cs:5`); bu ekranda GUID gösterilmez → "Ad okunamadı" metni (CT önerisi).
3. Lot no `LotNumberResolver.ResolveAsync` ile (gösterilen satırlar) — **ayrık SKU başına tek TRACE çağrısı** (`frontend/Diten.Web/Models/Traceability/LotNumberResolver.cs:26-32`;
   SKU başına ilk 200 lot okunur — `:16`; 200'den fazla lotlu SKU'da bazı lotlar "çözülemedi" kalır, bilinen sınır).
   Kullanıcıda `trace.lots.read` yoksa TRACE çağrılmaz, lot hücresi "çözülemedi" der.
4. Kullanıcıda `inventory.stock.read` yoksa adım 1–3 çağrılmaz; panel yalnız uç yanıtındaki göz bilgisini (kod, koridor / raf / seviye /
   poz, durum, dolu / boş) gösterir — `occ` özeti yanıtta zaten yoktur (AA-17, AC-39); stok satırları bölümü **çizilmez** (UAS-001).
5. v1'de panel satırları (`SkuId`, `SkuLevel`, `LotId`, `BaseUomId`) üzerinden `OnHand` toplanır; **stok durumu metni ve sütunu yoktur**
   (sahip kararı AA-21; K-11 kapandı).
6. Proxy JSON yanıtı `Cache-Control: no-store` taşır (CT kararı, r4 F-8; AC-43).

### 8.5 3D sahne

- **Yalnız sahne ESM'dir (O-3).** `scene.module.js` Three.js'i importmap'teki çıplak ad (`three`) üzerinden alır; `index.js` (IIFE) veriyi okur,
  tabloyu, yerleşimsiz listesini ve paneli yönetir ve sahneyle **yalnız `CustomEvent`'lerle** konuşur — genel nesne yoktur (CT kararı,
  r3 F-5; `frontend-js-standard.md:25` "Global Scope asla kirletilmez"). Olaylar sayfa kök elemanında (`[data-wh-view-root]`) yayımlanır ve
  dinlenir (emsal `frontend/Diten.Web/wwwroot/assets/js/Warehouse/PutawayTasks/index.js:290` — eleman üstünde `CustomEvent('wh:bin')`):
  `wh:view-scene-ready` (sahne → sayfa: modül yüklendi, WebGL bağlamı alındı), `wh:view-data` (sayfa → sahne: `detail` = `placed[]` ve
  `stockDetail`; hazır olayına yanıt olarak ve her yeniden okumada), `wh:view-select` (sayfa → sahne: tablodan seçilen göz kimliği),
  `wh:view-scene-select` (sahne → sayfa: tıklanan göz kimliği). Olay adları CT önerisidir, kesin adlar DL-3 kabulünde. Sahne yüklenmezse
  `wh:view-scene-ready` hiç gelmez ve sayfa yalnız tabloyla çalışır (AC-26). Modül betiği ve importmap yalnız izinli ve WebGL'li
  istemcide yüklenir.
- **Eşleme saf fonksiyondur** (`layout-rules.js`, IIFE + `module.exports` — `OutboundShipments/rules.js` deseni): `placed[]` → örnek
  dizisi (`instanceId` → göz kimliği) ve dönüşüm matrisleri. Koridor sırası §8.1; raf X ekseninde, seviye Y'de, pozisyon rafın içinde X'te;
  aralık sabitleri görseldir (fiziksel ölçü yok — lejantta "şematik, ölçekli değil"). **Koridor yüzü:** v1'de her koridor tek sıra
  raf olarak, aynı yöne bakar (sahip kararı AA-18; K-5 kapandı); tek / çift raf karşılıklı dizilimi v1'de yoktur.
- **Performans kuralları:** gözler için **tek `InstancedMesh`** (durum rengi örnek rengiyle); **istek üzerine çizim** — sürekli
  `requestAnimationFrame` döngüsü yok, yalnız kamera hareketi, seçim, boyut değişimi bir kare ister (birleştirilmiş); **raycast yalnız
  tıklamada** (sürüklemeden ayırt edilir), üzerine gelmede yok. Yerleşimsiz gözler sahnede yoktur.
- **Renk tek başına anlam taşımaz:** boş / dolu / pasif / seçili lejantta metinle; seçili göz renk dışı bir vurguyla (çerçeve / ölçek) da
  ayrılır. Renk kontrastı ölçülmedi (DL-3 canlı turunda ölçülür).

### 8.6 Erişilebilirlik ve düşüş

- **Tablo, sahnenin erişilebilir eşdeğeridir:** aynı veriyi taşır (kod, koridor, raf, seviye, poz, durum metni, dolu / boş; `stockDetail: true`
  iken ayrıca SKU / lot sayısı, miktar); sahnesiz de tam çalışır. Tablo satırından seçim sahnede aynı gözü vurgular, sahnede seçim tabloda satırı vurgular ve paneli açar (DL-3 / DL-4).
- **WebGL yoksa** (`webgl2` / `webgl` bağlamı alınamaz) ya da modül yüklenemezse: sahne alanı yerine kısa açıklama, tablo varsayılan görünüm;
  hata yok, yeniden deneme döngüsü yok.
- **Klavye:** sahnenin klavye yolu tablodur (DataTable v2 klavyesi); "Sahne / Tablo" geçişi ortak kısayol katmanına kaydedilir
  (`DitenShortcuts.register`; sayfa kendi `keydown` dinleyicisini yazmaz — `.antigravity/rules/page-help-and-keyboard.md:23`). Tuvalde ok
  tuşuyla gezinme v1'de yok (K-12).
- **`aria-live="polite"`** bölge: yükleme özeti ("N göz, M dolu, K yerleşimsiz") ve seçim ("Göz A-01-02-03: dolu, 3 SKU"; izinsiz
  kullanıcıda "Göz A-01-02-03: dolu").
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
| Uç süresi p50 / p95 (soğuk + sıcak) | InventoryService testi gerçek replica set'le; fikstür `PlanBulkBins` ile 1 000 / 5 000 / 10 000 / 50 000 göz, gözlerin ~%30'unda bakiye | 4 boyut × `stockDetail` açık / kapalı; tek sorgu planı (`LocationId ∈ ağaç` — §8.2 adım 7; plan B karşılaştırması r4 F-2'de çıkarıldı); ağaç kimlik listesi (`$nin`) boyutu kayda yazılır | DL-1 |
| Sorgu planı | `explain("executionStats")` — kullanılan indeks adları, okunan belge / anahtar sayısı | aynı | DL-1 |
| Yanıt boyutu | ham bayt; Gateway ve Web üzerinden sıkıştırılmış bayt (sıkıştırmanın açık olup olmadığı **ölçülmedi**) | aynı | DL-1 / DL-2 |
| Web proxy + tablo çizimi | DL-2 canlı tur; DataTable v2 istemci modunda ilk çizim ve süzme süresi (50k ancak `MaxBins` test için yükseltilirse) | 1k / 5k / 10k / 50k | DL-2 |
| Sahne | ilk görüntüye süre, kamera döndürmede kare süresi, boşta kare sayısı = 0 (istek üzerine çizim), tıklama → seçim gecikmesi, tarayıcı belleği | 1k / 10k / 50k; ölçüm makinesi ve tarayıcı kayda yazılır | DL-3 |

Sonuca göre K-4 (`MaxBins` = `data_mode_max_rows`, bölge seçimi zorunluluğu eşiği) kesinleşir. Geçici değer 5 000'dir (F-2); ölçüm
daha yüksek bir boyutta hedefi karşılarsa eşik yükselir, 5 000'de bile karşılanmazsa düşer — her iki yön de paket revizyonudur.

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
├── index.js                    (IIFE — veri, tablo, yerleşimsiz, panel, sahne olayları: CustomEvent, genel nesne yok)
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
  `scene.module.js` ESM'dir (Three.js r160+ yalnız ESM dağıtılıyor — tasarım notu; tek sürüm seçilince ölçülür, AA-19). importmap sayfanın
  `Scripts` bölümündedir (`_LayoutTenantShell.cshtml:700`); kabukta importmap ya da modül betiği yok (bu HEAD'de `grep` 0) — modül
  yüklemeden önce tek importmap. Web'de `.cs` içinde `Content-Security-Policy` başlığı bulunmadı (`grep` 0); başka katmanda CSP olup olmadığı
  ölçülmedi. **Köprü genel nesne değildir (CT kararı, r3 F-5):** IIFE `index.js` ile ESM `scene.module.js` yalnız sayfa kök elemanındaki
  `CustomEvent`'lerle (`wh:view-*`, §8.5) konuşur; ikisi de `window`'a yeni ad yazmaz. ESM istisnası yalnız modül biçimidir; genel kapsamı
  kirletme yasağını (`frontend-js-standard.md:25`) gevşetmez (AC-26, S-FU02-42).
- **G-FU02-04 — `client` kipi ve "öneri ≤ 200" sapması (F-2).** `module-pack-standard.md` (`data_mode` satırı) `client` kipini
  "tasarımda sınırlı küme, öneri ≤ 200" diye tanımlar; `frontend-datatable-template.md` (Veri modeli tablosu) Golden Slim'i
  `data_mode_max_rows: 200` ile verir. Bu ekran **sınırlı küme** ölçütünü karşılar (üst sınır sunucuda zorlanır: `MaxBins` üstünde
  `requiresScope: true`, gözler hiç dönmez — sessiz kesme yok, `counts.bins` her zaman gerçek sayı), ama **200 önerisini bilinçli olarak
  aşar**: `data_mode_max_rows` = `MaxBins` = **5 000, geçici** (DL-1 / DL-2 ölçümüne kadar; K-4). Gerekçe: 200 göz, küçük bir deponun bile
  altındadır (ör. 10 koridor × 10 raf × 5 seviye × 4 poz = 2 000), görünümü neredeyse her zaman bölge seçimine zorlar; r1'in 50 000'i ise
  ölçülmemiş ve yüksekti. 5 000, ölçüm noktaları 1k ile 10k arasındadır ve kendisi de ölçülür (§8.7).
  **Server kipi değerlendirildi, seçilmedi:** (1) sahne bütün gözleri tek anlık görüntüde ister; sayfalı bir tablo başka bir anı okur ve
  "tablo = sahnenin erişilebilir eşdeğeri" sözleşmesini (§8.6) bozar; (2) sayfalı ikinci bir uç, WMS-BUNDLE'a ikinci yol + `orderBy` beyaz
  listesi demektir — O-8'in "depo başına tek toplu uç" kararına aykırı; (3) üst sınır zaten sunucuda zorlanıyor. Ölçüm 5 000'de istemci
  çizimini karşılamazsa önce eşik düşer; server kipi ancak paket revizyonu ve sahip kararıyla gelir.
  "Yeni" düğmesi, BulkActionBar, satır eylem menüsü yok; URL'de `pageSize=` yok; dışa aktarma `DtDefaults.exportButtons` standardıyla
  (yalnız görünen veri; izinsiz kullanıcıda miktar sütunları yok, dışa aktarımda da yok — sütun kümesi `stockDetail`'e bağlı, AC-19,
  S-FU02-37).

**Yeni resx anahtarları (öneri; kesin liste dilim kabulünde):** `WarehouseViewTitle`, `Filter.*` (depo, bölge, pasifleri göster, "depolar
okunamadı"), `Counts.*`, `Status.*` (boş, dolu, pasif), `Table.*` (sütunlar, boş durum, `QtyNotSummedSkus` "{0} SKU", `QtyNotSummedUoms` "{0} birim" —
r3 F-1), `Unplaced.*` ("Bu gözlerin kodu
{AISLE}-{RAF}-{SEVİYE}-{POZ} biçiminde değil; sahnede gösterilmez", "Göz olmayan düğümde stok", "Depo ağacı dışında stok satırı: {0}" (yalnız `stockDetail: true`), "Depo ağacı dışında stok var"
(`hasStockOutsideTree`, izinsiz kullanıcı — r3 F-2)),
`RequiresScope` ("Bu depoda {0} göz var; görüntülemek için bir bölge seçin"), `RequiresScopeZone` (F-8 — §8.2 adım 4 metni),
`WarehouseInactive` ("Bu depo pasif"), `ScopeInactive` ("Bu bölge pasif"), `Scene.*` (lejant, "şematik, ölçekli değil", WebGL yok metni,
"Sahne / Tablo"), `Live.*` (duyurular), `Panel.*` (DL-4: başlık, sütunlar, "Ad okunamadı", "çözülemedi", `Panel.Truncated` "toplam {0}; ilk 200 gösteriliyor" ({0} = `OnHand ≠ 0`
satır sayısı), `Panel.MoreExists` "İlk 200 satır gösteriliyor; daha fazlası var", `Panel.ScanLimit` "İlk 1 000 bakiye satırı okundu; daha
fazlası olabilir", `Panel.StockLedgerLink` "Stok Defteri'nde gör" — r4 F-1),
`Shortcuts.*` (kısayol açıklaması), `Company*` (şirket seçici — emsal). Kiracı modülü → **7 dil**; bir dil eksikse dilim bitmemiştir.

## 12. Validation Rules

Kullanıcı formu yok; doğrulanan, uç ve proxy girdileridir.

| Girdi | Required | Kural | Yer | Hata |
|---|---|---|---|---|
| `warehouseId` | Evet | UUID | `GetWarehouseLayoutViewValidator` | 400 `INVALID_REQUEST` |
| `warehouseId` | — | kapsamda var + `Type = Warehouse` + silinmemiş + `Status ≠ Archived` (CT önerisi, F-7) | işleyici (okuyucu) | 404 `UNKNOWN_LOCATION` |
| `zoneId` | Hayır | UUID | doğrulayıcı | 400 `INVALID_REQUEST` |
| `zoneId` | — | kapsamda var + `AncestorIds ∋ warehouseId` + `Type ∈ {Zone, StorageLocation}` + `Status ≠ Archived` | işleyici | 404 `UNKNOWN_LOCATION` |
| `inventory.stock.read` (token iddiası) | — | parametre değildir; yalnız token'dan okunur (§8.2 adım 0) | denetleyici | — (yoksa `stockDetail: false`) |
| `includeInactive` | Hayır | `true` / `false` (büyük / küçük harf kuralı var olan WMS okuma uçlarıyla aynı — geliştiricinin ilk ölçümü) | doğrulayıcı | 400 `INVALID_REQUEST` |
| `tenantId` / `legalEntityId` (ve `tenant_id` / `legal_entity_id`, büyük / küçük harf duyarsız) sorguda | — | **yasak** — WMS-BUNDLE kural 2 (`wms-bundle.openapi.yaml:14-16`); kapsam yalnız token + `X-Legal-Entity-Id`'den (CT kararı, r4 F-5) | ortak kapsam ara katmanı (`InventoryScopeResolutionMiddleware.cs:51`, `:105-110`) — işleyiciye ulaşmaz | 400 `INVALID_REQUEST` |
| `X-Legal-Entity-Id` başlığı | — | token'da `legal_entity_id` varsa ona eşit; yoksa zorunlu ve MDM'ye göre çağıranın kiracısının etkin şirketi (W-0173-02) | aynı ara katman (`:115-120`, `:139-144`, `:172-179`) | başlık ≠ token ya da üyelik reddi → 403 `CROSS_LE_FORBIDDEN`; claim'siz token'da başlık yok → 403 (kodsuz, "şirket seçin") |
| Bilinmeyen sorgu parametresi | — | yok sayılır (var olan WMS GET uçlarının davranışı — ölçülecek). **İstisna:** yukarıdaki kapsam anahtarları yok sayılmaz, 400'dür (CT kararı, r4 F-5) | — | — |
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
| Depo `Archived` | 404 `UNKNOWN_LOCATION` (CT önerisi, F-7) (AC-41) |
| Depo `Inactive` (doğrudan kimlikle) | 200, `warehouse.status = Inactive`, ekranda "Bu depo pasif" uyarısı (CT önerisi, F-7) (AC-41) |
| Başka kiracının / şirketin bakiye satırı depo ağacındaki bir göze ya da `WarehouseId = depo`'ya işaret ediyor | doluluğa, `occ`'a ve `stockOutsideTree`'ye katılmaz (AC-40) |
| `zoneId` başka deponun bölgesi / Bin / Warehouse | 404 `UNKNOWN_LOCATION` (AC-7) |
| Eksik / bozuk parametre | 400 `INVALID_REQUEST` (AC-8) |
| Sorguda `tenantId` / `legalEntityId` (ya da `tenant_id` / `legal_entity_id`) | 400 `INVALID_REQUEST`; okuyucu çağrılmaz (WMS-BUNDLE kural 2; CT kararı, r4 F-5) (AC-8) |
| `X-Legal-Entity-Id` token'daki şirketten farklı / MDM üyeliği reddediyor | 403 `CROSS_LE_FORBIDDEN`; okuyucu çağrılmaz (kural 2; başka şirketin **kaydı** ise 404 kalır) (AC-8) |
| Paylaşılan / tarayıcı önbelleği | yanıt `Cache-Control: no-store`; izinli kullanıcının `occ`'lu yanıtı başka bir çağırana önbellekten dönemez (CT kararı, r4 F-8) (AC-42, AC-43) |
| Şirket seçilmemiş (token şirketsiz, seçim yok) | sayfada şirket seçici uyarısı; proxy Gateway'e gitmez (emsal `WarehouseIntegrationController.cs:64`) (AC-18) |
| Göz sayısı eşik üstü | 200 `requiresScope: true`; `counts` yalnız `bins` (`occupied`, `empty`, ağaç dışı stok üyeleri yok — CT kararı, r3 F-3); ekranda bölge seçimi istenir, kısmi çizim yok (AC-9, AC-21) |
| Seçili bölgede de göz sayısı eşik üstü | 200 `requiresScope: true` + `scope` dolu; ekranda ayrı metin (`RequiresScopeZone`: daha dar bölge ya da Lokasyonlar ekranı), kısmi çizim yok (AC-21, F-8) |
| Göz kodunun sonunda satır sonu / boşluk | yerleşimsiz (AC-2, F-1) |
| Biçime uymayan gözler | `unplaced[]`'te, sayı belirgin; sahnede yok (AC-3, AC-20) |
| Depo boş (göz yok) | 200, sayılar 0, "Bu depoda göz yok" (AC-3) |
| Eşzamanlı yazma (okuma sırasında putaway / sayım) | tutarlılık garantisi yok, `asOf` gösterilir; yenile düğmesi yeniden okur (salt okunur — concurrency çatışması yok) (AC-14) |
| Mongo erişilemez / zaman aşımı | 503 / 500 servis standardıyla; Web genel hata metni, yalnız durum + kod + korelasyon günlükte (AC-12) |
| WebGL yok / modül yüklenemedi | tablo varsayılan, açıklama metni, hata yok (AC-29) |
| Uç — çağıranda `inventory.stock.read` yok | 200; `stockDetail: false`; hiçbir düğümde `occ` yok (miktar, SKU, lot, satır, birim sayısı dönmez — sunucu tarafında); depo kapsamında `counts.stockOutsideTree` yok, yalnız `hasStockOutsideTree` (CT kararı, r3 F-2); tabloda SKU / lot / miktar sütunları çizilmez; yalnız dolu / boş (AA-17) (AC-39) |
| Gözde iki SKU, tek birim (anahtarlı) | `occ.skus = 2`, `qty` yok; tabloda "2 SKU", toplam yok (CT kararı, r3 F-1) (AC-4, AC-39) |
| Panel — `inventory.stock.read` yok | yalnız göz bilgisi ve dolu / boş; stok satırları bölümü çizilmez, balance çağrılmaz (AC-34) |
| Panel — `trace.lots.read` yok | lot hücresi "çözülemedi", TRACE çağrılmaz (AC-35) |
| Panel — ürün ana verisi okunamadı | "Ad okunamadı", GUID gösterilmez (AC-33) |
| Panel — göz silinmiş / başka şirkete ait | balance boş ya da 404 → "Bu göz okunamadı" (AC-33) |
| Panel — gözde çok sayıda `OnHand = 0` satırı (ilk sayfa tümüyle sıfır) | sıfır satırlar gösterilmez ve N'e girmez; proxy sonraki sayfaları okur (en çok 5); gerçek satırlar kaybolmaz; sınır dolarsa `Panel.ScanLimit` / `Panel.MoreExists` + Stok Defteri bağlantısı (CT kararı, r4 F-1) (AC-37) |

## 14. Authorization Convention

- **Yeni anahtar: `warehouse.layout-view.read`** (O-7) — PKS-001 dilbilgisine uyar (üç kesim, küçük harf, kesim içi tire; eylem Tier 1
  `read`). `warehouse.*` ad alanı MOD-0178'indir (`.antigravity/rules/permission-key-standard.md` §4 tablosu, `warehouse.*` satırı); anahtar
  adlı alt ad alanlarından (`warehouse.waves.*`, `warehouse.barcode.*`, `warehouse.third-party-logistics.*`) hiçbirinde değildir → **PKS-001'e
  yeni satır gerekmez**, `.antigravity` değişmez (doğrulandı: §4 tablosu ve istisna cümlesi bu HEAD'de okundu).
- Politika: `[Authorize]` + `[HasPermission(WarehousePermissions.LayoutViewRead)]` (`AuthorizationGuardTests` her eylemi ölçer). Aktör
  `tenant_user`; servis-servis token'ı yok.
- **Stok ayrıntısı `inventory.stock.read` ile (AA-17):** uç kendi anahtarıyla (`warehouse.layout-view.read`) yalnız dolu / boş döner;
  miktar, SKU ve lot sayısı (`occ`) ve ağaç dışı stok satır sayısı (`counts.stockOutsideTree`) yalnız token'da `inventory.stock.read`
  varsa üretilir; izinsiz kullanıcı ağaç dışı stok için yalnız `hasStockOutsideTree` alır (r3 F-2). Denetim denetleyicide, `PermissionAuthorizationHandler`
  ile aynı iddia testiyle (`TraceController.cs:178-180` emsali); bir sorgu parametresi bunu açamaz (§8.2 adım 0, AC-39).
- **Önbellek (CT kararı, r4 F-8):** yanıt çağıranın iznine göre değiştiği için servis ucu ve Web proxy JSON eylemleri
  `Cache-Control: no-store` yazar (AC-42, AC-43); Gateway rotasında `CacheOptions` yoktur (`ocelot.json:1153-1170`); başlığın Gateway'den
  geçtiği AC-15 canlı turunda ölçülür (ölçülmedi — §19.2 G-27).
- **Panel alt çağrıları kendi anahtarlarıyla:** `inventory.stock.read` (balance), `trace.lots.read` (lot no), ürün ana verisi okuma anahtarı
  (adlar). Manifest yalnız `warehouse.*` bildirir; dış anahtarlar bildirilmez (ebeveyn §14.1, `ManifestNamespaceOwnershipTests`).
- Web: sayfa ve her proxy eylemi anahtarı sunucuda yeniden ister (`_permissions.Has` — emsal `WarehouseIntegrationController.cs:43`, `:50`);
  panel eylemi `inventory.stock.read` yoksa balance'ı çağırmaz.
- Manifest: DL-1'de `ApiPermissions` (Tenant) — sayfasız ilk dilim emsali; DL-2'de `WAREHOUSEVIEW` sayfasının `RequiredPermission`'ı olur,
  `ApiPermissions` yeniden boşalır (`WarehouseRegistrationTests.cs:100` bunu sabitler). Sayfada eylem yok (salt okunur; S3 emsali).
- **Rol dağılımı (K-6, XMC-001 Auth):** CT önerisi — Admin, Viewer, `WarehouseSupervisor`, `ShippingPlanner`, `WarehouseOperator` alır
  (yanıt kişisel veri taşımaz, stok miktarı da yalnız `inventory.stock.read` sahibine döner — AA-17; Q-10a'nın Viewer dışlaması bu anahtara
  uygulanmaz). Bugünkü eşitlemede Viewer modülün okuma anahtarlarını
  alır (ebeveyn §14.2'nin ölçümü, `EntitlementPermissionSyncService`); FU31 hibe profilinin davranışı ölçülmedi.

## 15. Gateway / API Routing Decision

- **Gateway değişikliği gereksiz; `ocelot.json`'a dokunulmaz (O-8).** `/api/warehouse/{everything}` → `localhost:5067`, GET dahil
  (`gateway/Diten.ApiGateway/ocelot.json:1153-1170`). DL-1'in ilk adımı canlı ölçümdür: Gateway 5000 üzerinden `GET /api/warehouse/layout-view`
  çağrısı servise ulaşır (izinsiz 403, izinli 200) ve `git diff -- gateway/` boştur (AC-15).
- Rota kapsama testi (`gateway/Diten.ApiGateway.Tests/Mod0178WarehouseRouteTests.cs`) yeni yolu satır olarak isteyebilir — isteğe bağlı
  integration-agent görevi (INT-FU02-01); bu paket yazmaz.
- **WMS-BUNDLE:** yeni yol + `x-permission: warehouse.layout-view.read` + yanıt şeması eklemeli yeni sürümde (CT tek yazıcı adımı).
  **Sürüm numarası (K-2, CT önerisi):** bir sonraki **boş** eklemeli sürüm. 1.3.0 adımının CT kararı 1.4.0'ı MVP-6 Item adımına ayırmış
  (`wms-bundle.openapi.yaml:107-109`, §19.2 G-20) ve sürümler dondurulma sırasıyla numaralanır; bu FU'nun adımı Item adımıyla çakışırsa
  sıra **CT'nin dondurma sırasıdır** (önce dondurulan küçük numarayı alır; ayrılmış numara kaymaz, karar changelog'a yazılır). Numara
  DL-1 kabulünden önce CT adımında yazılır; `stockDetail`, `occupied`, `hasStockOutsideTree`, koşullu `counts` üyeleri (r3 F-2, F-3) ve `Quantity` tipli `qty` (yalnız `skus = 1` ve
  `uoms = 1` — r3 F-1) şemaya girer. Var olan hiçbir yol, şema,
  zorunlu liste, durum kodu değişmez; additive bekçisi yeşil kalır.
- **CT sözleşme adımı notu — WMS-BUNDLE kural 7 (CT kararı, r4 F-6).** Kural 7 "bu sözleşme stok bakiyesi tutmaz ve stok değiştirmez" der
  (`wms-bundle.openapi.yaml:30-31`). `/layout-view` bu kuralla çelişmez: bakiye tutmaz, yazmaz, stok değiştirmez; INVENTORY'nin
  `inventory_balances` projeksiyonunun **salt okunur izdüşümünü** döner (dolu / boş, `occ` sayıları, tek SKU + tek birimde `OnHand`
  toplamı). **Bakiyenin sahibi INVENTORY'dir** (MOD-0173); bakiyenin sözleşmesi `/api/inventory/balance`'tır. CT sözleşme adımı bu
  açıklamayı yeni sürümün changelog'una yazar (kural 7'nin okunuşu; kural metni değişmez — eklemeli sürüm) (AC-12).

## 16. Acceptance Criteria

Her bekçi maddesi **üretim koduna karşı** ölçülür ve adlı sabotaj kanıtı ister: ilgili üretim satırı geçici bozulur, test kırmızıya döner,
bozma geri alınır. Sabotaj kimlikleri `S-FU02-n` biçimindedir ve ardışıktır (S-FU02-1…64, §24; r3 eki 37…42, r4 eki 43…64). Sabotaj almayan zorunlu maddeler
(ölçüm, canlı tur, kayıt, var olan bekçiye bağlı işlev) gerekçesiyle §24'te listelidir.

- [ ] AC-1 (zorunlu) — DL-1: `GET /api/warehouse/layout-view` yalnız GET'tir ve `[HasPermission("warehouse.layout-view.read")]` taşır; anahtarsız kullanıcı 403 alır, okuyucu çağrılmaz. Anahtar `WarehousePermissions.Implemented`'tadır ve DL-1'de manifest `ApiPermissions`'ında (Tenant) bildirilir. Sabotaj **S-FU02-1:** `[HasPermission]` kaldır → `AuthorizationGuardTests` kırmızı.
- [ ] AC-2 (zorunlu) — DL-1: `BinCodeLayout.TryParse` §8.1 düzenini katı uygular; `PlanBulkBins` ile üretilen her kod (harf koridor A–Z, hane koridor `1`–`12` ve `001`–`003`, raf / seviye / poz 01–99 sınırları) ayrışır ve yeniden biçimlenen kod bayt-eşittir; ret tablosu (`A-1-01-01`, `A-00-01-01`, `a-01-01-01`, `AB-01-01-01`, `1234-01-01-01`, `A-01-01-01-01`, ` A-01-01-01`, `"A-01-01-01\n"` (sonda satır sonu), `"A-01-01-01\r\n"`, `"A-01-01-01 "` (sonda boşluk), `WH2-A-01-01-01`, `A-01-01-100`) yerleşimsizdir; düzen `\A…\z` çapalıdır. Sabotaj **S-FU02-2:** raf kesimini `[0-9]{1,2}` yap ya da `00`'a izin ver → ret tablosu kırmızı; **S-FU02-3:** son çapayı `\z` yerine `$` yap → `"A-01-01-01\n"` satırı kırmızı.
- [ ] AC-3 (zorunlu) — DL-1: uç kapsamdaki gözleri `placed[]` (§8.1 sırasıyla, `aisle / rack / level / position` dolu) ve `unplaced[]` (kod sıralı) olarak döner; `requiresScope: false` yanıtında `counts.bins = placed + unplaced`, `occupied + empty = bins` (`requiresScope: true` için AC-9); göz yoksa 200 ve sayılar 0. Sabotaj **S-FU02-4:** sıralamada hane koridorları ordinal (dize) sırala → `10` / `9` sıra testi kırmızı.
- [ ] AC-4 (zorunlu) — DL-1: doluluk `OnHand ≠ 0` satırlarından, `LocationId` ile toplanır; her stok durumu sayılır; `OnHand = 0` satırı gözü dolu yapmaz; `occ.rows / skus / lots / uoms` fikstürle birebir; `qty` yalnız `skus = 1` **ve** `uoms = 1` iken vardır ve toplamdır; fikstürde tek SKU / iki birim gözünde ve **iki SKU / tek birim** gözünde `qty` yoktur (CT kararı, r3 F-1 — WMS-BUNDLE kural 10). Doluluk `LocationId ∈ ağaç` ile tanımlıdır (CT kararı, r4 F-2): fikstürde `LocationId`'si ağaçtaki bir gözde olup `WarehouseId`'si **boş** olan satır ve `WarehouseId`'si **başka depo** olan satır o gözü doldurur ve ağaç dışı stoka girmez. Sabotaj **S-FU02-5:** `OnHand ≠ 0` süzgecini kaldır → sıfır satırlı göz testi kırmızı; **S-FU02-6:** `uoms = 1` koşulunu kaldır → iki birim testi kırmızı; **S-FU02-38:** `skus = 1` koşulunu kaldır → iki SKU / tek birim testi kırmızı (r3 F-1); **S-FU02-56:** doluluk `$match`'inde `LocationId ∈ ağaç` yerine `WarehouseId = depo` (plan B) kullan → `WarehouseId`'si boş / başka depo satırlı göz boş görünür, test kırmızı (r4 F-2).
- [ ] AC-5 (zorunlu) — DL-1: kapsam altındaki göz olmayan stoklu düğümler (stoklanabilir `StorageLocation`, depo düğümünün kendisi) `stockOnNonBin[]`'de; depo kapsamında `WarehouseId = depo` olup `LocationId`'si ağaç dışında ya da boş olan satırlar anahtarlı yanıtta `counts.stockOutsideTree`'de sayılır ve `hasStockOutsideTree` = sayı > 0'dır (anahtarsız yanıt AC-39); bölge kapsamında ikisi de yoktur. **Ağaç** = depo + silinmemiş tüm alt ağaç, durumdan bağımsız (CT kararı, r4 F-3): fikstürde bir **Inactive** ve bir **Archived** gözde `OnHand ≠ 0` satırı vardır; ikisi de ağaç dışı stoka girmez (`counts.stockOutsideTree`'yi artırmaz; ağaç dışı başka satır yokken `hasStockOutsideTree: false`); `includeInactive=true` iken Inactive göz dolu görünür, Archived göz hiç görünmez. Sabotaj **S-FU02-7:** `stockOutsideTree` sayımından `LocationId ∉ ağaç` koşulunu kaldır → ağaç içi satırlar da sayılır, sayı testi kırmızı; **S-FU02-46:** ağaç dışı stok kolunu bölge kapsamında da koş (`zoneId` dalını kaldır) → "bölge kapsamında `counts.stockOutsideTree` / `hasStockOutsideTree` yok" testi kırmızı (r4 F-7); **S-FU02-57:** ağaç kimlik okumasına durum süzgeci ekle (`Status ∈ S` ya da `Status ≠ Archived`) → Inactive / Archived gözdeki stok ağaç dışı sayılır, fikstür testi kırmızı (r4 F-3).
- [ ] AC-6 (zorunlu) — DL-1: varsayılan yalnız `Active` gözler; `includeInactive=true` `Inactive`'i ekler; `Archived` ve silinmiş göz hiçbir koşulda gelmez. Sabotaj **S-FU02-8:** durum süzgecini kaldır → arşiv gözü testi kırmızı.
- [ ] AC-7 (zorunlu) — DL-1: başka kiracının, aynı kiracının başka şirketinin, var olmayan, `Type ≠ Warehouse` depo kimliği 404 `UNKNOWN_LOCATION`; depo altında olmayan ya da `Zone` / `StorageLocation` olmayan `zoneId` 404; 404 gövdesi düğüm adı / kodu taşımaz; başka şirketin gözü ve bakiyesi hiçbir yanıtta görünmez. Sabotaj **S-FU02-9:** okuyucunun Location `Scope()`'undan `LegalEntityId` (ayrıca `TenantId`) eşitliğini kaldır → kiracı / şirket testi kırmızı; **S-FU02-10:** `Type = Warehouse` denetimini kaldır → Zone kimliği testi kırmızı; **S-FU02-43:** bölge okumasından `AncestorIds ∋ warehouseId` koşulunu kaldır → "başka deponun bölgesi 404" testi kırmızı; **S-FU02-44:** bölge okumasından `Type ∈ {Zone, StorageLocation}` koşulunu kaldır → "Bin / Warehouse kimliği `zoneId` olarak 404" testi kırmızı (r4 F-7). (Bakiye kolunun kapsamı AC-40'tadır.)
- [ ] AC-8 (zorunlu) — DL-1: `warehouseId` yok / UUID değil, `zoneId` UUID değil, `includeInactive` `true` / `false` değil → 400 `INVALID_REQUEST`, okuyucu çağrılmaz. **WMS-BUNDLE kural 2 (CT kararı, r4 F-5):** sorguda `tenantId` ya da `legalEntityId` (ayrıca `tenant_id` / `legal_entity_id`, büyük / küçük harf duyarsız) → 400 `INVALID_REQUEST`, okuyucu çağrılmaz (bilinmeyen parametre kuralının istisnası); token'ında `legal_entity_id` olan çağıranın `X-Legal-Entity-Id`'si ondan farklıysa → 403 `CROSS_LE_FORBIDDEN`, okuyucu çağrılmaz. Davranış ortak kapsam ara katmanındandır (yeni kod yok — §19.2 G-24); testler yeni yol `/api/warehouse/layout-view` üzerinden koşar (emsal `WarehouseLocationRoleAccessTests.cs:156-166`, `PutawayAccessAuditTests.cs:104-106`). Sabotaj **S-FU02-11:** doğrulayıcıdan `warehouseId` UUID kuralını kaldır → "bozuk kimlik 400, okuyucu çağrı sayacı 0" testi kırmızı; **S-FU02-59:** ara katmanın `ForbiddenQueryKeys` listesinden (`InventoryScopeResolutionMiddleware.cs:51`) `legalEntityId`'yi çıkar → layout-view "sorguda `legalEntityId` → 400" testi kırmızı; **S-FU02-60:** başlık ≠ token denetimini (`:115`) her zaman eşit say → layout-view "başlık ≠ token → 403 `CROSS_LE_FORBIDDEN`" testi kırmızı. S-FU02-59 / -60 ortak dosyada geçici bozmadır; dosya değişmez (MOD-0173'ün).
- [ ] AC-9 (zorunlu) — DL-1: kapsamdaki göz sayısı `MaxBins`'i aşınca 200 + `requiresScope: true`, `counts.bins` ve `scopes[]` dolu, `placed` / `unplaced` / `stockOnNonBin` boş ve göz / bakiye okuması yapılmaz (okuyucu çağrı sayacıyla); `MaxBins` seçenekten okunur. Bu yanıtta `counts` yalnız `bins` taşır: `counts.occupied`, `counts.empty`, `counts.stockOutsideTree` ve `hasStockOutsideTree` **üye olarak yoktur** — null değil (CT kararı, r3 F-3); `counts.placed` / `unplaced` / `stockOnNonBin` da yoktur (paket yazarının çıkarımı, onayda teyit). Sabotaj **S-FU02-12:** eşik denetimini kaldır → küçük `MaxBins`'li test kırmızı; **S-FU02-40:** `requiresScope` dalında `counts.occupied` / `counts.empty`'yi 0 olarak yaz → "eşik yanıtında üye yok" testi kırmızı (r3 F-3); **S-FU02-45:** `requiresScope` dalında `hasStockOutsideTree` (anahtarlıda ayrıca `counts.stockOutsideTree`) yaz → "eşik yanıtında ağaç dışı stok üyesi yok" testi kırmızı (r4 F-7).
- [ ] AC-10 (zorunlu) — DL-1: özellik hiçbir şey yazmaz: `WarehouseLayoutReads.cs` `.Find(` / `.Aggregate(` / `.CountDocuments` dışında Mongo çağrısı, `$out` / `$merge` aşaması içermez; `Features/WarehouseLayoutView/` altında `Commands` / komut türü yoktur; uç çağrısı yerel olay, merkezi denetim kaydı ve outbox satırı üretmez (sayaçla). Sabotaj **S-FU02-13:** okuyucuya bir `UpdateOneAsync` ekle → mimari test kırmızı.
- [ ] AC-11 (zorunlu) — DL-1: yanıt JSON `null` taşımaz; uygulanmayan üye (`scope`, `occ`, `qty`, `counts.stockOutsideTree`, `hasStockOutsideTree`, `requiresScope: true` yanıtında `counts`'un `bins` dışı üyeleri) yoktur; GUID'ler yalnız `id` / `parentId` üyelerindedir; tel tipleri §4.1 tablosundaki gibidir (`aisle` dize ve sıfır dolgusu korunur — `01` ≠ `1`; `rack` / `level` / `position` tam sayı; `qty` `Quantity` ondalık dizesi, JSON sayısı değil). Sabotaj **S-FU02-14:** `qty`'yi `decimal` olarak (JSON sayısı) yaz ya da yanıt yazıcısının null-atlama ayarını kaldır → tel tipi / "null yok" testi kırmızı; **S-FU02-52:** yanıt eşlemesinde `aisle`'ı tam sayıya çevir (ya da koridoru sayıdan yeniden biçimle) → fikstürdeki `01` ve `1` koridorları aynı değere düşer, "`aisle` dize, sıfır dolgusu korunur" testi kırmızı (r4 F-7).
- [ ] AC-12 (zorunlu) — DL-1: WMS-BUNDLE'ın CT adımıyla dondurulan eklemeli sürümü `/layout-view` yolunu `x-permission` ile ve yanıt şemasını taşır; `Every_served_warehouse_route_is_an_operation_with_its_permission_key` yeni sayıyla yeşil, sürümler arası additive testi yeşil; uç yanıtı sözleşme şemasıyla doğrulanır; sürümün changelog'u kural 7 açıklamasını taşır (yeni yol bakiyenin salt okunur izdüşümü, bakiye sahibi INVENTORY — CT kararı, r4 F-6; §15). Sabotaj **S-FU02-15:** yanıta şemada olmayan bir üye ekle → şema doğrulaması kırmızı.
- [ ] AC-13 (zorunlu) — DL-1: §8.7'nin DL-1 ölçümleri (1k / 10k / 50k; p50 / p95; `explain` indeks adları; yanıt baytı; ağaç kimlik listesi boyutu) tek sorgu planı (`LocationId ∈ ağaç`; plan B yok — r4 F-2) için kabul kaydına yazılmıştır. Ölçüm eşik değildir; eşik K-4'tür.
- [ ] AC-14 (zorunlu) — DL-1: `asOf` sunucunun okuma başlangıcıdır (UTC); yanıt aynı isteğin içinde tutarlıdır ama tek işlem değildir — bu, sözleşme açıklamasında ve ekran yardımında yazılıdır.
- [ ] AC-15 (zorunlu) — DL-1: dilim başında Gateway 5000 üzerinden `GET /api/warehouse/layout-view` canlı ölçülür (anahtarsız 403, anahtarlı 200) ve dilim boyunca `git diff -- gateway/` boştur.
- [ ] AC-16 (zorunlu) — DL-2: `/Warehouse/WarehouseView` sayfası `Layout = "_LayoutTenantShell"` AÇIKÇA taşır; manifestte `WAREHOUSEVIEW` sayfası (nav'da, Scope Tenant, `RequiredPermission = warehouse.layout-view.read`, eylemsiz) vardır ve anahtar `ApiPermissions`'tan çıkar; `Nav.Page.WAREHOUSEVIEW` 7 dilde. Sabotaj **S-FU02-16:** manifestte `WAREHOUSEVIEW` sayfasının `RequiredPermission`'ını başka bir `warehouse.*` anahtarına çevir → `WarehouseRegistrationTests` kırmızı.
- [ ] AC-17 (zorunlu) — DL-2: anahtarsız kullanıcıya sayfa yalnız `_AccessDenied` çizer (başlık, seçici, tablo, sahne alanı, importmap, `<script type="module">` yok; yönlendirme yok); `warehouses` ve `api/layout` proxy eylemleri anahtarsız 403 döner ve Gateway'i çağırmaz. Sabotaj **S-FU02-17:** görünümdeki `Perms.Has` dalını sil → görünüm testi kırmızı; **S-FU02-18:** proxy'deki anahtar denetimini sil → proxy testi (sahte HTTP işleyicisi çağrılmadı) kırmızı.
- [ ] AC-18 (zorunlu) — DL-2: şirket seçici (W-0173-02) çalışır; depo seçici `LocationPickerSource.ActiveWarehousesAsync`'ten dolar; okunamazsa "depolar okunamadı" yazar ve sabit liste yoktur; bölge seçici yanıttaki `scopes[]`'ten (göz sayısıyla) dolar; "pasifleri göster" `includeInactive`'i yollar. **`scopes[].bins` alt ağaç sayısıdır (CT kararı, r3 F-4):** fikstürde bir `StorageLocation` altında hem doğrudan göz hem göz taşıyan bir `Zone` vardır; StorageLocation'ın `bins`'i iki kümeyi birlikte sayar, Zone'unki yalnız kendi gözlerini; ikisi de o düğüm `zoneId` olarak seçildiğinde uç yanıtındaki `counts.bins`'e eşittir ve seçici bu sayıyı gösterir. Sayı kuralı sunucudadır; fikstürün servis satırı DL-1 servis testinde koşar. Sabotaj **S-FU02-41:** alt ağaç sayımını `ParentId` gruplamasına çevir → StorageLocation yalnız doğrudan gözlerini sayar, fikstür testi kırmızı.
- [ ] AC-19 (zorunlu) — DL-2: tablo `data-dt-standard="v2"` ve `data-dt-data-mode="client"` taşır, `DtDefaults.create` ile kurulur; URL'de `pageSize=` yoktur; sütunlar kod, koridor, raf, seviye, poz, durum (metin), dolu / boş ve **yalnız `stockDetail: true` iken** SKU sayısı, lot sayısı, miktar (toplam yalnız `qty` varken; yoksa "N SKU" / "N birim" — r3 F-1); koridor ve durum süzgeci çalışır; GUID görünmez; `verify_datatable_page.py . --area Warehouse --module WarehouseView --format gaps` koşar ve her sapma sahibine sorulur (BL-440) — `data_mode_max_rows` > 200 sapması G-FU02-04'te adıyla kabul edilmiştir. Tablo ve dışa aktarım sütun kümesi tek bir saf kuraldan (`layout-rules.js`, `stockDetail` girdili) gelir; `stockDetail: false` iken SKU / lot / miktar sütunu ne tabloda ne dışa aktarımda vardır (`verify_datatable_page.py` bunu ölçmez — CT kararı, r3 F-6). Sabotaj **S-FU02-37:** sütun kümesini `stockDetail`'den kopar (stok sütunlarını hep ekle) → "`stockDetail: false` iken stok sütunu ve dışa aktarım sütunu yok" vitest'i kırmızı.
- [ ] AC-20 (zorunlu) — DL-2: yerleşimsiz göz sayısı sıfırdan büyükse sayfa üstünde sayıyla belirgin uyarı ve `_Unplaced` listesi (kod, durum, doluluk) çizilir; `stockOnNonBin` ve ağaç dışı stok ayrı satırlarla gösterilir (anahtarlıda sayıyla, anahtarsızda yalnız "Depo ağacı dışında stok var" — `hasStockOutsideTree`, r3 F-2); yerleşimsiz gözler tabloda "yerleşimsiz" durumuyla da yer alır. Sabotaj **S-FU02-19:** `layout-rules.js`'te tablo satırlarına `unplaced[]`'i katmayı kaldır → "yerleşimsiz göz tabloda" vitest'i kırmızı; **S-FU02-51:** `layout-rules.js`'te ağaç dışı stok metninin seçimini `stockDetail`'den kopar (anahtarsızda da sayılı metin seçilir) → "anahtarsızda yalnız 'Depo ağacı dışında stok var', sayı yok; anahtarlıda sayı" vitest'i kırmızı (r4 F-7).
- [ ] AC-21 (zorunlu) — DL-2: `requiresScope: true` yanıtında ekran göz sayısını ve "bir bölge seçin" metnini (`RequiresScope`) gösterir, tablo ve sahne çizilmez; bölge seçilince yeniden okur.
  - Bölge kapsamında (`scope` dolu) `requiresScope: true` gelirse ekran **ayrı** metni (`RequiresScopeZone`: daha dar bölge ya da Lokasyonlar ekranı) gösterir; tablo ve sahne çizilmez (F-8).
  - Sabotaj **S-FU02-20:** `index.js`'te `requiresScope` dalını kaldır → "eşik üstünde tablo / sahne çizilmez" vitest'i kırmızı (iki kapsam satırı da).
- [ ] AC-22 (zorunlu) — DL-2: `WarehouseViewIndex` resx'i 7 dilde aynı anahtar kümesini taşır; `SharedResource` (Nav + Rol İzinleri satır adı) ve `PageHelpResource` anahtarları 7 dilde; `role-assignments-label-ledger.test.js` ve `page-help-ledger.test.js` yeşil. Sabotaj **S-FU02-21:** `ar` resx'inden bir anahtar sil → parite testi kırmızı.
- [ ] AC-23 (zorunlu) — DL-2: `aria-live="polite"` bölgesi yükleme özetini duyurur; tablo klavyeyle tam kullanılır; `dir="rtl"` (ar) altında yeni CSS mantıksal özelliklerle aynalanır; 375 px'te yatay taşma yok.
- [ ] AC-24 (zorunlu) — DL-2: sayfa yardımı §25'teki anahtarlarla 7 dilde; `PageHelpCatalog`'da `WAREHOUSEVIEW` satırı ve ilgili sayfalar; "tur yok".
- [ ] AC-25 (zorunlu) — DL-3: `wwwroot/assets/vendor/libs/three/` altında **tek** sürüm klasörü vardır; yalnız sahnenin kullandığı dosyaları ve `LICENSE`'ı (MIT) taşır; sürüm ve kaynak (indirme adresi, sha256) kabul kaydındadır; indirme sahip onayından sonradır (O-3, AA-19).
- [ ] AC-26 (zorunlu) — DL-3: importmap ve `scene.module.js` yalnız anahtarlı kullanıcıya ve yalnız sahne açıkken yüklenir (UAS-001'in 3D'ye genişlemesi); `index.js` IIFE'dir ve ESM'ye bağımlı değildir (modül yüklenmese de tablo, yerleşimsiz listesi ve panel çalışır); sayfa ile sahne yalnız kök elemandaki `CustomEvent`'lerle konuşur (§8.5) ve ne `index.js` ne `scene.module.js` `window`'a yeni ad yazar (CT kararı, r3 F-5). Sabotaj **S-FU02-22:** `Index.cshtml`'de importmap / `<script type="module">`'ü `Perms.Has` dalının üstüne taşı → anahtarsız görünüm testi (`importmap` ve `type="module"` yok) kırmızı; **S-FU02-23:** `index.js`'te tablo çizimini `wh:view-scene-ready` olayına bağla (olay gelmeden tablo çizilmez) → "modülsüz tablo çalışır" vitest'i kırmızı; **S-FU02-42:** `index.js`'e (ya da `scene.module.js`'e) `window.WarehouseViewScene = …` ekle → "genel ad yok" vitest'i (yükleme öncesi / sonrası `window` anahtar farkı boş) kırmızı (r3 F-5).
- [ ] AC-27 (zorunlu) — DL-3: `layout-rules.js` saf eşlemesi `placed[]`'ten örnek dizisini üretir: `instanceId = i` ↔ `placed[i].id`; koordinatlar §8.5 kuralıyla (koridor sırası §8.1); aynı girdi aynı çıktı. Sabotaj **S-FU02-24:** eşleme dizisini bir kaydır → "örnek k seçilince göz k" testi kırmızı.
- [ ] AC-28 (zorunlu) — DL-3: sahnede bir göze tıklama (sürükleme değil) o gözü seçer: tabloda satır vurgulanır, `aria-live` seçimi duyurur, panel (DL-4'ten sonra) açılır; tablo satırı seçimi sahnede aynı örneği vurgular (seçim `wh:view-select` / `wh:view-scene-select` olaylarıyla — §8.5).
- [ ] AC-29 (zorunlu) — DL-3: WebGL bağlamı alınamazsa ya da modül yüklenemezse sahne alanında açıklama metni, tablo varsayılan görünüm; konsol hatası ve yeniden deneme döngüsü yok. Sabotaj **S-FU02-25:** WebGL denetimini her zaman `true` döndür → jsdom (WebGL'siz) testi kırmızı.
- [ ] AC-30 (zorunlu) — DL-3: `prefers-reduced-motion: reduce` altında kamera geçişi anlıktır. Sabotaj **S-FU02-26:** denetimi kaldır → test kırmızı.
- [ ] AC-31 (zorunlu) — DL-3: sahne istek üzerine çizer: etkileşim yokken kare istenmez (çizim zamanlayıcısının sayacıyla, saf birim testi); gözler tek `InstancedMesh`'tir; raycast yalnız tıklamada. Sabotaj **S-FU02-27:** çizim zamanlayıcısında "kare gerekli" bayrağını her zaman `true` yap → "boşta kare sayısı 0" testi kırmızı.
- [ ] AC-32 (zorunlu) — DL-3: §8.7'nin sahne ölçümleri (1k / 10k / 50k) canlı turda yapılıp kayda yazılmıştır; K-4 eşiği bu ölçümle kesinleşir.
- [ ] AC-33 (zorunlu) — DL-4: göz seçilince `_DetailsQuickView` paneli açılır: kod, koridor / raf / seviye / poz, durum, dolu / boş; `inventory.stock.read` varsa `occ` özeti ve stok satırları (ürün adı, SKU adı, lot no, birim, miktar — (`SkuId`, `SkuLevel`, `LotId`, `BaseUomId`) ile toplanmış; stok durumu metni yok — AA-21); çözülemeyen ad "Ad okunamadı", GUID yok; okunamayan göz "Bu göz okunamadı". Sabotaj **S-FU02-28:** proxy'de `MasterLabelResolver`'ın ham kimlik geri dönüşünü "Ad okunamadı"ya çevirmeyi kaldır → "panelde GUID yok" testi kırmızı.
- [ ] AC-34 (zorunlu) — DL-4: `inventory.stock.read` yoksa panel yalnız göz bilgisi ve dolu / boş gösterir (`occ` özeti yanıtta yok — AC-39); stok satırları bölümü çizilmez ve balance çağrılmaz. Sabotaj **S-FU02-29:** proxy'deki anahtar denetimini kaldır → çağrı sayacı testi kırmızı.
- [ ] AC-35 (zorunlu) — DL-4: `trace.lots.read` yoksa TRACE çağrılmaz, lot hücresi "çözülemedi" der. Sabotaj **S-FU02-30:** anahtar denetimini kaldır → çağrı sayacı testi kırmızı.
- [ ] AC-36 (zorunlu) — DL-4: panel açılışı balance ucunu §8.4 madde 1 kuralıyla çağırır — tek sayfalık gözde bir, en çok 5 çağrı (CT kararı, r4 F-1); TRACE çağrısı ayrık SKU sayısı kadardır (aynı SKU'nun iki lotu → bir çağrı); göz başına ayrı stock-presence çağrısı yoktur. Sabotaj **S-FU02-31:** lot çözümünü satır başına çağır → "SKU başına tek TRACE çağrısı" testi kırmızı.
- [ ] AC-37 (zorunlu) — DL-4: panel "N"'i `OnHand ≠ 0` satır sayısı olarak tanımlar ve sıfır satırları göstermez; balance ucunu §8.4 madde 1 kuralıyla sayfa sayfa okur (CT kararı, r4 F-1). Fikstürler (sahte HTTP işleyicisi, sayfa başına 200): (i) **sıfır satırlı göz** — 1. sayfa 200 `OnHand = 0` satırı, 2. sayfa 3 gerçek satır (`total` 203) → panel 3 satır gösterir, kesme metni yok, 2 balance çağrısı; (ii) 1. sayfa 150 gerçek + 50 sıfır, 2. sayfa 51 gerçek (`total` 251) → ilk 200 satır ve "toplam 201; ilk 200 gösteriliyor"; (iii) 5 sayfa tümüyle sıfır, ardından gerçek satırlar (`total` > 1 000) → en çok 5 çağrı, `Panel.ScanLimit` metni ve Stok Defteri bağlantısı; (iv) 3 sayfa tümüyle gerçek satır (`total` 600) → 2. sayfadan sonra okuma durur, ilk 200 ve `Panel.MoreExists` + bağlantı, toplam yazılmaz. Sabotaj **S-FU02-32** (r4'te yeniden tanımlandı): "N"'i `OnHand ≠ 0` sayısı yerine balance `total`'ından al → (ii) "toplam 251" der, kırmızı; **S-FU02-53:** proxy'deki `OnHand ≠ 0` süzgecini kaldır → (i) sıfır satırları gösterir, kırmızı; **S-FU02-54:** sayfa döngüsünü kaldır (yalnız 1. sayfa) → (i) gerçek satırlar kaybolur, kırmızı; **S-FU02-55:** 5 sayfa üst sınırını kaldır → (iii) 6. çağrı yapılır, çağrı sayacı testi kırmızı.
- [ ] AC-38 (isteğe bağlı) — DL-4: panelden göze ait listelere bağlantı (ör. stok defteri, lokasyon) — hedef sayfa okuyucunun menüsündeyse çizilir (PageHelpCatalog deseni).
- [ ] AC-39 (zorunlu) — DL-1: çağıranın token'ında `inventory.stock.read` yoksa uç 200 döner, `stockDetail: false`'tur ve **hiçbir** düğümde `occ` yoktur (miktar, SKU, lot, satır, birim sayısı dönmez); depo kapsamında `counts.stockOutsideTree` **yoktur**, yerine `hasStockOutsideTree` vardır (CT kararı, r3 F-2); `occupied`, `counts.occupied`, `counts.empty` ve `hasStockOutsideTree` anahtarlı yanıtla birebir aynıdır; anahtarlıda `stockDetail: true`, `occ` ve `counts.stockOutsideTree` fikstürle birebir. Fikstür bir **iki SKU / tek birim** gözü içerir — anahtarlıda `occ.skus = 2` ve `qty` yok, anahtarsızda `occ` hiç yok (r3 F-1) — ve en az bir ağaç dışı stok satırı içerir — anahtarlıda sayı ≥ 1, anahtarsızda `hasStockOutsideTree: true` ve sayı yok. Ayrıntı yalnız token iddiasından açılır, hiçbir sorgu parametresi açamaz (sahip kararı AA-17, r1 inceleme F-3). Sabotaj **S-FU02-33:** denetleyicide `IncludeStockDetail`'i her zaman `true` geçir (ya da işleyicide bayrağı yok say) → "anahtarsız kullanıcıya `qty` / `skus` / `lots` dönmez" testi kırmızı; **S-FU02-39:** ağaç dışı stok kolunu `stockDetail`'den bağımsız say (anahtarsız yanıta `counts.stockOutsideTree` yaz) → "anahtarsız yanıtta ağaç dışı stok sayısı yok" testi kırmızı (r3 F-2).
- [ ] AC-40 (zorunlu) — DL-1: iki kiracı / iki şirket fikstüründe (aynı `LocationId` ve `WarehouseId` dizeleri başka kiracıda ve aynı kiracının başka şirketinde de bakiye taşır) doluluk, `occ`, `counts.stockOutsideTree` ve `hasStockOutsideTree` yalnız token kiracısı + seçili şirketin `BalanceScope`'undan sayılır (r1 F-5; r3 F-2). Fikstür, ağaçtaki bir gözü gösteren ve `WarehouseId`'si boş ya da başka depo olan satırı hem kendi kapsamında hem başka kiracıda / şirkette taşır: kendi kapsamındaki o gözü doldurur, başkasınınki doldurmaz (CT kararı, r4 F-2; S-FU02-56 AC-4'te). Sabotaj **S-FU02-34:** bakiye toplamasının `BalanceScope`'undan `TenantId` (ayrı koşuda `LegalEntityId`) eşitliğini kaldır → başka kiracının / şirketin satırı göz doluluğuna katılır, test kırmızı; **S-FU02-35:** ağaç dışı stok süzgeç kurucusunda (sayım ve varlık sorgusu ortak) `BalanceScope` yerine yalnız `WarehouseId` süzgeci kullan → sayı testi ve anahtarsız `hasStockOutsideTree` testi kırmızı.
- [ ] AC-41 (zorunlu) — DL-1: `Archived` depo kimliği ve `Archived` bölge kimliği 404 `UNKNOWN_LOCATION`; `Inactive` depo 200 ve `warehouse.status = Inactive`, `Inactive` bölge 200 ve `scope.status = Inactive`; DL-2'de ekran bu durumda "Bu depo pasif" / "Bu bölge pasif" uyarısını 7 dilde gösterir (CT önerisi, F-7 — paket incelemesinde kesinleşir). **`scopes[]` (CT kararı, r4 F-4):** Archived `Zone` / `StorageLocation` düğümü `scopes[]`'te yoktur (fikstürde alt ağacında göz olsa bile); Inactive düğüm vardır; `scopes[].status` yalnız `Active` ya da `Inactive`'dir; `scopes[]`'teki her kimlik `zoneId` olarak 200 döner. Sabotaj **S-FU02-36:** depo okumasından `Status ≠ Archived` koşulunu kaldır → "arşiv depo 404" testi kırmızı; **S-FU02-47:** bölge okumasından `Status ≠ Archived` koşulunu kaldır → "arşiv bölge 404" testi kırmızı; **S-FU02-48:** yanıt eşlemesinde `warehouse.status`'ü sabit `Active` yaz → "pasif depo 200 + `warehouse.status = Inactive`" testi kırmızı; **S-FU02-49:** `scope.status`'ü sabit `Active` yaz → "pasif bölge 200 + `scope.status = Inactive`" testi kırmızı; **S-FU02-50** (DL-2): `index.js`'te `warehouse.status` / `scope.status` = `Inactive` uyarı dalını kaldır → "pasif depo / bölge uyarısı" vitest'i kırmızı (S-FU02-47…50 r4 F-7); **S-FU02-58:** `scopes[]` eşlemesinden `Status ≠ Archived` koşulunu kaldır → "Archived bölge `scopes[]`'te yok" testi kırmızı (r4 F-4).
- [ ] AC-42 (zorunlu) — DL-1: `GET /api/warehouse/layout-view` yanıtı — 200 (anahtarlı ve anahtarsız) ve denetleyiciye ulaşan hata yanıtları (400 doğrulayıcı, 404) — `Cache-Control: no-store` başlığını taşır (CT kararı, r4 F-8; emsal `ScanDevicesController.cs:133`, test emsali `BarcodeDeviceTests.cs:295`); denetleyici testi başlığı okur. Başlığın Gateway 5000'den değişmeden geçtiği AC-15 canlı turunda ölçülür (ölçülmedi). Sabotaj **S-FU02-61:** denetleyicideki `no-store` satırını kaldır → denetleyici başlık testi kırmızı.
- [ ] AC-43 (zorunlu) — DL-2 / DL-4: Web proxy JSON eylemleri `warehouses`, `api/layout` (DL-2) ve `api/bin/{locationId}` (DL-4) `Cache-Control: no-store` yazar (CT kararı, r4 F-8; emsal `frontend/Diten.Web/Controllers/ScanDevicesController.cs:297`, test emsali `frontend/Diten.Web.Tests/Warehouse/BarcodeProxyControllerTests.cs:207`); proxy testi her eylemde başlığı okur. Sabotaj **S-FU02-62:** `warehouses` eyleminden `no-store` satırını kaldır → proxy başlık testi kırmızı; **S-FU02-63:** `api/layout` eyleminden kaldır → proxy başlık testi kırmızı; **S-FU02-64** (DL-4): `api/bin` eyleminden kaldır → panel proxy başlık testi kırmızı.

## 17. Test Expectations

- **Servis (xUnit, gerçek replica set):** AC-1…AC-14 — `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Warehouse/`;
  ve AC-39…AC-42; ayrıştırıcı birim testleri (gidiş-dönüş + ret tablosu, sonda satır sonu / boşluk dahil), işleyici + okuyucu entegrasyon
  testleri iki kiracı / iki şirket fikstürüyle — Location kolu (AC-7) ve bakiye kolu (AC-40) ayrı testlerle, anahtarlı / anahtarsız
  `inventory.stock.read` iddiasıyla (AC-39), iki SKU / tek birim gözü (AC-4, AC-39), `requiresScope` yanıtında üye yokluğu (AC-9), alt ağaç
  `scopes[].bins` fikstürü (AC-18'in servis satırı), kapsam ara katmanı satırları yeni yol üzerinden (AC-8: sorguda kapsam anahtarı 400,
  başlık ≠ token 403), `Cache-Control: no-store` (AC-42), Inactive / Archived göz stoku ve `WarehouseId`'si boş / başka depo satırı fikstürleri
  (AC-5, AC-4, AC-40), `scopes[]` Archived dışlaması (AC-41), `zoneId` koşulları (AC-7), `aisle` sıfır dolgusu (AC-11) — r4,
  çağrı sayaçlı okuyucu sahtesi (AC-8, AC-9), mimari test (AC-10; emsal `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Barcode/BarcodeArchitectureTests.cs:250-253`),
  sözleşme testi (AC-12). Servise dokunulduğu için **bütün** InventoryService paketi koşar; `INVENTORY_TEST_MONGO` yoksa paket kendi replica
  set'ini başlatır.
- **Performans (DL-1, AC-13):** ayrı ölçüm testi / betiği; CI'ya bağlanmaz, sonucu kabul kaydına yazılır.
- **Web (xUnit, `frontend/Diten.Web.Tests/Warehouse/`):** görünüm testleri (AC-16, AC-17 — anahtarlı / anahtarsız izin anlık görüntüsü;
  emsal `WarehouseS2ScreensTests`; AC-26 anahtarsız çıktıda importmap / modül betiği yok), proxy testleri sahte HTTP işleyicisiyle
  (AC-17, AC-18, AC-33…AC-37; AC-37'nin dört sayfa fikstürü ve balance çağrı sayacı — r4 F-1; `Cache-Control: no-store` her proxy
  eyleminde — AC-43), resx paritesi (AC-22),
  nav / manifest l10n bekçisi (`NavManifestL10nGuardTests`).
- **Web (vitest, `frontend/Diten.Web/tests/`):** gerçek `layout-rules.js` / `index.js`'e karşı (jsdom + fetch sahtesi): sıra, eşleme
  (AC-27), seçim köprüsü (AC-28), WebGL düşüşü (AC-29), reduced-motion (AC-30), istek üzerine çizim zamanlayıcısı (AC-31), yerleşimsiz
  listesi ve `requiresScope` depo / bölge (AC-20, AC-21), modülsüz tablo (AC-26), `stockDetail: false` iken tablo ve dışa aktarım stok sütunlarının
  yokluğu (AC-19, S-FU02-37), olay köprüsü ve `window`'da yeni ad yokluğu (AC-26, S-FU02-42), pasif depo / bölge uyarısı (AC-41, S-FU02-50), ağaç dışı stok metninin `stockDetail`'e bağı (AC-20, S-FU02-51), duyurular (AC-23). Var olan bekçiler: `role-assignments-label-ledger.test.js`,
  `page-help-ledger.test.js`, l10n / resx bekçileri.
- **Liste ekranı protokolü (BL-440):** `verify_datatable_page.py . --area Warehouse --module WarehouseView --format gaps` DL-2'de ve dosyaya her
  dokunuşta; sapmalar numaralı listeyle sahibine sorulur.
- **Sabotaj kanıtı:** §24'teki her `S-FU02-n` kabul kaydında komut + kırmızı çıktı + geri alma ile.
- **Canlı:** AC-15 (Gateway), AC-23 (RTL, 375 px), AC-28, AC-32 (sahne ölçümü), DL-4 paneli üç izin bileşimiyle; `inventory.stock.read`
  olan ve olmayan kullanıcıyla tablo + panel (AC-39, AC-34 — CT mockup'ının iki senaryosu).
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
- [x] AC'ler test edilebilir; her bekçi adlı sabotajlı (S-FU02-1…64 ardışık), sabotaj gerekmeyenler gerekçeli (§16, §24)
- [x] Audited Events (§21) ve Page Help (§25) yazılı
- [x] Mockup: CT mockup (AA-20) — https://claude.ai/artifact/F1gTVUKywkwxhBVkGhkYda (görsel referans; çelişkide paket kazanır)
- [x] r1 incelemesinin (8cbf01ff) bulguları F-1…F-6, F-8, F-9, F-11 kapandı ya da gerekçeyle kabul edildi; F-7 ve F-10 "kapandı" değil, onayda kesinleşecek CT önerisidir (K-7, K-2) (Revizyon 2 notu; r3'te yeniden etiketlendi)
- [x] r2 incelemesinin (f643540f) bulguları F-1…F-7 CT kararlarıyla kapandı (Revizyon 3 notu)
- [x] r3 incelemesinin (047f8849) bulguları F-1…F-8 CT kararlarıyla kapandı (Revizyon 4 notu)
- [ ] Açık kararlar K-1, K-2, K-3, K-4, K-6, K-7, K-9, K-12 (§19.5): onaydan önce cevap ya da "öneri kabul"; dilim kapısı olanlar o dilimden önce
- [ ] r4'ün bağımsız incelemesi (CT-APR-02) ve onay satırı (CT-APR-01; yüksek risk)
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

**Ek sahip kararları (Beste, 2026-12-02)** — kayıt `docs/records/decisions/2026-12/ct-owner-decisions-2026-12-02-04.md`:

| # | Karar | Pakette |
|---|---|---|
| AA-17 | `inventory.stock.read` olmayan kullanıcı yalnız boş / dolu görür; miktar, SKU ve lot sayısı yalnız `inventory.stock.read` ile | §4.1, §8.2 adım 0, §8.3, §8.4, §13, §14, AC-19, AC-34, AC-39 |
| AA-18 | v1 tek sıra raf | §8.5, K-5 kapandı |
| AA-19 | Tek Three.js sürümü, yalnız gereken dosyalar; indirme öncesi sahip onayı | §5 DL-3, §7, AC-25, K-8 kapandı |
| AA-20 | CT bir mockup hazırlar | künye `mockup`, K-10 kapandı |
| AA-21 | v1'de panelde stok durumu metni yok | §8.4 madde 5, AC-33, K-11 kapandı |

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

r2 ölçümleri (HEAD `48d161a05`, salt okuma):

- **G-16** WMS-BUNDLE kural 10: miktarlar ondalık dize, SKU'nun temel biriminde, farklı SKU / birim toplanmaz
  (`docs/analysis/contracts/wms-bundle.openapi.yaml:34-35`); `Quantity` şeması `type: string`, `pattern: '^-?\d+(\.\d{1,6})?$'` (`:1195-1198`). Bu paket buna göre `occ.qty`'yi
  yalnız `skus = 1` ve `uoms = 1` iken döner (r3 F-1 — CT kararı; r2 yalnız birimi koşuyordu).
- **G-17** Serviste ikinci bir izni token iddiasıyla okuma emsali: `TraceController.cs:178-180` (`PermissionAuthorizationHandler` ile aynı
  iddia testi, büyük / küçük harf duyarsız); benzerleri `CycleCountsController.cs:182`, `PickTasksController.cs:121`.
- **G-18** `LocationStatus`: "Active ⇄ Inactive; Active / Inactive → Archived (terminal)" (`…/Domain/Enums/LocationStatus.cs:3`); depo
  seçici yalnız `type=Warehouse&status=Active` okur (`frontend/Diten.Web/Models/Inventory/LocationPickerSource.cs:31`).
- **G-19** LOCATION stok varlığında bakiye kapsamı: `BalanceScope() & OnHand ≠ 0` (`LocationRepository.cs:277`), `BalanceScope()` tanımı
  `:317`; alt ağaç kolu `LocationId ∈ alt düğümler` ya da `WarehouseId = düğüm & LocationId ≠ düğüm` (`:280-281`).
- **G-20** WMS-BUNDLE 1.3.0 adımının CT kararı: sürümler dondurulma sırasıyla numaralanır; MVP-6 Item adımı bir sonraki eklemeli sürümdür
  (WMS-BUNDLE 1.4.0 + WAREHOUSE-OUTBOUND 1.2.0) (`wms-bundle.openapi.yaml:107-109`, changelog `:124`); `info.version` 1.3.0 (`:112`).

r4 ölçümleri (HEAD `7c0dfb60f`, salt okuma):

- **G-21** Balance listesi `OnHand`'i süzmez: `QueryBalancesAsync` (`…/Persistence/Repositories/InventoryLedgerRepository.cs:121-134`)
  süzgeci `BalanceFilter` (`:646-656`) — kapsam + `ItemId` / `SkuId` / `SkuLevel` / `WarehouseId` / `LocationId`, `OnHand` koşulu yok;
  `total` süzgeçteki bütün satırlardır (`:128`). Sıralama `:130-132` (ItemId, SkuId, WarehouseId, LocationId, LotId, StockStatus); boyut
  anahtarı `ux_balance_dimension` ayrıca `SkuLevel`, `OwnerId`, `ProjectId` içerir (`InventoryIndexConfiguration.cs:66-70`). Uç
  `inventory.stock.read` ister (`InventoryController.cs:92-93`).
- **G-22** Stok Defteri derin bağlantısı `/StockLedger?locationId=…` (`frontend/Diten.Web/wwwroot/assets/js/Inventory/StockLedger/index.js:134-143`;
  rota `frontend/Diten.Web/Controllers/StockLedgerController.cs:20`; `InventoryPermissionKeys.Read` = `inventory.stock.read` —
  `frontend/Diten.Web/Models/Inventory/InventoryProxy.cs:10`).
- **G-23** LOCATION alt ağacı durumdan bağımsızdır: `descendantsFilter = Scope() & AncestorIds ∋ düğüm` (`LocationRepository.cs:271`), stok
  kolu `:277-281`; stoklu düğüm Inactive / Archived'a geçemez (`…/Features/Locations/Handlers/CommandHandlers/ChangeLocationStatusHandler.cs:55-58`),
  etkin çocuklu düğüm de (`:60`).
- **G-24** Kapsam ara katmanı `/api/warehouse`'u kapsar (`…/Infrastructure/Middleware/InventoryScopeResolutionMiddleware.cs:57-61`; bekçi
  `WarehouseRegistrationTests.cs:213-214`): sorguda `tenantId` / `legalEntityId` / `tenant_id` / `legal_entity_id` (büyük / küçük harf
  duyarsız; tek istisna `GET /api/locations?legalEntityId=` — `:195-199`) → 400 `INVALID_REQUEST` (`:51`, `:105-110`); token şirketi ≠
  `X-Legal-Entity-Id` → 403 `CROSS_LE_FORBIDDEN` (`:115-120`); claim'siz token'da başlık yok → 403 kodsuz (`:139-144`); MDM üyelik reddi →
  403 `CROSS_LE_FORBIDDEN` (`:172-179`); `X-Tenant-Id` ≠ token → 403 kodsuz (`:97-103`). Aile testleri: `WarehouseLocationRoleAccessTests.cs:156-166`,
  `PutawayAccessAuditTests.cs:104-106`.
- **G-25** WMS-BUNDLE kural 2 `docs/analysis/contracts/wms-bundle.openapi.yaml:14-16`, kural 7 `:30-31`.
- **G-26** `no-store` emsalleri: servis `services/Diten.InventoryService/src/Diten.InventoryService.Api/Controllers/Barcode/ScanDevicesController.cs:133`,
  test `services/Diten.InventoryService/tests/Diten.InventoryService.Tests/Barcode/BarcodeDeviceTests.cs:295`; Web
  `frontend/Diten.Web/Controllers/ScanDevicesController.cs:297`, test `frontend/Diten.Web.Tests/Warehouse/BarcodeProxyControllerTests.cs:207`.
- **G-27** Gateway `/api/warehouse/{everything}` rotasında `CacheOptions` yok (`gateway/Diten.ApiGateway/ocelot.json:1153-1170`); Ocelot'un
  aşağı akış yanıt başlığını geçirip geçirmediği ölçülmedi (AC-42'nin canlı satırı).

### 19.3 Varsayımlar (yalnız yeni paket sürümüyle değişir)

- A-1: Gözlerin büyük çoğunluğu toplu üretimle (`bins/bulk`) açıldı ve K-12 biçimindedir. Gerçek kiracı verisinde oran **ölçülmedi**;
  yerleşimsiz oranı canlı turda kayda yazılır.
- A-2: Bir depoda `MaxBins` (geçici 5 000; K-4) üstü göz, bölge seçimiyle görülebilir; bölge düzeyinde de üstü istisnadır (F-8 metni).
- A-3: Bakiye satırlarının `LocationId`'si göz ağacındadır; `stockOutsideTree` satırlarının varlığı ölçülmedi (AC-5 yalnız sayar).

### 19.4 Bilinçli sapmalar

- G-FU02-01…04 (§11) — Golden Slim'den; onay satırıyla kabul edilir.
- G-FU02-04'ün `client` kipi "öneri ≤ 200" sapması (`data_mode_max_rows` geçici 5 000) — §11'de gerekçesiyle; server kipi değerlendirildi.
- Paket biçimi: bu paket `module-pack-standard` biçimindedir ve **öyle kalır** (K-13 kapandı — CT kararı, r2). 2026-11-16'da sahip onaylı
  kısa biçim (`.ees/standartlar/paket-standardi.md`, `pack_standard: kisa-v1`) var; bu HEAD'de hiçbir pakette `kisa-v1` künyesi yok
  (`git grep` 0) ve r1 incelemesi biçimde ihlal bulmadı (F-11).

### 19.5 Açık kararlar (TBD) — her biri bir dilime bağlı

| # | Karar | CT önerisi / karar | Kim | Bekleyen dilim | Durum (r2) |
|---|---|---|---|---|---|
| K-1 | Uç adı, sorgu parametreleri, yanıt biçimi (§4.1, §8.2; r2'de `stockDetail`, `occupied`, tel tipleri, `scope.status`; r3'te `hasStockOutsideTree`, koşullu `counts` üyeleri, alt ağaç `scopes[].bins` — CT kararları; r4'te `scopes[]`'in Archived dışlaması ve `status` enum'u, ağaç tanımı, `Cache-Control: no-store` — CT kararları); `Type ≠ Warehouse` → 404 | §4.1 / §8.2 olduğu gibi; 404 `UNKNOWN_LOCATION` | paket incelemesi (O-9) | DL-1 | açık |
| K-2 | WMS-BUNDLE'a giriş ve sürüm numarası; denetleyici `Controllers.Warehouse`'ta | sözleşmeye girer (bekçiden kaçılmaz); numara = bir sonraki **boş** eklemeli sürüm; MVP-6 Item adımıyla (1.4.0'a ayrılmış — G-20) çakışırsa sıra CT'nin dondurma sırası (F-10) | CT | DL-1 kabulü | açık — onayda kesinleşecek CT önerisi (r3'te yeniden etiketlendi; numara CT adımında) |
| K-3 | Ayrıştırıcı düzeni (`\A…\z`, küçük harf ve sondaki satır sonu / boşluk yerleşimsiz) ve koridor sırası (harf → hane, `1` < `01` < `001`) | §8.1 olduğu gibi | paket incelemesi | DL-1 | açık |
| K-4 | `MaxBins` eşiği (bölge seçimi zorunluluğu) = `data_mode_max_rows` | **geçici 5 000** (F-2; r1'in ölçülmemiş 50 000'i geri alındı); ölçümden sonra kesin değer | CT + sahip | DL-1 başlangıç değeri, DL-3 sonunda kesin | açık |
| K-5 | Koridor yüzü: tek sıra mı, tek / çift raf karşılıklı mı | v1 tek sıra | sahip | DL-3 | **kapandı — AA-18** |
| K-6 | Yeni anahtarın rollere dağılımı (Viewer dahil) ve FU31 hibe profiliyle ilişkisi | Admin, Viewer, üç depo rolü alır (kişisel veri yok; miktar yalnız `inventory.stock.read` ile — AA-17) | Ali (Auth, XMC-001) | DL-2 canlı tur | açık |
| K-7 | `Archived` gözler hiç gösterilmez mi; `Archived` depo / bölge 404, `Inactive` depo / bölge 200 + uyarı (F-7); r4 F-3 sonucu: görünür kümede olmayan gözdeki (Archived; `includeInactive=false` iken Inactive) stok bu görünümde gösterilmez ve ağaç dışı sayılmaz (§8.2 adım 7) | hiç gösterilmez; Archived 404, Inactive 200 + uyarı | paket incelemesi | DL-1 | açık — onayda kesinleşecek CT önerisi (r3'te yeniden etiketlendi) |
| K-8 | Three.js sürümü, indirme, kullanılacak eklenti dosyaları (ör. OrbitControls) | tek sürüm; yalnız gereken dosyalar; indirme öncesi sahip onayı | sahip | DL-3 başlangıcı | **kapandı — AA-19** (indirme onayı DL-3 başlama kapısı olarak kalır) |
| K-9 | "Dolu" tanımı `OnHand ≠ 0` (LOCATION) mı `OnHand > 0` (MOD-0178 okuyucusu) mı | `≠ 0` (LOCATION stok varlığıyla aynı) | paket incelemesi | DL-1 | açık |
| K-10 | Mockup / brief gerekli mi | CT hazırlar | sahip | DL-2 | **kapandı — AA-20; CT mockup: https://claude.ai/artifact/F1gTVUKywkwxhBVkGhkYda** (görsel referans, bağlayıcı değil; çelişkide paket kazanır) |
| K-11 | Panelde stok durumu (Available / Blocked / QI) metni gösterilir mi | v1'de gösterilmez, satırlar toplanır | sahip | DL-4 | **kapandı — AA-21** |
| K-12 | Tuvalde ok tuşuyla göz gezintisi (UXH-001 `keydown` kuralıyla birlikte) | v1'de yok; klavye yolu tablo | paket incelemesi | DL-3 | açık |
| K-13 | Paket biçimi: `module-pack-standard` mı `kisa-v1` mi | `module-pack-standard` korunur | CT | onaydan önce | **kapandı — CT kararı (r2, F-11)** |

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
- **XMC-FU02-02 (isteğe bağlı, bilgi):** MOD-0173 sahibine — balance listesinin sıralaması boyut anahtarının tamamı değil (§8.4 madde 1,
  §19.2 G-21); sayfa sınırında eşit sıralı satırlar yer değiştirebilir. Bu paket MOD-0173 dosyasını değiştirmez.

## 21. Audited Events

Servisin denetim altyapısı **bugün var** (`tests/architecture/audit-ledger/Diten.InventoryService.md` `## İzler` → `inventory-merkezi-iletim | b |
işaret | ICentralAuditDeclaration`). **Bu FU'da yazma komutu yoktur** (§3 Owned Objects; AC-10 mimari testle ölçer); bu yüzden yeni olay adı,
yerel olay, merkezi kayıt yoktur.

| Komut | Olay adı | Nesne (tür) | Yol | Önceki / sonraki ya da değişen alanlar | İstisna sınıfı + gerekçe |
|---|---|---|---|---|---|
| (yazma komutu yok) | — | — | — | — | — |

**r2 düzeltmesi (F-9):** r1 `GetWarehouseLayoutViewQuery` ve Web proxy okumalarını İ5 ile tabloya yazmıştı. AUD-001 tablosu yalnız **yazma
komutlarını** sayar (`module-pack-standard.md` §10.1) ve İ5 "kalıcı değişiklik yapmayan **komut**"tur (`audit-trail-standard.md` §6); bir
sorgu komut değildir, istisna sınıfı ona uygulanmaz. Sorgu ve proxy okumaları bu yüzden tabloda yoktur.

**Okuma denetimi:** yapılmaz. `audit-trail-standard.md` §7 okumayı yalnız üç sınıfta denetletir (denetim günlüğünün kendisi; kişisel verinin
toplu dışa aktarımı; KVKK özel nitelikli / İK-gizli / hasta-güvenliği verisinin tekil açılışı). Bu yanıt kişisel veri taşımaz (ad, adres,
kullanıcı yok); stok miktarı iş verisidir ve bu sınıflardan hiçbirine girmez; tablo dışa aktarımı da kişisel veri içermez. Stok miktarının
kime görüneceği sahip kararı **AA-17** ile bir **erişim kapısıdır, iz değildir**: miktar yalnız `inventory.stock.read` sahibine döner
(AC-39). Okuma izi istenirse ayrı sahip kararı ve paket revizyonu gerekir.

## 22. Record Codes

Yeni kayıt türü ve kayıt kodu yok (RCS-001 uygulanmaz). Ekran göz kodunu (`Location.Code`) gösterir, üretmez.

## 23. Teslim dilimleri

| dilim | ad | kapsadığı bölümler | gerekli kanıt seviyesi | plan yetenek kimliği | plan MVP |
|---|---|---|---|---|---|
| DL-1 | çekirdek: `GET /api/warehouse/layout-view` + `BinCodeLayout` ayrıştırıcısı + Find / Aggregate-only okuyucu + `warehouse.layout-view.read` (API izni) + `inventory.stock.read` ayrıntı kapısı (AA-17) + WMS-BUNDLE eklemeli sürüm (CT adımı) + performans ölçümü | Owned Objects, Entity Fields, Yanıt biçimi, Göz kodu ayrıştırıcısı, Toplu okuma ucu ve sorgu planı, Doluluk, Performans ölçüm planı, Backend File Convention, Validation Rules, Failure Path to Verify, Authorization Convention, Gateway / API Routing Decision, Audited Events | E4 | plan kimliği yok | plan satırı yok |
| DL-2 | Web iskeleti (3D'siz): sayfa + UAS-001 + şirket / depo / bölge seçicileri + tablo + yerleşimsiz listesi + manifest sayfası + 7 dil + yardım | Layout & Shell Contract, Frontend File Contract, Erişilebilirlik ve düşüş, Authorization Convention, Page Help (UXH-001) | E4 | plan kimliği yok | plan satırı yok |
| DL-3 | Three.js + sahne: vendor klasörü + lisans + importmap + `scene.module.js` + eşleme + seçim olay köprüsü (`CustomEvent`, genel nesne yok) + düşüş + reduced-motion + sahne ölçümü | 3D sahne, Erişilebilirlik ve düşüş, Performans ölçüm planı, Frontend File Contract | E3 | plan kimliği yok | plan satırı yok |
| DL-4 | göz paneli: `_DetailsQuickView` + `api/bin/{locationId}` (balance + ad + lot çözümü, izin kapıları, N+1 bekçisi) | Göz paneli, Frontend File Contract, Authorization Convention | E4 | plan kimliği yok | plan satırı yok |

## 24. Dilim kapıları ve sabotajlar

Paket onaylanmadan (künye `approved` / `ready-for-dev` + CT-APR-02 inceleme kaydı + CT-APR-01 onay satırı) hiçbir dilim başlamaz.

| Dilim | Başlamadan kapanması gereken | Kabul kapısı | Seam'ler (XMC-001) | AC | Sabotajlar |
|---|---|---|---|---|---|
| DL-1 | K-1, K-3, K-7, K-9; Gateway canlı ölçümü dilimin ilk adımı (AC-15) | WMS-BUNDLE eklemeli sürüm CT adımı (K-2); XMC-FU02-01 bilgi notu | MOD-0173 / MOD-0173-FU02 (yalnız okuma; dosya değişmez) | AC-1…AC-15, AC-39…AC-42; AC-18'in sunucu satırı (`scopes[].bins`) | S-FU02-1…15, -33…-36, -38…-41, -43…-49, -52, -56…-61 |
| DL-2 | DL-1 kabulü; CT mockup (AA-20, K-10 kapandı — https://claude.ai/artifact/F1gTVUKywkwxhBVkGhkYda) | K-6 (rol dağılımı — canlı tur için) | Auth (yalnız soru), Rol İzinleri satır adı (`SharedResource`) | AC-16…AC-24; AC-41'in ekran satırı; AC-43 (`warehouses`, `api/layout`) | S-FU02-16…21, -37, -50, -51, -62, -63 |
| DL-3 | DL-2 kabulü; Three.js tek sürümü için **indirme öncesi sahip onayı** (AA-19); K-12 | K-4 kesin değeri (AC-32 ölçümüyle) | yok | AC-25…AC-32 | S-FU02-22…27, -42 |
| DL-4 | DL-2 kabulü (DL-3'ten bağımsız yürüyebilir; seçim tablodan da gelir) | — | TRACE / ürün ana verisi (var olan uçlar, yalnız okuma) | AC-33…AC-38; AC-43 (`api/bin`) | S-FU02-28…32, -53…-55, -64 |

**Sabotaj listesi** (her biri: üretim satırı bozulur → adı geçen test kırmızı → geri alınır; kanıt kabul kaydında):

| Kimlik | AC | Bozulan üretim satırı | Kırmızıya dönmesi gereken test |
|---|---|---|---|
| S-FU02-1 | AC-1 | `WarehouseLayoutViewController`'dan `[HasPermission]` | `AuthorizationGuardTests` |
| S-FU02-2 | AC-2 | `BinCodeLayout` düzeninde raf `[0-9]{1,2}` ya da `00` kabulü | ayrıştırıcı ret tablosu |
| S-FU02-3 | AC-2 | düzenin son çapası `\z` yerine `$` | ret tablosu `"A-01-01-01\n"` satırı |
| S-FU02-4 | AC-3 | hane koridorlarının dize sıralaması | sıra testi (`9` < `10`) |
| S-FU02-5 | AC-4 | okuyucuda `OnHand ≠ 0` süzgeci | sıfır satırlı göz testi |
| S-FU02-6 | AC-4 | `qty`'nin `uoms = 1` koşulu (SKU koşulu S-FU02-38'de) | iki birim testi |
| S-FU02-7 | AC-5 | `stockOutsideTree` sayımında `LocationId ∉ ağaç` koşulu | ağaç dışı stok sayı testi |
| S-FU02-8 | AC-6 | göz durum süzgeci | arşiv / pasif göz testi |
| S-FU02-9 | AC-7 | Location okuyucusu `Scope()`'unda `TenantId` ve ayrı koşuda `LegalEntityId` eşitliği | iki kiracı / iki şirket testi (Location kolu) |
| S-FU02-10 | AC-7 | `Type = Warehouse` denetimi | Zone kimliğiyle 404 testi |
| S-FU02-11 | AC-8 | doğrulayıcıda `warehouseId` UUID kuralı | 400 + okuyucu çağrı sayacı 0 testi |
| S-FU02-12 | AC-9 | `MaxBins` denetimi | küçük eşikli `requiresScope` testi |
| S-FU02-13 | AC-10 | okuyucuya yazma çağrısı (`UpdateOneAsync`) ya da `$merge` | mimari "yazma yok" testi |
| S-FU02-14 | AC-11 | `qty` JSON sayısı olarak / null-atlama ayarı kaldırılmış | tel tipi ve "null yok" testi |
| S-FU02-15 | AC-12 | yanıta şemada olmayan üye | sözleşme şema doğrulaması |
| S-FU02-16 | AC-16 | manifestte `WAREHOUSEVIEW` `RequiredPermission`'ı | `WarehouseRegistrationTests` |
| S-FU02-17 | AC-17 | görünümde `Perms.Has` → `_AccessDenied` dalı | görünüm testi (anahtarsız: yalnız erişim metni) |
| S-FU02-18 | AC-17 | Web proxy anahtar denetimi | proxy testi (Gateway sahtesi çağrılmadı) |
| S-FU02-19 | AC-20 | `layout-rules.js`'te tablo satırlarına `unplaced[]` katılması | "yerleşimsiz göz tabloda" vitest'i |
| S-FU02-20 | AC-21 | `index.js`'te `requiresScope` dalı | "eşik üstünde tablo / sahne çizilmez" vitest'i (depo + bölge) |
| S-FU02-21 | AC-22 | `ar` resx'inden bir anahtar | resx parite testi |
| S-FU02-22 | AC-26 | importmap / `<script type="module">` `Perms.Has` dalının dışında | anahtarsız görünüm testi (importmap ve modül betiği yok) |
| S-FU02-23 | AC-26 | `index.js` tablo çizimini `wh:view-scene-ready` olayına bağlar (r3 F-5) | "modülsüz tablo çalışır" vitest'i |
| S-FU02-24 | AC-27 | `instanceId` ↔ göz eşleme dizisinde bir kayma | seçim eşleme testi |
| S-FU02-25 | AC-29 | WebGL denetimi her zaman `true` | düşüş testi (jsdom) |
| S-FU02-26 | AC-30 | reduced-motion denetimi | kamera geçişi testi |
| S-FU02-27 | AC-31 | çizim zamanlayıcısında "kare gerekli" bayrağı her zaman `true` | "boşta kare sayısı 0" testi |
| S-FU02-28 | AC-33 | ham kimliğin "Ad okunamadı"ya çevrilmesi | "panelde GUID yok" testi |
| S-FU02-29 | AC-34 | panel proxy'sinde `inventory.stock.read` denetimi | balance çağrı sayacı |
| S-FU02-30 | AC-35 | panelde `trace.lots.read` denetimi | TRACE çağrı sayacı |
| S-FU02-31 | AC-36 | lot çözümünün SKU başına değil satır başına çağrılması | "SKU başına tek TRACE çağrısı" testi |
| S-FU02-32 | AC-37 | "N"'in `OnHand ≠ 0` sayısından alınması (bozma: balance `total`'ından al) — r4 F-1'de yeniden tanımlandı | AC-37 fikstür (ii): "toplam 201; ilk 200" (bozukta "toplam 251") |
| S-FU02-33 | AC-39 | denetleyicide `inventory.stock.read` iddia denetimi (`IncludeStockDetail` hep `true`) | "anahtarsız kullanıcıya miktar / SKU / lot dönmez" testi |
| S-FU02-34 | AC-40 | bakiye toplamasının `BalanceScope`'unda `TenantId` ve ayrı koşuda `LegalEntityId` eşitliği | iki kiracı / iki şirket testi (bakiye kolu) |
| S-FU02-35 | AC-40 | ağaç dışı stok süzgeç kurucusunda `BalanceScope` (yerine yalnız `WarehouseId`; sayım ve varlık sorgusu ortak) | iki kiracı / iki şirket `stockOutsideTree` ve `hasStockOutsideTree` testi |
| S-FU02-36 | AC-41 | depo okumasında `Status ≠ Archived` koşulu | "arşiv depo 404" testi |
| S-FU02-37 | AC-19 | `layout-rules.js`'te sütun kümesinin `stockDetail`'e bağı (stok sütunları hep eklenir) — r3 F-6 | "`stockDetail: false` iken stok sütunu ve dışa aktarım sütunu yok" vitest'i |
| S-FU02-38 | AC-4 | `qty`'nin `skus = 1` koşulu — r3 F-1 | iki SKU / tek birim testi |
| S-FU02-39 | AC-39 | ağaç dışı stok sayısının `stockDetail`'e bağı (anahtarsız yanıta `counts.stockOutsideTree` yazılır) — r3 F-2 | "anahtarsız yanıtta ağaç dışı stok sayısı yok" testi |
| S-FU02-40 | AC-9 | `requiresScope` dalında `counts.occupied` / `counts.empty` 0 olarak yazılır — r3 F-3 | "eşik yanıtında üye yok" testi |
| S-FU02-41 | AC-18 | `scopes[].bins` alt ağaç (`AncestorIds`) sayımı yerine `ParentId` gruplaması — r3 F-4 | StorageLocation (doğrudan göz + Zone) fikstür testi (servis) |
| S-FU02-42 | AC-26 | `index.js` / `scene.module.js`'e `window.WarehouseViewScene = …` — r3 F-5 | "genel ad yok" vitest'i (`window` anahtar farkı) |
| S-FU02-43 | AC-7 | bölge okumasında `AncestorIds ∋ warehouseId` koşulu — r4 F-7 | "başka deponun bölgesi 404" testi |
| S-FU02-44 | AC-7 | bölge okumasında `Type ∈ {Zone, StorageLocation}` koşulu — r4 F-7 | "Bin / Warehouse kimliği `zoneId` olarak 404" testi |
| S-FU02-45 | AC-9 | `requiresScope` dalında ağaç dışı stok üyelerinin yokluğu (bozma: `hasStockOutsideTree` / `counts.stockOutsideTree` yazılır) — r4 F-7 | "eşik yanıtında ağaç dışı stok üyesi yok" testi |
| S-FU02-46 | AC-5 | ağaç dışı stok kolunun yalnız depo kapsamında koşması (bozma: `zoneId` dalı kaldırılır) — r4 F-7 | "bölge kapsamında `counts.stockOutsideTree` / `hasStockOutsideTree` yok" testi |
| S-FU02-47 | AC-41 | bölge okumasında `Status ≠ Archived` koşulu — r4 F-7 | "arşiv bölge 404" testi |
| S-FU02-48 | AC-41 | `warehouse.status`'ün düğümden yazılması (bozma: sabit `Active`) — r4 F-7 | "pasif depo 200 + `warehouse.status = Inactive`" testi |
| S-FU02-49 | AC-41 | `scope.status`'ün düğümden yazılması (bozma: sabit `Active`) — r4 F-7 | "pasif bölge 200 + `scope.status = Inactive`" testi |
| S-FU02-50 | AC-41 | `index.js`'te pasif depo / bölge uyarı dalı (DL-2) — r4 F-7 | "pasif depo / bölge uyarısı" vitest'i |
| S-FU02-51 | AC-20 | `layout-rules.js`'te ağaç dışı stok metninin `stockDetail`'e bağı — r4 F-7 | "anahtarsızda yalnız 'Depo ağacı dışında stok var', sayı yok" vitest'i |
| S-FU02-52 | AC-11 | `aisle`'ın koddaki yazımıyla dize yazılması (bozma: tam sayıya çevir) — r4 F-7 | "`aisle` dize, `01` ≠ `1`" tel tipi testi |
| S-FU02-53 | AC-37 | panel proxy'sinde `OnHand ≠ 0` süzgeci — r4 F-1 | AC-37 fikstür (i): sıfır satırlı göz |
| S-FU02-54 | AC-37 | panel proxy'sinde sayfa döngüsü (bozma: yalnız 1. sayfa) — r4 F-1 | AC-37 fikstür (i): 2. sayfadaki gerçek satırlar |
| S-FU02-55 | AC-37 | panel proxy'sinde 5 sayfa üst sınırı — r4 F-1 | AC-37 fikstür (iii): balance çağrı sayacı ≤ 5 |
| S-FU02-56 | AC-4 | doluluk `$match`'inde `LocationId ∈ ağaç` (bozma: `WarehouseId = depo`) — r4 F-2 | `WarehouseId`'si boş / başka depo satırlı göz testi (AC-4 ve AC-40 fikstürü) |
| S-FU02-57 | AC-5 | ağaç kimlik okumasının durumdan bağımsızlığı (bozma: durum süzgeci eklenir) — r4 F-3 | Inactive / Archived gözde stok fikstür testi |
| S-FU02-58 | AC-41 | `scopes[]` eşlemesinde `Status ≠ Archived` koşulu — r4 F-4 | "Archived bölge `scopes[]`'te yok" testi |
| S-FU02-59 | AC-8 | kapsam ara katmanının `ForbiddenQueryKeys` listesi (`InventoryScopeResolutionMiddleware.cs:51`; bozma: `legalEntityId` çıkarılır) — r4 F-5; geçici, dosya değişmez | layout-view "sorguda `legalEntityId` → 400" testi |
| S-FU02-60 | AC-8 | ara katmanda başlık ≠ token denetimi (`:115`; bozma: her zaman eşit) — r4 F-5; geçici, dosya değişmez | layout-view "başlık ≠ token → 403 `CROSS_LE_FORBIDDEN`" testi |
| S-FU02-61 | AC-42 | `WarehouseLayoutViewController`'da `Cache-Control: no-store` satırı — r4 F-8 | denetleyici başlık testi |
| S-FU02-62 | AC-43 | Web `warehouses` eyleminde `no-store` satırı (DL-2) — r4 F-8 | proxy başlık testi |
| S-FU02-63 | AC-43 | Web `api/layout` eyleminde `no-store` satırı (DL-2) — r4 F-8 | proxy başlık testi |
| S-FU02-64 | AC-43 | Web `api/bin/{locationId}` eyleminde `no-store` satırı (DL-4) — r4 F-8 | panel proxy başlık testi |

**Sabotaj gerekmeyen zorunlu maddeler (gerekçe):**

| AC | Gerekçe |
|---|---|
| AC-13, AC-32 | ölçüm maddesi; eşik değildir, kanıtı ölçüm kaydıdır — bozulacak bekçi satırı yok |
| AC-14 | belge maddesi (sözleşme açıklaması + yardım metni); bekçisi sözleşme şeması (AC-12, S-FU02-15) |
| AC-15 | canlı Gateway ölçümü + `git diff -- gateway/` boş; kanıt komut çıktısıdır |
| AC-18 (seçici kısmı) | `scopes[].bins` alt ağaç kuralı S-FU02-41 ile korunur (r3 F-4); şirket seçici W-0173-02 bileşeni olduğu gibi (kendi bekçisi onun paketinde); depo seçicide sabit liste yokluğu `verify_datatable_page.py` koşusu ve kod incelemesiyle |
| AC-23 | canlı tur maddesi (RTL, 375 px, ekran okuyucu) |
| AC-24 | var olan `page-help-ledger.test.js` bekçisi; sabotaj kanıtı o bekçinin kendi kaydında |
| AC-25 | kayıt maddesi (sürüm, kaynak, sha256, lisans dosyası) + sahip onayı (AA-19) |
| AC-28 | işlev; seçimin çekirdeği eşlemedir ve S-FU02-24 ile korunur |
| AC-38 | isteğe bağlı |
| AC-12 (changelog satırı) | belge maddesi: kural 7 açıklaması CT adımının changelog'undadır (r4 F-6); şema bekçisi S-FU02-15 |
| AC-42 (Gateway satırı) | canlı ölçüm; başlığın Gateway 5000'den geçtiği komut çıktısıyla (AC-15 turu) — denetleyici satırı S-FU02-61 ile korunur |

Sıra: DL-1 → DL-2 → (DL-3 ‖ DL-4). DL-3 gecikirse DL-1 + DL-2 + DL-4 tablo ve panelle kendi başına canlıya çıkabilir (sahne yokken ekran
tam çalışır — AC-26).

## 25. Page Help (UXH-001)

- Sayfa kodu `WAREHOUSEVIEW`. Anahtarlar (7 dil): `Help.WAREHOUSEVIEW.Purpose` ("Bir deponun gözlerini ve hangilerinde stok olduğunu
  şematik olarak gösterir; düzen göz kodundan çıkarılır"), `.Audience` (depo sorumlusu, sevkiyat planlayıcısı, yönetim),
  `.Step1Title` / `.Step1` … `.Step4`: 1: şirketi ve depoyu seç (çok büyük depoda bölge seç); 2: sahnede ya da tabloda gözlere bak — boş /
  dolu; stok okuma izni varsa SKU ve lot sayısı, miktar; 3: bir göz seç, yan panelde (stok okuma izniyle) stok satırlarını gör; 4: "Yerleşimsiz" listesini kontrol et — kodu
  `{KORİDOR}-{RAF}-{SEVİYE}-{POZ}` biçiminde olmayan gözler sahnede gösterilmez. `.Immediate`: "Görünüm salt okunurdur ve okuma anındaki
  durumu gösterir; yenilemek için yeniden yükleyin. Sahne şematiktir, ölçekli değildir."
- İlgili sayfalar (`PageHelpCatalog` + `Help.WAREHOUSEVIEW.Related.{KOD}`): `WAREHOUSELOCATIONROLES`, `PUTAWAYTASKS` (CT önerisi; okuyucunun
  menüsünde yoksa çizilmez).
- Kısayol: "Sahne / Tablo" geçişi `DitenShortcuts.register` + `Shortcuts.*` açıklaması (7 dil).
- **Tur yok** (beş akıştan biri değil). Sahip kontrol listesi: "?" metni doğru; kısayol çalışır; "tur yok". Panel salt okunurdur; Enter
  birincil işlemi yoktur (BL-586 bekçisinin bu panelde sonucu ölçülmedi — DL-4'te koşulur).
