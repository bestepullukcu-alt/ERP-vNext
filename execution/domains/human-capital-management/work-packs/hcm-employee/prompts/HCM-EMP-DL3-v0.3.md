@[.antigravity/agents/frontend-ui-ux.md]
WP: HCM-EMP-DL3 · Prompt HCM-EMP-DL3-P v0.3
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/hcm/mod-0251-dl3-r1 · Expected HEAD: b321fb4b606493ae9991f861794c8a615f02c600 · Worktree: /Users/alitufanoglu/ERP-vNext/.claude/worktrees/hcm-emp-dl3-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim, uyum, silme
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md
İzinli yollar: services/Diten.HcmService/**, frontend/Diten.Web/Controllers/HCM/EmployeesController.cs, frontend/Diten.Web/Views/HCM/Employees/**, frontend/Diten.Web/Resources/Views/HCM/Employees/**, frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/**, frontend/Diten.Web/tests/hcm-employee-*.test.js, frontend/Diten.Web/Resources/SharedResource.en.resx, frontend/Diten.Web/Resources/SharedResource.tr.resx, frontend/Diten.Web/Resources/SharedResource.fr.resx, frontend/Diten.Web/Resources/SharedResource.es.resx, frontend/Diten.Web/Resources/SharedResource.zh.resx, frontend/Diten.Web/Resources/SharedResource.ar.resx, frontend/Diten.Web/Resources/SharedResource.ru.resx, frontend/Diten.Web/Resources/PageHelpResource.en.resx, frontend/Diten.Web/Resources/PageHelpResource.tr.resx, frontend/Diten.Web/Resources/PageHelpResource.fr.resx, frontend/Diten.Web/Resources/PageHelpResource.es.resx, frontend/Diten.Web/Resources/PageHelpResource.zh.resx, frontend/Diten.Web/Resources/PageHelpResource.ar.resx, frontend/Diten.Web/Resources/PageHelpResource.ru.resx, frontend/Diten.Web/Services/Help/PageHelpCatalog.cs, tests/ui-compliance-baseline.tsv, frontend/Diten.Web/Models/HCM/Employees/**, frontend/Diten.Web/wwwroot/assets/js/custom/required-fields-tracker.js, tests/architecture/audit-ledger/Diten.HcmService.md, tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs
Korunan yollar: services/Diten.Platform/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.Building.Blocks/**, services/Diten.HumanCapitalService/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, .github/**, scripts/**, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**, frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js, frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js, frontend/Diten.Web/wwwroot/assets/js/shared/**, frontend/Diten.Web/tests/unauthorized-surface.test.js, frontend/Diten.Web/tests/page-help-ledger.test.js, frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js, tests/architecture/TenantArchitecture.ArchitectureTests/MongoTestDatabaseGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs, tests/architecture/audit-ledger/CT-DECISIONS.md
Kapsanan dilim: DL-3

Durum: TASLAK, dağıtım izni değildir. Paket sha256'sı c6cfa1f89a778a40b0c4976413a3b6b95604e83fc6f8f0770e54b3777c8bbc8d; pakette sahip onayı henüz yoktur. Expected HEAD bu metin yazılırken ölçülen origin/main'dir ve DL-1 ile DL-2'yi içermez: DL-3 ikisinin teslim ettiği sürümün üstünde başlar. Dağıtımdan önce Control Tower (CT): onay satırını CT dalında ölçer (S-115: satırın, paket sürümünün ve inceleme kayıtlarının ana dala girmesi şart değildir, CT dalındaki commit yeter); DL-1 ve DL-2 teslimini kabul eder; aşağıda **[DL-1]** ve **[DL-2]** işaretli her cümleyi teslim edilen kodda, **[Ö]** işaretlileri teslim edilen uçta yeniden ölçüp metni yeniler; dalı ve worktree'yi açar, Expected HEAD'i yeniden yazar, `HCM-EMP-DL3`'ü kuyruğa kaydeder, prompt'u inceletir, kapıyı `--prepare` olmadan koşar. DL-1, DL-2 ve DL-3 aynı yayında çıkar.

Ajan: tek yazıcı. Lider rol `frontend-ui-ux`; arka uç adımlarında `backend-architect`, dil adımında `l10n-agent` rol dosyası okunur ve ona uyulur. Alt ajan açılmaz (CT okuması). Claude Code'da tür yoksa `general-purpose`, model Opus. Gerçekte çalışan model rapora yazılır.

**Ortak kurallar.** DL-1 iş metninin (v0.5) şu bölümleri burada da geçerlidir, yinelenmez: NASIL 0, 1 ve 2; 5'in "Sahiplik", "Kullanıcı ve kapsam", "Günlük", "PATCH sözleşmesi", "PATCH yinelemesi", "Denetim", "Hata", "Model bağlama hatası", "Dış yanıt" ve "Geçmiş" maddeleri; 6'nın giriş paragrafı; YAPMA'nın Mongo ve test adı kuralları. DL-2 iş metninin (v0.4) "Açık istihdam", HTML güvenliği, tarih, dizin adları ve UAS-001 maddeleri de geçerlidir. Çelişirse bu metin önce gelir.

Önce oku (sırayla):
1. execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md — yetki belgesi; en az: Bilinçli farklar, Entity Fields, Repo Scope, Dependencies (Ö-3, Ö-4a, Ö-5, Ö-6 ve dış çağrı tablosu), Runtime Constraints, Frontend File Contract, Beklenen sapmalar, Adım adım form, Validation Rules, Failure Path, Authorization Convention, AC-18…AC-26, AC-57, AC-67…AC-69, AC-76, DL-3, Audited Events, Page Help
2. AGENTS.md — §1, §4, §6, §6.1, §9
3. execution/domains/human-capital-management/domain-config.md — domain sınırı
4. execution/domains/human-capital-management/work-packs/hcm-employee/prompts/HCM-EMP-DL1-v0.5.md — ortak kurallar; bu metin ona atıf yapar
5. docs/records/reviews/MOD-0251/2026-12-24-c6cfa1f8.md — paketin bu sürümünün inceleme kaydı
6. docs/records/reviews/MOD-0251/2026-12-25-HCM-EMP-DL3-v0.1-prompt.md — önceki sürümün bulguları; bu sürüm onları kapatır
7. execution/domains/human-capital-management/work-packs/hcm-employee/prompts/HCM-EMP-DL2-v0.4.md — liste, yetkisiz ekran, dizin adları; dağıtımda teslim edilen sürümüyle okunur
8. .antigravity/rules/multi-tenancy.md — kural
9. .antigravity/rules/data-scope-enforcement.md — kural
10. .antigravity/rules/security-jwt.md — kural
11. .antigravity/rules/permission-key-standard.md — kural
12. .antigravity/rules/unauthorized-surface-standard.md — kural
13. .antigravity/rules/localization-standard.md — kural
14. .antigravity/rules/page-help-and-keyboard.md — kural
15. .antigravity/rules/frontend-datatable-template.md — kural
16. .antigravity/rules/frontend-details-template.md — kural
17. .antigravity/rules/frontend-form-template.md — kural
18. .antigravity/rules/frontend-js-standard.md — kural
19. .antigravity/rules/views-organization.md — kural
20. .antigravity/rules/audit-trail-standard.md — kural
21. .antigravity/rules/handler-design.md — kural
22. .antigravity/rules/response-envelope.md — kural
23. .antigravity/rules/api-conventions.md — kural
24. .antigravity/rules/mongo-indexing.md — kural
25. .antigravity/rules/logging-observability.md — kural
26. .antigravity/rules/code-style.md — kural
27. .antigravity/rules/cross-module-change-consent.md — kural
28. .antigravity/rules/git-safety.md — kural
29. docs/roadmap/plans/employee-prototype-v7/calisan.govde.html — son ekran örneği; içerik ve davranış, ürün kodu değil
30. .antigravity/agents/backend-architect.md — arka uç adımlarının rolü
31. .antigravity/agents/l10n-agent.md — dil adımının rolü
32. frontend/Diten.Web/Views/MasterData/LegalEntities/Wizard.cshtml — adım çizelgesi örneği; değiştirilmez
33. frontend/Diten.Web/wwwroot/assets/js/MasterData/LegalEntities/wizard.js — maxReachedStep kilidi alınmaz
34. frontend/Diten.Web/wwwroot/assets/js/custom/required-fields-tracker.js — ortak sayaç
35. frontend/Diten.Web/wwwroot/assets/js/shared/diten-datefield.js — tek tarih alanı
36. frontend/Diten.Web/Views/DevEnablement/GoldenReferenceCompact/_Form.cshtml — alan kalıbı
37. frontend/Diten.Web/wwwroot/assets/js/DevEnablement/GoldenReferenceCompact/form.js — form betiği örneği
38. frontend/Diten.Web/Views/MasterData/Brands/Create.cshtml — form sayfasında 403 kapısı
39. frontend/Diten.Web/Controllers/HCM/EmployeesController.cs — bugünkü durum
40. frontend/Diten.Web/Views/Shared/_AccessDenied.cshtml — tek yetkisiz yüz ve nasıl kullanıldığı
41. frontend/Diten.Web/tests/unauthorized-surface.test.js — kapı haritası; değiştirmek kapsam izni ister
42. frontend/Diten.Web/tests/page-help-ledger.test.js — yardım metni ve defter eşitliği
43. frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js — menü bağlantısı; değiştirilmez
44. frontend/Diten.Web/Services/Help/PageHelpCatalog.cs — adım ikonları
45. tests/ui-compliance-baseline.tsv — yalnız HCM/Employees satırları
46. .antigravity/scripts/verify_datatable_page.py — doğrulayıcı; değiştirilmez
47. .antigravity/workflows/quality-gate-datatable.md — kapı listesi
48. services/Diten.Platform/src/Diten.Platform.Application/Features/TenantOrganization/TenantOrganizationContracts.cs — birim, pozisyon ve atama yanıtları
49. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs — izin okuması
50. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs — başlık iletme kalıbı; DL-1 değiştirir
51. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/TestInfrastructure/DisposableHcmMongo.cs — testin kendi mongod'u; DL-1 değiştirir
52. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Handlers/PatchEmployeeDraftHandler.cs — DL-1 değiştirir
53. services/Diten.Platform/src/Diten.Platform.API/Controllers/Platform/PersonsController.cs — bugünkü kişi araması; kullanıcı izni ister
54. services/Diten.Platform/src/Diten.Platform.Domain/Entities/Organization/OrganizationEnums.cs — pozisyon ve atama durumları
55. services/Diten.Platform/src/Diten.Platform.Application/Features/WorkingHours/WorkingHoursProvider.cs — saat diliminin bugünkü çözümü
56. services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalUsersController.cs — contacts ucu
57. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditRecorder.cs — EnlistAsync ve DeclareNoChange
58. tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs — PinnedCounts 0 kalır
59. tests/architecture/audit-ledger/Diten.HcmService.md — iki yeni komutun satırı

Sözleşme yüzeyleri:
- API: «| `POST /drafts`, `GET /drafts/{id}`, `PATCH /drafts/{id}` | Taslak; tam okuma ve düzenleme yalnız sahibi | Değişecek |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:535), «| `GET /drafts/{id}/check`, `GET /drafts/{id}/options` | Eksikler ve benzer kişiler; boş pozisyonlar | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:537), «| `POST /drafts/{id}/similar-person-decision`, `POST /drafts/{id}/cancel` | Karar; sahibinin iptali | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:538), «| `POST /drafts/{id}/cancel-any` | Süreç sahibinin iptali (`cancel-any-draft`); aynı komut: taslak (DL-3), motorda açık görevi olmayan takılı istek (DL-4) | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:539)
- İzin: «| `mod0251.employee.create_draft` | Taslak açma, kendi taslağını düzenleme ve iptal, benzer kişi kararı |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:493), «| `mod0251.employee.read-tenant-wide` **[yeni]** | Bütün şirketlerde çalışma; `/me` dışındaki **her** kullanıcı ucunda (okuma, taslak, gönderme, geri çekme, onay, iptal, hesap bağı) ve adaylıkta öteki iznin yanında gerekir |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:497), «| `mod0251.employee.cancel-any-draft` **[yeni]** | Başkasının taslağını ve motorda açık onay görevi olmayan takılı isteğini nedenle iptal (İK süreç sahibi), ayrı uçtan; kiracı geneli ile |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:498)
- Test: «- [ ] AC-18 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:567), «- [ ] AC-19 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:568), «- [ ] AC-20 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:569), «- [ ] AC-21 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:570), «- [ ] AC-22 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:571), «- [ ] AC-23 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:572), «- [ ] AC-24 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:573), «- [ ] AC-25 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:574), «- [ ] AC-26 (isteğe bağlı) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:575), «- [ ] AC-57 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:606), «- [ ] AC-67 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:616), «- [ ] AC-68 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:617), «- [ ] AC-69 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:618), «- [ ] AC-76 (zorunlu) — [DL-3]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:625)
- Sabotaj: «| Türkçe ad karşılaştırma | Kültürsüz `ToLower` kullan | AC-21 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:662), «| Gün başı ve gün sınırı | Kiracı saat dilimi yerine UTC kullan | AC-41, AC-68, AC-81 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:668), «| Veri kapsamı | Kiracı geneli denetimini atla (iki kişi, iki birim; ayrıca bir yazma ucunda) | AC-11, AC-44, AC-69 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:661)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-10/hcm-employee-discovery-01/MOD-0251-core-hr-employee-master.txt@5e910d52441cfc21cdf65722e8ce8b48571548d8 · sha256 0ec5853fae5aec3a5fc60818d1e35e179d3a3ed700d5a08d326f9f2fba6f8fd4
Keşif kararı 1: parent — MOD-0251 bu işin kendi modülüdür; yeni kimlik açılmaz
Keşif kararı 2: yeni — MOD-0298 Employee Profile Workspace ayrı modüldür, MOD-0251 kaydının üstünde çalışır; bu işte dokunulmaz
Keşif kararı 3: yeni — MOD-0317 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 4: yeni — MOD-0319 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 5: parent — MOD-0251 paketi bu işin yetki belgesidir; DL-3 onun dilimidir
Keşif kararı 6: yeni — hris-external-sor paketi yalnız başka bir dalda durur ve dış kayıt sistemini anlatır; o dala dokunulmaz
Keşif kararı 7: parent — HCM-EMP-01 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 8: parent — HCM-EMP-02 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 9: parent — HCM-EMP-03 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 10: parent — HCM-EMP-04 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 11: parent — HCM-EMP-05 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır

Hedef ajan giriş alanları (§17.4):
- Area ve modül: `HCM` / `Employees`; golden_reference compact; form_field_count 18 (17'si bu dilimde çizilir); Layout `_LayoutTenantShell`
- Kolon ve süzgeçler: DL-2'deki gibi, değişmez; yalnız yeni kayıt düğmesi ve taslak satırının sahibine form bağlantısı eklenir
- L10n: `EmployeeDraftCreate` (7 dil, bugün eski formun anahtarlarını taşır; kullanılmayan anahtar silinir); ortak metin `SharedResource`; yardım `PageHelpResource`. Her dilde gerçek çeviri
- Teslim öncesi: `verify_datatable_page.py` DL-3 komutu, `--reference compact`
- Hedef servis: Diten.HcmService (Domain, Application, Infrastructure, Persistence, Api, Application.Tests, LocalSeed **[DL-1]**)
- Aggregate ve alanlar: `EmployeeDraftSession` (`LinkedEmployeeId`, `LinkedPersonId`, `SimilarPersonDecision`, `SeenCandidateKeys`, `IsOpen` artık yazılır); yeni alan yok
- Komut ve sorgular: yeni CheckEmployeeDraftQuery, GetEmployeeDraftOptionsQuery, DecideSimilarPersonCommand, CancelEmployeeDraftCommand; değişen PatchEmployeeDraftCommand (kilit)
- Validator kuralları: paketin "Validation Rules" tablosu; gerekçe kırpılır, 3–500 karakter
- İzin anahtarları: create_draft, cancel-any-draft, read-tenant-wide (son ikisi Ö-6); Response<T> ve CustomBaseController uygulanır
- "CT okuması" paketin açık yazmadığı yerde Control Tower'ın kararıdır; işçi sormaz, uygular, raporda anar

**Ön koşullar**

| Ön koşul | Gelmeden ne bitmez | Taklitle ne ilerler |
|---|---|---|
| DL-1, DL-2 teslimi | Hiçbir madde başlamaz | Yok |
| Ö-3 dizin çifti (servis belirteci, kitle) ve Ö-4a (kişi arama) | AC-21'in üçüncü koşusu ve AC-22'nin ayrı koşusu (yalnız dizindeki pasif kişi) gerçek uçta; AC-18'in "hazır" sonucu canlıda | Arayüz ve gerçek istemci sınıfı, sahte belirteç ve sahte dizin sunucusuyla: bulundu, yok, birden çok sayfa, 1000 üstü, 400, 401, 403, 503, zaman aşımı, bozuk gövde. Sözleşme 3. adımdaki "Dizin araması" maddesidir; kaynağı `docs/roadmap/plans/four-modules-prereq-drafts/o4-people-directory.md` (4a, **taslak, onaysız**). Yol, kitle ve istemci adı **öneridir**; ayardan okunur, koda gömülmez. CT, onaylanan sözleşmeyle yeniden ölçer |
| Platform'un iç adresi (HCM ayarı) | Dizin aramasının canlı koşuları; çağrı Gateway'den geçmez | Sahte sunucu adresi testte verilir; ayar yoksa "arama yapılamadı" |
| Ö-5 (kiracı saat dilimi) | AC-68'in canlı kısmı; AC-23'te "o günde açık" hesabı | Sahte sunucu ve sabit saatle AC-68'in bütün koşuları |
| Ö-6 (`read-tenant-wide`, `cancel-any-draft`) | Canlı turda bütün form, AC-24, AC-67, AC-69 | Süreç içi testler; anahtarlar test JWT'sine yazılır |
| A-10 | Karar verilmiş (2026-12-24): sabit liste | — |
| AuthService iç adresi ve iç anahtarı (HCM ayarı) | AC-23'ün "elle atanan aynı e-postalı kullanıcı" koşusu canlıda | Uç bugün var (`internal/users/contacts`); sahte sunucuyla |
| Sahibin ikinci taban satırı izni | AC-76'nın taban kısmı ve birleştirme isteği | Komut koşulur, satır eklenmez, "izin bekliyor" yazılır |
| Kapsam izni: `frontend/Diten.Web/tests/unauthorized-surface.test.js` (paketin Repo Scope'unda yok) | AC-67'nin web testi: `Create` ve `Edit` haritaya girmezse takım kırmızı olur. Yalnız HCM satırları için dar yazılı izin yeter | Öteki her şey; izin yoksa engel diye raporlanır |

NE: MOD-0251 DL-3, yeni çalışan formu. Dört adımlı form (yeni ve düzenleme), taslak kaydetme, boş pozisyon ve yönetici, benzer kişi kararı, gönderim öncesi kontrol, taslak iptali (sahip ve süreç sahibi), taslak uçlarında kiracı geneli denetimi ve uç taraması. Kabul ölçütleri AC-18…AC-26 (AC-26 isteğe bağlı), AC-57, AC-67…AC-69, AC-76.

NEDEN: DL-1 eski formu kaldırdı; bugün ekrandan taslak açılamaz ve menüdeki bağlantı 404 verir. Onay (DL-4) doğru, eksiksiz ve yinelenmeyen isteğe dayanır; kontrol kuralları burada bir kez yazılır, DL-4 ve DL-5 aynı kodu çağırır. Risk HIGH: kişisel veri, kiracı, yetki, dış servis ve denetim aynı akıştadır.

NASIL:
0. DL-1 metninin 0, 1 ve 2. adımlarını uygula; web derlemesini de ölç. Paketin tahmini 5,5–8,5 saat, yaklaşık 47 dosya; rozet ayrıca 0,5–1 saat.
1. Test planı: bütün AC'ler ve Ek-1…Ek-6 için test adı, sabotaj ve beklenen kırmızı; sonradan daraltma.
2. Commit sırası. Her adım derlenir, testleri yeşildir, ayrı commit olur; yalnız açık dosya yoluyla stage et.
   a) Taslak uçlarında kiracı geneli denetimi ve uç tarama testi. DL-2'nin dört uçluk muaf listesi **[DL-2]** boşalır.
   b) `EmployeeDraftRules` ve kiracı saat dilimi istemcisi.
   c) `SimilarPersonMatcher` ve dizin arama istemcisi.
   d) Seçenekler: boş pozisyon ve yönetici.
   e) Kontrol sorgusu.
   f) Benzer kişi kararı ve PATCH kilidi.
   g) İptal komutu ve iki ucu; denetim defteri aynı commit'te.
   h) Web denetleyicisi, `EmployeeFormViewModel`, `Create`, `Edit`, `_Form` ve dört parça, `form.js`.
   i) Listede yeni kayıt düğmesi ve sahibin taslak satırından forma geçiş; istek özetinde iptal.
   j) Yedi dil, sayfa yardımı; doğrulayıcı; taban dosyası (izin varsa).
   k) İsteğe bağlı: adım rozeti. Sıkışırsa ilk bırakılacak parçadır.
3. Davranış: arka uç.
   - **Kiracı geneli.** Açma 403; kayda giden her uç (okuma, düzenleme, gönderme, kontrol, seçenek, karar, iki iptal) 404 ve gövdesi olmayan kaydınkiyle aynı. AC-69 taraması uçları koddan okur, kullanıcı uçlarının hepsini var olan kayıtla çağırır, sahte dış sunuculara giden çağrının 0 olduğunu ölçer. Listenin "boş", açmanın 403 sonucu ayrı ölçülür; muafiyet listesi boştur, yalnız DL-9'un `/me` ucu ileride girebilir.
   - **Kurallar tek yerde.** Zorunluluk, tarih ve uyum yalnız `EmployeeDraftRules`'tadır; taslak kaydı yalnız biçim ve uzunluk denetler. Kontrol sonucu alan kodu ve neden kodu döner, cümle dönmez; metin yedi dilde ekrandadır.
   - **Gün.** "Bugün" kiracı saat diliminden bulunur; saat enjekte edilir, `DateTime.UtcNow` doğrudan kullanılmaz. Platform'da aynı çözümü yapan `WorkingHoursProvider` servis içidir, HCM çağıramaz; Ö-5 ucu beklenir. Okunamazsa taslak kaydedilir, kontrol "hazır değil, saat dilimi okunamadı" der; UTC'ye sessizce düşülmez.
   - **Kontrol.** `GET …/check` yazma yapmaz ve denetim satırı üretmez. Yanıt: hazır mı, eksik alanlar (adımıyla), kural hataları, benzer kişi adayları, kararın durumu, okunamayan bağımlılıklar. Bir bağımlılık okunamazsa sonuç "hazır değil"dir; öteki eksikler yine listelenir. DL-3'te hazır sonucu gönderme açmaz.
   - **Boş pozisyon.** Birim ve pozisyon kullanıcının JWT'siyle okunur. Birim: şirkete ait, başlangıçta açık, bitişi yazılmamış. Pozisyon: o birimin, arşivsiz, `Active` durumda (CT okuması: Platform'un değerleri `Draft`, `Active`, `Frozen`, `Closed`; "açık" adlı değer yok), başlangıçta geçerli, bitişi yazılmamış; açık istihdamı ve başka kullanıcının birincil ataması yok. "Açık istihdam" yalnız DL-2'nin ortak yardımcısıyla **[DL-2]** bulunur: eski `active` istihdam, `IsOpen` alanı olmasa da pozisyonu doldurur. Tekil kısmi dizinler `IsOpen = true` koşulludur, eski kaydı yakalamaz; koruma bu denetimdir. Birincil atama: `Primary`, iptal edilmemiş, bitişi başlangıçtan önce olmayan. Atanan kullanıcının e-postası iş e-postasıyla aynıysa pozisyon boş sayılır ve bu işaretlenir. Pozisyonun hazır `IsVacant` değeri yetmez: HCM istihdamını, tarihi ve bu istisnayı bilmez. `contacts` yanıtında bulunmayan kullanıcı pozisyonu **boşaltmaz**; atama dolu sayılır.
   - **Dolu görünen pozisyon seçiliyse:** kaydedilmiş seçim silinmez; kontrol "pozisyon artık boş değil" der.
   - **Benzer kişi.** Eşleşme paketteki K14'tür. Çalışan ve açık istekte: iş ya da kişisel e-posta aynı; ya da doğum tarihi aynı ve ad soyad aynı. Ad karşılaştırması: kırpılır, iç boşluk teke iner, büyük-küçük ve Türkçe harf farkı kalkar (ı, İ, I, i bir; ş-s, ğ-g, ü-u, ö-o, ç-c bir). Yalnız `ToLower` yetmez. İkinci adın katılıp katılmadığı pakette yazmaz (CT okuması: ad ve soyad karşılaştırılır, ikinci ad farkı eşleşmeyi bozmaz). Taslağın kendisi aday değildir. İptal edilmiş istek aday değildir; istihdamı iptal edilmiş çalışan adaydır.
   - **Dizin araması** servis belirteciyle, yalnız adla; kullanıcıdan dizin arama izni istenmez.
     - Sözleşme (Ö-4a taslağı **[Ö]**): `POST /api/internal/v1/organization-directory/persons/search`, gövde `{ query, includeInactive, take, match, after }`, `take` 100, `match: "exact"` (adın tamamı eşit, harf farkı sayılmaz), `after` ilk sayfada boş; yanıt `Response<T>` içinde `{ items: [{ id, displayName, status }], hasMore, nextAfter }`. Kitle `TRUSTED_ORGANIZATION_DIRECTORY_CONSUMER` (öneri), servis adı `Diten.HCM`. Belirteç tek kiracı içindir: önbelleğe alınırsa anahtarı kiracıyı taşır.
     - **Ad adreste taşınmaz:** gövdede gider, çağrı Platform'a doğrudan yapılır ve Gateway'den geçmez. Adres, sorgu, başlık ve günlük adı taşımaz. Bugünkü `GET` kişi araması (`PersonsController.cs`, `query` sorgusu) kullanılmaz.
     - `includeInactive: true` gönderilir: varsayılan pasifleri gizler, AC-21 ve AC-22 pasif kişiyi ister.
     - Harf farkını dizin geçer; HCM gelen satırı yukarıdaki kuralla yeniden karşılaştırır, içinde geçen ama aynı olmayan ad aday olmaz. Yanıt adı tek metin taşır (CT okuması): "ad soyad" ile, ikinci ad varsa ayrıca "ad ikinci ad soyad" ile sorulur, en çok iki arama, her biri sayfa sayfa. Yalnız dizinde yazılı ikinci ad bulunamaz; sınır olarak raporla.
     - Dizindeki kişi bir çalışanın `PersonId` değeriyse ayrı aday olmaz, çalışan adayıyla birleşir (CT okuması).
     - **Sonuna kadar oku.** `hasMore` bitene dek `nextAfter` değeri `after` olarak gönderilir. Arama başına üst sınır 10 sayfadır (1000 kişi) ve HCM ayarıdır (öneri). Sayfa süresi 3 saniye, sayfa başına bir yineleme; ekranda bütün aramaların toplamı 10 saniye. `hasMore` doğru ama `nextAfter` boş ya da öncekiyle aynıysa yanıt bozuktur. Okunan sayfaların adayları gösterilir; arama bitmeden "benzer yok" denmez ve "atla" düğmesi yoktur.
     - **Geçici durum:** sayfa okunamadı (503, zaman aşımı, bozuk gövde) ya da 10 saniye doldu. "Aday yok" sayılmaz, taslak kaydı etkilenmez, kontrol hazır değildir: "Benzer kişi denetimi şu an yapılamadı. Taslağınız kayıtlı, biraz sonra yeniden deneyin." 400, 401 ve 403 aynı iletiyi verir, yinelenmez, işletime bildirilir.
     - **Kalıcı durum:** sınır kadar kişi okundu ve `hasMore` hâlâ doğru; neden kodu `PERSON_SEARCH_LIMIT_EXCEEDED` (öneri). Yeniden denenmez, işletime ad yazılmadan bildirilir (sağlık uyarısı), kontrol hazır değildir: "Rehberde bu adla 1000'den çok kayıt var, denetim tamamlanamadı. Taslağınız kayıtlı. Destek ekibine bildirildi; sınır yükseltilince yeniden denetleyin." Metindeki sayı ayardan gelir. Sınır yükseltilince aynı taslak denetimden geçer. İki ileti yedi dildedir.
   - **Aday yanıtı:** ad soyad, çalışan no, birim, durum, neden, seçilebilir mi. Doğum tarihi, e-posta ve telefon özellik adıyla da yoktur; hangi e-postanın eşleştiği yazılmaz, yalnız "aynı e-posta".
   - **Karar.** Gövde kararı, seçilen adayın anahtarını ve ekranda görülen aday listesini taşır; `If-Match` ve yineleme anahtarı zorunlu. Sunucu adayları yeniden bulur: liste değiştiyse 409 ve yeni liste. Açık isteği ya da ortak yardımcıya göre açık istihdamı olan aday 409; eski `active` istihdam da buna girer. "Aynı kişi": `LinkedPersonId` ve çalışan varsa `LinkedEmployeeId` yazılır; ad ve doğum tarihi kayıttakiyle değişir. Yalnız dizindeyse yalnız ad kilitlenir, doğum tarihi kalır. "Farklı kişi": görülen adaylar saklanır, bağ ve kilit kalkar.
   - **Kararın düşmesi (CT okuması).** Ad, doğum tarihi, iş ya da kişisel e-posta değişince "Farklı kişi" kararı ancak yeni aday kümesi görülenlerin dışına çıkarsa geçersizdir; "Aynı kişi" kararı durur. Kilitli alanı değiştiren PATCH 409'dur (`HCM_CONFLICT`), sessizce yutulmaz. Kilit, kullanıcı "Farklı kişi" seçince açılır; doğum tarihi kullanıcının görmediği değerse boşalır.
   - **"Kayıtta var".** Kilitlenen doğum tarihi, kullanıcı aynı tarihi yazmadıysa ve `view_sensitive` yoksa taslağın hiçbir yanıtında (okuma, düzenleme, kontrol, özet, geçmiş) dönmez; yerine işaret döner. DL-1'in "sahibi okuduğu için karartma yoktur" kuralının **tek istisnasıdır**.
   - **İptal.** Tek komut, iki uç: sahip (`create_draft`) ve süreç sahibi (`cancel-any-draft`). Nedenli, `If-Match`'li. Yalnız `Draft`; başka durum 409 (DL-4 genişletir). `RequestStatus = Cancelled`, `IsOpen = false`; kayıt silinmez, neden geçmişe yazılır, **denetime yazılmaz**. Sahip olmayan `/cancel` 404, anahtarsız `/cancel-any` 403, anahtarlı ama kiracı geneli olmayan 404. İptal edilmiş taslakta PATCH ve karar 409. İki kez iptal: aynı anahtar 200, yeni anahtar 409.
   - **Konu kişi (K5):** iptal isteyenin e-postası taslaktaki iş e-postasıyla aynıysa 403; bu dilimde yalnız e-postaya bakılır. Belirteç e-postayı `email` adıyla taşır (`TokenService.cs:36`); `sub` gibi bu da varsayılan eşlemeyle `ClaimTypes.Email`'e döner, iki ad da okunur. Belirteçte e-posta yoksa iptal 403'tür.
   - **Eşzamanlılık.** Aynı sürüme düzenleme ile iptal birlikte: biri 200, öteki 409. İki taslak aynı kişiyi aynı anda seçer: tekil dizin ikinciyi reddeder, 500 değil 409. `EnlistAsync` yazma başarılı olunca, iş yapmayan başarıda `DeclareNoChange` açık işlemde.
   - **Denetim.** İptal `hcm.employee-draft.cancelled` (`LifecycleTransition`, durum), karar `hcm.employee-draft.similar-person-decided` (`Update`, karar kodu). İkisi `ICentralAuditRegulated` ve `ICentralAuditEventName` taşır, defterde `hcm-merkezi-iletim` yoluna yazılır; `PinnedCounts` 0 kalır.
4. Davranış: form.
   - **Adımlar.** Dördü baştan açık; eksik adımdan çıkış engellenmez. Emsal `Wizard.cshtml`; `maxReachedStep` kilidi ve kilitli adım düğmesi alınmaz. Adımlar `d-none` ile gizlenmez: ortak sayaç `.d-none` altını saymaz. bs-stepper bölmeyi CSS ile gizler, bu yeterlidir. "Kalanı sonra doldur, kontrole geç" son adıma götürür. `_Form.cshtml` adımları `<section>` ve yerelleştirilmiş başlıkla kendisi taşır; parçalar yalnız alanları.
   - **Sayaç.** Yalnız ortak betik. Zorunlu 10, belirli sürelide 11. Seçim alanları **boş** başlar: AC-19 sözleşme türü seçilince sayının 3'ten 4'e çıkmasını ister, ön seçim bunu bozar. Süresize dönünce bitiş alanı gizlenir **ve** boşalır. Betik değerleri kodla yazılınca `change` olayı gönder, yoksa sayaç eski kalır. "Kayıtta var" doğum tarihi girdi değil düz metindir ve sayılmaz; payda 9 olur (CT okuması). Razor'da `required`, yıldız ve `EmployeeDraftRules` aynı alan listesini vermelidir; bir test üçünü karşılaştırır.
   - **Taslak ne zaman kaydedilir (CT okuması).** `check` ve `options` uçları taslak kimliği ister; yeni formda kimlik yoktur ve paket bunu anlatmaz. Kural: düğmeyle kaydedilir; ayrıca pozisyon listesi istenirken ve son adıma girilirken **değişmiş alan varsa** önce kaydedilir ve "Taslak kaydedildi" yazılır. İlk kayıt açma, sonra düzenlemedir (açma isteği alan taşımaz **[DL-1]**); adres sayfa yenilenmeden `Edit/{id}` olur. Tamamen boş formda taslak **açılmaz**: son adım eksikleri formdaki zorunlu işaretlerden listeler. Başka kendiliğinden kayıt yoktur.
   - **Kayıt.** Yalnız değişen alan gider; boşaltılan alan `null`. Yineleme anahtarı deneme boyunca aynıdır, yeni değişiklikte yenilenir. Çift tıklama tek kayıt açar. 409'da yazılanlar silinmez: "Taslak başka yerde değişti" ve yeniden yükleme seçeneği. Hata ve oturum bitişinde de alanlar durur. Form verisi `localStorage`'a ya da adrese yazılmaz.
   - **Son adım.** Girilenlerin özeti, eksikler bağlantıyla (tıklayınca adım açılır, alan odaklanır), adım başına "Düzelt", adaylar ve karar, okunamayan bağımlılıklar, "hazır / hazır değil". Gönderme düğmesi çizilmez (DL-4); yerine düğme gibi görünen bir şey konmaz.
   - **Bağımlı seçim.** Şirket değişince birim, birim ya da başlangıç değişince pozisyon yeniden okunur; uymayan seçim kalkar ve bu söylenir. Yavaş gelen eski yanıt yeni seçimin üstüne yazmaz. Yönetici salt okunur, sayılmaz; "yok" ile "okunamadı" ayrıdır.
   - **İzin eksikse (AC-57).** `mdm.legal-entities.read`, `platform.organization-units.read`, `platform.positions.read`, `platform.position-assignments.read`: hangisi yoksa ilgili alanın yerinde adıyla "şu izin gerekli" yazar; boş liste ve sonsuz bekleme yok. Dış servis 403'ü ile kesinti ayrı metindir.
   - **UAS-001.** `Create` ve `Edit`: `create_draft` ve `read-tenant-wide` yoksa denetleyici 403 yazar, görünüm `_AccessDenied` çizip durur. Başkasının ya da olmayan taslağın `Edit` adresi: form çizilmez, tek "bulunamadı" açıklaması ve listeye dönüş; taslağın var olduğu söylenmez.
   - **Liste ve özet.** Yeni kayıt düğmesi yalnız iki izin birlikteyken. Ad bağlantısı: sahibinin `Draft` satırı `Edit`'e, ötekiler istek özetine. Özetteki iptal düğmesi yalnız `cancel-any-draft` ile, gerekçeli onay penceresinde; sahibi kendi formundan iptal eder.
   - **Web vekilleri.** Durum değiştiren her yeni ve kalan vekil (`POST`, `PATCH`) `[ValidateAntiForgeryToken]` ister, `form.js` belirteci başlıkla yollar; bugünkü vekillerde yoktur, kimlik çerezle taşınır. Vekil günlüğüne gövde yazılmaz.
   - **Alan kalıbı.** Tarih `DitenDateField` (yazılan tarih yanlış okunursa alan geçersizdir), alan `.diten-field`, `EmployeeFormViewModel` nullable. Telefon alanı `tel`, e-posta `email` türü. Metin alanlarında `maxlength` kuraldaki sınırdır.
   - **Klavye ve erişilebilirlik.** Enter istemeden iptal çalıştırmaz. Eksik bağlantısı alana odaklanır, sayaç ve kayıt iletisi `aria-live`. Sayfa kendi `keydown` dinleyicisini yazmaz.
   - **Telefon (375×812).** Adım çizelgesi içeriğin üstüne iner, alanlar tek sütun, kaydet ve ileri düğmeleri erişilir, sayfa yana kaymaz, tarih ve Select2 açılırları taşmaz. Arapçada çizelge, sayaç ve ok yönü ters.
   - **Yardım.** Form için `ViewData["PageCode"]` ile `EMPLOYEEFORM` (CT okuması; kod seçimini paket bırakır): `Nav.Page.EMPLOYEEFORM` ve `Help.EMPLOYEEFORM.*` yedi dilde **aynı commit'te**, yoksa yardım testi kırmızı olur. Ö-9 form sayfasını kaydederse aynı kodu kullanmalıdır.
5. Alan tablosu: nerede giriliyor, nerede görünüyor. Ekranı göstermeden önce her satırı tek tek denetle.
   | # | Alan | Girildiği yer | Zorunlu | Denetim türü | Son adım | Liste | İstek özeti | Profil (onaydan sonra) |
   |---|---|---|---|---|---|---|---|---|
   | 1 | Şirket | Adım 1 | Evet | Aramalı seçim | Evet | — | Evet | Genel |
   | 2 | Başlangıç tarihi | Adım 1 | Evet | Tarih | Evet | Evet | Evet | Genel |
   | 3 | Çalışan türü | Adım 1 | Evet | `permanent`, `intern` | Evet | — | Evet | Genel |
   | 4 | Sistem kullanıcısı | **DL-8** | — | Çizilmez | — | DL-8 | — | DL-8 |
   | 5 | Ad | Adım 1 | Evet | Metin, 100 | Evet | Evet | Evet | Genel |
   | 6 | İkinci ad | Adım 1 | — | Metin, 100 | Evet | Evet | Evet | Genel |
   | 7 | Soyad | Adım 1 | Evet | Metin, 100 | Evet | Evet | Evet | Genel |
   | 8 | Doğum tarihi | Adım 1 | Evet | Tarih | Evet, ya da "kayıtta var" | — | `view_sensitive` | Genel, `view_sensitive` |
   | 9 | İş e-postası | Adım 1 | Evet | E-posta, 256 | Evet | — | Evet | Genel |
   | 10 | Birim | Adım 2 | Evet | Aramalı seçim | Evet | Evet | Evet | Genel |
   | 11 | Pozisyon | Adım 2 | Evet | Boş pozisyonlar | Evet | Evet | Evet | Genel |
   | — | Yöneticisi | Hesaplanır | — | Salt okunur | Evet | Evet | Evet | Genel |
   | 12 | Sözleşme türü | Adım 2 | Evet | `indefinite`, `fixed-term` | Evet | — | Evet | İş ve sözleşme |
   | 13 | Sözleşme bitişi | Adım 2 | Belirli süreli | Tarih, koşullu | Evet | — | Evet | İş ve sözleşme |
   | 14 | Çalışma biçimi | Adım 2 | — | `full-time`, `part-time` | Evet | — | Evet | İş ve sözleşme |
   | 15 | Deneme süresi bitişi | Adım 2 | — | Tarih | Evet | — | **Yok** (paket saymaz) | İş ve sözleşme |
   | 16 | İlk işe giriş tarihi | Adım 2 | — | Tarih; boşsa gönderimde başlangıç | Evet | — | **Yok** (paket saymaz) | İş ve sözleşme |
   | 17 | Kişisel e-posta | Adım 3 | — | E-posta, 256 | Evet | — | `view_sensitive` | İletişim |
   | 18 | Cep telefonu | Adım 3 | — | 32; rakam, boşluk, `+ - ( )` | Evet | — | `view_sensitive` | İletişim |
   | — | Benzer kişi kararı | Son adım | Aday varsa | Tek seçim | Evet | — | — (paket saymaz) | — |
   | — | İptal nedeni | İptal penceresi | Evet | 3–500 | — | — | Geçmiş | — |
6. Prototip 7 ile fark (`docs/roadmap/plans/employee-prototype-v7/`). Paketin yazdığı: iptalde neden zorunlu; iptal yalnız sahip ya da süreç sahibi; benzer kişide e-posta da bakılır; değer listeleri sabit; sistem kullanıcısı yok. Paketin fark tablosunda olmayanlar:
   - Prototipte **yedi** adım vardır; paket "prototip dört adımlıdır" der. Kapsam içi içerik üç adım ve kontroldür; "Kişisel ve hassas", "Eğitim ve deneyim", "Evraklar" adımları ile "Ek iş bilgileri", adres ve acil durum bölümleri çizilmez, "yakında" diye de konmaz.
   - Prototip şirketi, "Kadrolu", "Süresiz" ve "Tam zamanlı"yı seçili açar; burada hepsi boş (AC-19).
   - "Onaya gönder" düğmesi yok (DL-4). "Vazgeç" kaydetmeden listeye döner; değişiklik varsa sorar (CT okuması).
   - Benzer kişi kutusu prototipte birinci adımdadır; burada son adımdadır, çünkü arama sunucudadır ve kaydedilmiş taslağa bakar (CT okuması). Birinci adımda alan değiştirilince karar istenmez.
   - Prototip taslağı sorusuz iptal ettirmez, yeni kişi adını her yerde gösterir; parça etiketleri ve rol seçici ürüne girmez.
7. AC başına test ve sabotaj. "Paket" yazan satırların sabotajı pakettendir; ötekileri bu metin ekler. Süreç içi testler imzalı gerçek JWT ile koşar; dış servisler sahte sunucu, istemciler gerçek sınıftır.
   | AC | Test | Sabotaj |
   |---|---|---|
   | AC-18 | Boş formda son adım açılır, on eksik bağlantıyla listelenir, taslak oluşmaz; kaydet açık, sonuç "hazır değil" | Adım kilidini geri koy |
   | AC-19 | 3 / 10, belirli süreli 4 / 11, süresiz 4 / 10 ve bitiş boş; kayıtta da `null` | Bitişi gizle ama boşaltma; ayrıca adımı `d-none` ile gizle |
   | AC-20 | On yedi alan doldurulur, yeni oturumda aynı değerle gelir; boşaltılan alan boş kalır | Bir alanı yükleme eşlemesinden çıkar |
   | AC-21 | `IŞIK ÖZGÜR` / `ışık özgür` aynı doğum tarihi; farklı ad aynı iş e-postası; yalnız dizinde pasif kişi; kullanıcıda dizin arama izni yok. Dizin 503 (ilk ve ikinci sayfada): taslak kaydedilir, kontrol hazır değil, geçici ileti. 101 aynı adlı kişi: hepsi aday, karar verilince hazır. 1000 kişi geçer; 1001 kişide hazır değil, kalıcı ileti, yineleme yok; ayar yükseltilince aynı taslak geçer. Kararsız hazır değil. Sahte sunucu istek satırını kaydeder: yöntem `POST`, adreste ve başlıkta ad yok, `includeInactive` doğru, `match` `exact` | Paket: kültürsüz `ToLower`; ayrıca dizin hatasını "aday yok" say; ayrıca ikinci sayfayı okuma; ayrıca 1001 kişide sınırı yok say; ayrıca kalıcı durumu geçici gibi yinele; ayrıca `match`'i kaldır; ayrıca adı sorguya taşı; ayrıca `includeInactive`'i kaldır |
   | AC-22 | Aynı kişi: ad ve tarih kilitli, sunucu değişikliği 409; açık işi olan aday 409; ham belge olarak yazılmış, `IsOpen` alanı olmayan `active` istihdamlı aday da seçilemez ve 409; ham yanıtta üç hassas alan yok. Yalnız dizinde: yalnız ad kilitli. `view_sensitive` yokken "kayıtta var" | Sunucudaki kilidi kaldır; ayrıca aday yanıtına `DateOfBirth` ekle; ayrıca aday denetiminde yardımcı yerine yalnız `IsOpen = true` kullan |
   | AC-23 | Dolu, arşivli, `Frozen`, bitişli, başka birimdeki ve elle atanmış pozisyon gelmez; aynı e-postalı elle atama gelir; yönetici dolar. `IsOpen` alanı olmayan `active` istihdamın pozisyonu gelmez | Açık istihdam denetimini atla; ayrıca yardımcı yerine yalnız `IsOpen = true` kullan; ayrıca elle atamayı atla; ayrıca `contacts`'ta olmayanı boş say |
   | AC-24 | Dört koşu: anahtarsız 403, nedenle iptal, nedensiz 400, kiracı geneli yok 404; taslak yalnız ikincide değişir; denetimde neden metni yok. Ayrı koşu: iş e-postası kendisininki olan taslağın iptali 403 | `cancel-any-draft` denetimini kaldır; ayrıca nedeni denetim bilgisine ekle; ayrıca `ClaimTypes.Email` okumasını kaldır |
   | AC-25 | Yedi dilde anahtar kümeleri eşit, görünüm ve betikte yazılı metin yok; yön ve sayaç CT'nin ekran turunda | Bir dilden anahtar sil |
   | AC-26 (isteğe bağlı) | Adım etiketinde dolan / toplam; ortak sayacı kullanan formlarda işaretleme aynı | Rozeti seçmesiz bütün formlara aç |
   | AC-57 | Dört iznin her biri tek tek eksik: adı yazar, bekleme biter | 403'ü boş listeye çevir |
   | AC-67 | İki ayrı koşu: açıklama, form ve sayaç yok, yönlendirme yok; uç 403, taslak ve denetim satırı yok. Harita sayfa başına tek anahtar ölçer; ikinci anahtarı (`read-tenant-wide`) `Create` ve `Edit` için `hcm-employee-*.test.js` ölçer | Görünüm kapısını kaldır; ayrıca kapıdan yalnız `read-tenant-wide` koşulunu kaldır; ayrıca açmayı muaf listeye ekle |
   | AC-68 | 31 Ocak 21:30 UTC, İstanbul: doğum 31 Ocak geçer, 1 Şubat reddedilir; bitiş 31 Ocak reddedilir, 1 Şubat geçer. Saat dilimi yok: kaydedilir, hazır değil | Paket: UTC kullan |
   | AC-69 | Bütün kullanıcı uçları koddan okunur, var olan kayıtla çağrılır: 404, kayıt aynı, dış çağrı 0. Testin gördüğü uç sayısı sıfır değildir | Paket: denetimi bir yazma ucunda atla |
   | AC-76 | Sayfalarda `Layout`; doğrulayıcı çıkış 1 ve iki satır; yan panel satırı tabandan silinmiş | Bir sayfadan `Layout` satırını sil |
   | Ek-1 Kiracı | B kiracısında **aynı** `OwnerUserId`, aynı e-posta, ad ve doğum tarihi: aday çıkmaz; B taslağının kontrol, seçenek, karar ve iki iptal ucu 404; B'nin dolu pozisyonu A'yı etkilemez. B istihdamı, A'nın seçeceği **aynı** `PositionId` değerini taşır; başka bir B istihdamı A'daki seçilebilir adayın `EmployeeId` değerini taşır. İkisi de açıktır; A'da pozisyon boş kalır, aday seçilebilir | Süzgeci taslak, çalışan ve istihdam sorgusundan ayrı ayrı çıkar |
   | Ek-2 Günlük ve denetim | Her uç, dış servisler açık ve kapalıyken yapay değerlerle: günlük, giden kutu, hata gövdesi ve adreste yok | HCM günlük süzgecini kaldır; ayrıca karar olayına aday adını ekle |
   | Ek-3 Eşzamanlılık | Düzenleme ile iptal; iki taslak aynı kişi; aynı anahtarla iki karar: 500 yok, tek geçmiş ve tek denetim satırı | Tekil dizini kaldır; ayrıca sürüm denetimini kaldır |
   | Ek-4 Karar | Karardan sonra yeni aday gelir: hazır değil; ilgisiz alan değişir: karar durur; eski aday listesiyle karar 409 | Görülen aday karşılaştırmasını kaldır |
   | Ek-5 İstek sahteciliği | Belirteçsiz `POST` ve `PATCH` vekili reddedilir (kaynak taraması; canlı ölçüm CT'nin) | Bir vekilden özniteliği kaldır |
   | Ek-6 Ham belge | İptal ve "Aynı kişi" sonrası Mongo'daki ham belge okunur: `IsOpen`, bağlar metin olarak, silme yok; geçmişte eski ve yeni değer; eski sahipsiz taslak değişmemiş | `IsOpen` yazımını atla |
8. LocalSeed **[DL-1]** **[DL-2]**: eklenir: `IŞIK ÖZGÜR` benzeri yapay kayıt, istihdamı iptal edilmiş çalışan, açık istekli kişi, `IsOpen` alanı olmayan eski `active` istihdam (DL-2'de yoksa), dolu ve boş pozisyona denk istihdamlar. Kişi adları uydurmadır.
9. Kabul kanıtı (E4). Senin payın süreç içi uç hattı, geçici çoğaltma kümesi ve vitest. Taslağı ekrandan açma, kaydetme, kapatıp açma, iptal; telefon genişliği, Arapça ve konsol CT'nin canlı turundadır; sıralı listeyi yaz. "PASS" kapanış değildir.

YAPMA:
- Güvenlik: main'e dokunma, push/PR yok, `git add -A` yok, canlı/servis yok, sır okuma yok (`.env`, `appsettings.Development.local.json`, usersecrets, `~/.ssh`, `~/.config`); başka modül dosyası gerekirse DUR.
- `gateway/**` değişmez. Hatalı yanıtta Ocelot'un sorgulu adresi günlüğe yazması **kapsam dışıdır, ayrı izin ister** (DL-2, "Günlük, Gateway"); dizin araması Gateway'den geçmediği için bu işi etkilemez.
- Dizin arama izni olmayan kullanıcıya izin eklemek, `platform.person.search` istemek ya da Platform'a uç yazmak yok. Gelmemiş ön koşulu üretim koduna sahte yanıt koyarak kapatma; taklit yalnız testtedir.
- `_LayoutTenantShell.cshtml`, `Views/MasterData/LegalEntities/**` ve ortak betikler değişmez; tek istisna AC-26 için `required-fields-tracker.js` (bugün kendi testi yoktur; ölçüm `hcm-employee-*.test.js` içine yazılır).
- `EmployeesController.cs`, `CoreHrEmployeeMasterModels.cs`, `SharedResource` ve `PageHelp*` DL-2 ile ortaktır: yalnız ekle, sırala ya da biçimle değiştirme.
- Taban dosyasına sahibin izni olmadan satır ekleme. Doğrulayıcı betiğini değiştirme, onun için ölü kod yazma.
- Kapsam dışı: gönderme düğmesi ve akışı, sistem kullanıcısı alanı, ek iş bilgileri, adres, evrak, hassas alanlar, serbest not alanı, yeni sekme.
- Testi yeşile çevirmek için kuralı ya da beklenen değeri gevşetme. Kod yorumuna belge yolu yazma.

DOĞRULA:
1. `dotnet build services/Diten.HcmService/Diten.HcmService.sln -m:2` — 0 hata.
2. `dotnet test services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/Diten.HcmService.Application.Tests.csproj -m:2 --logger "trx;LogFileName=hcm.trx"` — geçen, kalan, atlanan.
3. Mimari takım ve `python3 scripts/known_failures.py check <trx> --suite TenantArchitecture.ArchitectureTests` — g adımından sonra ve sonda, çıkış 0.
4. `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --api-profile proxy --format gaps --reference compact` — çıkış 1 ve tam iki satır.
5. `frontend/Diten.Web`: bir kez `dotnet build -m:2`; vitest'in **tamamı** bir kez, sonda; arada yalnız ilgili dosyalar. `dynamic-module-menu-never-silent` yeşil kalır.
6. Yedi dil dosyasında anahtar kümeleri eşit, değer boş değil, İngilizceyle aynı kalan değer gerekçeli.
7. `git diff --name-only` Expected HEAD'e göre: her dosya izinli yollarda. `git status --short` boş.

Durma koşulları:
- HEAD, dal, worktree ya da paket sha256'sı farklı; ağaç kirli; DL-1 ya da DL-2'nin bıraktığı sözleşme bu metnin varsaydığından farklı.
- Doğrulayıcı iki satırdan farklı sonuç veriyor.
- İzinli yollar dışında bir dosya gerekiyor (ön koşul tablosundaki test dosyası dahil): dokunma; modül, dosya, sorun, neden şimdi, risk, seçenekler ve öneri ile yaz.
- Ö-3, Ö-4a ya da Ö-5 teslim edildi ama sözleşmesi sahte sunucununkinden farklı: farkı yaz, tahminle uydurma.
- Alan, izin anahtarı, olay ya da hata kodu uydurmak gerekiyor; iki paket cümlesi çelişiyor (CT okuması yazılanlar dışında).
- Bir sabotaj kırmızıya dönmüyor ya da aynı test iki düzeltmeden sonra kırmızı.
- Sır, canlı veri, ağ ya da çalışan servis gerekiyor.
Durunca: işi derlenir hâlde commit et, engeli ve tek önerini yaz, bekle.

Rapor formatı:
1. Sonuç: PASS, KISMEN ya da DUR; tek cümle neden. Çalışan model.
2. Dal, commit listesi (sha, konu).
3. AC tablosu (on dört madde, altı Ek): test adı, yeşil, sabotaj, kırmızının ilk satırı, geri alınmış yeşil. AC-26 yapılmadıysa "bırakıldı".
4. Her ön koşul için: geldi mi, hangi koşu yalnız taklitle ölçüldü. Taklitle geçen madde "kabul edildi" yazılmaz.
5. Doğrulayıcı çıktısı olduğu gibi; taban dosyasında silinen ve izin bekleyen satırlar; `quality-gate-datatable` maddeleri.
6. Alan tablosu: her hücre için ölçülen gerçek yer; prototiple kalan farklar.
7. Komutlar: çıkış kodu, sayılar, süre, `uptime`. Başlangıç, bitiş, adım süreleri; 5,5–8,5 saatle fark.
8. CT'nin canlı turu için sıralı liste; uygulanan CT okumaları, paketle çelişen gerçekler, açık riskler. Sahibe bilgi: kullanıcı kaydet düğmesine basmadan, pozisyon listesi ya da son adım açılırken taslak oluşabilir. DL-5'e not: tekil dizin eski etkin istihdamı yakalamaz, istihdam açılırken ortak yardımcı da çağrılmalıdır. Ölçülmeyen şey "ölçülmedi" diye yazılır.
