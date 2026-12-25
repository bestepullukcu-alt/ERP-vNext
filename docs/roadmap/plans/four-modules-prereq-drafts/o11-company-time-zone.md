# Ö-11. Şirket başına saat dilimi ve tatil ülkesi

> **TASLAK, onay değil.** Kod izni vermez. Hazırlık tarihi: 2026-12-25. Kod dayanağı: `origin/main` `0f618ddb9`. Kod ve belgeler okundu, hiçbir şey çalıştırılmadı.
> Saatler ajan süresidir ve **tahmindir**; inceleme payı içinde değildir. **[öneri]** yazan adlar kesin değildir. Bağımsız inceleme yapılmadı.
> Çalışan paketi satırları: sürüm 8, `200ee8f0…` (`feature/hcm/mod-0251-dl1-r2`).

## Kısa cevap

- **Ne:** Kiracı İstanbul'a ayarlıyken Madrid'deki çalışanın günü 22:00'de biter, Taşkent'teki çalışanın günü 02:00'de başlar (ocak ayı saatleri).
- **Nasıl:** Şirket kaydına isteğe bağlı saat dilimi konur. MDM bunu birkaç dakikada bir Platform'a yollar, Platform kendi kopyasından okur.
- **10 Ocak için şart olan:** D1–D4, **8,75–13,5 saat**. Bütün iş **16,75–27 saat**.
- **Tatil ülkesi (D5)** ayrı dilimdir: kodu küçük, ama dört ülkenin 2027 takvimi girilmeden açılırsa **hafta sonları da çalışma günü olur**.
- **En büyük belirsizlik saat değil, onaydır:** dört pakette yeni sürüm ya da ek gerekir (bölüm 7).

---

## 1. Şirkete alan

**Alan** [öneri]: `LegalEntity.TimeZoneId`, `string?`, en çok 64 karakter. Boşsa kiracınınki geçerlidir.

| Yer | Değişen |
|---|---|
| Varlık, sözleşme | `LegalEntity.cs`; `LegalEntityModels.cs` içinde `LegalEntityWriteRequest`, `LegalEntityDetailDto`, `ApplyEditableFields`, `ToDetailDto`. Yazma isteğinde sona, `= null` ile eklenir |
| `lookup-validation` | **Değişmez.** Platform'un beklediği dar sözleşmedir; saat dilimi başka yoldan gider (bölüm 2) |
| Doğrulama | `LegalEntityWriteRequestValidator.cs`: doluysa sunucu tanımalı (`TryFindSystemTimeZoneById`) **ve** kimlik IANA olmalı (`HasIanaId`). `Turkey Standard Time` ve `UTC+3` reddedilir |
| Kalıcılık | `LegalEntityRepository.UpdateEditableFieldsAsync` tek tek `$set` yazar. Alan buraya eklenmezse **kayıt başarılı görünür, değer yazılmaz** |
| Ekran | `Wizard.cshtml` 2. adım, ülkenin yanında aranabilir liste; `wizard.js` (doldurma, gönderme, özet); `details.js` ve iki dil köprüsü |
| Liste kaynağı | `api/lookups/timezones` yalnız platform yöneticisine açık. `TenantReferenceLookupsController`'a `timezones` ucu eklenir; bugün bilerek yalnız ülke ve para birimi var. Web'de `platform-lookups/{key}` yolu hazır |
| 7 dil | Etiket, yer tutucu, "boşsa kiracının saati" ipucu, hata metni: `LegalEntitiesIndex.{7}.resx` |

**Düzenlenebilir alan listesi: evet, etkilenir.** MOD-0220 §21.2 "tam olarak 25 alan" diye onaylı; 26 olur, yani paket sürümü gerekir.
`LegalEntityUpdateContractTests` aynı listeyi sırasıyla tutar ve bilerek kırılır.

**Onay akışı: hayır.** Yeni kayıt bugün hep `APPROVED` yazılır, düzenleme `ApprovalStatus`'a dokunmaz. Saat dilimi değişikliği onaya gitmez; sürüm denetimi (409) geçerlidir. Doluluk puanına girmez.

**Eski kayıtlar.** Göç yok; alan boş okunur, kiracının saati sürer. Güncelleme bütün alanları gönderir: alanı bilmeyen bir istemci dolu değeri **boşaltır**. Depoda bu ucu çağıran tek ekran sihirbaz göründü; dış istemci doğrulanamadı.

**Ülkeden öneri.** Olabilir, ama yalnız görünen bir ipucu olarak; seçimi kişi yapar, sunucu hiçbir zaman ülkeden doldurmaz. İspanya'da iki dilim var: `Europe/Madrid` ve `Atlantic/Canary`.
İlk dilimde öneri yok, yalnız aranabilir liste. CRM'deki `CountryTimeZones.cs` başkentin saatini sessizce kullanır; ön sipariş belgesi içindir, buraya **taşınmaz**.

**Bulgu: ülke listesinde Belarus ve Özbekistan yok.** Sihirbazın ülke listesi `legal-entity-reference.json` tohumundan gelir; `TR`, `ES`, `PL` var, **`BY` ve `UZ` yok**.
Canlıda elle eklenmiş olabilir, doğrulanamadı. Eklenmediyse bu iki şirket ekrandan **açılamaz**. Platform'un kendi ülke listesinde beşi de var.

## 2. Platform şirketin saatini nasıl okur

**Kullanıcının belirteciyle canlı okuma olmaz.** MDM'nin bütün şirket uçları `mdm.legal-entities.read` ister. Sıradan çalışanda bu izin beklenmez; 403 alır ve sessizce kiracı saatine düşer. Arka plan işinde ise belirteç yoktur.

| Yol | Artısı | Eksisi |
|---|---|---|
| **A. MDM yollar, Platform kopyadan okur (öneri)** | Arka planda da çalışır; MDM kapalıyken takvim durmaz; istek başına ağ çağrısı yok | Değişiklik birkaç dakika gecikir; kopya tutulur |
| B. Servis kimliğiyle okuma | Kopya yok | MOD-0033-FU05 planda 4 Ocak'ta gelir ve yalnız **şirket adı** için onaylı; MDM'de iç uç, Platform'da istemci yok |
| C. Alanı Platform'da tutmak | En az kod | Şirket bilgisi iki yerde yaşar; BL-628'e aykırı |

**A'nın kuralı** [öneri]

- MDM'de tek arka plan göndericisi: açılışta ve 5 dakikada bir, her kiracının silinmemiş şirketlerini yollar: `legalEntityId`, `countryCode`, `timeZoneId`, `version`. Kaydetme kodlarına dokunulmaz, kaçan gönderim sonrakinde kapanır.
- Platform ucu: `POST /api/internal/legal-entity-clocks/snapshot`, `X-Internal-Api-Key`, istek başına en çok 200 satır. Anahtar ve adres MDM'de denetim iletimi için zaten var. Gateway'e açılmaz.
- Kopya: `(TenantId, LegalEntityId)` tekil. Küçük sürüm büyüğün üstüne yazmaz. Kiracı bilinmiyorsa 404. Ad, vergi no ve adres **gönderilmez**.
- Güven sınırı: ortak iç anahtarı taşıyan servis her kiracının satırını yazabilir. Denetim iletimindeki güvenin aynısıdır; güvenlik incelemesine girer.

**`WorkingHoursProvider` içinde**

- Sıra: **kişinin şirketi → kiracı ayarı → kiracı varsayılanı → UTC**. Kural Ö-5 ile aynı ortak sınıfta durur.
- Kişinin şirketi: asıl koltuk → pozisyon → birim → `LegalEntityId` (birimde zorunlu alan). Koltuğu olmayan kişi kiracının saatini alır.
- Bugün kiracının ülkesi boşsa şirket hiç aranmıyor (`ResolveCalendarScopeAsync` hemen `null` döner). Şirketi bulma ülkeden **ayrılmalı**; yoksa ülkesi boş kiracıda saat dilimi çalışmaz.
- Çoklu okumada bugün tek saat dilimi herkese dağıtılıyor; kişi başına çözülür.

| Soru | Cevap |
|---|---|
| İstek sayısı | MDM'ye 0. Tek kişide +1 Mongo okuması; çok kişide toplam +1 (`In` sorgusu) |
| Önbellek | Yok. Kopyanın kendisi yeter; ikinci katman bayat değer riskidir |
| MDM kapalı | Son kopya kullanılır, davranış değişmez |
| Kopyada satır yok ya da sunucu dilimi tanımıyor | Kiracının saati ve uyarı günlüğü. Takvim hiç hata vermez kuralı korunur |

**Kullanıcı belirteci olmayan işler.** Platform'daki 12 iş sınıfı tek tek arandı; `IWorkingHoursProvider`'a ulaşan ikisidir:

| İş | Bugün | Bu işten sonra |
|---|---|---|
| `TimerMidnightCloseJob` | Gece yarısını kaydın **kendi** `TimeZoneId`'siyle bulur; mesai dışı dakikayı sağlayıcıdan alır | Kopyadan okur, kod değişmez |
| `TimesheetReminderJob` | "Pazartesi 09:00" kiracının saatiyle (`Guid.Empty` sorar), iş günü kişiyle | D7'ye kadar kiracı saati; sonra kişi başına |
| `TaskRecurrenceSweepJob`, `MeetingSeriesSweepJob` | Sağlayıcıyı kullanmaz, UTC çapasıyla sayar | Değişmez; yaz saati sorunu bölüm 4'te |
| `TaskDueSoonSweepJob`, `TimesheetDecisionSweepJob`, `WorkflowEscalationSweepJob`, `WorkflowStartRecoverySweepJob`, `EmailDispatchJob`, `EmailDispatchSweepJob`, `ESignatureRequestExpirySweepJob`, `HolidayAutoFetchJob` | Sağlayıcıyı kullanmaz | Etkilenmez |

## 3. Tatil

**Bugün.** `LoadAsync` önce ülke takvimini, sonra **aynı ülke koduyla** en özel tek ek takvimi okur (birim > şirket > kiracı). Ülke, kiracının ülkesidir.

**Şirkete özel takvim bunu çözüyor mu? Yarım.** İspanya şirketi için `TR` koduyla takvim açılırsa İspanya tatilleri **eklenir**, Türkiye tatilleri ise **kalkmaz**.
Kaldırmak için her Türkiye tatiline "çalışma günü" satırı yazılır (hafta sonuna denk gelene yazılmaz; hafta sonunu da çalışma gününe çevirir). Kod istemeyen geçici çözüm budur; saat dilimini çözmez.

**Şirketin ülkesiyle okununca (D5)**

| Ne olur | Sonuç |
|---|---|
| İspanya'daki kişi `ES` takvimini alır | Türkiye tatili düşmez, İspanya tatili gelir |
| `TR` koduyla girilmiş şirket ve birim takvimleri | Türkiye dışı şirketlerde artık **bulunmaz**; yeni ülke koduyla yeniden girilir |
| Kiracının tamamı için girilmiş kapanış günleri | Yalnız kiracının ülkesindeki şirketlerde geçerli kalır; öteki ülkelere ayrıca girilir |
| O yılın ülke takvimi yok ya da taslak | Motor "bilinmiyor" der, sağlayıcı günü **çalışma günü** sayar: **cumartesi ve pazar da hedefli gün olur**. Zaman Çizelgesi uyarı gösterir |

**Bu yüzden D5'in ön koşulu veridir:** ES, PL, BY ve UZ için 2027 ülke takvimi etkin olmalı. Otomatik çekme yalnız **var olan etkin** takvimi tazeler, yenisini açmaz. Sağlayıcının Özbekistan'ı destekleyip desteklemediği doğrulanamadı; elle giriş planlanır.
Bölgesel tatiller (İspanya'nın özerk bölgeleri) ülke takviminde ayrılmaz; birime özel takvimle girilir.

**Neden 10 Ocak'a şart değil.** Genel bilgiye göre (kaynakla doğrulanmadı) 10 Ocak'tan sonra ülke çapındaki ilk farklı tatiller mart ayındadır. 6 Ocak (ES, PL) ve 7 Ocak (BY) aynı haftada **geriye dönük** girilirse yanlış görünür. Takvim sahibi tarihleri doğrulamalı.

## 4. Etkilenen kullanımlar

| Kullanım | Saat dilimi gelince | Ek kod |
|---|---|---|
| Zaman Çizelgesi: "bugün", gelecek gün reddi, düzenleme penceresi | Kişinin şirketine göre | Yok; `TimesheetWeekReader` sonucu kullanır |
| Onaylayanın gördüğü hafta | **Çalışanın** şirketine göre, onaylayanınkine değil | Yok; `week.UserId` ile sorulur |
| Sayaç: gün ve gece yarısı kesmesi | Yeni kayıt şirketin diliminde açılır | Yok |
| Takvim, görev planı, mesai penceresi | 09:00–18:00 şirketin yerel saatidir | Yok |
| Haftalık hatırlatma | Kiracı saatinde kalır | D7 |
| Toplantı: saatler | Kesin andır, kaymaz | Yok |
| Toplantı: bekleyen davet süzgeci | UTC gününe bakar | D8 |

**Kiracı saatini doğrudan okuyan başka Platform kodu görülmedi;** kiracı ayar ekranları dışında tek okuyan `WorkingHoursProvider`. **Sabit UTC günü kullanan üç yer var:**

1. `MeetingWorkItemProvider.cs:77`: davet listesi.
2. `GetMyWorkCalendarHandler.cs:167`: bekleyen davet sayısı. İlkiyle **birlikte** değişmeli; aynı kuralı paylaşırlar.
3. `WorkCenterNext/quick-create.js:73`: hızlı görevin varsayılan son günü. Taşkent'te 05:00'ten önce dünü yazar.

**Yaz saati (ayrı bulgu).** Tekrarlayan toplantı ve görev, UTC çapasına gün ekler (`MeetingSeriesSchedule`, `TaskRecurrenceSchedule`). Madrid'de kışın 09:00'a kurulan seri yazın **10:00** olur. Türkiye'de yaz saati olmadığı için bugüne dek görünmedi.
İspanya ve Polonya için 28 Mart 2027'den önce düzeltilmeli (D9).

**Başka servisler (bu işin dışında):** Talep Planlama kiracının saatini kullanır; CRM ön siparişi kendi ülke tablosunu. BL-628 tüketicisi olarak ayrı iş kalırlar.

**Kayıtlı hafta kuralı** [öneri]

- Kayıtlı satırların günü, `TimesheetWeek.TimeZoneId` ve sayaç kaydının dilimi **yeniden yazılmaz**. Yeni düzeltme sürümü yeni dilimi alır.
- Açık sayaç, başladığı dilimin gece yarısında kapanır.
- Planlı görevin saati kaymaz; yeni mesaiye uymuyorsa bugünkü "mesai dışı" uyarısı çıkar.

**Şirket değiştiren kişi.** Asıl koltuk değiştiği anda yeni şirketin saati geçerlidir; hafta bölünmez. **Bilinen sınır:** geçmiş haftanın tatil ve hedefi saklanmaz, her açılışta **bugünkü** koltukla hesaplanır.
D5'ten sonra İspanya'ya geçen kişinin eski Türkiye haftaları İspanya tatilleriyle görünür. Yazılan süre değişmez. Kalıcı çözüm (haftaya tatil ve hedef kopyası) ayrı iştir, saati burada yok.

## 5. Çalışan modülü

**Ö-5 ucu şirketi almalı.** Yeni çalışanın hesabı ve koltuğu yoktur; kişiden şirkete gidilemez. İstekteki `LegalEntityId` gönderilir.

`GET /api/internal/tenants/{tenantId}/time-zone?legalEntityId={id}` [öneri], `X-Internal-Api-Key` ile:

- 200: `{ "tenantId", "legalEntityId", "timeZoneId": "Europe/Madrid", "source": "legal-entity" }`. `source`: `legal-entity`, `setting`, `default`, `utc-fallback`.
- Şirket var, alanı boş: 200 ve kiracının saati. `legalEntityId` verilmezse yalnız kiracının saati.
- Şirket kopyada yok: **404** `legal_entity_clock_unknown`. Kiracı saatine sessizce düşmez; yeni şirkette gönderim beklenir (en çok 5 dakika).
- Şirketin değeri bu sunucuda tanınmıyor ya da kopya okunamıyor: 503.
- Askıdaki kiracı 200, silinmiş ya da bilinmeyen kiracı 404, anahtarsız 401 (Ö-5 taslağındaki gibi).

İK servisi 404 ve 503'ü "okunamadı" sayar: taslak kaydedilir, denetim "hazır değil" der, gönderim 503 alır. Şirket seçilmeden tarih denetimi yapılmaz; şirket değişince yeniden yapılır. Gün başı işi her istihdamı **kendi** şirketinin gününe göre açar.

### MOD-0251'de değişecek cümleler (sürüm 9 taslağı, tam metin)

Satır 241, Ö-5:
> | Ö-5 | Platform saat dilimi | Saat dilimi `WorkingHoursProvider` içinde çözülüyor; servisler arası uç yok | Şirketi alan okuma ucu, takvimle aynı çözüm sırasıyla (şirket, kiracı ayarı, kiracı varsayılanı, UTC); bilinmeyen şirkette 404 | DL-3 (kabul), DL-4, DL-5, DL-6 | 1,5–2,5 saat |

Satır 288:
> | Şirketin saat dilimi (boşsa kiracınınki) | Platform | Form denetimi, gönderim, karar anı, gün başı | Servisler arası iç anahtar; istekteki ya da istihdamdaki `LegalEntityId` gönderilir | Hayır: Ö-5 |

Satır 321–322:
> 7. **Gün.** Tarihler gün olarak tutulur; "bugün", istekteki ya da istihdam kaydındaki **şirketin** saat dilimiyle bulunur; şirketin saat dilimi boşsa kiracınınki kullanılır (K16, değişti). Şirket seçilmemişse gün denetimi yapılmaz ve istek "hazır değil"dir; şirket değişince denetim yinelenir. Form denetimi, gönderim, karar anı ve gün başı işi aynı kodu ve aynı saat dilimini kullanır; sunucunun, tarayıcının ya da formu dolduran kişinin günü kullanılmaz.

Satır 664, AC-41:
> - [ ] AC-41 (zorunlu) — [DL-6] Verildi: saat dilimi UTC olan kiracıda biri İstanbul, biri Madrid saat dilimli iki şirket; her birinde 1 Şubat başlangıçlı bir çalışan. Yapıldı: iş 31 Ocak 20:59, 21:01, 22:59 ve 23:01 UTC'de koşar. Beklenen: İstanbul'daki 20:59'da bekliyor, 21:01'de aktif; Madrid'deki 22:59'da bekliyor, 23:01'de aktif.

Satır 691, AC-68:
> - [ ] AC-68 (zorunlu) — [DL-3] Verildi: saat dilimi UTC olan kiracıda İstanbul ve Madrid saat dilimli iki şirket, saat 31 Ocak 21:30 UTC (İstanbul'da 1 Şubat, Madrid'de 31 Ocak). Yapıldı: her şirket için doğum tarihi 31 Ocak, sonra 1 Şubat; sözleşme bitişi 31 Ocak, sonra 1 Şubat girilir (başlangıç ocak ayında). Beklenen: İstanbul şirketinde doğum tarihinin ilki geçer, ikincisi reddedilir; bitişin ilki reddedilir, ikincisi geçer. Madrid şirketinde iki doğum tarihi de reddedilir, iki bitiş de geçer. Aynı taslakta şirket değiştirilince sonuç yeni şirkete göre değişir. Saat dilimi okunamazsa ya da şirket bilinmiyorsa taslak kaydedilir, denetim "hazır değil" der. Gönderim ve karar anı AC-81'de ölçülür.

Satır 704, AC-81: "AC-68'in kiracısı, saati ve tarih değerleri" → **"AC-68'in kiracısı, iki şirketi, saati ve tarih değerleri"**. Kalanı aynı.

Satır 762, sabotaj:
> | Gün başı ve gün sınırı | Şirketin saat dilimi yerine ayrı koşularda kiracınınkini ve UTC'yi kullan | AC-41, AC-68, AC-81 |

Satır 785: "kiracı saat dilimini (Ö-5)" → **"şirketin saat dilimini (Ö-5)"**. Satır 870: "kiracı saat dilimi istemcisi" → **"şirket saat dilimi istemcisi"**.

Satır 1200:
> | K-9 gün sınırı | Süreç K16 "kiracı saat dilimi" demişti; sahip 2026-12-25'te şirketin saat dilimini istedi (boşsa kiracınınki) |

Satır 319, 539, 865 ve 1121 yalnız "saat dilimi" dediği için değişmez.

**Not.** AC-41 ve AC-68'de kiracı bilerek UTC'dir. Kiracı da İstanbul olsaydı "kiracınınkini kullan" sabotajı İstanbul satırında yeşil kalırdı.
**Geçiş.** DL-1 ve DL-2 bu cümlelere dayanmaz, sürebilir. DL-3'ün gün denetimi kodu sürüm 9'u bekler; formun kalanı beklemez.

## 6. Kiracı kaydında saat dilimi zorunlu (D6)

- **Sunucu:** `RegisterTenantCommandValidator`: `DefaultTimezone` boş olamaz ve bölüm 1'deki IANA kuralından geçer; `RegisterTenantCommandHandler`'daki boşsa varsayılan yolu kalkar. `UpdateTenantCommandValidator` ve `UpdateTenantSettingsCommandValidator` bugün yalnız uzunluk ya da doluluk bakar; aynı kural eklenir.
- **Uzunluk:** kayıtta 50, güncellemede 64; ikisi de 64 olur.
- **Ekran:** `Tenants/Create.cshtml` zorunlu işareti, `create.js`, 2 dil (platform ekranı). Ön seçim yapılmaz.
- **Var olan UTC kiracılar:** kendiliğinden değiştirilmez; UTC bilinçli seçim olabilir. Listesi çıkarılır, sahip her birini ayar ekranında doğrular. Eski `UTC` değeri kaydetmeyi engellemez.
- **10 Ocak için kod şart değil:** tek gerçek kiracının ayarı elle İstanbul yapılır ve gözle doğrulanır. Bugünkü değeri okunmadı.

## 7. Paketler ve dilimler

| Parça | Paket | Gereken |
|---|---|---|
| Şirket alanı, ekran, gönderici | MOD-0220 (MDM) | **Yeni sürüm**: 26. alan, ekran ve gönderici. Alt kimlik istenirse **TBD** |
| Kopya, iç uç, sağlayıcı, Ö-5 | MOD-0024 (sağlayıcıyı getiren iş) | Paket eki; kopyanın sahibi modül **TBD** |
| Tatil ülkesi | MOD-0362-FU03 ile sınır | Paket eki; motor değişmez |
| "Bugün"ün kuralı | MOD-0280-FU01 | **Yeni sürüm**: R3, §8 madde 3 ve §20 "kiracının saati; şirket başına sonraki iş" diyor. `ef626ee5` sahibin önünde |
| Çalışan | MOD-0251 | **Yeni sürüm (9)**, iki onay |
| Kiracı kaydı | MOD-0009-FU02, FU03 | Paket eki |
| İzin | MOD-0280-FU02 (K-9) | 10 Ocak'ta yok; koddan önce aynı karar işlenir |

Her satır ayrıca başka modül iznini (XMC-001) ister. Belge yazımı ve onaylar saatlerde **yok**.

### 10 Ocak için şart olan

Kökler: `M/` = `services/Diten.MdmService/src/`, `P/` = `services/Diten.Platform/src/`, `W/` = `frontend/Diten.Web/`.

| Dilim | Dosyalar | Bağımlı | Saat |
|---|---|---|---|
| **D1** Şirkete alan, ekran, `BY` ve `UZ` | `M/…Domain/Entities/LegalEntity.cs`, `M/…LegalEntity/LegalEntityModels.cs`, `…/Validators/LegalEntityWriteRequestValidator.cs`, `M/…Repositories/LegalEntityRepository.cs`; `P/…API/Controllers/TenantReferenceLookupsController.cs`, `P/…API/Seed/business-reference-data/legal-entity-reference.json`; `W/Views/MasterData/LegalEntities/` (`Wizard`, `_WizardL10n`, `_DetailsL10n`), `wizard.js`, `details.js`, 7 resx; testler | MOD-0220 sürümü | 3,25–5 |
| **D2** Gönderici ve kopya | MDM: yeni gönderici, bütün kiracıları okuyan depo yöntemi, `Program.cs`. Platform: yeni varlık, depo, şema satırı, iç denetleyici, komut, iki `DependencyInjection.cs` | D1'in alanı | 3–4,5 |
| **D3** Sağlayıcı | `P/…Application/Features/WorkingHours/WorkingHoursProvider.cs`, `IWorkingHoursProvider.cs` (açıklama), Ö-5'in ortak sınıfı; testler | D2 | 2–3 |
| **D4** Ö-5'e şirket | Ö-5'in ucu, sorgusu, testleri. Ö-5'in kendi 1–1,5 saati **hariç**, yalnız fark | D3 | 0,5–1 |
| **Toplam** | | | **8,75–13,5** |

D1 ile D2'nin Platform yarısı yan yana yazılabilir. Çıkış sırası: Platform, MDM, Web. Sonra beş şirketin saat dilimi elle girilir.

| Dilim | Kabul ölçütü | Bozma testi → kırılması gereken |
|---|---|---|
| D1 | (1) `Europe/Madrid` kaydedilir, yeniden okunur. (2) Bilinmeyen ve IANA olmayan değer 400. (3) Boş kabul edilir. (4) Eski kayıt açılır, kaydedilir. (5) `ApprovalStatus` değişmez. (6) 7 dil tam. (7) Listede BY ve UZ var; var olan kurulumda tohumun yeniden işlendiği ayrıca ölçülür | `$set` satırı silinir → 1. IANA denetimi kaldırılır → 2. Bir dilden anahtar silinir → 6. UZ silinir → 7 |
| D2 | (1) Değişiklik bir turda Platform'dadır. (2) Platform kapalıyken yapılan değişiklik sonraki turda gelir. (3) Eski sürüm yeniyi ezmez. (4) A kiracısının satırı B'de okunmaz. (5) Anahtarsız 401. (6) Gövdede dört alandan başkası yok | Sürüm koşulu kaldırılır → 3. Kiracı süzgeci kaldırılır → 4. Anahtar denetimi kaldırılır → 5. Gövdeye ad eklenir → 6 |
| D3 | (1) Aynı anda İstanbul ve Madrid çalışanlarının "bugün"ü farklıdır. (2) Tekli ve çoklu okuma aynı cevabı verir. (3) Çoklu okuma kişi sayısından bağımsız tek kopya sorgusu yapar. (4) Boş alan, eksik satır ve koltuksuz kişi kiracının saatini alır. (5) Kiracının ülkesi boşken de şirketin saati bulunur. (6) Saat dilimi girilmemiş kiracıda bütün eski testler değişmeden geçer. (7) Açık sayaç kendi dilimiyle kapanır | Şirket basamağı atlanır → 1. Çokluda ilk kişinin dilimi herkese verilir → 2. Döngüde tek tek okunur → 3. Boş alanda UTC döndürülür → 4. Ülke boşken erken dönülür → 5. Sayaç güncel dilimle kapatılır → 7 |
| D4 | (1) Şirket, boş alan ve kiracı durumlarında `source` doğru. (2) Bilinmeyen şirket 404. (3) Okuma hatası 503. (4) Başka kiracının şirketi 404 | Bilinmeyende kiracı saati döndürülür → 2. Hata yutulur → 3. Kiracı süzgeci kaldırılır → 4 |

### Sonraya kalabilecek olan

| Dilim | Ne | En geç | Kabul → bozma testi | Saat |
|---|---|---|---|---|
| **D5** Tatil ülkesi | Kapsam ülkesi kopyadan gelir; boşsa kiracınınki. Eski `TR` kodlu şirket ve birim takvimlerinin sayımı | Mart 2027'den önce; **dört ülke takvimi etkin olduktan sonra** | İspanya çalışanına TR tatili düşmez, ES tatili düşer → ülke yeniden kiracıdan alınır, kırılır | 1,5–2,5 |
| **D6** Kiracı kaydı | Bölüm 6 | İkinci kiracıdan önce | Boş ve bilinmeyen değer 400 → kural kaldırılır, kırılır | 1,5–2,5 |
| **D7** Hatırlatma | Pazartesi 09:00 kişinin şirketinde | Hatırlatma açılmadan önce | Madrid'e 09:00'dan önce gitmez, aynı kişiye bir kez gider → kiracı saati kullanılır, kırılır | 1–2 |
| **D8** Üç UTC günü | Davet listesi, davet sayısı, hızlı görev | Ocak sonu | Taşkent 02:00'de dünkü davet görünmez; liste ve sayı aynıdır → biri UTC'ye döner, kırılır | 1–1,5 |
| **D9** Yaz saati | Toplantı ve görev serileri yerel saatte kalır | **28 Mart 2027** | Madrid 09:00 serisi nisanda 09:00'dır → UTC çapası geri konur, kırılır | 3–5 |
| **Toplam** | | | | **8–13,5** |

D5'te gün gün veri girişi, D9'da var olan serilerin göçü saatlerde yoktur.

## 8. Dosya çakışması

| İş | Çakışma | Ne yapılır |
|---|---|---|
| S28 (Toplantı) | Dalında `WorkingHours`, Takvim ve Zaman Çizelgesi dosyası yok. Ortak: `Diten.Platform.Application/DependencyInjection.cs` (tek satır) | D1–D4 yan yana yazılabilir. D8 ve D9 toplantı koduna dokunur, S28'den sonra |
| Çalışan DL-1 | Okunan dalda yalnız belge farkı vardı; pakete göre iş İK servisindedir. Ortak kod görülmedi | Yan yana yazılır. **Paket dosyası ortaktır:** sürüm 9 aynı dosyayı değiştirir; DL-1'in onay dayanağı bozulmadan sıraya alınır |
| Çalışan DL-3 | Gün denetimi Ö-5 sözleşmesine bağlı | D4'ün sözleşmesi önce sabitlenir; sahte sunucu şirketi alacak biçimde yazılır |
| Zaman DL-8 (K0–K3) | Aynı klasör, farklı dosyalar. K3 `GetTimeEntryTaskOptionsHandler.cs`'i değiştirir ve "kiracının günü" diye ölçer; D3 aynı işleyicinin sonucunu değiştirir | Kod çakışması yok; K3-2 ölçütünün metni düzeltilir. D3 sonrası Zaman testleri yeniden koşulur |
| MOD-0033-FU05 | Auth'ta tek dosya | **Yok.** Önerilen yol servis kimliği istemez |
| Ö-5 | Aynı dosya ve ortak sınıf | D3 ve D4, Ö-5 ile **aynı elde, arka arkaya** yazılır |
| **MOD-0220-FU01 (kısa kod kilidi)** | Birleşmemiş `mdm-0220-fu01-dl1-r1` dalı `LegalEntityModels.cs`, `LegalEntityRepository.cs`, MDM `Program.cs` ve test deposunu değiştiriyor | D1 ve D2 ile **gerçek çakışma.** Hangisi önce gireceği MDM kulesiyle kararlaştırılır |

## 9. Yan ürünler

BL-628'in yazdığı kadarıyla: SAP saat dilimini tesis ve adres düzeyinde, Oracle konum ve tüzel kişilik düzeyinde tutar. Şirket düzeyi beş ülkeye yeter; aynı şirketin iki dilimde çalışanı olursa (Madrid ve Kanarya) yetmez. O gün birim düzeyi ayrı iş olur.

## 10. Plana etkisi ve riskler

1. **Onay zinciri.** MOD-0220, MOD-0280-FU01 ve MOD-0251 yeni sürüm, MOD-0024 ek ister. Biri 30 Aralık'a yetişmezse D1–D4 de Ç DL-3'ün kabulü de kayar.
2. **Boş saat yok.** Plan 6 Ocak'ta bitiyor ve boş pay kalmadığı deftere yazılı; 8,75–13,5 saat bir şeyi iter. Planın kendi iniş sırası Zaman K4–K9 (12,25 saat) der.
3. **Veri.** Alan gelir, ama beş şirkete değer girilmezse hiçbir şey değişmez. Teslim listesine beş satır eklenir.
4. **Yedek yol.** Yetişmezse kiracı İstanbul'da kalır. Türkiye ve Belarus aynı saattedir ve doğru çalışır; İspanya ve Polonya 2 saat ileri, Özbekistan 2 saat geri sayılır (kış). Hata gece yarısı çevresindeki kayıtlarda ve mesai penceresinde görünür.

## 11. Sahibin kararları

| # | Soru | Öneri |
|---|---|---|
| 1 | "Bugün" kişinin çalıştığı şirkete göre mi bulunsun? Madrid'deki çalışan için gün Madrid'de bitsin | **Evet**; şirkette saat boşsa kiracınınki |
| 2 | 10 Ocak'a yalnız saat dilimi (D1–D4) girsin, tatil ülkesi hemen ardından gelsin mi? | **Evet**; dört ülkenin takvimi girilmeden tatili açmak hafta sonlarını bozar |
| 3 | Bu iş için plandan ne insin? | **Zaman K4–K9**, planın kendi sırasıyla |
| 4 | MDM, şirketin ülkesini ve saatini Platform'a kendiliğinden yollasın mı? Değişiklik en çok 5 dakikada yansır | **Evet**; ad, vergi no ve adres gitmez |
| 5 | Çalışan paketi sürüm 9 ve Zaman paketinin yeni sürümü bu kararla çıksın mı? | **Evet**; DL-1 ve DL-2 durmaz |
| 6 | Şirket saat dilimini kim girsin, onay istensin mi? | Şirket kaydını düzenleyen kişi girer; **ayrı onay yok** |
| 7 | Dört ülkenin 2027 tatillerini kim girip doğrulasın? | Her ülkenin **İK sorumlusu**, şubat sonuna kadar |
| 8 | Kiracı kaydında saat dilimi zorunlu olsun mu? | **Evet, 10 Ocak'tan sonra**; şimdi yalnız bizim kiracının ayarı gözle doğrulanır |

## Doğrulanamayanlar

- Canlıdaki kiracının saat dilimi ve ülkesi; ülke listesine BY ve UZ'nin eklenip eklenmediği; var olan ülke ve şirket takvimleri.
- Tohum dosyasındaki yeni değerin var olan kurulumda kendiliğinden işlenip işlenmediği.
- Canlı sunucularda IANA saat dilimi verisinin bulunduğu (Platform ve MDM ayrı ayrı).
- Tatil tarihleri ve tatil sağlayıcısının Özbekistan desteği.
