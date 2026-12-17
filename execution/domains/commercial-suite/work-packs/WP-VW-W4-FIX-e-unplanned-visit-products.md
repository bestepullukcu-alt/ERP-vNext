# WORK PACKAGE — WP-VW-W4-FIX-e · Ziyarete ekstra ürün: plan dışı açılışta, detay panelinde, sunumda ve raporda — 2026-12-15

> **Durum: ONAYLI** (kullanıcı, 2026-12-15; 3. tur, §0 CT varsayılanları dahil). Kod istemi §İstem'de; ön koşul PR #544'ün main'de olması.
>
> **CT, 2026-12-15.**
> - **Kaynak:** WP-VW-W3-FIX-2 canlı E4'ünden sonra kullanıcıyla birlikte yapılan canlı deneme (yerel filo, 2026-12-15, dal `wp/vw-w3-fix-2` = PR #544). Bugün 17:00'ye ABDULHALİM AYDIN için plan dışı ziyaret açıldı, başlatıldı, bitirildi; rapor açıldı, gönderilmedi.
> - **Canlı bulgular:**
>     1. "Plan dışı ziyaret" penceresinde yalnız doktor / eczane ve saat var; ürün seçilemiyor.
>     2. Detay panelinde "Ne sunacağım: Planlanmış ürün yok." Ürün ekleme yolu yok ("Ürün uygula" yalnız taslak plan haftasında). Kurum satırı "—".
>     3. Sunum: "Bu ziyarette sunulacak onaylı içerik yok." Buna karşın "İleri", "Ürün atla", boş önizleme kutusu ve boş ürün süresi şeridi çiziliyor. Ürün eklenemiyor.
>     4. Rapor: Genel → Takip ve güvenlik → Doktor profili → Özet. Ürün adımı yok ve "+ Plan dışı ürün sunuldu" seçimi **hiç görünmüyor**. Temsilci ürünsüz plan dışı ziyarette ne sunduğunu kaydedemiyor.
> - **Önceki paketler:** [WP-VW-W2](WP-VW-W2-calendar-workspace.md) (§A3 plan dışı ziyaret) · [WP-VW-W4](WP-VW-W4-report-v2.md) (rapor v2, plan dışı ürün; W4-FIX-a…d) · [WP-VW-W3-FIX-2](WP-VW-W3-FIX-2-product-without-content.md) (içeriksiz ürün kartı, `product-content` okuması) · WP-VP-3C (ürün kaynakları, K-7).
> - **Kapsam:**
>     - CRM: plan dışı oluşturmaya isteğe bağlı ürün listesi (mevcut komut); ziyaretin **ekstra** ürünlerini değiştiren tek yeni dar komut; yeni ürün kaynağı `rep-extra`; ekstra ürünün içerik yolculuğunu ilerletmemesi (rapor + planlama motoru).
>     - Web: plan dışı ziyaret penceresi (kurum + ürün + rol), detay paneli (ekstra ürün düzenleme + kurum satırı), sunum (boş durum + "+ Ürün ekle"), rapor "+ Plan dışı ürün".
>     - Mobil: yalnız sözleşme notu.
>
> **Çalışma yeri:** PR #544 (WP-VW-W3-FIX-2) main'e girdikten sonra `origin/main` tabanından worktree `C:\tmp\vw-w4-fix-e-code`, dal `wp/vw-w4-fix-e`. Commit bu dala; push YOK. #544 girmeden başlanmaz: sunum sayfası ve "Ürün uygula" rozeti o PR'daki koda dayanır.

## 0. Kararlar

**Kullanıcı (2026-12-15):**
- Raporda ürün adımı yoksa "+ Plan dışı ürün sunuldu" Genel adımında çıksın.
- Sunumda ürün yoksa boş "İleri" ve "Ürün atla" gizlensin.
- Detay panelindeki boş kurum satırına bakılsın.
- Plan dışı ziyaret **açılırken** ürün eklenebilsin; en çok **5 ürün**.
- Her ürünün rolü **tanıtım / hatırlatma olarak seçilebilsin** (varsayılan: ilk ürün tanıtım, diğerleri hatırlatma).
- Ürünler **detay panelinden de değiştirilebilsin**; ürün **sunum sırasında ve rapor ekranında da** eklenebilsin.
- Bu yalnız plan dışı ziyaretlerde değil, **taslak haftadan gelen (planlı) ziyaretlerde de** geçerli olsun: detay panelinden ürün değiştirilebilsin, sunumda ekstra ürün eklenebilsin.
- **Ekstradan eklenen ürün içerik yolculuğunu ilerletmesin.**

**CT (kullanıcı kararlarının uygulanışı; kullanıcı değiştirebilir):**

1. **İki tür ürün.**
    - **Plan ürünü:** onaylı haftanın planından gelen ürün (`play`, `rep-pick` = "Ürün uygula", `last-visit`, `portfolio`). Bugünkü gibi davranır; yolculuğu ilerletir.
    - **Ekstra ürün:** plan onaylandıktan sonra temsilcinin eklediği ürün. Yeni kaynak değeri **`rep-extra`**. Plan dışı ziyaretin bütün ürünleri (açılışta seçilenler dahil) ekstra üründür, çünkü o ziyaretin planı yoktur.
2. **Ekstra ürün yolculuğu ilerletmez** (kullanıcı kararı). Ürün içerikliyse slaytları sunulur, süresi ve işaretleri kaydedilir, raporda adımı olur; ama:
    - rapor gönderiminde yolculuk aşaması ilerlemez;
    - planlama motoru, doktorun sonraki ziyaretlerinin içeriğini hesaplarken ekstra ürünü "anlatılmış" saymaz;
    - raporda adımın üstünde "ekstra ürün" etiketi görünür.

    Raporda sonradan eklenen "+ Plan dışı ürün sunuldu" bölümü bugünkü gibi zaten ilerletmez.
3. **Plan ürünü korunur.** Detay panelinde ve sunumda plan ürünleri kilitlidir: çıkarılamaz, rolü ve sırası değişmez. Temsilci yalnız ekstra ürünleri yönetir. Gerekçe: plan ürünleri yöneticinin onayladığı haftanın parçası.
4. **Taslak hafta değişmez.** Taslak haftadaki ziyarette ürünler bugünkü gibi "Ürün uygula" ile yönetilir; motor taslağı yeniden hesaplayabildiği için ekstra ürün taslak ziyarete eklenmez. Ekstra ürün yalnız **onaylı haftadaki** ziyarete ve **plan dışı** ziyarete eklenir. Ekstra ürün eklemek haftayı yeniden onaya düşürmez.
5. **Sınır.** Ziyaret başına en çok **5 ekstra ürün** (plan dışı ziyarette bu, toplam ürün sayısıdır). Ekstra ürün plandaki bir ürünü tekrar edemez.
6. **Rol seçimi.** Her ekstra ürün çipinde "Tanıtım / Hatırlatma" (`promo` / `non-promo`). Varsayılan: plan dışı ziyarette ilk ürün tanıtım, diğerleri hatırlatma; planlı ziyarete eklenen ekstra ürün hatırlatma. Birden çok tanıtım serbest.
7. **Ne zaman ne değişebilir** (sunum kayıtlarının bozulmaması için; yalnız ekstra ürünler):

    | Ziyaret durumu | Detay paneli | Sunum | Rapor |
    |---|---|---|---|
    | Taslak hafta | — ("Ürün uygula" bugünkü gibi) | — | — |
    | Onaylı / plan dışı, başlamadı | ekstra: ekle, çıkar, rol, sıra | — | — |
    | Devam ediyor | ekstra: yalnız **ekle** | ekstra: yalnız **ekle** | — |
    | Bitti / raporlandı | salt okunur | — | "+ Plan dışı ürün sunuldu" (bugünkü bölüm) |
    | İptal / yapılamadı / arşiv | salt okunur | — | — |

    Devam eden ziyarette çıkarma ve rol değiştirme kapalıdır: o ürüne ait süre ve işaretler kaydı geçersiz bırakırdı.
8. **Yeni dar komut.** Ekstra ürün değiştirme mevcut düzenleme komutuna eklenmez (o komut taslak plan alanlarını taşıyor ve ziyaret başladıktan sonra kapalı). Tek dar komut: `PUT api/crm/planned-visits/{id}/extra-products` (§NE 2). Denetim kaydı zorunlu (AUD-001, ortak iletici); mimari testteki denetimli komut sayısı +1 olur ve raporda yazılır.
9. **Sunumda ekleme.** Temsilci kumandasında "+ Ürün ekle" (onaylı ya da plan dışı ziyarette, yalnız devam ederken). Eklenen ürün listenin sonuna gelir: içerikliyse slaytları, içeriksizse ürün kartı. Sunum yeniden okunur; bu ana kadarki süre, işaret ve notlar korunur. Ürünsüz başlayan ziyarette boş durumda da bu düğme görünür.
10. **Kurum, doktorun kurum bağlantısından gelir** (plan dışı doktor ziyareti).
    - Doktor seçilince Web, doktorun kurumlarını okur (`GET api/crm/contacts/{contactId}/accounts`, yeni Web vekili).
    - Tek bağlantı varsa otomatik seçilir; birden çok varsa "Kurum" seçimi zorunludur. Hedef `account-contact-link` olarak gönderilir; CRM kurumu bugünkü kuralla türetir (`AccountId` istemciden alınmaz).
    - Hiç kurum bağlantısı yoksa ziyaret bugünkü gibi `contact` hedefiyle açılır; detay panelinde "—" yerine "Kurum bilgisi yok" yazar.
    - Eczane hedefi değişmez.
11. **Sunum boş durumu.** Hiç slayt / ürün kartı yoksa kumandada "Geri", "İleri", "Ürün atla", boş önizleme kutusu, boş ürün süresi şeridi ve "İşaretler" sekmesi çizilmez. Boş durum metni, "+ Ürün ekle", "Notlar", "Not al" ve "Ziyareti bitir" kalır.
12. **Rapor seçimi aranabilir.** Bugünkü seçim yalnız ilk 100 ürünü listeliyor (`pageSize=100`); yerel veride ürün sayısı 100'ün üzerinde. Seçim arama kutusu + sonuç listesi olur. Hiç ürün adımı yoksa Genel adımının altında çıkar.

**Kapsam dışı:**
- Taslak haftadaki ziyarete ekstra ürün (§0.4).
- Plan ürününü çıkarmak ya da rolünü değiştirmek (§0.3).
- Plan dışı ziyaretin ileri tarihe açılması (W2 kararı: yalnız bugün).
- Rapor v2'nin ürün sorularının içeriği.
- Rapor süresinin yerel gece yarısına göre sayılması → MOD-0155-FU11.

## Bağlam (CT kod okuması, dal `wp/vw-w3-fix-2` · `374a5bc7d`; #544 birleşince satırlar kayabilir)

Kısaltmalar:
- **VW** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/visit-workspace.js`
- **WC** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/workspace-core.js`
- **VPJ** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPresentation/visit-presentation.js`
- **VR** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitReport/visit-report.js`
- **PV** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/`
- **ENG** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/VisitPlanningEngine.cs`

| Konu | Kök (dosya:satır) |
|---|---|
| Plan dışı oluşturma gövdesi | `WC:336-351` `unplannedBody`: `targetType` `contact` / `pharmacy`, ürün alanı yok. Pencere `VW:1126-1190` (`searchContacts`, `post('/planned-visits/unplanned', …)`). |
| Oluşturma komutu | `PlannedVisitsController.cs:57-71` → `PV/Handlers/CommandHandlers/CreatePlannedVisitHandler.cs`: `Unplanned` → `Planned` durumu (`:109`), yalnız bugün (`:126-130`), hedef `ResolveTargetAsync` (`:140`), ürün / `ContentItems` yazımı yok. |
| Düzenleme komutu | `PV/Handlers/CommandHandlers/UpdatePlannedVisitHandler.cs`: plan alanları; ürün yok. Bu pakette değişmez (§0.8). |
| Ürün kaynakları | `Domain/Entities/PlannedVisit.cs:255-294` `PlannedVisitContentItem` (`Source`, `Order`, `Role` = `promo` / `non-promo`, `EffectiveSource()`); `:297-304` `PlannedVisitContentItemSources` (`play`, `rep-pick`, `last-visit`, `portfolio`, `All`). |
| Kurumun türetilmesi | `PlannedVisit.cs:30-43`: `AccountId` türetilir, istemciden alınmaz; `account-contact-link` hedefinde bağlantının kurumu. Motor ziyaretleri bu hedefle açıyor (`ENG:1417`). Plan dışı doktor ziyareti `contact` hedefiyle açıldığı için kurum boş. |
| Doktorun kurumları | `AccountContactController.cs:65-68` `GET api/crm/contacts/{contactId}/accounts` (`crm.account-contact.read`). Web vekili yok. |
| Ürün → ziyaret içeriği | `VisitContentSequenceResolver.cs:53ff` `ResolveAsync` (`RepProducts`); motor sonucu `ENG:1470` ile `ContentItems`'a yazıyor. |
| Motor geçmiş ziyaretleri "anlatılmış" sayıyor | `ENG:1527-1531` `PendingBefore` ve `ENG:1574-1577`: doktorun önceki ziyaretlerinin **bütün** `ContentItems`'ı (ürün, yolculuk) sayılıyor. Ekstra ürün burada dışlanmalı (§0.2). |
| Yolculuk ilerletme | `VisitReport/V2/VisitReportV2Handlers.cs:481-490` `AdvanceJourneysAsync`: `!s.Unplanned` bölümler için plan öğesinin yolculuğu ilerletiliyor. |
| Raporun plan dışı işareti | `VisitReport/V2/VisitReportV2Rules.cs:157-170` `ApplyServerFields`: `Unplanned = item is null`. Ekstra öğe için de `true` olmalı (§NE 7). |
| Yürütme kaydı ürünleri ziyaretten doğrular | `VisitExecution/VisitExecutionRules.cs:146-175` `ValidateCapture`: ürünler = ziyaretin **o anki** `ContentItems`'ı. Sunumda eklenen ürünün kaydı bu yüzden kabul edilir. |
| Detay paneli | `VW:443` kurum `v.accountDisplayName \|\| '—'`; ürün listesi `VW:462-475`. |
| Sunum kumandası | `VPJ:250-270`: önizleme, `vp-nav` (Geri / İleri / Ürün atla) ve şerit her durumda çiziliyor; boş metin `VPJ:208`, `:307`. |
| Rapor "+ Plan dışı ürün" | `VR:354`: yalnız **son ürün bölümünün** altında (`i === productSections.length - 1`); bölüm yoksa hiç çizilmez. `VR:358-364` `addProductHtml`, `VR:910-918` `addProduct`. Ürün listesi `VR:95` `GET /products?pageSize=100&pageNumber=1`. |

## NE

### 1. CRM · plan dışı ziyaret ürünlerle açılır
- `CreatePlannedVisitRequest` / `CreatePlannedVisitCommand`'a **ek** alan: `Products: [{ productId, role? }]` (isteğe bağlı). `role` ∈ `promo` / `non-promo`.
- Yalnız `Unplanned == true` iken kabul edilir; aksi halde `400 planned_visit_products_unplanned_only`.
- En çok 5 ürün; yinelenen → `400 planned_visit_products_duplicate`; 6 ve üstü → `400 planned_visit_products_too_many`; `Guid.Empty` ya da bilinmeyen rol → 400.
- Rol verilmezse ilk ürün `promo`, diğerleri `non-promo`.
- Ürünler `VisitContentSequenceResolver` ile çözülür; öğeler `Source = rep-extra` ile `ContentItems`'a yazılır (§0.1). Çözücü ürünü düşürmez; içeriksiz ürün `WithoutContent`.

### 2. CRM · ekstra ürün komutu
- `PUT api/crm/planned-visits/{plannedVisitId}/extra-products`, gövde `{ products: [{ productId, role }], expectedVersion }`, izin `crm.planned-visit.manage`.
- Gövde ziyaretin **ekstra** listesinin tamamıdır; plan ürünleri gövdede yer almaz ve dokunulmaz.
- Kurallar (§0.4, §0.5, §0.7):
    - Taslak haftadaki ziyaret → `409 planned_visit_extra_products_draft`.
    - Bitmiş, raporlanmış, iptal, yapılamadı ya da arşivlenmiş ziyaret → `409 planned_visit_extra_products_closed`.
    - Başlamamış ziyarette ekstra liste tamamen değiştirilir (ekle, çıkar, rol, sıra).
    - Devam eden ziyarette yeni liste mevcut ekstra listeyi aynı sırada ve aynı rollerle **önek** olarak içermeli; yalnız sona ekleme kabul. Aksi halde `409 planned_visit_extra_products_locked_in_progress`.
    - En çok 5 ekstra; plandaki bir ürünü tekrar eden ekstra → `400 planned_visit_extra_products_in_plan`; yinelenen / boş kimlik / bilinmeyen rol → 400.
    - `expectedVersion` uyuşmazsa bugünkü sürüm çakışması kodu. Kiracı ve kaynak (temsilci) sınırı oluşturmadaki gibi; başka kiracının ziyareti 404.
- Mevcut öğeler aynen korunur (dondurulmuş içerik yeniden çözülmez); yalnız yeni ürünler çözücüden geçer ve `Source = rep-extra`, `Order` = plan öğelerinden sonra gelir.
- Denetim kaydı ortak iletici ile (AUD-001). Mimari testteki denetimli komut sayısı +1; raporda yazılır.

### 3. CRM · ekstra ürün yolculuğu ilerletmez
- `PlannedVisitContentItemSources`'a `RepExtra = "rep-extra"`; `All` listesine eklenir.
- Rapor: `ApplyServerFields` ekstra öğede de `Unplanned = true` verir; böylece `AdvanceJourneysAsync` onu atlar. Rapor okumasına **ek** alan `extra: true` (ekstra öğe) — "ekstra ürün" etiketi için.
- Motor: `PendingBefore` ve `ENG:1574-1577` hesabı `rep-extra` öğeleri dışlar.
- Okuma yanıtlarında (sunum, takvim, detay) öğenin kaynağı bugün nasıl taşınıyorsa öyle taşınır; yeni değer eklemeli olarak görünür.

### 4. Web · plan dışı ziyaret penceresi
- Doktor seçilince:
    - Kurumlar okunur (yeni vekil `GET /CRM/VisitWorkspace/api/contacts/{id}/accounts`, CRM ucunun anahtarlarının hepsini ister). Tek bağlantı → otomatik; birden çok → zorunlu "Kurum" seçimi; hiç yok → `contact` hedefi.
    - "Ürünler (isteğe bağlı)" arama alanı: `/CRM/VisitPlanning/api/products` + `product-content` rozeti (engellemez). Seçilenler sırayla çip olur; her çipte "Tanıtım / Hatırlatma" (varsayılan §0.6); çip kaldırılabilir; en çok 5.
- `unplannedBody` hedefi `account-contact-link` (bağlantı varsa) ve `products` alanını gönderir. Eczane akışı değişmez.
- Okuma başarısız olursa pencere bugünkü gibi çalışır (kurumsuz, ürünsüz); kullanıcı engellenmez.

### 5. Web · detay paneli
- Kurum yoksa "—" yerine "Kurum bilgisi yok".
- Onaylı ya da plan dışı ziyarette "Ne sunacağım" başlığının yanında "Ürünleri düzenle" (§0.7 tablosuna göre). Düzenleyici pencereyle aynı bileşen (arama + çipler + rol).
    - Plan ürünleri kilitli çip olarak görünür; yalnız ekstra çipler değişir.
    - Ekstra ürünler listede "ekstra" etiketiyle ayrışır.
    - Kaydet → §NE 2 komutu (yeni Web vekili `PUT /CRM/VisitWorkspace/api/planned-visits/{id}/extra-products`). Devam eden ziyarette mevcut ekstra çipler de kilitli, yalnız ekleme açık.
- Taslak haftadaki ziyarette düğme yok; "Ürün uygula" bugünkü gibi.

### 6. Web · sunum
- **Boş durum** (§0.11): slayt yoksa kumandada önizleme, `vp-nav`, ürün şeridi ve "İşaretler" sekmesi çizilmez.
- **"+ Ürün ekle"** (§0.9): onaylı ya da plan dışı ziyarette, devam ederken. Aynı arama bileşeni; kaydet → §NE 2 komutu (sona ekleme). Ardından sunum yeniden okunur; yeni ürün(ler) sona eklenir, mevcut süre / işaret / not durumu korunur; temsilci yeni ürüne geçirilir. Ekstra ürünün sekmesinde "ekstra" etiketi.
- `captureBody` ürünsüz ziyarette `productTimings`, `marks`, `slideTimings` göndermez (test ile sabitlenir).

### 7. Web · rapor
- `productSections` boşsa "+ Plan dışı ürün sunuldu" Genel adımının sonunda çizilir. Ürün eklenince bugünkü `addProduct` akışı.
- Seçim aranabilir olur (§0.12): arama kutusu + sonuç listesi; rapor vekili arama parametresini MDM seçicisine geçirir.
- Ekstra öğeden gelen adımda "ekstra ürün" etiketi (§NE 3 `extra`).

## KORU / YAPMA
- Yalnız **bir** yeni yazma komutu (§NE 2); başka yeni komut YOK. Denetim kaydı zorunlu.
- Taslak hafta, "Ürün uygula" ve düzenleme komutu değişmez. Motorda yalnız §NE 3'teki dışlama.
- Plan ürünleri ekstra komutuyla değişmez (§0.3).
- Ekstra ürün yolculuğu ilerletmez ve motorun "anlatılmış" sayımına girmez (§0.2). Bu kuralın tek yeri §NE 3'tür; başka yerde kopyalanmaz.
- `AccountId` istemciden alınmaz; kurum yalnız hedeften türetilir.
- Devam eden ziyarette ekstra ürün çıkarılamaz, rolü ve sırası değişmez (§0.7).
- Sunum, takvim ve rapor yanıtlarında alan adı ve sırası değişmez; yalnız ek alan. Mobil sözleşmesi kırılmaz.
- Göç YOK: eski öğelerde `Source` null → `play` (bugünkü kural).
- Yeni metinler **7 dil** (en, tr, fr, es, zh, ar, ru), görünüm resx'lerine: `VisitWorkspaceIndex.*`, `VisitPresentationIndex.*`, rapor görünümü. `SharedResource`'a dokunma. TR diakritikli.
- Seed ve grant YOK. Temsilcide `crm.account-contact.read` ya da `crm.planned-visit.manage` yoksa grant yazılmaz: DUR ve raporla.
- `.antigravity/**`, `ocelot.json`, `_Layout.cshtml` değişmez.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
CRM Application, Web, mimari testler: tabanı ölç, farkı yaz. Build 0 hata.

**Yeni testler (üretim koduyla; kendi kopyasıyla değil):**
1. CRM oluşturma: `unplanned` + 2 ürün (biri içerikli, biri içeriksiz; ikincisi açıkça `promo`) → `ContentItems` 2 öğe, `Source = rep-extra`, sıra korunur, roller verildiği gibi; içeriksiz öğe `no_approved_content` uyarısıyla. Rol verilmezse ilk `promo`, diğerleri `non-promo`.
2. CRM oluşturma: `unplanned` olmadan ürün → 400 `…unplanned_only`; 6 ürün → 400 `…too_many`; yinelenen → 400 `…duplicate`; ürünsüz plan dışı → bugünkü gibi 201, `ContentItems` boş.
3. CRM oluşturma: `account-contact-link` hedefli plan dışı → `AccountId` bağlantının kurumu; başka kiracının bağlantısı → 404.
4. CRM ekstra komutu:
    - onaylı ziyaret, başlamamış: ekstra ekle / çıkar / rol → kabul; plan öğeleri aynen;
    - plandaki ürünü ekstra olarak ekle → 400 `…in_plan`; 6 ekstra → 400;
    - devam eden ziyaret: sona ekleme → kabul; çıkarma / rol değişimi → 409 `…locked_in_progress`;
    - taslak hafta → 409 `…draft`; bitmiş → 409 `…closed`;
    - başka kiracı → 404; izinsiz → 403; denetim kaydı yazılır.
5. CRM yürütme: devam eden ziyarete eklenen ekstra ürün için `productTimings` ve `marks` içeren kayıt → kabul (`ValidateCapture`).
6. CRM yolculuk: plan ürünü + ekstra ürün içeren ziyaretin raporu gönderilince yalnız plan ürününün yolculuğu ilerler; ekstra bölüm `Unplanned = true`, `extra = true`.
7. CRM motor: doktorun önceki ziyaretinde ekstra olarak anlatılan ürün sonraki ziyaretin "anlatılmış" sayımına girmez; aynı ürün plan ürünü olarak anlatıldıysa girer (değişmedi).
8. Web `unplannedBody`: bağlantı varsa `targetType = account-contact-link`; ürün sırası, rolleri ve sınırı; eczane gövdesi değişmedi.
9. Web sunum: slaytsız durumda kumanda `vp-nav` ve önizleme içermez; onaylı / plan dışı + devam ediyorsa "+ Ürün ekle" var, taslakta yok; `captureBody` boş.
10. Web rapor: `productSections` boş → Genel adımı "+ Plan dışı ürün" denetimini içerir; bir bölüm varken denetim yalnız son bölümün altında (değişmedi); ekstra adımda etiket.
11. Web vekilleri: yeni okuma ve yazma vekilleri CRM ucunun anahtarlarının hepsini ister (204 tuzağı).

Web testleri Node / xUnit olur; bu makinede vitest koşmuyor.

**Sabotaj (her biri ilgili testi kırmalı):**
- `ApplyServerFields`'taki ekstra kuralı kaldırılırsa test 6 kırmızı.
- Motordaki `rep-extra` dışlaması kaldırılırsa test 7 kırmızı.
- Ekstra komutundaki "devam ederken yalnız ekleme" kuralı kaldırılırsa test 4 kırmızı.
- Rapor denetimi yeniden yalnız son bölüme bağlanırsa test 10 kırmızı.
- Sunumda `vp-nav` koşulsuz çizilirse test 9 kırmızı.

### E4 (canlı, yerel filo; CT, kullanıcıyla)
1. Plan dışı ziyaret penceresi: doktor seç → kurum otomatik ya da seçimli → TUTUKON NEO + TUTUKON seç (NEO'da "Sunum içeriği yok" rozeti); TUTUKON'u "Tanıtım", NEO'yu "Hatırlatma" yap → Ekle.
2. Detay paneli: kurum adı dolu; iki ürün doğru rollerle, "ekstra" etiketiyle. "Ürünleri düzenle" ile bir ürün çıkar, bir ürün ekle → kaydedilir.
3. Onaylı haftadaki bir ziyaret: "Ürünleri düzenle" → plan ürünleri kilitli; bir ekstra ürün ekle → kaydedilir.
4. O ziyareti başlat → sunum: plan ürünleri, ardından ekstra ürün. Sunum sırasında "+ Ürün ekle" ile bir ürün daha ekle → sona gelir; önceki süreler korunur; işaretle → bitir; özette hepsi.
5. Devam eden ziyarette detay panelinde mevcut ürünler kilitli, yalnız ekleme açık.
6. Raporu gönder (yerel; kullanıcı izniyle): yalnız plan ürününün yolculuk aşaması ilerler; ekstra ürün adımında "ekstra ürün" etiketi.
7. Ürünsüz plan dışı ziyaret: sunumda boş durum metni, "+ Ürün ekle" ve "Ziyareti bitir"; "İleri" / "Ürün atla" yok.
8. Ürünsüz ziyaretin raporu: Genel adımında "+ Plan dışı ürün sunuldu"; aranabilir; ürün eklenince yeni adım açılır.
9. Kurum bağlantısı olmayan doktor: ziyaret açılır, panelde "Kurum bilgisi yok".
10. Taslak haftadaki ziyarette "Ürünleri düzenle" ve sunumda "+ Ürün ekle" görünmez; "Ürün uygula" bugünkü gibi.
11. Arapça (RTL) ve telefon genişliğinde pencere, düzenleyici, kumanda ve rapor denetimi taşmaz.

### E4 sonucu — 1. tur (CT + kullanıcı, yerel filo, dal `wp/vw-w4-fix-e` · `6ed3533d1`, 2026-12-17)

**9 / 11 geçti; 2 adım sonraki tura kaldı (kullanıcı kararı 2026-12-17); 4 düzeltme açıldı.**

| Adım | Sonuç | Kanıt |
|---|---|---|
| 1 | ✓ | Doktor seçilince tek kurum otomatik geldi; NEO'da "sunum içeriği yok" rozeti; roller seçilebildi; `POST …/unplanned` 201. |
| 2 | ✓ | Kurum adı dolu; iki ürün "ekstra" etiketli, doğru rollerde; bir ürün çıkarıldı, bir ürün eklendi; `PUT …/extra-products` 200. |
| 3 | ✓ | Onaylı haftadaki ziyarette plan ürünü kilitli ("Plan ürünü · değiştirilemez"); ekstra ürün eklendi; PUT 200. |
| 4 | ✓ | Sunumda önce plan ürünü, sonra ekstra; "+ Ürün ekle" ile eklenen ürün sona geldi (5/5); önceki ürünün süresi kaldığı yerden sürdü; işaret → bitir; özette üç ürün ve işaret. |
| 5 | ✓ | Devam eden ziyarette mevcut ürünlerin hepsi kilitli, yalnız ekleme açık. |
| 6 | ◐ **sonraki tur** | Raporda ekstra ürün adımı "ekstra ürün" etiketli. Rapor **gönderilmedi**; yalnız plan ürününün yolculuğunun ilerlediği canlıda ölçülmedi. |
| 7 | ✓ | Ürünsüz sunumda boş durum, "+ Ürün ekle", "Ziyareti bitir"; "İleri" / "Ürün atla" yok. |
| 8 | ✓ | Genel adımında "+ Plan dışı ürün sunuldu"; aranabilir; eklenen ürün yeni adım açtı. |
| 9 | ✗ **sonraki tur** | Yerel veride kurum bağlantısı olmayan aktif doktor yok (hepsi bağlı). Test doktoru oluşturulmadı. |
| 10 | ✓ | Taslak haftada "Ürünleri düzenle" gizli (panelde yalnız "Planı aç"); Planla modunda "Ürün uygula" bugünkü gibi. |
| 11 | ✓ | `ar` + 375 px: `dir=rtl`, belge genişliği = ekran; panel ve ürün penceresi sığıyor. |

Turda yerelde oluşan veri: 2 plan dışı ziyaret (biri ürünlü, biri ürünsüz); 2 ziyaret bitirildi, raporları gönderilmedi.

**E4 düzeltmeleri (sonraki kod turu, W4-FIX-e2):**

| No | Bulgu | Kök | Beklenen |
|---|---|---|---|
| D-1 | Plan dışı ziyaret penceresinde doktor seçildikten sonra arama sonuç listesi açık kalıyor; "Kurum" ve "Ürünler" alanları eklenince "Ekle" ekranın altına itiliyor. | `visit-workspace.js` seçim tıklaması (`[data-contact]` → `chooseDoctor`): liste yalnız `active` işaretleniyor, kapanmıyor. | Seçimden sonra liste kapanır; seçilen doktor tek satır olarak görünür ve "Değiştir" ile arama yeniden açılır. Eczane seçimi de aynı. |
| D-2 | Ürünsüz sunumda "Bu ziyarette sunulacak onaylı içerik yok." iki kez görünüyor. | `visit-presentation.js:288` (kumanda üstü) ve `:332` (Notlar sekmesi, `!slide`) aynı `NoSlides` metnini basıyor. | Metin bir kez (kumanda üstünde) görünür; Notlar sekmesi yalnız not alanını gösterir. Test 9'a eklenir. |
| D-3 | Ziyaret özetinde süre "00:38 dk" (dakika:saniye yanında "dk"). | `visit-presentation.js:507` `fmt(L.MinutesClock, C.clock(seconds))`; `MinutesClock` = "{0} dk" (W3-WEB-b, `13a264a81`'den beri; bu paketten önce de vardı). | Süre birimiyle doğru yazılır ("38 sn", "1 dk 05 sn" ya da yalnız "00:38"); 7 dilde. Bu paketin hatası değil, ama aynı ekranda görüldüğü için bu turda düzeltilir. |
| D-4 | Arapça görünümde içerik aşaması adı ("Farkındalık") Türkçe kalıyor. | Ad `plannedContent[].stageName`: kiracının içerik yolculuğu verisi (MOD-0162 yolculuk aşaması başlığı), resx değil. | **Bu paketin kapsamı dışında (XMC-001).** Aşama başlığının çok dilli tutulması içerik modülünde ayrı iş; sahibin kararı gerekir. W4-FIX-e2'de yapılmaz. |

**Sonraki tura kalanlar:**
- Adım 6, kullanıcı izniyle yerel rapor gönderimi: TUTUKON yolculuğu ilerlemeli; ALMIBA ve ANREST ilerlememeli.
- Adım 9 için kurum bağlantısı olmayan bir test doktoru gerekiyor. Yerelde oluşturmak kullanıcı izniyle yapılır.
- D-1…D-3 kodundan sonra adım 1, 4 ve 7 yeniden denenir.
- Açık karar (sapma 6): Web ekstra ürün PUT'unda `expectedVersion` göndermiyor. Mobil notu "her zaman gönderin" diyor.

## Mobil notu

Yazıldı (2026-12-17): [MOBILE-NOTE-2026-12-17-unplanned-visit-extra-products](mobile/2026-12-17-visit-extra-products/MOBILE-NOTE-2026-12-17-unplanned-visit-extra-products.md). Aşağıdaki özet paketin ilk hâlidir; bağlayıcı olan nottur.

### Mobil notu taslağı (CT, paket kabulünden sonra)
- `POST api/crm/planned-visits` plan dışı gövdesinde isteğe bağlı `products: [{ productId, role? }]` (en çok 5; `role` = `promo` / `non-promo`). Doktor hedefinde kurum bağlantısı varsa `targetType: "account-contact-link"` önerilir; yoksa `contact`.
- Yeni uç `PUT api/crm/planned-visits/{id}/extra-products` (onaylı ya da plan dışı ziyaret): başlamamışken ekstra listeyi tam değiştirir, devam ederken yalnız sona ekler; ardından sunum yeniden okunur.
- Ürün kaynağında yeni değer `rep-extra`; rapor okumasında ek alan `extra`. Ekstra ürün yolculuğu ilerletmez.
- Yeni hata kodları: `planned_visit_products_unplanned_only`, `…too_many`, `…duplicate`, `planned_visit_extra_products_draft`, `…closed`, `…locked_in_progress`, `…in_plan`.

## Açık konular
- Yok (kullanıcı kararları 2026-12-15 ile kapandı). Onaylayan §0 CT varsayılanlarını değiştirirse burada yazılır.

## İstem (W4-FIX-e · tek istem)

```text
Görev: WP-VW-W4-FIX-e — ziyarete ekstra ürün: plan dışı açılışta (rol seçimli), detay panelinde, sunum sırasında
ve raporda; ekstra ürün içerik yolculuğunu ilerletmez; sunum boş durumu; kurum satırı.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-e-unplanned-visit-products.md
(ONAYLI olmalı; değilse başlama). Paketi baştan sona oku; §0 kararları (özellikle §0.1–§0.3 ve §0.7 tablosu),
§NE 1–7, §KORU / YAPMA ve §Acceptance bağlayıcıdır. Bağlam tablosundaki dosya:satır kökleri `374a5bc7d`'ye
göredir; #544 birleştikten sonra kayabilir, içerikle doğrula.

Ön koşul: PR #544 (WP-VW-W3-FIX-2) main'de olmalı. Değilse DUR.
Çalışma yeri: `git worktree add C:\tmp\vw-w4-fix-e-code -b wp/vw-w4-fix-e origin/main`.
Commit bu dala; push YOK, PR YOK.

Sıra:
1. Taban ölç: CRM Application, Web, mimari testler (geçen / kalan / atlanan; denetimli ve denetimsiz komut sayısı).
2. CRM: §NE 1, §NE 2 (tek yeni komut + denetim kaydı), §NE 3 (`rep-extra`, rapor ve motor dışlaması).
   Önce testler (Acceptance 1–7), sonra kod.
3. Web: §NE 4 (pencere + kurum okuma vekili), §NE 5 (detay paneli + ekstra yazma vekili), §NE 6 (sunum boş
   durumu + "+ Ürün ekle"), §NE 7 (rapor). Acceptance 8–11 testleri.
4. Yeni metinler 7 dilde, görünüm resx'lerine.
5. Sabotaj: Acceptance'taki beş sabotajı uygula, kırmızıyı gör, geri al.
6. Son ölçüm: taban farkı, build 0 hata.

DUR ve raporla:
- Paketteki bir kök içerikle tutmuyorsa.
- Temsilci rolünde `crm.account-contact.read` ya da `crm.planned-visit.manage` yoksa (grant yazma).
- Rapor vekili ya da MDM seçicisi arama parametresini desteklemiyorsa.
- §NE 2 dışında yeni bir yazma komutu, `ocelot.json` değişikliği ya da mevcut alan adının / sırasının
  değişmesi gerekiyorsa.
- Motor dışlaması (§NE 3) planlama sonuçlarını ekstra öğe içermeyen ziyaretlerde de değiştiriyorsa.
- Sunumun yeniden okunması mevcut süre / işaret durumunu koruyamıyorsa.

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); sabotaj sonuçları;
paketten sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```
