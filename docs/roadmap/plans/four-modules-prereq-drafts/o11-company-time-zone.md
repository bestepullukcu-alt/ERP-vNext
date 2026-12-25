# Ö-11. Şirket başına saat dilimi ve tatil ülkesi

> **TASLAK, onay değil.** Kod izni vermez. Sürüm 3, 2026-12-25; sürüm 1 `df8d2f25` ve sürüm 2 `caf2c0a8` geçersizdir. Kod dayanağı: `origin/main` `0f618ddb9`. Kod ve belgeler okundu, hiçbir şey çalıştırılmadı.
> Saatler ajan süresidir ve **tahmindir**; inceleme payı içinde değildir. **[öneri]** yazan adlar kesin değildir.
> **Sahip kararı (2026-12-25):** şirket saati, Platform'daki şirket başına Zaman ayarında (Zaman Kaydı Ayarları ekranı) durur.
> İşlenen incelemeler (bölüm 10): `docs/records/reviews/MOD-0220/2026-12-25-o11-df8d2f25.md`, `…/2026-12-25-o11-caf2c0a8.md` ve `docs/records/reviews/MOD-0280-FU01/2026-12-25-38d4125f.md`. Bu sürüm bağımsız incelenmedi.

## Kısa cevap

- **Ne:** Kiracı İstanbul'a ayarlıyken Madrid'deki çalışanın günü 22.00'de biter, Taşkent'teki çalışanın günü 02.00'de başlar (ocak ayı).
- **Nasıl:** Zaman Kaydı Ayarları'nda her şirkete isteğe bağlı bir saat dilimi seçilir. Takvim, Zaman Çizelgesi ve Çalışan formu "bugün"ü kişinin şirketinden bulur; şirkette değer yoksa kiracınınki geçerlidir.
- **10 Ocak için:** D1–D4, **5,5–8,5 saat** (Ö-5'in kendi 1–1,5 saati hariç). Sonrası D5–D9, 8,5–14,5 saat. Hepsi **14–23 saat**.
- **D0 kod değil, veri girişidir** (BY, UZ, BYN, UZS). Ekrandan eklenebilir, ama **canlıda tohum yükleyicisi açıksa ilk yeniden başlatmada silinir**; girişten önce canlı ayara bakılmalıdır (bölüm 9).
- **Paketler:** MOD-0280-FU01 yeni sürüm (DL-11), MOD-0251 sürüm 9, MOD-0024 eki. **MOD-0220 sürümü gerekmez.**
- **Tatil ülkesi (D5) ayrıdır**, mart başından önce.

---

## 1. Ayar

`LegalEntityTimeSetting` bugün kiracı ve şirket başına tek satırdır; sayaç anahtarını tutar. Kiracı süzgeçli depo, tekil dizin, sürüm denetimi ve ekran hazırdır.

| Konu | Kural |
|---|---|
| Alan [öneri] | `TimeZoneId` (`string?`, en çok 64), `TimeZoneChangedAtUtc`, `TimeZoneChangedByUserId`. Eski satır boş okunur; göç ve yeni dizin yok |
| Uç [öneri] | `PUT /api/v1/time-entry/settings/legal-entities/{id}/time-zone`, gövde `{ expectedVersion, timeZoneId }`. `null` değeri kaldırır. Okuma, var olan liste ucuna eklenen alanla. Ağ geçidinin genel yolu yeter; `ocelot.json` değişmez |
| Doğrulama | Sunucu dilimi tanımalı (`TryFindSystemTimeZoneById`) ve kimlik IANA olmalı (`HasIanaId`). `Turkey Standard Time` ve `UTC+3` 400 alır |
| **Kim değiştirir** | `time-entry.settings.manage` taşıyan **Zaman yöneticisi**. `Admin` rolü bu izni modül açılınca kendiliğinden alır. Şirket adlarını görmek için ayrıca `mdm.legal-entities.read` gerekir. Yeni izin yok |
| **Denetim izi** | Her değişiklik denetim kaydına yazılır: kim, ne zaman, hangi şirket, eski ve yeni değer. Eski değer komutun yanıtından gelir (`IAuditResponseStateProvider`). Son değiştiren ve zaman ekranda da görünür |
| Aynı anda iki kişi | `expectedVersion` tutmazsa 409; sayaç anahtarıyla aynı satır sürümü |
| Ekran | Var olan şirket tablosuna "Saat dilimi" sütunu, "Değiştir" düğmesi, aranabilir liste. Liste tarayıcıdan (`Intl.supportedValuesOf`), son söz sunucuda. Boşsa "Kiracının saati" yazar. 7 dil |

**Neden ayrı komut.** Sayaç anahtarının komutu kullanılamaz: `ChangedAtUtc`'yi yeniler ve anahtar kapalıysa açık sayaçları kapatır. `TimerService` bu anı "sayacın kapatıldığı an" diye okur.
Yeni komut `TimerEnabled`, `ChangedAtUtc`, `ChangedByUserId` ve `Reason`'a dokunmaz. Satırı ilk kez saat dilimi açarsa sayaç kapalıdır. `ChangedAtUtc` boş bırakılamaz; bu yüzden **yanıtta** boş döner ve ekran sayaç için var olan "hiç" metnini yazar.

**Ülkeden öneri yok.** İspanya'da iki dilim var (`Europe/Madrid`, `Atlantic/Canary`); kişi seçer.

**Şirketin var olduğu denetlenmez.** Platform şirket kaydını tutmaz; ekran yalnız MDM'den gelen şirketleri listeler. Bilinmeyen bir kimliğe yazılan satır etkisizdir.

**Bedeli.** Alan şirket kartında değildir; BL-628'in şirket kartı kısmı açık kalır. Alan ileride MDM'ye taşınırsa girilen değerler aktarılır.

**Seçilmedi.** Sürüm 1, alanı MDM'deki şirket kaydına koyup Platform'a 5 dakikada bir kopya gönderiyordu: 8,75–13,5 saat, servisler arası yeni bir yazma ucu, bütün kiracıları okuyan bir iş ve MOD-0220 sürümü isterdi. MDM'yi iç anahtarla canlı okumak da mümkündü; ama Platform yeniden başlarken MDM kapalıysa elde değer kalmaz ve gün yanlış yazılır.

## 2. "Bugün" nasıl bulunur

Sıra: **kişinin şirketi → kiracı ayarı → kiracı varsayılanı → UTC.** Kural tek ortak sınıftadır; Ö-5 de onu kullanır.

- Kişinin şirketi: asıl koltuk → pozisyon → birim → `LegalEntityId`. Koltuğu olmayan kişi kiracının saatini alır.
- Kiracının ülkesi boş olsa da şirket aranır. Bugün ülke boşsa şirkete hiç bakılmıyor.
- Çok kişilik okumada dilim kişi başına çözülür; ayar satırları **tek sorguda** okunur. Tek kişide +1 okuma. Önbellek yok.
- Şirket ayarı Platform'dadır; MDM kapalıyken ve belirteci olmayan arka plan işinde aynı çalışır.

### "Değer yok" ile "okunamadı" ayrıdır

| Durum | Ne zaman | Sonuç |
|---|---|---|
| Şirketin saati | Satırda geçerli değer var | Kullanılır |
| Kiracının saati | Koltuk, satır ya da değer **yok** | Kullanılır; bilinçli kuraldır |
| **Okunamadı** | Koltuk, pozisyon, birim, ayar ya da kiracı okuması hata verdi; ya da yazılı değeri bu sunucu tanımıyor | **Kiracı saatine sessizce düşülmez** |

"Okunamadı" hâlinde:

| Yer | Davranış |
|---|---|
| Hafta kaydetme, gönderme, düzeltme isteme, öneri kabulü, yeniden açma, sayaç başlatma ve sayacı geri alma | **503**, `TIME_LOCAL_DAY_UNAVAILABLE` [öneri]; hiçbir şey yazılmaz. Yazılan metin sayfada kalır |
| Zaman Çizelgesi sayfası | Hafta görünür ama kilitlidir; bandında "Şirketinizin saati şu anda okunamadı, biraz sonra yeniden deneyin" yazar |
| Çalışan sayaç varken başlatma ya da geri alma | Saat, eski sayaç kapatılmadan **önce** çözülür; 503'te eski sayaç çalışmayı sürdürür. Bugünkü kod önce kapatır, sonra sorar (`TimerService.StartAsync`) |
| Geri çekme, düzeltme taslağını silme, onaylayanın hafta görünümü | Çalışır; "bugün"e göre karar vermezler. Hafta okuyucusu hata fırlatmaz, durumu bildirir |
| Görev başlatma | Görev başlar, sayaç başlamaz (bugünkü kural) |
| Sayaç durdurma | Çalışır; kaydın kendi dilimini kullanır. Taslağa yazma ertelenir ve sonraki kayıtta yeniden hesaplanır. **Bilinen sınır:** mesai dışı dakika kiracının penceresiyle yazılır ve sonradan düzelmez; süre doğrudur. Sayaç 10 Ocak'ta kapalıdır; sayaç açılmadan önce çözülür (paket §20) |
| Takvim akışı, saatli görev planı | 503; takvim "yüklenemedi" der. Yanlış güne plan yazılmaz |
| Görev seçme listesi, sayaç rozeti | Kiracı saatiyle sürer ve günlüğe yazılır; hiçbir kayıt yazmaz |
| Ö-5 | 503 |

**Taslağa yazmada tuzak:** `TimerDraftWriter` "hafta yazılamaz" cevabını kalıcı sayar ve sayaç anlarını siler. "Okunamadı" bu yola **girmemeli**, geçici hata olarak fırlatılmalıdır.

## 3. Kayıtlı veri

**Kayıtlı hafta.** Yazılmış satırın günü ve haftanın `TimeZoneId` değeri **hiç yeniden yazılmaz**. Saat dilimi sonradan değişirse:

- "Bugün", gelecek gün reddi ve düzenleme penceresi yeni dilime göredir.
- Yeni açılan düzeltme sürümü yeni dilimi alır; eski sürüm eskisini korur.

**Açık sayaç.** Başladığı günü ve dilimi korur; **başladığı dilimin** gece yarısında kapanır. Kapandıktan sonra başlayan sayaç yeni dilimi alır. Mesai dışı dakikası kapanış anındaki şirketin penceresiyle hesaplanır; süre değişmez.

**Saat batıya alınınca** (İstanbul → Madrid) bugün yazılmış satır en çok birkaç saat "gelecek gün" sayılır ve bütün haftanın kaydı reddedilir. D3 bunu kapatır: taslakta **zaten duran ve değişmeyen** satır gelecek gün denetiminden muaftır; yeni ya da değişen satır muaf değildir.

**Şirket değiştiren kişi.** Asıl koltuk değiştiği anda yeni şirketin saati geçerlidir; hafta bölünmez. **Bilinen sınır:** geçmiş haftanın tatil ve hedefi saklanmaz, her açılışta bugünkü koltukla hesaplanır (bugün de böyle).

**Görev planı.** Planlı saat kaymaz; yeni mesaiye uymuyorsa bugünkü "mesai dışı" uyarısı çıkar.

## 4. Etkilenen kullanımlar

| Kullanım | Yeni davranış | Ek kod |
|---|---|---|
| Zaman Çizelgesi "bugün"ü ve penceresi | Kişinin şirketi | D3 (kilit ve muafiyet) |
| Onaylayanın gördüğü hafta | **Çalışanın** şirketi | Yok |
| Ekip toplamı (DL-6, henüz yazılmadı) | "Bu hafta" **bakan yöneticinin** şirketine göre; sayılan satırlar her çalışanın kendi haftasıdır | DL-6 içinde |
| Sayaç, takvim, görev planı, mesai penceresi | Kişinin şirketi | D2 |
| Onaycıya "gönderildi" ve "geri çekildi" e-postası, günde bir | Haftanın kendi `TimeZoneId`'si (kod bugün de böyle) | Yok |
| Haftalık hatırlatma, pazartesi 09.00 | Kiracının saatinde kalır | D7 |
| Toplantı saatleri | Kesin andır, kaymaz | Yok |

`IWorkingHoursProvider`'a ulaşan iki arka plan işi vardır: `TimerMidnightCloseJob` ve `TimesheetReminderJob`. Öteki on iş etkilenmez.

**Sabit UTC günü kullanan yerler:** `MeetingWorkItemProvider.cs:77` ve `GetMyWorkCalendarHandler.cs:167` (bekleyen davet; ikisi birlikte değişir), `WorkCenterNext/quick-create.js:73` (hızlı görevin varsayılan günü): **D8**.
`DocumentLifecycleService.cs:198` (belgenin yürürlük tarihi): **ayrı iş**, belge modülünün kararı. `Meetings/calendar.js:257`: yalnız ilk okuma günü, zararsız.

**Yaz saati.** Tekrarlayan toplantı ve görev UTC çapasına gün ekler. Madrid'de kışın 09.00'a kurulan seri yazın **10.00** olur: **D9**, 28 Mart 2027'den önce.

**Başka servisler (dışarıda):** Talep Planlama kiracının saatini, CRM ön siparişi kendi ülke tablosunu, Stok'un dalga planı (`WaveCutoffRules`) kendi `TimeZoneId`'sini kullanır.

## 5. Tatil ülkesi (D5): ayrı iş, mart başından önce

**Bugün** herkes kiracının ülke takvimini alır; İspanya'daki çalışana Türkiye tatili düşer. Şirkete özel takvim tatil **ekler**, Türkiye tatilini ancak gün gün "çalışma günü" yazılarak kaldırır.

**D5'te kural** [öneri]

- Ülke, aynı ayar satırına eklenen `HolidayCountryCode` alanından gelir; boşsa kiracınınki. Şirketin ülkesi MDM'de de vardır; iki yerde durmasının bedeli D5'in kendi onayında sorulur.
- Şirket ülkesinin o yıla ait **etkin takvimi yoksa kiracı ülkesininki kullanılır ve gün işaretlenir**. Böylece hafta sonları çalışma gününe dönmez; en kötü durum bugünkü davranıştır.
- `TR` koduyla girilmiş şirket, birim ve kiracı geneli takvimler Türkiye dışı şirketlerde bulunmaz: önce sayılır, sonra ülke koduyla yeniden girilir.

**Veri:** ES, PL, BY ve UZ 2027 takvimleri. Otomatik çekme yalnız var olan etkin takvimi tazeler. Bölgesel İspanya tatilleri birim takvimiyle girilir.

**Beklemenin etkisi.** Genel bilgiye göre (kaynakla doğrulanmadı) 10 Ocak'tan sonra ülke çapındaki ilk farklar 8 Mart'ta başlar. Ama düzenleme penceresi **bu hafta ve önceki dört haftadır**: 6 Ocak (ES, PL) ve 7 Ocak (BY) haftası şubat başına kadar yanlış hedefle açılabilir. Teslim notuna yazılır. Bu ara yolun doğru olması için `TR` 2027 takvimi etkin ve kiracının ülkesi dolu olmalıdır.

## 6. Çalışan modülü

**Ö-5 şirketi alır.** Yeni çalışanın hesabı ve koltuğu yoktur; istekteki `LegalEntityId` gönderilir.

`GET /api/internal/tenants/{tenantId}/time-zone?legalEntityId={id}` [öneri], `X-Internal-Api-Key`:

- 200: `{ "tenantId", "legalEntityId", "timeZoneId": "Europe/Madrid", "source": "legal-entity" }`. `source`: `legal-entity`, `tenant-setting`, `tenant-default`, `utc-fallback`.
- Şirketin satırı ya da değeri yok: 200, kiracının saati, `source` bunu söyler. **Bilinmeyen şirket için 404 yoktur**; Platform şirketi tanımaz. Şirketin varlığını İK servisi zaten MDM'ye sorar.
- Okunamadı ya da yazılı değer tanınmıyor: **503**. Bilinmeyen kiracı 404, anahtarsız 401.

İK servisi 503'ü "okunamadı" sayar: taslak kaydedilir, denetim "hazır değil" der, gönderim 503 alır.

### MOD-0251'de değişecek cümleler (sürüm 9, tam metin)

> Yalnız buradadır. **Paket dosyasına dokunulmadı:** DL-1 onaylı sürüm 8 (`200ee8f0…`) ile koşuyor. Satır numaraları o sürümündür.

Satır 241, Ö-5:
> | Ö-5 | Platform saat dilimi | Saat dilimi `WorkingHoursProvider` içinde çözülüyor; servisler arası uç yok | Şirketi alan okuma ucu, takvimle aynı çözüm sırasıyla (şirket, kiracı ayarı, kiracı varsayılanı, UTC); yanıt kaynağı söyler, okunamazsa 503 | DL-3 (kabul), DL-4, DL-5, DL-6 | 1,5–2,5 saat |

Satır 288:
> | Şirketin saat dilimi (girilmemişse kiracınınki) | Platform | Form denetimi, gönderim, karar anı, gün başı | Servisler arası iç anahtar; istekteki ya da istihdamdaki `LegalEntityId` gönderilir | Hayır: Ö-5 |

Satır 321–322:
> 7. **Gün.** Tarihler gün olarak tutulur; "bugün", istekteki ya da istihdam kaydındaki **şirketin** saat dilimiyle bulunur; şirkete saat dilimi girilmemişse kiracınınki kullanılır (K16, değişti). Şirket seçilmemişse gün denetimi yapılmaz ve istek "hazır değil"dir; şirket değişince denetim yinelenir. Form denetimi, gönderim, karar anı ve gün başı işi aynı kodu ve aynı saat dilimini kullanır; sunucunun, tarayıcının ya da formu dolduran kişinin günü kullanılmaz.

Satır 664, AC-41:
> - [ ] AC-41 (zorunlu) — [DL-6] Verildi: saat dilimi UTC olan kiracıda biri İstanbul, biri Madrid saat dilimli iki şirket; her birinde 1 Şubat başlangıçlı bir çalışan. Yapıldı: iş 31 Ocak 20:59, 21:01, 22:59 ve 23:01 UTC'de koşar. Beklenen: İstanbul'daki 20:59'da bekliyor, 21:01'de aktif; Madrid'deki 22:59'da bekliyor, 23:01'de aktif.

Satır 691, AC-68:
> - [ ] AC-68 (zorunlu) — [DL-3] Verildi: saat dilimi UTC olan kiracıda İstanbul ve Madrid saat dilimli iki şirket, saat 31 Ocak 21:30 UTC (İstanbul'da 1 Şubat, Madrid'de 31 Ocak). Yapıldı: her şirket için doğum tarihi 31 Ocak, sonra 1 Şubat; sözleşme bitişi 31 Ocak, sonra 1 Şubat girilir (başlangıç ocak ayında). Beklenen: İstanbul şirketinde doğum tarihinin ilki geçer, ikincisi reddedilir; bitişin ilki reddedilir, ikincisi geçer. Madrid şirketinde doğum tarihinin ikisi de reddedilir, bitişin ikisi de geçer. Aynı taslakta şirket değiştirilince sonuç yeni şirkete göre değişir. Saat dilimi okunamazsa taslak kaydedilir, denetim "hazır değil" der. Gönderim ve karar anı AC-81'de ölçülür.

Satır 704, AC-81: "AC-68'in kiracısı, saati ve tarih değerleri" → **"AC-68'in kiracısı, iki şirketi, saati ve tarih değerleri"**. Kalanı aynı.

Satır 762, sabotaj:
> | Gün başı ve gün sınırı | Şirketin saat dilimi yerine ayrı koşularda kiracınınkini ve UTC'yi kullan | AC-41, AC-68, AC-81 |

Satır 785: "kiracı saat dilimini (Ö-5)" → **"şirketin saat dilimini (Ö-5)"**. Satır 870: "kiracı saat dilimi istemcisi" → **"şirket saat dilimi istemcisi"**.

Satır 1200:
> | K-9 gün sınırı | Süreç K16 "kiracı saat dilimi" demişti; sahip 2026-12-25'te şirketin saat dilimini istedi (girilmemişse kiracınınki) |

Satır 319, 539, 865 ve 1121 yalnız "saat dilimi" dediği için değişmez.

**Not.** AC-41 ve AC-68'de kiracı bilerek UTC'dir; İstanbul olsaydı "kiracınınkini kullan" sabotajı İstanbul satırında yeşil kalırdı.
**Geçiş.** DL-1 ve DL-2 bu cümlelere dayanmaz. DL-3'ün gün denetimi sürüm 9'u bekler; formun kalanı beklemez.

## 7. Paketler ve dilimler

| Parça | Paket | Durum |
|---|---|---|
| Ayar, ekran, zaman yazma kuralları (D1, D3) | MOD-0280-FU01, **DL-11** | Yeni sürüm yazıldı; önceki sahip onayı `ef626ee5` içindir, yenisi inceleme ve onay bekler |
| Sağlayıcı, Ö-5'e şirket (D2, D4) | MOD-0024 | Ek taslağı: `o11-mod-0024-addendum.md` |
| Çalışan | MOD-0251 sürüm 9 | Metin bölüm 6'da; DL-1 bitince pakete işlenir |
| Ülke ve para birimi listesi (D0) | Paket gerekmez; canlıda veri girişi | Bölüm 9; yükleyici ayarı doğrulanmayı bekler |
| İzin | MOD-0280-FU02 (K-9) | 10 Ocak'ta yok; koddan önce işlenir |
| MOD-0220 | — | **Gerekmez** |

Belge, inceleme ve onay süreleri saatlerde yoktur.

### 10 Ocak için

Kökler: `P/` = `services/Diten.Platform/src/`, `A/` = `P/Diten.Platform.Application/Features/`, `W/` = `frontend/Diten.Web/`.

| Dilim | Dosyalar | Bağımlı | Saat |
|---|---|---|---|
| **D0** `BY`, `UZ`, `BYN`, `UZS` | Dosya yok; veri girişi (bölüm 9) | Canlıda yükleyicinin kapalı olması | 0 (kod) |
| **D1** Ayar, uç, ekran | `P/Diten.Platform.Domain/Entities/TimeEntry/TimeEntrySettings.cs`; `A/TimeEntry/`: `TimeEntryModels.cs`, yeni komut, doğrulayıcı ve işleyici, `Services/WorkCategoryMapping.cs`; `P/Diten.Platform.API/Controllers/TimeEntryController.cs`; `W/wwwroot/assets/js/TimeEntry/Settings/index.js`, `W/Views/TimeEntry/Settings/` (`Index`, `_IndexL10n`), 7 `SettingsIndex` resx, `J/core.js` | — | 2–3 |
| **D2** Sağlayıcı | `A/WorkingHours/WorkingHoursProvider.cs`, `IWorkingHoursProvider.cs`, ortak sınıf; `ILegalEntityTimeSettingRepository` ve uygulamasına çoklu okuma; `A/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs` ve saatli plan komutu (503) | D1 | 2–3 |
| **D3** Zaman yazma kuralları | `A/TimeEntry/`: `Services/TimesheetWeekReader.cs`, `TimerDraftWriter.cs`, `TimerService.cs`, yazan işleyiciler (kaydet, gönder, düzelt, kabul et, yeniden aç, sayaç başlat, geri al); `J/core.js`, `W/Views/TimeEntry/_IndexL10n.cshtml`, 7 `TimeEntryIndex` resx | D2 | 1–1,5 |
| **D4** Ö-5'e şirket | Ö-5'in ucu, sorgusu, testleri (yalnız fark) | D2 | 0,5–1 |
| **Toplam** | | | **5,5–8,5** |

`J/` = `W/wwwroot/assets/js/TimeEntry/`. D1–D4 **tek elde, arka arkaya** yazılır. Çıkış: önce Platform, sonra Web; ardından şirketlerin değerleri girilir.

| Ölçüt | Bozma testi (her biri tek başına → kırmızı) |
|---|---|
| **D1-1** `Europe/Madrid` kaydedilir, yeniden okunur; `null` değeri kaldırır | Yanıta alan konmaz |
| **D1-2** Tanınmayan ve IANA olmayan değer 400 | IANA denetimi kaldırılır |
| **D1-3** Eski satır (alan yok) okunur, sayacı değişmez | Alan zorunlu yapılır |
| **D1-4** Sayacı açık şirkette saat dilimi değişince sayaç ayarı, zamanı ve nedeni aynı kalır, çalışan sayaç kapanmaz | Yeni uç sayaç komutuna bağlanır |
| **D1-9** Satırı ilk kez saat dilimi açınca sayacın değişim tarihi yanıtta boştur, ekranda "hiç" yazar | Depodaki değer olduğu gibi döndürülür (0001 yılı) |
| **D1-5** Sayaç anahtarı değişince saat dilimi kalır | Anahtar komutu satırı baştan kurar |
| **D1-6** İzni olmayan 403; başka kiracının satırı görünmez ve değişmez; eski sürüm 409 | İzin, kiracı süzgeci ve sürüm koşulu ayrı koşularda kaldırılır |
| **D1-7** Denetim kaydında kişi, şirket, eski ve yeni değer var | Yanıttan eski değer çıkarılır |
| **D1-8** Ekranda 7 dil tam; boş değer "Kiracının saati" | Bir dilden anahtar silinir |
| **D2-1…D2-8** | Ölçütler, bozma testleri ve "kiracı UTC olmalı" şartı yalnız ektedir: `o11-mod-0024-addendum.md` |
| **D3-1** "Okunamadı"da kaydetme, gönderme, düzeltme, kabul, yeniden açma, sayaç başlatma ve geri alma 503; hiçbir şey yazılmaz. Çalışan başka sayaç 503'ten sonra da çalışır | Denetim her işleyiciden tek tek kaldırılır (yedi koşu); saat çözme, kapatmanın arkasına alınır; koltuk ya da ayar okuma hatası "sayaç kapalı" sayılır |
| **D3-7** "Okunamadı"da geri çekme, taslak silme ve onaylayanın görünümü çalışır | Hafta okuyucusu hata fırlatır |
| **D3-2** Sayaç durur, sayaç anları **silinmez**, taslak sonraki kayıtta tamamlanır | "Okunamadı" "hafta yazılamaz" sayılır |
| **D3-3** Sayfa haftayı kilitli gösterir ve nedenini 7 dilde yazar | `core.js` eşlemesi silinir |
| **D3-4** Batıya geçişten sonra değişmeyen satırla hafta kaydedilir; aynı güne yeni ya da değişen satır 400 | Muafiyet kaldırılır; muafiyet bütün satırlara açılır |
| **D3-5** Düzenleme penceresi kişinin haftasıyla kayar | Pencere kiracı saatiyle hesaplanır |
| **D3-6** Açık sayaç başladığı dilimin gece yarısında kapanır; koltuk ya da ayar değişince eski parçanın günü ve dilimi aynı kalır | Sayaç güncel dilimle kapatılır |
| **D4-1, D4-2** | Yalnız ektedir |

### Sonraya kalan

| Dilim | Ne | En geç | Kabul → bozma testi | Saat |
|---|---|---|---|---|
| **D5** Tatil ülkesi | Bölüm 5 | **Mart 2027 başından önce** | İspanya çalışanına ES tatili düşer, TR düşmez → ülke kiracıdan alınır, kırılır. ES takvimi yokken cumartesi tatildir ve işaretlidir → geri düşüş kaldırılır, kırılır | 2–3,5 |
| **D6** Kiracı kaydında saat dilimi zorunlu (MOD-0009-FU02, FU03 eki) | Kayıtta zorunlu; kayıt ve iki güncellemede IANA denetimi. Var olan UTC kiracı kendiliğinden değişmez | İkinci kiracıdan önce | Boş ve tanınmayan değer 400 → kural kaldırılır, kırılır | 1,5–2,5 |
| **D7** Hatırlatma | Pazartesi 09.00 kişinin şirketinde; "okunamadı"da o tur atlanır | Hatırlatma açılmadan önce | Madrid'e 09.00'dan önce gitmez, bir kez gider → kiracı saati kullanılır, kırılır | 1–2 |
| **D8** Üç UTC günü | Bekleyen davet listesi ve sayısı, hızlı görev | Ocak sonu | Taşkent 02.00'de dünkü davet görünmez, liste ve sayı aynıdır → biri UTC'ye döner, kırılır | 1–1,5 |
| **D9** Yaz saati | Tekrarlayan toplantı ve görev yerel saatte kalır | **28 Mart 2027** | Madrid 09.00 serisi nisanda 09.00'dır → UTC çapası geri konur, kırılır | 3–5 |
| **Toplam** | | | | **8,5–14,5** |

Tatil verisinin girişi ve var olan serilerin göçü saatlerde yoktur.

## 8. Dosya çakışması ve sıra

| İş | Durum |
|---|---|
| Zaman DL-8 (K0–K3) | `J/core.js`, `_IndexL10n.cshtml`, `TimeEntryIndex` resx ve `TimeEntryModels.cs` **ortak**. D1–D3 ile DL-8 yan yana yazılmaz; önce DL-11, sonra K0. K3 işleyicisi D2'nin sonucunu kullanır, K3-2'nin metni düzeltildi |
| Çalışan DL-1 | Kod çakışması görülmedi; paket dosyası bekletilir |
| Çalışan DL-3 | Ö-5'in sözleşmesi (bölüm 6) yazımdan (28 Aralık) önce sabit olmalı |
| Ö-5 | Aynı sınıf; D2 ve D4 ile aynı elde yazılır |
| S28 (Toplantı) | Ortak dosya yalnız `DependencyInjection.cs` (tek satır). D8 ve D9, S28'den sonra |
| MOD-0220-FU01, MOD-0033-FU05 | Çakışma yok; bu yol MDM'ye ve servis kimliğine dokunmaz |

## 9. Canlıya girilecek değerler

### Saat dilimleri

Sahip girer: Zaman Kaydı Ayarları → şirket → Saat dilimi. **08.00–21.00 İstanbul arasında** girilsin; o saatlerde beş ülkede de aynı gündür.

| Şirket | Değer |
|---|---|
| Türkiye | `Europe/Istanbul` |
| İspanya | `Europe/Madrid` (yalnız Kanarya'da ise `Atlantic/Canary`) |
| Polonya | `Europe/Warsaw` |
| Belarus | `Europe/Minsk` |
| Özbekistan | `Asia/Tashkent` |

Önce kiracının kendi saat dilimi (`Europe/Istanbul`) ve ülkesi (`TR`) dolu mu, bakılır. Her çalışanın asıl koltuğu doğru şirketin biriminde olmalıdır; saat oradan bulunur.

**Saat dilimi işi yetişmezse** kiracı İstanbul'da kalır: Türkiye ve Belarus doğru; İspanya ve Polonya 2 saat ileri, Özbekistan 2 saat geri sayılır (kış).

### D0: iki ülke ve iki para birimi

Şirket kartında ülke ve para birimi bu listelerden seçilir. Önce dört değerin canlıda olup olmadığına bakılır.

| Liste (`set_code`) | Kod | Görünen ad (tohumdaki gibi İngilizce) |
|---|---|---|
| `country` | `BY` | Belarus |
| `country` | `UZ` | Uzbekistan |
| `base-currency` | `BYN` | Belarusian Ruble |
| `base-currency` | `UZS` | Uzbekistani Som |

- **Ekran:** Referans Veri (`/Platform/ReferenceData`) → liste → taslak sihirbazı → yayın inceleme sayfası. Her liste ayrı yayımlanır.
- **Kiracı:** değerler `BusinessReferenceData:CatalogLoad:TenantId` ile tanımlı **referans kiracıda** oturum açılarak girilir; şirket ekranı yalnız oradan okur. Başka kiracıda girilen değer görünmez.
- **Alanlar:** kod ve görünen ad zorunlu; açıklama isteğe bağlı; "etkin" işaretli; sıra numarası listenin sonundan devam eder.
- **İzinler** (`Platform.BusinessReferenceData.` ile başlar): `Read`, `Version.Create`, `Version.Update`, `Version.Validate`, `Version.Submit`, `Version.Approve`, `Version.Publish`; dosyayla yüklemede ayrıca `Import.Preview`, `Import.Commit`.
- **İki kişi gerekir:** gönderen kendi sürümünü onaylayamaz (`sod_submitter_cannot_approve`).

**Tuzak 1: taslak boş açılır.** Yeni sürüm bütün listenin yerine geçer. "Yayındakinden oluştur" yalnız kaynağın kimliğini yazar, **değerleri kopyalamaz** (`CreateBusinessReferenceDataVersionCommandHandler`). Yalnız iki satır girilip yayımlanırsa öteki bütün ülkeler ya da para birimleri düşer. Yayındaki liste **eksiksiz** dosyaya alınır (CSV, XLSX ya da JSON), yeni satırlar eklenir, tamamı yüklenir; yayından önce satır sayısı eski sayı + 2 mi, bakılır.

**Tuzak 2: yeniden başlatma siler.** Yükleyici, tohumun sürümünü yalnız **hâlâ yayındaysa** "zaten yüklü" sayar (`BusinessReferenceDataCatalogLoaderService.cs:324-335`). Ekrandan yeni sürüm yayımlanınca tohumun sürümü yayından düşer; Platform yeniden başlayınca tohum yeniden yayımlanır ve elle eklenenler kaybolur. Açık taslak da ezilir. Tohumu değiştirmemek bunu önlemez. Yükleyicinin kod varsayılanı kapalıdır (`CatalogLoad:Enabled`); **canlıdaki değer bilinmiyor.**

- Kapalıysa: giriş kalıcıdır.
- Açıksa: **bu haliyle girilmez.** Ya canlıda yükleyici kapatılır (kod yok; öteki tohum listeleri de artık kendiliğinden yüklenmez) ya da değerler tohuma da alınır (F-3 ve F-13 koşullarıyla, 0,5–0,75 saat). Öneri: kapatmak. Karar sahibindir.

**Kabul:** iki listede eski değerlerin hepsi ve yeni ikişer değer şirket kartında görünür; Platform bir kez yeniden başlatıldıktan **sonra** da görünür.

### Riskler

(1) Üç paket metni onay ister; planda boş saat yoktur. Süre yetmezse önce Zaman K4–K9 iner (sahip kararı). (2) Değerler girilmezse hiçbir şey değişmez. (3) BL-628'e göre SAP saat dilimini tesis ve adres, Oracle konum ve tüzel kişilik düzeyinde tutar; tek şirketin iki dilimde çalışanı olursa (Madrid ve Kanarya) şirket düzeyi yetmez.

## 10. İnceleme bulgularının sonucu

Her bulgu önce kodda ya da paket metninde doğrulandı.

| Bulgu | Sonuç |
|---|---|
| F-1 | Kabul; sahip kararıyla tek tasarım oldu |
| F-2 | Kabul; ret gerekçesi düzeltildi (bölüm 1) |
| F-3 | Kabul; kod doğruluyor. D0 artık veri girişi (F-13) |
| F-4 | Kabul, **daha sıkı uygulandı:** inceleme ekranların kiracı saatiyle sürmesini öneriyordu; burada hafta sayfası kilitli açılır, takvim 503 verir |
| F-5 | **Büyük ölçüde kabul.** Paketteki 13 satır doğru, bir satır daha bulundu (1597). **Katılmadığım yer:** satır 1735'teki e-posta günü kiracı saatinde kalmaz; `TimeEntryNotifier.ApproverDayKey` haftanın kendi dilimini kullanır. Satır 1719 (hatırlatma) kiracı saatinde kalır |
| F-6 | Kabul; muafiyet D3-4'te, giriş saati bölüm 9'da |
| F-7 | Kabul; her ölçütün bozma testi var. Hafta sınırı D2-2, pencere D3-5, şirket değişikliği D3-6 |
| F-8 | Kabul; bölüm 5 |
| F-9 | Kabul; bölüm 4 |
| F-10 | Kabul; liste tarayıcıdan geldiği için test değişmez |
| F-11 | Düştü; gönderici yolu seçilmedi |
| F-12 | Kabul; D5'in kuralı oldu |
| F-13 | Karar işlendi: tohum değişmez, dört değer ekrandan girilir. **Katılmadığım yer:** tohum değişmese de yükleyici açıksa elle eklenen değer yeniden başlatmada düşer (bölüm 9) |
| F-14 | Kabul; D2 ve D4 ölçütleri yalnız ekte |
| F-21 | Kabul; kod doğruluyor. Bölüm 2, D3-1; paket §5.6, CZ-7, T-51 |
| F-22 | Kabul; D3-7; paket §5.6, CZ-7, T-51 |
| F-23 | Kabul; bilinen sınır. Paket §5.6 ve §20 |
| F-24 | Kabul; D1-9; paket §5.6, CZ-3, T-50 |
| F-25 | Kabul; hatırlatma paketin açık sorular listesinden çıktı |

Saat farkı: ilk inceleme D0 dahil 4,75–7,5 saat demişti; D3 (F-4 ve F-6'nın kodu) 1–1,5 saat ekledi, D0'ın 0,25–0,5 saati düştü.

## Doğrulanamayanlar

- Canlıdaki kiracının saat dilimi ve ülkesi, var olan takvimler, ülke ve para birimi listelerinin bugünkü içeriği.
- Canlıda tohum yükleyicisinin açık olup olmadığı ve referans kiracının kimliği. D0 buna bağlıdır.
- Canlı sunucuda IANA verisi ve `HasIanaId`'nin orada verdiği cevap; D1-2 bunu Linux'ta da ölçmeli.
- Tatil tarihleri ve tatil sağlayıcısının Özbekistan desteği.
