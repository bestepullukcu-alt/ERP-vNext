---
description: "FRONT-001 — Diten.Web Frontend Katmanı Zorunlu Kodlama ve UI/UX Standartları"
---

# Frontend Standards (Diten ERP vNext)

Bu dosya, projenin mimari bütünlüğünü korumak için belirlenmiş **kod yazım standartlarını** ve **yapısal düzeni** tanımlar. Tüm ajanlar bu kurallara uymak zorundadır.

---

## 1. Controller Standartları (C#)

Controller katmanı navigasyon odaklı ve "ince" (thin) tutulmalıdır.

*   **Attribute Routing:** Route tanımları action üzerinde açıkça belirtilmelidir.
    *   *Kural:* `[Route("module-name/page-name")]` gibi anlaşılır ve modül ismini içeren route'lar tercih edilmelidir.
    *   *Kritik Kural:* Tüm Razor sayfalarındaki linklerde (`<a>` etiketleri) `asp-controller` ve `asp-action` attribute'ları birlikte ve açıkça belirtilmelidir. Tek başına `asp-action` kullanımı Route çözümleme hatalarına neden olabilir.
*   **Minimal Logic:** Controller içinde iş mantığı veya veri manipülasyonu yapılmamalı; sadece ilgili View döndürülmelidir.
*   **Thin Action (No-ViewModel):** Action metotları asla C# `ViewModel` nesnesi doldurmamalıdır. Controller sadece boş bir "UI Shell" (Razor View) döndürmekle görevlidir. 
    *   *Kritik Kural:* Veri (Tablo verisi, Lookup/Drowdown listeleri, Detay bilgileri) asla Razor tarafında `@model` ile taşınmaz; tamamı AJAX/Fetch ile frontend tarafında yönetilir.

---

## 2. Partial View Standartları (Razor)

Karmaşık ekranların yönetilebilirliğini artırmak için **Partial View** yapısı standarttır.

*   **Adlandırma Kuralları:** Tüm partial view dosyaları alt çizgi (`_`) ile başlamalıdır.
    *   *Örnek:* `_Filter.cshtml`, `_CreateModal.cshtml`.
*   **Modüler Bölümleme:** Ekranın büyük parçaları (Modallar, Filtreler, Sidebar bileşenleri) bağımsız partial'lara bölünmelidir.
*   **Single Responsibility:** Her partial view sadece kendi UI parçasından sorumlu olmalı; sayfa genelini etkileyen script'ler veya stil blokları ana view'da toplanmalıdır.

---

## 3. API Bağlantı Standartları (Single Source of Truth)

API bağlantılarında hardcoded port veya domain kullanımından kaçınılmalıdır.

*   **API Profile Kararı:** Her DataTable modülü `proxy-profile` veya `direct-gateway-profile` ile üretilir.
    *   *proxy-profile (Platform/admin MVC default):* Browser JS sadece same-origin frontend proxy'ye gider (`/{AreaName}/{ModuleName}/api`). Frontend controller bu isteği server-side `GatewayUrl` üzerinden Gateway `5000` rotasına taşır.
    *   *direct-gateway-profile:* Sadece browser-safe token stratejisi olan tenant/public shell ekranlarında kullanılır ve merkezi `window.API.{service}` objesine gider.
*   **HttpOnly Auth Kuralı:** DataTable JS içinde `document.cookie`, `access_token` veya `Authorization: Bearer` üretimi yasaktır. HttpOnly cookie yalnızca MVC controller/proxy tarafından server-side okunur.
*   **Gateway Awareness:** Browser JS asla mikroservis portlarına (`5056`, `5057`, `5058`) doğrudan gitmez. `proxy-profile` kullanıldığında browser Network kaydında Gateway değil same-origin frontend proxy görünür; Gateway çağrısı server-side yapılır.

---

## 4. JavaScript ve CSS Standartları

### 4.1 JavaScript Paternleri
*   **Strict Mode:** Tüm JS dosyaları `'use strict';` ile başlatılmalıdır.
*   **Module Pattern:** Her sayfa/modül kendi IIFE (Module Pattern) yapısı içinde izole edilmelidir (Örn: `const ProductList = (function() { ... })();`).
*   **Initialization:** Kodlar DOM hazır olduktan sonra çalışmalıdır (DOMContentLoaded).
*   **Error Handling:** Tüm asenkron (`fetch`) işlemler `try-catch` blokları içinde ele alınmalı, hata durumunda `window.showToast` ile geri bildirim verilmelidir.

### 4.2 CSS Yazım Standartları
*   **Bootstrap Önceliği:** Stil düzenlemelerinde öncelikle Bootstrap utility sınıfları (`d-flex`, `text-center`, `mb-4`) kullanılmalıdır.
*   **Semantic Badge Classes:** Durum ve etiket gösterimlerinde Sneat/Bootstrap label sınıfları (`bg-label-primary`, `bg-label-success`) standarttır.
*   **No Hardcoded Colors:** Tüm renkler CSS değişkenleri (`var(--bs-*)`) üzerinden yönetilmelidir.
*   **Açık ve koyu tema:** Sayfa açık ve koyu temada okunur kalır; renkler yalnız tema değişkenlerinden (`var(--bs-*)`) gelir. Ölçüm (2026-10-29): kabukların üst barında açık / koyu / sistem tema düğmesi var.

### 4.3 Bileşen Referansı
*   Kural dosyaları ve altın referans önce gelir. Şablonda karşılığı olmayan bir bileşen için ikincil referans Sneat tema örnekleridir: `frontend/_Reference/Theme/full-version/html/`.

#### Ortak parçalar: önce listeye bak (ZORUNLU)

Yeni kart, liste ya da seçici yazmadan önce aşağıdaki listeye bak; varsa kullan, yoksa önce ortak yere çıkar.

1. İki ya da daha çok sayfada kullanılan özellik ortak parçadır. Önce var olan parçaya seçenek eklenir; olmuyorsa yeni ortak parça açılır (`Views/Shared`, `wwwroot/assets/js/shared`).
2. Tek düğme için ayrı parça açılmaz; ortak düğme stiliyle ortak kartın içinde durur.
3. Yalnız bir sayfaya özel bölüm modülün kendi parçasıdır; ikinci sayfa isteyince ortağa taşınır.
4. Satır içi ve sayfaya özel stil yazılmaz; parçanın stili ortak stil dosyasındadır (`wwwroot/assets/css/backbone-custom.css`). Bu madde §2'deki "stil blokları ana view'da toplanmalıdır" ifadesinden önce gelir.
5. Ortak klasöre eklenen parça aynı değişiklikte bu listeye yazılır. Otomatik kontrol gelene kadar liste elle tutulur.

Yollar `frontend/Diten.Web/` altındadır.

**Liste ve tablo**

| Parça | Ne işe yarar | Dosya |
|---|---|---|
| Liste kabuğu | Tablo kartı, iskelet, seçim ve işlem sütunları | `Views/Shared/Components/DataTable/_ListShell.cshtml` |
| Liste betiği | Tabloyu kurar; durum rozeti, satır işlemleri, toplu seçim | `wwwroot/assets/js/diten-datatable.js` |
| Toplu işlem çubuğu | Satır seçilince üstte çıkan çubuk | `Views/Shared/Components/DataTable/_BulkActionBar.cshtml` |
| Yükleniyor iskeleti | Veri gelene kadar listenin biçimini gösterir | `Views/Shared/_TableSkeleton.cshtml` |
| Tablo metinleri | Sayfalama ve boş tablo yazıları | `Views/Shared/_DataTableL10n.cshtml` |
| Ağaç görünümü | Açılır kapanır hiyerarşi, arama | `Views/Shared/_Tree.cshtml` |
| Ağaç betiği | Ağaç görünümünün davranışı | `wwwroot/assets/js/shared/diten-tree.js` |

**Kart ve satır**

| Parça | Ne işe yarar | Dosya |
|---|---|---|
| Sekme kartı | İkonlu ve sayaçlı sekmeler | `Views/Shared/Components/Tabs/_TabCard.cshtml` |
| Sekme betiği | Sekme geçişi | `wwwroot/assets/js/diten-tabs.js` |
| Sayı kartı | İkon ve tek sayı gösteren küçük kart | `Views/Shared/Components/_StatCard.cshtml` |
| Yüzde çubuğu | Etiketli ilerleme çubuğu | `Views/Shared/Components/_CoverageBar.cshtml` |
| Davet kartı | Toplantı daveti, Kabul ve Reddet | `wwwroot/assets/js/shared/diten-invite-card.js` |
| Bağlı kayıt satırı | Başka kayda giden satır | `wwwroot/assets/js/shared/diten-related-records.js` |
| Kontrol listesi satırı | Yazma ve okuma hâli olan madde satırı | `wwwroot/assets/js/shared/diten-checkitem.js` |
| Adım listesi | Adım adım formun adımları: numara, ad, açıklama, sayaç yeri, tik, ikinci durum | `Views/Shared/Components/Wizard/_StepList.cshtml` |
| Alan kartı | Salt okunur tek alan: simge, ad, değer, boş metin | `Views/Shared/Components/PreviewField/_PreviewField.cshtml` |
| Alan kartı kabuğu | Alanları toplayan kart: başlık, sağ üst düğme ya da rozet, bir ya da iki sütun | `Views/Shared/Components/PreviewField/_PreviewCard.cshtml` |

**Alan ve seçici**

| Parça | Ne işe yarar | Dosya |
|---|---|---|
| Tarih alanı | Takvimli tarih girişi | `wwwroot/assets/js/shared/diten-datefield.js` |
| Etiket alanı | Etiket yazma | `wwwroot/assets/js/shared/diten-tags.js` |
| Etiket metinleri | Etiket alanının yazıları | `Views/Shared/_TagsL10n.cshtml` |
| Kişi seçici | Avatar, ad ve birim gösteren seçim satırı | `wwwroot/assets/js/shared/diten-person-picker.js` |
| Sunucuda arama | Yazdıkça sunucudan sonuç getiren seçim kutusu | `wwwroot/assets/js/shared/diten-people-search.js` |
| Zorunlu alan sayacı | Eksik zorunlu alanları sayar | `wwwroot/assets/js/custom/required-fields-tracker.js` |

**Pencere, bildirim ve yetki**

| Parça | Ne işe yarar | Dosya |
|---|---|---|
| Onay penceresi | `showConfirm`: onay ve gerekçe sorma | `Views/Shared/_GlobalConfirmation.cshtml` |
| Bildirim | `showToast`: kısa bildirim | `Views/Shared/_GlobalNotification.cshtml` |
| Uyarı penceresi | `DitenModal`: hata, başarı, bilgi | `wwwroot/assets/js/shared/premium-modal.js` |
| Pencere yardımcısı | Pencere içindeki seçim kutusu ve görünüm | `wwwroot/assets/js/shared/diten-dialog.js` |
| Yetkisiz görünümü | 403 sayfası, kabuk içinde | `Views/Shared/_AccessDenied.cshtml` |
| İzin bilgisi | Ekranda göster/gizle için izin listesi; denetim sunucudadır | `Views/Shared/_PermissionBootstrap.cshtml` |
| Ret mesajı | Sunucu ret kodunu okuyanın diline çevirir | `wwwroot/assets/js/shared/diten-refusal.js` |

**Takvim, saat ve imza**

| Parça | Ne işe yarar | Dosya |
|---|---|---|
| Takvim dosyaları | Takvim çizen sayfaya eklenir | `Views/Shared/_CalendarAssets.cshtml` |
| Takvim | Ortak takvim bileşeni | `wwwroot/assets/js/shared/diten-calendar.js` |
| Saat dilimi | Saati adı verilen dilimde gösterir | `wwwroot/assets/js/shared/diten-zoned-time.js` |
| İmza penceresi | Elektronik imza | `Views/Shared/ESignature/_ESignatureDialog.cshtml` |
| İmza çizim alanı | Çizerek imza | `Views/Shared/ESignature/_SignaturePad.cshtml` |
| İmza görüntüsü | İmzayı büyük gösterir | `Views/Shared/ESignature/_SignatureZoom.cshtml` |

Listeye girmeyenler: düzen, menü ve hata sayfaları; kabuğun kendiliğinden yüklediği yardım paneli, tur, kısayol ve süre sayacı; kendi alanına özel bantlar (`Views/Shared/Expiry`, `Views/Shared/Recall`).

### 4.4 Erişilebilirlik
*   **Kontrast (WCAG AA):** Normal metin ile zemini arasında en az 4.5:1, büyük metinde en az 3:1.
*   **Hareket azaltma:** Kullanıcı `prefers-reduced-motion: reduce` seçtiyse animasyon ve geçişler kapatılır ya da kısaltılır.
*   Bu bölüm yeni kodu bağlar. Ölçülmedi (2026-10-29): var olan sayfaların kontrastı; `backbone-custom.css`'te genel bir hareket azaltma kuralı yok, yalnız yerel bloklar var (diğer CSS dosyaları ölçülmedi).

---

## 🏛️ DataTable ve UI Spesifikasyonları (Detay)

### UI-001: DataTable Config & DtDefaults
- Tüm DataTable'lar `window.DtDefaults.create()` ile oluşturulur.
- Inline CSS yerine `backbone-custom.css` içindeki paylaşımlı sınıflar kullanılır.

> [!IMPORTANT]
> Bu döküman, projenin teknik kalitesini ve sürdürülebilirliğini korumak amacıyla hazırlanmıştır. Yeni geliştirilecek tüm modüller bu modüler yapıyı ve kod standartlarını takip etmelidir.

---

## 🌍 Localization (L10N)

### L10N-001: Layout L10n Coverage
- `_LayoutPlatformAdmin.cshtml` ve `_LayoutTenantShell.cshtml` içindeki tüm metinler `@SharedLocalizer["Key"]` ile dile bağlanır.

### L10N-002: Module Type Coverage
- Yeni eklenen her key, modül türüne göre zorunlu dil setine eksiksiz eklenmelidir.
- Platform/Admin modülleri için zorunlu dil seti `en, tr`'dir.
- Tenant modülleri için zorunlu dil seti `en, fr, es, zh, ar, ru, tr`'dir.
- Zorunlu dillerde metnin "Key" ismiyle görünmesi kabul edilemez.

---

## 🛠️ Input Kısıtlamaları (MOD-0023)

### UI-017: Input Restrictions
- **Numeric Only:** `.numeric-only` sınıfı ile sadece rakam girişi.
- **Phone Mask:** `.phone-mask` sınıfı ile telefon formatı kısıtlaması.
- HTML5 types (`type="email"`, `type="url"`, `type="tel"`) zorunludur.

---

## 5. UI/UX Bütünlüğü ve Detay Standartları (MOD-0024)

Bu kurallar, projedeki görsel tutarlılığı (consistency) korumak için ZORUNLUDUR.

### UI-020: Zorunlu Alan İşaretleri (Required Markers)
- Backend `Validator` sınıfları (`FluentValidation`) içinde `NotEmpty()` veya `NotNull()` olarak tanımlanan tüm alanların UI tarafındaki `<label>` etiketlerine `<span class="text-danger">*</span>` eklenmesi ZORUNLUDUR.
- Bu marker, label metninin hemen sağında ve bir boşluk bırakılarak yer almalıdır.
- Required kontratı tek kaynaklı olmalıdır: Backend validator `NotEmpty()`/`NotNull()`, Web ViewModel `[Required]`, Razor `required` attribute'u, label yıldızı ve global required-fields tracker aynı alan listesini göstermelidir.
- Opsiyonel alanlarda `[Required]`, HTML `required`, label yıldızı veya otomatik `data-val-required` üretecek non-nullable value type kullanılmaz. Opsiyonel numeric/date alanlar Web ViewModel'de nullable olmalıdır (`int?`, `decimal?`, `DateTime?`, vb.).
- Backend request DTO'su opsiyonel bir alanı nullable tanımlıyorsa Web ViewModel ve save payload da nullable olmalıdır. Örnek: backend `int? SortOrder` ise frontend `SortOrder` da `int?` olmalıdır; boş bırakılırsa API/handler default değeri uygular.
- Global required-fields tracker sonucu Create ekranı ilk açıldığında açıklanabilir olmalıdır: paydadaki sayı yalnızca gerçek required alan sayısıdır; paydaki başlangıç dolu değerler yalnızca bilinçli default verilen required alanlardan gelebilir.

### UI-021: Gelişmiş Filtreleme (Multi-Select Mandate)
- Kategori, Ürün Tipi, Durum, Departman gibi "Sınıflandırma" odaklı filtreler daima **Multi-Select (Select2)** olarak tasarlanmalıdır.
- Tekli seçim (`single select`) sadece mantıksal olarak "kesinlikle tek bir seçenek" gerektiren durumlarda kullanılır.
- Filtrelerde `multiple="multiple"` özniteliği ve `dt-defaults.js` içindeki summary chip tasarımı kullanılmalıdır.

### UI-022: Sayfa Başlığı ve Breadcrumb Yerleşimi
- Tüm liste ve detay sayfaları, projedeki standart **Page Header** yapısını kullanmalıdır.
- Breadcrumb ile sayfa başlığı (`h5`) arasındaki dikey boşluk ve tıklama alanları (hover areas) standart CSS sınıfları ile korunmalıdır. 
- Breadcrumb item'ları üzerine gelindiğinde (hover) oluşan alanın, altındaki içerik tarafından kapatılmadığı (`z-index` kontrolü) doğrulanmalıdır.

### UI-023: Modal & JS Senkronizasyonu
- Eğer bir JavaScript dosyasında (`index.js`, `form.js`) bir Modal id'sine (`#saveViewModal`, `#editModal` vb.) referans veriliyorsa, bu modalın HTML iskeletinin ilgili View dosyasında (veya bir partial içinde) bulunması ZORUNLUDUR.
- JS trigger'ları, olmayan modal id'lerine bağlanarak sistemin "sessizce hata" (silently failing) vermesine izin verilmez.

### UI-024: Compact Form / Details Bilgi Mimarisi Paritesi
- `golden_reference: compact` olan modüllerde `Details.cshtml` ve `_Form.cshtml` aynı mantıksal bölüm haritasını kullanmalıdır.
- Create/Edit ekranları, Details ekranındaki logical section sayısını ve alan sahipliğini korur. Örneğin Details `Identity`, `Description`, `Classification`, `Status` olarak dört bölümden oluşuyorsa `_Form.cshtml` de dört ayrı card/section üretir.
- Farklı logical bölümleri aynı card içine toplamak, formu Details'tan daha az sayıda ana card ile sunmak veya alanı Details'taki bölümünden farklı bir bölümde göstermek kabul edilmez.
- Bu kontrol yalnızca dosya varlığı kontrolü değildir; render edilen UI yüzeyi ve Razor section/card yapısı birlikte doğrulanmalıdır.

### UI-025: Details Surface Styling
- Full-page Details/Preview ekranlarında read-only section yüzeyi `card backbone-preview-section` class'larını birlikte kullanmalıdır.
- Full-page Details/Preview kartları Module Catalog liste kartlarıyla aynı Sneat `.card` shadow davranışını korur; `backbone-preview-section` ekstra `1px` border üretmemelidir.
- Border/radius/background değerleri hardcoded yazılmaz; `var(--bs-card-border-radius)`, `var(--bs-card-bg)` ve mevcut Bootstrap/Sneat token'ları kullanılır.
- Details/Preview section border'ı kaldırılacaksa yalnız standart page wrapper'ı altında shared CSS ile kaldırılır. Page-level `@section Styles`, layout, shell veya global `.card` selector'ına border/radius/box-shadow override eklenmez.
- Full-page wrapper class'ı `{module-slug}-details` veya `{module-slug}-preview` formatında olmalı ve shared CSS standardına dahil edilmelidir; örnekler: `module-catalog-details`, `module-page-details`, `golden-reference-compact-details`.
- Bordered layout/card varyantı gerekiyorsa CSS ile elle çoğaltılmaz; Sneat settings/layout seçeneği kullanılmalıdır.

### UI-027: Çalışmayan Kontrol Konmaz (ZORUNLU)

Ekrana, basıldığında hiçbir şey yapmayan bir kontrol (buton, menü, sekme, bağlantı)
**konulmaz**. Bir kontrolün varlığı kullanıcıya bir söz verir; tutulmayan söz, olmayan
özellikten daha kötüdür — kullanıcı ekranın bozuk olduğunu düşünür ve sebebini bulamaz.

**Ölçülmüş vaka (2026-09-04, İş Raporu).** Sayfaya bir "İşlem" açılır menüsü kondu.
Ölçüm: menü açılıyor, `çocuk sayısı 0`, `innerHTML ""`, yükseklik 16px — tamamen boş.
Kodun kendi yorumu bunu bilerek yaptığını söylüyordu: *"VISUAL SHELL ONLY … the menu
stays empty rather than guessing at a behaviour nobody asked for."* Tahmin etmekten
kaçınmak doğru içgüdüydü; **seçilen çözüm yanlıştı.**

Gerekçe olarak yazılan "sayfanın silüeti DataTable kardeşlerine benzesin" bir kullanıcı
değeri değildir — kullanıcı silüet karşılaştırmaz, butona basar.

**Bir davranışa henüz karar verilmediyse üç meşru yol vardır:**

1. **Kontrolü hiç koyma.** Özellik geldiğinde kontrol de birlikte gelir. (Tercih edilen.)
2. **İçine gerçek bir şey koy.** Bugün yapılabilen ne varsa o.
3. **Devre dışı bırak ve SEBEBİNİ SÖYLE.** Pasif buton + neden pasif olduğunu anlatan
   ipucu. Görünür bir eksiklik, sessiz bir vaatten dürüsttür.

**Dördüncü yol — koy ve boş bırak — YASAKTIR.**

⚠ Bu kural, bu üründe tekrar eden bir kusur ailesinin üyesidir: EKRAN BİR ŞEYİN NEDEN
OLMADIĞINI SÖYLEMİYOR. Kardeşleri: kiracı tarafındaki "Şifremi unuttum" bağlantısının
hiçbir yere gitmemesi ([[BL-328]]), alt görev kartının sessizce yok olması ([[BL-326]]),
birim/pozisyonun taslak doğup sebebinin söylenmemesi ([[BL-327]]). Hepsinde ekran bir
söz veriyor ve tutmuyor.

**Kabul ölçütü:** teslimden önce ekrandaki HER kontrole bas. Hiçbir şey yapmayan bir
kontrol kaldıysa iş bitmemiştir.

### UI-026: KPI Kartı (KPI Cards) Tasarım Standartları
- **Padding (İç Boşluk)**: KPI kartlarındaki iç boşluklar varsayılan 24px yerine daima **16px** olmalıdır. Bunun için özel CSS yazılmamalı, doğrudan Bootstrap'in yerleşik **`p-4`** (`card-body p-4`) sınıfı kullanılmalıdır.
  - ⚠ ÖLÇÜLDÜ (2026-09-04): Bu kural daha önce `p-3` diyordu, ama `p-3` **12px** üretir; hedeflenen 16px `p-4`'ün değeridir (`card-body` varsayılanı 24px). Sınıf ile değer birbirini tutmuyordu: kuralın harfine uyan 12px alıyor, amacına uyan 16px. Golden Reference ve proje geneli (271 kullanım) zaten `p-4`; kural onlara hizalandı.
- **Responsive Kolon Yapısı (Responsive Column Layout)**: Mobil ekranlarda metinlerin sıkışmasını, üst üste binmesini engellemek ve okunabilirliği en üst düzeyde tutmak için KPI kartları mobilde tam genişlik kaplayacak şekilde sıralanmalıdır.
  - *Kural*: KPI kartlarının sarmalayıcı kolon sınıfları daima **`col-12 col-sm-6 col-xl-3`** (veya modül tasarımına göre masaüstü için `col-lg-3`) şeklinde tanımlanmalıdır.
  - Mobilde `col-6` veya `col-3` gibi sıkışık yerleşimler kesinlikle kullanılmamalıdır.

- **Tek büyük rakam kuralı (ZORUNLU).** Bir KPI kartında **tam olarak BİR** büyük rakam bulunur;
  o kartın cevapladığı soru odur. Kartın taşıdığı ikinci, üçüncü değer büyük rakamın **altında,
  küçük puntoda** durur.
  - ⚠ Bir kartta iki değer birden gösterilecekse **ikisini yan yana sıkıştırıp puntoyu küçültmek
    YASAKTIR.** Ölçüldü (2026-09-04, İş Raporu): dört kartın üçü büyük rakam taşırken dördüncüsü
    iki sayıyı tek satıra sığdırmak için `--sm` değiştiricisiyle küçültülmüştü. Sonuç, dört eş
    kartın birinin diğer üçüne benzememesi oldu — okuyan göz sıranın bozulduğunu fark eder,
    sebebini bulamaz.
  - Doğru çözüm: **hangi değerin kartın cevabı olduğuna karar ver**, onu büyük yaz, diğerini
    altına küçük satır olarak koy. Karar verilemiyorsa kart iki soru soruyordur; ikiye bölünür.
  - Büyük rakam için `--sm` benzeri küçültme değiştiricisi tanımlanmaz. Böyle bir sınıfın var
    olması, kuralın ilk ihlalinde kalıcılaşmasını sağlar.

- **Açıklama satırı taban hizası (ZORUNLU).** Bir satırdaki KPI kartlarının en alttaki açıklama /
  dipnot metinleri **aynı yatay hizada** biter. Kart gövdeleri farklı uzunlukta içerik taşıdığı
  için bu kendiliğinden olmaz.
  - Uygulama: kart gövdesi `display:flex; flex-direction:column`, dipnot elemanı `margin-top:auto`.
    Böylece dipnot içerik ne kadar kısa olursa olsun kartın dibine yaslanır.
  - Bu stil sayfa içine yazılmaz; paylaşılan sınıf olarak `backbone-custom.css` içinde tutulur
    (FG-003). Kart başına ayrı yükseklik/padding hesabı YASAKTIR — sabit yükseklik ilk uzun
    metinde taşar.

---

## 🛡️ Production Safety

### PROD-001: Layout & ViewStart Freeze
- `_Layout.cshtml` ve kök `_ViewStart.cshtml` değiştirilmez; archive uyumluluğu korunur.
- Geliştirmeler `backbone-custom.css` üzerinden yapılır.

### PROD-005: Shell Ayrımı (Platform Admin vs Tenant)
- Yeni bir modül eklenirken **shell ataması zorunludur**: modül ya **platform admin** ya da **tenant** shell'ine bağlanır, asla ikisine birden değil.
- Layout seçimi:
  - **Admin modülleri** → `Layout = "_LayoutPlatformAdmin";` ve view `Views/Platform/{Controller}/` altına konur. Controller route'u `[Route("Platform/[controller]")]` olur. `Views/Platform/_ViewStart.cshtml` zaten admin layout'u atadığı için view'da manuel `Layout = ` opsiyoneldir.
  - **Tenant modülleri** → `Layout = "_LayoutTenantShell";` ve view kök Views altına konur (`Views/{Controller}/` veya alan altında). Controller route'u `Platform` prefix'i içermez.
- Sidebar yerleştirme:
  - Admin modülü → `_LayoutPlatformAdmin.cshtml` içindeki `Platform Administration` listesine `<li class="menu-item">` eklenir.
  - Tenant modülü → `_LayoutTenantShell.cshtml` içinde uygun `menu-header` (Workspace, Developer Sandbox vb.) altına eklenir.
- Platform/Admin UI modüllerinde Ctrl+K global search registry ve `en/tr` search localization standardı zorunludur. Detayların tek kaynağı: `.antigravity/rules/platform-global-search-registry.md`.
- Bir modülün her iki sidebar'da birden görünmesi YASAKTIR. Aynı modülün hem `/Platform/...` hem kök URL'de servis edilmesi YASAKTIR.
- Legacy `_Layout.cshtml` (812 satır) yalnızca eski tenant modülleri (ESBP, DemandIdeas, InventoryGovernance, DeliveryExecutionManagement, ManagementGovernance, DecompositionTreeBuilder) tarafından kullanılır; bu dosya freeze altındadır ve yeni modül onu kullanamaz.

### PROD-004: Archive Freeze
- `Views/Archive/` altındaki dosyalar refactor planı olmadan değiştirilmez.

---
