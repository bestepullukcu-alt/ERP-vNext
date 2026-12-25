@[.antigravity/agents/backend-architect.md]
WP: HCM-TIME-M24DL1 · Prompt HCM-TIME-M24DL1-P v0.5
Repository: /home/dev/ERP-vNext · Branch: feature/hcm/task-company-time-zone-01 · Expected HEAD: c6c974d79d960e151d7b5cb909a27ab960f527ca · Worktree: /home/dev/ERP-vNext/.claude/worktrees/hcm-time-m24dl1-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, modüller-arası-yazma
Görev sınıfı: ürün · Paket: execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/CompanyTimeZoneResolver.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/GetTenantTimeZoneQuery.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/GetTenantTimeZoneHandler.cs, services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalTenantStatusController.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkingHours/TenantTimeZoneInternalHttpMongoTests.cs
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/IWorkingHoursProvider.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**, services/Diten.Platform/src/Diten.Platform.Application/Features/WorkAggregation/**, frontend/Diten.Web/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.HcmService/**, services/Diten.HumanCapitalService/**, services/Diten.PpmService/**, frontend/Diten.Web/Views/Shared/**, tests/architecture/**, scripts/**, .github/**
Kapsanan dilim: DL-1

Durum: TASLAK; dağıtım izni değildir. Yetki belgesi MOD-0024, sha256 a8cbf441f9b9291a0b4036ad3f1e2660a21b87fcf0a400833e27041d5695d855 (§22 madde D, §23, §24). Dört metinlik tek kod hattının ikinci. metnidir; sıra: HCM-TIME-DL11A → HCM-TIME-M24DL1 → HCM-TIME-M24DL2 → HCM-TIME-DL11B. HCM-TIME-DL11A bitti ve PR 587 olarak açık; bu iş onun ucunu (`4c1e7cc7b`) içeren `chore/ct/hcm-time-m24dl1-start` dalından açılan `feature/hcm/task-company-time-zone-01` dalında yürür, sonraki iki metin de aynı dalda, arka arkaya ve tek elde; dalı ve worktree'yi CT kurar. Önkoşul sağlandı: HCM-TIME-DL11A kodu başlangıç commit'inde ve CT ara kabulü verdi. İş Windows bilgisayarında, WSL içinde, kullanıcının izleyebildiği ayrı ve tek bir sohbette yürür; alt ajan açılmaz. İlk iş olarak `.antigravity/agents/backend-architect.md` okunur. Push, PR, ana dala birleştirme, canlıya bağlanma yok. Onay ve inceleme satırları `chore/ct/hcm-time-m24dl1-start` dalından okunur (`execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`); `chore/ct/mg-ct-02` kullanılmaz. Dağıtım anında CT doldurur: kuyruğun ana dala kaydı, Repository, Expected HEAD ve Worktree. Bu metnin son baytlarına bağlı ayrı "PROMPT İNCELEME KAYDI v1" vardır; kaydın yolu ve commit'i metne yazılmaz, kapıya `--review` ile verilir ve dağıtım mesajında bildirilir.

Önce oku (sırayla):
1. AGENTS.md
2. execution/domains/platform-shared-services/module-packs/MOD-0024-task-engine-create-runtime.md
3. execution/domains/platform-shared-services/domain-config.md
4. docs/roadmap/plans/four-modules-prereq-drafts/o11-company-time-zone.md
5. docs/roadmap/plans/four-modules-prereq-drafts/o11-mod-0024-addendum.md
6. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs
7. services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalTenantStatusController.cs
8. services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalAuditController.cs
9. services/Diten.Platform/src/Diten.Platform.Application/DependencyInjection.cs (yalnız okunur)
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

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/hcm-time-entry-discovery-01/MOD-0024-task-checklist-engine.txt@c6c974d79d960e151d7b5cb909a27ab960f527ca · sha256 1379d906a23e004817edbcc09258ac47bacded829de73b1deed51a9ee938f34c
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
- Aggregate ve alanlar: yeni varlık ve alan yok; okunan: `LegalEntityTimeSetting.TimeZoneId` (DL-11A), kiracının `Settings.Timezone` ve `DefaultTimezone` değerleri
- Komut ve sorgular: yeni `GetTenantTimeZoneQuery` (`tenantId`, `legalEntityId` boş olabilir) ve işleyicisi; komut yok; yanıt `{ tenantId, legalEntityId, timeZoneId, source }`
- Validator kuralları: komut yok, FluentValidation doğrulayıcısı yazılmaz; `tenantId` rotada `guid`, `legalEntityId` isteğe bağlı `guid`; bilinmeyen kiracı 404
- İzin anahtarları: N/A — iç uç; `X-Internal-Api-Key`, kullanıcı izni yok
- Response<T> ve CustomBaseController: uygulanır; denetleyici ince kalır, iş MediatR'a gider; uç var olan `InternalTenantStatusController`'dadır

NE: MOD-0024 DL-1: kiracı saatini şirketle birlikte veren iç uç (Ö-5 ve D4) ve ortak çözüm sınıfı. Kapsam: sıra "şirket → kiracı ayarı → kiracı varsayılanı → UTC", "değer yok" ile "okunamadı" ayrımı, kaynak bilgisi, iç uç. Ö-5 ucu kodda yoktur; tamamı burada yazılır. Kapsam dışı: çalışma saati dikişi, çoklu okuma, takvim, görev planı, sayfa, HCM servisi.

NEDEN: Sağlayıcı ve HCM aynı çözümü kullanacak; kural tek sınıfta durur. DL-2 bu sınıfa dayanır.

NASIL:
0. Ortam. `date`, `uptime`, `git rev-parse HEAD`, `git branch --show-current`, `git status --short` ve paketin `sha256sum` değeri yazılır; biri yukarıdakiyle uyuşmuyorsa dur. Kısaltmalar: `P` = services/Diten.Platform/src, `TE` = P/Diten.Platform.Application/Features/TimeEntry, `WH` = P/Diten.Platform.Application/Features/WorkingHours, `ST` = services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry, `J` = frontend/Diten.Web/wwwroot/assets/js/TimeEntry, `V` = frontend/Diten.Web/Views/TimeEntry, `R` = frontend/Diten.Web/Resources/Views/TimeEntry.
1. Ortak çözüm sınıfı `WH/CompanyTimeZoneResolver.cs` [yeni], DURUMSUZ (static): okuma yapmaz; girdi yazılı şirket değeri (boş olabilir), kiracı ayarı, kiracı varsayılanı ve "okuma başarısız" bilgisi; çıktı saat dilimi ve kaynak (`LegalEntity`, `TenantSetting`, `TenantDefault`, `UtcFallback`, `Unreadable`). Okuma başarısızsa ya da yazılı şirket değeri tanınmıyorsa `Unreadable`; kiracı saatine sessizce düşülmez. Okumalar çağırandadır (bu işte uç işleyicisi, var olan `ILegalEntityTimeSettingRepository.GetByLegalEntityIdAsync`; DL-2'de sağlayıcı). DI kaydı gerekmez. Commit: `feat(working-hours): shared company time zone resolution`. Yazılı değer ancak `TryFindSystemTimeZoneById` bulur, `HasIanaId` doğru ve bulunan `Id` değerle harfi harfine aynıysa tanınır. `null` ya da boşluk "değer yok"tur. Bu denetim kiracı ayarlarına uygulanmaz. Testte tanınmayan değer (ör. `Mars/Olympus`) satıra doğrudan depodan yazılır, çünkü ayar ucu reddeder.
2. Sorgu `WH/GetTenantTimeZoneQuery.cs` ve işleyicisi [yeni]; uç var olan `InternalTenantStatusController`'a eklenir (yeni denetleyici açılmaz: anonim denetleyici listesi testte sabittir). Anahtar denetimi ilk iştir (sabit zamanlı, ayar yoksa kapalı). `/api/internal` kiracı çözümünü atlar: kiracı bağlamı rotadaki `tenantId` ile sabitlenir (`InternalAuditController` örneği), sonra okunur. 200 `{ tenantId, legalEntityId, timeZoneId, source }` (dört alan, var olan `status` ucu gibi `Response<T>` zarfının veri alanındadır), `source`: `legal-entity`, `tenant-setting`, `tenant-default`, `utc-fallback`; bilinmeyen ya da değersiz şirket 200 kiracı saati; okunamadı 503; bilinmeyen kiracı 404; anahtarsız 401. Commit: `feat(platform): internal tenant time zone endpoint`.
3. `services/Diten.Platform/tests/Diten.Platform.Application.Tests/WorkingHours/TenantTimeZoneInternalHttpMongoTests.cs` [yeni] (geçici mongod, gerçek rota) ve bozma testleri. `TimeEntryHost` yalnız Bearer başlığıyla istek atar ve iç anahtar ayarı taşımaz; bu dosya kendi test sunucusunu kurar (denetleyici, MediatR, gerçek depolar, yalnız bellekte test anahtarıyla `AuthService:InternalApiKey`). Kiracı saati: kiracı ayarı `Europe/Istanbul`, kiracı varsayılanı `America/New_York` (ikisi de UTC değil ve birbirinden farklı); `utc-fallback` durumunda ikisi de boş. Commit: `test(working-hours): D4-1, D4-2`.
Her adım kendi yerel commit'idir: yalnız açık dosya yoluyla `git add <yol>` (`-A`, `.`, klasör yok); push yok.
İzinli yeni dosya adları paketlerde yazılı değildir; bu metin adları sabitler (izinli yollar listesi bağlayıcıdır).
Saat (paket §23, inceleme payı hariç tahmin): D4 0,5–1 saat; Ö-5 ucu ayrıca 1–1,5 saat.

YAPMA: Sağlayıcıyı ve arayüzünü bu metinde değiştirme; HcmService'e dokunma. `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` dokunulmaz. `.env`, `appsettings*`, gizli ayar dosyaları açılmaz. İndirme ve ağ komutu yok. `npm ci`, `npm install` yok: `npm ci --ignore-scripts` için sahibin AYRICA izni gerekir ve bu izin henüz verilmedi. Paylaşılan Mongo (27017) kullanılmaz; yalnız testlerin kendi geçici mongod'u. Kapsam dışı bir dosya gerekiyorsa değiştirilmez.

DOĞRULA: kabul ölçütleri ve her birinin bozma testi aşağıdadır. Her bozma testi tek başına uygulanır, kırmızı görülür, geri alınır, yeşil görülür; bozuk kod commit edilmez.
| Ölçüt | Bozma testi → beklenen kırmızı |
|---|---|
| D4-1 şirket, boş değer, kiracı ve UTC durumlarında `source` ve saat doğru | `source` hep `legal-entity` döner |
| D4-2 kiracı okuması hata verirse 503 | yalnız bu yolda hata yutulur, saat dönülür (ayrı koşu) |
| D4-2 ayar okuması hata verirse 503 | yalnız bu yolda hata yutulur, kiracı saati dönülür (ayrı koşu) |
| D4-2 tanınmayan yazılı şirket değeri 503 | tanınmayan değer boş sayılır (ayrı koşu) |
| D4-2 başka kiracının satırı kullanılmaz | kiracı süzgeci kaldırılır (geçici; depo dosyası commit edilmez) |
| D4-2 anahtarsız ve yanlış anahtar 401 | anahtar denetimi kaldırılır |
| Bilinmeyen kiracı 404 | kiracı varlık denetimi kaldırılır |
Test komutları (Windows bilgisayarında WSL; hepsi dal kökünden, `cd` yok; makinede aynı anda tek ağır koşu: tam takım ve mimari koşusu CT'nin verdiği sırada başlar, önce süreç listesine bakılır ve rapora yazılır; her çağrıda `MSBUILDDISABLENODEREUSE=1`; yalnız kendi başlattığın süreç, kimliğiyle kapatılır):
```bash
# DITEN_TEST_MONGOD her `dotnet test` komutuyla aynı kabuk çağrısında atanır
# Windows tarafından çağrı biçimi: wsl.exe -d Ubuntu-22.04 -e bash -lc '…'; bu değer fast-local-tests.sh için kullanılmaz
export DITEN_TEST_MONGOD="/opt/mongodb-7.0.28/bin/mongod"
test -x "$DITEN_TEST_MONGOD" && "$DITEN_TEST_MONGOD" --version
dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj --no-restore
dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-restore
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build --filter "FullyQualifiedName~TenantTimeZoneInternalHttpMongoTests|FullyQualifiedName~LoginOnlyEndpointGuardTests|FullyQualifiedName~TaskCalendarGuardTests"
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build
dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj --no-restore
# TABAN = adım 0'da ölçülen başlangıç HEAD'i (Expected HEAD); işlenmiş commit'ler de ölçülsün diye; alttaki satırla aynı kabuk çağrısında atanır, atanmamışsa komut düşer
git status --short && git diff --check "${TABAN:?baslangic HEAD degeri atanmamis}"..HEAD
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
