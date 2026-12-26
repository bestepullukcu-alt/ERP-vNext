# WORK PACKAGE — WP-VW-W4-FIX-f · Eczane raporunda ürün (GSKU) başına stok adedi — 2026-12-21

> **Durum: ONAYLI — kullanıcı (Beste), 2026-12-25.** K-f1…K-f6 CT önerisiyle kabul edildi (sahip kararı `fix-fg-onay-01`). Kod istemi (§İstem) koşulabilir.
>
> **CT, 2026-12-21.**
> - **Ebeveyn:** MOD-0155-FU02 Visit Report (`ready-for-dev`) · iş paketi hattı [WP-VW-W4](WP-VW-W4-report-v2.md) (rapor v2, eczane raporu W4-WEB-b). Yeni MOD / FU kimliği açılmaz; bu bir iş paketidir (WP adı MOD kimliği değildir).
> - **Kaynak:** 18 Aralık yerel ön sipariş testi (eczane ziyareti → ön sipariş, MG-ORD-000009). Testin kaydı depoda yok; istek kullanıcının görev metninden alındı. CT kapsam analizi PO-TEST-18 "İş 4" (depo dışı not, 2026-12-21; ölçüm `de4e93f3b`).
> - **Kullanıcı isteği:** eczane (ve distribütör) ziyaretinde ürün başına stok **adedi** girilebilsin; bugün yalnız düzey var (Yok / Az / Yeterli / Fazla).
> - **Bugün (ölçüm):**
>     1. Stok satırı `VisitReportStockRow { GskuId, LevelCode, NearExpiry, ReturnIssue }`; adet alanı yok (`VisitReportV2.cs:188-197`).
>     2. Adet, W4'te bilinçli sapma olarak dışarıda bırakıldı: "stok adet / fiyat gözlemi … yok (sunucuda alan yok)" (`WP-VW-W4-report-v2.md:745`). Yol haritası E6 "ürün başına stok / miat / iade" istiyordu (`ROADMAP-visit-workspace.md:24`).
>     3. Eczane raporu yalnız `pharmacy` hedefli ziyarette açılır (§Bağlam, "Rapor türü"). Distribütör / ecza deposu ziyaretinin eczane raporu yoktur (§Açık konular K-f2).
> - **Önceki paketler:** [WP-VW-W4](WP-VW-W4-report-v2.md) (W4-BE-a stok satırı, W4-WEB-b eczane adımları, W4-FIX-d G-9 stok GSKU'larından rakip ürünü) · [WP-VW-W4-FIX-e](WP-VW-W4-FIX-e-unplanned-visit-products.md) (biçim örneği).
> - **Kapsam:**
>     - CRM: stok satırına isteğe bağlı `quantity` (tam sayı, ≥ 0, üst sınırlı); sunucu biçim denetimi; okuma uçlarında ek alan.
>     - Web: eczane raporu "Stok ve raf" adımında satır başına sayı kutusu; özet; salt okunur görünüm; 7 dil.
>     - Mobil: yalnız sözleşme notu.
>
> **Çalışma yeri:** `origin/main` tabanından worktree `C:\tmp\vw-w4-fix-f-code`, dal `wp/vw-w4-fix-f`. Commit bu dala; push YOK. Ön koşul yok (W4-FIX-e2 ve W4-FIX-g'den bağımsız). W4-FIX-g aynı eczane dosyalarına dokunur; önce bu paket girer (§Açık konular, sıra).

## 0. Kararlar

**Kullanıcı / sahip (2026-12-21):**
- Eczane ziyaretinde ürün başına stok adedi girilebilsin (18 Aralık testi isteği).
- "Depo stoğu" = distribütörün ve eczanenin **kendi** stoğu (CRM Account'unun elindeki stok); bizim Inventory depomuz (MOD-0173) değil. Bu karar İş 2 (ön sipariş depo stoğu) için verildi; bu pakete etkisi: adet bir **pazar gözlemidir**, stok defteri hareketi değildir; Inventory'ye yazılmaz, Inventory'den okunmaz.

**CT (önerilen uygulanış; kullanıcı değiştirebilir — karar soruları §Açık konular'da):**

1. **Adet düzeyin yanına gelir, yerine değil.** Düzey (`levelCode`) bugünkü gibi zorunlu kalır; adet (`quantity`) isteğe bağlıdır. İkisi bağımsızdır: adet girilince düzey otomatik seçilmez, sunucu tutarlılık kuralı koymaz (K-f1).
2. **Birim: GSKU satış kutusu** (satırın kendisi GSKU; "kaç kutu var"). Lot / miat ayrımı yok; miat bugünkü `nearExpiry` işaretiyle kalır (K-f3).
3. **Boş = bilinmiyor.** Ayrı "sayılamadı" seçeneği yok; `null` girilmedi / bilinmiyor demektir. `0` = "hiç yok" (sayıldı).
4. **Sınır:** 0 ≤ adet ≤ **100 000** (eczanenin "kutu / ay" alanının Web sınırıyla aynı: `report-pharmacy-core.js:50` `MAX_BOXES`). Sunucu sabiti `VisitReportV2Limits.MaxStockQuantity`.
5. **Eski raporlar değişmez.** Göç / geri doldurma yok; eski satırda alan `null` okunur.
6. **Önceki ziyaretin adedi gösterilmez** (bu pakette). Eğilim / satış hızı tahmini sonraki iş (K-f4).
7. **Kısa ziyaret (W4-FIX-g) ile ilişki:** kısa ziyaretin eczane raporunda stok satırları zaten isteğe bağlı olacak; adet orada da isteğe bağlıdır. Bu paket FIX-g'ye bağlı değildir.

**Kapsam dışı:**
- Distribütör / ecza deposu ziyaretine eczane raporu açmak (rapor türü değişikliği; K-f2).
- Ön sipariş ekranında depo stoğu (İş 2 → MOD-0168-FU03 aday; ayrı paket).
- Adetten düzey türetme, eşik ayarları (K-f1 "türet" seçilirse paket büyür ve yeniden yazılır).
- Önceki ziyaret adedi, eğilim, KPI / rapor tüketicisi (bugün stok verisini okuyan rapor ya da KPI yok; `.Stock` yalnız rapor kuralları ve G-9 rakip türetmesinde okunuyor).

## Bağlam (CT kod okuması, `origin/main` · `de4e93f3b`)

Kısaltmalar:
- **RV2** = `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/VisitReportV2.cs`
- **RUL** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/V2/VisitReportV2Rules.cs`
- **HND** = `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitReport/V2/VisitReportV2Handlers.cs`
- **PHC** = `frontend/Diten.Web/wwwroot/assets/js/CRM/PharmacyReport/report-pharmacy-core.js`
- **PHR** = `frontend/Diten.Web/wwwroot/assets/js/CRM/PharmacyReport/pharmacy-report.js`

| Konu | Kök (dosya:satır) |
|---|---|
| Stok satırı | `RV2:188-197` `VisitReportStockRow`; eczane gövdesi `RV2:176-186` `VisitReportPharmacy.Stock[]`. Satış satırında isteğe bağlı `BoxesPerMonth` (`RV2:210-219`) — adet alanının deseni. |
| Sınırlar | `RV2:303-315` `VisitReportV2Limits` (yeni `MaxStockQuantity` buraya). |
| Rapor türü | `RUL:57-60` `KindOf`: yalnız `TargetType == pharmacy` → eczane raporu; diğer her hedef → hekim raporu. `pharmacy` hedefi Account türü `pharmacy` ister (`PlannedVisitWriteGuards.cs:59-73`). Distribütör / ecza deposu (`distributor`, `wholesaler`; `PreOrdersController.cs:59-60`) ancak `account` hedefiyle ziyaret edilir ve **hekim raporuna** düşer. |
| Zorunluluk (sunucu) | `RUL:227-244` eczane dalı: her stok satırında `stock.levelCode` (`:231-234`). Kod denetimi `RUL:353`. |
| Biçim denetimi | `RUL:289-327` `Shape`: yalnız hekim ürün bölümlerini denetliyor; **eczane gövdesi için hiçbir sınır yok** (bugün `boxesPerMonth` negatif de kabul ediliyor). Yeni adet sınırı burada. |
| Gönderim | `HND:651` `Shape` → 400 `report_v2_invalid`; `HND:653-665` `Missing` → 400 `report_incomplete` + `missing[]`. |
| Okuma | `VisitReportMapper.cs:33`: `r.Pharmacy` nesnesi bütün taşınıyor → yeni alan okuma uçlarında kendiliğinden görünür. Ön doldurma (`GET api/crm/visit-report/v2/prefill`) var olan raporun gövdesini döndürür. |
| Düzeltme (amend) | `RUL:398-414` `DiffBodies`: `pharmacy` üye üye gezilir; `stock` bir liste olduğu için tek değer olarak (eski / yeni liste) kaydedilir. Adet değişikliği bu yolla izlenir; ek kod gerekmez. |
| Web gövde | `PHC:107` `toBody` stok satırı alanları (adet yok); `PHC:124-135` `seedRows` (plan ürünlerinin GSKU'ları için satır); `PHC:138` `addGsku`; `PHC:148-162` `missing` aynası (`:158` düzey). `PHC:235-238` `boxesOf` (sayı denetimi deseni), `PHC:50` `MAX_BOXES`. |
| Web çizim | `PHR:239-248` `renderStock` (düzey düğmeleri + miat / iade işaretleri); `PHR:265` satış satırının sayı kutusu (desen); `PHR:356-372` `renderSummary` (`SumStock` çipi); `PHR:557` düzey seçimi; `PHR:623-627` `boxes` girişi. |
| Web metinleri | Görünüm resx'leri `frontend/Diten.Web/Resources/Views/CRM/PharmacyReport/PharmacyReportIndex.{,en,tr,fr,es,zh,ar,ru}.resx`; anahtar listesi `frontend/Diten.Web/Views/CRM/PharmacyReport/PharmacyReportIndex.cs:26` (yeni anahtarlar buraya da eklenir). |
| Mobil sözleşme | `mobile/2026-10-23-parity-check/MOBILE-PARITY-CHECK-2026-10-23.md:224` `stock[{gskuId, levelCode, nearExpiry, returnIssue}]`; eczane GSKU notu `mobile/2026-10-14-visit-report-pharmacy-products/`. |
| Sayfa yardımı | `PageHelpResource.*.resx`'te eczane raporu (ve hekim raporu) için "?" yardım metni yok (UXH-001). |

## NE

### 1. CRM · stok satırına adet
- `VisitReportStockRow`'a **ek** alan: `int? Quantity` (wire `quantity`). Açıklama: "GSKU satış kutusu; null = girilmedi".
- `VisitReportV2Limits.MaxStockQuantity = 100000`.
- `Shape`'e eczane dalı: herhangi bir stok satırında `Quantity < 0` ya da `> MaxStockQuantity` → 400 `report_v2_invalid` ("stock quantity is 0–100000."). Taslak ve gönderimde aynı (Shape her yazımda koşar).
- Aynı dalda satış satırındaki `BoxesPerMonth` sınırı (K-f6): `< 0` ya da `> 100000` → 400 `report_v2_invalid`; `null` kabul.
- `Missing` **değişmez**: adet zorunlu değil; düzey zorunluluğu aynen kalır (§0.1).
- Göç yok; eski belgelerde alan yok → `null`.

### 2. CRM · okuma
- Ön doldurma, rapor okuma ve düzeltme yanıtlarında `pharmacy.stock[].quantity` ek alan olarak döner (`VisitReportMapper` bütün nesneyi taşıdığı için kod değişikliği beklenmez; test ile sabitlenir).
- Düzeltmede adet değişikliği `pharmacy.stock` değişikliği olarak kaydedilir (bugünkü `DiffBodies`).

### 3. Web · eczane raporu "Stok ve raf" adımı
- Her stok satırında düzey düğmelerinden sonra sayı kutusu: `type="number" min="0" max="100000" step="1" inputmode="numeric"`, yer tutucu "Adet (kutu)", `aria-label`. Satış satırındaki kutu / ay kutusuyla aynı sınıf ve davranış (`ph-input ph-input-num`).
- Geçersiz giriş (negatif, ondalık, üst sınır üstü) → kutu `is-invalid`, değer `null`, satır altında "0 ile 100 000 arasında tam sayı girin." (`boxesOf` deseni; yeni yardımcı `stockQtyOf` ya da `boxesOf`'un sınır parametreli hâli).
- `toBody` stok satırına `quantity` ekler (`null` korunur); `seedRows` ve `addGsku` yeni satırı `quantity: null` ile açar.
- `missing` aynası değişmez (adet zorunlu değil).
- Salt okunur kip (gönderilmiş rapor, yönetici görünümü): kutu `disabled`, değer görünür; boşsa "—".
- Özet: `SumStock` çipinin yanına "Adet girilen: {0} / {1}" çipi.
- Telefon genişliğinde satır kırılır (düzey düğmeleri bir satır, adet + işaretler alt satır); Arapça (RTL) yön doğru.

### 4. Web · metinler
- Yeni anahtarlar (öneri): `StockQuantity` ("Adet (kutu)"), `ErrStockQuantity`, `SumStockQuantity`. 7 dil, `PharmacyReportIndex.*.resx`; anahtar listesi `PharmacyReportIndex.cs`'e. `SharedResource`'a dokunulmaz. TR diakritikli.

## Golden / UI kuralları
- **DataTable / Golden Slim–Compact:** uygulanmaz. Eczane raporu DataTable değil; MOD-0155-FU02 künyesi `golden_reference: n/a` (bespoke sihirbaz). Yeni form açılmıyor; var olan satıra tek alan ekleniyor.
- **Kontroller:** sayı kutusu satış satırındaki var olan desenle aynı (sınıf, sınır, hata gösterimi). Yeni renk, yeni bileşen yok; birincil renk `--bs-primary`.
- **7 dil** (kiracı modülü): en, tr, fr, es, zh, ar, ru — bir dil eksikse iş bitmemiştir.
- **Sayfa yardımı (UXH-001):** eczane raporunun "?" yardım metni bugün yok. Bu paket yeni sayfa açmıyor; CT önerisi: yardım metni bu pakette yazılmaz, eksik borç olarak raporda anılır (K-f5).
- **Mockup:** gerekmez (CT gerekçesi: yeni ekran yok; var olan adımda var olan sayı kutusu deseninin bir kopyası). Kullanıcı isterse K-f5'te söyler.

## KORU / YAPMA
- Yeni komut, yeni uç, yeni izin anahtarı YOK. Taslak / gönderim / düzeltme uçları ve izinleri (`crm.visit-report.*`) değişmez; denetim kaydı bugünkü yoldan (rapor gönderimi zaten denetimli). Mimari testteki denetimli komut sayısı değişmez.
- Düzey zorunluluğu ve `crm-pharmacy-stock-level` kümesi değişmez; BRD / seed YOK.
- Alan adı ve sırası değişmez; yalnız sona ek alan. Mobil sözleşmesi kırılmaz: adedi göndermeyen eski istemci bugünkü gibi kabul edilir.
- Inventory (MOD-0173), ön sipariş (MOD-0168) ve ATP'ye dokunulmaz (§0, K-W10 h).
- Kiracı sınırı bugünkü gibi; başka kiracının raporu 404.
- Hekim raporu, rapor türü kuralı (`KindOf`) ve distribütör ziyareti değişmez (K-f2).
- `.antigravity/**`, `ocelot.json`, `_Layout.cshtml`, `SharedResource` değişmez.

## Acceptance

### E2 (taban ölç, yalnız farkı raporla)
CRM Application, Web, mimari testler: tabanı ölç, farkı yaz. Build 0 hata. Testler üretim koduyla (kendi kopyasıyla değil). Web testleri Node / xUnit; bu makinede vitest koşmuyor.

| AC | Kabul ölçütü | Test | Sabotaj (testi kırmalı) |
|---|---|---|---|
| AC-1 | Sunucu adet sınırını uygular: `-1` ve `100001` → 400 `report_v2_invalid` (taslak ve gönderim); `0`, `100000`, `null` kabul. | CRM `Shape` + taslak / gönderim uç testi (dört sınır değeri). | `Shape`'teki eczane adet dalı silinirse AC-1 kırmızı. |
| AC-2 | Adet isteğe bağlıdır: adetsiz stok satırı (eski istemci gövdesi) bugünkü gibi gönderilir; düzeysiz satır adet olsa da `stock.levelCode` eksiği verir. | CRM gönderim testi: (a) `quantity` alanı hiç olmayan JSON gövdesi → 200; (b) `quantity: 12`, `levelCode: null` → 400 `report_incomplete`, `missing[]` `stock.levelCode`. | `Missing`'e adet zorunluluğu eklenirse (a) kırmızı; düzey kuralı kaldırılırsa (b) kırmızı. |
| AC-3 | Adet saklanır ve okunur: gönderilen adet ön doldurma ve rapor okumasında aynen döner; eski rapor `null` döner. | CRM gönderim → `GET …/v2/prefill` ve rapor okuma testi; adetsiz eski belge tohumuyla okuma. | Eşleyicide ya da gövdede alan düşürülürse (ör. `VisitReportStockRow.Quantity` yazımı atlanırsa) AC-3 kırmızı. |
| AC-4 | Düzeltmede adet değişikliği eski / yeni değerle kaydedilir. | CRM düzeltme testi: yalnız adet değişir → `changes[]` içinde `pharmacy.stock` yolu, eski ve yeni listede adetler. | `DiffBodies`'ten `pharmacy` satırı çıkarılırsa AC-4 kırmızı. |
| AC-5 | Web gövdesi adedi taşır: `toBody` satıra `quantity` koyar (boş → `null`); `seedRows` / `addGsku` yeni satırı `quantity: null` ile açar; `missing` adet istemez. | Web çekirdek testi (`report-pharmacy-core`): üç durum + `missing` adetsiz satırda yalnız düzey eksiği. | `toBody`'den `quantity` çıkarılırsa AC-5 kırmızı. |
| AC-6 | Web girişi doğrular: `-1`, `1.5`, `100001`, `abc` → değer `null` + hata anahtarı; `0` ve `100000` geçerli. | Web çekirdek testi (`stockQtyOf` / sınırlı `boxesOf`). | Alt sınır denetimi kaldırılırsa AC-6 kırmızı. |
| AC-7 | Çizim: yazılabilir kipte her stok satırında sayı kutusu; salt okunur kipte `disabled` ve değer görünür; özet çipinde "girilen / toplam". | Web duman testi (`pharmacy-report-smoke.js` deseni): yazılabilir + salt okunur iki çizim, özet metni. | `renderStock`'ta kutu koşulsuz `disabled` yapılırsa ya da hiç çizilmezse AC-7 kırmızı. |
| AC-8 | Yeni metinler 7 dilde var ve anahtar listesinde kayıtlı. | Web resx testi (var olan l10n testi deseni) + `resx-check` sayfa kapsamı dışında olduğu için anahtar varlığı test ile. | Bir dil dosyasından anahtar silinirse AC-8 kırmızı. |
| AC-9 | Kiracı ve yetki değişmez: başka kiracının raporuna adetli gövde → 404; izinsiz → 403. | Var olan rapor v2 kiracı / izin testleri adetli gövdeyle koşar. | — (regresyon; mevcut sabotaj kanıtı geçerli) |
| AC-10 | Satış satırındaki `boxesPerMonth` sunucuda sınırlıdır (K-f6): `-1` ve `100001` → 400 `report_v2_invalid`; `0`, `100000`, `null` kabul. | CRM `Shape` testi (beş değer). | `Shape`'teki `BoxesPerMonth` dalı silinirse AC-10 kırmızı. |

**Sabotaj kanıtı:** her sabotaj uygulanır, ilgili testin kırmızısı görülür, geri alınır; raporda komut ve kırmızı test adıyla yazılır.

### E4 (canlı, yerel filo; CT, kullanıcıyla)
1. Bir eczane ziyareti (planlı ya da plan dışı) başlat → bitir → rapor: "Stok ve raf" adımında her satırda düzey + "Adet (kutu)" kutusu.
2. Bir satıra 24, birine 0 gir, birini boş bırak; düzeyleri seç → özet "Adet girilen: 2 / 3".
3. `-5` ve `1,5` gir → kutu kırmızı, hata metni; değer gönderilmez.
4. Gönder (yerel; kullanıcı izniyle) → raporu yeniden aç (salt okunur): 24 ve 0 görünür, boş satır "—".
5. 60 dakikalık düzeltme penceresi içinde adedi 24 → 30 yap → kaydet; düzeltme kaydında `pharmacy.stock` değişikliği.
6. Arapça (RTL) ve telefon genişliğinde satır taşmaz.

**E4 sonucu (CT, 2026-12-26, yerel filo, `7d57c0eb9`; plan dışı eczane ziyareti, kullanıcı izniyle gönderildi): GEÇTİ.**
- 1, 2, 3, 4 ve 6 yazıldığı gibi geçti (390 px'te taşma yok).
- 5: 60 dakika içinde 24 → 30 yeniden gönderildi, okuma 30 döndürdü. Bu pencerede rapor yerinde güncellenir ve düzeltme kaydı
  yazılmaz (`VisitReportV2Handlers.cs:643-644`, değişmeyen kural); 5. adımın "düzeltme kaydında `pharmacy.stock`" beklentisi yalnız
  60 dakikadan sonraki gerekçeli düzeltme içindir. O yolu birim testi ölçer (`VwW4FixFStockQuantityTests.cs`), ekranda denenmedi.
- Ziyaret başlat / bitir adımından geçirilmedi; rapor doğrudan açıldı.

## Mobil notu

Paket kabulünden sonra yazılır: `execution/domains/commercial-suite/work-packs/mobile/<tarih>-pharmacy-stock-quantity/MOBILE-NOTE-<tarih>-pharmacy-stock-quantity.md`. Bağlayıcı olan nottur.

### Mobil notu taslağı
- Eczane raporu gövdesi (`PUT api/crm/visit-report/v2/draft`, `POST api/crm/visit-report/v2/submit`, düzeltme `v2` parçası): `pharmacy.stock[]` satırına **isteğe bağlı** `quantity` (tam sayı, 0–100 000, GSKU satış kutusu). Göndermemek ya da `null` = girilmedi.
- Okuma (`GET api/crm/visit-report/v2/prefill`, rapor okuma): `pharmacy.stock[].quantity` ek alan; eski raporlarda `null`.
- Hata: sınır dışı değer → 400 `report_v2_invalid` (yeni hata kodu yok). `report_incomplete` kuralları değişmedi (düzey zorunlu, adet değil).
- Ekran önerisi: düzey seçiminin yanında sayı kutusu; boş bırakılabilir.
- Eski istemci etkilenmez.

## Açık konular — KARARLI (kullanıcı, 2026-12-25)

Aşağıdaki her soruda "CT önerisi" sütunu karardır.

| No | Soru | CT önerisi |
|---|---|---|
| K-f1 | Adet düzeyin **yanına** mı, **yerine** mi gelir? Adet zorunlu mu? Adet girilince düzey otomatik mi seçilsin / önerilsin (eşikler kimde)? | Yanına; adet isteğe bağlı; düzey zorunlu kalır; otomatik seçim ya da öneri yok, ikisi bağımsız. Zorunlu yapılırsa mobil sürümle birlikte açılmalı (eski istemci `report_incomplete` alır). |
| K-f2 | Hangi hesap türlerinde görünür? Bugün eczane raporu yalnız `pharmacy` türündeki Account'ta açılıyor; distribütör / ecza deposu (`distributor` / `wholesaler`) ziyareti `account` hedefiyle **hekim raporuna** düşüyor. | Bu paket yalnız eczane. Distribütör / ecza deposu ziyaretine stok girişi ayrı karar: (a) o türlere eczane raporu biçimini açmak (rapor türü kuralı değişir, orta iş) ya da (b) depo stoğunu İş 2 (MOD-0168-FU03 aday, depo stok anlık görüntüsü) ile karşılamak. CT (b)'yi öneriyor. |
| K-f3 | Birim: GSKU satış kutusu mu? Lot / miat ayrımı gerekir mi? | Kutu; lot / miat yok (miat bugünkü `nearExpiry` işaretiyle). |
| K-f4 | Önceki ziyaretin adedi raporda gösterilsin mi? Ürün başına eğilim / satış hızı istenir mi? | Bu pakette hayır; ayrı iş (eczane için "önceki rapor" okuması bugün yok — `VisitReportV2PreviousDto` yalnız hekim). |
| K-f5 | Eczane raporu "?" yardım metni (UXH-001) bu pakette yazılsın mı? Mockup ısmarlanacak mı? | Yardım metni borç olarak kalsın (yeni sayfa değil); mockup gerekmez. |
| K-f6 | Bulgu: sunucu, satış satırındaki `boxesPerMonth` için sınır denetlemiyor (`Shape` eczane gövdesine bakmıyor; negatif kabul). Aynı dala eklensin mi? | Evet — aynı `Shape` eczane dalında tek satır (0–100 000, Web sınırıyla aynı) + bir test + bir sabotaj. Kullanıcı istemezse çıkarılır. |
| — | Sıra | Önce W4-FIX-f, sonra W4-FIX-g (ikisi de `report-pharmacy-core.js` / `pharmacy-report.js`'e dokunur). |
| — | Paket onaycısı | Beste (kullanıcı), 2026-12-25; paketi CT yazdı. |

## İstem (W4-FIX-f · tek istem)

```text
Görev: WP-VW-W4-FIX-f — eczane raporunda GSKU başına isteğe bağlı stok adedi (quantity, 0–100000, kutu).
Paket: execution/domains/commercial-suite/work-packs/WP-VW-W4-FIX-f-product-stock-quantity.md
(Durum: ONAYLI, 2026-12-25). Paketi baştan sona oku; §0 kararları, §Açık konular ("CT önerisi" sütunu karardır), §NE 1–4, §Golden / UI, §KORU / YAPMA ve §Acceptance tablosu bağlayıcıdır. Bağlam tablosundaki
dosya:satır kökleri `de4e93f3b`'ye göredir; kayabilir, içerikle doğrula.

Çalışma yeri: `git worktree add C:\tmp\vw-w4-fix-f-code -b wp/vw-w4-fix-f origin/main`, ardından o worktree'de
`git merge --no-edit docs/crm/vw-w4-fix-fg-01` (paketler bu YEREL daldadır, GitHub'da yok; yalnız iki belge getirir).
Commit bu dala, yalnız açık dosya yollarıyla stage; push YOK, PR YOK.

Sıra:
1. Taban ölç: CRM Application, Web, mimari testler (geçen / kalan / atlanan; denetimli komut sayısı).
2. CRM: §NE 1 (alan + sınır sabiti + Shape eczane dalı), §NE 2 (okuma; kod gerekmiyorsa yalnız test).
   boxesPerMonth sınırı aynı dalda (K-f6). Önce testler (AC-1…AC-4, AC-10), sonra kod.
3. Web: §NE 3 (sayı kutusu, doğrulama, toBody / seedRows / addGsku, salt okunur, özet). AC-5…AC-7 testleri.
4. §NE 4: yeni metinler 7 dilde görünüm resx'lerine + PharmacyReportIndex.cs anahtar listesi (AC-8).
5. Sabotaj: Acceptance tablosundaki her sabotajı uygula, ilgili testin kırmızısını gör, geri al. Kanıtı
   (değiştirilen satır, kırmızı test adı) rapora yaz. Sabotaj kanıtı olmayan test kabul edilmez.
6. Son ölçüm: taban farkı, build 0 hata.

DUR ve raporla:
- Paketteki bir kök içerikle tutmuyorsa.
- VisitReport Mongo sınıf eşlemesi yeni alanı okuyamıyor ya da eski belgeyi okurken hata veriyorsa.
- Adet için yeni uç, yeni izin, BRD / seed, göç ya da mevcut alan adının / sırasının değişmesi gerekiyorsa.
- Rapor türü kuralına (KindOf) ya da hekim raporuna dokunmak gerekiyorsa.

Rapor (§37 biçimi): commit kimliği; değişen dosyalar; testler (taban → son); her AC için test adı ve sabotaj
sonucu; paketten sapmalar ve gerekçeleri; açık kalanlar. Canlı E4'ü CT yapar.
```
