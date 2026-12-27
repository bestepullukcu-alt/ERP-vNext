@[.antigravity/agents/testing-agent.md]
WP: WP-0230-DL12-ACL-NEG-01-R2 · Prompt WP-0230-DL12-ACL-NEG-01-R2 v1.1
Repository: C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-git · Branch: feature/pvg/mod-0230-acl-neg-r2-g2-01 · Expected HEAD: 02ea69de4fe487b500f5054a3091ddfeff497abf · Worktree: C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-01/ERP-vNext-git
Risk: HIGH · §9.1 sinyalleri: sözleşme, uyum
Görev sınıfı: ürün · Paket: execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
İzinli yollar: services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs
Korunan yollar: .antigravity/**, AGENTS.md, execution/**, docs/**, gateway/**, frontend/**, tests/**, .github/**, services/Diten.PvgService/src/**, services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs
Kapsanan dilim: DL-12
Task Source Row (exact text): WP-0230-DL12-ACL-NEG-01-R2	neden: kod — MOD-0230 DL-12 AC45 dış observer yalnız iki Owned PID araması; aynı tam snapshot/sıra/kimlik ve sekiz bağımsız RED/restore GREEN, iki eski STOP korunur	MOD-0230	READY	PVG CT	WP-0230-DL12-ACL-NEG-01,WP-0230-DL12-ACL-NEG-01-R1,WP-0230-DL12-PREP-WIN	-	2026-11-30	docs/records/audits/2026-11/pvg-acl-neg-r2-01/G2-DOR-READY-01.md	-
Agent Lane ID: PVG-ACL-NEG-R2-01
Agent Lane Type: DEV
Target Agent / Entry Point: testing-agent
Model · Effort (istenen): gpt-6.2-astra · high
Model · Effort (kullanılan): unknown unless actual setting is measurable
Profile: B · Build Lane: LOCAL Windows, eight sequential scratch cases, single native/test writer
Depends On: WP-0230-DL12-ACL-NEG-01, WP-0230-DL12-ACL-NEG-01-R1, WP-0230-DL12-PREP-WIN
Operational condition: frozen author F/common GREEN is the satisfied technical input. Original NEG01 and R1 are mandatory historical lineage. R1 remains REWORK with zero valid pairs.
Parallel-Safe With: read-only lanes only. One source/runtime writer. Maximum two concurrent worker lanes including the independent reviewer.
Integration Order: authorF normalGREEN → independent8RED/restoreGREEN → separate readonly E2 appraisal → Root delivery integration. No early F product merge into deliveryR.
Base Stack: ordinary portableSDK8/offline cache/genuine Windows profiles; no SCE MacT3/MILESTONE or S86 Collect protocol
Testing-agent §17.4: existing AC-45 three named harness/ACL flows; project services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj. No handler/data-rule/persistence/testcase writing. Existing tenant/soft-delete/real Mongo regression bound to commonF full456/exact35.

R2 v1.1 güncel teknik hazırlık kaydı. Root CT d2b095f2fc3cfb514d5aa84eb582da407fae839a üzerinde execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv içindeki yukarıdaki exact satır READY ve DoR kaydı docs/records/audits/2026-11/pvg-acl-neg-r2-01/G2-DOR-READY-01.md@d2b095f2fc3cfb514d5aa84eb582da407fae839a. Aşağıdaki 44 keşif kararı, Root CT 0d6a42e3933be4219c4e2fbef56419bbd054c913 üzerindeki keşfin tarihsel BLOCKED durumunu aktarır; rapor, kararlar ve G2-SOURCE-AND-INPUTS-CT-01.md f30943c4abaac6b18cb62431842d82a2601f3953 commit’inde kaydedildi. v1.0 HIGH bulguları kendi sürümüne aittir. Bu READY kaydından sonra exact final prompt için bağımsız HIGH, normal registered PQG actual0 ve dispatch gerekir. PREPARATION GO ile MEASUREMENT GO ayrıca verilir. Bu kayıtta bu kapılar veya GO’lar gerçekleşmiş sayılmaz.

Önce oku (sırayla, G2’deki gerçek yollar):
1. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md
2. execution/domains/pharmacovigilance/domain-config.md
3. AGENTS.md
4. .antigravity/agents/testing-agent.md
5. docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md
6. docs/records/decisions/2026-11/pvg-mod0230-rev23-codex-review-selection-01.md
7. docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/PLAN.md
8. docs/roadmap/plans/pvg-mod0230-rev22-acceptance-revalidation-01/SOURCES.json
9. docs/records/audits/2026-11/pvg-acl-neg-01/README.md
10. docs/records/audits/2026-11/pvg-acl-neg-01/DOR.md
11. docs/records/audits/2026-11/pvg-acl-neg-01/DISCOVERY-DECISIONS.md
12. docs/records/audits/2026-11/pvg-acl-neg-01/discovery-report.txt
13. docs/records/audits/2026-11/pvg-acl-neg-01/F-G-BINDING.md
14. docs/records/audits/2026-11/pvg-acl-neg-01/CASE-SPEC.json
15. docs/records/audits/2026-11/pvg-acl-neg-01/AUTHOR-INPUT-PINS.json
16. docs/records/audits/2026-11/pvg-acl-neg-01/AUTHOR-HANDOFF-03.md
17. docs/records/reviews/MOD-0230/2026-11-27-acl-r1-source-review-02.md
18. docs/records/reviews/MOD-0230/2026-11-27-acl-r1-normal-green-review-01.md
19. execution/domains/pharmacovigilance/work-packs/CT-QUEUE.tsv
20. execution/approvals/approvals.tsv
21. execution/approvals/reviews.tsv
22. docs/records/audits/2026-11/pvg-acl-source-transition-01/PREPARATION-RAW.zip
23. docs/records/audits/2026-11/pvg-acl-source-transition-01/PREPARATION-SOURCE-MANIFEST.json
24. .antigravity/rules/multi-tenancy.md
25. .antigravity/rules/security-jwt.md
26. .antigravity/rules/git-safety.md
27. .antigravity/rules/code-style.md
28. .antigravity/rules/docs-organization.md
29. .antigravity/rules/cross-module-change-consent.md
30. .antigravity/rules/configuration-safety.md
31. .antigravity/rules/logging-observability.md
32. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs
33. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs
34. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs
35. services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj
36. scripts/known_failures.py
37. tests/known-failures.tsv
38. tests/known-failures-items.json
39. .github/workflows/service-tests.yml
40. scripts/ct_queue.py
41. scripts/prompt_gate.py
42. execution/delivery/ct-queue-registry.tsv
43. execution/delivery/ct-sop7-transitions.tsv
44. execution/delivery/ct-queue-states.tsv
45. docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/README.md
46. docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/PROPOSAL.md
47. docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/ADDENDUM-01.md
48. docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/INDEPENDENT-REVIEW.md
49. docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-codex-02.md
50. docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-blind-codex-01.md
51. scripts/acceptance_record.py
52. scripts/pack_approval.py
53. scripts/run_record.py
54. scripts/status_report.py
55. scripts/status_report_v2.py
56. .antigravity/scripts/verify_module_id.py
57. docs/guides/operations/control-tower-sop.md
58. docs/guides/operations/control-tower-operating-card.md
59. .antigravity/AGENTS-REFERENCE.md
60. docs/guides/operations/review-request-template.md
61. docs/records/decisions/2026-10/ct-operating-model-owner-decisions-01.md
62. docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R2-G2-REVIEW-CONTEXT-01.zip

Normal HIGH inceleme sınırı (SOP §20.2). İnceleyen yalnız bu exact prompt ve normal pack çıktısının seçtiği Git bloblarının tam baytlarını alır. Otorite ve yüzeyler aynı normal kaynağa dahildir. ZIP dosyaları ikili bayt olarak okunur. docs/records/audits/2026-11/pvg-acl-neg-01/ACL-NEG-R2-G2-REVIEW-CONTEXT-01.zip 2889858 B / SHA256 acc1449d347ed58787a55331b2a1cf28fa49cc35c2b3857939ff1e913c7b415b, Git blob 68a432c2b509901c12a890057853addcb4ab2507. İç MANIFEST.json alanları 61 doğrudan kaynak, 80 özgün öncül rol, 607 içerik nesnesi, 546 fiziksel RAW/kanonik eşleme, 11 farkın kökenleri ve yedi tarihsel alanın yeniden kurulma tarifini verir. Her rol için manifestin storage alanını izle: teslim edilen özgün arşiv üyesinin veya aynı normal paketteki doğrudan Git blobunun baytlarından uzunluğu ve hash’i doğrula; manifestte belgelenen dönüşümü uygula ve yol/ref/üye kökenini eşleştir. Tarihsel disk yolları ve commit referansları köken etiketleridir. HIGH için bu dış konumlara erişim veya ayrıca asıl dosya arama gerekmez. G2 ZIP'in imgesi dahil hiçbir programı çalıştırma. Önceki PREPARATION-RAW.zip ikili SHA256 439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5.
P1 plan/inceleme/proof/Root 171-bağ denetimi ve karar kaydını, P2 ilk observer hatasının 5776 B özgününü (48f24d143e64f86188eb01bf7f92b1743124c9873bf436674799e24e9b919c50), P3 v1.0 HIGH ile CT kararının tam metinlerini (b40362e925264295a87a565c7a0deb5b3de160a6332361b911173ada37a38104 / 86bc4d56fe4368d7d6f92f36b64e7e31762029a2c4c1938763eb5fc24e3e9a94) manifestten oku. Zorunlu öncül yalnız konum veya hash olarak bulunuyorsa engel bildir. Tarihsel author manifesti ve 81 dosyalı indeksin bağımsız paketlenmemiş yan referansları yeni HIGH’ın zorunlu ek listesi değildir. İndeks tüm tarihsel hamların burada yeniden denetlendiği anlamına gelmez. Tarihli Root DoR, queue ve ortam beyanlarının kaynağı belirtildiği andır. dondurulmuş G kuyruğu ve G2'deki aynı kuyruk, güncel Root kaydının yerine geçmez.
Owner ve yetki. Doğrudan kararda kabul edilen belgenin aynısını karşılaştır: docs/roadmap/plans/pvg-mod0230-acl-restore-source-transition-2026-11-26/ altındaki README.md SHA256 92d3083bf11d46b17f396ac4f2979927c3e2c2a213bf2aca0102fe1b2377efd3; PROPOSAL.md SHA256 8efaf7ef5d0d1b5ff26e83abec181a3aef46398127e1c50abb4f1c1134eb608b; ADDENDUM-01.md SHA256 02cab0f2c366e513b23c44507c208e4c9a13a1f3acedc97a3d98ffd3027d4868 birlikte benimsenmiştir. İki açıklıkta ekin kesin ifadesi esas alınır. Bağımsız inceleme 1a82bada8051bee7f59b218ed5534bcf2c2f88d562e3f39316131362293c9eee yalnız sunuma UYGUN; Root'un beş bağlantı ve dört kopya sadakat denetimi 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862. Hazırlık belgelerinin “onay bekliyor” ifadeleri kendi yazıldıkları zamanı gösterir; dosyalar geriye dönük değiştirilmez, bu doğrudan sonraki karar ile bağlanır. Rev23'ün her iki formal incelemesini, reviews/approvals satırlarını ve dayanak ready-for-dev/approved pack gövdesini eşleştir. Sunum incelemesi ve ZIP'teki sadakat 8d49a78d673a0e45b3d0135c7d26f118f885e2fa38b65b3656585b40d9e53862 yalnız tarihsel sunumun kanıtlarıdır. Kuyruk/approval strict okuyucuları, acceptance_record.py, pack_approval.py ile listelenen run_record/status_report/status_report_v2 ve kimlik denetimi kaynaklarını salt okunur incele. Eski altı ACCEPTED satırının sürüm bağlama kusuru korunur. Bu WP mevcut owner dar kapsamına ve approved rev23'e bağlıdır. Yeni modül/ürün milestone, formal ModulePack revizyonu, S-94 inceleme arşivi veya SOP muafiyeti açılmaz.
Normal otorite bayt bağları. execution/domains/pharmacovigilance/module-packs/MOD-0230-case-intake-triage.md SHA256 0fe3f57a827ea2977a170b6b98865536b70ea221e9975f760bb669a891c09bb9 · docs/records/decisions/2026-11/pvg-mod0230-acl-source-transition-owner-approval-01.md SHA256 3af4cf4d6ddde6d24c731aaaae19d31d2e5d1f191609f000c4f7b34fa328fb27 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-codex-02.md SHA256 9d219f4c54a8f963415544ccb1bdd87980f37803398ef2472212af34d763aa03 · docs/records/reviews/MOD-0230/2026-11-27-rev23-formal-blind-codex-01.md SHA256 84bb39d7cf667b3d67199787854f5ea3d30ef04fb58db9701564a94a6aa149ee.

Sözleşme yüzeyleri:
- API: N/A — no application endpoint/DTO/host/store/config changes; only the external test observer protocol changes.
- İzin: N/A — no JWT/RBAC/tenant/seed/grant changes; ACL only private currentSID fixture.
- Test: «public void Configuration_scan_fails_closed_on_inaccessible_directory()» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:1850)
- Sabotaj: «"PVG_ACL_CONTROL_FLAGS_DIRECTION");» (services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs:2013)

Keşif: inceleme gerekli · rapor docs/records/audits/2026-11/pvg-acl-neg-r2-01/G2-DISCOVERY-REPORT-01.txt@f30943c4abaac6b18cb62431842d82a2601f3953 · sha256 db3356409868a2dde0fbd8dadd7ef0cf3883d460803f34f2e881473e253c00fc
Kanonik UTF8/LF 71185 B / SHA256 51b94130b415bbd9c8fd315b6f631eaab480b26310e0ddbc80300ba45c1cc23e. Resmî keşif çıkışı 3, check-report 0. 573 kapsam ref’i ve 587 yerel ref, 44 bulgu ve dört eksik. Uzak ref güncelliği, commit edilmemiş veya başka makinedeki/kayıtsız işler ve araçça okunmayan pack kapsamları kısmi. Tam kararlar aşağıda Root kaydından aynen alınmıştır. Raporun ve güncel Root kuyruğunun gerçek commit bağını sonraki normal kapı denetler.

Keşif kararı 1: parent — Blueprint_Data mevcut canonical MOD-0230 Case Intake & Triage / Safety Cases kimliğini doğrular; yeni MOD/FU kimliği gerekmez.
Keşif kararı 2: parent — Registry aynı MOD-0230 ready-for-dev kimliğidir; yeni alias/mükerrer kayıt önerilmez.
Keşif kararı 3: parent — 513 yerel ref aynı canonical MOD-0230 pack yolunu taşır; dört tarihsel künye yeni kimlik/onay/sahip değildir. Gerçek G pack0fe3 ready-for-dev/approved ayrıca okunur; kişi uydurulmaz.
Keşif kararı 4: yeni — Yalnız konu dışı HR route/ad benzerliği5063; bu PVG düzeltmesine parent/FU/child bağı kanıtlanmadı. Buradaki yeni sınıfı ayrı konu demektir; yeni HR/PVG modülü,ID,scope veya sahiplik önerilmez.
Keşif kararı 5: parent — Mevcut PVG5011 route ailesi MOD-0230 bağlamıdır; R2 Gateway/route edit kapsamı açmaz.
Keşif kararı 6: parent — Mevcut MOD-0230 ilk keşif kaydıdır; yeni talep aynı kimlikte sınırlı düzeltmedir, eski inspection işi yeniden yaratılmaz.
Keşif kararı 7: parent — Mevcut uygulama/eksik durum incelemesi aynı MOD-0230 bağlamıdır; geçmiş inspected kaydı yeni kod veya runtime yetkisi değildir.
Keşif kararı 8: parent — Operasyonel runtime için açık sahip kararı ayrı kalır; NEG R2 yalnız dış ölçüm altyapısıdır; operasyon kararını kapatmaz.
Keşif kararı 9: child — Kayıt sürümü/eşzamanlılık INTEGRATED alt teslimidir; store/sürüm davranışı R2 dışında korunur.
Keşif kararı 10: child — Alım alanlarının INTEGRATED alt teslimi korunur; yeni alan/DTO veya ürün davranışı eklenmez.
Keşif kararı 11: child — Eski host/configuration işi SUPERSEDED kalır; mevcut ardılları varken eski kimlik yeniden dağıtılmaz.
Keşif kararı 12: child — Gateway ACCEPTED işi terminal kalır; R2 Gateway/ocelot değiştirmez, yeni kaynak için eski kabul kanıtı üretmiş sayılmaz.
Keşif kararı 13: child — Host startup/readiness ACCEPTED kaydı korunur; R2 host veya bağımlılık ret davranışını değiştirmez.
Keşif kararı 14: child — Configuration scan ACCEPTED kaydı korunur; Windows restore gövdesi frozen F kaynağıdır; yalnız CASE-SPEC geçici kusurları ölçülür, scanner ürünü değişmez.
Keşif kararı 15: child — Yetkisiz API ret alt teslimi INTEGRATED; endpoint/yetki doğrulaması R2 dışında kalır.
Keşif kararı 16: child — Boş ASPNETCORE_ENVIRONMENT host davranışı ACCEPTED korunur; R2 hostu değiştirmez veya eski sonucu yeniden etiketlemez.
Keşif kararı 17: child — İzin anahtarı INTEGRATED baseline; izin/seed/grant yazımı Windows düzeltmesine dahil değildir.
Keşif kararı 18: child — Operational approval-reference ACCEPTED terminal kalır; eski onay/ref sonucu yeni runtime GO değildir.
Keşif kararı 19: child — JWT/kiracı servis sınırı INTEGRATED alt iştir; full API regresyonu korunur, tenant/auth kaynağına yazılmaz.
Keşif kararı 20: child — Ekran temeli INTEGRATED alt iştir; view/layout/menu/frontend R2 dışındadır.
Keşif kararı 21: child — Options ACCEPTED korunur; options/tenant/E4 ve S86 ardıl kanıtı ayrı, bu test düzeltmesi kabul yerine geçmez.
Keşif kararı 22: child — Eski alan-girdi teslimi REWORK kalır; mevcut R1 ardılı bulunduğundan eski kimlik yeniden dağıtılmaz.
Keşif kararı 23: child — Alan/DTO-köprü düzeltmesinin INTEGRATED ardılı korunur; ACL R2 aynı iş değildir.
Keşif kararı 24: child — Form doğrulama INTEGRATED alt işi korunur; Windows ACL düzeltmesi form kapsamına yayılmaz.
Keşif kararı 25: child — Eski kalıcı depo işi REWORK kalır; mevcut INTEGRATED R1 ardılı varken eski kimlik yeniden açılmaz.
Keşif kararı 26: child — Kalıcı depo INTEGRATED ardılı baseline;35Mongo regresyonu store ürünü edit yetkisi değildir.
Keşif kararı 27: child — Kapalı katalog INTEGRATED işi korunur; R2 catalog/manifest/menu/operasyonel açılışı değiştirmez.
Keşif kararı 28: child — Triyaj bağlama INTEGRATED alt iştir; endpoint/field-policy davranışı R2 dışında korunur.
Keşif kararı 29: parent — DL-12 parent IN_PROGRESS ve requiredE4 korunur. Yeni NEG yalnız AC45 teknik hazırlık ölçümüdür; parent ACCEPTED/Done veya live kullanım izni değildir.
Keşif kararı 30: parent — Asıl WP-0230-DL12-PREP-WIN INTEGRATED kaynak bağıdır ve yeni NEG normal depends_on lineage kaynağı seçilmiştir. Ayrı operational input authorR1 frozenF/normalGREEN teslimidir; asıl iş yeniden dağıtılmaz.
Keşif kararı 31: child — Web hazırlığı INTEGRATED ayrı alt iştir; alias/Node/CI işi Windows düzeltmesine taşınmaz.
Keşif kararı 32: child — Backend/API feature INTEGRATED alt işi korunur; R2 handler/store/field-policy yazımı değildir.
Keşif kararı 33: child — Yedi dil resource alt işi INTEGRATED; R2 resx/SharedResource veya metin kapsamı açmaz.
Keşif kararı 34: child — Lossless Edit feature INTEGRATED korunur; Windows test düzeltmesi frontend yeniden uygulaması değildir.
Keşif kararı 35: child — Rev22 PageCode/view INTEGRATED işi ayrı kalır; R2 view/CI/yardım metni veya yeni workflow değiştirmez.
Keşif kararı 36: child — İlk producer işi REWORK tarihçedir; NEG R2 dış ölçüm altyapısı, bu eski producer kimliğinin yeniden dağıtımı değildir.
Keşif kararı 37: child — Eski producer R1 REWORK kaydı yeni PREP-WIN-R1 ile karıştırılmaz; PS1 uygulaması bu görevde yoktur.
Keşif kararı 38: child — Producer R2 REWORK ve eski source/RED/runtime hamları korunur; eski alt ölçümler yeni M′/P′ sonucu değildir.
Keşif kararı 39: child — Producer R3 REWORK/SDK-env başarısızlıkları tarihsel kalır; ordinary test ortamına private-profile Collect reçetesi kopyalanmaz.
Keşif kararı 40: child — Producer R4 BLOCKED korunur; dış test düzeltmesi otomatik R5/producer ACCEPTED üretmez; sonraki üç literal işi ayrı normal görevdir.
Keşif kararı 41: child — G physicalqueue PREP-WIN-R1 IN_PROGRESS snapshotıdır; frozen authorF normal hedef1/full456/exact35GREEN vardır. Root authorR1 aynıdurumda ve independent8 kapanışı bekler; yeniden author kod işi başlatılmaz.
Keşif kararı 42: child — Asıl NEG01 SUPERSEDED, ilk STOP/0geçerliçift korunur; eski failed scratch/out/mutant ve tüketilmiş GO yeniden kullanılmaz. Bu kimlik R2 depends_on içinde tarihsel asıl iş bağıdır, başarılı teknik sonuç değildir.
Keşif kararı 43: child — Önceki NEG R1 REWORK, SOURCE04 statik UYGUN sonrasında gerçek NEG01 GetProcessById21668 hatası/observer98-driver98-test1 ile STOP/0geçerliçift korunur. Yeni R2 bu terminal işi yeniden açmaz; eski kaynak/ham/yol/GO değişmez.
Keşif kararı 44: parent — Mevcut MOD-0230 DL-12 AC45 NEG R2 BLOCKED, eski v1.0 HIGH3engel/3diğer kendi sürümünde korunur. Gerçek G2 tek inert ZIP ve yeni8girdi ayrı bağımsızUYGUN; sonraki correctedv1.1/normalN/DoR/fullHIGH/registeredPQG ve ayrısource/measurementGO aynı ikiPIDlookup ve mekanikmetadata kapsamındadır. Yeni modül/9.hedef/ürün/yayın onayı değildir.

NE: AC-45 için SOURCE04 dış observer’ındaki iki sayısal PID aramasının aynı aday ve tanı dizilerini üretmesi şartıyla dar veri işleme değişikliğini hazırlamak. Ayrı ölçüm kararı çıkarsa mevcut CASE-SPEC’teki sekiz Windows RED/geri-yükleme GREEN çiftini ölçmek. Ürün/test iskeleti, assertion, classifier ve üreticiler kapsam dışında kalır.

NEDEN: İlk NEG01’in observer98/driver98/test1 sonucunda geçerli çift 0/8. R1 NEG01 testhost PID21668 için tam CIM satırını gördü ve ilk native edinim GetProcessById sırasında durdu. R1 observer98/driver98/test1 ve 0/8 ile REWORK. R1 seq8 sorgusu 101,4139 ms, sorgu bitişinden edinim bağlamına 213,2448 ms ve son owned-refresh bağlamından parent bağlamına 181,5901 ms. Kaynak tekil lookup sürelerini, provider ordinalini ve testhost native çıkışını ölçmedi. Plan süre kazanımı, aynı hatanın tekrarı veya başarılı canlı edinim taahhüdü içermez. Eski iki ilk scratch, mutant, bütün ham çıktılar ve tüketilmiş kararlar salt okunur tarihçedir.

Konumlar. V=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d, E=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01, deliveryR=C:/Users/epenc/.codex/worktrees/pvg-ct-handoff/ERP-vNext-git, authorW=C:/Users/epenc/.codex/worktrees/pvg-acl-win-r1/ERP-vNext-git, auxG=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-base/ERP-vNext-git, Oold=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01, O1=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r1, auxG2=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-g2-base-01/ERP-vNext-git, O2=C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2, failed-original=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-01/ERP-vNext-git, failed-R1=C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r1-01/ERP-vNext-git. Oold, O1 ve iki failed scratch salt okunur tarihçedir. Matrisin gerçek argv/cwd/path listeleri uygulanır.

NASIL:
1. R2 READY/DoR, exact prompt, bağımsız geçmişsiz tam HIGH, normal registry/require_decision/in-force/PQG ve uygun kontrol kanıtı Root tarafından kaydedilir. Bu gerçek promptun ve matrisin hash’lerine bağlı ayrı PREPARATION GO sonrasında işçi yalnız C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2 içinde dış kaynak hazırlayabilir. Bu aşamada scratch mutasyonu, SDK, test, observer edinimi, trafik/olay yakalama, classifier veya çalışma zamanı yapılmaz. Root normal kuyruk geçişlerini kaydeder.

2. HIGH, öncül F/G kaynak ve kanıt baytlarından F/G2 kontratını denetler. G2-sonrası işçilerin gerçekten hazır olduğu veya gelecekte aynı kalacağı, statik HIGH’ın ölçüm iddiası değildir. İşçi görevi başlatılmadan önce Root gerçek DoR/registered queue/owner/in-force durumunu denetler. Ayrı hazırlık ve ayrı ölçüm aşamalarında kendi gerçek çalışma zamanı, kaynak, dosya, cache, ortam ve çıktı tazeliği doğrulanır; uyumsuzlukta STOP. Önceki R1/NEG01 yetkileri tüketilmiştir.
3. Product F=c97efc9b3683f90dfa09650f9be875deb9b26cfc, parent B=a08c2bd49a822c931379eea43a0de62b6e5d1371, tree 88fb49d2a5b1d43ff39d2f9eeb7c36b8b8a91791; tarihsel G=c7d550e0d70c790dec042a941f66d596200f302c, tree e360f5650a86307890f7473f3cc092ff4c684409. G2=02ea69de4fe487b500f5054a3091ddfeff497abf, parent G, tree 50ed764a87b26d0780215040babde1196be3d9a6. Host RAW 8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528 / LF c0c390562b18cf759ac3141e6fa873743f2db20abeeac373f4801f31fe366c65 / Git e3e9f4b08dd6f6e7397ce55e14a454ef5121a93d. Tarihsel F→G 11 fark aynı kalır; G→G2 yalnız mevcut audit dizinine ordinary 100644 carrier ekler. Manifestteki Git G NUL vektörü ve 11 fark ön-imgelerinden F ve G ağaçlarını hesapla. Gerçek ZIP blobunu sıraya ve moduna göre ekle, alt ağaçları Git tree kurallarıyla yeniden hashle. G2 ağacını aşağıdaki commit gövdesine ve Expected HEAD'e bağla (commit nesnesi için Git header, gövde ve eksiksiz LF kullan). F→G2 fark 12, tamamlayıcı 27149 yol/mod/tür/OID aynı. 321 kararın tamamı (302 MD +19 diğer), seçiciler 59/59/302/5/10/8/6, 8 proje/16 kenar/0 açık Import, 149 proje alt ağacı dosyası ve sekiz sabit girdi ile 546 RAW/kanonik birleşimi bağımsız kontrol et. Ana Host taraması docs/records'u dışlar; karar MD yürüyüşü yalnız decisions altında başlar. Ayrı boundary tarayıcısının ad/uzantı/konum koşulları ve gerçek proje kökleri audit ZIP'ini okumaz. Tam GREEN yalnız F koşusudur.
G2 Git commit gövdesinin kayıpsız RFC4648 Base64 gösterimi (274 B, SHA256 bf7b7aabac838f2cd67843b4c67c8b330bac5fa9eee7d5fb475c2fd813401f60):
dHJlZSA1MGVkNzY0YTg3YjI2ZDA3ODAyMTUwNDBiYWJkZTExOTZiZTNkOWE2CnBhcmVudCBjN2Q1NTBlMGQ3MGM3OTBkZWMwNDJhOTQxZjY2ZDU5NjIwMGYzMDJjCmF1dGhvciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MDQxOTE4ICswNDAwCmNvbW1pdHRlciBFbGlrUGVuY28gPGUucGVuY2l5ZXZAZ3JhbmRtZWRpY2FsLmV1PiAxNzk2MDQxOTE4ICswNDAwCgpkb2NzKHB2Zyk6IGFkZCBib3VuZGVkIFIyIHJldmlldyBjb250ZXh0IHNuYXBzaG90Cg==
SOURCE04 runner 368–370'in okuyacağı gerçek G2 manifestinin küçük projeksiyonu: product_F=c97efc9b3683f90dfa09650f9be875deb9b26cfc, execution_G=02ea69de4fe487b500f5054a3091ddfeff497abf, blocking_gaps=[], full_tree_complement.equal_path_mode_type_oid=true, full_tree_complement.compared_unchanged_entries=27149. Bu alanları normal kaynak paketindeki vektör/ön-imgeler ve yukarıdaki gerçek commit üzerinden denetle. Dış yürütme verisi ACL-NEG-R2-G2-ACTUAL-SOURCE-INPUT-MANIFEST-01.json (17342970 B / 7d65fa62ad0882624cad5061a025dd8757bb6b90b4b8a4a5f121fbb3b5e6e2cb) sonra çalıştırma girdisi olarak tekrar hashlenir.
4. Carrier içindeki asıl F author handoff, manifest, index, Source02, normal GREEN inceleme/proof, target/full TRX, seçilmiş capture/cleanup ve DLL/PDB’yi manifestteki kökenle karşılaştır. Önceki kayıtların dış yolları tarihsel tanımlayıcıdır. Author manifest4f5e461996e9916f17a83c5c0a71501f396c35b74478aff35c1307f6f18ca1f0, index31e28157f3b26485d1d864ecbce678d0a5f198ff96c97429c345c78441964e44; normalGREEN review060965f29c40b01872698865e425485f0fd64892e73af6bd880c529aa9792818/proof02f90e85e9a3d1e7bbc1a5895e82a0d44726eb3f5b226fbcde9983b4f85d8edd is UYGUN ONLY normalF. Target03TRX2afea5033708bc59380f6360e3e7b0c5799057bcdb1eb8cadcf058d2494543f6=1Passed/test0known0. CommonfullFTRX6360adbfcdc42a86839575e741a7e5c27663319e7f70e8026b03b6990ce8d19b=456uniquePassed/exact35subset/0fail0skip/test0known0. DLL2ee23ec1680963caa97237b23d893c92fcbf4f40f1bc6401cc7621070f7ce89c/PDB5bcb1ca6e6b95aff251b70d7078d9ca5ad250a7069042642bbef8423d55964c4 are preserved reference binaries, not reused for fresh scratch tests. Some35 rows are InMemory; no35mongodstart claim. Reference archive439bac5d4e6dae4ca1758ae6da8521c59e2724663dcb567d68a1792c36e93ee5/source-pins entrybf959e19588431f95eb0f35ae08fcabd4d6a1383124812338d0d288164b24c1d holds exact456/35 arrays. SHA sortedUTF8LF+trailingLF=dc1e908416fd449020a9abcae0ff0f02671ba54e8bf36a9e065051ad912e4adb. CommonGREEN remainsF, supported by actual inputequality, not relabeled G-run; no full456×8/separate35suite.

Tam literal yürütme matrisi. Aşağıdaki tek JSON bloğunun açılış ve kapanış çitleri arasındaki UTF-8 baytları (son LF dahil), ACL-NEG-R2-G2-EXECUTION-MATRIX-01.json ile birebir eş olmalıdır: 79670 B / SHA256 ff549d1dab16e696ce69624a21c50d82b57c20ac0743bf2736e9a6d67aedd4bf. JSON’u yeniden serileştirmeden karşılaştır. Sekiz gerçek cwd, branch, HEAD/tree, özel çıktı yolları, child_env_delta, restore/build/test/classifier argv, logger, TRX ve bütçe literal içeriktedir. Yalnız ayrı MEASUREMENT GO sonrasında shell=false/ArgumentList, aynı argüman sınırları ve gerçek cwd uygulanır; SDK sürüm çağrısı bir kez. historical_provenance ve setup kayıtlarının tarihlerini kendi kökenlerinde oku; managed process çıkışı null ve gerçek branch çağrısının çıkışı 0 ayrı alanlardır.

```json
{
  "utc": "2026-11-30T12:41:56.841418+00:00",
  "product_F": "c97efc9b3683f90dfa09650f9be875deb9b26cfc",
  "execution_G": "02ea69de4fe487b500f5054a3091ddfeff497abf",
  "G_tree": "50ed764a87b26d0780215040babde1196be3d9a6",
  "metadata_source_R": "0d6a42e3933be4219c4e2fbef56419bbd054c913",
  "case_count": 8,
  "case_order": "sequential one native writer",
  "cases": [
    {
      "case": "NEG01",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-01/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-01",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-01'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs",
          "raw_sha256": "f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053",
          "bytes": 15302,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
          "raw_sha256": "763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a",
          "bytes": 20240,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation",
            "--logger",
            "trx;LogFileName=acl-neg01-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/results/red/acl-neg01-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/results/red/acl-neg01-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation",
            "--logger",
            "trx;LogFileName=acl-neg01-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/results/restore-green/acl-neg01-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01/results/restore-green/acl-neg01-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:33:40.623502+00:00",
        "managed_operation_id": "923f9c4b-60af-47ff-a649-975ff0fe9d31",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-01-SETUP-01.json",
          "bytes": 675,
          "sha256": "aecb10870ccf10e72acdc3dbc93a66b8f2e24e7ca9cb3f2a0e3d015bdb9096c2"
        }
      }
    },
    {
      "case": "NEG02",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-02/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-02",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-02'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs",
          "raw_sha256": "f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053",
          "bytes": 15302,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
          "raw_sha256": "763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a",
          "bytes": 20240,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation",
            "--logger",
            "trx;LogFileName=acl-neg02-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/results/red/acl-neg02-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/results/red/acl-neg02-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation",
            "--logger",
            "trx;LogFileName=acl-neg02-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/results/restore-green/acl-neg02-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02/results/restore-green/acl-neg02-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:33:41.381567+00:00",
        "managed_operation_id": "32b0a0a0-9f3c-43ec-88d4-d672fd305bd5",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-02-SETUP-01.json",
          "bytes": 675,
          "sha256": "7ae67a0c0cec89f79050eb2779fb6fde93427617c5206eb97c2b87fd1cfe30c2"
        }
      }
    },
    {
      "case": "NEG03",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-03/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-03",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-03'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs",
          "raw_sha256": "f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053",
          "bytes": 15302,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
          "raw_sha256": "763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a",
          "bytes": 20240,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod",
            "--logger",
            "trx;LogFileName=acl-neg03-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/results/red/acl-neg03-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/results/red/acl-neg03-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod",
            "--logger",
            "trx;LogFileName=acl-neg03-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/results/restore-green/acl-neg03-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03/results/restore-green/acl-neg03-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:35:26.054850+00:00",
        "managed_operation_id": "ac8fc789-bab7-4c56-b3fa-f98fc4d0b0c7",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-03-SETUP-01.json",
          "bytes": 675,
          "sha256": "b1bc4f3deb9b0a74ec5181f84b86a84784e151a7d952c5d6835f528d240ae997"
        }
      }
    },
    {
      "case": "NEG04",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-04/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-04",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-04'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgMongoTestHarness.cs",
          "raw_sha256": "f8a91d03ab788143a62b2578f774d74c76b847e3a3fbb7a513f6edf06a78b053",
          "bytes": 15302,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Persistence/PvgPersistenceBoundaryScanTests.cs",
          "raw_sha256": "763b3305f1207d7228e099437babc87bafb8140d43956b46b6aaf8933bba068a",
          "bytes": 20240,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod",
            "--logger",
            "trx;LogFileName=acl-neg04-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/results/red/acl-neg04-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/results/red/acl-neg04-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod",
            "--logger",
            "trx;LogFileName=acl-neg04-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/results/restore-green/acl-neg04-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04/results/restore-green/acl-neg04-restore-green.trx"
        }
      },
      "fixture_count_expectation": "0",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:35:26.701872+00:00",
        "managed_operation_id": "39b78a89-964c-4525-80d7-b6b0941497fb",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-04-SETUP-01.json",
          "bytes": 675,
          "sha256": "568b507a440fa1ea0143c633f90a84d5991938bb61e67d95dce54bffe6e4a626"
        }
      }
    },
    {
      "case": "NEG05",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-05/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-05",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-05'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg05-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/results/red/acl-neg05-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/results/red/acl-neg05-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg05-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/results/restore-green/acl-neg05-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05/results/restore-green/acl-neg05-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:36:38.541248+00:00",
        "managed_operation_id": "a52b0286-d5d3-4708-8b12-cbe4b456dc04",
        "managed_revision": 100,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-05-SETUP-01.json",
          "bytes": 675,
          "sha256": "ba255e205d634f8a3a3790b1d13075ed67f57e45cc43fe2b0e0882b1409c88a6"
        }
      }
    },
    {
      "case": "NEG06",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-06/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-06",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-06'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg06-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/results/red/acl-neg06-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/results/red/acl-neg06-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg06-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/results/restore-green/acl-neg06-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06/results/restore-green/acl-neg06-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:36:39.296561+00:00",
        "managed_operation_id": "c1c28f63-3caf-44c9-a8f0-88b7a1b853dd",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-06-SETUP-01.json",
          "bytes": 675,
          "sha256": "162d1863cd90cc5c1fe34d869964a1173cd08180d625ee2ec2c42d4dae74d7a1"
        }
      }
    },
    {
      "case": "NEG07",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-07/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-07",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-07'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg07-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/results/red/acl-neg07-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/results/red/acl-neg07-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg07-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/results/restore-green/acl-neg07-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07/results/restore-green/acl-neg07-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:37:41.106394+00:00",
        "managed_operation_id": "bf3e062c-5605-4c39-9bd8-1df984393349",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-07-SETUP-01.json",
          "bytes": 675,
          "sha256": "ea408b321f892a6dd360af80c9ce03d2e5c23504b9367fd9db36e7c641e513f4"
        }
      }
    },
    {
      "case": "NEG08",
      "worktree": "C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-08/ERP-vNext-git",
      "branch": "feature/pvg/mod-0230-acl-neg-r2-g2-08",
      "HEAD": "02ea69de4fe487b500f5054a3091ddfeff497abf",
      "tree": "50ed764a87b26d0780215040babde1196be3d9a6",
      "branch_creation_actual_exit": 0,
      "branch_creation_stdout": "",
      "branch_creation_stderr": "Switched to a new branch 'feature/pvg/mod-0230-acl-neg-r2-g2-08'\n",
      "status": "",
      "tracked_files": 27161,
      "physical_files": 27162,
      "physical_directories": 4681,
      "reparse_entries": [],
      "untracked_and_ignored_selected_or_shadow_files": [],
      "actual_input_raw_comparisons": [
        {
          "path": "scripts/known_failures.py",
          "raw_sha256": "a445175cdf995d928b176760d8ffa75b57d08f3d74de49741c8ca43cb24acf78",
          "bytes": 45237,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
          "raw_sha256": "278406f96cb884227448f0f04b57acc86839823b73e10050ced69ef9e74bf666",
          "bytes": 1187,
          "raw_F_equal": true
        },
        {
          "path": "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/PvgServiceApiHostTests.cs",
          "raw_sha256": "8d6fd5e657e13e82a22199bb876f22b7fb9d6e1ad556148a65d8ce7a9328f528",
          "bytes": 145788,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures-items.json",
          "raw_sha256": "7d3b08428aa4cccd10ab00cca3fb0453604fd9184bf0ba8129d83aed369acf21",
          "bytes": 15697,
          "raw_F_equal": true
        },
        {
          "path": "tests/known-failures.tsv",
          "raw_sha256": "d921ea1f9dd1241661cadd364f6461dfb4bb05580e693e29783235e9fc1bf0f4",
          "bytes": 3676,
          "raw_F_equal": true
        }
      ],
      "private_output": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08",
      "private_output_absent": true,
      "child_env_delta": {
        "DOTNET_ROOT": "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8",
        "DOTNET_CLI_TELEMETRY_OPTOUT": "1",
        "DOTNET_NOLOGO": "1",
        "DOTNET_CLI_UI_LANGUAGE": "en-US",
        "DOTNET_CLI_WORKLOAD_UPDATE_NOTIFY_DISABLE": "true",
        "NUGET_UPDATE_PACKAGE_LAST_ACCESS_TIME": "false",
        "DOTNET_SKIP_FIRST_TIME_EXPERIENCE": "1",
        "DOTNET_CLI_DO_NOT_USE_MSBUILD_SERVER": "1",
        "MSBUILDDISABLENODEREUSE": "1",
        "MSBUILDNOINPROCNODE": "1",
        "PYTHONUTF8": "1",
        "PYTHONDONTWRITEBYTECODE": "1",
        "NUGET_PACKAGES": "C:/Users/epenc/.nuget/packages",
        "DITEN_TEST_MONGOD": "C:/Users/epenc/Documents/Codex/2026-09-29/https-github-com-bestepullukcu-alt-erp/work/ERP-vNext-main/.tools/mongodb/mongodb-win32-x86_64-windows-7.0.43/bin/mongod.exe",
        "DOTNET_GENERATE_ASPNET_CERTIFICATE": "false",
        "DOTNET_ADD_GLOBAL_TOOLS_TO_PATH": "false",
        "TEMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/tmp",
        "TMP": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/tmp",
        "DOTNET_CLI_HOME": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/dotnet-home",
        "NUGET_HTTP_CACHE_PATH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/nuget-http-cache",
        "NUGET_SCRATCH": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/nuget-scratch"
      },
      "restore_argv": [
        "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
        "restore",
        "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
        "--configfile",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/NuGet.Config",
        "--source",
        "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/empty-feed",
        "-p:RestoreAdditionalProjectSources=",
        "-p:RestoreFallbackFolders=",
        "--packages",
        "C:/Users/epenc/.nuget/packages",
        "--disable-parallel",
        "-p:NuGetAudit=false"
      ],
      "stages": {
        "red": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg08-red.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/results/red"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/results/red/acl-neg08-red.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/results/red/acl-neg08-red.trx"
        },
        "restore-green": {
          "build_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "build",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "--no-restore",
            "--disable-build-servers",
            "-c",
            "Debug",
            "-p:UseSharedCompilation=false",
            "--nologo"
          ],
          "test_argv": [
            "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
            "test",
            "services/Diten.PvgService/tests/Diten.PvgService.Api.Tests/Diten.PvgService.Api.Tests.csproj",
            "-c",
            "Debug",
            "--no-build",
            "--no-restore",
            "--disable-build-servers",
            "--filter",
            "FullyQualifiedName=Diten.PvgService.Api.Tests.PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory",
            "--logger",
            "trx;LogFileName=acl-neg08-restore-green.trx",
            "--results-directory",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/results/restore-green"
          ],
          "classifier_argv": [
            "C:/Users/epenc/AppData/Local/Programs/Python/Python313/python.exe",
            "-B",
            "scripts/known_failures.py",
            "check",
            "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/results/restore-green/acl-neg08-restore-green.trx",
            "--suite",
            "pvg-api"
          ],
          "actual_TRX_path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08/results/restore-green/acl-neg08-restore-green.trx"
        }
      },
      "fixture_count_expectation": "actual own fixture positive create/delete/finalAbsent",
      "Mongo_count_expectation": 0,
      "source_tree_clean_ignored_empty_and_unstarted": true,
      "managed_setup": {
        "utc": "2026-11-30T12:37:41.888968+00:00",
        "managed_operation_id": "578dfa69-e374-4500-97bd-4d07045d667a",
        "managed_revision": 101,
        "managed_stage": "completed",
        "managed_process_exit": null,
        "branch_setup_receipt": {
          "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-08-SETUP-01.json",
          "bytes": 675,
          "sha256": "c5a01dac1d278ac20530a3ae16fd29533fe4e0ddea8f537306367279db43e046"
        }
      }
    }
  ],
  "tool_pins": {
    "portable_dotnet8": {
      "path": "C:\\Users\\epenc\\AppData\\Local\\Temp\\pvg-ct-tools-20261120\\dotnet8\\dotnet.exe",
      "sha256": "d20cc5cd62faf6a593a19149cb7b6ecd7d3ce7b06c19e6682767eb09e83ff6a2",
      "bytes": 157480
    },
    "native_pwsh": {
      "path": "C:\\Program Files\\WindowsApps\\OpenAI.CodexPrimaryRuntime.v26-1123-915-0_26.1123.915.0_x64__3k8sg7r9htsxt\\dependencies\\native\\powershell\\pwsh.exe",
      "sha256": "2a6769a3330dc1084d0154bfde7d164ab750ca7f700f313f9d417c1be78b2233",
      "bytes": 301360
    },
    "DITEN_TEST_MONGOD": {
      "path": "C:\\Users\\epenc\\Documents\\Codex\\2026-09-29\\https-github-com-bestepullukcu-alt-erp\\work\\ERP-vNext-main\\.tools\\mongodb\\mongodb-win32-x86_64-windows-7.0.43\\bin\\mongod.exe",
      "sha256": "4c77acf7b6dadc4222a00239bda820ad74e8ff7382e1069fd1e150a522ad5003",
      "bytes": 65378304
    }
  },
  "version_argv_once_only": [
    "C:/Users/epenc/AppData/Local/Temp/pvg-ct-tools-20261120/dotnet8/dotnet.exe",
    "--version"
  ],
  "genuine_profiles_inherit_unchanged": true,
  "Git_child_sanitizer_reference": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/R2-CHILD-ENV-PREFLIGHT.json",
  "offline_NuGet_Config_UTF8": "<configuration><packageSources><clear/></packageSources><fallbackPackageFolders><clear/></fallbackPackageFolders></configuration>",
  "SDK_test_source_mutation_performed": false,
  "Root_measurement_GO": false,
  "work_package": "WP-0230-DL12-ACL-NEG-01-R2",
  "rework_of": "WP-0230-DL12-ACL-NEG-01",
  "current_dispatch_queue_source": "Separate Root CT registered queue for future dispatch; source-snapshot queue is historical.",
  "historical_provenance": {
    "predecessor_matrix": {
      "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-EXECUTION-MATRIX-01.json",
      "bytes": 72146,
      "sha256": "34345c577f0e8bc93e06840aa607e8dd7351622a9c7ba282edb7bb32d8c70275"
    },
    "predecessor_fields": {
      "utc": "2026-11-27T22:52:53.260091+00:00",
      "metadata_source_R": "5b13ff445d2c699229a4405944fb6d0f8abc1016",
      "execution_G": "c7d550e0d70c790dec042a941f66d596200f302c",
      "G_tree": "e360f5650a86307890f7473f3cc092ff4c684409",
      "current_dispatch_queue_source": "Root CT worktree current queue; G queue is old snapshot only",
      "rework_of": "WP-0230-DL12-ACL-NEG-01",
      "original_matrix_sha256": "4d781503699cf5a1c67e33dc44bcaa353d6253da9fa711ebf2332571e061229e",
      "failed_original_evidence_preserved": true,
      "case_order": "sequential one native writer; no R2 SDK/mutation/runtime started"
    },
    "R1_valid_pairs": 0,
    "R1_measurement_go": "consumed",
    "scope": "Prior matrix metadata and R1 outcome are historical. Current physical inputs are measured separately per case."
  },
  "g2_snapshot_commit_receipt": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SNAPSHOT-01-COMMIT.json",
    "bytes": 2382,
    "sha256": "352c7f425a5ad2ef7ea2da65726f1cc928854c946a09d8fec79ffddba94174eb"
  },
  "g2_setup_map": {
    "path": "C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/verification-raw/pvg-pr460-main-merge-01/GOVERNANCE-REVALIDATION-EXECUTION-01/ACL-NEG-R2-G2-SCRATCH-SETUP-MAP-01.json",
    "bytes": 10414,
    "sha256": "de31f2e21443ec443dad8621ecc1ab65c485f1431e03d81082f1bfa7b78cb462"
  }
}
```

|Case|Actual worktree|Actual branch|Actual private output|Fixture/Mongo expectation|
|---|---|---|---|---|
|NEG01|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-01/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-01|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg01|0/0|
|NEG02|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-02/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-02|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg02|0/0|
|NEG03|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-03/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-03|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg03|0/0|
|NEG04|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-04/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-04|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg04|0/0|
|NEG05|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-05/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-05|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg05|actual own fixture positive create/delete/finalAbsent/0|
|NEG06|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-06/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-06|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg06|actual own fixture positive create/delete/finalAbsent/0|
|NEG07|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-07/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-07|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg07|actual own fixture positive create/delete/finalAbsent/0|
|NEG08|C:/Users/epenc/.codex/worktrees/pvg-acl-neg-r2-g2-08/ERP-vNext-git|feature/pvg/mod-0230-acl-neg-r2-g2-08|C:/Users/epenc/.codex/visualizations/2026/11/20/01a1f7d8-bf54-7703-ae91-a8ba29312b0d/acl-neg-01-r2-g2/neg08|actual own fixture positive create/delete/finalAbsent/0|

No Git writes/refs/index/worktree creation/removal. Genuine .git/CallerFilePath root; no GIT_DIR/WORK_TREE/INDEX_FILE/fakeRoot/alternates/read-tree/update-ref/force/reset/clean/PathMap/#line/manualPDB/symlink source spoof. Readonly sandbox/quoting corrections are not runtime retries or mutant RED.
Matrix child_env_delta preserves genuine USERPROFILE/HOME/LOCALAPPDATA/APPDATA/SystemRoot, portableSDK/envflags and existing DITEN_TEST_MONGOD; changes only case private TEMP/TMP/CLIhome/HTTPcache/scratch. Before childcopy sanitization assert exact21GIT_CONFIGnames/count10/KEYvalues from pinned R2-CHILD-ENV-PREFLIGHT.json; remove21 only from childcopy, never log VALUEs, retain GIT_PAGER. No Environment.Clear/privateprofile/S86nativepreSDK/PATH/globalenv/config/cert/feed/cache mutation/install/download. Existingreadonlycache7578/c53a8769a8212c1b97fcc1d36380a8e81e5577b36cb193be709a3fb1873a3ad8: use actual offline_cache algorithm in ACL-PREP-WIN-R1-READONLY-ENV-01.json (sorted ordinalPOSIX fileSHA+twoSpaces+decimalbytes+twoSpaces+relativePath+LF, UTF8 SHA256). Verify before and after completion/STOP, not count-only. Output roots were absent atmatrix creation; create-new only after properphaseGO, no failedpath reuse. Compile normalbin/obj in truecaseworktree, no relocation.

SOURCE04 hazırlama sınırı. Kaynak dörtteki manifest ve altı girdi (üç program, üç veri) carrier içinde özgün baytlarıyla okunur. Manifest SHA256 9fd707bb4849b8ece24663a71bb2cf611abb2e2c799c0b03f658d8d07ca2f0cb, runner d97abd5d6cc67d153cf699b7c232e8298ffdfa520e23eab45555df4bc1c98bda, observer 5ee3fcdcbc8ba82f579af93d0c7aec1eb7d32183c788b705531a874bbfbe06f3, parser f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634. Sonraki ayrı PREPARATION GO verilirse yalnız SOURCE04'ten türetilir. Observer'da davranışsal değişiklik sadece Poll 426/428 sayısal PID lookup ve aşağıdaki yerel çok değerli indekstir. Her iki girişte gerçek R2 WP/lane, G2/tree, O2, hazırlık, matris, yürütme kaynak N listesi, güncel fiziksel girdi ve okuyucu pinleri, yeni hazırlanan manifest ve gelecekteki yetki bağları mekanik güncellenir. Envanter beklentisi 27162 dosya/4681 dizin; çalıştırılabilir bağda eski tarihsel 27161 veya 44 beklentisi kalmaz. Parser birebir f08ac450cd5986f44d67fe269b80e61104739d2a7cd7408767353dff8aa35634. Onaylı kaynaklar, argümanlar, assertion, TRX/PE/PDB, classifier, cleanup, exit ve hata algoritmaları SOURCE04 ile karşılaştırılır. Fiilî gelecek commit/GO SHA'sı tahmin edilmez.

- Primary edinim ve o Poll’daki bütün refresh/çift-PID işlemleri bittikten sonra o andaki yetkili Owned.Values dolaşımından çok değerli PID indeksi kur. Sıfır, bir ve çok sonuçta PowerShell dizi şekli, sıra, adet, referanslar ve tanıya daha önce bağlanan dizinin üyeliği korunur. Reused/gone/nativeExited ve birden fazla eski tuple tutulur. Canlı parent filtresi aynı noktada aynı nesnelerin güncel bayraklarına uygulanır.
- Her tam snapshot satırı, ordinal, her tur, again ve RejectedPids aynı kalır. Child parent’tan önce ise sonraki tur, aynı turdaki yeni torun ve önceden reddedilmiş aday aynı kararlara gider. ParentId listesi ile aday önceliklendirme, tekil PID seçimi veya kestirme yoktur.
- 440 normal döndükten sonra özgün 441–442 unexpected-image/Mongo gap’leri önce çalışır. Sonraki 426’dan önce güncel Owned.Values sırasından tam indeks yeniden kurulur. 343’te native registry, Owned ve accepted ifadeleri arasına iş eklenmez. Emit345 dahil mevcut hata/STOP/disposal sırası korunur. İndeks kurulum/atama hatası eski/kısmi indeksle devam ettiremez. Cleanup yetkili tablodan yürür, yeni Poll kendi indeksini kurar. İndeks bir native sahiplik/rollback/tekrar edinme mekanizması olamaz.
- Tam beş alanlı CIM snapshot, ilgili çelişkili/çift PID’nin kabulden önce ham korunması, tam parent zinciri, aynı sürekli açık Process/SafeHandle ile getter öncesi/sonrası canlılık ve taze CIM doğrulaması aynıdır. Sadece önceden tam doğrulanmış owned-refresh için SOURCE04’teki dar kısmi satır ve aynı handle exit koşulu vardır. Çıkış tek başına final yokluk veya canlı parent değildir. FSW/TCP, beş saniye gap sınırı, testhost, port, fixture ve final eşikleri korunur. Ek API/PInvoke/query/izleme/probe/ayrı benchmark/interval değişimi veya testhost ömrünü uzatma yoktur.
- Observer ilk hata, ham aday/çağrı yeri, sıralı sorgu ve stack ile ayrı cleanup/disposal kayıtları mevcut SOURCE04 kurallarıyla sürer. Yalnız aynı doğrulanmış, açık, pinli sahipte tekil ve en derinden cleanup vardır; by-name/PID reopen veya foreign kill yoktur.
- Runner'ın ortak main try'ındaki (397–555) ilk beklenmedik hata için 555–566 ilk traceback'i alır, current_source_is_mutant=null yapar; last_verified_source tarihsel kalır. Önce create-new CORE, flush/fsync girişimi; başarılıysa sonraki gerçek kaynak/RAW stat ve ayrı hata kayıtları. CORE yazımı gerçekleşemezse 592–608 ilk hatayı koruyan başka dosyaya flush/fsync dener ve gerekirse stderr'e son bir yazım girişimi yapar. Depolama/stderr arızasında teslim kanıtı kurulamaz. Pre-try yetki/önkontrol ve 392 authority yazımı ortak handler dışındadır; burada ortak CORE veya sabit 98 garanti edilmez. Final cache 609–613 ve index 619–625 hataları kendi tam traceback'ini ayrı olağan JSON alanlarına/kayıtlarına yazar; bu yazımlar fsync garantisi taşımaz. Gerçek secondary/final hata ve sekiz tamamlanmış çift birlikte olsa bile bütün koşum çıkışı 0 olmaz. Dış başlatıcının mevcutsa gerçek stderr ve exit kaydını koru; gözlenemediyse hangi kanıtın eksik olduğunu belirt. Yeni fallback, ek probe, blanket durability veya başka runner davranışı ekleme.
- Gelecek runtime bağında SOURCE04 419 için case.worktree, matrisin POSIX literaliyle birebir ve cases sırası NEG01..08 olmalıdır. ACL-NEG-R2-G2-INDEPENDENT-INPUT-REVIEW-01.bridge.json (1353118 B / SHA256 4d8ced81fdbf06e67e935fa3e380f0971b79ab200eaeaca0bcb8a8e849e50967) her vaka için gerçek 546 sıralı path/raw_sha256 verir; 251–260 için ACL-NEG-R2-G2-INDEPENDENT-INPUT-REVIEW-01.ancestors.json (44073 B / SHA256 8055873b229ddeba56d29935d02c89f44d9bc247d928b24112ca48fdc1cd26bc) 21 gerçek named_ancestor_checks içindeki directory/present_named_build_metadata alanlarını taşır. Eski ilk yol veya çalışma ağacıyla ikame yapılamaz. Bunlar gerçek yürütme verilerinin bağlarıdır. HIGH normal paketteki SOURCE04 ve inline matristen okuyucunun eşlik koşulunu inceler; bu dış verilerle gözlenmiş tazelik hükmü vermez. Root daha sonraki kapıda her gerçek worktree/branch/HEAD/tree, 546 RAW ve kanonik, N doğrudan kaynak, 8 proje/16 kenar, 21 ata, iki tam envanter/temiz-index/ignored/reparse ve özel çıktıların yokluğunu doğrular. Tarihli fiziksel kayıtta 62 aday/işçi; normal N yalnız ilgili exact promptun pack çıktısından gelir.
- Donmuş R2 kaynakların tamamı, SOURCE04→yeni full diff, bütün importlar, AST, gerçek girdi ve dosya hash’leri Root tarafından okunur. Ayrı inceleyen karşıörnekleri, 0/1/çok şekil/sıra/reference ve ordinal kararlarını, tüm F1–F5 ve kaynak04 sınırlarını inceler. İndeks kurulumunu zorunlu olarak başarılı veya görevi kendiliğinden tamam sayma. Önce ayrı source closure; sonra yalnız Root’un yayınlayabileceği ayrı exact R2 MEASUREMENT GO.
- Runner ve observer iki ayrı girişte 64 haneli küçük hex actual CLI GO ve manifest hash’lerini, bir kez okunmuş aynı karar baytlarının SHA/strict UTF-8 çözümünü ve baştaki tekil frontmatter’ı denetler. status=decided, work_packages=WP-0230-DL12-ACL-NEG-01-R2, phase=measurement-only, decision=MEASUREMENT_GO ve gerçek prompt_sha256/matrix_sha256/prepared_manifest_sha256 tam eşleşir. Eksik, yinelenen, bozuk veya gövdeye yazılı token yetki vermez. Karar doğrulama SDK/scratch/runtime çıktılarından önce tutulur. R1’in GO’su kullanılamaz.

Eight cases and expected assertions:
Use G2 CASE-SPEC.json Git-LF SHA25660f2102cec04189fad1bcd12de40e7148714c7dc19ca2fc100964eb1829e16aa; actual scratch CRLF RAW SHA256acdbc8c17697d660a5c3ca628e9324d2acd967d1135c0be6087dee5f9d0278c5. Preserve the respective actual encoding and verify both forms; read full original_LF/replacement_candidate_LF/occurrence1/sourceRAW+LF/expectedassertion data, preserve original exactRAW bytes before any mutation. Boundary file/expectedassertions are read-only. Only harness/host named spans may change. A=Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_launch_arguments_follow_the_host_platform_without_weakening_isolation; B=Persistence.PvgPersistenceBoundaryScanTests.Pvg_mongo_test_harness_refuses_port_27017_and_fails_without_mongod; C=PvgServiceApiHostTests.Configuration_scan_fails_closed_on_inaccessible_directory (all fullnames begin Diten.PvgService.Api.Tests.; matrix contains full literal filters).
NEG01 harness216 conditionalWindowsflag removed→A207 WindowsDoesNotContain. Unix/allotherisolationargs retained.
NEG02 harness218 onlyUnixflagAdd dropped→A208 UnixContains; Windowsabsencepasses. PureWindowsparameterbranch, notUnixruntime.
NEG03 harness51 ONLYsecondfullyqualified/existenceguard removed→B243 relative"mongod" Throws. Null/whitespacefirstguard/ports unchanged; missing246 is laterunreached, notsecondRED.
NEG04 harness62 ONLY27017guard removed→B233 firstexplicit27017addressThrows. Puremethod; no connection/listener/mongod27017. Range/parser unchanged.
NEG05 host1899 ONLYphysicaldeny SetAccessControl(acl)→_=acl→C1900 realdirectoryThrows fails becauseaccessible; scannerassert not reached, finallymustnotmask.
NEG06 host2296 ONLYscannerIgnoreInaccessiblefalse→true→C1901 scannerThrows fails whilephysicaldeny anddirectoryexactUnauthorizedAccessException stayreal. Before/afterpositives/restore unchanged.
NEG07 host1911 ONLYnewin-memoryCommonAce in actualAfter fromgenuinereread1909→sameRawAclEqual2007 onrealpair. Original/controlbits/syntheticvectors unchanged; noOSACLwrite. NullDACL/setup/otherassertion STOP, nofallbackmutation.
NEG08 host1911 ONLYgenuinerereadProtectedbitXOR beforeactualAfter→sameControlFlagsTrue2010–13 onrealpair. DACL/AI/otherbits/original/vectors unchanged; noOSACLwrite. pairIndex0mustpropagate, notsyntheticexpectedrejection.

Review actual F/G/G2 source invariant: realpairFIRST and fourindependentbinaryseedAIvectors use ONEphysicalDACL/ControlFlagsblock1996–2013. ExactfullDACL/presence/null-empty; nonAIflagsequal, onlyAI0→1exception; vectors0→0/0→1/1→1accept and1→0reject SAMETrueException/marker/currentmethodIL→associatedPE/PDB→uniquepositivesourcepoint→actualRAWchecksum; missingretfailsPVG_ACL_AI_REJECTION_MISSING. No alias/copiedcomparator/newtest/helper/vectorOSwrite/ninthmutant. Never weaken this compiledsourceguard. Every fresh mutant AND restored build binds its own actual source RAW checksum, loaded/compiled PE identity, associated portable PDB identity and PDB Document checksum, current static sequence-point/source-span map, and actual test DLL storage. These build/source bindings do not claim that a frame was observed during a successful test. ONLY the intended failing RED requires its actual ErrorInfo/exception stack and the current compiled assertion source/IL mapping; source line shifts are real and fixed F line/IL/DLL reuse is forbidden. Restore-GREEN instead requires exact original RAW source/all input equality, freshcompile0, its fresh PE/PDB/source association, same named target1Passed/0Failed/0Skipped, correct actual TRX test storage and test0/productionknown0 with cleanup. A successful TRX need not contain a StackTrace; do not invent one, infer a dynamic frame from static PDB metadata, add instrumentation/tests, or throw an artificial exception to manufacture it. The existing ACL body's internal expected AI1→0 rejection witness remains unchanged and must pass in C; it is not an exported successful-run stack for A/B/C. FinallyRED7/8 alone does not establish earliertryPASS; commonF normalGREEN separately proves mandatorytry/restore/reaccess/cleanup.

Runtime protocol ONLY AFTER separateRootMEASUREMENTGO:
- SequentialNEG01→08, onegenuinecaseworktree each. CheckG2/branch/clean/rawsource/inputmap/output/tool/environment; oneuniqueexactCASE-SPECdefect, no expectedassertionchange. Preserve full dirtydiff/sourceRAW+LF/hash and allunchangedinputs. Mutations never committed.
- Actual matrixrestore whenneeded, freshcompile0 beforeRED; record argv/cwd/env/rawstdoutstderr/exit/time/source/DLL/PDB/MVID/checksums. No staleDLL/manualPDB/sourcechange betweencompile/test. Only API Tests and naturalProjectReferences.
- Observer ready BEFORE each actualtestchild. Phase1prepared/audited externalorchestration uses authorobserve-test-03 passiveCIMsnapshot/TCPpolling/ownTEMPparentFSW methods, no Register-CimIndicationEvent/persistentWMI/privilege workaround/extra nativeprobes. #1–4 expect fixture0/Mongo0 (do not copyoldunconditionalfixture>0);#5–8 requireactualpvg-dl3bcreate/delete/finalabsence/Mongo0. Captureactualdotnet/testhostPID/start/image/parent, listeners/lifecycle/rawerror/ownroot events; allownedtuples/endabsence and watcherdisposal, noforeignPIDkill/byname/sharedports. Pollingmiss/shortlivedidentity/log/eventgap STOP, notemptyfinalproof. Old authorobserver98/nochild and originalNEG01 observer98/test1 remain distinct failed histories; neither is validR2evidence.
- EachRED exactly1namedFailed/0Skipped/actualtest1 atEXACTintendedexistingassertion; completeErrorInfo/stack/currentcompiledsource. SameactualTRX unchangedproductionknown_failures --suitepvg-api actual1/rawstdoutstderr. Setup/build/binary/start/timeout/wrongassert/skip/otherfailure/known2-3 are notRED. IntentionalRED neverGREEN/ledgerwaiver/acceptance.
- Preserve REDsource/diff/argv/exits/TRX/DLL/PDB and independentcleanup. Only ifintendedRED+cleanupvalid, restore exactoriginalG2RAWbytes, verifyentiresource/treeinputequality, actualfreshcompile0, SAMEtarget1Passed/0Failed/0Skipped/test0/sameTRXknown0 withfreshobserver. Pairrestoredsource/DLL/PDB/TRX toRED andcommonFfullviaG2/Finputmap. Differentrealpathbinaryhashes allowed as actualoutputs, never source spoof. No fullsuiteeachcase. Only completevalidpair advances nextcase; firstunexpected STOP preservesrawfirsterror/cleanup separately, nohiddenretry/fix/newmutation.

YAPMA: authorW/deliveryR/auxG/auxG2 metadata writes; kapsam dışı kaynak düzeltmeleri ve ölçüm sırasında veya STOP sonrasında kaynak düzeltme girişimleri; stage/commit/push/PR/mainmerge/earlyintegration; newtest/helper/using/package/producer/schema/ledger/items/classifier/CI; frozenout/private/raw overwrite; fakeGit/source/PDB; owner/group/SACL/parent/shared/globalACL;27017/5000/5001/5011/devDB/seed/grant/patient/operationaluse; worktreecleanup/archive. Root alone handles eventual managedarchive afterrawpreservation+verifiedintegration. Externalobserver/capture source/logs only in approvedownoutput, no repositoryhelper/resultsubstitute.

DOĞRULA: exactly8separatecompilingintendedREDtest1known1 and8exactRAWrestore/freshcompile/namedGREENtest0known0/zeroSkip; actualsource/argv/exit/TRX/DLL/PDB/assertion/cleanupcoverage; commonF456/35 identitythroughactualG2/Finputequality. Separate readonlyE2 worker/CT appraises completeevidence, nottestwriter. ParentDL12E4/liveacceptance, finalUnixCI/actualM-prime/P-prime/pins/sixproducerRED/runtime remainseparatepending; oldstates unchanged.

Durma koşulları: missingindependentF/G2binding, source/HEAD/branch/row/gate/phaseGO mismatch; unknownGitvariable/KEY/profile/globalcache drift; missingofflineSDK/cache/binary; install/download/globalconfigneed; source-scope/alias/comparator/actualpair/vectors/PE-PDB-sourcechecksum mismatch; firstunexpectedSDK/build/setup/start/runtime/timeout; wrongnamedassertion/outcome/count/skip/identity/exit/TRX/storage; classifier2/3; cleanup/FSW/CIM/TCPcoveragegap or missedshortlivedidentity/log; unexpectedMongo/foreignresource. Preserve firstrawfailure/mutantsource/diff andseparatecleanupfacts, STOP before nextcase, informRoot. No automaticretry/fix/guardwaiver or reinterpretationasintentionalRED. Ayrı PREPARATION GO yalnız O2 içindeki iki Owned PID aramasının ve zorunlu mekanik bağların tanımlı dış kaynak hazırlığına izin verir. Test scratch kaynaklarına CASE-SPEC mutasyonu, SDK ve test için ayrıca MEASUREMENT GO gerekir.

Rapor formatı: WP/lane/session/requested+actualmodel-effort; actualF/G/G2/tree/branch/sourcepack/HIGH/PQG/preparationGO/observerhashreview/MEASUREMENTGO; case8rows onefault/uniqueoriginal/diff/sourcehash/freshbuild0/REDtest1known1/REDactualexpectedassertion/currentPDBchecksum+exceptionstack+IL/exactRAWrestore/freshbuild0/GREENtest0known0/cleanup; exactmatrixargv/env/cwd/exits/log/TRX/DLL/PDBhashes; commonF456/35/G2-Finputproof; ownedPID/start/image/parents/listeners/fixtureevents/absence/gaps/firsterrorseparate. No productcommit or selfVERIFIED/ACCEPTED/INTEGRATED/Done. ReadonlyE2/parentE4/Unix/producerclosure pending, historicalstates preserved. Senin PASS'in kapanış değildir.
