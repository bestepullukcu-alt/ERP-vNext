@[.antigravity/agents/backend-architect.md]
WP: HCM-TIME-M24DL1 · Prompt HCM-TIME-M24DL1-P v0.1
Repository: <<DOLDUR: dağıtımda doldurulur>> · Branch: feature/hcm/company-time-zone-01 · Expected HEAD: <<DOLDUR: dağıtımda doldurulur>> · Worktree: <<DOLDUR: dağıtımda doldurulur>>
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, modüller-arası-yazma
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/**, services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalTenantStatusController.cs, services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkingHours/TenantTimeZoneInternalHttpMongoTests.cs
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/IWorkingHoursProvider.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**, frontend/Diten.Web/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.HcmService/**, services/Diten.HumanCapitalService/**, services/Diten.PpmService/**, frontend/Diten.Web/Views/Shared/**, tests/architecture/**, scripts/**, .github/**
Kapsanan dilim: DL-1

Durum: TASLAK; dağıtım izni değildir. Yetki belgesi MOD-0024, sha256 a8cbf441f9b9291a0b4036ad3f1e2660a21b87fcf0a400833e27041d5695d855 (§22 madde D, §23, §24). Dört metinlik tek kod hattının ikinci. metnidir; sıra: HCM-TIME-DL11A → HCM-TIME-M24DL1 → HCM-TIME-M24DL2 → HCM-TIME-DL11B. Hepsi aynı dalda (`chore/ct/mg-ct-02` ucundan açılan `feature/hcm/company-time-zone-01`), arka arkaya, tek elde yürür; dalı ve worktree'yi CT kurar. Önkoşul: HCM-TIME-DL11A commit'leri dalda ve CT ara kabulü verdi. İş Windows bilgisayarında, WSL içinde, kullanıcının izleyebildiği ayrı ve tek bir sohbette yürür; alt ajan açılmaz. İlk iş olarak `.antigravity/agents/backend-architect.md` okunur. Push, PR, ana dala birleştirme, canlıya bağlanma yok.

Önce oku (sırayla):
1. AGENTS.md
2. execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md
3. execution/domains/platform-shared-services/domain-config.md
4. docs/roadmap/plans/four-modules-prereq-drafts/o11-company-time-zone.md
5. docs/roadmap/plans/four-modules-prereq-drafts/o11-mod-0024-addendum.md
6. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs
7. services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalTenantStatusController.cs
8. services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalAuditController.cs
9. services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs
10. services/Diten.Platform/src/Diten.Platform.Domain/Repositories/ITimeEntryRepositories.cs
11. services/Diten.Platform/tests/Diten.Platform.Application.Tests/Authorization/LoginOnlyEndpointGuardTests.cs
12. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryTestHost.cs
13. .antigravity/rules/multi-tenancy.md
14. .antigravity/rules/security-jwt.md
15. .antigravity/rules/permission-key-standard.md
16. .antigravity/rules/git-safety.md
17. .antigravity/rules/cross-module-change-consent.md
18. .antigravity/rules/code-style.md
19. .antigravity/rules/docs-organization.md
20. .antigravity/rules/handler-design.md
21. .antigravity/rules/repository-standard.md
22. .antigravity/rules/response-envelope.md
23. .antigravity/rules/pipeline-behaviors.md
24. .antigravity/rules/entity-base-template.md
25. .antigravity/rules/entity-versioning.md
26. .antigravity/rules/mongo-indexing.md
27. .antigravity/rules/api-conventions.md
28. .antigravity/rules/audit-trail-standard.md
29. .antigravity/rules/configuration-safety.md
30. .antigravity/rules/logging-observability.md

Sözleşme yüzeyleri:
- API: «`GET /api/internal/tenants/{tenantId}/time-zone?legalEntityId={id}`, `X-Internal-Api-Key`» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1098)
- İzin: N/A — iç uç kullanıcı izni kullanmaz; çağıran `X-Internal-Api-Key` ile doğrulanır, yeni izin anahtarı yok
- Test: «| D4-1 Şirket, boş değer, kiracı ve UTC durumlarında `source` doğru |» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1127), «| D4-2 Okunamadı 503; başka kiracının satırı kullanılmaz; anahtarsız 401 |» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1128)
- Sabotaj: «Hata yutulur; kiracı süzgeci kaldırılır; anahtar denetimi kaldırılır (üç koşu)» (execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md:1128)

NE: MOD-0024 DL-1: kiracı saatini şirketle birlikte veren iç uç (Ö-5 ve D4) ve ortak çözüm sınıfı. Kapsam: sıra "şirket → kiracı ayarı → kiracı varsayılanı → UTC", "değer yok" ile "okunamadı" ayrımı, kaynak bilgisi, iç uç. Ö-5 ucu kodda yoktur; tamamı burada yazılır. Kapsam dışı: çalışma saati dikişi, çoklu okuma, takvim, görev planı, sayfa, HCM servisi.

NEDEN: Sağlayıcı ve HCM aynı çözümü kullanacak; kural tek sınıfta durur. DL-2 bu sınıfa dayanır.

NASIL:
0. Ortam. `date`, `uptime`, `git rev-parse HEAD`, `git branch --show-current`, `git status --short` ve paketin `sha256sum` değeri yazılır; biri yukarıdakiyle uyuşmuyorsa dur. Kısaltmalar: `P` = services/Diten.Platform/src, `TE` = P/Diten.Platform.Application/Features/TimeEntry, `WH` = P/Diten.Platform.Application/Features/WorkingHours, `ST` = services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry, `J` = frontend/Diten.Web/wwwroot/assets/js/TimeEntry, `V` = frontend/Diten.Web/Views/TimeEntry, `R` = frontend/Diten.Web/Resources/Views/TimeEntry.
1. Ortak çözüm sınıfı `WH/CompanyTimeZoneResolver.cs` [yeni]: girdi şirket kimliği (boş olabilir); çıktı saat dilimi ve kaynak (`LegalEntity`, `TenantSetting`, `TenantDefault`, `UtcFallback`, `Unreadable`). Kiracı ya da ayar okuması hata verirse, ya da yazılı şirket değeri tanınmıyorsa `Unreadable`; kiracı saatine sessizce düşülmez. Var olan `ILegalEntityTimeSettingRepository.GetByLegalEntityIdAsync` kullanılır. `AddScoped` kaydı. Commit: `feat(working-hours): shared company time zone resolution`.
2. Sorgu `WH/GetTenantTimeZoneQuery.cs` ve işleyicisi [yeni]; uç var olan `InternalTenantStatusController`'a eklenir (yeni denetleyici açılmaz: anonim denetleyici listesi testte sabittir). Anahtar denetimi ilk iştir (sabit zamanlı, ayar yoksa kapalı). `/api/internal` kiracı çözümünü atlar: kiracı bağlamı rotadaki `tenantId` ile sabitlenir (`InternalAuditController` örneği), sonra okunur. 200 `{ tenantId, legalEntityId, timeZoneId, source }`, `source`: `legal-entity`, `tenant-setting`, `tenant-default`, `utc-fallback`; bilinmeyen ya da değersiz şirket 200 kiracı saati; okunamadı 503; bilinmeyen kiracı 404; anahtarsız 401. Commit: `feat(platform): internal tenant time zone endpoint`.
3. `PT/WorkingHours/TenantTimeZoneInternalHttpMongoTests.cs` [yeni] (geçici mongod, gerçek rota; kiracı saati UTC) ve bozma testleri. Commit: `test(working-hours): D4-1, D4-2`.
Her adım kendi yerel commit'idir: yalnız açık dosya yoluyla `git add <yol>` (`-A`, `.`, klasör yok); push yok.
İzinli yeni dosya adları paketlerde yazılı değildir; "[yeni]" diye verilen adlar öneridir, klasör bağlayıcıdır.

YAPMA: Sağlayıcıyı ve arayüzünü bu metinde değiştirme; HcmService'e dokunma. `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` dokunulmaz. `.env`, `appsettings*`, gizli ayar dosyaları açılmaz. İndirme ve ağ komutu yok. `npm ci`, `npm install` yok: `npm ci --ignore-scripts` için sahibin AYRICA izni gerekir ve bu izin henüz verilmedi. Paylaşılan Mongo (27017) kullanılmaz; yalnız testlerin kendi geçici mongod'u. Kapsam dışı bir dosya gerekiyorsa değiştirilmez.

DOĞRULA: kabul ölçütleri ve her birinin bozma testi aşağıdadır. Her bozma testi tek başına uygulanır, kırmızı görülür, geri alınır, yeşil görülür; bozuk kod commit edilmez.
| Ölçüt | Bozma testi → beklenen kırmızı |
|---|---|
| D4-1 şirket, boş değer, kiracı ve UTC durumlarında `source` ve saat doğru | `source` hep `legal-entity` döner |
| D4-2 okunamadı (okuma hatası; tanınmayan yazılı değer) 503 | hata yutulur, kiracı saati dönülür |
| D4-2 başka kiracının satırı kullanılmaz | kiracı süzgeci kaldırılır (geçici; depo dosyası commit edilmez) |
| D4-2 anahtarsız ve yanlış anahtar 401 | anahtar denetimi kaldırılır |
| Bilinmeyen kiracı 404 | kiracı varlık denetimi kaldırılır |
Test komutları (Windows bilgisayarında WSL; hepsi dal kökünden, `cd` yok; aynı anda en çok iki ağır koşu, süreç listesi rapora yazılır):
```bash
export DITEN_TEST_MONGOD="<testlerin mongod 7.0 ikilisi; yol dağıtımda verilir>"
test -x "$DITEN_TEST_MONGOD" && "$DITEN_TEST_MONGOD" --version
dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj --no-restore
dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-restore
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build --filter "FullyQualifiedName~TenantTimeZoneInternalHttpMongoTests|FullyQualifiedName~LoginOnlyEndpointGuardTests|FullyQualifiedName~TaskCalendarGuardTests"
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build
dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj --no-restore
git status --short && git diff --check
```
Geri yükleme: `--no-restore` proje varlık dosyası olmadığı için düşerse yalnız yerel önbellekten geri yüklenir (`dotnet restore <proje> -s "$HOME/.nuget/packages"`). Önbellek yetmezse DUR; paket indirilmez.
Başlamadan önce aynı süzgeçli ve tam takım koşuları bir kez alınır ("önce" sayıları); işten sonraki kırmızılar bunlarla karşılaştırılır. Atlanan test ayrı sayılır, geçti sayılmaz. Sıfır test koşan süzgeç kanıt değildir.

Durma koşulları: başlangıç ölçümü uyuşmuyor, ağaç kirli ya da önceki metnin commit'leri dalda yok; izinli listede olmayan bir dosyanın değişmesi gerekiyor (mevcut bir koruma testinin beklentisi dahil); paketle kod çelişiyor; indirme ya da ağ gerekiyor; mongod yok; bir bozma testi yeşil kalıyor ve test güçlendirilemiyor; uç için yeni bir denetleyici, ara katman ya da koruma testi değişikliği gerekiyor. Durunca yapılan commit'ler korunur, dosya, satır ve gerekçe raporlanır.

Rapor formatı: Türkçe; son mesajda ve başka dosya açmadan:
1. Ölçülen depo, dal, başlangıç HEAD'i, bitiş HEAD'i, paket sha256'sı, model ve effort, başlangıç ve bitiş saati, `uptime`.
2. Commit listesi (kimlik, başlık, dosyalar); izinli listeye karşı `git diff --name-only <Expected HEAD>..HEAD` çıktısı.
3. Kabul tablosu: ölçüt · GEÇTİ / KALDI / KOŞMADI · kanıtlayan test adı.
4. Bozma testi tablosu: kural · kırılan satır · kırmızı olan test adı ve düşen assert satırı · geri alındıktan sonraki yeşil sonuç. Yeşil kalan bozma testi BAŞARISIZ sayılır.
5. Test ve build komutları, önce ve sonra sayıları (geçen / kalan / atlanan).
6. Varsayımlar, sapmalar, pakette ya da kodda bulunan çelişkiler, koşmayan adımlar, açık kalanlar.
"Bitti" yalnız her ölçüt ve her bozma testi kanıtlıysa yazılır.
