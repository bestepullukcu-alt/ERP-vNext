# MOCKUP BRIEF — Tek ekrandan birden çok depoya ön sipariş

> **Çıktı:** tek HTML dosyası, çalışan mockup. Bütün hâller üstteki "Mockup" denetim çubuğundan açılır; çubuk ürünün parçası değildir.
> **Yeni bir tasarım dili kurma.** Ekran bugünkü ön sipariş formundan kurulur; ölçüler ve bileşenler bu belgenin 6. bölümündedir.
> Depoyu açman gerekmez.
>
> **Sonraki kararlar (2026-12-28) bu metnin önüne geçer:** mockup kabul edildi, Düzen 1 seçildi (K-MD-4); depodaki adet artık istenen bir bilgidir (K-MD-8, paket §4.13). Çelişkide paket kazanır.

- **Tarih:** 2026-12-28 · **Paket:** MOD-0168-FU04 · **Hedef:** 10 Ocak 2027
- **Kullanan:** ilaç firmasının satış temsilcisi, çoğunlukla eczanede tabletle. İmzayı eczacı atar.
- **Dil:** Türkçe metinler aşağıda. Mockup'ta dil düğmesiyle Arapça (sağdan sola) görünüm de denenebilmeli.
- **Örnek veriler uydurmadır.** Gerçek eczane, kişi ya da fiyat kullanma.

## 1. İş ne?

Temsilci bugün üç depoya sipariş vermek için aynı formu üç kez doldurur, eczacıya üç kez imzalatır. Yeni ekranda:

1. Eczaneyi seçer.
2. Ürünleri **bir kez** girer ve her ürünün **deposunu** seçer.
3. Ekran ürünleri depoya göre **kartlara** ayırır. Her kart ayrı bir ön siparişe dönüşür: kendi numarası, onayı ve e-postası olur.
4. Eczacı bütün siparişlerin özetini görür ve **bir kez** imzalar.
5. Temsilci "Hepsini gönder" der. Gidemeyen sipariş taslak kalır, nedeni kartında yazar; ötekiler gider.

## 2. Kesin kurallar

- Bir siparişin tek deposu vardır. **Kart = sipariş.** Bir depoya aynı anda tek geçerli sipariş olur; aynı depodaki ürünler onun taslağında toplanır.
- Siparişi gönderilmiş depo ürün satırında yeniden seçilemez: "Bu depoya ek ürün için yeni ön sipariş açın." Siparişi reddedilen ya da iptal edilen depoya yenisi açılabilir; reddedilen kilitli kart olarak kalır.
- En çok **5 depo**. Beşinciden sonra yeni depo seçilemez; neden yazar.
- **Fiyat yazılamaz.** Kilit simgesiyle, sistemden gelir. Fiyat listesi olmayan ülkede ekran "Yalnız adet" kipindedir: iskonto, birim fiyat ve tutar **hiç çizilmez**.
- İskonto, bedelsiz ürün (MF) ve onay gereği **her kart için ayrı** hesaplanır. A'dan 6, B'den 4 kutu alan eczane "10+2" kazanmaz.
- Para birimi kartlarda farklıysa genel tutar **toplanmaz**; yalnız toplam adet yazar.
- İmza yalnız **kaydedilmiş** ve özette görünen siparişe basılır. İmzadan sonra bir kartın ürünü ya da deposu değişirse yalnız o kart yeniden imza ister.
- "Hepsini iptal et" yoktur. İptal, tek siparişin ayrıntı sayfasındadır.
- Depo stoku gösterilmez; yer tutucu da konmaz.
- Temsilcinin gördüğü hiçbir yerde kampanya ya da strateji adı geçmez.

## 3. Ekranlar

### A. Çok depolu ön sipariş formu (asıl ekran)

**Başlık:** "Yeni ön sipariş" ve altında "Ürünleri girin, her ürünün deposunu seçin. Her depoya ayrı sipariş oluşur."
Sağda: "Listeye dön" (`btn-label-secondary`), "Taslakları kaydet" (`btn-label-primary`). Ana düğme "Hepsini gönder" gönderim kartındadır.

**Sistemden şeridi (bugünkü gibi):** kilit simgesi, "Sistemden", şirket, ülke, para birimi, "Fiyatlı" ya da "Yalnız adet" rozeti.

**Geniş ekranda iki sütun (`col-xl-8` ve `col-xl-4`):**

Sol sütun:
1. **Eczane** kartı: tek seçim alanı. Birden çok kayıtlı sipariş varken kilitlidir; altında "Eczaneyi değiştirmek için yeni ön sipariş açın." yazar.
2. **Ürünler** kartı: satır ızgarası. Sütunlar: Ürün · Depo · Adet · MF · İsk. % · Birim fiyat · Satır toplamı · sil. "Yalnız adet" kipinde son üç sayı sütunu yoktur.
   - Yeni satırda depo, son seçilen depoyla dolu gelir ve değiştirilebilir.
   - Satırın altında: birleşik indirim, MF oranı ya da sınır uyarısı.
   - Altta "Ürün ekle" (`btn btn-sm btn-label-primary` + `bx-plus`).
3. **Depolara göre siparişler:** her depo için bir kart (B bölümü).

Sağ sütun:
1. **Genel özet:** "3 depo · 7 ürün · 84 kutu"; bütün kartlar aynı para birimindeyse genel toplam. Farklıysa: "Para birimleri farklı olduğu için tutarlar toplanmaz."
2. **Eczacı imzası:** özet tablosu (C bölümü) ve imza alanı.
3. **Gönder:** "Hepsini gönder" tam genişlik düğme. **Gönderilebilir en az bir kart varken açıktır**; altında "3 siparişten 2'si gönderilecek." yazar. Gönderilemeyen kart taslak kalır, nedeni kartındadır. Hiç gönderilebilir kart yoksa düğme kapalıdır ve nedenleri altında madde madde yazar.

**Telefonda (390 px):** tek sütun. Ürün satırları etiketli bloğa döner. Depo kartları kapalı başlar; başlığında depo, tutar ve durum görünür, dokununca açılır. "Hepsini gönder" alttaki yapışık çubukta kalır.

### B. Depo kartı

- **Başlık:** depo adı; kaydedildiyse numarası (örnek "MG-ORD-000041"); sağda durum rozeti.
- **İçerik:** ürünler (ad, adet, MF, iskonto, satır toplamı), net, KDV, genel toplam.
- **Fiyat kaynağı satırı:** "Fiyat: 2027 Q1 Listesi · Eczane · 01.01.2027 tarihinden geçerli".
- **Onay satırı:** "Onay gerekir mi? Evet — sipariş onaycıya gider." ya da "Hayır — tüm sınırlar içinde, kendiliğinden onaylanır."
- **Alanlar:** Teslim tarihi, Depoya not. İkisi de **kart başınadır**: not yalnız o deponun e-postasına girer.
- **Kart işlemleri:** "Yalnız bunu gönder" (`btn btn-sm btn-label-primary`), "Taslağı sil" (`btn btn-sm btn-label-danger`, onay penceresiyle).

| Kart hâli | Rozet | Kartta yazan |
|---|---|---|
| Henüz kaydedilmedi | Yeni · secondary · `bx-edit-alt` | "Kaydedince sipariş numarası verilir." |
| Kaydedildi | Taslak · secondary · `bx-edit-alt` | — |
| Kaydedilmemiş değişiklik | Değişti · warning · `bx-error` | "Kaydedilmemiş değişiklik var." |
| İmza düştü | İmza gerekli · warning · `bx-pen` | "İmzadan sonra değişti. Yalnız bu sipariş için yeniden imza alın." |
| Kaydedilemedi | Kaydedilemedi · danger · `bx-error-circle` | sebep + "Yeniden dene"; ötekiler kaydedilmiştir |
| Gönderiliyor | iskelet; dönen simge yok | "Gönderiliyor" yalnız ekran okuyucuya |
| Gönderildi | Onay bekliyor · info · `bx-time-five`, ya da Onaylandı · success · `bx-check-circle` | kilitli kart + "Siparişi aç" |
| Gönderilemedi | Taslak kaldı · danger · `bx-error-circle` | "Depoda e-posta adresi yok. Adres eklenince bu siparişi yeniden gönderin." + "Yeniden dene" |
| Aşılamaz sınır | Sınır aşıldı · danger | "Bir satır aşılamaz bir sınırı aşıyor." Yalnız bu kart gönderilemez |
| Başka cihazda değişti | — | "Bu sipariş başka bir yerde değişti." + "Yenile"; yenilenince o sipariş için yeniden imza istenir |
| Bu depoda taslak var | Taslak var · warning · `bx-error` | "Bu depo için zaten bir taslak var." Kart var olan taslağı ve numarasını gösterir; girilenler kaydedilmemiş değişiklik olarak üstünde durur + "Taslağa kaydet" |
| Sonuç bilinmiyor | Yanıt bekleniyor · warning · `bx-time-five` | "Bağlantı koptu, sonuç bilinmiyor. Kontrol ediliyor." + "Yeniden kontrol et" |
| Reddedildi | Reddedildi · danger · `bx-x-circle` | kilitli kart + "Siparişi aç"; aynı depoya yeni kart açılabilir |

### C. İmza özeti ve imza

- İmza alanının üstünde bütün siparişlerin özeti: **Depo · Ürün · Adet · MF · Tutar**, depoya göre gruplu. Tablette kaydırmadan okunabilmeli; uzunsa özet kendi içinde kayar ve **sonuna kadar inilmeden imza açılmaz**: "İmzalamak için özetin sonuna kadar inin." Özet sığıyorsa imza hemen açıktır.
- Metin: "Bu imza aşağıdaki 3 siparişin her birine ayrı ayrı basılır."
- "Eczacının adı" (zorunlu), imza alanı, "Temizle", "İmzayı kaydet". "İmza için cihazı eczacıya verin."
- Kaydedilmemiş sipariş varsa imza kapalıdır: "Önce taslakları kaydedin."
- İmzalandıktan sonra: "Ayşe Yılmaz imzaladı · 28.12.2026 11:40" ve hangi siparişlere basıldığı.

### D. Gönderim sonucu

Üç sipariş, ikisi gitti, biri kaldı. Sağ üst bildirim (uyarı): "3 siparişten 2'si gönderildi. 1 sipariş taslak kaldı." Kartlar kendi sonucunu gösterir; kalan kart en üste gelir. Hepsi gittiyse: "3 sipariş gönderildi." ve "Listeye dön".

### E. Ürünü başka depoya taşıma

Satırda depo değişince ürün öteki karta geçer. Taşıma yarıda kalırsa ürün iki kartta görünür ve uyarı çıkar: "Ürün iki depoda da görünüyor. Birinden silin."

### F. Listede kardeş işareti (küçük ek)

Bugünkü ön sipariş listesi. Her sipariş **ayrı satır** kalır. Numaranın yanında küçük rozet: "3 depo" (`bg-label-secondary`, `bx-git-branch`). Tıklanınca liste o gruba süzülür; üstte "Birlikte açılan 3 sipariş gösteriliyor" ve "Süzgeci kaldır".

### G. Ayrıntı ve onay ekranında kardeşler (küçük ek)

"Birlikte açılan diğer siparişler" kartı: numara, depo, durum, imzalayan ve imza zamanı, "Aç". Onay ekranında altında: "Kararınız yalnız açık olan siparişe yazılır."

## 4. Gösterilecek hâller (denetim çubuğu)

1. Boş form · 2. İki depo, kaydedilmemiş · 3. Üç depo, kayıtlı, imzasız · 4. İmzalı, gönderilebilir · 5. İmzadan sonra biri değişmiş ·
6. Biri kaydedilemedi · 7. Kısmi gönderim · 8. Hepsi gitti · 9. Bir kartta aşılamaz sınır · 10. Farklı para birimleri · 11. Yalnız adet kipi ·
12. 5 depo dolu ("Bir seferde en çok 5 depo seçilir. Altıncısı için yeni ön sipariş açın.") · 13. Yükleniyor · 14. Fiyat alınamadı ("Fiyat alınamadı. Yeniden dene.") ·
15. Yetkisiz · 16. Liste ve ayrıntıda kardeşler · 17. Bu depoda zaten taslak var · 18. Kaydetme sonucu bilinmiyor · 19. Biri reddedilmiş, yerine yenisi açılmış.

Ayrıca: açık/koyu tema, 1440 / 820 / 390 px, Arapça.

## 5. Senden iki öneri istiyoruz

Ana ekranı aşağıdaki düzenle çiz. Daha iyi olduğunu düşünüyorsan **yalnız form gövdesi için** ikinci bir düzen ekle ve denetim çubuğundan seçtir:

- **Düzen 1 (ana):** tek ürün tablosu, depo satırda seçilir, kartlar altta kendiliğinden oluşur.
- **Düzen 2 (seçenek):** önce depo kartı açılır, ürün kartın içine eklenir.

Hangisini neden önerdiğini en çok üç cümleyle yaz.

## 6. Proje ekran standardı

Kabuk: **sol menülü kiracı kabuğu** (`_LayoutTenantShell`), üst çubuk aynı. Renk koda yazılmaz; birincil renk `var(--bs-primary)`. Her form alanında simge, her zorunlu alanda kırmızı `*` vardır.
Simgeler: eczane `bx-plus-medical`, depo `bx-building-house`, ürün `bx-capsule`, adet `bx-package`, MF `bx-gift`, iskonto `bx-purchase-tag-alt`, teslim tarihi `bx-calendar`, not `bx-note`, imzalayan `bx-user`, kilit `bx-lock-alt`.

### 6.1 Temel
- **Renk:** koda renk yazma. Birincil renk `var(--bs-primary)`; diğerleri tema değişkenleri. Koyu tema `data-bs-theme="dark"`.
- **Yazı:** Public Sans, gövde 0,9375rem. Köşe 0,375rem. Kart iç boşluğu 1,5rem (`p-4`).
- **İçerik:** `container-xxl flex-grow-1 container-p-y`, en çok 1440 px.
- **Yön:** `ms/me`, `ps/pe`, `text-end` kullan; `left/right` yazma.

### 6.2 Sayfa başlığı
- **Liste sayfası:** `div.mb-3` › `h5.mb-0` + `p.mb-0.text-muted`. "Yeni…" düğmesi burada **değil**, tablo araç çubuğundadır.
- **Form ve ayrıntı:** `d-flex align-items-center justify-content-between mb-3`.
  - Sol: `h5.mb-0`, altında `ol.breadcrumb.mb-0` ("Liste adı > Bu sayfa"; son öğe `active text-primary`). "Ana sayfa" öğesi yok.
  - Sağ: `d-flex gap-2`; önce Vazgeç/Geri (`btn btn-label-secondary`), **en sonda tek** `btn btn-primary`. Aynı düğme sayfanın altında yinelenmez.

### 6.3 Tablo (Golden Compact)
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
- **Alt satır:** solda kayıt bilgisi, sağda ok ve sayfa numaraları.
- **İşlem sütunu:** ilk işlem simge düğme (`btn btn-icon`, `title` + `aria-label`); birden çoksa kalanlar `bx-dots-vertical-rounded` menüsünde.
- **Boş hâl:** tablonun içinde, ortada: 2rem birincil renk simge, kalın başlık, soluk açıklama, varsa düğme.

### 6.4 Süzgeç, form alanı, simge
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
- **Seçenek kutusu (`.choice-box`):** kenarlıklı kutu, iç boşluk 0,875rem × 1rem, solda radyo; seçilince kenarlık birincil renk, zemin hafif boyalı.

### 6.5 Düğmeler
| Anlam | Sınıf |
|---|---|
| Sayfanın tek ana işi | `btn btn-primary` |
| İkincil iş | `btn btn-label-primary` |
| Vazgeç, geri | `btn btn-label-secondary` |
| Sil, reddet, geri al | `btn btn-label-danger` (onay penceresinin içinde `btn btn-danger`) |
| Onayla | `btn btn-success` |

Çalışmayan düğme çizilmez. Yetki yoksa düğme gri değil, hiç yoktur.

### 6.6 Rozet ve sekme
- **Rozet:** `badge bg-label-{ton} d-inline-flex align-items-center gap-1 text-nowrap` + simge + yazı.

- **Sekme:** `div.card.mb-3.wcn-tabcard.diten-tabcard` › `card-body p-3` › `ul.nav.nav-pills.gap-2.flex-wrap.mb-0.wcn-tabs` › `button.nav-link.border.shadow-none`; her sekmede simge (1,1rem) ve yazı (0,8125rem, 500), yükseklik 2,375rem. Etkin sekme birincil renk dolu. 768 px altında yalnız simge kalır; ad `aria-label` ve `title` olur.

### 6.7 Satır içi uyarı
`alert alert-{danger|warning|info|success} d-flex gap-2 align-items-start` + `bx` simge + metin; düğme sağda. Hatada `role="alert"`, ötekilerde `role="status"`.

### 6.8 Pencere ve bildirim
- **Onay penceresi** (sil, geri al, yayımla): 400 px, iç boşluk 1,5rem, `rounded-4 shadow-lg`. Üst satır: renkli simge dairesi + `fs-5 fw-bold` başlık, sola yaslı. Gövde `small text-muted`. Düğmeler iki uçta: solda Vazgeç (`btn-label-secondary`), sağda işlem (silmede `btn-danger`, uyarıda `btn-warning`, onayda `btn-success`, diğerinde `btn-primary`).
- **Form penceresi** (gerekçe, eşik, üç düğmeli "ayrılma" penceresi): `modal-dialog-centered`; başlıkta `h5.modal-title` + kapatma çarpısı; gövdede açıklama, zorunlu alan `*`; altta Vazgeç ve `btn-primary`.
- **Bildirim:** sağ üst, 320–420 px, 5 sn, kapatma çarpılı; başarı yeşil, hata kırmızı, uyarı turuncu, bilgi mavi.

### 6.9 Yükleniyor, hata, yetkisiz
- **Yükleniyor:** sayfanın gerçek yerleşimindeki kutuların gri, parlayan hâli. Tablo için: araç çubuğu satırı (arama 14rem × 2,25rem, düğmeler 6rem), başlık çubuğu 2,5rem, 6 satır, alt satır. "Yükleniyor" yazısı görünmez, `visually-hidden role="status"` olur. Dönen simge yok.
- **Hata:** yükleniyordan ve boştan ayrı görünür: `alert alert-danger` + "Yeniden dene" (`btn btn-sm btn-label-primary`).
- **Yetkisiz:** tek kart, en az 20rem yüksek, ortada 2,5rem `bx-lock-alt` (ikincil renk, kırmızı değil), `h5`, `p`. Sayfanın başka hiçbir parçası çizilmez.

## 7. Bitiş denetimi

Her maddeyi deneyip sonucunu yaz.

1. 4. bölümdeki 19 hâlin hepsi denetim çubuğundan açılıyor.
2. Hiçbir yerde fiyat yazılabilen alan yok; "Yalnız adet" kipinde fiyat ve iskonto hiç çizilmiyor.
3. Aynı depodaki iki ürün tek kartta; depo değişince ürün öteki karta geçiyor.
4. Altıncı depo seçilemiyor ve neden yazıyor.
5. Kısmi gönderimde gidenler kilitli, kalan taslak ve nedeni yazılı.
6. İmza, özette olmayan ya da kaydedilmemiş siparişe basılmıyor; bir kart değişince yalnız o kart imza istiyor.
7. Farklı para birimlerinde genel tutar yok.
8. "Hepsini gönder" gönderilebilir bir kart varken açık, hiç yokken kapalı ve nedeni altında yazıyor. İmza, özetin sonuna inilmeden açılmıyor.
9. Kendi düğme, rozet, kart ya da pencere sınıfı yok; `--bs-primary` değişince bütün birincil parçalar değişiyor.
10. 390 px'te sayfa yatay kaymıyor; dokunma hedefleri en az 44 px; koyu tema ve Arapça bozulmuyor.
11. Kampanya, strateji ya da stok yazısı hiçbir yerde yok.

## 8. Teslim

Tek HTML dosyası ve kısa not: 5. bölümdeki öneri, 7. bölümün sonuçları, emin olmadığın yerler.
