# WORK PACKAGE — WP-VW-W3-FIX-2 · İçeriği olmayan ürün sunumda ve ziyarette görünür — 2026-12-11

> **Durum: ONAYLI** (kullanıcı, 2026-12-11). Kod istemi §İstem'de.
>
> **CT, 2026-12-11.**
> - **Kaynak:** Kullanıcı bulgusu (2026-12-11): "Ürün uygula" ile seçilen ürün, "Ziyarete başla" ile açılan sunumda yok. Kullanıcının kararı: içeriği olmayan ürün de sunumda planlanmış ürün olarak yer almalı.
> - **Canlı kanıt (yerel filo, 2026-12-11):** Örnek ziyaret `VP-f2c6014d-0110` (MEVLANA BALBAY · Amerikan Hastanesi · 23 Eki 2026):
>     - Ziyarette iki ürün var: TUTUKON NEO (`no_approved_content`, 0 adım) ve TUTUKON (3 adım).
>     - Detay paneli iki ürünü de gösteriyor.
>     - `GET /CRM/VisitPresentation/api/presentation/{id}` yalnız TUTUKON'un 3 slaytını ve `warnings: ["no_steps", "asset_not_available"]` döndürüyor. Sunum sayfası bu uyarıyı göstermiyor.
>     - "Ziyaret bitti" ekranında yalnız TUTUKON var. TUTUKON NEO için süre, tepki ya da itiraz kaydı yok.
>     - Yerel veride `rep-pick` kaynaklı 129 ziyaretin çoğunda içeriksiz ürün var.
> - **Önceki paketler:** [WP-VW-W3](WP-VW-W3-visit-execution.md) (W3-BE-b sunum okuması, W3-WEB-b sunum sayfası) · WP-VP-3C (temsilcinin ürün seçimi, K-7).
> - **Kapsam:**
>     - CRM: sunum okuması, takvim içerik öğesi (ek alan), bir yeni okuma ucu, yürütme kaydı doğrulamasında bir esneme.
>     - Web: sunum sayfası, çalışma alanı detay paneli, "Ürün uygula" penceresi.
>     - Mobil: yalnız sözleşme notu.
>
> **Çalışma yeri:** worktree `C:\tmp\vw-w3-fix-2-code`, dal `wp/vw-w3-fix-2`, taban `origin/main` (`0bbb6eb33`). Commit bu dala; push YOK.

## 0. Kararlar

**Kullanıcı (2026-12-11):** İçeriği olmayan ürün sunumda atlanmaz; planlanmış ürün olarak yer alır.

**CT (bu paketin varsayılanları; kullanıcı değiştirebilir):**

1. **Ürün kartı, iddiasız.** İçeriği olmayan ürün sunumda tek bir "ürün kartı" olarak gelir. Kartta yalnız şunlar olur:
    - ürün adı;
    - rol (tanıtım / hatırlatma);
    - "Onaylı sunum içeriği yok · sözlü anlatım" notu.

    İddia, madde işareti, kaynak ve görsel YOK. Gerekçe: onaylı (MLR'den geçmiş) içerik olmadan ekrana ürün iddiası yazmak uyum riski taşır.
2. **Neden ayrımı.** Kartın alt satırı nedeni söyler:
    - `no_approved_content`: "Bu ürün için yayımlanmış içerik yok."
    - `ambiguous_journey`: "Bu ürün için birden fazla içerik yolculuğu var; pazarlama birini seçmeli."
3. **Kayıt.** Ürün kartında süre, ilgi, işaretler, itiraz ve kişisel not diğer ürünlerdeki gibi kaydedilir. Sunucu bunları bugün de kabul ediyor (§Bağlam, `ValidateCapture`). Kart bir içerik adımı olmadığından **slayt süresi** gönderilmez.
4. **Geçmiş ziyaretler.** Yeni kural okuma anında uygulanır, göç YOK. Onay anında dondurulmuş eski ziyaretlerde de ürün kartı görünür, çünkü içeriksiz öğe ziyaret kaydında zaten var.
5. **"Ürün uygula" uyarısı engellemez.** Uyarı ürün düzeyindedir: yayımlanmış yolculuk sayısı 0 ya da birden çok. Hekim uzmanlığına göre hedef kitle süzmesi uyarıya katılmaz. Bu yüzden metin bir garanti değil, işarettir: "Bu ürünün yayımlanmış sunum içeriği yok; ziyarette ürün kartı olarak gelir."
6. **Mobil uyumluluk.** Sunum yanıtına yalnız **ek** alan eklenir. Eski mobil sürüm ürün kartını sıradan bir slayt sanıp boş adım kimliğiyle slayt süresi gönderebilir. Sunucu bu kaydı 400 ile reddetmez, sessizce düşürür (§NE 4).

**Kapsam dışı:**
- İçerik yolculuğu yazımı ve "birden çok yolculuk" sorununun çözümü (pazarlama verisi).
- Rapor v2'nin ürün bazlı soruları (W4). Bu paket yalnız ürünün rapora gelip gelmediğini doğrular (Acceptance).
- Rol uyuşmazlığı: yerel veride saklanan bütün `rep-pick` rolleri `promo`. Ayrı inceleme gerektiriyor: FU-VP-PICK-ROLE.

## Bağlam (CT kod okuması, `0bbb6eb33`)

Kısaltmalar:
- **PR** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPresentation/VisitPresentationRead.cs`
- **VX** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitExecution/`
- **VW** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/visit-workspace.js`
- **VPJ** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPresentation/`

| Konu | Kök (dosya:satır) |
|---|---|
| Sunum içeriksiz ürünü atlıyor | `PR:169-173`: `item.Steps.Count == 0` → `warnings.Add(NoSteps); continue;`. Slayt DTO'su `PR:21-35` (`VisitPresentationSlideDto`), uyarı kodları `PR:49ff`. |
| Ürün neden içeriksiz | `VisitContentSequenceResolver.cs:285-330` `BuildPickedItemAsync`: tek yayımlanmış yolculuk yoksa `VisitContentItem.WithoutContent(…, warning)`. Ürün hiç düşürülmez. Neden, öğenin `Warnings` alanında saklı (Mongo: `ContentItems[].Warnings = ["no_approved_content"]`). |
| Yürütme kaydı içeriksiz ürünü kabul ediyor | `VX/VisitExecutionRules.cs:150-175` `ValidateCapture`: ürünler = planın `ContentItems` ürünleri (adımsızlar dahil). `productTimings`, `marks`, `personalNotes` içeriksiz ürün için geçerli. `slideTimings` ise ürünün adımlarında olmayan `stepId` için 400 döndürüyor (`:170`). |
| Sunum sayfası | `VPJ/visit-presentation.js`: zamanlayıcı ve işaretler `slide.productId` anahtarlı (`:35`, `:238`, `:660-676`). Gönderim gövdesi `VPJ/presentation-core.js:192-201` `captureBody`: her slayt için `slideTimings`. Boş durum metni `NoSlides` (`:208`, `:281`). `warnings` hiç okunmuyor. |
| Detay paneli | `VW:462-475`: ürün kartı, adım sayısı varsa "N içerik adımı" (`ContentSteps`). İçeriksiz üründe alt satır boş. |
| Takvim içerik öğesi | `VisitReportModels.cs:127-139` `VisitCalendarPlannedContentDto` (neden alanı yok). Doldurulduğu yerler: `GetWorkspaceCalendarHandler.cs:280`, `GetVisitCalendarHandler.cs:223`. |
| "Ürün uygula" penceresi | `VW:1419-1457` (`openProducts`, `searchProducts` → Web vekili `/CRM/VisitPlanning/api/products` → MDM `api/global-products/selector`, `applyProducts`). Yolculuk bilgisi yok. |
| Ürün → yayımlanmış yolculuk okuması | `IContentEngagementJourneyReader.ResolvePublishedJourneysForProductsAsync`; çözücü kullanıyor. Dışarıya açık uç yok. |
| Mobil | DitenMultiApp `ErpVisitW3JourneyTest.kt`, `VisitExecutionDesignV2InstrumentedTest.kt`: `/api/crm/visit-presentation/{id}` okunuyor, `slideTimings` gönderiliyor. |

## NE

### 1. CRM · sunum okuması ürün kartı üretir
- `PR:169-173`: adımı olmayan öğe atlanmaz. Öğe için **tek** bir slayt eklenir:
    - `Kind = "product"`, `StepId = Guid.Empty`, `ContentId = Guid.Empty`;
    - `Title` = ürün adı (yoksa kod);
    - `Subtitle = null`; `Bullets`, `References`, `Objections` boş;
    - `Asset = ("none", null)`; `Presentation` notları boş (`TargetSeconds = null`);
    - `NoContentReason` = öğenin `Warnings` alanındaki ilk `no_approved_content` / `ambiguous_journey`; yoksa `no_approved_content`.
- `VisitPresentationSlideDto`'ya **ek** (sona, varsayılanlı) iki alan:
    - `string Kind = "content"` (`content` | `product`);
    - `string? NoContentReason = null`.

    Mevcut alanların adı ve sırası değişmez.
- Sıra: öğe sırası korunur (`Order`, sonra konum). Ürün kartı ürünün kendi yerinde durur.
- Uyarı `no_steps` yine eklenir. `asset_not_available` yalnız `content` slaytı varsa eklenir.
- Eczane ziyareti ve hatırlatma rolü için kural aynıdır: içeriksiz ürün tek kart.
- `no_content` yalnız ziyaretin hiç içerik öğesi yoksa döner (bugünkü gibi).

### 2. Web · sunum sayfası
- **Doktor ekranı (E4a):** `kind === 'product'` slaytı büyük ürün adı, rol rozeti ve sade "Ürün bilgisi" alanı olarak çizilir. Madde işareti, kaynak ya da görsel yer tutucusu çizilmez.
- **Temsilci kumandası (E4b):** Aynı kartta şunlar gösterilir:
    - "Onaylı sunum içeriği yok · sözlü anlatım";
    - neden satırı (§0.2).

    İlgi, işaret, itiraz ve kişisel not alanları diğer ürünlerdeki gibi çalışır. Konuşma notu ve hedef süre gösterilmez.
- **Kayıt:** `captureBody` (`presentation-core.js:192-201`), `kind === 'product'` slaytları için `slideTimings` üretmez. `productTimings` ürün kartında geçen süreyi sayar.
- **Bitiş özeti (E4c):** Ürün kartında süre kaydı olan ürün, diğer ürünler gibi satır olarak görünür.
- Sunumda yalnız ürün kartı varsa sayfa `NoSlides` boş durumunu göstermez, kartları gösterir. Hiç öğe yoksa bugünkü `NoSlides` kalır.

### 3. CRM + Web · detay paneli ve takvim öğesi
- **CRM:** `VisitCalendarPlannedContentDto`'ya **ek** alan `IReadOnlyList<string>? Warnings = null`; öğenin dondurulmuş uyarılarını taşır. İki doldurma yeri (`GetWorkspaceCalendarHandler.cs:280`, `GetVisitCalendarHandler.cs:223`) bu alanı geçirir.
- **Web detay paneli (`VW:462-475`):** `steps.length === 0` ürünün alt satırında uyarı tonunda "Sunum içeriği yok" yazar, nedeni ipucu (`title`) olarak verir. Tahmini süre satırı bugünkü kuralla kalır.

### 4. CRM · yürütme kaydı eski istemciyi kırmaz
- `VX/VisitExecutionRules.cs` `ValidateCapture`: bir `slideTimings` girdisi şu iki koşulu birlikte sağlıyorsa 400 dönmez, **sessizce düşürülür** (saklanmaz):
    - `StepId == Guid.Empty`;
    - ürünü planda var ve **adımsız**.

    Başka her geçersiz girdi bugünkü gibi 400 döner.
- Yeni yazma komutu YOK; yalnız mevcut doğrulamada bir esneme.

### 5. CRM + Web · "Ürün uygula" uyarısı
- **CRM yeni okuma ucu:** `GET api/crm/visit-plan/product-content?productIds={id,…}`.
    - Ürün başına yayımlanmış yolculuk sayısını döner: `[{ productId, publishedJourneyCount }]`.
    - Kaynak `IContentEngagementJourneyReader.ResolvePublishedJourneysForProductsAsync`. Hedef kitle süzmesi YOK (§0.5).
    - En çok 50 ürün; fazlası 400.
    - Kiracıyla sınırlı.
    - Yetki: `[HasPermission("crm.visit-plan.read")]`.
    - Gateway: mevcut `/api/crm/visit-plan/{everything}` rotası (`ocelot.json:3423`) bu yolu kapsar; yeni rota gerekmez, `ocelot.json` değişmez.
- **Web:** `VisitPlanningController`'a vekil `GET /CRM/VisitPlanning/api/product-content?productIds=…` (mevcut ürün vekilinin izin deseni).
- **Pencere (`VW:1419-1457`):** Arama sonuçları gelince görünen ürünler için bir toplu okuma yapılır. Sayı 0 olan ürünün yanında "Sunum içeriği yok", birden çok olanın yanında "Birden fazla içerik yolculuğu" rozeti çıkar. Seçim engellenmez.
- Okuma başarısız olursa rozet gösterilmez; pencere bugünkü gibi çalışır.

## KORU / YAPMA
- Sunum ve takvim yanıtlarında yalnız **ek** alan. Mevcut alanlar, adlar ve sıra değişmez; mobil sözleşmesi kırılmaz.
- Yeni yazma komutu YOK. Mimari testin denetimsiz komut sayısı değişmez; §37 sayıyı yazar.
- İçeriksiz ürün kartında iddia ya da serbest metin YOK (§0.1).
- Planlama motoru ve çözücü değişmez; ürünün ziyarete yazılma kuralı aynı kalır.
- Yeni metinler **7 dil** (en, tr, fr, es, zh, ar, ru), görünüm resx'lerine: `VisitPresentationIndex.*`, `VisitWorkspaceIndex.*`. `SharedResource`'a dokunma. TR diakritikli.
- Seed, grant ve göç YOK. Test verisi (`VP-f2c6014d-*`) silinmez.
- `.antigravity/**`, `ocelot.json`, `_Layout.cshtml` değişmez.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
CRM Application, Web, mimari testler: tabanı ölç, farkı yaz. Build 0 hata.

**Yeni testler (üretim koduyla; kendi kopyasıyla değil):**
1. Sunum okuması: içeriksiz ürün + içerikli ürün → sırasıyla 1 `product` kartı + N `content` slaytı. Neden alanı `no_approved_content` / `ambiguous_journey`; `no_steps` uyarısı.
2. Sunum okuması: yalnız içeriksiz ürün → yalnız kartlar; `no_content` yok.
3. `ValidateCapture`: adımsız ürüne `StepId = Empty` slayt süresi → kabul, saklanmaz. Adımlı ürüne bilinmeyen `stepId` → 400 (değişmedi). Planda olmayan ürün → 400 (değişmedi).
4. Takvim öğesi: içeriksiz öğe `warnings` taşır.
5. `product-content` ucu: 0 / 1 / 2 yolculuk; başka kiracının yolculuğu sayılmaz; 51 ürün → 400; izinsiz → 403.
6. Web `captureBody`: `product` slaytı için `slideTimings` yok, `productTimings` var. Bu bir Node / xUnit testi olur; bu makinede vitest koşmuyor.

**Sabotaj (her biri ilgili testi kırmalı):**
- `PR`'de `continue` geri konursa test 1 kırmızı.
- `ValidateCapture` esnemesi kaldırılırsa test 3 kırmızı.
- `captureBody` filtresi kaldırılırsa test 6 kırmızı.

### E4 (canlı, yerel filo; CT)
1. Ziyaret `VP-f2c6014d-0110` sunumu: TUTUKON NEO ürün kartı ("Bu ürün için yayımlanmış içerik yok"), ardından TUTUKON'un 3 slaytı.
2. Bugün için onaylı bir ziyarette içeriksiz ürünle başlat → ürün kartında ilgi ve itiraz işaretle → bitir. Özet ekranında iki ürün de süresiyle görünür. Kayıtta içeriksiz ürünün `productTimings` ve `marks` girdisi var, `slideTimings` girdisi yok.
3. Detay paneli: içeriksiz ürünün altında "Sunum içeriği yok".
4. "Ürün uygula": TUTUKON NEO aranınca "Sunum içeriği yok" rozeti; seçilebiliyor.
5. Rapor ekranı: içeriksiz ürün rapordaki ürün listesinde var. Yoksa raporla; ayrı takip olur, bu pakette düzeltilmez.
6. Arapça (RTL) ve telefon genişliğinde ürün kartı taşmaz.
7. Görsel karşılaştırma: ürün kartı mockup E4a / E4b'deki slayt düzeniyle uyumlu.

## Mobil notu (CT, paket kabulünden sonra)
- **Sunum:** `kind: "product"` slaytı ürün kartı olarak çizilir. `noContentReason` ile neden yazılır. Bu slayt için `slideTimings` gönderilmez; `productTimings`, `marks` ve `personalNotes` gönderilir.
- **Takvim:** `plannedContent[].warnings` ile içeriksiz ürün işaretlenir. Bu, [mobil ziyaret planlama rehberi](https://claude.ai/artifact/5PgW3kQzvRmapqpc9MXB4D)'ndeki M-4'tür.
- **Eski sürümler:** Ürün kartını sıradan slayt gibi gösterir. Boş adım kimliğiyle gönderilen slayt süresi sunucuda düşürülür (§NE 4); kayıt reddedilmez.

## Açık konular
- **FU-VP-PICK-ROLE:** Web "ilk seçilen tanıtım, diğerleri hatırlatma" diyor. Yerelde saklanan bütün `rep-pick` rolleri `promo`. Kök araştırılacak: istemci mi, sunucu `Merge` mı, eski veri mi.
- **Birden çok yolculuk:** `ambiguous_journey` veride görülürse pazarlamanın hangi yolculuğun geçerli olduğunu seçmesi gerekir. Ürün başına "varsayılan yolculuk" kararı ayrı bir iş.

## İstem (W3-FIX-2 · tek istem)

```text
Görev: WP-VW-W3-FIX-2 — içeriği olmayan ürün sunumda ve ziyarette görünür.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W3-FIX-2-product-without-content.md
(ONAYLI 2026-12-11). Paketi baştan sona oku; §0 kararları, §NE 1–5, §KORU / YAPMA ve
§Acceptance bağlayıcıdır. Bağlam tablosundaki dosya:satır kökleri `0bbb6eb33` tabanına göredir.

Çalışma yeri: `git worktree add C:\tmp\vw-w3-fix-2-code -b wp/vw-w3-fix-2 origin/main`.
Commit bu dala; push YOK, PR YOK.

Sıra:
1. Taban ölç: CRM Application, Web, mimari testler (geçen / kalan / atlanan; denetimsiz komut sayısı).
2. CRM: §NE 1 (sunum ürün kartı + DTO ek alanları), §NE 3 CRM kısmı (takvim öğesi `Warnings`),
   §NE 4 (`ValidateCapture` esnemesi), §NE 5 okuma ucu. Önce testler (Acceptance 1–5), sonra kod.
3. Web: §NE 2 (sunum sayfası + `captureBody`), §NE 3 detay paneli, §NE 5 vekil + pencere rozeti.
   Acceptance 6 testi (Node / xUnit; vitest bu makinede koşmuyor).
4. Yeni metinler 7 dilde, görünüm resx'lerine (`VisitPresentationIndex.*`, `VisitWorkspaceIndex.*`).
5. Sabotaj: Acceptance'taki üç sabotajı uygula, kırmızıyı gör, geri al.
6. Son ölçüm: taban farkı, build 0 hata.

DUR ve raporla:
- Paketteki bir dosya:satır kökü tutmuyorsa.
- Mevcut bir alan adının ya da sırasının değişmesi gerekiyorsa.
- Yeni bir yazma komutu ya da `ocelot.json` değişikliği gerekiyorsa.

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); sabotaj sonuçları;
pakettan sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```

