# Mobil notu — ziyarete ekstra ürün: plan dışı açılışta, ziyaret kartında, sunumda ve raporda (2026-12-17)

> **Kimden:** CRM (CT). **Kime:** Android ekibi.
>
> **Kapsam:** [WP-VW-W4-FIX-e](../../WP-VW-W4-FIX-e-unplanned-visit-products.md) · kod PR #550 (dal `wp/vw-w4-fix-e`). Web'de yerel canlı denemede (E4, 2026-12-17) 11 adımın 9'u geçti. Rapor gönderimiyle yolculuk adımı (6) ve kurumsuz doktor (9) sonraki tura kaldı.
>
> **Neden:** Temsilci plan dışı bir ziyarette ne sunduğunu kaydedemiyordu. Onaylı plandaki bir ziyarete de, sahada karar verdiği ek ürünü ekleyemiyordu. Web'de bu artık var; mobilde yok. Mobil de aynı davranışı, aşağıdaki aynı CRM uçlarıyla eklemeli.
>
> **Kural:** Mevcut uçların adresleri ve alanları değişmedi. Bir yeni uç var, birkaç yanıta yalnız **sona ek alan** geldi. Eski mobil sürüm bozulmaz; yalnız yeni özelliği görmez.
>
> **Durum:** PR #550 henüz main'de değil. Uçlar main'e girip canlıya çıkınca kullanılabilir. O zamana kadar yerel / test ortamında denenebilir.

## 1. İki tür ürün

| | Plan ürünü | Ekstra ürün |
|---|---|---|
| Nereden | Onaylı haftanın planı (`source` = `play`, `rep-pick`, `last-visit`, `portfolio`; boşsa `play` say) | Plan onaylandıktan sonra temsilcinin eklediği ürün: `source` = **`rep-extra`**. Plan dışı ziyaretin **bütün** ürünleri ekstradır. |
| Değiştirilebilir mi | Hayır. Çıkarılamaz; rolü ve sırası değişmez. Ekranda kilitli gösterin. | Evet, ama ziyaretin durumuna göre (§3). |
| İçerik yolculuğu | Rapor gönderilince ilerler | **İlerlemez.** Slaytları sunulur; süresi, işaretleri ve rapor adımı kaydedilir, ama yolculuk aşaması değişmez. Planlama motoru da onu "anlatılmış" saymaz. |
| Etiket | — | Kartta, sunum sekmesinde ve rapor adımında "ekstra" etiketi |

- Sınır: ziyaret başına en çok **5 ekstra ürün**. Plan dışı ziyarette bu, toplam ürün sayısıdır.
- Ekstra ürün, plandaki bir ürünü tekrar edemez.
- Rol: `promo` (tanıtım) ya da `non-promo` (hatırlatma).
    - Plan dışı ziyarette varsayılan: ilk ürün `promo`, diğerleri `non-promo`.
    - Planlı ziyarete sonradan eklenen ekstra ürünün varsayılanı `non-promo`.
    - Birden çok tanıtım serbesttir.

## 2. Plan dışı ziyaret: kurum ve ürünle açılış

### 2.1 Doktorun kurumu
`GET api/crm/contacts/{contactId}/accounts` (izin `crm.account-contact.read`). Bu uç önceden de vardı.
- Yalnız `status` = `active` (ya da boş) olan bağlantıları sayın. Kimlik alanı `linkId`; gösterilecek ad `accountName` (yoksa `accountCode`).
- **Tek bağlantı** varsa kurumu otomatik seçin. Alanı salt okunur gösterin.
- **Birden çok bağlantı** varsa "Kurum" seçimi zorunludur.
- **Hiç bağlantı yoksa** ziyareti eskisi gibi `contact` hedefiyle açın.
- Okuma başarısız olursa temsilciyi durdurmayın. Ziyareti kurumsuz açın, eski davranışla aynı.

### 2.2 Ürün seçimi (isteğe bağlı)
- Arama: MDM `GET api/global-products/selector?search=<en az 2 harf>&pageNumber=1&pageSize=20` (izin `mdm.global-products.read`, en çok 100).
- "Sunum içeriği yok" rozeti: `GET api/crm/visit-plan/product-content?productIds=<id1,id2,…>` (izin `crm.visit-plan.read`). İçeriği olmayan ürün de seçilebilir; rozet yalnız bilgidir, seçimi engellemez.

### 2.3 Oluşturma
`POST api/crm/planned-visits` (bugünkü uç ve gövde). Değişen iki alan:

```json
{
  "targetType": "account-contact-link",
  "targetId": "<linkId>",
  "unplanned": true,
  "plannedDate": "<bugün>",
  "plannedStartTime": "14:00",
  "products": [
    { "productId": "<global product id>", "role": "promo" },
    { "productId": "<global product id>", "role": "non-promo" }
  ]
}
```

- `targetType`:
    - kurum bağlantısı seçildiyse `account-contact-link`, `targetId` = `linkId`;
    - bağlantı yoksa eskisi gibi `contact`, `targetId` = doktor kimliği;
    - eczane ziyaretinde değişiklik yok.
- `accountId` göndermeyin. CRM kurumu bağlantıdan kendisi türetir.
- `products` isteğe bağlıdır. Ürünsüz plan dışı ziyaret eskisi gibi açılır.
- Hatalar (400):

  | Kod | Ne zaman |
  |---|---|
  | `planned_visit_products_unplanned_only` | `unplanned` olmadan ürün gönderildi |
  | `planned_visit_products_too_many` | 6 ya da daha çok ürün |
  | `planned_visit_products_duplicate` | aynı ürün iki kez |
  | `planned_visit_products_invalid` | boş kimlik ya da bilinmeyen rol |

  Başka kiracının bağlantısı ya da bulunamayan bağlantı 404 döner.

## 3. Ekstra ürünleri değiştirme — YENİ UÇ

`PUT api/crm/planned-visits/{plannedVisitId}/extra-products` (izin `crm.planned-visit.manage`)

```json
{ "products": [ { "productId": "…", "role": "non-promo" } ], "expectedVersion": 7 }
```

- `products` ziyaretin **ekstra listesinin tamamıdır**, sırasıyla. Plan ürünlerini göndermeyin; CRM onlara dokunmaz.
- Yanıt `data`:

  ```json
  { "plannedVisitId": "…", "version": 8, "contentItems": [ … ] }
  ```

  `contentItems` ziyaretin yeni ürün listesinin tamamıdır: önce plan ürünleri, sonra ekstralar. Yerel kopyanızı bununla değiştirin ve yeni `version`'ı saklayın.
- **`expectedVersion`'ı her zaman gönderin.**
    - Sürümü `GET api/crm/planned-visits/{id}` yanıtındaki `version` alanından ya da bir önceki PUT yanıtından alın.
    - Uyuşmazlıkta 409 `planned_visit_concurrency_conflict` döner. Ziyareti yeniden okuyun ve temsilciye gösterin.
    - Web şu an sürüm göndermiyor; bu açık bir karar konusu. Mobil, çevrimdışı kuyruk yüzünden göndermeli.
- **Ne zaman ne yapılabilir** (CRM ayrıca denetler; ekran da aynı kuralla düğme göstermeli):

  | Ziyaret durumu (`workStatus` / hafta) | Ekstra ürün |
  |---|---|
  | Taslak hafta | Yok (eskisi gibi "Ürün uygula"). PUT 409 `planned_visit_extra_products_draft` |
  | Onaylı ya da plan dışı, başlamadı (`planned`, `today`) | Ekle, çıkar, rol değiştir, sırala |
  | Devam ediyor (`in_progress`) | **Yalnız sona ekleme.** Mevcut ekstralar aynı sıra ve rolle başta kalmalı; yoksa 409 `planned_visit_extra_products_locked_in_progress` |
  | Bitti, raporlandı, iptal, yapılamadı, arşiv | Salt okunur. PUT 409 `planned_visit_extra_products_closed` |

- Diğer hatalar:

  | Kod | Durum | Ne zaman |
  |---|---|---|
  | `planned_visit_extra_products_in_plan` | 400 | Ekstra ürün plandaki bir ürünü tekrar ediyor |
  | `planned_visit_extra_products_too_many` | 400 | 5'ten çok ekstra ürün |
  | `planned_visit_extra_products_duplicate` | 400 | Aynı ürün iki kez |
  | `planned_visit_extra_products_invalid` | 400 | Boş kimlik ya da bilinmeyen rol |
  | — | 404 | Başka kiracının ziyareti ya da temsilcinin göremediği ziyaret |
  | — | 403 | İzin yok |

- Her başarılı PUT denetim kaydına yazılır.

## 4. Okuma yanıtlarındaki ek alanlar

| Uç | Ek / ilgili alan | Kullanım |
|---|---|---|
| `GET api/crm/visit-workspace/calendar` | `plannedContent[].source` (sona ek) | Ziyaret kartında ekstra ürüne "ekstra" etiketi. `accountDisplayName` boşsa "Kurum bilgisi yok" yazın; "—" yazmayın. |
| `GET api/crm/planned-visits/{id}` | `version`, `contentItems[].source`, `workStatus`, `accountDisplayName` (önceden vardı) | Düzenleme ekranının kaynağı ve PUT'un `expectedVersion`'ı |
| `GET api/crm/visit-presentation/{plannedVisitId}` | slaytta `source` (sona ek) | Sunumda ekstra ürünün sekmesinde "ekstra" etiketi |
| `GET api/crm/visit-report/v2/prefill` ve taslak okuması | ürün bölümünde `extra` (sona ek; `true` ise `unplanned` da `true`) | Rapor adımında "ekstra ürün" etiketi. `extra` ve `unplanned` alanlarını sunucu doldurur; istemcinin gönderdiği değer yok sayılır. |

Eski kayıtlarda `source` boş gelebilir. Boş değeri `play` sayın.

## 5. Ekran davranışı (Web'de denenen akış)

1. **Plan dışı ziyaret penceresi:**
    - Doktoru seçin. Kurum otomatik gelir ya da seçilir (§2.1).
    - "Ürünler (isteğe bağlı)" alanında aranan ürün çip olur. Her çipte tanıtım / hatırlatma seçimi ve kaldırma düğmesi var; en çok 5 çip.
    - Saat seçilir, "Ekle" ile ziyaret açılır.
    - Doktor seçildikten sonra arama sonuç listesini kapatın, yalnız seçilen doktoru gösterin. Web'de liste açık kalıyor ve "Ekle"yi ekranın dışına itiyor; Web'de de düzeltilecek.
2. **Ziyaret kartı / detay:**
    - Onaylı ya da plan dışı bir ziyarette "Ne sunacağım" başlığının yanında "Ürünleri düzenle" düğmesi var.
    - Açılan pencerede plan ürünleri kilitli çiptir ("Plan ürünü · değiştirilemez"); yalnız ekstra çipler değişir.
    - Kaydet → §3 PUT.
    - Taslak haftada bu düğme yoktur.
3. **Sunum (ziyaret sürerken):**
    - Kumandada "+ Ürün ekle" düğmesi var. Pencerede mevcut bütün ürünler kilitlidir; yalnız ekleme açık.
    - Kaydet → §3 PUT (sona ekleme). Ardından sunumu yeniden okuyun.
    - Yeni ürün listenin sonuna gelir. Temsilciyi yeni ürüne geçirin.
    - O ana kadarki ürün süreleri, işaretler ve notlar **korunmalı**: yerel sayaçları sıfırlamayın.
    - İçeriksiz ürün, "Onaylı sunum içeriği yok · sözlü anlatım" kartıyla gelir.
4. **Ürünsüz sunum (boş durum):**
    - "Geri", "İleri", "Ürün atla", boş önizleme, boş ürün süre şeridi ve "İşaretler" sekmesi gösterilmez.
    - Bir kez boş durum metni, "+ Ürün ekle", "Notlar" / "Not al" ve "Ziyareti bitir" gösterilir.
    - Capture gövdesinde (`PUT api/crm/visit-execution/{id}/capture`) ürünsüz ziyarette `productTimings`, `marks` ve `slideTimings` göndermeyin.
    - Sunum sırasında eklenen ekstra ürünün süre ve işaret kaydı kabul edilir: CRM, ziyaretin o anki ürün listesine bakar.
5. **Rapor:**
    - Ekstra ürünün adımı başlıkta "ekstra ürün" etiketiyle gelir (§4 `extra`).
    - "+ Plan dışı ürün sunuldu":
        - ürün adımı varsa son ürün adımının altında (eskisi gibi);
        - **hiç ürün adımı yoksa Genel adımının altında**.
    - Seçim aranabilir olmalı (§2.2 seçici, `search=`). İlk 100 ürünle sınırlı liste yetmez: ürün sayısı 100'ün üzerinde.
    - Eklenen ürün yeni bir adım olarak açılır.
6. **Ziyaret özeti:** Her ürünün süresi, ekstra ürünler dahil, ayrı satırda gösterilir. Süreyi "38 sn" / "1 dk 05 sn" gibi birimiyle yazın. Web'de "00:38 dk" biçimi hatalı; Web'de de düzeltilecek.

## 6. Mobil için yapılacaklar (özet)

- [ ] Plan dışı ziyaret: doktorun kurumları (§2.1), ürün seçici + rozet + rol (§2.2), gövdede `account-contact-link` ve `products` (§2.3).
- [ ] Ziyaret kartı: "ekstra" etiketi; "Kurum bilgisi yok"; "Ürünleri düzenle" (§3 kurallarıyla).
- [ ] Sunum: "+ Ürün ekle" (yalnız sürerken, sona ekleme); yeniden okuma; sayaçları koruma; ürünsüz boş durum (§5.3–5.4).
- [ ] Rapor: "ekstra ürün" etiketi; ürün adımı yokken Genel'de "+ Plan dışı ürün sunuldu"; aranabilir seçim (§5.5).
- [ ] PUT'ta her zaman `expectedVersion`; 409 çakışmada yeniden okuma.
- [ ] Yeni hata kodlarının (§2.3, §3) 7 dilde mesajları. Bilinmeyen kod uygulamayı çökertmemeli.
- [ ] Çevrimdışı: PUT kuyruğa alınırsa gönderimde 409 `…locked_in_progress` / `…closed` / çakışma gelebilir. Kullanıcıya gösterin, sessizce atmayın.

## 7. Açık konular (mobili bekletmez)

- Rapor gönderiminde yalnız plan ürününün yolculuğunun ilerlediği canlıda henüz denenmedi (Web E4 adım 6). Kural CRM testleriyle sabit.
- Arapça görünümde içerik aşamasının adı (ör. "Farkındalık") Türkçe geliyor. Bu ad kiracının içerik verisinden geliyor ve çevirisi içerik modülünde ayrıca ele alınacak. Mobil, gelen adı olduğu gibi göstersin.
