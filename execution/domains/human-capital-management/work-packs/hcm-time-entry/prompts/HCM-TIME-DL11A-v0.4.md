@[.antigravity/agents/backend-architect.md] @[.antigravity/agents/l10n-agent.md]
WP: HCM-TIME-DL11A · Prompt HCM-TIME-DL11A-P v0.4
Repository: /home/dev/ERP-vNext · Branch: feature/hcm/company-time-zone-01 · Expected HEAD: a1da7f2950041b51f3c09a3b2cb0fcc9c380c407 · Worktree: /home/dev/ERP-vNext/.claude/worktrees/hcm-time-dl11-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md
İzinli yollar: services/Diten.Platform/src/Diten.Platform.Domain/Entities/TimeEntry/TimeEntrySettings.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/TimeEntryModels.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Commands/SetLegalEntityTimeZoneCommand.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Validators/SetLegalEntityTimeZoneValidator.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SetLegalEntityTimeZoneHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/WorkCategoryMapping.cs, services/Diten.Platform/src/Diten.Platform.API/Controllers/TimeEntryController.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryAdminHttpMongoTests.cs, services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimerHttpMongoTests.cs, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/core.js, frontend/Diten.Web/Views/TimeEntry/_IndexL10n.cshtml, frontend/Diten.Web/Resources/Views/TimeEntry/TimeEntryIndex.*.resx, frontend/Diten.Web/tests/time-entry-reason-code-bridge.test.js
Korunan yollar: services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/**, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/TimerService.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SetLegalEntityTimerSwitchHandler.cs, services/Diten.Platform/src/Diten.Platform.Application/Features/Tasks/**, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/index.js, frontend/Diten.Web/wwwroot/assets/js/TimeEntry/Settings/**, frontend/Diten.Web/Views/TimeEntry/Settings/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.HcmService/**, services/Diten.HumanCapitalService/**, services/Diten.PpmService/**, frontend/Diten.Web/Views/Shared/**, tests/architecture/**, scripts/**, .github/**
Kapsanan dilim: DL-11

Durum: TASLAK; dağıtım izni değildir. Yetki belgesi MOD-0280-FU01, sha256 a518008972cd6985895819ea23b169014993999a620065286741deae2c8ad2aa (§5.6, T-50/T-51, CZ-1…CZ-11). Dört metinlik tek kod hattının birinci. metnidir; sıra: HCM-TIME-DL11A → HCM-TIME-M24DL1 → HCM-TIME-M24DL2 → HCM-TIME-DL11B. Hepsi aynı dalda (`chore/ct/hcm-time-dl11a-start` ucundan açılan `feature/hcm/company-time-zone-01`), arka arkaya, tek elde yürür; dalı ve worktree'yi CT kurar. Önkoşul yok. DL-11 iki aşamada kabul edilir: bu metin yalnız ara kabuldür; DL-11 ancak HCM-TIME-DL11B sonunda CZ-1…CZ-11 ile kabul edilir. İş Windows bilgisayarında, WSL içinde, kullanıcının izleyebildiği ayrı ve tek bir sohbette yürür; alt ajan açılmaz. İlk iş olarak `.antigravity/agents/backend-architect.md` okunur; hata metni (resx, `core.js` eşlemesi, `_IndexL10n.cshtml`) `.antigravity/agents/l10n-agent.md` rolüyle aynı sohbette yazılır. Push, PR, ana dala birleştirme, canlıya bağlanma yok. Onay ve inceleme satırları `chore/ct/hcm-time-dl11a-start` dalından okunur (`execution/approvals/approvals.tsv`, `execution/approvals/reviews.tsv`); `chore/ct/mg-ct-02` kullanılmaz. Dağıtım anında CT doldurur: kuyruğun ana dala kaydı, Repository, Expected HEAD ve Worktree. Bu metnin son baytlarına bağlı ayrı "PROMPT İNCELEME KAYDI v1" vardır; kaydın yolu ve commit'i metne yazılmaz, kapıya `--review` ile verilir ve dağıtım mesajında bildirilir.

Önce oku (sırayla):
1. AGENTS.md
2. execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md
3. execution/domains/human-capital-management/domain-config.md
4. docs/roadmap/plans/four-modules-prereq-drafts/o11-company-time-zone.md
5. services/Diten.Platform/src/Diten.Platform.Domain/Entities/TimeEntry/TimeEntrySettings.cs
6. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Commands/SetLegalEntityTimerSwitchCommand.cs
7. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Validators/SetLegalEntityTimerSwitchValidator.cs
8. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/SetLegalEntityTimerSwitchHandler.cs
9. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Handlers/CommandHandlers/CloseTimersAtLocalMidnightHandler.cs
10. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/TimeEntryModels.cs
11. services/Diten.Platform/src/Diten.Platform.Application/Features/TimeEntry/Services/WorkCategoryMapping.cs
12. services/Diten.Platform/src/Diten.Platform.API/Controllers/TimeEntryController.cs
13. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryAdminHttpMongoTests.cs
14. services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry/TimeEntryTestHost.cs
15. frontend/Diten.Web/tests/time-entry-reason-code-bridge.test.js
16. frontend/Diten.Web/wwwroot/assets/js/TimeEntry/core.js
17. frontend/Diten.Web/Views/TimeEntry/_IndexL10n.cshtml
18. .antigravity/rules/multi-tenancy.md
19. .antigravity/rules/security-jwt.md
20. .antigravity/rules/permission-key-standard.md
21. .antigravity/rules/git-safety.md
22. .antigravity/rules/cross-module-change-consent.md
23. .antigravity/rules/code-style.md
24. .antigravity/rules/docs-organization.md
25. .antigravity/rules/handler-design.md
26. .antigravity/rules/repository-standard.md
27. .antigravity/rules/response-envelope.md
28. .antigravity/rules/pipeline-behaviors.md
29. .antigravity/rules/entity-base-template.md
30. .antigravity/rules/entity-versioning.md
31. .antigravity/rules/mongo-indexing.md
32. .antigravity/rules/api-conventions.md
33. .antigravity/rules/audit-trail-standard.md
34. .antigravity/rules/configuration-safety.md
35. .antigravity/rules/logging-observability.md
36. .antigravity/rules/localization-standard.md
37. .antigravity/rules/dynamic-localization-standard.md
38. .antigravity/agents/l10n-agent.md

Sözleşme yüzeyleri:
- API: «`PUT /settings/legal-entities/{legalEntityId}/time-zone`» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:213), «| company time zone (DL-11) | null or max 64; known to the server **and** IANA | validator → 400 | `TIME_ZONE_INVALID` |» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:920)
- İzin: «- **Who:** `time-entry.settings.manage`» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:697)
- Test: «- [ ] CZ-1» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1323), «- [ ] CZ-2» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1325), «- [ ] CZ-3» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1326), «- [ ] CZ-4» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1329), «- [ ] CZ-5» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1330)
- Sabotaj: «bind the new endpoint to the switch command → the timer closes, red» (execution/domains/human-capital-management/module-packs/MOD-0280-FU01-time-entry-weekly-timesheet.md:1410)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-12/hcm-time-entry-discovery-01/MOD-0280-FU01-time-entry-weekly-timesheet.txt@a1da7f2950041b51f3c09a3b2cb0fcc9c380c407 · sha256 ef71a44e2f5f768d7d8b63844acb313094c002db3c0a722e81f3a7f6796961b0
Keşif kararı 1: parent — bu işin kayıtlı modülüdür
Keşif kararı 2: parent — bu işin yetki paketidir
Keşif kararı 3: parent — time-entry bu modülün kendi ağ geçidi kaynağıdır
Keşif kararı 4: yeni — HCM-LEAVE-08 izin günü gösterimi ayrı iştir (komşu), bu işte yapılmaz

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.Platform (`services/Diten.Platform/src/`: Domain, Application, API); test projesi `services/Diten.Platform/tests/Diten.Platform.Application.Tests`
- Aggregate ve alanlar: `LegalEntityTimeSetting` (var olan); eklenen alanlar `TimeZoneId` (boş olabilir, en çok 64), `TimeZoneChangedAtUtc`, `TimeZoneChangedByUserId`; başka alan yok. `TimeZoneChangedAtUtc` `DateTime?` (UTC, `UtcDateTime` ile yazılır) türündedir; Domain ve Infrastructure'da yeni `DateTimeOffset` üyesi açılmaz, çünkü `AuditDateTimeOffsetRegressionInventoryTests` sayıyı ve özeti sabitler ve değiştirilmez.
- Komut ve sorgular: yeni `SetLegalEntityTimeZoneCommand` (`LegalEntityId`, gövde `{ expectedVersion, timeZoneId }`); var olan `GetLegalEntityTimeSettingListQuery` üç alanı döndürür
- Validator kuralları: `LegalEntityId` boş olamaz (`TIME_ENTRY_LEGAL_ENTITY_REQUIRED`); `ExpectedVersion` 0 ya da büyük; `TimeZoneId` `null` ya da en çok 64, sunucuda bulunur ve `HasIanaId` (`TIME_ZONE_INVALID`)
- İzin anahtarları: var olan `time-entry.settings.manage`; yeni anahtar yok
- Response<T> ve CustomBaseController: uygulanır; denetleyici ince kalır, iş MediatR'a gider

Hedef ajan giriş alanları (§17.4, l10n-agent):
- Modül türü: kiracı, 7 dil
- Resx yolları: `frontend/Diten.Web/Resources/Views/TimeEntry/TimeEntryIndex.{en,tr,fr,es,zh,ar,ru}.resx` (modül resx'i; SharedResource'a yazılmaz)
- Anahtar ve her dildeki metin:

| Anahtar | en | tr | fr | es | zh | ar | ru |
|---|---|---|---|---|---|---|---|
| `ErrTimeZoneInvalid` | That time zone is not recognised. Choose one from the list. | Bu saat dilimi tanınmıyor. Listeden birini seçin. | Ce fuseau horaire n’est pas reconnu. Choisissez-en un dans la liste. | No se reconoce esa zona horaria. Elija una de la lista. | 无法识别该时区。请从列表中选择。 | هذه المنطقة الزمنية غير معروفة. اختر واحدة من القائمة. | Этот часовой пояс не распознан. Выберите его из списка. |

NE: MOD-0280-FU01 DL-11, birinci aşama: şirket başına saat dilimi ayar alanı, ayrı komutu, ucu ve denetimi (arka uç). Kapsam: `LegalEntityTimeSetting.TimeZoneId`, `TimeZoneChangedAtUtc`, `TimeZoneChangedByUserId`; `PUT api/v1/time-entry/settings/legal-entities/{legalEntityId}/time-zone` gövdesi `{ expectedVersion, timeZoneId }`; var olan liste yanıtına üç alan; `TIME_ZONE_INVALID` ve 7 dil metni. Kapsam dışı: saat diliminin okunması ve "bugün" kuralları, ayar sayfası, `TIME_LOCAL_DAY_UNAVAILABLE`, MOD-0024, tatil ülkesi, hatırlatma, MDM.

NEDEN: Sağlayıcının (MOD-0024) okuyacağı alan önce var olmalıdır; MOD-0024 DL-1 ve DL-2 bu alana dayanır, DL-11'in yazma kuralları da MOD-0024 DL-2'ye dayanır. İki aşamalı kabul döngüyü keser.

NASIL:
0. Ortam. `date`, `uptime`, `git rev-parse HEAD`, `git branch --show-current`, `git status --short` ve paketin `sha256sum` değeri yazılır; biri yukarıdakiyle uyuşmuyorsa dur. Kısaltmalar: `P` = services/Diten.Platform/src, `TE` = P/Diten.Platform.Application/Features/TimeEntry, `WH` = P/Diten.Platform.Application/Features/WorkingHours, `ST` = services/Diten.Platform/tests/Diten.Platform.Application.Tests/TimeEntry, `J` = frontend/Diten.Web/wwwroot/assets/js/TimeEntry, `V` = frontend/Diten.Web/Views/TimeEntry, `R` = frontend/Diten.Web/Resources/Views/TimeEntry.
1. Alan, model ve eşleme: üç alan eklenir (eski satır boş okunur; göç ve dizin yok). `TimeZoneChangedAtUtc` `DateTime?` (UTC, `UtcDateTime` ile yazılır) türündedir; Domain ve Infrastructure'da yeni `DateTimeOffset` üyesi açılmaz, çünkü `AuditDateTimeOffsetRegressionInventoryTests` sayıyı ve özeti sabitler ve değiştirilmez. `LegalEntityTimeSettingDto` üç alanı taşır; `ChangedAtUtc` anahtar hiç kullanılmadıysa `null` döner (`WorkCategoryMapping.ToDto`). Commit: `feat(time-entry): company time zone fields`.
2. Komut, doğrulayıcı, işleyici, uç: `TE/Commands/SetLegalEntityTimeZoneCommand.cs` [yeni] ve aynı adlı Validator ve Handler [yeni]; uç `SettingsManage` anahtarıyla. Sayaç komutu KULLANILMAZ: `TimerEnabled`, `ChangedAtUtc`, `ChangedByUserId`, `Reason` değişmez, sayaç kapatılmaz; ilk satır saat dilimiyle açılırsa sayaç kapalıdır. Doğrulama: `null` ya da en çok 64, `TryFindSystemTimeZoneById` ve `HasIanaId`. Sürüm çakışması var olan `TIMER_SWITCH_CONCURRENCY_CONFLICT`. Denetim: `IAuditableCommand`; eski değer işleyicinin komuta yazdığı alandan okunur (`CloseTimersAtLocalMidnightHandler` içindeki `request.ClosedReason` örneği); yeni değer, şirket ve kişi kayıtta. AYNI commit'te hata kodu metni: `TIME_ZONE_INVALID` sabiti `TimeEntryModels.cs`'e, `ErrTimeZoneInvalid` eşlemesi `core.js`'e, anahtar `_IndexL10n.cshtml`'e ve 7 `TimeEntryIndex` resx'e (metinler yukarıdaki tabloda). Yeni `TimeEntryIndex` kayıtları var olanlar gibi tek satır (`<data …><value>…</value></data>`) yazılır: köprü testi iki etiket arasında boşluk kabul etmez. Köprü testi kodları doğrudan bu C# dosyasından okur; ayrılırsa ara commit kırmızı kalır. Anahtar `Err` ile başlar: ayar sayfası metinleri `V/_ErrorL10n.cshtml` üzerinden bu önekle alır. Commit: `feat(time-entry): set company time zone (command, endpoint, audit, error text)`.
3. Testler ve bozma testleri (HTTP + Mongo; T-50: şirketin sayacı açık ve bir sayaç çalışırken). Commit: `test(time-entry): CZ-1..CZ-5`.
Her adım kendi yerel commit'idir: yalnız açık dosya yoluyla `git add <yol>` (`-A`, `.`, klasör yok); push yok.
İzinli yeni dosya adları paketlerde yazılı değildir; "[yeni]" diye verilen adlar öneridir, klasör bağlayıcıdır.

YAPMA: Ayar sayfasına, `WorkingHours`'a, sayaç komutuna ve yazma kurallarına dokunma. `ocelot.json`, `_Layout.cshtml`, `.antigravity/**` dokunulmaz. `.env`, `appsettings*`, gizli ayar dosyaları açılmaz. İndirme ve ağ komutu yok. `npm ci`, `npm install` yok: `npm ci --ignore-scripts` için sahibin AYRICA izni gerekir ve bu izin henüz verilmedi. Paylaşılan Mongo (27017) kullanılmaz; yalnız testlerin kendi geçici mongod'u. Kapsam dışı bir dosya gerekiyorsa değiştirilmez.

DOĞRULA: kabul ölçütleri ve her birinin bozma testi aşağıdadır. Her bozma testi tek başına uygulanır, kırmızı görülür, geri alınır, yeşil görülür; bozuk kod commit edilmez.
| Ölçüt | Bozma testi → beklenen kırmızı |
|---|---|
| CZ-1 `Europe/Madrid` kaydedilir ve okunur; `null` kaldırır; `Turkey Standard Time`, `UTC+3` ve bilinmeyen değer 400. Linux'ta `HasIanaId` ölçülür | IANA denetimi kaldırılır → beklenen kırmızı `Turkey Standard Time` satırıdır (`UTC+3` sistemde zaten bulunamaz, 400 kalır); Linux'ta `HasIanaId` ölçümü bu satırdır |
| CZ-2 DL-11 öncesi yazılmış satır okunur, sayacı değişmez | alan eski satırda zorunlu yapılır |
| CZ-3 (arka uç) saat dilimi sayaç alanlarına dokunmaz, çalışan sayacı kapatmaz | yeni uç sayaç komutuna bağlanır → sayaç kapanır |
| CZ-3 anahtar değişince saat dilimi kalır | anahtar komutu satırı baştan kurar (geçici bozma; korunan dosya commit edilmez) |
| CZ-3 saat dilimiyle açılan satırda `changedAtUtc` `null` | depodaki değer döndürülür → 0001 yılı |
| CZ-4 izinsiz 403 | izin kaldırılır |
| CZ-4 başka kiracının satırı görünmez ve değişmez | kiracı süzgeci kaldırılır (geçici; depo dosyası commit edilmez) |
| CZ-4 eski sürüm 409 | sürüm koşulu kaldırılır |
| CZ-5 denetimde kişi, şirket, eski ve yeni değer | eski değer kayıttan çıkarılır |
Test komutları (Windows bilgisayarında WSL; hepsi dal kökünden, `cd` yok; makinede aynı anda tek ağır koşu: tam takım ve mimari koşusu CT'nin verdiği sırada başlar, önce süreç listesine bakılır ve rapora yazılır; her çağrıda `MSBUILDDISABLENODEREUSE=1`; yalnız kendi başlattığın süreç, kimliğiyle kapatılır):
```bash
# DITEN_TEST_MONGOD her `dotnet test` komutuyla aynı kabuk çağrısında atanır
# Windows tarafından çağrı biçimi: wsl.exe -d Ubuntu-22.04 -e bash -lc '…'; bu değer fast-local-tests.sh için kullanılmaz
export DITEN_TEST_MONGOD="/opt/mongodb-7.0.28/bin/mongod"
test -x "$DITEN_TEST_MONGOD" && "$DITEN_TEST_MONGOD" --version
dotnet build services/Diten.Platform/src/Diten.Platform.API/Diten.Platform.API.csproj --no-restore
dotnet build services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-restore
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build --filter "FullyQualifiedName~TimeEntryAdminHttpMongoTests|FullyQualifiedName~TimerHttpMongoTests|FullyQualifiedName~LoginOnlyEndpointGuardTests|FullyQualifiedName~AuditDateTimeOffsetRegressionInventoryTests"
dotnet test services/Diten.Platform/tests/Diten.Platform.Application.Tests/Diten.Platform.Application.Tests.csproj --no-build
dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj --no-restore
dotnet build frontend/Diten.Web/Diten.Web.csproj --no-restore
# yalnız frontend/Diten.Web/node_modules hazırsa (aşağıdaki izin notu); sonraki iki satır
npm --prefix frontend/Diten.Web test -- tests/time-entry-reason-code-bridge.test.js
npm --prefix frontend/Diten.Web test
# TABAN = adım 0'da ölçülen başlangıç HEAD'i (Expected HEAD); işlenmiş commit'ler de ölçülsün diye; alttaki satırla aynı kabuk çağrısında atanır, atanmamışsa komut düşer
git status --short && git diff --check "${TABAN:?baslangic HEAD degeri atanmamis}"..HEAD
```
Geri yükleme: `--no-restore` proje varlık dosyası olmadığı için düşerse yalnız yerel önbellekten geri yüklenir (`dotnet restore <proje> -s "$HOME/.nuget/packages"`). Önbellek yetmezse DUR; paket indirilmez.
Başlamadan önce aynı süzgeçli ve tam takım koşuları bir kez alınır ("önce" sayıları); işten sonraki kırmızılar bunlarla karşılaştırılır. Atlanan test ayrı sayılır, geçti sayılmaz. Sıfır test koşan süzgeç kanıt değildir.
İzin notu: sahibin `npm ci --ignore-scripts` izni yoktur; kabul iki kümedir.
- npm olmadan kabul edilebilen (bu ara kabulün koşulu): üç `dotnet build` (Web dahil), süzgeçli ve tam Platform testleri, mimari testler, CZ-1…CZ-5 ve bozma testleri, aşağıdaki salt-okunur resx karşılaştırması.
- İzin bekleyen: köprü testi ve tam Web JS takımı. `node_modules` yoksa indirme yapılmaz; "KOŞMADI" yazılır ve HCM-TIME-DL11B sonunda kapanır.
Salt-okunur resx karşılaştırması (7 dilde anahtar eşliği, `ErrTimeZoneInvalid` dolu ve İngilizce kopyası değil; beklenen `TAMAM`):
```bash
python3 - <<'PY'
import re, pathlib
d = pathlib.Path("frontend/Diten.Web/Resources/Views/TimeEntry")
v = {l: dict(re.findall(r'<data name="([^"]+)"[^>]*><value>([\s\S]*?)</value>', (d / f"TimeEntryIndex.{l}.resx").read_text(encoding="utf-8"))) for l in ["en","tr","fr","es","zh","ar","ru"]}
keys = ['ErrTimeZoneInvalid']
bad = [l for l in v if set(v[l]) != set(v["en"]) or any(not v[l].get(k) or (l != "en" and v[l][k] == v["en"].get(k)) for k in keys)]
print("HATA" if bad else "TAMAM", bad)
PY
```

Durma koşulları: başlangıç ölçümü uyuşmuyor, ağaç kirli ya da önceki metnin commit'leri dalda yok; izinli listede olmayan bir dosyanın değişmesi gerekiyor (mevcut bir koruma testinin beklentisi dahil); paketle kod çelişiyor; indirme ya da ağ gerekiyor; mongod yok; bir bozma testi yeşil kalıyor ve test güçlendirilemiyor; denetime eski değer yazmak denetim altyapısında değişiklik istiyor; yeni komut ya da işleyici izinli liste dışındaki bir kayıt dosyası istiyor. Durunca yapılan commit'ler korunur, dosya, satır ve gerekçe raporlanır.

Rapor formatı: Türkçe; son mesajda ve başka dosya açmadan:
1. Ölçülen depo, dal, başlangıç HEAD'i, bitiş HEAD'i, paket sha256'sı, model ve effort, başlangıç ve bitiş saati, `uptime`.
2. Commit listesi (kimlik, başlık, dosyalar); izinli listeye karşı `git diff --name-only <Expected HEAD>..HEAD` çıktısı.
3. Kabul tablosu: ölçüt · GEÇTİ / KALDI / KOŞMADI · kanıtlayan test adı.
4. Bozma testi tablosu: kural · kırılan satır · kırmızı olan test adı ve düşen assert satırı · geri alındıktan sonraki yeşil sonuç. Yeşil kalan bozma testi BAŞARISIZ sayılır.
5. Test ve build komutları, önce ve sonra sayıları (geçen / kalan / atlanan).
6. Varsayımlar, sapmalar, pakette ya da kodda bulunan çelişkiler, koşmayan adımlar, açık kalanlar.
"Bitti" yalnız her ölçüt ve her bozma testi kanıtlıysa yazılır.
