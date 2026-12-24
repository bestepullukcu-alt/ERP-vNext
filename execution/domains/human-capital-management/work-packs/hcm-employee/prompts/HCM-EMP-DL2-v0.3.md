@[.antigravity/agents/backend-architect.md]
WP: HCM-EMP-DL2 · Prompt HCM-EMP-DL2-P v0.3
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/hcm/mod-0251-dl2-r1 · Expected HEAD: b321fb4b606493ae9991f861794c8a615f02c600 · Worktree: /Users/alitufanoglu/ERP-vNext/.claude/worktrees/hcm-emp-dl2-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, uyum, kaldırma
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md
İzinli yollar: services/Diten.HcmService/**, frontend/Diten.Web/Controllers/HCM/EmployeesController.cs, frontend/Diten.Web/Views/HCM/Employees/**, frontend/Diten.Web/Resources/Views/HCM/Employees/**, frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/**, frontend/Diten.Web/tests/hcm-employee-*.test.js, frontend/Diten.Web/Resources/SharedResource.en.resx, frontend/Diten.Web/Resources/SharedResource.tr.resx, frontend/Diten.Web/Resources/SharedResource.fr.resx, frontend/Diten.Web/Resources/SharedResource.es.resx, frontend/Diten.Web/Resources/SharedResource.zh.resx, frontend/Diten.Web/Resources/SharedResource.ar.resx, frontend/Diten.Web/Resources/SharedResource.ru.resx, frontend/Diten.Web/Resources/PageHelpResource.en.resx, frontend/Diten.Web/Resources/PageHelpResource.tr.resx, frontend/Diten.Web/Resources/PageHelpResource.fr.resx, frontend/Diten.Web/Resources/PageHelpResource.es.resx, frontend/Diten.Web/Resources/PageHelpResource.zh.resx, frontend/Diten.Web/Resources/PageHelpResource.ar.resx, frontend/Diten.Web/Resources/PageHelpResource.ru.resx, frontend/Diten.Web/Services/Help/PageHelpCatalog.cs, tests/ui-compliance-baseline.tsv
Korunan yollar: services/Diten.Platform/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.Building.Blocks/**, services/Diten.HumanCapitalService/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, .github/**, scripts/**, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**, frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js, frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js, frontend/Diten.Web/wwwroot/assets/js/shared/**, frontend/Diten.Web/tests/unauthorized-surface.test.js, frontend/Diten.Web/tests/page-help-ledger.test.js, frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js, tests/architecture/TenantArchitecture.ArchitectureTests/MongoTestDatabaseGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs, frontend/Diten.Web/Models/**, frontend/Diten.Web/wwwroot/assets/js/custom/**, tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs, tests/architecture/audit-ledger/**
Kapsanan dilim: DL-2

Durum: TASLAK, dağıtım izni değildir. Paket sha256'sı c6cfa1f89a778a40b0c4976413a3b6b95604e83fc6f8f0770e54b3777c8bbc8d; pakette sahip onayı henüz yoktur. Expected HEAD bu metin yazılırken ölçülen origin/main'dir ve DL-1'i içermez: DL-2, DL-1'in teslim ettiği sürümün üstünde başlar. Dağıtımdan önce Control Tower (CT): onay satırını CT dalında ölçer (S-115: satırın, paket sürümünün ve inceleme kayıtlarının ana dala girmesi şart değildir, CT dalındaki commit yeter); DL-1 teslimini kabul eder; aşağıda **[DL-1]** işaretli her cümleyi teslim edilen kodda yeniden ölçüp metni yeniler; dalı ve worktree'yi açar, Expected HEAD'i yeniden yazar, `HCM-EMP-DL2`'yi kuyruğa kaydeder, prompt'u inceletir, kapıyı `--prepare` olmadan koşar. DL-1, DL-2 ve DL-3 aynı yayında çıkar; DL-2 tek başına yayımlanmaz. DL-3 ile aynı anda yazılmaz.

Ajan: tek yazıcı. Lider rol `backend-architect`; ekran adımlarında `frontend-ui-ux`, dil adımında `l10n-agent` rol dosyası okunur ve ona uyulur. Alt ajan açılmaz (CT okuması: paket üç rol sayar, sıra tek yazıcıda kalır). Claude Code'da tür yoksa `general-purpose`, model Opus. Gerçekte çalışan model rapora yazılır.

**Ortak kurallar.** DL-1 iş metninin (v0.4) şu bölümleri burada da geçerlidir, yinelenmez: NASIL 0 (zaman, ortam), 1 (makine), 2 (taban ölçümü); 5'in "Sahiplik", "Kullanıcı ve kapsam", "Günlük", "Hata", "Model bağlama hatası" ve "Dış yanıt" maddeleri; 6'nın giriş paragrafı (önce yeşil, sabotajla kırmızı, geri alınmış yeşil); YAPMA'nın Mongo ve test adı kuralları. Çelişirse bu metin önce gelir.

Önce oku (sırayla):
1. execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md — yetki belgesi; en az: Bilinçli farklar, Entity Fields, Repo Scope, Dependencies (Ö-6, Ö-9), Runtime Constraints 1, 2, 6, 8-10, Layout & Shell Contract, Frontend File Contract, Beklenen sapmalar, Validation Rules (K13), Authorization Convention, AC-11…AC-17, AC-62, AC-63, DL-2, Page Help
2. AGENTS.md — §1, §4, §6, §6.1, §9
3. execution/domains/human-capital-management/domain-config.md — domain sınırı
4. execution/domains/human-capital-management/work-packs/hcm-employee/prompts/HCM-EMP-DL1-v0.4.md — ortak kurallar; bu metin ona atıf yapar
5. docs/records/reviews/MOD-0251/2026-12-24-c6cfa1f8.md — paketin bu sürümünün inceleme kaydı
6. docs/records/reviews/MOD-0251/2026-12-25-HCM-EMP-DL2-v0.1-prompt.md — önceki sürümün bulguları; bu sürüm onları kapatır
7. .antigravity/rules/multi-tenancy.md — kural
8. .antigravity/rules/data-scope-enforcement.md — kural
9. .antigravity/rules/security-jwt.md — kural
10. .antigravity/rules/permission-key-standard.md — kural
11. .antigravity/rules/unauthorized-surface-standard.md — kural
12. .antigravity/rules/localization-standard.md — kural
13. .antigravity/rules/page-help-and-keyboard.md — kural
14. .antigravity/rules/frontend-datatable-template.md — kural
15. .antigravity/rules/frontend-details-template.md — kural
16. .antigravity/rules/frontend-form-template.md — kural
17. .antigravity/rules/frontend-js-standard.md — kural
18. .antigravity/rules/views-organization.md — kural
19. .antigravity/rules/audit-trail-standard.md — kural
20. .antigravity/rules/handler-design.md — kural
21. .antigravity/rules/response-envelope.md — kural
22. .antigravity/rules/api-conventions.md — kural
23. .antigravity/rules/mongo-indexing.md — kural
24. .antigravity/rules/logging-observability.md — kural
25. .antigravity/rules/code-style.md — kural
26. .antigravity/rules/cross-module-change-consent.md — kural
27. .antigravity/rules/git-safety.md — kural
28. docs/roadmap/plans/employee-prototype-v7/calisan.govde.html — son ekran örneği; içerik ve davranış, ürün kodu değil
29. .antigravity/agents/frontend-ui-ux.md — ekran adımlarının rolü
30. .antigravity/agents/l10n-agent.md — dil adımının rolü
31. frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js — createList sözleşmesi; değiştirilmez
32. frontend/Diten.Web/Views/Shared/Components/DataTable/_ListShell.cshtml — tablo kabuğu; değiştirilmez
33. frontend/Diten.Web/Models/DataTable/DataTableListShellViewModel.cs — kabuğun modeli
34. frontend/Diten.Web/wwwroot/assets/js/DevEnablement/GoldenReferenceCompact/index.js — sunucu kipli liste örneği
35. frontend/Diten.Web/wwwroot/assets/js/Commercial/PricingHistory/index.js — dışa aktarması izinli olmayan liste örneği
36. frontend/Diten.Web/Views/DevEnablement/GoldenReferenceCompact/Details.cshtml — sayfa detay örneği
37. frontend/Diten.Web/Views/MasterData/Brands/Index.cshtml — 403 kapısı örneği
38. frontend/Diten.Web/Controllers/MasterData/BrandsController.cs — 403'ü denetleyicinin yazması
39. frontend/Diten.Web/Views/HCM/Employees/Index.cshtml — bugünkü durum
40. frontend/Diten.Web/Views/HCM/Employees/Details.cshtml — bugünkü durum
41. frontend/Diten.Web/Views/HCM/Employees/_DetailHeader.cshtml — teknik değerler kalkar
42. frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/index.js — bugünkü durum
43. frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/details.js — tarih kayması
44. frontend/Diten.Web/tests/hcm-employee-registry.test.js — yeni sözleşmeye göre yeniden yazılır
45. frontend/Diten.Web/tests/hcm-employee-detail.test.js — yeni sözleşmeye göre yeniden yazılır
46. frontend/Diten.Web/Controllers/HCM/EmployeesController.cs — bugünkü durum
47. frontend/Diten.Web/Views/Shared/_AccessDenied.cshtml — tek yetkisiz yüz ve nasıl kullanıldığı
48. frontend/Diten.Web/tests/unauthorized-surface.test.js — kapı haritası; değiştirmek kapsam izni ister
49. frontend/Diten.Web/tests/page-help-ledger.test.js — yardım metni ve defter eşitliği
50. frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js — menü bağlantısı; değiştirilmez
51. frontend/Diten.Web/Services/Help/PageHelpCatalog.cs — adım ikonları
52. tests/ui-compliance-baseline.tsv — yalnız HCM/Employees satırları
53. .antigravity/scripts/verify_datatable_page.py — doğrulayıcı; değiştirilmez
54. .antigravity/workflows/quality-gate-datatable.md — kapı listesi
55. services/Diten.Platform/src/Diten.Platform.Application/Features/TenantOrganization/TenantOrganizationContracts.cs — birim, pozisyon ve atama yanıtları
56. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs — izin okuması
57. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs — başlık iletme kalıbı; DL-1 değiştirir
58. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/TestInfrastructure/DisposableHcmMongo.cs — testin kendi mongod'u; DL-1 değiştirir
59. docs/roadmap/backlog/page-help-ledger.md — EMPLOYEEMASTER satırı ve başlık sayısı; değiştirmek kapsam izni ister
60. services/Diten.HcmService/src/Diten.HcmService.Persistence/Repositories/EmployeeRepository.cs — bugünkü arama; kimlikler belleğe alınıyor
61. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/EmployeeMasterContracts.cs — bugünkü yanıtlar
62. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Validators/SearchEmployeesValidator.cs — bugünkü kural
63. services/Diten.HcmService/src/Diten.HcmService.Api/Controllers/Hcm/EmployeesController.cs — bugünkü uçlar
64. services/Diten.CrmService/src/Diten.CrmService.Infrastructure/Auth/AuthUserDisplayNameClient.cs — kullanıcı adı istemcisi örneği
65. services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalUsersController.cs — display-names ve contacts farkı
66. services/Diten.Platform/src/Diten.Platform.Application/Features/HumanCapital/SelfRegistration/HcmEmployeeMasterManifestProvider.cs — bugünkü sayfa kaydı; değiştirilmez

Sözleşme yüzeyleri:
- API: «| `GET` (kök), `GET /{id}` | Liste, profil | Değişecek |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:533), «| `GET /{id}/history` | Geçmiş | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:534), «| `GET /drafts/{id}/summary`, `GET /drafts/{id}/history` | İstek özeti (`view`); istek geçmişi (`view_status_history`) | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:536)
- İzin: «| `mod0251.employee.search` | Liste |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:489), «| `mod0251.employee.view` | Profil (Genel, İş ve sözleşme) ve istek özeti |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:490), «| `mod0251.employee.view_sensitive` | Profilde doğum tarihi ve İletişim sekmesi (MOD-0314 gelene dek geçici kural, A-13) |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:491), «| `mod0251.employee.view_status_history` | Çalışan ve istek geçmişi (gerekçeler dahil); `view_sensitive` yoksa doğum tarihi ve iletişim değerleri gizlenir |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:492), «| `mod0251.employee.read-tenant-wide` **[yeni]** | Bütün şirketlerde çalışma; `/me` dışındaki **her** kullanıcı ucunda (okuma, taslak, gönderme, geri çekme, onay, iptal, hesap bağı) ve adaylıkta öteki iznin yanında gerekir |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:497)
- Test: «- [ ] AC-11 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:560), «- [ ] AC-12 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:561), «- [ ] AC-13 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:562), «- [ ] AC-14 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:563), «- [ ] AC-15 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:564), «- [ ] AC-16 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:565), «- [ ] AC-17 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:566), «- [ ] AC-62 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:611), «- [ ] AC-63 (zorunlu) — [DL-2]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:612)
- Sabotaj: «| Veri kapsamı | Kiracı geneli denetimini atla (iki kişi, iki birim; ayrıca bir yazma ucunda) | AC-11, AC-44, AC-69 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:661), «| İstek özeti | `view_sensitive` denetimini atla | AC-62 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:666)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-10/hcm-employee-discovery-01/MOD-0251-core-hr-employee-master.txt@5e910d52441cfc21cdf65722e8ce8b48571548d8 · sha256 0ec5853fae5aec3a5fc60818d1e35e179d3a3ed700d5a08d326f9f2fba6f8fd4
Keşif kararı 1: parent — MOD-0251 bu işin kendi modülüdür; yeni kimlik açılmaz
Keşif kararı 2: yeni — MOD-0298 Employee Profile Workspace ayrı modüldür, MOD-0251 kaydının üstünde çalışır; bu işte dokunulmaz
Keşif kararı 3: yeni — MOD-0317 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 4: yeni — MOD-0319 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 5: parent — MOD-0251 paketi bu işin yetki belgesidir; DL-2 onun dilimidir
Keşif kararı 6: yeni — hris-external-sor paketi yalnız başka bir dalda durur ve dış kayıt sistemini anlatır; o dala dokunulmaz
Keşif kararı 7: parent — HCM-EMP-01 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 8: parent — HCM-EMP-02 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 9: parent — HCM-EMP-03 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 10: parent — HCM-EMP-04 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 11: parent — HCM-EMP-05 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır

Hedef ajan giriş alanları (§17.4):
- Hedef servis ve proje yolları: Diten.HcmService (Application, Infrastructure, Persistence, Api, Application.Tests, LocalSeed **[DL-1]**) ve frontend/Diten.Web
- Aggregate ve alanlar: yeni varlık ve alan yok; okunan alanlar paketin "Entity Fields" bölümünden
- Komut ve sorgular: yazma komutu yok. Değişen: SearchEmployeesQuery, GetEmployeeQuery. Yeni: GetEmployeeHistoryQuery, GetEmployeeDraftSummaryQuery, GetEmployeeDraftHistoryQuery
- Validator kuralları: arama en çok 100 karakter; `length` 1–100; sıralama anahtarı ve durum kodu kapalı listeden, başkası 400
- İzin anahtarları: search, view, view_sensitive, view_status_history, read-tenant-wide (Ö-6)
- Response<T> ve CustomBaseController: uygulanır
- Area ve modül: `HCM` / `Employees`; golden_reference compact; form_field_count 18; Layout `_LayoutTenantShell`
- Kolonlar: çalışan no, ad soyad, birim, pozisyon, yöneticisi, başlangıç, durum. Süzgeçler: birim, durum (Select2 çip); ad ya da no arama kutusunda. Hazır görünümler: Hepsi, Taslaklarım, Onayımı bekleyen, Yakında başlayan
- Teslim öncesi: `verify_datatable_page.py` DL-2 komutu; `--reference` bu dilimde verilmez (paket, "Beklenen sapmalar")
- Dil: kiracı modülü, 7 dil (en, tr, fr, es, zh, ar, ru). Sayfa metni `EmployeeMasterIndex` ve `EmployeeMasterDetail`; ortak metin `SharedResource`; yardım `PageHelpResource`. Her dilde gerçek çeviri, İngilizce kopya yok
- "CT okuması" paketin açık yazmadığı yerde Control Tower'ın kararıdır; işçi sormaz, uygular, raporda anar

**Ön koşullar**

| Ön koşul | Gelmeden ne bitmez | Onsuz ne ilerler |
|---|---|---|
| DL-1 teslimi | Hiçbir madde başlamaz: tipli model, geçmiş, kiracı bağlamı, ara katman, test fabrikası ve LocalSeed ondan gelir | Yok |
| Ö-6 (`read-tenant-wide`, kimlik servisi) | Çalışan serviste son tur (E4): AC-11…AC-17 ve AC-62. Anahtar kimseye verilemediği için liste herkese boş, profil 404 olur | Süreç içi bütün testler: anahtar test JWT'sine yazılır, seed'e dokunulmaz |
| Ö-9 (sayfa ve eylem listesi) | Menünün ve Ctrl+K'nin güncel hâli; doğrudan bir AC'yi bekletmez | Hepsi: `EMPLOYEE_MASTER` sayfası bugün kayıtlı, liste adresi menüden açılır |
| Sahibin taban satırı izni | AC-63'ün taban kısmı ve birleştirme isteği | Komut koşulur, iki satır görülür; satır eklenmez, "izin bekliyor" yazılır |
| Kapsam izni: `docs/roadmap/backlog/page-help-ledger.md` ve `frontend/Diten.Web/tests/unauthorized-surface.test.js` | AC-13'ün ve AC-63'ün web testleri. Yardım metni yazılınca defterdeki `EMPLOYEEMASTER` satırı ve başlıktaki sayı aynı commit'te değişmek zorundadır; 403'ü denetleyici verince görünümler ikinci dosyanın haritasına girmek zorundadır. Paketin Repo Scope'u ikisini de saymaz. Sahibin yalnız bu iki dosyadaki HCM satırları için dar yazılı izni yeter | Öteki her şey. İzin yoksa g ve i adımının bu parçası yazılmaz, engel diye raporlanır |
| AuthService iç adresi ve iç anahtarı (HCM ayarı) | Canlı turda "taslağın sahibi" ve geçmişte "kim" adı | Gerçek istemci sahte sunucuyla; ayar yoksa ad yerine "ad okunamadı" |

NE: MOD-0251 DL-2, çalışan listesi, profil ve istek özeti. Kiracı geneli denetimi (okuma uçları); iki kaynaktan tek sayfalı liste; profilin istihdama geçmesi; çalışan ve istek geçmişi; istek özeti sayfası; yetkisiz ekran; sayfa yardımı; yedi dil. Kabul ölçütleri AC-11…AC-17, AC-62, AC-63.

NEDEN: Bugün liste yalnız çalışanı ve onun eski alanlarını okur, taslağı göstermez; şirket süzgeci kullanıcıdan GUID ister; profil kişi kimliği, sürüm ve etiket gösterir; yetkisiz kullanıcıya iskelet çizilir (F-15). Hassas alan profil yanıtına izin bakılmadan girer. DL-1'den sonra yeni çalışanın durumu listede boştur; bu dilim onu istihdamdan doldurur. Risk HIGH: kiracı, yetki ve kişisel veri aynı anda değişir.

NASIL:
0. DL-1 metninin 0, 1 ve 2. adımlarını uygula; ek olarak web projesinin temiz derlemesini ve `hcm-employee-*.test.js` süresini ölç. Paketin tahmini 5–7 saat, yaklaşık 46 dosya.
1. Test planı: AC-11…AC-17, AC-62, AC-63 ve Ek-1…Ek-5 için test adı, sabotaj ve beklenen kırmızı; sonradan daraltma.
2. Commit sırası. Her adım derlenir, testleri yeşildir, ayrı commit olur; yalnız açık dosya yoluyla stage et.
   a) **İlk iş (paketin sırası):** liste yanıtı `items`, `total`, `filteredTotal`, isteği `start`, `length`, `search`, `orderBy`, `orderDir` olur; tablo `_ListShell`, davranış `DitenDataTable.createList` ile kurulur; doğrulayıcı koşulur. Çıktı tam olarak paketin DL-2 satırındaki iki satır değilse dur. Bugünkü ölçüm (2026-12-25, eski liste): 13 satır, `offcanvasDetailsPreview` aralarında, BL-452 yok. Aynı kalıptaki `Commercial/PricingHistory` BL-452 satırını verir; ayrıca `getAuthHeaders` ve `const endpoint` satırları çıkar, çünkü o sayfa bunları yazmaz: ikisini de `index.js`'e yaz.
   b) Kiracı geneli denetimi.
   c) Dizin ve kullanıcı adı istemcileri, yönetici hesabı.
   d) Liste sorgusu: iki kaynak, görünümler, süzgeç, arama, sıralama.
   e) Profil ve çalışan geçmişi.
   f) İstek özeti ve istek geçmişi uçları.
   g) Web denetleyicisi: 403 yolu, `Details/{id}` ve `Requests/{draftId}` adresleri, yeni vekiller, günlük satırı.
   h) Ekranlar: liste süzgeci ve hazır görünümler, `Details` ve parçaları, `Request.cshtml`, `request.js`.
   i) Yedi dil, sayfa yardımı, yardım defteri satırı.
   j) LocalSeed genişletmesi; taban dosyası (izin varsa).
3. Davranış: arka uç.
   - **Kiracı geneli denetimi.** Tek yerde, uç hattında. Sıra: işlev izni (yoksa 403), sonra kiracı geneli, sonra model bağlama; böylece izinsiz kullanıcı bozuk istekle 400 ile 404 farkından kayıt varlığını öğrenemez. Varsayılan sonuç 404'tür, gövdesi "bulunamadı" ile **aynıdır**. Liste kendini açıkça "boş sonuç" diye bildirir. `[HasPermission]` ile yazılmaz: iki öznitelik "ve" demektir ve 403 verir. İzin okuması `PermissionAuthorizationHandler` ile aynı kodu kullanır, kopyası yazılmaz. Yeni uç hiçbir şey yazmadan 404 kuralıyla doğar. Taslağın dört ucu (`POST /drafts`, `GET`, `PATCH`, `submit`) bu dilimde adlarıyla muaf listededir ve bir test listenin tam bu dört olduğunu ölçer; DL-3 boşaltır.
   - **Açık istihdam: tek ortak yardımcı.** `IsOpen` DL-1 ile gelir; eski istihdamda alan yoktur, sürücü onu `false` okur ve `IsOpen = true` süzgeci kaydı atlar. Eski `active` istihdam, `IsOpen` alanı olmasa da açık sayılır; tek ortak yardımcı kullanılır. Kural: `IsOpen = true` **ya da** `EmploymentStatus` eski küçük harfli `active`, `leave`, `suspended` değerlerinden biri. Son ikisi CT okumasıdır: bugünkü değer listesinde vardır (`EmployeeReferenceDataContracts.cs`) ve çalışan pozisyonunu tutar; ekranda durumları yine boş görünür. `draft`, `terminated` ve tanınmayan değer açık değildir. Yardımcının iki biçimi vardır, Mongo süzgeci ve bellekteki karar; bir test ikisinin aynı kayıtlarda aynı sonucu verdiğini ölçer. Bu dilimde liste birleşmesi ve yönetici hesabı, DL-3'te boş pozisyon ve benzer kişi onu çağırır; başka yerde `IsOpen` süzgeci yazılmaz. Kayıt dönüştürülmez, alan sonradan doldurulmaz, dizin değişmez.
   - **Liste, iki kol.** Çalışan kolu: çalışan ve tek istihdamı (ortak yardımcıya göre açık olan, yoksa başlangıcı en yeni olan). İstek kolu: sahibi olan ve `Approved` olmayan istekler. İkisi Mongo'da birleşir; sıralama, sayım ve sayfalama birleşik küme üstünde veritabanında yapılır, bütün kimlikler belleğe alınmaz. `TenantId` ve `IsDeleted` süzgeci iki kolda **ve** istihdam birleştirmesinin içinde ayrı ayrı yazılır. Sayfa sınırında satır kaymaması için sıralamanın sonuna kimlik eklenir. Yeniden işe girişte aynı kişi iki satırdır: çalışan ve açık istek.
   - **Durum eşlemesi.** İstek: `Draft` Taslak; `Submitting`, `PendingApproval`, `Withdrawing` Onay bekliyor; `Cancelled` İptal edildi. İstihdam: `Pending` Başlangıcı bekliyor, `Active` Aktif, `Cancelled` İptal edildi. İptal edilmiş **istek** yalnız "İptal edildi" süzgecinde çıkar; istihdamı iptal edilmiş **çalışan** "Hepsi"nde de görünür (CT okuması). Eski kayıt (CT okuması): istihdamın küçük harfli `active` değeri Aktif sayılır; tanınmayan ya da hiç olmayan değer boş görünür, ham kod ekrana çıkmaz.
   - **Sayılar (CT okuması):** `total` görünüm uygulanmış, süzgeç ve arama uygulanmamış kümedir; iptal edilmiş istek yalnız durum süzgeci onu isteyince katılır. `filteredTotal` hiçbir zaman `total`'dan büyük olmaz.
   - **Hazır görünümler (CT okuması):** *Taslaklarım*: sahibi benim, `Draft`. *Onayımı bekleyen*: `PendingApproval`, `CandidateUserIds` içindeyim ve sahibi değilim. *Yakında başlayan*: durumu "Başlangıcı bekliyor"; gün hesabı yapılmaz, çünkü kiracı saat dilimi (Ö-5) DL-3'te gelir. Gerçek veri DL-4 ve DL-5'ten önce yoktur; LocalSeed yazar.
   - **Arama:** ad soyad (ikinci ad dahil, birleşik) ve çalışan numarası. Bugünkü `Regex.Escape` + `i` Türkçe `I/ı/İ/i` farkını bilmez: kaçırılmış metinde bu dört harf ortak sınıfa çevrilir. Yeni saklanan alan açılmaz.
   - **Sıralama:** numara, ad soyad (Türkçe harf düzeni), başlangıç, durum. Birim, pozisyon ve yönetici adı HCM'de durmaz; bu üç sütun sıralanmaz ve aranmaz (CT okuması, raporda "paketle fark" olarak da yaz). Birim süzgeci kimlikle çalışır.
   - **Dizin adları:** birim ve pozisyon, kullanıcının JWT'siyle Gateway üzerinden (`/api/platform/organization-units`, `/api/platform/positions`), istek başına en çok birer çağrıyla okunur; satır satır çağrı yok. İzin yok (403) ile servis yok ayrı döner; satırlar yine gelir, ad yerine "şu izin gerekli" ya da "okunamadı" bilgisi taşınır. Boş ad "yok" gibi gösterilmez. Pozisyonun kayıtlı ama silinmiş olması da ayrı durumdur.
   - **Yönetici (K13):** `ReportsToPositionId` zincirinde yukarı doğru, istihdamı ortak yardımcıya göre açık ve durumu `Active` ya da eski `active` olan ilk çalışan; saklanmaz. Döngü ve kopuk zincir sonlanır, "yöneticisi yok" döner. Sayfadaki bütün satırların zinciri tek sorguyla çözülür. Dizin okunamadıysa "yöneticisi yok" **denmez**, "okunamadı" denir. Platform'un `manager-chain` ucu kullanılmaz: ayrı izin ister (`platform.organization.read-manager-chain`) ve bu izin paketin rol tablosunda yoktur.
   - **Kullanıcı adı:** taslağın sahibi ve geçmişteki aktör için AuthService'in `internal/users/display-names` ucu; örnek `AuthUserDisplayNameClient.cs`. `contacts` kullanılmaz: pasif kullanıcıyı atar ve e-posta taşır. Paketin dış çağrı tablosunda bu çağrı yoktur (CT okuması; raporda an).
   - **Profil:** durum ve başlangıç istihdamdan. Yanıttan `PersonId`, sürüm, `ETag`, duyarlılık düzeyi, uyruk, tercih edilen ad ve kimlik göstergeleri kalkar. `view_sensitive` yoksa doğum tarihi, kişisel e-posta ve telefon **özellik adıyla da** gövdede yoktur; `null` yazmak yetmez. Var olup boş olan ile izin gereği gizlenen ayrı bir işaretle ayrılır. Karar işleyicide verilir, ekranda değil.
   - **Geçmiş uçları:** ikisi de `view_status_history` ister (yoksa 403), sonra kiracı geneli (yoksa 404). `view_sensitive` yoksa hassas alanın değişiklik satırı kalır, eski ve yeni değer gövdede bulunmaz, "gizli" işareti gelir (CT okuması). Çalışan geçmişi, onu doğuran isteğin satırlarını da içerir. Sayfalıdır; en yeni üstte. Teknik olay adı ekrana çıkmaz, yerelleştirilir; tanınmayan olay "Değişiklik" yazar.
   - **İstek özeti:** paketin "İstek özeti" alanları ve başka alan yok. Taslak, bekleyen ve iptal edilmiş istekte aynı yanıt. Kendi taslağına bakan sahip için de `view_sensitive` kuralı uygulanır; tam okuma ayrı uçtadır. Sahipsiz eski taslak 404.
   - **Yazma yok:** okuma uçları denetim satırı üretmez (A-13); `PinnedCounts` 0 kalır. Okuma izi eklenmez.
4. Davranış: ekran.
   - **UAS-001.** Denetleyici `PermissionClaims` ile karar verir ve 403 durum kodu yazar; görünüm aynı okuyucuyla `_AccessDenied` çizip durur. Liste `search`, profil ve özet `view` ister, üçü de ayrıca `read-tenant-wide` (paketin adres tablosu). Kapıdan önce hiçbir işaretleme satırı yoktur. Uçtaki "boş liste" ve 404 davranışı ayrıca kalır, sayfa ona güvenmez. "Permission denied", "403" gibi metin kullanıcıya gösterilmez; bugün vekillerdeki `Permission denied.` iletisi ekrana taşınmaz.
   - **Liste.** Onay kutusu sütunu, toplu çubuk, şirket GUID girişi, çalışan türü ve istihdam türü süzgeci kalkar. Hazır görünüm fabrikanın süzgeç alanı olarak (`view` anahtarı) taşınır; ikinci istek yolu ya da ikinci kayıt mekanizması yazılmaz. Yeni kayıt düğmesi DL-3'te gelir: `addNewText` boş verilir. Dışa ve içe aktarma girdisi yok.
   - **Satır.** Numara yoksa "onayla verilir"; adı boş taslak "Adsız taslak". Çalışan satırı profile, her istek satırı istek özetine gider; formun ve onay sayfasının adresleri DL-3 ve DL-5'te bağlanır (CT okuması; ölü bağlantı çizilmez).
   - **HTML güvenliği.** DataTables dönen metni HTML sayar. Ad, birim, pozisyon ve yönetici `escapeHtml` ile yazılır; altın örnekteki `${data ?? ''}` kalıbı bunu yapmaz, kopyalama. Bugünkü durum rozeti bilinmeyen değeri kaçırmadan basar. Fabrikanın `renderStatusBadge` işlevi yalnız doğru/yanlış ayırır, beş durum için kullanılmaz.
   - **Tarih.** Gün değeri `new Date("2027-02-01")` ile çevrilmez; UTC'den batıda bir gün kayar. Parçalarına ayrılıp dile göre yazılır.
   - **Profil.** Dört sekme: Genel, İş ve sözleşme, İletişim, Geçmiş. İletişim `view_sensitive`, Geçmiş `view_status_history` yoksa çizilmez. Kapsam dışı sekmeler "yakında" diye de çizilmez. İletişim salt okunur. `Details.cshtml` bölümleri kendi metninde `<section>` ve yerelleştirilmiş başlıkla taşır (DL-3'ün beklenen sapması buna dayanır).
   - **Durumlar.** Yükleniyor, boş, bulunamadı, servis yok ve "ad okunamadı" ayrı ayrı yazılır; servis hatası boş liste gibi görünmez.
   - **Telefon (375×812).** Sayfa yana kaymaz. Listede ad soyad ve durum her zaman görünür, ötekiler satır ayrıntısına iner. Sekmeler ikonla kalır ve `aria-label` taşır, taşarsa alt satıra geçer. Arapçada yön ters çalışır.
   - **Adres.** `Details/{id}`; eski `/HCM/Employees/{id}` kalkar ve 404 olur. Kaynak taraması eski adrese giden bağlantı bulmamalı.
   - **Yardım.** Kod `EMPLOYEEMASTER`; `Purpose`, `Audience`, en az bir `Step{n}` ve `Step{n}Title`, yedi dilde. Profil ve özet adresleri aynı koda en uzun eşleme ile düşer. Tur yok.
   - **Günlük, web.** Aranan ad bugün Web günlüğüne adresle düşmez: `Program.cs` bütün günlüğü `QueryStringRedactingLoggerFactory` ile sarar (BL-517), `?` sonrası atılır. Karartma özel durumun metnine ulaşmaz. Bu yüzden `ProxyJsonGatewayAsync` hata satırı, özel durum metni için ek koruma olarak yalnız yöntem, sorgusuz yol ve özel durumun tür adını yazar.
   - **Günlük, Gateway.** Gateway'de kalan risk **kapsam dışıdır, ayrı izin ister** (`gateway/**` korunur): Ocelot 24.1.0 hatalı (4xx, 5xx) yanıtta hedef adresi sorgusuyla `Warning` düzeyinde yazabilir ve liste araması adı sorguda taşır; ortak karartıcı adı silmez. Canlıda ölçülmedi, bütün liste aramalarını etkiler, gerçek veriden önce karara bağlanmalıdır. Raporda böyle yaz, dosyaya dokunma.
5. Alan tablosu: nerede giriliyor, nerede görünüyor. "Giriş" DL-3 formudur; bu dilimde değeri LocalSeed yazar. Ekranı göstermeden önce her satırı tek tek denetle; boş hücre bilinçlidir.
   | Alan | Girildiği yer | Liste | İstek özeti | Profil |
   |---|---|---|---|---|
   | Şirket | Adım 1 | — | Evet | Genel |
   | Başlangıç tarihi | Adım 1 | Evet | Evet | Genel |
   | Çalışan türü | Adım 1 | — | Evet | Genel |
   | Sistem kullanıcısı | DL-8 | DL-8 | — | DL-8 |
   | Ad, ikinci ad, soyad | Adım 1 | Evet | Evet | Genel |
   | Doğum tarihi | Adım 1 | — | `view_sensitive` | Genel, `view_sensitive` |
   | İş e-postası | Adım 1 | — | Evet | Genel |
   | Birim | Adım 2 | Evet | Evet | Genel |
   | Pozisyon | Adım 2 | Evet | Evet | Genel |
   | Yöneticisi | Hesaplanır | Evet | Evet | Genel |
   | Sözleşme türü, bitişi | Adım 2 | — | Evet | İş ve sözleşme |
   | Çalışma biçimi | Adım 2 | — | Evet | İş ve sözleşme |
   | Deneme süresi bitişi | Adım 2 | — | **Yok** (paket saymaz) | İş ve sözleşme |
   | İlk işe giriş tarihi | Adım 2 | — | **Yok** (paket saymaz) | İş ve sözleşme |
   | Kişisel e-posta, cep telefonu | Adım 3 | — | `view_sensitive` | İletişim |
   | Çalışan no, durum | Sistem | Evet | Durum | Genel |
   | Taslağın sahibi, gönderim tarihi | Sistem | — | Evet | — |
   | Geçmiş | Sistem | — | `view_status_history` | Geçmiş, `view_status_history` |

   İki "Yok" bilinçli bırakılır, alan eklenmez; raporda sahibe açıkça yazılır. "Genel" ile "İş ve sözleşme" bölüşümü prototipten alınır (CT okuması).
6. Prototip 7 ile fark (`docs/roadmap/plans/employee-prototype-v7/`). Paketin yazdığı farklar: iletişim salt okunur, Hesap sütunu yok. Paketin tablosunda olmayan, bu ekranda görünecek farklar: profilde on yerine dört sekme; doğum tarihi izinsiz kullanıcıya görünmez; başkasının taslağı profil değil istek özeti açar; "Hepsi" iptal edilmiş isteği göstermez; "İşe girişi iptal et" düğmesi yok (DL-6). Parça etiketleri ve "Denerken kimsiniz?" kutusu ürüne girmez.
7. AC başına test ve sabotaj. "Paket" yazan satırların sabotajı pakettendir; ötekileri bu metin ekler. Süreç içi testler imzalı gerçek JWT ile koşar; dizin ve AuthService sahte sunucudur, istemciler gerçek sınıftır.
   | AC | Test | Sabotaj |
   |---|---|---|
   | AC-11 | İki birimde iki çalışan: anahtarsız liste boş (`total` 0), profil 404 ve gövdesi olmayan kaydınkiyle aynı; anahtarla ikisi görünür. İşlev izni de yoksa 403 | Paket: kiracı geneli denetimini atla; ayrıca varsayılanı "geçer" yap |
   | AC-12 | 25+ karışık kayıt: dört görünüm, birim ve durum süzgeci, arama, her sıralama, ikinci sayfa; sayfalar birleşince yineleme ve eksik yok. Ayrı test, her sıralama anahtarı ve iki yön için üretilen sıralamanın **son anahtarının kimlik** olduğunu ölçer; eşit değerde Mongo çoğu kez aynı sırayı verdiği için sayfa karşılaştırması tek başına yetmez. Birim süzgeci yalnız o birimi getirir. Aynı kişi iki satır koşusu | İstek kolunu çıkar; ayrıca kimlik eşitlik bozucusunu kaldır (kırmızıyı son anahtar ölçümü verir); ayrıca `total`'ı sayfadaki satır sayısı yap |
   | AC-13 | Üç sayfa için izinsiz ve kiracı geneli olmayan kullanıcı: 403, kabuk içinde açıklama, başlık, tablo ve düğme yok, yönlendirme yok. `unauthorized-surface.test.js` haritası sayfa başına tek anahtar ölçer; ikinci anahtarı (`read-tenant-wide`) her sayfa için `hcm-employee-*.test.js` ölçer | Görünümdeki kapıyı kaldır; ayrıca kapıdan yalnız `read-tenant-wide` koşulunu kaldır |
   | AC-14 | Ham yanıt metninde doğum tarihi, kişisel e-posta, telefon değeri ve özellik adı aranır: profil ve geçmişte yok; izinle var | Alanı `null` yerine değeriyle dön; ayrıca geçmiş süzgecini kaldır |
   | AC-15 | Araç çubuğunda dışa ve içe aktarma girdisi yok; yayımlanan uç listesinde dışa aktarma yok | `exportPermitted: false` satırını kaldır |
   | AC-16 | Ekranda ve yanıtta kimlik, sürüm, etiket yok; zincirin ikinci halkasındaki aktif çalışan bulunur; kimse yoksa "yöneticisi yok"; dizin kapalıysa "okunamadı" | İlk halkada dur; ayrıca dizin hatasını "yok" say |
   | AC-17 | Ham belge olarak yazılmış eski çalışan, istihdamlı ve istihdamsız: listelenir, açılır, eksik alan boş. Yönetici koşusu: zincirin ilk dolu pozisyonunda `IsOpen` alanı olmayan `active` istihdam vardır, yönetici olarak o çalışan görünür, "yöneticisi yok" yazmaz. Yardımcının iki biçimi: `active`, `leave`, `suspended`, `draft`, `terminated` ve yeni üç durum | Eski değer eşlemesini kaldır; ayrıca yardımcıyı yalnız `IsOpen = true` yap |
   | AC-62 | A'nın taslağı ve iptal edilmiş istek: izinsiz iki yanıtta da üç alan yok, izinle var; geçmiş 403; kiracı geneli yok 404 | Paket: `view_sensitive` denetimini atla |
   | AC-63 | Sayfa taraması `Layout` satırı; doğrulayıcı çıkış 1 ve iki satır; `quality-gate-datatable` maddeleri; yardım anahtarları yedi dilde | Bir sayfadan `Layout` satırını sil; ayrıca bir dilden yardım anahtarını sil |
   | Ek-1 Kiracı | B kiracısında **aynı** çalışan numarası, birim kimliği ve aynı `OwnerUserId` ile çalışan, istihdam ve taslak: listede, sayılarda, yönetici hesabında yok; profil, özet ve iki geçmiş 404. B kiracısının istihdamı A çalışanının `EmployeeId` değerini, B yöneticisinin istihdamı A zincirindeki `PositionId` değerini taşır. Sızıntı görünsün diye o A çalışanının A'da istihdamı yoktur, zincirdeki o pozisyon A'da boştur ve B yöneticisinin istihdamı A'da var olan bir çalışanın `EmployeeId` değerini taşır; iki B kaydı da açık ve `Active`'dir | `TenantId` süzgecini her koldan, istihdam birleştirmesinden ve yönetici sorgusundan ayrı ayrı çıkar |
   | Ek-2 Günlük | Yapay adla arama; dizin ve AuthService açık, kapalı ve hata verirken: HCM günlüğünde ad yok. Web denetleyicisinin satırında sorgu ve özel durum yok (kaynak taraması) | HCM günlük süzgecini kaldır; ayrıca eski satırı geri koy |
   | Ek-3 HTML | Adı `<img src=x onerror=…>` olan çalışan liste ve profilde metin olarak görünür | `escapeHtml`'i kaldır |
   | Ek-4 Arama | `ışık`, `IŞIK` ve `Işık` aynı kaydı bulur; `.*` düz metin sayılır | Harf sınıfını kaldır; ayrıca `Regex.Escape`'i kaldır |
   | Ek-5 Dizin | Birim izni olmayan kullanıcıda satırlar gelir, izin adıyla uyarı çıkar; sayfa başına en çok birer dizin çağrısı | 403'ü boş listeye çevir |

   Eşzamanlılık: bu dilimde yazma yoktur. Tek yarış, sayfalar arasında veri değişmesidir; anlık görüntü sözü verilmez, raporda belirt.
8. LocalSeed **[DL-1]**: iki şirket, birden çok birim, beş durum, eski biçimli kayıt (ham belge olarak `IsOpen` alanı olmayan `active` istihdam dahil), onay bekleyen ve adayı belli istek, iptal edilmiş istek, aynı kişiye ait iki satır, geçmiş satırları. DL-1'in adres ve ad kısıtları değişmez.
9. Kabul kanıtı (E4). Senin payın süreç içi uç hattı, geçici çoğaltma kümesi ve vitest. Gerçek 403 sayfası, menü, telefon genişliği, Arapça yön ve tarayıcı konsolu CT'nin canlı turundadır; sıralı çağrı ve ekran listesini yaz. "PASS" kapanış değildir.

YAPMA:
- Güvenlik: main'e dokunma, push/PR yok, `git add -A` yok, canlı/servis yok, sır okuma yok (`.env`, `appsettings.Development.local.json`, usersecrets, `~/.ssh`, `~/.config`); başka modül dosyası gerekirse DUR.
- `diten-datatable.js`, `dt-defaults.js`, `_ListShell`, doğrulayıcı betiği ve başka sayfaların dosyaları değişmez. Doğrulayıcıyı susturmak için ölü kod (yan panel, sahte dışa aktarma) yazma.
- Taban dosyasına sahibin izni olmadan satır ekleme; kapanan `HCM/Employees` satırlarını aynı commit'te sil (origin/main'de bugün 17 satır).
- `EmployeesController.cs`, `CoreHrEmployeeMasterModels.cs`, `SharedResource` ve `PageHelp*` DL-3 ile ortaktır: yalnız ekle, sırala ya da biçimle değiştirme. `SharedResource` ve `PageHelpResource`'ta başka anahtara dokunma.
- Kapsam dışı: form, taslak iptali, yeni kayıt düğmesi (DL-3); onay sayfası; dışa ve içe aktarma; toplu işlem; yöneticinin kendi ekibi; kapsam dışı sekmeler; yazma komutu.
- Testi yeşile çevirmek için kuralı ya da beklenen değeri gevşetme. Kod yorumuna belge yolu yazma. Kod, test ve belgede gerçek kişi adı ve e-postası kullanma.

DOĞRULA:
1. `dotnet build services/Diten.HcmService/Diten.HcmService.sln -m:2` — 0 hata.
2. `dotnet test services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/Diten.HcmService.Application.Tests.csproj -m:2 --logger "trx;LogFileName=hcm.trx"` — geçen, kalan, atlanan.
3. Mimari takım ve `python3 scripts/known_failures.py check <trx> --suite TenantArchitecture.ArchitectureTests` — ortada ve sonda, çıkış 0.
4. `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --api-profile proxy --format gaps` — çıkış 1 ve tam iki satır.
5. `frontend/Diten.Web`: bir kez `dotnet build -m:2`; vitest'in **tamamı** bir kez, sonda (ortak kaynak dosyaları değişti), arada yalnız `hcm-employee-*`, `page-help-ledger`, `unauthorized-surface`, `dynamic-module-menu-never-silent`.
6. Yedi dil dosyasında anahtar kümeleri eşit, değer boş değil, İngilizceyle aynı kalan değer listelenir ve gerekçelenir.
7. `git diff --name-only` Expected HEAD'e göre: her dosya izinli yollarda. `git status --short` boş.

Durma koşulları:
- HEAD, dal, worktree ya da paket sha256'sı farklı; ağaç kirli; DL-1'in modeli, bağlamı ya da test fabrikası bu metnin varsaydığından farklı.
- a adımında doğrulayıcı iki satırdan farklı sonuç veriyor.
- İzinli yollar dışında bir dosya gerekiyor (ön koşul tablosundaki iki dosya dahil): dokunma; modül, dosya, sorun, neden şimdi, risk, seçenekler ve öneri ile yaz.
- Alan, izin anahtarı, olay ya da menü kodu uydurmak gerekiyor; iki paket cümlesi çelişiyor (CT okuması yazılanlar dışında).
- Bir sabotaj kırmızıya dönmüyor ya da aynı test iki düzeltmeden sonra kırmızı.
- Sır, canlı veri, ağ ya da çalışan servis gerekiyor.
Durunca: işi derlenir hâlde commit et, engeli ve tek önerini yaz, bekle.

Rapor formatı:
1. Sonuç: PASS, KISMEN ya da DUR; tek cümle neden. Çalışan model.
2. Dal, commit listesi (sha, konu).
3. AC tablosu (dokuz madde, beş Ek): test adı, yeşil, sabotaj, kırmızının ilk satırı, geri alınmış yeşil.
4. Doğrulayıcı çıktısı olduğu gibi; taban dosyasında silinen ve izin bekleyen satırlar; `quality-gate-datatable` maddeleri (uygulanmaz, DL-3'te, işaretli).
5. Alan tablosu: her hücre için ölçülen gerçek yer; prototiple kalan farklar.
6. Komutlar: çıkış kodu, sayılar, süre, `uptime`. Başlangıç, bitiş, adım süreleri; 5–7 saatle fark.
7. Bekleyen ön koşullar ve bekledikleri maddeler; CT'nin canlı turu için sıralı liste.
8. Uygulanan CT okumaları, paketle çelişen gerçekler, açık riskler; Gateway günlüğü "kapsam dışı, ayrı izin ister" diye. Kayıtlı görünüm için (E-5) şunu yaz: kullanıcı görünümü kaydederse aranan ad da saklanır; ortak tabloya "aramayı saklama" seçeneği gelene dek liste gerçek veriyle açılmaz; ortak dosya kapsam dışıdır, ayrı izin ister. DL-1'in `count-legacy` komutu eski istihdamı da sayar (DL-1 v0.5): canlı sayım yapılmadıysa "ölçülmedi" yaz, sayımın dağıtımdan önce sahibin izniyle yapılacağını belirt. Ölçülmeyen şey "ölçülmedi" diye yazılır.
