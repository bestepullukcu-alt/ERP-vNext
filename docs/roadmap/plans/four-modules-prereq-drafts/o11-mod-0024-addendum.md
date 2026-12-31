# MOD-0024 eki: çalışma saati dikişi kişinin şirketini kullanır (Ö-11, D2 ve D4)

> **TASLAK, onay değil.** Kod izni vermez; paket dosyasına işlenmedi. Hazırlık tarihi: 2026-12-25. İnceleme (`660bbcf4`): koşullu, `docs/records/reviews/MOD-0220/2026-12-25-o11-caf2c0a8.md`; F-14 işlendi, bu sürüm yeniden incelenmedi.
> Hedef paket: `execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md`, sha256 `32297f8951a6…`. Kod dayanağı: `origin/main` `0f618ddb9`.
> Ana taslak: `o11-company-time-zone.md`. Ayar alanı, uç ve ekran burada **değildir**; MOD-0280-FU01 DL-11'dedir. Saatler ajan süresidir ve tahmindir.

**Ne ve neden.** `IWorkingHoursProvider` bugün herkese kiracının saat dilimini verir. Madrid'deki çalışanın günü 22.00'de biter. Sahip 2026-12-25'te şirket saatinin Zaman Kaydı Ayarları'nda durmasına karar verdi; dikiş bu değeri okumalıdır.

## Pakette değişecek cümleler (tam metin)

Satır 1016 (§22, alanlar):
> | `PlannedDate` | `DateTimeOffset?` | plan GÜNÜ (mevcut). Blokta kişinin etkin saat dilimindeki (madde D) yerel güne eşitlenir (yerel gece yarısı + o günün ofseti). |

Satır 1048–1049 (madde D), "Saat dilimi: … çözülemeyen kimlik UTC." cümlesinin yerine:
> Saat dilimi **kişiye göredir**: kişinin asıl koltuğunun birimindeki şirketin Zaman ayarı (`LegalEntityTimeSetting.TimeZoneId`, MOD-0280-FU01), değer yoksa kiracının çalışma zamanı ayarı (`Settings.Timezone`), o da boşsa `DefaultTimezone`, sonra UTC. Şirket, kiracının ülkesi boş olsa da aranır. Yanıt dilimin kaynağını taşır. **Değer yok ile okunamadı ayrıdır:** koltuk, pozisyon, birim, ayar ya da kiracı okunamazsa ya da şirketin yazılı değeri sunucuda tanınmıyorsa durum "okunamadı"dır; kiracı saatine sessizce düşülmez, gün yazan çağıran 503 verir.

Satır 1055 (madde E):
> günleri ve pencereleri, çağıranın etkin saat dilimi kimliğini ve sol panel sayılarını (`unplannedCount`,

Madde E'nin sonuna:
> Saat dilimi okunamazsa akış 503 döner; ekran "takvim yüklenemedi" der.

Madde A'nın sonuna:
> Blok planında saat dilimi okunamazsa 503 döner ve hiçbir şey yazılmaz. Gün planı saat dilimi kullanmaz, etkilenmez.

Yazılmış `PlannedStartAt` ve `PlannedDate` değerleri yeniden yazılmaz.

## Sözleşme

- `WorkingHoursResult` yalnız **ekleme** alır [öneri]: `ZoneSource` = `LegalEntity`, `TenantSetting`, `TenantDefault`, `UtcFallback`, `Unreadable`. "Okunamadı"da `TimeZone` yine doludur (kiracınınki), ama gün yazan hiçbir çağıran onu kullanmaz.
- Çözüm sırası **tek ortak sınıftadır**; sağlayıcı ve Ö-5 onu çağırır.
- Tekli soru: +1 okuma. Çoklu soru: kişi sayısından bağımsız **tek** ayar sorgusu. Önbellek yok.
- Koltuğu, birimi ya da ayarı olmayan kişi kiracının saatini alır. `Guid.Empty` sorusu (haftalık hatırlatma) kiracının saatinde kalır.
- Tatil ülkesi **değişmez**; ayrı iştir (Ö-11 D5).
- **Ö-5:** `GET /api/internal/tenants/{tenantId}/time-zone?legalEntityId={id}`, `X-Internal-Api-Key`. 200 ve `source` (`legal-entity`, `tenant-setting`, `tenant-default`, `utc-fallback`); değeri olmayan ya da bilinmeyen şirkette kiracının saati; okunamadıysa 503; bilinmeyen kiracı 404; anahtarsız 401.

## Dosyalar

Kök `services/Diten.Platform/src/`:

- `Diten.Platform.Application/Features/WorkingHours/`: `WorkingHoursProvider.cs`, `IWorkingHoursProvider.cs`, ortak çözüm sınıfı (Ö-5 ile birlikte)
- `Diten.Platform.Domain/Repositories/ITimeEntryRepositories.cs` ve `Diten.Platform.Infrastructure/Persistence/Repositories/TimeEntryRepositories.cs`: şirket kimlikleriyle çoklu okuma
- `Diten.Platform.Application/Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs`: 503
- `Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs`: blok planında 503
- `Diten.Platform.Application/DependencyInjection.cs`; Ö-5'in ucu ve sorgusu
- Testler: `TaskPlanCalendarHttpMongoTests`, `TimesheetReadBatchHttpMongoTests`, `TimesheetHardeningHttpMongoTests`, `TaskCalendarGuardTests` (yeşil kalır), Ö-5'in testleri

Takvim ekranı, `MeetingWorkItemProvider`, `TaskRecurrenceSchedule` ve `ocelot.json` değişmez.

## Kabul ve sabotaj

D2 ve D4 ölçütlerinin **tek kaynağı** bu tablodur; ana taslak yalnız buraya bağlanır (F-14).

| Ölçüt | Bozma testi → kırmızı |
|---|---|
| D2-1 Aynı anda İstanbul ve Madrid çalışanlarının "bugün"ü farklıdır | Şirket basamağı atlanır |
| D2-2 Pazar 22.30 UTC'de İstanbul çalışanı yeni, Madrid çalışanı eski ISO haftasındadır | Hafta kiracı saatiyle bulunur |
| D2-3 Tekli ve çoklu okuma aynı cevabı verir; çoklu okuma tek ayar sorgusu yapar | İlk kişinin dilimi herkese verilir; döngüde tek tek okunur |
| D2-4 Kiracının ülkesi boşken de şirketin saati bulunur | Ülke boşken erken dönülür |
| D2-5 Koltuk, satır ya da değer yoksa kiracının saati; hiç şirket değeri yoksa var olan testler aynı sonucu verir | Boş değerde UTC döndürülür |
| D2-6 Koltuk, pozisyon, birim, ayar ve kiracı okumasının her biri hata verince ve yazılı değer tanınmayınca durum "okunamadı"dır | Hata yakalanıp "kiracı" denir (altı koşu) |
| D2-7 Takvim akışı ve blok planı "okunamadı"da 503; plan yazılmaz | 503 denetimi kaldırılır (iki koşu) |
| D2-8 Madrid çalışanının 09.00–18.00 penceresi ve yazılan `PlannedDate` Madrid günüdür; eski planlar değişmez | Pencere kiracı diliminde kurulur |
| D4-1 Şirket, boş değer, kiracı ve UTC durumlarında `source` doğru | `source` hep `legal-entity` döner |
| D4-2 Okunamadı 503; başka kiracının satırı kullanılmaz; anahtarsız 401 | Hata yutulur; kiracı süzgeci kaldırılır; anahtar denetimi kaldırılır (üç koşu) |

Kiracı saati D2-1 ve D2-2'de UTC olmalıdır; İstanbul olursa "şirket basamağını atla" İstanbul çalışanında yeşil kalır.

## Saat

D2: 2–3. D4: 0,5–1 (Ö-5'in kendi 1–1,5 saati hariç). **Bu ek: 2,5–4 saat.** İnceleme payı yoktur.

## Bekleyen

- MOD-0280-FU01 DL-11'in ayar alanı önce yazılır; bu ek onsuz derlenmez.
- Bu ekin pakete işlenmesi ve paketin yeni onayı. Yazacak hat MOD-0024'ün sahibi değilse XMC-001 izni de gerekir.
- Çalışan DL-3 yazımı (28 Aralık) Ö-5 sözleşmesinin sabitlenmesini bekler.
- Dilim kimliği: **TBD** (MOD-0024'ün kendi tablosunda verilir).
