# WORK PACKAGE — WP-VW-W4-FIX-j · Planlı ziyaret düzenlenince içerik yolculuğu silinmesin — 2026-12-26

> **Durum: `approved` — sahip onayı 2026-12-27 (Beste: «evet»), K-j3 sınırıyla birlikte.** K-j1…K-j6 bağlayıcıdır; kod izni yalnız bu paketin kapalı dosya listesi içindir.
> - **Ebeveyn:** MOD-0155-FU01 Planlı Ziyaret; iş paketi hattı WP-VW-W4. Yeni MOD / FU kimliği açılmaz.
> - **Kaynak:** MOD-0155-FU10 paketi §3.5 (4. ve 5. satır) ve §20 — inceleme sırasında bulundu, FU10'dan bağımsız mevcut hata.
> - **Verilmiş karar:** temsilci rolüne yolculuk okuma yetkisi verilmez (Beste, 2026-12-26).
> - **Sıra:** onaydan sonra hemen başlayabilir. `crm.territory.read` temsilci rolünden kalkmadan **önce** canlıda olmalıdır.

## Sorun

**Ekrandaki örnek.** Temsilci Planlı Ziyaretler'de bir ziyareti açar, yalnız saatini değiştirip kaydeder. Yolculuk listesini
okuma yetkisi olmadığı için "Journey" ve "Stage" alanları boş görünür. Kayıt başarılı döner, ama ziyaretin yolculuğu ve aşaması
silinmiştir; hiçbir uyarı çıkmaz. Yolculuğu artık yayımda olmayan ziyarette aynı şey yöneticinin de başına gelir.

## Bugün (ölçüm: `origin/main` @ `5f2784028`, kod okuması; ekranda denenmedi)

Kısaltmalar: `form.js` = `frontend/Diten.Web/wwwroot/assets/js/CRM/PlannedVisits/form.js`; CRM dosyaları
`services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/` altındadır.

| # | Konu | Kök |
|---|---|---|
| 1 | Liste okunamazsa ya da yolculuk yayımda değilse saklı değer seçenekler arasında kalmaz; yolculuk, aşama ve kaynak boş gider | `form.js:110-121`, `form.js:127-131`; liste 403'te boş diziye döner (`form.js:50-56`) |
| 2 | Aşama listesi okunamazsa ya da saklı aşama listede yoksa yalnız aşama düşer | `form.js:132-136` |
| 3 | Açılışta `loadStages` gizli kaynağı `manual` yapar; saklı değer ondan sonra okunur. `strategy` ziyaret içeriğe dokunulmadan `manual` / `IsOverridden = true` olur | `form.js:138`, `form.js:148-152`; `Provenance/PlannedVisitJourneyProbe.cs:71-76` |
| 4 | Sunucu boş yolculukta içerik bağını boş yazar | `Provenance/PlannedVisitJourneyProbe.cs:44-55`; `Handlers/CommandHandlers/UpdatePlannedVisitHandler.cs:185` |
| 5 | Sunucu her kayıtta yolculuğu yeniden çözer: değişmemiş yolculuk yayımdan kalktıysa ya da süresi dolduysa bütün düzenleme 400 `JourneyNotPublished` alır | `Handlers/CommandHandlers/UpdatePlannedVisitHandler.cs:138-144`; `Provenance/PlannedVisitJourneyProbe.cs:58-69` |
| 6 | `contentSource` göndermeyen istemcide (mobil dahil) kaynak, yolculuk aynı kalsa da `manual` olur | `Provenance/PlannedVisitJourneyProbe.cs:116-119` |
| 7 | Listeler gelmeden Kaydet'e basılırsa seçimler henüz boştur, aynı silme olur | `frontend/Diten.Web/Views/CRM/PlannedVisits/_Form.cshtml:120-128` |
| — | Emsal: hedef alanı saklı değeri ek seçenekle korur | `form.js:94-97` |

**Etki.** Silinen bağ takvim yanıtında, ürün listesi olmayan ziyarette eski Ziyaret Yürütme ekranında da planlanan yolculuğu boşaltır
(`services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/Handlers/QueryHandlers/GetVisitCalendarHandler.cs:205-207`,
`frontend/Diten.Web/wwwroot/assets/js/CRM/VisitExecution/visit-execution.js:230-232`). Donmuş ürün listesi (`contentItems`)
düzenlemede yazılmaz, bugün de silinmez.

## 0. Kararlar (sahip onayı 2026-12-27)

- **K-j1 (sunucu):** Hedef, yolculuk ve aşama saklı değerle aynıysa içerik bağı **aynen** korunur, yeniden çözülmez.
  Neden: yalnız formu düzeltmek 5. ve 6. satırı çözmez; kullanıcı saatini bile değiştiremez.
- **K-j2 (sunucu):** Üçünden biri değiştiyse bugünkü yol aynen çalışır. Boş yolculuk gönderen istemci bağı bugünkü gibi kaldırır.
- **K-j3 (sunucu):** Hedef değişip yolculuk aynı kaldıysa bugünkü denetim sürer: yayımda olmayan yolculuk yeni hekime taşınmaz, 400 döner.
- **K-j4 (form):** Liste okunamazsa (403, hata) alan saklı adı **salt okunur** gösterir ve değeri gönderir; seçim sunmaz. Liste
  okunduysa seçim ve boşaltma bugünkü gibidir; saklı değer listede yoksa ek seçenek olarak seçili gelir.
- **K-j5 (form):** Kaynak alanı yalnız kullanıcı hedefi, yolculuğu ya da aşamayı değiştirince değişir (`manual`; yolculuk boşsa boş).
- **K-j6 (form):** Rozet yalnız `manual` için çizilir. `strategy` değeri bu formda bugün 3. satırdaki hata yüzünden hiç
  görünmüyordu; hata düzelince temsilciye yeni bir yerde görünmesin.

**Sunucu kuralının alanlara etkisi (K-j1, bağ aynıyken):**

| Alan | Bugün | Sonra |
|---|---|---|
| `ContentSource`, `IsOverridden` | istemcinin gönderdiği; boşsa `manual` | saklı değer |
| `StrategyTemplateId` (bağın içinde) | hekimden yeniden türetilen | saklı değer: yolculuğu getiren kaydın kopyası. `Selection` bugünkü gibi yeniden türetilir |
| `JourneyDisplayName`, `StageDisplayName`, `StageCode`, `StageIndex`, `ResolvedAt` | her kayıtta tazelenir | saklı değer; yolculuğun adı sonradan değişirse ziyaret planlandığı adı gösterir |
| `contentItems` | değişmez | değişmez |

**İstemciler.** `PUT api/crm/planned-visits/{id}` tam güncellemedir: alanın hiç gelmemesi ile boş gelmesi ayırt edilemez, ikisi de
yolculuğu kaldırır. Bu değişmez. Mobil yolculuk ve aşamayı aldığı gibi geri gönderirse bağ korunur, `contentSource` göndermesi
gerekmez. Web'de bu ucu çağıran tek ekran bu formdur; ek ürün ucu içerik bağına dokunmaz.

**Kapsam dışı:** silinmiş yolculukların geri getirilmesi (göç yok); temsilciye yolculuk yetkisi; ekranlardaki öteki `play` /
`strategy` değerleri (K-FU10-16 işi); hedef değişince `contentItems`'ın yenilenmesi; yeni ziyaret ucu; mobil kod.

## NE — değişecek dosyalar (kapalı liste: 3 üretim, 3 test)

1. `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Provenance/PlannedVisitJourneyProbe.cs`:
   `ResolveAsync` isteğe bağlı saklı bağı alır. Sıra: önce bugünkü `ContentSource` sözlük denetimi, sonra saklı bağın yolculuğu ve
   aşaması istekle aynıysa onu döndürür, sonra bugünkü yol. Boş kimlik ile `null` aynı sayılır.
2. `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/Handlers/CommandHandlers/UpdatePlannedVisitHandler.cs`:
   saklı bağı yalnız hedef türü ve kimliği değişmediyse verir. Oluşturma ve planlama motoru çağrıları değişmez.
3. `form.js`:
   - Saklı yolculuk ve aşama, hiçbir istek beklenmeden, açılışta alana konur (7. satır); ad gelene kadar etiket `L.Loading`.
   - "Okunamadı" ile "boş liste" ayrılır (`getJson` okunamayınca `null` döner).
   - Saklı değer listede yoksa ad, var olan `/CRM/PlannedVisits/api/plans/{id}` okumasından gelir
     (`content.journeyDisplayName`, `content.stageDisplayName`); o da okunamazsa kimlik yazılır (hedef alanı emsali).
   - Saklı aşama yalnız saklı yolculuk seçiliyken eklenir.
   - Salt okunur alan: `disabled` seçim formla **gönderilmez**; aynı adlı gizli alan değeri taşır. Alan yeniden açılırsa gizli alan kalkar.
4. Testler: `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/PlannedVisit/PlannedVisitRuntimeTests.cs` (yalnız ekleme;
   kurulum ve `UpdateOf` orada), yeni `frontend/Diten.Web.Tests/Controllers/VwW4FixJPlannedVisitFormWebTests.cs`, yeni
   `frontend/Diten.Web.Tests/Js/planned-visit-form-smoke.js`.

Yeni metin yok; var olan `Loading` ve `SelectPlaceholder` yeter. Metin gerekirse 7 dilde eklenir ve raporda yazılır.

## KORU / YAPMA

- Yeni uç, yetki, göç ve sözleşme alanı yok. Yayım denetimi yeni seçilen yolculukta gevşemez.
- Kiracı, sahiplik (404), arşiv / iptal ve sürüm (409) kuralları değişmez.
- Temsilciye kampanya, segment, `play` ya da `strategy` hiçbir yeni yerde yazılmaz (etiket, öznitelik, ipucu, konsol dahil).
- `ocelot.json`, `_Layout.cshtml`, `.antigravity/**`, `*.resx`, yolculuk (MOD-0162) kodu ve öteki servisler değişmez.

## Acceptance

CRM testleri `PlannedVisitRuntimeTests`, Web testleri `VwW4FixJPlannedVisitFormWebTests` içindedir; hepsi üretim kodunu çalıştırır.

| # | Ölçüt | Test | Sabotaj |
|---|---|---|---|
| AC-1 | Hedef, yolculuk ve aşama aynıyken bağın on alanı da aynen kalır; istekteki kaynak boş, `manual` ya da `strategy` olsa da. `contentItems` aynı. | `Update_with_unchanged_journey_keeps_the_stored_content_ref` | Saklı bağ yerine yeniden çözülürse kırmızı. |
| AC-2 | Aynı yolculuk yayımda değilken ziyaretin saati değişir: 200, bağ duruyor. | `Update_with_unchanged_unpublished_journey_succeeds` | Koruma yayım denetiminden sonraya alınırsa kırmızı. |
| AC-3 | Yolculuk ve aşama boş gelirse bağ kalkar, `contentItems` kalır. | `Update_without_a_journey_still_removes_the_content_ref` | Boş istek "değişmedi" sayılırsa kırmızı. |
| AC-4 | Başka yolculuk yayımda değilse 400; aynı yolculukta başka aşama yeniden çözülür; aşama boşsa yalnız aşama kalkar. | `Update_with_a_changed_journey_or_stage_is_resolved_again` | Karşılaştırmadan aşama ya da yolculuk çıkarılırsa kırmızı. |
| AC-5 | Hedef değişti, yolculuk aynı ve yayımda değil → 400 `JourneyNotPublished`. | `Update_with_a_changed_target_is_resolved_again` | Hedef koşulu silinirse kırmızı. |
| AC-6 | Bilinmeyen kaynak, bağ aynı olsa da 400. | `Update_with_an_unknown_content_source_is_still_400` | Koruma sözlük denetiminin önüne alınırsa kırmızı. |
| AC-7 | Yolculuk listesi 403: saklı ad görünür, alan kapalı, formun gönderdiği yolculuk, aşama ve kaynak saklı değerdir. | `Unreadable_journey_list_shows_and_posts_the_stored_values` | Gizli alan ya da ek seçenek silinirse kırmızı. |
| AC-8 | Liste okundu, saklı yolculuk içinde yok: seçili kalır; başka yolculuk seçilebilir ve alan boşaltılabilir; her alan bir kez gider. | `Unpublished_journey_stays_selected_and_can_be_changed_or_cleared` | Ek seçenek silinirse ya da alan hep kapatılırsa kırmızı. |
| AC-9 | Yalnız aşama listesi okunamazsa saklı aşama gider; başka yolculuk seçilince saklı aşama taşınmaz. | `Unreadable_stage_list_keeps_the_stored_stage_of_the_stored_journey_only` | Aşama koruması ya da "saklı yolculuk" koşulu silinirse kırmızı. |
| AC-10 | `strategy` ziyaret dokunulmadan gönderilince kaynak `strategy`; hedef, yolculuk ya da aşama değişince `manual`. | `Stored_content_source_changes_only_on_a_user_change` | Açılışta kaynak yazılırsa kırmızı. |
| AC-11 | `strategy` için rozet çizilmez; `manual` için çizilir. | `The_form_never_draws_the_strategy_badge` | Rozet koşulu kaldırılırsa kırmızı. |
| AC-12 | Listeler yanıt vermeden gönderilen form saklı yolculuğu ve aşamayı taşır. | `Submitting_before_the_lists_arrive_posts_the_stored_values` | Açılıştaki yerleştirme silinirse kırmızı. |

Web testi `form.js`'i Node'da sahte sayfayla koşar (emsal `potential-thresholds-smoke.js`). Sahte seçim alanı tarayıcı gibi
davranmalıdır: listede olmayan değer verilince boşalır, `disabled` alan gönderilmez. Mevcut hiçbir test değişmez; taban ölçülür, yalnız fark raporlanır.

## Birleşme sırası

| İş | Ortak dosya | Sıra |
|---|---|---|
| MOD-0155-FU09 | işleyiciye **dokunmaz** (kendi §18'inde bilinen sınır yazar); yalnız `PlannedVisitRuntimeTests.cs` (başka satırlar) | bağımsız; ikinci birleşen main'i alır |
| MOD-0155-FU10 | işleyiciye, `Provenance/**`'a ve bu forma **dokunmaz**; yalnız `PlannedVisitRuntimeTests.cs` (kurucu çağrısı) | bağımsız. FU10, yanıttaki yolculuk ve aşama adlarını korur (AC-4'ü); bu paket onları okur |
| MOD-0155-FU11 (DL-2) | **aynı işleyici**: `UpdatePlannedVisitHandler.cs:120` ve kurucuya saat | FIX-j önce (küçük, bekleyeni yok); FU11 main'i alır |
| WP-VW-W4-FIX-g / h / i | üretim dosyası ortak değil | bağımsız |
| `crm.territory.read`'in temsilci rolünden kalkması | — | **FIX-j canlıya çıktıktan sonra** |

Dağıtımda CRM ve Web aynı sürümde çıkar. Web önce çıkarsa yayımda olmayan yolculukta kayıt 400 alır (sessiz silme yerine görünür hata).

**E4 (CT, kullanıcıyla):**
1. Yönetici: yolculuğu ve aşaması olan ziyarette yalnız saati değiştir, kaydet → ayrıntıda ikisi de aynı.
2. O yolculuğu arşivle (test yolculuğu) → ziyareti aç: yolculuk seçili. Saati değiştir, kaydet → başarılı, bağ duruyor.
3. Yolculuğu boşaltıp kaydet → ayrıntıda yolculuk yok (bilerek kaldırma çalışıyor).
4. `crm.territory.read`'i olmayan temsilci: ziyareti aç → yolculuk ve aşama adı görünür, seçilemez, "Strategy" yazmaz. Saati değiştir, kaydet → yönetici ayrıntıda bağı aynı görür.
5. Aynı temsilci yeni ziyaret açar → yolculuk alanı boş ve kapalı, kayıt başarılı. Arapça ve 390 px.

## Kabul edilen sınır ve açık soru

1. **Kabul edildi (Beste, 2026-12-27):** K-j3 — temsilci, yolculuğu yayımdan kalkmış ziyaretin hekimini değiştirirse kayıt reddedilir;
   alanı kendisi boşaltamadığı için yeni ziyaret açar. Yayımdan kalkmış içerik yeni hekime taşınmaz.
2. **Mobil ekip (bilgi, bu işi bekletmez):** Uygulama ziyareti düzenlerken yolculuk ve aşamayı geri gönderiyor mu? Göndermiyorsa
   mobilden yapılan her düzenleme yolculuğu siler; bu paket onu düzeltmez.

## İstem

```text
Görev: WP-VW-W4-FIX-j — planlı ziyaret düzenlenince içerik yolculuğu silinmesin.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-j-planned-visit-journey-loss.md (yerel dal docs/crm/wp-vw-w4-fix-j; okumak için: git show docs/crm/wp-vw-w4-fix-j:<yol>). Baştan sona oku; K-j1…K-j6, NE, KORU / YAPMA ve Acceptance bağlayıcıdır. Satır numaraları kayabilir, içerikle doğrula.
Ön koşul: paketin durum satırında sahip onayı yazılı olmalı. Yoksa DUR ve yaz.
Çalışma yeri: git worktree add C:\tmp\vw-w4-fix-j-code -b wp/vw-w4-fix-j origin/main. Commit bu dala, yalnız açık dosya yoluyla stage. Push ve PR YOK. Ana klasöre, git ayarlarına ve başka worktree'lere dokunma.
Sıra: taban ölç (CRM ve Web testleri) → testler → kod → her sabotajı uygula, kırmızıyı gör, geri al → son ölçüm.
Kapalı listedeki altı dosyanın dışında değişiklik gerekirse DUR ve yaz.
Rapor: commit SHA, değişen dosyalar, testler (geçen / kalan / atlanan, tabana göre fark), sabotaj tablosu, ölçülemeyenler.
```
