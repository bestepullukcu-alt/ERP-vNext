@[.antigravity/agents/backend-architect.md]
WP: HCM-EMP-DL1 · Prompt HCM-EMP-DL1-P v0.2
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/hcm/mod-0251-dl1-r1 · Expected HEAD: b321fb4b606493ae9991f861794c8a615f02c600 · Worktree: /Users/alitufanoglu/ERP-vNext/.claude/worktrees/hcm-emp-dl1-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim, silme, kaldırma
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md
İzinli yollar: services/Diten.HcmService/**, frontend/Diten.Web/Controllers/HCM/EmployeesController.cs, frontend/Diten.Web/Views/HCM/Employees/Create.cshtml, frontend/Diten.Web/Views/HCM/Employees/_Draft*.cshtml, frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/create-draft.js, frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/create-draft.l10n.js, frontend/Diten.Web/tests/hcm-employee-*.test.js, tests/architecture/audit-ledger/Diten.HcmService.md, tests/architecture/audit-ledger/CT-DECISIONS.md, tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs, .github/ci/service-suites.tsv
Korunan yollar: services/Diten.Platform/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.Building.Blocks/**, services/Diten.HumanCapitalService/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, .github/workflows/**, .github/CODEOWNERS, .github/ci/service-paths-without-suite.tsv, scripts/**, frontend/Diten.Web/Models/**, frontend/Diten.Web/Services/**, frontend/Diten.Web/Resources/**, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/MasterData/**, frontend/Diten.Web/Views/HCM/Employees/Index.cshtml, frontend/Diten.Web/wwwroot/assets/js/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**, frontend/Diten.Web/wwwroot/assets/js/custom/**, frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/index.js, tests/architecture/TenantArchitecture.ArchitectureTests/MongoTestDatabaseGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs, tests/ui-compliance-baseline.tsv
Kapsanan dilim: DL-1

Durum: TASLAK, dağıtım izni değildir. Yetki belgesinin sürümü sha256 c6cfa1f89a778a40b0c4976413a3b6b95604e83fc6f8f0770e54b3777c8bbc8d. Expected HEAD bu metin yazılırken ölçülen origin/main'dir; o sürümde paketin eski hâli durur. Dağıtımdan önce Control Tower (CT): paketin onay satırını ölçer, bu paket sürümünün main'e girdiğini doğrular, işçi dalını ve worktree'yi açar, Expected HEAD'i yeniden yazar, prompt'u inceletir ve kapıyı `--prepare` olmadan koşar. CT ayrıca yerel Mongo'nun çoğaltma kümesi olup olmadığını ölçer (paket, DL-1 "Ön koşul, ortam ölçümü"); canlı ölçüm sahibin ayrı iznini ister.

Ajan: `backend-architect` depodaki bir rol dosyasıdır; Claude Code alt ajan türü olarak yoksa `general-purpose`, model Opus ile açılır ve ilk iş olarak o rol dosyasını okur. Gerçekte çalışan model rapora yazılır.

Önce oku (sırayla):
1. execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md — yetki belgesi; en az: Entity Fields (eski kayıtlar ve kısmi dizin dahil), Repo Scope, Protected Paths, Runtime Constraints 1-8, AC-1…AC-10, AC-77…AC-79, Test Expectations, DL-1, Audited Events, Known Defects
2. AGENTS.md — §1, §4, §6, §6.1, §9
3. execution/domains/human-capital-management/domain-config.md — domain sınırı
4. docs/records/reviews/MOD-0251/2026-12-24-c6cfa1f8.md — bu sürümün inceleme kaydı; F-49 açık
5. docs/records/reviews/MOD-0251/2026-12-24-568b0947.md — önceki inceleme kaydı
6. .antigravity/rules/multi-tenancy.md — kural
7. .antigravity/rules/security-jwt.md — kural
8. .antigravity/rules/permission-key-standard.md — kural
9. .antigravity/rules/audit-trail-standard.md — kural
10. .antigravity/rules/entity-base-template.md — kural
11. .antigravity/rules/entity-versioning.md — kural
12. .antigravity/rules/mongo-indexing.md — kural
13. .antigravity/rules/repository-standard.md — kural
14. .antigravity/rules/handler-design.md — kural
15. .antigravity/rules/pipeline-behaviors.md — kural
16. .antigravity/rules/response-envelope.md — kural
17. .antigravity/rules/api-conventions.md — kural
18. .antigravity/rules/code-style.md — kural
19. .antigravity/rules/configuration-safety.md — kural
20. .antigravity/rules/logging-observability.md — kural
21. .antigravity/rules/unauthorized-surface-standard.md — kural
22. .antigravity/rules/cross-module-change-consent.md — kural
23. .antigravity/rules/git-safety.md — kural
24. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditRegulated.cs — ret kaydının tek yolu
25. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditEventName.cs — olay adı
26. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditDeclaration.cs — bildirim arayüzü
27. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/ICentralAuditEventCatalog.cs — olay ve neden kataloğu
28. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditCommandRunner.cs — bir komut, bir olay; başarı ve hata yolu
29. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditRecorder.cs — EnlistAsync ve DeclareNoChange
30. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditOutboxInitializerHostedService.cs — açılışta koleksiyon kurar; sıra önemlidir
31. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/CentralAuditServiceCollectionExtensions.cs — AddCentralAudit
32. services/Diten.Building.Blocks/tests/Diten.BuildingBlocks.CentralAudit.Tests/CentralAuditTestMongo.cs — tek üyeli çoğaltma kümesi örneği
33. services/Diten.InventoryService/src/Diten.InventoryService.Api/CentralAudit/InventoryCentralAuditScope.cs — kapsam örneği
34. services/Diten.InventoryService/src/Diten.InventoryService.Api/Program.cs — kayıt ve sağlık ucu örneği
35. services/Diten.InventoryService/tests/Diten.InventoryService.Tests/TestInfrastructure/InventoryApiFactory.cs — süreç içi servis örneği
36. services/Diten.CrmService/tests/Diten.CrmService.Application.Tests/CentralAudit/CrmCentralAuditPipelineTests.cs — CreateEmptyBuilder kullanan servise testte ayar verme
37. services/Diten.HcmService/src/Diten.HcmService.Api/Program.cs — bugünkü durum
38. services/Diten.HcmService/src/Diten.HcmService.Api/Controllers/Hcm/EmployeeDraftsController.cs — bugünkü durum
39. services/Diten.HcmService/src/Diten.HcmService.Application/Behaviors/ValidationBehavior.cs — özel durum fırlatır, yakalayan yok
40. services/Diten.HcmService/src/Diten.HcmService.Application/Behaviors/ExceptionHandlingBehavior.cs — özel durumu olduğu gibi günlüğe yazar
41. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/Middleware/TenantResolutionMiddleware.cs — bugünkü durum
42. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs — bugünkü durum
43. services/Diten.HcmService/src/Diten.HcmService.Persistence/DependencyInjection.cs — bugünkü durum
44. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Handlers/CreateEmployeeDraftHandler.cs — bugünkü durum
45. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Handlers/SubmitEmployeeDraftHandler.cs — sabit 409 kodu
46. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Validators/SubmitEmployeeDraftValidator.cs — bugün hiç çalışmıyor
47. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/TestInfrastructure/DisposableHcmMongo.cs — testin kendi mongod'u
48. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/Tenancy/TenantContradictionGuardTests.cs — AC-1 ile iki beklenti bilerek değişir
49. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/SharedMongoGuardTests.cs — testte Mongo adresi yazımı
50. tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs — PinnedCounts ve AcceptedTrails
51. tests/architecture/TenantArchitecture.ArchitectureTests/MongoTestDatabaseGuardTests.cs — test veritabanı kuralları; değiştirilmez
52. tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs — çelişki satırının yazımı; değiştirilmez
53. tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs — test projesi adı kuralı; değiştirilmez
54. tests/architecture/audit-ledger/Diten.HcmService.md — sekiz borç satırı
55. tests/architecture/audit-ledger/CT-DECISIONS.md — karar satırı biçimi
56. .github/ci/service-suites.tsv — yalnız hcm-app satırı
57. scripts/tests/test_ci_select_suites.py — var olmayan klasörü reddeder; değiştirilmez
58. frontend/Diten.Web/Controllers/HCM/EmployeesController.cs — form ucu ve vekiller

Sözleşme yüzeyleri:
- API: «`POST /drafts`, `GET /drafts/{id}`, `PATCH /drafts/{id}`» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:535), «| `POST /drafts/{id}/submit` | Gönderme | Değişecek (bugün denetleyici komutu çağırmadan 409 döner; DL-1 komutu çağırır, yanıt 409 kalır; DL-4 açar) |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:540)
- İzin: «Permission: [HasPermission("mod0251.employee.{action}")]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:480), «| `mod0251.employee.create_draft` | Taslak açma, kendi taslağını düzenleme ve iptal, benzer kişi kararı |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:493), «| `mod0251.employee.submit` | Kendi taslağını gönderme ve geri çekme |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:494)
- Test: «- [ ] AC-1 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:550), «- [ ] AC-2 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:551), «- [ ] AC-3 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:552), «- [ ] AC-4 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:553), «- [ ] AC-5 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:554), «- [ ] AC-6 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:555), «- [ ] AC-7 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:556), «- [ ] AC-8 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:557), «- [ ] AC-9 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:558), «- [ ] AC-10 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:559), «- [ ] AC-77 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:626), «- [ ] AC-78 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:627), «- [ ] AC-79 (zorunlu) — [DL-1]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:628)
- Sabotaj: «| Kiracı | Sorgudan `TenantId` süzgecini çıkar | AC-1 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:645), «| Tek işlem | Giden kutuyu işlem dışında yaz | AC-2 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:646), «| Ret kaydı | Submit komutundan `ICentralAuditRegulated`'ı kaldır | AC-77 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:647), «| Çoğaltma kümesi | Açılış denetimini kaldır | AC-78 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:648), «| Eski kayıtlar | Kısmi süzgeci dizinden kaldır | AC-79 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:649), «| Kişisel veri sızıntısı | Denetim bilgisine `WorkEmail` ekle | AC-4 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:650), «| Tekrarsızlık ve pozisyon tekilliği | Tekil dizini kaldır | AC-5, AC-38 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:651), «| Uç izinleri | Bir uçtan `[HasPermission]` kaldır | AC-9 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:659), «| Dış yanıt | Her 2xx'i geçerli say | AC-10 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:660)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-10/hcm-employee-discovery-01/MOD-0251-core-hr-employee-master.txt@5e910d52441cfc21cdf65722e8ce8b48571548d8 · sha256 0ec5853fae5aec3a5fc60818d1e35e179d3a3ed700d5a08d326f9f2fba6f8fd4
Keşif kararı 1: parent — MOD-0251 bu işin kendi modülüdür; yeni kimlik açılmaz
Keşif kararı 2: yeni — MOD-0298 Employee Profile Workspace ayrı modüldür, MOD-0251 kaydının üstünde çalışır; bu işte dokunulmaz
Keşif kararı 3: yeni — MOD-0317 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 4: yeni — MOD-0319 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 5: parent — MOD-0251 paketi bu işin yetki belgesidir; DL-1 onun ilk dilimidir
Keşif kararı 6: yeni — hris-external-sor paketi yalnız başka bir dalda durur ve dış kayıt sistemini anlatır; o dala dokunulmaz
Keşif kararı 7: parent — HCM-EMP-01 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 8: parent — HCM-EMP-02 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 9: parent — HCM-EMP-03 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 10: parent — HCM-EMP-04 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 11: parent — HCM-EMP-05 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır

Hedef ajan giriş alanları (§17.4, backend-architect):
- Hedef servis ve proje yolları: Diten.HcmService; Domain, Application, Infrastructure, Persistence, Api, Application.Tests ve yeni LocalSeed
- Aggregate ve alanlar: EmployeeDraftSession, Employee, EmploymentRecord, EmployeeChangeHistory; alanlar yalnız paketin "Entity Fields" bölümünden, alan uydurulmaz
- Komut ve sorgular: CreateEmployeeDraftCommand, PatchEmployeeDraftCommand, SubmitEmployeeDraftCommand (409 kalır), GetEmployeeDraftQuery; yeni komut yok
- Validator kuralları: taslakta yalnız biçim ve uzunluk; boş alan kabul edilir (paket "Validation Rules" ilk paragraf ve tablo). Submit'te `If-Match` ve yineleme anahtarı zorunlu
- İzin anahtarları: mod0251.employee.create_draft, mod0251.employee.submit; var olan search ve view uçları değişmez; yeni anahtar yok
- Response<T> ve CustomBaseController: uygulanır; denetleyici ince kalır, komut MediatR'a gider

NE: MOD-0251 DL-1, çalışan çekirdek kaydı (arka uç). Tipli taslak, çalışan ve istihdam modeli; `EntityBase`; eklemeli değişiklik geçmişi; açılışta çoğaltma kümesi denetimi ve dizinler; Mongo işlem birimi; kiracının JWT'den çözülmesi; taslağın yalnız sahibine açılması; merkezi denetim iletimi ve ret kaydı; tek hata eşlemesi; beş eski komutun, deneme verisi uçlarının ve eski formun kaldırılması. Kabul ölçütleri AC-1…AC-10 ve AC-77…AC-79.

NEDEN: Sonraki bütün dilimler (liste, form, onay) bu modele ve işlem birimine dayanır. Bugün dış servisin her 2xx yanıtı geçerli sayılıyor, taslak serbest sözlükte duruyor, denetim yalnız günlüğe yazılıyor, dizin kurulmuyor, gönderme ucu komutunu hiç çağırmıyor ve biçim hatası 500 oluyor (paket Known Defects). Risk HIGH: kiracı, yetki, denetim ve veri modeli birlikte değişiyor.

NASIL:
0. Zaman ve ortam. Başlangıç saatini (`date`) ve `uptime` çıktısını yaz. `git rev-parse HEAD`, `git branch --show-current` ve `git status --short` sonucunu yukarıdaki satırla karşılaştır; paketin sha256'sını "Durum" satırıyla karşılaştır. Biri farklıysa ya da ağaç kirliyse dur.
1. Makine kuralı (Mac, 8 GB, yüklü). Aynı anda tek derleme ya da tek test. Her komut `-m:2` ile. Uzun komut arka planda, çıktısı dosyaya. Her derleme ve testten önce `uptime`; yük 8'i (çekirdek sayısı) aşıyorsa çıkan kırmızıyı kalıcı sayma, yük düşünce bir kez yinele ve iki sonucu da yaz. Mimari takım üç kez koşulur: tabanda, ortada, sonda. Aradaki adımlarda yalnız ilgili mimari test sınıfı `--filter` ile koşulur.
2. Süre ölçümü ve taban çizgisi, ilk kod satırından önce. Sırayla ve her birinin süresini yazarak: (i) HCM çözümünün temiz derlemesi (`dotnet build … --no-incremental -m:2`), (ii) HCM testleri, (iii) mimari testler. Geçen, kalan, atlanan sayılarını yaz. Kırmızı varsa adını yaz, düzeltmeye girişme. Bu üç süreyle paketin 7–11 saatlik tahminini karşılaştır; üst sınırın aşılacağı görülüyorsa bunu ilk ara notta yaz ve sürdür.
3. Test planı. AC-1…AC-10 ve AC-77…AC-79 için test adı, sabotaj ve beklenen kırmızıyı yaz; sonradan daraltma.
4. Commit sırası. Her adım tek başına derlenir, testleri yeşildir ve ayrı commit olur; yalnız açık dosya yoluyla stage et. Sıra bağlayıcıdır, nedeni yanında yazar:
   a) Test altyapısı: `DisposableHcmMongo` tek üyeli çoğaltma kümesi başlatır ve birincil olmasını sınırlı süre bekler. AC-78 için kümesiz açma seçeneği kalır. Süreç içi servis fabrikası eklenir: `Microsoft.AspNetCore.Mvc.Testing` 8.0 (yerel önbellekte 8.0.8 ve 8.0.11 var; ağ gerekirse dur).
   b) Kaldırma: ValidateDraftReferences, ReviewEmployeeDraft, ConsumeWorkflowDecision, EnsureEmployeeSmokeFixture ve CleanupEmployeeSmokeFixture komutları, işleyicileri, doğrulayıcıları, uçları ve deposu. Aynı commit'te defterdeki beş borç satırı silinir ve `PinnedCounts` 8'den 3'e iner; mimari test sayıyı iki yönde de tam ister.
      Aynı commit'te derlenmeyecek testler: `EmployeeSmokeFixtureTests` ve `WorkflowApprovalLifecycleTests` bütünüyle; `EmployeeDraftBackendTests` içinde `ValidateReferences_StoresSummary…`; `EmployeeMasterContractTests` içinde kaldırılan işleyicileri adıyla anan testler. `SubmitDraft_IsBlockedByCurrentP2Scope…` silinmez, kaldırılan işleyiciler olmadan yeniden yazılır. `GatewayWorkflowStartClientTests` kalır. Başka davranışı da ölçen test taşınır. Silinen her testin adı ve gerekçesi rapora girer.
   c) Klasör ayrımı: `Handlers/CommandHandlers` ve `Handlers/QueryHandlers`; davranış değişmez.
   d) Model: `EntityBase`, tipli varlıklar ve tipli istekler, `EmployeeChangeHistory` (koleksiyon `hcm_employee_change_history`), sınıf eşlemeleri. `ExpiresAt` ve `Steps` kalkar; eşleme tanımadığı alanı yok sayar. `EmployeeDraftPayloadGuard` burada kalkar, yineleme özeti işlevi taşınır. `DateOnly` alanının MongoDB.Driver 2.27.0 ile yazılıp aynen okunduğunu önce küçük bir testle ölç.
   e) Kiracı ve kullanıcı bağlamı: kaynak doğrulanmış JWT'dir; başlık yalnız aynıysa kabul edilir, farklıysa 400. Oturum kullanıcısı (`sub`) için yeni bağlam gerekir, bugün yoktur.
   f) Açılış adımı, dizinler ve işlem birimi: çoğaltma kümesi denetimi, koleksiyon ve dizin kurulumu tek barındırılan serviste, işlem dışında, tekrarlanabilir biçimde. İş kaydı ve geçmiş satırı aynı oturumda yazılır.
   g) Hata eşlemesi ve Submit: 5. adımdaki "Hata" ve "Submit" maddeleri. Denetimden önce gelir, çünkü Submit'in borcu ancak komut gerçekten çağrılınca kapanır.
   h) Merkezi denetim: `HcmCentralAuditScope`, olay ve neden kataloğu, ortak ret sınıflandırması, `AddCentralAudit` (`RequireEnlistment = true`), `/health/central-audit`; giden kutu f adımındaki işleme girer. `DraftAuditService`, `IDraftAuditService`, `GovernedHcmAuditAppendClient` ve yalnız onların kullandığı sözleşmeler ile testleri (`EmployeeAuditAdapterContractTests`, `GovernedHcmAuditAppendClientTests`) aynı commit'te kalkar. Yine aynı commit'te: `PinnedCounts` 3'ten 0'a, defterde üç borç satırı ve aday iz `hcm-taslak-denetimi` silinir, `hcm-merkezi-iletim` gelir, `AcceptedTrails`'e `("Diten.HcmService", "hcm-merkezi-iletim", "b", "ICentralAuditDeclaration")`, CT-DECISIONS'a yalnız HCM satırı. Biri ayrı commit'e kalırsa mimari test kırmızı olur.
   i) Dış yanıt denetimi (`GatewayReferenceValidationClient`) ve Create, Patch, Get davranışının kalan maddeleri.
   j) Web: `Create` eylemi, `Create.cshtml`, `_Draft*.cshtml`, `create-draft*.js`, `hcm-employee-draft-wizard.test.js`, ValidateReferences ve ReviewDraft vekilleri kalkar. CreateDraft, PatchDraft ve GetDraft vekilleri ile `EmployeeDraftCreate` dil dosyaları DL-3 için kalır. `index.js` değişmez; listede bugün de yeni kayıt düğmesi yoktur.
   k) LocalSeed aracı: `services/Diten.HcmService/tests/Diten.HcmService.LocalSeed/`, çözüme eklenir. Proje adı `Tests` ile bitmez (bitmesi korunan iş akışı dosyasında satır ister). Üretim depolarını kullanır; yapay ad yazar; yalnız yerel adres ve geçici veritabanı adını kabul eder, başka her değerde hata verip çıkar; yayın çıktısına girmez.
   l) `.github/ci/service-suites.tsv`, k'dan sonra: yalnız `hcm-app` satırının virgüllü listesine `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit/**`, `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Abstractions/**`, `services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/**` ve `services/Diten.HcmService/tests/Diten.HcmService.LocalSeed/**` eklenir. Sütun ayırıcı sekmedir. Klasör yokken satır eklenirse seçim testi kırmızı olur.
5. Davranış ayrıntıları.
   - Sahiplik: `OwnerUserId` JWT'den gelir ve değişmez. Tam okuma ve düzenleme yalnız sahibine; başkasına ve başka kiracıya 404, yanıt gövdesi aynı. Sahibi olmayanın düzenleme isteği `Denied` satırı (`HCM_ACCESS_REFUSED`) bırakır.
   - Kapsam: `sub` ya da kiracı yoksa ya da GUID değilse yazma komutu çalıştırılmadan reddedilir. Ortak iletici, kapsam çözülemezse komutu kayıtsız çalıştırır; bu yüzden denetim komuttan önce gelir.
   - Kiracı testleri: `TenantContradictionGuardTests` içinde iki beklenti bilerek değişir: `Scope_jwt_without_a_header…` ve `Control_a_request_that_does_not_contradict_itself_passes_through` testinin yalnız başlık taşıyan koşusu (`InlineData(false, true)`). İkincisi, başlığın tek başına kiracı belirlemesini bekler ve AC-1 ile çelişir. Çelişki yanıtının `application/problem+json` biçimi değişmez; bunu ayrı bir test ölçer.
   - Açılış: `hello` yanıtında `setName` ya da `mongos` işareti yoksa servis nedenini adres yazmadan günlüğe yazar ve açılmaz. Bu denetim `AddCentralAudit`'ten **önce** kaydedilir; barındırılan servisler kayıt sırasıyla başlar, yoksa ileticinin kendi kurulumu kümesiz Mongo'da koleksiyon açar ve "hiçbir kayıt oluşmaz" bozulur. `Program.cs` `WebApplication.CreateEmptyBuilder` kullanır; günlük sağlayıcısı kayıtlı mı önce ölç, değilse konsol sağlayıcısını ekle, yoksa neden hiçbir yere yazılmaz.
   - Yineleme anahtarı: yalnız özeti saklanır. Create'te önce taslak eklenir, `EnlistAsync` ancak ekleme başarılı olunca çağrılır. Yarışı kaybeden istek tekil dizin hatasını (ya da önce yazma çakışmasını) alır, yeni işlem açar, var olan kaydı bulur ve `DeclareNoChange`'i o işlem **açıkken** çağırır. Önce `EnlistAsync`, sonra `DeclareNoChange` çağrılırsa ya da `DeclareNoChange` hiç çağrılmazsa ortak kitaplık başarıyı reddeder.
   - Eski kayıtlar: taslağın tekil dizini (`TenantId`, `OwnerUserId`, `CreateIdempotencyKeyHash`) kısmidir, koşul `OwnerUserId` için `$type: "string"`; alanın varlığına bakan süzgeç yetmez. Sahipsiz taslak herkese 404'tür, dönüştürülmez. Çalışan numarası dizini kısmi değildir.
   - Denetim: üç komut `ICentralAuditRegulated` ve `ICentralAuditEventName` taşır; olay adları paketteki tablodan, `SourceModule` `HCM-EMPLOYEE-MASTER`, kategori `MasterData`; işlem Create için `Create`, Patch için `Update`, Submit için `LifecycleTransition`. Patch olayında alan adı bulunmaz. 400 yazılmaz. `AddCentralAudit`, `AddApplication`'dan sonra gelir; doğrulama davranışı ileticiden önce koşar.
   - Submit: denetleyici bugün komutu hiç göndermeden 409 döner. DL-1'de `SubmitEmployeeDraftCommand`'ı gönderir; işleyici sabit koduyla 409 döner, taslak ve geçmiş değişmez, onay başlatılmaz; tek `Failed` satırı `hcm.employee-draft.submission-requested` adını ve `HCM_SUBMIT_NOT_ENABLED` nedenini taşır. `If-Match` ya da yineleme anahtarı yoksa 400 ve denetim satırı yok.
   - Hata: tek yerde eşlenir, ikisi de `Response<T>`: biçim 400, beklenmeyen 500; Development ortamında da aynı. Gövdede ve günlükte kişisel veri ve özel durum metni bulunmaz. Bugün `ExceptionHandlingBehavior` özel durumu olduğu gibi günlüğe yazar, `Program.cs` geliştirici hata sayfasını açar; ikisi de bu kurala göre düzeltilir.
   - Model bağlama hatası (inceleme bulgusu F-49): `EmployeeDraftsController` `[ApiController]` taşır, `Program.cs` düz `AddControllers()` çağırır. Bozuk JSON, yanlış biçimli tarih, boş gövde ve eksik yineleme anahtarı (boş geçilemez alan) komuta ve doğrulayıcıya ulaşmadan çerçevenin kendi 400 gövdesini alır. `InvalidModelStateResponseFactory` ile aynı `Response<T>` 400'üne bağla; gövdeye çerçeve ya da JSON çözümleyici metni ve girilen değer konmaz. Süzgeci kapatma (`SuppressModelStateInvalidFilter`): boş gövde işleyicide 500 olur. Bu yeni kapsam değil, paketin "her biçim hatası 400 ve `Response<T>`" sözünün uygulanmasıdır.
   - Dış yanıt: yalnız kaydın bulunduğu ve etkin olduğu açıkça okunan yanıt geçerlidir. Bu istemcinin üretimde çağıranı bu dilimde kalmaz; sınıf DL-3 ve DL-4 için durur, gerçek sınıf sahte sunucuyla ölçülür.
   - Geçmiş: depo arayüzünde yalnız ekleme ve okuma üyesi olur.
   - Ayar: `appsettings` değerlerini değiştirme. `PlatformRegistration` bölümü HCM'de yoktur; ayarlanana dek satırlar giden kutuda birikir ve sağlık ucu bunu gösterir. Ortam işidir; raporda belirt, sır yazma.
6. AC başına test ve sabotaj. Her satırda önce yeşil, sonra bozulmuş kodla kırmızı, sonra geri alınmış yeşil çıktı saklanır. Sabotaj commit edilmez; geri aldıktan sonra `git diff` boş olmalı. AC-3, AC-6, AC-7 ve AC-8 sabotajı pakette yoktur, bu metin ekler; ötekiler pakettekiyle aynıdır.
   | AC | Test (gerçek uç hattı ya da gerçek depo) | Sabotaj |
   |---|---|---|
   | AC-1 | Çelişen başlık 400; başlıksız istek JWT kiracısıyla çalışır; yalnız başlık kiracı belirlemez; başka kiracının kaydı 404 | Sorgudan `TenantId` süzgecini çıkar |
   | AC-2 | Giden kutu yazımı hata verir; taslak ve geçmiş sayısı 0, başarı satırı yok, yanıt `Response<T>`. Ret satırı işlem dışında ayrıca denenir: kalıcı hatada satır 0, tek seferlik hatada bir `Failed` / `HCM_UNEXPECTED` olabilir; "toplam 0 satır" bekleme | Giden kutuyu işlem dışında yaz |
   | AC-3 | Sahte Platform kapalıyken satır `PendingV2`; açılınca bir kez iletilir, ikinci satır yok | Komutu iletim sonucuna bağla |
   | AC-4 | Başarı ve ret yollarında giden kutu ve günlük taranır; yapay değerlerin hiçbiri yok, olay adı var | Denetim bilgisine `WorkEmail` ekle |
   | AC-5 | Aynı anahtarla iki eşzamanlı istek; tek kayıt, aynı kimlik, tek geçmiş ve tek denetim satırı | Tekil dizini kaldır |
   | AC-6 | Aynı kiracıdan izinli B okuyamaz ve düzenleyemez; A doğum tarihini geri okur | Sahip denetimini kaldır |
   | AC-7 | 31 gün önce açılmış taslak düzenlenir | Süre denetimini geri koy |
   | AC-8 | Her değişiklikte eski ve yeni değerli satır; geçmişi değiştiren ya da silen kod yolu taraması | Geçmiş yazımını atla; ayrıca depoya silme üyesi ekle |
   | AC-9 | Yayımlanan uç listesi çalışma anında taranır; kalkan uçlar 404; web'de form eylemi ve listede yeni kayıt düğmesi yok | Bir uçtan `[HasPermission]` kaldır |
   | AC-10 | 200 ile pasif, bulunamadı, boş ve bozuk gövde: hiçbiri geçerli değil | Her 2xx'i geçerli say |
   | AC-77 | Geçerli gönderme: 409, kayıt ve geçmiş aynı, tek `Failed` satırı doğru ad ve nedenle. Ayrı koşular: `If-Match` yok, yineleme anahtarı yok, **bozuk JSON** (submit), **yanlış biçimli tarih** (taslak açma ya da düzenleme); her biri 400, `Response<T>`, denetim satırı yok, gövdede çerçeve metni yok. Sahibi olmayanın düzenlemesi 404 ve `Denied` satırı | Submit komutundan `ICentralAuditRegulated`'ı kaldır; bağlama koşuları için ayrıca `InvalidModelStateResponseFactory`'yi kaldır |
   | AC-78 | Kümesiz geçici Mongo: servis açılmaz, yakalanan günlükte neden var, adres yok, hiçbir koleksiyon oluşmaz. Tek üyeli küme: açılır, koleksiyon ve dizinler kurulu, ilk yazma başarılı | Açılış denetimini kaldır |
   | AC-79 | Sahipsiz, aynı özetli iki eski taslak ve bir eski çalışan varken açılış: dizinler kurulur; eski taslak herkese 404 ve değişmez; aynı özetle iki yeni istek tek taslak açar | Kısmi süzgeci dizinden kaldır |
7. Eski biçimli kayıt sayımı, canlıya bağlanmadan. LocalSeed'e salt okunur `count-legacy` komutu yaz: kiracı başına eski biçimli taslak, eski biçimli çalışan ve yinelenen çalışan numarası **sayısı**; ad, kimlik, numara ya da başka alan yazmaz. Yalnız testin kendi geçici veritabanında, aracın yazdığı bilinen sayıda eski kayıtla ölç. Kullanılan süzgeci rapora koy. Canlı ya da ortak veritabanında sayım bu işin parçası değildir; sahibin ayrı iznini ister.
8. Kabul kanıtı (E4). Senin payın: gerçek uç hattını süreç içinde kendi geçici çoğaltma kümesiyle çalıştırmak; kalıcı veri, yetki, kiracı, denetim ve hata yolları AC başına kanıtlanır. Çalışan serviste uç çağrılarıyla son E4 turu CT'nindir; sen o tur için sıralı çağrı listesini ve beklenen yanıtları yazarsın. "PASS" kapanış değildir.
9. Süre. Başlangıç ve bitiş saati, her derlemenin ve test koşusunun süresi, adım başına geçen süre ayrı yazılır; beklemeler ayrı satırda. Paketin tahmini 7–11 saattir (yaklaşık 60 dosya), sonuç bununla karşılaştırılır.

YAPMA:
- Güvenlik: main'e dokunma, push/PR yok, `git add -A` yok, canlı/servis yok, sır okuma yok (`.env`, `appsettings.Development.local.json`, usersecrets, `~/.ssh`, `~/.config`); başka modül dosyası gerekirse DUR.
- 27017'deki ortak Mongo'ya bağlanma; test yalnız kendi mongod'unu kullanır. Testte portsuz ya da 27017 portlu yerel adres yazma. Yeni Mongo testinde veritabanı adına GUID koyma; test ve LocalSeed dosyalarında `EnsureIndexesAsync` adını ve `RunCommandAsync<object>` çağrısını kullanma (koruma testi reddeder; dizin yöntemine başka ad ver). `EmployeeDraftSessionRepositoryMongoTests.cs` dosyasını silme, taşıma ve bugünkü ad biçimini bozma.
- Çelişki koşulunun yazımını (`jwtTenant.HasValue && headerTenant.HasValue && jwtTenant.Value != headerTenant.Value`) ve middleware dosyasının yolunu değiştirme.
- HCM kaynağında adında `AuditForward` geçen tür ya da `/api/internal/audit/append` metni bırakma; mimari test iletici kopyası sayar.
- `CT-DECISIONS.md`, `AuditTrailStandardTests.cs` ve `service-suites.tsv` ortak dosyalardır; HCM dışında satıra dokunma.
- Kapsam dışı: yeni ekran; liste ve profil değişikliği; kiracı geneli izin (DL-2, DL-3); taslak iptali ve benzer kişi (DL-3); gönderme akışı (DL-4); `EmployeeExternalOperation` (DL-6); çeviri dosyaları.
- `_LayoutTenantShell.cshtml` içindeki eski form bağlantısı korunan dosyadadır ve bir web testi varlığını ölçer; bırak. Aradaki sürümde 404 vermesi paketin kabul ettiği sınırdır (DL-1, DL-2 ve DL-3 aynı yayında çıkar).
- `ICentralAuditOutsideTransaction` kullanma. Testi yeşile çevirmek için kuralı, koruma testini ya da beklenen değeri gevşetme. Kod yorumuna belge yolu yazma. Alt ajan açma.

DOĞRULA:
1. `dotnet build services/Diten.HcmService/Diten.HcmService.sln -m:2` — 0 hata; yeni uyarı varsa listele.
2. `dotnet test services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/Diten.HcmService.Application.Tests.csproj -m:2 --logger "trx;LogFileName=hcm.trx"` — geçen, kalan, atlanan sayıları; atlanan testin nedeni.
3. `dotnet test tests/architecture/TenantArchitecture.ArchitectureTests/TenantArchitecture.ArchitectureTests.csproj -m:2 --logger "trx;LogFileName=arch.trx"`, ardından TRX yolunu vererek `python3 scripts/known_failures.py check <trx> --suite TenantArchitecture.ArchitectureTests` — çıkış 0. Ortada (h'den sonra) ve sonda.
4. `python3 -m unittest scripts/tests/test_ci_select_suites.py` — l adımından sonra; sonucu yaz.
5. `frontend/Diten.Web` içinde yalnız `hcm-employee-*.test.js` ve `dynamic-module-menu-never-silent.test.js` (vitest); web projesi bir kez derlenir.
6. `git diff --name-only` Expected HEAD'e göre: her dosya izinli yollarda; korunan yolda dosya yok. `service-suites.tsv` farkı tek satır. `git status --short` boş.

Durma koşulları:
- HEAD, dal, worktree ya da paket sha256'sı beklenenden farklı; ağaç kirli; mongod ikili dosyası bulunamıyor.
- İzinli yollar dışında bir dosya gerekiyor. Dosyaya dokunma; modül, dosya, sorun, neden şimdi, risk, seçenekler ve öneri ile sor.
- Paket ile kod ya da iki paket cümlesi çelişiyor; alan, olay adı ya da izin anahtarı uydurmak gerekiyor. (5. adımda yazılı kiracı testi ve F-49 bunun dışındadır, karar oradadır.)
- Ortak denetim kitaplığında değişiklik gerekiyor ya da `PinnedCounts` HCM dışında değişmek zorunda.
- Bir sabotaj testi kırmızıya dönmüyor ya da aynı test iki düzeltme denemesinden sonra hâlâ kırmızı.
- Sır, canlı veri, ağ ya da çalışan servis gerekiyor.
Durunca: o ana kadarki işi derlenir hâlde commit et, engeli ve tek önerini yaz, bekle.

Rapor formatı:
1. Sonuç: PASS, KISMEN ya da DUR; tek cümle neden.
2. Dal, son commit ve commit listesi (sha, konu); çalışan model.
3. AC tablosu (13 satır): AC, test adı, yeşil, sabotaj, kırmızı çıktının ilk satırı, geri alınmış yeşil.
4. Komut tablosu: komut, çıkış kodu, geçen/kalan/atlanan, süre, `uptime`.
5. Süre: taban ölçümü (temiz derleme, HCM testleri, mimari testler), başlangıç, bitiş, adım başına süre, beklemeler; 7–11 saatle fark.
6. Dosyalar: eklenen, değişen, silinen sayıları; silinen testler ve gerekçeleri.
7. Eski biçimli kayıt süzgeci ve geçici veritabanındaki sayım sonucu.
8. Çalışan servis turu için sıralı çağrı listesi.
9. Paketle çelişen gerçekler, açık riskler, yapılmayanlar, ortamda gereken ayarlar. Ölçülmeyen şey "ölçülmedi" diye yazılır.
