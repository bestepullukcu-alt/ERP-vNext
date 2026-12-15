# WORK PACKAGE — WP-VW-W4-FIX-e · Plan dışı ziyarette ürün: açılışta, detay panelinde, sunumda ve raporda — 2026-12-15

> **Durum: TASLAK** — 2. tur. Kullanıcı kararları (2026-12-15) §0'a işlendi; sunum sırasında ekleme yorumu (§0.6) kullanıcı teyidi bekliyor. Onaydan sonra kod istemi §İstem'dedir.
>
> **CT, 2026-12-15.**
> - **Kaynak:** WP-VW-W3-FIX-2 canlı E4'ünden sonra kullanıcıyla birlikte yapılan canlı deneme (yerel filo, 2026-12-15, dal `wp/vw-w3-fix-2` = PR #544). Bugün 17:00'ye ABDULHALİM AYDIN için plan dışı ziyaret açıldı, başlatıldı, bitirildi; rapor açıldı, gönderilmedi.
> - **Canlı bulgular:**
>     1. "Plan dışı ziyaret" penceresinde yalnız doktor / eczane ve saat var; ürün seçilemiyor.
>     2. Detay panelinde "Ne sunacağım: Planlanmış ürün yok." Ürün ekleme yolu yok ("Ürün uygula" yalnız taslak plan haftasında). Kurum satırı "—".
>     3. Sunum: "Bu ziyarette sunulacak onaylı içerik yok." Buna karşın "İleri", "Ürün atla", boş önizleme kutusu ve boş ürün süresi şeridi çiziliyor. Ürün eklenemiyor.
>     4. Rapor: Genel → Takip ve güvenlik → Doktor profili → Özet. Ürün adımı yok ve "+ Plan dışı ürün sunuldu" seçimi **hiç görünmüyor**. Temsilci ürünsüz plan dışı ziyarette ne sunduğunu kaydedemiyor.
> - **Önceki paketler:** [WP-VW-W2](WP-VW-W2-calendar-workspace.md) (§A3 plan dışı ziyaret) · [WP-VW-W4](WP-VW-W4-report-v2.md) (rapor v2, plan dışı ürün; W4-FIX-a…d) · [WP-VW-W3-FIX-2](WP-VW-W3-FIX-2-product-without-content.md) (içeriksiz ürün kartı, `product-content` okuması).
> - **Kapsam:**
>     - CRM: plan dışı ziyaret oluşturma komutuna isteğe bağlı ürün listesi (mevcut komut); plan dışı ziyaretin ürünlerini değiştiren **tek yeni dar komut**.
>     - Web: plan dışı ziyaret penceresi (kurum + ürün + rol), detay paneli (ürün düzenleme + kurum satırı), sunum sayfası (boş durum + ürün ekleme), rapor "+ Plan dışı ürün".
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
- Plan dışı ziyaretin ürünleri **detay panelinden de değiştirilebilsin**.
- Plan dışı ziyarette ürün **sunum sırasında ve rapor ekranında da** seçilebilsin.

**CT (kullanıcı kararlarının uygulanışı; kullanıcı değiştirebilir):**

1. **Ürün listesi ziyaretle saklanır.** Seçilen ürünler CRM'de mevcut içerik çözücüsünden (`VisitContentSequenceResolver`) `rep-pick` olarak geçer ve ziyaretin `ContentItems` alanına yazılır. İçeriği olmayan ürün `WithoutContent` öğesi olur ve sunumda W3-FIX-2 ürün kartı olarak gelir. Ürün seçmeden açmak bugünkü gibi çalışır.
2. **Yalnız plan dışı ziyaret.** Ürün listesi `unplanned` oluşturmada ve `Source = unplanned` ziyarette kabul edilir. Taslak hafta, "Ürün uygula" ve planlama motoru değişmez.
3. **Rol seçimi.** Her ürün çipinde "Tanıtım / Hatırlatma" seçimi var. Varsayılan: ilk ürün tanıtım, diğerleri hatırlatma. Birden çok tanıtım seçilebilir (kullanıcı serbest bıraktı; kısıt yok).
4. **Ne zaman ne değişebilir** (sunum kayıtlarının bozulmaması için):

    | Ziyaret durumu | Detay paneli | Sunum | Rapor |
    |---|---|---|---|
    | Başlamadı (bugün) | ekle, çıkar, rol değiştir, sırala | — | — |
    | Devam ediyor | yalnız **ekle** | yalnız **ekle** | — |
    | Bitti / raporlandı | salt okunur | — | "+ Plan dışı ürün sunuldu" (bugünkü rapor bölümü) |
    | İptal / yapılamadı / arşiv | salt okunur | — | — |

    Devam eden ziyarette çıkarma ve rol değiştirme kapalıdır: o ürüne ait süre ve işaretler kaydı geçersiz bırakırdı. Toplam sınır her durumda 5.
5. **Yeni dar komut.** Ürün değiştirme mevcut düzenleme komutuna eklenmez; o komut taslak plan alanlarını taşıyor ve ziyaret başladıktan sonra kapalı. Bunun yerine tek bir dar komut: `PUT api/crm/planned-visits/{id}/products` (yalnız plan dışı ziyaret, §NE 2). Denetim kaydı zorunlu (AUD-001, ortak iletici); mimari testteki denetimli komut sayısı +1 olur ve raporda yazılır.
6. **Sunum sırasında ekleme.** Temsilci kumandasında "+ Ürün ekle" (yalnız plan dışı ziyarette, yalnız devam ederken). Eklenen ürün listenin sonuna gelir: içerikliyse slaytları, içeriksizse ürün kartı. Sunum yeniden okunur; bu ana kadarki süre, işaret ve notlar korunur. Ürünsüz başlayan ziyarette boş durumda da bu düğme görünür.
7. **Sunumda / panelde eklenen ürün raporda planlı sayılır.** Ürün ziyaretin `ContentItems` listesine girdiği için raporda `Unplanned = false` olur ve yolculuk ilerletebilir (temsilcinin "Ürün uygula" seçimiyle aynı davranış). Rapordaki "+ Plan dışı ürün sunuldu" ise bugünkü gibi `Unplanned = true` bölümüdür.
8. **Kurum, doktorun kurum bağlantısından gelir.**
    - Doktor seçilince Web, doktorun kurumlarını okur (`GET api/crm/contacts/{contactId}/accounts`, yeni Web vekili).
    - Tek bağlantı varsa otomatik seçilir. Birden çok varsa "Kurum" seçimi zorunludur. Ziyaret hedefi `account-contact-link` olarak gönderilir; CRM kurumu bugünkü kuralla türetir (`AccountId` istemciden alınmaz).
    - Doktorun hiç kurum bağlantısı yoksa ziyaret bugünkü gibi `contact` hedefiyle açılır. Detay panelinde "—" yerine "Kurum bilgisi yok" yazar.
    - Eczane hedefi değişmez (kurumun kendisi).
9. **Sunum boş durumu.** Hiç slayt / ürün kartı yoksa kumandada "Geri", "İleri", "Ürün atla", boş önizleme kutusu, boş ürün süresi şeridi ve "İşaretler" sekmesi çizilmez. Boş durum metni, "+ Ürün ekle" (plan dışıysa), "Notlar", "Not al" ve "Ziyareti bitir" kalır.
10. **Rapor seçimi aranabilir.** Bugünkü seçim yalnız ilk 100 ürünü listeliyor (`pageSize=100`); yerel veride ürün sayısı 100'ün üzerinde. Seçim arama kutusu + sonuç listesi olur. Hiç ürün adımı yoksa Genel adımının altında çıkar.

**Kapsam dışı:**
- Plan dışı olmayan (taslak haftadan gelen) ziyaretlerde detay panelinden ya da sunumda ürün değiştirmek.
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
| Düzenleme komutu | `PV/Handlers/CommandHandlers/UpdatePlannedVisitHandler.cs`: plan alanları; ürün yok. Bu pakette değişmez (§0.5). |
| Kurumun türetilmesi | `Domain/Entities/PlannedVisit.cs:30-43`: `AccountId` türetilir, istemciden alınmaz; `account-contact-link` hedefinde bağlantının kurumu. Plan motoru ziyaretleri bu hedefle açıyor (`VisitPlanningEngine.cs:1417`). Plan dışı doktor ziyareti `contact` hedefiyle açıldığı için kurum boş. |
| Doktorun kurumları | `AccountContactController.cs:65-68` `GET api/crm/contacts/{contactId}/accounts` (`crm.account-contact.read`). Web vekili yok. |
| Ürün → ziyaret içeriği | `VisitContentSequenceResolver.cs:53ff` `ResolveAsync` (`RepProducts` = `rep-pick`); motor sonucu `VisitPlanningEngine.cs:1470` ile `ContentItems`'a yazıyor. |
| Yürütme kaydı ürünleri ziyaretten doğrular | `VisitExecution/VisitExecutionRules.cs:146-175` `ValidateCapture`: ürünler = ziyaretin **o anki** `ContentItems`'ı. Sunum sırasında eklenen ürünün kaydı bu yüzden kabul edilir. |
| Detay paneli | `VW:443` kurum `v.accountDisplayName \|\| '—'`; ürün listesi `VW:462-475`. |
| Sunum kumandası | `VPJ:250-270`: önizleme, `vp-nav` (Geri / İleri / Ürün atla) ve şerit her durumda çiziliyor; boş metin `VPJ:208`, `:307`. |
| Rapor "+ Plan dışı ürün" | `VR:354`: yalnız **son ürün bölümünün** altında (`i === productSections.length - 1`); bölüm yoksa hiç çizilmez. `VR:358-364` `addProductHtml`, `VR:910-918` `addProduct`. Ürün listesi `VR:95` `GET /products?pageSize=100&pageNumber=1`. |
| Sunucu plan dışı bölümü kabul ediyor | `VisitReport/V2/VisitReportV2Rules.cs:157-170` `ApplyServerFields`: planda olmayan ürün `Unplanned = true`. Plan dışı ürün yolculuk ilerletmez (`VisitReportV2Handlers.cs:486`). |

## NE

### 1. CRM · plan dışı ziyaret ürünlerle açılır
- `CreatePlannedVisitRequest` / `CreatePlannedVisitCommand`'a **ek** alan: `Products: [{ productId, role? }]` (isteğe bağlı). `role` ∈ `promo` / `reminder`.
- Yalnız `Unplanned == true` iken kabul edilir; aksi halde `400 planned_visit_products_unplanned_only`.
- En çok 5 ürün; yinelenen ürün → 400 `planned_visit_products_duplicate`; 6 ve üstü → `400 planned_visit_products_too_many`; `Guid.Empty` ya da bilinmeyen rol → 400.
- Rol verilmezse ilk ürün `promo`, diğerleri `reminder`.
- Ürünler `VisitContentSequenceResolver` ile `rep-pick` olarak çözülür; sonuç `ContentItems`'a motorla aynı dönüştürmeyle yazılır. Çözücü ürünü düşürmez; içeriksiz ürün `WithoutContent`.

### 2. CRM · plan dışı ziyaretin ürünlerini değiştiren dar komut
- `PUT api/crm/planned-visits/{plannedVisitId}/products`, gövde `{ products: [{ productId, role }], expectedVersion }`, izin `crm.planned-visit.manage` (oluşturmayla aynı).
- Kurallar (§0.4):
    - Ziyaret `Source = unplanned` değilse `409 planned_visit_products_not_unplanned`.
    - Başlamamışsa liste tamamen değiştirilir (ekle, çıkar, rol, sıra).
    - Devam ediyorsa yeni liste mevcut listeyi aynı sırada ve aynı rollerle **önek** olarak içermeli; yalnız sona ekleme kabul edilir. Aksi halde `409 planned_visit_products_locked_in_progress`.
    - Bitmiş, raporlanmış, iptal, yapılamadı ya da arşivlenmiş ziyarette `409 planned_visit_products_closed`.
    - Sınır, yineleme ve rol kuralları §NE 1 ile aynı. `expectedVersion` uyuşmazsa bugünkü sürüm çakışması kodu.
    - Kiracı ve kaynak (temsilci) sınırı oluşturmadaki gibi; başka kiracının ziyareti 404.
- Mevcut öğeler olduğu gibi korunur (dondurulmuş içerik yeniden çözülmez); yalnız yeni ürünler çözücüden geçer.
- Denetim kaydı ortak iletici ile (AUD-001). Mimari testteki komut sayısı +1; raporda yazılır.

### 3. Web · plan dışı ziyaret penceresi
- Doktor seçilince:
    - Kurumlar okunur (yeni vekil `GET /CRM/VisitWorkspace/api/contacts/{id}/accounts`, CRM ucunun anahtarlarının hepsini ister). Tek bağlantı → otomatik; birden çok → zorunlu "Kurum" seçimi; hiç yok → `contact` hedefi.
    - "Ürünler (isteğe bağlı)" arama alanı çıkar: `/CRM/VisitPlanning/api/products` + `product-content` rozeti (engellemez). Seçilenler sırayla çip olur; her çipte "Tanıtım / Hatırlatma" seçimi (varsayılan §0.3); çip kaldırılabilir; en çok 5.
- `unplannedBody` hedefi `account-contact-link` (bağlantı varsa) ve `products` alanını gönderir. Eczane akışı değişmez.
- Okuma başarısız olursa pencere bugünkü gibi çalışır (kurumsuz, ürünsüz); kullanıcı engellenmez.

### 4. Web · detay paneli
- Kurum yoksa "—" yerine "Kurum bilgisi yok".
- Plan dışı ziyarette "Ne sunacağım" başlığının yanında "Ürünleri düzenle" (§0.4 tablosuna göre). Açılan düzenleyici pencereyle aynı bileşen (arama + çipler + rol); kaydet → §NE 2 komutu (yeni Web vekili `PUT /CRM/VisitWorkspace/api/planned-visits/{id}/products`). Devam eden ziyarette mevcut çipler kilitli, yalnız ekleme açık.

### 5. Web · sunum
- **Boş durum** (§0.9): slayt yoksa kumandada önizleme, `vp-nav`, ürün şeridi ve "İşaretler" sekmesi çizilmez.
- **"+ Ürün ekle"** (§0.6): yalnız plan dışı ziyarette, devam ederken. Aynı arama bileşeni; kaydet → §NE 2 komutu (ekleme). Ardından sunum yeniden okunur; yeni ürün(ler) sona eklenir, mevcut süre / işaret / not durumu korunur; temsilci yeni ürüne geçirilir.
- `captureBody` ürünsüz ziyarette `productTimings`, `marks`, `slideTimings` göndermez (test ile sabitlenir).

### 6. Web · rapor "+ Plan dışı ürün"
- `productSections` boşsa seçim Genel adımının sonunda çizilir. Ürün eklenince bugünkü `addProduct` akışı (yeni adım, "plan dışı ürün" etiketi).
- Seçim aranabilir olur (§0.10): arama kutusu + sonuç listesi; rapor vekili arama parametresini MDM seçicisine geçirir.

## KORU / YAPMA
- Yalnız **bir** yeni yazma komutu (§NE 2); başka yeni komut YOK. Denetim kaydı zorunlu.
- Taslak hafta, "Ürün uygula", planlama motoru ve düzenleme komutu değişmez.
- `AccountId` istemciden alınmaz; kurum yalnız hedeften türetilir.
- Devam eden ziyarette mevcut ürün çıkarılamaz, rolü ve sırası değişmez (§0.4).
- Sunum ve takvim yanıtlarında alan adı ve sırası değişmez; mobil sözleşmesi kırılmaz.
- Yeni metinler **7 dil** (en, tr, fr, es, zh, ar, ru), görünüm resx'lerine: `VisitWorkspaceIndex.*`, `VisitPresentationIndex.*`, rapor görünümü. `SharedResource`'a dokunma. TR diakritikli.
- Seed, grant ve göç YOK. Temsilcide `crm.account-contact.read` yoksa grant yazılmaz: DUR ve raporla.
- `.antigravity/**`, `ocelot.json`, `_Layout.cshtml` değişmez.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
CRM Application, Web, mimari testler: tabanı ölç, farkı yaz. Build 0 hata.

**Yeni testler (üretim koduyla; kendi kopyasıyla değil):**
1. CRM oluşturma: `unplanned` + 2 ürün (biri içerikli, biri içeriksiz; ikincisi açıkça `promo`) → `ContentItems` 2 öğe, sıra korunur, roller verildiği gibi; içeriksiz öğe `no_approved_content` uyarısıyla. Rol verilmezse ilk `promo`, diğerleri `reminder`.
2. CRM oluşturma: `unplanned` olmadan ürün → 400 `planned_visit_products_unplanned_only`; 6 ürün → 400 `…too_many`; yinelenen → 400 `…duplicate`; ürünsüz plan dışı → bugünkü gibi 201, `ContentItems` boş.
3. CRM oluşturma: `account-contact-link` hedefli plan dışı → `AccountId` bağlantının kurumu; başka kiracının bağlantısı → 404.
4. CRM ürün komutu: başlamamış ziyarette çıkar + rol değiştir → kabul; devam eden ziyarette sona ekleme → kabul, mevcut öğeler aynen; devam eden ziyarette çıkarma / rol değişimi → 409 `…locked_in_progress`; bitmiş ziyaret → 409 `…closed`; plan dışı olmayan ziyaret → 409 `…not_unplanned`; başka kiracı → 404; izinsiz → 403; denetim kaydı yazılır.
5. CRM yürütme: devam eden plan dışı ziyarete eklenen ürün için `productTimings` ve `marks` içeren kayıt → kabul (`ValidateCapture`).
6. Web `unplannedBody`: bağlantı varsa `targetType = account-contact-link`; ürün sırası, rolleri ve sınırı; eczane gövdesi değişmedi.
7. Web sunum: slaytsız durumda kumanda `vp-nav` ve önizleme içermez; plan dışı + devam ediyorsa "+ Ürün ekle" var, planlı ziyarette yok; `captureBody` boş.
8. Web rapor: `productSections` boş → Genel adımı "+ Plan dışı ürün" denetimini içerir; bir bölüm varken denetim yalnız son bölümün altında (değişmedi).
9. Web vekilleri: yeni okuma ve yazma vekilleri CRM ucunun anahtarlarının hepsini ister (204 tuzağı).

Web testleri Node / xUnit olur; bu makinede vitest koşmuyor.

**Sabotaj (her biri ilgili testi kırmalı):**
- Oluşturmadaki `unplanned` denetimi kaldırılırsa test 2 kırmızı.
- Ürün komutundaki "devam ederken yalnız ekleme" kuralı kaldırılırsa test 4 kırmızı.
- Rapor denetimi yeniden yalnız son bölüme bağlanırsa test 8 kırmızı.
- Sunumda `vp-nav` koşulsuz çizilirse test 7 kırmızı.

### E4 (canlı, yerel filo; CT, kullanıcıyla)
1. Plan dışı ziyaret penceresi: doktor seç → kurum otomatik ya da seçimli → TUTUKON NEO + TUTUKON seç (NEO'da "Sunum içeriği yok" rozeti); TUTUKON'u "Tanıtım", NEO'yu "Hatırlatma" yap → Ekle.
2. Detay paneli: kurum adı dolu; iki ürün doğru rollerle. "Ürünleri düzenle" ile bir ürün çıkar, bir ürün ekle → kaydedilir.
3. Başlat → sunum: ürünler sırasıyla (içeriksiz olan ürün kartı). Sunum sırasında "+ Ürün ekle" ile üçüncü ürünü ekle → sona gelir; önceki süreler korunur; işaretle → bitir; özette üç ürün.
4. Devam eden ziyarette detay panelinde mevcut ürünler kilitli, yalnız ekleme açık.
5. Ürünsüz plan dışı ziyaret: sunumda boş durum metni, "+ Ürün ekle" ve "Ziyareti bitir"; "İleri" / "Ürün atla" yok.
6. Ürünsüz ziyaretin raporu: Genel adımında "+ Plan dışı ürün sunuldu"; aranabilir; ürün eklenince yeni adım açılır. Rapor gönderilmez.
7. Kurum bağlantısı olmayan doktor: ziyaret açılır, panelde "Kurum bilgisi yok".
8. Taslak haftadan gelen (planlı) ziyarette "Ürünleri düzenle" ve sunumda "+ Ürün ekle" görünmez.
9. Arapça (RTL) ve telefon genişliğinde pencere, düzenleyici ve rapor denetimi taşmaz.

## Mobil notu (CT, paket kabulünden sonra)
- `POST api/crm/planned-visits` plan dışı gövdesinde isteğe bağlı `products: [{ productId, role? }]` (en çok 5; `role` = `promo` / `reminder`). Doktor hedefinde kurum bağlantısı varsa `targetType: "account-contact-link"` önerilir; yoksa `contact`.
- Yeni uç `PUT api/crm/planned-visits/{id}/products` (yalnız plan dışı ziyaret): başlamamışken tam değiştirme, devam ederken yalnız sona ekleme; ardından sunum yeniden okunur.
- Yeni hata kodları: `planned_visit_products_unplanned_only`, `…too_many`, `…duplicate`, `…not_unplanned`, `…locked_in_progress`, `…closed`.

## Açık konular
- **Planlı ziyaretlerde ürün değiştirmek:** taslak haftadan gelen ziyarette detay panelinden ya da sunumda ürün eklemek bu paketin dışında; istenirse ayrı karar.

## İstem (W4-FIX-e · tek istem)

```text
Görev: WP-VW-W4-FIX-e — plan dışı ziyarette ürün: açılışta (rol seçimli), detay panelinde, sunum sırasında
ve raporda; sunum boş durumu; kurum satırı.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-e-unplanned-visit-products.md
(ONAYLI olmalı; değilse başlama). Paketi baştan sona oku; §0 kararları (özellikle §0.4 tablosu), §NE 1–6,
§KORU / YAPMA ve §Acceptance bağlayıcıdır. Bağlam tablosundaki dosya:satır kökleri `374a5bc7d`'ye göredir;
#544 birleştikten sonra kayabilir, içerikle doğrula.

Ön koşul: PR #544 (WP-VW-W3-FIX-2) main'de olmalı. Değilse DUR.
Çalışma yeri: `git worktree add C:\tmp\vw-w4-fix-e-code -b wp/vw-w4-fix-e origin/main`.
Commit bu dala; push YOK, PR YOK.

Sıra:
1. Taban ölç: CRM Application, Web, mimari testler (geçen / kalan / atlanan; denetimli ve denetimsiz komut sayısı).
2. CRM: §NE 1 ve §NE 2 (tek yeni komut + denetim kaydı). Önce testler (Acceptance 1–5), sonra kod.
3. Web: §NE 3 (pencere + kurum okuma vekili), §NE 4 (detay paneli + ürün yazma vekili), §NE 5 (sunum boş
   durumu + "+ Ürün ekle"), §NE 6 (rapor). Acceptance 6–9 testleri.
4. Yeni metinler 7 dilde, görünüm resx'lerine.
5. Sabotaj: Acceptance'taki dört sabotajı uygula, kırmızıyı gör, geri al.
6. Son ölçüm: taban farkı, build 0 hata.

DUR ve raporla:
- Paketteki bir kök içerikle tutmuyorsa.
- Temsilci rolünde `crm.account-contact.read` yoksa (grant yazma).
- Rapor vekili ya da MDM seçicisi arama parametresini desteklemiyorsa.
- §NE 2 dışında yeni bir yazma komutu, `ocelot.json` değişikliği ya da mevcut alan adının / sırasının
  değişmesi gerekiyorsa.
- Sunumun yeniden okunması mevcut süre / işaret durumunu koruyamıyorsa.

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); sabotaj sonuçları;
paketten sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```
