@[.antigravity/agents/backend-architect.md] @[.antigravity/agents/frontend-ui-ux.md] @[.antigravity/agents/l10n-agent.md]
WP: HCM-TIME-DL11B · Prompt HCM-TIME-DL11B-P v0.6
Repository: /home/dev/ERP-vNext · Branch: feature/hcm/task-company-time-zone-01 · Expected HEAD: <<DOLDUR: onaylı paket kod dalına alındıktan sonraki birleştirme commit'i>> · Worktree: /home/dev/ERP-vNext/.claude/worktrees/hcm-time-m24dl1-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/TimeEntryModels.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimesheetWeekReader.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerDraftWriter.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerService.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SaveTimeEntriesHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SubmitTimesheetWeekHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/RequestTimesheetCorrectionHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/AcceptTimeSuggestionHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/DismissTimeSuggestionHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/ReopenTimesheetWeekHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/StartTimerHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/StopTimerHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/UndoTimerSwitchHandler.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryAdminHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimerHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetHardeningHttpMongoTests.cs, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/Settings/index.js, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/core.js, frontend/Diten.Web/Views/TimeEntry/Settings/Index.cshtml, frontend/Diten.Web/Views/TimeEntry/Settings/_IndexL10n.cshtml, frontend/Diten.Web/Views/TimeEntry/_IndexL10n.cshtml, frontend/Diten.Web/Resources/Views/TimeEntry/Settings/SettingsIndex.*.resx, frontend/Diten.Web/Resources/Views/TimeEntry/TimeEntryIndex.*.resx, frontend/Diten.Web/tests/time-entry-t2b-admin.test.js, frontend/Diten.Web/tests/time-entry-page.test.js, frontend/Diten.Web/tests/time-entry-reason-code-bridge.test.js
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/**, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/index.js, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.HcmService/**, services/Diten.HumanCapitalService/**, services/Diten.PpmService/**, frontend/Diten.Web/Views/Shared/**, tests/architecture/**, scripts/**, .github/**
Kapsanan dilim: DL-11

Durum: TASLAK; dağıtım izni değildir. DAĞITILAMAZ: MOD-0280-FU01'in aşağıdaki sürümü onaylanana dek bu metin verilmez. Metin düzeltilmiş paket taslağına göre yazıldı (§5.6, T-50/T-51, CZ-1…CZ-11), sha256 d0be6754f4beb89ba340da5741ec3491f8352c996178c1c424f357f95fb851f5; dağıtım yetkisi bu sürüm onaylanınca doğar, sürüm değişirse CT özeti ve alıntı satırlarını yeniden doğrular. Dört metinlik tek kod hattının dördüncü (son) metnidir; sıra: HCM-TIME-DL11A → HCM-TIME-M24DL1 → HCM-TIME-M24DL2 → HCM-TIME-DL11B. HCM-TIME-DL11A bitti (PR 587); öteki üç metin `feature/hcm/task-company-time-zone-01` dalında arka arkaya, tek elde yürür; dalı ve worktree'yi M24DL1 kod sohbeti kurdu, bu iş onları sürdürür. Önkoşullar: (1) paket düzeltmesi onaylı ve onay satırı işin dalında; (2) ilk üç metnin commit'leri dalda ve CT kabulü verdi. DL-11 burada tamamlanır. İş Windows bilgisayarında, WSL içinde, kullanıcının izleyebildiği ayrı ve tek bir sohbette yürür; alt ajan açılmaz. İlk iş olarak `.antigravity/agents/backend-architect.md` okunur; sayfa adımı `.antigravity/agents/frontend-ui-ux.md`, çeviriler `.antigravity/agents/l10n-agent.md` rolüyle aynı sohbette yazılır. Push, PR, ana dala birleştirme, canlıya bağlanma yok. Onay ve inceleme satırları işin kendi dalından okunur (`execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`); `chore/ct/mg-ct-02` kullanılmaz. Dağıtım anında CT doldurur: kuyruğun ana dala kaydı, Expected HEAD, keşif satırları ve bu metnin son baytlarına bağlı ayrı "PROMPT İNCELEME KAYDI v1" <<DOLDUR: inceleme kaydının yolu@commit>>.

Önce oku (sırayla):
1. AGENTS.md
2. execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md
3. execution/domains/human-capital-management/domain-config.md
4. docs/roadmap/plans/four-modules-prereq-drafts/o11-company-time-zone.md
5. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/IWorkingHoursProvider.cs
6. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimesheetWeekReader.cs
7. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerDraftWriter.cs
8. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerService.cs
9. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SaveTimeEntriesHandler.cs
10. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SubmitTimesheetWeekHandler.cs
11. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/RequestTimesheetCorrectionHandler.cs
12. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/AcceptTimeSuggestionHandler.cs
13. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/ReopenTimesheetWeekHandler.cs
14. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/StartTimerHandler.cs
15. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/UndoTimerSwitchHandler.cs
16. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/ApplyTaskTransitionToTimerHandler.cs
17. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/CloseTimersAtLocalMidnightHandler.cs
18. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/QueryHandlers/GetMyTimesheetWeekHandler.cs
19. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TaskTransitionTimerObserver.cs
20. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimerHttpMongoTests.cs
21. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetHardeningHttpMongoTests.cs
22. frontend/Diten.Web/wwwroot/assets/js/TimeEntry/core.js
23. frontend/Diten.Web/wwwroot/assets/js/TimeEntry/Settings/index.js
24. frontend/Diten.Web/Views/TimeEntry/Settings/Index.cshtml
25. frontend/Diten.Web/Controllers/TimeEntryController.cs
26. frontend/Diten.Web/tests/time-entry-harness.js
27. frontend/Diten.Web/tests/time-entry-t2b-admin.test.js
28. frontend/Diten.Web/tests/time-entry-page.test.js
29. frontend/Diten.Web/tests/time-entry-reason-code-bridge.test.js
30. .antigravity/rules/multi-tenancy.md
31. .antigravity/rules/security-jwt.md
32. .antigravity/rules/permission-key-standard.md
33. .antigravity/rules/git-safety.md
34. .antigravity/rules/cross-module-change-consent.md
35. .antigravity/rules/code-style.md
36. .antigravity/rules/docs-organization.md
37. .antigravity/rules/handler-design.md
38. .antigravity/rules/repository-standard.md
39. .antigravity/rules/response-envelope.md
40. .antigravity/rules/pipeline-behaviors.md
41. .antigravity/rules/entity-base-template.md
42. .antigravity/rules/entity-versioning.md
43. .antigravity/rules/mongo-indexing.md
44. .antigravity/rules/api-conventions.md
45. .antigravity/rules/audit-trail-standard.md
46. .antigravity/rules/configuration-safety.md
47. .antigravity/rules/logging-observability.md
48. .antigravity/rules/localization-standard.md
49. .antigravity/rules/dynamic-localization-standard.md
50. .antigravity/rules/frontend-standards.md
51. .antigravity/rules/views-organization.md
52. .antigravity/rules/frontend-js-standard.md
53. .antigravity/rules/unauthorized-surface-standard.md
54. .antigravity/rules/page-help-and-keyboard.md
55. .antigravity/agents/frontend-ui-ux.md
56. .antigravity/agents/l10n-agent.md
57. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/QueryHandlers/GetLegalEntityTimeSettingListHandler.cs
58. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerReadModel.cs
59. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimeSuggestionReader.cs
60. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/StopTimerHandler.cs
61. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/DismissTimeSuggestionHandler.cs
62. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/TimeEntryModels.cs
63. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryAdminHttpMongoTests.cs
64. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryTestHost.cs
65. frontend/Diten.Web/Views/TimeEntry/_IndexL10n.cshtml
66. frontend/Diten.Web/Views/TimeEntry/Settings/_IndexL10n.cshtml
67. frontend/Diten.Web/wwwroot/assets/js/TimeEntry/index.js

Sözleşme yüzeyleri:
- API: «503 `TIME_LOCAL_DAY_UNAVAILABLE`, nothing» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:710), «- `GET /weeks/{weekKey}` answers the week with `Editable: false`» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:718)
- İzin: N/A — yeni uç ve izin anahtarı yok; var olan uçların kapıları değişmez
- Test: «- [ ] CZ-6» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1346), «- [ ] CZ-7» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1350), «- [ ] CZ-8» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1354), «- [ ] CZ-9» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1357), «- [ ] CZ-10» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1360), «- [ ] CZ-11» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1362)
- Sabotaj: «take the check out of one handler at a time: save, submit, correction, accept, dismiss, reopen, timer start, timer undo (eight runs)» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1431)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/hcm-time-entry-discovery-01/MOD-0280-FU01-time-entry-weekly-timesheet.txt@a1da7f2950041b51f3c09a3b2cb0fcc9c380c407 · sha256 ef71a44e2f5f768d7d8b63844acb313094c002db3c0a722e81f3a7f6796961b0
Keşif kararı 1: parent — bu işin kayıtlı modülüdür
Keşif kararı 2: parent — bu işin yetki paketidir
Keşif kararı 3: parent — time-entry bu modülün kendi ağ geçidi kaynağıdır
Keşif kararı 4: yeni — HCM-LEAVE-08 izin günü gösterimi ayrı iştir (komşu), bu işte yapılmaz

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.Platform (`services/Diten.Platform/src/`: Domain, Application, API); test projesi `services/Diten.Platform/tests/Diten.Platform.Application.Tests`
- Aggregate ve alanlar: `LegalEntityTimeSetting` ve `LegalEntityTimeSettingDto` (DL-11A alanları; değişmez, yeni alan yok); `TimesheetWeekContext`'e "okunamadı" bilgisi
- Komut ve sorgular: var olan `SaveTimeEntries`, `SubmitTimesheetWeek`, `RequestTimesheetCorrection`, `AcceptTimeSuggestion`, `DismissTimeSuggestion`, `ReopenTimesheetWeek`, `StartTimer`, `UndoTimerSwitch`, `StopTimer` komutları; yeni komut ve sorgu yok
- Validator kuralları: yeni FluentValidation doğrulayıcısı yok; yazma kuralları işleyicilerde: saat okunamadıysa 503 `TIME_LOCAL_DAY_UNAVAILABLE`, gelecek gün muafiyeti adım 1'deki gibi
- İzin anahtarları: var olan anahtarlar; yeni anahtar yok (`time-entry.settings.manage`, `mdm.legal-entities.read`)
- Response<T> ve CustomBaseController: uygulanır; denetleyici ince kalır, iş MediatR'a gider; `API/Controllers` değişmez

Hedef ajan giriş alanları (§17.4, frontend-ui-ux):
- Area ve modül: TimeEntry · Settings (var olan sayfa)
- golden_reference: slim (paket künyesi); bu sayfa DataTable değil düz form sayfasıdır, `verify_datatable_page.py` uygulanmaz
- Shell ve layout: tenant · `_LayoutTenantShell`
- Kolonlar: tüzel kişi, sayaç, son değişiklik, neden, saat dilimi (yeni: dilim ya da kiracı saati metni ve son değişiklik tarihi; kişi adı ve kimliği yok), eylem; filtre yok; enum alanı yok
- L10n anahtar seti: aşağıdaki l10n tablosu

Hedef ajan giriş alanları (§17.4, l10n-agent):
- Modül türü: kiracı, 7 dil; modül resx'i, SharedResource'a yazılmaz; `Cancel` anahtarı `SettingsIndex`'te vardır, yeniden eklenmez
- Resx yolları: `frontend/Diten.Web/Resources/Views/TimeEntry/TimeEntryIndex.{7}.resx` (yalnız `ErrLocalDayUnavailable`) ve `frontend/Diten.Web/Resources/Views/TimeEntry/Settings/SettingsIndex.{7}.resx` (diğerleri)
- Anahtar ve her dildeki metin:

| Anahtar | en | tr | fr | es | zh | ar | ru |
|---|---|---|---|---|---|---|---|
| `ErrLocalDayUnavailable` | The local date cannot be determined right now, so nothing was changed. Try again later. | Yerel tarih şu an belirlenemiyor; hiçbir şey değiştirilmedi. Daha sonra yeniden deneyin. | La date locale ne peut pas être déterminée pour le moment ; rien n’a été modifié. Réessayez plus tard. | Ahora no se puede determinar la fecha local; no se ha cambiado nada. Inténtelo más tarde. | 目前无法确定当地日期，未做任何更改。请稍后重试。 | تعذّر تحديد التاريخ المحلي حاليًا، ولم يتغيّر شيء. حاول مرة أخرى لاحقًا. | Сейчас не удаётся определить местную дату, поэтому ничего не изменено. Повторите попытку позже. |
| `ColTimeZone` | Time zone | Saat dilimi | Fuseau horaire | Zona horaria | 时区 | المنطقة الزمنية | Часовой пояс |
| `TimeZoneChange` | Change | Değiştir | Modifier | Cambiar | 更改 | تغيير | Изменить |
| `TimeZoneTenant` | Organisation time | Kuruluşun saati | Heure de l’organisation | Hora de la organización | 组织时间 | توقيت المؤسسة | Время организации |
| `TimeZonePick` | Choose a time zone | Saat dilimi seçin | Choisissez un fuseau horaire | Elija una zona horaria | 选择时区 | اختر منطقة زمنية | Выберите часовой пояс |
| `TimeZoneRemove` | Use organisation time | Kuruluşun saatini kullan | Utiliser l’heure de l’organisation | Usar la hora de la organización | 使用组织时间 | استخدام توقيت المؤسسة | Использовать время организации |
| `TimeZoneSave` | Save time zone | Saat dilimini kaydet | Enregistrer le fuseau horaire | Guardar zona horaria | 保存时区 | حفظ المنطقة الزمنية | Сохранить часовой пояс |
| `TimeZoneSaved` | Time zone saved for {0}. | {0} için saat dilimi kaydedildi. | Fuseau horaire enregistré pour {0}. | Zona horaria guardada para {0}. | 已保存 {0} 的时区。 | تم حفظ المنطقة الزمنية لـ {0}. | Часовой пояс сохранён: {0}. |
| `TimeZoneChangedOn` | Changed on {0} | Değiştirilme tarihi: {0} | Modifié le {0} | Modificado el {0} | 更改日期：{0} | تاريخ التغيير: {0} | Дата изменения: {0} |

NE: MOD-0280-FU01 DL-11, ikinci aşama: "bugün"e bağlı yazma kuralları, sonra sayfa (CZ-6…CZ-11 ve CZ-3'ün sayfa kısmı). Kapsam dışı: `Features/WorkingHours/**`, takvim, görev planı, tatil ülkesi, haftalık hatırlatma (kiracı saatinde kalır), MDM, DL-8…DL-10 (K0–K9; bu iş bittikten sonra başlar).

NEDEN: Saat okunamadığında yanlış güne kayıt yazılmamalı, çalışan sayaç durdurulmamalı ve sayaç anları silinmemelidir.

VARSAYIM (M24DL1 ve M24DL2 koduna bağlı; adım 0'da ölçülür, uymuyorsa DUR): çalışma saati sağlayıcısı fırlatmaz; `WorkingHoursResult.ZoneSource = Unreadable` döner ve `TimeZone` doludur. "Okunamadı" testte bu değerle verilir; hata fırlatan sarmalayıcı yalnız koltuk ve ayar okumalarına konur, `IWorkingHoursProvider`'a konmaz.

NASIL:
0. Ortam. `date`, `uptime`, `git rev-parse HEAD`, `git branch --show-current`, `git status --short` ve paketin `sha256sum` değeri yazılır; biri yukarıdakiyle uyuşmuyorsa dur. Kısaltmalar: `P` = services/Diten.Platform/src, `TE` = P/Diten.Platform.Application/Features/TimeEntry, `WH` = P/Diten.Platform.Application/Features/WorkingHours, `ST` = services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry, `J` = frontend/Diten.Web/wwwroot/assets/js/TimeEntry, `V` = frontend/Diten.Web/Views/TimeEntry, `R` = frontend/Diten.Web/Resources/Views/TimeEntry.
1. Yazma kuralları (arka uç). `TIME_LOCAL_DAY_UNAVAILABLE` koda eklenir; `LoadAsync` "okunamadı"yı bağlamda bildirir, fırlatmaz; `WriteRefusal` kodu döndürür; sekiz işleyici 503 verir. Açık denetim gereken yerler: `RequestTimesheetCorrectionHandler` ve `ReopenTimesheetWeekHandler` `WriteRefusal` çağırmaz, ikisine de `LoadAsync`'in hemen ardından denetim yazılır (düzeltmede açık/yürürlük denetimlerinden, yeniden açmada `InsideEditWindow`'dan önce); yeniden açmada haftadan önce okunan `PrimarySeatAsync` hata verirse de 503 döner (yakalanmayan hata değil) ve test edilir; `AcceptTimeSuggestionHandler`'da yalnız "okunamadı" denetimi `LoadAsync`'in hemen ardına eklenir, var olan `WriteRefusal` yerinde kalır (öneri listesi `LocalToday` ile süzülür, sonra denetlenirse 404 döner); `DismissTimeSuggestionHandler` `WriteRefusal` çağırmaz, ona da yalnız "okunamadı" denetimi `LoadAsync`'in hemen ardına eklenir (kapalı haftada reddetme bugünkü gibi çalışır). Sayaç: başlatma ve geri alma için `TimerService` içinde "okunamadı" bildiren AYRI bir yol açılır ve 503 verir (bugün başlatma ve geri alma her ret kodunu "aynı anda başlatma" 409 metnine çevirir; bu ayrılır); okuma modelinin, görev kancasının ve `TimerAvailability`'nin kullandığı `IsEnabledForAsync` koltuk ya da ayar hatasında bugünkü gibi FIRLATIR, `false` DÖNMEZ (okunamayan durum "sayaç kapalı" diye sunulmaz; `GET /timer` 200 ve `timerEnabled: false` vermez); `StopTimerHandler` sayacı kapattıktan SONRAKİ `_read.ReadAsync` hatasını yakalar (`OperationCanceledException` hariç), uyarı kaydı yazar (`ILogger<StopTimerHandler>`, yalnız parça kimliği; kullanıcı kimliği ve ad yazılmaz) ve kapatmayı başarılı döndürür: `StoppedSegmentId` durdurulan parça, `Timer` = `new TimerDto(true, null, null, [])` ("kapalı" denmez, çalışan parça yoktur); kapatmadan önceki hatalar yakalanmaz; `PendingCloseAsync` okuma hatasını "sayaç kapalı" SAYMAZ; başlatma ve geri alma yolunda çağrıldığında bu hata da 503 olur (koltuk ve ayar orada ikinci kez okunur), öteki çağıranlarda bugünkü gibi fırlatır. `TimerService.StartAsync` saati çalışan sayacı kapatmadan ÖNCE çözer. `TimerDraftWriter` "okunamadı"da `WeekNotWritable` dönmez, fırlatır. Görev başlatma sayaçsız başarılı kalır (testle ölçülür). Sayaç durdurma kendi parçasının diliminde çalışır. Geri çekme, düzeltme taslağı silme, onaylayan görünümü çalışır. Gelecek gün muafiyeti: taslakta aynı gün, hedef, dakika ve KAYNAKLA (toplantıda aynı `SourceRef`) duran satır; yeni ya da değişen satır muaf değil; bunun için `SaveTimeEntriesHandler`'daki gelecek gün denetimi taslak satırlar (`existing`) okunduktan SONRAYA alınır. `TimerDraftWriter` onaylı haftada da fırlatır; paketteki bilinen sınırdır, düzeltilmez. Eski açıklamalar: `TimesheetWeekReader.cs` ("tenant-zone calendar") ve `TimerService.cs` ("R3: the tenant's") kişinin saatini anlatacak biçimde düzeltilir; izinli olmayan dosyalardaki benzerleri yalnız rapora yazılır. Aynı commit'te `core.js` eşlemesi (`ErrLocalDayUnavailable`), `_IndexL10n.cshtml` ve 7 `TimeEntryIndex` resx (köprü testi ister). Yeni `TimeEntryIndex` kayıtları var olanlar gibi tek satır (`<data …><value>…</value></data>`) yazılır: köprü testi iki etiket arasında boşluk kabul etmez. Commit: `feat(time-entry): refuse day-dependent writes when the company zone is unreadable`.
2. Arka uç testleri ve bozma testleri (kiracı UTC, biri İstanbul biri Madrid şirketi; "okunamadı" yalnız testteki sarmalayıcıyla; koltuk ve ayar okuma hatası da testteki sarmalayıcıyla: sağlayıcı da aynı ayar okumasını kullandığı için ayar sarmalayıcısı saati de "okunamadı" yapar, bu beklenen davranıştır; CZ-8 sayaç durdurma "okunamadı", koltuk hatası ve ayar hatasıyla ayrı ayrı koşulur ve yanıt başarılıdır; koltuk ve ayar hatasında `GET /timer` yanıtının 200 ve `timerEnabled: false` OLMADIĞI de ölçülür). Commit: `test(time-entry): CZ-7..CZ-11`.
3. Sayfa: var olan şirket tablosuna "Saat dilimi" sütunu, "Değiştir", tarayıcıdan `Intl.supportedValuesOf` listesiyle aranabilir seçim (son söz sunucuda), boşsa kiracı saati metni, ülkeden öneri yok; uç `PUT /TimeEntry/api/settings/legal-entities/{id}/time-zone`, gövde tam olarak `{ expectedVersion, timeZoneId }`; "Kuruluşun saatini kullan" `timeZoneId: null` değerini AÇIKÇA gönderir (alan gövdede yoksa sunucu 400 `TIME_ZONE_INVALID` verir), JS testi gövdenin tam eşitliğini ölçer; sürüm sayaç anahtarıyla ortaktır (kayıt yoksa 0), çakışma 409 `TIMER_SWITCH_CONCURRENCY_CONFLICT`; `TIME_ZONE_INVALID` → `ErrTimeZoneInvalid` eşlemesi 7 dilde hazırdır, yeniden eklenmez; tablo 6 sütun olur, `J/Settings/index.js` içindeki `colSpan = 5` de 6 yapılır; saat dilimiyle açılan satırda sayaç için "hiç" (`instant()` boş tarihte bugün zaten `NeverChanged` yazar: yeni kod gerekmez, test ve bozma testi gerekir); son değişiklik tarihi (`timeZoneChangedAtUtc`; `TimeZoneChangedOn` metniyle; saat dilimi hiç değişmediyse tarih yok); değiştirenin adı da `timeZoneChangedByUserId` değeri de sayfaya yazılmaz (hücre metni, `title`, `data-*` dahil); 7 dil. `putSwitch` bugünkü gibi `PUT` yanıtını satırın yerine koyar; yeni sürüm numarası ve tarih o yanıttan gelir, liste yeniden okunmaz. "Okunamadı" durumunda yüklenen hafta kilitlidir ve var olan bant nedeni yazar; reddedilen kayıtta (503) hafta yeniden yüklenmez ve yazılan metin yerinde kalır. `J/index.js` değişmez. Şirket adları için var olan `mdm.legal-entities.read`. Web vekili genel yoludur, değişmez. Commit: `feat(web): company time zone in Time Entry settings`.
4. JS testleri ve bozma testleri. `time-entry-t2b-admin.test.js`'e açık bir denetim yazılır: yeni `SettingsIndex` anahtarlarının her biri 7 dilde dolu, İngilizce dışında İngilizceden farklı ve `Settings/_IndexL10n.cshtml`'de `["K"] = Localizer["K"].Value` biçiminde; yer tutucular (`{0}`) 7 dilde aynı (var olan testler yalnız hatırlatma anahtarlarını ve `TimeEntryIndex`'i denetler). Commit: `test(web): CZ-6, CZ-7 page`.
Her adım kendi yerel commit'idir: yalnız açık dosya yoluyla `git add <yol>` (`-A`, `.`, klasör yok); push yok.
İzinli yeni dosya adları paketlerde yazılı değildir; "[yeni]" diye verilen adlar öneridir, klasör bağlayıcıdır.

YAPMA: `WorkingHours`, görev ve takvim kodunu, `J/index.js`'i değiştirme. Kayıtlı satırın günü, haftanın `TimeZoneId`'si ve sayaç parçaları yeniden yazılmaz. `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` dokunulmaz. `.env`, `appsettings*`, gizli ayar dosyaları açılmaz. İndirme ve ağ komutu yok. `npm ci`, `npm install` yok. Paylaşılan Mongo (27017) kullanılmaz; yalnız testlerin kendi geçici mongod'u. Kapsam dışı bir dosya gerekiyorsa değiştirilmez.

DOĞRULA: kabul ölçütleri ve her birinin bozma testi aşağıdadır. Her bozma testi tek başına uygulanır, kırmızı görülür, geri alınır, yeşil görülür; bozuk kod commit edilmez.
| Ölçüt | Bozma testi → beklenen kırmızı |
|---|---|
| CZ-6 sayfa saat dilimini ve son değişiklik tarihini gösterir; boşsa kiracı metni; 7 dil | bir dilden yeni bir `SettingsIndex` anahtarı silinir → adım 4'ün denetimi kırmızı |
| CZ-6 hücrede dilim ve tarih yazar | tarih hücreye yazılmaz |
| CZ-6 dilimi boş şirkette kiracı saati metni yazar | boş dilimde metin yazılmaz |
| CZ-6 yer tutucular 7 dilde aynı | bir dilde `TimeZoneChangedOn` metninden `{0}` silinir → adım 4'ün denetimi kırmızı |
| CZ-6 sayfada değiştirenin adı ve kimliği yok (liste ve `PUT` sahte yanıtı bilinen bir kimlik taşır; `#tsSwitches` içeriğinin tamamında, öznitelikler dahil, aranır) | hücreye `timeZoneChangedByUserId` yazılır |
| CZ-6 kayıttan sonra tarih ve sürüm güncel; ikinci kayıt 409 almaz | satır eski sürümle kalır |
| CZ-6 saat dilimi hiç değişmediyse tarih yok | boş tarihte tarih metni gösterilir |
| CZ-6 "Kuruluşun saatini kullan" gövdede `timeZoneId: null` taşır | alan `undefined` gönderilir |
| CZ-3 sayfa: saat dilimiyle açılan satırda tarih yerine "hiç" | `changedAtUtc` boşken tarih biçimlenir |
| CZ-7 kaydet, gönder, düzelt, kabul, öneri reddi, yeniden aç, sayaç başlat, geri al: 503, hiçbir şey yazılmaz | denetim her işleyiciden tek tek kaldırılır (sekiz koşu); kaydette ve gönderde iki denetim (taslak yeniden hesabından önceki ve sonraki) BİRLİKTE kaldırılır |
| CZ-7 reddedilen başlatma ya da geri almadan sonra öteki sayaç çalışıyor | saat okuma kapatmanın arkasına alınır |
| CZ-7 başlatma ve geri almada koltuk ya da ayar okuma hatası 503 | "sayaç kapalı" sayılır |
| CZ-7 yalnız `PendingCloseAsync` içindeki ikinci okuma düşerse de 503 | oradaki çeviri kaldırılır |
| CZ-7 yeniden açmada koltuk okuma hatası 503 | yakalama kaldırılır |
| CZ-7 geri çekme, taslak silme, onaylayan görünümü çalışır | `LoadAsync` fırlatır |
| CZ-7 sayfa (a): `editable: false` ve kodla yüklenen hafta kilitli, bant nedeni yazar | `core.js` eşlemesi silinir |
| CZ-7 sayfa (b): kayıt 503 alırsa neden yazılır, metin yerinde, haftayı yeniden okuyan istek yok | test sayfanın geçici bozulmuş kopyasında 503'ten sonra haftayı yeniden yükler (`J/index.js` geçici değişir, geri alınır, commit edilmez) |
| CZ-8 sayaç durur, anlar silinmez, taslak sonraki kayıtta yazılır | "okunamadı" "hafta yazılamaz" sayılır |
| CZ-8 koltuk ya da ayar hatasında sayaç durur: parça kapanır, yanıt başarılı, uyarı kaydı yazılır | `StopTimerHandler` içindeki yakalama kaldırılır |
| CZ-8 koltuk ya da ayar hatasında `GET /timer`, 200 ve `timerEnabled: false` dönmez | `IsEnabledForAsync` hatayı yakalayıp `false` döner |
| CZ-9 batıya geçişten sonra değişmeyen satırla kayıt olur | muafiyet kaldırılır |
| CZ-9 yeni ya da değişen satır `TIME_ENTRY_FUTURE_DATE` | muafiyet bütün satırlara açılır |
| CZ-9 taslakta aynı gün, hedef ve dakikada sayaç satırı varken yeni elle satır da reddedilir | eşleşmeden kaynak çıkarılır |
| CZ-10 haftalar ve düzenleme pencereleri kişiye göre (2027-01-10 Pazar 22.30 UTC, kış saati: İstanbul yeni, Madrid eski haftada) | pencere kiracı saatiyle hesaplanır |
| CZ-11 sayaç başladığı dilimin gece yarısında kapanır; ayar ya da koltuk değişince günü ve dilimi aynı | sayaç güncel dilimle kapatılır |
Test komutları (Windows bilgisayarında WSL; hepsi dal kökünden, `cd` yok; aynı anda bütün hatlarda tek ağır koşu, sıra kuleden alınır, süreç listesi rapora yazılır):
```bash
export DITEN_TEST_MONGOD=/opt/mongodb-7.0.28/bin/mongod
export DITEN_FU02_MONGOD_PATH="$DITEN_TEST_MONGOD"
export MSBUILDDISABLENODEREUSE=1
test -x "$DITEN_TEST_MONGOD" && "$DITEN_TEST_MONGOD" --version
dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj --no-restore -m:2 -p:UseSharedCompilation=false
dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-restore -m:2 -p:UseSharedCompilation=false
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build --filter "FullyQualifiedName~Diten.Platform.Application.Tests.TimeEntry|FullyQualifiedName~TaskPlanCalendarHttpMongoTests"
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build
dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj --no-restore -m:2 -p:UseSharedCompilation=false
dotnet build frontend/Diten.Web/Diten.Web.csproj --no-restore -m:2 -p:UseSharedCompilation=false
# node_modules bağı kurulduktan sonra (aşağıdaki not); sonraki iki satır
npm --prefix frontend/Diten.Web test -- tests/time-entry-t2b-admin.test.js tests/time-entry-page.test.js tests/time-entry-reason-code-bridge.test.js
npm --prefix frontend/Diten.Web test
# TABAN = adım 0'da ölçülen başlangıç HEAD'i (Expected HEAD); işlenmiş commit'ler de ölçülsün diye; alttaki satırla aynı kabuk çağrısında atanır, atanmamışsa komut düşer
git status --short && git diff --check "${TABAN:?baslangic HEAD degeri atanmamis}"..HEAD
```
Geri yükleme: `--no-restore` proje varlık dosyası olmadığı için düşerse yalnız yerel önbellekten geri yüklenir (`dotnet restore <proje> -s "$HOME/.nuget/packages"`). Önbellek yetmezse DUR; paket indirilmez.
Başlamadan önce aynı süzgeçli ve tam takım koşuları bir kez alınır ("önce" sayıları); işten sonraki kırmızılar bunlarla karşılaştırılır. Atlanan test ayrı sayılır, geçti sayılmaz. Sıfır test koşan süzgeç kanıt değildir.
Sayfa testlerinin `node_modules` klasörü: kurulum ve indirme YOK. Kaynak `/home/dev/ERP-vNext/.claude/worktrees/hcm-leave-dl1-pr/frontend/Diten.Web/node_modules`; önce iki ağacın `frontend/Diten.Web/package-lock.json` özeti karşılaştırılır (farklıysa DUR). `frontend/Diten.Web/node_modules` yoksa oraya geçici simgesel bağ kurulur (`ln -s`); bağ stage edilmez, kaynak klasöre yazılmaz, iş bitince yalnız bağ kaldırılır (`unlink`). Bağ kuruluyken `git status --short` onu `??` diye gösterir, bu beklenir; son durum ölçümü bağ kaldırıldıktan sonra alınır. Bağla testler koşmazsa JS testleri "KOŞMADI" raporlanır ve iş KABUL EDİLMEMİŞ sayılır. RESX anahtar eşliği 7 dilde salt-okunur karşılaştırmayla ölçülür (beklenen iki `TAMAM`):
```bash
python3 - <<'PY'
import re, pathlib
d = pathlib.Path("frontend/Diten.Web/Resources/Views/TimeEntry")
v = {l: dict(re.findall(r'<data name="([^"]+)"[^>]*><value>([\s\S]*?)</value>', (d / f"TimeEntryIndex.{l}.resx").read_text(encoding="utf-8"))) for l in ["en","tr","fr","es","zh","ar","ru"]}
keys = ['ErrLocalDayUnavailable']
bad = [l for l in v if set(v[l]) != set(v["en"]) or any(not v[l].get(k) or (l != "en" and v[l][k] == v["en"].get(k)) for k in keys)]
print("HATA" if bad else "TAMAM", bad)
PY
```
```bash
python3 - <<'PY'
import re, pathlib
d = pathlib.Path("frontend/Diten.Web/Resources/Views/TimeEntry/Settings")
v = {l: dict(re.findall(r'<data name="([^"]+)"[^>]*>\s*<value>([\s\S]*?)</value>', (d / f"SettingsIndex.{l}.resx").read_text(encoding="utf-8"))) for l in ["en","tr","fr","es","zh","ar","ru"]}
keys = ['ColTimeZone', 'TimeZoneChange', 'TimeZoneTenant', 'TimeZonePick', 'TimeZoneRemove', 'TimeZoneSave', 'TimeZoneSaved', 'TimeZoneChangedOn']
bad = [l for l in v if set(v[l]) != set(v["en"]) or any(not v[l].get(k) or (l != "en" and v[l][k] == v["en"].get(k)) for k in keys) or any(sorted(re.findall(r'\{\d+\}', v[l].get(k, ""))) != sorted(re.findall(r'\{\d+\}', v["en"].get(k, ""))) for k in keys)]
print("HATA" if bad else "TAMAM", bad)
PY
```
`frontend/Diten.Web.Tests` ve ui-compliance bu metinde koşulmaz; dal gönderilmeden önce kule koşar. El denemesi ve canlı sunucu bu işte yoktur; dağıtım sırası önce Platform, sonra Web (CT işi).

Durma koşulları: başlangıç ölçümü uyuşmuyor, ağaç kirli ya da önceki metnin commit'leri dalda yok; izinli listede olmayan bir dosyanın değişmesi gerekiyor (mevcut bir koruma testinin beklentisi dahil); paketle kod çelişiyor; indirme ya da ağ gerekiyor; mongod yok; bir bozma testi yeşil kalıyor ve test güçlendirilemiyor; paket düzeltmesi onaylı değil, ya da sayfadaki tarihi, sayaç durdurmayı, öneri reddini veya gelecek gün muafiyetini bu metinden farklı tanımlıyor. Ayrıca: görev başlatmanın sayaçsız başarılı kalması gözlemci ya da geçiş işleyicisinde değişiklik istiyor. Durunca yapılan commit'ler korunur, dosya, satır ve gerekçe raporlanır.

Rapor formatı: Türkçe; son mesajda ve başka dosya açmadan:
1. Ölçülen depo, dal, başlangıç HEAD'i, bitiş HEAD'i, paket sha256'sı, model ve effort, başlangıç ve bitiş saati, `uptime`.
2. Commit listesi (kimlik, başlık, dosyalar); izinli listeye karşı `git diff --name-only <Expected HEAD>..HEAD` çıktısı.
3. Kabul tablosu: ölçüt · GEÇTİ / KALDI / KOŞMADI · kanıtlayan test adı.
4. Bozma testi tablosu: kural · kırılan satır · kırmızı olan test adı ve düşen assert satırı · geri alındıktan sonraki yeşil sonuç. Yeşil kalan bozma testi BAŞARISIZ sayılır.
5. Test ve build komutları, önce ve sonra sayıları (geçen / kalan / atlanan).
6. Varsayımlar, sapmalar, pakette ya da kodda bulunan çelişkiler, koşmayan adımlar, açık kalanlar.
"Bitti" yalnız her ölçüt ve her bozma testi kanıtlıysa yazılır.
