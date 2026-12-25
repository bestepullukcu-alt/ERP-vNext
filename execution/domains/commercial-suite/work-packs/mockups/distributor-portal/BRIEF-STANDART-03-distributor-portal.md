# MOCKUP DÜZELTME 03 — Distribütör portalını proje ekran standardına çekme

> **İçerik, metin, hâller ve kurallar aynen kalır; yalnız görünüm standarda çekilir.**
> Hiçbir cümleyi, hâli, sınırı ya da akışı değiştirme. Yalnız yerleşimi ve bileşenleri değiştir.
> **Tek istisna 6. bölümdür:** kod paketinden gelen üç küçük içerik eki.

- **Tarih:** 2026-12-25 · **Düzeltilecek dosya:** distribütör portalı mockup'ı (tek HTML, ekran A–I). Aynı dosyayı güncelle.
- **01 ve 02 numaralı brief'lerin içerik kuralları geçerlidir.** 02'deki "görsel dilini koru" cümlesinin yerini bu belge alır.
- Üstteki "Mockup" denetim çubuğu kalır; ürünün parçası değildir.
- **Sol menü yok:** portal dış kullanıcı içindir, bu bilinçli karardır.
- Ölçüm kaynağı: ERP-vNext, commit `9e1511bc`. Yollar `frontend/Diten.Web/` altındadır; `.antigravity/` ile başlayanlar repo kökündedir. Çizmek için repoyu açman gerekmez; ölçüler 2. bölümde.
- Kural metni ile canlı ekran ayrılırsa **canlı ekran** örnek alındı; ayrılan yerler 4. bölümde.

## 1. Ekran ekran farklar

### 1.0 Bütün ekranlarda ortak

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| Kendi CSS sınıfları (`btn-p`, `btn-o`, `b-w`, `note`, `in`, `fi`, `dlg`…) | Bootstrap 5 / Sneat sınıfları (2. bölüm). Sayfaya özel CSS yazılmaz | `.antigravity/rules/frontend-standards.md` |
| `h1` 1,5rem, `h2` 1,125rem başlık | Sayfa başlığı `h5.mb-0`, altında `p.text-muted.mb-0`; bölüm başlığı `h6.card-section-title` | `Views/DevEnablement/GoldenReferenceCompact/Index.cshtml:33-36` |
| Başlığın üstünde "geri" bağlantısı | Başlığın **altında** gezinme yolu: "Fiyat listeleri > Bu sayfa" | `Views/DevEnablement/GoldenReferenceCompact/_Form.cshtml:12-32` |
| Kart: 1px kenarlık, 0,5rem köşe | `.card`: kenarlık yok, gölge var, köşe 0,375rem | `wwwroot/assets/vendor/css/core.css:4785` |
| Tarayıcının kendi `select` ve `type=date` alanı | select2 ve flatpickr | `Views/Commercial/PriceLists/_Form.cshtml:28-43` |
| Zorunlu alan işaretsiz | Etiketten sonra kırmızı `*`. "(isteğe bağlı)" yazıları kalır | aynı dosya `:20` |
| Altta ortada koyu bildirim, 3,5 sn | Sağ üstte renkli bildirim, 5 sn, kapatılabilir | `Views/Shared/_GlobalNotification.cshtml:4-94` |
| Kendi penceresi: simgesiz, düğmeler sağda yan yana | Onay penceresi ve form penceresi (2.8) | `Views/Shared/_GlobalConfirmation.cshtml:54-132` |
| Görünen "Yükleniyor…" ve genel çubuklar | Gelecek içeriğin biçiminde iskelet; yazı yalnız ekran okuyucuya | `Views/Shared/_TableSkeleton.cshtml:31-51` |
| Üst çubukta logo, dil, kullanıcı | Aynı üst çubuk bileşeni; dilin yanına **tema düğmesi** (açık, koyu, sistem) eklenir | `Views/Shared/_LayoutTenantShell.cshtml:424-552` |
| Yetkisi kaldırılmış hesap: kart içinde "Çıkış yap" düğmesi | Tek kart: kilit simgesi, başlık, cümle. Çıkış kullanıcı menüsünde | `Views/Shared/_AccessDenied.cshtml:52-56` |
| 720 px altında satırlar karta dönüşür | Tablo tablo kalır; sığmayan sütun baştaki "+" ile açılan pencerede görünür | `wwwroot/assets/js/dt-defaults.js:601-611` |

### 1.A Fiyat listelerim

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| "Yeni fiyat listesi" başlığın sağında | **Tablo araç çubuğunun en sağında** `btn btn-primary` + `bx-plus`. İlk giriş boş hâlindeki düğmeler kalır | `dt-defaults.js:1503-1505` |
| Hep açık, ayrı süzgeç kartı; seçince hemen uygular | Süzgeç simgesiyle açılan, **tablo kartının içinde**, araç çubuğunun altında satır. "Uygula" ve "Sıfırla" ile çalışır | `Views/Commercial/PriceLists/_Filter.cshtml:9-37` |
| "Kimin için" ve "Durum" tekli seçim | Çoklu seçim (UI-021); etiket, alanın yer tutucusudur | `Views/DevEnablement/GoldenReferenceSlim/_Filter.cshtml` |
| Düz tablo: arama, sütun seçimi, sayfalama yok | Golden Compact tablo (2.3) | `Views/Commercial/PriceLists/_DataTable.cshtml:8-29` |
| Satır sonunda yazılı düğme (Devam et, İncele, Aç) | "Kimin için" hücresi bağlantı olur; son sütunda tek simge düğme. Onaylı yazı `title` ve `aria-label` olur | `wwwroot/assets/js/Commercial/PriceLists/index.js:114-127` |
| Tablo kartının içinde "Bütün listeler · N liste" başlığı | Başlık tablo kartının **üstünde** `h6.mb-0`; sayı altında `text-muted small` | `Views/Commercial/PriceLists/Index.cshtml:31-35` |
| "Onayınızı bekleyen" kutusu | `alert alert-warning` + simge; "İncele" düğmesi kalır | 2.7 |
| "Şu an kullanılan listeler" | `card` + `card-section-title`; içi `row g-4`, her kayıt `col-12 col-md-4` | 2.5 |

### 1.B Fiyat listesi girişi

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| Alttan yapışık çubukta dört düğme | Başlığın sağında: Taslağı sil (`btn-label-danger`), Kaydet ve Denetle (`btn-label-primary`), en sonda Yayımla (`btn-primary`). Kayıt durumu başlığın altında rozet. 992 px altında alttan çubuk kalabilir | `Views/Commercial/PreOrders/_Form.cshtml:20-31`; dar ekran: `wwwroot/assets/js/WorkCenterNext/app.js:2713` |
| "Excel yükle" | `btn btn-label-primary` + `bx-import`, başlıkta. Araç çubuğuna konmaz | `Views/Commercial/PriceLists/Index.cshtml:36-39` |
| Tablo içinde simgesiz kutular | **Satır ızgarası:** üstte bir kez sütun başlıkları, her satırda simgeli alanlar, sonda çöp kutusu. Dar yerde her satır etiketli bloğa döner | `wwwroot/assets/js/Commercial/PreOrders/preorders-ui.js:174-207`; ölçüler `preorders.css:14-150` |
| "Satır ekle" kart başlığında | Satırların altında, solda: `btn btn-sm btn-label-primary mt-3` + `bx-plus` | `Views/Commercial/PriceLists/_Form.cshtml:55` |
| Eski fiyat ve "Değişti / Yeni" işareti | Yeni değerin altında küçük, soluk, üstü çizili eski değer; standart rozet | `wwwroot/assets/js/Commercial/Pricing/pricing-ui.js:53-76` |
| Dört alan + Not, 4 sütun | Aynı alanlar `row g-3` içinde `col-12 col-md-6 col-xl-3`; Not `col-12` | `Views/Commercial/PriceLists/_Form.cshtml:15-46` |
| "Önceki / Sonraki" düğmeleri | Solda "1–25 / N" bilgisi, sağda ok ve sayfa numaraları | `dt-defaults.js:567-595` |

### 1.C Excel yükleme

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| İki büyük şablon düğmesi | İki `btn btn-label-secondary` + `bx-download`; açıklama altında küçük yazı; "Önerilen" rozeti kalır | 2.4 |
| Kesikli çizgili bırakma alanı | `.diten-field` içinde `bx-spreadsheet` simgeli dosya alanı; altında sınır yazısı; "Yükle" düğmesi. (Karar: 4. bölüm, madde 4) | `Views/Commercial/PriceLists/Import.cshtml:64-88` |
| Madde işaretli hata listesi | Üstte `alert alert-danger`, altında "Satır" ve "Hata" sütunlu tablo; düğmeler sağ altta | aynı dosya `:92-107` |
| İki kart yan yana | Kalabilir. `row g-4`, `col-12 col-lg-6`; başlıklar `card-section-title` | |

### 1.D Denetim ve yayım onayı · 1.F Onayınızı bekleyen liste

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| Simgesiz sekmeler, sayı kalın yazı | Simgeli hap sekmeler, **kendi kartında** (2.6). Sayı parantezde ya da küçük rozette; kırmızı köşe rozeti yalnız "sizi bekleyen iş" demektir, burada kullanılmaz | `Views/Shared/Components/Tabs/_TabCard.cshtml:19-41` |
| Alttan çubuk: Taslağa dön, Yayımla | Başlığın sağında: Taslağa dön (`btn-label-secondary`), Yayımla (`btn-primary`). Kilit nedeni düğmenin yanında değil, uyarı kutusunda yazar | `_Form.cshtml:12-32` (Golden) |
| Alttan çubuk: Reddet, Onayla | Başlığın sağında: Reddet (`btn-label-danger` + `bx-undo`), Onayla (`btn btn-success` + `bx-check`) | `pricing-ui.js:41-45` |
| Uyarı kutusunda onay kutusu | `alert alert-warning` içinde `form-check`; "Eşiği değiştir" `btn btn-sm btn-label-secondary` | 2.7 |
| Ret penceresi: hata tıklayınca çıkar | Gerekçe yazılana kadar düğme **kapalı** | `Views/Commercial/PreOrders/_ReasonModal.cshtml:10-28` |
| Fark tablosu | `table table-sm align-middle`; ad üstte, kod altında `small text-muted`; fark rozeti ayrı sütun | `pricing-ui.js:53-76` |

### 1.E Liste ayrıntısı

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| "Excel'e aktar", "Geri al" | Başlığın sağında `btn-label-secondary` + `bx-download`, `btn-label-danger` + `bx-undo` | `Views/Commercial/PriceLists/Details.cshtml:31-45` |
| Dört sütunlu bilgi kartı | `dl.row.g-2`, her bilgi `col-6 col-md-3`; başlık `small text-muted` | `wwwroot/assets/js/Commercial/PriceLists/details.js:35-38` |
| Sabit 19rem "Geçmiş" sütunu | `row g-4`: ürünler `col-12 col-lg-8`, geçmiş `col-12 col-lg-4`. Geçmiş temanın `ul.timeline` listesidir | `wwwroot/assets/js/Recall/case-detail.js:399` |

### 1.H Ayarlar

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| 36rem dar kart | Kart tam genişlik; alan `col-12 col-md-6` | `.antigravity/rules/frontend-form-template.md` |
| "Kaydet" kartın içinde | Başlığın sağında `btn btn-primary` | Golden `_Form.cshtml:12-32` |
| Kalıcı yeşil "Kaydedildi" kutusu | Sağ üst bildirim; aynı metin (iki sınırı söyler) | `_GlobalNotification.cshtml` |

### 1.I Ortak giriş

| Bugün mockup'ta | Standartta | Örnek |
|---|---|---|
| Logo üst çubukta, kart 27rem | Logo **kartın içinde, ortada**, 60 px yüksek. Kart en çok 460 px, sayfanın ortasında | `Views/Account/Login.cshtml:85-104` |
| `h1` başlık | `h4.mb-2` ve altında `p.mb-4` | aynı |
| Şifrede göster/gizle yok | Sağda göz simgesi (`bx-hide` / `bx-show`) | `Login.cshtml:114-117` |
| "Kodu yeniden gönder" çerçeveli düğme | Ortada bağlantı düğmesi `btn btn-link p-0`; geri sayım metni kalır | `Login.cshtml:155-161` |
| Şirket seçimi: büyük düğmeler | `.choice-box` seçenek kutuları (2.4) | `Views/CRM/StrategyTemplates/_Form.cshtml:203` |
| İlk şifre, şifre değiştir | Aynı kart düzeni; düğme tam genişlik | `Views/Account/ResetPassword.cshtml:53-105` |

"Beni hatırla" kutusu **ekleme**: 8 saatlik oturum kuralıyla çelişir. "Taslak" etiketi ve dil seçimi kalır.

### 1.G E-postalar

Sayfa standardı e-postaya uygulanmaz; dokunma. Üründe ortak bir e-posta çerçevesi var (`services/Diten.AuthService/.../EmailTemplates/`); görünümü bu denetimde ölçülmedi.

### 1.Z Zaten uyanlar (dokunma)

Açık/koyu tema anahtarı · `--bs-primary` değişkeni · Public Sans yazı tipi · boxicons · alan başında simge · rozette simge ve yazı birlikte · sağdan sola uyum · azaltılmış hareket · klavye odağı · 7 dil listesi · alan hatasının alanın altında olması · E'de durum rozetinin başlığın altında olması · sol menünün olmaması.

## 2. Ortak bileşen ölçüleri

### 2.1 Temel
- **Renk:** koda renk yazma. Birincil renk `var(--bs-primary)`; diğerleri tema değişkenleri. Koyu tema `data-bs-theme="dark"`.
- **Yazı:** Public Sans, gövde 0,9375rem. Köşe 0,375rem. Kart iç boşluğu 1,5rem (`p-4`).
- **Kabuk:** solda menü yok. `layout-wrapper layout-content-navbar layout-without-menu` › üst çubuk `layout-navbar container-xxl navbar-detached … bg-navbar-theme` › içerik `container-xxl flex-grow-1 container-p-y`. İçerik en çok 1440 px.
- **Yön:** `ms/me`, `ps/pe`, `text-end` kullan; `left/right` yazma.

### 2.2 Sayfa başlığı
- **Liste sayfası:** `div.mb-3` › `h5.mb-0` + `p.mb-0.text-muted`. "Yeni…" düğmesi burada **değil**, tablo araç çubuğundadır.
- **Form ve ayrıntı:** `d-flex align-items-center justify-content-between mb-3`.
  - Sol: `h5.mb-0`, altında `ol.breadcrumb.mb-0` ("Liste adı > Bu sayfa"; son öğe `active text-primary`). "Ana sayfa" öğesi yok.
  - Sağ: `d-flex gap-2`; önce Vazgeç/Geri (`btn btn-label-secondary`), **en sonda tek** `btn btn-primary`. Aynı düğme sayfanın altında yinelenmez.

### 2.3 Tablo (Golden Compact)
- **Kart:** `div.card` › `div.card-datatable.table-responsive` › `table.table.border-top`.
- **Sütun sırası:** boş kontrol sütunu ("+") › veri sütunları › en sağda "İşlemler" (`text-end pe-3`, dar). Seçim kutusu yok.
- **Başlık satırı:** BÜYÜK HARF, 0,8125rem, zemin boyasız. Hücre boşluğu 0,782rem × 1,25rem.
- **Araç çubuğu, sol:** satır sayısı seçimi (10, 25, 50, 100).
- **Araç çubuğu, sağ, bu sırayla:**
  1. Arama kutusu
  2. Sütun görünürlüğü: `btn btn-icon btn-label-secondary` + `bx-show` (768 px altında gizli)
  3. Süzgeç: `btn btn-icon btn-label-secondary` + `bx-filter-alt`
  4. "Görünümü kaydet": yalnız görünüm değişince çıkar. Mockup'ta çizme.
  5. "Yeni…": `btn btn-primary` + `bx-plus` (576 px altında yalnız simge; kural metni 768 der)
- "İşlem" (yazdır, CSV, PDF…) menüsünü **çizme**: portal kurallarında liste dökümü yok; standart da yetki yoksa menüyü kaldırıyor.
- **Alt satır:** solda kayıt bilgisi, sağda ok ve sayfa numaraları.
- **İşlem sütunu:** ilk işlem simge düğme (`btn btn-icon`, `title` + `aria-label`); birden çoksa kalanlar `bx-dots-vertical-rounded` menüsünde.
- **Boş hâl:** tablonun içinde, ortada: 2rem birincil renk simge, kalın başlık, soluk açıklama, varsa düğme.

### 2.4 Süzgeç, form alanı, simge
- **Süzgeç satırı:** `d-flex flex-wrap align-items-center gap-3`, tablo kartının içinde, `px-3 pb-3`. Seçim alanı 188 px, tarih alanı 172 px. Etiket ayrı yazılmaz, yer tutucudur. Sağda `ms-auto`: "Uygula" (`btn btn-sm btn-primary`), "Sıfırla" (`btn btn-sm btn-label-danger`). 576 px altında alanlar tam genişlik, iki düğme eşit genişlikte.
- **Izgara:** kartlar arası `row g-4`, alanlar arası `row g-3`. Formu ortaya daraltma.
- **Bölüm başlığı:** `h6.card-section-title.mb-4` + simge; büyük harf, 600, simge birincil renk 1,125rem.
- **Alan:**
```html
<label class="form-label fw-medium" for="x">Etiket <span class="text-danger">*</span></label>
<div class="diten-field">
  <i class="bx bx-calendar diten-field-icon" aria-hidden="true"></i>
  <input class="form-control" id="x">
</div>
<div class="invalid-feedback">…</div>
```
- **Simge kuralı:** her alanda simge vardır (açma/kapama düğmesi hariç); ikincil renk, 1rem, baştan 0,9375rem içeride. Çok satırlı alanda üstte durur. Alan yüksekliği yaklaşık 38 px.
- **Bu mockup için simgeler:** kimin için `bx-store`, para `bx-money`, tarih `bx-calendar`, not `bx-note`, ürün `bx-capsule`, KDV `bx-receipt`, dosya `bx-spreadsheet`, e-posta `bx-envelope`. Seçim önerimdir; aynı anlam her ekranda aynı simgeyi alsın.
- **Seçenek kutusu (`.choice-box`):** kenarlıklı kutu, iç boşluk 0,875rem × 1rem, solda radyo; seçilince kenarlık birincil renk, zemin hafif boyalı.

### 2.5 Düğmeler
| Anlam | Sınıf |
|---|---|
| Sayfanın tek ana işi | `btn btn-primary` |
| İkincil iş | `btn btn-label-primary` |
| Vazgeç, geri | `btn btn-label-secondary` |
| Sil, reddet, geri al | `btn btn-label-danger` (onay penceresinin içinde `btn btn-danger`) |
| Onayla | `btn btn-success` |

Çalışmayan düğme çizilmez. Yetki yoksa düğme gri değil, hiç yoktur.

### 2.6 Rozet ve sekme
- **Rozet:** `badge bg-label-{ton} d-inline-flex align-items-center gap-1 text-nowrap` + simge + yazı.

| Yazı (onaylı, aynen) | Ton | Simge |
|---|---|---|
| Taslak | secondary | `bx-edit-alt` |
| Onayınızı bekliyor | warning | `bx-time-five` |
| Yürürlükte | success | `bx-check-circle` |
| İleri tarihli | info | `bx-calendar` |
| Eski | secondary | `bx-history` |
| Süresi doldu, kullanılıyor | warning | `bx-error` |
| Geri alındı | danger | `bx-undo` |
| Fark: eklenen / değişen / çıkan / aynı | success / warning / danger / secondary | |

  İlk beş satır bizim fiyat listesi ekranındaki karşılıklardır (`wwwroot/assets/js/Commercial/Pricing/pricing-core.js:15-22`). "Süresi doldu" ve "Geri alındı" orada yoktur; mockup'ın tonu korundu.
- **Sekme:** `div.card.mb-3.wcn-tabcard.diten-tabcard` › `card-body p-3` › `ul.nav.nav-pills.gap-2.flex-wrap.mb-0.wcn-tabs` › `button.nav-link.border.shadow-none`; her sekmede simge (1,1rem) ve yazı (0,8125rem, 500), yükseklik 2,375rem. Etkin sekme birincil renk dolu. 768 px altında yalnız simge kalır; ad `aria-label` ve `title` olur.
- **Sekme simgeleri (önerim):** Değişen `bx-transfer`, Eklenen `bx-plus-circle`, Çıkan `bx-minus-circle`, Aynı kalan `bx-check`.

### 2.7 Satır içi uyarı
`alert alert-{danger|warning|info|success} d-flex gap-2 align-items-start` + `bx` simge + metin; düğme sağda. Hatada `role="alert"`, ötekilerde `role="status"`.

### 2.8 Pencere ve bildirim
- **Onay penceresi** (sil, geri al, yayımla): 400 px, iç boşluk 1,5rem, `rounded-4 shadow-lg`. Üst satır: renkli simge dairesi + `fs-5 fw-bold` başlık, sola yaslı. Gövde `small text-muted`. Düğmeler iki uçta: solda Vazgeç (`btn-label-secondary`), sağda işlem (silmede `btn-danger`, uyarıda `btn-warning`, onayda `btn-success`, diğerinde `btn-primary`).
- **Form penceresi** (gerekçe, eşik, üç düğmeli "ayrılma" penceresi): `modal-dialog-centered`; başlıkta `h5.modal-title` + kapatma çarpısı; gövdede açıklama, zorunlu alan `*`; altta Vazgeç ve `btn-primary`.
- **Bildirim:** sağ üst, 320–420 px, 5 sn, kapatma çarpılı; başarı yeşil, hata kırmızı, uyarı turuncu, bilgi mavi.

### 2.9 Yükleniyor, hata, yetkisiz
- **Yükleniyor:** sayfanın gerçek yerleşimindeki kutuların gri, parlayan hâli. Tablo için: araç çubuğu satırı (arama 14rem × 2,25rem, düğmeler 6rem), başlık çubuğu 2,5rem, 6 satır, alt satır. "Yükleniyor" yazısı görünmez, `visually-hidden role="status"` olur. Dönen simge yok.
- **Hata:** yükleniyordan ve boştan ayrı görünür: `alert alert-danger` + "Yeniden dene" (`btn btn-sm btn-label-primary`).
- **Yetkisiz:** tek kart, en az 20rem yüksek, ortada 2,5rem `bx-lock-alt` (ikincil renk, kırmızı değil), `h5`, `p`. Sayfanın başka hiçbir parçası çizilmez.

## 3. Bitiş denetimi

Her maddeyi deneyip sonucunu yaz.
1. Metinlerin önceki sürümle farkı alındı; yalnız `*` işareti, tablo araç çubuğu, sayfalama, tema düğmesi yazıları, 4. bölümün istediği değişiklikler ve 6. bölümün üç eki farklı.
2. A–I'nın bütün hâlleri denetim çubuğundan hâlâ açılıyor.
3. Kendi düğme, rozet, kart ve pencere sınıfı kalmadı; renk kodu yalnız tema değişkenlerinin tanımında var.
4. `--bs-primary` değiştirilince bütün birincil parçalar birlikte değişiyor.
5. A'da süzgeç kapalı başlıyor; "Uygula"ya basmadan tablo değişmiyor; "Yeni fiyat listesi" araç çubuğunda.
6. Her form alanında simge, her zorunlu alanda `*` var.
7. Her form ve ayrıntı sayfasında başlığın sağında, en sonda bir tek ana düğme var (F'de yeşil "Onayla").
8. Sekmelerin hepsinde simge var; 390 px'te yalnız simge kalıyor ve ad ekran okuyucuya gidiyor.
9. Gerekçesiz ret gönderilemiyor; düğme kapalı duruyor.
10. Görünen "Yükleniyor" yazısı kalmadı; boş, yükleniyor, hata ve yetkisiz hâlleri birbirinden farklı.
11. 390 px'te sayfa yatay kaymıyor; 2.000 satırlık liste sayfalı; Arapça görünüm bozulmuyor; koyu tema tam.

## 4. Standart ile iş kararının çeliştiği yerler

Karar gelene kadar **öneriyi** uygula.

| # | İş kararı / mockup | Standart | Öneri |
|---|---|---|---|
| 1 | Excel ile yükleme var | Liste ekranında içe aktarma düğmesi yasak (`.antigravity/rules/frontend-datatable-template.md:25`, BL-441) | **Excel kalsın.** Bizim fiyat listesi ekranında da başlıkta var. Araç çubuğuna konmasın |
| 2 | Satır sonunda yazılı düğme | Simge düğme ve ⋮ menü | **Standart.** Yazı `title` olur. "Onayınızı bekleyen" kutusunda yazılı düğme kalır |
| 3 | Uzun listede düğmeler hep görünür (alttan çubuk) | Düğmeler başlığın sağında | **Standart;** 992 px altında alttan çubuk kalsın (görev detayında örneği var) |
| 4 | "Dosya seçin ya da buraya bırakın" metni onaylı | Canlı ekranda yalnız dosya alanı var, bırakma alanı yok | **Dosya alanı.** Metin "Dosya seçin" olur; bırakma çalışmayacağı için "ya da buraya bırakın" çıkar |
| 5 | Kaldırılmış hesapta "Çıkış yap" düğmesi | Yetkisiz kartında düğme yok | **Standart.** Çıkış kullanıcı menüsünde kalır |
| 6 | "Dosya okunuyor", "Liste denetleniyor" yazıları onaylı | "Yükleniyor" yazısı ve dönen simge yasak | Bunlar sayfa açılışı değil, süren işlemdir. **Metin kalsın, dönen simge yerine iskelet.** Bu durum için açık bir standart bulamadım |
| 7 | Girişte dil seçimi var | Canlı giriş sayfasında yok | **Kalsın**, kartın üstünde sağda |
| 8 | Giriş alanlarında simge var | Form kuralı her alanda simge ister; canlı giriş sayfasında yok | **Simge kalsın**, şifrede göz simgesi eklensin |
| 9 | Mockup rozet yazısını okunur olsun diye koyulaştırmış | Standart rozetlerde yazı soluk: açık temada uyarı 1,7, başarı 1,6 (kuralın istediği 4,5) | **Standart sınıfı kullan.** Düzeltme temada, bütün ürün için ayrı iş olmalı |
| 10 | Portalda "?" yardım düğmesi yok | İki iç kabukta her sayfada var | **Şimdilik çizme.** Yardım metni yazılmadı; sahip kararı gerekir |

**Kural metni ile canlı ekranın ayrıldığı yerler** (canlıyı uygula): `premium-modal-standard.md` ortada 80 px simge ve 2,5rem boşluk diyor, canlı pencere 2.8'deki gibidir. `frontend-details-template.md` `h4` ve "Ana sayfa" öğesi diyor, canlı ayrıntı sayfası 2.2'deki gibidir. Yalnız iki yerde canlı fiyat listesi değil kural (Golden) uygulandı: süzgeci tekli seçimdir, form düğmeleri sayfanın altındadır.

## 5. Emin olunmayanlar

- Portalın adresi ve kabuğu kararlaşmadı (paket kararı S-D). Menüsüz düzen temanın hazır `layouts-without-menu` örneğinden alındı; üründe çalışan bir örneği yok.
- "Görünümü kaydet" ve sütun tercihi iç kullanıcı içindir; dış kullanıcıda çalışacağı ölçülmedi.
- Fiyat satırı ızgarası ön siparişin altı sütunundan alındı. Buradaki sütun sayısı daha çok; 1440 px'te sığdığı mockup'ta denenmeli. Sığmazsa KDV ve satır numarası daraltılır, simge kaldırılmaz.
- Ölçüler kod okunarak alındı; ürün çalıştırılıp ekran görüntüsüyle karşılaştırılmadı.

## 6. Üç küçük içerik eki

Bunlar 01 ve 02 numaralı brief'lerde yoktu. Metinler öneridir.

1. **Taslak zaten yayımlanmış (B ve D).** Bağlantı tam yayım anında koparsa liste yayımlanmış, sayfa ise taslakta kalmış olabilir. Kullanıcı kaydetmek, silmek ya da yayımlamak isteyince bilgi kutusu çıkar, düğmeler kaybolur: "Bu taslak zaten yayımlandı. Liste yürürlükte." + "Listeyi aç". İleri tarihli listede: "Bu taslak zaten yayımlandı. Liste {tarih} günü başlayacak."
2. **Yayım sürüyor (D).** Aynı taslak başka bir pencerede yayımlanıyorsa: "Bu liste şu anda yayımlanıyor. Birkaç dakika sonra yeniden deneyin." Sayfada bu hâl varsa aynen bırak.
3. **Distribütör ürün kodu çakışması (C ve D).** Ekranda bu kod düzenlenemez; hata metni çözümü söyler: "XF-118 kodunuz başka bir ürüne bağlı. Dosyada bizim ürün kodumuzu düzeltip yeniden yükleyin."
