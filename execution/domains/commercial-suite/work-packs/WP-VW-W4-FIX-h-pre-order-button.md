# WORK PACKAGE — WP-VW-W4-FIX-h · Eczane raporundan ön sipariş açma — 2026-12-26

> **Durum: KARARLAR ONAY BEKLİYOR.** Paketin yazılmasını kullanıcı (Beste) 2026-12-26'da istedi. Kod isteminin kullanıcı tarafından başlatılması K-h1…K-h5'in kabulüdür.
> - **Ebeveyn:** MOD-0155-FU02 Visit Report ve MOD-0168-FU01 ön sipariş. Yeni MOD / FU kimliği açılmaz.
> - **Kaynak:** WP-VW-W4-FIX-f ekran denemesi (CT, 2026-12-26).
> - **Bağımlılık:** WP-VW-W4-FIX-f main'e girdikten sonra başlar (ortak dosya `pharmacy-report.js`). WP-VW-W4-FIX-g'den ve MOD-0156-FU04 / FU05'in `form.js` dilimlerinden önce birleşir.

## Bugün (ölçüm: `origin/main` @ `5f2784028`)

| Konu | Kök |
|---|---|
| Düğme kapalı, "Yakında" rozetli | `frontend/Diten.Web/wwwroot/assets/js/CRM/PharmacyReport/pharmacy-report.js:272-274` |
| Kapalı düğmeyi sabitleyen test | `frontend/Diten.Web.Tests/Controllers/VwW4PharmacyThresholdsWebTests.cs:360-364` |
| Ön sipariş sayfası var ve ziyaret kimliği alıyor | `PreOrdersController.cs:109-116` (`GET /Commercial/PreOrders/Create?visitId=`) |
| Form ziyareti gövdeye yazıyor, eczaneyi doldurmuyor | `Commercial/PreOrders/form.js:309`, `:431` |
| Ziyaretin eczanesini okuma örneği | `PharmacyReportController.cs:181-203` |

## 0. Kararlar (CT önerisi)

- **K-h1:** Düğme açılır ve `/Commercial/PreOrders/Create?visitId={plannedVisitId}` adresine gider.
- **K-h2:** Düğme yalnız `commercial.pre-orders.create` izni olana çizilir. İzni olmayan düğme de rozet de görmez.
- **K-h3:** Raporda kaydedilmemiş değişiklik varsa önce taslak kaydedilir. Kayıt başarısızsa sayfadan çıkılmaz, hata gösterilir. Gönderilmiş (salt okunur) raporda doğrudan gidilir.
- **K-h4:** Ön sipariş formu ziyaretin eczanesini dolu açar; temsilci değiştirebilir. Ziyaret okunamazsa ya da eczane ziyareti değilse form bugünkü gibi boş açılır.
- **K-h5:** "Ön sipariş yok" metni kalkar: sayfa bu ziyaretin siparişlerini okumuyor, sipariş açıldıktan sonra yanlış bilgi verirdi. Yerine: "Bu ziyaret için ön sipariş açabilirsiniz."

**Kapsam dışı:** raporda ziyaretin siparişlerini listelemek; rapordaki ürünleri siparişe taşımak; hekim raporu; mobil; sunucu (CRM) değişikliği.

## NE

1. `PharmacyReportController` ve görünümü: `CanCreatePreOrder` bayrağı (`data-can-create-pre-order`).
2. `pharmacy-report.js`: K-h1, K-h2, K-h3, K-h5. Dosya başındaki "PASSIVE — soon" açıklaması düzeltilir.
3. `PreOrdersController`: yalnız `commercial.pre-orders.create` ile çalışan, ziyaretin eczanesini `{ id, text }` döndüren vekil okuma. Ziyareti ve eczaneyi çağıranın kendi yetkisiyle okur. Eczane, eczane seçicisinin bu kullanıcıya gösterdikleri arasında değilse boş döner; erişimi genişletmez. Yeni ağ geçidi rotası yok.
4. `form.js`: yalnız YENİ siparişte ve `data-visit-id` doluyken eczaneyi seçer, ardından seçimdeki olağan akış (`changed`, `loadPrevious`) çalışır.
5. Metinler 7 dilde; kullanılmayan `Soon` ve `OrderSoonHint` anahtarları (başka kullanan yoksa) silinir.

## KORU / YAPMA

- Rapor gövdesi, tamlık kuralları, 60 dakika kuralı ve CRM uçları değişmez. Denetimli komut eklenmez.
- `ocelot.json`, `_Layout.cshtml` ve `.antigravity/**` değişmez. Sabit renk yazılmaz.
- Temsilciye strateji şablonu ya da kampanya gösterilmez.

## Acceptance

| # | Ölçüt | Sabotaj |
|---|---|---|
| AC-1 | İzin varken düğme etkin ve hedef adres doğru `visitId` taşır. | `visitId` çıkarılırsa kırmızı. |
| AC-2 | İzin yokken düğme ve "Yakında" çizilmez. | İzin koşulu silinirse kırmızı. |
| AC-3 | Kaydedilmemiş değişiklikte önce taslak kaydı, sonra gezinme; kayıt hatasında gezinme yok. | Kaydı beklemeden gezinilirse kırmızı. |
| AC-4 | Salt okunur raporda taslak kaydı çağrılmaz. | Koşul silinirse kırmızı. |
| AC-5 | Yeni siparişte eczane dolu gelir; var olan siparişte vekil okuma çağrılmaz. | Yeni sipariş koşulu silinirse kırmızı. |
| AC-6 | Vekil okuma: izinsiz 403; başka kiracının ziyareti ya da kullanıcının seçemeyeceği eczane boş / 404, ad sızmaz. | Seçici denetimi silinirse kırmızı. |
| AC-7 | Yeni metin 7 dilde var. | Bir dilden silinirse kırmızı. |

`VwW4PharmacyThresholdsWebTests.cs:360-364` bilerek değişir; başka mevcut test değişmez. Taban ölçülür, yalnız fark raporlanır.

**E4 (CT, kullanıcıyla):** rapordan düğmeye bas → ön sipariş formu eczane dolu açılır → geri dönünce taslak duruyor; izinsiz kullanıcıda düğme yok; Arapça ve 390 px.

## İstem

```text
Görev: WP-VW-W4-FIX-h — eczane raporundan ön sipariş açma.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-h-pre-order-button.md. Baştan sona oku; K-h1…K-h5, NE, KORU / YAPMA ve Acceptance bağlayıcıdır. Satır numaraları kayabilir, içerikle doğrula.
Ön koşul: WP-VW-W4-FIX-f origin/main'de olmalı (pharmacy-report.js içinde "stock-qty" ara). Yoksa DUR ve yaz.
Çalışma yeri: git worktree add C:\tmp\vw-w4-fix-h-code -b wp/vw-w4-fix-h origin/main. Commit bu dala, yalnız açık dosya yoluyla stage. Push ve PR YOK. Ana klasöre, git ayarlarına ve başka worktree'lere dokunma.
Sıra: taban ölç (Web testleri) → testler → kod → her sabotajı uygula, kırmızıyı gör, geri al → son ölçüm.
CRM servisinde değişiklik gerekirse DUR ve yaz.
Rapor: commit SHA, değişen dosyalar, testler (geçen / kalan / atlanan, tabana göre fark), sabotaj tablosu, ölçülemeyenler.
```
