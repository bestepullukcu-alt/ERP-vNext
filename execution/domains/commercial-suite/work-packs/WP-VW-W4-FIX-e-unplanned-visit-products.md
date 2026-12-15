# WORK PACKAGE — WP-VW-W4-FIX-e · Plan dışı ziyarette ürün: açarken seçilir, raporda eklenir — 2026-12-15

> **Durum: TASLAK** — §0'daki CT varsayılanları kullanıcı onayı bekliyor. Onaydan sonra kod istemi §İstem'dedir.
>
> **CT, 2026-12-15.**
> - **Kaynak:** WP-VW-W3-FIX-2 canlı E4'ünden sonra kullanıcıyla birlikte yapılan canlı deneme (yerel filo, 2026-12-15, dal `wp/vw-w3-fix-2` = PR #544). Bugün 17:00'ye ABDULHALİM AYDIN için plan dışı ziyaret açıldı, başlatıldı, bitirildi; rapor açıldı, gönderilmedi.
> - **Canlı bulgular:**
>     1. "Plan dışı ziyaret" penceresinde yalnız doktor / eczane ve saat var; ürün seçilemiyor.
>     2. Detay panelinde "Ne sunacağım: Planlanmış ürün yok." Ürün ekleme yolu yok ("Ürün uygula" yalnız taslak plan haftasında). Kurum satırı "—".
>     3. Sunum: "Bu ziyarette sunulacak onaylı içerik yok." Buna karşın "İleri", "Ürün atla", boş önizleme kutusu ve boş ürün süresi şeridi çiziliyor.
>     4. Rapor: Genel → Takip ve güvenlik → Doktor profili → Özet. Ürün adımı yok ve "+ Plan dışı ürün sunuldu" seçimi **hiç görünmüyor**. Temsilci ürünsüz plan dışı ziyarette ne sunduğunu kaydedemiyor.
> - **Önceki paketler:** [WP-VW-W2](WP-VW-W2-calendar-workspace.md) (§A3 plan dışı ziyaret) · [WP-VW-W4](WP-VW-W4-report-v2.md) (rapor v2, plan dışı ürün; W4-FIX-a…d) · [WP-VW-W3-FIX-2](WP-VW-W3-FIX-2-product-without-content.md) (içeriksiz ürün kartı, `product-content` okuması).
> - **Kapsam:**
>     - CRM: plan dışı ziyaret oluşturma komutuna isteğe bağlı ürün listesi (mevcut komut, yeni komut yok).
>     - Web: plan dışı ziyaret penceresi (kurum + ürün), sunum sayfası boş durumu, detay paneli kurum satırı, rapor "+ Plan dışı ürün".
>     - Mobil: yalnız sözleşme notu.
>
> **Çalışma yeri:** PR #544 (WP-VW-W3-FIX-2) main'e girdikten sonra `origin/main` tabanından worktree `C:\tmp\vw-w4-fix-e-code`, dal `wp/vw-w4-fix-e`. Commit bu dala; push YOK. #544 girmeden başlanmaz: sunum sayfası ve "Ürün uygula" rozeti o PR'daki koda dayanır.

## 0. Kararlar

**Kullanıcı (2026-12-15):**
- Raporda ürün adımı yoksa "+ Plan dışı ürün sunuldu" Genel adımında çıksın.
- Sunumda ürün yoksa boş "İleri" ve "Ürün atla" gizlensin.
- Detay panelindeki boş kurum satırına bakılsın.
- Plan dışı ziyaret **açılırken** ürün eklenebilsin.

**CT (bu paketin varsayılanları; kullanıcı değiştirebilir):**

1. **Ürün, ziyaret açılırken seçilir ve ziyaretle dondurulur.**
    - Pencerede doktor seçildikten sonra isteğe bağlı bir "Ürünler" arama alanı çıkar. Arama, "Ürün uygula" ile aynı Web vekilini kullanır (`/CRM/VisitPlanning/api/products`); W3-FIX-2'deki "Sunum içeriği yok" rozeti burada da gösterilir ve seçimi engellemez.
    - En çok **5 ürün**. İlk seçilen **tanıtım**, diğerleri **hatırlatma** ("Ürün uygula" ile aynı kural).
    - CRM ürünleri oluşturma anında mevcut içerik çözücüsünden (`VisitContentSequenceResolver`) `rep-pick` olarak geçirir ve ziyaretin `ContentItems` alanına yazar. İçeriği olmayan ürün `WithoutContent` öğesi olur; sunumda W3-FIX-2 ürün kartı olarak gelir.
    - Ürün seçmeden açmak bugünkü gibi çalışır.
2. **Ürün listesi yalnız plan dışı ziyarette.** `unplanned` verilmeyen oluşturmada ürün listesi gönderilirse `400 planned_visit_products_unplanned_only`. Taslak hafta akışı ve planlama motoru değişmez.
3. **Kurum, doktorun kurum bağlantısından gelir.**
    - Doktor seçilince Web, doktorun kurumlarını okur (`GET api/crm/contacts/{contactId}/accounts`, yeni Web vekili).
    - Tek bağlantı varsa otomatik seçilir. Birden çok varsa "Kurum" seçimi zorunludur. Ziyaret hedefi `account-contact-link` olarak gönderilir; CRM kurumu bugünkü kuralla türetir (`AccountId` istemciden alınmaz).
    - Doktorun hiç kurum bağlantısı yoksa ziyaret bugünkü gibi `contact` hedefiyle açılır. Detay panelinde "—" yerine "Kurum bilgisi yok" yazar.
    - Eczane hedefi değişmez (kurumun kendisi).
4. **Sunum boş durumu.** Hiç slayt / ürün kartı yoksa temsilci kumandasında "Geri", "İleri", "Ürün atla", boş önizleme kutusu ve boş ürün süresi şeridi çizilmez. Boş durum metni ve "Ziyareti bitir" kalır. Notlar ve "Not al" sekmeleri çalışır; "İşaretler" sekmesi ürün olmadığı için gizlenir.
5. **Raporda ürün eklemek.**
    - Hiç ürün adımı yoksa "+ Plan dışı ürün sunuldu" seçimi Genel adımının altında çıkar. Ürün eklenince bugünkü gibi yeni bir ürün adımı açılır.
    - Bugünkü seçim yalnız ilk 100 ürünü listeliyor (`pageSize=100`). Yerel veride ürün sayısı 100'ün üzerinde. Seçim **aranabilir** olur: rapor vekiline arama parametresi geçirilir; vekil desteklemiyorsa DUR ve raporla.
6. **Sunum sırasında ürün eklemek kapsam dışı.** Yeni bir özellik; ayrı kullanıcı kararı (§Açık konular).

**Kapsam dışı:**
- Sunum sırasında ürün eklemek (§0.6).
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

| Konu | Kök (dosya:satır) |
|---|---|
| Plan dışı oluşturma gövdesi | `WC:336-351` `unplannedBody`: `targetType` `contact` / `pharmacy`, ürün alanı yok. Pencere `VW:1126-1190` (`searchContacts`, `post('/planned-visits/unplanned', …)`). |
| Oluşturma komutu | `PlannedVisitsController.cs:57-71` → `PV/Handlers/CommandHandlers/CreatePlannedVisitHandler.cs`: `Unplanned` → `Planned` durumu (`:109`), yalnız bugün (`:126-130`), hedef `ResolveTargetAsync` (`:140`), ürün / `ContentItems` yazımı yok. |
| Kurumun türetilmesi | `Domain/Entities/PlannedVisit.cs:30-43`: `AccountId` türetilir, istemciden alınmaz; `account-contact-link` hedefinde bağlantının kurumu. Plan motoru ziyaretleri bu hedefle açıyor (`VisitPlanningEngine.cs:1417`). Plan dışı doktor ziyareti `contact` hedefiyle açıldığı için kurum boş. |
| Doktorun kurumları | `AccountContactController.cs:65-68` `GET api/crm/contacts/{contactId}/accounts` (`crm.account-contact.read`). Web vekili yok. |
| Ürün → ziyaret içeriği | `VisitContentSequenceResolver.cs:53ff` `ResolveAsync` (`RepProducts` = `rep-pick`); motor sonucu `VisitPlanningEngine.cs:1470` ile `ContentItems`'a yazıyor. |
| Detay paneli kurum satırı | `VW:443` `v.accountDisplayName \|\| '—'`. |
| Sunum kumandası | `VPJ:250-270`: önizleme, `vp-nav` (Geri / İleri / Ürün atla) ve şerit her durumda çiziliyor; boş metin `VPJ:208`, `:307`. |
| Rapor "+ Plan dışı ürün" | `VR:354`: yalnız **son ürün bölümünün** altında (`i === productSections.length - 1`); bölüm yoksa hiç çizilmez. `VR:358-364` `addProductHtml`, `VR:910-918` `addProduct`. Ürün listesi `VR:95` `GET /products?pageSize=100&pageNumber=1`. |
| Sunucu plan dışı bölümü kabul ediyor | `VisitReport/V2/VisitReportV2Rules.cs:157-170` `ApplyServerFields`: planda olmayan ürün `Unplanned = true`. Plan dışı ürün yolculuk ilerletmez (`VisitReportV2Handlers.cs:486`). |

## NE

### 1. CRM · plan dışı ziyaret ürünlerle açılır
- `CreatePlannedVisitRequest` / `CreatePlannedVisitCommand`'a **ek** alan: `Products: [{ productId, role? }]` (isteğe bağlı).
- Yalnız `Unplanned == true` iken kabul edilir; aksi halde `400 planned_visit_products_unplanned_only`.
- En çok 5 ürün, yinelenen ürün tekilleştirilir; 6 ve üstü `400 planned_visit_products_too_many`. `Guid.Empty` → 400.
- Ürünler `VisitContentSequenceResolver` ile `rep-pick` olarak çözülür; sonuç ziyaretin `ContentItems` alanına yazılır (motorla aynı dönüştürme). Rol verilmezse ilk ürün `promo`, diğerleri `reminder`.
- Çözücü bir ürünü düşürmez (W3-FIX-2 bağlamı); içeriksiz ürün `WithoutContent` olur.
- Yeni komut YOK; mevcut komutun gövdesi genişler. Hata kodları `VisitWorkspaceErrorCodes`'a eklenir ve Web `WC:204-207` bilinen kod listesine girer.

### 2. Web · plan dışı ziyaret penceresi
- Doktor seçilince:
    - Kurumlar okunur (yeni vekil `GET /CRM/VisitWorkspace/api/contacts/{id}/accounts`, CRM anahtarlarının hepsini ister). Tek bağlantı → otomatik; birden çok → zorunlu "Kurum" seçimi; hiç yok → `contact` hedefi.
    - "Ürünler (isteğe bağlı)" arama alanı çıkar: `/CRM/VisitPlanning/api/products` + `product-content` rozeti. Seçilenler sırayla çip olarak görünür, ilk çipte "tanıtım", diğerlerinde "hatırlatma"; çip kaldırılabilir; en çok 5.
- `unplannedBody` hedefi `account-contact-link` (bağlantı varsa) ve `products` alanını gönderir. Eczane akışı değişmez.
- Okuma başarısız olursa pencere bugünkü gibi çalışır (kurumsuz, ürünsüz); kullanıcı engellenmez.

### 3. Web · detay paneli
- Kurum yoksa "—" yerine "Kurum bilgisi yok" (yeni metin, 7 dil).

### 4. Web · sunum boş durumu
- Slayt yoksa kumandada önizleme, `vp-nav` ve ürün şeridi çizilmez; "İşaretler" sekmesi gizlenir; "Notlar" boş durum metnini, "Not al" ziyaret notunu gösterir; "Ziyareti bitir" çalışır.
- Doktor tarafı bugünkü boş durum metnini gösterir.
- `captureBody` ürünsüz ziyarette `productTimings`, `marks`, `slideTimings` göndermez (bugün de boş; test ile sabitlenir).

### 5. Web · rapor "+ Plan dışı ürün"
- `productSections` boşsa seçim Genel adımının sonunda çizilir. Ürün eklenince bugünkü `addProduct` akışı (yeni adım, "plan dışı ürün" etiketi).
- Seçim aranabilir olur (§0.5). Bugünkü `<select>` yerine arama kutusu + sonuç listesi; rapor vekili arama parametresini MDM seçicisine geçirir.

## KORU / YAPMA
- Yeni yazma komutu YOK. Mimari testin denetimsiz komut sayısı değişmez; §37 sayıyı yazar.
- Taslak hafta, "Ürün uygula" ve planlama motoru değişmez.
- `AccountId` istemciden alınmaz; kurum yalnız hedeften türetilir.
- Sunum ve takvim yanıtlarında alan adı ve sırası değişmez; mobil sözleşmesi kırılmaz.
- Yeni metinler **7 dil** (en, tr, fr, es, zh, ar, ru), görünüm resx'lerine: `VisitWorkspaceIndex.*`, `VisitPresentationIndex.*`, rapor görünümü. `SharedResource`'a dokunma. TR diakritikli.
- Seed, grant ve göç YOK. Temsilcide `crm.account-contact.read` yoksa grant yazılmaz: DUR ve raporla.
- `.antigravity/**`, `ocelot.json`, `_Layout.cshtml` değişmez.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
CRM Application, Web, mimari testler: tabanı ölç, farkı yaz. Build 0 hata.

**Yeni testler (üretim koduyla; kendi kopyasıyla değil):**
1. CRM oluşturma: `unplanned` + 2 ürün (biri içerikli, biri içeriksiz) → `ContentItems` 2 öğe, sırası korunur, roller `promo` / `reminder`, içeriksiz öğe `no_approved_content` uyarısıyla.
2. CRM oluşturma: `unplanned` olmadan ürün → 400 `planned_visit_products_unplanned_only`; 6 ürün → 400 `planned_visit_products_too_many`; ürünsüz plan dışı → bugünkü gibi 201, `ContentItems` boş.
3. CRM oluşturma: `account-contact-link` hedefli plan dışı → `AccountId` bağlantının kurumu; başka kiracının bağlantısı → 404.
4. Web `unplannedBody`: bağlantı varsa `targetType = account-contact-link`; ürün sırası ve sınırı; eczane gövdesi değişmedi.
5. Web sunum: slaytsız durumda kumanda `vp-nav` ve önizleme içermez; `captureBody` boş.
6. Web rapor: `productSections` boş → Genel adımı "+ Plan dışı ürün" denetimini içerir; bir bölüm varken denetim yalnız son bölümün altında (değişmedi).
7. Web vekilleri: yeni `contacts/{id}/accounts` vekili CRM anahtarlarının hepsini ister (204 tuzağı).

Web testleri Node / xUnit olur; bu makinede vitest koşmuyor.

**Sabotaj (her biri ilgili testi kırmalı):**
- `unplanned` denetimi kaldırılırsa test 2 kırmızı.
- Rapor denetimi yeniden yalnız son bölüme bağlanırsa test 6 kırmızı.
- Sunumda `vp-nav` koşulsuz çizilirse test 5 kırmızı.

### E4 (canlı, yerel filo; CT, kullanıcıyla)
1. Plan dışı ziyaret penceresi: doktor seç → kurum otomatik ya da seçimli → TUTUKON NEO + TUTUKON seç (NEO'da "Sunum içeriği yok" rozeti) → Ekle.
2. Detay paneli: kurum adı dolu; "Ne sunacağım" altında iki ürün, NEO'da "Sunum içeriği yok".
3. Başlat → sunum: NEO ürün kartı, ardından TUTUKON slaytları; işaretle → bitir; özette iki ürün.
4. Ürünsüz plan dışı ziyaret: sunumda yalnız boş durum metni ve "Ziyareti bitir"; "İleri" / "Ürün atla" yok.
5. Ürünsüz ziyaretin raporu: Genel adımında "+ Plan dışı ürün sunuldu"; aranabilir; ürün eklenince yeni adım açılır. Rapor gönderilmez.
6. Kurum bağlantısı olmayan doktor: ziyaret açılır, panelde "Kurum bilgisi yok".
7. Arapça (RTL) ve telefon genişliğinde pencere ve rapor denetimi taşmaz.

## Mobil notu (CT, paket kabulünden sonra)
- `POST api/crm/planned-visits` plan dışı gövdesinde isteğe bağlı `products: [{ productId, role? }]` (en çok 5). Doktor hedefinde kurum bağlantısı varsa `targetType: "account-contact-link"` önerilir; yoksa `contact`.
- Yeni hata kodları: `planned_visit_products_unplanned_only`, `planned_visit_products_too_many`.

## Açık konular
- **Sunum sırasında ürün eklemek** (§0.6): temsilci ziyarette planlamadığı bir ürünü sunmak isterse sunum ekranından ekleyebilsin mi? Yeni özellik; kullanıcı kararı.
- **Ziyaret açıldıktan sonra ürün değiştirmek:** bu paket yalnız açılışta seçimi getirir. Başlamamış plan dışı ziyarette detay panelinden ürün ekleme / çıkarma ayrı bir karar.

## İstem (W4-FIX-e · tek istem)

```text
Görev: WP-VW-W4-FIX-e — plan dışı ziyarette ürün: açarken seçilir, raporda eklenir; sunum boş durumu; kurum satırı.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-e-unplanned-visit-products.md
(ONAYLI olmalı; değilse başlama). Paketi baştan sona oku; §0 kararları, §NE 1–5, §KORU / YAPMA ve
§Acceptance bağlayıcıdır. Bağlam tablosundaki dosya:satır kökleri `374a5bc7d`'ye göredir; #544 birleştikten
sonra kayabilir, içerikle doğrula.

Ön koşul: PR #544 (WP-VW-W3-FIX-2) main'de olmalı. Değilse DUR.
Çalışma yeri: `git worktree add C:\tmp\vw-w4-fix-e-code -b wp/vw-w4-fix-e origin/main`.
Commit bu dala; push YOK, PR YOK.

Sıra:
1. Taban ölç: CRM Application, Web, mimari testler (geçen / kalan / atlanan; denetimsiz komut sayısı).
2. CRM: §NE 1. Önce testler (Acceptance 1–3), sonra kod.
3. Web: §NE 2 (pencere + iki vekil kullanımı), §NE 3, §NE 4, §NE 5. Acceptance 4–7 testleri.
4. Yeni metinler 7 dilde, görünüm resx'lerine.
5. Sabotaj: Acceptance'taki üç sabotajı uygula, kırmızıyı gör, geri al.
6. Son ölçüm: taban farkı, build 0 hata.

DUR ve raporla:
- Paketteki bir kök içerikle tutmuyorsa.
- Temsilci rolünde `crm.account-contact.read` yoksa (grant yazma).
- Rapor vekili ya da MDM seçicisi arama parametresini desteklemiyorsa.
- Yeni bir yazma komutu, `ocelot.json` değişikliği ya da mevcut alan adının / sırasının değişmesi gerekiyorsa.

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); sabotaj sonuçları;
paketten sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```
