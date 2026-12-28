# WORK PACKAGE — WP-VW-W4-FIX-l · Haftada geçmiş günlü sabitleme varken ziyaret taşınabilsin — 2026-12-28

> **Durum: `approved` — sahip onayı 2026-12-28.** Soru: «Haftalık planda ziyaret taşıma hatası için düzeltme paketi yazayım mı?» —
> Beste: «yaz». Kod sorusu: «Ziyaret taşıma hatasının kodu yazılsın mı?» — «evet». Sabitlemeden sonra tatil olan gün ve kısalan
> çalışma saati de kapsamdadır; bu, soruların önünde yazılıydı. Kod izni yalnız aşağıdaki kapalı dosya listesi içindir.
> K-l1…K-l4 CT uygulamasıdır.
> - **Ebeveyn:** MOD-0155 ziyaret planlama; iş paketi hattı WP-VW-W4. Yeni MOD / FU kimliği açılmaz.
> - **Kaynak:** MOD-0155-FU11 incelemesi tur 9, kapsam dışı gözlem; CT kodu okuyarak doğruladı, ekranda denenmedi.
> - **Sıra:** hemen başlayabilir. WP-VW-W4-FIX-k aynı işleyici dosyasını, MOD-0155-FU11 "bugün" kaynağını değiştirir; ikinci
>   birleşen uyarlar.

## Sorun

Onaylanmamış haftanın pazartesisine sabitlenmiş bir ziyaret var, bugün çarşamba. Perşembedeki başka bir ziyareti cumaya taşımak
reddedilir. Bir ziyaretin sabitlemesini kaldırmak da reddedilir.

## Bugün (ölçüm: `origin/main` @ `102615700`, kod okuması)

| # | Konu | Kök |
|---|---|---|
| 1 | Web, bir taşımada haftanın **bütün** sabitlemelerini gönderir; sunucu o haftanın listesini bununla değiştirir | `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitPlanning/weeks.js` (`weekPins`, `savePins`) ve `frontend/Diten.Web/wwwroot/assets/js/CRM/VisitWorkspace/visit-workspace.js` (`weekPins`) |
| 2 | Sunucu listedeki her sabitlemeyi yeniden denetler; günü geçmiş tek satır bütün isteği 400 `pin_not_working_day` ile düşürür | `services/Diten.CrmService/src/Diten.CrmService.Application/Features/VisitPlanning/PlanningDayPins.cs`, `Validate` |
| 3 | Aynı kök başka iki durumda da görünür: sabitlemeden **sonra** gün tatil olursa (`pin_not_working_day`) ya da çalışma saati daralırsa (`pin_time_outside_hours`) | aynı yöntem |
| 4 | Plan motoru saklı eski sabitlemeyi zaten taşır: günü geçmiş ya da çalışma günü olmayan satırı yok sayar, önizlemede uyarı verir | `VisitPlanningEngine.cs`, `PlanWeek` (`pinWarnings`) |

## 0. Kararlar

- **K-l1 — değişmeyen sabitleme yeniden denetlenmez.** İstekteki satır, oturumda aynı hafta için saklı bir satırla aynıysa gün,
  çalışma günü ve saat denetiminden geçmez. "Aynı" demek: hedef türü, hedef kimliği, kapsam, gün ve başlangıç saati eşittir (saat
  yoksa ikisinde de yoktur). Karşılaştırma bugünkü normalleştirmeden sonra yapılır.
- **K-l2 — saklı kayıt aynen kalır.** Böyle bir satırda istekteki değerler değil, oturumdaki kayıt yazılır (`ContactId` dahil).
- **K-l3 — yeni ya da değişen satır.** Bugünkü bütün denetimlerden geçer: geçmiş güne yeni sabitleme, geçmiş gündeki sabitlemenin
  saatini değiştirme ve başka hedefi geçmiş güne koyma yine 400 alır.
- **K-l4 — hafta denetimleri aynen.** Onaylı hafta 409 `week_already_approved`, bitmiş hafta 409 `week_in_past`; ikisi satırlardan önce
  bakılır. Listeden çıkarılan satır silinir (bugünkü gibi).

## NE — değişecek dosyalar (kapalı liste)

1. `PlanningDayPins.cs`: `Validate` içinde K-l1…K-l3; sınıf açıklamasına bir cümle. İmza değişmez (`session` zaten geliyor).
2. Testler: `services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/VisitPlanning/VisitPlanningGeoDaysAndPinsTests.cs` ve
   `…/VisitPlanning/VisitPlanningTimePinsTests.cs`.

## KORU / YAPMA

- Web, mobil sözleşme, yanıt kodları, çeviri, uç, yetki ve göç değişmez. Plan motoru değişmez.
- Hata geçmiş günlü satırı istemcide ayıklayarak çözülmez: kayıt sessizce silinirdi ve iki Web ekranı ile mobil ayrı ayrı düzeltilirdi.
- `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` değişmez.

## Acceptance

Testler üretim işleyicisini çalıştırır (`UpdatePlanningSessionSelectionHandler`). Hafta 2026-09-07 (pazartesi), bugün 9 Eylül çarşamba.

| # | Ölçüt | Test | Sabotaj |
|---|---|---|---|
| AC-1 | Pazartesiye saklı sabitleme listede dururken başka hedef cumaya sabitlenir → 200; iki satır da saklıdır. | `Moving_a_visit_keeps_an_unchanged_pin_of_a_past_day` | K-l1 silinirse kırmızı. |
| AC-2 | Aynı listeden bir satır çıkarılınca → 200; çıkan silinir, pazartesi kalır. | `Unpinning_works_while_the_week_holds_a_past_pin` | K-l1 silinirse kırmızı. |
| AC-3 | Yeni hedef pazartesiye konur → 400 `pin_not_working_day`; hiçbir şey yazılmaz. | `A_new_pin_on_a_past_day_is_still_refused` | Geçmiş gün denetimi tümden kaldırılırsa kırmızı. |
| AC-4 | Saklı pazartesi satırının ayrı ayrı günü (salı, geçmiş), saati, kapsamı ya da hedef türü değişirse → 400 (dört satır). | `A_changed_past_pin_is_still_refused` | Karşılaştırmadan ilgili alan çıkarılırsa kendi satırı kırmızı. |
| AC-5 | Sabitlemeden sonra tatil olan gelecekteki gün değişmeden gönderilince 200; aynı güne yeni satır 400. | `An_unchanged_pin_survives_a_later_holiday` | K-l1 yalnız geçmiş güne daraltılırsa kırmızı. |
| AC-6 | Saatli sabitleme, çalışma saati sonradan daralınca değişmeden 200; saati değişince 400 `pin_time_outside_hours`. | `An_unchanged_time_pin_survives_narrower_hours` | Saat denetimi değişmeyen satıra da koşarsa kırmızı. |
| AC-7 | Değişmeyen satırda istek başka `ContactId` gönderirse saklanan `ContactId` değişmez. | `An_unchanged_pin_keeps_the_stored_contact` | K-l2 yerine istek yazılırsa kırmızı. |
| AC-8 | Başka haftada saklı aynı hedefli satır "aynı" sayılmaz; onaylı ve bitmiş hafta değişmeyen listeyle de 409. | `Another_weeks_pin_is_not_a_match` + `An_approved_or_past_week_is_409_even_with_unchanged_pins` | Hafta karşılaştırması silinirse ilki, denetim hafta kontrolünün önüne alınırsa ikincisi kırmızı. |

AC-8'in ilk yarısında saklı satır elle başka haftanın anahtarıyla, ama istenen haftanın geçmiş günüyle kurulur; bu satır üretimde
oluşmaz, yalnız hafta koşulunu ölçer. CRM Application takımı tam koşar; tabanla fark yazılır.

**Ekran denemesi (CT, birleşmeden önce):** onaylanmamış haftada geçmiş güne sabitli ziyaret varken Ziyaret Planlama'da ve Ziyaret
Çalışma Alanı'nda başka bir ziyaret ileri güne taşınır ve kaydedilir; geçmiş gündeki sabitleme önizlemede uyarı olarak kalır.

## Mobil notu

`PUT api/crm/visit-plan/sessions/{id}` içindeki `dayPins` aynı kuralı kullanır. İstemci haftanın bütün sabitlemelerini göndermeyi
sürdürür; geçmiş günlü satırı ayıklamasına gerek yoktur. Alan ve kod değişmez.
