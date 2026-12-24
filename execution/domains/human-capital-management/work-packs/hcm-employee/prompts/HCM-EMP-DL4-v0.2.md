@[.antigravity/agents/backend-architect.md]
WP: HCM-EMP-DL4 · Prompt HCM-EMP-DL4-P v0.2
Repository: /Users/alitufanoglu/ERP-vNext · Branch: feature/hcm/mod-0251-dl4-r1 · Expected HEAD: b321fb4b606493ae9991f861794c8a615f02c600 · Worktree: /Users/alitufanoglu/ERP-vNext/.claude/worktrees/hcm-emp-dl4-r1
Risk: HIGH · §9.1 sinyalleri: sözleşme, yetki, kiracı, denetim, uyum, modüller-arası-yazma
Görev sınıfı: ürün · Paket: execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md
İzinli yollar: services/Diten.HcmService/**, frontend/Diten.Web/Controllers/HCM/EmployeesController.cs, frontend/Diten.Web/Views/HCM/Employees/**, frontend/Diten.Web/Resources/Views/HCM/Employees/**, frontend/Diten.Web/wwwroot/assets/js/HCM/Employees/**, frontend/Diten.Web/tests/hcm-employee-*.test.js, frontend/Diten.Web/Resources/SharedResource.en.resx, frontend/Diten.Web/Resources/SharedResource.tr.resx, frontend/Diten.Web/Resources/SharedResource.fr.resx, frontend/Diten.Web/Resources/SharedResource.es.resx, frontend/Diten.Web/Resources/SharedResource.zh.resx, frontend/Diten.Web/Resources/SharedResource.ar.resx, frontend/Diten.Web/Resources/SharedResource.ru.resx, frontend/Diten.Web/Resources/PageHelpResource.en.resx, frontend/Diten.Web/Resources/PageHelpResource.tr.resx, frontend/Diten.Web/Resources/PageHelpResource.fr.resx, frontend/Diten.Web/Resources/PageHelpResource.es.resx, frontend/Diten.Web/Resources/PageHelpResource.zh.resx, frontend/Diten.Web/Resources/PageHelpResource.ar.resx, frontend/Diten.Web/Resources/PageHelpResource.ru.resx, frontend/Diten.Web/Services/Help/PageHelpCatalog.cs, frontend/Diten.Web/Models/HCM/Employees/**, tests/architecture/audit-ledger/Diten.HcmService.md
Korunan yollar: services/Diten.Platform/**, services/Diten.AuthService/**, services/Diten.MdmService/**, services/Diten.Building.Blocks/**, services/Diten.HumanCapitalService/**, gateway/**, .antigravity/**, archive/**, execution/**, docs/**, .github/**, scripts/**, frontend/Diten.Web/Views/Shared/**, frontend/Diten.Web/Views/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/MasterData/**, frontend/Diten.Web/wwwroot/assets/js/WorkCenterNext/**, frontend/Diten.Web/wwwroot/assets/js/diten-datatable.js, frontend/Diten.Web/wwwroot/assets/js/dt-defaults.js, frontend/Diten.Web/wwwroot/assets/js/shared/**, frontend/Diten.Web/tests/unauthorized-surface.test.js, frontend/Diten.Web/tests/page-help-ledger.test.js, frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js, tests/architecture/TenantArchitecture.ArchitectureTests/MongoTestDatabaseGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/TenantContradictionSiteGuardTests.cs, tests/architecture/TenantArchitecture.ArchitectureTests/CiServiceTestsGuardTests.cs, tests/ui-compliance-baseline.tsv, tests/architecture/audit-ledger/CT-DECISIONS.md, tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs, frontend/Diten.Web/wwwroot/assets/js/custom/**
Kapsanan dilim: DL-4

Durum: TASLAK, dağıtım izni değildir. **Paketin sürüm 7'si onaylanmadan dağıtılmaz:** numaranın yazıldığı an sürüm 6'da AC-31 ile çelişir; düzeltme `PACK-REV7-ADDENDUM-DRAFT.md` M-1 ve M-2'dedir (taslak). Bu metin M-1'e göre yazılmıştır. Sürüm 7 çıkınca paket özeti, alıntılar ve satır numaraları yeniden üretilir ve metin yeniden incelenir. Bugünkü paket (sürüm 6) sha256'sı c6cfa1f89a778a40b0c4976413a3b6b95604e83fc6f8f0770e54b3777c8bbc8d; pakette sahip onayı henüz yoktur. Expected HEAD bu metin yazılırken ölçülen origin/main'dir ve DL-1, DL-2, DL-3'ü içermez: DL-4 üçünün teslim ettiği sürümün üstünde başlar. Dağıtımdan önce Control Tower (CT): onay satırını CT dalında ölçer (S-115: satırın, paket sürümünün ve inceleme kayıtlarının ana dala girmesi şart değildir, CT dalındaki commit yeter); önceki üç dilimin teslimini kabul eder; aşağıda **[DL-1]**, **[DL-2]**, **[DL-3]** işaretli her cümleyi teslim edilen kodda, **[Ö]** işaretlileri teslim edilen uçta yeniden ölçüp metni yeniler; dalı ve worktree'yi açar, Expected HEAD'i yeniden yazar, `HCM-EMP-DL4`'ü kuyruğa kaydeder, prompt'u inceletir, kapıyı `--prepare` olmadan koşar. DL-4, DL-5 olmadan kullanıma **açılmaz**: motorda verilmiş kararı DL-5 işletir.

Ajan: tek yazıcı. Lider rol `backend-architect`; ekran adımında `frontend-ui-ux`, dil adımında `l10n-agent`, ortam ayarı adlarında `integration-agent` rol dosyası okunur ve ona uyulur. Alt ajan açılmaz (CT okuması). Claude Code'da tür yoksa `general-purpose`, model Opus. Gerçekte çalışan model rapora yazılır. İncelemeyi iş bitince CT `security-agent` ile yaptırır.

**Ortak kurallar.** DL-1 iş metninin (v0.5) şu bölümleri burada da geçerlidir, yinelenmez: NASIL 0, 1 ve 2; 5'in "Sahiplik", "Kullanıcı ve kapsam", "Günlük", "Denetim", "Hata", "Model bağlama hatası", "Dış yanıt" ve "Geçmiş" maddeleri; 6'nın giriş paragrafı; YAPMA'nın Mongo ve test adı kuralları. DL-2 metninin (v0.4) "Açık istihdam", HTML güvenliği, dizin adları ve UAS-001 maddeleri ile DL-3 metninin (v0.3) "Kurallar tek yerde", "Gün", "Boş pozisyon", "Benzer kişi", "Dizin araması", "Konu kişi" ve "Web vekilleri" maddeleri de geçerlidir. Çelişirse bu metin önce gelir.

Önce oku (sırayla):
1. execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md — yetki belgesi; en az: Bilinçli farklar, Entity Fields, Repo Scope, Dependencies (Ö-1, Ö-2, Ö-3 ve dış çağrı tablosu), Runtime Constraints 1-8, Validation Rules, Failure Path, Authorization Convention, AC-27…AC-32, AC-53, AC-64, AC-65, AC-70, AC-71, DL-4, Audited Events, A-2, A-17, Implementation Notes
2. AGENTS.md — §1, §4, §6, §6.1, §9
3. execution/domains/human-capital-management/domain-config.md — domain sınırı
4. execution/domains/human-capital-management/work-packs/hcm-employee/prompts/HCM-EMP-DL1-v0.5.md — ortak kurallar; bu metin ona atıf yapar
5. docs/records/reviews/MOD-0251/2026-12-24-c6cfa1f8.md — paketin bu sürümünün inceleme kaydı
6. execution/domains/human-capital-management/work-packs/hcm-employee/PACK-REV7-ADDENDUM-DRAFT.md — M-1, M-2 ve H-2…H-4; taslak
7. docs/records/reviews/MOD-0251/2026-12-25-HCM-EMP-DL4-v0.1-prompt.md — önceki sürümün bulguları; bu sürüm onları kapatır
8. execution/domains/human-capital-management/work-packs/hcm-employee/prompts/HCM-EMP-DL2-v0.4.md — açık istihdam yardımcısı, ekran kuralları; dağıtımda teslim edilen sürümüyle okunur
9. execution/domains/human-capital-management/work-packs/hcm-employee/prompts/HCM-EMP-DL3-v0.3.md — kurallar, benzer kişi, kontrol, iptal; dağıtımda teslim edilen sürümüyle okunur
10. docs/roadmap/plans/four-modules-prereq-drafts/o1-transfer-list.md — Ö-1 ve A-17; taslak
11. docs/roadmap/plans/four-modules-prereq-drafts/o2-o10-addenda.md — Ö-2 bölümü; taslak
12. docs/roadmap/plans/four-modules-prereq-drafts/o3-service-pairs.md — Ö-3; taslak
13. docs/roadmap/plans/four-modules-prereq-drafts/owner-permissions-xmc001.md — hangi izin henüz yok; taslak
14. .antigravity/rules/multi-tenancy.md — kural
15. .antigravity/rules/data-scope-enforcement.md — kural
16. .antigravity/rules/security-jwt.md — kural
17. .antigravity/rules/permission-key-standard.md — kural
18. .antigravity/rules/unauthorized-surface-standard.md — kural
19. .antigravity/rules/localization-standard.md — kural
20. .antigravity/rules/page-help-and-keyboard.md — kural
21. .antigravity/rules/frontend-datatable-template.md — kural
22. .antigravity/rules/frontend-details-template.md — kural
23. .antigravity/rules/frontend-form-template.md — kural
24. .antigravity/rules/frontend-js-standard.md — kural
25. .antigravity/rules/views-organization.md — kural
26. .antigravity/rules/audit-trail-standard.md — kural
27. .antigravity/rules/handler-design.md — kural
28. .antigravity/rules/response-envelope.md — kural
29. .antigravity/rules/api-conventions.md — kural
30. .antigravity/rules/mongo-indexing.md — kural
31. .antigravity/rules/logging-observability.md — kural
32. .antigravity/rules/code-style.md — kural
33. .antigravity/rules/cross-module-change-consent.md — kural
34. .antigravity/rules/git-safety.md — kural
35. docs/roadmap/plans/employee-prototype-v7/calisan.govde.html — son ekran örneği; içerik ve davranış, ürün kodu değil
36. .antigravity/agents/frontend-ui-ux.md — ekran adımının rolü
37. .antigravity/agents/l10n-agent.md — dil adımının rolü
38. .antigravity/agents/integration-agent.md — ortam ayarı adları
39. docs/analysis/contracts/record-code-allocate.md — numara sözleşmesi, §1-§5 ve §8
40. services/Diten.Platform/src/Diten.Platform.API/Controllers/Internal/InternalTrustedWorkflowConsumerController.cs — beş uç
41. services/Diten.Platform/src/Diten.Platform.API/Security/TrustedWorkflowConsumerRequestExecutor.cs — başlık kuralları, süre, kodlar
42. services/Diten.Platform/src/Diten.Platform.API/Models/Workflow/TrustedWorkflowConsumerRequestParser.cs — gövde kuralları, 100 aday
43. services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Handlers/QueryHandlers/GetTrustedWorkflowStartResultHandler.cs — 200, 404 ve iki 409
44. services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/WorkflowInstanceStartCoordinator.cs — başlatma ve kesin retler
45. services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/Services/TrustedWorkflowCancellationCoordinator.cs — ön denetim ve iptal
46. services/Diten.Platform/src/Diten.Platform.Application/Features/Workflow/WorkflowModels.cs — neden kodları
47. services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Workflow/PlatformProductIdentityWorkflowClient.cs — güvenilir istemci örneği
48. services/Diten.MdmService/src/Diten.MdmService.Infrastructure/Workflow/AuthProductIdentityWorkflowServiceIdentityProvider.cs — belirteç örneği
49. services/Diten.MdmService/src/Diten.MdmService.Api/Services/ProductItemSkuMaster/ProductIdentityWorkflowRecoveryWorker.cs — arka plan işi örneği
50. services/Diten.MdmService/src/Diten.MdmService.Infrastructure/RecordCodes/PlatformRecordCodeAllocatorClient.cs — numara istemcisi örneği
51. services/Diten.MdmService/src/Diten.MdmService.Infrastructure/RecordCodes/RecordCodeAllocatorOptions.cs — süre örneği
52. services/Diten.Platform/src/Diten.Platform.API/Seed/workflow-templates/product-identity-templates.json — şablon satırlarının yeri; değiştirilmez
53. services/Diten.Platform/src/Diten.Platform.API/Configuration/TrustedWorkflowStartAuthorizationOptions.cs — İK girdisinin biçimi; değiştirilmez
54. services/Diten.AuthService/src/Diten.AuthService.Api/Controllers/InternalUsersController.cs — contacts ucu ve sınırı
55. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Handlers/SubmitEmployeeDraftHandler.cs — bugün hep 409; DL-1 değiştirir
56. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/Validators/SubmitEmployeeDraftValidator.cs — bugünkü kural
57. services/Diten.HcmService/src/Diten.HcmService.Application/Features/CoreHrEmployeeMaster/EmployeeWorkflowIntegrationContracts.cs — eski arayüz; kalkar
58. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/Workflow/GatewayWorkflowStartClient.cs — eski istemci; kalkar
59. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/GatewayWorkflowStartClientTests.cs — onunla kalkar
60. services/Diten.HcmService/src/Diten.HcmService.Api/Controllers/Hcm/EmployeeDraftsController.cs — bugünkü uçlar; DL-1 ve DL-3 değiştirir
61. services/Diten.Building.Blocks/src/Diten.BuildingBlocks.CentralAudit.Core/CentralAuditCommandRunner.cs — komut başına tek olay
62. tests/architecture/TenantArchitecture.ArchitectureTests/AuditTrailStandardTests.cs — PinnedCounts 0 kalır; değiştirilmez
63. tests/architecture/audit-ledger/Diten.HcmService.md — yeni komutların satırı
64. frontend/Diten.Web/Controllers/HCM/EmployeesController.cs — bugünkü durum
65. frontend/Diten.Web/Views/Shared/_AccessDenied.cshtml — tek yetkisiz yüz ve nasıl kullanıldığı
66. frontend/Diten.Web/tests/unauthorized-surface.test.js — kapı haritası; değiştirmek kapsam izni ister
67. frontend/Diten.Web/tests/page-help-ledger.test.js — yardım metni ve defter eşitliği
68. frontend/Diten.Web/tests/dynamic-module-menu-never-silent.test.js — menü bağlantısı; değiştirilmez
69. frontend/Diten.Web/Services/Help/PageHelpCatalog.cs — adım ikonları
70. tests/ui-compliance-baseline.tsv — yalnız HCM/Employees satırları
71. .antigravity/scripts/verify_datatable_page.py — doğrulayıcı; değiştirilmez
72. .antigravity/workflows/quality-gate-datatable.md — kapı listesi
73. services/Diten.Platform/src/Diten.Platform.Application/Features/TenantOrganization/TenantOrganizationContracts.cs — birim, pozisyon ve atama yanıtları
74. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/Authorization/PermissionAuthorizationHandler.cs — izin okuması
75. services/Diten.HcmService/src/Diten.HcmService.Infrastructure/ReferenceValidation/GatewayReferenceValidationClient.cs — başlık iletme kalıbı; DL-1 değiştirir
76. services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/TestInfrastructure/DisposableHcmMongo.cs — testin kendi mongod'u; DL-1 değiştirir

Sözleşme yüzeyleri:
- API: «| `POST /drafts/{id}/submit` | Gönderme | Değişecek (bugün denetleyici komutu çağırmadan 409 döner; DL-1 komutu çağırır, yanıt 409 kalır; DL-4 açar) |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:540), «| `POST /drafts/{id}/withdraw`, `GET /drafts/{id}/approval`, `POST /drafts/{id}/decision` | Geri çekme; onay sayfası | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:541), «| `POST /drafts/{id}/similar-person-decision`, `POST /drafts/{id}/cancel` | Karar; sahibinin iptali | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:538), «| `POST /drafts/{id}/cancel-any` | Süreç sahibinin iptali (`cancel-any-draft`); aynı komut: taslak (DL-3), motorda açık görevi olmayan takılı istek (DL-4) | Yeni |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:539)
- İzin: «| `mod0251.employee.submit` | Kendi taslağını gönderme ve geri çekme |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:494), «| `mod0251.employee.create_draft` | Taslak açma, kendi taslağını düzenleme ve iptal, benzer kişi kararı |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:493), «| `mod0251.employee.read-tenant-wide` **[yeni]** | Bütün şirketlerde çalışma; `/me` dışındaki **her** kullanıcı ucunda (okuma, taslak, gönderme, geri çekme, onay, iptal, hesap bağı) ve adaylıkta öteki iznin yanında gerekir |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:497), «| `mod0251.employee.cancel-any-draft` **[yeni]** | Başkasının taslağını ve motorda açık onay görevi olmayan takılı isteğini nedenle iptal (İK süreç sahibi), ayrı uçtan; kiracı geneli ile |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:498)
- Test: «- [ ] AC-27 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:576), «- [ ] AC-28 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:577), «- [ ] AC-29 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:578), «- [ ] AC-30 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:579), «- [ ] AC-31 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:580), «- [ ] AC-32 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:581), «- [ ] AC-53 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:602), «- [ ] AC-64 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:613), «- [ ] AC-65 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:614), «- [ ] AC-70 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:619), «- [ ] AC-71 (zorunlu) — [DL-4]» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:620)
- Sabotaj: «| Yarıda kalma | Niyet kaydını atla | AC-31, AC-53, AC-72…AC-75 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:652), «| Takılı istek | Motorda açık görev denetimini atla | AC-70 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:657), «| Görev ayrılığı | Gönderen denetimini kaldır | AC-28, AC-37 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:663), «| Kişisel veri sızıntısı | Denetim bilgisine `WorkEmail` ekle | AC-4 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:650), «| Veri kapsamı | Kiracı geneli denetimini atla (iki kişi, iki birim; ayrıca bir yazma ucunda) | AC-11, AC-44, AC-69 |» (execution/domains/human-capital-management/module-packs/MOD-0251-core-hr-employee-master.md:661)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-10/hcm-employee-discovery-01/MOD-0251-core-hr-employee-master.txt@5e910d52441cfc21cdf65722e8ce8b48571548d8 · sha256 0ec5853fae5aec3a5fc60818d1e35e179d3a3ed700d5a08d326f9f2fba6f8fd4
Keşif kararı 1: parent — MOD-0251 bu işin kendi modülüdür; yeni kimlik açılmaz
Keşif kararı 2: yeni — MOD-0298 Employee Profile Workspace ayrı modüldür, MOD-0251 kaydının üstünde çalışır; bu işte dokunulmaz
Keşif kararı 3: yeni — MOD-0317 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 4: yeni — MOD-0319 yalnız sözcük benzerliğidir, konusu ayrıdır; bu işte dokunulmaz
Keşif kararı 5: parent — MOD-0251 paketi bu işin yetki belgesidir; DL-4 onun dilimidir
Keşif kararı 6: yeni — hris-external-sor paketi yalnız başka bir dalda durur ve dış kayıt sistemini anlatır; o dala dokunulmaz
Keşif kararı 7: parent — HCM-EMP-01 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 8: parent — HCM-EMP-02 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 9: parent — HCM-EMP-03 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 10: parent — HCM-EMP-04 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır
Keşif kararı 11: parent — HCM-EMP-05 aynı kuyruğun hazırlık satırıdır; bu iş onun ardılıdır

Hedef ajan giriş alanları (§17.4):
- Hedef servis: Diten.HcmService (Domain, Application, Infrastructure, Persistence, Api, Application.Tests, LocalSeed **[DL-1]**); web'de yalnız `HCM/Employees`
- Area ve modül: `HCM` / `Employees`; golden_reference compact; Layout `_LayoutTenantShell`; yeni sayfa yok
- Aggregate ve alanlar: `EmployeeDraftSession` (`RequestStatus`, `SubmissionNo`, `SubmissionAttemptedAtUtc`, `UnconfirmedSubmissionNo`, `WorkflowInstanceId`, `ApprovalTaskId`, `SubmittedAtUtc`, `CandidateUserIds`, `ReservedEmployeeNumber`); hepsi paketin "Entity Fields" bölümündedir, alan uydurulmaz
- Komut ve sorgular: değişen `SubmitEmployeeDraftCommand`, `CancelEmployeeDraftCommand` **[DL-3]**; yeni `WithdrawEmployeeDraftCommand`, `FinalizeEmployeeDraftSubmissionCommand`, `FinalizeEmployeeDraftWithdrawalCommand`
- Validator kuralları: gerekçe kırpılır, 3–500 karakter; `If-Match` ve yineleme anahtarı gönderme, geri çekme ve iptalde zorunlu
- İzin anahtarları: `submit` (gönderme ve geri çekme), `create_draft`, `cancel-any-draft`, `read-tenant-wide`; yeni anahtar yok. `Response<T>` ve `CustomBaseController` uygulanır
- L10n: DL-3'ün kullandığı dosyalar; 7 dil, gerçek çeviri
- "CT okuması" paketin açık yazmadığı yerde Control Tower'ın kararıdır; işçi sormaz, uygular, raporda anar

**Ön koşullar**

Sözleşmelerin kaynağı `docs/roadmap/plans/four-modules-prereq-drafts/` altındaki **onaysız** taslaklardır. Taslak paketten ayrılırsa paket geçerlidir; bilinen farklar 6. adımdadır.

| Ön koşul | Gelmeden ne bitmez | Taklitle ne ilerler |
|---|---|---|
| DL-1, DL-2, DL-3 teslimi | Hiçbir madde başlamaz | Yok |
| Ö-1 (kısıtlı içerik ve A-17, `o1-transfer-list.md`) | AC-32 ve AC-64'ün kabulü; AC-27, AC-30, AC-31, AC-53, AC-70, AC-71'in gerçek motor koşuları | Aşağıdaki "Motor taşınana dek" bölümü |
| **Ö-1e** (aşağıdaki söz): kısıtlı işe giriş şablonu ve İK girdisi | Gerçek motorda ilk gönderim | Şablon kodu, nesne türü ve neden kodları HCM'de tek sabit dosyada durur. Bu işte iki dosyaya da **dokunulmaz**; gereken satırlar rapora yazılır |
| Canlı ortamın İK girdisi (`TrustedWorkflowStartAuthorization:Entries`, ortam ayarı) | Canlı kullanım | Ayrı işletim işidir; Ö-1e kapsamaz |
| Ö-2 (`EMP` türü, `o2-o10-addenda.md`) | AC-27'nin "tek numara", AC-30 ve AC-71'in "aynı numara", AC-65'in canlı koşuları | Uç bugün var, yalnız tür ve çağıran bağı yok. Gerçek istemci sınıfı sahte sunucuyla: 200, 400, 401, 403, 409, 422, 429, 503, zaman aşımı, bozuk gövde |
| Ö-3 (iş akışı belirteci; aday soruları, `o3-service-pairs.md`) | Bütün canlı gönderimler; AC-27 ve AC-28'in canlı aday denetimi | Sahte belirteç ve sahte kimlik sunucusu. İstemci, uç ve kitle adlarından yeni olanlar **öneridir**; ayardan okunur |
| Ö-5 (saat dilimi) | DL-3 ile gelmiştir **[DL-3]** | — |
| HCM ayarları: Platform ve AuthService iç adresi, iç anahtar, kayıt kodu kimlik bilgisi | E5 turu | Testte verilir; değer yoksa çağrı "yapılamadı" sayılır |
| Kiracı hazırlığı: grup öneki, izin tablosu, servis hakkı | E5 turu | — |
| A-2, A-5, A-14, A-17 | Kararları verilmiştir. A-2: FU06 DL-4 **ve** DL-5 bitmeden bu dilim yayına çıkmaz. A-17'nin FU06 paketine yeni sürümü ve onayı ayrıca beklenir | — |

**Ö-1e: MOD-0023 sahibinden istenecek tek karar** (`owner-permissions-xmc001.md`'de henüz yok; CT ekler)

- **Karar:** onay motoru "işe giriş onayı" diye bir iş türü tanısın mı? Örnek: bugün İK uzmanı Ayşe'yi gönderse motor "böyle bir şablon yok" der.
- **Yer:** MOD-0023, Platform; `Seed/workflow-templates/product-identity-templates.json` (bir kısıtlı şablon, altı sabit neden kodu), `appsettings.Development.json` içindeki `TrustedWorkflowStartAuthorization:Entries` (bir İK girdisi, izin `mod0251.employee.submit`) ve bu ikisini ölçen var olan testler. `WorkflowTemplateCatalog.cs` yalnız okuyucudur, değişmez.
- **Neden şimdi:** FU06 paketi ikisini kapsam dışı bırakır, HCM başka yoldan ekleyemez. Ö-1'in kodu ve A-17 taşındıktan **sonra** yapılır.
- **Risk:** orta. Yedi ürün şablonu ve öteki girdiler değişmez; bunu ölçen test işin içindedir. Canlı ayar ve sır kapsamda değildir.
- **Seçenek:** (a) bu işte, önerimiz · (b) ayrı iş · (c) bırak; hiçbir çalışan onaya gönderilemez.
- **Söz:** «Ö-1e: evet. Onay motoruna yalnız işe giriş için bir gizli içerikli şablon ile geliştirme ayarına bir İK girdisi ve testleri eklensin; canlı ayar ayrıca sorulsun.»

**Motor taşınana dek: taklitle yazılabilen ve kabul edilemeyen**

| Parça | Taklitle yazılır ve sabote edilir | Yalnız gerçek motorda kabul edilir |
|---|---|---|
| Durum makinesi, niyet ve kesinleştirme komutları, geçmiş, denetim | Evet, bütünüyle; geçici çoğaltma kümesiyle | — |
| Aday bulma, görev ayrılığı, numara | Evet (sahte kimlik ve kayıt kodu sunucusu) | Canlı izin ve önek |
| Güvenilir istemci: başlatma, sonuç, iptal ön denetimi, iptal, karar kanıtı | Evet; sahte motor 3. adımdaki kuralları **uygular**, yanlış isteği reddeder | Gerçek zarf ve kodlarla uyum; belirteç kabulü |
| Yarıda kalma, geç iş, takılı istek, yarış | Evet; sahte motor durumunu tutar ve çağrıları sayar | İşin motorda gerçekten açılıp kapandığı |
| AC-32: motor kayıtlarında kişi verisi yok | Yalnız giden istek gövdesi ölçülür | **Tamamı:** örnek, görev ve geçiş kayıtları okunarak |
| AC-64: gönderme izniyle başlatma, genel ucun reddi | Yalnız HCM'in 403'ü | **Tamamı** (A-17 kodu) |
| Şablon ve İK girdisi | Yazılmaz (Platform dosyası) | Tamamı |
| Ekran, dil, arka plan işi | Evet | E5 turu |

Bu bölüm bir başlama izni değildir. Paket "sahte sunucuyla önce başlar" iznini yalnız DL-3 için yazar; DL-4'ün ön koşulu Ö-1, Ö-2 ve Ö-3'tür. Onlar gelmeden yazıma başlamak **CT okumasıdır**: yalnız sürüm 7 onayı ve DL-3 tesliminden sonra, CT açıkça isterse. Kabul yine üçünü bekler. Sözleşmeleri onaysız taslaktır; değişirlerse istemci ve testler yeniden yazılır, bu risk rapora girer. Taklit yalnız test projesindedir; üretim kodunda sahte yanıt, "motor yoksa geç" ayarı ya da kapalı bayrak yoktur. Ayar eksikse gönderme 503 verir. Taklitle geçen madde "taklitle yeşil" yazılır, "kabul edildi" yazılmaz.

NE: MOD-0251 DL-4, onaya gönderme ve geri çekme. Kilitli gönderim, onaylayıcı adayları, çalışan numarasının ayrılması, güvenilir başlatma ve iptal, yarıda kalan adımı kesinleştiren arka plan işi, geç açılan işin kapatılması, takılı isteğin süreç sahibince iptali, gönderme ve geri çekme düğmeleri. Kabul ölçütleri AC-27…AC-32, AC-53, AC-64, AC-65, AC-70, AC-71.

NEDEN: Bugün gönderme 409 döner; yazılmış motor istemcisi kayıtlı değildir ve genel uca gider. Üç ayrı servise yazan bir düğme, sırası ve yinelemesi doğru kurulmazsa çift onay, kaybolan numara, süresiz kilitli istek ya da onay motoruna sızan kişi verisi üretir. Risk HIGH: kişisel veri, kiracı, yetki, denetim ve üç dış servis aynı akıştadır.

NASIL:
0. DL-1 metninin 0, 1 ve 2. adımlarını uygula; web derlemesini de ölç. Paketin tahmini 7–10 saat, yaklaşık 38 dosya.
1. Test planı: bütün AC'ler ve Ek-1…Ek-8 için test adı, sabotaj ve beklenen kırmızı; sonradan daraltma.
2. Commit sırası. Her adım derlenir, testleri yeşildir, ayrı commit olur; yalnız açık dosya yoluyla stage et.
   a) Sahte motor, sahte kayıt kodu ve sahte kimlik sunucusu (test projesi). Kuralları 3. adımdadır; önce sahte sunucunun kendi ret testleri yazılır.
   b) Güvenilir motor istemcisi, iş akışı belirteci ve ayarları. `GatewayWorkflowStartClient`, `IWorkflowStartClient` ve testi aynı commit'te kalkar.
   c) Kayıt kodu istemcisi.
   d) Aday istemcisi ve aday kuralı.
   e) Gönderim denetimleri: `EmployeeDraftRules`, `SimilarPersonMatcher`, açık istihdam yardımcısı **[DL-2]** **[DL-3]** yeniden çağrılır, kopyalanmaz.
   f) `SubmitEmployeeDraftCommand` (yalnız niyet), `FinalizeEmployeeDraftSubmissionCommand`, aradaki uygulama servisi; denetim defteri aynı commit'te.
   g) Geri çekme: niyet, servis, kesinleştirme; defter aynı commit'te.
   h) Geç açılan iş ve `CancelEmployeeDraftCommand` genişlemesi (sahip, süreç sahibi).
   i) Arka plan işi (`Diten.HcmService.Api/BackgroundJobs/`) ve sağlık uyarısı.
   j) Web: gönderme, geri çekme, kilitli form, takılı istek iptali; yedi dil ve yardım metni.
3. Dış sözleşmeler. **Ölçüldü** yazan bugünkü ana daldan okunmuştur; ötekiler taslaktır **[Ö]**.
   - **Motor, ortak (ölçüldü).** Kök `api/internal/v1/workflow/trusted-consumer`, hepsi `POST`; Platform'a doğrudan gidilir, Gateway'den geçmez. Servis belirteci `Authorization`'dadır. `X-Tenant-Id` gönderilirse 403. Gövdede tanınmayan alan 400. Motorun süresi 2 saniyedir, aşarsa 504 `WORKFLOW_TRUSTED_CONSUMER_TIMEOUT`: sonuç belirsizdir.

     | Uç | `X-Delegated-Authorization` | `Idempotency-Key` |
     |---|---|---|
     | `start`, `cancel` | Zorunlu (kullanıcının JWT'si) | Zorunlu |
     | `start-result` | Gönderilirse 403 | Zorunlu (başlatmanın anahtarı) |
     | `cancel-preflight`, `terminal-decision-evidence` | Gönderilirse 403 | Gönderilirse 400 |

   - **Başlatma gövdesi.** `templateCode`, `objectType`, `objectId` (istek kimliği, GUID), `candidatePrincipalIds`, `commentRequired: false`, `evidenceRequired: false`. Kısıtlı türde `objectRef` ve `dueAt` **gönderilmez**, `null` olarak da konmaz; neden kodu gönderilecekse yalnız şablonun listesindendir; aday yalın kullanıcı kimliğidir **[Ö]**. En çok **100 aday** (ölçüldü).
   - **Başlatma sonucu (ölçüldü).** 200 "iş açıldı" demektir, "iş açık" demek değildir: kapanmış iş de 200 döner ve durumu `status` alanındadır. 404 hiç açılmamış ya da terk edilmiş sayılıp kapatılmış. 409 `WORKFLOW_START_NOT_COMPLETED` ve `WORKFLOW_START_RECOVERY_CONFLICT` ayrı sonuçlardır; tanınmayan 409 "belirsiz"dir.
   - **İptal.** Ön denetim iki sürüm numarasını verir; iptal gövdesi bunları, kimlikleri ve `HIRE_WITHDRAWN` kodunu taşır. `comment` alanı **hiç gönderilmez**: kısıtlı türde boş metin de 400'dür **[Ö]**. Ön denetim kapanmış, karar verilmiş ve üst makama taşınmış işte 404 döner (ölçüldü); bu yüzden 404 tek başına "kapandı" sayılmaz, karar kanıtı okunur.
   - **Karar kanıtı (ölçüldü).** 409 `WORKFLOW_INSTANCE_CLOSED_WITHOUT_DECISION` kararsız kapandı; 409 `WORKFLOW_DECISION_NOT_TERMINAL` hâlâ açık; 409 `WORKFLOW_TERMINAL_EVIDENCE_INCONSISTENT` tutarsız; 200 karar verilmiş. 404 ve tanınmayan yanıt tutarsız gibi ele alınır (CT okuması).
   - **İş akışı belirteci [Ö].** Kitle `TRUSTED_WORKFLOW_CONSUMER`, servis adı `Diten.HCM`, istemci `svc-hcm-workflow` (öneri). Belirteç tek kiracı içindir: önbellek anahtarı kiracıyı ve kitleyi taşır. Dizin belirteci motora gönderilmez.
   - **Numara.** `POST /api/internal/record-codes/allocate`, Platform'a doğrudan. Başlıklar: üç `X-Record-Code-*` ve gönderenin JWT'si; `X-Tenant-Id` yok. Gövde `{recordType:"EMP", prefixScope:"Group", legalEntityId:null, idempotencyKey:"<istek kimliği>"}`. Yanıt zarfın `data.code` alanıdır; 200 olup kod taşımayan yanıt ayırma **değildir**. Servisin kendi bütçesi 5 saniyedir; istemci süresi 6 saniyedir (MDM örneğiyle aynı, ayarda). Önekin değeri ve uzunluk koda gömülmez.
   - **Aday soruları [Ö].** `POST /internal/users/permission-holders`, gövde `{tenantId, permissionKeys}`, yanıt `{userIds}`: anahtarların **hepsini** taşıyan etkin kullanıcılar. `X-Internal-Api-Key` ile. 422 iki ayrı hâldir: 500'den çok kişi ve katalogda olmayan izin; Ö-3 bunları ayrı kodla vermelidir. E-posta `internal/users/contacts`'tan gelir (bugün var); `GET`'tir ve kimlikler adrestedir, bu yüzden en çok 50'şer sorulur (CT okuması). Bir parça okunamazsa sonuç eksik sayılır: 503.
4. Davranış: arka uç.
   - **Kapı.** Gönderme ve geri çekme `submit` ister, yoksa 403; kiracı geneli yoksa, taslak başkasınınsa ya da başka kiracıdaysa 404. `HCM_SUBMIT_NOT_ENABLED` kalkar; DL-1'in AC-77 testi yeni sözleşmeye uyarlanır, `If-Match`'siz istek 400 kalır.
   - **Denetimler, niyetten önce.** Zorunlu alanlar 400 ve liste. Şirket, birim, pozisyon, gün, sözleşme bitişi ve benzer kişi kararı `EmployeeDraftRules` ve öteki ortak kodla **sunucuda yeniden** okunur; ekrandaki "hazır" sonucuna güvenilmez. Kural hatası 409 ve düzeltilecek alanın kodu. Dolu pozisyonda çalışanın adı yanıtta döner, günlük ve denetime girmez. Eski `active`, `leave`, `suspended` istihdam, `IsOpen` alanı olmasa da pozisyonu ve kişiyi doldurur. İlk işe giriş tarihi boşsa başlangıçtır.
   - **Bağımlılık yanıtsız.** Dizin, şirket, saat dilimi ya da kimlik servisi okunamazsa 503; niyet yazılmaz, istek `Draft` kalır, numara ve motor çağrılmaz.
   - **Adaylar.** Dört izni birlikte taşıyan etkin kullanıcılar: `mod0251.employee.approve`, `mod0251.employee.read-tenant-wide`, `platform.workflow.tasks.approve`, `platform.workflow.tasks.reject`. Gönderen ve konu kişi çıkarılır. E-postası okunamayan aday, konu kişi olup olmadığı bilinmediği için çıkarılır (CT okuması); `contacts` ucunun hiç yanıt vermemesi 503'tür. Hiç aday kalmazsa 409 `HCM_NO_APPROVER`: niyet, numara ve motor çağrısı yoktur. Yönetici rolü tek başına aday yapmaz.
   - **100'den çok aday (CT okuması).** Motor 100'ü aşan listeyi biçim hatası sayar. Sayı, gönderen, konu kişi ve e-postası okunamayanlar **çıkarıldıktan sonra** ölçülür. HCM listeyi sessizce kesmez: gönderme 409 ile reddedilir, niyet, numara ve motor çağrısı yoktur. Yanıtın neden kodu ayrıdır: `HCM_TOO_MANY_APPROVERS` (öneri); denetimde yine `HCM_CONFLICT`. Ekranda yedi dilde: "Onaylayabilecek kişi sayısı 100'ü aşıyor. İstek gönderilmedi, taslağınız duruyor. Yetki yöneticinize bildirin."
   - **Kimlik servisinin 422'si (CT okuması).** "Çok kişi" kodu aynı `HCM_TOO_MANY_APPROVERS` sonucunu verir. Bilinmeyen izin ya da ayrılamayan 422: 503 ve sağlık uyarısı, "aday yok" değil.
   - **Gönderen konu kişiyse** 403 ve neden; niyet yok.
   - **Niyet.** Tek işlemde `SubmissionNo` + 1, `CandidateUserIds`, `SubmissionAttemptedAtUtc`, `Submitting`, boşaltılmış `ReservedEmployeeNumber`, geçmiş satırı ve `submission-requested`. Komut burada biter; dış çağrıları ve kesinleştirmeyi uygulama servisi sürer. Dış çağrı açık Mongo işlemi içinde yapılmaz.
   - **Numara.** Kişinin var olan numarası varsa (`LinkedEmployeeId`) yeni numara istenmez. Yoksa anahtar **istek kimliğidir**, `SubmissionNo` girmez: yeniden gönderim aynı numarayı alır.
     - **Motordan önce yazılır (sürüm 7, M-1).** Numara (servisten gelen ya da kişinin var olan numarası) `ReservedEmployeeNumber` alanına, `SubmissionNo` ve `Submitting` koşuluyla, **motor çağrılmadan önce** yazılır. Bu bir ilerleme işaretidir: geçmiş ve denetim satırı bırakmaz, günlüğe yazılmaz. Yazılamazsa motor çağrılmaz. Aynı `SubmissionNo` içinde alan doluysa servis yeniden çağrılmaz. Yeni gönderimin niyeti alanı boşaltır (CT okuması): "Aynı kişi" kararı değiştiyse başka çalışanın numarası kalmaz; değişmediyse aynı anahtar aynı numarayı verir.
     - *Kesin ret* (409 önek yok ya da uyuşmuyor, 400, 403, 413, 422 ve 401, 429 dışındaki öteki 4xx): motor çağrılmaz, istek beklemeden nedeniyle `Draft` olur.
     - *Cevap yok* (zaman aşımı, bağlantı hatası, 429, 5xx, bozuk ya da kodsuz 200): başarı da ret de sayılmaz (CT okuması; paket bu hâli ayrı yazmaz, AC-71'in yoluna bağlanır). Aynı istek içinde aynı anahtarla en çok üç deneme, aralar 1 ve 2 saniye; toplam en çok 21 saniye. Web vekilinin ve Gateway'in süresi ölçülür, kısaysa deneme sayısı azaltılır ve rapora yazılır. Sonra motor **çağrılmaz**, istek `Submitting` kalır ve düzenlenemez. Sahibi düğmeyle aynı anahtarı yineler. Yinelemezse arka plan işi `start-result` 404'ünü beş dakika görür ve taslağa döndürür. Arka plan işi numara isteyemez: uç kullanıcının JWT'sini ister. **401** tek kez denenir, yinelenmez, sağlık uyarısı üretir; istek aynı biçimde `Submitting` kalır (CT okuması).
     - Numara onaydan önce kullanıcıya gösterilmez; geçmiş ve denetimde de yazmaz.
   - **Başlatma.** Anahtar istek kimliği, `SubmissionNo` ve işlem adından türetilmiş GUID'dir. Yinelemede kayıttaki aday listesi olduğu gibi gider; yeniden hesaplanırsa motor aynı anahtar için gövde farkı bulur. Çağrı, `ReservedEmployeeNumber` doluyken yapılır. Motorun 409 dışındaki 4xx yanıtı kesin rettir: `Draft` ve neden; `UnconfirmedSubmissionNo` için aşağıdaki madde geçerlidir. Zaman aşımı, 5xx, bozuk gövde ve 409 belirsizdir: `Submitting` kalır, sonucu `start-result` belirler.
   - **Taslağa dönüşte geç iş izi (H-2).** İlk çağrı 504 alıp işi açmış olabilir; ardından gelen 401, 403 ya da numara reddi "iş yok" demek değildir. Kural: niyeti yazan çağrının **ilk ve tek** motor denemesinin kendi kesin reddi ile motor hiç çağrılmadan gelen numara reddi dışında, `Submitting`'den `Draft`'a her dönüş `UnconfirmedSubmissionNo` yazar. Yani sahibin yinelemesinde ve arka planda **her zaman** yazılır; ayrı bir "belirsiz" alanı ve bellekteki bilgi gerekmez. Fazladan yazmanın bedeli sonraki gönderimde bir `start-result` sorusudur.
     - *Tek istisna:* motorun `WORKFLOW_NO_ELIGIBLE_APPROVER` reddi. Motor bu anahtarın işini görevsiz kapatmıştır ve `start-result` hep 409 döner (ölçüldü); iz yazılırsa taslak bir daha gönderilemez. Bu yanıtta iz yazılmaz (CT okuması).
     - *Bilinen sınır:* iz yazıldıktan sonra motor işi aynı nedenle kapatırsa sahibin gönderimi ve iptali 409'da kalır; çıkış süreç sahibinin taslak iptalidir. Raporla.
   - **Kesinleştirme.** Durum ve `SubmissionNo` koşullu tek yazma. `PendingApproval`: iki motor kimliği, `SubmittedAtUtc`; **yalnız `ReservedEmployeeNumber` doluysa**. Boşsa `Submitting` kalır, sağlık uyarısı üretilir, sahibin yinelemesi numarayı aynı anahtarla alır. Dönüş: neden ve `Draft`. Zaten kesinleşmişse açık işlemde `DeclareNoChange`; ikinci geçmiş ve denetim satırı yoktur.
   - **Yanıt (CT okuması).** Niyet yazıldıktan sonra yanıt 200'dür ve **gerçek** durumu taşır: `PendingApproval`, `Submitting` ya da neden koduyla `Draft`. Ekran yalnız ilkinde "gönderildi" der. Aynı yineleme anahtarıyla ikinci çağrı aynı sonucu verir; `Submitting` iken basılan düğme yeni niyet açmaz, aynı `SubmissionNo` ile sürer ve dış çağrıdan **önce** `SubmissionAttemptedAtUtc`'yi `Submitting` ve sürüm koşuluyla günceller (ilerleme işareti, satır bırakmaz; yazılamazsa dış çağrı yapılmaz); `PendingApproval` iken yeni anahtar 409'dur.
   - **Arka plan, `Submitting`.** `start-result` sorar:

     | Yanıt | Sonuç |
     |---|---|
     | 200 | Kayıttaki numarayla kesinleştirir; ikinci iş açılmaz. Numara boşsa bekler ve uyarır |
     | 404, beş dakika dolmadı | Bekler |
     | 404, beş dakika doldu | `UnconfirmedSubmissionNo` yazılır, `Draft` |
     | 409 `WORKFLOW_START_NOT_COMPLETED` | Bekler. HCM süresi (öneri 45 dakika) dolunca sağlık uyarısı; kendiliğinden taslağa **dönmez** |
     | 409 `WORKFLOW_START_RECOVERY_CONFLICT` | Tutarsız: durum değişmez, sağlık uyarısı |
     | 5xx, zaman aşımı, 401, 403, bozuk gövde | Bekler; "iş yok" sayılmaz |

     Süreler `SubmissionAttemptedAtUtc`'den, yani sahibin **son** denemesinden, enjekte edilen saatle ölçülür; beş dakika da süreç sahibinin 45 dakikası da yinelemeyle yeniden başlar. HCM süresi motorunkinden (varsayılan 30, en az 15 dakika) uzun olmalıdır; kısa ayarla servis açılmaz (CT okuması). Motor "onaylayacak kimse yok" diye kapattıysa 409 kalıcıdır; çıkış sahibinin yinelemesi (kesin ret, taslak) ya da süreç sahibinin iptalidir.
   - **Taslağa döndükten sonra biten yineleme (CT okuması).** Sahibin süren çağrısı, istek beş dakika kuralıyla `Draft` olduktan sonra iş açarsa kesinleştirme `PendingApproval` **yazmaz**; iş sahibin elindeki JWT'siyle hemen kapatılır, kapatılamazsa `UnconfirmedSubmissionNo` ile geç iş yoluna kalır.
   - **Geç açılan iş.** `UnconfirmedSubmissionNo` doluyken sahibin sonraki gönderimi ve iptali önce o numaranın `start-result` yanıtını sorar. 404: sürer. 200 ve iş açık: güvenilir iptalle kapatır, sonra sürer. 200 ve iş kapanmış: sürer, ikinci motor iptali **istemez**. 409 ya da cevap yok: 409 ile bekletir, eski işin üstüne yeni iş açılmaz. Bu ara adım HCM durumunu değiştirmez ve denetim satırı bırakmaz.
   - **Geri çekme.** Yalnız sahibi, yalnız `PendingApproval`. Tek işlemde neden (yalnız geçmişe) ve `Withdrawing`; sonra ön denetim ve türetilmiş GUID ile iptal; kesinleştirme `Draft`. Yeniden gönderim yeni `SubmissionNo` ile yeni iş açar, numara aynı kalır. Sonuç belirsizse karar kanıtı belirler: kararsız kapandı `Draft`; karar verilmiş ya da tutarsız `Withdrawing` kalır ve kilitlidir (kararı DL-5 işletir); hâlâ açık ise sahibi düğmeyle yeniden dener. Arka plan işi iptal edemez, yalnız kanıtı okur.
   - **Süreç sahibinin iptali.** `cancel-any` ucu, neden zorunlu. Motor yalnız okunur, iptal edilmez.

     | Durum | İptal olur | 409 |
     |---|---|---|
     | `Submitting` | Süre dolmuş **ve** 404 ya da `WORKFLOW_START_NOT_COMPLETED` | Süre dolmamış; 200 (açık görev); tutarsız |
     | `PendingApproval`, `Withdrawing` | Kanıt "kararsız kapandı" | Açık görev ("bir aday geri çevirmeli"); karar verilmiş; tutarsız |
     | `Approved`, `Cancelled` | — | Her zaman |

     Motor yanıt vermezse 503 ve istek değişmez. İptalde `IsOpen = false`, aynı kişi yeniden girilebilir; `UnconfirmedSubmissionNo` yazılı kalır. Sahibi ayrılmış ama görevi açık istek kapatılamaz: paketin kabul ettiği sınırdır, yeni yol açma.
   - **Kilit.** `Submitting`, `PendingApproval` ve `Withdrawing` iken düzenleme, benzer kişi kararı ve sahibin iptali 409.
   - **Arka plan işi.** Kiracıyı işlediği kayıttan alır, her kaydı o kiracının kapsamında ve sabit sistem aktörüyle işler; kapsam çözülemezse komutu başlatmaz. Kiracılar arası tek okuma "ara durumdaki isteklerin kimlikleri"dir, ayrı ve adı açık bir depo üyesidir. Bir kaydın hatası ötekileri durdurmaz. İki kopya birlikte koşarsa sürüm denetimi tek yazma bırakır. Aralık ayardadır. `PendingApproval` isteklere dokunmaz (DL-5).
   - **Kişi verisi.** Motora giden gövdede yalnız kimlikler, sabit kodlar ve sürümler vardır. Gerekçe **serbest metindir ve içine ad, e-posta ya da doğum tarihi yazılabilir**: yalnız HCM geçmişinde durur; motora, kayıt koduna, denetime, günlüğe, adrese ve hata gövdesine girmez; doğrulama hatası metni geri yazmaz. Dış yanıtın gövdesi ve özel durum metni günlüğe yazılmaz, yalnız durum kodu, neden kodu ve iz kimliği. Belirteç, JWT ve kimlik bilgisi hiçbir yere yazılmaz.
   - **Denetim.** Dört olay `LifecycleTransition` ile: `submission-requested`, `submission-finalized`, `withdrawal-requested`, `withdrawal-finalized` (önek `hcm.employee-draft.`). Alanlar paketin Audited Events tablosundakilerdir. Her komut `ICentralAuditRegulated` ve `ICentralAuditEventName` taşır; bekleme ve yeniden deneme satır bırakmaz. Defterde `hcm-merkezi-iletim` yolu; `PinnedCounts` 0 kalır.
5. Davranış: ekran.
   - **Gönder** son adımdadır ve yalnız `submit` ile çizilir. "Hazır değil" sonucunda basılamaz ve nedeni yanında yazar. DL-3'ün "gönderme kapalı" ölçümleri (AC-21) düğmeyle yeniden koşulur. Değişmiş alan varsa önce kaydedilir. Çift tıklama tek istek yollar.
   - **Sonuç.** `PendingApproval`: "Onay bekliyor", form salt okunur, "Geri çek" görünür. `Submitting`, `Withdrawing`: "Onay bekliyor (işleniyor)", salt okunur, sahibine "Yeniden dene"; hata gibi gösterilmez, bitti de denmez. `Draft` ve neden: form açılır, neden üstte, alan hatası alana bağlıdır. Sunucudan gelen kod yedi dilde metne çevrilir; sunucunun İngilizce tanılama metni gösterilmez.
   - **Geri çek** gerekçeli onay penceresidir; Enter kazara çalıştırmaz. Gerekçe alanının altında "kişisel bilgi yazmayın" yazar (CT okuması).
   - **İstek özeti.** `cancel-any-draft` taşıyan kullanıcıya ara durumdaki istekte de iptal düğmesi çizilir; 409 nedeni ("bir aday geri çevirmeli", "süre dolmadı", "karar verildi") yazılır. Ekran motorun durumunu tahmin etmez.
   - Onay sayfası ve karar düğmesi **yoktur** (DL-5). Yeni vekiller `[ValidateAntiForgeryToken]` ister. Telefon genişliği ve Arapça yön DL-3'teki gibidir.
6. Taslak ile paketin ayrıldığı yerler. Paket uygulanır:

   | Konu | Taslak | Paket (uygulanan) |
   |---|---|---|
   | Önek yok ya da uyuşmuyor (409) | "Taslak kalır" | Niyet yazılmıştır; istek beklemeden `Draft`'a **döner**, neden yazılır, iki denetim satırı oluşur |
   | Numarada 403 | "Gönderme reddedilir, durur" | Aynı yol: taslağa döner |
   | Numarada 401 | "Gönderme durur, işletime bildirilir" | Paket yazmaz. Tek deneme, sağlık uyarısı; istek `Submitting` kalır, beş dakikada taslağa döner (CT okuması) |
   | Ö-3'ün sahibi | Servis çiftleri MOD-0033, aday soruları MOD-0018 | İkisi de MOD-0018. HCM kodunu etkilemez; izin istenirken sahip adı netleşmelidir |
   | Aday sayısı | Uç 500 kişiye dek yanıt verir, sonra 422 | Paket sayı yazmaz; motor 100 kabul eder, HCM 101'i reddeder |

7. AC başına test ve sabotaj. "Paket" yazan sabotaj pakettendir; ötekileri bu metin ekler. Süreç içi testler imzalı gerçek JWT ile koşar; dış servisler sahte sunucu, istemciler gerçek sınıftır. Sahte sunucular gelen her isteği (yöntem, adres, başlık adları, gövde) saklar.

   | AC | Test | Sabotaj |
   |---|---|---|
   | AC-27 | İki eşzamanlı ve art arda gönderim: motorda tek iş, tek numara, tek niyet satırı. Adaylarda gönderen, konu kişi ve kiracı geneli taşımayan yönetici yok | `SubmissionNo` koşulunu kaldır; ayrıca aday sorusundan `read-tenant-wide`'ı çıkar |
   | AC-28 | Tek onaylayıcı gönderen: 409 `HCM_NO_APPROVER`; iş e-postası gönderenin hesabı: 403. İkisinde niyet, numara ve motor çağrısı 0 | Paket: gönderen denetimini kaldır; ayrıca e-posta karşılaştırmasını kaldır |
   | AC-29 | Başka şirketin birimi, bitişli pozisyon, dolu pozisyon, eski biçimli `active` istihdamın pozisyonu: 409 ve alan kodu, dış yazma 0 | Sunucudaki yeniden okumayı kaldır; ayrıca yardımcı yerine yalnız `IsOpen = true` kullan |
   | AC-30 | Nedenle geri çekme: `Draft`, sahte motorda iş kapalı, neden geçmişte bir kez; yeniden gönderim yeni iş, aynı numara. Nedensiz 400 | Motor iptalini atla; ayrıca numara anahtarına `SubmissionNo` ekle |
   | AC-31 | Motor açtıktan sonra HCM durur: düğmeyle ve ayrı koşuda arka planla aynı iş bulunur ve ayrılmış numara iki koşuda da **dolu ve aynıdır**. Bu arada düzenleme 409. "Tamamlanmadı" bekler, süre aşımında uyarı, 404'te taslak. Geç iş sahibin iptalinde kapanır. Niyet ve kesinleşme birer satır, arka plan aktörü sistem | Paket: niyet kaydını atla; ayrıca numaranın motordan önceki yazımını kaldır; ayrıca `WORKFLOW_START_NOT_COMPLETED`'ı 404 say; ayrıca `DeclareNoChange` yerine yeniden yaz |
   | AC-32 | Taklitte: motora giden bütün gövdeler, yapay ad, e-posta, doğum tarihi ve gerekçe metni aranarak taranır. Gerçek motorda CT kayıtları okur | `objectRef` alanına ad koy; sahte motor da 400 vermelidir |
   | AC-53 | Motor kapattı, HCM durdu: arka plan `Draft` yapar, neden bir kez, kesinleşme tek satır. İptalden hemen önce onay: `Withdrawing` kalır, düzenleme 409 | Paket: niyet kaydını atla; ayrıca karar kanıtını okumadan ön denetimin 404'ünü "kapandı" say |
   | AC-64 | `submit` yokken 403 ve dış çağrı 0; varken "Onay bekliyor". Genel ucun reddi yalnız gerçek motorda | Uçtan `[HasPermission]` kaldır |
   | AC-65 | Önek yok: beklemeden `Draft`, neden yazılı, motor çağrısı 0; önek gelince geçer | 409'u "cevap yok" say (istek kilitli kalır) |
   | AC-70 | Süre dolmuş ve "tamamlanmadı": iptal, neden geçmişte, aynı kişi yeniden girilir. Açık görev, karar verilmiş, tutarsız, süre dolmamış: 409 ve ayrı neden. Yanıt yok: 503. Yarış: sahibin yinelemesi iş açar, istek iptal kalır, iş kapanır | Paket: açık görev denetimini atla; ayrıca süre denetimini kaldır; ayrıca kesinleştirmenin `Cancelled` denetimini kaldır |
   | AC-71 | Numara ayrıldı, motor çağrılmadı: beş dakika sonra `Draft`, yeniden gönderim aynı numara. Geç iş kapandı, iptal yarıda: yineleme iptal eder, motor iptali toplam bir, denetim satırı bir | Numara anahtarını her denemede üret; ayrıca kapanmış iş için iptali yeniden çağır |
   | Ek-1 Gerekçede kişi verisi | Geri çekme ve iptal gerekçesine yapay ad, e-posta ve doğum tarihi yazılır. Geçmişte aynen durur; motor ve kayıt kodu isteklerinde, giden kutuda, yakalanan günlükte, adreslerde ve hata gövdelerinde **yok**. Aynısı 400, 409, 503 ve beklenmeyen hata yollarında; 501 karakterlik gerekçenin 400'ü metni geri vermez | Gerekçeyi motora `comment` olarak yolla; ayrıca denetim bilgisine ekle; ayrıca doğrulama iletisine değeri koy |
   | Ek-2 Yineleme | Gönderme, geri çekme ve iptal: aynı anahtar aynı sonuç; sürüm, geçmiş, denetim artmaz. Motor ve numara anahtarı bütün denemelerde birebir aynı; yeni gönderimde yalnız motorunki değişir. Aradan aday listesi değişse de yineleme kayıttaki listeyi yollar | Türetilmiş GUID yerine rastgele üret; ayrıca yinelemede adayları yeniden hesapla |
   | Ek-3 Yarıda kalan gönderim | HCM dört noktada durdurulur: niyetten sonra, numaradan sonra, motor açtıktan sonra, kesinleştirme yazılırken. Her birinde taslak kilitli, düğme ve arka plan ayrı koşularda doğru sona varır; iş en çok bir, numara tek; motor açıldıktan sonra durunca arka plan bitirir, numara **dolu ve aynıdır**. Numara yazılamazsa motor çağrısı 0; numarasız istek `PendingApproval` olmaz. Motor 504 verip işi açmış olabilir: ikinci iş açılmaz. **504 ve açık iş, sonra yinelemede 403:** `Draft` ve iz; sonraki gönderim eski işi kapatır, açık iş bir. Yinelemede `WORKFLOW_NO_ELIGIBLE_APPROVER`: `Draft`, iz yok, sonraki gönderim geçer. **Dördüncü dakikada yineleme, altıncı dakikada hâlâ `Submitting`** | Dış çağrıyı niyet işleminden önceye al; ayrıca 504'ü kesin ret say; ayrıca kesinleştirmede `SubmissionNo` koşulunu kaldır; ayrıca ara yazmayı kaldır; ayrıca yinelemedeki rette izi yazma; ayrıca `WORKFLOW_NO_ELIGIBLE_APPROVER`'da izi yaz; ayrıca yinelemede zamanı güncelleme |
   | Ek-4 Onaylayanı olmayan şirket | Aday listesi boş; yalnız gönderen; yalnız konu kişi; yalnız e-postası okunamayan kişi: 409 `HCM_NO_APPROVER`, neden yazılı, niyet, numara ve motor çağrısı 0, denetimde tek `Failed`. Kimlik servisi yanıtsız: 503, "aday yok" değil. Motorun kendi "kimse yok" reddi: `Draft` ve neden; kalıcı 409'da iki çıkış da ölçülür. 101 aday: kesilmeden `HCM_TOO_MANY_APPROVERS`, yedi dilde metin ekranda. 101'den gönderen çıkınca 100: geçer. 422 çok kişi: aynı kod; 422 bilinmeyen izin: 503. 120 kişinin e-postası parça parça sorulur, bir parça 503 ise sonuç 503 | Boş listeyle gönder; ayrıca kimlik servisi hatasını boş liste say; ayrıca listeyi 100'de kes; ayrıca sayıyı çıkarmadan önce ölç; ayrıca 422'yi boş liste say |
   | Ek-5 Numara servisi cevapsız | Zaman aşımı, bağlantı hatası, 429, 503, bozuk gövde, kodsuz 200: motor çağrısı 0, `Submitting`, düzenleme 409, en çok üç deneme ve tek anahtar; 401'de tek deneme ve uyarı; 413'te beklemeden `Draft`. Servis dönünce düğme aynı numarayla bitirir. Dönmezse beş dakikada `Draft`; sonra gönderim geçer | Numara gelmeden motoru çağır; ayrıca kodsuz 200'ü başarı say; ayrıca her denemede yeni anahtar üret |
   | Ek-6 Kiracı | B kiracısında **aynı** `OwnerUserId`, aynı e-posta, aynı `PositionId` ve ara durumda bir istek: A'nın gönderme, geri çekme ve iptal çağrısı B taslağında 404; arka plan iki kiracıyı birlikte işler, her çağrı kendi kiracısının belirtecini taşır, sonuç karışmaz; B'nin istihdamı A'nın pozisyonunu doldurmaz | Belirteç önbelleği anahtarından kiracıyı çıkar; ayrıca sorgudan süzgeci çıkar; ayrıca arka planda kapsamı ilk kayıttan bir kez al |
   | Ek-7 Eşzamanlılık | Geri çekme ile yineleme, süreç sahibinin iptali ile sahibin yinelemesi, düğme ile arka plan, iki arka plan kopyası: 500 yok, tek geçmiş, tek kesinleşme satırı | Sürüm denetimini kaldır |
   | Ek-8 Ekran | `hcm-employee-*.test.js`: düğme `submit` yokken çizilmez; ara durum "gönderildi" demez; gerekçe adrese ve `localStorage`'a yazılmaz; `read-tenant-wide` yoksa form ve düğme yok; vekillerde belirteç denetimi | Ara durumda "gönderildi" yaz; ayrıca görünüm kapısından `read-tenant-wide` koşulunu kaldır; ayrıca bir vekilden özniteliği kaldır |
8. LocalSeed **[DL-1]**: her ara durumda birer istek (`Submitting`, `PendingApproval`, `Withdrawing`), `UnconfirmedSubmissionNo` taşıyan taslak ve sahibi başka kullanıcı olan takılı istek. Kişi adları uydurmadır. Bu kayıtların motorda karşılığı yoktur; bunu araç çıktısı da söyler.
9. Kabul kanıtı (E5). Senin payın süreç içi uç hattı, geçici çoğaltma kümesi, sahte sunucular ve vitest. Gerçek motor, gerçek kimlik ve kayıt kodu servisiyle uçtan uca tur CT'nindir ve Ö-1, Ö-2, Ö-3 gelmeden yapılamaz. O tur için sıralı çağrı listesini, beklenen yanıtı ve motorda okunacak kayıtları yaz. "PASS" kapanış değildir.

YAPMA:
- Güvenlik: main'e dokunma, push/PR yok, `git add -A` yok, canlı/servis yok, sır okuma yok (`.env`, `appsettings.Development.local.json`, usersecrets, `~/.ssh`, `~/.config`); başka modül dosyası gerekirse DUR.
- `services/Diten.Platform/**` ve `services/Diten.AuthService/**` değişmez; şablon ve İK girdisi dahil. FU06 kodunu öteki depodan kopyalama.
- `platform.workflow.instances.start` iznini isteme; motorun genel başlatma ve iptal uçlarını, Gateway'i ve servis kimliğiyle iptali kullanma. A-17 gelmeden HCM'de geçici çözüm yazma.
- Kayıt kodunu HCM'de üretme, yedek sayaç ya da numarasız gönderim yok.
- Ayar dosyasına sır, anahtar ya da gerçek adres yazma; yalnız ayar adı ve boş değer. Eksik ayarları raporda listele.
- Kapsam dışı: onay sayfası ve karar işletme (DL-5), hatırlatma, süre aşımı, vekâlet, bildirim, sistem kullanıcısı alanı, yeni izin anahtarı.
- Ortak betik, ortak kabuk ve taban dosyası değişmez. `SharedResource` ve `PageHelp*` dosyalarına yalnız ekle, sırala ya da biçimle değiştirme.
- Testi yeşile çevirmek için kuralı, sahte sunucunun ret kuralını ya da beklenen değeri gevşetme. Süreyi `Thread.Sleep` ile bekleme, saat enjekte edilir. Kod yorumuna belge yolu yazma.

DOĞRULA:
1. `dotnet build services/Diten.HcmService/Diten.HcmService.sln -m:2` — 0 hata.
2. `dotnet test services/Diten.HcmService/tests/Diten.HcmService.Application.Tests/Diten.HcmService.Application.Tests.csproj -m:2 --logger "trx;LogFileName=hcm.trx"` — geçen, kalan, atlanan. Yarış testleri (Ek-7) ayrıca art arda on kez, hepsi yeşil.
3. Mimari takım ve `python3 scripts/known_failures.py check <trx> --suite TenantArchitecture.ArchitectureTests` — g adımından sonra ve sonda, çıkış 0.
4. `python3 .antigravity/scripts/verify_datatable_page.py . --area HCM --module Employees --api-profile proxy --format gaps --reference compact` — DL-3 tesliminin sonucuyla aynı **[DL-3]**.
5. `frontend/Diten.Web`: bir kez `dotnet build -m:2`; vitest'in **tamamı** bir kez, sonda; arada yalnız ilgili dosyalar.
6. Yedi dil dosyasında anahtar kümeleri eşit, değer boş değil, İngilizceyle aynı kalan değer gerekçeli.
7. `grep -rn "GatewayWorkflowStartClient\|HCM_SUBMIT_NOT_ENABLED\|workflow/instances" services/Diten.HcmService/src --include='*.cs'` — sonuç yok (çıkış 1).
8. `git diff --name-only` Expected HEAD'e göre: her dosya izinli yollarda. `git status --short` boş.

Durma koşulları:
- Paketin sürüm 7'si onaylı değil ya da M-1'in metni bu metindekinden farklı.
- HEAD, dal, worktree ya da paket sha256'sı farklı; ağaç kirli; önceki üç dilimin bıraktığı sözleşme bu metnin varsaydığından farklı.
- İzinli yollar dışında bir dosya gerekiyor: dokunma; modül, dosya, sorun, neden şimdi, risk, seçenekler ve öneri ile yaz.
- Ö-1, Ö-2 ya da Ö-3 teslim edildi ama sözleşmesi sahte sunucununkinden farklı: farkı yaz, tahminle uydurma.
- Kısıtlı motor, kişi verisi taşımadan başlatmaya ya da iptale izin vermiyor.
- Alan, izin anahtarı, olay ya da hata kodu uydurmak gerekiyor; iki paket cümlesi çelişiyor (CT okuması yazılanlar dışında).
- Bir sabotaj kırmızıya dönmüyor ya da aynı test iki düzeltmeden sonra kırmızı; bir yarış testi ara sıra kırmızı.
- Sır, canlı veri, ağ ya da çalışan servis gerekiyor.
Durunca: işi derlenir hâlde commit et, engeli ve tek önerini yaz, bekle.

Rapor formatı:
1. Sonuç: PASS, KISMEN ya da DUR; tek cümle neden. Çalışan model.
2. Dal, commit listesi (sha, konu).
3. AC tablosu (on bir madde, sekiz Ek): test adı, yeşil, sabotaj, kırmızının ilk satırı, geri alınmış yeşil; her satırda "taklitle yeşil" ya da "gerçek uçta ölçüldü".
4. Her ön koşul için: geldi mi, hangi koşu yalnız taklitle ölçüldü, sahte sunucunun varsaydığı ama teslim edilmemiş her kural.
5. Ö-1e'nin iki satırı, hazır: `product-identity-templates.json` şablonu (kod, altı neden kodu, kısıtlı işareti, `catalogVersion`) ve `TrustedWorkflowStartAuthorization:Entries` girdisi (nesne türü, şablon kodu, izin). Canlı ayar için gereken adlar ayrı, değersiz.
6. Motora giden tek bir başlatma ve iptal gövdesi, yapay değerlerle; başlık **adları**.
7. Komutlar: çıkış kodu, sayılar, süre, `uptime`. Başlangıç, bitiş, adım süreleri; 7–10 saatle fark.
8. CT'nin E5 turu için sıralı liste; ortamda gereken ayar adları (değersiz); uygulanan CT okumaları; paketle çelişen gerçekler; açık riskler: taslak sözleşmelerin değişmesi, 100 aday sınırı, sahibi ayrılmış ve görevi açık istek, süreç sahibinin iptalinden sonra motorda açık kalan iş. Gateway'in hatalı yanıtta sorgulu adresi günlüğe yazması kapsam dışıdır, ayrı izin ister. Ölçülmeyen şey "ölçülmedi" diye yazılır.
