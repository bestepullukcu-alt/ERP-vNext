# WORK PACKAGE — WP-MDM-COMP-UI · Rakip ürünler liste ekranı standarda geçer — 2026-12-12

> **Durum: TASLAK** (CT, 2026-12-12). Kapsam kararı kullanıcının (aşağıda §0). Kod istemi §İstem'de; paket onaylanmadan
> çalıştırılmaz.
>
> - **Kaynak:** İş planı satırı MDM-COMP-UI (11 Ara, kullanıcı kararı: "Rakip ürünler sayfası standartlara uydurulur").
> - **Ölçüm (CT, `0bbb6eb33`, 2026-12-12):**
>     - `verify_datatable_page.py . --area MasterData --module CompetitorProducts --api-profile proxy --reference compact --format gaps`
>       → **7 sapma**: `_Filter.cshtml`, `_DataTable.cshtml`, `_IndexL10n.cshtml`, `index.js`, `index.l10n.js`, `Create.cshtml`,
>       `_Form.cshtml` yok. Bütün sayfalar tek bir çizim dosyasından geliyor: `competitor-pages.js` (1.061 satır).
>     - Canlıda (ditenteknoloji.com, 11 Ara) görülen: süzgeçler sayfaya gömülü kart, liste ortak tablo değil, "Ülke" süzgeci boş,
>       bir istek 400 dönüyor.
> - **Önceki paketler:** WP-VW-W4 (W4-WEB-c sayfaları, W4-BE-b2 MDM rakip ürün kaydı) · WP-VW-W4-FIX-a/c/d.
> - **Kapsam (kullanıcı kararı, 2026-12-12):**
>     - Liste ekranı standarda geçer: Kayıtlar ve Öneriler sekmeleri ortak sekme kartına, liste ortak tabloya ve süzgeç kartına.
>     - "Ülke" süzgeci ülke listesinden gelir; kişi adları kimlikle sorulur.
>     - Form, detay ve birleştirme ekranları olduğu gibi kalır.
>
> **Çalışma yeri:** worktree `C:\tmp\wp-mdm-comp-ui-code`, dal `wp/mdm-comp-ui`, taban `origin/main` (`0bbb6eb33`). Commit bu dala;
> push YOK.

## 0. Kararlar

**Kullanıcı (2026-12-12):** Liste ekranı standart listeye çevrilir (yukarıdaki kapsam). Liste sayfalarında ortak standart
tasarımın (mockup) önüne geçer; tasarımdan yalnız içerik, sütunlar ve metinler alınır.

**CT (bu paketin varsayılanları; kullanıcı değiştirebilir):**

1. **Sunucu modu.** Rakip ürünler kiracının sınırsız ekleyebildiği bir kayıttır; kurala göre (`frontend-datatable-template.md`
   §Veri modeli) liste `data_mode: server` olur. Referans: **Golden Compact** ve aynı servisteki örnek **MDM Markalar**
   (`BrandsController` MDM + Web vekili).
2. **MDM liste ucu sunucu modu sözleşmesini öğrenir, eski şekli korur.** `GET api/mdm/competitor-products` bugün `page` /
   `pageSize` alıp `{ items, total, page, pageSize }` döner. Sözleşme parametreleri (`start`, `length`, `search`, `orderBy`,
   `orderDir`) **eklenir**; parametresiz ve `page`/`pageSize` ile çağrı bugünkü gibi çalışır. Yanıta `filteredTotal` eklenir;
   `total` anlamı sözleşmedeki gibi "kiracının tüm listesi" olur. ⚠ Bugün `total` süzülmüş sayıdır: eski `page`/`pageSize`
   çağrısında `total` bugünkü anlamını korur (yalnız sözleşme çağrısında yeni anlam) — Web'den başka tüketici yok, yine de
   bozulmaz.
3. **Dışa aktarma sunucudan.** Yeni uç `GET api/mdm/competitor-products/export?format=csv|xlsx&columns=…` + listenin kendi
   süzgeçleri; ortak `Diten.BuildingBlocks.ListExport` ile (MDM Markalar deseni). Yetki: **`mdm.competitor-products.read`**
   (bugün okuyan herkes ekrandan CSV indirebiliyor; yeni izin anahtarı açılmaz).
4. **Öneriler sekmesi kart listesi olarak kalır.** Öneri kartı benzer kayıtları ve karar durumunu gösteren bir karar yüzeyidir,
   düz tablo değil. Değişen yalnız: sekme ortak sekme kartına geçer, bekleyen sayısı sekme rozetinde (`wcn-tab-count`) durur.
5. **Form, detay, birleştirme ve öneri sayfaları dokunulmaz** (`Edit`, `Details`, `Merge`, `Proposal`, `Complete`,
   `ProposalMerge` yolları `competitor-pages.js`'ten çizilmeye devam eder). Bu yüzden doğrulayıcının `Create.cshtml` ve
   `_Form.cshtml` sapmaları **bilinen sapma** olarak kalır (dokunma protokolü madde 3; kullanıcı kararı).
6. **Kişi adları kimlikle.** Sayfa kişi aramasını aramasız ve kimliksiz yapıyor; Platform bunu 400 ile reddediyor (§Bağlam).
   Ekranda görünen kullanıcı kimlikleri toplanır, `ids=` ile en çok 10'arlı istenir. Düzeltme ortak çekirdekte yapılır; liste
   ve öteki sayfalar (detay, öneri) aynı yardımcıyı kullanır.
7. **Ülke süzgeci** `market` referans setinden gelir (sayfa bu seti zaten yüklüyor: `state.markets`). Seçenek adı kullanıcının
   dilinde ülke adı + kod.

**Kapsam dışı:**
- Form, detay, birleştirme ve öneri sayfalarının standarda çevrilmesi (sonraki iş; iş planına "bilinen sapma" olarak yazılır).
- `mdm-reimbursement-status` ve `market` setlerinin içeriği (referans veri).
- Rapor kullanım sayısı uç sözleşmesi (CRM `competitor-usage`); yalnız tüketilir.

## Bağlam (CT kod okuması, `0bbb6eb33`)

Kısaltmalar:
- **CPJ** = `frontend/Diten.Web/wwwroot/assets/js/MasterData/CompetitorProducts/competitor-pages.js`
- **CPC** = `frontend/Diten.Web/wwwroot/assets/js/MasterData/CompetitorProducts/competitor-core.js`
- **WC** = `frontend/Diten.Web/Controllers/MasterData/CompetitorProductsController.cs`
- **MS** = `services/Diten.MdmService/src/Diten.MdmService.Application/Features/CompetitorProducts/CompetitorProductService.cs`
- **MC** = `services/Diten.MdmService/src/Diten.MdmService.Api/Controllers/CompetitorProductsController.cs`

| Konu | Kök (dosya:satır) |
|---|---|
| Liste sayfası | `Views/MasterData/CompetitorProducts/Index.cshtml` yalnız `_Shell` çağırır; liste, başlık, sekmeler, süzgeçler, tablo ve sayfalama `CPJ:290-340` (`listHtml`, `recordsHtml`), satır `CPJ:347-362` (`rowHtml`). Başlık kendi `h4` + kırıntısı (`cp-head`, `cp-crumb`). |
| Sekmeler | `CPJ:297-299`: kendi `cp-tabs`; Öneriler sekmesi yalnız `perms.manage` ile; bekleyen sayısı `cp-count`. Ortak `Views/Shared/Components/Tabs/_TabCard.cshtml` + `wwwroot/assets/js/diten-tabs.js` kullanılmıyor. |
| Ülke süzgeci boş | `CPJ:308-314`: seçenekler yalnız ekrandaki satırların `countryPrices` pazarlarından toplanıyor; fiyatsız listede boş. Ülke kataloğu `CPJ:144-145` (`/reference-data/market/values` → `state.markets`) zaten yükleniyor ama süzgeçte kullanılmıyor. |
| 400 isteği | `CPJ:120-121`: `api('GET', '/people')` aramasız / kimliksiz → `WC:174-175` → Platform `api/v1/meetings/lookups/attendees` → `services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/DecisionMakerLookup.cs` (`MinimumSearchLength = 2`, `MaximumIds = 10`; ne arama ne kimlik → `SearchTooShort` 400). Ad kullanımı: `CPJ:97` (`who`). |
| Liste verisi | `CPJ:189-193`: `page`, `pageSize=25` + süzgeçler `WC:108-109` (sorgu dizesi olduğu gibi) → `MC:27-33` → `MS:76-102`: tüm kiracı listesi bellekte süzülür, ada göre sıralanır, `pageSize` 1–100. Yanıt `CompetitorListDto(Items, Total, Page, PageSize)` (`CompetitorProductModels.cs:112`); `Total` = süzülmüş sayı. |
| Dışa aktarma | `CPJ:934` `exportCsv()`: ekrandaki sayfayı tarayıcıda CSV yapar (yalnız görünen 25 satır). |
| Referans uygulama | MDM Markalar: `Diten.MdmService.Api/Controllers/BrandsController.cs` (`[HttpGet]` liste, `[HttpGet("export")]` `ListExportContract` ile) · Web `frontend/Diten.Web/Controllers/MasterData/BrandsController.cs:217-275` (start / length / search / orderBy / orderDir çevirisi) · Golden Compact `Views/DevEnablement/GoldenReferenceCompact/`, `wwwroot/assets/js/DevEnablement/GoldenReferenceCompact/`. |
| Testler | MDM `services/Diten.MdmService/tests/Diten.MdmService.Application.Tests/CompetitorProducts/CompetitorProductAcceptanceTests.cs` · Web `frontend/Diten.Web.Tests/Controllers/CompetitorProductsWebTests.cs`. |

## NE

### 1. MDM · liste ucu sunucu modu sözleşmesi
- `MC` liste eylemine ek sorgu parametreleri: `start`, `length`, `search`, `orderBy`, `orderDir`. Sözleşme çağrısı = `start` ya da
  `length` var. O zaman:
    - `length` 1…500, dışı 400; `orderDir` `asc` | `desc`, dışı 400; `orderBy` beyaz listesi: `name`, `company`, `status`,
      `updatedAt` (dışı 400). Sıralama daima `Id` ile biter.
    - `search` = bugünkü `q` ile aynı katlama ve alan (ad + takma adlar); ikisi birden gelirse `search` kazanır.
    - Yanıt `{ items, total, filteredTotal, page, pageSize }`: `total` = kiracının durum süzgecinden önceki listesi (önerilerin
      dışında), `filteredTotal` = süzgeç + arama sonrası. Ek alanlar sona eklenir; mevcut alan adları değişmez.
- Sözleşme dışı çağrı (`page` / `pageSize` ya da parametresiz) bugünkü sonucu bayt bayt aynı döner (`Total` = süzülmüş sayı).
- Süzgeç parametreleri değişmez: `productId`, `company`, `ingredient`, `market`, `reimbursement`, `status`, `includeProposed`.

### 2. MDM · dışa aktarma ucu
- `GET api/mdm/competitor-products/export?format=csv|xlsx&columns=…` + liste süzgeçleri, `search`, `orderBy`, `orderDir`.
  `[HasPermission(mdm.competitor-products.read)]`. Ortak `ListExportContract` / `ListExportWriter` / `ListExportColumnSet`
  (MDM Markalar deseni); `MaxRows` aşımı 413.
- Sütunlar: ad, takma adlar, şirket, etken maddeler, form, güç, ATC, rakip olduğu ürünler (ad), ülkeler (kodlar), fiyatlı ülke
  sayısı, durum, son değişiklik. Kişi ve rapor kullanım sayısı dışa aktarılmaz (kişi adı başka servisten gelir; kullanım CRM'in).
- Gateway: mevcut `api/mdm/competitor-products/{everything}` rotası (`gateway/Diten.ApiGateway/ocelot.json:4232-4240`) `export`'u
  kapsıyor (CT ölçümü); `ocelot.json` değişmez.

### 3. Web · vekil
- `WC` liste vekili sözleşme çağrısını olduğu gibi geçirir (MDM Markalar vekilinin çevirisini kopyalamaz — MDM artık sözleşmeyi
  kendisi anlıyor); yanıtı bileşenin beklediği zarfa çevirmek gerekiyorsa yalnız zarf.
- Yeni `GET api/records/export` vekili (`Read` izni) → MDM `export`.
- `api/people` vekili `ids` (ve `search`) sorgusunu geçirir; aramasız ve kimliksiz çağrıyı Platform'a göndermeden 400 döner.

### 4. Web · liste ekranı (Golden Compact, sunucu modu)
- `Index.cshtml`: Golden başlık (`div.mb-3 > h5.mb-0 + p.mb-0.text-muted` sayfa açıklaması; "Yeni" düğmesi yalnız `Manage`
  ile; salt okunur rozeti yalnız `Manage` yoksa). UAS-001 korunur: `Read` yoksa yalnız erişim uyarısı.
- Sekmeler: `_TabCard` (Kayıtlar · Öneriler). Öneriler sekmesi yalnız `Manage` ile; bekleyen sayısı rozeti. Sekme seçimi
  `?tab=proposals` ile açılabilir kalır (Work Center bağlantıları).
- Kayıtlar sekmesi: `_Filter.cshtml` (Golden satır içi daralan süzgeç) + `_DataTable.cshtml` (`_ListShell`,
  `data-dt-data-mode="server"`) + `index.js` (`DitenDataTable.createList({ dataMode: 'server', export: { mode: 'server', url } })`)
  + `_IndexL10n.cshtml` + `index.l10n.js`.
    - Süzgeçler: Bizim ürünümüz (seçim; `Read products` izni varsa), Şirket (metin), Etken madde (metin), Ülke (`market`
      setinden; ad + kod), Geri ödeme (`mdm-reimbursement-status` setinden), Durum (aktif / pasif).
    - Sütunlar (bugünkü sırayla): Ad (+ takma adlar), Şirket, Etken madde, Form ve güç, Bizim ürünler, Ülkeler (+ fiyatlı sayısı),
      Rapor kullanımı, Durum, Son değişiklik (kişi + tarih), İşlemler (detay; `edit` eylemi varsa düzenle).
    - Rapor kullanımı: tablo her çizildiğinde görünen satır kimlikleriyle bugünkü `api/usage` çağrısı (en çok 100 kimlik);
      izin yoksa "—".
    - Save View, sütun görünürlüğü, iskelet: Golden'ın kendi davranışı.
- Öneriler sekmesi: bugünkü kart listesi `competitor-pages.js`'ten (yalnız sekme yüzeyi değişir).
- `competitor-pages.js`'te liste moduna (`records` / `proposals` sekme yüzeyi) ait çizim kaldırılır; öteki modlar aynen kalır.

### 5. Web · kişi adları kimlikle (ortak)
- `CPC`'ye yardımcı: görünen kullanıcı kimliklerini toplar, önbellekte olmayanları `ids=` ile 10'arlı ister, sonucu `who` ile
  aynı biçimde gösterir. Liste (`index.js`), detay ve öneri sayfaları aynı yardımcıyı kullanır. Aramasız `/people` çağrısı
  hiçbir sayfada kalmaz.
- Platform 503 / 403 dönerse ad yerine bugünkü kısa kimlik gösterimi (`UserShort`), sayfa bozulmaz.

## KORU / YAPMA
- Form, detay, birleştirme, öneri ve tamamlama sayfalarının davranışına dokunma (§0.5).
- Mevcut MDM yanıt alan adları ve sırası değişmez; eski `page`/`pageSize` çağrısının sonucu değişmez.
- Yeni izin anahtarı, yeni yazma komutu, `ocelot.json` değişikliği YOK.
- Renkler `--bs-primary` ve tema değişkenlerinden; sabit lacivert / mor yok.
- Kullanıcıya görünen her yeni metin 7 dilde (en, tr, fr, es, zh, ar, ru) sayfa resx'ine (`CompetitorProductsIndex.*`);
  `ar` için sağdan sola çizim ölçülür.
- `competitor-products.css`'ten yalnız liste moduna ait kurallar kaldırılır; öteki sayfaların kuralları kalır.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
1. MDM: sözleşme çağrısı — `start=0&length=10&orderBy=name&orderDir=asc` → 10 satır, `total` ve `filteredTotal` doğru; `orderBy=x`
   → 400; `length=501` → 400; `orderDir=up` → 400; eşit adlı iki kayıt sayfalar arası kaymaz (`Id` son anahtar).
2. MDM: eski çağrı — `page=2&pageSize=25` ve parametresiz çağrı bugünkü yanıtı bayt bayt aynı döner (taban kaydıyla karşılaştır).
3. MDM: `market=TR` süzgeci + `search` birlikte; `filteredTotal` süzgeçli sayı, `total` süzgeçsiz.
4. MDM: dışa aktarma — csv ve xlsx; süzgeç uygulanır; `columns` geçersiz → 400; `MaxRows` aşımı 413; başka kiracının kaydı yok
   (kiracı izolasyonu testi).
5. Web vekil: `api/records` sözleşme sorgusunu geçirir; `api/records/export` `Read` ister (yoksa 403); `api/people` aramasız ve
   kimliksiz → 400, Platform'a istek gitmez; `ids=a,b` geçer.
6. Web: `verify_datatable_page.py . --area MasterData --module CompetitorProducts --api-profile proxy --reference compact --format gaps`
   → kalan sapmalar yalnız `Create.cshtml`, `_Form.cshtml` (bilinen sapma) ve ortak `personalizationClient` satırı.
7. Web (Node testi): ülke süzgeci seçenekleri `market` setinden gelir, satırlardan değil (fiyatsız listede de dolu); kişi yardımcısı
   11 kimliği iki istekte (10 + 1) ister, aramasız çağrı yapmaz.

**Sabotaj (kırmızıyı gör, geri al):**
- S-1: MDM'de `Id` son sıralama anahtarını kaldır → E2-1 eşit ad testi kırmızı.
- S-2: Ülke seçeneklerini yeniden satırlardan topla → E2-7 kırmızı.
- S-3: Kişi yardımcısını aramasız `/people`'a döndür → E2-5 ve E2-7 kırmızı.
- S-4: Eski çağrıda `Total`'ı süzgeçsiz sayıya çevir → E2-2 kırmızı.

### E4 (canlı, yerel filo; CT)
1. Rakip ürünler: başlık, sekme kartı, süzgeç kartı ve tablo Golden ile aynı görünüm (Markalar sayfasıyla yan yana).
2. Ülke süzgeci dolu (fiyatsız kayıtta da); seçince liste süzülür, sayfalama doğru.
3. Ağ: `api/people` 400 yok; kişi adları görünüyor.
4. Dışa aktarma: CSV ve Excel, süzgeçli; ekrandakinden fazla satır varsa hepsi dosyada.
5. Öneriler sekmesi (Manage): kartlar ve bekleyen sayısı rozeti; `?tab=proposals` bağlantısı sekmeyi açar.
6. Salt okunur kullanıcı (yalnız Read): "Yeni" yok, Öneriler sekmesi yok, satırda düzenle yok.
7. Form, detay, birleştirme sayfaları değişmemiş (önceki ekran görüntüsüyle karşılaştır).
8. `ar` dilinde liste sağdan sola, `en` ve `tr` metinleri tam.

## Mobil notu
Yok. Mobil rakip ürünleri MDM `lookup` ucundan okur; bu paket o uca dokunmaz.

## Açık konular
- Form, detay, birleştirme ve öneri sayfalarının standarda çevrilmesi: iş planına "bilinen sapma" satırı (sonraki iş).
- §0 CT varsayılanları (sunucu modu, dışa aktarma izni `read`, öneriler kart listesi) kullanıcı onayıyla kesinleşir.

## İstem (MDM-COMP-UI · tek istem)

```text
Görev: WP-MDM-COMP-UI — Rakip ürünler liste ekranı standarda geçer.
Paket: execution/domains/commercial-suite/work-packs/WP-MDM-COMP-UI-competitor-list-standard.md
Paketi baştan sona oku; §0 kararları, §NE 1–5, §KORU / YAPMA ve §Acceptance bağlayıcıdır. Bağlam tablosundaki
dosya:satır kökleri `0bbb6eb33` tabanına göredir (main değiştiyse önce kökleri yeniden ölç).

Çalışma yeri: `git worktree add C:\tmp\wp-mdm-comp-ui-code -b wp/mdm-comp-ui origin/main`.
Commit bu dala; push YOK, PR YOK.

Sıra:
1. Taban ölç: MDM Application testleri, Web testleri, mimari testler (geçen / kalan / atlanan);
   verify_datatable_page çıktısı (7 sapma); eski liste çağrısının (page=1&pageSize=25, parametresiz) yanıtını test
   verisiyle kaydet (E2-2 için).
2. MDM: §NE 1 ve §NE 2. Önce testler (E2 1–4), sonra kod. Referans: MDM BrandsController.
3. Web: §NE 3 vekil, §NE 5 kişi yardımcısı, §NE 4 liste ekranı (Golden Compact + _TabCard). Testler E2 5–7.
4. Yeni metinler 7 dilde, CompetitorProductsIndex.* resx'lerine.
5. Sabotaj: S-1…S-4, kırmızıyı gör, geri al.
6. Son ölçüm: taban farkı, build 0 hata, verify_datatable_page kalan sapmaları (beklenen: Create, _Form, ortak personalization).

DUR ve raporla:
- Paketteki bir dosya:satır kökü tutmuyorsa.
- Mevcut bir MDM yanıt alanının adı ya da sırası değişmek zorundaysa.
- Yeni izin anahtarı, yeni yazma komutu ya da ocelot.json değişikliği gerekiyorsa.
- Form / detay / birleştirme / öneri sayfalarında davranış değişikliği gerekiyorsa.

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); sabotaj sonuçları; verify_datatable_page
önce / sonra; paketten sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```
