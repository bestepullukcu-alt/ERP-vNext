@[.antigravity/agents/backend-architect.md]
WP: HCM-TIME-DL11B · Prompt HCM-TIME-DL11B-P v0.1
Repository: <<DOLDUR: dağıtımda doldurulur>> · Branch: feature/hcm/company-time-zone-01 · Expected HEAD: <<DOLDUR: dağıtımda doldurulur>> · Worktree: <<DOLDUR: dağıtımda doldurulur>>
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/TimeEntryModels.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimesheetWeekReader.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerDraftWriter.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerService.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SaveTimeEntriesHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SubmitTimesheetWeekHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/RequestTimesheetCorrectionHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/AcceptTimeSuggestionHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/ReopenTimesheetWeekHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/StartTimerHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/UndoTimerSwitchHandler.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryAdminHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimerHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetHardeningHttpMongoTests.cs, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/Settings/index.js, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/core.js, frontend/Diten.Web/Views/TimeEntry/Settings/Index.cshtml, frontend/Diten.Web/Views/TimeEntry/Settings/_IndexL10n.cshtml, frontend/Diten.Web/Views/TimeEntry/_IndexL10n.cshtml, frontend/Diten.Web/Resources/Views/TimeEntry/Settings/SettingsIndex.*.resx, frontend/Diten.Web/Resources/Views/TimeEntry/TimeEntryIndex.*.resx, frontend/Diten.Web/tests/time-entry-t2b-admin.test.js, frontend/Diten.Web/tests/time-entry-page.test.js, frontend/Diten.Web/tests/time-entry-reason-code-bridge.test.js
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/**, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/index.js, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.HcmService/**, services/Diten.HumanCapitalService/**, services/Diten.PpmService/**, frontend/Diten.Web/Views/Shared/**, tests/architecture/**, scripts/**, .github/**
Kapsanan dilim: DL-11

Durum: TASLAK; dağıtım izni değildir. Yetki belgesi MOD-0280-FU01, sha256 a518008972cd6985895819ea23b169014993999a620065286741deae2c8ad2aa (§5.6, T-50/T-51, CZ-1…CZ-11). Dört metinlik tek kod hattının dördüncü (son). metnidir; sıra: HCM-TIME-DL11A → HCM-TIME-M24DL1 → HCM-TIME-M24DL2 → HCM-TIME-DL11B. Hepsi aynı dalda (`chore/ct/mg-ct-02` ucundan açılan `feature/hcm/company-time-zone-01`), arka arkaya, tek elde yürür; dalı ve worktree'yi CT kurar. Önkoşul: ilk üç metnin commit'leri dalda ve CT kabulü verdi. DL-11 burada tamamlanır. İş Windows bilgisayarında, WSL içinde, kullanıcının izleyebildiği ayrı ve tek bir sohbette yürür; alt ajan açılmaz. İlk iş olarak `.antigravity/agents/backend-architect.md` okunur. Push, PR, ana dala birleştirme, canlıya bağlanma yok.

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

Sözleşme yüzeyleri:
- API: «503 `TIME_LOCAL_DAY_UNAVAILABLE`, nothing written» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:707), «- `GET /weeks/{weekKey}` answers the week with `Editable: false`» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:713)
- İzin: N/A — yeni uç ve izin anahtarı yok; var olan uçların kapıları değişmez
- Test: «- [ ] CZ-6» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1331), «- [ ] CZ-7» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1334), «- [ ] CZ-8» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1337), «- [ ] CZ-9» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1338), «- [ ] CZ-10» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1340), «- [ ] CZ-11» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1342)
- Sabotaj: «take the check out of one handler at a time: save, submit, correction, accept, reopen, timer start, timer undo (seven runs)» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1411)

NE: MOD-0280-FU01 DL-11, ikinci aşama: "bugün"e bağlı yazma kuralları, sonra sayfa (CZ-6…CZ-11 ve CZ-3'ün sayfa kısmı). Kapsam dışı: `Features/WorkingHours/**`, takvim, görev planı, tatil ülkesi, haftalık hatırlatma (kiracı saatinde kalır), MDM, DL-8…DL-10 (K0–K9; bu iş bittikten sonra başlar).

NEDEN: Saat okunamadığında yanlış güne kayıt yazılmamalı, çalışan sayaç durdurulmamalı ve sayaç anları silinmemelidir.

NASIL:
0. Ortam. `date`, `uptime`, `git rev-parse HEAD`, `git branch --show-current`, `git status --short` ve paketin `sha256sum` değeri yazılır; biri yukarıdakiyle uyuşmuyorsa dur. Kısaltmalar: `P` = services/Diten.Platform/src, `TE` = P/Diten.Platform.Application/Features/TimeEntry, `WH` = P/Diten.Platform.Application/Features/WorkingHours, `ST` = services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry, `J` = frontend/Diten.Web/wwwroot/assets/js/TimeEntry, `V` = frontend/Diten.Web/Views/TimeEntry, `R` = frontend/Diten.Web/Resources/Views/TimeEntry.
1. Yazma kuralları (arka uç). `TIME_LOCAL_DAY_UNAVAILABLE` koda eklenir; `LoadAsync` "okunamadı"yı bildirir, fırlatmaz; `WriteRefusal` kodu döndürür; yedi işleyici 503 verir (bugün başlatma ve geri alma her ret kodunu "aynı anda başlatma" 409 metnine çevirir; bu ayrılır). `TimerService.StartAsync` saati çalışan sayacı kapatmadan ÖNCE çözer; bu iki komutta koltuk ya da ayar okuma hatası da 503, "sayaç kapalı" değil. `TimerDraftWriter` "okunamadı"da `WeekNotWritable` dönmez, fırlatır. Görev başlatma sayaçsız başarılı kalır (testle ölçülür). Sayaç durdurma kendi parçasının diliminde çalışır. Geri çekme, düzeltme taslağı silme, onaylayan görünümü çalışır. Gelecek gün muafiyeti: taslakta aynı gün, hedef ve dakikayla duran satır; yeni ya da değişen satır muaf değil. Aynı commit'te `core.js` eşlemesi, `_IndexL10n.cshtml` ve 7 `TimeEntryIndex` resx (köprü testi ister). Commit: `feat(time-entry): refuse day-dependent writes when the company zone is unreadable`.
2. Arka uç testleri ve bozma testleri (kiracı UTC, biri İstanbul biri Madrid şirketi; "okunamadı" yalnız testteki sarmalayıcıyla). Commit: `test(time-entry): CZ-7..CZ-11`.
3. Sayfa: var olan şirket tablosuna "Saat dilimi" sütunu, "Değiştir", tarayıcıdan `Intl.supportedValuesOf` listesiyle aranabilir seçim (son söz sunucuda), boşsa kiracı saati metni, ülkeden öneri yok; saat dilimiyle açılan satırda sayaç için "hiç"; 7 dil. Kilitli haftada var olan bant nedeni yazar, yazılan metin kalır. Şirket adları için var olan `mdm.legal-entities.read`. Web vekili genel yoludur, değişmez. Commit: `feat(web): company time zone in Time Entry settings`.
4. JS testleri ve bozma testleri. Commit: `test(web): CZ-6, CZ-7 page`.
Her adım kendi yerel commit'idir: yalnız açık dosya yoluyla `git add <yol>` (`-A`, `.`, klasör yok); push yok.
İzinli yeni dosya adları paketlerde yazılı değildir; "[yeni]" diye verilen adlar öneridir, klasör bağlayıcıdır.

YAPMA: `WorkingHours`, görev ve takvim kodunu, `J/index.js`'i değiştirme. Kayıtlı satırın günü, haftanın `TimeZoneId`'si ve sayaç parçaları yeniden yazılmaz. `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` dokunulmaz. `.env`, `appsettings*`, gizli ayar dosyaları açılmaz. İndirme ve ağ komutu yok. `npm ci`, `npm install` yok: `npm ci --ignore-scripts` için sahibin AYRICA izni gerekir ve bu izin henüz verilmedi. Paylaşılan Mongo (27017) kullanılmaz; yalnız testlerin kendi geçici mongod'u. Kapsam dışı bir dosya gerekiyorsa değiştirilmez.

DOĞRULA: kabul ölçütleri ve her birinin bozma testi aşağıdadır. Her bozma testi tek başına uygulanır, kırmızı görülür, geri alınır, yeşil görülür; bozuk kod commit edilmez.
| Ölçüt | Bozma testi → beklenen kırmızı |
|---|---|
| CZ-6 sayfa saat dilimini, kimin ne zaman değiştirdiğini gösterir; boşsa kiracı metni; 7 dil. "Kim" için aşağıdaki durma koşuluna bak | bir dilden anahtar silinir |
| CZ-3 sayfa: saat dilimiyle açılan satırda tarih yerine "hiç" | `changedAtUtc` boşken tarih biçimlenir |
| CZ-7 kaydet, gönder, düzelt, kabul, yeniden aç, sayaç başlat, geri al: 503, hiçbir şey yazılmaz | denetim her işleyiciden tek tek kaldırılır (yedi koşu) |
| CZ-7 reddedilen başlatma ya da geri almadan sonra öteki sayaç çalışıyor | saat okuma kapatmanın arkasına alınır |
| CZ-7 koltuk ya da ayar okuma hatası 503 | "sayaç kapalı" sayılır |
| CZ-7 geri çekme, taslak silme, onaylayan görünümü çalışır | `LoadAsync` fırlatır |
| CZ-7 sayfa haftayı kilitli gösterir, nedeni yazar, metin kalır | `core.js` eşlemesi silinir |
| CZ-8 sayaç durur, anlar silinmez, taslak sonraki kayıtta yazılır | "okunamadı" "hafta yazılamaz" sayılır |
| CZ-9 batıya geçişten sonra değişmeyen satırla kayıt olur | muafiyet kaldırılır |
| CZ-9 yeni ya da değişen satır `TIME_ENTRY_FUTURE_DATE` | muafiyet bütün satırlara açılır |
| CZ-10 haftalar ve düzenleme pencereleri kişiye göre | pencere kiracı saatiyle hesaplanır |
| CZ-11 sayaç başladığı dilimin gece yarısında kapanır; ayar ya da koltuk değişince günü ve dilimi aynı | sayaç güncel dilimle kapatılır |
Test komutları (Windows bilgisayarında WSL; hepsi dal kökünden, `cd` yok; aynı anda en çok iki ağır koşu, süreç listesi rapora yazılır):
```bash
export DITEN_TEST_MONGOD="<testlerin mongod 7.0 ikilisi; yol dağıtımda verilir>"
test -x "$DITEN_TEST_MONGOD" && "$DITEN_TEST_MONGOD" --version
dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj --no-restore
dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-restore
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build --filter "FullyQualifiedName~Diten.Platform.Application.Tests.TimeEntry|FullyQualifiedName~TaskPlanCalendarHttpMongoTests"
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build
dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj --no-restore
# yalnız frontend/Diten.Web/node_modules hazırsa (aşağıdaki izin notu)
dotnet build frontend/Diten.Web/Diten.Web.csproj --no-restore
npm --prefix frontend/Diten.Web test -- tests/time-entry-t2b-admin.test.js tests/time-entry-page.test.js tests/time-entry-reason-code-bridge.test.js
npm --prefix frontend/Diten.Web test
git status --short && git diff --check
```
Geri yükleme: `--no-restore` proje varlık dosyası olmadığı için düşerse yalnız yerel önbellekten geri yüklenir (`dotnet restore <proje> -s "$HOME/.nuget/packages"`). Önbellek yetmezse DUR; paket indirilmez.
Başlamadan önce aynı süzgeçli ve tam takım koşuları bir kez alınır ("önce" sayıları); işten sonraki kırmızılar bunlarla karşılaştırılır. Atlanan test ayrı sayılır, geçti sayılmaz. Sıfır test koşan süzgeç kanıt değildir.
İzin notu: CZ-6 ve sayfa bozma testleri `node_modules` ister. Dağıtımdan önce sahip izni ve hazır `node_modules` yoksa: arka uç adımları (1–2) yapılır, sayfa kodu yazılır, JS testleri "KOŞMADI" raporlanır ve iş KABUL EDİLMEMİŞ sayılır. İndirme yapılmaz. RESX anahtar eşliği 7 dilde salt-okunur bir karşılaştırmayla ölçülür.
El denemesi ve canlı sunucu bu işte yoktur; dağıtım sırası önce Platform, sonra Web (CT işi).

Durma koşulları: başlangıç ölçümü uyuşmuyor, ağaç kirli ya da önceki metnin commit'leri dalda yok; izinli listede olmayan bir dosyanın değişmesi gerekiyor (mevcut bir koruma testinin beklentisi dahil); paketle kod çelişiyor; indirme ya da ağ gerekiyor; mongod yok; bir bozma testi yeşil kalıyor ve test güçlendirilemiyor; CZ-6'daki "kim değiştirdi" için kişi adı gerekiyor: paket listeye yalnız üç alan (kimlik dahil) ekliyor ve ad kaynağı saymıyor; ham kimlik gösterilmez, ad kaynağı izinli listede bulunamazsa o kısım yazılmaz, CT'ye sorulur ve öteki işler bitirilir. Ayrıca: görev başlatmanın sayaçsız başarılı kalması gözlemci ya da geçiş işleyicisinde değişiklik istiyor. Durunca yapılan commit'ler korunur, dosya, satır ve gerekçe raporlanır.

Rapor formatı: Türkçe; son mesajda ve başka dosya açmadan:
1. Ölçülen depo, dal, başlangıç HEAD'i, bitiş HEAD'i, paket sha256'sı, model ve effort, başlangıç ve bitiş saati, `uptime`.
2. Commit listesi (kimlik, başlık, dosyalar); izinli listeye karşı `git diff --name-only <Expected HEAD>..HEAD` çıktısı.
3. Kabul tablosu: ölçüt · GEÇTİ / KALDI / KOŞMADI · kanıtlayan test adı.
4. Bozma testi tablosu: kural · kırılan satır · kırmızı olan test adı ve düşen assert satırı · geri alındıktan sonraki yeşil sonuç. Yeşil kalan bozma testi BAŞARISIZ sayılır.
5. Test ve build komutları, önce ve sonra sayıları (geçen / kalan / atlanan).
6. Varsayımlar, sapmalar, pakette ya da kodda bulunan çelişkiler, koşmayan adımlar, açık kalanlar.
"Bitti" yalnız her ölçüt ve her bozma testi kanıtlıysa yazılır.
