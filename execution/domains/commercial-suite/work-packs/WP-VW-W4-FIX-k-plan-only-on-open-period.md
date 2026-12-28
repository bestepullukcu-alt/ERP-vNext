# WORK PACKAGE — WP-VW-W4-FIX-k · Haftalık plan yalnız açık dönemle açılsın — 2026-12-28

> **Durum: `approved` — sahip onayı 2026-12-28.** Soru: «Haftalık plan açılırken kapalı, bitmiş ya da var olmayan dönemi
> sunucunun reddetmesi için ayrı bir küçük iş açayım mı?» (önünde: «mevcut planlar etkilenmez») — Beste: «açalım».
> K-k1…K-k5 bu kararın CT uygulamasıdır. Kod izni yalnız aşağıdaki kapalı dosya listesi içindir.
> - **Ebeveyn:** MOD-0155 ziyaret planlama; iş paketi hattı WP-VW-W4. Yeni MOD / FU kimliği açılmaz.
> - **Kaynak:** mobil ekibin 2026-12-27 notu; kodla doğrulandı.
> - **Sıra:** hemen başlayabilir. MOD-0155-FU10 da `new-plan.js`'i değiştirebilir; ikinci birleşen uyarlar.

## Sorun

Bir istemci kapanmış, bitmiş ya da hiç olmayan bir dönemin kimliğiyle haftalık plan açabilir; sunucu 201 döner. Böyle bir
planda doldurulacak hafta yoktur. Web de kapatılmış ama bitiş günü gelmemiş dönemi seçenek olarak sunar.

## Bugün (ölçüm: `origin/main` @ `1a4a09d44`, kod okuması)

| # | Konu | Kök |
|---|---|---|
| 1 | `POST api/crm/visit-plan/sessions` yalnız boş kimliği reddeder; dönemi okumaz | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/Handlers/CommandHandlers/PlanningSessionCommandHandlers.cs`, `CreatePlanningSessionHandler.Handle` |
| 2 | Dönem durumları: `draft`, `active`, `closed`; bitiş günü döneme dahildir | `services/Diten.CrmService/src/Diten.CrmService.Domain/Entities/CyclePeriod.cs` (`CyclePeriodStatuses`, `EndDate`) |
| 3 | Web penceresi yalnız bitiş gününe bakar, duruma bakmaz | `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/new-plan.js`, `openPeriods` |
| 4 | Web, `planning_session_exists` dışındaki hatada kodu ham yazar | aynı dosya, `save` |

## 0. Kararlar

- **K-k1 — ne reddedilir.** Dönem yoksa, silinmişse ya da başka kiracınınsa: 404 `planning_session_period_not_found` (üçü aynı
  yanıt). Dönem `closed` ise ya da bitiş günü bugünden önceyse: 409 `planning_session_period_not_open`. `draft` ve `active`,
  bitmemiş ve ileride başlayacak dönem kabul edilir (bugünkü gibi).
- **K-k2 — yeri.** Denetim, kişi denetiminden (403) ve "bu dönem için planınız var" denetiminden (409 `planning_session_exists`)
  **sonra** çalışır. Böylece bitmiş dönemdeki eski planına gitmek isteyen kişi bugünkü yanıtı ve planının kimliğini alır.
- **K-k3 — bugün.** `PlanningWeekCalendar.Today(TimeProvider)` kullanılır (bugünkü hafta kuralıyla aynı, UTC günü). Yeni saat
  kuralı yazılmaz; MOD-0155-FU11 bu yardımcıyı değiştirince burası da onunla değişir. Dönemin son günü hâlâ açıktır.
- **K-k4 — var olan planlar.** Okuma, güncelleme, onay, yeniden açma, yeniden planlama ve arşiv değişmez. Göç yok.
- **K-k5 — Web.** Pencere `closed` dönemi sunmaz. İki yeni kod gelirse tek, anlaşılır bir metin gösterir (7 dil), dönemleri
  yeniden okur ve pencere açık kalır. Kod kullanıcıya yazılmaz.

## NE — değişecek dosyalar (kapalı liste)

1. `PlanningSessionCommandHandlers.cs`: `CreatePlanningSessionHandler` `ICyclePeriodReader`'ı ve `TimeProvider`'ı alır (okuyucu
   **zorunlu**; saat isteğe bağlı, öteki işleyicilerdeki gibi); denetim K-k1, K-k2; `PlanningSessionErrorCodes`'a iki kod.
   Hata biçimi sınıfın kuralıyla aynıdır: `errors[0]` kod, `errors[1]` İngilizce açıklama.
2. `new-plan.js`: dönem eşlemesine `cycleStatus`; `openPeriods` `closed`'u eler; `save` iki kodu çevirir.
3. `frontend/Diten.Web/Views/CRM/VisitPlanning/` altında betiğe metin veren var olan liste: `NewPlanPeriodNotOpen`.
4. `frontend/Diten.Web/Resources/Views/CRM/VisitPlanning/VisitPlanningIndex{,.en,.tr,.fr,.es,.zh,.ar,.ru}.resx`: aynı anahtar. TR metni:
   "Bu dönem kapanmış ya da bitmiş. Başka bir dönem seçin."
5. Testler: `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/VisitPlanning/VisitPlanningPeriodPlanTests.cs`,
   `…/VisitScope/VisitPlanningPhase2Tests.cs` (yalnız yeni kurucu parametresi), yeni
   `frontend/Diten.Web.Tests/Controllers/VwW4FixKNewPlanWebTests.cs` ve yeni `frontend/Diten.Web.Tests/Js/new-plan-smoke.js`.
   Var olan `VisitPlanningScreenWebTests`, `VisitPlanningTargetsV3WebTests`, `VisitPlanningWeeksTabWebTests` yalnız anahtar sayısı ya da
   betik metni değiştiği için kırılırsa güncellenir; raporda yazılır.

## KORU / YAPMA

- Yeni uç, yetki, rota ve göç yok. Dönem yönetimi ve öteki servisler değişmez.
- Kiracı kimlikten gelir; dönem yalnız kiracının okuyucusundan okunur. Başka kiracının dönemi "yok" ile aynı yanıtı alır.
- `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` değişmez.
- Temsilcinin ülke dışı dönemle plan açması bu işin konusu değildir (K-FU10-18: şimdilik bütün ülkeler).

## Acceptance

Testler üretim işleyicisini ve gerçek `new-plan.js`'i çalıştırır.

| # | Ölçüt | Test | Sabotaj |
|---|---|---|---|
| AC-1 | Dönem yok → 404 `planning_session_period_not_found`; plan yazılmaz. Başka kiracının dönemi aynı yanıtı alır. | `A_plan_for_a_missing_or_foreign_period_is_404_and_writes_nothing` | Denetim silinirse ya da okuyucu kiracısız okursa kırmızı. |
| AC-2 | `closed` dönem, bitiş günü ileride olsa da → 409 `planning_session_period_not_open`; plan yazılmaz. | `A_plan_for_a_closed_period_is_409_and_writes_nothing` | Durum koşulu silinirse kırmızı. |
| AC-3 | Bitiş günü dünse 409; bugünse 201 (iki ayrı test). | `A_plan_for_an_ended_period_is_409`, `The_last_day_of_a_period_still_opens_a_plan` | Tarih koşulu silinirse ilki, `<=` yapılırsa ikincisi kırmızı. |
| AC-4 | `draft`, `active` ve ileride başlayan dönem 201 (üç satır). | `A_draft_active_or_future_period_opens_a_plan` | Yalnız `active` kabul edilirse kırmızı. |
| AC-5 | Kapalı ya da bitmiş dönemde planı olan kişi yine 409 `planning_session_exists` ve planının kimliğini alır. | `An_existing_plan_of_a_closed_period_still_answers_with_its_id` | Denetim öne alınırsa kırmızı. |
| AC-6 | Başkası için plan isteyen yetkisiz kişi, dönem yok olsa da 403 alır. | `Another_resource_is_403_before_the_period_is_read` | Denetim kişi denetiminin önüne alınırsa kırmızı. |
| AC-7 | Kapalı dönemdeki var olan plan okunur, güncellenir ve arşivlenir (bugünkü sonuçlar). | var olan testler + `A_closed_period_does_not_change_existing_plans` | Aynı denetim güncellemeye eklenirse kırmızı. |
| AC-8 | Pencere `closed` dönemi sunmaz; `draft` ve `active` görünür. | `The_drawer_does_not_offer_a_closed_period` | Süzgeç silinirse kırmızı. |
| AC-9 | İki kodda pencere yeni metni gösterir, ham kodu yazmaz, dönemleri yeniden okur. | `The_drawer_translates_a_refused_period_and_reloads` | Eşleme ya da yeniden okuma silinirse kırmızı. |
| AC-10 | Yeni anahtar 7 dilde ve nötr dosyada dolu; TR metni İngilizceyle aynı değil. | var olan dil eşitliği testleri | Bir dilden silinirse kırmızı. |

CRM ve Web takımları tam koşar; tabanla fark yazılır. Ekran denemesini CT yapar.

## Mobil notu

`POST api/crm/visit-plan/sessions` iki yeni yanıt verir: 404 `planning_session_period_not_found` ve 409
`planning_session_period_not_open`. Öneri: metin gösterin ve dönem listesini yeniden okuyun. 409 `planning_session_exists` aynen kalır ve önce
gelir. Bugünkü sürüm bu iki kodu tanımaz, genel hata gösterir; asgari sürüm gerekmez.
