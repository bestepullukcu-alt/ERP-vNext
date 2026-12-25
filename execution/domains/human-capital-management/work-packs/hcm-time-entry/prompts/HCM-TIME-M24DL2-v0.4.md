@[.antigravity/agents/backend-architect.md]
WP: HCM-TIME-M24DL2 · Prompt HCM-TIME-M24DL2-P v0.4
Repository: <<DOLDUR: dağıtımda doldurulur>> · Branch: feature/hcm/company-time-zone-01 · Expected HEAD: <<DOLDUR: dağıtımda doldurulur>> · Worktree: <<DOLDUR: dağıtımda doldurulur>>
Risk: HIGH · §9.1 sinyalleri: sözleşme, kiracı, modüller-arası-yazma
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/**, services/Diten.Platform/src/Diten.Platform.Domain/Repositories/ITimeEntryRepositories.cs, services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TimeEntryRepositories.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tasks/TaskPlanCalendarHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetReadBatchHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetHardeningHttpMongoTests.cs
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/**, services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tasks/TaskCalendarGuardTests.cs, frontend/Diten.Web/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.HcmService/**, services/Diten.HumanCapitalService/**, services/Diten.PpmService/**, frontend/Diten.Web/Views/Shared/**, tests/architecture/**, scripts/**, .github/**
Kapsanan dilim: DL-2

Durum: TASLAK; dağıtım izni değildir. Yetki belgesi MOD-0024, sha256 a8cbf441f9b9291a0b4036ad3f1e2660a21b87fcf0a400833e27041d5695d855 (§22 madde D, §23, §24). Dört metinlik tek kod hattının üçüncü. metnidir; sıra: HCM-TIME-DL11A → HCM-TIME-M24DL1 → HCM-TIME-M24DL2 → HCM-TIME-DL11B. Hepsi aynı dalda (`chore/ct/hcm-time-dl11a-start` ucundan açılan `feature/hcm/company-time-zone-01`), arka arkaya, tek elde yürür; dalı ve worktree'yi CT kurar. Önkoşul: HCM-TIME-M24DL1 commit'leri dalda ve CT kabulü verdi. Bu metinden sonra HCM-TIME-DL11B bitmeden dal dağıtılmaz: zaman yazma uçları "okunamadı"da henüz reddetmez. İş Windows bilgisayarında, WSL içinde, kullanıcının izleyebildiği ayrı ve tek bir sohbette yürür; alt ajan açılmaz. İlk iş olarak `.antigravity/agents/backend-architect.md` okunur. Push, PR, ana dala birleştirme, canlıya bağlanma yok. Onay ve inceleme satırları `chore/ct/hcm-time-dl11a-start` dalından okunur (`execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`); `chore/ct/mg-ct-02` kullanılmaz. Dağıtım anında CT doldurur: kuyruğun ana dala kaydı, Repository, Expected HEAD ve Worktree. Bu metnin son baytlarına bağlı ayrı "PROMPT İNCELEME KAYDI v1" vardır; kaydın yolu ve commit'i metne yazılmaz, kapıya `--review` ile verilir ve dağıtım mesajında bildirilir.

Önce oku (sırayla):
1. AGENTS.md
2. execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md
3. docs/roadmap/plans/four-modules-prereq-drafts/o11-mod-0024-addendum.md
4. docs/roadmap/plans/four-modules-prereq-drafts/o11-company-time-zone.md
5. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/IWorkingHoursProvider.cs
6. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs
7. services/Diten.Platform/src/Diten.Platform.Domain/Repositories/ITimeEntryRepositories.cs
8. services/Diten.Platform/src/Diten.Platform.Infrastructure/Persistence/Repositories/TimeEntryRepositories.cs
9. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/Calendar/GetMyWorkCalendarHandler.cs
10. services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/Handlers/CommandHandlers/TaskItemTransitionHandlers.cs
11. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimesheetWeekReader.cs
12. services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tasks/TaskPlanCalendarHttpMongoTests.cs
13. services/Diten.Platform/tests/Diten.Platform.Application.Tests/Tasks/TaskCalendarGuardTests.cs
14. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetReadBatchHttpMongoTests.cs
15. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimesheetHardeningHttpMongoTests.cs
16. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryTestHost.cs
17. .antigravity/rules/multi-tenancy.md
18. .antigravity/rules/security-jwt.md
19. .antigravity/rules/permission-key-standard.md
20. .antigravity/rules/git-safety.md
21. .antigravity/rules/cross-module-change-consent.md
22. .antigravity/rules/code-style.md
23. .antigravity/rules/docs-organization.md
24. .antigravity/rules/handler-design.md
25. .antigravity/rules/repository-standard.md
26. .antigravity/rules/response-envelope.md
27. .antigravity/rules/pipeline-behaviors.md
28. .antigravity/rules/entity-base-template.md
29. .antigravity/rules/entity-versioning.md
30. .antigravity/rules/mongo-indexing.md
31. .antigravity/rules/api-conventions.md
32. .antigravity/rules/audit-trail-standard.md
33. .antigravity/rules/configuration-safety.md
34. .antigravity/rules/logging-observability.md

Sözleşme yüzeyleri:
- API: «- `WorkingHoursResult` yalnız **ekleme** alır» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1092)
- İzin: N/A — yeni uç ve izin anahtarı yok; takvim ve görev planı var olan kapılarıyla kalır
- Test: «| D2-1 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1119), «| D2-2 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1120), «| D2-3 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1121), «| D2-4 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1122), «| D2-5 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1123), «| D2-6 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1124), «| D2-7 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1125), «| D2-8 » (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1126)
- Sabotaj: «Şirket basamağı atlanır» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1119), «Hata yakalanıp "kiracı" denir (altı koşu)» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1124)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/hcm-time-entry-discovery-01/MOD-0024-task-checklist-engine.txt@61cc64dff57c7a4a70210a0d8315c1a32260c9d0 · sha256 1379d906a23e004817edbcc09258ac47bacded829de73b1deed51a9ee938f34c
Keşif kararı 1: parent — işin kendi modülüdür
Keşif kararı 2: yeni — MOD-0303 işe alım listeleri ayrı konudur
Keşif kararı 3: yeni — MOD-0305 çıkış listeleri ayrı konudur
Keşif kararı 4: parent — kayıtlı modül satırıdır
Keşif kararı 5: yeni — MDM-021 ayrı kimlikli taslaktır, dokunulmaz
Keşif kararı 6: child — WC1 bu modülün alt paketidir, dokunulmaz
Keşif kararı 7: child — WC1B bu modülün alt paketidir, dokunulmaz
Keşif kararı 8: parent — modülün ana paketidir
Keşif kararı 9: yeni — kapanış ve raporlama ayrı kapsamdır
Keşif kararı 10: parent — bu işin yetki paketidir
Keşif kararı 11: parent — tasks modülün kendi ağ geçidi kaynağıdır

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.Platform (`services/Diten.Platform/src/`: Domain, Application, API); test projesi `services/Diten.Platform/tests/Diten.Platform.Application.Tests`
- Aggregate ve alanlar: yeni varlık ve alan yok; `WorkingHoursResult`'a yalnız varsayılanlı `ZoneSource` eklenir (varsayılan `Unreadable` OLAMAZ; `TenantDefault` olur)
- Komut ve sorgular: yeni uç, komut ve sorgu yok; `ILegalEntityTimeSettingRepository`'ye şirket kimlikleriyle çoklu okuma; var olan `GetMyWorkCalendarHandler` ve blok planı 503 verir
- Validator kuralları: yeni doğrulayıcı yok; `Guid.Empty` sorusu kiracı saatindedir
- İzin anahtarları: yeni anahtar yok; var olan uçların kapıları değişmez
- Response<T> ve CustomBaseController: var olan `Response<T>` yanıtları; denetleyici değişmez

NE: MOD-0024 DL-2: `IWorkingHoursProvider` kişinin şirketinin saatini kullanır (D2). Kapsam: asıl koltuk → pozisyon → birim → `LegalEntityId`; `WorkingHoursResult.ZoneSource`; çoklu okumada tek ayar sorgusu; takvim akışı ve saatli blok planında "okunamadı" 503. Kapsam dışı: zaman yazma kuralları (DL-11), sayfa, yeni hata kodu ve çeviri, tatil ülkesi, `MeetingWorkItemProvider`, `TaskRecurrenceSchedule`.

NEDEN: Madrid ve İstanbul çalışanının günü ve haftası ayrılır; DL-11 yazma kuralları "okunamadı" bilgisini buradan alır.

NASIL:
0. Ortam. `date`, `uptime`, `git rev-parse HEAD`, `git branch --show-current`, `git status --short` ve paketin `sha256sum` değeri yazılır; biri yukarıdakiyle uyuşmuyorsa dur. Kısaltmalar: `P` = services/Diten.Platform/src, `TE` = P/Diten.Platform.Application/Features/TimeEntry, `WH` = P/Diten.Platform.Application/Features/WorkingHours, `ST` = services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry, `J` = frontend/Diten.Web/wwwroot/assets/js/TimeEntry, `V` = frontend/Diten.Web/Views/TimeEntry, `R` = frontend/Diten.Web/Resources/Views/TimeEntry.
1. Depo: şirket kimlikleriyle çoklu okuma (kiracı süzgeçli, tek sorgu). Commit: `feat(time-entry): read company settings in one query`.
2. Sağlayıcı ve arayüz: `ZoneSource` yalnız ekleme (var olan sahte sağlayıcılar derlenmeye devam eder). Şirket, kiracının ülkesi boş olsa da aranır (bugün ülke boşken erken dönülüyor). Koltuk, pozisyon, birim, ayar, kiracı okumasının biri hata verirse ya da yazılı değer tanınmazsa `Unreadable`; `TimeZone` yine dolu (kiracınınki). "Sağlayıcı fırlatmaz" kuralı korunur. Değer yoksa bugünkü sonuç. Önbellek yok; tekli soru +1 okuma; `Guid.Empty` kiracı saatinde. Çözüm DL-1'in durumsuz sınıfından. Tasarım sabittir: sağlayıcı kurucusuna zorunlu `ILegalEntityTimeSettingRepository` alır (zaman test sunucusunda zaten kayıtlıdır, `TimeEntryTestHost.cs` değişmez; `TaskPlanCalendarHttpMongoTests` içindeki elle `new WorkingHoursProvider(...)` kurulumu güncellenir); sağlayıcı DI'dan ayrı bir çözüm sınıfı istemez. Commit: `feat(working-hours): company time zone in the provider`.
3. `GetMyWorkCalendarHandler` ve blok planı (`TaskItemTransitionHandlers`, yalnız saatli yol): `Unreadable` → 503, hiçbir şey yazılmaz, yeni kod yok; gün planı etkilenmez. Commit: `feat(tasks): refuse calendar and block plan when the company zone is unreadable`.
4. D2 testleri ve bozma testleri; D2-1 ve D2-2'de kiracı saati UTC; D2-5'te UTC'den FARKLI (ör. `Europe/Istanbul`). Commit: `test(working-hours): D2-1..D2-8`.
Her adım kendi yerel commit'idir: yalnız açık dosya yoluyla `git add <yol>` (`-A`, `.`, klasör yok); push yok.
İzinli yeni dosya adları paketlerde yazılı değildir; "[yeni]" diye verilen adlar öneridir, klasör bağlayıcıdır.

YAPMA: `Features/TimeEntry/**` değiştirme. `TaskCalendarGuardTests` değiştirilmez, yeşil kalır. Yazılmış `PlannedStartAt` ve `PlannedDate` yeniden yazılmaz. `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` dokunulmaz. `.env`, `appsettings*`, gizli ayar dosyaları açılmaz. İndirme ve ağ komutu yok. `npm ci`, `npm install` yok: `npm ci --ignore-scripts` için sahibin AYRICA izni gerekir ve bu izin henüz verilmedi. Paylaşılan Mongo (27017) kullanılmaz; yalnız testlerin kendi geçici mongod'u. Kapsam dışı bir dosya gerekiyorsa değiştirilmez.

DOĞRULA: kabul ölçütleri ve her birinin bozma testi aşağıdadır. Her bozma testi tek başına uygulanır, kırmızı görülür, geri alınır, yeşil görülür; bozuk kod commit edilmez.
| Ölçüt | Bozma testi → beklenen kırmızı |
|---|---|
| D2-1 aynı anda İstanbul ve Madrid çalışanlarının "bugün"ü farklı | şirket basamağı atlanır |
| D2-2 2027-01-10 Pazar 22.30 UTC'de (kış saati) İstanbul yeni, Madrid eski ISO haftasında; `GET /weeks` yanıtının `LocalToday` değeriyle ölçülür | hafta kiracı saatiyle bulunur: `TE/Services/TimesheetWeekReader.cs` `LoadAsync` içindeki `localToday` hesabı geçici olarak `TimeZoneInfo.Utc` alır (korunan dosya commit edilmez) |
| D2-3 tekli ve çoklu okuma aynı; çoklu okuma tek ayar sorgusu | ilk kişinin dilimi herkese verilir; döngüde tek tek okunur (iki koşu) |
| D2-4 kiracı ülkesi boşken de şirket saati | ülke boşken erken dönülür |
| D2-5 koltuk, satır ya da değer yoksa kiracı saati; var olan testler aynı | boş değerde UTC dönülür (kiracı saati UTC değilken) |
| D2-6 tekli yolda beş okumanın her biri ve tanınmayan değer "okunamadı"; çoklu yolda koltuk, pozisyon, birim ve ayar okuması da | hata yakalanıp "kiracı" denir, her yol ayrı: `ResolveCalendarScopeAsync` yolunda altı koşu, `ResolveCalendarScopesAsync` yolunda dört koşu (toplam on) |
| D2-7 takvim ve blok planı 503; plan yazılmaz | 503 denetimi kaldırılır (iki koşu) |
| D2-8 Madrid penceresi 09.00–18.00 ve `PlannedDate` Madrid günü; eski planlar değişmez | pencere kiracı diliminde kurulur |
Test komutları (Windows bilgisayarında WSL; hepsi dal kökünden, `cd` yok; makinede aynı anda tek ağır koşu: tam takım ve mimari koşusu CT'nin verdiği sırada başlar, önce süreç listesine bakılır ve rapora yazılır; her çağrıda `MSBUILDDISABLENODEREUSE=1`; yalnız kendi başlattığın süreç, kimliğiyle kapatılır):
```bash
# DITEN_TEST_MONGOD her `dotnet test` komutuyla aynı kabuk çağrısında atanır
# Windows tarafından çağrı biçimi: wsl.exe -d Ubuntu-22.04 -e bash -lc '…'; bu değer fast-local-tests.sh için kullanılmaz
export DITEN_TEST_MONGOD="/opt/mongodb-7.0.28/bin/mongod"
test -x "$DITEN_TEST_MONGOD" && "$DITEN_TEST_MONGOD" --version
dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj --no-restore
dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-restore
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build --filter "FullyQualifiedName~TaskPlanCalendarHttpMongoTests|FullyQualifiedName~TimesheetReadBatchHttpMongoTests|FullyQualifiedName~TimesheetHardeningHttpMongoTests|FullyQualifiedName~TaskCalendarGuardTests|FullyQualifiedName~TaskPlanTests|FullyQualifiedName~TenantTimeZoneInternalHttpMongoTests"
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build
dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj --no-restore
# TABAN = adım 0'da ölçülen başlangıç HEAD'i (Expected HEAD); işlenmiş commit'ler de ölçülsün diye; alttaki satırla aynı kabuk çağrısında atanır, atanmamışsa komut düşer
git status --short && git diff --check "${TABAN:?baslangic HEAD degeri atanmamis}"..HEAD
```
Geri yükleme: `--no-restore` proje varlık dosyası olmadığı için düşerse yalnız yerel önbellekten geri yüklenir (`dotnet restore <proje> -s "$HOME/.nuget/packages"`). Önbellek yetmezse DUR; paket indirilmez.
Başlamadan önce aynı süzgeçli ve tam takım koşuları bir kez alınır ("önce" sayıları); işten sonraki kırmızılar bunlarla karşılaştırılır. Atlanan test ayrı sayılır, geçti sayılmaz. Sıfır test koşan süzgeç kanıt değildir.

Durma koşulları: başlangıç ölçümü uyuşmuyor, ağaç kirli ya da önceki metnin commit'leri dalda yok; izinli listede olmayan bir dosyanın değişmesi gerekiyor (mevcut bir koruma testinin beklentisi dahil); paketle kod çelişiyor; indirme ya da ağ gerekiyor; mongod yok; bir bozma testi yeşil kalıyor ve test güçlendirilemiyor; test sunucusu ya da sahte sınıf kaydı izinli liste dışındaki bir dosyada değişiklik istiyor; arayüze eklemesiz (kıran) bir değişiklik gerekiyor. Durunca yapılan commit'ler korunur, dosya, satır ve gerekçe raporlanır.

Rapor formatı: Türkçe; son mesajda ve başka dosya açmadan:
1. Ölçülen depo, dal, başlangıç HEAD'i, bitiş HEAD'i, paket sha256'sı, model ve effort, başlangıç ve bitiş saati, `uptime`.
2. Commit listesi (kimlik, başlık, dosyalar); izinli listeye karşı `git diff --name-only <Expected HEAD>..HEAD` çıktısı.
3. Kabul tablosu: ölçüt · GEÇTİ / KALDI / KOŞMADI · kanıtlayan test adı.
4. Bozma testi tablosu: kural · kırılan satır · kırmızı olan test adı ve düşen assert satırı · geri alındıktan sonraki yeşil sonuç. Yeşil kalan bozma testi BAŞARISIZ sayılır.
5. Test ve build komutları, önce ve sonra sayıları (geçen / kalan / atlanan).
6. Varsayımlar, sapmalar, pakette ya da kodda bulunan çelişkiler, koşmayan adımlar, açık kalanlar.
"Bitti" yalnız her ölçüt ve her bozma testi kanıtlıysa yazılır.
