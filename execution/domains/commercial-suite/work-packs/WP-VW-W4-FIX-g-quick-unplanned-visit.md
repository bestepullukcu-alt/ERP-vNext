# WORK PACKAGE — WP-VW-W4-FIX-g · Plan dışı kısa ziyaret: sunum zorunlu değil, kısa rapor — 2026-12-21

> **Durum: ONAYLI — kullanıcı (Beste), 2026-12-25.** K-g1…K-g12 CT önerisiyle kabul edildi (sahip kararı `fix-fg-onay-01`): K-g7 = (a), K-g8 = kısa ziyaret sıklık / kapsama hedefine sayılmaz, son ziyaret tarihine sayılır. Kod istemi (§İstem) W4-FIX-f main'e girince koşulur; W4-FIX-e düzeltmeleri (D-1…D-4) PR #550 ile main'dedir, ayrı bir FIX-e2 beklenmez.
>
> **CT, 2026-12-21.**
> - **Ebeveyn:** MOD-0155-FU02 Visit Report (`ready-for-dev`) · iş paketi hattı [WP-VW-W4](WP-VW-W4-report-v2.md) (rapor v2) + [WP-VW-W3](WP-VW-W3-visit-execution.md) (yürütme / sunum) + [WP-VW-W4-FIX-e](WP-VW-W4-FIX-e-unplanned-visit-products.md) (plan dışı ziyaret ürünleri). Yeni MOD / FU kimliği açılmaz; bu bir iş paketidir. `MOD-0155-FU11` adı FIX-e'de başka iş (rapor süresinin yerel gece yarısı) için anıldığından kullanılmaz.
> - **Kaynak:** 18 Aralık yerel ön sipariş testi (kayıt depoda yok; görev metni) ve 17 Aralık toplantısı: plan dışı, kısa bir uğramada temsilci sunum ve ürün başına ~10 soruluk uzun rapor yapmak zorunda kalıyor. CT kapsam analizi PO-TEST-18 "İş 5" (depo dışı not, 2026-12-21; ölçüm `de4e93f3b`).
> - **Bugün (ölçüm):**
>     1. **Sunum ekranca zorunlu:** Web'de "Başlat" başarılı olunca doğrudan sunum sayfasına gidiyor (`visit-workspace.js:853`); "Ziyareti bitir" yalnız sunum sayfasında (`visit-presentation.js:688-706`). **Sunucu sunum istemiyor:** `ValidateCapture` boş slayt / süre listesini kabul ediyor, `ApplyFinish` yalnız süreyi yazıyor (`VisitExecutionRules.cs:309-321`).
>     2. **Uzun rapor sunucuda zorunlu:** gönderimde eksik varsa 400 `report_incomplete` + `missing[]` (`VisitReportV2Handlers.cs:653-665`). Hekim raporunda ziyaretin **her** ürünü için bölüm ve bölümde dakika, başarı, taahhüt, ilgi, benimseme, pay, (gerekirse) potansiyel, (listelenmişse) rakip, itiraz / yok, talep / yok, numune / yok, sonraki mesaj zorunlu (`VisitReportV2Rules.cs:250-286`).
>     3. **Plan dışı ziyaretin ürünleri de tam bölüm istiyor:** zorunlu ürün listesi `plan.ContentItems`'tan (`VisitReportV2Handlers.cs:305`); FIX-e'nin `rep-extra` ayrımı yalnız yolculuk ilerletmede (`VisitReportV2Rules.cs:165-168`), zorunlulukta değil.
>     4. **"Kısa ziyaret" adı bugün başka anlamda:** süre tutarlılığı bayrağı `short_visit` — süre kiracı eşiğinin (varsayılan 120 sn, 30–1800) altındaysa ziyaret şüpheli işaretlenir (`VisitExecutionRules.cs:309-321`, `VisitEvidencePolicy.cs:134`, `:141-142`, `VisitExecution.cs:49` `ShortVisit`, `:244`). Görünen adı da aynı: yönetici "Kanıt işaretleri" sayfasında "Kısa ziyaret" (`VisitEvidenceFlagsIndex.tr.resx:67`), ayarda "Kısa ziyaret eşiği" (`VisitEvidenceSettingsIndex.tr.resx:78`).
> - **Kapsam:**
>     - CRM: plan dışı ziyaret oluşturmaya isteğe bağlı ziyaret derinliği (`visitDepth`); okuma yanıtlarında ek alan; rapor tamlık denetiminin derinliğe göre ayrılması; ürün bölümüne `presented`; (K-g8'e göre) sayım dışlaması.
>     - Web: plan dışı ziyaret penceresinde "Kısa ziyaret" seçimi; takvim / detay rozeti; sunum sayfası kısa kipi; hekim ve eczane raporunun kısa biçimi; (K-g7'ye göre) bayrağın görünen adı; 7 dil; sayfa yardımı.
>     - Mobil: yalnız sözleşme notu.
>
> **Çalışma yeri:** W4-FIX-e2 (FIX-e E4 düzeltmeleri D-1…D-3: plan dışı pencere ve sunum sayfası) ve W4-FIX-f main'e girdikten sonra `origin/main` tabanından worktree `C:\tmp\vw-w4-fix-g-code`, dal `wp/vw-w4-fix-g`. Commit bu dala; push YOK. Gerekçe: aynı dosyalar (`visit-workspace.js` pencere, `visit-presentation.js`, `report-pharmacy-core.js`, `pharmacy-report.js`).

## 0. Kararlar

**Kullanıcı / sahip (2026-12-21):**
- "Plan dışı ziyaret kısmı kısa ziyaret olabilir ya da temsilci seçsin."
- (PO-TEST-18 İş 5 bağlamı) Plan dışı kısa ziyarette sunum ve uzun rapor zorunlu olmasın.

**CT yorumu ve önerilen uygulanış (kullanıcı değiştirebilir — karar soruları §Açık konular'da):**

1. **Kavram.** "Kısa ziyaret", temsilcinin plan dışı ziyaret **açarken seçtiği** ziyaret derinliğidir; süreye bağlı değildir. Planlı (onaylı haftadan gelen) ziyaretler bugünkü tam akışta kalır (K-g2).
2. **Kod adı ayrı.** Yeni alan `PlannedVisit.VisitDepth`, wire `visitDepth`, değerler `full` | `light`; sabitler `PlannedVisitDepths.Full` / `.Light`. `null` = `full` (göç yok; okumalar her zaman `full` ya da `light` döndürür).
    - Kullanılmayan adlar ve nedenleri: `short` / `ShortVisit` / `short_visit` (süre bayrağı ve `VisitExecution.ShortVisit` özelliği), `quick` (hedef listesi hızlı filtresi `TargetStatusQuickFilters`, "hızlı görünüm"), `brief` (`VisitBriefDto`, ziyaret öncesi brif). Ad K-g9'da onaylanır.
    - Görünen ad: **"Kısa ziyaret"** (kullanıcının dili). Bugünkü süre bayrağının görünen adıyla çakışır → K-g7.
3. **Nerede seçilir.** Plan dışı ziyaret penceresinde (doktor ve eczane) "Kısa ziyaret" seçeneği; altında tek satır açıklama ("Sunum zorunlu değil; kısa rapor doldurulur."). Varsayılan: **açık** (K-g1). Ziyaret açıldıktan sonra derinlik değiştirilemez (K-g3); bu yüzden yeni yazma komutu yoktur.
4. **Sunum.** Kısa ziyarette "Başlat" bugünkü kanıt kurallarıyla (konum, foto, QR) çalışır, ardından sunum sayfası **kısa kipte** açılır: slayt, `vp-nav`, ürün şeridi ve "İşaretler" çizilmez (FIX-e §0.11 boş durum düzeni); "Notlar", "Ziyareti bitir" ve (K-g4) isteğe bağlı "Sunumu aç" kalır. Bitir → bugünkü özet (doktor onayı / numune imza kartı, süre uyarısı) → "Rapor gir". Gerekçe: imza, süre ölçümü ve bitirme tek yerde kalır; yeni ekran açılmaz.
5. **Kısa rapor (sunucu kuralı, Web ve mobil aynı).**
    - **Hekim:** zorunlu: `visitKindCode`, `metContactId`, güvenlik `adverseEvent` (+ evetse not) ve `offLabelRequest` (K-g5), ziyaretin her ürünü için bölüm + bölümde yalnız `presented` (evet / hayır). Ürün bölümünün diğer alanları **isteğe bağlı**; girilirse bugünkü `Shape` sınırlarıyla denetlenir. `totalMonthlyPatients` süresi gelmiş olsa da istenmez. Doktor profili adımı gösterilmez. Not: var olan `generalNote` (ürün başına ayrı not alanı açılmaz — K-g10).
    - **Eczane:** zorunlu: `visitKindCode`, `metRoleCode`, `adverseEvent` (+ not). Stok / satış satırları ön doldurulmaz ve isteğe bağlıdır; temsilci satır eklerse o satırda düzey / eğilim bugünkü gibi zorunludur (FIX-f adedi de isteğe bağlı). Rakip zorunluluğu uygulanmaz.
    - **"+ Plan dışı ürün sunuldu"** kısa raporda da var; eklenen ürün `presented = true` ile gelir.
    - Ön doldurma: sunumda süresi > 0 olan ürün `presented = true`, diğerleri `null` (temsilci seçer).
6. **Yolculuk ilerlemez.** Plan dışı ziyaretin bütün ürünleri ekstra (`rep-extra`) ya da plansızdır; FIX-e kuralıyla zaten ilerletmez. Bu paket kod eklemez, test ile sabitler.
7. **Advers olay sorusu kalır** (farmakovijilans yükümlülüğü). Kaldırılması bu paketin kapsamında değildir; istenirse güvenlik / PV sahibinin görüşü gerekir.
8. **Durum ve süre kuralları değişmez:** rapor yine gönderilir (`report_missing` → 48 saat sonra `expired`, yönetici uyarısı; `VisitWorkStatus.cs:62-77`). Yalnız içeriği kısadır.
9. **Sayım (K-g8).** Bugün tamamlanmış raporu olan **her** ziyaret (plan dışı dahil) iki yerde sayılıyor: planlama motorunun sıklık hesabı (`VisitPlanningEngine.cs:1313-1339`, kullanım `:396`, `:494-496`) ve hedef durumu ("ziyaret edildi", son ziyaret tarihi; `ContactPeriodStatusReader.cs:161-169`). CT önerisi: kısa ziyaret sıklık / kapsama hedefine **sayılmaz**, son ziyaret tarihine sayılır. Sıklık politikası (MOD-0165) değişmez; sayım MOD-0155 motorunda olduğu için başka modüle dokunulmaz.
10. **Süre bayrağı (K-g6).** CT önerisi: `short_visit` bugünkü gibi hesaplanır; kısa ziyaret bayrağı kapatmaz (kanıt kuralı, yönetici incelemesi).

**Kapsam dışı:**
- Planlı (onaylı hafta) ziyareti kısa yapmak (K-g2).
- Açılmış ziyaretin derinliğini değiştirmek (K-g3).
- Rapor v2'nin tam biçimindeki soruların içeriği; tam rapor değişmez.
- Advers olay / off-label sorusunu kaldırmak (§0.7).
- 17 Aralık toplantısında anılan ana sayfa kısayolu ve stok isteği (stok adedi → W4-FIX-f; başlangıç / bitiş saati zaten sunucuda `startedAt` / `finishedAt`).
- Yönetici "Kanıt işaretleri" listesine ziyaret derinliği sütunu (istenirse ayrı iş).

## Bağlam (CT kod okuması, `origin/main` · `de4e93f3b`)

Kısaltmalar:
- **VW** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/visit-workspace.js`
- **WC** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/workspace-core.js`
- **VPJ** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPresentation/visit-presentation.js`
- **RC** = `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitReport/report-core.js`
- **PHC** = `frontend/Diten.Web/wwwroot/assets/js/CRM/PharmacyReport/report-pharmacy-core.js`
- **PV** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/PlannedVisit/`
- **RUL** / **HND** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/V2/VisitReportV2Rules.cs` / `VisitReportV2Handlers.cs`

| Konu | Kök (dosya:satır) |
|---|---|
| Plan dışı oluşturma | `PV/Handlers/CommandHandlers/CreatePlannedVisitHandler.cs`: ürün yalnız `Unplanned` iken (`:102-109`, FIX-e deseni), yalnız bugün (`:142-148`), `Source = unplanned` (`:221`). Yeni `VisitDepth` aynı desenle. |
| Ziyaret alanları | `Domain/Entities/PlannedVisit.cs`: `VisitType` (`:78`, küme `:411-417` field-visit / remote-visit / phone / digital-detailing / event — "kısa" yok), `Source` (`:98`, `PlannedVisitSource.Unplanned` `:460`), `ContentItems` (`:145`), `RepExtra` (`:309`). |
| Web oluşturma gövdesi | `WC:343-365` `unplannedBody` (doktor + eczane, `unplanned: true`, `products`). Pencere `VW:1140ff` (`vw-unp-*`). |
| Başlat → sunum | `VW:842-859` `beginVisit` → `VW:853` `location.assign(C.presentationUrl(…))`; `WC:629` `presentationUrl(base, id, summary)`. |
| Bitir / özet | `VPJ:688-706` `finish` (tek finish çağrısı); özet `VPJ:500-535` (imza kartı, `shortVisit` uyarısı `:510`, "Rapor gir" `:532`). İmza kartı koşulu `presentation-core.js:253-256` (doktor onayı politikası ya da numune). |
| Sunum boş durumu | `VPJ:220`, `:288` boş metin + "+ Ürün ekle"; `:293` `vp-nav` (FIX-e §0.11). |
| Sunucu sunum istemiyor | `VisitExecutionRules.cs:309-321` `ApplyFinish`; başlamış ama bitmemiş ziyaret raporlanamaz 409 `visit_execution_not_finished` (`VisitExecutionReportBinding.cs:29-32`). |
| Süre bayrağı | `VisitExecutionRules.cs:315-320`; `VisitEvidencePolicy.cs:133-134`, `:141-142`; `VisitExecution.cs:49`, `:244`. Görünen ad: `VisitEvidenceFlagsIndex.*.resx` `Flag_short_visit`; `VisitEvidenceSettingsIndex.*.resx` `F_shortVisitSeconds`, `R_shortVisitSeconds`, `PvShort`, `XRulesHint`; `VisitPresentationIndex.*.resx` `DurationConsistency`, `ShortVisitWarning`; `PageHelpResource.*.resx` `Help.CRMVISITEVIDENCEFLAGS.Purpose`. |
| Rapor türü | `RUL:57-60` `KindOf` (yalnız `pharmacy` hedefi eczane raporu). |
| Tamlık denetimi | `RUL:213-286` `Missing`: ortak (`:222-225`), eczane (`:227-244`), hekim (`:246-286`). Bağlam `RUL:21-30` `VisitReportV2CheckContext` (yeni `Light` bayrağı buraya). Bağlamı kuran `HND:301-340` `CheckContextAsync` (`:305` zorunlu ürünler). |
| Biçim denetimi | `RUL:289-327` `Shape` (kısa raporda da aynen uygulanır). |
| Ön doldurma | `RUL:70-94` `Prefill` (hekim: plan ürünleri + sunulanlar; eczane: boş). Yanıt `HND:25-44` `VisitReportV2PrefillDto` (yeni `VisitDepth` ek alanı). |
| Gönderim | `HND:651-665` Shape → Missing → 400; `HND:669-673` doktor içgörü denetimi; `HND:708-710` içgörü kaydı + yolculuk. İçgörü girdisi `HND:447-461` `InsightsOf` (boş kodlar `null` geçer). |
| Yolculuk | `HND:481-490` `AdvanceJourneysAsync`: yalnız `!Unplanned` bölümler; `RUL:165-168` ekstra öğe `Unplanned = true`. |
| Sayım | `VisitPlanningEngine.cs:1313-1339` `CompletedInPeriodAsync` (`r.IsCompleted()`), `:396`, `:494-496`; `VisitPlanning/TargetStatus/ContactPeriodStatusReader.cs:161-169` (`done`, `lastVisit`). |
| Web rapor tamlığı | `RC:233-252` `missing`, `RC:254ff` `missingDoctor`; adımlar `RC:288` `steps(kind, body, names)`; eczane `PHC:38` `STEPS`, `PHC:124-135` `seedRows`, `PHC:148-162` `missing`. |
| Sayfa yardımı | `PageHelpResource.*.resx` `Help.VISITWORKSPACE.*` (var); hekim / eczane rapor sayfasının yardımı yok. |
| Mobil sözleşme | `mobile/2026-12-17-visit-extra-products/MOBILE-NOTE-2026-12-17-unplanned-visit-extra-products.md` (`:142-167` sunum ve rapor adımları); `mobile/2026-10-12-visit-workspace-w3/MOBILE-NOTE-2026-10-12-visit-execution.md` (yürütme). |

## NE

### 1. CRM · ziyaret derinliği
- `PlannedVisit.VisitDepth` (string?, `null` = `full`), `PlannedVisitDepths { Full = "full", Light = "light", All }`.
- `CreatePlannedVisitRequest` / `Command`'a **ek** alan `visitDepth` (isteğe bağlı).
    - Yalnız `Unplanned == true` iken `light` kabul edilir; aksi halde 400 `planned_visit_depth_unplanned_only`.
    - Bilinmeyen değer → 400 `planned_visit_depth_invalid`. `full` ya da yok → bugünkü davranış.
- Oluşturma komutu bugünkü denetim yolundan geçer; **yeni komut yok**, izin anahtarı değişmez (`crm.planned-visit.manage`). Mimari testteki denetimli komut sayısı değişmez.
- Okuma yanıtlarına **ek** alan `visitDepth` (`full` | `light`): planlı ziyaret okuması, çalışma alanı takvimi / detay, sunum okuması (`GET api/crm/visit-presentation/{id}`), rapor ön doldurma (`VisitReportV2PrefillDto`).
- Düzenleme komutu (`UpdatePlannedVisitHandler`) ve ekstra ürün komutu derinliği değiştirmez (§0.3).

### 2. CRM · kısa rapor kuralı
- `VisitReportProductSection`'a **ek** alan `bool? Presented` (wire `presented`).
- `VisitReportV2CheckContext`'e `bool Light` (plandan; istemciden alınmaz). `CheckContextAsync` doldurur.
- `Missing`:
    - ortak satırlar değişmez (`visitKindCode`, `adverseEvent`, `adverseEventNote`);
    - **hekim + Light:** `metContactId`, `offLabelRequest`; zorunlu ürün listesindeki her ürün için bölüm (`section`) ve `presented` ≠ null (`field = "presented"`). Bölümün diğer alanları ve `totalMonthlyPatients` istenmez. Bölümde başka alanlar varsa yalnız `Shape` denetler;
    - **eczane + Light:** `metRoleCode`; girilmiş stok satırında düzey ve satış satırında eğilim (bugünkü satır kuralı); rakip kuralı uygulanmaz;
    - Light değilse **bugünkü kurallar birebir** (regresyon testi).
- `Apply`: tam (full) raporda `presented` `null`'a çekilir (karışık veri olmasın).
- `Prefill` (Light, hekim): sunum süresi > 0 olan ürün bölümü `presented = true`, diğerleri `null`; eczane Light'ta satır üretilmez (bugün de üretilmiyor; Web ön doldurmayı da kapatır).
- Yolculuk: kod değişikliği yok; Light plan dışı ziyaret raporunda hiçbir yolculuk ilerlemez (test).
- İçgörü kaydı: boş kodlar bugünkü gibi `null` geçer; kısa rapor gönderimi içgörü denetiminden reddedilmemeli (test; reddediliyorsa DUR).

### 3. CRM · sayım (K-g8 "sayılmaz" ise)
- `VisitPlanningEngine.CompletedInPeriodAsync` ve `ContactPeriodStatusReader`'daki `done` sayımı `VisitDepth == light` ziyaretleri dışlar. `lastVisit` (son ziyaret tarihi) dışlamaz (K-g8 alt sorusu).
- Kural tek yerde: `PlannedVisitDepths.CountsTowardFrequency(plan)` gibi tek yardımcı; iki okuma onu çağırır.
- Tam (full) plan dışı ziyaret bugünkü gibi sayılır.

### 4. CRM · süre bayrağı
- K-g6 = (a) ise kod değişmez; test, kısa ziyarette bayrağın bugünkü gibi hesaplandığını sabitler. (b) seçilirse paket yeniden yazılır.

### 5. Web · plan dışı ziyaret penceresi ve takvim
- Pencerede (doktor ve eczane) "Kısa ziyaret" seçeneği (onay kutusu / anahtar), varsayılan K-g1, açıklama satırı. `unplannedBody` seçiliyse `visitDepth: 'light'` gönderir; değilse alanı göndermez.
- Takvim kartında ve detay panelinde "Kısa ziyaret" rozeti (`visitDepth === 'light'`).
- Detay panelindeki eylemler değişmez ("Başlat" aynı kanıt kuralları).

### 6. Web · sunum sayfası kısa kipi
- Sunum okumasındaki `visitDepth === 'light'` → kısa kip: slayt alanı, önizleme, `vp-nav`, ürün şeridi, "İşaretler" çizilmez; görünenler: kısa kip metni ("Kısa ziyaret — sunum zorunlu değil."), "Notlar", "Ziyareti bitir", (K-g4) "Sunumu aç".
- "Sunumu aç" (K-g4 = isteğe bağlı) → bugünkü tam sunum çizimi (aynı sayfa, aynı kayıt akışı); kayıtlar bugünkü `captureBody` ile.
- Bitir → bugünkü özet; imza kartı koşulu değişmez.
- Kısa kipte `captureBody` slayt / ürün süresi / işaret göndermez (sunum açılmadıysa).

### 7. Web · kısa rapor
- **Hekim sihirbazı** (`steps`): Light → Genel → Ürünler (tek adım: her ürün satırında "Sunuldu mu?" Evet / Hayır + "ekstra" etiketi; "+ Plan dışı ürün sunuldu") → Güvenlik → Özet. Doktor profili adımı yok. `missing` aynası §NE 2 ile birebir (ortak fikstür tablosu).
- **Eczane sihirbazı** (`STEPS`): Light → Genel → Stok ve raf (satır ön doldurulmaz; "GSKU ekle" ile isteğe bağlı) → Güvenlik → Özet. Sipariş / satış ve Rakip adımları gizlenir.
- Sihirbaz başlığında "Kısa ziyaret" rozeti.
- Sunucunun `missing[]` cevabı bugünkü gibi adımlara dağıtılır (`stepOf`); yeni alan `presented` → Ürünler adımı.

### 8. Web · metinler ve görünen ad
- Yeni metinler 7 dilde görünüm resx'lerine: `VisitWorkspaceIndex.*`, `VisitPresentationIndex.*`, `VisitReportIndex.*`, `PharmacyReportIndex.*` (+ ilgili `*Index.cs` anahtar listeleri). `SharedResource`'a dokunulmaz.
- K-g7 = (a) ise süre bayrağının görünen adı 7 dilde "Kısa süre" olur (tr; diğer dillerde karşılığı): `Flag_short_visit`, `F_shortVisitSeconds` ("Kısa süre eşiği"), `R_shortVisitSeconds`, `PvShort`, `XRulesHint`, `DurationConsistency`, `ShortVisitWarning` ve `Help.CRMVISITEVIDENCEFLAGS.Purpose`. Kod `short_visit` değişmez.
- Sayfa yardımı (UXH-001): `Help.VISITWORKSPACE.*`'a "Kısa ziyaret" adımı (ne zaman seçilir, sunum ve rapor farkı, hedefe sayılıp sayılmadığı) 7 dilde.

## Golden / UI kuralları
- **DataTable / Golden Slim–Compact:** uygulanmaz. Çalışma alanı, sunum ve rapor sihirbazı bespoke (MOD-0155-FU02 künyesi `golden_reference: n/a`, D-CALENDAR-UI = A). Yeni form açılmıyor; var olan pencereye bir seçenek, var olan adımlara kısa biçim.
- **Bileşenler:** onay kutusu / Evet–Hayır seçimi var olan rapor segment düğmeleriyle; rozet var olan "ekstra" etiketi deseniyle; renkler `--bs-primary` ve var olan ton sınıfları. Yeni bileşen yok.
- **7 dil** (kiracı modülü). **RTL** ve **telefon genişliği** (375 px) E4'te ölçülür.
- **Sayfa yardımı:** §NE 8.
- **Mockup:** CT gerekçesi — yeni ekran yok; pencereye tek seçenek, sunum sayfasında FIX-e'de onaylanmış boş durum düzeni, raporda var olan adımların kısaltılmış hâli. Yalnız hekim raporundaki "Ürünler" kısa adımı yeni bir satır düzeni (ürün adı + Evet / Hayır); bu da var olan "+ Plan dışı ürün" ve segment bileşenleriyle çizilir. CT önerisi: mockup gerekmez (K-g11).

## KORU / YAPMA
- Yeni yazma komutu, yeni uç, yeni izin anahtarı YOK. Oluşturma ve rapor gönderimi bugünkü denetim yolundan geçer.
- Planlı ziyaretlerin akışı ve tam rapor kuralları birebir aynı kalır (regresyon testleri §Acceptance).
- Advers olay ve (hekimde) off-label soruları kısa raporda da zorunludur.
- `short_visit` bayrağının kodu, eşiği ve hesaplanışı değişmez (K-g6 (a)); yalnız görünen ad (K-g7 (a)).
- Kanıt kuralları (konum, foto, QR, istisna) ve "başlamış ama bitmemiş ziyaret raporlanamaz" kuralı değişmez.
- `AccountId` istemciden alınmaz; kiracı sınırı bugünkü gibi; başka kiracının ziyareti 404.
- Sunum, takvim, rapor yanıtlarında alan adı ve sırası değişmez; yalnız ek alan. Mobil sözleşmesi kırılmaz.
- Göç YOK: eski ziyaretlerde `VisitDepth` yok → `full`.
- Sıklık politikası (MOD-0165), içerik yolculuğu verisi (MOD-0162) ve Inventory'ye dokunulmaz. Sayım değişikliği yalnız MOD-0155 motorunda ve hedef durumu okumasında (§NE 3).
- `.antigravity/**`, `ocelot.json`, `_Layout.cshtml`, `SharedResource` değişmez. Seed ve grant YOK.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
CRM Application, Web, mimari testler: tabanı ölç, farkı yaz. Build 0 hata. Testler üretim koduyla. Web testleri Node / xUnit; bu makinede vitest koşmuyor.

| AC | Kabul ölçütü | Test | Sabotaj (testi kırmalı) |
|---|---|---|---|
| AC-1 | Plan dışı ziyaret `visitDepth: light` ile açılır ve saklanır; okumalar (planlı ziyaret, takvim / detay, sunum, ön doldurma) `light` döndürür; alan yoksa `full`. | CRM oluşturma + dört okuma testi. | Okuma eşleyicisinde `visitDepth` sabit `full` yapılırsa AC-1 kırmızı. |
| AC-2 | `light` yalnız plan dışında: planlı oluşturmada 400 `planned_visit_depth_unplanned_only`; bilinmeyen değer 400 `planned_visit_depth_invalid`. | CRM oluşturma testi (iki ret). | "Yalnız plan dışı" denetimi kaldırılırsa AC-2 kırmızı. |
| AC-3 | Hekim kısa raporu: yalnız `visitKindCode`, `metContactId`, `adverseEvent` (+ not), `offLabelRequest` ve her ürün için `presented` istenir; süresi gelmiş toplam hasta ve ürün soruları istenmez. | CRM `Missing` + gönderim testi: (a) yalnız bu alanlar dolu → 200; (b) bir üründe `presented` yok → 400 `missing[]` `product/presented`; (c) AE boş → 400. | `Missing`'deki Light dalı kaldırılırsa (a) kırmızı; `presented` zorunluluğu kaldırılırsa (b) kırmızı; AE Light dalında atlanırsa (c) kırmızı. |
| AC-4 | Tam rapor değişmedi: AC-3 (a) gövdesi **full** plan dışı ve planlı ziyarette 400 `report_incomplete` (ürün alanları eksik); full raporda `presented` `null` saklanır. | CRM regresyon testi (iki plan türü) + `Apply` testi. | `Light` bağlamı plandan değil gövdeden / sabit `true` alınırsa AC-4 kırmızı. |
| AC-5 | Kısa raporda girilen fazladan alan biçim denetiminden geçer (ör. `minutes: 999` → 400 `report_v2_invalid`). | CRM gönderim testi. | `Shape` Light'ta atlanırsa AC-5 kırmızı. |
| AC-6 | Eczane kısa raporu: `metRoleCode` + AE yeter; girilen stok satırında düzey zorunlu kalır; rakip istenmez. | CRM `Missing` testi (üç durum). | Eczane Light dalında satır kuralı da atlanırsa "düzeysiz satır" durumu kırmızı. |
| AC-7 | Kısa ziyaretin raporu hiçbir yolculuğu ilerletmez; içgörü denetimi kısa raporu reddetmez. | CRM gönderim testi: ürünlü Light plan dışı ziyaret → ilerleme kaydı değişmez, 200. | `ApplyServerFields`'ta ekstra öğe kuralı (`Unplanned = item is null \|\| Extra`) `item is null`'a döndürülürse AC-7 kırmızı. |
| AC-8 | (K-g8 "sayılmaz" ise) Light ziyaretin tamamlanmış raporu sıklık hesabına ve hedef durumunun `done` sayısına girmez; son ziyaret tarihine girer; full plan dışı ziyaret sayılmaya devam eder. | CRM motor testi (`CompletedInPeriodAsync` üzerinden plan sonucu) + `ContactPeriodStatusReader` testi. | Tek yardımcıdaki dışlama kaldırılırsa AC-8 kırmızı. |
| AC-9 | (K-g6 (a)) Süre bayrağı Light ziyarette bugünkü gibi: eşik altı süre → `short_visit`. | CRM `ApplyFinish` testi Light planla. | `ApplyFinish`'e "Light ise bayrak yok" eklenirse AC-9 kırmızı. |
| AC-10 | Web `unplannedBody`: seçiliyken `visitDepth: 'light'` (doktor ve eczane), seçili değilken alan yok; ürün ve hedef alanları değişmedi. | Web çekirdek testi (`workspace-core`). | `unplannedBody` alanı koşulsuz eklerse "seçili değil" durumu kırmızı. |
| AC-11 | Web sunum kısa kipi: `vp-nav`, önizleme, şerit ve "İşaretler" yok; "Ziyareti bitir" ve "Notlar" var; (K-g4) "Sunumu aç" tam çizime geçer; kısa kipte `captureBody` boş. | Web duman testi (sunum, iki kip). | Kısa kip koşulu kaldırılırsa (`vp-nav` çizilirse) AC-11 kırmızı. |
| AC-12 | Web rapor adımları: Light hekimde Genel → Ürünler → Güvenlik → Özet (Doktor adımı yok); Light eczanede Genel → Stok ve raf → Güvenlik → Özet; `missing` aynası sunucuyla aynı fikstürde aynı sonucu verir; `presented` eksiği Ürünler adımına gider. | Web çekirdek testleri (`report-core`, `report-pharmacy-core`) + ortak fikstür. | Web `missingDoctor`'da Light dalı kaldırılırsa fikstür eşitliği kırmızı. |
| AC-13 | 7 dil: yeni anahtarlar ve (K-g7 (a)) yeniden adlandırılan değerler yedi dosyada; sayfa yardımında kısa ziyaret adımı. | Web resx anahtar testi + yardım anahtarı testi. | Bir dilden anahtar silinirse AC-13 kırmızı. |
| AC-14 | Kiracı ve yetki: başka kiracının ziyaretine Light rapor → 404; izinsiz oluşturma → 403. | Var olan testler Light gövdeyle. | — (regresyon) |

**Sabotaj kanıtı:** her sabotaj uygulanır, ilgili testin kırmızısı görülür, geri alınır; raporda değiştirilen satır ve kırmızı test adıyla yazılır.

### E4 (canlı, yerel filo; CT, kullanıcıyla)
1. Plan dışı ziyaret penceresi (doktor): "Kısa ziyaret" varsayılan durumda (K-g1); bir ürün seç → Ekle. Takvim kartında ve detay panelinde "Kısa ziyaret" rozeti.
2. Başlat (konum / foto kuralları aynı) → sunum sayfası kısa kipte: slayt yok, "Ziyareti bitir" var; (K-g4) "Sunumu aç" tam sunuma geçer.
3. Bitir → özet (doktor onayı politikası açıksa imza kartı) → Rapor gir: Genel → Ürünler (Evet / Hayır) → Güvenlik → Özet. AE boşken gönderilemez; doldurunca gönderilir (yerel; kullanıcı izniyle).
4. Aynı doktorun yolculuk aşaması değişmedi; (K-g8) planlama ekranında doktorun "yapılan" sayısı artmadı, son ziyaret tarihi güncellendi.
5. Plan dışı eczane ziyareti, kısa: rapor Genel → Stok ve raf (boş, isteğe bağlı) → Güvenlik → Özet; gönderilir.
6. "Kısa ziyaret" kapalı plan dışı ziyaret: bugünkü tam akış (sunum + tam rapor).
7. Onaylı haftadaki ziyaret: değişiklik yok.
8. 60 sn'lik kısa ziyaret: yönetici "Kanıt işaretleri"nde bayrak (K-g7 (a) ise "Kısa süre" adıyla).
9. Arapça (RTL) ve telefon genişliğinde pencere, sunum kısa kipi ve kısa rapor taşmaz.

## Mobil notu

Paket kabulünden sonra yazılır: `execution/domains/commercial-suite/work-packs/mobile/<tarih>-light-unplanned-visit/MOBILE-NOTE-<tarih>-light-unplanned-visit.md`. Bağlayıcı olan nottur.

### Mobil notu taslağı
- **Oluşturma:** `POST api/crm/planned-visits` plan dışı gövdesinde isteğe bağlı `visitDepth: "light"` (`"full"` ya da alan yok = bugünkü). Yalnız `unplanned: true` ile. Hatalar: 400 `planned_visit_depth_unplanned_only`, 400 `planned_visit_depth_invalid`.
- **Okuma:** planlı ziyaret, takvim, sunum (`GET api/crm/visit-presentation/{id}`) ve rapor ön doldurma (`GET api/crm/visit-report/v2/prefill`) yanıtlarında ek alan `visitDepth` (`full` | `light`).
- **Akış (`light`):** başlat (`POST …/execution/start`, kanıt kuralları aynı) → sunum ekranı isteğe bağlı → `POST …/execution/{id}/finish` doğrudan çağrılabilir → kısa rapor.
- **Rapor gövdesi farkı (`light`):**
    - hekim: `productSections[]` her ürün için yalnız `productId` + `presented` (bool) yeterli; diğer alanlar isteğe bağlı (gönderilirse biçim sınırları geçerli); `doctor.totalMonthlyPatients` istenmez; `safety.adverseEvent` (+ not) ve `safety.offLabelRequest` zorunlu;
    - eczane: `general.metRoleCode` + AE yeterli; stok / satış satırları isteğe bağlı (girilen satırda düzey / eğilim zorunlu); rakip istenmez.
- **Hata kodları:** eksik alan bugünkü 400 `report_incomplete` + `missing[]`; yeni alan adı `presented` (`section: "product"`). Biçim hatası `report_v2_invalid`.
- **Uyum:** eski istemci `visitDepth` göndermez → bugünkü tam akış. Ancak Web'de açılmış bir kısa ziyareti eski istemci raporlarsa `presented` göndermediği için `report_incomplete` alır; kısa ziyaret yeni istemci sürümüyle raporlanmalı. Mobil, rapor kuralını kendisi hesaplamamalı; sunucunun `missing[]` cevabına göre çizmeli.
- **Sayım (K-g8):** kısa ziyaret sıklık hedefine sayılmaz (onaylanırsa); istemci tarafında iş yok.

## Açık konular — KARARLI (kullanıcı, 2026-12-25)

Aşağıdaki her soruda "CT önerisi" sütunu karardır.

| No | Soru | CT önerisi |
|---|---|---|
| K-g1 | Plan dışı pencerede "Kısa ziyaret" varsayılan **açık** mı **kapalı** mı? | Açık (sahibin "plan dışı ziyaret kısa ziyaret olabilir" ifadesi); temsilci kapatabilir. |
| K-g2 | Planlı (onaylı hafta) ziyarette de seçilebilsin mi? | Hayır, bu pakette yalnız plan dışı. Planlı ziyaret yöneticinin onayladığı haftanın parçası; ihtiyaç doğarsa ayrı iş (yeni dar komut gerekir). |
| K-g3 | Açılmış ziyaretin derinliği sonradan değiştirilebilsin mi? | Hayır (yeni yazma komutu gerektirir). Yanlış seçimde: kısa raporda ürün soruları isteğe bağlı doldurulabilir. |
| K-g4 | Kısa ziyarette sunum tamamen mi atlansın, "Sunumu aç" ile isteğe bağlı mı kalsın? | İsteğe bağlı ("Sunumu aç"); varsayılan kısa kip. |
| K-g5 | Kısa raporda zorunlu kalanlar: ziyaret biçimi, görüşülen kişi, AE (+ not), off-label — onay? | Hepsi kalsın. AE ve off-label güvenlik / uyum soruları; kaldırma istenirse PV / güvenlik sahibinin görüşü gerekir. |
| K-g6 | Süre bayrağı (`short_visit`, 120 sn) kısa ziyarette ne olsun? (a) bugünkü gibi hesaplansın, (b) kısa ziyarette hesaplanmasın, (c) ayrı eşik. | (a) — kanıt kuralı değişmesin; yönetici inceleyebilsin. |
| K-g7 | Görünen ad çakışması: yönetici ekranında süre bayrağı bugün "Kısa ziyaret". (a) yeni kavram "Kısa ziyaret", bayrağın görünen adı "Kısa süre" olur; (b) yeni kavrama başka ad ("Hızlı ziyaret" gibi), bayrak aynı kalır. | (a) — sahibin kullandığı ad korunur; yalnız görünen metin değişir, kod `short_visit` aynı. |
| K-g8 | Kısa ziyaret ziyaret sıklığı / kapsama hedeflerinde ve performans sayımında tam ziyaret sayılır mı? Son ziyaret tarihine sayılır mı? (Bugün tamamlanmış raporu olan her ziyaret, plan dışı dahil, sayılıyor.) | Sıklık / kapsama hedefine **sayılmaz**; son ziyaret tarihine sayılır. İçerik yolculuğunu ilerletmez (zaten). Karar sahibin. |
| K-g9 | Kod adı: `visitDepth` = `full` / `light`. Uygun mu? | Evet (`short`, `quick`, `brief` kodda başka anlamlarda dolu). |
| K-g10 | Ürün başına ayrı not alanı mı, var olan genel not mu? | Genel not (`generalNote`); yeni alan açılmaz. |
| K-g11 | Mockup ısmarlanacak mı? | Gerekmez (§Golden / UI gerekçesi). İstenirse yalnız hekim raporunun kısa "Ürünler" adımı için. |
| K-g12 | 17 Aralık toplantısındaki ek istekler (ana sayfa kısayolu) bu pakete girsin mi? | Hayır; ayrı iş. |
| — | Sıra | W4-FIX-e2 ve W4-FIX-f main'e girdikten sonra. |
| — | Paket onaycısı | Beste (kullanıcı), 2026-12-25; paketi CT yazdı. |

## İstem (W4-FIX-g · tek istem)

```text
Görev: WP-VW-W4-FIX-g — plan dışı kısa ziyaret (visitDepth = light): açılışta seçilir; sunum zorunlu değil
(sunum sayfası kısa kipi); kısa rapor (hekim: ürün başına yalnız "sunuldu mu" + güvenlik; eczane: genel + güvenlik);
AE ve off-label zorunlu kalır; (onaylıysa) sıklık sayımına girmez.
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-g-quick-unplanned-visit.md
(Durum: ONAYLI, 2026-12-25). Paketi baştan sona oku; §0 kararları, §Açık konular ("CT önerisi" sütunu karardır),
§NE 1–8, §Golden / UI, §KORU / YAPMA ve §Acceptance tablosu bağlayıcıdır. Bağlam tablosundaki dosya:satır kökleri
`de4e93f3b`'ye göredir; W4-FIX-e2 ve W4-FIX-f birleşince kayabilir, içerikle doğrula.

Ön koşul: W4-FIX-f main'de olmalı. Değilse DUR. (W4-FIX-e düzeltmeleri PR #550 ile main'de.)
Çalışma yeri: `git worktree add C:\tmp\vw-w4-fix-g-code -b wp/vw-w4-fix-g origin/main`.
Commit bu dala, yalnız açık dosya yollarıyla stage; push YOK, PR YOK.

Sıra:
1. Taban ölç: CRM Application, Web, mimari testler (geçen / kalan / atlanan; denetimli ve denetimsiz komut sayısı).
2. CRM: §NE 1 (alan, oluşturma kuralı, okuma ek alanları), §NE 2 (presented, CheckContext.Light, Missing dalları,
   Apply, Prefill), §NE 3 (yalnız K-g8 "sayılmaz" ise; tek yardımcı), §NE 4. Önce testler (AC-1…AC-9), sonra kod.
3. Web: §NE 5 (pencere + rozet), §NE 6 (sunum kısa kipi), §NE 7 (hekim ve eczane kısa rapor adımları, missing
   aynası ortak fikstürle). AC-10…AC-12 testleri.
4. §NE 8: metinler 7 dilde görünüm resx'lerine (+ anahtar listeleri), K-g7 (a) ise bayrağın görünen adı, sayfa
   yardımı Help.VISITWORKSPACE (AC-13).
5. Sabotaj: Acceptance tablosundaki her sabotajı uygula, ilgili testin kırmızısını gör, geri al. Kanıtı (değiştirilen
   satır, kırmızı test adı) rapora yaz. Sabotaj kanıtı olmayan test kabul edilmez.
6. Son ölçüm: taban farkı, build 0 hata; mimari testteki denetimli komut sayısı değişmemiş olmalı.

DUR ve raporla:
- Paketteki bir kök içerikle tutmuyorsa.
- Yeni yazma komutu, yeni uç, yeni izin anahtarı, ocelot.json değişikliği ya da mevcut alan adının / sırasının
  değişmesi gerekiyorsa.
- Doktor içgörü kaydı kısa raporu (boş ürün kodlarıyla) reddediyorsa ya da boş değer yazıyorsa.
- Sayım dışlaması (§NE 3) Light ziyaret içermeyen dönemlerde planlama sonucunu değiştiriyorsa.
- Sunum kısa kipi bugünkü imza / özet akışını koruyamıyorsa.
- `short_visit` kodunda, eşiğinde ya da hesaplanışında değişiklik gerekiyorsa (yalnız görünen ad değişebilir).

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); her AC için test adı ve sabotaj sonucu;
paketten sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```
